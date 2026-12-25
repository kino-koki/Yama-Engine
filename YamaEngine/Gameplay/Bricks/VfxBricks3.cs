// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Vfx
{
    /// <summary>Trail · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxTrailCompact : BrickComponent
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

        public override string ComponentKind => "BkVfxTrailCompact";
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
            var copy = new BkVfxTrailCompact();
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
            w.Write("kind", "BkVfxTrailCompact");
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

    /// <summary>Trail · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxTrailFast : BrickComponent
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

        public override string ComponentKind => "BkVfxTrailFast";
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
            var copy = new BkVfxTrailFast();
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
            w.Write("kind", "BkVfxTrailFast");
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

    /// <summary>Trail · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxTrailPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkVfxTrailPooled";
        public override BrickCost EstimateCost() => new BrickCost(87, 80, 0);

        public override void ResetToDefault()
        {
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxTrailPooled();
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxTrailPooled");
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Strength < 0f || Strength > 1e6f) { reason = "Strength 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Trail · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxTrailBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkVfxTrailBatched";
        public override BrickCost EstimateCost() => new BrickCost(77, 88, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            Tag = "";
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxTrailBatched();
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxTrailBatched");
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Trail · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxTrailCached : BrickComponent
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

        public override string ComponentKind => "BkVfxTrailCached";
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
            var copy = new BkVfxTrailCached();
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
            w.Write("kind", "BkVfxTrailCached");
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

    /// <summary>Trail · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxTrailStreamed : BrickComponent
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

        public override string ComponentKind => "BkVfxTrailStreamed";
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
            var copy = new BkVfxTrailStreamed();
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
            w.Write("kind", "BkVfxTrailStreamed");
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

    /// <summary>Trail · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxTrailShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkVfxTrailShared";
        public override BrickCost EstimateCost() => new BrickCost(66, 80, 0);

        public override void ResetToDefault()
        {
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxTrailShared();
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxTrailShared");
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Trail · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxTrailDeterministic : BrickComponent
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

        public override string ComponentKind => "BkVfxTrailDeterministic";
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
            var copy = new BkVfxTrailDeterministic();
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
            w.Write("kind", "BkVfxTrailDeterministic");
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

    /// <summary>Trail · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxTrailIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkVfxTrailIncremental";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxTrailIncremental();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxTrailIncremental");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Trail · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxTrailVerified : BrickComponent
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

        public override string ComponentKind => "BkVfxTrailVerified";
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
            var copy = new BkVfxTrailVerified();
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
            w.Write("kind", "BkVfxTrailVerified");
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

    /// <summary>Glow · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxGlowCompact : BrickComponent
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

        public override string ComponentKind => "BkVfxGlowCompact";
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
            var copy = new BkVfxGlowCompact();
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
            w.Write("kind", "BkVfxGlowCompact");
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

    /// <summary>Glow · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxGlowFast : BrickComponent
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

        public override string ComponentKind => "BkVfxGlowFast";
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
            var copy = new BkVfxGlowFast();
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
            w.Write("kind", "BkVfxGlowFast");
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

    /// <summary>Glow · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxGlowPooled : BrickComponent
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

        public override string ComponentKind => "BkVfxGlowPooled";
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
            var copy = new BkVfxGlowPooled();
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
            w.Write("kind", "BkVfxGlowPooled");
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

    /// <summary>Glow · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxGlowBatched : BrickComponent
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

        public override string ComponentKind => "BkVfxGlowBatched";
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
            var copy = new BkVfxGlowBatched();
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
            w.Write("kind", "BkVfxGlowBatched");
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

    /// <summary>Glow · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxGlowCached : BrickComponent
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

        public override string ComponentKind => "BkVfxGlowCached";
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
            var copy = new BkVfxGlowCached();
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
            w.Write("kind", "BkVfxGlowCached");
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

    /// <summary>Glow · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxGlowStreamed : BrickComponent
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

        public override string ComponentKind => "BkVfxGlowStreamed";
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
            var copy = new BkVfxGlowStreamed();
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
            w.Write("kind", "BkVfxGlowStreamed");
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

    /// <summary>Glow · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxGlowShared : BrickComponent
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

        public override string ComponentKind => "BkVfxGlowShared";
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
            var copy = new BkVfxGlowShared();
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
            w.Write("kind", "BkVfxGlowShared");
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

    /// <summary>Glow · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxGlowDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkVfxGlowDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxGlowDeterministic();
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxGlowDeterministic");
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Glow · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxGlowIncremental : BrickComponent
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

        public override string ComponentKind => "BkVfxGlowIncremental";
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
            var copy = new BkVfxGlowIncremental();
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
            w.Write("kind", "BkVfxGlowIncremental");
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

    /// <summary>Glow · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxGlowVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkVfxGlowVerified";
        public override BrickCost EstimateCost() => new BrickCost(111, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxGlowVerified();
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxGlowVerified");
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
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
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Count.GetHashCode();
            h = h * 31 + Noise.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + (Loop ? 1 : 0);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Shockwave · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxShockwaveCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkVfxShockwaveCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxShockwaveCompact();
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxShockwaveCompact");
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Shockwave · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxShockwaveFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkVfxShockwaveFast";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 24);

        public override void ResetToDefault()
        {
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxShockwaveFast();
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxShockwaveFast");
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Shockwave · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxShockwavePooled : BrickComponent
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

        public override string ComponentKind => "BkVfxShockwavePooled";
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
            var copy = new BkVfxShockwavePooled();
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
            w.Write("kind", "BkVfxShockwavePooled");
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

    /// <summary>Shockwave · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxShockwaveBatched : BrickComponent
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

        public override string ComponentKind => "BkVfxShockwaveBatched";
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
            var copy = new BkVfxShockwaveBatched();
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
            w.Write("kind", "BkVfxShockwaveBatched");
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

    /// <summary>Shockwave · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxShockwaveCached : BrickComponent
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

        public override string ComponentKind => "BkVfxShockwaveCached";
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
            var copy = new BkVfxShockwaveCached();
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
            w.Write("kind", "BkVfxShockwaveCached");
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

    /// <summary>Shockwave · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxShockwaveStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkVfxShockwaveStreamed";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxShockwaveStreamed();
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxShockwaveStreamed");
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Shockwave · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxShockwaveShared : BrickComponent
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

        public override string ComponentKind => "BkVfxShockwaveShared";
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
            var copy = new BkVfxShockwaveShared();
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
            w.Write("kind", "BkVfxShockwaveShared");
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

    /// <summary>Shockwave · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxShockwaveDeterministic : BrickComponent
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

        public override string ComponentKind => "BkVfxShockwaveDeterministic";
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
            var copy = new BkVfxShockwaveDeterministic();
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
            w.Write("kind", "BkVfxShockwaveDeterministic");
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

    /// <summary>Shockwave · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxShockwaveIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkVfxShockwaveIncremental";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxShockwaveIncremental();
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxShockwaveIncremental");
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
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

    /// <summary>Shockwave · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxShockwaveVerified : BrickComponent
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

        public override string ComponentKind => "BkVfxShockwaveVerified";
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
            var copy = new BkVfxShockwaveVerified();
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
            w.Write("kind", "BkVfxShockwaveVerified");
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

    /// <summary>Debris · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxDebrisCompact : BrickComponent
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

        public override string ComponentKind => "BkVfxDebrisCompact";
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
            var copy = new BkVfxDebrisCompact();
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
            w.Write("kind", "BkVfxDebrisCompact");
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

    /// <summary>Debris · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxDebrisFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkVfxDebrisFast";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 24);

        public override void ResetToDefault()
        {
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDebrisFast();
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDebrisFast");
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Debris · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxDebrisPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkVfxDebrisPooled";
        public override BrickCost EstimateCost() => new BrickCost(87, 80, 0);

        public override void ResetToDefault()
        {
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            Priority = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDebrisPooled();
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDebrisPooled");
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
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

    /// <summary>Debris · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxDebrisBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkVfxDebrisBatched";
        public override BrickCost EstimateCost() => new BrickCost(77, 88, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDebrisBatched();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDebrisBatched");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Debris · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxDebrisCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkVfxDebrisCached";
        public override BrickCost EstimateCost() => new BrickCost(96, 88, 24);

        public override void ResetToDefault()
        {
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDebrisCached();
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDebrisCached");
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Debris · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxDebrisStreamed : BrickComponent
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

        public override string ComponentKind => "BkVfxDebrisStreamed";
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
            var copy = new BkVfxDebrisStreamed();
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
            w.Write("kind", "BkVfxDebrisStreamed");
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

    /// <summary>Debris · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxDebrisShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkVfxDebrisShared";
        public override BrickCost EstimateCost() => new BrickCost(66, 80, 0);

        public override void ResetToDefault()
        {
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxDebrisShared();
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxDebrisShared");
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Debris · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxDebrisDeterministic : BrickComponent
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

        public override string ComponentKind => "BkVfxDebrisDeterministic";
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
            var copy = new BkVfxDebrisDeterministic();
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
            w.Write("kind", "BkVfxDebrisDeterministic");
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

    /// <summary>Debris · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxDebrisIncremental : BrickComponent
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

        public override string ComponentKind => "BkVfxDebrisIncremental";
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
            var copy = new BkVfxDebrisIncremental();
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
            w.Write("kind", "BkVfxDebrisIncremental");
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

    /// <summary>Debris · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxDebrisVerified : BrickComponent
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

        public override string ComponentKind => "BkVfxDebrisVerified";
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
            var copy = new BkVfxDebrisVerified();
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
            w.Write("kind", "BkVfxDebrisVerified");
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
