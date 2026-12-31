using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Platform
{
    /// <summary>
    /// 平台宿主契约：窗口系统、剪贴板、DPI、光标与渲染后端都由外部注入。
    /// 框架本身不 P/Invoke、不引用任何窗口库，Windows/Linux/macOS/Android 各自实现即可。
    /// </summary>
    public interface IUIWindowHost
    {
        UISize ClientSize { get; }
        float DpiScale { get; }
        void SetCursor(UICursor cursor);
        void SetClipboardText(string text);
        string GetClipboardText();
        IUIRenderBackend CreateBackend();
        void RequestFrame();
    }

    /// <summary>无窗口宿主：用于无头 CI、单元回归、离屏出图与服务端。</summary>
    public sealed class UIHeadlessHost : IUIWindowHost
    {
        private readonly UISoftwareBackend _backend = new UISoftwareBackend();
        public UISize ClientSize { get; set; } = new UISize(1280f, 720f);
        public float DpiScale { get; set; } = 1f;
        public string Clipboard { get; set; } = "";
        public int FrameRequests { get; private set; }
        public UICursor CurrentCursor { get; private set; } = UICursor.Default;
        public UISoftwareBackend Backend => _backend;
        public void SetCursor(UICursor c) { CurrentCursor = c; }
        public void SetClipboardText(string text) { Clipboard = text ?? ""; }
        public string GetClipboardText() { return Clipboard; }
        public IUIRenderBackend CreateBackend() { return _backend; }
        public void RequestFrame() { FrameRequests++; }
    }
}
