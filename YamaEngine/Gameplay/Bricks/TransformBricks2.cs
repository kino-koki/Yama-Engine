// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Transform
{
    /// <summary>Anchor · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraAnchorCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkTraAnchorCompact";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 0);

        public override void ResetToDefault()
        {
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraAnchorCompact();
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraAnchorCompact");
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Anchor · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraAnchorFast : BrickComponent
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

        public override string ComponentKind => "BkTraAnchorFast";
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
            var copy = new BkTraAnchorFast();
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
            w.Write("kind", "BkTraAnchorFast");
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

    /// <summary>Anchor · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraAnchorPooled : BrickComponent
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

        public override string ComponentKind => "BkTraAnchorPooled";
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
            var copy = new BkTraAnchorPooled();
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
            w.Write("kind", "BkTraAnchorPooled");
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

    /// <summary>Anchor · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraAnchorBatched : BrickComponent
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

        public override string ComponentKind => "BkTraAnchorBatched";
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
            var copy = new BkTraAnchorBatched();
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
            w.Write("kind", "BkTraAnchorBatched");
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

    /// <summary>Anchor · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraAnchorCached : BrickComponent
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

        public override string ComponentKind => "BkTraAnchorCached";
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
            var copy = new BkTraAnchorCached();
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
            w.Write("kind", "BkTraAnchorCached");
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

    /// <summary>Anchor · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraAnchorStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkTraAnchorStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraAnchorStreamed();
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraAnchorStreamed");
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Anchor · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraAnchorShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkTraAnchorShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraAnchorShared();
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraAnchorShared");
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Anchor · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraAnchorDeterministic : BrickComponent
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

        public override string ComponentKind => "BkTraAnchorDeterministic";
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
            var copy = new BkTraAnchorDeterministic();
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
            w.Write("kind", "BkTraAnchorDeterministic");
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

    /// <summary>Anchor · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraAnchorIncremental : BrickComponent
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

        public override string ComponentKind => "BkTraAnchorIncremental";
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
            var copy = new BkTraAnchorIncremental();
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
            w.Write("kind", "BkTraAnchorIncremental");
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

    /// <summary>Anchor · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraAnchorVerified : BrickComponent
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

        public override string ComponentKind => "BkTraAnchorVerified";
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
            var copy = new BkTraAnchorVerified();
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
            w.Write("kind", "BkTraAnchorVerified");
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

    /// <summary>Offset · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraOffsetCompact : BrickComponent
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

        public override string ComponentKind => "BkTraOffsetCompact";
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
            var copy = new BkTraOffsetCompact();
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
            w.Write("kind", "BkTraOffsetCompact");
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

    /// <summary>Offset · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraOffsetFast : BrickComponent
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

        public override string ComponentKind => "BkTraOffsetFast";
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
            var copy = new BkTraOffsetFast();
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
            w.Write("kind", "BkTraOffsetFast");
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

    /// <summary>Offset · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraOffsetPooled : BrickComponent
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

        public override string ComponentKind => "BkTraOffsetPooled";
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
            var copy = new BkTraOffsetPooled();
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
            w.Write("kind", "BkTraOffsetPooled");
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

    /// <summary>Offset · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraOffsetBatched : BrickComponent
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

        public override string ComponentKind => "BkTraOffsetBatched";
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
            var copy = new BkTraOffsetBatched();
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
            w.Write("kind", "BkTraOffsetBatched");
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

    /// <summary>Offset · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraOffsetCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkTraOffsetCached";
        public override BrickCost EstimateCost() => new BrickCost(85, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraOffsetCached();
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraOffsetCached");
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Offset · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraOffsetStreamed : BrickComponent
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

        public override string ComponentKind => "BkTraOffsetStreamed";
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
            var copy = new BkTraOffsetStreamed();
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
            w.Write("kind", "BkTraOffsetStreamed");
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

    /// <summary>Offset · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraOffsetShared : BrickComponent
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

        public override string ComponentKind => "BkTraOffsetShared";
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
            var copy = new BkTraOffsetShared();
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
            w.Write("kind", "BkTraOffsetShared");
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

    /// <summary>Offset · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraOffsetDeterministic : BrickComponent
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

        public override string ComponentKind => "BkTraOffsetDeterministic";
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
            var copy = new BkTraOffsetDeterministic();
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
            w.Write("kind", "BkTraOffsetDeterministic");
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

    /// <summary>Offset · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraOffsetIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkTraOffsetIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraOffsetIncremental();
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraOffsetIncremental");
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Offset · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraOffsetVerified : BrickComponent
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

        public override string ComponentKind => "BkTraOffsetVerified";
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
            var copy = new BkTraOffsetVerified();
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
            w.Write("kind", "BkTraOffsetVerified");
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

    /// <summary>Skew · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraSkewCompact : BrickComponent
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

        public override string ComponentKind => "BkTraSkewCompact";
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
            var copy = new BkTraSkewCompact();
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
            w.Write("kind", "BkTraSkewCompact");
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

    /// <summary>Skew · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraSkewFast : BrickComponent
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

        public override string ComponentKind => "BkTraSkewFast";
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
            var copy = new BkTraSkewFast();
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
            w.Write("kind", "BkTraSkewFast");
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

    /// <summary>Skew · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraSkewPooled : BrickComponent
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

        public override string ComponentKind => "BkTraSkewPooled";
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
            var copy = new BkTraSkewPooled();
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
            w.Write("kind", "BkTraSkewPooled");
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

    /// <summary>Skew · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraSkewBatched : BrickComponent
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

        public override string ComponentKind => "BkTraSkewBatched";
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
            var copy = new BkTraSkewBatched();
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
            w.Write("kind", "BkTraSkewBatched");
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

    /// <summary>Skew · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraSkewCached : BrickComponent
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

        public override string ComponentKind => "BkTraSkewCached";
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
            var copy = new BkTraSkewCached();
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
            w.Write("kind", "BkTraSkewCached");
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

    /// <summary>Skew · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraSkewStreamed : BrickComponent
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

        public override string ComponentKind => "BkTraSkewStreamed";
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
            var copy = new BkTraSkewStreamed();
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
            w.Write("kind", "BkTraSkewStreamed");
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

    /// <summary>Skew · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraSkewShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkTraSkewShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            X = 0f;
            Roll = 0f;
            Version = 1;
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraSkewShared();
            copy.X = X;
            copy.Roll = Roll;
            copy.Version = Version;
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraSkewShared");
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("Version", Version);
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            Version = r.ReadInt32("Version", 1);
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Skew · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraSkewDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkTraSkewDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 24);

        public override void ResetToDefault()
        {
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraSkewDeterministic();
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraSkewDeterministic");
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Skew · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraSkewIncremental : BrickComponent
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

        public override string ComponentKind => "BkTraSkewIncremental";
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
            var copy = new BkTraSkewIncremental();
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
            w.Write("kind", "BkTraSkewIncremental");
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

    /// <summary>Skew · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraSkewVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkTraSkewVerified";
        public override BrickCost EstimateCost() => new BrickCost(115, 80, 24);

        public override void ResetToDefault()
        {
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraSkewVerified();
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraSkewVerified");
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Scale.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Pitch.GetHashCode();
            h = h * 31 + SnapStep.GetHashCode();
            h = h * 31 + Z.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Shear · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkTraShearCompact : BrickComponent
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

        public override string ComponentKind => "BkTraShearCompact";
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
            var copy = new BkTraShearCompact();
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
            w.Write("kind", "BkTraShearCompact");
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

    /// <summary>Shear · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkTraShearFast : BrickComponent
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

        public override string ComponentKind => "BkTraShearFast";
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
            var copy = new BkTraShearFast();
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
            w.Write("kind", "BkTraShearFast");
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

    /// <summary>Shear · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkTraShearPooled : BrickComponent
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

        public override string ComponentKind => "BkTraShearPooled";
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
            var copy = new BkTraShearPooled();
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
            w.Write("kind", "BkTraShearPooled");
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

    /// <summary>Shear · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkTraShearBatched : BrickComponent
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

        public override string ComponentKind => "BkTraShearBatched";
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
            var copy = new BkTraShearBatched();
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
            w.Write("kind", "BkTraShearBatched");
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

    /// <summary>Shear · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkTraShearCached : BrickComponent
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

        public override string ComponentKind => "BkTraShearCached";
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
            var copy = new BkTraShearCached();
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
            w.Write("kind", "BkTraShearCached");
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

    /// <summary>Shear · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkTraShearStreamed : BrickComponent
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

        public override string ComponentKind => "BkTraShearStreamed";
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
            var copy = new BkTraShearStreamed();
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
            w.Write("kind", "BkTraShearStreamed");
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

    /// <summary>Shear · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkTraShearShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkTraShearShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Yaw = 0f;
            Damping = 0.1f;
            Y = 0f;
            Scale = 1f;
            Tag = "";
            Pitch = 0f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraShearShared();
            copy.Yaw = Yaw;
            copy.Damping = Damping;
            copy.Y = Y;
            copy.Scale = Scale;
            copy.Tag = Tag;
            copy.Pitch = Pitch;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraShearShared");
            w.Write("Yaw", Yaw);
            w.Write("Damping", Damping);
            w.Write("Y", Y);
            w.Write("Scale", Scale);
            w.Write("Tag", Tag);
            w.Write("Pitch", Pitch);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Yaw = r.ReadSingle("Yaw", 0f);
            Damping = r.ReadSingle("Damping", 0.1f);
            Y = r.ReadSingle("Y", 0f);
            Scale = r.ReadSingle("Scale", 1f);
            Tag = r.ReadString("Tag", "");
            Pitch = r.ReadSingle("Pitch", 0f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Shear · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkTraShearDeterministic : BrickComponent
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

        public override string ComponentKind => "BkTraShearDeterministic";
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
            var copy = new BkTraShearDeterministic();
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
            w.Write("kind", "BkTraShearDeterministic");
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

    /// <summary>Shear · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkTraShearIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkTraShearIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Pitch = 0f;
            SnapStep = 0.25f;
            Z = 0f;
            Priority = 0;
            X = 0f;
            Roll = 0f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkTraShearIncremental();
            copy.Pitch = Pitch;
            copy.SnapStep = SnapStep;
            copy.Z = Z;
            copy.Priority = Priority;
            copy.X = X;
            copy.Roll = Roll;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkTraShearIncremental");
            w.Write("Pitch", Pitch);
            w.Write("SnapStep", SnapStep);
            w.Write("Z", Z);
            w.Write("Priority", Priority);
            w.Write("X", X);
            w.Write("Roll", Roll);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 0f);
            SnapStep = r.ReadSingle("SnapStep", 0.25f);
            Z = r.ReadSingle("Z", 0f);
            Priority = r.ReadInt32("Priority", 0);
            X = r.ReadSingle("X", 0f);
            Roll = r.ReadSingle("Roll", 0f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Shear · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkTraShearVerified : BrickComponent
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

        public override string ComponentKind => "BkTraShearVerified";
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
            var copy = new BkTraShearVerified();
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
            w.Write("kind", "BkTraShearVerified");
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

}
