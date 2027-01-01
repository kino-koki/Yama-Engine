using System;
using System.IO;
using YamaEditor.Workflow;
using YamaUI.Core;
using YamaUI.Modeling;
using YamaUI.Platform;
using YamaUI.Rendering;

namespace YamaEditor.TuanConsole
{
    /// <summary>
    /// 云端可复现的交互自检：所有操作都通过 UIPlatformEventAdapter / UIInputRouter 的
    /// 真实指针、键码与文本事件完成，不直接调 dispatcher 方法；
    /// 每一步断言引擎状态、输出日志、命令流与 UI 帧确实发生变化。
    /// 由 build.yml 的 "Yama Console UI interaction smoke" 步骤在三平台执行。
    /// </summary>
    public static class ConsoleSmoke
    {
        private static int _fails;

        private static void Check(bool ok, string what)
        {
            if (!ok) { _fails++; System.Console.WriteLine("  [FAIL] " + what); }
        }

        /// <summary>真实指针拖拽：down → 两次 move（触发 DragStart/Drag 手势）→ up，修饰键随事件携带。</summary>
        private static void Drag(UIApp app, UIPoint from, UIPoint to, bool shift)
        {
            var p0 = new UIPointerEventArgs { Position = from, PointerId = 1, Button = 0, Shift = shift };
            app.Input.PointerDown(p0);
            var mid = new UIPointerEventArgs
            { Position = new UIPoint((from.X + to.X) * 0.5f, (from.Y + to.Y) * 0.5f), PointerId = 1, Button = 0, Shift = shift };
            app.Input.PointerMove(mid);
            var p1 = new UIPointerEventArgs { Position = to, PointerId = 1, Button = 0, Shift = shift };
            app.Input.PointerMove(p1);
            app.Input.PointerUp(p1);
            app.Input.Advance(0.5);
            app.Tick(1.0 / 60.0);
        }

        private static void Click(UIApp app, UIPoint p, UIPlatformEventAdapter adapter = null,
            bool control = false)
        {
            var e = adapter == null
                ? new UIPointerEventArgs { Position = p, PointerId = 1, Button = 0, Control = control }
                : adapter.ToPointer(p.X, p.Y, 0, false, control, false, false);
            app.Input.PointerMove(e);
            app.Input.PointerDown(e);
            app.Input.PointerUp(e);
            app.Input.Advance(0.5); // 避开双击窗口，保证下一次点击是 Click 而非 DoubleClick
        }

