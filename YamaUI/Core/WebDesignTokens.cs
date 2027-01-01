using System;
using System.Collections.Generic;
using System.Globalization;

namespace YamaUI.Core
{
    /// <summary>
    /// Web 工作台 v3 设计令牌在 YamaUI 的唯一映射层。
    ///
    /// 真源：上游工作台前端的 PREVIEW_FRONTEND_HTML（上游部署版工作台前端），:root 与
    /// html[data-scheme="dark"] 两层 CSS 变量逐值抽取；本地快照见
    /// design/web_design_tokens.json，复现脚本 tools/sync_web_tokens.py。
    ///
    /// 这是"同一套"而非"近似色板"：所有颜色、圆角、间距、布局宽度都带令牌名，
    /// CI 会把本文件的键集合与快照比对，漂移即失败。纯 BCL、零资源文件。
    /// </summary>
    public static class WebDesignTokens
    {
        public const string Source = "design/web_design_tokens.json (token snapshot)";
        public const string Scheme = "Yama Console Design Tokens v3";

        // ── 浅色层 :root（部署版工作台，非 docs/preview 的较早设计稿副本）──
        public static readonly Dictionary<string, string> Light = new Dictionary<string, string>
        {
            ["--canvas"] = "#F4F0E4", ["--surface"] = "#FBF8F0", ["--elev"] = "#FBF8F0",
            ["--sunken"] = "#E9E3D3", ["--line"] = "#DFD8C4", ["--line-2"] = "#CFC6AE",
            ["--hair"] = "rgba(48,44,30,.065)",
            ["--ink"] = "#23241B", ["--ink-2"] = "#4E4C3B",
            ["--muted"] = "#5E5A48", ["--faint"] = "#6E6955",
            ["--olive"] = "#5F6B43", ["--moss"] = "#7E8C56",
            ["--accent"] = "#5F6B43", ["--lime"] = "#B8D640",
            ["--accent-soft"] = "#E6E8D5", ["--moss-soft"] = "#EFF0DC",
            ["--danger"] = "#C8161D", ["--danger-soft"] = "#F7E6E4",
            ["--warn"] = "#A87A2C", ["--info"] = "#5A7A8C",
            ["--send"] = "#B8D640", ["--send-ink"] = "#23241B",
            ["--r-xs"] = "4px", ["--r-sm"] = "8px", ["--r-md"] = "12px",
            ["--r-lg"] = "16px", ["--r-xl"] = "20px", ["--r-full"] = "999px",
            ["--sidebar-w"] = "264px", ["--dock-w"] = "340px", ["--topbar-h"] = "58px",
            ["--sp-hair"] = "2px", ["--sp-tight"] = "6px",
            ["--sp-1"] = "4px", ["--sp-2"] = "8px", ["--sp-3"] = "12px",
            ["--sp-4"] = "16px", ["--sp-5"] = "20px", ["--sp-6"] = "24px",
            ["--sp-7"] = "32px", ["--sp-8"] = "40px", ["--sp-9"] = "48px",
            ["--sp-hero"] = "72px",
            ["--font-ui"] = "-apple-system,BlinkMacSystemFont,\"Segoe UI\",\"PingFang SC\",\"Hiragino Sans GB\",\"Microsoft YaHei\",\"WenQuanYi Micro Hei\",sans-serif",
            ["--font-display"] = "ui-serif,Georgia,\"Songti SC\",\"Noto Serif SC\",serif",
            ["--font-mono"] = "ui-monospace,SFMono-Regular,\"JetBrains Mono\",\"Cascadia Code\",Consolas,monospace",
            ["--glass"] = "rgba(250,246,234,.62)",
            ["--glass-2"] = "rgba(250,246,234,.78)",
            ["--glass-line"] = "rgba(255,252,244,.84)",
            ["--neu-base"] = "#EFEADB",
        };

