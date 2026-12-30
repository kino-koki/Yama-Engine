using YamaUI.Animation;
using YamaUI.Controls;
using YamaUI.Core;
using YamaUI.Input;
using YamaUI.Layout;
using YamaUI.Platform;
using YamaUI.Rendering;
using YamaUI.Text;

namespace YamaUI.Demo
{
    public static class Program
    {
        private static int _checks;
        private static int _failures;

        private static void Check(bool ok, string what)
        {
            _checks++;
            if (!ok) { _failures++; Console.WriteLine("  [FAIL] " + what); }
        }

        public static int Main(string[] args)
        {
            Console.WriteLine("=== YamaUI self-check / offscreen demo ===");
            var host = new UIHeadlessHost { ClientSize = new UISize(1024f, 640f) };
            var app = new UIApp(BuildUi(host), host);
            app.Theme = UITheme.Dark();
            app.Styles = BuildStyles(app.Theme);

            SelfTest(app, host);

            for (int frame = 0; frame < 3; frame++) app.Tick(1.0 / 60.0);
            var list = app.RecordOnly(host.ClientSize);
            Console.WriteLine("frames=" + app.FrameCount + " commands=" + list.Count +
                " batches=" + list.CountBatches() + " pixels_written=" + host.Backend.PixelsWritten);
            Check(list.Count > 50, "produces a nontrivial render list");
            Check(host.Backend.PixelsWritten > 10000, "software backend actually writes pixels");

            string outPath = args.Length > 0 ? args[0] : "yama_ui_demo.ppm";
            File.WriteAllBytes(outPath, host.Backend.ToPpm());
            Console.WriteLine("offscreen frame -> " + outPath + " (" + host.Backend.Width + "x" + host.Backend.Height + ")");

            _failures += IterChecks.RunAll();
            Console.WriteLine("checks=" + _checks + " failures=" + _failures);
            return _failures == 0 ? 0 : 1;
        }

        private static UIElement BuildUi(IUIWindowHost host)
        {
            var root = new UIPanel(new UIAbsoluteLayout()) { Name = "root" };
            var win = new UIWindow("Yama Editor (YamaUI)", new UIDockLayout());
            UIAbsoluteLayout.SetPosition(win, 24f, 24f);
            win.Width = 960f;
            win.Height = 580f;

            var bar = new UIMenuBar();
            bar.AddItem(new UIMenuItem("File", null));
            bar.AddItem(new UIMenuItem("Edit", null));
            bar.AddItem(new UIMenuItem("View", null));
            UIDockLayout.SetDock(bar, UIDock.Top);
            bar.Height = 26f;
            win.Content.Add(bar);

            var tabs = new UITabControl();
            tabs.AddTab(new UITabItem("Scene", BuildScenePage(host)));
            tabs.AddTab(new UITabItem("Assets", BuildAssetsPage()));
            tabs.AddTab(new UITabItem("Settings", BuildSettingsPage(host)));
            UIDockLayout.SetDock(tabs, UIDock.Fill);
            win.Content.Add(tabs);

            root.Add(win);
            return root;
        }

