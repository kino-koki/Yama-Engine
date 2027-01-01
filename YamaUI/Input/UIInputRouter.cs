using YamaUI.Core;
using YamaUI.Platform;

namespace YamaUI.Input
{
    /// <summary>
    /// 统一输入路由：命中测试 -> 指针捕获 -> 手势 -> 路由事件 -> 焦点/快捷键。
    /// 平台层只需把原始事件转成 UIPointerEventArgs / UIKeyEventArgs 喂进来。
    /// </summary>
    public sealed class UIInputRouter
    {
        private UIElement _root;
        private readonly IUIWindowHost _host;
        private readonly UIFocusManager _focus;
        private readonly UIGestureRecognizer _gestures = new UIGestureRecognizer();
        private readonly Dictionary<int, UIElement> _captures = new Dictionary<int, UIElement>();
        private readonly Dictionary<int, UIPoint> _lastPositions = new Dictionary<int, UIPoint>();
        private UIElement _hover;
        private double _time;

        public UIFocusManager Focus => _focus;

        public void SetRoot(UIElement root)
        {
            _root = root;
            _focus.SetRoot(root);
            _captures.Clear();
            _hover = null;
        }
        public UIGestureRecognizer Gestures => _gestures;
        public UIElement Hovered => _hover;
        public double Time => _time;

        public UIInputRouter(UIElement root, IUIWindowHost host)
        {
            _root = root; _host = host;
            _focus = new UIFocusManager(root);
        }

        public void Advance(double delta)
        {
            _time += delta;
        }

        private UIElement Target(UIPointerEventArgs e)
        {
            UIElement cap;
            if (_captures.TryGetValue(e.PointerId, out cap) && cap != null) return cap;
            return _root.HitTest(e.Position);
        }

        public void PointerDown(UIPointerEventArgs e)
        {
            var t = _root.HitTest(e.Position);
            _lastPositions[e.PointerId] = e.Position;
            if (t != null)
            {
                _captures[e.PointerId] = t;
                if (t.Focusable) _focus.SetFocus(t);
                t.RaiseEvent(new UIEventArgs { EventName = "PreviewPointerDown", Strategy = UIRoutingStrategy.Tunnel });
                _gestures.OnDown(t, e, _time);
            }
            else
            {
                // HR-L：落空 PointerDown 必须清掉同一 pointerId 的旧捕获。
                // 否则后续 PointerMove 的 Target 会返回旧元素，指针被"粘住"
                // （CI 证据 4d2c1a23：HR-41 missed PointerDown clears stale capture 红灯）。
                _captures.Remove(e.PointerId);
            }
        }

        public void PointerMove(UIPointerEventArgs e)
        {
            UIPoint prev;
            if (!_lastPositions.TryGetValue(e.PointerId, out prev)) prev = e.Position;
            e.Delta = new UIPoint(e.Position.X - prev.X, e.Position.Y - prev.Y);
            _lastPositions[e.PointerId] = e.Position;
            var t = Target(e);
            if (t != null) _gestures.OnMove(t, e, _time);
            var hover = _captures.Count > 0 ? t : _root.HitTest(e.Position);
            if (!ReferenceEquals(hover, _hover))
            {
                if (_hover != null) _hover.RaiseEvent(new UIEventArgs { EventName = "PointerLeave", Strategy = UIRoutingStrategy.Direct });
                _hover = hover;
                if (_hover != null)
                {
                    _hover.RaiseEvent(new UIEventArgs { EventName = "PointerEnter", Strategy = UIRoutingStrategy.Direct });
                    if (_host != null) _host.SetCursor(UICursor.Default);
                }
            }
        }

        public void PointerUp(UIPointerEventArgs e)
        {
            var t = Target(e);
            if (t != null) _gestures.OnUp(t, e, _time);
            _captures.Remove(e.PointerId);
            _lastPositions.Remove(e.PointerId);
        }

        public void Capture(int pointerId, UIElement element) { _captures[pointerId] = element; }
        public void ReleaseCapture(int pointerId) { _captures.Remove(pointerId); }

        public void Wheel(UIWheelEventArgs e)
        {
            e.EventName = "Wheel";
            e.Source = e.Source ?? _root;
            var t = _root.HitTest(e.Position) ?? _root;
            t.RaiseEvent(e);
        }

        public void KeyDown(UIKeyEventArgs e)
        {
            var target = _focus.Focused ?? _root;
            target.RaiseEvent(new UIEventArgs { EventName = "PreviewKeyDown", Strategy = UIRoutingStrategy.Tunnel });
            if (e.Key == UIKey.Tab)
            {
                _focus.MoveNext(e.Shift);
                e.Handled = true;
            }
            e.EventName = "KeyDown";
            target.RaiseEvent(e);
        }

        public void KeyUp(UIKeyEventArgs e)
        {
            e.EventName = "KeyUp";
            (_focus.Focused ?? _root).RaiseEvent(e);
        }

        public void TextInput(UITextEventArgs e)
        {
            e.EventName = "TextInput";
            var t = _focus.Focused ?? _root;
            t.RaiseEvent(e);
        }
    }
}
