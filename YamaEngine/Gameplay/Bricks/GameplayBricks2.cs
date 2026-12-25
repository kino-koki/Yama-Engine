// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Gameplay
{
    /// <summary>Score · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamScoreCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkGamScoreCompact";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamScoreCompact();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamScoreCompact");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Score · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamScoreFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkGamScoreFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamScoreFast();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamScoreFast");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Score · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamScorePooled : BrickComponent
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

        public override string ComponentKind => "BkGamScorePooled";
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
            var copy = new BkGamScorePooled();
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
            w.Write("kind", "BkGamScorePooled");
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

    /// <summary>Score · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamScoreBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkGamScoreBatched";
        public override BrickCost EstimateCost() => new BrickCost(61, 88, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamScoreBatched();
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamScoreBatched");
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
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

    /// <summary>Score · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamScoreCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkGamScoreCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamScoreCached();
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamScoreCached");
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Score · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamScoreStreamed : BrickComponent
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

        public override string ComponentKind => "BkGamScoreStreamed";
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
            var copy = new BkGamScoreStreamed();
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
            w.Write("kind", "BkGamScoreStreamed");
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

    /// <summary>Score · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamScoreShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkGamScoreShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamScoreShared();
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamScoreShared");
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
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

    /// <summary>Score · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamScoreDeterministic : BrickComponent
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

        public override string ComponentKind => "BkGamScoreDeterministic";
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
            var copy = new BkGamScoreDeterministic();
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
            w.Write("kind", "BkGamScoreDeterministic");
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

    /// <summary>Score · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamScoreIncremental : BrickComponent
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

        public override string ComponentKind => "BkGamScoreIncremental";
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
            var copy = new BkGamScoreIncremental();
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
            w.Write("kind", "BkGamScoreIncremental");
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

    /// <summary>Score · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamScoreVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkGamScoreVerified";
        public override BrickCost EstimateCost() => new BrickCost(122, 80, 24);

        public override void ResetToDefault()
        {
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamScoreVerified();
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamScoreVerified");
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Amount < 0f || Amount > 1e6f) { reason = "Amount 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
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
            h = h * 31 + Amount.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Capacity.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Duration.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Spawn · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamSpawnCompact : BrickComponent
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

        public override string ComponentKind => "BkGamSpawnCompact";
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
            var copy = new BkGamSpawnCompact();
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
            w.Write("kind", "BkGamSpawnCompact");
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

    /// <summary>Spawn · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamSpawnFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkGamSpawnFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamSpawnFast();
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamSpawnFast");
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Spawn · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamSpawnPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkGamSpawnPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamSpawnPooled();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamSpawnPooled");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Spawn · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamSpawnBatched : BrickComponent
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

        public override string ComponentKind => "BkGamSpawnBatched";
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
            var copy = new BkGamSpawnBatched();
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
            w.Write("kind", "BkGamSpawnBatched");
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

    /// <summary>Spawn · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamSpawnCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkGamSpawnCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamSpawnCached();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamSpawnCached");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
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

    /// <summary>Spawn · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamSpawnStreamed : BrickComponent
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

        public override string ComponentKind => "BkGamSpawnStreamed";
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
            var copy = new BkGamSpawnStreamed();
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
            w.Write("kind", "BkGamSpawnStreamed");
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

    /// <summary>Spawn · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamSpawnShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkGamSpawnShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamSpawnShared();
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamSpawnShared");
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Spawn · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamSpawnDeterministic : BrickComponent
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

        public override string ComponentKind => "BkGamSpawnDeterministic";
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
            var copy = new BkGamSpawnDeterministic();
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
            w.Write("kind", "BkGamSpawnDeterministic");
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

    /// <summary>Spawn · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamSpawnIncremental : BrickComponent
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

        public override string ComponentKind => "BkGamSpawnIncremental";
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
            var copy = new BkGamSpawnIncremental();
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
            w.Write("kind", "BkGamSpawnIncremental");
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

    /// <summary>Spawn · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamSpawnVerified : BrickComponent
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

        public override string ComponentKind => "BkGamSpawnVerified";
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
            var copy = new BkGamSpawnVerified();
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
            w.Write("kind", "BkGamSpawnVerified");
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

    /// <summary>Checkpoint · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamCheckpointCompact : BrickComponent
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

        public override string ComponentKind => "BkGamCheckpointCompact";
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
            var copy = new BkGamCheckpointCompact();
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
            w.Write("kind", "BkGamCheckpointCompact");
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

    /// <summary>Checkpoint · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamCheckpointFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkGamCheckpointFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCheckpointFast();
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCheckpointFast");
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Checkpoint · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamCheckpointPooled : BrickComponent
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

        public override string ComponentKind => "BkGamCheckpointPooled";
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
            var copy = new BkGamCheckpointPooled();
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
            w.Write("kind", "BkGamCheckpointPooled");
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

    /// <summary>Checkpoint · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamCheckpointBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkGamCheckpointBatched";
        public override BrickCost EstimateCost() => new BrickCost(61, 88, 0);

        public override void ResetToDefault()
        {
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCheckpointBatched();
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCheckpointBatched");
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Checkpoint · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamCheckpointCached : BrickComponent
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

        public override string ComponentKind => "BkGamCheckpointCached";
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
            var copy = new BkGamCheckpointCached();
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
            w.Write("kind", "BkGamCheckpointCached");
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

    /// <summary>Checkpoint · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamCheckpointStreamed : BrickComponent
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

        public override string ComponentKind => "BkGamCheckpointStreamed";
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
            var copy = new BkGamCheckpointStreamed();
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
            w.Write("kind", "BkGamCheckpointStreamed");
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

    /// <summary>Checkpoint · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamCheckpointShared : BrickComponent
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

        public override string ComponentKind => "BkGamCheckpointShared";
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
            var copy = new BkGamCheckpointShared();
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
            w.Write("kind", "BkGamCheckpointShared");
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

    /// <summary>Checkpoint · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamCheckpointDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkGamCheckpointDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCheckpointDeterministic();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCheckpointDeterministic");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Checkpoint · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamCheckpointIncremental : BrickComponent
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

        public override string ComponentKind => "BkGamCheckpointIncremental";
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
            var copy = new BkGamCheckpointIncremental();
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
            w.Write("kind", "BkGamCheckpointIncremental");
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

    /// <summary>Checkpoint · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamCheckpointVerified : BrickComponent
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

        public override string ComponentKind => "BkGamCheckpointVerified";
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
            var copy = new BkGamCheckpointVerified();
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
            w.Write("kind", "BkGamCheckpointVerified");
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

    /// <summary>Timer · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamTimerCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkGamTimerCompact";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamTimerCompact();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamTimerCompact");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Timer · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamTimerFast : BrickComponent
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

        public override string ComponentKind => "BkGamTimerFast";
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
            var copy = new BkGamTimerFast();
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
            w.Write("kind", "BkGamTimerFast");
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

    /// <summary>Timer · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamTimerPooled : BrickComponent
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

        public override string ComponentKind => "BkGamTimerPooled";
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
            var copy = new BkGamTimerPooled();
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
            w.Write("kind", "BkGamTimerPooled");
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

    /// <summary>Timer · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamTimerBatched : BrickComponent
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

        public override string ComponentKind => "BkGamTimerBatched";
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
            var copy = new BkGamTimerBatched();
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
            w.Write("kind", "BkGamTimerBatched");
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

    /// <summary>Timer · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamTimerCached : BrickComponent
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

        public override string ComponentKind => "BkGamTimerCached";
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
            var copy = new BkGamTimerCached();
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
            w.Write("kind", "BkGamTimerCached");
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

    /// <summary>Timer · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamTimerStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkGamTimerStreamed";
        public override BrickCost EstimateCost() => new BrickCost(103, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamTimerStreamed();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamTimerStreamed");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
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

    /// <summary>Timer · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamTimerShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkGamTimerShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamTimerShared();
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamTimerShared");
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Timer · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamTimerDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkGamTimerDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamTimerDeterministic();
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamTimerDeterministic");
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Timer · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamTimerIncremental : BrickComponent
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

        public override string ComponentKind => "BkGamTimerIncremental";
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
            var copy = new BkGamTimerIncremental();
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
            w.Write("kind", "BkGamTimerIncremental");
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

    /// <summary>Timer · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamTimerVerified : BrickComponent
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

        public override string ComponentKind => "BkGamTimerVerified";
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
            var copy = new BkGamTimerVerified();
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
            w.Write("kind", "BkGamTimerVerified");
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
