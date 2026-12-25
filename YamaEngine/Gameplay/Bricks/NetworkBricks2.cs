// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Network
{
    /// <summary>Interpolation · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetInterpolationCompact : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>单包预算（单位 bytes，范围 0..1048576）。</summary>
        public int BudgetBytes = 1400;
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkNetInterpolationCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetInterpolationCompact();
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetInterpolationCompact");
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Interpolation · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetInterpolationFast : BrickComponent
    {
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkNetInterpolationFast";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetInterpolationFast();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetInterpolationFast");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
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

    /// <summary>Interpolation · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetInterpolationPooled : BrickComponent
    {
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkNetInterpolationPooled";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetInterpolationPooled();
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetInterpolationPooled");
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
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

    /// <summary>Interpolation · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetInterpolationBatched : BrickComponent
    {
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkNetInterpolationBatched";
        public override BrickCost EstimateCost() => new BrickCost(76, 88, 0);

        public override void ResetToDefault()
        {
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetInterpolationBatched();
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetInterpolationBatched");
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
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

    /// <summary>Interpolation · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetInterpolationCached : BrickComponent
    {
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkNetInterpolationCached";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetInterpolationCached();
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetInterpolationCached");
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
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

    /// <summary>Interpolation · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetInterpolationStreamed : BrickComponent
    {
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>单包预算（单位 bytes，范围 0..1048576）。</summary>
        public int BudgetBytes = 1400;
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkNetInterpolationStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetInterpolationStreamed();
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetInterpolationStreamed");
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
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

    /// <summary>Interpolation · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetInterpolationShared : BrickComponent
    {
        /// <summary>单包预算（单位 bytes，范围 0..1048576）。</summary>
        public int BudgetBytes = 1400;
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkNetInterpolationShared";
        public override BrickCost EstimateCost() => new BrickCost(68, 80, 0);

        public override void ResetToDefault()
        {
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetInterpolationShared();
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetInterpolationShared");
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Interpolation · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetInterpolationDeterministic : BrickComponent
    {
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkNetInterpolationDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(93, 80, 24);

        public override void ResetToDefault()
        {
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetInterpolationDeterministic();
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetInterpolationDeterministic");
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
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

    /// <summary>Interpolation · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetInterpolationIncremental : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkNetInterpolationIncremental";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetInterpolationIncremental();
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetInterpolationIncremental");
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Interpolation · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetInterpolationVerified : BrickComponent
    {
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>单包预算（单位 bytes，范围 0..1048576）。</summary>
        public int BudgetBytes = 1400;
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkNetInterpolationVerified";
        public override BrickCost EstimateCost() => new BrickCost(120, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetInterpolationVerified();
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetInterpolationVerified");
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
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
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + BudgetBytes.GetHashCode();
            h = h * 31 + (Reliable ? 1 : 0);
            h = h * 31 + Window.GetHashCode();
            h = h * 31 + Sequence.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Authority · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetAuthorityCompact : BrickComponent
    {
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkNetAuthorityCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetAuthorityCompact();
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetAuthorityCompact");
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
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

    /// <summary>Authority · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetAuthorityFast : BrickComponent
    {
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkNetAuthorityFast";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetAuthorityFast();
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetAuthorityFast");
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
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

    /// <summary>Authority · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetAuthorityPooled : BrickComponent
    {
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkNetAuthorityPooled";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetAuthorityPooled();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetAuthorityPooled");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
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

    /// <summary>Authority · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetAuthorityBatched : BrickComponent
    {
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>单包预算（单位 bytes，范围 0..1048576）。</summary>
        public int BudgetBytes = 1400;
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkNetAuthorityBatched";
        public override BrickCost EstimateCost() => new BrickCost(76, 88, 0);

        public override void ResetToDefault()
        {
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetAuthorityBatched();
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetAuthorityBatched");
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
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

    /// <summary>Authority · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetAuthorityCached : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>单包预算（单位 bytes，范围 0..1048576）。</summary>
        public int BudgetBytes = 1400;
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkNetAuthorityCached";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetAuthorityCached();
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetAuthorityCached");
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Authority · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetAuthorityStreamed : BrickComponent
    {
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>单包预算（单位 bytes，范围 0..1048576）。</summary>
        public int BudgetBytes = 1400;
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkNetAuthorityStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetAuthorityStreamed();
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetAuthorityStreamed");
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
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

    /// <summary>Authority · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetAuthorityShared : BrickComponent
    {
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkNetAuthorityShared";
        public override BrickCost EstimateCost() => new BrickCost(68, 80, 0);

        public override void ResetToDefault()
        {
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetAuthorityShared();
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetAuthorityShared");
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Authority · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetAuthorityDeterministic : BrickComponent
    {
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkNetAuthorityDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(93, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetAuthorityDeterministic();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetAuthorityDeterministic");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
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

    /// <summary>Authority · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetAuthorityIncremental : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkNetAuthorityIncremental";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetAuthorityIncremental();
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetAuthorityIncremental");
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Authority · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetAuthorityVerified : BrickComponent
    {
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkNetAuthorityVerified";
        public override BrickCost EstimateCost() => new BrickCost(120, 80, 24);

        public override void ResetToDefault()
        {
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetAuthorityVerified();
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetAuthorityVerified");
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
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
            h = h * 31 + Sequence.GetHashCode();
            h = h * 31 + Channel.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Timeout.GetHashCode();
            h = h * 31 + Retries.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Session · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetSessionCompact : BrickComponent
    {
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>单包预算（单位 bytes，范围 0..1048576）。</summary>
        public int BudgetBytes = 1400;
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkNetSessionCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetSessionCompact();
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetSessionCompact");
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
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

    /// <summary>Session · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetSessionFast : BrickComponent
    {
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>单包预算（单位 bytes，范围 0..1048576）。</summary>
        public int BudgetBytes = 1400;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkNetSessionFast";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetSessionFast();
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetSessionFast");
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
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

    /// <summary>Session · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetSessionPooled : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>单包预算（单位 bytes，范围 0..1048576）。</summary>
        public int BudgetBytes = 1400;
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkNetSessionPooled";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetSessionPooled();
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetSessionPooled");
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Session · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetSessionBatched : BrickComponent
    {
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkNetSessionBatched";
        public override BrickCost EstimateCost() => new BrickCost(76, 88, 0);

        public override void ResetToDefault()
        {
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetSessionBatched();
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetSessionBatched");
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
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

    /// <summary>Session · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetSessionCached : BrickComponent
    {
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkNetSessionCached";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetSessionCached();
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetSessionCached");
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Session · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetSessionStreamed : BrickComponent
    {
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkNetSessionStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetSessionStreamed();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetSessionStreamed");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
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

    /// <summary>Session · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetSessionShared : BrickComponent
    {
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkNetSessionShared";
        public override BrickCost EstimateCost() => new BrickCost(68, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetSessionShared();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetSessionShared");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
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

    /// <summary>Session · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetSessionDeterministic : BrickComponent
    {
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkNetSessionDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(93, 80, 24);

        public override void ResetToDefault()
        {
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetSessionDeterministic();
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetSessionDeterministic");
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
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

    /// <summary>Session · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetSessionIncremental : BrickComponent
    {
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>单包预算（单位 bytes，范围 0..1048576）。</summary>
        public int BudgetBytes = 1400;
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkNetSessionIncremental";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetSessionIncremental();
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetSessionIncremental");
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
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

    /// <summary>Session · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetSessionVerified : BrickComponent
    {
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>单包预算（单位 bytes，范围 0..1048576）。</summary>
        public int BudgetBytes = 1400;
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkNetSessionVerified";
        public override BrickCost EstimateCost() => new BrickCost(120, 80, 24);

        public override void ResetToDefault()
        {
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetSessionVerified();
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetSessionVerified");
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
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
            h = h * 31 + Rate.GetHashCode();
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + BudgetBytes.GetHashCode();
            h = h * 31 + (Reliable ? 1 : 0);
            h = h * 31 + Window.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Channel · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetChannelCompact : BrickComponent
    {
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkNetChannelCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetChannelCompact();
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetChannelCompact");
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Channel · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetChannelFast : BrickComponent
    {
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>单包预算（单位 bytes，范围 0..1048576）。</summary>
        public int BudgetBytes = 1400;
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkNetChannelFast";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetChannelFast();
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetChannelFast");
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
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

    /// <summary>Channel · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetChannelPooled : BrickComponent
    {
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkNetChannelPooled";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetChannelPooled();
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetChannelPooled");
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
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

    /// <summary>Channel · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetChannelBatched : BrickComponent
    {
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkNetChannelBatched";
        public override BrickCost EstimateCost() => new BrickCost(76, 88, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetChannelBatched();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetChannelBatched");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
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

    /// <summary>Channel · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetChannelCached : BrickComponent
    {
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>单包预算（单位 bytes，范围 0..1048576）。</summary>
        public int BudgetBytes = 1400;
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkNetChannelCached";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetChannelCached();
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetChannelCached");
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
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

    /// <summary>Channel · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetChannelStreamed : BrickComponent
    {
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>单包预算（单位 bytes，范围 0..1048576）。</summary>
        public int BudgetBytes = 1400;
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkNetChannelStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetChannelStreamed();
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetChannelStreamed");
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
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

    /// <summary>Channel · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetChannelShared : BrickComponent
    {
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkNetChannelShared";
        public override BrickCost EstimateCost() => new BrickCost(68, 80, 0);

        public override void ResetToDefault()
        {
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetChannelShared();
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetChannelShared");
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Channel · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetChannelDeterministic : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>单包预算（单位 bytes，范围 0..1048576）。</summary>
        public int BudgetBytes = 1400;
        /// <summary>可靠传输（单位 -，范围 0..0）。</summary>
        public bool Reliable = false;
        /// <summary>回滚窗口（单位 frames，范围 1..1024）。</summary>
        public int Window = 8;
        /// <summary>序列号（单位 -，范围 0..1073741824）。</summary>
        public int Sequence = 0;
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkNetChannelDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(93, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetChannelDeterministic();
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetChannelDeterministic");
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Channel · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetChannelIncremental : BrickComponent
    {
        /// <summary>通道号（单位 -，范围 0..255）。</summary>
        public int Channel = 0;
        /// <summary>发送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkNetChannelIncremental";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetChannelIncremental();
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetChannelIncremental");
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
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

    /// <summary>Channel · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetChannelVerified : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>超时（单位 s，范围 0f..600f）。</summary>
        public float Timeout = 5f;
        /// <summary>重试次数（单位 count，范围 0..64）。</summary>
        public int Retries = 3;
        /// <summary>发送频率（单位 Hz，范围 1..240）。</summary>
        public int Rate = 20;
        /// <summary>增量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkNetChannelVerified";
        public override BrickCost EstimateCost() => new BrickCost(120, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetChannelVerified();
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetChannelVerified");
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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
            h = h * 31 + Timeout.GetHashCode();
            h = h * 31 + Retries.GetHashCode();
            h = h * 31 + Rate.GetHashCode();
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
