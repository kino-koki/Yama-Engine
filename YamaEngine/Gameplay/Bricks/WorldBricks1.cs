// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 变体策略与预算均为登记口径，代码与文档同源可核对。
using System;
using YamaEngine.Bricks;

namespace YamaEngine.Bricks.World
{
    /// <summary>Chunk · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorChunkCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkWorChunkCompact";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorChunkCompact();
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorChunkCompact");
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Chunk · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorChunkFast : BrickComponent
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

        public override string ComponentKind => "BkWorChunkFast";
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
            var copy = new BkWorChunkFast();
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
            w.Write("kind", "BkWorChunkFast");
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

    /// <summary>Chunk · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorChunkPooled : BrickComponent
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

        public override string ComponentKind => "BkWorChunkPooled";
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
            var copy = new BkWorChunkPooled();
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
            w.Write("kind", "BkWorChunkPooled");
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

    /// <summary>Chunk · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorChunkBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkWorChunkBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorChunkBatched();
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorChunkBatched");
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Chunk · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorChunkCached : BrickComponent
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

        public override string ComponentKind => "BkWorChunkCached";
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
            var copy = new BkWorChunkCached();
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
            w.Write("kind", "BkWorChunkCached");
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

    /// <summary>Chunk · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorChunkStreamed : BrickComponent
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

        public override string ComponentKind => "BkWorChunkStreamed";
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
            var copy = new BkWorChunkStreamed();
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
            w.Write("kind", "BkWorChunkStreamed");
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

    /// <summary>Chunk · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorChunkShared : BrickComponent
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

        public override string ComponentKind => "BkWorChunkShared";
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
            var copy = new BkWorChunkShared();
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
            w.Write("kind", "BkWorChunkShared");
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

    /// <summary>Chunk · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorChunkDeterministic : BrickComponent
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

        public override string ComponentKind => "BkWorChunkDeterministic";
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
            var copy = new BkWorChunkDeterministic();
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
            w.Write("kind", "BkWorChunkDeterministic");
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

    /// <summary>Chunk · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorChunkIncremental : BrickComponent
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

        public override string ComponentKind => "BkWorChunkIncremental";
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
            var copy = new BkWorChunkIncremental();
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
            w.Write("kind", "BkWorChunkIncremental");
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

    /// <summary>Chunk · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorChunkVerified : BrickComponent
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

        public override string ComponentKind => "BkWorChunkVerified";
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
            var copy = new BkWorChunkVerified();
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
            w.Write("kind", "BkWorChunkVerified");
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

    /// <summary>Tile · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorTileCompact : BrickComponent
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

        public override string ComponentKind => "BkWorTileCompact";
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
            var copy = new BkWorTileCompact();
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
            w.Write("kind", "BkWorTileCompact");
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

    /// <summary>Tile · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorTileFast : BrickComponent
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
        /// <summary>内联预算（单位 ticks，范围 0..65535）。</summary>
        public int InlineBudget = 8;

        public override string ComponentKind => "BkWorTileFast";
        public override BrickCost EstimateCost() => new BrickCost(75, 80, 24);

