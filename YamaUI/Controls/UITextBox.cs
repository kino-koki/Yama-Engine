using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    /// <summary>单行文本输入：光标、选择区、快捷键、占位符、只读、最大长度。</summary>
    public class UITextBox : UIControl
    {
        private string _text = "";
        private int _caret;
        private int _selStart = -1;
        private double _blink;
        private bool _caretVisible = true;

        public string Placeholder { get; set; } = "";
        public float FontSize { get; set; } = 14f;
        public bool IsReadOnly { get; set; }
        public int MaxLength { get; set; } = 4096;
        public bool IsPassword { get; set; }
        public event Action<string> TextChanged;
        /// <summary>Enter 提交：UI 层消费 Enter 后通知外部，避免与冒泡路由互相依赖。</summary>
        public event Action<string> Submitted;
        public YamaUI.Platform.IUIWindowHost ClipboardHost { get; set; }

        public string Text
        {
            get => _text;
            set
            {
                var v = value ?? "";
                if (v.Length > MaxLength) v = v.Substring(0, MaxLength);
                if (_text == v) return;
                _text = v;
                _caret = Math.Min(_caret, _text.Length);
                InvalidateRender();
                if (TextChanged != null) TextChanged(_text);
            }
        }
        public int CaretIndex { get => _caret; set { _caret = Math.Max(0, Math.Min(value, _text.Length)); InvalidateRender(); } }
        public int SelectionStart => _selStart;
        public int SelectionLength => _selStart < 0 ? 0 : Math.Abs(_caret - _selStart);
        public string SelectedText => _selStart < 0 ? "" : _text.Substring(Math.Min(_selStart, _caret), SelectionLength);

        public UITextBox(string text = "")
        {
            _text = text ?? "";
            Focusable = true;
            CornerRadius = 3f;
            BorderThickness = 1f;
            Height = 28f;
            AutoState = false;
            AddHandler("TextInput", OnTextInput);
            AddHandler("KeyDown", OnKeyDown);
            AddHandler("PointerDown", OnPointerDown);
            AddHandler("Drag", OnDragSelect);
        }

        private float Advance => UIBitmapFont.Instance.Advance * Math.Max(1, (int)Math.Round(FontSize / UIBitmapFont.Instance.NominalSize));

        private int IndexAt(float x)
        {
            float origin = Bounds.X + Padding.Left + 4f;
            int i = (int)Math.Round((x - origin) / Advance);
            return Math.Max(0, Math.Min(i, _text.Length));
        }

        private void OnTextInput(UIElement s, UIEventArgs e)
        {
            var te = e as UITextEventArgs;
            if (te == null || IsReadOnly || string.IsNullOrEmpty(te.Text)) return;
            Insert(te.Text);
            te.Handled = true;
        }

        private void OnKeyDown(UIElement s, UIEventArgs e)
        {
            var ke = e as UIKeyEventArgs;
            if (ke == null) return;
            bool mod = ke.Control || ke.Meta;
            switch (ke.Key)
            {
                case UIKey.Backspace:
                    if (!IsReadOnly)
                    {
                        if (SelectionLength > 0) DeleteSelection();
                        else if (_caret > 0) { _text = _text.Remove(_caret - 1, 1); _caret--; NotifyChanged(); }
                    }
                    ke.Handled = true; break;
                case UIKey.Delete:
                    if (!IsReadOnly)
                    {
                        if (SelectionLength > 0) DeleteSelection();
                        else if (_caret < _text.Length) { _text = _text.Remove(_caret, 1); NotifyChanged(); }
                    }
                    ke.Handled = true; break;
                case UIKey.Left:
                    if (ke.Shift && _selStart < 0) _selStart = _caret;
                    _caret = Math.Max(0, _caret - (mod ? WordStepBack() : 1));
                    if (!ke.Shift) _selStart = -1;
                    ke.Handled = true; break;
                case UIKey.Right:
                    if (ke.Shift && _selStart < 0) _selStart = _caret;
                    _caret = Math.Min(_text.Length, _caret + (mod ? WordStepForward() : 1));
                    if (!ke.Shift) _selStart = -1;
                    ke.Handled = true; break;
                case UIKey.Home: _caret = 0; _selStart = -1; ke.Handled = true; break;
                case UIKey.End: _caret = _text.Length; _selStart = -1; ke.Handled = true; break;
                case UIKey.A:
                    if (mod) { _selStart = 0; _caret = _text.Length; ke.Handled = true; }
                    break;
                case UIKey.C:
                    if (mod && ClipboardHost != null && SelectionLength > 0)
                    { ClipboardHost.SetClipboardText(SelectedText); ke.Handled = true; }
                    break;
                case UIKey.V:
                    if (mod && ClipboardHost != null && !IsReadOnly)
                    { Insert(ClipboardHost.GetClipboardText()); ke.Handled = true; }
                    break;
                case UIKey.X:
                    if (mod && ClipboardHost != null && !IsReadOnly && SelectionLength > 0)
                    { ClipboardHost.SetClipboardText(SelectedText); DeleteSelection(); ke.Handled = true; }
                    break;
                case UIKey.Enter:
                    ke.Handled = true;
                    if (Submitted != null) Submitted(_text);
                    break;
            }
            if (ke.Handled) InvalidateRender();
        }

        private int WordStepBack()
        {
            int i = _caret - 1;
            while (i > 0 && char.IsLetterOrDigit(_text[i - 1])) i--;
            return _caret - i;
        }
        private int WordStepForward()
        {
            int i = _caret;
            while (i < _text.Length && char.IsLetterOrDigit(_text[i])) i++;
            if (i == _caret) i++;
            return i - _caret;
        }

        private void Insert(string s)
        {
            if (SelectionLength > 0) DeleteSelection();
            if (_text.Length + s.Length > MaxLength) s = s.Substring(0, Math.Max(0, MaxLength - _text.Length));
            _text = _text.Insert(_caret, s);
            _caret += s.Length;
            _selStart = -1;
            NotifyChanged();
        }
        private void DeleteSelection()
        {
            int a = Math.Min(_selStart, _caret), len = SelectionLength;
            _text = _text.Remove(a, len);
            _caret = a; _selStart = -1;
            NotifyChanged();
        }
        private void NotifyChanged()
        {
            InvalidateRender();
            if (TextChanged != null) TextChanged(_text);
        }
        private void OnPointerDown(UIElement s, UIEventArgs e)
        {
            var pe = e as UIPointerEventArgs;
            if (pe == null) return;
            _caret = IndexAt(pe.Position.X);
            _selStart = -1;
            InvalidateRender();
        }
        private void OnDragSelect(UIElement s, UIEventArgs e)
        {
            var pe = e as UIPointerEventArgs;
            if (pe == null) return;
            if (_selStart < 0) _selStart = _caret;
            _caret = IndexAt(pe.Position.X);
            InvalidateRender();
        }

        public void TickCaret(double dt)
        {
            _blink += dt;
            if (_blink > 0.5) { _blink = 0; _caretVisible = !_caretVisible; InvalidateRender(); }
        }

        protected override UIColor CurrentBackground() => Theme.Surface;
        protected override UIColor CurrentBorder() => _state == UIState.Focused ? Theme.Accent : Theme.Border;

        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            int scale = Math.Max(1, (int)Math.Round(FontSize / UIBitmapFont.Instance.NominalSize));
            float originX = Bounds.X + Padding.Left + 4f;
            float originY = Bounds.Center.Y;
            if (SelectionLength > 0)
            {
                int a = Math.Min(_selStart, _caret);
                list.FillRect(new UIRect(originX + a * Advance, Bounds.Y + 3f,
                    SelectionLength * Advance, Bounds.Height - 6f), Theme.Selection);
            }
            if (_text.Length == 0 && !string.IsNullOrEmpty(Placeholder))
                list.DrawText(Placeholder, new UIPoint(originX, originY), Theme.TextMuted, FontSize, null, UITextFlags.Middle);
            else
            {
                string shown = IsPassword ? new string('*', _text.Length) : _text;
                list.DrawText(shown, new UIPoint(originX, originY), CurrentForeground(), FontSize, null, UITextFlags.Middle);
            }
            if (_state == UIState.Focused && _caretVisible)
                list.FillRect(new UIRect(originX + _caret * Advance, Bounds.Y + 5f, 1f, Bounds.Height - 10f), Theme.Text);
        }
    }
}
