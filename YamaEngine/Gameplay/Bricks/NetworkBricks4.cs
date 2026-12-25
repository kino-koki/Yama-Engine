// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Network
{
    /// <summary>Heartbeat · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetHeartbeatCompact : BrickComponent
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

        public override string ComponentKind => "BkNetHeartbeatCompact";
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
            var copy = new BkNetHeartbeatCompact();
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
            w.Write("kind", "BkNetHeartbeatCompact");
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

    /// <summary>Heartbeat · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetHeartbeatFast : BrickComponent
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

        public override string ComponentKind => "BkNetHeartbeatFast";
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
            var copy = new BkNetHeartbeatFast();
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
            w.Write("kind", "BkNetHeartbeatFast");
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

    /// <summary>Heartbeat · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetHeartbeatPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkNetHeartbeatPooled";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetHeartbeatPooled();
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetHeartbeatPooled");
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Heartbeat · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetHeartbeatBatched : BrickComponent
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

        public override string ComponentKind => "BkNetHeartbeatBatched";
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
            var copy = new BkNetHeartbeatBatched();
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
            w.Write("kind", "BkNetHeartbeatBatched");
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

    /// <summary>Heartbeat · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetHeartbeatCached : BrickComponent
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

        public override string ComponentKind => "BkNetHeartbeatCached";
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
            var copy = new BkNetHeartbeatCached();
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
            w.Write("kind", "BkNetHeartbeatCached");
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

    /// <summary>Heartbeat · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetHeartbeatStreamed : BrickComponent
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

        public override string ComponentKind => "BkNetHeartbeatStreamed";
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
            var copy = new BkNetHeartbeatStreamed();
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
            w.Write("kind", "BkNetHeartbeatStreamed");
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

    /// <summary>Heartbeat · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetHeartbeatShared : BrickComponent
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

        public override string ComponentKind => "BkNetHeartbeatShared";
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
            var copy = new BkNetHeartbeatShared();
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
            w.Write("kind", "BkNetHeartbeatShared");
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

    /// <summary>Heartbeat · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetHeartbeatDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkNetHeartbeatDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(93, 80, 24);

        public override void ResetToDefault()
        {
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetHeartbeatDeterministic();
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetHeartbeatDeterministic");
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Heartbeat · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetHeartbeatIncremental : BrickComponent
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

        public override string ComponentKind => "BkNetHeartbeatIncremental";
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
            var copy = new BkNetHeartbeatIncremental();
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
            w.Write("kind", "BkNetHeartbeatIncremental");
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

    /// <summary>Heartbeat · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetHeartbeatVerified : BrickComponent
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

        public override string ComponentKind => "BkNetHeartbeatVerified";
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
            var copy = new BkNetHeartbeatVerified();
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
            w.Write("kind", "BkNetHeartbeatVerified");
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

    /// <summary>Handshake · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetHandshakeCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkNetHandshakeCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetHandshakeCompact();
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetHandshakeCompact");
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Handshake · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetHandshakeFast : BrickComponent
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

        public override string ComponentKind => "BkNetHandshakeFast";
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
            var copy = new BkNetHandshakeFast();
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
            w.Write("kind", "BkNetHandshakeFast");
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

    /// <summary>Handshake · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetHandshakePooled : BrickComponent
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

        public override string ComponentKind => "BkNetHandshakePooled";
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
            var copy = new BkNetHandshakePooled();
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
            w.Write("kind", "BkNetHandshakePooled");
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

    /// <summary>Handshake · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetHandshakeBatched : BrickComponent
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

        public override string ComponentKind => "BkNetHandshakeBatched";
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
            var copy = new BkNetHandshakeBatched();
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
            w.Write("kind", "BkNetHandshakeBatched");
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

    /// <summary>Handshake · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetHandshakeCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkNetHandshakeCached";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetHandshakeCached();
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetHandshakeCached");
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Handshake · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetHandshakeStreamed : BrickComponent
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

        public override string ComponentKind => "BkNetHandshakeStreamed";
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
            var copy = new BkNetHandshakeStreamed();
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
            w.Write("kind", "BkNetHandshakeStreamed");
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

    /// <summary>Handshake · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetHandshakeShared : BrickComponent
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

        public override string ComponentKind => "BkNetHandshakeShared";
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
            var copy = new BkNetHandshakeShared();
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
            w.Write("kind", "BkNetHandshakeShared");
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

    /// <summary>Handshake · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetHandshakeDeterministic : BrickComponent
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

        public override string ComponentKind => "BkNetHandshakeDeterministic";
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
            var copy = new BkNetHandshakeDeterministic();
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
            w.Write("kind", "BkNetHandshakeDeterministic");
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

    /// <summary>Handshake · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetHandshakeIncremental : BrickComponent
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

        public override string ComponentKind => "BkNetHandshakeIncremental";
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
            var copy = new BkNetHandshakeIncremental();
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
            w.Write("kind", "BkNetHandshakeIncremental");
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

    /// <summary>Handshake · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetHandshakeVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkNetHandshakeVerified";
        public override BrickCost EstimateCost() => new BrickCost(120, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetHandshakeVerified();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetHandshakeVerified");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Timeout.GetHashCode();
            h = h * 31 + Retries.GetHashCode();
            h = h * 31 + Rate.GetHashCode();
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Match · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetMatchCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkNetMatchCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetMatchCompact();
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetMatchCompact");
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Match · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetMatchFast : BrickComponent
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

        public override string ComponentKind => "BkNetMatchFast";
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
            var copy = new BkNetMatchFast();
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
            w.Write("kind", "BkNetMatchFast");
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

    /// <summary>Match · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetMatchPooled : BrickComponent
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

        public override string ComponentKind => "BkNetMatchPooled";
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
            var copy = new BkNetMatchPooled();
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
            w.Write("kind", "BkNetMatchPooled");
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

    /// <summary>Match · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetMatchBatched : BrickComponent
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

        public override string ComponentKind => "BkNetMatchBatched";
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
            var copy = new BkNetMatchBatched();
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
            w.Write("kind", "BkNetMatchBatched");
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

    /// <summary>Match · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetMatchCached : BrickComponent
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

        public override string ComponentKind => "BkNetMatchCached";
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
            var copy = new BkNetMatchCached();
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
            w.Write("kind", "BkNetMatchCached");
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

    /// <summary>Match · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetMatchStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkNetMatchStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetMatchStreamed();
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetMatchStreamed");
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Match · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetMatchShared : BrickComponent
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

        public override string ComponentKind => "BkNetMatchShared";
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
            var copy = new BkNetMatchShared();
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
            w.Write("kind", "BkNetMatchShared");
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

    /// <summary>Match · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetMatchDeterministic : BrickComponent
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

        public override string ComponentKind => "BkNetMatchDeterministic";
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
            var copy = new BkNetMatchDeterministic();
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
            w.Write("kind", "BkNetMatchDeterministic");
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

    /// <summary>Match · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetMatchIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkNetMatchIncremental";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 24);

        public override void ResetToDefault()
        {
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetMatchIncremental();
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetMatchIncremental");
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Match · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetMatchVerified : BrickComponent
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

        public override string ComponentKind => "BkNetMatchVerified";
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
            var copy = new BkNetMatchVerified();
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
            w.Write("kind", "BkNetMatchVerified");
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

    /// <summary>Transport · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetTransportCompact : BrickComponent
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

        public override string ComponentKind => "BkNetTransportCompact";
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
            var copy = new BkNetTransportCompact();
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
            w.Write("kind", "BkNetTransportCompact");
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

    /// <summary>Transport · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetTransportFast : BrickComponent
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

        public override string ComponentKind => "BkNetTransportFast";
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
            var copy = new BkNetTransportFast();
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
            w.Write("kind", "BkNetTransportFast");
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

    /// <summary>Transport · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetTransportPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkNetTransportPooled";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetTransportPooled();
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetTransportPooled");
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Transport · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetTransportBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkNetTransportBatched";
        public override BrickCost EstimateCost() => new BrickCost(76, 88, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            Sequence = 0;
            Channel = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetTransportBatched();
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetTransportBatched");
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
            if (Sequence < 0 || Sequence > 1073741824) { reason = "Sequence 越界"; return false; }
            if (Channel < 0 || Channel > 255) { reason = "Channel 越界"; return false; }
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

    /// <summary>Transport · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetTransportCached : BrickComponent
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

        public override string ComponentKind => "BkNetTransportCached";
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
            var copy = new BkNetTransportCached();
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
            w.Write("kind", "BkNetTransportCached");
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

    /// <summary>Transport · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetTransportStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkNetTransportStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetTransportStreamed();
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetTransportStreamed");
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Transport · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetTransportShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkNetTransportShared";
        public override BrickCost EstimateCost() => new BrickCost(68, 80, 0);

        public override void ResetToDefault()
        {
            Window = 8;
            Sequence = 0;
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetTransportShared();
            copy.Window = Window;
            copy.Sequence = Sequence;
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetTransportShared");
            w.Write("Window", Window);
            w.Write("Sequence", Sequence);
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Window = r.ReadInt32("Window", 8);
            Sequence = r.ReadInt32("Sequence", 0);
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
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
            if (Timeout < 0f || Timeout > 600f) { reason = "Timeout 越界"; return false; }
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

    /// <summary>Transport · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetTransportDeterministic : BrickComponent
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

        public override string ComponentKind => "BkNetTransportDeterministic";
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
            var copy = new BkNetTransportDeterministic();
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
            w.Write("kind", "BkNetTransportDeterministic");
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

    /// <summary>Transport · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetTransportIncremental : BrickComponent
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

        public override string ComponentKind => "BkNetTransportIncremental";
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
            var copy = new BkNetTransportIncremental();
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
            w.Write("kind", "BkNetTransportIncremental");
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

    /// <summary>Transport · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetTransportVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkNetTransportVerified";
        public override BrickCost EstimateCost() => new BrickCost(120, 80, 24);

        public override void ResetToDefault()
        {
            Channel = 0;
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetTransportVerified();
            copy.Channel = Channel;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetTransportVerified");
            w.Write("Channel", Channel);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Channel = r.ReadInt32("Channel", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Channel.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Timeout.GetHashCode();
            h = h * 31 + Retries.GetHashCode();
            h = h * 31 + Rate.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
