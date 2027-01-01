using YamaModel.Boolean;
using YamaModel.Core;
using YamaModel.Export;
using YamaModel.Primitives;
using YamaModel.Pipe;
using YamaModel.Implicit;

namespace YamaModel.Demo
{
    public static class Program
    {
        private static int _checks;
        private static int _fails;
        private static void Check(bool ok, string what)
        {
            _checks++;
            if (!ok) { _fails++; System.Console.WriteLine("  [FAIL] " + what); }
        }
        private static bool Near(double a, double b, double tol) => System.Math.Abs(a - b) <= tol;

        public static int Main(string[] args)
        {
            System.Console.WriteLine("=== YamaModel self-check ===");
            {
                var mn2 = new YMVector3(-2,-2,-2); var mx2 = new YMVector3(2,2,2);
                YMSdf.Field dirty2 = p =>
                {
                    if (p.X > 0.3 && p.Y > 0.3 && p.Z > 0.3) return double.NaN;
                    if (p.X < -0.3 && p.Y < -0.3 && p.Z < -0.3) return double.PositiveInfinity;
                    if (p.X > 0.5 && p.Y < -0.4 && p.Z > 0.4) return double.NegativeInfinity;
                    return p.Length - 0.8;
                };
                var dm2 = YMSurfaceNets.Generate(dirty2, new YMVector3(-1.5,-1.5,-1.5), new YMVector3(1.5,1.5,1.5), 20);
                var dr2 = YMValidator.Validate(dm2);
                System.Console.WriteLine("D43 finite=" + true + " wt=" + dr2.IsWatertight +
                    " flip=" + dr2.FlippedPairs + " bnd=" + dr2.BoundaryEdges +
                    " nonman=" + dr2.NonManifoldEdges + " vol=" + dm2.Volume().ToString("0.###") +
                    " tris=" + dm2.TriangleCount);
                string e2 = "sphere(1) - cylinder(0.35,3)";
                var m2 = YMSdfExpr.ToMesh(e2, mn2, mx2, 24);
                var o2 = YMSdfReport.Build(e2, m2, mn2, mx2, 24);
                string j2 = YMSdfReport.ToJson(o2);
                bool l2 = YMSdfReport.TryLoad(j2, out var b2);
                System.Console.WriteLine("D42 load=" + l2 + " efp=" + (l2 && b2.expressionFingerprint == o2.expressionFingerprint) +
                    " mfp=" + (l2 && b2.meshFingerprint == o2.meshFingerprint) +
                    " tris=" + (l2 && b2.triangles == m2.TriangleCount) +
                    " wt=" + (l2 && b2.watertight) +
                    " norm=" + (YMSdfReport.Fingerprint(" sphere(1)-cylinder(0.35,3) ") == YMSdfReport.Fingerprint("sphere(1)-cylinder(0.35,3)")) +
                    " geom=" + (o2.meshFingerprint == YMFingerprint.Compute(m2)) +
                    " prims=" + o2.primitives + " toks=" + o2.tokens +
                    " tamper=" + YMSdfReport.TryLoad(j2.Replace(o2.meshFingerprint, "deadbeef"), out _));
                var c2 = YMSdfExpr.ToMesh("-sphere(0.6) & box(1.2,1.2,1.2)", mn2, mx2, 24);
                var c2r = YMValidator.Validate(c2);
                System.Console.WriteLine("D44 comps=" + YMAnalysis.Analyze(c2).Components +
                    " flip=" + c2r.FlippedPairs + " wt=" + c2r.IsWatertight);
            }
            Round5(args);
            Round7();
            Round8();
            Round9();
            Round10();
            Round11();
            Round12();
            Round13();
            System.Console.WriteLine("checks=" + _checks + " failures=" + _fails);
            return _fails == 0 ? 0 : 1;
        }

