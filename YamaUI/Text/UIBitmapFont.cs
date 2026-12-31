using YamaUI.Core;

namespace YamaUI.Rendering
{
    /// <summary>
    /// 内置 5x7 位图字体（ASCII 32..126 全覆盖），字模以每字符 7 字节的位掩码内嵌。
    /// 零字体文件、零 native 文本 API、零平台差异；上层可替换为任意 IUIFont 实现。
    /// </summary>
    public sealed class UIBitmapFont
    {
        public static readonly UIBitmapFont Instance = new UIBitmapFont();
        public const int GlyphWidth = 5;
        public const int GlyphHeight = 7;
        public float NominalSize => 7f;
        public float Advance => 6f;

        private readonly byte[][] _glyphs = new byte[128][];
        public UIBitmapFont()
        {
            _glyphs[32] = new byte[] { 0, 0, 0, 0, 0, 0, 0 }; // ' '
            _glyphs[33] = new byte[] { 4, 4, 4, 4, 4, 0, 4 }; // '!'
            _glyphs[34] = new byte[] { 10, 10, 0, 0, 0, 0, 0 }; // '"'
            _glyphs[35] = new byte[] { 10, 10, 31, 10, 31, 10, 10 }; // '#'
            _glyphs[36] = new byte[] { 4, 15, 20, 14, 5, 30, 4 }; // '$'
            _glyphs[37] = new byte[] { 25, 25, 2, 4, 8, 19, 19 }; // '%'
            _glyphs[38] = new byte[] { 12, 18, 20, 8, 21, 18, 13 }; // '&'
            _glyphs[39] = new byte[] { 4, 4, 0, 0, 0, 0, 0 }; // "'"
            _glyphs[40] = new byte[] { 2, 4, 8, 8, 8, 4, 2 }; // '('
            _glyphs[41] = new byte[] { 8, 4, 2, 2, 2, 4, 8 }; // ')'
            _glyphs[42] = new byte[] { 0, 21, 14, 31, 14, 21, 0 }; // '*'
            _glyphs[43] = new byte[] { 0, 4, 4, 31, 4, 4, 0 }; // '+'
            _glyphs[44] = new byte[] { 0, 0, 0, 0, 4, 4, 8 }; // ','
            _glyphs[45] = new byte[] { 0, 0, 0, 31, 0, 0, 0 }; // '-'
            _glyphs[46] = new byte[] { 0, 0, 0, 0, 0, 4, 4 }; // '.'
            _glyphs[47] = new byte[] { 1, 1, 2, 4, 8, 16, 16 }; // '/'
            _glyphs[48] = new byte[] { 14, 17, 19, 21, 25, 17, 14 }; // '0'
            _glyphs[49] = new byte[] { 4, 12, 4, 4, 4, 4, 14 }; // '1'
            _glyphs[50] = new byte[] { 14, 17, 1, 2, 4, 8, 31 }; // '2'
            _glyphs[51] = new byte[] { 30, 1, 1, 14, 1, 1, 30 }; // '3'
            _glyphs[52] = new byte[] { 2, 6, 10, 18, 31, 2, 2 }; // '4'
            _glyphs[53] = new byte[] { 31, 16, 30, 1, 1, 17, 14 }; // '5'
            _glyphs[54] = new byte[] { 14, 17, 16, 30, 17, 17, 14 }; // '6'
            _glyphs[55] = new byte[] { 31, 1, 2, 4, 8, 8, 8 }; // '7'
            _glyphs[56] = new byte[] { 14, 17, 17, 14, 17, 17, 14 }; // '8'
            _glyphs[57] = new byte[] { 14, 17, 17, 15, 1, 2, 12 }; // '9'
            _glyphs[58] = new byte[] { 0, 4, 4, 0, 4, 4, 0 }; // ':'
            _glyphs[59] = new byte[] { 0, 4, 4, 0, 4, 4, 8 }; // ';'
            _glyphs[60] = new byte[] { 1, 2, 4, 8, 4, 2, 1 }; // '<'
            _glyphs[61] = new byte[] { 0, 0, 31, 0, 31, 0, 0 }; // '='
            _glyphs[62] = new byte[] { 8, 4, 2, 1, 2, 4, 8 }; // '>'
            _glyphs[63] = new byte[] { 14, 17, 1, 2, 4, 0, 4 }; // '?'
            _glyphs[64] = new byte[] { 14, 17, 23, 21, 23, 16, 14 }; // '@'
            _glyphs[65] = new byte[] { 14, 17, 17, 31, 17, 17, 17 }; // 'A'
            _glyphs[66] = new byte[] { 30, 17, 17, 30, 17, 17, 30 }; // 'B'
            _glyphs[67] = new byte[] { 14, 17, 16, 16, 16, 17, 14 }; // 'C'
            _glyphs[68] = new byte[] { 30, 17, 17, 17, 17, 17, 30 }; // 'D'
            _glyphs[69] = new byte[] { 31, 16, 16, 30, 16, 16, 31 }; // 'E'
            _glyphs[70] = new byte[] { 31, 16, 16, 30, 16, 16, 16 }; // 'F'
            _glyphs[71] = new byte[] { 14, 17, 16, 23, 17, 17, 14 }; // 'G'
            _glyphs[72] = new byte[] { 17, 17, 17, 31, 17, 17, 17 }; // 'H'
            _glyphs[73] = new byte[] { 14, 4, 4, 4, 4, 4, 14 }; // 'I'
            _glyphs[74] = new byte[] { 7, 2, 2, 2, 2, 18, 12 }; // 'J'
            _glyphs[75] = new byte[] { 17, 18, 20, 24, 20, 18, 17 }; // 'K'
            _glyphs[76] = new byte[] { 16, 16, 16, 16, 16, 16, 31 }; // 'L'
            _glyphs[77] = new byte[] { 17, 27, 21, 21, 17, 17, 17 }; // 'M'
            _glyphs[78] = new byte[] { 17, 25, 21, 19, 17, 17, 17 }; // 'N'
            _glyphs[79] = new byte[] { 14, 17, 17, 17, 17, 17, 14 }; // 'O'
            _glyphs[80] = new byte[] { 30, 17, 17, 30, 16, 16, 16 }; // 'P'
            _glyphs[81] = new byte[] { 14, 17, 17, 17, 21, 18, 13 }; // 'Q'
            _glyphs[82] = new byte[] { 30, 17, 17, 30, 20, 18, 17 }; // 'R'
            _glyphs[83] = new byte[] { 15, 16, 16, 14, 1, 1, 30 }; // 'S'
            _glyphs[84] = new byte[] { 31, 4, 4, 4, 4, 4, 4 }; // 'T'
            _glyphs[85] = new byte[] { 17, 17, 17, 17, 17, 17, 14 }; // 'U'
            _glyphs[86] = new byte[] { 17, 17, 17, 17, 17, 10, 4 }; // 'V'
            _glyphs[87] = new byte[] { 17, 17, 17, 21, 21, 27, 17 }; // 'W'
            _glyphs[88] = new byte[] { 17, 17, 10, 4, 10, 17, 17 }; // 'X'
            _glyphs[89] = new byte[] { 17, 17, 10, 4, 4, 4, 4 }; // 'Y'
            _glyphs[90] = new byte[] { 31, 1, 2, 4, 8, 16, 31 }; // 'Z'
            _glyphs[91] = new byte[] { 7, 4, 4, 4, 4, 4, 7 }; // '['
            _glyphs[92] = new byte[] { 14, 17, 1, 2, 4, 0, 4 }; // '\\'
            _glyphs[93] = new byte[] { 28, 4, 4, 4, 4, 4, 28 }; // ']'
            _glyphs[94] = new byte[] { 4, 10, 17, 0, 0, 0, 0 }; // '^'
            _glyphs[95] = new byte[] { 0, 0, 0, 0, 0, 0, 31 }; // '_'
            _glyphs[96] = new byte[] { 8, 4, 0, 0, 0, 0, 0 }; // '`'
            _glyphs[97] = new byte[] { 0, 14, 17, 15, 17, 17, 15 }; // 'a'
            _glyphs[98] = new byte[] { 16, 16, 30, 17, 17, 17, 30 }; // 'b'
            _glyphs[99] = new byte[] { 0, 15, 16, 16, 16, 16, 15 }; // 'c'
            _glyphs[100] = new byte[] { 1, 1, 15, 17, 17, 17, 15 }; // 'd'
            _glyphs[101] = new byte[] { 0, 14, 17, 31, 16, 17, 14 }; // 'e'
            _glyphs[102] = new byte[] { 6, 9, 8, 30, 8, 8, 8 }; // 'f'
            _glyphs[103] = new byte[] { 0, 15, 17, 17, 15, 1, 14 }; // 'g'
            _glyphs[104] = new byte[] { 16, 16, 30, 17, 17, 17, 17 }; // 'h'
            _glyphs[105] = new byte[] { 4, 0, 12, 4, 4, 4, 14 }; // 'i'
            _glyphs[106] = new byte[] { 2, 0, 6, 2, 2, 18, 12 }; // 'j'
            _glyphs[107] = new byte[] { 16, 16, 18, 20, 24, 20, 18 }; // 'k'
            _glyphs[108] = new byte[] { 12, 4, 4, 4, 4, 4, 14 }; // 'l'
            _glyphs[109] = new byte[] { 0, 26, 21, 21, 17, 17, 17 }; // 'm'
            _glyphs[110] = new byte[] { 0, 30, 17, 17, 17, 17, 17 }; // 'n'
            _glyphs[111] = new byte[] { 0, 14, 17, 17, 17, 17, 14 }; // 'o'
            _glyphs[112] = new byte[] { 0, 30, 17, 17, 30, 16, 16 }; // 'p'
            _glyphs[113] = new byte[] { 0, 15, 17, 17, 15, 1, 1 }; // 'q'
            _glyphs[114] = new byte[] { 0, 15, 17, 16, 16, 16, 16 }; // 'r'
            _glyphs[115] = new byte[] { 0, 15, 16, 14, 1, 1, 30 }; // 's'
            _glyphs[116] = new byte[] { 8, 8, 30, 8, 8, 9, 6 }; // 't'
            _glyphs[117] = new byte[] { 0, 17, 17, 17, 17, 17, 15 }; // 'u'
            _glyphs[118] = new byte[] { 0, 17, 17, 17, 17, 10, 4 }; // 'v'
            _glyphs[119] = new byte[] { 0, 17, 17, 21, 21, 27, 17 }; // 'w'
            _glyphs[120] = new byte[] { 0, 17, 10, 4, 10, 17, 17 }; // 'x'
            _glyphs[121] = new byte[] { 0, 17, 17, 15, 1, 2, 12 }; // 'y'
            _glyphs[122] = new byte[] { 0, 31, 2, 4, 8, 16, 31 }; // 'z'
            _glyphs[123] = new byte[] { 3, 4, 4, 8, 4, 4, 3 }; // '{'
            _glyphs[124] = new byte[] { 4, 4, 4, 4, 4, 4, 4 }; // '|'
            _glyphs[125] = new byte[] { 24, 4, 4, 2, 4, 4, 24 }; // '}'
            _glyphs[126] = new byte[] { 0, 0, 9, 21, 18, 0, 0 }; // '~'
        }

