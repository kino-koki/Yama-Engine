// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Physics
{
    /// <summary>Contact · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhyContactCompact : BrickComponent
    {
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkPhyContactCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyContactCompact();
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyContactCompact");
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Contact · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhyContactFast : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkPhyContactFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyContactFast();
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyContactFast");
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Contact · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhyContactPooled : BrickComponent
    {
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkPhyContactPooled";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyContactPooled();
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyContactPooled");
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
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

    /// <summary>Contact · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhyContactBatched : BrickComponent
    {
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkPhyContactBatched";
        public override BrickCost EstimateCost() => new BrickCost(70, 88, 0);

        public override void ResetToDefault()
        {
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyContactBatched();
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyContactBatched");
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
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

    /// <summary>Contact · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhyContactCached : BrickComponent
    {
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkPhyContactCached";
        public override BrickCost EstimateCost() => new BrickCost(91, 88, 24);

        public override void ResetToDefault()
        {
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyContactCached();
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyContactCached");
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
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

    /// <summary>Contact · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhyContactStreamed : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkPhyContactStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyContactStreamed();
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyContactStreamed");
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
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

    /// <summary>Contact · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhyContactShared : BrickComponent
    {
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkPhyContactShared";
        public override BrickCost EstimateCost() => new BrickCost(54, 80, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyContactShared();
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyContactShared");
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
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

    /// <summary>Contact · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhyContactDeterministic : BrickComponent
    {
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkPhyContactDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyContactDeterministic();
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyContactDeterministic");
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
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

    /// <summary>Contact · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhyContactIncremental : BrickComponent
    {
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkPhyContactIncremental";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyContactIncremental();
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyContactIncremental");
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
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

    /// <summary>Contact · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhyContactVerified : BrickComponent
    {
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkPhyContactVerified";
        public override BrickCost EstimateCost() => new BrickCost(125, 80, 24);

        public override void ResetToDefault()
        {
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyContactVerified();
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyContactVerified");
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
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
            h = h * 31 + Restitution.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Stiffness.GetHashCode();
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Friction.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Solver · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhySolverCompact : BrickComponent
    {
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkPhySolverCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhySolverCompact();
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhySolverCompact");
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Solver · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhySolverFast : BrickComponent
    {
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkPhySolverFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhySolverFast();
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhySolverFast");
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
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

    /// <summary>Solver · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhySolverPooled : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkPhySolverPooled";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhySolverPooled();
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhySolverPooled");
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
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

    /// <summary>Solver · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhySolverBatched : BrickComponent
    {
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkPhySolverBatched";
        public override BrickCost EstimateCost() => new BrickCost(70, 88, 0);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhySolverBatched();
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhySolverBatched");
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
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

    /// <summary>Solver · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhySolverCached : BrickComponent
    {
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkPhySolverCached";
        public override BrickCost EstimateCost() => new BrickCost(91, 88, 24);

        public override void ResetToDefault()
        {
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhySolverCached();
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhySolverCached");
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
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

    /// <summary>Solver · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhySolverStreamed : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkPhySolverStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhySolverStreamed();
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhySolverStreamed");
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Solver · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhySolverShared : BrickComponent
    {
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkPhySolverShared";
        public override BrickCost EstimateCost() => new BrickCost(54, 80, 0);

        public override void ResetToDefault()
        {
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhySolverShared();
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhySolverShared");
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Solver · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhySolverDeterministic : BrickComponent
    {
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkPhySolverDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhySolverDeterministic();
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhySolverDeterministic");
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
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

    /// <summary>Solver · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhySolverIncremental : BrickComponent
    {
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkPhySolverIncremental";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhySolverIncremental();
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhySolverIncremental");
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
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

    /// <summary>Solver · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhySolverVerified : BrickComponent
    {
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkPhySolverVerified";
        public override BrickCost EstimateCost() => new BrickCost(125, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhySolverVerified();
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhySolverVerified");
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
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
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Friction.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Damping.GetHashCode();
            h = h * 31 + Substeps.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Broadphase · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhyBroadphaseCompact : BrickComponent
    {
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkPhyBroadphaseCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyBroadphaseCompact();
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyBroadphaseCompact");
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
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

    /// <summary>Broadphase · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhyBroadphaseFast : BrickComponent
    {
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkPhyBroadphaseFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyBroadphaseFast();
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyBroadphaseFast");
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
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

    /// <summary>Broadphase · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhyBroadphasePooled : BrickComponent
    {
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkPhyBroadphasePooled";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyBroadphasePooled();
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyBroadphasePooled");
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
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

    /// <summary>Broadphase · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhyBroadphaseBatched : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkPhyBroadphaseBatched";
        public override BrickCost EstimateCost() => new BrickCost(70, 88, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyBroadphaseBatched();
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyBroadphaseBatched");
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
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

    /// <summary>Broadphase · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhyBroadphaseCached : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkPhyBroadphaseCached";
        public override BrickCost EstimateCost() => new BrickCost(91, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyBroadphaseCached();
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyBroadphaseCached");
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Broadphase · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhyBroadphaseStreamed : BrickComponent
    {
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkPhyBroadphaseStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyBroadphaseStreamed();
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyBroadphaseStreamed");
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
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

    /// <summary>Broadphase · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhyBroadphaseShared : BrickComponent
    {
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkPhyBroadphaseShared";
        public override BrickCost EstimateCost() => new BrickCost(54, 80, 0);

        public override void ResetToDefault()
        {
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyBroadphaseShared();
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyBroadphaseShared");
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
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

    /// <summary>Broadphase · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhyBroadphaseDeterministic : BrickComponent
    {
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkPhyBroadphaseDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyBroadphaseDeterministic();
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyBroadphaseDeterministic");
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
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

    /// <summary>Broadphase · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhyBroadphaseIncremental : BrickComponent
    {
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkPhyBroadphaseIncremental";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyBroadphaseIncremental();
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyBroadphaseIncremental");
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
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

    /// <summary>Broadphase · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhyBroadphaseVerified : BrickComponent
    {
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkPhyBroadphaseVerified";
        public override BrickCost EstimateCost() => new BrickCost(125, 80, 24);

        public override void ResetToDefault()
        {
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyBroadphaseVerified();
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyBroadphaseVerified");
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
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
            h = h * 31 + Friction.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Damping.GetHashCode();
            h = h * 31 + Substeps.GetHashCode();
            h = h * 31 + Mass.GetHashCode();
            h = h * 31 + Iterations.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Motor · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhyMotorCompact : BrickComponent
    {
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkPhyMotorCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyMotorCompact();
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyMotorCompact");
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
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

    /// <summary>Motor · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhyMotorFast : BrickComponent
    {
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkPhyMotorFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyMotorFast();
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyMotorFast");
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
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

    /// <summary>Motor · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhyMotorPooled : BrickComponent
    {
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkPhyMotorPooled";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyMotorPooled();
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyMotorPooled");
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Motor · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhyMotorBatched : BrickComponent
    {
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkPhyMotorBatched";
        public override BrickCost EstimateCost() => new BrickCost(70, 88, 0);

        public override void ResetToDefault()
        {
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyMotorBatched();
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyMotorBatched");
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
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

    /// <summary>Motor · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhyMotorCached : BrickComponent
    {
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkPhyMotorCached";
        public override BrickCost EstimateCost() => new BrickCost(91, 88, 24);

        public override void ResetToDefault()
        {
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyMotorCached();
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyMotorCached");
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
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

    /// <summary>Motor · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhyMotorStreamed : BrickComponent
    {
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>弹性系数（单位 -，范围 0f..1f）。</summary>
        public float Restitution = 0.2f;
        /// <summary>更新优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkPhyMotorStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyMotorStreamed();
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyMotorStreamed");
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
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

    /// <summary>Motor · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhyMotorShared : BrickComponent
    {
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkPhyMotorShared";
        public override BrickCost EstimateCost() => new BrickCost(54, 80, 0);

        public override void ResetToDefault()
        {
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyMotorShared();
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyMotorShared");
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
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

    /// <summary>Motor · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhyMotorDeterministic : BrickComponent
    {
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkPhyMotorDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyMotorDeterministic();
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyMotorDeterministic");
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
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

    /// <summary>Motor · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhyMotorIncremental : BrickComponent
    {
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>子步数（单位 count，范围 1..64）。</summary>
        public int Substeps = 2;
        /// <summary>质量（单位 kg，范围 0.001f..1e6f）。</summary>
        public float Mass = 1f;
        /// <summary>求解迭代次数（单位 count，范围 1..256）。</summary>
        public int Iterations = 8;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkPhyMotorIncremental";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyMotorIncremental();
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyMotorIncremental");
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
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

    /// <summary>Motor · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhyMotorVerified : BrickComponent
    {
        /// <summary>刚度（单位 N/m，范围 0f..1e6f）。</summary>
        public float Stiffness = 100f;
        /// <summary>收敛阈值（单位 m，范围 0f..100f）。</summary>
        public float Threshold = 0.01f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>摩擦系数（单位 -，范围 0f..2f）。</summary>
        public float Friction = 0.5f;
        /// <summary>参与求解（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>阻尼（单位 -，范围 0f..1f）。</summary>
        public float Damping = 0.1f;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkPhyMotorVerified";
        public override BrickCost EstimateCost() => new BrickCost(125, 80, 24);

        public override void ResetToDefault()
        {
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyMotorVerified();
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyMotorVerified");
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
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
            h = h * 31 + Stiffness.GetHashCode();
            h = h * 31 + Threshold.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Friction.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Damping.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
