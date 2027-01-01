// YamaModelIntegrationTests.cs — 内置 3D 建模内核与 YamaEngine 真实类型的 CI 回归门禁。
//
// 由 XunitAdapter 反射发现所有 public static void Check*() 方法，随既有
// `dotnet test YamaEngine.Tests`（1559+ 用例）一起在 Windows CI 上真实执行，
// 不依赖 workflow scope、不创建 RHIDevice、不触碰 GPU、不触网。
// 重点：双精度几何 / 精确 BSP-CSG 布尔 / 水密性 / 声明式管道 / SDF 网格化 /
//       STL 往返 / YMMesh<->EditableMesh<->RenderVertex 三层布局。
using System;
using System.IO;
using YamaEngine.Modeling;
using YamaEngine.Rendering;
using YamaModel.Boolean;
using YamaModel.Core;
using YamaModel.Export;
using YamaModel.Implicit;
using YamaModel.Pipe;
using YamaModel.Primitives;

namespace YamaEngine.Tests;

public static class YamaModelIntegrationTests
{
    private static void Near(double actual, double expected, double tol, string what)
    {
        Xunit.Assert.True(Math.Abs(actual - expected) <= tol,
            what + ": expected " + expected.ToString("0.####") + " +- " + tol.ToString("0.####") +
            ", got " + actual.ToString("0.####"));
    }
    private static void Watertight(YMMesh mesh, string what)
    {
        var r = YMValidator.Validate(mesh);
        Xunit.Assert.True(r.IsWatertight, what + ": " + r);
    }

    // ── 内核：原语 / 校验 / 修复 ──────────────────────────────────
    public static void CheckYamaModelBoxTopology()
    {
        var box = YMPrimitives.Box(2, 2, 2);
        Xunit.Assert.Equal(12, box.TriangleCount);
        Near(box.Volume(), 8.0, 1e-9, "box volume");
        Near(box.Bounds().Size.X, 2.0, 1e-9, "box bounds");
        Watertight(box, "box");
    }

    public static void CheckYamaModelAnalyticPrimitives()
    {
        var sphere = YMPrimitives.Sphere(1.0, 24, 16);
        Near(sphere.Volume(), 4.0 * Math.PI / 3.0, 0.2, "sphere volume");
        Watertight(sphere, "sphere");
        var cyl = YMPrimitives.Cylinder(1.0, 2.0, 32);
        Near(cyl.Volume(), 2.0 * Math.PI, 0.15, "cylinder volume");
        Watertight(cyl, "cylinder");
        var torus = YMPrimitives.Torus(2.0, 0.5, 32, 16);
        Near(torus.Volume(), 2 * Math.PI * Math.PI * 2.0 * 0.25, 0.8, "torus volume");
        Watertight(torus, "torus");
        var cone = YMPrimitives.Cone(1.0, 0.0, 2.0, 24);
        Watertight(cone, "cone");
    }

    public static void CheckYamaModelValidatorDetectsHole()
    {
        var box = YMPrimitives.Box(2, 2, 2);
        var broken = box.Clone();
        broken.Triangles.RemoveAt(0);
        Xunit.Assert.True(YMValidator.Validate(broken).BoundaryEdges > 0, "removed triangle creates boundary edges");
        Xunit.Assert.True(YMValidator.Strict(box), "strict accepts valid solid");
        Xunit.Assert.False(YMValidator.Strict(broken), "strict rejects broken solid");
    }

    public static void CheckYamaModelGearWithBore()
    {
        var gear = YMPrimitives.Gear(12, 1.0, 0.5, 1.0);
        Xunit.Assert.True(gear.TriangleCount > 100, "gear tessellation");
        Watertight(gear, "gear with bore");
    }

