// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.UI
{
    /// <summary>Panel · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxPanelCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkUIxPanelCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxPanelCompact();
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxPanelCompact");
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Panel · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxPanelFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkUIxPanelFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxPanelFast();
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxPanelFast");
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Panel · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxPanelPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkUIxPanelPooled";
        public override BrickCost EstimateCost() => new BrickCost(78, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxPanelPooled();
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxPanelPooled");
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Panel · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxPanelBatched : BrickComponent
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

        public override string ComponentKind => "BkUIxPanelBatched";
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
            var copy = new BkUIxPanelBatched();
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
            w.Write("kind", "BkUIxPanelBatched");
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

    /// <summary>Panel · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxPanelCached : BrickComponent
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

        public override string ComponentKind => "BkUIxPanelCached";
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
            var copy = new BkUIxPanelCached();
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
            w.Write("kind", "BkUIxPanelCached");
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

    /// <summary>Panel · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxPanelStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkUIxPanelStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxPanelStreamed();
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxPanelStreamed");
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Panel · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxPanelShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkUIxPanelShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxPanelShared();
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxPanelShared");
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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

    /// <summary>Panel · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxPanelDeterministic : BrickComponent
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

        public override string ComponentKind => "BkUIxPanelDeterministic";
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
            var copy = new BkUIxPanelDeterministic();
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
            w.Write("kind", "BkUIxPanelDeterministic");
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

    /// <summary>Panel · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxPanelIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkUIxPanelIncremental";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 24);

        public override void ResetToDefault()
        {
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxPanelIncremental();
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxPanelIncremental");
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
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

    /// <summary>Panel · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxPanelVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkUIxPanelVerified";
        public override BrickCost EstimateCost() => new BrickCost(117, 80, 24);

        public override void ResetToDefault()
        {
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxPanelVerified();
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxPanelVerified");
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Opacity.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Width.GetHashCode();
            h = h * 31 + Duration.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Padding.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Label · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxLabelCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkUIxLabelCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxLabelCompact();
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxLabelCompact");
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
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

    /// <summary>Label · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxLabelFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkUIxLabelFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxLabelFast();
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxLabelFast");
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Label · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxLabelPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkUIxLabelPooled";
        public override BrickCost EstimateCost() => new BrickCost(78, 80, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxLabelPooled();
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxLabelPooled");
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Label · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxLabelBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkUIxLabelBatched";
        public override BrickCost EstimateCost() => new BrickCost(73, 88, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxLabelBatched();
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxLabelBatched");
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Label · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxLabelCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkUIxLabelCached";
        public override BrickCost EstimateCost() => new BrickCost(93, 88, 24);

        public override void ResetToDefault()
        {
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxLabelCached();
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxLabelCached");
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Label · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxLabelStreamed : BrickComponent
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

        public override string ComponentKind => "BkUIxLabelStreamed";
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
            var copy = new BkUIxLabelStreamed();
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
            w.Write("kind", "BkUIxLabelStreamed");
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

    /// <summary>Label · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxLabelShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkUIxLabelShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxLabelShared();
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxLabelShared");
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Label · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxLabelDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkUIxLabelDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxLabelDeterministic();
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxLabelDeterministic");
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Label · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxLabelIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkUIxLabelIncremental";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 24);

        public override void ResetToDefault()
        {
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxLabelIncremental();
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxLabelIncremental");
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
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

    /// <summary>Label · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxLabelVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkUIxLabelVerified";
        public override BrickCost EstimateCost() => new BrickCost(117, 80, 24);

        public override void ResetToDefault()
        {
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxLabelVerified();
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxLabelVerified");
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Opacity.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Width.GetHashCode();
            h = h * 31 + Duration.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Padding.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Button · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxButtonCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkUIxButtonCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxButtonCompact();
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxButtonCompact");
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Button · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxButtonFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkUIxButtonFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxButtonFast();
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxButtonFast");
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Button · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxButtonPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkUIxButtonPooled";
        public override BrickCost EstimateCost() => new BrickCost(78, 80, 0);

        public override void ResetToDefault()
        {
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxButtonPooled();
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxButtonPooled");
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Button · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxButtonBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkUIxButtonBatched";
        public override BrickCost EstimateCost() => new BrickCost(73, 88, 0);

        public override void ResetToDefault()
        {
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxButtonBatched();
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxButtonBatched");
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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

    /// <summary>Button · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxButtonCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkUIxButtonCached";
        public override BrickCost EstimateCost() => new BrickCost(93, 88, 24);

        public override void ResetToDefault()
        {
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxButtonCached();
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxButtonCached");
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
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

    /// <summary>Button · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxButtonStreamed : BrickComponent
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

        public override string ComponentKind => "BkUIxButtonStreamed";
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
            var copy = new BkUIxButtonStreamed();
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
            w.Write("kind", "BkUIxButtonStreamed");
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

    /// <summary>Button · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxButtonShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkUIxButtonShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxButtonShared();
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxButtonShared");
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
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

    /// <summary>Button · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxButtonDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkUIxButtonDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxButtonDeterministic();
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxButtonDeterministic");
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Button · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxButtonIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkUIxButtonIncremental";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 24);

        public override void ResetToDefault()
        {
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxButtonIncremental();
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxButtonIncremental");
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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

    /// <summary>Button · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxButtonVerified : BrickComponent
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

        public override string ComponentKind => "BkUIxButtonVerified";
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
            var copy = new BkUIxButtonVerified();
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
            w.Write("kind", "BkUIxButtonVerified");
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

    /// <summary>Slider · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxSliderCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkUIxSliderCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxSliderCompact();
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxSliderCompact");
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Slider · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxSliderFast : BrickComponent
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

        public override string ComponentKind => "BkUIxSliderFast";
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
            var copy = new BkUIxSliderFast();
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
            w.Write("kind", "BkUIxSliderFast");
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

    /// <summary>Slider · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxSliderPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkUIxSliderPooled";
        public override BrickCost EstimateCost() => new BrickCost(78, 80, 0);

        public override void ResetToDefault()
        {
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxSliderPooled();
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxSliderPooled");
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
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

    /// <summary>Slider · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxSliderBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkUIxSliderBatched";
        public override BrickCost EstimateCost() => new BrickCost(73, 88, 0);

        public override void ResetToDefault()
        {
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxSliderBatched();
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxSliderBatched");
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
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

    /// <summary>Slider · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxSliderCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkUIxSliderCached";
        public override BrickCost EstimateCost() => new BrickCost(93, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxSliderCached();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxSliderCached");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Slider · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxSliderStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkUIxSliderStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxSliderStreamed();
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxSliderStreamed");
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Slider · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxSliderShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkUIxSliderShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxSliderShared();
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxSliderShared");
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Slider · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxSliderDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkUIxSliderDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxSliderDeterministic();
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxSliderDeterministic");
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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

    /// <summary>Slider · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxSliderIncremental : BrickComponent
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

        public override string ComponentKind => "BkUIxSliderIncremental";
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
            var copy = new BkUIxSliderIncremental();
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
            w.Write("kind", "BkUIxSliderIncremental");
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

    /// <summary>Slider · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxSliderVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkUIxSliderVerified";
        public override BrickCost EstimateCost() => new BrickCost(117, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxSliderVerified();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxSliderVerified");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Order.GetHashCode();
            h = h * 31 + Value.GetHashCode();
            h = h * 31 + Opacity.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
