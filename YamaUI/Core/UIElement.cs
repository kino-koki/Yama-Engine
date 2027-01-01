using YamaUI.Layout;
using YamaUI.Rendering;

namespace YamaUI.Core
{
    /// <summary>
    /// 所有 UI 节点的基类。三阶段模型：Measure -> Arrange -> Render，
    /// 与 WinUI/WPF 同构但去掉了依赖属性系统、XAML、模板、资源字典与调度器线程亲和。
    /// 单个元素常驻内存约一个稀疏字典 + 一个子列表，无每个实例的事件表。
    /// </summary>
    public class UIElement
    {
        private readonly UIPropertyStore _store;
        private readonly List<UIElement> _children = new List<UIElement>();
        private Dictionary<string, List<UIEventHandler>> _handlers;
        private UIElement _parent;
        private UILayout _layout;
        private bool _measureDirty = true;
        private bool _arrangeDirty = true;
        private bool _renderDirty = true;

        public static readonly UIProperty IsEnabledProperty = new UIProperty("IsEnabled", true, false, false, true);
        public static readonly UIProperty IsHitTestVisibleProperty = new UIProperty("IsHitTestVisible", true);
        public static readonly UIProperty FocusableProperty = new UIProperty("Focusable", false);
        public static readonly UIProperty OpacityProperty = new UIProperty("Opacity", 1f);
        public static readonly UIProperty ClipToBoundsProperty = new UIProperty("ClipToBounds", false);
        public static readonly UIProperty ZIndexProperty = new UIProperty("ZIndex", 0);

        public string Id { get; set; }
        public string Name { get; set; }
        public object Tag { get; set; }
        public UIElement Parent => _parent;
        public List<UIElement> Children => _children;
        public UIPropertyStore Store => _store;

        public UIRect Bounds { get; protected set; }
        public UISize DesiredSize { get; protected set; }
        public UIRect ContentBounds { get; protected set; }
        public UIThickness Margin { get; set; } = UIThickness.Zero;
        public UIThickness Padding { get; set; } = UIThickness.Zero;
        public UIHorizontalAlignment HorizontalAlignment { get; set; } = UIHorizontalAlignment.Stretch;
        public UIVerticalAlignment VerticalAlignment { get; set; } = UIVerticalAlignment.Stretch;
        public float MinWidth { get; set; }
        public float MinHeight { get; set; }
        public float MaxWidth { get; set; } = float.PositiveInfinity;
        public float MaxHeight { get; set; } = float.PositiveInfinity;
        public float Width { get; set; } = float.NaN;
        public float Height { get; set; } = float.NaN;
        public UIVisibility Visibility { get; set; } = UIVisibility.Visible;
        public bool IsVisible => Visibility == UIVisibility.Visible;
        public bool IsMeasureDirty => _measureDirty;
        public bool IsArrangeDirty => _arrangeDirty;
        public bool IsRenderDirty => _renderDirty;

        public bool IsEnabled { get => _store.Get<bool>(IsEnabledProperty); set => _store.Set(IsEnabledProperty, value); }
        public bool IsHitTestVisible { get => _store.Get<bool>(IsHitTestVisibleProperty); set => _store.Set(IsHitTestVisibleProperty, value); }
        public bool Focusable { get => _store.Get<bool>(FocusableProperty); set => _store.Set(FocusableProperty, value); }
        public float Opacity { get => _store.Get<float>(OpacityProperty); set => _store.Set(OpacityProperty, UIAlignment.Clamp(value, 0f, 1f)); }
        public bool ClipToBounds { get => _store.Get<bool>(ClipToBoundsProperty); set => _store.Set(ClipToBoundsProperty, value); }
        public int ZIndex { get => _store.Get<int>(ZIndexProperty); set => _store.Set(ZIndexProperty, value); }

        public UILayout Layout
        {
            get => _layout;
            set { _layout = value; InvalidateMeasure(); }
        }

        public UIElement()
        {
            _store = new UIPropertyStore(this);
            _layout = new UIStackLayout();
        }

        public T GetValue<T>(UIProperty p) => _store.Get<T>(p);
        public object GetValue(UIProperty p) => _store.Get(p);
        public void SetValue(UIProperty p, object v) => _store.Set(p, v);

