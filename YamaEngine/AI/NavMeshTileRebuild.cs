// NavMeshTileRebuild.cs — 导航网格局部 tile 重建 / 合并 / 跨 tile 邻居重连的完整 CPU 模块
//
// 背景：NavMeshGenerator.RebuildTile 声明「动态障碍物挪动后局部重建某块区域」，
// 但核心是 TODO：切出 tile 几何 → 生成 subNav → 「把 subNav 合并回 nav，处理跨 tile
// 邻居」从未实现，调用后 nav 完全不变。配套的两处也是原型：
//   * ClipGeometry 是「只保留 AABB 内三角形重心」的粗暴裁剪，跨边界三角形整块丢失；
//   * GetOrAddVert 从目标 List 里按原索引取顶点，注释自己承认「这里有个 bug 风险」；
//   * BuildPolyNeighbors 的边匹配分支是空的（「简化处理：只存第一个邻居」），
//     实际没有写回任何 Neighbors / NeighborPoly。
// 本模块把这条链做成真实可回归的实现：
//   1. ClipGeometryToTile：Sutherland-Hodgman 对 XZ 矩形四半平面裁剪三角形，
//      沿边插值 Y，扇形三角化，量化焊接输出顶点，保留 TriangleAreas；
//   2. ReplaceTile：按 tile 哈希剔除旧多边形，顶点量化焊接（含 3×3×3 邻桶容差），
//      合并 subNav 的多边形 / 细节顶点 / 细节三角形 / DetailMeshRanges 偏移；
//   3. BuildNeighborTopology：先按共享顶点索引的反向边匹配，再对残余边界边用
//      量化端点坐标做几何匹配，写回 Neighbors（与边一一对应）与 NeighborPoly；
//   4. 重建 SpatialHash，输出可观察诊断统计。
//
// 口径：纯 CPU 确定性重建，不涉及 GPU、不涉及流式加载；跨 tile 连接靠边界顶点
// 焊接/量化几何边匹配，不做纸面「声称已连接」。幂等：同 tile 重复重建不累积顶点。
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;

namespace YamaEngine.AI
{
    /// <summary>一次 tile 重建的可观察诊断（不是性能测量）。</summary>
    public sealed class NavMeshTileRebuildStats
    {
        /// <summary>tile 哈希键。</summary>
        public long TileKey { get; internal set; }
        /// <summary>tile 网格坐标。</summary>
        public int TileX { get; internal set; }
        /// <summary>tile 网格坐标。</summary>
        public int TileZ { get; internal set; }
        /// <summary>重建前多边形数。</summary>
        public int OldPolyCount { get; internal set; }
        /// <summary>被剔除的 tile 内旧多边形数。</summary>
        public int RemovedPolys { get; internal set; }
        /// <summary>保留的 tile 外多边形数。</summary>
        public int KeptPolys { get; internal set; }
        /// <summary>来自 subNav 的新多边形数。</summary>
        public int AddedPolys { get; internal set; }
        /// <summary>重建前顶点数。</summary>
        public int OldVertexCount { get; internal set; }
        /// <summary>subNav 顶点被焊接到已有顶点的次数。</summary>
        public int WeldedVertices { get; internal set; }
        /// <summary>subNav 新增顶点数。</summary>
        public int AddedVertices { get; internal set; }
        /// <summary>合并的细节三角形数。</summary>
        public int AddedDetailTriangles { get; internal set; }
        /// <summary>合并的细节网格范围数。</summary>
        public int AddedDetailRanges { get; internal set; }
        /// <summary>邻居拓扑：总边数。</summary>
        public int TotalEdges { get; internal set; }
        /// <summary>按共享顶点索引匹配的连接数。</summary>
        public int IndexMatchedEdges { get; internal set; }
        /// <summary>按量化几何边匹配的连接数。</summary>
        public int GeometryMatchedEdges { get; internal set; }
        /// <summary>仍无邻居的边界边数。</summary>
        public int BoundaryEdges { get; internal set; }
        /// <summary>跨「保留/新增」分界的连接数（真正的跨 tile 重连）。</summary>
        public int CrossTileConnections { get; internal set; }
        /// <summary>顶点焊接容差。</summary>
        public float WeldTolerance { get; internal set; }

