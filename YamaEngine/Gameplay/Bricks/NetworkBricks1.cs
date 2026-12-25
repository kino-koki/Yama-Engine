// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Network
{
    /// <summary>Replicate · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetReplicateCompact : BrickComponent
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

        public override string ComponentKind => "BkNetReplicateCompact";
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
            var copy = new BkNetReplicateCompact();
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
            w.Write("kind", "BkNetReplicateCompact");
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

    /// <summary>Replicate · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetReplicateFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkNetReplicateFast";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetReplicateFast();
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetReplicateFast");
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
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
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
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

    /// <summary>Replicate · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetReplicatePooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkNetReplicatePooled";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetReplicatePooled();
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetReplicatePooled");
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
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

    /// <summary>Replicate · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetReplicateBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkNetReplicateBatched";
        public override BrickCost EstimateCost() => new BrickCost(76, 88, 0);

        public override void ResetToDefault()
        {
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetReplicateBatched();
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetReplicateBatched");
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Replicate · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetReplicateCached : BrickComponent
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

        public override string ComponentKind => "BkNetReplicateCached";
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
            var copy = new BkNetReplicateCached();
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
            w.Write("kind", "BkNetReplicateCached");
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

    /// <summary>Replicate · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetReplicateStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkNetReplicateStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetReplicateStreamed();
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetReplicateStreamed");
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Replicate · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetReplicateShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkNetReplicateShared";
        public override BrickCost EstimateCost() => new BrickCost(68, 80, 0);

        public override void ResetToDefault()
        {
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetReplicateShared();
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetReplicateShared");
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Replicate · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetReplicateDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkNetReplicateDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(93, 80, 24);

        public override void ResetToDefault()
        {
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetReplicateDeterministic();
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetReplicateDeterministic");
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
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

    /// <summary>Replicate · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetReplicateIncremental : BrickComponent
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

        public override string ComponentKind => "BkNetReplicateIncremental";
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
            var copy = new BkNetReplicateIncremental();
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
            w.Write("kind", "BkNetReplicateIncremental");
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

    /// <summary>Replicate · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetReplicateVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkNetReplicateVerified";
        public override BrickCost EstimateCost() => new BrickCost(120, 80, 24);

        public override void ResetToDefault()
        {
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetReplicateVerified();
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetReplicateVerified");
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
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
            h = h * 31 + Retries.GetHashCode();
            h = h * 31 + Rate.GetHashCode();
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + BudgetBytes.GetHashCode();
            h = h * 31 + (Reliable ? 1 : 0);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Prediction · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetPredictionCompact : BrickComponent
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

        public override string ComponentKind => "BkNetPredictionCompact";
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
            var copy = new BkNetPredictionCompact();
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
            w.Write("kind", "BkNetPredictionCompact");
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

    /// <summary>Prediction · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetPredictionFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkNetPredictionFast";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetPredictionFast();
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetPredictionFast");
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Prediction · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetPredictionPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkNetPredictionPooled";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetPredictionPooled();
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetPredictionPooled");
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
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

    /// <summary>Prediction · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetPredictionBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkNetPredictionBatched";
        public override BrickCost EstimateCost() => new BrickCost(76, 88, 0);

        public override void ResetToDefault()
        {
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetPredictionBatched();
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetPredictionBatched");
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Prediction · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetPredictionCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkNetPredictionCached";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetPredictionCached();
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetPredictionCached");
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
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

    /// <summary>Prediction · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetPredictionStreamed : BrickComponent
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

        public override string ComponentKind => "BkNetPredictionStreamed";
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
            var copy = new BkNetPredictionStreamed();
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
            w.Write("kind", "BkNetPredictionStreamed");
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

    /// <summary>Prediction · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetPredictionShared : BrickComponent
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

        public override string ComponentKind => "BkNetPredictionShared";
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
            var copy = new BkNetPredictionShared();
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
            w.Write("kind", "BkNetPredictionShared");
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

    /// <summary>Prediction · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetPredictionDeterministic : BrickComponent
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

        public override string ComponentKind => "BkNetPredictionDeterministic";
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
            var copy = new BkNetPredictionDeterministic();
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
            w.Write("kind", "BkNetPredictionDeterministic");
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

    /// <summary>Prediction · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetPredictionIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkNetPredictionIncremental";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetPredictionIncremental();
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetPredictionIncremental");
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Retries < 0 || Retries > 64) { reason = "Retries 越界"; return false; }
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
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

    /// <summary>Prediction · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetPredictionVerified : BrickComponent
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

        public override string ComponentKind => "BkNetPredictionVerified";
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
            var copy = new BkNetPredictionVerified();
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
            w.Write("kind", "BkNetPredictionVerified");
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

    /// <summary>LagComp · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetLagCompCompact : BrickComponent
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

        public override string ComponentKind => "BkNetLagCompCompact";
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
            var copy = new BkNetLagCompCompact();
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
            w.Write("kind", "BkNetLagCompCompact");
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

    /// <summary>LagComp · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetLagCompFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkNetLagCompFast";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetLagCompFast();
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetLagCompFast");
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>LagComp · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetLagCompPooled : BrickComponent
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

        public override string ComponentKind => "BkNetLagCompPooled";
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
            var copy = new BkNetLagCompPooled();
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
            w.Write("kind", "BkNetLagCompPooled");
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

    /// <summary>LagComp · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetLagCompBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkNetLagCompBatched";
        public override BrickCost EstimateCost() => new BrickCost(76, 88, 0);

        public override void ResetToDefault()
        {
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetLagCompBatched();
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetLagCompBatched");
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>LagComp · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetLagCompCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkNetLagCompCached";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetLagCompCached();
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetLagCompCached");
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>LagComp · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetLagCompStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkNetLagCompStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetLagCompStreamed();
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetLagCompStreamed");
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>LagComp · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetLagCompShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkNetLagCompShared";
        public override BrickCost EstimateCost() => new BrickCost(68, 80, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetLagCompShared();
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetLagCompShared");
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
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

    /// <summary>LagComp · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetLagCompDeterministic : BrickComponent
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

        public override string ComponentKind => "BkNetLagCompDeterministic";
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
            var copy = new BkNetLagCompDeterministic();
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
            w.Write("kind", "BkNetLagCompDeterministic");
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

    /// <summary>LagComp · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetLagCompIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkNetLagCompIncremental";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetLagCompIncremental();
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetLagCompIncremental");
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>LagComp · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetLagCompVerified : BrickComponent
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

        public override string ComponentKind => "BkNetLagCompVerified";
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
            var copy = new BkNetLagCompVerified();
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
            w.Write("kind", "BkNetLagCompVerified");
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

    /// <summary>Snapshot · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetSnapshotCompact : BrickComponent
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

        public override string ComponentKind => "BkNetSnapshotCompact";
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
            var copy = new BkNetSnapshotCompact();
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
            w.Write("kind", "BkNetSnapshotCompact");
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

    /// <summary>Snapshot · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetSnapshotFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkNetSnapshotFast";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetSnapshotFast();
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetSnapshotFast");
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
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
    public sealed class BkNetSnapshotPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkNetSnapshotPooled";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetSnapshotPooled();
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetSnapshotPooled");
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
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
    public sealed class BkNetSnapshotBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkNetSnapshotBatched";
        public override BrickCost EstimateCost() => new BrickCost(76, 88, 0);

        public override void ResetToDefault()
        {
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetSnapshotBatched();
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetSnapshotBatched");
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Snapshot · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetSnapshotCached : BrickComponent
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

        public override string ComponentKind => "BkNetSnapshotCached";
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
            var copy = new BkNetSnapshotCached();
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
            w.Write("kind", "BkNetSnapshotCached");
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

    /// <summary>Snapshot · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetSnapshotStreamed : BrickComponent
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

        public override string ComponentKind => "BkNetSnapshotStreamed";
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
            var copy = new BkNetSnapshotStreamed();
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
            w.Write("kind", "BkNetSnapshotStreamed");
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

    /// <summary>Snapshot · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetSnapshotShared : BrickComponent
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

        public override string ComponentKind => "BkNetSnapshotShared";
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
            var copy = new BkNetSnapshotShared();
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
            w.Write("kind", "BkNetSnapshotShared");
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

    /// <summary>Snapshot · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetSnapshotDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkNetSnapshotDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(93, 80, 24);

        public override void ResetToDefault()
        {
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetSnapshotDeterministic();
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetSnapshotDeterministic");
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Snapshot · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetSnapshotIncremental : BrickComponent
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

        public override string ComponentKind => "BkNetSnapshotIncremental";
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
            var copy = new BkNetSnapshotIncremental();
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
            w.Write("kind", "BkNetSnapshotIncremental");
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

    /// <summary>Snapshot · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetSnapshotVerified : BrickComponent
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

        public override string ComponentKind => "BkNetSnapshotVerified";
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
            var copy = new BkNetSnapshotVerified();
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
            w.Write("kind", "BkNetSnapshotVerified");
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
