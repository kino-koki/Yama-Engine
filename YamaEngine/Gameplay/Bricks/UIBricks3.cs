// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.UI
{
    /// <summary>Scroll · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxScrollCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkUIxScrollCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxScrollCompact();
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxScrollCompact");
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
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
            if (Opacity < 0f || Opacity > 1f) { reason = "Opacity 越界"; return false; }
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

    /// <summary>Scroll · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxScrollFast : BrickComponent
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

        public override string ComponentKind => "BkUIxScrollFast";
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
            var copy = new BkUIxScrollFast();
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
            w.Write("kind", "BkUIxScrollFast");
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

    /// <summary>Scroll · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxScrollPooled : BrickComponent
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

        public override string ComponentKind => "BkUIxScrollPooled";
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
            var copy = new BkUIxScrollPooled();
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
            w.Write("kind", "BkUIxScrollPooled");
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

    /// <summary>Scroll · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxScrollBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkUIxScrollBatched";
        public override BrickCost EstimateCost() => new BrickCost(73, 88, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxScrollBatched();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxScrollBatched");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Scroll · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxScrollCached : BrickComponent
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

        public override string ComponentKind => "BkUIxScrollCached";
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
            var copy = new BkUIxScrollCached();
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
            w.Write("kind", "BkUIxScrollCached");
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

    /// <summary>Scroll · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxScrollStreamed : BrickComponent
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

        public override string ComponentKind => "BkUIxScrollStreamed";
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
            var copy = new BkUIxScrollStreamed();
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
            w.Write("kind", "BkUIxScrollStreamed");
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

    /// <summary>Scroll · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxScrollShared : BrickComponent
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

        public override string ComponentKind => "BkUIxScrollShared";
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
            var copy = new BkUIxScrollShared();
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
            w.Write("kind", "BkUIxScrollShared");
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

    /// <summary>Scroll · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxScrollDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkUIxScrollDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxScrollDeterministic();
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxScrollDeterministic");
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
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

    /// <summary>Scroll · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxScrollIncremental : BrickComponent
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

        public override string ComponentKind => "BkUIxScrollIncremental";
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
            var copy = new BkUIxScrollIncremental();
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
            w.Write("kind", "BkUIxScrollIncremental");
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

    /// <summary>Scroll · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxScrollVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkUIxScrollVerified";
        public override BrickCost EstimateCost() => new BrickCost(117, 80, 24);

        public override void ResetToDefault()
        {
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Tag = "";
            Order = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxScrollVerified();
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxScrollVerified");
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Order < 0 || Order > 65535) { reason = "Order 越界"; return false; }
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
            h = h * 31 + Padding.GetHashCode();
            h = h * 31 + (Interactive ? 1 : 0);
            h = h * 31 + Height.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Order.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Tooltip · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxTooltipCompact : BrickComponent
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

        public override string ComponentKind => "BkUIxTooltipCompact";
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
            var copy = new BkUIxTooltipCompact();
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
            w.Write("kind", "BkUIxTooltipCompact");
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

    /// <summary>Tooltip · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxTooltipFast : BrickComponent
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

        public override string ComponentKind => "BkUIxTooltipFast";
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
            var copy = new BkUIxTooltipFast();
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
            w.Write("kind", "BkUIxTooltipFast");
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

    /// <summary>Tooltip · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxTooltipPooled : BrickComponent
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

        public override string ComponentKind => "BkUIxTooltipPooled";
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
            var copy = new BkUIxTooltipPooled();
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
            w.Write("kind", "BkUIxTooltipPooled");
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

    /// <summary>Tooltip · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxTooltipBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkUIxTooltipBatched";
        public override BrickCost EstimateCost() => new BrickCost(73, 88, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Order = 0;
            Value = 0f;
            Opacity = 1f;
            Quality = 2;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxTooltipBatched();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Order = Order;
            copy.Value = Value;
            copy.Opacity = Opacity;
            copy.Quality = Quality;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxTooltipBatched");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Order", Order);
            w.Write("Value", Value);
            w.Write("Opacity", Opacity);
            w.Write("Quality", Quality);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Order = r.ReadInt32("Order", 0);
            Value = r.ReadSingle("Value", 0f);
            Opacity = r.ReadSingle("Opacity", 1f);
            Quality = r.ReadInt32("Quality", 2);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Tooltip · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxTooltipCached : BrickComponent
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

        public override string ComponentKind => "BkUIxTooltipCached";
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
            var copy = new BkUIxTooltipCached();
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
            w.Write("kind", "BkUIxTooltipCached");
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

    /// <summary>Tooltip · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxTooltipStreamed : BrickComponent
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

        public override string ComponentKind => "BkUIxTooltipStreamed";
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
            var copy = new BkUIxTooltipStreamed();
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
            w.Write("kind", "BkUIxTooltipStreamed");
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

    /// <summary>Tooltip · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxTooltipShared : BrickComponent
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

        public override string ComponentKind => "BkUIxTooltipShared";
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
            var copy = new BkUIxTooltipShared();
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
            w.Write("kind", "BkUIxTooltipShared");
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

    /// <summary>Tooltip · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxTooltipDeterministic : BrickComponent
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

        public override string ComponentKind => "BkUIxTooltipDeterministic";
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
            var copy = new BkUIxTooltipDeterministic();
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
            w.Write("kind", "BkUIxTooltipDeterministic");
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

    /// <summary>Tooltip · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxTooltipIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkUIxTooltipIncremental";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxTooltipIncremental();
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxTooltipIncremental");
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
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

    /// <summary>Tooltip · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxTooltipVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkUIxTooltipVerified";
        public override BrickCost EstimateCost() => new BrickCost(117, 80, 24);

        public override void ResetToDefault()
        {
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxTooltipVerified();
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxTooltipVerified");
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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
            h = h * 31 + Duration.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Padding.GetHashCode();
            h = h * 31 + (Interactive ? 1 : 0);
            h = h * 31 + Height.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>InputField · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxInputFieldCompact : BrickComponent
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

        public override string ComponentKind => "BkUIxInputFieldCompact";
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
            var copy = new BkUIxInputFieldCompact();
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
            w.Write("kind", "BkUIxInputFieldCompact");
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

    /// <summary>InputField · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxInputFieldFast : BrickComponent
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

        public override string ComponentKind => "BkUIxInputFieldFast";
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
            var copy = new BkUIxInputFieldFast();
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
            w.Write("kind", "BkUIxInputFieldFast");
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

    /// <summary>InputField · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxInputFieldPooled : BrickComponent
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

        public override string ComponentKind => "BkUIxInputFieldPooled";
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
            var copy = new BkUIxInputFieldPooled();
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
            w.Write("kind", "BkUIxInputFieldPooled");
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

    /// <summary>InputField · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxInputFieldBatched : BrickComponent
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

        public override string ComponentKind => "BkUIxInputFieldBatched";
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
            var copy = new BkUIxInputFieldBatched();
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
            w.Write("kind", "BkUIxInputFieldBatched");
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

    /// <summary>InputField · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxInputFieldCached : BrickComponent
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

        public override string ComponentKind => "BkUIxInputFieldCached";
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
            var copy = new BkUIxInputFieldCached();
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
            w.Write("kind", "BkUIxInputFieldCached");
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

    /// <summary>InputField · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxInputFieldStreamed : BrickComponent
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

        public override string ComponentKind => "BkUIxInputFieldStreamed";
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
            var copy = new BkUIxInputFieldStreamed();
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
            w.Write("kind", "BkUIxInputFieldStreamed");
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

    /// <summary>InputField · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxInputFieldShared : BrickComponent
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

        public override string ComponentKind => "BkUIxInputFieldShared";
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
            var copy = new BkUIxInputFieldShared();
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
            w.Write("kind", "BkUIxInputFieldShared");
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

    /// <summary>InputField · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxInputFieldDeterministic : BrickComponent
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

        public override string ComponentKind => "BkUIxInputFieldDeterministic";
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
            var copy = new BkUIxInputFieldDeterministic();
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
            w.Write("kind", "BkUIxInputFieldDeterministic");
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

    /// <summary>InputField · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxInputFieldIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkUIxInputFieldIncremental";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxInputFieldIncremental();
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxInputFieldIncremental");
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Width < 0f || Width > 8192f) { reason = "Width 越界"; return false; }
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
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

    /// <summary>InputField · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxInputFieldVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkUIxInputFieldVerified";
        public override BrickCost EstimateCost() => new BrickCost(117, 80, 24);

        public override void ResetToDefault()
        {
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxInputFieldVerified();
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxInputFieldVerified");
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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
            h = h * 31 + Duration.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Padding.GetHashCode();
            h = h * 31 + (Interactive ? 1 : 0);
            h = h * 31 + Height.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Image · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkUIxImageCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkUIxImageCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            Height = 40f;
            Priority = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxImageCompact();
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.Height = Height;
            copy.Priority = Priority;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxImageCompact");
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("Height", Height);
            w.Write("Priority", Priority);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            Height = r.ReadSingle("Height", 40f);
            Priority = r.ReadInt32("Priority", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Duration < 0f || Duration > 10f) { reason = "Duration 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Padding < 0f || Padding > 256f) { reason = "Padding 越界"; return false; }
            if (Height < 0f || Height > 8192f) { reason = "Height 越界"; return false; }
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

    /// <summary>Image · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkUIxImageFast : BrickComponent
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

        public override string ComponentKind => "BkUIxImageFast";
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
            var copy = new BkUIxImageFast();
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
            w.Write("kind", "BkUIxImageFast");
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

    /// <summary>Image · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkUIxImagePooled : BrickComponent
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

        public override string ComponentKind => "BkUIxImagePooled";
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
            var copy = new BkUIxImagePooled();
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
            w.Write("kind", "BkUIxImagePooled");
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

    /// <summary>Image · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkUIxImageBatched : BrickComponent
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

        public override string ComponentKind => "BkUIxImageBatched";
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
            var copy = new BkUIxImageBatched();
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
            w.Write("kind", "BkUIxImageBatched");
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

    /// <summary>Image · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkUIxImageCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkUIxImageCached";
        public override BrickCost EstimateCost() => new BrickCost(93, 88, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Width = 100f;
            Duration = 0.2f;
            Version = 1;
            Padding = 4f;
            Interactive = true;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkUIxImageCached();
            copy.Quality = Quality;
            copy.Width = Width;
            copy.Duration = Duration;
            copy.Version = Version;
            copy.Padding = Padding;
            copy.Interactive = Interactive;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkUIxImageCached");
            w.Write("Quality", Quality);
            w.Write("Width", Width);
            w.Write("Duration", Duration);
            w.Write("Version", Version);
            w.Write("Padding", Padding);
            w.Write("Interactive", Interactive);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Width = r.ReadSingle("Width", 100f);
            Duration = r.ReadSingle("Duration", 0.2f);
            Version = r.ReadInt32("Version", 1);
            Padding = r.ReadSingle("Padding", 4f);
            Interactive = r.ReadBool("Interactive", true);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Image · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkUIxImageStreamed : BrickComponent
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

        public override string ComponentKind => "BkUIxImageStreamed";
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
            var copy = new BkUIxImageStreamed();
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
            w.Write("kind", "BkUIxImageStreamed");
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

    /// <summary>Image · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkUIxImageShared : BrickComponent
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

        public override string ComponentKind => "BkUIxImageShared";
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
            var copy = new BkUIxImageShared();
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
            w.Write("kind", "BkUIxImageShared");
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

    /// <summary>Image · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkUIxImageDeterministic : BrickComponent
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

        public override string ComponentKind => "BkUIxImageDeterministic";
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
            var copy = new BkUIxImageDeterministic();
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
            w.Write("kind", "BkUIxImageDeterministic");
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

    /// <summary>Image · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkUIxImageIncremental : BrickComponent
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

        public override string ComponentKind => "BkUIxImageIncremental";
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
            var copy = new BkUIxImageIncremental();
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
            w.Write("kind", "BkUIxImageIncremental");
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

    /// <summary>Image · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkUIxImageVerified : BrickComponent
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

        public override string ComponentKind => "BkUIxImageVerified";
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
            var copy = new BkUIxImageVerified();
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
            w.Write("kind", "BkUIxImageVerified");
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