        protected internal virtual void OnPropertyChanged(UIProperty p, object oldValue, object newValue)
        {
            if (p.AffectsMeasure) InvalidateMeasure();
            else InvalidateArrange();
            if (p.AffectsRender) InvalidateRender();
            var e = new UIValueEventArgs
            { Source = this, OriginalSource = this, EventName = "PropertyChanged:" + p.Name,
              OldValue = oldValue, NewValue = newValue, Strategy = UIRoutingStrategy.Direct };
            RaiseLocal(e);
        }

        public void Add(UIElement child)
        {
            if (child == null || child == this) return;
            if (child._parent != null) child._parent.Remove(child);
            child._parent = this;
            _children.Add(child);
            InvalidateMeasure();
        }
        public void AddRange(IEnumerable<UIElement> items)
        { foreach (var c in items) Add(c); }
        public bool Remove(UIElement child)
        {
            if (child == null || !_children.Remove(child)) return false;
            child._parent = null;
            InvalidateMeasure();
            return true;
        }
        public void ClearChildren()
        {
            foreach (var c in _children) c._parent = null;
            _children.Clear();
            InvalidateMeasure();
        }

        public UIElement Root
        {
            get { UIElement r = this; while (r._parent != null) r = r._parent; return r; }
        }

        public IEnumerable<UIElement> Descendants()
        {
            foreach (var c in _children)
            {
                yield return c;
                foreach (var d in c.Descendants()) yield return d;
            }
        }

        public void InvalidateMeasure()
        {
            _measureDirty = true; _arrangeDirty = true; _renderDirty = true;
            if (_parent != null && !_parent._measureDirty) _parent.InvalidateMeasure();
        }
        public void InvalidateArrange()
        {
            _arrangeDirty = true; _renderDirty = true;
        }
        public void InvalidateRender() { _renderDirty = true; }

        /// <summary>测量阶段：由布局器决定 DesiredSize。子类一般不重写，改 Layout 即可。</summary>
        public virtual void Measure(UISize available)
        {
            if (Visibility == UIVisibility.Collapsed) { DesiredSize = UISize.Zero; _measureDirty = false; return; }
            float aw = float.IsNaN(Width) ? available.Width : Width;
            float ah = float.IsNaN(Height) ? available.Height : Height;
            UISize outer = new UISize(aw, ah).Deflate(Margin.Horizontal, Margin.Vertical);
            UISize inner = outer.Deflate(Padding.Horizontal, Padding.Vertical);
            UISize content = _layout != null ? _layout.Measure(this, inner) : UISize.Zero;
            float w = UIAlignment.Clamp(content.Width + Padding.Horizontal + Margin.Horizontal, MinWidth, MaxWidth);
            float h = UIAlignment.Clamp(content.Height + Padding.Vertical + Margin.Vertical, MinHeight, MaxHeight);
            if (!float.IsPositiveInfinity(aw)) w = Math.Min(w, aw);
            if (!float.IsPositiveInfinity(ah)) h = Math.Min(h, ah);
            if (!float.IsNaN(Width)) w = Math.Min(aw, Width + Margin.Horizontal);
            if (!float.IsNaN(Height)) h = Math.Min(ah, Height + Margin.Vertical);
            DesiredSize = new UISize(w, h);
            _measureDirty = false;
        }

        /// <summary>排列阶段：把最终矩形交给布局器分配给子级。</summary>
        public virtual void Arrange(UIRect final)
        {
            if (Visibility == UIVisibility.Collapsed) { Bounds = UIRect.Empty; _arrangeDirty = false; return; }
            Bounds = final;
            UIRect inner = final.Deflate(Margin).Deflate(Padding);
            ContentBounds = inner;
            if (_layout != null) _layout.Arrange(this, inner);
            else
            {
                foreach (var c in _children)
                    if (c.IsVisible) c.Arrange(new UIRect(inner.X, inner.Y, c.DesiredSize.Width, c.DesiredSize.Height));
            }
            _arrangeDirty = false;
        }

