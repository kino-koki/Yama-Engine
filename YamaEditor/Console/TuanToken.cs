using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace YamaEditor.TuanConsole
{
    /// <summary>
    /// 与 integrations/tuan_cli/subcommand.py 的 SUBCOMMANDS / build_parser() 完全同源的命令 token 词法。
    /// CLI 里 `tuan yama smoke --frames 12` 与操作台输入框里的同一串，解析出同一个 token 流。
    /// 未知 token / 缺值 / 非法数值一律 fail-closed，返回可用清单，不吞异常、不猜意图。
    /// </summary>
    public static class TuanTokenLexer
    {
        public static readonly string[] Subcommands = {
            "build", "test", "smoke", "snapshot", "rollback", "ledger", "sota",
            "coupled", "globalblocks", "solver-spectrum",
            "codeoss-minimal", "invoke", "capabilities"
        };

        public static readonly string[] Actions = {
            "verify_codeoss_minimal", "capabilities", "read_contract", "codeoss_manifest",
            "sota_status", "hook_gate", "command_intent"
        };

        public static string Available => string.Join(", ", Subcommands);

        public static bool IsSubcommand(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            foreach (var c in Subcommands)
                if (string.Equals(c, s, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }
    }

    /// <summary>一次输入的 token 流：子命令 + 与 argparse 同口径的参数。</summary>
    public sealed class TuanTokenStream
    {
        public string Command = "";
        public int Frames = 60;
        public int Tick = 0;
        public string ActionName = "capabilities";
        public string ParamsJson = "{}";
        public string Error = "";
        public readonly List<string> Tokens = new List<string>();

        public bool Ok => Error.Length == 0;

        public override string ToString()
        {
            return Command + " | frames=" + Frames + " tick=" + Tick +
                   " action=" + ActionName + " params=" + ParamsJson +
                   " | tok=[" + string.Join(" ", Tokens) + "]";
        }
    }

    public static class TuanTokenParser
    {
        public static TuanTokenStream Parse(string line)
        {
            var s = new TuanTokenStream();
            var parts = (line ?? "").Split(new char[] { ' ', '\t', '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries);
            foreach (var p in parts) s.Tokens.Add(p);
            if (parts.Length == 0)
            {
                s.Error = "missing subcommand; available: " + TuanTokenLexer.Available;
                return s;
            }
            s.Command = parts[0].ToLowerInvariant();
            if (!TuanTokenLexer.IsSubcommand(s.Command))
            {
                s.Error = "unknown token '" + parts[0] + "'; available: " + TuanTokenLexer.Available;
                return s;
            }
            for (int i = 1; i < parts.Length; i++)
            {
                string flag = parts[i];
                if (!flag.StartsWith("--", StringComparison.Ordinal))
                {
                    s.Error = "unexpected token '" + flag + "' (expected --name value)";
                    return s;
                }
                if (i + 1 >= parts.Length || parts[i + 1].StartsWith("--", StringComparison.Ordinal))
                {
                    s.Error = "missing value for " + flag;
                    return s;
                }
                string value = parts[++i];
                switch (flag.ToLowerInvariant())
                {
                    case "--frames":
                        if (!int.TryParse(value, out s.Frames)) { s.Error = "--frames must be int"; return s; }
                        if (s.Command != "smoke") { s.Error = "--frames only valid for smoke"; return s; }
                        break;
                    case "--tick":
                        if (!int.TryParse(value, out s.Tick)) { s.Error = "--tick must be int"; return s; }
                        if (s.Command != "rollback") { s.Error = "--tick only valid for rollback"; return s; }
                        break;
                    case "--action":
                        if (s.Command != "invoke") { s.Error = "--action only valid for invoke"; return s; }
                        s.ActionName = value;
                        break;
                    case "--params":
                        if (s.Command != "invoke") { s.Error = "--params only valid for invoke"; return s; }
                        s.ParamsJson = value;
                        break;
                    default:
                        s.Error = "unknown option " + flag;
                        return s;
                }
            }
            if (s.Command == "smoke" && s.Frames <= 0) { s.Error = "frames must be > 0"; return s; }
            if (s.Command == "rollback" && s.Tick < 0) { s.Error = "tick must be >= 0"; return s; }
            return s;
        }
    }

    /// <summary>运行时同源校验：UI token 集合必须与 Tuan CLI 契约逐项一致，否则界面拒绝启动。</summary>
    public sealed class TuanParityReport
    {
        public bool Ok;
        public int Subcommands;
        public int Tools;
        public int Actions;
        public int Intents;
        public string Detail = "";
    }

    public static class TuanContract
    {
        public const string ContractRel = "integrations/tuan_cli/contract.json";
        public const string ActionsRel = "integrations/tuan_cli/yama_actions.json";
        public const string LockRel = "ide/codeoss/MINIMAL.lock.json";

        public static string FindRepoRoot()
        {
            string env = Environment.GetEnvironmentVariable("YAMA_REPO_ROOT");
            if (!string.IsNullOrEmpty(env) && IsRoot(env)) return env;
            var starts = new string[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() };
            foreach (var start in starts)
            {
                var dir = new DirectoryInfo(start);
                for (int i = 0; i < 16 && dir != null; i++, dir = dir.Parent)
                    if (IsRoot(dir.FullName)) return dir.FullName;
            }
            return "";
        }

        private static bool IsRoot(string dir)
        {
            return File.Exists(Path.Combine(dir, "ide", "codeoss", "MINIMAL.lock.json"))
                || File.Exists(Path.Combine(dir, "integrations", "tuan_cli", "contract.json"));
        }

        public static TuanParityReport Verify()
        {
            var r = new TuanParityReport();
            string root = FindRepoRoot();
            if (root.Length == 0)
            {
                r.Detail = "未找到仓库根（" + LockRel + " / " + ContractRel + "）";
                return r;
            }
            try
            {
                using (var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "integrations", "tuan_cli", "contract.json"))))
                {
                    var top = doc.RootElement;
                    r.Subcommands = ReadArray(top, "subcommands", TuanTokenLexer.Subcommands, ref r.Detail);
                    r.Tools = ReadArray(top, "mcp_tools", null, ref r.Detail);
                    if (top.TryGetProperty("mcp_tools", out var toolsEl))
                    {
                        var cliTools = new List<string>();
                        foreach (var x in toolsEl.EnumerateArray()) cliTools.Add(x.GetString() ?? "");
                        cliTools.Sort();
                        var uiTools = TuanIntents.Tools;
                        if (cliTools.Count != uiTools.Length) r.Detail += " INTENTS 数量不一致;";
                        else
                            for (int i = 0; i < uiTools.Length; i++)
                                if (cliTools[i] != uiTools[i]) r.Detail += " INTENTS 漂移 " + uiTools[i] + ";";
                        foreach (var t in uiTools)
                            if (!TuanIntents.Map.ContainsKey(t)) r.Detail += " INTENTS 缺 " + t + ";";
                        r.Intents = uiTools.Length;
                    }
                }
                using (var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "integrations", "tuan_cli", "yama_actions.json"))))
                {
                    var names = new List<string>();
                    if (doc.RootElement.TryGetProperty("actions", out var arr))
                        foreach (var a in arr.EnumerateArray())
                            if (a.TryGetProperty("name", out var n)) names.Add(n.GetString() ?? "");
                    r.Actions = names.Count;
                    if (names.Count != TuanTokenLexer.Actions.Length) r.Detail += " actions 数量不一致;";
                    foreach (var n in names)
                    {
                        bool found = false;
                        foreach (var a in TuanTokenLexer.Actions)
                            if (a == n) { found = true; break; }
                        if (!found) r.Detail += " 未知 action " + n + ";";
                    }
                }
            }
            catch (Exception e)
            {
                r.Detail += " " + e.GetType().Name + ": " + e.Message;
            }
            r.Ok = r.Detail.Length == 0 && r.Subcommands == TuanTokenLexer.Subcommands.Length
                   && r.Tools == 13 && r.Actions == TuanTokenLexer.Actions.Length
                   && r.Intents == TuanIntents.Map.Count;
            if (r.Ok) r.Detail = "13/13 subcommands, 13/13 tools, " + r.Actions + "/" +
                                 TuanTokenLexer.Actions.Length + " actions, " + r.Intents +
                                 "/13 intents, root=" + root;
            return r;
        }

        private static int ReadArray(JsonElement top, string prop, string[] expected, ref string err)
        {
            if (!top.TryGetProperty(prop, out var arr)) { err += " 缺 " + prop + ";"; return 0; }
            var items = new List<string>();
            foreach (var x in arr.EnumerateArray()) items.Add(x.GetString() ?? "");
            if (expected != null)
            {
                if (items.Count != expected.Length) err += " " + prop + " 数量不一致;";
                foreach (var x in expected)
                    if (!items.Contains(x)) err += " " + prop + " 缺 " + x + ";";
                foreach (var x in items)
                    if (!TuanTokenLexer.IsSubcommand(x) && expected == TuanTokenLexer.Subcommands)
                        err += " " + prop + " 多出 " + x + ";";
            }
            return items.Count;
        }
    }
}
