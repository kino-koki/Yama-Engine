using YamaUI.Controls;
using YamaUI.Core;
using YamaUI.Layout;
using YamaUI.Platform;
using YamaUI.Rendering;

namespace YamaEditor
{
    /// <summary>
    /// 用 YamaUI 重建的编辑器外壳：菜单栏 / 工具栏 / 停靠面板 / 视口画布 / 状态栏。
    /// 替换原 WinUI 3 的 MainWindow.xaml + Pages/*.xaml + Themes/DarkTheme.xaml。
    /// </summary>
    public static class EditorShell
    {
        public static UIElement Build(IUIWindowHost host)
        {
            var theme = UITheme.Dark();
            var root = new UIPanel(new UIDockLayout()) { Name = "root", Theme = theme };
            root.Background = theme.Background;

            var menu = new UIMenuBar { Theme = theme, Height = 26f };
            menu.AddItem(new UIMenuItem("File"));
            menu.AddItem(new UIMenuItem("Edit"));
            menu.AddItem(new UIMenuItem("View"));
            menu.AddItem(new UIMenuItem("Build"));
            menu.AddItem(new UIMenuItem("Help"));
            UIDockLayout.SetDock(menu, UIDock.Top);
            root.Add(menu);

            var toolbar = new UIPanel(new UIStackLayout(UIOrientation.Horizontal, 6f)) { Theme = theme, Height = 38f };
            toolbar.Padding = new UIThickness(8f, 5f, 8f, 5f);
            var open = new UIButton("Open") { Theme = theme };
            var save = new UIButton("Save") { Theme = theme };
            var play = new UIButton("Play") { Theme = theme, IsDefault = true };
            toolbar.Add(open); toolbar.Add(save); toolbar.Add(play);
            UIDockLayout.SetDock(toolbar, UIDock.Top);
            root.Add(toolbar);

            var status = new UIPanel(new UIStackLayout(UIOrientation.Horizontal, 12f)) { Theme = theme, Height = 24f };
            status.Padding = new UIThickness(8f, 2f, 8f, 2f);
            status.Add(new UILabel("Yama Editor / YamaUI") { Theme = theme });
            status.Add(new UILabel("net10.0 | any platform") { Theme = theme });
            UIDockLayout.SetDock(status, UIDock.Bottom);
            root.Add(status);

            var left = new UIPanel { Theme = theme, Width = 240f };
            left.Add(new UILabel("Outliner") { Theme = theme, Bold = true });
            var outliner = new UIListBox { Theme = theme, Height = 320f, Name = "outliner" };
            outliner.AddRange(new string[] { "MainCamera", "DirectionalLight", "Player", "Terrain", "Sky", "PostProcess" });
            left.Add(outliner);
            UIDockLayout.SetDock(left, UIDock.Left);
            root.Add(left);

            var right = new UIPanel { Theme = theme, Width = 260f };
            right.Add(new UILabel("Inspector") { Theme = theme, Bold = true });
            right.Add(new UILabel("Position"));
            right.Add(new UITextBox("0.00, 0.00, 0.00") { Theme = theme, ClipboardHost = host });
            right.Add(new UILabel("Exposure"));
            right.Add(new UISlider { Theme = theme, Value = 55f });
            right.Add(new UICheckBox("Cast shadows") { Theme = theme, IsChecked = true });
            right.Add(new UIProgressBar { Theme = theme, Value = 72f, ShowText = true });
            UIDockLayout.SetDock(right, UIDock.Right);
            root.Add(right);

            var viewport = new UICanvas { Name = "viewport", Theme = theme };
            viewport.Draw = (l, r) =>
            {
                l.FillRect(r, theme.Background);
                for (int i = 0; i < 20; i++)
                    l.DrawLine(new UIPoint(r.X + i * 48f, r.Y), new UIPoint(r.X + i * 48f, r.Bottom), theme.Border, 1f);
                for (int i = 0; i < 16; i++)
                    l.DrawLine(new UIPoint(r.X, r.Y + i * 48f), new UIPoint(r.Right, r.Y + i * 48f), theme.Border, 1f);
                l.DrawText("Engine viewport — plug YamaEngine.RHI here", r.Center, theme.TextMuted, 14f, null,
                    UITextFlags.Center | UITextFlags.Middle);
            };
            UIDockLayout.SetDock(viewport, UIDock.Fill);
            root.Add(viewport);
            return root;
        }

        public static UIStyleSheet DefaultStyles(UITheme theme)
        {
            var s = new UIStyleSheet { Theme = theme };
            s.Add("UIPanel", (e, t) => { ((UIPanel)e).Theme = t; });
            s.Add("UILabel", (e, t) => { ((UILabel)e).Theme = t; });
            s.Add("UIButton", (e, t) => { ((UIButton)e).Theme = t; });
            return s;
        }
    }
}
