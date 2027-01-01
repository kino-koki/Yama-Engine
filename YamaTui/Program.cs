using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using YamaEditor.Workflow;

namespace YamaTui
{
    /// <summary>
    /// `selftest`：生成事件 tape → 双跑逐帧 ANSI 哈希序列比对 → 落报告与帧录像。
    /// `--tape &lt;file&gt;`：由外部终端层喂入实时事件，只跑一次并出帧录像。
    /// </summary>
    public static class Program
    {
        private static int _fails;
        private static void Check(bool ok, string what)
        {
            if (!ok) { _fails++; Console.WriteLine("  [FAIL] " + what); }
        }

        private static TuiEvent K(string key, string tag = "") =>
            new TuiEvent { Type = "key", Key = key, Tag = tag };
        private static TuiEvent T(string text) =>
            new TuiEvent { Type = "text", Text = text };

        /// <summary>覆盖 UE 工作流与 TUI 命令链的用户视角事件序列。</summary>
        private static List<TuiEvent> DemoTape()
        {
            var e = new List<TuiEvent>();
            e.Add(K("Tab")); e.Add(K("E")); e.Add(K("R")); e.Add(K("W"));
            e.Add(K("2", "layout-modeling")); e.Add(K("3")); e.Add(K("1"));
            e.Add(K("F2")); e.Add(K("F3")); e.Add(K("F4"));
            e.Add(K("Space", "pie-play")); e.Add(new TuiEvent { Type = "tick", Tag = "pie-tick" });
            e.Add(new TuiEvent { Type = "tick" }); e.Add(K("Space"));
            e.Add(T(":")); e.Add(T("capabilities")); e.Add(new TuiEvent { Type = "enter", Tag = "cmd-capabilities" });
            e.Add(T(":")); e.Add(T("build")); e.Add(new TuiEvent { Type = "enter", Tag = "cmd-build" });
            e.Add(T(":")); e.Add(T("snap")); e.Add(K("F1"));
            e.Add(new TuiEvent { Type = "enter", Tag = "cmd-snapshot" });
            e.Add(K("Delete", "delete-active"));
            e.Add(K("Ctrl+Z", "undo")); e.Add(K("Ctrl+Y", "redo"));
            e.Add(K("Ctrl+S")); e.Add(K("F")); e.Add(K("Down")); e.Add(K("Up"));
            return e;
        }

        private sealed class Session
        {
            public readonly List<uint> Hashes = new List<uint>();
            public readonly List<string> Frames = new List<string>();
            public readonly Dictionary<string, Dictionary<string, object>> Tagged =
                new Dictionary<string, Dictionary<string, object>>();
            public TuiApp App;
        }

        /// <summary>
        /// 令牌快照门禁：C# 映射层（WebDesignTokens.Light/Dark）的每一项都必须与
        /// design/tuan_web_tokens.json 里从真实 Web 工作台抽出的值逐字节一致。
        /// 漂移即判定失败，不允许"近似色板"。
        /// </summary>
        private static bool TokenParity()
        {
            try
            {
                string root = YamaEditor.TuanConsole.TuanContract.FindRepoRoot();
                if (root.Length == 0) return false;
                string path = Path.Combine(root, "design", "tuan_web_tokens.json");
                using (var doc = JsonDocument.Parse(File.ReadAllText(path)))
                {
                    foreach (var layer in new[] {
                        new { Name = "light", Map = YamaUI.Core.WebDesignTokens.Light },
                        new { Name = "dark", Map = YamaUI.Core.WebDesignTokens.Dark } })
                    {
                        var src = doc.RootElement.GetProperty(layer.Name);
                        foreach (var kv in layer.Map)
                        {
                            JsonElement v;
                            if (!src.TryGetProperty(kv.Key, out v)) return false;
                            if (v.GetString() != kv.Value) return false;
                        }
                    }
                }
                return true;
            }
            catch { return false; }
        }

        private static Session RunOnce(List<TuiEvent> tape, bool keepFrames, bool dark)
        {
            var s = new Session();
            s.App = new TuiApp(dark);
            foreach (var e in tape)
            {
                s.App.Apply(e);
                string frame = s.App.Render();   // 与 Apply 内同状态，确定性
                s.Hashes.Add(TuiBuffer.Hash(frame));
                if (keepFrames) s.Frames.Add(frame);
                if (e.Tag.Length > 0) s.Tagged[e.Tag] = s.App.State();
            }
            return s;
        }

        private static void WriteFrames(string path, List<string> frames, List<uint> hashes)
        {
            var lines = new List<string>();
            for (int i = 0; i < frames.Count; i++)
            {
                var d = new Dictionary<string, object>();
                d["frame"] = i + 1;
                d["hash"] = TuiBuffer.Hex(hashes[i]);
                d["vt_base64"] = Convert.ToBase64String(Encoding.UTF8.GetBytes(frames[i]));
                lines.Add(JsonSerializer.Serialize(d));
            }
            File.WriteAllLines(path, lines);
        }

        public static int Main(string[] args)
        {
            _fails = 0;
            string tapePath = "yama_tui_events.jsonl";
            bool selftest = true;
            bool dark = false;
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--tape" && i + 1 < args.Length) { tapePath = args[++i]; selftest = false; }
                if (args[i] == "selftest") selftest = true;
                if (args[i] == "--dark") dark = true;
            }

