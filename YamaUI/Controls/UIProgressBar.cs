using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    public class UIProgressBar : UIControl
    {
        public float Minimum { get; set; }
        public float Maximum { get; set; } = 100f;
        public bool IsIndeterminate { get; set; }
        public bool ShowText { get; set; }
        private float _value;
        private float _phase;
        public float Value { get => _value; set { _value = UIAlignment.Clamp(value, Minimum, Maximum); InvalidateRender(); } }
        public UIProgressBar() { Height = 18f; CornerRadius = 3f; }
        public void Tick(double dt) { if (IsIndeterminate) { _phase = (float)((_phase + dt * 0.4) % 1.0); InvalidateRender(); } }

        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            var r = Bounds.Deflate(new UIThickness(2f));
            list.FillRoundedRect(r, Theme.SurfaceRaised, 3f);
            float t = Maximum > Minimum ? (_value - Minimum) / (Maximum - Minimum) : 0f;
            if (IsIndeterminate)
            {
                float w = r.Width * 0.25f;
                float x = r.X + (r.Width - w) * _phase;
                list.FillRoundedRect(new UIRect(x, r.Y, w, r.Height), Theme.Accent, 3f);
            }
            else list.FillRoundedRect(new UIRect(r.X, r.Y, r.Width * t, r.Height), Theme.Accent, 3f);
            if (ShowText)
                list.DrawText(((int)(t * 100f)) + "%", Bounds.Center, Theme.Text, 12f, null, UITextFlags.Center | UITextFlags.Middle);
        }
    }
}
