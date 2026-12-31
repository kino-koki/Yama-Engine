using YamaModel.Core;

namespace YamaModel.Implicit
{
    /// <summary>SDF 表达式：委托组合，无 JIT、无字节码、无平台指令集要求（跨平台确定性优先）。</summary>
    public static class YMSdf
    {
        public delegate double Field(YMVector3 p);

        public static Field Sphere(double r) => p => p.Length - r;
        public static Field Box(YMVector3 half) => p =>
        {
            var q = new YMVector3(System.Math.Abs(p.X), System.Math.Abs(p.Y), System.Math.Abs(p.Z)) - half;
            double outside = new YMVector3(System.Math.Max(q.X, 0), System.Math.Max(q.Y, 0), System.Math.Max(q.Z, 0)).Length;
            return outside + System.Math.Min(System.Math.Max(q.X, System.Math.Max(q.Y, q.Z)), 0);
        };
        public static Field Cylinder(double r, double h) => p =>
        {
            double d = new YMVector3(p.X, 0, p.Z).Length - r;
            double dy = System.Math.Abs(p.Y) - h * 0.5;
            return System.Math.Min(System.Math.Max(d, dy), 0) +
                   new YMVector3(System.Math.Max(d, 0), System.Math.Max(dy, 0), 0).Length;
        };
        public static Field Union(Field a, Field b) => p => System.Math.Min(a(p), b(p));
        public static Field Subtract(Field a, Field b) => p => System.Math.Max(a(p), -b(p));
        public static Field Intersect(Field a, Field b) => p => System.Math.Max(a(p), b(p));
        public static Field Translate(Field f, YMVector3 t) => p => f(p - t);
        public static Field SmoothUnion(Field a, Field b, double k) => p =>
        {
            double x = a(p), y = b(p);
            double h = System.Math.Max(0, System.Math.Min(1, 0.5 + 0.5 * (y - x) / k));
            return y * (1 - h) + x * h - k * h * (1 - h);
        };
        public static Field Gyroid(double scale, double thickness) => p =>
        {
            double x = p.X * scale, y = p.Y * scale, z = p.Z * scale;
            return System.Math.Abs(System.Math.Sin(x) * System.Math.Cos(y) +
                System.Math.Sin(y) * System.Math.Cos(z) + System.Math.Sin(z) * System.Math.Cos(x)) - thickness;
        };
    }
}
