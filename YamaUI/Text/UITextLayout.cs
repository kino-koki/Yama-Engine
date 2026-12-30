using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Text
{
    public enum UITextAlignment { Left, Center, Right }
    public enum UITextWrapping { NoWrap, Wrap, WrapWithOverflow }

    /// <summary>文本测量与断行：不依赖平台文本 API，按等宽字模算宽度，供控件与渲染共享。</summary>
    public sealed class UITextLayout
    {
        public float MeasureWidth(string text, float size = 7f)
        {
            if (string.IsNullOrEmpty(text)) return 0f;
            int scale = Math.Max(1, (int)Math.Round(size / UIBitmapFont.Instance.NominalSize));
            return UIBitmapFont.Instance.Measure(text, scale);
        }

        public float MeasureHeight(string text, float maxWidth, float size = 7f, UITextWrapping wrap = UITextWrapping.NoWrap)
        {
            var lines = Layout(text, maxWidth, size, wrap);
            int scale = Math.Max(1, (int)Math.Round(size / UIBitmapFont.Instance.NominalSize));
            return lines.Count * UIBitmapFont.GlyphHeight * scale;
        }

        public List<string> Layout(string text, float maxWidth, float size = 7f, UITextWrapping wrap = UITextWrapping.NoWrap)
        {
            var res = new List<string>();
            if (string.IsNullOrEmpty(text)) { res.Add(""); return res; }
            int scale = Math.Max(1, (int)Math.Round(size / UIBitmapFont.Instance.NominalSize));
            float advance = UIBitmapFont.Instance.Advance * scale;
            int maxChars = maxWidth <= 0f || float.IsPositiveInfinity(maxWidth) || wrap == UITextWrapping.NoWrap
                ? int.MaxValue : Math.Max(1, (int)(maxWidth / advance));
            foreach (var raw in text.Split(new char[] { '\n' }))
            {
                if (raw.Length <= maxChars) { res.Add(raw); continue; }
                int pos = 0;
                while (pos < raw.Length)
                {
                    int take = Math.Min(maxChars, raw.Length - pos);
                    int cut = take;
                    if (pos + take < raw.Length)
                    {
                        int space = raw.LastIndexOf(' ', pos + take - 1, Math.Min(take, 32));
                        if (space > pos) cut = space - pos;
                    }
                    if (cut <= 0) cut = take;
                    res.Add(raw.Substring(pos, cut));
                    pos += cut;
                    while (pos < raw.Length && raw[pos] == ' ') pos++;
                }
            }
            return res;
        }
    }
}
