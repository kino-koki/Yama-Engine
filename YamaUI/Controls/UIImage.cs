using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    public enum UIImageStretch { None, Fill, Uniform, UniformToFill }
    /// <summary>图像控件：只记录贴图 id 与拉伸策略，真正上传/采样由渲染后端完成。</summary>
    public class UIImage : UIControl
    {
        public int ImageId { get; set; } = -1;
        public UIImageStretch Stretch { get; set; } = UIImageStretch.Uniform;
        public UIColor Tint { get; set; } = UIColor.White;
        public UIRect Source { get; set; } = UIRect.Empty;

        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            if (ImageId < 0) { list.FillRect(Bounds, Theme.SurfaceRaised); return; }
            var src = Source.Width > 0 ? Source : new UIRect(0f, 0f, 1f, 1f);
            var dest = Bounds;
            if (Stretch == UIImageStretch.Uniform || Stretch == UIImageStretch.UniformToFill)
            {
                float ar = src.Width / Math.Max(1f, src.Height);
                float br = dest.Width / Math.Max(1f, dest.Height);
                bool fillBigger = Stretch == UIImageStretch.UniformToFill;
                if ((ar > br) != fillBigger)
                {
                    float h = dest.Width / ar; dest = new UIRect(dest.X, dest.Center.Y - h * 0.5f, dest.Width, h);
                }
                else
                {
                    float w = dest.Height * ar; dest = new UIRect(dest.Center.X - w * 0.5f, dest.Y, w, dest.Height);
                }
            }
            list.DrawImage(ImageId, dest, src, Tint);
        }
    }
}
