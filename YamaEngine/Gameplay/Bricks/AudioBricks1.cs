// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Audio
{
    /// <summary>Source · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudSourceCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAudSourceCompact";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudSourceCompact();
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudSourceCompact");
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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

    /// <summary>Source · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudSourceFast : BrickComponent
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

        public override string ComponentKind => "BkAudSourceFast";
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
            var copy = new BkAudSourceFast();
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
            w.Write("kind", "BkAudSourceFast");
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

    /// <summary>Source · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudSourcePooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAudSourcePooled";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudSourcePooled();
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudSourcePooled");
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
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

    /// <summary>Source · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudSourceBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAudSourceBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudSourceBatched();
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudSourceBatched");
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Source · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudSourceCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAudSourceCached";
        public override BrickCost EstimateCost() => new BrickCost(88, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudSourceCached();
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudSourceCached");
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Source · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudSourceStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAudSourceStreamed";
        public override BrickCost EstimateCost() => new BrickCost(106, 88, 24);

        public override void ResetToDefault()
        {
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudSourceStreamed();
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudSourceStreamed");
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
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
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Source · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudSourceShared : BrickComponent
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

        public override string ComponentKind => "BkAudSourceShared";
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
            var copy = new BkAudSourceShared();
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
            w.Write("kind", "BkAudSourceShared");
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

    /// <summary>Source · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudSourceDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAudSourceDeterministic";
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
            var copy = new BkAudSourceDeterministic();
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
            w.Write("kind", "BkAudSourceDeterministic");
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

    /// <summary>Source · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudSourceIncremental : BrickComponent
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

        public override string ComponentKind => "BkAudSourceIncremental";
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
            var copy = new BkAudSourceIncremental();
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
            w.Write("kind", "BkAudSourceIncremental");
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

    /// <summary>Source · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudSourceVerified : BrickComponent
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

        public override string ComponentKind => "BkAudSourceVerified";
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
            var copy = new BkAudSourceVerified();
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
            w.Write("kind", "BkAudSourceVerified");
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

    /// <summary>Listener · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudListenerCompact : BrickComponent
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

        public override string ComponentKind => "BkAudListenerCompact";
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
            var copy = new BkAudListenerCompact();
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
            w.Write("kind", "BkAudListenerCompact");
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

    /// <summary>Listener · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudListenerFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAudListenerFast";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudListenerFast();
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudListenerFast");
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Listener · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudListenerPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAudListenerPooled";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudListenerPooled();
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudListenerPooled");
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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

    /// <summary>Listener · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudListenerBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAudListenerBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudListenerBatched();
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudListenerBatched");
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Listener · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudListenerCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAudListenerCached";
        public override BrickCost EstimateCost() => new BrickCost(88, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudListenerCached();
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudListenerCached");
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Listener · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudListenerStreamed : BrickComponent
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

        public override string ComponentKind => "BkAudListenerStreamed";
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
            var copy = new BkAudListenerStreamed();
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
            w.Write("kind", "BkAudListenerStreamed");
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

    /// <summary>Listener · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudListenerShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAudListenerShared";
        public override BrickCost EstimateCost() => new BrickCost(67, 80, 0);

        public override void ResetToDefault()
        {
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudListenerShared();
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudListenerShared");
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Listener · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudListenerDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAudListenerDeterministic";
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
            var copy = new BkAudListenerDeterministic();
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
            w.Write("kind", "BkAudListenerDeterministic");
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

    /// <summary>Listener · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudListenerIncremental : BrickComponent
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

        public override string ComponentKind => "BkAudListenerIncremental";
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
            var copy = new BkAudListenerIncremental();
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
            w.Write("kind", "BkAudListenerIncremental");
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

    /// <summary>Listener · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudListenerVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAudListenerVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudListenerVerified();
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudListenerVerified");
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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
            h = h * 31 + Attack.GetHashCode();
            h = h * 31 + (Loop ? 1 : 0);
            h = h * 31 + Pitch.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Gain.GetHashCode();
            h = h * 31 + Release.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Mixer · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudMixerCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAudMixerCompact";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudMixerCompact();
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudMixerCompact");
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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

    /// <summary>Mixer · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudMixerFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAudMixerFast";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 24);

        public override void ResetToDefault()
        {
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudMixerFast();
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudMixerFast");
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Mixer · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudMixerPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAudMixerPooled";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudMixerPooled();
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudMixerPooled");
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Mixer · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudMixerBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAudMixerBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudMixerBatched();
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudMixerBatched");
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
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

    /// <summary>Mixer · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudMixerCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAudMixerCached";
        public override BrickCost EstimateCost() => new BrickCost(88, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudMixerCached();
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudMixerCached");
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Mixer · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudMixerStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAudMixerStreamed";
        public override BrickCost EstimateCost() => new BrickCost(106, 88, 24);

        public override void ResetToDefault()
        {
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudMixerStreamed();
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudMixerStreamed");
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Mixer · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudMixerShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAudMixerShared";
        public override BrickCost EstimateCost() => new BrickCost(67, 80, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudMixerShared();
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudMixerShared");
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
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

    /// <summary>Mixer · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudMixerDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAudMixerDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudMixerDeterministic();
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudMixerDeterministic");
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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

    /// <summary>Mixer · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudMixerIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAudMixerIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudMixerIncremental();
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudMixerIncremental");
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Mixer · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudMixerVerified : BrickComponent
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

        public override string ComponentKind => "BkAudMixerVerified";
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
            var copy = new BkAudMixerVerified();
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
            w.Write("kind", "BkAudMixerVerified");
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

    /// <summary>Bus · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudBusCompact : BrickComponent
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

        public override string ComponentKind => "BkAudBusCompact";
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
            var copy = new BkAudBusCompact();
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
            w.Write("kind", "BkAudBusCompact");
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

    /// <summary>Bus · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudBusFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAudBusFast";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudBusFast();
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudBusFast");
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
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

    /// <summary>Bus · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudBusPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAudBusPooled";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudBusPooled();
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudBusPooled");
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Bus · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudBusBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAudBusBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudBusBatched();
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudBusBatched");
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Bus · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudBusCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAudBusCached";
        public override BrickCost EstimateCost() => new BrickCost(88, 88, 24);

        public override void ResetToDefault()
        {
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudBusCached();
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudBusCached");
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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

    /// <summary>Bus · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudBusStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAudBusStreamed";
        public override BrickCost EstimateCost() => new BrickCost(106, 88, 24);

        public override void ResetToDefault()
        {
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudBusStreamed();
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudBusStreamed");
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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

    /// <summary>Bus · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudBusShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAudBusShared";
        public override BrickCost EstimateCost() => new BrickCost(67, 80, 0);

        public override void ResetToDefault()
        {
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudBusShared();
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudBusShared");
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Bus · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudBusDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAudBusDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudBusDeterministic();
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudBusDeterministic");
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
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

    /// <summary>Bus · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudBusIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAudBusIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudBusIncremental();
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudBusIncremental");
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Bus · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudBusVerified : BrickComponent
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

        public override string ComponentKind => "BkAudBusVerified";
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
            var copy = new BkAudBusVerified();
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
            w.Write("kind", "BkAudBusVerified");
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

}
