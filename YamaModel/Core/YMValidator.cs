namespace YamaModel.Core
{
    public sealed class YMValidationReport
    {
        public int BoundaryEdges;
        public int NonManifoldEdges;
        public int DegenerateTriangles;
        public int FlippedPairs;
        public double Volume;
        public bool IsWatertight => BoundaryEdges == 0 && NonManifoldEdges == 0 && FlippedPairs == 0;
        public override string ToString() => "volume=" + Volume.ToString("0.####") +
            " boundary=" + BoundaryEdges + " nonmanifold=" + NonManifoldEdges +
            " degenerate=" + DegenerateTriangles + " flipped=" + FlippedPairs +
            (IsWatertight ? " [watertight]" : " [INVALID]");
    }

    /// <summary>拓扑校验：水密性、非流形边、边界边、绕向不一致、退化三角形、体积符号。</summary>
    public static class YMValidator
    {
        private static string EdgeKey(int a, int b) => a < b ? a + ":" + b : b + ":" + a;

        public static YMValidationReport Validate(YMMesh mesh, double eps = YMMesh.Epsilon)
        {
            var r = new YMValidationReport();
            var counts = new Dictionary<string, int>();
            var dirs = new Dictionary<string, int>();
            for (int i = 0; i < mesh.Triangles.Count; i++)
            {
                var t = mesh.Triangles[i];
                if (mesh.TriangleArea(i) < eps * eps) r.DegenerateTriangles++;
                Step(counts, dirs, t.A, t.B);
                Step(counts, dirs, t.B, t.C);
                Step(counts, dirs, t.C, t.A);
            }
            foreach (var kv in counts)
            {
                if (kv.Value == 1) r.BoundaryEdges++;
                else if (kv.Value > 2) r.NonManifoldEdges++;
                else
                {
                    int d;
                    if (dirs.TryGetValue(kv.Key, out d) && d != 0) r.FlippedPairs++;
                }
            }
            r.Volume = mesh.Volume();
            return r;
        }
        private static void Step(Dictionary<string, int> counts, Dictionary<string, int> dirs, int a, int b)
        {
            string k = EdgeKey(a, b);
            int c;
            counts.TryGetValue(k, out c); counts[k] = c + 1;
            int d;
            dirs.TryGetValue(k, out d); dirs[k] = d + (a < b ? 1 : -1);
        }

        /// <summary>严格模式：无效实体直接拒绝（呼应 Forma 的 strict 语义）。</summary>
        public static bool Strict(YMMesh mesh) => Validate(mesh).IsWatertight;
    }

    /// <summary>轻量修复：weld + 去退化 + 保证朝外。不声称能修任意自交，但覆盖布尔常见输出。</summary>
    public static class YMRepair
    {
        public static YMMesh Clean(YMMesh mesh, double eps = YMMesh.Epsilon)
        {
            // BSP-CSG 的裁剪边界普遍带 T-junction；先焊点，再把边内 T 点插入相邻三角形，
            // 使每条子边被两个面反向共享，最后统一朝外。体积不变，只重建索引。
            var welded = mesh.Weld(eps);
            var closed = YMTJunctions.Remove(welded, eps);
            return closed.EnsureOutward();
        }
    }
}
