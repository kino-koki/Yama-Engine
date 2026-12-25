// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.World
{
    /// <summary>Sky · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorSkyCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkWorSkyCompact";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorSkyCompact();
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorSkyCompact");
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Sky · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorSkyFast : BrickComponent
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

        public override string ComponentKind => "BkWorSkyFast";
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
            var copy = new BkWorSkyFast();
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
            w.Write("kind", "BkWorSkyFast");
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

    /// <summary>Sky · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorSkyPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkWorSkyPooled";
        public override BrickCost EstimateCost() => new BrickCost(84, 80, 0);

        public override void ResetToDefault()
        {
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorSkyPooled();
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorSkyPooled");
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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

    /// <summary>Sky · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorSkyBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkWorSkyBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorSkyBatched();
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorSkyBatched");
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Sky · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorSkyCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkWorSkyCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorSkyCached();
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorSkyCached");
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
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
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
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

    /// <summary>Sky · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorSkyStreamed : BrickComponent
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

        public override string ComponentKind => "BkWorSkyStreamed";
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
            var copy = new BkWorSkyStreamed();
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
            w.Write("kind", "BkWorSkyStreamed");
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

    /// <summary>Sky · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorSkyShared : BrickComponent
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

        public override string ComponentKind => "BkWorSkyShared";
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
            var copy = new BkWorSkyShared();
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
            w.Write("kind", "BkWorSkyShared");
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

    /// <summary>Sky · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorSkyDeterministic : BrickComponent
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

        public override string ComponentKind => "BkWorSkyDeterministic";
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
            var copy = new BkWorSkyDeterministic();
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
            w.Write("kind", "BkWorSkyDeterministic");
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

    /// <summary>Sky · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorSkyIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkWorSkyIncremental";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorSkyIncremental();
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorSkyIncremental");
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            DirtyMask = r.ReadInt32("DirtyMask", 0);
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

    /// <summary>Sky · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorSkyVerified : BrickComponent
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

        public override string ComponentKind => "BkWorSkyVerified";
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
            var copy = new BkWorSkyVerified();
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
            w.Write("kind", "BkWorSkyVerified");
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

    /// <summary>NavRegion · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorNavRegionCompact : BrickComponent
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

        public override string ComponentKind => "BkWorNavRegionCompact";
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
            var copy = new BkWorNavRegionCompact();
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
            w.Write("kind", "BkWorNavRegionCompact");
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

    /// <summary>NavRegion · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorNavRegionFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkWorNavRegionFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorNavRegionFast();
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorNavRegionFast");
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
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

    /// <summary>NavRegion · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorNavRegionPooled : BrickComponent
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

        public override string ComponentKind => "BkWorNavRegionPooled";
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
            var copy = new BkWorNavRegionPooled();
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
            w.Write("kind", "BkWorNavRegionPooled");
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

    /// <summary>NavRegion · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorNavRegionBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkWorNavRegionBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorNavRegionBatched();
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorNavRegionBatched");
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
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
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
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

    /// <summary>NavRegion · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorNavRegionCached : BrickComponent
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

        public override string ComponentKind => "BkWorNavRegionCached";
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
            var copy = new BkWorNavRegionCached();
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
            w.Write("kind", "BkWorNavRegionCached");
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

    /// <summary>NavRegion · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorNavRegionStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkWorNavRegionStreamed";
        public override BrickCost EstimateCost() => new BrickCost(101, 88, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorNavRegionStreamed();
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorNavRegionStreamed");
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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

    /// <summary>NavRegion · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorNavRegionShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkWorNavRegionShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorNavRegionShared();
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorNavRegionShared");
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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

    /// <summary>NavRegion · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorNavRegionDeterministic : BrickComponent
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

        public override string ComponentKind => "BkWorNavRegionDeterministic";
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
            var copy = new BkWorNavRegionDeterministic();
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
            w.Write("kind", "BkWorNavRegionDeterministic");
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

    /// <summary>NavRegion · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorNavRegionIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkWorNavRegionIncremental";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorNavRegionIncremental();
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorNavRegionIncremental");
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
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

    /// <summary>NavRegion · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorNavRegionVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkWorNavRegionVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorNavRegionVerified();
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorNavRegionVerified");
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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
            h = h * 31 + Height.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Seed.GetHashCode();
            h = h * 31 + Budget.GetHashCode();
            h = h * 31 + Level.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Portal · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorPortalCompact : BrickComponent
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

        public override string ComponentKind => "BkWorPortalCompact";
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
            var copy = new BkWorPortalCompact();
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
            w.Write("kind", "BkWorPortalCompact");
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

    /// <summary>Portal · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorPortalFast : BrickComponent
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

        public override string ComponentKind => "BkWorPortalFast";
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
            var copy = new BkWorPortalFast();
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
            w.Write("kind", "BkWorPortalFast");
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

    /// <summary>Portal · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorPortalPooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkWorPortalPooled";
        public override BrickCost EstimateCost() => new BrickCost(84, 80, 0);

        public override void ResetToDefault()
        {
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorPortalPooled();
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorPortalPooled");
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            PoolId = r.ReadInt32("PoolId", 0);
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

    /// <summary>Portal · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorPortalBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkWorPortalBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorPortalBatched();
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorPortalBatched");
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Portal · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorPortalCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkWorPortalCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorPortalCached();
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorPortalCached");
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            CacheVersion = r.ReadInt32("CacheVersion", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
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

    /// <summary>Portal · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorPortalStreamed : BrickComponent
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

        public override string ComponentKind => "BkWorPortalStreamed";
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
            var copy = new BkWorPortalStreamed();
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
            w.Write("kind", "BkWorPortalStreamed");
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

    /// <summary>Portal · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorPortalShared : BrickComponent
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

        public override string ComponentKind => "BkWorPortalShared";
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
            var copy = new BkWorPortalShared();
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
            w.Write("kind", "BkWorPortalShared");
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

    /// <summary>Portal · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorPortalDeterministic : BrickComponent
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

        public override string ComponentKind => "BkWorPortalDeterministic";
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
            var copy = new BkWorPortalDeterministic();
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
            w.Write("kind", "BkWorPortalDeterministic");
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

    /// <summary>Portal · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorPortalIncremental : BrickComponent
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

        public override string ComponentKind => "BkWorPortalIncremental";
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
            var copy = new BkWorPortalIncremental();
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
            w.Write("kind", "BkWorPortalIncremental");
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

    /// <summary>Portal · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorPortalVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkWorPortalVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorPortalVerified();
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorPortalVerified");
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Checksum = r.ReadInt32("Checksum", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Size.GetHashCode();
            h = h * 31 + Radius.GetHashCode();
            h = h * 31 + (Tag == null ? 0 : Tag.Length);
            h = h * 31 + Height.GetHashCode();
            h = h * 31 + (Enabled ? 1 : 0);
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Streaming · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorStreamingCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkWorStreamingCompact";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorStreamingCompact();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorStreamingCompact");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Streaming · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorStreamingFast : BrickComponent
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

        public override string ComponentKind => "BkWorStreamingFast";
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
            var copy = new BkWorStreamingFast();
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
            w.Write("kind", "BkWorStreamingFast");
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

    /// <summary>Streaming · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorStreamingPooled : BrickComponent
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

        public override string ComponentKind => "BkWorStreamingPooled";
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
            var copy = new BkWorStreamingPooled();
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
            w.Write("kind", "BkWorStreamingPooled");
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

    /// <summary>Streaming · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorStreamingBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkWorStreamingBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorStreamingBatched();
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorStreamingBatched");
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            BatchSize = r.ReadInt32("BatchSize", 64);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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

    /// <summary>Streaming · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorStreamingCached : BrickComponent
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

        public override string ComponentKind => "BkWorStreamingCached";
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
            var copy = new BkWorStreamingCached();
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
            w.Write("kind", "BkWorStreamingCached");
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

    /// <summary>Streaming · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorStreamingStreamed : BrickComponent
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

        public override string ComponentKind => "BkWorStreamingStreamed";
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
            var copy = new BkWorStreamingStreamed();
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
            w.Write("kind", "BkWorStreamingStreamed");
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

    /// <summary>Streaming · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorStreamingShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkWorStreamingShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorStreamingShared();
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorStreamingShared");
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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

    /// <summary>Streaming · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorStreamingDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkWorStreamingDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorStreamingDeterministic();
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorStreamingDeterministic");
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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

    /// <summary>Streaming · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorStreamingIncremental : BrickComponent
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

        public override string ComponentKind => "BkWorStreamingIncremental";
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
            var copy = new BkWorStreamingIncremental();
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
            w.Write("kind", "BkWorStreamingIncremental");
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

    /// <summary>Streaming · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorStreamingVerified : BrickComponent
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

        public override string ComponentKind => "BkWorStreamingVerified";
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
            var copy = new BkWorStreamingVerified();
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
            w.Write("kind", "BkWorStreamingVerified");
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

}
