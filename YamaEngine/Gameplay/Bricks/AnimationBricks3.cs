// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Animation
{
    /// <summary>Curve · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniCurveCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAniCurveCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniCurveCompact();
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniCurveCompact");
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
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

    /// <summary>Curve · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniCurveFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAniCurveFast";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniCurveFast();
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniCurveFast");
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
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

    /// <summary>Curve · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniCurvePooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAniCurvePooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniCurvePooled();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniCurvePooled");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Curve · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniCurveBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAniCurveBatched";
        public override BrickCost EstimateCost() => new BrickCost(71, 88, 0);

        public override void ResetToDefault()
        {
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniCurveBatched();
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniCurveBatched");
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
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

    /// <summary>Curve · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniCurveCached : BrickComponent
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

        public override string ComponentKind => "BkAniCurveCached";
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
            var copy = new BkAniCurveCached();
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
            w.Write("kind", "BkAniCurveCached");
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

    /// <summary>Curve · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniCurveStreamed : BrickComponent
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

        public override string ComponentKind => "BkAniCurveStreamed";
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
            var copy = new BkAniCurveStreamed();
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
            w.Write("kind", "BkAniCurveStreamed");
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

    /// <summary>Curve · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniCurveShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAniCurveShared";
        public override BrickCost EstimateCost() => new BrickCost(55, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniCurveShared();
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniCurveShared");
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>Curve · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniCurveDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAniCurveDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniCurveDeterministic();
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniCurveDeterministic");
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Curve · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniCurveIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAniCurveIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniCurveIncremental();
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniCurveIncremental");
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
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

    /// <summary>Curve · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniCurveVerified : BrickComponent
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

        public override string ComponentKind => "BkAniCurveVerified";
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
            var copy = new BkAniCurveVerified();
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
            w.Write("kind", "BkAniCurveVerified");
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

    /// <summary>Event · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniEventCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAniEventCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniEventCompact();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniEventCompact");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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
    public sealed class BkAniEventFast : BrickComponent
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

        public override string ComponentKind => "BkAniEventFast";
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
            var copy = new BkAniEventFast();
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
            w.Write("kind", "BkAniEventFast");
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

    /// <summary>Event · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniEventPooled : BrickComponent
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

        public override string ComponentKind => "BkAniEventPooled";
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
            var copy = new BkAniEventPooled();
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
            w.Write("kind", "BkAniEventPooled");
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

    /// <summary>Event · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniEventBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAniEventBatched";
        public override BrickCost EstimateCost() => new BrickCost(71, 88, 0);

        public override void ResetToDefault()
        {
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniEventBatched();
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniEventBatched");
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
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
    public sealed class BkAniEventCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAniEventCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniEventCached();
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniEventCached");
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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
    public sealed class BkAniEventStreamed : BrickComponent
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

        public override string ComponentKind => "BkAniEventStreamed";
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
            var copy = new BkAniEventStreamed();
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
            w.Write("kind", "BkAniEventStreamed");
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

    /// <summary>Event · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniEventShared : BrickComponent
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

        public override string ComponentKind => "BkAniEventShared";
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
            var copy = new BkAniEventShared();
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
            w.Write("kind", "BkAniEventShared");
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

    /// <summary>Event · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniEventDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAniEventDeterministic";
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
            var copy = new BkAniEventDeterministic();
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
            w.Write("kind", "BkAniEventDeterministic");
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

    /// <summary>Event · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniEventIncremental : BrickComponent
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

        public override string ComponentKind => "BkAniEventIncremental";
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
            var copy = new BkAniEventIncremental();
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
            w.Write("kind", "BkAniEventIncremental");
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

    /// <summary>Event · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniEventVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAniEventVerified";
        public override BrickCost EstimateCost() => new BrickCost(124, 80, 24);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniEventVerified();
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniEventVerified");
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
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
            h = h * 31 + Frame.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Blend.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Speed.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Retarget · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniRetargetCompact : BrickComponent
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

        public override string ComponentKind => "BkAniRetargetCompact";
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
            var copy = new BkAniRetargetCompact();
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
            w.Write("kind", "BkAniRetargetCompact");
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

    /// <summary>Retarget · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniRetargetFast : BrickComponent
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

        public override string ComponentKind => "BkAniRetargetFast";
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
            var copy = new BkAniRetargetFast();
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
            w.Write("kind", "BkAniRetargetFast");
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

    /// <summary>Retarget · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniRetargetPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAniRetargetPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRetargetPooled();
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRetargetPooled");
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Retarget · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniRetargetBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAniRetargetBatched";
        public override BrickCost EstimateCost() => new BrickCost(71, 88, 0);

        public override void ResetToDefault()
        {
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRetargetBatched();
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRetargetBatched");
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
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

    /// <summary>Retarget · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniRetargetCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAniRetargetCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRetargetCached();
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRetargetCached");
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>Retarget · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniRetargetStreamed : BrickComponent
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

        public override string ComponentKind => "BkAniRetargetStreamed";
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
            var copy = new BkAniRetargetStreamed();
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
            w.Write("kind", "BkAniRetargetStreamed");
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

    /// <summary>Retarget · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniRetargetShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAniRetargetShared";
        public override BrickCost EstimateCost() => new BrickCost(55, 80, 0);

        public override void ResetToDefault()
        {
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRetargetShared();
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRetargetShared");
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Retarget · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniRetargetDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAniRetargetDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRetargetDeterministic();
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRetargetDeterministic");
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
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

    /// <summary>Retarget · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniRetargetIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAniRetargetIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRetargetIncremental();
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRetargetIncremental");
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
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

    /// <summary>Retarget · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniRetargetVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAniRetargetVerified";
        public override BrickCost EstimateCost() => new BrickCost(124, 80, 24);

        public override void ResetToDefault()
        {
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniRetargetVerified();
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniRetargetVerified");
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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
            h = h * 31 + (Loop ? 1 : 0);
            h = h * 31 + Weight.GetHashCode();
            h = h * 31 + Frame.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Blend.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Pose · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniPoseCompact : BrickComponent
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

        public override string ComponentKind => "BkAniPoseCompact";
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
            var copy = new BkAniPoseCompact();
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
            w.Write("kind", "BkAniPoseCompact");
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

    /// <summary>Pose · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniPoseFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAniPoseFast";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniPoseFast();
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniPoseFast");
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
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

    /// <summary>Pose · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniPosePooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAniPosePooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniPosePooled();
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniPosePooled");
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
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

    /// <summary>Pose · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniPoseBatched : BrickComponent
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

        public override string ComponentKind => "BkAniPoseBatched";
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
            var copy = new BkAniPoseBatched();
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
            w.Write("kind", "BkAniPoseBatched");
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

    /// <summary>Pose · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniPoseCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAniPoseCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniPoseCached();
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniPoseCached");
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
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

    /// <summary>Pose · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniPoseStreamed : BrickComponent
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

        public override string ComponentKind => "BkAniPoseStreamed";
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
            var copy = new BkAniPoseStreamed();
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
            w.Write("kind", "BkAniPoseStreamed");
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

    /// <summary>Pose · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniPoseShared : BrickComponent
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

        public override string ComponentKind => "BkAniPoseShared";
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
            var copy = new BkAniPoseShared();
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
            w.Write("kind", "BkAniPoseShared");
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

    /// <summary>Pose · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniPoseDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAniPoseDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniPoseDeterministic();
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniPoseDeterministic");
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Pose · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniPoseIncremental : BrickComponent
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

        public override string ComponentKind => "BkAniPoseIncremental";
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
            var copy = new BkAniPoseIncremental();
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
            w.Write("kind", "BkAniPoseIncremental");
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

    /// <summary>Pose · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniPoseVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAniPoseVerified";
        public override BrickCost EstimateCost() => new BrickCost(124, 80, 24);

        public override void ResetToDefault()
        {
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniPoseVerified();
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniPoseVerified");
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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
            h = h * 31 + (Loop ? 1 : 0);
            h = h * 31 + Weight.GetHashCode();
            h = h * 31 + Frame.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Blend.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
