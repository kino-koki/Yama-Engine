using System;
using System.Collections.Generic;

namespace YamaModel.Core
{
    /// <summary>
    /// BSP-CSG 输出的经典拓扑缺陷修复：消除 T-junction（相邻面的长边被另一面的顶点打断）。
    ///
    /// csg.js 谱系的布尔按多边形裁剪输出，几何体积正确但边界上会残留 T 形顶点，
    /// 使「每条边恰好被两个面以相反方向共享」的水密校验失败。
    ///
    /// 关键：只对「恰好被 1 个面使用的边界边」插入边内 T 点。已配对的边（2 面）
    /// 一律不动，否则切成子边后会与相邻面的对应边叠加成 3 面共享（nonmanifold）。
    /// 切分后以原三角形顶点扇形三角化，完整保留共线零面积三角形 —— 它们承载子边配对，
    /// 相邻面按同一 T 点序列插入，故每条子边仍被两个面反向共享。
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

            // 无向边 -> 使用它的三角形数
            var faceCount = new Dictionary<string, int>();
            for (int i = 0; i < tris.Count; i++)
            {
                var t = tris[i];
                Count(faceCount, t.A, t.B);
                Count(faceCount, t.B, t.C);
                Count(faceCount, t.C, t.A);
            }
            var edges = new List<(int A, int B)>();
            foreach (var k in faceCount.Keys)
            {
                int c = k.IndexOf(':');
                edges.Add((int.Parse(k.Substring(0, c)), int.Parse(k.Substring(c + 1))));
            }

            // 边界边 -> 内部 T 点（按 A->B 参数 t 排序）
            var splits = new Dictionary<string, List<(int V, double T)>>();
            double eps2 = eps * eps;
            foreach (var e in edges)
            {
                var key = Key(e.A, e.B);
                int fc;
                faceCount.TryGetValue(key, out fc);
                if (fc != 1) continue; // 已配对的边不做任何切分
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
                for (int k = 1; k < poly.Count - 1; k++)
                    outMesh.Triangles.Add(new YMTriangle(poly[0], poly[k], poly[k + 1]));
            }
            return outMesh;
        }

        private static void Count(Dictionary<string, int> d, int a, int b)
        {
            string k = Key(a, b);
            int c;
            d.TryGetValue(k, out c);
            d[k] = c + 1;
        }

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
