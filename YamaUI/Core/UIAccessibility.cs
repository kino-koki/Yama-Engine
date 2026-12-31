namespace YamaUI.Core
{
    public enum UIAccessibilityRole { None, Pane, Button, Text, CheckBox, Slider, List, Tree, Grid, Menu, Dialog, Image, Tab }

    public sealed class UIAccessibilityInfo
    {
        public UIAccessibilityRole Role;
        public string Name;
        public string Description;
        public int TabOrder;
    }

    /// <summary>无障碍元数据：附加在元素上，不侵入控件实现；可导出焦点顺序供读屏/自动化的接缝。</summary>
    public sealed class UIAccessibility
    {
        private readonly Dictionary<UIElement, UIAccessibilityInfo> _info =
            new Dictionary<UIElement, UIAccessibilityInfo>();
        public int Count => _info.Count;

        public void Attach(UIElement e, UIAccessibilityRole role, string name, string description = null)
        {
            if (e == null) return;
            _info[e] = new UIAccessibilityInfo { Role = role, Name = name ?? "", Description = description ?? "" };
        }
        public UIAccessibilityInfo Get(UIElement e)
        {
            UIAccessibilityInfo i;
            return e != null && _info.TryGetValue(e, out i) ? i : null;
        }
        public string Describe(UIElement e)
        {
            var i = Get(e);
            if (i == null) return e == null ? "" : e.GetType().Name;
            return i.Role + ": " + i.Name + (string.IsNullOrEmpty(i.Description) ? "" : " — " + i.Description);
        }
        public void Detach(UIElement e) { if (e != null) _info.Remove(e); }

        /// <summary>导出可聚焦元素的读屏顺序，与 UITree.FocusOrder 一致，无平台 API 依赖。</summary>
        public List<string> DescribeFocusOrder(UIElement root)
        {
            var res = new List<string>();
            foreach (var e in UITree.FocusOrder(root)) res.Add(Describe(e));
            return res;
        }
    }
}
