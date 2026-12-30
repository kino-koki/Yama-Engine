using YamaUI.Core;

namespace YamaUI.Rendering
{
    /// <summary>脏矩形收集与合并：相邻或重叠区域归并，供局部重绘/局部上传使用。</summary>
    public sealed class UIDirtyRects
    {
        private readonly List<UIRect> _rects = new List<UIRect>();
        public IList<UIRect> Rects => _rects;
        public int Count => _rects.Count;
        public int MergeLimit { get; set; } = 16;

        public void Clear() { _rects.Clear(); }
        public void Add(UIRect r)
        {
            if (r.Width <= 0f || r.Height <= 0f) return;
            _rects.Add(r);
            if (_rects.Count > MergeLimit) Merge();
        }
        public void AddRange(IEnumerable<UIRect> rs) { if (rs != null) foreach (var r in rs) Add(r); }

        public void Merge()
        {
            if (_rects.Count < 2) return;
            bool changed = true;
            int guard = 0;
            while (changed && guard++ < 64)
            {
                changed = false;
                for (int i = 0; i < _rects.Count && !changed; i++)
                    for (int j = i + 1; j < _rects.Count; j++)
                    {
                        var a = _rects[i]; var b = _rects[j];
                        if (!OverlapOrTouch(a, b)) continue;
                        float l = System.Math.Min(a.Left, b.Left), t = System.Math.Min(a.Top, b.Top);
                        float r = System.Math.Max(a.Right, b.Right), bo = System.Math.Max(a.Bottom, b.Bottom);
                        _rects[i] = new UIRect(l, t, r - l, bo - t);
                        _rects.RemoveAt(j);
                        changed = true;
                        break;
                    }
            }
        }
        private static bool OverlapOrTouch(UIRect a, UIRect b) =>
            a.Right >= b.Left && b.Right >= a.Left && a.Bottom >= b.Top && b.Bottom >= a.Top;

        public void Clip(UIRect bounds)
        {
            for (int i = _rects.Count - 1; i >= 0; i--)
            {
                var c = _rects[i].Intersect(bounds);
                if (c.Width <= 0f || c.Height <= 0f) _rects.RemoveAt(i);
                else _rects[i] = c;
            }
        }
        public float TotalArea()
        {
            float s = 0f;
            foreach (var r in _rects) s += r.Width * r.Height;
            return s;
        }
        public bool Contains(UIPoint p)
        {
            foreach (var r in _rects) if (r.Contains(p)) return true;
            return false;
        }
    }
}
