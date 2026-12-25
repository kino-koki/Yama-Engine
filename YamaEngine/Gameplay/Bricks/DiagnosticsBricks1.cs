// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Diagnostics
{
    /// <summary>Counter · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaCounterCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkDiaCounterCompact";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaCounterCompact();
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaCounterCompact");
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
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

    /// <summary>Counter · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaCounterFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkDiaCounterFast";
        public override BrickCost EstimateCost() => new BrickCost(62, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaCounterFast();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaCounterFast");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Counter · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaCounterPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkDiaCounterPooled";
        public override BrickCost EstimateCost() => new BrickCost(89, 80, 0);

        public override void ResetToDefault()
        {
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaCounterPooled();
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaCounterPooled");
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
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

    /// <summary>Counter · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaCounterBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkDiaCounterBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaCounterBatched();
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaCounterBatched");
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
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

    /// <summary>Counter · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaCounterCached : BrickComponent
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

        public override string ComponentKind => "BkDiaCounterCached";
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
            var copy = new BkDiaCounterCached();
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
            w.Write("kind", "BkDiaCounterCached");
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

    /// <summary>Counter · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaCounterStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkDiaCounterStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaCounterStreamed();
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaCounterStreamed");
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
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

    /// <summary>Counter · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaCounterShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkDiaCounterShared";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaCounterShared();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaCounterShared");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Counter · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaCounterDeterministic : BrickComponent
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

        public override string ComponentKind => "BkDiaCounterDeterministic";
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
            var copy = new BkDiaCounterDeterministic();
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
            w.Write("kind", "BkDiaCounterDeterministic");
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

    /// <summary>Counter · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaCounterIncremental : BrickComponent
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

        public override string ComponentKind => "BkDiaCounterIncremental";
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
            var copy = new BkDiaCounterIncremental();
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
            w.Write("kind", "BkDiaCounterIncremental");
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

    /// <summary>Counter · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaCounterVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkDiaCounterVerified";
        public override BrickCost EstimateCost() => new BrickCost(110, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaCounterVerified();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaCounterVerified");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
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
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Interval.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Limit.GetHashCode();
            h = h * 31 + Depth.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Timer · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaTimerCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkDiaTimerCompact";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaTimerCompact();
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaTimerCompact");
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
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

    /// <summary>Timer · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaTimerFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkDiaTimerFast";
        public override BrickCost EstimateCost() => new BrickCost(62, 80, 24);

        public override void ResetToDefault()
        {
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaTimerFast();
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaTimerFast");
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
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

    /// <summary>Timer · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaTimerPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkDiaTimerPooled";
        public override BrickCost EstimateCost() => new BrickCost(89, 80, 0);

        public override void ResetToDefault()
        {
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaTimerPooled();
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaTimerPooled");
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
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

    /// <summary>Timer · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaTimerBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkDiaTimerBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaTimerBatched();
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaTimerBatched");
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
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

    /// <summary>Timer · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaTimerCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkDiaTimerCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaTimerCached();
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaTimerCached");
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Timer · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaTimerStreamed : BrickComponent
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

        public override string ComponentKind => "BkDiaTimerStreamed";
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
            var copy = new BkDiaTimerStreamed();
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
            w.Write("kind", "BkDiaTimerStreamed");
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

    /// <summary>Timer · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaTimerShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkDiaTimerShared";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 0);

        public override void ResetToDefault()
        {
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaTimerShared();
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaTimerShared");
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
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

    /// <summary>Timer · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaTimerDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkDiaTimerDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaTimerDeterministic();
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaTimerDeterministic");
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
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

    /// <summary>Timer · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaTimerIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkDiaTimerIncremental";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaTimerIncremental();
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaTimerIncremental");
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Timer · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaTimerVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkDiaTimerVerified";
        public override BrickCost EstimateCost() => new BrickCost(110, 80, 24);

        public override void ResetToDefault()
        {
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaTimerVerified();
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaTimerVerified");
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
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
            h = h * 31 + Window.GetHashCode();
            h = h * 31 + Bucket.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Interval.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Marker · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaMarkerCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkDiaMarkerCompact";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaMarkerCompact();
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaMarkerCompact");
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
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

    /// <summary>Marker · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaMarkerFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkDiaMarkerFast";
        public override BrickCost EstimateCost() => new BrickCost(62, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaMarkerFast();
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaMarkerFast");
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Marker · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaMarkerPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkDiaMarkerPooled";
        public override BrickCost EstimateCost() => new BrickCost(89, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaMarkerPooled();
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaMarkerPooled");
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Marker · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaMarkerBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkDiaMarkerBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaMarkerBatched();
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaMarkerBatched");
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Marker · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaMarkerCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkDiaMarkerCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaMarkerCached();
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaMarkerCached");
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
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

    /// <summary>Marker · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaMarkerStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkDiaMarkerStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaMarkerStreamed();
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaMarkerStreamed");
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Marker · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaMarkerShared : BrickComponent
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

        public override string ComponentKind => "BkDiaMarkerShared";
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
            var copy = new BkDiaMarkerShared();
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
            w.Write("kind", "BkDiaMarkerShared");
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

    /// <summary>Marker · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaMarkerDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkDiaMarkerDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaMarkerDeterministic();
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaMarkerDeterministic");
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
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

    /// <summary>Marker · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaMarkerIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkDiaMarkerIncremental";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaMarkerIncremental();
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaMarkerIncremental");
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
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

    /// <summary>Marker · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaMarkerVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkDiaMarkerVerified";
        public override BrickCost EstimateCost() => new BrickCost(110, 80, 24);

        public override void ResetToDefault()
        {
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaMarkerVerified();
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaMarkerVerified");
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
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
            h = h * 31 + Window.GetHashCode();
            h = h * 31 + Bucket.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Interval.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Budget · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaBudgetCompact : BrickComponent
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

        public override string ComponentKind => "BkDiaBudgetCompact";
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
            var copy = new BkDiaBudgetCompact();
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
            w.Write("kind", "BkDiaBudgetCompact");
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

    /// <summary>Budget · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaBudgetFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkDiaBudgetFast";
        public override BrickCost EstimateCost() => new BrickCost(62, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaBudgetFast();
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaBudgetFast");
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Budget · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaBudgetPooled : BrickComponent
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

        public override string ComponentKind => "BkDiaBudgetPooled";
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
            var copy = new BkDiaBudgetPooled();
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
            w.Write("kind", "BkDiaBudgetPooled");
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

    /// <summary>Budget · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaBudgetBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkDiaBudgetBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaBudgetBatched();
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaBudgetBatched");
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Budget · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaBudgetCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkDiaBudgetCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaBudgetCached();
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaBudgetCached");
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Budget · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaBudgetStreamed : BrickComponent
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

        public override string ComponentKind => "BkDiaBudgetStreamed";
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
            var copy = new BkDiaBudgetStreamed();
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
            w.Write("kind", "BkDiaBudgetStreamed");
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

    /// <summary>Budget · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaBudgetShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkDiaBudgetShared";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaBudgetShared();
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaBudgetShared");
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Budget · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaBudgetDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkDiaBudgetDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaBudgetDeterministic();
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaBudgetDeterministic");
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Budget · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaBudgetIncremental : BrickComponent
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

        public override string ComponentKind => "BkDiaBudgetIncremental";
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
            var copy = new BkDiaBudgetIncremental();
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
            w.Write("kind", "BkDiaBudgetIncremental");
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

    /// <summary>Budget · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaBudgetVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkDiaBudgetVerified";
        public override BrickCost EstimateCost() => new BrickCost(110, 80, 24);

        public override void ResetToDefault()
        {
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaBudgetVerified();
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaBudgetVerified");
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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
            h = h * 31 + (Verbose ? 1 : 0);
            h = h * 31 + Samples.GetHashCode();
            h = h * 31 + Window.GetHashCode();
            h = h * 31 + Bucket.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
