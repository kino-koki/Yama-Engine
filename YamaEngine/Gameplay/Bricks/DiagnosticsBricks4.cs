// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Diagnostics
{
    /// <summary>Watchdog · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaWatchdogCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkDiaWatchdogCompact";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaWatchdogCompact();
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaWatchdogCompact");
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Watchdog · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaWatchdogFast : BrickComponent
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

        public override string ComponentKind => "BkDiaWatchdogFast";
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
            var copy = new BkDiaWatchdogFast();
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
            w.Write("kind", "BkDiaWatchdogFast");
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

    /// <summary>Watchdog · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaWatchdogPooled : BrickComponent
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

        public override string ComponentKind => "BkDiaWatchdogPooled";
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
            var copy = new BkDiaWatchdogPooled();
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
            w.Write("kind", "BkDiaWatchdogPooled");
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

    /// <summary>Watchdog · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaWatchdogBatched : BrickComponent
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

        public override string ComponentKind => "BkDiaWatchdogBatched";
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
            var copy = new BkDiaWatchdogBatched();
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
            w.Write("kind", "BkDiaWatchdogBatched");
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

    /// <summary>Watchdog · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaWatchdogCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkDiaWatchdogCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaWatchdogCached();
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaWatchdogCached");
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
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

    /// <summary>Watchdog · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaWatchdogStreamed : BrickComponent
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

        public override string ComponentKind => "BkDiaWatchdogStreamed";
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
            var copy = new BkDiaWatchdogStreamed();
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
            w.Write("kind", "BkDiaWatchdogStreamed");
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

    /// <summary>Watchdog · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaWatchdogShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkDiaWatchdogShared";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaWatchdogShared();
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaWatchdogShared");
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Watchdog · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaWatchdogDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkDiaWatchdogDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaWatchdogDeterministic();
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaWatchdogDeterministic");
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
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

    /// <summary>Watchdog · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaWatchdogIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkDiaWatchdogIncremental";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaWatchdogIncremental();
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaWatchdogIncremental");
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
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

    /// <summary>Watchdog · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaWatchdogVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkDiaWatchdogVerified";
        public override BrickCost EstimateCost() => new BrickCost(110, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaWatchdogVerified();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaWatchdogVerified");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + (Verbose ? 1 : 0);
            h = h * 31 + Samples.GetHashCode();
            h = h * 31 + Window.GetHashCode();
            h = h * 31 + Bucket.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Leak · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaLeakCompact : BrickComponent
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

        public override string ComponentKind => "BkDiaLeakCompact";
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
            var copy = new BkDiaLeakCompact();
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
            w.Write("kind", "BkDiaLeakCompact");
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

    /// <summary>Leak · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaLeakFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkDiaLeakFast";
        public override BrickCost EstimateCost() => new BrickCost(62, 80, 24);

        public override void ResetToDefault()
        {
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaLeakFast();
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaLeakFast");
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Leak · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaLeakPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkDiaLeakPooled";
        public override BrickCost EstimateCost() => new BrickCost(89, 80, 0);

        public override void ResetToDefault()
        {
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaLeakPooled();
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaLeakPooled");
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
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

    /// <summary>Leak · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaLeakBatched : BrickComponent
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

        public override string ComponentKind => "BkDiaLeakBatched";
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
            var copy = new BkDiaLeakBatched();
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
            w.Write("kind", "BkDiaLeakBatched");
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

    /// <summary>Leak · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaLeakCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkDiaLeakCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaLeakCached();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaLeakCached");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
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

    /// <summary>Leak · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaLeakStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkDiaLeakStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaLeakStreamed();
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaLeakStreamed");
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Leak · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaLeakShared : BrickComponent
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

        public override string ComponentKind => "BkDiaLeakShared";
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
            var copy = new BkDiaLeakShared();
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
            w.Write("kind", "BkDiaLeakShared");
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

    /// <summary>Leak · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaLeakDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkDiaLeakDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaLeakDeterministic();
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaLeakDeterministic");
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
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

    /// <summary>Leak · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaLeakIncremental : BrickComponent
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

        public override string ComponentKind => "BkDiaLeakIncremental";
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
            var copy = new BkDiaLeakIncremental();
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
            w.Write("kind", "BkDiaLeakIncremental");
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

    /// <summary>Leak · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaLeakVerified : BrickComponent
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

        public override string ComponentKind => "BkDiaLeakVerified";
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
            var copy = new BkDiaLeakVerified();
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
            w.Write("kind", "BkDiaLeakVerified");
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

    /// <summary>Allocation · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaAllocationCompact : BrickComponent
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

        public override string ComponentKind => "BkDiaAllocationCompact";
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
            var copy = new BkDiaAllocationCompact();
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
            w.Write("kind", "BkDiaAllocationCompact");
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

    /// <summary>Allocation · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaAllocationFast : BrickComponent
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

        public override string ComponentKind => "BkDiaAllocationFast";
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
            var copy = new BkDiaAllocationFast();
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
            w.Write("kind", "BkDiaAllocationFast");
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

    /// <summary>Allocation · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaAllocationPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkDiaAllocationPooled";
        public override BrickCost EstimateCost() => new BrickCost(89, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaAllocationPooled();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaAllocationPooled");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Allocation · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaAllocationBatched : BrickComponent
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

        public override string ComponentKind => "BkDiaAllocationBatched";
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
            var copy = new BkDiaAllocationBatched();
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
            w.Write("kind", "BkDiaAllocationBatched");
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

    /// <summary>Allocation · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaAllocationCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkDiaAllocationCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaAllocationCached();
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaAllocationCached");
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Allocation · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaAllocationStreamed : BrickComponent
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

        public override string ComponentKind => "BkDiaAllocationStreamed";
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
            var copy = new BkDiaAllocationStreamed();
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
            w.Write("kind", "BkDiaAllocationStreamed");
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

    /// <summary>Allocation · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaAllocationShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkDiaAllocationShared";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 0);

        public override void ResetToDefault()
        {
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaAllocationShared();
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaAllocationShared");
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Allocation · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaAllocationDeterministic : BrickComponent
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

        public override string ComponentKind => "BkDiaAllocationDeterministic";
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
            var copy = new BkDiaAllocationDeterministic();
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
            w.Write("kind", "BkDiaAllocationDeterministic");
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

    /// <summary>Allocation · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaAllocationIncremental : BrickComponent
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

        public override string ComponentKind => "BkDiaAllocationIncremental";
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
            var copy = new BkDiaAllocationIncremental();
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
            w.Write("kind", "BkDiaAllocationIncremental");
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

    /// <summary>Allocation · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaAllocationVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkDiaAllocationVerified";
        public override BrickCost EstimateCost() => new BrickCost(110, 80, 24);

        public override void ResetToDefault()
        {
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaAllocationVerified();
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaAllocationVerified");
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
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
            h = h * 31 + Bucket.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Interval.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Limit.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Frame · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaFrameCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkDiaFrameCompact";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaFrameCompact();
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaFrameCompact");
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Frame · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaFrameFast : BrickComponent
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

        public override string ComponentKind => "BkDiaFrameFast";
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
            var copy = new BkDiaFrameFast();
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
            w.Write("kind", "BkDiaFrameFast");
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

    /// <summary>Frame · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaFramePooled : BrickComponent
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

        public override string ComponentKind => "BkDiaFramePooled";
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
            var copy = new BkDiaFramePooled();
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
            w.Write("kind", "BkDiaFramePooled");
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

    /// <summary>Frame · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaFrameBatched : BrickComponent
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

        public override string ComponentKind => "BkDiaFrameBatched";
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
            var copy = new BkDiaFrameBatched();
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
            w.Write("kind", "BkDiaFrameBatched");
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

    /// <summary>Frame · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaFrameCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkDiaFrameCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaFrameCached();
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaFrameCached");
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Frame · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaFrameStreamed : BrickComponent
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

        public override string ComponentKind => "BkDiaFrameStreamed";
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
            var copy = new BkDiaFrameStreamed();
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
            w.Write("kind", "BkDiaFrameStreamed");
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

    /// <summary>Frame · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaFrameShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkDiaFrameShared";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 0);

        public override void ResetToDefault()
        {
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaFrameShared();
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaFrameShared");
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Frame · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaFrameDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkDiaFrameDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaFrameDeterministic();
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaFrameDeterministic");
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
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

    /// <summary>Frame · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaFrameIncremental : BrickComponent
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

        public override string ComponentKind => "BkDiaFrameIncremental";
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
            var copy = new BkDiaFrameIncremental();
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
            w.Write("kind", "BkDiaFrameIncremental");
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

    /// <summary>Frame · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaFrameVerified : BrickComponent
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

        public override string ComponentKind => "BkDiaFrameVerified";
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
            var copy = new BkDiaFrameVerified();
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
            w.Write("kind", "BkDiaFrameVerified");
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

}
