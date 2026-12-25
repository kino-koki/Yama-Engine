// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Audio
{
    /// <summary>Group · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudGroupCompact : BrickComponent
    {
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAudGroupCompact";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGroupCompact();
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGroupCompact");
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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

    /// <summary>Group · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudGroupFast : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAudGroupFast";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGroupFast();
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGroupFast");
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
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

    /// <summary>Group · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudGroupPooled : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAudGroupPooled";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGroupPooled();
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGroupPooled");
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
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

    /// <summary>Group · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudGroupBatched : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAudGroupBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGroupBatched();
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGroupBatched");
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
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

    /// <summary>Group · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudGroupCached : BrickComponent
    {
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>声像（单位 -，范围 -1f..1f）。</summary>
        public float Pan = 0f;
        /// <summary>最大发声数（单位 count，范围 1..1024）。</summary>
        public int Voices = 16;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>起音时间（单位 s，范围 0f..10f）。</summary>
        public float Attack = 0.01f;
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAudGroupCached";
        public override BrickCost EstimateCost() => new BrickCost(88, 88, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGroupCached();
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGroupCached");
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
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

    /// <summary>Group · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudGroupStreamed : BrickComponent
    {
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>声像（单位 -，范围 -1f..1f）。</summary>
        public float Pan = 0f;
        /// <summary>最大发声数（单位 count，范围 1..1024）。</summary>
        public int Voices = 16;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>起音时间（单位 s，范围 0f..10f）。</summary>
        public float Attack = 0.01f;
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAudGroupStreamed";
        public override BrickCost EstimateCost() => new BrickCost(106, 88, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGroupStreamed();
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGroupStreamed");
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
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

    /// <summary>Group · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudGroupShared : BrickComponent
    {
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>声像（单位 -，范围 -1f..1f）。</summary>
        public float Pan = 0f;
        /// <summary>最大发声数（单位 count，范围 1..1024）。</summary>
        public int Voices = 16;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAudGroupShared";
        public override BrickCost EstimateCost() => new BrickCost(67, 80, 0);

        public override void ResetToDefault()
        {
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGroupShared();
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGroupShared");
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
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

    /// <summary>Group · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudGroupDeterministic : BrickComponent
    {
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>声像（单位 -，范围 -1f..1f）。</summary>
        public float Pan = 0f;
        /// <summary>最大发声数（单位 count，范围 1..1024）。</summary>
        public int Voices = 16;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAudGroupDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGroupDeterministic();
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGroupDeterministic");
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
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

    /// <summary>Group · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudGroupIncremental : BrickComponent
    {
        /// <summary>声像（单位 -，范围 -1f..1f）。</summary>
        public float Pan = 0f;
        /// <summary>最大发声数（单位 count，范围 1..1024）。</summary>
        public int Voices = 16;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>起音时间（单位 s，范围 0f..10f）。</summary>
        public float Attack = 0.01f;
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAudGroupIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGroupIncremental();
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGroupIncremental");
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Group · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudGroupVerified : BrickComponent
    {
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAudGroupVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGroupVerified();
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGroupVerified");
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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
            h = h * 31 + Pitch.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Gain.GetHashCode();
            h = h * 31 + Release.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Snapshot · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudSnapshotCompact : BrickComponent
    {
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAudSnapshotCompact";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudSnapshotCompact();
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudSnapshotCompact");
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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
    public sealed class BkAudSnapshotFast : BrickComponent
    {
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>声像（单位 -，范围 -1f..1f）。</summary>
        public float Pan = 0f;
        /// <summary>最大发声数（单位 count，范围 1..1024）。</summary>
        public int Voices = 16;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>起音时间（单位 s，范围 0f..10f）。</summary>
        public float Attack = 0.01f;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAudSnapshotFast";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudSnapshotFast();
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudSnapshotFast");
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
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
    public sealed class BkAudSnapshotPooled : BrickComponent
    {
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAudSnapshotPooled";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudSnapshotPooled();
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudSnapshotPooled");
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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
    public sealed class BkAudSnapshotBatched : BrickComponent
    {
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAudSnapshotBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudSnapshotBatched();
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudSnapshotBatched");
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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
    public sealed class BkAudSnapshotCached : BrickComponent
    {
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>声像（单位 -，范围 -1f..1f）。</summary>
        public float Pan = 0f;
        /// <summary>最大发声数（单位 count，范围 1..1024）。</summary>
        public int Voices = 16;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAudSnapshotCached";
        public override BrickCost EstimateCost() => new BrickCost(88, 88, 24);

        public override void ResetToDefault()
        {
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudSnapshotCached();
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudSnapshotCached");
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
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
    public sealed class BkAudSnapshotStreamed : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>起音时间（单位 s，范围 0f..10f）。</summary>
        public float Attack = 0.01f;
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAudSnapshotStreamed";
        public override BrickCost EstimateCost() => new BrickCost(106, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudSnapshotStreamed();
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudSnapshotStreamed");
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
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
    public sealed class BkAudSnapshotShared : BrickComponent
    {
        /// <summary>起音时间（单位 s，范围 0f..10f）。</summary>
        public float Attack = 0.01f;
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAudSnapshotShared";
        public override BrickCost EstimateCost() => new BrickCost(67, 80, 0);

        public override void ResetToDefault()
        {
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudSnapshotShared();
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudSnapshotShared");
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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
    public sealed class BkAudSnapshotDeterministic : BrickComponent
    {
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAudSnapshotDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudSnapshotDeterministic();
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudSnapshotDeterministic");
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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

    /// <summary>Snapshot · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudSnapshotIncremental : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>起音时间（单位 s，范围 0f..10f）。</summary>
        public float Attack = 0.01f;
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAudSnapshotIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudSnapshotIncremental();
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudSnapshotIncremental");
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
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
    public sealed class BkAudSnapshotVerified : BrickComponent
    {
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>声像（单位 -，范围 -1f..1f）。</summary>
        public float Pan = 0f;
        /// <summary>最大发声数（单位 count，范围 1..1024）。</summary>
        public int Voices = 16;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>起音时间（单位 s，范围 0f..10f）。</summary>
        public float Attack = 0.01f;
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAudSnapshotVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudSnapshotVerified();
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudSnapshotVerified");
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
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
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Pan.GetHashCode();
            h = h * 31 + Voices.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Attack.GetHashCode();
            h = h * 31 + (Loop ? 1 : 0);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Panning · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudPanningCompact : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>起音时间（单位 s，范围 0f..10f）。</summary>
        public float Attack = 0.01f;
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAudPanningCompact";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudPanningCompact();
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudPanningCompact");
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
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

    /// <summary>Panning · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudPanningFast : BrickComponent
    {
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>声像（单位 -，范围 -1f..1f）。</summary>
        public float Pan = 0f;
        /// <summary>最大发声数（单位 count，范围 1..1024）。</summary>
        public int Voices = 16;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>起音时间（单位 s，范围 0f..10f）。</summary>
        public float Attack = 0.01f;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAudPanningFast";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudPanningFast();
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudPanningFast");
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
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

    /// <summary>Panning · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudPanningPooled : BrickComponent
    {
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAudPanningPooled";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudPanningPooled();
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudPanningPooled");
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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

    /// <summary>Panning · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudPanningBatched : BrickComponent
    {
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>声像（单位 -，范围 -1f..1f）。</summary>
        public float Pan = 0f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAudPanningBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudPanningBatched();
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudPanningBatched");
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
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

    /// <summary>Panning · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudPanningCached : BrickComponent
    {
        /// <summary>最大发声数（单位 count，范围 1..1024）。</summary>
        public int Voices = 16;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>起音时间（单位 s，范围 0f..10f）。</summary>
        public float Attack = 0.01f;
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAudPanningCached";
        public override BrickCost EstimateCost() => new BrickCost(88, 88, 24);

        public override void ResetToDefault()
        {
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudPanningCached();
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudPanningCached");
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Panning · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudPanningStreamed : BrickComponent
    {
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAudPanningStreamed";
        public override BrickCost EstimateCost() => new BrickCost(106, 88, 24);

        public override void ResetToDefault()
        {
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudPanningStreamed();
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudPanningStreamed");
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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

    /// <summary>Panning · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudPanningShared : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>声像（单位 -，范围 -1f..1f）。</summary>
        public float Pan = 0f;
        /// <summary>最大发声数（单位 count，范围 1..1024）。</summary>
        public int Voices = 16;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAudPanningShared";
        public override BrickCost EstimateCost() => new BrickCost(67, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudPanningShared();
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudPanningShared");
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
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

    /// <summary>Panning · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudPanningDeterministic : BrickComponent
    {
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>声像（单位 -，范围 -1f..1f）。</summary>
        public float Pan = 0f;
        /// <summary>最大发声数（单位 count，范围 1..1024）。</summary>
        public int Voices = 16;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAudPanningDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudPanningDeterministic();
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudPanningDeterministic");
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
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

    /// <summary>Panning · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudPanningIncremental : BrickComponent
    {
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>声像（单位 -，范围 -1f..1f）。</summary>
        public float Pan = 0f;
        /// <summary>最大发声数（单位 count，范围 1..1024）。</summary>
        public int Voices = 16;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAudPanningIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudPanningIncremental();
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudPanningIncremental");
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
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

    /// <summary>Panning · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudPanningVerified : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAudPanningVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudPanningVerified();
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudPanningVerified");
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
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
            h = h * 31 + Gain.GetHashCode();
            h = h * 31 + Release.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Gain · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudGainCompact : BrickComponent
    {
        /// <summary>最大发声数（单位 count，范围 1..1024）。</summary>
        public int Voices = 16;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>起音时间（单位 s，范围 0f..10f）。</summary>
        public float Attack = 0.01f;
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAudGainCompact";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGainCompact();
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGainCompact");
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Gain · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudGainFast : BrickComponent
    {
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>声像（单位 -，范围 -1f..1f）。</summary>
        public float Pan = 0f;
        /// <summary>最大发声数（单位 count，范围 1..1024）。</summary>
        public int Voices = 16;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAudGainFast";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 24);

        public override void ResetToDefault()
        {
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGainFast();
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGainFast");
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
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

    /// <summary>Gain · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudGainPooled : BrickComponent
    {
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAudGainPooled";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGainPooled();
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGainPooled");
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Gain · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudGainBatched : BrickComponent
    {
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>声像（单位 -，范围 -1f..1f）。</summary>
        public float Pan = 0f;
        /// <summary>最大发声数（单位 count，范围 1..1024）。</summary>
        public int Voices = 16;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>起音时间（单位 s，范围 0f..10f）。</summary>
        public float Attack = 0.01f;
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAudGainBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGainBatched();
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGainBatched");
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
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

    /// <summary>Gain · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudGainCached : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>起音时间（单位 s，范围 0f..10f）。</summary>
        public float Attack = 0.01f;
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAudGainCached";
        public override BrickCost EstimateCost() => new BrickCost(88, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGainCached();
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGainCached");
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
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

    /// <summary>Gain · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudGainStreamed : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>起音时间（单位 s，范围 0f..10f）。</summary>
        public float Attack = 0.01f;
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAudGainStreamed";
        public override BrickCost EstimateCost() => new BrickCost(106, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGainStreamed();
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGainStreamed");
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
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

    /// <summary>Gain · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudGainShared : BrickComponent
    {
        /// <summary>起音时间（单位 s，范围 0f..10f）。</summary>
        public float Attack = 0.01f;
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAudGainShared";
        public override BrickCost EstimateCost() => new BrickCost(67, 80, 0);

        public override void ResetToDefault()
        {
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGainShared();
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGainShared");
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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

    /// <summary>Gain · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudGainDeterministic : BrickComponent
    {
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>衰减半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 10f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>声像（单位 -，范围 -1f..1f）。</summary>
        public float Pan = 0f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAudGainDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGainDeterministic();
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGainDeterministic");
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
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

    /// <summary>Gain · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudGainIncremental : BrickComponent
    {
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAudGainIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGainIncremental();
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGainIncremental");
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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

    /// <summary>Gain · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudGainVerified : BrickComponent
    {
        /// <summary>循环播放（单位 -，范围 0..0）。</summary>
        public bool Loop = false;
        /// <summary>音高（单位 -，范围 0.1f..4f）。</summary>
        public float Pitch = 1f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>增益（单位 -，范围 0f..8f）。</summary>
        public float Gain = 1f;
        /// <summary>释放时间（单位 s，范围 0f..10f）。</summary>
        public float Release = 0.1f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAudGainVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudGainVerified();
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudGainVerified");
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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
            h = h * 31 + (Loop ? 1 : 0);
            h = h * 31 + Pitch.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Gain.GetHashCode();
            h = h * 31 + Release.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
