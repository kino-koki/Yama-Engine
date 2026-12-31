using YamaModel.Core;

namespace YamaModel.Primitives
{
    /// <summary>解析式原语：全部双精度、朝外绕向、可校验水密。参照 OpenSCAD/Manifold 构造子与 Forma 的机械件语义。</summary>
    public static class YMPrimitives
    {
        public static YMMesh Box(double w, double h, double d, bool centered = true)
        {
            double x0 = centered ? -w * 0.5 : 0, x1 = x0 + w;
            double y0 = centered ? -h * 0.5 : 0, y1 = y0 + h;
            double z0 = centered ? -d * 0.5 : 0, z1 = z0 + d;
            var m = new YMMesh { Name = "box" };
            var v = new YMVector3[8];
            v[0] = new YMVector3(x0, y0, z0); v[1] = new YMVector3(x1, y0, z0);
            v[2] = new YMVector3(x1, y1, z0); v[3] = new YMVector3(x0, y1, z0);
            v[4] = new YMVector3(x0, y0, z1); v[5] = new YMVector3(x1, y0, z1);
            v[6] = new YMVector3(x1, y1, z1); v[7] = new YMVector3(x0, y1, z1);
            // -Z, +Z, -X, +X, -Y, +Y，均朝外
            m.AddQuad(v[0], v[3], v[2], v[1]);
            m.AddQuad(v[4], v[5], v[6], v[7]);
            m.AddQuad(v[0], v[4], v[7], v[3]);
            m.AddQuad(v[1], v[2], v[6], v[5]);
            m.AddQuad(v[0], v[1], v[5], v[4]);
            m.AddQuad(v[3], v[7], v[6], v[2]);
            return m.Weld();
        }

        public static YMMesh Sphere(double r, int segments = 24, int rings = 16)
        {
            if (segments < 3) segments = 3;
            if (rings < 2) rings = 2;
            var m = new YMMesh { Name = "sphere" };
            var grid = new int[rings + 1, segments];
            for (int j = 0; j <= rings; j++)
            {
                double phi = System.Math.PI * j / rings;
                for (int i = 0; i < segments; i++)
                {
                    double th = 2 * System.Math.PI * i / segments;
                    double x = r * System.Math.Sin(phi) * System.Math.Cos(th);
                    double y = r * System.Math.Cos(phi);
                    double z = r * System.Math.Sin(phi) * System.Math.Sin(th);
                    grid[j, i] = m.AddVertex(new YMVector3(x, y, z));
                }
            }
            for (int j = 0; j < rings; j++)
                for (int i = 0; i < segments; i++)
                {
                    int ni = (i + 1) % segments;
                    int a = grid[j, i], b = grid[j, ni], c = grid[j + 1, ni], d = grid[j + 1, i];
                    if (j > 0) m.AddTriangle(a, b, d);
                    if (j < rings - 1) m.AddTriangle(b, c, d);
                }
            return m.Weld().EnsureOutward();
        }

        public static YMMesh Cylinder(double r, double h, int segments = 32, bool centered = true)
        {
            if (segments < 3) segments = 3;
            double y0 = centered ? -h * 0.5 : 0, y1 = y0 + h;
            var m = new YMMesh { Name = "cylinder" };
            var bottom = new int[segments]; var top = new int[segments];
            for (int i = 0; i < segments; i++)
            {
                double th = 2 * System.Math.PI * i / segments;
                double x = r * System.Math.Cos(th), z = r * System.Math.Sin(th);
                bottom[i] = m.AddVertex(new YMVector3(x, y0, z));
                top[i] = m.AddVertex(new YMVector3(x, y1, z));
            }
            int cb = m.AddVertex(new YMVector3(0, y0, 0));
            int ct = m.AddVertex(new YMVector3(0, y1, 0));
            for (int i = 0; i < segments; i++)
            {
                int ni = (i + 1) % segments;
                m.AddTriangle(bottom[i], bottom[ni], top[ni]);
                m.AddTriangle(bottom[i], top[ni], top[i]);
                m.AddTriangle(cb, bottom[ni], bottom[i]);
                m.AddTriangle(ct, top[i], top[ni]);
            }
            return m.Weld().EnsureOutward();
        }

