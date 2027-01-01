using System;
using System.Collections.Generic;
using System.Globalization;
using YamaModel.Core;

namespace YamaModel.Implicit
{
    /// <summary>SDF 表达式语法/语义错误（带字符位置），供管道与 CLI 回滚或报错，不吞异常。</summary>
    public sealed class YMSdfExprException : Exception
    {
        public int Position;
        public YMSdfExprException(string message, int position)
            : base(message + " @" + position) { Position = position; }
    }

    /// <summary>
    /// SDF 表达式前端：一行文本 → 可组合隐式场 → 对偶轮廓网格。
    /// 借鉴 Fidget 的表达式 tape 与 Forma-Pipe 的声明式组合范式，C# 手写递归下降，
    /// 无 JIT / 无字节码 / 无反射 / 无第三方源码，跨平台确定性一致。
    ///
    /// 语法（中缀优先级 &amp; 高于 + | - ~）：
    ///   sphere(r) / box(hx,hy,hz) / cylinder(r,h) / gyroid(scale,t)
    ///   A &amp; B 交，A + B 或 A | B 并，A - B 差，A ~ B 平滑并(k=0.25)
    ///   translate(F,x,y,z) / scale(F,k) / smooth(F,G,k) / union|subtract|intersect(F,G)
    ///   括号、一元取反（场符号 / 数值负数）均支持。
    /// 表达式作为带引号字符串交给管道 sdf("...")，引号保护 | 与 , 不被管道解析器切分。
    /// </summary>
    public static class YMSdfExpr
    {
        public sealed class Stats
        {
            public int Tokens, Nodes, Primitives, Operators;
            public string Ops = "";
            public override string ToString() => "sdf-expr tokens=" + Tokens +
                " nodes=" + Nodes + " primitives=" + Primitives +
                " operators=" + Operators + " ops[" + Ops + "]";
        }

        public static YMSdf.Field Eval(string text) => new Parser(text).ParseAll();

        public static Stats Analyze(string text)
        {
            var p = new Parser(text);
            p.ParseAll();
            return p.GetStats();
        }

        public static string Describe(string text)
        {
            try { return Analyze(text).ToString(); }
            catch (YMSdfExprException ex) { return "sdf-expr INVALID: " + ex.Message; }
        }

        /// <summary>表达式场 → SurfaceNets 对偶轮廓网格；分辨率与包围盒由调用方给定。</summary>
        public static YMMesh ToMesh(string text, YMVector3 min, YMVector3 max, int resolution = 24)
        {
            var field = Eval(text);
            var mesh = YMSurfaceNets.Generate(field, min, max, resolution);
            mesh.Name = "sdf-expr";
            return mesh;
        }

        private enum Tk { Ident, Num, LPar, RPar, Comma, Op, End }
        private struct Tok
        {
            public Tk K; public string S; public double N; public int P; public char Op;
        }

        private sealed class Parser
        {
            private readonly List<Tok> _t = new List<Tok>();
            private int _i;
            private int _depth;
            private int _nodes, _primitives, _operators;
            private readonly List<string> _ops = new List<string>();

