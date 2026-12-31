namespace YamaUI.Core
{
    /// <summary>
    /// 依赖属性替代品：一个 UIProperty 实例 = 一个具名属性槽。
    /// 不用反射、不用全局静态表、不用 DP 的元数据系统；值存在每个元素的稀疏字典里。
    /// 未设置值的元素不占内存，读取时回落默认值。
    /// </summary>
    public sealed class UIProperty
    {
        private static int s_next;
        public readonly int Id;
        public readonly string Name;
        public readonly object DefaultValue;
        public readonly bool Inherits;
        public readonly bool AffectsMeasure;
        public readonly bool AffectsRender;

        public UIProperty(string name, object defaultValue, bool inherits = false,
            bool affectsMeasure = false, bool affectsRender = true)
        {
            Id = System.Threading.Interlocked.Increment(ref s_next);
            Name = name;
            DefaultValue = defaultValue;
            Inherits = inherits;
            AffectsMeasure = affectsMeasure;
            AffectsRender = affectsRender;
        }
        public override string ToString() => Name;
    }

    /// <summary>稀疏属性存储。字典按 UIProperty 引用作键，未设置的属性零开销。</summary>
    public sealed class UIPropertyStore
    {
        private Dictionary<UIProperty, object> _values;
        private readonly UIElement _owner;

        public UIPropertyStore(UIElement owner) { _owner = owner; }

        public object Get(UIProperty p)
        {
            object v;
            if (_values != null && _values.TryGetValue(p, out v)) return v;
            if (p.Inherits && _owner.Parent != null) return _owner.Parent.GetValue(p);
            return p.DefaultValue;
        }

        public T Get<T>(UIProperty p) { object v = Get(p); return v is T ? (T)v : default(T); }

        public bool IsSet(UIProperty p) => _values != null && _values.ContainsKey(p);

        public void Set(UIProperty p, object value)
        {
            object old = Get(p);
            bool same = old == null ? value == null : old.Equals(value);
            if (same) return;
            if (_values == null) _values = new Dictionary<UIProperty, object>();
            if (value == null || (p.DefaultValue != null && p.DefaultValue.Equals(value)))
                _values.Remove(p);
            else
                _values[p] = value;
            _owner.OnPropertyChanged(p, old, value);
        }

        public void Clear(UIProperty p)
        {
            if (_values == null || !_values.Remove(p)) return;
            _owner.OnPropertyChanged(p, null, p.DefaultValue);
        }

        public int Count => _values == null ? 0 : _values.Count;

        public IEnumerable<KeyValuePair<UIProperty, object>> Entries =>
            _values == null ? System.Linq.Enumerable.Empty<KeyValuePair<UIProperty, object>>() : _values;
    }
}
