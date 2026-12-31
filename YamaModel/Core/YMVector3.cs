namespace YamaModel.Core
{
    /// <summary>双精度 3D 向量。几何内核一律 double，避免浮点误差在布尔与体积上放大。</summary>
    public struct YMVector3
    {
        public double X;
        public double Y;
        public double Z;
        public YMVector3(double x, double y, double z) { X = x; Y = y; Z = z; }
        public static YMVector3 Zero => new YMVector3(0, 0, 0);
        public static YMVector3 One => new YMVector3(1, 1, 1);
        public static YMVector3 UnitX => new YMVector3(1, 0, 0);
        public static YMVector3 UnitY => new YMVector3(0, 1, 0);
        public static YMVector3 UnitZ => new YMVector3(0, 0, 1);
        public double LengthSquared => X * X + Y * Y + Z * Z;
        public double Length => System.Math.Sqrt(LengthSquared);
        public YMVector3 Normalized
        {
            get { double l = Length; return l < 1e-15 ? Zero : new YMVector3(X / l, Y / l, Z / l); }
        }
        public static double Dot(YMVector3 a, YMVector3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;
        public static YMVector3 Cross(YMVector3 a, YMVector3 b) => new YMVector3(
            a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
        public static YMVector3 operator +(YMVector3 a, YMVector3 b) => new YMVector3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static YMVector3 operator -(YMVector3 a, YMVector3 b) => new YMVector3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static YMVector3 operator -(YMVector3 a) => new YMVector3(-a.X, -a.Y, -a.Z);
        public static YMVector3 operator *(YMVector3 a, double s) => new YMVector3(a.X * s, a.Y * s, a.Z * s);
        public static YMVector3 operator *(double s, YMVector3 a) => a * s;
        public static YMVector3 operator /(YMVector3 a, double s) => new YMVector3(a.X / s, a.Y / s, a.Z / s);
        public static YMVector3 Lerp(YMVector3 a, YMVector3 b, double t) => a + (b - a) * t;
        public double DistanceTo(YMVector3 b) => (this - b).Length;
        public override string ToString() => "(" + X.ToString("0.####") + ", " + Y.ToString("0.####") + ", " + Z.ToString("0.####") + ")";
    }

    /// <summary>双精度 4x4 变换矩阵（行主序），支持平移/缩放/旋转与组合。</summary>
    public struct YMMatrix4
    {
        private readonly double[,] _m;
        public YMMatrix4(bool identity)
        {
            _m = new double[4, 4];
            if (identity) for (int i = 0; i < 4; i++) _m[i, i] = 1.0;
        }
        public static YMMatrix4 Identity => new YMMatrix4(true);
        public double this[int r, int c] { get => _m[r, c]; set => _m[r, c] = value; }
        public YMVector3 TransformPoint(YMVector3 p) => new YMVector3(
            _m[0, 0] * p.X + _m[0, 1] * p.Y + _m[0, 2] * p.Z + _m[0, 3],
            _m[1, 0] * p.X + _m[1, 1] * p.Y + _m[1, 2] * p.Z + _m[1, 3],
            _m[2, 0] * p.X + _m[2, 1] * p.Y + _m[2, 2] * p.Z + _m[2, 3]);
        public YMVector3 TransformDirection(YMVector3 p) => new YMVector3(
            _m[0, 0] * p.X + _m[0, 1] * p.Y + _m[0, 2] * p.Z,
            _m[1, 0] * p.X + _m[1, 1] * p.Y + _m[1, 2] * p.Z,
            _m[2, 0] * p.X + _m[2, 1] * p.Y + _m[2, 2] * p.Z);
        public static YMMatrix4 Translation(YMVector3 t)
        { var m = Identity; m[0, 3] = t.X; m[1, 3] = t.Y; m[2, 3] = t.Z; return m; }
        public static YMMatrix4 Scale(double x, double y, double z)
        { var m = Identity; m[0, 0] = x; m[1, 1] = y; m[2, 2] = z; return m; }
        public static YMMatrix4 RotationX(double a)
        { var m = Identity; double c = System.Math.Cos(a), s = System.Math.Sin(a); m[1, 1] = c; m[1, 2] = -s; m[2, 1] = s; m[2, 2] = c; return m; }
        public static YMMatrix4 RotationY(double a)
        { var m = Identity; double c = System.Math.Cos(a), s = System.Math.Sin(a); m[0, 0] = c; m[0, 2] = s; m[2, 0] = -s; m[2, 2] = c; return m; }
        public static YMMatrix4 RotationZ(double a)
        { var m = Identity; double c = System.Math.Cos(a), s = System.Math.Sin(a); m[0, 0] = c; m[0, 1] = -s; m[1, 0] = s; m[1, 1] = c; return m; }
        public static YMMatrix4 Multiply(YMMatrix4 a, YMMatrix4 b)
        {
            var r = new YMMatrix4(false);
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                {
                    double s = 0;
                    for (int k = 0; k < 4; k++) s += a[i, k] * b[k, j];
                    r[i, j] = s;
                }
            return r;
        }
    }
}