    // ── 精确布尔 ──────────────────────────────────────────────────
    public static void CheckYamaModelBooleanVolumes()
    {
        var box = YMPrimitives.Box(2, 2, 2);
        var cut = YMBoolean.Subtract(box, YMPrimitives.Box(1, 1, 1));
        Near(cut.Volume(), 7.0, 0.02, "box minus cavity");
        var uni = YMBoolean.Union(YMPrimitives.Box(1, 1, 1),
            YMPrimitives.Box(1, 1, 1).Translate(new YMVector3(2, 0, 0)));
        Near(uni.Volume(), 2.0, 0.02, "disjoint union");
        var inter = YMBoolean.Intersect(YMPrimitives.Box(2, 2, 2),
            YMPrimitives.Box(2, 2, 2).Translate(new YMVector3(1, 0, 0)));
        Near(inter.Volume(), 4.0, 0.02, "overlap intersection");
    }

    public static void CheckYamaModelBooleanWatertight()
    {
        var box = YMPrimitives.Box(2, 2, 2);
        var cyl = YMPrimitives.Cylinder(0.6, 3.0, 24);
        Watertight(YMBoolean.Subtract(box, cyl), "subtract");
        Watertight(YMBoolean.Union(box, cyl.Translate(new YMVector3(3, 0, 0))), "union");
        Watertight(YMBoolean.Intersect(box, cyl), "intersect");
        Watertight(YMBoolean.Batch(new[] { box, box.Translate(new YMVector3(3, 0, 0)) }), "batch union");
    }

    // ── I/O 往返 ─────────────────────────────────────────────────
    public static void CheckYamaModelStlRoundTrip()
    {
        var mesh = YMBoolean.Subtract(YMPrimitives.Box(2, 2, 2), YMPrimitives.Cylinder(0.6, 3.0, 24));
        var bytes = YMExporters.ToStlBinary(mesh);
        Xunit.Assert.Equal(84 + mesh.TriangleCount * 50, bytes.Length);
        var back = YMImporters.FromStlBinary(bytes);
        Xunit.Assert.Equal(mesh.TriangleCount, back.TriangleCount);
        Near(back.Volume(), mesh.Volume(), 1e-3, "STL round-trip volume");
        Watertight(back, "STL round trip");
    }

    public static void CheckYamaModelTextExports()
    {
        var box = YMPrimitives.Box(2, 2, 2);
        Xunit.Assert.Contains("facet normal", YMExporters.ToStlAscii(box));
        Xunit.Assert.Contains("endsolid", YMExporters.ToStlAscii(box));
        Xunit.Assert.Contains("f ", YMExporters.ToObj(box));
    }

    public static void CheckYamaModelGlbExport()
    {
        var mesh = YMBoolean.Subtract(YMPrimitives.Box(2, 2, 2), YMPrimitives.Cylinder(0.6, 3.0, 24));
        var glb = YMGlb.ToGlb(mesh);
        var rep = YMGlb.Inspect(glb);
        Xunit.Assert.True(rep.Valid, "GLB structure must be valid");
        Xunit.Assert.Equal(mesh.TriangleCount, rep.TriangleCount);
        Xunit.Assert.Equal(mesh.TriangleCount * 3, rep.PositionCount);
        Near(rep.Volume, mesh.Volume(), 1e-3, "GLB round-trip volume");
        Xunit.Assert.Equal(4, rep.Mode);
        Xunit.Assert.Equal("YamaModel", rep.Generator);
        Xunit.Assert.Equal(glb.Length, (int)rep.TotalLength);
        Xunit.Assert.True(rep.JsonChunkLength % 4 == 0 && rep.BinChunkLength % 4 == 0);
    }

    public static void CheckYamaModel3mfExport()
    {
        var mesh = YMBoolean.Subtract(YMPrimitives.Box(2, 2, 2), YMPrimitives.Cylinder(0.6, 3.0, 24));
        var data = YM3mf.To3mf(mesh);
        var rep = YM3mf.Inspect(data);
        Xunit.Assert.True(rep.Valid, "3MF OPC + mesh structure must be valid");
        Xunit.Assert.Equal(mesh.TriangleCount, rep.TriangleCount);
        Xunit.Assert.Equal(mesh.VertexCount, rep.VertexCount);
        Near(rep.Volume, mesh.Volume(), 1e-3, "3MF round-trip volume");
        Xunit.Assert.True(rep.Validation.IsWatertight);
        Xunit.Assert.Equal("millimeter", rep.Unit);
        Xunit.Assert.Equal(3, rep.Entries.Length);
        Xunit.Assert.Equal(1, rep.BuildItems);
    }