        /// <summary>可解析的诊断文本。</summary>
        public string Describe()
        {
            return "tile=" + TileX.ToString(CultureInfo.InvariantCulture) + "," +
                   TileZ.ToString(CultureInfo.InvariantCulture) +
                   " polys=" + OldPolyCount.ToString(CultureInfo.InvariantCulture) + "->" +
                   (KeptPolys + AddedPolys).ToString(CultureInfo.InvariantCulture) +
                   " (removed=" + RemovedPolys.ToString(CultureInfo.InvariantCulture) +
                   " kept=" + KeptPolys.ToString(CultureInfo.InvariantCulture) +
                   " added=" + AddedPolys.ToString(CultureInfo.InvariantCulture) + ")" +
                   " verts=+" + AddedVertices.ToString(CultureInfo.InvariantCulture) +
                   " welded=" + WeldedVertices.ToString(CultureInfo.InvariantCulture) +
                   " detailTri=" + AddedDetailTriangles.ToString(CultureInfo.InvariantCulture) +
                   " detailRanges=" + AddedDetailRanges.ToString(CultureInfo.InvariantCulture) +
                   " edges=" + TotalEdges.ToString(CultureInfo.InvariantCulture) +
                   " match(idx/geo)=" + IndexMatchedEdges.ToString(CultureInfo.InvariantCulture) + "/" +
                   GeometryMatchedEdges.ToString(CultureInfo.InvariantCulture) +
                   " boundary=" + BoundaryEdges.ToString(CultureInfo.InvariantCulture) +
                   " crossTile=" + CrossTileConnections.ToString(CultureInfo.InvariantCulture);
        }
    }

    /// <summary>一次邻居拓扑重建的可观察统计。</summary>
    public sealed class NavMeshNeighborStats
    {
        /// <summary>总边数。</summary>
        public int TotalEdges { get; internal set; }
        /// <summary>按共享顶点索引（反向有序边）匹配的连接数。</summary>
        public int IndexMatchedEdges { get; internal set; }
        /// <summary>按量化端点坐标匹配的连接数。</summary>
        public int GeometryMatchedEdges { get; internal set; }
        /// <summary>仍为 -1 的边界边数。</summary>
        public int BoundaryEdges { get; internal set; }
    }

    /// <summary>tile 重建结果。</summary>
    public sealed class NavMeshTileRebuildResult
    {
        /// <summary>诊断统计。</summary>
        public NavMeshTileRebuildStats Stats { get; internal set; } = new();
        /// <summary>合并后多边形数。</summary>
        public int PolyCount { get; internal set; }
        /// <summary>合并后顶点数。</summary>
        public int VertexCount { get; internal set; }
    }

    /// <summary>
    /// 完整 CPU tile 重建 / 合并 / 跨 tile 邻居重连。所有方法纯 CPU、确定性，
    /// 就地修改传入的 <see cref="GeneratedNavMesh"/>（与 RebuildTile 的语义一致）。
    /// </summary>
    public static class NavMeshTileRebuilder
    {
        private static long OrderedEdgeKey(int a, int b) => ((long)a << 32) | (uint)b;

        private static (long, long, long) Quantize(Vector3 p, float tol)
        {
            float inv = 1f / tol;
            return ((long)MathF.Round(p.X * inv), (long)MathF.Round(p.Y * inv),
                    (long)MathF.Round(p.Z * inv));
        }

        /// <summary>量化坐标顶点焊接器：邻桶查找避免量化边界抖动导致的漏焊。</summary>
        private sealed class VertexWelder
        {
            private readonly List<Vector3> _verts;
            private readonly Dictionary<(long, long, long), List<int>> _buckets = new();
            private readonly float _tol;
            private readonly float _tol2;

            public VertexWelder(List<Vector3> verts, float tol)
            {
                _verts = verts;
                _tol = tol;
                _tol2 = tol * tol;
                for (int i = 0; i < verts.Count; i++) Insert(verts[i], i);
            }

            private void Insert(Vector3 p, int idx)
            {
                var q = Quantize(p, _tol);
                if (!_buckets.TryGetValue(q, out var list)) _buckets[q] = list = new List<int>();
                list.Add(idx);
            }

            /// <summary>返回已有顶点索引或追加新顶点。</summary>
            public int Add(Vector3 p)
            {
                var q = Quantize(p, _tol);
                int best = -1;
                float bestDist = _tol2;
                for (int dz = -1; dz <= 1; dz++)
                for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (!_buckets.TryGetValue((q.Item1 + dx, q.Item2 + dy, q.Item3 + dz), out var list))
                        continue;
                    foreach (int idx in list)
                    {
                        float d = Vector3.DistanceSquared(_verts[idx], p);
                        if (d <= bestDist) { bestDist = d; best = idx; }
                    }
                }
                if (best >= 0) return best;
                int ni = _verts.Count;
                _verts.Add(p);
                Insert(p, ni);
                return ni;
            }
        }

