// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Gameplay
{
    /// <summary>Trigger · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamTriggerCompact : BrickComponent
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

        public override string ComponentKind => "BkGamTriggerCompact";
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
            var copy = new BkGamTriggerCompact();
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
            w.Write("kind", "BkGamTriggerCompact");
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

    /// <summary>Trigger · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamTriggerFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkGamTriggerFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamTriggerFast();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamTriggerFast");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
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

    /// <summary>Trigger · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamTriggerPooled : BrickComponent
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

        public override string ComponentKind => "BkGamTriggerPooled";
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
            var copy = new BkGamTriggerPooled();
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
            w.Write("kind", "BkGamTriggerPooled");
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

    /// <summary>Trigger · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamTriggerBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkGamTriggerBatched";
        public override BrickCost EstimateCost() => new BrickCost(61, 88, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamTriggerBatched();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamTriggerBatched");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Trigger · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamTriggerCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkGamTriggerCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamTriggerCached();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamTriggerCached");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Trigger · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamTriggerStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkGamTriggerStreamed";
        public override BrickCost EstimateCost() => new BrickCost(103, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamTriggerStreamed();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamTriggerStreamed");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Trigger · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamTriggerShared : BrickComponent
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

        public override string ComponentKind => "BkGamTriggerShared";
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
            var copy = new BkGamTriggerShared();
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
            w.Write("kind", "BkGamTriggerShared");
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

    /// <summary>Trigger · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamTriggerDeterministic : BrickComponent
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

        public override string ComponentKind => "BkGamTriggerDeterministic";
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
            var copy = new BkGamTriggerDeterministic();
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
            w.Write("kind", "BkGamTriggerDeterministic");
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

    /// <summary>Trigger · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamTriggerIncremental : BrickComponent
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

        public override string ComponentKind => "BkGamTriggerIncremental";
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
            var copy = new BkGamTriggerIncremental();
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
            w.Write("kind", "BkGamTriggerIncremental");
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

    /// <summary>Trigger · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamTriggerVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkGamTriggerVerified";
        public override BrickCost EstimateCost() => new BrickCost(122, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamTriggerVerified();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamTriggerVerified");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Cooldown.GetHashCode();
            h = h * 31 + Stacks.GetHashCode();
            h = h * 31 + Amount.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Reward · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamRewardCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkGamRewardCompact";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 0);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamRewardCompact();
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamRewardCompact");
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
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
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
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

    /// <summary>Reward · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamRewardFast : BrickComponent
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

        public override string ComponentKind => "BkGamRewardFast";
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
            var copy = new BkGamRewardFast();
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
            w.Write("kind", "BkGamRewardFast");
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

    /// <summary>Reward · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamRewardPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkGamRewardPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamRewardPooled();
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamRewardPooled");
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Reward · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamRewardBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkGamRewardBatched";
        public override BrickCost EstimateCost() => new BrickCost(61, 88, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamRewardBatched();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamRewardBatched");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Reward · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamRewardCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkGamRewardCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamRewardCached();
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamRewardCached");
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Reward · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamRewardStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkGamRewardStreamed";
        public override BrickCost EstimateCost() => new BrickCost(103, 88, 24);

        public override void ResetToDefault()
        {
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamRewardStreamed();
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamRewardStreamed");
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Reward · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamRewardShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkGamRewardShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamRewardShared();
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamRewardShared");
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Reward · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamRewardDeterministic : BrickComponent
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

        public override string ComponentKind => "BkGamRewardDeterministic";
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
            var copy = new BkGamRewardDeterministic();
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
            w.Write("kind", "BkGamRewardDeterministic");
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

    /// <summary>Reward · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamRewardIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkGamRewardIncremental";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamRewardIncremental();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamRewardIncremental");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Reward · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamRewardVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkGamRewardVerified";
        public override BrickCost EstimateCost() => new BrickCost(122, 80, 24);

        public override void ResetToDefault()
        {
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamRewardVerified();
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamRewardVerified");
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Cooldown.GetHashCode();
            h = h * 31 + Stacks.GetHashCode();
            h = h * 31 + Amount.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Capacity.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Currency · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamCurrencyCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkGamCurrencyCompact";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 0);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCurrencyCompact();
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCurrencyCompact");
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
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
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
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

    /// <summary>Currency · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamCurrencyFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkGamCurrencyFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCurrencyFast();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCurrencyFast");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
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

    /// <summary>Currency · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamCurrencyPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkGamCurrencyPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCurrencyPooled();
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCurrencyPooled");
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Currency · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamCurrencyBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkGamCurrencyBatched";
        public override BrickCost EstimateCost() => new BrickCost(61, 88, 0);

        public override void ResetToDefault()
        {
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCurrencyBatched();
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCurrencyBatched");
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Currency · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamCurrencyCached : BrickComponent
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

        public override string ComponentKind => "BkGamCurrencyCached";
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
            var copy = new BkGamCurrencyCached();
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
            w.Write("kind", "BkGamCurrencyCached");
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

    /// <summary>Currency · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamCurrencyStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkGamCurrencyStreamed";
        public override BrickCost EstimateCost() => new BrickCost(103, 88, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCurrencyStreamed();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCurrencyStreamed");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Currency · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamCurrencyShared : BrickComponent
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

        public override string ComponentKind => "BkGamCurrencyShared";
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
            var copy = new BkGamCurrencyShared();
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
            w.Write("kind", "BkGamCurrencyShared");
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

    /// <summary>Currency · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamCurrencyDeterministic : BrickComponent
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

        public override string ComponentKind => "BkGamCurrencyDeterministic";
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
            var copy = new BkGamCurrencyDeterministic();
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
            w.Write("kind", "BkGamCurrencyDeterministic");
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

    /// <summary>Currency · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamCurrencyIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkGamCurrencyIncremental";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCurrencyIncremental();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCurrencyIncremental");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Currency · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamCurrencyVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkGamCurrencyVerified";
        public override BrickCost EstimateCost() => new BrickCost(122, 80, 24);

        public override void ResetToDefault()
        {
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCurrencyVerified();
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCurrencyVerified");
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Chance.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Cooldown.GetHashCode();
            h = h * 31 + Stacks.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Ability · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamAbilityCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkGamAbilityCompact";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 0);

        public override void ResetToDefault()
        {
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamAbilityCompact();
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamAbilityCompact");
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Ability · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamAbilityFast : BrickComponent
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

        public override string ComponentKind => "BkGamAbilityFast";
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
            var copy = new BkGamAbilityFast();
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
            w.Write("kind", "BkGamAbilityFast");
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

    /// <summary>Ability · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamAbilityPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkGamAbilityPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamAbilityPooled();
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamAbilityPooled");
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Ability · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamAbilityBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkGamAbilityBatched";
        public override BrickCost EstimateCost() => new BrickCost(61, 88, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamAbilityBatched();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamAbilityBatched");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Ability · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamAbilityCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkGamAbilityCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamAbilityCached();
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamAbilityCached");
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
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

    /// <summary>Ability · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamAbilityStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkGamAbilityStreamed";
        public override BrickCost EstimateCost() => new BrickCost(103, 88, 24);

        public override void ResetToDefault()
        {
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamAbilityStreamed();
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamAbilityStreamed");
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Ability · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamAbilityShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkGamAbilityShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamAbilityShared();
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamAbilityShared");
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Ability · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamAbilityDeterministic : BrickComponent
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

        public override string ComponentKind => "BkGamAbilityDeterministic";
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
            var copy = new BkGamAbilityDeterministic();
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
            w.Write("kind", "BkGamAbilityDeterministic");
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

    /// <summary>Ability · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamAbilityIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkGamAbilityIncremental";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamAbilityIncremental();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamAbilityIncremental");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Ability · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamAbilityVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkGamAbilityVerified";
        public override BrickCost EstimateCost() => new BrickCost(122, 80, 24);

        public override void ResetToDefault()
        {
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamAbilityVerified();
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamAbilityVerified");
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Cooldown.GetHashCode();
            h = h * 31 + Stacks.GetHashCode();
            h = h * 31 + Amount.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Capacity.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