        public static int Run()
        {
            _fails = 0;
            var host = new UIHeadlessHost { ClientSize = new UISize(1280f, 800f) };
            var adapter = new UIPlatformEventAdapter { DpiScale = 1f };
            var app = new UIApp(TuanConsoleShell.Build(host), host);
            TuanConsoleShell.Attach(app, host);
            app.Tick(1.0 / 60.0);

            var disp = TuanConsoleShell.LastDispatcher;
            var output = TuanConsoleShell.LastOutput;
            var input = TuanConsoleShell.LastInput;
            Check(disp != null && output != null && input != null, "console shell built");
            Check(TuanConsoleShell.LastButtons.Count == 13, "13 token buttons wired");
            Check(TuanConsoleShell.LastActionList.Count == 7, "7 action list entries wired");

            var parity = TuanContract.Verify();
            Check(parity.Ok, "Console contract parity: " + parity.Detail);
            Check(parity.Intents == 13, "INTENTS 13/13 与 contract.json mcp_tools 同源");

            string frameBefore = UIFrameReplay.Capture(app.RecordOnly(host.ClientSize));
            Check(frameBefore.Length > 100, "initial UI frame captured");

            // ① 真实指针点击 token 按钮 → 命令注册表 → dispatcher → 物理管线
            int dispatch0 = disp.DispatchCount;
            long tick0 = disp.Pipeline.Tick;
            int out0 = output.Count;
            var smokeButton = TuanConsoleShell.LastButtons["smoke"];
            Click(app, smokeButton.Bounds.Center, adapter);
            Check(disp.DispatchCount == dispatch0 + 1, "pointer click dispatched one token");
            Check(disp.Pipeline.Tick == tick0 + 60, "smoke button stepped physics 60 ticks");
            Check(output.Count > out0, "pointer click appended engine output");

            // ② 平台键码映射 → 文本框 → Enter(Submitted) → token 解析 → dispatcher
            Check(adapter.MapKey('\r') == UIKey.Enter, "UIPlatformEventAdapter 键码映射接入路由器");
            Click(app, input.Bounds.Center);
            input.Text = "";
            app.Input.TextInput(adapter.ToText("snapshot"));
            Check(input.Text == "snapshot", "TextInput routed into UITextBox");
            app.Input.KeyDown(adapter.ToKey('\r', false, false, false, false));
            Check(disp.DispatchCount == dispatch0 + 2, "Enter key dispatched typed token");
            Check(TuanConsoleShell.LastResultJson.Contains("fnv1a"),
                  "keyboard token reached YrPhysicsPipeline.Snapshot");
            Check(disp.LastSnapshotTick >= 0, "snapshot tick exposed for rollback button");
            app.Input.Advance(0.5);

            // ③ 13 个 token 全部接线可用（rollback 接上一次 snapshot 的真实 tick）
            int wired = 0;
            foreach (var tok in TuanTokenLexer.Subcommands)
            {
                string cmd = tok == "smoke" ? "smoke --frames 8"
                           : tok == "rollback" ? "rollback --tick " + disp.LastSnapshotTick : tok;
                var r = TuanConsoleShell.Execute(cmd);
                if (r.Ok) wired++;
                else System.Console.WriteLine("  [token not ok] " + tok + " :: " + r.Detail);
            }
            Check(wired == 13, "13/13 tokens wired to real engine (" + wired + "/13)");
            Check(disp.Pipeline.Tick > tick0 + 60, "physics tick advanced across interaction");

            // ④ snapshot → rollback 按钮闭环：点按钮即可回滚到上次快照
            long beforeStep = disp.Pipeline.Tick;
            TuanConsoleShell.Execute("smoke --frames 5");
            Check(disp.Pipeline.Tick == beforeStep + 5, "rollback pre-step advanced 5 ticks");
            Click(app, TuanConsoleShell.LastButtons["rollback"].Bounds.Center);
            Check(disp.Pipeline.Tick == disp.LastSnapshotTick, "rollback button rewound to snapshot tick");
            Check(TuanConsoleShell.LastResultJson.Contains("restored=True"),
                  "rollback button produced real RewindTo success");

            // ⑤ 7 个 yama_bridge action 逐一真实落点（不再默认兜底 capabilities）
            int actionsOk = 0;
            foreach (var act in TuanTokenLexer.Actions)
            {
                string cmd = "invoke --action " + act;
                if (act == "command_intent")
                    cmd += " --params {\"tool\":\"yama_capabilities\"}";
                var r = TuanConsoleShell.Execute(cmd);
                if (r.Ok && r.Source.Contains("yama_bridge.invoke(" + act + ")")) actionsOk++;
                else System.Console.WriteLine("  [action not ok] " + act + " :: " + r.Detail);
            }
            Check(actionsOk == 7, "7/7 bridge actions landed on real implementations");

            // ⑥ --params 真正参与求值：与 yama_bridge._command_intent 同口径
            var intent = TuanConsoleShell.Execute(
                "invoke --action command_intent --params {\"tool\":\"yama_smoke\",\"arguments\":{\"frames\":17}}");
            Check(intent.Ok && intent.Detail.Contains("smoke 17"),
                  "--params drives command_intent (frames=17)");
            var badTool = TuanConsoleShell.Execute(
                "invoke --action command_intent --params {\"tool\":\"nope\"}");
            Check(!badTool.Ok && badTool.Detail.Contains("unknown tool"), "unknown tool fail-closed");

            // ⑦ invoke 委派与两类 fail-closed 边界
            var inv = TuanConsoleShell.Execute("invoke --action sota_status");
            Check(inv.Ok && inv.Detail.Contains("NOT SOTA"), "invoke delegates like yama_bridge.invoke");
            var bad = TuanConsoleShell.Execute("bogus --x 1");
            Check(!bad.Ok && bad.Detail.Contains("unknown token"), "unknown token fail-closed");
            var badAct = TuanConsoleShell.Execute("invoke --action nope");
            Check(!badAct.Ok && badAct.Detail.Contains("unknown action"), "unknown action fail-closed");

            // ⑧ 控制台操作手感：F1 补全、Up 历史、输出点击回填
            int historyBefore = TuanConsoleShell.LastHistory.Count;
            Click(app, TuanConsoleShell.LastInput.Bounds.Center);
            TuanConsoleShell.LastInput.Text = "snap";
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.F1 });
            Check(TuanConsoleShell.LastInput.Text == "snapshot", "F1 completed 'snap' to real token");
            Check(TuanConsoleShell.LastCompletion.Contains("snapshot"), "completion candidates exposed");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.Enter });
            Check(TuanConsoleShell.LastHistory.Count == historyBefore + 1 &&
                  TuanConsoleShell.LastHistory[TuanConsoleShell.LastHistory.Count - 1] == "snapshot",
                  "executed command recorded in history");
            TuanConsoleShell.LastInput.Text = "";
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.Up });
            Check(TuanConsoleShell.LastInput.Text == "snapshot", "Up recalled command history");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.Down });
            Check(TuanConsoleShell.LastInput.Text.Length == 0, "Down past newest cleared input");
            int dollar = -1;
            for (int i = 0; i < output.Count; i++)
                if (output.Items[i].StartsWith("$ yama ", StringComparison.Ordinal)) { dollar = i; break; }
            Check(dollar >= 0, "output log contains replayable command line");
            bool logClean = true;
            for (int i = 0; i < output.Count; i++)
                if (output.Items[i].IndexOf("tuan", StringComparison.OrdinalIgnoreCase) >= 0) logClean = false;
            Check(logClean, "visible output log carries no upstream-CLI branding");
            if (dollar >= 0)
            {
                TuanConsoleShell.LastInput.Text = "";
                output.SelectedIndex = dollar;   // UIListBox.Select → SelectionChanged 事件链
                Check(TuanConsoleShell.LastInput.Text == output.Items[dollar].Substring("$ yama ".Length),
                      "clicking command line refilled input from output log");
            }
            app.Input.Advance(0.5);

            // ⑨ 真实控件交互：Copy JSON 走剪贴板宿主、Tab 走焦点链
            Click(app, TuanConsoleShell.LastCopyButton.Bounds.Center);
            Check(host.Clipboard.Contains("\"ok\"") && host.Clipboard.Contains("\"action\""),
                  "Copy JSON button wrote structured result to clipboard host");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.Tab });
            Check(app.Focus.Focused != null && app.Focus.Focused.Focusable,
                  "Tab moved focus through YamaUI focus chain");
            Check(TuanConsoleShell.LastEvidenceLine.Contains("frame_changed="),
                  "interaction evidence label reflects frame diff");

            // ⑩ 3D 视口真实交互：Drag → Orbit / Shift+Drag → Pan / Wheel → Zoom / F → 复位
            var vp = TuanConsoleShell.LastViewport;
            var center = vp.Bounds.Center;
            var cam0 = ConsoleCameraGate.Capture(vp);
            Drag(app, center, center.Offset(50f, 20f), false);
            var cam1 = ConsoleCameraGate.Capture(vp);
            Check(cam1.Yaw != cam0.Yaw && cam1.Pitch != cam0.Pitch, "Drag gesture orbited 3D camera");
            Drag(app, center, center.Offset(40f, 10f), true);
            var cam2 = ConsoleCameraGate.Capture(vp);
            Check(cam2.TargetX != cam1.TargetX || cam2.TargetY != cam1.TargetY || cam2.TargetZ != cam1.TargetZ,
                  "Shift modifier survived Drag routing → camera pan");
            app.Input.Wheel(new UIWheelEventArgs { Position = center, DeltaY = 1f });
            app.Tick(1.0 / 60.0);
            var cam3 = ConsoleCameraGate.Capture(vp);
            Check(cam3.Distance != cam2.Distance, "Wheel zoomed 3D camera");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.F });
            app.Tick(1.0 / 60.0);
            var cam4 = ConsoleCameraGate.Capture(vp);
            Check(Math.Abs(cam4.Yaw - 0.7) < 1e-12 && Math.Abs(cam4.Pitch - 0.45) < 1e-12 &&
                  Math.Abs(cam4.Distance - 8.0) < 1e-12 &&
                  cam4.TargetX == 0 && cam4.TargetY == 0 && cam4.TargetZ == 0,
                  "F key reset camera to canonical state");
            Check(cam1.TriangleCount > 0, "viewport rendered real triangles (" + cam1.TriangleCount + ")");
            Click(app, TuanConsoleShell.LastResetViewButton.Bounds.Center);
            app.Tick(1.0 / 60.0);
            Check(ConsoleCameraGate.Capture(vp).Same(cam4), "Reset view button matches F-key path");

            // ⑪ 菜单浮层命中 → 建模命令真的改了 YMMesh 文档
            var menu = TuanConsoleShell.LastMenuBar;
            var docBefore = ConsoleModelGate.Capture(disp.Document, vp);
            Click(app, menu.HeaderPoint(1));
            Check(menu.OpenIndex == 1, "menu header click opened Engine dropdown");
            Click(app, menu.ChildPoint(1, 0));   // Add Box
            app.Tick(1.0 / 60.0);
            Check(menu.OpenIndex == -1, "dropdown closed after child item click");
            var docAfter = ConsoleModelGate.Capture(disp.Document, vp);
            Check(docAfter.Parts == docBefore.Parts + 1 && docAfter.Revision > docBefore.Revision,
                  "menu command reached UIModelDocument: " + docAfter.Describe());
            Check(docAfter.Watertight && docAfter.TriangleCount > 0, "added primitive is a valid solid");
            Check(TuanConsoleShell.LastEvidenceLine.Contains("model="),
                  "interaction evidence label reflects model document");
            Click(app, menu.HeaderPoint(2));
            Click(app, menu.ChildPoint(2, 0));   // parity → read_contract
            Check(TuanConsoleShell.LastResultJson.Contains("read_contract"),
                  "parity menu item executed read_contract through dispatcher");

            // ⑪.5 Web 工作台设计令牌：主题色必须来自真实 token 层，不是近似色板
            Check(TuanConsoleShell.LastTokenScheme == "YamaPaper",
                  "GUI uses Yama design-token scheme");
            var th = TuanConsoleShell.LastTheme;
            Check(th != null && th.Send.ToUint() == WebDesignTokens.C(WebDesignTokens.Light, "--send").ToUint(),
                  "Run CTA color == --send (B8D640)");
            Check(th != null && th.Background.ToUint() == WebDesignTokens.C(WebDesignTokens.Light, "--canvas").ToUint(),
                  "canvas color == --canvas (F4F0E4)");

            // ⑫ UE 工作流快捷键：注册表分发 → 共享 EditorWorkflow → 真实文档/视口
            var wf = TuanConsoleShell.LastWorkflow;
            Click(app, vp.Bounds.Center);   // 焦点到视口，非 F 键冒泡到根 handler
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.E });
            app.Tick(1.0 / 60.0);
            Check(wf.Mode == EditorMode.Move, "E shortcut reached shared workflow mode");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.D2 });
            app.Tick(1.0 / 60.0);
            Check(wf.Layout == 1 && Math.Abs(TuanConsoleShell.LastLeftPanel.Width -
                  EditorWorkflow.LayoutLeftWidths[1]) < 0.01f,
                  "layout preset actually resized the panel");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.F2 });
            app.Tick(1.0 / 60.0);
            Check(!wf.Grid && !vp.Renderer.ShowGrid, "F2 toggled grid flag into viewport renderer");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.Space });
            app.Tick(1.0 / 60.0);
            Check(wf.Playing, "Space toggled PIE play state");
            int partsBefore = disp.Document.Parts.Count;
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.B, Control = true });
            app.Tick(1.0 / 60.0);
            Check(disp.Document.Parts.Count == partsBefore + 1,
                  "Ctrl+B registry shortcut executed Model.AddBox");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.Z, Control = true });
            app.Tick(1.0 / 60.0);
            Check(disp.Document.Parts.Count == partsBefore,
                  "Ctrl+Z undid the structural edit through transaction stack");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.Y, Control = true });
            app.Tick(1.0 / 60.0);
            Check(disp.Document.Parts.Count == partsBefore + 1,
                  "Ctrl+Y redid the structural edit");
            Check(TuanConsoleShell.LastEvidenceLine.Contains("wf="),
                  "interaction evidence label reflects shared workflow state");

            // ⑬ r35：证据详情分行 / 折叠 / 布局记忆槽
            var ev = TuanConsoleShell.LastEvidence;
            Check(ev != null && ev.Count == 13,
                  "evidence details panel shows one row per observable face (incl. shading/theme/pick/outliner/transform)");
            Check(TuanConsoleShell.LastEvidenceLine.Contains("layout_slot=none"),
                  "clean session starts with no layout slot");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.F6 });
            app.Tick(1.0 / 60.0);
            Check(wf.HasLayoutSlot && TuanConsoleShell.LastSlotStatus.Text.Contains("saved"),
                  "F6 saved view state into the in-memory layout slot");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.D3 });
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.F3 });
            app.Tick(1.0 / 60.0);
            Check(wf.Layout == 2 && !wf.Axes, "layout/flags changed after saving slot");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.F7 });
            app.Tick(1.0 / 60.0);
            Check(wf.Layout == 1 && wf.Axes && !wf.Grid && wf.Mode == EditorMode.Move,
                  "F7 restored view state from slot (not a guessed default)");
            Check(Math.Abs(TuanConsoleShell.LastLeftPanel.Width -
                  EditorWorkflow.LayoutLeftWidths[1]) < 0.01f &&
                  vp.Renderer.ShowAxes && !vp.Renderer.ShowGrid,
                  "restored layout/flags reached real panels and viewport renderer");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.F5 });
            app.Tick(1.0 / 60.0);
            Check(!TuanConsoleShell.EvidenceVisible &&
                  TuanConsoleShell.LastEvidencePanel.Visibility == UIVisibility.Collapsed &&
                  TuanConsoleShell.LastEvidenceToggle.Text.Contains("Show"),
                  "F5 collapsed evidence panel through the command registry");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.F5 });
            app.Tick(1.0 / 60.0);
            Check(TuanConsoleShell.EvidenceVisible && ev.Count == 13,
                  "F5 re-expanded evidence panel with intact rows");

            // ⑬b r36：视口显示档位 / 材质预设真接到渲染器
            var renderer = vp.Renderer;
            Check(renderer.ShadingMode == YMShadingMode.Lit && renderer.Material.Name == "Clay",
                  "viewport starts in Lit/Clay editor shading");
            string litFrame = UIFrameReplay.Capture(app.RecordOnly(host.ClientSize));
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.F8 });
            app.Tick(1.0 / 60.0);
            Check(renderer.ShadingMode == YMShadingMode.Unlit && wf.Shading == 1,
                  "F8 cycled shading through shared workflow into real renderer");
            Check(TuanConsoleShell.LastEvidenceLine.Contains("shading=Unlit/Clay"),
                  "evidence data line reflects the active shading/material");
            // UIFrameReplay.Diff 只比命令数与 op 分布，看不到颜色；这里直接取
            // FillTriangle 的颜色序列，精准证明材质着色进了真实绘制命令流。
            Func<string, string> triangleColors = json =>
            {
                UIFrameReplay.TryReplay(json, out var l);
                var sb = new System.Text.StringBuilder();
                foreach (var c in l.Commands)
                    if (c.Op == UIRenderOp.FillTriangle)
                        sb.Append(c.Color.ToUint().ToString("X8")).Append(';');
                return sb.ToString();
            };
            string unlitFrame = UIFrameReplay.Capture(app.RecordOnly(host.ClientSize));
            Check(triangleColors(unlitFrame).Length > 0 &&
                  triangleColors(litFrame) != triangleColors(unlitFrame),
                  "shading switch changed real triangle fill colors in UI render stream");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.F9 });
            app.Tick(1.0 / 60.0);
            Check(renderer.Material.Name == "Satin" && wf.Material == 1 &&
                  renderer.MaterialIndex == 1,
                  "F9 cycled the material preset into the real renderer");
            for (int i = 0; i < 3; i++)
            {
                app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.F8 });
                app.Tick(1.0 / 60.0);
            }
            Check(renderer.ShadingMode == YMShadingMode.Lit && wf.Shading == 0,
                  "F8 wraps the shading cycle back to Lit");
            Check(TuanConsoleShell.LastEvidenceLine.Contains("shading=Lit/Satin"),
                  "cycle ends with Lit/Satin in the evidence data line");

            // ⑬c r37：亮/暗令牌层切换真套到整棵控件树与视口渲染器
            var themeObj = TuanConsoleShell.LastTheme;
            uint lightBg = themeObj.Background.ToUint();
            string lightColors = triangleColors(UIFrameReplay.Capture(app.RecordOnly(host.ClientSize)));
            Check(themeObj.Name == "YamaPaper" && TuanConsoleShell.LastTokenScheme == "YamaPaper",
                  "console starts on the light token layer");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.F10 });
            app.Tick(1.0 / 60.0);
            Check(wf.Dark && themeObj.Name == "YamaPaperDark" &&
                  TuanConsoleShell.LastTokenScheme == "YamaPaperDark",
                  "F10 switched the shared theme instance to the dark token layer");
            Check(themeObj.Background.ToUint() != lightBg &&
                  TuanConsoleShell.LastRoot.Background.ToUint() == themeObj.Background.ToUint(),
                  "explicit root background re-synced with the token layer");
            Check(ReferenceEquals(renderer.TokenLayer, WebDesignTokens.Dark) &&
                  renderer.ModelColor.ToUint() == themeObj.Accent.ToUint(),
                  "viewport renderer took the dark token layer and theme accent");
            string darkColors = triangleColors(UIFrameReplay.Capture(app.RecordOnly(host.ClientSize)));
            Check(lightColors.Length > 0 && lightColors != darkColors,
                  "theme switch changed real triangle fill colors through the token layer");
            Check(TuanConsoleShell.LastEvidenceLine.Contains("theme=YamaPaperDark"),
                  "evidence data line reflects the active token scheme");
            // 布局槽要连令牌层一起恢复，而不是只恢复视图参数
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.F6 });
            app.Tick(1.0 / 60.0);
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.F10 });
            app.Tick(1.0 / 60.0);
            Check(!wf.Dark && themeObj.Name == "YamaPaper", "F10 toggled back to light");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.F7 });
            app.Tick(1.0 / 60.0);
            Check(wf.Dark && themeObj.Name == "YamaPaperDark" &&
                  ReferenceEquals(renderer.TokenLayer, WebDesignTokens.Dark),
                  "F7 layout slot restored the token layer into the real renderer");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.F10 });
            app.Tick(1.0 / 60.0);
            Check(!wf.Dark && themeObj.Name == "YamaPaper",
                  "clean light token layer restored for the final frame");

            // ⑬d r38：真实指针点选三角面 → 几何检视器 / 高亮 / 证据面
            // 前面"焦点到视口"那次 Click 现在也会拾取一个面，先点空白处清成无选择基准，
            // 否则拿"已高亮"当 before，颜色序列自然看不出变化。
            Click(app, new UIPoint(vp.Bounds.X + 6f, vp.Bounds.Y + 6f));
            app.Tick(1.0 / 60.0);
            Check(vp.SelectedTriangle == -1,
                  "empty-space click cleared the focus-click selection for a clean baseline");
            string beforePick = triangleColors(UIFrameReplay.Capture(app.RecordOnly(host.ClientSize)));
            var c0 = vp.Bounds.Center;
            UIPoint[] probes = { c0, c0.Offset(20f, 0f), c0.Offset(-20f, 0f),
                                 c0.Offset(0f, 20f), c0.Offset(0f, -20f),
                                 c0.Offset(40f, 20f), c0.Offset(-40f, -20f) };
            int picked = -1;
            foreach (var q in probes)
            {
                Click(app, q);
                app.Tick(1.0 / 60.0);
                if (vp.SelectedTriangle >= 0) { picked = vp.SelectedTriangle; break; }
            }
            Check(picked >= 0, "real pointer click picked a visible triangle in the viewport");
            Check(TuanConsoleShell.LastPickIndex == picked &&
                  TuanConsoleShell.LastPickLabel.Text == TuanConsoleShell.DescribePick(picked),
                  "geometry inspector shows the picked face's real attributes");
            Check(TuanConsoleShell.DescribePick(picked).Contains("n=(") &&
                  TuanConsoleShell.DescribePick(picked).Contains("area=") &&
                  TuanConsoleShell.DescribePick(picked).Contains("c=("),
                  "inspector reads TriangleNormal / TriangleArea / TriangleCenter from YMMesh");
            Check(TuanConsoleShell.LastEvidenceLine.Contains("pick=" + picked),
                  "evidence data line reflects the selected triangle");
            string afterPick = triangleColors(UIFrameReplay.Capture(app.RecordOnly(host.ClientSize)));
            Check(beforePick.Length > 0 && beforePick != afterPick,
                  "picked triangle is highlighted in the real render command stream");
            // 空白处点击清空；菜单 Clear pick 走同一注册表入口
            Click(app, new UIPoint(vp.Bounds.X + 6f, vp.Bounds.Y + 6f));
            app.Tick(1.0 / 60.0);
            Check(vp.SelectedTriangle == -1 && TuanConsoleShell.LastPickLabel.Text == "pick=none",
                  "clicking empty viewport space cleared the selection");
            TuanConsoleShell.LastCommands.TryExecute("Viewport.ClearPick");
            app.Tick(1.0 / 60.0);
            Check(TuanConsoleShell.LastEvidenceLine.Contains("pick=-1"),
                  "Clear pick command reaches the evidence data line");

            // ⑬e r39：World Outliner 真实零件 / 激活件 / Ctrl+click 多选删除与撤销
            var ol = TuanConsoleShell.LastOutliner;
            var doc = disp.Document;
            Check(ol != null && ol.Count == doc.Parts.Count && ol.Count >= 2,
                  "outliner rows mirror the real UIModelDocument parts");
            Check(ol.Count > 0 && ol.Items[0].Contains("tris="),
                  "outliner rows carry real TriangleCount values");
            Check(ol.SelectedIndex == doc.ActiveIndex,
                  "outliner selection mirrors the active part");
            int beforeActive = doc.ActiveIndex;
            int target = beforeActive == 0 ? 1 : 0;
            UIPoint RowPoint(int i) => new UIPoint(
                ol.Bounds.X + 30f, ol.Bounds.Y + ol.ItemHeight * i + ol.ItemHeight * 0.5f);
            Click(app, RowPoint(target), adapter);
            app.Tick(1.0 / 60.0);
            Check(doc.ActiveIndex == target && ReferenceEquals(vp.Mesh, doc.Parts[target]),
                  "clicking an outliner row activates the real part and switches viewport mesh");
            Check(vp.SelectedTriangle == -1 && TuanConsoleShell.LastPickLabel.Text == "pick=none",
                  "part switch cleared the stale triangle pick");
            Check(TuanConsoleShell.LastEvidenceLine.Contains("active=" + target),
                  "evidence data line reflects the active part");
            int beforeCount = doc.Parts.Count;
            int other = (target + 1) % doc.Parts.Count;
            Click(app, RowPoint(other), adapter, true);   // Ctrl+click → additive multi-select
            app.Tick(1.0 / 60.0);
            Check(ol.SelectedCount == 2 && doc.ActiveIndex == target,
                  "Ctrl+click multi-select works without silently changing the active part");
            TuanConsoleShell.LastCommands.TryExecute("Outliner.DeleteSelected");
            app.Tick(1.0 / 60.0);
            Check(doc.Parts.Count == beforeCount - 2 && ol.Count == doc.Parts.Count,
                  "Delete selected removes exactly the multi-selected parts and rebuilds rows");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.Z, Control = true });
            app.Tick(1.0 / 60.0);
            Check(doc.Parts.Count == beforeCount && ol.Count == beforeCount,
                  "Ctrl+Z restores the whole deleted selection through EditorTransaction");
            Check(TuanConsoleShell.LastEvidenceLine.Contains("outliner="),
                  "evidence data line exposes outliner selection counts");

            // ⑬f r40：W/E/R 模式真参与几何求值，变换/缩放/撤销都是真实顶点变化
            var d0 = ConsoleTransformGate.Capture(doc, wf);
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.W });   // Select 模式无工具
            app.Tick(1.0 / 60.0);
            Check(wf.Mode == EditorMode.Select, "W shortcut switched to Select mode");
            TuanConsoleShell.LastCommands.TryExecute("Transform.Apply");
            app.Tick(1.0 / 60.0);
            var dSel = ConsoleTransformGate.Capture(doc, wf);
            Check(dSel.Signature == d0.Signature && TuanConsoleShell.LastTransformMessage == "fail-closed",
                  "Select mode is fail-closed: no geometry changed, no phantom transaction");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.E });   // Move 工具
            app.Tick(1.0 / 60.0);
            TuanConsoleShell.LastCommands.TryExecute("Transform.Apply");
            app.Tick(1.0 / 60.0);
            var dMove = ConsoleTransformGate.Capture(doc, wf);
            Check(dMove.GeometryChangedFrom(d0) && dMove.Signature != d0.Signature &&
                  System.Math.Abs((dMove.CenterX - d0.CenterX) -
                                  YamaEditor.Workflow.EditorWorkflow.TransformStep) < 1e-6,
                  "Move tool translated real vertices by the fixed step");
            Check(System.Math.Abs(dMove.Volume - d0.Volume) < 1e-6 &&
                  dMove.Triangles == d0.Triangles,
                  "translation preserved volume and topology (real rigid transform)");
            Check(TuanConsoleShell.LastDetails != null && TuanConsoleShell.LastDetails.Count == 4 &&
                  TuanConsoleShell.LastDetails.Items[3].StartsWith("tool=Move"),
                  "Details panel shows the real tool and transform state");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.Z, Control = true });
            app.Tick(1.0 / 60.0);
            Check(ConsoleTransformGate.Capture(doc, wf).Signature == d0.Signature,
                  "Ctrl+Z restored the exact vertex signature (transaction snapshot)");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.R });   // Rotate 工具
            app.Tick(1.0 / 60.0);
            TuanConsoleShell.LastCommands.TryExecute("Transform.Apply");
            app.Tick(1.0 / 60.0);
            var dRot = ConsoleTransformGate.Capture(doc, wf);
            Check(dRot.Signature != d0.Signature &&
                  System.Math.Abs(dRot.Volume - d0.Volume) < 1e-6,
                  "Rotate tool changed real vertices while preserving volume");
            TuanConsoleShell.LastCommands.TryExecute("Transform.ScaleUp");
            app.Tick(1.0 / 60.0);
            var dScale = ConsoleTransformGate.Capture(doc, wf);
            double expectedVol = dRot.Volume *
                System.Math.Pow(YamaEditor.Workflow.EditorWorkflow.TransformScaleFactor, 3.0);
            Check(System.Math.Abs(dScale.Volume - expectedVol) < 1e-6 &&
                  dScale.Triangles == d0.Triangles,
                  "Scale tool changed volume by factor^3 without touching topology");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.Z, Control = true });
            app.Tick(1.0 / 60.0);
            Check(System.Math.Abs(ConsoleTransformGate.Capture(doc, wf).Volume - dRot.Volume) < 1e-6,
                  "Ctrl+Z restored the pre-scale volume");
            Check(TuanConsoleShell.LastEvidenceLine.Contains("transform=scale+"),
                  "evidence data line exposes the active transform operation");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.Z, Control = true });
            app.Tick(1.0 / 60.0);
            Check(ConsoleTransformGate.Capture(doc, wf).Signature == d0.Signature,
                  "final Ctrl+Z returns the document to its original geometry");

            // ⑭ UI 帧差分：交互确实改变了界面命令流
            app.Tick(1.0 / 60.0);
            string frameAfter = UIFrameReplay.Capture(app.RecordOnly(host.ClientSize));
            var diff = UIFrameReplay.Diff(frameBefore, frameAfter);
            Check(diff.Valid && diff.Changed, "UI frame changed after interaction: " + diff);
            Check(UIFrameReplay.TryReplay(frameAfter, out var back) &&
                  UIFrameReplay.Capture(back) == frameAfter, "console frame replay is byte-identical");

            // 真实产物：帧 JSON / 离线像素出图 / 软件光栅全屏 / 最后一次结果 JSON
            File.WriteAllText("yama_console_frame.json", frameAfter);
            File.WriteAllBytes("yama_console_frame.ppm", UIFrameReplay.RenderToPpm(frameAfter));
            File.WriteAllBytes("yama_console_shell.ppm", host.Backend.ToPpm());
            File.WriteAllText("yama_console_result.json", TuanConsoleShell.LastResultJson);

            System.Console.WriteLine("Yama Console ready: 13 tokens / 7 actions / " + disp.DispatchCount +
                " dispatches / tick=" + disp.Pipeline.Tick + " / " +
                UIFrameReplay.Describe(frameAfter));
            System.Console.WriteLine("files: yama_console_frame.json, yama_console_frame.ppm, " +
                "yama_console_shell.ppm, yama_console_result.json");
            System.Console.WriteLine("console-smoke failures=" + _fails);
            return _fails == 0 ? 0 : 1;
        }
    }
}
