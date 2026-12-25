// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Network
{
    /// <summary>Bandwidth · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetBandwidthCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkNetBandwidthCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetBandwidthCompact();
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetBandwidthCompact");
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Bandwidth · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetBandwidthFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkNetBandwidthFast";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetBandwidthFast();
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetBandwidthFast");
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Bandwidth · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetBandwidthPooled : BrickComponent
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

        public override string ComponentKind => "BkNetBandwidthPooled";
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
            var copy = new BkNetBandwidthPooled();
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
            w.Write("kind", "BkNetBandwidthPooled");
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

    /// <summary>Bandwidth · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetBandwidthBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkNetBandwidthBatched";
        public override BrickCost EstimateCost() => new BrickCost(76, 88, 0);

        public override void ResetToDefault()
        {
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetBandwidthBatched();
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetBandwidthBatched");
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Bandwidth · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetBandwidthCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkNetBandwidthCached";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetBandwidthCached();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetBandwidthCached");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Bandwidth · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetBandwidthStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkNetBandwidthStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetBandwidthStreamed();
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetBandwidthStreamed");
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Bandwidth · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetBandwidthShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkNetBandwidthShared";
        public override BrickCost EstimateCost() => new BrickCost(68, 80, 0);

        public override void ResetToDefault()
        {
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetBandwidthShared();
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetBandwidthShared");
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Bandwidth · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetBandwidthDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkNetBandwidthDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(93, 80, 24);

        public override void ResetToDefault()
        {
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetBandwidthDeterministic();
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetBandwidthDeterministic");
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Bandwidth · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetBandwidthIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkNetBandwidthIncremental";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetBandwidthIncremental();
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetBandwidthIncremental");
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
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

    /// <summary>Bandwidth · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetBandwidthVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkNetBandwidthVerified";
        public override BrickCost EstimateCost() => new BrickCost(120, 80, 24);

        public override void ResetToDefault()
        {
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetBandwidthVerified();
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetBandwidthVerified");
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Sequence.GetHashCode();
            h = h * 31 + Channel.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Timeout.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Latency · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetLatencyCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkNetLatencyCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetLatencyCompact();
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetLatencyCompact");
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Latency · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetLatencyFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkNetLatencyFast";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetLatencyFast();
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetLatencyFast");
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Latency · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetLatencyPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkNetLatencyPooled";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetLatencyPooled();
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetLatencyPooled");
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Latency · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetLatencyBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkNetLatencyBatched";
        public override BrickCost EstimateCost() => new BrickCost(76, 88, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetLatencyBatched();
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetLatencyBatched");
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Latency · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetLatencyCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkNetLatencyCached";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetLatencyCached();
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetLatencyCached");
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Latency · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetLatencyStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkNetLatencyStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetLatencyStreamed();
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetLatencyStreamed");
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Latency · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetLatencyShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkNetLatencyShared";
        public override BrickCost EstimateCost() => new BrickCost(68, 80, 0);

        public override void ResetToDefault()
        {
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetLatencyShared();
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetLatencyShared");
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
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

    /// <summary>Latency · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetLatencyDeterministic : BrickComponent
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

        public override string ComponentKind => "BkNetLatencyDeterministic";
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
            var copy = new BkNetLatencyDeterministic();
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
            w.Write("kind", "BkNetLatencyDeterministic");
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

    /// <summary>Latency · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetLatencyIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkNetLatencyIncremental";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetLatencyIncremental();
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetLatencyIncremental");
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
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

    /// <summary>Latency · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetLatencyVerified : BrickComponent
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

        public override string ComponentKind => "BkNetLatencyVerified";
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
            var copy = new BkNetLatencyVerified();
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
            w.Write("kind", "BkNetLatencyVerified");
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

    /// <summary>Rollback · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetRollbackCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkNetRollbackCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetRollbackCompact();
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetRollbackCompact");
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Rollback · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetRollbackFast : BrickComponent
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

        public override string ComponentKind => "BkNetRollbackFast";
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
            var copy = new BkNetRollbackFast();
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
            w.Write("kind", "BkNetRollbackFast");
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

    /// <summary>Rollback · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetRollbackPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkNetRollbackPooled";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetRollbackPooled();
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetRollbackPooled");
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Rollback · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetRollbackBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkNetRollbackBatched";
        public override BrickCost EstimateCost() => new BrickCost(76, 88, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetRollbackBatched();
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetRollbackBatched");
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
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

    /// <summary>Rollback · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetRollbackCached : BrickComponent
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

        public override string ComponentKind => "BkNetRollbackCached";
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
            var copy = new BkNetRollbackCached();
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
            w.Write("kind", "BkNetRollbackCached");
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

    /// <summary>Rollback · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetRollbackStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkNetRollbackStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetRollbackStreamed();
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetRollbackStreamed");
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Rollback · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetRollbackShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkNetRollbackShared";
        public override BrickCost EstimateCost() => new BrickCost(68, 80, 0);

        public override void ResetToDefault()
        {
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetRollbackShared();
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetRollbackShared");
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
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

    /// <summary>Rollback · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetRollbackDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkNetRollbackDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(93, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetRollbackDeterministic();
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetRollbackDeterministic");
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Rollback · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetRollbackIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkNetRollbackIncremental";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetRollbackIncremental();
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetRollbackIncremental");
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Rollback · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetRollbackVerified : BrickComponent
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

        public override string ComponentKind => "BkNetRollbackVerified";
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
            var copy = new BkNetRollbackVerified();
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
            w.Write("kind", "BkNetRollbackVerified");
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

    /// <summary>Delta · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetDeltaCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkNetDeltaCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetDeltaCompact();
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetDeltaCompact");
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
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

    /// <summary>Delta · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetDeltaFast : BrickComponent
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

        public override string ComponentKind => "BkNetDeltaFast";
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
            var copy = new BkNetDeltaFast();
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
            w.Write("kind", "BkNetDeltaFast");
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

    /// <summary>Delta · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetDeltaPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkNetDeltaPooled";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetDeltaPooled();
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetDeltaPooled");
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Delta · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetDeltaBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkNetDeltaBatched";
        public override BrickCost EstimateCost() => new BrickCost(76, 88, 0);

        public override void ResetToDefault()
        {
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetDeltaBatched();
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetDeltaBatched");
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Delta · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetDeltaCached : BrickComponent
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

        public override string ComponentKind => "BkNetDeltaCached";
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
            var copy = new BkNetDeltaCached();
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
            w.Write("kind", "BkNetDeltaCached");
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

    /// <summary>Delta · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetDeltaStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkNetDeltaStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetDeltaStreamed();
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetDeltaStreamed");
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Delta · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetDeltaShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkNetDeltaShared";
        public override BrickCost EstimateCost() => new BrickCost(68, 80, 0);

        public override void ResetToDefault()
        {
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetDeltaShared();
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetDeltaShared");
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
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

    /// <summary>Delta · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetDeltaDeterministic : BrickComponent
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

        public override string ComponentKind => "BkNetDeltaDeterministic";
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
            var copy = new BkNetDeltaDeterministic();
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
            w.Write("kind", "BkNetDeltaDeterministic");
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

    /// <summary>Delta · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetDeltaIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkNetDeltaIncremental";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetDeltaIncremental();
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetDeltaIncremental");
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Delta · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetDeltaVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkNetDeltaVerified";
        public override BrickCost EstimateCost() => new BrickCost(120, 80, 24);

        public override void ResetToDefault()
        {
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetDeltaVerified();
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetDeltaVerified");
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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
            h = h * 31 + (Reliable ? 1 : 0);
            h = h * 31 + Window.GetHashCode();
            h = h * 31 + Sequence.GetHashCode();
            h = h * 31 + Channel.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
