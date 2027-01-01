using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using YamaUI.Core;
using YamaUI.Platform;
using YamaUI.Rendering;

namespace YamaEditor.TuanConsole
{
    /// <summary>
    /// 平台事件循环运行器：`console-live` 不再是"跑 3 帧就退出"的无头自检，
    /// 而是逐条消费平台原始事件 → UIPlatformEventAdapter → UIInputRouter →
    /// UICommandRegistry → ConsoleDispatcher → 引擎 → 每帧 RGBA8 → PNG 出图。
    ///
    /// 默认 --demo 会先生成一份 JSONL 事件脚本再读回执行（自测 Parse 往返），
    /// 也可用 --events &lt;file&gt; 由外部窗口层实时喂入。
    /// </summary>
    public static class ConsoleLiveRunner
    {
        private static int _fails;

        private static void Check(bool ok, string what)
        {
            if (!ok) { _fails++; System.Console.WriteLine("  [FAIL] " + what); }
        }

        private static string Ev(PipeEvent e)
        {
            var d = new Dictionary<string, object>();
            d["type"] = e.Type;
            if (e.Type == "pointer") { d["phase"] = e.Phase; d["x"] = e.X; d["y"] = e.Y; d["button"] = e.Button; }
            if (e.Type == "key") d["char"] = e.Char;
            if (e.Type == "text") d["text"] = e.Text;
            if (e.Type == "wheel") { d["x"] = e.X; d["y"] = e.Y; d["dx"] = e.Dx; d["dy"] = e.Dy; }
            if (e.Type == "idle") d["dt"] = e.Dt;
            return JsonSerializer.Serialize(d);
        }

        private static PipeEvent P(string phase, UIPoint p)
        {
            return new PipeEvent { Type = "pointer", Phase = phase, X = p.X, Y = p.Y };
        }

        /// <summary>用户视角的一整套真实鼠标/键盘操作，不直接调任何 dispatcher 方法。</summary>
        private static List<PipeEvent> DemoEvents()
        {
            var b = TuanConsoleShell.LastButtons;
            var input = TuanConsoleShell.LastInput;
            var actions = TuanConsoleShell.LastActionList;
            var ev = new List<PipeEvent>();
            void Click(UIPoint p) { ev.Add(P("move", p)); ev.Add(P("down", p)); ev.Add(P("up", p)); }

            Click(b["smoke"].Bounds.Center);                       // 工具栏按钮 → 物理 60 tick
            Click(input.Bounds.Center);                            // 聚焦输入框
            ev.Add(new PipeEvent { Type = "text", Text = "snapshot" });
            ev.Add(new PipeEvent { Type = "key", Char = "\r" });  // Enter → Submitted
            Click(b["rollback"].Bounds.Center);                    // 自动回填快照 tick → RewindTo
            Click(TuanConsoleShell.LastCopyButton.Bounds.Center);  // 结果写入剪贴板宿主
            ev.Add(new PipeEvent { Type = "key", Char = "\t" });  // Tab 焦点链
            ev.Add(new PipeEvent { Type = "wheel", X = 1000f, Y = 300f, Dy = 1f }); // 输出列表滚动
            Click(actions.Bounds.Center.Offset(0f, 10f));          // 选中 action 列表首项 → 自动填命令
            Click(input.Bounds.Center);                            // 焦点回到输入框再提交
            ev.Add(new PipeEvent { Type = "key", Char = "\r" });  // Enter → Submitted → dispatch
            return ev;
        }

        public static int Run(string[] args)
        {
            _fails = 0;
            string eventsPath = "yama_console_live_events.jsonl";
            bool demo = true;
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--events" && i + 1 < args.Length) { eventsPath = args[++i]; demo = false; }
                if (args[i] == "--demo") demo = true;
            }

            var host = new PipeWindowHost { ClientSize = new UISize(1280f, 800f), DpiScale = 1f };
            var app = new UIApp(TuanConsoleShell.Build(host), host);
            TuanConsoleShell.Attach(app, host);
            app.Tick(1.0 / 60.0);
            var disp = TuanConsoleShell.LastDispatcher;

