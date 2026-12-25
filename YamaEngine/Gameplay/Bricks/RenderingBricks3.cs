// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Rendering
{
    /// <summary>FogVolume · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenFogVolumeCompact : BrickComponent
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

        public override string ComponentKind => "BkRenFogVolumeCompact";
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
            var copy = new BkRenFogVolumeCompact();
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
            w.Write("kind", "BkRenFogVolumeCompact");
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

    /// <summary>FogVolume · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenFogVolumeFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkRenFogVolumeFast";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenFogVolumeFast();
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenFogVolumeFast");
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>FogVolume · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenFogVolumePooled : BrickComponent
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

        public override string ComponentKind => "BkRenFogVolumePooled";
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
            var copy = new BkRenFogVolumePooled();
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
            w.Write("kind", "BkRenFogVolumePooled");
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

    /// <summary>FogVolume · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenFogVolumeBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkRenFogVolumeBatched";
        public override BrickCost EstimateCost() => new BrickCost(75, 88, 0);

        public override void ResetToDefault()
        {
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenFogVolumeBatched();
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenFogVolumeBatched");
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>FogVolume · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenFogVolumeCached : BrickComponent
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

        public override string ComponentKind => "BkRenFogVolumeCached";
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
            var copy = new BkRenFogVolumeCached();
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
            w.Write("kind", "BkRenFogVolumeCached");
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

    /// <summary>FogVolume · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenFogVolumeStreamed : BrickComponent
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

        public override string ComponentKind => "BkRenFogVolumeStreamed";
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
            var copy = new BkRenFogVolumeStreamed();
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
            w.Write("kind", "BkRenFogVolumeStreamed");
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

    /// <summary>FogVolume · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenFogVolumeShared : BrickComponent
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

        public override string ComponentKind => "BkRenFogVolumeShared";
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
            var copy = new BkRenFogVolumeShared();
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
            w.Write("kind", "BkRenFogVolumeShared");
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

    /// <summary>FogVolume · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenFogVolumeDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkRenFogVolumeDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenFogVolumeDeterministic();
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenFogVolumeDeterministic");
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>FogVolume · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenFogVolumeIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkRenFogVolumeIncremental";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenFogVolumeIncremental();
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenFogVolumeIncremental");
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>FogVolume · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenFogVolumeVerified : BrickComponent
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

        public override string ComponentKind => "BkRenFogVolumeVerified";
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
            var copy = new BkRenFogVolumeVerified();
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
            w.Write("kind", "BkRenFogVolumeVerified");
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

    /// <summary>Decal · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenDecalCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkRenDecalCompact";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenDecalCompact();
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenDecalCompact");
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Decal · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenDecalFast : BrickComponent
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

        public override string ComponentKind => "BkRenDecalFast";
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
            var copy = new BkRenDecalFast();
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
            w.Write("kind", "BkRenDecalFast");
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

    /// <summary>Decal · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenDecalPooled : BrickComponent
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

        public override string ComponentKind => "BkRenDecalPooled";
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
            var copy = new BkRenDecalPooled();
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
            w.Write("kind", "BkRenDecalPooled");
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

    /// <summary>Decal · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenDecalBatched : BrickComponent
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

        public override string ComponentKind => "BkRenDecalBatched";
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
            var copy = new BkRenDecalBatched();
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
            w.Write("kind", "BkRenDecalBatched");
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

    /// <summary>Decal · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenDecalCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkRenDecalCached";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenDecalCached();
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenDecalCached");
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Decal · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenDecalStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkRenDecalStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenDecalStreamed();
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenDecalStreamed");
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Decal · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenDecalShared : BrickComponent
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

        public override string ComponentKind => "BkRenDecalShared";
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
            var copy = new BkRenDecalShared();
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
            w.Write("kind", "BkRenDecalShared");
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

    /// <summary>Decal · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenDecalDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkRenDecalDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenDecalDeterministic();
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenDecalDeterministic");
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Decal · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenDecalIncremental : BrickComponent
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

        public override string ComponentKind => "BkRenDecalIncremental";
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
            var copy = new BkRenDecalIncremental();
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
            w.Write("kind", "BkRenDecalIncremental");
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

    /// <summary>Decal · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenDecalVerified : BrickComponent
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

        public override string ComponentKind => "BkRenDecalVerified";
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
            var copy = new BkRenDecalVerified();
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
            w.Write("kind", "BkRenDecalVerified");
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

    /// <summary>Sprite · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenSpriteCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkRenSpriteCompact";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenSpriteCompact();
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenSpriteCompact");
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Sprite · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenSpriteFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkRenSpriteFast";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenSpriteFast();
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenSpriteFast");
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Sprite · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenSpritePooled : BrickComponent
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

        public override string ComponentKind => "BkRenSpritePooled";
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
            var copy = new BkRenSpritePooled();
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
            w.Write("kind", "BkRenSpritePooled");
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

    /// <summary>Sprite · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenSpriteBatched : BrickComponent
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

        public override string ComponentKind => "BkRenSpriteBatched";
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
            var copy = new BkRenSpriteBatched();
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
            w.Write("kind", "BkRenSpriteBatched");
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

    /// <summary>Sprite · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenSpriteCached : BrickComponent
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

        public override string ComponentKind => "BkRenSpriteCached";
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
            var copy = new BkRenSpriteCached();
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
            w.Write("kind", "BkRenSpriteCached");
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

    /// <summary>Sprite · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenSpriteStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkRenSpriteStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenSpriteStreamed();
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenSpriteStreamed");
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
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

    /// <summary>Sprite · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenSpriteShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkRenSpriteShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenSpriteShared();
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenSpriteShared");
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Sprite · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenSpriteDeterministic : BrickComponent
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

        public override string ComponentKind => "BkRenSpriteDeterministic";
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
            var copy = new BkRenSpriteDeterministic();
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
            w.Write("kind", "BkRenSpriteDeterministic");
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

    /// <summary>Sprite · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenSpriteIncremental : BrickComponent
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

        public override string ComponentKind => "BkRenSpriteIncremental";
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
            var copy = new BkRenSpriteIncremental();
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
            w.Write("kind", "BkRenSpriteIncremental");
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

    /// <summary>Sprite · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenSpriteVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkRenSpriteVerified";
        public override BrickCost EstimateCost() => new BrickCost(119, 80, 24);

        public override void ResetToDefault()
        {
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenSpriteVerified();
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenSpriteVerified");
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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
            h = h * 31 + MaxInstances.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + LodBias.GetHashCode();
            h = h * 31 + (Dirty ? 1 : 0);
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Splat · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenSplatCompact : BrickComponent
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

        public override string ComponentKind => "BkRenSplatCompact";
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
            var copy = new BkRenSplatCompact();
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
            w.Write("kind", "BkRenSplatCompact");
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

    /// <summary>Splat · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenSplatFast : BrickComponent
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

        public override string ComponentKind => "BkRenSplatFast";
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
            var copy = new BkRenSplatFast();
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
            w.Write("kind", "BkRenSplatFast");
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

    /// <summary>Splat · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenSplatPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkRenSplatPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenSplatPooled();
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenSplatPooled");
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Splat · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenSplatBatched : BrickComponent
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

        public override string ComponentKind => "BkRenSplatBatched";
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
            var copy = new BkRenSplatBatched();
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
            w.Write("kind", "BkRenSplatBatched");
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

    /// <summary>Splat · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenSplatCached : BrickComponent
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

        public override string ComponentKind => "BkRenSplatCached";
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
            var copy = new BkRenSplatCached();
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
            w.Write("kind", "BkRenSplatCached");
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

    /// <summary>Splat · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenSplatStreamed : BrickComponent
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

        public override string ComponentKind => "BkRenSplatStreamed";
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
            var copy = new BkRenSplatStreamed();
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
            w.Write("kind", "BkRenSplatStreamed");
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

    /// <summary>Splat · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenSplatShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkRenSplatShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenSplatShared();
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenSplatShared");
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Splat · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenSplatDeterministic : BrickComponent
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

        public override string ComponentKind => "BkRenSplatDeterministic";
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
            var copy = new BkRenSplatDeterministic();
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
            w.Write("kind", "BkRenSplatDeterministic");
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

    /// <summary>Splat · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenSplatIncremental : BrickComponent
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

        public override string ComponentKind => "BkRenSplatIncremental";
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
            var copy = new BkRenSplatIncremental();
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
            w.Write("kind", "BkRenSplatIncremental");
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

    /// <summary>Splat · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenSplatVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkRenSplatVerified";
        public override BrickCost EstimateCost() => new BrickCost(119, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenSplatVerified();
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenSplatVerified");
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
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
            if (LayerMask < 0 || LayerMask > 65535) { reason = "LayerMask 越界"; return false; }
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
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Intensity.GetHashCode();
            h = h * 31 + CpuTicks.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + LayerMask.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
