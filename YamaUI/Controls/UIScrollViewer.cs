using YamaUI.Core;
using YamaUI.Layout;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    internal sealed class UIScrollLayout : UILayout
    {
        public float HOffset;
        public float VOffset;
        public bool AllowHorizontal;
        public override UISize Measure(UIElement owner, UISize available)
        {
            UISize content = UISize.Zero;
            foreach (var c in Visible(owner))
            {
                c.Measure(new UISize(AllowHorizontal ? float.PositiveInfinity : available.Width, float.PositiveInfinity));
                content = c.DesiredSize;
            }
            return new UISize(Math.Min(available.Width, content.Width), Math.Min(available.Height, content.Height));
        }
        public override void Arrange(UIElement owner, UIRect final)
        {
            foreach (var c in Visible(owner))
                c.Arrange(new UIRect(final.X - HOffset, final.Y - VOffset,
                    Math.Max(c.DesiredSize.Width, final.Width), c.DesiredSize.Height));
        }
    }

    /// <summary>滚动容器：裁剪 + 偏移布局 + 自绘滚动条 + 滚轮/拖拽。</summary>
    public class UIScrollViewer : UIControl
    {
        private readonly UIScrollLayout _scroll = new UIScrollLayout();
        public UIElement Content { get; private set; }
        public float ScrollBarThickness { get; set; } = 8f;
        public bool AllowHorizontalScroll { get => _scroll.AllowHorizontal; set => _scroll.AllowHorizontal = value; }

        public float HorizontalOffset { get => _scroll.HOffset; set { _scroll.HOffset = Math.Max(0f, value); InvalidateArrange(); } }
        public float VerticalOffset { get => _scroll.VOffset; set { _scroll.VOffset = Math.Max(0f, value); InvalidateArrange(); } }

        public UIScrollViewer(UIElement content = null)
        {
            ClipToBounds = true;
            CornerRadius = 3f;
            BorderThickness = 1f;
            Layout = _scroll;
            if (content != null) SetContent(content);
            AddHandler("Wheel", OnWheel);
            AddHandler("Drag", OnDrag);
        }

        public void SetContent(UIElement e)
        {
            ClearChildren();
            Content = e;
            if (e != null) Add(e);
            InvalidateMeasure();
        }

        private void OnWheel(UIElement s, UIEventArgs e)
        {
            var w = e as UIWheelEventArgs;
            if (w == null) return;
            VerticalOffset -= w.DeltaY * 40f;
            HorizontalOffset -= w.DeltaX * 40f;
            w.Handled = true;
        }
        private void OnDrag(UIElement s, UIEventArgs e)
        {
            var p = e as UIPointerEventArgs;
            if (p == null) return;
            VerticalOffset -= p.Delta.Y;
            HorizontalOffset -= p.Delta.X;
        }

        protected override UIColor CurrentBackground() => Theme.Surface;
        protected override UIColor CurrentBorder() => Theme.Border;

        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            if (Content == null || Bounds.Height <= 0f) return;
            float total = Math.Max(Content.DesiredSize.Height, Bounds.Height);
            if (total > Bounds.Height)
            {
                float ratio = Bounds.Height / total;
                float thumb = Math.Max(20f, Bounds.Height * ratio);
                float maxOff = Math.Max(1f, total - Bounds.Height);
                float y = Bounds.Y + (VerticalOffset / maxOff) * (Bounds.Height - thumb);
                var track = new UIRect(Bounds.Right - ScrollBarThickness - 1f, Bounds.Y, ScrollBarThickness, Bounds.Height);
                list.FillRect(track, Theme.SurfaceRaised);
                list.FillRoundedRect(new UIRect(track.X + 1f, y, track.Width - 2f, thumb), Theme.BorderStrong, 3f);
            }
        }
    }
}
