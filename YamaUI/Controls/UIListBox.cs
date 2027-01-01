using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    /// <summary>列表：固定行高、单选/多选、键盘导航、滚轮滚动，按可见行绘制（可虚拟化）。</summary>
    public class UIListBox : UIControl
    {
        private readonly List<string> _items = new List<string>();
        private readonly HashSet<int> _selected = new HashSet<int>();
        private int _firstVisible;
        public float ItemHeight { get; set; } = 22f;
        public float FontSize { get; set; } = 14f;
        public bool AllowMultiSelect { get; set; }
        public event Action<int> SelectionChanged;
        public IList<string> Items => _items;
        public int Count => _items.Count;
        public int SelectedIndex { get => _selected.Count == 0 ? -1 : FirstSelected(); set { Select(value); } }
        /// <summary>只读多选集合；供 Outliner 之类的容器做批量操作（不暴露可变引用语义）。</summary>
        public IReadOnlyCollection<int> SelectedIndices => _selected;
        public int SelectedCount => _selected.Count;
        /// <summary>静默恢复选中态：不触发 SelectionChanged，避免"同步 UI → 又触发命令 → 再同步"递归。</summary>
        public void SetSelectedIndices(IEnumerable<int> indices)
        {
            _selected.Clear();
            if (indices != null)
                foreach (int i in indices)
                    if (i >= 0 && i < _items.Count) _selected.Add(i);
            InvalidateRender();
        }

        public UIListBox()
        {
            Focusable = true;
            CornerRadius = 3f;
            BorderThickness = 1f;
            ClipToBounds = true;
            AutoState = false;
            AddHandler("Click", OnClick);
            AddHandler("Wheel", OnWheel);
            AddHandler("KeyDown", OnKey);
        }
        private int FirstSelected() { foreach (int i in _selected) return i; return -1; }

        public void AddItem(string s) { _items.Add(s ?? ""); InvalidateRender(); }
        public void AddRange(IEnumerable<string> items) { foreach (var s in items) _items.Add(s ?? ""); InvalidateRender(); }
        public void ClearItems() { _items.Clear(); _selected.Clear(); _firstVisible = 0; InvalidateRender(); }

        private void Select(int idx, bool additive = false)
        {
            if (idx < 0 || idx >= _items.Count) return;
            if (!additive || !AllowMultiSelect) _selected.Clear();
            if (_selected.Contains(idx)) _selected.Remove(idx); else _selected.Add(idx);
            if (idx < _firstVisible) _firstVisible = idx;
            int visible = Math.Max(1, (int)(Bounds.Height / ItemHeight));
            if (idx >= _firstVisible + visible) _firstVisible = idx - visible + 1;
            InvalidateRender();
            if (SelectionChanged != null) SelectionChanged(idx);
        }

        private void OnClick(UIElement s, UIEventArgs e)
        {
            var p = e as UIPointerEventArgs;
            if (p == null) return;
            int idx = _firstVisible + (int)((p.Position.Y - Bounds.Y) / ItemHeight);
            Select(idx, p.Control || p.Meta);
            p.Handled = true;
        }
        private void OnWheel(UIElement s, UIEventArgs e)
        {
            var w = e as UIWheelEventArgs;
            if (w == null) return;
            int visible = Math.Max(1, (int)(Bounds.Height / ItemHeight));
            _firstVisible = (int)UIAlignment.Clamp(_firstVisible - (int)(w.DeltaY * 3f), 0, Math.Max(0, _items.Count - visible));
            InvalidateRender(); w.Handled = true;
        }
        private void OnKey(UIElement s, UIEventArgs e)
        {
            var k = e as UIKeyEventArgs;
            if (k == null || _items.Count == 0) return;
            int cur = _selected.Count == 0 ? _firstVisible : FirstSelected();
            if (k.Key == UIKey.Up) { Select(Math.Max(0, cur - 1)); k.Handled = true; }
            if (k.Key == UIKey.Down) { Select(Math.Min(_items.Count - 1, cur + 1)); k.Handled = true; }
            if (k.Key == UIKey.Home) { Select(0); k.Handled = true; }
            if (k.Key == UIKey.End) { Select(_items.Count - 1); k.Handled = true; }
        }

        protected override UIColor CurrentBackground() => Theme.Surface;
        protected override UIColor CurrentBorder() => Theme.Border;

        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            int visible = Math.Max(1, (int)(Bounds.Height / ItemHeight));
            for (int i = 0; i < visible && _firstVisible + i < _items.Count; i++)
            {
                int idx = _firstVisible + i;
                var row = new UIRect(Bounds.X + 1f, Bounds.Y + i * ItemHeight, Bounds.Width - 2f, ItemHeight);
                if (_selected.Contains(idx)) list.FillRect(row, Theme.Selection);
                else if (idx % 2 == 1) list.FillRect(row, Theme.SurfaceRaised);
                list.DrawText(_items[idx], new UIPoint(row.X + 6f, row.Center.Y), CurrentForeground(), FontSize, null, UITextFlags.Middle);
            }
            if (_items.Count > visible)
            {
                float ratio = (float)visible / _items.Count;
                float thumb = Math.Max(16f, Bounds.Height * ratio);
                float y = Bounds.Y + (_firstVisible / (float)(_items.Count - visible)) * (Bounds.Height - thumb);
                list.FillRoundedRect(new UIRect(Bounds.Right - 6f, y, 4f, thumb), Theme.BorderStrong, 2f);
            }
        }
    }
}