        // ══════════════════════════════════════════════════════════════
        //  1. 真实 tile 几何裁剪
        // ══════════════════════════════════════════════════════════════

        /// <summary>
        /// 把输入三角网格按 XZ AABB 做真实 Sutherland-Hodgman 裁剪（四半平面），
        /// 沿边线性插值 X/Y/Z，输出裁剪后多边形的扇形三角化；顶点按量化容差焊接，
        /// 保留每个原三角形的 TriangleAreas。跨 tile 边界的三角形被切到边界而不是整块丢弃。
        /// </summary>
        public static NavMeshBuildGeometry ClipGeometryToTile(NavMeshBuildGeometry geom,
            Vector3 min, Vector3 max, float weldTolerance = 1e-4f)
        {
            if (geom.Vertices == null || geom.Triangles == null)
                throw new ArgumentException("几何体缺少顶点或三角形数组。", nameof(geom));
            if (geom.Triangles.Length % 3 != 0)
                throw new ArgumentException("三角形索引长度必须是 3 的倍数。", nameof(geom));
            float tol = Math.Max(weldTolerance, 1e-6f);
            float xmin = Math.Min(min.X, max.X), xmax = Math.Max(min.X, max.X);
            float zmin = Math.Min(min.Z, max.Z), zmax = Math.Max(min.Z, max.Z);

            var outVerts = new List<Vector3>();
            var outTris = new List<int>();
            var outAreas = new List<byte>();
            var welder = new VertexWelder(outVerts, tol);

            for (int t = 0; t < geom.Triangles.Length; t += 3)
            {
                int i0 = geom.Triangles[t], i1 = geom.Triangles[t + 1], i2 = geom.Triangles[t + 2];
                if (i0 < 0 || i1 < 0 || i2 < 0 ||
                    i0 >= geom.Vertices.Length || i1 >= geom.Vertices.Length || i2 >= geom.Vertices.Length)
                    continue;
                var poly = new List<Vector3> { geom.Vertices[i0], geom.Vertices[i1], geom.Vertices[i2] };
                poly = ClipHalfPlane(poly, 0, xmin, true);   // x >= xmin
                if (poly.Count < 3) continue;
                poly = ClipHalfPlane(poly, 0, xmax, false);  // x <= xmax
                if (poly.Count < 3) continue;
                poly = ClipHalfPlane(poly, 2, zmin, true);   // z >= zmin
                if (poly.Count < 3) continue;
                poly = ClipHalfPlane(poly, 2, zmax, false);  // z <= zmax
                if (poly.Count < 3) continue;

                byte area = geom.TriangleAreas != null && geom.TriangleAreas.Length > t / 3
                    ? geom.TriangleAreas[t / 3] : (byte)1;
                // 扇形三角化；跳过 XZ 面积退化的三角形。
                int a0 = welder.Add(poly[0]);
                for (int k = 1; k < poly.Count - 1; k++)
                {
                    var a = poly[0]; var b = poly[k]; var c = poly[k + 1];
                    float cross = (b.X - a.X) * (c.Z - a.Z) - (b.Z - a.Z) * (c.X - a.X);
                    if (MathF.Abs(cross) < 1e-9f) continue;
                    int ka = welder.Add(b);
                    int kb = welder.Add(c);
                    if (a0 == ka || ka == kb || a0 == kb) continue;
                    outTris.Add(a0); outTris.Add(ka); outTris.Add(kb);
                    outAreas.Add(area);
                }
            }

            return new NavMeshBuildGeometry
            {
                Vertices = outVerts.ToArray(),
                Triangles = outTris.ToArray(),
                TriangleAreas = outAreas.ToArray()
            };
        }

