// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Audio
{
    /// <summary>Attenuation · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudAttenuationCompact : BrickComponent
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

        public override string ComponentKind => "BkAudAttenuationCompact";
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
            var copy = new BkAudAttenuationCompact();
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
            w.Write("kind", "BkAudAttenuationCompact");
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

    /// <summary>Attenuation · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudAttenuationFast : BrickComponent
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

        public override string ComponentKind => "BkAudAttenuationFast";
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
            var copy = new BkAudAttenuationFast();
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
            w.Write("kind", "BkAudAttenuationFast");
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

    /// <summary>Attenuation · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudAttenuationPooled : BrickComponent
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

        public override string ComponentKind => "BkAudAttenuationPooled";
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
            var copy = new BkAudAttenuationPooled();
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
            w.Write("kind", "BkAudAttenuationPooled");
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

    /// <summary>Attenuation · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudAttenuationBatched : BrickComponent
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

        public override string ComponentKind => "BkAudAttenuationBatched";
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
            var copy = new BkAudAttenuationBatched();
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
            w.Write("kind", "BkAudAttenuationBatched");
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

    /// <summary>Attenuation · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudAttenuationCached : BrickComponent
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

        public override string ComponentKind => "BkAudAttenuationCached";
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
            var copy = new BkAudAttenuationCached();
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
            w.Write("kind", "BkAudAttenuationCached");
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

    /// <summary>Attenuation · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudAttenuationStreamed : BrickComponent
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

        public override string ComponentKind => "BkAudAttenuationStreamed";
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
            var copy = new BkAudAttenuationStreamed();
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
            w.Write("kind", "BkAudAttenuationStreamed");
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

    /// <summary>Attenuation · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudAttenuationShared : BrickComponent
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

        public override string ComponentKind => "BkAudAttenuationShared";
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
            var copy = new BkAudAttenuationShared();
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
            w.Write("kind", "BkAudAttenuationShared");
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

    /// <summary>Attenuation · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudAttenuationDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAudAttenuationDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudAttenuationDeterministic();
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudAttenuationDeterministic");
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Attenuation · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudAttenuationIncremental : BrickComponent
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

        public override string ComponentKind => "BkAudAttenuationIncremental";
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
            var copy = new BkAudAttenuationIncremental();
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
            w.Write("kind", "BkAudAttenuationIncremental");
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

    /// <summary>Attenuation · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudAttenuationVerified : BrickComponent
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

        public override string ComponentKind => "BkAudAttenuationVerified";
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
            var copy = new BkAudAttenuationVerified();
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
            w.Write("kind", "BkAudAttenuationVerified");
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

    /// <summary>Stream · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudStreamCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAudStreamCompact";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudStreamCompact();
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudStreamCompact");
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Stream · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudStreamFast : BrickComponent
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

        public override string ComponentKind => "BkAudStreamFast";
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
            var copy = new BkAudStreamFast();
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
            w.Write("kind", "BkAudStreamFast");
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

    /// <summary>Stream · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudStreamPooled : BrickComponent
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

        public override string ComponentKind => "BkAudStreamPooled";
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
            var copy = new BkAudStreamPooled();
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
            w.Write("kind", "BkAudStreamPooled");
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

    /// <summary>Stream · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudStreamBatched : BrickComponent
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

        public override string ComponentKind => "BkAudStreamBatched";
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
            var copy = new BkAudStreamBatched();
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
            w.Write("kind", "BkAudStreamBatched");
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

    /// <summary>Stream · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudStreamCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAudStreamCached";
        public override BrickCost EstimateCost() => new BrickCost(88, 88, 24);

        public override void ResetToDefault()
        {
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudStreamCached();
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudStreamCached");
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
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
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Stream · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudStreamStreamed : BrickComponent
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

        public override string ComponentKind => "BkAudStreamStreamed";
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
            var copy = new BkAudStreamStreamed();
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
            w.Write("kind", "BkAudStreamStreamed");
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

    /// <summary>Stream · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudStreamShared : BrickComponent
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

        public override string ComponentKind => "BkAudStreamShared";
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
            var copy = new BkAudStreamShared();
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
            w.Write("kind", "BkAudStreamShared");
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

    /// <summary>Stream · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudStreamDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAudStreamDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudStreamDeterministic();
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudStreamDeterministic");
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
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
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Stream · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudStreamIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAudStreamIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudStreamIncremental();
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudStreamIncremental");
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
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
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Stream · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudStreamVerified : BrickComponent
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

        public override string ComponentKind => "BkAudStreamVerified";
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
            var copy = new BkAudStreamVerified();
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
            w.Write("kind", "BkAudStreamVerified");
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

    /// <summary>Clip · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudClipCompact : BrickComponent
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

        public override string ComponentKind => "BkAudClipCompact";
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
            var copy = new BkAudClipCompact();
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
            w.Write("kind", "BkAudClipCompact");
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

    /// <summary>Clip · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudClipFast : BrickComponent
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

        public override string ComponentKind => "BkAudClipFast";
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
            var copy = new BkAudClipFast();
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
            w.Write("kind", "BkAudClipFast");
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

    /// <summary>Clip · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudClipPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkAudClipPooled";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudClipPooled();
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudClipPooled");
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Clip · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudClipBatched : BrickComponent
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

        public override string ComponentKind => "BkAudClipBatched";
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
            var copy = new BkAudClipBatched();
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
            w.Write("kind", "BkAudClipBatched");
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

    /// <summary>Clip · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudClipCached : BrickComponent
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

        public override string ComponentKind => "BkAudClipCached";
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
            var copy = new BkAudClipCached();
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
            w.Write("kind", "BkAudClipCached");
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

    /// <summary>Clip · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudClipStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAudClipStreamed";
        public override BrickCost EstimateCost() => new BrickCost(106, 88, 24);

        public override void ResetToDefault()
        {
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudClipStreamed();
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudClipStreamed");
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Clip · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudClipShared : BrickComponent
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

        public override string ComponentKind => "BkAudClipShared";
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
            var copy = new BkAudClipShared();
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
            w.Write("kind", "BkAudClipShared");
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

    /// <summary>Clip · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudClipDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAudClipDeterministic";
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
            var copy = new BkAudClipDeterministic();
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
            w.Write("kind", "BkAudClipDeterministic");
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

    /// <summary>Clip · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudClipIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAudClipIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudClipIncremental();
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudClipIncremental");
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Pan < -1f || Pan > 1f) { reason = "Pan 越界"; return false; }
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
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

    /// <summary>Clip · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudClipVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAudClipVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudClipVerified();
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudClipVerified");
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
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
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Attack.GetHashCode();
            h = h * 31 + (Loop ? 1 : 0);
            h = h * 31 + Pitch.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Gain.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Voice · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudVoiceCompact : BrickComponent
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

        public override string ComponentKind => "BkAudVoiceCompact";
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
            var copy = new BkAudVoiceCompact();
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
            w.Write("kind", "BkAudVoiceCompact");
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

    /// <summary>Voice · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudVoiceFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAudVoiceFast";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 24);

        public override void ResetToDefault()
        {
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudVoiceFast();
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudVoiceFast");
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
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
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Voice · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudVoicePooled : BrickComponent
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

        public override string ComponentKind => "BkAudVoicePooled";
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
            var copy = new BkAudVoicePooled();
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
            w.Write("kind", "BkAudVoicePooled");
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

    /// <summary>Voice · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudVoiceBatched : BrickComponent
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

        public override string ComponentKind => "BkAudVoiceBatched";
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
            var copy = new BkAudVoiceBatched();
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
            w.Write("kind", "BkAudVoiceBatched");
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

    /// <summary>Voice · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudVoiceCached : BrickComponent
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

        public override string ComponentKind => "BkAudVoiceCached";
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
            var copy = new BkAudVoiceCached();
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
            w.Write("kind", "BkAudVoiceCached");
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

    /// <summary>Voice · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudVoiceStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAudVoiceStreamed";
        public override BrickCost EstimateCost() => new BrickCost(106, 88, 24);

        public override void ResetToDefault()
        {
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudVoiceStreamed();
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudVoiceStreamed");
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Voice · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudVoiceShared : BrickComponent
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

        public override string ComponentKind => "BkAudVoiceShared";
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
            var copy = new BkAudVoiceShared();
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
            w.Write("kind", "BkAudVoiceShared");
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

    /// <summary>Voice · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudVoiceDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAudVoiceDeterministic";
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
            var copy = new BkAudVoiceDeterministic();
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
            w.Write("kind", "BkAudVoiceDeterministic");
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

    /// <summary>Voice · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudVoiceIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAudVoiceIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudVoiceIncremental();
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudVoiceIncremental");
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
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
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Voice · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudVoiceVerified : BrickComponent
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

        public override string ComponentKind => "BkAudVoiceVerified";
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
            var copy = new BkAudVoiceVerified();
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
            w.Write("kind", "BkAudVoiceVerified");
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
