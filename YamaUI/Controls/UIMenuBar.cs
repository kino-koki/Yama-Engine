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
