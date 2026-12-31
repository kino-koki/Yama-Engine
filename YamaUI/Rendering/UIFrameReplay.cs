using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using YamaUI.Core;
using YamaUI.Text;

namespace YamaUI.Rendering
{
    /// <summary>
    /// UI 一帧命令流的 JSON 录制 / 回放（AI 可观察、可 diff、可离线诊断）。
    /// 手写 DTO 字典，不反射序列化控件对象；与保留/即时双模共用同一份 UIRenderList。
    /// 纯 BCL（System.Text.Json），零新包、零平台 API。
    /// </summary>
    public static class UIFrameReplay
    {
        public const string Kind = "yama-ui-frame";
        public const int Version = 1;

        public static string Capture(UIRenderList list)
        {
            var cmds = new List<Dictionary<string, object>>();
            if (list != null)
            {
                foreach (var c in list.Commands)
                {
                    var d = new Dictionary<string, object>
                    {
                        ["op"] = (int)c.Op,
                        ["rect"] = Rect(c.Rect),
                        ["color"] = c.Color.ToUint(),
                        ["radius"] = Fin(c.Radius),
                        ["thickness"] = Fin(c.Thickness),
                        ["a"] = Point(c.A), ["b"] = Point(c.B), ["c"] = Point(c.C),
                        ["text"] = c.Text ?? "",
                        ["size"] = Fin(c.FontSize),
                        ["font"] = c.Font == null ? 0 : 1,
                        ["flags"] = (int)c.Flags,
                        ["image"] = c.ImageId,
                        ["source"] = Rect(c.Source),
                        ["opacity"] = Fin(c.Opacity)
                    };
                    cmds.Add(d);
                }
            }
            var root = new Dictionary<string, object>
            {
                ["kind"] = Kind, ["version"] = Version, ["commands"] = cmds
            };
            return JsonSerializer.Serialize(root);
        }

        public static bool TryReplay(string json, out UIRenderList list)
        {
            list = new UIRenderList();
            if (string.IsNullOrEmpty(json)) return false;
            try
            {
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                if (!root.TryGetProperty("kind", out var kind) || kind.GetString() != Kind) return false;
                if (!root.TryGetProperty("version", out var ver) || ver.GetInt32() != Version) return false;
                if (!root.TryGetProperty("commands", out var arr) || arr.ValueKind != JsonValueKind.Array) return false;
                foreach (var d in arr.EnumerateArray())
                {
                    var c = new UIRenderCommand();
                    c.Op = (UIRenderOp)d.GetProperty("op").GetInt32();
                    c.Rect = GetRect(d, "rect");
                    c.Color = UIColor.FromUint((uint)(long)Num(d, "color"));
                    c.Radius = (float)Num(d, "radius");
                    c.Thickness = (float)Num(d, "thickness");
                    c.A = GetPoint(d, "a"); c.B = GetPoint(d, "b"); c.C = GetPoint(d, "c");
                    string t = d.TryGetProperty("text", out var te) ? (te.GetString() ?? "") : "";
                    c.Text = t.Length == 0 ? null : t;
                    c.FontSize = (float)Num(d, "size");
                    c.Font = Num(d, "font") != 0 ? UIBitmapFont.Instance : null;
                    c.Flags = (UITextFlags)(int)Num(d, "flags");
                    c.ImageId = (int)Num(d, "image");
                    c.Source = GetRect(d, "source");
                    c.Opacity = (float)Num(d, "opacity");
                    Emit(list, c);
                }
                return true;
            }
            catch (Exception) { list = new UIRenderList(); return false; }
        }

        /// <summary>
        /// 把录制帧真正执行成像素：回放命令流 → 软件光栅后端 → PPM bytes。
        /// 证明「AI 可观察的 JSON 帧」不只是序列化往返，而是可离线渲染出图。
        /// viewport 由调用方给出（默认 320×200，与 yama ui frame 的画布一致）。
        /// </summary>
        public static byte[] RenderToPpm(string json, int width = 320, int height = 200)
        {
            if (!TryReplay(json, out var list)) return Array.Empty<byte>();
            if (width < 1) width = 1; if (height < 1) height = 1;
            if (width > 4096) width = 4096; if (height > 4096) height = 4096;
            var backend = new UISoftwareBackend();
            backend.Begin(new UISize(width, height));
            backend.Execute(list);
            backend.End();
            return backend.ToPpm();
        }

