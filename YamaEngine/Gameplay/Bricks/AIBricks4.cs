// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.AI
{
    /// <summary>Threat · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxThreatCompact : BrickComponent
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

        public override string ComponentKind => "BkAIxThreatCompact";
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
            var copy = new BkAIxThreatCompact();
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
            w.Write("kind", "BkAIxThreatCompact");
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

    /// <summary>Threat · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxThreatFast : BrickComponent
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

        public override string ComponentKind => "BkAIxThreatFast";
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
            var copy = new BkAIxThreatFast();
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
            w.Write("kind", "BkAIxThreatFast");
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

    /// <summary>Threat · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxThreatPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAIxThreatPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxThreatPooled();
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxThreatPooled");
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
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
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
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

    /// <summary>Threat · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxThreatBatched : BrickComponent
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

        public override string ComponentKind => "BkAIxThreatBatched";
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
            var copy = new BkAIxThreatBatched();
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
            w.Write("kind", "BkAIxThreatBatched");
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

    /// <summary>Threat · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxThreatCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAIxThreatCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxThreatCached();
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxThreatCached");
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Threat · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxThreatStreamed : BrickComponent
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

        public override string ComponentKind => "BkAIxThreatStreamed";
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
            var copy = new BkAIxThreatStreamed();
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
            w.Write("kind", "BkAIxThreatStreamed");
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

    /// <summary>Threat · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxThreatShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAIxThreatShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxThreatShared();
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxThreatShared");
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Threat · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxThreatDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAIxThreatDeterministic";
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
            var copy = new BkAIxThreatDeterministic();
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
            w.Write("kind", "BkAIxThreatDeterministic");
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

    /// <summary>Threat · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxThreatIncremental : BrickComponent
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

        public override string ComponentKind => "BkAIxThreatIncremental";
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
            var copy = new BkAIxThreatIncremental();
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
            w.Write("kind", "BkAIxThreatIncremental");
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

    /// <summary>Threat · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxThreatVerified : BrickComponent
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

        public override string ComponentKind => "BkAIxThreatVerified";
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
            var copy = new BkAIxThreatVerified();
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
            w.Write("kind", "BkAIxThreatVerified");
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

    /// <summary>Utility · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxUtilityCompact : BrickComponent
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

        public override string ComponentKind => "BkAIxUtilityCompact";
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
            var copy = new BkAIxUtilityCompact();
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
            w.Write("kind", "BkAIxUtilityCompact");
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

    /// <summary>Utility · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxUtilityFast : BrickComponent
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

        public override string ComponentKind => "BkAIxUtilityFast";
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
            var copy = new BkAIxUtilityFast();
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
            w.Write("kind", "BkAIxUtilityFast");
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

    /// <summary>Utility · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxUtilityPooled : BrickComponent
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

        public override string ComponentKind => "BkAIxUtilityPooled";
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
            var copy = new BkAIxUtilityPooled();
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
            w.Write("kind", "BkAIxUtilityPooled");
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

    /// <summary>Utility · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxUtilityBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAIxUtilityBatched";
        public override BrickCost EstimateCost() => new BrickCost(67, 88, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxUtilityBatched();
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxUtilityBatched");
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Utility · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxUtilityCached : BrickComponent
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

        public override string ComponentKind => "BkAIxUtilityCached";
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
            var copy = new BkAIxUtilityCached();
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
            w.Write("kind", "BkAIxUtilityCached");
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

    /// <summary>Utility · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxUtilityStreamed : BrickComponent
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

        public override string ComponentKind => "BkAIxUtilityStreamed";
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
            var copy = new BkAIxUtilityStreamed();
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
            w.Write("kind", "BkAIxUtilityStreamed");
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

    /// <summary>Utility · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxUtilityShared : BrickComponent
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

        public override string ComponentKind => "BkAIxUtilityShared";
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
            var copy = new BkAIxUtilityShared();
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
            w.Write("kind", "BkAIxUtilityShared");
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

    /// <summary>Utility · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxUtilityDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAIxUtilityDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(86, 80, 24);

        public override void ResetToDefault()
        {
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxUtilityDeterministic();
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxUtilityDeterministic");
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Utility · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxUtilityIncremental : BrickComponent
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

        public override string ComponentKind => "BkAIxUtilityIncremental";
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
            var copy = new BkAIxUtilityIncremental();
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
            w.Write("kind", "BkAIxUtilityIncremental");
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

    /// <summary>Utility · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxUtilityVerified : BrickComponent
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

        public override string ComponentKind => "BkAIxUtilityVerified";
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
            var copy = new BkAIxUtilityVerified();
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
            w.Write("kind", "BkAIxUtilityVerified");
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

    /// <summary>Learning · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxLearningCompact : BrickComponent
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

        public override string ComponentKind => "BkAIxLearningCompact";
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
            var copy = new BkAIxLearningCompact();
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
            w.Write("kind", "BkAIxLearningCompact");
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

    /// <summary>Learning · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxLearningFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAIxLearningFast";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxLearningFast();
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxLearningFast");
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Learning · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxLearningPooled : BrickComponent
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

        public override string ComponentKind => "BkAIxLearningPooled";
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
            var copy = new BkAIxLearningPooled();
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
            w.Write("kind", "BkAIxLearningPooled");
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

    /// <summary>Learning · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxLearningBatched : BrickComponent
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

        public override string ComponentKind => "BkAIxLearningBatched";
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
            var copy = new BkAIxLearningBatched();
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
            w.Write("kind", "BkAIxLearningBatched");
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

    /// <summary>Learning · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxLearningCached : BrickComponent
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

        public override string ComponentKind => "BkAIxLearningCached";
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
            var copy = new BkAIxLearningCached();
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
            w.Write("kind", "BkAIxLearningCached");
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

    /// <summary>Learning · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxLearningStreamed : BrickComponent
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

        public override string ComponentKind => "BkAIxLearningStreamed";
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
            var copy = new BkAIxLearningStreamed();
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
            w.Write("kind", "BkAIxLearningStreamed");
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

    /// <summary>Learning · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxLearningShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAIxLearningShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxLearningShared();
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxLearningShared");
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Learning · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxLearningDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAIxLearningDeterministic";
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
            var copy = new BkAIxLearningDeterministic();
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
            w.Write("kind", "BkAIxLearningDeterministic");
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

    /// <summary>Learning · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxLearningIncremental : BrickComponent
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

        public override string ComponentKind => "BkAIxLearningIncremental";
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
            var copy = new BkAIxLearningIncremental();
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
            w.Write("kind", "BkAIxLearningIncremental");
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

    /// <summary>Learning · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxLearningVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAIxLearningVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxLearningVerified();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxLearningVerified");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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
            h = h * 31 + Memory.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + Confidence.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Dialogue · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxDialogueCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAIxDialogueCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxDialogueCompact();
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxDialogueCompact");
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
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
            if (Interval < 0.01f || Interval > 60f) { reason = "Interval 越界"; return false; }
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
    public sealed class BkAIxDialogueFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAIxDialogueFast";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxDialogueFast();
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxDialogueFast");
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Dialogue · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxDialoguePooled : BrickComponent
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

        public override string ComponentKind => "BkAIxDialoguePooled";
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
            var copy = new BkAIxDialoguePooled();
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
            w.Write("kind", "BkAIxDialoguePooled");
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

    /// <summary>Dialogue · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxDialogueBatched : BrickComponent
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

        public override string ComponentKind => "BkAIxDialogueBatched";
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
            var copy = new BkAIxDialogueBatched();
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
            w.Write("kind", "BkAIxDialogueBatched");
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

    /// <summary>Dialogue · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxDialogueCached : BrickComponent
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

        public override string ComponentKind => "BkAIxDialogueCached";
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
            var copy = new BkAIxDialogueCached();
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
            w.Write("kind", "BkAIxDialogueCached");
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

    /// <summary>Dialogue · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxDialogueStreamed : BrickComponent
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

        public override string ComponentKind => "BkAIxDialogueStreamed";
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
            var copy = new BkAIxDialogueStreamed();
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
            w.Write("kind", "BkAIxDialogueStreamed");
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

    /// <summary>Dialogue · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxDialogueShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAIxDialogueShared";
        public override BrickCost EstimateCost() => new BrickCost(53, 80, 0);

        public override void ResetToDefault()
        {
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxDialogueShared();
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxDialogueShared");
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Dialogue · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxDialogueDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAIxDialogueDeterministic";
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
            var copy = new BkAIxDialogueDeterministic();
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
            w.Write("kind", "BkAIxDialogueDeterministic");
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

    /// <summary>Dialogue · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxDialogueIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAIxDialogueIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxDialogueIncremental();
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxDialogueIncremental");
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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
    public sealed class BkAIxDialogueVerified : BrickComponent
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

        public override string ComponentKind => "BkAIxDialogueVerified";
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
            var copy = new BkAIxDialogueVerified();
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
            w.Write("kind", "BkAIxDialogueVerified");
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

}
