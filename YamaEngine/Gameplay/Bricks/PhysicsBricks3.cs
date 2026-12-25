// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Physics
{
    /// <summary>Inertia · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhyInertiaCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkPhyInertiaCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyInertiaCompact();
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyInertiaCompact");
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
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

    /// <summary>Inertia · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhyInertiaFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkPhyInertiaFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyInertiaFast();
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyInertiaFast");
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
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

    /// <summary>Inertia · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhyInertiaPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkPhyInertiaPooled";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyInertiaPooled();
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyInertiaPooled");
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Inertia · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhyInertiaBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkPhyInertiaBatched";
        public override BrickCost EstimateCost() => new BrickCost(70, 88, 0);

        public override void ResetToDefault()
        {
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyInertiaBatched();
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyInertiaBatched");
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Inertia · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhyInertiaCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkPhyInertiaCached";
        public override BrickCost EstimateCost() => new BrickCost(91, 88, 24);

        public override void ResetToDefault()
        {
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyInertiaCached();
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyInertiaCached");
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Inertia · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhyInertiaStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkPhyInertiaStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyInertiaStreamed();
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyInertiaStreamed");
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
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

    /// <summary>Inertia · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhyInertiaShared : BrickComponent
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

        public override string ComponentKind => "BkPhyInertiaShared";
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
            var copy = new BkPhyInertiaShared();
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
            w.Write("kind", "BkPhyInertiaShared");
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

    /// <summary>Inertia · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhyInertiaDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkPhyInertiaDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyInertiaDeterministic();
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyInertiaDeterministic");
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Inertia · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhyInertiaIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkPhyInertiaIncremental";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyInertiaIncremental();
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyInertiaIncremental");
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Inertia · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhyInertiaVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkPhyInertiaVerified";
        public override BrickCost EstimateCost() => new BrickCost(125, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyInertiaVerified();
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyInertiaVerified");
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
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
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Damping.GetHashCode();
            h = h * 31 + Substeps.GetHashCode();
            h = h * 31 + Mass.GetHashCode();
            h = h * 31 + Iterations.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Constraint · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhyConstraintCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkPhyConstraintCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyConstraintCompact();
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyConstraintCompact");
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Constraint · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhyConstraintFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkPhyConstraintFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyConstraintFast();
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyConstraintFast");
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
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

    /// <summary>Constraint · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhyConstraintPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkPhyConstraintPooled";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyConstraintPooled();
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyConstraintPooled");
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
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

    /// <summary>Constraint · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhyConstraintBatched : BrickComponent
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

        public override string ComponentKind => "BkPhyConstraintBatched";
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
            var copy = new BkPhyConstraintBatched();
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
            w.Write("kind", "BkPhyConstraintBatched");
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

    /// <summary>Constraint · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhyConstraintCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkPhyConstraintCached";
        public override BrickCost EstimateCost() => new BrickCost(91, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyConstraintCached();
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyConstraintCached");
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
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

    /// <summary>Constraint · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhyConstraintStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkPhyConstraintStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyConstraintStreamed();
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyConstraintStreamed");
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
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

    /// <summary>Constraint · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhyConstraintShared : BrickComponent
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

        public override string ComponentKind => "BkPhyConstraintShared";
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
            var copy = new BkPhyConstraintShared();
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
            w.Write("kind", "BkPhyConstraintShared");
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

    /// <summary>Constraint · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhyConstraintDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkPhyConstraintDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyConstraintDeterministic();
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyConstraintDeterministic");
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Constraint · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhyConstraintIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkPhyConstraintIncremental";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyConstraintIncremental();
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyConstraintIncremental");
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Constraint · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhyConstraintVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkPhyConstraintVerified";
        public override BrickCost EstimateCost() => new BrickCost(125, 80, 24);

        public override void ResetToDefault()
        {
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyConstraintVerified();
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyConstraintVerified");
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Mass.GetHashCode();
            h = h * 31 + Iterations.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Restitution.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Stiffness.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Trigger · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhyTriggerCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkPhyTriggerCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyTriggerCompact();
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyTriggerCompact");
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Trigger · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhyTriggerFast : BrickComponent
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

        public override string ComponentKind => "BkPhyTriggerFast";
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
            var copy = new BkPhyTriggerFast();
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
            w.Write("kind", "BkPhyTriggerFast");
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

    /// <summary>Trigger · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhyTriggerPooled : BrickComponent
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

        public override string ComponentKind => "BkPhyTriggerPooled";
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
            var copy = new BkPhyTriggerPooled();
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
            w.Write("kind", "BkPhyTriggerPooled");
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

    /// <summary>Trigger · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhyTriggerBatched : BrickComponent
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

        public override string ComponentKind => "BkPhyTriggerBatched";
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
            var copy = new BkPhyTriggerBatched();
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
            w.Write("kind", "BkPhyTriggerBatched");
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

    /// <summary>Trigger · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhyTriggerCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkPhyTriggerCached";
        public override BrickCost EstimateCost() => new BrickCost(91, 88, 24);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyTriggerCached();
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyTriggerCached");
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Trigger · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhyTriggerStreamed : BrickComponent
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

        public override string ComponentKind => "BkPhyTriggerStreamed";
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
            var copy = new BkPhyTriggerStreamed();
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
            w.Write("kind", "BkPhyTriggerStreamed");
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

    /// <summary>Trigger · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhyTriggerShared : BrickComponent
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

        public override string ComponentKind => "BkPhyTriggerShared";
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
            var copy = new BkPhyTriggerShared();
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
            w.Write("kind", "BkPhyTriggerShared");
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

    /// <summary>Trigger · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhyTriggerDeterministic : BrickComponent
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

        public override string ComponentKind => "BkPhyTriggerDeterministic";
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
            var copy = new BkPhyTriggerDeterministic();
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
            w.Write("kind", "BkPhyTriggerDeterministic");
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

    /// <summary>Trigger · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhyTriggerIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkPhyTriggerIncremental";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyTriggerIncremental();
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyTriggerIncremental");
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Trigger · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhyTriggerVerified : BrickComponent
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

        public override string ComponentKind => "BkPhyTriggerVerified";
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
            var copy = new BkPhyTriggerVerified();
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
            w.Write("kind", "BkPhyTriggerVerified");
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

    /// <summary>Raycast · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhyRaycastCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkPhyRaycastCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyRaycastCompact();
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyRaycastCompact");
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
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

    /// <summary>Raycast · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhyRaycastFast : BrickComponent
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

        public override string ComponentKind => "BkPhyRaycastFast";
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
            var copy = new BkPhyRaycastFast();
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
            w.Write("kind", "BkPhyRaycastFast");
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

    /// <summary>Raycast · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhyRaycastPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkPhyRaycastPooled";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyRaycastPooled();
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyRaycastPooled");
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Raycast · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhyRaycastBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkPhyRaycastBatched";
        public override BrickCost EstimateCost() => new BrickCost(70, 88, 0);

        public override void ResetToDefault()
        {
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyRaycastBatched();
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyRaycastBatched");
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Raycast · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhyRaycastCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkPhyRaycastCached";
        public override BrickCost EstimateCost() => new BrickCost(91, 88, 24);

        public override void ResetToDefault()
        {
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyRaycastCached();
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyRaycastCached");
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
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

    /// <summary>Raycast · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhyRaycastStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkPhyRaycastStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyRaycastStreamed();
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyRaycastStreamed");
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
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

    /// <summary>Raycast · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhyRaycastShared : BrickComponent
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

        public override string ComponentKind => "BkPhyRaycastShared";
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
            var copy = new BkPhyRaycastShared();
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
            w.Write("kind", "BkPhyRaycastShared");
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

    /// <summary>Raycast · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhyRaycastDeterministic : BrickComponent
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

        public override string ComponentKind => "BkPhyRaycastDeterministic";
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
            var copy = new BkPhyRaycastDeterministic();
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
            w.Write("kind", "BkPhyRaycastDeterministic");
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

    /// <summary>Raycast · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhyRaycastIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkPhyRaycastIncremental";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyRaycastIncremental();
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyRaycastIncremental");
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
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

    /// <summary>Raycast · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhyRaycastVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkPhyRaycastVerified";
        public override BrickCost EstimateCost() => new BrickCost(125, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyRaycastVerified();
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyRaycastVerified");
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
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
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Damping.GetHashCode();
            h = h * 31 + Substeps.GetHashCode();
            h = h * 31 + Mass.GetHashCode();
            h = h * 31 + Iterations.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
