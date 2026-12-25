// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Audio
{
    /// <summary>Filter · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudFilterCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAudFilterCompact";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudFilterCompact();
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudFilterCompact");
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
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

    /// <summary>Filter · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudFilterFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAudFilterFast";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudFilterFast();
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudFilterFast");
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Filter · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudFilterPooled : BrickComponent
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

        public override string ComponentKind => "BkAudFilterPooled";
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
            var copy = new BkAudFilterPooled();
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
            w.Write("kind", "BkAudFilterPooled");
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

    /// <summary>Filter · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudFilterBatched : BrickComponent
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

        public override string ComponentKind => "BkAudFilterBatched";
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
            var copy = new BkAudFilterBatched();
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
            w.Write("kind", "BkAudFilterBatched");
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

    /// <summary>Filter · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudFilterCached : BrickComponent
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

        public override string ComponentKind => "BkAudFilterCached";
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
            var copy = new BkAudFilterCached();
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
            w.Write("kind", "BkAudFilterCached");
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

    /// <summary>Filter · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudFilterStreamed : BrickComponent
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

        public override string ComponentKind => "BkAudFilterStreamed";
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
            var copy = new BkAudFilterStreamed();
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
            w.Write("kind", "BkAudFilterStreamed");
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

    /// <summary>Filter · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudFilterShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAudFilterShared";
        public override BrickCost EstimateCost() => new BrickCost(67, 80, 0);

        public override void ResetToDefault()
        {
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudFilterShared();
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudFilterShared");
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Filter · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudFilterDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAudFilterDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudFilterDeterministic();
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudFilterDeterministic");
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Filter · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudFilterIncremental : BrickComponent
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

        public override string ComponentKind => "BkAudFilterIncremental";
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
            var copy = new BkAudFilterIncremental();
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
            w.Write("kind", "BkAudFilterIncremental");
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

    /// <summary>Filter · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudFilterVerified : BrickComponent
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

        public override string ComponentKind => "BkAudFilterVerified";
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
            var copy = new BkAudFilterVerified();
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
            w.Write("kind", "BkAudFilterVerified");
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

    /// <summary>Reverb · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudReverbCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAudReverbCompact";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudReverbCompact();
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudReverbCompact");
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Reverb · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudReverbFast : BrickComponent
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

        public override string ComponentKind => "BkAudReverbFast";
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
            var copy = new BkAudReverbFast();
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
            w.Write("kind", "BkAudReverbFast");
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

    /// <summary>Reverb · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudReverbPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAudReverbPooled";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudReverbPooled();
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudReverbPooled");
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Reverb · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudReverbBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAudReverbBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudReverbBatched();
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudReverbBatched");
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Reverb · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudReverbCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAudReverbCached";
        public override BrickCost EstimateCost() => new BrickCost(88, 88, 24);

        public override void ResetToDefault()
        {
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudReverbCached();
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudReverbCached");
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Reverb · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudReverbStreamed : BrickComponent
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

        public override string ComponentKind => "BkAudReverbStreamed";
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
            var copy = new BkAudReverbStreamed();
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
            w.Write("kind", "BkAudReverbStreamed");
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

    /// <summary>Reverb · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudReverbShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAudReverbShared";
        public override BrickCost EstimateCost() => new BrickCost(67, 80, 0);

        public override void ResetToDefault()
        {
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudReverbShared();
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudReverbShared");
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Reverb · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudReverbDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAudReverbDeterministic";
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
            var copy = new BkAudReverbDeterministic();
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
            w.Write("kind", "BkAudReverbDeterministic");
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

    /// <summary>Reverb · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudReverbIncremental : BrickComponent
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

        public override string ComponentKind => "BkAudReverbIncremental";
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
            var copy = new BkAudReverbIncremental();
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
            w.Write("kind", "BkAudReverbIncremental");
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

    /// <summary>Reverb · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudReverbVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAudReverbVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudReverbVerified();
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudReverbVerified");
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Release.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Pan.GetHashCode();
            h = h * 31 + Voices.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Echo · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudEchoCompact : BrickComponent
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

        public override string ComponentKind => "BkAudEchoCompact";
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
            var copy = new BkAudEchoCompact();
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
            w.Write("kind", "BkAudEchoCompact");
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

    /// <summary>Echo · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudEchoFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAudEchoFast";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 24);

        public override void ResetToDefault()
        {
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudEchoFast();
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudEchoFast");
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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

    /// <summary>Echo · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudEchoPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAudEchoPooled";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudEchoPooled();
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudEchoPooled");
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Echo · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudEchoBatched : BrickComponent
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

        public override string ComponentKind => "BkAudEchoBatched";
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
            var copy = new BkAudEchoBatched();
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
            w.Write("kind", "BkAudEchoBatched");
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

    /// <summary>Echo · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudEchoCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAudEchoCached";
        public override BrickCost EstimateCost() => new BrickCost(88, 88, 24);

        public override void ResetToDefault()
        {
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudEchoCached();
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudEchoCached");
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Echo · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudEchoStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAudEchoStreamed";
        public override BrickCost EstimateCost() => new BrickCost(106, 88, 24);

        public override void ResetToDefault()
        {
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudEchoStreamed();
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudEchoStreamed");
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Echo · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudEchoShared : BrickComponent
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

        public override string ComponentKind => "BkAudEchoShared";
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
            var copy = new BkAudEchoShared();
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
            w.Write("kind", "BkAudEchoShared");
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

    /// <summary>Echo · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudEchoDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAudEchoDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudEchoDeterministic();
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudEchoDeterministic");
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Echo · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudEchoIncremental : BrickComponent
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

        public override string ComponentKind => "BkAudEchoIncremental";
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
            var copy = new BkAudEchoIncremental();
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
            w.Write("kind", "BkAudEchoIncremental");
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

    /// <summary>Echo · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudEchoVerified : BrickComponent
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

        public override string ComponentKind => "BkAudEchoVerified";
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
            var copy = new BkAudEchoVerified();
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
            w.Write("kind", "BkAudEchoVerified");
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

    /// <summary>Compressor · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudCompressorCompact : BrickComponent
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

        public override string ComponentKind => "BkAudCompressorCompact";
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
            var copy = new BkAudCompressorCompact();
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
            w.Write("kind", "BkAudCompressorCompact");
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

    /// <summary>Compressor · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudCompressorFast : BrickComponent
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

        public override string ComponentKind => "BkAudCompressorFast";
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
            var copy = new BkAudCompressorFast();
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
            w.Write("kind", "BkAudCompressorFast");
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

    /// <summary>Compressor · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudCompressorPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAudCompressorPooled";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudCompressorPooled();
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudCompressorPooled");
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Compressor · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudCompressorBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAudCompressorBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudCompressorBatched();
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudCompressorBatched");
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Compressor · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudCompressorCached : BrickComponent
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

        public override string ComponentKind => "BkAudCompressorCached";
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
            var copy = new BkAudCompressorCached();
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
            w.Write("kind", "BkAudCompressorCached");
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

    /// <summary>Compressor · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudCompressorStreamed : BrickComponent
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

        public override string ComponentKind => "BkAudCompressorStreamed";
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
            var copy = new BkAudCompressorStreamed();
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
            w.Write("kind", "BkAudCompressorStreamed");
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

    /// <summary>Compressor · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudCompressorShared : BrickComponent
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

        public override string ComponentKind => "BkAudCompressorShared";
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
            var copy = new BkAudCompressorShared();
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
            w.Write("kind", "BkAudCompressorShared");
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

    /// <summary>Compressor · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudCompressorDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAudCompressorDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudCompressorDeterministic();
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudCompressorDeterministic");
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Compressor · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudCompressorIncremental : BrickComponent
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

        public override string ComponentKind => "BkAudCompressorIncremental";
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
            var copy = new BkAudCompressorIncremental();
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
            w.Write("kind", "BkAudCompressorIncremental");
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

    /// <summary>Compressor · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudCompressorVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAudCompressorVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudCompressorVerified();
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudCompressorVerified");
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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
            h = h * 31 + Pan.GetHashCode();
            h = h * 31 + Voices.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Attack.GetHashCode();
            h = h * 31 + (Loop ? 1 : 0);
            h = h * 31 + Pitch.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
