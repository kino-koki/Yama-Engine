// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Rendering
{
    /// <summary>Trail · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenTrailCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkRenTrailCompact";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTrailCompact();
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTrailCompact");
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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
    public sealed class BkRenTrailFast : BrickComponent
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

        public override string ComponentKind => "BkRenTrailFast";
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
            var copy = new BkRenTrailFast();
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
            w.Write("kind", "BkRenTrailFast");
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

    /// <summary>Trail · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenTrailPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkRenTrailPooled";
        public override BrickCost EstimateCost() => new BrickCost(91, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTrailPooled();
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTrailPooled");
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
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
    public sealed class BkRenTrailBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkRenTrailBatched";
        public override BrickCost EstimateCost() => new BrickCost(75, 88, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTrailBatched();
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTrailBatched");
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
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
    public sealed class BkRenTrailCached : BrickComponent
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

        public override string ComponentKind => "BkRenTrailCached";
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
            var copy = new BkRenTrailCached();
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
            w.Write("kind", "BkRenTrailCached");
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

    /// <summary>Trail · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenTrailStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkRenTrailStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTrailStreamed();
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTrailStreamed");
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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
    public sealed class BkRenTrailShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkRenTrailShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTrailShared();
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTrailShared");
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            RefCount = r.ReadInt32("RefCount", 1);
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
    public sealed class BkRenTrailDeterministic : BrickComponent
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

        public override string ComponentKind => "BkRenTrailDeterministic";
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
            var copy = new BkRenTrailDeterministic();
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
            w.Write("kind", "BkRenTrailDeterministic");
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

    /// <summary>Trail · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenTrailIncremental : BrickComponent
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

        public override string ComponentKind => "BkRenTrailIncremental";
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
            var copy = new BkRenTrailIncremental();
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
            w.Write("kind", "BkRenTrailIncremental");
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

    /// <summary>Trail · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenTrailVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkRenTrailVerified";
        public override BrickCost EstimateCost() => new BrickCost(119, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTrailVerified();
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTrailVerified");
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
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
            h = h * 31 + LodBias.GetHashCode();
            h = h * 31 + (Dirty ? 1 : 0);
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Intensity.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Outline · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenOutlineCompact : BrickComponent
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

        public override string ComponentKind => "BkRenOutlineCompact";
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
            var copy = new BkRenOutlineCompact();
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
            w.Write("kind", "BkRenOutlineCompact");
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

    /// <summary>Outline · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenOutlineFast : BrickComponent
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

        public override string ComponentKind => "BkRenOutlineFast";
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
            var copy = new BkRenOutlineFast();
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
            w.Write("kind", "BkRenOutlineFast");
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

    /// <summary>Outline · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenOutlinePooled : BrickComponent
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

        public override string ComponentKind => "BkRenOutlinePooled";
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
            var copy = new BkRenOutlinePooled();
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
            w.Write("kind", "BkRenOutlinePooled");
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

    /// <summary>Outline · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenOutlineBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkRenOutlineBatched";
        public override BrickCost EstimateCost() => new BrickCost(75, 88, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenOutlineBatched();
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenOutlineBatched");
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Outline · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenOutlineCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkRenOutlineCached";
        public override BrickCost EstimateCost() => new BrickCost(95, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenOutlineCached();
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenOutlineCached");
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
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

    /// <summary>Outline · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenOutlineStreamed : BrickComponent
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

        public override string ComponentKind => "BkRenOutlineStreamed";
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
            var copy = new BkRenOutlineStreamed();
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
            w.Write("kind", "BkRenOutlineStreamed");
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

    /// <summary>Outline · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenOutlineShared : BrickComponent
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

        public override string ComponentKind => "BkRenOutlineShared";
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
            var copy = new BkRenOutlineShared();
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
            w.Write("kind", "BkRenOutlineShared");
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

    /// <summary>Outline · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenOutlineDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkRenOutlineDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(77, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenOutlineDeterministic();
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenOutlineDeterministic");
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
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

    /// <summary>Outline · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenOutlineIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkRenOutlineIncremental";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenOutlineIncremental();
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenOutlineIncremental");
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
            if (CpuTicks < 0 || CpuTicks > 65535) { reason = "CpuTicks 越界"; return false; }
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

    /// <summary>Outline · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenOutlineVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkRenOutlineVerified";
        public override BrickCost EstimateCost() => new BrickCost(119, 80, 24);

        public override void ResetToDefault()
        {
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenOutlineVerified();
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenOutlineVerified");
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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
            h = h * 31 + Fade.GetHashCode();
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + MaxInstances.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + LodBias.GetHashCode();
            h = h * 31 + (Dirty ? 1 : 0);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Transparency · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenTransparencyCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkRenTransparencyCompact";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTransparencyCompact();
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTransparencyCompact");
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Transparency · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenTransparencyFast : BrickComponent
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

        public override string ComponentKind => "BkRenTransparencyFast";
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
            var copy = new BkRenTransparencyFast();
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
            w.Write("kind", "BkRenTransparencyFast");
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

    /// <summary>Transparency · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenTransparencyPooled : BrickComponent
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

        public override string ComponentKind => "BkRenTransparencyPooled";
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
            var copy = new BkRenTransparencyPooled();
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
            w.Write("kind", "BkRenTransparencyPooled");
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

    /// <summary>Transparency · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenTransparencyBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkRenTransparencyBatched";
        public override BrickCost EstimateCost() => new BrickCost(75, 88, 0);

        public override void ResetToDefault()
        {
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTransparencyBatched();
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTransparencyBatched");
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Transparency · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenTransparencyCached : BrickComponent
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

        public override string ComponentKind => "BkRenTransparencyCached";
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
            var copy = new BkRenTransparencyCached();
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
            w.Write("kind", "BkRenTransparencyCached");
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

    /// <summary>Transparency · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenTransparencyStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkRenTransparencyStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTransparencyStreamed();
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTransparencyStreamed");
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Transparency · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenTransparencyShared : BrickComponent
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

        public override string ComponentKind => "BkRenTransparencyShared";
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
            var copy = new BkRenTransparencyShared();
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
            w.Write("kind", "BkRenTransparencyShared");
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

    /// <summary>Transparency · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenTransparencyDeterministic : BrickComponent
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

        public override string ComponentKind => "BkRenTransparencyDeterministic";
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
            var copy = new BkRenTransparencyDeterministic();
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
            w.Write("kind", "BkRenTransparencyDeterministic");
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

    /// <summary>Transparency · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenTransparencyIncremental : BrickComponent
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

        public override string ComponentKind => "BkRenTransparencyIncremental";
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
            var copy = new BkRenTransparencyIncremental();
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
            w.Write("kind", "BkRenTransparencyIncremental");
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

    /// <summary>Transparency · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenTransparencyVerified : BrickComponent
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

        public override string ComponentKind => "BkRenTransparencyVerified";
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
            var copy = new BkRenTransparencyVerified();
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
            w.Write("kind", "BkRenTransparencyVerified");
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

    /// <summary>Tonemap · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkRenTonemapCompact : BrickComponent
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

        public override string ComponentKind => "BkRenTonemapCompact";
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
            var copy = new BkRenTonemapCompact();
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
            w.Write("kind", "BkRenTonemapCompact");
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

    /// <summary>Tonemap · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkRenTonemapFast : BrickComponent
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

        public override string ComponentKind => "BkRenTonemapFast";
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
            var copy = new BkRenTonemapFast();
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
            w.Write("kind", "BkRenTonemapFast");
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

    /// <summary>Tonemap · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkRenTonemapPooled : BrickComponent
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

        public override string ComponentKind => "BkRenTonemapPooled";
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
            var copy = new BkRenTonemapPooled();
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
            w.Write("kind", "BkRenTonemapPooled");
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

    /// <summary>Tonemap · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkRenTonemapBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkRenTonemapBatched";
        public override BrickCost EstimateCost() => new BrickCost(75, 88, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            Quality = 2;
            Intensity = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTonemapBatched();
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.Quality = Quality;
            copy.Intensity = Intensity;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTonemapBatched");
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("Quality", Quality);
            w.Write("Intensity", Intensity);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Intensity = r.ReadSingle("Intensity", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Intensity < 0f || Intensity > 64f) { reason = "Intensity 越界"; return false; }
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

    /// <summary>Tonemap · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkRenTonemapCached : BrickComponent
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

        public override string ComponentKind => "BkRenTonemapCached";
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
            var copy = new BkRenTonemapCached();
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
            w.Write("kind", "BkRenTonemapCached");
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

    /// <summary>Tonemap · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkRenTonemapStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkRenTonemapStreamed";
        public override BrickCost EstimateCost() => new BrickCost(99, 88, 24);

        public override void ResetToDefault()
        {
            Radius = 1f;
            MaxInstances = 1024;
            Tag = "";
            LodBias = 0f;
            Dirty = false;
            Threshold = 0.5f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTonemapStreamed();
            copy.Radius = Radius;
            copy.MaxInstances = MaxInstances;
            copy.Tag = Tag;
            copy.LodBias = LodBias;
            copy.Dirty = Dirty;
            copy.Threshold = Threshold;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTonemapStreamed");
            w.Write("Radius", Radius);
            w.Write("MaxInstances", MaxInstances);
            w.Write("Tag", Tag);
            w.Write("LodBias", LodBias);
            w.Write("Dirty", Dirty);
            w.Write("Threshold", Threshold);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 1f);
            MaxInstances = r.ReadInt32("MaxInstances", 1024);
            Tag = r.ReadString("Tag", "");
            LodBias = r.ReadSingle("LodBias", 0f);
            Dirty = r.ReadBool("Dirty", false);
            Threshold = r.ReadSingle("Threshold", 0.5f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 4096f) { reason = "Radius 越界"; return false; }
            if (MaxInstances < 1 || MaxInstances > 1048576) { reason = "MaxInstances 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (LodBias < -8f || LodBias > 8f) { reason = "LodBias 越界"; return false; }
            if (Threshold < 0f || Threshold > 1f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Tonemap · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkRenTonemapShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkRenTonemapShared";
        public override BrickCost EstimateCost() => new BrickCost(64, 80, 0);

        public override void ResetToDefault()
        {
            Intensity = 1f;
            CpuTicks = 32;
            Version = 1;
            LayerMask = 1;
            Fade = 0.2f;
            Radius = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkRenTonemapShared();
            copy.Intensity = Intensity;
            copy.CpuTicks = CpuTicks;
            copy.Version = Version;
            copy.LayerMask = LayerMask;
            copy.Fade = Fade;
            copy.Radius = Radius;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkRenTonemapShared");
            w.Write("Intensity", Intensity);
            w.Write("CpuTicks", CpuTicks);
            w.Write("Version", Version);
            w.Write("LayerMask", LayerMask);
            w.Write("Fade", Fade);
            w.Write("Radius", Radius);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Intensity = r.ReadSingle("Intensity", 1f);
            CpuTicks = r.ReadInt32("CpuTicks", 32);
            Version = r.ReadInt32("Version", 1);
            LayerMask = r.ReadInt32("LayerMask", 1);
            Fade = r.ReadSingle("Fade", 0.2f);
            Radius = r.ReadSingle("Radius", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Tonemap · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkRenTonemapDeterministic : BrickComponent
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

        public override string ComponentKind => "BkRenTonemapDeterministic";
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
            var copy = new BkRenTonemapDeterministic();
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
            w.Write("kind", "BkRenTonemapDeterministic");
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

    /// <summary>Tonemap · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkRenTonemapIncremental : BrickComponent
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

        public override string ComponentKind => "BkRenTonemapIncremental";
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
            var copy = new BkRenTonemapIncremental();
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
            w.Write("kind", "BkRenTonemapIncremental");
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

    /// <summary>Tonemap · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkRenTonemapVerified : BrickComponent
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

        public override string ComponentKind => "BkRenTonemapVerified";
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
            var copy = new BkRenTonemapVerified();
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
            w.Write("kind", "BkRenTonemapVerified");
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

}