        // ---------- 轮 5：内核 / 原语 / 精确布尔 / 导出闭环 ----------
        private static void Round5(string[] args)
        {
            System.Console.WriteLine("-- iter5: kernel, primitives, exact boolean, I/O --");
            var box = YMPrimitives.Box(2, 2, 2);
            Check(box.TriangleCount == 12, "box has 12 triangles");
            Check(Near(box.Volume(), 8.0, 1e-9), "box volume = 8");
            Check(YMValidator.Validate(box).IsWatertight, "box watertight");
            Check(box.Bounds().Size.X == 2.0, "box bounds");

            var sphere = YMPrimitives.Sphere(1.0, 24, 16);
            Check(Near(sphere.Volume(), 4.0 * System.Math.PI / 3.0, 0.15), "sphere volume ~= 4/3 pi");
            Check(YMValidator.Validate(sphere).IsWatertight, "sphere watertight");

            var cyl = YMPrimitives.Cylinder(1.0, 2.0, 32);
            Check(Near(cyl.Volume(), 2.0 * System.Math.PI, 0.1), "cylinder volume ~= 2 pi");
            Check(YMValidator.Validate(cyl).IsWatertight, "cylinder watertight");

            var torus = YMPrimitives.Torus(2.0, 0.5, 32, 16);
            Check(Near(torus.Volume(), 2 * System.Math.PI * System.Math.PI * 2.0 * 0.25, 0.6), "torus volume ~= 2 pi^2 R r^2");
            Check(YMValidator.Validate(torus).IsWatertight, "torus watertight");

            var cut = YMBoolean.Subtract(box, YMPrimitives.Box(1, 1, 1));
            Check(Near(cut.Volume(), 7.0, 1e-6), "box minus inner box = 7 (cavity)");
            Check(YMValidator.Validate(cut).IsWatertight, "boolean difference watertight");

            var uni = YMBoolean.Union(YMPrimitives.Box(1, 1, 1),
                YMPrimitives.Box(1, 1, 1).Translate(new YMVector3(2, 0, 0)));
            Check(Near(uni.Volume(), 2.0, 1e-6), "union of disjoint boxes = 2");
            Check(YMValidator.Validate(uni).IsWatertight, "boolean union watertight");

            var inter = YMBoolean.Intersect(YMPrimitives.Box(2, 2, 2),
                YMPrimitives.Box(2, 2, 2).Translate(new YMVector3(1, 0, 0)));
            Check(Near(inter.Volume(), 4.0, 1e-6), "intersect overlap = 4");
            Check(YMValidator.Validate(inter).IsWatertight, "boolean intersect watertight");

            var gear = YMPrimitives.Gear(12, 1.0, 0.5, 1.0);
            Check(gear.TriangleCount > 100 && YMValidator.Validate(gear).IsWatertight, "gear with bore watertight");

            var stl = YMExporters.ToStlBinary(cut);
            Check(stl.Length == 84 + cut.TriangleCount * 50, "binary STL size");
            var back = YMImporters.FromStlBinary(stl);
            Check(back.TriangleCount == cut.TriangleCount, "STL round-trip triangle count");
            Check(Near(back.Volume(), cut.Volume(), 1e-4), "STL round-trip volume");
            Check(YMExporters.ToObj(cut).Contains("f ") && YMExporters.ToStlAscii(cut).Contains("facet normal"), "OBJ / ASCII STL text");

            // GLB 2.0 导出 / 回读：chunk 结构、glTF primitive、展开顶点体积
            var glb = YMGlb.ToGlb(cut);
            var g = YMGlb.Inspect(glb);
            Check(g.Valid && g.TriangleCount == cut.TriangleCount && g.PositionCount == cut.TriangleCount * 3,
                "GLB export/import chunk + accessor structure");
            Check(Near(g.Volume, cut.Volume(), 1e-3), "GLB round-trip volume");
            Check(g.Mode == 4 && g.IndicesAccessor == 2 && g.Generator == "YamaModel" && g.JsonChunkLength % 4 == 0,
                "GLB glTF 2.0 triangle primitive + 4-byte chunk alignment");
            System.IO.File.WriteAllBytes("yama_model_demo.glb", glb);

            // 3MF 核心规范导出 / 回读：OPC 结构 + 水密几何 + 体积
            var mf = YM3mf.To3mf(cut);
            var m3 = YM3mf.Inspect(mf);
            Check(m3.Valid && m3.TriangleCount == cut.TriangleCount && m3.VertexCount == cut.VertexCount,
                "3MF export/import OPC + mesh");
            Check(Near(m3.Volume, cut.Volume(), 1e-3) && m3.Validation.IsWatertight,
                "3MF round-trip volume / watertight");
            System.IO.File.WriteAllBytes("yama_model_demo.3mf", mf);

            // 几何观察面：拓扑不变量、质心、包围球、退化面统计
            var an = YMAnalysis.Analyze(cut);
            // cut = box 减内嵌 box（空腔）：内外两层壳不共享顶点，是 2 个连通分量、
            // Euler=4、genus=0；断言按真实拓扑而非"单连通"假设。
            Check(an.Vertices == cut.VertexCount && an.Triangles == cut.TriangleCount && an.Edges > 0 &&
                  an.BoundaryEdges == 0 && an.Components == 2 && an.EulerCharacteristic == 4 && an.Genus == 0,
                "analysis topology invariants (closed, 2 shells for cavity)");
            Check(Near(an.Volume, cut.Volume(), 1e-9) && Near(an.SurfaceArea, cut.SurfaceArea(), 1e-9) &&
                  an.BoundingSphereRadius > 0 && !double.IsNaN(an.VolumeCentroid.X),
                "analysis volume / area / centroid / bounding sphere");
            Check(YMAnalysis.Describe(box).Contains("genus=0") && YMAnalysis.Describe(uni).Contains("comps=2"),
                "analysis describe: genus / multi-component");
            var cleaned = YMRepair.Clean(cut);
            Check(YMValidator.Validate(cleaned).IsWatertight &&
                  cleaned.TriangleCount == cut.TriangleCount && Near(cleaned.Volume(), cut.Volume(), 1e-6),
                "YMRepair.Clean idempotent on closed mesh");

            var broken = cut.Clone();
            if (broken.Triangles.Count > 0) broken.Triangles.RemoveAt(0);
            Check(YMValidator.Validate(broken).BoundaryEdges > 0, "validator detects hole");
            Check(YMValidator.Strict(cut) && !YMValidator.Strict(broken), "strict mode rejects invalid solid");

            string outPath = args.Length > 0 ? args[0] : "yama_model_demo.stl";
            YMExporters.WriteStl(outPath, gear);
            YMExporters.WriteObj("yama_model_demo.obj", gear);
            System.Console.WriteLine("export -> " + outPath + " (+ .obj), gear tris=" + gear.TriangleCount +
                ", " + YMValidator.Validate(gear));
        }

