using YamaModel.Boolean;
using YamaModel.Core;
using YamaModel.Primitives;
using YamaModel.Pipe;
using YamaModel.Implicit;
using YamaUI.Animation;
using YamaUI.Controls;
using YamaUI.Core;
using YamaUI.Immediate;
using YamaUI.Input;
using YamaUI.Layout;
using YamaUI.Modeling;
using YamaUI.Platform;
using YamaUI.Rendering;
using YamaUI.Text;

namespace YamaUI.Demo
{
    public static class IterChecks
    {
        private static int _checks;
        private static int _fails;
        private static void Check(bool ok, string what)
        {
            _checks++;
            if (!ok) { _fails++; System.Console.WriteLine("  [FAIL] " + what); }
        }

        public static int RunAll()
        {
            _checks = 0; _fails = 0;
            Round1(); Round2(); Round3(); Round4(); Round6(); Round7(); Round8(); Round9(); Round10(); Round11(); Round12();
            System.Console.WriteLine("iter-checks=" + _checks + " failures=" + _fails);
            return _fails;
        }

        /// <summary>零标称字号的自定义字体提供者：用于暴露合批器的除零路径。</summary>
        private sealed class ZeroFontProvider : IUIFontProvider
        {
            public string Name => "zero";
            public float NominalSize => 0f;
            public float GlyphHeight => 7f;
            public float Advance => 6f;
            public int TextureId => 7;
            public UIGlyphMetrics GetGlyph(char c) => new UIGlyphMetrics { Width = 5f, Height = 7f, UV = new UIRect(0, 0, 1, 1) };
            public float Measure(string text) => text == null ? 0f : text.Length * 6f;
        }

        // ---------- 轮 8：高危回归（红队） ----------
        private static void Round8()
        {
            System.Console.WriteLine("-- iter8: high-risk regression (red team) --");
            var list = new UIRenderList();
            list.PushClip(new UIRect(0, 0, 100, 100));
            list.PushClip(new UIRect(10, 10, 50, 50));
            list.FillRect(new UIRect(20, 20, 5, 5), UIColor.White);
            list.PopClip();
            list.FillRect(new UIRect(20, 20, 5, 5), UIColor.White);
            var cb = new UICommandBuffer();
            new UIRenderBatcher().Compile(list, cb);
            UIRect lastClip = cb.Batches.Count > 0 ? cb.Batches[cb.Batches.Count - 1].Clip : new UIRect();
            Check(System.Math.Abs(lastClip.Width - 100f) < 0.01f,
                "HR-1 nested clip pop restores parent clip (GPU batcher)");

            list.Clear();
            list.PushOpacity(0.5f);
            list.PushOpacity(0.5f);
            list.FillRect(new UIRect(0, 0, 10, 10), UIColor.White);
            list.PopOpacity();
            list.FillRect(new UIRect(20, 0, 10, 10), UIColor.White);
            cb = new UICommandBuffer();
            new UIRenderBatcher().Compile(list, cb);
            float lastOpacity = cb.Batches.Count > 0 ? cb.Batches[cb.Batches.Count - 1].Opacity : -1f;
            Check(System.Math.Abs(lastOpacity - 0.5f) < 0.001f,
                "HR-2 nested opacity pop restores parent opacity (GPU batcher)");

            list.Clear();
            list.DrawText("AB", new UIPoint(0, 0), UIColor.White, 7f);
            cb = new UICommandBuffer();
            new UIRenderBatcher { Font = new ZeroFontProvider() }.Compile(list, cb);
            bool finite = true;
            for (int i = 0; i < cb.Vertices.Count; i++)
            {
                var v = cb.Vertices.Get(i);
                if (float.IsNaN(v.X) || float.IsInfinity(v.X) || float.IsNaN(v.U) || float.IsInfinity(v.U))
                { finite = false; break; }
            }
            Check(finite, "HR-3 zero nominal-size font provider yields finite GPU vertices");

            // HR-12：多余的 PopClip/PopOpacity 不得产生悬空命令（命令流栈保护）。
            list.Clear();
            list.PopClip(); list.PopClip(); list.PopOpacity(); list.PopOpacity();
            list.FillRect(new UIRect(0, 0, 4, 4), UIColor.White);
            Check(list.Count == 1 && list.ClipDepth == 0,
                "HR-12 extra clip/opacity pops emit no dangling commands");

            var cam = new YamaUI.Modeling.YM3DCamera { Fov = 0.0 };
            YamaUI.Core.UIPoint sp; double depth;
            bool ok = cam.Project(new YMVector3(0, 0, 0), new UIRect(0, 0, 200, 100), out sp, out depth);
            Check(!ok || (!float.IsNaN(sp.X) && !float.IsInfinity(sp.X)),
                "HR-4 camera Fov=0 does not emit infinite screen coordinates");
        }

