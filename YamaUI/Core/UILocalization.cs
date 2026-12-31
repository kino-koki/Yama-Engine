namespace YamaUI.Core
{
    /// <summary>本地化：culture -> key -> 字符串的两级稀疏字典，无资源文件、无反射、无卫星程序集。</summary>
    public sealed class UILocalization
    {
        private readonly Dictionary<string, Dictionary<string, string>> _tables =
            new Dictionary<string, Dictionary<string, string>>();
        public string CurrentCulture { get; set; }
        public string DefaultCulture { get; set; }
        public int CultureCount => _tables.Count;
        public int EntryCount { get { int n = 0; foreach (var t in _tables.Values) n += t.Count; return n; } }

        public UILocalization(string defaultCulture = "en")
        {
            DefaultCulture = string.IsNullOrEmpty(defaultCulture) ? "en" : defaultCulture;
            CurrentCulture = DefaultCulture;
            _tables[DefaultCulture] = new Dictionary<string, string>();
        }

        public void Set(string culture, string key, string value)
        {
            culture = culture ?? DefaultCulture;
            Dictionary<string, string> t;
            if (!_tables.TryGetValue(culture, out t)) { t = new Dictionary<string, string>(); _tables[culture] = t; }
            t[key ?? ""] = value ?? "";
        }
        public string Get(string key, string fallback = null)
        {
            key = key ?? "";
            string v;
            Dictionary<string, string> t;
            if (_tables.TryGetValue(CurrentCulture, out t) && t.TryGetValue(key, out v)) return v;
            if (_tables.TryGetValue(DefaultCulture, out t) && t.TryGetValue(key, out v)) return v;
            return fallback ?? key;
        }
        public bool Has(string key) { return ContainsKey(key); }
        private bool ContainsKey(string key)
        {
            foreach (var t in _tables.Values) if (t.ContainsKey(key ?? "")) return true;
            return false;
        }
        public IEnumerable<string> Cultures => _tables.Keys;
    }
}