        private static UIElement BuildScenePage(IUIWindowHost host)
        {
            var page = new UIPanel(new UIStackLayout(UIOrientation.Horizontal, 8f));
            var left = new UIPanel(new UIStackLayout(UIOrientation.Vertical, 6f)) { Width = 220f };
            left.Add(new UILabel("Outliner") { Bold = true, FontSize = 16f });
            var list = new UIListBox { Name = "outliner", Height = 260f };
            list.AddRange(new string[] { "MainCamera", "DirectionalLight", "Player", "Terrain", "Skybox" });
            left.Add(list);
            var addBtn = new UIButton("Add Node") { Name = "add" };
            addBtn.Clicked += () => list.AddItem("Node " + list.Count);
            left.Add(addBtn);
            var canvas = new UICanvas { Name = "viewport" };
            canvas.Draw = (l, r) =>
            {
                l.FillRect(r, UIColor.FromRgb(30, 33, 40));
                for (int i = 0; i < 12; i++)
                    l.DrawLine(new UIPoint(r.X + i * 40f, r.Y), new UIPoint(r.X + i * 40f, r.Bottom), UIColor.FromRgb(46, 50, 60), 1f);
                for (int i = 0; i < 10; i++)
                    l.DrawLine(new UIPoint(r.X, r.Y + i * 40f), new UIPoint(r.Right, r.Y + i * 40f), UIColor.FromRgb(46, 50, 60), 1f);
                l.DrawText("Vulkan viewport (custom draw)", r.Center, UIColor.FromRgb(150, 160, 180), 14f, null,
                    UITextFlags.Center | UITextFlags.Middle);
            };
            UIFlexLayout.SetGrow(canvas, 1f);
            page.Layout = new UIFlexLayout { Direction = UIOrientation.Horizontal, Align = UIFlexAlign.Stretch };
            UIFlexLayout.SetGrow(left, 0f);
            UIFlexLayout.SetGrow(canvas, 1f);
            page.Add(left);
            page.Add(canvas);

            var inspector = new UIPanel { Width = 220f };
            inspector.Add(new UILabel("Inspector") { Bold = true, FontSize = 16f });
            inspector.Add(new UILabel("Transform"));
            inspector.Add(new UITextBox("0.0") { Name = "posx", ClipboardHost = host });
            var slider = new UISlider { Value = 42f };
            inspector.Add(slider);
            var prog = new UIProgressBar { Value = 68f, ShowText = true };
            inspector.Add(prog);
            var check = new UICheckBox("Cast shadows") { IsChecked = true };
            inspector.Add(check);
            var rb1 = new UIRadioButton("Lit", "shading");
            var rb2 = new UIRadioButton("Unlit", "shading");
            inspector.Add(rb1);
            inspector.Add(rb2);
            page.Add(inspector);
            return new UIScrollViewer(page) { AllowHorizontalScroll = false };
        }

        private static UIElement BuildAssetsPage()
        {
            var p = new UIPanel(new UIWrapLayout { Orientation = UIOrientation.Horizontal });
            p.Add(new UILabel("Asset Browser (wrap layout)") { Bold = true });
            for (int i = 0; i < 16; i++)
                p.Add(new UIImage { ImageId = i, Width = 96f, Height = 72f, Tint = UIColor.FromRgb(70, 80, 96) });
            return p;
        }

        private static UIElement BuildSettingsPage(IUIWindowHost host)
        {
            var p = new UIPanel();
            p.Add(new UILabel("Settings") { Bold = true, FontSize = 16f });
            var grid = new UIGridLayout(3, 2, 8f);
            grid.Rows[0] = UITrack.Auto();
            grid.Rows[1] = UITrack.Auto();
            grid.Rows[2] = UITrack.Star();
            grid.Columns[0] = UITrack.Pixels(160f);
            grid.Columns[1] = UITrack.Star();
            var form = new UIPanel(grid);
            var l1 = new UILabel("Project name"); UIGridLayout.SetCell(l1, 0, 0);
            var t1 = new UITextBox("Yama-Engine") { ClipboardHost = host }; UIGridLayout.SetCell(t1, 0, 1);
            var l2 = new UILabel("Target platform"); UIGridLayout.SetCell(l2, 1, 0);
            var t2 = new UITextBox("any / net10.0") { ClipboardHost = host }; UIGridLayout.SetCell(t2, 1, 1);
            var tip = new UIToolTip("Tip: YamaUI has zero native dependencies");
            UIGridLayout.SetCell(tip, 2, 0, 1, 2);
            form.Add(l1); form.Add(t1); form.Add(l2); form.Add(t2); form.Add(tip);
            p.Add(form);
            return p;
        }

        private static UIStyleSheet BuildStyles(UITheme theme)
        {
            var s = new UIStyleSheet { Theme = theme };
            s.Add("UIButton", (e, t) => { var b = (UIButton)e; b.Theme = t; b.CornerRadius = t.CornerRadius; });
            s.Add("UIPanel", (e, t) => { ((UIPanel)e).Theme = t; });
            s.Add("UILabel", (e, t) => { ((UILabel)e).Theme = t; });
            return s;
        }

