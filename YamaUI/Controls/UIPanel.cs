using YamaUI.Core;
using YamaUI.Layout;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    /// <summary>通用容器：可换任意布局器，支持背景/边框/内边距。</summary>
    public class UIPanel : UIControl
    {
        public UIPanel(UILayout layout = null)
        {
            Layout = layout ?? new UIStackLayout(UIOrientation.Vertical, 4f);
            CornerRadius = 3f;
        }
        protected override UIColor CurrentBackground() => Theme.Surface;
    }
}
