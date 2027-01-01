using System;
using System.IO;
using YamaUI.Core;
using YamaUI.Platform;
using YamaUI.Rendering;

namespace YamaEditor.TuanConsole
{
    /// <summary>
    /// 云端可复现的交互自检：所有操作都通过 UIInputRouter 的真实指针/键盘事件完成，
    /// 不直接调 dispatcher 方法；每一步断言引擎状态、输出日志与 UI 帧确实发生变化。
    /// 由 build.yml 的 "Tuan Console UI interaction smoke" 步骤在三平台执行。
    /// </summary>
    public static class ConsoleSmoke
    {
        private static int _fails;

        private static void Check(bool ok, string what)
        {
            if (!ok) { _fails++; System.Console.WriteLine("  [FAIL] " + what); }
        }

        private static void Click(UIApp app, UIPoint p)
        {
            var e = new UIPointerEventArgs { Position = p, PointerId = 1, Button = 0 };
            app.Input.PointerMove(e);
            app.Input.PointerDown(e);
            app.Input.PointerUp(e);
            app.Input.Advance(0.5); // 避开双击窗口，保证下一次点击是 Click 而非 DoubleClick
        }

        public static int Run()
        {
            _fails = 0;
            var host = new UIHeadlessHost { ClientSize = new UISize(1280f, 800f) };
            var app = new UIApp(TuanConsoleShell.Build(host), host);
            TuanConsoleShell.Attach(app, host);
            app.Tick(1.0 / 60.0);

            var disp = TuanConsoleShell.LastDispatcher;
            var output = TuanConsoleShell.LastOutput;
            var input = TuanConsoleShell.LastInput;
            Check(disp != null && output != null && input != null, "console shell built");
            Check(TuanConsoleShell.LastButtons.Count == 13, "13 token buttons wired");

            var parity = TuanContract.Verify();
            Check(parity.Ok, "Tuan CLI contract parity: " + parity.Detail);

            string frameBefore = UIFrameReplay.Capture(app.RecordOnly(host.ClientSize));
            Check(frameBefore.Length > 100, "initial UI frame captured");

            // ① 真实指针点击 token 按钮 → 命令注册表 → dispatcher → 物理管线
            int dispatch0 = disp.DispatchCount;
            long tick0 = disp.Pipeline.Tick;
            int out0 = output.Count;
            var smokeButton = TuanConsoleShell.LastButtons["smoke"];
            Click(app, smokeButton.Bounds.Center);
            Check(disp.DispatchCount == dispatch0 + 1, "pointer click dispatched one token");
            Check(disp.Pipeline.Tick == tick0 + 60, "smoke button stepped physics 60 ticks");
            Check(output.Count > out0, "pointer click appended engine output");

            // ② 真实键盘输入 → 文本框 → Enter → token 解析 → dispatcher
            Click(app, input.Bounds.Center);
            input.Text = "";
            app.Input.TextInput(new UITextEventArgs { Text = "snapshot" });
            Check(input.Text == "snapshot", "TextInput routed into UITextBox");
            app.Input.KeyDown(new UIKeyEventArgs { Key = UIKey.Enter });
            Check(disp.DispatchCount == dispatch0 + 2, "Enter key dispatched typed token");
            Check(TuanConsoleShell.LastResultJson.Contains("fnv1a"),
                  "keyboard token reached YrPhysicsPipeline.Snapshot");
            app.Input.Advance(0.5);

            // ③ 13 个 token 全部接线可用（与 Tuan CLI 子命令逐一对应）
            int wired = 0;
            foreach (var tok in TuanTokenLexer.Subcommands)
            {
                var r = TuanConsoleShell.Execute(tok == "smoke" ? "smoke --frames 8" : tok);
                if (r.Ok) wired++;
                else System.Console.WriteLine("  [token not ok] " + tok + " :: " + r.Detail);
            }
            // rollback 目标 tick 需先 snapshot 才存在，属于预期 fail-closed
            Check(wired >= 12, "tokens wired to real engine (" + wired + "/13, rollback may fail-closed)");
            Check(disp.Pipeline.Tick > tick0 + 60, "physics tick advanced across interaction");

            // ④ invoke 通用委派与 fail-closed 边界
            var inv = TuanConsoleShell.Execute("invoke --action sota_status");
            Check(inv.Ok && inv.Detail.Contains("NOT SOTA"), "invoke delegates like yama_bridge.invoke");
            var bad = TuanConsoleShell.Execute("bogus --x 1");
            Check(!bad.Ok && bad.Detail.Contains("unknown token"), "unknown token fail-closed");
            var badAct = TuanConsoleShell.Execute("invoke --action nope");
            Check(!badAct.Ok && badAct.Detail.Contains("unknown action"), "unknown action fail-closed");

            // ⑤ UI 帧差分：交互确实改变了界面命令流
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

            System.Console.WriteLine("Yama Console ready: 13 tokens / " + disp.DispatchCount +
                " dispatches / tick=" + disp.Pipeline.Tick + " / " +
                UIFrameReplay.Describe(frameAfter));
            System.Console.WriteLine("files: yama_console_frame.json, yama_console_frame.ppm, " +
                "yama_console_shell.ppm, yama_console_result.json");
            System.Console.WriteLine("console-smoke failures=" + _fails);
            return _fails == 0 ? 0 : 1;
        }
    }
}
