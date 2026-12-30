using YamaModel.Boolean;
using YamaModel.Core;
using YamaModel.Primitives;
using YamaModel.Pipe;
using YamaUI.Controls;
using YamaUI.Core;
using YamaUI.Layout;
using YamaUI.Modeling;
using YamaUI.Platform;
using YamaUI.Rendering;

namespace YamaEditor
{
    /// <summary>
    /// 用 YamaUI 重建的编辑器外壳，并接入内置 YamaModel 建模内核：
    /// 菜单栏 / 工具栏 / Outliner / 3D 视口 / Inspector / 状态栏 / 命令注册表全部走同一份 YMMesh。
    /// 替换原 WinUI 3 的 MainWindow.xaml + Pages/*.xaml + Themes/DarkTheme.xaml。
    /// </summary>
    public static class EditorShell
    {
        public static UIModelDocument LastDocument { get; private set; }
        public static UI3DViewport LastViewport { get; private set; }
        public static UICommandRegistry LastCommands { get; private set; }
        public static YMNullMeshSink LastSink { get; private set; }
        public static UIListBox LastOutliner { get; private set; }
        public static UILabel LastStatus { get; private set; }
        public static YMPipeWorkspace LastWorkspace { get; private set; }
        public const string DefaultPipe = "box(2,2,2) | diff(cylinder(0.6,3), at=(0,0,0))";

        public static UIElement Build(IUIWindowHost host)
        {
            var theme = UITheme.Dark();
            var doc = new UIModelDocument();
            var sink = new YMNullMeshSink();
            var commands = new UICommandRegistry();
            var workspace = new YMPipeWorkspace();
            workspace.Eval(DefaultPipe);

            // 默认零件：精确布尔（Box - Cylinder），严格模式校验通过才进文档
            var part = YMBoolean.Subtract(YMPrimitives.Box(2, 2, 2), YMPrimitives.Cylinder(0.6, 3.0, 32));
            doc.Add(part, "Bracket");
            doc.Add(YMPrimitives.Gear(12, 1.0, 0.4, 0.7), "Gear");
            doc.ActiveIndex = 0;

            var viewport = new UI3DViewport(doc.Active);
            viewport.Renderer.ModelColor = theme.Accent;
            viewport.Fit();

            var root = new UIPanel(new UIDockLayout()) { Name = "root", Theme = theme };
            root.Background = theme.Background;

            var menu = new UIMenuBar { Theme = theme, Height = 26f };
            menu.AddItem(new UIMenuItem("File"));
            menu.AddItem(new UIMenuItem("Edit"));
            menu.AddItem(new UIMenuItem("View"));
            menu.AddItem(new UIMenuItem("Model"));
            menu.AddItem(new UIMenuItem("Help"));
            UIDockLayout.SetDock(menu, UIDock.Top);
            root.Add(menu);

            var toolbar = new UIPanel(new UIStackLayout(UIOrientation.Horizontal, 6f)) { Theme = theme, Height = 38f };
            toolbar.Padding = new UIThickness(8f, 5f, 8f, 5f);
            var newBox = new UIButton("Add Box") { Theme = theme };
            var cut = new UIButton("Cut Cylinder") { Theme = theme };
            var export = new UIButton("Export STL") { Theme = theme };
            var validate = new UIButton("Validate") { Theme = theme };
            var runPipe = new UIButton("Run Pipe") { Theme = theme };
            toolbar.Add(newBox); toolbar.Add(cut); toolbar.Add(export); toolbar.Add(validate); toolbar.Add(runPipe);
            UIDockLayout.SetDock(toolbar, UIDock.Top);
            root.Add(toolbar);

            var status = new UIPanel(new UIStackLayout(UIOrientation.Horizontal, 12f)) { Theme = theme, Height = 24f };
            status.Padding = new UIThickness(8f, 2f, 8f, 2f);
            var statusText = new UILabel("") { Theme = theme };
            status.Add(statusText);
            UIDockLayout.SetDock(status, UIDock.Bottom);
            root.Add(status);

            var left = new UIPanel { Theme = theme, Width = 240f };
            left.Add(new UILabel("Outliner") { Theme = theme, Bold = true });
            var outliner = new UIListBox { Theme = theme, Height = 200f, Name = "outliner" };
            foreach (var p in doc.Parts) outliner.AddItem(p.Name);
            outliner.SelectionChanged += idx => { doc.ActiveIndex = idx; viewport.Mesh = doc.Active; viewport.Fit(); RefreshStatus(statusText, doc); };
            left.Add(outliner);
            left.Add(new UILabel("Parts: " + doc.Parts.Count) { Theme = theme });
            UIDockLayout.SetDock(left, UIDock.Left);
            root.Add(left);

            var right = new UIPanel { Theme = theme, Width = 260f };
            right.Add(new UILabel("Inspector") { Theme = theme, Bold = true });
            right.Add(new UILabel("Mesh") { Theme = theme });
            var info = new UILabel("") { Theme = theme };
            right.Add(info);
            right.Add(new UILabel("Camera distance"));
            var dist = new UISlider { Theme = theme, Minimum = 2f, Maximum = 40f, Value = (float)viewport.Camera.Distance };
            dist.ValueChanged += v => { viewport.Camera.Distance = v; viewport.InvalidateRender(); };
            right.Add(dist);
            var wire = new UICheckBox("Wireframe") { Theme = theme, IsChecked = true };
            wire.CheckedChanged += v => { viewport.Renderer.Wireframe = v == true; viewport.InvalidateRender(); };
            right.Add(wire);
            right.Add(new UIProgressBar { Theme = theme, Value = 100f, ShowText = true });
            UIDockLayout.SetDock(right, UIDock.Right);
            root.Add(right);

            viewport.Name = "viewport";
            UIDockLayout.SetDock(viewport, UIDock.Fill);
            root.Add(viewport);

            // 命令：菜单/工具栏/快捷键/AI 管道共用同一入口
            UIModelCommands.Register(commands, doc, viewport, sink, "yama_editor_part.stl", workspace, DefaultPipe);
            newBox.Command += () => commands.TryExecute("Model.AddBox");
            cut.Command += () => commands.TryExecute("Model.CutCylinder");
            export.Command += () => commands.TryExecute("Model.ExportStl");
            validate.Command += () => commands.TryExecute("Model.Validate");
            runPipe.Command += () => commands.TryExecute("Model.RunPipe");
            root.AddHandler("KeyDown", (s, e) =>
            {
                var k = e as UIKeyEventArgs;
                if (k != null) commands.TryExecute(k);
            });

            RefreshStatus(statusText, doc);
            RefreshInfo(info, doc);
            doc.Validate();

            LastDocument = doc;
            LastViewport = viewport;
            LastCommands = commands;
            LastSink = sink;
            LastOutliner = outliner;
            LastStatus = statusText;
            LastWorkspace = workspace;
            return root;
        }

        private static void RefreshStatus(UILabel label, UIModelDocument doc)
        {
            var r = doc.Validate();
            label.Text = "Yama Editor / YamaUI + YamaModel  |  " + r;
        }
        private static void RefreshInfo(UILabel label, UIModelDocument doc)
        {
            var m = doc.Active;
            if (m == null) { label.Text = "no mesh"; return; }
            label.Text = m.Name + "  tris=" + m.TriangleCount + "  vol=" + m.Volume().ToString("0.###");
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
