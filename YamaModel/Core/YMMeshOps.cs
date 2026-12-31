using System;
using System.Collections.Generic;

namespace YamaModel.Core
{
    /// <summary>
    /// 常用建模算子：镜像、线性阵列、居中、凸包。全部只读输入、产出新 YMMesh，
    /// 不改源对象；输出仍由内核的严格水密性契约约束（阵列是多连通壳，凸包是单壳）。
    /// 纯托管双精度，零依赖。供 YMPipe 声明式管道与 CLI/AI 智能体复用。
    /// </summary>
    public static class YMMeshOps
    {
        /// <summary>沿坐标轴镜像。反射会翻转绕向，因此显式 Flip 后保证朝外。</summary>
        public static YMMesh Mirror(YMMesh mesh, char axis = 'x')
        {
            if (mesh == null) return new YMMesh();
            var m = mesh.Clone();
            char a = char.ToLowerInvariant(axis);
            for (int i = 0; i < m.Vertices.Count; i++)
            {
                var v = m.Vertices[i];
                if (a == 'x') v.X = -v.X;
                else if (a == 'y') v.Y = -v.Y;
                else if (a == 'z') v.Z = -v.Z;
                m.Vertices[i] = v;
            }
            // 行列式为 -1 的反射使体积变号；Flip 恢复朝外绕向
            return m.Flip().EnsureOutward();
        }

        /// <summary>线性阵列：count 份按 step 平移的独立实体（多连通壳）。</summary>
        public static YMMesh LinearArray(YMMesh mesh, int count, YMVector3 step)
        {
            var outMesh = new YMMesh { Name = "array" };
            if (mesh == null) return outMesh;
            if (count < 1) count = 1;
            if (count > 1024) count = 1024; // 防止无限/畸形输入撑爆
            for (int k = 0; k < count; k++)
            {
                var part = mesh.Translate(step * k);
                int off = outMesh.Vertices.Count;
                foreach (var v in part.Vertices) outMesh.AddVertex(v);
                foreach (var t in part.Triangles) outMesh.AddTriangle(t.A + off, t.B + off, t.C + off);
            }
            return outMesh;
        }

        /// <summary>把包围盒中心移到原点（纯平移，不改拓扑）。</summary>
        public static YMMesh Center(YMMesh mesh)
        {
            if (mesh == null) return new YMMesh();
            var b = mesh.Bounds();
            return mesh.Clone().Translate(-b.Center);
        }

