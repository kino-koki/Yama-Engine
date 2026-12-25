// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Gameplay
{
    /// <summary>Health · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamHealthCompact : BrickComponent
    {
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkGamHealthCompact";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 0);

        public override void ResetToDefault()
        {
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamHealthCompact();
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamHealthCompact");
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (PackFlags < 0 || PackFlags > 65535) { reason = "PackFlags 越界"; return false; }
            return true;
        }

        /// <summary>把 紧凑布局 策略应用到字段：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
        public void ApplyStrategy()
        {
            PackFlags |= 1;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Health · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamHealthFast : BrickComponent
    {
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkGamHealthFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamHealthFast();
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamHealthFast");
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (InlineBudget < 0 || InlineBudget > 65535) { reason = "InlineBudget 越界"; return false; }
            return true;
        }

        /// <summary>把 热路径优先 策略应用到字段：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
        public void ApplyStrategy()
        {
            InlineBudget = Math.Max(1, InlineBudget);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Health · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamHealthPooled : BrickComponent
    {
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkGamHealthPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamHealthPooled();
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamHealthPooled");
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (PoolId < 0 || PoolId > 4096) { reason = "PoolId 越界"; return false; }
            return true;
        }

        /// <summary>把 池化复用 策略应用到字段：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
        public void ApplyStrategy()
        {
            PoolId = Math.Max(0, PoolId);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Health · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamHealthBatched : BrickComponent
    {
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkGamHealthBatched";
        public override BrickCost EstimateCost() => new BrickCost(61, 88, 0);

        public override void ResetToDefault()
        {
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamHealthBatched();
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamHealthBatched");
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (BatchSize < 1 || BatchSize > 65535) { reason = "BatchSize 越界"; return false; }
            return true;
        }

        /// <summary>把 批处理 策略应用到字段：按批合并更新，摊薄每实体调度开销。</summary>
        public void ApplyStrategy()
        {
            BatchSize = Math.Max(1, BatchSize);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Health · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamHealthCached : BrickComponent
    {
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkGamHealthCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamHealthCached();
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamHealthCached");
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (CacheVersion < 0 || CacheVersion > 65535) { reason = "CacheVersion 越界"; return false; }
            return true;
        }

        /// <summary>把 缓存结果 策略应用到字段：缓存派生值，仅在脏标记变化时重算。</summary>
        public void ApplyStrategy()
        {
            CacheVersion++;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Health · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamHealthStreamed : BrickComponent
    {
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkGamHealthStreamed";
        public override BrickCost EstimateCost() => new BrickCost(103, 88, 24);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamHealthStreamed();
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamHealthStreamed");
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (ChunkBytes < 0 || ChunkBytes > 1048576) { reason = "ChunkBytes 越界"; return false; }
            return true;
        }

        /// <summary>把 流式加载 策略应用到字段：字段按块读写，适配流式资产与分帧加载。</summary>
        public void ApplyStrategy()
        {
            ChunkBytes = Math.Max(64, ChunkBytes);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Health · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamHealthShared : BrickComponent
    {
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkGamHealthShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamHealthShared();
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamHealthShared");
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (RefCount < 0 || RefCount > 1048576) { reason = "RefCount 越界"; return false; }
            return true;
        }

        /// <summary>把 共享配置 策略应用到字段：多实体共享同一份只读配置，降低内存占用。</summary>
        public void ApplyStrategy()
        {
            RefCount = Math.Max(1, RefCount);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Health · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamHealthDeterministic : BrickComponent
    {
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkGamHealthDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamHealthDeterministic();
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamHealthDeterministic");
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (StepIndex < 0 || StepIndex > 1048576) { reason = "StepIndex 越界"; return false; }
            return true;
        }

        /// <summary>把 确定性 策略应用到字段：固定步长与定点顺序，用于回放与网络同步。</summary>
        public void ApplyStrategy()
        {
            StepIndex++;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Health · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamHealthIncremental : BrickComponent
    {
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkGamHealthIncremental";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamHealthIncremental();
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamHealthIncremental");
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (DirtyMask < 0 || DirtyMask > 1048576) { reason = "DirtyMask 越界"; return false; }
            return true;
        }

        /// <summary>把 增量更新 策略应用到字段：只处理变更集，避免全量遍历。</summary>
        public void ApplyStrategy()
        {
            DirtyMask |= 1;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Health · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamHealthVerified : BrickComponent
    {
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkGamHealthVerified";
        public override BrickCost EstimateCost() => new BrickCost(122, 80, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamHealthVerified();
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamHealthVerified");
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Checksum < 0 || Checksum > 1073741824) { reason = "Checksum 越界"; return false; }
            return true;
        }

        /// <summary>把 强校验 策略应用到字段：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
        public void ApplyStrategy()
        {
            Checksum = ComputeChecksum();
        }

        /// <summary>字段校验和：与目录的字段顺序一一对应，可用于回归对照。</summary>
        public int ComputeChecksum()
        {
            int h = 17;
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Cooldown.GetHashCode();
            h = h * 31 + Stacks.GetHashCode();
            h = h * 31 + Amount.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Stamina · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamStaminaCompact : BrickComponent
    {
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkGamStaminaCompact";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 0);

        public override void ResetToDefault()
        {
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamStaminaCompact();
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamStaminaCompact");
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (PackFlags < 0 || PackFlags > 65535) { reason = "PackFlags 越界"; return false; }
            return true;
        }

        /// <summary>把 紧凑布局 策略应用到字段：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
        public void ApplyStrategy()
        {
            PackFlags |= 1;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Stamina · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamStaminaFast : BrickComponent
    {
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkGamStaminaFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamStaminaFast();
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamStaminaFast");
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (InlineBudget < 0 || InlineBudget > 65535) { reason = "InlineBudget 越界"; return false; }
            return true;
        }

        /// <summary>把 热路径优先 策略应用到字段：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
        public void ApplyStrategy()
        {
            InlineBudget = Math.Max(1, InlineBudget);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Stamina · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamStaminaPooled : BrickComponent
    {
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkGamStaminaPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamStaminaPooled();
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamStaminaPooled");
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (PoolId < 0 || PoolId > 4096) { reason = "PoolId 越界"; return false; }
            return true;
        }

        /// <summary>把 池化复用 策略应用到字段：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
        public void ApplyStrategy()
        {
            PoolId = Math.Max(0, PoolId);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Stamina · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamStaminaBatched : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkGamStaminaBatched";
        public override BrickCost EstimateCost() => new BrickCost(61, 88, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamStaminaBatched();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamStaminaBatched");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (BatchSize < 1 || BatchSize > 65535) { reason = "BatchSize 越界"; return false; }
            return true;
        }

        /// <summary>把 批处理 策略应用到字段：按批合并更新，摊薄每实体调度开销。</summary>
        public void ApplyStrategy()
        {
            BatchSize = Math.Max(1, BatchSize);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Stamina · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamStaminaCached : BrickComponent
    {
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkGamStaminaCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamStaminaCached();
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamStaminaCached");
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (CacheVersion < 0 || CacheVersion > 65535) { reason = "CacheVersion 越界"; return false; }
            return true;
        }

        /// <summary>把 缓存结果 策略应用到字段：缓存派生值，仅在脏标记变化时重算。</summary>
        public void ApplyStrategy()
        {
            CacheVersion++;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Stamina · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamStaminaStreamed : BrickComponent
    {
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkGamStaminaStreamed";
        public override BrickCost EstimateCost() => new BrickCost(103, 88, 24);

        public override void ResetToDefault()
        {
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamStaminaStreamed();
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamStaminaStreamed");
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (ChunkBytes < 0 || ChunkBytes > 1048576) { reason = "ChunkBytes 越界"; return false; }
            return true;
        }

        /// <summary>把 流式加载 策略应用到字段：字段按块读写，适配流式资产与分帧加载。</summary>
        public void ApplyStrategy()
        {
            ChunkBytes = Math.Max(64, ChunkBytes);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Stamina · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamStaminaShared : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkGamStaminaShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamStaminaShared();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamStaminaShared");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (RefCount < 0 || RefCount > 1048576) { reason = "RefCount 越界"; return false; }
            return true;
        }

        /// <summary>把 共享配置 策略应用到字段：多实体共享同一份只读配置，降低内存占用。</summary>
        public void ApplyStrategy()
        {
            RefCount = Math.Max(1, RefCount);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Stamina · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamStaminaDeterministic : BrickComponent
    {
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkGamStaminaDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamStaminaDeterministic();
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamStaminaDeterministic");
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (StepIndex < 0 || StepIndex > 1048576) { reason = "StepIndex 越界"; return false; }
            return true;
        }

        /// <summary>把 确定性 策略应用到字段：固定步长与定点顺序，用于回放与网络同步。</summary>
        public void ApplyStrategy()
        {
            StepIndex++;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Stamina · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamStaminaIncremental : BrickComponent
    {
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkGamStaminaIncremental";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 24);

        public override void ResetToDefault()
        {
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamStaminaIncremental();
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamStaminaIncremental");
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (DirtyMask < 0 || DirtyMask > 1048576) { reason = "DirtyMask 越界"; return false; }
            return true;
        }

        /// <summary>把 增量更新 策略应用到字段：只处理变更集，避免全量遍历。</summary>
        public void ApplyStrategy()
        {
            DirtyMask |= 1;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Stamina · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamStaminaVerified : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkGamStaminaVerified";
        public override BrickCost EstimateCost() => new BrickCost(122, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamStaminaVerified();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamStaminaVerified");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Checksum < 0 || Checksum > 1073741824) { reason = "Checksum 越界"; return false; }
            return true;
        }

        /// <summary>把 强校验 策略应用到字段：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
        public void ApplyStrategy()
        {
            Checksum = ComputeChecksum();
        }

        /// <summary>字段校验和：与目录的字段顺序一一对应，可用于回归对照。</summary>
        public int ComputeChecksum()
        {
            int h = 17;
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Capacity.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Duration.GetHashCode();
            h = h * 31 + Chance.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Inventory · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamInventoryCompact : BrickComponent
    {
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkGamInventoryCompact";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamInventoryCompact();
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamInventoryCompact");
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (PackFlags < 0 || PackFlags > 65535) { reason = "PackFlags 越界"; return false; }
            return true;
        }

        /// <summary>把 紧凑布局 策略应用到字段：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
        public void ApplyStrategy()
        {
            PackFlags |= 1;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Inventory · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamInventoryFast : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkGamInventoryFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamInventoryFast();
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamInventoryFast");
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (InlineBudget < 0 || InlineBudget > 65535) { reason = "InlineBudget 越界"; return false; }
            return true;
        }

        /// <summary>把 热路径优先 策略应用到字段：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
        public void ApplyStrategy()
        {
            InlineBudget = Math.Max(1, InlineBudget);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Inventory · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamInventoryPooled : BrickComponent
    {
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkGamInventoryPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamInventoryPooled();
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamInventoryPooled");
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (PoolId < 0 || PoolId > 4096) { reason = "PoolId 越界"; return false; }
            return true;
        }

        /// <summary>把 池化复用 策略应用到字段：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
        public void ApplyStrategy()
        {
            PoolId = Math.Max(0, PoolId);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Inventory · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamInventoryBatched : BrickComponent
    {
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkGamInventoryBatched";
        public override BrickCost EstimateCost() => new BrickCost(61, 88, 0);

        public override void ResetToDefault()
        {
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamInventoryBatched();
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamInventoryBatched");
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (BatchSize < 1 || BatchSize > 65535) { reason = "BatchSize 越界"; return false; }
            return true;
        }

        /// <summary>把 批处理 策略应用到字段：按批合并更新，摊薄每实体调度开销。</summary>
        public void ApplyStrategy()
        {
            BatchSize = Math.Max(1, BatchSize);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Inventory · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamInventoryCached : BrickComponent
    {
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkGamInventoryCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamInventoryCached();
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamInventoryCached");
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (CacheVersion < 0 || CacheVersion > 65535) { reason = "CacheVersion 越界"; return false; }
            return true;
        }

        /// <summary>把 缓存结果 策略应用到字段：缓存派生值，仅在脏标记变化时重算。</summary>
        public void ApplyStrategy()
        {
            CacheVersion++;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Inventory · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamInventoryStreamed : BrickComponent
    {
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkGamInventoryStreamed";
        public override BrickCost EstimateCost() => new BrickCost(103, 88, 24);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamInventoryStreamed();
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamInventoryStreamed");
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (ChunkBytes < 0 || ChunkBytes > 1048576) { reason = "ChunkBytes 越界"; return false; }
            return true;
        }

        /// <summary>把 流式加载 策略应用到字段：字段按块读写，适配流式资产与分帧加载。</summary>
        public void ApplyStrategy()
        {
            ChunkBytes = Math.Max(64, ChunkBytes);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Inventory · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamInventoryShared : BrickComponent
    {
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkGamInventoryShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamInventoryShared();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamInventoryShared");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (RefCount < 0 || RefCount > 1048576) { reason = "RefCount 越界"; return false; }
            return true;
        }

        /// <summary>把 共享配置 策略应用到字段：多实体共享同一份只读配置，降低内存占用。</summary>
        public void ApplyStrategy()
        {
            RefCount = Math.Max(1, RefCount);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Inventory · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamInventoryDeterministic : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkGamInventoryDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamInventoryDeterministic();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamInventoryDeterministic");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (StepIndex < 0 || StepIndex > 1048576) { reason = "StepIndex 越界"; return false; }
            return true;
        }

        /// <summary>把 确定性 策略应用到字段：固定步长与定点顺序，用于回放与网络同步。</summary>
        public void ApplyStrategy()
        {
            StepIndex++;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Inventory · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamInventoryIncremental : BrickComponent
    {
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkGamInventoryIncremental";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 24);

        public override void ResetToDefault()
        {
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamInventoryIncremental();
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamInventoryIncremental");
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (DirtyMask < 0 || DirtyMask > 1048576) { reason = "DirtyMask 越界"; return false; }
            return true;
        }

        /// <summary>把 增量更新 策略应用到字段：只处理变更集，避免全量遍历。</summary>
        public void ApplyStrategy()
        {
            DirtyMask |= 1;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Inventory · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamInventoryVerified : BrickComponent
    {
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkGamInventoryVerified";
        public override BrickCost EstimateCost() => new BrickCost(122, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamInventoryVerified();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamInventoryVerified");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Checksum < 0 || Checksum > 1073741824) { reason = "Checksum 越界"; return false; }
            return true;
        }

        /// <summary>把 强校验 策略应用到字段：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
        public void ApplyStrategy()
        {
            Checksum = ComputeChecksum();
        }

        /// <summary>字段校验和：与目录的字段顺序一一对应，可用于回归对照。</summary>
        public int ComputeChecksum()
        {
            int h = 17;
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Cooldown.GetHashCode();
            h = h * 31 + Stacks.GetHashCode();
            h = h * 31 + Amount.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Quest · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamQuestCompact : BrickComponent
    {
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkGamQuestCompact";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 0);

        public override void ResetToDefault()
        {
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamQuestCompact();
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamQuestCompact");
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (PackFlags < 0 || PackFlags > 65535) { reason = "PackFlags 越界"; return false; }
            return true;
        }

        /// <summary>把 紧凑布局 策略应用到字段：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
        public void ApplyStrategy()
        {
            PackFlags |= 1;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Quest · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamQuestFast : BrickComponent
    {
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkGamQuestFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamQuestFast();
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamQuestFast");
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (InlineBudget < 0 || InlineBudget > 65535) { reason = "InlineBudget 越界"; return false; }
            return true;
        }

        /// <summary>把 热路径优先 策略应用到字段：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
        public void ApplyStrategy()
        {
            InlineBudget = Math.Max(1, InlineBudget);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Quest · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamQuestPooled : BrickComponent
    {
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkGamQuestPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamQuestPooled();
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamQuestPooled");
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (PoolId < 0 || PoolId > 4096) { reason = "PoolId 越界"; return false; }
            return true;
        }

        /// <summary>把 池化复用 策略应用到字段：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
        public void ApplyStrategy()
        {
            PoolId = Math.Max(0, PoolId);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Quest · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamQuestBatched : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkGamQuestBatched";
        public override BrickCost EstimateCost() => new BrickCost(61, 88, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamQuestBatched();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamQuestBatched");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (BatchSize < 1 || BatchSize > 65535) { reason = "BatchSize 越界"; return false; }
            return true;
        }

        /// <summary>把 批处理 策略应用到字段：按批合并更新，摊薄每实体调度开销。</summary>
        public void ApplyStrategy()
        {
            BatchSize = Math.Max(1, BatchSize);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Quest · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamQuestCached : BrickComponent
    {
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkGamQuestCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamQuestCached();
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamQuestCached");
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (CacheVersion < 0 || CacheVersion > 65535) { reason = "CacheVersion 越界"; return false; }
            return true;
        }

        /// <summary>把 缓存结果 策略应用到字段：缓存派生值，仅在脏标记变化时重算。</summary>
        public void ApplyStrategy()
        {
            CacheVersion++;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Quest · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamQuestStreamed : BrickComponent
    {
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkGamQuestStreamed";
        public override BrickCost EstimateCost() => new BrickCost(103, 88, 24);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamQuestStreamed();
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamQuestStreamed");
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (ChunkBytes < 0 || ChunkBytes > 1048576) { reason = "ChunkBytes 越界"; return false; }
            return true;
        }

        /// <summary>把 流式加载 策略应用到字段：字段按块读写，适配流式资产与分帧加载。</summary>
        public void ApplyStrategy()
        {
            ChunkBytes = Math.Max(64, ChunkBytes);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Quest · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamQuestShared : BrickComponent
    {
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkGamQuestShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamQuestShared();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamQuestShared");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (RefCount < 0 || RefCount > 1048576) { reason = "RefCount 越界"; return false; }
            return true;
        }

        /// <summary>把 共享配置 策略应用到字段：多实体共享同一份只读配置，降低内存占用。</summary>
        public void ApplyStrategy()
        {
            RefCount = Math.Max(1, RefCount);
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Quest · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamQuestDeterministic : BrickComponent
    {
        /// <summary>概率（单位 -，范围 0f..1f）。</summary>
        public float Chance = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkGamQuestDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamQuestDeterministic();
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamQuestDeterministic");
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (StepIndex < 0 || StepIndex > 1048576) { reason = "StepIndex 越界"; return false; }
            return true;
        }

        /// <summary>把 确定性 策略应用到字段：固定步长与定点顺序，用于回放与网络同步。</summary>
        public void ApplyStrategy()
        {
            StepIndex++;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Quest · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamQuestIncremental : BrickComponent
    {
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>容量上限（单位 count，范围 1..1048576）。</summary>
        public int Capacity = 16;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>持续时间（单位 s，范围 0f..86400f）。</summary>
        public float Duration = 1f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkGamQuestIncremental";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 24);

        public override void ResetToDefault()
        {
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamQuestIncremental();
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamQuestIncremental");
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (DirtyMask < 0 || DirtyMask > 1048576) { reason = "DirtyMask 越界"; return false; }
            return true;
        }

        /// <summary>把 增量更新 策略应用到字段：只处理变更集，避免全量遍历。</summary>
        public void ApplyStrategy()
        {
            DirtyMask |= 1;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Quest · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamQuestVerified : BrickComponent
    {
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>冷却时间（单位 s，范围 0f..86400f）。</summary>
        public float Cooldown = 0f;
        /// <summary>叠加层数（单位 count，范围 0..9999）。</summary>
        public int Stacks = 1;
        /// <summary>数量（单位 -，范围 0f..1e6f）。</summary>
        public float Amount = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkGamQuestVerified";
        public override BrickCost EstimateCost() => new BrickCost(122, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamQuestVerified();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamQuestVerified");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
            if (Stacks < 0 || Stacks > 9999) { reason = "Stacks 越界"; return false; }
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Checksum < 0 || Checksum > 1073741824) { reason = "Checksum 越界"; return false; }
            return true;
        }

        /// <summary>把 强校验 策略应用到字段：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
        public void ApplyStrategy()
        {
            Checksum = ComputeChecksum();
        }

        /// <summary>字段校验和：与目录的字段顺序一一对应，可用于回归对照。</summary>
        public int ComputeChecksum()
        {
            int h = 17;
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Cooldown.GetHashCode();
            h = h * 31 + Stacks.GetHashCode();
            h = h * 31 + Amount.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