        public static YMMesh Cone(double r0, double r1, double h, int segments = 32, bool centered = true)
        {
            if (segments < 3) segments = 3;
            double y0 = centered ? -h * 0.5 : 0, y1 = y0 + h;
            var m = new YMMesh { Name = "cone" };
            var bottom = new int[segments]; var top = new int[segments];
            for (int i = 0; i < segments; i++)
            {
                double th = 2 * System.Math.PI * i / segments;
                bottom[i] = m.AddVertex(new YMVector3(r0 * System.Math.Cos(th), y0, r0 * System.Math.Sin(th)));
                top[i] = m.AddVertex(new YMVector3(r1 * System.Math.Cos(th), y1, r1 * System.Math.Sin(th)));
            }
            int cb = m.AddVertex(new YMVector3(0, y0, 0));
            int ct = m.AddVertex(new YMVector3(0, y1, 0));
            for (int i = 0; i < segments; i++)
            {
                int ni = (i + 1) % segments;
                m.AddTriangle(bottom[i], bottom[ni], top[ni]);
                m.AddTriangle(bottom[i], top[ni], top[i]);
                m.AddTriangle(cb, bottom[ni], bottom[i]);
                m.AddTriangle(ct, top[i], top[ni]);
            }
            return m.Weld().EnsureOutward();
        }

        public static YMMesh Torus(double major, double minor, int majorSeg = 32, int minorSeg = 16)
        {
            if (majorSeg < 3) majorSeg = 3;
            if (minorSeg < 3) minorSeg = 3;
            var m = new YMMesh { Name = "torus" };
            var grid = new int[majorSeg, minorSeg];
            for (int i = 0; i < majorSeg; i++)
            {
                double u = 2 * System.Math.PI * i / majorSeg;
                for (int j = 0; j < minorSeg; j++)
                {
                    double v = 2 * System.Math.PI * j / minorSeg;
                    double x = (major + minor * System.Math.Cos(v)) * System.Math.Cos(u);
                    double y = minor * System.Math.Sin(v);
                    double z = (major + minor * System.Math.Cos(v)) * System.Math.Sin(u);
                    grid[i, j] = m.AddVertex(new YMVector3(x, y, z));
                }
            }
            for (int i = 0; i < majorSeg; i++)
                for (int j = 0; j < minorSeg; j++)
                {
                    int ni = (i + 1) % majorSeg, nj = (j + 1) % minorSeg;
                    m.AddTriangle(grid[i, j], grid[ni, j], grid[ni, nj]);
                    m.AddTriangle(grid[i, j], grid[ni, nj], grid[i, nj]);
                }
            return m.Weld().EnsureOutward();
        }

        /// <summary>渐开线近似直齿轮：Forma/Clipen 的机械语义选择器用例。</summary>
        public static YMMesh Gear(int teeth, double module, double thickness, double bore = 0)
        {
            if (teeth < 4) teeth = 4;
            double root = module * (teeth - 2.5) * 0.5;
            double tip = module * (teeth + 2.0) * 0.5;
            var poly = new List<YMVector3>();
            for (int t = 0; t < teeth; t++)
            {
                double a0 = 2 * System.Math.PI * t / teeth;
                double step = 2 * System.Math.PI / teeth;
                AddGearPoint(poly, root, a0);
                AddGearPoint(poly, root, a0 + step * 0.15);
                AddGearPoint(poly, tip, a0 + step * 0.35);
                AddGearPoint(poly, tip, a0 + step * 0.65);
                AddGearPoint(poly, root, a0 + step * 0.85);
            }
            var gear = Extrude(poly, thickness);
            if (bore > 0)
            {
                var hole = Cylinder(bore, thickness + 0.2, 24, true)
                    .Translate(new YMVector3(0, thickness * 0.5, 0));
                var bsp = YamaModel.Boolean.YMBoolean.Subtract(gear, hole);
                return bsp;
            }
            return gear;
        }
        private static void AddGearPoint(List<YMVector3> poly, double r, double a)
        { poly.Add(new YMVector3(r * System.Math.Cos(a), 0, r * System.Math.Sin(a))); }

