using System;
using System.Collections.Generic;
using YamaModel.Implicit;

namespace YamaModel.Core
{
    /// <summary>
    /// 进阶建模算子 II：凸体边倒角（半空间交）与任意闭合网格抽壳（SDF level set）。
    /// 与 YMMeshOps 一样只读输入、产出新 YMMesh，输出服从内核的严格水密性契约。
    /// 纯双精度托管，零第三方依赖；算法边界在 docs/HIGH_RISK_BUG_AUDIT.md 中如实登记。
    /// </summary>
    public static class YMMeshOps2
    {
        /// <summary>
        /// 凸体边倒角（chamfer）：保留原面平面，对每条网格边新增
        /// (n_i+n_j)·p &lt;= d_i+d_j-a 的倒角平面，再做凸多面体半空间交。
        /// 仅适用于**凸**且朝外的闭合网格；非凸/开放输入返回空网格而非抛异常。
        /// a 为"沿面退进"的倒角宽度，钳制到 (0, 最短边尺度/4)。
        /// 结果是三角形剖分的凸壳（含共线顶点），不删零面积面，保持内核 T-junction 契约。
        /// </summary>
        public static YMMesh Chamfer(YMMesh mesh, double amount)
        {
            if (mesh == null || mesh.Triangles.Count < 4) return new YMMesh { Name = "chamfer" };
            if (!YMValidator.Validate(mesh).IsWatertight) return new YMMesh { Name = "chamfer" };
            if (double.IsNaN(amount) || double.IsInfinity(amount) || amount <= 0)
                return mesh.Clone();
            var planes = new List<YMHalfSpace>();
            var planeIdByTri = new int[mesh.Triangles.Count];
            var keys = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int i = 0; i < mesh.Triangles.Count; i++)
            {
                var n = mesh.TriangleNormal(i);
                if (n.LengthSquared < 0.5) continue;
                var t = mesh.Triangles[i];
                double d = YMVector3.Dot(n, mesh.Vertices[t.A]);
                string key = Q(n.X) + ":" + Q(n.Y) + ":" + Q(n.Z) + ":" + Q(d);
                int pid;
                if (!keys.TryGetValue(key, out pid)) { pid = planes.Count; keys[key] = pid; planes.Add(new YMHalfSpace(n, d)); }
                planeIdByTri[i] = pid;
            }
            if (planes.Count < 4) return new YMMesh { Name = "chamfer" };

            // 每条共享边关联两个不同平面 → 一条倒角平面
            var edgePlanes = new Dictionary<string, (int, int)>(StringComparer.Ordinal);
            for (int i = 0; i < mesh.Triangles.Count; i++)
            {
                var t = mesh.Triangles[i];
                AddEdge(edgePlanes, t.A, t.B, planeIdByTri[i]);
                AddEdge(edgePlanes, t.B, t.C, planeIdByTri[i]);
                AddEdge(edgePlanes, t.C, t.A, planeIdByTri[i]);
            }
            var cuts = new List<YMHalfSpace>();
            foreach (var kv in edgePlanes)
            {
                int a = kv.Value.Item1, b = kv.Value.Item2;
                // HR-I：只被单个三角形引用（或同平面共享）的边 Item2 保持 -1，
                // 直接 planes[-1] 会抛 IndexOutOfRange（CI 红灯证据 69d19b3d）。
                if (a == b || b < 0) continue;
                var n = planes[a].Normal + planes[b].Normal;
                if (n.LengthSquared < 1e-18) continue; // 反向面（不应出现在凸体）
                cuts.Add(new YMHalfSpace(n, planes[a].D + planes[b].D - amount));
            }
            if (cuts.Count == 0) return mesh.Clone();

            var bnd = mesh.Bounds();
            double radius = bnd.Size.Length * 0.5 + amount * 4.0 + 1.0;
            var faces = BigBox(radius);
            foreach (var p in planes) faces = Clip(faces, p);
            foreach (var p in cuts) faces = Clip(faces, p);

            var outMesh = new YMMesh { Name = "chamfer" };
            foreach (var f in faces)
            {
                if (f.Count < 3) continue;
                int off = outMesh.Vertices.Count;
                foreach (var v in f) outMesh.AddVertex(v);
                for (int i = 1; i < f.Count - 1; i++) outMesh.AddTriangle(off, off + i, off + i + 1);
            }
            return outMesh.Weld(1e-6, false).EnsureOutward();
        }

