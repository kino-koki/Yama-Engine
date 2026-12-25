// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Physics
{
    /// <summary>Damper · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhyDamperCompact : BrickComponent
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

        public override string ComponentKind => "BkPhyDamperCompact";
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
            var copy = new BkPhyDamperCompact();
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
            w.Write("kind", "BkPhyDamperCompact");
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

    /// <summary>Damper · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhyDamperFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkPhyDamperFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyDamperFast();
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyDamperFast");
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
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

    /// <summary>Damper · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhyDamperPooled : BrickComponent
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

        public override string ComponentKind => "BkPhyDamperPooled";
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
            var copy = new BkPhyDamperPooled();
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
            w.Write("kind", "BkPhyDamperPooled");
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

    /// <summary>Damper · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhyDamperBatched : BrickComponent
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

        public override string ComponentKind => "BkPhyDamperBatched";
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
            var copy = new BkPhyDamperBatched();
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
            w.Write("kind", "BkPhyDamperBatched");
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

    /// <summary>Damper · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhyDamperCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkPhyDamperCached";
        public override BrickCost EstimateCost() => new BrickCost(91, 88, 24);

        public override void ResetToDefault()
        {
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyDamperCached();
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyDamperCached");
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Damper · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhyDamperStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkPhyDamperStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyDamperStreamed();
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyDamperStreamed");
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Damper · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhyDamperShared : BrickComponent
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

        public override string ComponentKind => "BkPhyDamperShared";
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
            var copy = new BkPhyDamperShared();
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
            w.Write("kind", "BkPhyDamperShared");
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

    /// <summary>Damper · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhyDamperDeterministic : BrickComponent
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

        public override string ComponentKind => "BkPhyDamperDeterministic";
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
            var copy = new BkPhyDamperDeterministic();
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
            w.Write("kind", "BkPhyDamperDeterministic");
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

    /// <summary>Damper · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhyDamperIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkPhyDamperIncremental";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyDamperIncremental();
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyDamperIncremental");
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Damper · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhyDamperVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkPhyDamperVerified";
        public override BrickCost EstimateCost() => new BrickCost(125, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyDamperVerified();
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyDamperVerified");
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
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
            h = h * 31 + Friction.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Damping.GetHashCode();
            h = h * 31 + Substeps.GetHashCode();
            h = h * 31 + Mass.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Friction · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhyFrictionCompact : BrickComponent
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

        public override string ComponentKind => "BkPhyFrictionCompact";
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
            var copy = new BkPhyFrictionCompact();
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
            w.Write("kind", "BkPhyFrictionCompact");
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

    /// <summary>Friction · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhyFrictionFast : BrickComponent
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

        public override string ComponentKind => "BkPhyFrictionFast";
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
            var copy = new BkPhyFrictionFast();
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
            w.Write("kind", "BkPhyFrictionFast");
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

    /// <summary>Friction · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhyFrictionPooled : BrickComponent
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

        public override string ComponentKind => "BkPhyFrictionPooled";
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
            var copy = new BkPhyFrictionPooled();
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
            w.Write("kind", "BkPhyFrictionPooled");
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

    /// <summary>Friction · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhyFrictionBatched : BrickComponent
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

        public override string ComponentKind => "BkPhyFrictionBatched";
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
            var copy = new BkPhyFrictionBatched();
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
            w.Write("kind", "BkPhyFrictionBatched");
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

    /// <summary>Friction · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhyFrictionCached : BrickComponent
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

        public override string ComponentKind => "BkPhyFrictionCached";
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
            var copy = new BkPhyFrictionCached();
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
            w.Write("kind", "BkPhyFrictionCached");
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

    /// <summary>Friction · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhyFrictionStreamed : BrickComponent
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

        public override string ComponentKind => "BkPhyFrictionStreamed";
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
            var copy = new BkPhyFrictionStreamed();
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
            w.Write("kind", "BkPhyFrictionStreamed");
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

    /// <summary>Friction · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhyFrictionShared : BrickComponent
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

        public override string ComponentKind => "BkPhyFrictionShared";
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
            var copy = new BkPhyFrictionShared();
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
            w.Write("kind", "BkPhyFrictionShared");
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

    /// <summary>Friction · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhyFrictionDeterministic : BrickComponent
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

        public override string ComponentKind => "BkPhyFrictionDeterministic";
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
            var copy = new BkPhyFrictionDeterministic();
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
            w.Write("kind", "BkPhyFrictionDeterministic");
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

    /// <summary>Friction · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhyFrictionIncremental : BrickComponent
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

        public override string ComponentKind => "BkPhyFrictionIncremental";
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
            var copy = new BkPhyFrictionIncremental();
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
            w.Write("kind", "BkPhyFrictionIncremental");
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

    /// <summary>Friction · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhyFrictionVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkPhyFrictionVerified";
        public override BrickCost EstimateCost() => new BrickCost(125, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyFrictionVerified();
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyFrictionVerified");
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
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
            h = h * 31 + Friction.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Damping.GetHashCode();
            h = h * 31 + Substeps.GetHashCode();
            h = h * 31 + Mass.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Restitution · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhyRestitutionCompact : BrickComponent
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

        public override string ComponentKind => "BkPhyRestitutionCompact";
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
            var copy = new BkPhyRestitutionCompact();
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
            w.Write("kind", "BkPhyRestitutionCompact");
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

    /// <summary>Restitution · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhyRestitutionFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkPhyRestitutionFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyRestitutionFast();
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyRestitutionFast");
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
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

    /// <summary>Restitution · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhyRestitutionPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkPhyRestitutionPooled";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyRestitutionPooled();
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyRestitutionPooled");
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Restitution · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhyRestitutionBatched : BrickComponent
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

        public override string ComponentKind => "BkPhyRestitutionBatched";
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
            var copy = new BkPhyRestitutionBatched();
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
            w.Write("kind", "BkPhyRestitutionBatched");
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

    /// <summary>Restitution · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhyRestitutionCached : BrickComponent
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

        public override string ComponentKind => "BkPhyRestitutionCached";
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
            var copy = new BkPhyRestitutionCached();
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
            w.Write("kind", "BkPhyRestitutionCached");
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

    /// <summary>Restitution · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhyRestitutionStreamed : BrickComponent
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

        public override string ComponentKind => "BkPhyRestitutionStreamed";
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
            var copy = new BkPhyRestitutionStreamed();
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
            w.Write("kind", "BkPhyRestitutionStreamed");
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

    /// <summary>Restitution · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhyRestitutionShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkPhyRestitutionShared";
        public override BrickCost EstimateCost() => new BrickCost(54, 80, 0);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyRestitutionShared();
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyRestitutionShared");
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Restitution · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhyRestitutionDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkPhyRestitutionDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyRestitutionDeterministic();
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyRestitutionDeterministic");
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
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

    /// <summary>Restitution · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhyRestitutionIncremental : BrickComponent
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

        public override string ComponentKind => "BkPhyRestitutionIncremental";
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
            var copy = new BkPhyRestitutionIncremental();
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
            w.Write("kind", "BkPhyRestitutionIncremental");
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

    /// <summary>Restitution · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhyRestitutionVerified : BrickComponent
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

        public override string ComponentKind => "BkPhyRestitutionVerified";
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
            var copy = new BkPhyRestitutionVerified();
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
            w.Write("kind", "BkPhyRestitutionVerified");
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

    /// <summary>Mass · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhyMassCompact : BrickComponent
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

        public override string ComponentKind => "BkPhyMassCompact";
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
            var copy = new BkPhyMassCompact();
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
            w.Write("kind", "BkPhyMassCompact");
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

    /// <summary>Mass · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhyMassFast : BrickComponent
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

        public override string ComponentKind => "BkPhyMassFast";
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
            var copy = new BkPhyMassFast();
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
            w.Write("kind", "BkPhyMassFast");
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

    /// <summary>Mass · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhyMassPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkPhyMassPooled";
        public override BrickCost EstimateCost() => new BrickCost(83, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyMassPooled();
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyMassPooled");
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Mass · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhyMassBatched : BrickComponent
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

        public override string ComponentKind => "BkPhyMassBatched";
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
            var copy = new BkPhyMassBatched();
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
            w.Write("kind", "BkPhyMassBatched");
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

    /// <summary>Mass · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhyMassCached : BrickComponent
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

        public override string ComponentKind => "BkPhyMassCached";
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
            var copy = new BkPhyMassCached();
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
            w.Write("kind", "BkPhyMassCached");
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

    /// <summary>Mass · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhyMassStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkPhyMassStreamed";
        public override BrickCost EstimateCost() => new BrickCost(94, 88, 24);

        public override void ResetToDefault()
        {
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyMassStreamed();
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyMassStreamed");
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
            if (Iterations < 1 || Iterations > 256) { reason = "Iterations 越界"; return false; }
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

    /// <summary>Mass · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhyMassShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkPhyMassShared";
        public override BrickCost EstimateCost() => new BrickCost(54, 80, 0);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyMassShared();
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyMassShared");
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Mass · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhyMassDeterministic : BrickComponent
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

        public override string ComponentKind => "BkPhyMassDeterministic";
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
            var copy = new BkPhyMassDeterministic();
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
            w.Write("kind", "BkPhyMassDeterministic");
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

    /// <summary>Mass · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhyMassIncremental : BrickComponent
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

        public override string ComponentKind => "BkPhyMassIncremental";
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
            var copy = new BkPhyMassIncremental();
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
            w.Write("kind", "BkPhyMassIncremental");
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

    /// <summary>Mass · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhyMassVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkPhyMassVerified";
        public override BrickCost EstimateCost() => new BrickCost(125, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyMassVerified();
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyMassVerified");
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
            if (Damping < 0f || Damping > 1f) { reason = "Damping 越界"; return false; }
            if (Substeps < 1 || Substeps > 64) { reason = "Substeps 越界"; return false; }
            if (Mass < 0.001f || Mass > 1e6f) { reason = "Mass 越界"; return false; }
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
            h = h * 31 + Friction.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Damping.GetHashCode();
            h = h * 31 + Substeps.GetHashCode();
            h = h * 31 + Mass.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
