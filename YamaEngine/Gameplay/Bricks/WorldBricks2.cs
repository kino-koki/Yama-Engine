// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.World
{
    /// <summary>TimeOfDay · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorTimeOfDayCompact : BrickComponent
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

        public override string ComponentKind => "BkWorTimeOfDayCompact";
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
            var copy = new BkWorTimeOfDayCompact();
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
            w.Write("kind", "BkWorTimeOfDayCompact");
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

    /// <summary>TimeOfDay · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorTimeOfDayFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkWorTimeOfDayFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorTimeOfDayFast();
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorTimeOfDayFast");
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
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

    /// <summary>TimeOfDay · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorTimeOfDayPooled : BrickComponent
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

        public override string ComponentKind => "BkWorTimeOfDayPooled";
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
            var copy = new BkWorTimeOfDayPooled();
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
            w.Write("kind", "BkWorTimeOfDayPooled");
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

    /// <summary>TimeOfDay · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorTimeOfDayBatched : BrickComponent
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

        public override string ComponentKind => "BkWorTimeOfDayBatched";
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
            var copy = new BkWorTimeOfDayBatched();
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
            w.Write("kind", "BkWorTimeOfDayBatched");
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

    /// <summary>TimeOfDay · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorTimeOfDayCached : BrickComponent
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

        public override string ComponentKind => "BkWorTimeOfDayCached";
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
            var copy = new BkWorTimeOfDayCached();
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
            w.Write("kind", "BkWorTimeOfDayCached");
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

    /// <summary>TimeOfDay · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorTimeOfDayStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkWorTimeOfDayStreamed";
        public override BrickCost EstimateCost() => new BrickCost(101, 88, 24);

        public override void ResetToDefault()
        {
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorTimeOfDayStreamed();
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorTimeOfDayStreamed");
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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

    /// <summary>TimeOfDay · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorTimeOfDayShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkWorTimeOfDayShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorTimeOfDayShared();
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorTimeOfDayShared");
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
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
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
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

    /// <summary>TimeOfDay · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorTimeOfDayDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkWorTimeOfDayDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorTimeOfDayDeterministic();
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorTimeOfDayDeterministic");
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>TimeOfDay · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorTimeOfDayIncremental : BrickComponent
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
        /// <summary>脏位掩码（单位 -，范围 0..1048576）。</summary>
        public int DirtyMask = 0;

        public override string ComponentKind => "BkWorTimeOfDayIncremental";
        public override BrickCost EstimateCost() => new BrickCost(71, 80, 24);

        public override void ResetToDefault()
        {
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            DirtyMask = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorTimeOfDayIncremental();
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.DirtyMask = DirtyMask;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorTimeOfDayIncremental");
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("DirtyMask", DirtyMask);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            DirtyMask = r.ReadInt32("DirtyMask", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Quality < 0 || Quality > 4) { reason = "Quality 越界"; return false; }
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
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

    /// <summary>TimeOfDay · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorTimeOfDayVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkWorTimeOfDayVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorTimeOfDayVerified();
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorTimeOfDayVerified");
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Budget.GetHashCode();
            h = h * 31 + Level.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Density.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Terrain · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorTerrainCompact : BrickComponent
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

        public override string ComponentKind => "BkWorTerrainCompact";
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
            var copy = new BkWorTerrainCompact();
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
            w.Write("kind", "BkWorTerrainCompact");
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

    /// <summary>Terrain · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorTerrainFast : BrickComponent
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

        public override string ComponentKind => "BkWorTerrainFast";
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
            var copy = new BkWorTerrainFast();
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
            w.Write("kind", "BkWorTerrainFast");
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

    /// <summary>Terrain · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorTerrainPooled : BrickComponent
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

        public override string ComponentKind => "BkWorTerrainPooled";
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
            var copy = new BkWorTerrainPooled();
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
            w.Write("kind", "BkWorTerrainPooled");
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

    /// <summary>Terrain · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorTerrainBatched : BrickComponent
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

        public override string ComponentKind => "BkWorTerrainBatched";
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
            var copy = new BkWorTerrainBatched();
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
            w.Write("kind", "BkWorTerrainBatched");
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

    /// <summary>Terrain · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorTerrainCached : BrickComponent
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

        public override string ComponentKind => "BkWorTerrainCached";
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
            var copy = new BkWorTerrainCached();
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
            w.Write("kind", "BkWorTerrainCached");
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

    /// <summary>Terrain · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorTerrainStreamed : BrickComponent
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
        /// <summary>块大小（单位 bytes，范围 0..1048576）。</summary>
        public int ChunkBytes = 4096;

        public override string ComponentKind => "BkWorTerrainStreamed";
        public override BrickCost EstimateCost() => new BrickCost(101, 88, 24);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            ChunkBytes = 4096;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorTerrainStreamed();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.ChunkBytes = ChunkBytes;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorTerrainStreamed");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("ChunkBytes", ChunkBytes);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            ChunkBytes = r.ReadInt32("ChunkBytes", 4096);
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

    /// <summary>Terrain · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorTerrainShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkWorTerrainShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorTerrainShared();
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorTerrainShared");
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Terrain · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorTerrainDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkWorTerrainDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorTerrainDeterministic();
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorTerrainDeterministic");
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            StepIndex = r.ReadInt32("StepIndex", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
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

    /// <summary>Terrain · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorTerrainIncremental : BrickComponent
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

        public override string ComponentKind => "BkWorTerrainIncremental";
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
            var copy = new BkWorTerrainIncremental();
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
            w.Write("kind", "BkWorTerrainIncremental");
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

    /// <summary>Terrain · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorTerrainVerified : BrickComponent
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

        public override string ComponentKind => "BkWorTerrainVerified";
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
            var copy = new BkWorTerrainVerified();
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
            w.Write("kind", "BkWorTerrainVerified");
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

    /// <summary>Foliage · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorFoliageCompact : BrickComponent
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

        public override string ComponentKind => "BkWorFoliageCompact";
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
            var copy = new BkWorFoliageCompact();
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
            w.Write("kind", "BkWorFoliageCompact");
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

    /// <summary>Foliage · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorFoliageFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkWorFoliageFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorFoliageFast();
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorFoliageFast");
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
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
            if (Density < 0f || Density > 1f) { reason = "Density 越界"; return false; }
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

    /// <summary>Foliage · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorFoliagePooled : BrickComponent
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
        /// <summary>池编号（单位 -，范围 0..4096）。</summary>
        public int PoolId = 0;

        public override string ComponentKind => "BkWorFoliagePooled";
        public override BrickCost EstimateCost() => new BrickCost(84, 80, 0);

        public override void ResetToDefault()
        {
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            PoolId = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorFoliagePooled();
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.PoolId = PoolId;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorFoliagePooled");
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("PoolId", PoolId);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            PoolId = r.ReadInt32("PoolId", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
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

    /// <summary>Foliage · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorFoliageBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkWorFoliageBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorFoliageBatched();
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorFoliageBatched");
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Foliage · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorFoliageCached : BrickComponent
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
        /// <summary>缓存版本（单位 -，范围 0..65535）。</summary>
        public int CacheVersion = 0;

        public override string ComponentKind => "BkWorFoliageCached";
        public override BrickCost EstimateCost() => new BrickCost(100, 88, 24);

        public override void ResetToDefault()
        {
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            CacheVersion = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorFoliageCached();
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.CacheVersion = CacheVersion;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorFoliageCached");
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("CacheVersion", CacheVersion);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            CacheVersion = r.ReadInt32("CacheVersion", 0);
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

    /// <summary>Foliage · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorFoliageStreamed : BrickComponent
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

        public override string ComponentKind => "BkWorFoliageStreamed";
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
            var copy = new BkWorFoliageStreamed();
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
            w.Write("kind", "BkWorFoliageStreamed");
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

    /// <summary>Foliage · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorFoliageShared : BrickComponent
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

        public override string ComponentKind => "BkWorFoliageShared";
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
            var copy = new BkWorFoliageShared();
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
            w.Write("kind", "BkWorFoliageShared");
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

    /// <summary>Foliage · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorFoliageDeterministic : BrickComponent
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

        public override string ComponentKind => "BkWorFoliageDeterministic";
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
            var copy = new BkWorFoliageDeterministic();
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
            w.Write("kind", "BkWorFoliageDeterministic");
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

    /// <summary>Foliage · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorFoliageIncremental : BrickComponent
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

        public override string ComponentKind => "BkWorFoliageIncremental";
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
            var copy = new BkWorFoliageIncremental();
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
            w.Write("kind", "BkWorFoliageIncremental");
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

    /// <summary>Foliage · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorFoliageVerified : BrickComponent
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
        /// <summary>字段校验和（单位 -，范围 0..1073741824）。</summary>
        public int Checksum = 0;

        public override string ComponentKind => "BkWorFoliageVerified";
        public override BrickCost EstimateCost() => new BrickCost(116, 80, 24);

        public override void ResetToDefault()
        {
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Checksum = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorFoliageVerified();
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Checksum = Checksum;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorFoliageVerified");
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Checksum", Checksum);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Checksum = r.ReadInt32("Checksum", 0);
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
            h = h * 31 + Budget.GetHashCode();
            h = h * 31 + Level.GetHashCode();
            h = h * 31 + Priority.GetHashCode();
            h = h * 31 + Version.GetHashCode();
            h = h * 31 + Density.GetHashCode();
            h = h * 31 + Quality.GetHashCode();
            h = h * 31 + Checksum.GetHashCode();
            return h;
        }

        /// <summary>登记预算字段数，供预算台账核对。</summary>
        public int FieldCount => 7;
    }

    /// <summary>Water · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorWaterCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkWorWaterCompact";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Height = 0f;
            Enabled = true;
            Seed = 0;
            Budget = 16;
            Level = 0;
            Priority = 0;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorWaterCompact();
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorWaterCompact");
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            PackFlags = r.ReadInt32("PackFlags", 0);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
            if (Budget < 1 || Budget > 65535) { reason = "Budget 越界"; return false; }
            if (Level < 0 || Level > 1024) { reason = "Level 越界"; return false; }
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

    /// <summary>Water · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorWaterFast : BrickComponent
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

        public override string ComponentKind => "BkWorWaterFast";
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
            var copy = new BkWorWaterFast();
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
            w.Write("kind", "BkWorWaterFast");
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

    /// <summary>Water · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorWaterPooled : BrickComponent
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

        public override string ComponentKind => "BkWorWaterPooled";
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
            var copy = new BkWorWaterPooled();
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
            w.Write("kind", "BkWorWaterPooled");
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

    /// <summary>Water · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorWaterBatched : BrickComponent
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

        public override string ComponentKind => "BkWorWaterBatched";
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
            var copy = new BkWorWaterBatched();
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
            w.Write("kind", "BkWorWaterBatched");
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

    /// <summary>Water · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorWaterCached : BrickComponent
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

        public override string ComponentKind => "BkWorWaterCached";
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
            var copy = new BkWorWaterCached();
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
            w.Write("kind", "BkWorWaterCached");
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

    /// <summary>Water · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorWaterStreamed : BrickComponent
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

        public override string ComponentKind => "BkWorWaterStreamed";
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
            var copy = new BkWorWaterStreamed();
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
            w.Write("kind", "BkWorWaterStreamed");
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

    /// <summary>Water · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorWaterShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkWorWaterShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorWaterShared();
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorWaterShared");
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Water · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorWaterDeterministic : BrickComponent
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

        public override string ComponentKind => "BkWorWaterDeterministic";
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
            var copy = new BkWorWaterDeterministic();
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
            w.Write("kind", "BkWorWaterDeterministic");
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

    /// <summary>Water · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorWaterIncremental : BrickComponent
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

        public override string ComponentKind => "BkWorWaterIncremental";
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
            var copy = new BkWorWaterIncremental();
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
            w.Write("kind", "BkWorWaterIncremental");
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

    /// <summary>Water · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorWaterVerified : BrickComponent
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

        public override string ComponentKind => "BkWorWaterVerified";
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
            var copy = new BkWorWaterVerified();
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
            w.Write("kind", "BkWorWaterVerified");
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

}
