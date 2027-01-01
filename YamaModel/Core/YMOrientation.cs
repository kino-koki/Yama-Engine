namespace YamaModel.Core
{
    /// <summary>沿共享边 BFS 传播绕向，让相邻三角形方向一致；Surface Nets / 导入网格修复用。</summary>
    public static class YMOrientation
    {
        private static string EdgeKey(int a, int b) => a < b ? a + ":" + b : b + ":" + a;

        public static YMMesh Orient(YMMesh mesh)
        {
            var m = mesh.Clone();
            int n = m.Triangles.Count;
            if (n == 0) return m;
            var edgeTris = new Dictionary<string, List<int>>();
            for (int i = 0; i < n; i++)
            {
                var t = m.Triangles[i];
                Add(edgeTris, t.A, t.B, i);
                Add(edgeTris, t.B, t.C, i);
                Add(edgeTris, t.C, t.A, i);
            }
            var visited = new bool[n];
            var queue = new Queue<int>();
            // HR-M：原先只从三角形 0 做一次 BFS，多连通分量（如带内腔的"盒减球"
            // 等值面，外表面 + 内腔表面互不连通）的其余分量完全没被传播绕向，
            // 实测 flipped=152（CI 证据 f4252bdb）。对每个未访问分量各起一轮 BFS。
            for (int start = 0; start < n; start++)
            {
                if (visited[start]) continue;
                visited[start] = true;
                queue.Enqueue(start);
                while (queue.Count > 0)
                {
                    int cur = queue.Dequeue();
                    var t = m.Triangles[cur];
                    Propagate(m, edgeTris, visited, queue, cur, t.A, t.B);
                    Propagate(m, edgeTris, visited, queue, cur, t.B, t.C);
                    Propagate(m, edgeTris, visited, queue, cur, t.C, t.A);
                }
            }
            return m;
        }
        private static void Add(Dictionary<string, List<int>> d, int a, int b, int tri)
        {
            string k = EdgeKey(a, b);
            List<int> l;
            if (!d.TryGetValue(k, out l)) { l = new List<int>(); d[k] = l; }
            l.Add(tri);
        }
        private static void Propagate(YMMesh m, Dictionary<string, List<int>> edges,
            bool[] visited, Queue<int> q, int cur, int a, int b)
        {
            List<int> l;
            if (!edges.TryGetValue(EdgeKey(a, b), out l)) return;
            for (int i = 0; i < l.Count; i++)
            {
                int nb = l[i];
                if (nb == cur || visited[nb]) continue;
                var t = m.Triangles[nb];
                // 邻居在同一无向边上也必须是 a->b 方向；同向则翻转邻居
                if (SameDirection(t, a, b))
                {
                    m.Triangles[nb] = new YMTriangle(t.A, t.C, t.B);
                }
                visited[nb] = true;
                q.Enqueue(nb);
            }
        }
        private static bool SameDirection(YMTriangle t, int a, int b) =>
            (t.A == a && t.B == b) || (t.B == a && t.C == b) || (t.C == a && t.A == b);
    }
}