        /// <summary>耳切法：把 XZ 平面上的简单多边形（凹/凸均可）三角化为按环顺序的索引三元组。</summary>
        private static List<(int A, int B, int C)> EarClip(IList<YMVector3> poly)
        {
            int n = poly.Count;
            var ring = new List<int>();
            for (int i = 0; i < n; i++) ring.Add(i);
            double area2 = 0;
            for (int i = 0; i < n; i++)
            {
                var p = poly[i]; var q = poly[(i + 1) % n];
                area2 += p.X * q.Z - q.X * p.Z;
            }
            bool ccw = area2 > 0;
            var result = new List<(int, int, int)>();
            int guard = 0;
            while (ring.Count > 3 && guard++ < n * n + 16)
            {
                bool clipped = false;
                for (int i = 0; i < ring.Count; i++)
                {
                    int a = ring[(i - 1 + ring.Count) % ring.Count];
                    int b = ring[i];
                    int c = ring[(i + 1) % ring.Count];
                    var pa = poly[a]; var pb = poly[b]; var pc = poly[c];
                    double cross = (pb.X - pa.X) * (pc.Z - pb.Z) - (pb.Z - pa.Z) * (pc.X - pb.X);
                    if ((ccw ? cross : -cross) <= 1e-12) continue;
                    bool blocked = false;
                    for (int k = 0; k < ring.Count; k++)
                    {
                        int v = ring[k];
                        if (v == a || v == b || v == c) continue;
                        if (InsideTri(poly[v], pa, pb, pc)) { blocked = true; break; }
                    }
                    if (blocked) continue;
                    result.Add((a, b, c));
                    ring.RemoveAt(i);
                    clipped = true;
                    break;
                }
                if (!clipped) break;
            }
            if (ring.Count == 3) result.Add((ring[0], ring[1], ring[2]));
            else for (int k = 1; k < ring.Count - 1; k++) result.Add((ring[0], ring[k], ring[k + 1]));
            return result;
        }

        private static bool InsideTri(YMVector3 p, YMVector3 a, YMVector3 b, YMVector3 c)
        {
            double d1 = (b.X - a.X) * (p.Z - a.Z) - (b.Z - a.Z) * (p.X - a.X);
            double d2 = (c.X - b.X) * (p.Z - b.Z) - (c.Z - b.Z) * (p.X - b.X);
            double d3 = (a.X - c.X) * (p.Z - c.Z) - (a.Z - c.Z) * (p.X - c.X);
            return (d1 >= -1e-12 && d2 >= -1e-12 && d3 >= -1e-12) ||
                   (d1 <= 1e-12 && d2 <= 1e-12 && d3 <= 1e-12);
        }

        /// <summary>凸多边形沿 +Y 挤出；底面扇形三角化。</summary>
        public static YMMesh Extrude(IList<YMVector3> polygon, double height)
        {
            var m = new YMMesh { Name = "extrude" };
            if (polygon == null || polygon.Count < 3) return m;
            int n = polygon.Count;
            var bottom = new int[n]; var top = new int[n];
            for (int i = 0; i < n; i++)
            {
                bottom[i] = m.AddVertex(polygon[i]);
                top[i] = m.AddVertex(polygon[i] + new YMVector3(0, height, 0));
            }
            // 齿轮轮廓是凹多边形，顶点0 扇形三角化会生成多边形外的重叠三角形，
            // 使后续 BSP-CSG 布尔得到非流形输出（CI 实测 boundary=48 / nonmanifold=85）。
            // 改用耳切法（ear clipping）三角化任意简单多边形，凸/凹均正确。
            foreach (var tri in EarClip(polygon))
            {
                m.AddTriangle(bottom[tri.A], bottom[tri.C], bottom[tri.B]);
                m.AddTriangle(top[tri.A], top[tri.B], top[tri.C]);
            }
            for (int i = 0; i < n; i++)
            {
                int ni = (i + 1) % n;
                m.AddTriangle(bottom[i], bottom[ni], top[ni]);
                m.AddTriangle(bottom[i], top[ni], top[i]);
            }
            return m.Weld().EnsureOutward();
        }

        /// <summary>旋转体：profile 为 (半径, 高度) 序列，绕 Y 轴旋转。</summary>
        public static YMMesh Revolve(IList<YMVector3> profile, int segments = 32)
        {
            if (segments < 3) segments = 3;
            var m = new YMMesh { Name = "revolve" };
            if (profile == null || profile.Count < 2) return m;
            var grid = new int[profile.Count, segments];
            for (int j = 0; j < profile.Count; j++)
                for (int i = 0; i < segments; i++)
                {
                    double th = 2 * System.Math.PI * i / segments;
                    var p = profile[j];
                    grid[j, i] = m.AddVertex(new YMVector3(p.X * System.Math.Cos(th), p.Y, p.X * System.Math.Sin(th)));
                }
            for (int j = 0; j < profile.Count - 1; j++)
                for (int i = 0; i < segments; i++)
                {
                    int ni = (i + 1) % segments;
                    m.AddTriangle(grid[j, i], grid[j, ni], grid[j + 1, ni]);
                    m.AddTriangle(grid[j, i], grid[j + 1, ni], grid[j + 1, i]);
                }
            return m.Weld().EnsureOutward();
        }
    }
}
