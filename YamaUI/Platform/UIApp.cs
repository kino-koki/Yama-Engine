using YamaUI.Core;
using YamaUI.Input;
using YamaUI.Rendering;
using YamaUI.Animation;

namespace YamaUI.Platform
{
    /// <summary>
    /// 应用循环：Dispatcher -> Animator -> Measure -> Arrange -> Record -> Execute。
    /// 全部显式驱动，无隐藏线程、无窗口消息循环、无「UI 线程」概念。
    /// </summary>
    public sealed class UIApp
    {
        public readonly UIDispatcher Dispatcher = new UIDispatcher();
        public readonly UIAnimator Animator = new UIAnimator();
        public readonly UIRenderList RenderList = new UIRenderList();
        public readonly UIInputRouter Input;
        public readonly UIFocusManager Focus;
        public readonly IUIWindowHost Host;
        public readonly IUIRenderBackend Backend;
        public UIElement Root { get; private set; }
        public UITheme Theme { get; set; } = UITheme.Dark();
        public UIStyleSheet Styles { get; set; }
        public long FrameCount { get; private set; }
        public double LastFrameMs { get; private set; }

        public UIApp(UIElement root, IUIWindowHost host)
        {
            Root = root ?? new UIElement();
            Host = host;
            Backend = host != null ? host.CreateBackend() : new UISoftwareBackend();
            Input = new UIInputRouter(Root, host);
            Focus = Input.Focus;
        }

        public void SetRoot(UIElement root)
        {
            Root = root ?? new UIElement();
            Input.SetRoot(Root);
        }

        public void Tick(double deltaSeconds)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            Dispatcher.Tick(deltaSeconds);
            Animator.Tick(deltaSeconds);
            Input.Advance(deltaSeconds);
            if (Styles != null) Styles.ApplyTo(Root);
            UISize vp = Host != null ? Host.ClientSize : new UISize(1280f, 720f);
            Root.Measure(vp);
            Root.Arrange(new UIRect(0f, 0f, vp.Width, vp.Height));
            RenderList.Clear();
            Root.Render(RenderList);
            Backend.Begin(vp);
            Backend.Execute(RenderList);
            Backend.End();
            FrameCount++;
            sw.Stop();
            LastFrameMs = sw.Elapsed.TotalMilliseconds;
        }

        public UIRenderList RecordOnly(UISize viewport)
        {
            Root.Measure(viewport);
            Root.Arrange(new UIRect(0f, 0f, viewport.Width, viewport.Height));
            RenderList.Clear();
            Root.Render(RenderList);
            return RenderList;
        }
    }
}
