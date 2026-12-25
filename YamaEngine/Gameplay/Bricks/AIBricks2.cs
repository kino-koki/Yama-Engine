// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.AI
{
    /// <summary>Goal · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxGoalCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAIxGoalCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxGoalCompact();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxGoalCompact");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Goal · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxGoalFast : BrickComponent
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

        public override string ComponentKind => "BkAIxGoalFast";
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
            var copy = new BkAIxGoalFast();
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
            w.Write("kind", "BkAIxGoalFast");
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

    /// <summary>Goal · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxGoalPooled : BrickComponent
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

        public override string ComponentKind => "BkAIxGoalPooled";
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
            var copy = new BkAIxGoalPooled();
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
            w.Write("kind", "BkAIxGoalPooled");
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

    /// <summary>Goal · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxGoalBatched : BrickComponent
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

        public override string ComponentKind => "BkAIxGoalBatched";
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
            var copy = new BkAIxGoalBatched();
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
            w.Write("kind", "BkAIxGoalBatched");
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

    /// <summary>Goal · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxGoalCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAIxGoalCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxGoalCached();
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxGoalCached");
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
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

    /// <summary>Goal · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxGoalStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAIxGoalStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxGoalStreamed();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxGoalStreamed");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Goal · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxGoalShared : BrickComponent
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

        public override string ComponentKind => "BkAIxGoalShared";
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
            var copy = new BkAIxGoalShared();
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
            w.Write("kind", "BkAIxGoalShared");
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

    /// <summary>Goal · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxGoalDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAIxGoalDeterministic";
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
            var copy = new BkAIxGoalDeterministic();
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
            w.Write("kind", "BkAIxGoalDeterministic");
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

    /// <summary>Goal · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxGoalIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAIxGoalIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxGoalIncremental();
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxGoalIncremental");
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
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

    /// <summary>Goal · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxGoalVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAIxGoalVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxGoalVerified();
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxGoalVerified");
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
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
            h = h * 31 + Weight.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Memory.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Planner · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxPlannerCompact : BrickComponent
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

        public override string ComponentKind => "BkAIxPlannerCompact";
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
            var copy = new BkAIxPlannerCompact();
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
            w.Write("kind", "BkAIxPlannerCompact");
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

    /// <summary>Planner · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxPlannerFast : BrickComponent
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

        public override string ComponentKind => "BkAIxPlannerFast";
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
            var copy = new BkAIxPlannerFast();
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
            w.Write("kind", "BkAIxPlannerFast");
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

    /// <summary>Planner · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxPlannerPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAIxPlannerPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxPlannerPooled();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxPlannerPooled");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Planner · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxPlannerBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAIxPlannerBatched";
        public override BrickCost EstimateCost() => new BrickCost(67, 88, 0);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxPlannerBatched();
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxPlannerBatched");
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Planner · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxPlannerCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAIxPlannerCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxPlannerCached();
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxPlannerCached");
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Planner · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxPlannerStreamed : BrickComponent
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

        public override string ComponentKind => "BkAIxPlannerStreamed";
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
            var copy = new BkAIxPlannerStreamed();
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
            w.Write("kind", "BkAIxPlannerStreamed");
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

    /// <summary>Planner · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxPlannerShared : BrickComponent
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

        public override string ComponentKind => "BkAIxPlannerShared";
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
            var copy = new BkAIxPlannerShared();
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
            w.Write("kind", "BkAIxPlannerShared");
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

    /// <summary>Planner · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxPlannerDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAIxPlannerDeterministic";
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
            var copy = new BkAIxPlannerDeterministic();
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
            w.Write("kind", "BkAIxPlannerDeterministic");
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

    /// <summary>Planner · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxPlannerIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAIxPlannerIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxPlannerIncremental();
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxPlannerIncremental");
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Planner · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxPlannerVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAIxPlannerVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxPlannerVerified();
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxPlannerVerified");
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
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
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + Confidence.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Blackboard · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxBlackboardCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAIxBlackboardCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxBlackboardCompact();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxBlackboardCompact");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Blackboard · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxBlackboardFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAIxBlackboardFast";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxBlackboardFast();
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxBlackboardFast");
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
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
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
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

    /// <summary>Blackboard · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxBlackboardPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAIxBlackboardPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxBlackboardPooled();
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxBlackboardPooled");
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Blackboard · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxBlackboardBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAIxBlackboardBatched";
        public override BrickCost EstimateCost() => new BrickCost(67, 88, 0);

        public override void ResetToDefault()
        {
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxBlackboardBatched();
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxBlackboardBatched");
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Blackboard · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxBlackboardCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAIxBlackboardCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxBlackboardCached();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxBlackboardCached");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Blackboard · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxBlackboardStreamed : BrickComponent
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

        public override string ComponentKind => "BkAIxBlackboardStreamed";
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
            var copy = new BkAIxBlackboardStreamed();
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
            w.Write("kind", "BkAIxBlackboardStreamed");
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

    /// <summary>Blackboard · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxBlackboardShared : BrickComponent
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

        public override string ComponentKind => "BkAIxBlackboardShared";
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
            var copy = new BkAIxBlackboardShared();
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
            w.Write("kind", "BkAIxBlackboardShared");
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

    /// <summary>Blackboard · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxBlackboardDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAIxBlackboardDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(86, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxBlackboardDeterministic();
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxBlackboardDeterministic");
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Blackboard · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxBlackboardIncremental : BrickComponent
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

        public override string ComponentKind => "BkAIxBlackboardIncremental";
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
            var copy = new BkAIxBlackboardIncremental();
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
            w.Write("kind", "BkAIxBlackboardIncremental");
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

    /// <summary>Blackboard · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxBlackboardVerified : BrickComponent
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

        public override string ComponentKind => "BkAIxBlackboardVerified";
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
            var copy = new BkAIxBlackboardVerified();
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
            w.Write("kind", "BkAIxBlackboardVerified");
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

    /// <summary>Selector · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxSelectorCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAIxSelectorCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxSelectorCompact();
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxSelectorCompact");
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Selector · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxSelectorFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAIxSelectorFast";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxSelectorFast();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxSelectorFast");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Selector · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxSelectorPooled : BrickComponent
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

        public override string ComponentKind => "BkAIxSelectorPooled";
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
            var copy = new BkAIxSelectorPooled();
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
            w.Write("kind", "BkAIxSelectorPooled");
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

    /// <summary>Selector · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxSelectorBatched : BrickComponent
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

        public override string ComponentKind => "BkAIxSelectorBatched";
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
            var copy = new BkAIxSelectorBatched();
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
            w.Write("kind", "BkAIxSelectorBatched");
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

    /// <summary>Selector · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxSelectorCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAIxSelectorCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxSelectorCached();
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxSelectorCached");
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Selector · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxSelectorStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAIxSelectorStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxSelectorStreamed();
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxSelectorStreamed");
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Selector · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxSelectorShared : BrickComponent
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

        public override string ComponentKind => "BkAIxSelectorShared";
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
            var copy = new BkAIxSelectorShared();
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
            w.Write("kind", "BkAIxSelectorShared");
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

    /// <summary>Selector · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxSelectorDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAIxSelectorDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(86, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxSelectorDeterministic();
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxSelectorDeterministic");
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Selector · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxSelectorIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAIxSelectorIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxSelectorIncremental();
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxSelectorIncremental");
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Selector · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxSelectorVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAIxSelectorVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxSelectorVerified();
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxSelectorVerified");
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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
            h = h * 31 + Memory.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + Confidence.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
