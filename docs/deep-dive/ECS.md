# 深度说明 · ECS

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 19 |
| 类型声明 | 130 |
| 公开/受保护成员 | 967 |
| 源码行数 | 10531 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 13 |
| 平均成员/类型 | 7.44 |

---

## 结构画像

本组共 130 个类型声明，类型形态分布：`class` 74、`struct` 41、`enum` 9、`interface` 6。
公开/受保护成员 967 个，平均每个类型 7.44 个。
命名空间分布：`YamaEngine.ECS` 130。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/ECS/EntityComponentSystem.cs` | 1312 | 29 | 171 |
| `YamaEngine/ECS/ArchetypeECSReal.cs` | 798 | 6 | 61 |
| `YamaEngine/ECS/ComponentChunkIterator.cs` | 792 | 7 | 51 |
| `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 747 | 8 | 60 |
| `YamaEngine/ECS/WorldTimeSystem.cs` | 693 | 4 | 69 |
| `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 661 | 10 | 47 |
| `YamaEngine/ECS/SystemScheduler.cs` | 660 | 3 | 35 |
| `YamaEngine/ECS/SystemBaseReal.cs` | 643 | 10 | 40 |
| `YamaEngine/ECS/EntityManagerReal.cs` | 622 | 4 | 51 |
| `YamaEngine/ECS/EntitySparseSet.cs` | 602 | 4 | 40 |
| `YamaEngine/ECS/EntityQueryCache.cs` | 554 | 5 | 55 |
| `YamaEngine/ECS/ComponentDataAccessor.cs` | 526 | 12 | 79 |
| `YamaEngine/ECS/WorldManagementReal.cs` | 511 | 3 | 43 |
| `YamaEngine/ECS/ArchetypeGraph.cs` | 480 | 4 | 26 |
| `YamaEngine/ECS/ComponentSystemGroup.cs` | 433 | 8 | 34 |
| `YamaEngine/ECS/UIComponents.cs` | 185 | 4 | 39 |
| `YamaEngine/ECS/Components.cs` | 123 | 3 | 27 |
| `YamaEngine/ECS/NavComponents.cs` | 103 | 4 | 25 |
| `YamaEngine/ECS/ParticleComponents.cs` | 86 | 2 | 14 |

## 行数最高的十个文件

- `YamaEngine/ECS/EntityComponentSystem.cs` — 1312 行
- `YamaEngine/ECS/ArchetypeECSReal.cs` — 798 行
- `YamaEngine/ECS/ComponentChunkIterator.cs` — 792 行
- `YamaEngine/ECS/ArchetypeQuerySystem.cs` — 747 行
- `YamaEngine/ECS/WorldTimeSystem.cs` — 693 行
- `YamaEngine/ECS/EntityCommandBufferSystem.cs` — 661 行
- `YamaEngine/ECS/SystemScheduler.cs` — 660 行
- `YamaEngine/ECS/SystemBaseReal.cs` — 643 行
- `YamaEngine/ECS/EntityManagerReal.cs` — 622 行
- `YamaEngine/ECS/EntitySparseSet.cs` — 602 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 124 |
| `System.Runtime.CompilerServices` | 99 |
| `System.Linq` | 59 |
| `System.Diagnostics` | 53 |
| `System.Numerics` | 42 |
| `System.Threading.Tasks` | 39 |
| `System.Text` | 36 |
| `System.Runtime.InteropServices` | 29 |
| `System.Threading` | 28 |
| `YamaEngine.UI` | 4 |
| `YamaEngine.Animation` | 3 |
| `YamaEngine.Skinning` | 3 |
| `YamaEngine.Particles` | 2 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EntityComponentSystem` | 11 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/ECS.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `ComponentTypeReal` | `struct` | 11 | `YamaEngine/ECS/ArchetypeECSReal.cs` | 22 |
| `ComponentTypeRealCache` | `class` | 4 | `YamaEngine/ECS/ArchetypeECSReal.cs` | 50 |
| `TypeSet` | `class` | 5 | `YamaEngine/ECS/ArchetypeECSReal.cs` | 131 |
| `ArchetypeChunk` | `class` | 16 | `YamaEngine/ECS/ArchetypeECSReal.cs` | 183 |
| `ArchetypeReal` | `class` | 15 | `YamaEngine/ECS/ArchetypeECSReal.cs` | 451 |
| `ArchetypeManager` | `class` | 10 | `YamaEngine/ECS/ArchetypeECSReal.cs` | 637 |
| `ArchetypeGraph` | `class` | 18 | `YamaEngine/ECS/ArchetypeGraph.cs` | 33 |
| `MigrationOp` | `enum` | 0 | `YamaEngine/ECS/ArchetypeGraph.cs` | 443 |
| `MigrationStep` | `struct` | 3 | `YamaEngine/ECS/ArchetypeGraph.cs` | 450 |
| `GraphStats` | `class` | 5 | `YamaEngine/ECS/ArchetypeGraph.cs` | 463 |
| `ArchetypeQuerySystem` | `class` | 15 | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 29 |
| `QueryDesc` | `class` | 10 | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 295 |
| `QueryResult` | `class` | 7 | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 393 |
| `QueryDescBuilder` | `class` | 8 | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 426 |
| `ChunkIterator` | `struct` | 6 | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 511 |
| `QueryHelper` | `class` | 4 | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 554 |
| `ChangeFilteredQuery` | `class` | 5 | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 612 |
| `BatchQueryExecutor` | `class` | 5 | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 695 |
| `ComponentChunkIterator` | `struct` | 24 | `YamaEngine/ECS/ComponentChunkIterator.cs` | 52 |
| `T1Like` | `struct` | 1 | `YamaEngine/ECS/ComponentChunkIterator.cs` | 506 |
| `ArchetypeChunkArray` | `class` | 8 | `YamaEngine/ECS/ComponentChunkIterator.cs` | 519 |
| `NativeArray` | `class` | 8 | `YamaEngine/ECS/ComponentChunkIterator.cs` | 609 |
| `IndexedChunkIterator` | `struct` | 3 | `YamaEngine/ECS/ComponentChunkIterator.cs` | 658 |
| `ChunkFilter` | `struct` | 4 | `YamaEngine/ECS/ComponentChunkIterator.cs` | 712 |
| `ChunkIteratorExtensions` | `class` | 3 | `YamaEngine/ECS/ComponentChunkIterator.cs` | 764 |
| `ComponentDataAccessor` | `struct` | 13 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 29 |
| `ComponentDataAccessor` | `struct` | 5 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 142 |
| `ComponentDataAccessor` | `struct` | 6 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 164 |
| `ComponentDataAccessor` | `struct` | 7 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 189 |
| `ReadOnlyComponentDataAccessor` | `struct` | 4 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 222 |
| `OptionalComponentDataAccessor` | `struct` | 4 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 247 |
| `EntityAccessor` | `struct` | 4 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 285 |
| `EntityComponentAccessor` | `struct` | 5 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 311 |
| `EntityComponentAccessor` | `struct` | 5 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 332 |
| `ComponentAccessorExtensions` | `class` | 7 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 357 |
| `DynamicComponentAccessor` | `class` | 7 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 412 |
| `ComponentBuffer` | `class` | 12 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 460 |
| `ComponentSystemGroup` | `class` | 19 | `YamaEngine/ECS/ComponentSystemGroup.cs` | 35 |
| `RootSystemGroup` | `class` | 1 | `YamaEngine/ECS/ComponentSystemGroup.cs` | 277 |
| `InitializationSystemGroup` | `class` | 1 | `YamaEngine/ECS/ComponentSystemGroup.cs` | 285 |
| `SimulationSystemGroup` | `class` | 1 | `YamaEngine/ECS/ComponentSystemGroup.cs` | 293 |
| `PresentationSystemGroup` | `class` | 1 | `YamaEngine/ECS/ComponentSystemGroup.cs` | 301 |
| `FixedStepSimulationSystemGroup` | `class` | 4 | `YamaEngine/ECS/ComponentSystemGroup.cs` | 310 |
| `SystemGroupBuilder` | `class` | 6 | `YamaEngine/ECS/ComponentSystemGroup.cs` | 356 |
| `DefaultSystemGroupSetup` | `class` | 1 | `YamaEngine/ECS/ComponentSystemGroup.cs` | 409 |
| `AnimatorComponent` | `struct` | 11 | `YamaEngine/ECS/Components.cs` | 20 |
| `AnimatorStateComponent` | `struct` | 9 | `YamaEngine/ECS/Components.cs` | 63 |
| `TimelineComponent` | `struct` | 7 | `YamaEngine/ECS/Components.cs` | 100 |
| `EntityCommandBufferSystem` | `class` | 9 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 34 |
| `EntityCommandBuffer` | `class` | 11 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 191 |
| `ConcurrentEntityCommandBuffer` | `class` | 7 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 407 |
| `ECBCommandType` | `enum` | 0 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 508 |
| `ECBCommand` | `struct` | 5 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 519 |
| `ECBStats` | `class` | 4 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 529 |
| `EntityCommandBufferExtensions` | `class` | 3 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 549 |
| `CommandBufferScope` | `struct` | 3 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 607 |
| `ECBSystemExtensions` | `class` | 1 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 631 |
| `EntityManagerReal` | `class` | 4 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 647 |
| `IComponent` | `interface` | 0 | `YamaEngine/ECS/EntityComponentSystem.cs` | 20 |
| `TransformComponent` | `struct` | 7 | `YamaEngine/ECS/EntityComponentSystem.cs` | 22 |
| `MeshComponent` | `struct` | 9 | `YamaEngine/ECS/EntityComponentSystem.cs` | 43 |
| `LightComponent` | `struct` | 0 | `YamaEngine/ECS/EntityComponentSystem.cs` | 58 |
| `LightType` | `enum` | 8 | `YamaEngine/ECS/EntityComponentSystem.cs` | 60 |
| `CameraComponent` | `struct` | 11 | `YamaEngine/ECS/EntityComponentSystem.cs` | 71 |
| `RigidbodyComponent` | `struct` | 4 | `YamaEngine/ECS/EntityComponentSystem.cs` | 88 |
| `TagComponent` | `struct` | 4 | `YamaEngine/ECS/EntityComponentSystem.cs` | 96 |
| `RelationshipComponent` | `struct` | 2 | `YamaEngine/ECS/EntityComponentSystem.cs` | 104 |
| `Entity` | `struct` | 11 | `YamaEngine/ECS/EntityComponentSystem.cs` | 113 |
| `ComponentType` | `struct` | 11 | `YamaEngine/ECS/EntityComponentSystem.cs` | 139 |
| `Chunk` | `class` | 8 | `YamaEngine/ECS/EntityComponentSystem.cs` | 204 |
| `Archetype` | `class` | 8 | `YamaEngine/ECS/EntityComponentSystem.cs` | 271 |
| `EntityManager` | `class` | 20 | `YamaEngine/ECS/EntityComponentSystem.cs` | 358 |
| `EntityQuery` | `class` | 7 | `YamaEngine/ECS/EntityComponentSystem.cs` | 682 |
| `EntityQueryBuilder` | `class` | 3 | `YamaEngine/ECS/EntityComponentSystem.cs` | 823 |
| `IJobForEach` | `interface` | 0 | `YamaEngine/ECS/EntityComponentSystem.cs` | 838 |
| `IJobForEach` | `interface` | 0 | `YamaEngine/ECS/EntityComponentSystem.cs` | 844 |
| `IJobForEach` | `interface` | 0 | `YamaEngine/ECS/EntityComponentSystem.cs` | 851 |
| `JobSystem` | `class` | 2 | `YamaEngine/ECS/EntityComponentSystem.cs` | 859 |
| `SystemGroupType` | `enum` | 0 | `YamaEngine/ECS/EntityComponentSystem.cs` | 886 |
| `ISystem` | `interface` | 0 | `YamaEngine/ECS/EntityComponentSystem.cs` | 895 |
| `SystemBase` | `class` | 4 | `YamaEngine/ECS/EntityComponentSystem.cs` | 901 |
| `SystemGroup` | `class` | 8 | `YamaEngine/ECS/EntityComponentSystem.cs` | 912 |
| `World` | `class` | 14 | `YamaEngine/ECS/EntityComponentSystem.cs` | 941 |
| `ParallelSystemBase` | `class` | 2 | `YamaEngine/ECS/EntityComponentSystem.cs` | 1044 |
| `ParallelSystemBase` | `class` | 2 | `YamaEngine/ECS/EntityComponentSystem.cs` | 1084 |
| `ParallelSystemBase` | `class` | 2 | `YamaEngine/ECS/EntityComponentSystem.cs` | 1123 |
| `EntityComponentSystem` | `class` | 24 | `YamaEngine/ECS/EntityComponentSystem.cs` | 1169 |
| `EntityReal` | `struct` | 15 | `YamaEngine/ECS/EntityManagerReal.cs` | 25 |
| `EntityRecord` | `struct` | 6 | `YamaEngine/ECS/EntityManagerReal.cs` | 69 |
| `EntityManagerReal` | `class` | 24 | `YamaEngine/ECS/EntityManagerReal.cs` | 94 |
| `QueryDescription` | `class` | 6 | `YamaEngine/ECS/EntityManagerReal.cs` | 607 |
| `EntityQueryCache` | `class` | 19 | `YamaEngine/ECS/EntityQueryCache.cs` | 30 |
| `QueryCacheStats` | `class` | 13 | `YamaEngine/ECS/EntityQueryCache.cs` | 320 |
| `CacheEntryInfo` | `struct` | 8 | `YamaEngine/ECS/EntityQueryCache.cs` | 373 |
| `LayeredQueryCache` | `class` | 8 | `YamaEngine/ECS/EntityQueryCache.cs` | 398 |
| `QueryCacheManager` | `class` | 7 | `YamaEngine/ECS/EntityQueryCache.cs` | 491 |
| `EntitySparseSet` | `class` | 22 | `YamaEngine/ECS/EntitySparseSet.cs` | 36 |
| `IComponentStorage` | `interface` | 0 | `YamaEngine/ECS/EntitySparseSet.cs` | 486 |
| `ComponentStorage` | `class` | 9 | `YamaEngine/ECS/EntitySparseSet.cs` | 497 |
| `SparseSetStats` | `class` | 9 | `YamaEngine/ECS/EntitySparseSet.cs` | 584 |
| `NavAgentComponent` | `struct` | 13 | `YamaEngine/ECS/NavComponents.cs` | 14 |
| `NavObstacleComponent` | `struct` | 3 | `YamaEngine/ECS/NavComponents.cs` | 57 |
| `PathRequestComponent` | `struct` | 6 | `YamaEngine/ECS/NavComponents.cs` | 70 |
| `DynamicNavObstacleComponent` | `struct` | 3 | `YamaEngine/ECS/NavComponents.cs` | 92 |
| `ParticleEmitterComponent` | `struct` | 14 | `YamaEngine/ECS/ParticleComponents.cs` | 20 |
| `ParticleShapeType` | `enum` | 0 | `YamaEngine/ECS/ParticleComponents.cs` | 79 |
| `EntityQueryReal` | `class` | 13 | `YamaEngine/ECS/SystemBaseReal.cs` | 30 |
| `ArchetypeChunkExtensions` | `class` | 1 | `YamaEngine/ECS/SystemBaseReal.cs` | 283 |
| `QueryScheduleStrategy` | `enum` | 0 | `YamaEngine/ECS/SystemBaseReal.cs` | 306 |
| `ChunkRefAccessor` | `class` | 1 | `YamaEngine/ECS/SystemBaseReal.cs` | 318 |
| `UpdateInGroupAttribute` | `class` | 2 | `YamaEngine/ECS/SystemBaseReal.cs` | 341 |
| `UpdateBeforeAttribute` | `class` | 2 | `YamaEngine/ECS/SystemBaseReal.cs` | 349 |
| `UpdateAfterAttribute` | `class` | 2 | `YamaEngine/ECS/SystemBaseReal.cs` | 357 |
| `SystemBaseReal` | `class` | 9 | `YamaEngine/ECS/SystemBaseReal.cs` | 371 |
| `SystemGroupReal` | `class` | 9 | `YamaEngine/ECS/SystemBaseReal.cs` | 440 |
| `ArchetypeChunkExtensions` | `class` | 1 | `YamaEngine/ECS/SystemBaseReal.cs` | 632 |
| `SystemScheduler` | `class` | 27 | `YamaEngine/ECS/SystemScheduler.cs` | 32 |
| `SchedulerStats` | `class` | 4 | `YamaEngine/ECS/SystemScheduler.cs` | 585 |
| `SystemBuilder` | `class` | 4 | `YamaEngine/ECS/SystemScheduler.cs` | 612 |
| `UIElementType` | `enum` | 0 | `YamaEngine/ECS/UIComponents.cs` | 20 |
| `UICanvasComponent` | `struct` | 9 | `YamaEngine/ECS/UIComponents.cs` | 36 |
| `UICanvasRenderMode` | `enum` | 0 | `YamaEngine/ECS/UIComponents.cs` | 77 |
| `UIElementComponent` | `struct` | 30 | `YamaEngine/ECS/UIComponents.cs` | 87 |
| `FixedStepMode` | `enum` | 0 | `YamaEngine/ECS/WorldManagementReal.cs` | 17 |
| `WorldReal` | `class` | 29 | `YamaEngine/ECS/WorldManagementReal.cs` | 29 |
| `WorldSystemManager` | `class` | 14 | `YamaEngine/ECS/WorldManagementReal.cs` | 328 |
| `WorldTimeSystem` | `class` | 33 | `YamaEngine/ECS/WorldTimeSystem.cs` | 25 |
| `TimeSnapshot` | `struct` | 8 | `YamaEngine/ECS/WorldTimeSystem.cs` | 437 |
| `Timeline` | `class` | 17 | `YamaEngine/ECS/WorldTimeSystem.cs` | 475 |
| `FrameTimeProfiler` | `class` | 11 | `YamaEngine/ECS/WorldTimeSystem.cs` | 599 |
