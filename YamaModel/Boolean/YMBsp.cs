using YamaModel.Core;

namespace YamaModel.Boolean
{
    /// <summary>平面：normal·p = w。BSP 分割、多边形裁剪、点分类共用。</summary>
    public sealed class YMPlane
    {
        public YMVector3 Normal;
        public double W;
        public double Epsilon = 1e-9;
        public YMPlane() { }
        public YMPlane(YMVector3 n, double w) { Normal = n; W = w; }
        public static YMPlane FromPoints(YMVector3 a, YMVector3 b, YMVector3 c)
        {
            var n = YMVector3.Cross(b - a, c - a).Normalized;
            return new YMPlane(n, YMVector3.Dot(n, a));
        }
        public YMPlane Clone() => new YMPlane(Normal, W) { Epsilon = Epsilon };
        public void Flip() { Normal = -Normal; W = -W; }
        public double SignedDistance(YMVector3 p) => YMVector3.Dot(Normal, p) - W;

        public const int Coplanar = 0;
        public const int Front = 1;
        public const int Back = 2;
        public const int Spanning = 3;

        /// <summary>Sutherland–Hodgman 风格多边形分割，双精度，保持源多边形法线。</summary>
        public void SplitPolygon(YMPolygon polygon,
            List<YMPolygon> coplanarFront, List<YMPolygon> coplanarBack,
            List<YMPolygon> front, List<YMPolygon> back)
        {
            int polygonType = 0;
            var types = new List<int>();
            for (int i = 0; i < polygon.Vertices.Count; i++)
            {
                double t = SignedDistance(polygon.Vertices[i]);
                int type = t < -Epsilon ? Back : (t > Epsilon ? Front : Coplanar);
                polygonType |= type;
                types.Add(type);
            }
            switch (polygonType)
            {
                case Coplanar:
                    if (YMVector3.Dot(Normal, polygon.Plane.Normal) > 0) coplanarFront.Add(polygon);
                    else coplanarBack.Add(polygon);
                    break;
                case Front: front.Add(polygon); break;
                case Back: back.Add(polygon); break;
                case Spanning:
                {
                    var f = new List<YMVector3>();
                    var b = new List<YMVector3>();
                    for (int i = 0; i < polygon.Vertices.Count; i++)
                    {
                        int j = (i + 1) % polygon.Vertices.Count;
                        var vi = polygon.Vertices[i]; var vj = polygon.Vertices[j];
                        int ti = types[i], tj = types[j];
                        if (ti != Back) f.Add(vi);
                        if (ti != Front) b.Add(vi);
                        if ((ti | tj) == Spanning)
                        {
                            double denom = YMVector3.Dot(Normal, vj - vi);
                            if (System.Math.Abs(denom) > 1e-15)
                            {
                                double t = (W - YMVector3.Dot(Normal, vi)) / denom;
                                var v = YMVector3.Lerp(vi, vj, t);
                                f.Add(v); b.Add(v);
                            }
                        }
                    }
                    if (f.Count >= 3) front.Add(new YMPolygon(f, polygon.Plane.Clone()));
                    if (b.Count >= 3) back.Add(new YMPolygon(b, polygon.Plane.Clone()));
                    break;
                }
            }
        }
    }

    /// <summary>凸多边形（BSP 裁剪产物）+ 所属平面法线。</summary>
    public sealed class YMPolygon
    {
        public List<YMVector3> Vertices;
        public YMPlane Plane;
        public YMPolygon(List<YMVector3> vertices, YMPlane plane = null)
        {
            Vertices = vertices ?? new List<YMVector3>();
            Plane = plane ?? (Vertices.Count >= 3 ? YMPlane.FromPoints(Vertices[0], Vertices[1], Vertices[2]) : new YMPlane(YMVector3.UnitY, 0));
        }
        public YMPolygon Flip()
        {
            Vertices.Reverse();
            Plane.Flip();
            return this;
        }
        public YMPolygon Clone()
        {
            var p = new YMPolygon(new List<YMVector3>(Vertices), Plane.Clone());
            return p;
        }
    }

