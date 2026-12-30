using YamaUI.Core;
using YamaUI.Rendering;
using YamaUI.Layout;

namespace YamaUI.Controls
{
    /// <summary>轻量提示：附着到元素，鼠标悬停时由宿主决定显示（无独立窗口）。</summary>
    public sealed class UIToolTip : UILabel
    {
        public float DelaySeconds { get; set; } = 0.6f;
        public UIToolTip(string text = "") : base(text)
        {
            CornerRadius = 3f;
            BorderThickness = 1f;
            Padding = new UIThickness(6f, 3f, 6f, 3f);
            Visibility = UIVisibility.Collapsed;
        }
        protected override UIColor CurrentBackground() => Theme.SurfaceRaised;
        protected override UIColor CurrentBorder() => Theme.BorderStrong;
        public void ShowAt(UIPoint p)
        {
            UIAbsoluteLayout.SetPosition(this, p.X + 12f, p.Y + 16f);
            Visibility = UIVisibility.Visible;
        }
        public void Hide() { Visibility = UIVisibility.Collapsed; }
    }
}
