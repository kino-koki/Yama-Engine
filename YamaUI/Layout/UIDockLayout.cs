using YamaUI.Core;

namespace YamaUI.Layout
{
    public enum UIDock { Left, Top, Right, Bottom, Fill }
    /// <summary>边缘停靠布局：四边优先，最后一个 Fill 占剩余区。</summary>
    public sealed class UIDockLayout : UILayout
    {
        private static readonly Dictionary<UIElement, UIDock> s_dock = new Dictionary<UIElement, UIDock>();
        public static void SetDock(UIElement e, UIDock d) { s_dock[e] = d; if (e.Parent != null) e.Parent.InvalidateMeasure(); }
        private static UIDock DockOf(UIElement e) { UIDock d; return s_dock.TryGetValue(e, out d) ? d : UIDock.Left; }

        public override UISize Measure(UIElement owner, UISize available)
        {
            float w = 0f, h = 0f;
            foreach (var c in Visible(owner))
            {
                c.Measure(available);
                var d = DockOf(c);
                if (d == UIDock.Left || d == UIDock.Right) { w += c.DesiredSize.Width; h = Math.Max(h, c.DesiredSize.Height); }
                else { w = Math.Max(w, c.DesiredSize.Width); h += c.DesiredSize.Height; }
            }
            return new UISize(w, h);
        }

        public override void Arrange(UIElement owner, UIRect final)
        {
            float l = final.X, t = final.Y, r = final.Right, b = final.Bottom;
            var kids = Visible(owner);
            for (int i = 0; i < kids.Count; i++)
            {
                var c = kids[i];
                bool last = i == kids.Count - 1;
                var d = last ? UIDock.Fill : DockOf(c);
                UIRect slot;
                switch (d)
                {
                    case UIDock.Top: slot = new UIRect(l, t, Math.Max(0f, r - l), c.DesiredSize.Height); t += slot.Height; break;
                    case UIDock.Bottom: slot = new UIRect(l, b - c.DesiredSize.Height, Math.Max(0f, r - l), c.DesiredSize.Height); b -= slot.Height; break;
                    case UIDock.Left: slot = new UIRect(l, t, c.DesiredSize.Width, Math.Max(0f, b - t)); l += slot.Width; break;
                    case UIDock.Right: slot = new UIRect(r - c.DesiredSize.Width, t, c.DesiredSize.Width, Math.Max(0f, b - t)); r -= slot.Width; break;
                    default: slot = new UIRect(l, t, Math.Max(0f, r - l), Math.Max(0f, b - t)); break;
                }
                ApplyAlignment(c, ref slot);
                c.Arrange(slot);
            }
        }
    }
}
