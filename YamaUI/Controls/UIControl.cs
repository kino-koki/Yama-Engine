using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    /// <summary>
    /// 控件基类：主题色、边框/圆角、五态机、命令与事件。
    /// 没有模板、没有 ContentPresenter、没有 VisualStateManager，状态变化只置脏标。
    /// </summary>
    public class UIControl : UIElement
    {
        protected UIState _state = UIState.Normal;
        public UITheme Theme { get; set; } = UITheme.Dark();
        public UIColor Background { get; set; } = UIColor.Transparent;
        public UIColor Foreground { get; set; } = UIColor.Transparent;
        public UIColor BorderBrush { get; set; } = UIColor.Transparent;
        public float BorderThickness { get; set; } = 0f;
        public float CornerRadius { get; set; } = 0f;
        public Action Command { get; set; }
        public bool AutoState { get; set; } = true;
        public UIState State => _state;

        public UIControl()
        {
            AddHandler("PointerEnter", OnPointerEnter);
            AddHandler("PointerLeave", OnPointerLeave);
            AddHandler("PreviewPointerDown", OnPreviewDown);
            AddHandler("PointerDown", OnStateDown);
            AddHandler("PointerUp", OnStateUp);
            AddHandler("Click", OnClick);
            AddHandler("GotFocus", OnGotFocus);
            AddHandler("LostFocus", OnLostFocus);
        }

        protected virtual void OnPointerEnter(UIElement s, UIEventArgs e) { if (AutoState) SetState(UIState.Hover); }
        protected virtual void OnPointerLeave(UIElement s, UIEventArgs e) { if (AutoState) SetState(UIState.Normal); }
        protected virtual void OnStateDown(UIElement s, UIEventArgs e) { if (AutoState) SetState(UIState.Pressed); }
        protected virtual void OnStateUp(UIElement s, UIEventArgs e) { if (AutoState) SetState(UIState.Hover); }
        protected virtual void OnPreviewDown(UIElement s, UIEventArgs e) { }
        protected virtual void OnGotFocus(UIElement s, UIEventArgs e) { if (AutoState) SetState(UIState.Focused); }
        protected virtual void OnLostFocus(UIElement s, UIEventArgs e) { if (AutoState) SetState(UIState.Normal); }
        protected virtual void OnClick(UIElement s, UIEventArgs e)
        {
            if (Command != null) { Command(); e.Handled = true; }
        }

        public void SetState(UIState s)
        {
            if (_state == s) return;
            _state = s;
            InvalidateRender();
        }

        protected virtual UIColor CurrentBackground() => UIColor.Transparent;
        protected virtual UIColor CurrentForeground()
        {
            return IsEnabled ? Theme.Text : Theme.TextMuted;
        }
        protected virtual UIColor CurrentBorder()
        {
            return _state == UIState.Focused ? Theme.Accent : Theme.Border;
        }

        protected override void OnRender(UIRenderList list)
        {
            var bg = Background.A > 0 ? Background : CurrentBackground();
            if (bg.A > 0)
            {
                if (CornerRadius > 0f) list.FillRoundedRect(Bounds, bg, CornerRadius);
                else list.FillRect(Bounds, bg);
            }
            float bt = BorderThickness > 0f ? BorderThickness : 0f;
            if (bt > 0f)
            {
                var bc = BorderBrush.A == 0 ? CurrentBorder() : BorderBrush;
                if (CornerRadius > 0f) list.DrawRoundedRect(Bounds, bc, CornerRadius, bt);
                else list.DrawRect(Bounds, bc, bt);
            }
        }
    }
}