        public override void ResetToDefault()
        {
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            Seed = 0;
            InlineBudget = 8;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorTileFast();
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.Seed = Seed;
            copy.InlineBudget = InlineBudget;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorTileFast");
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("Seed", Seed);
            w.Write("InlineBudget", InlineBudget);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            Seed = r.ReadInt32("Seed", 0);
            InlineBudget = r.ReadInt32("InlineBudget", 8);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
            if (Size < 0f || Size > 1e6f) { reason = "Size 越界"; return false; }
            if (Radius < 0f || Radius > 1e6f) { reason = "Radius 越界"; return false; }
            if (Tag.Length > 128) { reason = "Tag 超长"; return false; }
            if (Height < -1e6f || Height > 1e6f) { reason = "Height 越界"; return false; }
            if (Seed < 0 || Seed > 1073741824) { reason = "Seed 越界"; return false; }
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

    /// <summary>Tile · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorTilePooled : BrickComponent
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

        public override string ComponentKind => "BkWorTilePooled";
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
            var copy = new BkWorTilePooled();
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
            w.Write("kind", "BkWorTilePooled");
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

    /// <summary>Tile · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorTileBatched : BrickComponent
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

        public override string ComponentKind => "BkWorTileBatched";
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
            var copy = new BkWorTileBatched();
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
            w.Write("kind", "BkWorTileBatched");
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

    /// <summary>Tile · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorTileCached : BrickComponent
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

        public override string ComponentKind => "BkWorTileCached";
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
            var copy = new BkWorTileCached();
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
            w.Write("kind", "BkWorTileCached");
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

    /// <summary>Tile · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorTileStreamed : BrickComponent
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

        public override string ComponentKind => "BkWorTileStreamed";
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
            var copy = new BkWorTileStreamed();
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
            w.Write("kind", "BkWorTileStreamed");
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

    /// <summary>Tile · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorTileShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkWorTileShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorTileShared();
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorTileShared");
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            RefCount = r.ReadInt32("RefCount", 1);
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

    /// <summary>Tile · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorTileDeterministic : BrickComponent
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
        /// <summary>固定步序号（单位 -，范围 0..1048576）。</summary>
        public int StepIndex = 0;

        public override string ComponentKind => "BkWorTileDeterministic";
        public override BrickCost EstimateCost() => new BrickCost(90, 80, 24);

        public override void ResetToDefault()
        {
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            StepIndex = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorTileDeterministic();
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.StepIndex = StepIndex;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorTileDeterministic");
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("StepIndex", StepIndex);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            StepIndex = r.ReadInt32("StepIndex", 0);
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

    /// <summary>Tile · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorTileIncremental : BrickComponent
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

        public override string ComponentKind => "BkWorTileIncremental";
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
            var copy = new BkWorTileIncremental();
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
            w.Write("kind", "BkWorTileIncremental");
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

    /// <summary>Tile · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorTileVerified : BrickComponent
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

        public override string ComponentKind => "BkWorTileVerified";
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
            var copy = new BkWorTileVerified();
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
            w.Write("kind", "BkWorTileVerified");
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

    /// <summary>Biome · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorBiomeCompact : BrickComponent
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
        /// <summary>压缩标志位（单位 -，范围 0..65535）。</summary>
        public int PackFlags = 0;

        public override string ComponentKind => "BkWorBiomeCompact";
        public override BrickCost EstimateCost() => new BrickCost(81, 80, 0);

        public override void ResetToDefault()
        {
            Budget = 16;
            Level = 0;
            Priority = 0;
            Version = 1;
            Density = 0.5f;
            Quality = 2;
            PackFlags = 0;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorBiomeCompact();
            copy.Budget = Budget;
            copy.Level = Level;
            copy.Priority = Priority;
            copy.Version = Version;
            copy.Density = Density;
            copy.Quality = Quality;
            copy.PackFlags = PackFlags;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorBiomeCompact");
            w.Write("Budget", Budget);
            w.Write("Level", Level);
            w.Write("Priority", Priority);
            w.Write("Version", Version);
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("PackFlags", PackFlags);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Budget = r.ReadInt32("Budget", 16);
            Level = r.ReadInt32("Level", 0);
            Priority = r.ReadInt32("Priority", 0);
            Version = r.ReadInt32("Version", 1);
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            PackFlags = r.ReadInt32("PackFlags", 0);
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

    /// <summary>Biome · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorBiomeFast : BrickComponent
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

        public override string ComponentKind => "BkWorBiomeFast";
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
            var copy = new BkWorBiomeFast();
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
            w.Write("kind", "BkWorBiomeFast");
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

    /// <summary>Biome · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorBiomePooled : BrickComponent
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

        public override string ComponentKind => "BkWorBiomePooled";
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
            var copy = new BkWorBiomePooled();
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
            w.Write("kind", "BkWorBiomePooled");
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

    /// <summary>Biome · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorBiomeBatched : BrickComponent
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
        /// <summary>批大小（单位 count，范围 1..65535）。</summary>
        public int BatchSize = 64;

        public override string ComponentKind => "BkWorBiomeBatched";
        public override BrickCost EstimateCost() => new BrickCost(64, 88, 0);

        public override void ResetToDefault()
        {
            Density = 0.5f;
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            BatchSize = 64;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorBiomeBatched();
            copy.Density = Density;
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.BatchSize = BatchSize;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorBiomeBatched");
            w.Write("Density", Density);
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("BatchSize", BatchSize);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Density = r.ReadSingle("Density", 0.5f);
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            BatchSize = r.ReadInt32("BatchSize", 64);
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

    /// <summary>Biome · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorBiomeCached : BrickComponent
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

        public override string ComponentKind => "BkWorBiomeCached";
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
            var copy = new BkWorBiomeCached();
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
            w.Write("kind", "BkWorBiomeCached");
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

    /// <summary>Biome · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorBiomeStreamed : BrickComponent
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

        public override string ComponentKind => "BkWorBiomeStreamed";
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
            var copy = new BkWorBiomeStreamed();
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
            w.Write("kind", "BkWorBiomeStreamed");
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

    /// <summary>Biome · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorBiomeShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkWorBiomeShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorBiomeShared();
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorBiomeShared");
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Biome · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorBiomeDeterministic : BrickComponent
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

        public override string ComponentKind => "BkWorBiomeDeterministic";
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
            var copy = new BkWorBiomeDeterministic();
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
            w.Write("kind", "BkWorBiomeDeterministic");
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

    /// <summary>Biome · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorBiomeIncremental : BrickComponent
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

        public override string ComponentKind => "BkWorBiomeIncremental";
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
            var copy = new BkWorBiomeIncremental();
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
            w.Write("kind", "BkWorBiomeIncremental");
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

    /// <summary>Biome · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorBiomeVerified : BrickComponent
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

        public override string ComponentKind => "BkWorBiomeVerified";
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
            var copy = new BkWorBiomeVerified();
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
            w.Write("kind", "BkWorBiomeVerified");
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

    /// <summary>Weather · 紧凑布局：字段裁剪为最小集，适合海量实体的内存敏感场景。</summary>
    public sealed class BkWorWeatherCompact : BrickComponent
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

        public override string ComponentKind => "BkWorWeatherCompact";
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
            var copy = new BkWorWeatherCompact();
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
            w.Write("kind", "BkWorWeatherCompact");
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

    /// <summary>Weather · 热路径优先：内联校验与顺序访问，牺牲可配置性换取热路径稳定。</summary>
    public sealed class BkWorWeatherFast : BrickComponent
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

        public override string ComponentKind => "BkWorWeatherFast";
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
            var copy = new BkWorWeatherFast();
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
            w.Write("kind", "BkWorWeatherFast");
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

    /// <summary>Weather · 池化复用：实例由 BrickPool 复用，避免逐帧托管分配。</summary>
    public sealed class BkWorWeatherPooled : BrickComponent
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

        public override string ComponentKind => "BkWorWeatherPooled";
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
            var copy = new BkWorWeatherPooled();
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
            w.Write("kind", "BkWorWeatherPooled");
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

    /// <summary>Weather · 批处理：按批合并更新，摊薄每实体调度开销。</summary>
    public sealed class BkWorWeatherBatched : BrickComponent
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

        public override string ComponentKind => "BkWorWeatherBatched";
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
            var copy = new BkWorWeatherBatched();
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
            w.Write("kind", "BkWorWeatherBatched");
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

    /// <summary>Weather · 缓存结果：缓存派生值，仅在脏标记变化时重算。</summary>
    public sealed class BkWorWeatherCached : BrickComponent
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

        public override string ComponentKind => "BkWorWeatherCached";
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
            var copy = new BkWorWeatherCached();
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
            w.Write("kind", "BkWorWeatherCached");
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

    /// <summary>Weather · 流式加载：字段按块读写，适配流式资产与分帧加载。</summary>
    public sealed class BkWorWeatherStreamed : BrickComponent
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

        public override string ComponentKind => "BkWorWeatherStreamed";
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
            var copy = new BkWorWeatherStreamed();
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
            w.Write("kind", "BkWorWeatherStreamed");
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

    /// <summary>Weather · 共享配置：多实体共享同一份只读配置，降低内存占用。</summary>
    public sealed class BkWorWeatherShared : BrickComponent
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
        /// <summary>共享引用数（单位 -，范围 0..1048576）。</summary>
        public int RefCount = 1;

        public override string ComponentKind => "BkWorWeatherShared";
        public override BrickCost EstimateCost() => new BrickCost(69, 80, 0);

        public override void ResetToDefault()
        {
            Quality = 2;
            Size = 64f;
            Radius = 128f;
            Tag = "";
            Height = 0f;
            Enabled = true;
            RefCount = 1;
            Enabled = true;
        }

        public override BrickComponent Clone()
        {
            var copy = new BkWorWeatherShared();
            copy.Quality = Quality;
            copy.Size = Size;
            copy.Radius = Radius;
            copy.Tag = Tag;
            copy.Height = Height;
            copy.Enabled = Enabled;
            copy.RefCount = RefCount;
            copy.Enabled = Enabled;
            return copy;
        }

        public override void SerializeTo(BrickWriter w)
        {
            w.Write("kind", "BkWorWeatherShared");
            w.Write("Quality", Quality);
            w.Write("Size", Size);
            w.Write("Radius", Radius);
            w.Write("Tag", Tag);
            w.Write("Height", Height);
            w.Write("Enabled", Enabled);
            w.Write("RefCount", RefCount);
        }

        public override void DeserializeFrom(BrickReader r)
        {
            Quality = r.ReadInt32("Quality", 2);
            Size = r.ReadSingle("Size", 64f);
            Radius = r.ReadSingle("Radius", 128f);
            Tag = r.ReadString("Tag", "");
            Height = r.ReadSingle("Height", 0f);
            Enabled = r.ReadBool("Enabled", true);
            RefCount = r.ReadInt32("RefCount", 1);
        }

        public override bool Validate(out string reason)
        {
            reason = "";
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

    /// <summary>Weather · 确定性：固定步长与定点顺序，用于回放与网络同步。</summary>
    public sealed class BkWorWeatherDeterministic : BrickComponent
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

        public override string ComponentKind => "BkWorWeatherDeterministic";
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
            var copy = new BkWorWeatherDeterministic();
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
            w.Write("kind", "BkWorWeatherDeterministic");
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

    /// <summary>Weather · 增量更新：只处理变更集，避免全量遍历。</summary>
    public sealed class BkWorWeatherIncremental : BrickComponent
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

        public override string ComponentKind => "BkWorWeatherIncremental";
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
            var copy = new BkWorWeatherIncremental();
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
            w.Write("kind", "BkWorWeatherIncremental");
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

    /// <summary>Weather · 强校验：逐字段范围与一致性校验，用于编辑器与调试构建。</summary>
    public sealed class BkWorWeatherVerified : BrickComponent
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

        public override string ComponentKind => "BkWorWeatherVerified";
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
            var copy = new BkWorWeatherVerified();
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
            w.Write("kind", "BkWorWeatherVerified");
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
