// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Rendering
{
    /// <summary>Lod · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenLodCompact : BrickComponent
    {
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkRenLodCompact";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenLodCompact();
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenLodCompact");
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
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

    /// <summary>Lod · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenLodFast : BrickComponent
    {
        /// <summary>脏标记（单位 -，范围 0..0）。</summary>
        public bool Dirty = false;
        /// <summary>质量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkRenLodFast";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenLodFast();
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenLodFast");
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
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

    /// <summary>Lod · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenLodPooled : BrickComponent
    {
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>脏标记（单位 -，范围 0..0）。</summary>
        public bool Dirty = false;
        /// <summary>质量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkRenLodPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenLodPooled();
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenLodPooled");
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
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

    /// <summary>Lod · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenLodBatched : BrickComponent
    {
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>脏标记（单位 -，范围 0..0）。</summary>
        public bool Dirty = false;
        /// <summary>质量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkRenLodBatched";
        public override BrickCost EstimateCost() => new BrickCost(75, 88, 0);

        public override void ResetToDefault()
        {
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenLodBatched();
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenLodBatched");
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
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

    /// <summary>Lod · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenLodCached : BrickComponent
    {
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkRenLodCached";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenLodCached();
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenLodCached");
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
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

    /// <summary>Lod · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenLodStreamed : BrickComponent
    {
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkRenLodStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenLodStreamed();
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenLodStreamed");
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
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

    /// <summary>Lod · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenLodShared : BrickComponent
    {
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkRenLodShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenLodShared();
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenLodShared");
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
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

    /// <summary>Lod · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenLodDeterministic : BrickComponent
    {
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkRenLodDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenLodDeterministic();
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenLodDeterministic");
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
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

    /// <summary>Lod · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenLodIncremental : BrickComponent
    {
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>脏标记（单位 -，范围 0..0）。</summary>
        public bool Dirty = false;
        /// <summary>质量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkRenLodIncremental";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenLodIncremental();
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenLodIncremental");
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Lod · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenLodVerified : BrickComponent
    {
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>脏标记（单位 -，范围 0..0）。</summary>
        public bool Dirty = false;
        /// <summary>质量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkRenLodVerified";
        public override BrickCost EstimateCost() => new BrickCost(119, 80, 24);

        public override void ResetToDefault()
        {
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenLodVerified();
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenLodVerified");
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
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
            h = h * 31 + LodBias.GetHashCode();
            h = h * 31 + (Dirty ? 1 : 0);
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Intensity.GetHashCode();
            h = h * 31 + CpuTicks.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Occlusion · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenOcclusionCompact : BrickComponent
    {
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkRenOcclusionCompact";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenOcclusionCompact();
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenOcclusionCompact");
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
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
    public sealed class BkRenOcclusionFast : BrickComponent
    {
        /// <summary>脏标记（单位 -，范围 0..0）。</summary>
        public bool Dirty = false;
        /// <summary>质量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkRenOcclusionFast";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenOcclusionFast();
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenOcclusionFast");
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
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

    /// <summary>Occlusion · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenOcclusionPooled : BrickComponent
    {
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>脏标记（单位 -，范围 0..0）。</summary>
        public bool Dirty = false;
        /// <summary>质量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkRenOcclusionPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenOcclusionPooled();
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenOcclusionPooled");
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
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
    public sealed class BkRenOcclusionBatched : BrickComponent
    {
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>脏标记（单位 -，范围 0..0）。</summary>
        public bool Dirty = false;
        /// <summary>质量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkRenOcclusionBatched";
        public override BrickCost EstimateCost() => new BrickCost(75, 88, 0);

        public override void ResetToDefault()
        {
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenOcclusionBatched();
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenOcclusionBatched");
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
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
    public sealed class BkRenOcclusionCached : BrickComponent
    {
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkRenOcclusionCached";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenOcclusionCached();
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenOcclusionCached");
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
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

    /// <summary>Occlusion · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenOcclusionStreamed : BrickComponent
    {
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkRenOcclusionStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenOcclusionStreamed();
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenOcclusionStreamed");
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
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
    public sealed class BkRenOcclusionShared : BrickComponent
    {
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkRenOcclusionShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenOcclusionShared();
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenOcclusionShared");
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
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
    public sealed class BkRenOcclusionDeterministic : BrickComponent
    {
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkRenOcclusionDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenOcclusionDeterministic();
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenOcclusionDeterministic");
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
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
    public sealed class BkRenOcclusionIncremental : BrickComponent
    {
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>脏标记（单位 -，范围 0..0）。</summary>
        public bool Dirty = false;
        /// <summary>质量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkRenOcclusionIncremental";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenOcclusionIncremental();
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenOcclusionIncremental");
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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
    public sealed class BkRenOcclusionVerified : BrickComponent
    {
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>脏标记（单位 -，范围 0..0）。</summary>
        public bool Dirty = false;
        /// <summary>质量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkRenOcclusionVerified";
        public override BrickCost EstimateCost() => new BrickCost(119, 80, 24);

        public override void ResetToDefault()
        {
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenOcclusionVerified();
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenOcclusionVerified");
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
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
            h = h * 31 + LodBias.GetHashCode();
            h = h * 31 + (Dirty ? 1 : 0);
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Intensity.GetHashCode();
            h = h * 31 + CpuTicks.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Tessellation · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenTessellationCompact : BrickComponent
    {
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>脏标记（单位 -，范围 0..0）。</summary>
        public bool Dirty = false;
        /// <summary>质量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkRenTessellationCompact";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTessellationCompact();
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTessellationCompact");
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Tessellation · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenTessellationFast : BrickComponent
    {
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkRenTessellationFast";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTessellationFast();
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTessellationFast");
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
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

    /// <summary>Tessellation · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenTessellationPooled : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkRenTessellationPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTessellationPooled();
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTessellationPooled");
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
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

    /// <summary>Tessellation · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenTessellationBatched : BrickComponent
    {
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkRenTessellationBatched";
        public override BrickCost EstimateCost() => new BrickCost(75, 88, 0);

        public override void ResetToDefault()
        {
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTessellationBatched();
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTessellationBatched");
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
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

    /// <summary>Tessellation · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenTessellationCached : BrickComponent
    {
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>脏标记（单位 -，范围 0..0）。</summary>
        public bool Dirty = false;
        /// <summary>质量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkRenTessellationCached";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTessellationCached();
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTessellationCached");
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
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

    /// <summary>Tessellation · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenTessellationStreamed : BrickComponent
    {
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkRenTessellationStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTessellationStreamed();
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTessellationStreamed");
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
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

    /// <summary>Tessellation · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenTessellationShared : BrickComponent
    {
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkRenTessellationShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTessellationShared();
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTessellationShared");
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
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

    /// <summary>Tessellation · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenTessellationDeterministic : BrickComponent
    {
        /// <summary>脏标记（单位 -，范围 0..0）。</summary>
        public bool Dirty = false;
        /// <summary>质量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkRenTessellationDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTessellationDeterministic();
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTessellationDeterministic");
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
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

    /// <summary>Tessellation · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenTessellationIncremental : BrickComponent
    {
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>脏标记（单位 -，范围 0..0）。</summary>
        public bool Dirty = false;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkRenTessellationIncremental";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTessellationIncremental();
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTessellationIncremental");
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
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

    /// <summary>Tessellation · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenTessellationVerified : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkRenTessellationVerified";
        public override BrickCost EstimateCost() => new BrickCost(119, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTessellationVerified();
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTessellationVerified");
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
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
            h = h * 31 + LayerMask.GetHashCode();
            h = h * 31 + Fade.GetHashCode();
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + MaxInstances.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Billboard · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenBillboardCompact : BrickComponent
    {
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkRenBillboardCompact";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenBillboardCompact();
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenBillboardCompact");
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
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

    /// <summary>Billboard · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenBillboardFast : BrickComponent
    {
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkRenBillboardFast";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenBillboardFast();
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenBillboardFast");
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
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

    /// <summary>Billboard · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenBillboardPooled : BrickComponent
    {
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkRenBillboardPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenBillboardPooled();
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenBillboardPooled");
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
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

    /// <summary>Billboard · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenBillboardBatched : BrickComponent
    {
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkRenBillboardBatched";
        public override BrickCost EstimateCost() => new BrickCost(75, 88, 0);

        public override void ResetToDefault()
        {
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenBillboardBatched();
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenBillboardBatched");
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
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

    /// <summary>Billboard · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenBillboardCached : BrickComponent
    {
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkRenBillboardCached";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenBillboardCached();
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenBillboardCached");
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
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

    /// <summary>Billboard · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenBillboardStreamed : BrickComponent
    {
        /// <summary>质量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkRenBillboardStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenBillboardStreamed();
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenBillboardStreamed");
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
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

    /// <summary>Billboard · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenBillboardShared : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkRenBillboardShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenBillboardShared();
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenBillboardShared");
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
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

    /// <summary>Billboard · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenBillboardDeterministic : BrickComponent
    {
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>脏标记（单位 -，范围 0..0）。</summary>
        public bool Dirty = false;
        /// <summary>质量阈值（单位 -，范围 0f..1f）。</summary>
        public float Threshold = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkRenBillboardDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenBillboardDeterministic();
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenBillboardDeterministic");
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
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

    /// <summary>Billboard · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenBillboardIncremental : BrickComponent
    {
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>LOD 偏移（单位 -，范围 -8f..8f）。</summary>
        public float LodBias = 0f;
        /// <summary>脏标记（单位 -，范围 0..0）。</summary>
        public bool Dirty = false;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkRenBillboardIncremental";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenBillboardIncremental();
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenBillboardIncremental");
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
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

    /// <summary>Billboard · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenBillboardVerified : BrickComponent
    {
        /// <summary>登记 CPU 预算（单位 ticks，范围 0..65535）。</summary>
        public int CpuTicks = 32;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>渲染层掩码（单位 -，范围 0..65535）。</summary>
        public int LayerMask = 1;
        /// <summary>淡入淡出（单位 -，范围 0f..1f）。</summary>
        public float Fade = 0.2f;
        /// <summary>影响半径（单位 m，范围 0f..4096f）。</summary>
        public float Radius = 1f;
        /// <summary>批内最大实例数（单位 count，范围 1..1048576）。</summary>
        public int MaxInstances = 1024;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkRenBillboardVerified";
        public override BrickCost EstimateCost() => new BrickCost(119, 80, 24);

        public override void ResetToDefault()
        {
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenBillboardVerified();
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenBillboardVerified");
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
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
            h = h * 31 + CpuTicks.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + LayerMask.GetHashCode();
            h = h * 31 + Fade.GetHashCode();
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + MaxInstances.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
