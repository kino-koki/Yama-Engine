using System;
using System.Collections.Generic;
using YamaUI.Controls;
using YamaUI.Core;
using YamaUI.Layout;
using YamaUI.Modeling;
using YamaUI.Platform;
using YamaUI.Rendering;

namespace YamaEditor.TuanConsole
{
    /// <summary>
    /// Yama Console —— 与 Tuan CLI 同一套命令 token 的**真实 UI 操作界面**。
    /// 控件全部来自自研 YamaUI（零 NuGet / 零 XAML），事件走 UIInputRouter 路由，
    /// 动作经 UICommandRegistry 进入 ConsoleDispatcher，落到 Yama 底层引擎。
    /// </summary>
    public static class TuanConsoleShell
    {
        public static ConsoleDispatcher LastDispatcher { get; private set; }
        public static UIListBox LastOutput { get; private set; }
        public static UITextBox LastInput { get; private set; }
        public static UILabel LastStatus { get; private set; }
        public static UILabel LastTokenStatus { get; private set; }
        public static UILabel LastEvidence { get; private set; }
        public static UIListBox LastActionList { get; private set; }
        public static UIButton LastCopyButton { get; private set; }
        public static UICommandRegistry LastCommands { get; private set; }
        public static UI3DViewport LastViewport { get; private set; }
        public static Dictionary<string, UIButton> LastButtons { get; private set; }
        public static string LastFrameJson { get; private set; } = "";
        public static bool LastFrameChanged { get; private set; }
        public static string LastResultJson { get; private set; } = "";

        private static UIApp _app;
        private static IUIWindowHost _host;
        private static int _frames = 60;

        public static void Attach(UIApp app, IUIWindowHost host)
        {
            _app = app;
            _host = host;
        }