            public Parser(string text)
            {
                if (text == null) text = "";
                if (text.Length > 8192) throw new YMSdfExprException("expression too long", 8192);
                int i = 0;
                while (i < text.Length)
                {
                    char c = text[i];
                    if (char.IsWhiteSpace(c)) { i++; continue; }
                    int pos = i;
                    if (char.IsLetter(c) || c == '_')
                    {
                        int s = i;
                        while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '_')) i++;
                        _t.Add(new Tok { K = Tk.Ident, S = text.Substring(s, i - s), P = pos });
                    }
                    else if (char.IsDigit(c) || c == '.')
                    {
                        int s = i;
                        while (i < text.Length && (char.IsDigit(text[i]) || text[i] == '.' ||
                               text[i] == 'e' || text[i] == 'E' || text[i] == '+' || text[i] == '-'))
                        {
                            // 只在指数符号后允许 +/-，避免吞掉二元运算符
                            if ((text[i] == '+' || text[i] == '-') && i > s &&
                                text[i - 1] != 'e' && text[i - 1] != 'E') break;
                            i++;
                        }
                        double v;
                        if (!double.TryParse(text.Substring(s, i - s), NumberStyles.Float,
                                CultureInfo.InvariantCulture, out v) ||
                            double.IsNaN(v) || double.IsInfinity(v))
                            throw new YMSdfExprException("bad number", pos);
                        _t.Add(new Tok { K = Tk.Num, N = v, S = text.Substring(s, i - s), P = pos });
                    }
                    else if (c == '(') { _t.Add(new Tok { K = Tk.LPar, S = "(", P = pos }); i++; }
                    else if (c == ')') { _t.Add(new Tok { K = Tk.RPar, S = ")", P = pos }); i++; }
                    else if (c == ',') { _t.Add(new Tok { K = Tk.Comma, S = ",", P = pos }); i++; }
                    else if (c == '+' || c == '-' || c == '&' || c == '|' || c == '~')
                    { _t.Add(new Tok { K = Tk.Op, Op = c, S = c.ToString(), P = pos }); i++; }
                    else throw new YMSdfExprException("unexpected char '" + c + "'", pos);
                    if (_t.Count > 4096) throw new YMSdfExprException("too many tokens", pos);
                }
                _t.Add(new Tok { K = Tk.End, S = "", P = text.Length });
            }

            public Stats GetStats() => new Stats
            {
                Tokens = _t.Count - 1, Nodes = _nodes, Primitives = _primitives,
                Operators = _operators, Ops = string.Join(",", _ops)
            };

            public YMSdf.Field ParseAll()
            {
                if (_t.Count <= 1) throw new YMSdfExprException("empty expression", 0);
                var f = ParseExpr();
                if (Peek().K != Tk.End) throw new YMSdfExprException("trailing tokens", Peek().P);
                return f;
            }

            private Tok Peek() => _t[_i];
            private Tok Next() => _t[_i++];
            private void Expect(Tk k, string what)
            {
                var t = Peek();
                if (t.K != k) throw new YMSdfExprException("expected " + what, t.P);
                _i++;
            }
            private void Enter()
            {
                if (++_depth > 64) throw new YMSdfExprException("nesting too deep", Peek().P);
            }
            private void Leave() { _depth--; }

            private YMSdf.Field ParseExpr()
            {
                Enter();
                var f = ParseTerm();
                while (Peek().K == Tk.Op &&
                       (Peek().Op == '+' || Peek().Op == '|' || Peek().Op == '-' || Peek().Op == '~'))
                {
                    char op = Next().Op;
                    var g = ParseTerm();
                    f = Combine(op, f, g);
                }
                Leave();
                return f;
            }

            private YMSdf.Field ParseTerm()
            {
                Enter();
                var f = ParseFactor();
                while (Peek().K == Tk.Op && Peek().Op == '&')
                {
                    Next();
                    var g = ParseFactor();
                    f = Combine('&', f, g);
                }
                Leave();
                return f;
            }

            private YMSdf.Field ParseFactor()
            {
                Enter();
                var t = Peek();
                YMSdf.Field f;
                if (t.K == Tk.Num)
                {
                    Next(); double v = t.N;
                    f = p => v;
                    _nodes++;
                }
                else if (t.K == Tk.Op && t.Op == '-')
                {
                    Next();
                    var inner = ParseFactor();
                    f = p => -inner(p);
                    _nodes++;
                }
                else if (t.K == Tk.LPar)
                {
                    Next();
                    f = ParseExpr();
                    Expect(Tk.RPar, ")");
                }
                else if (t.K == Tk.Ident) f = ParseCall();
                else throw new YMSdfExprException("expected factor", t.P);
                Leave();
                return f;
            }

