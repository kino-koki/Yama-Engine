// NavMeshTileRebuildTests.cs — NavMesh 局部 tile 重建 / 合并 / 跨 tile 邻居重连深度回归
// 覆盖: 真实 XZ AABB 半平面裁剪与 Y 插值 / 顶点焊接 / area 保留 / 非法输入守卫 /
//       索引反向边匹配 / 量化几何边匹配 / NeighborPoly / 剔除与合并 /
//       细节网格偏移与范围重映射 / 跨 tile 连接 / 幂等 / 空网格 / 诊断 / 端到端接线。
// 全部纯 CPU 确定性, 不创建 RHIDevice、不触碰 GPU、不使用 Sleep。
using System;
using System.Numerics;
using YamaEngine.AI;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class NavMeshTileRebuildTests
{
    private static Vector3 V(float x, float y, float z) => new(x, y, z);

    private static NavPoly Quad(int a, int b, int c, int d, byte area = 1)
        => new()
        {
            VertexIndices = new[] { a, b, c, d },
            Area = area,
            Flags = 0,
            NeighborPoly = 0xFFFF
        };

    /// <summary>CellSize=0.5 × HashGridSize=4 → tileSize=2；两个相邻 tile 的四边形共享 x=2 边。</summary>
    private static GeneratedNavMesh MakeNav()
    {
        var nav = new GeneratedNavMesh
        {
            Vertices = new[]
            {
                V(0, 0, 0), V(2, 0, 0), V(2, 0, 2), V(0, 0, 2),
                V(4, 0, 0), V(4, 0, 2)
            },
            Polygons = new[] { Quad(0, 1, 2, 3), Quad(1, 4, 5, 2) },
            BoundsMin = V(0, 0, 0),
            BoundsMax = V(4, 0, 4),
            CellSize = 0.5f,
            CellHeight = 0.2f,
            HashGridSize = 4
        };
        nav.BuildSpatialHash();
        return nav;
    }

    /// <summary>tile (0,0) 的替换网格，边界顶点与 nav 完全一致（可焊接）。</summary>
    private static GeneratedNavMesh MakeSubNav(float edgeX = 2f)
    {
        var sub = new GeneratedNavMesh
        {
            Vertices = new[] { V(0, 0, 0), V(edgeX, 0, 0), V(edgeX, 0, 2), V(0, 0, 2) },
            Polygons = new[] { Quad(0, 1, 2, 3) },
            BoundsMin = V(0, 0, 0),
            BoundsMax = V(edgeX, 0, 2),
            CellSize = 0.5f,
            CellHeight = 0.2f
        };
        return sub;
    }

    private static NavMeshBuildGeometry MakeGeom(Vector3[] verts, int[] tris, byte[]? areas = null)
        => new() { Vertices = verts, Triangles = tris, TriangleAreas = areas ?? Array.Empty<byte>() };

    // ══════════════════════════════════════════════════════════════
    //  1. 真实 tile 几何裁剪
    // ══════════════════════════════════════════════════════════════

    /// <summary>跨边界三角形被真实裁到 x=2，而非整块丢弃，且扇形三角化/area 正确。</summary>
    public static void TestClipGeometryCutsBorderTriangle()
    {
        var geom = MakeGeom(
            new[] { V(1, 0, 0), V(3, 0, 0), V(1, 0, 2) },
            new[] { 0, 1, 2 }, new byte[] { 7 });
        var clipped = NavMeshTileRebuilder.ClipGeometryToTile(geom, V(0, 0, 0), V(2, 0, 2));
        AssertTrue(clipped.Triangles.Length == 6, "裁剪后 4 边形应扇形三角化成 2 个三角形。");
        AssertEqual(2, clipped.TriangleAreas.Length, "每个输出三角形应有 area。");
        AssertEqual((byte)7, clipped.TriangleAreas[0], "area 应保留原三角形值。");
        AssertEqual(4, clipped.Vertices.Length, "应输出 4 个焊接后的唯一顶点。");
        bool hasBorder = false;
        for (int i = 0; i < clipped.Vertices.Length; i++)
        {
            AssertTrue(clipped.Vertices[i].X <= 2f + 1e-5f, "输出顶点不得越过裁剪边界。");
            AssertTrue(clipped.Vertices[i].X >= -1e-5f, "输出顶点不得越过另一侧边界。");
            if (MathF.Abs(clipped.Vertices[i].X - 2f) < 1e-5f) hasBorder = true;
        }
        AssertTrue(hasBorder, "应真实产生位于 x=2 的裁剪交点。");
        // 旧「重心粗筛」实现会把这个三角形整块丢掉（重心 x=1.667 在盒内其实保留，
        // 但会连带 x=3 的越界顶点），这里额外验证面积确实被截断。
        float maxX = 0f;
        foreach (var v in clipped.Vertices) maxX = MathF.Max(maxX, v.X);
        AssertTrue(MathF.Abs(maxX - 2f) < 1e-5f, "最大 X 应正好是边界值 2。");
    }

    /// <summary>裁剪交点沿边线性插值 Y（真实 Sutherland-Hodgman 属性插值）。</summary>
    public static void TestClipGeometryInterpolatesY()
    {
        var geom = MakeGeom(
            new[] { V(1, 2, 0), V(3, 4, 0), V(1, 2, 2) },
            new[] { 0, 1, 2 });
        var clipped = NavMeshTileRebuilder.ClipGeometryToTile(geom, V(0, 0, 0), V(2, 0, 2));
        bool found = false;
        foreach (var v in clipped.Vertices)
            if (MathF.Abs(v.X - 2f) < 1e-5f && MathF.Abs(v.Y - 3f) < 1e-4f &&
                MathF.Abs(v.Z) < 1e-5f) found = true;
        AssertTrue(found, "x=2 交点应插值出 y=3（t=0.5）。");
        AssertTrue(clipped.Triangles.Length >= 3, "裁剪结果应至少有一个三角形。");
    }

    /// <summary>完全在内 / 完全在外的三角形行为，以及 Z 方向半平面。</summary>
    public static void TestClipGeometryInsideOutsideAndZPlanes()
    {
        var inside = MakeGeom(
            new[] { V(0.2f, 0, 0.2f), V(1.8f, 0, 0.2f), V(0.2f, 0, 1.8f) },
            new[] { 0, 1, 2 }, new byte[] { 3 });
        var a = NavMeshTileRebuilder.ClipGeometryToTile(inside, V(0, 0, 0), V(2, 0, 2));
        AssertEqual(3, a.Triangles.Length, "完全在内的三角形应原样保留。");
        AssertEqual(3, a.Vertices.Length, "不应产生多余顶点。");
        AssertEqual((byte)3, a.TriangleAreas[0], "area 应保留。");

        var outside = MakeGeom(
            new[] { V(5, 0, 5), V(6, 0, 5), V(5, 0, 6) }, new[] { 0, 1, 2 });
        var b = NavMeshTileRebuilder.ClipGeometryToTile(outside, V(0, 0, 0), V(2, 0, 2));
        AssertEqual(0, b.Triangles.Length, "完全在外应无输出三角形。");
        AssertEqual(0, b.Vertices.Length, "完全在外不应残留顶点。");

        // 跨 z=2 边界：z<=2 半平面生效
        var crossZ = MakeGeom(
            new[] { V(0.5f, 0, 1), V(1.5f, 0, 1), V(0.5f, 0, 3) }, new[] { 0, 1, 2 });
        var c = NavMeshTileRebuilder.ClipGeometryToTile(crossZ, V(0, 0, 0), V(2, 0, 2));
        foreach (var v in c.Vertices)
            AssertTrue(v.Z <= 2f + 1e-5f, "Z 方向也应被真实裁剪。");
        AssertTrue(c.Triangles.Length >= 3, "跨 Z 边界应产生裁剪三角形。");
    }

    /// <summary>量化容差焊接重复顶点，且非法输入显式守卫。</summary>
    public static void TestClipGeometryWeldingAndGuards()
    {
        var geom = MakeGeom(
            new[] { V(0, 0, 0), V(1, 0, 0), V(0, 0, 1), V(0, 0, 0) },
            new[] { 0, 1, 2, 3, 1, 2 });
        var clipped = NavMeshTileRebuilder.ClipGeometryToTile(geom, V(0, 0, 0), V(2, 0, 2));
        AssertEqual(3, clipped.Vertices.Length, "重复顶点应被焊接成 3 个。");
        AssertEqual(6, clipped.Triangles.Length, "两个三角形都应保留。");

        bool badTris = false;
        try { NavMeshTileRebuilder.ClipGeometryToTile(MakeGeom(new[] { V(0, 0, 0) }, new[] { 0, 1 }), V(0, 0, 0), V(2, 0, 2)); }
        catch (ArgumentException) { badTris = true; }
        AssertTrue(badTris, "索引长度非 3 倍数应显式抛异常。");

        bool badVerts = false;
        try { NavMeshTileRebuilder.ClipGeometryToTile(new NavMeshBuildGeometry { Triangles = new[] { 0, 1, 2 } }, V(0, 0, 0), V(2, 0, 2)); }
        catch (ArgumentException) { badVerts = true; }
        AssertTrue(badVerts, "缺少顶点数组应显式抛异常。");
    }

    // ══════════════════════════════════════════════════════════════
    //  2. 邻居拓扑
    // ══════════════════════════════════════════════════════════════

    /// <summary>共享顶点索引的反向有序边真实连成邻居。</summary>
    public static void TestNeighborTopologyIndexEdgeMatch()
    {
        var verts = new[] { V(0, 0, 0), V(1, 0, 0), V(1, 0, 1), V(0, 0, 1), V(2, 0, 0), V(2, 0, 1) };
        var polys = new[] { Quad(0, 1, 2, 3), Quad(1, 4, 5, 2) };
        var s = NavMeshTileRebuilder.BuildNeighborTopology(verts, polys, 0.1f);
        AssertEqual(8, s.TotalEdges, "两个四边形共 8 条边。");
        AssertEqual(1, s.IndexMatchedEdges, "共享边 (1,2) 应按索引匹配 1 次。");
        AssertEqual(0, s.GeometryMatchedEdges, "已有索引匹配时不应重复几何匹配。");
        AssertTrue(polys[0].Neighbors != null && polys[1].Neighbors != null,
            "每个多边形都应有邻接数组。");
        AssertEqual(1, polys[0].Neighbors![1], "poly0 的共享边 (1,2) 应连到 poly1。");
        AssertEqual(0, polys[1].Neighbors![3], "poly1 的反向边应连回 poly0。");
        AssertEqual((ushort)1, polys[0].NeighborPoly, "NeighborPoly 应写回首邻居。");
        AssertEqual(6, s.BoundaryEdges, "其余 6 条边应为边界边。");
    }

    /// <summary>顶点索引不同但坐标一致的边，靠量化几何边匹配连上。</summary>
    public static void TestNeighborTopologyGeometricEdgeMatch()
    {
        // 第二个四边形使用独立顶点索引，边界坐标带 0.02 偏差（大于焊接近邻容差、
        // 小于几何量化容差），索引边匹配必然失败。
        var verts = new[]
        {
            V(0, 0, 0), V(2, 0, 0), V(2, 0, 2), V(0, 0, 2),
            V(2.02f, 0, 0), V(4, 0, 0), V(4, 0, 2), V(2.02f, 0, 2)
        };
        var polys = new[] { Quad(0, 1, 2, 3), Quad(4, 5, 6, 7) };
        var s = NavMeshTileRebuilder.BuildNeighborTopology(verts, polys, 0.125f);
        AssertEqual(0, s.IndexMatchedEdges, "不同顶点索引不应触发索引匹配。");
        AssertTrue(s.GeometryMatchedEdges >= 1, "量化几何边应把跨 tile 边界连上。");
        bool connected = false;
        foreach (int n in polys[0].Neighbors!) if (n == 1) connected = true;
        AssertTrue(connected, "poly0 应把 poly1 记为邻居。");
        AssertTrue(s.BoundaryEdges < s.TotalEdges, "边界边数应小于总边数。");
    }

    /// <summary>无共享边的孤立多边形保持 0xFFFF 与 -1，统计自洽。</summary>
    public static void TestNeighborTopologyIsolatedPolys()
    {
        var verts = new[] { V(0, 0, 0), V(1, 0, 0), V(1, 0, 1), V(0, 0, 1), V(5, 0, 5), V(6, 0, 5), V(6, 0, 6), V(5, 0, 6) };
        var polys = new[] { Quad(0, 1, 2, 3), Quad(4, 5, 6, 7) };
        var s = NavMeshTileRebuilder.BuildNeighborTopology(verts, polys, 0.1f);
        AssertEqual(8, s.TotalEdges, "应登记 8 条边。");
        AssertEqual(0, s.IndexMatchedEdges + s.GeometryMatchedEdges, "不应有虚假连接。");
        AssertEqual(8, s.BoundaryEdges, "全部应为边界边。");
        foreach (var p in polys)
        {
            AssertEqual((ushort)0xFFFF, p.NeighborPoly, "孤立多边形 NeighborPoly 应为 0xFFFF。");
            foreach (int n in p.Neighbors!) AssertEqual(-1, n, "孤立多边形邻接应为 -1。");
        }
    }

    // ══════════════════════════════════════════════════════════════
    //  3. 完整 tile 替换
    // ══════════════════════════════════════════════════════════════

    /// <summary>基本合并：剔除 tile 内旧多边形、焊接全部顶点、无新增顶点。</summary>
    public static void TestReplaceTileRemovesAndWelds()
    {
        var nav = MakeNav();
        var sub = MakeSubNav();
        var r = NavMeshTileRebuilder.ReplaceTile(nav, sub, 0, 0);
        AssertEqual(2, r.Stats.OldPolyCount, "初始应有 2 个多边形。");
        AssertEqual(1, r.Stats.RemovedPolys, "应剔除 tile(0,0) 内 1 个旧多边形。");
        AssertEqual(1, r.Stats.KeptPolys, "应保留 tile(1,0) 的 1 个多边形。");
        AssertEqual(1, r.Stats.AddedPolys, "应加入 subNav 的 1 个多边形。");
        AssertEqual(2, r.PolyCount, "合并后应为 2 个多边形。");
        AssertEqual(4, r.Stats.WeldedVertices, "subNav 4 个顶点应全部焊接到已有顶点。");
        AssertEqual(0, r.Stats.AddedVertices, "不应新增顶点。");
        AssertEqual(6, r.VertexCount, "顶点总数应保持 6。");
        AssertTrue(nav.SpatialHash.Count > 0, "应重建空间哈希。");
        AssertTrue(r.Stats.Describe().Contains("crossTile="), "诊断文本应含跨 tile 连接数。");
    }

    /// <summary>真实跨 tile 重连：新/旧多边形在 x=2 边界上互为邻居。</summary>
    public static void TestReplaceTileReconnectsAcrossTileBorder()
    {
        var nav = MakeNav();
        var r = NavMeshTileRebuilder.ReplaceTile(nav, MakeSubNav(), 0, 0);
        AssertTrue(r.Stats.CrossTileConnections >= 2, "跨分界应至少产生双向 2 次连接登记。");
        AssertTrue(r.Stats.IndexMatchedEdges >= 1, "共享焊接顶点应触发索引边匹配。");
        var polys = nav.Polygons;
        bool crossFound = false;
        for (int i = 0; i < polys.Length; i++)
            foreach (int n in polys[i].Neighbors!)
                if (n >= 0 && ((i < r.Stats.KeptPolys) != (n < r.Stats.KeptPolys))) crossFound = true;
        AssertTrue(crossFound, "应存在一端为保留多边形、另一端为新增多边形的邻居。");
        AssertTrue(r.Stats.BoundaryEdges < r.Stats.TotalEdges, "不应所有边都是边界边。");
    }

    /// <summary>边界顶点带偏差时改由几何边匹配完成跨 tile 重连。</summary>
    public static void TestReplaceTileGeometricCrossTileMatch()
    {
        var nav = MakeNav();
        // 2.02 > 焊接容差(0.005)，< 几何量化容差(0.125)：必须走几何匹配。
        var r = NavMeshTileRebuilder.ReplaceTile(nav, MakeSubNav(2.02f), 0, 0);
        AssertTrue(r.Stats.AddedVertices >= 2, "偏差边界顶点应作为新顶点加入。");
        AssertTrue(r.Stats.GeometryMatchedEdges >= 1, "应由量化几何边匹配兜底。");
        AssertTrue(r.Stats.CrossTileConnections >= 2, "几何匹配后仍应实现跨 tile 重连。");
    }

    /// <summary>细节网格顶点/三角形偏移与 DetailMeshRanges 的 key/Start 重映射。</summary>
    public static void TestReplaceTileDetailMeshOffsets()
    {
        var nav = MakeNav();
        nav.DetailVertices = new[] { V(0.5f, 0, 0.5f), V(3, 0, 1), V(1, 0, 1) };
        nav.DetailTriangles = new[]
        {
            new NavDetailTriangle { V0 = 0, V1 = 2, V2 = 2 },
            new NavDetailTriangle { V0 = 1, V1 = 2, V2 = 2 }
        };
        nav.DetailMeshRanges = new() { { 0, (0, 1) }, { 1, (1, 1) } };

        var sub = MakeSubNav();
        sub.DetailVertices = new[] { V(1, 0, 1), V(0.5f, 0, 1.5f) };
        sub.DetailTriangles = new[] { new NavDetailTriangle { V0 = 0, V1 = 1, V2 = 1 } };
        sub.DetailMeshRanges = new() { { 0, (0, 1) } };

        var r = NavMeshTileRebuilder.ReplaceTile(nav, sub, 0, 0);
        AssertEqual(1, r.Stats.AddedDetailTriangles, "应合并 1 个细节三角形。");
        AssertEqual(1, r.Stats.AddedDetailRanges, "应合并 1 个细节范围。");
        AssertEqual(3, nav.DetailTriangles.Length, "细节三角形总数应为 3。");
        AssertEqual(3, nav.DetailTriangles[2].V0, "新三角形索引应加顶点偏移 3。");
        AssertEqual(4, nav.DetailTriangles[2].V1, "新三角形第二索引同样偏移。");
        AssertTrue(nav.DetailMeshRanges.ContainsKey(0), "保留多边形(原 1→新 0)的范围应重映射。");
        AssertTrue(nav.DetailMeshRanges.ContainsKey(1), "新增多边形(新 1)的范围应存在。");
        AssertEqual(1, nav.DetailMeshRanges[0].Start, "保留范围的 Start 不应被偏移。");
        AssertEqual(2, nav.DetailMeshRanges[1].Start, "新增范围的 Start 应加三角形偏移 2。");
    }

    /// <summary>幂等：同 tile 重复重建不累积顶点/多边形，且邻居仍成立。</summary>
    public static void TestReplaceTileIsIdempotent()
    {
        var nav = MakeNav();
        var a = NavMeshTileRebuilder.ReplaceTile(nav, MakeSubNav(), 0, 0);
        int verts = nav.Vertices.Length, polys = nav.Polygons.Length;
        var b = NavMeshTileRebuilder.ReplaceTile(nav, MakeSubNav(), 0, 0);
        AssertEqual(verts, nav.Vertices.Length, "重复重建不应累积顶点。");
        AssertEqual(polys, nav.Polygons.Length, "重复重建不应累积多边形。");
        AssertEqual(1, b.Stats.RemovedPolys, "第二次仍应剔除 tile 内旧多边形。");
        AssertEqual(1, b.Stats.AddedPolys, "第二次仍应加入同一个新多边形。");
        AssertEqual(0, b.Stats.AddedVertices, "第二次不应新增顶点。");
        AssertTrue(b.Stats.CrossTileConnections >= 2, "第二次仍应完成跨 tile 重连。");
        AssertEqual(a.PolyCount, b.PolyCount, "两次结果多边形数应一致。");
    }

    /// <summary>空 nav / 空 subNav / 不同 tile 不误删。</summary>
    public static void TestReplaceTileEmptyAndOtherTile()
    {
        var empty = new GeneratedNavMesh
        {
            Vertices = Array.Empty<Vector3>(),
            Polygons = Array.Empty<NavPoly>(),
            BoundsMin = V(0, 0, 0), BoundsMax = V(4, 0, 4),
            CellSize = 0.5f, CellHeight = 0.2f, HashGridSize = 4
        };
        var r = NavMeshTileRebuilder.ReplaceTile(empty, MakeSubNav(), 0, 0);
        AssertEqual(1, r.PolyCount, "空 nav 应能加入新多边形。");
        AssertEqual(4, r.VertexCount, "应加入 4 个顶点。");
        AssertEqual(0, r.Stats.RemovedPolys, "空 nav 无可剔除多边形。");

        var nav = MakeNav();
        var r2 = NavMeshTileRebuilder.ReplaceTile(nav, MakeSubNav(), 3, 3);
        AssertEqual(0, r2.Stats.RemovedPolys, "不存在的 tile 不应误删任何多边形。");
        AssertEqual(2, r2.Stats.KeptPolys, "原有 2 个多边形都应保留。");

        var nav2 = MakeNav();
        var noPolys = new GeneratedNavMesh
        {
            Vertices = Array.Empty<Vector3>(), Polygons = Array.Empty<NavPoly>(),
            CellSize = 0.5f, CellHeight = 0.2f
        };
        var r3 = NavMeshTileRebuilder.ReplaceTile(nav2, noPolys, 0, 0);
        AssertEqual(1, r3.Stats.RemovedPolys, "应剔除 tile 内旧多边形。");
        AssertEqual(1, r3.PolyCount, "空 subNav 时只剩保留多边形。");
    }

    /// <summary>守卫与诊断统计自洽。</summary>
    public static void TestReplaceTileGuardsAndDiagnostics()
    {
        bool nullNav = false, nullSub = false, badCell = false, badGrid = false;
        try { NavMeshTileRebuilder.ReplaceTile(null!, MakeSubNav(), 0, 0); }
        catch (ArgumentNullException) { nullNav = true; }
        try { NavMeshTileRebuilder.ReplaceTile(MakeNav(), null!, 0, 0); }
        catch (ArgumentNullException) { nullSub = true; }
        var bad = MakeNav(); bad.CellSize = 0f;
        try { NavMeshTileRebuilder.ReplaceTile(bad, MakeSubNav(), 0, 0); }
        catch (ArgumentOutOfRangeException) { badCell = true; }
        var bad2 = MakeNav(); bad2.HashGridSize = 0;
        try { NavMeshTileRebuilder.ReplaceTile(bad2, MakeSubNav(), 0, 0); }
        catch (ArgumentOutOfRangeException) { badGrid = true; }
        AssertTrue(nullNav && nullSub && badCell && badGrid, "非法输入应显式抛异常。");

        var nav = MakeNav();
        var r = NavMeshTileRebuilder.ReplaceTile(nav, MakeSubNav(), 0, 0);
        AssertEqual(((long)0 << 32) | 0u, r.Stats.TileKey, "tile 哈希键应与 HashKey 同口径。");
        AssertEqual(0, r.Stats.TileX, "应登记 tileX。");
        AssertEqual(0, r.Stats.TileZ, "应登记 tileZ。");
        AssertEqual(r.Stats.TotalEdges,
            r.Stats.IndexMatchedEdges * 2 + r.Stats.GeometryMatchedEdges * 2 + r.Stats.BoundaryEdges,
            "边统计应自洽（每次连接登记两条边）。");
        AssertTrue(r.Stats.WeldTolerance > 0f, "自动焊接容差应为正。");
        var text = r.Stats.Describe();
        AssertTrue(text.Contains("polys=2->2") && text.Contains("crossTile="), "诊断文本应可解析。");
    }

    // ══════════════════════════════════════════════════════════════
    //  4. 端到端接线
    // ══════════════════════════════════════════════════════════════

    /// <summary>RebuildTile 端到端：真实裁剪 → 真实 Build → 真实合并，且 BuildPolyNeighbors 已接线。</summary>
    public static void TestRebuildTileEndToEndWiring()
    {
        var nav = MakeNav();
        var gen = new NavMeshGenerator { Settings = new NavMeshBuildSettings
        {
            VoxelSize = 0.5f, VoxelHeight = 0.5f, AgentRadius = 0.1f,
            AgentHeight = 1f, AgentMaxStep = 0.5f, BuildDetailMesh = false
        } };
        // 覆盖 tile(0,0) 的水平地面（跨边界的三角形会被真实裁剪）。
        var geom = MakeGeom(
            new[] { V(0, 0, 0), V(3, 0, 0), V(0, 0, 3), V(3, 0, 3) },
            new[] { 0, 1, 2, 1, 3, 2 }, new byte[] { 1, 1 });

        var r = gen.RebuildTile(nav, geom, 0, 0);
        AssertTrue(r != null && r.Stats != null, "应返回真实诊断结果（不再是 void 占位）。");
        AssertEqual(0, r.Stats.TileX, "应登记 tileX。");
        AssertEqual(r.PolyCount, r.Stats.KeptPolys + r.Stats.AddedPolys,
            "合并后多边形数应等于保留 + 新增。");
        AssertTrue(r.Stats.RemovedPolys >= 1, "应真实剔除 tile(0,0) 的旧多边形。");
        AssertTrue(nav.SpatialHash.Count > 0, "应重建空间哈希。");
        foreach (var p in nav.Polygons)
        {
            AssertTrue(p.Neighbors != null, "BuildPolyNeighbors 接线后每个多边形应有邻接数组。");
            AssertEqual(p.VertexIndices.Length, p.Neighbors!.Length, "邻接数组应与边一一对应。");
        }
        AssertTrue(r.Stats.Describe().Contains("edges="), "诊断文本应含边统计。");
    }

    /// <summary>Build() 生成的网格现在带有真实邻接数组（BuildPolyNeighbors 不再是空壳）。</summary>
    public static void TestBuildProducesRealNeighborArrays()
    {
        var gen = new NavMeshGenerator { Settings = new NavMeshBuildSettings
        {
            VoxelSize = 0.5f, VoxelHeight = 0.5f, AgentRadius = 0.1f,
            AgentHeight = 1f, AgentMaxStep = 0.5f, BuildDetailMesh = false
        } };
        var geom = MakeGeom(
            new[] { V(0, 0, 0), V(4, 0, 0), V(0, 0, 4), V(4, 0, 4) },
            new[] { 0, 1, 2, 1, 3, 2 }, new byte[] { 1, 1 });
        var nav = gen.Build(geom, gen.Settings);
        AssertTrue(nav != null && nav.Polygons != null, "应产出真实网格。");
        foreach (var p in nav.Polygons)
        {
            AssertTrue(p.Neighbors != null, "每个多边形应有邻接数组。");
            AssertEqual(p.VertexIndices.Length, p.Neighbors!.Length, "邻接数组长度应等于边数。");
            foreach (int n in p.Neighbors)
                AssertTrue(n == -1 || (n >= 0 && n < nav.Polygons.Length), "邻居索引应合法。");
        }
    }

    /// <summary>合并后 SampleHeight 仍可工作，且可重复序列化（数据结构自洽）。</summary>
    public static void TestReplaceTileKeepsNavMeshUsable()
    {
        var nav = MakeNav();
        nav.DetailVertices = new[] { V(0, 0, 0), V(2, 0, 0), V(0, 0, 2) };
        nav.DetailTriangles = new[] { new NavDetailTriangle { V0 = 0, V1 = 1, V2 = 2 } };
        NavMeshTileRebuilder.ReplaceTile(nav, MakeSubNav(), 0, 0);
        nav.Polygons[0].Flags = 0x1234; // 非零 16 位标志，验证序列化宽度对齐
        var h = nav.SampleHeight(0.5f, 0.5f);
        AssertTrue(h.HasValue, "合并后细节网格高度采样仍应可用。");
        AssertTrue(float.IsFinite(h!.Value), "采样高度应为有限值。");
        var gen = new NavMeshGenerator();
        var bytes = gen.Serialize(nav);
        AssertTrue(bytes.Length > 0, "合并结果应仍可序列化。");
        var back = gen.Deserialize(bytes);
        AssertEqual(nav.Polygons.Length, back.Polygons.Length, "序列化往返应保多边形数。");
        AssertEqual(nav.Vertices.Length, back.Vertices.Length, "序列化往返应保顶点数。");
        AssertEqual((ushort)0x1234, back.Polygons[0].Flags, "序列化往返应保 16 位 Flags。");
    }
}