    public static void CheckYamaModelAnalysis()
    {
        var box = YMPrimitives.Box(2, 2, 2);
        var r = YMAnalysis.Analyze(box);
        Xunit.Assert.Equal(8, r.Vertices);
        Xunit.Assert.Equal(12, r.Triangles);
        Xunit.Assert.Equal(18, r.Edges);
        Xunit.Assert.Equal(2, r.EulerCharacteristic);
        Xunit.Assert.Equal(0, r.Genus);
        Xunit.Assert.Equal(0, r.BoundaryEdges);
        Xunit.Assert.Equal(1, r.Components);
        Near(r.Volume, 8.0, 1e-9, "analysis volume");
        Near(r.SurfaceArea, 24.0, 1e-9, "analysis surface area");
        Near(r.VolumeCentroid.X, 0.0, 1e-9, "analysis centroid");
        Xunit.Assert.Contains("genus=0", YMAnalysis.Describe(box));
        var cleaned = YMRepair.Clean(box);
        Xunit.Assert.True(YMValidator.Validate(cleaned).IsWatertight);
        Xunit.Assert.Equal(box.TriangleCount, cleaned.TriangleCount);
    }

    public static void CheckYamaModelImportRoundTrip()
    {
        var src = YMBoolean.Subtract(YMPrimitives.Box(2, 2, 2), YMPrimitives.Cylinder(0.6, 3.0, 24));
        var glbMesh = YMGlb.Inspect(YMGlb.ToGlb(src)).Mesh;
        var mfMesh = YM3mf.Inspect(YM3mf.To3mf(src)).Mesh;
        Xunit.Assert.True(YMValidator.Validate(glbMesh).IsWatertight, "GLB import mesh watertight");
        Xunit.Assert.True(YMValidator.Validate(mfMesh).IsWatertight, "3MF import mesh watertight");
        Xunit.Assert.Equal(src.TriangleCount, glbMesh.TriangleCount);
        Xunit.Assert.Equal(src.TriangleCount, mfMesh.TriangleCount);
        Near(glbMesh.Volume(), src.Volume(), 1e-3, "GLB import volume");
        Near(mfMesh.Volume(), src.Volume(), 1e-3, "3MF import volume");
        // 导入后再导出仍闭合（CLI import --out 的内核级回归）
        Xunit.Assert.True(YMValidator.Validate(YMImporters.FromStlBinary(YMExporters.ToStlBinary(src))).IsWatertight);
    }

    public static void CheckYamaUIFrameReplay()
    {
        var f = new YamaUI.Rendering.UIRenderList();
        f.PushClip(new YamaUI.Core.UIRect(0, 0, 100, 50));
        f.FillRect(new YamaUI.Core.UIRect(1, 2, 3, 4), YamaUI.Core.UIColor.White);
        f.DrawText("AB", new YamaUI.Core.UIPoint(0, 0), YamaUI.Core.UIColor.White, 7f);
        f.PopClip();
        string json = YamaUI.Rendering.UIFrameReplay.Capture(f);
        Xunit.Assert.True(YamaUI.Rendering.UIFrameReplay.TryReplay(json, out var back));
        Xunit.Assert.Equal(f.Count, back.Count);
        Xunit.Assert.Equal(json, YamaUI.Rendering.UIFrameReplay.Capture(back));
        Xunit.Assert.False(YamaUI.Rendering.UIFrameReplay.TryReplay("{bad", out _));
    }

