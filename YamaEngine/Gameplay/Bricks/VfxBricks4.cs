// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Vfx
{
    /// <summary>Splash · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxSplashCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkVfxSplashCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxSplashCompact();
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxSplashCompact");
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Splash · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxSplashFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkVfxSplashFast";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 24);

        public override void ResetToDefault()
        {
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxSplashFast();
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxSplashFast");
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Splash · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxSplashPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkVfxSplashPooled";
        public override BrickCost EstimateCost() => new BrickCost(87, 80, 0);

        public override void ResetToDefault()
        {
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxSplashPooled();
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxSplashPooled");
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Splash · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxSplashBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkVfxSplashBatched";
        public override BrickCost EstimateCost() => new BrickCost(77, 88, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxSplashBatched();
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxSplashBatched");
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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

    /// <summary>Splash · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxSplashCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkVfxSplashCached";
        public override BrickCost EstimateCost() => new BrickCost(96, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxSplashCached();
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxSplashCached");
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Splash · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxSplashStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkVfxSplashStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxSplashStreamed();
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxSplashStreamed");
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Splash · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxSplashShared : BrickComponent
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

        public override string ComponentKind => "BkVfxSplashShared";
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
            var copy = new BkVfxSplashShared();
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
            w.Write("kind", "BkVfxSplashShared");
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

    /// <summary>Splash · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxSplashDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkVfxSplashDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxSplashDeterministic();
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxSplashDeterministic");
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Splash · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxSplashIncremental : BrickComponent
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

        public override string ComponentKind => "BkVfxSplashIncremental";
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
            var copy = new BkVfxSplashIncremental();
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
            w.Write("kind", "BkVfxSplashIncremental");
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

    /// <summary>Splash · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxSplashVerified : BrickComponent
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

        public override string ComponentKind => "BkVfxSplashVerified";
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
            var copy = new BkVfxSplashVerified();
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
            w.Write("kind", "BkVfxSplashVerified");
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

    /// <summary>Smoke · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxSmokeCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkVfxSmokeCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxSmokeCompact();
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxSmokeCompact");
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Smoke · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxSmokeFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkVfxSmokeFast";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxSmokeFast();
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxSmokeFast");
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Smoke · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxSmokePooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkVfxSmokePooled";
        public override BrickCost EstimateCost() => new BrickCost(87, 80, 0);

        public override void ResetToDefault()
        {
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxSmokePooled();
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxSmokePooled");
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Smoke · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxSmokeBatched : BrickComponent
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

        public override string ComponentKind => "BkVfxSmokeBatched";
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
            var copy = new BkVfxSmokeBatched();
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
            w.Write("kind", "BkVfxSmokeBatched");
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

    /// <summary>Smoke · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxSmokeCached : BrickComponent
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

        public override string ComponentKind => "BkVfxSmokeCached";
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
            var copy = new BkVfxSmokeCached();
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
            w.Write("kind", "BkVfxSmokeCached");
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

    /// <summary>Smoke · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxSmokeStreamed : BrickComponent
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

        public override string ComponentKind => "BkVfxSmokeStreamed";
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
            var copy = new BkVfxSmokeStreamed();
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
            w.Write("kind", "BkVfxSmokeStreamed");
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

    /// <summary>Smoke · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxSmokeShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkVfxSmokeShared";
        public override BrickCost EstimateCost() => new BrickCost(66, 80, 0);

        public override void ResetToDefault()
        {
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxSmokeShared();
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxSmokeShared");
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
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

    /// <summary>Smoke · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxSmokeDeterministic : BrickComponent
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

        public override string ComponentKind => "BkVfxSmokeDeterministic";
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
            var copy = new BkVfxSmokeDeterministic();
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
            w.Write("kind", "BkVfxSmokeDeterministic");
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

    /// <summary>Smoke · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxSmokeIncremental : BrickComponent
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

        public override string ComponentKind => "BkVfxSmokeIncremental";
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
            var copy = new BkVfxSmokeIncremental();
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
            w.Write("kind", "BkVfxSmokeIncremental");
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

    /// <summary>Smoke · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxSmokeVerified : BrickComponent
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

        public override string ComponentKind => "BkVfxSmokeVerified";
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
            var copy = new BkVfxSmokeVerified();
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
            w.Write("kind", "BkVfxSmokeVerified");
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

    /// <summary>Spark · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxSparkCompact : BrickComponent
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

        public override string ComponentKind => "BkVfxSparkCompact";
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
            var copy = new BkVfxSparkCompact();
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
            w.Write("kind", "BkVfxSparkCompact");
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

    /// <summary>Spark · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxSparkFast : BrickComponent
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

        public override string ComponentKind => "BkVfxSparkFast";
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
            var copy = new BkVfxSparkFast();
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
            w.Write("kind", "BkVfxSparkFast");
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

    /// <summary>Spark · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxSparkPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkVfxSparkPooled";
        public override BrickCost EstimateCost() => new BrickCost(87, 80, 0);

        public override void ResetToDefault()
        {
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxSparkPooled();
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxSparkPooled");
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Spark · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxSparkBatched : BrickComponent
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

        public override string ComponentKind => "BkVfxSparkBatched";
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
            var copy = new BkVfxSparkBatched();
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
            w.Write("kind", "BkVfxSparkBatched");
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

    /// <summary>Spark · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxSparkCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkVfxSparkCached";
        public override BrickCost EstimateCost() => new BrickCost(96, 88, 24);

        public override void ResetToDefault()
        {
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxSparkCached();
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxSparkCached");
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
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
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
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

    /// <summary>Spark · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxSparkStreamed : BrickComponent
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

        public override string ComponentKind => "BkVfxSparkStreamed";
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
            var copy = new BkVfxSparkStreamed();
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
            w.Write("kind", "BkVfxSparkStreamed");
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

    /// <summary>Spark · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxSparkShared : BrickComponent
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

        public override string ComponentKind => "BkVfxSparkShared";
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
            var copy = new BkVfxSparkShared();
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
            w.Write("kind", "BkVfxSparkShared");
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

    /// <summary>Spark · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxSparkDeterministic : BrickComponent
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

        public override string ComponentKind => "BkVfxSparkDeterministic";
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
            var copy = new BkVfxSparkDeterministic();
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
            w.Write("kind", "BkVfxSparkDeterministic");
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

    /// <summary>Spark · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxSparkIncremental : BrickComponent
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

        public override string ComponentKind => "BkVfxSparkIncremental";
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
            var copy = new BkVfxSparkIncremental();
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
            w.Write("kind", "BkVfxSparkIncremental");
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

    /// <summary>Spark · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxSparkVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkVfxSparkVerified";
        public override BrickCost EstimateCost() => new BrickCost(111, 80, 24);

        public override void ResetToDefault()
        {
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxSparkVerified();
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxSparkVerified");
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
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
            h = h * 31 + Rate.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Strength.GetHashCode();
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Dissolve · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxDissolveCompact : BrickComponent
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

        public override string ComponentKind => "BkVfxDissolveCompact";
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
            var copy = new BkVfxDissolveCompact();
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
            w.Write("kind", "BkVfxDissolveCompact");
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

    /// <summary>Dissolve · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxDissolveFast : BrickComponent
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

        public override string ComponentKind => "BkVfxDissolveFast";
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
            var copy = new BkVfxDissolveFast();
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
            w.Write("kind", "BkVfxDissolveFast");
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

    /// <summary>Dissolve · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxDissolvePooled : BrickComponent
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

        public override string ComponentKind => "BkVfxDissolvePooled";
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
            var copy = new BkVfxDissolvePooled();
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
            w.Write("kind", "BkVfxDissolvePooled");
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

    /// <summary>Dissolve · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxDissolveBatched : BrickComponent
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

        public override string ComponentKind => "BkVfxDissolveBatched";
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
            var copy = new BkVfxDissolveBatched();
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
            w.Write("kind", "BkVfxDissolveBatched");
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

    /// <summary>Dissolve · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxDissolveCached : BrickComponent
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

        public override string ComponentKind => "BkVfxDissolveCached";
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
            var copy = new BkVfxDissolveCached();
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
            w.Write("kind", "BkVfxDissolveCached");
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

    /// <summary>Dissolve · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxDissolveStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkVfxDissolveStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDissolveStreamed();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDissolveStreamed");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Dissolve · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxDissolveShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkVfxDissolveShared";
        public override BrickCost EstimateCost() => new BrickCost(66, 80, 0);

        public override void ResetToDefault()
        {
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDissolveShared();
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDissolveShared");
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Dissolve · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxDissolveDeterministic : BrickComponent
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

        public override string ComponentKind => "BkVfxDissolveDeterministic";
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
            var copy = new BkVfxDissolveDeterministic();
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
            w.Write("kind", "BkVfxDissolveDeterministic");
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

    /// <summary>Dissolve · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxDissolveIncremental : BrickComponent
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

        public override string ComponentKind => "BkVfxDissolveIncremental";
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
            var copy = new BkVfxDissolveIncremental();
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
            w.Write("kind", "BkVfxDissolveIncremental");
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

    /// <summary>Dissolve · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxDissolveVerified : BrickComponent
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

        public override string ComponentKind => "BkVfxDissolveVerified";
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
            var copy = new BkVfxDissolveVerified();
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
            w.Write("kind", "BkVfxDissolveVerified");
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

}
