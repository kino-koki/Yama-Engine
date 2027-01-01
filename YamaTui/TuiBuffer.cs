using System;
using System.Text;
using YamaUI.Core;

namespace YamaTui
{
    /// <summary>
    /// 与 TUAN Web Workbench 令牌同源的 TUI 调色板（truecolor SGR，零近似色板）。
    /// 每个索引直接取 WebDesignTokens 的 --ink / --muted / --olive / --send 等 hex，
    /// 由 UIColor 逐通道转成 38;2;R;G;B，不查 xterm 256 色近似表。
    /// </summary>
    public static class TuiPalette
    {
        // 必须是 byte 常量：条件表达式（如 ? Olive : Ink）也才能直接传给 cell 的 byte 参数
        public const byte Ink = 0, Muted = 1, Faint = 2, Olive = 3, Moss = 4,
                         Send = 5, Danger = 6, Warn = 7, Info = 8, Line2 = 9, Sunken = 10;
        public static readonly string[] TokenNames = {
            "--ink", "--muted", "--faint", "--olive", "--moss", "--send",
            "--danger", "--warn", "--info", "--line-2", "--sunken" };

        /// <summary>画布底色 SGR（--canvas），让 TUI 真正落在暖纸/深色底上。</summary>
        public static string BackgroundSgr(bool dark = false)
        {
            var c = WebDesignTokens.C(dark ? WebDesignTokens.Dark : WebDesignTokens.Light, "--canvas");
            return "\u001b[48;2;" + c.R + ";" + c.G + ";" + c.B + "m";
        }

        public static string[] Sgr(bool dark = false)
        {
            var layer = dark ? WebDesignTokens.Dark : WebDesignTokens.Light;
            var a = new string[TokenNames.Length];
            for (int i = 0; i < TokenNames.Length; i++)
            {
                var c = WebDesignTokens.C(layer, TokenNames[i]);
                a[i] = "\u001b[38;2;" + c.R + ";" + c.G + ";" + c.B + "m";
            }
            return a;
        }
    }

    /// <summary>
    /// 固定尺寸字符网格 + ANSI/VT 帧。整帧绝对定位重绘，无终端库、无平台 API、
    /// 无时间戳，保证同一状态序列在三平台产出逐字节相同的帧串（位级确定性）。
    /// 每个 cell 带一个调色板索引，Render 按连续同色段插入 SGR，不打断文本子串。
    /// </summary>
    public sealed class TuiBuffer
    {
        private readonly char[] _cells;
        private readonly byte[] _fg;
        private readonly string[] _sgr;
        private readonly bool _dark;
        public readonly int W, H;

        public TuiBuffer(int w, int h, bool dark = false)
        {
            _dark = dark;
            W = Math.Max(20, w); H = Math.Max(8, h);
            _cells = new char[W * H];
            _fg = new byte[W * H];
            _sgr = TuiPalette.Sgr(dark);
            Clear();
        }

        public void Clear(char fill = ' ', byte color = TuiPalette.Ink)
        {
            for (int i = 0; i < _cells.Length; i++) { _cells[i] = fill; _fg[i] = color; }
        }

        public void Put(int x, int y, char c, byte color = TuiPalette.Ink)
        {
            if (x < 0 || y < 0 || x >= W || y >= H) return;
            int i = y * W + x;
            _cells[i] = c == '\n' || c == '\r' || c == '\t' ? ' ' : c;
            _fg[i] = color;
        }

        public char At(int x, int y)
        {
            if (x < 0 || y < 0 || x >= W || y >= H) return ' ';
            return _cells[y * W + x];
        }

        public void Text(int x, int y, string s, byte color = TuiPalette.Ink)
        {
            if (string.IsNullOrEmpty(s)) return;
            for (int i = 0; i < s.Length; i++) Put(x + i, y, s[i], color);
        }

        /// <summary>单线框 + 标题（UE 编辑器面板的视觉惯例）。</summary>
        public void Box(int x, int y, int w, int h, string title, byte color = TuiPalette.Line2)
        {
            if (w < 2 || h < 2) return;
            for (int i = 1; i < w - 1; i++) { Put(x + i, y, '-', color); Put(x + i, y + h - 1, '-', color); }
            for (int j = 1; j < h - 1; j++) { Put(x, y + j, '|', color); Put(x + w - 1, y + j, '|', color); }
            Put(x, y, '+', color); Put(x + w - 1, y, '+', color);
            Put(x, y + h - 1, '+', color); Put(x + w - 1, y + h - 1, '+', color);
            if (!string.IsNullOrEmpty(title))
            {
                Put(x + 1, y, '[', TuiPalette.Olive);
                int n = Math.Min(title.Length, w - 4);
                for (int i = 0; i < n; i++) Put(x + 2 + i, y, title[i], TuiPalette.Olive);
                Put(x + 2 + n, y, ']', TuiPalette.Olive);
            }
        }

        /// <summary>Bresenham 直线：把 YM3DCamera 投影出的三角形边画成字符。</summary>
        public void Line(int x0, int y0, int x1, int y1, char c, byte color = TuiPalette.Olive)
        {
            int dx = Math.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
            int dy = -Math.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
            int err = dx + dy;
            for (int guard = 0; guard < 4096; guard++)
            {
                Put(x0, y0, c, color);
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 >= dy) { err += dy; x0 += sx; }
                if (e2 <= dx) { err += dx; y0 += sy; }
            }
        }

        /// <summary>把缓冲区编码成标准 VT 帧：清屏 + 逐行绝对定位 + 按色段 SGR + 复位属性。</summary>
        public string Render()
        {
            var sb = new StringBuilder();
            sb.Append("\u001b[H\u001b[2J\u001b[?25l");
            sb.Append(TuiPalette.BackgroundSgr(_dark));
            var row = new char[W];
            for (int y = 0; y < H; y++)
            {
                sb.Append("\u001b["); sb.Append(y + 1); sb.Append(";1H");
                int start = y * W;
                int x = 0;
                while (x < W)
                {
                    byte c = _fg[start + x];
                    int j = x + 1;
                    while (j < W && _fg[start + j] == c) j++;
                    sb.Append(_sgr[c]);
                    Array.Copy(_cells, start + x, row, 0, j - x);
                    sb.Append(row, 0, j - x);
                    x = j;
                }
            }
            sb.Append("\u001b[0m");
            return sb.ToString();
        }

        /// <summary>FNV-1a 帧哈希：与 YamaUI 的像素哈希同口径，用于录像双跑比对。</summary>
        public static uint Hash(string frame)
        {
            uint h = 2166136261;
            if (frame == null) return h;
            foreach (char ch in frame)
            {
                h = (h ^ (byte)(ch & 0xFF)) * 16777619;
                h = (h ^ (byte)(ch >> 8)) * 16777619;
            }
            return h;
        }

        public static string Hex(uint h) => "0x" + h.ToString("X8");
    }
}
