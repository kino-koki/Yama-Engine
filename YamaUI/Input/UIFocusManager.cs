using YamaUI.Core;

namespace YamaUI.Input
{
    /// <summary>焦点管理：Tab 顺序、方向键导航、程序化聚焦，无平台焦点 API 依赖。</summary>
    public sealed class UIFocusManager
    {
        private UIElement _root;
        public UIElement Focused { get; private set; }

        public UIFocusManager(UIElement root) { _root = root; }

        public void SetRoot(UIElement root) { _root = root; Clear(); }

        public bool SetFocus(UIElement e)
        {
            if (e != null && (!e.Focusable || !e.IsEnabled || !e.IsVisible)) return false;
            if (ReferenceEquals(Focused, e)) return true;
            var old = Focused;
            Focused = e;
            if (old != null) old.RaiseEvent(new UIEventArgs { EventName = "LostFocus", Strategy = UIRoutingStrategy.Direct });
            if (e != null) e.RaiseEvent(new UIEventArgs { EventName = "GotFocus", Strategy = UIRoutingStrategy.Direct });
            return true;
        }

        public bool MoveNext(bool backward = false)
        {
            var order = UITree.FocusOrder(_root);
            if (order.Count == 0) return false;
            int idx = Focused == null ? -1 : order.IndexOf(Focused);
            int next = backward ? (idx <= 0 ? order.Count - 1 : idx - 1) : (idx + 1) % order.Count;
            return SetFocus(order[next]);
        }

        public void Clear() { SetFocus(null); }
    }
}
