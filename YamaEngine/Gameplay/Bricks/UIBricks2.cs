// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.UI
{
    /// <summary>Canvas · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxCanvasCompact : BrickComponent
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

        public override string ComponentKind => "BkUIxCanvasCompact";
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
            var copy = new BkUIxCanvasCompact();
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
            w.Write("kind", "BkUIxCanvasCompact");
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

    /// <summary>Canvas · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxCanvasFast : BrickComponent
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

        public override string ComponentKind => "BkUIxCanvasFast";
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
            var copy = new BkUIxCanvasFast();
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
            w.Write("kind", "BkUIxCanvasFast");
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

    /// <summary>Canvas · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxCanvasPooled : BrickComponent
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

        public override string ComponentKind => "BkUIxCanvasPooled";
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
            var copy = new BkUIxCanvasPooled();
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
            w.Write("kind", "BkUIxCanvasPooled");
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

    /// <summary>Canvas · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxCanvasBatched : BrickComponent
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

        public override string ComponentKind => "BkUIxCanvasBatched";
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
            var copy = new BkUIxCanvasBatched();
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
            w.Write("kind", "BkUIxCanvasBatched");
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

    /// <summary>Canvas · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxCanvasCached : BrickComponent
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

        public override string ComponentKind => "BkUIxCanvasCached";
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
            var copy = new BkUIxCanvasCached();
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
            w.Write("kind", "BkUIxCanvasCached");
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

    /// <summary>Canvas · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxCanvasStreamed : BrickComponent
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

        public override string ComponentKind => "BkUIxCanvasStreamed";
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
            var copy = new BkUIxCanvasStreamed();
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
            w.Write("kind", "BkUIxCanvasStreamed");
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

    /// <summary>Canvas · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxCanvasShared : BrickComponent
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

        public override string ComponentKind => "BkUIxCanvasShared";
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
            var copy = new BkUIxCanvasShared();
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
            w.Write("kind", "BkUIxCanvasShared");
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

    /// <summary>Canvas · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxCanvasDeterministic : BrickComponent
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

        public override string ComponentKind => "BkUIxCanvasDeterministic";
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
            var copy = new BkUIxCanvasDeterministic();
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
            w.Write("kind", "BkUIxCanvasDeterministic");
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

    /// <summary>Canvas · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxCanvasIncremental : BrickComponent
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

        public override string ComponentKind => "BkUIxCanvasIncremental";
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
            var copy = new BkUIxCanvasIncremental();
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
            w.Write("kind", "BkUIxCanvasIncremental");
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

    /// <summary>Canvas · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxCanvasVerified : BrickComponent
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

        public override string ComponentKind => "BkUIxCanvasVerified";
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
            var copy = new BkUIxCanvasVerified();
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
            w.Write("kind", "BkUIxCanvasVerified");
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

    /// <summary>Layout · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxLayoutCompact : BrickComponent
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

        public override string ComponentKind => "BkUIxLayoutCompact";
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
            var copy = new BkUIxLayoutCompact();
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
            w.Write("kind", "BkUIxLayoutCompact");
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

    /// <summary>Layout · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxLayoutFast : BrickComponent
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

        public override string ComponentKind => "BkUIxLayoutFast";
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
            var copy = new BkUIxLayoutFast();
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
            w.Write("kind", "BkUIxLayoutFast");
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

    /// <summary>Layout · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxLayoutPooled : BrickComponent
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

        public override string ComponentKind => "BkUIxLayoutPooled";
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
            var copy = new BkUIxLayoutPooled();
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
            w.Write("kind", "BkUIxLayoutPooled");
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

    /// <summary>Layout · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxLayoutBatched : BrickComponent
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

        public override string ComponentKind => "BkUIxLayoutBatched";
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
            var copy = new BkUIxLayoutBatched();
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
            w.Write("kind", "BkUIxLayoutBatched");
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

    /// <summary>Layout · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxLayoutCached : BrickComponent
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

        public override string ComponentKind => "BkUIxLayoutCached";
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
            var copy = new BkUIxLayoutCached();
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
            w.Write("kind", "BkUIxLayoutCached");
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

    /// <summary>Layout · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxLayoutStreamed : BrickComponent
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

        public override string ComponentKind => "BkUIxLayoutStreamed";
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
            var copy = new BkUIxLayoutStreamed();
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
            w.Write("kind", "BkUIxLayoutStreamed");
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

    /// <summary>Layout · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxLayoutShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkUIxLayoutShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxLayoutShared();
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxLayoutShared");
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Layout · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxLayoutDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkUIxLayoutDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxLayoutDeterministic();
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxLayoutDeterministic");
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Layout · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxLayoutIncremental : BrickComponent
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

        public override string ComponentKind => "BkUIxLayoutIncremental";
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
            var copy = new BkUIxLayoutIncremental();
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
            w.Write("kind", "BkUIxLayoutIncremental");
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

    /// <summary>Layout · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxLayoutVerified : BrickComponent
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

        public override string ComponentKind => "BkUIxLayoutVerified";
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
            var copy = new BkUIxLayoutVerified();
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
            w.Write("kind", "BkUIxLayoutVerified");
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

    /// <summary>Anchor · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxAnchorCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkUIxAnchorCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxAnchorCompact();
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxAnchorCompact");
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Anchor · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxAnchorFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkUIxAnchorFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxAnchorFast();
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxAnchorFast");
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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
    public sealed class BkUIxAnchorPooled : BrickComponent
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

        public override string ComponentKind => "BkUIxAnchorPooled";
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
            var copy = new BkUIxAnchorPooled();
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
            w.Write("kind", "BkUIxAnchorPooled");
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

    /// <summary>Anchor · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxAnchorBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkUIxAnchorBatched";
        public override BrickCost EstimateCost() => new BrickCost(73, 88, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxAnchorBatched();
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxAnchorBatched");
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Anchor · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxAnchorCached : BrickComponent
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

        public override string ComponentKind => "BkUIxAnchorCached";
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
            var copy = new BkUIxAnchorCached();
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
            w.Write("kind", "BkUIxAnchorCached");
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

    /// <summary>Anchor · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxAnchorStreamed : BrickComponent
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

        public override string ComponentKind => "BkUIxAnchorStreamed";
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
            var copy = new BkUIxAnchorStreamed();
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
            w.Write("kind", "BkUIxAnchorStreamed");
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

    /// <summary>Anchor · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxAnchorShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkUIxAnchorShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxAnchorShared();
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxAnchorShared");
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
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
    public sealed class BkUIxAnchorDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkUIxAnchorDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxAnchorDeterministic();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxAnchorDeterministic");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            StepIndex = r.ReadInt32("StepIndex", 0);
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
    public sealed class BkUIxAnchorIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkUIxAnchorIncremental";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 24);

        public override void ResetToDefault()
        {
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxAnchorIncremental();
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxAnchorIncremental");
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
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
    public sealed class BkUIxAnchorVerified : BrickComponent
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

        public override string ComponentKind => "BkUIxAnchorVerified";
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
            var copy = new BkUIxAnchorVerified();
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
            w.Write("kind", "BkUIxAnchorVerified");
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

    /// <summary>Padding · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxPaddingCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkUIxPaddingCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxPaddingCompact();
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxPaddingCompact");
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Padding · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxPaddingFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkUIxPaddingFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxPaddingFast();
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxPaddingFast");
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Padding · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxPaddingPooled : BrickComponent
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

        public override string ComponentKind => "BkUIxPaddingPooled";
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
            var copy = new BkUIxPaddingPooled();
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
            w.Write("kind", "BkUIxPaddingPooled");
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

    /// <summary>Padding · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxPaddingBatched : BrickComponent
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

        public override string ComponentKind => "BkUIxPaddingBatched";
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
            var copy = new BkUIxPaddingBatched();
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
            w.Write("kind", "BkUIxPaddingBatched");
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

    /// <summary>Padding · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxPaddingCached : BrickComponent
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

        public override string ComponentKind => "BkUIxPaddingCached";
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
            var copy = new BkUIxPaddingCached();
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
            w.Write("kind", "BkUIxPaddingCached");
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

    /// <summary>Padding · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxPaddingStreamed : BrickComponent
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

        public override string ComponentKind => "BkUIxPaddingStreamed";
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
            var copy = new BkUIxPaddingStreamed();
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
            w.Write("kind", "BkUIxPaddingStreamed");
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

    /// <summary>Padding · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxPaddingShared : BrickComponent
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

        public override string ComponentKind => "BkUIxPaddingShared";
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
            var copy = new BkUIxPaddingShared();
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
            w.Write("kind", "BkUIxPaddingShared");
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

    /// <summary>Padding · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxPaddingDeterministic : BrickComponent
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

        public override string ComponentKind => "BkUIxPaddingDeterministic";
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
            var copy = new BkUIxPaddingDeterministic();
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
            w.Write("kind", "BkUIxPaddingDeterministic");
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

    /// <summary>Padding · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxPaddingIncremental : BrickComponent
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

        public override string ComponentKind => "BkUIxPaddingIncremental";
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
            var copy = new BkUIxPaddingIncremental();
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
            w.Write("kind", "BkUIxPaddingIncremental");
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

    /// <summary>Padding · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxPaddingVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkUIxPaddingVerified";
        public override BrickCost EstimateCost() => new BrickCost(117, 80, 24);

        public override void ResetToDefault()
        {
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxPaddingVerified();
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxPaddingVerified");
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Value.GetHashCode();
            h = h * 31 + Opacity.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Width.GetHashCode();
            h = h * 31 + Duration.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
