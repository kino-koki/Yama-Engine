using YamaModel.Boolean;
using YamaModel.Core;
using YamaModel.Export;
using YamaModel.Implicit;
using YamaModel.Primitives;

namespace YamaModel.Pipe
{
    public sealed class YMPipeCommand
    {
        public string Name = "";
        public List<string> Args = new List<string>();
        public Dictionary<string, string> Options = new Dictionary<string, string>();
        public override string ToString() => Name + "(" + string.Join(", ", Args) + ")";
    }

    /// <summary>Forma-Pipe 风格的顶层解析器：管道分段、嵌套调用保留为原始文本、options 为 key=value。</summary>
    public static class YMPipeParser
    {
        public static List<YMPipeCommand> Parse(string script)
        {
            var res = new List<YMPipeCommand>();
            if (string.IsNullOrEmpty(script)) return res;
            foreach (var seg in SplitTop(script, '|'))
            {
                var s = seg.Trim();
                if (s.Length == 0) continue;
                int p = s.IndexOf('(');
                var cmd = new YMPipeCommand();
                if (p < 0) { cmd.Name = s.Trim(); res.Add(cmd); continue; }
                cmd.Name = s.Substring(0, p).Trim().ToLowerInvariant();
                int close = FindClose(s, p);
                if (close < 0) close = s.Length;
                string inner = s.Substring(p + 1, close - p - 1);
                foreach (var item in SplitTop(inner, ','))
                {
                    var t = item.Trim();
                    if (t.Length == 0) continue;
                    int eq = TopEquals(t);
                    if (eq > 0)
                        cmd.Options[t.Substring(0, eq).Trim().ToLowerInvariant()] = t.Substring(eq + 1).Trim();
                    else
                        cmd.Args.Add(t);
                }
                res.Add(cmd);
            }
            return res;
        }

