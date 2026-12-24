# 类型索引 · `YamaEngine.GameFramework`

> 命名空间 YamaEngine.GameFramework 下的全部类型声明，按源文件顺序排列。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 类型声明 | 78 |
| 公开/受保护成员 | 732 |
| 涉及源文件 | 20 |

---

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `SceneComponent` | `class` | 6 | `YamaEngine/EngineSubsystemScaffold.cs` | 174 |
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
