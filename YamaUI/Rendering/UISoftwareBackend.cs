using YamaUI.Core;

namespace YamaUI.Rendering
{
    /// <summary>
    /// 纯 C# 软件光栅后端：零 GPU、零 native 依赖、零 NuGet 包，任何有 .NET 的平台都能出像素。
    /// 支持裁剪栈、ARGB 混合、圆角、描边、直线、位图字体文本。
    /// 这是框架「极轻」的兜底后端；Vulkan 后端只需实现同一个 IUIRenderBackend 接口。
    /// </summary>
    public sealed class UISoftwareBackend : IUIRenderBackend
    {
        private byte[] _pixels;
        private int _w, _h;
        private readonly List<UIRect> _clips = new List<UIRect>();
        private UIRect _clip = new UIRect(0, 0, 0, 0);
        private bool _hasClip;

        public int Width => _w;
        public int Height => _h;
        public byte[] Pixels => _pixels; // RGBA8，行主序
        public UIColor ClearColor { get; set; } = UIColor.FromRgb(24, 26, 31);
        public long PixelsWritten { get; private set; }

        public void Begin(UISize viewport)
        {
            _w = Math.Max(1, (int)viewport.Width);
            _h = Math.Max(1, (int)viewport.Height);
            int len = _w * _h * 4;
            if (_pixels == null || _pixels.Length != len) _pixels = new byte[len];
            var bg = ClearColor;
            for (int i = 0; i < len; i += 4)
            { _pixels[i] = bg.R; _pixels[i + 1] = bg.G; _pixels[i + 2] = bg.B; _pixels[i + 3] = bg.A; }
            _clips.Clear(); _hasClip = false; PixelsWritten = 0;
        }

        public void End() { }

        public void Execute(UIRenderList list)
        {
            if (list == null || _pixels == null) return;
            foreach (var c in list.Commands)
            {
                switch (c.Op)
                {
                    case UIRenderOp.PushClip: PushClip(c.Rect); break;
                    case UIRenderOp.PopClip: PopClip(); break;
                    case UIRenderOp.FillRect: FillRect(c.Rect, c.Color); break;
                    case UIRenderOp.FillRoundedRect: FillRounded(c.Rect, c.Color, c.Radius); break;
                    case UIRenderOp.DrawRect: DrawRect(c.Rect, c.Color, c.Thickness); break;
                    case UIRenderOp.DrawRoundedRect: DrawRounded(c.Rect, c.Color, c.Radius, c.Thickness); break;
                    case UIRenderOp.DrawLine: DrawLine(c.A, c.B, c.Color, c.Thickness); break;
                    case UIRenderOp.DrawText: DrawText(c.Text, c.A, c.Color, c.FontSize, c.Font, c.Flags); break;
                    case UIRenderOp.DrawImage: FillRect(c.Rect, c.Color); break; // 无贴图缓存时退化为色块
                    case UIRenderOp.FillTriangle: FillTriangle(c.A, c.B, c.C, c.Color); break;
                }
            }
        }

        private void PushClip(UIRect r)
        {
            var next = _hasClip ? _clip.Intersect(r) : r;
            _clips.Add(_clip);
            _clip = next; _hasClip = true;
        }
        private void PopClip()
        {
            if (_clips.Count == 0) return;
            _clip = _clips[_clips.Count - 1]; _clips.RemoveAt(_clips.Count - 1);
            _hasClip = _clips.Count > 0 || _clip.Width > 0f;
        }

        private void Blend(int x, int y, UIColor c)
        {
            if (x < 0 || y < 0 || x >= _w || y >= _h) return;
            if (_hasClip && (x < _clip.Left || y < _clip.Top || x >= _clip.Right || y >= _clip.Bottom)) return;
            int i = (y * _w + x) * 4;
            float a = c.A / 255f;
            if (a <= 0f) return;
            float inv = 1f - a;
            byte r = (byte)(c.R * a + _pixels[i] * inv);
            byte g = (byte)(c.G * a + _pixels[i + 1] * inv);
            byte b = (byte)(c.B * a + _pixels[i + 2] * inv);
            byte al = (byte)(c.A + _pixels[i + 3] * inv);
            _pixels[i] = r; _pixels[i + 1] = g; _pixels[i + 2] = b; _pixels[i + 3] = al;
            PixelsWritten++;
        }

        private void FillRect(UIRect r, UIColor c)
        {
            int x0 = Math.Max(0, (int)Math.Floor(r.Left));
            int y0 = Math.Max(0, (int)Math.Floor(r.Top));
            int x1 = Math.Min(_w, (int)Math.Ceiling(r.Right));
            int y1 = Math.Min(_h, (int)Math.Ceiling(r.Bottom));
            for (int y = y0; y < y1; y++)
                for (int x = x0; x < x1; x++) Blend(x, y, c);
        }

        private void FillRounded(UIRect r, UIColor c, float radius)
        {
            if (radius <= 0.5f) { FillRect(r, c); return; }
            float rad = Math.Min(radius, Math.Min(r.Width, r.Height) * 0.5f);
            int x0 = Math.Max(0, (int)Math.Floor(r.Left));
            int y0 = Math.Max(0, (int)Math.Floor(r.Top));
            int x1 = Math.Min(_w, (int)Math.Ceiling(r.Right));
            int y1 = Math.Min(_h, (int)Math.Ceiling(r.Bottom));
            for (int y = y0; y < y1; y++)
            {
                float py = y + 0.5f;
                float dy = py < r.Top + rad ? r.Top + rad - py : (py > r.Bottom - rad ? py - (r.Bottom - rad) : 0f);
                for (int x = x0; x < x1; x++)
                {
                    float px = x + 0.5f;
                    float dx = px < r.Left + rad ? r.Left + rad - px : (px > r.Right - rad ? px - (r.Right - rad) : 0f);
                    if (dx <= 0f || dy <= 0f || dx * dx + dy * dy <= rad * rad) Blend(x, y, c);
                }
            }
        }