        // ── 深色层 html[data-scheme="dark"] ──
        public static readonly Dictionary<string, string> Dark = new Dictionary<string, string>
        {
            ["--canvas"] = "#141610", ["--surface"] = "#1B1D16", ["--elev"] = "#212319",
            ["--sunken"] = "#171911",
            ["--line"] = "rgba(238,234,214,.10)", ["--line-2"] = "rgba(238,234,214,.17)",
            ["--hair"] = "rgba(238,234,214,.06)",
            ["--ink"] = "#F3F0E2", ["--ink-2"] = "#CECCB6",
            ["--muted"] = "#98977E", ["--faint"] = "#8C8E73",
            ["--olive"] = "#A9B98A", ["--moss"] = "#879365",
            ["--accent"] = "#A9B98A", ["--lime"] = "#B8D640",
            ["--accent-soft"] = "#2A2E1E", ["--moss-soft"] = "#262B1C",
            ["--danger"] = "#C8161D", ["--danger-soft"] = "#3A1C1E",
            ["--warn"] = "#D0A85C", ["--info"] = "#83A3B4",
            ["--send"] = "#B8D640", ["--send-ink"] = "#141610",
            ["--glass"] = "rgba(34,37,26,.64)", ["--glass-2"] = "rgba(42,45,32,.80)",
            ["--glass-line"] = "rgba(238,234,214,.17)",
            ["--neu-base"] = "#1E2017",
        };

        // ── 4px 主刻度 / 2px 半档 / 6px 紧凑档（唯一来源）──
        public const float SpHair = 2f, SpTight = 6f;
        public const float S1 = 4f, S2 = 8f, S3 = 12f, S4 = 16f, S5 = 20f;
        public const float S6 = 24f, S7 = 32f, S8 = 40f, S9 = 48f, SHero = 72f;
        // ── 圆角刻度与 3px 语言 ──
        public const float RXs = 4f, RSm = 8f, RMd = 12f, RLg = 16f, RXl = 20f, RFull = 999f;
        public const float R3px = 3f;
        // ── 布局宽度 ──
        public const float SidebarW = 264f, DockW = 340f, TopbarH = 58f;

        /// <summary>解析 #RRGGBB 或 rgba(r,g,b,a)；未知格式返回透明（fail-closed）。</summary>
        public static UIColor Color(string value)
        {
            if (string.IsNullOrEmpty(value)) return UIColor.Transparent;
            string v = value.Trim();
            if (v.StartsWith("#", StringComparison.Ordinal) && v.Length == 7)
            {
                byte r, g, b;
                if (byte.TryParse(v.Substring(1, 2), NumberStyles.HexNumber,
                        CultureInfo.InvariantCulture, out r) &&
                    byte.TryParse(v.Substring(3, 2), NumberStyles.HexNumber,
                        CultureInfo.InvariantCulture, out g) &&
                    byte.TryParse(v.Substring(5, 2), NumberStyles.HexNumber,
                        CultureInfo.InvariantCulture, out b))
                    return UIColor.FromRgb(r, g, b);
                return UIColor.Transparent;
            }
            if (v.StartsWith("rgba(", StringComparison.Ordinal) && v.EndsWith(")", StringComparison.Ordinal))
            {
                var p = v.Substring(5, v.Length - 6).Split(',');
                if (p.Length == 4)
                {
                    int r, g, b;
                    float a;
                    if (int.TryParse(p[0], out r) && int.TryParse(p[1], out g) &&
                        int.TryParse(p[2], out b) &&
                        float.TryParse(p[3], NumberStyles.Float, CultureInfo.InvariantCulture, out a))
                        return UIColor.FromArgb((byte)Math.Max(0, Math.Min(255, (int)(a * 255f))),
                            (byte)Math.Max(0, Math.Min(255, r)),
                            (byte)Math.Max(0, Math.Min(255, g)),
                            (byte)Math.Max(0, Math.Min(255, b)));
                }
            }
            return UIColor.Transparent;
        }

