// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Rendering
{
    /// <summary>Culling · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenCullingCompact : BrickComponent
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

        public override string ComponentKind => "BkRenCullingCompact";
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
            var copy = new BkRenCullingCompact();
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
            w.Write("kind", "BkRenCullingCompact");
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

    /// <summary>Culling · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenCullingFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkRenCullingFast";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenCullingFast();
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenCullingFast");
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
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
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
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

    /// <summary>Culling · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenCullingPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkRenCullingPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenCullingPooled();
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenCullingPooled");
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Culling · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenCullingBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkRenCullingBatched";
        public override BrickCost EstimateCost() => new BrickCost(75, 88, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenCullingBatched();
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenCullingBatched");
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Culling · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenCullingCached : BrickComponent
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

        public override string ComponentKind => "BkRenCullingCached";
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
            var copy = new BkRenCullingCached();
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
            w.Write("kind", "BkRenCullingCached");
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

    /// <summary>Culling · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenCullingStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkRenCullingStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenCullingStreamed();
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenCullingStreamed");
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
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

    /// <summary>Culling · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenCullingShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkRenCullingShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenCullingShared();
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenCullingShared");
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Culling · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenCullingDeterministic : BrickComponent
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

        public override string ComponentKind => "BkRenCullingDeterministic";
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
            var copy = new BkRenCullingDeterministic();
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
            w.Write("kind", "BkRenCullingDeterministic");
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

    /// <summary>Culling · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenCullingIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkRenCullingIncremental";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenCullingIncremental();
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenCullingIncremental");
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Culling · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenCullingVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkRenCullingVerified";
        public override BrickCost EstimateCost() => new BrickCost(119, 80, 24);

        public override void ResetToDefault()
        {
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenCullingVerified();
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenCullingVerified");
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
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
            h = h * 31 + (Dirty ? 1 : 0);
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Intensity.GetHashCode();
            h = h * 31 + CpuTicks.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Lightmap · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenLightmapCompact : BrickComponent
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

        public override string ComponentKind => "BkRenLightmapCompact";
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
            var copy = new BkRenLightmapCompact();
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
            w.Write("kind", "BkRenLightmapCompact");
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

    /// <summary>Lightmap · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenLightmapFast : BrickComponent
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

        public override string ComponentKind => "BkRenLightmapFast";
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
            var copy = new BkRenLightmapFast();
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
            w.Write("kind", "BkRenLightmapFast");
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

    /// <summary>Lightmap · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenLightmapPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkRenLightmapPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenLightmapPooled();
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenLightmapPooled");
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Lightmap · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenLightmapBatched : BrickComponent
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

        public override string ComponentKind => "BkRenLightmapBatched";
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
            var copy = new BkRenLightmapBatched();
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
            w.Write("kind", "BkRenLightmapBatched");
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

    /// <summary>Lightmap · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenLightmapCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkRenLightmapCached";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenLightmapCached();
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenLightmapCached");
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Lightmap · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenLightmapStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkRenLightmapStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenLightmapStreamed();
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenLightmapStreamed");
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Lightmap · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenLightmapShared : BrickComponent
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

        public override string ComponentKind => "BkRenLightmapShared";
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
            var copy = new BkRenLightmapShared();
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
            w.Write("kind", "BkRenLightmapShared");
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

    /// <summary>Lightmap · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenLightmapDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkRenLightmapDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenLightmapDeterministic();
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenLightmapDeterministic");
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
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
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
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

    /// <summary>Lightmap · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenLightmapIncremental : BrickComponent
    {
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
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkRenLightmapIncremental";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenLightmapIncremental();
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenLightmapIncremental");
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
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

    /// <summary>Lightmap · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenLightmapVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkRenLightmapVerified";
        public override BrickCost EstimateCost() => new BrickCost(119, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenLightmapVerified();
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenLightmapVerified");
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Intensity.GetHashCode();
            h = h * 31 + CpuTicks.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + LayerMask.GetHashCode();
            h = h * 31 + Fade.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Shadow · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenShadowCompact : BrickComponent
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

        public override string ComponentKind => "BkRenShadowCompact";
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
            var copy = new BkRenShadowCompact();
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
            w.Write("kind", "BkRenShadowCompact");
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

    /// <summary>Shadow · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenShadowFast : BrickComponent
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

        public override string ComponentKind => "BkRenShadowFast";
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
            var copy = new BkRenShadowFast();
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
            w.Write("kind", "BkRenShadowFast");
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

    /// <summary>Shadow · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenShadowPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkRenShadowPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenShadowPooled();
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenShadowPooled");
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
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

    /// <summary>Shadow · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenShadowBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkRenShadowBatched";
        public override BrickCost EstimateCost() => new BrickCost(75, 88, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenShadowBatched();
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenShadowBatched");
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Shadow · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenShadowCached : BrickComponent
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

        public override string ComponentKind => "BkRenShadowCached";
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
            var copy = new BkRenShadowCached();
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
            w.Write("kind", "BkRenShadowCached");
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

    /// <summary>Shadow · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenShadowStreamed : BrickComponent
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

        public override string ComponentKind => "BkRenShadowStreamed";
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
            var copy = new BkRenShadowStreamed();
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
            w.Write("kind", "BkRenShadowStreamed");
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

    /// <summary>Shadow · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenShadowShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkRenShadowShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenShadowShared();
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenShadowShared");
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Shadow · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenShadowDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkRenShadowDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenShadowDeterministic();
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenShadowDeterministic");
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Shadow · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenShadowIncremental : BrickComponent
    {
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
        /// <summary>强度系数（单位 -，范围 0f..64f）。</summary>
        public float Intensity = 1f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkRenShadowIncremental";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenShadowIncremental();
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenShadowIncremental");
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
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

    /// <summary>Shadow · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenShadowVerified : BrickComponent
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

        public override string ComponentKind => "BkRenShadowVerified";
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
            var copy = new BkRenShadowVerified();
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
            w.Write("kind", "BkRenShadowVerified");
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

    /// <summary>Reflection · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenReflectionCompact : BrickComponent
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

        public override string ComponentKind => "BkRenReflectionCompact";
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
            var copy = new BkRenReflectionCompact();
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
            w.Write("kind", "BkRenReflectionCompact");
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

    /// <summary>Reflection · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenReflectionFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkRenReflectionFast";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenReflectionFast();
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenReflectionFast");
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Reflection · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenReflectionPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkRenReflectionPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenReflectionPooled();
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenReflectionPooled");
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Reflection · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenReflectionBatched : BrickComponent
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

        public override string ComponentKind => "BkRenReflectionBatched";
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
            var copy = new BkRenReflectionBatched();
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
            w.Write("kind", "BkRenReflectionBatched");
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

    /// <summary>Reflection · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenReflectionCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkRenReflectionCached";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenReflectionCached();
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenReflectionCached");
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Reflection · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenReflectionStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkRenReflectionStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenReflectionStreamed();
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenReflectionStreamed");
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Reflection · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenReflectionShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkRenReflectionShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenReflectionShared();
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenReflectionShared");
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Reflection · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenReflectionDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkRenReflectionDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenReflectionDeterministic();
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenReflectionDeterministic");
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Reflection · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenReflectionIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkRenReflectionIncremental";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenReflectionIncremental();
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenReflectionIncremental");
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Reflection · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenReflectionVerified : BrickComponent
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

        public override string ComponentKind => "BkRenReflectionVerified";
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
            var copy = new BkRenReflectionVerified();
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
            w.Write("kind", "BkRenReflectionVerified");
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
