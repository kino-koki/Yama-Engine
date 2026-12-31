using YamaUI.Core;

namespace YamaUI.Rendering
{
    public enum UIRenderOp
    {
        FillRect, FillRoundedRect, DrawRect, DrawRoundedRect, DrawLine,
        DrawText, DrawImage, PushClip, PopClip, PushOpacity, PopOpacity,
        FillTriangle
    }

    [Flags]
    public enum UITextFlags
    {
        None = 0, Bold = 1, Center = 2, Right = 4, Middle = 8, NoClip = 16
    }

    /// <summary>
    /// 一条绘制命令 = 一个 struct。整棵 UI 树一帧只产生一个 List&lt;UIRenderCommand&gt;，
    /// 无控件对象、无可视化树、无每控件 draw call，天然可合批、可录制、可跨线程生成。
    /// </summary>
    public struct UIRenderCommand
    {
        public UIRenderOp Op;
        public UIRect Rect;
        public UIColor Color;
        public float Radius;
        public float Thickness;
        public UIPoint A;
        public UIPoint B;
        public UIPoint C;
        public string Text;
        public float FontSize;
        public UIBitmapFont Font;
        public UITextFlags Flags;
        public int ImageId;
        public UIRect Source;
        public float Opacity;
    }
}
