using System;
using System.Collections.Generic;
using YamaEditor.Workflow;
using YamaModel.Core;
using YamaUI.Controls;
using YamaUI.Core;
using YamaUI.Layout;
using YamaUI.Modeling;
using YamaUI.Platform;
using YamaUI.Rendering;

namespace YamaEditor.TuanConsole
{
    /// <summary>
    /// Yama Console —— 与 CLI 契约同一套命令 token 的**真实 UI 操作界面**。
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
        public static UIListBox LastEvidence { get; private set; }
        /// <summary>证据单行摘要（数据面）：可视面已拆成 Details 面板的分行列表。</summary>
        public static string LastEvidenceLine { get; private set; } = "";
        public static UIPanel LastEvidencePanel { get; private set; }
        public static UILabel LastPickLabel { get; private set; }
        public static int LastPickIndex { get; private set; } = -1;
        public static UIListBox LastOutliner { get; private set; }
        public static UIListBox LastDetails { get; private set; }
        public static string LastTransformMessage { get; private set; } = "";
        private static string _outlinerSignature = "";
        public static int LastOutlinerSelected { get; private set; }
        public static UIButton LastEvidenceToggle { get; private set; }
        public static UILabel LastSlotStatus { get; private set; }
        public static bool EvidenceVisible { get; private set; } = true;
        public static UIListBox LastActionList { get; private set; }
        public static UIButton LastCopyButton { get; private set; }
        public static UIButton LastResetViewButton { get; private set; }
        public static UICommandRegistry LastCommands { get; private set; }
        public static UI3DViewport LastViewport { get; private set; }
        public static UIMenuBar LastMenuBar { get; private set; }
        public static EditorWorkflow LastWorkflow { get; private set; }
        public static string LastTokenScheme { get; private set; } = "";
        public static UITheme LastTheme { get; private set; }
        public static UIControl LastRoot { get; private set; }
        public static UIPanel LastLeftPanel { get; private set; }
        public static Dictionary<string, UIButton> LastButtons { get; private set; }
        public static string LastFrameJson { get; private set; } = "";
        public static bool LastFrameChanged { get; private set; }
        public static string LastResultJson { get; private set; } = "";
        public static IList<string> LastHistory { get; private set; } = new List<string>();
        public static string LastCompletion { get; private set; } = "";

        private static UIApp _app;
        private static IUIWindowHost _host;
        private static int _frames = 60;
        private static int _historyCursor;

        public static void Attach(UIApp app, IUIWindowHost host)
        {
            _app = app;
            _host = host;
        }

        /// <summary>
        /// r37：原地重套令牌层。所有控件共享同一个 UITheme 引用，改字段即整树生效；
        /// 显式设过的 root.Background 与视口渲染器色板也一并同步，避免"界面暗了视口没暗"。
        /// 不重建控件树、不碰业务状态，录像双跑仍由 Build() 的干净会话保证。
        /// </summary>
        public static void ApplyTheme(bool dark)
        {
            var theme = LastTheme;
            if (theme == null) return;
            WebDesignTokens.Apply(theme, dark);
            LastTokenScheme = theme.Name;
            var layer = dark ? WebDesignTokens.Dark : WebDesignTokens.Light;
            if (LastRoot != null) LastRoot.Background = theme.Background;
            var vp = LastViewport;
            if (vp != null)
            {
                vp.Renderer.TokenLayer = layer;
                vp.Renderer.ModelColor = theme.Accent;
                vp.Renderer.LineColor = WebDesignTokens.C(layer, "--ink-2");
                vp.InvalidateRender();
            }
        }

