using System;
using System.Collections.Generic;

namespace YamaModel.Core
{
    /// <summary>
    /// BSP-CSG 输出的经典拓扑缺陷修复：消除 T-junction（相邻面的长边被另一面的顶点打断）。
    ///
    /// csg.js 谱系的布尔按多边形裁剪输出，几何体积正确但边界上会残留 T 形顶点，
    /// 使「每条边恰好被两个面以相反方向共享」的水密校验失败。
    /// 做法：扫描每条边内部的 T 点，按参数 t 排序后插入使用该边的三角形边界，
    /// 再去掉共线点、对严格凸多边形做扇形三角化。相邻面沿同一组子边配对，
    /// 且不会生成零面积三角形（下游 Weld/RemoveDegenerate 可安全幂等执行）。
    /// 全程只重建索引，不改动任何顶点坐标。
    /// </summary>
    public static class YMTJunctions
    {
        private static string Key(int a, int b) => a < b ? a + ":" + b : b + ":" + a;

        public static YMMesh Remove(YMMesh mesh, double eps = 1e-6)
        {
            if (mesh == null) throw new ArgumentNullException(nameof(mesh));
            var verts = mesh.Vertices;
            var tris = mesh.Triangles;
            int nv = verts.Count;
            if (nv == 0 || tris.Count == 0) return mesh.Clone();

            var edgeSet = new HashSet<string>();
            for (int i = 0; i < tris.Count; i++)
            {
                var t = tris[i];
                AddEdge(edgeSet, t.A, t.B);
                AddEdge(edgeSet, t.B, t.C);
                AddEdge(edgeSet, t.C, t.A);
            }
            var edges = new List<(int A, int B)>();
            foreach (var k in edgeSet)
            {
                int c = k.IndexOf(':');
                edges.Add((int.Parse(k.Substring(0, c)), int.Parse(k.Substring(c + 1))));
            }

            // 边 -> 内部 T 点（按边的 A->B 参数 t 排序）
            var splits = new Dictionary<string, List<(int V, double T)>>();
            double eps2 = eps * eps;
            foreach (var e in edges)
            {
                var a = verts[e.A]; var b = verts[e.B];
                var ab = b - a;
                double len2 = ab.LengthSquared;
                if (len2 < eps2) continue;
                for (int v = 0; v < nv; v++)
                {
                    if (v == e.A || v == e.B) continue;
                    var p = verts[v];
                    double t = YMVector3.Dot(p - a, ab) / len2;
                    if (t <= 1e-9 || t >= 1.0 - 1e-9) continue;
                    var proj = a + ab * t;
                    if ((p - proj).LengthSquared > eps2) continue;
                    var key = Key(e.A, e.B);
                    List<(int V, double T)> l;
                    if (!splits.TryGetValue(key, out l)) { l = new List<(int, double)>(); splits[key] = l; }
                    bool dup = false;
                    foreach (var x in l) if (x.V == v) { dup = true; break; }
                    if (!dup) l.Add((v, t));
                }
            }
            if (splits.Count == 0) return mesh.Clone();
            foreach (var kv in splits) kv.Value.Sort((x, y) => x.T.CompareTo(y.T));

            var outMesh = new YMMesh { Name = mesh.Name };
            outMesh.Vertices.AddRange(verts);
            for (int i = 0; i < tris.Count; i++)
            {
                var t = tris[i];
                var poly = new List<int> { t.A };
                AppendEdgePoints(poly, splits, t.A, t.B);
                poly.Add(t.B);
                AppendEdgePoints(poly, splits, t.B, t.C);
                poly.Add(t.C);
                AppendEdgePoints(poly, splits, t.C, t.A);
                var clean = RemoveCollinear(poly, verts);
                if (clean.Count < 3) continue;
                for (int k = 1; k < clean.Count - 1; k++)
                    outMesh.Triangles.Add(new YMTriangle(clean[0], clean[k], clean[k + 1]));
            }
            return outMesh;
        }

        /// <summary>去掉多边形上的共线/重复顶点，保持绕向；凸多边形扇形化前必须执行。</summary>
        private static List<int> RemoveCollinear(List<int> poly, List<YMVector3> verts)
        {
            var r = new List<int>();
            foreach (var v in poly) if (r.Count == 0 || r[r.Count - 1] != v) r.Add(v);
            if (r.Count > 2 && r[0] == r[r.Count - 1]) r.RemoveAt(r.Count - 1);
            bool changed = true;
            int guard = 0;
            while (changed && r.Count > 3 && guard++ < 16)
            {
                changed = false;
                for (int i = 0; i < r.Count && r.Count > 3; i++)
                {
                    int p = (i - 1 + r.Count) % r.Count;
                    int c = i;
                    int n = (i + 1) % r.Count;
                    var a = verts[r[p]]; var b = verts[r[c]]; var d = verts[r[n]];
                    var cross = YMVector3.Cross(b - a, d - b);
                    // 叉积平方 ~ 0 表示三点共线（含浮点噪声），去掉中间点不改变几何
                    if (cross.LengthSquared < 1e-20) { r.RemoveAt(c); changed = true; i--; }
                }
            }
            return r;
        }

        private static void AddEdge(HashSet<string> set, int a, int b) => set.Add(Key(a, b));

        private static void AppendEdgePoints(List<int> poly,
            Dictionary<string, List<(int V, double T)>> splits, int a, int b)
        {
            List<(int V, double T)> l;
            if (!splits.TryGetValue(Key(a, b), out l)) return;
            if (a < b) { for (int i = 0; i < l.Count; i++) poly.Add(l[i].V); }
            else { for (int i = l.Count - 1; i >= 0; i--) poly.Add(l[i].V); }
        }
    }
}
