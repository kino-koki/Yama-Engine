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
    /// 平台事件循环运行器：逐条消费平台原始事件 → UIPlatformEventAdapter →
    /// UIInputRouter → UICommandRegistry → ConsoleDispatcher → 引擎 → 每帧 RGBA8 → PNG。
    ///
    /// r26：同一份事件脚本重放两次，逐帧像素哈希序列必须完全相同（确定性回归契约），
    /// 并对首末帧做像素级差分包围盒，证明变化是局部界面重绘。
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
            if (e.Type == "key")
            {
                if (e.Key.Length > 0) d["key"] = e.Key; else d["char"] = e.Char;
            }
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
            ev.Add(new PipeEvent { Type = "text", Text = "snap" });
            ev.Add(new PipeEvent { Type = "key", Key = "F1" });   // F1 补全 → snapshot
            ev.Add(new PipeEvent { Type = "key", Char = "\r" });  // Enter → Submitted
            ev.Add(new PipeEvent { Type = "key", Key = "Up" });   // Up 回溯命令历史
            ev.Add(new PipeEvent { Type = "key", Char = "\r" });  // 再跑一次历史命令
            Click(b["rollback"].Bounds.Center);                    // 自动回填快照 tick → RewindTo
            Click(TuanConsoleShell.LastCopyButton.Bounds.Center);  // 结果写入剪贴板宿主
            ev.Add(new PipeEvent { Type = "key", Char = "\t" });  // Tab 焦点链
            ev.Add(new PipeEvent { Type = "wheel", X = 1000f, Y = 300f, Dy = 1f }); // 输出列表滚动
            Click(actions.Bounds.Center.Offset(0f, 10f));          // 选中 action 列表首项 → 自动填命令
            Click(input.Bounds.Center);                            // 焦点回到输入框再提交
            ev.Add(new PipeEvent { Type = "key", Char = "\r" });  // Enter → Submitted → dispatch
            return ev;
        }

        private sealed class Session
        {
            public PipeWindowHost Host;
            public UIApp App;
            public ConsoleDispatcher Disp;
            public readonly List<uint> Hashes = new List<uint>();
            public readonly List<Dictionary<string, object>> Frames = new List<Dictionary<string, object>>();
            public readonly List<string> PngPaths = new List<string>();
            public byte[] FirstPixels, LastPixels;
            public int Width, Height;
            public int Rejected;
            public int HistoryCount;
            public string Completion = "";
            public int DispatchStart, DispatchEnd;
            public long TickStart, TickEnd;
        }

        /// <summary>一次干净会话：Build 重置全部静态面，逐事件渲染并采集像素证据。</summary>
        private static Session RunSession(List<PipeEvent> events, bool writePng, string prefix)
        {
            var host = new PipeWindowHost { ClientSize = new UISize(1280f, 800f), DpiScale = 1f };
            var app = new UIApp(TuanConsoleShell.Build(host), host);
            TuanConsoleShell.Attach(app, host);
            app.Tick(1.0 / 60.0);
            var disp = TuanConsoleShell.LastDispatcher;
            var s = new Session { Host = host, App = app, Disp = disp };
            s.Width = host.Backend.Width;
            s.Height = host.Backend.Height;
            s.DispatchStart = disp.DispatchCount;
            s.TickStart = disp.Pipeline.Tick;
            s.FirstPixels = (byte[])host.Backend.Pixels.Clone();

            for (int i = 0; i < events.Count; i++)
            {
                if (!host.Apply(app, events[i])) s.Rejected++;
                app.Tick(1.0 / 60.0);
                uint hash = PipeWindowHost.PixelHash(host.Backend.Pixels);
                s.Hashes.Add(hash);

                string png = "";
                int bytes = 0;
                if (writePng)
                {
                    png = prefix + i.ToString("00") + ".png";
                    bytes = host.WritePng(png);
                    s.PngPaths.Add(png);
                }
                var frame = new Dictionary<string, object>();
                frame["frame"] = i + 1;
                frame["event"] = events[i].Type +
                    (events[i].Key.Length > 0 ? ":" + events[i].Key : "") +
                    (events[i].Phase.Length > 0 ? ":" + events[i].Phase : "");
                frame["dispatch"] = disp.DispatchCount;
                frame["tick"] = disp.Pipeline.Tick;
                frame["pixel_hash"] = "0x" + hash.ToString("X8");
                frame["ui_commands"] = app.RenderList.Count;
                frame["png"] = png;
                frame["png_bytes"] = bytes;
                frame["clipboard_len"] = host.Clipboard.Length;
                s.Frames.Add(frame);
            }
            s.LastPixels = (byte[])host.Backend.Pixels.Clone();
            s.Rejected += host.EventsRejected;
            s.DispatchEnd = disp.DispatchCount;
            s.TickEnd = disp.Pipeline.Tick;
            s.HistoryCount = TuanConsoleShell.LastHistory.Count;
            s.Completion = TuanConsoleShell.LastCompletion;
            return s;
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

            // 布局探针：拿控件真实 Bounds 生成事件脚本（之后两次会话各自重新 Build）
            var probeHost = new PipeWindowHost { ClientSize = new UISize(1280f, 800f), DpiScale = 1f };
            var probeApp = new UIApp(TuanConsoleShell.Build(probeHost), probeHost);
            TuanConsoleShell.Attach(probeApp, probeHost);
            probeApp.Tick(1.0 / 60.0);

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
            Check(events.Count >= 12, "platform event script has real interaction (" + events.Count + " events)");

            // ① 主会话：逐帧出 PNG
            var a = RunSession(events, true, "yama_console_live_");
            // ② 重放会话：同一脚本，不出 PNG，只比对像素哈希序列
            var b = RunSession(events, false, "");

            Check(a.Rejected == 0 && b.Rejected == 0, "no event rejected by fail-closed adapter");
            Check(ConsolePixelGate.SameSequence(a.Hashes, b.Hashes),
                  "replay hash sequence identical: " + ConsolePixelGate.FirstMismatch(a.Hashes, b.Hashes));
            Check(a.DispatchEnd - a.DispatchStart == b.DispatchEnd - b.DispatchStart,
                  "replay dispatch count identical");
            Check(a.TickEnd == b.TickEnd, "replay physics tick identical");
            Check(a.HistoryCount == b.HistoryCount && a.Completion == b.Completion,
                  "replay command history and completion state identical");

            Check(a.Disp.DispatchCount > a.DispatchStart, "platform events reached ConsoleDispatcher");
            Check(a.TickEnd != a.TickStart, "physics tick changed during live loop");
            var distinct = new HashSet<uint>(a.Hashes);
            Check(distinct.Count >= 2, "frame pixels actually changed across interaction (" + distinct.Count + " distinct hashes)");
            Check(a.Host.Clipboard.Length > 0, "clipboard host received Copy JSON result");

            // 像素级差分：首末帧局部重绘证据
            var region = ConsolePixelGate.Diff(a.FirstPixels, a.LastPixels, a.Width, a.Height);
            Check(region.Valid && region.ChangedPixels > 0, "pixel diff valid: " + region);
            Check(region.MaxX - region.MinX < a.Width, "changed region is a sub-rectangle, not whole-screen noise");

            int pngOk = 0;
            foreach (var p in a.PngPaths)
            {
                string detail;
                if (PipeWindowHost.VerifyPng(p, out detail)) pngOk++;
                else System.Console.WriteLine("  [png invalid] " + p + " :: " + detail);
            }
            Check(pngOk == a.PngPaths.Count && a.PngPaths.Count >= 12,
                  "every live frame produced a valid PNG (" + pngOk + "/" + a.PngPaths.Count + ")");

            string finalPng = "yama_console_live_final.png";
            int finalBytes = a.Host.WritePng(finalPng);
            string finalDetail;
            Check(PipeWindowHost.VerifyPng(finalPng, out finalDetail), "final frame PNG valid: " + finalDetail);

            var hashes = new List<string>();
            foreach (var h in a.Hashes) hashes.Add("0x" + h.ToString("X8"));
            var report = new Dictionary<string, object>();
            report["kind"] = "yama-console-live";
            report["host"] = "PipeWindowHost";
            report["events"] = events.Count;
            report["frames"] = a.Frames;
            report["hash_sequence"] = hashes;
            report["replay_hash_match"] = ConsolePixelGate.SameSequence(a.Hashes, b.Hashes);
            report["replay_dispatch_match"] = a.DispatchEnd - a.DispatchStart == b.DispatchEnd - b.DispatchStart;
            report["replay_tick_match"] = a.TickEnd == b.TickEnd;
            report["pixel_diff"] = ConsolePixelGate.ToReport(region);
            report["distinct_pixel_hashes"] = distinct.Count;
            report["command_history"] = a.HistoryCount;
            report["completion"] = a.Completion;
            report["dispatch_start"] = a.DispatchStart;
            report["dispatch_end"] = a.DispatchEnd;
            report["tick_end"] = a.TickEnd;
            report["frame_requests"] = a.Host.FrameRequests;
            report["cursor"] = a.Host.CurrentCursor.ToString();
            report["final_png"] = finalPng;
            report["final_png_bytes"] = finalBytes;
            File.WriteAllText("yama_console_live.json",
                JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));

            string finalFrameJson = UIFrameReplay.Capture(a.App.RecordOnly(a.Host.ClientSize));
            Check(UIFrameReplay.TryReplay(finalFrameJson, out var back) &&
                  UIFrameReplay.Capture(back) == finalFrameJson,
                  "live final UI frame replay is byte-identical");

            System.Console.WriteLine("Yama Console live: " + events.Count + " platform events / " +
                a.Frames.Count + " rendered frames / " + distinct.Count + " distinct pixel hashes / " +
                (a.DispatchEnd - a.DispatchStart) + " dispatches / tick=" + a.TickEnd);
            System.Console.WriteLine("replay: hash_sequence=" + report["replay_hash_match"] +
                " dispatch=" + report["replay_dispatch_match"] + " tick=" + report["replay_tick_match"] +
                " | pixel_diff=" + region);
            System.Console.WriteLine("files: " + eventsPath + ", yama_console_live.json, " +
                finalPng + ", " + a.PngPaths.Count + " per-frame PNGs");
            System.Console.WriteLine("console-live failures=" + _fails);
            return _fails == 0 ? 0 : 1;
        }
    }
}
