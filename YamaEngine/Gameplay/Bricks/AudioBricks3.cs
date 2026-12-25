// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Audio
{
    /// <summary>Limiter · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudLimiterCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAudLimiterCompact";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudLimiterCompact();
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudLimiterCompact");
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Limiter · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudLimiterFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkAudLimiterFast";
        public override BrickCost EstimateCost() => new BrickCost(63, 80, 24);

        public override void ResetToDefault()
        {
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudLimiterFast();
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudLimiterFast");
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Limiter · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudLimiterPooled : BrickComponent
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

        public override string ComponentKind => "BkAudLimiterPooled";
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
            var copy = new BkAudLimiterPooled();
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
            w.Write("kind", "BkAudLimiterPooled");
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

    /// <summary>Limiter · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudLimiterBatched : BrickComponent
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

        public override string ComponentKind => "BkAudLimiterBatched";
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
            var copy = new BkAudLimiterBatched();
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
            w.Write("kind", "BkAudLimiterBatched");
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

    /// <summary>Limiter · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudLimiterCached : BrickComponent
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

        public override string ComponentKind => "BkAudLimiterCached";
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
            var copy = new BkAudLimiterCached();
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
            w.Write("kind", "BkAudLimiterCached");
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

    /// <summary>Limiter · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudLimiterStreamed : BrickComponent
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

        public override string ComponentKind => "BkAudLimiterStreamed";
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
            var copy = new BkAudLimiterStreamed();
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
            w.Write("kind", "BkAudLimiterStreamed");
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

    /// <summary>Limiter · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudLimiterShared : BrickComponent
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

        public override string ComponentKind => "BkAudLimiterShared";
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
            var copy = new BkAudLimiterShared();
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
            w.Write("kind", "BkAudLimiterShared");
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

    /// <summary>Limiter · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudLimiterDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAudLimiterDeterministic";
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
            var copy = new BkAudLimiterDeterministic();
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
            w.Write("kind", "BkAudLimiterDeterministic");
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

    /// <summary>Limiter · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudLimiterIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAudLimiterIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudLimiterIncremental();
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudLimiterIncremental");
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Limiter · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudLimiterVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkAudLimiterVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudLimiterVerified();
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudLimiterVerified");
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Gain.GetHashCode();
            h = h * 31 + Release.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Pan.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Spatial · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudSpatialCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAudSpatialCompact";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudSpatialCompact();
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudSpatialCompact");
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Spatial · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudSpatialFast : BrickComponent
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

        public override string ComponentKind => "BkAudSpatialFast";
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
            var copy = new BkAudSpatialFast();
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
            w.Write("kind", "BkAudSpatialFast");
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

    /// <summary>Spatial · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudSpatialPooled : BrickComponent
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

        public override string ComponentKind => "BkAudSpatialPooled";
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
            var copy = new BkAudSpatialPooled();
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
            w.Write("kind", "BkAudSpatialPooled");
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

    /// <summary>Spatial · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudSpatialBatched : BrickComponent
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

        public override string ComponentKind => "BkAudSpatialBatched";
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
            var copy = new BkAudSpatialBatched();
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
            w.Write("kind", "BkAudSpatialBatched");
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

    /// <summary>Spatial · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudSpatialCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAudSpatialCached";
        public override BrickCost EstimateCost() => new BrickCost(88, 88, 24);

        public override void ResetToDefault()
        {
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudSpatialCached();
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudSpatialCached");
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Spatial · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudSpatialStreamed : BrickComponent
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

        public override string ComponentKind => "BkAudSpatialStreamed";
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
            var copy = new BkAudSpatialStreamed();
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
            w.Write("kind", "BkAudSpatialStreamed");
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

    /// <summary>Spatial · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudSpatialShared : BrickComponent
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

        public override string ComponentKind => "BkAudSpatialShared";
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
            var copy = new BkAudSpatialShared();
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
            w.Write("kind", "BkAudSpatialShared");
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

    /// <summary>Spatial · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudSpatialDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAudSpatialDeterministic";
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
            var copy = new BkAudSpatialDeterministic();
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
            w.Write("kind", "BkAudSpatialDeterministic");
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

    /// <summary>Spatial · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudSpatialIncremental : BrickComponent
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

        public override string ComponentKind => "BkAudSpatialIncremental";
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
            var copy = new BkAudSpatialIncremental();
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
            w.Write("kind", "BkAudSpatialIncremental");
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

    /// <summary>Spatial · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudSpatialVerified : BrickComponent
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

        public override string ComponentKind => "BkAudSpatialVerified";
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
            var copy = new BkAudSpatialVerified();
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
            w.Write("kind", "BkAudSpatialVerified");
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

    /// <summary>Occlusion · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudOcclusionCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAudOcclusionCompact";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudOcclusionCompact();
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudOcclusionCompact");
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Occlusion · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudOcclusionFast : BrickComponent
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

        public override string ComponentKind => "BkAudOcclusionFast";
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
            var copy = new BkAudOcclusionFast();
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
            w.Write("kind", "BkAudOcclusionFast");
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

    /// <summary>Occlusion · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudOcclusionPooled : BrickComponent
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

        public override string ComponentKind => "BkAudOcclusionPooled";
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
            var copy = new BkAudOcclusionPooled();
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
            w.Write("kind", "BkAudOcclusionPooled");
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

    /// <summary>Occlusion · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudOcclusionBatched : BrickComponent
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

        public override string ComponentKind => "BkAudOcclusionBatched";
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
            var copy = new BkAudOcclusionBatched();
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
            w.Write("kind", "BkAudOcclusionBatched");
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

    /// <summary>Occlusion · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudOcclusionCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkAudOcclusionCached";
        public override BrickCost EstimateCost() => new BrickCost(88, 88, 24);

        public override void ResetToDefault()
        {
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudOcclusionCached();
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudOcclusionCached");
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Occlusion · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudOcclusionStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkAudOcclusionStreamed";
        public override BrickCost EstimateCost() => new BrickCost(106, 88, 24);

        public override void ResetToDefault()
        {
            Release = 0.1f;
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudOcclusionStreamed();
            copy.Release = Release;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudOcclusionStreamed");
            w.Write("Release", Release);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Release = r.ReadSingle("Release", 0.1f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Occlusion · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudOcclusionShared : BrickComponent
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

        public override string ComponentKind => "BkAudOcclusionShared";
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
            var copy = new BkAudOcclusionShared();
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
            w.Write("kind", "BkAudOcclusionShared");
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

    /// <summary>Occlusion · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudOcclusionDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkAudOcclusionDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudOcclusionDeterministic();
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudOcclusionDeterministic");
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Occlusion · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudOcclusionIncremental : BrickComponent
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

        public override string ComponentKind => "BkAudOcclusionIncremental";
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
            var copy = new BkAudOcclusionIncremental();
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
            w.Write("kind", "BkAudOcclusionIncremental");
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

    /// <summary>Occlusion · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudOcclusionVerified : BrickComponent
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

        public override string ComponentKind => "BkAudOcclusionVerified";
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
            var copy = new BkAudOcclusionVerified();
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
            w.Write("kind", "BkAudOcclusionVerified");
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

    /// <summary>Doppler · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkAudDopplerCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkAudDopplerCompact";
        public override BrickCost EstimateCost() => new BrickCost(80, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudDopplerCompact();
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudDopplerCompact");
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Doppler · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkAudDopplerFast : BrickComponent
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

        public override string ComponentKind => "BkAudDopplerFast";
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
            var copy = new BkAudDopplerFast();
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
            w.Write("kind", "BkAudDopplerFast");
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

    /// <summary>Doppler · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkAudDopplerPooled : BrickComponent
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

        public override string ComponentKind => "BkAudDopplerPooled";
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
            var copy = new BkAudDopplerPooled();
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
            w.Write("kind", "BkAudDopplerPooled");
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

    /// <summary>Doppler · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkAudDopplerBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkAudDopplerBatched";
        public override BrickCost EstimateCost() => new BrickCost(65, 88, 0);

        public override void ResetToDefault()
        {
            Radius = 10f;
            Quality = 2;
            Pan = 0f;
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudDopplerBatched();
            copy.Radius = Radius;
            copy.Quality = Quality;
            copy.Pan = Pan;
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudDopplerBatched");
            w.Write("Radius", Radius);
            w.Write("Quality", Quality);
            w.Write("Pan", Pan);
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 10f);
            Quality = r.ReadInt32("Quality", 2);
            Pan = r.ReadSingle("Pan", 0f);
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Doppler · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkAudDopplerCached : BrickComponent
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

        public override string ComponentKind => "BkAudDopplerCached";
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
            var copy = new BkAudDopplerCached();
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
            w.Write("kind", "BkAudDopplerCached");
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

    /// <summary>Doppler · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkAudDopplerStreamed : BrickComponent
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

        public override string ComponentKind => "BkAudDopplerStreamed";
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
            var copy = new BkAudDopplerStreamed();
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
            w.Write("kind", "BkAudDopplerStreamed");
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

    /// <summary>Doppler · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkAudDopplerShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkAudDopplerShared";
        public override BrickCost EstimateCost() => new BrickCost(67, 80, 0);

        public override void ResetToDefault()
        {
            Voices = 16;
            Tag = "";
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudDopplerShared();
            copy.Voices = Voices;
            copy.Tag = Tag;
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudDopplerShared");
            w.Write("Voices", Voices);
            w.Write("Tag", Tag);
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Voices = r.ReadInt32("Voices", 16);
            Tag = r.ReadString("Tag", "");
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Voices < 1 || Voices > 1024) { reason = "Voices 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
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

    /// <summary>Doppler · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkAudDopplerDeterministic : BrickComponent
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

        public override string ComponentKind => "BkAudDopplerDeterministic";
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
            var copy = new BkAudDopplerDeterministic();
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
            w.Write("kind", "BkAudDopplerDeterministic");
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

    /// <summary>Doppler · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkAudDopplerIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkAudDopplerIncremental";
        public override BrickCost EstimateCost() => new BrickCost(79, 80, 24);

        public override void ResetToDefault()
        {
            Attack = 0.01f;
            Loop = false;
            Pitch = 1f;
            Priority = 0;
            Gain = 1f;
            Release = 0.1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkAudDopplerIncremental();
            copy.Attack = Attack;
            copy.Loop = Loop;
            copy.Pitch = Pitch;
            copy.Priority = Priority;
            copy.Gain = Gain;
            copy.Release = Release;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkAudDopplerIncremental");
            w.Write("Attack", Attack);
            w.Write("Loop", Loop);
            w.Write("Pitch", Pitch);
            w.Write("Priority", Priority);
            w.Write("Gain", Gain);
            w.Write("Release", Release);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Attack = r.ReadSingle("Attack", 0.01f);
            Loop = r.ReadBool("Loop", false);
            Pitch = r.ReadSingle("Pitch", 1f);
            Priority = r.ReadInt32("Priority", 0);
            Gain = r.ReadSingle("Gain", 1f);
            Release = r.ReadSingle("Release", 0.1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Attack < 0f || Attack > 10f) { reason = "Attack 越界"; return false; }
            if (Pitch < 0.1f || Pitch > 4f) { reason = "Pitch 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Gain < 0f || Gain > 8f) { reason = "Gain 越界"; return false; }
            if (Release < 0f || Release > 10f) { reason = "Release 越界"; return false; }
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

    /// <summary>Doppler · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkAudDopplerVerified : BrickComponent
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

        public override string ComponentKind => "BkAudDopplerVerified";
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
            var copy = new BkAudDopplerVerified();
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
            w.Write("kind", "BkAudDopplerVerified");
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

}