        /// <summary>
        /// 3D 增量凸包：初始四面体 + 逐点"删可见面、缝边界环"。
        /// 输出顶点是原点集子集，三角形朝外；退化（共面/少于 4 点）时返回空网格而非抛异常。
        /// 不做焊点/删面，保持内核的零面积面设计契约。
        /// </summary>
        public static YMMesh ConvexHull(YMMesh mesh)
        {
            var hull = new YMMesh { Name = "hull" };
            if (mesh == null || mesh.Vertices.Count < 4) return hull;
            var pts = new List<YMVector3>();
            foreach (var v in mesh.Vertices)
            {
                if (double.IsNaN(v.X) || double.IsInfinity(v.X) ||
                    double.IsNaN(v.Y) || double.IsInfinity(v.Y) ||
                    double.IsNaN(v.Z) || double.IsInfinity(v.Z)) continue;
                pts.Add(v);
            }
            // 去重（避免共点造成零面积面）
            var uniq = new List<YMVector3>();
            foreach (var p in pts)
            {
                bool dup = false;
                foreach (var q in uniq) if (q.DistanceTo(p) < 1e-9) { dup = true; break; }
                if (!dup) uniq.Add(p);
            }
            if (uniq.Count < 4) return hull;
            foreach (var p in uniq) hull.AddVertex(p);

            // 找 4 个不共面点作初始四面体
            int i0 = 0, i1 = -1, i2 = -1, i3 = -1;
            for (int i = 1; i < uniq.Count; i++)
                if (uniq[i].DistanceTo(uniq[i0]) > 1e-9) { i1 = i; break; }
            if (i1 < 0) return EmptyHull();
            var e1 = uniq[i1] - uniq[i0];
            for (int i = 1; i < uniq.Count; i++)
            {
                if (i == i1) continue;
                if (YMVector3.Cross(e1, uniq[i] - uniq[i0]).LengthSquared > 1e-18) { i2 = i; break; }
            }
            if (i2 < 0) return EmptyHull();
            var nrm = YMVector3.Cross(e1, uniq[i2] - uniq[i0]);
            for (int i = 1; i < uniq.Count; i++)
            {
                if (i == i1 || i == i2) continue;
                if (System.Math.Abs(YMVector3.Dot(nrm, uniq[i] - uniq[i0])) > 1e-9) { i3 = i; break; }
            }
            if (i3 < 0) return EmptyHull(); // 全部共面

            var faces = new List<Face>();
            AddTetra(faces, uniq, i0, i1, i2, i3);
            for (int p = 0; p < uniq.Count; p++)
            {
                if (p == i0 || p == i1 || p == i2 || p == i3) continue;
                var visible = new List<int>();
                for (int f = 0; f < faces.Count; f++)
                    if (Dot(faces[f], uniq, uniq[p]) > 1e-9) visible.Add(f);
                if (visible.Count == 0) continue;
                // 边界环：可见面的有向边，抵消掉成对共享边后剩下的即为缝合边
                var edges = new List<(int, int)>();
                foreach (int f in visible)
                {
                    var t = faces[f];
                    AddEdge(edges, t.A, t.B); AddEdge(edges, t.B, t.C); AddEdge(edges, t.C, t.A);
                }
                var visSet = new HashSet<int>(visible);
                var kept = new List<Face>();
                for (int f = 0; f < faces.Count; f++) if (!visSet.Contains(f)) kept.Add(faces[f]);
                foreach (var (a, b) in edges) kept.Add(new Face(a, b, p));
                faces = kept;
            }
            foreach (var f in faces) hull.AddTriangle(f.A, f.B, f.C);
            return hull.Volume() < 0 ? hull.Flip() : hull;
        }

        private static YMMesh EmptyHull() => new YMMesh { Name = "hull" };

        private struct Face
        {
            public int A, B, C;
            public Face(int a, int b, int c) { A = a; B = b; C = c; }
        }
        private static double Dot(Face f, List<YMVector3> pts, YMVector3 p)
        {
            var n = YMVector3.Cross(pts[f.B] - pts[f.A], pts[f.C] - pts[f.A]);
            return YMVector3.Dot(n, p - pts[f.A]);
        }
        private static void AddTetra(List<Face> faces, List<YMVector3> p, int a, int b, int c, int d)
        {
            faces.Add(new Face(a, b, c)); faces.Add(new Face(a, d, b));
            faces.Add(new Face(b, d, c)); faces.Add(new Face(c, d, a));
            // 统一朝外：内部参考点必须是四面体**重心**，不能用顶点 d。
            // d 恰好落在含 d 的三个面上（Dot=0），无法判定这三面朝向，
            // 会让 3 条边绕向不一致（CI 实测 sphere(1)|hull() 被水密检查拒绝）。
            var interior = (p[a] + p[b] + p[c] + p[d]) * 0.25;
            for (int i = 0; i < faces.Count; i++)
                if (Dot(faces[i], p, interior) > 0)
                {
                    var t = faces[i];
                    faces[i] = new Face(t.A, t.C, t.B);
                }
        }
        private static void AddEdge(List<(int, int)> edges, int a, int b)
        {
            for (int i = 0; i < edges.Count; i++)
                if (edges[i].Item1 == b && edges[i].Item2 == a)
                { edges.RemoveAt(i); return; }
            edges.Add((a, b));
        }
    }
}
