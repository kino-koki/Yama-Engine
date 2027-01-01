using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using YamaEditor.TuanConsole;
using YamaEditor.Workflow;
using YamaModel.Core;
using YamaModel.Pipe;
using YamaModel.Primitives;
using YamaUI.Core;
using YamaUI.Modeling;

namespace YamaTui
{
    /// <summary>平台层喂进来的原子事件（JSONL 一行一个），纯数据、无终端 API。</summary>
    public sealed class TuiEvent
    {
        public string Type = "";     // key | text | enter | tick | idle
        public string Key = "";
        public string Text = "";
        public string Tag = "";

        public static TuiEvent Parse(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;
            using (var d = JsonDocument.Parse(line))
            {
                var t = d.RootElement;
                var e = new TuiEvent();
                e.Type = Str(t, "type"); e.Key = Str(t, "key");
                e.Text = Str(t, "text"); e.Tag = Str(t, "tag");
                if (e.Type.Length == 0) throw new JsonException("missing type");
                return e;
            }
        }
        private static string Str(JsonElement t, string p)
        {
            JsonElement v;
            return t.TryGetProperty(p, out v) && v.ValueKind == JsonValueKind.String
                ? (v.GetString() ?? "") : "";
        }
        public string ToJson()
        {
            var d = new Dictionary<string, object>();
            d["type"] = Type;
            if (Key.Length > 0) d["key"] = Key;
            if (Text.Length > 0) d["text"] = Text;
            if (Tag.Length > 0) d["tag"] = Tag;
            return JsonSerializer.Serialize(d);
        }
    }

    /// <summary>
    /// Yama TUI：UE 风格的多面板终端工作台。字符网格 + ANSI/VT 帧，
    /// 视口用 YM3DCamera 真投影 YMMesh 三角形，命令用 TuanTokenParser 同源解析，
    /// 文档/管道接 UIModelDocument 与 YMPipeWorkspace，全部只读之外的改动只发生在内存。
    /// </summary>
    public sealed class TuiApp
    {
        public const string Pipe = "box(2,2,2) | diff(cylinder(0.6,3), at=(0,0,0))";

        public readonly EditorWorkflow Workflow = new EditorWorkflow();
        private readonly TuiBuffer _buf;
        private readonly YMPipeWorkspace _workspace = new YMPipeWorkspace();
        private readonly UIModelDocument _doc = new UIModelDocument();
        private readonly YM3DCamera _camera = new YM3DCamera();
        private readonly List<string> _log = new List<string>();

        private bool _commandMode;
        private string _command = "";
        private string _lastResult = "ready";
        public int FrameCount { get; private set; }
        public TuanParityReport Parity { get; private set; }

        public string TokenScheme { get; private set; }

        public TuiApp(bool dark = false)
        {
            _buf = new TuiBuffer(80, 24, dark);
            TokenScheme = dark ? "YamaPaperDark" : "YamaPaper";
            _workspace.Eval(Pipe);
            _doc.Add(YMPrimitives.Box(2, 2, 2), "Part");
            Parity = TuanContract.Verify();
            Log("Yama TUI ready | parity=" + Parity.Ok + " | " + Parity.Detail);
            Log("UE workflow: W/E/R modes, Tab focus, Ctrl+Z/Y tx, Space PIE, : command");
        }

        public void Log(string s)
        {
            if (s.Length > 74) s = s.Substring(0, 74);
            _log.Add(s);
            if (_log.Count > 64) _log.RemoveAt(0);
        }

        /// <summary>消费一个平台事件，返回该帧的 ANSI 串哈希。</summary>
        public uint Apply(TuiEvent e)
        {
            if (e != null) Dispatch(e);
            FrameCount++;
            return TuiBuffer.Hash(Render());
        }

        public string Render()
        {
            Draw();
            return _buf.Render();
        }

        private void Dispatch(TuiEvent e)
        {
            switch (e.Type)
            {
                case "tick":
                    if (Workflow.Playing) Workflow.PlayTicks++;
                    break;
                case "text":
                    if (_commandMode) _command += e.Text ?? "";
                    else if ((e.Text ?? "") == ":") { _commandMode = true; _command = ""; }
                    break;
                case "enter":
                    if (_commandMode) RunCommand();
                    break;
                case "key":
                    Key(e.Key ?? "");
                    break;
                case "idle": break;
                default:
                    Log("[fail-closed] unknown event type: " + e.Type);
                    break;
            }
        }

