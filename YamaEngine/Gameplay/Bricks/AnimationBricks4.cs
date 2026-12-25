// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Animation
{
    /// <summary>RootMotion · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniRootMotionCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAniRootMotionCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRootMotionCompact();
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRootMotionCompact");
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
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

    /// <summary>RootMotion · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniRootMotionFast : BrickComponent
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

        public override string ComponentKind => "BkAniRootMotionFast";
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
            var copy = new BkAniRootMotionFast();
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
            w.Write("kind", "BkAniRootMotionFast");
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

    /// <summary>RootMotion · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniRootMotionPooled : BrickComponent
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

        public override string ComponentKind => "BkAniRootMotionPooled";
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
            var copy = new BkAniRootMotionPooled();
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
            w.Write("kind", "BkAniRootMotionPooled");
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

    /// <summary>RootMotion · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniRootMotionBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAniRootMotionBatched";
        public override BrickCost EstimateCost() => new BrickCost(71, 88, 0);

        public override void ResetToDefault()
        {
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRootMotionBatched();
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRootMotionBatched");
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>RootMotion · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniRootMotionCached : BrickComponent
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

        public override string ComponentKind => "BkAniRootMotionCached";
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
            var copy = new BkAniRootMotionCached();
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
            w.Write("kind", "BkAniRootMotionCached");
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

    /// <summary>RootMotion · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniRootMotionStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAniRootMotionStreamed";
        public override BrickCost EstimateCost() => new BrickCost(109, 88, 24);

        public override void ResetToDefault()
        {
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRootMotionStreamed();
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRootMotionStreamed");
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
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

    /// <summary>RootMotion · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniRootMotionShared : BrickComponent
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

        public override string ComponentKind => "BkAniRootMotionShared";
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
            var copy = new BkAniRootMotionShared();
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
            w.Write("kind", "BkAniRootMotionShared");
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

    /// <summary>RootMotion · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniRootMotionDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAniRootMotionDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRootMotionDeterministic();
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRootMotionDeterministic");
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>RootMotion · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniRootMotionIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAniRootMotionIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRootMotionIncremental();
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRootMotionIncremental");
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>RootMotion · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniRootMotionVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAniRootMotionVerified";
        public override BrickCost EstimateCost() => new BrickCost(124, 80, 24);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRootMotionVerified();
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRootMotionVerified");
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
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
            h = h * 31 + (Loop ? 1 : 0);
            h = h * 31 + Weight.GetHashCode();
            h = h * 31 + Frame.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Blend.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Sync · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniSyncCompact : BrickComponent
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

        public override string ComponentKind => "BkAniSyncCompact";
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
            var copy = new BkAniSyncCompact();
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
            w.Write("kind", "BkAniSyncCompact");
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

    /// <summary>Sync · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniSyncFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAniSyncFast";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniSyncFast();
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniSyncFast");
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>Sync · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniSyncPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAniSyncPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniSyncPooled();
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniSyncPooled");
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Sync · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniSyncBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAniSyncBatched";
        public override BrickCost EstimateCost() => new BrickCost(71, 88, 0);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniSyncBatched();
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniSyncBatched");
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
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

    /// <summary>Sync · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniSyncCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAniSyncCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniSyncCached();
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniSyncCached");
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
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

    /// <summary>Sync · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniSyncStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAniSyncStreamed";
        public override BrickCost EstimateCost() => new BrickCost(109, 88, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniSyncStreamed();
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniSyncStreamed");
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>Sync · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniSyncShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAniSyncShared";
        public override BrickCost EstimateCost() => new BrickCost(55, 80, 0);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniSyncShared();
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniSyncShared");
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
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

    /// <summary>Sync · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniSyncDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAniSyncDeterministic";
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
            var copy = new BkAniSyncDeterministic();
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
            w.Write("kind", "BkAniSyncDeterministic");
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

    /// <summary>Sync · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniSyncIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAniSyncIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniSyncIncremental();
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniSyncIncremental");
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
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
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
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

    /// <summary>Sync · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniSyncVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAniSyncVerified";
        public override BrickCost EstimateCost() => new BrickCost(124, 80, 24);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniSyncVerified();
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniSyncVerified");
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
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
            h = h * 31 + (Loop ? 1 : 0);
            h = h * 31 + Weight.GetHashCode();
            h = h * 31 + Frame.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Blend.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Timeline · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniTimelineCompact : BrickComponent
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

        public override string ComponentKind => "BkAniTimelineCompact";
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
            var copy = new BkAniTimelineCompact();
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
            w.Write("kind", "BkAniTimelineCompact");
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

    /// <summary>Timeline · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniTimelineFast : BrickComponent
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

        public override string ComponentKind => "BkAniTimelineFast";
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
            var copy = new BkAniTimelineFast();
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
            w.Write("kind", "BkAniTimelineFast");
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

    /// <summary>Timeline · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniTimelinePooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAniTimelinePooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniTimelinePooled();
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniTimelinePooled");
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>Timeline · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniTimelineBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAniTimelineBatched";
        public override BrickCost EstimateCost() => new BrickCost(71, 88, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniTimelineBatched();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniTimelineBatched");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Timeline · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniTimelineCached : BrickComponent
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

        public override string ComponentKind => "BkAniTimelineCached";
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
            var copy = new BkAniTimelineCached();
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
            w.Write("kind", "BkAniTimelineCached");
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

    /// <summary>Timeline · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniTimelineStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAniTimelineStreamed";
        public override BrickCost EstimateCost() => new BrickCost(109, 88, 24);

        public override void ResetToDefault()
        {
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniTimelineStreamed();
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniTimelineStreamed");
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Timeline · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniTimelineShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAniTimelineShared";
        public override BrickCost EstimateCost() => new BrickCost(55, 80, 0);

        public override void ResetToDefault()
        {
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniTimelineShared();
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniTimelineShared");
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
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

    /// <summary>Timeline · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniTimelineDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAniTimelineDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniTimelineDeterministic();
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniTimelineDeterministic");
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Timeline · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniTimelineIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAniTimelineIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniTimelineIncremental();
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniTimelineIncremental");
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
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

    /// <summary>Timeline · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniTimelineVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAniTimelineVerified";
        public override BrickCost EstimateCost() => new BrickCost(124, 80, 24);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniTimelineVerified();
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniTimelineVerified");
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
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
            h = h * 31 + (Loop ? 1 : 0);
            h = h * 31 + Weight.GetHashCode();
            h = h * 31 + Frame.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Blend.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Parameter · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniParameterCompact : BrickComponent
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

        public override string ComponentKind => "BkAniParameterCompact";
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
            var copy = new BkAniParameterCompact();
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
            w.Write("kind", "BkAniParameterCompact");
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

    /// <summary>Parameter · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniParameterFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAniParameterFast";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniParameterFast();
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniParameterFast");
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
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

    /// <summary>Parameter · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniParameterPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAniParameterPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniParameterPooled();
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniParameterPooled");
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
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

    /// <summary>Parameter · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniParameterBatched : BrickComponent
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

        public override string ComponentKind => "BkAniParameterBatched";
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
            var copy = new BkAniParameterBatched();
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
            w.Write("kind", "BkAniParameterBatched");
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

    /// <summary>Parameter · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniParameterCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAniParameterCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniParameterCached();
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniParameterCached");
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>Parameter · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniParameterStreamed : BrickComponent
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

        public override string ComponentKind => "BkAniParameterStreamed";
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
            var copy = new BkAniParameterStreamed();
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
            w.Write("kind", "BkAniParameterStreamed");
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

    /// <summary>Parameter · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniParameterShared : BrickComponent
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

        public override string ComponentKind => "BkAniParameterShared";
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
            var copy = new BkAniParameterShared();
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
            w.Write("kind", "BkAniParameterShared");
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

    /// <summary>Parameter · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniParameterDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAniParameterDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniParameterDeterministic();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniParameterDeterministic");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Parameter · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniParameterIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAniParameterIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniParameterIncremental();
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniParameterIncremental");
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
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
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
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

    /// <summary>Parameter · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniParameterVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAniParameterVerified";
        public override BrickCost EstimateCost() => new BrickCost(124, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniParameterVerified();
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniParameterVerified");
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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
            h = h * 31 + Blend.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Speed.GetHashCode();
            h = h * 31 + Influence.GetHashCode();
            h = h * 31 + Layer.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
