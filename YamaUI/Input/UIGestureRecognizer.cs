using YamaUI.Core;

namespace YamaUI.Input
{
    /// <summary>手势识别：点击 / 双击 / 长按 / 拖拽阈值，全部基于指针事件流，无平台手势 API。</summary>
    public sealed class UIGestureRecognizer
    {
        private double _lastDownTime;
        private UIPoint _lastDownPos;
        private int _clicks;
        private bool _dragging;
        private bool _longPressed;

        public float DragThreshold { get; set; } = 4f;
        public double DoubleClickSeconds { get; set; } = 0.35;
        public double LongPressSeconds { get; set; } = 0.6;
        public bool IsDragging => _dragging;

        public void OnDown(UIElement target, UIPointerEventArgs e, double now)
        {
            double gap = now - _lastDownTime;
            float dist = (float)Math.Sqrt(Math.Pow(e.Position.X - _lastDownPos.X, 2) + Math.Pow(e.Position.Y - _lastDownPos.Y, 2));
            _clicks = (gap < DoubleClickSeconds && dist < DragThreshold) ? _clicks + 1 : 1;
            _lastDownTime = now; _lastDownPos = e.Position;
            _dragging = false; _longPressed = false;
            var ev = new UIPointerEventArgs { EventName = "PointerDown", Source = target, OriginalSource = target,
                Position = e.Position, PointerId = e.PointerId, Button = e.Button, ClickCount = _clicks,
                Alt = e.Alt, Control = e.Control, Shift = e.Shift, Meta = e.Meta, Timestamp = now };
            target.RaiseEvent(ev);
        }

        public void OnMove(UIElement target, UIPointerEventArgs e, double now)
        {
            float dx = e.Position.X - _lastDownPos.X;
            float dy = e.Position.Y - _lastDownPos.Y;
            float dist = (float)Math.Sqrt(dx * dx + dy * dy);
            if (!_dragging && dist >= DragThreshold)
            {
                _dragging = true;
                target.RaiseEvent(new UIPointerEventArgs { EventName = "DragStart", Position = e.Position,
                    Delta = e.Delta, PointerId = e.PointerId, Button = e.Button,
                    Alt = e.Alt, Control = e.Control, Shift = e.Shift, Meta = e.Meta, Timestamp = now });
            }
            if (_dragging)
                // 修饰键必须随 Drag 一起冒泡，否则 UI3DViewport 的 Shift+拖拽平移永远收不到 Shift（HR-手势保真）。
                target.RaiseEvent(new UIPointerEventArgs { EventName = "Drag", Position = e.Position,
                    Delta = e.Delta, PointerId = e.PointerId, Button = e.Button,
                    Alt = e.Alt, Control = e.Control, Shift = e.Shift, Meta = e.Meta, Timestamp = now });
            if (!_longPressed && now - _lastDownTime > LongPressSeconds)
            {
                _longPressed = true;
                target.RaiseEvent(new UIPointerEventArgs { EventName = "LongPress", Position = e.Position, Timestamp = now });
            }
            target.RaiseEvent(new UIPointerEventArgs { EventName = "PointerMove", Position = e.Position, Delta = e.Delta,
                PointerId = e.PointerId, Alt = e.Alt, Control = e.Control, Shift = e.Shift, Meta = e.Meta, Timestamp = now });
        }

        public void OnUp(UIElement target, UIPointerEventArgs e, double now)
        {
            if (_dragging)
                target.RaiseEvent(new UIPointerEventArgs { EventName = "DragEnd", Position = e.Position,
                    PointerId = e.PointerId, Button = e.Button,
                    Alt = e.Alt, Control = e.Control, Shift = e.Shift, Meta = e.Meta, Timestamp = now });
            // 修饰键必须随抬手/点击一起冒泡：UIListBox 的 Ctrl/⌘+点击多选、
            // 根路由的快捷键分发都依赖它（与 Drag 的 HR-手势保真同源）。
            target.RaiseEvent(new UIPointerEventArgs { EventName = "PointerUp", Position = e.Position,
                PointerId = e.PointerId, Button = e.Button, ClickCount = _clicks,
                Alt = e.Alt, Control = e.Control, Shift = e.Shift, Meta = e.Meta, Timestamp = now });
            if (!_dragging && !_longPressed)
            {
                target.RaiseEvent(new UIPointerEventArgs { EventName = _clicks >= 2 ? "DoubleClick" : "Click",
                    Position = e.Position, Button = e.Button, ClickCount = _clicks,
                    Alt = e.Alt, Control = e.Control, Shift = e.Shift, Meta = e.Meta, Timestamp = now });
            }
            _dragging = false;
        }
    }
}
