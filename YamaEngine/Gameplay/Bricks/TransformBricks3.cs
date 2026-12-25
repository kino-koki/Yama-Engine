// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Transform
{
    /// <summary>Depth · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraDepthCompact : BrickComponent
    {
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>网格吸附步长（单位 m，范围 0f..16f）。</summary>
        public float SnapStep = 0.25f;
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>世界空间 X 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float X = 0f;
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkTraDepthCompact";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 0);

        public override void ResetToDefault()
        {
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraDepthCompact();
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraDepthCompact");
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
            if (SnapStep < 0f || SnapStep > 16f) { reason = "SnapStep 越界"; return false; }
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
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

    /// <summary>Depth · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraDepthFast : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkTraDepthFast";
        public override BrickCost EstimateCost() => new BrickCost(61, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraDepthFast();
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraDepthFast");
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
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

    /// <summary>Depth · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraDepthPooled : BrickComponent
    {
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkTraDepthPooled";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraDepthPooled();
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraDepthPooled");
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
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

    /// <summary>Depth · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraDepthBatched : BrickComponent
    {
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>世界空间 X 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float X = 0f;
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkTraDepthBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraDepthBatched();
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraDepthBatched");
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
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

    /// <summary>Depth · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraDepthCached : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkTraDepthCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraDepthCached();
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraDepthCached");
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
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

    /// <summary>Depth · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraDepthStreamed : BrickComponent
    {
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkTraDepthStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraDepthStreamed();
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraDepthStreamed");
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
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

    /// <summary>Depth · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraDepthShared : BrickComponent
    {
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>世界空间 X 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float X = 0f;
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkTraDepthShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraDepthShared();
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraDepthShared");
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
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

    /// <summary>Depth · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraDepthDeterministic : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkTraDepthDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraDepthDeterministic();
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraDepthDeterministic");
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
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

    /// <summary>Depth · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraDepthIncremental : BrickComponent
    {
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>世界空间 X 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float X = 0f;
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkTraDepthIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraDepthIncremental();
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraDepthIncremental");
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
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

    /// <summary>Depth · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraDepthVerified : BrickComponent
    {
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkTraDepthVerified";
        public override BrickCost EstimateCost() => new BrickCost(115, 80, 24);

        public override void ResetToDefault()
        {
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraDepthVerified();
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraDepthVerified");
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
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
            h = h * 31 + Yaw.GetHashCode();
            h = h * 31 + Damping.GetHashCode();
            h = h * 31 + Y.GetHashCode();
            h = h * 31 + Scale.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Pitch.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Layer · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraLayerCompact : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>网格吸附步长（单位 m，范围 0f..16f）。</summary>
        public float SnapStep = 0.25f;
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>世界空间 X 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float X = 0f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkTraLayerCompact";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraLayerCompact();
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraLayerCompact");
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
            if (SnapStep < 0f || SnapStep > 16f) { reason = "SnapStep 越界"; return false; }
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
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
    public sealed class BkTraLayerFast : BrickComponent
    {
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>网格吸附步长（单位 m，范围 0f..16f）。</summary>
        public float SnapStep = 0.25f;
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>世界空间 X 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float X = 0f;
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkTraLayerFast";
        public override BrickCost EstimateCost() => new BrickCost(61, 80, 24);

        public override void ResetToDefault()
        {
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraLayerFast();
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraLayerFast");
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
            if (SnapStep < 0f || SnapStep > 16f) { reason = "SnapStep 越界"; return false; }
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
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
    public sealed class BkTraLayerPooled : BrickComponent
    {
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>网格吸附步长（单位 m，范围 0f..16f）。</summary>
        public float SnapStep = 0.25f;
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkTraLayerPooled";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraLayerPooled();
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraLayerPooled");
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
            if (SnapStep < 0f || SnapStep > 16f) { reason = "SnapStep 越界"; return false; }
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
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

    /// <summary>Layer · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraLayerBatched : BrickComponent
    {
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkTraLayerBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraLayerBatched();
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraLayerBatched");
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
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
    public sealed class BkTraLayerCached : BrickComponent
    {
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>网格吸附步长（单位 m，范围 0f..16f）。</summary>
        public float SnapStep = 0.25f;
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>世界空间 X 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float X = 0f;
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkTraLayerCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraLayerCached();
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraLayerCached");
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
            if (SnapStep < 0f || SnapStep > 16f) { reason = "SnapStep 越界"; return false; }
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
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
    public sealed class BkTraLayerStreamed : BrickComponent
    {
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkTraLayerStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraLayerStreamed();
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraLayerStreamed");
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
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
    public sealed class BkTraLayerShared : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkTraLayerShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraLayerShared();
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraLayerShared");
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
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

    /// <summary>Layer · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraLayerDeterministic : BrickComponent
    {
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>世界空间 X 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float X = 0f;
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkTraLayerDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraLayerDeterministic();
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraLayerDeterministic");
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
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
    public sealed class BkTraLayerIncremental : BrickComponent
    {
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>网格吸附步长（单位 m，范围 0f..16f）。</summary>
        public float SnapStep = 0.25f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkTraLayerIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraLayerIncremental();
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraLayerIncremental");
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
            if (SnapStep < 0f || SnapStep > 16f) { reason = "SnapStep 越界"; return false; }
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
    public sealed class BkTraLayerVerified : BrickComponent
    {
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>世界空间 X 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float X = 0f;
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkTraLayerVerified";
        public override BrickCost EstimateCost() => new BrickCost(115, 80, 24);

        public override void ResetToDefault()
        {
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraLayerVerified();
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraLayerVerified");
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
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
            h = h * 31 + Z.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + X.GetHashCode();
            h = h * 31 + Roll.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Yaw.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Snap · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraSnapCompact : BrickComponent
    {
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>网格吸附步长（单位 m，范围 0f..16f）。</summary>
        public float SnapStep = 0.25f;
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkTraSnapCompact";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 0);

        public override void ResetToDefault()
        {
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraSnapCompact();
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraSnapCompact");
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
            if (SnapStep < 0f || SnapStep > 16f) { reason = "SnapStep 越界"; return false; }
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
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

    /// <summary>Snap · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraSnapFast : BrickComponent
    {
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>网格吸附步长（单位 m，范围 0f..16f）。</summary>
        public float SnapStep = 0.25f;
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>世界空间 X 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float X = 0f;
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkTraSnapFast";
        public override BrickCost EstimateCost() => new BrickCost(61, 80, 24);

        public override void ResetToDefault()
        {
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraSnapFast();
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraSnapFast");
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
            if (SnapStep < 0f || SnapStep > 16f) { reason = "SnapStep 越界"; return false; }
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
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

    /// <summary>Snap · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraSnapPooled : BrickComponent
    {
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>网格吸附步长（单位 m，范围 0f..16f）。</summary>
        public float SnapStep = 0.25f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkTraSnapPooled";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraSnapPooled();
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraSnapPooled");
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
            if (SnapStep < 0f || SnapStep > 16f) { reason = "SnapStep 越界"; return false; }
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

    /// <summary>Snap · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraSnapBatched : BrickComponent
    {
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkTraSnapBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraSnapBatched();
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraSnapBatched");
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Snap · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraSnapCached : BrickComponent
    {
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>网格吸附步长（单位 m，范围 0f..16f）。</summary>
        public float SnapStep = 0.25f;
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkTraSnapCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraSnapCached();
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraSnapCached");
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
            if (SnapStep < 0f || SnapStep > 16f) { reason = "SnapStep 越界"; return false; }
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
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

    /// <summary>Snap · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraSnapStreamed : BrickComponent
    {
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>世界空间 X 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float X = 0f;
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkTraSnapStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraSnapStreamed();
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraSnapStreamed");
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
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

    /// <summary>Snap · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraSnapShared : BrickComponent
    {
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>网格吸附步长（单位 m，范围 0f..16f）。</summary>
        public float SnapStep = 0.25f;
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkTraSnapShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraSnapShared();
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraSnapShared");
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
            if (SnapStep < 0f || SnapStep > 16f) { reason = "SnapStep 越界"; return false; }
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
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

    /// <summary>Snap · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraSnapDeterministic : BrickComponent
    {
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>世界空间 X 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float X = 0f;
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkTraSnapDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraSnapDeterministic();
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraSnapDeterministic");
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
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

    /// <summary>Snap · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraSnapIncremental : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>网格吸附步长（单位 m，范围 0f..16f）。</summary>
        public float SnapStep = 0.25f;
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>世界空间 X 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float X = 0f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkTraSnapIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraSnapIncremental();
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraSnapIncremental");
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
            if (SnapStep < 0f || SnapStep > 16f) { reason = "SnapStep 越界"; return false; }
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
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

    /// <summary>Snap · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraSnapVerified : BrickComponent
    {
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkTraSnapVerified";
        public override BrickCost EstimateCost() => new BrickCost(115, 80, 24);

        public override void ResetToDefault()
        {
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraSnapVerified();
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraSnapVerified");
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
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
            h = h * 31 + Roll.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Yaw.GetHashCode();
            h = h * 31 + Damping.GetHashCode();
            h = h * 31 + Y.GetHashCode();
            h = h * 31 + Scale.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Grid · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraGridCompact : BrickComponent
    {
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>网格吸附步长（单位 m，范围 0f..16f）。</summary>
        public float SnapStep = 0.25f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkTraGridCompact";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 0);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraGridCompact();
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraGridCompact");
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
            if (SnapStep < 0f || SnapStep > 16f) { reason = "SnapStep 越界"; return false; }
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

    /// <summary>Grid · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraGridFast : BrickComponent
    {
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>网格吸附步长（单位 m，范围 0f..16f）。</summary>
        public float SnapStep = 0.25f;
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkTraGridFast";
        public override BrickCost EstimateCost() => new BrickCost(61, 80, 24);

        public override void ResetToDefault()
        {
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraGridFast();
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraGridFast");
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
            if (SnapStep < 0f || SnapStep > 16f) { reason = "SnapStep 越界"; return false; }
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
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

    /// <summary>Grid · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraGridPooled : BrickComponent
    {
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>网格吸附步长（单位 m，范围 0f..16f）。</summary>
        public float SnapStep = 0.25f;
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>世界空间 X 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float X = 0f;
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkTraGridPooled";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraGridPooled();
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraGridPooled");
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
            if (SnapStep < 0f || SnapStep > 16f) { reason = "SnapStep 越界"; return false; }
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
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

    /// <summary>Grid · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraGridBatched : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkTraGridBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraGridBatched();
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraGridBatched");
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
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

    /// <summary>Grid · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraGridCached : BrickComponent
    {
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkTraGridCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraGridCached();
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraGridCached");
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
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

    /// <summary>Grid · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraGridStreamed : BrickComponent
    {
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>插值阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkTraGridStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraGridStreamed();
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraGridStreamed");
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Grid · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraGridShared : BrickComponent
    {
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>世界空间 X 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float X = 0f;
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkTraGridShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraGridShared();
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraGridShared");
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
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

    /// <summary>Grid · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraGridDeterministic : BrickComponent
    {
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>世界空间 X 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float X = 0f;
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>偏航角（单位 deg，范围 -360f..360f）。</summary>
        public float Yaw = 0f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkTraGridDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 24);

        public override void ResetToDefault()
        {
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraGridDeterministic();
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraGridDeterministic");
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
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

    /// <summary>Grid · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraGridIncremental : BrickComponent
    {
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>统一缩放（单位 x，范围 0.001f..1000f）。</summary>
        public float Scale = 1f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>俯仰角（单位 deg，范围 -90f..90f）。</summary>
        public float Pitch = 0f;
        /// <summary>网格吸附步长（单位 m，范围 0f..16f）。</summary>
        public float SnapStep = 0.25f;
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkTraGridIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraGridIncremental();
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraGridIncremental");
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
            if (Scale < 0.001f || Scale > 1000f) { reason = "Scale 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Pitch < -90f || Pitch > 90f) { reason = "Pitch 越界"; return false; }
            if (SnapStep < 0f || SnapStep > 16f) { reason = "SnapStep 越界"; return false; }
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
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

    /// <summary>Grid · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraGridVerified : BrickComponent
    {
        /// <summary>网格吸附步长（单位 m，范围 0f..16f）。</summary>
        public float SnapStep = 0.25f;
        /// <summary>世界空间 Z 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Z = 0f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>世界空间 X 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float X = 0f;
        /// <summary>翻滚角（单位 deg，范围 -180f..180f）。</summary>
        public float Roll = 0f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkTraGridVerified";
        public override BrickCost EstimateCost() => new BrickCost(115, 80, 24);

        public override void ResetToDefault()
        {
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraGridVerified();
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraGridVerified");
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (SnapStep < 0f || SnapStep > 16f) { reason = "SnapStep 越界"; return false; }
            if (Z < -10000f || Z > 10000f) { reason = "Z 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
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
            h = h * 31 + SnapStep.GetHashCode();
            h = h * 31 + Z.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + X.GetHashCode();
            h = h * 31 + Roll.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