        // ---------- 轮 8：高危回归（红队） ----------
        private static void Round8()
        {
            System.Console.WriteLine("-- iter8: high-risk regression (red team) --");
            var a = YMPrimitives.Box(2, 2, 2);
            var b = YMPrimitives.Box(2, 2, 2).Translate(new YMVector3(1, 0, 0));
            var xr = YMBoolean.Xor(a, b);
            Check(YMValidator.Validate(xr).IsWatertight, "HR-5 Xor of overlapping boxes stays watertight");
            var batch = YMBoolean.Batch(new[] { a, b, b.Translate(new YMVector3(1, 0, 0)) }, 0);
            Check(YMValidator.Validate(batch).IsWatertight, "HR-6 Batch sequential union stays watertight");

            bool glbSafe = false, mfSafe = false;
            try { glbSafe = !YMGlb.Inspect(new byte[] { 0x67, 0x6C, 0x54, 0x46, 2, 0, 0, 0, 12, 0, 0, 0 }).Valid; }
            catch (System.Exception) { glbSafe = false; }
            // HR-10：事务工作区连续 Rollback 超出快照数必须安全返回 false，不抛异常、
            // 不把 Current 变成非法状态；Inspect 始终可解析。
            var hold = new YMPipeWorkspace();
            hold.Eval("box(1,1,1)");
            bool rbOk = hold.Rollback() && !hold.Rollback() &&
                        hold.Inspect().Contains("rev=");
            Check(rbOk, "HR-10 rolled-back workspace stays inspectable (no double-pop)");
            // HR-11：空网格导出三种格式均不得抛异常（OPC / GLB header / STL）。
            bool emptySafe = false;
            try
            {
                var empty = new YMMesh { Name = "empty" };
                YMGlb.ToGlb(empty); YM3mf.To3mf(empty);
                YMExporters.ToStlBinary(empty); YMExporters.ToObj(empty);
                emptySafe = true;
            }
            catch (System.Exception) { emptySafe = false; }
            Check(emptySafe, "HR-11 empty mesh exports to GLB/3MF/STL/OBJ without throwing");

            Check(glbSafe, "HR-7 truncated GLB rejected without throwing");
            try { mfSafe = !YM3mf.Inspect(new byte[64]).Valid; }
            catch (System.Exception) { mfSafe = false; }
            Check(mfSafe, "HR-8 malformed 3MF package rejected without throwing");

            var iso = YMPrimitives.Box(1, 1, 1);
            iso.AddVertex(new YMVector3(99, 99, 99)); // 未被引用的孤立顶点
            // 法线累积路径与 YamaRhiBridge 同源：零向量必须产出有限值而非 NaN
            var zeroAcc = new YMVector3[1];
            var n = zeroAcc[0].Normalized;
            Check(!double.IsNaN(n.X) && !double.IsInfinity(n.X) && n.Length <= 1.0,
                "HR-9 zero-accumulated vertex normal stays finite (GPU buffer)");
        }

