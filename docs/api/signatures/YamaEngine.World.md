# 签名倒排索引 · `YamaEngine.World`

> 1105 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 1105 |
| 不同成员名 | 756 |
| 涉及类型 | 111 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Acquire` | `GrassChunkPool` | `GrassChunk Acquire(int gridX, int gridZ, Vector3 origin)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 457 |
| `ActiveCellCount` | `WorldStreamingGridSystem` | `int ActiveCellCount` | `YamaEngine/World/WorldStreamingGrid.cs` | 647 |
| `ActiveChunks` | `GrassChunkPool` | `IEnumerable<GrassChunk> ActiveChunks` | `YamaEngine/World/LandscapeGrassSystem.cs` | 546 |
| `ActiveCount` | `GrassChunkPool` | `int ActiveCount` | `YamaEngine/World/LandscapeGrassSystem.cs` | 543 |
| `ActiveCount` | `StreamingThreadPool` | `int ActiveCount` | `YamaEngine/World/StreamingSystem.cs` | 392 |
| `ActiveJobs` | `StreamingMetrics` | `int ActiveJobs` | `YamaEngine/World/StreamingSystem.cs` | 204 |
| `ActiveLoadJobs` | `WorldStreamingGridSystem` | `int ActiveLoadJobs` | `YamaEngine/World/WorldStreamingGrid.cs` | 680 |
| `Actors` | `WorldStreamingGridCell` | `List<string> Actors` | `YamaEngine/World/SceneStreamingSystem.cs` | 741 |
| `Add` | `PCGPointData` | `void Add(PCGPoint p)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 241 |
| `AddActorToCell` | `WorldStreamingGrid` | `void AddActorToCell(Vector3 position, string actorId)` | `YamaEngine/World/SceneStreamingSystem.cs` | 927 |
| `AddCell` | `DataLayer` | `void AddCell(Guid cellId)` | `YamaEngine/World/WorldStreamingGrid.cs` | 355 |
| `AddCellToDataLayer` | `WorldStreamingGridSystem` | `void AddCellToDataLayer(Guid cellId, Guid layerId)` | `YamaEngine/World/WorldStreamingGrid.cs` | 1648 |
| `AddCellToSubLevel` | `WorldStreamingGridSystem` | `void AddCellToSubLevel(Guid cellId, Guid subLevelId)` | `YamaEngine/World/WorldStreamingGrid.cs` | 1704 |
| `AddChunkReference` | `WorldStreamingSystem` | `void AddChunkReference(Guid chunkId)` | `YamaEngine/World/WorldStreamingSystem.cs` | 1302 |
| `AddGameplayReference` | `StreamingLevel` | `void AddGameplayReference()` | `YamaEngine/World/SceneStreamingSystem.cs` | 131 |
| `AddHill` | `TerrainHeightmap` | `void AddHill(int cx,int cy,float r,float h)` | `YamaEngine/World/TerrainSystem.cs` | 71 |
| `AddInput` | `PCGGraphNode` | `PCGPin AddInput(string name, PCGDataType type, bool optional = false)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 521 |
| `AddInteractor` | `GrassInteractionSystem` | `void AddInteractor(GrassInteractor interactor)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1311 |
| `AddInteractor` | `LandscapeGrassSystem` | `void AddInteractor(GrassInteractor interactor)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1483 |
| `AddLevel` | `WorldComposition` | `StreamingLevel AddLevel(StreamingLevel level)` | `YamaEngine/World/StreamingSystem.cs` | 578 |
| `AddOutput` | `PCGGraphNode` | `PCGPin AddOutput(string name, PCGDataType type)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 529 |
| `AddRange` | `PCGPointData` | `void AddRange(IEnumerable<PCGPoint> pts)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 248 |
| `AddSpawnedEntity` | `PCGExecutionContext` | `void AddSpawnedEntity(int entityId)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 763 |
| `AddVariant` | `ECSInstanceSpawner` | `void AddVariant(PCGAssetVariant v)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1024 |
| `AlignToTerrain` | `PCGExecutionContext` | `bool AlignToTerrain = true` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 748 |
| `AlignToTerrain` | `PCGExecutionParams` | `bool AlignToTerrain` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1854 |
| `AmbientScale` | `WeatherProfile` | `float AmbientScale = 1f` | `YamaEngine/World/WeatherSystem.cs` | 326 |
| `Apply` | `FogSystem` | `void Apply()` | `YamaEngine/World/WeatherSystem.cs` | 438 |
| `Apply` | `VolumetricCloudInterface` | `void Apply()` | `YamaEngine/World/WeatherSystem.cs` | 774 |
| `ArgsUAV` | `GrassChunk` | `RHIDescriptorHandle ArgsUAV` | `YamaEngine/World/LandscapeGrassSystem.cs` | 418 |
| `AssetGuids` | `StreamingLevel` | `List<Guid> AssetGuids` | `YamaEngine/World/SceneStreamingSystem.cs` | 179 |
| `AssetPath` | `StreamingLevel` | `string AssetPath` | `YamaEngine/World/SceneStreamingSystem.cs` | 51 |
| `AsyncLoading` | `StreamingOptions` | `bool AsyncLoading` | `YamaEngine/World/WorldStreamingGrid.cs` | 187 |
| `Atmosphere` | `DayNightCycle` | `AtmosphereSettings? Atmosphere` | `YamaEngine/World/WeatherSystem.cs` | 218 |
| `Atmosphere` | `FogSystem` | `AtmosphereSettings? Atmosphere` | `YamaEngine/World/WeatherSystem.cs` | 435 |
| `Atmosphere` | `VolumetricCloudInterface` | `AtmosphereSettings? Atmosphere` | `YamaEngine/World/WeatherSystem.cs` | 761 |
| `Atmosphere` | `WeatherSystem` | `AtmosphereSettings Atmosphere` | `YamaEngine/World/WeatherSystem.cs` | 915 |
| `AtmosphereRenderer` | `WeatherSystem` | `AtmosphereRenderer? AtmosphereRenderer` | `YamaEngine/World/WeatherSystem.cs` | 917 |
| `AttributeKey` | `PCGAssetVariant` | `string? AttributeKey` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 987 |
| `AttributeNode` | `AttrOp` | `AttributeNode() : base("Attribute")` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1587 |
| `AttributeValue` | `PCGAssetVariant` | `string? AttributeValue` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 989 |
| `Attributes` | `PCGPoint` | `Dictionary<string, object>? Attributes` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 150 |
| `Audio` | `LightningSystem` | `AudioSystem? Audio` | `YamaEngine/World/WeatherSystem.cs` | 634 |
| `Audio` | `WeatherSystem` | `AudioSystem? Audio` | `YamaEngine/World/WeatherSystem.cs` | 921 |
| `AutoGenTargetTriangles` | `HLODManager` | `int AutoGenTargetTriangles` | `YamaEngine/World/SceneStreamingSystem.cs` | 1005 |
| `AutoGenTriangleThreshold` | `HLODManager` | `int AutoGenTriangleThreshold` | `YamaEngine/World/SceneStreamingSystem.cs` | 1002 |
| `AvgLoadTimeMs` | `StreamingMetrics` | `double AvgLoadTimeMs` | `YamaEngine/World/StreamingSystem.cs` | 199 |
| `Azimuth` | `CelestialBody` | `float Azimuth` | `YamaEngine/World/WeatherSystem.cs` | 100 |
| `BaseVertexLocation` | `GrassIndirectArgs` | `int BaseVertexLocation` | `YamaEngine/World/LandscapeGrassSystem.cs` | 139 |
| `BendStrength` | `GrassInteractor` | `float BendStrength` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1212 |
| `BillboardInstanceBuffer` | `GrassRenderer` | `RHIBuffer? BillboardInstanceBuffer` | `YamaEngine/World/LandscapeGrassSystem.cs` | 846 |
| `BillboardTextureId` | `GrassType` | `Guid BillboardTextureId = Guid.Empty` | `YamaEngine/World/LandscapeGrassSystem.cs` | 251 |
| `BindECS` | `WorldStreamingSystem` | `void BindECS(EntityComponentSystem ecs)` | `YamaEngine/World/WorldStreamingSystem.cs` | 527 |
| `BindRHI` | `WorldStreamingSystem` | `void BindRHI(RHIDevice device)` | `YamaEngine/World/WorldStreamingSystem.cs` | 520 |
| `BindSystems` | `WeatherSystem` | `void BindSystems(AtmosphereRenderer? renderer, GPUParticleSystem? particles,` | `YamaEngine/World/WeatherSystem.cs` | 963 |
| `BladeHeight` | `GrassType` | `float BladeHeight = 0.4f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 262 |
| `BladeWidth` | `GrassType` | `float BladeWidth = 0.05f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 264 |
| `Bounds` | `HlodCluster` | `BoundingBox Bounds` | `YamaEngine/World/WorldStreamingGrid.cs` | 448 |
| `Bounds` | `PCGPointData` | `PCGBounds Bounds = PCGBounds.Empty` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 233 |
| `Bounds` | `StreamingChunk` | `BoundingBox Bounds` | `YamaEngine/World/WorldStreamingSystem.cs` | 83 |
| `Bounds` | `StreamingLevel` | `BoundingBox Bounds` | `YamaEngine/World/SceneStreamingSystem.cs` | 69 |
| `Bounds` | `StreamingVolume` | `BoundingBox Bounds` | `YamaEngine/World/WorldStreamingSystem.cs` | 147 |
| `Bounds` | `SubLevelData` | `BoundingBox Bounds` | `YamaEngine/World/WorldStreamingGrid.cs` | 393 |
| `Bounds` | `WorldCell` | `BoundingBox Bounds` | `YamaEngine/World/WorldStreamingGrid.cs` | 161 |
| `BoundsCenter` | `StreamingLevel` | `Vector3 BoundsCenter` | `YamaEngine/World/SceneStreamingSystem.cs` | 72 |
| `BoundsModifierNode` | `ModifyMode` | `BoundsModifierNode() : base("BoundsModifier")` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1295 |
| `BoundsRadius` | `GrassCullCB` | `float BoundsRadius` | `YamaEngine/World/LandscapeGrassSystem.cs` | 171 |
| `BudgetBytes` | `MemoryBudgetManager` | `long BudgetBytes` | `YamaEngine/World/WorldStreamingSystem.cs` | 280 |
| `BudgetKB` | `MemoryBudgetManager` | `long BudgetKB` | `YamaEngine/World/WorldStreamingSystem.cs` | 278 |
| `Build` | `CityGenerator` | `PCGGraph Build()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 2063 |
| `Build` | `ForestGenerator` | `PCGGraph Build()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 2001 |
| `Build` | `GrassFieldGenerator` | `PCGGraph Build()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 2178 |
| `Build` | `RockDistributionGenerator` | `PCGGraph Build()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 2124 |
| `CachedResult` | `PCGComponent` | `PCGPointData? CachedResult` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1886 |
| `Calculate` | `StreamingPriority` | `static float Calculate(` | `YamaEngine/World/SceneStreamingSystem.cs` | 249 |
| `CameraCell` | `WorldStreamingGrid` | `(int x, int y) CameraCell` | `YamaEngine/World/SceneStreamingSystem.cs` | 799 |
| `CameraForward` | `SceneStreamingManager` | `Vector3 CameraForward` | `YamaEngine/World/SceneStreamingSystem.cs` | 356 |
| `CameraFovHalfAngle` | `SceneStreamingManager` | `float CameraFovHalfAngle` | `YamaEngine/World/SceneStreamingSystem.cs` | 359 |
| `CameraPosition` | `GrassPlacementSystem` | `Vector3 CameraPosition` | `YamaEngine/World/LandscapeGrassSystem.cs` | 603 |
| `CameraPosition` | `GrassRenderCB` | `Vector3 CameraPosition` | `YamaEngine/World/LandscapeGrassSystem.cs` | 189 |
| `CameraPosition` | `PrecipitationSystem` | `Vector3 CameraPosition` | `YamaEngine/World/WeatherSystem.cs` | 545 |
| `CameraPosition` | `SceneStreamingManager` | `Vector3 CameraPosition` | `YamaEngine/World/SceneStreamingSystem.cs` | 353 |
| `CategoryIndex` | `PCGPoint` | `int CategoryIndex` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 148 |
| `CellBounds` | `WorldStreamingGridCell` | `BoundingBox CellBounds` | `YamaEngine/World/SceneStreamingSystem.cs` | 735 |
| `CellCenter` | `WorldStreamingGridCell` | `Vector3 CellCenter` | `YamaEngine/World/SceneStreamingSystem.cs` | 738 |
| `CellId` | `PartitionLoadJob` | `Guid CellId` | `YamaEngine/World/WorldStreamingGrid.cs` | 521 |
| `CellId` | `PartitionLoadRequest` | `Guid CellId` | `YamaEngine/World/WorldStreamingGrid.cs` | 485 |
| `CellPriority` | `WorldStreamingGridCell` | `float CellPriority` | `YamaEngine/World/SceneStreamingSystem.cs` | 750 |
| `CellSize` | `StreamingConfig` | `float CellSize = 512f` | `YamaEngine/World/WorldStreamingSystem.cs` | 214 |
| `CellSize` | `StreamingOptions` | `float CellSize` | `YamaEngine/World/WorldStreamingGrid.cs` | 182 |
| `CellSize` | `WorldStreamingGrid` | `float CellSize` | `YamaEngine/World/SceneStreamingSystem.cs` | 772 |
| `CellSize` | `WorldStreamingGridSystem` | `float CellSize` | `YamaEngine/World/WorldStreamingGrid.cs` | 650 |
| `CellState` | `WorldStreamingGridCell` | `StreamingLevelState CellState` | `YamaEngine/World/SceneStreamingSystem.cs` | 744 |
| `CellToWorld` | `WorldStreamingGrid` | `Vector3 CellToWorld(int cellX, int cellY)` | `YamaEngine/World/SceneStreamingSystem.cs` | 852 |
| `CellX` | `WorldStreamingGridCell` | `int CellX` | `YamaEngine/World/SceneStreamingSystem.cs` | 729 |
| `CellY` | `WorldStreamingGridCell` | `int CellY` | `YamaEngine/World/SceneStreamingSystem.cs` | 732 |
| `Cells` | `WorldStreamingGrid` | `WorldStreamingGridCell[,] Cells` | `YamaEngine/World/SceneStreamingSystem.cs` | 787 |
| `Center` | `GrassChunk` | `Vector3 Center` | `YamaEngine/World/LandscapeGrassSystem.cs` | 423 |
| `Center` | `PCGBounds` | `readonly Vector3 Center` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 92 |
| `Center` | `StreamingChunk` | `Vector3 Center` | `YamaEngine/World/WorldStreamingSystem.cs` | 86 |
| `Center` | `StreamingVolumeComponent` | `Vector3 Center` | `YamaEngine/World/StreamingSystem.cs` | 147 |
| `Center` | `WorldBounds` | `Vector3 Center` | `YamaEngine/World/StreamingSystem.cs` | 94 |
| `Center` | `WorldCell` | `Vector3 Center` | `YamaEngine/World/WorldStreamingGrid.cs` | 106 |
| `CenterWorld` | `GrassInteractionCB` | `Vector2 CenterWorld` | `YamaEngine/World/LandscapeGrassSystem.cs` | 215 |
| `CheckEvictionNeeded` | `MemoryBudgetManager` | `long CheckEvictionNeeded()` | `YamaEngine/World/WorldStreamingSystem.cs` | 329 |
| `ChunkId` | `StreamingProxyComponent` | `Guid ChunkId` | `YamaEngine/World/WorldStreamingSystem.cs` | 394 |
| `ChunkId` | `StreamingRequest` | `Guid ChunkId` | `YamaEngine/World/WorldStreamingSystem.cs` | 184 |
| `ChunkPool` | `LandscapeGrassSystem` | `GrassChunkPool ChunkPool` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1399 |
| `ChunkSize` | `GrassConstants` | `const float ChunkSize = 32.0f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 49 |
| `ChunkViewRadius` | `GrassConstants` | `const int ChunkViewRadius = 6` | `YamaEngine/World/LandscapeGrassSystem.cs` | 64 |
| `CityGenerator` | `CityGenerator` | `CityGenerator(IPCGTerrainSampler terrain, Vector2 extent, float blockSize = 12f)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 2058 |
| `Clamp` | `WeatherMathHelper` | `static float Clamp(float v, float min, float max)` | `YamaEngine/World/WeatherSystem.cs` | 891 |
| `Clarity` | `TerrainWater` | `float Clarity=5f,ReflectionIntensity=0.3f` | `YamaEngine/World/TerrainSystem.cs` | 180 |
| `Clear` | `ResourcePriorityScheduler` | `void Clear()` | `YamaEngine/World/StreamingSystem.cs` | 544 |
| `Clear` | `WorldComposition` | `void Clear()` | `YamaEngine/World/StreamingSystem.cs` | 639 |
| `ClearAll` | `WorldStreamingGridSystem` | `void ClearAll()` | `YamaEngine/World/WorldStreamingGrid.cs` | 1773 |
| `ClearInteractors` | `GrassInteractionSystem` | `void ClearInteractors()` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1314 |
| `ClearInteractors` | `LandscapeGrassSystem` | `void ClearInteractors()` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1486 |
| `ClearViewerPosition` | `StreamingSystem` | `void ClearViewerPosition()` | `YamaEngine/World/StreamingSystem.cs` | 950 |
| `Clone` | `PCGPoint` | `PCGPoint Clone()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 198 |
| `Clone` | `PCGPointData` | `PCGPointData Clone()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 268 |
| `Closed` | `PCGSplineData` | `bool Closed` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 335 |
| `ClosestPoint` | `WorldBounds` | `Vector3 ClosestPoint(Vector3 p)` | `YamaEngine/World/StreamingSystem.cs` | 114 |
| `CloudCoverage` | `WeatherProfile` | `float CloudCoverage = 0.3f` | `YamaEngine/World/WeatherSystem.cs` | 300 |
| `CloudDensity` | `WeatherProfile` | `float CloudDensity = 1f` | `YamaEngine/World/WeatherSystem.cs` | 302 |
| `Color` | `PCGPoint` | `Vector4 Color` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 140 |
| `ColorVariation` | `GrassCluster` | `float ColorVariation` | `YamaEngine/World/LandscapeGrassSystem.cs` | 342 |
| `ColorVariation` | `GrassInstanceData` | `float ColorVariation` | `YamaEngine/World/LandscapeGrassSystem.cs` | 118 |
| `ColorVariation` | `GrassType` | `float ColorVariation = 0.25f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 276 |
| `CompareTo` | `PartitionLoadRequest` | `int CompareTo(PartitionLoadRequest? other)` | `YamaEngine/World/WorldStreamingGrid.cs` | 499 |
| `CompareTo` | `StreamingRequest` | `int CompareTo(StreamingRequest other)` | `YamaEngine/World/WorldStreamingSystem.cs` | 195 |
| `Composition` | `StreamingSystem` | `WorldComposition Composition` | `YamaEngine/World/StreamingSystem.cs` | 844 |
| `ComputeMoon` | `CelestialBody` | `static CelestialBody ComputeMoon(float hour, float latitude, float phase)` | `YamaEngine/World/WeatherSystem.cs` | 154 |
| `ComputePriority` | `StreamingLevel` | `float ComputePriority(Vector3 viewer)` | `YamaEngine/World/SceneStreamingSystem.cs` | 191 |
| `ComputeSun` | `CelestialBody` | `static CelestialBody ComputeSun(float hour, float latitude, float declination)` | `YamaEngine/World/WeatherSystem.cs` | 112 |
| `ComputedPriority` | `PriorityRequest` | `float ComputedPriority` | `YamaEngine/World/StreamingSystem.cs` | 554 |
| `Connect` | `PCGGraph` | `PCGEdge Connect(PCGPin from, PCGPin to)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 596 |
| `Contains` | `PCGBounds` | `readonly bool Contains(Vector3 p)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 113 |
| `Contains` | `StreamingVolumeComponent` | `bool Contains(Vector3 p)` | `YamaEngine/World/StreamingSystem.cs` | 171 |
| `Contains` | `WorldBounds` | `bool Contains(Vector3 p)` | `YamaEngine/World/StreamingSystem.cs` | 101 |
| `ContainsViewpoint` | `StreamingVolume` | `bool ContainsViewpoint` | `YamaEngine/World/WorldStreamingSystem.cs` | 165 |
| `Count` | `PCGPointData` | `int Count` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 238 |
| `Count` | `Patch` | `int Count` | `YamaEngine/World/TerrainSystem.cs` | 146 |
| `Count` | `ResourcePriorityScheduler` | `int Count` | `YamaEngine/World/StreamingSystem.cs` | 473 |
| `Count` | `T` | `int Count` | `YamaEngine/World/TerrainSystem.cs` | 163 |
| `Count` | `WorldComposition` | `int Count` | `YamaEngine/World/StreamingSystem.cs` | 576 |
| `Coverage` | `VolumetricCloudInterface` | `float Coverage = 0.5f` | `YamaEngine/World/WeatherSystem.cs` | 763 |
| `CoverageRadius` | `PrecipitationSystem` | `float CoverageRadius = 500f` | `YamaEngine/World/WeatherSystem.cs` | 541 |
| `Create` | `LandscapeGrassComponent` | `static LandscapeGrassComponent Create()` | `YamaEngine/World/LandscapeGrassSystem.cs` | 371 |
| `Create` | `PCGNodeRegistry` | `static PCGGraphNode? Create(string typeId)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 684 |
| `CreateDataLayer` | `WorldStreamingGridSystem` | `DataLayer CreateDataLayer(string name, DataLayerLoadingStrategy strategy = DataLayerLoadingStrategy.AlwaysLoaded)` | `YamaEngine/World/WorldStreamingGrid.cs` | 1630 |
| `CreateDefault` | `GrassType` | `static GrassType CreateDefault()` | `YamaEngine/World/LandscapeGrassSystem.cs` | 296 |
| `CreateDefault` | `PCGPoint` | `static PCGPoint CreateDefault(Vector3 position)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 153 |
| `CreateHlodCluster` | `WorldStreamingGridSystem` | `HlodCluster CreateHlodCluster(List<Guid> sourceCellIds, float switchDistance,` | `YamaEngine/World/WorldStreamingGrid.cs` | 1719 |
| `CreateLevel` | `WorldComposition` | `StreamingLevel CreateLevel(string name, WorldBounds bounds, StreamingPolicy policy = StreamingPolicy.DistanceBased)` | `YamaEngine/World/StreamingSystem.cs` | 589 |
| `CreateLevel` | `WorldStreamingGridSystem` | `LevelData CreateLevel(string name)` | `YamaEngine/World/WorldStreamingGrid.cs` | 746 |
| `CreateSubLevel` | `WorldStreamingGridSystem` | `SubLevelData CreateSubLevel(string name, string filePath, BoundingBox bounds)` | `YamaEngine/World/WorldStreamingGrid.cs` | 1681 |
| `CullThreadGroupSize` | `GrassConstants` | `const int CullThreadGroupSize = 64` | `YamaEngine/World/LandscapeGrassSystem.cs` | 67 |
| `CurrentHorizonColor` | `DayNightCycle` | `Vector3 CurrentHorizonColor` | `YamaEngine/World/WeatherSystem.cs` | 209 |
| `CurrentLevel` | `WorldStreamingGridSystem` | `LevelData? CurrentLevel` | `YamaEngine/World/WorldStreamingGrid.cs` | 652 |
| `CurrentLod` | `StreamingLevel` | `StreamingLodQuality CurrentLod` | `YamaEngine/World/SceneStreamingSystem.cs` | 167 |
| `CurrentLodLevel` | `WorldCell` | `int CurrentLodLevel` | `YamaEngine/World/WorldStreamingGrid.cs` | 156 |
| `CurrentMemoryBytes` | `StreamingMetrics` | `long CurrentMemoryBytes` | `YamaEngine/World/StreamingSystem.cs` | 201 |
| `CurrentMemoryKB` | `WorldStreamingGridSystem` | `long CurrentMemoryKB` | `YamaEngine/World/WorldStreamingGrid.cs` | 658 |
| `CurrentMemoryUsage` | `SceneStreamingManager` | `long CurrentMemoryUsage` | `YamaEngine/World/SceneStreamingSystem.cs` | 350 |
| `CurrentProfile` | `WeatherStateMachine` | `WeatherProfile CurrentProfile` | `YamaEngine/World/WeatherSystem.cs` | 815 |
| `CurrentSpeed` | `WindField` | `float CurrentSpeed` | `YamaEngine/World/WeatherSystem.cs` | 521 |
| `CurrentType` | `WeatherStateMachine` | `WeatherType CurrentType` | `YamaEngine/World/WeatherSystem.cs` | 803 |
| `CurrentUsageKB` | `MemoryBudgetManager` | `long CurrentUsageKB` | `YamaEngine/World/WorldStreamingSystem.cs` | 276 |
| `CurrentVelocity` | `PredictiveStreamingLoader` | `Vector3 CurrentVelocity` | `YamaEngine/World/StreamingSystem.cs` | 319 |
| `CurrentZenithColor` | `DayNightCycle` | `Vector3 CurrentZenithColor` | `YamaEngine/World/WeatherSystem.cs` | 207 |
| `DataLayer` | `DataLayer` | `DataLayer(string name)` | `YamaEngine/World/WorldStreamingGrid.cs` | 341 |
| `DataLayer` | `WorldStreamingGridCell` | `StreamingLayer DataLayer` | `YamaEngine/World/SceneStreamingSystem.cs` | 753 |
| `DataLayerCount` | `WorldStreamingGridSystem` | `int DataLayerCount` | `YamaEngine/World/WorldStreamingGrid.cs` | 665 |
| `DataType` | `PCGPin` | `PCGDataType DataType` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 422 |
| `DayLengthSeconds` | `DayNightCycle` | `float DayLengthSeconds = 1200f` | `YamaEngine/World/WeatherSystem.cs` | 181 |
| `DayOfYear` | `DayNightCycle` | `int DayOfYear = 172` | `YamaEngine/World/WeatherSystem.cs` | 185 |
| `DecayTau` | `LightningSystem` | `float DecayTau = 0.25f` | `YamaEngine/World/WeatherSystem.cs` | 625 |
| `Default` | `PCGExecutionParams` | `static PCGExecutionParams Default` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1862 |
| `Default` | `StreamingOptions` | `static StreamingOptions Default` | `YamaEngine/World/WorldStreamingGrid.cs` | 232 |
| `DefaultLod0Distance` | `GrassConstants` | `const float DefaultLod0Distance = 35.0f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 58 |
| `DefaultLod1Distance` | `GrassConstants` | `const float DefaultLod1Distance = 120.0f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 61 |
| `Density` | `FogSystem` | `float Density = 0.02f` | `YamaEngine/World/WeatherSystem.cs` | 424 |
| `Density` | `GrassType` | `float Density = 4.0f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 256 |
| `Density` | `PCGPoint` | `float Density` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 142 |
| `Density` | `VolumetricCloudInterface` | `float Density = 1f` | `YamaEngine/World/WeatherSystem.cs` | 765 |
| `DensityScale` | `GrassLayer` | `float DensityScale = 1.0f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 318 |
| `Description` | `LevelData` | `string Description` | `YamaEngine/World/WorldStreamingGrid.cs` | 271 |
| `Despawn` | `ECSInstanceSpawner` | `void Despawn(int entityId)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1075 |
| `DespawnAll` | `ECSInstanceSpawner` | `void DespawnAll()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1082 |
| `DestroyOnUnload` | `StreamingProxyComponent` | `bool DestroyOnUnload` | `YamaEngine/World/WorldStreamingSystem.cs` | 396 |
| `DetailRes` | `TerrainConfig` | `int DetailRes = 1024; public float DetailDist = 200, GrassDist = 120, TreeDist = 2000` | `YamaEngine/World/TerrainSystem.cs` | 7 |
| `Device` | `LandscapeGrassSystem` | `RHIDevice Device` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1391 |
| `Device` | `WeatherSystem` | `RHIDevice? Device` | `YamaEngine/World/WeatherSystem.cs` | 923 |
| `DifferenceNode` | `DifferenceNode` | `DifferenceNode() : base("Difference")` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1522 |
| `Direction` | `CelestialBody` | `Vector3 Direction` | `YamaEngine/World/WeatherSystem.cs` | 102 |
| `Direction` | `PCGPin` | `PCGPinDirection Direction` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 424 |
| `Dirty` | `GrassChunk` | `bool Dirty = true` | `YamaEngine/World/LandscapeGrassSystem.cs` | 402 |
| `Disconnect` | `PCGGraph` | `void Disconnect(PCGEdge edge)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 607 |
| `Dispose` | `GrassChunkPool` | `void Dispose()` | `YamaEngine/World/LandscapeGrassSystem.cs` | 549 |
| `Dispose` | `GrassInteractionSystem` | `void Dispose()` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1359 |
| `Dispose` | `GrassRenderer` | `void Dispose()` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1185 |
| `Dispose` | `LandscapeGrassSystem` | `void Dispose()` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1489 |
| `Dispose` | `StreamingThreadPool` | `void Dispose()` | `YamaEngine/World/StreamingSystem.cs` | 451 |
| `DistanceScore` | `PriorityRequest` | `float DistanceScore` | `YamaEngine/World/StreamingSystem.cs` | 555 |
| `DistanceTo` | `StreamingChunk` | `float DistanceTo(Vector3 point)` | `YamaEngine/World/WorldStreamingSystem.cs` | 126 |
| `DistanceToCamera` | `StreamingLevel` | `float DistanceToCamera` | `YamaEngine/World/SceneStreamingSystem.cs` | 87 |
| `DistanceToPoint` | `WorldBounds` | `float DistanceToPoint(Vector3 p)` | `YamaEngine/World/StreamingSystem.cs` | 108 |
| `DistanceWeight` | `ResourcePriorityScheduler` | `float DistanceWeight` | `YamaEngine/World/StreamingSystem.cs` | 479 |
| `DistanceWeight` | `StreamingOptions` | `float DistanceWeight` | `YamaEngine/World/WorldStreamingGrid.cs` | 221 |
| `DurationMs` | `PartitionLoadJob` | `float DurationMs` | `YamaEngine/World/WorldStreamingGrid.cs` | 530 |
| `ECS` | `PCGExecutionContext` | `EntityComponentSystem? ECS` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 732 |
| `ECSInstanceSpawner` | `ECSInstanceSpawner` | `ECSInstanceSpawner(EntityComponentSystem ecs, IEnumerable<PCGAssetVariant>? variants = null, int seed = 0)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1016 |
| `Edges` | `PCGGraph` | `List<PCGEdge> Edges` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 575 |
| `ElapsedMs` | `PCGExecutionStats` | `double ElapsedMs` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 716 |
| `Elevation` | `CelestialBody` | `float Elevation` | `YamaEngine/World/WeatherSystem.cs` | 98 |
| `Empty` | `PCGBounds` | `static PCGBounds Empty` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 79 |
| `EnableContactAO` | `GrassType` | `bool EnableContactAO = true` | `YamaEngine/World/LandscapeGrassSystem.cs` | 293 |
| `EnableDataLayers` | `StreamingOptions` | `bool EnableDataLayers` | `YamaEngine/World/WorldStreamingGrid.cs` | 194 |
| `EnableFrustumCulling` | `StreamingConfig` | `bool EnableFrustumCulling = true` | `YamaEngine/World/WorldStreamingSystem.cs` | 252 |
| `EnableFrustumCulling` | `VisibilityManager` | `bool EnableFrustumCulling` | `YamaEngine/World/StreamingSystem.cs` | 657 |
| `EnableHlod` | `StreamingOptions` | `bool EnableHlod` | `YamaEngine/World/WorldStreamingGrid.cs` | 197 |
| `EnableLightning` | `WeatherProfile` | `bool EnableLightning` | `YamaEngine/World/WeatherSystem.cs` | 322 |
| `EnablePhysics` | `TerrainConfig` | `bool EnablePhysics = true, EnableGrass = true, EnableTrees = true` | `YamaEngine/World/TerrainSystem.cs` | 10 |
| `EnablePredictiveLoading` | `StreamingOptions` | `bool EnablePredictiveLoading` | `YamaEngine/World/WorldStreamingGrid.cs` | 212 |
| `EnablePredictiveLoading` | `StreamingSystem` | `bool EnablePredictiveLoading` | `YamaEngine/World/StreamingSystem.cs` | 820 |
| `EnableStreamingVolumes` | `StreamingConfig` | `bool EnableStreamingVolumes = true` | `YamaEngine/World/WorldStreamingSystem.cs` | 255 |
| `Enabled` | `GrassLayer` | `bool Enabled = true` | `YamaEngine/World/LandscapeGrassSystem.cs` | 320 |
| `Enabled` | `HLODManager` | `bool Enabled` | `YamaEngine/World/SceneStreamingSystem.cs` | 999 |
| `Enabled` | `LandscapeGrassComponent` | `bool Enabled` | `YamaEngine/World/LandscapeGrassSystem.cs` | 364 |
| `Enabled` | `LightningSystem` | `bool Enabled` | `YamaEngine/World/WeatherSystem.cs` | 619 |
| `Enabled` | `StreamingVolumeComponent` | `bool Enabled` | `YamaEngine/World/StreamingSystem.cs` | 156 |
| `Enabled` | `VolumetricCloudInterface` | `bool Enabled = true` | `YamaEngine/World/WeatherSystem.cs` | 771 |
| `Encapsulate` | `PCGBounds` | `void Encapsulate(Vector3 p)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 97 |
| `Encapsulate` | `PCGBounds` | `void Encapsulate(PCGBounds b)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 105 |
| `EncodeKey` | `GrassPlacementSystem` | `static long EncodeKey(int gx, int gz)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 796 |
| `EntityIds` | `StreamingLevel` | `List<int> EntityIds` | `YamaEngine/World/SceneStreamingSystem.cs` | 181 |
| `Erode` | `TerrainHeightmap` | `void Erode(int iters=500, float rain=0.01f)` | `YamaEngine/World/TerrainSystem.cs` | 78 |
| `Error` | `PartitionLoadJob` | `Exception? Error` | `YamaEngine/World/WorldStreamingGrid.cs` | 536 |
| `Error` | `StreamingSystem` | `Exception? Error` | `YamaEngine/World/StreamingSystem.cs` | 1417 |
| `ErrorMessage` | `PartitionLoadJob` | `string? ErrorMessage` | `YamaEngine/World/WorldStreamingGrid.cs` | 541 |
| `ErrorMessage` | `StreamingSystem` | `string? ErrorMessage` | `YamaEngine/World/StreamingSystem.cs` | 1419 |
| `EstimatedMemoryUsage` | `StreamingLevel` | `long EstimatedMemoryUsage` | `YamaEngine/World/SceneStreamingSystem.cs` | 75 |
| `EvictionRatio` | `StreamingConfig` | `float EvictionRatio = 0.15f` | `YamaEngine/World/WorldStreamingSystem.cs` | 246 |
| `Execute` | `AttrOp` | `override void Execute(PCGExecutionContext ctx)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1593 |
| `Execute` | `DifferenceNode` | `override void Execute(PCGExecutionContext ctx)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1529 |
| `Execute` | `FilterMode` | `override void Execute(PCGExecutionContext ctx)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1458 |
| `Execute` | `IntersectionNode` | `override void Execute(PCGExecutionContext ctx)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1562 |
| `Execute` | `MergeNode` | `override void Execute(PCGExecutionContext ctx)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1506 |
| `Execute` | `MeshSamplerNode` | `override void Execute(PCGExecutionContext ctx)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1692 |
| `Execute` | `Mode` | `override void Execute(PCGExecutionContext ctx)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1108 |
| `Execute` | `ModifyMode` | `override void Execute(PCGExecutionContext ctx)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1302 |
| `Execute` | `PCGGraphExecutor` | `PCGExecutionStats Execute(PCGGraph graph, PCGExecutionContext ctx)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 776 |
| `Execute` | `PCGGraphNode` | `abstract void Execute(PCGExecutionContext ctx)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 561 |
| `Execute` | `ScatterMode` | `override void Execute(PCGExecutionContext ctx)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1346 |
| `Execute` | `SpawnInstanceNode` | `override void Execute(PCGExecutionContext ctx)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1825 |
| `Execute` | `SplineShape` | `override void Execute(PCGExecutionContext ctx)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1642 |
| `Execute` | `TerrainSamplerNode` | `override void Execute(PCGExecutionContext ctx)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1761 |
| `Execute` | `TransformPointsNode` | `override void Execute(PCGExecutionContext ctx)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1261 |
| `Expand` | `PCGBounds` | `PCGBounds Expand(Vector3 amount)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 121 |
| `Extents` | `WorldBounds` | `Vector3 Extents` | `YamaEngine/World/StreamingSystem.cs` | 95 |
| `Fbm` | `PCGNoise` | `static float Fbm(float x, float y, int octaves = 4, float persistence = 0.5f, float lacunarity = 2.0f)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 907 |
| `FilePath` | `SubLevelData` | `string FilePath` | `YamaEngine/World/WorldStreamingGrid.cs` | 384 |
| `FilterNode` | `FilterMode` | `FilterNode() : base("Filter")` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1451 |
| `FindNode` | `PCGGraph` | `PCGGraphNode? FindNode(string name)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 669 |
| `FlashIntensity` | `LightningSystem` | `float FlashIntensity` | `YamaEngine/World/WeatherSystem.cs` | 632 |
| `FlushReleases` | `GrassChunkPool` | `void FlushReleases()` | `YamaEngine/World/LandscapeGrassSystem.cs` | 531 |
| `Fog` | `WeatherProfile` | `FogType Fog = FogType.None` | `YamaEngine/World/WeatherSystem.cs` | 308 |
| `FogDensity` | `WeatherProfile` | `float FogDensity = 0.02f` | `YamaEngine/World/WeatherSystem.cs` | 310 |
| `FogHeightFalloff` | `WeatherProfile` | `float FogHeightFalloff = 0.5f` | `YamaEngine/World/WeatherSystem.cs` | 314 |
| `FogStartHeight` | `WeatherProfile` | `float FogStartHeight = 0f` | `YamaEngine/World/WeatherSystem.cs` | 312 |
| `ForceLoadCell` | `WorldStreamingGridSystem` | `void ForceLoadCell(int x, int y, int z)` | `YamaEngine/World/WorldStreamingGrid.cs` | 1603 |
| `ForceLoadChunk` | `WorldStreamingSystem` | `void ForceLoadChunk(Guid chunkId)` | `YamaEngine/World/WorldStreamingSystem.cs` | 1273 |
| `ForceLoadLevel` | `SceneStreamingManager` | `void ForceLoadLevel(Guid levelId)` | `YamaEngine/World/SceneStreamingSystem.cs` | 658 |
| `ForceUnloadChunk` | `WorldStreamingSystem` | `void ForceUnloadChunk(Guid chunkId)` | `YamaEngine/World/WorldStreamingSystem.cs` | 1285 |
| `ForestGenerator` | `ForestGenerator` | `ForestGenerator(IPCGTerrainSampler terrain, Vector2 extent, float maxSlopeDeg = 30f)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1995 |
| `FrameLoadBudgetUsedMs` | `StreamingMetrics` | `float FrameLoadBudgetUsedMs` | `YamaEngine/World/StreamingSystem.cs` | 224 |
| `FrequencyPerMinute` | `LightningSystem` | `float FrequencyPerMinute = 6f` | `YamaEngine/World/WeatherSystem.cs` | 621 |
| `FromCenterSize` | `WorldBounds` | `static WorldBounds FromCenterSize(Vector3 center, Vector3 size)` | `YamaEngine/World/StreamingSystem.cs` | 124 |
| `FromMinMax` | `WorldBounds` | `static WorldBounds FromMinMax(Vector3 min, Vector3 max)` | `YamaEngine/World/StreamingSystem.cs` | 119 |
| `FromNode` | `PCGEdge` | `PCGGraphNode FromNode` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 454 |
| `FromPin` | `PCGEdge` | `PCGPin FromPin` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 450 |
| `FrustumPlane0` | `GrassCullCB` | `Vector4 FrustumPlane0` | `YamaEngine/World/LandscapeGrassSystem.cs` | 159 |
| `FrustumPlane1` | `GrassCullCB` | `Vector4 FrustumPlane1` | `YamaEngine/World/LandscapeGrassSystem.cs` | 161 |
| `FrustumPlane2` | `GrassCullCB` | `Vector4 FrustumPlane2` | `YamaEngine/World/LandscapeGrassSystem.cs` | 163 |
| `FrustumPlane3` | `GrassCullCB` | `Vector4 FrustumPlane3` | `YamaEngine/World/LandscapeGrassSystem.cs` | 165 |
| `FrustumPlane4` | `GrassCullCB` | `Vector4 FrustumPlane4` | `YamaEngine/World/LandscapeGrassSystem.cs` | 167 |
| `FrustumPlane5` | `GrassCullCB` | `Vector4 FrustumPlane5` | `YamaEngine/World/LandscapeGrassSystem.cs` | 169 |
| `GameplayRefCount` | `StreamingLevel` | `int GameplayRefCount` | `YamaEngine/World/SceneStreamingSystem.cs` | 81 |
| `Gen` | `Patch` | `void Gen(TerrainHeightmap hm,float sp=2f,float j=0.5f,int max=10000)` | `YamaEngine/World/TerrainSystem.cs` | 148 |
| `Gen` | `T` | `void Gen(TerrainHeightmap hm,int c,float mn=1,float mx=450,int max=5000)` | `YamaEngine/World/TerrainSystem.cs` | 165 |
| `Generate` | `CityGenerator` | `PCGPointData Generate(int seed, IPCGSpawner? spawner = null, int maxPoints = 2000)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 2097 |
| `Generate` | `ForestGenerator` | `PCGPointData Generate(int seed, IPCGSpawner? spawner = null, int maxPoints = 5000)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 2035 |
| `Generate` | `GrassFieldGenerator` | `PCGPointData Generate(int seed, IPCGSpawner? spawner = null, int maxPoints = 20000)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 2211 |
| `Generate` | `RockDistributionGenerator` | `PCGPointData Generate(int seed, IPCGSpawner? spawner = null, int maxPoints = 3000)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 2151 |
| `GenerateDefaultHLODLevels` | `HLODManager` | `void GenerateDefaultHLODLevels(float farDistance = 2000f)` | `YamaEngine/World/SceneStreamingSystem.cs` | 1050 |
| `GenerateFlat` | `TerrainHeightmap` | `void GenerateFlat()` | `YamaEngine/World/TerrainSystem.cs` | 59 |
| `GenerateInstances` | `GrassRenderer` | `void GenerateInstances(` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1084 |
| `GeneratePerlin` | `TerrainHeightmap` | `void GeneratePerlin(float amp=50, float freq=0.005f, int octs=4)` | `YamaEngine/World/TerrainSystem.cs` | 61 |
| `Get` | `TerrainSplatmap` | `float Get(int x,int y,int l)` | `YamaEngine/World/TerrainSystem.cs` | 118 |
| `GetActiveCells` | `WorldStreamingGridSystem` | `List<WorldCell> GetActiveCells()` | `YamaEngine/World/WorldStreamingGrid.cs` | 1575 |
| `GetAllDataLayers` | `WorldStreamingGridSystem` | `List<DataLayer> GetAllDataLayers()` | `YamaEngine/World/WorldStreamingGrid.cs` | 1644 |
| `GetAllHlodClusters` | `WorldStreamingGridSystem` | `List<HlodCluster> GetAllHlodClusters()` | `YamaEngine/World/WorldStreamingGrid.cs` | 1766 |
| `GetAllLevels` | `WorldStreamingGridSystem` | `List<LevelData> GetAllLevels()` | `YamaEngine/World/WorldStreamingGrid.cs` | 771 |
| `GetAllSubLevels` | `WorldStreamingGridSystem` | `List<SubLevelData> GetAllSubLevels()` | `YamaEngine/World/WorldStreamingGrid.cs` | 1700 |
| `GetAssetPaths` | `StreamingLevel` | `List<string> GetAssetPaths(StreamingLodQuality lod)` | `YamaEngine/World/SceneStreamingSystem.cs` | 217 |
| `GetAttributes` | `PCGPoint` | `Dictionary<string, object> GetAttributes()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 178 |
| `GetCellAt` | `LevelData` | `WorldCell? GetCellAt(Vector3 worldPos)` | `YamaEngine/World/WorldStreamingGrid.cs` | 284 |
| `GetCellAt` | `WorldStreamingGridSystem` | `WorldCell? GetCellAt(Vector3 worldPos)` | `YamaEngine/World/WorldStreamingGrid.cs` | 814 |
| `GetCellsInFrustum` | `WorldStreamingGridSystem` | `List<WorldCell> GetCellsInFrustum(Matrix4x4 viewProj)` | `YamaEngine/World/WorldStreamingGrid.cs` | 1532 |
| `GetCellsInRadius` | `WorldStreamingGridSystem` | `List<WorldCell> GetCellsInRadius(Vector3 center, int radiusInCells)` | `YamaEngine/World/WorldStreamingGrid.cs` | 838 |
| `GetCellsInRange` | `WorldStreamingGrid` | `List<WorldStreamingGridCell> GetCellsInRange(Vector3 center, float radius)` | `YamaEngine/World/SceneStreamingSystem.cs` | 935 |
| `GetChunk` | `WorldStreamingSystem` | `StreamingChunk? GetChunk(int gridX, int gridY, int gridZ, StreamingLayer layer)` | `YamaEngine/World/WorldStreamingSystem.cs` | 568 |
| `GetChunksAt` | `WorldStreamingSystem` | `List<StreamingChunk> GetChunksAt(int gridX, int gridY, int gridZ)` | `YamaEngine/World/WorldStreamingSystem.cs` | 579 |
| `GetDataLayer` | `WorldStreamingGridSystem` | `DataLayer? GetDataLayer(Guid id)` | `YamaEngine/World/WorldStreamingGrid.cs` | 1640 |
| `GetEntitiesInView` | `WorldStreamingGridSystem` | `List<int> GetEntitiesInView(Vector3 viewpoint, float radius)` | `YamaEngine/World/WorldStreamingGrid.cs` | 1580 |
| `GetEntityCountInActiveCells` | `WorldStreamingGridSystem` | `int GetEntityCountInActiveCells()` | `YamaEngine/World/WorldStreamingGrid.cs` | 1592 |
| `GetExecutionLevels` | `PCGGraph` | `List<List<IPCGNode>> GetExecutionLevels()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 624 |
| `GetH` | `TerrainHeightmap` | `float GetH(int x, int y)` | `YamaEngine/World/TerrainSystem.cs` | 41 |
| `GetHLODAsset` | `HLODManager` | `string GetHLODAsset(string regionKey, int hlodLevel)` | `YamaEngine/World/SceneStreamingSystem.cs` | 1031 |
| `GetHLODLevelForDistance` | `HLODManager` | `int GetHLODLevelForDistance(float distance)` | `YamaEngine/World/SceneStreamingSystem.cs` | 1010 |
| `GetHlodClusterForCell` | `WorldStreamingGridSystem` | `HlodCluster? GetHlodClusterForCell(Guid cellId)` | `YamaEngine/World/WorldStreamingGrid.cs` | 1761 |
| `GetInputPins` | `PCGGraphNode` | `IReadOnlyList<PCGPin> GetInputPins()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 516 |
| `GetInputPins` | `TerrainSystem` | `object[] GetInputPins()` | `YamaEngine/EngineSubsystemScaffold.cs` | 247 |
| `GetLevel` | `WorldComposition` | `StreamingLevel? GetLevel(Guid id)` | `YamaEngine/World/StreamingSystem.cs` | 606 |
| `GetLevelByName` | `WorldComposition` | `StreamingLevel? GetLevelByName(string name)` | `YamaEngine/World/StreamingSystem.cs` | 608 |
| `GetLevelsInState` | `WorldComposition` | `List<StreamingLevel> GetLevelsInState(StreamingLevelState state)` | `YamaEngine/World/StreamingSystem.cs` | 623 |
| `GetLevelsNear` | `WorldComposition` | `List<StreamingLevel> GetLevelsNear(Vector3 position, float maxDistance)` | `YamaEngine/World/StreamingSystem.cs` | 631 |
| `GetLoadRadius` | `WorldStreamingSystem` | `int GetLoadRadius(StreamingLayer layer)` | `YamaEngine/World/WorldStreamingSystem.cs` | 1335 |
| `GetLoadedChunks` | `WorldStreamingSystem` | `List<StreamingChunk> GetLoadedChunks()` | `YamaEngine/World/WorldStreamingSystem.cs` | 1320 |
| `GetLoadedLevelsNear` | `SceneStreamingManager` | `List<StreamingLevel> GetLoadedLevelsNear(Vector3 position, float radius)` | `YamaEngine/World/SceneStreamingSystem.cs` | 677 |
| `GetLoadingChunks` | `WorldStreamingSystem` | `List<StreamingChunk> GetLoadingChunks()` | `YamaEngine/World/WorldStreamingSystem.cs` | 1325 |
| `GetMoonDirection` | `WeatherSystem` | `Vector3 GetMoonDirection()` | `YamaEngine/World/WeatherSystem.cs` | 1087 |
| `GetOrCreateCell` | `WorldStreamingGridSystem` | `WorldCell GetOrCreateCell(int x, int y, int z)` | `YamaEngine/World/WorldStreamingGrid.cs` | 783 |
| `GetOutputPins` | `PCGGraphNode` | `IReadOnlyList<PCGPin> GetOutputPins()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 518 |
| `GetOutputPins` | `TerrainSystem` | `object[] GetOutputPins()` | `YamaEngine/EngineSubsystemScaffold.cs` | 248 |
| `GetProfile` | `DebugInfo` | `string GetProfile(TerrainHeightmap hm)` | `YamaEngine/World/TerrainSystem.cs` | 214 |
| `GetProfile` | `WeatherStateMachine` | `WeatherProfile GetProfile(WeatherType t)` | `YamaEngine/World/WeatherSystem.cs` | 878 |
| `GetSkyColors` | `WeatherSystem` | `(Vector3 zenith, Vector3 horizon) GetSkyColors()` | `YamaEngine/World/WeatherSystem.cs` | 1064 |
| `GetStarIntensity` | `WeatherSystem` | `float GetStarIntensity()` | `YamaEngine/World/WeatherSystem.cs` | 1079 |
| `GetStatsString` | `WorldStreamingGridSystem` | `string GetStatsString()` | `YamaEngine/World/WorldStreamingGrid.cs` | 1810 |
| `GetStatsString` | `WorldStreamingSystem` | `string GetStatsString()` | `YamaEngine/World/WorldStreamingSystem.cs` | 1380 |
| `GetSubLevel` | `WorldStreamingGridSystem` | `SubLevelData? GetSubLevel(Guid id)` | `YamaEngine/World/WorldStreamingGrid.cs` | 1696 |
| `GetVolumes` | `WorldStreamingSystem` | `List<StreamingVolume> GetVolumes()` | `YamaEngine/World/WorldStreamingSystem.cs` | 1330 |
| `GetWorldVertices` | `PCGPrimitiveData` | `List<Vector3> GetWorldVertices()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 302 |
| `GlobalDensityScale` | `LandscapeGrassComponent` | `float GlobalDensityScale` | `YamaEngine/World/LandscapeGrassSystem.cs` | 368 |
| `GlobalHysteresisDelay` | `SceneStreamingManager` | `float GlobalHysteresisDelay` | `YamaEngine/World/SceneStreamingSystem.cs` | 362 |
| `GpuAllocated` | `GrassChunk` | `bool GpuAllocated` | `YamaEngine/World/LandscapeGrassSystem.cs` | 404 |
| `Graph` | `PCGComponent` | `PCGGraph? Graph` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1880 |
| `GrassChunkPool` | `GrassChunkPool` | `GrassChunkPool(RHIDevice device)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 451 |
| `GrassFieldGenerator` | `GrassFieldGenerator` | `GrassFieldGenerator(IPCGTerrainSampler terrain, Vector2 extent, float maxSlopeDeg = 25f)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 2173 |
| `GrassInteractionSystem` | `GrassInteractionSystem` | `GrassInteractionSystem(RHIDevice device)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1238 |
| `GrassPlacementSystem` | `GrassPlacementSystem` | `GrassPlacementSystem(TerrainSystem terrain, GrassChunkPool chunkPool)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 596 |
| `GrassRenderer` | `GrassRenderer` | `GrassRenderer(RHIDevice device)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 829 |
| `GrassRenderer` | `GrassRenderer` | `GrassRenderer(RHIDevice device, YamaEngine.Rendering.FoliageRenderConfig config) : this(device)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 841 |
| `GridColumns` | `WorldStreamingGrid` | `int GridColumns` | `YamaEngine/World/SceneStreamingSystem.cs` | 781 |
| `GridRows` | `WorldStreamingGrid` | `int GridRows` | `YamaEngine/World/SceneStreamingSystem.cs` | 784 |
| `GridToWorld` | `GrassPlacementSystem` | `static Vector3 GridToWorld(int gx, int gz)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 792 |
| `GridToWorldCenter` | `WorldStreamingSystem` | `Vector3 GridToWorldCenter(int gridX, int gridY, int gridZ)` | `YamaEngine/World/WorldStreamingSystem.cs` | 602 |
| `GridX` | `GrassChunk` | `int GridX` | `YamaEngine/World/LandscapeGrassSystem.cs` | 392 |
| `GridX` | `StreamingChunk` | `int GridX` | `YamaEngine/World/WorldStreamingSystem.cs` | 67 |
| `GridX` | `WorldCell` | `int GridX` | `YamaEngine/World/WorldStreamingGrid.cs` | 101 |
| `GridY` | `StreamingChunk` | `int GridY` | `YamaEngine/World/WorldStreamingSystem.cs` | 69 |
| `GridY` | `WorldCell` | `int GridY` | `YamaEngine/World/WorldStreamingGrid.cs` | 102 |
| `GridZ` | `GrassChunk` | `int GridZ` | `YamaEngine/World/LandscapeGrassSystem.cs` | 394 |
| `GridZ` | `StreamingChunk` | `int GridZ` | `YamaEngine/World/WorldStreamingSystem.cs` | 71 |
| `GridZ` | `WorldCell` | `int GridZ` | `YamaEngine/World/WorldStreamingGrid.cs` | 103 |
| `GustFrequency` | `GrassRenderCB` | `float GustFrequency` | `YamaEngine/World/LandscapeGrassSystem.cs` | 199 |
| `GustFrequency` | `LandscapeGrassSystem` | `float GustFrequency = 1.5f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1408 |
| `GustFrequency` | `WindField` | `float GustFrequency = 0.3f` | `YamaEngine/World/WeatherSystem.cs` | 491 |
| `GustStrength` | `GrassRenderCB` | `float GustStrength` | `YamaEngine/World/LandscapeGrassSystem.cs` | 197 |
| `GustStrength` | `LandscapeGrassSystem` | `float GustStrength = 0.2f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1406 |
| `HLODAssetPath` | `StreamingLevel` | `string HLODAssetPath` | `YamaEngine/World/SceneStreamingSystem.cs` | 108 |
| `HLODLevels` | `HLODManager` | `List<HLODLevel> HLODLevels` | `YamaEngine/World/SceneStreamingSystem.cs` | 993 |
| `HalfExtents` | `StreamingVolumeComponent` | `Vector3 HalfExtents` | `YamaEngine/World/StreamingSystem.cs` | 150 |
| `HasAttribute` | `PCGPoint` | `readonly bool HasAttribute(string key)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 195 |
| `HasAvailableSlot` | `StreamingThreadPool` | `bool HasAvailableSlot` | `YamaEngine/World/StreamingSystem.cs` | 398 |
| `HasPrediction` | `PredictiveStreamingLoader` | `bool HasPrediction` | `YamaEngine/World/StreamingSystem.cs` | 313 |
| `Height` | `PrecipitationSystem` | `float Height = 300f` | `YamaEngine/World/WeatherSystem.cs` | 543 |
| `HeightFalloff` | `FogSystem` | `float HeightFalloff = 0.5f` | `YamaEngine/World/WeatherSystem.cs` | 428 |
| `HeightRange` | `TerrainHeightmap` | `float HeightRange` | `YamaEngine/World/TerrainSystem.cs` | 26 |
| `HeightTexture` | `TerrainHeightmap` | `RHITexture HeightTexture` | `YamaEngine/World/TerrainSystem.cs` | 33 |
| `Heightmap` | `TerrainSystem` | `TerrainHeightmap Heightmap` | `YamaEngine/EngineSubsystemScaffold.cs` | 240 |
| `HlodAssetId` | `WorldCell` | `Guid? HlodAssetId` | `YamaEngine/World/WorldStreamingGrid.cs` | 129 |
| `HlodClusterCount` | `WorldStreamingGridSystem` | `int HlodClusterCount` | `YamaEngine/World/WorldStreamingGrid.cs` | 671 |
| `HlodDefaultSwitchDistance` | `StreamingOptions` | `float HlodDefaultSwitchDistance` | `YamaEngine/World/WorldStreamingGrid.cs` | 200 |
| `HlodLodLevel` | `HlodCluster` | `int HlodLodLevel = 3` | `YamaEngine/World/WorldStreamingGrid.cs` | 451 |
| `HlodMeshAssetId` | `HlodCluster` | `Guid HlodMeshAssetId` | `YamaEngine/World/WorldStreamingGrid.cs` | 445 |
| `HlodSwitchDistance` | `WorldCell` | `float HlodSwitchDistance = 512f` | `YamaEngine/World/WorldStreamingGrid.cs` | 132 |
| `HysteresisDelay` | `StreamingLevel` | `float HysteresisDelay` | `YamaEngine/World/SceneStreamingSystem.cs` | 96 |
| `HysteresisFrames` | `VisibilityManager` | `int HysteresisFrames` | `YamaEngine/World/StreamingSystem.cs` | 660 |
| `HysteresisTimer` | `StreamingLevel` | `float HysteresisTimer` | `YamaEngine/World/SceneStreamingSystem.cs` | 93 |
| `IPCGNode` | `PCGGraph` | `T AddNode<T>(T node) where T : IPCGNode` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 580 |
| `Id` | `DataLayer` | `Guid Id` | `YamaEngine/World/WorldStreamingGrid.cs` | 303 |
| `Id` | `HlodCluster` | `Guid Id` | `YamaEngine/World/WorldStreamingGrid.cs` | 439 |
| `Id` | `PCGEdge` | `Guid Id` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 448 |
| `Id` | `PCGGraphNode` | `Guid Id` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 496 |
| `Id` | `PCGPin` | `Guid Id` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 418 |
| `Id` | `StreamingLevel` | `Guid Id` | `YamaEngine/World/SceneStreamingSystem.cs` | 146 |
| `Id` | `SubLevelData` | `Guid Id` | `YamaEngine/World/WorldStreamingGrid.cs` | 378 |
| `Id` | `WorldCell` | `Guid Id` | `YamaEngine/World/WorldStreamingGrid.cs` | 104 |
| `ImportanceScore` | `PriorityRequest` | `float ImportanceScore` | `YamaEngine/World/StreamingSystem.cs` | 557 |
| `ImportanceWeight` | `ResourcePriorityScheduler` | `float ImportanceWeight` | `YamaEngine/World/StreamingSystem.cs` | 481 |
| `ImportanceWeight` | `StreamingLevel` | `float ImportanceWeight` | `YamaEngine/World/SceneStreamingSystem.cs` | 161 |
| `ImportanceWeight` | `StreamingOptions` | `float ImportanceWeight` | `YamaEngine/World/WorldStreamingGrid.cs` | 224 |
| `ImportanceWeight` | `WorldCell` | `float ImportanceWeight = 1f` | `YamaEngine/World/WorldStreamingGrid.cs` | 138 |
| `InViewDirection` | `StreamingLevel` | `bool InViewDirection` | `YamaEngine/World/SceneStreamingSystem.cs` | 90 |
| `IndexBuffer` | `StreamingChunk` | `RHIBuffer? IndexBuffer` | `YamaEngine/World/WorldStreamingSystem.cs` | 118 |
| `IndexCountPerInstance` | `GrassCullCB` | `uint IndexCountPerInstance` | `YamaEngine/World/LandscapeGrassSystem.cs` | 153 |
| `IndexCountPerInstance` | `GrassIndirectArgs` | `uint IndexCountPerInstance` | `YamaEngine/World/LandscapeGrassSystem.cs` | 133 |
| `IndirectArgsBuffer` | `GrassChunk` | `RHIBuffer IndirectArgsBuffer` | `YamaEngine/World/LandscapeGrassSystem.cs` | 410 |
| `Initialize` | `GrassRenderer` | `void Initialize()` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1076 |
| `InputPins` | `PCGGraphNode` | `IReadOnlyList<PCGPin> InputPins` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 509 |
| `InstanceBuffer` | `GrassChunk` | `RHIBuffer InstanceBuffer` | `YamaEngine/World/LandscapeGrassSystem.cs` | 406 |
| `InstanceCount` | `GrassCullCB` | `uint InstanceCount` | `YamaEngine/World/LandscapeGrassSystem.cs` | 149 |
| `InstanceCount` | `GrassIndirectArgs` | `uint InstanceCount` | `YamaEngine/World/LandscapeGrassSystem.cs` | 135 |
| `InstanceSRV` | `GrassChunk` | `RHIDescriptorHandle InstanceSRV` | `YamaEngine/World/LandscapeGrassSystem.cs` | 412 |
| `Intensity` | `CelestialBody` | `float Intensity` | `YamaEngine/World/WeatherSystem.cs` | 104 |
| `Intensity` | `PrecipitationSystem` | `float Intensity = 1f` | `YamaEngine/World/WeatherSystem.cs` | 539 |
| `Interaction` | `LandscapeGrassSystem` | `GrassInteractionSystem Interaction` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1397 |
| `InteractionMapSize` | `GrassConstants` | `const int InteractionMapSize = 512` | `YamaEngine/World/LandscapeGrassSystem.cs` | 70 |
| `InteractionRadius` | `GrassRenderCB` | `float InteractionRadius` | `YamaEngine/World/LandscapeGrassSystem.cs` | 203 |
| `InteractionRecoverTau` | `GrassConstants` | `const float InteractionRecoverTau = 2.5f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 76 |
| `InteractionSRV` | `GrassInteractionSystem` | `RHIDescriptorHandle InteractionSRV` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1235 |
| `InteractionWorldRadius` | `GrassConstants` | `const float InteractionWorldRadius = 64.0f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 73 |
| `InteractorCount` | `GrassInteractionCB` | `uint InteractorCount` | `YamaEngine/World/LandscapeGrassSystem.cs` | 219 |
| `Interactors0` | `GrassInteractionCB` | `Vector4 Interactors0` | `YamaEngine/World/LandscapeGrassSystem.cs` | 229 |
| `Interactors1` | `GrassInteractionCB` | `Vector4 Interactors1` | `YamaEngine/World/LandscapeGrassSystem.cs` | 230 |
| `Interactors2` | `GrassInteractionCB` | `Vector4 Interactors2` | `YamaEngine/World/LandscapeGrassSystem.cs` | 231 |
| `Interactors3` | `GrassInteractionCB` | `Vector4 Interactors3` | `YamaEngine/World/LandscapeGrassSystem.cs` | 232 |
| `IntersectionNode` | `IntersectionNode` | `IntersectionNode() : base("Intersection")` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1555 |
| `InvisibleFrames` | `StreamingLevel` | `int InvisibleFrames` | `YamaEngine/World/SceneStreamingSystem.cs` | 163 |
| `IsAlwaysLoaded` | `StreamingChunk` | `bool IsAlwaysLoaded` | `YamaEngine/World/WorldStreamingSystem.cs` | 107 |
| `IsAlwaysLoaded` | `WorldCell` | `bool IsAlwaysLoaded` | `YamaEngine/World/WorldStreamingGrid.cs` | 115 |
| `IsCancelled` | `PartitionLoadJob` | `bool IsCancelled` | `YamaEngine/World/WorldStreamingGrid.cs` | 539 |
| `IsCancelled` | `StreamingSystem` | `bool IsCancelled` | `YamaEngine/World/StreamingSystem.cs` | 1418 |
| `IsChunkVisible` | `WorldStreamingSystem` | `bool IsChunkVisible(StreamingChunk chunk)` | `YamaEngine/World/WorldStreamingSystem.cs` | 661 |
| `IsDirty` | `PCGComponent` | `bool IsDirty` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1884 |
| `IsDirty` | `PCGGraph` | `bool IsDirty` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 577 |
| `IsDirty` | `PCGGraphNode` | `bool IsDirty` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 500 |
| `IsEnabled` | `StreamingVolume` | `bool IsEnabled = true` | `YamaEngine/World/WorldStreamingSystem.cs` | 162 |
| `IsFrustumVisible` | `StreamingLevel` | `bool IsFrustumVisible` | `YamaEngine/World/SceneStreamingSystem.cs` | 147 |
| `IsFrustumVisible` | `WorldCell` | `bool IsFrustumVisible` | `YamaEngine/World/WorldStreamingGrid.cs` | 141 |
| `IsGenerated` | `HlodCluster` | `bool IsGenerated` | `YamaEngine/World/WorldStreamingGrid.cs` | 469 |
| `IsHiddenByStreaming` | `StreamingProxyComponent` | `bool IsHiddenByStreaming` | `YamaEngine/World/WorldStreamingSystem.cs` | 398 |
| `IsInViewDirection` | `StreamingPriority` | `static bool IsInViewDirection(Vector3 cameraPos, Vector3 cameraForward, Vector3 levelCenter, float fovHalfAngle = 1.0f)` | `YamaEngine/World/SceneStreamingSystem.cs` | 278 |
| `IsLoaded` | `DataLayer` | `bool IsLoaded` | `YamaEngine/World/WorldStreamingGrid.cs` | 312 |
| `IsPersistent` | `StreamingChunk` | `bool IsPersistent` | `YamaEngine/World/WorldStreamingSystem.cs` | 104 |
| `IsPersistent` | `StreamingLevel` | `bool IsPersistent` | `YamaEngine/World/SceneStreamingSystem.cs` | 157 |
| `IsPersistent` | `SubLevelData` | `bool IsPersistent` | `YamaEngine/World/WorldStreamingGrid.cs` | 396 |
| `IsPersistent` | `WorldCell` | `bool IsPersistent` | `YamaEngine/World/WorldStreamingGrid.cs` | 114 |
| `IsStreaming` | `LevelData` | `bool IsStreaming` | `YamaEngine/World/WorldStreamingGrid.cs` | 272 |
| `IsUnload` | `PartitionLoadRequest` | `bool IsUnload` | `YamaEngine/World/WorldStreamingGrid.cs` | 494 |
| `IsUnload` | `StreamingRequest` | `bool IsUnload` | `YamaEngine/World/WorldStreamingSystem.cs` | 190 |
| `IsUsingHlod` | `WorldCell` | `bool IsUsingHlod` | `YamaEngine/World/WorldStreamingGrid.cs` | 135 |
| `IsValid` | `PCGBounds` | `readonly bool IsValid` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 76 |
| `IsVisible` | `DataLayer` | `bool IsVisible` | `YamaEngine/World/WorldStreamingGrid.cs` | 315 |
| `IsVisible` | `StreamingLevel` | `bool IsVisible` | `YamaEngine/World/SceneStreamingSystem.cs` | 155 |
| `LOD` | `GrassChunk` | `GrassLODLevel LOD = GrassLODLevel.Culled` | `YamaEngine/World/LandscapeGrassSystem.cs` | 400 |
| `LOD` | `GrassCluster` | `GrassLODLevel LOD` | `YamaEngine/World/LandscapeGrassSystem.cs` | 348 |
| `LOD0` | `TerrainConfig` | `float LOD0 = 100, LOD1 = 200, LOD2 = 500, LOD3 = 1000` | `YamaEngine/World/TerrainSystem.cs` | 9 |
| `LODDistanceFactor` | `StreamingOptions` | `float LODDistanceFactor` | `YamaEngine/World/WorldStreamingGrid.cs` | 189 |
| `LandscapeGrassSystem` | `LandscapeGrassSystem` | `LandscapeGrassSystem(RHIDevice device, TerrainSystem terrain, EntityComponentSystem ecs)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1418 |
| `LastAccessTime` | `StreamingChunk` | `DateTime LastAccessTime = DateTime.Now` | `YamaEngine/World/WorldStreamingSystem.cs` | 95 |
| `LastAccessTime` | `WorldCell` | `DateTime LastAccessTime` | `YamaEngine/World/WorldStreamingGrid.cs` | 112 |
| `LastLoadDurationMs` | `StreamingLevel` | `float LastLoadDurationMs` | `YamaEngine/World/SceneStreamingSystem.cs` | 175 |
| `LastStreamedLod` | `WorldCell` | `float LastStreamedLod` | `YamaEngine/World/WorldStreamingGrid.cs` | 117 |
| `Latitude` | `DayNightCycle` | `float Latitude = 35f * MathF.PI / 180f` | `YamaEngine/World/WeatherSystem.cs` | 183 |
| `Layer` | `StreamingChunk` | `StreamingLayer Layer` | `YamaEngine/World/WorldStreamingSystem.cs` | 74 |
| `Layer` | `StreamingLevel` | `StreamingLayer Layer` | `YamaEngine/World/SceneStreamingSystem.cs` | 105 |
| `LayerGroup` | `DataLayer` | `string LayerGroup` | `YamaEngine/World/WorldStreamingGrid.cs` | 327 |
| `Layers` | `LandscapeGrassComponent` | `List<GrassLayer> Layers` | `YamaEngine/World/LandscapeGrassSystem.cs` | 360 |
| `Lerp` | `WeatherMathHelper` | `static float Lerp(float a, float b, float t)` | `YamaEngine/World/WeatherSystem.cs` | 889 |
| `Lerp` | `WeatherProfile` | `static WeatherProfile Lerp(WeatherProfile a, WeatherProfile b, float t)` | `YamaEngine/World/WeatherSystem.cs` | 386 |
| `Level` | `HLODLevel` | `int Level` | `YamaEngine/World/SceneStreamingSystem.cs` | 968 |
| `Level` | `LoadRequest` | `StreamingLevel Level` | `YamaEngine/World/SceneStreamingSystem.cs` | 309 |
| `LevelCount` | `WorldStreamingGridSystem` | `int LevelCount` | `YamaEngine/World/WorldStreamingGrid.cs` | 649 |
| `LevelId` | `StreamingLevel` | `Guid LevelId` | `YamaEngine/World/SceneStreamingSystem.cs` | 54 |
| `LevelId` | `StreamingSystem` | `Guid LevelId` | `YamaEngine/World/StreamingSystem.cs` | 1402 |
| `LevelId` | `StreamingSystem` | `Guid LevelId` | `YamaEngine/World/StreamingSystem.cs` | 1409 |
| `LevelId` | `StreamingVolumeComponent` | `Guid LevelId` | `YamaEngine/World/StreamingSystem.cs` | 141 |
| `LevelName` | `StreamingLevel` | `string LevelName` | `YamaEngine/World/SceneStreamingSystem.cs` | 48 |
| `Levels` | `SceneStreamingManager` | `List<StreamingLevel> Levels` | `YamaEngine/World/SceneStreamingSystem.cs` | 338 |
| `Levels` | `WorldComposition` | `IReadOnlyList<StreamingLevel> Levels` | `YamaEngine/World/StreamingSystem.cs` | 575 |
| `LevelsLoaded` | `StreamingMetrics` | `int LevelsLoaded` | `YamaEngine/World/StreamingSystem.cs` | 205 |
| `LevelsVisible` | `StreamingMetrics` | `int LevelsVisible` | `YamaEngine/World/StreamingSystem.cs` | 206 |
| `LightningFrequency` | `WeatherProfile` | `float LightningFrequency = 6f` | `YamaEngine/World/WeatherSystem.cs` | 324 |
| `LoadBudgetMsPerFrame` | `StreamingOptions` | `float LoadBudgetMsPerFrame` | `YamaEngine/World/WorldStreamingGrid.cs` | 206 |
| `LoadCancellationToken` | `StreamingChunk` | `CancellationTokenSource? LoadCancellationToken` | `YamaEngine/World/WorldStreamingSystem.cs` | 113 |
| `LoadCellRadius` | `WorldStreamingGrid` | `int LoadCellRadius` | `YamaEngine/World/SceneStreamingSystem.cs` | 793 |
| `LoadCts` | `StreamingLevel` | `CancellationTokenSource? LoadCts` | `YamaEngine/World/SceneStreamingSystem.cs` | 171 |
| `LoadCts` | `WorldCell` | `CancellationTokenSource? LoadCts` | `YamaEngine/World/WorldStreamingGrid.cs` | 147 |
| `LoadOnEnter` | `StreamingVolumeComponent` | `bool LoadOnEnter` | `YamaEngine/World/StreamingSystem.cs` | 159 |
| `LoadProgress` | `StreamingChunk` | `float LoadProgress` | `YamaEngine/World/WorldStreamingSystem.cs` | 80 |
| `LoadProgress` | `StreamingLevel` | `float LoadProgress` | `YamaEngine/World/SceneStreamingSystem.cs` | 99 |
| `LoadProgress` | `SubLevelData` | `float LoadProgress` | `YamaEngine/World/WorldStreamingGrid.cs` | 390 |
| `LoadProgress` | `WorldCell` | `float LoadProgress` | `YamaEngine/World/WorldStreamingGrid.cs` | 109 |
| `LoadRadius` | `DataLayer` | `float LoadRadius` | `YamaEngine/World/WorldStreamingGrid.cs` | 321 |
| `LoadRadius` | `StreamingLevel` | `float LoadRadius` | `YamaEngine/World/SceneStreamingSystem.cs` | 57 |
| `LoadRadius` | `StreamingOptions` | `int LoadRadius` | `YamaEngine/World/WorldStreamingGrid.cs` | 183 |
| `LoadRequest` | `LoadRequest` | `LoadRequest(StreamingLevel level, float priority, bool isLoad)` | `YamaEngine/World/SceneStreamingSystem.cs` | 313 |
| `LoadStartMs` | `StreamingLevel` | `long LoadStartMs` | `YamaEngine/World/SceneStreamingSystem.cs` | 173 |
| `LoadTask` | `StreamingLevel` | `Task LoadTask` | `YamaEngine/World/SceneStreamingSystem.cs` | 102 |
| `LoadTask` | `WorldCell` | `Task? LoadTask` | `YamaEngine/World/WorldStreamingGrid.cs` | 150 |
| `LoadedActors` | `StreamingLevel` | `List<string> LoadedActors` | `YamaEngine/World/SceneStreamingSystem.cs` | 66 |
| `LoadedBytes` | `PartitionLoadJob` | `long LoadedBytes` | `YamaEngine/World/WorldStreamingGrid.cs` | 533 |
| `LoadedBytes` | `StreamingSystem` | `long LoadedBytes` | `YamaEngine/World/StreamingSystem.cs` | 1416 |
| `LoadedCells` | `WorldStreamingGrid` | `List<WorldStreamingGridCell> LoadedCells` | `YamaEngine/World/SceneStreamingSystem.cs` | 790 |
| `LoadedChunkCount` | `WorldStreamingSystem` | `int LoadedChunkCount` | `YamaEngine/World/WorldStreamingSystem.cs` | 474 |
| `LoadedLevelCount` | `SceneStreamingManager` | `int LoadedLevelCount` | `YamaEngine/World/SceneStreamingSystem.cs` | 404 |
| `LoadedState` | `StreamingLevel` | `StreamingLevelState LoadedState` | `YamaEngine/World/SceneStreamingSystem.cs` | 63 |
| `LoadingCellCount` | `WorldStreamingGridSystem` | `int LoadingCellCount` | `YamaEngine/World/WorldStreamingGrid.cs` | 648 |
| `LoadingChunkCount` | `WorldStreamingSystem` | `int LoadingChunkCount` | `YamaEngine/World/WorldStreamingSystem.cs` | 476 |
| `LoadingLevelCount` | `SceneStreamingManager` | `int LoadingLevelCount` | `YamaEngine/World/SceneStreamingSystem.cs` | 405 |
| `LoadingScreenActive` | `SceneStreamingManager` | `bool LoadingScreenActive` | `YamaEngine/World/SceneStreamingSystem.cs` | 395 |
| `LoadingScreenLevelName` | `SceneStreamingManager` | `string LoadingScreenLevelName` | `YamaEngine/World/SceneStreamingSystem.cs` | 398 |
| `Lod` | `StreamingSystem` | `StreamingLodQuality Lod` | `YamaEngine/World/StreamingSystem.cs` | 1404 |
| `Lod` | `StreamingSystem` | `StreamingLodQuality Lod` | `YamaEngine/World/StreamingSystem.cs` | 1410 |
| `Lod0Distance` | `GrassType` | `float Lod0Distance = GrassConstants.DefaultLod0Distance` | `YamaEngine/World/LandscapeGrassSystem.cs` | 288 |
| `Lod1Distance` | `GrassType` | `float Lod1Distance = GrassConstants.DefaultLod1Distance` | `YamaEngine/World/LandscapeGrassSystem.cs` | 290 |
| `LodDistances` | `WorldCell` | `float[] LodDistances =` | `YamaEngine/World/WorldStreamingGrid.cs` | 153 |
| `LookAheadSeconds` | `PredictiveStreamingLoader` | `float LookAheadSeconds` | `YamaEngine/World/StreamingSystem.cs` | 304 |
| `MapSize` | `GrassInteractionCB` | `uint MapSize` | `YamaEngine/World/LandscapeGrassSystem.cs` | 223 |
| `MarkCellPersistent` | `WorldStreamingGridSystem` | `void MarkCellPersistent(Guid cellId)` | `YamaEngine/World/WorldStreamingGrid.cs` | 1615 |
| `MarkChunkPersistent` | `WorldStreamingSystem` | `void MarkChunkPersistent(Guid chunkId, bool persistent = true)` | `YamaEngine/World/WorldStreamingSystem.cs` | 1293 |
| `MarkDirty` | `PCGExecutionSystem` | `void MarkDirty(EntityComponentSystem ecs, int entityId)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1967 |
| `MarkDirty` | `PCGGraphNode` | `void MarkDirty()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 558 |
| `MarkForRelease` | `GrassChunkPool` | `void MarkForRelease(int gridX, int gridZ)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 520 |
| `MaterialId` | `GrassType` | `Guid MaterialId = Guid.Empty` | `YamaEngine/World/LandscapeGrassSystem.cs` | 253 |
| `MaterialId` | `PCGAssetVariant` | `Guid MaterialId` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 983 |
| `MaterialId` | `PCGPrimitiveData` | `Guid MaterialId` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 297 |
| `Max` | `PCGBounds` | `Vector3 Max` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 73 |
| `Max` | `WorldBounds` | `Vector3 Max` | `YamaEngine/World/StreamingSystem.cs` | 98 |
| `MaxActiveCells` | `StreamingOptions` | `int MaxActiveCells` | `YamaEngine/World/WorldStreamingGrid.cs` | 186 |
| `MaxAsyncLoads` | `SceneStreamingManager` | `int MaxAsyncLoads` | `YamaEngine/World/SceneStreamingSystem.cs` | 392 |
| `MaxCellsPerHLOD` | `HLODLevel` | `int MaxCellsPerHLOD` | `YamaEngine/World/SceneStreamingSystem.cs` | 980 |
| `MaxClustersPerChunk` | `GrassConstants` | `const int MaxClustersPerChunk = 4096` | `YamaEngine/World/LandscapeGrassSystem.cs` | 52 |
| `MaxConcurrency` | `StreamingThreadPool` | `int MaxConcurrency` | `YamaEngine/World/StreamingSystem.cs` | 389 |
| `MaxConcurrentLoads` | `StreamingConfig` | `int MaxConcurrentLoads = 4` | `YamaEngine/World/WorldStreamingSystem.cs` | 237 |
| `MaxConcurrentLoads` | `StreamingOptions` | `int MaxConcurrentLoads` | `YamaEngine/World/WorldStreamingGrid.cs` | 185 |
| `MaxConcurrentLoads` | `StreamingSystem` | `int MaxConcurrentLoads` | `YamaEngine/World/StreamingSystem.cs` | 817 |
| `MaxConcurrentUploads` | `StreamingConfig` | `int MaxConcurrentUploads = 2` | `YamaEngine/World/WorldStreamingSystem.cs` | 240 |
| `MaxDistance` | `HLODLevel` | `float MaxDistance` | `YamaEngine/World/SceneStreamingSystem.cs` | 974 |
| `MaxHeight` | `GrassType` | `float MaxHeight = float.MaxValue` | `YamaEngine/World/LandscapeGrassSystem.cs` | 273 |
| `MaxHeight` | `TerrainHeightmap` | `float MaxHeight` | `YamaEngine/World/TerrainSystem.cs` | 30 |
| `MaxLoadTimeMs` | `StreamingMetrics` | `float MaxLoadTimeMs` | `YamaEngine/World/StreamingSystem.cs` | 200 |
| `MaxLoadTimePerFrameMs` | `StreamingSystem` | `float MaxLoadTimePerFrameMs` | `YamaEngine/World/StreamingSystem.cs` | 814 |
| `MaxLoadsPerFrame` | `SceneStreamingManager` | `int MaxLoadsPerFrame` | `YamaEngine/World/SceneStreamingSystem.cs` | 365 |
| `MaxPoints` | `PCGExecutionContext` | `int MaxPoints = int.MaxValue` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 746 |
| `MaxPoints` | `PCGExecutionParams` | `int MaxPoints` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1860 |
| `MaxScale` | `GrassType` | `float MaxScale = 1.4f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 260 |
| `MaxSlope` | `GrassType` | `float MaxSlope = 55.0f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 269 |
| `MaxTrees` | `TerrainConfig` | `int MaxTrees = 5000, MaxGrass = 10000` | `YamaEngine/World/TerrainSystem.cs` | 8 |
| `MaxUnloadsPerFrame` | `SceneStreamingManager` | `int MaxUnloadsPerFrame` | `YamaEngine/World/SceneStreamingSystem.cs` | 368 |
| `MaxVisibilityDistance` | `VisibilityManager` | `float MaxVisibilityDistance` | `YamaEngine/World/StreamingSystem.cs` | 663 |
| `MaxVisible` | `GrassCullCB` | `uint MaxVisible` | `YamaEngine/World/LandscapeGrassSystem.cs` | 151 |
| `MemoryBudget` | `SceneStreamingManager` | `long MemoryBudget` | `YamaEngine/World/SceneStreamingSystem.cs` | 347 |
| `MemoryBudgetBytes` | `StreamingMetrics` | `long MemoryBudgetBytes` | `YamaEngine/World/StreamingSystem.cs` | 211 |
| `MemoryBudgetBytes` | `StreamingSystem` | `long MemoryBudgetBytes` | `YamaEngine/World/StreamingSystem.cs` | 830 |
| `MemoryBudgetKB` | `StreamingConfig` | `long MemoryBudgetKB = 2 * 1024 * 1024; // 2 GB` | `YamaEngine/World/WorldStreamingSystem.cs` | 243 |
| `MemoryBudgetKB` | `StreamingOptions` | `long MemoryBudgetKB` | `YamaEngine/World/WorldStreamingGrid.cs` | 209 |
| `MemoryBudgetManager` | `MemoryBudgetManager` | `MemoryBudgetManager(long budgetKB, float evictionRatio)` | `YamaEngine/World/WorldStreamingSystem.cs` | 289 |
| `MemoryFootprintBytes` | `StreamingLevel` | `long MemoryFootprintBytes` | `YamaEngine/World/SceneStreamingSystem.cs` | 177 |
| `MemoryFootprintKB` | `DataLayer` | `long MemoryFootprintKB` | `YamaEngine/World/WorldStreamingGrid.cs` | 336 |
| `MemoryFootprintKB` | `SubLevelData` | `long MemoryFootprintKB` | `YamaEngine/World/WorldStreamingGrid.cs` | 405 |
| `MemoryFootprintKB` | `WorldCell` | `long MemoryFootprintKB` | `YamaEngine/World/WorldStreamingGrid.cs` | 118 |
| `MemoryKB` | `HlodCluster` | `long MemoryKB` | `YamaEngine/World/WorldStreamingGrid.cs` | 466 |
| `MemoryKB` | `StreamingChunk` | `long MemoryKB` | `YamaEngine/World/WorldStreamingSystem.cs` | 101 |
| `MemoryManager` | `StreamingSystem` | `MemoryBudgetManager MemoryManager` | `YamaEngine/World/StreamingSystem.cs` | 850 |
| `MemoryUsage` | `WorldStreamingGridCell` | `long MemoryUsage` | `YamaEngine/World/SceneStreamingSystem.cs` | 747 |
| `MemoryUsageKB` | `WorldStreamingSystem` | `long MemoryUsageKB` | `YamaEngine/World/WorldStreamingSystem.cs` | 484 |
| `MemoryUsageRatio` | `StreamingMetrics` | `float MemoryUsageRatio` | `YamaEngine/World/StreamingSystem.cs` | 227 |
| `MemoryUsageRatio` | `WorldStreamingGridSystem` | `float MemoryUsageRatio` | `YamaEngine/World/WorldStreamingGrid.cs` | 661 |
| `MemoryUsageRatio` | `WorldStreamingSystem` | `float MemoryUsageRatio` | `YamaEngine/World/WorldStreamingSystem.cs` | 486 |
| `MergeNode` | `MergeNode` | `MergeNode() : base("Merge")` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1497 |
| `MergedMeshAsset` | `HLODLevel` | `string MergedMeshAsset` | `YamaEngine/World/SceneStreamingSystem.cs` | 983 |
| `Mesh` | `PCGPrimitiveData` | `EditableMesh? Mesh` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 293 |
| `MeshId` | `GrassType` | `Guid MeshId = Guid.Empty` | `YamaEngine/World/LandscapeGrassSystem.cs` | 249 |
| `MeshId` | `PCGAssetVariant` | `Guid MeshId` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 981 |
| `MeshId` | `PCGPrimitiveData` | `Guid MeshId` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 295 |
| `MeshSamplerNode` | `MeshSamplerNode` | `MeshSamplerNode() : base("MeshSampler")` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1686 |
| `Metrics` | `StreamingSystem` | `StreamingMetrics Metrics` | `YamaEngine/World/StreamingSystem.cs` | 847 |
| `Min` | `PCGBounds` | `Vector3 Min` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 71 |
| `Min` | `WorldBounds` | `Vector3 Min` | `YamaEngine/World/StreamingSystem.cs` | 97 |
| `MinDistance` | `HLODLevel` | `float MinDistance` | `YamaEngine/World/SceneStreamingSystem.cs` | 971 |
| `MinHeight` | `GrassType` | `float MinHeight = float.MinValue` | `YamaEngine/World/LandscapeGrassSystem.cs` | 271 |
| `MinHeight` | `TerrainHeightmap` | `float MinHeight` | `YamaEngine/World/TerrainSystem.cs` | 28 |
| `MinScale` | `GrassType` | `float MinScale = 0.8f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 258 |
| `MinSlope` | `GrassType` | `float MinSlope = 0.0f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 267 |
| `MinSpeedThreshold` | `PredictiveStreamingLoader` | `float MinSpeedThreshold` | `YamaEngine/World/StreamingSystem.cs` | 307 |
| `ModifiedTime` | `LevelData` | `DateTime ModifiedTime` | `YamaEngine/World/WorldStreamingGrid.cs` | 274 |
| `Moon` | `DayNightCycle` | `CelestialBody Moon` | `YamaEngine/World/WeatherSystem.cs` | 192 |
| `MoonIlluminanceScale` | `DayNightCycle` | `float MoonIlluminanceScale = 0.3f` | `YamaEngine/World/WeatherSystem.cs` | 215 |
| `MoonPhase` | `DayNightCycle` | `float MoonPhase = 0.5f` | `YamaEngine/World/WeatherSystem.cs` | 187 |
| `Name` | `DataLayer` | `string Name` | `YamaEngine/World/WorldStreamingGrid.cs` | 306 |
| `Name` | `GrassPlacementSystem` | `string Name` | `YamaEngine/World/LandscapeGrassSystem.cs` | 586 |
| `Name` | `GrassType` | `string Name = "Grass"` | `YamaEngine/World/LandscapeGrassSystem.cs` | 246 |
| `Name` | `LevelData` | `string Name` | `YamaEngine/World/WorldStreamingGrid.cs` | 265 |
| `Name` | `PCGAssetVariant` | `string Name = string.Empty` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 979 |
| `Name` | `PCGAttributeMetadata` | `string Name = string.Empty` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 219 |
| `Name` | `PCGExecutionSystem` | `string Name` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1899 |
| `Name` | `PCGGraph` | `string Name` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 571 |
| `Name` | `PCGGraphNode` | `string Name` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 498 |
| `Name` | `PCGPin` | `string Name` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 420 |
| `Name` | `StreamingLevel` | `string Name` | `YamaEngine/World/SceneStreamingSystem.cs` | 151 |
| `Name` | `StreamingSystem` | `string Name` | `YamaEngine/World/StreamingSystem.cs` | 841 |
| `Name` | `StreamingVolume` | `string Name = ""` | `YamaEngine/World/WorldStreamingSystem.cs` | 144 |
| `Name` | `SubLevelData` | `string Name` | `YamaEngine/World/WorldStreamingGrid.cs` | 381 |
| `Name` | `WorldCell` | `string Name` | `YamaEngine/World/WorldStreamingGrid.cs` | 105 |
| `Name` | `WorldStreamingSystem` | `string Name` | `YamaEngine/World/WorldStreamingSystem.cs` | 420 |
| `NewGuid` | `LevelData` | `Guid Id = Guid.NewGuid()` | `YamaEngine/World/WorldStreamingGrid.cs` | 267 |
| `NewGuid` | `StreamingChunk` | `Guid Id = Guid.NewGuid()` | `YamaEngine/World/WorldStreamingSystem.cs` | 64 |
| `NewGuid` | `StreamingVolume` | `Guid Id = Guid.NewGuid()` | `YamaEngine/World/WorldStreamingSystem.cs` | 141 |
| `NextFloat` | `PCGRng` | `float NextFloat()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 863 |
| `NextInsideUnitSphere` | `PCGRng` | `Vector3 NextInsideUnitSphere()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 872 |
| `NextInt` | `PCGRng` | `int NextInt(int n)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 867 |
| `NextInt` | `PCGRng` | `int NextInt(int a, int b)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 869 |
| `NextRange` | `PCGRng` | `float NextRange(float a, float b)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 865 |
| `Nodes` | `PCGGraph` | `List<IPCGNode> Nodes` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 573 |
| `NodesExecuted` | `PCGExecutionStats` | `int NodesExecuted` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 718 |
| `Normal` | `GrassCluster` | `Vector3 Normal` | `YamaEngine/World/LandscapeGrassSystem.cs` | 338 |
| `Normal` | `GrassInstanceData` | `Vector3 Normal` | `YamaEngine/World/LandscapeGrassSystem.cs` | 116 |
| `Normal` | `TerrainHeightmap` | `Vector3 Normal(Vector3 w)` | `YamaEngine/World/TerrainSystem.cs` | 53 |
| `NormalTexture` | `TerrainHeightmap` | `RHITexture NormalTexture` | `YamaEngine/World/TerrainSystem.cs` | 35 |
| `OnCellActivated` | `WorldStreamingGridSystem` | `event Action<WorldCell>? OnCellActivated` | `YamaEngine/World/WorldStreamingGrid.cs` | 695 |
| `OnCellDeactivated` | `WorldStreamingGridSystem` | `event Action<WorldCell>? OnCellDeactivated` | `YamaEngine/World/WorldStreamingGrid.cs` | 698 |
| `OnCellLoaded` | `WorldStreamingGridSystem` | `event Action<WorldCell>? OnCellLoaded` | `YamaEngine/World/WorldStreamingGrid.cs` | 687 |
| `OnCellStateChanged` | `WorldStreamingGrid` | `Action<WorldStreamingGridCell, StreamingLevelState> OnCellStateChanged` | `YamaEngine/World/SceneStreamingSystem.cs` | 805 |
| `OnCellUnloaded` | `WorldStreamingGridSystem` | `event Action<WorldCell>? OnCellUnloaded` | `YamaEngine/World/WorldStreamingGrid.cs` | 688 |
| `OnChunkLoaded` | `MemoryBudgetManager` | `void OnChunkLoaded(StreamingChunk chunk)` | `YamaEngine/World/WorldStreamingSystem.cs` | 296 |
| `OnChunkLoaded` | `WorldStreamingSystem` | `event Action<StreamingChunk>? OnChunkLoaded` | `YamaEngine/World/WorldStreamingSystem.cs` | 491 |
| `OnChunkUnloaded` | `MemoryBudgetManager` | `void OnChunkUnloaded(StreamingChunk chunk)` | `YamaEngine/World/WorldStreamingSystem.cs` | 304 |
| `OnChunkUnloaded` | `WorldStreamingSystem` | `event Action<StreamingChunk>? OnChunkUnloaded` | `YamaEngine/World/WorldStreamingSystem.cs` | 493 |
| `OnDataLayerStateChanged` | `WorldStreamingGridSystem` | `event Action<DataLayer, bool>? OnDataLayerStateChanged` | `YamaEngine/World/WorldStreamingGrid.cs` | 701 |
| `OnEnter` | `StreamingVolume` | `Action<StreamingVolume>? OnEnter` | `YamaEngine/World/WorldStreamingSystem.cs` | 168 |
| `OnExit` | `StreamingVolume` | `Action<StreamingVolume>? OnExit` | `YamaEngine/World/WorldStreamingSystem.cs` | 171 |
| `OnHlodSwitch` | `WorldStreamingGridSystem` | `event Action<WorldCell, bool>? OnHlodSwitch` | `YamaEngine/World/WorldStreamingGrid.cs` | 713 |
| `OnLevelHidden` | `StreamingSystem` | `event Action<StreamingLevel>? OnLevelHidden` | `YamaEngine/World/StreamingSystem.cs` | 781 |
| `OnLevelLoadFailed` | `StreamingSystem` | `event Action<StreamingLevel, string>? OnLevelLoadFailed` | `YamaEngine/World/StreamingSystem.cs` | 783 |
| `OnLevelLoadStart` | `SceneStreamingManager` | `Action<StreamingLevel> OnLevelLoadStart` | `YamaEngine/World/SceneStreamingSystem.cs` | 383 |
| `OnLevelLoaded` | `MemoryBudgetManager` | `void OnLevelLoaded(StreamingLevel level)` | `YamaEngine/World/WorldStreamingSystem.cs` | 310 |
| `OnLevelLoaded` | `SceneStreamingManager` | `Action<StreamingLevel> OnLevelLoaded` | `YamaEngine/World/SceneStreamingSystem.cs` | 377 |
| `OnLevelLoaded` | `StreamingSystem` | `event Action<StreamingLevel>? OnLevelLoaded` | `YamaEngine/World/StreamingSystem.cs` | 775 |
| `OnLevelLoaded` | `WorldStreamingGridSystem` | `event Action<LevelData>? OnLevelLoaded` | `YamaEngine/World/WorldStreamingGrid.cs` | 689 |
| `OnLevelUnloaded` | `MemoryBudgetManager` | `void OnLevelUnloaded(StreamingLevel level)` | `YamaEngine/World/WorldStreamingSystem.cs` | 318 |
| `OnLevelUnloaded` | `SceneStreamingManager` | `Action<StreamingLevel> OnLevelUnloaded` | `YamaEngine/World/SceneStreamingSystem.cs` | 380 |
| `OnLevelUnloaded` | `StreamingSystem` | `event Action<StreamingLevel>? OnLevelUnloaded` | `YamaEngine/World/StreamingSystem.cs` | 777 |
| `OnLevelVisible` | `StreamingSystem` | `event Action<StreamingLevel>? OnLevelVisible` | `YamaEngine/World/StreamingSystem.cs` | 779 |
| `OnLoadProgress` | `SceneStreamingManager` | `Action<string, float> OnLoadProgress` | `YamaEngine/World/SceneStreamingSystem.cs` | 374 |
| `OnLoadStateChanged` | `DataLayer` | `event Action<DataLayer, bool>? OnLoadStateChanged` | `YamaEngine/World/WorldStreamingGrid.cs` | 339 |
| `OnLoaded` | `SubLevelData` | `event Action<SubLevelData>? OnLoaded` | `YamaEngine/World/WorldStreamingGrid.cs` | 408 |
| `OnLogMessage` | `WorldStreamingGridSystem` | `event Action<string>? OnLogMessage` | `YamaEngine/World/WorldStreamingGrid.cs` | 690 |
| `OnLogMessage` | `WorldStreamingSystem` | `event Action<string>? OnLogMessage` | `YamaEngine/World/WorldStreamingSystem.cs` | 497 |
| `OnMemoryPressure` | `MemoryBudgetManager` | `event Action<float>? OnMemoryPressure` | `YamaEngine/World/WorldStreamingSystem.cs` | 285 |
| `OnMemoryPressure` | `StreamingSystem` | `event Action<float>? OnMemoryPressure` | `YamaEngine/World/StreamingSystem.cs` | 785 |
| `OnMemoryPressure` | `WorldStreamingGridSystem` | `event Action<float>? OnMemoryPressure` | `YamaEngine/World/WorldStreamingGrid.cs` | 710 |
| `OnMemoryPressure` | `WorldStreamingSystem` | `event Action<float>? OnMemoryPressure` | `YamaEngine/World/WorldStreamingSystem.cs` | 495 |
| `OnSubLevelLoaded` | `WorldStreamingGridSystem` | `event Action<SubLevelData>? OnSubLevelLoaded` | `YamaEngine/World/WorldStreamingGrid.cs` | 704 |
| `OnSubLevelUnloaded` | `WorldStreamingGridSystem` | `event Action<SubLevelData>? OnSubLevelUnloaded` | `YamaEngine/World/WorldStreamingGrid.cs` | 707 |
| `OnUnloaded` | `SubLevelData` | `event Action<SubLevelData>? OnUnloaded` | `YamaEngine/World/WorldStreamingGrid.cs` | 411 |
| `Optional` | `PCGPin` | `bool Optional` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 430 |
| `Options` | `WorldStreamingGridSystem` | `StreamingOptions Options` | `YamaEngine/World/WorldStreamingGrid.cs` | 651 |
| `OutputPins` | `PCGGraphNode` | `IReadOnlyList<PCGPin> OutputPins` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 511 |
| `OutputPointCount` | `PCGExecutionStats` | `int OutputPointCount` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 720 |
| `OverallLoadProgress` | `SceneStreamingManager` | `float OverallLoadProgress` | `YamaEngine/World/SceneStreamingSystem.cs` | 401 |
| `Owner` | `PCGPin` | `PCGGraphNode Owner` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 426 |
| `PCGBounds` | `PCGBounds` | `PCGBounds(Vector3 min, Vector3 max)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 85 |
| `PCGEdge` | `PCGEdge` | `PCGEdge(PCGPin from, PCGPin to)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 458 |
| `PCGExecutionContext` | `PCGExecutionContext` | `PCGExecutionContext(int seed = 0)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 756 |
| `PCGExecutionSystem` | `PCGExecutionSystem` | `PCGExecutionSystem()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1909 |
| `PCGExecutionSystem` | `PCGExecutionSystem` | `PCGExecutionSystem(TerrainSystem terrainSystem, IPCGSpawner? spawner = null)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1912 |
| `PCGGraphNode` | `PCGGraphNode` | `PCGGraphNode(string name)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 513 |
| `PCGPin` | `PCGPin` | `PCGPin(string name, PCGDataType type, PCGPinDirection dir, PCGGraphNode owner)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 432 |
| `PCGRng` | `PCGRng` | `PCGRng(int seed)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 860 |
| `Paint` | `TerrainSplatmap` | `void Paint(int cx,int cy,float r,int l,float s)` | `YamaEngine/World/TerrainSystem.cs` | 131 |
| `Parallel` | `PCGExecutionContext` | `bool Parallel` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 744 |
| `Parallel` | `PCGExecutionParams` | `bool Parallel` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1856 |
| `ParallelUsed` | `PCGExecutionStats` | `bool ParallelUsed` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 722 |
| `Parameters` | `PCGGraphNode` | `Dictionary<string, object> Parameters` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 506 |
| `Parameters` | `TerrainSystem` | `Dictionary<string, object> Parameters` | `YamaEngine/EngineSubsystemScaffold.cs` | 241 |
| `Params` | `PCGComponent` | `PCGExecutionParams Params` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1882 |
| `Particles` | `PrecipitationSystem` | `GPUParticleSystem? Particles` | `YamaEngine/World/WeatherSystem.cs` | 535 |
| `Particles` | `WeatherSystem` | `GPUParticleSystem? Particles` | `YamaEngine/World/WeatherSystem.cs` | 919 |
| `Path` | `LevelData` | `string Path` | `YamaEngine/World/WorldStreamingGrid.cs` | 266 |
| `PauseDayNight` | `WeatherSystem` | `bool PauseDayNight` | `YamaEngine/World/WeatherSystem.cs` | 944 |
| `PeakIntensity` | `LightningSystem` | `float PeakIntensity = 3f` | `YamaEngine/World/WeatherSystem.cs` | 623 |
| `PeakMemoryBytes` | `StreamingMetrics` | `long PeakMemoryBytes` | `YamaEngine/World/StreamingSystem.cs` | 202 |
| `PendingLoadRequests` | `WorldStreamingGridSystem` | `int PendingLoadRequests` | `YamaEngine/World/WorldStreamingGrid.cs` | 674 |
| `PendingLoadRequests` | `WorldStreamingSystem` | `int PendingLoadRequests` | `YamaEngine/World/WorldStreamingSystem.cs` | 480 |
| `PendingUnloadRequests` | `WorldStreamingSystem` | `int PendingUnloadRequests` | `YamaEngine/World/WorldStreamingSystem.cs` | 482 |
| `PersistentEditorCells` | `StreamingOptions` | `bool PersistentEditorCells` | `YamaEngine/World/WorldStreamingGrid.cs` | 188 |
| `Placement` | `LandscapeGrassSystem` | `GrassPlacementSystem Placement` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1393 |
| `PlacementJitter` | `GrassConstants` | `const float PlacementJitter = 0.45f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 55 |
| `PointGeneratorNode` | `Mode` | `PointGeneratorNode() : base("PointGenerator")` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1103 |
| `Policy` | `StreamingLevel` | `StreamingPolicy Policy` | `YamaEngine/World/SceneStreamingSystem.cs` | 153 |
| `Position` | `GrassCluster` | `Vector3 Position` | `YamaEngine/World/LandscapeGrassSystem.cs` | 336 |
| `Position` | `GrassInstanceData` | `Vector3 Position` | `YamaEngine/World/LandscapeGrassSystem.cs` | 112 |
| `Position` | `GrassInteractor` | `Vector3 Position` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1210 |
| `Position` | `PCGPoint` | `Vector3 Position` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 134 |
| `Precipitation` | `WeatherProfile` | `PrecipitationType Precipitation = PrecipitationType.None` | `YamaEngine/World/WeatherSystem.cs` | 304 |
| `PrecipitationIntensity` | `WeatherProfile` | `float PrecipitationIntensity = 1f` | `YamaEngine/World/WeatherSystem.cs` | 306 |
| `PrecipitationRadius` | `WeatherSystem` | `float PrecipitationRadius = 500f` | `YamaEngine/World/WeatherSystem.cs` | 946 |
| `PredictedPosition` | `PredictiveStreamingLoader` | `Vector3 PredictedPosition` | `YamaEngine/World/StreamingSystem.cs` | 316 |
| `PredictiveBoost` | `StreamingLevel` | `float PredictiveBoost` | `YamaEngine/World/SceneStreamingSystem.cs` | 159 |
| `PredictiveHitRate` | `StreamingMetrics` | `float PredictiveHitRate` | `YamaEngine/World/StreamingSystem.cs` | 220 |
| `PredictiveHits` | `StreamingMetrics` | `int PredictiveHits` | `YamaEngine/World/StreamingSystem.cs` | 214 |
| `PredictiveLookAheadSeconds` | `StreamingOptions` | `float PredictiveLookAheadSeconds` | `YamaEngine/World/WorldStreamingGrid.cs` | 215 |
| `PredictiveLookAheadSeconds` | `StreamingSystem` | `float PredictiveLookAheadSeconds` | `YamaEngine/World/StreamingSystem.cs` | 823 |
| `PredictiveScore` | `PriorityRequest` | `float PredictiveScore` | `YamaEngine/World/StreamingSystem.cs` | 558 |
| `PredictiveTotal` | `StreamingMetrics` | `int PredictiveTotal` | `YamaEngine/World/StreamingSystem.cs` | 217 |
| `PredictiveWeight` | `ResourcePriorityScheduler` | `float PredictiveWeight` | `YamaEngine/World/StreamingSystem.cs` | 482 |
| `Predictor` | `StreamingSystem` | `PredictiveStreamingLoader Predictor` | `YamaEngine/World/StreamingSystem.cs` | 856 |
| `PrevViewProjection` | `GrassRenderCB` | `Matrix4x4 PrevViewProjection` | `YamaEngine/World/LandscapeGrassSystem.cs` | 187 |
| `Priority` | `LoadRequest` | `float Priority` | `YamaEngine/World/SceneStreamingSystem.cs` | 310 |
| `Priority` | `PartitionLoadRequest` | `float Priority` | `YamaEngine/World/WorldStreamingGrid.cs` | 488 |
| `Priority` | `StreamingLevel` | `float Priority` | `YamaEngine/World/SceneStreamingSystem.cs` | 84 |
| `Priority` | `StreamingRequest` | `float Priority` | `YamaEngine/World/WorldStreamingSystem.cs` | 187 |
| `Priority` | `StreamingSystem` | `float Priority` | `YamaEngine/World/StreamingSystem.cs` | 1403 |
| `Priority` | `SubLevelData` | `float Priority` | `YamaEngine/World/WorldStreamingGrid.cs` | 399 |
| `PriorityBoost` | `StreamingVolumeComponent` | `float PriorityBoost` | `YamaEngine/World/StreamingSystem.cs` | 168 |
| `PriorityScore` | `StreamingChunk` | `float PriorityScore` | `YamaEngine/World/WorldStreamingSystem.cs` | 98 |
| `PriorityScore` | `WorldCell` | `float PriorityScore` | `YamaEngine/World/WorldStreamingGrid.cs` | 113 |
| `PriorityWeight` | `DataLayer` | `float PriorityWeight` | `YamaEngine/World/WorldStreamingGrid.cs` | 318 |
| `PuddleDepth` | `WeatherEnvironmentEffects` | `float PuddleDepth` | `YamaEngine/World/WeatherSystem.cs` | 703 |
| `QuadSize` | `TerrainHeightmap` | `float QuadSize` | `YamaEngine/World/TerrainSystem.cs` | 20 |
| `QueueLength` | `StreamingMetrics` | `int QueueLength` | `YamaEngine/World/StreamingSystem.cs` | 203 |
| `Radius` | `GrassInteractor` | `float Radius` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1214 |
| `Radius` | `StreamingVolumeComponent` | `float Radius` | `YamaEngine/World/StreamingSystem.cs` | 153 |
| `Random` | `PCGExecutionContext` | `PCGRng Random` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 738 |
| `Raycast` | `TerrainCollider` | `bool Raycast(Vector3 origin,Vector3 dir,out float t,out Vector3 hitPoint)` | `YamaEngine/World/TerrainSystem.cs` | 228 |
| `RecomputeBounds` | `PCGPointData` | `void RecomputeBounds()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 254 |
| `RecordLoad` | `StreamingMetrics` | `void RecordLoad(float durationMs, long memoryBytes)` | `YamaEngine/World/StreamingSystem.cs` | 232 |
| `RecordPredictiveHit` | `StreamingMetrics` | `void RecordPredictiveHit()` | `YamaEngine/World/StreamingSystem.cs` | 253 |
| `RecordPredictiveRequest` | `StreamingMetrics` | `void RecordPredictiveRequest()` | `YamaEngine/World/StreamingSystem.cs` | 258 |
| `RecordUnload` | `StreamingMetrics` | `void RecordUnload(long memoryBytes)` | `YamaEngine/World/StreamingSystem.cs` | 244 |
| `RecoverFactor` | `GrassInteractionCB` | `float RecoverFactor` | `YamaEngine/World/LandscapeGrassSystem.cs` | 221 |
| `ReferenceCount` | `StreamingChunk` | `int ReferenceCount` | `YamaEngine/World/WorldStreamingSystem.cs` | 110 |
| `ReferenceCount` | `WorldCell` | `int ReferenceCount` | `YamaEngine/World/WorldStreamingGrid.cs` | 116 |
| `Register` | `PCGNodeRegistry` | `static void Register(string typeId, Func<PCGGraphNode> factory)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 681 |
| `RegisterAttribute` | `PCGPointData` | `void RegisterAttribute(string name, Type type)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 261 |
| `RegisterChunk` | `WorldStreamingSystem` | `StreamingChunk RegisterChunk(int gridX, int gridY, int gridZ, StreamingLayer layer, BoundingBox bounds)` | `YamaEngine/World/WorldStreamingSystem.cs` | 540 |
| `RegisterEntity` | `WorldStreamingGridSystem` | `void RegisterEntity(int entityId, Vector3 position)` | `YamaEngine/World/WorldStreamingGrid.cs` | 856 |
| `RegisterHLODAsset` | `HLODManager` | `void RegisterHLODAsset(string regionKey, int hlodLevel, string assetPath)` | `YamaEngine/World/SceneStreamingSystem.cs` | 1041 |
| `RegisterLevel` | `SceneStreamingManager` | `void RegisterLevel(StreamingLevel level)` | `YamaEngine/World/SceneStreamingSystem.cs` | 411 |
| `RegisterVolume` | `WorldStreamingSystem` | `StreamingVolume RegisterVolume(string name, BoundingBox bounds)` | `YamaEngine/World/WorldStreamingSystem.cs` | 619 |
| `RegisteredTypes` | `PCGNodeRegistry` | `static IEnumerable<string> RegisteredTypes` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 688 |
| `ReleaseChunkReference` | `WorldStreamingSystem` | `void ReleaseChunkReference(Guid chunkId)` | `YamaEngine/World/WorldStreamingSystem.cs` | 1311 |
| `ReleaseForceLoad` | `SceneStreamingManager` | `void ReleaseForceLoad(Guid levelId)` | `YamaEngine/World/SceneStreamingSystem.cs` | 670 |
| `Remove` | `ResourcePriorityScheduler` | `void Remove(Guid resourceId)` | `YamaEngine/World/StreamingSystem.cs` | 503 |
| `RemoveCell` | `DataLayer` | `void RemoveCell(Guid cellId)` | `YamaEngine/World/WorldStreamingGrid.cs` | 361 |
| `RemoveCellFromDataLayer` | `WorldStreamingGridSystem` | `void RemoveCellFromDataLayer(Guid cellId, Guid layerId)` | `YamaEngine/World/WorldStreamingGrid.cs` | 1659 |
| `RemoveGameplayReference` | `StreamingLevel` | `void RemoveGameplayReference()` | `YamaEngine/World/SceneStreamingSystem.cs` | 138 |
| `RemoveLevel` | `WorldComposition` | `bool RemoveLevel(Guid id)` | `YamaEngine/World/StreamingSystem.cs` | 595 |
| `RemoveNode` | `PCGGraph` | `void RemoveNode(IPCGNode node)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 588 |
| `RemoveVolume` | `WorldStreamingSystem` | `bool RemoveVolume(Guid volumeId)` | `YamaEngine/World/WorldStreamingSystem.cs` | 634 |
| `Render` | `GrassRenderer` | `void Render(RHICommandList cmd, IEnumerable<GrassChunk> chunks, GrassRenderCB renderCB,` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1048 |
| `Render` | `GrassRenderer` | `void Render(RHICommandList cmd, Matrix4x4 viewProj, Vector3 cameraPos, RHITexture depth,` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1098 |
| `Render` | `LandscapeGrassSystem` | `void Render(RHICommandList cmd, Vector3 cameraPos, Matrix4x4 viewProj, float time,` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1458 |
| `RenderBillboardGrass` | `GrassRenderer` | `void RenderBillboardGrass(RHICommandList cmd,` | `YamaEngine/World/LandscapeGrassSystem.cs` | 856 |
| `RenderMeshGrass` | `GrassRenderer` | `void RenderMeshGrass(RHICommandList cmd, RHIBuffer billboardInstanceBuffer,` | `YamaEngine/World/LandscapeGrassSystem.cs` | 849 |
| `Renderer` | `LandscapeGrassSystem` | `GrassRenderer Renderer` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1395 |
| `RequestLoad` | `StreamingSystem` | `void RequestLoad(Guid levelId)` | `YamaEngine/World/StreamingSystem.cs` | 960 |
| `RequestTime` | `PartitionLoadRequest` | `DateTime RequestTime` | `YamaEngine/World/WorldStreamingGrid.cs` | 491 |
| `RequestTime` | `PriorityRequest` | `DateTime RequestTime` | `YamaEngine/World/StreamingSystem.cs` | 559 |
| `RequestTime` | `StreamingRequest` | `DateTime RequestTime` | `YamaEngine/World/WorldStreamingSystem.cs` | 193 |
| `RequestUnload` | `StreamingSystem` | `void RequestUnload(Guid levelId)` | `YamaEngine/World/StreamingSystem.cs` | 961 |
| `RequiredByGameplay` | `StreamingLevel` | `bool RequiredByGameplay` | `YamaEngine/World/SceneStreamingSystem.cs` | 78 |
| `Res` | `TerrainHeightmap` | `int Res` | `YamaEngine/World/TerrainSystem.cs` | 17 |
| `Reset` | `GrassChunk` | `void Reset(int gridX, int gridZ, Vector3 origin)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 426 |
| `Reset` | `LightningSystem` | `void Reset()` | `YamaEngine/World/WeatherSystem.cs` | 686 |
| `Reset` | `PredictiveStreamingLoader` | `void Reset()` | `YamaEngine/World/StreamingSystem.cs` | 365 |
| `Reset` | `WeatherEnvironmentEffects` | `void Reset()` | `YamaEngine/World/WeatherSystem.cs` | 745 |
| `Reset` | `WeatherSystem` | `void Reset()` | `YamaEngine/World/WeatherSystem.cs` | 1090 |
| `Resolution` | `TerrainConfig` | `int Resolution = 513; public float Size = 2000, MaxHeight = 500` | `YamaEngine/World/TerrainSystem.cs` | 5 |
| `ResourceId` | `PriorityRequest` | `Guid ResourceId` | `YamaEngine/World/StreamingSystem.cs` | 553 |
| `RockDistributionGenerator` | `RockDistributionGenerator` | `RockDistributionGenerator(IPCGTerrainSampler terrain, Vector2 extent, float minSlopeDeg = 35f)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 2119 |
| `Rotation` | `GrassInstanceData` | `Vector3 Rotation` | `YamaEngine/World/LandscapeGrassSystem.cs` | 120 |
| `Rotation` | `PCGPoint` | `Quaternion Rotation` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 136 |
| `RotationY` | `GrassCluster` | `float RotationY` | `YamaEngine/World/LandscapeGrassSystem.cs` | 344 |
| `Sample` | `PCGSplineData` | `Vector3 Sample(float t)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 338 |
| `Sample` | `TerrainCollider` | `bool Sample(Vector3 pos,out float h,out Vector3 normal)` | `YamaEngine/World/TerrainSystem.cs` | 240 |
| `Sample` | `TerrainHeightmap` | `float Sample(Vector3 w)` | `YamaEngine/World/TerrainSystem.cs` | 44 |
| `Sample` | `TerrainSplatmap` | `float[] Sample(Vector3 w,float size)` | `YamaEngine/World/TerrainSystem.cs` | 121 |
| `Sample` | `WindField` | `Vector3 Sample(Vector3 worldPos)` | `YamaEngine/World/WeatherSystem.cs` | 502 |
| `SampleAt` | `DebugInfo` | `DebugInfo SampleAt(TerrainHeightmap hm,TerrainSplatmap? sm,TerrainWater? w,Vector3 pos)` | `YamaEngine/World/TerrainSystem.cs` | 207 |
| `SampleHeight` | `TerrainHeightmapSampler` | `float SampleHeight(Vector3 worldPos)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 952 |
| `SampleHeight` | `TerrainSystem` | `float SampleHeight(Vector3 position)` | `YamaEngine/EngineSubsystemScaffold.cs` | 243 |
| `SampleHeightFog` | `FogSystem` | `float SampleHeightFog(float worldHeight)` | `YamaEngine/World/WeatherSystem.cs` | 466 |
| `SampleNormal` | `TerrainHeightmapSampler` | `Vector3 SampleNormal(Vector3 worldPos)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 955 |
| `SampleNormal` | `TerrainSystem` | `Vector3 SampleNormal(Vector3 position)` | `YamaEngine/EngineSubsystemScaffold.cs` | 245 |
| `SamplePoints` | `PCGSplineData` | `List<PCGPoint> SamplePoints(int count)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 382 |
| `SampleSlope` | `TerrainHeightmapSampler` | `float SampleSlope(Vector3 worldPos)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 967 |
| `SampleSlope` | `TerrainSystem` | `float SampleSlope(Vector3 position)` | `YamaEngine/EngineSubsystemScaffold.cs` | 244 |
| `SampleWorldHeight` | `TerrainHeightmap` | `float SampleWorldHeight(Vector3 w)` | `YamaEngine/World/TerrainSystem.cs` | 40 |
| `Scale` | `GrassCluster` | `float Scale` | `YamaEngine/World/LandscapeGrassSystem.cs` | 340 |
| `Scale` | `GrassInstanceData` | `float Scale` | `YamaEngine/World/LandscapeGrassSystem.cs` | 114 |
| `Scale` | `PCGPoint` | `Vector3 Scale` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 138 |
| `ScatterNode` | `ScatterMode` | `ScatterNode() : base("Scatter")` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1339 |
| `Scheduler` | `StreamingSystem` | `ResourcePriorityScheduler Scheduler` | `YamaEngine/World/StreamingSystem.cs` | 859 |
| `Seed` | `LandscapeGrassComponent` | `uint Seed` | `YamaEngine/World/LandscapeGrassSystem.cs` | 366 |
| `Seed` | `PCGExecutionContext` | `int Seed` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 740 |
| `Seed` | `PCGExecutionParams` | `int Seed` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1852 |
| `Seed` | `PCGPoint` | `uint Seed` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 144 |
| `SeedOffset` | `GrassLayer` | `uint SeedOffset = 0` | `YamaEngine/World/LandscapeGrassSystem.cs` | 322 |
| `SelectEvictionTargets` | `MemoryBudgetManager` | `List<StreamingChunk> SelectEvictionTargets(List<StreamingChunk> candidates, long targetEvictKB)` | `YamaEngine/World/WorldStreamingSystem.cs` | 342 |
| `SelectEvictionTargets` | `MemoryBudgetManager` | `List<StreamingLevel> SelectEvictionTargets(List<StreamingLevel> candidates, long targetEvictKB)` | `YamaEngine/World/WorldStreamingSystem.cs` | 364 |
| `SelectLod` | `StreamingLevel` | `StreamingLodQuality SelectLod(Vector3 viewer)` | `YamaEngine/World/SceneStreamingSystem.cs` | 198 |
| `Set` | `TerrainSplatmap` | `void Set(int x,int y,int l,float w)` | `YamaEngine/World/TerrainSystem.cs` | 119 |
| `SetAttribute` | `PCGPoint` | `void SetAttribute(string key, object value)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 185 |
| `SetBounds` | `StreamingLevel` | `void SetBounds(Vector3 center, Vector3 halfExtents)` | `YamaEngine/World/SceneStreamingSystem.cs` | 124 |
| `SetBudget` | `MemoryBudgetManager` | `void SetBudget(long budgetKB)` | `YamaEngine/World/WorldStreamingSystem.cs` | 324 |
| `SetCurrentLevel` | `WorldStreamingGridSystem` | `bool SetCurrentLevel(Guid levelId)` | `YamaEngine/World/WorldStreamingGrid.cs` | 759 |
| `SetDataLayerLoaded` | `WorldStreamingGridSystem` | `void SetDataLayerLoaded(Guid layerId, bool loaded)` | `YamaEngine/World/WorldStreamingGrid.cs` | 1670 |
| `SetH` | `TerrainHeightmap` | `void SetH(int x, int y, float v)` | `YamaEngine/World/TerrainSystem.cs` | 42 |
| `SetHzbTexture` | `GrassRenderer` | `void SetHzbTexture(RHIDescriptorHandle hzbSRV)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1042 |
| `SetHzbTexture` | `LandscapeGrassSystem` | `void SetHzbTexture(RHIDescriptorHandle hzbSRV)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1480 |
| `SetLoaded` | `DataLayer` | `void SetLoaded(bool loaded)` | `YamaEngine/World/WorldStreamingGrid.cs` | 347 |
| `SetMemoryBudget` | `SceneStreamingManager` | `void SetMemoryBudget(long bytes)` | `YamaEngine/World/SceneStreamingSystem.cs` | 692 |
| `SetMemoryBudget` | `WorldStreamingSystem` | `void SetMemoryBudget(long budgetKB)` | `YamaEngine/World/WorldStreamingSystem.cs` | 1341 |
| `SetOptions` | `WorldStreamingGridSystem` | `void SetOptions(StreamingOptions options)` | `YamaEngine/World/WorldStreamingGrid.cs` | 731 |
| `SetTime` | `DayNightCycle` | `void SetTime(float hour)` | `YamaEngine/World/WeatherSystem.cs` | 285 |
| `SetTimeOfDay` | `WeatherSystem` | `void SetTimeOfDay(float hour)` | `YamaEngine/World/WeatherSystem.cs` | 983 |
| `SetType` | `PrecipitationSystem` | `void SetType(PrecipitationType type)` | `YamaEngine/World/WeatherSystem.cs` | 598 |
| `SetViewProjection` | `StreamingSystem` | `void SetViewProjection(Matrix4x4 viewProj)` | `YamaEngine/World/StreamingSystem.cs` | 953 |
| `SetViewProjection` | `VisibilityManager` | `void SetViewProjection(Matrix4x4 viewProj)` | `YamaEngine/World/StreamingSystem.cs` | 675 |
| `SetViewProjection` | `WorldStreamingGridSystem` | `void SetViewProjection(Matrix4x4 viewProj)` | `YamaEngine/World/WorldStreamingGrid.cs` | 899 |
| `SetViewProjection` | `WorldStreamingSystem` | `void SetViewProjection(Matrix4x4 viewProj)` | `YamaEngine/World/WorldStreamingSystem.cs` | 655 |
| `SetViewerPosition` | `StreamingSystem` | `void SetViewerPosition(Vector3 position)` | `YamaEngine/World/StreamingSystem.cs` | 944 |
| `SetViewpoint` | `WorldStreamingGridSystem` | `void SetViewpoint(Vector3 position)` | `YamaEngine/World/WorldStreamingGrid.cs` | 893 |
| `SetViewpoint` | `WorldStreamingSystem` | `void SetViewpoint(Vector3 position)` | `YamaEngine/World/WorldStreamingSystem.cs` | 652 |
| `SetWeather` | `WeatherStateMachine` | `void SetWeather(WeatherType target, float transitionDuration = -1f,` | `YamaEngine/World/WeatherSystem.cs` | 825 |
| `SetWeather` | `WeatherSystem` | `void SetWeather(WeatherType target, float transitionDuration = 10f,` | `YamaEngine/World/WeatherSystem.cs` | 975 |
| `SetWeatherInstant` | `WeatherStateMachine` | `void SetWeatherInstant(WeatherType target)` | `YamaEngine/World/WeatherSystem.cs` | 842 |
| `SetWeatherInstant` | `WeatherSystem` | `void SetWeatherInstant(WeatherType target)` | `YamaEngine/World/WeatherSystem.cs` | 980 |
| `Shape` | `StreamingVolumeComponent` | `StreamingVolumeShape Shape` | `YamaEngine/World/StreamingSystem.cs` | 144 |
| `ShouldBeVisible` | `StreamingLevel` | `bool ShouldBeVisible(Vector3 viewer)` | `YamaEngine/World/SceneStreamingSystem.cs` | 208 |
| `ShouldLoadByDistance` | `StreamingLevel` | `bool ShouldLoadByDistance(Vector3 viewer)` | `YamaEngine/World/SceneStreamingSystem.cs` | 211 |
| `ShouldUnloadByDistance` | `StreamingLevel` | `bool ShouldUnloadByDistance(Vector3 viewer)` | `YamaEngine/World/SceneStreamingSystem.cs` | 214 |
| `Shutdown` | `StreamingThreadPool` | `void Shutdown()` | `YamaEngine/World/StreamingSystem.cs` | 446 |
| `Shutdown` | `WorldStreamingSystem` | `void Shutdown()` | `YamaEngine/World/WorldStreamingSystem.cs` | 1350 |
| `SimplificationRatio` | `HLODLevel` | `float SimplificationRatio` | `YamaEngine/World/SceneStreamingSystem.cs` | 977 |
| `SimplificationRatio` | `HlodCluster` | `float SimplificationRatio = 0.25f` | `YamaEngine/World/WorldStreamingGrid.cs` | 472 |
| `Size` | `PCGBounds` | `readonly Vector3 Size` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 94 |
| `Size` | `WorldBounds` | `Vector3 Size` | `YamaEngine/World/StreamingSystem.cs` | 99 |
| `Size` | `WorldCell` | `float Size` | `YamaEngine/World/WorldStreamingGrid.cs` | 107 |
| `Slope` | `DebugInfo` | `Vector3 Pos;public float Height,NormalX,NormalY,NormalZ,Slope` | `YamaEngine/World/TerrainSystem.cs` | 203 |
| `Smoothstep` | `WeatherMathHelper` | `static float Smoothstep(float edge0, float edge1, float x)` | `YamaEngine/World/WeatherSystem.cs` | 894 |
| `Snapshot` | `StreamingMetrics` | `string Snapshot()` | `YamaEngine/World/StreamingSystem.cs` | 263 |
| `SnowAccumulateRate` | `WeatherEnvironmentEffects` | `float SnowAccumulateRate = 0.01f` | `YamaEngine/World/WeatherSystem.cs` | 712 |
| `SnowAccumulation` | `WeatherEnvironmentEffects` | `float SnowAccumulation` | `YamaEngine/World/WeatherSystem.cs` | 705 |
| `SnowMeltRate` | `WeatherEnvironmentEffects` | `float SnowMeltRate = 0.005f` | `YamaEngine/World/WeatherSystem.cs` | 714 |
| `SourceMode` | `HlodCluster` | `HlodSourceMode SourceMode = HlodSourceMode.AutoGenerated` | `YamaEngine/World/WorldStreamingGrid.cs` | 457 |
| `Spawn` | `ECSInstanceSpawner` | `int Spawn(PCGPoint point, PCGExecutionContext ctx)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1027 |
| `SpawnInstanceNode` | `SpawnInstanceNode` | `SpawnInstanceNode() : base("SpawnInstance")` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1819 |
| `SpawnedEntities` | `PCGComponent` | `List<int>? SpawnedEntities` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1888 |
| `Spawner` | `PCGExecutionContext` | `IPCGSpawner? Spawner` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 736 |
| `Spawner` | `PCGExecutionSystem` | `IPCGSpawner? Spawner` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1905 |
| `Speed` | `WindField` | `float Speed = 5f` | `YamaEngine/World/WeatherSystem.cs` | 487 |
| `SplatChannel` | `GrassLayer` | `int SplatChannel = 0` | `YamaEngine/World/LandscapeGrassSystem.cs` | 314 |
| `SplatThreshold` | `GrassLayer` | `float SplatThreshold = 0.25f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 316 |
| `SplatmapRes` | `TerrainConfig` | `int SplatmapRes = 256; public int ControlTexCount = 4` | `YamaEngine/World/TerrainSystem.cs` | 6 |
| `SplineNode` | `SplineShape` | `SplineNode() : base("Spline")` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1635 |
| `StarIntensity` | `DayNightCycle` | `float StarIntensity` | `YamaEngine/World/WeatherSystem.cs` | 211 |
| `StartHeight` | `FogSystem` | `float StartHeight` | `YamaEngine/World/WeatherSystem.cs` | 426 |
| `StartIndexLocation` | `GrassIndirectArgs` | `uint StartIndexLocation` | `YamaEngine/World/LandscapeGrassSystem.cs` | 137 |
| `StartInstanceLocation` | `GrassIndirectArgs` | `uint StartInstanceLocation` | `YamaEngine/World/LandscapeGrassSystem.cs` | 141 |
| `StartMs` | `StreamingSystem` | `long StartMs` | `YamaEngine/World/StreamingSystem.cs` | 1411 |
| `State` | `StreamingChunk` | `StreamingChunkState State = StreamingChunkState.Unloaded` | `YamaEngine/World/WorldStreamingSystem.cs` | 77 |
| `State` | `StreamingLevel` | `StreamingLevelState State` | `YamaEngine/World/SceneStreamingSystem.cs` | 145 |
| `State` | `SubLevelData` | `SubLevelState State` | `YamaEngine/World/WorldStreamingGrid.cs` | 387 |
| `State` | `WorldCell` | `CellState State` | `YamaEngine/World/WorldStreamingGrid.cs` | 108 |
| `Steepness` | `PCGPoint` | `float Steepness` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 146 |
| `Strategy` | `DataLayer` | `DataLayerLoadingStrategy Strategy` | `YamaEngine/World/WorldStreamingGrid.cs` | 309 |
| `Strategy` | `SceneStreamingManager` | `LoadStrategy Strategy` | `YamaEngine/World/SceneStreamingSystem.cs` | 341 |
| `StreamingEnabled` | `SceneStreamingManager` | `bool StreamingEnabled` | `YamaEngine/World/SceneStreamingSystem.cs` | 371 |
| `StreamingLevel` | `StreamingLevel` | `StreamingLevel(string name, string assetPath, Guid id)` | `YamaEngine/World/SceneStreamingSystem.cs` | 114 |
| `StreamingLevel` | `StreamingLevel` | `StreamingLevel()` | `YamaEngine/World/SceneStreamingSystem.cs` | 184 |
| `StreamingSystem` | `StreamingSystem` | `StreamingSystem(WorldComposition composition, YamaEngine.Assets.AssetDatabase? assetDb = null)` | `YamaEngine/World/StreamingSystem.cs` | 865 |
| `StreamingThreadPool` | `StreamingThreadPool` | `StreamingThreadPool(int maxConcurrency)` | `YamaEngine/World/StreamingSystem.cs` | 403 |
| `Stride` | `GrassInstanceData` | `const int Stride = 48` | `YamaEngine/World/LandscapeGrassSystem.cs` | 125 |
| `SubLevelCount` | `WorldStreamingGridSystem` | `int SubLevelCount` | `YamaEngine/World/WorldStreamingGrid.cs` | 668 |
| `SubLevelId` | `WorldCell` | `Guid? SubLevelId` | `YamaEngine/World/WorldStreamingGrid.cs` | 126 |
| `Submit` | `StreamingThreadPool` | `async Task Submit(Action<CancellationToken> work)` | `YamaEngine/World/StreamingSystem.cs` | 429 |
| `Sun` | `DayNightCycle` | `CelestialBody Sun` | `YamaEngine/World/WeatherSystem.cs` | 190 |
| `SunIlluminanceScale` | `DayNightCycle` | `float SunIlluminanceScale = 100000f` | `YamaEngine/World/WeatherSystem.cs` | 213 |
| `SwitchDistance` | `HlodCluster` | `float SwitchDistance = 512f` | `YamaEngine/World/WorldStreamingGrid.cs` | 454 |
| `SwitchDistance` | `StreamingChunk` | `float SwitchDistance` | `YamaEngine/World/WorldStreamingSystem.cs` | 121 |
| `SyncFromTransform` | `StreamingVolumeComponent` | `bool SyncFromTransform` | `YamaEngine/World/StreamingSystem.cs` | 165 |
| `SyncFromWind` | `VolumetricCloudInterface` | `void SyncFromWind(in WindField wind)` | `YamaEngine/World/WeatherSystem.cs` | 785 |
| `SyncLoadThreshold` | `SceneStreamingManager` | `long SyncLoadThreshold` | `YamaEngine/World/SceneStreamingSystem.cs` | 344 |
| `SystemId` | `LandscapeGrassComponent` | `string SystemId` | `YamaEngine/World/LandscapeGrassSystem.cs` | 362 |
| `TargetLod` | `PartitionLoadJob` | `int TargetLod` | `YamaEngine/World/WorldStreamingGrid.cs` | 524 |
| `TargetLod` | `PartitionLoadRequest` | `int TargetLod` | `YamaEngine/World/WorldStreamingGrid.cs` | 497 |
| `TargetLod` | `PriorityRequest` | `int TargetLod` | `YamaEngine/World/StreamingSystem.cs` | 560 |
| `TargetLod` | `StreamingLevel` | `StreamingLodQuality TargetLod` | `YamaEngine/World/SceneStreamingSystem.cs` | 169 |
| `TargetLodLevel` | `WorldCell` | `int TargetLodLevel` | `YamaEngine/World/WorldStreamingGrid.cs` | 159 |
| `TargetType` | `WeatherStateMachine` | `WeatherType TargetType` | `YamaEngine/World/WeatherSystem.cs` | 805 |
| `Task` | `PartitionLoadJob` | `Task Task = Task.CompletedTask` | `YamaEngine/World/WorldStreamingGrid.cs` | 527 |
| `Task` | `StreamingSystem` | `Task Task = Task.CompletedTask` | `YamaEngine/World/StreamingSystem.cs` | 1413 |
| `Terrain` | `PCGExecutionContext` | `IPCGTerrainSampler? Terrain` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 734 |
| `Terrain` | `PCGExecutionSystem` | `IPCGTerrainSampler? Terrain` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1902 |
| `TerrainCollider` | `TerrainCollider` | `TerrainCollider(TerrainHeightmap hm)` | `YamaEngine/World/TerrainSystem.cs` | 226 |
| `TerrainConfig` | `TerrainConfig` | `TerrainConfig()` | `YamaEngine/World/TerrainSystem.cs` | 11 |
| `TerrainHeightmap` | `TerrainHeightmap` | `TerrainHeightmap(int r, float s, float mh)` | `YamaEngine/World/TerrainSystem.cs` | 37 |
| `TerrainHeightmapSampler` | `TerrainHeightmapSampler` | `TerrainHeightmapSampler(TerrainHeightmap heightmap)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 946 |
| `TerrainSamplerNode` | `TerrainSamplerNode` | `TerrainSamplerNode() : base("TerrainSampler")` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1755 |
| `TerrainSplatmap` | `TerrainSplatmap` | `TerrainSplatmap(int r,int l)` | `YamaEngine/World/TerrainSystem.cs` | 117 |
| `ThunderClipName` | `LightningSystem` | `string ThunderClipName = "Thunder"` | `YamaEngine/World/WeatherSystem.cs` | 629 |
| `ThunderDelay` | `LightningSystem` | `float ThunderDelay = 2f` | `YamaEngine/World/WeatherSystem.cs` | 627 |
| `Time` | `GrassRenderCB` | `float Time` | `YamaEngine/World/LandscapeGrassSystem.cs` | 191 |
| `Time` | `PCGExecutionContext` | `float Time` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 742 |
| `Time` | `PCGExecutionParams` | `float Time` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1858 |
| `TimeOfDay` | `DayNightCycle` | `float TimeOfDay = 8f` | `YamaEngine/World/WeatherSystem.cs` | 179 |
| `ToMatrix` | `PCGPoint` | `readonly Matrix4x4 ToMatrix()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 170 |
| `ToNode` | `PCGEdge` | `PCGGraphNode ToNode` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 456 |
| `ToPin` | `PCGEdge` | `PCGPin ToPin` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 452 |
| `TopologicalSort` | `PCGGraph` | `List<IPCGNode> TopologicalSort()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 614 |
| `TotalCellCount` | `WorldStreamingGridSystem` | `int TotalCellCount` | `YamaEngine/World/WorldStreamingGrid.cs` | 646 |
| `TotalChunkCount` | `WorldStreamingSystem` | `int TotalChunkCount` | `YamaEngine/World/WorldStreamingSystem.cs` | 472 |
| `TotalLoadTimeMs` | `StreamingMetrics` | `double TotalLoadTimeMs` | `YamaEngine/World/StreamingSystem.cs` | 198 |
| `TotalLoads` | `StreamingMetrics` | `int TotalLoads` | `YamaEngine/World/StreamingSystem.cs` | 196 |
| `TotalUnloads` | `StreamingMetrics` | `int TotalUnloads` | `YamaEngine/World/StreamingSystem.cs` | 197 |
| `Transform` | `PCGPrimitiveData` | `Matrix4x4 Transform = Matrix4x4.Identity` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 299 |
| `TransformPointsNode` | `TransformPointsNode` | `TransformPointsNode() : base("TransformPoints")` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1255 |
| `TransitionDuration` | `WeatherStateMachine` | `float TransitionDuration = 10f` | `YamaEngine/World/WeatherSystem.cs` | 809 |
| `TransitionMode` | `WeatherStateMachine` | `WeatherTransitionMode TransitionMode = WeatherTransitionMode.EaseInOut` | `YamaEngine/World/WeatherSystem.cs` | 807 |
| `TransitionProgress` | `WeatherStateMachine` | `float TransitionProgress = 1f` | `YamaEngine/World/WeatherSystem.cs` | 811 |
| `TriangleCount` | `HlodCluster` | `int TriangleCount` | `YamaEngine/World/WorldStreamingGrid.cs` | 460 |
| `TrimTo` | `PCGPointData` | `void TrimTo(int max)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 280 |
| `Turbulence` | `WindField` | `float Turbulence = 0.2f` | `YamaEngine/World/WeatherSystem.cs` | 489 |
| `Type` | `FogSystem` | `FogType Type = FogType.None` | `YamaEngine/World/WeatherSystem.cs` | 422 |
| `Type` | `PCGSplineData` | `PCGSplineType Type = PCGSplineType.CatmullRom` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 333 |
| `Type` | `PrecipitationSystem` | `PrecipitationType Type = PrecipitationType.None` | `YamaEngine/World/WeatherSystem.cs` | 537 |
| `Type` | `WeatherProfile` | `WeatherType Type` | `YamaEngine/World/WeatherSystem.cs` | 298 |
| `TypeIndex` | `GrassCluster` | `int TypeIndex` | `YamaEngine/World/LandscapeGrassSystem.cs` | 350 |
| `Underwater` | `DebugInfo` | `float[] SplatWeights;public bool Underwater` | `YamaEngine/World/TerrainSystem.cs` | 204 |
| `UnloadCellRadius` | `WorldStreamingGrid` | `int UnloadCellRadius` | `YamaEngine/World/SceneStreamingSystem.cs` | 796 |
| `UnloadHysteresis` | `StreamingOptions` | `int UnloadHysteresis` | `YamaEngine/World/WorldStreamingGrid.cs` | 230 |
| `UnloadOnExit` | `StreamingVolumeComponent` | `bool UnloadOnExit` | `YamaEngine/World/StreamingSystem.cs` | 162 |
| `UnloadRadius` | `DataLayer` | `float UnloadRadius` | `YamaEngine/World/WorldStreamingGrid.cs` | 324 |
| `UnloadRadius` | `StreamingLevel` | `float UnloadRadius` | `YamaEngine/World/SceneStreamingSystem.cs` | 60 |
| `UnloadRadius` | `StreamingOptions` | `int UnloadRadius` | `YamaEngine/World/WorldStreamingGrid.cs` | 184 |
| `UnloadedLevelCount` | `SceneStreamingManager` | `int UnloadedLevelCount` | `YamaEngine/World/SceneStreamingSystem.cs` | 406 |
| `UnmarkCellPersistent` | `WorldStreamingGridSystem` | `void UnmarkCellPersistent(Guid cellId)` | `YamaEngine/World/WorldStreamingGrid.cs` | 1620 |
| `UnregisterEntity` | `WorldStreamingGridSystem` | `void UnregisterEntity(int entityId)` | `YamaEngine/World/WorldStreamingGrid.cs` | 868 |
| `UnregisterLevel` | `SceneStreamingManager` | `void UnregisterLevel(Guid levelId)` | `YamaEngine/World/SceneStreamingSystem.cs` | 419 |
| `Update` | `DayNightCycle` | `void Update(float dt)` | `YamaEngine/World/WeatherSystem.cs` | 221 |
| `Update` | `GrassInteractionSystem` | `void Update(RHICommandList cmd, Vector3 cameraPos, float dt)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1320 |
| `Update` | `GrassPlacementSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 606 |
| `Update` | `LandscapeGrassSystem` | `void Update(RHICommandList cmd, Vector3 cameraPos, float dt)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1436 |
| `Update` | `LightningSystem` | `void Update(float dt, Vector3 listenerPos, float coverageRadius)` | `YamaEngine/World/WeatherSystem.cs` | 642 |
| `Update` | `PCGExecutionSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 1919 |
| `Update` | `PrecipitationSystem` | `void Update(float dt, Vector3 cameraPos, in WindField wind)` | `YamaEngine/World/WeatherSystem.cs` | 550 |
| `Update` | `PredictiveStreamingLoader` | `void Update(Vector3 currentPos, float dt)` | `YamaEngine/World/StreamingSystem.cs` | 324 |
| `Update` | `SceneStreamingManager` | `void Update(float deltaTime)` | `YamaEngine/World/SceneStreamingSystem.cs` | 427 |
| `Update` | `StreamingSystem` | `void Update(float dt, YamaEngine.ECS.World world)` | `YamaEngine/World/StreamingSystem.cs` | 881 |
| `Update` | `StreamingSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/World/StreamingSystem.cs` | 895 |
| `Update` | `WeatherEnvironmentEffects` | `void Update(float dt, WeatherType current, float precipitationIntensity)` | `YamaEngine/World/WeatherSystem.cs` | 719 |
| `Update` | `WeatherStateMachine` | `void Update(float dt)` | `YamaEngine/World/WeatherSystem.cs` | 851 |
| `Update` | `WeatherSystem` | `void Update(float dt, Vector3 cameraPos)` | `YamaEngine/World/WeatherSystem.cs` | 993 |
| `Update` | `WindField` | `void Update(float dt)` | `YamaEngine/World/WeatherSystem.cs` | 496 |
| `Update` | `WorldStreamingGrid` | `void Update(Vector3 cameraPosition)` | `YamaEngine/World/SceneStreamingSystem.cs` | 862 |
| `Update` | `WorldStreamingGridSystem` | `void Update(float dt, Vector3 viewpoint)` | `YamaEngine/World/WorldStreamingGrid.cs` | 911 |
| `Update` | `WorldStreamingSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/World/WorldStreamingSystem.cs` | 770 |
| `Update` | `WorldStreamingSystem` | `void Update(float dt)` | `YamaEngine/World/WorldStreamingSystem.cs` | 784 |
| `UpdateEntityPosition` | `WorldStreamingGridSystem` | `void UpdateEntityPosition(int entityId, Vector3 newPosition)` | `YamaEngine/World/WorldStreamingGrid.cs` | 875 |
| `UpdateInterval` | `StreamingConfig` | `float UpdateInterval = 0.1f` | `YamaEngine/World/WorldStreamingSystem.cs` | 249 |
| `UpdatePlacement` | `GrassPlacementSystem` | `void UpdatePlacement(LandscapeGrassComponent component, Vector3 cameraPos)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 617 |
| `UpdatePriorities` | `WorldComposition` | `void UpdatePriorities(Vector3 viewer)` | `YamaEngine/World/StreamingSystem.cs` | 614 |
| `UpdateVisibility` | `VisibilityManager` | `bool UpdateVisibility(StreamingLevel level, Vector3 viewer)` | `YamaEngine/World/StreamingSystem.cs` | 685 |
| `UploadedCount` | `GrassChunk` | `int UploadedCount` | `YamaEngine/World/LandscapeGrassSystem.cs` | 420 |
| `UsageRatio` | `MemoryBudgetManager` | `float UsageRatio` | `YamaEngine/World/WorldStreamingSystem.cs` | 282 |
| `UseHzbCull` | `GrassCullCB` | `uint UseHzbCull` | `YamaEngine/World/LandscapeGrassSystem.cs` | 155 |
| `UsingHLOD` | `StreamingLevel` | `bool UsingHLOD` | `YamaEngine/World/SceneStreamingSystem.cs` | 111 |
| `Value` | `PCGPin` | `object? Value` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 428 |
| `ValueNoise` | `PCGNoise` | `static float ValueNoise(float x, float y)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 892 |
| `Version` | `LevelData` | `int Version = 1` | `YamaEngine/World/WorldStreamingGrid.cs` | 273 |
| `VertexBuffer` | `StreamingChunk` | `RHIBuffer? VertexBuffer` | `YamaEngine/World/WorldStreamingSystem.cs` | 116 |
| `VertexCount` | `HlodCluster` | `int VertexCount` | `YamaEngine/World/WorldStreamingGrid.cs` | 463 |
| `ViewProjection` | `GrassCullCB` | `Matrix4x4 ViewProjection` | `YamaEngine/World/LandscapeGrassSystem.cs` | 157 |
| `ViewProjection` | `GrassRenderCB` | `Matrix4x4 ViewProjection` | `YamaEngine/World/LandscapeGrassSystem.cs` | 185 |
| `Viewpoint` | `WorldStreamingGridSystem` | `Vector3 Viewpoint` | `YamaEngine/World/WorldStreamingGrid.cs` | 653 |
| `Visibility` | `StreamingSystem` | `VisibilityManager Visibility` | `YamaEngine/World/StreamingSystem.cs` | 853 |
| `VisibilityHysteresisFrames` | `StreamingOptions` | `int VisibilityHysteresisFrames` | `YamaEngine/World/WorldStreamingGrid.cs` | 227 |
| `VisibilityScore` | `PriorityRequest` | `float VisibilityScore` | `YamaEngine/World/StreamingSystem.cs` | 556 |
| `VisibilityWeight` | `ResourcePriorityScheduler` | `float VisibilityWeight` | `YamaEngine/World/StreamingSystem.cs` | 480 |
| `VisibilityWeight` | `StreamingOptions` | `float VisibilityWeight` | `YamaEngine/World/WorldStreamingGrid.cs` | 218 |
| `Visible` | `Patch` | `Patch[] Visible(Vector3 cam,float md)` | `YamaEngine/World/TerrainSystem.cs` | 155 |
| `Visible` | `T` | `T[] Visible(Vector3 cam,float md)` | `YamaEngine/World/TerrainSystem.cs` | 172 |
| `VisibleBuffer` | `GrassChunk` | `RHIBuffer VisibleBuffer` | `YamaEngine/World/LandscapeGrassSystem.cs` | 408 |
| `VisibleSRV` | `GrassChunk` | `RHIDescriptorHandle VisibleSRV` | `YamaEngine/World/LandscapeGrassSystem.cs` | 414 |
| `VisibleUAV` | `GrassChunk` | `RHIDescriptorHandle VisibleUAV` | `YamaEngine/World/LandscapeGrassSystem.cs` | 416 |
| `VolumeCount` | `WorldStreamingSystem` | `int VolumeCount` | `YamaEngine/World/WorldStreamingSystem.cs` | 478 |
| `VolumetricMaxDistance` | `FogSystem` | `float VolumetricMaxDistance = 2000f` | `YamaEngine/World/WeatherSystem.cs` | 432 |
| `WasFrustumVisible` | `StreamingLevel` | `bool WasFrustumVisible` | `YamaEngine/World/SceneStreamingSystem.cs` | 165 |
| `WasFrustumVisible` | `WorldCell` | `bool WasFrustumVisible` | `YamaEngine/World/WorldStreamingGrid.cs` | 144 |
| `WaveAmplitude` | `TerrainWater` | `float WaveAmplitude=0.5f,WaveFrequency=0.02f,WaveSpeed=0.5f` | `YamaEngine/World/TerrainSystem.cs` | 178 |
| `WaveHeight` | `TerrainWater` | `float WaveHeight(Vector3 pos,float time)` | `YamaEngine/World/TerrainSystem.cs` | 182 |
| `WaveNormal` | `TerrainWater` | `Vector3 WaveNormal(Vector3 pos,float time,float eps=0.5f)` | `YamaEngine/World/TerrainSystem.cs` | 191 |
| `WeatherProfile` | `WeatherProfile` | `WeatherProfile(WeatherType type)` | `YamaEngine/World/WeatherSystem.cs` | 333 |
| `WeatherStateMachine` | `WeatherStateMachine` | `WeatherStateMachine()` | `YamaEngine/World/WeatherSystem.cs` | 817 |
| `WeatherSystem` | `WeatherSystem` | `WeatherSystem(AtmosphereSettings atmosphere)` | `YamaEngine/World/WeatherSystem.cs` | 951 |
| `Weight` | `PCGAssetVariant` | `float Weight = 1f` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 985 |
| `Wetness` | `WeatherEnvironmentEffects` | `float Wetness` | `YamaEngine/World/WeatherSystem.cs` | 701 |
| `WetnessAccumulateRate` | `WeatherEnvironmentEffects` | `float WetnessAccumulateRate = 0.05f` | `YamaEngine/World/WeatherSystem.cs` | 708 |
| `WetnessEvaporateRate` | `WeatherEnvironmentEffects` | `float WetnessEvaporateRate = 0.02f` | `YamaEngine/World/WeatherSystem.cs` | 710 |
| `WindDirection` | `GrassRenderCB` | `Vector3 WindDirection` | `YamaEngine/World/LandscapeGrassSystem.cs` | 193 |
| `WindFrequencyScale` | `GrassType` | `float WindFrequencyScale = 1.0f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 285 |
| `WindPhase` | `GrassCluster` | `float WindPhase` | `YamaEngine/World/LandscapeGrassSystem.cs` | 346 |
| `WindPhase` | `GrassInstanceData` | `float WindPhase` | `YamaEngine/World/LandscapeGrassSystem.cs` | 122 |
| `WindQuality` | `GrassRenderCB` | `uint WindQuality` | `YamaEngine/World/LandscapeGrassSystem.cs` | 201 |
| `WindQuality` | `LandscapeGrassSystem` | `GrassWindQuality WindQuality = GrassWindQuality.High` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1410 |
| `WindResponse` | `GrassType` | `float WindResponse = 0.8f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 283 |
| `WindSpeed` | `VolumetricCloudInterface` | `float WindSpeed = 15f` | `YamaEngine/World/WeatherSystem.cs` | 769 |
| `WindSpeed` | `WeatherProfile` | `float WindSpeed = 5f` | `YamaEngine/World/WeatherSystem.cs` | 318 |
| `WindStrength` | `GrassRenderCB` | `float WindStrength` | `YamaEngine/World/LandscapeGrassSystem.cs` | 195 |
| `WindStrength` | `LandscapeGrassSystem` | `float WindStrength = 0.4f` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1404 |
| `WindTurbulence` | `WeatherProfile` | `float WindTurbulence = 0.2f` | `YamaEngine/World/WeatherSystem.cs` | 320 |
| `WorkerThreadCount` | `StreamingConfig` | `int WorkerThreadCount = 2` | `YamaEngine/World/WorldStreamingSystem.cs` | 258 |
| `WorkerThreadCount` | `StreamingOptions` | `int WorkerThreadCount` | `YamaEngine/World/WorldStreamingGrid.cs` | 203 |
| `WorldDepth` | `WorldStreamingGrid` | `float WorldDepth` | `YamaEngine/World/SceneStreamingSystem.cs` | 778 |
| `WorldOrigin` | `GrassChunk` | `Vector3 WorldOrigin` | `YamaEngine/World/LandscapeGrassSystem.cs` | 396 |
| `WorldOrigin` | `LevelData` | `Vector3 WorldOrigin` | `YamaEngine/World/WorldStreamingGrid.cs` | 269 |
| `WorldOrigin` | `TerrainHeightmap` | `Vector2 WorldOrigin` | `YamaEngine/World/TerrainSystem.cs` | 23 |
| `WorldOrigin` | `WorldStreamingGrid` | `Vector3 WorldOrigin` | `YamaEngine/World/SceneStreamingSystem.cs` | 802 |
| `WorldRadius` | `GrassInteractionCB` | `float WorldRadius` | `YamaEngine/World/LandscapeGrassSystem.cs` | 217 |
| `WorldStreamingGrid` | `WorldStreamingGrid` | `WorldStreamingGrid(float cellSize, float worldWidth, float worldDepth)` | `YamaEngine/World/SceneStreamingSystem.cs` | 808 |
| `WorldStreamingGridCell` | `WorldStreamingGridCell` | `WorldStreamingGridCell(int x, int y, Vector3 center, Vector3 halfExtents)` | `YamaEngine/World/SceneStreamingSystem.cs` | 756 |
| `WorldStreamingGridSystem` | `WorldStreamingGridSystem` | `WorldStreamingGridSystem()` | `YamaEngine/World/WorldStreamingGrid.cs` | 719 |
| `WorldStreamingSystem` | `WorldStreamingSystem` | `WorldStreamingSystem(StreamingConfig? config = null)` | `YamaEngine/World/WorldStreamingSystem.cs` | 507 |
| `WorldToCell` | `WorldStreamingGrid` | `(int x, int y) WorldToCell(Vector3 worldPosition)` | `YamaEngine/World/SceneStreamingSystem.cs` | 841 |
| `WorldToGrid` | `GrassPlacementSystem` | `static int WorldToGrid(float world)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 789 |
| `WorldToGrid` | `WorldStreamingGridSystem` | `(int x, int y, int z) WorldToGrid(Vector3 worldPos)` | `YamaEngine/World/WorldStreamingGrid.cs` | 826 |
| `WorldToGrid` | `WorldStreamingSystem` | `(int x, int y, int z) WorldToGrid(Vector3 worldPos)` | `YamaEngine/World/WorldStreamingSystem.cs` | 589 |
| `WorldWidth` | `WorldStreamingGrid` | `float WorldWidth` | `YamaEngine/World/SceneStreamingSystem.cs` | 775 |
| `_pad0` | `GrassCullCB` | `float _pad0` | `YamaEngine/World/LandscapeGrassSystem.cs` | 173 |
| `_pad0` | `GrassInteractionCB` | `uint _pad0` | `YamaEngine/World/LandscapeGrassSystem.cs` | 225 |
| `_pad0` | `GrassRenderCB` | `float _pad0` | `YamaEngine/World/LandscapeGrassSystem.cs` | 205 |
| `_pad1` | `GrassCullCB` | `float _pad1` | `YamaEngine/World/LandscapeGrassSystem.cs` | 175 |
| `_pad1` | `GrassInteractionCB` | `float _pad1` | `YamaEngine/World/LandscapeGrassSystem.cs` | 227 |
| `_pad1` | `GrassRenderCB` | `float _pad1` | `YamaEngine/World/LandscapeGrassSystem.cs` | 207 |
| `_pad2` | `GrassCullCB` | `float _pad2` | `YamaEngine/World/LandscapeGrassSystem.cs` | 177 |
| `data` | `PCGGraphNode` | `void SetOutput<T>(string name, T data)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 545 |
| `def` | `PCGGraphNode` | `T Param<T>(string key, T def)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 552 |
| `defaultValue` | `PCGPoint` | `T GetAttribute<T>(string key, T defaultValue)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 188 |
| `name` | `PCGGraphNode` | `T? GetInput<T>(string name)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 537 |
| `new` | `DataLayer` | `readonly HashSet<Guid> CellIds = new()` | `YamaEngine/World/WorldStreamingGrid.cs` | 330 |
| `new` | `DataLayer` | `readonly HashSet<Guid> VolumeIds = new()` | `YamaEngine/World/WorldStreamingGrid.cs` | 333 |
| `new` | `DayNightCycle` | `Vector3 DayZenithColor = new(0.25f, 0.45f, 0.85f)` | `YamaEngine/World/WeatherSystem.cs` | 196 |
| `new` | `DayNightCycle` | `Vector3 DayHorizonColor = new(0.65f, 0.78f, 0.92f)` | `YamaEngine/World/WeatherSystem.cs` | 198 |
| `new` | `DayNightCycle` | `Vector3 SunsetColor = new(0.95f, 0.45f, 0.20f)` | `YamaEngine/World/WeatherSystem.cs` | 200 |
| `new` | `DayNightCycle` | `Vector3 NightZenithColor = new(0.02f, 0.03f, 0.08f)` | `YamaEngine/World/WeatherSystem.cs` | 202 |
| `new` | `DayNightCycle` | `Vector3 NightHorizonColor = new(0.05f, 0.06f, 0.12f)` | `YamaEngine/World/WeatherSystem.cs` | 204 |
| `new` | `FogSystem` | `Vector3 Color = new(0.7f, 0.75f, 0.8f)` | `YamaEngine/World/WeatherSystem.cs` | 430 |
| `new` | `GrassChunk` | `readonly List<GrassCluster> Clusters = new(GrassConstants.MaxClustersPerChunk)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 398 |
| `new` | `GrassLayer` | `GrassType Type = new()` | `YamaEngine/World/LandscapeGrassSystem.cs` | 312 |
| `new` | `GrassType` | `Vector3 BaseColor = new(0.18f, 0.45f, 0.12f)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 278 |
| `new` | `GrassType` | `Vector3 VariantColor = new(0.35f, 0.55f, 0.18f)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 280 |
| `new` | `HlodCluster` | `readonly List<Guid> SourceCellIds = new()` | `YamaEngine/World/WorldStreamingGrid.cs` | 442 |
| `new` | `LandscapeGrassSystem` | `Vector3 WindDirection = new(1, 0, 0.3f)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 1402 |
| `new` | `LevelData` | `readonly List<WorldCell> Cells = new()` | `YamaEngine/World/WorldStreamingGrid.cs` | 268 |
| `new` | `LevelData` | `Vector3 WorldSize = new(4096, 1024, 4096)` | `YamaEngine/World/WorldStreamingGrid.cs` | 270 |
| `new` | `LevelData` | `readonly List<Guid> DataLayerIds = new()` | `YamaEngine/World/WorldStreamingGrid.cs` | 279 |
| `new` | `LevelData` | `readonly List<SubLevelData> SubLevels = new()` | `YamaEngine/World/WorldStreamingGrid.cs` | 282 |
| `new` | `PCGExecutionContext` | `PCGExecutionStats Stats = new()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 750 |
| `new` | `PCGExecutionContext` | `List<int> SpawnedEntities = new()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 752 |
| `new` | `PCGPointData` | `List<PCGPoint> Points = new()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 231 |
| `new` | `PCGPointData` | `Dictionary<string, PCGAttributeMetadata> AttributeMetadata = new()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 235 |
| `new` | `PCGSplineData` | `List<Vector3> ControlPoints = new()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 329 |
| `new` | `PCGSplineData` | `List<Vector3> Tangents = new()` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 331 |
| `new` | `StreamingChunk` | `readonly List<Guid> AssetIds = new()` | `YamaEngine/World/WorldStreamingSystem.cs` | 89 |
| `new` | `StreamingChunk` | `readonly List<int> EntityIds = new()` | `YamaEngine/World/WorldStreamingSystem.cs` | 92 |
| `new` | `StreamingConfig` | `readonly Dictionary<StreamingLayer, int> LayerLoadRadius = new()` | `YamaEngine/World/WorldStreamingSystem.cs` | 217 |
| `new` | `StreamingConfig` | `readonly Dictionary<StreamingLayer, int> LayerUnloadRadius = new()` | `YamaEngine/World/WorldStreamingSystem.cs` | 227 |
| `new` | `StreamingSystem` | `CancellationTokenSource Cts = new()` | `YamaEngine/World/StreamingSystem.cs` | 1412 |
| `new` | `StreamingSystem` | `List<string> AssetPaths = new()` | `YamaEngine/World/StreamingSystem.cs` | 1414 |
| `new` | `StreamingSystem` | `List<EditableMesh> LoadedMeshes = new()` | `YamaEngine/World/StreamingSystem.cs` | 1415 |
| `new` | `StreamingVolume` | `readonly List<Guid> LoadOnEnter = new()` | `YamaEngine/World/WorldStreamingSystem.cs` | 150 |
| `new` | `StreamingVolume` | `readonly List<Guid> UnloadOnExit = new()` | `YamaEngine/World/WorldStreamingSystem.cs` | 153 |
| `new` | `StreamingVolume` | `readonly List<Guid> UnloadOnEnter = new()` | `YamaEngine/World/WorldStreamingSystem.cs` | 156 |
| `new` | `StreamingVolume` | `readonly List<Guid> LoadOnExit = new()` | `YamaEngine/World/WorldStreamingSystem.cs` | 159 |
| `new` | `SubLevelData` | `readonly List<Guid> CellIds = new()` | `YamaEngine/World/WorldStreamingGrid.cs` | 402 |
| `new` | `TerrainWater` | `float Level=0;public Vector2 FlowDir=new(1,0);public float FlowSpeed=1` | `YamaEngine/World/TerrainSystem.cs` | 177 |
| `new` | `TerrainWater` | `Vector4 ShallowColor=new(0.2f,0.5f,0.7f,1),DeepColor=new(0,0.1f,0.2f,1)` | `YamaEngine/World/TerrainSystem.cs` | 179 |
| `new` | `VolumetricCloudInterface` | `Vector2 WindDirection = new(1f, 0f)` | `YamaEngine/World/WeatherSystem.cs` | 767 |
| `new` | `WeatherProfile` | `Vector2 WindDirection = new(1f, 0f)` | `YamaEngine/World/WeatherSystem.cs` | 316 |
| `new` | `WeatherProfile` | `Vector3 SkyTint = new(1f, 1f, 1f)` | `YamaEngine/World/WeatherSystem.cs` | 328 |
| `new` | `WeatherProfile` | `Vector3 FogColor = new(0.7f, 0.75f, 0.8f)` | `YamaEngine/World/WeatherSystem.cs` | 330 |
| `new` | `WeatherSystem` | `readonly DayNightCycle DayNight = new()` | `YamaEngine/World/WeatherSystem.cs` | 927 |
| `new` | `WeatherSystem` | `readonly WeatherStateMachine StateMachine = new()` | `YamaEngine/World/WeatherSystem.cs` | 929 |
| `new` | `WeatherSystem` | `readonly FogSystem Fog = new()` | `YamaEngine/World/WeatherSystem.cs` | 931 |
| `new` | `WeatherSystem` | `readonly WindField Wind = new()` | `YamaEngine/World/WeatherSystem.cs` | 933 |
| `new` | `WeatherSystem` | `readonly PrecipitationSystem Precipitation = new()` | `YamaEngine/World/WeatherSystem.cs` | 935 |
| `new` | `WeatherSystem` | `readonly LightningSystem Lightning = new()` | `YamaEngine/World/WeatherSystem.cs` | 937 |
| `new` | `WeatherSystem` | `readonly VolumetricCloudInterface Clouds = new()` | `YamaEngine/World/WeatherSystem.cs` | 939 |
| `new` | `WeatherSystem` | `readonly WeatherEnvironmentEffects Environment = new()` | `YamaEngine/World/WeatherSystem.cs` | 941 |
| `new` | `WindField` | `Vector2 Direction = new(1f, 0f)` | `YamaEngine/World/WeatherSystem.cs` | 485 |
| `new` | `WorldCell` | `readonly List<int> EntityIds = new()` | `YamaEngine/World/WorldStreamingGrid.cs` | 110 |
| `new` | `WorldCell` | `readonly List<Guid> AssetIds = new()` | `YamaEngine/World/WorldStreamingGrid.cs` | 111 |
| `new` | `WorldCell` | `readonly HashSet<Guid> DataLayerIds = new()` | `YamaEngine/World/WorldStreamingGrid.cs` | 123 |
| `static` | `GrassPlacementSystem` | `static (int, int) DecodeKey(long key)` | `YamaEngine/World/LandscapeGrassSystem.cs` | 799 |
| `true` | `LoadRequest` | `bool IsLoad; // true=加载, false=卸载` | `YamaEngine/World/SceneStreamingSystem.cs` | 311 |
| `type` | `PCGGraph` | `T? GetOutput<T>(PCGDataType type)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 655 |
| `typeof` | `PCGAttributeMetadata` | `Type DataType = typeof(float)` | `YamaEngine/World/ProceduralGenerationSystem.cs` | 221 |
| `work` | `StreamingThreadPool` | `async Task<T> Submit<T>(Func<CancellationToken, Task<T>> work)` | `YamaEngine/World/StreamingSystem.cs` | 412 |
