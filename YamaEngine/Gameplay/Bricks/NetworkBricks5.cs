// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Network
{
    /// <summary>Serializer · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetSerializerCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkNetSerializerCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetSerializerCompact();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetSerializerCompact");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Serializer · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetSerializerFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkNetSerializerFast";
        public override BrickCost EstimateCost() => new BrickCost(72, 80, 24);

        public override void ResetToDefault()
        {
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetSerializerFast();
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetSerializerFast");
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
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

    /// <summary>Serializer · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetSerializerPooled : BrickComponent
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

        public override string ComponentKind => "BkNetSerializerPooled";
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
            var copy = new BkNetSerializerPooled();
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
            w.Write("kind", "BkNetSerializerPooled");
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

    /// <summary>Serializer · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetSerializerBatched : BrickComponent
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

        public override string ComponentKind => "BkNetSerializerBatched";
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
            var copy = new BkNetSerializerBatched();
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
            w.Write("kind", "BkNetSerializerBatched");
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

    /// <summary>Serializer · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetSerializerCached : BrickComponent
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

        public override string ComponentKind => "BkNetSerializerCached";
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
            var copy = new BkNetSerializerCached();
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
            w.Write("kind", "BkNetSerializerCached");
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

    /// <summary>Serializer · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetSerializerStreamed : BrickComponent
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

        public override string ComponentKind => "BkNetSerializerStreamed";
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
            var copy = new BkNetSerializerStreamed();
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
            w.Write("kind", "BkNetSerializerStreamed");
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

    /// <summary>Serializer · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetSerializerShared : BrickComponent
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

        public override string ComponentKind => "BkNetSerializerShared";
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
            var copy = new BkNetSerializerShared();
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
            w.Write("kind", "BkNetSerializerShared");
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

    /// <summary>Serializer · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetSerializerDeterministic : BrickComponent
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

        public override string ComponentKind => "BkNetSerializerDeterministic";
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
            var copy = new BkNetSerializerDeterministic();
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
            w.Write("kind", "BkNetSerializerDeterministic");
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

    /// <summary>Serializer · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetSerializerIncremental : BrickComponent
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

        public override string ComponentKind => "BkNetSerializerIncremental";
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
            var copy = new BkNetSerializerIncremental();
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
            w.Write("kind", "BkNetSerializerIncremental");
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

    /// <summary>Serializer · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetSerializerVerified : BrickComponent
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

        public override string ComponentKind => "BkNetSerializerVerified";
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
            var copy = new BkNetSerializerVerified();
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
            w.Write("kind", "BkNetSerializerVerified");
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

    /// <summary>Priority · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetPriorityCompact : BrickComponent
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

        public override string ComponentKind => "BkNetPriorityCompact";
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
            var copy = new BkNetPriorityCompact();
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
            w.Write("kind", "BkNetPriorityCompact");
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

    /// <summary>Priority · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetPriorityFast : BrickComponent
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

        public override string ComponentKind => "BkNetPriorityFast";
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
            var copy = new BkNetPriorityFast();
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
            w.Write("kind", "BkNetPriorityFast");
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

    /// <summary>Priority · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetPriorityPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkNetPriorityPooled";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetPriorityPooled();
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetPriorityPooled");
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Priority · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetPriorityBatched : BrickComponent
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

        public override string ComponentKind => "BkNetPriorityBatched";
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
            var copy = new BkNetPriorityBatched();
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
            w.Write("kind", "BkNetPriorityBatched");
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

    /// <summary>Priority · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetPriorityCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkNetPriorityCached";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetPriorityCached();
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetPriorityCached");
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Priority · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetPriorityStreamed : BrickComponent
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

        public override string ComponentKind => "BkNetPriorityStreamed";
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
            var copy = new BkNetPriorityStreamed();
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
            w.Write("kind", "BkNetPriorityStreamed");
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

    /// <summary>Priority · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetPriorityShared : BrickComponent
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

        public override string ComponentKind => "BkNetPriorityShared";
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
            var copy = new BkNetPriorityShared();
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
            w.Write("kind", "BkNetPriorityShared");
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

    /// <summary>Priority · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetPriorityDeterministic : BrickComponent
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

        public override string ComponentKind => "BkNetPriorityDeterministic";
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
            var copy = new BkNetPriorityDeterministic();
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
            w.Write("kind", "BkNetPriorityDeterministic");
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

    /// <summary>Priority · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetPriorityIncremental : BrickComponent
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

        public override string ComponentKind => "BkNetPriorityIncremental";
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
            var copy = new BkNetPriorityIncremental();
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
            w.Write("kind", "BkNetPriorityIncremental");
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

    /// <summary>Priority · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetPriorityVerified : BrickComponent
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

        public override string ComponentKind => "BkNetPriorityVerified";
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
            var copy = new BkNetPriorityVerified();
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
            w.Write("kind", "BkNetPriorityVerified");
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

    /// <summary>Reliability · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetReliabilityCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkNetReliabilityCompact";
        public override BrickCost EstimateCost() => new BrickCost(74, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetReliabilityCompact();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetReliabilityCompact");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Reliability · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetReliabilityFast : BrickComponent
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

        public override string ComponentKind => "BkNetReliabilityFast";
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
            var copy = new BkNetReliabilityFast();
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
            w.Write("kind", "BkNetReliabilityFast");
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

    /// <summary>Reliability · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetReliabilityPooled : BrickComponent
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

        public override string ComponentKind => "BkNetReliabilityPooled";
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
            var copy = new BkNetReliabilityPooled();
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
            w.Write("kind", "BkNetReliabilityPooled");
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

    /// <summary>Reliability · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetReliabilityBatched : BrickComponent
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

        public override string ComponentKind => "BkNetReliabilityBatched";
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
            var copy = new BkNetReliabilityBatched();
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
            w.Write("kind", "BkNetReliabilityBatched");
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

    /// <summary>Reliability · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetReliabilityCached : BrickComponent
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

        public override string ComponentKind => "BkNetReliabilityCached";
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
            var copy = new BkNetReliabilityCached();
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
            w.Write("kind", "BkNetReliabilityCached");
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

    /// <summary>Reliability · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetReliabilityStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkNetReliabilityStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            Reliable = false;
            Window = 8;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetReliabilityStreamed();
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.Reliable = Reliable;
            copy.Window = Window;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetReliabilityStreamed");
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("Reliable", Reliable);
            w.Write("Window", Window);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            Reliable = r.ReadBool("Reliable", false);
            Window = r.ReadInt32("Window", 8);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Rate < 1 || Rate > 240) { reason = "Rate 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (BudgetBytes < 0 || BudgetBytes > 1048576) { reason = "BudgetBytes 越界"; return false; }
            if (Window < 1 || Window > 1024) { reason = "Window 越界"; return false; }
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

    /// <summary>Reliability · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetReliabilityShared : BrickComponent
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

        public override string ComponentKind => "BkNetReliabilityShared";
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
            var copy = new BkNetReliabilityShared();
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
            w.Write("kind", "BkNetReliabilityShared");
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

    /// <summary>Reliability · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetReliabilityDeterministic : BrickComponent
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

        public override string ComponentKind => "BkNetReliabilityDeterministic";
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
            var copy = new BkNetReliabilityDeterministic();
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
            w.Write("kind", "BkNetReliabilityDeterministic");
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

    /// <summary>Reliability · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetReliabilityIncremental : BrickComponent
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

        public override string ComponentKind => "BkNetReliabilityIncremental";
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
            var copy = new BkNetReliabilityIncremental();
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
            w.Write("kind", "BkNetReliabilityIncremental");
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

    /// <summary>Reliability · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetReliabilityVerified : BrickComponent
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

        public override string ComponentKind => "BkNetReliabilityVerified";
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
            var copy = new BkNetReliabilityVerified();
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
            w.Write("kind", "BkNetReliabilityVerified");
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

    /// <summary>Clock · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkNetClockCompact : BrickComponent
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

        public override string ComponentKind => "BkNetClockCompact";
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
            var copy = new BkNetClockCompact();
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
            w.Write("kind", "BkNetClockCompact");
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

    /// <summary>Clock · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkNetClockFast : BrickComponent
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

        public override string ComponentKind => "BkNetClockFast";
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
            var copy = new BkNetClockFast();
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
            w.Write("kind", "BkNetClockFast");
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

    /// <summary>Clock · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkNetClockPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkNetClockPooled";
        public override BrickCost EstimateCost() => new BrickCost(82, 80, 0);

        public override void ResetToDefault()
        {
            Timeout = 5f;
            Retries = 3;
            Rate = 20;
            Threshold = 0.01f;
            Tag = "";
            BudgetBytes = 1400;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkNetClockPooled();
            copy.Timeout = Timeout;
            copy.Retries = Retries;
            copy.Rate = Rate;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BudgetBytes = BudgetBytes;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkNetClockPooled");
            w.Write("Timeout", Timeout);
            w.Write("Retries", Retries);
            w.Write("Rate", Rate);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BudgetBytes", BudgetBytes);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Timeout = r.ReadSingle("Timeout", 5f);
            Retries = r.ReadInt32("Retries", 3);
            Rate = r.ReadInt32("Rate", 20);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BudgetBytes = r.ReadInt32("BudgetBytes", 1400);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Clock · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkNetClockBatched : BrickComponent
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

        public override string ComponentKind => "BkNetClockBatched";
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
            var copy = new BkNetClockBatched();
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
            w.Write("kind", "BkNetClockBatched");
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

    /// <summary>Clock · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkNetClockCached : BrickComponent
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

        public override string ComponentKind => "BkNetClockCached";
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
            var copy = new BkNetClockCached();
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
            w.Write("kind", "BkNetClockCached");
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

    /// <summary>Clock · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkNetClockStreamed : BrickComponent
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

        public override string ComponentKind => "BkNetClockStreamed";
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
            var copy = new BkNetClockStreamed();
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
            w.Write("kind", "BkNetClockStreamed");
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

    /// <summary>Clock · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkNetClockShared : BrickComponent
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

        public override string ComponentKind => "BkNetClockShared";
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
            var copy = new BkNetClockShared();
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
            w.Write("kind", "BkNetClockShared");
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

    /// <summary>Clock · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkNetClockDeterministic : BrickComponent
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

        public override string ComponentKind => "BkNetClockDeterministic";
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
            var copy = new BkNetClockDeterministic();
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
            w.Write("kind", "BkNetClockDeterministic");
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

    /// <summary>Clock · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkNetClockIncremental : BrickComponent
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

        public override string ComponentKind => "BkNetClockIncremental";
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
            var copy = new BkNetClockIncremental();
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
            w.Write("kind", "BkNetClockIncremental");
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

    /// <summary>Clock · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkNetClockVerified : BrickComponent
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

        public override string ComponentKind => "BkNetClockVerified";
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
            var copy = new BkNetClockVerified();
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
            w.Write("kind", "BkNetClockVerified");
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

}