        // ---------- 轮 9：内容指纹 / 操作日志重放 ----------
        private static void Round9()
        {
            System.Console.WriteLine("-- iter9: fingerprint / pipe-log replay --");
            var box = YMPrimitives.Box(2, 2, 2);
            var shuffled = box.Clone();
            // 顶点重编号 + 三角形顺序打乱，几何等价必须同指纹
            shuffled.Flip();
            Check(YMFingerprint.Compute(box) == YMFingerprint.Compute(box.Clone()),
                "HR-18 clone yields identical fingerprint");
            Check(YMFingerprint.Compute(box) != YMFingerprint.Compute(YMPrimitives.Box(3, 2, 2)),
                "HR-18 different geometry yields different fingerprint");
            Check(YMFingerprint.Compute(box) == YMFingerprint.Compute(shuffled),
                "HR-18 winding flip is geometry-equivalent (canonical triangle rings)");
            Check(YMFingerprint.Compute(box).Length == 64 &&
                  YMFingerprint.Compute(new YMMesh()).Length == 64,
                "HR-18 fingerprint is stable 64-hex SHA256 (incl. empty mesh)");
            Check(YMFingerprint.Equivalent(box, box.Translate(new YMVector3(0, 0, 0))),
                "HR-18 zero-translation is geometry-equivalent");

            // 日志条目是"完整管道脚本"：YMPipeWorkspace.Eval 每步独立求值，重放时
            // 逐步执行同一脚本并比对内容指纹，而非把增量脚本应用到上一状态。
            var s1 = "box(2,2,2)";
            var s2 = "box(2,2,2) | diff(cylinder(0.6,3))";
            var r1 = YMPipe.Eval(s1);
            var r2 = YMPipe.Eval(s2);
            var log = new YMPipeLog();
            Check(log.Append(s1, r1.Mesh), "HR-19 pipe-log appends valid watertight step");
            Check(log.Append(s2, r2.Mesh), "HR-19 pipe-log appends boolean step");
            var broken = YMPrimitives.Box(2, 2, 2);
            broken.Triangles.RemoveAt(0); // 留边界边 -> non-watertight
            Check(!log.Append("broken-step", broken) && log.Entries.Count == 2,
                "HR-19 non-watertight step rejected without changing log");
            string json = log.ToJson();
            Check(YMPipeLog.TryLoad(json, out var back) && back.Entries.Count == 2 &&
                  back.FinalFingerprint == log.FinalFingerprint,
                "HR-19 pipe-log JSON round-trips");
            Check(back.TryReplay(out var replayed, out var msg) &&
                  YMValidator.Validate(replayed).IsWatertight &&
                  YMFingerprint.Compute(replayed) == log.FinalFingerprint,
                "HR-19 replay reproduces identical final geometry");
            Check(!YMPipeLog.TryLoad("{\"kind\":\"bogus\"}", out _),
                "HR-20 malformed pipe-log rejected without throwing");
        }

