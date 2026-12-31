using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    /// <summary>单选按钮：同组互斥，组名只作字符串标记，无静态全局表。</summary>
    public class UIRadioButton : UIControl
    {
        public string Group { get; set; } = "default";
        public string Text { get; set; } = "";
        public float FontSize { get; set; } = 14f;
        public bool IsChecked { get; private set; }
        public event Action<bool> CheckedChanged;

        public UIRadioButton(string text = "", string group = "default")
        {
            Text = text ?? ""; Group = group ?? "default";
            Focusable = true;
            Height = 24f;
            HorizontalAlignment = UIHorizontalAlignment.Left;
            AddHandler("Click", OnClick);
        }
        private void OnClick(UIElement s, UIEventArgs e)
        {
            if (IsChecked) return;
            var root = Root;
            foreach (var el in UITree.Flatten(root))
            {
                var rb = el as UIRadioButton;
                if (rb != null && rb != this && rb.Group == Group) rb.SetChecked(false);
            }
            SetChecked(true);
        }
        private void SetChecked(bool v)
        {
            if (IsChecked == v) return;
            IsChecked = v; InvalidateRender();
            if (CheckedChanged != null) CheckedChanged(v);
        }

        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            float cy = Bounds.Center.Y;
            list.DrawRoundedRect(new UIRect(Bounds.X + 2f, cy - 8f, 16f, 16f), Theme.BorderStrong, 8f, 1f);
            if (IsChecked)
                list.FillRoundedRect(new UIRect(Bounds.X + 6f, cy - 4f, 8f, 8f), Theme.Accent, 4f);
            if (!string.IsNullOrEmpty(Text))
                list.DrawText(Text, new UIPoint(Bounds.X + 24f, cy), CurrentForeground(), FontSize, null, UITextFlags.Middle);
        }
    }
}
