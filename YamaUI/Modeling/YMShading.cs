using System;
using YamaModel.Core;
using YamaUI.Core;

namespace YamaUI.Modeling
{
    /// <summary>视口显示档位：对标 UE 的 Lit / Unlit / Buffer Visualization / Wireframe。</summary>
    public enum YMShadingMode { Lit = 0, Unlit = 1, Normals = 2, Wireframe = 3 }

    /// <summary>
    /// 纯托管材质参数与 CPU 着色器。基色取自设计令牌层，光照/高光/深度雾全在 CPU 求值：
    /// 不依赖 GPU、不读时钟、不用随机数，逐帧输入相同则 UIColor 字节相同（录像双跑确定性）。
    /// </summary>
    public sealed class YMViewportMaterial
    {
        public readonly string Name;
        public readonly UIColor Base;
        public readonly double Roughness;   // [0,1]：越大高光越宽越弱
        public readonly double Specular;   // [0,1]：高光强度
        public readonly double Ambient;    // [0,1]：背光面最小亮度
        public readonly double ThemeTint;  // [0,1]：主题强调色（ModelColor）的采纳比例

        public YMViewportMaterial(string name, UIColor baseColor,
            double roughness, double specular, double ambient, double themeTint)
        {
            Name = name;
            Base = baseColor;
            Roughness = Clamp01(roughness);
            Specular = Clamp01(specular);
            Ambient = Clamp01(ambient);
            ThemeTint = Clamp01(themeTint);
        }

        /// <summary>固定预设表：顺序与 EditorWorkflow.MaterialNames / MCP 工作流指南逐项同源。</summary>
        public static readonly YMViewportMaterial[] Presets =
        {
            new YMViewportMaterial("Clay",  WebDesignTokens.C(WebDesignTokens.Light, "--moss"),   0.82, 0.12, 0.22, 0.35),
            new YMViewportMaterial("Satin", WebDesignTokens.C(WebDesignTokens.Light, "--olive"),  0.45, 0.48, 0.18, 0.25),
            new YMViewportMaterial("Metal", WebDesignTokens.C(WebDesignTokens.Light, "--ink-2"),  0.18, 0.90, 0.12, 0.10),
            new YMViewportMaterial("Paper", WebDesignTokens.C(WebDesignTokens.Light, "--accent"), 0.95, 0.05, 0.30, 0.20)
        };

        /// <summary>
        /// 纯函数着色。normal 已翻向观察者，viewDir 是三角面中心指向相机，
        /// light 为归一化光源方向，depth 是相机空间前向距离（用于大气透视）。
        /// 返回 Wireframe 时 UIColor.Transparent，调用方据此跳过填充。
        /// </summary>
        public static UIColor Shade(YMShadingMode mode, YMVector3 normal, YMVector3 viewDir,
            YMVector3 light, YMViewportMaterial mat, double depth, UIColor themeColor)
        {
            if (mat == null || mode == YMShadingMode.Wireframe) return UIColor.Transparent;
            UIColor baseColor = UIColor.Lerp(mat.Base, themeColor, (float)mat.ThemeTint);

            if (mode == YMShadingMode.Unlit) return Fog(baseColor, depth);
            if (mode == YMShadingMode.Normals)
            {
                // 法线可视化：[-1,1] → [0,255]，调试档位不受光照与材质影响
                byte r = ByteOf(normal.X * 0.5 + 0.5);
                byte g = ByteOf(normal.Y * 0.5 + 0.5);
                byte b = ByteOf(normal.Z * 0.5 + 0.5);
                return Fog(UIColor.FromRgb(r, g, b), depth);
            }

            // Lit：Lambert 漫反射 + Blinn-Phong 高光 + 环境项
            double ndl = Math.Max(0.0, YMVector3.Dot(normal, light));
            YMVector3 half = (light + viewDir).Normalized;
            double ndh = Math.Max(0.0, YMVector3.Dot(normal, half));
            double smooth = 1.0 - mat.Roughness;
            double shininess = 2.0 + smooth * smooth * 96.0;
            double spec = Math.Pow(ndh, shininess) * mat.Specular;
            double lum = mat.Ambient + (1.0 - mat.Ambient) * ndl;
            UIColor shadow = WebDesignTokens.C(WebDesignTokens.Light, "--sunken");
            UIColor lit = UIColor.Lerp(shadow, baseColor, (float)Math.Min(1.0, lum));
            lit = UIColor.Lerp(lit, UIColor.White, (float)Math.Min(0.85, spec));
            return Fog(lit, depth);
        }

        /// <summary>固定距离尺度的大气透视：只用 depth 与常量，不读相机可变参数。</summary>
        private static UIColor Fog(UIColor c, double depth)
        {
            double t = (depth - 3.0) / 20.0;
            if (t <= 0.0) return c;
            if (t > 0.35) t = 0.35;
            return UIColor.Lerp(c, WebDesignTokens.C(WebDesignTokens.Light, "--sunken"), (float)t);
        }

        private static double Clamp01(double v) => v < 0.0 ? 0.0 : (v > 1.0 ? 1.0 : v);
        private static byte ByteOf(double v) => (byte)(Clamp01(v) * 255.0);
    }
}
