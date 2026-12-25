// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Physics
{
    /// <summary>RigidBody · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhyRigidBodyCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkPhyRigidBodyCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyRigidBodyCompact();
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyRigidBodyCompact");
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>RigidBody · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhyRigidBodyFast : BrickComponent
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

        public override string ComponentKind => "BkPhyRigidBodyFast";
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
            var copy = new BkPhyRigidBodyFast();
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
            w.Write("kind", "BkPhyRigidBodyFast");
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

    /// <summary>RigidBody · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhyRigidBodyPooled : BrickComponent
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

        public override string ComponentKind => "BkPhyRigidBodyPooled";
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
            var copy = new BkPhyRigidBodyPooled();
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
            w.Write("kind", "BkPhyRigidBodyPooled");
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

    /// <summary>RigidBody · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhyRigidBodyBatched : BrickComponent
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

        public override string ComponentKind => "BkPhyRigidBodyBatched";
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
            var copy = new BkPhyRigidBodyBatched();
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
            w.Write("kind", "BkPhyRigidBodyBatched");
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

    /// <summary>RigidBody · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhyRigidBodyCached : BrickComponent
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

        public override string ComponentKind => "BkPhyRigidBodyCached";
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
            var copy = new BkPhyRigidBodyCached();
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
            w.Write("kind", "BkPhyRigidBodyCached");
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

    /// <summary>RigidBody · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhyRigidBodyStreamed : BrickComponent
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

        public override string ComponentKind => "BkPhyRigidBodyStreamed";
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
            var copy = new BkPhyRigidBodyStreamed();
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
            w.Write("kind", "BkPhyRigidBodyStreamed");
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

    /// <summary>RigidBody · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhyRigidBodyShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkPhyRigidBodyShared";
        public override BrickCost EstimateCost() => new BrickCost(54, 80, 0);

        public override void ResetToDefault()
        {
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyRigidBodyShared();
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyRigidBodyShared");
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>RigidBody · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhyRigidBodyDeterministic : BrickComponent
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

        public override string ComponentKind => "BkPhyRigidBodyDeterministic";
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
            var copy = new BkPhyRigidBodyDeterministic();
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
            w.Write("kind", "BkPhyRigidBodyDeterministic");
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

    /// <summary>RigidBody · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhyRigidBodyIncremental : BrickComponent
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

        public override string ComponentKind => "BkPhyRigidBodyIncremental";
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
            var copy = new BkPhyRigidBodyIncremental();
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
            w.Write("kind", "BkPhyRigidBodyIncremental");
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

    /// <summary>RigidBody · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhyRigidBodyVerified : BrickComponent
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

        public override string ComponentKind => "BkPhyRigidBodyVerified";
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
            var copy = new BkPhyRigidBodyVerified();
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
            w.Write("kind", "BkPhyRigidBodyVerified");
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

    /// <summary>Collider · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhyColliderCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkPhyColliderCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyColliderCompact();
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyColliderCompact");
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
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

    /// <summary>Collider · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhyColliderFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkPhyColliderFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyColliderFast();
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyColliderFast");
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Collider · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhyColliderPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkPhyColliderPooled";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyColliderPooled();
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyColliderPooled");
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Collider · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhyColliderBatched : BrickComponent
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

        public override string ComponentKind => "BkPhyColliderBatched";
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
            var copy = new BkPhyColliderBatched();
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
            w.Write("kind", "BkPhyColliderBatched");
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

    /// <summary>Collider · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhyColliderCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkPhyColliderCached";
        public override BrickCost EstimateCost() => new BrickCost(91, 88, 24);

        public override void ResetToDefault()
        {
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyColliderCached();
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyColliderCached");
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Collider · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhyColliderStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkPhyColliderStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyColliderStreamed();
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyColliderStreamed");
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Collider · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhyColliderShared : BrickComponent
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

        public override string ComponentKind => "BkPhyColliderShared";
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
            var copy = new BkPhyColliderShared();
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
            w.Write("kind", "BkPhyColliderShared");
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

    /// <summary>Collider · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhyColliderDeterministic : BrickComponent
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

        public override string ComponentKind => "BkPhyColliderDeterministic";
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
            var copy = new BkPhyColliderDeterministic();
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
            w.Write("kind", "BkPhyColliderDeterministic");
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

    /// <summary>Collider · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhyColliderIncremental : BrickComponent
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

        public override string ComponentKind => "BkPhyColliderIncremental";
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
            var copy = new BkPhyColliderIncremental();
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
            w.Write("kind", "BkPhyColliderIncremental");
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

    /// <summary>Collider · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhyColliderVerified : BrickComponent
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

        public override string ComponentKind => "BkPhyColliderVerified";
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
            var copy = new BkPhyColliderVerified();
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
            w.Write("kind", "BkPhyColliderVerified");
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

    /// <summary>Joint · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhyJointCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkPhyJointCompact";
        public override BrickCost EstimateCost() => new BrickCost(70, 80, 0);

        public override void ResetToDefault()
        {
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyJointCompact();
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyJointCompact");
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Joint · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhyJointFast : BrickComponent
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

        public override string ComponentKind => "BkPhyJointFast";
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
            var copy = new BkPhyJointFast();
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
            w.Write("kind", "BkPhyJointFast");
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

    /// <summary>Joint · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhyJointPooled : BrickComponent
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

        public override string ComponentKind => "BkPhyJointPooled";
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
            var copy = new BkPhyJointPooled();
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
            w.Write("kind", "BkPhyJointPooled");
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

    /// <summary>Joint · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhyJointBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkPhyJointBatched";
        public override BrickCost EstimateCost() => new BrickCost(70, 88, 0);

        public override void ResetToDefault()
        {
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyJointBatched();
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyJointBatched");
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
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

    /// <summary>Joint · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhyJointCached : BrickComponent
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

        public override string ComponentKind => "BkPhyJointCached";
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
            var copy = new BkPhyJointCached();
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
            w.Write("kind", "BkPhyJointCached");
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

    /// <summary>Joint · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhyJointStreamed : BrickComponent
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

        public override string ComponentKind => "BkPhyJointStreamed";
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
            var copy = new BkPhyJointStreamed();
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
            w.Write("kind", "BkPhyJointStreamed");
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

    /// <summary>Joint · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhyJointShared : BrickComponent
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

        public override string ComponentKind => "BkPhyJointShared";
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
            var copy = new BkPhyJointShared();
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
            w.Write("kind", "BkPhyJointShared");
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

    /// <summary>Joint · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhyJointDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkPhyJointDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyJointDeterministic();
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyJointDeterministic");
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Joint · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhyJointIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkPhyJointIncremental";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyJointIncremental();
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyJointIncremental");
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Joint · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhyJointVerified : BrickComponent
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

        public override string ComponentKind => "BkPhyJointVerified";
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
            var copy = new BkPhyJointVerified();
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
            w.Write("kind", "BkPhyJointVerified");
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

    /// <summary>Spring · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhySpringCompact : BrickComponent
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

        public override string ComponentKind => "BkPhySpringCompact";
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
            var copy = new BkPhySpringCompact();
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
            w.Write("kind", "BkPhySpringCompact");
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

    /// <summary>Spring · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhySpringFast : BrickComponent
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

        public override string ComponentKind => "BkPhySpringFast";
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
            var copy = new BkPhySpringFast();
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
            w.Write("kind", "BkPhySpringFast");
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

    /// <summary>Spring · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhySpringPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkPhySpringPooled";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhySpringPooled();
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhySpringPooled");
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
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

    /// <summary>Spring · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhySpringBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkPhySpringBatched";
        public override BrickCost EstimateCost() => new BrickCost(70, 88, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhySpringBatched();
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhySpringBatched");
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Spring · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhySpringCached : BrickComponent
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

        public override string ComponentKind => "BkPhySpringCached";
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
            var copy = new BkPhySpringCached();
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
            w.Write("kind", "BkPhySpringCached");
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

    /// <summary>Spring · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhySpringStreamed : BrickComponent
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

        public override string ComponentKind => "BkPhySpringStreamed";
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
            var copy = new BkPhySpringStreamed();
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
            w.Write("kind", "BkPhySpringStreamed");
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

    /// <summary>Spring · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhySpringShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkPhySpringShared";
        public override BrickCost EstimateCost() => new BrickCost(54, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhySpringShared();
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhySpringShared");
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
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

    /// <summary>Spring · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhySpringDeterministic : BrickComponent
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

        public override string ComponentKind => "BkPhySpringDeterministic";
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
            var copy = new BkPhySpringDeterministic();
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
            w.Write("kind", "BkPhySpringDeterministic");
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

    /// <summary>Spring · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhySpringIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkPhySpringIncremental";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhySpringIncremental();
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhySpringIncremental");
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Spring · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhySpringVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkPhySpringVerified";
        public override BrickCost EstimateCost() => new BrickCost(125, 80, 24);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhySpringVerified();
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhySpringVerified");
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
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
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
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
            h = h * 31 + Damping.GetHashCode();
            h = h * 31 + Substeps.GetHashCode();
            h = h * 31 + Mass.GetHashCode();
            h = h * 31 + Iterations.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Restitution.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
