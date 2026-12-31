using System;
using System.Collections.Generic;

namespace YamaModel.Core
{
    /// <summary>
    /// BSP-CSG 输出的经典拓扑缺陷修复：消除 T-junction（相邻面的长边被另一面的顶点打断）。
    ///
    /// csg.js 谱系的布尔按多边形裁剪输出，几何体积正确但边界上会残留 T 形顶点，
    /// 使得「每条边恰好被两个面以相反方向共享」的水密校验失败（boundary edges 成环）。
    /// 本实现把每条边内部的 T 点插入所有使用该边的三角形，再扇形重三角化，
    /// 让相邻面沿同一组子边配对；不改动任何顶点坐标，只重建索引。
    /// </summary>
    public static class YMTJunctions
    {
        private static string Key(int a, int b) => a < b ? a + ":" + b : b + ":" + a;

        /// <summary>返回修复后的网格；无 T 点时返回原网格克隆。</summary>
        public static YMMesh Remove(YMMesh mesh, double eps = 1e-6)
        {
            if (mesh == null) throw new ArgumentNullException(nameof(mesh));
            var verts = mesh.Vertices;
            var tris = mesh.Triangles;
            int nv = verts.Count;
            if (nv == 0 || tris.Count == 0) return mesh.Clone();

            // 边 -> 落在该边内部的 (顶点索引, 参数t)，按无向边键聚合
            var splits = new Dictionary<string, List<(int V, double T)>>();
            var edgeSet = new HashSet<string>();
            for (int i = 0; i < tris.Count; i++)
            {
                var t = tris[i];
                AddEdge(edgeSet, t.A, t.B);
                AddEdge(edgeSet, t.B, t.C);
                AddEdge(edgeSet, t.C, t.A);
            }
            var edgeList = new List<(int A, int B)>();
            foreach (var k in edgeSet)
            {
                int c = k.IndexOf(':');
                edgeList.Add((int.Parse(k.Substring(0, c)), int.Parse(k.Substring(c + 1))));
            }
            double eps2 = eps * eps;
            foreach (var e in edgeList)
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
                // 去掉相邻重复（理论上不会出现，防御性处理）
                var clean = new List<int>();
                foreach (var v in poly) if (clean.Count == 0 || clean[clean.Count - 1] != v) clean.Add(v);
                if (clean.Count > 2 && clean[0] == clean[clean.Count - 1]) clean.RemoveAt(clean.Count - 1);
                for (int k = 1; k < clean.Count - 1; k++)
                {
                    int a = clean[0], c1 = clean[k], c2 = clean[k + 1];
                    // 共线三点扇形三角形面积为 0：不能输出，否则后续任何 Weld/RemoveDegenerate
                    // 会把它删掉而留下边界洞（CI 实测 boundary=270）。相邻面同样跳过，
                    // 每条真实子边仍被两个非退化面反向共享，闭合性不变。
                    var p0 = verts[a]; var p1 = verts[c1]; var p2 = verts[c2];
                    if (YMVector3.Cross(p1 - p0, p2 - p0).LengthSquared < 4e-24) continue;
                    outMesh.Triangles.Add(new YMTriangle(a, c1, c2));
                }
            }
            return outMesh;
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
