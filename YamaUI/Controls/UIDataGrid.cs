using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    public sealed class UIGridColumn
    {
        public string Header;
        public float Width;
        public bool Sortable = true;
        public UIGridColumn(string header, float width = 100f) { Header = header ?? ""; Width = width; }
    }
    public sealed class UIGridRow
    {
        public string[] Cells;
        public object Tag;
        public UIGridRow(string[] cells) { Cells = cells ?? new string[0]; }
    }

    /// <summary>数据网格：表头排序、列宽、斑马纹、点击选行、键盘翻页。</summary>
    public class UIDataGrid : UIControl
    {
        private readonly List<UIGridColumn> _cols = new List<UIGridColumn>();
        private readonly List<UIGridRow> _rows = new List<UIGridRow>();
        private int _sortCol = -1;
        private bool _asc = true;
        private int _selected = -1;
        private int _first;
        public float HeaderHeight { get; set; } = 26f;
        public float RowHeight { get; set; } = 22f;
        public float FontSize { get; set; } = 14f;
        public IList<UIGridColumn> Columns => _cols;
        public IList<UIGridRow> Rows => _rows;

        public UIDataGrid()
        {
            Focusable = true;
            ClipToBounds = true;
            AutoState = false;
            CornerRadius = 3f;
            BorderThickness = 1f;
            AddHandler("Click", OnClick);
            AddHandler("Wheel", OnWheel);
        }

        public void AddRow(string[] cells) { _rows.Add(new UIGridRow(cells)); InvalidateRender(); }
        public void ClearRows() { _rows.Clear(); _selected = -1; _first = 0; InvalidateRender(); }

        public void SortBy(int col, bool ascending)
        {
            if (col < 0 || col >= _cols.Count) return;
            _sortCol = col; _asc = ascending;
            _rows.Sort((a, b) =>
            {
                string x = col < a.Cells.Length ? a.Cells[col] : "";
                string y = col < b.Cells.Length ? b.Cells[col] : "";
                float fx, fy;
                int cmp = float.TryParse(x, out fx) && float.TryParse(y, out fy)
                    ? fx.CompareTo(fy) : string.Compare(x, y, System.StringComparison.Ordinal);
                return ascending ? cmp : -cmp;
            });
            InvalidateRender();
        }

        private float ColumnX(int col)
        {
            float x = Bounds.X;
            for (int i = 0; i < col && i < _cols.Count; i++) x += _cols[i].Width;
            return x;
        }
        private void OnClick(UIElement s, UIEventArgs e)
        {
            var p = e as UIPointerEventArgs;
            if (p == null) return;
            if (p.Position.Y <= Bounds.Y + HeaderHeight)
            {
                int col = -1; float x = Bounds.X;
                for (int i = 0; i < _cols.Count; i++)
                { if (p.Position.X >= x && p.Position.X < x + _cols[i].Width) { col = i; break; } x += _cols[i].Width; }
                if (col >= 0 && _cols[col].Sortable) SortBy(col, _sortCol == col ? !_asc : true);
                p.Handled = true; return;
            }
            _selected = _first + (int)((p.Position.Y - Bounds.Y - HeaderHeight) / RowHeight);
            InvalidateRender(); p.Handled = true;
        }
        private void OnWheel(UIElement s, UIEventArgs e)
        {
            var w = e as UIWheelEventArgs;
            if (w == null) return;
            int vis = (int)((Bounds.Height - HeaderHeight) / RowHeight);
            _first = (int)UIAlignment.Clamp(_first - (int)(w.DeltaY * 3f), 0, System.Math.Max(0, _rows.Count - vis));
            InvalidateRender(); w.Handled = true;
        }

        protected override UIColor CurrentBackground() => Theme.Surface;
        protected override UIColor CurrentBorder() => Theme.Border;

        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            var head = new UIRect(Bounds.X, Bounds.Y, Bounds.Width, HeaderHeight);
            list.FillRect(head, Theme.SurfaceRaised);
            for (int c = 0; c < _cols.Count; c++)
            {
                float x = ColumnX(c);
                string label = _cols[c].Header + (_sortCol == c ? (_asc ? " ^" : " v") : "");
                list.DrawText(label, new UIPoint(x + 6f, head.Center.Y), Theme.Text, FontSize, null, UITextFlags.Middle);
                list.DrawLine(new UIPoint(x + _cols[c].Width, head.Y), new UIPoint(x + _cols[c].Width, Bounds.Bottom), Theme.Border, 1f);
            }
            list.DrawLine(new UIPoint(Bounds.X, head.Bottom), new UIPoint(Bounds.Right, head.Bottom), Theme.BorderStrong, 1f);
            int vis = (int)((Bounds.Height - HeaderHeight) / RowHeight);
            for (int i = 0; i < vis && _first + i < _rows.Count; i++)
            {
                int idx = _first + i;
                var row = _rows[idx];
                var r = new UIRect(Bounds.X, head.Bottom + i * RowHeight, Bounds.Width, RowHeight);
                if (idx == _selected) list.FillRect(r, Theme.Selection);
                else if (idx % 2 == 1) list.FillRect(r, Theme.Background);
                for (int c = 0; c < _cols.Count && c < row.Cells.Length; c++)
                    list.DrawText(row.Cells[c], new UIPoint(ColumnX(c) + 6f, r.Center.Y),
                        CurrentForeground(), FontSize, null, UITextFlags.Middle);
            }
        }
    }
}
