// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Vfx
{
    /// <summary>Noise · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxNoiseCompact : BrickComponent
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

        public override string ComponentKind => "BkVfxNoiseCompact";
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
            var copy = new BkVfxNoiseCompact();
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
            w.Write("kind", "BkVfxNoiseCompact");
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

    /// <summary>Noise · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxNoiseFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkVfxNoiseFast";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 24);

        public override void ResetToDefault()
        {
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxNoiseFast();
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxNoiseFast");
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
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

    /// <summary>Noise · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxNoisePooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkVfxNoisePooled";
        public override BrickCost EstimateCost() => new BrickCost(87, 80, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxNoisePooled();
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxNoisePooled");
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Noise · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxNoiseBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkVfxNoiseBatched";
        public override BrickCost EstimateCost() => new BrickCost(77, 88, 0);

        public override void ResetToDefault()
        {
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxNoiseBatched();
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxNoiseBatched");
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Noise · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxNoiseCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkVfxNoiseCached";
        public override BrickCost EstimateCost() => new BrickCost(96, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxNoiseCached();
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxNoiseCached");
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Noise · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxNoiseStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkVfxNoiseStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxNoiseStreamed();
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxNoiseStreamed");
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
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

    /// <summary>Noise · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxNoiseShared : BrickComponent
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

        public override string ComponentKind => "BkVfxNoiseShared";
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
            var copy = new BkVfxNoiseShared();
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
            w.Write("kind", "BkVfxNoiseShared");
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

    /// <summary>Noise · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxNoiseDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkVfxNoiseDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxNoiseDeterministic();
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxNoiseDeterministic");
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Noise · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxNoiseIncremental : BrickComponent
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

        public override string ComponentKind => "BkVfxNoiseIncremental";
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
            var copy = new BkVfxNoiseIncremental();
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
            w.Write("kind", "BkVfxNoiseIncremental");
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

    /// <summary>Noise · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxNoiseVerified : BrickComponent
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

        public override string ComponentKind => "BkVfxNoiseVerified";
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
            var copy = new BkVfxNoiseVerified();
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
            w.Write("kind", "BkVfxNoiseVerified");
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

    /// <summary>Force · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxForceCompact : BrickComponent
    {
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
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkVfxForceCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxForceCompact();
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxForceCompact");
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Force · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxForceFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkVfxForceFast";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxForceFast();
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxForceFast");
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Force · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxForcePooled : BrickComponent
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

        public override string ComponentKind => "BkVfxForcePooled";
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
            var copy = new BkVfxForcePooled();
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
            w.Write("kind", "BkVfxForcePooled");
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

    /// <summary>Force · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxForceBatched : BrickComponent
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

        public override string ComponentKind => "BkVfxForceBatched";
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
            var copy = new BkVfxForceBatched();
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
            w.Write("kind", "BkVfxForceBatched");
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

    /// <summary>Force · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxForceCached : BrickComponent
    {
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
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkVfxForceCached";
        public override BrickCost EstimateCost() => new BrickCost(96, 88, 24);

        public override void ResetToDefault()
        {
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxForceCached();
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxForceCached");
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Force · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxForceStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkVfxForceStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxForceStreamed();
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxForceStreamed");
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Force · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxForceShared : BrickComponent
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

        public override string ComponentKind => "BkVfxForceShared";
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
            var copy = new BkVfxForceShared();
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
            w.Write("kind", "BkVfxForceShared");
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

    /// <summary>Force · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxForceDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkVfxForceDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxForceDeterministic();
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxForceDeterministic");
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Force · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxForceIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkVfxForceIncremental";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxForceIncremental();
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxForceIncremental");
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Force · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxForceVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkVfxForceVerified";
        public override BrickCost EstimateCost() => new BrickCost(111, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxForceVerified();
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxForceVerified");
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + (Loop ? 1 : 0);
            h = h * 31 + Rate.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>ribbon · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxribbonCompact : BrickComponent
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

        public override string ComponentKind => "BkVfxribbonCompact";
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
            var copy = new BkVfxribbonCompact();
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
            w.Write("kind", "BkVfxribbonCompact");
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

    /// <summary>ribbon · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxribbonFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkVfxribbonFast";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxribbonFast();
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxribbonFast");
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>ribbon · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxribbonPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkVfxribbonPooled";
        public override BrickCost EstimateCost() => new BrickCost(87, 80, 0);

        public override void ResetToDefault()
        {
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxribbonPooled();
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxribbonPooled");
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>ribbon · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxribbonBatched : BrickComponent
    {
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
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkVfxribbonBatched";
        public override BrickCost EstimateCost() => new BrickCost(77, 88, 0);

        public override void ResetToDefault()
        {
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxribbonBatched();
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxribbonBatched");
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>ribbon · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxribbonCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkVfxribbonCached";
        public override BrickCost EstimateCost() => new BrickCost(96, 88, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxribbonCached();
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxribbonCached");
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>ribbon · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxribbonStreamed : BrickComponent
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

        public override string ComponentKind => "BkVfxribbonStreamed";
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
            var copy = new BkVfxribbonStreamed();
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
            w.Write("kind", "BkVfxribbonStreamed");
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

    /// <summary>ribbon · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxribbonShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkVfxribbonShared";
        public override BrickCost EstimateCost() => new BrickCost(66, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxribbonShared();
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxribbonShared");
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>ribbon · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxribbonDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkVfxribbonDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxribbonDeterministic();
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxribbonDeterministic");
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>ribbon · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxribbonIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkVfxribbonIncremental";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxribbonIncremental();
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxribbonIncremental");
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>ribbon · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxribbonVerified : BrickComponent
    {
        /// <summary>发射率（单位 1/s，范围 0f..1e6f）。</summary>
        public float Rate = 10f;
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkVfxribbonVerified";
        public override BrickCost EstimateCost() => new BrickCost(111, 80, 24);

        public override void ResetToDefault()
        {
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxribbonVerified();
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxribbonVerified");
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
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
            h = h * 31 + Rate.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Strength.GetHashCode();
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Lifetime.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Ribbon · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxRibbonCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkVfxRibbonCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxRibbonCompact();
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxRibbonCompact");
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Ribbon · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxRibbonFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkVfxRibbonFast";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxRibbonFast();
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxRibbonFast");
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Ribbon · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxRibbonPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkVfxRibbonPooled";
        public override BrickCost EstimateCost() => new BrickCost(87, 80, 0);

        public override void ResetToDefault()
        {
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxRibbonPooled();
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxRibbonPooled");
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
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

    /// <summary>Ribbon · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxRibbonBatched : BrickComponent
    {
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
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkVfxRibbonBatched";
        public override BrickCost EstimateCost() => new BrickCost(77, 88, 0);

        public override void ResetToDefault()
        {
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxRibbonBatched();
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxRibbonBatched");
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Ribbon · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxRibbonCached : BrickComponent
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

        public override string ComponentKind => "BkVfxRibbonCached";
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
            var copy = new BkVfxRibbonCached();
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
            w.Write("kind", "BkVfxRibbonCached");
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

    /// <summary>Ribbon · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxRibbonStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkVfxRibbonStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxRibbonStreamed();
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxRibbonStreamed");
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Ribbon · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxRibbonShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkVfxRibbonShared";
        public override BrickCost EstimateCost() => new BrickCost(66, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxRibbonShared();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxRibbonShared");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Ribbon · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxRibbonDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkVfxRibbonDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxRibbonDeterministic();
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxRibbonDeterministic");
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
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

    /// <summary>Ribbon · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxRibbonIncremental : BrickComponent
    {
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
        /// <summary>随机种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkVfxRibbonIncremental";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxRibbonIncremental();
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxRibbonIncremental");
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Ribbon · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxRibbonVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkVfxRibbonVerified";
        public override BrickCost EstimateCost() => new BrickCost(111, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxRibbonVerified();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxRibbonVerified");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Strength.GetHashCode();
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Lifetime.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
