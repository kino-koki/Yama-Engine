using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Text
{
    /// <summary>字形在图集中的 UV 矩形与度量。</summary>
    public struct UIGlyphMetrics
    {
        public UIRect UV;
        public float Width;
        public float Height;
        public float Advance;
        public float BearingX;
        public float BearingY;
    }

    /// <summary>字体提供者契约：位图字体可作为默认实现，TTF 图集可无缝替换。</summary>
    public interface IUIFontProvider
    {
        string Name { get; }
        float NominalSize { get; }
        float GlyphHeight { get; }
        float Advance { get; }
        int TextureId { get; }
        UIGlyphMetrics GetGlyph(char c);
        float Measure(string text);
    }

    /// <summary>把内置 5x7 位图字体包装成图集：每字形一格（6x8 像素），128 格横排。</summary>
    public sealed class UIBitmapFontProvider : IUIFontProvider
    {
        public static readonly UIBitmapFontProvider Instance = new UIBitmapFontProvider();
        private readonly UIBitmapFont _font;
        public UIBitmapFont Font => _font;
        public UIBitmapFontProvider() : this(UIBitmapFont.Instance) { }
        public UIBitmapFontProvider(UIBitmapFont font) { _font = font ?? UIBitmapFont.Instance; }
        public string Name => "YamaBitmap5x7";
        public float NominalSize => _font.NominalSize;
        public float GlyphHeight => UIBitmapFont.GlyphHeight;
        public float Advance => _font.Advance;
        public int TextureId { get; set; } = 1;
        public int AtlasWidth => 128 * 6;
        public int AtlasHeight => 8;

        public UIGlyphMetrics GetGlyph(char c)
        {
            int idx = (int)c;
            if (idx < 0 || idx > 127) idx = (int)'?';
            float u0 = idx * 6f / AtlasWidth;
            return new UIGlyphMetrics
            {
                UV = new UIRect(u0, 0f, 5f / AtlasWidth, 7f / AtlasHeight),
                Width = UIBitmapFont.GlyphWidth,
                Height = UIBitmapFont.GlyphHeight,
                Advance = _font.Advance,
                BearingX = 0f, BearingY = 0f
            };
        }
        public float Measure(string text) => _font.Measure(text ?? "", 1);
    }

    /// <summary>图集注册表：后端按 TextureId 取字形数据，与控件层完全解耦。</summary>
    public sealed class UIFontAtlas
    {
        private readonly Dictionary<int, IUIFontProvider> _byTexture = new Dictionary<int, IUIFontProvider>();
        private readonly Dictionary<string, IUIFontProvider> _byName = new Dictionary<string, IUIFontProvider>();
        public IUIFontProvider Default { get; private set; }

        public UIFontAtlas() { Register(UIBitmapFontProvider.Instance); Default = UIBitmapFontProvider.Instance; }
        public void Register(IUIFontProvider p, bool makeDefault = false)
        {
            if (p == null) return;
            _byTexture[p.TextureId] = p; _byName[p.Name] = p;
            if (makeDefault) Default = p;
        }
        public IUIFontProvider ByTexture(int id) { IUIFontProvider p; return _byTexture.TryGetValue(id, out p) ? p : Default; }
        public IUIFontProvider ByName(string n) { IUIFontProvider p; return _byName.TryGetValue(n, out p) ? p : Default; }
        public int Count => _byName.Count;
    }
}
