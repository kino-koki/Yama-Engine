# 深度说明 · GameFramework

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 19 |
| 类型声明 | 77 |
| 公开/受保护成员 | 726 |
| 源码行数 | 7022 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 12 |
| 平均成员/类型 | 9.43 |

---

## 结构画像

本组共 77 个类型声明，类型形态分布：`class` 54、`enum` 21、`struct` 2。
公开/受保护成员 726 个，平均每个类型 9.43 个。
命名空间分布：`YamaEngine.GameFramework` 77。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/GameFramework/SceneManagementReal.cs` | 1074 | 9 | 68 |
| `YamaEngine/GameFramework/GameObjectReal.cs` | 1013 | 7 | 79 |
| `YamaEngine/GameFramework/GameMode.cs` | 757 | 5 | 90 |
| `YamaEngine/GameFramework/PhysicsComponents.cs` | 640 | 7 | 42 |
| `YamaEngine/GameFramework/GameModeSystem.cs` | 634 | 13 | 75 |
| `YamaEngine/GameFramework/Pawn.cs` | 468 | 7 | 76 |
| `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 409 | 10 | 59 |
| `YamaEngine/GameFramework/Actor.cs` | 393 | 2 | 48 |
| `YamaEngine/GameFramework/Controller.cs` | 311 | 4 | 46 |
| `YamaEngine/GameFramework/TweenNode.cs` | 279 | 2 | 30 |
| `YamaEngine/GameFramework/GameState.cs` | 241 | 2 | 35 |
| `YamaEngine/GameFramework/ActorComponent.cs` | 147 | 1 | 20 |
| `YamaEngine/GameFramework/NodeSignal.cs` | 134 | 2 | 11 |
| `YamaEngine/GameFramework/TimerNode.cs` | 124 | 1 | 11 |
| `YamaEngine/GameFramework/PlayerStart.cs` | 112 | 1 | 16 |
| `YamaEngine/GameFramework/GameObjectPool.cs` | 108 | 1 | 8 |
| `YamaEngine/GameFramework/DeferredCallQueue.cs` | 94 | 1 | 6 |
| `YamaEngine/GameFramework/PackedScene.cs` | 60 | 1 | 6 |
| `YamaEngine/GameFramework/NodeProcessMode.cs` | 24 | 1 | 0 |

## 行数最高的十个文件

