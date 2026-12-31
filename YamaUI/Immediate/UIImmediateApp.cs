using YamaUI.Core;
using YamaUI.Platform;
using YamaUI.Rendering;

namespace YamaUI.Immediate
{
    /// <summary>
    /// 即时模式与保留模式的桥接：两种前端共用同一个 IUIRenderBackend。
    /// 调用方每帧传入 UI 描述委托；不创建 UIElement 树、不跑 Measure/Arrange。
    /// </summary>
    public sealed class UIImmediateApp
    {
        public readonly UIImmediate Ui = new UIImmediate();
        public readonly IUIWindowHost Host;
        public readonly IUIRenderBackend Backend;
        public long FrameCount { get; private set; }
        public int LastCommands { get; private set; }

        public UIImmediateApp(IUIWindowHost host)
        {
            Host = host;
            Backend = host != null ? host.CreateBackend() : new UISoftwareBackend();
        }

        public UIRenderList Tick(double delta, UIPoint pointer, bool pointerDown, Action<UIImmediate> build)
        {
            UISize vp = Host != null ? Host.ClientSize : new UISize(1280f, 720f);
            Ui.BeginFrame(vp, pointer, pointerDown);
            if (build != null) build(Ui);
            var list = Ui.EndFrame();
            Backend.Begin(vp);
            Backend.Execute(list);
            Backend.End();
            LastCommands = list.Count;
            FrameCount++;
            return list;
        }
    }
}