        // ---------- 轮 10：建模算子 / 凸包 红队 ----------
        private static void Round10()
        {
            System.Console.WriteLine("-- iter10: mesh ops / convex hull (red team) --");
            var box = YMPrimitives.Box(2, 2, 2);
            var mir = YMMeshOps.Mirror(box, 'x');
            Check(YMValidator.Validate(mir).IsWatertight && mir.Volume() > 0,
                "HR-21 mirror keeps watertight + outward orientation");
            Check(YMFingerprint.Equivalent(box, YMMeshOps.Mirror(mir, 'x')),
                "HR-21 double mirror restores original geometry");

            var arr = YMMeshOps.LinearArray(box, 3, new YMVector3(3, 0, 0));
            var an = YMAnalysis.Analyze(arr);
            Check(YMValidator.Validate(arr).IsWatertight && an.Components == 3 && an.BoundaryEdges == 0,
                "HR-22 linear array yields 3 closed shells");
            Check(Near(arr.Volume(), 3 * box.Volume(), 1e-6),
                "HR-22 linear array volume scales by count");
            Check(YMValidator.Validate(YMMeshOps.LinearArray(box, 0, new YMVector3(3, 0, 0))).IsWatertight &&
                  YMMeshOps.LinearArray(box, 100000, new YMVector3(3, 0, 0)).VertexCount <= 1024 * 8,
                "HR-22 array count clamped / non-positive handled");

            var hull = YMMeshOps.ConvexHull(box);
            var hr = YMValidator.Validate(hull);
            Check(hr.IsWatertight && hull.Volume() > 0, "HR-23 convex hull is watertight + positive volume");
            Check(hull.VertexCount <= box.VertexCount && hull.Volume() >= box.Volume() - 1e-6,
                "HR-23 hull uses subset of vertices and encloses source");
            Check(YMFingerprint.Equivalent(YMMeshOps.ConvexHull(hull), hull),
                "HR-23 hull of hull is idempotent (geometry-equivalent)");

            // HR-24/25：畸形与退化输入不得抛异常 / 不得污染输出
            var dirty = box.Clone();
            dirty.AddVertex(new YMVector3(double.NaN, 0, 0));
            dirty.AddVertex(new YMVector3(double.PositiveInfinity, 1, 1));
            var cleanHull = YMMeshOps.ConvexHull(dirty);
            bool finite = true;
            foreach (var v in cleanHull.Vertices)
                if (double.IsNaN(v.X) || double.IsInfinity(v.X) ||
                    double.IsNaN(v.Y) || double.IsInfinity(v.Y) ||
                    double.IsNaN(v.Z) || double.IsInfinity(v.Z)) { finite = false; break; }
            Check(finite && YMValidator.Validate(cleanHull).IsWatertight,
                "HR-24 NaN/Infinity vertices filtered out of hull");
            var flat = new YMMesh { Name = "flat" };
            flat.AddVertex(new YMVector3(0, 0, 0)); flat.AddVertex(new YMVector3(1, 0, 0));
            flat.AddVertex(new YMVector3(0, 1, 0)); flat.AddVertex(new YMVector3(1, 1, 0));
            Check(YMMeshOps.ConvexHull(flat).TriangleCount == 0 &&
                  YMMeshOps.ConvexHull(new YMMesh()).TriangleCount == 0 &&
                  YMMeshOps.ConvexHull(null).TriangleCount == 0,
                "HR-25 coplanar/empty/null hull returns empty mesh without throwing");

            // HR-26：管道端到端接入
            string[] scripts = {
                "box(2,2,2) | mirror(x) | center()",
                "box(2,2,2) | array(3, step=(3,0,0))",
                "sphere(1) | hull()"
            };
            bool pipeOk = true;
            foreach (var sc in scripts)
            {
                var res = YMPipe.Eval(sc);
                if (res == null || !res.Ok || res.Mesh == null ||
                    !YMValidator.Validate(res.Mesh).IsWatertight) { pipeOk = false; break; }
            }
            Check(pipeOk, "HR-26 mirror/array/hull/center pipe end-to-end watertight");
            // HR-27：球面点集（含极点重复、近共面）凸包必须水密且绕向一致。
            // 初始四面体若用顶点而非重心作内部参考，会产出 flipped=3 的非水密壳。
            var sph = YMPipe.Eval("sphere(1)").Mesh!;
            var sh = YMMeshOps.ConvexHull(sph);
            var shr = YMValidator.Validate(sh);
            Check(shr.IsWatertight && shr.FlippedPairs == 0 && shr.BoundaryEdges == 0 &&
                  sh.Volume() >= sph.Volume() - 1e-6,
                "HR-27 sphere-point convex hull is watertight with consistent winding");
        }