        // ---------- 轮 9：帧录制 / 回放 ----------
        private static void Round9()
        {
            System.Console.WriteLine("-- iter9: UI frame replay --");
            var frame = new UIRenderList();
            frame.PushClip(new UIRect(0, 0, 200, 100));
            frame.FillRect(new UIRect(1, 2, 30, 40), UIColor.FromArgb(255, 10, 20, 30));
            frame.PushOpacity(0.5f);
            frame.DrawText("OK", new UIPoint(4, 5), UIColor.White, 7f);
            frame.FillTriangle(new UIPoint(0, 0), new UIPoint(9, 0), new UIPoint(0, 9), UIColor.White);
            frame.PopOpacity();
            frame.PopClip();
            string json = UIFrameReplay.Capture(frame);
            Check(json.Contains("\"yama-ui-frame\""), "HR-13 frame capture emits kind tag");
            Check(UIFrameReplay.TryReplay(json, out var back), "HR-13 frame replay parses");
            Check(back.Count == frame.Count && back.CountBatches() == frame.CountBatches(),
                "HR-13 replay preserves command / batch counts");
            Check(UIFrameReplay.Capture(back) == json, "HR-13 capture-replay-capture is byte-identical");
            Check(UIFrameReplay.Describe(json).Contains("commands=" + frame.Count),
                "HR-13 describe gives AI-readable frame stats");
            Check(!UIFrameReplay.TryReplay("{\"kind\":\"bogus\"}", out _) &&
                  !UIFrameReplay.TryReplay("not json", out _),
                "HR-14 malformed frame rejected without throwing");
        }

        // ---------- 轮 10：帧回放像素出图 / 帧差分 ----------
        private static void Round10()
        {
            System.Console.WriteLine("-- iter10: frame render / diff --");
            var f = new UIRenderList();
            f.PushClip(new UIRect(0, 0, 32, 24));
            f.FillRect(new UIRect(0, 0, 32, 24), UIColor.FromRgb(20, 24, 32));
            f.FillRect(new UIRect(2, 2, 8, 6), UIColor.White);
            f.PopClip();
            string a = UIFrameReplay.Capture(f);
            var g = new UIRenderList();
            g.PushClip(new UIRect(0, 0, 32, 24));
            g.FillRect(new UIRect(0, 0, 32, 24), UIColor.FromRgb(20, 24, 32));
            g.FillRect(new UIRect(2, 2, 8, 6), UIColor.White);
            g.DrawText("X", new UIPoint(12, 4), UIColor.White, 7f);
            g.PopClip();
            string b = UIFrameReplay.Capture(g);

            byte[] ppm = UIFrameReplay.RenderToPpm(a, 32, 24);
            Check(ppm.Length == 32 * 24 * 3 + "P6\n32 24\n255\n".Length,
                "HR-15 replay renders a correctly-sized PPM frame");
            Check(ppm.Length > 0 && ppm[0] == (byte)'P' && ppm[1] == (byte)'6',
                "HR-15 replay PPM has P6 magic");
            // 白色矩形区域确实被光栅写出（非纯清屏色）
            int idx = ("P6\n32 24\n255\n").Length + (4 * 32 + 4) * 3;
            Check(idx + 2 < ppm.Length && ppm[idx] > 200 && ppm[idx + 1] > 200 && ppm[idx + 2] > 200,
                "HR-15 replay pixels show the recorded fill command");
            Check(UIFrameReplay.RenderToPpm("bad", 32, 24).Length == 0,
                "HR-16 invalid frame renders empty PPM without throwing");

            var d = UIFrameReplay.Diff(a, b);
            Check(d.Valid && d.Changed && d.CommandsA == f.Count && d.CommandsB == g.Count &&
                  d.CommandsB == d.CommandsA + 1 && d.OpDelta.Contains("DrawText"),
                "HR-17 frame diff detects the added DrawText command");
            Check(!UIFrameReplay.Diff(a, a).Changed && !UIFrameReplay.Diff("bad", b).Valid,
                "HR-17 identical frames unchanged / malformed diff rejected");
        }

