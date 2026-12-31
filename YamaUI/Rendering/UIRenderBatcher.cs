using YamaUI.Core;
using YamaUI.Text;

namespace YamaUI.Rendering
{
    /// <summary>
    /// 把 UIRenderList 的绘制命令编译成 UICommandBuffer（批次 + 顶点）。
    /// 借鉴 Dear ImGui (MIT) 的 ImDrawList/ImDrawCmd 与 Nuklear 的顶点缓冲输出思路，
    /// 但保留 YamaUI 的保留模式树与稀疏属性模型：命令流是输入，批次是输出，二者可独立测试。
    /// 连续同类型且同裁剪/透明度/纹理的命令合并为一个 batch，这是「底层极轻」的关键一跳。
    /// </summary>
    public sealed class UIRenderBatcher
    {
        public IUIFontProvider Font { get; set; } = UIBitmapFontProvider.Instance;
        public bool MergeAdjacent { get; set; } = true;
        public int LastCompiledCommands { get; private set; }
        public int LastTextCommands { get; private set; }
        private readonly Dictionary<UIBitmapFont, UIBitmapFontProvider> _providers =
            new Dictionary<UIBitmapFont, UIBitmapFontProvider>();

        private UIRect _clip = new UIRect(0f, 0f, 0f, 0f);
        private bool _hasClip;
        private float _opacity = 1f;
        // 与 UISoftwareBackend 一致：Pop 必须恢复父状态，而不是清空/重置为 1。
        // 否则 GPU 录制路径在嵌套裁剪/半透明层叠时会丢裁剪域与透明度。
        private readonly List<UIRect> _clipStack = new List<UIRect>();
        private readonly List<float> _opacityStack = new List<float>();
        private UIBatch _current;
        private bool _open;

        public void Compile(UIRenderList list, UICommandBuffer target)
        {
            if (list == null || target == null) return;
            target.Clear();
            _clip = new UIRect(0f, 0f, 0f, 0f); _hasClip = false;
            _opacity = 1f; _open = false;
            _clipStack.Clear(); _opacityStack.Clear();
            int merged = 0;
            foreach (var c in list.Commands)
            {
                switch (c.Op)
                {
                    case UIRenderOp.PushClip:
                        _clipStack.Add(_clip);
                        _clip = _hasClip ? _clip.Intersect(c.Rect) : c.Rect; _hasClip = true; break;
                    case UIRenderOp.PopClip:
                        if (_clipStack.Count > 0)
                        {
                            _clip = _clipStack[_clipStack.Count - 1];
                            _clipStack.RemoveAt(_clipStack.Count - 1);
                            _hasClip = _clipStack.Count > 0 || _clip.Width > 0f;
                        }
                        break;
                    case UIRenderOp.PushOpacity:
                        _opacityStack.Add(_opacity);
                        _opacity = UIAlignment.Clamp(_opacity * c.Opacity, 0f, 1f); break;
                    case UIRenderOp.PopOpacity:
                        if (_opacityStack.Count > 0)
                        {
                            _opacity = _opacityStack[_opacityStack.Count - 1];
                            _opacityStack.RemoveAt(_opacityStack.Count - 1);
                        }
                        break;
                    case UIRenderOp.DrawText:
                        EmitText(c, target, ref merged); break;
                    case UIRenderOp.DrawImage:
                        Open(UIRenderOp.DrawImage, c.ImageId, target);
                        target.Vertices.AddQuad(c.Rect, c.Color, c.Source);
                        break;
                    default:
                        Open(c.Op, 0, target);
                        EmitPrimitive(c, target);
                        break;
                }
            }
            Flush(target);
            LastCompiledCommands = list.Count;
            LastTextCommands = merged;
        }

        private void Open(UIRenderOp kind, int texture, UICommandBuffer target)
        {
            if (_open && MergeAdjacent && _current.Kind == kind && _current.TextureId == texture &&
                SameRect(_current.Clip, _clip) && System.Math.Abs(_current.Opacity - _opacity) < 0.0001f) return;
            Flush(target);
            _current = new UIBatch { Kind = kind, Clip = _clip, Opacity = _opacity,
                TextureId = texture, VertexStart = target.Vertices.Count, VertexCount = 0 };
            _open = true;
        }

        private static bool SameRect(UIRect a, UIRect b) =>
            a.X == b.X && a.Y == b.Y && a.Width == b.Width && a.Height == b.Height;

        private void Flush(UICommandBuffer target)
        {
            if (!_open) return;
            _current.VertexCount = target.Vertices.Count - _current.VertexStart;
            if (_current.VertexCount > 0) target.Add(_current);
            _open = false;
        }

