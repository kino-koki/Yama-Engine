// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.AI
{
    /// <summary>Behavior · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxBehaviorCompact : BrickComponent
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

        public override string ComponentKind => "BkAIxBehaviorCompact";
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
            var copy = new BkAIxBehaviorCompact();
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
            w.Write("kind", "BkAIxBehaviorCompact");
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

    /// <summary>Behavior · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxBehaviorFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAIxBehaviorFast";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxBehaviorFast();
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxBehaviorFast");
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Behavior · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxBehaviorPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAIxBehaviorPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxBehaviorPooled();
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxBehaviorPooled");
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Behavior · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxBehaviorBatched : BrickComponent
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

        public override string ComponentKind => "BkAIxBehaviorBatched";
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
            var copy = new BkAIxBehaviorBatched();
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
            w.Write("kind", "BkAIxBehaviorBatched");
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

    /// <summary>Behavior · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxBehaviorCached : BrickComponent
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

        public override string ComponentKind => "BkAIxBehaviorCached";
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
            var copy = new BkAIxBehaviorCached();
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
            w.Write("kind", "BkAIxBehaviorCached");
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

    /// <summary>Behavior · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxBehaviorStreamed : BrickComponent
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

        public override string ComponentKind => "BkAIxBehaviorStreamed";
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
            var copy = new BkAIxBehaviorStreamed();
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
            w.Write("kind", "BkAIxBehaviorStreamed");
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

    /// <summary>Behavior · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxBehaviorShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAIxBehaviorShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxBehaviorShared();
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxBehaviorShared");
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Behavior · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxBehaviorDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAIxBehaviorDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(86, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxBehaviorDeterministic();
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxBehaviorDeterministic");
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Behavior · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxBehaviorIncremental : BrickComponent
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

        public override string ComponentKind => "BkAIxBehaviorIncremental";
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
            var copy = new BkAIxBehaviorIncremental();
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
            w.Write("kind", "BkAIxBehaviorIncremental");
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

    /// <summary>Behavior · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxBehaviorVerified : BrickComponent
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

        public override string ComponentKind => "BkAIxBehaviorVerified";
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
            var copy = new BkAIxBehaviorVerified();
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
            w.Write("kind", "BkAIxBehaviorVerified");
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

    /// <summary>Navigator · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxNavigatorCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAIxNavigatorCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxNavigatorCompact();
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxNavigatorCompact");
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Navigator · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxNavigatorFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAIxNavigatorFast";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxNavigatorFast();
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxNavigatorFast");
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Navigator · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxNavigatorPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAIxNavigatorPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxNavigatorPooled();
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxNavigatorPooled");
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Navigator · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxNavigatorBatched : BrickComponent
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

        public override string ComponentKind => "BkAIxNavigatorBatched";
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
            var copy = new BkAIxNavigatorBatched();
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
            w.Write("kind", "BkAIxNavigatorBatched");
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

    /// <summary>Navigator · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxNavigatorCached : BrickComponent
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

        public override string ComponentKind => "BkAIxNavigatorCached";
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
            var copy = new BkAIxNavigatorCached();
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
            w.Write("kind", "BkAIxNavigatorCached");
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

    /// <summary>Navigator · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxNavigatorStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAIxNavigatorStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxNavigatorStreamed();
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxNavigatorStreamed");
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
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
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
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

    /// <summary>Navigator · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxNavigatorShared : BrickComponent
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

        public override string ComponentKind => "BkAIxNavigatorShared";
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
            var copy = new BkAIxNavigatorShared();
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
            w.Write("kind", "BkAIxNavigatorShared");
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

    /// <summary>Navigator · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxNavigatorDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAIxNavigatorDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(86, 80, 24);

        public override void ResetToDefault()
        {
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxNavigatorDeterministic();
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxNavigatorDeterministic");
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Navigator · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxNavigatorIncremental : BrickComponent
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

        public override string ComponentKind => "BkAIxNavigatorIncremental";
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
            var copy = new BkAIxNavigatorIncremental();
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
            w.Write("kind", "BkAIxNavigatorIncremental");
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

    /// <summary>Navigator · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxNavigatorVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAIxNavigatorVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxNavigatorVerified();
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxNavigatorVerified");
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Interval.GetHashCode();
            h = h * 31 + Cooldown.GetHashCode();
            h = h * 31 + Weight.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Memory.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Perception · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxPerceptionCompact : BrickComponent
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

        public override string ComponentKind => "BkAIxPerceptionCompact";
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
            var copy = new BkAIxPerceptionCompact();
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
            w.Write("kind", "BkAIxPerceptionCompact");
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

    /// <summary>Perception · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxPerceptionFast : BrickComponent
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

        public override string ComponentKind => "BkAIxPerceptionFast";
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
            var copy = new BkAIxPerceptionFast();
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
            w.Write("kind", "BkAIxPerceptionFast");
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

    /// <summary>Perception · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxPerceptionPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAIxPerceptionPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxPerceptionPooled();
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxPerceptionPooled");
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Perception · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxPerceptionBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAIxPerceptionBatched";
        public override BrickCost EstimateCost() => new BrickCost(67, 88, 0);

        public override void ResetToDefault()
        {
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxPerceptionBatched();
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxPerceptionBatched");
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Perception · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxPerceptionCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAIxPerceptionCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxPerceptionCached();
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxPerceptionCached");
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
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

    /// <summary>Perception · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxPerceptionStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAIxPerceptionStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxPerceptionStreamed();
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxPerceptionStreamed");
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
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

    /// <summary>Perception · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxPerceptionShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAIxPerceptionShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxPerceptionShared();
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxPerceptionShared");
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Perception · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxPerceptionDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAIxPerceptionDeterministic";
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
            var copy = new BkAIxPerceptionDeterministic();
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
            w.Write("kind", "BkAIxPerceptionDeterministic");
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

    /// <summary>Perception · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxPerceptionIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAIxPerceptionIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxPerceptionIncremental();
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxPerceptionIncremental");
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Perception · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxPerceptionVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAIxPerceptionVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxPerceptionVerified();
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxPerceptionVerified");
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Confidence.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Interval.GetHashCode();
            h = h * 31 + Cooldown.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Memory · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxMemoryCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAIxMemoryCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxMemoryCompact();
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxMemoryCompact");
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Memory · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxMemoryFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAIxMemoryFast";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxMemoryFast();
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxMemoryFast");
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Memory · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxMemoryPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAIxMemoryPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxMemoryPooled();
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxMemoryPooled");
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Cooldown < 0f || Cooldown > 600f) { reason = "Cooldown 越界"; return false; }
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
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

    /// <summary>Memory · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxMemoryBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAIxMemoryBatched";
        public override BrickCost EstimateCost() => new BrickCost(67, 88, 0);

        public override void ResetToDefault()
        {
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxMemoryBatched();
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxMemoryBatched");
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Memory · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxMemoryCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAIxMemoryCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxMemoryCached();
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxMemoryCached");
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Memory · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxMemoryStreamed : BrickComponent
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

        public override string ComponentKind => "BkAIxMemoryStreamed";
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
            var copy = new BkAIxMemoryStreamed();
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
            w.Write("kind", "BkAIxMemoryStreamed");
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

    /// <summary>Memory · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxMemoryShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAIxMemoryShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxMemoryShared();
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxMemoryShared");
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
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

    /// <summary>Memory · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxMemoryDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAIxMemoryDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(86, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxMemoryDeterministic();
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxMemoryDeterministic");
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Memory · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxMemoryIncremental : BrickComponent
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

        public override string ComponentKind => "BkAIxMemoryIncremental";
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
            var copy = new BkAIxMemoryIncremental();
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
            w.Write("kind", "BkAIxMemoryIncremental");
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

    /// <summary>Memory · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxMemoryVerified : BrickComponent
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

        public override string ComponentKind => "BkAIxMemoryVerified";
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
            var copy = new BkAIxMemoryVerified();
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
            w.Write("kind", "BkAIxMemoryVerified");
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

}
