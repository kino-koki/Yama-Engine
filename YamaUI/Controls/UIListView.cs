using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    /// <summary>
    /// 虚拟化列表：只渲染可见行，不创建千级子控件（对标 Clay 的 arena 低分配思路）。
    /// 支持 ItemTemplate 自定义行、平滑偏移、多选、键盘与滚轮。
    /// </summary>
    public class UIListView : UIControl
    {
        private readonly List<string> _items = new List<string>();
        private readonly HashSet<int> _selected = new HashSet<int>();
        private int _first;
        private float _pixelOffset;
        public float ItemHeight { get; set; } = 22f;
        public float FontSize { get; set; } = 14f;
        public Func<string, UIElement> ItemTemplate { get; set; }
        public bool AllowMultiSelect { get; set; }
        public event Action<int> SelectionChanged;
        public IList<string> Items => _items;
        public int Count => _items.Count;
        public int FirstVisible { get => _first; set => ScrollTo(value); }
        public int VisibleCount { get; private set; }
        public int SelectedIndex { get { foreach (int i in _selected) return i; return -1; } }

        public UIListView()
        {
            Focusable = true;
            ClipToBounds = true;
            AutoState = false;
            CornerRadius = 3f;
            BorderThickness = 1f;
            AddHandler("Click", OnClick);
            AddHandler("Wheel", OnWheel);
            AddHandler("KeyDown", OnKey);
        }

        public override void Measure(UISize available)
        {
            VisibleCount = (int)System.Math.Max(1f, System.Math.Ceiling(available.Height / ItemHeight)) + 1;
            base.Measure(available);
        }

        public void AddItem(string s) { _items.Add(s ?? ""); InvalidateRender(); }
        public void AddRange(IEnumerable<string> xs) { if (xs != null) foreach (var x in xs) _items.Add(x ?? ""); InvalidateRender(); }
        public void ClearItems() { _items.Clear(); _selected.Clear(); _first = 0; _pixelOffset = 0f; InvalidateRender(); }

        public void ScrollTo(int index)
        {
            int max = System.Math.Max(0, _items.Count - 1);
            _first = (int)UIAlignment.Clamp(index, 0, max);
            _pixelOffset = 0f;
            InvalidateRender();
        }
        public void ScrollBy(float pixels)
        {
            _pixelOffset += pixels;
            int rows = (int)(_pixelOffset / ItemHeight);
            _first = (int)UIAlignment.Clamp(_first + rows, 0, System.Math.Max(0, _items.Count - 1));
            _pixelOffset -= rows * ItemHeight;
            InvalidateRender();
        }

        private void Select(int idx, bool additive = false)
        {
            if (idx < 0 || idx >= _items.Count) return;
            if (!additive || !AllowMultiSelect) _selected.Clear();
            if (_selected.Contains(idx)) _selected.Remove(idx); else _selected.Add(idx);
            InvalidateRender();
            if (SelectionChanged != null) SelectionChanged(idx);
        }
        private void OnClick(UIElement s, UIEventArgs e)
        {
            var p = e as UIPointerEventArgs;
            if (p == null) return;
            int idx = _first + (int)((p.Position.Y - Bounds.Y - _pixelOffset) / ItemHeight);
            Select(idx, p.Control || p.Meta);
            p.Handled = true;
        }
        private void OnWheel(UIElement s, UIEventArgs e)
        {
            var w = e as UIWheelEventArgs;
            if (w == null) return;
            ScrollBy(-w.DeltaY * 3f * ItemHeight);
            w.Handled = true;
        }
        private void OnKey(UIElement s, UIEventArgs e)
        {
            var k = e as UIKeyEventArgs;
            if (k == null || _items.Count == 0) return;
            int cur = _selected.Count == 0 ? _first : SelectedIndex;
            if (k.Key == UIKey.Up) { Select(System.Math.Max(0, cur - 1)); k.Handled = true; }
            if (k.Key == UIKey.Down) { Select(System.Math.Min(_items.Count - 1, cur + 1)); k.Handled = true; }
            if (k.Key == UIKey.PageUp) { ScrollBy(-Bounds.Height); k.Handled = true; }
            if (k.Key == UIKey.PageDown) { ScrollBy(Bounds.Height); k.Handled = true; }
        }

        protected override UIColor CurrentBackground() => Theme.Surface;
        protected override UIColor CurrentBorder() => Theme.Border;

        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            VisibleCount = (int)System.Math.Max(1f, System.Math.Ceiling(Bounds.Height / ItemHeight)) + 1;
            for (int i = 0; i < VisibleCount && _first + i < _items.Count; i++)
            {
                int idx = _first + i;
                var row = new UIRect(Bounds.X + 1f, Bounds.Y + i * ItemHeight + _pixelOffset,
                    Bounds.Width - 2f, ItemHeight);
                if (_selected.Contains(idx)) list.FillRect(row, Theme.Selection);
                else if (idx % 2 == 1) list.FillRect(row, Theme.SurfaceRaised);
                list.PushClip(row);
                if (ItemTemplate != null)
                {
                    var el = ItemTemplate(_items[idx]);
                    if (el != null)
                    {
                        el.Measure(new UISize(row.Width, row.Height));
                        el.Arrange(row);
                        el.Render(list);
                    }
                }
                else
                    list.DrawText(_items[idx], new UIPoint(row.X + 6f, row.Center.Y),
                        CurrentForeground(), FontSize, null, UITextFlags.Middle);
                list.PopClip();
            }
            if (_items.Count > VisibleCount)
            {
                float ratio = (float)VisibleCount / _items.Count;
                float thumb = System.Math.Max(16f, Bounds.Height * ratio);
                float y = Bounds.Y + (_first / (float)System.Math.Max(1, _items.Count - VisibleCount)) * (Bounds.Height - thumb);
                list.FillRoundedRect(new UIRect(Bounds.Right - 6f, y, 4f, thumb), Theme.BorderStrong, 2f);
            }
        }
    }
}
