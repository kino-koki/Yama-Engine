using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    public class UICheckBox : UIControl
    {
        public string Text { get; set; } = "";
        public bool? IsChecked { get; set; } = false;
        public bool IsThreeState { get; set; }
        public float FontSize { get; set; } = 14f;
        public event Action<bool?> CheckedChanged;

        public UICheckBox(string text = "")
        {
            Text = text ?? "";
            Focusable = true;
            HorizontalAlignment = UIHorizontalAlignment.Left;
            Height = 24f;
            AddHandler("Click", OnClicked);
        }

        private void OnClicked(UIElement s, UIEventArgs e)
        {
            if (!IsEnabled) return;
            bool? next;
            if (!IsThreeState) next = !(IsChecked == true);
            else next = IsChecked == true ? (bool?)null : (IsChecked == null ? false : true);
            IsChecked = next;
            InvalidateRender();
            if (CheckedChanged != null) CheckedChanged(IsChecked);
        }

        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            var box = new UIRect(Bounds.X + 2f, Bounds.Center.Y - 8f, 16f, 16f);
            list.FillRoundedRect(box, Theme.SurfaceRaised, 3f);
            list.DrawRoundedRect(box, _state == UIState.Focused ? Theme.Accent : Theme.BorderStrong, 3f, 1f);
            if (IsChecked == true)
            {
                list.DrawLine(new UIPoint(box.X + 3f, box.Y + 8f), new UIPoint(box.X + 7f, box.Y + 12f), Theme.Accent, 2f);
                list.DrawLine(new UIPoint(box.X + 7f, box.Y + 12f), new UIPoint(box.X + 13f, box.Y + 4f), Theme.Accent, 2f);
            }
            else if (IsChecked == null)
                list.FillRect(new UIRect(box.X + 4f, box.Y + 7f, 8f, 2f), Theme.Accent);
            if (!string.IsNullOrEmpty(Text))
                list.DrawText(Text, new UIPoint(box.Right + 8f, Bounds.Center.Y), CurrentForeground(), FontSize, null, UITextFlags.Middle);
        }
    }
}
