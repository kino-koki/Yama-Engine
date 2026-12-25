// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Transform
{
    /// <summary>Twist · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraTwistCompact : BrickComponent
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

        public override string ComponentKind => "BkTraTwistCompact";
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
            var copy = new BkTraTwistCompact();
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
            w.Write("kind", "BkTraTwistCompact");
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

    /// <summary>Twist · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraTwistFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkTraTwistFast";
        public override BrickCost EstimateCost() => new BrickCost(61, 80, 24);

        public override void ResetToDefault()
        {
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraTwistFast();
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraTwistFast");
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Twist · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraTwistPooled : BrickComponent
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

        public override string ComponentKind => "BkTraTwistPooled";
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
            var copy = new BkTraTwistPooled();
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
            w.Write("kind", "BkTraTwistPooled");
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

    /// <summary>Twist · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraTwistBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkTraTwistBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraTwistBatched();
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraTwistBatched");
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Twist · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraTwistCached : BrickComponent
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

        public override string ComponentKind => "BkTraTwistCached";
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
            var copy = new BkTraTwistCached();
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
            w.Write("kind", "BkTraTwistCached");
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

    /// <summary>Twist · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraTwistStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkTraTwistStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraTwistStreamed();
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraTwistStreamed");
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Twist · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraTwistShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkTraTwistShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraTwistShared();
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraTwistShared");
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Twist · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraTwistDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkTraTwistDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 24);

        public override void ResetToDefault()
        {
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraTwistDeterministic();
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraTwistDeterministic");
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Twist · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraTwistIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkTraTwistIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraTwistIncremental();
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraTwistIncremental");
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Twist · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraTwistVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkTraTwistVerified";
        public override BrickCost EstimateCost() => new BrickCost(115, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraTwistVerified();
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraTwistVerified");
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + X.GetHashCode();
            h = h * 31 + Roll.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Yaw.GetHashCode();
            h = h * 31 + Damping.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Bend · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraBendCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkTraBendCompact";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraBendCompact();
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraBendCompact");
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Bend · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraBendFast : BrickComponent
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

        public override string ComponentKind => "BkTraBendFast";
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
            var copy = new BkTraBendFast();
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
            w.Write("kind", "BkTraBendFast");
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

    /// <summary>Bend · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraBendPooled : BrickComponent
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

        public override string ComponentKind => "BkTraBendPooled";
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
            var copy = new BkTraBendPooled();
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
            w.Write("kind", "BkTraBendPooled");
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

    /// <summary>Bend · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraBendBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkTraBendBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraBendBatched();
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraBendBatched");
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Bend · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraBendCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkTraBendCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraBendCached();
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraBendCached");
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Bend · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraBendStreamed : BrickComponent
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

        public override string ComponentKind => "BkTraBendStreamed";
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
            var copy = new BkTraBendStreamed();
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
            w.Write("kind", "BkTraBendStreamed");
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

    /// <summary>Bend · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraBendShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkTraBendShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraBendShared();
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraBendShared");
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Bend · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraBendDeterministic : BrickComponent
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

        public override string ComponentKind => "BkTraBendDeterministic";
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
            var copy = new BkTraBendDeterministic();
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
            w.Write("kind", "BkTraBendDeterministic");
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

    /// <summary>Bend · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraBendIncremental : BrickComponent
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

        public override string ComponentKind => "BkTraBendIncremental";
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
            var copy = new BkTraBendIncremental();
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
            w.Write("kind", "BkTraBendIncremental");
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

    /// <summary>Bend · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraBendVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkTraBendVerified";
        public override BrickCost EstimateCost() => new BrickCost(115, 80, 24);

        public override void ResetToDefault()
        {
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraBendVerified();
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraBendVerified");
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Pitch.GetHashCode();
            h = h * 31 + SnapStep.GetHashCode();
            h = h * 31 + Z.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + X.GetHashCode();
            h = h * 31 + Roll.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Warp · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraWarpCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkTraWarpCompact";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraWarpCompact();
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraWarpCompact");
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Warp · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraWarpFast : BrickComponent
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

        public override string ComponentKind => "BkTraWarpFast";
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
            var copy = new BkTraWarpFast();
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
            w.Write("kind", "BkTraWarpFast");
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

    /// <summary>Warp · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraWarpPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkTraWarpPooled";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraWarpPooled();
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraWarpPooled");
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Warp · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraWarpBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkTraWarpBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraWarpBatched();
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraWarpBatched");
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Warp · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraWarpCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkTraWarpCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraWarpCached();
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraWarpCached");
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Warp · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraWarpStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkTraWarpStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraWarpStreamed();
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraWarpStreamed");
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Warp · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraWarpShared : BrickComponent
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

        public override string ComponentKind => "BkTraWarpShared";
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
            var copy = new BkTraWarpShared();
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
            w.Write("kind", "BkTraWarpShared");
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

    /// <summary>Warp · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraWarpDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkTraWarpDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 24);

        public override void ResetToDefault()
        {
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraWarpDeterministic();
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraWarpDeterministic");
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Warp · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraWarpIncremental : BrickComponent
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

        public override string ComponentKind => "BkTraWarpIncremental";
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
            var copy = new BkTraWarpIncremental();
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
            w.Write("kind", "BkTraWarpIncremental");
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

    /// <summary>Warp · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraWarpVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkTraWarpVerified";
        public override BrickCost EstimateCost() => new BrickCost(115, 80, 24);

        public override void ResetToDefault()
        {
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraWarpVerified();
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraWarpVerified");
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + X.GetHashCode();
            h = h * 31 + Roll.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Yaw.GetHashCode();
            h = h * 31 + Damping.GetHashCode();
            h = h * 31 + Y.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Follow · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraFollowCompact : BrickComponent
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

        public override string ComponentKind => "BkTraFollowCompact";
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
            var copy = new BkTraFollowCompact();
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
            w.Write("kind", "BkTraFollowCompact");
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

    /// <summary>Follow · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraFollowFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkTraFollowFast";
        public override BrickCost EstimateCost() => new BrickCost(61, 80, 24);

        public override void ResetToDefault()
        {
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraFollowFast();
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraFollowFast");
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Follow · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraFollowPooled : BrickComponent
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

        public override string ComponentKind => "BkTraFollowPooled";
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
            var copy = new BkTraFollowPooled();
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
            w.Write("kind", "BkTraFollowPooled");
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

    /// <summary>Follow · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraFollowBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkTraFollowBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraFollowBatched();
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraFollowBatched");
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Follow · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraFollowCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkTraFollowCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraFollowCached();
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraFollowCached");
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Follow · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraFollowStreamed : BrickComponent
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

        public override string ComponentKind => "BkTraFollowStreamed";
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
            var copy = new BkTraFollowStreamed();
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
            w.Write("kind", "BkTraFollowStreamed");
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

    /// <summary>Follow · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraFollowShared : BrickComponent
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

        public override string ComponentKind => "BkTraFollowShared";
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
            var copy = new BkTraFollowShared();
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
            w.Write("kind", "BkTraFollowShared");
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

    /// <summary>Follow · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraFollowDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkTraFollowDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 24);

        public override void ResetToDefault()
        {
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraFollowDeterministic();
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraFollowDeterministic");
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Follow · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraFollowIncremental : BrickComponent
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

        public override string ComponentKind => "BkTraFollowIncremental";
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
            var copy = new BkTraFollowIncremental();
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
            w.Write("kind", "BkTraFollowIncremental");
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

    /// <summary>Follow · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraFollowVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkTraFollowVerified";
        public override BrickCost EstimateCost() => new BrickCost(115, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraFollowVerified();
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraFollowVerified");
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + X.GetHashCode();
            h = h * 31 + Roll.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Yaw.GetHashCode();
            h = h * 31 + Damping.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
