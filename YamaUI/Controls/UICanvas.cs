using YamaUI.Rendering;

using YamaUI.Core;

namespace YamaUI.Controls
{
    /// <summary>自定义绘制画布：把渲染命令列表直接交给使用方，逃生舱口，保证「功能全不缺」。</summary>
    public class UICanvas : UIControl
    {
        public Action<UIRenderList, UIRect> Draw;
        public UICanvas() { ClipToBounds = true; }
        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            if (Draw != null) Draw(list, Bounds);
        }
    }
}
