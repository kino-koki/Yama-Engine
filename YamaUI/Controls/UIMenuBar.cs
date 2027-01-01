using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    public sealed class UIMenuItem
    {
        public string Header;
        public Action Command;
        public List<UIMenuItem> Children = new List<UIMenuItem>();
        public UIMenuItem(string header, Action command = null) { Header = header ?? ""; Command = command; }
    }

    /// <summary>菜单栏 + 下拉项：纯自绘，无原生菜单句柄。</summary>
    public class UIMenuBar : UIControl
    {
        private readonly List<UIMenuItem> _items = new List<UIMenuItem>();
        private int _open = -1;
        public float FontSize { get; set; } = 14f;
        public float HeightOfBar { get; set; } = 26f;
        public IList<UIMenuItem> Items => _items;

        public UIMenuBar()
        {
            CornerRadius = 0f;
            AddHandler("Click", OnClick);
        }
        public void AddItem(UIMenuItem i) { if (i != null) { _items.Add(i); InvalidateRender(); } }
        private float ItemWidth(UIMenuItem i) => UIBitmapFont.Instance.Measure(i.Header) * (FontSize / 7f) + 20f;

        /// <summary>当前展开的菜单索引（-1 为收起），供交互自检确认下拉真的开了。</summary>
        public int OpenIndex => _open;
        /// <summary>菜单头中心：平台层据此生成真实点击坐标，不在测试里硬编码宽度。</summary>
        public UIPoint HeaderPoint(int index)
        {
            if (index < 0 || index >= _items.Count) return UIPoint.Zero;
            float x = Bounds.X;
            for (int i = 0; i < index; i++) x += ItemWidth(_items[i]);
            return new UIPoint(x + ItemWidth(_items[index]) * 0.5f, Bounds.Y + HeightOfBar * 0.5f);
        }
        /// <summary>第 index 个菜单的第 child 个下拉项中心（与 OnClick 的 22f 行距同源）。</summary>
        public UIPoint ChildPoint(int index, int child)
        {
            var r = OverlayRect(index);
            return new UIPoint(r.X + 50f, r.Y + 22f * child + 11f);
        }
        /// <summary>下拉浮层矩形，与 OnRender 的绘制几何逐字段一致。</summary>
        public UIRect OverlayRect(int index)
        {
            if (index < 0 || index >= _items.Count) return UIRect.Empty;
            float ox = Bounds.X;
            for (int i = 0; i < index; i++) ox += ItemWidth(_items[i]);
            float mh = Math.Max(22f, _items[index].Children.Count * 22f + 8f);
            return new UIRect(ox, Bounds.Y + HeightOfBar, Math.Max(140f, ItemWidth(_items[index])), mh);
        }
        public override UIRect? OverlayBounds => _open >= 0 && _open < _items.Count ? OverlayRect(_open) : (UIRect?)null;

        private void OnClick(UIElement s, UIEventArgs e)
        {
            var p = e as UIPointerEventArgs;
            if (p == null) return;
            float x = Bounds.X;
            for (int i = 0; i < _items.Count; i++)
            {
                float w = ItemWidth(_items[i]);
                if (p.Position.X >= x && p.Position.X < x + w && p.Position.Y <= Bounds.Y + HeightOfBar)
                { _open = _open == i ? -1 : i; InvalidateRender(); p.Handled = true; return; }
                x += w;
            }
            if (_open >= 0 && p.Position.Y > Bounds.Y + HeightOfBar)
            {
                int idx = (int)((p.Position.Y - Bounds.Y - HeightOfBar) / 22f);
                var children = _items[_open].Children;
                if (idx >= 0 && idx < children.Count && children[idx].Command != null) children[idx].Command();
                _open = -1; InvalidateRender(); p.Handled = true; return;
            }
            _open = -1; InvalidateRender();
        }

        protected override UIColor CurrentBackground() => Theme.SurfaceRaised;

        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            float x = Bounds.X;
            for (int i = 0; i < _items.Count; i++)
            {
                float w = ItemWidth(_items[i]);
                if (i == _open) list.FillRect(new UIRect(x, Bounds.Y, w, HeightOfBar), Theme.Accent);
                list.DrawText(_items[i].Header, new UIPoint(x + 10f, Bounds.Y + HeightOfBar * 0.5f), Theme.Text, FontSize, null, UITextFlags.Middle);
                x += w;
            }
            if (_open >= 0)
            {
                float ox = Bounds.X;
                for (int i = 0; i < _open; i++) ox += ItemWidth(_items[i]);
                var children = _items[_open].Children;
                float mh = Math.Max(22f, children.Count * 22f + 8f);
                var menu = new UIRect(ox, Bounds.Y + HeightOfBar, Math.Max(140f, ItemWidth(_items[_open])), mh);
                list.FillRoundedRect(menu, Theme.SurfaceRaised, 3f);
                list.DrawRoundedRect(menu, Theme.BorderStrong, 3f, 1f);
                for (int i = 0; i < children.Count; i++)
                    list.DrawText(children[i].Header, new UIPoint(menu.X + 10f, menu.Y + 4f + i * 22f + 8f),
                        Theme.Text, FontSize, null, UITextFlags.Middle);
            }
        }
    }
}
