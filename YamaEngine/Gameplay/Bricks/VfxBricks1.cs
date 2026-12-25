// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Vfx
{
    /// <summary>Emitter · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxEmitterCompact : BrickComponent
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

        public override string ComponentKind => "BkVfxEmitterCompact";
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
            var copy = new BkVfxEmitterCompact();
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
            w.Write("kind", "BkVfxEmitterCompact");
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

    /// <summary>Emitter · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxEmitterFast : BrickComponent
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

        public override string ComponentKind => "BkVfxEmitterFast";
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
            var copy = new BkVfxEmitterFast();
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
            w.Write("kind", "BkVfxEmitterFast");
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

    /// <summary>Emitter · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxEmitterPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkVfxEmitterPooled";
        public override BrickCost EstimateCost() => new BrickCost(87, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxEmitterPooled();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxEmitterPooled");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Emitter · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxEmitterBatched : BrickComponent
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

        public override string ComponentKind => "BkVfxEmitterBatched";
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
            var copy = new BkVfxEmitterBatched();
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
            w.Write("kind", "BkVfxEmitterBatched");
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

    /// <summary>Emitter · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxEmitterCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkVfxEmitterCached";
        public override BrickCost EstimateCost() => new BrickCost(96, 88, 24);

        public override void ResetToDefault()
        {
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxEmitterCached();
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxEmitterCached");
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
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

    /// <summary>Emitter · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxEmitterStreamed : BrickComponent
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

        public override string ComponentKind => "BkVfxEmitterStreamed";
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
            var copy = new BkVfxEmitterStreamed();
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
            w.Write("kind", "BkVfxEmitterStreamed");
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

    /// <summary>Emitter · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxEmitterShared : BrickComponent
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

        public override string ComponentKind => "BkVfxEmitterShared";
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
            var copy = new BkVfxEmitterShared();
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
            w.Write("kind", "BkVfxEmitterShared");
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

    /// <summary>Emitter · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxEmitterDeterministic : BrickComponent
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

        public override string ComponentKind => "BkVfxEmitterDeterministic";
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
            var copy = new BkVfxEmitterDeterministic();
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
            w.Write("kind", "BkVfxEmitterDeterministic");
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

    /// <summary>Emitter · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxEmitterIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkVfxEmitterIncremental";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Lifetime = 1f;
            Quality = 2;
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxEmitterIncremental();
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxEmitterIncremental");
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Emitter · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxEmitterVerified : BrickComponent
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

        public override string ComponentKind => "BkVfxEmitterVerified";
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
            var copy = new BkVfxEmitterVerified();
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
            w.Write("kind", "BkVfxEmitterVerified");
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

    /// <summary>Particle · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxParticleCompact : BrickComponent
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

        public override string ComponentKind => "BkVfxParticleCompact";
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
            var copy = new BkVfxParticleCompact();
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
            w.Write("kind", "BkVfxParticleCompact");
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

    /// <summary>Particle · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxParticleFast : BrickComponent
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

        public override string ComponentKind => "BkVfxParticleFast";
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
            var copy = new BkVfxParticleFast();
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
            w.Write("kind", "BkVfxParticleFast");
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

    /// <summary>Particle · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxParticlePooled : BrickComponent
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

        public override string ComponentKind => "BkVfxParticlePooled";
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
            var copy = new BkVfxParticlePooled();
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
            w.Write("kind", "BkVfxParticlePooled");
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

    /// <summary>Particle · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxParticleBatched : BrickComponent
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

        public override string ComponentKind => "BkVfxParticleBatched";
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
            var copy = new BkVfxParticleBatched();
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
            w.Write("kind", "BkVfxParticleBatched");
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

    /// <summary>Particle · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxParticleCached : BrickComponent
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

        public override string ComponentKind => "BkVfxParticleCached";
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
            var copy = new BkVfxParticleCached();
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
            w.Write("kind", "BkVfxParticleCached");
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

    /// <summary>Particle · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxParticleStreamed : BrickComponent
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

        public override string ComponentKind => "BkVfxParticleStreamed";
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
            var copy = new BkVfxParticleStreamed();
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
            w.Write("kind", "BkVfxParticleStreamed");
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

    /// <summary>Particle · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxParticleShared : BrickComponent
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

        public override string ComponentKind => "BkVfxParticleShared";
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
            var copy = new BkVfxParticleShared();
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
            w.Write("kind", "BkVfxParticleShared");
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

    /// <summary>Particle · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxParticleDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkVfxParticleDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxParticleDeterministic();
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxParticleDeterministic");
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Particle · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxParticleIncremental : BrickComponent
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

        public override string ComponentKind => "BkVfxParticleIncremental";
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
            var copy = new BkVfxParticleIncremental();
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
            w.Write("kind", "BkVfxParticleIncremental");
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

    /// <summary>Particle · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxParticleVerified : BrickComponent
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

        public override string ComponentKind => "BkVfxParticleVerified";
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
            var copy = new BkVfxParticleVerified();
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
            w.Write("kind", "BkVfxParticleVerified");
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

    /// <summary>Burst · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxBurstCompact : BrickComponent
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

        public override string ComponentKind => "BkVfxBurstCompact";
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
            var copy = new BkVfxBurstCompact();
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
            w.Write("kind", "BkVfxBurstCompact");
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

    /// <summary>Burst · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxBurstFast : BrickComponent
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

        public override string ComponentKind => "BkVfxBurstFast";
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
            var copy = new BkVfxBurstFast();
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
            w.Write("kind", "BkVfxBurstFast");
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

    /// <summary>Burst · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxBurstPooled : BrickComponent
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

        public override string ComponentKind => "BkVfxBurstPooled";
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
            var copy = new BkVfxBurstPooled();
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
            w.Write("kind", "BkVfxBurstPooled");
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

    /// <summary>Burst · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxBurstBatched : BrickComponent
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

        public override string ComponentKind => "BkVfxBurstBatched";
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
            var copy = new BkVfxBurstBatched();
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
            w.Write("kind", "BkVfxBurstBatched");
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

    /// <summary>Burst · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxBurstCached : BrickComponent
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

        public override string ComponentKind => "BkVfxBurstCached";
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
            var copy = new BkVfxBurstCached();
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
            w.Write("kind", "BkVfxBurstCached");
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

    /// <summary>Burst · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxBurstStreamed : BrickComponent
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

        public override string ComponentKind => "BkVfxBurstStreamed";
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
            var copy = new BkVfxBurstStreamed();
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
            w.Write("kind", "BkVfxBurstStreamed");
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

    /// <summary>Burst · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxBurstShared : BrickComponent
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

        public override string ComponentKind => "BkVfxBurstShared";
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
            var copy = new BkVfxBurstShared();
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
            w.Write("kind", "BkVfxBurstShared");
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

    /// <summary>Burst · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxBurstDeterministic : BrickComponent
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

        public override string ComponentKind => "BkVfxBurstDeterministic";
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
            var copy = new BkVfxBurstDeterministic();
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
            w.Write("kind", "BkVfxBurstDeterministic");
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

    /// <summary>Burst · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxBurstIncremental : BrickComponent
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

        public override string ComponentKind => "BkVfxBurstIncremental";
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
            var copy = new BkVfxBurstIncremental();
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
            w.Write("kind", "BkVfxBurstIncremental");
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

    /// <summary>Burst · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxBurstVerified : BrickComponent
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

        public override string ComponentKind => "BkVfxBurstVerified";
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
            var copy = new BkVfxBurstVerified();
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
            w.Write("kind", "BkVfxBurstVerified");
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

    /// <summary>Attractor · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkVfxAttractorCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkVfxAttractorCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Count = 64;
            Noise = 0.5f;
            Version = 1;
            Radius = 1f;
            Loop = true;
            Rate = 10f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxAttractorCompact();
            copy.Count = Count;
            copy.Noise = Noise;
            copy.Version = Version;
            copy.Radius = Radius;
            copy.Loop = Loop;
            copy.Rate = Rate;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxAttractorCompact");
            w.Write("Count", Count);
            w.Write("Noise", Noise);
            w.Write("Version", Version);
            w.Write("Radius", Radius);
            w.Write("Loop", Loop);
            w.Write("Rate", Rate);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Count = r.ReadInt32("Count", 64);
            Noise = r.ReadSingle("Noise", 0.5f);
            Version = r.ReadInt32("Version", 1);
            Radius = r.ReadSingle("Radius", 1f);
            Loop = r.ReadBool("Loop", true);
            Rate = r.ReadSingle("Rate", 10f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Count < 0 || Count > 1048576) { reason = "Count 越界"; return false; }
            if (Noise < 0f || Noise > 1f) { reason = "Noise 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (Rate < 0f || Rate > 1e6f) { reason = "Rate 越界"; return false; }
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

    /// <summary>Attractor · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkVfxAttractorFast : BrickComponent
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

        public override string ComponentKind => "BkVfxAttractorFast";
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
            var copy = new BkVfxAttractorFast();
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
            w.Write("kind", "BkVfxAttractorFast");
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

    /// <summary>Attractor · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkVfxAttractorPooled : BrickComponent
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

        public override string ComponentKind => "BkVfxAttractorPooled";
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
            var copy = new BkVfxAttractorPooled();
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
            w.Write("kind", "BkVfxAttractorPooled");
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

    /// <summary>Attractor · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkVfxAttractorBatched : BrickComponent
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

        public override string ComponentKind => "BkVfxAttractorBatched";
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
            var copy = new BkVfxAttractorBatched();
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
            w.Write("kind", "BkVfxAttractorBatched");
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

    /// <summary>Attractor · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkVfxAttractorCached : BrickComponent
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

        public override string ComponentKind => "BkVfxAttractorCached";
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
            var copy = new BkVfxAttractorCached();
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
            w.Write("kind", "BkVfxAttractorCached");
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

    /// <summary>Attractor · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkVfxAttractorStreamed : BrickComponent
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

        public override string ComponentKind => "BkVfxAttractorStreamed";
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
            var copy = new BkVfxAttractorStreamed();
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
            w.Write("kind", "BkVfxAttractorStreamed");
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

    /// <summary>Attractor · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkVfxAttractorShared : BrickComponent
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

        public override string ComponentKind => "BkVfxAttractorShared";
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
            var copy = new BkVfxAttractorShared();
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
            w.Write("kind", "BkVfxAttractorShared");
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

    /// <summary>Attractor · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkVfxAttractorDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkVfxAttractorDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(88, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            Quality = 2;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxAttractorDeterministic();
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.Quality = Quality;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxAttractorDeterministic");
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("Quality", Quality);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
            Quality = r.ReadInt32("Quality", 2);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Attractor · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkVfxAttractorIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkVfxAttractorIncremental";
        public override BrickCost EstimateCost() => new BrickCost(85, 80, 24);

        public override void ResetToDefault()
        {
            Rate = 10f;
            Priority = 0;
            Tag = "";
            Strength = 1f;
            Seed = 0;
            Lifetime = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkVfxAttractorIncremental();
            copy.Rate = Rate;
            copy.Priority = Priority;
            copy.Tag = Tag;
            copy.Strength = Strength;
            copy.Seed = Seed;
            copy.Lifetime = Lifetime;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkVfxAttractorIncremental");
            w.Write("Rate", Rate);
            w.Write("Priority", Priority);
            w.Write("Tag", Tag);
            w.Write("Strength", Strength);
            w.Write("Seed", Seed);
            w.Write("Lifetime", Lifetime);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Rate = r.ReadSingle("Rate", 10f);
            Priority = r.ReadInt32("Priority", 0);
            Tag = r.ReadString("Tag", "");
            Strength = r.ReadSingle("Strength", 1f);
            Seed = r.ReadInt32("Seed", 0);
            Lifetime = r.ReadSingle("Lifetime", 1f);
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
            if (Lifetime < 0f || Lifetime > 600f) { reason = "Lifetime 越界"; return false; }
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

    /// <summary>Attractor · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkVfxAttractorVerified : BrickComponent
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

        public override string ComponentKind => "BkVfxAttractorVerified";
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
            var copy = new BkVfxAttractorVerified();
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
            w.Write("kind", "BkVfxAttractorVerified");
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
