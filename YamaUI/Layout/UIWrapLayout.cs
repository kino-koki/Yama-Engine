using YamaUI.Core;

namespace YamaUI.Layout
{
    /// <summary>流式换行布局：主轴放不下就换到下一行/列。</summary>
    public sealed class UIWrapLayout : UILayout
    {
        public UIOrientation Orientation { get; set; } = UIOrientation.Horizontal;
        public float Spacing { get; set; } = 4f;

        private struct Line { public float MainStart; public float CrossStart; public float MainSize; public float CrossSize; public int First; public int Count; }
        private readonly List<Line> _lines = new List<Line>();

        public override UISize Measure(UIElement owner, UISize available)
        {
            var kids = Visible(owner);
            _lines.Clear();
            bool horiz = Orientation == UIOrientation.Horizontal;
            float limit = horiz ? available.Width : available.Height;
            float cross = 0f, totalMain = 0f, lineMain = 0f, lineCross = 0f;
            int first = 0, count = 0;
            for (int i = 0; i < kids.Count; i++)
            {
                var c = kids[i];
                c.Measure(new UISize(float.PositiveInfinity, float.PositiveInfinity));
                float m = horiz ? c.DesiredSize.Width : c.DesiredSize.Height;
                float cr = horiz ? c.DesiredSize.Height : c.DesiredSize.Width;
                float extra = count > 0 ? Spacing : 0f;
                if (count > 0 && !float.IsPositiveInfinity(limit) && lineMain + extra + m > limit)
                {
                    _lines.Add(new Line { CrossStart = cross, MainSize = lineMain, CrossSize = lineCross, First = first, Count = count });
                    cross += lineCross + Spacing;
                    totalMain = Math.Max(totalMain, lineMain);
                    lineMain = m; lineCross = cr; first = i; count = 1;
                }
                else { lineMain += extra + m; lineCross = Math.Max(lineCross, cr); count++; }
            }
            if (count > 0)
            {
                _lines.Add(new Line { CrossStart = cross, MainSize = lineMain, CrossSize = lineCross, First = first, Count = count });
                cross += lineCross;
                totalMain = Math.Max(totalMain, lineMain);
            }
            return horiz ? new UISize(totalMain, cross) : new UISize(cross, totalMain);
        }

        public override void Arrange(UIElement owner, UIRect final)
        {
            var kids = Visible(owner);
            bool horiz = Orientation == UIOrientation.Horizontal;
            for (int li = 0; li < _lines.Count; li++)
            {
                var ln = _lines[li];
                float pos = horiz ? final.X : final.Y;
                for (int i = ln.First; i < ln.First + ln.Count && i < kids.Count; i++)
                {
                    var c = kids[i];
                    float m = horiz ? c.DesiredSize.Width : c.DesiredSize.Height;
                    UIRect slot = horiz
                        ? new UIRect(pos, final.Y + ln.CrossStart, m, ln.CrossSize)
                        : new UIRect(final.X + ln.CrossStart, pos, ln.CrossSize, m);
                    ApplyAlignment(c, ref slot);
                    c.Arrange(slot);
                    pos += (horiz ? slot.Width : slot.Height) + Spacing;
                }
            }
        }
    }
}
