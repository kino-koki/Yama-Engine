using System;
using System.Collections.Generic;

namespace YamaModel.Core
{
    /// <summary>
    /// 给 AI / CLI / 检查器的几何观察面：在严格水密网格上算拓扑不变量、
    /// 体积与表面质心、面积分布、包围球。只读，不改动网格、不做任何修复
    /// （零面积扇形面按设计保留，统计里单列退化面数）。
    /// 呼应 Forma/Sculta 的 inspect 语义：一次调用给足判断实体是否需要再迭代的信息。
    /// </summary>
    public static class YMAnalysis
    {
        public static YMAnalysisReport Analyze(YMMesh mesh)
        {
            var r = new YMAnalysisReport();
            if (mesh == null) return r;
            r.Vertices = mesh.VertexCount;
            r.Triangles = mesh.TriangleCount;
            r.Volume = mesh.Volume();
            r.SurfaceArea = mesh.SurfaceArea();
            var bounds = mesh.Bounds();
            r.BoundsCenter = bounds.Center;
            r.BoundsSize = bounds.Size;

            var counts = new Dictionary<string, int>();
            var parent = new int[mesh.Vertices.Count];
            for (int i = 0; i < parent.Length; i++) parent[i] = i;
            for (int i = 0; i < mesh.Triangles.Count; i++)
            {
                var t = mesh.Triangles[i];
                Step(counts, t.A, t.B); Step(counts, t.B, t.C); Step(counts, t.C, t.A);
                Union(parent, t.A, t.B); Union(parent, t.A, t.C);
            }
            r.Edges = counts.Count;
            foreach (var kv in counts) if (kv.Value == 1) r.BoundaryEdges++;
            r.EulerCharacteristic = r.Vertices - r.Edges + r.Triangles;

            var used = new HashSet<int>();
            foreach (var t in mesh.Triangles) { used.Add(t.A); used.Add(t.B); used.Add(t.C); }
            var roots = new HashSet<int>();
            foreach (var v in used) roots.Add(Find(parent, v));
            r.Components = roots.Count;
            // 闭合可定向曲面（可含多个连通壳，如带空腔实体）：V-E+F = 2C-2g
            // 只按 C=1 算会把「两个不连通球壳」误判成 genus=-1 之类奇异值。
            if (r.BoundaryEdges == 0 && r.Components > 0)
                r.Genus = Math.Max(0, (int)Math.Round((2.0 * r.Components - r.EulerCharacteristic) / 2.0));

            double minA = double.MaxValue, maxA = 0, sumArea = 0;
            var surf = YMVector3.Zero;
            var volC = YMVector3.Zero;
            double vol = 0;
            for (int i = 0; i < mesh.Triangles.Count; i++)
            {
                double a = mesh.TriangleArea(i);
                minA = Math.Min(minA, a); maxA = Math.Max(maxA, a); sumArea += a;
                if (a < YMMesh.Epsilon * YMMesh.Epsilon) r.DegenerateTriangles++;
                surf += mesh.TriangleCenter(i) * a;
                // 带符号四面体分解（第四顶点为原点），体积与质心同源
                var p = mesh.Vertices[mesh.Triangles[i].A];
                var q = mesh.Vertices[mesh.Triangles[i].B];
                var s = mesh.Vertices[mesh.Triangles[i].C];
                double vi = YMVector3.Dot(p, YMVector3.Cross(q, s)) / 6.0;
                vol += vi;
                volC += (p + q + s) * (vi * 0.25);
            }
            r.MinTriangleArea = r.Triangles > 0 ? minA : 0;
            r.MaxTriangleArea = maxA;
            r.SurfaceCentroid = sumArea > 0 ? surf / sumArea : bounds.Center;
            r.VolumeCentroid = Math.Abs(vol) > 1e-12 ? volC / vol : r.SurfaceCentroid;

            // Ritter 近似包围球：AABB 中心起球，再对每个越界点扩张
            var c = bounds.Center;
            double rad = 0;
            for (int i = 0; i < mesh.Vertices.Count; i++) rad = Math.Max(rad, mesh.Vertices[i].DistanceTo(c));
            for (int i = 0; i < mesh.Vertices.Count; i++)
            {
                var p = mesh.Vertices[i];
                double d = p.DistanceTo(c);
                if (d <= rad) continue;
                double nd = (d + rad) * 0.5;
                c = c + (p - c) * ((d - rad) / (2.0 * d));
                rad = nd;
            }
            r.BoundingSphereCenter = c;
            r.BoundingSphereRadius = rad;
            return r;
        }

        /// <summary>给 AI 智能体的一行观察串（Inspect() 风格）。</summary>
        public static string Describe(YMMesh mesh)
        {
            var r = Analyze(mesh);
            return "analysis verts=" + r.Vertices + " tris=" + r.Triangles + " edges=" + r.Edges +
                   " boundary=" + r.BoundaryEdges + " comps=" + r.Components +
                   " euler=" + r.EulerCharacteristic + " genus=" + r.Genus +
                   " vol=" + r.Volume.ToString("0.####") + " area=" + r.SurfaceArea.ToString("0.####") +
                   " centroid=" + r.VolumeCentroid + " sphereR=" + r.BoundingSphereRadius.ToString("0.####") +
                   " degenerate=" + r.DegenerateTriangles;
        }

        private static string Key(int a, int b) => a < b ? a + ":" + b : b + ":" + a;
        private static void Step(Dictionary<string, int> d, int a, int b)
        {
            string k = Key(a, b); int c; d.TryGetValue(k, out c); d[k] = c + 1;
        }
        private static int Find(int[] p, int x)
        {
            while (p[x] != x) { p[x] = p[p[x]]; x = p[x]; }
            return x;
        }
        private static void Union(int[] p, int a, int b)
        {
            int ra = Find(p, a), rb = Find(p, b);
            if (ra != rb) p[rb] = ra;
        }
    }

    public sealed class YMAnalysisReport
    {
        public int Vertices, Triangles, Edges, BoundaryEdges, Components, Genus;
        public int EulerCharacteristic;
        public int DegenerateTriangles;
        public double Volume, SurfaceArea;
        public double MinTriangleArea, MaxTriangleArea, BoundingSphereRadius;
        public YMVector3 SurfaceCentroid, VolumeCentroid, BoundsCenter, BoundsSize, BoundingSphereCenter;
        public bool IsClosedConnected => BoundaryEdges == 0 && Components == 1;
        public override string ToString() => "analysis verts=" + Vertices + " tris=" + Triangles +
            " edges=" + Edges + " boundary=" + BoundaryEdges + " comps=" + Components +
            " euler=" + EulerCharacteristic + " genus=" + Genus + " vol=" + Volume.ToString("0.####") +
            " area=" + SurfaceArea.ToString("0.####") + " sphereR=" + BoundingSphereRadius.ToString("0.####");
    }
}
