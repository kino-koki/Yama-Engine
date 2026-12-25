// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.UI
{
    /// <summary>Toggle · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxToggleCompact : BrickComponent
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

        public override string ComponentKind => "BkUIxToggleCompact";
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
            var copy = new BkUIxToggleCompact();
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
            w.Write("kind", "BkUIxToggleCompact");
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

    /// <summary>Toggle · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxToggleFast : BrickComponent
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

        public override string ComponentKind => "BkUIxToggleFast";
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
            var copy = new BkUIxToggleFast();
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
            w.Write("kind", "BkUIxToggleFast");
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

    /// <summary>Toggle · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxTogglePooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkUIxTogglePooled";
        public override BrickCost EstimateCost() => new BrickCost(78, 80, 0);

        public override void ResetToDefault()
        {
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxTogglePooled();
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxTogglePooled");
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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

    /// <summary>Toggle · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxToggleBatched : BrickComponent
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

        public override string ComponentKind => "BkUIxToggleBatched";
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
            var copy = new BkUIxToggleBatched();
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
            w.Write("kind", "BkUIxToggleBatched");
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

    /// <summary>Toggle · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxToggleCached : BrickComponent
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

        public override string ComponentKind => "BkUIxToggleCached";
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
            var copy = new BkUIxToggleCached();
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
            w.Write("kind", "BkUIxToggleCached");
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

    /// <summary>Toggle · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxToggleStreamed : BrickComponent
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

        public override string ComponentKind => "BkUIxToggleStreamed";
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
            var copy = new BkUIxToggleStreamed();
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
            w.Write("kind", "BkUIxToggleStreamed");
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

    /// <summary>Toggle · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxToggleShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkUIxToggleShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxToggleShared();
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxToggleShared");
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Toggle · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxToggleDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkUIxToggleDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxToggleDeterministic();
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxToggleDeterministic");
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Toggle · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxToggleIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkUIxToggleIncremental";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 24);

        public override void ResetToDefault()
        {
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxToggleIncremental();
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxToggleIncremental");
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Toggle · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxToggleVerified : BrickComponent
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

        public override string ComponentKind => "BkUIxToggleVerified";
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
            var copy = new BkUIxToggleVerified();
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
            w.Write("kind", "BkUIxToggleVerified");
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

    /// <summary>Dropdown · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxDropdownCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkUIxDropdownCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxDropdownCompact();
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxDropdownCompact");
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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

    /// <summary>Dropdown · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxDropdownFast : BrickComponent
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

        public override string ComponentKind => "BkUIxDropdownFast";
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
            var copy = new BkUIxDropdownFast();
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
            w.Write("kind", "BkUIxDropdownFast");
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

    /// <summary>Dropdown · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxDropdownPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkUIxDropdownPooled";
        public override BrickCost EstimateCost() => new BrickCost(78, 80, 0);

        public override void ResetToDefault()
        {
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxDropdownPooled();
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxDropdownPooled");
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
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

    /// <summary>Dropdown · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxDropdownBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkUIxDropdownBatched";
        public override BrickCost EstimateCost() => new BrickCost(73, 88, 0);

        public override void ResetToDefault()
        {
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxDropdownBatched();
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxDropdownBatched");
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Dropdown · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxDropdownCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkUIxDropdownCached";
        public override BrickCost EstimateCost() => new BrickCost(93, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxDropdownCached();
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxDropdownCached");
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Dropdown · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxDropdownStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkUIxDropdownStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxDropdownStreamed();
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxDropdownStreamed");
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Dropdown · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxDropdownShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkUIxDropdownShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxDropdownShared();
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxDropdownShared");
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Dropdown · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxDropdownDeterministic : BrickComponent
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

        public override string ComponentKind => "BkUIxDropdownDeterministic";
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
            var copy = new BkUIxDropdownDeterministic();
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
            w.Write("kind", "BkUIxDropdownDeterministic");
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

    /// <summary>Dropdown · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxDropdownIncremental : BrickComponent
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

        public override string ComponentKind => "BkUIxDropdownIncremental";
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
            var copy = new BkUIxDropdownIncremental();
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
            w.Write("kind", "BkUIxDropdownIncremental");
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

    /// <summary>Dropdown · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxDropdownVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkUIxDropdownVerified";
        public override BrickCost EstimateCost() => new BrickCost(117, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxDropdownVerified();
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxDropdownVerified");
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Width.GetHashCode();
            h = h * 31 + Duration.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Padding.GetHashCode();
            h = h * 31 + (Interactive ? 1 : 0);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Cursor · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxCursorCompact : BrickComponent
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

        public override string ComponentKind => "BkUIxCursorCompact";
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
            var copy = new BkUIxCursorCompact();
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
            w.Write("kind", "BkUIxCursorCompact");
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

    /// <summary>Cursor · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxCursorFast : BrickComponent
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

        public override string ComponentKind => "BkUIxCursorFast";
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
            var copy = new BkUIxCursorFast();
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
            w.Write("kind", "BkUIxCursorFast");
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

    /// <summary>Cursor · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxCursorPooled : BrickComponent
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

        public override string ComponentKind => "BkUIxCursorPooled";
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
            var copy = new BkUIxCursorPooled();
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
            w.Write("kind", "BkUIxCursorPooled");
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

    /// <summary>Cursor · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxCursorBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkUIxCursorBatched";
        public override BrickCost EstimateCost() => new BrickCost(73, 88, 0);

        public override void ResetToDefault()
        {
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxCursorBatched();
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxCursorBatched");
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Cursor · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxCursorCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkUIxCursorCached";
        public override BrickCost EstimateCost() => new BrickCost(93, 88, 24);

        public override void ResetToDefault()
        {
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxCursorCached();
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxCursorCached");
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Cursor · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxCursorStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkUIxCursorStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxCursorStreamed();
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxCursorStreamed");
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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

    /// <summary>Cursor · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxCursorShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkUIxCursorShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxCursorShared();
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxCursorShared");
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Cursor · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxCursorDeterministic : BrickComponent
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

        public override string ComponentKind => "BkUIxCursorDeterministic";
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
            var copy = new BkUIxCursorDeterministic();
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
            w.Write("kind", "BkUIxCursorDeterministic");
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

    /// <summary>Cursor · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxCursorIncremental : BrickComponent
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

        public override string ComponentKind => "BkUIxCursorIncremental";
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
            var copy = new BkUIxCursorIncremental();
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
            w.Write("kind", "BkUIxCursorIncremental");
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

    /// <summary>Cursor · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxCursorVerified : BrickComponent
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

        public override string ComponentKind => "BkUIxCursorVerified";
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
            var copy = new BkUIxCursorVerified();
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
            w.Write("kind", "BkUIxCursorVerified");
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

    /// <summary>Theme · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxThemeCompact : BrickComponent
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

        public override string ComponentKind => "BkUIxThemeCompact";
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
            var copy = new BkUIxThemeCompact();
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
            w.Write("kind", "BkUIxThemeCompact");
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

    /// <summary>Theme · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxThemeFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkUIxThemeFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxThemeFast();
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxThemeFast");
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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

    /// <summary>Theme · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxThemePooled : BrickComponent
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

        public override string ComponentKind => "BkUIxThemePooled";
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
            var copy = new BkUIxThemePooled();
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
            w.Write("kind", "BkUIxThemePooled");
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

    /// <summary>Theme · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxThemeBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkUIxThemeBatched";
        public override BrickCost EstimateCost() => new BrickCost(73, 88, 0);

        public override void ResetToDefault()
        {
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxThemeBatched();
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxThemeBatched");
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Theme · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxThemeCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkUIxThemeCached";
        public override BrickCost EstimateCost() => new BrickCost(93, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxThemeCached();
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxThemeCached");
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Theme · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxThemeStreamed : BrickComponent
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

        public override string ComponentKind => "BkUIxThemeStreamed";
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
            var copy = new BkUIxThemeStreamed();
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
            w.Write("kind", "BkUIxThemeStreamed");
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

    /// <summary>Theme · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxThemeShared : BrickComponent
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

        public override string ComponentKind => "BkUIxThemeShared";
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
            var copy = new BkUIxThemeShared();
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
            w.Write("kind", "BkUIxThemeShared");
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

    /// <summary>Theme · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxThemeDeterministic : BrickComponent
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

        public override string ComponentKind => "BkUIxThemeDeterministic";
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
            var copy = new BkUIxThemeDeterministic();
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
            w.Write("kind", "BkUIxThemeDeterministic");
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

    /// <summary>Theme · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxThemeIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkUIxThemeIncremental";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxThemeIncremental();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxThemeIncremental");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Theme · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxThemeVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkUIxThemeVerified";
        public override BrickCost EstimateCost() => new BrickCost(117, 80, 24);

        public override void ResetToDefault()
        {
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxThemeVerified();
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxThemeVerified");
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Height.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Order.GetHashCode();
            h = h * 31 + Value.GetHashCode();
            h = h * 31 + Opacity.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
