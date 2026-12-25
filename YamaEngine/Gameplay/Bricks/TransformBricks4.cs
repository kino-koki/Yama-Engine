// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Transform
{
    /// <summary>Bounds · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraBoundsCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkTraBoundsCompact";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 0);

        public override void ResetToDefault()
        {
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraBoundsCompact();
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraBoundsCompact");
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Bounds · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraBoundsFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkTraBoundsFast";
        public override BrickCost EstimateCost() => new BrickCost(61, 80, 24);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraBoundsFast();
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraBoundsFast");
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Bounds · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraBoundsPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkTraBoundsPooled";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraBoundsPooled();
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraBoundsPooled");
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Bounds · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraBoundsBatched : BrickComponent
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

        public override string ComponentKind => "BkTraBoundsBatched";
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
            var copy = new BkTraBoundsBatched();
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
            w.Write("kind", "BkTraBoundsBatched");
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

    /// <summary>Bounds · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraBoundsCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkTraBoundsCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraBoundsCached();
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraBoundsCached");
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Bounds · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraBoundsStreamed : BrickComponent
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

        public override string ComponentKind => "BkTraBoundsStreamed";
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
            var copy = new BkTraBoundsStreamed();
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
            w.Write("kind", "BkTraBoundsStreamed");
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

    /// <summary>Bounds · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraBoundsShared : BrickComponent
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

        public override string ComponentKind => "BkTraBoundsShared";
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
            var copy = new BkTraBoundsShared();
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
            w.Write("kind", "BkTraBoundsShared");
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

    /// <summary>Bounds · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraBoundsDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkTraBoundsDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 24);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraBoundsDeterministic();
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraBoundsDeterministic");
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Bounds · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraBoundsIncremental : BrickComponent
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

        public override string ComponentKind => "BkTraBoundsIncremental";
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
            var copy = new BkTraBoundsIncremental();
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
            w.Write("kind", "BkTraBoundsIncremental");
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

    /// <summary>Bounds · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraBoundsVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkTraBoundsVerified";
        public override BrickCost EstimateCost() => new BrickCost(115, 80, 24);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraBoundsVerified();
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraBoundsVerified");
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Damping.GetHashCode();
            h = h * 31 + Y.GetHashCode();
            h = h * 31 + Scale.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Pitch.GetHashCode();
            h = h * 31 + SnapStep.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Extent · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraExtentCompact : BrickComponent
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

        public override string ComponentKind => "BkTraExtentCompact";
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
            var copy = new BkTraExtentCompact();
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
            w.Write("kind", "BkTraExtentCompact");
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

    /// <summary>Extent · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraExtentFast : BrickComponent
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

        public override string ComponentKind => "BkTraExtentFast";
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
            var copy = new BkTraExtentFast();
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
            w.Write("kind", "BkTraExtentFast");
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

    /// <summary>Extent · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraExtentPooled : BrickComponent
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

        public override string ComponentKind => "BkTraExtentPooled";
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
            var copy = new BkTraExtentPooled();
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
            w.Write("kind", "BkTraExtentPooled");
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

    /// <summary>Extent · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraExtentBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkTraExtentBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraExtentBatched();
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraExtentBatched");
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Extent · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraExtentCached : BrickComponent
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

        public override string ComponentKind => "BkTraExtentCached";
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
            var copy = new BkTraExtentCached();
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
            w.Write("kind", "BkTraExtentCached");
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

    /// <summary>Extent · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraExtentStreamed : BrickComponent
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

        public override string ComponentKind => "BkTraExtentStreamed";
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
            var copy = new BkTraExtentStreamed();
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
            w.Write("kind", "BkTraExtentStreamed");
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

    /// <summary>Extent · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraExtentShared : BrickComponent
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

        public override string ComponentKind => "BkTraExtentShared";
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
            var copy = new BkTraExtentShared();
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
            w.Write("kind", "BkTraExtentShared");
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

    /// <summary>Extent · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraExtentDeterministic : BrickComponent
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

        public override string ComponentKind => "BkTraExtentDeterministic";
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
            var copy = new BkTraExtentDeterministic();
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
            w.Write("kind", "BkTraExtentDeterministic");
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

    /// <summary>Extent · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraExtentIncremental : BrickComponent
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

        public override string ComponentKind => "BkTraExtentIncremental";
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
            var copy = new BkTraExtentIncremental();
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
            w.Write("kind", "BkTraExtentIncremental");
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

    /// <summary>Extent · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraExtentVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkTraExtentVerified";
        public override BrickCost EstimateCost() => new BrickCost(115, 80, 24);

        public override void ResetToDefault()
        {
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraExtentVerified();
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraExtentVerified");
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Y.GetHashCode();
            h = h * 31 + Scale.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Pitch.GetHashCode();
            h = h * 31 + SnapStep.GetHashCode();
            h = h * 31 + Z.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Origin · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraOriginCompact : BrickComponent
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

        public override string ComponentKind => "BkTraOriginCompact";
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
            var copy = new BkTraOriginCompact();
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
            w.Write("kind", "BkTraOriginCompact");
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

    /// <summary>Origin · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraOriginFast : BrickComponent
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

        public override string ComponentKind => "BkTraOriginFast";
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
            var copy = new BkTraOriginFast();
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
            w.Write("kind", "BkTraOriginFast");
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

    /// <summary>Origin · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraOriginPooled : BrickComponent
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

        public override string ComponentKind => "BkTraOriginPooled";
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
            var copy = new BkTraOriginPooled();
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
            w.Write("kind", "BkTraOriginPooled");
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

    /// <summary>Origin · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraOriginBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkTraOriginBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraOriginBatched();
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraOriginBatched");
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Origin · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraOriginCached : BrickComponent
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

        public override string ComponentKind => "BkTraOriginCached";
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
            var copy = new BkTraOriginCached();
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
            w.Write("kind", "BkTraOriginCached");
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

    /// <summary>Origin · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraOriginStreamed : BrickComponent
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

        public override string ComponentKind => "BkTraOriginStreamed";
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
            var copy = new BkTraOriginStreamed();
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
            w.Write("kind", "BkTraOriginStreamed");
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

    /// <summary>Origin · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraOriginShared : BrickComponent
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

        public override string ComponentKind => "BkTraOriginShared";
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
            var copy = new BkTraOriginShared();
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
            w.Write("kind", "BkTraOriginShared");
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

    /// <summary>Origin · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraOriginDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkTraOriginDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 24);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraOriginDeterministic();
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraOriginDeterministic");
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Origin · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraOriginIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkTraOriginIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraOriginIncremental();
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraOriginIncremental");
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Origin · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraOriginVerified : BrickComponent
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

        public override string ComponentKind => "BkTraOriginVerified";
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
            var copy = new BkTraOriginVerified();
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
            w.Write("kind", "BkTraOriginVerified");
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

    /// <summary>Tilt · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraTiltCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkTraTiltCompact";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 0);

        public override void ResetToDefault()
        {
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraTiltCompact();
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraTiltCompact");
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Tilt · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraTiltFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkTraTiltFast";
        public override BrickCost EstimateCost() => new BrickCost(61, 80, 24);

        public override void ResetToDefault()
        {
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraTiltFast();
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraTiltFast");
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Tilt · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraTiltPooled : BrickComponent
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

        public override string ComponentKind => "BkTraTiltPooled";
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
            var copy = new BkTraTiltPooled();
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
            w.Write("kind", "BkTraTiltPooled");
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

    /// <summary>Tilt · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraTiltBatched : BrickComponent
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

        public override string ComponentKind => "BkTraTiltBatched";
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
            var copy = new BkTraTiltBatched();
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
            w.Write("kind", "BkTraTiltBatched");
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

    /// <summary>Tilt · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraTiltCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkTraTiltCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraTiltCached();
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraTiltCached");
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Tilt · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraTiltStreamed : BrickComponent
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

        public override string ComponentKind => "BkTraTiltStreamed";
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
            var copy = new BkTraTiltStreamed();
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
            w.Write("kind", "BkTraTiltStreamed");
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

    /// <summary>Tilt · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraTiltShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkTraTiltShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraTiltShared();
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraTiltShared");
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Tilt · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraTiltDeterministic : BrickComponent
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

        public override string ComponentKind => "BkTraTiltDeterministic";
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
            var copy = new BkTraTiltDeterministic();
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
            w.Write("kind", "BkTraTiltDeterministic");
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

    /// <summary>Tilt · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraTiltIncremental : BrickComponent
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

        public override string ComponentKind => "BkTraTiltIncremental";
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
            var copy = new BkTraTiltIncremental();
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
            w.Write("kind", "BkTraTiltIncremental");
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

    /// <summary>Tilt · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraTiltVerified : BrickComponent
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

        public override string ComponentKind => "BkTraTiltVerified";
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
            var copy = new BkTraTiltVerified();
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
            w.Write("kind", "BkTraTiltVerified");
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

}
