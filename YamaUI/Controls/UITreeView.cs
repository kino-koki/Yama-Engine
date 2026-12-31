using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    public sealed class UITreeNode
    {
        public string Label;
        public object Tag;
        public bool IsExpanded;
        public readonly List<UITreeNode> Children = new List<UITreeNode>();
        public UITreeNode(string label) { Label = label ?? ""; }
    }

    /// <summary>树视图：按可见行绘制（可虚拟化），展开/折叠、缩进、键盘导航。</summary>
    public class UITreeView : UIControl
    {
        private readonly List<UITreeNode> _nodes = new List<UITreeNode>();
        private readonly List<UITreeNode> _visible = new List<UITreeNode>();
        private readonly HashSet<UITreeNode> _selected = new HashSet<UITreeNode>();
        public float ItemHeight { get; set; } = 22f;
        public float Indent { get; set; } = 16f;
        public float FontSize { get; set; } = 14f;
        public IList<UITreeNode> Nodes => _nodes;
        public UITreeNode Selected { get { foreach (var n in _selected) return n; return null; } }

        public UITreeView()
        {
            Focusable = true;
            ClipToBounds = true;
            AutoState = false;
            CornerRadius = 3f;
            BorderThickness = 1f;
            AddHandler("Click", OnClick);
            AddHandler("Wheel", OnWheel);
        }
        private int _first;
        private void OnWheel(UIElement s, UIEventArgs e)
        {
            var w = e as UIWheelEventArgs;
            if (w == null) return;
            _first = (int)UIAlignment.Clamp(_first - (int)(w.DeltaY * 3f), 0, System.Math.Max(0, _visible.Count - 1));
            InvalidateRender(); w.Handled = true;
        }

        public List<UITreeNode> FlattenVisible()
        {
            _visible.Clear();
            Walk(_nodes, 0);
            return _visible;
        }
        private void Walk(List<UITreeNode> nodes, int depth)
        {
            foreach (var n in nodes)
            {
                _visible.Add(n);
                if (n.IsExpanded && n.Children.Count > 0) Walk(n.Children, depth + 1);
            }
        }

        private void OnClick(UIElement s, UIEventArgs e)
        {
            var p = e as UIPointerEventArgs;
            if (p == null) return;
            int idx = _first + (int)((p.Position.Y - Bounds.Y) / ItemHeight);
            var rows = FlattenVisible();
            if (idx < 0 || idx >= rows.Count) return;
            var n = rows[idx];
            float cx = Bounds.X + 8f;
            if (p.Position.X < cx + 14f && n.Children.Count > 0) n.IsExpanded = !n.IsExpanded;
            else { _selected.Clear(); _selected.Add(n); }
            InvalidateRender(); p.Handled = true;
        }

        protected override UIColor CurrentBackground() => Theme.Surface;
        protected override UIColor CurrentBorder() => Theme.Border;

        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            var rows = FlattenVisible();
            int visible = (int)(Bounds.Height / ItemHeight);
            var depths = new List<int>();
            ComputeDepths(_nodes, 0, depths);
            for (int i = 0; i < visible && _first + i < rows.Count; i++)
            {
                int idx = _first + i;
                var n = rows[idx];
                int d = idx < depths.Count ? depths[idx] : 0;
                var row = new UIRect(Bounds.X + 1f, Bounds.Y + i * ItemHeight, Bounds.Width - 2f, ItemHeight);
                if (_selected.Contains(n)) list.FillRect(row, Theme.Selection);
                float x = row.X + 6f + d * Indent;
                if (n.Children.Count > 0)
                    list.DrawText(n.IsExpanded ? "v" : ">", new UIPoint(x, row.Center.Y), Theme.TextMuted, FontSize, null, UITextFlags.Middle);
                list.DrawText(n.Label, new UIPoint(x + 14f, row.Center.Y), CurrentForeground(), FontSize, null, UITextFlags.Middle);
            }
        }
        private void ComputeDepths(List<UITreeNode> nodes, int depth, List<int> acc)
        {
            foreach (var n in nodes)
            {
                acc.Add(depth);
                if (n.IsExpanded && n.Children.Count > 0) ComputeDepths(n.Children, depth + 1, acc);
            }
        }
    }
}