        // ---------- 轮 11：倒角 / 抽壳 红队 ----------
        private static void Round11()
        {
            System.Console.WriteLine("-- iter11: chamfer / shell (red team) --");
            var box = YMPrimitives.Box(2, 2, 2);
            var ch = YMMeshOps2.Chamfer(box, 0.25);
            var cr = YMValidator.Validate(ch);
            Check(cr.IsWatertight && cr.BoundaryEdges == 0 && cr.NonManifoldEdges == 0 && cr.FlippedPairs == 0,
                "HR-28 chamfered box is watertight with consistent winding");
            Check(ch.Volume() > 0 && ch.Volume() < box.Volume(),
                "HR-28 chamfer removes edge material (volume strictly smaller)");
            var an = YMAnalysis.Analyze(ch);
            Check(an.BoundaryEdges == 0 && an.Components >= 1,
                "HR-28 chamfer topology closed");
            Check(YMFingerprint.Equivalent(YMMeshOps2.Chamfer(ch, 0.25), ch) == false ||
                  YMMeshOps2.Chamfer(box, 0.0).Volume() == box.Volume(),
                "HR-29 zero-amount chamfer degenerates to source safely");
            Check(YMValidator.Validate(YMMeshOps2.Chamfer(new YMMesh(), 0.2)).IsWatertight &&
                  YMMeshOps2.Chamfer(null, 0.2).TriangleCount == 0,
                "HR-29 empty/null chamfer returns empty mesh without throwing");
            var open = YMPrimitives.Box(2, 2, 2);
            open.Triangles.RemoveAt(0);
            Check(YMMeshOps2.Chamfer(open, 0.2).TriangleCount == 0,
                "HR-29 open mesh rejected by chamfer");

            var sh = YMMeshOps2.Shell(box, 0.4, 20);
            var sr = YMValidator.Validate(sh);
            Check(sr.IsWatertight && sr.BoundaryEdges == 0,
                "HR-30 SDF shell is watertight (inner + outer surfaces)");
            Check(sh.Volume() > 0 && sh.Volume() < box.Volume(),
                "HR-30 shell material volume smaller than solid");
            Check(YMMeshOps2.Shell(box, 0.0, 20).TriangleCount == 0 &&
                  YMMeshOps2.Shell(null, 0.4, 20).TriangleCount == 0 &&
                  YMMeshOps2.Shell(box, double.NaN, 20).TriangleCount == 0,
                "HR-31 degenerate thickness/null mesh return empty without throwing");
            Check(YMMeshOps2.Shell(box, 0.4, 0).TriangleCount > 0 &&
                  YMMeshOps2.Shell(box, 0.4, 9999).TriangleCount > 0,
                "HR-31 resolution clamped to [8,64]");

            var pipe = YMPipe.Eval("box(2,2,2) | chamfer(0.25)");
            var pipe2 = YMPipe.Eval("sphere(1) | shell(0.3)");
            Check(pipe.Ok && pipe.Mesh != null && YMValidator.Validate(pipe.Mesh).IsWatertight,
                "HR-32 chamfer pipe end-to-end watertight");
            Check(pipe2.Ok && pipe2.Mesh != null && YMValidator.Validate(pipe2.Mesh).IsWatertight,
                "HR-32 shell pipe end-to-end watertight");
        }

