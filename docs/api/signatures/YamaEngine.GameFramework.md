# 签名倒排索引 · `YamaEngine.GameFramework`

> 732 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 732 |
| 不同成员名 | 599 |
| 涉及类型 | 55 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Acceleration` | `CharacterMovementComponent` | `float Acceleration` | `YamaEngine/GameFramework/Pawn.cs` | 399 |
| `Action` | `TweenNode` | `Action Action` | `YamaEngine/GameFramework/TweenNode.cs` | 265 |
| `ActionBindings` | `InputComponent` | `readonly System.Collections.Generic.Dictionary<string, Action> ActionBindings` | `YamaEngine/GameFramework/Pawn.cs` | 340 |
| `ActionBindings` | `PlayerInputComponent` | `Dictionary<string, Action<float>> ActionBindings` | `YamaEngine/GameFramework/GameModeSystem.cs` | 454 |
| `ActiveScene` | `SceneManagerReal` | `SceneReal? ActiveScene` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 281 |
| `Actor` | `ActorComponent` | `T GetOwner<T>() where T : Actor` | `YamaEngine/GameFramework/ActorComponent.cs` | 36 |
| `ActorComponent` | `Actor` | `new T GetComponent<T>() where T : ActorComponent` | `YamaEngine/GameFramework/Actor.cs` | 250 |
| `ActorComponent` | `Actor` | `new T[] GetComponents<T>() where T : ActorComponent` | `YamaEngine/GameFramework/Actor.cs` | 258 |
| `ActorComponent` | `Actor` | `bool RemoveComponent<T>() where T : ActorComponent` | `YamaEngine/GameFramework/Actor.cs` | 282 |
| `ActorTags` | `Actor` | `HashSet<string> ActorTags` | `YamaEngine/GameFramework/Actor.cs` | 48 |
| `AddAnimation` | `AnimationPlayerReal` | `void AddAnimation(AnimationResource animation)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 267 |
| `AddCollider` | `RigidbodyComponent` | `void AddCollider(ColliderComponent collider)` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 107 |
| `AddComponent` | `GameObjectReal` | `void AddComponent(ComponentReal component)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 852 |
| `AddFloatTrack` | `AnimationResource` | `AnimationTrack AddFloatTrack(string property)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 180 |
| `AddForce` | `RigidbodyComponent` | `void AddForce(Vector3 force, ForceMode mode = ForceMode.Force)` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 324 |
| `AddForceAtPosition` | `RigidbodyComponent` | `void AddForceAtPosition(Vector3 force, Vector3 position, ForceMode mode = ForceMode.Force)` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 356 |
| `AddKey` | `AnimationTrack` | `void AddKey(float time, float value)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 57 |
| `AddKey` | `RotationAnimationTrack` | `void AddKey(float time, Quaternion value)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 137 |
| `AddKey` | `VectorAnimationTrack` | `void AddKey(float time, Vector3 value)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 109 |
| `AddMovementInput` | `Pawn` | `void AddMovementInput(Vector3 worldDirection, float scale = 1f)` | `YamaEngine/GameFramework/Pawn.cs` | 154 |
| `AddPlayer` | `GameState` | `void AddPlayer(PlayerController player)` | `YamaEngine/GameFramework/GameState.cs` | 134 |
| `AddRootObject` | `SceneReal` | `void AddRootObject(GameObjectReal obj)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 119 |
| `AddRotationTrack` | `AnimationResource` | `RotationAnimationTrack AddRotationTrack()` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 194 |
| `AddScore` | `GameState` | `void AddScore(string playerName, int points)` | `YamaEngine/GameFramework/GameState.cs` | 166 |
| `AddSignal` | `NodeSignalExtensions` | `static NodeSignal AddSignal(this GameObjectReal go, string name)` | `YamaEngine/GameFramework/NodeSignal.cs` | 119 |
| `AddTag` | `Actor` | `void AddTag(string tag)` | `YamaEngine/GameFramework/Actor.cs` | 184 |
| `AddToGroup` | `GameObjectReal` | `void AddToGroup(string group)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 671 |
| `AddTorque` | `RigidbodyComponent` | `void AddTorque(Vector3 torque, ForceMode mode = ForceMode.Force)` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 382 |
| `AddVectorTrack` | `AnimationResource` | `VectorAnimationTrack AddVectorTrack(AnimationTrackType type)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 187 |
| `AddWave` | `WaveManager` | `void AddWave(WaveConfig config)` | `YamaEngine/GameFramework/GameMode.cs` | 102 |
| `AirControl` | `CharacterMovementComponent` | `float AirControl` | `YamaEngine/GameFramework/Pawn.cs` | 408 |
| `AllGameObjects` | `SceneReal` | `IReadOnlyList<GameObjectReal> AllGameObjects` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 86 |
| `AllWavesCompleted` | `GameModeCoop` | `bool AllWavesCompleted` | `YamaEngine/GameFramework/GameModeSystem.cs` | 256 |
| `AllWavesCompleted` | `WaveManager` | `bool AllWavesCompleted` | `YamaEngine/GameFramework/GameMode.cs` | 84 |
| `AllowTargetSwitch` | `SpectatorMode` | `bool AllowTargetSwitch` | `YamaEngine/GameFramework/GameModeSystem.cs` | 501 |
| `AngularDrag` | `RigidbodyComponent` | `float AngularDrag` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 39 |
| `AngularVelocity` | `RigidbodyComponent` | `Vector3 AngularVelocity` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 53 |
| `AnimNodeScriptPath` | `Pawn` | `string AnimNodeScriptPath` | `YamaEngine/GameFramework/Pawn.cs` | 149 |
| `AnimationCount` | `AnimationPlayerReal` | `int AnimationCount` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 262 |
| `AnimationPlayerReal` | `AnimationPlayerReal` | `AnimationPlayerReal()` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 264 |
| `AnimationResource` | `AnimationResource` | `AnimationResource()` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 174 |
| `AnimationResource` | `AnimationResource` | `AnimationResource(string name, float length, bool loop = false)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 175 |
| `AnimationTrack` | `AnimationTrack` | `AnimationTrack(AnimationTrackType type, string property = "")` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 51 |
| `Apply` | `TweenNode` | `Action<float> Apply = _` | `YamaEngine/GameFramework/TweenNode.cs` | 228 |
| `ApplyGravity` | `Pawn` | `void ApplyGravity(float deltaTime)` | `YamaEngine/GameFramework/Pawn.cs` | 208 |
| `Armor` | `Pawn` | `float Armor` | `YamaEngine/GameFramework/Pawn.cs` | 132 |
| `Assists` | `PlayerStateData` | `int Assists` | `YamaEngine/GameFramework/GameModeSystem.cs` | 436 |
| `AttachComponent` | `Actor` | `ActorComponent AttachComponent(ActorComponent component)` | `YamaEngine/GameFramework/Actor.cs` | 231 |
| `AttachParent` | `Actor` | `Actor AttachParent` | `YamaEngine/GameFramework/Actor.cs` | 100 |
| `AttachToActor` | `Actor` | `void AttachToActor(Actor parent, string socketName = null)` | `YamaEngine/GameFramework/Actor.cs` | 192 |
| `AttachedChildren` | `Actor` | `readonly List<Actor> AttachedChildren = new List<Actor>()` | `YamaEngine/GameFramework/Actor.cs` | 103 |
| `Authority` | `GameStateManager` | `bool Authority` | `YamaEngine/GameFramework/GameModeSystem.cs` | 540 |
| `Autostart` | `TimerNode` | `bool Autostart` | `YamaEngine/GameFramework/TimerNode.cs` | 54 |
| `AvailableCount` | `GameObjectPool` | `int AvailableCount` | `YamaEngine/GameFramework/GameObjectPool.cs` | 26 |
| `Awake` | `ComponentReal` | `virtual void Awake()` | `YamaEngine/GameFramework/GameObjectReal.cs` | 54 |
| `Awake` | `RigidbodyComponent` | `override void Awake()` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 83 |
| `AxisBindings` | `InputComponent` | `readonly System.Collections.Generic.Dictionary<string, Action<float>> AxisBindings` | `YamaEngine/GameFramework/Pawn.cs` | 344 |
| `AxisBindings` | `PlayerInputComponent` | `Dictionary<string, Action<Vector2>> AxisBindings` | `YamaEngine/GameFramework/GameModeSystem.cs` | 457 |
| `BehaviorTreePath` | `AIController` | `string BehaviorTreePath` | `YamaEngine/GameFramework/Controller.cs` | 256 |
| `BindAction` | `InputComponent` | `void BindAction(string actionName, Action callback)` | `YamaEngine/GameFramework/Pawn.cs` | 348 |
| `BindAction` | `PlayerInputComponent` | `void BindAction(string actionName, Action<float> callback)` | `YamaEngine/GameFramework/GameModeSystem.cs` | 460 |
| `BindAxis` | `InputComponent` | `void BindAxis(string axisName, Action<float> callback)` | `YamaEngine/GameFramework/Pawn.cs` | 354 |
| `BindAxis` | `PlayerInputComponent` | `void BindAxis(string axisName, Action<Vector2> callback)` | `YamaEngine/GameFramework/GameModeSystem.cs` | 466 |
| `BlockInput` | `PlayerController` | `bool BlockInput` | `YamaEngine/GameFramework/Controller.cs` | 68 |
| `BodyIndex` | `RigidbodyComponent` | `int BodyIndex` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 71 |
| `Bounds` | `StreamingCell` | `BoundingBox Bounds` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 753 |
| `BroadcastToClients` | `GameStateManager` | `virtual void BroadcastToClients(string rpcName, object[] args)` | `YamaEngine/GameFramework/GameModeSystem.cs` | 618 |
| `BuildIndex` | `SceneReal` | `int BuildIndex` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 71 |
| `CallClientRPC` | `GameStateManager` | `void CallClientRPC(string name, params object[] args)` | `YamaEngine/GameFramework/GameModeSystem.cs` | 597 |
| `CallDeferred` | `DeferredCallQueue` | `static void CallDeferred(Action action)` | `YamaEngine/GameFramework/DeferredCallQueue.cs` | 35 |
| `CallServerRPC` | `GameStateManager` | `void CallServerRPC(string name, params object[] args)` | `YamaEngine/GameFramework/GameModeSystem.cs` | 581 |
| `Callback` | `TweenNode` | `static TweenStep Callback(Action callback, float waitDuration)` | `YamaEngine/GameFramework/TweenNode.cs` | 258 |
| `CameraManager` | `PlayerController` | `CameraManager CameraManager` | `YamaEngine/GameFramework/Controller.cs` | 108 |
| `CanHear` | `PawnSensingComponent` | `bool CanHear(Vector3 noiseLocation, out float distance)` | `YamaEngine/GameFramework/Pawn.cs` | 454 |
| `CanSee` | `PawnSensingComponent` | `bool CanSee(Actor target)` | `YamaEngine/GameFramework/Pawn.cs` | 439 |
| `CapsuleHalfHeight` | `Pawn` | `float CapsuleHalfHeight` | `YamaEngine/GameFramework/Pawn.cs` | 115 |
| `CapsuleRadius` | `Pawn` | `float CapsuleRadius` | `YamaEngine/GameFramework/Pawn.cs` | 112 |
| `CellLoaded` | `SceneStreamingReal` | `event Action<StreamingCell>? CellLoaded` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 835 |
| `CellSize` | `SceneStreamingReal` | `float CellSize` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 803 |
| `CellUnloaded` | `SceneStreamingReal` | `event Action<StreamingCell>? CellUnloaded` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 836 |
| `Cells` | `SceneStreamingReal` | `IReadOnlyDictionary<Vector3Int, StreamingCell> Cells` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 818 |
| `Center` | `ColliderComponent` | `Vector3 Center` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 505 |
| `CharacterClassTag` | `PlayerStart` | `string CharacterClassTag` | `YamaEngine/GameFramework/PlayerStart.cs` | 27 |
| `CheckGameRules` | `GameMode` | `virtual void CheckGameRules()` | `YamaEngine/GameFramework/GameMode.cs` | 667 |
| `CheckWinCondition` | `GameMode` | `virtual int CheckWinCondition()` | `YamaEngine/GameFramework/GameMode.cs` | 745 |
| `CheckWinCondition` | `GameModeDeathmatch` | `override int CheckWinCondition()` | `YamaEngine/GameFramework/GameModeSystem.cs` | 152 |
| `ChildCount` | `GameObjectReal` | `int ChildCount` | `YamaEngine/GameFramework/GameObjectReal.cs` | 705 |
| `ChildCount` | `PackedScene` | `int ChildCount` | `YamaEngine/GameFramework/PackedScene.cs` | 27 |
| `ChildCount` | `TransformReal` | `int ChildCount` | `YamaEngine/GameFramework/GameObjectReal.cs` | 286 |
| `Children` | `GameObjectReal` | `IReadOnlyList<GameObjectReal> Children` | `YamaEngine/GameFramework/GameObjectReal.cs` | 690 |
| `Children` | `TransformReal` | `IReadOnlyList<TransformReal> Children` | `YamaEngine/GameFramework/GameObjectReal.cs` | 283 |
| `ChoosePlayerStart` | `GameMode` | `virtual PlayerStart? ChoosePlayerStart(PlayerController controller)` | `YamaEngine/GameFramework/GameMode.cs` | 617 |
| `Claim` | `PlayerStart` | `void Claim(string playerId, Actor actor)` | `YamaEngine/GameFramework/PlayerStart.cs` | 68 |
| `Clear` | `DeferredCallQueue` | `static void Clear()` | `YamaEngine/GameFramework/DeferredCallQueue.cs` | 87 |
| `ClearAvailable` | `GameObjectPool` | `int ClearAvailable()` | `YamaEngine/GameFramework/GameObjectPool.cs` | 101 |
| `ClearSignals` | `NodeSignalExtensions` | `static void ClearSignals(this GameObjectReal go)` | `YamaEngine/GameFramework/NodeSignal.cs` | 131 |
| `ClientRPCs` | `GameStateManager` | `Dictionary<string, Action<object[]>> ClientRPCs` | `YamaEngine/GameFramework/GameModeSystem.cs` | 550 |
| `Colliders` | `RigidbodyComponent` | `List<ColliderComponent> Colliders` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 77 |
| `CollisionEnabled` | `Pawn` | `bool CollisionEnabled` | `YamaEngine/GameFramework/Pawn.cs` | 121 |
| `CollisionPreset` | `Pawn` | `CollisionPreset CollisionPreset` | `YamaEngine/GameFramework/Pawn.cs` | 118 |
| `CompletedCycles` | `TweenNode` | `int CompletedCycles` | `YamaEngine/GameFramework/TweenNode.cs` | 54 |
| `CompletionBonus` | `WaveDefinition` | `int CompletionBonus` | `YamaEngine/GameFramework/GameModeSystem.cs` | 213 |
| `ComponentCount` | `PackedScene` | `int ComponentCount` | `YamaEngine/GameFramework/PackedScene.cs` | 30 |
| `ComponentReal` | `GameObjectReal` | `T GetComponent<T>() where T : ComponentReal` | `YamaEngine/GameFramework/GameObjectReal.cs` | 862 |
| `ComponentReal` | `GameObjectReal` | `List<T> GetComponents<T>() where T : ComponentReal` | `YamaEngine/GameFramework/GameObjectReal.cs` | 875 |
| `ComponentReal` | `GameObjectReal` | `bool TryGetComponent<T>(out T component) where T : ComponentReal` | `YamaEngine/GameFramework/GameObjectReal.cs` | 889 |
| `ComponentReal` | `GameObjectReal` | `bool RemoveComponent<T>() where T : ComponentReal` | `YamaEngine/GameFramework/GameObjectReal.cs` | 898 |
| `ComponentReal` | `GameObjectReal` | `bool HasComponent<T>() where T : ComponentReal` | `YamaEngine/GameFramework/GameObjectReal.cs` | 917 |
| `ComponentReal` | `SceneReal` | `List<GameObjectReal> FindObjectsOfType<T>() where T : ComponentReal` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 176 |
| `ComponentReal` | `SceneReal` | `List<T> FindComponentsOfType<T>() where T : ComponentReal` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 188 |
| `Components` | `Actor` | `new IReadOnlyList<ActorComponent> Components` | `YamaEngine/GameFramework/Actor.cs` | 119 |
| `Components` | `GameObjectReal` | `IReadOnlyList<ComponentReal> Components` | `YamaEngine/GameFramework/GameObjectReal.cs` | 662 |
| `Connect` | `NodeSignal` | `int Connect(Action<object?> handler, bool oneShot = false)` | `YamaEngine/GameFramework/NodeSignal.cs` | 48 |
| `ConnectedPlayers` | `GameMode` | `List<PlayerController> ConnectedPlayers` | `YamaEngine/GameFramework/GameMode.cs` | 283 |
| `ConnectionCount` | `NodeSignal` | `int ConnectionCount` | `YamaEngine/GameFramework/NodeSignal.cs` | 35 |
| `ConsumeMovementInput` | `Pawn` | `Vector3 ConsumeMovementInput()` | `YamaEngine/GameFramework/Pawn.cs` | 162 |
| `ControlPitch` | `PlayerController` | `float ControlPitch` | `YamaEngine/GameFramework/Controller.cs` | 116 |
| `ControlYaw` | `PlayerController` | `float ControlYaw` | `YamaEngine/GameFramework/Controller.cs` | 113 |
| `Convex` | `MeshColliderComponent` | `bool Convex` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 621 |
| `Count` | `EnemySpawnEntry` | `int Count` | `YamaEngine/GameFramework/GameModeSystem.cs` | 223 |
| `CountNodesInGroup` | `SceneReal` | `int CountNodesInGroup(string group)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 217 |
| `CreateShape` | `BoxColliderComponent` | `override Shape CreateShape()` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 539 |
| `CreateShape` | `CapsuleColliderComponent` | `override Shape CreateShape()` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 586 |
| `CreateShape` | `ColliderComponent` | `abstract Shape CreateShape()` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 522 |
| `CreateShape` | `MeshColliderComponent` | `override Shape CreateShape()` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 626 |
| `CreateShape` | `SphereColliderComponent` | `override Shape CreateShape()` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 561 |
| `CurrentAnimation` | `AnimationPlayerReal` | `string CurrentAnimation` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 237 |
| `CurrentController` | `Pawn` | `Controller CurrentController` | `YamaEngine/GameFramework/Pawn.cs` | 60 |
| `CurrentLength` | `AnimationPlayerReal` | `float CurrentLength` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 249 |
| `CurrentMatchState` | `GameMode` | `MatchState CurrentMatchState` | `YamaEngine/GameFramework/GameMode.cs` | 210 |
| `CurrentMovementMode` | `Pawn` | `MovementMode CurrentMovementMode` | `YamaEngine/GameFramework/Pawn.cs` | 71 |
| `CurrentPatrolIndex` | `AIController` | `int CurrentPatrolIndex` | `YamaEngine/GameFramework/Controller.cs` | 268 |
| `CurrentPosition` | `AnimationPlayerReal` | `float CurrentPosition` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 246 |
| `CurrentStage` | `GameState` | `GameStage CurrentStage` | `YamaEngine/GameFramework/GameState.cs` | 43 |
| `CurrentStepIndex` | `TweenNode` | `int CurrentStepIndex` | `YamaEngine/GameFramework/TweenNode.cs` | 57 |
| `CurrentTarget` | `AIController` | `Actor CurrentTarget` | `YamaEngine/GameFramework/Controller.cs` | 262 |
| `CurrentWave` | `GameModeCoop` | `int CurrentWave` | `YamaEngine/GameFramework/GameModeSystem.cs` | 244 |
| `CurrentWaveIndex` | `WaveManager` | `int CurrentWaveIndex` | `YamaEngine/GameFramework/GameMode.cs` | 75 |
| `CurrentWaveNumber` | `WaveManager` | `int CurrentWaveNumber` | `YamaEngine/GameFramework/GameMode.cs` | 157 |
| `CustomStats` | `GameState` | `readonly Dictionary<string, string> CustomStats = new Dictionary<string, string>()` | `YamaEngine/GameFramework/GameState.cs` | 88 |
| `DMType` | `GameModeDeathmatch` | `DeathmatchType DMType` | `YamaEngine/GameFramework/GameModeSystem.cs` | 54 |
| `Deaths` | `PlayerStateData` | `int Deaths` | `YamaEngine/GameFramework/GameModeSystem.cs` | 433 |
| `Deceleration` | `CharacterMovementComponent` | `float Deceleration` | `YamaEngine/GameFramework/Pawn.cs` | 402 |
| `DeclareDefeat` | `GameMode` | `virtual void DeclareDefeat(string message = "Defeat!")` | `YamaEngine/GameFramework/GameMode.cs` | 703 |
| `DeclareVictory` | `GameMode` | `virtual void DeclareVictory(string message = "Victory!")` | `YamaEngine/GameFramework/GameMode.cs` | 693 |
| `DefaultAIControllerType` | `GameMode` | `Type? DefaultAIControllerType` | `YamaEngine/GameFramework/GameMode.cs` | 202 |
| `DefaultGameStateType` | `GameMode` | `Type DefaultGameStateType` | `YamaEngine/GameFramework/GameMode.cs` | 193 |
| `DefaultHUDType` | `GameMode` | `Type? DefaultHUDType` | `YamaEngine/GameFramework/GameMode.cs` | 196 |
| `DefaultPawnFactory` | `GameMode` | `Func<Pawn>? DefaultPawnFactory` | `YamaEngine/GameFramework/GameMode.cs` | 205 |
| `DefaultPawnType` | `GameMode` | `Type DefaultPawnType` | `YamaEngine/GameFramework/GameMode.cs` | 187 |
| `DefaultPlayerControllerType` | `GameMode` | `Type DefaultPlayerControllerType` | `YamaEngine/GameFramework/GameMode.cs` | 190 |
| `DefaultPlayerStateType` | `GameMode` | `Type? DefaultPlayerStateType` | `YamaEngine/GameFramework/GameMode.cs` | 199 |
| `Delay` | `TweenNode` | `float Delay` | `YamaEngine/GameFramework/TweenNode.cs` | 266 |
| `DelayAfterWave` | `WaveConfig` | `float DelayAfterWave` | `YamaEngine/GameFramework/GameMode.cs` | 62 |
| `DelayBeforeWave` | `WaveConfig` | `float DelayBeforeWave` | `YamaEngine/GameFramework/GameMode.cs` | 59 |
| `Description` | `GameMode` | `string Description` | `YamaEngine/GameFramework/GameMode.cs` | 268 |
| `Description` | `WaveDefinition` | `string Description` | `YamaEngine/GameFramework/GameModeSystem.cs` | 210 |
| `DetachFromActor` | `Actor` | `void DetachFromActor()` | `YamaEngine/GameFramework/Actor.cs` | 206 |
| `Die` | `Pawn` | `virtual void Die(Actor instigator = null)` | `YamaEngine/GameFramework/Pawn.cs` | 297 |
| `DifficultyLevel` | `EnemySpawnEntry` | `int DifficultyLevel` | `YamaEngine/GameFramework/GameModeSystem.cs` | 232 |
| `Disconnect` | `NodeSignal` | `bool Disconnect(int connectionId)` | `YamaEngine/GameFramework/NodeSignal.cs` | 57 |
| `DisconnectAll` | `NodeSignal` | `void DisconnectAll()` | `YamaEngine/GameFramework/NodeSignal.cs` | 71 |
| `DistanceToViewer` | `StreamingCell` | `float DistanceToViewer` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 765 |
| `Drag` | `RigidbodyComponent` | `float Drag` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 38 |
| `Duration` | `TweenNode` | `float Duration` | `YamaEngine/GameFramework/TweenNode.cs` | 226 |
| `Ease` | `TweenNode` | `TweenEase Ease` | `YamaEngine/GameFramework/TweenNode.cs` | 227 |
| `ElapsedTime` | `GameMode` | `float ElapsedTime` | `YamaEngine/GameFramework/GameMode.cs` | 280 |
| `ElapsedTime` | `GameState` | `float ElapsedTime` | `YamaEngine/GameFramework/GameState.cs` | 68 |
| `Emit` | `NodeSignal` | `void Emit(object? arg = null)` | `YamaEngine/GameFramework/NodeSignal.cs` | 77 |
| `EnablePhysicsCollision` | `CharacterMovementComponent` | `bool EnablePhysicsCollision` | `YamaEngine/GameFramework/Pawn.cs` | 411 |
| `Enabled` | `ComponentReal` | `bool Enabled` | `YamaEngine/GameFramework/GameObjectReal.cs` | 40 |
| `EndMatch` | `GameMode` | `virtual void EndMatch(string reason = "")` | `YamaEngine/GameFramework/GameMode.cs` | 421 |
| `Enemies` | `WaveDefinition` | `List<EnemySpawnEntry> Enemies` | `YamaEngine/GameFramework/GameModeSystem.cs` | 204 |
| `EnemyCount` | `WaveConfig` | `int EnemyCount` | `YamaEngine/GameFramework/GameMode.cs` | 53 |
| `EnemyType` | `EnemySpawnEntry` | `string EnemyType` | `YamaEngine/GameFramework/GameModeSystem.cs` | 220 |
| `EnemyTypes` | `WaveConfig` | `List<string> EnemyTypes` | `YamaEngine/GameFramework/GameMode.cs` | 56 |
| `Enter` | `TweenNode` | `void Enter()` | `YamaEngine/GameFramework/TweenNode.cs` | 241 |
| `Equals` | `Vector3Int` | `bool Equals(Vector3Int other)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 788 |
| `Equals` | `Vector3Int` | `override bool Equals(object? obj)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 789 |
| `Faces` | `MeshColliderComponent` | `int[][]? Faces` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 615 |
| `Find` | `GameObjectReal` | `GameObjectReal Find(string name)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 798 |
| `Find` | `TransformReal` | `TransformReal Find(string name)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 556 |
| `FindGameObject` | `SceneReal` | `GameObjectReal? FindGameObject(string name)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 136 |
| `FindGameObjectsInLayer` | `SceneReal` | `List<GameObjectReal> FindGameObjectsInLayer(int layer)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 160 |
| `FindGameObjectsWithTag` | `SceneReal` | `List<GameObjectReal> FindGameObjectsWithTag(string tag)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 148 |
| `FindPlayer` | `GameState` | `PlayerController FindPlayer(string playerName)` | `YamaEngine/GameFramework/GameState.cs` | 158 |
| `FinishedCount` | `AnimationPlayerReal` | `int FinishedCount` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 259 |
| `Fired` | `TweenNode` | `bool Fired` | `YamaEngine/GameFramework/TweenNode.cs` | 267 |
| `Float` | `TweenNode` | `static TweenStep Float(Action<float> setter, float from, float to, float dur, TweenEase ease)` | `YamaEngine/GameFramework/TweenNode.cs` | 255 |
| `FloatKeyframe` | `FloatKeyframe` | `FloatKeyframe()` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 36 |
| `FloatKeyframe` | `FloatKeyframe` | `FloatKeyframe(float time, float value)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 37 |
| `FloatTracks` | `AnimationResource` | `List<AnimationTrack> FloatTracks` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 170 |
| `Flush` | `DeferredCallQueue` | `static void Flush()` | `YamaEngine/GameFramework/DeferredCallQueue.cs` | 56 |
| `FlySpeed` | `Pawn` | `float FlySpeed` | `YamaEngine/GameFramework/Pawn.cs` | 80 |
| `Forward` | `TransformReal` | `Vector3 Forward` | `YamaEngine/GameFramework/GameObjectReal.cs` | 250 |
| `FreeCameraSpeed` | `SpectatorMode` | `float FreeCameraSpeed` | `YamaEngine/GameFramework/GameModeSystem.cs` | 498 |
| `GameModeCoop` | `GameModeCoop` | `GameModeCoop()` | `YamaEngine/GameFramework/GameModeSystem.cs` | 270 |
| `GameModeDeathmatch` | `GameModeDeathmatch` | `GameModeDeathmatch(DeathmatchType type)` | `YamaEngine/GameFramework/GameModeSystem.cs` | 74 |
| `GameObject` | `ComponentReal` | `GameObjectReal GameObject` | `YamaEngine/GameFramework/GameObjectReal.cs` | 37 |
| `GameObject` | `TransformReal` | `GameObjectReal GameObject` | `YamaEngine/GameFramework/GameObjectReal.cs` | 127 |
| `GameObjectCount` | `SceneReal` | `int GameObjectCount` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 97 |
| `GameObjectPool` | `GameObjectPool` | `GameObjectPool(GameObjectReal prototype, int initialCapacity = 0, int maxSize = 0)` | `YamaEngine/GameFramework/GameObjectPool.cs` | 43 |
| `GameObjectReal` | `GameObjectReal` | `GameObjectReal(string name = "GameObject")` | `YamaEngine/GameFramework/GameObjectReal.cs` | 767 |
| `GameState` | `GameMode` | `GameState? GameState` | `YamaEngine/GameFramework/GameMode.cs` | 251 |
| `GameTimer` | `GameMode` | `float GameTimer` | `YamaEngine/GameFramework/GameMode.cs` | 233 |
| `Get` | `GameObjectPool` | `GameObjectReal Get()` | `YamaEngine/GameFramework/GameObjectPool.cs` | 62 |
| `GetActiveScene` | `SceneManagerReal` | `SceneReal? GetActiveScene()` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 451 |
| `GetActorLocation` | `Actor` | `Vector3 GetActorLocation()` | `YamaEngine/GameFramework/Actor.cs` | 149 |
| `GetAnimation` | `AnimationPlayerReal` | `AnimationResource GetAnimation(string name)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 277 |
| `GetChild` | `GameObjectReal` | `GameObjectReal GetChild(int index)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 790 |
| `GetChild` | `TransformReal` | `TransformReal GetChild(int index)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 548 |
| `GetCurrentSpeed` | `Pawn` | `float GetCurrentSpeed()` | `YamaEngine/GameFramework/Pawn.cs` | 196 |
| `GetCurrentWave` | `WaveManager` | `WaveConfig? GetCurrentWave()` | `YamaEngine/GameFramework/GameMode.cs` | 147 |
| `GetForward` | `Actor` | `Vector3 GetForward()` | `YamaEngine/GameFramework/Actor.cs` | 140 |
| `GetHashCode` | `Vector3Int` | `override int GetHashCode()` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 790 |
| `GetNodesInGroup` | `SceneReal` | `List<GameObjectReal> GetNodesInGroup(string group)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 204 |
| `GetPlayer` | `GameState` | `PlayerController GetPlayer(int index)` | `YamaEngine/GameFramework/GameState.cs` | 151 |
| `GetPlayerScore` | `GameState` | `int GetPlayerScore(string playerName)` | `YamaEngine/GameFramework/GameState.cs` | 184 |
| `GetRight` | `Actor` | `Vector3 GetRight()` | `YamaEngine/GameFramework/Actor.cs` | 143 |
| `GetSceneAt` | `SceneManagerReal` | `SceneReal? GetSceneAt(int index)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 457 |
| `GetSceneByBuildIndex` | `SceneManagerReal` | `SceneReal? GetSceneByBuildIndex(int buildIndex)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 472 |
| `GetSceneByName` | `SceneManagerReal` | `SceneReal? GetSceneByName(string name)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 465 |
| `GetSiblingIndex` | `GameObjectReal` | `int GetSiblingIndex()` | `YamaEngine/GameFramework/GameObjectReal.cs` | 805 |
| `GetSiblingIndex` | `TransformReal` | `int GetSiblingIndex()` | `YamaEngine/GameFramework/GameObjectReal.cs` | 569 |
| `GetSignal` | `NodeSignalExtensions` | `static NodeSignal GetSignal(this GameObjectReal go, string name)` | `YamaEngine/GameFramework/NodeSignal.cs` | 104 |
| `GetSpawnLocation` | `PlayerStart` | `Vector3 GetSpawnLocation()` | `YamaEngine/GameFramework/PlayerStart.cs` | 60 |
| `GetSpawnRotation` | `PlayerStart` | `Quaternion GetSpawnRotation()` | `YamaEngine/GameFramework/PlayerStart.cs` | 63 |
| `GetSpawnTransform` | `PlayerStart` | `Matrix4x4 GetSpawnTransform()` | `YamaEngine/GameFramework/PlayerStart.cs` | 54 |
| `GetStat` | `GameState` | `string GetStat(string key)` | `YamaEngine/GameFramework/GameState.cs` | 207 |
| `GetTopScorer` | `GameState` | `KeyValuePair<string, int> GetTopScorer()` | `YamaEngine/GameFramework/GameState.cs` | 190 |
| `GetUp` | `Actor` | `Vector3 GetUp()` | `YamaEngine/GameFramework/Actor.cs` | 146 |
| `GetViewTarget` | `PlayerController` | `Actor GetViewTarget()` | `YamaEngine/GameFramework/Controller.cs` | 216 |
| `GetWorldLocation` | `ActorComponent` | `Vector3 GetWorldLocation()` | `YamaEngine/GameFramework/ActorComponent.cs` | 135 |
| `GetWorldMatrix` | `Actor` | `new Matrix4x4 GetWorldMatrix()` | `YamaEngine/GameFramework/Actor.cs` | 132 |
| `GetWorldRotation` | `ActorComponent` | `Quaternion GetWorldRotation()` | `YamaEngine/GameFramework/ActorComponent.cs` | 138 |
| `GetWorldScale` | `ActorComponent` | `Vector3 GetWorldScale()` | `YamaEngine/GameFramework/ActorComponent.cs` | 141 |
| `GravityScale` | `CharacterMovementComponent` | `float GravityScale` | `YamaEngine/GameFramework/Pawn.cs` | 396 |
| `GravityScale` | `Pawn` | `float GravityScale` | `YamaEngine/GameFramework/Pawn.cs` | 89 |
| `GridPosition` | `StreamingCell` | `Vector3Int GridPosition` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 750 |
| `GroundFriction` | `CharacterMovementComponent` | `float GroundFriction` | `YamaEngine/GameFramework/Pawn.cs` | 405 |
| `Groups` | `GameObjectReal` | `IReadOnlyCollection<string> Groups` | `YamaEngine/GameFramework/GameObjectReal.cs` | 684 |
| `HUD` | `GameMode` | `Actor? HUD` | `YamaEngine/GameFramework/GameMode.cs` | 260 |
| `HasAnimation` | `AnimationPlayerReal` | `bool HasAnimation(string name)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 274 |
| `HasBeenInitialized` | `ActorComponent` | `bool HasBeenInitialized` | `YamaEngine/GameFramework/ActorComponent.cs` | 62 |
| `HasBegunPlay` | `Actor` | `bool HasBegunPlay` | `YamaEngine/GameFramework/Actor.cs` | 86 |
| `HasBegunPlay` | `ActorComponent` | `bool HasBegunPlay` | `YamaEngine/GameFramework/ActorComponent.cs` | 65 |
| `HasPawn` | `Controller` | `bool HasPawn` | `YamaEngine/GameFramework/Controller.cs` | 27 |
| `HasSignal` | `NodeSignalExtensions` | `static bool HasSignal(this GameObjectReal go, string name)` | `YamaEngine/GameFramework/NodeSignal.cs` | 123 |
| `HasTag` | `Actor` | `bool HasTag(string tag)` | `YamaEngine/GameFramework/Actor.cs` | 181 |
| `Heal` | `Pawn` | `virtual float Heal(float amount)` | `YamaEngine/GameFramework/Pawn.cs` | 286 |
| `Health` | `Pawn` | `float Health` | `YamaEngine/GameFramework/Pawn.cs` | 126 |
| `Health` | `PlayerStateData` | `int Health` | `YamaEngine/GameFramework/GameModeSystem.cs` | 439 |
| `HearingRadius` | `PawnSensingComponent` | `float HearingRadius` | `YamaEngine/GameFramework/Pawn.cs` | 430 |
| `Height` | `CapsuleColliderComponent` | `float Height` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 581 |
| `Id` | `Actor` | `new Guid Id` | `YamaEngine/GameFramework/Actor.cs` | 42 |
| `Id` | `ActorComponent` | `Guid Id` | `YamaEngine/GameFramework/ActorComponent.cs` | 25 |
| `Id` | `GameObjectReal` | `long Id` | `YamaEngine/GameFramework/GameObjectReal.cs` | 622 |
| `InitGame` | `GameMode` | `virtual void InitGame()` | `YamaEngine/GameFramework/GameMode.cs` | 376 |
| `InputComponent` | `PlayerController` | `InputComponent InputComponent` | `YamaEngine/GameFramework/Controller.cs` | 71 |
| `Instance` | `GameMode` | `static GameMode? Instance` | `YamaEngine/GameFramework/GameMode.cs` | 182 |
| `Instantiate` | `GameObjectReal` | `GameObjectReal Instantiate()` | `YamaEngine/GameFramework/GameObjectReal.cs` | 718 |
| `Instantiate` | `PackedScene` | `GameObjectReal Instantiate()` | `YamaEngine/GameFramework/PackedScene.cs` | 45 |
| `InstantiateMultiple` | `PackedScene` | `List<GameObjectReal> InstantiateMultiple(int count)` | `YamaEngine/GameFramework/PackedScene.cs` | 51 |
| `InverseTransformDirection` | `TransformReal` | `Vector3 InverseTransformDirection(Vector3 worldDirection)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 408 |
| `InverseTransformPoint` | `TransformReal` | `Vector3 InverseTransformPoint(Vector3 worldPoint)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 400 |
| `IsAIControlled` | `Pawn` | `bool IsAIControlled` | `YamaEngine/GameFramework/Pawn.cs` | 66 |
| `IsActive` | `ActorComponent` | `bool IsActive` | `YamaEngine/GameFramework/ActorComponent.cs` | 41 |
| `IsActive` | `GameObjectReal` | `bool IsActive` | `YamaEngine/GameFramework/GameObjectReal.cs` | 634 |
| `IsActive` | `SceneReal` | `bool IsActive` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 77 |
| `IsAlive` | `PlayerController` | `bool IsAlive` | `YamaEngine/GameFramework/Controller.cs` | 94 |
| `IsCellLoaded` | `SceneStreamingReal` | `bool IsCellLoaded(Vector3 worldPosition)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 972 |
| `IsChildOf` | `TransformReal` | `bool IsChildOf(TransformReal parent)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 536 |
| `IsClient` | `GameState` | `bool IsClient` | `YamaEngine/GameFramework/GameState.cs` | 96 |
| `IsDead` | `Pawn` | `bool IsDead` | `YamaEngine/GameFramework/Pawn.cs` | 135 |
| `IsEnabled` | `PlayerStart` | `bool IsEnabled` | `YamaEngine/GameFramework/PlayerStart.cs` | 46 |
| `IsFinished` | `TweenNode` | `bool IsFinished` | `YamaEngine/GameFramework/TweenNode.cs` | 48 |
| `IsFlushing` | `DeferredCallQueue` | `static bool IsFlushing` | `YamaEngine/GameFramework/DeferredCallQueue.cs` | 29 |
| `IsGameActive` | `GameState` | `bool IsGameActive` | `YamaEngine/GameFramework/GameState.cs` | 129 |
| `IsGrounded` | `Pawn` | `bool IsGrounded` | `YamaEngine/GameFramework/Pawn.cs` | 104 |
| `IsInGroup` | `GameObjectReal` | `bool IsInGroup(string group)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 681 |
| `IsInStage` | `GameState` | `bool IsInStage(GameStage stage)` | `YamaEngine/GameFramework/GameState.cs` | 126 |
| `IsInitialized` | `ComponentReal` | `bool IsInitialized` | `YamaEngine/GameFramework/GameObjectReal.cs` | 46 |
| `IsInitialized` | `GameObjectReal` | `bool IsInitialized` | `YamaEngine/GameFramework/GameObjectReal.cs` | 708 |
| `IsInvincible` | `Pawn` | `bool IsInvincible` | `YamaEngine/GameFramework/Pawn.cs` | 138 |
| `IsJumping` | `Pawn` | `bool IsJumping` | `YamaEngine/GameFramework/Pawn.cs` | 101 |
| `IsKinematic` | `RigidbodyComponent` | `bool IsKinematic` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 36 |
| `IsLoaded` | `SceneReal` | `bool IsLoaded` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 74 |
| `IsLocalPlayer` | `PlayerController` | `bool IsLocalPlayer` | `YamaEngine/GameFramework/Controller.cs` | 74 |
| `IsMatchInProgress` | `GameMode` | `bool IsMatchInProgress` | `YamaEngine/GameFramework/GameMode.cs` | 277 |
| `IsOccupied` | `PlayerStart` | `bool IsOccupied` | `YamaEngine/GameFramework/PlayerStart.cs` | 32 |
| `IsPaused` | `AnimationPlayerReal` | `bool IsPaused` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 243 |
| `IsPlayerControlled` | `Pawn` | `bool IsPlayerControlled` | `YamaEngine/GameFramework/Pawn.cs` | 63 |
| `IsPlaying` | `AnimationPlayerReal` | `bool IsPlaying` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 240 |
| `IsRemotePlayer` | `PlayerController` | `bool IsRemotePlayer` | `YamaEngine/GameFramework/Controller.cs` | 77 |
| `IsReplicated` | `Actor` | `bool IsReplicated` | `YamaEngine/GameFramework/Actor.cs` | 108 |
| `IsReplicated` | `GameState` | `new bool IsReplicated` | `YamaEngine/GameFramework/GameState.cs` | 99 |
| `IsRunning` | `Pawn` | `bool IsRunning` | `YamaEngine/GameFramework/Pawn.cs` | 98 |
| `IsRunning` | `TimerNode` | `bool IsRunning` | `YamaEngine/GameFramework/TimerNode.cs` | 74 |
| `IsRunning` | `TweenNode` | `bool IsRunning` | `YamaEngine/GameFramework/TweenNode.cs` | 45 |
| `IsServer` | `GameState` | `bool IsServer` | `YamaEngine/GameFramework/GameState.cs` | 93 |
| `IsSleeping` | `RigidbodyComponent` | `bool IsSleeping()` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 442 |
| `IsSpawning` | `WaveManager` | `bool IsSpawning` | `YamaEngine/GameFramework/GameMode.cs` | 87 |
| `IsStarted` | `ComponentReal` | `bool IsStarted` | `YamaEngine/GameFramework/GameObjectReal.cs` | 49 |
| `IsStarted` | `GameObjectReal` | `bool IsStarted` | `YamaEngine/GameFramework/GameObjectReal.cs` | 711 |
| `IsTimeUp` | `GameState` | `bool IsTimeUp` | `YamaEngine/GameFramework/GameState.cs` | 77 |
| `IsTrigger` | `ColliderComponent` | `bool IsTrigger` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 511 |
| `Jump` | `Pawn` | `void Jump()` | `YamaEngine/GameFramework/Pawn.cs` | 229 |
| `JumpVelocity` | `Pawn` | `float JumpVelocity` | `YamaEngine/GameFramework/Pawn.cs` | 86 |
| `JumpZVelocity` | `CharacterMovementComponent` | `float JumpZVelocity` | `YamaEngine/GameFramework/Pawn.cs` | 393 |
| `KDRatio` | `PlayerStateData` | `float KDRatio` | `YamaEngine/GameFramework/GameModeSystem.cs` | 445 |
| `Keys` | `AnimationTrack` | `List<FloatKeyframe> Keys` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 49 |
| `Keys` | `RotationAnimationTrack` | `List<QuatKeyframeReal> Keys` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 135 |
| `Keys` | `VectorAnimationTrack` | `List<VectorKeyframeReal> Keys` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 105 |
| `KillFeed` | `GameModeDeathmatch` | `Queue<KillFeedEntry> KillFeed` | `YamaEngine/GameFramework/GameModeSystem.cs` | 63 |
| `KillerName` | `KillFeedEntry` | `string KillerName` | `YamaEngine/GameFramework/GameModeSystem.cs` | 185 |
| `KillerTeam` | `KillFeedEntry` | `int KillerTeam` | `YamaEngine/GameFramework/GameModeSystem.cs` | 186 |
| `Kills` | `PlayerStateData` | `int Kills` | `YamaEngine/GameFramework/GameModeSystem.cs` | 430 |
| `LastReplicationTime` | `GameStateManager` | `float LastReplicationTime` | `YamaEngine/GameFramework/GameModeSystem.cs` | 553 |
| `Layer` | `GameObjectReal` | `int Layer` | `YamaEngine/GameFramework/GameObjectReal.cs` | 631 |
| `LeasedCount` | `GameObjectPool` | `int LeasedCount` | `YamaEngine/GameFramework/GameObjectPool.cs` | 29 |
| `Length` | `AnimationResource` | `float Length` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 167 |
| `LifecyclePhase` | `Actor` | `ActorLifecyclePhase LifecyclePhase` | `YamaEngine/GameFramework/Actor.cs` | 83 |
| `LoadCell` | `SceneStreamingReal` | `StreamingCell LoadCell(int x, int y, int z)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 848 |
| `LoadPriority` | `StreamingCell` | `float LoadPriority` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 759 |
| `LoadRadius` | `SceneStreamingReal` | `float LoadRadius` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 806 |
| `LoadScene` | `SceneManagerReal` | `SceneReal LoadScene(string sceneName, LoadSceneMode mode = LoadSceneMode.Single)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 310 |
| `LoadedCellCount` | `SceneStreamingReal` | `int LoadedCellCount` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 821 |
| `LoadedScenes` | `SceneManagerReal` | `IReadOnlyList<SceneReal> LoadedScenes` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 275 |
| `LocalPosition` | `TransformReal` | `Vector3 LocalPosition` | `YamaEngine/GameFramework/GameObjectReal.cs` | 130 |
| `LocalRotation` | `TransformReal` | `Quaternion LocalRotation` | `YamaEngine/GameFramework/GameObjectReal.cs` | 141 |
| `LocalScale` | `TransformReal` | `Vector3 LocalScale` | `YamaEngine/GameFramework/GameObjectReal.cs` | 154 |
| `LocalToWorldMatrix` | `TransformReal` | `Matrix4x4 LocalToWorldMatrix` | `YamaEngine/GameFramework/GameObjectReal.cs` | 230 |
| `Login` | `GameMode` | `virtual PlayerController? Login(string playerId, string? playerName = null)` | `YamaEngine/GameFramework/GameMode.cs` | 475 |
| `Logout` | `GameMode` | `virtual void Logout(PlayerController controller)` | `YamaEngine/GameFramework/GameMode.cs` | 522 |
| `LookAt` | `TransformReal` | `void LookAt(Vector3 target, Vector3? up = null)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 317 |
| `LookSensitivity` | `PlayerController` | `Vector2 LookSensitivity` | `YamaEngine/GameFramework/Controller.cs` | 119 |
| `Loop` | `AnimationResource` | `bool Loop` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 168 |
| `LoseCondition` | `GameMode` | `Func<bool>? LoseCondition` | `YamaEngine/GameFramework/GameMode.cs` | 230 |
| `LossyScale` | `TransformReal` | `Vector3 LossyScale` | `YamaEngine/GameFramework/GameObjectReal.cs` | 214 |
| `Mass` | `RigidbodyComponent` | `float Mass` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 35 |
| `MatchHasEnded` | `GameMode` | `bool MatchHasEnded` | `YamaEngine/GameFramework/GameMode.cs` | 224 |
| `MatchesTag` | `PlayerStart` | `bool MatchesTag(string tag)` | `YamaEngine/GameFramework/PlayerStart.cs` | 84 |
| `Material` | `ColliderComponent` | `YamaEngine.Physics.PhysicsMaterial? Material` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 516 |
| `MaxFlySpeed` | `CharacterMovementComponent` | `float MaxFlySpeed` | `YamaEngine/GameFramework/Pawn.cs` | 387 |
| `MaxHealth` | `Pawn` | `float MaxHealth` | `YamaEngine/GameFramework/Pawn.cs` | 129 |
| `MaxHealth` | `PlayerStateData` | `int MaxHealth` | `YamaEngine/GameFramework/GameModeSystem.cs` | 442 |
| `MaxKillFeedEntries` | `GameModeDeathmatch` | `int MaxKillFeedEntries` | `YamaEngine/GameFramework/GameModeSystem.cs` | 66 |
| `MaxPlayers` | `GameMode` | `int MaxPlayers` | `YamaEngine/GameFramework/GameMode.cs` | 274 |
| `MaxRunSpeed` | `CharacterMovementComponent` | `float MaxRunSpeed` | `YamaEngine/GameFramework/Pawn.cs` | 384 |
| `MaxSize` | `GameObjectPool` | `int MaxSize` | `YamaEngine/GameFramework/GameObjectPool.cs` | 35 |
| `MaxSwimSpeed` | `CharacterMovementComponent` | `float MaxSwimSpeed` | `YamaEngine/GameFramework/Pawn.cs` | 390 |
| `MaxWalkSpeed` | `CharacterMovementComponent` | `float MaxWalkSpeed` | `YamaEngine/GameFramework/Pawn.cs` | 381 |
| `MeshAssetPath` | `MeshColliderComponent` | `string? MeshAssetPath` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 605 |
| `ModeName` | `GameMode` | `string ModeName` | `YamaEngine/GameFramework/GameMode.cs` | 265 |
| `Move` | `Pawn` | `void Move(float deltaTime)` | `YamaEngine/GameFramework/Pawn.cs` | 175 |
| `MoveToActor` | `AIController` | `void MoveToActor(Actor target, float acceptanceRadius = 1f)` | `YamaEngine/GameFramework/Controller.cs` | 289 |
| `MoveToLocation` | `AIController` | `void MoveToLocation(Vector3 location, float acceptanceRadius = 1f)` | `YamaEngine/GameFramework/Controller.cs` | 278 |
| `Name` | `Actor` | `new string Name` | `YamaEngine/GameFramework/Actor.cs` | 45 |
| `Name` | `ActorComponent` | `string Name` | `YamaEngine/GameFramework/ActorComponent.cs` | 28 |
| `Name` | `AnimationResource` | `string Name` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 166 |
| `Name` | `GameObjectReal` | `string Name` | `YamaEngine/GameFramework/GameObjectReal.cs` | 625 |
| `Name` | `NodeSignal` | `string Name` | `YamaEngine/GameFramework/NodeSignal.cs` | 29 |
| `Name` | `PackedScene` | `string Name` | `YamaEngine/GameFramework/PackedScene.cs` | 24 |
| `Name` | `SceneReal` | `string Name` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 65 |
| `NeedsReplication` | `GameStateManager` | `bool NeedsReplication` | `YamaEngine/GameFramework/GameModeSystem.cs` | 559 |
| `NotifyEnemyKilled` | `GameMode` | `void NotifyEnemyKilled()` | `YamaEngine/GameFramework/GameMode.cs` | 751 |
| `NotifyEnemyKilled` | `WaveManager` | `void NotifyEnemyKilled()` | `YamaEngine/GameFramework/GameMode.cs` | 129 |
| `ObjectCount` | `StreamingCell` | `int ObjectCount` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 768 |
| `OccupyingActor` | `PlayerStart` | `Actor OccupyingActor` | `YamaEngine/GameFramework/PlayerStart.cs` | 38 |
| `OccupyingPlayerId` | `PlayerStart` | `string OccupyingPlayerId` | `YamaEngine/GameFramework/PlayerStart.cs` | 35 |
| `OnActiveSceneChanged` | `SceneManagerReal` | `event Action<SceneReal, SceneReal>? OnActiveSceneChanged` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 290 |
| `OnAllWavesCompleted` | `GameModeCoop` | `Action OnAllWavesCompleted` | `YamaEngine/GameFramework/GameModeSystem.cs` | 268 |
| `OnAllWavesCompleted` | `WaveManager` | `event Action? OnAllWavesCompleted` | `YamaEngine/GameFramework/GameMode.cs` | 99 |
| `OnAttached` | `Actor` | `virtual void OnAttached(Actor parent, string socketName)` | `YamaEngine/GameFramework/Actor.cs` | 216 |
| `OnBeginPlay` | `Actor` | `virtual void OnBeginPlay()` | `YamaEngine/GameFramework/Actor.cs` | 367 |
| `OnBeginPlay` | `ActorComponent` | `virtual void OnBeginPlay()` | `YamaEngine/GameFramework/ActorComponent.cs` | 115 |
| `OnBeginPlay` | `GameMode` | `override void OnBeginPlay()` | `YamaEngine/GameFramework/GameMode.cs` | 328 |
| `OnBeginPlay` | `GameState` | `override void OnBeginPlay()` | `YamaEngine/GameFramework/GameState.cs` | 212 |
| `OnBeginPlay` | `PlayerStart` | `override void OnBeginPlay()` | `YamaEngine/GameFramework/PlayerStart.cs` | 92 |
| `OnComplete` | `TweenNode` | `TweenNode OnComplete(Action callback)` | `YamaEngine/GameFramework/TweenNode.cs` | 96 |
| `OnDamaged` | `Pawn` | `virtual void OnDamaged(float damage, Actor instigator)` | `YamaEngine/GameFramework/Pawn.cs` | 312 |
| `OnDeath` | `Pawn` | `virtual void OnDeath(Actor instigator)` | `YamaEngine/GameFramework/Pawn.cs` | 318 |
| `OnDestroy` | `ComponentReal` | `virtual void OnDestroy()` | `YamaEngine/GameFramework/GameObjectReal.cs` | 79 |
| `OnDestroy` | `RigidbodyComponent` | `override void OnDestroy()` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 266 |
| `OnDestroying` | `Actor` | `event Action<Actor> OnDestroying` | `YamaEngine/GameFramework/Actor.cs` | 127 |
| `OnDetached` | `Actor` | `virtual void OnDetached(Actor previousParent)` | `YamaEngine/GameFramework/Actor.cs` | 219 |
| `OnDisable` | `ComponentReal` | `virtual void OnDisable()` | `YamaEngine/GameFramework/GameObjectReal.cs` | 74 |
| `OnDisable` | `RigidbodyComponent` | `override void OnDisable()` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 257 |
| `OnDisabled` | `ActorComponent` | `virtual void OnDisabled()` | `YamaEngine/GameFramework/ActorComponent.cs` | 130 |
| `OnEditorSelected` | `Actor` | `virtual void OnEditorSelected()` | `YamaEngine/GameFramework/Actor.cs` | 384 |
| `OnEditorSelected` | `PlayerStart` | `override void OnEditorSelected()` | `YamaEngine/GameFramework/PlayerStart.cs` | 102 |
| `OnEditorTransformChanged` | `Actor` | `virtual void OnEditorTransformChanged()` | `YamaEngine/GameFramework/Actor.cs` | 387 |
| `OnEnable` | `ComponentReal` | `virtual void OnEnable()` | `YamaEngine/GameFramework/GameObjectReal.cs` | 64 |
| `OnEnable` | `RigidbodyComponent` | `override void OnEnable()` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 167 |
| `OnEnabled` | `ActorComponent` | `virtual void OnEnabled()` | `YamaEngine/GameFramework/ActorComponent.cs` | 127 |
| `OnEndPlay` | `Actor` | `virtual void OnEndPlay()` | `YamaEngine/GameFramework/Actor.cs` | 373 |
| `OnEndPlay` | `ActorComponent` | `virtual void OnEndPlay()` | `YamaEngine/GameFramework/ActorComponent.cs` | 121 |
| `OnEndPlay` | `GameMode` | `override void OnEndPlay()` | `YamaEngine/GameFramework/GameMode.cs` | 364 |
| `OnEnemyKilled` | `GameModeCoop` | `void OnEnemyKilled()` | `YamaEngine/GameFramework/GameModeSystem.cs` | 371 |
| `OnFireAction` | `PlayerController` | `virtual void OnFireAction()` | `YamaEngine/GameFramework/Controller.cs` | 168 |
| `OnGameDefeat` | `GameMode` | `event Action? OnGameDefeat` | `YamaEngine/GameFramework/GameMode.cs` | 315 |
| `OnGameEnded` | `GameState` | `virtual void OnGameEnded()` | `YamaEngine/GameFramework/GameState.cs` | 239 |
| `OnGamePaused` | `GameState` | `virtual void OnGamePaused()` | `YamaEngine/GameFramework/GameState.cs` | 236 |
| `OnGameStageChanged` | `GameState` | `event Action<GameStage, GameStage> OnGameStageChanged` | `YamaEngine/GameFramework/GameState.cs` | 49 |
| `OnGameStarted` | `GameState` | `virtual void OnGameStarted()` | `YamaEngine/GameFramework/GameState.cs` | 233 |
| `OnGameVictory` | `GameMode` | `event Action? OnGameVictory` | `YamaEngine/GameFramework/GameMode.cs` | 312 |
| `OnHealed` | `Pawn` | `virtual void OnHealed(float amount)` | `YamaEngine/GameFramework/Pawn.cs` | 315 |
| `OnHearNoise` | `PawnSensingComponent` | `event Action<Vector3, Actor> OnHearNoise` | `YamaEngine/GameFramework/Pawn.cs` | 436 |
| `OnInitGame` | `GameMode` | `virtual void OnInitGame()` | `YamaEngine/GameFramework/GameMode.cs` | 733 |
| `OnInitialize` | `AIController` | `override void OnInitialize()` | `YamaEngine/GameFramework/Controller.cs` | 270 |
| `OnInitialize` | `Actor` | `virtual void OnInitialize()` | `YamaEngine/GameFramework/Actor.cs` | 364 |
| `OnInitialize` | `ActorComponent` | `virtual void OnInitialize()` | `YamaEngine/GameFramework/ActorComponent.cs` | 112 |
| `OnInitialize` | `GameMode` | `override void OnInitialize()` | `YamaEngine/GameFramework/GameMode.cs` | 321 |
| `OnInitialize` | `PlayerController` | `override void OnInitialize()` | `YamaEngine/GameFramework/Controller.cs` | 123 |
| `OnInteractAction` | `PlayerController` | `virtual void OnInteractAction()` | `YamaEngine/GameFramework/Controller.cs` | 173 |
| `OnJump` | `Pawn` | `virtual void OnJump()` | `YamaEngine/GameFramework/Pawn.cs` | 309 |
| `OnJumpAction` | `PlayerController` | `virtual void OnJumpAction()` | `YamaEngine/GameFramework/Controller.cs` | 162 |
| `OnKill` | `GameModeDeathmatch` | `Action<KillFeedEntry> OnKill` | `YamaEngine/GameFramework/GameModeSystem.cs` | 72 |
| `OnLanded` | `Pawn` | `virtual void OnLanded()` | `YamaEngine/GameFramework/Pawn.cs` | 321 |
| `OnLookXAxis` | `PlayerController` | `virtual void OnLookXAxis(float value)` | `YamaEngine/GameFramework/Controller.cs` | 198 |
| `OnLookYAxis` | `PlayerController` | `virtual void OnLookYAxis(float value)` | `YamaEngine/GameFramework/Controller.cs` | 204 |
| `OnMatchEndHandler` | `GameMode` | `virtual void OnMatchEndHandler()` | `YamaEngine/GameFramework/GameMode.cs` | 294 |
| `OnMatchEnded` | `GameMode` | `virtual void OnMatchEnded()` | `YamaEngine/GameFramework/GameMode.cs` | 739 |
| `OnMatchStartHandler` | `GameMode` | `virtual void OnMatchStartHandler()` | `YamaEngine/GameFramework/GameMode.cs` | 748 |
| `OnMatchStartHandler` | `GameModeCoop` | `override void OnMatchStartHandler()` | `YamaEngine/GameFramework/GameModeSystem.cs` | 278 |
| `OnMatchStarted` | `GameMode` | `virtual void OnMatchStarted()` | `YamaEngine/GameFramework/GameMode.cs` | 736 |
| `OnMatchStateChanged` | `GameMode` | `event Action<MatchState, MatchState>? OnMatchStateChanged` | `YamaEngine/GameFramework/GameMode.cs` | 213 |
| `OnMoveXAxis` | `PlayerController` | `virtual void OnMoveXAxis(float value)` | `YamaEngine/GameFramework/Controller.cs` | 186 |
| `OnMoveYAxis` | `PlayerController` | `virtual void OnMoveYAxis(float value)` | `YamaEngine/GameFramework/Controller.cs` | 192 |
| `OnPlayerAdded` | `GameState` | `event Action<PlayerController> OnPlayerAdded` | `YamaEngine/GameFramework/GameState.cs` | 60 |
| `OnPlayerKill` | `GameModeDeathmatch` | `void OnPlayerKill(PlayerController killer, PlayerController victim, string weapon)` | `YamaEngine/GameFramework/GameModeSystem.cs` | 86 |
| `OnPlayerLoggedIn` | `GameMode` | `event Action<PlayerController>? OnPlayerLoggedIn` | `YamaEngine/GameFramework/GameMode.cs` | 306 |
| `OnPlayerLoggedOut` | `GameMode` | `event Action<PlayerController>? OnPlayerLoggedOut` | `YamaEngine/GameFramework/GameMode.cs` | 309 |
| `OnPlayerRemoved` | `GameState` | `event Action<PlayerController> OnPlayerRemoved` | `YamaEngine/GameFramework/GameState.cs` | 63 |
| `OnPossess` | `Controller` | `virtual void OnPossess(Pawn pawn)` | `YamaEngine/GameFramework/Controller.cs` | 53 |
| `OnPossess` | `PlayerController` | `override void OnPossess(Pawn pawn)` | `YamaEngine/GameFramework/Controller.cs` | 233 |
| `OnRoundStartHandler` | `GameMode` | `virtual void OnRoundStartHandler(int wave)` | `YamaEngine/GameFramework/GameMode.cs` | 291 |
| `OnRunAction` | `PlayerController` | `virtual void OnRunAction()` | `YamaEngine/GameFramework/Controller.cs` | 178 |
| `OnSceneLoaded` | `SceneManagerReal` | `event Action<SceneReal>? OnSceneLoaded` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 284 |
| `OnSceneUnloaded` | `SceneManagerReal` | `event Action<SceneReal>? OnSceneUnloaded` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 287 |
| `OnSeePawn` | `PawnSensingComponent` | `event Action<Actor> OnSeePawn` | `YamaEngine/GameFramework/Pawn.cs` | 433 |
| `OnTick` | `Actor` | `virtual void OnTick(float deltaTime)` | `YamaEngine/GameFramework/Actor.cs` | 370 |
| `OnTick` | `ActorComponent` | `virtual void OnTick(float deltaTime)` | `YamaEngine/GameFramework/ActorComponent.cs` | 118 |
| `OnTick` | `GameMode` | `override void OnTick(float deltaTime)` | `YamaEngine/GameFramework/GameMode.cs` | 334 |
| `OnTick` | `GameState` | `override void OnTick(float deltaTime)` | `YamaEngine/GameFramework/GameState.cs` | 219 |
| `OnTick` | `Pawn` | `override void OnTick(float deltaTime)` | `YamaEngine/GameFramework/Pawn.cs` | 325 |
| `OnTimerExpired` | `GameMode` | `virtual void OnTimerExpired()` | `YamaEngine/GameFramework/GameMode.cs` | 713 |
| `OnTransformChanged` | `Actor` | `virtual void OnTransformChanged()` | `YamaEngine/GameFramework/Actor.cs` | 376 |
| `OnTransformChangedEvent` | `Actor` | `event Action<Actor> OnTransformChangedEvent` | `YamaEngine/GameFramework/Actor.cs` | 124 |
| `OnUnPossess` | `Controller` | `virtual void OnUnPossess(Pawn pawn)` | `YamaEngine/GameFramework/Controller.cs` | 56 |
| `OnUnPossess` | `PlayerController` | `override void OnUnPossess(Pawn pawn)` | `YamaEngine/GameFramework/Controller.cs` | 242 |
| `OnUninitialize` | `ActorComponent` | `virtual void OnUninitialize()` | `YamaEngine/GameFramework/ActorComponent.cs` | 124 |
| `OnWaveCompleted` | `GameModeCoop` | `Action<int> OnWaveCompleted` | `YamaEngine/GameFramework/GameModeSystem.cs` | 265 |
| `OnWaveCompleted` | `WaveManager` | `event Action<int>? OnWaveCompleted` | `YamaEngine/GameFramework/GameMode.cs` | 96 |
| `OnWaveStarted` | `GameMode` | `virtual void OnWaveStarted(WaveConfig wave)` | `YamaEngine/GameFramework/GameMode.cs` | 655 |
| `OnWaveStarted` | `GameModeCoop` | `new Action<int> OnWaveStarted` | `YamaEngine/GameFramework/GameModeSystem.cs` | 262 |
| `OnWaveStarted` | `WaveManager` | `event Action<int, int>? OnWaveStarted` | `YamaEngine/GameFramework/GameMode.cs` | 93 |
| `OneShot` | `TimerNode` | `bool OneShot` | `YamaEngine/GameFramework/TimerNode.cs` | 45 |
| `Owner` | `ActorComponent` | `Actor Owner` | `YamaEngine/GameFramework/ActorComponent.cs` | 33 |
| `Owner` | `NodeSignal` | `GameObjectReal Owner` | `YamaEngine/GameFramework/NodeSignal.cs` | 32 |
| `PackedScene` | `PackedScene` | `PackedScene(GameObjectReal prototype)` | `YamaEngine/GameFramework/PackedScene.cs` | 36 |
| `Parallel` | `TweenNode` | `TweenNode Parallel(Action callback, float delay = 0f)` | `YamaEngine/GameFramework/TweenNode.cs` | 77 |
| `ParallelAction` | `TweenNode` | `ParallelAction(Action action, float delay)` | `YamaEngine/GameFramework/TweenNode.cs` | 269 |
| `Parent` | `GameObjectReal` | `GameObjectReal Parent` | `YamaEngine/GameFramework/GameObjectReal.cs` | 687 |
| `Parent` | `TransformReal` | `TransformReal Parent` | `YamaEngine/GameFramework/GameObjectReal.cs` | 280 |
| `Path` | `SceneReal` | `string Path` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 68 |
| `PatrolNext` | `AIController` | `void PatrolNext()` | `YamaEngine/GameFramework/Controller.cs` | 296 |
| `PatrolPoints` | `AIController` | `Vector3[] PatrolPoints` | `YamaEngine/GameFramework/Controller.cs` | 265 |
| `Pause` | `AnimationPlayerReal` | `void Pause()` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 306 |
| `Pause` | `TweenNode` | `void Pause()` | `YamaEngine/GameFramework/TweenNode.cs` | 118 |
| `PawnOwner` | `CharacterMovementComponent` | `Pawn PawnOwner` | `YamaEngine/GameFramework/Pawn.cs` | 414 |
| `PendingCount` | `DeferredCallQueue` | `static int PendingCount` | `YamaEngine/GameFramework/DeferredCallQueue.cs` | 26 |
| `PendingMovementInput` | `Pawn` | `Vector3 PendingMovementInput` | `YamaEngine/GameFramework/Pawn.cs` | 95 |
| `PhysicsBody` | `RigidbodyComponent` | `RigidBody? PhysicsBody` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 74 |
| `PhysicsWorld` | `RigidbodyComponent` | `PhysicsWorldReal? PhysicsWorld` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 68 |
| `Play` | `AnimationPlayerReal` | `void Play(string name, float fromPosition = 0f)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 285 |
| `PlayerControllers` | `GameState` | `readonly List<PlayerController> PlayerControllers = new List<PlayerController>()` | `YamaEngine/GameFramework/GameState.cs` | 54 |
| `PlayerCount` | `GameState` | `int PlayerCount` | `YamaEngine/GameFramework/GameState.cs` | 57 |
| `PlayerId` | `PlayerStateData` | `int PlayerId` | `YamaEngine/GameFramework/GameModeSystem.cs` | 418 |
| `PlayerIndex` | `PlayerController` | `int PlayerIndex` | `YamaEngine/GameFramework/Controller.cs` | 80 |
| `PlayerName` | `PlayerController` | `string PlayerName` | `YamaEngine/GameFramework/Controller.cs` | 83 |
| `PlayerName` | `PlayerStateData` | `string PlayerName` | `YamaEngine/GameFramework/GameModeSystem.cs` | 421 |
| `PlayerPawns` | `GameMode` | `readonly Dictionary<string, Pawn> PlayerPawns = new Dictionary<string, Pawn>()` | `YamaEngine/GameFramework/GameMode.cs` | 257 |
| `PlayerScores` | `GameState` | `readonly Dictionary<string, int> PlayerScores = new Dictionary<string, int>()` | `YamaEngine/GameFramework/GameState.cs` | 85 |
| `PlayerStarts` | `GameMode` | `readonly List<PlayerStart> PlayerStarts = new List<PlayerStart>()` | `YamaEngine/GameFramework/GameMode.cs` | 254 |
| `PlayerStateRef` | `PlayerController` | `PlayerStateData PlayerStateRef` | `YamaEngine/GameFramework/Controller.cs` | 88 |
| `PlayerTag` | `PlayerStart` | `string PlayerTag` | `YamaEngine/GameFramework/PlayerStart.cs` | 24 |
| `Position` | `Actor` | `new Vector3 Position` | `YamaEngine/GameFramework/Actor.cs` | 53 |
| `Position` | `TransformReal` | `Vector3 Position` | `YamaEngine/GameFramework/GameObjectReal.cs` | 165 |
| `Possess` | `Controller` | `virtual void Possess(Pawn pawn)` | `YamaEngine/GameFramework/Controller.cs` | 32 |
| `PossessedPawn` | `Controller` | `Pawn PossessedPawn` | `YamaEngine/GameFramework/Controller.cs` | 24 |
| `PostLogin` | `GameMode` | `virtual void PostLogin(PlayerController controller)` | `YamaEngine/GameFramework/GameMode.cs` | 509 |
| `PreLogin` | `GameMode` | `virtual string? PreLogin(string connection)` | `YamaEngine/GameFramework/GameMode.cs` | 466 |
| `PreloadRadius` | `SceneStreamingReal` | `float PreloadRadius` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 812 |
| `PreviousStage` | `GameState` | `GameStage PreviousStage` | `YamaEngine/GameFramework/GameState.cs` | 46 |
| `Priority` | `PlayerStart` | `int Priority` | `YamaEngine/GameFramework/PlayerStart.cs` | 43 |
| `ProcessInput` | `PlayerController` | `void ProcessInput(float deltaTime)` | `YamaEngine/GameFramework/Controller.cs` | 155 |
| `ProcessMode` | `GameObjectReal` | `NodeProcessMode ProcessMode` | `YamaEngine/GameFramework/GameObjectReal.cs` | 637 |
| `ProcessReplication` | `GameStateManager` | `virtual void ProcessReplication(float deltaTime)` | `YamaEngine/GameFramework/GameModeSystem.cs` | 624 |
| `Property` | `ValueChangedArgs` | `string Property` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 405 |
| `PropertyName` | `AnimationTrack` | `string PropertyName` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 48 |
| `QuatKeyframeReal` | `QuatKeyframeReal` | `QuatKeyframeReal()` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 95 |
| `QuatKeyframeReal` | `QuatKeyframeReal` | `QuatKeyframeReal(float time, Quaternion value)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 96 |
| `QueueAnimation` | `AnimationPlayerReal` | `void QueueAnimation(string name)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 323 |
| `Radius` | `CapsuleColliderComponent` | `float Radius` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 576 |
| `Radius` | `SphereColliderComponent` | `float Radius` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 556 |
| `RebuildShape` | `RigidbodyComponent` | `void RebuildShape()` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 452 |
| `RegisterClientRPC` | `GameStateManager` | `void RegisterClientRPC(string name, Action<object[]> handler)` | `YamaEngine/GameFramework/GameModeSystem.cs` | 575 |
| `RegisterReplicatedProperty` | `GameStateManager` | `void RegisterReplicatedProperty(string propertyName)` | `YamaEngine/GameFramework/GameModeSystem.cs` | 562 |
| `RegisterServerRPC` | `GameStateManager` | `void RegisterServerRPC(string name, Action<object[]> handler)` | `YamaEngine/GameFramework/GameModeSystem.cs` | 569 |
| `Release` | `GameObjectPool` | `bool Release(GameObjectReal instance)` | `YamaEngine/GameFramework/GameObjectPool.cs` | 86 |
| `Release` | `PlayerStart` | `void Release()` | `YamaEngine/GameFramework/PlayerStart.cs` | 76 |
| `RemainingEnemies` | `GameModeCoop` | `int RemainingEnemies` | `YamaEngine/GameFramework/GameModeSystem.cs` | 259 |
| `RemainingEnemies` | `WaveManager` | `int RemainingEnemies` | `YamaEngine/GameFramework/GameMode.cs` | 78 |
| `RemainingTime` | `GameState` | `float RemainingTime` | `YamaEngine/GameFramework/GameState.cs` | 74 |
| `RemoveCollider` | `RigidbodyComponent` | `void RemoveCollider(ColliderComponent collider)` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 116 |
| `RemoveComponent` | `Actor` | `bool RemoveComponent(ActorComponent component)` | `YamaEngine/GameFramework/Actor.cs` | 267 |
| `RemoveFromGroup` | `GameObjectReal` | `void RemoveFromGroup(string group)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 678 |
| `RemovePlayer` | `GameState` | `void RemovePlayer(PlayerController player)` | `YamaEngine/GameFramework/GameState.cs` | 143 |
| `RemoveTag` | `Actor` | `void RemoveTag(string tag)` | `YamaEngine/GameFramework/Actor.cs` | 187 |
| `ReplicatedProperties` | `Actor` | `Dictionary<string, string> ReplicatedProperties` | `YamaEngine/GameFramework/Actor.cs` | 111 |
| `ReplicatedProperties` | `GameStateManager` | `List<string> ReplicatedProperties` | `YamaEngine/GameFramework/GameModeSystem.cs` | 546 |
| `ReplicationInterval` | `GameStateManager` | `float ReplicationInterval` | `YamaEngine/GameFramework/GameModeSystem.cs` | 556 |
| `ReportHearNoise` | `PawnSensingComponent` | `void ReportHearNoise(Vector3 location, Actor instigator)` | `YamaEngine/GameFramework/Pawn.cs` | 465 |
| `ReportSeePawn` | `PawnSensingComponent` | `void ReportSeePawn(Actor target)` | `YamaEngine/GameFramework/Pawn.cs` | 462 |
| `Reset` | `TweenNode` | `void Reset()` | `YamaEngine/GameFramework/TweenNode.cs` | 248 |
| `Reset` | `TweenNode` | `void Reset()` | `YamaEngine/GameFramework/TweenNode.cs` | 276 |
| `Reset` | `WaveManager` | `void Reset()` | `YamaEngine/GameFramework/GameMode.cs` | 160 |
| `RespawnPlayer` | `GameMode` | `virtual void RespawnPlayer(PlayerController player)` | `YamaEngine/GameFramework/GameMode.cs` | 297 |
| `RespawnTime` | `GameModeDeathmatch` | `float RespawnTime` | `YamaEngine/GameFramework/GameModeSystem.cs` | 57 |
| `RestartPlayer` | `GameMode` | `virtual void RestartPlayer(PlayerController controller)` | `YamaEngine/GameFramework/GameMode.cs` | 576 |
| `RestartPlayerAtPlayerStart` | `GameMode` | `virtual void RestartPlayerAtPlayerStart(PlayerController controller, PlayerStart start)` | `YamaEngine/GameFramework/GameMode.cs` | 604 |
| `Result` | `GameMode` | `GameResult Result` | `YamaEngine/GameFramework/GameMode.cs` | 218 |
| `ResultMessage` | `GameMode` | `string ResultMessage` | `YamaEngine/GameFramework/GameMode.cs` | 221 |
| `Resume` | `AnimationPlayerReal` | `void Resume()` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 312 |
| `Resume` | `TweenNode` | `void Resume()` | `YamaEngine/GameFramework/TweenNode.cs` | 121 |
| `Right` | `TransformReal` | `Vector3 Right` | `YamaEngine/GameFramework/GameObjectReal.cs` | 260 |
| `Role` | `GameStateManager` | `NetRole Role` | `YamaEngine/GameFramework/GameModeSystem.cs` | 543 |
| `Root` | `TransformReal` | `TransformReal Root` | `YamaEngine/GameFramework/GameObjectReal.cs` | 289 |
| `RootComponent` | `Actor` | `SceneComponent RootComponent` | `YamaEngine/GameFramework/Actor.cs` | 78 |
| `RootGameObjects` | `SceneReal` | `IReadOnlyList<GameObjectReal> RootGameObjects` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 83 |
| `Rotate` | `TransformReal` | `void Rotate(Vector3 eulers, Space relativeTo = Space.Local)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 348 |
| `RotateAround` | `TransformReal` | `void RotateAround(Vector3 axis, float angleDegrees)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 366 |
| `Rotation` | `Actor` | `new Quaternion Rotation` | `YamaEngine/GameFramework/Actor.cs` | 60 |
| `RotationTracks` | `AnimationResource` | `List<RotationAnimationTrack> RotationTracks` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 172 |
| `RuleCheckInterval` | `GameMode` | `float RuleCheckInterval` | `YamaEngine/GameFramework/GameMode.cs` | 236 |
| `RunSpeed` | `Pawn` | `float RunSpeed` | `YamaEngine/GameFramework/Pawn.cs` | 77 |
| `Sample` | `RotationAnimationTrack` | `Quaternion Sample(float time)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 143 |
| `Sample` | `VectorAnimationTrack` | `Vector3 Sample(float time)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 115 |
| `SampleFloat` | `AnimationTrack` | `float SampleFloat(float time)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 63 |
| `Scale` | `Actor` | `new Vector3 Scale` | `YamaEngine/GameFramework/Actor.cs` | 67 |
| `Scene` | `GameObjectReal` | `SceneReal Scene` | `YamaEngine/GameFramework/GameObjectReal.cs` | 665 |
| `Scene` | `StreamingCell` | `SceneReal? Scene` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 762 |
| `SceneActivated` | `SceneReal` | `event Action<SceneReal>? SceneActivated` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 104 |
| `SceneCount` | `SceneManagerReal` | `int SceneCount` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 278 |
| `SceneDataProvider` | `SceneManagerReal` | `Func<string, string>? SceneDataProvider` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 299 |
| `SceneDeactivated` | `SceneReal` | `event Action<SceneReal>? SceneDeactivated` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 105 |
| `SceneLoaded` | `SceneReal` | `event Action<SceneReal>? SceneLoaded` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 102 |
| `SceneReal` | `SceneReal` | `SceneReal(string name, string? path = null)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 112 |
| `SceneStreamingReal` | `SceneStreamingReal` | `SceneStreamingReal(SceneManagerReal sceneManager, float cellSize = 100f, Vector3? worldOrigin = null)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 838 |
| `SceneUnloaded` | `SceneReal` | `event Action<SceneReal>? SceneUnloaded` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 103 |
| `Score` | `PlayerStateData` | `int Score` | `YamaEngine/GameFramework/GameModeSystem.cs` | 427 |
| `ScoreLimit` | `GameModeDeathmatch` | `new int ScoreLimit` | `YamaEngine/GameFramework/GameModeSystem.cs` | 60 |
| `Seek` | `AnimationPlayerReal` | `void Seek(float position)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 315 |
| `SendToServer` | `GameStateManager` | `virtual void SendToServer(string rpcName, object[] args)` | `YamaEngine/GameFramework/GameModeSystem.cs` | 612 |
| `SensingComponent` | `AIController` | `PawnSensingComponent SensingComponent` | `YamaEngine/GameFramework/Controller.cs` | 259 |
| `ServerRPCs` | `GameStateManager` | `Dictionary<string, Action<object[]>> ServerRPCs` | `YamaEngine/GameFramework/GameModeSystem.cs` | 549 |
| `SetActive` | `ActorComponent` | `void SetActive(bool active)` | `YamaEngine/GameFramework/ActorComponent.cs` | 44 |
| `SetActive` | `GameObjectReal` | `void SetActive(bool active)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 643 |
| `SetActiveScene` | `SceneManagerReal` | `void SetActiveScene(SceneReal scene)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 425 |
| `SetActorLocation` | `Actor` | `void SetActorLocation(Vector3 newLocation)` | `YamaEngine/GameFramework/Actor.cs` | 152 |
| `SetActorRotation` | `Actor` | `void SetActorRotation(Quaternion newRotation)` | `YamaEngine/GameFramework/Actor.cs` | 161 |
| `SetActorScale` | `Actor` | `void SetActorScale(Vector3 newScale)` | `YamaEngine/GameFramework/Actor.cs` | 170 |
| `SetEulerAngles` | `TransformReal` | `void SetEulerAngles(float x, float y, float z)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 308 |
| `SetGameStage` | `GameState` | `void SetGameStage(GameStage newStage)` | `YamaEngine/GameFramework/GameState.cs` | 104 |
| `SetLoops` | `TweenNode` | `TweenNode SetLoops(int loops)` | `YamaEngine/GameFramework/TweenNode.cs` | 89 |
| `SetParent` | `GameObjectReal` | `void SetParent(GameObjectReal parent, bool worldPositionStays = true)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 777 |
| `SetScore` | `GameState` | `void SetScore(string playerName, int score)` | `YamaEngine/GameFramework/GameState.cs` | 176 |
| `SetSiblingIndex` | `GameObjectReal` | `void SetSiblingIndex(int index)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 811 |
| `SetSiblingIndex` | `TransformReal` | `void SetSiblingIndex(int index)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 576 |
| `SetStat` | `GameState` | `void SetStat(string key, string value)` | `YamaEngine/GameFramework/GameState.cs` | 204 |
| `SetViewTarget` | `PlayerController` | `void SetViewTarget(Actor newTarget, float blendTime = 0.5f)` | `YamaEngine/GameFramework/Controller.cs` | 224 |
| `SetWorldPosition` | `SceneComponent` | `void SetWorldPosition(Vector3 pos)` | `YamaEngine/EngineSubsystemScaffold.cs` | 180 |
| `SetWorldRotation` | `SceneComponent` | `void SetWorldRotation(Quaternion rot)` | `YamaEngine/EngineSubsystemScaffold.cs` | 181 |
| `SetWorldScale` | `SceneComponent` | `void SetWorldScale(Vector3 scale)` | `YamaEngine/EngineSubsystemScaffold.cs` | 182 |
| `SetupInputComponent` | `PlayerController` | `virtual void SetupInputComponent()` | `YamaEngine/GameFramework/Controller.cs` | 137 |
| `SetupPlayerInputComponent` | `Pawn` | `virtual void SetupPlayerInputComponent(InputComponent inputComponent)` | `YamaEngine/GameFramework/Pawn.cs` | 170 |
| `ShouldProcess` | `GameObjectReal` | `bool ShouldProcess(bool isGamePaused)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 978 |
| `SightAngle` | `PawnSensingComponent` | `float SightAngle` | `YamaEngine/GameFramework/Pawn.cs` | 424 |
| `SightRadius` | `PawnSensingComponent` | `float SightRadius` | `YamaEngine/GameFramework/Pawn.cs` | 427 |
| `Size` | `BoxColliderComponent` | `Vector3 Size` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 534 |
| `SkeletalMeshPath` | `Pawn` | `string SkeletalMeshPath` | `YamaEngine/GameFramework/Pawn.cs` | 143 |
| `SkipStep` | `TweenNode` | `void SkipStep()` | `YamaEngine/GameFramework/TweenNode.cs` | 135 |
| `Sleep` | `RigidbodyComponent` | `void Sleep()` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 430 |
| `SpawnDefaultPawnFor` | `GameMode` | `virtual Pawn? SpawnDefaultPawnFor(PlayerController controller)` | `YamaEngine/GameFramework/GameMode.cs` | 547 |
| `SpawnInterval` | `EnemySpawnEntry` | `float SpawnInterval` | `YamaEngine/GameFramework/GameModeSystem.cs` | 229 |
| `SpawnPosition` | `EnemySpawnEntry` | `Vector3 SpawnPosition` | `YamaEngine/GameFramework/GameModeSystem.cs` | 226 |
| `SpawnTag` | `WaveConfig` | `string SpawnTag` | `YamaEngine/GameFramework/GameMode.cs` | 65 |
| `SpectateTargetId` | `SpectatorMode` | `int SpectateTargetId` | `YamaEngine/GameFramework/GameModeSystem.cs` | 495 |
| `SpeedScale` | `AnimationPlayerReal` | `float SpeedScale` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 252 |
| `Start` | `ComponentReal` | `virtual void Start()` | `YamaEngine/GameFramework/GameObjectReal.cs` | 59 |
| `Start` | `TimerNode` | `void Start()` | `YamaEngine/GameFramework/TimerNode.cs` | 89 |
| `Start` | `TweenNode` | `void Start()` | `YamaEngine/GameFramework/TweenNode.cs` | 105 |
| `StartDelay` | `WaveDefinition` | `float StartDelay` | `YamaEngine/GameFramework/GameModeSystem.cs` | 207 |
| `StartFlying` | `Pawn` | `void StartFlying()` | `YamaEngine/GameFramework/Pawn.cs` | 257 |
| `StartMatch` | `GameMode` | `virtual void StartMatch()` | `YamaEngine/GameFramework/GameMode.cs` | 404 |
| `StartNextMatch` | `GameMode` | `virtual void StartNextMatch()` | `YamaEngine/GameFramework/GameMode.cs` | 434 |
| `StartNextWave` | `WaveManager` | `WaveConfig? StartNextWave()` | `YamaEngine/GameFramework/GameMode.cs` | 108 |
| `StartRunning` | `Pawn` | `void StartRunning()` | `YamaEngine/GameFramework/Pawn.cs` | 251 |
| `State` | `SceneReal` | `SceneLifecycleState State` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 80 |
| `State` | `StreamingCell` | `CellState State` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 756 |
| `StaticMeshPath` | `Pawn` | `string StaticMeshPath` | `YamaEngine/GameFramework/Pawn.cs` | 146 |
| `StepCount` | `TweenNode` | `int StepCount` | `YamaEngine/GameFramework/TweenNode.cs` | 51 |
| `Stop` | `AnimationPlayerReal` | `void Stop()` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 296 |
| `Stop` | `TimerNode` | `void Stop()` | `YamaEngine/GameFramework/TimerNode.cs` | 96 |
| `Stop` | `TweenNode` | `void Stop()` | `YamaEngine/GameFramework/TweenNode.cs` | 124 |
| `StopFlying` | `Pawn` | `void StopFlying()` | `YamaEngine/GameFramework/Pawn.cs` | 264 |
| `StopJumping` | `Pawn` | `void StopJumping()` | `YamaEngine/GameFramework/Pawn.cs` | 242 |
| `StopRunning` | `Pawn` | `void StopRunning()` | `YamaEngine/GameFramework/Pawn.cs` | 254 |
| `Strategy` | `SceneStreamingReal` | `StreamingStrategy Strategy` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 815 |
| `StreamingCell` | `StreamingCell` | `StreamingCell(Vector3Int gridPos, Vector3 worldOrigin, float cellSize)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 770 |
| `SwimSpeed` | `Pawn` | `float SwimSpeed` | `YamaEngine/GameFramework/Pawn.cs` | 83 |
| `SyncFromPhysics` | `RigidbodyComponent` | `void SyncFromPhysics()` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 289 |
| `SyncToPhysics` | `RigidbodyComponent` | `void SyncToPhysics()` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 309 |
| `Tag` | `ComponentReal` | `string Tag` | `YamaEngine/GameFramework/GameObjectReal.cs` | 43 |
| `Tag` | `GameObjectReal` | `string Tag` | `YamaEngine/GameFramework/GameObjectReal.cs` | 628 |
| `TakeDamage` | `Pawn` | `virtual float TakeDamage(float damage, Actor instigator = null)` | `YamaEngine/GameFramework/Pawn.cs` | 269 |
| `Team` | `PlayerController` | `int Team` | `YamaEngine/GameFramework/Controller.cs` | 91 |
| `Team` | `PlayerStateData` | `int Team` | `YamaEngine/GameFramework/GameModeSystem.cs` | 424 |
| `TeamCount` | `GameMode` | `int TeamCount` | `YamaEngine/GameFramework/GameMode.cs` | 271 |
| `TeamWinnerIndex` | `GameMode` | `int TeamWinnerIndex` | `YamaEngine/GameFramework/GameMode.cs` | 286 |
| `Then` | `TweenNode` | `TweenNode Then()` | `YamaEngine/GameFramework/TweenNode.cs` | 86 |
| `TickEnabled` | `Actor` | `new bool TickEnabled` | `YamaEngine/GameFramework/Actor.cs` | 89 |
| `TickEnabled` | `ActorComponent` | `bool TickEnabled` | `YamaEngine/GameFramework/ActorComponent.cs` | 57 |
| `TickGroup` | `Actor` | `int TickGroup` | `YamaEngine/GameFramework/Actor.cs` | 92 |
| `Time` | `FloatKeyframe` | `float Time` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 34 |
| `Time` | `QuatKeyframeReal` | `float Time` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 93 |
| `Time` | `VectorKeyframeReal` | `float Time` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 84 |
| `TimeLeft` | `TimerNode` | `float TimeLeft` | `YamaEngine/GameFramework/TimerNode.cs` | 77 |
| `TimeLimit` | `GameState` | `float TimeLimit` | `YamaEngine/GameFramework/GameState.cs` | 71 |
| `TimeScale` | `TimerNode` | `float TimeScale` | `YamaEngine/GameFramework/TimerNode.cs` | 67 |
| `TimeoutCount` | `TimerNode` | `int TimeoutCount` | `YamaEngine/GameFramework/TimerNode.cs` | 80 |
| `TimerNode` | `TimerNode` | `TimerNode()` | `YamaEngine/GameFramework/TimerNode.cs` | 83 |
| `Timestamp` | `KillFeedEntry` | `float Timestamp` | `YamaEngine/GameFramework/GameModeSystem.cs` | 190 |
| `ToMatrix` | `Vector3MatrixExtensions` | `static Matrix4x4 ToMatrix(this Vector3 position)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 597 |
| `ToMatrix` | `Vector3MatrixExtensions` | `static Matrix4x4 ToMatrix(this Quaternion rotation)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 602 |
| `ToString` | `Actor` | `override string ToString()` | `YamaEngine/GameFramework/Actor.cs` | 391 |
| `ToString` | `ActorComponent` | `override string ToString()` | `YamaEngine/GameFramework/ActorComponent.cs` | 145 |
| `ToString` | `PlayerStart` | `override string ToString()` | `YamaEngine/GameFramework/PlayerStart.cs` | 107 |
| `ToString` | `Vector3Int` | `override string ToString()` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 793 |
| `TotalCount` | `GameObjectPool` | `int TotalCount` | `YamaEngine/GameFramework/GameObjectPool.cs` | 32 |
| `TotalEnemiesSpawned` | `WaveManager` | `int TotalEnemiesSpawned` | `YamaEngine/GameFramework/GameMode.cs` | 81 |
| `TotalScore` | `GameState` | `int TotalScore` | `YamaEngine/GameFramework/GameState.cs` | 82 |
| `TotalWaves` | `GameModeCoop` | `int TotalWaves` | `YamaEngine/GameFramework/GameModeSystem.cs` | 247 |
| `TotalWaves` | `WaveManager` | `int TotalWaves` | `YamaEngine/GameFramework/GameMode.cs` | 154 |
| `Transform` | `GameObjectReal` | `TransformReal Transform` | `YamaEngine/GameFramework/GameObjectReal.cs` | 656 |
| `TransformDirection` | `TransformReal` | `Vector3 TransformDirection(Vector3 localDirection)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 384 |
| `TransformPoint` | `TransformReal` | `Vector3 TransformPoint(Vector3 localPoint)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 376 |
| `TransformReal` | `TransformReal` | `TransformReal()` | `YamaEngine/GameFramework/GameObjectReal.cs` | 300 |
| `TransformVector` | `TransformReal` | `Vector3 TransformVector(Vector3 localVector)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 392 |
| `Translate` | `TransformReal` | `void Translate(Vector3 translation, Space relativeTo = Space.Local)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 331 |
| `TriggerAction` | `InputComponent` | `void TriggerAction(string actionName)` | `YamaEngine/GameFramework/Pawn.cs` | 360 |
| `TriggerAction` | `PlayerInputComponent` | `void TriggerAction(string actionName, float value)` | `YamaEngine/GameFramework/GameModeSystem.cs` | 472 |
| `TriggerAxis` | `InputComponent` | `void TriggerAxis(string axisName, float value)` | `YamaEngine/GameFramework/Pawn.cs` | 367 |
| `TriggerAxis` | `PlayerInputComponent` | `void TriggerAxis(string axisName, Vector2 value)` | `YamaEngine/GameFramework/GameModeSystem.cs` | 479 |
| `TweenCallback` | `TweenNode` | `TweenNode TweenCallback(Action callback, float waitDuration = 0f)` | `YamaEngine/GameFramework/TweenNode.cs` | 70 |
| `TweenFloat` | `TweenNode` | `TweenNode TweenFloat(Action<float> setter, float from, float to, float duration,` | `YamaEngine/GameFramework/TweenNode.cs` | 62 |
| `Type` | `AnimationTrack` | `AnimationTrackType Type` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 46 |
| `Type` | `SpectatorMode` | `SpectatorType Type` | `YamaEngine/GameFramework/GameModeSystem.cs` | 492 |
| `Type` | `VectorAnimationTrack` | `AnimationTrackType Type` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 104 |
| `UnPossess` | `Controller` | `virtual void UnPossess()` | `YamaEngine/GameFramework/Controller.cs` | 43 |
| `UnloadAll` | `SceneStreamingReal` | `void UnloadAll()` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 1058 |
| `UnloadCell` | `SceneStreamingReal` | `bool UnloadCell(int x, int y, int z)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 879 |
| `UnloadRadius` | `SceneStreamingReal` | `float UnloadRadius` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 809 |
| `UnloadScene` | `SceneManagerReal` | `void UnloadScene(SceneReal scene)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 388 |
| `Up` | `TransformReal` | `Vector3 Up` | `YamaEngine/GameFramework/GameObjectReal.cs` | 270 |
| `Update` | `AnimationPlayerReal` | `override void Update(float dt)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 333 |
| `Update` | `ComponentReal` | `virtual void Update(float dt)` | `YamaEngine/GameFramework/GameObjectReal.cs` | 69 |
| `Update` | `GameMode` | `virtual void Update(float deltaTime)` | `YamaEngine/GameFramework/GameMode.cs` | 742 |
| `Update` | `GameModeCoop` | `override void Update(float deltaTime)` | `YamaEngine/GameFramework/GameModeSystem.cs` | 285 |
| `Update` | `GameModeDeathmatch` | `override void Update(float deltaTime)` | `YamaEngine/GameFramework/GameModeSystem.cs` | 131 |
| `Update` | `TimerNode` | `override void Update(float deltaTime)` | `YamaEngine/GameFramework/TimerNode.cs` | 102 |
| `Update` | `TweenNode` | `override void Update(float deltaTime)` | `YamaEngine/GameFramework/TweenNode.cs` | 141 |
| `UpdateStreaming` | `SceneStreamingReal` | `void UpdateStreaming()` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 900 |
| `UpdateWaves` | `GameMode` | `virtual void UpdateWaves(float deltaTime)` | `YamaEngine/GameFramework/GameMode.cs` | 636 |
| `UseGravity` | `RigidbodyComponent` | `bool UseGravity` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 37 |
| `Value` | `FloatKeyframe` | `float Value` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 35 |
| `Value` | `QuatKeyframeReal` | `Quaternion Value` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 94 |
| `Value` | `ValueChangedArgs` | `float Value` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 406 |
| `Value` | `VectorKeyframeReal` | `Vector3 Value` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 85 |
| `ValueChangedArgs` | `ValueChangedArgs` | `ValueChangedArgs(string property, float value)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 407 |
| `Vector3Int` | `Vector3Int` | `Vector3Int(int x, int y, int z)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 787 |
| `VectorAnimationTrack` | `VectorAnimationTrack` | `VectorAnimationTrack(AnimationTrackType type)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 107 |
| `VectorKeyframeReal` | `VectorKeyframeReal` | `VectorKeyframeReal()` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 86 |
| `VectorKeyframeReal` | `VectorKeyframeReal` | `VectorKeyframeReal(float time, Vector3 value)` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 87 |
| `VectorTracks` | `AnimationResource` | `List<VectorAnimationTrack> VectorTracks` | `YamaEngine/GameFramework/AnimationPlayerReal.cs` | 171 |
| `Velocity` | `RigidbodyComponent` | `Vector3 Velocity` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 40 |
| `VerticalVelocity` | `Pawn` | `float VerticalVelocity` | `YamaEngine/GameFramework/Pawn.cs` | 107 |
| `Vertices` | `MeshColliderComponent` | `PhysicsVector3[]? Vertices` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 610 |
| `VictimName` | `KillFeedEntry` | `string VictimName` | `YamaEngine/GameFramework/GameModeSystem.cs` | 187 |
| `VictimTeam` | `KillFeedEntry` | `int VictimTeam` | `YamaEngine/GameFramework/GameModeSystem.cs` | 188 |
| `ViewBlendDuration` | `PlayerController` | `float ViewBlendDuration` | `YamaEngine/GameFramework/Controller.cs` | 105 |
| `ViewBlendTime` | `PlayerController` | `float ViewBlendTime` | `YamaEngine/GameFramework/Controller.cs` | 102 |
| `ViewTarget` | `PlayerController` | `Actor ViewTarget` | `YamaEngine/GameFramework/Controller.cs` | 99 |
| `ViewerPosition` | `SceneStreamingReal` | `Vector3 ViewerPosition` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 824 |
| `WaitTime` | `TimerNode` | `float WaitTime` | `YamaEngine/GameFramework/TimerNode.cs` | 33 |
| `WakeUp` | `RigidbodyComponent` | `void WakeUp()` | `YamaEngine/GameFramework/PhysicsComponents.cs` | 419 |
| `WalkSpeed` | `Pawn` | `float WalkSpeed` | `YamaEngine/GameFramework/Pawn.cs` | 74 |
| `WaveIndex` | `WaveDefinition` | `int WaveIndex` | `YamaEngine/GameFramework/GameModeSystem.cs` | 201 |
| `WaveManager` | `GameMode` | `WaveManager WaveManager` | `YamaEngine/GameFramework/GameMode.cs` | 243 |
| `WaveNumber` | `WaveConfig` | `int WaveNumber` | `YamaEngine/GameFramework/GameMode.cs` | 50 |
| `WaveSystemEnabled` | `GameMode` | `bool WaveSystemEnabled` | `YamaEngine/GameFramework/GameMode.cs` | 246 |
| `WaveTimer` | `WaveManager` | `float WaveTimer` | `YamaEngine/GameFramework/GameMode.cs` | 90 |
| `WaveTransitionDelay` | `GameModeCoop` | `float WaveTransitionDelay` | `YamaEngine/GameFramework/GameModeSystem.cs` | 250 |
| `Waves` | `GameModeCoop` | `List<WaveDefinition> Waves` | `YamaEngine/GameFramework/GameModeSystem.cs` | 241 |
| `Waves` | `WaveManager` | `List<WaveConfig> Waves` | `YamaEngine/GameFramework/GameMode.cs` | 72 |
| `WeaponName` | `KillFeedEntry` | `string WeaponName` | `YamaEngine/GameFramework/GameModeSystem.cs` | 189 |
| `WinCondition` | `GameMode` | `Func<bool>? WinCondition` | `YamaEngine/GameFramework/GameMode.cs` | 227 |
| `World` | `Actor` | `new GameplayWorld World` | `YamaEngine/GameFramework/Actor.cs` | 95 |
| `WorldGravity` | `Pawn` | `float WorldGravity` | `YamaEngine/GameFramework/Pawn.cs` | 92 |
| `WorldPosition` | `SceneComponent` | `Vector3 WorldPosition` | `YamaEngine/EngineSubsystemScaffold.cs` | 176 |
| `WorldRotation` | `SceneComponent` | `Quaternion WorldRotation` | `YamaEngine/EngineSubsystemScaffold.cs` | 177 |
| `WorldRotation` | `TransformReal` | `Quaternion WorldRotation` | `YamaEngine/GameFramework/GameObjectReal.cs` | 190 |
| `WorldScale` | `SceneComponent` | `Vector3 WorldScale` | `YamaEngine/EngineSubsystemScaffold.cs` | 178 |
| `WorldToLocalMatrix` | `TransformReal` | `Matrix4x4 WorldToLocalMatrix` | `YamaEngine/GameFramework/GameObjectReal.cs` | 240 |
| `Z` | `Vector3Int` | `int X, Y, Z` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 786 |
| `arg` | `DeferredCallQueue` | `static void CallDeferred<T>(Action<T> action, T arg)` | `YamaEngine/GameFramework/DeferredCallQueue.cs` | 44 |
| `new` | `Actor` | `new T AddComponent<T>() where T : ActorComponent, new()` | `YamaEngine/GameFramework/Actor.cs` | 224 |
| `new` | `GameObjectReal` | `T AddComponent<T>() where T : ComponentReal, new()` | `YamaEngine/GameFramework/GameObjectReal.cs` | 823 |
| `new` | `TweenNode` | `List<ParallelAction> ParallelActions = new()` | `YamaEngine/GameFramework/TweenNode.cs` | 230 |
| `operator` | `Vector3Int` | `static bool operator ==(Vector3Int a, Vector3Int b)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 791 |
| `operator` | `Vector3Int` | `static bool operator !=(Vector3Int a, Vector3Int b)` | `YamaEngine/GameFramework/SceneManagementReal.cs` | 792 |