        public byte[] Glyph(char c)
        {
            int i = (int)c;
            if (i < 0 || i >= _glyphs.Length || _glyphs[i] == null) i = (int)'?';
            return _glyphs[i];
        }

        public float Measure(string text, int scale = 1)
        {
            if (string.IsNullOrEmpty(text)) return 0f;
            return text.Length * Advance * scale;
        }

        public void Draw(UISoftwareBackend backend, string text, UIPoint at, UIColor c, int scale, UITextFlags flags)
        {
            if (backend == null || string.IsNullOrEmpty(text)) return;
            if (scale < 1) scale = 1;
            float advance = Advance * scale;
            float startX = at.X;
            if ((flags & UITextFlags.Center) != 0) startX -= Measure(text, scale) * 0.5f;
            else if ((flags & UITextFlags.Right) != 0) startX -= Measure(text, scale);
            float startY = at.Y;
            if ((flags & UITextFlags.Middle) != 0) startY -= GlyphHeight * scale * 0.5f;
            for (int i = 0; i < text.Length; i++)
            {
                var g = Glyph(text[i]);
                float gx = startX + i * advance;
                for (int row = 0; row < GlyphHeight; row++)
                {
                    byte bits = g[row];
                    for (int col = 0; col < GlyphWidth; col++)
                    {
                        if ((bits & (1 << (4 - col))) == 0) continue;
                        int px = (int)(gx + col * scale);
                        int py = (int)(startY + row * scale);
                        for (int oy = 0; oy < scale; oy++)
                            for (int ox = 0; ox < scale; ox++) backend.Plot(px + ox, py + oy, c);
                        if ((flags & UITextFlags.Bold) != 0) backend.Plot(px + scale, py, c);
                    }
                }
            }
        }
    }
}