        private void DrawRect(UIRect r, UIColor c, float t)
        {
            float w = Math.Max(1f, t);
            FillRect(new UIRect(r.Left, r.Top, r.Width, w), c);
            FillRect(new UIRect(r.Left, r.Bottom - w, r.Width, w), c);
            FillRect(new UIRect(r.Left, r.Top, w, r.Height), c);
            FillRect(new UIRect(r.Right - w, r.Top, w, r.Height), c);
        }

        private void DrawRounded(UIRect r, UIColor c, float radius, float t)
        {
            float rad = Math.Min(radius, Math.Min(r.Width, r.Height) * 0.5f);
            float w = Math.Max(1f, t);
            FillRect(new UIRect(r.Left + rad, r.Top, Math.Max(0f, r.Width - 2f * rad), w), c);
            FillRect(new UIRect(r.Left + rad, r.Bottom - w, Math.Max(0f, r.Width - 2f * rad), w), c);
            FillRect(new UIRect(r.Left, r.Top + rad, w, Math.Max(0f, r.Height - 2f * rad)), c);
            FillRect(new UIRect(r.Right - w, r.Top + rad, w, Math.Max(0f, r.Height - 2f * rad)), c);
            // 四角圆弧描边
            for (int a = 0; a < 4; a++)
            {
                float cx = (a == 0 || a == 2) ? r.Left + rad : r.Right - rad;
                float cy = (a < 2) ? r.Top + rad : r.Bottom - rad;
                for (float ang = 0f; ang < 90f; ang += 8f)
                {
                    float th = ang * 3.14159265f / 180f;
                    float sx = (a == 0 || a == 2) ? -1f : 1f;
                    float sy = (a < 2) ? -1f : 1f;
                    float px = cx + sx * rad * (float)Math.Cos(th);
                    float py = cy + sy * rad * (float)Math.Sin(th);
                    Blend((int)px, (int)py, c);
                }
            }
        }

        /// <summary>重心坐标扫描三角形填充，复用同一裁剪栈与 ARGB 混合路径。</summary>
        private void FillTriangle(UIPoint a, UIPoint b, UIPoint c, UIColor color)
        {
            float minX = System.Math.Min(a.X, System.Math.Min(b.X, c.X));
            float maxX = System.Math.Max(a.X, System.Math.Max(b.X, c.X));
            float minY = System.Math.Min(a.Y, System.Math.Min(b.Y, c.Y));
            float maxY = System.Math.Max(a.Y, System.Math.Max(b.Y, c.Y));
            int x0 = System.Math.Max(0, (int)System.Math.Floor(minX));
            int y0 = System.Math.Max(0, (int)System.Math.Floor(minY));
            int x1 = System.Math.Min(_w, (int)System.Math.Ceiling(maxX));
            int y1 = System.Math.Min(_h, (int)System.Math.Ceiling(maxY));
            float area = Edge(a, b, c);
            if (System.Math.Abs(area) < 0.0001f) return;
            float inv = 1f / area;
            for (int y = y0; y < y1; y++)
                for (int x = x0; x < x1; x++)
                {
                    var p = new UIPoint(x + 0.5f, y + 0.5f);
                    float w0 = Edge(b, c, p) * inv;
                    float w1 = Edge(c, a, p) * inv;
                    float w2 = Edge(a, b, p) * inv;
                    if (w0 >= 0f && w1 >= 0f && w2 >= 0f) Blend(x, y, color);
                }
        }
        private static float Edge(UIPoint a, UIPoint b, UIPoint p) =>
            (b.X - a.X) * (p.Y - a.Y) - (b.Y - a.Y) * (p.X - a.X);

        private void DrawLine(UIPoint a, UIPoint b, UIColor c, float t)
        {
            float dx = b.X - a.X, dy = b.Y - a.Y;
            int steps = Math.Max(1, (int)Math.Max(Math.Abs(dx), Math.Abs(dy)));
            float thick = Math.Max(1f, t);
            for (int i = 0; i <= steps; i++)
            {
                float k = steps == 0 ? 0f : (float)i / steps;
                int x = (int)(a.X + dx * k), y = (int)(a.Y + dy * k);
                for (int oy = 0; oy < (int)thick; oy++)
                    for (int ox = 0; ox < (int)thick; ox++) Blend(x + ox, y + oy, c);
            }
        }

        private void DrawText(string text, UIPoint at, UIColor c, float size, UIBitmapFont font, UITextFlags flags)
        {
            var f = font ?? UIBitmapFont.Instance;
            int scale = Math.Max(1, (int)Math.Round(size / f.NominalSize));
            f.Draw(this, text, at, c, scale, flags);
        }

        internal void Plot(int x, int y, UIColor c) => Blend(x, y, c);

        /// <summary>导出为 PPM（P6 二进制），不依赖任何图像库，便于无窗口环境验证出图。</summary>
        public byte[] ToPpm()
        {
            using (var ms = new MemoryStream())
            {
                var header = System.Text.Encoding.ASCII.GetBytes("P6\n" + _w + " " + _h + "\n255\n");
                ms.Write(header, 0, header.Length);
                var rgb = new byte[_w * _h * 3];
                for (int i = 0, j = 0; i < _pixels.Length; i += 4, j += 3)
                { rgb[j] = _pixels[i]; rgb[j + 1] = _pixels[i + 1]; rgb[j + 2] = _pixels[i + 2]; }
                ms.Write(rgb, 0, rgb.Length);
                return ms.ToArray();
            }
        }
    }
}
