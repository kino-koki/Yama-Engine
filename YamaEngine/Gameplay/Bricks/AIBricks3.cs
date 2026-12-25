// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.AI
{
    /// <summary>Sequence · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxSequenceCompact : BrickComponent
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

        public override string ComponentKind => "BkAIxSequenceCompact";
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
            var copy = new BkAIxSequenceCompact();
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
            w.Write("kind", "BkAIxSequenceCompact");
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

    /// <summary>Sequence · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxSequenceFast : BrickComponent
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

        public override string ComponentKind => "BkAIxSequenceFast";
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
            var copy = new BkAIxSequenceFast();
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
            w.Write("kind", "BkAIxSequenceFast");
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

    /// <summary>Sequence · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxSequencePooled : BrickComponent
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

        public override string ComponentKind => "BkAIxSequencePooled";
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
            var copy = new BkAIxSequencePooled();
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
            w.Write("kind", "BkAIxSequencePooled");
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

    /// <summary>Sequence · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxSequenceBatched : BrickComponent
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

        public override string ComponentKind => "BkAIxSequenceBatched";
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
            var copy = new BkAIxSequenceBatched();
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
            w.Write("kind", "BkAIxSequenceBatched");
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

    /// <summary>Sequence · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxSequenceCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAIxSequenceCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxSequenceCached();
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxSequenceCached");
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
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

    /// <summary>Sequence · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxSequenceStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAIxSequenceStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxSequenceStreamed();
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxSequenceStreamed");
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Sequence · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxSequenceShared : BrickComponent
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

        public override string ComponentKind => "BkAIxSequenceShared";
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
            var copy = new BkAIxSequenceShared();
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
            w.Write("kind", "BkAIxSequenceShared");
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

    /// <summary>Sequence · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxSequenceDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAIxSequenceDeterministic";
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
            var copy = new BkAIxSequenceDeterministic();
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
            w.Write("kind", "BkAIxSequenceDeterministic");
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

    /// <summary>Sequence · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxSequenceIncremental : BrickComponent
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

        public override string ComponentKind => "BkAIxSequenceIncremental";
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
            var copy = new BkAIxSequenceIncremental();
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
            w.Write("kind", "BkAIxSequenceIncremental");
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

    /// <summary>Sequence · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxSequenceVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAIxSequenceVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxSequenceVerified();
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxSequenceVerified");
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Interval.GetHashCode();
            h = h * 31 + Cooldown.GetHashCode();
            h = h * 31 + Weight.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Decision · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxDecisionCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAIxDecisionCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            Priority = 0;
            Version = 1;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxDecisionCompact();
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxDecisionCompact");
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Decision · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxDecisionFast : BrickComponent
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

        public override string ComponentKind => "BkAIxDecisionFast";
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
            var copy = new BkAIxDecisionFast();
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
            w.Write("kind", "BkAIxDecisionFast");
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

    /// <summary>Decision · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxDecisionPooled : BrickComponent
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

        public override string ComponentKind => "BkAIxDecisionPooled";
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
            var copy = new BkAIxDecisionPooled();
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
            w.Write("kind", "BkAIxDecisionPooled");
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

    /// <summary>Decision · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxDecisionBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAIxDecisionBatched";
        public override BrickCost EstimateCost() => new BrickCost(67, 88, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxDecisionBatched();
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxDecisionBatched");
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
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

    /// <summary>Decision · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxDecisionCached : BrickComponent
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

        public override string ComponentKind => "BkAIxDecisionCached";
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
            var copy = new BkAIxDecisionCached();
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
            w.Write("kind", "BkAIxDecisionCached");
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

    /// <summary>Decision · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxDecisionStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAIxDecisionStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxDecisionStreamed();
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxDecisionStreamed");
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Decision · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxDecisionShared : BrickComponent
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

        public override string ComponentKind => "BkAIxDecisionShared";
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
            var copy = new BkAIxDecisionShared();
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
            w.Write("kind", "BkAIxDecisionShared");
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

    /// <summary>Decision · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxDecisionDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAIxDecisionDeterministic";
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
            var copy = new BkAIxDecisionDeterministic();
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
            w.Write("kind", "BkAIxDecisionDeterministic");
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

    /// <summary>Decision · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxDecisionIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAIxDecisionIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxDecisionIncremental();
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxDecisionIncremental");
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Decision · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxDecisionVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAIxDecisionVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxDecisionVerified();
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxDecisionVerified");
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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
            h = h * 31 + Memory.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + Confidence.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Patrol · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxPatrolCompact : BrickComponent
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

        public override string ComponentKind => "BkAIxPatrolCompact";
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
            var copy = new BkAIxPatrolCompact();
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
            w.Write("kind", "BkAIxPatrolCompact");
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

    /// <summary>Patrol · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxPatrolFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAIxPatrolFast";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxPatrolFast();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxPatrolFast");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Patrol · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxPatrolPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAIxPatrolPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxPatrolPooled();
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxPatrolPooled");
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Patrol · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxPatrolBatched : BrickComponent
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

        public override string ComponentKind => "BkAIxPatrolBatched";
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
            var copy = new BkAIxPatrolBatched();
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
            w.Write("kind", "BkAIxPatrolBatched");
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

    /// <summary>Patrol · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxPatrolCached : BrickComponent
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

        public override string ComponentKind => "BkAIxPatrolCached";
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
            var copy = new BkAIxPatrolCached();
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
            w.Write("kind", "BkAIxPatrolCached");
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

    /// <summary>Patrol · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxPatrolStreamed : BrickComponent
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

        public override string ComponentKind => "BkAIxPatrolStreamed";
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
            var copy = new BkAIxPatrolStreamed();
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
            w.Write("kind", "BkAIxPatrolStreamed");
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

    /// <summary>Patrol · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxPatrolShared : BrickComponent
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

        public override string ComponentKind => "BkAIxPatrolShared";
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
            var copy = new BkAIxPatrolShared();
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
            w.Write("kind", "BkAIxPatrolShared");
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

    /// <summary>Patrol · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxPatrolDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAIxPatrolDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(86, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxPatrolDeterministic();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxPatrolDeterministic");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Confidence < 0f || Confidence > 1f) { reason = "Confidence 越界"; return false; }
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

    /// <summary>Patrol · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxPatrolIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAIxPatrolIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            Interval = 0.25f;
            Cooldown = 1f;
            Weight = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxPatrolIncremental();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.Interval = Interval;
            copy.Cooldown = Cooldown;
            copy.Weight = Weight;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxPatrolIncremental");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("Interval", Interval);
            w.Write("Cooldown", Cooldown);
            w.Write("Weight", Weight);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
            Interval = r.ReadSingle("Interval", 0.25f);
            Cooldown = r.ReadSingle("Cooldown", 1f);
            Weight = r.ReadSingle("Weight", 1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Patrol · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxPatrolVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAIxPatrolVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxPatrolVerified();
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxPatrolVerified");
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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
            h = h * 31 + Weight.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Memory.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Squad · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAIxSquadCompact : BrickComponent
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

        public override string ComponentKind => "BkAIxSquadCompact";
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
            var copy = new BkAIxSquadCompact();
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
            w.Write("kind", "BkAIxSquadCompact");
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

    /// <summary>Squad · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAIxSquadFast : BrickComponent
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

        public override string ComponentKind => "BkAIxSquadFast";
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
            var copy = new BkAIxSquadFast();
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
            w.Write("kind", "BkAIxSquadFast");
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

    /// <summary>Squad · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAIxSquadPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAIxSquadPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxSquadPooled();
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxSquadPooled");
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Squad · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAIxSquadBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAIxSquadBatched";
        public override BrickCost EstimateCost() => new BrickCost(67, 88, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Radius = 20f;
            Confidence = 0.5f;
            Tag = "";
            Threshold = 0.5f;
            Seed = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxSquadBatched();
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Confidence = Confidence;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Seed = Seed;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxSquadBatched");
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Confidence", Confidence);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Seed", Seed);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Confidence = r.ReadSingle("Confidence", 0.5f);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Seed = r.ReadInt32("Seed", 0);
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

    /// <summary>Squad · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAIxSquadCached : BrickComponent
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

        public override string ComponentKind => "BkAIxSquadCached";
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
            var copy = new BkAIxSquadCached();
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
            w.Write("kind", "BkAIxSquadCached");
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

    /// <summary>Squad · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAIxSquadStreamed : BrickComponent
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

        public override string ComponentKind => "BkAIxSquadStreamed";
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
            var copy = new BkAIxSquadStreamed();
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
            w.Write("kind", "BkAIxSquadStreamed");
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

    /// <summary>Squad · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAIxSquadShared : BrickComponent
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

        public override string ComponentKind => "BkAIxSquadShared";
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
            var copy = new BkAIxSquadShared();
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
            w.Write("kind", "BkAIxSquadShared");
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

    /// <summary>Squad · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAIxSquadDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAIxSquadDeterministic";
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
            var copy = new BkAIxSquadDeterministic();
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
            w.Write("kind", "BkAIxSquadDeterministic");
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

    /// <summary>Squad · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAIxSquadIncremental : BrickComponent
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

        public override string ComponentKind => "BkAIxSquadIncremental";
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
            var copy = new BkAIxSquadIncremental();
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
            w.Write("kind", "BkAIxSquadIncremental");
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

    /// <summary>Squad · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAIxSquadVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAIxSquadVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Priority = 0;
            Version = 1;
            Memory = 64;
            Enabled = true;
            Radius = 20f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAIxSquadVerified();
            copy.Weight = Weight;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Memory = Memory;
            copy.Enabled = Enabled;
            copy.Radius = Radius;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAIxSquadVerified");
            w.Write("Weight", Weight);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Memory", Memory);
            w.Write("Enabled", Enabled);
            w.Write("Radius", Radius);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Memory = r.ReadInt32("Memory", 64);
            Enabled = r.ReadBool("Enabled", true);
            Radius = r.ReadSingle("Radius", 20f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 100f) { reason = "Weight 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Memory < 1 || Memory > 65535) { reason = "Memory 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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
            h = h * 31 + Weight.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Memory.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