        // ---------- 轮 11：确定性 fuzz 红队（命令流 / 帧录制 / 出图） ----------
        private static void Round11()
        {
            System.Console.WriteLine("-- iter11: deterministic fuzz (red team) --");
            uint seed = 0x1234567u;
            System.Func<int> next = () => { seed = seed * 1664525u + 1013904223u; return (int)((seed >> 16) & 0x7FFF); };
            // HR-33：随机命令流（含极端值 / 非有限值）不得让录制、回放或离线出图抛异常
            bool safe = true; int frames = 0;
            for (int f = 0; f < 120 && safe; f++)
            {
                var list = new UIRenderList();
                int n = 6 + next() % 24;
                for (int i = 0; i < n; i++)
                {
                    int op = next() % 10;
                    float x = (float)(next() % 400 - 100), y = (float)(next() % 300 - 80);
                    float w = (float)(next() % 90), h = (float)(next() % 70);
                    switch (op)
                    {
                        case 0: list.PushClip(new UIRect(x, y, w, h)); break;
                        case 1: list.PopClip(); break;
                        case 2: list.PushOpacity((float)(next() % 100) / 100f); break;
                        case 3: list.PopOpacity(); break;
                        case 4: list.FillRect(new UIRect(x, y, w, h), UIColor.White); break;
                        case 5: list.DrawText("fuzz", new UIPoint(x, y), UIColor.White, 7f); break;
                        case 6: list.FillTriangle(new UIPoint(x, y), new UIPoint(x + w, y), new UIPoint(x, y + h), UIColor.White); break;
                        case 7: list.DrawLine(new UIPoint(x, y), new UIPoint(x + w, y + h), UIColor.White); break;
                        case 8: list.FillRoundedRect(new UIRect(x, y, w, h), UIColor.White, (float)(next() % 20)); break;
                        default: list.DrawImage(next() % 4, new UIRect(x, y, w, h), new UIRect(0, 0, 1, 1), UIColor.White); break;
                    }
                }
                try
                {
                    string json = UIFrameReplay.Capture(list);
                    if (!UIFrameReplay.TryReplay(json, out var back)) { safe = false; break; }
                    if (UIFrameReplay.Capture(back) != json) { safe = false; break; }
                    byte[] ppm = UIFrameReplay.RenderToPpm(json, 64, 48);
                    if (ppm.Length == 0 || ppm[0] != (byte)'P') { safe = false; break; }
                    var d = UIFrameReplay.Diff(json, json);
                    if (!d.Valid || d.Changed) { safe = false; break; }
                    frames++;
                }
                catch (System.Exception) { safe = false; break; }
            }
            Check(safe && frames == 120, "HR-33 120 fuzz frames: capture/replay/render/diff all safe");

            // HR-34：非有限数值命令不得污染 JSON 帧（NaN/Infinity 必须被净化而非抛异常）
            bool finiteSafe = false;
            try
            {
                var bad = new UIRenderList();
                bad.FillRect(new UIRect(float.NaN, 0, 10, 10), UIColor.White);
                bad.DrawLine(new UIPoint(0, 0), new UIPoint(float.PositiveInfinity, 1), UIColor.White);
                bad.PushOpacity(float.NaN);
                bad.PopOpacity();
                string j = UIFrameReplay.Capture(bad);
                finiteSafe = UIFrameReplay.TryReplay(j, out var b2) &&
                             UIFrameReplay.Capture(b2) == j &&
                             !j.Contains("NaN") && !j.Contains("Infinity");
            }
            catch (System.Exception) { finiteSafe = false; }
            Check(finiteSafe, "HR-34 non-finite command fields sanitized into finite frame JSON");
        }

