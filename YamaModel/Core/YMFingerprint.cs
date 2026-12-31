using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace YamaModel.Core
{
    /// <summary>
    /// 网格内容指纹：对**规范化几何**（量化顶点集 + 规范化三角形环）做 SHA256。
    /// 消除顶点重编号、面顺序、三角形起点/绕向差异的影响，使"几何等价"的网格
    /// 得到同一指纹；供 AI 智能体判断「这一步操作是否真的改变了实体」、
    /// 检测结果复现与缓存命中。纯 BCL，零依赖。
    /// 量化步长默认 1e-6（与内核双精度建模 / float GPU 上传链路口径分离）。
    /// </summary>
    public static class YMFingerprint
    {
        public const double DefaultQuantum = 1e-6;

        public static string Compute(YMMesh mesh, double quantum = DefaultQuantum)
        {
            if (mesh == null) return Hash("");
            if (!(quantum > 0) || double.IsNaN(quantum) || double.IsInfinity(quantum)) quantum = DefaultQuantum;
            double inv = 1.0 / quantum;
            var pts = new List<string>(mesh.Vertices.Count);
            foreach (var v in mesh.Vertices)
                pts.Add(Key(v, inv));
            // 顶点集去重并排序：消除顶点编号与重复顶点的影响
            var uniq = new SortedSet<string>(pts, StringComparer.Ordinal);
            var idx = new Dictionary<string, int>(StringComparer.Ordinal);
            int n = 0;
            foreach (var k in uniq) idx[k] = n++;

            var tris = new List<string>(mesh.Triangles.Count);
            foreach (var t in mesh.Triangles)
            {
                if (t.A < 0 || t.B < 0 || t.C < 0 ||
                    t.A >= mesh.Vertices.Count || t.B >= mesh.Vertices.Count || t.C >= mesh.Vertices.Count) continue;
                int a = idx[Key(mesh.Vertices[t.A], inv)];
                int b = idx[Key(mesh.Vertices[t.B], inv)];
                int c = idx[Key(mesh.Vertices[t.C], inv)];
                // 环规范化：旋转到最小起点；固定绕向（交换 b/c 取字典序较小者），
                // 使反向绕向的同一三角面视为等价。
                int x = a, y = b, z = c;
                if (y < x && y <= z) { x = b; y = c; z = a; }
                else if (z < x && z < y) { x = c; y = a; z = b; }
                string f = x + "," + y + "," + z;
                string g = x + "," + z + "," + y;
                tris.Add(string.CompareOrdinal(f, g) <= 0 ? f : g);
            }
            tris.Sort(StringComparer.Ordinal);
            var sb = new StringBuilder();
            sb.Append("v1|").Append(quantum.ToString("R", CultureInfo.InvariantCulture)).Append('|');
            foreach (var k in uniq) sb.Append(k).Append(';');
            sb.Append("|f|");
            foreach (var f in tris) sb.Append(f).Append(';');
            return Hash(sb.ToString());
        }

        /// <summary>两网格几何等价判定（含短诊断串）。</summary>
        public static bool Equivalent(YMMesh a, YMMesh b, double quantum = DefaultQuantum)
            => Compute(a, quantum) == Compute(b, quantum);

        private static string Key(YMVector3 v, double inv)
        {
            // Math.Round(MidpointRounding.AwayFromZero) 避免负数舍入歧义；-0 归一为 0。
            long x = (long)Math.Round(v.X * inv, MidpointRounding.AwayFromZero);
            long y = (long)Math.Round(v.Y * inv, MidpointRounding.AwayFromZero);
            long z = (long)Math.Round(v.Z * inv, MidpointRounding.AwayFromZero);
            if (x == 0) x = 0; if (y == 0) y = 0; if (z == 0) z = 0;
            return x + ":" + y + ":" + z;
        }

        private static string Hash(string text)
        {
            using (var sha = SHA256.Create())
            {
                byte[] h = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
                var sb = new StringBuilder(h.Length * 2);
                foreach (byte b in h) sb.Append(b.ToString("x2", CultureInfo.InvariantCulture));
                return sb.ToString();
            }
        }
    }
}
