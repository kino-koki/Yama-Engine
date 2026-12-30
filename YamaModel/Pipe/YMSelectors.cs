using YamaModel.Core;

namespace YamaModel.Pipe
{
    /// <summary>
    /// 语义选择器：让 AI/脚本用「所有竖边 / 上沿 / 侧面」这类自然语言式标签选几何，
    /// 而不是数第几个顶点 —— Forma 降低 token 出错率的核心思路。
    /// </summary>
    public static class YMSelectors
    {
        private const double DotThreshold = 0.7;
        private const double EdgeDotThreshold = 0.9;

        public static List<int> SelectFaces(YMMesh mesh, string selector)
        {
            var res = new List<int>();
            if (mesh == null) return res;
            string s = (selector ?? "").ToLowerInvariant();
            for (int i = 0; i < mesh.Triangles.Count; i++)
            {
                var n = mesh.TriangleNormal(i);
                bool hit = s == "all" ||
                    (s == "top" || s == "up") && n.Y > DotThreshold ||
                    (s == "bottom" || s == "down") && n.Y < -DotThreshold ||
                    (s == "side" || s == "sides") && System.Math.Abs(n.Y) < 0.3 ||
                    (s == "front") && n.Z > DotThreshold ||
                    (s == "back") && n.Z < -DotThreshold;
                if (hit) res.Add(i);
            }
            return res;
        }

        private static string EdgeKey(int a, int b) => a < b ? a + ":" + b : b + ":" + a;

        /// <summary>返回无向边键；vertical / horizontal / top-rim / all。</summary>
        public static List<string> SelectEdges(YMMesh mesh, string selector)
        {
            var res = new List<string>();
            if (mesh == null) return res;
            string s = (selector ?? "").ToLowerInvariant();
            double topY = mesh.Bounds().Max.Y - 1e-6;
            var seen = new HashSet<string>();
            for (int i = 0; i < mesh.Triangles.Count; i++)
            {
                var t = mesh.Triangles[i];
                AddEdge(mesh, t.A, t.B, s, topY, seen, res);
                AddEdge(mesh, t.B, t.C, s, topY, seen, res);
                AddEdge(mesh, t.C, t.A, s, topY, seen, res);
            }
            return res;
        }
        private static void AddEdge(YMMesh mesh, int a, int b, string s, double topY,
            HashSet<string> seen, List<string> res)
        {
            string key = EdgeKey(a, b);
            if (!seen.Add(key)) return;
            var va = mesh.Vertices[a]; var vb = mesh.Vertices[b];
            var dir = (vb - va).Normalized;
            bool hit = s == "all" ||
                (s == "vertical" || s == "竖边") && System.Math.Abs(dir.Y) > EdgeDotThreshold ||
                (s == "horizontal" || s == "横边") && System.Math.Abs(dir.Y) < 0.1 ||
                (s == "top-rim" || s == "上沿") && va.Y >= topY && vb.Y >= topY;
            if (hit) res.Add(key);
        }

        public static List<int> SelectVertices(YMMesh mesh, string selector)
        {
            var res = new List<int>();
            if (mesh == null) return res;
            string s = (selector ?? "").ToLowerInvariant();
            var b = mesh.Bounds();
            for (int i = 0; i < mesh.Vertices.Count; i++)
            {
                var v = mesh.Vertices[i];
                bool hit = s == "all" || (s == "top" && v.Y >= b.Max.Y - 1e-6) ||
                           (s == "bottom" && v.Y <= b.Min.Y + 1e-6);
                if (hit) res.Add(i);
            }
            return res;
        }

        public static string Describe(YMMesh mesh, string selector)
        {
            return selector + ": faces=" + SelectFaces(mesh, selector).Count +
                   " edges=" + SelectEdges(mesh, selector).Count +
                   " verts=" + SelectVertices(mesh, selector).Count;
        }
    }
}