    public static void CheckYamaModelFingerprintAndLog()
    {
        var box = YMPrimitives.Box(2, 2, 2);
        var cut = YMBoolean.Subtract(box, YMPrimitives.Cylinder(0.6, 3.0, 24));
        Xunit.Assert.Equal(YMFingerprint.Compute(box), YMFingerprint.Compute(box.Clone()));
        Xunit.Assert.NotEqual(YMFingerprint.Compute(box), YMFingerprint.Compute(cut));
        Xunit.Assert.Equal(64, YMFingerprint.Compute(box).Length);
        var log = new YMPipeLog();
        Xunit.Assert.True(log.Append("box(2,2,2)", YMPipe.Eval("box(2,2,2)").Mesh));
        Xunit.Assert.True(log.Append("box(2,2,2) | diff(cylinder(0.6,3))",
            YMPipe.Eval("box(2,2,2) | diff(cylinder(0.6,3))").Mesh));
        Xunit.Assert.True(YMPipeLog.TryLoad(log.ToJson(), out var back));
        Xunit.Assert.True(back.TryReplay(out var mesh, out _));
        Xunit.Assert.Equal(log.FinalFingerprint, YMFingerprint.Compute(mesh));
        Xunit.Assert.True(YMValidator.Validate(mesh).IsWatertight);
    }

    public static void CheckYamaModelMeshOps()
    {
        var box = YMPrimitives.Box(2, 2, 2);
        var mir = YMMeshOps.Mirror(box, 'x');
        Xunit.Assert.True(YMValidator.Validate(mir).IsWatertight);
        Xunit.Assert.True(mir.Volume() > 0);
        Xunit.Assert.True(YMFingerprint.Equivalent(box, YMMeshOps.Mirror(mir, 'x')));
        var arr = YMMeshOps.LinearArray(box, 3, new YMVector3(3, 0, 0));
        Xunit.Assert.True(YMValidator.Validate(arr).IsWatertight);
        Xunit.Assert.Equal(3, YMAnalysis.Analyze(arr).Components);
        var hull = YMMeshOps.ConvexHull(box);
        Xunit.Assert.True(YMValidator.Validate(hull).IsWatertight);
        Xunit.Assert.True(hull.Volume() >= box.Volume() - 1e-6);
        Xunit.Assert.True(YMFingerprint.Equivalent(YMMeshOps.ConvexHull(hull), hull));
        Xunit.Assert.Equal(0, YMMeshOps.ConvexHull(new YMMesh()).TriangleCount);
        foreach (var sc in new[] { "box(2,2,2) | mirror(x) | center()",
                                   "box(2,2,2) | array(3, step=(3,0,0))",
                                   "sphere(1) | hull()" })
        {
            var res = YMPipe.Eval(sc);
            Xunit.Assert.True(res.Ok, "pipe: " + sc);
            Xunit.Assert.True(YMValidator.Validate(res.Mesh!).IsWatertight, "watertight: " + sc);
        }
    }

    public static void CheckYamaModelAdvOps()
    {
        var box = YMPrimitives.Box(2, 2, 2);
        var ch = YMMeshOps2.Chamfer(box, 0.25);
        Xunit.Assert.True(YMValidator.Validate(ch).IsWatertight);
        Xunit.Assert.True(ch.Volume() > 0 && ch.Volume() < box.Volume());
        Xunit.Assert.Equal(0, YMMeshOps2.Chamfer(new YMMesh(), 0.2).TriangleCount);
        var sh = YMMeshOps2.Shell(box, 0.4, 20);
        Xunit.Assert.True(YMValidator.Validate(sh).IsWatertight);
        Xunit.Assert.True(sh.Volume() > 0 && sh.Volume() < box.Volume());
        Xunit.Assert.Equal(0, YMMeshOps2.Shell(box, double.NaN, 20).TriangleCount);
        foreach (var sc in new[] { "box(2,2,2) | chamfer(0.25)", "sphere(1) | shell(0.3)" })
        {
            var r = YMPipe.Eval(sc);
            Xunit.Assert.True(r.Ok, "pipe: " + sc);
            Xunit.Assert.True(YMValidator.Validate(r.Mesh!).IsWatertight, "watertight: " + sc);
        }
    }

