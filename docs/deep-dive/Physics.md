# 深度说明 · Physics

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 92 |
| 类型声明 | 717 |
| 公开/受保护成员 | 6512 |
| 源码行数 | 69975 |
| 命名空间 | 6 |
| 外部 using 命名空间 | 21 |
| 平均成员/类型 | 9.08 |

---

## 结构画像

本组共 717 个类型声明，类型形态分布：`class` 383、`struct` 210、`enum` 106、`interface` 18。
公开/受保护成员 6512 个，平均每个类型 9.08 个。
命名空间分布：`YamaEngine.Physics` 630、`YamaEngine.Physics.Reality` 33、`YamaEngine.Physics.Real` 32、`YamaEngine.Physics.Advanced` 20、`YamaEngine.Physics.Advanced.Tests` 1、`YamaEngine.Physics.Real.Tests` 1。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Physics/CollisionDetectionReal.cs` | 2683 | 33 | 276 |
| `YamaEngine/Physics/PhysicsDebugger.cs` | 2572 | 24 | 359 |
| `YamaEngine/Physics/PhysicsSerialization.cs` | 2544 | 28 | 301 |
| `YamaEngine/Physics/CharacterControllerSystem.cs` | 2505 | 27 | 209 |
| `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 2100 | 15 | 192 |
| `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 2049 | 19 | 196 |
| `YamaEngine/Physics/CollisionDispatcher.cs` | 1883 | 17 | 127 |
| `YamaEngine/Physics/PhysicsJobSystem.cs` | 1818 | 28 | 253 |
| `YamaEngine/Physics/CollisionBaker.cs` | 1817 | 12 | 83 |
| `YamaEngine/Physics/ConstraintSystem.cs` | 1468 | 13 | 93 |
| `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1466 | 15 | 159 |
| `YamaEngine/Physics/CollisionSolverReal.cs` | 1401 | 16 | 152 |
| `YamaEngine/Physics/BuoyancySystem.cs` | 1356 | 18 | 162 |
| `YamaEngine/Physics/ForceFieldSystem.cs` | 1330 | 13 | 83 |
| `YamaEngine/Physics/PhysicsField.cs` | 1260 | 19 | 106 |
| `YamaEngine/Physics/PhysicsWorldV2.cs` | 1254 | 11 | 156 |
| `YamaEngine/Physics/NarrowphaseSystem.cs` | 1246 | 5 | 38 |
| `YamaEngine/Physics/BroadphaseSystem.cs` | 1204 | 4 | 68 |
| `YamaEngine/Physics/VehiclePhysics.cs` | 1176 | 18 | 140 |
| `YamaEngine/Physics/JoltPhysicsBridge.cs` | 1128 | 22 | 215 |
| `YamaEngine/Physics/WindFieldSystem.cs` | 1124 | 12 | 109 |
| `YamaEngine/Physics/BroadphaseReal.cs` | 1031 | 8 | 52 |
| `YamaEngine/Physics/ShapeDatabase.cs` | 1029 | 7 | 105 |
| `YamaEngine/Physics/PhysicsProfiler.cs` | 1001 | 16 | 139 |
| `YamaEngine/Physics/MagnetismSystem.cs` | 946 | 11 | 85 |
| `YamaEngine/Physics/DestructibleSystem.cs` | 934 | 6 | 46 |
| `YamaEngine/Physics/RagdollSystem.cs` | 899 | 7 | 56 |
| `YamaEngine/Physics/ClothDestructionSystem.cs` | 879 | 15 | 101 |
| `YamaEngine/Physics/PhysicsWorldReal.cs` | 831 | 3 | 46 |
| `YamaEngine/Physics/EnhancedFluidSystem.cs` | 811 | 6 | 56 |
| `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 789 | 11 | 62 |
| `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 788 | 7 | 53 |
| `YamaEngine/Physics/CharacterControllerReal.cs` | 784 | 4 | 30 |
| `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 737 | 4 | 59 |
| `YamaEngine/Physics/RigidBodyDynamics.cs` | 696 | 9 | 66 |
| `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 688 | 7 | 49 |
| `YamaEngine/Physics/FluidParticleSystem.cs` | 683 | 4 | 44 |
| `YamaEngine/Physics/ConstraintSolver.cs` | 644 | 2 | 48 |
| `YamaEngine/Physics/Real/Tests.cs` | 642 | 1 | 7 |
| `YamaEngine/Physics/SoftBodySystem.cs` | 639 | 5 | 45 |
| `YamaEngine/Physics/UnityClothSystem.cs` | 631 | 8 | 63 |
| `YamaEngine/Physics/Advanced/Tests.cs` | 623 | 1 | 11 |
| `YamaEngine/Physics/RopeSimulationSystem.cs` | 623 | 3 | 47 |
| `YamaEngine/Physics/Real/Colliders.cs` | 609 | 10 | 65 |
| `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 607 | 9 | 66 |
| `YamaEngine/Physics/PBDSolver.cs` | 598 | 8 | 57 |
| `YamaEngine/Physics/PhysicsMaterial.cs` | 594 | 5 | 66 |
| `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 586 | 6 | 48 |
| `YamaEngine/Physics/UnityRaycastSystem.cs` | 585 | 3 | 33 |
| `YamaEngine/Physics/DestructionSystem.cs` | 565 | 4 | 37 |
| `YamaEngine/Physics/FluidSimulationSystem.cs` | 557 | 4 | 40 |
| `YamaEngine/Physics/PhysicsWorld.cs` | 556 | 3 | 101 |
| `YamaEngine/Physics/Real/CollisionDetection.cs` | 539 | 3 | 13 |
| `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 506 | 8 | 93 |
| `YamaEngine/Physics/PhysXIntegration.cs` | 497 | 8 | 84 |
| `YamaEngine/Physics/Constraints.cs` | 494 | 9 | 45 |
| `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 491 | 6 | 43 |
| `YamaEngine/Physics/ClothSimulationSystem.cs` | 488 | 4 | 42 |
| `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 478 | 3 | 43 |
| `YamaEngine/Physics/UnityRigidbodySystem.cs` | 461 | 5 | 34 |
| `YamaEngine/Physics/CharacterController.cs` | 453 | 4 | 45 |
| `YamaEngine/Physics/ContactSolverEnhanced.cs` | 451 | 3 | 27 |
| `YamaEngine/Physics/UnityJointSystem.cs` | 446 | 8 | 59 |
| `YamaEngine/Physics/ContactSolver.cs` | 433 | 1 | 22 |
| `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 433 | 4 | 44 |
| `YamaEngine/Physics/Real/ContactManager.cs` | 412 | 2 | 26 |
| `YamaEngine/Physics/UnityCharacterController.cs` | 411 | 3 | 44 |
| `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 410 | 3 | 21 |
| `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 383 | 5 | 46 |
| `YamaEngine/Physics/Real/Rigidbody.cs` | 372 | 4 | 55 |
| `YamaEngine/Physics/UnityColliderSystem.cs` | 335 | 4 | 29 |
| `YamaEngine/Physics/Reality/RealityWorld.cs` | 328 | 3 | 79 |
| `YamaEngine/Physics/CCDSystem.cs` | 322 | 3 | 20 |
| `YamaEngine/Physics/PhysicsDemoScene.cs` | 316 | 2 | 7 |
| `YamaEngine/Physics/Real/PhysicsComponent.cs` | 275 | 2 | 34 |
| `YamaEngine/Physics/PhysicsSystem.cs` | 243 | 11 | 30 |
| `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 243 | 2 | 35 |
| `YamaEngine/Physics/Reality/RealityChemistry.cs` | 224 | 5 | 30 |
| `YamaEngine/Physics/Real/Constraints.cs` | 213 | 4 | 15 |
| `YamaEngine/Physics/Reality/RealityGas.cs` | 176 | 4 | 27 |
| `YamaEngine/Physics/Reality/RealityTransport.cs` | 172 | 3 | 25 |
| `YamaEngine/Physics/Reality/RealityCore.cs` | 163 | 8 | 42 |
| `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 152 | 3 | 20 |
| `YamaEngine/Physics/Reality/RealityScenarios.cs` | 152 | 5 | 29 |
| `YamaEngine/Physics/PhysicsRenderBridge.cs` | 127 | 1 | 7 |
| `YamaEngine/Physics/Innovations/AdaptiveSubstepper.cs` | 92 | 1 | 10 |
| `YamaEngine/Physics/Innovations/StackStabilizer.cs` | 73 | 1 | 8 |
| `YamaEngine/Physics/Innovations/OriginShiftCoordinator.cs` | 67 | 1 | 8 |
| `YamaEngine/Physics/IPhysicsWorld.cs` | 62 | 1 | 0 |
| `YamaEngine/Physics/Innovations/SmartEdgeFilterSettings.cs` | 57 | 2 | 6 |
| `YamaEngine/Physics/ListAsSpanExtensions.cs` | 29 | 1 | 1 |
| `YamaEngine/Physics/PhysicsLayers.cs` | 27 | 1 | 4 |

## 行数最高的十个文件