        private void EmitPrimitive(UIRenderCommand c, UICommandBuffer target)
        {
            var r = c.Rect;
            switch (c.Op)
            {
                case UIRenderOp.FillRect:
                case UIRenderOp.FillRoundedRect:
                    target.Vertices.AddQuad(r, c.Color, UnitRect());
                    break;
                case UIRenderOp.DrawRect:
                case UIRenderOp.DrawRoundedRect:
                {
                    float t = System.Math.Max(1f, c.Thickness);
                    target.Vertices.AddQuad(new UIRect(r.Left, r.Top, r.Width, t), c.Color, UnitRect());
                    target.Vertices.AddQuad(new UIRect(r.Left, r.Bottom - t, r.Width, t), c.Color, UnitRect());
                    target.Vertices.AddQuad(new UIRect(r.Left, r.Top, t, r.Height), c.Color, UnitRect());
                    target.Vertices.AddQuad(new UIRect(r.Right - t, r.Top, t, r.Height), c.Color, UnitRect());
                    break;
                }
                case UIRenderOp.FillTriangle:
                {
                    var ur = UnitRect();
                    target.Vertices.Add(new UIVertex(c.A.X, c.A.Y, ur.Left, ur.Top, c.Color));
                    target.Vertices.Add(new UIVertex(c.B.X, c.B.Y, ur.Right, ur.Top, c.Color));
                    target.Vertices.Add(new UIVertex(c.C.X, c.C.Y, ur.Right, ur.Bottom, c.Color));
                    break;
                }
                case UIRenderOp.DrawLine:
                {
                    float dx = c.B.X - c.A.X, dy = c.B.Y - c.A.Y;
                    float len = (float)System.Math.Sqrt(dx * dx + dy * dy);
                    if (len < 0.0001f) len = 1f;
                    float nx = -dy / len * c.Thickness * 0.5f;
                    float ny = dx / len * c.Thickness * 0.5f;
                    var v = target.Vertices;
                    var ur = UnitRect();
                    float l = c.A.X, t = c.A.Y, rr = c.B.X, b = c.B.Y;
                    v.Add(new UIVertex(l + nx, t + ny, ur.Left, ur.Top, c.Color));
                    v.Add(new UIVertex(rr + nx, b + ny, ur.Right, ur.Top, c.Color));
                    v.Add(new UIVertex(l - nx, t - ny, ur.Left, ur.Bottom, c.Color));
                    v.Add(new UIVertex(rr + nx, b + ny, ur.Right, ur.Top, c.Color));
                    v.Add(new UIVertex(rr - nx, b - ny, ur.Right, ur.Bottom, c.Color));
                    v.Add(new UIVertex(l - nx, t - ny, ur.Left, ur.Bottom, c.Color));
                    break;
                }
                default:
                    target.Vertices.AddQuad(r, c.Color, UnitRect());
                    break;
            }
        }

        private void EmitText(UIRenderCommand c, UICommandBuffer target, ref int merged)
        {
            IUIFontProvider font = Font;
            if (c.Font != null)
            {
                UIBitmapFontProvider provider;
                if (!_providers.TryGetValue(c.Font, out provider))
                { provider = new UIBitmapFontProvider(c.Font); _providers[c.Font] = provider; }
                font = provider;
            }
            // 自定义 IUIFontProvider 可能给出 0/NaN 的 NominalSize：直接相除会产出
            // Infinity 顶点坐标，污染 GPU 顶点缓冲（HR-3）。做有限性防护并退化为 1:1。
            float nominal = font.NominalSize;
            float size = c.FontSize <= 0f ? nominal : c.FontSize;
            if (!(nominal > 1e-6f) || float.IsNaN(size) || float.IsInfinity(size)) nominal = 7f;
            float scale = (float.IsNaN(nominal) || float.IsInfinity(nominal)) ? 1f : size / nominal;
            if (!(scale > 0f) || float.IsNaN(scale) || float.IsInfinity(scale)) scale = 1f;
            float advance = font.Advance * scale;
            float x = c.A.X;
            if ((c.Flags & UITextFlags.Center) != 0) x -= font.Measure(c.Text) * scale * 0.5f;
            else if ((c.Flags & UITextFlags.Right) != 0) x -= font.Measure(c.Text) * scale;
            float y = c.A.Y;
            if ((c.Flags & UITextFlags.Middle) != 0) y -= font.GlyphHeight * scale * 0.5f;
            Open(UIRenderOp.DrawText, font.TextureId, target);
            merged++;
            for (int i = 0; i < c.Text.Length; i++)
            {
                var g = font.GetGlyph(c.Text[i]);
                var r = new UIRect(x, y, g.Width * scale, g.Height * scale);
                target.Vertices.AddQuad(r, c.Color, g.UV);
                x += advance;
            }
        }

        private static UIRect UnitRect() => new UIRect(0f, 0f, 1f, 1f);
    }
}