        /// <summary>对多边形按单个轴对齐半平面做 Sutherland-Hodgman 裁剪。</summary>
        private static List<Vector3> ClipHalfPlane(List<Vector3> input, int axis, float plane, bool keepGreater)
        {
            var output = new List<Vector3>(input.Count + 2);
            for (int i = 0; i < input.Count; i++)
            {
                var cur = input[i];
                var nxt = input[(i + 1) % input.Count];
                float c = axis == 0 ? cur.X : cur.Z;
                float n = axis == 0 ? nxt.X : nxt.Z;
                bool cin = keepGreater ? c >= plane : c <= plane;
                bool nin = keepGreater ? n >= plane : n <= plane;
                if (cin) output.Add(cur);
                if (cin != nin)
                {
                    float denom = n - c;
                    if (MathF.Abs(denom) > 1e-12f)
                    {
                        float t = (plane - c) / denom;
                        output.Add(cur + (nxt - cur) * t);
                    }
                }
            }
            return output;
        }

        // ══════════════════════════════════════════════════════════════
        //  2. 邻居拓扑（索引边 + 量化几何边）
        // ══════════════════════════════════════════════════════════════

        /// <summary>
        /// 真实邻居拓扑：写回每个多边形的 Neighbors（与边一一对应，-1 表示无）与
        /// NeighborPoly（首个邻居，0xFFFF 表示无）。先按「共享顶点索引的反向有序边」
        /// 匹配（ welded 后的同 tile 内部），再对残余边按量化端点坐标做几何匹配
        /// （跨 tile 边界处顶点索引不同但坐标一致的边）。
        /// </summary>
        public static NavMeshNeighborStats BuildNeighborTopology(IReadOnlyList<Vector3> verts,
            IReadOnlyList<NavPoly> polys, float geometricTolerance)
        {
            if (verts == null) throw new ArgumentNullException(nameof(verts));
            if (polys == null) throw new ArgumentNullException(nameof(polys));
            float tol = Math.Max(geometricTolerance, 1e-6f);
            var stats = new NavMeshNeighborStats();

            // 初始化邻接数组
            for (int i = 0; i < polys.Count; i++)
            {
                var p = polys[i];
                int n = p.VertexIndices?.Length ?? 0;
                p.Neighbors = new int[n];
                for (int j = 0; j < n; j++) p.Neighbors[j] = -1;
                p.NeighborPoly = 0xFFFF;
                stats.TotalEdges += n;
            }

            // 第一遍：有序边（方向相反即互为邻居）
            var dirEdges = new Dictionary<long, (int Poly, int Edge)>();
            for (int i = 0; i < polys.Count; i++)
            {
                var vi = polys[i].VertexIndices;
                if (vi == null || vi.Length < 3) continue;
                for (int j = 0; j < vi.Length; j++)
                {
                    int a = vi[j], b = vi[(j + 1) % vi.Length];
                    long rev = OrderedEdgeKey(b, a);
                    if (dirEdges.TryGetValue(rev, out var other) && other.Poly != i &&
                        polys[i].Neighbors![j] == -1 && polys[other.Poly].Neighbors![other.Edge] == -1)
                    {
                        polys[i].Neighbors[j] = other.Poly;
                        polys[other.Poly].Neighbors[other.Edge] = i;
                        stats.IndexMatchedEdges++;
                    }
                    else dirEdges[OrderedEdgeKey(a, b)] = (i, j);
                }
            }

            // 第二遍：残余边按量化端点坐标做几何匹配
            var qIds = new Dictionary<(long, long, long), int>();
            var geoEdges = new Dictionary<long, (int Poly, int Edge)>();
            int nextId = 0;
            for (int i = 0; i < polys.Count; i++)
            {
                var vi = polys[i].VertexIndices;
                if (vi == null || vi.Length < 3) continue;
                for (int j = 0; j < vi.Length; j++)
                {
                    if (polys[i].Neighbors![j] != -1) continue;
                    int a = vi[j], b = vi[(j + 1) % vi.Length];
                    if (a < 0 || b < 0 || a >= verts.Count || b >= verts.Count) continue;
                    int qa = QuantVertexId(verts[a], tol, qIds, ref nextId);
                    int qb = QuantVertexId(verts[b], tol, qIds, ref nextId);
                    if (qa == qb) continue;
                    long rev = OrderedEdgeKey(qb, qa);
                    if (geoEdges.TryGetValue(rev, out var other) && other.Poly != i &&
                        polys[other.Poly].Neighbors![other.Edge] == -1)
                    {
                        polys[i].Neighbors[j] = other.Poly;
                        polys[other.Poly].Neighbors[other.Edge] = i;
                        stats.GeometryMatchedEdges++;
                    }
                    else geoEdges[OrderedEdgeKey(qa, qb)] = (i, j);
                }
            }

            for (int i = 0; i < polys.Count; i++)
            {
                var p = polys[i];
                var nb = p.Neighbors;
                if (nb != null)
                    for (int j = 0; j < nb.Length; j++)
                    {
                        if (nb[j] == -1) stats.BoundaryEdges++;
                        else if (p.NeighborPoly == 0xFFFF) p.NeighborPoly = (ushort)nb[j];
                    }
            }
            return stats;
        }

