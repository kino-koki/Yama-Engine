using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Immediate
{
    /// <summary>
    /// 即时模式前端：每帧由调用方重新描述 UI，控件调用同时完成「布局 + 命中 + 绘制」。
    /// 设计参照 Dear ImGui (MIT) 的 immediate-mode / ImGuiContext / ImDrawList 与
    /// Nuklear (MIT 或公有领域) 的「输入状态进、绘制命令出、无全局隐藏状态」，
    /// 但实现为 YamaUI 保留模式树的互补前端：共享同一份 UIRenderList 与 IUIRenderBackend，
    /// 状态放在实例字典而非全局上下文，ID 用栈路径而非字符串哈希。未拷贝任何第三方源码。
    /// </summary>
    public sealed class UIImmediate
    {
        private readonly UIRenderList _list = new UIRenderList();
        private readonly Dictionary<string, UIWidgetState> _states = new Dictionary<string, UIWidgetState>();
        private readonly List<string> _idStack = new List<string>();
        private readonly List<UIRect> _panels = new List<UIRect>();
        private UITheme _theme = UITheme.Dark();
        private UIPoint _cursor;
        private UIPoint _pointer;
        private bool _pointerDown;
        private bool _prevDown;
        private long _frame;
        private bool _sameLine;
        private string _activeId;

        public UITheme Theme { get => _theme; set => _theme = value ?? UITheme.Dark(); }
        public float Spacing { get; set; } = 6f;
        public float ControlHeight { get; set; } = 26f;
        public float PanelPadding { get; set; } = 8f;
        public int WidgetCount => _states.Count;
        public int StateCount => _states.Count;
        public long Frame => _frame;
        public UIRenderList List => _list;
        public string CurrentId => string.Join("/", _idStack);

        public UIImmediate() { }

        public void BeginFrame(UISize viewport, UIPoint pointer, bool pointerDown)
        {
            _frame++;
            _list.Clear();
            _idStack.Clear();
            _panels.Clear();
            _pointer = pointer;
            _pointerDown = pointerDown;
            _cursor = new UIPoint(PanelPadding, PanelPadding);
            _sameLine = false;
            _list.FillRect(new UIRect(0f, 0f, viewport.Width, viewport.Height), _theme.Background);
        }

        public UIRenderList EndFrame()
        {
            _prevDown = _pointerDown;
            return _list;
        }

        public object PeekState(string id)
        {
            UIWidgetState s;
            return _states.TryGetValue(id ?? "", out s) ? s : null;
        }
        private UIWidgetState State(string id)
        {
            UIWidgetState s;
            if (!_states.TryGetValue(id, out s)) { s = new UIWidgetState { Id = id }; _states[id] = s; }
            s.LastFrame = _frame;
            return s;
        }
        private bool WasActiveLastFrame(string id)
        {
            UIWidgetState s;
            return _states.TryGetValue(id, out s) && s.LastFrame >= _frame - 1;
        }
        private string Enter(string label)
        {
            _idStack.Add(label ?? "");
            return string.Join("/", _idStack);
        }
        private void Leave() { if (_idStack.Count > 0) _idStack.RemoveAt(_idStack.Count - 1); }

        private UIRect Take(float width, float height)
        {
            var p = _panels.Count > 0 ? _panels[_panels.Count - 1] : new UIRect(0f, 0f, 0f, 0f);
            float x = p.X + _cursor.X;
            float y = p.Y + _cursor.Y;
            return new UIRect(x, y, width, height);
        }
        private void Advance(float width, float height)
        {
            if (_sameLine) { _cursor.X += width + Spacing; return; }
            _cursor.Y += height + Spacing;
            _cursor.X = PanelPadding;
        }

        // ---------- 容器 ----------
        public void BeginPanel(string name, UIRect rect)
        {
            string id = Enter(name);
            var st = State(id);
            st.LastRect = rect;
            _list.FillRoundedRect(rect, _theme.Surface, _theme.CornerRadius);
            _list.DrawRoundedRect(rect, _theme.BorderStrong, _theme.CornerRadius, 1f);
            var bar = new UIRect(rect.X, rect.Y, rect.Width, 24f);
            _list.FillRoundedRect(new UIRect(rect.X, rect.Y, rect.Width, 26f), _theme.SurfaceRaised, _theme.CornerRadius);
            _list.DrawText(name, new UIPoint(bar.X + 10f, bar.Center.Y), _theme.Text, 14f, null, UITextFlags.Middle);
            _list.PushClip(rect);
            _panels.Add(rect);
            _cursor = new UIPoint(PanelPadding, 30f);
        }
        public void EndPanel()
        {
            if (_panels.Count > 0) _panels.RemoveAt(_panels.Count - 1);
            _list.PopClip();
            Leave();
        }

        public void SameLine() { _sameLine = true; }
        public void Separator()
        {
            var p = CurrentPanel();
            _list.DrawLine(new UIPoint(p.X + PanelPadding, p.Y + _cursor.Y + 4f),
                new UIPoint(p.Right - PanelPadding, p.Y + _cursor.Y + 4f), _theme.Border, 1f);
            Advance(0f, 8f);
        }
        private UIRect CurrentPanel() => _panels.Count > 0 ? _panels[_panels.Count - 1] : new UIRect(0f, 0f, 800f, 600f);

        // ---------- 控件 ----------
        public void Text(string text)
        {
            string id = Enter("#text" + text);
            var r = Take(CurrentPanel().Width - PanelPadding * 2f, 18f);
            _list.DrawText(text ?? "", new UIPoint(r.X, r.Center.Y), _theme.Text, 14f, null, UITextFlags.Middle);
            Advance(r.Width, 18f);
            State(id).LastRect = r;
            Leave();
        }

        public bool Button(string label)
        {
            string id = Enter(label);
            var st = State(id);
            var r = Take(System.Math.Min(160f, CurrentPanel().Width - PanelPadding * 2f), ControlHeight);
            st.LastRect = r;
            bool hover = r.Contains(_pointer);
            st.Hovered = hover;
            bool downEdge = _pointerDown && !_prevDown;
            bool clicked = hover && downEdge;
            if (clicked) { _activeId = id; st.Active = true; }
            else if (!_pointerDown && _activeId == id) { st.Active = false; _activeId = null; }
            var bg = st.Active ? _theme.AccentPressed : hover ? _theme.AccentHover : _theme.Accent;
            _list.FillRoundedRect(r, bg, _theme.CornerRadius);
            _list.DrawText(label, r.Center, _theme.Text, 14f, null, UITextFlags.Center | UITextFlags.Middle);
            Advance(r.Width, r.Height);
            Leave();
            return clicked;
        }

        public float Slider(string label, float value, float min, float max)
        {
            string id = Enter(label);
            bool carried = WasActiveLastFrame(id);
            var st = State(id);
            float w = System.Math.Min(220f, CurrentPanel().Width - PanelPadding * 2f);
            var r = Take(w, ControlHeight);
            st.LastRect = r;
            bool hover = r.Contains(_pointer);
            st.Hovered = hover;
            float v = carried ? st.FloatValue : value;
            if (_pointerDown && hover)
            {
                float t = UIAlignment.Clamp((_pointer.X - r.X) / System.Math.Max(1f, r.Width), 0f, 1f);
                st.FloatValue = min + t * (max - min);
                v = st.FloatValue;
                _activeId = id;
            }
            else if (!_pointerDown && _activeId == id) _activeId = null;
            st.FloatValue = v;
            float t2 = max > min ? (v - min) / (max - min) : 0f;
            var track = new UIRect(r.X, r.Center.Y - 3f, r.Width, 6f);
            _list.FillRoundedRect(track, _theme.SurfaceRaised, 3f);
            _list.FillRoundedRect(new UIRect(track.X, track.Y, track.Width * t2, 6f), _theme.Accent, 3f);
            _list.FillRoundedRect(new UIRect(track.X + track.Width * t2 - 5f, track.Center.Y - 7f, 10f, 14f), _theme.AccentHover, 3f);
            _list.DrawText(label + " " + v.ToString("0.00"), new UIPoint(r.X, r.Y + 2f), _theme.TextMuted, 12f, null, UITextFlags.None);
            Advance(r.Width, r.Height);
            Leave();
            return v;
        }

        public bool Checkbox(string label, bool value)
        {
            string id = Enter(label);
            bool carried = WasActiveLastFrame(id);
            var st = State(id);
            var r = Take(CurrentPanel().Width - PanelPadding * 2f, ControlHeight);
            st.LastRect = r;
            bool v = carried ? st.BoolValue : value;
            if (r.Contains(_pointer) && _pointerDown && !_prevDown) v = !v;
            st.BoolValue = v;
            var box = new UIRect(r.X, r.Center.Y - 8f, 16f, 16f);
            _list.FillRoundedRect(box, _theme.SurfaceRaised, 3f);
            _list.DrawRoundedRect(box, _theme.BorderStrong, 3f, 1f);
            if (v) _list.DrawLine(new UIPoint(box.X + 3f, box.Y + 8f), new UIPoint(box.X + 7f, box.Y + 12f), _theme.Accent, 2f);
            if (v) _list.DrawLine(new UIPoint(box.X + 7f, box.Y + 12f), new UIPoint(box.X + 13f, box.Y + 4f), _theme.Accent, 2f);
            _list.DrawText(label, new UIPoint(box.Right + 8f, r.Center.Y), _theme.Text, 14f, null, UITextFlags.Middle);
            Advance(r.Width, r.Height);
            Leave();
            return v;
        }

        public int Combo(string label, string[] items, int selected)
        {
            string id = Enter(label);
            bool carried = WasActiveLastFrame(id);
            var st = State(id);
            var r = Take(System.Math.Min(220f, CurrentPanel().Width - PanelPadding * 2f), ControlHeight);
            st.LastRect = r;
            int v = carried ? st.IntValue : selected;
            if (r.Contains(_pointer) && _pointerDown && !_prevDown && items != null && items.Length > 0)
                v = (v + 1) % items.Length;
            st.IntValue = v;
            _list.FillRoundedRect(r, _theme.SurfaceRaised, _theme.CornerRadius);
            _list.DrawRoundedRect(r, _theme.Border, _theme.CornerRadius, 1f);
            string t = items != null && items.Length > 0 ? items[System.Math.Min(System.Math.Max(v, 0), items.Length - 1)] : label;
            _list.DrawText(label + ": " + t + "  v", new UIPoint(r.X + 8f, r.Center.Y), _theme.Text, 14f, null, UITextFlags.Middle);
            Advance(r.Width, r.Height);
            Leave();
            return v;
        }
    }
}
