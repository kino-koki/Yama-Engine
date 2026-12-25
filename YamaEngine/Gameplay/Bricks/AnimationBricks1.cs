// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Animation
{
    /// <summary>Clip · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniClipCompact : BrickComponent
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

        public override string ComponentKind => "BkAniClipCompact";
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
            var copy = new BkAniClipCompact();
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
            w.Write("kind", "BkAniClipCompact");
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

    /// <summary>Clip · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniClipFast : BrickComponent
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

        public override string ComponentKind => "BkAniClipFast";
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
            var copy = new BkAniClipFast();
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
            w.Write("kind", "BkAniClipFast");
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

    /// <summary>Clip · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniClipPooled : BrickComponent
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

        public override string ComponentKind => "BkAniClipPooled";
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
            var copy = new BkAniClipPooled();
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
            w.Write("kind", "BkAniClipPooled");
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

    /// <summary>Clip · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniClipBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAniClipBatched";
        public override BrickCost EstimateCost() => new BrickCost(71, 88, 0);

        public override void ResetToDefault()
        {
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniClipBatched();
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniClipBatched");
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>Clip · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniClipCached : BrickComponent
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

        public override string ComponentKind => "BkAniClipCached";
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
            var copy = new BkAniClipCached();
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
            w.Write("kind", "BkAniClipCached");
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

    /// <summary>Clip · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniClipStreamed : BrickComponent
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

        public override string ComponentKind => "BkAniClipStreamed";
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
            var copy = new BkAniClipStreamed();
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
            w.Write("kind", "BkAniClipStreamed");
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

    /// <summary>Clip · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniClipShared : BrickComponent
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

        public override string ComponentKind => "BkAniClipShared";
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
            var copy = new BkAniClipShared();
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
            w.Write("kind", "BkAniClipShared");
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

    /// <summary>Clip · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniClipDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAniClipDeterministic";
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
            var copy = new BkAniClipDeterministic();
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
            w.Write("kind", "BkAniClipDeterministic");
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

    /// <summary>Clip · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniClipIncremental : BrickComponent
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

        public override string ComponentKind => "BkAniClipIncremental";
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
            var copy = new BkAniClipIncremental();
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
            w.Write("kind", "BkAniClipIncremental");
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

    /// <summary>Clip · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniClipVerified : BrickComponent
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

        public override string ComponentKind => "BkAniClipVerified";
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
            var copy = new BkAniClipVerified();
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
            w.Write("kind", "BkAniClipVerified");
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

    /// <summary>State · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniStateCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAniStateCompact";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniStateCompact();
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniStateCompact");
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>State · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniStateFast : BrickComponent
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

        public override string ComponentKind => "BkAniStateFast";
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
            var copy = new BkAniStateFast();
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
            w.Write("kind", "BkAniStateFast");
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

    /// <summary>State · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniStatePooled : BrickComponent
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

        public override string ComponentKind => "BkAniStatePooled";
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
            var copy = new BkAniStatePooled();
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
            w.Write("kind", "BkAniStatePooled");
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

    /// <summary>State · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniStateBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAniStateBatched";
        public override BrickCost EstimateCost() => new BrickCost(71, 88, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniStateBatched();
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniStateBatched");
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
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
    public sealed class BkAniStateCached : BrickComponent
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

        public override string ComponentKind => "BkAniStateCached";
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
            var copy = new BkAniStateCached();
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
            w.Write("kind", "BkAniStateCached");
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

    /// <summary>State · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniStateStreamed : BrickComponent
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

        public override string ComponentKind => "BkAniStateStreamed";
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
            var copy = new BkAniStateStreamed();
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
            w.Write("kind", "BkAniStateStreamed");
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

    /// <summary>State · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniStateShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAniStateShared";
        public override BrickCost EstimateCost() => new BrickCost(55, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniStateShared();
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniStateShared");
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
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
    public sealed class BkAniStateDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAniStateDeterministic";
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
            var copy = new BkAniStateDeterministic();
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
            w.Write("kind", "BkAniStateDeterministic");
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

    /// <summary>State · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniStateIncremental : BrickComponent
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

        public override string ComponentKind => "BkAniStateIncremental";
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
            var copy = new BkAniStateIncremental();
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
            w.Write("kind", "BkAniStateIncremental");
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

    /// <summary>State · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniStateVerified : BrickComponent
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

        public override string ComponentKind => "BkAniStateVerified";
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
            var copy = new BkAniStateVerified();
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
            w.Write("kind", "BkAniStateVerified");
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

    /// <summary>Transition · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniTransitionCompact : BrickComponent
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

        public override string ComponentKind => "BkAniTransitionCompact";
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
            var copy = new BkAniTransitionCompact();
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
            w.Write("kind", "BkAniTransitionCompact");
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

    /// <summary>Transition · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniTransitionFast : BrickComponent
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

        public override string ComponentKind => "BkAniTransitionFast";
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
            var copy = new BkAniTransitionFast();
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
            w.Write("kind", "BkAniTransitionFast");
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

    /// <summary>Transition · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniTransitionPooled : BrickComponent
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

        public override string ComponentKind => "BkAniTransitionPooled";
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
            var copy = new BkAniTransitionPooled();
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
            w.Write("kind", "BkAniTransitionPooled");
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

    /// <summary>Transition · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniTransitionBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAniTransitionBatched";
        public override BrickCost EstimateCost() => new BrickCost(71, 88, 0);

        public override void ResetToDefault()
        {
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniTransitionBatched();
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniTransitionBatched");
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
            if (Influence < 0f || Influence > 1f) { reason = "Influence 越界"; return false; }
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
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

    /// <summary>Transition · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniTransitionCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAniTransitionCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniTransitionCached();
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniTransitionCached");
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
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

    /// <summary>Transition · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniTransitionStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAniTransitionStreamed";
        public override BrickCost EstimateCost() => new BrickCost(109, 88, 24);

        public override void ResetToDefault()
        {
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniTransitionStreamed();
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniTransitionStreamed");
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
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

    /// <summary>Transition · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniTransitionShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAniTransitionShared";
        public override BrickCost EstimateCost() => new BrickCost(55, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniTransitionShared();
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniTransitionShared");
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Transition · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniTransitionDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAniTransitionDeterministic";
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
            var copy = new BkAniTransitionDeterministic();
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
            w.Write("kind", "BkAniTransitionDeterministic");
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

    /// <summary>Transition · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniTransitionIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAniTransitionIncremental";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 24);

        public override void ResetToDefault()
        {
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniTransitionIncremental();
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniTransitionIncremental");
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Transition · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniTransitionVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAniTransitionVerified";
        public override BrickCost EstimateCost() => new BrickCost(124, 80, 24);

        public override void ResetToDefault()
        {
            Layer = 0;
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniTransitionVerified();
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniTransitionVerified");
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Layer < 0 || Layer > 64) { reason = "Layer 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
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
            h = h * 31 + Layer.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Duration.GetHashCode();
            h = h * 31 + (Loop ? 1 : 0);
            h = h * 31 + Weight.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Blend · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAniBlendCompact : BrickComponent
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

        public override string ComponentKind => "BkAniBlendCompact";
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
            var copy = new BkAniBlendCompact();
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
            w.Write("kind", "BkAniBlendCompact");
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

    /// <summary>Blend · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAniBlendFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAniBlendFast";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniBlendFast();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniBlendFast");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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

    /// <summary>Blend · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAniBlendPooled : BrickComponent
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

        public override string ComponentKind => "BkAniBlendPooled";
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
            var copy = new BkAniBlendPooled();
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
            w.Write("kind", "BkAniBlendPooled");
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

    /// <summary>Blend · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAniBlendBatched : BrickComponent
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

        public override string ComponentKind => "BkAniBlendBatched";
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
            var copy = new BkAniBlendBatched();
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
            w.Write("kind", "BkAniBlendBatched");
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

    /// <summary>Blend · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAniBlendCached : BrickComponent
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

        public override string ComponentKind => "BkAniBlendCached";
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
            var copy = new BkAniBlendCached();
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
            w.Write("kind", "BkAniBlendCached");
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

    /// <summary>Blend · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAniBlendStreamed : BrickComponent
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

        public override string ComponentKind => "BkAniBlendStreamed";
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
            var copy = new BkAniBlendStreamed();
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
            w.Write("kind", "BkAniBlendStreamed");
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

    /// <summary>Blend · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAniBlendShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAniBlendShared";
        public override BrickCost EstimateCost() => new BrickCost(55, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Speed = 1f;
            Influence = 1f;
            Layer = 0;
            Priority = 0;
            Version = 1;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniBlendShared();
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.Influence = Influence;
            copy.Layer = Layer;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniBlendShared");
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("Influence", Influence);
            w.Write("Layer", Layer);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            Influence = r.ReadSingle("Influence", 1f);
            Layer = r.ReadInt32("Layer", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Blend · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAniBlendDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAniBlendDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Blend = 0.2f;
            Enabled = true;
            Speed = 1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniBlendDeterministic();
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Blend = Blend;
            copy.Enabled = Enabled;
            copy.Speed = Speed;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniBlendDeterministic");
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Blend", Blend);
            w.Write("Enabled", Enabled);
            w.Write("Speed", Speed);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Blend = r.ReadSingle("Blend", 0.2f);
            Enabled = r.ReadBool("Enabled", true);
            Speed = r.ReadSingle("Speed", 1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Blend < 0f || Blend > 10f) { reason = "Blend 越界"; return false; }
            if (Speed < 0f || Speed > 16f) { reason = "Speed 越界"; return false; }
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

    /// <summary>Blend · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAniBlendIncremental : BrickComponent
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

        public override string ComponentKind => "BkAniBlendIncremental";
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
            var copy = new BkAniBlendIncremental();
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
            w.Write("kind", "BkAniBlendIncremental");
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

    /// <summary>Blend · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAniBlendVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAniBlendVerified";
        public override BrickCost EstimateCost() => new BrickCost(124, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Duration = 1f;
            Loop = true;
            Weight = 1f;
            Frame = 0;
            Tag = "";
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAniBlendVerified();
            copy.Version = Version;
            copy.Duration = Duration;
            copy.Loop = Loop;
            copy.Weight = Weight;
            copy.Frame = Frame;
            copy.Tag = Tag;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAniBlendVerified");
            w.Write("Version", Version);
            w.Write("Duration", Duration);
            w.Write("Loop", Loop);
            w.Write("Weight", Weight);
            w.Write("Frame", Frame);
            w.Write("Tag", Tag);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Duration = r.ReadSingle("Duration", 1f);
            Loop = r.ReadBool("Loop", true);
            Weight = r.ReadSingle("Weight", 1f);
            Frame = r.ReadInt32("Frame", 0);
            Tag = r.ReadString("Tag", "");
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Duration < 0f || Duration > 600f) { reason = "Duration 越界"; return false; }
            if (Weight < 0f || Weight > 1f) { reason = "Weight 越界"; return false; }
            if (Frame < 0 || Frame > 1048576) { reason = "Frame 越界"; return false; }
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
            h = h * 31 + Duration.GetHashCode();
            h = h * 31 + (Loop ? 1 : 0);
            h = h * 31 + Weight.GetHashCode();
            h = h * 31 + Frame.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
