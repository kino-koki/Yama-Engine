using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    public class UIButton : UIControl
    {
        public string Text { get; set; } = "";
        public float FontSize { get; set; } = 14f;
        public bool IsDefault { get; set; }
        public event Action Clicked;

        public UIButton(string text = "")
        {
            Text = text ?? "";
            Focusable = true;
            CornerRadius = 4f;
            BorderThickness = 1f;
            Height = 28f;
            HorizontalAlignment = UIHorizontalAlignment.Left;
        }

        protected override void OnClick(UIElement s, UIEventArgs e)
        {
            if (Clicked != null) Clicked();
            base.OnClick(s, e);
        }

        protected override UIColor CurrentBackground()
        {
            if (!IsEnabled) return Theme.SurfaceRaised;
            switch (_state)
            {
                case UIState.Hover: return Theme.AccentHover;
                case UIState.Pressed: return Theme.AccentPressed;
                case UIState.Focused: return Theme.Accent;
                // 主 CTA 走 Web 工作台的 --send（柠檬绿），不是 --accent（橄榄）
                default: return IsDefault ? (Theme.Send.A == 0 ? Theme.Accent : Theme.Send)
                                          : Theme.SurfaceRaised;
            }
        }
        protected override UIColor CurrentForeground() =>
            !IsEnabled ? Theme.TextMuted :
            (IsDefault && Theme.SendInk.A != 0 ? Theme.SendInk : Theme.Text);

        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            if (string.IsNullOrEmpty(Text)) return;
            list.DrawText(Text, Bounds.Center, CurrentForeground(), FontSize, null,
                UITextFlags.Center | UITextFlags.Middle);
        }
    }
}
