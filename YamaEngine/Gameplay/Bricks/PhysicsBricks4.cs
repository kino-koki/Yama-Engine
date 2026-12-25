// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.Physics
{
    /// <summary>Buoyancy · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhyBuoyancyCompact : BrickComponent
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

        public override string ComponentKind => "BkPhyBuoyancyCompact";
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
            var copy = new BkPhyBuoyancyCompact();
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
            w.Write("kind", "BkPhyBuoyancyCompact");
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

    /// <summary>Buoyancy · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhyBuoyancyFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkPhyBuoyancyFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyBuoyancyFast();
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyBuoyancyFast");
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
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
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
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

    /// <summary>Buoyancy · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhyBuoyancyPooled : BrickComponent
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

        public override string ComponentKind => "BkPhyBuoyancyPooled";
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
            var copy = new BkPhyBuoyancyPooled();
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
            w.Write("kind", "BkPhyBuoyancyPooled");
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

    /// <summary>Buoyancy · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhyBuoyancyBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkPhyBuoyancyBatched";
        public override BrickCost EstimateCost() => new BrickCost(70, 88, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyBuoyancyBatched();
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyBuoyancyBatched");
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Buoyancy · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhyBuoyancyCached : BrickComponent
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

        public override string ComponentKind => "BkPhyBuoyancyCached";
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
            var copy = new BkPhyBuoyancyCached();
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
            w.Write("kind", "BkPhyBuoyancyCached");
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

    /// <summary>Buoyancy · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhyBuoyancyStreamed : BrickComponent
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

        public override string ComponentKind => "BkPhyBuoyancyStreamed";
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
            var copy = new BkPhyBuoyancyStreamed();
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
            w.Write("kind", "BkPhyBuoyancyStreamed");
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

    /// <summary>Buoyancy · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhyBuoyancyShared : BrickComponent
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

        public override string ComponentKind => "BkPhyBuoyancyShared";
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
            var copy = new BkPhyBuoyancyShared();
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
            w.Write("kind", "BkPhyBuoyancyShared");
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

    /// <summary>Buoyancy · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhyBuoyancyDeterministic : BrickComponent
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

        public override string ComponentKind => "BkPhyBuoyancyDeterministic";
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
            var copy = new BkPhyBuoyancyDeterministic();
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
            w.Write("kind", "BkPhyBuoyancyDeterministic");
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

    /// <summary>Buoyancy · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhyBuoyancyIncremental : BrickComponent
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

        public override string ComponentKind => "BkPhyBuoyancyIncremental";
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
            var copy = new BkPhyBuoyancyIncremental();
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
            w.Write("kind", "BkPhyBuoyancyIncremental");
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

    /// <summary>Buoyancy · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhyBuoyancyVerified : BrickComponent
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

        public override string ComponentKind => "BkPhyBuoyancyVerified";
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
            var copy = new BkPhyBuoyancyVerified();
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
            w.Write("kind", "BkPhyBuoyancyVerified");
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

    /// <summary>SoftBody · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhySoftBodyCompact : BrickComponent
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

        public override string ComponentKind => "BkPhySoftBodyCompact";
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
            var copy = new BkPhySoftBodyCompact();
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
            w.Write("kind", "BkPhySoftBodyCompact");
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

    /// <summary>SoftBody · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhySoftBodyFast : BrickComponent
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

        public override string ComponentKind => "BkPhySoftBodyFast";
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
            var copy = new BkPhySoftBodyFast();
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
            w.Write("kind", "BkPhySoftBodyFast");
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

    /// <summary>SoftBody · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhySoftBodyPooled : BrickComponent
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

        public override string ComponentKind => "BkPhySoftBodyPooled";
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
            var copy = new BkPhySoftBodyPooled();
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
            w.Write("kind", "BkPhySoftBodyPooled");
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

    /// <summary>SoftBody · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhySoftBodyBatched : BrickComponent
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

        public override string ComponentKind => "BkPhySoftBodyBatched";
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
            var copy = new BkPhySoftBodyBatched();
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
            w.Write("kind", "BkPhySoftBodyBatched");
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

    /// <summary>SoftBody · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhySoftBodyCached : BrickComponent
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

        public override string ComponentKind => "BkPhySoftBodyCached";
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
            var copy = new BkPhySoftBodyCached();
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
            w.Write("kind", "BkPhySoftBodyCached");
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

    /// <summary>SoftBody · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhySoftBodyStreamed : BrickComponent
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

        public override string ComponentKind => "BkPhySoftBodyStreamed";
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
            var copy = new BkPhySoftBodyStreamed();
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
            w.Write("kind", "BkPhySoftBodyStreamed");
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

    /// <summary>SoftBody · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhySoftBodyShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkPhySoftBodyShared";
        public override BrickCost EstimateCost() => new BrickCost(54, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhySoftBodyShared();
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhySoftBodyShared");
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>SoftBody · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhySoftBodyDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkPhySoftBodyDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhySoftBodyDeterministic();
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhySoftBodyDeterministic");
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>SoftBody · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhySoftBodyIncremental : BrickComponent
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

        public override string ComponentKind => "BkPhySoftBodyIncremental";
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
            var copy = new BkPhySoftBodyIncremental();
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
            w.Write("kind", "BkPhySoftBodyIncremental");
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

    /// <summary>SoftBody · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhySoftBodyVerified : BrickComponent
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

        public override string ComponentKind => "BkPhySoftBodyVerified";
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
            var copy = new BkPhySoftBodyVerified();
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
            w.Write("kind", "BkPhySoftBodyVerified");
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

    /// <summary>Cloth · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhyClothCompact : BrickComponent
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

        public override string ComponentKind => "BkPhyClothCompact";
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
            var copy = new BkPhyClothCompact();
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
            w.Write("kind", "BkPhyClothCompact");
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

    /// <summary>Cloth · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhyClothFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkPhyClothFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            Restitution = 0.2f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyClothFast();
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyClothFast");
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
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
            if (Restitution < 0f || Restitution > 1f) { reason = "Restitution 越界"; return false; }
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

    /// <summary>Cloth · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhyClothPooled : BrickComponent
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

        public override string ComponentKind => "BkPhyClothPooled";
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
            var copy = new BkPhyClothPooled();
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
            w.Write("kind", "BkPhyClothPooled");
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

    /// <summary>Cloth · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhyClothBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkPhyClothBatched";
        public override BrickCost EstimateCost() => new BrickCost(70, 88, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyClothBatched();
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyClothBatched");
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Cloth · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhyClothCached : BrickComponent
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

        public override string ComponentKind => "BkPhyClothCached";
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
            var copy = new BkPhyClothCached();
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
            w.Write("kind", "BkPhyClothCached");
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

    /// <summary>Cloth · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhyClothStreamed : BrickComponent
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

        public override string ComponentKind => "BkPhyClothStreamed";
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
            var copy = new BkPhyClothStreamed();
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
            w.Write("kind", "BkPhyClothStreamed");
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

    /// <summary>Cloth · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhyClothShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkPhyClothShared";
        public override BrickCost EstimateCost() => new BrickCost(54, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            Enabled = true;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyClothShared();
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.Enabled = Enabled;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyClothShared");
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("Enabled", Enabled);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            Enabled = r.ReadBool("Enabled", true);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Stiffness < 0f || Stiffness > 1e6f) { reason = "Stiffness 越界"; return false; }
            if (Threshold < 0f || Threshold > 100f) { reason = "Threshold 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Friction < 0f || Friction > 2f) { reason = "Friction 越界"; return false; }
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

    /// <summary>Cloth · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhyClothDeterministic : BrickComponent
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

        public override string ComponentKind => "BkPhyClothDeterministic";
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
            var copy = new BkPhyClothDeterministic();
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
            w.Write("kind", "BkPhyClothDeterministic");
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

    /// <summary>Cloth · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhyClothIncremental : BrickComponent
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

        public override string ComponentKind => "BkPhyClothIncremental";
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
            var copy = new BkPhyClothIncremental();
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
            w.Write("kind", "BkPhyClothIncremental");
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

    /// <summary>Cloth · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhyClothVerified : BrickComponent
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

        public override string ComponentKind => "BkPhyClothVerified";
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
            var copy = new BkPhyClothVerified();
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
            w.Write("kind", "BkPhyClothVerified");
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

    /// <summary>Fluid · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkPhyFluidCompact : BrickComponent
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

        public override string ComponentKind => "BkPhyFluidCompact";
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
            var copy = new BkPhyFluidCompact();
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
            w.Write("kind", "BkPhyFluidCompact");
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

    /// <summary>Fluid · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkPhyFluidFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkPhyFluidFast";
        public override BrickCost EstimateCost() => new BrickCost(76, 80, 24);

        public override void ResetToDefault()
        {
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            Friction = 0.5f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyFluidFast();
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.Friction = Friction;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyFluidFast");
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("Friction", Friction);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            Friction = r.ReadSingle("Friction", 0.5f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Fluid · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkPhyFluidPooled : BrickComponent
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

        public override string ComponentKind => "BkPhyFluidPooled";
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
            var copy = new BkPhyFluidPooled();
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
            w.Write("kind", "BkPhyFluidPooled");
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

    /// <summary>Fluid · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkPhyFluidBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkPhyFluidBatched";
        public override BrickCost EstimateCost() => new BrickCost(70, 88, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Damping = 0.1f;
            Substeps = 2;
            Mass = 1f;
            Iterations = 8;
            Version = 1;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyFluidBatched();
            copy.Enabled = Enabled;
            copy.Damping = Damping;
            copy.Substeps = Substeps;
            copy.Mass = Mass;
            copy.Iterations = Iterations;
            copy.Version = Version;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyFluidBatched");
            w.Write("Enabled", Enabled);
            w.Write("Damping", Damping);
            w.Write("Substeps", Substeps);
            w.Write("Mass", Mass);
            w.Write("Iterations", Iterations);
            w.Write("Version", Version);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Damping = r.ReadSingle("Damping", 0.1f);
            Substeps = r.ReadInt32("Substeps", 2);
            Mass = r.ReadSingle("Mass", 1f);
            Iterations = r.ReadInt32("Iterations", 8);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Fluid · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkPhyFluidCached : BrickComponent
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

        public override string ComponentKind => "BkPhyFluidCached";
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
            var copy = new BkPhyFluidCached();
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
            w.Write("kind", "BkPhyFluidCached");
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

    /// <summary>Fluid · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkPhyFluidStreamed : BrickComponent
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

        public override string ComponentKind => "BkPhyFluidStreamed";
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
            var copy = new BkPhyFluidStreamed();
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
            w.Write("kind", "BkPhyFluidStreamed");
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

    /// <summary>Fluid · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkPhyFluidShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkPhyFluidShared";
        public override BrickCost EstimateCost() => new BrickCost(54, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Restitution = 0.2f;
            Priority = 0;
            Stiffness = 100f;
            Threshold = 0.01f;
            Tag = "";
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkPhyFluidShared();
            copy.Version = Version;
            copy.Restitution = Restitution;
            copy.Priority = Priority;
            copy.Stiffness = Stiffness;
            copy.Threshold = Threshold;
            copy.Tag = Tag;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkPhyFluidShared");
            w.Write("Version", Version);
            w.Write("Restitution", Restitution);
            w.Write("Priority", Priority);
            w.Write("Stiffness", Stiffness);
            w.Write("Threshold", Threshold);
            w.Write("Tag", Tag);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Restitution = r.ReadSingle("Restitution", 0.2f);
            Priority = r.ReadInt32("Priority", 0);
            Stiffness = r.ReadSingle("Stiffness", 100f);
            Threshold = r.ReadSingle("Threshold", 0.01f);
            Tag = r.ReadString("Tag", "");
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Fluid · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkPhyFluidDeterministic : BrickComponent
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

        public override string ComponentKind => "BkPhyFluidDeterministic";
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
            var copy = new BkPhyFluidDeterministic();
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
            w.Write("kind", "BkPhyFluidDeterministic");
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

    /// <summary>Fluid · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkPhyFluidIncremental : BrickComponent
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

        public override string ComponentKind => "BkPhyFluidIncremental";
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
            var copy = new BkPhyFluidIncremental();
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
            w.Write("kind", "BkPhyFluidIncremental");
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

    /// <summary>Fluid · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkPhyFluidVerified : BrickComponent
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

        public override string ComponentKind => "BkPhyFluidVerified";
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
            var copy = new BkPhyFluidVerified();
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
            w.Write("kind", "BkPhyFluidVerified");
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

}