        private void Key(string k)
        {
            if (k.Length == 0) return;
            if (_commandMode)
            {
                if (k == "Escape") { _commandMode = false; _command = ""; _lastResult = "command cancelled"; }
                else if (k == "Enter") RunCommand();
                else if (k == "Backspace") { if (_command.Length > 0) _command = _command.Substring(0, _command.Length - 1); }
                else if (k == "F1") _command = Complete(_command);
                return;
            }
            switch (k)
            {
                case "W": Workflow.Mode = EditorMode.Select; break;
                case "E": Workflow.Mode = EditorMode.Move; break;
                case "R": Workflow.Mode = EditorMode.Rotate; break;
                case "Tab": Workflow.Focus = (Workflow.Focus + 1) % 4; break;
                case "1": Workflow.Layout = 0; break;
                case "2": Workflow.Layout = 1; break;
                case "3": Workflow.Layout = 2; break;
                case "F": ResetCamera(); break;
                case "F2": Workflow.Grid = !Workflow.Grid; break;
                case "F3": Workflow.Axes = !Workflow.Axes; break;
                case "F4": Workflow.Wireframe = !Workflow.Wireframe; break;
                case "Space": Workflow.Playing = !Workflow.Playing; Log("PIE " + (Workflow.Playing ? "play" : "pause")); break;
                case "Ctrl+Z": Log("undo " + Workflow.Undo(_doc)); break;
                case "Ctrl+Y": Log("redo " + Workflow.Redo(_doc)); break;
                case "Ctrl+S": Log("export stl bytes=" + _doc.ExportStl().Length + " (not written)"); break;
                case "Delete": DeleteActive(); break;
                case "Up": Select(-1); break;
                case "Down": Select(1); break;
                // r40：与 GUI/MCP 同源的变换工具，走共享 EditorWorkflow 的真实几何操作
                case "G": ApplyTransform(true, 1); break;
                case "H": ApplyTransform(true, -1); break;
                case "J": ApplyTransform(false, 1); break;
                case "K": ApplyTransform(false, -1); break;
                case ":": _commandMode = true; _command = ""; break;
                default: Log("[fail-closed] unbound key: " + k); break;
            }
        }

        /// <summary>
        /// r40：变换工具。Select 模式无工具（fail-closed），Move/Rotate 由共享
        /// EditorWorkflow 决定语义；先记事务快照，Ctrl+Z 可整体恢复顶点坐标。
        /// </summary>
        private void ApplyTransform(bool useMode, int dir)
        {
            if (useMode && Workflow.Mode == EditorMode.Select)
            { Log("transform fail-closed (Select mode)"); return; }
            Workflow.Commit(_doc);
            bool ok = useMode ? Workflow.TransformActive(_doc, dir) : Workflow.ScaleActive(_doc, dir);
            var m = _doc.Active;
            var c = m == null ? new YamaModel.Core.YMVector3() : m.Bounds().Center;
            Log("transform " + (ok ? "ok" : "empty") + " tool=" + Workflow.ToolName +
                " tris=" + (m == null ? 0 : m.TriangleCount) +
                " center=" + c.X.ToString("F2", System.Globalization.CultureInfo.InvariantCulture));
        }

        private void Select(int dir)
        {
            if (_doc.Parts.Count == 0) return;
            _doc.ActiveIndex = Math.Max(0, Math.Min(_doc.Parts.Count - 1, _doc.ActiveIndex + dir));
            Log("selected " + _doc.ActiveIndex + " " + _doc.Active.Name);
        }

        private void DeleteActive()
        {
            if (_doc.Parts.Count == 0) return;
            Workflow.Commit(_doc);
            _doc.Parts.RemoveAt(_doc.ActiveIndex);
            _doc.ActiveIndex = Math.Max(0, Math.Min(_doc.ActiveIndex, _doc.Parts.Count - 1));
            Log("deleted active | parts=" + _doc.Parts.Count);
        }

        private void ResetCamera()
        {
            _camera.Yaw = 0.7; _camera.Pitch = 0.45; _camera.Distance = 8.0;
            _camera.Target = YMVector3.Zero;
            Log("viewport fit (camera canonical)");
        }

        /// <summary>F1 补全：与 GUI 同口径，13 子命令 + 7 action + 4 长选项取最长公共前缀。</summary>
        private string Complete(string text)
        {
            int cut = text.LastIndexOf(' ');
            string head = cut < 0 ? "" : text.Substring(0, cut + 1);
            string prefix = cut < 0 ? text : text.Substring(cut + 1);
            var words = new List<string>();
            foreach (var x in TuanTokenLexer.Subcommands) words.Add(x);
            foreach (var x in TuanTokenLexer.Actions) words.Add(x);
            words.Add("--frames"); words.Add("--tick"); words.Add("--action"); words.Add("--params");
            var hits = new List<string>();
            foreach (var w in words)
                if (prefix.Length > 0 && w.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) hits.Add(w);
            if (hits.Count == 0) return text;
            string common = hits[0];
            foreach (var w in hits)
            {
                int n = 0;
                while (n < common.Length && n < w.Length &&
                       char.ToLowerInvariant(common[n]) == char.ToLowerInvariant(w[n])) n++;
                common = common.Substring(0, n);
            }
            Log("complete " + prefix + " -> " + common + " (" + hits.Count + " hits)");
            return head + common;
        }

