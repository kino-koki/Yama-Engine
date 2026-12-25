// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Diagnostics
{
    /// <summary>Trace · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaTraceCompact : BrickComponent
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

        public override string ComponentKind => "BkDiaTraceCompact";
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
            var copy = new BkDiaTraceCompact();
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
            w.Write("kind", "BkDiaTraceCompact");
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

    /// <summary>Trace · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaTraceFast : BrickComponent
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

        public override string ComponentKind => "BkDiaTraceFast";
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
            var copy = new BkDiaTraceFast();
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
            w.Write("kind", "BkDiaTraceFast");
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

    /// <summary>Trace · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaTracePooled : BrickComponent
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

        public override string ComponentKind => "BkDiaTracePooled";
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
            var copy = new BkDiaTracePooled();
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
            w.Write("kind", "BkDiaTracePooled");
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

    /// <summary>Trace · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaTraceBatched : BrickComponent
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

        public override string ComponentKind => "BkDiaTraceBatched";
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
            var copy = new BkDiaTraceBatched();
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
            w.Write("kind", "BkDiaTraceBatched");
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

    /// <summary>Trace · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaTraceCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkDiaTraceCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaTraceCached();
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaTraceCached");
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Trace · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaTraceStreamed : BrickComponent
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

        public override string ComponentKind => "BkDiaTraceStreamed";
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
            var copy = new BkDiaTraceStreamed();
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
            w.Write("kind", "BkDiaTraceStreamed");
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

    /// <summary>Trace · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaTraceShared : BrickComponent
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

        public override string ComponentKind => "BkDiaTraceShared";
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
            var copy = new BkDiaTraceShared();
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
            w.Write("kind", "BkDiaTraceShared");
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

    /// <summary>Trace · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaTraceDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkDiaTraceDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaTraceDeterministic();
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaTraceDeterministic");
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Trace · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaTraceIncremental : BrickComponent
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

        public override string ComponentKind => "BkDiaTraceIncremental";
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
            var copy = new BkDiaTraceIncremental();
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
            w.Write("kind", "BkDiaTraceIncremental");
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

    /// <summary>Trace · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaTraceVerified : BrickComponent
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

        public override string ComponentKind => "BkDiaTraceVerified";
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
            var copy = new BkDiaTraceVerified();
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
            w.Write("kind", "BkDiaTraceVerified");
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

    /// <summary>Profile · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaProfileCompact : BrickComponent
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

        public override string ComponentKind => "BkDiaProfileCompact";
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
            var copy = new BkDiaProfileCompact();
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
            w.Write("kind", "BkDiaProfileCompact");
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

    /// <summary>Profile · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaProfileFast : BrickComponent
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

        public override string ComponentKind => "BkDiaProfileFast";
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
            var copy = new BkDiaProfileFast();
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
            w.Write("kind", "BkDiaProfileFast");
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

    /// <summary>Profile · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaProfilePooled : BrickComponent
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

        public override string ComponentKind => "BkDiaProfilePooled";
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
            var copy = new BkDiaProfilePooled();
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
            w.Write("kind", "BkDiaProfilePooled");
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

    /// <summary>Profile · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaProfileBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkDiaProfileBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            Interval = 0.1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaProfileBatched();
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Interval = Interval;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaProfileBatched");
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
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
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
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

    /// <summary>Profile · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaProfileCached : BrickComponent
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

        public override string ComponentKind => "BkDiaProfileCached";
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
            var copy = new BkDiaProfileCached();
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
            w.Write("kind", "BkDiaProfileCached");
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

    /// <summary>Profile · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaProfileStreamed : BrickComponent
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

        public override string ComponentKind => "BkDiaProfileStreamed";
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
            var copy = new BkDiaProfileStreamed();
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
            w.Write("kind", "BkDiaProfileStreamed");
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

    /// <summary>Profile · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaProfileShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkDiaProfileShared";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 0);

        public override void ResetToDefault()
        {
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            Priority = 0;
            Version = 1;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaProfileShared();
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaProfileShared");
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Profile · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaProfileDeterministic : BrickComponent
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

        public override string ComponentKind => "BkDiaProfileDeterministic";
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
            var copy = new BkDiaProfileDeterministic();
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
            w.Write("kind", "BkDiaProfileDeterministic");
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

    /// <summary>Profile · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaProfileIncremental : BrickComponent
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

        public override string ComponentKind => "BkDiaProfileIncremental";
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
            var copy = new BkDiaProfileIncremental();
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
            w.Write("kind", "BkDiaProfileIncremental");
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

    /// <summary>Profile · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaProfileVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkDiaProfileVerified";
        public override BrickCost EstimateCost() => new BrickCost(110, 80, 24);

        public override void ResetToDefault()
        {
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaProfileVerified();
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaProfileVerified");
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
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
            h = h * 31 + Interval.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Limit.GetHashCode();
            h = h * 31 + Depth.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Assert · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaAssertCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkDiaAssertCompact";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaAssertCompact();
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaAssertCompact");
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Assert · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaAssertFast : BrickComponent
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

        public override string ComponentKind => "BkDiaAssertFast";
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
            var copy = new BkDiaAssertFast();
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
            w.Write("kind", "BkDiaAssertFast");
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

    /// <summary>Assert · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaAssertPooled : BrickComponent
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

        public override string ComponentKind => "BkDiaAssertPooled";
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
            var copy = new BkDiaAssertPooled();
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
            w.Write("kind", "BkDiaAssertPooled");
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

    /// <summary>Assert · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaAssertBatched : BrickComponent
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

        public override string ComponentKind => "BkDiaAssertBatched";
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
            var copy = new BkDiaAssertBatched();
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
            w.Write("kind", "BkDiaAssertBatched");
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

    /// <summary>Assert · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaAssertCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkDiaAssertCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaAssertCached();
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaAssertCached");
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Assert · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaAssertStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkDiaAssertStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaAssertStreamed();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaAssertStreamed");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Assert · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaAssertShared : BrickComponent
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

        public override string ComponentKind => "BkDiaAssertShared";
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
            var copy = new BkDiaAssertShared();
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
            w.Write("kind", "BkDiaAssertShared");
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

    /// <summary>Assert · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaAssertDeterministic : BrickComponent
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

        public override string ComponentKind => "BkDiaAssertDeterministic";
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
            var copy = new BkDiaAssertDeterministic();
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
            w.Write("kind", "BkDiaAssertDeterministic");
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

    /// <summary>Assert · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaAssertIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkDiaAssertIncremental";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            Bucket = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaAssertIncremental();
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.Bucket = Bucket;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaAssertIncremental");
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("Bucket", Bucket);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            Bucket = r.ReadInt32("Bucket", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
            if (Bucket < 0 || Bucket > 1024) { reason = "Bucket 越界"; return false; }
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

    /// <summary>Assert · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaAssertVerified : BrickComponent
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

        public override string ComponentKind => "BkDiaAssertVerified";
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
            var copy = new BkDiaAssertVerified();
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
            w.Write("kind", "BkDiaAssertVerified");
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

    /// <summary>Log · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkDiaLogCompact : BrickComponent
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

        public override string ComponentKind => "BkDiaLogCompact";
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
            var copy = new BkDiaLogCompact();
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
            w.Write("kind", "BkDiaLogCompact");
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

    /// <summary>Log · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkDiaLogFast : BrickComponent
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

        public override string ComponentKind => "BkDiaLogFast";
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
            var copy = new BkDiaLogFast();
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
            w.Write("kind", "BkDiaLogFast");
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

    /// <summary>Log · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkDiaLogPooled : BrickComponent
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

        public override string ComponentKind => "BkDiaLogPooled";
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
            var copy = new BkDiaLogPooled();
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
            w.Write("kind", "BkDiaLogPooled");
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

    /// <summary>Log · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkDiaLogBatched : BrickComponent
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

        public override string ComponentKind => "BkDiaLogBatched";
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
            var copy = new BkDiaLogBatched();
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
            w.Write("kind", "BkDiaLogBatched");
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

    /// <summary>Log · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkDiaLogCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkDiaLogCached";
        public override BrickCost EstimateCost() => new BrickCost(87, 88, 24);

        public override void ResetToDefault()
        {
            Depth = 4;
            Tag = "";
            Threshold = 0.8f;
            Verbose = false;
            Samples = 256;
            Window = 60;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaLogCached();
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.Threshold = Threshold;
            copy.Verbose = Verbose;
            copy.Samples = Samples;
            copy.Window = Window;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaLogCached");
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("Threshold", Threshold);
            w.Write("Verbose", Verbose);
            w.Write("Samples", Samples);
            w.Write("Window", Window);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            Threshold = r.ReadSingle("Threshold", 0.8f);
            Verbose = r.ReadBool("Verbose", false);
            Samples = r.ReadInt32("Samples", 256);
            Window = r.ReadInt32("Window", 60);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Samples < 1 || Samples > 1048576) { reason = "Samples 越界"; return false; }
            if (Window < 1 || Window > 65535) { reason = "Window 越界"; return false; }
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

    /// <summary>Log · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkDiaLogStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkDiaLogStreamed";
        public override BrickCost EstimateCost() => new BrickCost(105, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Interval = 0.1f;
            Enabled = true;
            Limit = 16.6f;
            Depth = 4;
            Tag = "";
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkDiaLogStreamed();
            copy.Version = Version;
            copy.Interval = Interval;
            copy.Enabled = Enabled;
            copy.Limit = Limit;
            copy.Depth = Depth;
            copy.Tag = Tag;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkDiaLogStreamed");
            w.Write("Version", Version);
            w.Write("Interval", Interval);
            w.Write("Enabled", Enabled);
            w.Write("Limit", Limit);
            w.Write("Depth", Depth);
            w.Write("Tag", Tag);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Interval = r.ReadSingle("Interval", 0.1f);
            Enabled = r.ReadBool("Enabled", true);
            Limit = r.ReadSingle("Limit", 16.6f);
            Depth = r.ReadInt32("Depth", 4);
            Tag = r.ReadString("Tag", "");
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Interval < 0.001f || Interval > 600f) { reason = "Interval 越界"; return false; }
            if (Limit < 0f || Limit > 1e6f) { reason = "Limit 越界"; return false; }
            if (Depth < 0 || Depth > 64) { reason = "Depth 越界"; return false; }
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

    /// <summary>Log · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkDiaLogShared : BrickComponent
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

        public override string ComponentKind => "BkDiaLogShared";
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
            var copy = new BkDiaLogShared();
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
            w.Write("kind", "BkDiaLogShared");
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

    /// <summary>Log · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkDiaLogDeterministic : BrickComponent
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

        public override string ComponentKind => "BkDiaLogDeterministic";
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
            var copy = new BkDiaLogDeterministic();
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
            w.Write("kind", "BkDiaLogDeterministic");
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

    /// <summary>Log · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkDiaLogIncremental : BrickComponent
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

        public override string ComponentKind => "BkDiaLogIncremental";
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
            var copy = new BkDiaLogIncremental();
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
            w.Write("kind", "BkDiaLogIncremental");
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

    /// <summary>Log · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkDiaLogVerified : BrickComponent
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

        public override string ComponentKind => "BkDiaLogVerified";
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
            var copy = new BkDiaLogVerified();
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
            w.Write("kind", "BkDiaLogVerified");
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

}
