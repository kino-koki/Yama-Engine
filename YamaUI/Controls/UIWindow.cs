using YamaUI.Core;
using YamaUI.Layout;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    /// <summary>顶层窗口：标题栏 + 内容区，支持拖动与关闭，无原生窗口句柄依赖。</summary>
    public class UIWindow : UIControl
    {
        public string Title { get; set; } = "YamaUI";
        public float TitleBarHeight { get; set; } = 28f;
        public bool ShowClose { get; set; } = true;
        public bool IsMovable { get; set; } = true;
        public event Action Closed;
        private readonly UIPanel _content;

        public UIPanel Content => _content;

        public UIWindow(string title = "YamaUI", UILayout contentLayout = null)
        {
            Title = title ?? "";
            CornerRadius = 6f;
            BorderThickness = 1f;
            _content = new UIPanel(contentLayout);
            _content.Margin = new UIThickness(1f);
            Add(_content);
            Layout = new UIWindowLayout(this);
            AddHandler("Drag", OnDrag);
            AddHandler("Click", OnClick);
        }

        private void OnClick(UIElement s, UIEventArgs e)
        {
            var pe = e as UIPointerEventArgs;
            if (pe == null || !ShowClose) return;
            var close = new UIRect(Bounds.Right - TitleBarHeight, Bounds.Y, TitleBarHeight, TitleBarHeight);
            if (close.Contains(pe.Position))
            {
                Visibility = UIVisibility.Collapsed;
                if (Closed != null) Closed();
                pe.Handled = true;
            }
        }

        private void OnDrag(UIElement s, UIEventArgs e)
        {
            var pe = e as UIPointerEventArgs;
            if (pe == null || !IsMovable) return;
            var p = UIAbsoluteLayout.GetPosition(this);
            UIAbsoluteLayout.SetPosition(this, p.X + pe.Delta.X, p.Y + pe.Delta.Y);
        }

        protected override UIColor CurrentBackground() => Theme.Background;
        protected override UIColor CurrentBorder() => Theme.BorderStrong;

        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            var bar = new UIRect(Bounds.X, Bounds.Y, Bounds.Width, TitleBarHeight);
            list.FillRoundedRect(new UIRect(Bounds.X, Bounds.Y, Bounds.Width, TitleBarHeight + 4f), Theme.SurfaceRaised, CornerRadius);
            list.FillRect(new UIRect(Bounds.X, bar.Bottom - 3f, Bounds.Width, 3f), Theme.SurfaceRaised);
            list.DrawText(Title, new UIPoint(Bounds.X + 10f, bar.Center.Y), Theme.Text, 14f, null, UITextFlags.Middle);
            if (ShowClose)
            {
                var close = new UIRect(Bounds.Right - TitleBarHeight, Bounds.Y, TitleBarHeight, TitleBarHeight);
                if (_state == UIState.Hover) list.FillRect(close.Deflate(new UIThickness(4f)), Theme.Error);
                list.DrawLine(new UIPoint(close.Center.X - 4f, close.Center.Y - 4f), new UIPoint(close.Center.X + 4f, close.Center.Y + 4f), Theme.TextMuted, 1f);
                list.DrawLine(new UIPoint(close.Center.X + 4f, close.Center.Y - 4f), new UIPoint(close.Center.X - 4f, close.Center.Y + 4f), Theme.TextMuted, 1f);
            }
        }
    }

    /// <summary>窗口专属布局：标题栏占顶部，内容面板占剩余区域。</summary>
    internal sealed class UIWindowLayout : UILayout
    {
        private readonly UIWindow _window;
        public UIWindowLayout(UIWindow w) { _window = w; }
        public override UISize Measure(UIElement owner, UISize available)
        {
            var inner = available.Deflate(_window.Padding.Horizontal, _window.Padding.Vertical);
            foreach (var c in Visible(owner))
                c.Measure(new UISize(inner.Width, Math.Max(0f, inner.Height - _window.TitleBarHeight)));
            return inner;
        }
        public override void Arrange(UIElement owner, UIRect final)
        {
            float top = final.Y + _window.TitleBarHeight;
            var area = new UIRect(final.X, top, final.Width, Math.Max(0f, final.Height - _window.TitleBarHeight));
            area = area.Deflate(_window.Padding);
            foreach (var c in Visible(owner)) c.Arrange(area);
        }
    }
}
