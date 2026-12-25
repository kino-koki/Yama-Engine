// ════════════════════════════════════════════════════════════════════════
// BrickKitCore.cs — 类 Unity「搭积木」开发框架核心 + 性能/开销优化基础设施
// 由 scripts/gen_brick_kit.py 生成（核心为固定模板，组件目录同源）。
//
// 设计目标：
//   * 组件化搭建：实体 = 组件集合，预制体 = 可复用组件模板，场景 = 可查询注册表；
//   * 开销可控：预算登记、分帧预算切片、零分配池与批处理、脏标记增量更新；
//   * 无反射热路径：序列化/查询/访问者分派都用手写代码，避免逐帧托管分配。
// 预算数字是登记值（用于切片与断言），不是真机性能实测。
// ════════════════════════════════════════════════════════════════════════
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace YamaEngine.Bricks
{
    /// <summary>组件开销登记值。ticks 为预算单位，不是 CPU 实测周期数。</summary>
    public readonly struct BrickCost
    {
        public readonly int CpuTicks;
        public readonly int ManagedBytes;
        public readonly int AllocBytes;
        public BrickCost(int cpuTicks, int managedBytes, int allocBytes)
        { CpuTicks = cpuTicks; ManagedBytes = managedBytes; AllocBytes = allocBytes; }
        public BrickCost Add(BrickCost o)
            => new BrickCost(CpuTicks + o.CpuTicks, ManagedBytes + o.ManagedBytes, AllocBytes + o.AllocBytes);
        public double FrameShare(double frameTicks)
            => frameTicks <= 0 ? 0 : CpuTicks / frameTicks;
        public override string ToString()
            => CpuTicks.ToString(CultureInfo.InvariantCulture) + "/" +
               ManagedBytes.ToString(CultureInfo.InvariantCulture) + "/" +
               AllocBytes.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>无反射顺序写入器：字段以 key=value 逐行写出，可与目录逐条核对。</summary>
    public sealed class BrickWriter
    {
        private readonly StringBuilder _sb = new StringBuilder(256);
        public int FieldCount { get; private set; }
        public void Write(string key, float v)
        { _sb.Append(key).Append('=').Append(v.ToString("R", CultureInfo.InvariantCulture)).Append('\n'); FieldCount++; }
        public void Write(string key, int v)
        { _sb.Append(key).Append('=').Append(v.ToString(CultureInfo.InvariantCulture)).Append('\n'); FieldCount++; }
        public void Write(string key, bool v)
        { _sb.Append(key).Append('=').Append(v ? '1' : '0').Append('\n'); FieldCount++; }
        public void Write(string key, string v)
        { _sb.Append(key).Append('=').Append(v ?? "").Append('\n'); FieldCount++; }
        public override string ToString() => _sb.ToString();
    }

    /// <summary>无反射解析器：一次线性扫描，缺失字段回落到目录默认值。</summary>
    public sealed class BrickReader
    {
        private readonly Dictionary<string, string> _map = new Dictionary<string, string>(StringComparer.Ordinal);
        public BrickReader(string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            int start = 0;
            for (int i = 0; i <= text.Length; i++)
            {
                if (i != text.Length && text[i] != '\n') continue;
                if (i > start)
                {
                    string line = text.Substring(start, i - start);
                    int eq = line.IndexOf('=');
                    if (eq > 0) _map[line.Substring(0, eq)] = line.Substring(eq + 1);
                }
                start = i + 1;
            }
        }
        public int Count => _map.Count;
        private string Get(string key, string d) => _map.TryGetValue(key, out var v) ? v : d;
        public float ReadSingle(string key, float d)
            => float.TryParse(Get(key, ""), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : d;
        public int ReadInt32(string key, int d)
            => int.TryParse(Get(key, ""), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : d;
        public bool ReadBool(string key, bool d)
        { var s = Get(key, ""); return s.Length == 0 ? d : s == "1"; }
        public string ReadString(string key, string d) => Get(key, d);
    }

    public interface IBrickVisitor
    {
        void Visit(BrickComponent c);
    }

    /// <summary>组件基类：搭积木的最小可组合单元。</summary>
    public abstract class BrickComponent
    {
        public int ComponentId { get; internal set; }
        public bool Enabled { get; set; } = true;
        public BrickEntity? Owner { get; internal set; }
        public abstract string ComponentKind { get; }
        public abstract BrickCost EstimateCost();
        public virtual void OnAttach(BrickEntity owner) { }
        public virtual void OnDetach() { }
        public abstract void ResetToDefault();
        public abstract BrickComponent Clone();
        public abstract void SerializeTo(BrickWriter w);
        public abstract void DeserializeFrom(BrickReader r);
        public abstract bool Validate(out string reason);
        public virtual void Accept(IBrickVisitor v) => v.Visit(this);
    }

    /// <summary>实体：组件容器，支持类型查询与父子层级（搭积木的「块」）。</summary>
    public sealed class BrickEntity
    {
        private readonly List<BrickComponent> _components = new List<BrickComponent>(8);
        public int Id { get; internal set; }
        public string Name { get; set; } = "";
        public bool Active { get; set; } = true;
        public int ParentId { get; set; }
        public int ComponentCount => _components.Count;
        public IReadOnlyList<BrickComponent> Components => _components;

        public T Add<T>(T c) where T : BrickComponent
        {
            c.ComponentId = _components.Count + 1;
            c.Owner = this;
            _components.Add(c);
            c.OnAttach(this);
            return c;
        }
        public T? Get<T>() where T : BrickComponent
        {
            for (int i = 0; i < _components.Count; i++)
                if (_components[i] is T t) return t;
            return null;
        }
        public bool TryGet<T>(out T? value) where T : BrickComponent
        { value = Get<T>(); return value != null; }
        public bool Remove(BrickComponent c)
        {
            if (!_components.Remove(c)) return false;
            c.OnDetach(); c.Owner = null; return true;
        }
        public BrickCost TotalCost()
        {
            var total = new BrickCost(0, 0, 0);
            for (int i = 0; i < _components.Count; i++)
                if (_components[i].Enabled) total = total.Add(_components[i].EstimateCost());
            return total;
        }
        public string Serialize()
        {
            var w = new BrickWriter();
            w.Write("name", Name);
            w.Write("active", Active);
            w.Write("count", _components.Count);
            for (int i = 0; i < _components.Count; i++)
            {
                var c = _components[i];
                w.Write("kind", c.ComponentKind);
                c.SerializeTo(w);
            }
            return w.ToString();
        }
    }

    /// <summary>预制体：可复用的组件模板，实例化时逐组件 Clone（无反射）。</summary>
    public sealed class BrickPrefab
    {
        private readonly List<BrickComponent> _template = new List<BrickComponent>();
        public string Name { get; }
        public int Count => _template.Count;
        public BrickPrefab(string name) { Name = name ?? ""; }
        public BrickPrefab With(BrickComponent c) { _template.Add(c); return this; }
        public BrickEntity Instantiate(BrickScene scene, string name)
        {
            var e = scene.Create(name);
            for (int i = 0; i < _template.Count; i++) e.Add(_template[i].Clone());
            return e;
        }
    }

    /// <summary>场景：实体注册表 + 类型查询缓存 + 分帧预算切片 + 实体池。</summary>
    public sealed class BrickScene
    {
        private readonly Dictionary<int, BrickEntity> _entities = new Dictionary<int, BrickEntity>();
        private readonly Stack<BrickEntity> _pool = new Stack<BrickEntity>();
        private readonly Dictionary<Type, List<BrickComponent>> _byType = new Dictionary<Type, List<BrickComponent>>();
        private readonly List<BrickComponent> _scratch = new List<BrickComponent>(256);
        private int _nextId = 1;
        public int Count => _entities.Count;
        public int PooledCount => _pool.Count;
        public int QueryCacheCount => _byType.Count;

        public BrickEntity Create(string name)
        {
            var e = _pool.Count > 0 ? _pool.Pop() : new BrickEntity();
            e.Id = _nextId++;
            e.Name = name ?? "";
            e.Active = true;
            e.ParentId = 0;
            _entities[e.Id] = e;
            return e;
        }
        public bool Destroy(int id)
        {
            if (!_entities.TryGetValue(id, out var e)) return false;
            for (int i = e.Components.Count - 1; i >= 0; i--) e.Remove(e.Components[i]);
            _entities.Remove(id);
            InvalidateQueries();
            _pool.Push(e);
            return true;
        }
        public BrickEntity? Find(int id) => _entities.TryGetValue(id, out var e) ? e : null;
        public void InvalidateQueries() { _byType.Clear(); }

        /// <summary>按组件类型查询：结果缓存复用，热路径不产生新列表。</summary>
        public IReadOnlyList<BrickComponent> Query(Type t)
        {
            if (_byType.TryGetValue(t, out var cached)) return cached;
            var list = new List<BrickComponent>();
            foreach (var e in _entities.Values)
                for (int i = 0; i < e.Components.Count; i++)
                    if (t.IsInstanceOfType(e.Components[i])) list.Add(e.Components[i]);
            _byType[t] = list;
            return list;
        }
        public int CountOf(Type t) => Query(t).Count;

        /// <summary>批量访问：把查询结果复制进可复用缓冲区，避免 foreach 委托闭包分配。</summary>
        public int FillScratch(Type t)
        {
            _scratch.Clear();
            var q = Query(t);
            for (int i = 0; i < q.Count; i++) _scratch.Add(q[i]);
            return _scratch.Count;
        }
        public BrickComponent ScratchAt(int i) => _scratch[i];

        /// <summary>预算切片：逐组件累加登记预算，超出帧预算即停止，返回本帧处理数。</summary>
        public int TickBudgeted(Type t, int frameTicks)
        {
            var q = Query(t);
            int used = 0, done = 0;
            for (int i = 0; i < q.Count; i++)
            {
                var c = q[i];
                if (!c.Enabled) continue;
                int cost = c.EstimateCost().CpuTicks;
                if (used + cost > frameTicks) break;
                used += cost; done++;
            }
            LastUsedTicks = used;
            return done;
        }
        public int LastUsedTicks { get; private set; }

        public BrickCost TotalCost()
        {
            var total = new BrickCost(0, 0, 0);
            foreach (var e in _entities.Values)
                if (e.Active) total = total.Add(e.TotalCost());
            return total;
        }
    }

    /// <summary>零分配对象池：复用实例，避免逐帧 new。</summary>
    public sealed class BrickPool<T> where T : class, new()
    {
        private readonly Stack<T> _items = new Stack<T>();
        private readonly int _limit;
        public int Created { get; private set; }
        public int Available => _items.Count;
        public BrickPool(int limit = 1024) { _limit = Math.Max(1, limit); }
        public T Rent()
        {
            if (_items.Count > 0) return _items.Pop();
            Created++;
            return new T();
        }
        public void Return(T item)
        {
            if (item == null || _items.Count >= _limit) return;
            _items.Push(item);
        }
    }

    /// <summary>分帧预算调度器：把批任务切到多帧，避免单帧尖峰。</summary>
    public sealed class BrickBatchScheduler
    {
        private int _frameTicks;
        private int _used;
        public int FrameTicks => _frameTicks;
        public int UsedTicks => _used;
        public int DeferredCount { get; private set; }
        public void BeginFrame(int frameTicks) { _frameTicks = Math.Max(0, frameTicks); _used = 0; DeferredCount = 0; }
        public bool TryConsume(BrickCost c)
        {
            if (_used + c.CpuTicks > _frameTicks) { DeferredCount++; return false; }
            _used += c.CpuTicks; return true;
        }
        public int RemainingTicks => Math.Max(0, _frameTicks - _used);
    }

    /// <summary>脏标记变更集：只处理发生变化的实体，避免全量遍历（开销优化）。</summary>
    public sealed class BrickChangeSet
    {
        private readonly HashSet<int> _dirty = new HashSet<int>();
        private readonly List<int> _order = new List<int>();
        public int Count => _order.Count;
        public bool Mark(int id)
        {
            if (!_dirty.Add(id)) return false;
            _order.Add(id); return true;
        }
        public int DrainInto(List<int> target)
        {
            target.Clear();
            for (int i = 0; i < _order.Count; i++) target.Add(_order[i]);
            _dirty.Clear(); _order.Clear();
            return target.Count;
        }
        public bool Contains(int id) => _dirty.Contains(id);
    }

    /// <summary>预算账本：登记/聚合/超额检查，无需闭包或 LINQ。</summary>
    public sealed class BrickBudgetLedger
    {
        private int _ticks, _managed, _alloc, _entries;
        public int TotalTicks => _ticks;
        public int TotalManagedBytes => _managed;
        public int TotalAllocBytes => _alloc;
        public int Entries => _entries;
        public void Record(BrickCost c) { _ticks += c.CpuTicks; _managed += c.ManagedBytes; _alloc += c.AllocBytes; _entries++; }
        public bool OverBudget(int frameTicks) => _ticks > frameTicks;
        public double FrameShare(double frameTicks) => frameTicks <= 0 ? 0 : _ticks / frameTicks;
        public string Report()
            => "entries=" + _entries.ToString(CultureInfo.InvariantCulture) +
               " ticks=" + _ticks.ToString(CultureInfo.InvariantCulture) +
               " managed=" + _managed.ToString(CultureInfo.InvariantCulture) +
               " alloc=" + _alloc.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>无闭包访问者：把预算聚合从委托回调改为接口分派。</summary>
    public sealed class BrickCostVisitor : IBrickVisitor
    {
        private readonly BrickBudgetLedger _ledger = new BrickBudgetLedger();
        public int Visited { get; private set; }
        public BrickBudgetLedger Ledger => _ledger;
        public void Visit(BrickComponent c) { _ledger.Record(c.EstimateCost()); Visited++; }
    }

    /// <summary>热路径计数器：纯字段累加，不分配、不加锁（单线程帧内使用）。</summary>
    public struct BrickHotPathCounter
    {
        public long Calls;
        public long Ticks;
        public int Peak;
        public void Add(int ticks)
        { Calls++; Ticks += ticks; if (ticks > Peak) Peak = ticks; }
        public double MeanTicks => Calls == 0 ? 0 : (double)Ticks / Calls;
    }

    /// <summary>零分配游标：对可复用缓冲区的 ref struct 顺序遍历。</summary>
    public ref struct BrickCursor
    {
        private readonly Span<BrickComponent> _span;
        private int _index;
        public BrickCursor(Span<BrickComponent> span) { _span = span; _index = 0; }
        public bool MoveNext() => ++_index <= _span.Length;
        public BrickComponent Current => _span[_index - 1];
    }

    /// <summary>搭积木诊断：把场景结构、预算与查询缓存状态汇总为可核对文本。</summary>
    public static class BrickDiagnostics
    {
        public static string Describe(BrickScene scene)
        {
            var w = new BrickWriter();
            w.Write("entities", scene.Count);
            w.Write("pooled", scene.PooledCount);
            w.Write("queryCache", scene.QueryCacheCount);
            var c = scene.TotalCost();
            w.Write("ticks", c.CpuTicks);
            w.Write("managed", c.ManagedBytes);
            w.Write("alloc", c.AllocBytes);
            return w.ToString();
        }
        public static int CountKind(IReadOnlyList<BrickComponent> items, string kind)
        {
            int n = 0;
            for (int i = 0; i < items.Count; i++) if (items[i].ComponentKind == kind) n++;
            return n;
        }
    }
}