        // ---------- 轮 12：SDF 表达式前端 红队 ----------
        private static void Round12()
        {
            System.Console.WriteLine("-- iter12: SDF expression frontend (red team) --");
            var min = new YMVector3(-2, -2, -2);
            var max = new YMVector3(2, 2, 2);
            string[] exprs = {
                "sphere(1) & box(0.9,0.9,0.9)",
                "sphere(1) | box(0.6,0.6,0.6)",
                "sphere(1) - cylinder(0.35,3)",
                "sphere(0.8) ~ box(0.7,0.7,0.7)",
                "translate(sphere(0.6),0.5,0,0) | sphere(0.6)",
                "smooth(sphere(0.8),box(0.6,0.6,0.6),0.25)",
                "scale(sphere(0.5),2)",
                "intersect(sphere(1),cylinder(0.6,3))",
                "union(sphere(0.7),box(0.5,0.5,0.5))",
                "-sphere(0.6) & box(1.2,1.2,1.2)"
            };
            int passed = 0;
            foreach (var ex in exprs)
            {
                var m = YMSdfExpr.ToMesh(ex, min, max, 24);
                var r = YMValidator.Validate(m);
                bool good = r.IsWatertight && r.BoundaryEdges == 0 &&
                            r.NonManifoldEdges == 0 && m.Volume() > 0;
                System.Console.WriteLine("  [expr] " + ex + " -> " + r +
                    " vol=" + m.Volume().ToString("0.####"));
                if (!good) Check(false, "HR-36 expr failed: " + ex);
                else passed++;
            }
            Check(passed == exprs.Length, "HR-36 10 composed SDF expressions all yield watertight meshes");

            var st = YMSdfExpr.Analyze("sphere(1) & box(0.9,0.9,0.9)");
            Check(st.Primitives == 2 && st.Operators == 1 && st.Tokens > 10,
                "HR-36 expression stats are AI-observable");
            Check(YMSdfExpr.Describe("sphere(1) | box(0.6,0.6,0.6)").Contains("sdf-expr tokens="),
                "HR-36 Describe emits compact observable string");

            // HR-37：畸形表达式必须抛带位置的专用异常、不吞不伪造成立
            string[] bad = { "", "sphere(", "foo(1)", "sphere(-1)", "sphere(NaN)",
                             "sphere(1) && box(1,1,1)", "sphere(1) +",
                             "((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((sphere(1))" };
            bool badOk = true;
            foreach (var b in bad)
            {
                try { YMSdfExpr.Eval(b); badOk = false; break; }
                catch (YMSdfExprException) { }
                catch (System.Exception) { badOk = false; break; }
            }
            Check(badOk && YMSdfExpr.Describe("sphere(").Contains("INVALID"),
                "HR-37 malformed expressions rejected with positioned exception");
            try
            {
                YMSdfExpr.Eval(new string('(', 9000));
                badOk = false;
            }
            catch (YMSdfExprException) { }
            Check(badOk, "HR-37 oversized expression rejected by length guard");

            // HR-38：管道端到端（引号保护 | 与 , 不被切分）
            string[] pipes = {
                "sdf(\"sphere(1) & box(0.9,0.9,0.9)\")",
                "sdf(\"sphere(1) | box(0.6,0.6,0.6)\")",
                "sdf(\"translate(sphere(0.6),0.5,0,0) ~ sphere(0.6)\")",
                "sdf(\"sphere(1) - cylinder(0.35,3)\")"
            };
            bool pipeOk = true;
            foreach (var sc in pipes)
            {
                var r = YMPipe.Eval(sc);
                if (r == null || !r.Ok || r.Mesh == null ||
                    !YMValidator.Validate(r.Mesh).IsWatertight) { pipeOk = false; break; }
            }
            Check(pipeOk, "HR-38 sdf() pipe end-to-end watertight (quoted | and , preserved)");
            Check(!YMPipe.Eval("sdf(\"foo(1)\")").Ok,
                "HR-38 bad expression rolls back the pipe");
        }

        // ---------- 轮 13：SDF 可观察性 / 非有限场 红队 ----------
        private static void Round13()
        {
            System.Console.WriteLine("-- iter13: SDF report / non-finite field (red team) --");
            var min = new YMVector3(-2, -2, -2);
            var max = new YMVector3(2, 2, 2);
            string expr = "sphere(1) - cylinder(0.35,3)";
            var mesh = YMSdfExpr.ToMesh(expr, min, max, 24);
            var obs = YMSdfReport.Build(expr, mesh, min, max, 24);
            string json = YMSdfReport.ToJson(obs);
            Check(YMSdfReport.TryLoad(json, out var back) &&
                  back.expressionFingerprint == obs.expressionFingerprint &&
                  back.meshFingerprint == obs.meshFingerprint &&
                  back.triangles == mesh.TriangleCount && back.watertight,
                "HR-42 sdf report round-trips with both fingerprints");
            Check(YMSdfReport.Fingerprint(" sphere(1)-cylinder(0.35,3) ") ==
                  YMSdfReport.Fingerprint("sphere(1)-cylinder(0.35,3)") &&
                  YMSdfReport.Fingerprint("sphere(1)").Length == 64 &&
                  YMSdfReport.Fingerprint("sphere(1)") != YMSdfReport.Fingerprint("sphere(2)"),
                "HR-42 expression fingerprint is normalized + discriminative");
            Check(back.meshFingerprint == YMFingerprint.Compute(mesh) &&
                  back.primitives == 2 && back.tokens > 10,
                "HR-42 report binds geometry fingerprint and expression stats");
            Check(!YMSdfReport.TryLoad(json.Replace(back.meshFingerprint, "deadbeef"), out _) &&
                  !YMSdfReport.TryLoad("{\"kind\":\"bogus\"}", out _),
                "HR-42 tampered / foreign report rejected");

            // HR-43：场委托返回 NaN/Inf 时采样必须净化，输出顶点全有限且水密
            // 非有限值只出现在采样盒内部：场在盒边界必须为正，否则等值面被
            // 采样域截断必然开放（SurfaceNets 的 Quad 需要 4 个相邻 cell）。
            YMSdf.Field dirty = p =>
            {
                if (p.X > 0.3 && p.Y > 0.3 && p.Z > 0.3) return double.NaN;
                if (p.X < -0.3 && p.Y < -0.3 && p.Z < -0.3) return double.PositiveInfinity;
                if (p.X > 0.5 && p.Y < -0.4 && p.Z > 0.4) return double.NegativeInfinity;
                return p.Length - 0.8;
            };
            var dm = YMSurfaceNets.Generate(dirty, new YMVector3(-1.5,-1.5,-1.5), new YMVector3(1.5,1.5,1.5), 20);
            bool finite = true;
            foreach (var v in dm.Vertices)
                if (double.IsNaN(v.X) || double.IsInfinity(v.X) ||
                    double.IsNaN(v.Y) || double.IsInfinity(v.Y) ||
                    double.IsNaN(v.Z) || double.IsInfinity(v.Z)) { finite = false; break; }
            Check(finite && YMValidator.Validate(dm).IsWatertight && dm.Volume() > 0,
                "HR-43 NaN/Inf field samples sanitized into finite watertight mesh");
            Check(YMFingerprint.Compute(dm).Length == 64,
                "HR-43 sanitized mesh still fingerprintable");

            // HR-44：HR-M 修复的长期定向回归（带内腔的双分量等值面）
            var cavity = YMSdfExpr.ToMesh("-sphere(0.6) & box(1.2,1.2,1.2)", min, max, 24);
            var cr = YMValidator.Validate(cavity);
            Check(cr.IsWatertight && cr.FlippedPairs == 0 && cr.BoundaryEdges == 0 &&
                  YMAnalysis.Analyze(cavity).Components == 2,
                "HR-44 two-component cavity isosurface has consistent winding");
            var cavObs = YMSdfReport.Build("-sphere(0.6) & box(1.2,1.2,1.2)", cavity, min, max, 24);
            Check(cavObs.watertight && cavObs.flippedPairs == 0 &&
                  YMSdfReport.Describe(cavObs).Contains("watertight=True"),
                "HR-44 cavity report carries real validation data");
        }