        // ---------- 轮 12：输入路由确定性 fuzz 红队 ----------
        private static void Round12()
        {
            System.Console.WriteLine("-- iter12: input router fuzz (red team) --");
            var host = new UIHeadlessHost { ClientSize = new UISize(200f, 140f) };
            var root = new UIPanel(new UIAbsoluteLayout());
            var b1 = new UIButton("A") { Focusable = true };
            UIAbsoluteLayout.SetPosition(b1, 10f, 10f); b1.Width = 50f; b1.Height = 24f;
            var b2 = new UIButton("B") { Focusable = true };
            UIAbsoluteLayout.SetPosition(b2, 80f, 10f); b2.Width = 50f; b2.Height = 24f;
            var tb = new UITextBox("") { Focusable = true };
            UIAbsoluteLayout.SetPosition(tb, 10f, 60f); tb.Width = 120f; tb.Height = 24f;
            root.Add(b1); root.Add(b2); root.Add(tb);
            root.Measure(new UISize(200f, 140f));
            root.Arrange(new UIRect(0, 0, 200f, 140f));
            var router = new UIInputRouter(root, host);
            var flat = new System.Collections.Generic.HashSet<UIElement>(UITree.Flatten(root));

            uint seed = 0x9e3779b9u;
            System.Func<int> next = () => { seed = seed * 1664525u + 1013904223u; return (int)((seed >> 16) & 0x7FFF); };
            bool safe = true; int steps = 0;
            for (int s = 0; s < 240 && safe; s++)
            {
                try
                {
                    int op = next() % 12;
                    int pid = 1 + next() % 3;
                    float x = (float)(next() % 260 - 30), y = (float)(next() % 180 - 20);
                    var pe = new UIPointerEventArgs { Position = new UIPoint(x, y), PointerId = pid, Button = 1 };
                    switch (op)
                    {
                        case 0: router.PointerDown(pe); break;
                        case 1: router.PointerMove(pe); break;
                        case 2: router.PointerUp(pe); break;
                        case 3: router.Wheel(new UIWheelEventArgs { Position = new UIPoint(x, y), DeltaY = 1f }); break;
                        case 4: router.KeyDown(new UIKeyEventArgs { Key = (UIKey)(next() % 120) }); break;
                        case 5: router.KeyUp(new UIKeyEventArgs { Key = UIKey.A }); break;
                        case 6: router.TextInput(new UITextEventArgs { Text = "x" }); break;
                        case 7: router.Capture(pid, b1); break;
                        case 8: router.ReleaseCapture(pid); break;
                        case 9: router.Capture(pid, b2); break;
                        case 10: router.PointerDown(new UIPointerEventArgs { Position = new UIPoint(-999, -999), PointerId = pid, Button = 1 }); break;
                        default: router.Advance(0.016); break;
                    }
                    router.Advance(0.016);
                    var f = router.Focus.Focused;
                    if (f != null && !flat.Contains(f)) { safe = false; break; }
                    steps++;
                }
                catch (System.Exception) { safe = false; break; }
            }
            Check(safe && steps == 240, "HR-39 240 input-router fuzz steps safe (focus stays in tree)");

            // HR-40：所有指针抬起后捕获必须清空，hover 与命中测试一致
            for (int pid = 1; pid <= 3; pid++)
                router.PointerUp(new UIPointerEventArgs { Position = new UIPoint(85f, 20f), PointerId = pid, Button = 1 });
            var hp = new UIPoint(85f, 20f);
            router.PointerMove(new UIPointerEventArgs { Position = hp, PointerId = 1 });
            Check(router.Hovered == root.HitTest(hp),
                "HR-40 captures released after all pointers up (hover == hit test)");

            // HR-41 / HR-L：PointerDown 落空时必须清掉同一 pointerId 的旧捕获，
            // 否则后续 PointerMove 会被旧捕获元素"粘住"（输入状态泄漏）。
            router.Capture(9, b1);
            router.PointerDown(new UIPointerEventArgs { Position = new UIPoint(999f, 999f), PointerId = 9, Button = 1 });
            router.PointerMove(new UIPointerEventArgs { Position = hp, PointerId = 9 });
            Check(router.Hovered == root.HitTest(hp),
                "HR-41 missed PointerDown clears stale capture (no sticky pointer)");
            router.PointerUp(new UIPointerEventArgs { Position = hp, PointerId = 9, Button = 1 });
        }

