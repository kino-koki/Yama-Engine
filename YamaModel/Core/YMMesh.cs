namespace YamaModel.Core
{
    public struct YMTriangle
    {
        public int A;
        public int B;
        public int C;
        public YMTriangle(int a, int b, int c) { A = a; B = b; C = c; }
    }

    /// <summary>
    /// 三角网格：双精度顶点 + 索引三角形。
    /// 所有建模操作（原语 / 布尔 / SDF / 导入导出）都收敛到这一个结构，
    /// 由 YMValidator 保证水密性，再由桥接层喂给 YamaEngine.RHI 或 YamaUI 视口。
    /// </summary>
    public sealed class YMMesh
    {
        public readonly List<YMVector3> Vertices = new List<YMVector3>();
        public readonly List<YMTriangle> Triangles = new List<YMTriangle>();
        public string Name { get; set; } = "mesh";
        public const double Epsilon = 1e-9;
        public int VertexCount => Vertices.Count;
        public int TriangleCount => Triangles.Count;

        public int AddVertex(YMVector3 v) { Vertices.Add(v); return Vertices.Count - 1; }
        public void AddTriangle(int a, int b, int c) { Triangles.Add(new YMTriangle(a, b, c)); }
        public void AddTriangle(YMVector3 a, YMVector3 b, YMVector3 c)
        { int ia = AddVertex(a), ib = AddVertex(b), ic = AddVertex(c); Triangles.Add(new YMTriangle(ia, ib, ic)); }
        public void AddQuad(YMVector3 a, YMVector3 b, YMVector3 c, YMVector3 d)
        { AddTriangle(a, b, c); AddTriangle(a, c, d); }

        public YMVector3 TriangleNormal(int i)
        {
            var t = Triangles[i];
            return YMVector3.Cross(Vertices[t.B] - Vertices[t.A], Vertices[t.C] - Vertices[t.A]).Normalized;
        }
        public YMVector3 TriangleCenter(int i)
        {
            var t = Triangles[i];
            return (Vertices[t.A] + Vertices[t.B] + Vertices[t.C]) / 3.0;
        }
        public double TriangleArea(int i)
        {
            var t = Triangles[i];
            return YMVector3.Cross(Vertices[t.B] - Vertices[t.A], Vertices[t.C] - Vertices[t.A]).Length * 0.5;
        }

        /// <summary>有向体积 Σ dot(a, cross(b,c))/6；闭合且朝外时为正。</summary>
        public double Volume()
        {
            double v = 0;
            for (int i = 0; i < Triangles.Count; i++)
            {
                var t = Triangles[i];
                var a = Vertices[t.A]; var b = Vertices[t.B]; var c = Vertices[t.C];
                v += YMVector3.Dot(a, YMVector3.Cross(b, c));
            }
            return v / 6.0;
        }
        public double SurfaceArea()
        {
            double s = 0;
            for (int i = 0; i < Triangles.Count; i++) s += TriangleArea(i);
            return s;
        }
        public YMBounds3 Bounds()
        {
            var b = new YMBounds3();
            for (int i = 0; i < Vertices.Count; i++) b.Expand(Vertices[i]);
            return b;
        }

        /// <summary>按量化键合并重复顶点，并重映射索引。布尔后再 weld 是关键一步。</summary>
        public YMMesh Weld(double eps = Epsilon, bool removeDegenerate = true)
        {
            // 邻格哈希：单格量化会让「距离 < eps 但跨格边界」的 BSP 分割交点
            // 落到相邻格子而无法合并，残留 boundary / nonmanifold 边。
            // 对 3x3x3 邻格做真实距离检查，保证 eps 内的点一定焊合。
            var map = new Dictionary<string, List<int>>();
            var verts = new List<YMVector3>();
            var remap = new int[Vertices.Count];
            double inv = 1.0 / System.Math.Max(eps, 1e-12);
            double eps2 = System.Math.Max(eps, 1e-12) * System.Math.Max(eps, 1e-12);
            for (int i = 0; i < Vertices.Count; i++)
            {
                var v = Vertices[i];
                long gx = (long)System.Math.Round(v.X * inv);
                long gy = (long)System.Math.Round(v.Y * inv);
                long gz = (long)System.Math.Round(v.Z * inv);
                int found = -1;
                for (int dx = -1; dx <= 1 && found < 0; dx++)
                for (int dy = -1; dy <= 1 && found < 0; dy++)
                for (int dz = -1; dz <= 1 && found < 0; dz++)
                {
                    string key = (gx + dx) + ":" + (gy + dy) + ":" + (gz + dz);
                    List<int> cell;
                    if (!map.TryGetValue(key, out cell)) continue;
                    for (int k = 0; k < cell.Count; k++)
                    {
                        var u = verts[cell[k]];
                        double ddx = u.X - v.X, ddy = u.Y - v.Y, ddz = u.Z - v.Z;
                        if (ddx * ddx + ddy * ddy + ddz * ddz <= eps2) { found = cell[k]; break; }
                    }
                }
                if (found < 0)
                {
                    found = verts.Count;
                    string key = gx + ":" + gy + ":" + gz;
                    List<int> cell;
                    if (!map.TryGetValue(key, out cell)) { cell = new List<int>(); map[key] = cell; }
                    cell.Add(found);
                    verts.Add(v);
                }
                remap[i] = found;
            }
            var tris = new List<YMTriangle>(Triangles.Count);
            for (int i = 0; i < Triangles.Count; i++)
            {
                var t = Triangles[i];
                int a = remap[t.A], b = remap[t.B], c = remap[t.C];
                if (a != b && b != c && a != c) tris.Add(new YMTriangle(a, b, c));
            }
            var m = new YMMesh { Name = Name };
            m.Vertices.AddRange(verts);
            m.Triangles.AddRange(tris);
            // 零面积三角形可能承载 T-junction 消除后的子边配对；导入路径需保留它们。
            return removeDegenerate ? m.RemoveDegenerate() : m;
        }

        public YMMesh RemoveDegenerate(double minArea = 1e-12)
        {
            var m = new YMMesh { Name = Name };
            m.Vertices.AddRange(Vertices);
            for (int i = 0; i < Triangles.Count; i++)
                if (TriangleArea(i) > minArea) m.Triangles.Add(Triangles[i]);
            return m;
        }

        public YMMesh Transform(YMMatrix4 mat)
        {
            var m = new YMMesh { Name = Name };
            for (int i = 0; i < Vertices.Count; i++) m.Vertices.Add(mat.TransformPoint(Vertices[i]));
            m.Triangles.AddRange(Triangles);
            return m;
        }
        public YMMesh Translate(YMVector3 t) => Transform(YMMatrix4.Translation(t));
        public YMMesh Scale(double x, double y, double z) => Transform(YMMatrix4.Scale(x, y, z));
        public YMMesh RotateY(double radians) => Transform(YMMatrix4.RotationY(radians));

        public YMMesh Clone()
        {
            var m = new YMMesh { Name = Name };
            m.Vertices.AddRange(Vertices);
            m.Triangles.AddRange(Triangles);
            return m;
        }

        /// <summary>整体翻转绕向（法线反向）。布尔的 invert 与体积修复都用它。</summary>
        public YMMesh Flip()
        {
            var m = Clone();
            for (int i = 0; i < m.Triangles.Count; i++)
            {
                var t = m.Triangles[i];
                m.Triangles[i] = new YMTriangle(t.A, t.C, t.B);
            }
            return m;
        }

        /// <summary>若体积为负则整体翻转，保证朝外（配合 Validator 使用）。</summary>
        public YMMesh EnsureOutward() => Volume() < 0 ? Flip() : this;
    }

    public struct YMBounds3
    {
        public YMVector3 Min;
        public YMVector3 Max;
        private bool _init;
        public void Expand(YMVector3 p)
        {
            if (!_init) { Min = p; Max = p; _init = true; return; }
            Min = new YMVector3(System.Math.Min(Min.X, p.X), System.Math.Min(Min.Y, p.Y), System.Math.Min(Min.Z, p.Z));
            Max = new YMVector3(System.Math.Max(Max.X, p.X), System.Math.Max(Max.Y, p.Y), System.Math.Max(Max.Z, p.Z));
        }
        public YMVector3 Center => _init ? (Min + Max) * 0.5 : YMVector3.Zero;
        public YMVector3 Size => _init ? Max - Min : YMVector3.Zero;
        public bool Contains(YMVector3 p) => _init && p.X >= Min.X && p.X <= Max.X && p.Y >= Min.Y && p.Y <= Max.Y && p.Z >= Min.Z && p.Z <= Max.Z;
        public bool IsValid => _init;
    }
}
