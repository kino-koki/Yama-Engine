// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.World
{
    /// <summary>LightProbe · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorLightProbeCompact : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkWorLightProbeCompact";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLightProbeCompact();
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLightProbeCompact");
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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

    /// <summary>LightProbe · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorLightProbeFast : BrickComponent
    {
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkWorLightProbeFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLightProbeFast();
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLightProbeFast");
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>LightProbe · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorLightProbePooled : BrickComponent
    {
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkWorLightProbePooled";
        public override BrickCost EstimateCost() => new BrickCost(84, 80, 0);

        public override void ResetToDefault()
        {
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLightProbePooled();
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLightProbePooled");
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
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

    /// <summary>LightProbe · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorLightProbeBatched : BrickComponent
    {
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>加载半径（单位 m，范围 0f..1e6f）。</summary>
        public float Radius = 128f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkWorLightProbeBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLightProbeBatched();
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLightProbeBatched");
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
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

    /// <summary>LightProbe · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorLightProbeCached : BrickComponent
    {
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkWorLightProbeCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLightProbeCached();
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLightProbeCached");
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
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

    /// <summary>LightProbe · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorLightProbeStreamed : BrickComponent
    {
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>加载半径（单位 m，范围 0f..1e6f）。</summary>
        public float Radius = 128f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkWorLightProbeStreamed";
        public override BrickCost EstimateCost() => new BrickCost(101, 88, 24);

        public override void ResetToDefault()
        {
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLightProbeStreamed();
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLightProbeStreamed");
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>LightProbe · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorLightProbeShared : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>加载半径（单位 m，范围 0f..1e6f）。</summary>
        public float Radius = 128f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkWorLightProbeShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLightProbeShared();
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLightProbeShared");
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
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

    /// <summary>LightProbe · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorLightProbeDeterministic : BrickComponent
    {
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>加载半径（单位 m，范围 0f..1e6f）。</summary>
        public float Radius = 128f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkWorLightProbeDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLightProbeDeterministic();
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLightProbeDeterministic");
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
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

    /// <summary>LightProbe · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorLightProbeIncremental : BrickComponent
    {
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>加载半径（单位 m，范围 0f..1e6f）。</summary>
        public float Radius = 128f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkWorLightProbeIncremental";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLightProbeIncremental();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLightProbeIncremental");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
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

    /// <summary>LightProbe · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorLightProbeVerified : BrickComponent
    {
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkWorLightProbeVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLightProbeVerified();
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLightProbeVerified");
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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
            h = h * 31 + Height.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Budget.GetHashCode();
            h = h * 31 + Level.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Zone · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorZoneCompact : BrickComponent
    {
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkWorZoneCompact";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorZoneCompact();
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorZoneCompact");
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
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

    /// <summary>Zone · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorZoneFast : BrickComponent
    {
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>加载半径（单位 m，范围 0f..1e6f）。</summary>
        public float Radius = 128f;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkWorZoneFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorZoneFast();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorZoneFast");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Zone · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorZonePooled : BrickComponent
    {
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>加载半径（单位 m，范围 0f..1e6f）。</summary>
        public float Radius = 128f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkWorZonePooled";
        public override BrickCost EstimateCost() => new BrickCost(84, 80, 0);

        public override void ResetToDefault()
        {
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorZonePooled();
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorZonePooled");
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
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

    /// <summary>Zone · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorZoneBatched : BrickComponent
    {
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>加载半径（单位 m，范围 0f..1e6f）。</summary>
        public float Radius = 128f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkWorZoneBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorZoneBatched();
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorZoneBatched");
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Zone · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorZoneCached : BrickComponent
    {
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkWorZoneCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorZoneCached();
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorZoneCached");
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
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

    /// <summary>Zone · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorZoneStreamed : BrickComponent
    {
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>加载半径（单位 m，范围 0f..1e6f）。</summary>
        public float Radius = 128f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkWorZoneStreamed";
        public override BrickCost EstimateCost() => new BrickCost(101, 88, 24);

        public override void ResetToDefault()
        {
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorZoneStreamed();
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorZoneStreamed");
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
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

    /// <summary>Zone · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorZoneShared : BrickComponent
    {
        /// <summary>加载半径（单位 m，范围 0f..1e6f）。</summary>
        public float Radius = 128f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkWorZoneShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorZoneShared();
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorZoneShared");
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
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

    /// <summary>Zone · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorZoneDeterministic : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkWorZoneDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorZoneDeterministic();
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorZoneDeterministic");
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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

    /// <summary>Zone · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorZoneIncremental : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkWorZoneIncremental";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorZoneIncremental();
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorZoneIncremental");
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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

    /// <summary>Zone · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorZoneVerified : BrickComponent
    {
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>加载半径（单位 m，范围 0f..1e6f）。</summary>
        public float Radius = 128f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkWorZoneVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorZoneVerified();
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorZoneVerified");
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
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
            h = h * 31 + Density.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Size.GetHashCode();
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Height.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Landmark · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorLandmarkCompact : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkWorLandmarkCompact";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLandmarkCompact();
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLandmarkCompact");
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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

    /// <summary>Landmark · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorLandmarkFast : BrickComponent
    {
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkWorLandmarkFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLandmarkFast();
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLandmarkFast");
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Landmark · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorLandmarkPooled : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkWorLandmarkPooled";
        public override BrickCost EstimateCost() => new BrickCost(84, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLandmarkPooled();
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLandmarkPooled");
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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

    /// <summary>Landmark · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorLandmarkBatched : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkWorLandmarkBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLandmarkBatched();
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLandmarkBatched");
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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

    /// <summary>Landmark · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorLandmarkCached : BrickComponent
    {
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkWorLandmarkCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLandmarkCached();
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLandmarkCached");
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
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

    /// <summary>Landmark · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorLandmarkStreamed : BrickComponent
    {
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>加载半径（单位 m，范围 0f..1e6f）。</summary>
        public float Radius = 128f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkWorLandmarkStreamed";
        public override BrickCost EstimateCost() => new BrickCost(101, 88, 24);

        public override void ResetToDefault()
        {
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLandmarkStreamed();
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLandmarkStreamed");
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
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

    /// <summary>Landmark · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorLandmarkShared : BrickComponent
    {
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>加载半径（单位 m，范围 0f..1e6f）。</summary>
        public float Radius = 128f;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkWorLandmarkShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLandmarkShared();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLandmarkShared");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Landmark · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorLandmarkDeterministic : BrickComponent
    {
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>加载半径（单位 m，范围 0f..1e6f）。</summary>
        public float Radius = 128f;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkWorLandmarkDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLandmarkDeterministic();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLandmarkDeterministic");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Landmark · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorLandmarkIncremental : BrickComponent
    {
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkWorLandmarkIncremental";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLandmarkIncremental();
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLandmarkIncremental");
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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

    /// <summary>Landmark · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorLandmarkVerified : BrickComponent
    {
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>加载半径（单位 m，范围 0f..1e6f）。</summary>
        public float Radius = 128f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkWorLandmarkVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorLandmarkVerified();
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorLandmarkVerified");
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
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
            h = h * 31 + Density.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Size.GetHashCode();
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Height.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Resource · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorResourceCompact : BrickComponent
    {
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkWorResourceCompact";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorResourceCompact();
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorResourceCompact");
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Resource · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorResourceFast : BrickComponent
    {
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkWorResourceFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorResourceFast();
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorResourceFast");
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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

    /// <summary>Resource · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorResourcePooled : BrickComponent
    {
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkWorResourcePooled";
        public override BrickCost EstimateCost() => new BrickCost(84, 80, 0);

        public override void ResetToDefault()
        {
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorResourcePooled();
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorResourcePooled");
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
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

    /// <summary>Resource · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorResourceBatched : BrickComponent
    {
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkWorResourceBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorResourceBatched();
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorResourceBatched");
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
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

    /// <summary>Resource · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorResourceCached : BrickComponent
    {
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkWorResourceCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorResourceCached();
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorResourceCached");
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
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

    /// <summary>Resource · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorResourceStreamed : BrickComponent
    {
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkWorResourceStreamed";
        public override BrickCost EstimateCost() => new BrickCost(101, 88, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorResourceStreamed();
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorResourceStreamed");
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Resource · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorResourceShared : BrickComponent
    {
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkWorResourceShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorResourceShared();
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorResourceShared");
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Resource · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorResourceDeterministic : BrickComponent
    {
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>加载半径（单位 m，范围 0f..1e6f）。</summary>
        public float Radius = 128f;
        /// <summary>语义标签（单位 -，范围 0..0）。</summary>
        public string Tag = "";
        /// <summary>高度（单位 m，范围 -1e6f..1e6f）。</summary>
        public float Height = 0f;
        /// <summary>启用（单位 -，范围 0..0）。</summary>
        public bool Enabled = true;
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkWorResourceDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorResourceDeterministic();
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorResourceDeterministic");
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Resource · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorResourceIncremental : BrickComponent
    {
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>质量档位（单位 -，范围 0..4）。</summary>
        public int Quality = 2;
        /// <summary>区块尺寸（单位 m，范围 0f..1e6f）。</summary>
        public float Size = 64f;
        /// <summary>加载半径（单位 m，范围 0f..1e6f）。</summary>
        public float Radius = 128f;
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkWorResourceIncremental";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorResourceIncremental();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorResourceIncremental");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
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

    /// <summary>Resource · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorResourceVerified : BrickComponent
    {
        /// <summary>生成种子（单位 -，范围 0..1073741824）。</summary>
        public int Seed = 0;
        /// <summary>每帧加载预算（单位 count，范围 1..65535）。</summary>
        public int Budget = 16;
        /// <summary>层级（单位 -，范围 0..1024）。</summary>
        public int Level = 0;
        /// <summary>流送优先级（单位 -，范围 0..1024）。</summary>
        public int Priority = 0;
        /// <summary>配置版本号（单位 -，范围 0..65535）。</summary>
        public int Version = 1;
        /// <summary>密度（单位 -，范围 0f..1f）。</summary>
        public float Density = 0.5f;
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkWorResourceVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorResourceVerified();
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorResourceVerified");
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
            if (Version < 0 || Version > 65535) { reason = "Version 越界"; return false; }
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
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
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Budget.GetHashCode();
            h = h * 31 + Level.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Density.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
