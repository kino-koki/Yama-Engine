# 组件目录 · World

> 200 个组件，命名空间 `YamaEngine.Bricks.World`。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 本域组件索引

| # | 组件 | 概念 | 变体 | 登记 ticks |
| ---: | --- | --- | --- | ---: |
| 1 | `BkWorChunkCompact` | Chunk | 紧凑布局 | 81 |
| 2 | `BkWorChunkFast` | Chunk | 热路径优先 | 75 |
| 3 | `BkWorChunkPooled` | Chunk | 池化复用 | 84 |
| 4 | `BkWorChunkBatched` | Chunk | 批处理 | 64 |
| 5 | `BkWorChunkCached` | Chunk | 缓存结果 | 100 |
| 6 | `BkWorChunkStreamed` | Chunk | 流式加载 | 101 |
| 7 | `BkWorChunkShared` | Chunk | 共享配置 | 69 |
| 8 | `BkWorChunkDeterministic` | Chunk | 确定性 | 90 |
| 9 | `BkWorChunkIncremental` | Chunk | 增量更新 | 71 |
| 10 | `BkWorChunkVerified` | Chunk | 强校验 | 116 |
| 11 | `BkWorTileCompact` | Tile | 紧凑布局 | 81 |
| 12 | `BkWorTileFast` | Tile | 热路径优先 | 75 |
| 13 | `BkWorTilePooled` | Tile | 池化复用 | 84 |
| 14 | `BkWorTileBatched` | Tile | 批处理 | 64 |
| 15 | `BkWorTileCached` | Tile | 缓存结果 | 100 |
| 16 | `BkWorTileStreamed` | Tile | 流式加载 | 101 |
| 17 | `BkWorTileShared` | Tile | 共享配置 | 69 |
| 18 | `BkWorTileDeterministic` | Tile | 确定性 | 90 |
| 19 | `BkWorTileIncremental` | Tile | 增量更新 | 71 |
| 20 | `BkWorTileVerified` | Tile | 强校验 | 116 |
| 21 | `BkWorBiomeCompact` | Biome | 紧凑布局 | 81 |
| 22 | `BkWorBiomeFast` | Biome | 热路径优先 | 75 |
| 23 | `BkWorBiomePooled` | Biome | 池化复用 | 84 |
| 24 | `BkWorBiomeBatched` | Biome | 批处理 | 64 |
| 25 | `BkWorBiomeCached` | Biome | 缓存结果 | 100 |
| 26 | `BkWorBiomeStreamed` | Biome | 流式加载 | 101 |
| 27 | `BkWorBiomeShared` | Biome | 共享配置 | 69 |
| 28 | `BkWorBiomeDeterministic` | Biome | 确定性 | 90 |
| 29 | `BkWorBiomeIncremental` | Biome | 增量更新 | 71 |
| 30 | `BkWorBiomeVerified` | Biome | 强校验 | 116 |
| 31 | `BkWorWeatherCompact` | Weather | 紧凑布局 | 81 |
| 32 | `BkWorWeatherFast` | Weather | 热路径优先 | 75 |
| 33 | `BkWorWeatherPooled` | Weather | 池化复用 | 84 |
| 34 | `BkWorWeatherBatched` | Weather | 批处理 | 64 |
| 35 | `BkWorWeatherCached` | Weather | 缓存结果 | 100 |
| 36 | `BkWorWeatherStreamed` | Weather | 流式加载 | 101 |
| 37 | `BkWorWeatherShared` | Weather | 共享配置 | 69 |
| 38 | `BkWorWeatherDeterministic` | Weather | 确定性 | 90 |
| 39 | `BkWorWeatherIncremental` | Weather | 增量更新 | 71 |
| 40 | `BkWorWeatherVerified` | Weather | 强校验 | 116 |
| 41 | `BkWorTimeOfDayCompact` | TimeOfDay | 紧凑布局 | 81 |
| 42 | `BkWorTimeOfDayFast` | TimeOfDay | 热路径优先 | 75 |
| 43 | `BkWorTimeOfDayPooled` | TimeOfDay | 池化复用 | 84 |
| 44 | `BkWorTimeOfDayBatched` | TimeOfDay | 批处理 | 64 |
| 45 | `BkWorTimeOfDayCached` | TimeOfDay | 缓存结果 | 100 |
| 46 | `BkWorTimeOfDayStreamed` | TimeOfDay | 流式加载 | 101 |
| 47 | `BkWorTimeOfDayShared` | TimeOfDay | 共享配置 | 69 |
| 48 | `BkWorTimeOfDayDeterministic` | TimeOfDay | 确定性 | 90 |
| 49 | `BkWorTimeOfDayIncremental` | TimeOfDay | 增量更新 | 71 |
| 50 | `BkWorTimeOfDayVerified` | TimeOfDay | 强校验 | 116 |
| 51 | `BkWorTerrainCompact` | Terrain | 紧凑布局 | 81 |
| 52 | `BkWorTerrainFast` | Terrain | 热路径优先 | 75 |
| 53 | `BkWorTerrainPooled` | Terrain | 池化复用 | 84 |
| 54 | `BkWorTerrainBatched` | Terrain | 批处理 | 64 |
| 55 | `BkWorTerrainCached` | Terrain | 缓存结果 | 100 |
| 56 | `BkWorTerrainStreamed` | Terrain | 流式加载 | 101 |
| 57 | `BkWorTerrainShared` | Terrain | 共享配置 | 69 |
| 58 | `BkWorTerrainDeterministic` | Terrain | 确定性 | 90 |
| 59 | `BkWorTerrainIncremental` | Terrain | 增量更新 | 71 |
| 60 | `BkWorTerrainVerified` | Terrain | 强校验 | 116 |
| 61 | `BkWorFoliageCompact` | Foliage | 紧凑布局 | 81 |
| 62 | `BkWorFoliageFast` | Foliage | 热路径优先 | 75 |
| 63 | `BkWorFoliagePooled` | Foliage | 池化复用 | 84 |
| 64 | `BkWorFoliageBatched` | Foliage | 批处理 | 64 |
| 65 | `BkWorFoliageCached` | Foliage | 缓存结果 | 100 |
| 66 | `BkWorFoliageStreamed` | Foliage | 流式加载 | 101 |
| 67 | `BkWorFoliageShared` | Foliage | 共享配置 | 69 |
| 68 | `BkWorFoliageDeterministic` | Foliage | 确定性 | 90 |
| 69 | `BkWorFoliageIncremental` | Foliage | 增量更新 | 71 |
| 70 | `BkWorFoliageVerified` | Foliage | 强校验 | 116 |
| 71 | `BkWorWaterCompact` | Water | 紧凑布局 | 81 |
| 72 | `BkWorWaterFast` | Water | 热路径优先 | 75 |
| 73 | `BkWorWaterPooled` | Water | 池化复用 | 84 |
| 74 | `BkWorWaterBatched` | Water | 批处理 | 64 |
| 75 | `BkWorWaterCached` | Water | 缓存结果 | 100 |
| 76 | `BkWorWaterStreamed` | Water | 流式加载 | 101 |
| 77 | `BkWorWaterShared` | Water | 共享配置 | 69 |
| 78 | `BkWorWaterDeterministic` | Water | 确定性 | 90 |
| 79 | `BkWorWaterIncremental` | Water | 增量更新 | 71 |
| 80 | `BkWorWaterVerified` | Water | 强校验 | 116 |
| 81 | `BkWorSkyCompact` | Sky | 紧凑布局 | 81 |
| 82 | `BkWorSkyFast` | Sky | 热路径优先 | 75 |
| 83 | `BkWorSkyPooled` | Sky | 池化复用 | 84 |
| 84 | `BkWorSkyBatched` | Sky | 批处理 | 64 |
| 85 | `BkWorSkyCached` | Sky | 缓存结果 | 100 |
| 86 | `BkWorSkyStreamed` | Sky | 流式加载 | 101 |
| 87 | `BkWorSkyShared` | Sky | 共享配置 | 69 |
| 88 | `BkWorSkyDeterministic` | Sky | 确定性 | 90 |
| 89 | `BkWorSkyIncremental` | Sky | 增量更新 | 71 |
| 90 | `BkWorSkyVerified` | Sky | 强校验 | 116 |
| 91 | `BkWorNavRegionCompact` | NavRegion | 紧凑布局 | 81 |
| 92 | `BkWorNavRegionFast` | NavRegion | 热路径优先 | 75 |
| 93 | `BkWorNavRegionPooled` | NavRegion | 池化复用 | 84 |
| 94 | `BkWorNavRegionBatched` | NavRegion | 批处理 | 64 |
| 95 | `BkWorNavRegionCached` | NavRegion | 缓存结果 | 100 |
| 96 | `BkWorNavRegionStreamed` | NavRegion | 流式加载 | 101 |
| 97 | `BkWorNavRegionShared` | NavRegion | 共享配置 | 69 |
| 98 | `BkWorNavRegionDeterministic` | NavRegion | 确定性 | 90 |
| 99 | `BkWorNavRegionIncremental` | NavRegion | 增量更新 | 71 |
| 100 | `BkWorNavRegionVerified` | NavRegion | 强校验 | 116 |
| 101 | `BkWorPortalCompact` | Portal | 紧凑布局 | 81 |
| 102 | `BkWorPortalFast` | Portal | 热路径优先 | 75 |
| 103 | `BkWorPortalPooled` | Portal | 池化复用 | 84 |
| 104 | `BkWorPortalBatched` | Portal | 批处理 | 64 |
| 105 | `BkWorPortalCached` | Portal | 缓存结果 | 100 |
| 106 | `BkWorPortalStreamed` | Portal | 流式加载 | 101 |
| 107 | `BkWorPortalShared` | Portal | 共享配置 | 69 |
| 108 | `BkWorPortalDeterministic` | Portal | 确定性 | 90 |
| 109 | `BkWorPortalIncremental` | Portal | 增量更新 | 71 |
| 110 | `BkWorPortalVerified` | Portal | 强校验 | 116 |
| 111 | `BkWorStreamingCompact` | Streaming | 紧凑布局 | 81 |
| 112 | `BkWorStreamingFast` | Streaming | 热路径优先 | 75 |
| 113 | `BkWorStreamingPooled` | Streaming | 池化复用 | 84 |
| 114 | `BkWorStreamingBatched` | Streaming | 批处理 | 64 |
| 115 | `BkWorStreamingCached` | Streaming | 缓存结果 | 100 |
| 116 | `BkWorStreamingStreamed` | Streaming | 流式加载 | 101 |
| 117 | `BkWorStreamingShared` | Streaming | 共享配置 | 69 |
| 118 | `BkWorStreamingDeterministic` | Streaming | 确定性 | 90 |
| 119 | `BkWorStreamingIncremental` | Streaming | 增量更新 | 71 |
| 120 | `BkWorStreamingVerified` | Streaming | 强校验 | 116 |
| 121 | `BkWorLightProbeCompact` | LightProbe | 紧凑布局 | 81 |
| 122 | `BkWorLightProbeFast` | LightProbe | 热路径优先 | 75 |
| 123 | `BkWorLightProbePooled` | LightProbe | 池化复用 | 84 |
| 124 | `BkWorLightProbeBatched` | LightProbe | 批处理 | 64 |
| 125 | `BkWorLightProbeCached` | LightProbe | 缓存结果 | 100 |
| 126 | `BkWorLightProbeStreamed` | LightProbe | 流式加载 | 101 |
| 127 | `BkWorLightProbeShared` | LightProbe | 共享配置 | 69 |
| 128 | `BkWorLightProbeDeterministic` | LightProbe | 确定性 | 90 |
| 129 | `BkWorLightProbeIncremental` | LightProbe | 增量更新 | 71 |
| 130 | `BkWorLightProbeVerified` | LightProbe | 强校验 | 116 |
| 131 | `BkWorZoneCompact` | Zone | 紧凑布局 | 81 |
| 132 | `BkWorZoneFast` | Zone | 热路径优先 | 75 |
| 133 | `BkWorZonePooled` | Zone | 池化复用 | 84 |
| 134 | `BkWorZoneBatched` | Zone | 批处理 | 64 |
| 135 | `BkWorZoneCached` | Zone | 缓存结果 | 100 |
| 136 | `BkWorZoneStreamed` | Zone | 流式加载 | 101 |
| 137 | `BkWorZoneShared` | Zone | 共享配置 | 69 |
| 138 | `BkWorZoneDeterministic` | Zone | 确定性 | 90 |
| 139 | `BkWorZoneIncremental` | Zone | 增量更新 | 71 |
| 140 | `BkWorZoneVerified` | Zone | 强校验 | 116 |
| 141 | `BkWorLandmarkCompact` | Landmark | 紧凑布局 | 81 |
| 142 | `BkWorLandmarkFast` | Landmark | 热路径优先 | 75 |
| 143 | `BkWorLandmarkPooled` | Landmark | 池化复用 | 84 |
| 144 | `BkWorLandmarkBatched` | Landmark | 批处理 | 64 |
| 145 | `BkWorLandmarkCached` | Landmark | 缓存结果 | 100 |
| 146 | `BkWorLandmarkStreamed` | Landmark | 流式加载 | 101 |
| 147 | `BkWorLandmarkShared` | Landmark | 共享配置 | 69 |
| 148 | `BkWorLandmarkDeterministic` | Landmark | 确定性 | 90 |
| 149 | `BkWorLandmarkIncremental` | Landmark | 增量更新 | 71 |
| 150 | `BkWorLandmarkVerified` | Landmark | 强校验 | 116 |
| 151 | `BkWorResourceCompact` | Resource | 紧凑布局 | 81 |
| 152 | `BkWorResourceFast` | Resource | 热路径优先 | 75 |
| 153 | `BkWorResourcePooled` | Resource | 池化复用 | 84 |
| 154 | `BkWorResourceBatched` | Resource | 批处理 | 64 |
| 155 | `BkWorResourceCached` | Resource | 缓存结果 | 100 |
| 156 | `BkWorResourceStreamed` | Resource | 流式加载 | 101 |
| 157 | `BkWorResourceShared` | Resource | 共享配置 | 69 |
| 158 | `BkWorResourceDeterministic` | Resource | 确定性 | 90 |
| 159 | `BkWorResourceIncremental` | Resource | 增量更新 | 71 |
| 160 | `BkWorResourceVerified` | Resource | 强校验 | 116 |
| 161 | `BkWorSettlementCompact` | Settlement | 紧凑布局 | 81 |
| 162 | `BkWorSettlementFast` | Settlement | 热路径优先 | 75 |
| 163 | `BkWorSettlementPooled` | Settlement | 池化复用 | 84 |
| 164 | `BkWorSettlementBatched` | Settlement | 批处理 | 64 |
| 165 | `BkWorSettlementCached` | Settlement | 缓存结果 | 100 |
| 166 | `BkWorSettlementStreamed` | Settlement | 流式加载 | 101 |
| 167 | `BkWorSettlementShared` | Settlement | 共享配置 | 69 |
| 168 | `BkWorSettlementDeterministic` | Settlement | 确定性 | 90 |
| 169 | `BkWorSettlementIncremental` | Settlement | 增量更新 | 71 |
| 170 | `BkWorSettlementVerified` | Settlement | 强校验 | 116 |
| 171 | `BkWorPathCompact` | Path | 紧凑布局 | 81 |
| 172 | `BkWorPathFast` | Path | 热路径优先 | 75 |
| 173 | `BkWorPathPooled` | Path | 池化复用 | 84 |
| 174 | `BkWorPathBatched` | Path | 批处理 | 64 |
| 175 | `BkWorPathCached` | Path | 缓存结果 | 100 |
| 176 | `BkWorPathStreamed` | Path | 流式加载 | 101 |
| 177 | `BkWorPathShared` | Path | 共享配置 | 69 |
| 178 | `BkWorPathDeterministic` | Path | 确定性 | 90 |
| 179 | `BkWorPathIncremental` | Path | 增量更新 | 71 |
| 180 | `BkWorPathVerified` | Path | 强校验 | 116 |
| 181 | `BkWorBoundaryCompact` | Boundary | 紧凑布局 | 81 |
| 182 | `BkWorBoundaryFast` | Boundary | 热路径优先 | 75 |
| 183 | `BkWorBoundaryPooled` | Boundary | 池化复用 | 84 |
| 184 | `BkWorBoundaryBatched` | Boundary | 批处理 | 64 |
| 185 | `BkWorBoundaryCached` | Boundary | 缓存结果 | 100 |
| 186 | `BkWorBoundaryStreamed` | Boundary | 流式加载 | 101 |
| 187 | `BkWorBoundaryShared` | Boundary | 共享配置 | 69 |
| 188 | `BkWorBoundaryDeterministic` | Boundary | 确定性 | 90 |
| 189 | `BkWorBoundaryIncremental` | Boundary | 增量更新 | 71 |
| 190 | `BkWorBoundaryVerified` | Boundary | 强校验 | 116 |
| 191 | `BkWorSeedCompact` | Seed | 紧凑布局 | 81 |
| 192 | `BkWorSeedFast` | Seed | 热路径优先 | 75 |
| 193 | `BkWorSeedPooled` | Seed | 池化复用 | 84 |
| 194 | `BkWorSeedBatched` | Seed | 批处理 | 64 |
| 195 | `BkWorSeedCached` | Seed | 缓存结果 | 100 |
| 196 | `BkWorSeedStreamed` | Seed | 流式加载 | 101 |
| 197 | `BkWorSeedShared` | Seed | 共享配置 | 69 |
| 198 | `BkWorSeedDeterministic` | Seed | 确定性 | 90 |
| 199 | `BkWorSeedIncremental` | Seed | 增量更新 | 71 |
| 200 | `BkWorSeedVerified` | Seed | 强校验 | 116 |