            // demo：先生成事件脚本，再按同一份 JSONL 读回执行（Parse 往返自测）
            if (demo)
            {
                var lines = new List<string>();
                foreach (var e in DemoEvents()) lines.Add(Ev(e));
                File.WriteAllLines(eventsPath, lines);
            }
            Check(File.Exists(eventsPath), "event script exists: " + eventsPath);
            var events = new List<PipeEvent>();
            foreach (var line in File.ReadAllLines(eventsPath))
            {
                var e = PipeEvent.Parse(line);
                if (e != null) events.Add(e);
            }
            Check(events.Count >= 8, "platform event script has real interaction (" + events.Count + " events)");

            var frames = new List<Dictionary<string, object>>();
            var hashes = new HashSet<uint>();
            var pngPaths = new List<string>();
            int dispatch0 = disp.DispatchCount;
            long tick0 = disp.Pipeline.Tick;

            for (int i = 0; i < events.Count; i++)
            {
                bool applied = host.Apply(app, events[i]);
                Check(applied, "event " + i + " (" + events[i].Type + ") applied through adapter");
                app.Tick(1.0 / 60.0);

                uint hash = PipeWindowHost.PixelHash(host.Backend.Pixels);
                hashes.Add(hash);
                string png = "yama_console_live_" + i.ToString("00") + ".png";
                int bytes = host.WritePng(png);
                pngPaths.Add(png);
                var frame = new Dictionary<string, object>();
                frame["frame"] = i + 1;
                frame["event"] = events[i].Type + (events[i].Phase.Length > 0 ? ":" + events[i].Phase : "");
                frame["dispatch"] = disp.DispatchCount;
                frame["tick"] = disp.Pipeline.Tick;
                frame["pixel_hash"] = "0x" + hash.ToString("X8");
                frame["ui_commands"] = app.RenderList.Count;
                frame["png"] = png;
                frame["png_bytes"] = bytes;
                frame["clipboard_len"] = host.Clipboard.Length;
                frames.Add(frame);
            }

            Check(host.EventsRejected == 0, "no event rejected by fail-closed adapter");
            Check(disp.DispatchCount > dispatch0, "platform events reached ConsoleDispatcher");
            Check(disp.Pipeline.Tick != tick0, "physics tick changed during live loop");
            Check(hashes.Count >= 2, "frame pixels actually changed across interaction (" + hashes.Count + " distinct hashes)");
            Check(host.Clipboard.Length > 0, "clipboard host received Copy JSON result");

            int pngOk = 0;
            foreach (var p in pngPaths)
            {
                string detail;
                if (PipeWindowHost.VerifyPng(p, out detail)) pngOk++;
                else System.Console.WriteLine("  [png invalid] " + p + " :: " + detail);
            }
            Check(pngOk == pngPaths.Count && pngPaths.Count >= 8,
                  "every live frame produced a valid PNG (" + pngOk + "/" + pngPaths.Count + ")");

            string finalPng = "yama_console_live_final.png";
            int finalBytes = host.WritePng(finalPng);
            string finalDetail;
            Check(PipeWindowHost.VerifyPng(finalPng, out finalDetail), "final frame PNG valid: " + finalDetail);

            var report = new Dictionary<string, object>();
            report["kind"] = "yama-console-live";
            report["host"] = "PipeWindowHost";
            report["events"] = events.Count;
            report["frames"] = frames;
            report["distinct_pixel_hashes"] = hashes.Count;
            report["dispatch_start"] = dispatch0;
            report["dispatch_end"] = disp.DispatchCount;
            report["tick_end"] = disp.Pipeline.Tick;
            report["frame_requests"] = host.FrameRequests;
            report["cursor"] = host.CurrentCursor.ToString();
            report["final_png"] = finalPng;
            report["final_png_bytes"] = finalBytes;
            File.WriteAllText("yama_console_live.json",
                JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));

            string finalFrameJson = UIFrameReplay.Capture(app.RecordOnly(host.ClientSize));
            Check(UIFrameReplay.TryReplay(finalFrameJson, out var back) &&
                  UIFrameReplay.Capture(back) == finalFrameJson,
                  "live final UI frame replay is byte-identical");

            System.Console.WriteLine("Yama Console live: " + events.Count + " platform events / " +
                frames.Count + " rendered frames / " + hashes.Count + " distinct pixel hashes / " +
                (disp.DispatchCount - dispatch0) + " dispatches / tick=" + disp.Pipeline.Tick);
            System.Console.WriteLine("files: " + eventsPath + ", yama_console_live.json, " +
                finalPng + ", " + pngPaths.Count + " per-frame PNGs");
            System.Console.WriteLine("console-live failures=" + _fails);
            return _fails == 0 ? 0 : 1;
        }
    }
}