    public static void CheckYamaSdfExpr()
    {
        var st = YMSdfExpr.Analyze("sphere(1) & box(0.9,0.9,0.9)");
        Xunit.Assert.Equal(2, st.Primitives);
        Xunit.Assert.Equal(1, st.Operators);
        var m = YMSdfExpr.ToMesh("sphere(1) | box(0.6,0.6,0.6)",
            new YMVector3(-2, -2, -2), new YMVector3(2, 2, 2), 24);
        Xunit.Assert.True(YMValidator.Validate(m).IsWatertight);
        Xunit.Assert.True(m.Volume() > 0);
        Xunit.Assert.Throws<YMSdfExprException>(() => YMSdfExpr.Eval("sphere("));
        Xunit.Assert.Throws<YMSdfExprException>(() => YMSdfExpr.Eval("foo(1)"));
        var r = YMPipe.Eval("sdf(\"sphere(1) - cylinder(0.35,3)\")");
        Xunit.Assert.True(r.Ok);
        Xunit.Assert.True(YMValidator.Validate(r.Mesh!).IsWatertight);
        Xunit.Assert.False(YMPipe.Eval("sdf(\"foo(1)\")").Ok);
    }

    public static void CheckYamaSdfReportAndField()
    {
        var min = new YMVector3(-2, -2, -2); var max = new YMVector3(2, 2, 2);
        var mesh = YMSdfExpr.ToMesh("sphere(1) - cylinder(0.35,3)", min, max, 24);
        var obs = YMSdfReport.Build("sphere(1) - cylinder(0.35,3)", mesh, min, max, 24);
        Xunit.Assert.True(YMSdfReport.TryLoad(YMSdfReport.ToJson(obs), out var back));
        Xunit.Assert.Equal(obs.meshFingerprint, back.meshFingerprint);
        Xunit.Assert.Equal(YMFingerprint.Compute(mesh), back.meshFingerprint);
        Xunit.Assert.True(back.watertight);
        Xunit.Assert.Equal(64, YMSdfReport.Fingerprint("sphere(1)").Length);
        Xunit.Assert.False(YMSdfReport.TryLoad("{\"kind\":\"bogus\"}", out _));
        YMSdf.Field dirty = p =>
        {
            if (p.X > 0.3 && p.Y > 0.3 && p.Z > 0.3) return double.NaN;
            if (p.X < -0.3 && p.Y < -0.3 && p.Z < -0.3) return double.PositiveInfinity;
            if (p.X > 0.5 && p.Y < -0.4 && p.Z > 0.4) return double.NegativeInfinity;
            return p.Length - 0.8;
        };
        var dm = YMSurfaceNets.Generate(dirty, new YMVector3(-1.5,-1.5,-1.5), new YMVector3(1.5,1.5,1.5), 20);
        Xunit.Assert.True(dm.TriangleCount > 0);
        Xunit.Assert.False(double.IsNaN(dm.Volume()) || double.IsInfinity(dm.Volume()));
        foreach (var v in dm.Vertices)
        {
            Xunit.Assert.False(double.IsNaN(v.X) || double.IsInfinity(v.X));
            Xunit.Assert.False(double.IsNaN(v.Y) || double.IsInfinity(v.Y));
            Xunit.Assert.False(double.IsNaN(v.Z) || double.IsInfinity(v.Z));
        }
        var cavity = YMSdfExpr.ToMesh("-sphere(0.6) & box(1.2,1.2,1.2)", min, max, 24);
        Xunit.Assert.Equal(0, YMValidator.Validate(cavity).FlippedPairs);
        Xunit.Assert.Equal(2, YMAnalysis.Analyze(cavity).Components);
    }

    // ── AI 管道 / 事务 / 选择器 ──────────────────────────────────
    public static void CheckYamaModelPipeBuildsSolid()
    {
        var ws = new YMPipeWorkspace();
        Xunit.Assert.True(ws.Eval("box(2,2,2) | diff(cylinder(0.6,3), at=(0,0,0))"), ws.LastMessage);
        Xunit.Assert.NotNull(ws.Current);
        Watertight(ws.Current!, "pipe solid");
        // 圆柱 h=3 贯穿 box(2,2,2)，实际相交高度只有 2（与 YamaModel.Demo 口径一致）。
        Near(ws.Current!.Volume(), 8.0 - Math.PI * 0.36 * 2.0, 0.4, "pipe through-hole volume");
        Xunit.Assert.Contains("watertight", ws.Inspect());
        Xunit.Assert.Equal(1, ws.Revision);
    }