## 逐组件规格

### `BkWorChunkCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Chunk / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`257420702347146`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorChunkCompact
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorChunkFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Chunk / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`47271880594433`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorChunkFast
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorChunkPooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Chunk / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`174406176072104`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorChunkPooled
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorChunkBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Chunk / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`60120621309086`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorChunkBatched
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorChunkCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Chunk / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`277159565410955`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorChunkCached
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorChunkStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Chunk / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`27180171170179`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorChunkStreamed
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorChunkShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Chunk / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`8716806201312`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorChunkShared
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorChunkDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Chunk / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`119565082699999`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorChunkDeterministic
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorChunkIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Chunk / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`69330651705423`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorChunkIncremental
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorChunkVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Chunk / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`107746718957364`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorChunkVerified
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTileCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Tile / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`78870984328603`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTileCompact
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTileFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Tile / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`182144808707208`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTileFast
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTilePooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Tile / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`105249236522330`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTilePooled
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTileBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Tile / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`226105369849497`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTileBatched
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTileCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Tile / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`27125504321581`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTileCached
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTileStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Tile / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`134974388251080`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTileStreamed
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTileShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Tile / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`22508488638834`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTileShared
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTileDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Tile / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`101476291608203`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTileDeterministic
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTileIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Tile / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`192798531037000`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTileIncremental
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTileVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Tile / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`54911310619022`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTileVerified
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBiomeCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Biome / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`271327750389762`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBiomeCompact
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBiomeFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Biome / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`200097635279140`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBiomeFast
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBiomePooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Biome / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`369451918825`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBiomePooled
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBiomeBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Biome / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`41216450653646`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBiomeBatched
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBiomeCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Biome / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`268378193869675`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBiomeCached
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBiomeStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Biome / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`13123128228984`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBiomeStreamed
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBiomeShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Biome / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`7700200271695`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBiomeShared
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBiomeDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Biome / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`37471816064031`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBiomeDeterministic
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBiomeIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Biome / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`58356265360140`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBiomeIncremental
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBiomeVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Biome / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`175207502335265`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBiomeVerified
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWeatherCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Weather / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`262093648145566`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWeatherCompact
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWeatherFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Weather / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`104414072277970`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWeatherFast
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWeatherPooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Weather / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`223250574120245`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWeatherPooled
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWeatherBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Weather / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`260560942088770`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWeatherBatched
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWeatherCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Weather / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`266718984058473`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWeatherCached
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWeatherStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Weather / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`221140859701684`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWeatherStreamed
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWeatherShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Weather / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`235127334088531`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWeatherShared
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWeatherDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Weather / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`159211957194617`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWeatherDeterministic
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWeatherIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Weather / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`212938478108216`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWeatherIncremental
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWeatherVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Weather / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`225863005384952`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWeatherVerified
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTimeOfDayCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：TimeOfDay / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`124690989785549`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTimeOfDayCompact
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTimeOfDayFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：TimeOfDay / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`60896169075185`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTimeOfDayFast
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTimeOfDayPooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：TimeOfDay / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`145715987412112`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTimeOfDayPooled
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTimeOfDayBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：TimeOfDay / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`28587974433072`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTimeOfDayBatched
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTimeOfDayCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：TimeOfDay / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`233121441298964`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTimeOfDayCached
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTimeOfDayStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：TimeOfDay / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`154452731917311`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTimeOfDayStreamed
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTimeOfDayShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：TimeOfDay / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`27149976596017`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTimeOfDayShared
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTimeOfDayDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：TimeOfDay / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`56829798908466`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTimeOfDayDeterministic
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTimeOfDayIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：TimeOfDay / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`53205454423951`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTimeOfDayIncremental
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTimeOfDayVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：TimeOfDay / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`114415224626370`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTimeOfDayVerified
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTerrainCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Terrain / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`6862765455872`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTerrainCompact
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTerrainFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Terrain / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`42166075683298`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTerrainFast
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTerrainPooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Terrain / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`164006780672654`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTerrainPooled
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTerrainBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Terrain / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`32146821315295`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTerrainBatched
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTerrainCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Terrain / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`185430551018167`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTerrainCached
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTerrainStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Terrain / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`240381139014964`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTerrainStreamed
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTerrainShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Terrain / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`133926736197707`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTerrainShared
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTerrainDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Terrain / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`227742291281501`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTerrainDeterministic
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTerrainIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Terrain / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`202744061598058`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTerrainIncremental
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorTerrainVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Terrain / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`247501112640550`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorTerrainVerified
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorFoliageCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Foliage / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`66227339620267`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorFoliageCompact
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorFoliageFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Foliage / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`61948595043601`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorFoliageFast
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorFoliagePooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Foliage / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`259519034963177`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorFoliagePooled
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorFoliageBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Foliage / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`141998928885244`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorFoliageBatched
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorFoliageCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Foliage / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`263614311390369`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorFoliageCached
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorFoliageStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Foliage / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`236571829856244`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorFoliageStreamed
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorFoliageShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Foliage / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`103100382988402`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorFoliageShared
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorFoliageDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Foliage / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`242863845049936`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorFoliageDeterministic
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorFoliageIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Foliage / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`246520957933248`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorFoliageIncremental
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorFoliageVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Foliage / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`254344233018054`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorFoliageVerified
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWaterCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Water / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`22366754735451`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWaterCompact
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWaterFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Water / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`9351728932726`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWaterFast
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWaterPooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Water / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`167657958138109`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWaterPooled
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWaterBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Water / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`161899725988558`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWaterBatched
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWaterCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Water / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`85886010086782`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWaterCached
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWaterStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Water / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`236010917923020`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWaterStreamed
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWaterShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Water / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`95025821240063`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWaterShared
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWaterDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Water / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`121797956339455`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWaterDeterministic
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWaterIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Water / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`260789274460474`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWaterIncremental
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorWaterVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Water / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`56185234870700`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorWaterVerified
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSkyCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Sky / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`34473878471618`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSkyCompact
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSkyFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Sky / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`280871071876834`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSkyFast
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSkyPooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Sky / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`168590749445595`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSkyPooled
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSkyBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Sky / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`187175845864931`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSkyBatched
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSkyCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Sky / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`15395009828269`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSkyCached
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSkyStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Sky / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`59024416230381`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSkyStreamed
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSkyShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Sky / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`279654316756646`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSkyShared
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSkyDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Sky / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`44756151997372`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSkyDeterministic
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSkyIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Sky / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`65039225615025`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSkyIncremental
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSkyVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Sky / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`51647780429141`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSkyVerified
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorNavRegionCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：NavRegion / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`174050008112134`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorNavRegionCompact
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorNavRegionFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：NavRegion / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`267624512789522`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorNavRegionFast
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorNavRegionPooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：NavRegion / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`46854147425074`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorNavRegionPooled
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorNavRegionBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：NavRegion / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`59521240944505`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorNavRegionBatched
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorNavRegionCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：NavRegion / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`107468091508556`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorNavRegionCached
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorNavRegionStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：NavRegion / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`49543546813054`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorNavRegionStreamed
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorNavRegionShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：NavRegion / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`55382485625818`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorNavRegionShared
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorNavRegionDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：NavRegion / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`190876944841536`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorNavRegionDeterministic
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorNavRegionIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：NavRegion / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`150389697515201`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorNavRegionIncremental
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorNavRegionVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：NavRegion / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`62968477613230`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorNavRegionVerified
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPortalCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Portal / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`139796034109785`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPortalCompact
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPortalFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Portal / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`264247269191419`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPortalFast
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPortalPooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Portal / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`228743125079829`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPortalPooled
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPortalBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Portal / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`202735662607140`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPortalBatched
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPortalCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Portal / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`246214093697477`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPortalCached
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPortalStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Portal / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`266519245672380`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPortalStreamed
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPortalShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Portal / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`165143401198120`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPortalShared
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPortalDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Portal / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`225752852514648`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPortalDeterministic
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPortalIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Portal / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`98132073766923`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPortalIncremental
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPortalVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Portal / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`137313280394335`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPortalVerified
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorStreamingCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Streaming / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`81049341244504`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorStreamingCompact
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorStreamingFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Streaming / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`128439148358600`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorStreamingFast
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorStreamingPooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Streaming / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`276626267919004`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorStreamingPooled
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorStreamingBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Streaming / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`77113925877339`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorStreamingBatched
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorStreamingCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Streaming / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`20910449296304`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorStreamingCached
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorStreamingStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Streaming / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`174762991523937`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorStreamingStreamed
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorStreamingShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Streaming / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`103821222234790`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorStreamingShared
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorStreamingDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Streaming / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`105717242599599`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorStreamingDeterministic
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorStreamingIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Streaming / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`227817483276544`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorStreamingIncremental
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorStreamingVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Streaming / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`275430856742268`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorStreamingVerified
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLightProbeCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：LightProbe / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`272167753656034`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLightProbeCompact
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLightProbeFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：LightProbe / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`178841134738592`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLightProbeFast
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLightProbePooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：LightProbe / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`134783943935651`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLightProbePooled
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLightProbeBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：LightProbe / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`215692319356951`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLightProbeBatched
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLightProbeCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：LightProbe / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`194986347228539`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLightProbeCached
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLightProbeStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：LightProbe / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`100205258349996`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLightProbeStreamed
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLightProbeShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：LightProbe / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`154132562308821`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLightProbeShared
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLightProbeDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：LightProbe / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`9145543945046`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLightProbeDeterministic
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLightProbeIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：LightProbe / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`40315253491924`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLightProbeIncremental
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLightProbeVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：LightProbe / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`153614454321783`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLightProbeVerified
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorZoneCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Zone / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`76629436026925`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorZoneCompact
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorZoneFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Zone / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`97407397701880`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorZoneFast
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorZonePooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Zone / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`241984335052670`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorZonePooled
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorZoneBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Zone / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`33560878854489`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorZoneBatched
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorZoneCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Zone / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`273136844850798`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorZoneCached
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorZoneStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Zone / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251796118209038`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorZoneStreamed
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorZoneShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Zone / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`187843308835769`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorZoneShared
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorZoneDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Zone / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`239088277263922`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorZoneDeterministic
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorZoneIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Zone / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`239013154511470`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorZoneIncremental
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorZoneVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Zone / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`63473881606502`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorZoneVerified
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLandmarkCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Landmark / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`54568887568546`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLandmarkCompact
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLandmarkFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Landmark / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`253641800668832`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLandmarkFast
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLandmarkPooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Landmark / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`205980782835430`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLandmarkPooled
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLandmarkBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Landmark / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`40412802162502`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLandmarkBatched
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLandmarkCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Landmark / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`67431390933942`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLandmarkCached
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLandmarkStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Landmark / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`36532261984238`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLandmarkStreamed
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLandmarkShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Landmark / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`239458400942512`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLandmarkShared
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLandmarkDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Landmark / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`175237185665740`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLandmarkDeterministic
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLandmarkIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Landmark / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`73749762493107`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLandmarkIncremental
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorLandmarkVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Landmark / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`1584448140074`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorLandmarkVerified
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorResourceCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Resource / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`219245110683536`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorResourceCompact
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorResourceFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Resource / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`146425354502254`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorResourceFast
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorResourcePooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Resource / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`115970792264857`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorResourcePooled
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorResourceBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Resource / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`264421459224030`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorResourceBatched
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorResourceCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Resource / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`108223092566730`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorResourceCached
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorResourceStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Resource / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`259546048967036`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorResourceStreamed
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorResourceShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Resource / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`208767015444728`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorResourceShared
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorResourceDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Resource / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`200921697410544`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorResourceDeterministic
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorResourceIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Resource / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`10505057897536`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorResourceIncremental
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorResourceVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Resource / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`171015155608285`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorResourceVerified
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSettlementCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Settlement / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`202142308433033`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSettlementCompact
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSettlementFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Settlement / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`171451799792062`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSettlementFast
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSettlementPooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Settlement / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23260554652792`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSettlementPooled
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSettlementBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Settlement / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`248429975794628`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSettlementBatched
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSettlementCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Settlement / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`47836077664978`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSettlementCached
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSettlementStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Settlement / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`44371945715517`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSettlementStreamed
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSettlementShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Settlement / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`55109389199716`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSettlementShared
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSettlementDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Settlement / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`48607044404611`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSettlementDeterministic
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSettlementIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Settlement / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`16166027204036`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSettlementIncremental
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSettlementVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Settlement / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`248786756233580`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSettlementVerified
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPathCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Path / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`95765071572811`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPathCompact
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPathFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Path / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`77560914473130`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPathFast
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPathPooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Path / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`26771511116134`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPathPooled
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPathBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Path / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`235300502197817`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPathBatched
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPathCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Path / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`61159394398771`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPathCached
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPathStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Path / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`229254282205313`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPathStreamed
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPathShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Path / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`4834449806798`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPathShared
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPathDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Path / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`151050041986738`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPathDeterministic
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPathIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Path / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`66275497318808`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPathIncremental
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorPathVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Path / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`1947817771392`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorPathVerified
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBoundaryCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Boundary / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`197813710679505`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBoundaryCompact
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBoundaryFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Boundary / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`212292657617839`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBoundaryFast
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBoundaryPooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Boundary / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`153329212403036`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBoundaryPooled
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBoundaryBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Boundary / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`92284371640389`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBoundaryBatched
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBoundaryCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Boundary / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`86052634364552`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBoundaryCached
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBoundaryStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Boundary / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`104003810779632`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBoundaryStreamed
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBoundaryShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Boundary / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`43971533590742`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBoundaryShared
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBoundaryDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Boundary / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`105739905791750`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBoundaryDeterministic
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBoundaryIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Boundary / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`106967981298816`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBoundaryIncremental
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorBoundaryVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Boundary / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`211160061264519`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorBoundaryVerified
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSeedCompact`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Seed / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`202685192619814`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSeedCompact
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSeedFast`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Seed / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`114896097255934`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSeedFast
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSeedPooled`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Seed / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`35469267718177`（用于校验目录与实现同源）
- 登记预算：CPU ticks `84`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.504%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSeedPooled
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `84/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSeedBatched`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Seed / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`232137496729809`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSeedBatched
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSeedCached`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Seed / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`21791503593251`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSeedCached
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSeedStreamed`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Seed / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`189861918188167`（用于校验目录与实现同源）
- 登记预算：CPU ticks `101`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.606%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSeedStreamed
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `101/88/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSeedShared`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Seed / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`103457597494368`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSeedShared
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSeedDeterministic`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Seed / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`274199901865406`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Size` | `float` | `64f` | m | 0f .. 1e6f | Shape | 区块尺寸 |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Size`：默认值 `64f`，序列化键 `Size`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSeedDeterministic
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSeedIncremental`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Seed / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`40902689707290`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Level` | `int` | `0` | - | 0 .. 1024 | Data | 层级 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 流送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Density` | `float` | `0.5f` | - | 0f .. 1f | Shape | 密度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Level`：默认值 `0`，序列化键 `Level`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Density`：默认值 `0.5f`，序列化键 `Density`，校验规则 范围 0f .. 1f，分组 Shape。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSeedIncremental
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkWorSeedVerified`

- 命名空间：`YamaEngine.Bricks.World`
- 概念 / 变体：Seed / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`WorldBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`250628788719317`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `128f` | m | 0f .. 1e6f | Shape | 加载半径 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Height` | `float` | `0f` | m | -1e6f .. 1e6f | Shape | 高度 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 生成种子 |
| `Budget` | `int` | `16` | count | 1 .. 65535 | Budget | 每帧加载预算 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Radius`：默认值 `128f`，序列化键 `Radius`，校验规则 范围 0f .. 1e6f，分组 Shape。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Height`：默认值 `0f`，序列化键 `Height`，校验规则 范围 -1e6f .. 1e6f，分组 Shape。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Budget`：默认值 `16`，序列化键 `Budget`，校验规则 范围 1 .. 65535，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkWorSeedVerified
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_World_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

