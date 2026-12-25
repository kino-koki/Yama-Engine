// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Gameplay
{
    /// <summary>Cooldown · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamCooldownCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkGamCooldownCompact";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCooldownCompact();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCooldownCompact");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Cooldown · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamCooldownFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkGamCooldownFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCooldownFast();
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCooldownFast");
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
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
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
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

    /// <summary>Cooldown · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamCooldownPooled : BrickComponent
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

        public override string ComponentKind => "BkGamCooldownPooled";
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
            var copy = new BkGamCooldownPooled();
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
            w.Write("kind", "BkGamCooldownPooled");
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

    /// <summary>Cooldown · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamCooldownBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkGamCooldownBatched";
        public override BrickCost EstimateCost() => new BrickCost(61, 88, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCooldownBatched();
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCooldownBatched");
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Cooldown · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamCooldownCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkGamCooldownCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCooldownCached();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCooldownCached");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Cooldown · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamCooldownStreamed : BrickComponent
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

        public override string ComponentKind => "BkGamCooldownStreamed";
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
            var copy = new BkGamCooldownStreamed();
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
            w.Write("kind", "BkGamCooldownStreamed");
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

    /// <summary>Cooldown · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamCooldownShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkGamCooldownShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCooldownShared();
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCooldownShared");
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Cooldown · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamCooldownDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkGamCooldownDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCooldownDeterministic();
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCooldownDeterministic");
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Cooldown · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamCooldownIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkGamCooldownIncremental";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCooldownIncremental();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCooldownIncremental");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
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

    /// <summary>Cooldown · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamCooldownVerified : BrickComponent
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

        public override string ComponentKind => "BkGamCooldownVerified";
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
            var copy = new BkGamCooldownVerified();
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
            w.Write("kind", "BkGamCooldownVerified");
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

    /// <summary>Buff · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamBuffCompact : BrickComponent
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

        public override string ComponentKind => "BkGamBuffCompact";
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
            var copy = new BkGamBuffCompact();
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
            w.Write("kind", "BkGamBuffCompact");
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

    /// <summary>Buff · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamBuffFast : BrickComponent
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

        public override string ComponentKind => "BkGamBuffFast";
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
            var copy = new BkGamBuffFast();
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
            w.Write("kind", "BkGamBuffFast");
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

    /// <summary>Buff · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamBuffPooled : BrickComponent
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

        public override string ComponentKind => "BkGamBuffPooled";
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
            var copy = new BkGamBuffPooled();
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
            w.Write("kind", "BkGamBuffPooled");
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

    /// <summary>Buff · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamBuffBatched : BrickComponent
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

        public override string ComponentKind => "BkGamBuffBatched";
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
            var copy = new BkGamBuffBatched();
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
            w.Write("kind", "BkGamBuffBatched");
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

    /// <summary>Buff · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamBuffCached : BrickComponent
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

        public override string ComponentKind => "BkGamBuffCached";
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
            var copy = new BkGamBuffCached();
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
            w.Write("kind", "BkGamBuffCached");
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

    /// <summary>Buff · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamBuffStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkGamBuffStreamed";
        public override BrickCost EstimateCost() => new BrickCost(103, 88, 24);

        public override void ResetToDefault()
        {
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamBuffStreamed();
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamBuffStreamed");
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Buff · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamBuffShared : BrickComponent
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

        public override string ComponentKind => "BkGamBuffShared";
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
            var copy = new BkGamBuffShared();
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
            w.Write("kind", "BkGamBuffShared");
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

    /// <summary>Buff · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamBuffDeterministic : BrickComponent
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

        public override string ComponentKind => "BkGamBuffDeterministic";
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
            var copy = new BkGamBuffDeterministic();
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
            w.Write("kind", "BkGamBuffDeterministic");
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

    /// <summary>Buff · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamBuffIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkGamBuffIncremental";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamBuffIncremental();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamBuffIncremental");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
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

    /// <summary>Buff · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamBuffVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkGamBuffVerified";
        public override BrickCost EstimateCost() => new BrickCost(122, 80, 24);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamBuffVerified();
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamBuffVerified");
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Duration.GetHashCode();
            h = h * 31 + Chance.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Cooldown.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Loot · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamLootCompact : BrickComponent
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

        public override string ComponentKind => "BkGamLootCompact";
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
            var copy = new BkGamLootCompact();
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
            w.Write("kind", "BkGamLootCompact");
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

    /// <summary>Loot · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamLootFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkGamLootFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamLootFast();
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamLootFast");
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Loot · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamLootPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkGamLootPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamLootPooled();
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamLootPooled");
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Loot · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamLootBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkGamLootBatched";
        public override BrickCost EstimateCost() => new BrickCost(61, 88, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamLootBatched();
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamLootBatched");
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Loot · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamLootCached : BrickComponent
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

        public override string ComponentKind => "BkGamLootCached";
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
            var copy = new BkGamLootCached();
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
            w.Write("kind", "BkGamLootCached");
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

    /// <summary>Loot · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamLootStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkGamLootStreamed";
        public override BrickCost EstimateCost() => new BrickCost(103, 88, 24);

        public override void ResetToDefault()
        {
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamLootStreamed();
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamLootStreamed");
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Loot · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamLootShared : BrickComponent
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

        public override string ComponentKind => "BkGamLootShared";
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
            var copy = new BkGamLootShared();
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
            w.Write("kind", "BkGamLootShared");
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

    /// <summary>Loot · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamLootDeterministic : BrickComponent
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

        public override string ComponentKind => "BkGamLootDeterministic";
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
            var copy = new BkGamLootDeterministic();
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
            w.Write("kind", "BkGamLootDeterministic");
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

    /// <summary>Loot · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamLootIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkGamLootIncremental";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamLootIncremental();
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamLootIncremental");
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Loot · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamLootVerified : BrickComponent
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

        public override string ComponentKind => "BkGamLootVerified";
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
            var copy = new BkGamLootVerified();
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
            w.Write("kind", "BkGamLootVerified");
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

    /// <summary>Dialogue · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamDialogueCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkGamDialogueCompact";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamDialogueCompact();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamDialogueCompact");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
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

    /// <summary>Dialogue · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamDialogueFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkGamDialogueFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamDialogueFast();
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamDialogueFast");
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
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
            if (Cooldown < 0f || Cooldown > 86400f) { reason = "Cooldown 越界"; return false; }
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

    /// <summary>Dialogue · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamDialoguePooled : BrickComponent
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

        public override string ComponentKind => "BkGamDialoguePooled";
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
            var copy = new BkGamDialoguePooled();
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
            w.Write("kind", "BkGamDialoguePooled");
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

    /// <summary>Dialogue · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamDialogueBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkGamDialogueBatched";
        public override BrickCost EstimateCost() => new BrickCost(61, 88, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamDialogueBatched();
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamDialogueBatched");
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Dialogue · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamDialogueCached : BrickComponent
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

        public override string ComponentKind => "BkGamDialogueCached";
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
            var copy = new BkGamDialogueCached();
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
            w.Write("kind", "BkGamDialogueCached");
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

    /// <summary>Dialogue · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamDialogueStreamed : BrickComponent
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

        public override string ComponentKind => "BkGamDialogueStreamed";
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
            var copy = new BkGamDialogueStreamed();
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
            w.Write("kind", "BkGamDialogueStreamed");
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

    /// <summary>Dialogue · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamDialogueShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkGamDialogueShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamDialogueShared();
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamDialogueShared");
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Dialogue · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamDialogueDeterministic : BrickComponent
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

        public override string ComponentKind => "BkGamDialogueDeterministic";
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
            var copy = new BkGamDialogueDeterministic();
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
            w.Write("kind", "BkGamDialogueDeterministic");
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

    /// <summary>Dialogue · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamDialogueIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkGamDialogueIncremental";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamDialogueIncremental();
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamDialogueIncremental");
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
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

    /// <summary>Dialogue · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamDialogueVerified : BrickComponent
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

        public override string ComponentKind => "BkGamDialogueVerified";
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
            var copy = new BkGamDialogueVerified();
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
            w.Write("kind", "BkGamDialogueVerified");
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