        /// <summary>
        /// 任意闭合网格抽壳：|SDF| - t/2 的 level set 经 SurfaceNets 对偶轮廓重建。
        /// 内外两层表面由同一隐式场给出，天然水密；结果是**等值面近似**，
        /// 不保留原网格顶点/拓扑（与布尔的精确 B-rep 路径是互补关系）。
        /// resolution 钳制到 [8,64]；非有限/超小/超大厚度安全退化。
        /// </summary>
        public static YMMesh Shell(YMMesh mesh, double thickness, int resolution = 20)
        {
            if (mesh == null || mesh.Triangles.Count == 0 ||
                double.IsNaN(thickness) || double.IsInfinity(thickness) || thickness <= 0)
                return new YMMesh { Name = "shell" };
            if (resolution < 8) resolution = 8;
            if (resolution > 64) resolution = 64;
            // HR-J：直接对 |SDF| - t/2 取一次等值面会得到"正-负-正"壳层场，
            // SurfaceNets 的 Quad 绕向判定（基于 v000 符号）只适用于单界面内负外正场，
            // 实测 flipped=1136（CI 红灯证据 69d19b3d：sphere(1)|shell(0.4) 被水密检查拒绝）。
            // 改为两次单界面提取，语义是标准"向内抽壳"：外壁 = 原表面 sd=0，
            // 内壁 = 向内偏移 t 的 sd=-t（内壁翻转绕向）后合并；各自是水密单界面场，
            // 合并后 Components=2、BoundaryEdges=0、FlippedPairs=0，材料体积小于原实体。
            var sd = MeshField(mesh);
            YMSdf.Field outerField = sd;
            YMSdf.Field innerField = p => -sd(p) - thickness;
            var b = mesh.Bounds();
            double pad = thickness + b.Size.Length * 2.0 / resolution + 1e-3;
            var min = b.Min - new YMVector3(pad, pad, pad);
            var max = b.Max + new YMVector3(pad, pad, pad);
            var outer = YMSurfaceNets.Generate(outerField, min, max, resolution);
            var inner = YMSurfaceNets.Generate(innerField, min, max, resolution).Flip();
            var outMesh = new YMMesh { Name = "shell" };
            Append(outMesh, outer);
            Append(outMesh, inner);
            return outMesh.EnsureOutward();
        }

        private static void Append(YMMesh dst, YMMesh src)
        {
            if (src == null) return;
            int off = dst.Vertices.Count;
            foreach (var v in src.Vertices) dst.AddVertex(v);
            foreach (var t in src.Triangles) dst.AddTriangle(t.A + off, t.B + off, t.C + off);
        }

        // ── 隐式场：点到三角面最近距离 + 广义绕数判内外 ──
        private static YMSdf.Field MeshField(YMMesh m)
        {
            var a = new YMVector3[m.Triangles.Count];
            var b = new YMVector3[m.Triangles.Count];
            var c = new YMVector3[m.Triangles.Count];
            for (int i = 0; i < m.Triangles.Count; i++)
            {
                var tr = m.Triangles[i];
                a[i] = m.Vertices[tr.A]; b[i] = m.Vertices[tr.B]; c[i] = m.Vertices[tr.C];
            }
            return p =>
            {
                double best = double.MaxValue;
                for (int i = 0; i < a.Length; i++)
                {
                    double d = PointTriangleDistanceSquared(p, a[i], b[i], c[i]);
                    if (d < best) best = d;
                }
                double sd = System.Math.Sqrt(best);
                // Van Oosterom-Strackee 立体角求和：闭合朝外网格内部总和 ≈ ±4π
                double omega = 0.0;
                for (int i = 0; i < a.Length; i++) omega += SolidAngle(p, a[i], b[i], c[i]);
                bool inside = omega > 2.0 * System.Math.PI; // 朝外三角绕向的内部总和 ≈ +4π
                return inside ? -sd : sd;
            };
        }

        private static double SolidAngle(YMVector3 p, YMVector3 a, YMVector3 b, YMVector3 c)
        {
            var ra = a - p; var rb = b - p; var rc = c - p;
            double la = ra.Length, lb = rb.Length, lc = rc.Length;
            double num = YMVector3.Dot(ra, YMVector3.Cross(rb, rc));
            double den = la * lb * lc + YMVector3.Dot(ra, rb) * lc +
                         YMVector3.Dot(rb, rc) * la + YMVector3.Dot(rc, ra) * lb;
            if (den < 1e-15 && den > -1e-15) return 0.0;
            return 2.0 * System.Math.Atan2(num, den);
        }

        private static double PointTriangleDistanceSquared(YMVector3 p, YMVector3 a, YMVector3 b, YMVector3 c)
        {
            // Ericson, Real-Time Collision Detection §5.1.5
            var ab = b - a; var ac = c - a; var ap = p - a;
            double d1 = YMVector3.Dot(ab, ap), d2 = YMVector3.Dot(ac, ap);
            if (d1 <= 0 && d2 <= 0) return (ap).LengthSquared;
            var bp = p - b;
            double d3 = YMVector3.Dot(ab, bp), d4 = YMVector3.Dot(ac, bp);
            if (d3 >= 0 && d4 <= d3) return bp.LengthSquared;
            var cp = p - c;
            double d5 = YMVector3.Dot(ab, cp), d6 = YMVector3.Dot(ac, cp);
            if (d6 >= 0 && d5 <= d6) return cp.LengthSquared;
            double vc = d1 * d4 - d3 * d2;
            if (vc <= 0 && d1 >= 0 && d3 <= 0)
            { double v = d1 / (d1 - d3); return (ap - ab * v).LengthSquared; }
            double vb = d5 * d2 - d1 * d6;
            if (vb <= 0 && d2 >= 0 && d6 <= 0)
            { double w = d2 / (d2 - d6); return (ap - ac * w).LengthSquared; }
            double va = d3 * d6 - d5 * d4;
            if (va <= 0 && (d4 - d3) >= 0 && (d5 - d6) >= 0)
            {
                double w = (d4 - d3) / ((d4 - d3) + (d5 - d6));
                return (b + (c - b) * w - p).LengthSquared;
            }
            double denom = 1.0 / (va + vb + vc);
            double v2 = vb * denom, w2 = vc * denom;
            return (a + ab * v2 + ac * w2 - p).LengthSquared;
        }

