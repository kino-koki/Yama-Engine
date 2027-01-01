namespace YamaUI.Core
{
    /// <summary>主题：一组命名画刷 + 度量常量。纯数据，无资源字典、无 XAML、无反射。</summary>
    public sealed class UITheme
    {
        public string Name;
        public UIColor Background;
        public UIColor Surface;
        public UIColor SurfaceRaised;
        public UIColor Border;
        public UIColor BorderStrong;
        public UIColor Text;
        public UIColor TextMuted;
        public UIColor Accent;
        public UIColor AccentHover;
        public UIColor AccentPressed;
        public UIColor Selection;
        public UIColor Error;
        public UIColor Success;
        // 与 TUAN Web Workbench 令牌对齐的扩展面（见 WebDesignTokens.cs）
        public UIColor Send;        // --send  柠檬绿主 CTA
        public UIColor SendInk;     // --send-ink
        public UIColor AccentSoft;  // --accent-soft
        public UIColor Warn;        // --warn
        public UIColor Info;        // --info
        public UIColor Hair;        // --hair 发丝线
        public float CornerRadius = 4f;
        public float BorderThickness = 1f;
        public float FontSize = 13f;
        public float LineHeight = 18f;
        public float Spacing = 6f;
        public float ControlHeight = 28f;

        public static UITheme Dark()
        {
            return new UITheme
            {
                Name = "YamaDark",
                Background = UIColor.FromRgb(24, 26, 31),
                Surface = UIColor.FromRgb(32, 35, 42),
                SurfaceRaised = UIColor.FromRgb(43, 47, 56),
                Border = UIColor.FromRgb(58, 63, 74),
                BorderStrong = UIColor.FromRgb(84, 91, 105),
                Text = UIColor.FromRgb(228, 232, 240),
                TextMuted = UIColor.FromRgb(140, 148, 164),
                Accent = UIColor.FromRgb(86, 148, 232),
                AccentHover = UIColor.FromRgb(108, 164, 242),
                AccentPressed = UIColor.FromRgb(66, 122, 202),
                Selection = UIColor.FromArgb(90, 86, 148, 232),
                Error = UIColor.FromRgb(230, 96, 92),
                Success = UIColor.FromRgb(94, 196, 132),
                Send = UIColor.FromRgb(86, 148, 232),
                SendInk = UIColor.White,
                AccentSoft = UIColor.FromRgb(43, 47, 56),
                Warn = UIColor.FromRgb(206, 170, 92),
                Info = UIColor.FromRgb(120, 164, 190),
                Hair = UIColor.FromArgb(24, 228, 232, 240)
            };
        }

        public static UITheme Light()
        {
            return new UITheme
            {
                Name = "YamaLight",
                Background = UIColor.FromRgb(244, 246, 249),
                Surface = UIColor.FromRgb(255, 255, 255),
                SurfaceRaised = UIColor.FromRgb(238, 241, 246),
                Border = UIColor.FromRgb(210, 215, 224),
                BorderStrong = UIColor.FromRgb(170, 178, 192),
                Text = UIColor.FromRgb(32, 36, 44),
                TextMuted = UIColor.FromRgb(112, 120, 134),
                Accent = UIColor.FromRgb(46, 116, 214),
                AccentHover = UIColor.FromRgb(66, 136, 232),
                AccentPressed = UIColor.FromRgb(36, 96, 184),
                Selection = UIColor.FromArgb(70, 46, 116, 214),
                Error = UIColor.FromRgb(206, 62, 58),
                Success = UIColor.FromRgb(48, 156, 96),
                Send = UIColor.FromRgb(46, 116, 214),
                SendInk = UIColor.White,
                AccentSoft = UIColor.FromRgb(224, 234, 250),
                Warn = UIColor.FromRgb(168, 122, 44),
                Info = UIColor.FromRgb(90, 122, 140),
                Hair = UIColor.FromArgb(18, 32, 36, 44)
            };
        }
    }

    /// <summary>样式选择器：按类型名或 Name 匹配，命中后批量套用属性。无模板、无触发器树。</summary>
    public sealed class UIStyle
    {
        public string Selector;
        public Action<UIElement, UITheme> Apply;
    }

    public sealed class UIStyleSheet
    {
        private readonly List<UIStyle> _styles = new List<UIStyle>();
        public UITheme Theme { get; set; } = UITheme.Dark();
        public void Add(string selector, Action<UIElement, UITheme> apply) =>
            _styles.Add(new UIStyle { Selector = selector, Apply = apply });
        public void ApplyTo(UIElement root)
        {
            if (root == null) return;
            foreach (var s in _styles)
                if (Matches(s.Selector, root)) s.Apply(root, Theme);
            foreach (var c in root.Children) ApplyTo(c);
        }
        private static bool Matches(string sel, UIElement e)
        {
            if (string.IsNullOrEmpty(sel)) return false;
            if (sel[0] == '#') return e.Name == sel.Substring(1);
            return e.GetType().Name == sel;
        }
    }
}
