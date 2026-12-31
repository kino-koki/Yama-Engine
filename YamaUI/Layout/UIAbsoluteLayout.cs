using YamaUI.Core;

namespace YamaUI.Layout
{
    /// <summary>自由定位：附加 X/Y（相对内容区左上），可指定宽高，无自动排布开销。</summary>
    public sealed class UIAbsoluteLayout : UILayout
    {
        private static readonly Dictionary<UIElement, UIPoint> s_pos = new Dictionary<UIElement, UIPoint>();
        public static void SetPosition(UIElement e, float x, float y)
        { s_pos[e] = new UIPoint(x, y); if (e.Parent != null) e.Parent.InvalidateArrange(); }
        public static UIPoint GetPosition(UIElement e) { UIPoint p; return s_pos.TryGetValue(e, out p) ? p : UIPoint.Zero; }

        public override UISize Measure(UIElement owner, UISize available)
        {
            float w = 0f, h = 0f;
            foreach (var c in Visible(owner))
            {
                c.Measure(new UISize(float.PositiveInfinity, float.PositiveInfinity));
                var p = GetPosition(c);
                w = Math.Max(w, p.X + c.DesiredSize.Width);
                h = Math.Max(h, p.Y + c.DesiredSize.Height);
            }
            return new UISize(w, h);
        }

        public override void Arrange(UIElement owner, UIRect final)
        {
            foreach (var c in Visible(owner))
            {
                var p = GetPosition(c);
                var slot = new UIRect(final.X + p.X, final.Y + p.Y, c.DesiredSize.Width, c.DesiredSize.Height);
                c.Arrange(slot);
            }
        }
    }
}