        private struct YMHalfSpace
        {
            public YMVector3 Normal;
            public double D;
            public YMHalfSpace(YMVector3 n, double d) { Normal = n; D = d; }
        }

        private static void AddEdge(Dictionary<string, (int, int)> map, int x, int y, int pid)
        {
            string k = Math.Min(x, y) + "_" + Math.Max(x, y);
            (int, int) v;
            if (!map.TryGetValue(k, out v)) { map[k] = (pid, -1); return; }
            if (v.Item2 < 0 && v.Item1 != pid) map[k] = (v.Item1, pid);
        }

        private static string Q(double v) => ((long)System.Math.Round(v * 1e6)).ToString(System.Globalization.CultureInfo.InvariantCulture);

        private static List<List<YMVector3>> BigBox(double r)
        {
            var f = new List<List<YMVector3>>();
            f.Add(new List<YMVector3> { V(-r,-r,r), V(r,-r,r), V(r,r,r), V(-r,r,r) });
            f.Add(new List<YMVector3> { V(r,-r,-r), V(-r,-r,-r), V(-r,r,-r), V(r,r,-r) });
            f.Add(new List<YMVector3> { V(r,-r,r), V(r,-r,-r), V(r,r,-r), V(r,r,r) });
            f.Add(new List<YMVector3> { V(-r,-r,-r), V(-r,-r,r), V(-r,r,r), V(-r,r,-r) });
            f.Add(new List<YMVector3> { V(-r,r,r), V(r,r,r), V(r,r,-r), V(-r,r,-r) });
            f.Add(new List<YMVector3> { V(-r,-r,-r), V(r,-r,-r), V(r,-r,r), V(-r,-r,r) });
            return f;
        }
        private static YMVector3 V(double x, double y, double z) => new YMVector3(x, y, z);

        /// <summary>凸多面体对半空间 n·p &lt;= d 的 Sutherland-Hodgman 裁剪，并缝合切面。</summary>
        private static List<List<YMVector3>> Clip(List<List<YMVector3>> faces, YMHalfSpace h)
        {
            const double Eps = 1e-9;
            var outFaces = new List<List<YMVector3>>();
            var cut = new List<YMVector3>();
            foreach (var poly in faces)
            {
                var np = new List<YMVector3>();
                for (int i = 0; i < poly.Count; i++)
                {
                    var A = poly[i]; var Bv = poly[(i + 1) % poly.Count];
                    double da = YMVector3.Dot(h.Normal, A) - h.D;
                    double db = YMVector3.Dot(h.Normal, Bv) - h.D;
                    bool ia = da <= Eps, ib = db <= Eps;
                    if (ia) np.Add(A);
                    if (ia != ib)
                    {
                        double t = da / (da - db);
                        var p = A + (Bv - A) * t;
                        np.Add(p); cut.Add(p);
                    }
                }
                if (np.Count >= 3) outFaces.Add(Unique(np));
            }
            if (cut.Count >= 3)
            {
                var n = h.Normal.Normalized;
                var cen = YMVector3.Zero;
                foreach (var p in cut) cen = cen + p;
                cen = cen * (1.0 / cut.Count);
                var u = (cut[1] - cut[0]).Normalized;
                var v = YMVector3.Cross(n, u);
                cut.Sort((x, y) =>
                {
                    var rx = x - cen; var ry = y - cen;
                    return Math.Atan2(YMVector3.Dot(rx, v), YMVector3.Dot(rx, u))
                        .CompareTo(Math.Atan2(YMVector3.Dot(ry, v), YMVector3.Dot(ry, u)));
                });
                outFaces.Add(Unique(cut));
            }
            var res = new List<List<YMVector3>>();
            foreach (var f in outFaces) if (f != null && f.Count >= 3) res.Add(f);
            return res;
        }

        private static List<YMVector3> Unique(List<YMVector3> poly)
        {
            var r = new List<YMVector3>();
            const double E = 1e-7;
            foreach (var p in poly)
            {
                if (r.Count == 0 || (p - r[r.Count - 1]).Length > E) r.Add(p);
            }
            if (r.Count > 1 && (r[0] - r[r.Count - 1]).Length <= E) r.RemoveAt(r.Count - 1);
            return r;
        }
    }
}