        /// <summary>渲染阶段：只生成命令，不碰任何平台 API。后端可换成 Vulkan / 软件光栅 / 远端。</summary>
        public virtual void Render(UIRenderList list)
        {
            if (!IsVisible || Opacity <= 0f || Bounds.Width <= 0f || Bounds.Height <= 0f) return;
            bool clip = ClipToBounds;
            if (clip) list.PushClip(Bounds);
            list.PushOpacity(Opacity);
            OnRender(list);
            var ordered = _children;
            // 浮层最后渲染：带 OverlayBounds 的子级（下拉菜单 / popup）画在 Bounds 之外，
            // 若按常规树序先画，会被后添加的控件整块覆盖，形成"可点不可见"。
            // 与 HitTest 的「浮层优先」是同一口径，命中与视觉顺序由此一致。
            for (int i = 0; i < ordered.Count; i++)
            {
                var c = ordered[i];
                if (c.IsVisible && !c.OverlayBounds.HasValue) c.Render(list);
            }
            for (int i = 0; i < ordered.Count; i++)
            {
                var c = ordered[i];
                if (c.IsVisible && c.OverlayBounds.HasValue) c.Render(list);
            }
            list.PopOpacity();
            if (clip) list.PopClip();
            _renderDirty = false;
        }

        protected virtual void OnRender(UIRenderList list) { }

        /// <summary>
        /// 浮层命中区：自绘超出 Bounds 的弹出层（下拉菜单 / popup / tooltip）。
        /// 默认 null；宿主自己按坐标分派，因此 HitTest 直接返回该子级而不是递归其内部。
        /// </summary>
        public virtual UIRect? OverlayBounds => null;

        /// <summary>命中测试：浮层优先，其后按后添加的子级优先（视觉上在上），支持裁剪与命中可见性。</summary>
        public virtual UIElement HitTest(UIPoint p)
        {
            if (!IsVisible || !IsHitTestVisible) return null;
            if (ClipToBounds && !Bounds.Contains(p)) return null;
            // 浮层优先：下拉画在 Bounds 之外，若按常规树序命中会先被下方控件吃掉，
            // 导致 UIMenuBar.OnClick 的下拉分支永远收不到 Click（HR-浮层命中保真）。
            for (int i = _children.Count - 1; i >= 0; i--)
            {
                var c = _children[i];
                var ob = c.OverlayBounds;
                if (ob.HasValue && ob.Value.Contains(p) && c.IsVisible && c.IsHitTestVisible) return c;
            }
            for (int i = _children.Count - 1; i >= 0; i--)
            {
                var hit = _children[i].HitTest(p);
                if (hit != null) return hit;
            }
            return Bounds.Contains(p) ? this : null;
        }

        public void AddHandler(string eventName, UIEventHandler handler)
        {
            if (handler == null) return;
            if (_handlers == null) _handlers = new Dictionary<string, List<UIEventHandler>>();
            List<UIEventHandler> l;
            if (!_handlers.TryGetValue(eventName, out l)) { l = new List<UIEventHandler>(); _handlers[eventName] = l; }
            l.Add(handler);
        }
        public void RemoveHandler(string eventName, UIEventHandler handler)
        {
            if (_handlers == null) return;
            List<UIEventHandler> l;
            if (_handlers.TryGetValue(eventName, out l)) l.Remove(handler);
        }

        public void RaiseEvent(UIEventArgs e)
        {
            if (e == null) return;
            if (e.Source == null) e.Source = this;
            if (e.OriginalSource == null) e.OriginalSource = this;
            if (e.Strategy == UIRoutingStrategy.Tunnel)
            {
                var chain = new List<UIElement>();
                UIElement cur = this;
                while (cur != null) { chain.Add(cur); cur = cur._parent; }
                for (int i = chain.Count - 1; i >= 0; i--)
                { chain[i].RaiseLocal(e); if (e.Handled) return; }
                return;
            }
            UIElement node = this;
            while (node != null)
            {
                node.RaiseLocal(e);
                if (e.Handled || e.Strategy == UIRoutingStrategy.Direct) return;
                node = node._parent;
            }
        }

        private void RaiseLocal(UIEventArgs e)
        {
            if (_handlers == null) return;
            List<UIEventHandler> l;
            if (!_handlers.TryGetValue(e.EventName, out l)) return;
            var snapshot = l.ToArray();
            for (int i = 0; i < snapshot.Length; i++)
            { snapshot[i](this, e); if (e.Handled) return; }
        }

        public override string ToString() => GetType().Name + (string.IsNullOrEmpty(Name) ? "" : " #" + Name) + " " + Bounds;
    }
}
