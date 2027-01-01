using System;
using System.Text;

namespace YamaTui
{
    /// <summary>
    /// 固定尺寸字符网格 + ANSI/VT 帧。整帧绝对定位重绘，无终端库、无平台 API、
    /// 无时间戳，保证同一状态序列在三平台产出逐字节相同的帧串（位级确定性）。
    /// </summary>
    public sealed class TuiBuffer
    {
        private readonly char[] _cells;
        public readonly int W, H;

        public TuiBuffer(int w, int h)
        {
            W = Math.Max(20, w); H = Math.Max(8, h);
            _cells = new char[W * H];
            Clear();
        }

        public void Clear(char fill = ' ')
        {
            for (int i = 0; i < _cells.Length; i++) _cells[i] = fill;
        }

        public void Put(int x, int y, char c)
        {
            if (x < 0 || y < 0 || x >= W || y >= H) return;
            _cells[y * W + x] = c;
        }

        public char At(int x, int y)
        {
            if (x < 0 || y < 0 || x >= W || y >= H) return ' ';
            return _cells[y * W + x];
        }

        public void Text(int x, int y, string s)
        {
            if (string.IsNullOrEmpty(s)) return;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                Put(x + i, y, c == '\n' || c == '\r' || c == '\t' ? ' ' : c);
            }
        }

        /// <summary>单线框 + 标题（UE 编辑器面板的视觉惯例）。</summary>
        public void Box(int x, int y, int w, int h, string title)
        {
            if (w < 2 || h < 2) return;
            for (int i = 1; i < w - 1; i++) { Put(x + i, y, '-'); Put(x + i, y + h - 1, '-'); }
            for (int j = 1; j < h - 1; j++) { Put(x, y + j, '|'); Put(x + w - 1, y + j, '|'); }
            Put(x, y, '+'); Put(x + w - 1, y, '+');
            Put(x, y + h - 1, '+'); Put(x + w - 1, y + h - 1, '+');
            if (!string.IsNullOrEmpty(title))
            {
                Put(x + 1, y, '[');
                int n = Math.Min(title.Length, w - 4);
                for (int i = 0; i < n; i++) Put(x + 2 + i, y, title[i]);
                Put(x + 2 + n, y, ']');
            }
        }

        /// <summary>Bresenham 直线：把 YM3DCamera 投影出的三角形边画成字符。</summary>
        public void Line(int x0, int y0, int x1, int y1, char c)
        {
            int dx = Math.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
            int dy = -Math.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
            int err = dx + dy;
            for (int guard = 0; guard < 4096; guard++)
            {
                Put(x0, y0, c);
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 >= dy) { err += dy; x0 += sx; }
                if (e2 <= dx) { err += dx; y0 += sy; }
            }
        }

        /// <summary>把缓冲区编码成标准 VT 帧：清屏 + 逐行绝对定位 + 复位属性 + 隐藏光标。</summary>
        public string Render()
        {
            var sb = new StringBuilder();
            sb.Append("\u001b[H\u001b[2J\u001b[?25l");
            var row = new char[W];
            for (int y = 0; y < H; y++)
            {
                sb.Append("\u001b["); sb.Append(y + 1); sb.Append(";1H");
                Array.Copy(_cells, y * W, row, 0, W);
                sb.Append(row, 0, W);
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