        public static UIElement Build(IUIWindowHost host)
        {
            var theme = UITheme.Dark();
            var commands = new UICommandRegistry();
            var buttons = new Dictionary<string, UIButton>();
            var viewport = new UI3DViewport();
            var dispatcher = new ConsoleDispatcher(viewport);
            viewport.Mesh = dispatcher.Document.Active;
            viewport.Renderer.ModelColor = theme.Accent;
            viewport.Fit();

            var root = new UIPanel(new UIDockLayout()) { Name = "console-root", Theme = theme };
            root.Background = theme.Background;

            var menu = new UIMenuBar { Theme = theme, Height = 26f };
            menu.AddItem(new UIMenuItem("Console"));
            menu.AddItem(new UIMenuItem("Engine"));
            menu.AddItem(new UIMenuItem("Tuan-CLI parity"));
            UIDockLayout.SetDock(menu, UIDock.Top);
            root.Add(menu);

            // 13 个 Tuan CLI token 动作按钮（点击 → 命令注册表 → dispatcher → 引擎）
            var toolbar = new UIPanel(new UIWrapLayout()) { Theme = theme, Height = 96f };
            toolbar.Padding = new UIThickness(8f, 6f, 8f, 6f);
            foreach (var tok in TuanTokenLexer.Subcommands)
            {
                var b = new UIButton(tok) { Theme = theme, Width = 116f };
                string captured = tok;
                b.Command += () => commands.TryExecute("Console." + captured);
                buttons[tok] = b;
                toolbar.Add(b);
            }
            UIDockLayout.SetDock(toolbar, UIDock.Top);
            root.Add(toolbar);

            var inputBar = new UIPanel(new UIStackLayout(UIOrientation.Horizontal, 8f))
            { Theme = theme, Height = 42f };
            inputBar.Padding = new UIThickness(8f, 6f, 8f, 6f);
            var input = new UITextBox("capabilities")
            {
                Theme = theme, Width = 520f, Placeholder = "tuan yama <token> [--frames N | --tick N | --action A]",
                ClipboardHost = host
            };
            var run = new UIButton("Run") { Theme = theme, Width = 80f, IsDefault = true };
            var clear = new UIButton("Clear") { Theme = theme, Width = 80f };
            var copy = new UIButton("Copy JSON") { Theme = theme, Width = 100f };
            var tokenLabel = new UILabel("tok: [capabilities]") { Theme = theme };
            inputBar.Add(input); inputBar.Add(run); inputBar.Add(clear); inputBar.Add(copy);
            inputBar.Add(tokenLabel);
            UIDockLayout.SetDock(inputBar, UIDock.Top);
            root.Add(inputBar);

            var statusBar = new UIPanel(new UIStackLayout(UIOrientation.Horizontal, 14f))
            { Theme = theme, Height = 26f };
            statusBar.Padding = new UIThickness(8f, 3f, 8f, 3f);
            var status = new UILabel("ready") { Theme = theme };
            var evidence = new UILabel("frame=none") { Theme = theme };
            var envStatus = new UILabel(CredentialStatus()) { Theme = theme };
            statusBar.Add(status); statusBar.Add(evidence); statusBar.Add(envStatus);
            UIDockLayout.SetDock(statusBar, UIDock.Bottom);
            root.Add(statusBar);

            var left = new UIPanel { Theme = theme, Width = 250f };
            left.Padding = new UIThickness(8f, 8f, 8f, 8f);
            left.Add(new UILabel("Tuan-CLI tokens (13)") { Theme = theme, Bold = true });
            var caps = new UIListBox { Theme = theme, Height = 300f, Name = "tokens" };
            foreach (var t in TuanTokenLexer.Subcommands) caps.AddItem(t);
            caps.SelectionChanged += idx =>
            {
                if (idx < 0 || idx >= TuanTokenLexer.Subcommands.Length) return;
                input.Text = TuanTokenLexer.Subcommands[idx];
            };
            left.Add(caps);
            left.Add(new UILabel("frames (smoke)") { Theme = theme });
            var slider = new UISlider { Theme = theme, Minimum = 1f, Maximum = 240f, Value = 60f };
            slider.ValueChanged += v => { _frames = (int)v; };
            left.Add(slider);
            left.Add(new UILabel("yama_bridge actions (7)") { Theme = theme, Bold = true });
            var actions = new UIListBox { Theme = theme, Height = 160f, Name = "actions", ItemHeight = 20f };
            foreach (var a in TuanTokenLexer.Actions) actions.AddItem(a);
            actions.SelectionChanged += idx =>
            {
                if (idx < 0 || idx >= TuanTokenLexer.Actions.Length) return;
                input.Text = "invoke --action " + TuanTokenLexer.Actions[idx];
            };
            left.Add(actions);
            left.Add(new UILabel("3D viewport: YamaUI/UI3DViewport") { Theme = theme });
            UIDockLayout.SetDock(left, UIDock.Left);
            root.Add(left);

            var right = new UIPanel { Theme = theme, Width = 420f };
            right.Padding = new UIThickness(8f, 8f, 8f, 8f);
            right.Add(new UILabel("Engine output") { Theme = theme, Bold = true });
            var output = new UIListBox { Theme = theme, Height = 420f, Name = "output", ItemHeight = 20f };
            right.Add(output);
            right.Add(new UILabel("read_only=true | fail-closed") { Theme = theme });
            UIDockLayout.SetDock(right, UIDock.Right);
            root.Add(right);

            viewport.Name = "viewport";
            UIDockLayout.SetDock(viewport, UIDock.Fill);
            root.Add(viewport);

            // 命令注册表：token → 真实 dispatch（与 EditorShell 同一套入口）
            foreach (var tok in TuanTokenLexer.Subcommands)
            {
                string captured = tok;
                commands.Register("Console." + captured, null,
                    () => Execute(CommandFor(captured)));
            }
            commands.Register("Console.RunInput", null, () => Execute(input.Text));
            commands.Register("Console.CopyJson", null,
                () => { if (host != null) host.SetClipboardText(LastResultJson); });

            run.Command += () => commands.TryExecute("Console.RunInput");
            copy.Command += () => commands.TryExecute("Console.CopyJson");
            clear.Command += () => { output.ClearItems(); status.Text = "output cleared"; };
            input.TextChanged += t => tokenLabel.Text = "tok: [" + string.Join(" ", (t ?? "").Split(' ')) + "]";
            // Enter 由 UITextBox 自身消费并通过 Submitted 事件提交，命令流仍走注册表
            input.Submitted += t => commands.TryExecute("Console.RunInput");
            root.AddHandler("KeyDown", (s, e) =>
            {
                var k = e as UIKeyEventArgs;
                if (k != null && k.Key == UIKey.Escape) { input.Text = ""; k.Handled = true; }
            });

            Log(output, "Yama Console ready | " + TuanTokenLexer.Subcommands.Length + " tokens | " + dispatcher.GetType().Name);
            status.Text = "ready | dispatcher=" + dispatcher.GetType().Name + " | viewport=" + viewport.GetType().Name;

            LastDispatcher = dispatcher;
            LastOutput = output;
            LastInput = input;
            LastStatus = status;
            LastTokenStatus = tokenLabel;
            LastEvidence = evidence;
            LastActionList = actions;
            LastCopyButton = copy;
            LastCommands = commands;
            LastViewport = viewport;
            LastButtons = buttons;
            return root;
        }