        private static int QuantVertexId(Vector3 p, float tol,
            Dictionary<(long, long, long), int> ids, ref int next)
        {
            var q = Quantize(p, tol);
            if (ids.TryGetValue(q, out int id)) return id;
            id = next++;
            ids[q] = id;
            return id;
        }

        /// <summary>面向 GeneratedNavMesh 的便捷重载，几何容差默认按 CellSize/4。</summary>
        public static NavMeshNeighborStats BuildNeighborTopology(GeneratedNavMesh nav,
            float? geometricTolerance = null)
        {
            if (nav == null) throw new ArgumentNullException(nameof(nav));
            float tol = geometricTolerance ?? Math.Max(nav.CellSize * 0.25f, 1e-4f);
            var stats = BuildNeighborTopology(nav.Vertices, nav.Polygons, tol);
            return stats;
        }

        // ══════════════════════════════════════════════════════════════
        //  3. 完整 tile 替换
        // ══════════════════════════════════════════════════════════════

        /// <summary>
        /// 真实「把 subNav 合并回 nav，处理跨 tile 邻居」：
        /// 按 tile 哈希剔除旧多边形 → 量化焊接顶点 → 合并多边形与细节网格（含偏移重映射）
        /// → 重建邻居拓扑与 SpatialHash。就地修改 nav。
        /// weldTolerance &lt;= 0 时自动取 max(CellSize*0.01, 1e-4)。
        /// </summary>
        public static NavMeshTileRebuildResult ReplaceTile(GeneratedNavMesh nav,
            GeneratedNavMesh subNav, int tileX, int tileZ, float weldTolerance = 0f)
        {
            if (nav == null) throw new ArgumentNullException(nameof(nav));
            if (subNav == null) throw new ArgumentNullException(nameof(subNav));
            if (nav.Vertices == null || nav.Polygons == null)
                throw new ArgumentException("nav 缺少顶点或多边形数组。", nameof(nav));
            if (subNav.Vertices == null || subNav.Polygons == null)
                throw new ArgumentException("subNav 缺少顶点或多边形数组。", nameof(subNav));
            if (nav.CellSize <= 0f || nav.HashGridSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(nav), "CellSize/HashGridSize 必须为正。");

            float tol = weldTolerance > 0f ? weldTolerance : Math.Max(nav.CellSize * 0.01f, 1e-4f);
            long tileKey = ((long)tileX << 32) | (uint)tileZ;
            var stats = new NavMeshTileRebuildStats
            {
                TileKey = tileKey, TileX = tileX, TileZ = tileZ,
                OldPolyCount = nav.Polygons.Length,
                OldVertexCount = nav.Vertices.Length,
                WeldTolerance = tol
            };

            // 3.1 剔除 tile 内旧多边形，建立 old→new 映射（与 BuildSpatialHash 同口径）
            var keptMap = new int[nav.Polygons.Length];
            var keptPolys = new List<NavPoly>();
            for (int i = 0; i < nav.Polygons.Length; i++)
            {
                long key = nav.HashKey(nav.PolyCenter(i));
                if (key == tileKey) { keptMap[i] = -1; stats.RemovedPolys++; }
                else
                {
                    keptMap[i] = keptPolys.Count;
                    var p = nav.Polygons[i];
                    keptPolys.Add(new NavPoly
                    {
                        Index = p.Index,
                        VertexIndices = (int[])(p.VertexIndices?.Clone() ?? Array.Empty<int>()),
                        Area = p.Area,
                        Flags = p.Flags,
                        NeighborPoly = 0xFFFF,
                        AreaId = p.AreaId,
                        Center = p.Center,
                        BoundingRadius = p.BoundingRadius,
                        TileIndex = p.TileIndex
                    });
                    stats.KeptPolys++;
                }
            }

            // 3.2 顶点焊接（nav 顶点全保留；subNav 顶点按量化容差复用或追加）
            var verts = new List<Vector3>(nav.Vertices);
            int baseVertexCount = verts.Count;
            var welder = new VertexWelder(verts, tol);
            var subVertMap = new int[subNav.Vertices.Length];
            for (int i = 0; i < subNav.Vertices.Length; i++)
                subVertMap[i] = welder.Add(subNav.Vertices[i]);
            // 新增顶点 = 列表实际增长量；其余都是焊接命中（含 subNav 内部互相焊接）。
            stats.AddedVertices = verts.Count - baseVertexCount;
            stats.WeldedVertices = subNav.Vertices.Length - stats.AddedVertices;

            // 3.3 合并多边形
            var polys = keptPolys;
            foreach (var sp in subNav.Polygons)
            {
                var src = sp.VertexIndices ?? Array.Empty<int>();
                var mapped = new int[src.Length];
                bool ok = true;
                for (int k = 0; k < src.Length; k++)
                {
                    if (src[k] < 0 || src[k] >= subVertMap.Length) { ok = false; break; }
                    mapped[k] = subVertMap[src[k]];
                }
                if (!ok || mapped.Length < 3) continue;
                polys.Add(new NavPoly
                {
                    Index = polys.Count,
                    VertexIndices = mapped,
                    Area = sp.Area,
                    Flags = sp.Flags,
                    NeighborPoly = 0xFFFF,
                    AreaId = sp.AreaId,
                    Center = sp.Center,
                    BoundingRadius = sp.BoundingRadius,
                    TileIndex = sp.TileIndex
                });
                stats.AddedPolys++;
            }

            // 3.4 细节网格合并（顶点/三角形索引偏移、范围重映射）
            var detailVerts = new List<Vector3>(nav.DetailVertices ?? Array.Empty<Vector3>());
            int detailVertOffset = detailVerts.Count;
            if (subNav.DetailVertices != null) detailVerts.AddRange(subNav.DetailVertices);
            var detailTris = new List<NavDetailTriangle>(nav.DetailTriangles ?? Array.Empty<NavDetailTriangle>());
            int detailTriOffset = detailTris.Count;
            if (subNav.DetailTriangles != null)
            {
                foreach (var t in subNav.DetailTriangles)
                {
                    detailTris.Add(new NavDetailTriangle
                    {
                        V0 = t.V0 + detailVertOffset,
                        V1 = t.V1 + detailVertOffset,
                        V2 = t.V2 + detailVertOffset
                    });
                    stats.AddedDetailTriangles++;
                }
            }
            var ranges = new Dictionary<int, (int Start, int Count)>();
            if (nav.DetailMeshRanges != null)
                foreach (var kv in nav.DetailMeshRanges)
                    if (kv.Key >= 0 && kv.Key < keptMap.Length && keptMap[kv.Key] >= 0)
                        ranges[keptMap[kv.Key]] = kv.Value;
            if (subNav.DetailMeshRanges != null)
            {
                int subBase = stats.KeptPolys;
                foreach (var kv in subNav.DetailMeshRanges)
                {
                    int newPoly = subBase + kv.Key;
                    if (kv.Key < 0 || newPoly >= polys.Count) continue;
                    ranges[newPoly] = (kv.Value.Start + detailTriOffset, kv.Value.Count);
                    stats.AddedDetailRanges++;
                }
            }

            // 3.5 写回
            nav.Vertices = verts.ToArray();
            nav.Polygons = polys.ToArray();
            nav.DetailVertices = detailVerts.ToArray();
            nav.DetailTriangles = detailTris.ToArray();
            nav.DetailMeshRanges = ranges;

            // 3.6 真实邻居拓扑 + 跨分界连接统计
            var ns = BuildNeighborTopology(nav, Math.Max(nav.CellSize * 0.25f, tol));
            stats.TotalEdges = ns.TotalEdges;
            stats.IndexMatchedEdges = ns.IndexMatchedEdges;
            stats.GeometryMatchedEdges = ns.GeometryMatchedEdges;
            stats.BoundaryEdges = ns.BoundaryEdges;
            int split = stats.KeptPolys;
            for (int i = 0; i < polys.Count; i++)
            {
                var nb = polys[i].Neighbors;
                if (nb == null) continue;
                foreach (int n in nb)
                    if (n >= 0 && ((i < split && n >= split) || (i >= split && n < split)))
                        stats.CrossTileConnections++;
            }

            nav.BuildSpatialHash();
            return new NavMeshTileRebuildResult
            {
                Stats = stats,
                PolyCount = nav.Polygons.Length,
                VertexCount = nav.Vertices.Length
            };
        }
    }
}