        public static UIElement Build(IUIWindowHost host)
        {
            // 每次 Build 都是一次干净会话：录像双跑必须产生逐帧相同的像素序列
            LastHistory = new List<string>();
            _historyCursor = 0;
            LastCompletion = "";
            LastFrameJson = "";
            LastFrameChanged = false;
            LastResultJson = "";
            LastEvidenceLine = "";
            LastPickIndex = -1;
            _outlinerSignature = "";
            LastOutlinerSelected = 0;
            LastTransformMessage = "";
            EvidenceVisible = true;
            _frames = 60;
            _app = null; _host = null;

            // 设计语言来自 Web 工作台 v3 的真实令牌层（暖纸/墨/橄榄/柠檬绿），
            // 不再是早期 YamaDark 冷蓝皮肤。尺寸/圆角/间距同时走 4px 刻度。
            var theme = WebDesignTokens.Theme();
            LastTokenScheme = theme.Name;
            LastTheme = theme;
            var commands = new UICommandRegistry();
            var workflow = new EditorWorkflow();
            LastWorkflow = workflow;
            var buttons = new Dictionary<string, UIButton>();
            var viewport = new UI3DViewport();
            var dispatcher = new ConsoleDispatcher(viewport);
            viewport.Mesh = dispatcher.Document.Active;
            viewport.Renderer.ModelColor = theme.Accent;
            viewport.Fit();

            var root = new UIPanel(new UIDockLayout()) { Name = "console-root", Theme = theme };
            root.Background = theme.Background;

            // 菜单先于输出列表构造：用延迟绑定让菜单项与 Clear 按钮共用同一段逻辑
            Action outputClear = null;

            // 建模命令接进同一个 UICommandRegistry：菜单 / 快捷键 / AI 管道共用入口
            UIModelCommands.Register(commands, dispatcher.Document, viewport,
                exportPath: "yama_console_model.stl",
                workspace: dispatcher.Workspace, pipeScript: ConsoleDispatcher.DefaultPipe);
            commands.Register("Console.ClearOutput", null, () => outputClear?.Invoke());
            commands.Register("Console.ParityReadContract", null,
                () => TuanConsoleShell.Execute("invoke --action read_contract"));
            commands.Register("Console.ParityHookGate", null,
                () => TuanConsoleShell.Execute("invoke --action hook_gate"));
            commands.Register("Console.ParityManifest", null,
                () => TuanConsoleShell.Execute("invoke --action codeoss_manifest"));
            // 菜单项统一经注册表执行，再刷新交互证据条（引擎 / 相机 / 模型三套可观察面）
            Action Run(string cmd) => () => { commands.TryExecute(cmd); RefreshEvidence(); };

            var menu = new UIMenuBar { Theme = theme, Height = WebDesignTokens.S7,
                HeightOfBar = WebDesignTokens.S7, Name = "menubar" };
            menu.AddItem(new UIMenuItem("Console", null));
            menu.Items[0].Children.Add(new UIMenuItem("Run capabilities", Run("Console.capabilities")));
            menu.Items[0].Children.Add(new UIMenuItem("Run snapshot", Run("Console.snapshot")));
            menu.Items[0].Children.Add(new UIMenuItem("Copy JSON", Run("Console.CopyJson")));
            menu.Items[0].Children.Add(new UIMenuItem("Clear output", Run("Console.ClearOutput")));

            menu.AddItem(new UIMenuItem("Engine", null));
            string[] modelCmds = { "Model.AddBox", "Model.AddCylinder", "Model.CutCylinder",
                                  "Model.RunPipe", "Model.Validate", "Model.ExportStl",
                                  "Viewport.Fit", "Console.ResetView" };
            string[] modelLabels = { "Add Box", "Add Cylinder", "Cut Cylinder", "Run Pipe",
                                    "Validate", "Export STL", "Fit view", "Reset view" };
            for (int i = 0; i < modelCmds.Length; i++)
                menu.Items[1].Children.Add(new UIMenuItem(modelLabels[i], Run(modelCmds[i])));

            menu.AddItem(new UIMenuItem("Contracts", null));
            menu.Items[2].Children.Add(new UIMenuItem("read_contract", Run("Console.ParityReadContract")));
            menu.Items[2].Children.Add(new UIMenuItem("hook_gate", Run("Console.ParityHookGate")));
            menu.Items[2].Children.Add(new UIMenuItem("codeoss_manifest", Run("Console.ParityManifest")));
            menu.Items[2].Children.Add(new UIMenuItem("capabilities", Run("Console.capabilities")));

            // UE 编辑器惯例的第四组下拉：模式 / 布局 / 事务 / PIE / 显示标志
            menu.AddItem(new UIMenuItem("Workflow", null));
            string[] wfCmds = {
                "Workflow.ModeSelect", "Workflow.ModeMove", "Workflow.ModeRotate",
                "Workflow.LayoutDefault", "Workflow.LayoutModeling", "Workflow.LayoutConsole",
                "Workflow.Undo", "Workflow.Redo", "Workflow.PIE",
                "Workflow.ToggleGrid", "Workflow.ToggleAxes", "Workflow.ToggleWireframe",
                "Workflow.DeleteSelected", "Workflow.ToggleEvidence",
                "Workflow.SaveLayout", "Workflow.RestoreLayout",
                "Workflow.CycleShading", "Workflow.CycleMaterial", "Workflow.ToggleTheme" };
            string[] wfLabels = {
                "Select (W)", "Move (E)", "Rotate (R)",
                "Layout: Default (1)", "Layout: Modeling (2)", "Layout: Console (3)",
                "Undo (Ctrl+Z)", "Redo (Ctrl+Y)", "PIE play/pause (Space)",
                "Toggle Grid (F2)", "Toggle Axes (F3)", "Toggle Wireframe (F4)",
                "Delete active (Del)", "Toggle Evidence (F5)",
                "Save Layout (F6)", "Restore Layout (F7)",
                "Cycle Shading (F8)", "Cycle Material (F9)", "Toggle Theme (F10)" };
            for (int i = 0; i < wfCmds.Length; i++)
                menu.Items[3].Children.Add(new UIMenuItem(wfLabels[i], Run(wfCmds[i])));
            // 第五组：几何检视（点视口选中面，菜单/空白处清空）
            menu.AddItem(new UIMenuItem("Inspect", null));
            menu.Items[4].Children.Add(new UIMenuItem("Clear pick", Run("Viewport.ClearPick")));
            menu.Items[4].Children.Add(new UIMenuItem("Activate selected", Run("Outliner.SetActive")));
            menu.Items[4].Children.Add(new UIMenuItem("Delete selected parts", Run("Outliner.DeleteSelected")));
            // 第六组：变换工具（W/E/R 模式决定 G/H 的几何语义，J/K 为等比缩放）
            menu.AddItem(new UIMenuItem("Transform", null));
            string[] trCmds = { "Transform.Apply", "Transform.ApplyBack",
                                "Transform.ScaleUp", "Transform.ScaleDown" };
            string[] trLabels = { "Apply tool + (G)", "Apply tool - (H)",
                                  "Scale up (J)", "Scale down (K)" };
            for (int i = 0; i < trCmds.Length; i++)
                menu.Items[5].Children.Add(new UIMenuItem(trLabels[i], Run(trCmds[i])));
            UIDockLayout.SetDock(menu, UIDock.Top);
            root.Add(menu);

            // 13 个契约 token 动作按钮（点击 → 命令注册表 → dispatcher → 引擎）
            var toolbar = new UIPanel(new UIWrapLayout()) { Theme = theme, Height = WebDesignTokens.S9 * 2f };
            toolbar.Padding = new UIThickness(WebDesignTokens.S2, WebDesignTokens.SpTight, WebDesignTokens.S2, WebDesignTokens.SpTight);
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
            { Theme = theme, Height = WebDesignTokens.S8 };
            inputBar.Padding = new UIThickness(WebDesignTokens.S2, WebDesignTokens.SpTight, WebDesignTokens.S2, WebDesignTokens.SpTight);
            var input = new UITextBox("capabilities")
            {
                Theme = theme, Width = 520f, Placeholder = "<token> [--frames N | --tick N | --action A]",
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
            { Theme = theme, Height = WebDesignTokens.S7 };
            statusBar.Padding = new UIThickness(WebDesignTokens.S2, WebDesignTokens.SpHair, WebDesignTokens.S2, WebDesignTokens.SpHair);
            var status = new UILabel("ready") { Theme = theme };
            // 状态栏只留三段紧凑摘要；长证据串收进右栏 Details 面板（r35）
            var slotStatus = new UILabel("layout slot: none") { Theme = theme };
            var envStatus = new UILabel(CredentialStatus()) { Theme = theme };
            statusBar.Add(status); statusBar.Add(slotStatus); statusBar.Add(envStatus);
            LastSlotStatus = slotStatus;
            UIDockLayout.SetDock(statusBar, UIDock.Bottom);
            root.Add(statusBar);

            var left = new UIPanel { Theme = theme, Width = workflow.LeftWidth };
            LastLeftPanel = left;
            left.Padding = new UIThickness(WebDesignTokens.S2);
            left.Add(new UILabel("Console tokens (13)") { Theme = theme, Bold = true });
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
            left.Add(new UILabel("Enter run | Up/Down history") { Theme = theme });
            left.Add(new UILabel("F1 complete | Esc clear") { Theme = theme });
            left.Add(new UILabel("Viewport: drag orbit / Shift pan") { Theme = theme });
            left.Add(new UILabel("wheel zoom / F reset") { Theme = theme });
            left.Add(new UILabel("F8 shading / F9 material") { Theme = theme });
            left.Add(new UILabel("F10 light / dark tokens") { Theme = theme });
            left.Add(new UILabel("W/E/R tool | G/H apply | J/K scale") { Theme = theme });
            var resetView = new UIButton("Reset view") { Theme = theme, Width = 160f };
            left.Add(resetView);
            left.Add(new UILabel("3D viewport: YamaUI/UI3DViewport") { Theme = theme });
            UIDockLayout.SetDock(left, UIDock.Left);
            root.Add(left);

            var right = new UIPanel { Theme = theme, Width = WebDesignTokens.DockW };
            right.Padding = new UIThickness(WebDesignTokens.S2);
            // r39：World Outliner——零件级大纲，直接读 UIModelDocument.Parts，
            // Ctrl/⌘+点击多选可批量删除；选中项即激活件，视口与检视器跟着走。
            right.Add(new UILabel("World Outliner") { Theme = theme, Bold = true });
            var outliner = new UIListBox { Theme = theme, Height = 140f, Name = "outliner",
                ItemHeight = 20f, AllowMultiSelect = true };
            right.Add(outliner);
            right.Add(new UILabel("Ctrl+click multi-select | Del removes active") { Theme = theme });
            LastOutliner = outliner;
            // 点选/多选统一走命令注册表，与菜单、快捷键、Agent 管道同源
            outliner.SelectionChanged += idx => { commands.TryExecute("Outliner.SetActive"); RefreshEvidence(); };
            right.Add(new UILabel("Engine output") { Theme = theme, Bold = true });
            var output = new UIListBox { Theme = theme, Height = 140f, Name = "output", ItemHeight = 20f };
            right.Add(output);
            right.Add(new UILabel("read_only=true | fail-closed") { Theme = theme });

            // r40：Details 面板（UE 惯例的选中对象属性面）。r38 的拾取行保留在上方，
            // 下面 4 行直读激活件的 Name / TriangleCount / Volume / Bounds.Center 与当前工具。
            right.Add(new UILabel("Geometry inspector") { Theme = theme, Bold = true });
            var pickLabel = new UILabel("pick=none") { Theme = theme };
            right.Add(pickLabel);
            LastPickLabel = pickLabel;
            var details = new UIListBox { Theme = theme, Height = 64f,
                Name = "details", ItemHeight = 16f };
            right.Add(details);
            LastDetails = details;

            // r35：证据条不再挤在状态栏，改成分行 Details 面板，可 F5 折叠。
            // 每行一个可观察面，避免长串把状态栏压成不可读的一坨。
            var evidencePanel = new UIPanel { Theme = theme };
            evidencePanel.Padding = new UIThickness(WebDesignTokens.S2);
            evidencePanel.Add(new UILabel("Evidence details") { Theme = theme, Bold = true });
            var evidenceToggle = new UIButton("Hide evidence (F5)") { Theme = theme, Width = 200f };
            evidencePanel.Add(evidenceToggle);
            // 12 行 × 16px 行距：面板高度不变也能完整显示，不再靠滚动条藏证据。
            var evidence = new UIListBox { Theme = theme, Height = 216f,
                Name = "evidence", ItemHeight = 16f };
            evidencePanel.Add(evidence);
            right.Add(evidencePanel);
            LastEvidencePanel = evidencePanel;
            LastEvidenceToggle = evidenceToggle;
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
            // 与 UI3DViewport.OnKey 的 F 复位同一组常量，按钮/快捷键两条路径结果一致
            commands.Register("Console.ResetView", null, () =>
            {
                viewport.Camera.Yaw = 0.7; viewport.Camera.Pitch = 0.45;
                viewport.Camera.Distance = 8.0; viewport.Camera.Target = YMVector3.Zero;
                viewport.InvalidateRender();
                status.Text = "view reset | " + ConsoleCameraGate.Capture(viewport).Describe();
            });

            // ── r38：点选三角面 → 几何检视器 / 状态栏 / 证据面 ──
            Action<int> showPick = idx =>
            {
                LastPickIndex = idx;
                string text = DescribePick(idx);
                if (LastPickLabel != null) LastPickLabel.Text = text;
                status.Text = (idx < 0 ? "pick cleared" : "pick=#" + idx) + " | " + workflow.Describe();
                Log(output, "pick: " + text);
                RefreshEvidence();
            };
            viewport.SelectionChanged = showPick;
            commands.Register("Viewport.ClearPick", null, () =>
            {
                viewport.Renderer.SelectedTriangle = -1;
                viewport.InvalidateRender();
                showPick(-1);
            });

            // ── UE 风格工作流：快捷键 / 菜单 / 状态栏共用同一批命令 ──
            Action syncMesh = () =>
            {
                viewport.Mesh = dispatcher.Document.Active;
                viewport.Fit();
                viewport.InvalidateRender();
            };
            Action applyFlags = () =>
            {
                viewport.Renderer.ShowGrid = workflow.Grid;
                viewport.Renderer.ShowAxes = workflow.Axes;
                viewport.Renderer.Wireframe = workflow.Wireframe;
                // Shading 是权威档位；Shaded 作为总填充开关，false 时强制回调试线框档。
                // 不再用旧的 Shaded 代理 setter，否则 F8 切档会被 applyFlags 打回 Lit。
                viewport.Renderer.ShadingMode = workflow.Shaded
                    ? (YMShadingMode)workflow.Shading : YMShadingMode.Wireframe;
                viewport.Renderer.MaterialIndex = workflow.Material;
                viewport.InvalidateRender();
            };
            Action applyLayout = () =>
            {
                left.Width = workflow.LeftWidth;
                left.InvalidateMeasure();
                root.InvalidateMeasure();
            };
            Action showWf = () =>
            {
                status.Text = workflow.Describe();
                slotStatus.Text = "layout slot: " + (workflow.HasLayoutSlot ? "saved" : "none");
                Log(output, "workflow: " + workflow.Describe());
                RefreshEvidence();
            };
            commands.Register("Workflow.ModeSelect", new UIKeyEventArgs { Key = UIKey.W },
                () => { workflow.SetMode(0); showWf(); });
            commands.Register("Workflow.ModeMove", new UIKeyEventArgs { Key = UIKey.E },
                () => { workflow.SetMode(1); showWf(); });
            commands.Register("Workflow.ModeRotate", new UIKeyEventArgs { Key = UIKey.R },
                () => { workflow.SetMode(2); showWf(); });
            commands.Register("Workflow.LayoutDefault", new UIKeyEventArgs { Key = UIKey.D1 },
                () => { workflow.SetLayout(0); applyLayout(); showWf(); });
            commands.Register("Workflow.LayoutModeling", new UIKeyEventArgs { Key = UIKey.D2 },
                () => { workflow.SetLayout(1); applyLayout(); showWf(); });
            commands.Register("Workflow.LayoutConsole", new UIKeyEventArgs { Key = UIKey.D3 },
                () => { workflow.SetLayout(2); applyLayout(); showWf(); });
            commands.Register("Workflow.Undo", new UIKeyEventArgs { Key = UIKey.Z, Control = true },
                () => { status.Text = "undo=" + workflow.Undo(dispatcher.Document); syncMesh(); showWf(); });
            commands.Register("Workflow.Redo", new UIKeyEventArgs { Key = UIKey.Y, Control = true },
                () => { status.Text = "redo=" + workflow.Redo(dispatcher.Document); syncMesh(); showWf(); });
            commands.Register("Workflow.PIE", new UIKeyEventArgs { Key = UIKey.Space },
                () => { workflow.Playing = !workflow.Playing; if (workflow.Playing) workflow.PlayTicks++; showWf(); });
            commands.Register("Workflow.ToggleGrid", new UIKeyEventArgs { Key = UIKey.F2 },
                () => { workflow.Grid = !workflow.Grid; applyFlags(); showWf(); });
            commands.Register("Workflow.ToggleAxes", new UIKeyEventArgs { Key = UIKey.F3 },
                () => { workflow.Axes = !workflow.Axes; applyFlags(); showWf(); });
            commands.Register("Workflow.ToggleWireframe", new UIKeyEventArgs { Key = UIKey.F4 },
                () => { workflow.Wireframe = !workflow.Wireframe; applyFlags(); showWf(); });
            commands.Register("Workflow.DeleteSelected", new UIKeyEventArgs { Key = UIKey.Delete },
                () =>
                {
                    var doc = dispatcher.Document;
                    if (doc.Parts.Count == 0) { status.Text = "delete: empty document"; return; }
                    workflow.Commit(doc);
                    doc.Parts.RemoveAt(Math.Max(0, Math.Min(doc.ActiveIndex, doc.Parts.Count - 1)));
                    doc.ActiveIndex = Math.Max(0, Math.Min(doc.ActiveIndex, doc.Parts.Count - 1));
                    syncMesh(); showWf();
                });
            // ── r39：零件级大纲（World Outliner）→ 激活件 / 批量删除 ──
            commands.Register("Outliner.SetActive", null, () =>
            {
                var box = LastOutliner;
                var doc = dispatcher.Document;
                // 多选状态下只记选中数，不偷偷改激活件（UE 惯例）
                if (box == null || box.SelectedCount != 1) { RefreshEvidence(); return; }
                int idx = box.SelectedIndex;
                if (idx < 0 || idx >= doc.Parts.Count || idx == doc.ActiveIndex) { RefreshEvidence(); return; }
                doc.ActiveIndex = idx;
                syncMesh();
                // 换了网格，原三角面索引失效：清空拾取并同步检视器
                viewport.Renderer.SelectedTriangle = -1;
                LastPickIndex = -1;
                if (LastPickLabel != null) LastPickLabel.Text = "pick=none";
                status.Text = "active=[" + idx + "] " + doc.Active.Name + " | " + workflow.Describe();
                Log(output, "outliner: active=[" + idx + "] " + doc.Active.Name);
                RefreshEvidence();
            });
            commands.Register("Outliner.DeleteSelected", null, () =>
            {
                var box = LastOutliner;
                var doc = dispatcher.Document;
                if (doc.Parts.Count == 0) { status.Text = "outliner: empty document"; return; }
                var picked = box == null ? new List<int>() : new List<int>(box.SelectedIndices);
                // 无选中时退化到激活件，与 Workflow.DeleteSelected 语义一致
                if (picked.Count == 0)
                    picked.Add(Math.Max(0, Math.Min(doc.ActiveIndex, doc.Parts.Count - 1)));
                picked.Sort();
                workflow.Commit(doc);   // 事务快照：Ctrl+Z 可整体恢复
                var names = new List<string>();
                for (int i = picked.Count - 1; i >= 0; i--)
                {
                    int k = picked[i];
                    if (k < 0 || k >= doc.Parts.Count) continue;
                    names.Add(doc.Parts[k].Name ?? "part");
                    doc.Parts.RemoveAt(k);
                }
                doc.ActiveIndex = Math.Max(0, Math.Min(doc.ActiveIndex, doc.Parts.Count - 1));
                syncMesh();
                viewport.Renderer.SelectedTriangle = -1;
                LastPickIndex = -1;
                if (LastPickLabel != null) LastPickLabel.Text = "pick=none";
                status.Text = "outliner: removed " + names.Count + " part(s) | " + workflow.Describe();
                Log(output, "outliner: removed " + string.Join(",", names));
                RefreshEvidence();
            });

            // ── r40：变换工具。W/E/R 模式真参与几何求值，不是只改状态串 ──
            Action<bool, int, string> doTransform = (useMode, dir, label) =>
            {
                var doc = dispatcher.Document;
                if (useMode && workflow.Mode == EditorMode.Select)
                {
                    status.Text = "transform: no tool in Select mode (W/E/R)";
                    Log(output, "transform: fail-closed (Select mode)");
                    LastTransformMessage = "fail-closed";
                    RefreshEvidence();
                    return;
                }
                workflow.Commit(doc);   // 事务快照：Ctrl+Z 可整体恢复顶点坐标
                bool ok = useMode ? workflow.TransformActive(doc, dir) : workflow.ScaleActive(doc, dir);
                if (!ok) { status.Text = "transform: empty document"; RefreshEvidence(); return; }
                // 网格实例已替换：不 Fit（保住相机取证基线），只换引用并重录命令流
                viewport.Mesh = doc.Active;
                viewport.InvalidateRender();
                var snap = ConsoleTransformGate.Capture(doc, workflow);
                LastTransformMessage = label + "/" + workflow.ToolName + " sig=" + snap.Signature;
                status.Text = label + " " + workflow.ToolName + " | " + snap.Describe();
                Log(output, "transform: " + LastTransformMessage);
                RefreshEvidence();
            };
            commands.Register("Transform.Apply", new UIKeyEventArgs { Key = UIKey.G },
                () => doTransform(true, 1, "apply+"));
            commands.Register("Transform.ApplyBack", new UIKeyEventArgs { Key = UIKey.H },
                () => doTransform(true, -1, "apply-"));
            commands.Register("Transform.ScaleUp", new UIKeyEventArgs { Key = UIKey.J },
                () => doTransform(false, 1, "scale+"));
            commands.Register("Transform.ScaleDown", new UIKeyEventArgs { Key = UIKey.K },
                () => doTransform(false, -1, "scale-"));

            // r35：证据详情折叠 / 布局记忆槽，全部走同一注册表，菜单与快捷键同源
            commands.Register("Workflow.ToggleEvidence", new UIKeyEventArgs { Key = UIKey.F5 },
                () =>
                {
                    EvidenceVisible = !EvidenceVisible;
                    evidencePanel.Visibility = EvidenceVisible ? UIVisibility.Visible : UIVisibility.Collapsed;
                    evidenceToggle.Text = EvidenceVisible ? "Hide evidence (F5)" : "Show evidence (F5)";
                    status.Text = "evidence=" + (EvidenceVisible ? "shown" : "hidden") + " | " + workflow.Describe();
                    RefreshEvidence();
                });
            commands.Register("Workflow.SaveLayout", new UIKeyEventArgs { Key = UIKey.F6 },
                () =>
                {
                    workflow.SaveLayout();
                    slotStatus.Text = "layout slot: saved";
                    status.Text = "layout saved | " + workflow.Describe();
                    RefreshEvidence();
                });
            // r36：视口显示档位 / 材质预设循环，命令 → 共享工作流 → 真实渲染器
            commands.Register("Workflow.CycleShading", new UIKeyEventArgs { Key = UIKey.F8 },
                () =>
                {
                    string name = workflow.CycleShading();
                    applyFlags();
                    status.Text = "shading=" + name + " | " + workflow.Describe();
                    Log(output, "viewport shading: " + name);
                    RefreshEvidence();
                });
            commands.Register("Workflow.CycleMaterial", new UIKeyEventArgs { Key = UIKey.F9 },
                () =>
                {
                    string name = workflow.CycleMaterial();
                    applyFlags();
                    status.Text = "material=" + name + " | " + workflow.Describe();
                    Log(output, "viewport material: " + name);
                    RefreshEvidence();
                });
            commands.Register("Workflow.ToggleTheme", new UIKeyEventArgs { Key = UIKey.F10 },
                () =>
                {
                    string name = workflow.ToggleTheme();
                    ApplyTheme(workflow.Dark);
                    status.Text = "theme=" + name + " | " + workflow.Describe();
                    Log(output, "design tokens: " + name);
                    RefreshEvidence();
                });
            commands.Register("Workflow.RestoreLayout", new UIKeyEventArgs { Key = UIKey.F7 },
                () =>
                {
                    bool ok = workflow.RestoreLayout();
                    // 令牌层也是被保存的视图状态：恢复时一并重套，
                    // 否则 wf.Dark 变了而渲染器/主题实例还停在另一套色板上。
                    if (ok) { applyLayout(); applyFlags(); ApplyTheme(workflow.Dark); }
                    slotStatus.Text = "layout slot: " + (workflow.HasLayoutSlot ? "saved" : "none");
                    status.Text = "layout " + (ok ? "restored" : "restore: no slot") + " | " + workflow.Describe();
                    RefreshEvidence();
                });
            applyFlags();

            run.Command += () => commands.TryExecute("Console.RunInput");
            copy.Command += () => commands.TryExecute("Console.CopyJson");
            resetView.Command += () => commands.TryExecute("Console.ResetView");
            evidenceToggle.Command += () => commands.TryExecute("Workflow.ToggleEvidence");
            outputClear = () => { output.ClearItems(); status.Text = "output cleared"; };
            clear.Command += () => outputClear();
            input.TextChanged += t => tokenLabel.Text = "tok: [" + string.Join(" ", (t ?? "").Split(' ')) + "]";
            // Enter 由 UITextBox 自身消费并通过 Submitted 事件提交，命令流仍走注册表
            input.Submitted += t => commands.TryExecute("Console.RunInput");
            // 输出日志里点击历史命令行即回填，不触发执行
            output.SelectionChanged += idx =>
            {
                if (idx < 0 || idx >= output.Count) return;
                string line = output.Items[idx];
                if (line.StartsWith("$ yama ", StringComparison.Ordinal))
                    input.Text = line.Substring("$ yama ".Length);
            };
            root.AddHandler("KeyDown", (s, e) =>
            {
                var k = e as UIKeyEventArgs;
                if (k == null) return;
                // 注册表快捷键此前只登记不分发（UIModelCommands 的 Ctrl+B/Ctrl+D/Ctrl+S/F
                // 与全部 Workflow 快捷键都靠这里真正生效）。结构性建模快捷键先记事务。
                if (k.Control && (k.Key == UIKey.B || k.Key == UIKey.D))
                    workflow.Commit(dispatcher.Document);
                if (commands.TryExecute(k)) { k.Handled = true; RefreshEvidence(); return; }
                switch (k.Key)
                {
                    case UIKey.Escape:
                        input.Text = ""; k.Handled = true; break;
                    case UIKey.Up:
                        input.Text = Recall(true); input.CaretIndex = input.Text.Length; k.Handled = true; break;
                    case UIKey.Down:
                        input.Text = Recall(false); input.CaretIndex = input.Text.Length; k.Handled = true; break;
                    case UIKey.F1:
                        input.Text = Complete(input.Text); input.CaretIndex = input.Text.Length; k.Handled = true; break;
                }
            });

            Log(output, "Yama Console ready | " + TuanTokenLexer.Subcommands.Length + " tokens | " + dispatcher.GetType().Name);
            status.Text = "ready | " + workflow.Describe() + " | viewport=" + viewport.GetType().Name;

            LastDispatcher = dispatcher;
            LastOutput = output;
            LastInput = input;
            LastStatus = status;
            LastTokenStatus = tokenLabel;
            LastEvidence = evidence;
            LastActionList = actions;
            LastCopyButton = copy;
            LastResetViewButton = resetView;
            LastCommands = commands;
            LastViewport = viewport;
            LastMenuBar = menu;
            LastButtons = buttons;
            LastRoot = root;
            ApplyTheme(false);   // 初始浅色层也走同一套同步入口，不留隐式默认值
            SyncOutliner();      // 首帧就列出真实零件，不等第一次交互
            return root;
        }

        /// <summary>Up/Down 回溯命令历史；到头保持边界，不循环。</summary>
        private static string Recall(bool backward)
        {
            var h = LastHistory;
            if (h.Count == 0) return LastInput == null ? "" : LastInput.Text;
            if (backward) _historyCursor = Math.Max(0, _historyCursor - 1);
            else _historyCursor = Math.Min(h.Count, _historyCursor + 1);
            return _historyCursor >= h.Count ? "" : h[_historyCursor];
        }

        /// <summary>
        /// F1 补全：以当前输入的最后一个 token 为前缀，在 13 个契约子命令、
        /// 7 个 bridge action 与 4 个长选项里找候选，返回最长公共前缀。
        /// 候选为空则原样返回并清空提示，不猜意图。
        /// </summary>
        private static string Complete(string text)
        {
            string t = text ?? "";
            int cut = t.LastIndexOf(' ');
            string head = cut < 0 ? "" : t.Substring(0, cut + 1);
            string prefix = cut < 0 ? t : t.Substring(cut + 1);
            var words = new List<string>();
            foreach (var x in TuanTokenLexer.Subcommands) words.Add(x);
            foreach (var x in TuanTokenLexer.Actions) words.Add(x);
            words.Add("--frames"); words.Add("--tick"); words.Add("--action"); words.Add("--params");
            var hits = new List<string>();
            foreach (var w in words)
                if (prefix.Length > 0 && w.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) hits.Add(w);
            if (hits.Count == 0) { LastCompletion = ""; return t; }
            string common = hits[0];
            foreach (var w in hits)
            {
                int n = 0;
                while (n < common.Length && n < w.Length &&
                       char.ToLowerInvariant(common[n]) == char.ToLowerInvariant(w[n])) n++;
                common = common.Substring(0, n);
            }
            LastCompletion = string.Join("|", hits);
            return head + common;
        }

        private static void Record(string line)
        {
            string t = (line ?? "").Trim();
            if (t.Length == 0) return;
            if (LastHistory.Count > 0 && LastHistory[LastHistory.Count - 1] == t) { _historyCursor = LastHistory.Count; return; }
            LastHistory.Add(t);
            if (LastHistory.Count > 64) LastHistory.RemoveAt(0);
            _historyCursor = LastHistory.Count;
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
            // 与 CLI 契约同口径：只读 / fail-closed，绝不显示凭证明文
            string root = Environment.GetEnvironmentVariable("YAMA_REPO_ROOT");
            string tok = Environment.GetEnvironmentVariable("YAMA_TOKEN");
            return "token: env=" + (string.IsNullOrEmpty(tok) ? "absent" : "present") +
                   " root=" + (string.IsNullOrEmpty(root) ? "auto" : "env") + " | read_only";
        }

        public static ConsoleResult Execute(string line)
        {
            var stream = TuanTokenParser.Parse(line);
            Record(stream.Ok ? line : "");
            var result = LastDispatcher.Dispatch(stream);
            LastResultJson = result.ToJson();
            var outBox = LastOutput;
            if (outBox != null)
            {
                Log(outBox, "$ yama " + (line ?? ""));
                Log(outBox, (result.Ok ? "[ok] " : "[fail] ") + result.Command + " :: " + result.Detail);
                // 不渲染实测耗时：Stopwatch 毫秒会让录像双跑的像素哈希漂移
                // 展示层只留文件名：完整路径仍在 LastResultJson（Copy JSON）里，
                // 但界面日志不露出上游适配层目录名。
                Log(outBox, "  source=" + DisplaySource(result.Source));
                if (outBox.Count > 200) outBox.ClearItems();
                outBox.SelectedIndex = outBox.Count - 1;
            }
            if (LastStatus != null)
                LastStatus.Text = (result.Ok ? "ok" : "fail") + " | " + result.Command +
                                  " | tick=" + LastDispatcher.Pipeline.Tick +
                                  " | dispatch=" + LastDispatcher.DispatchCount;
            if (LastTokenStatus != null)
                LastTokenStatus.Text = "tok: [" + string.Join(" ", stream.Tokens) + "]";

            RefreshEvidence();
            return result;
        }

        /// <summary>
        /// 任何一次交互（token 执行 / 菜单命令 / 按钮）后录制一帧 UI 命令流并差分，
        /// 把引擎、相机、模型三套可观察面一并写进状态栏证据条。
        /// </summary>
        public static void RefreshEvidence()
        {
            if (_app == null || _host == null) return;
            var list = _app.RecordOnly(_host.ClientSize);
            string json = UIFrameReplay.Capture(list);
            if (LastFrameJson.Length > 0)
                LastFrameChanged = UIFrameReplay.Diff(LastFrameJson, json).Changed;
            LastFrameJson = json;
            // 数据面：完整单行摘要，供自检 / 报告 / 录像取证（不进界面可见串）
            // 可视面：每行一个可观察面，按 Details 面板宽度裁字避免越界绘制。
            var parts = new string[] {
                "frame_changed=" + LastFrameChanged,
                "ui_commands=" + list.Count,
                "dispatch=" + LastDispatcher.DispatchCount,
                "tick=" + LastDispatcher.Pipeline.Tick,
                "cam=" + ConsoleCameraGate.Capture(LastViewport).Describe(),
                "model=" + ConsoleModelGate.Capture(LastDispatcher.Document, LastViewport).Describe(),
                "wf=" + (LastWorkflow == null ? "-" :
                    EditorWorkflow.ModeNames[(int)LastWorkflow.Mode] + "/" +
                    EditorWorkflow.LayoutNames[LastWorkflow.Layout] + "/" + LastWorkflow.UndoDepth),
                "layout_slot=" + (LastWorkflow != null && LastWorkflow.HasLayoutSlot ? "saved" : "none"),
                "shading=" + (LastWorkflow == null ? "-" :
                    EditorWorkflow.ShadingModeNames[LastWorkflow.Shading] + "/" +
                    EditorWorkflow.MaterialNames[LastWorkflow.Material]),
                "theme=" + (LastWorkflow == null ? "-" :
                    EditorWorkflow.ThemeSchemeNames[LastWorkflow.Dark ? 1 : 0]),
                "pick=" + (LastViewport == null ? "-" : LastViewport.SelectedTriangle),
                "outliner=" + (LastOutliner == null ? "-" :
                    LastOutliner.SelectedCount + "/" + LastDispatcher.Document.Parts.Count +
                    " active=" + LastDispatcher.Document.ActiveIndex),
                "transform=" + (LastTransformMessage.Length == 0 ? "none" : LastTransformMessage)
            };
            LastEvidenceLine = string.Join(" | ", parts);
            if (LastEvidence != null)
            {
                LastEvidence.ClearItems();
                foreach (var p in parts)
                    LastEvidence.AddItem(p.Length > 44 ? p.Substring(0, 44) : p);
            }
            if (LastSlotStatus != null)
                LastSlotStatus.Text = "layout slot: " +
                    (LastWorkflow != null && LastWorkflow.HasLayoutSlot ? "saved" : "none");
            SyncOutliner();
            SyncDetails();
        }

        /// <summary>
        /// r40：Details 面板直读激活件的 Name / TriangleCount / Volume / Bounds.Center
        /// 与当前变换工具，4 行固定，InvariantCulture 格式化保证三端口径一致。
        /// </summary>
        public static void SyncDetails()
        {
            var box = LastDetails;
            var doc = LastDispatcher == null ? null : LastDispatcher.Document;
            var wf = LastWorkflow;
            if (box == null || doc == null || wf == null) return;
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            var m = doc.Active;
            var c = m == null ? new YMVector3() : m.Bounds().Center;
            box.ClearItems();
            box.AddItem("part=[" + doc.ActiveIndex + "] " + (m == null ? "-" : (m.Name ?? "part")));
            box.AddItem("tris=" + (m == null ? 0 : m.TriangleCount) +
                        " vol=" + (m == null ? 0 : m.Volume()).ToString("F2", ci));
            box.AddItem("center=(" + c.X.ToString("F2", ci) + "," + c.Y.ToString("F2", ci) +
                        "," + c.Z.ToString("F2", ci) + ")");
            box.AddItem("tool=" + wf.ToolName + " | " +
                        (LastTransformMessage.Length == 0 ? "idle" : LastTransformMessage));
        }

        /// <summary>
        /// r39：Outliner 只在文档零件结构签名变化时重建，避免刷新证据时把用户的
        /// Ctrl+click 多选状态冲掉；静默恢复选中态不触发 SelectionChanged 递归。
        /// 行文本直接来自 UIModelDocument.Parts 的 Name 与 TriangleCount。
        /// </summary>
        public static void SyncOutliner()
        {
            var box = LastOutliner;
            var doc = LastDispatcher == null ? null : LastDispatcher.Document;
            if (box == null || doc == null) return;
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < doc.Parts.Count; i++)
            {
                var m = doc.Parts[i];
                sb.Append(i).Append(':').Append(m.Name ?? "").Append(':').Append(m.TriangleCount).Append(';');
            }
            string sig = sb.ToString();
            if (sig != _outlinerSignature)
            {
                _outlinerSignature = sig;
                box.ClearItems();
                for (int i = 0; i < doc.Parts.Count; i++)
                {
                    var m = doc.Parts[i];
                    box.AddItem("[" + i + "] " + (m.Name ?? "part") + "  tris=" + m.TriangleCount);
                }
                box.SetSelectedIndices(doc.Parts.Count == 0 ? new int[0] :
                    new int[] { Math.Max(0, Math.Min(doc.ActiveIndex, doc.Parts.Count - 1)) });
            }
            LastOutlinerSelected = box.SelectedCount;
        }

