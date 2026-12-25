// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Rendering
{
    /// <summary>Mesh · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenMeshCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkRenMeshCompact";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenMeshCompact();
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenMeshCompact");
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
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

    /// <summary>Mesh · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenMeshFast : BrickComponent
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

        public override string ComponentKind => "BkRenMeshFast";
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
            var copy = new BkRenMeshFast();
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
            w.Write("kind", "BkRenMeshFast");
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

    /// <summary>Mesh · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenMeshPooled : BrickComponent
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

        public override string ComponentKind => "BkRenMeshPooled";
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
            var copy = new BkRenMeshPooled();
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
            w.Write("kind", "BkRenMeshPooled");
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

    /// <summary>Mesh · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenMeshBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkRenMeshBatched";
        public override BrickCost EstimateCost() => new BrickCost(75, 88, 0);

        public override void ResetToDefault()
        {
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenMeshBatched();
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenMeshBatched");
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Fade < 0f || Fade > 1f) { reason = "Fade 越界"; return false; }
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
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

    /// <summary>Mesh · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenMeshCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkRenMeshCached";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenMeshCached();
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenMeshCached");
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Mesh · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenMeshStreamed : BrickComponent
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

        public override string ComponentKind => "BkRenMeshStreamed";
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
            var copy = new BkRenMeshStreamed();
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
            w.Write("kind", "BkRenMeshStreamed");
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

    /// <summary>Mesh · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenMeshShared : BrickComponent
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

        public override string ComponentKind => "BkRenMeshShared";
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
            var copy = new BkRenMeshShared();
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
            w.Write("kind", "BkRenMeshShared");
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

    /// <summary>Mesh · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenMeshDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkRenMeshDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenMeshDeterministic();
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenMeshDeterministic");
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Mesh · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenMeshIncremental : BrickComponent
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

        public override string ComponentKind => "BkRenMeshIncremental";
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
            var copy = new BkRenMeshIncremental();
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
            w.Write("kind", "BkRenMeshIncremental");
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

    /// <summary>Mesh · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenMeshVerified : BrickComponent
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

        public override string ComponentKind => "BkRenMeshVerified";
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
            var copy = new BkRenMeshVerified();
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
            w.Write("kind", "BkRenMeshVerified");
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

    /// <summary>Material · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenMaterialCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkRenMaterialCompact";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenMaterialCompact();
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenMaterialCompact");
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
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

    /// <summary>Material · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenMaterialFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkRenMaterialFast";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenMaterialFast();
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenMaterialFast");
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Material · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenMaterialPooled : BrickComponent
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

        public override string ComponentKind => "BkRenMaterialPooled";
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
            var copy = new BkRenMaterialPooled();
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
            w.Write("kind", "BkRenMaterialPooled");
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

    /// <summary>Material · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenMaterialBatched : BrickComponent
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

        public override string ComponentKind => "BkRenMaterialBatched";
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
            var copy = new BkRenMaterialBatched();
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
            w.Write("kind", "BkRenMaterialBatched");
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

    /// <summary>Material · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenMaterialCached : BrickComponent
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

        public override string ComponentKind => "BkRenMaterialCached";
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
            var copy = new BkRenMaterialCached();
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
            w.Write("kind", "BkRenMaterialCached");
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

    /// <summary>Material · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenMaterialStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkRenMaterialStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenMaterialStreamed();
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenMaterialStreamed");
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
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

    /// <summary>Material · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenMaterialShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkRenMaterialShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenMaterialShared();
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenMaterialShared");
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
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

    /// <summary>Material · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenMaterialDeterministic : BrickComponent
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

        public override string ComponentKind => "BkRenMaterialDeterministic";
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
            var copy = new BkRenMaterialDeterministic();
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
            w.Write("kind", "BkRenMaterialDeterministic");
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

    /// <summary>Material · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenMaterialIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkRenMaterialIncremental";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenMaterialIncremental();
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenMaterialIncremental");
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Material · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenMaterialVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkRenMaterialVerified";
        public override BrickCost EstimateCost() => new BrickCost(119, 80, 24);

        public override void ResetToDefault()
        {
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenMaterialVerified();
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenMaterialVerified");
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + LayerMask.GetHashCode();
            h = h * 31 + Fade.GetHashCode();
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + MaxInstances.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + LodBias.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Shader · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenShaderCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkRenShaderCompact";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenShaderCompact();
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenShaderCompact");
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Shader · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenShaderFast : BrickComponent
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

        public override string ComponentKind => "BkRenShaderFast";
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
            var copy = new BkRenShaderFast();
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
            w.Write("kind", "BkRenShaderFast");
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

    /// <summary>Shader · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenShaderPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkRenShaderPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenShaderPooled();
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenShaderPooled");
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Shader · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenShaderBatched : BrickComponent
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

        public override string ComponentKind => "BkRenShaderBatched";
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
            var copy = new BkRenShaderBatched();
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
            w.Write("kind", "BkRenShaderBatched");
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

    /// <summary>Shader · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenShaderCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkRenShaderCached";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenShaderCached();
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenShaderCached");
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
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

    /// <summary>Shader · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenShaderStreamed : BrickComponent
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

        public override string ComponentKind => "BkRenShaderStreamed";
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
            var copy = new BkRenShaderStreamed();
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
            w.Write("kind", "BkRenShaderStreamed");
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

    /// <summary>Shader · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenShaderShared : BrickComponent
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

        public override string ComponentKind => "BkRenShaderShared";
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
            var copy = new BkRenShaderShared();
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
            w.Write("kind", "BkRenShaderShared");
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

    /// <summary>Shader · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenShaderDeterministic : BrickComponent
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

        public override string ComponentKind => "BkRenShaderDeterministic";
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
            var copy = new BkRenShaderDeterministic();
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
            w.Write("kind", "BkRenShaderDeterministic");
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

    /// <summary>Shader · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenShaderIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkRenShaderIncremental";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenShaderIncremental();
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenShaderIncremental");
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Shader · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenShaderVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkRenShaderVerified";
        public override BrickCost EstimateCost() => new BrickCost(119, 80, 24);

        public override void ResetToDefault()
        {
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenShaderVerified();
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenShaderVerified");
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + LayerMask.GetHashCode();
            h = h * 31 + Fade.GetHashCode();
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + MaxInstances.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + LodBias.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Texture · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenTextureCompact : BrickComponent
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

        public override string ComponentKind => "BkRenTextureCompact";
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
            var copy = new BkRenTextureCompact();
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
            w.Write("kind", "BkRenTextureCompact");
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

    /// <summary>Texture · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenTextureFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkRenTextureFast";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTextureFast();
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTextureFast");
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Texture · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenTexturePooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkRenTexturePooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTexturePooled();
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTexturePooled");
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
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
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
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

    /// <summary>Texture · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenTextureBatched : BrickComponent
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

        public override string ComponentKind => "BkRenTextureBatched";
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
            var copy = new BkRenTextureBatched();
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
            w.Write("kind", "BkRenTextureBatched");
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

    /// <summary>Texture · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenTextureCached : BrickComponent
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

        public override string ComponentKind => "BkRenTextureCached";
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
            var copy = new BkRenTextureCached();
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
            w.Write("kind", "BkRenTextureCached");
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

    /// <summary>Texture · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenTextureStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkRenTextureStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTextureStreamed();
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTextureStreamed");
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Texture · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenTextureShared : BrickComponent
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

        public override string ComponentKind => "BkRenTextureShared";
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
            var copy = new BkRenTextureShared();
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
            w.Write("kind", "BkRenTextureShared");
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

    /// <summary>Texture · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenTextureDeterministic : BrickComponent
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

        public override string ComponentKind => "BkRenTextureDeterministic";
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
            var copy = new BkRenTextureDeterministic();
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
            w.Write("kind", "BkRenTextureDeterministic");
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

    /// <summary>Texture · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenTextureIncremental : BrickComponent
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

        public override string ComponentKind => "BkRenTextureIncremental";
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
            var copy = new BkRenTextureIncremental();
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
            w.Write("kind", "BkRenTextureIncremental");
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

    /// <summary>Texture · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenTextureVerified : BrickComponent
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

        public override string ComponentKind => "BkRenTextureVerified";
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
            var copy = new BkRenTextureVerified();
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
            w.Write("kind", "BkRenTextureVerified");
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

}