        // ---------- 轮 1：渲染管线 ----------
        private static void Round1()
        {
            System.Console.WriteLine("-- iter1: render pipeline --");
            var vb = new UIVertexBuffer();
            vb.AddQuad(new UIRect(0, 0, 10, 10), UIColor.White, new UIRect(0, 0, 1, 1));
            Check(vb.Count == 6, "quad -> 6 vertices");
            Check(vb.Get(1).X == 10f && vb.Get(5).V == 1f, "quad uv/pos layout");
            vb.Clear(); Check(vb.Count == 0 && vb.Capacity >= 6, "vertex buffer reuse");

            var list = new UIRenderList();
            list.FillRect(new UIRect(0, 0, 10, 10), UIColor.FromRgb(255, 0, 0));
            list.FillRect(new UIRect(20, 0, 10, 10), UIColor.FromRgb(0, 255, 0));
            var cb = new UICommandBuffer();
            new UIRenderBatcher().Compile(list, cb);
            Check(cb.BatchCount == 1, "adjacent fills merged into 1 batch");
            Check(cb.VertexCount == 12, "two quads -> 12 vertices");

            list.Clear();
            list.PushClip(new UIRect(0, 0, 100, 100));
            list.FillRect(new UIRect(0, 0, 10, 10), UIColor.White);
            list.PopClip();
            list.DrawText("AB", new UIPoint(0, 0), UIColor.White, 7f);
            new UIRenderBatcher().Compile(list, cb);
            // 合批器按「连续同类型 + 同裁剪/透明度/纹理」合并：clip 切换不额外拆批，
            // 文本两字形合为 1 批；共 2 批、18 顶点（渲染数据量断言保持不变）。
            Check(cb.BatchCount == 2, "clip change + text -> 2 batches");
            Check(cb.VertexCount == 6 + 12, "text emits one quad per glyph");

            var rec = new UINullGpuRecorder();
            var gpu = new UIGpuBackend(rec);
            gpu.Begin(new UISize(200, 100));
            gpu.Execute(list);
            gpu.End();
            Check(rec.Frames == 1 && rec.Batches == 2 && rec.Vertices == 18, "gpu recorder seam");

            var dirty = new UIDirtyRects();
            dirty.Add(new UIRect(0, 0, 10, 10));
            dirty.Add(new UIRect(5, 5, 10, 10));
            dirty.Merge();
            Check(dirty.Count == 1 && System.Math.Abs(dirty.TotalArea() - 225f) < 0.01f, "dirty rect merge");
            dirty.Clip(new UIRect(0, 0, 8, 8));
            Check(System.Math.Abs(dirty.TotalArea() - 64f) < 0.01f, "dirty rect clip");

            var atlas = new UIFontAtlas();
            Check(atlas.Count == 1 && atlas.Default.Name == "YamaBitmap5x7", "font atlas default");
            var g = atlas.Default.GetGlyph('A');
            Check(g.UV.Width > 0f && g.UV.Right <= 1.0001f && g.Advance == 6f, "glyph uv metrics");
            Check(atlas.ByTexture(1) == atlas.Default, "atlas texture lookup");
        }

        // ---------- 轮 2：数据密集控件与绑定 ----------
        private static void Round2()
        {
            System.Console.WriteLine("-- iter2: data controls & binding --");
            var lv = new UIListView { ItemHeight = 20f };
            for (int i = 0; i < 1000; i++) lv.AddItem("item " + i);
            lv.Measure(new UISize(300, 200));
            lv.Arrange(new UIRect(0, 0, 300, 200));
            Check(lv.VisibleCount <= 11, "virtualized list only lays out visible rows");
            lv.ScrollTo(500);
            Check(lv.FirstVisible == 500, "list scroll to index");

            var model = new UIObservable();
            model.Set("hp", 100);
            int notified = 0;
            var binding = new UIBinding(model, "hp", v => notified++);
            Check(binding.IsAttached, "binding attached");
            model.Set("hp", 80);
            Check(notified == 1 && (int)model.Get("hp") == 80, "observable binding");

            var tv = new UITreeView();
            var root = new UITreeNode("Root");
            root.Children.Add(new UITreeNode("Child"));
            tv.Nodes.Add(root);
            root.IsExpanded = true;
            Check(tv.FlattenVisible().Count == 2, "tree expand flatten");

            var grid = new UIDataGrid();
            grid.Columns.Add(new UIGridColumn("Name", 120f));
            grid.Columns.Add(new UIGridColumn("Size", 80f));
            grid.AddRow(new string[] { "a", "10" });
            grid.AddRow(new string[] { "b", "2" });
            grid.SortBy(1, true); // 第二参数 ascending=true：数值 2 < 10
            Check((string)grid.Rows[0].Cells[1] == "2", "data grid sort");
        }

