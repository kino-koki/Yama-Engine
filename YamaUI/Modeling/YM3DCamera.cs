using YamaModel.Core;
using YamaUI.Core;

namespace YamaUI.Modeling
{
    /// <summary>轨道相机：Yaw/Pitch/Distance/Target/Fov，双精度世界坐标投影到视口像素。</summary>
    public sealed class YM3DCamera
    {
        public YMVector3 Target = YMVector3.Zero;
        public double Yaw = 0.7;
        public double Pitch = 0.45;
        public double Distance = 8.0;
        public double Fov = 50.0 * System.Math.PI / 180.0;
        public YMVector3 Light = new YMVector3(0.4, 0.8, 0.5).Normalized;

        public YMVector3 Eye
        {
            get
            {
                double cp = System.Math.Cos(Pitch);
                return Target + new YMVector3(cp * System.Math.Sin(Yaw), System.Math.Sin(Pitch), cp * System.Math.Cos(Yaw)) * Distance;
            }
        }

        public void Orbit(double dx, double dy)
        {
            Yaw += dx * 0.01;
            Pitch = System.Math.Max(-1.45, System.Math.Min(1.45, Pitch + dy * 0.01));
        }
        public void Zoom(double delta) => Distance = System.Math.Max(0.5, System.Math.Min(500.0, Distance * (1.0 + delta * 0.1)));
        public void Pan(double dx, double dy)
        {
            var f = (Target - Eye).Normalized;
            var r = YMVector3.Cross(f, YMVector3.UnitY).Normalized;
            var u = YMVector3.Cross(r, f);
            Target = Target + r * (-dx * Distance * 0.002) + u * (dy * Distance * 0.002);
        }

        /// <summary>透视投影；返回 false 表示在相机后方。depth 为相机空间前向距离。</summary>
        public bool Project(YMVector3 world, UIRect viewport, out UIPoint screen, out double depth)
        {
            var f = (Target - Eye).Normalized;
            var r = YMVector3.Cross(f, YMVector3.UnitY).Normalized;
            var u = YMVector3.Cross(r, f);
            var rel = world - Eye;
            double z = YMVector3.Dot(rel, f);
            depth = z;
            if (z <= 0.01) { screen = UIPoint.Zero; return false; }
            double x = YMVector3.Dot(rel, r), y = YMVector3.Dot(rel, u);
            // Fov 是 public 字段：0 或接近 π 会让 Tan 趋于 0/∞，fl 变为 Infinity，
            // 投影出 Infinity 屏幕坐标（HR-4）。钳制到 [1°, 179°] 并做有限性终检。
            double fov = Fov;
            if (double.IsNaN(fov) || double.IsInfinity(fov) || fov < 0.0174533) fov = 0.0174533;
            if (fov > 3.1241393) fov = 3.1241393;
            double tan = System.Math.Tan(fov * 0.5);
            if (System.Math.Abs(tan) < 1e-9) { screen = UIPoint.Zero; return false; }
            double fl = 1.0 / tan;
            double aspect = viewport.Width / System.Math.Max(1f, viewport.Height);
            double nx = fl * x / (z * aspect), ny = fl * y / z;
            double sx = viewport.Center.X + nx * viewport.Width * 0.5;
            double sy = viewport.Center.Y - ny * viewport.Height * 0.5;
            if (double.IsNaN(sx) || double.IsInfinity(sx) || double.IsNaN(sy) || double.IsInfinity(sy))
            { screen = UIPoint.Zero; return false; }
            screen = new UIPoint((float)sx, (float)sy);
            return true;
        }
    }
}
