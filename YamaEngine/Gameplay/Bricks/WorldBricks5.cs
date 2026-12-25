// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.World
{
    /// <summary>Settlement · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorSettlementCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkWorSettlementCompact";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorSettlementCompact();
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorSettlementCompact");
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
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

    /// <summary>Settlement · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorSettlementFast : BrickComponent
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

        public override string ComponentKind => "BkWorSettlementFast";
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
            var copy = new BkWorSettlementFast();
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
            w.Write("kind", "BkWorSettlementFast");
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

    /// <summary>Settlement · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorSettlementPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkWorSettlementPooled";
        public override BrickCost EstimateCost() => new BrickCost(84, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorSettlementPooled();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorSettlementPooled");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Settlement · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorSettlementBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkWorSettlementBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorSettlementBatched();
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorSettlementBatched");
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Settlement · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorSettlementCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkWorSettlementCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorSettlementCached();
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorSettlementCached");
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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

    /// <summary>Settlement · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorSettlementStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkWorSettlementStreamed";
        public override BrickCost EstimateCost() => new BrickCost(101, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorSettlementStreamed();
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorSettlementStreamed");
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Settlement · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorSettlementShared : BrickComponent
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

        public override string ComponentKind => "BkWorSettlementShared";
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
            var copy = new BkWorSettlementShared();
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
            w.Write("kind", "BkWorSettlementShared");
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

    /// <summary>Settlement · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorSettlementDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkWorSettlementDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorSettlementDeterministic();
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorSettlementDeterministic");
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Settlement · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorSettlementIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkWorSettlementIncremental";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorSettlementIncremental();
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorSettlementIncremental");
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Settlement · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorSettlementVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkWorSettlementVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorSettlementVerified();
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorSettlementVerified");
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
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
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Budget.GetHashCode();
            h = h * 31 + Level.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Path · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorPathCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkWorPathCompact";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorPathCompact();
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorPathCompact");
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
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

    /// <summary>Path · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorPathFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkWorPathFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorPathFast();
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorPathFast");
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>Path · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorPathPooled : BrickComponent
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

        public override string ComponentKind => "BkWorPathPooled";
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
            var copy = new BkWorPathPooled();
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
            w.Write("kind", "BkWorPathPooled");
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

    /// <summary>Path · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorPathBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkWorPathBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorPathBatched();
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorPathBatched");
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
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

    /// <summary>Path · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorPathCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkWorPathCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorPathCached();
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorPathCached");
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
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

    /// <summary>Path · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorPathStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkWorPathStreamed";
        public override BrickCost EstimateCost() => new BrickCost(101, 88, 24);

        public override void ResetToDefault()
        {
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorPathStreamed();
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorPathStreamed");
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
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

    /// <summary>Path · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorPathShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkWorPathShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorPathShared();
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorPathShared");
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Path · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorPathDeterministic : BrickComponent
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

        public override string ComponentKind => "BkWorPathDeterministic";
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
            var copy = new BkWorPathDeterministic();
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
            w.Write("kind", "BkWorPathDeterministic");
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

    /// <summary>Path · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorPathIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkWorPathIncremental";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorPathIncremental();
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorPathIncremental");
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Path · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorPathVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkWorPathVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorPathVerified();
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorPathVerified");
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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
            h = h * 31 + Size.GetHashCode();
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Height.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Boundary · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorBoundaryCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkWorBoundaryCompact";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorBoundaryCompact();
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorBoundaryCompact");
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Boundary · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorBoundaryFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkWorBoundaryFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorBoundaryFast();
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorBoundaryFast");
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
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

    /// <summary>Boundary · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorBoundaryPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkWorBoundaryPooled";
        public override BrickCost EstimateCost() => new BrickCost(84, 80, 0);

        public override void ResetToDefault()
        {
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorBoundaryPooled();
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorBoundaryPooled");
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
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

    /// <summary>Boundary · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorBoundaryBatched : BrickComponent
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

        public override string ComponentKind => "BkWorBoundaryBatched";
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
            var copy = new BkWorBoundaryBatched();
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
            w.Write("kind", "BkWorBoundaryBatched");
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

    /// <summary>Boundary · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorBoundaryCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkWorBoundaryCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorBoundaryCached();
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorBoundaryCached");
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
            if (Priority < 0 || Priority > 1024) { reason = "Priority 越界"; return false; }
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

    /// <summary>Boundary · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorBoundaryStreamed : BrickComponent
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

        public override string ComponentKind => "BkWorBoundaryStreamed";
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
            var copy = new BkWorBoundaryStreamed();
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
            w.Write("kind", "BkWorBoundaryStreamed");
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

    /// <summary>Boundary · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorBoundaryShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkWorBoundaryShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorBoundaryShared();
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorBoundaryShared");
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Boundary · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorBoundaryDeterministic : BrickComponent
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

        public override string ComponentKind => "BkWorBoundaryDeterministic";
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
            var copy = new BkWorBoundaryDeterministic();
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
            w.Write("kind", "BkWorBoundaryDeterministic");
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

    /// <summary>Boundary · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorBoundaryIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkWorBoundaryIncremental";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorBoundaryIncremental();
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorBoundaryIncremental");
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Boundary · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorBoundaryVerified : BrickComponent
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

        public override string ComponentKind => "BkWorBoundaryVerified";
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
            var copy = new BkWorBoundaryVerified();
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
            w.Write("kind", "BkWorBoundaryVerified");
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

    /// <summary>Seed · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorSeedCompact : BrickComponent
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

        public override string ComponentKind => "BkWorSeedCompact";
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
            var copy = new BkWorSeedCompact();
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
            w.Write("kind", "BkWorSeedCompact");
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

    /// <summary>Seed · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorSeedFast : BrickComponent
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

        public override string ComponentKind => "BkWorSeedFast";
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
            var copy = new BkWorSeedFast();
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
            w.Write("kind", "BkWorSeedFast");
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

    /// <summary>Seed · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorSeedPooled : BrickComponent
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

        public override string ComponentKind => "BkWorSeedPooled";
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
            var copy = new BkWorSeedPooled();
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
            w.Write("kind", "BkWorSeedPooled");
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

    /// <summary>Seed · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorSeedBatched : BrickComponent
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

        public override string ComponentKind => "BkWorSeedBatched";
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
            var copy = new BkWorSeedBatched();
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
            w.Write("kind", "BkWorSeedBatched");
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

    /// <summary>Seed · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorSeedCached : BrickComponent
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

        public override string ComponentKind => "BkWorSeedCached";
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
            var copy = new BkWorSeedCached();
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
            w.Write("kind", "BkWorSeedCached");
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

    /// <summary>Seed · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorSeedStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkWorSeedStreamed";
        public override BrickCost EstimateCost() => new BrickCost(101, 88, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorSeedStreamed();
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorSeedStreamed");
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Seed · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorSeedShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkWorSeedShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorSeedShared();
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorSeedShared");
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Seed · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorSeedDeterministic : BrickComponent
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

        public override string ComponentKind => "BkWorSeedDeterministic";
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
            var copy = new BkWorSeedDeterministic();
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
            w.Write("kind", "BkWorSeedDeterministic");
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

    /// <summary>Seed · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorSeedIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkWorSeedIncremental";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorSeedIncremental();
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorSeedIncremental");
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Seed · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorSeedVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkWorSeedVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorSeedVerified();
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorSeedVerified");
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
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
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Height.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Budget.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

}
