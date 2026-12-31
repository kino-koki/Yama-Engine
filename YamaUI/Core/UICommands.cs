namespace YamaUI.Core
{
    public sealed class UICommandEntry
    {
        public string Name;
        public UIKeyEventArgs Shortcut;
        public Action Action;
    }

    /// <summary>命令与快捷键注册表：委托直接执行，无 ICommand / CanExecute 反射链。</summary>
    public sealed class UICommandRegistry
    {
        private readonly List<UICommandEntry> _entries = new List<UICommandEntry>();
        private readonly Dictionary<string, UICommandEntry> _byName = new Dictionary<string, UICommandEntry>();
        public IList<UICommandEntry> Entries => _entries;
        public int Count => _entries.Count;

        public void Register(string name, UIKeyEventArgs shortcut, Action action)
        {
            var e = new UICommandEntry { Name = name ?? "", Shortcut = shortcut, Action = action };
            _entries.Add(e);
            _byName[e.Name] = e;
        }
        public bool TryExecute(string name)
        {
            UICommandEntry e;
            if (!_byName.TryGetValue(name ?? "", out e) || e.Action == null) return false;
            e.Action();
            return true;
        }
        public bool TryExecute(UIKeyEventArgs key)
        {
            if (key == null) return false;
            foreach (var e in _entries)
            {
                var s = e.Shortcut;
                if (s == null || s.Key != key.Key) continue;
                if (s.Control != key.Control || s.Alt != key.Alt || s.Shift != key.Shift || s.Meta != key.Meta) continue;
                if (e.Action == null) continue;
                e.Action();
                return true;
            }
            return false;
        }
        public void Clear() { _entries.Clear(); _byName.Clear(); }
    }
}
