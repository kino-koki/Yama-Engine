namespace YamaUI.Core
{
    public enum UIRoutingStrategy { Direct, Bubble, Tunnel }

    /// <summary>统一事件参数。指针/键盘/文本事件都从这里派生，路由逻辑只有一份。</summary>
    public class UIEventArgs
    {
        public UIElement Source;
        public UIElement OriginalSource;
        public string EventName;
        public UIRoutingStrategy Strategy = UIRoutingStrategy.Bubble;
        public bool Handled;
        public double Timestamp;
        public object Tag;
    }

    public sealed class UIPointerEventArgs : UIEventArgs
    {
        public UIPoint Position;
        public UIPoint Delta;
        public int PointerId;
        public int Button;
        public int ClickCount;
        public float Pressure;
        public bool Alt, Control, Shift, Meta;
    }

    public sealed class UIKeyEventArgs : UIEventArgs
    {
        public UIKey Key;
        public char Character;
        public int Repeat;
        public bool Alt, Control, Shift, Meta;
    }

    public sealed class UITextEventArgs : UIEventArgs
    {
        public string Text;
    }

    public sealed class UIWheelEventArgs : UIEventArgs
    {
        public float DeltaX;
        public float DeltaY;
        public UIPoint Position;
    }

    public sealed class UIValueEventArgs : UIEventArgs
    {
        public object OldValue;
        public object NewValue;
    }

    public enum UIKey
    {
        None = 0, Backspace = 8, Tab = 9, Enter = 13, Shift = 16, Control = 17,
        Alt = 18, Escape = 27, Space = 32, PageUp = 33, PageDown = 34,
        D0 = 48, D1 = 49, D2 = 50, D3 = 51, D4 = 52, D5 = 53, D6 = 54, D7 = 55, D8 = 56, D9 = 57,
        End = 35, Home = 36, Left = 37, Up = 38, Right = 39, Down = 40,
        Insert = 45, Delete = 46, A = 65, B = 66, C = 67, D = 68, E = 69,
        F = 70, G = 71, H = 72, I = 73, J = 74, K = 75, L = 76, M = 77,
        N = 78, O = 79, P = 80, Q = 81, R = 82, S = 83, T = 84, U = 85,
        V = 86, W = 87, X = 88, Y = 89, Z = 90, F1 = 112, F2 = 113,
        F3 = 114, F4 = 115, F5 = 116, F6 = 117, F7 = 118, F8 = 119,
        F9 = 120, F10 = 121, F11 = 122, F12 = 123
    }

    public delegate void UIEventHandler(UIElement sender, UIEventArgs e);
}
