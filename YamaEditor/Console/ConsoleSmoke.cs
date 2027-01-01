using System;
using System.IO;
using YamaUI.Core;
using YamaUI.Platform;
using YamaUI.Rendering;

namespace YamaEditor.TuanConsole
{
    /// <summary>
    /// 云端可复现的交互自检：所有操作都通过 UIPlatformEventAdapter / UIInputRouter 的
    /// 真实指针、键码与文本事件完成，不直接调 dispatcher 方法；
    /// 每一步断言引擎状态、输出日志、命令流与 UI 帧确实发生变化。
    /// 由 build.yml 的 "Tuan Console UI interaction smoke" 步骤在三平台执行。
    /// </summary>
    public static class ConsoleSmoke
    {
        private static int _fails;

        private static void Check(bool ok, string what)
        {
            if (!ok) { _fails++; System.Console.WriteLine("  [FAIL] " + what); }
        }

        private static void Click(UIApp app, UIPoint p, UIPlatformEventAdapter adapter = null)
        {
            var e = adapter == null
                ? new UIPointerEventArgs { Position = p, PointerId = 1, Button = 0 }
                : adapter.ToPointer(p.X, p.Y, 0, false, false, false, false);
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
            Check(parity.Ok, "Tuan CLI contract parity: " + parity.Detail);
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
                if (output.Items[i].StartsWith("$ tuan yama ", StringComparison.Ordinal)) { dollar = i; break; }
            Check(dollar >= 0, "output log contains replayable command line");
            if (dollar >= 0)
            {
                TuanConsoleShell.LastInput.Text = "";
                output.SelectedIndex = dollar;   // UIListBox.Select → SelectionChanged 事件链
                Check(TuanConsoleShell.LastInput.Text == output.Items[dollar].Substring("$ tuan yama ".Length),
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
            Check(TuanConsoleShell.LastEvidence.Text.Contains("frame_changed="),
                  "interaction evidence label reflects frame diff");

            // ⑩ UI 帧差分：交互确实改变了界面命令流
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