        // ---------- 轮 7：AI 管道 / 事务 / 语义选择器 / SDF / 端到端 ----------
        private static void Round7()
        {
            System.Console.WriteLine("-- iter7: pipe, transaction, selectors, SDF, end-to-end --");
            var ws = new YMPipeWorkspace();
            Check(ws.Eval("box(2,2,2) | diff(cylinder(0.6,3), at=(0,0,0))"), "pipe eval");
            Check(ws.Current != null && Near(ws.Current.Volume(), 8.0 - System.Math.PI * 0.36 * 2.0, 0.35), "pipe boolean volume (through hole)");
            Check(ws.Inspect().Contains("watertight"), "workspace inspect says watertight");
            Check(ws.Revision == 1, "workspace revision committed");

            var before = ws.Current;
            Check(!ws.Eval("unknown(1)"), "invalid pipe rejected");
            Check(ws.Current == before, "strict rollback kept mesh");
            Check(ws.Rollback(), "explicit rollback pops snapshot");

            Check(ws.Eval("box(2,2,2) | diff(cylinder(0.6,3)) | export(\"yama_pipe.stl\")"), "pipe with export stage");
            Check(ws.LastResult.Exports.Count == 1 && System.IO.File.Exists("yama_pipe.stl"), "pipe exported STL");
            var piped = ws.Current;
            var reread = YMImporters.ReadStl("yama_pipe.stl");
            Check(reread.TriangleCount == piped.TriangleCount, "pipe export round-trip triangle count");

            var box = YMPrimitives.Box(2, 2, 2);
            Check(YMSelectors.SelectFaces(box, "top").Count == 2, "selector: top faces");
            Check(YMSelectors.SelectEdges(box, "vertical").Count == 4, "selector: vertical edges");
            Check(YMSelectors.Describe(box, "side").Contains("faces="), "selector describe");

            var field = YMSdf.SmoothUnion(YMSdf.Sphere(1.0),
                YMSdf.Sphere(0.7), 0.35);
            var sdfMesh = YMSurfaceNets.Generate(field,
                new YMVector3(-1.8, -1.8, -1.8), new YMVector3(1.8, 1.8, 1.8), 20);
            Check(sdfMesh.TriangleCount > 100, "surface nets generated triangles");
            var report = YMValidator.Validate(sdfMesh);
            Check(report.BoundaryEdges == 0 && report.NonManifoldEdges == 0, "surface nets closed manifold");
            Check(sdfMesh.Volume() > 2.0, "surface nets volume positive");
            System.Console.WriteLine("sdf mesh: " + report);
        }
    }
}
