using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    public class UISlider : UIControl
    {
        public float Minimum { get; set; } = 0f;
        public float Maximum { get; set; } = 100f;
        public float Step { get; set; } = 1f;
        public bool IsVertical { get; set; }
        public event Action<float> ValueChanged;
        private float _value;

        public float Value
        {
            get => _value;
            set
            {
                float v = UIAlignment.Clamp(value, Minimum, Maximum);
                if (Step > 0f) v = (float)Math.Round((v - Minimum) / Step) * Step + Minimum;
                if (Math.Abs(v - _value) < 0.0001f) return;
                _value = v; InvalidateRender();
                if (ValueChanged != null) ValueChanged(_value);
            }
        }

        public UISlider()
        {
            Focusable = true;
            Height = 24f;
            AddHandler("PointerDown", OnDown);
            AddHandler("Drag", OnDown);
            AddHandler("KeyDown", OnKey);
        }
        private void OnDown(UIElement s, UIEventArgs e)
        {
            var p = e as UIPointerEventArgs;
            if (p == null) return;
            float t = IsVertical
                ? (p.Position.Y - Bounds.Y - 8f) / Math.Max(1f, Bounds.Height - 16f)
                : (p.Position.X - Bounds.X - 8f) / Math.Max(1f, Bounds.Width - 16f);
            Value = Minimum + UIAlignment.Clamp(t, 0f, 1f) * (Maximum - Minimum);
            p.Handled = true;
        }
        private void OnKey(UIElement s, UIEventArgs e)
        {
            var k = e as UIKeyEventArgs;
            if (k == null) return;
            float d = Step > 0f ? Step : (Maximum - Minimum) / 20f;
            if (k.Key == UIKey.Left || k.Key == UIKey.Down) { Value -= d; k.Handled = true; }
            if (k.Key == UIKey.Right || k.Key == UIKey.Up) { Value += d; k.Handled = true; }
        }

        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            float t = Maximum > Minimum ? (_value - Minimum) / (Maximum - Minimum) : 0f;
            if (IsVertical)
            {
                var track = new UIRect(Bounds.Center.X - 2f, Bounds.Y + 8f, 4f, Bounds.Height - 16f);
                list.FillRoundedRect(track, Theme.SurfaceRaised, 2f);
                list.FillRoundedRect(new UIRect(track.X, track.Bottom - t * track.Height - 6f, 4f, 8f), Theme.Accent, 3f);
                list.FillRoundedRect(new UIRect(track.Center.X - 6f, track.Bottom - t * track.Height - 5f, 12f, 10f), Theme.AccentHover, 3f);
            }
            else
            {
                var track = new UIRect(Bounds.X + 8f, Bounds.Center.Y - 2f, Bounds.Width - 16f, 4f);
                list.FillRoundedRect(track, Theme.SurfaceRaised, 2f);
                list.FillRoundedRect(new UIRect(track.X, track.Y, t * track.Width, 4f), Theme.Accent, 2f);
                list.FillRoundedRect(new UIRect(track.X + t * track.Width - 5f, track.Center.Y - 6f, 10f, 12f), Theme.AccentHover, 3f);
            }
        }
    }
}