        /// <summary>
        /// r38：把选中的三角面索引换成底层几何内核的真实属性（法线/面积/中心），
        /// InvariantCulture 格式化保证三平台与录像双跑字节一致。
        /// </summary>
        public static string DescribePick(int idx)
        {
            var vp = LastViewport;
            var mesh = vp == null ? null : vp.Mesh;
            if (idx < 0 || mesh == null || idx >= mesh.Triangles.Count) return "pick=none";
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            var n = mesh.TriangleNormal(idx);
            var c = mesh.TriangleCenter(idx);
            return "pick=#" + idx +
                   " n=(" + n.X.ToString("F2", ci) + "," + n.Y.ToString("F2", ci) + "," + n.Z.ToString("F2", ci) + ")" +
                   " area=" + mesh.TriangleArea(idx).ToString("F2", ci) +
                   " c=(" + c.X.ToString("F2", ci) + "," + c.Y.ToString("F2", ci) + "," + c.Z.ToString("F2", ci) + ")";
        }

        /// <summary>日志可读面：契约路径只显示文件名；数据面仍是完整路径。</summary>
        private static string DisplaySource(string source)
        {
            if (string.IsNullOrEmpty(source)) return "-";
            int i = source.LastIndexOf('/');
            return i >= 0 ? source.Substring(i + 1) : source;
        }

        private static void Log(UIListBox box, string text)
        {
            if (box == null) return;
            if (text.Length > 150) text = text.Substring(0, 150);
            box.AddItem(text);
        }
    }
}