        /// <summary>按钮 → 命令串：smoke 取 slider 帧数；rollback 自动接上一次 snapshot 的 tick。</summary>
        private static string CommandFor(string token)
        {
            if (token == "smoke") return "smoke --frames " + _frames;
            if (token == "rollback")
            {
                long t = LastDispatcher == null ? -1 : LastDispatcher.LastSnapshotTick;
                return t >= 0 ? "rollback --tick " + t : "rollback";
            }
            return token;
        }

        private static string CredentialStatus()
        {
            // 与 Tuan CLI 同口径：只读 / fail-closed，绝不显示凭证明文
            string root = Environment.GetEnvironmentVariable("YAMA_REPO_ROOT");
            string tok = Environment.GetEnvironmentVariable("YAMA_TOKEN");
            return "token: env=" + (string.IsNullOrEmpty(tok) ? "absent" : "present") +
                   " root=" + (string.IsNullOrEmpty(root) ? "auto" : "env") + " | read_only";
        }

        public static ConsoleResult Execute(string line)
        {
            var stream = TuanTokenParser.Parse(line);
            var result = LastDispatcher.Dispatch(stream);
            LastResultJson = result.ToJson();
            var outBox = LastOutput;
            if (outBox != null)
            {
                Log(outBox, "$ tuan yama " + (line ?? ""));
                Log(outBox, (result.Ok ? "[ok] " : "[fail] ") + result.Command + " :: " + result.Detail);
                Log(outBox, "  source=" + result.Source + " elapsed=" + result.ElapsedMs + "ms");
                if (outBox.Count > 200) outBox.ClearItems();
                outBox.SelectedIndex = outBox.Count - 1;
            }
            if (LastStatus != null)
                LastStatus.Text = (result.Ok ? "ok" : "fail") + " | " + result.Command +
                                  " | " + result.ElapsedMs + "ms | tick=" + LastDispatcher.Pipeline.Tick +
                                  " | dispatch=" + LastDispatcher.DispatchCount;
            if (LastTokenStatus != null)
                LastTokenStatus.Text = "tok: [" + string.Join(" ", stream.Tokens) + "]";

            // 每次交互后录制一帧 UI 命令流并差分：证明界面状态真的随引擎动作变化
            if (_app != null && _host != null)
            {
                var list = _app.RecordOnly(_host.ClientSize);
                string json = UIFrameReplay.Capture(list);
                if (LastFrameJson.Length > 0)
                    LastFrameChanged = UIFrameReplay.Diff(LastFrameJson, json).Changed;
                LastFrameJson = json;
                if (LastEvidence != null)
                    LastEvidence.Text = "frame_changed=" + LastFrameChanged +
                                        " | ui_commands=" + list.Count +
                                        " | dispatch=" + LastDispatcher.DispatchCount +
                                        " | tick=" + LastDispatcher.Pipeline.Tick;
            }
            return result;
        }

        private static void Log(UIListBox box, string text)
        {
            if (box == null) return;
            if (text.Length > 150) text = text.Substring(0, 150);
            box.AddItem(text);
        }
    }
}