        // ---------- 轮 3：即时模式前端 ----------
        private static void Round3()
        {
            System.Console.WriteLine("-- iter3: immediate frontend --");
            var im = new UIImmediate();
            im.BeginFrame(new UISize(400, 300), new UIPoint(50, 43), true);
            im.BeginPanel("Tools", new UIRect(0, 0, 200, 200));
            bool clicked = im.Button("Apply");
            Check(clicked, "immediate button click edge");
            im.Slider("Exposure", 0.3f, 0f, 1f);
            im.Text("FPS 60");
            im.EndPanel();
            var list = im.EndFrame();
            Check(list.Count > 8, "immediate frame emits commands");
            Check(im.WidgetCount > 0, "immediate widget ids stable");
            im.BeginFrame(new UISize(400, 300), new UIPoint(50, 43), false);
            im.BeginPanel("Tools", new UIRect(0, 0, 200, 200));
            bool clicked2 = im.Button("Apply");
            im.EndPanel();
            im.EndFrame();
            Check(!clicked2, "button click is one-frame edge");
            Check(im.PeekState("Tools/Apply") != null, "widget state persisted across frames");
        }

        // ---------- 轮 4：平台/本地化/无障碍/收尾 ----------
        private static void Round4()
        {
            System.Console.WriteLine("-- iter4: platform, i18n, a11y --");
            var loc = new UILocalization("en");
            loc.Set("en", "hello", "Hello");
            Check(loc.Get("hello") == "Hello", "localization lookup");
            Check(loc.Get("missing", "fallback") == "fallback", "localization fallback");
            loc.CurrentCulture = "zh";
            Check(loc.Get("hello") == "Hello", "localization culture fallback to default");

            var a11y = new UIAccessibility();
            var panel = new UIPanel();
            a11y.Attach(panel, UIAccessibilityRole.Pane, "Scene outliner");
            Check(a11y.Describe(panel).Contains("Scene outliner"), "a11y metadata");

            var commands = new UICommandRegistry();
            int fired = 0;
            commands.Register("Save", new UIKeyEventArgs { Key = UIKey.S, Control = true }, () => fired++);
            Check(commands.TryExecute(new UIKeyEventArgs { Key = UIKey.S, Control = true }) && fired == 1, "command shortcut");

            var adapter = new UIPlatformEventAdapter();
            Check(adapter.MapKey('a') == UIKey.A && adapter.MapKey('\r') == UIKey.Enter, "platform key mapping");
            var trans = new UITransition(0f, 100f, 1.0, UIEaseKind.Linear);
            trans.Tick(0.25);
            Check(System.Math.Abs(trans.Value - 25f) < 0.01f && !trans.IsCompleted, "transition tick");
            trans.Tick(1.0);
            Check(trans.IsCompleted && System.Math.Abs(trans.Value - 100f) < 0.01f, "transition complete");

            var eb = new UIEventBus();
            int got = 0;
            eb.Subscribe<UIValueEventArgs>("value", e => got++);
            eb.Publish("value", new UIValueEventArgs { NewValue = 1 });
            Check(got == 1, "event bus");
        }

