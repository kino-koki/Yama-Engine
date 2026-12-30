using YamaUI.Core;

namespace YamaUI.Layout
{
    /// <summary>线性堆叠：主轴累加、交叉轴取最大，支持 Stretch 与两端分布。</summary>
    public sealed class UIStackLayout : UILayout
    {
        public UIOrientation Orientation { get; set; } = UIOrientation.Vertical;
        public float Spacing { get; set; } = 4f;
        public bool UniformCrossAxis { get; set; } = true;

        public UIStackLayout() { }
        public UIStackLayout(UIOrientation orientation, float spacing = 4f)
        { Orientation = orientation; Spacing = spacing; }

        public override UISize Measure(UIElement owner, UISize available)
        {
            var kids = Visible(owner);
            float main = 0f, cross = 0f;
            bool vertical = Orientation == UIOrientation.Vertical;
            for (int i = 0; i < kids.Count; i++)
            {
                var c = kids[i];
                UISize avail = vertical
                    ? new UISize(available.Width, float.PositiveInfinity)
                    : new UISize(float.PositiveInfinity, available.Height);
                c.Measure(avail);
                float cm = vertical ? c.DesiredSize.Height : c.DesiredSize.Width;
                float cc = vertical ? c.DesiredSize.Width : c.DesiredSize.Height;
                main += cm;
                cross = Math.Max(cross, cc);
                if (i + 1 < kids.Count) main += Spacing;
            }
            return vertical ? new UISize(cross, main) : new UISize(main, cross);
        }

        public override void Arrange(UIElement owner, UIRect final)
        {
            var kids = Visible(owner);
            bool vertical = Orientation == UIOrientation.Vertical;
            float pos = vertical ? final.Y : final.X;
            float crossSize = vertical ? final.Width : final.Height;
            for (int i = 0; i < kids.Count; i++)
            {
                var c = kids[i];
                float main = vertical ? c.DesiredSize.Height : c.DesiredSize.Width;
                UIRect slot = vertical
                    ? new UIRect(final.X, pos, crossSize, main)
                    : new UIRect(pos, final.Y, main, crossSize);
                ApplyAlignment(c, ref slot);
                c.Arrange(slot);
                pos += (vertical ? slot.Height : slot.Width) + Spacing;
            }
        }
    }
}