        /// <summary>两帧命令流的差分统计（AI 判断 UI 状态变化，不做像素级比对）。</summary>
        public static UIFrameDiff Diff(string a, string b)
        {
            var d = new UIFrameDiff();
            if (!TryReplay(a, out var fa) || !TryReplay(b, out var fb))
            { d.Valid = false; return d; }
            d.Valid = true;
            d.CommandsA = fa.Count; d.CommandsB = fb.Count;
            d.BatchesA = fa.CountBatches(); d.BatchesB = fb.CountBatches();
            var ops = new SortedDictionary<string, int>();
            foreach (var c in fa.Commands) Inc(ops, c.Op.ToString(), 1);
            foreach (var c in fb.Commands) Inc(ops, c.Op.ToString(), -1);
            var parts = new List<string>();
            foreach (var kv in ops) if (kv.Value != 0) parts.Add(kv.Key + ":" + (kv.Value > 0 ? "+" : "") + kv.Value);
            d.OpDelta = string.Join(", ", parts);
            d.Changed = d.CommandsA != d.CommandsB || parts.Count > 0;
            return d;
        }

        private static void Inc(SortedDictionary<string, int> d, string k, int v)
        { int n; d.TryGetValue(k, out n); d[k] = n + v; }

        /// <summary>紧凑统计串，给 AI/CLI 快速判断一帧规模与结构。</summary>
        public static string Describe(string json)
        {
            if (!TryReplay(json, out var list)) return "ui-frame INVALID";
            var kinds = new Dictionary<string, int>();
            foreach (var c in list.Commands)
            {
                string k = c.Op.ToString();
                int n; kinds.TryGetValue(k, out n); kinds[k] = n + 1;
            }
            var parts = new List<string>();
            foreach (var kv in kinds) parts.Add(kv.Key + "=" + kv.Value);
            return "ui-frame commands=" + list.Count + " batches=" + list.CountBatches() +
                   " [" + string.Join(", ", parts) + "]";
        }

        /// <summary>
        /// 直接追加已定稿命令，绝不走 UIRenderList 的公共绘制方法：
        /// 那些方法会再次 Shade 应用当前透明度栈，导致录制-回放-再录制颜色二次衰减。
        /// 裁剪/透明度栈是后端执行时自己的状态，回放列表只需完整命令流。
        /// </summary>
        private static void Emit(UIRenderList list, UIRenderCommand c)
        {
            if (c.Op < UIRenderOp.FillRect || c.Op > UIRenderOp.FillTriangle)
                throw new FormatException("unknown UIRenderOp " + (int)c.Op);
            list.Commands.Add(c);
        }

        /// <summary>
        /// 序列化边界净化：System.Text.Json 不允许 NaN/Infinity，且非有限坐标会污染
        /// GPU 顶点缓冲 / 软件光栅（HR-K，CI 证据 d8cc8f81 的 HR-34 红灯）。
        /// 非有限值统一退化为 0，保证帧 JSON 始终有限且可回放。
        /// </summary>
        private static float Fin(float v) => float.IsNaN(v) || float.IsInfinity(v) ? 0f : v;
        private static float[] Rect(UIRect r) => new[] { Fin(r.X), Fin(r.Y), Fin(r.Width), Fin(r.Height) };
        private static float[] Point(UIPoint p) => new[] { Fin(p.X), Fin(p.Y) };
        private static double Num(JsonElement d, string key)
        {
            if (!d.TryGetProperty(key, out var v) || v.ValueKind != JsonValueKind.Number) return 0.0;
            double x = v.GetDouble();
            return double.IsNaN(x) || double.IsInfinity(x) ? 0.0 : x;
        }
        private static UIRect GetRect(JsonElement d, string key)
        {
            if (!d.TryGetProperty(key, out var v) || v.ValueKind != JsonValueKind.Array) return new UIRect();
            var f = new float[4]; int i = 0;
            foreach (var x in v.EnumerateArray()) { if (i >= 4) break; f[i++] = (float)Fin((float)x.GetDouble()); }
            return new UIRect(f[0], f[1], f[2], f[3]);
        }
        public sealed class UIFrameDiff
        {
            public bool Valid;
            public bool Changed;
            public int CommandsA, CommandsB, BatchesA, BatchesB;
            public string OpDelta = "";
            public override string ToString() => Valid
                ? "ui-frame-diff changed=" + Changed + " commands " + CommandsA + "->" + CommandsB +
                  " batches " + BatchesA + "->" + BatchesB + " ops[" + OpDelta + "]"
                : "ui-frame-diff INVALID";
        }

        private static UIPoint GetPoint(JsonElement d, string key)
        {
            if (!d.TryGetProperty(key, out var v) || v.ValueKind != JsonValueKind.Array) return UIPoint.Zero;
            var f = new float[2]; int i = 0;
            foreach (var x in v.EnumerateArray()) { if (i >= 2) break; f[i++] = Fin((float)x.GetDouble()); }
            return new UIPoint(f[0], f[1]);
        }
    }
}
