using YamaUI.Core;
using YamaUI.Rendering;
using YamaUI.Text;

namespace YamaUI.Controls
{
    public class UILabel : UIControl
    {
        public string Text { get; set; } = "";
        public float FontSize { get; set; } = 14f;
        public UITextAlignment Alignment { get; set; } = UITextAlignment.Left;
        public UITextWrapping Wrapping { get; set; } = UITextWrapping.NoWrap;
        public bool Bold { get; set; }
        public UIColor TextColor { get; set; } = UIColor.Transparent;
        private readonly UITextLayout _layout = new UITextLayout();

        public UILabel(string text = "") { Text = text ?? ""; Focusable = false; }

        public override void Measure(UISize available)
        {
            var inner = new UISize(available.Width, available.Height).Deflate(Margin.Horizontal + Padding.Horizontal, Margin.Vertical + Padding.Vertical);
            float w = _layout.MeasureWidth(Text, FontSize);
            if (Wrapping != UITextWrapping.NoWrap && !float.IsPositiveInfinity(inner.Width)) w = Math.Min(w, inner.Width);
            float h = FontSize * 1.4f;
            if (Wrapping != UITextWrapping.NoWrap && !float.IsPositiveInfinity(inner.Width) && w >= inner.Width)
                h = _layout.MeasureHeight(Text, inner.Width, FontSize, Wrapping);
            w = UIAlignment.Clamp(w + Padding.Horizontal + Margin.Horizontal, MinWidth, MaxWidth);
            h = UIAlignment.Clamp(h + Padding.Vertical + Margin.Vertical, MinHeight, MaxHeight);
            if (!float.IsPositiveInfinity(available.Width)) w = Math.Min(w, available.Width);
            if (!float.IsPositiveInfinity(available.Height)) h = Math.Min(h, available.Height);
            DesiredSize = new UISize(w, h);
        }

        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            if (string.IsNullOrEmpty(Text)) return;
            var c = TextColor.A == 0 ? CurrentForeground() : TextColor;
            var flags = UITextFlags.None;
            if (Bold) flags |= UITextFlags.Bold;
            if (Wrapping == UITextWrapping.NoWrap)
            {
                float x = Bounds.X + Padding.Left;
                if (Alignment == UITextAlignment.Center) { flags |= UITextFlags.Center; x = Bounds.Center.X; }
                else if (Alignment == UITextAlignment.Right) { flags |= UITextFlags.Right; x = Bounds.Right - Padding.Right; }
                flags |= UITextFlags.Middle;
                list.DrawText(Text, new UIPoint(x, Bounds.Center.Y), c, FontSize, null, flags);
            }
            else
            {
                var lines = _layout.Layout(Text, Bounds.Width - Padding.Horizontal, FontSize, Wrapping);
                int scale = Math.Max(1, (int)Math.Round(FontSize / UIBitmapFont.Instance.NominalSize));
                float lh = UIBitmapFont.GlyphHeight * scale;
                for (int i = 0; i < lines.Count; i++)
                {
                    float x = Bounds.X + Padding.Left;
                    var f = Bold ? UITextFlags.Bold : UITextFlags.None;
                    if (Alignment == UITextAlignment.Center) { f |= UITextFlags.Center; x = Bounds.Center.X; }
                    else if (Alignment == UITextAlignment.Right) { f |= UITextFlags.Right; x = Bounds.Right - Padding.Right; }
                    list.DrawText(lines[i], new UIPoint(x, Bounds.Y + Padding.Top + i * lh), c, FontSize, null, f);
                }
            }
        }
    }
}