        /// <summary>
        /// 命令模式：与 GUI/CLI 同一个 TuanTokenParser 解析，真跑内存里的
        /// UIModelDocument / YMPipeWorkspace / 契约同源校验；不启动任何外部进程。
        /// 未接线的 token 明确标注，不用意图字符串冒充执行。
        /// </summary>
        private void RunCommand()
        {
            string line = _command.Trim();
            _commandMode = false; _command = "";
            var s = TuanTokenParser.Parse(line);
            if (!s.Ok) { _lastResult = "[fail-closed] " + s.Error; Log("$ " + line); Log(_lastResult); return; }
            Log("$ " + line);
            switch (s.Command)
            {
                case "capabilities":
                    _lastResult = "contract " + Parity.Subcommands + " subcommands / " +
                                  Parity.Tools + " tools / " + Parity.Actions + " actions / " +
                                  Parity.Intents + " intents | ok=" + Parity.Ok;
                    break;
                case "build":
                case "test":
                case "smoke":
                {
                    bool pipe = _workspace.Eval(Pipe);
                    var rep = _doc.Validate();
                    _lastResult = "pipe=" + pipe + " rev=" + _workspace.Revision +
                                  " watertight=" + rep.IsWatertight +
                                  " tris=" + YMTriCount(_doc.Active);
                    break;
                }
                case "snapshot":
                    Workflow.Commit(_doc);
                    _lastResult = "snapshot committed | undo_depth=" + Workflow.UndoDepth;
                    break;
                case "rollback":
                    _lastResult = "rollback(undo)=" + Workflow.Undo(_doc) +
                                  " parts=" + _doc.Parts.Count;
                    break;
                case "invoke":
                {
                    bool known = false;
                    foreach (var a in TuanTokenLexer.Actions) if (a == s.ActionName) known = true;
                    _lastResult = known
                        ? "action=" + s.ActionName + " | contract-verified read_only (TUI 不起外部进程)"
                        : "[fail-closed] unknown action " + s.ActionName;
                    break;
                }
                default:
                    _lastResult = "token=" + s.Command + " 已同源解析，TUI 未接线执行（不谎报）";
                    break;
            }
            Log(_lastResult);
        }

        private static int YMTriCount(YMMesh m) => m == null ? 0 : m.TriangleCount;

        private void Draw()
        {
            _buf.Clear();
            int w = _buf.W, h = _buf.H;
            // 与 Web 工作台 --sidebar-w / --dock-w 同口径（字符列按 12px 折算）
            int leftW = Workflow.Layout == 1 ? 18 : (int)(WebDesignTokens.SidebarW / 12f);
            if (Workflow.Layout == 2) leftW = (int)(WebDesignTokens.DockW / 12f);
            int topH = Workflow.Layout == 2 ? 10 : 14;
            int bottomY = topH + 1;

            _buf.Box(0, 0, leftW, topH, "Outliner");
            _buf.Box(leftW, 0, w - leftW, topH, "Viewport");
            _buf.Box(0, bottomY, w / 2, h - bottomY - 2, "Details");
            _buf.Box(w / 2, bottomY, w - w / 2, h - bottomY - 2, "Output Log");
            // 状态栏用一条发丝线分隔，不用方框：框线会与两行证据文字重叠
            _buf.Text(0, h - 3, new string('-', w), TuiPalette.Line2);

            // Outliner：真实零件表
            for (int i = 0; i < _doc.Parts.Count && i < topH - 3; i++)
            {
                string mark = i == _doc.ActiveIndex ? ">" : " ";
                _buf.Text(2, 2 + i, mark + " " + _doc.Parts[i].Name,
                    i == _doc.ActiveIndex ? TuiPalette.Olive : TuiPalette.Ink);
            }
            _buf.Text(2, topH - 2, "parts=" + _doc.Parts.Count + " focus=" +
                EditorWorkflow.PanelNames[Workflow.Focus], TuiPalette.Muted);

            // Details：真实几何可观察面
            var m = _doc.Active;
            _buf.Text(2, bottomY + 1, "name=" + (m == null ? "-" : m.Name), TuiPalette.Ink);
            _buf.Text(2, bottomY + 2, "tris=" + YMTriCount(m) + " verts=" + (m == null ? 0 : m.VertexCount), TuiPalette.Ink);
            _buf.Text(2, bottomY + 3, "vol=" + (m == null ? "0" : m.Volume().ToString("0.###")), TuiPalette.Ink);
            var rep = _doc.LastReport;
            _buf.Text(2, bottomY + 4, "watertight=" + (rep != null && rep.IsWatertight),
                rep != null && rep.IsWatertight ? TuiPalette.Moss : TuiPalette.Danger);

            // Output Log：最后若干行
            int logRows = h - bottomY - 4;
            for (int i = 0; i < logRows && i < _log.Count; i++)
                _buf.Text(w / 2 + 2, bottomY + 1 + i, _log[_log.Count - 1 - i], TuiPalette.Muted);

            DrawViewport(leftW, topH, w - leftW);

            _buf.Text(2, h - 2, "mode=" + EditorWorkflow.ModeNames[(int)Workflow.Mode] +
                " layout=" + EditorWorkflow.LayoutNames[Workflow.Layout] +
                " focus=" + EditorWorkflow.PanelNames[Workflow.Focus] +
                " undo/redo=" + Workflow.UndoDepth + "/" + Workflow.RedoDepth +
                " PIE=" + (Workflow.Playing ? "PLAY" : "pause") + " ticks=" + Workflow.PlayTicks,
                TuiPalette.Olive);
            _buf.Text(2, h - 1, (_commandMode ? ":" : "#") + " " + _command +
                (_commandMode ? "" : "  " + _lastResult),
                _commandMode ? TuiPalette.Send : TuiPalette.Muted);
        }

