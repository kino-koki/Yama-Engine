namespace YamaUI.Core
{
    /// <summary>树遍历 / 查找 / 焦点顺序的静态工具。无可视化树与逻辑树双份结构。</summary>
    public static class UITree
    {
        public static UIElement FindByName(UIElement root, string name)
        {
            if (root == null) return null;
            if (root.Name == name) return root;
            foreach (var c in root.Children)
            {
                var r = FindByName(c, name);
                if (r != null) return r;
            }
            return null;
        }

        public static T FindOfType<T>(UIElement root) where T : UIElement
        {
            if (root == null) return null;
            if (root is T) return (T)root;
            foreach (var c in root.Children)
            {
                var r = FindOfType<T>(c);
                if (r != null) return r;
            }
            return null;
        }

        public static List<UIElement> Flatten(UIElement root)
        {
            var list = new List<UIElement>();
            Walk(root, list);
            return list;
        }
        private static void Walk(UIElement e, List<UIElement> acc)
        {
            if (e == null) return;
            acc.Add(e);
            foreach (var c in e.Children) Walk(c, acc);
        }

        public static List<UIElement> FocusOrder(UIElement root)
        {
            var all = Flatten(root);
            var res = new List<UIElement>();
            foreach (var e in all)
                if (e.Focusable && e.IsEnabled && e.IsVisible) res.Add(e);
            return res;
        }

        public static int Depth(UIElement e)
        {
            int d = 0;
            while (e != null && e.Parent != null) { d++; e = e.Parent; }
            return d;
        }

        public static UIRect BoundingBox(UIElement root)
        {
            var all = Flatten(root);
            if (all.Count == 0) return UIRect.Empty;
            float l = float.PositiveInfinity, t = float.PositiveInfinity;
            float r = float.NegativeInfinity, b = float.NegativeInfinity;
            foreach (var e in all)
            {
                if (!e.IsVisible) continue;
                l = Math.Min(l, e.Bounds.Left); t = Math.Min(t, e.Bounds.Top);
                r = Math.Max(r, e.Bounds.Right); b = Math.Max(b, e.Bounds.Bottom);
            }
            if (float.IsPositiveInfinity(l)) return UIRect.Empty;
            return new UIRect(l, t, r - l, b - t);
        }
    }
}