        public static string Token(Dictionary<string, string> layer, string name)
        {
            string v;
            if (layer.TryGetValue(name, out v)) return v;
            if (Light.TryGetValue(name, out v)) return v;  // 尺寸/圆角/字体只在 :root 声明
            return "";
        }

        public static UIColor C(Dictionary<string, string> layer, string name) =>
            Color(Token(layer, name));

        /// <summary>
        /// 由令牌层构造 UITheme。字段与 token 一一对应；仅 AccentPressed 是
        /// olive→ink 的派生暗化（工作台没有该状态令牌），其余零近似色。
        /// </summary>
        public static UITheme Theme(bool dark = false, bool threePx = false)
        {
            var L = dark ? Dark : Light;
            var olive = C(L, "--olive");
            var ink = C(L, "--ink");
            var t = new UITheme
            {
                Name = dark ? "YamaPaperDark" : "YamaPaper",
                Background = C(L, "--canvas"),
                Surface = C(L, "--surface"),
                SurfaceRaised = C(L, "--elev"),
                Border = C(L, "--line"),
                BorderStrong = C(L, "--line-2"),
                Text = C(L, "--ink"),
                TextMuted = C(L, "--muted"),
                Accent = olive,
                AccentHover = C(L, "--moss"),
                AccentPressed = UIColor.Lerp(olive, ink, 0.22f),
                Selection = C(L, "--accent-soft").WithAlpha(160),
                Error = C(L, "--danger"),
                Success = C(L, "--moss"),
                Send = C(L, "--send"),
                SendInk = C(L, "--send-ink"),
                AccentSoft = C(L, "--accent-soft"),
                Warn = C(L, "--warn"),
                Info = C(L, "--info"),
                Hair = C(L, "--hair"),
                CornerRadius = threePx ? R3px : RSm,
                BorderThickness = 1f,
                FontSize = 13f,
                LineHeight = 18f,
                Spacing = S2,
                ControlHeight = 28f,
            };
            return t;
        }

        /// <summary>
        /// 原地重套一套令牌层到已有 UITheme 实例。所有控件共享同一个 Theme 引用，
        /// 改字段即整树生效，不需要重建控件树、也不改任何引用（r37 亮暗切换）。
        /// 返回 target 本身，便于链式使用。
        /// </summary>
        public static UITheme Apply(UITheme target, bool dark, bool threePx = false)
        {
            if (target == null) return null;
            var fresh = Theme(dark, threePx);
            target.Name = fresh.Name;
            target.Background = fresh.Background;
            target.Surface = fresh.Surface;
            target.SurfaceRaised = fresh.SurfaceRaised;
            target.Border = fresh.Border;
            target.BorderStrong = fresh.BorderStrong;
            target.Text = fresh.Text;
            target.TextMuted = fresh.TextMuted;
            target.Accent = fresh.Accent;
            target.AccentHover = fresh.AccentHover;
            target.AccentPressed = fresh.AccentPressed;
            target.Selection = fresh.Selection;
            target.Error = fresh.Error;
            target.Success = fresh.Success;
            target.Send = fresh.Send;
            target.SendInk = fresh.SendInk;
            target.AccentSoft = fresh.AccentSoft;
            target.Warn = fresh.Warn;
            target.Info = fresh.Info;
            target.Hair = fresh.Hair;
            target.CornerRadius = fresh.CornerRadius;
            target.BorderThickness = fresh.BorderThickness;
            target.FontSize = fresh.FontSize;
            target.LineHeight = fresh.LineHeight;
            target.Spacing = fresh.Spacing;
            target.ControlHeight = fresh.ControlHeight;
            return target;
        }

        /// <summary>状态摘要（不含量测耗时，可进录像报告）。</summary>
        public static string Describe(bool dark = false, bool threePx = false)
        {
            return "token=" + (dark ? "dark" : "light") +
                   " radius=" + (threePx ? "3px" : "r-sm") +
                   " sidebar=" + SidebarW + " dock=" + DockW + " topbar=" + TopbarH +
                   " send=" + Token(Light, "--send");
        }
    }
}