    public static void CheckYamaModelTransactionRollback()
    {
        var ws = new YMPipeWorkspace();
        Xunit.Assert.True(ws.Eval("box(2,2,2)"), ws.LastMessage);
        var before = ws.Current;
        Xunit.Assert.False(ws.Eval("unknown(1)"), "invalid command must fail");
        Xunit.Assert.Same(before, ws.Current);
        Xunit.Assert.True(ws.Rollback(), "explicit rollback");
    }

    public static void CheckYamaModelPipeExportRoundTrip(string tempRoot)
    {
        string path = Path.Combine(tempRoot, "pipe_part.stl");
        var ws = new YMPipeWorkspace();
        Xunit.Assert.True(ws.Eval("box(2,2,2) | diff(cylinder(0.6,3)) | export(" + Quote(path) + ")"), ws.LastMessage);
        Xunit.Assert.True(File.Exists(path), "pipe export created STL");
        var back = YMImporters.ReadStl(path);
        Xunit.Assert.Equal(ws.Current!.TriangleCount, back.TriangleCount);
        Watertight(back, "pipe exported STL");
    }

    private static string Quote(string s) => "" + (char)34 + s.Replace((char)92, (char)47) + (char)34;

    public static void CheckYamaModelSelectors()
    {
        var box = YMPrimitives.Box(2, 2, 2);
        Xunit.Assert.Equal(2, YMSelectors.SelectFaces(box, "top").Count);
        Xunit.Assert.Equal(4, YMSelectors.SelectEdges(box, "vertical").Count);
        Xunit.Assert.Contains("faces=", YMSelectors.Describe(box, "side"));
        Xunit.Assert.True(YMSelectors.SelectVertices(box, "top").Count > 0);
    }

    // ── 隐式曲面 / 对偶轮廓 ──────────────────────────────────────
    public static void CheckYamaModelSdfSurfaceNets()
    {
        var field = YMSdf.SmoothUnion(YMSdf.Sphere(1.0), YMSdf.Sphere(0.7), 0.35);
        var mesh = YMSurfaceNets.Generate(field,
            new YMVector3(-1.8, -1.8, -1.8), new YMVector3(1.8, 1.8, 1.8), 20);
        Xunit.Assert.True(mesh.TriangleCount > 100, "surface nets generated triangles");
        var r = YMValidator.Validate(mesh);
        Xunit.Assert.Equal(0, r.BoundaryEdges);
        Xunit.Assert.Equal(0, r.NonManifoldEdges);
        Xunit.Assert.True(mesh.Volume() > 2.0, "sdf volume positive");
    }

    // ── 与 YamaEngine 真实类型的桥 ───────────────────────────────
    public static void CheckYamaEngineBridgeEditableMesh()
    {
        var mesh = YMBoolean.Subtract(YMPrimitives.Box(2, 2, 2), YMPrimitives.Cylinder(0.6, 3.0, 24));
        var em = YamaModelBridge.ToEditableMesh(mesh);
        Xunit.Assert.Equal(mesh.VertexCount, em.Vertices.Count);
        Xunit.Assert.Equal(mesh.TriangleCount, em.Faces.Count);
        Xunit.Assert.Empty(em.Validate());
        var back = YamaModelBridge.FromEditableMesh(em);
        Watertight(back, "EditableMesh -> YMMesh");
    }

