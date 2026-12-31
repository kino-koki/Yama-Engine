using YamaUI.Core;
using YamaUI.Layout;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    /// <summary>属性面板：把 UIObservable 的键展开成标签 + 文本框，双向回写，无反射。</summary>
    public class UIPropertyGrid : UIPanel
    {
        private UIObservable _model;
        private readonly Dictionary<string, UITextBox> _editors = new Dictionary<string, UITextBox>();
        public float LabelWidth { get; set; } = 130f;
        public float FontSize { get; set; } = 14f;
        public UIObservable Model => _model;

        public UIPropertyGrid(UIObservable model = null)
        {
            _model = model;
            Layout = new UIStackLayout(UIOrientation.Vertical, 4f);
            if (model != null) Bind(model);
        }

        public void Bind(UIObservable model)
        {
            ClearChildren(); _editors.Clear();
            _model = model;
            if (model == null) return;
            foreach (var key in model.Keys)
            {
                var row = new UIPanel(new UIStackLayout(UIOrientation.Horizontal, 6f));
                row.Height = 28f;
                var label = new UILabel(key) { FontSize = FontSize, Width = LabelWidth };
                var box = new UITextBox(System.Convert.ToString(model.Get(key))) { FontSize = FontSize };
                string k = key;
                box.TextChanged += s => model.Set(k, s);
                row.Add(label); row.Add(box);
                _editors[key] = box;
                Add(row);
            }
            InvalidateMeasure();
        }

        public void Refresh()
        {
            if (_model == null) return;
            foreach (var kv in _editors) kv.Value.Text = System.Convert.ToString(_model.Get(kv.Key));
        }
    }
}