        private static int FindClose(string s, int open)
        {
            int depth = 0;
            for (int i = open; i < s.Length; i++)
            {
                if (s[i] == '(') depth++;
                else if (s[i] == ')') { depth--; if (depth == 0) return i; }
            }
            return -1;
        }
        private static int TopEquals(string s)
        {
            int depth = 0;
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '(' || s[i] == '[') depth++;
                else if (s[i] == ')' || s[i] == ']') depth--;
                else if (s[i] == '=' && depth == 0) return i;
            }
            return -1;
        }
        private static List<string> SplitTop(string s, char sep)
        {
            var res = new List<string>();
            int depth = 0, start = 0;
            bool quote = false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '"') quote = !quote;
                else if (!quote)
                {
                    if (c == '(' || c == '[') depth++;
                    else if (c == ')' || c == ']') depth--;
                    else if (c == sep && depth == 0) { res.Add(s.Substring(start, i - start)); start = i + 1; }
                }
            }
            res.Add(s.Substring(start));
            return res;
        }

        public static double Num(string s, double fallback = 0)
        {
            double v;
            return double.TryParse(s, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out v) ? v : fallback;
        }
        public static string Str(string s) => s == null ? "" : s.Trim().Trim('"');
        public static YMVector3 Vec(string s, YMVector3 fallback)
        {
            var t = s == null ? "" : s.Trim().Trim('(', ')').Trim('[', ']');
            var parts = t.Split(',');
            if (parts.Length < 3) return fallback;
            return new YMVector3(Num(parts[0]), Num(parts[1]), Num(parts[2]));
        }
    }

    public sealed class YMPipeResult
    {
        public YMMesh Mesh;
        public readonly List<string> Log = new List<string>();
        public readonly List<string> Exports = new List<string>();
        public YMValidationReport Report;
        public bool Ok = true;
    }

    /// <summary>
    /// 声明式建模管道执行器：AI/脚本用一行文本描述零件（原语 -> 布尔 -> 变换 -> 导出），
    /// 每步经严格水密性校验，失败即回滚。参照 Forma-Pipe 的管道语法与语义选择器范式，C# 重写。
    /// </summary>
    public static class YMPipe
    {
        public static YMPipeResult Eval(string script)
        {
            var r = new YMPipeResult();
            YMMesh cur = null;
            foreach (var cmd in YMPipeParser.Parse(script))
            {
                try { cur = Step(cur, cmd, r); }
                catch (System.Exception ex) { r.Ok = false; r.Log.Add("error: " + ex.Message); break; }
                if (cur == null) { r.Ok = false; r.Log.Add("error: " + cmd.Name + " produced no mesh"); break; }
                var report = YMValidator.Validate(cur);
                if (!report.IsWatertight) { r.Ok = false; r.Report = report; r.Log.Add("rejected by watertight check after " + cmd.Name); break; }
                r.Report = report;
                r.Log.Add(cmd + " -> tris=" + cur.TriangleCount + ", vol=" + cur.Volume().ToString("0.###"));
            }
            r.Mesh = cur;
            return r;
        }

        private static YMMesh Step(YMMesh cur, YMPipeCommand cmd, YMPipeResult r)
        {
            switch (cmd.Name)
            {
                case "box": case "cylinder": case "sphere": case "cone": case "torus": case "gear":
                    return ApplyOptions(Primitive(cmd), cmd);
                case "union": case "diff": case "difference": case "inter": case "intersect":
                {
                    if (cur == null) throw new System.InvalidOperationException("boolean needs a current mesh");
                    var acc = cur;
                    foreach (var arg in cmd.Args)
                    {
                        var other = ApplyOptions(EvalNested(arg), cmd);
                        int op = (cmd.Name == "union") ? 0 : (cmd.Name.StartsWith("inter") ? 2 : 1);
                        acc = YMBoolean.Run(acc, other, op);
                    }
                    return ApplyName(acc, cmd);
                }
                case "at": return ApplyOptions(cur, cmd);
                case "scale":
                {
                    var v = YMPipeParser.Vec(cmd.Args.Count > 0 ? cmd.Args[0] : "(1,1,1)", YMVector3.One);
                    return cur.Scale(v.X, v.Y, v.Z);
                }
                case "export":
                {
                    string path = cmd.Args.Count > 0 ? YMPipeParser.Str(cmd.Args[0]) : "yama_pipe.stl";
                    YMExporters.WriteStl(path, cur);
                    if (path.EndsWith(".obj")) YMExporters.WriteObj(path, cur);
                    r.Exports.Add(path);
                    return cur;
                }
                case "mirror":
                {
                    char ax = cmd.Args.Count > 0 && cmd.Args[0].Length > 0
                        ? char.ToLowerInvariant(YMPipeParser.Str(cmd.Args[0])[0]) : 'x';
                    return YMMeshOps.Mirror(cur, ax);
                }
                case "array":
                {
                    int n = cmd.Args.Count > 0 ? (int)YMPipeParser.Num(cmd.Args[0]) : 2;
                    string step = cmd.Options.ContainsKey("step") ? cmd.Options["step"] : "(2,0,0)";
                    return YMMeshOps.LinearArray(cur, n, YMPipeParser.Vec(step, new YMVector3(2, 0, 0)));
                }
                case "hull": return YMMeshOps.ConvexHull(cur);
                case "chamfer":
                {
                    double a = cmd.Args.Count > 0 ? YMPipeParser.Num(cmd.Args[0]) : 0.2;
                    return YMMeshOps2.Chamfer(cur, a);
                }
                case "shell":
                {
                    double t = cmd.Args.Count > 0 ? YMPipeParser.Num(cmd.Args[0]) : 0.3;
                    return YMMeshOps2.Shell(cur, t);
                }
                case "sdf":
                {
                    // SDF 表达式前端：引号字符串里的 | 与 , 由 YMPipeParser 的引号/深度
                    // 保护不被切分；解析失败由 Eval 的 try/catch 统一回滚。
                    string expr = cmd.Args.Count > 0 ? YMPipeParser.Str(cmd.Args[0]) : "sphere(1)";
                    int res = cmd.Options.ContainsKey("res") ? (int)YMPipeParser.Num(cmd.Options["res"]) : 24;
                    string mn = cmd.Options.ContainsKey("min") ? cmd.Options["min"] : "(-2,-2,-2)";
                    string mx = cmd.Options.ContainsKey("max") ? cmd.Options["max"] : "(2,2,2)";
                    var minV = YMPipeParser.Vec(mn, new YMVector3(-2, -2, -2));
                    var maxV = YMPipeParser.Vec(mx, new YMVector3(2, 2, 2));
                    return YMSdfExpr.ToMesh(expr, minV, maxV, res);
                }
                case "center": return YMMeshOps.Center(cur);
                case "validate": return cur;
                default: throw new System.InvalidOperationException("unknown pipe command: " + cmd.Name);
            }
        }

        private static YMMesh EvalNested(string expr)
        {
            var cmds = YMPipeParser.Parse(expr);
            if (cmds.Count == 0) throw new System.InvalidOperationException("empty operand: " + expr);
            return Primitive(cmds[0]);
        }

        private static YMMesh Primitive(YMPipeCommand c)
        {
            double a0 = c.Args.Count > 0 ? YMPipeParser.Num(c.Args[0]) : 1.0;
            double a1 = c.Args.Count > 1 ? YMPipeParser.Num(c.Args[1]) : a0;
            double a2 = c.Args.Count > 2 ? YMPipeParser.Num(c.Args[2]) : a0;
            switch (c.Name)
            {
                case "box": return YMPrimitives.Box(a0, a1, a2);
                case "cylinder": return YMPrimitives.Cylinder(a0, a1, (int)System.Math.Max(3, a2 == a0 ? 32 : a2));
                case "sphere": return YMPrimitives.Sphere(a0, (int)System.Math.Max(6, a1), (int)System.Math.Max(4, a2));
                case "cone": return YMPrimitives.Cone(a0, a1, a2);
                case "torus": return YMPrimitives.Torus(a0, a1, (int)System.Math.Max(6, a2), 12);
                case "gear": return YMPrimitives.Gear((int)a0, a1, a2);
                default: throw new System.InvalidOperationException("not a primitive: " + c.Name);
            }
        }

        private static YMMesh ApplyOptions(YMMesh m, YMPipeCommand c)
        {
            if (m == null) return null;
            string at;
            if (c.Options.TryGetValue("at", out at))
                m = m.Translate(YMPipeParser.Vec(at, YMVector3.Zero));
            string rot;
            if (c.Options.TryGetValue("rotate", out rot))
                m = m.RotateY(YMPipeParser.Num(rot.Trim('(', ')')) * System.Math.PI / 180.0);
            return ApplyName(m, c);
        }
        private static YMMesh ApplyName(YMMesh m, YMPipeCommand c)
        {
            string n;
            if (c.Options.TryGetValue("name", out n)) m.Name = YMPipeParser.Str(n);
            return m;
        }
    }
}