- `YamaEngine/Physics/CollisionDetectionReal.cs` — 2683 行
- `YamaEngine/Physics/PhysicsDebugger.cs` — 2572 行
- `YamaEngine/Physics/PhysicsSerialization.cs` — 2544 行
- `YamaEngine/Physics/CharacterControllerSystem.cs` — 2505 行
- `YamaEngine/Physics/RagdollPhysicsSystem.cs` — 2100 行
- `YamaEngine/Physics/PhysicsOptimizationSystem.cs` — 2049 行
- `YamaEngine/Physics/CollisionDispatcher.cs` — 1883 行
- `YamaEngine/Physics/PhysicsJobSystem.cs` — 1818 行
- `YamaEngine/Physics/CollisionBaker.cs` — 1817 行
- `YamaEngine/Physics/ConstraintSystem.cs` — 1468 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Numerics` | 675 |
| `System.Collections.Generic` | 594 |
| `System.Runtime.CompilerServices` | 278 |
| `System.Runtime.InteropServices` | 145 |
| `System.Linq` | 114 |
| `System.Text` | 96 |
| `YamaEngine.ECS` | 71 |
| `System.Diagnostics` | 63 |
| `System.IO` | 62 |
| `System.Globalization` | 60 |
| `System.Threading` | 51 |
| `YamaEngine.RHI` | 34 |
| `System.Collections.Concurrent` | 28 |
| `System.IO.Compression` | 28 |
| `System.Threading.Tasks` | 23 |
| `YamaEngine.Rendering` | 11 |
| `YamaEngine.Modeling` | 6 |
| `YamaEngine.Particles` | 6 |
| `YamaEngine.Audio` | 6 |
| `YamaEngine.Assets` | 3 |
| `System.Text.Json` | 3 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EntityComponentSystem` | 17 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Physics.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `ClothSimulator` | `class` | 14 | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 10 |
| `ClothParticle` | `struct` | 8 | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 614 |
| `SpringConstraint` | `struct` | 6 | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 629 |
| `SpringType` | `enum` | 0 | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 642 |
| `ClothEdge` | `enum` | 0 | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 652 |
| `ClothCorner` | `enum` | 0 | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 663 |
| `ClothPhysicsSettings` | `class` | 25 | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 674 |
| `DestructionSimulator` | `class` | 7 | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 10 |
| `DestructibleBody` | `struct` | 4 | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 329 |
| `Fragment` | `struct` | 7 | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 340 |
| `Debris` | `struct` | 6 | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 366 |
| `DestructionMaterial` | `struct` | 9 | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 390 |
| `DestructionPhysicsSettings` | `class` | 10 | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 459 |
| `SoftBodySimulator` | `class` | 12 | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 10 |
| `SoftBodyParticle` | `struct` | 6 | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 540 |
| `DistanceConstraint` | `struct` | 4 | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 553 |
| `VolumeConstraint` | `struct` | 3 | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 564 |
| `PressureConstraint` | `struct` | 4 | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 574 |
| `CollisionSphere` | `struct` | 2 | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 585 |
| `SoftBodyPhysicsSettings` | `class` | 18 | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 594 |
| `AdvancedPhysicsTests` | `class` | 11 | `YamaEngine/Physics/Advanced/Tests.cs` | 9 |
| `DynamicTreeNode` | `struct` | 9 | `YamaEngine/Physics/BroadphaseReal.cs` | 27 |
| `DynamicAABBTree` | `class` | 11 | `YamaEngine/Physics/BroadphaseReal.cs` | 41 |
| `SAPInterval` | `struct` | 4 | `YamaEngine/Physics/BroadphaseReal.cs` | 544 |
| `SweepAndPrune` | `class` | 5 | `YamaEngine/Physics/BroadphaseReal.cs` | 553 |
| `SpatialHashGrid` | `class` | 10 | `YamaEngine/Physics/BroadphaseReal.cs` | 743 |
| `CollisionFilter` | `struct` | 7 | `YamaEngine/Physics/BroadphaseReal.cs` | 939 |
| `CollisionFilterUtils` | `class` | 2 | `YamaEngine/Physics/BroadphaseReal.cs` | 968 |
| `CollisionFilterMatrix` | `class` | 4 | `YamaEngine/Physics/BroadphaseReal.cs` | 993 |
| `BroadphaseAlgorithm` | `enum` | 0 | `YamaEngine/Physics/BroadphaseSystem.cs` | 26 |
| `CandidatePair` | `struct` | 3 | `YamaEngine/Physics/BroadphaseSystem.cs` | 35 |
| `AABB` | `struct` | 18 | `YamaEngine/Physics/BroadphaseSystem.cs` | 49 |
| `BroadphaseSystem` | `class` | 47 | `YamaEngine/Physics/BroadphaseSystem.cs` | 170 |
| `FluidType` | `enum` | 0 | `YamaEngine/Physics/BuoyancySystem.cs` | 28 |
| `FluidProperties` | `struct` | 23 | `YamaEngine/Physics/BuoyancySystem.cs` | 43 |
| `WaterBody` | `class` | 22 | `YamaEngine/Physics/BuoyancySystem.cs` | 210 |
| `BuoyancyForceField` | `struct` | 5 | `YamaEngine/Physics/BuoyancySystem.cs` | 337 |
| `BuoyancyForceFieldType` | `enum` | 0 | `YamaEngine/Physics/BuoyancySystem.cs` | 347 |
| `BuoyantBody` | `struct` | 20 | `YamaEngine/Physics/BuoyancySystem.cs` | 358 |
| `BuoyancyShapeType` | `enum` | 0 | `YamaEngine/Physics/BuoyancySystem.cs` | 384 |
| `BuoyancySamplePoint` | `struct` | 3 | `YamaEngine/Physics/BuoyancySystem.cs` | 397 |
| `BuoyancySystem` | `class` | 26 | `YamaEngine/Physics/BuoyancySystem.cs` | 407 |
| `ShipConfig` | `class` | 19 | `YamaEngine/Physics/BuoyancySystem.cs` | 1023 |
| `ShipPhysics` | `class` | 13 | `YamaEngine/Physics/BuoyancySystem.cs` | 1047 |
| `WaveGenerator` | `class` | 10 | `YamaEngine/Physics/BuoyancySystem.cs` | 1152 |
| `Wave` | `struct` | 5 | `YamaEngine/Physics/BuoyancySystem.cs` | 1240 |
| `BuoyancyDebugDraw` | `struct` | 8 | `YamaEngine/Physics/BuoyancySystem.cs` | 1254 |
| `BuoyancyDebugExtensions` | `class` | 1 | `YamaEngine/Physics/BuoyancySystem.cs` | 1267 |
| `WaterSoundEventType` | `enum` | 0 | `YamaEngine/Physics/BuoyancySystem.cs` | 1281 |
| `WaterSoundEvent` | `struct` | 4 | `YamaEngine/Physics/BuoyancySystem.cs` | 1291 |
| `WaterSoundDetector` | `class` | 3 | `YamaEngine/Physics/BuoyancySystem.cs` | 1300 |
| `CCDConfig` | `struct` | 7 | `YamaEngine/Physics/CCDSystem.cs` | 32 |
| `CCDHit` | `struct` | 5 | `YamaEngine/Physics/CCDSystem.cs` | 56 |
| `CCDSystem` | `class` | 8 | `YamaEngine/Physics/CCDSystem.cs` | 73 |
| `CharacterGroundState` | `enum` | 0 | `YamaEngine/Physics/CharacterController.cs` | 28 |
| `CharacterSettings` | `class` | 16 | `YamaEngine/Physics/CharacterController.cs` | 41 |
| `CharacterStateSnapshot` | `struct` | 9 | `YamaEngine/Physics/CharacterController.cs` | 98 |
| `CharacterController` | `class` | 20 | `YamaEngine/Physics/CharacterController.cs` | 143 |
| `CharacterControllerState` | `enum` | 0 | `YamaEngine/Physics/CharacterControllerReal.cs` | 29 |
| `CharacterControllerConfig` | `struct` | 11 | `YamaEngine/Physics/CharacterControllerReal.cs` | 42 |
| `CharacterMoveResult` | `struct` | 6 | `YamaEngine/Physics/CharacterControllerReal.cs` | 90 |
| `CharacterControllerReal` | `class` | 13 | `YamaEngine/Physics/CharacterControllerReal.cs` | 121 |
| `CharacterShapeType` | `enum` | 0 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 28 |
| `CharacterState` | `enum` | 0 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 43 |
| `MovementMode` | `enum` | 0 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 71 |
| `CharacterConfig` | `struct` | 45 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 86 |
| `CharacterCollisionInfo` | `struct` | 9 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 273 |
| `SurfaceType` | `enum` | 0 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 304 |
| `ICharacterWorldQuery` | `interface` | 0 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 319 |
| `CharacterInput` | `struct` | 11 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 357 |
| `CharacterOutput` | `struct` | 19 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 396 |
| `CharacterControllerSystem` | `class` | 24 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 460 |
| `MathHelper` | `class` | 5 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1532 |
| `CharacterControllerManager` | `class` | 9 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1591 |
| `CharacterPresets` | `class` | 6 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1681 |
| `CharacterEventType` | `enum` | 0 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1968 |
| `CharacterEvent` | `struct` | 5 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1990 |
| `CharacterEventQueue` | `class` | 5 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2002 |
| `CharacterDebugInfo` | `struct` | 14 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2036 |
| `CharacterDebugExtensions` | `class` | 1 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2057 |
| `ZoneEffectType` | `enum` | 0 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2090 |
| `ZoneEffect` | `struct` | 5 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2103 |
| `CharacterZoneManager` | `class` | 6 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2113 |
| `AICharacterController` | `class` | 9 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2206 |
| `CharacterStateSnapshotNetwork` | `struct` | 10 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2305 |
| `CharacterStateHistory` | `class` | 6 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2322 |
| `CharacterInputFrame` | `struct` | 4 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2382 |
| `CharacterInputRecorder` | `class` | 8 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2391 |
| `ThirdPersonFollowCamera` | `class` | 8 | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2445 |
| `ClothSpringType` | `enum` | 0 | `YamaEngine/Physics/ClothDestructionSystem.cs` | 46 |
| `ClothParticle` | `struct` | 6 | `YamaEngine/Physics/ClothDestructionSystem.cs` | 60 |
| `ClothSpring` | `struct` | 5 | `YamaEngine/Physics/ClothDestructionSystem.cs` | 81 |
| `ClothConfig` | `class` | 14 | `YamaEngine/Physics/ClothDestructionSystem.cs` | 98 |
| `ClothAsset` | `class` | 2 | `YamaEngine/Physics/ClothDestructionSystem.cs` | 134 |
| `ClothComponent` | `struct` | 6 | `YamaEngine/Physics/ClothDestructionSystem.cs` | 145 |
| `ClothSimulator` | `class` | 10 | `YamaEngine/Physics/ClothDestructionSystem.cs` | 166 |
| `ClothGPUSimulator` | `class` | 14 | `YamaEngine/Physics/ClothDestructionSystem.cs` | 422 |
| `DestructibleMaterial` | `class` | 8 | `YamaEngine/Physics/ClothDestructionSystem.cs` | 578 |
| `DestructibleChunk` | `class` | 13 | `YamaEngine/Physics/ClothDestructionSystem.cs` | 602 |
| `DestructibleAsset` | `class` | 5 | `YamaEngine/Physics/ClothDestructionSystem.cs` | 637 |
| `DestructibleComponent` | `struct` | 4 | `YamaEngine/Physics/ClothDestructionSystem.cs` | 654 |
| `DebrisParticle` | `struct` | 4 | `YamaEngine/Physics/ClothDestructionSystem.cs` | 669 |
| `VoronoiFracture` | `class` | 1 | `YamaEngine/Physics/ClothDestructionSystem.cs` | 686 |
| `ClothSystem` | `class` | 9 | `YamaEngine/Physics/ClothDestructionSystem.cs` | 803 |
| `ClothPBDParticle` | `struct` | 9 | `YamaEngine/Physics/ClothSimulationSystem.cs` | 32 |
| `ClothPBDConstraintType` | `enum` | 0 | `YamaEngine/Physics/ClothSimulationSystem.cs` | 46 |
| `ClothPBDConstraint` | `struct` | 8 | `YamaEngine/Physics/ClothSimulationSystem.cs` | 55 |
| `ClothSimulationSystem` | `class` | 25 | `YamaEngine/Physics/ClothSimulationSystem.cs` | 80 |
| `CollisionShapeKind` | `enum` | 0 | `YamaEngine/Physics/CollisionBaker.cs` | 28 |
| `CollisionCookingOptions` | `class` | 11 | `YamaEngine/Physics/CollisionBaker.cs` | 41 |
| `CollisionShape` | `class` | 33 | `YamaEngine/Physics/CollisionBaker.cs` | 85 |
| `TriangleMeshSubMesh` | `struct` | 4 | `YamaEngine/Physics/CollisionBaker.cs` | 315 |
| `BVHNode` | `struct` | 7 | `YamaEngine/Physics/CollisionBaker.cs` | 331 |
| `CollisionMeshData` | `class` | 6 | `YamaEngine/Physics/CollisionBaker.cs` | 362 |
| `ConvexHullBuilder` | `class` | 8 | `YamaEngine/Physics/CollisionBaker.cs` | 414 |
| `TriangleMeshCollisionBaker` | `class` | 1 | `YamaEngine/Physics/CollisionBaker.cs` | 1008 |
| `SimplifiedCollisionGenerator` | `class` | 4 | `YamaEngine/Physics/CollisionBaker.cs` | 1284 |
| `HeightFieldBaker` | `class` | 1 | `YamaEngine/Physics/CollisionBaker.cs` | 1495 |
| `CookingProgressEventArgs` | `class` | 3 | `YamaEngine/Physics/CollisionBaker.cs` | 1643 |
| `CollisionCooker` | `class` | 5 | `YamaEngine/Physics/CollisionBaker.cs` | 1658 |
| `PhysicsVector3` | `struct` | 42 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 31 |
| `PhysicsVector2` | `struct` | 20 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 238 |
| `PhysicsVector4` | `struct` | 7 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 303 |
| `PhysicsQuaternion` | `struct` | 19 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 331 |
| `PhysicsMatrix3x3` | `struct` | 13 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 488 |
| `PhysicsMatrix4x4` | `struct` | 13 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 592 |
| `PhysicsTransform` | `struct` | 12 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 752 |
| `GJKSimplex` | `struct` | 8 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 802 |
| `GJKResult` | `struct` | 5 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1023 |
| `GJK` | `class` | 3 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1033 |
| `EPAEdge` | `struct` | 4 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1207 |
| `EPATriangle` | `struct` | 7 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1216 |
| `EPAMesh` | `class` | 7 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1228 |
| `EPAContactInfo` | `struct` | 3 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1308 |
| `EPA` | `class` | 1 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1316 |
| `AABBShape` | `struct` | 11 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1481 |
| `OBBShape` | `struct` | 8 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1522 |
| `SphereShapeData` | `struct` | 3 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1576 |
| `CapsuleShapeData` | `struct` | 4 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1588 |
| `SAT` | `class` | 7 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1601 |
| `RaycastHitData` | `struct` | 5 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1858 |
| `Raycast` | `class` | 7 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1868 |
| `RealShapeType` | `enum` | 0 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2126 |
| `Shape` | `class` | 8 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2141 |
| `RealSphereShape` | `class` | 6 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2173 |
| `RealBoxShape` | `class` | 6 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2200 |
| `ConvexMeshShape` | `class` | 9 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2236 |
| `HeightFieldShape` | `class` | 12 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2320 |
| `RealCapsuleShape` | `class` | 7 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2404 |
| `RealPlaneShape` | `class` | 7 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2452 |
| `CompositeShape` | `class` | 6 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2484 |
| `ShapeCollisionDispatcher` | `class` | 4 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2543 |
| `Vector4Extensions` | `class` | 2 | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2671 |
| `CollisionShapeType` | `enum` | 0 | `YamaEngine/Physics/CollisionDispatcher.cs` | 29 |
| `CollisionAlgorithmType` | `enum` | 0 | `YamaEngine/Physics/CollisionDispatcher.cs` | 47 |
| `CollisionQueryInput` | `struct` | 10 | `YamaEngine/Physics/CollisionDispatcher.cs` | 75 |
| `CollisionQueryOutput` | `struct` | 8 | `YamaEngine/Physics/CollisionDispatcher.cs` | 92 |
| `ICollisionShape` | `interface` | 0 | `YamaEngine/Physics/CollisionDispatcher.cs` | 105 |
| `CollisionDispatcher` | `class` | 23 | `YamaEngine/Physics/CollisionDispatcher.cs` | 119 |
| `SphereShape` | `class` | 8 | `YamaEngine/Physics/CollisionDispatcher.cs` | 1078 |
| `BoxShape` | `class` | 9 | `YamaEngine/Physics/CollisionDispatcher.cs` | 1124 |
| `CapsuleShape` | `class` | 10 | `YamaEngine/Physics/CollisionDispatcher.cs` | 1210 |
| `PlaneShape` | `class` | 9 | `YamaEngine/Physics/CollisionDispatcher.cs` | 1366 |
| `ConvexHullShape` | `class` | 8 | `YamaEngine/Physics/CollisionDispatcher.cs` | 1403 |
| `MeshShape` | `class` | 6 | `YamaEngine/Physics/CollisionDispatcher.cs` | 1478 |
| `MeshTriangle` | `struct` | 5 | `YamaEngine/Physics/CollisionDispatcher.cs` | 1491 |
| `CompoundShape` | `class` | 0 | `YamaEngine/Physics/CollisionDispatcher.cs` | 1621 |
| `ChildShape` | `struct` | 14 | `YamaEngine/Physics/CollisionDispatcher.cs` | 1623 |
| `HeightfieldShape` | `class` | 14 | `YamaEngine/Physics/CollisionDispatcher.cs` | 1724 |
| `ShapeSupport` | `class` | 3 | `YamaEngine/Physics/CollisionDispatcher.cs` | 1866 |
| `ContactPoint` | `struct` | 25 | `YamaEngine/Physics/CollisionSolverReal.cs` | 29 |
| `ContactManifold` | `class` | 9 | `YamaEngine/Physics/CollisionSolverReal.cs` | 122 |
| `SolverSettings` | `struct` | 8 | `YamaEngine/Physics/CollisionSolverReal.cs` | 197 |
| `IRigidBodyProxy` | `interface` | 0 | `YamaEngine/Physics/CollisionSolverReal.cs` | 233 |
| `SequentialImpulseSolver` | `class` | 6 | `YamaEngine/Physics/CollisionSolverReal.cs` | 259 |
| `PositionConstraintSolver` | `class` | 4 | `YamaEngine/Physics/CollisionSolverReal.cs` | 483 |
| `SolverConstraint` | `class` | 6 | `YamaEngine/Physics/CollisionSolverReal.cs` | 583 |
| `PointConstraint` | `class` | 8 | `YamaEngine/Physics/CollisionSolverReal.cs` | 606 |
| `SolverHingeConstraint` | `class` | 15 | `YamaEngine/Physics/CollisionSolverReal.cs` | 680 |
| `SolverSliderConstraint` | `class` | 13 | `YamaEngine/Physics/CollisionSolverReal.cs` | 809 |
| `ConeTwistConstraint` | `class` | 12 | `YamaEngine/Physics/CollisionSolverReal.cs` | 923 |
| `SolverDistanceConstraint` | `class` | 10 | `YamaEngine/Physics/CollisionSolverReal.cs` | 1028 |
| `Dof6SpringConstraint` | `class` | 16 | `YamaEngine/Physics/CollisionSolverReal.cs` | 1112 |
| `GearConstraint` | `class` | 7 | `YamaEngine/Physics/CollisionSolverReal.cs` | 1238 |
| `PulleyConstraint` | `class` | 9 | `YamaEngine/Physics/CollisionSolverReal.cs` | 1282 |
| `ContactConstraint` | `class` | 4 | `YamaEngine/Physics/CollisionSolverReal.cs` | 1372 |
| `ConstraintSolver` | `class` | 37 | `YamaEngine/Physics/ConstraintSolver.cs` | 31 |
| `ConstraintDesc` | `struct` | 11 | `YamaEngine/Physics/ConstraintSolver.cs` | 630 |
| `JointType` | `enum` | 0 | `YamaEngine/Physics/ConstraintSystem.cs` | 33 |
| `PhysicsJoint` | `class` | 19 | `YamaEngine/Physics/ConstraintSystem.cs` | 62 |
| `DistanceJoint` | `class` | 7 | `YamaEngine/Physics/ConstraintSystem.cs` | 178 |
| `HingeJoint` | `class` | 12 | `YamaEngine/Physics/ConstraintSystem.cs` | 296 |
| `SliderJoint` | `class` | 9 | `YamaEngine/Physics/ConstraintSystem.cs` | 542 |
| `SpringJoint` | `class` | 6 | `YamaEngine/Physics/ConstraintSystem.cs` | 725 |
| `FixedJoint` | `class` | 3 | `YamaEngine/Physics/ConstraintSystem.cs` | 815 |
| `ConeTwistJoint` | `class` | 9 | `YamaEngine/Physics/ConstraintSystem.cs` | 930 |
| `BallSocketJoint` | `class` | 3 | `YamaEngine/Physics/ConstraintSystem.cs` | 1084 |
| `SphericalJoint` | `class` | 1 | `YamaEngine/Physics/ConstraintSystem.cs` | 1145 |
| `PointJoint` | `class` | 1 | `YamaEngine/Physics/ConstraintSystem.cs` | 1155 |
| `JacobianSolver` | `class` | 16 | `YamaEngine/Physics/ConstraintSystem.cs` | 1172 |
| `JointFactory` | `class` | 7 | `YamaEngine/Physics/ConstraintSystem.cs` | 1378 |
| `ConstraintMotorMode` | `enum` | 0 | `YamaEngine/Physics/Constraints.cs` | 27 |
| `ConstraintKind` | `enum` | 0 | `YamaEngine/Physics/Constraints.cs` | 40 |
| `Constraint` | `class` | 20 | `YamaEngine/Physics/Constraints.cs` | 54 |
| `BallConstraint` | `class` | 2 | `YamaEngine/Physics/Constraints.cs` | 173 |
| `FixedConstraint` | `class` | 0 | `YamaEngine/Physics/Constraints.cs` | 194 |
| `HingeConstraint` | `class` | 5 | `YamaEngine/Physics/Constraints.cs` | 203 |
| `SliderConstraint` | `class` | 6 | `YamaEngine/Physics/Constraints.cs` | 235 |
| `DistanceConstraint` | `class` | 4 | `YamaEngine/Physics/Constraints.cs` | 273 |
| `ConstraintFactory` | `class` | 8 | `YamaEngine/Physics/Constraints.cs` | 328 |
| `ContactSolver` | `class` | 22 | `YamaEngine/Physics/ContactSolver.cs` | 28 |
| `FrictionConfig` | `struct` | 5 | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 30 |
| `EnhancedContactSolverData` | `struct` | 18 | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 58 |
| `ContactSolverEnhanced` | `class` | 4 | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 107 |
| `FractureMethod` | `enum` | 0 | `YamaEngine/Physics/DestructibleSystem.cs` | 49 |
| `FractureRequest` | `class` | 6 | `YamaEngine/Physics/DestructibleSystem.cs` | 64 |
| `FractureResult` | `class` | 6 | `YamaEngine/Physics/DestructibleSystem.cs` | 88 |
| `FractureProcessor` | `class` | 2 | `YamaEngine/Physics/DestructibleSystem.cs` | 113 |
| `DestructibleSystem` | `class` | 16 | `YamaEngine/Physics/DestructibleSystem.cs` | 491 |
| `ChunkState` | `enum` | 16 | `YamaEngine/Physics/DestructibleSystem.cs` | 550 |
| `DestructionType` | `enum` | 0 | `YamaEngine/Physics/DestructionSystem.cs` | 25 |
| `Fragment` | `struct` | 9 | `YamaEngine/Physics/DestructionSystem.cs` | 34 |
| `DestructionSystem` | `class` | 25 | `YamaEngine/Physics/DestructionSystem.cs` | 50 |
| `DestructionStats` | `struct` | 3 | `YamaEngine/Physics/DestructionSystem.cs` | 558 |
| `FoamParticleType` | `enum` | 0 | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 37 |
| `FoamParticle` | `struct` | 8 | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 52 |
| `RippleField` | `class` | 10 | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 71 |
| `CausticsApproximator` | `class` | 7 | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 216 |
| `EnhancedFluidSystem` | `class` | 24 | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 301 |
| `EnhancedFluidStats` | `struct` | 7 | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 798 |
| `FluidParticle` | `struct` | 10 | `YamaEngine/Physics/FluidParticleSystem.cs` | 29 |
| `SPHKernel` | `class` | 4 | `YamaEngine/Physics/FluidParticleSystem.cs` | 73 |
| `FluidConfig` | `class` | 17 | `YamaEngine/Physics/FluidParticleSystem.cs` | 147 |
| `SPHSimulator` | `class` | 13 | `YamaEngine/Physics/FluidParticleSystem.cs` | 234 |
| `SPHFluidType` | `enum` | 0 | `YamaEngine/Physics/FluidSimulationSystem.cs` | 40 |
| `SPHFluidParticle` | `struct` | 11 | `YamaEngine/Physics/FluidSimulationSystem.cs` | 49 |
| `SPHFluidStats` | `struct` | 6 | `YamaEngine/Physics/FluidSimulationSystem.cs` | 65 |
| `FluidSimulationSystem` | `class` | 23 | `YamaEngine/Physics/FluidSimulationSystem.cs` | 78 |
| `ForceFieldType` | `enum` | 0 | `YamaEngine/Physics/ForceFieldSystem.cs` | 44 |
| `ForceFieldFalloffType` | `enum` | 0 | `YamaEngine/Physics/ForceFieldSystem.cs` | 63 |
| `ForceFieldShapeType` | `enum` | 0 | `YamaEngine/Physics/ForceFieldSystem.cs` | 76 |
| `ForceFieldShape` | `struct` | 16 | `YamaEngine/Physics/ForceFieldSystem.cs` | 96 |
| `ForceFieldComponent` | `struct` | 15 | `YamaEngine/Physics/ForceFieldSystem.cs` | 312 |
| `FieldBVHNode` | `class` | 6 | `YamaEngine/Physics/ForceFieldSystem.cs` | 388 |
| `FieldQuery` | `class` | 5 | `YamaEngine/Physics/ForceFieldSystem.cs` | 410 |
| `WindField` | `class` | 10 | `YamaEngine/Physics/ForceFieldSystem.cs` | 604 |
| `ForceFieldSystem` | `class` | 6 | `YamaEngine/Physics/ForceFieldSystem.cs` | 698 |
| `ForceFieldRenderer` | `class` | 0 | `YamaEngine/Physics/ForceFieldSystem.cs` | 885 |
| `GizmoLine` | `struct` | 3 | `YamaEngine/Physics/ForceFieldSystem.cs` | 888 |
| `GizmoArrow` | `struct` | 11 | `YamaEngine/Physics/ForceFieldSystem.cs` | 899 |
| `ForceFieldSystemManager` | `class` | 11 | `YamaEngine/Physics/ForceFieldSystem.cs` | 1190 |
| `IPhysicsWorld` | `interface` | 0 | `YamaEngine/Physics/IPhysicsWorld.cs` | 32 |
| `AdaptiveSubstepper` | `class` | 10 | `YamaEngine/Physics/Innovations/AdaptiveSubstepper.cs` | 18 |
| `OriginShiftCoordinator` | `class` | 8 | `YamaEngine/Physics/Innovations/OriginShiftCoordinator.cs` | 19 |
| `EdgeFilterPreset` | `enum` | 0 | `YamaEngine/Physics/Innovations/SmartEdgeFilterSettings.cs` | 14 |
| `SmartEdgeFilterSettings` | `class` | 6 | `YamaEngine/Physics/Innovations/SmartEdgeFilterSettings.cs` | 25 |
| `StackStabilizer` | `class` | 8 | `YamaEngine/Physics/Innovations/StackStabilizer.cs` | 17 |
| `JoltNativeLib` | `class` | 1 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 38 |
| `NativeVec3` | `struct` | 8 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 50 |
| `NativeQuat` | `struct` | 7 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 68 |
| `NativePhysicsSettings` | `struct` | 14 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 86 |
| `NativeBodyCreationSettings` | `struct` | 19 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 108 |
| `NativeRaycastResult` | `struct` | 6 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 133 |
| `NativeContactManifold` | `struct` | 10 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 145 |
| `NativeContactPoint` | `struct` | 3 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 165 |
| `NativeGroundState` | `struct` | 6 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 174 |
| `NativeCharacterUpdateSettings` | `struct` | 7 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 186 |
| `SJ_MotionQuality` | `enum` | 0 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 202 |
| `SJ_MotionType` | `enum` | 0 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 209 |
| `SJ_Activation` | `enum` | 0 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 217 |
| `SJ_GroundState` | `enum` | 0 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 225 |
| `SJ_ConstraintType` | `enum` | 0 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 234 |
| `SJ_ValidateResult` | `enum` | 0 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 251 |
| `PhysicsSystemHandle` | `struct` | 9 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 265 |
| `ShapeSettingsHandle` | `struct` | 6 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 278 |
| `ShapeHandle` | `struct` | 6 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 289 |
| `CharacterHandle` | `struct` | 6 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 300 |
| `JoltNative` | `class` | 92 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 342 |
| `JoltBridge` | `class` | 15 | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 867 |
| `ListAsSpanExtensions` | `class` | 1 | `YamaEngine/Physics/ListAsSpanExtensions.cs` | 21 |
| `MagneticPole` | `enum` | 0 | `YamaEngine/Physics/MagnetismSystem.cs` | 28 |
| `MagneticSourceType` | `enum` | 0 | `YamaEngine/Physics/MagnetismSystem.cs` | 36 |
| `MagneticSource` | `class` | 18 | `YamaEngine/Physics/MagnetismSystem.cs` | 55 |
| `MagneticBodyType` | `enum` | 0 | `YamaEngine/Physics/MagnetismSystem.cs` | 170 |
| `MagneticBody` | `struct` | 15 | `YamaEngine/Physics/MagnetismSystem.cs` | 192 |
| `MagnetismSystem` | `class` | 32 | `YamaEngine/Physics/MagnetismSystem.cs` | 226 |
| `MagneticFieldLine` | `struct` | 2 | `YamaEngine/Physics/MagnetismSystem.cs` | 760 |
| `MagneticFieldLineGenerator` | `class` | 3 | `YamaEngine/Physics/MagnetismSystem.cs` | 767 |
| `ElectromagneticInduction` | `struct` | 4 | `YamaEngine/Physics/MagnetismSystem.cs` | 829 |
| `ElectromagneticInductionCalculator` | `class` | 3 | `YamaEngine/Physics/MagnetismSystem.cs` | 838 |
| `MagneticMaterials` | `class` | 8 | `YamaEngine/Physics/MagnetismSystem.cs` | 888 |
| `ManifoldPoint` | `struct` | 3 | `YamaEngine/Physics/NarrowphaseSystem.cs` | 28 |
| `NarrowphaseContactManifold` | `struct` | 11 | `YamaEngine/Physics/NarrowphaseSystem.cs` | 38 |
| `ISupportShape` | `interface` | 0 | `YamaEngine/Physics/NarrowphaseSystem.cs` | 70 |
| `NarrowphaseSystem` | `class` | 15 | `YamaEngine/Physics/NarrowphaseSystem.cs` | 81 |
| `TriangleShape` | `class` | 9 | `YamaEngine/Physics/NarrowphaseSystem.cs` | 1189 |
| `PBDParticle` | `struct` | 9 | `YamaEngine/Physics/PBDSolver.cs` | 34 |
| `PBDConstraintType` | `enum` | 0 | `YamaEngine/Physics/PBDSolver.cs` | 59 |
| `IPBDConstraint` | `interface` | 0 | `YamaEngine/Physics/PBDSolver.cs` | 73 |
| `DistancePBDConstraint` | `struct` | 7 | `YamaEngine/Physics/PBDSolver.cs` | 86 |
| `CollisionPBDConstraint` | `struct` | 7 | `YamaEngine/Physics/PBDSolver.cs` | 129 |
| `VolumePBDConstraint` | `struct` | 6 | `YamaEngine/Physics/PBDSolver.cs` | 182 |
| `ShapeMatchingPBDConstraint` | `struct` | 8 | `YamaEngine/Physics/PBDSolver.cs` | 249 |
| `PBDSolver` | `class` | 20 | `YamaEngine/Physics/PBDSolver.cs` | 402 |
| `ParticleType` | `enum` | 0 | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 34 |
| `ParticleBehavior` | `enum` | 0 | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 50 |
| `ParticleSystemConfig` | `struct` | 21 | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 80 |
| `ParticleEmitterConfig` | `struct` | 25 | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 131 |
| `ParticleContact` | `struct` | 7 | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 167 |
| `IParticleWorldQuery` | `interface` | 0 | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 181 |
| `ParticleData` | `class` | 26 | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 190 |
| `ParticleEmitter` | `class` | 13 | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 286 |
| `ParticleSpatialGrid` | `class` | 7 | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 415 |
| `ParticlePhysicsSystem` | `class` | 29 | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 508 |
| `ParticleEffectPresets` | `class` | 8 | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1136 |
| `ParticleGroup` | `class` | 5 | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1327 |
| `ParticleGroupManager` | `class` | 7 | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1339 |
| `ParticleConstraint` | `struct` | 6 | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1400 |
| `ParticleConstraintSystem` | `class` | 5 | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1411 |
| `PhysXNative` | `class` | 15 | `YamaEngine/Physics/PhysXIntegration.cs` | 18 |
| `FilterData` | `struct` | 0 | `YamaEngine/Physics/PhysXIntegration.cs` | 134 |
| `QueryFilterData` | `struct` | 0 | `YamaEngine/Physics/PhysXIntegration.cs` | 135 |
| `RaycastHit` | `struct` | 8 | `YamaEngine/Physics/PhysXIntegration.cs` | 136 |
| `PhysXForceMode` | `enum` | 0 | `YamaEngine/Physics/PhysXIntegration.cs` | 149 |
| `ContactEventType` | `enum` | 0 | `YamaEngine/Physics/PhysXIntegration.cs` | 158 |
| `PhysXWorld` | `class` | 49 | `YamaEngine/Physics/PhysXIntegration.cs` | 162 |
| `PhysXPhysicsSystem` | `class` | 12 | `YamaEngine/Physics/PhysXIntegration.cs` | 466 |
| `DebugPrimitiveType` | `enum` | 0 | `YamaEngine/Physics/PhysicsDebugger.cs` | 30 |
| `DebugRenderLayer` | `enum` | 0 | `YamaEngine/Physics/PhysicsDebugger.cs` | 45 |
| `DebugColors` | `class` | 22 | `YamaEngine/Physics/PhysicsDebugger.cs` | 72 |
| `BodyDebugState` | `enum` | 0 | `YamaEngine/Physics/PhysicsDebugger.cs` | 126 |
| `CollisionSeverity` | `enum` | 0 | `YamaEngine/Physics/PhysicsDebugger.cs` | 138 |
| `DebugVertex` | `struct` | 3 | `YamaEngine/Physics/PhysicsDebugger.cs` | 148 |
| `DebugPrimitive` | `struct` | 10 | `YamaEngine/Physics/PhysicsDebugger.cs` | 156 |
| `DebugText` | `struct` | 9 | `YamaEngine/Physics/PhysicsDebugger.cs` | 171 |
| `DebugDrawConfig` | `class` | 91 | `YamaEngine/Physics/PhysicsDebugger.cs` | 185 |
| `DebugStatsSnapshot` | `struct` | 24 | `YamaEngine/Physics/PhysicsDebugger.cs` | 305 |
| `SelectedBodyInfo` | `class` | 26 | `YamaEngine/Physics/PhysicsDebugger.cs` | 334 |
| `PhysicsDebugger` | `class` | 83 | `YamaEngine/Physics/PhysicsDebugger.cs` | 367 |
| `IPhysicsDebugDataProvider` | `interface` | 0 | `YamaEngine/Physics/PhysicsDebugger.cs` | 2153 |
| `DebugShapeType` | `enum` | 0 | `YamaEngine/Physics/PhysicsDebugger.cs` | 2164 |
| `DebugConstraintType` | `enum` | 0 | `YamaEngine/Physics/PhysicsDebugger.cs` | 2180 |
| `BodyDebugData` | `struct` | 28 | `YamaEngine/Physics/PhysicsDebugger.cs` | 2193 |
| `ContactDebugData` | `struct` | 10 | `YamaEngine/Physics/PhysicsDebugger.cs` | 2228 |
| `ConstraintDebugData` | `struct` | 11 | `YamaEngine/Physics/PhysicsDebugger.cs` | 2243 |
| `IslandDebugData` | `struct` | 6 | `YamaEngine/Physics/PhysicsDebugger.cs` | 2259 |
| `RaycastDebugData` | `struct` | 9 | `YamaEngine/Physics/PhysicsDebugger.cs` | 2270 |
| `BroadphasePairDebugData` | `struct` | 6 | `YamaEngine/Physics/PhysicsDebugger.cs` | 2284 |
| `DebugSnapshot` | `class` | 9 | `YamaEngine/Physics/PhysicsDebugger.cs` | 2299 |
| `PhysicsDebugOverlay` | `class` | 8 | `YamaEngine/Physics/PhysicsDebugger.cs` | 2323 |
| `PhysicsDebugConsole` | `class` | 4 | `YamaEngine/Physics/PhysicsDebugger.cs` | 2371 |
| `PhysicsDemoScene` | `class` | 2 | `YamaEngine/Physics/PhysicsDemoScene.cs` | 33 |
| `PhysicsDemoSetup` | `class` | 5 | `YamaEngine/Physics/PhysicsDemoScene.cs` | 285 |
| `EnhancedBodyType` | `enum` | 0 | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 13 |
| `EnhancedColliderShape` | `enum` | 0 | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 14 |
| `PhysicsMaterialEnhanced` | `class` | 9 | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 17 |
| `EnhancedPhysicsBody` | `class` | 29 | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 34 |
| `ContactConstraintEnhanced` | `struct` | 3 | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 79 |
| `EnhancedCollisionEvent` | `struct` | 3 | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 86 |
| `RayHitEnhanced` | `struct` | 3 | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 93 |
| `DebugLine` | `struct` | 0 | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 100 |
| `PhysicsEngineEnhanced` | `class` | 19 | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 103 |
| `PhysicsFieldType` | `enum` | 0 | `YamaEngine/Physics/PhysicsField.cs` | 38 |
| `FalloffType` | `enum` | 0 | `YamaEngine/Physics/PhysicsField.cs` | 49 |
| `Falloff` | `class` | 3 | `YamaEngine/Physics/PhysicsField.cs` | 69 |
| `FieldVolumeType` | `enum` | 0 | `YamaEngine/Physics/PhysicsField.cs` | 109 |
| `PhysicsFieldVolume` | `struct` | 12 | `YamaEngine/Physics/PhysicsField.cs` | 123 |
| `IPhysicsField` | `interface` | 0 | `YamaEngine/Physics/PhysicsField.cs` | 257 |
| `ForceFieldMode` | `enum` | 0 | `YamaEngine/Physics/PhysicsField.cs` | 287 |
| `ForceField` | `class` | 12 | `YamaEngine/Physics/PhysicsField.cs` | 303 |
| `CurlNoise` | `class` | 1 | `YamaEngine/Physics/PhysicsField.cs` | 424 |
| `UniformVectorField` | `class` | 7 | `YamaEngine/Physics/PhysicsField.cs` | 537 |
| `RadialVectorField` | `class` | 8 | `YamaEngine/Physics/PhysicsField.cs` | 568 |
| `VortexField` | `class` | 8 | `YamaEngine/Physics/PhysicsField.cs` | 615 |
| `NoiseField` | `class` | 8 | `YamaEngine/Physics/PhysicsField.cs` | 673 |
| `VectorField` | `class` | 17 | `YamaEngine/Physics/PhysicsField.cs` | 724 |
| `PhysicsFieldManager` | `class` | 0 | `YamaEngine/Physics/PhysicsField.cs` | 934 |
| `VelocityApplicationMode` | `enum` | 12 | `YamaEngine/Physics/PhysicsField.cs` | 940 |
| `PhysicsFieldComponent` | `struct` | 4 | `YamaEngine/Physics/PhysicsField.cs` | 1075 |
| `PhysicsFieldUpdateSystem` | `class` | 4 | `YamaEngine/Physics/PhysicsField.cs` | 1094 |
| `PhysicsFieldSystem` | `class` | 10 | `YamaEngine/Physics/PhysicsField.cs` | 1143 |
| `JobPriority` | `enum` | 0 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 35 |
| `JobState` | `enum` | 0 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 46 |
| `JobStats` | `struct` | 12 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 63 |
| `IPhysicsJob` | `interface` | 0 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 98 |
| `IPhysicsJob` | `interface` | 0 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 111 |
| `ParallelForJob` | `struct` | 8 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 122 |
| `IntegrateIslandJob` | `class` | 16 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 150 |
| `BroadphaseJob` | `class` | 11 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 221 |
| `NarrowphaseJob` | `class` | 0 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 266 |
| `CollisionPair` | `struct` | 14 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 268 |
| `NarrowphaseResult` | `struct` | 6 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 317 |
| `ContactSolverJob` | `class` | 0 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 328 |
| `ContactConstraint` | `struct` | 29 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 330 |
| `UpdateAabbJob` | `class` | 12 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 419 |
| `IntegrateVelocityJob` | `class` | 15 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 460 |
| `IntegratePositionJob` | `class` | 11 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 500 |
| `SleepCheckJob` | `class` | 14 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 545 |
| `PhysicsWorker` | `class` | 10 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 598 |
| `PhysicsJobBatch` | `class` | 9 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 694 |
| `PhysicsJobSystem` | `class` | 24 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 796 |
| `JobNode` | `class` | 6 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1195 |
| `JobGraph` | `class` | 6 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1210 |
| `PhysicsPipeline` | `class` | 8 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1320 |
| `PipelineStats` | `struct` | 26 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1353 |
| `ScheduleStrategy` | `enum` | 0 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1603 |
| `JobScheduler` | `class` | 4 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1616 |
| `SimpleActionJob` | `class` | 4 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1728 |
| `JobSystemMonitor` | `class` | 8 | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1750 |
| `PhysicsLayers` | `class` | 4 | `YamaEngine/Physics/PhysicsLayers.cs` | 13 |
| `PhysicsMaterialCombineMode` | `enum` | 0 | `YamaEngine/Physics/PhysicsMaterial.cs` | 25 |
| `PhysicsMaterial` | `class` | 32 | `YamaEngine/Physics/PhysicsMaterial.cs` | 42 |
| `ContactMaterialParams` | `struct` | 7 | `YamaEngine/Physics/PhysicsMaterial.cs` | 376 |
| `PhysicsMaterialPresets` | `class` | 18 | `YamaEngine/Physics/PhysicsMaterial.cs` | 403 |
| `PhysicsMaterialTable` | `class` | 9 | `YamaEngine/Physics/PhysicsMaterial.cs` | 514 |
| `CcdMethod` | `enum` | 0 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 33 |
| `CcdConfig` | `class` | 15 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 52 |
| `CcdResult` | `struct` | 11 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 108 |
| `CcdEvent` | `struct` | 9 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 146 |
| `ContinuousCollisionDetector` | `class` | 22 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 166 |
| `SweepResult` | `struct` | 6 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 799 |
| `SweepTester` | `class` | 2 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 810 |
| `PhysicsLOD` | `enum` | 0 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 918 |
| `LODConfig` | `class` | 22 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 931 |
| `BodyLODInfo` | `struct` | 6 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1005 |
| `PhysicsOptimizationSystem` | `class` | 18 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1018 |
| `SpatialHash` | `class` | 12 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1183 |
| `StabilityParams` | `struct` | 12 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1346 |
| `PredictCorrectState` | `struct` | 10 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1435 |
| `CollisionPair` | `class` | 12 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1494 |
| `TuningAdvice` | `struct` | 12 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1575 |
| `SleepManager` | `class` | 23 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1679 |
| `ShapeSimplifier` | `class` | 0 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1906 |
| `SimplifyStrategy` | `enum` | 4 | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1909 |
| `ProfileSectionType` | `enum` | 0 | `YamaEngine/Physics/PhysicsProfiler.cs` | 30 |
| `ProfileEntry` | `struct` | 14 | `YamaEngine/Physics/PhysicsProfiler.cs` | 61 |
| `FrameStats` | `struct` | 15 | `YamaEngine/Physics/PhysicsProfiler.cs` | 109 |
| `CounterEntry` | `struct` | 11 | `YamaEngine/Physics/PhysicsProfiler.cs` | 129 |
| `ProfileScope` | `struct` | 2 | `YamaEngine/Physics/PhysicsProfiler.cs` | 168 |
| `PhysicsProfiler` | `class` | 33 | `YamaEngine/Physics/PhysicsProfiler.cs` | 197 |
| `PerformanceWarningType` | `enum` | 0 | `YamaEngine/Physics/PhysicsProfiler.cs` | 584 |
| `PerformanceWarning` | `struct` | 6 | `YamaEngine/Physics/PhysicsProfiler.cs` | 600 |
| `PerformanceWarningConfig` | `class` | 11 | `YamaEngine/Physics/PhysicsProfiler.cs` | 611 |
| `PerformanceWarningSystem` | `class` | 6 | `YamaEngine/Physics/PhysicsProfiler.cs` | 627 |
| `PhysicsProfilerExtensions` | `class` | 9 | `YamaEngine/Physics/PhysicsProfiler.cs` | 741 |
| `GlobalProfiler` | `class` | 7 | `YamaEngine/Physics/PhysicsProfiler.cs` | 795 |
| `HotspotAnalyzer` | `class` | 3 | `YamaEngine/Physics/PhysicsProfiler.cs` | 832 |
| `HotspotInfo` | `struct` | 7 | `YamaEngine/Physics/PhysicsProfiler.cs` | 887 |
| `PerformanceTarget` | `struct` | 11 | `YamaEngine/Physics/PhysicsProfiler.cs` | 903 |
| `PerformanceTargetChecker` | `class` | 4 | `YamaEngine/Physics/PhysicsProfiler.cs` | 940 |
| `PhysicsRenderBridge` | `class` | 7 | `YamaEngine/Physics/PhysicsRenderBridge.cs` | 23 |
| `PhysicsSerializationFormat` | `enum` | 0 | `YamaEngine/Physics/PhysicsSerialization.cs` | 30 |
| `PhysicsSerializationVersion` | `class` | 2 | `YamaEngine/Physics/PhysicsSerialization.cs` | 41 |
| `SerializationOptions` | `class` | 21 | `YamaEngine/Physics/PhysicsSerialization.cs` | 48 |
| `SerializationResult` | `struct` | 10 | `YamaEngine/Physics/PhysicsSerialization.cs` | 117 |
| `DeserializationResult` | `struct` | 11 | `YamaEngine/Physics/PhysicsSerialization.cs` | 150 |
| `PhysicsSceneData` | `class` | 11 | `YamaEngine/Physics/PhysicsSerialization.cs` | 189 |
| `SerializedShape` | `class` | 20 | `YamaEngine/Physics/PhysicsSerialization.cs` | 208 |
| `SerializedSubShape` | `class` | 3 | `YamaEngine/Physics/PhysicsSerialization.cs` | 233 |
| `SerializedHeightfield` | `class` | 8 | `YamaEngine/Physics/PhysicsSerialization.cs` | 241 |
| `SerializedMaterial` | `class` | 7 | `YamaEngine/Physics/PhysicsSerialization.cs` | 254 |
| `SerializedBody` | `class` | 25 | `YamaEngine/Physics/PhysicsSerialization.cs` | 266 |
| `SerializedConstraint` | `class` | 14 | `YamaEngine/Physics/PhysicsSerialization.cs` | 312 |
| `SerializedStats` | `class` | 10 | `YamaEngine/Physics/PhysicsSerialization.cs` | 331 |
| `SerializationConstraintType` | `enum` | 0 | `YamaEngine/Physics/PhysicsSerialization.cs` | 346 |
| `PhysicsBinaryWriter` | `class` | 27 | `YamaEngine/Physics/PhysicsSerialization.cs` | 364 |
| `PhysicsBinaryReader` | `class` | 28 | `YamaEngine/Physics/PhysicsSerialization.cs` | 528 |
| `PhysicsSerializer` | `class` | 9 | `YamaEngine/Physics/PhysicsSerialization.cs` | 687 |
| `SceneDiff` | `class` | 8 | `YamaEngine/Physics/PhysicsSerialization.cs` | 2187 |
| `IPhysicsSerializableWorld` | `interface` | 0 | `YamaEngine/Physics/PhysicsSerialization.cs` | 2207 |
| `RigidbodyType` | `enum` | 0 | `YamaEngine/Physics/PhysicsSerialization.cs` | 2230 |
| `PhysicsBodyInfo` | `class` | 25 | `YamaEngine/Physics/PhysicsSerialization.cs` | 2242 |
| `PhysicsShapeInfo` | `class` | 20 | `YamaEngine/Physics/PhysicsSerialization.cs` | 2272 |
| `PhysicsSubShapeInfo` | `class` | 3 | `YamaEngine/Physics/PhysicsSerialization.cs` | 2297 |
| `PhysicsHeightfieldInfo` | `class` | 8 | `YamaEngine/Physics/PhysicsSerialization.cs` | 2305 |
| `PhysicsMaterialInfo` | `class` | 7 | `YamaEngine/Physics/PhysicsSerialization.cs` | 2318 |
| `PhysicsConstraintInfo` | `class` | 14 | `YamaEngine/Physics/PhysicsSerialization.cs` | 2330 |
| `PhysicsSceneExporter` | `class` | 3 | `YamaEngine/Physics/PhysicsSerialization.cs` | 2353 |
| `PhysicsAutoSaver` | `class` | 7 | `YamaEngine/Physics/PhysicsSerialization.cs` | 2451 |
| `ShapeType` | `enum` | 0 | `YamaEngine/Physics/PhysicsSystem.cs` | 10 |
| `BodyType` | `enum` | 0 | `YamaEngine/Physics/PhysicsSystem.cs` | 11 |
| `CollisionChannel` | `enum` | 0 | `YamaEngine/Physics/PhysicsSystem.cs` | 12 |
| `CollisionResponse` | `enum` | 0 | `YamaEngine/Physics/PhysicsSystem.cs` | 13 |
| `ConstraintTypeKind` | `enum` | 0 | `YamaEngine/Physics/PhysicsSystem.cs` | 14 |
| `RigidBodyConfig` | `struct` | 3 | `YamaEngine/Physics/PhysicsSystem.cs` | 17 |
| `HitResult` | `struct` | 2 | `YamaEngine/Physics/PhysicsSystem.cs` | 26 |
| `ConstraintConfig` | `struct` | 5 | `YamaEngine/Physics/PhysicsSystem.cs` | 32 |
| `DynamicBVH` | `class` | 6 | `YamaEngine/Physics/PhysicsSystem.cs` | 41 |
| `CollisionUtils` | `class` | 5 | `YamaEngine/Physics/PhysicsSystem.cs` | 103 |
| `PhysicsWorldSystem` | `class` | 9 | `YamaEngine/Physics/PhysicsSystem.cs` | 160 |
| `PhysicsWorldSettings` | `class` | 11 | `YamaEngine/Physics/PhysicsWorld.cs` | 30 |
| `PhysicsWorld` | `class` | 86 | `YamaEngine/Physics/PhysicsWorld.cs` | 49 |
| `NativeVectorExtensions` | `class` | 4 | `YamaEngine/Physics/PhysicsWorld.cs` | 549 |
| `TriggerEvent` | `struct` | 3 | `YamaEngine/Physics/PhysicsWorldReal.cs` | 35 |
| `PhysicsWorldConfig` | `struct` | 7 | `YamaEngine/Physics/PhysicsWorldReal.cs` | 43 |
| `PhysicsWorldReal` | `class` | 36 | `YamaEngine/Physics/PhysicsWorldReal.cs` | 75 |
| `PhysicsWorldV2Settings` | `class` | 17 | `YamaEngine/Physics/PhysicsWorldV2.cs` | 32 |
| `BodyHandle` | `struct` | 10 | `YamaEngine/Physics/PhysicsWorldV2.cs` | 88 |
| `BodyMotionType` | `enum` | 0 | `YamaEngine/Physics/PhysicsWorldV2.cs` | 111 |
| `BodySlot` | `struct` | 30 | `YamaEngine/Physics/PhysicsWorldV2.cs` | 123 |
| `ConstraintData` | `struct` | 19 | `YamaEngine/Physics/PhysicsWorldV2.cs` | 160 |
| `PhysicsIsland` | `class` | 18 | `YamaEngine/Physics/PhysicsWorldV2.cs` | 207 |
| `ConstraintType` | `enum` | 0 | `YamaEngine/Physics/PhysicsWorldV2.cs` | 249 |
| `PhysicsWorldV2` | `class` | 1 | `YamaEngine/Physics/PhysicsWorldV2.cs` | 269 |
| `PhysicsWorldStats` | `class` | 36 | `YamaEngine/Physics/PhysicsWorldV2.cs` | 307 |
| `BodyDesc` | `struct` | 20 | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1191 |
| `RaycastResult` | `struct` | 5 | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1246 |
| `RagdollBoneType` | `enum` | 0 | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 35 |
| `RagdollJointType` | `enum` | 0 | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 70 |
| `RagdollBone` | `class` | 60 | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 103 |
| `RagdollJoint` | `class` | 34 | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 405 |
| `RagdollConfig` | `class` | 23 | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 485 |
| `RagdollContact` | `struct` | 8 | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 724 |
| `IRagdollWorldQuery` | `interface` | 0 | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 739 |
| `RagdollPhysicsSystem` | `class` | 32 | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 757 |
| `RagdollManager` | `class` | 10 | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1805 |
| `RagdollDebugDraw` | `struct` | 6 | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1929 |
| `RagdollDebugExtensions` | `class` | 2 | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1942 |
| `RagdollWound` | `struct` | 6 | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1984 |
| `RagdollWoundExtensions` | `class` | 2 | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1995 |
| `RagdollSnapshot` | `struct` | 7 | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 2040 |
| `RagdollSerializationExtensions` | `class` | 2 | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 2052 |
| `BoneColliderShape` | `enum` | 0 | `YamaEngine/Physics/RagdollSystem.cs` | 26 |
| `RagdollBoneConfig` | `class` | 14 | `YamaEngine/Physics/RagdollSystem.cs` | 45 |
| `RagdollInstance` | `class` | 13 | `YamaEngine/Physics/RagdollSystem.cs` | 101 |
| `RagdollCreator` | `class` | 1 | `YamaEngine/Physics/RagdollSystem.cs` | 198 |
| `RagdollState` | `enum` | 0 | `YamaEngine/Physics/RagdollSystem.cs` | 578 |
| `RagdollController` | `class` | 17 | `YamaEngine/Physics/RagdollSystem.cs` | 591 |
| `GroundContactDetection` | `class` | 11 | `YamaEngine/Physics/RagdollSystem.cs` | 783 |
| `Collider` | `class` | 14 | `YamaEngine/Physics/Real/Colliders.cs` | 10 |
| `AABB` | `struct` | 9 | `YamaEngine/Physics/Real/Colliders.cs` | 56 |
| `RaycastHit` | `struct` | 6 | `YamaEngine/Physics/Real/Colliders.cs` | 97 |
| `ColliderDescription` | `class` | 11 | `YamaEngine/Physics/Real/Colliders.cs` | 118 |
| `ColliderType` | `enum` | 0 | `YamaEngine/Physics/Real/Colliders.cs` | 138 |
| `MassProperties` | `struct` | 3 | `YamaEngine/Physics/Real/Colliders.cs` | 149 |
| `BoxCollider` | `class` | 5 | `YamaEngine/Physics/Real/Colliders.cs` | 159 |
| `SphereCollider` | `class` | 5 | `YamaEngine/Physics/Real/Colliders.cs` | 308 |
| `CapsuleCollider` | `class` | 6 | `YamaEngine/Physics/Real/Colliders.cs` | 389 |
| `MeshCollider` | `class` | 6 | `YamaEngine/Physics/Real/Colliders.cs` | 500 |
| `Vector3MathExtensions` | `class` | 1 | `YamaEngine/Physics/Real/CollisionDetection.cs` | 11 |
| `BroadPhase` | `class` | 11 | `YamaEngine/Physics/Real/CollisionDetection.cs` | 29 |
| `NarrowPhase` | `class` | 1 | `YamaEngine/Physics/Real/CollisionDetection.cs` | 235 |
| `Constraint` | `class` | 5 | `YamaEngine/Physics/Real/Constraints.cs` | 9 |
| `HingeConstraint` | `class` | 2 | `YamaEngine/Physics/Real/Constraints.cs` | 31 |
| `SpringConstraint` | `class` | 5 | `YamaEngine/Physics/Real/Constraints.cs` | 87 |
| `Solver` | `class` | 3 | `YamaEngine/Physics/Real/Constraints.cs` | 175 |
| `Contact` | `struct` | 18 | `YamaEngine/Physics/Real/ContactManager.cs` | 10 |
| `ContactManager` | `class` | 8 | `YamaEngine/Physics/Real/ContactManager.cs` | 39 |
| `EnhancedContact` | `struct` | 26 | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 32 |
| `EnhancedSolverSettings` | `class` | 12 | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 78 |
| `EnhancedContactSolver` | `class` | 14 | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 120 |
| `SolverStats` | `struct` | 7 | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 724 |
| `PhysicsComponent` | `class` | 33 | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 8 |
| `RealPhysicsEngineExtensions` | `class` | 1 | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 268 |
| `RealPhysicsEngine` | `class` | 22 | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 12 |
| `PhysicsSettings` | `class` | 9 | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 418 |
| `PhysicsMaterial` | `class` | 12 | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 434 |
| `Rigidbody` | `class` | 39 | `YamaEngine/Physics/Real/Rigidbody.cs` | 10 |
| `RigidbodyType` | `enum` | 0 | `YamaEngine/Physics/Real/Rigidbody.cs` | 271 |
| `RigidbodyDescription` | `class` | 13 | `YamaEngine/Physics/Real/Rigidbody.cs` | 284 |
| `QuaternionHelper` | `class` | 3 | `YamaEngine/Physics/Real/Rigidbody.cs` | 304 |
| `RealPhysicsTests` | `class` | 7 | `YamaEngine/Physics/Real/Tests.cs` | 11 |
| `ThermalExpansion` | `class` | 5 | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 11 |
| `ActiveCellSet` | `class` | 11 | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 52 |
| `RealitySchema` | `class` | 4 | `YamaEngine/Physics/Reality/RealityActiveSet.cs` | 141 |
| `ChemFormula` | `class` | 3 | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 9 |
| `ChemTerm` | `struct` | 3 | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 46 |
| `ChemEquation` | `class` | 8 | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 53 |
| `ChemReaction` | `class` | 8 | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 128 |
| `ChemReactor` | `class` | 8 | `YamaEngine/Physics/Reality/RealityChemistry.cs` | 156 |
| `ChemPhase` | `enum` | 0 | `YamaEngine/Physics/Reality/RealityCore.cs` | 10 |
| `ChemSubstance` | `class` | 17 | `YamaEngine/Physics/Reality/RealityCore.cs` | 12 |
| `ChemSubstanceTable` | `class` | 5 | `YamaEngine/Physics/Reality/RealityCore.cs` | 37 |
| `ChemUnits` | `class` | 6 | `YamaEngine/Physics/Reality/RealityCore.cs` | 108 |
| `RealityAssert` | `class` | 2 | `YamaEngine/Physics/Reality/RealityCore.cs` | 118 |
| `RealityEvent` | `struct` | 7 | `YamaEngine/Physics/Reality/RealityCore.cs` | 130 |
| `RealityRng` | `class` | 5 | `YamaEngine/Physics/Reality/RealityCore.cs` | 143 |
| `IRealityBodySink` | `interface` | 0 | `YamaEngine/Physics/Reality/RealityCore.cs` | 158 |
| `IdealGas` | `class` | 5 | `YamaEngine/Physics/Reality/RealityGas.cs` | 11 |
| `PressureVessel` | `class` | 0 | `YamaEngine/Physics/Reality/RealityGas.cs` | 35 |
| `Cell` | `class` | 11 | `YamaEngine/Physics/Reality/RealityGas.cs` | 37 |
| `ReversibleReaction` | `class` | 11 | `YamaEngine/Physics/Reality/RealityGas.cs` | 112 |
| `RealityMassLedger` | `class` | 9 | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 10 |
| `RealityScenarioResult` | `class` | 10 | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 32 |
| `RealityScenarioLibrary` | `class` | 4 | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 48 |
| `RealityStressWalk` | `class` | 0 | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 113 |
| `WalkReport` | `class` | 6 | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 115 |
| `ThermalGrid` | `class` | 28 | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 10 |
| `CombustionModel` | `class` | 7 | `YamaEngine/Physics/Reality/RealityThermodynamics.cs` | 169 |
| `SpeciesField` | `class` | 11 | `YamaEngine/Physics/Reality/RealityTransport.cs` | 10 |
| `DegradationCell` | `class` | 5 | `YamaEngine/Physics/Reality/RealityTransport.cs` | 115 |
| `MaterialDegradation` | `class` | 9 | `YamaEngine/Physics/Reality/RealityTransport.cs` | 124 |
| `ConservationReport` | `struct` | 7 | `YamaEngine/Physics/Reality/RealityWorld.cs` | 10 |
| `RealitySnapshot` | `class` | 41 | `YamaEngine/Physics/Reality/RealityWorld.cs` | 23 |
| `RealityWorld` | `class` | 31 | `YamaEngine/Physics/Reality/RealityWorld.cs` | 68 |
| `RigidBodyDynamics` | `class` | 28 | `YamaEngine/Physics/RigidBodyDynamics.cs` | 27 |
| `MassProperties` | `struct` | 7 | `YamaEngine/Physics/RigidBodyDynamics.cs` | 427 |
| `IForceGenerator` | `interface` | 0 | `YamaEngine/Physics/RigidBodyDynamics.cs` | 494 |
| `GravityForce` | `class` | 3 | `YamaEngine/Physics/RigidBodyDynamics.cs` | 501 |
| `SpringForce` | `class` | 7 | `YamaEngine/Physics/RigidBodyDynamics.cs` | 513 |
| `BodySpringForce` | `class` | 9 | `YamaEngine/Physics/RigidBodyDynamics.cs` | 559 |
| `ConstantForce` | `class` | 4 | `YamaEngine/Physics/RigidBodyDynamics.cs` | 618 |
| `DragForce` | `class` | 4 | `YamaEngine/Physics/RigidBodyDynamics.cs` | 642 |
| `ForceRegistry` | `class` | 4 | `YamaEngine/Physics/RigidBodyDynamics.cs` | 665 |
| `BodyState` | `enum` | 0 | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 28 |
| `RigidBody` | `class` | 44 | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 35 |
| `IIntegrator` | `interface` | 0 | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 306 |
| `IForceField` | `interface` | 0 | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 312 |
| `ForceComputer` | `class` | 1 | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 318 |
| `SymplecticEulerIntegrator` | `class` | 1 | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 379 |
| `VelocityVerletIntegrator` | `class` | 1 | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 440 |
| `RK4Integrator` | `class` | 1 | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 500 |
| `InertiaTensorComputer` | `class` | 6 | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 572 |
| `InertiaTransform` | `class` | 2 | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 724 |
| `SleepSettings` | `struct` | 6 | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 759 |
| `RopeNode` | `struct` | 7 | `YamaEngine/Physics/RopeSimulationSystem.cs` | 26 |
| `RopeSegment` | `struct` | 6 | `YamaEngine/Physics/RopeSimulationSystem.cs` | 38 |
| `RopeSimulationSystem` | `class` | 34 | `YamaEngine/Physics/RopeSimulationSystem.cs` | 51 |
| `ShapeId` | `struct` | 10 | `YamaEngine/Physics/ShapeDatabase.cs` | 24 |
| `ShapeDatabase` | `class` | 53 | `YamaEngine/Physics/ShapeDatabase.cs` | 43 |
| `CompoundBuilder` | `class` | 5 | `YamaEngine/Physics/ShapeDatabase.cs` | 684 |
| `ShapeExportData` | `struct` | 4 | `YamaEngine/Physics/ShapeDatabase.cs` | 725 |
| `ShapeQuery` | `class` | 12 | `YamaEngine/Physics/ShapeDatabase.cs` | 738 |
| `ShapeInstance` | `class` | 9 | `YamaEngine/Physics/ShapeDatabase.cs` | 864 |
| `ShapeContainer` | `class` | 12 | `YamaEngine/Physics/ShapeDatabase.cs` | 900 |
| `SoftBodyParticle` | `struct` | 8 | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 15 |
| `SoftBodySpringType` | `enum` | 0 | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 38 |
| `SoftBodySpring` | `struct` | 7 | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 46 |
| `SoftBodyTriangle` | `struct` | 1 | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 67 |
| `RigidColliderProxy` | `struct` | 9 | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 73 |
| `SoftBodyPhysicsSystem` | `class` | 23 | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 94 |
| `SoftParticle` | `struct` | 9 | `YamaEngine/Physics/SoftBodySystem.cs` | 28 |
| `SoftSpring` | `struct` | 7 | `YamaEngine/Physics/SoftBodySystem.cs` | 42 |
| `SpringType` | `enum` | 0 | `YamaEngine/Physics/SoftBodySystem.cs` | 63 |
| `SoftBodySystem` | `class` | 25 | `YamaEngine/Physics/SoftBodySystem.cs` | 74 |
| `SoftBodyRigidbodyCollider` | `class` | 4 | `YamaEngine/Physics/SoftBodySystem.cs` | 570 |
| `UnityCharacterSettings` | `class` | 19 | `YamaEngine/Physics/UnityCharacterController.cs` | 27 |
| `UnityCharacterState` | `struct` | 10 | `YamaEngine/Physics/UnityCharacterController.cs` | 94 |
| `UnityCharacterController` | `class` | 15 | `YamaEngine/Physics/UnityCharacterController.cs` | 136 |
| `ClothParticleEx` | `struct` | 6 | `YamaEngine/Physics/UnityClothSystem.cs` | 26 |
| `ClothConstraintType` | `enum` | 0 | `YamaEngine/Physics/UnityClothSystem.cs` | 50 |
| `ClothConstraint` | `struct` | 5 | `YamaEngine/Physics/UnityClothSystem.cs` | 61 |
| `ClothCollider` | `struct` | 8 | `YamaEngine/Physics/UnityClothSystem.cs` | 82 |
| `UnityClothSettings` | `class` | 16 | `YamaEngine/Physics/UnityClothSystem.cs` | 147 |
| `UnityClothComponent` | `struct` | 7 | `YamaEngine/Physics/UnityClothSystem.cs` | 201 |
| `UnityClothSimulator` | `class` | 14 | `YamaEngine/Physics/UnityClothSystem.cs` | 232 |
| `UnityClothSystemManager` | `class` | 7 | `YamaEngine/Physics/UnityClothSystem.cs` | 565 |
| `ColliderType` | `enum` | 0 | `YamaEngine/Physics/UnityColliderSystem.cs` | 25 |
| `ColliderComponent` | `struct` | 18 | `YamaEngine/Physics/UnityColliderSystem.cs` | 47 |
| `ColliderMaterial` | `struct` | 6 | `YamaEngine/Physics/UnityColliderSystem.cs` | 145 |
| `ColliderSystem` | `class` | 5 | `YamaEngine/Physics/UnityColliderSystem.cs` | 177 |
| `CollisionEventStage` | `enum` | 0 | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 24 |
| `CollisionEvent` | `struct` | 21 | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 37 |
| `PersistentContactManager` | `class` | 9 | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 113 |
| `CollisionEventSystem` | `class` | 14 | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 222 |
| `JointDriveMode` | `enum` | 0 | `YamaEngine/Physics/UnityJointSystem.cs` | 23 |
| `JointDrive` | `struct` | 6 | `YamaEngine/Physics/UnityJointSystem.cs` | 36 |
| `ConfigurableJointMotion` | `enum` | 0 | `YamaEngine/Physics/UnityJointSystem.cs` | 67 |
| `UnityJoint` | `class` | 13 | `YamaEngine/Physics/UnityJointSystem.cs` | 80 |
| `UnityFixedJoint` | `class` | 1 | `YamaEngine/Physics/UnityJointSystem.cs` | 165 |
| `UnityHingeJoint` | `class` | 10 | `YamaEngine/Physics/UnityJointSystem.cs` | 187 |
| `UnitySpringJoint` | `class` | 8 | `YamaEngine/Physics/UnityJointSystem.cs` | 274 |
| `UnityConfigurableJoint` | `class` | 21 | `YamaEngine/Physics/UnityJointSystem.cs` | 347 |
| `PhysicsLayer` | `enum` | 0 | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 26 |
| `PhysicsLayerMask` | `class` | 7 | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 99 |
| `PhysicsLayerCollisionMatrix` | `class` | 14 | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 148 |
| `PhysicsSceneConfig` | `struct` | 10 | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 19 |
| `PhysicsSceneHandle` | `struct` | 8 | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 66 |
| `PhysicsSceneInstance` | `class` | 12 | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 82 |
| `SceneCollisionFilter` | `class` | 4 | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 208 |
| `PhysicsSceneManager` | `class` | 12 | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 256 |
| `RaycastHitEx` | `struct` | 11 | `YamaEngine/Physics/UnityRaycastSystem.cs` | 26 |
| `QueryFilter` | `struct` | 8 | `YamaEngine/Physics/UnityRaycastSystem.cs` | 69 |
| `RaycastSystem` | `class` | 14 | `YamaEngine/Physics/UnityRaycastSystem.cs` | 114 |
| `RigidbodySleepMode` | `enum` | 0 | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 26 |
| `RigidbodyInterpolationMode` | `enum` | 0 | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 37 |
| `CCDMode` | `enum` | 0 | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 50 |
| `RigidbodyConstraints` | `enum` | 0 | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 64 |
| `RigidbodyComponent` | `class` | 34 | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 92 |
| `DifferentialType` | `enum` | 0 | `YamaEngine/Physics/VehiclePhysics.cs` | 39 |
| `GearboxMode` | `enum` | 0 | `YamaEngine/Physics/VehiclePhysics.cs` | 50 |
| `DriveLayout` | `enum` | 0 | `YamaEngine/Physics/VehiclePhysics.cs` | 59 |
| `PacejkaTireModel` | `struct` | 12 | `YamaEngine/Physics/VehiclePhysics.cs` | 76 |
| `RaycastSuspension` | `class` | 12 | `YamaEngine/Physics/VehiclePhysics.cs` | 149 |
| `WheelComponent` | `class` | 24 | `YamaEngine/Physics/VehiclePhysics.cs` | 246 |
| `EngineModel` | `class` | 10 | `YamaEngine/Physics/VehiclePhysics.cs` | 404 |
| `Transmission` | `class` | 14 | `YamaEngine/Physics/VehiclePhysics.cs` | 487 |
| `Differential` | `class` | 4 | `YamaEngine/Physics/VehiclePhysics.cs` | 571 |
| `SteeringSystem` | `class` | 9 | `YamaEngine/Physics/VehiclePhysics.cs` | 626 |
| `BrakeSystem` | `class` | 9 | `YamaEngine/Physics/VehiclePhysics.cs` | 686 |
| `VehicleAerodynamics` | `class` | 5 | `YamaEngine/Physics/VehiclePhysics.cs` | 755 |
| `IVehicleExtension` | `interface` | 0 | `YamaEngine/Physics/VehiclePhysics.cs` | 793 |
| `MotorcycleExtension` | `class` | 4 | `YamaEngine/Physics/VehiclePhysics.cs` | 803 |
| `TankExtension` | `class` | 3 | `YamaEngine/Physics/VehiclePhysics.cs` | 832 |
| `FlyingVehicleExtension` | `class` | 5 | `YamaEngine/Physics/VehiclePhysics.cs` | 855 |
| `WheeledVehicleComponent` | `class` | 24 | `YamaEngine/Physics/VehiclePhysics.cs` | 881 |
| `VehicleSimulationSystem` | `class` | 5 | `YamaEngine/Physics/VehiclePhysics.cs` | 1138 |
| `Wheel` | `struct` | 27 | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 29 |
| `SuspensionDamping` | `struct` | 2 | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 61 |
| `Engine` | `class` | 9 | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 68 |
| `Drivetrain` | `class` | 12 | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 92 |
| `VehiclePhysicsSystem` | `class` | 35 | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 136 |
| `SpanRefExtensions` | `class` | 1 | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 480 |
| `SpanRef` | `struct` | 4 | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 489 |
| `Enumerator` | `struct` | 3 | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 497 |
| `WindZoneType` | `enum` | 0 | `YamaEngine/Physics/WindFieldSystem.cs` | 30 |
| `WindFalloffMode` | `enum` | 0 | `YamaEngine/Physics/WindFieldSystem.cs` | 52 |
| `WindZone` | `class` | 24 | `YamaEngine/Physics/WindFieldSystem.cs` | 70 |
| `VortexConfig` | `struct` | 4 | `YamaEngine/Physics/WindFieldSystem.cs` | 276 |
| `WindAffectedBody` | `struct` | 15 | `YamaEngine/Physics/WindFieldSystem.cs` | 287 |
| `WindAffectedShapeType` | `enum` | 0 | `YamaEngine/Physics/WindFieldSystem.cs` | 307 |
| `GlobalWindConfig` | `struct` | 12 | `YamaEngine/Physics/WindFieldSystem.cs` | 319 |
| `WindFieldSystem` | `class` | 35 | `YamaEngine/Physics/WindFieldSystem.cs` | 352 |
| `WindVisualizationData` | `struct` | 3 | `YamaEngine/Physics/WindFieldSystem.cs` | 926 |
| `VegetationWindData` | `struct` | 5 | `YamaEngine/Physics/WindFieldSystem.cs` | 939 |
| `VegetationWindSystem` | `class` | 5 | `YamaEngine/Physics/WindFieldSystem.cs` | 949 |
| `FlagPhysics` | `class` | 6 | `YamaEngine/Physics/WindFieldSystem.cs` | 1011 |
