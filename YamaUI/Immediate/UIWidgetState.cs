using YamaUI.Core;

namespace YamaUI.Immediate
{
    /// <summary>即时模式控件的持久小状态：只存交互必需字段，不放控件对象。</summary>
    public sealed class UIWidgetState
    {
        public string Id;
        public bool Hovered;
        public bool Active;
        public float FloatValue;
        public bool BoolValue;
        public string TextValue = "";
        public int IntValue;
        public UIRect LastRect;
        public long LastFrame;
    }
}
