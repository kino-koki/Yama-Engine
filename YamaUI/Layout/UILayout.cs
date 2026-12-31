using YamaUI.Core;

namespace YamaUI.Layout
{
    /// <summary>
    /// 布局器抽象：两阶段（Measure/Arrange），与元素树解耦。
    /// 布局器本身无状态（附加属性存静态稀疏表），因此可安全共享给任意多个元素。
    /// </summary>
    public abstract class UILayout
    {
        public abstract UISize Measure(UIElement owner, UISize available);
        public abstract void Arrange(UIElement owner, UIRect final);

        protected static List<UIElement> Visible(UIElement owner)
        {
            var r = new List<UIElement>(owner.Children.Count);
            for (int i = 0; i < owner.Children.Count; i++)
            {
                var c = owner.Children[i];
                if (c.IsVisible) r.Add(c);
            }
            return r;
        }

        protected static UISize Constrain(UIElement e, UISize desired)
        {
            float w = UIAlignment.Clamp(desired.Width, e.MinWidth, e.MaxWidth);
            float h = UIAlignment.Clamp(desired.Height, e.MinHeight, e.MaxHeight);
            return new UISize(w, h);
        }

        protected static void ApplyAlignment(UIElement child, ref UIRect slot)
        {
            float w = slot.Width, h = slot.Height;
            if (child.HorizontalAlignment != UIHorizontalAlignment.Stretch && !float.IsNaN(child.Width))
                w = child.Width;
            else if (child.HorizontalAlignment != UIHorizontalAlignment.Stretch)
                w = Math.Min(child.DesiredSize.Width, slot.Width);
            if (child.VerticalAlignment != UIVerticalAlignment.Stretch && !float.IsNaN(child.Height))
                h = child.Height;
            else if (child.VerticalAlignment != UIVerticalAlignment.Stretch)
                h = Math.Min(child.DesiredSize.Height, slot.Height);
            float x = UIAlignment.AlignX(slot.X, slot.Width, w, child.HorizontalAlignment);
            float y = UIAlignment.AlignY(slot.Y, slot.Height, h, child.VerticalAlignment);
            slot = new UIRect(x, y, w, h);
        }
    }
}