    public static void CheckYamaEngineBridgeRenderVertexLayout()
    {
        var mesh = YMPrimitives.Box(2, 2, 2);
        var verts = YamaModelBridge.ToRenderVertices(mesh);
        var idx = YamaModelBridge.ToRenderIndices(mesh);
        Xunit.Assert.Equal(mesh.VertexCount, verts.Length);
        Xunit.Assert.Equal(mesh.TriangleCount * 3, idx.Length);
        Xunit.Assert.Equal(48, RenderVertex.SizeInBytes);
        Xunit.Assert.Equal((uint)idx.Length, (uint)(mesh.TriangleCount * 3));
    }

    public static void CheckYamaEngineBridgePipeToVertices()
    {
        var result = YMPipe.Eval("box(2,2,2) | diff(cylinder(0.6,3))");
        Xunit.Assert.True(result.Ok, string.Join(" | ", result.Log));
        Xunit.Assert.NotNull(result.Mesh);
        var verts = YamaModelBridge.ToRenderVertices(result.Mesh!);
        Xunit.Assert.True(verts.Length > 0, "pipe mesh -> engine vertices");
        Xunit.Assert.Contains("indices=", YamaModel.Bridge.YamaModelSceneBinding.Describe(result.Mesh!));
    }

    public static void CheckYamaBridgeSmokeCheck()
    {
        Xunit.Assert.Equal(0, YamaModel.Bridge.YamaModelSceneBinding.SmokeCheck());
    }
    /// <summary>聚合诊断：把全部内核检查的失败项一次性暴露到 CI 注解（::error:: + csc problem matcher）。</summary>
    public static void TestYamaModelAllChecks()
    {
        var checks = new (string Name, Action Run)[]
        {
            ("BoxTopology", CheckYamaModelBoxTopology),
            ("AnalyticPrimitives", CheckYamaModelAnalyticPrimitives),
            ("ValidatorDetectsHole", CheckYamaModelValidatorDetectsHole),
            ("GearWithBore", CheckYamaModelGearWithBore),
            ("BooleanVolumes", CheckYamaModelBooleanVolumes),
            ("BooleanWatertight", CheckYamaModelBooleanWatertight),
            ("StlRoundTrip", CheckYamaModelStlRoundTrip),
            ("GlbExport", CheckYamaModelGlbExport),
            ("3mfExport", CheckYamaModel3mfExport),
            ("Analysis", CheckYamaModelAnalysis),
            ("ImportRoundTrip", CheckYamaModelImportRoundTrip),
            ("UIFrameReplay", CheckYamaUIFrameReplay),
            ("FingerprintAndLog", CheckYamaModelFingerprintAndLog),
            ("MeshOps", CheckYamaModelMeshOps),
            ("AdvOps", CheckYamaModelAdvOps),
            ("SdfExpr", CheckYamaSdfExpr),
            ("SdfReportAndField", CheckYamaSdfReportAndField),
            ("TextExports", CheckYamaModelTextExports),
            ("PipeBuildsSolid", CheckYamaModelPipeBuildsSolid),
            ("TransactionRollback", CheckYamaModelTransactionRollback),
            ("Selectors", CheckYamaModelSelectors),
            ("SdfSurfaceNets", CheckYamaModelSdfSurfaceNets),
            ("EngineBridgeEditableMesh", CheckYamaEngineBridgeEditableMesh),
            ("EngineBridgeRenderVertexLayout", CheckYamaEngineBridgeRenderVertexLayout),
            ("EngineBridgePipeToVertices", CheckYamaEngineBridgePipeToVertices),
            ("BridgeSmokeCheck", CheckYamaBridgeSmokeCheck)
        };
        int fails = 0;
        string failedNames = "";
        foreach (var c in checks)
        {
            try { c.Run(); }
            catch (Exception ex)
            {
                fails++;
                failedNames += c.Name + "; ";
                string msg = c.Name + " => " + ex.Message.Replace('\n', ' ');
                Console.WriteLine("::error::YamaModel check failed: " + msg);
                Console.Error.WriteLine("YamaEngine.Tests/YamaModelIntegrationTests.cs(1,1): error YMTEST: " + msg);
            }
        }
        Xunit.Assert.True(fails == 0, fails + " / " + checks.Length + " YamaModel checks failed: " + failedNames);
    }

}
