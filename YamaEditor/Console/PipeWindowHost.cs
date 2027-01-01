using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using YamaEngine.Core;
using YamaUI.Core;
using YamaUI.Platform;
using YamaUI.Rendering;

namespace YamaEditor.TuanConsole
{
    /// <summary>平台层喂进来的原子事件（JSONL 一行一个）。纯数据，无平台 API。</summary>
    public sealed class PipeEvent
    {
        public string Type = "";       // pointer | key | text | wheel | idle
        public float X, Y, Dx, Dy;
        public int Button;
        public bool Down;              // pointer 的 down/up；move 时 Down=false 且带 Phase
        public string Phase = "";      // down | up | move
        public bool Shift, Control, Alt, Meta;  // 修饰键随手势冒泡（Shift+拖拽 = 相机平移）
        public string Char = "";       // key 的原始键码字符（经 UIPlatformEventAdapter.MapKey）
        public string Key = "";        // 显式 UIKey 名（Up / Down / F1 ...），绕过 char 映射
        public string Text = "";       // text 事件的输入串
        public string Tag = "";        // 录像标记：定位关键帧做像素区域取证，不参与路由
        public double Dt = 1.0 / 60.0;

        public static PipeEvent Parse(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;
            using (var d = JsonDocument.Parse(line))
            {
                var t = d.RootElement;
                var e = new PipeEvent();
                e.Type = Str(t, "type");
                e.Phase = Str(t, "phase");
                e.Char = Str(t, "char");
                e.Key = Str(t, "key");
                e.Text = Str(t, "text");
                e.Tag = Str(t, "tag");
                e.X = Num(t, "x", 0f);
                e.Y = Num(t, "y", 0f);
                e.Dx = Num(t, "dx", 0f);
                e.Dy = Num(t, "dy", 0f);
                e.Button = (int)Num(t, "button", 0f);
                e.Down = e.Phase == "down" || Bool(t, "down");
                e.Shift = Bool(t, "shift");
                e.Control = Bool(t, "control");
                e.Alt = Bool(t, "alt");
                e.Meta = Bool(t, "meta");
                e.Dt = Num(t, "dt", 1.0f / 60.0f);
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
        private static float Num(JsonElement t, string p, float def)
        {
            JsonElement v;
            return t.TryGetProperty(p, out v) && v.ValueKind == JsonValueKind.Number
                ? (float)v.GetDouble() : def;
        }
        private static bool Bool(JsonElement t, string p)
        {
            JsonElement v;
            return t.TryGetProperty(p, out v) && v.ValueKind == JsonValueKind.True;
        }
    }

    /// <summary>
    /// 平台桥接宿主：实现 IUIWindowHost，但不是无头静态桩。
    /// 外部窗口层（SDL/GLFW/Win32/macOS/浏览器）把原始事件写成 PipeEvent 喂进来，
    /// 由 UIPlatformEventAdapter 翻译成 YamaUI 路由事件；每帧 UIApp.Tick 后
    /// 从 UISoftwareBackend.Pixels 取 RGBA8，纯托管 PngCodec 出 PNG 并输出像素证据。
    ///
    /// 框架本身仍零 NuGet、零 P/Invoke、零窗口库引用 —— 与 IUIWindowHost 注释的
    /// 「平台层各自实现即可」口径一致：这里给的是可复用的一半，另一半由平台层贴纹理。
    /// </summary>
    public sealed class PipeWindowHost : IUIWindowHost
    {
        private readonly UISoftwareBackend _backend = new UISoftwareBackend();
        private readonly UIPlatformEventAdapter _adapter = new UIPlatformEventAdapter();

        public UISize ClientSize { get; set; } = new UISize(1280f, 800f);
        public float DpiScale { get; set; } = 1f;
        public string Clipboard { get; set; } = "";
        public int FrameRequests { get; private set; }
        public UICursor CurrentCursor { get; private set; } = UICursor.Default;
        public UISoftwareBackend Backend => _backend;
        public UIPlatformEventAdapter Adapter => _adapter;

        public void SetCursor(UICursor c) { CurrentCursor = c; }
        public void SetClipboardText(string text) { Clipboard = text ?? ""; }
        public string GetClipboardText() { return Clipboard; }
        public IUIRenderBackend CreateBackend() { return _backend; }
        public void RequestFrame() { FrameRequests++; }

        public int EventsApplied { get; private set; }
        public int EventsRejected { get; private set; }

        /// <summary>把一帧原始事件真正喂进 UIInputRouter，未识别类型 fail-closed 计数。</summary>
        public bool Apply(UIApp app, PipeEvent e)
        {
            if (app == null || e == null) { EventsRejected++; return false; }
            switch (e.Type)
            {
                case "pointer":
                {
                    var p = _adapter.ToPointer(e.X, e.Y, e.Button, e.Alt, e.Control, e.Shift, e.Meta);
                    string phase = e.Phase.Length > 0 ? e.Phase : (e.Down ? "down" : "move");
                    if (phase == "down") app.Input.PointerDown(p);
                    else if (phase == "up")
                    {
                        app.Input.PointerUp(p);
                        // 真实平台两次点击间隔远大于双击窗口，显式推进避免被判成 DoubleClick
                        app.Input.Advance(0.5);
                    }
                    else app.Input.PointerMove(p);
                    break;
                }
                case "key":
                {
                    if (e.Key.Length > 0)
                    {
                        UIKey k;
                        if (!Enum.TryParse<UIKey>(e.Key, true, out k) || k == UIKey.None)
                        { EventsRejected++; return false; }
                        // 修饰键必须随 KeyDown 一起进路由，否则 Ctrl+Z/Ctrl+Y 等
                        // UICommandRegistry 快捷键在平台事件路径上永远匹配不到。
                        app.Input.KeyDown(new UIKeyEventArgs { Key = k,
                            Alt = e.Alt, Control = e.Control, Shift = e.Shift, Meta = e.Meta });
                    }
                    else if (e.Char.Length > 0)
                        app.Input.KeyDown(_adapter.ToKey(e.Char[0], e.Alt, e.Control, e.Shift, e.Meta));
                    else { EventsRejected++; return false; }
                    break;
                }
                case "text":
                    app.Input.TextInput(_adapter.ToText(e.Text));
                    break;
                case "wheel":
                    app.Input.Wheel(_adapter.ToWheel(e.X, e.Y, e.Dx, e.Dy));
                    break;
                case "idle":
                    app.Input.Advance(e.Dt);
                    break;
                default:
                    EventsRejected++;
                    return false;
            }
            EventsApplied++;
            return true;
        }

        /// <summary>帧像素证据：FNV-1a 采样哈希（步长 64B，约每 16 像素取 1）。</summary>
        public static uint PixelHash(byte[] rgba, int stride = 64)
        {
            uint h = 2166136261;
            if (rgba == null) return h;
            for (int i = 0; i < rgba.Length; i += stride)
                h = (h ^ rgba[i]) * 16777619;
            return h;
        }

        /// <summary>把当前帧缓冲写成标准 PNG，返回字节数。</summary>
        public int WritePng(string path)
        {
            byte[] png = PngCodec.EncodeRgba8(_backend.Pixels, _backend.Width, _backend.Height);
            File.WriteAllBytes(path, png);
            return png.Length;
        }

        /// <summary>读回 PNG 校验签名与 IHDR 尺寸，证明出的是真图而不是占位文件。</summary>
        public static bool VerifyPng(string path, out string detail)
        {
            detail = "";
            if (!File.Exists(path)) { detail = "missing"; return false; }
            byte[] b = File.ReadAllBytes(path);
            if (b.Length < 33 || b[0] != 0x89 || b[1] != 0x50 || b[2] != 0x4E || b[3] != 0x47)
            { detail = "bad signature"; return false; }
            int w = (b[16] << 24) | (b[17] << 16) | (b[18] << 8) | b[19];
            int h = (b[20] << 24) | (b[21] << 16) | (b[22] << 8) | b[23];
            bool ihdr = b[12] == 'I' && b[13] == 'H' && b[14] == 'D' && b[15] == 'R';
            detail = w + "x" + h + " " + b.Length + "B";
            return ihdr && w > 0 && h > 0 && b[24] == 8 && b[25] == 6;
        }
    }
}
