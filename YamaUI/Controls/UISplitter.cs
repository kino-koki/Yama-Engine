using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    /// <summary>分隔条：拖拽改变关联元素尺寸，支持水平/垂直与最小尺寸约束。</summary>
    public class UISplitter : UIControl
    {
        public UIOrientation Orientation { get; set; } = UIOrientation.Vertical;
        public float ThicknessValue { get; set; } = 5f;
        public float MinTarget { get; set; } = 40f;
        public UIElement Target { get; set; }

        public UISplitter(UIOrientation o = UIOrientation.Vertical)
        {
            Orientation = o;
            AddHandler("Drag", OnDrag);
        }
        private void OnDrag(UIElement s, UIEventArgs e)
        {
            var p = e as UIPointerEventArgs;
            if (p == null || Target == null) return;
            if (Orientation == UIOrientation.Vertical)
                Target.Width = Math.Max(MinTarget, Target.Bounds.Width + p.Delta.X);
            else
                Target.Height = Math.Max(MinTarget, Target.Bounds.Height + p.Delta.Y);
            Target.InvalidateMeasure();
            p.Handled = true;
        }
        protected override UIColor CurrentBackground() => _state == UIState.Hover ? Theme.Accent : Theme.Border;
        protected override void OnRender(UIRenderList list)
        {
            list.FillRect(Bounds, CurrentBackground());
            if (Orientation == UIOrientation.Vertical)
                list.DrawLine(new UIPoint(Bounds.Center.X, Bounds.Y + 6f), new UIPoint(Bounds.Center.X, Bounds.Bottom - 6f), Theme.TextMuted, 1f);
            else
                list.DrawLine(new UIPoint(Bounds.X + 6f, Bounds.Center.Y), new UIPoint(Bounds.Right - 6f, Bounds.Center.Y), Theme.TextMuted, 1f);
        }
    }
}
