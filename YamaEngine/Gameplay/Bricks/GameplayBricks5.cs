// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Gameplay
{
    /// <summary>Camera · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamCameraCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkGamCameraCompact";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCameraCompact();
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCameraCompact");
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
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

    /// <summary>Camera · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamCameraFast : BrickComponent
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

        public override string ComponentKind => "BkGamCameraFast";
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
            var copy = new BkGamCameraFast();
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
            w.Write("kind", "BkGamCameraFast");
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

    /// <summary>Camera · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamCameraPooled : BrickComponent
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

        public override string ComponentKind => "BkGamCameraPooled";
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
            var copy = new BkGamCameraPooled();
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
            w.Write("kind", "BkGamCameraPooled");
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

    /// <summary>Camera · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamCameraBatched : BrickComponent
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

        public override string ComponentKind => "BkGamCameraBatched";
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
            var copy = new BkGamCameraBatched();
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
            w.Write("kind", "BkGamCameraBatched");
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

    /// <summary>Camera · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamCameraCached : BrickComponent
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

        public override string ComponentKind => "BkGamCameraCached";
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
            var copy = new BkGamCameraCached();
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
            w.Write("kind", "BkGamCameraCached");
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

    /// <summary>Camera · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamCameraStreamed : BrickComponent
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

        public override string ComponentKind => "BkGamCameraStreamed";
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
            var copy = new BkGamCameraStreamed();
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
            w.Write("kind", "BkGamCameraStreamed");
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

    /// <summary>Camera · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamCameraShared : BrickComponent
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

        public override string ComponentKind => "BkGamCameraShared";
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
            var copy = new BkGamCameraShared();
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
            w.Write("kind", "BkGamCameraShared");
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

    /// <summary>Camera · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamCameraDeterministic : BrickComponent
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

        public override string ComponentKind => "BkGamCameraDeterministic";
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
            var copy = new BkGamCameraDeterministic();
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
            w.Write("kind", "BkGamCameraDeterministic");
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

    /// <summary>Camera · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamCameraIncremental : BrickComponent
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

        public override string ComponentKind => "BkGamCameraIncremental";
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
            var copy = new BkGamCameraIncremental();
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
            w.Write("kind", "BkGamCameraIncremental");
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

    /// <summary>Camera · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamCameraVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkGamCameraVerified";
        public override BrickCost EstimateCost() => new BrickCost(122, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamCameraVerified();
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamCameraVerified");
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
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
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Capacity.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Duration.GetHashCode();
            h = h * 31 + Chance.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Rule · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamRuleCompact : BrickComponent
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

        public override string ComponentKind => "BkGamRuleCompact";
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
            var copy = new BkGamRuleCompact();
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
            w.Write("kind", "BkGamRuleCompact");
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

    /// <summary>Rule · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamRuleFast : BrickComponent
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

        public override string ComponentKind => "BkGamRuleFast";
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
            var copy = new BkGamRuleFast();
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
            w.Write("kind", "BkGamRuleFast");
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

    /// <summary>Rule · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamRulePooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkGamRulePooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamRulePooled();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamRulePooled");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Rule · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamRuleBatched : BrickComponent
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

        public override string ComponentKind => "BkGamRuleBatched";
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
            var copy = new BkGamRuleBatched();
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
            w.Write("kind", "BkGamRuleBatched");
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

    /// <summary>Rule · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamRuleCached : BrickComponent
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

        public override string ComponentKind => "BkGamRuleCached";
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
            var copy = new BkGamRuleCached();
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
            w.Write("kind", "BkGamRuleCached");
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

    /// <summary>Rule · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamRuleStreamed : BrickComponent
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

        public override string ComponentKind => "BkGamRuleStreamed";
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
            var copy = new BkGamRuleStreamed();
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
            w.Write("kind", "BkGamRuleStreamed");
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

    /// <summary>Rule · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamRuleShared : BrickComponent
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

        public override string ComponentKind => "BkGamRuleShared";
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
            var copy = new BkGamRuleShared();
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
            w.Write("kind", "BkGamRuleShared");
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

    /// <summary>Rule · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamRuleDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkGamRuleDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamRuleDeterministic();
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamRuleDeterministic");
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Rule · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamRuleIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkGamRuleIncremental";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 24);

        public override void ResetToDefault()
        {
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamRuleIncremental();
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamRuleIncremental");
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Rule · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamRuleVerified : BrickComponent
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

        public override string ComponentKind => "BkGamRuleVerified";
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
            var copy = new BkGamRuleVerified();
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
            w.Write("kind", "BkGamRuleVerified");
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

    /// <summary>State · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamStateCompact : BrickComponent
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

        public override string ComponentKind => "BkGamStateCompact";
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
            var copy = new BkGamStateCompact();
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
            w.Write("kind", "BkGamStateCompact");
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

    /// <summary>State · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamStateFast : BrickComponent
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

        public override string ComponentKind => "BkGamStateFast";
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
            var copy = new BkGamStateFast();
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
            w.Write("kind", "BkGamStateFast");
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

    /// <summary>State · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamStatePooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkGamStatePooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamStatePooled();
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamStatePooled");
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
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

    /// <summary>State · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamStateBatched : BrickComponent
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

        public override string ComponentKind => "BkGamStateBatched";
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
            var copy = new BkGamStateBatched();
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
            w.Write("kind", "BkGamStateBatched");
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

    /// <summary>State · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamStateCached : BrickComponent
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

        public override string ComponentKind => "BkGamStateCached";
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
            var copy = new BkGamStateCached();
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
            w.Write("kind", "BkGamStateCached");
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

    /// <summary>State · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamStateStreamed : BrickComponent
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

        public override string ComponentKind => "BkGamStateStreamed";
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
            var copy = new BkGamStateStreamed();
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
            w.Write("kind", "BkGamStateStreamed");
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

    /// <summary>State · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamStateShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkGamStateShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Cooldown = 0f;
            Stacks = 1;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamStateShared();
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Cooldown = Cooldown;
            copy.Stacks = Stacks;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamStateShared");
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Cooldown", Cooldown);
            w.Write("Stacks", Stacks);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Cooldown = r.ReadSingle("Cooldown", 0f);
            Stacks = r.ReadInt32("Stacks", 1);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>State · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamStateDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkGamStateDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamStateDeterministic();
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamStateDeterministic");
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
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

    /// <summary>State · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamStateIncremental : BrickComponent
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

        public override string ComponentKind => "BkGamStateIncremental";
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
            var copy = new BkGamStateIncremental();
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
            w.Write("kind", "BkGamStateIncremental");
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

    /// <summary>State · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamStateVerified : BrickComponent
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

        public override string ComponentKind => "BkGamStateVerified";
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
            var copy = new BkGamStateVerified();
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
            w.Write("kind", "BkGamStateVerified");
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

    /// <summary>Event · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkGamEventCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkGamEventCompact";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 0);

        public override void ResetToDefault()
        {
            Stacks = 1;
            Amount = 1f;
            Priority = 0;
            Version = 1;
            Capacity = 16;
            Enabled = true;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamEventCompact();
            copy.Stacks = Stacks;
            copy.Amount = Amount;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamEventCompact");
            w.Write("Stacks", Stacks);
            w.Write("Amount", Amount);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Stacks = r.ReadInt32("Stacks", 1);
            Amount = r.ReadSingle("Amount", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Event · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkGamEventFast : BrickComponent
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

        public override string ComponentKind => "BkGamEventFast";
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
            var copy = new BkGamEventFast();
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
            w.Write("kind", "BkGamEventFast");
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

    /// <summary>Event · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkGamEventPooled : BrickComponent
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

        public override string ComponentKind => "BkGamEventPooled";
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
            var copy = new BkGamEventPooled();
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
            w.Write("kind", "BkGamEventPooled");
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

    /// <summary>Event · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkGamEventBatched : BrickComponent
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

        public override string ComponentKind => "BkGamEventBatched";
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
            var copy = new BkGamEventBatched();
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
            w.Write("kind", "BkGamEventBatched");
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

    /// <summary>Event · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkGamEventCached : BrickComponent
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

        public override string ComponentKind => "BkGamEventCached";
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
            var copy = new BkGamEventCached();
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
            w.Write("kind", "BkGamEventCached");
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

    /// <summary>Event · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkGamEventStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkGamEventStreamed";
        public override BrickCost EstimateCost() => new BrickCost(103, 88, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamEventStreamed();
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamEventStreamed");
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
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

    /// <summary>Event · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkGamEventShared : BrickComponent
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

        public override string ComponentKind => "BkGamEventShared";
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
            var copy = new BkGamEventShared();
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
            w.Write("kind", "BkGamEventShared");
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

    /// <summary>Event · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkGamEventDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkGamEventDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Capacity = 16;
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamEventDeterministic();
            copy.Version = Version;
            copy.Capacity = Capacity;
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamEventDeterministic");
            w.Write("Version", Version);
            w.Write("Capacity", Capacity);
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Capacity = r.ReadInt32("Capacity", 16);
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Capacity < 1 || Capacity > 1048576) { reason = "Capacity 越界"; return false; }
            if (Duration < 0f || Duration > 86400f) { reason = "Duration 越界"; return false; }
            if (Chance < 0f || Chance > 1f) { reason = "Chance 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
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

    /// <summary>Event · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkGamEventIncremental : BrickComponent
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

        public override string ComponentKind => "BkGamEventIncremental";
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
            var copy = new BkGamEventIncremental();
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
            w.Write("kind", "BkGamEventIncremental");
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

    /// <summary>Event · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkGamEventVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkGamEventVerified";
        public override BrickCost EstimateCost() => new BrickCost(122, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Duration = 1f;
            Chance = 1f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkGamEventVerified();
            copy.Enabled = Enabled;
            copy.Duration = Duration;
            copy.Chance = Chance;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkGamEventVerified");
            w.Write("Enabled", Enabled);
            w.Write("Duration", Duration);
            w.Write("Chance", Chance);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Duration = r.ReadSingle("Duration", 1f);
            Chance = r.ReadSingle("Chance", 1f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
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
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Duration.GetHashCode();
            h = h * 31 + Chance.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
