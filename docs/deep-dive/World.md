# 深度说明 · World

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 8 |
| 类型声明 | 146 |
| 公开/受保护成员 | 1098 |
| 源码行数 | 10793 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 14 |
| 平均成员/类型 | 7.52 |

---

## 结构画像

本组共 146 个类型声明，类型形态分布：`class` 90、`struct` 27、`enum` 26、`interface` 3。
公开/受保护成员 1098 个，平均每个类型 7.52 个。
命名空间分布：`YamaEngine.World` 146。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/World/ProceduralGenerationSystem.cs` | 2222 | 51 | 192 |
| `YamaEngine/World/WorldStreamingGrid.cs` | 1826 | 13 | 185 |
| `YamaEngine/World/LandscapeGrassSystem.cs` | 1499 | 23 | 172 |
| `YamaEngine/World/StreamingSystem.cs` | 1422 | 14 | 129 |
| `YamaEngine/World/WorldStreamingSystem.cs` | 1395 | 9 | 106 |
| `YamaEngine/World/WeatherSystem.cs` | 1099 | 16 | 135 |
| `YamaEngine/World/SceneStreamingSystem.cs` | 1085 | 9 | 130 |
| `YamaEngine/World/TerrainSystem.cs` | 245 | 11 | 49 |

## 行数最高的十个文件

- `YamaEngine/World/ProceduralGenerationSystem.cs` — 2222 行
- `YamaEngine/World/WorldStreamingGrid.cs` — 1826 行
- `YamaEngine/World/LandscapeGrassSystem.cs` — 1499 行
- `YamaEngine/World/StreamingSystem.cs` — 1422 行
- `YamaEngine/World/WorldStreamingSystem.cs` — 1395 行
- `YamaEngine/World/WeatherSystem.cs` — 1099 行
- `YamaEngine/World/SceneStreamingSystem.cs` — 1085 行
- `YamaEngine/World/TerrainSystem.cs` — 245 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 135 |
| `System.Numerics` | 135 |
| `YamaEngine.ECS` | 97 |
| `System.Threading` | 96 |
| `System.Threading.Tasks` | 96 |
| `System.Linq` | 87 |
| `YamaEngine.Modeling` | 65 |
| `YamaEngine.RHI` | 48 |
| `YamaEngine.Rendering` | 47 |
| `System.Runtime.InteropServices` | 23 |
| `YamaEngine.Audio` | 16 |
| `YamaEngine.Particles` | 16 |
| `System.Diagnostics` | 14 |
| `System.IO` | 14 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EntityComponentSystem` | 17 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/World.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `GrassConstants` | `class` | 10 | `YamaEngine/World/LandscapeGrassSystem.cs` | 46 |
| `GrassLODLevel` | `enum` | 0 | `YamaEngine/World/LandscapeGrassSystem.cs` | 80 |
| `GrassWindQuality` | `enum` | 0 | `YamaEngine/World/LandscapeGrassSystem.cs` | 91 |
| `GrassInstanceData` | `struct` | 7 | `YamaEngine/World/LandscapeGrassSystem.cs` | 109 |
| `GrassIndirectArgs` | `struct` | 5 | `YamaEngine/World/LandscapeGrassSystem.cs` | 130 |
| `GrassCullCB` | `struct` | 15 | `YamaEngine/World/LandscapeGrassSystem.cs` | 146 |
| `GrassRenderCB` | `struct` | 12 | `YamaEngine/World/LandscapeGrassSystem.cs` | 182 |
| `GrassInteractionCB` | `struct` | 11 | `YamaEngine/World/LandscapeGrassSystem.cs` | 212 |
| `GrassType` | `class` | 22 | `YamaEngine/World/LandscapeGrassSystem.cs` | 243 |
| `GrassLayer` | `class` | 6 | `YamaEngine/World/LandscapeGrassSystem.cs` | 309 |
| `GrassCluster` | `struct` | 8 | `YamaEngine/World/LandscapeGrassSystem.cs` | 333 |
| `LandscapeGrassComponent` | `struct` | 6 | `YamaEngine/World/LandscapeGrassSystem.cs` | 357 |
| `GrassChunk` | `class` | 17 | `YamaEngine/World/LandscapeGrassSystem.cs` | 389 |
| `GrassChunkPool` | `class` | 7 | `YamaEngine/World/LandscapeGrassSystem.cs` | 442 |
| `GrassPlacementSystem` | `class` | 9 | `YamaEngine/World/LandscapeGrassSystem.cs` | 583 |
| `GrassRenderer` | `class` | 5 | `YamaEngine/World/LandscapeGrassSystem.cs` | 811 |
| `GrassInstance` | `struct` | 0 | `YamaEngine/World/LandscapeGrassSystem.cs` | 914 |
| `GrassInstance` | `struct` | 0 | `YamaEngine/World/LandscapeGrassSystem.cs` | 967 |
| `VSIn` | `struct` | 0 | `YamaEngine/World/LandscapeGrassSystem.cs` | 977 |
| `VSOut` | `struct` | 6 | `YamaEngine/World/LandscapeGrassSystem.cs` | 978 |
| `GrassInteractor` | `struct` | 3 | `YamaEngine/World/LandscapeGrassSystem.cs` | 1207 |
| `GrassInteractionSystem` | `class` | 6 | `YamaEngine/World/LandscapeGrassSystem.cs` | 1222 |
| `LandscapeGrassSystem` | `class` | 17 | `YamaEngine/World/LandscapeGrassSystem.cs` | 1379 |
| `PCGDataType` | `enum` | 0 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 53 |
| `PCGBounds` | `struct` | 11 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 68 |
| `PCGPoint` | `struct` | 16 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 131 |
| `PCGAttributeMetadata` | `class` | 2 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 216 |
| `PCGPointData` | `class` | 10 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 228 |
| `PCGPrimitiveData` | `class` | 5 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 290 |
| `PCGSplineType` | `enum` | 0 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 312 |
| `PCGSplineData` | `class` | 6 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 326 |
| `PCGPinDirection` | `enum` | 0 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 403 |
| `PCGPin` | `class` | 8 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 415 |
| `PCGEdge` | `class` | 6 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 445 |
| `IPCGNode` | `interface` | 0 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 473 |
| `PCGGraphNode` | `class` | 16 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 493 |
| `PCGGraph` | `class` | 12 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 568 |
| `PCGNodeRegistry` | `class` | 3 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 676 |
| `PCGExecutionStats` | `class` | 4 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 713 |
| `PCGExecutionContext` | `class` | 13 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 729 |
| `PCGGraphExecutor` | `class` | 1 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 773 |
| `PCGRng` | `class` | 6 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 857 |
| `PCGNoise` | `class` | 2 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 880 |
| `IPCGTerrainSampler` | `interface` | 0 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 929 |
| `TerrainHeightmapSampler` | `class` | 4 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 942 |
| `PCGAssetVariant` | `class` | 6 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 976 |
| `IPCGSpawner` | `interface` | 0 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 995 |
| `ECSInstanceSpawner` | `class` | 5 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1009 |
| `PointGeneratorNode` | `class` | 0 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1098 |
| `Mode` | `enum` | 2 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1101 |
| `TransformPointsNode` | `class` | 2 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1253 |
| `BoundsModifierNode` | `class` | 0 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1291 |
| `ModifyMode` | `enum` | 2 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1293 |
| `ScatterNode` | `class` | 0 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1335 |
| `ScatterMode` | `enum` | 2 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1337 |
| `FilterNode` | `class` | 0 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1447 |
| `FilterMode` | `enum` | 2 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1449 |
| `MergeNode` | `class` | 2 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1495 |
| `DifferenceNode` | `class` | 2 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1520 |
| `IntersectionNode` | `class` | 2 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1553 |
| `AttributeNode` | `class` | 0 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1583 |
| `AttrOp` | `enum` | 2 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1585 |
| `SplineNode` | `class` | 0 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1631 |
| `SplineShape` | `enum` | 2 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1633 |
| `MeshSamplerNode` | `class` | 2 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1684 |
| `TerrainSamplerNode` | `class` | 2 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1753 |
| `SpawnInstanceNode` | `class` | 2 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1817 |
| `PCGExecutionParams` | `struct` | 6 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1849 |
| `PCGComponent` | `struct` | 5 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1877 |
| `PCGExecutionSystem` | `class` | 7 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1896 |
| `ForestGenerator` | `class` | 3 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1986 |
| `CityGenerator` | `class` | 3 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 2052 |
| `RockDistributionGenerator` | `class` | 3 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 2113 |
| `GrassFieldGenerator` | `class` | 3 | `YamaEngine/World/ProceduralGenerationSystem.cs` | 2167 |
| `StreamingLevel` | `class` | 52 | `YamaEngine/World/SceneStreamingSystem.cs` | 45 |
| `StreamingPriority` | `class` | 2 | `YamaEngine/World/SceneStreamingSystem.cs` | 238 |
| `LoadStrategy` | `enum` | 0 | `YamaEngine/World/SceneStreamingSystem.cs` | 294 |
| `LoadRequest` | `struct` | 4 | `YamaEngine/World/SceneStreamingSystem.cs` | 307 |
| `SceneStreamingManager` | `class` | 30 | `YamaEngine/World/SceneStreamingSystem.cs` | 335 |
| `WorldStreamingGridCell` | `class` | 10 | `YamaEngine/World/SceneStreamingSystem.cs` | 726 |
| `WorldStreamingGrid` | `class` | 18 | `YamaEngine/World/SceneStreamingSystem.cs` | 769 |
| `HLODLevel` | `class` | 6 | `YamaEngine/World/SceneStreamingSystem.cs` | 965 |
| `HLODManager` | `class` | 8 | `YamaEngine/World/SceneStreamingSystem.cs` | 990 |
| `StreamingLevelState` | `enum` | 0 | `YamaEngine/World/StreamingSystem.cs` | 42 |
| `StreamingPolicy` | `enum` | 0 | `YamaEngine/World/StreamingSystem.cs` | 57 |
| `StreamingVolumeShape` | `enum` | 0 | `YamaEngine/World/StreamingSystem.cs` | 70 |
| `StreamingLodQuality` | `enum` | 0 | `YamaEngine/World/StreamingSystem.cs` | 73 |
| `WorldBounds` | `struct` | 10 | `YamaEngine/World/StreamingSystem.cs` | 92 |
| `StreamingVolumeComponent` | `struct` | 11 | `YamaEngine/World/StreamingSystem.cs` | 138 |
| `StreamingMetrics` | `class` | 22 | `YamaEngine/World/StreamingSystem.cs` | 194 |
| `PredictiveStreamingLoader` | `class` | 7 | `YamaEngine/World/StreamingSystem.cs` | 295 |
| `StreamingThreadPool` | `class` | 8 | `YamaEngine/World/StreamingSystem.cs` | 381 |
| `ResourcePriorityScheduler` | `class` | 7 | `YamaEngine/World/StreamingSystem.cs` | 467 |
| `PriorityRequest` | `class` | 8 | `YamaEngine/World/StreamingSystem.cs` | 551 |
| `WorldComposition` | `class` | 11 | `YamaEngine/World/StreamingSystem.cs` | 570 |
| `VisibilityManager` | `class` | 5 | `YamaEngine/World/StreamingSystem.cs` | 654 |
| `StreamingSystem` | `class` | 40 | `YamaEngine/World/StreamingSystem.cs` | 770 |
| `TerrainConfig` | `struct` | 7 | `YamaEngine/World/TerrainSystem.cs` | 3 |
| `TerrainHeightmap` | `class` | 18 | `YamaEngine/World/TerrainSystem.cs` | 14 |
| `TerrainSplatmap` | `class` | 5 | `YamaEngine/World/TerrainSystem.cs` | 114 |
| `TerrainGrass` | `class` | 0 | `YamaEngine/World/TerrainSystem.cs` | 142 |
| `Patch` | `struct` | 3 | `YamaEngine/World/TerrainSystem.cs` | 144 |
| `TerrainTrees` | `class` | 0 | `YamaEngine/World/TerrainSystem.cs` | 159 |
| `T` | `struct` | 3 | `YamaEngine/World/TerrainSystem.cs` | 161 |
| `TerrainWater` | `class` | 6 | `YamaEngine/World/TerrainSystem.cs` | 175 |
| `TerrainDebugger` | `class` | 0 | `YamaEngine/World/TerrainSystem.cs` | 199 |
| `DebugInfo` | `struct` | 4 | `YamaEngine/World/TerrainSystem.cs` | 201 |
| `TerrainCollider` | `class` | 3 | `YamaEngine/World/TerrainSystem.cs` | 223 |
| `WeatherType` | `enum` | 0 | `YamaEngine/World/WeatherSystem.cs` | 35 |
| `FogType` | `enum` | 0 | `YamaEngine/World/WeatherSystem.cs` | 52 |
| `PrecipitationType` | `enum` | 0 | `YamaEngine/World/WeatherSystem.cs` | 65 |
| `WeatherTransitionMode` | `enum` | 0 | `YamaEngine/World/WeatherSystem.cs` | 76 |
| `CelestialBody` | `struct` | 6 | `YamaEngine/World/WeatherSystem.cs` | 95 |
| `DayNightCycle` | `class` | 20 | `YamaEngine/World/WeatherSystem.cs` | 176 |
| `WeatherProfile` | `class` | 19 | `YamaEngine/World/WeatherSystem.cs` | 296 |
| `FogSystem` | `class` | 9 | `YamaEngine/World/WeatherSystem.cs` | 419 |
| `WindField` | `class` | 7 | `YamaEngine/World/WeatherSystem.cs` | 482 |
| `PrecipitationSystem` | `class` | 8 | `YamaEngine/World/WeatherSystem.cs` | 532 |
| `LightningSystem` | `class` | 10 | `YamaEngine/World/WeatherSystem.cs` | 616 |
| `WeatherEnvironmentEffects` | `class` | 9 | `YamaEngine/World/WeatherSystem.cs` | 698 |
| `VolumetricCloudInterface` | `class` | 8 | `YamaEngine/World/WeatherSystem.cs` | 758 |
| `WeatherStateMachine` | `class` | 11 | `YamaEngine/World/WeatherSystem.cs` | 800 |
| `WeatherMathHelper` | `class` | 3 | `YamaEngine/World/WeatherSystem.cs` | 886 |
| `WeatherSystem` | `class` | 25 | `YamaEngine/World/WeatherSystem.cs` | 912 |
| `CellState` | `enum` | 0 | `YamaEngine/World/WorldStreamingGrid.cs` | 38 |
| `DataLayerLoadingStrategy` | `enum` | 0 | `YamaEngine/World/WorldStreamingGrid.cs` | 55 |
| `HlodSourceMode` | `enum` | 0 | `YamaEngine/World/WorldStreamingGrid.cs` | 70 |
| `SubLevelState` | `enum` | 0 | `YamaEngine/World/WorldStreamingGrid.cs` | 83 |
| `WorldCell` | `class` | 32 | `YamaEngine/World/WorldStreamingGrid.cs` | 99 |
| `StreamingOptions` | `struct` | 22 | `YamaEngine/World/WorldStreamingGrid.cs` | 180 |
| `LevelData` | `class` | 13 | `YamaEngine/World/WorldStreamingGrid.cs` | 263 |
| `DataLayer` | `class` | 17 | `YamaEngine/World/WorldStreamingGrid.cs` | 300 |
| `SubLevelData` | `class` | 12 | `YamaEngine/World/WorldStreamingGrid.cs` | 375 |
| `HlodCluster` | `class` | 12 | `YamaEngine/World/WorldStreamingGrid.cs` | 436 |
| `PartitionLoadRequest` | `class` | 6 | `YamaEngine/World/WorldStreamingGrid.cs` | 482 |
| `PartitionLoadJob` | `class` | 8 | `YamaEngine/World/WorldStreamingGrid.cs` | 518 |
| `WorldStreamingGridSystem` | `class` | 63 | `YamaEngine/World/WorldStreamingGrid.cs` | 559 |
| `StreamingLayer` | `enum` | 0 | `YamaEngine/World/WorldStreamingSystem.cs` | 21 |
| `StreamingChunkState` | `enum` | 0 | `YamaEngine/World/WorldStreamingSystem.cs` | 39 |
| `StreamingChunk` | `class` | 22 | `YamaEngine/World/WorldStreamingSystem.cs` | 61 |
| `StreamingVolume` | `class` | 11 | `YamaEngine/World/WorldStreamingSystem.cs` | 138 |
| `StreamingRequest` | `struct` | 5 | `YamaEngine/World/WorldStreamingSystem.cs` | 181 |
| `StreamingConfig` | `class` | 11 | `YamaEngine/World/WorldStreamingSystem.cs` | 211 |
| `MemoryBudgetManager` | `class` | 14 | `YamaEngine/World/WorldStreamingSystem.cs` | 269 |
| `StreamingProxyComponent` | `struct` | 3 | `YamaEngine/World/WorldStreamingSystem.cs` | 391 |
| `WorldStreamingSystem` | `class` | 40 | `YamaEngine/World/WorldStreamingSystem.cs` | 417 |