    /// <summary>实体 BSP 树：BSP-CSG 的经典 ClipTo / Invert / Build 三操作组合出布尔。</summary>
    public sealed class YMBspNode
    {
        public YMPlane Plane;
        public readonly List<YMPolygon> Polygons = new List<YMPolygon>();
        public YMBspNode Front;
        public YMBspNode Back;

        public YMBspNode() { }
        public YMBspNode(List<YMPolygon> polygons) { if (polygons != null && polygons.Count > 0) Build(polygons); }

        public YMBspNode Clone()
        {
            var n = new YMBspNode();
            if (Plane != null) n.Plane = Plane.Clone();
            foreach (var p in Polygons) n.Polygons.Add(p.Clone());
            if (Front != null) n.Front = Front.Clone();
            if (Back != null) n.Back = Back.Clone();
            return n;
        }

        public void Build(List<YMPolygon> polygons)
        {
            if (polygons == null || polygons.Count == 0) return;
            // 高危防护：共线/零面积三角形会得到 Normal=Zero 的退化平面
            // （SignedDistance 恒为 0 → 所有点判 Coplanar → 整棵树塌成一层，
            //   后续 ClipTo/Invert 语义崩坏，迭代布尔输出非流形）。
            // 退化多边形不参与分割；选择第一个法线长度 > 0 的平面作为分割面。
            if (Plane == null)
            {
                for (int i = 0; i < polygons.Count; i++)
                {
                    var pl = polygons[i].Plane;
                    if (pl != null && pl.Normal.LengthSquared > 1e-24) { Plane = pl.Clone(); break; }
                }
            }
            if (Plane == null || Plane.Normal.LengthSquared <= 1e-24)
            {
                foreach (var p in polygons) Polygons.Add(p);
                return;
            }
            var front = new List<YMPolygon>();
            var back = new List<YMPolygon>();
            for (int i = 0; i < polygons.Count; i++)
            {
                var p = polygons[i];
                if (p.Plane == null || p.Plane.Normal.LengthSquared <= 1e-24) { Polygons.Add(p); continue; }
                Plane.SplitPolygon(p, Polygons, Polygons, front, back);
            }
            if (front.Count > 0) { if (Front == null) Front = new YMBspNode(); Front.Build(front); }
            if (back.Count > 0) { if (Back == null) Back = new YMBspNode(); Back.Build(back); }
        }

        public void Invert()
        {
            foreach (var p in Polygons) p.Flip();
            if (Plane != null) Plane.Flip();
            if (Front != null) Front.Invert();
            if (Back != null) Back.Invert();
            var tmp = Front; Front = Back; Back = tmp;
        }

        public List<YMPolygon> ClipPolygons(List<YMPolygon> polygons)
        {
            if (Plane == null) return new List<YMPolygon>(polygons);
            var front = new List<YMPolygon>();
            var back = new List<YMPolygon>();
            for (int i = 0; i < polygons.Count; i++)
                Plane.SplitPolygon(polygons[i], front, back, front, back);
            if (Front != null) front = Front.ClipPolygons(front);
            if (Back != null) back = Back.ClipPolygons(back);
            else back.Clear();
            front.AddRange(back);
            return front;
        }

        public void ClipTo(YMBspNode bsp)
        {
            var kept = bsp.ClipPolygons(Polygons);
            Polygons.Clear(); Polygons.AddRange(kept);
            if (Front != null) Front.ClipTo(bsp);
            if (Back != null) Back.ClipTo(bsp);
        }

        public List<YMPolygon> AllPolygons()
        {
            var r = new List<YMPolygon>(Polygons);
            if (Front != null) r.AddRange(Front.AllPolygons());
            if (Back != null) r.AddRange(Back.AllPolygons());
            return r;
        }
    }
}
