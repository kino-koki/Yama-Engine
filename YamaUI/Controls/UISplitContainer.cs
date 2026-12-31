using YamaUI.Core;
using YamaUI.Layout;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    internal sealed class UISplitLayout : UILayout
    {
        public UIOrientation Direction = UIOrientation.Vertical;
        public float Ratio = 0.5f;
        public float Splitter = 6f;
        public override UISize Measure(UIElement owner, UISize available)
        {
            foreach (var c in Visible(owner)) c.Measure(available);
            return available;
        }
        public override void Arrange(UIElement owner, UIRect final)
        {
            var kids = Visible(owner);
            if (kids.Count == 0) return;
            bool vertical = Direction == UIOrientation.Vertical; // 分隔条竖向 => 左右两栏
            float len = vertical ? final.Width : final.Height;
            float a = UIAlignment.Clamp(len * Ratio - Splitter * 0.5f, 0f, len);
            float b = System.Math.Max(0f, len - a - Splitter);
            UIRect ra = vertical ? new UIRect(final.X, final.Y, a, final.Height) : new UIRect(final.X, final.Y, final.Width, a);
            UIRect rb = vertical ? new UIRect(final.X + a + Splitter, final.Y, b, final.Height)
                                : new UIRect(final.X, final.Y + a + Splitter, final.Width, b);
            if (kids.Count > 0) kids[0].Arrange(ra);
            if (kids.Count > 1) kids[1].Arrange(rb);
            if (kids.Count > 2)
            {
                var bar = kids[2];
                var rs = vertical ? new UIRect(final.X + a, final.Y, Splitter, final.Height)
                                  : new UIRect(final.X, final.Y + a, final.Width, Splitter);
                bar.Arrange(rs);
            }
        }
    }

    /// <summary>可拖动比例分隔容器：左右/上下两栏，比例钳制，分隔条自绘。</summary>
    public class UISplitContainer : UIControl
    {
        private readonly UISplitLayout _split = new UISplitLayout();
        private readonly UISplitter _bar;
        public UIElement First { get; private set; }
        public UIElement Second { get; private set; }
        public float Ratio { get => _split.Ratio; set { _split.Ratio = UIAlignment.Clamp(value, 0.05f, 0.95f); InvalidateArrange(); } }
        public UIOrientation Direction { get => _split.Direction; set { _split.Direction = value; _bar.Orientation = value; InvalidateArrange(); } }

        public UISplitContainer(UIElement first = null, UIElement second = null)
        {
            Layout = _split;
            _bar = new UISplitter(UIOrientation.Vertical);
            AddHandler("Drag", OnDrag);
            if (first != null) SetFirst(first);
            if (second != null) SetSecond(second);
            Add(_bar);
        }
        public void SetFirst(UIElement e)
        {
            if (First != null) Remove(First);
            First = e; if (e != null) Add(e);
            OrderChildren();
        }
        public void SetSecond(UIElement e)
        {
            if (Second != null) Remove(Second);
            Second = e; if (e != null) Add(e);
            OrderChildren();
        }
        private void OrderChildren()
        {
            // 布局器按添加顺序取前两个作为两栏、第三个作为分隔条
            if (First != null) { Remove(First); Add(First); }
            if (Second != null) { Remove(Second); Add(Second); }
            if (_bar != null) { Remove(_bar); Add(_bar); }
            InvalidateMeasure();
        }
        private void OnDrag(UIElement s, UIEventArgs e)
        {
            var p = e as UIPointerEventArgs;
            if (p == null) return;
            float len = Direction == UIOrientation.Vertical ? Bounds.Width : Bounds.Height;
            float delta = Direction == UIOrientation.Vertical ? p.Delta.X : p.Delta.Y;
            Ratio = Ratio + delta / System.Math.Max(1f, len);
            p.Handled = true;
        }
        protected override UIColor CurrentBackground() => Theme.Background;
    }
}
