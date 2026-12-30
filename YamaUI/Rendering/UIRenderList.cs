using YamaUI.Core;

namespace YamaUI.Rendering
{
    /// <summary>命令录制器。控件只往这里追加 struct，不接触任何平台 API。</summary>
    public sealed class UIRenderList
    {
        private readonly List<UIRenderCommand> _commands = new List<UIRenderCommand>(256);
        private readonly List<float> _opacityStack = new List<float>();
        private float _opacity = 1f;
        private int _clipDepth;

        public List<UIRenderCommand> Commands => _commands;
        public int Count => _commands.Count;
        public int ClipDepth => _clipDepth;

        public void Clear() { _commands.Clear(); _opacityStack.Clear(); _opacity = 1f; _clipDepth = 0; }
        private void Add(UIRenderCommand c) { _commands.Add(c); }
        private UIColor Shade(UIColor c) => c.WithAlpha((byte)(c.A * _opacity));

        public void PushClip(UIRect r)
        { _clipDepth++; Add(new UIRenderCommand { Op = UIRenderOp.PushClip, Rect = r }); }
        public void PopClip()
        { if (_clipDepth > 0) { _clipDepth--; Add(new UIRenderCommand { Op = UIRenderOp.PopClip }); } }
        public void PushOpacity(float o)
        { _opacityStack.Add(_opacity); _opacity = UIAlignment.Clamp(_opacity * o, 0f, 1f); Add(new UIRenderCommand { Op = UIRenderOp.PushOpacity, Opacity = o }); }
        public void PopOpacity()
        {
            if (_opacityStack.Count == 0) return;
            int last = _opacityStack.Count - 1;
            _opacity = _opacityStack[last]; _opacityStack.RemoveAt(last);
            Add(new UIRenderCommand { Op = UIRenderOp.PopOpacity });
        }

        public void FillRect(UIRect r, UIColor c)
        { if (r.Width > 0f && r.Height > 0f) Add(new UIRenderCommand { Op = UIRenderOp.FillRect, Rect = r, Color = Shade(c) }); }
        public void FillRoundedRect(UIRect r, UIColor c, float radius)
        { if (r.Width > 0f && r.Height > 0f) Add(new UIRenderCommand { Op = UIRenderOp.FillRoundedRect, Rect = r, Color = Shade(c), Radius = radius }); }
        public void DrawRect(UIRect r, UIColor c, float thickness = 1f)
        { Add(new UIRenderCommand { Op = UIRenderOp.DrawRect, Rect = r, Color = Shade(c), Thickness = thickness }); }
        public void DrawRoundedRect(UIRect r, UIColor c, float radius, float thickness = 1f)
        { Add(new UIRenderCommand { Op = UIRenderOp.DrawRoundedRect, Rect = r, Color = Shade(c), Radius = radius, Thickness = thickness }); }
        public void DrawLine(UIPoint a, UIPoint b, UIColor c, float thickness = 1f)
        { Add(new UIRenderCommand { Op = UIRenderOp.DrawLine, A = a, B = b, Color = Shade(c), Thickness = thickness }); }
        public void FillTriangle(UIPoint a, UIPoint b, UIPoint c, UIColor color)
        { Add(new UIRenderCommand { Op = UIRenderOp.FillTriangle, A = a, B = b, C = c, Color = Shade(color) }); }
        public void DrawText(string text, UIPoint at, UIColor c, float size, UIBitmapFont font = null, UITextFlags flags = UITextFlags.None)
        {
            if (string.IsNullOrEmpty(text)) return;
            Add(new UIRenderCommand { Op = UIRenderOp.DrawText, Text = text, A = at, Color = Shade(c),
                FontSize = size, Font = font, Flags = flags });
        }
        public void DrawImage(int imageId, UIRect dest, UIRect source, UIColor tint)
        { Add(new UIRenderCommand { Op = UIRenderOp.DrawImage, ImageId = imageId, Rect = dest, Source = source, Color = Shade(tint) }); }

        /// <summary>合批统计：连续同类型且同裁剪域的命令可合并为一次绘制。</summary>
        public int CountBatches()
        {
            if (_commands.Count == 0) return 0;
            int batches = 0;
            UIRenderOp prev = (UIRenderOp)(-1);
            foreach (var c in _commands)
            {
                if (c.Op == UIRenderOp.PushClip || c.Op == UIRenderOp.PopClip ||
                    c.Op == UIRenderOp.PushOpacity || c.Op == UIRenderOp.PopOpacity || c.Op != prev)
                    batches++;
                prev = c.Op;
            }
            return batches;
        }
    }

    public interface IUIRenderBackend
    {
        void Begin(UISize viewport);
        void Execute(UIRenderList list);
        void End();
    }
}
