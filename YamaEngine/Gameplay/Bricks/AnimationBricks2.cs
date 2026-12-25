// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Animation
{
    /// <summary>Layer · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniLayerCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAniLayerCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniLayerCompact();
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniLayerCompact");
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Layer · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniLayerFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAniLayerFast";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniLayerFast();
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniLayerFast");
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Layer · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniLayerPooled : BrickComponent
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

        public override string ComponentKind => "BkAniLayerPooled";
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
            var copy = new BkAniLayerPooled();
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
            w.Write("kind", "BkAniLayerPooled");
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

    /// <summary>Layer · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniLayerBatched : BrickComponent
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

        public override string ComponentKind => "BkAniLayerBatched";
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
            var copy = new BkAniLayerBatched();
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
            w.Write("kind", "BkAniLayerBatched");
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

    /// <summary>Layer · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniLayerCached : BrickComponent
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

        public override string ComponentKind => "BkAniLayerCached";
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
            var copy = new BkAniLayerCached();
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
            w.Write("kind", "BkAniLayerCached");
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

    /// <summary>Layer · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniLayerStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAniLayerStreamed";
        public override BrickCost EstimateCost() => new BrickCost(109, 88, 24);

        public override void ResetToDefault()
        {
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniLayerStreamed();
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniLayerStreamed");
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>Layer · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniLayerShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAniLayerShared";
        public override BrickCost EstimateCost() => new BrickCost(55, 80, 0);

        public override void ResetToDefault()
        {
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniLayerShared();
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniLayerShared");
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Layer · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniLayerDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAniLayerDeterministic";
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
            var copy = new BkAniLayerDeterministic();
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
            w.Write("kind", "BkAniLayerDeterministic");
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

    /// <summary>Layer · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniLayerIncremental : BrickComponent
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

        public override string ComponentKind => "BkAniLayerIncremental";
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
            var copy = new BkAniLayerIncremental();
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
            w.Write("kind", "BkAniLayerIncremental");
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

    /// <summary>Layer · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniLayerVerified : BrickComponent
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

        public override string ComponentKind => "BkAniLayerVerified";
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
            var copy = new BkAniLayerVerified();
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
            w.Write("kind", "BkAniLayerVerified");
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

    /// <summary>Mask · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniMaskCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAniMaskCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniMaskCompact();
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniMaskCompact");
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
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

    /// <summary>Mask · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniMaskFast : BrickComponent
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

        public override string ComponentKind => "BkAniMaskFast";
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
            var copy = new BkAniMaskFast();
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
            w.Write("kind", "BkAniMaskFast");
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

    /// <summary>Mask · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniMaskPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAniMaskPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniMaskPooled();
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniMaskPooled");
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Mask · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniMaskBatched : BrickComponent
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

        public override string ComponentKind => "BkAniMaskBatched";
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
            var copy = new BkAniMaskBatched();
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
            w.Write("kind", "BkAniMaskBatched");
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

    /// <summary>Mask · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniMaskCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAniMaskCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniMaskCached();
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniMaskCached");
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Mask · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniMaskStreamed : BrickComponent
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

        public override string ComponentKind => "BkAniMaskStreamed";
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
            var copy = new BkAniMaskStreamed();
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
            w.Write("kind", "BkAniMaskStreamed");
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

    /// <summary>Mask · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniMaskShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAniMaskShared";
        public override BrickCost EstimateCost() => new BrickCost(55, 80, 0);

        public override void ResetToDefault()
        {
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniMaskShared();
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniMaskShared");
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>Mask · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniMaskDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAniMaskDeterministic";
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
            var copy = new BkAniMaskDeterministic();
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
            w.Write("kind", "BkAniMaskDeterministic");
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

    /// <summary>Mask · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniMaskIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAniMaskIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniMaskIncremental();
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniMaskIncremental");
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Mask · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniMaskVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAniMaskVerified";
        public override BrickCost EstimateCost() => new BrickCost(124, 80, 24);

        public override void ResetToDefault()
        {
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniMaskVerified();
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniMaskVerified");
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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
            h = h * 31 + Blend.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Speed.GetHashCode();
            h = h * 31 + Influence.GetHashCode();
            h = h * 31 + Layer.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Ik · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniIkCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAniIkCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniIkCompact();
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniIkCompact");
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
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

    /// <summary>Ik · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniIkFast : BrickComponent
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

        public override string ComponentKind => "BkAniIkFast";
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
            var copy = new BkAniIkFast();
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
            w.Write("kind", "BkAniIkFast");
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

    /// <summary>Ik · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniIkPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAniIkPooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniIkPooled();
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniIkPooled");
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Ik · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniIkBatched : BrickComponent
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

        public override string ComponentKind => "BkAniIkBatched";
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
            var copy = new BkAniIkBatched();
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
            w.Write("kind", "BkAniIkBatched");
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

    /// <summary>Ik · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniIkCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAniIkCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniIkCached();
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniIkCached");
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Ik · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniIkStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAniIkStreamed";
        public override BrickCost EstimateCost() => new BrickCost(109, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniIkStreamed();
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniIkStreamed");
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Ik · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniIkShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAniIkShared";
        public override BrickCost EstimateCost() => new BrickCost(55, 80, 0);

        public override void ResetToDefault()
        {
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniIkShared();
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniIkShared");
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Ik · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniIkDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAniIkDeterministic";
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
            var copy = new BkAniIkDeterministic();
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
            w.Write("kind", "BkAniIkDeterministic");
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

    /// <summary>Ik · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniIkIncremental : BrickComponent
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

        public override string ComponentKind => "BkAniIkIncremental";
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
            var copy = new BkAniIkIncremental();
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
            w.Write("kind", "BkAniIkIncremental");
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

    /// <summary>Ik · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniIkVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAniIkVerified";
        public override BrickCost EstimateCost() => new BrickCost(124, 80, 24);

        public override void ResetToDefault()
        {
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniIkVerified();
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniIkVerified");
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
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
            h = h * 31 + Speed.GetHashCode();
            h = h * 31 + Influence.GetHashCode();
            h = h * 31 + Layer.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Duration.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Bone · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniBoneCompact : BrickComponent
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

        public override string ComponentKind => "BkAniBoneCompact";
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
            var copy = new BkAniBoneCompact();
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
            w.Write("kind", "BkAniBoneCompact");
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

    /// <summary>Bone · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniBoneFast : BrickComponent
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

        public override string ComponentKind => "BkAniBoneFast";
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
            var copy = new BkAniBoneFast();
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
            w.Write("kind", "BkAniBoneFast");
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

    /// <summary>Bone · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniBonePooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAniBonePooled";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniBonePooled();
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniBonePooled");
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Bone · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniBoneBatched : BrickComponent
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

        public override string ComponentKind => "BkAniBoneBatched";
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
            var copy = new BkAniBoneBatched();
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
            w.Write("kind", "BkAniBoneBatched");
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

    /// <summary>Bone · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniBoneCached : BrickComponent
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

        public override string ComponentKind => "BkAniBoneCached";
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
            var copy = new BkAniBoneCached();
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
            w.Write("kind", "BkAniBoneCached");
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

    /// <summary>Bone · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniBoneStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAniBoneStreamed";
        public override BrickCost EstimateCost() => new BrickCost(109, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniBoneStreamed();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniBoneStreamed");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Bone · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniBoneShared : BrickComponent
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

        public override string ComponentKind => "BkAniBoneShared";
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
            var copy = new BkAniBoneShared();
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
            w.Write("kind", "BkAniBoneShared");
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

    /// <summary>Bone · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniBoneDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAniBoneDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniBoneDeterministic();
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniBoneDeterministic");
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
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

    /// <summary>Bone · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniBoneIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAniBoneIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniBoneIncremental();
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniBoneIncremental");
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Bone · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniBoneVerified : BrickComponent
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

        public override string ComponentKind => "BkAniBoneVerified";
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
            var copy = new BkAniBoneVerified();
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
            w.Write("kind", "BkAniBoneVerified");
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
