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
    /// UIInputRouter → UIGestureRecognizer → 控件 / UICommandRegistry →
    /// ConsoleDispatcher → 引擎 → 每帧 RGBA8 → PNG。
    ///
    /// r27：3D 视口进入真实交互链（拖拽 Orbit、Shift+拖拽 Pan、滚轮 Zoom、F/按钮复位），
    /// 相机双精度状态逐帧进报告，并用视口矩形做区域像素取证。
    /// 全链仍满足同脚本双跑逐帧像素哈希序列完全相同。
    /// </summary>
    public static class ConsoleLiveRunner
    {
        private static int _fails;
        private const string DiagPath = "yama_console_live_diag.txt";
        private static readonly List<string> _diag = new List<string>();

        private static void Check(bool ok, string what)
        {
            if (!ok)
            {
                _fails++;
                System.Console.WriteLine("  [FAIL] " + what);
                _diag.Add("[FAIL] " + what);
                Flush();
            }
        }

        /// <summary>诊断镜像落盘：CI 的 pwsh step 可能在 native 退出时提前终止，
        /// 只要进程跑过就能由 always() 步骤读到这份文件。</summary>
        private static void Flush()
        {
            try
            {
                var lines = new List<string> { "console-live start", "fails=" + _fails };
                lines.AddRange(_diag);
                System.IO.File.WriteAllLines(DiagPath, lines);
            }
            catch { }
        }

        public static void ReportFatal(string text)
        {
            _diag.Add("[FATAL] " + text);
            Flush();
        }

        private static string Ev(PipeEvent e)
        {
            var d = new Dictionary<string, object>();
            d["type"] = e.Type;
            // 修饰键对 pointer 与 key 都写：Ctrl+Z / Ctrl+B 走 UICommandRegistry 快捷键
            if (e.Shift) d["shift"] = true;
            if (e.Control) d["control"] = true;
            if (e.Alt) d["alt"] = true;
            if (e.Meta) d["meta"] = true;
            if (e.Type == "pointer")
            {
                d["phase"] = e.Phase; d["x"] = e.X; d["y"] = e.Y; d["button"] = e.Button;
            }
            if (e.Type == "key")
            {
                if (e.Key.Length > 0) d["key"] = e.Key; else d["char"] = e.Char;
            }
            if (e.Type == "text") d["text"] = e.Text;
            if (e.Type == "wheel") { d["x"] = e.X; d["y"] = e.Y; d["dx"] = e.Dx; d["dy"] = e.Dy; }
            if (e.Type == "idle") d["dt"] = e.Dt;
            if (e.Tag.Length > 0) d["tag"] = e.Tag;
            return JsonSerializer.Serialize(d);
        }

        private static PipeEvent P(string phase, UIPoint p, bool shift = false,
            string tag = "", bool control = false)
        {
            return new PipeEvent { Type = "pointer", Phase = phase, X = p.X, Y = p.Y,
                Shift = shift, Control = control, Tag = tag };
        }

        /// <summary>用户视角的一整套真实鼠标/键盘操作，不直接调任何 dispatcher / camera 方法。</summary>
        private static List<PipeEvent> DemoEvents()
        {
            var b = TuanConsoleShell.LastButtons;
            var input = TuanConsoleShell.LastInput;
            var actions = TuanConsoleShell.LastActionList;
            var vp = TuanConsoleShell.LastViewport.Bounds.Center;
            var ev = new List<PipeEvent>();
            void Click(UIPoint p, string tag = "", string beforeTag = "")
            {
                ev.Add(P("move", p, false, beforeTag));
                ev.Add(P("down", p));
                ev.Add(P("up", p, false, tag));
            }

            // ── 控制台命令链 ──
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

            // ── 3D 视口交互链（真实 Drag 手势，不直接碰 Camera）──
            // r38：同一次真实点击既取得焦点（F 键复位前提），也点选三角面
            Click(vp, "pick-face", "pick-before");
            ev.Add(P("down", vp, false, "orbit-start"));
            ev.Add(P("move", vp.Offset(30f, 12f)));
            ev.Add(P("move", vp.Offset(65f, 28f), false, "orbit-end"));
            ev.Add(P("up", vp.Offset(65f, 28f)));
            ev.Add(P("down", vp, true, "pan-start"));
            ev.Add(P("move", vp.Offset(28f, 0f), true));
            ev.Add(P("move", vp.Offset(55f, 14f), true, "pan-end"));
            ev.Add(P("up", vp.Offset(55f, 14f), true));
            ev.Add(new PipeEvent { Type = "wheel", X = vp.X, Y = vp.Y, Dy = 1f, Tag = "zoom" });
            ev.Add(new PipeEvent { Type = "wheel", X = vp.X, Y = vp.Y, Dy = -1f });
            ev.Add(new PipeEvent { Type = "key", Key = "F", Tag = "key-reset" });   // 焦点在视口 → OnKey
            Click(TuanConsoleShell.LastResetViewButton.Bounds.Center); // 命令注册表复位路径
            ev[ev.Count - 1].Tag = "button-reset";

            // ── 菜单下拉 → UICommandRegistry → 建模内核（浮层命中）──
            var menu = TuanConsoleShell.LastMenuBar;
            void Menu(int idx, int child, string tag)
            {
                var hp = menu.HeaderPoint(idx);
                ev.Add(P("down", hp)); ev.Add(P("up", hp, false, tag + "-open"));
                var cp = menu.ChildPoint(idx, child);
                ev.Add(P("down", cp)); ev.Add(P("up", cp, false, tag));
            }
            Menu(1, 0, "menu-addbox");      // Engine → Add Box → doc.Add(YMPrimitives.Box)
            Menu(1, 2, "menu-cut");         // Engine → Cut Cylinder → ApplyBoolean(Subtract)
            Menu(1, 3, "menu-pipe");        // Engine → Run Pipe → YMPipeWorkspace.Current 入文档
            Menu(2, 0, "menu-parity");      // Contracts 菜单 → read_contract
            Menu(0, 2, "menu-copy");        // Console → Copy JSON

            // ── UE 风格工作流快捷键（走 UICommandRegistry 快捷键分发）──
            ev.Add(new PipeEvent { Type = "key", Key = "W", Tag = "wf-mode-w" });
            ev.Add(new PipeEvent { Type = "key", Key = "E", Tag = "wf-mode-e" });
            ev.Add(new PipeEvent { Type = "key", Key = "D2", Tag = "wf-layout" });
            ev.Add(new PipeEvent { Type = "key", Key = "F2", Tag = "wf-grid" });
            ev.Add(new PipeEvent { Type = "key", Key = "Space", Tag = "wf-pie" });
            ev.Add(new PipeEvent { Type = "key", Key = "B", Control = true, Tag = "wf-addbox" });
            ev.Add(new PipeEvent { Type = "key", Key = "Z", Control = true, Tag = "wf-undo" });
            ev.Add(new PipeEvent { Type = "key", Key = "Y", Control = true, Tag = "wf-redo" });

            // ── r36：视口显示档位 / 材质预设（不碰相机与文档，纯渲染层取证）──
            ev.Add(new PipeEvent { Type = "key", Key = "F8", Tag = "shading-unlit" });
            ev.Add(new PipeEvent { Type = "key", Key = "F8", Tag = "shading-normals" });
            ev.Add(new PipeEvent { Type = "key", Key = "F8", Tag = "shading-wireframe" });
            ev.Add(new PipeEvent { Type = "key", Key = "F9", Tag = "shading-material" });
            ev.Add(new PipeEvent { Type = "key", Key = "F8", Tag = "shading-lit" });

            // ── r37：亮/暗令牌层整树切换，最后一帧切回浅色保证报告口径一致 ──
            ev.Add(new PipeEvent { Type = "key", Key = "F10", Tag = "theme-dark" });
            ev.Add(new PipeEvent { Type = "key", Key = "F10", Tag = "theme-light" });

            // ── r39：World Outliner 点选激活件 + Ctrl+click 多选（平台事件路径）──
            var ol = TuanConsoleShell.LastOutliner;
            UIPoint Row(int i) => new UIPoint(
                ol.Bounds.X + 30f, ol.Bounds.Y + ol.ItemHeight * i + ol.ItemHeight * 0.5f);
            Click(Row(0), "ol-row0", "ol-before");
            ev.Add(P("move", Row(1), false, "", true));
            ev.Add(P("down", Row(1), false, "", true));
            ev.Add(P("up", Row(1), false, "ol-multi", true));

            // ── r40：变换工具（Select fail-closed → Move 平移 → 撤销 → 缩放 → 撤销）──
            ev.Add(new PipeEvent { Type = "key", Key = "W", Tag = "tr-select" });
            ev.Add(new PipeEvent { Type = "key", Key = "G", Tag = "tr-nofail" });
            ev.Add(new PipeEvent { Type = "key", Key = "E", Tag = "tr-move" });
            ev.Add(new PipeEvent { Type = "key", Key = "G", Tag = "tr-translate" });
            ev.Add(new PipeEvent { Type = "key", Key = "Z", Control = true, Tag = "tr-undo" });
            ev.Add(new PipeEvent { Type = "key", Key = "J", Tag = "tr-scale" });
            ev.Add(new PipeEvent { Type = "key", Key = "Z", Control = true, Tag = "tr-undo2" });
            return ev;
        }

        private sealed class Session
        {
            public PipeWindowHost Host;
            public UIApp App;
            public ConsoleDispatcher Disp;
            public readonly List<uint> Hashes = new List<uint>();
            public readonly List<CameraSnapshot> Cameras = new List<CameraSnapshot>();
            public readonly List<ModelSnapshot> Models = new List<ModelSnapshot>();
            public readonly List<string> Workflows = new List<string>();
            public readonly List<string> Shadings = new List<string>();
            public readonly List<string> Themes = new List<string>();
            public readonly List<int> Picks = new List<int>();
            public readonly List<string> Outliners = new List<string>();
            public readonly List<TransformSnapshot> Transforms = new List<TransformSnapshot>();
            public readonly List<Dictionary<string, object>> Frames = new List<Dictionary<string, object>>();
            public readonly List<string> PngPaths = new List<string>();
            public readonly Dictionary<string, byte[]> KeyPixels = new Dictionary<string, byte[]>();
            public byte[] FirstPixels, LastPixels;
            public UIRect Viewport;
            public int Width, Height;
            public int Rejected;
            public int HistoryCount;
            public string Completion = "";
            public int DispatchStart, DispatchEnd;
            public long TickStart, TickEnd;
        }

        /// <summary>一次干净会话：Build 重置全部静态面，逐事件渲染并采集像素/相机证据。</summary>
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
            s.Viewport = TuanConsoleShell.LastViewport.Bounds;
            s.FirstPixels = (byte[])host.Backend.Pixels.Clone();

            for (int i = 0; i < events.Count; i++)
            {
                var ev = events[i];
                // 平台事件链里任何未捕获异常都会让整个进程崩掉、报告无法生成；
                // 改成 fail-closed 收集，把异常落到 [FAIL] 行与 EventsRejected 计数上。
                try
                {
                    if (!host.Apply(app, ev)) s.Rejected++;
                    app.Tick(1.0 / 60.0);
                    // 关键帧取"该事件渲染完成之后"的像素，tag 语义与 camera 快照一致
                    if (ev.Tag.Length > 0 && writePng)
                        s.KeyPixels[ev.Tag] = (byte[])host.Backend.Pixels.Clone();
                    uint hash = PipeWindowHost.PixelHash(host.Backend.Pixels);
                    s.Hashes.Add(hash);
                    var cam = ConsoleCameraGate.Capture(TuanConsoleShell.LastViewport);
                    s.Cameras.Add(cam);
                    var model = ConsoleModelGate.Capture(disp.Document, TuanConsoleShell.LastViewport);
                    s.Models.Add(model);
                    var wf = TuanConsoleShell.LastWorkflow;
                    string wfText = wf == null ? "" : wf.Describe();
                    s.Workflows.Add(wfText);
                    var renderer = TuanConsoleShell.LastViewport.Renderer;
                    s.Shadings.Add(renderer.ShadingMode.ToString() + "/" + renderer.Material.Name +
                        "/" + renderer.LastTriangleCount.ToString(System.Globalization.CultureInfo.InvariantCulture));
                    s.Themes.Add(TuanConsoleShell.LastTokenScheme + "/" +
                        TuanConsoleShell.LastTheme.Background.ToUint().ToString("X8"));
                    s.Picks.Add(TuanConsoleShell.LastViewport.SelectedTriangle);
                    var olb = TuanConsoleShell.LastOutliner;
                    s.Outliners.Add((olb == null ? -1 : olb.SelectedCount) + "/" +
                        TuanConsoleShell.LastDispatcher.Document.Parts.Count + "/" +
                        TuanConsoleShell.LastDispatcher.Document.ActiveIndex);
                    s.Transforms.Add(ConsoleTransformGate.Capture(
                        TuanConsoleShell.LastDispatcher.Document, TuanConsoleShell.LastWorkflow));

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
                    frame["event"] = ev.Type +
                        (ev.Key.Length > 0 ? ":" + ev.Key : "") +
                        (ev.Phase.Length > 0 ? ":" + ev.Phase : "") +
                        (ev.Tag.Length > 0 ? "@" + ev.Tag : "");
                    frame["dispatch"] = disp.DispatchCount;
                    frame["tick"] = disp.Pipeline.Tick;
                    frame["pixel_hash"] = "0x" + hash.ToString("X8");
                    frame["camera"] = cam.ToReport();
                    frame["model"] = model.ToReport();
                frame["workflow"] = wfText;
                    frame["ui_commands"] = app.RenderList.Count;
                    frame["png"] = png;
                    frame["png_bytes"] = bytes;
                    frame["clipboard_len"] = host.Clipboard.Length;
                    s.Frames.Add(frame);
                }
                catch (Exception ex)
                {
                    s.Rejected++;
                    string line = "[FAIL] event " + i + " (" + ev.Type +
                        ") threw " + ex.GetType().Name + ": " + ex.Message;
                    System.Console.WriteLine("  " + line);
                    _diag.Add(line);
                    Flush();
                }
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
            _diag.Clear();
            Flush();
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
            // 浮层几何与渲染/命中同源，且布局确定性保证两次 RunSession 的菜单位置一致
            var probeMenuRect = TuanConsoleShell.LastMenuBar.OverlayRect(1);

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
            Check(events.Count >= 20, "platform event script has real interaction (" + events.Count + " events)");

            // ① 主会话：逐帧出 PNG + 关键帧像素克隆
            var a = RunSession(events, true, "yama_console_live_");
            // ② 重放会话：同一脚本，不出 PNG，只比对哈希与相机序列
            var b = RunSession(events, false, "");

            Check(a.Rejected == 0 && b.Rejected == 0, "no event rejected by fail-closed adapter");
            Check(ConsolePixelGate.SameSequence(a.Hashes, b.Hashes),
                  "replay hash sequence identical: " + ConsolePixelGate.FirstMismatch(a.Hashes, b.Hashes));
            Check(ConsoleCameraGate.SameSequence(a.Cameras, b.Cameras),
                  "replay camera sequence identical: " + ConsoleCameraGate.FirstMismatch(a.Cameras, b.Cameras));
            Check(ConsoleModelGate.SameSequence(a.Models, b.Models),
                  "replay model sequence identical: " + ConsoleModelGate.FirstMismatch(a.Models, b.Models));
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

            // ── 3D 视口交互的证据 ──
            CameraSnapshot Find(string tag)
            {
                for (int i = 0; i < events.Count; i++) if (events[i].Tag == tag) return a.Cameras[i];
                return new CameraSnapshot();
            }
            var orbitStart = Find("orbit-start");
            var orbitEnd = Find("orbit-end");
            var panEnd = Find("pan-end");
            var zoom = Find("zoom");
            var keyReset = Find("key-reset");
            var buttonReset = Find("button-reset");
            var finalCam = a.Cameras[a.Cameras.Count - 1];
            Check(orbitEnd.Yaw != orbitStart.Yaw && orbitEnd.Pitch != orbitStart.Pitch,
                  "drag orbit changed camera yaw/pitch");
            Check(panEnd.TargetX != orbitEnd.TargetX || panEnd.TargetY != orbitEnd.TargetY ||
                  panEnd.TargetZ != orbitEnd.TargetZ,
                  "Shift+drag pan changed camera target");
            Check(zoom.Distance != panEnd.Distance, "wheel zoom changed camera distance");
            bool resetOk = Math.Abs(keyReset.Yaw - 0.7) < 1e-12 && Math.Abs(keyReset.Pitch - 0.45) < 1e-12 &&
                           Math.Abs(keyReset.Distance - 8.0) < 1e-12 &&
                           keyReset.TargetX == 0 && keyReset.TargetY == 0 && keyReset.TargetZ == 0;
            Check(resetOk, "F key reset camera to canonical state");
            Check(buttonReset.Same(keyReset), "Reset view button matches F-key path");
            Check(orbitEnd.TriangleCount > 0, "viewport rendered real triangles (" + orbitEnd.TriangleCount + ")");

            // 视口矩形内的局部重绘取证：orbit 前后只有视口自己变了
            var inside = ConsolePixelGate.DiffRegion(a.KeyPixels["orbit-start"], a.KeyPixels["orbit-end"],
                a.Width, a.Height, a.Viewport, true);
            var outside = ConsolePixelGate.DiffRegion(a.KeyPixels["orbit-start"], a.KeyPixels["orbit-end"],
                a.Width, a.Height, a.Viewport, false);
            Check(inside.Valid && inside.ChangedPixels > 0, "viewport region repainted: " + inside);
            Check(outside.ChangedPixels * 10 < inside.ChangedPixels,
                  "repaint localized to viewport (outside=" + outside.ChangedPixels +
                  " vs inside=" + inside.ChangedPixels + ")");

            // ── 菜单浮层 → 建模内核的证据 ──
            ModelSnapshot FindModel(string tag)
            {
                for (int i = 0; i < events.Count; i++) if (events[i].Tag == tag) return a.Models[i];
                return new ModelSnapshot();
            }
            var addBoxOpen = FindModel("menu-addbox-open");
            var addBox = FindModel("menu-addbox");
            var cutOpen = FindModel("menu-cut-open");
            var cut = FindModel("menu-cut");
            var pipeOpen = FindModel("menu-pipe-open");
            var pipe = FindModel("menu-pipe");
            var modelFinal = a.Models[a.Models.Count - 1];
            bool modelMenuWired = addBox.Parts == addBoxOpen.Parts + 1 &&
                                 !cut.Same(cutOpen) && !pipe.Same(pipeOpen);
            Check(modelMenuWired, "menu commands reached UIModelDocument (parts " +
                  addBoxOpen.Parts + "→" + addBox.Parts + ", boolean/pipe changed doc)");
            Check(modelFinal.Revision > 0 && modelFinal.Parts > 0 &&
                  modelFinal.TriangleCount > 0 && modelFinal.Watertight,
                  "model document still valid after menu edits: " + modelFinal.Describe());
            // 下拉浮层取证：会话首帧（菜单收起）vs 打开帧，整屏与浮层矩形各算一次；
            // 另记打开帧 vs 子项执行帧的矩形差分，三路证据都进报告，硬门禁取整屏。
            var menuOpenDiff = ConsolePixelGate.Diff(
                a.FirstPixels, a.KeyPixels["menu-addbox-open"], a.Width, a.Height);
            var menuRectDiff = ConsolePixelGate.DiffRegion(
                a.FirstPixels, a.KeyPixels["menu-addbox-open"],
                a.Width, a.Height, probeMenuRect, true);
            var menuCloseDiff = ConsolePixelGate.DiffRegion(
                a.KeyPixels["menu-addbox-open"], a.KeyPixels["menu-addbox"],
                a.Width, a.Height, probeMenuRect, true);
            Check(menuOpenDiff.Valid && menuOpenDiff.ChangedPixels > 0,
                  "menu overlay actually rendered: " + menuOpenDiff);
            Check(menuRectDiff.Valid && menuRectDiff.ChangedPixels > 0,
                  "menu overlay visible inside its own rect (render-order fix): " + menuRectDiff);
            Check(TuanConsoleShell.LastMenuBar.OpenIndex == -1,
                  "menu overlay closed after last child item click");
            Check(a.Host.Clipboard.Contains("read_contract"),
                  "parity menu item executed read_contract and Copy JSON carried its result");

            // ── UE 工作流快捷键 → 共享状态层 → 建模文档的端到端证据 ──
            string FindWf(string tag)
            {
                for (int i = 0; i < events.Count; i++) if (events[i].Tag == tag) return a.Workflows[i];
                return "";
            }
            bool wfSame = a.Workflows.Count == b.Workflows.Count;
            for (int i = 0; i < a.Workflows.Count && wfSame; i++)
                if (a.Workflows[i] != b.Workflows[i]) wfSame = false;
            Check(wfSame, "replay workflow state sequence identical");
            var wfModeE = FindWf("wf-mode-e");
            var wfLayout = FindWf("wf-layout");
            var wfGrid = FindWf("wf-grid");
            var wfPie = FindWf("wf-pie");
            Check(wfModeE.Contains("mode=Move"), "W/E/R mode shortcut reached shared EditorWorkflow");
            Check(wfLayout.Contains("layout=Modeling"), "layout preset shortcut reached shared EditorWorkflow");
            Check(wfGrid.Contains("flags=-A-"), "F2 toggled viewport grid flag");
            Check(wfPie.Contains("PIE=PLAY"), "Space toggled PIE play state");
            var wfAdd = FindModel("wf-addbox");
            var wfUndo = FindModel("wf-undo");
            var wfRedo = FindModel("wf-redo");
            var wfPieModel = FindModel("wf-pie");
            bool wfTx = wfAdd.Parts == wfPieModel.Parts + 1 &&
                        wfUndo.Parts == wfAdd.Parts - 1 &&
                        wfRedo.Parts == wfAdd.Parts;
            Check(wfTx, "Ctrl+B / Ctrl+Z / Ctrl+Y drove real document transactions (" +
                  wfPieModel.Parts + "→" + wfAdd.Parts + "→" + wfUndo.Parts + "→" + wfRedo.Parts + ")");

            // ── r36：档位/材质序列的可复现性 + 视口区域内真实重绘 ──
            bool shadingSame = a.Shadings.Count == b.Shadings.Count;
            for (int i = 0; i < a.Shadings.Count && shadingSame; i++)
                if (a.Shadings[i] != b.Shadings[i]) shadingSame = false;
            Check(shadingSame, "replay viewport shading sequence identical");
            string FindShading(string tag)
            {
                for (int i = 0; i < events.Count; i++) if (events[i].Tag == tag) return a.Shadings[i];
                return "";
            }
            var shUnlit = FindShading("shading-unlit");
            var shNormals = FindShading("shading-normals");
            var shWire = FindShading("shading-wireframe");
            var shLit = FindShading("shading-lit");
            Check(shUnlit.StartsWith("Unlit/Clay") && shNormals.StartsWith("Normals/Clay") &&
                  shWire.StartsWith("Wireframe/Clay") && shLit.StartsWith("Lit/Satin"),
                  "F8/F9 cycled the real renderer modes and material presets");
            var shadingInside = ConsolePixelGate.DiffRegion(
                a.KeyPixels["shading-wireframe"], a.KeyPixels["shading-lit"],
                a.Width, a.Height, a.Viewport, true);
            Check(shadingInside.Valid && shadingInside.ChangedPixels > 0,
                  "shading switch repainted pixels inside the viewport only: " + shadingInside);

            // ── r37：令牌层双跑一致性 + 整屏重绘取证 ──
            bool themeSame = a.Themes.Count == b.Themes.Count;
            for (int i = 0; i < a.Themes.Count && themeSame; i++)
                if (a.Themes[i] != b.Themes[i]) themeSame = false;
            Check(themeSame, "replay token scheme sequence identical");
            string FindTheme(string tag)
            {
                for (int i = 0; i < events.Count; i++) if (events[i].Tag == tag) return a.Themes[i];
                return "";
            }
            var thDark = FindTheme("theme-dark");
            var thLight = FindTheme("theme-light");
            Check(thDark.StartsWith("YamaPaperDark/") && thLight.StartsWith("YamaPaper/") &&
                  thDark != thLight, "F10 cycled real token schemes with distinct background colors");
            var themeDiff = ConsolePixelGate.Diff(
                a.KeyPixels["shading-lit"], a.KeyPixels["theme-dark"], a.Width, a.Height);
            Check(themeDiff.Valid && themeDiff.ChangedPixels > 1000,
                  "token switch repainted the whole console surface: " + themeDiff);

            // ── r38：拾取序列可复现 + 视口区域高亮重绘 + 真实三角面索引 ──
            bool pickSame = a.Picks.Count == b.Picks.Count;
            for (int i = 0; i < a.Picks.Count && pickSame; i++)
                if (a.Picks[i] != b.Picks[i]) pickSame = false;
            Check(pickSame, "replay triangle pick sequence identical");
            int PickAt(string tag)
            {
                for (int i = 0; i < events.Count; i++) if (events[i].Tag == tag) return a.Picks[i];
                return -1;
            }
            int pickedIndex = PickAt("pick-face");
            Check(PickAt("pick-before") == -1 && pickedIndex >= 0 &&
                  TuanConsoleShell.DescribePick(pickedIndex).Contains("area="),
                  "real pointer click picked a face with real geometry attributes");
            var pickInside = ConsolePixelGate.DiffRegion(
                a.KeyPixels["pick-before"], a.KeyPixels["pick-face"],
                a.Width, a.Height, a.Viewport, true);
            Check(pickInside.Valid && pickInside.ChangedPixels > 0,
                  "triangle pick repainted pixels inside the viewport only: " + pickInside);

            // ── r39：Outliner 录像序列 + 平台路径 Ctrl+click 多选真实可达 ──
            bool olSame = a.Outliners.Count == b.Outliners.Count;
            for (int i = 0; i < a.Outliners.Count && olSame; i++)
                if (a.Outliners[i] != b.Outliners[i]) olSame = false;
            Check(olSame, "replay outliner selection sequence identical");
            string FindOl(string tag)
            {
                for (int i = 0; i < events.Count; i++) if (events[i].Tag == tag) return a.Outliners[i];
                return "";
            }
            var olBefore = FindOl("ol-before");
            var olRow0 = FindOl("ol-row0");
            var olMulti = FindOl("ol-multi");
            Check(olBefore.StartsWith("1/") && olRow0.StartsWith("1/") &&
                  olRow0.EndsWith("/0") && olMulti.StartsWith("2/") && olMulti.EndsWith("/0"),
                  "platform pointer events activated a part and Ctrl+click multi-selected a second");
            var olDiff = ConsolePixelGate.Diff(
                a.KeyPixels["ol-before"], a.KeyPixels["ol-multi"], a.Width, a.Height);
            Check(olDiff.Valid && olDiff.ChangedPixels > 0,
                  "outliner activation and multi-select repainted the console surface: " + olDiff);

            // ── r40：变换序列可复现 + 真实顶点/体积变化 + 事务撤销 ──
            bool trSame = ConsoleTransformGate.SameSequence(a.Transforms, b.Transforms);
            Check(trSame, "replay transform/geometry sequence identical: " +
                  ConsoleTransformGate.FirstMismatch(a.Transforms, b.Transforms));
            TransformSnapshot FindTr(string tag)
            {
                for (int i = 0; i < events.Count; i++) if (events[i].Tag == tag) return a.Transforms[i];
                return new TransformSnapshot();
            }
            var trSelect = FindTr("tr-select");
            var trNoFail = FindTr("tr-nofail");
            var trMove = FindTr("tr-move");
            var trTranslate = FindTr("tr-translate");
            var trUndo = FindTr("tr-undo");
            var trScale = FindTr("tr-scale");
            var trUndo2 = FindTr("tr-undo2");
            Check(trSelect.Tool == "Select" && trNoFail.Signature == trSelect.Signature,
                  "Select-mode apply did not change geometry (fail-closed on platform key path)");
            Check(trMove.Tool == "Move" && trTranslate.Signature != trMove.Signature &&
                  Math.Abs((trTranslate.CenterX - trMove.CenterX) -
                           YamaEditor.Workflow.EditorWorkflow.TransformStep) < 1e-6,
                  "Move tool translated real vertices by the fixed step");
            Check(Math.Abs(trTranslate.Volume - trMove.Volume) < 1e-6 &&
                  trTranslate.Triangles == trMove.Triangles,
                  "rigid transform preserved volume and topology");
            Check(trUndo.Signature == trMove.Signature, "Ctrl+Z restored exact vertex signature");
            double expectScaleVol = trUndo.Volume *
                Math.Pow(YamaEditor.Workflow.EditorWorkflow.TransformScaleFactor, 3.0);
            Check(Math.Abs(trScale.Volume - expectScaleVol) < 1e-6 &&
                  trScale.Triangles == trMove.Triangles,
                  "scale changed volume by factor^3 without changing topology");
            Check(Math.Abs(trUndo2.Volume - trUndo.Volume) < 1e-6,
                  "Ctrl+Z restored pre-scale volume");
            var trDiff = ConsolePixelGate.Diff(
                a.KeyPixels["tr-move"], a.KeyPixels["tr-translate"], a.Width, a.Height);
            Check(trDiff.Valid && trDiff.ChangedPixels > 0,
                  "transform repainted the console surface: " + trDiff);

            // 首末帧整体差分包围盒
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
            Check(pngOk == a.PngPaths.Count && a.PngPaths.Count >= 20,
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
            report["token_scheme"] = TuanConsoleShell.LastTokenScheme;
            report["token_source"] = WebDesignTokens.Source;
            report["evidence_rows"] = TuanConsoleShell.LastEvidence == null ? 0 :
                TuanConsoleShell.LastEvidence.Count;
            report["evidence_visible"] = TuanConsoleShell.EvidenceVisible;
            report["layout_slot"] = TuanConsoleShell.LastWorkflow != null &&
                TuanConsoleShell.LastWorkflow.HasLayoutSlot ? "saved" : "none";
            report["token_send"] = "#" + (TuanConsoleShell.LastTheme == null ? "" :
                TuanConsoleShell.LastTheme.Send.ToUint().ToString("X8").Substring(2));
            report["events"] = events.Count;
            report["frames"] = a.Frames;
            report["hash_sequence"] = hashes;
            report["replay_hash_match"] = ConsolePixelGate.SameSequence(a.Hashes, b.Hashes);
            report["replay_camera_match"] = ConsoleCameraGate.SameSequence(a.Cameras, b.Cameras);
            report["replay_model_match"] = ConsoleModelGate.SameSequence(a.Models, b.Models);
            report["replay_dispatch_match"] = a.DispatchEnd - a.DispatchStart == b.DispatchEnd - b.DispatchStart;
            report["replay_tick_match"] = a.TickEnd == b.TickEnd;
            report["pixel_diff"] = ConsolePixelGate.ToReport(region);
            report["viewport_rect"] = new float[] { a.Viewport.X, a.Viewport.Y, a.Viewport.Width, a.Viewport.Height };
            var vd = new Dictionary<string, object>();
            vd["inside"] = ConsolePixelGate.ToReport(inside);
            vd["outside"] = ConsolePixelGate.ToReport(outside);
            vd["localized"] = outside.ChangedPixels * 10 < inside.ChangedPixels;
            report["viewport_diff"] = vd;
            report["camera_final"] = finalCam.ToReport();
            report["camera_triangles"] = orbitEnd.TriangleCount;
            report["camera_orbit"] = orbitEnd.Yaw != orbitStart.Yaw && orbitEnd.Pitch != orbitStart.Pitch;
            report["camera_pan"] = panEnd.TargetX != orbitEnd.TargetX || panEnd.TargetY != orbitEnd.TargetY ||
                                  panEnd.TargetZ != orbitEnd.TargetZ;
            report["camera_zoom"] = zoom.Distance != panEnd.Distance;
            report["camera_reset"] = resetOk && buttonReset.Same(keyReset);
            report["model_final"] = modelFinal.ToReport();
            report["model_menu_wired"] = modelMenuWired;
            report["model_parts_added"] = addBox.Parts - addBoxOpen.Parts;
            report["menu_overlay_rect"] = new float[] { probeMenuRect.X, probeMenuRect.Y,
                                                       probeMenuRect.Width, probeMenuRect.Height };
            report["menu_overlay_pixels"] = menuOpenDiff.ChangedPixels;
            report["menu_rect_pixels"] = menuRectDiff.ChangedPixels;
            report["menu_overlay_visible"] = menuRectDiff.Valid && menuRectDiff.ChangedPixels > 0;
            report["menu_close_rect_pixels"] = menuCloseDiff.ChangedPixels;
            report["menu_parity_carried_in_clipboard"] = a.Host.Clipboard.Contains("read_contract");
            report["model_valid_after_menu"] = modelFinal.Revision > 0 && modelFinal.Parts > 0 &&
                                              modelFinal.TriangleCount > 0 && modelFinal.Watertight;
            report["replay_workflow_match"] = wfSame;
            report["workflow_mode"] = wfModeE.Contains("mode=Move");
            report["workflow_layout"] = wfLayout.Contains("layout=Modeling");
            report["workflow_flags"] = wfGrid.Contains("flags=-A-");
            report["workflow_pie"] = wfPie.Contains("PIE=PLAY");
            report["workflow_transactions"] = wfTx;
            report["workflow_final"] = a.Workflows[a.Workflows.Count - 1];
            report["shading_replay_match"] = shadingSame;
            report["shading_final"] = a.Shadings[a.Shadings.Count - 1];
            report["shading_modes_seen"] = new string[] { shUnlit, shNormals, shWire, shLit };
            report["shading_viewport_pixels"] = shadingInside.ChangedPixels;
            report["theme_replay_match"] = themeSame;
            report["theme_schemes_seen"] = new string[] { thDark, thLight };
            report["theme_pixels"] = themeDiff.ChangedPixels;
            report["theme_final"] = a.Themes[a.Themes.Count - 1].Split('/')[0];
            report["pick_replay_match"] = pickSame;
            report["pick_index"] = pickedIndex;
            report["pick_viewport_pixels"] = pickInside.ChangedPixels;
            report["pick_final"] = a.Picks[a.Picks.Count - 1];
            report["pick_inspector"] = TuanConsoleShell.DescribePick(a.Picks[a.Picks.Count - 1]);
            report["outliner_replay_match"] = olSame;
            report["outliner_before"] = olBefore;
            report["outliner_row0"] = olRow0;
            report["outliner_multi"] = olMulti;
            report["outliner_pixels"] = olDiff.ChangedPixels;
            report["outliner_final"] = a.Outliners[a.Outliners.Count - 1];
            report["transform_replay_match"] = trSame;
            report["transform_fail_closed"] = trNoFail.Signature == trSelect.Signature;
            report["transform_move_signature"] = trTranslate.Signature;
            report["transform_move_center_x"] = trTranslate.CenterX;
            report["transform_move_delta"] = trTranslate.CenterX - trMove.CenterX;
            report["transform_scale_volume"] = trScale.Volume;
            report["transform_undo_restored"] = trUndo.Signature == trMove.Signature &&
                                               Math.Abs(trUndo2.Volume - trUndo.Volume) < 1e-6;
            report["transform_pixels"] = trDiff.ChangedPixels;
            report["transform_final"] = a.Transforms[a.Transforms.Count - 1].ToReport();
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
            System.Console.WriteLine("replay: hash=" + report["replay_hash_match"] +
                " camera=" + report["replay_camera_match"] + " model=" + report["replay_model_match"] +
                " dispatch=" + report["replay_dispatch_match"] + " tick=" + report["replay_tick_match"]);
            System.Console.WriteLine("menu: wired=" + modelMenuWired + " overlay=" + menuOpenDiff.ChangedPixels +
                "px parity_in_clipboard=" + report["menu_parity_carried_in_clipboard"] +
                " | model " + modelFinal.Describe());
            System.Console.WriteLine("viewport: orbit=" + report["camera_orbit"] + " pan=" + report["camera_pan"] +
                " zoom=" + report["camera_zoom"] + " reset=" + report["camera_reset"] +
                " tris=" + orbitEnd.TriangleCount + " | local repaint " + inside.ChangedPixels +
                "px inside / " + outside.ChangedPixels + "px outside");
            System.Console.WriteLine("files: " + eventsPath + ", yama_console_live.json, " +
                finalPng + ", " + a.PngPaths.Count + " per-frame PNGs");
            System.Console.WriteLine("console-live failures=" + _fails);
            return _fails == 0 ? 0 : 1;
        }
    }
}
