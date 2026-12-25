// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.UI
{
    /// <summary>Transition · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxTransitionCompact : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>宽度（单位 px，范围 0f..8192f）。</summary>
        public float Width = 100f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkUIxTransitionCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxTransitionCompact();
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxTransitionCompact");
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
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
    public sealed class BkUIxTransitionFast : BrickComponent
    {
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Duration = 0.2f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内边距（单位 px，范围 0f..256f）。</summary>
        public float Padding = 4f;
        /// <summary>可交互（单位 -，范围 0..0）。</summary>
        public bool Interactive = true;
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkUIxTransitionFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxTransitionFast();
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxTransitionFast");
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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

    /// <summary>Transition · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxTransitionPooled : BrickComponent
    {
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkUIxTransitionPooled";
        public override BrickCost EstimateCost() => new BrickCost(78, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxTransitionPooled();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxTransitionPooled");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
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
    public sealed class BkUIxTransitionBatched : BrickComponent
    {
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>宽度（单位 px，范围 0f..8192f）。</summary>
        public float Width = 100f;
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Duration = 0.2f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkUIxTransitionBatched";
        public override BrickCost EstimateCost() => new BrickCost(73, 88, 0);

        public override void ResetToDefault()
        {
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxTransitionBatched();
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxTransitionBatched");
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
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
    public sealed class BkUIxTransitionCached : BrickComponent
    {
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Duration = 0.2f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内边距（单位 px，范围 0f..256f）。</summary>
        public float Padding = 4f;
        /// <summary>可交互（单位 -，范围 0..0）。</summary>
        public bool Interactive = true;
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkUIxTransitionCached";
        public override BrickCost EstimateCost() => new BrickCost(93, 88, 24);

        public override void ResetToDefault()
        {
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxTransitionCached();
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxTransitionCached");
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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

    /// <summary>Transition · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxTransitionStreamed : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内边距（单位 px，范围 0f..256f）。</summary>
        public float Padding = 4f;
        /// <summary>可交互（单位 -，范围 0..0）。</summary>
        public bool Interactive = true;
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkUIxTransitionStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxTransitionStreamed();
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxTransitionStreamed");
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Transition · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxTransitionShared : BrickComponent
    {
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkUIxTransitionShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxTransitionShared();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxTransitionShared");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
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
    public sealed class BkUIxTransitionDeterministic : BrickComponent
    {
        /// <summary>内边距（单位 px，范围 0f..256f）。</summary>
        public float Padding = 4f;
        /// <summary>可交互（单位 -，范围 0..0）。</summary>
        public bool Interactive = true;
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkUIxTransitionDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxTransitionDeterministic();
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxTransitionDeterministic");
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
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
    public sealed class BkUIxTransitionIncremental : BrickComponent
    {
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Duration = 0.2f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内边距（单位 px，范围 0f..256f）。</summary>
        public float Padding = 4f;
        /// <summary>可交互（单位 -，范围 0..0）。</summary>
        public bool Interactive = true;
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkUIxTransitionIncremental";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 24);

        public override void ResetToDefault()
        {
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxTransitionIncremental();
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxTransitionIncremental");
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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

    /// <summary>Transition · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxTransitionVerified : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>宽度（单位 px，范围 0f..8192f）。</summary>
        public float Width = 100f;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkUIxTransitionVerified";
        public override BrickCost EstimateCost() => new BrickCost(117, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxTransitionVerified();
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxTransitionVerified");
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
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
            h = h * 31 + Order.GetHashCode();
            h = h * 31 + Value.GetHashCode();
            h = h * 31 + Opacity.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Width.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Modal · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxModalCompact : BrickComponent
    {
        /// <summary>可交互（单位 -，范围 0..0）。</summary>
        public bool Interactive = true;
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkUIxModalCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxModalCompact();
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxModalCompact");
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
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

    /// <summary>Modal · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxModalFast : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内边距（单位 px，范围 0f..256f）。</summary>
        public float Padding = 4f;
        /// <summary>可交互（单位 -，范围 0..0）。</summary>
        public bool Interactive = true;
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkUIxModalFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxModalFast();
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxModalFast");
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Modal · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxModalPooled : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>宽度（单位 px，范围 0f..8192f）。</summary>
        public float Width = 100f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkUIxModalPooled";
        public override BrickCost EstimateCost() => new BrickCost(78, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxModalPooled();
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxModalPooled");
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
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

    /// <summary>Modal · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxModalBatched : BrickComponent
    {
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkUIxModalBatched";
        public override BrickCost EstimateCost() => new BrickCost(73, 88, 0);

        public override void ResetToDefault()
        {
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxModalBatched();
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxModalBatched");
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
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

    /// <summary>Modal · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxModalCached : BrickComponent
    {
        /// <summary>可交互（单位 -，范围 0..0）。</summary>
        public bool Interactive = true;
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkUIxModalCached";
        public override BrickCost EstimateCost() => new BrickCost(93, 88, 24);

        public override void ResetToDefault()
        {
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxModalCached();
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxModalCached");
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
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

    /// <summary>Modal · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxModalStreamed : BrickComponent
    {
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>宽度（单位 px，范围 0f..8192f）。</summary>
        public float Width = 100f;
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Duration = 0.2f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkUIxModalStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxModalStreamed();
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxModalStreamed");
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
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

    /// <summary>Modal · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxModalShared : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>宽度（单位 px，范围 0f..8192f）。</summary>
        public float Width = 100f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkUIxModalShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxModalShared();
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxModalShared");
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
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

    /// <summary>Modal · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxModalDeterministic : BrickComponent
    {
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Duration = 0.2f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内边距（单位 px，范围 0f..256f）。</summary>
        public float Padding = 4f;
        /// <summary>可交互（单位 -，范围 0..0）。</summary>
        public bool Interactive = true;
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkUIxModalDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxModalDeterministic();
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxModalDeterministic");
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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

    /// <summary>Modal · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxModalIncremental : BrickComponent
    {
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Duration = 0.2f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内边距（单位 px，范围 0f..256f）。</summary>
        public float Padding = 4f;
        /// <summary>可交互（单位 -，范围 0..0）。</summary>
        public bool Interactive = true;
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkUIxModalIncremental";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 24);

        public override void ResetToDefault()
        {
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxModalIncremental();
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxModalIncremental");
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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

    /// <summary>Modal · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxModalVerified : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内边距（单位 px，范围 0f..256f）。</summary>
        public float Padding = 4f;
        /// <summary>可交互（单位 -，范围 0..0）。</summary>
        public bool Interactive = true;
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkUIxModalVerified";
        public override BrickCost EstimateCost() => new BrickCost(117, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxModalVerified();
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxModalVerified");
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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
            h = h * 31 + Padding.GetHashCode();
            h = h * 31 + (Interactive ? 1 : 0);
            h = h * 31 + Height.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Binding · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxBindingCompact : BrickComponent
    {
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkUIxBindingCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxBindingCompact();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxBindingCompact");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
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

    /// <summary>Binding · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxBindingFast : BrickComponent
    {
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkUIxBindingFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxBindingFast();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxBindingFast");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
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

    /// <summary>Binding · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxBindingPooled : BrickComponent
    {
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkUIxBindingPooled";
        public override BrickCost EstimateCost() => new BrickCost(78, 80, 0);

        public override void ResetToDefault()
        {
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxBindingPooled();
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxBindingPooled");
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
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

    /// <summary>Binding · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxBindingBatched : BrickComponent
    {
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>宽度（单位 px，范围 0f..8192f）。</summary>
        public float Width = 100f;
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Duration = 0.2f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkUIxBindingBatched";
        public override BrickCost EstimateCost() => new BrickCost(73, 88, 0);

        public override void ResetToDefault()
        {
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxBindingBatched();
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxBindingBatched");
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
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

    /// <summary>Binding · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxBindingCached : BrickComponent
    {
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>宽度（单位 px，范围 0f..8192f）。</summary>
        public float Width = 100f;
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Duration = 0.2f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内边距（单位 px，范围 0f..256f）。</summary>
        public float Padding = 4f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkUIxBindingCached";
        public override BrickCost EstimateCost() => new BrickCost(93, 88, 24);

        public override void ResetToDefault()
        {
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxBindingCached();
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxBindingCached");
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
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

    /// <summary>Binding · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxBindingStreamed : BrickComponent
    {
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkUIxBindingStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxBindingStreamed();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxBindingStreamed");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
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

    /// <summary>Binding · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxBindingShared : BrickComponent
    {
        /// <summary>宽度（单位 px，范围 0f..8192f）。</summary>
        public float Width = 100f;
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Duration = 0.2f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内边距（单位 px，范围 0f..256f）。</summary>
        public float Padding = 4f;
        /// <summary>可交互（单位 -，范围 0..0）。</summary>
        public bool Interactive = true;
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkUIxBindingShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxBindingShared();
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxBindingShared");
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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

    /// <summary>Binding · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxBindingDeterministic : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>宽度（单位 px，范围 0f..8192f）。</summary>
        public float Width = 100f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkUIxBindingDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxBindingDeterministic();
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxBindingDeterministic");
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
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

    /// <summary>Binding · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxBindingIncremental : BrickComponent
    {
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Duration = 0.2f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内边距（单位 px，范围 0f..256f）。</summary>
        public float Padding = 4f;
        /// <summary>可交互（单位 -，范围 0..0）。</summary>
        public bool Interactive = true;
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkUIxBindingIncremental";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 24);

        public override void ResetToDefault()
        {
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxBindingIncremental();
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxBindingIncremental");
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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

    /// <summary>Binding · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxBindingVerified : BrickComponent
    {
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>宽度（单位 px，范围 0f..8192f）。</summary>
        public float Width = 100f;
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Duration = 0.2f;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkUIxBindingVerified";
        public override BrickCost EstimateCost() => new BrickCost(117, 80, 24);

        public override void ResetToDefault()
        {
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxBindingVerified();
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxBindingVerified");
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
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
            h = h * 31 + Order.GetHashCode();
            h = h * 31 + Value.GetHashCode();
            h = h * 31 + Opacity.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Width.GetHashCode();
            h = h * 31 + Duration.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Focus · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxFocusCompact : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>宽度（单位 px，范围 0f..8192f）。</summary>
        public float Width = 100f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkUIxFocusCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxFocusCompact();
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxFocusCompact");
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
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

    /// <summary>Focus · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxFocusFast : BrickComponent
    {
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>宽度（单位 px，范围 0f..8192f）。</summary>
        public float Width = 100f;
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Duration = 0.2f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内边距（单位 px，范围 0f..256f）。</summary>
        public float Padding = 4f;
        /// <summary>可交互（单位 -，范围 0..0）。</summary>
        public bool Interactive = true;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkUIxFocusFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxFocusFast();
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxFocusFast");
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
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

    /// <summary>Focus · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxFocusPooled : BrickComponent
    {
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>宽度（单位 px，范围 0f..8192f）。</summary>
        public float Width = 100f;
        /// <summary>过渡时长（单位 s，范围 0f..10f）。</summary>
        public float Duration = 0.2f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内边距（单位 px，范围 0f..256f）。</summary>
        public float Padding = 4f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkUIxFocusPooled";
        public override BrickCost EstimateCost() => new BrickCost(78, 80, 0);

        public override void ResetToDefault()
        {
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxFocusPooled();
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxFocusPooled");
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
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

    /// <summary>Focus · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxFocusBatched : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>宽度（单位 px，范围 0f..8192f）。</summary>
        public float Width = 100f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkUIxFocusBatched";
        public override BrickCost EstimateCost() => new BrickCost(73, 88, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxFocusBatched();
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxFocusBatched");
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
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

    /// <summary>Focus · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxFocusCached : BrickComponent
    {
        /// <summary>可交互（单位 -，范围 0..0）。</summary>
        public bool Interactive = true;
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkUIxFocusCached";
        public override BrickCost EstimateCost() => new BrickCost(93, 88, 24);

        public override void ResetToDefault()
        {
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxFocusCached();
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxFocusCached");
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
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

    /// <summary>Focus · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxFocusStreamed : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>宽度（单位 px，范围 0f..8192f）。</summary>
        public float Width = 100f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkUIxFocusStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxFocusStreamed();
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxFocusStreamed");
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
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

    /// <summary>Focus · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxFocusShared : BrickComponent
    {
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkUIxFocusShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxFocusShared();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxFocusShared");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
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

    /// <summary>Focus · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxFocusDeterministic : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>宽度（单位 px，范围 0f..8192f）。</summary>
        public float Width = 100f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkUIxFocusDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxFocusDeterministic();
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxFocusDeterministic");
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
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

    /// <summary>Focus · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxFocusIncremental : BrickComponent
    {
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>绘制顺序（单位 -，范围 0..65535）。</summary>
        public int Order = 0;
        /// <summary>归一化取值（单位 -，范围 0f..1f）。</summary>
        public float Value = 0f;
        /// <summary>不透明度（单位 -，范围 0f..1f）。</summary>
        public float Opacity = 1f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkUIxFocusIncremental";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 24);

        public override void ResetToDefault()
        {
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxFocusIncremental();
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxFocusIncremental");
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
            if (Value < 0f || Value > 1f) { reason = "Value 越界"; return false; }
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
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

    /// <summary>Focus · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxFocusVerified : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内边距（单位 px，范围 0f..256f）。</summary>
        public float Padding = 4f;
        /// <summary>可交互（单位 -，范围 0..0）。</summary>
        public bool Interactive = true;
        /// <summary>高度（单位 px，范围 0f..8192f）。</summary>
        public float Height = 40f;
        /// <summary>输入优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkUIxFocusVerified";
        public override BrickCost EstimateCost() => new BrickCost(117, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxFocusVerified();
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxFocusVerified");
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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
            h = h * 31 + Padding.GetHashCode();
            h = h * 31 + (Interactive ? 1 : 0);
            h = h * 31 + Height.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
