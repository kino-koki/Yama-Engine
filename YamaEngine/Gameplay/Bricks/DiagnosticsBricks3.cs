// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Diagnostics
{
    /// <summary>Heatmap · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaHeatmapCompact : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkDiaHeatmapCompact";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHeatmapCompact();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHeatmapCompact");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Heatmap · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaHeatmapFast : BrickComponent
    {
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkDiaHeatmapFast";
        public override BrickCost EstimateCost() => new BrickCost(62, 80, 24);

        public override void ResetToDefault()
        {
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHeatmapFast();
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHeatmapFast");
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Heatmap · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaHeatmapPooled : BrickComponent
    {
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkDiaHeatmapPooled";
        public override BrickCost EstimateCost() => new BrickCost(89, 80, 0);

        public override void ResetToDefault()
        {
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHeatmapPooled();
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHeatmapPooled");
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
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

    /// <summary>Heatmap · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaHeatmapBatched : BrickComponent
    {
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkDiaHeatmapBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHeatmapBatched();
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHeatmapBatched");
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Heatmap · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaHeatmapCached : BrickComponent
    {
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkDiaHeatmapCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHeatmapCached();
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHeatmapCached");
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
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

    /// <summary>Heatmap · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaHeatmapStreamed : BrickComponent
    {
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkDiaHeatmapStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHeatmapStreamed();
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHeatmapStreamed");
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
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

    /// <summary>Heatmap · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaHeatmapShared : BrickComponent
    {
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkDiaHeatmapShared";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 0);

        public override void ResetToDefault()
        {
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHeatmapShared();
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHeatmapShared");
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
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

    /// <summary>Heatmap · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaHeatmapDeterministic : BrickComponent
    {
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkDiaHeatmapDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHeatmapDeterministic();
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHeatmapDeterministic");
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Heatmap · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaHeatmapIncremental : BrickComponent
    {
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkDiaHeatmapIncremental";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHeatmapIncremental();
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHeatmapIncremental");
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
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

    /// <summary>Heatmap · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaHeatmapVerified : BrickComponent
    {
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkDiaHeatmapVerified";
        public override BrickCost EstimateCost() => new BrickCost(110, 80, 24);

        public override void ResetToDefault()
        {
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHeatmapVerified();
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHeatmapVerified");
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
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
            h = h * 31 + Depth.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + (Verbose ? 1 : 0);
            h = h * 31 + Samples.GetHashCode();
            h = h * 31 + Window.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Gauge · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaGaugeCompact : BrickComponent
    {
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkDiaGaugeCompact";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaGaugeCompact();
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaGaugeCompact");
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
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

    /// <summary>Gauge · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaGaugeFast : BrickComponent
    {
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkDiaGaugeFast";
        public override BrickCost EstimateCost() => new BrickCost(62, 80, 24);

        public override void ResetToDefault()
        {
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaGaugeFast();
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaGaugeFast");
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Gauge · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaGaugePooled : BrickComponent
    {
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkDiaGaugePooled";
        public override BrickCost EstimateCost() => new BrickCost(89, 80, 0);

        public override void ResetToDefault()
        {
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaGaugePooled();
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaGaugePooled");
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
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

    /// <summary>Gauge · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaGaugeBatched : BrickComponent
    {
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkDiaGaugeBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaGaugeBatched();
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaGaugeBatched");
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Gauge · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaGaugeCached : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkDiaGaugeCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaGaugeCached();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaGaugeCached");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Gauge · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaGaugeStreamed : BrickComponent
    {
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkDiaGaugeStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaGaugeStreamed();
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaGaugeStreamed");
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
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

    /// <summary>Gauge · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaGaugeShared : BrickComponent
    {
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkDiaGaugeShared";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 0);

        public override void ResetToDefault()
        {
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaGaugeShared();
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaGaugeShared");
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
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

    /// <summary>Gauge · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaGaugeDeterministic : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkDiaGaugeDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaGaugeDeterministic();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaGaugeDeterministic");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Gauge · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaGaugeIncremental : BrickComponent
    {
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkDiaGaugeIncremental";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaGaugeIncremental();
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaGaugeIncremental");
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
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

    /// <summary>Gauge · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaGaugeVerified : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkDiaGaugeVerified";
        public override BrickCost EstimateCost() => new BrickCost(110, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaGaugeVerified();
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaGaugeVerified");
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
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
            h = h * 31 + Interval.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Limit.GetHashCode();
            h = h * 31 + Depth.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Histogram · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaHistogramCompact : BrickComponent
    {
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkDiaHistogramCompact";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHistogramCompact();
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHistogramCompact");
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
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

    /// <summary>Histogram · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaHistogramFast : BrickComponent
    {
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkDiaHistogramFast";
        public override BrickCost EstimateCost() => new BrickCost(62, 80, 24);

        public override void ResetToDefault()
        {
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHistogramFast();
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHistogramFast");
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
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

    /// <summary>Histogram · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaHistogramPooled : BrickComponent
    {
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkDiaHistogramPooled";
        public override BrickCost EstimateCost() => new BrickCost(89, 80, 0);

        public override void ResetToDefault()
        {
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHistogramPooled();
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHistogramPooled");
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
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

    /// <summary>Histogram · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaHistogramBatched : BrickComponent
    {
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkDiaHistogramBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHistogramBatched();
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHistogramBatched");
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Histogram · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaHistogramCached : BrickComponent
    {
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkDiaHistogramCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHistogramCached();
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHistogramCached");
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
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

    /// <summary>Histogram · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaHistogramStreamed : BrickComponent
    {
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkDiaHistogramStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHistogramStreamed();
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHistogramStreamed");
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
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

    /// <summary>Histogram · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaHistogramShared : BrickComponent
    {
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkDiaHistogramShared";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 0);

        public override void ResetToDefault()
        {
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHistogramShared();
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHistogramShared");
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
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

    /// <summary>Histogram · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaHistogramDeterministic : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkDiaHistogramDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHistogramDeterministic();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHistogramDeterministic");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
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

    /// <summary>Histogram · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaHistogramIncremental : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkDiaHistogramIncremental";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHistogramIncremental();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHistogramIncremental");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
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

    /// <summary>Histogram · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaHistogramVerified : BrickComponent
    {
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkDiaHistogramVerified";
        public override BrickCost EstimateCost() => new BrickCost(110, 80, 24);

        public override void ResetToDefault()
        {
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaHistogramVerified();
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaHistogramVerified");
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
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
            h = h * 31 + Limit.GetHashCode();
            h = h * 31 + Depth.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + (Verbose ? 1 : 0);
            h = h * 31 + Samples.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Snapshot · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaSnapshotCompact : BrickComponent
    {
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkDiaSnapshotCompact";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaSnapshotCompact();
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaSnapshotCompact");
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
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

    /// <summary>Snapshot · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaSnapshotFast : BrickComponent
    {
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkDiaSnapshotFast";
        public override BrickCost EstimateCost() => new BrickCost(62, 80, 24);

        public override void ResetToDefault()
        {
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaSnapshotFast();
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaSnapshotFast");
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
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

    /// <summary>Snapshot · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaSnapshotPooled : BrickComponent
    {
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkDiaSnapshotPooled";
        public override BrickCost EstimateCost() => new BrickCost(89, 80, 0);

        public override void ResetToDefault()
        {
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaSnapshotPooled();
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaSnapshotPooled");
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Snapshot · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaSnapshotBatched : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkDiaSnapshotBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaSnapshotBatched();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaSnapshotBatched");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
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

    /// <summary>Snapshot · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaSnapshotCached : BrickComponent
    {
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkDiaSnapshotCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaSnapshotCached();
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaSnapshotCached");
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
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

    /// <summary>Snapshot · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaSnapshotStreamed : BrickComponent
    {
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>采样容量（单位 count，范围 1..1048576）。</summary>
        public int Samples = 256;
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkDiaSnapshotStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaSnapshotStreamed();
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaSnapshotStreamed");
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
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

    /// <summary>Snapshot · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaSnapshotShared : BrickComponent
    {
        /// <summary>统计窗口（单位 frames，范围 1..65535）。</summary>
        public int Window = 60;
        /// <summary>直方图桶（单位 -，范围 0..1024）。</summary>
        public int Bucket = 0;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkDiaSnapshotShared";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 0);

        public override void ResetToDefault()
        {
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaSnapshotShared();
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaSnapshotShared");
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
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

    /// <summary>Snapshot · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaSnapshotDeterministic : BrickComponent
    {
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>告警阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.8f;
        /// <summary>详细输出（单位 -，范围 0..0）。</summary>
        public bool Verbose = false;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkDiaSnapshotDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaSnapshotDeterministic();
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaSnapshotDeterministic");
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Snapshot · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaSnapshotIncremental : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkDiaSnapshotIncremental";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaSnapshotIncremental();
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaSnapshotIncremental");
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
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

    /// <summary>Snapshot · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaSnapshotVerified : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>采样间隔（单位 s，范围 0.001f..600f）。</summary>
        public float Interval = 0.1f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>预算上限（单位 ms，范围 0f..1e6f）。</summary>
        public float Limit = 16.6f;
        /// <summary>跟踪深度（单位 -，范围 0..64）。</summary>
        public int Depth = 4;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkDiaSnapshotVerified";
        public override BrickCost EstimateCost() => new BrickCost(110, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaSnapshotVerified();
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaSnapshotVerified");
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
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
            h = h * 31 + Interval.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Limit.GetHashCode();
            h = h * 31 + Depth.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
