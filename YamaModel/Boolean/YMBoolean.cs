using YamaModel.Core;

namespace YamaModel.Boolean
{
    /// <summary>
    /// 精确多面体 CSG 布尔：把网格转成凸多边形 -> 实体 BSP 树 -> 经典 ClipTo/Invert 组合 -> 三角化 -> weld。
    /// 全程 double，输入为流形网格时输出经 YMRepair.Clean 收敛到流形网格，由 YMValidator 校验（严格模式可回滚）。
    /// 这是二次深度开发：参照 Manifold (Apache-2.0) 的「保证流形输出」目标与 BSP-CSG 谱系算法，
    /// 用 C# 重写，不 vendor 任何第三方源码/二进制。
    /// </summary>
    public static class YMBoolean
    {
        public static YMMesh Union(YMMesh a, YMMesh b) => Run(a, b, 0);
        public static YMMesh Subtract(YMMesh a, YMMesh b) => Run(a, b, 1);
        public static YMMesh Intersect(YMMesh a, YMMesh b) => Run(a, b, 2);
        public static YMMesh Xor(YMMesh a, YMMesh b) => Run(a, b, 3);

        public static YMMesh Run(YMMesh a, YMMesh b, int op)
        {
            var na = new YMBspNode(ToPolygons(a));
            var nb = new YMBspNode(ToPolygons(b));
            List<YMPolygon> result;
            switch (op)
            {
                case 0: // csg.js union
                    na.ClipTo(nb);
                    nb.ClipTo(na);
                    nb.Invert(); nb.ClipTo(na); nb.Invert();
                    na.Build(nb.AllPolygons());
                    result = na.AllPolygons();
                    break;
                case 1: // subtract（csg.js 语义：先反转 A 的内部/外部，最后再反转回来）
                    na.Invert();
                    na.ClipTo(nb);
                    nb.ClipTo(na);
                    nb.Invert(); nb.ClipTo(na); nb.Invert();
                    na.Build(nb.AllPolygons());
                    na.Invert();
                    result = na.AllPolygons();
                    break;
                case 2: // intersect
                    na.Invert();
                    nb.ClipTo(na);
                    nb.Invert();
                    na.ClipTo(nb);
                    nb.ClipTo(na);
                    na.Build(nb.AllPolygons());
                    na.Invert();
                    result = na.AllPolygons();
                    break;
                default: // xor = (a-b) union (b-a)
                    var x1 = Subtract(a, b);
                    var x2 = Subtract(b, a);
                    return Union(x1, x2);
            }
            var mesh = FromPolygons(result);
            return YMRepair.Clean(mesh, 1e-6);
        }

        public static List<YMPolygon> ToPolygons(YMMesh mesh)
        {
            var r = new List<YMPolygon>(mesh.Triangles.Count);
            for (int i = 0; i < mesh.Triangles.Count; i++)
            {
                var t = mesh.Triangles[i];
                var a = mesh.Vertices[t.A]; var b = mesh.Vertices[t.B]; var c = mesh.Vertices[t.C];
                // 内核刻意保留零面积扇形面承载 T-junction 子边配对，但它们不能进 BSP：
                // 共线三点的平面法线为零向量，会使 BSP 分割平面退化（见 YMBspNode.Build）。
                // 仅在布尔输入侧过滤，网格本体与导出链不变；输出仍由 YMRepair.Clean 收敛闭合。
                if (YMVector3.Cross(b - a, c - a).LengthSquared < 1e-20) continue;
                r.Add(new YMPolygon(new List<YMVector3> { a, b, c }));
            }
            return r;
        }

        public static YMMesh FromPolygons(List<YMPolygon> polygons)
        {
            var m = new YMMesh { Name = "boolean" };
            foreach (var p in polygons)
            {
                if (p.Vertices.Count < 3) continue;
                for (int i = 1; i < p.Vertices.Count - 1; i++)
                    m.AddTriangle(p.Vertices[0], p.Vertices[i], p.Vertices[i + 1]);
            }
            return m;
        }

        /// <summary>批量布尔（CSG 树优化的简单替代：顺序折叠，适合 Forma-Pipe 的管道序列）。</summary>
        public static YMMesh Batch(IList<YMMesh> meshes, int op = 0)
        {
            if (meshes == null || meshes.Count == 0) return new YMMesh();
            var acc = meshes[0].Clone();
            for (int i = 1; i < meshes.Count; i++)
                acc = Run(acc, meshes[i], op);
            return acc;
        }
    }
}