        /// <summary>真投影：YM3DCamera.Project 把 YMMesh 三角形映射到字符网格。</summary>
        private void DrawViewport(int x, int h, int w)
        {
            var vp = new UIRect(x + 1, 1, Math.Max(2, w - 2), Math.Max(2, h - 2));
            _buf.Text(x + 2, 2, "cam=" + Workflow.Mode + " grid=" + Workflow.Grid +
                " wire=" + Workflow.Wireframe, TuiPalette.Muted);
            var mesh = _doc.Active;
            if (mesh == null)
            {
                // 空文档也必须留下可观察面：不能让视口静默空白被误读成"渲染失败"
                _buf.Text(x + 2, h - 3, "tris_projected=0/0 (no active mesh)", TuiPalette.Warn);
                return;
            }
            if (Workflow.Grid)
            {
                for (int gy = 3; gy < h - 2; gy += 3)
                    for (int gx = x + 2; gx < x + w - 2; gx += 6) _buf.Put(gx, gy, '.', TuiPalette.Faint);
            }
            int drawn = 0;
            for (int i = 0; i < mesh.Triangles.Count && drawn < 120; i++)
            {
                var t = mesh.Triangles[i];
                UIPoint a, b, c;
                double da, db, dc;
                if (!_camera.Project(mesh.Vertices[t.A], vp, out a, out da)) continue;
                if (!_camera.Project(mesh.Vertices[t.B], vp, out b, out db)) continue;
                if (!_camera.Project(mesh.Vertices[t.C], vp, out c, out dc)) continue;
                char ch = Workflow.Wireframe ? '#' : '+';
                _buf.Line((int)a.X, (int)a.Y, (int)b.X, (int)b.Y, ch, TuiPalette.Olive);
                _buf.Line((int)b.X, (int)b.Y, (int)c.X, (int)c.Y, ch, TuiPalette.Olive);
                _buf.Line((int)c.X, (int)c.Y, (int)a.X, (int)a.Y, ch, TuiPalette.Olive);
                drawn++;
            }
            _buf.Text(x + 2, h - 3, "tris_projected=" + drawn + "/" + mesh.TriangleCount, TuiPalette.Muted);
        }

        public Dictionary<string, object> State()
        {
            var d = Workflow.State();
            d["frame"] = FrameCount;
            d["parts"] = _doc.Parts.Count;
            d["active_index"] = _doc.ActiveIndex;
            d["active_name"] = _doc.Active == null ? "" : _doc.Active.Name;
            d["triangles"] = YMTriCount(_doc.Active);
            d["pipe_revision"] = _workspace.Revision;
            d["log_lines"] = _log.Count;
            d["command_mode"] = _commandMode;
            d["command"] = _command;
            d["last_result"] = _lastResult;
            d["parity_ok"] = Parity.Ok;
            d["parity_tools"] = Parity.Tools;
            d["parity_intents"] = Parity.Intents;
            d["token_scheme"] = TokenScheme;
            d["tokens"] = WebDesignTokens.Scheme;
            return d;
        }
    }
}
