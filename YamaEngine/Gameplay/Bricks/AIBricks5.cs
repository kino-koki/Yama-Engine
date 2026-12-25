// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.AI
{
    /// <summary>Schedule · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxScheduleCompact : BrickComponent
    {
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAIxScheduleCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxScheduleCompact();
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxScheduleCompact");
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Schedule · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxScheduleFast : BrickComponent
    {
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAIxScheduleFast";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxScheduleFast();
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxScheduleFast");
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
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

    /// <summary>Schedule · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxSchedulePooled : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAIxSchedulePooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxSchedulePooled();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxSchedulePooled");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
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

    /// <summary>Schedule · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxScheduleBatched : BrickComponent
    {
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAIxScheduleBatched";
        public override BrickCost EstimateCost() => new BrickCost(67, 88, 0);

        public override void ResetToDefault()
        {
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxScheduleBatched();
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxScheduleBatched");
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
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

    /// <summary>Schedule · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxScheduleCached : BrickComponent
    {
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>置信度（单位 -，范围 0f..1f）。</summary>
        public float Confidence = 0.5f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAIxScheduleCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxScheduleCached();
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxScheduleCached");
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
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

    /// <summary>Schedule · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxScheduleStreamed : BrickComponent
    {
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAIxScheduleStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxScheduleStreamed();
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxScheduleStreamed");
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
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

    /// <summary>Schedule · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxScheduleShared : BrickComponent
    {
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAIxScheduleShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxScheduleShared();
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxScheduleShared");
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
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

    /// <summary>Schedule · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxScheduleDeterministic : BrickComponent
    {
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAIxScheduleDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(86, 80, 24);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxScheduleDeterministic();
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxScheduleDeterministic");
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Schedule · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxScheduleIncremental : BrickComponent
    {
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>置信度（单位 -，范围 0f..1f）。</summary>
        public float Confidence = 0.5f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAIxScheduleIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxScheduleIncremental();
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxScheduleIncremental");
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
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

    /// <summary>Schedule · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxScheduleVerified : BrickComponent
    {
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAIxScheduleVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxScheduleVerified();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxScheduleVerified");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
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
            h = h * 31 + Interval.GetHashCode();
            h = h * 31 + Cooldown.GetHashCode();
            h = h * 31 + Weight.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Territory · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxTerritoryCompact : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>置信度（单位 -，范围 0f..1f）。</summary>
        public float Confidence = 0.5f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAIxTerritoryCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxTerritoryCompact();
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxTerritoryCompact");
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Territory · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxTerritoryFast : BrickComponent
    {
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAIxTerritoryFast";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxTerritoryFast();
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxTerritoryFast");
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Territory · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxTerritoryPooled : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>置信度（单位 -，范围 0f..1f）。</summary>
        public float Confidence = 0.5f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAIxTerritoryPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxTerritoryPooled();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxTerritoryPooled");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Territory · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxTerritoryBatched : BrickComponent
    {
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAIxTerritoryBatched";
        public override BrickCost EstimateCost() => new BrickCost(67, 88, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxTerritoryBatched();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxTerritoryBatched");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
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

    /// <summary>Territory · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxTerritoryCached : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>置信度（单位 -，范围 0f..1f）。</summary>
        public float Confidence = 0.5f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAIxTerritoryCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxTerritoryCached();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxTerritoryCached");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Territory · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxTerritoryStreamed : BrickComponent
    {
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAIxTerritoryStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxTerritoryStreamed();
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxTerritoryStreamed");
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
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

    /// <summary>Territory · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxTerritoryShared : BrickComponent
    {
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>置信度（单位 -，范围 0f..1f）。</summary>
        public float Confidence = 0.5f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAIxTerritoryShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxTerritoryShared();
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxTerritoryShared");
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Territory · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxTerritoryDeterministic : BrickComponent
    {
        /// <summary>置信度（单位 -，范围 0f..1f）。</summary>
        public float Confidence = 0.5f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAIxTerritoryDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(86, 80, 24);

        public override void ResetToDefault()
        {
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxTerritoryDeterministic();
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxTerritoryDeterministic");
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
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

    /// <summary>Territory · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxTerritoryIncremental : BrickComponent
    {
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>置信度（单位 -，范围 0f..1f）。</summary>
        public float Confidence = 0.5f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAIxTerritoryIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxTerritoryIncremental();
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxTerritoryIncremental");
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Territory · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxTerritoryVerified : BrickComponent
    {
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>置信度（单位 -，范围 0f..1f）。</summary>
        public float Confidence = 0.5f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAIxTerritoryVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxTerritoryVerified();
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxTerritoryVerified");
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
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
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + Confidence.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Interval.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Attention · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxAttentionCompact : BrickComponent
    {
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>置信度（单位 -，范围 0f..1f）。</summary>
        public float Confidence = 0.5f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAIxAttentionCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxAttentionCompact();
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxAttentionCompact");
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Attention · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxAttentionFast : BrickComponent
    {
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAIxAttentionFast";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxAttentionFast();
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxAttentionFast");
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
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

    /// <summary>Attention · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxAttentionPooled : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>置信度（单位 -，范围 0f..1f）。</summary>
        public float Confidence = 0.5f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAIxAttentionPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxAttentionPooled();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxAttentionPooled");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Attention · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxAttentionBatched : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAIxAttentionBatched";
        public override BrickCost EstimateCost() => new BrickCost(67, 88, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxAttentionBatched();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxAttentionBatched");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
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

    /// <summary>Attention · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxAttentionCached : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAIxAttentionCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxAttentionCached();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxAttentionCached");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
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

    /// <summary>Attention · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxAttentionStreamed : BrickComponent
    {
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAIxAttentionStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxAttentionStreamed();
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxAttentionStreamed");
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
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

    /// <summary>Attention · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxAttentionShared : BrickComponent
    {
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAIxAttentionShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxAttentionShared();
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxAttentionShared");
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Attention · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxAttentionDeterministic : BrickComponent
    {
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAIxAttentionDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(86, 80, 24);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxAttentionDeterministic();
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxAttentionDeterministic");
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Attention · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxAttentionIncremental : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>置信度（单位 -，范围 0f..1f）。</summary>
        public float Confidence = 0.5f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAIxAttentionIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxAttentionIncremental();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxAttentionIncremental");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Attention · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxAttentionVerified : BrickComponent
    {
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAIxAttentionVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxAttentionVerified();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxAttentionVerified");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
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
            h = h * 31 + Interval.GetHashCode();
            h = h * 31 + Cooldown.GetHashCode();
            h = h * 31 + Weight.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Intent · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxIntentCompact : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>置信度（单位 -，范围 0f..1f）。</summary>
        public float Confidence = 0.5f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAIxIntentCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxIntentCompact();
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxIntentCompact");
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Intent · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxIntentFast : BrickComponent
    {
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>置信度（单位 -，范围 0f..1f）。</summary>
        public float Confidence = 0.5f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAIxIntentFast";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxIntentFast();
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxIntentFast");
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Intent · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxIntentPooled : BrickComponent
    {
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>置信度（单位 -，范围 0f..1f）。</summary>
        public float Confidence = 0.5f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAIxIntentPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxIntentPooled();
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxIntentPooled");
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Intent · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxIntentBatched : BrickComponent
    {
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAIxIntentBatched";
        public override BrickCost EstimateCost() => new BrickCost(67, 88, 0);

        public override void ResetToDefault()
        {
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxIntentBatched();
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxIntentBatched");
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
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

    /// <summary>Intent · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxIntentCached : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>置信度（单位 -，范围 0f..1f）。</summary>
        public float Confidence = 0.5f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAIxIntentCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxIntentCached();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxIntentCached");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Intent · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxIntentStreamed : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAIxIntentStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxIntentStreamed();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxIntentStreamed");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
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

    /// <summary>Intent · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxIntentShared : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAIxIntentShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxIntentShared();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxIntentShared");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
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

    /// <summary>Intent · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxIntentDeterministic : BrickComponent
    {
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAIxIntentDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(86, 80, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxIntentDeterministic();
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxIntentDeterministic");
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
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

    /// <summary>Intent · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxIntentIncremental : BrickComponent
    {
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>记忆条目上限（单位 count，范围 1..65535）。</summary>
        public int Memory = 64;
        /// <summary>参与决策（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>感知半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 20f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAIxIntentIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxIntentIncremental();
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxIntentIncremental");
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Intent · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxIntentVerified : BrickComponent
    {
        /// <summary>触发阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>确定性随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>思考间隔（单位 s，范围 0.01f..60f）。</summary>
        public float Interval = 0.25f;
        /// <summary>冷却时间（单位 s，范围 0f..600f）。</summary>
        public float Cooldown = 1f;
        /// <summary>决策权重（单位 -，范围 0f..100f）。</summary>
        public float Weight = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAIxIntentVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxIntentVerified();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxIntentVerified");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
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
            h = h * 31 + Interval.GetHashCode();
            h = h * 31 + Cooldown.GetHashCode();
            h = h * 31 + Weight.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
