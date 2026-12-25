// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Diagnostics
{
    /// <summary>Stack · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaStackCompact : BrickComponent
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

        public override string ComponentKind => "BkDiaStackCompact";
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
            var copy = new BkDiaStackCompact();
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
            w.Write("kind", "BkDiaStackCompact");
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

    /// <summary>Stack · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaStackFast : BrickComponent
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

        public override string ComponentKind => "BkDiaStackFast";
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
            var copy = new BkDiaStackFast();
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
            w.Write("kind", "BkDiaStackFast");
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

    /// <summary>Stack · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaStackPooled : BrickComponent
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

        public override string ComponentKind => "BkDiaStackPooled";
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
            var copy = new BkDiaStackPooled();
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
            w.Write("kind", "BkDiaStackPooled");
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

    /// <summary>Stack · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaStackBatched : BrickComponent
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

        public override string ComponentKind => "BkDiaStackBatched";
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
            var copy = new BkDiaStackBatched();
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
            w.Write("kind", "BkDiaStackBatched");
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

    /// <summary>Stack · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaStackCached : BrickComponent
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

        public override string ComponentKind => "BkDiaStackCached";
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
            var copy = new BkDiaStackCached();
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
            w.Write("kind", "BkDiaStackCached");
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

    /// <summary>Stack · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaStackStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkDiaStackStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaStackStreamed();
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaStackStreamed");
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Stack · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaStackShared : BrickComponent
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

        public override string ComponentKind => "BkDiaStackShared";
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
            var copy = new BkDiaStackShared();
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
            w.Write("kind", "BkDiaStackShared");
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

    /// <summary>Stack · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaStackDeterministic : BrickComponent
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

        public override string ComponentKind => "BkDiaStackDeterministic";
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
            var copy = new BkDiaStackDeterministic();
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
            w.Write("kind", "BkDiaStackDeterministic");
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

    /// <summary>Stack · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaStackIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkDiaStackIncremental";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaStackIncremental();
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaStackIncremental");
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Stack · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaStackVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkDiaStackVerified";
        public override BrickCost EstimateCost() => new BrickCost(110, 80, 24);

        public override void ResetToDefault()
        {
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaStackVerified();
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaStackVerified");
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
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
            h = h * 31 + Samples.GetHashCode();
            h = h * 31 + Window.GetHashCode();
            h = h * 31 + Bucket.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Interval.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Sample · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaSampleCompact : BrickComponent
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

        public override string ComponentKind => "BkDiaSampleCompact";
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
            var copy = new BkDiaSampleCompact();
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
            w.Write("kind", "BkDiaSampleCompact");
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

    /// <summary>Sample · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaSampleFast : BrickComponent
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

        public override string ComponentKind => "BkDiaSampleFast";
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
            var copy = new BkDiaSampleFast();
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
            w.Write("kind", "BkDiaSampleFast");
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

    /// <summary>Sample · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaSamplePooled : BrickComponent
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

        public override string ComponentKind => "BkDiaSamplePooled";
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
            var copy = new BkDiaSamplePooled();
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
            w.Write("kind", "BkDiaSamplePooled");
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

    /// <summary>Sample · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaSampleBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkDiaSampleBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaSampleBatched();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaSampleBatched");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Sample · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaSampleCached : BrickComponent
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

        public override string ComponentKind => "BkDiaSampleCached";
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
            var copy = new BkDiaSampleCached();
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
            w.Write("kind", "BkDiaSampleCached");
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

    /// <summary>Sample · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaSampleStreamed : BrickComponent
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

        public override string ComponentKind => "BkDiaSampleStreamed";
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
            var copy = new BkDiaSampleStreamed();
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
            w.Write("kind", "BkDiaSampleStreamed");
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

    /// <summary>Sample · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaSampleShared : BrickComponent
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

        public override string ComponentKind => "BkDiaSampleShared";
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
            var copy = new BkDiaSampleShared();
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
            w.Write("kind", "BkDiaSampleShared");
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

    /// <summary>Sample · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaSampleDeterministic : BrickComponent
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

        public override string ComponentKind => "BkDiaSampleDeterministic";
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
            var copy = new BkDiaSampleDeterministic();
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
            w.Write("kind", "BkDiaSampleDeterministic");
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

    /// <summary>Sample · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaSampleIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkDiaSampleIncremental";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaSampleIncremental();
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaSampleIncremental");
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Sample · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaSampleVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkDiaSampleVerified";
        public override BrickCost EstimateCost() => new BrickCost(110, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaSampleVerified();
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaSampleVerified");
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Limit.GetHashCode();
            h = h * 31 + Depth.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + (Verbose ? 1 : 0);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Report · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaReportCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkDiaReportCompact";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaReportCompact();
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaReportCompact");
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Report · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaReportFast : BrickComponent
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

        public override string ComponentKind => "BkDiaReportFast";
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
            var copy = new BkDiaReportFast();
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
            w.Write("kind", "BkDiaReportFast");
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

    /// <summary>Report · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaReportPooled : BrickComponent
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

        public override string ComponentKind => "BkDiaReportPooled";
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
            var copy = new BkDiaReportPooled();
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
            w.Write("kind", "BkDiaReportPooled");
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

    /// <summary>Report · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaReportBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkDiaReportBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaReportBatched();
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaReportBatched");
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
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

    /// <summary>Report · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaReportCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkDiaReportCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaReportCached();
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaReportCached");
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Report · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaReportStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkDiaReportStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaReportStreamed();
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaReportStreamed");
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Report · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaReportShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkDiaReportShared";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 0);

        public override void ResetToDefault()
        {
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaReportShared();
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaReportShared");
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Report · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaReportDeterministic : BrickComponent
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

        public override string ComponentKind => "BkDiaReportDeterministic";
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
            var copy = new BkDiaReportDeterministic();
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
            w.Write("kind", "BkDiaReportDeterministic");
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

    /// <summary>Report · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaReportIncremental : BrickComponent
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

        public override string ComponentKind => "BkDiaReportIncremental";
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
            var copy = new BkDiaReportIncremental();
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
            w.Write("kind", "BkDiaReportIncremental");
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

    /// <summary>Report · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaReportVerified : BrickComponent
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

        public override string ComponentKind => "BkDiaReportVerified";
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
            var copy = new BkDiaReportVerified();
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
            w.Write("kind", "BkDiaReportVerified");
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

    /// <summary>Threshold · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaThresholdCompact : BrickComponent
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

        public override string ComponentKind => "BkDiaThresholdCompact";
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
            var copy = new BkDiaThresholdCompact();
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
            w.Write("kind", "BkDiaThresholdCompact");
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

    /// <summary>Threshold · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaThresholdFast : BrickComponent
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

        public override string ComponentKind => "BkDiaThresholdFast";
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
            var copy = new BkDiaThresholdFast();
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
            w.Write("kind", "BkDiaThresholdFast");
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

    /// <summary>Threshold · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaThresholdPooled : BrickComponent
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

        public override string ComponentKind => "BkDiaThresholdPooled";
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
            var copy = new BkDiaThresholdPooled();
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
            w.Write("kind", "BkDiaThresholdPooled");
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

    /// <summary>Threshold · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaThresholdBatched : BrickComponent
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

        public override string ComponentKind => "BkDiaThresholdBatched";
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
            var copy = new BkDiaThresholdBatched();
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
            w.Write("kind", "BkDiaThresholdBatched");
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

    /// <summary>Threshold · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaThresholdCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkDiaThresholdCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaThresholdCached();
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaThresholdCached");
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Threshold · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaThresholdStreamed : BrickComponent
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

        public override string ComponentKind => "BkDiaThresholdStreamed";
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
            var copy = new BkDiaThresholdStreamed();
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
            w.Write("kind", "BkDiaThresholdStreamed");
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

    /// <summary>Threshold · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaThresholdShared : BrickComponent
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

        public override string ComponentKind => "BkDiaThresholdShared";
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
            var copy = new BkDiaThresholdShared();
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
            w.Write("kind", "BkDiaThresholdShared");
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

    /// <summary>Threshold · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaThresholdDeterministic : BrickComponent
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

        public override string ComponentKind => "BkDiaThresholdDeterministic";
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
            var copy = new BkDiaThresholdDeterministic();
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
            w.Write("kind", "BkDiaThresholdDeterministic");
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

    /// <summary>Threshold · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaThresholdIncremental : BrickComponent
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

        public override string ComponentKind => "BkDiaThresholdIncremental";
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
            var copy = new BkDiaThresholdIncremental();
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
            w.Write("kind", "BkDiaThresholdIncremental");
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

    /// <summary>Threshold · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaThresholdVerified : BrickComponent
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

        public override string ComponentKind => "BkDiaThresholdVerified";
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
            var copy = new BkDiaThresholdVerified();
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
            w.Write("kind", "BkDiaThresholdVerified");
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

}
