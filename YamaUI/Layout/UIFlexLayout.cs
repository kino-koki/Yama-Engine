using YamaUI.Core;

namespace YamaUI.Layout
{
    public enum UIFlexJustify { Start, Center, End, SpaceBetween, SpaceAround, SpaceEvenly }
    public enum UIFlexAlign { Start, Center, End, Stretch }

    /// <summary>CSS Flex 子集：主轴 grow/shrink、justify、交叉轴 align、wrap。附加属性稀疏存储。</summary>
    public sealed class UIFlexLayout : UILayout
    {
        private static readonly Dictionary<UIElement, FlexItem> s_items = new Dictionary<UIElement, FlexItem>();
        private struct FlexItem { public float Grow; public float Shrink; public float Basis; }
        private struct FlexLine { public int First; public int Count; public float Cross; public float Main; }
        private readonly List<FlexLine> _lines = new List<FlexLine>();

        public UIOrientation Direction { get; set; } = UIOrientation.Horizontal;
        public UIFlexJustify Justify { get; set; } = UIFlexJustify.Start;
        public UIFlexAlign Align { get; set; } = UIFlexAlign.Stretch;
        public bool Wrap { get; set; }
        public float Spacing { get; set; } = 4f;

        public static void SetGrow(UIElement e, float grow, float shrink = 1f, float basis = 0f)
        { s_items[e] = new FlexItem { Grow = grow, Shrink = shrink, Basis = basis }; if (e.Parent != null) e.Parent.InvalidateMeasure(); }
        private static FlexItem Item(UIElement e)
        { FlexItem f; return s_items.TryGetValue(e, out f) ? f : new FlexItem { Shrink = 1f }; }

        public override UISize Measure(UIElement owner, UISize available)
        {
            bool horiz = Direction == UIOrientation.Horizontal;
            float limit = horiz ? available.Width : available.Height;
            var kids = Visible(owner);
            _lines.Clear();
            float used = 0f, cross = 0f, widest = 0f;
            int first = 0, count = 0;
            for (int i = 0; i < kids.Count; i++)
            {
                var c = kids[i];
                var f = Item(c);
                c.Measure(new UISize(float.PositiveInfinity, float.PositiveInfinity));
                float basis = f.Basis > 0f ? f.Basis : (horiz ? c.DesiredSize.Width : c.DesiredSize.Height);
                float cr = horiz ? c.DesiredSize.Height : c.DesiredSize.Width;
                float extra = count > 0 ? Spacing : 0f;
                if (Wrap && count > 0 && !float.IsPositiveInfinity(limit) && used + extra + basis > limit)
                {
                    _lines.Add(new FlexLine { First = first, Count = count, Main = used, Cross = cross });
                    widest = Math.Max(widest, used); first = i; count = 0; used = 0f; cross = 0f; extra = 0f;
                }
                used += extra + basis;
                cross = Math.Max(cross, cr);
                count++;
            }
            if (count > 0) { _lines.Add(new FlexLine { First = first, Count = count, Main = used, Cross = cross }); widest = Math.Max(widest, used); }
            float totalCross = 0f;
            for (int i = 0; i < _lines.Count; i++) totalCross += (i > 0 ? Spacing : 0f) + _lines[i].Cross;
            return horiz ? new UISize(widest, totalCross) : new UISize(totalCross, widest);
        }

        public override void Arrange(UIElement owner, UIRect final)
        {
            bool horiz = Direction == UIOrientation.Horizontal;
            float mainSize = horiz ? final.Width : final.Height;
            var kids = Visible(owner);
            float crossPos = horiz ? final.Y : final.X;
            for (int li = 0; li < _lines.Count; li++)
            {
                var ln = _lines[li];
                int last = Math.Min(ln.First + ln.Count, kids.Count);
                var sizes = new float[ln.Count];
                float totalBasis = 0f, totalGrow = 0f, totalShrink = 0f;
                for (int i = ln.First, k = 0; i < last; i++, k++)
                {
                    var f = Item(kids[i]);
                    sizes[k] = f.Basis > 0f ? f.Basis : (horiz ? kids[i].DesiredSize.Width : kids[i].DesiredSize.Height);
                    totalBasis += sizes[k]; totalGrow += f.Grow; totalShrink += f.Shrink * sizes[k];
                }
                float gapTotal = Spacing * Math.Max(0, ln.Count - 1);
                float free = mainSize - totalBasis - gapTotal;
                if (free > 0f && totalGrow > 0f)
                {
                    for (int i = ln.First, k = 0; i < last; i++, k++) sizes[k] += free * Item(kids[i]).Grow / totalGrow;
                }
                else if (free < 0f && totalShrink > 0f)
                {
                    for (int i = ln.First, k = 0; i < last; i++, k++)
                        sizes[k] = Math.Max(0f, sizes[k] + free * (Item(kids[i]).Shrink * sizes[k]) / totalShrink);
                }
                float consumed = gapTotal;
                for (int k = 0; k < ln.Count; k++) consumed += sizes[k];
                float gap = Spacing, pos = horiz ? final.X : final.Y;
                switch (Justify)
                {
                    case UIFlexJustify.Center: pos += (mainSize - consumed) * 0.5f; break;
                    case UIFlexJustify.End: pos += mainSize - consumed; break;
                    case UIFlexJustify.SpaceBetween:
                        if (ln.Count > 1) gap = Spacing + (mainSize - consumed + gapTotal - Spacing * (ln.Count - 1)) / (ln.Count - 1);
                        break;
                    case UIFlexJustify.SpaceAround:
                        gap = Spacing + (mainSize - consumed) / Math.Max(1, ln.Count);
                        pos += gap * 0.5f - Spacing * 0.5f;
                        break;
                    case UIFlexJustify.SpaceEvenly:
                        gap = (mainSize - consumed + gapTotal) / Math.Max(1, ln.Count + 1);
                        pos += gap - Spacing;
                        break;
                }
                for (int i = ln.First, k = 0; i < last; i++, k++)
                {
                    var c = kids[i];
                    UIRect slot = horiz
                        ? new UIRect(pos, crossPos, sizes[k], ln.Cross)
                        : new UIRect(crossPos, pos, ln.Cross, sizes[k]);
                    if (Align == UIFlexAlign.Center || Align == UIFlexAlign.Start || Align == UIFlexAlign.End)
                    {
                        float cr = horiz ? c.DesiredSize.Height : c.DesiredSize.Width;
                        float off = Align == UIFlexAlign.Center ? (ln.Cross - cr) * 0.5f
                                  : Align == UIFlexAlign.End ? ln.Cross - cr : 0f;
                        slot = horiz ? new UIRect(slot.X, slot.Y + off, slot.Width, Math.Min(cr, slot.Height))
                                     : new UIRect(slot.X + off, slot.Y, Math.Min(cr, slot.Width), slot.Height);
                    }
                    c.Arrange(slot);
                    pos += sizes[k] + Math.Max(0f, gap);
                }
                crossPos += ln.Cross + Spacing;
            }
        }
    }
}