            private double ParseNum()
            {
                var t = Peek();
                if (t.K == Tk.Op && t.Op == '-') { Next(); return -ParseNum(); }
                if (t.K == Tk.Op && t.Op == '+') { Next(); return ParseNum(); }
                if (t.K != Tk.Num) throw new YMSdfExprException("expected number", t.P);
                Next();
                if (Math.Abs(t.N) > 1e6) throw new YMSdfExprException("number out of range", t.P);
                return t.N;
            }

            private YMSdf.Field ParseCall()
            {
                Enter();
                string name = Next().S.ToLowerInvariant();
                Expect(Tk.LPar, "(");
                YMSdf.Field f;
                switch (name)
                {
                    case "sphere":
                    {
                        double r = ClampPos(ParseNum(), "sphere radius");
                        f = YMSdf.Sphere(r); break;
                    }
                    case "box":
                    {
                        double x = ClampPos(ParseNum(), "box hx"); Expect(Tk.Comma, ",");
                        double y = ClampPos(ParseNum(), "box hy"); Expect(Tk.Comma, ",");
                        double z = ClampPos(ParseNum(), "box hz");
                        f = YMSdf.Box(new YMVector3(x, y, z)); break;
                    }
                    case "cylinder":
                    {
                        double r = ClampPos(ParseNum(), "cylinder radius"); Expect(Tk.Comma, ",");
                        double h = ClampPos(ParseNum(), "cylinder height");
                        f = YMSdf.Cylinder(r, h); break;
                    }
                    case "gyroid":
                    {
                        double s = ParseNum(); Expect(Tk.Comma, ",");
                        double k = ParseNum();
                        f = YMSdf.Gyroid(s, k); break;
                    }
                    case "translate":
                    {
                        var a = ParseExpr(); Expect(Tk.Comma, ",");
                        double x = ParseNum(); Expect(Tk.Comma, ",");
                        double y = ParseNum(); Expect(Tk.Comma, ",");
                        double z = ParseNum();
                        f = YMSdf.Translate(a, new YMVector3(x, y, z)); break;
                    }
                    case "scale":
                    {
                        var a = ParseExpr(); Expect(Tk.Comma, ",");
                        double k = ParseNum();
                        if (Math.Abs(k) < 1e-9) throw new YMSdfExprException("scale zero", Peek().P);
                        f = p => a(p / k); break;
                    }
                    case "smooth":
                    {
                        var a = ParseExpr(); Expect(Tk.Comma, ",");
                        var b = ParseExpr(); Expect(Tk.Comma, ",");
                        double k = ClampPos(ParseNum(), "smooth k");
                        f = YMSdf.SmoothUnion(a, b, k); break;
                    }
                    case "union": case "subtract": case "intersect":
                    {
                        var a = ParseExpr(); Expect(Tk.Comma, ",");
                        var b = ParseExpr();
                        f = name == "union" ? YMSdf.Union(a, b) :
                            name == "subtract" ? YMSdf.Subtract(a, b) : YMSdf.Intersect(a, b);
                        _operators++; _ops.Add(name);
                        break;
                    }
                    default: throw new YMSdfExprException("unknown function '" + name + "'", Peek().P);
                }
                Expect(Tk.RPar, ")");
                _primitives++; _nodes++; _ops.Add(name);
                Leave();
                return f;
            }

            private YMSdf.Field Combine(char op, YMSdf.Field a, YMSdf.Field b)
            {
                _operators++; _nodes++; _ops.Add(op.ToString());
                switch (op)
                {
                    case '+': case '|': return YMSdf.Union(a, b);
                    case '-': return YMSdf.Subtract(a, b);
                    case '&': return YMSdf.Intersect(a, b);
                    case '~': return YMSdf.SmoothUnion(a, b, 0.25);
                    default: throw new YMSdfExprException("unknown operator", 0);
                }
            }

            private static double ClampPos(double v, string what)
            {
                if (v <= 0 || v > 1e5) throw new YMSdfExprException(what + " must be > 0", 0);
                return v;
            }
        }
    }
}
