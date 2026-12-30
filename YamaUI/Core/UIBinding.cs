using YamaUI.Core;

namespace YamaUI.Core
{
    /// <summary>
    /// 轻量可观察模型：仅委托 + 稀疏字典，无 INotifyPropertyChanged 反射、无表达式树、无依赖属性。
    /// 与 UIBinding 组成最小 MVVM 通路，控件可只认委托不认模型类型。
    /// </summary>
    public sealed class UIObservable
    {
        private readonly Dictionary<string, object> _values = new Dictionary<string, object>();
        private readonly List<Action<string, object>> _listeners = new List<Action<string, object>>();
        public IEnumerable<string> Keys => _values.Keys;
        public int Count => _values.Count;

        public object Get(string key)
        {
            object v;
            return _values.TryGetValue(key ?? "", out v) ? v : null;
        }
        public T Get<T>(string key) { object v = Get(key); return v is T ? (T)v : default(T); }

        public void Set(string key, object value)
        {
            key = key ?? "";
            object old = Get(key);
            if (old == null ? value == null : old.Equals(value)) return;
            if (value == null) _values.Remove(key); else _values[key] = value;
            var snapshot = _listeners.ToArray();
            for (int i = 0; i < snapshot.Length; i++) snapshot[i](key, value);
        }

        public void Subscribe(Action<string, object> listener) { if (listener != null) _listeners.Add(listener); }
        public void Unsubscribe(Action<string, object> listener) { _listeners.Remove(listener); }
        public void Clear() { _values.Clear(); }
    }

    /// <summary>单向绑定：模型某个键变化时回调；Detach 精确退订，不泄漏。</summary>
    public sealed class UIBinding
    {
        private readonly UIObservable _model;
        private readonly string _key;
        private readonly Action<object> _onChange;
        private readonly Action<string, object> _listener;
        public bool IsAttached { get; private set; }
        public object Value => _model.Get(_key);

        public UIBinding(UIObservable model, string key, Action<object> onChange)
        {
            _model = model; _key = key ?? ""; _onChange = onChange;
            _listener = (k, v) => { if (k == _key && _onChange != null) _onChange(v); };
            Attach();
        }
        public void Attach() { if (!IsAttached) { _model.Subscribe(_listener); IsAttached = true; } }
        public void Detach() { if (IsAttached) { _model.Unsubscribe(_listener); IsAttached = false; } }
        public void Push(object v) { _model.Set(_key, v); }
    }

    /// <summary>极简事件总线：字符串主题 + 处理器列表，无反射订阅、无弱事件管理器。</summary>
    public sealed class UIEventBus
    {
        private readonly Dictionary<string, List<Action<UIEventArgs>>> _topics =
            new Dictionary<string, List<Action<UIEventArgs>>>();
        public int TopicCount => _topics.Count;

        public void Subscribe<T>(string topic, Action<T> handler) where T : UIEventArgs
        {
            if (handler == null) return;
            List<Action<UIEventArgs>> l;
            if (!_topics.TryGetValue(topic ?? "", out l)) { l = new List<Action<UIEventArgs>>(); _topics[topic ?? ""] = l; }
            var h = handler;
            l.Add(e => { if (e is T) h((T)e); });
        }
        public void Publish(string topic, UIEventArgs e)
        {
            List<Action<UIEventArgs>> l;
            if (!_topics.TryGetValue(topic ?? "", out l)) return;
            var snap = l.ToArray();
            for (int i = 0; i < snap.Length; i++) snap[i](e);
        }
        public void Clear(string topic) { if (_topics.ContainsKey(topic ?? "")) _topics.Remove(topic ?? ""); }
    }
}