- `YamaEngine/GameFramework/SceneManagementReal.cs` — 1074 行
- `YamaEngine/GameFramework/GameObjectReal.cs` — 1013 行
- `YamaEngine/GameFramework/GameMode.cs` — 757 行
- `YamaEngine/GameFramework/PhysicsComponents.cs` — 640 行
- `YamaEngine/GameFramework/GameModeSystem.cs` — 634 行
- `YamaEngine/GameFramework/Pawn.cs` — 468 行
- `YamaEngine/GameFramework/AnimationPlayerReal.cs` — 409 行
- `YamaEngine/GameFramework/Actor.cs` — 393 行
- `YamaEngine/GameFramework/Controller.cs` — 311 行
- `YamaEngine/GameFramework/TweenNode.cs` — 279 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Numerics` | 66 |
| `System.Collections.Generic` | 62 |
| `System.Linq` | 21 |
| `YamaEngine.Core` | 18 |
| `System.IO` | 9 |
| `System.Text` | 9 |
| `YamaEngine.Rendering` | 9 |
| `System.Runtime.CompilerServices` | 7 |
| `System.Threading` | 7 |
| `YamaEngine.Physics` | 7 |
| `YamaEngine.ECS` | 2 |
| `YamaEngine.Gameplay` | 2 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/GameFramework.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `ActorLifecyclePhase` | `enum` | 0 | `YamaEngine/GameFramework/Actor.cs` | 23 |
| `Actor` | `class` | 48 | `YamaEngine/GameFramework/Actor.cs` | 37 |
| `ActorComponent` | `class` | 20 | `YamaEngine/GameFramework/ActorComponent.cs` | 20 |
| `AnimationTrackType` | `enum` | 0 | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 19 |
| `FloatKeyframe` | `class` | 4 | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 32 |
| `AnimationTrack` | `class` | 6 | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 44 |
| `VectorKeyframeReal` | `class` | 4 | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 82 |
| `QuatKeyframeReal` | `class` | 4 | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 91 |
| `VectorAnimationTrack` | `class` | 5 | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 102 |
| `RotationAnimationTrack` | `class` | 3 | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 133 |
| `AnimationResource` | `class` | 11 | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 164 |
| `AnimationPlayerReal` | `class` | 19 | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 224 |
| `ValueChangedArgs` | `class` | 3 | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 403 |
| `Controller` | `class` | 6 | `YamaEngine/GameFramework/Controller.cs` | 19 |
| `PlayerController` | `class` | 31 | `YamaEngine/GameFramework/Controller.cs` | 63 |
| `AIController` | `class` | 9 | `YamaEngine/GameFramework/Controller.cs` | 253 |
| `CameraManager` | `class` | 0 | `YamaEngine/GameFramework/Controller.cs` | 308 |
| `DeferredCallQueue` | `class` | 6 | `YamaEngine/GameFramework/DeferredCallQueue.cs` | 19 |
| `MatchState` | `enum` | 0 | `YamaEngine/GameFramework/GameMode.cs` | 23 |
| `GameResult` | `enum` | 0 | `YamaEngine/GameFramework/GameMode.cs` | 38 |
| `WaveConfig` | `class` | 6 | `YamaEngine/GameFramework/GameMode.cs` | 47 |
| `WaveManager` | `class` | 17 | `YamaEngine/GameFramework/GameMode.cs` | 69 |
| `GameMode` | `class` | 67 | `YamaEngine/GameFramework/GameMode.cs` | 177 |
| `DeathmatchType` | `enum` | 0 | `YamaEngine/GameFramework/GameModeSystem.cs` | 40 |
| `GameModeDeathmatch` | `class` | 10 | `YamaEngine/GameFramework/GameModeSystem.cs` | 51 |
| `KillFeedEntry` | `struct` | 6 | `YamaEngine/GameFramework/GameModeSystem.cs` | 183 |
| `WaveDefinition` | `class` | 5 | `YamaEngine/GameFramework/GameModeSystem.cs` | 198 |
| `EnemySpawnEntry` | `class` | 5 | `YamaEngine/GameFramework/GameModeSystem.cs` | 217 |
| `GameModeCoop` | `class` | 13 | `YamaEngine/GameFramework/GameModeSystem.cs` | 238 |
| `GamePlayState` | `enum` | 0 | `YamaEngine/GameFramework/GameModeSystem.cs` | 386 |
| `PlayerStateData` | `class` | 10 | `YamaEngine/GameFramework/GameModeSystem.cs` | 415 |
| `PlayerInputComponent` | `class` | 6 | `YamaEngine/GameFramework/GameModeSystem.cs` | 451 |
| `SpectatorMode` | `class` | 4 | `YamaEngine/GameFramework/GameModeSystem.cs` | 489 |
| `SpectatorType` | `enum` | 0 | `YamaEngine/GameFramework/GameModeSystem.cs` | 505 |
| `NetRole` | `enum` | 0 | `YamaEngine/GameFramework/GameModeSystem.cs` | 522 |
| `GameStateManager` | `class` | 16 | `YamaEngine/GameFramework/GameModeSystem.cs` | 537 |
| `GameObjectPool` | `class` | 8 | `YamaEngine/GameFramework/GameObjectPool.cs` | 18 |
| `AllowMultipleAttribute` | `class` | 0 | `YamaEngine/GameFramework/GameObjectReal.cs` | 28 |
| `ComponentReal` | `class` | 11 | `YamaEngine/GameFramework/GameObjectReal.cs` | 34 |
| `TransformDirtyFlags` | `enum` | 0 | `YamaEngine/GameFramework/GameObjectReal.cs` | 96 |
| `TransformReal` | `class` | 32 | `YamaEngine/GameFramework/GameObjectReal.cs` | 108 |
| `Space` | `enum` | 0 | `YamaEngine/GameFramework/GameObjectReal.cs` | 588 |
| `Vector3MatrixExtensions` | `class` | 2 | `YamaEngine/GameFramework/GameObjectReal.cs` | 595 |
| `GameObjectReal` | `class` | 34 | `YamaEngine/GameFramework/GameObjectReal.cs` | 616 |
| `GameStage` | `enum` | 0 | `YamaEngine/GameFramework/GameState.cs` | 20 |
| `GameState` | `class` | 35 | `YamaEngine/GameFramework/GameState.cs` | 38 |
| `NodeProcessMode` | `enum` | 0 | `YamaEngine/GameFramework/NodeProcessMode.cs` | 7 |
| `NodeSignal` | `class` | 7 | `YamaEngine/GameFramework/NodeSignal.cs` | 23 |
| `NodeSignalExtensions` | `class` | 4 | `YamaEngine/GameFramework/NodeSignal.cs` | 98 |
| `PackedScene` | `class` | 6 | `YamaEngine/GameFramework/PackedScene.cs` | 19 |
| `MovementMode` | `enum` | 0 | `YamaEngine/GameFramework/Pawn.cs` | 19 |
| `CollisionChannel` | `enum` | 0 | `YamaEngine/GameFramework/Pawn.cs` | 30 |
| `CollisionPreset` | `enum` | 0 | `YamaEngine/GameFramework/Pawn.cs` | 42 |
| `Pawn` | `class` | 49 | `YamaEngine/GameFramework/Pawn.cs` | 55 |
| `InputComponent` | `class` | 6 | `YamaEngine/GameFramework/Pawn.cs` | 337 |
| `CharacterMovementComponent` | `class` | 12 | `YamaEngine/GameFramework/Pawn.cs` | 378 |
| `PawnSensingComponent` | `class` | 9 | `YamaEngine/GameFramework/Pawn.cs` | 421 |
| `RigidbodyComponent` | `class` | 26 | `YamaEngine/GameFramework/PhysicsComponents.cs` | 28 |
| `ForceMode` | `enum` | 0 | `YamaEngine/GameFramework/PhysicsComponents.cs` | 468 |
| `ColliderComponent` | `class` | 4 | `YamaEngine/GameFramework/PhysicsComponents.cs` | 500 |
| `BoxColliderComponent` | `class` | 2 | `YamaEngine/GameFramework/PhysicsComponents.cs` | 528 |
| `SphereColliderComponent` | `class` | 2 | `YamaEngine/GameFramework/PhysicsComponents.cs` | 551 |
| `CapsuleColliderComponent` | `class` | 3 | `YamaEngine/GameFramework/PhysicsComponents.cs` | 571 |
| `MeshColliderComponent` | `class` | 5 | `YamaEngine/GameFramework/PhysicsComponents.cs` | 599 |
| `PlayerStart` | `class` | 16 | `YamaEngine/GameFramework/PlayerStart.cs` | 19 |
| `SceneLifecycleState` | `enum` | 0 | `YamaEngine/GameFramework/SceneManagementReal.cs` | 24 |
| `LoadSceneMode` | `enum` | 0 | `YamaEngine/GameFramework/SceneManagementReal.cs` | 45 |
| `SceneReal` | `class` | 22 | `YamaEngine/GameFramework/SceneManagementReal.cs` | 62 |
| `SceneManagerReal` | `class` | 14 | `YamaEngine/GameFramework/SceneManagementReal.cs` | 272 |
| `StreamingStrategy` | `enum` | 0 | `YamaEngine/GameFramework/SceneManagementReal.cs` | 725 |
| `CellState` | `enum` | 0 | `YamaEngine/GameFramework/SceneManagementReal.cs` | 736 |
| `StreamingCell` | `class` | 8 | `YamaEngine/GameFramework/SceneManagementReal.cs` | 747 |
| `Vector3Int` | `struct` | 8 | `YamaEngine/GameFramework/SceneManagementReal.cs` | 784 |
| `SceneStreamingReal` | `class` | 16 | `YamaEngine/GameFramework/SceneManagementReal.cs` | 800 |
| `TimerNode` | `class` | 11 | `YamaEngine/GameFramework/TimerNode.cs` | 25 |
| `TweenEase` | `enum` | 0 | `YamaEngine/GameFramework/TweenNode.cs` | 14 |
| `TweenNode` | `class` | 30 | `YamaEngine/GameFramework/TweenNode.cs` | 33 |
