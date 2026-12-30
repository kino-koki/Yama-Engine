namespace YamaUI.Core
{
    /// <summary>单精度点。框架内部一律用 float，避免 double/float 混算。</summary>
    public struct UIPoint
    {
        public float X;
        public float Y;
        public UIPoint(float x, float y) { X = x; Y = y; }
        public static UIPoint Zero => new UIPoint(0f, 0f);
        public UIPoint Offset(float dx, float dy) => new UIPoint(X + dx, Y + dy);
        public override string ToString() => "(" + X.ToString("0.##") + ", " + Y.ToString("0.##") + ")";
    }

    /// <summary>尺寸。宽高不允许为负（构造时钳制）。</summary>
    public struct UISize
    {
        public float Width;
        public float Height;
        public UISize(float w, float h) { Width = w < 0f ? 0f : w; Height = h < 0f ? 0f : h; }
        public static UISize Zero => new UISize(0f, 0f);
        public static UISize Infinity => new UISize(float.PositiveInfinity, float.PositiveInfinity);
        public float Horizontal => Width;
        public float Vertical => Height;
        public UISize Inflate(float w, float h) => new UISize(Width + w, Height + h);
        public UISize Deflate(float w, float h) => new UISize(Width - w, Height - h);
        public override string ToString() => Width.ToString("0.##") + "x" + Height.ToString("0.##");
    }

    /// <summary>轴对齐矩形，左上角 + 宽高。</summary>
    public struct UIRect
    {
        public float X;
        public float Y;
        public float Width;
        public float Height;
        public UIRect(float x, float y, float w, float h)
        { X = x; Y = y; Width = w < 0f ? 0f : w; Height = h < 0f ? 0f : h; }
        public UIRect(UIPoint p, UISize s) : this(p.X, p.Y, s.Width, s.Height) { }
        public static UIRect Empty => new UIRect(0f, 0f, 0f, 0f);
        public float Left => X;
        public float Top => Y;
        public float Right => X + Width;
        public float Bottom => Y + Height;
        public UIPoint Center => new UIPoint(X + Width * 0.5f, Y + Height * 0.5f);
        public UISize Size => new UISize(Width, Height);
        public bool Contains(UIPoint p) => p.X >= X && p.Y >= Y && p.X < Right && p.Y < Bottom;
        public bool Contains(float x, float y) => x >= X && y >= Y && x < Right && y < Bottom;
        public UIRect Deflate(UIThickness t) => new UIRect(X + t.Left, Y + t.Top,
            Width - t.Horizontal, Height - t.Vertical);
        public UIRect Offset(float dx, float dy) => new UIRect(X + dx, Y + dy, Width, Height);
        public UIRect Intersect(UIRect other)
        {
            float l = Math.Max(X, other.X);
            float t = Math.Max(Y, other.Y);
            float r = Math.Min(Right, other.Right);
            float b = Math.Min(Bottom, other.Bottom);
            if (r <= l || b <= t) return Empty;
            return new UIRect(l, t, r - l, b - t);
        }
        public override string ToString() => X.ToString("0.##") + "," + Y.ToString("0.##") + " " + Width.ToString("0.##") + "x" + Height.ToString("0.##");
    }

    public struct UIThickness
    {
        public float Left;
        public float Top;
        public float Right;
        public float Bottom;
        public UIThickness(float uniform) { Left = Top = Right = Bottom = uniform; }
        public UIThickness(float l, float t, float r, float b) { Left = l; Top = t; Right = r; Bottom = b; }
        public static UIThickness Zero => new UIThickness(0f);
        public float Horizontal => Left + Right;
        public float Vertical => Top + Bottom;
    }

    /// <summary>32 位 ARGB 颜色，struct 避免渲染命令产生对象分配。</summary>
    public struct UIColor
    {
        public byte A;
        public byte R;
        public byte G;
        public byte B;
        public UIColor(byte a, byte r, byte g, byte b) { A = a; R = r; G = g; B = b; }
        public static UIColor FromArgb(byte a, byte r, byte g, byte b) => new UIColor(a, r, g, b);
        public static UIColor FromRgb(byte r, byte g, byte b) => new UIColor(255, r, g, b);
        public uint ToUint() => ((uint)A << 24) | ((uint)R << 16) | ((uint)G << 8) | B;
        public static UIColor FromUint(uint v) => new UIColor((byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v);
        public UIColor WithAlpha(byte a) => new UIColor(a, R, G, B);
        public static UIColor Lerp(UIColor a, UIColor b, float t)
        {
            if (t <= 0f) return a;
            if (t >= 1f) return b;
            return new UIColor((byte)(a.A + (b.A - a.A) * t), (byte)(a.R + (b.R - a.R) * t),
                (byte)(a.G + (b.G - a.G) * t), (byte)(a.B + (b.B - a.B) * t));
        }
        public static UIColor Transparent => new UIColor(0, 0, 0, 0);
        public static UIColor White => FromRgb(255, 255, 255);
        public static UIColor Black => FromRgb(0, 0, 0);
        public override string ToString() => "#" + A.ToString("X2") + R.ToString("X2") + G.ToString("X2") + B.ToString("X2");
    }

    public enum UIOrientation { Horizontal, Vertical }
    public enum UIHorizontalAlignment { Left, Center, Right, Stretch }
    public enum UIVerticalAlignment { Top, Center, Bottom, Stretch }
    public enum UIVisibility { Visible, Hidden, Collapsed }
    public enum UICursor { Default, Arrow, IBeam, Hand, SizeWE, SizeNS, SizeAll, Wait, Crosshair }
}

namespace YamaUI.Core
{
    /// <summary>轻量布局辅助：数值钳制与对齐分配，供所有 UILayout 复用。</summary>
    public static class UIAlignment
    {
        public static float Clamp(float v, float min, float max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }
        public static float AlignX(float outerX, float outerW, float innerW, UIHorizontalAlignment a)
        {
            switch (a)
            {
                case UIHorizontalAlignment.Center: return outerX + (outerW - innerW) * 0.5f;
                case UIHorizontalAlignment.Right: return outerX + outerW - innerW;
                case UIHorizontalAlignment.Stretch: return outerX;
                default: return outerX;
            }
        }
        public static float AlignY(float outerY, float outerH, float innerH, UIVerticalAlignment a)
        {
            switch (a)
            {
                case UIVerticalAlignment.Center: return outerY + (outerH - innerH) * 0.5f;
                case UIVerticalAlignment.Bottom: return outerY + outerH - innerH;
                case UIVerticalAlignment.Stretch: return outerY;
                default: return outerY;
            }
        }
    }
}