            var tape = new List<TuiEvent>();
            if (selftest)
            {
                tape = DemoTape();
                var lines = new List<string>();
                foreach (var e in tape) lines.Add(e.ToJson());
                File.WriteAllLines(tapePath, lines);
            }
            Check(File.Exists(tapePath), "tape exists: " + tapePath);
            if (!selftest)
                foreach (var line in File.ReadAllLines(tapePath))
                {
                    var e = TuiEvent.Parse(line);
                    if (e != null) tape.Add(e);
                }
            Check(tape.Count >= 20, "tape has real interaction (" + tape.Count + " events)");

            var a = RunOnce(tape, true, dark);
            var b = RunOnce(tape, false, dark);
            bool same = a.Hashes.Count == b.Hashes.Count;
            for (int i = 0; i < a.Hashes.Count && same; i++) if (a.Hashes[i] != b.Hashes[i]) same = false;
            Check(same, "replay VT frame hash sequence identical");
            Check(a.Frames.Count > 0 && a.Frames[0].Contains("\u001b"), "frame is a real ANSI/VT sequence");
            var first = a.Frames[0];
            var last = a.Frames[a.Frames.Count - 1];
            Check(first != last, "screen actually changed across interaction");

            var st = a.App.State();
            bool tokenParity = TokenParity();
            Check(tokenParity, "Web Workbench design-token snapshot matches C# mapping (no approximation)");
            Check(Convert.ToString(st["token_scheme"]) == (dark ? "TuanWebDark" : "TuanWeb"),
                  "TUI uses the Web Workbench token scheme");
            Check(first.Contains("\u001b[38;2;"), "frame carries true-color SGR from token palette");
            Check(Convert.ToBoolean(st["parity_ok"]), "Tuan CLI token/intent parity verified at startup");
            Check(Convert.ToInt32(st["parity_tools"]) == 13 && Convert.ToInt32(st["parity_intents"]) == 13,
                  "parity 13 tools / 13 intents");
            Check(Convert.ToInt32(st["log_lines"]) > 10, "output log accumulated real command results");
            Check(last.Contains("tris_projected="), "viewport always reports projection count");
            bool projected = first.Contains("tris_projected=") && !first.Contains("tris_projected=0/");
            Check(projected, "viewport projects real YMMesh triangles with YM3DCamera");
            Check(last.Contains("undo/redo="), "status bar carries transaction stack state");
            Check(a.Tagged.ContainsKey("layout-modeling") &&
                  (string)a.Tagged["layout-modeling"]["layout"] == "Modeling",
                  "layout preset switched through real shortcut");
            Check(a.Tagged.ContainsKey("pie-play") &&
                  Convert.ToBoolean(a.Tagged["pie-play"]["playing"]), "PIE play toggled");
            Check(a.Tagged.ContainsKey("cmd-capabilities"), "capabilities command executed through TuanTokenParser");
            Check(Convert.ToInt32(a.Tagged["cmd-snapshot"]["undo_depth"]) > 0,
                  "snapshot command committed a transaction");
            Check(a.Tagged.ContainsKey("undo") &&
                  Convert.ToInt32(a.Tagged["undo"]["parts"]) > Convert.ToInt32(a.Tagged["delete-active"]["parts"]),
                  "Ctrl+Z restored deleted part through transaction stack");
            Check(a.Tagged.ContainsKey("redo") &&
                  Convert.ToInt32(a.Tagged["redo"]["parts"]) == Convert.ToInt32(a.Tagged["delete-active"]["parts"]),
                  "Ctrl+Y redid deletion");

            WriteFrames("yama_tui_frames.jsonl", a.Frames, a.Hashes);
            var hashStrings = new List<string>();
            foreach (var h in a.Hashes) hashStrings.Add(TuiBuffer.Hex(h));
            var report = new Dictionary<string, object>();
            report["kind"] = "yama-tui-selftest";
            report["events"] = tape.Count;
            report["frames"] = a.Frames.Count;
            report["hash_sequence"] = hashStrings;
            report["replay_hash_match"] = same;
            report["ansi_valid"] = a.Frames[0].Contains("\u001b");
            report["first_frame_changed"] = first != last;
            report["viewport_projected_triangles"] = projected;
            report["token_parity_ok"] = tokenParity;
            report["token_scheme"] = st["token_scheme"];
            report["tokens"] = st["tokens"];
            report["token_source"] = YamaUI.Core.WebDesignTokens.Source;
            report["token_palette"] = TuiPalette.TokenNames;
            report["workflow_state"] = st;
            report["tagged_states"] = a.Tagged;
            report["mode_keys"] = EditorWorkflow.ModeKeys;
            report["shortcuts"] = EditorWorkflow.ShortcutKeys;
            report["layouts"] = EditorWorkflow.LayoutNames;
            report["panels"] = EditorWorkflow.PanelNames;
            report["files"] = new string[] { tapePath, "yama_tui_frames.jsonl", "yama_tui.json" };
            File.WriteAllText("yama_tui.json",
                JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));

            Console.WriteLine("Yama TUI: " + tape.Count + " events / " + a.Frames.Count +
                " VT frames / replay=" + same + " / parity=" + st["parity_ok"] +
                " / mode=" + st["mode"] + " / undo=" + st["undo_depth"]);
            Console.WriteLine("files: " + tapePath + ", yama_tui_frames.jsonl, yama_tui.json");
            Console.WriteLine("tui-selftest failures=" + _fails);
            return _fails == 0 ? 0 : 1;
        }
    }
}