        // ---------- 轮 6：内置建模内核与 UI/引擎接线 ----------
        private static void Round6()
        {
            System.Console.WriteLine("-- iter6: 3D viewport, RHI bridge, model commands --");
            var list = new UIRenderList();
            list.FillTriangle(new UIPoint(0, 0), new UIPoint(10, 0), new UIPoint(0, 10), UIColor.White);
            var sw = new UISoftwareBackend { ClearColor = UIColor.Black };
            sw.Begin(new UISize(12, 12)); sw.Execute(list);
            Check(sw.PixelsWritten > 30, "software backend fills triangle pixels");
            var cb = new UICommandBuffer();
            new UIRenderBatcher().Compile(list, cb);
            Check(cb.VertexCount == 3 && cb.BatchCount == 1, "triangle compiles to 3 vertices / 1 batch");

            var box = YMPrimitives.Box(2, 2, 2);
            var cam = new YM3DCamera();
            var vp = new UIRect(0, 0, 400, 300);
            UIPoint center; double depth;
            Check(cam.Project(YMVector3.Zero, vp, out center, out depth) && vp.Contains(center) && depth > 0, "camera projects origin");
            cam.Orbit(1, 0.5); cam.Zoom(0.3); cam.Pan(2, 1);
            Check(cam.Eye.DistanceTo(cam.Target) > 0, "camera orbit/zoom/pan");

            var viewport = new UI3DViewport(YMBoolean.Subtract(box, YMPrimitives.Cylinder(0.6, 3, 24)));
            viewport.Measure(new UISize(400, 300));
            viewport.Arrange(vp);
            var rl = new UIRenderList();
            viewport.Render(rl);
            Check(rl.Count > 100, "3D viewport emits draw commands");
            int tris = 0;
            foreach (var c in rl.Commands) if (c.Op == UIRenderOp.FillTriangle) tris++;
            Check(tris > 0 && viewport.LastTriangleCount > 0, "3D viewport emits shaded triangles");

            var buf = YamaRhiBridge.ToBuffers(box);
            Check(buf.Positions.Length == box.VertexCount * 3 && buf.Indices.Length == box.TriangleCount * 3, "RHI buffers layout");
            var sink = new YMNullMeshSink();
            Check(YamaRhiBridge.Submit(box, sink) == box.TriangleCount * 3 && sink.SubmittedCount == 1, "RHI sink submit");

            var doc = new UIModelDocument();
            Check(doc.Add(box, "Box"), "document accepts watertight mesh");
            var broken = box.Clone(); broken.Triangles.RemoveAt(0);
            Check(!doc.Add(broken), "strict document rejects broken mesh");
            Check(doc.ApplyBoolean(YMPrimitives.Cylinder(0.6, 3, 24), 1), "document boolean with rollback guard");
            Check(doc.ExportStl().Length == 84 + doc.Active.TriangleCount * 50, "document STL export");
            Check(doc.ExportObj().Contains("f "), "document OBJ export");
            Check(doc.SubmitTo(sink) > 0 && sink.SubmittedCount == 2, "document -> RHI bridge");

            var reg = new UICommandRegistry();
            var view = new UI3DViewport(doc.Active);
            UIModelCommands.Register(reg, doc, view, sink, "iter6_cmd.stl");
            Check(reg.Count >= 6, "model command set registered");
            Check(reg.TryExecute("Model.AddBox") && doc.Parts.Count == 2, "command adds box");
            Check(reg.TryExecute(new UIKeyEventArgs { Key = UIKey.D, Control = true }), "shortcut triggers boolean");
            Check(reg.TryExecute("Model.ExportStl") && System.IO.File.Exists("iter6_cmd.stl"), "command exports STL");
        }

        // ---------- 轮 7：AI 管道 / SDF / 端到端 ----------
        private static void Round7()
        {
            System.Console.WriteLine("-- iter7: pipeline / implicit / end-to-end --");
            var ws = new YMPipeWorkspace();
            Check(ws.Eval("box(2,2,2) | diff(cylinder(0.6,3))"), "AI pipe builds solid");
            var doc = new UIModelDocument();
            Check(doc.Add(ws.Current.Clone(), "Pipe"), "pipe mesh enters UI document");
            var viewport = new UI3DViewport(doc.Active);
            viewport.Measure(new UISize(400, 300));
            viewport.Arrange(new UIRect(0, 0, 400, 300));
            var rl = new UIRenderList();
            viewport.Render(rl);
            Check(rl.Count > 100 && viewport.LastTriangleCount > 0, "pipe mesh rendered in 3D viewport");

            var sdf = YMSurfaceNets.Generate(YMSdf.Sphere(1.0),
                new YMVector3(-1.6, -1.6, -1.6), new YMVector3(1.6, 1.6, 1.6), 16);
            Check(sdf.TriangleCount > 0, "SDF mesh generated");
            var sdfView = new UI3DViewport(sdf);
            sdfView.Measure(new UISize(400, 300));
            sdfView.Arrange(new UIRect(0, 0, 400, 300));
            var rl2 = new UIRenderList();
            sdfView.Render(rl2);
            Check(rl2.Count > 100, "SDF mesh rendered in viewport");

            var reg = new UICommandRegistry();
            var sink = new YMNullMeshSink();
            UIModelCommands.Register(reg, doc, viewport, sink, "iter7_end.stl", ws,
                "box(2,2,2) | diff(cylinder(0.6,3)) | export(\"iter7_pipe.stl\")");
            Check(reg.TryExecute("Model.RunPipe") && doc.Parts.Count == 2, "Model.RunPipe command wired");
            Check(System.IO.File.Exists("iter7_pipe.stl"), "pipe command exported STL");
            Check(reg.TryExecute("Model.ExportStl") && System.IO.File.Exists("iter7_end.stl"), "end-to-end STL export");
            Check(doc.SubmitTo(sink) > 0, "end-to-end RHI submit");
        }
    }
}
