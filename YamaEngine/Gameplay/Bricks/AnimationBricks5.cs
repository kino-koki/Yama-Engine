// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Animation
{
    /// <summary>Weight · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniWeightCompact : BrickComponent
    {
        /// <summary>播放速度（单位 x，范围 0f..16f）。</summary>
        public float Speed = 1f;
        /// <summary>影响系数（单位 -，范围 0f..1f）。</summary>
        public float Influence = 1f;
        /// <summary>动画层（单位 -，范围 0..64）。</summary>
        public int Layer = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAniWeightCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniWeightCompact();
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniWeightCompact");
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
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

    /// <summary>Weight · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniWeightFast : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAniWeightFast";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniWeightFast();
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniWeightFast");
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Weight · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniWeightPooled : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>播放速度（单位 x，范围 0f..16f）。</summary>
        public float Speed = 1f;
        /// <summary>影响系数（单位 -，范围 0f..1f）。</summary>
        public float Influence = 1f;
        /// <summary>动画层（单位 -，范围 0..64）。</summary>
        public int Layer = 0;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAniWeightPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniWeightPooled();
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniWeightPooled");
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>Weight · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniWeightBatched : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAniWeightBatched";
        public override BrickCost EstimateCost() => new BrickCost(71, 88, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniWeightBatched();
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniWeightBatched");
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Weight · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniWeightCached : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAniWeightCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniWeightCached();
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniWeightCached");
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Weight · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniWeightStreamed : BrickComponent
    {
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>播放速度（单位 x，范围 0f..16f）。</summary>
        public float Speed = 1f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAniWeightStreamed";
        public override BrickCost EstimateCost() => new BrickCost(109, 88, 24);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniWeightStreamed();
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniWeightStreamed");
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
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

    /// <summary>Weight · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniWeightShared : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAniWeightShared";
        public override BrickCost EstimateCost() => new BrickCost(55, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniWeightShared();
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniWeightShared");
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Weight · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniWeightDeterministic : BrickComponent
    {
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>播放速度（单位 x，范围 0f..16f）。</summary>
        public float Speed = 1f;
        /// <summary>影响系数（单位 -，范围 0f..1f）。</summary>
        public float Influence = 1f;
        /// <summary>动画层（单位 -，范围 0..64）。</summary>
        public int Layer = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAniWeightDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniWeightDeterministic();
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniWeightDeterministic");
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>Weight · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniWeightIncremental : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAniWeightIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniWeightIncremental();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniWeightIncremental");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Weight · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniWeightVerified : BrickComponent
    {
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>播放速度（单位 x，范围 0f..16f）。</summary>
        public float Speed = 1f;
        /// <summary>影响系数（单位 -，范围 0f..1f）。</summary>
        public float Influence = 1f;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAniWeightVerified";
        public override BrickCost EstimateCost() => new BrickCost(124, 80, 24);

        public override void ResetToDefault()
        {
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniWeightVerified();
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniWeightVerified");
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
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
            h = h * 31 + Frame.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Blend.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Speed.GetHashCode();
            h = h * 31 + Influence.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Fade · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniFadeCompact : BrickComponent
    {
        /// <summary>动画层（单位 -，范围 0..64）。</summary>
        public int Layer = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAniFadeCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniFadeCompact();
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniFadeCompact");
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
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

    /// <summary>Fade · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniFadeFast : BrickComponent
    {
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAniFadeFast";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniFadeFast();
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniFadeFast");
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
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

    /// <summary>Fade · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniFadePooled : BrickComponent
    {
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAniFadePooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniFadePooled();
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniFadePooled");
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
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

    /// <summary>Fade · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniFadeBatched : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAniFadeBatched";
        public override BrickCost EstimateCost() => new BrickCost(71, 88, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniFadeBatched();
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniFadeBatched");
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Fade · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniFadeCached : BrickComponent
    {
        /// <summary>播放速度（单位 x，范围 0f..16f）。</summary>
        public float Speed = 1f;
        /// <summary>影响系数（单位 -，范围 0f..1f）。</summary>
        public float Influence = 1f;
        /// <summary>动画层（单位 -，范围 0..64）。</summary>
        public int Layer = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAniFadeCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniFadeCached();
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniFadeCached");
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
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

    /// <summary>Fade · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniFadeStreamed : BrickComponent
    {
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAniFadeStreamed";
        public override BrickCost EstimateCost() => new BrickCost(109, 88, 24);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniFadeStreamed();
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniFadeStreamed");
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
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

    /// <summary>Fade · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniFadeShared : BrickComponent
    {
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAniFadeShared";
        public override BrickCost EstimateCost() => new BrickCost(55, 80, 0);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniFadeShared();
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniFadeShared");
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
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

    /// <summary>Fade · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniFadeDeterministic : BrickComponent
    {
        /// <summary>播放速度（单位 x，范围 0f..16f）。</summary>
        public float Speed = 1f;
        /// <summary>影响系数（单位 -，范围 0f..1f）。</summary>
        public float Influence = 1f;
        /// <summary>动画层（单位 -，范围 0..64）。</summary>
        public int Layer = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAniFadeDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniFadeDeterministic();
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniFadeDeterministic");
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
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

    /// <summary>Fade · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniFadeIncremental : BrickComponent
    {
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAniFadeIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniFadeIncremental();
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniFadeIncremental");
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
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

    /// <summary>Fade · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniFadeVerified : BrickComponent
    {
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>播放速度（单位 x，范围 0f..16f）。</summary>
        public float Speed = 1f;
        /// <summary>影响系数（单位 -，范围 0f..1f）。</summary>
        public float Influence = 1f;
        /// <summary>动画层（单位 -，范围 0..64）。</summary>
        public int Layer = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAniFadeVerified";
        public override BrickCost EstimateCost() => new BrickCost(124, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniFadeVerified();
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniFadeVerified");
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Speed.GetHashCode();
            h = h * 31 + Influence.GetHashCode();
            h = h * 31 + Layer.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Mirror · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniMirrorCompact : BrickComponent
    {
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>播放速度（单位 x，范围 0f..16f）。</summary>
        public float Speed = 1f;
        /// <summary>影响系数（单位 -，范围 0f..1f）。</summary>
        public float Influence = 1f;
        /// <summary>动画层（单位 -，范围 0..64）。</summary>
        public int Layer = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAniMirrorCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniMirrorCompact();
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniMirrorCompact");
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>Mirror · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniMirrorFast : BrickComponent
    {
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAniMirrorFast";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniMirrorFast();
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniMirrorFast");
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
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

    /// <summary>Mirror · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniMirrorPooled : BrickComponent
    {
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>播放速度（单位 x，范围 0f..16f）。</summary>
        public float Speed = 1f;
        /// <summary>影响系数（单位 -，范围 0f..1f）。</summary>
        public float Influence = 1f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAniMirrorPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniMirrorPooled();
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniMirrorPooled");
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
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

    /// <summary>Mirror · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniMirrorBatched : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>播放速度（单位 x，范围 0f..16f）。</summary>
        public float Speed = 1f;
        /// <summary>影响系数（单位 -，范围 0f..1f）。</summary>
        public float Influence = 1f;
        /// <summary>动画层（单位 -，范围 0..64）。</summary>
        public int Layer = 0;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAniMirrorBatched";
        public override BrickCost EstimateCost() => new BrickCost(71, 88, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniMirrorBatched();
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniMirrorBatched");
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>Mirror · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniMirrorCached : BrickComponent
    {
        /// <summary>影响系数（单位 -，范围 0f..1f）。</summary>
        public float Influence = 1f;
        /// <summary>动画层（单位 -，范围 0..64）。</summary>
        public int Layer = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAniMirrorCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniMirrorCached();
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniMirrorCached");
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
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

    /// <summary>Mirror · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniMirrorStreamed : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>播放速度（单位 x，范围 0f..16f）。</summary>
        public float Speed = 1f;
        /// <summary>影响系数（单位 -，范围 0f..1f）。</summary>
        public float Influence = 1f;
        /// <summary>动画层（单位 -，范围 0..64）。</summary>
        public int Layer = 0;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAniMirrorStreamed";
        public override BrickCost EstimateCost() => new BrickCost(109, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniMirrorStreamed();
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniMirrorStreamed");
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>Mirror · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniMirrorShared : BrickComponent
    {
        /// <summary>动画层（单位 -，范围 0..64）。</summary>
        public int Layer = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAniMirrorShared";
        public override BrickCost EstimateCost() => new BrickCost(55, 80, 0);

        public override void ResetToDefault()
        {
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniMirrorShared();
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniMirrorShared");
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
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

    /// <summary>Mirror · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniMirrorDeterministic : BrickComponent
    {
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAniMirrorDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniMirrorDeterministic();
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniMirrorDeterministic");
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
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

    /// <summary>Mirror · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniMirrorIncremental : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAniMirrorIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniMirrorIncremental();
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniMirrorIncremental");
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Mirror · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniMirrorVerified : BrickComponent
    {
        /// <summary>影响系数（单位 -，范围 0f..1f）。</summary>
        public float Influence = 1f;
        /// <summary>动画层（单位 -，范围 0..64）。</summary>
        public int Layer = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAniMirrorVerified";
        public override BrickCost EstimateCost() => new BrickCost(124, 80, 24);

        public override void ResetToDefault()
        {
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniMirrorVerified();
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniMirrorVerified");
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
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
            h = h * 31 + Influence.GetHashCode();
            h = h * 31 + Layer.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Duration.GetHashCode();
            h = h * 31 + (Loop ? 1 : 0);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Rig · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniRigCompact : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAniRigCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRigCompact();
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRigCompact");
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Rig · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniRigFast : BrickComponent
    {
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>播放速度（单位 x，范围 0f..16f）。</summary>
        public float Speed = 1f;
        /// <summary>影响系数（单位 -，范围 0f..1f）。</summary>
        public float Influence = 1f;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAniRigFast";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRigFast();
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRigFast");
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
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

    /// <summary>Rig · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniRigPooled : BrickComponent
    {
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAniRigPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRigPooled();
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRigPooled");
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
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

    /// <summary>Rig · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniRigBatched : BrickComponent
    {
        /// <summary>影响系数（单位 -，范围 0f..1f）。</summary>
        public float Influence = 1f;
        /// <summary>动画层（单位 -，范围 0..64）。</summary>
        public int Layer = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAniRigBatched";
        public override BrickCost EstimateCost() => new BrickCost(71, 88, 0);

        public override void ResetToDefault()
        {
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRigBatched();
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRigBatched");
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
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

    /// <summary>Rig · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniRigCached : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAniRigCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRigCached();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRigCached");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Rig · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniRigStreamed : BrickComponent
    {
        /// <summary>动画层（单位 -，范围 0..64）。</summary>
        public int Layer = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAniRigStreamed";
        public override BrickCost EstimateCost() => new BrickCost(109, 88, 24);

        public override void ResetToDefault()
        {
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRigStreamed();
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRigStreamed");
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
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

    /// <summary>Rig · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniRigShared : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAniRigShared";
        public override BrickCost EstimateCost() => new BrickCost(55, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRigShared();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRigShared");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Rig · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniRigDeterministic : BrickComponent
    {
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Blend = 0.2f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>播放速度（单位 x，范围 0f..16f）。</summary>
        public float Speed = 1f;
        /// <summary>影响系数（单位 -，范围 0f..1f）。</summary>
        public float Influence = 1f;
        /// <summary>动画层（单位 -，范围 0..64）。</summary>
        public int Layer = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAniRigDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRigDeterministic();
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRigDeterministic");
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>Rig · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniRigIncremental : BrickComponent
    {
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>播放速度（单位 x，范围 0f..16f）。</summary>
        public float Speed = 1f;
        /// <summary>影响系数（单位 -，范围 0f..1f）。</summary>
        public float Influence = 1f;
        /// <summary>动画层（单位 -，范围 0..64）。</summary>
        public int Layer = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAniRigIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRigIncremental();
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRigIncremental");
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>Rig · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniRigVerified : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>时长（单位 s，范围 0f..600f）。</summary>
        public float Duration = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>混合权重（单位 -，范围 0f..1f）。</summary>
        public float Weight = 1f;
        /// <summary>当前帧（单位 frame，范围 0..1048576）。</summary>
        public int Frame = 0;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAniRigVerified";
        public override BrickCost EstimateCost() => new BrickCost(124, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRigVerified();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRigVerified");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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
            h = h * 31 + Duration.GetHashCode();
            h = h * 31 + (Loop ? 1 : 0);
            h = h * 31 + Weight.GetHashCode();
            h = h * 31 + Frame.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
