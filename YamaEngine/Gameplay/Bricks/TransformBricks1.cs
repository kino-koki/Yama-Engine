// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Transform
{
    /// <summary>Position · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraPositionCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkTraPositionCompact";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 0);

        public override void ResetToDefault()
        {
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraPositionCompact();
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraPositionCompact");
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Position · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraPositionFast : BrickComponent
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

        public override string ComponentKind => "BkTraPositionFast";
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
            var copy = new BkTraPositionFast();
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
            w.Write("kind", "BkTraPositionFast");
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

    /// <summary>Position · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraPositionPooled : BrickComponent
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

        public override string ComponentKind => "BkTraPositionPooled";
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
            var copy = new BkTraPositionPooled();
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
            w.Write("kind", "BkTraPositionPooled");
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

    /// <summary>Position · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraPositionBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkTraPositionBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraPositionBatched();
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraPositionBatched");
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Position · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraPositionCached : BrickComponent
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

        public override string ComponentKind => "BkTraPositionCached";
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
            var copy = new BkTraPositionCached();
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
            w.Write("kind", "BkTraPositionCached");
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

    /// <summary>Position · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraPositionStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkTraPositionStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraPositionStreamed();
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraPositionStreamed");
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Position · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraPositionShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkTraPositionShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraPositionShared();
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraPositionShared");
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Position · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraPositionDeterministic : BrickComponent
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

        public override string ComponentKind => "BkTraPositionDeterministic";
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
            var copy = new BkTraPositionDeterministic();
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
            w.Write("kind", "BkTraPositionDeterministic");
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

    /// <summary>Position · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraPositionIncremental : BrickComponent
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

        public override string ComponentKind => "BkTraPositionIncremental";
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
            var copy = new BkTraPositionIncremental();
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
            w.Write("kind", "BkTraPositionIncremental");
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

    /// <summary>Position · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraPositionVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkTraPositionVerified";
        public override BrickCost EstimateCost() => new BrickCost(115, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraPositionVerified();
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraPositionVerified");
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Pitch.GetHashCode();
            h = h * 31 + SnapStep.GetHashCode();
            h = h * 31 + Z.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + X.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Rotation · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraRotationCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkTraRotationCompact";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 0);

        public override void ResetToDefault()
        {
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraRotationCompact();
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraRotationCompact");
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Rotation · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraRotationFast : BrickComponent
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

        public override string ComponentKind => "BkTraRotationFast";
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
            var copy = new BkTraRotationFast();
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
            w.Write("kind", "BkTraRotationFast");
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

    /// <summary>Rotation · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraRotationPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkTraRotationPooled";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraRotationPooled();
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraRotationPooled");
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Rotation · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraRotationBatched : BrickComponent
    {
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
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkTraRotationBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraRotationBatched();
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraRotationBatched");
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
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

    /// <summary>Rotation · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraRotationCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkTraRotationCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraRotationCached();
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraRotationCached");
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Rotation · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraRotationStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkTraRotationStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraRotationStreamed();
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraRotationStreamed");
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Rotation · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraRotationShared : BrickComponent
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

        public override string ComponentKind => "BkTraRotationShared";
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
            var copy = new BkTraRotationShared();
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
            w.Write("kind", "BkTraRotationShared");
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

    /// <summary>Rotation · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraRotationDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkTraRotationDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 24);

        public override void ResetToDefault()
        {
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraRotationDeterministic();
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraRotationDeterministic");
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Rotation · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraRotationIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkTraRotationIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraRotationIncremental();
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraRotationIncremental");
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Rotation · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraRotationVerified : BrickComponent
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

        public override string ComponentKind => "BkTraRotationVerified";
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
            var copy = new BkTraRotationVerified();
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
            w.Write("kind", "BkTraRotationVerified");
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

    /// <summary>Scale · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraScaleCompact : BrickComponent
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

        public override string ComponentKind => "BkTraScaleCompact";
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
            var copy = new BkTraScaleCompact();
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
            w.Write("kind", "BkTraScaleCompact");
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

    /// <summary>Scale · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraScaleFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkTraScaleFast";
        public override BrickCost EstimateCost() => new BrickCost(61, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraScaleFast();
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraScaleFast");
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Scale · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraScalePooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkTraScalePooled";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraScalePooled();
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraScalePooled");
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Scale · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraScaleBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkTraScaleBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraScaleBatched();
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraScaleBatched");
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Scale · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraScaleCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkTraScaleCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraScaleCached();
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraScaleCached");
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Scale · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraScaleStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkTraScaleStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraScaleStreamed();
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraScaleStreamed");
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Scale · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraScaleShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkTraScaleShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraScaleShared();
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraScaleShared");
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Scale · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraScaleDeterministic : BrickComponent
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

        public override string ComponentKind => "BkTraScaleDeterministic";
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
            var copy = new BkTraScaleDeterministic();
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
            w.Write("kind", "BkTraScaleDeterministic");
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

    /// <summary>Scale · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraScaleIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkTraScaleIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraScaleIncremental();
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraScaleIncremental");
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Scale · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraScaleVerified : BrickComponent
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

        public override string ComponentKind => "BkTraScaleVerified";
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
            var copy = new BkTraScaleVerified();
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
            w.Write("kind", "BkTraScaleVerified");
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

    /// <summary>Pivot · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraPivotCompact : BrickComponent
    {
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
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkTraPivotCompact";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 0);

        public override void ResetToDefault()
        {
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraPivotCompact();
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraPivotCompact");
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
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

    /// <summary>Pivot · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraPivotFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkTraPivotFast";
        public override BrickCost EstimateCost() => new BrickCost(61, 80, 24);

        public override void ResetToDefault()
        {
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraPivotFast();
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraPivotFast");
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Pivot · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraPivotPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkTraPivotPooled";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraPivotPooled();
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraPivotPooled");
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Pivot · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraPivotBatched : BrickComponent
    {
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
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkTraPivotBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraPivotBatched();
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraPivotBatched");
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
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

    /// <summary>Pivot · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraPivotCached : BrickComponent
    {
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
        /// <summary>世界空间 Y 坐标（单位 m，范围 -10000f..10000f）。</summary>
        public float Y = 0f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkTraPivotCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraPivotCached();
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraPivotCached");
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (X < -10000f || X > 10000f) { reason = "X 越界"; return false; }
            if (Roll < -180f || Roll > 180f) { reason = "Roll 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Yaw < -360f || Yaw > 360f) { reason = "Yaw 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Y < -10000f || Y > 10000f) { reason = "Y 越界"; return false; }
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

    /// <summary>Pivot · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraPivotStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkTraPivotStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraPivotStreamed();
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraPivotStreamed");
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Pivot · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraPivotShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkTraPivotShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraPivotShared();
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraPivotShared");
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Pivot · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraPivotDeterministic : BrickComponent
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

        public override string ComponentKind => "BkTraPivotDeterministic";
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
            var copy = new BkTraPivotDeterministic();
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
            w.Write("kind", "BkTraPivotDeterministic");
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

    /// <summary>Pivot · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraPivotIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkTraPivotIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraPivotIncremental();
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraPivotIncremental");
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Pivot · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraPivotVerified : BrickComponent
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

        public override string ComponentKind => "BkTraPivotVerified";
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
            var copy = new BkTraPivotVerified();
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
            w.Write("kind", "BkTraPivotVerified");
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

}
