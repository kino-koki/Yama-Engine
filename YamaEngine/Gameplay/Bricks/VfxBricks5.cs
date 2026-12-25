// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Vfx
{
    /// <summary>Distortion · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxDistortionCompact : BrickComponent
    {
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkVfxDistortionCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDistortionCompact();
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDistortionCompact");
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Distortion · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxDistortionFast : BrickComponent
    {
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkVfxDistortionFast";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDistortionFast();
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDistortionFast");
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Distortion · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxDistortionPooled : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>力场强度（单位 -，范围 0f..1e6f）。</summary>
        public float Strength = 1f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkVfxDistortionPooled";
        public override BrickCost EstimateCost() => new BrickCost(87, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDistortionPooled();
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDistortionPooled");
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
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

    /// <summary>Distortion · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxDistortionBatched : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>力场强度（单位 -，范围 0f..1e6f）。</summary>
        public float Strength = 1f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkVfxDistortionBatched";
        public override BrickCost EstimateCost() => new BrickCost(77, 88, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDistortionBatched();
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDistortionBatched");
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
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

    /// <summary>Distortion · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxDistortionCached : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>力场强度（单位 -，范围 0f..1e6f）。</summary>
        public float Strength = 1f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkVfxDistortionCached";
        public override BrickCost EstimateCost() => new BrickCost(96, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDistortionCached();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDistortionCached");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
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

    /// <summary>Distortion · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxDistortionStreamed : BrickComponent
    {
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkVfxDistortionStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDistortionStreamed();
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDistortionStreamed");
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Distortion · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxDistortionShared : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>发射率（单位 1/s，范围 0f..1e6f）。</summary>
        public float Rate = 10f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkVfxDistortionShared";
        public override BrickCost EstimateCost() => new BrickCost(66, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDistortionShared();
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDistortionShared");
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Distortion · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxDistortionDeterministic : BrickComponent
    {
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkVfxDistortionDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDistortionDeterministic();
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDistortionDeterministic");
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Distortion · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxDistortionIncremental : BrickComponent
    {
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkVfxDistortionIncremental";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDistortionIncremental();
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDistortionIncremental");
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Distortion · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxDistortionVerified : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>力场强度（单位 -，范围 0f..1e6f）。</summary>
        public float Strength = 1f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkVfxDistortionVerified";
        public override BrickCost EstimateCost() => new BrickCost(111, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDistortionVerified();
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDistortionVerified");
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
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
            h = h * 31 + Strength.GetHashCode();
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Lifetime.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Count.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Light · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxLightCompact : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>力场强度（单位 -，范围 0f..1e6f）。</summary>
        public float Strength = 1f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkVfxLightCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxLightCompact();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxLightCompact");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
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

    /// <summary>Light · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxLightFast : BrickComponent
    {
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>发射率（单位 1/s，范围 0f..1e6f）。</summary>
        public float Rate = 10f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkVfxLightFast";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 24);

        public override void ResetToDefault()
        {
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxLightFast();
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxLightFast");
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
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

    /// <summary>Light · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxLightPooled : BrickComponent
    {
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>发射率（单位 1/s，范围 0f..1e6f）。</summary>
        public float Rate = 10f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>力场强度（单位 -，范围 0f..1e6f）。</summary>
        public float Strength = 1f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkVfxLightPooled";
        public override BrickCost EstimateCost() => new BrickCost(87, 80, 0);

        public override void ResetToDefault()
        {
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxLightPooled();
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxLightPooled");
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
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

    /// <summary>Light · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxLightBatched : BrickComponent
    {
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkVfxLightBatched";
        public override BrickCost EstimateCost() => new BrickCost(77, 88, 0);

        public override void ResetToDefault()
        {
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxLightBatched();
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxLightBatched");
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Light · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxLightCached : BrickComponent
    {
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkVfxLightCached";
        public override BrickCost EstimateCost() => new BrickCost(96, 88, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxLightCached();
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxLightCached");
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Light · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxLightStreamed : BrickComponent
    {
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>发射率（单位 1/s，范围 0f..1e6f）。</summary>
        public float Rate = 10f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkVfxLightStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxLightStreamed();
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxLightStreamed");
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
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

    /// <summary>Light · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxLightShared : BrickComponent
    {
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkVfxLightShared";
        public override BrickCost EstimateCost() => new BrickCost(66, 80, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxLightShared();
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxLightShared");
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Light · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxLightDeterministic : BrickComponent
    {
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>发射率（单位 1/s，范围 0f..1e6f）。</summary>
        public float Rate = 10f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkVfxLightDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxLightDeterministic();
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxLightDeterministic");
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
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

    /// <summary>Light · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxLightIncremental : BrickComponent
    {
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkVfxLightIncremental";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxLightIncremental();
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxLightIncremental");
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Light · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxLightVerified : BrickComponent
    {
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkVfxLightVerified";
        public override BrickCost EstimateCost() => new BrickCost(111, 80, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxLightVerified();
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxLightVerified");
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Lifetime.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Count.GetHashCode();
            h = h * 31 + Noise.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Decal · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxDecalCompact : BrickComponent
    {
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkVfxDecalCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDecalCompact();
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDecalCompact");
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Decal · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxDecalFast : BrickComponent
    {
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>发射率（单位 1/s，范围 0f..1e6f）。</summary>
        public float Rate = 10f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>力场强度（单位 -，范围 0f..1e6f）。</summary>
        public float Strength = 1f;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkVfxDecalFast";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDecalFast();
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDecalFast");
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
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

    /// <summary>Decal · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxDecalPooled : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>力场强度（单位 -，范围 0f..1e6f）。</summary>
        public float Strength = 1f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkVfxDecalPooled";
        public override BrickCost EstimateCost() => new BrickCost(87, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDecalPooled();
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDecalPooled");
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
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

    /// <summary>Decal · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxDecalBatched : BrickComponent
    {
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>发射率（单位 1/s，范围 0f..1e6f）。</summary>
        public float Rate = 10f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkVfxDecalBatched";
        public override BrickCost EstimateCost() => new BrickCost(77, 88, 0);

        public override void ResetToDefault()
        {
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDecalBatched();
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDecalBatched");
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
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

    /// <summary>Decal · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxDecalCached : BrickComponent
    {
        /// <summary>力场强度（单位 -，范围 0f..1e6f）。</summary>
        public float Strength = 1f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkVfxDecalCached";
        public override BrickCost EstimateCost() => new BrickCost(96, 88, 24);

        public override void ResetToDefault()
        {
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDecalCached();
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDecalCached");
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Decal · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxDecalStreamed : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>发射率（单位 1/s，范围 0f..1e6f）。</summary>
        public float Rate = 10f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkVfxDecalStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDecalStreamed();
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDecalStreamed");
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Decal · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxDecalShared : BrickComponent
    {
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>发射率（单位 1/s，范围 0f..1e6f）。</summary>
        public float Rate = 10f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkVfxDecalShared";
        public override BrickCost EstimateCost() => new BrickCost(66, 80, 0);

        public override void ResetToDefault()
        {
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDecalShared();
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDecalShared");
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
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

    /// <summary>Decal · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxDecalDeterministic : BrickComponent
    {
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>发射率（单位 1/s，范围 0f..1e6f）。</summary>
        public float Rate = 10f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>力场强度（单位 -，范围 0f..1e6f）。</summary>
        public float Strength = 1f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkVfxDecalDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDecalDeterministic();
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDecalDeterministic");
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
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

    /// <summary>Decal · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxDecalIncremental : BrickComponent
    {
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkVfxDecalIncremental";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDecalIncremental();
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDecalIncremental");
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Decal · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxDecalVerified : BrickComponent
    {
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>发射率（单位 1/s，范围 0f..1e6f）。</summary>
        public float Rate = 10f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkVfxDecalVerified";
        public override BrickCost EstimateCost() => new BrickCost(111, 80, 24);

        public override void ResetToDefault()
        {
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDecalVerified();
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDecalVerified");
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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
            h = h * 31 + Noise.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + (Loop ? 1 : 0);
            h = h * 31 + Rate.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Field · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxFieldCompact : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>力场强度（单位 -，范围 0f..1e6f）。</summary>
        public float Strength = 1f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkVfxFieldCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxFieldCompact();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxFieldCompact");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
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

    /// <summary>Field · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxFieldFast : BrickComponent
    {
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>力场强度（单位 -，范围 0f..1e6f）。</summary>
        public float Strength = 1f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkVfxFieldFast";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxFieldFast();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxFieldFast");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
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

    /// <summary>Field · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxFieldPooled : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>发射率（单位 1/s，范围 0f..1e6f）。</summary>
        public float Rate = 10f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkVfxFieldPooled";
        public override BrickCost EstimateCost() => new BrickCost(87, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxFieldPooled();
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxFieldPooled");
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Field · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxFieldBatched : BrickComponent
    {
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>发射率（单位 1/s，范围 0f..1e6f）。</summary>
        public float Rate = 10f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkVfxFieldBatched";
        public override BrickCost EstimateCost() => new BrickCost(77, 88, 0);

        public override void ResetToDefault()
        {
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxFieldBatched();
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxFieldBatched");
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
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

    /// <summary>Field · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxFieldCached : BrickComponent
    {
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>发射率（单位 1/s，范围 0f..1e6f）。</summary>
        public float Rate = 10f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkVfxFieldCached";
        public override BrickCost EstimateCost() => new BrickCost(96, 88, 24);

        public override void ResetToDefault()
        {
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxFieldCached();
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxFieldCached");
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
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

    /// <summary>Field · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxFieldStreamed : BrickComponent
    {
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>发射率（单位 1/s，范围 0f..1e6f）。</summary>
        public float Rate = 10f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkVfxFieldStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxFieldStreamed();
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxFieldStreamed");
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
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

    /// <summary>Field · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxFieldShared : BrickComponent
    {
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkVfxFieldShared";
        public override BrickCost EstimateCost() => new BrickCost(66, 80, 0);

        public override void ResetToDefault()
        {
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxFieldShared();
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxFieldShared");
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Field · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxFieldDeterministic : BrickComponent
    {
        /// <summary>力场强度（单位 -，范围 0f..1e6f）。</summary>
        public float Strength = 1f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkVfxFieldDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxFieldDeterministic();
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxFieldDeterministic");
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Field · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxFieldIncremental : BrickComponent
    {
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>循环（单位 -，范围 0..0）。</summary>
        public bool Loop = true;
        /// <summary>发射率（单位 1/s，范围 0f..1e6f）。</summary>
        public float Rate = 10f;
        /// <summary>优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>力场强度（单位 -，范围 0f..1e6f）。</summary>
        public float Strength = 1f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkVfxFieldIncremental";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxFieldIncremental();
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxFieldIncremental");
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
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

    /// <summary>Field · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxFieldVerified : BrickComponent
    {
        /// <summary>力场强度（单位 -，范围 0f..1e6f）。</summary>
        public float Strength = 1f;
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>生命周期（单位 s，范围 0f..600f）。</summary>
        public float Lifetime = 1f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>粒子上限（单位 count，范围 0..1048576）。</summary>
        public int Count = 64;
        /// <summary>噪声幅度（单位 -，范围 0f..1f）。</summary>
        public float Noise = 0.5f;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkVfxFieldVerified";
        public override BrickCost EstimateCost() => new BrickCost(111, 80, 24);

        public override void ResetToDefault()
        {
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxFieldVerified();
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxFieldVerified");
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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
            h = h * 31 + Strength.GetHashCode();
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Lifetime.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Count.GetHashCode();
            h = h * 31 + Noise.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
