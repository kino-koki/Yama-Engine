using YamaUI.Core;
using YamaUI.Input;

namespace YamaUI.Platform
{
    /// <summary>
    /// 平台事件适配层：把窗口系统的原始键码/坐标翻译成 YamaUI 的事件参数。
    /// 纯数据映射，无 P/Invoke、无窗口库引用；SDL/GLFW/Win32/macOS 各自调用即可。
    /// </summary>
    public sealed class UIPlatformEventAdapter
    {
        public float DpiScale { get; set; } = 1f;
        public int NextPointerId { get; set; } = 1;

        public UIKey MapKey(char c)
        {
            if (c >= 'a' && c <= 'z') return (UIKey)((int)UIKey.A + (c - 'a'));
            if (c >= 'A' && c <= 'Z') return (UIKey)((int)UIKey.A + (c - 'A'));
            if (c >= '0' && c <= '9') return (UIKey)((int)UIKey.D0 + (c - '0'));
            switch (c)
            {
                case '\r': return UIKey.Enter;
                case '\n': return UIKey.Enter;
                case '\t': return UIKey.Tab;
                case '\b': return UIKey.Backspace;
                case ' ': return UIKey.Space;
                case (char)27: return UIKey.Escape;
                case (char)127: return UIKey.Delete;
                default: return UIKey.None;
            }
        }

        public UIPointerEventArgs ToPointer(float x, float y, int button, bool alt, bool control, bool shift, bool meta)
        {
            return new UIPointerEventArgs
            {
                Position = new UIPoint(x / DpiScale, y / DpiScale),
                PointerId = NextPointerId,
                Button = button,
                Alt = alt, Control = control, Shift = shift, Meta = meta
            };
        }
        public UIKeyEventArgs ToKey(char c, bool alt, bool control, bool shift, bool meta)
        {
            return new UIKeyEventArgs
            {
                Key = MapKey(c), Character = c,
                Alt = alt, Control = control, Shift = shift, Meta = meta
            };
        }
        public UIWheelEventArgs ToWheel(float x, float y, float dx, float dy)
        {
            return new UIWheelEventArgs
            {
                Position = new UIPoint(x / DpiScale, y / DpiScale),
                DeltaX = dx / DpiScale, DeltaY = dy / DpiScale
            };
        }
        public UITextEventArgs ToText(string text) => new UITextEventArgs { Text = text ?? "" };

        /// <summary>把一帧的原始输入喂给路由器：键码映射 -> 事件对象 -> 命中/焦点/路由。</summary>
        public void Feed(UIInputRouter router, char keyChar, string text, UIPointerEventArgs pointer)
        {
            if (router == null) return;
            if (text != null) router.TextInput(ToText(text));
            if (keyChar != '\0') router.KeyDown(ToKey(keyChar, false, false, false, false));
            if (pointer != null) router.PointerMove(pointer);
        }
    }
}
