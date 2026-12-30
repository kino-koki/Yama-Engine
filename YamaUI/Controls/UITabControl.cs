using YamaUI.Core;
using YamaUI.Layout;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    public sealed class UITabItem
    {
        public string Header;
        public UIElement Content;
        public UITabItem(string header, UIElement content = null) { Header = header ?? ""; Content = content; }
    }

    internal sealed class UITabLayout : UILayout
    {
        public float HeaderHeight;
        public override UISize Measure(UIElement owner, UISize available)
        {
            foreach (var c in Visible(owner)) c.Measure(new UISize(available.Width, Math.Max(0f, available.Height - HeaderHeight)));
            return available.Deflate(0f, HeaderHeight);
        }
        public override void Arrange(UIElement owner, UIRect final)
        {
            var area = new UIRect(final.X, final.Y + HeaderHeight, final.Width, Math.Max(0f, final.Height - HeaderHeight));
            foreach (var c in Visible(owner)) c.Arrange(area);
        }
    }

    /// <summary>标签页：仅当前页内容参与布局与渲染，其余页保留在树中但不产生命令。</summary>
    public class UITabControl : UIControl
    {
        private readonly List<UITabItem> _tabs = new List<UITabItem>();
        private readonly UITabLayout _tabLayout = new UITabLayout();
        private int _selected = -1;
        public float HeaderHeight { get; set; } = 28f;
        public float FontSize { get; set; } = 14f;
        public event Action<int> SelectedChanged;
        public IList<UITabItem> Tabs => _tabs;
        public int SelectedIndex
        {
            get => _selected;
            set
            {
                int v = value < 0 ? -1 : Math.Min(value, _tabs.Count - 1);
                if (v == _selected) return;
                _selected = v;
                SyncContent();
                InvalidateMeasure();
                if (SelectedChanged != null) SelectedChanged(_selected);
            }
        }

        public UITabControl()
        {
            _tabLayout.HeaderHeight = HeaderHeight;
            Layout = _tabLayout;
            CornerRadius = 3f;
            AddHandler("Click", OnClick);
        }

        public void AddTab(UITabItem item)
        {
            if (item == null) return;
            _tabs.Add(item);
            if (_selected < 0) _selected = 0;
            SyncContent();
            InvalidateMeasure();
        }

        private void SyncContent()
        {
            ClearChildren();
            if (_selected >= 0 && _selected < _tabs.Count && _tabs[_selected].Content != null)
                Add(_tabs[_selected].Content);
        }

        private void OnClick(UIElement s, UIEventArgs e)
        {
            var p = e as UIPointerEventArgs;
            if (p == null || p.Position.Y > Bounds.Y + HeaderHeight) return;
            float x = Bounds.X;
            for (int i = 0; i < _tabs.Count; i++)
            {
                float w = UIBitmapFont.Instance.Measure(_tabs[i].Header) * (FontSize / 7f) + 20f;
                if (p.Position.X >= x && p.Position.X < x + w) { SelectedIndex = i; p.Handled = true; return; }
                x += w;
            }
        }

        protected override UIColor CurrentBackground() => Theme.Surface;

        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            float x = Bounds.X;
            for (int i = 0; i < _tabs.Count; i++)
            {
                float w = UIBitmapFont.Instance.Measure(_tabs[i].Header) * (FontSize / 7f) + 20f;
                var tab = new UIRect(x, Bounds.Y, w, HeaderHeight);
                if (i == _selected) list.FillRoundedRect(tab, Theme.SurfaceRaised, 3f);
                else list.FillRect(tab, Theme.Background);
                list.DrawText(_tabs[i].Header, tab.Center,
                    i == _selected ? Theme.Text : Theme.TextMuted, FontSize, null, UITextFlags.Center | UITextFlags.Middle);
                x += w;
            }
            list.DrawLine(new UIPoint(Bounds.X, Bounds.Y + HeaderHeight),
                new UIPoint(Bounds.Right, Bounds.Y + HeaderHeight), Theme.Border, 1f);
        }
    }
}
