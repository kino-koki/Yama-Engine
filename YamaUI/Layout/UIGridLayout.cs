using YamaUI.Core;

namespace YamaUI.Layout
{
    public struct UITrack
    {
        public float Value;      // 像素；正值 = 固定
        public bool IsStar;      // * 比例
        public bool IsAuto;      // 由内容决定
        public static UITrack Pixels(float v) => new UITrack { Value = v };
        public static UITrack Star(float v = 1f) => new UITrack { Value = v, IsStar = true };
        public static UITrack Auto => new UITrack { IsAuto = true };
    }

    /// <summary>
    /// 网格布局：固定 / 星号 / 自动 三种轨道，支持行列跨度。
    /// 附加属性（Row/Column/RowSpan/ColumnSpan）用静态稀疏字典，避免给每个元素塞字段。
    /// </summary>
    public sealed class UIGridLayout : UILayout
    {
        private static readonly Dictionary<UIElement, Cell> s_cells = new Dictionary<UIElement, Cell>();
        private struct Cell { public int Row; public int Col; public int RowSpan; public int ColSpan; }

        public List<UITrack> Rows { get; } = new List<UITrack>();
        public List<UITrack> Columns { get; } = new List<UITrack>();
        public float Spacing { get; set; } = 4f;

        public UIGridLayout() { Columns.Add(UITrack.Star()); }
        public UIGridLayout(int rows, int cols, float spacing = 4f)
        {
            Spacing = spacing;
            for (int i = 0; i < rows; i++) Rows.Add(UITrack.Star());
            for (int i = 0; i < cols; i++) Columns.Add(UITrack.Star());
        }

        public static void SetCell(UIElement e, int row, int col, int rowSpan = 1, int colSpan = 1)
        {
            s_cells[e] = new Cell { Row = row, Col = col, RowSpan = Math.Max(1, rowSpan), ColSpan = Math.Max(1, colSpan) };
            if (e.Parent != null) e.Parent.InvalidateMeasure();
        }
        private static Cell GetCell(UIElement e)
        {
            Cell c;
            return s_cells.TryGetValue(e, out c) ? c : new Cell { RowSpan = 1, ColSpan = 1 };
        }

        public override UISize Measure(UIElement owner, UISize available)
        {
            int nr = Math.Max(1, Rows.Count), nc = Math.Max(1, Columns.Count);
            var rowSize = new float[nr];
            var colSize = new float[nc];
            var kids = Visible(owner);
            // 第一遍：Auto 轨道由单格内容决定；星号/固定轨道先按可用空间估算
            float[] rw = Resolve(Rows, nr, available.Height, Spacing);
            float[] cw = Resolve(Columns, nc, available.Width, Spacing);
            foreach (var c in kids)
            {
                var cell = GetCell(c);
                float w = 0f, h = 0f;
                for (int j = 0; j < cell.ColSpan; j++) w += cw[Math.Min(cell.Col + j, nc - 1)];
                for (int j = 0; j < cell.RowSpan; j++) h += rw[Math.Min(cell.Row + j, nr - 1)];
                w += Spacing * (cell.ColSpan - 1);
                h += Spacing * (cell.RowSpan - 1);
                c.Measure(new UISize(w, h));
                if (cell.RowSpan == 1 && cell.Row < nr && Rows.Count > cell.Row && Rows[cell.Row].IsAuto)
                    rowSize[cell.Row] = Math.Max(rowSize[cell.Row], c.DesiredSize.Height);
                if (cell.ColSpan == 1 && cell.Col < nc && Columns.Count > cell.Col && Columns[cell.Col].IsAuto)
                    colSize[cell.Col] = Math.Max(colSize[cell.Col], c.DesiredSize.Width);
            }
            for (int i = 0; i < nr; i++) if (i < Rows.Count && !Rows[i].IsAuto) rowSize[i] = rw[i];
            for (int i = 0; i < nc; i++) if (i < Columns.Count && !Columns[i].IsAuto) colSize[i] = cw[i];
            _lastRows = rowSize; _lastCols = colSize;
            float tw = 0f, th = 0f;
            for (int i = 0; i < nc; i++) tw += colSize[i];
            for (int i = 0; i < nr; i++) th += rowSize[i];
            return new UISize(tw + Spacing * Math.Max(0, nc - 1), th + Spacing * Math.Max(0, nr - 1));
        }

        private float[] _lastRows = new float[1];
        private float[] _lastCols = new float[1];

        private static float[] Resolve(List<UITrack> tracks, int n, float available, float spacing)
        {
            var res = new float[n];
            float fixedSum = 0f, starSum = 0f;
            for (int i = 0; i < n; i++)
            {
                if (i >= tracks.Count) { starSum += 1f; res[i] = 0f; continue; }
                var t = tracks[i];
                if (t.IsAuto) { res[i] = 0f; }
                else if (t.IsStar) { starSum += Math.Max(0f, t.Value); }
                else { res[i] = t.Value; fixedSum += t.Value; }
            }
            float rest = available - fixedSum - spacing * Math.Max(0, n - 1);
            if (rest < 0f || float.IsPositiveInfinity(available)) rest = 0f;
            if (starSum > 0f)
            {
                for (int i = 0; i < n; i++)
                {
                    if (i >= tracks.Count) { res[i] = rest / starSum; continue; }
                    var t = tracks[i];
                    if (t.IsStar) res[i] = rest * Math.Max(0f, t.Value) / starSum;
                }
            }
            return res;
        }

        public override void Arrange(UIElement owner, UIRect final)
        {
            int nr = Math.Max(1, Rows.Count), nc = Math.Max(1, Columns.Count);
            float[] rw = Resolve(Rows, nr, final.Height, Spacing);
            float[] cw = Resolve(Columns, nc, final.Width, Spacing);
            if (_lastRows.Length == nr) for (int i = 0; i < nr; i++) if (i < Rows.Count && Rows[i].IsAuto) rw[i] = Math.Max(rw[i], _lastRows[i]);
            if (_lastCols.Length == nc) for (int i = 0; i < nc; i++) if (i < Columns.Count && Columns[i].IsAuto) cw[i] = Math.Max(cw[i], _lastCols[i]);
            var rowY = new float[nr]; var colX = new float[nc];
            float y = final.Y;
            for (int i = 0; i < nr; i++) { rowY[i] = y; y += rw[i] + Spacing; }
            float x = final.X;
            for (int i = 0; i < nc; i++) { colX[i] = x; x += cw[i] + Spacing; }
            foreach (var c in Visible(owner))
            {
                var cell = GetCell(c);
                int r = Math.Min(Math.Max(cell.Row, 0), nr - 1);
                int col = Math.Min(Math.Max(cell.Col, 0), nc - 1);
                float w = 0f, h = 0f;
                for (int j = 0; j < cell.ColSpan && col + j < nc; j++) w += cw[col + j];
                for (int j = 0; j < cell.RowSpan && r + j < nr; j++) h += rw[r + j];
                w += Spacing * (cell.ColSpan - 1);
                h += Spacing * (cell.RowSpan - 1);
                UIRect slot = new UIRect(colX[col], rowY[r], w, h);
                ApplyAlignment(c, ref slot);
                c.Arrange(slot);
            }
        }
    }
}