        private static void SelfTest(UIApp app, UIHeadlessHost host)
        {
            Console.WriteLine("-- layout --");
            var root = app.Root;
            root.Measure(host.ClientSize);
            root.Arrange(new UIRect(0, 0, host.ClientSize.Width, host.ClientSize.Height));
            var box = UITree.BoundingBox(root);
            Check(box.Width > 0 && box.Height > 0, "bounding box non-empty");
            Check(UITree.Flatten(root).Count > 12, "tree has many nodes");
            Check(UITree.FindByName(root, "viewport") != null, "find by name");
            Check(UITree.FindOfType<UIListBox>(root) != null, "find by type");

            var stack = new UIPanel(new UIStackLayout(UIOrientation.Vertical, 3f));
            for (int i = 0; i < 4; i++) stack.Add(new UILabel("row" + i) { Height = 10f });
            stack.Measure(new UISize(200f, 400f));
            Check(Math.Abs(stack.DesiredSize.Height - 49f) < 0.01f, "stack measure sums children + spacing");

            var grid = new UIGridLayout(2, 2, 0f);
            grid.Rows[0] = UITrack.Pixels(20f); grid.Rows[1] = UITrack.Star();
            grid.Columns[0] = UITrack.Pixels(30f); grid.Columns[1] = UITrack.Star();
            var gp = new UIPanel(grid);
            var a = new UILabel("a"); UIGridLayout.SetCell(a, 1, 1);
            gp.Add(a);
            gp.Measure(new UISize(100f, 100f));
            gp.Arrange(new UIRect(0, 0, 100f, 100f));
            Check(Math.Abs(a.Bounds.X - 30f) < 0.01f && Math.Abs(a.Bounds.Y - 20f) < 0.01f, "grid cell placement");

            Console.WriteLine("-- hit test / events --");
            var target = new UIButton("OK") { Name = "hit" };
            target.Focusable = true;
            var panel = new UIPanel(new UIAbsoluteLayout());
            UIAbsoluteLayout.SetPosition(target, 50f, 50f);
            target.Width = 100f; target.Height = 30f;
            panel.Add(target);
            panel.Measure(new UISize(300f, 200f));
            panel.Arrange(new UIRect(0, 0, 300f, 200f));
            Check(panel.HitTest(new UIPoint(60f, 60f)) == target, "hit inside");
            Check(panel.HitTest(new UIPoint(10f, 10f)) == panel, "hit falls through to parent");

            int clicks = 0;
            target.Clicked += () => clicks++;
            var router = new UIInputRouter(panel, host);
            router.KeyDown(new UIKeyEventArgs { Key = UIKey.Tab });
            Check(router.Focus.Focused == target, "tab focuses control");
            router.PointerDown(new UIPointerEventArgs { Position = new UIPoint(60f, 60f), PointerId = 1, Button = 1 });
            router.PointerUp(new UIPointerEventArgs { Position = new UIPoint(60f, 60f), PointerId = 1, Button = 1 });
            Check(clicks == 1, "click routed once");
            router.TextInput(new UITextEventArgs { Text = "x" });
            router.KeyDown(new UIKeyEventArgs { Key = UIKey.A, Control = true });

            Console.WriteLine("-- text / animation / render --");
            var tl = new UITextLayout();
            Check(tl.MeasureWidth("ABCDE", 7f) > 0f, "text measure");
            Check(tl.Layout("abcdefghij", 36f, 7f, UITextWrapping.Wrap).Count >= 2, "text wrap");
            Check(UIBitmapFont.Instance.Glyph('Z').Length == 7, "glyph table");
            float animated = -1f;
            var anim = new UIAnimator();
            anim.Start(0f, 100f, 1.0, v => animated = v, UIEaseKind.Linear);
            anim.Tick(0.5);
            Check(Math.Abs(animated - 50f) < 0.01f, "linear animation midpoint");
            Check(UIEasing.Evaluate(UIEaseKind.QuadIn, 0.5f) < 0.5f, "easing curve");

            var list = new UIRenderList();
            list.PushClip(new UIRect(0, 0, 10f, 10f));
            list.FillRect(new UIRect(2f, 2f, 4f, 4f), UIColor.FromRgb(255, 0, 0));
            list.PopClip();
            var backend = new UISoftwareBackend { ClearColor = UIColor.Black };
            backend.Begin(new UISize(10f, 10f));
            backend.Execute(list);
            Check(backend.PixelsWritten == 16, "software raster clip + fill (16 px)");
            Check(backend.Pixels[((3 * 10 + 3) * 4)] == 255, "red channel written");
            Check(backend.ToPpm().Length == 10 * 10 * 3 + ("P6\n10 10\n255\n").Length, "ppm export");

            var dispatcher = new UIDispatcher();
            int posted = 0;
            dispatcher.Post(() => posted++);
            dispatcher.PostDelayed(0.2, () => posted += 10);
            dispatcher.Tick(0.1);
            Check(posted == 1, "dispatcher immediate");
            dispatcher.Tick(0.2);
            Check(posted == 11, "dispatcher delayed");
        }
    }
}
