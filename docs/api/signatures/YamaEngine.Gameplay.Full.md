# 签名倒排索引 · `YamaEngine.Gameplay.Full`

> 304 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 304 |
| 不同成员名 | 263 |
| 涉及类型 | 20 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Acceleration` | `GMovementComponent` | `float Acceleration` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 290 |
| `Action` | `GInputBinding` | `Action<float> Action` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1075 |
| `ActionName` | `GInputBinding` | `string ActionName` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1074 |
| `ActorCount` | `GGameWorld` | `int ActorCount` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2237 |
| `ActorName` | `GActor` | `string ActorName` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 600 |
| `Actors` | `GGameWorld` | `IReadOnlyList<GActor> Actors` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2234 |
| `ActualDamage` | `GDamageEvent` | `float ActualDamage` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1591 |
| `AddMovementInput` | `GMovementComponent` | `void AddMovementInput(Vector3 worldDirection, float scale = 1f)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 321 |
| `AddMovementInput` | `GPawn` | `void AddMovementInput(Vector3 worldDirection, float scale = 1f)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 942 |
| `AddPlayer` | `GGameState` | `void AddPlayer(GPlayerState playerState)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1506 |
| `AddScore` | `GGameMode` | `virtual void AddScore(int amount, GPlayerController? scorer = null)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2140 |
| `AddScore` | `GPlayerState` | `void AddScore(int amount)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1329 |
| `AddTag` | `GActor` | `void AddTag(string tag)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 609 |
| `AddTeamScore` | `GGameState` | `void AddTeamScore(int teamId, int amount)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1541 |
| `AddTotalScore` | `GGameState` | `void AddTotalScore(int amount)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1549 |
| `AllowSpectators` | `GGameMode` | `bool AllowSpectators` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1927 |
| `ApplicableDamageType` | `GDamageModifier` | `GDamageType? ApplicableDamageType` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1663 |
| `Apply` | `GDamageModifier` | `float Apply(float damage, GDamageType type)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1669 |
| `ApplyDamage` | `DamageSystem` | `static float ApplyDamage(GActor target, GDamageEvent damageEvent)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1772 |
| `ApplyDamage` | `DamageSystem` | `static float ApplyDamage(` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1809 |
| `ApplyDamage` | `GHealthComponent` | `float ApplyDamage(float rawDamage, GDamageType type, GActor? instigator)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 520 |
| `ApplyRadialDamage` | `DamageSystem` | `static List<(GActor target, float damage)> ApplyRadialDamage(` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1828 |
| `ArmorAbsorptionRatio` | `GHealthComponent` | `float ArmorAbsorptionRatio` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 490 |
| `ArmorDurability` | `GArmorComponent` | `float ArmorDurability` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1692 |
| `Assists` | `GPlayerState` | `int Assists` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1288 |
| `AttachToActor` | `GActor` | `void AttachToActor(GActor? parentActor, string? socketName = null)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 766 |
| `BaseArmor` | `GArmorComponent` | `float BaseArmor` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1686 |
| `BaseDamage` | `GDamageEvent` | `float BaseDamage` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1588 |
| `BindAction` | `GPlayerController` | `void BindAction(string actionName, Action<float> action)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1150 |
| `BindAxis` | `GPlayerController` | `void BindAxis(string axisName, Action<float> action)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1157 |
| `BoxExtent` | `GCollisionShape` | `Vector3 BoxExtent` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 416 |
| `CalculateReducedDamage` | `GArmorComponent` | `float CalculateReducedDamage(float damage, GDamageType type)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1725 |
| `CallRpc` | `GPlayerController` | `void CallRpc(GRpcCall rpc, params object?[] args)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1204 |
| `CameraFOV` | `GPlayerController` | `float CameraFOV` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1137 |
| `CameraOffset` | `GPlayerController` | `Vector3 CameraOffset` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1140 |
| `CanBePossessed` | `GPawn` | `bool CanBePossessed` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 934 |
| `CapsuleHalfHeight` | `GCollisionShape` | `float CapsuleHalfHeight` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 413 |
| `CapsuleRadius` | `GCollisionShape` | `float CapsuleRadius` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 410 |
| `CheckWinCondition` | `GGameMode` | `virtual int? CheckWinCondition()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2169 |
| `Children` | `GActor` | `IReadOnlyList<GActor> Children` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 669 |
| `CollisionChannel` | `GCollisionShape` | `GCollisionChannel CollisionChannel` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 419 |
| `CollisionComponent` | `GPawn` | `GCollisionComponent CollisionComponent` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 910 |
| `ComponentCount` | `GActor` | `int ComponentCount` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 677 |
| `ComponentName` | `GActorComponent` | `string ComponentName` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 189 |
| `ComponentTickEnabled` | `GActorComponent` | `bool ComponentTickEnabled` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 195 |
| `Components` | `GActor` | `IReadOnlyList<GActorComponent> Components` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 674 |
| `ConsumeMovementInput` | `GPawn` | `Vector3 ConsumeMovementInput()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 951 |
| `CountdownTime` | `GGameMode` | `float CountdownTime` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1921 |
| `Create` | `GDamageEvent` | `static GDamageEvent Create(` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1626 |
| `CreateBridgedWorld` | `GPawnBridgeComponent` | `static GGameWorld CreateBridgedWorld()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2514 |
| `CreatePawnBridge` | `GPawnBridgeComponent` | `static GPawnBridgeComponent CreatePawnBridge(` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2503 |
| `CreatePlayerState` | `GGameMode` | `virtual GPlayerState CreatePlayerState(string playerName, int playerId)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2010 |
| `CriticalMultiplier` | `GDamageEvent` | `float CriticalMultiplier` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1615 |
| `CurrentAcceleration` | `GMovementComponent` | `Vector3 CurrentAcceleration` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 305 |
| `CurrentArmor` | `GArmorComponent` | `float CurrentArmor` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1689 |
| `CurrentArmor` | `GHealthComponent` | `float CurrentArmor` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 487 |
| `CurrentController` | `GPawn` | `GController? CurrentController` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 886 |
| `CurrentDurability` | `GArmorComponent` | `float CurrentDurability` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1695 |
| `CurrentHealth` | `GHealthComponent` | `float CurrentHealth` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 481 |
| `DamageDirection` | `GDamageEvent` | `Vector3 DamageDirection` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1609 |
| `DamageMultiplier` | `GDamageModifier` | `float DamageMultiplier` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1654 |
| `DamageTakenDelegate` | `GCollisionChannel` | `delegate void DamageTakenDelegate(float damage, GDamageType type, GActor? instigator)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 153 |
| `DamageType` | `GDamageEvent` | `GDamageType DamageType` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1594 |
| `DeathDelegate` | `GCollisionChannel` | `delegate void DeathDelegate(GActor? killer, GActor? victim)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 156 |
| `Deaths` | `GPlayerState` | `int Deaths` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1285 |
| `Deceleration` | `GMovementComponent` | `float Deceleration` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 293 |
| `DefaultPawnFactory` | `GGameMode` | `Func<GPawn> DefaultPawnFactory` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1886 |
| `Destroy` | `GActor` | `void Destroy()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 792 |
| `DestroyActor` | `GGameWorld` | `void DestroyActor(GActor actor)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2333 |
| `DestroyComponent` | `GActorComponent` | `virtual void DestroyComponent()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 231 |
| `DetachFromActor` | `GActor` | `void DetachFromActor()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 786 |
| `DispatchActionInput` | `GGameWorld` | `void DispatchActionInput(string actionName, float value = 1f)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2366 |
| `DispatchMovementInput` | `GGameWorld` | `void DispatchMovementInput(Vector3 direction, float scale = 1f)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2360 |
| `EndMatch` | `GGameMode` | `virtual void EndMatch(string reason = "")` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2085 |
| `EndReason` | `GGameMode` | `string EndReason` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1938 |
| `FindActorByName` | `GGameWorld` | `GActor? FindActorByName(string name)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2293 |
| `FindActorsByTag` | `GGameWorld` | `IEnumerable<GActor> FindActorsByTag(string tag)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2301 |
| `FindPlayerById` | `GGameState` | `GPlayerState? FindPlayerById(int playerId)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1525 |
| `FlatReduction` | `GDamageModifier` | `float FlatReduction` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1657 |
| `FunctionName` | `GRpcCall` | `string FunctionName` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1091 |
| `GActor` | `GActor` | `GActor()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 692 |
| `GActor` | `GGameWorld` | `T RegisterActor<T>(T actor) where T : GActor` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2259 |
| `GActor` | `GGameWorld` | `T? FindActor<T>() where T : GActor` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2285 |
| `GActor` | `GGameWorld` | `IEnumerable<T> FindActors<T>() where T : GActor` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2308 |
| `GActorComponent` | `GActor` | `T AttachComponent<T>(T component) where T : GActorComponent` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 714 |
| `GActorComponent` | `GActor` | `T? GetComponent<T>() where T : GActorComponent` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 746 |
| `GActorComponent` | `GActor` | `IEnumerable<T> GetComponents<T>() where T : GActorComponent` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 754 |
| `GActorComponent` | `GActor` | `bool HasComponent<T>() where T : GActorComponent` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 761 |
| `GArmorComponent` | `GArmorComponent` | `GArmorComponent()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1706 |
| `GCollisionComponent` | `GCollisionShape` | `GCollisionComponent()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 439 |
| `GDamageEvent` | `GDamageEvent` | `GDamageEvent()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1620 |
| `GGameMode` | `GGameMode` | `GGameMode()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1965 |
| `GGameState` | `GGameState` | `GGameState()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1455 |
| `GGameWorld` | `GGameWorld` | `GGameWorld(GGameMode? gameMode = null)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2250 |
| `GHealthComponent` | `GHealthComponent` | `GHealthComponent()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 507 |
| `GInputBinding` | `GInputBinding` | `GInputBinding(string actionName, Action<float> action, bool isAxis = false)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1078 |
| `GMovementComponent` | `GMovementComponent` | `GMovementComponent()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 315 |
| `GPawn` | `GPawn` | `GPawn()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 966 |
| `GPawnBridgeComponent` | `GPawnBridgeComponent` | `GPawnBridgeComponent()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2490 |
| `GPlayerController` | `GPlayerController` | `GPlayerController()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1142 |
| `GPlayerState` | `GPlayerState` | `GPlayerState()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1322 |
| `GRpcCall` | `GRpcCall` | `GRpcCall(string functionName, GRpcMode mode, bool reliable = true)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1095 |
| `GameMode` | `GGameWorld` | `GGameMode GameMode` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2225 |
| `GameState` | `GGameMode` | `GGameState? GameState` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1904 |
| `GameState` | `GGameWorld` | `GGameState? GameState` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2246 |
| `GameStateFactory` | `GGameMode` | `Func<GGameState> GameStateFactory` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1894 |
| `GetWorldCenter` | `GCollisionShape` | `Vector3 GetWorldCenter()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 445 |
| `GetWorldMatrix` | `GActor` | `Matrix4x4 GetWorldMatrix()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 642 |
| `GravityScale` | `GMovementComponent` | `float GravityScale` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 296 |
| `HandleActionInput` | `GPlayerController` | `void HandleActionInput(string actionName)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1187 |
| `HandleMovementInput` | `GPlayerController` | `void HandleMovementInput(Vector3 direction, float scale = 1f)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1180 |
| `HasBegunPlay` | `GActorComponent` | `bool HasBegunPlay` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 204 |
| `HasMatchEnded` | `GGameMode` | `bool HasMatchEnded` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1941 |
| `HasTag` | `GActor` | `bool HasTag(string tag)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 606 |
| `Heal` | `DamageSystem` | `static float Heal(GActor target, float amount, GActor? instigator = null)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1820 |
| `HealthComponent` | `GPawn` | `GHealthComponent HealthComponent` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 922 |
| `HitLocation` | `GDamageEvent` | `Vector3 HitLocation` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1603 |
| `HitNormal` | `GDamageEvent` | `Vector3 HitNormal` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1606 |
| `Id` | `GActor` | `Guid Id` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 597 |
| `Id` | `GActorComponent` | `Guid Id` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 186 |
| `Initialize` | `GActor` | `virtual void Initialize()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 697 |
| `Initialize` | `GGameMode` | `override void Initialize()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1971 |
| `InputBindings` | `GPlayerController` | `IReadOnlyDictionary<string, GInputBinding> InputBindings` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1117 |
| `InputBlocked` | `GPlayerController` | `bool InputBlocked` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1114 |
| `Instigator` | `GDamageEvent` | `GActor? Instigator` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1597 |
| `InstigatorController` | `GDamageEvent` | `GController? InstigatorController` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1600 |
| `Intersects` | `GCollisionShape` | `bool Intersects(GCollisionComponent other)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 452 |
| `IsActive` | `GDamageModifier` | `bool IsActive` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1666 |
| `IsAxis` | `GInputBinding` | `bool IsAxis` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1076 |
| `IsCritical` | `GDamageEvent` | `bool IsCritical` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1612 |
| `IsDead` | `GHealthComponent` | `bool IsDead` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 493 |
| `IsDestroyed` | `GActor` | `bool IsDestroyed` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 658 |
| `IsGrounded` | `GMovementComponent` | `bool IsGrounded` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 308 |
| `IsInvulnerable` | `GHealthComponent` | `bool IsInvulnerable` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 496 |
| `IsJumping` | `GMovementComponent` | `bool IsJumping` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 311 |
| `IsLocalPlayer` | `GPlayerController` | `bool IsLocalPlayer` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1129 |
| `IsReady` | `GPlayerState` | `bool IsReady` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1299 |
| `IsRegistered` | `GActorComponent` | `bool IsRegistered` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 201 |
| `IsReplicated` | `GActor` | `bool IsReplicated` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 685 |
| `IsReplicated` | `GActorComponent` | `bool IsReplicated` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 207 |
| `IsStarted` | `GGameWorld` | `bool IsStarted` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2243 |
| `Jump` | `GMovementComponent` | `bool Jump()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 329 |
| `Jump` | `GPawn` | `virtual bool Jump()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 959 |
| `JumpVelocity` | `GMovementComponent` | `float JumpVelocity` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 299 |
| `KDA` | `GPlayerState` | `float KDA` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1291 |
| `Kills` | `GPlayerState` | `int Kills` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1282 |
| `LifecyclePhase` | `GActor` | `GLifecyclePhase LifecyclePhase` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 652 |
| `LocalPlayerController` | `GGameWorld` | `GPlayerController? LocalPlayerController` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2228 |
| `LocalPlayerPawn` | `GGameWorld` | `GPawn? LocalPlayerPawn` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2231 |
| `Login` | `GGameMode` | `virtual GPlayerController? Login(string playerName, int playerId)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1994 |
| `LoginPlayer` | `GGameWorld` | `GPlayerController? LoginPlayer(string playerName, int playerId = 0)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2342 |
| `Logout` | `GGameMode` | `virtual void Logout(GPlayerController playerController)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2039 |
| `MatchState` | `GGameState` | `GMatchState MatchState` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1390 |
| `MatchStateChangedDelegate` | `GCollisionChannel` | `delegate void MatchStateChangedDelegate(GMatchState oldState, GMatchState newState)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 150 |
| `MatchTime` | `GGameState` | `float MatchTime` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1408 |
| `MatchTimeLimit` | `GGameMode` | `float MatchTimeLimit` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1924 |
| `MaxArmor` | `GHealthComponent` | `float MaxArmor` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 484 |
| `MaxHealth` | `GHealthComponent` | `float MaxHealth` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 478 |
| `MaxMatchTime` | `GGameState` | `float MaxMatchTime` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1411 |
| `MaxMoveSpeed` | `GMovementComponent` | `float MaxMoveSpeed` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 287 |
| `MaxPlayers` | `GGameMode` | `int MaxPlayers` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1915 |
| `MaxPlayers` | `GGameState` | `int MaxPlayers` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1435 |
| `MinPlayersToStart` | `GGameMode` | `int MinPlayersToStart` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1918 |
| `Mode` | `GRpcCall` | `GRpcMode Mode` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1092 |
| `ModifierName` | `GDamageModifier` | `string ModifierName` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1651 |
| `MoveSpeed` | `GMovementComponent` | `float MoveSpeed` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 284 |
| `MovementComponent` | `GPawn` | `GMovementComponent MovementComponent` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 898 |
| `MovementMode` | `GMovementComponent` | `GMovementMode MovementMode` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 281 |
| `NetConnectionId` | `GPlayerController` | `int NetConnectionId` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1126 |
| `NetRole` | `GActor` | `GNetRole NetRole` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 682 |
| `NetRole` | `GActorComponent` | `GNetRole NetRole` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 210 |
| `OnArmorBroken` | `GArmorComponent` | `event Action? OnArmorBroken` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1701 |
| `OnArmorRepaired` | `GArmorComponent` | `event Action? OnArmorRepaired` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1704 |
| `OnBeginPlay` | `GActor` | `virtual void OnBeginPlay()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 861 |
| `OnBeginPlay` | `GActorComponent` | `virtual void OnBeginPlay()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 265 |
| `OnBeginPlay` | `GArmorComponent` | `override void OnBeginPlay()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1718 |
| `OnBeginPlay` | `GHealthComponent` | `override void OnBeginPlay()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 513 |
| `OnDamageTaken` | `GHealthComponent` | `event DamageTakenDelegate? OnDamageTaken` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 499 |
| `OnDeath` | `GHealthComponent` | `event DeathDelegate? OnDeath` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 502 |
| `OnDeath` | `GPlayerState` | `event Action? OnDeath` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1318 |
| `OnEndPlay` | `GActor` | `virtual void OnEndPlay()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 867 |
| `OnEndPlay` | `GActorComponent` | `virtual void OnEndPlay()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 267 |
| `OnHealthChanged` | `GHealthComponent` | `event Action<float, float>? OnHealthChanged` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 505 |
| `OnHit` | `GCollisionShape` | `event Action<GCollisionComponent, GCollisionComponent, Vector3, Vector3>? OnHit` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 431 |
| `OnInit` | `GActor` | `virtual void OnInit()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 858 |
| `OnKill` | `GPlayerState` | `event Action? OnKill` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1315 |
| `OnMatchEnded` | `GGameMode` | `event Action<string>? OnMatchEnded` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1958 |
| `OnMatchEnded` | `GGameState` | `event Action<string>? OnMatchEnded` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1451 |
| `OnMatchStarted` | `GGameMode` | `event Action? OnMatchStarted` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1955 |
| `OnMatchStateChanged` | `GGameState` | `event MatchStateChangedDelegate? OnMatchStateChanged` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1403 |
| `OnOverlapBegin` | `GCollisionShape` | `event Action<GCollisionComponent, GCollisionComponent>? OnOverlapBegin` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 434 |
| `OnOverlapEnd` | `GCollisionShape` | `event Action<GCollisionComponent, GCollisionComponent>? OnOverlapEnd` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 437 |
| `OnPawnDeath` | `GController` | `virtual void OnPawnDeath(GPawn pawn)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1053 |
| `OnPlayerJoined` | `GGameMode` | `event Action<GPlayerController>? OnPlayerJoined` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1949 |
| `OnPlayerJoined` | `GGameState` | `event PlayerJoinedDelegate? OnPlayerJoined` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1445 |
| `OnPlayerLeft` | `GGameMode` | `event Action<GPlayerController>? OnPlayerLeft` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1952 |
| `OnPlayerLeft` | `GGameState` | `event PlayerLeftDelegate? OnPlayerLeft` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1448 |
| `OnPlayerLogin` | `GGameMode` | `event Action<string, GLoginResult>? OnPlayerLogin` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1946 |
| `OnPossess` | `GController` | `virtual void OnPossess(GPawn pawn)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1061 |
| `OnPossess` | `GPlayerController` | `override void OnPossess(GPawn pawn)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1245 |
| `OnPossessed` | `GPawn` | `virtual void OnPossessed(GController controller)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 989 |
| `OnRegister` | `GActorComponent` | `virtual void OnRegister()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 263 |
| `OnScoreChanged` | `GGameMode` | `event Action<int, int>? OnScoreChanged` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1961 |
| `OnScoreChanged` | `GPlayerState` | `event Action<int, int>? OnScoreChanged` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1312 |
| `OnTick` | `GActor` | `virtual void OnTick(float deltaTime)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 864 |
| `OnTick` | `GActorComponent` | `virtual void OnTick(float deltaTime)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 266 |
| `OnTick` | `GGameMode` | `override void OnTick(float deltaTime)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2189 |
| `OnTick` | `GGameState` | `override void OnTick(float deltaTime)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1562 |
| `OnTick` | `GMovementComponent` | `override void OnTick(float deltaTime)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 338 |
| `OnTick` | `GPawn` | `override void OnTick(float deltaTime)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 992 |
| `OnTick` | `GPawnBridgeComponent` | `override void OnTick(float deltaTime)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2495 |
| `OnTransformChanged` | `GActor` | `virtual void OnTransformChanged()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 870 |
| `OnTransformSync` | `GPawnBridgeComponent` | `Action<Vector3, Quaternion>? OnTransformSync` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2488 |
| `OnUnPossess` | `GController` | `virtual void OnUnPossess(GPawn pawn)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1062 |
| `OnUnpossessed` | `GPawn` | `virtual void OnUnpossessed(GController? controller)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 990 |
| `OnUnregister` | `GActorComponent` | `virtual void OnUnregister()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 264 |
| `Owner` | `GActorComponent` | `GActor? Owner` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 192 |
| `Parent` | `GActor` | `GActor? Parent` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 666 |
| `Pawn` | `GPlayerState` | `GPawn? Pawn` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1304 |
| `PawnResponse` | `GCollisionShape` | `GCollisionResponse PawnResponse` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 422 |
| `PendingMovementInput` | `GPawn` | `Vector3 PendingMovementInput` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 939 |
| `Ping` | `GPlayerController` | `int Ping` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1132 |
| `Ping` | `GPlayerState` | `int Ping` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1296 |
| `PlayerController` | `GPlayerState` | `GPlayerController? PlayerController` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1307 |
| `PlayerControllerFactory` | `GGameMode` | `Func<GPlayerController> PlayerControllerFactory` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1890 |
| `PlayerCount` | `GGameState` | `int PlayerCount` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1432 |
| `PlayerId` | `GPlayerState` | `int PlayerId` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1271 |
| `PlayerJoinedDelegate` | `GCollisionChannel` | `delegate void PlayerJoinedDelegate(GPlayerController player)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 159 |
| `PlayerLeftDelegate` | `GCollisionChannel` | `delegate void PlayerLeftDelegate(GPlayerController player)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 160 |
| `PlayerName` | `GPlayerState` | `string PlayerName` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1268 |
| `PlayerState` | `GController` | `GPlayerState? PlayerState` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1022 |
| `PlayerStateFactory` | `GGameMode` | `Func<GPlayerState> PlayerStateFactory` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1898 |
| `Position` | `GActor` | `Vector3 Position` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 621 |
| `Possess` | `GController` | `virtual void Possess(GPawn pawn)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1025 |
| `PossessedBy` | `GPawn` | `virtual void PossessedBy(GController controller)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 972 |
| `PossessedPawn` | `GController` | `GPawn? PossessedPawn` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1019 |
| `PostLogin` | `GGameMode` | `virtual void PostLogin(GPlayerController playerController)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2020 |
| `PreLogin` | `GGameMode` | `virtual GLoginResult PreLogin(string playerName, int playerId)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1980 |
| `PreviousController` | `GPawn` | `GController? PreviousController` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 889 |
| `Priority` | `GDamageModifier` | `int Priority` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1660 |
| `ProcessInputEvent` | `GPlayerController` | `void ProcessInputEvent(string actionName, float value)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1170 |
| `RecordAssist` | `GPlayerState` | `void RecordAssist()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1359 |
| `RecordDeath` | `GPlayerState` | `void RecordDeath()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1352 |
| `RecordKill` | `GGameMode` | `virtual void RecordKill(GPlayerController killer, GPlayerController victim)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2159 |
| `RecordKill` | `GPlayerState` | `void RecordKill()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1345 |
| `RegisterComponent` | `GActorComponent` | `virtual void RegisterComponent()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 215 |
| `RegisterRpcHandler` | `GPlayerController` | `void RegisterRpcHandler(string functionName, Action<object?> handler)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1196 |
| `Reliable` | `GRpcCall` | `bool Reliable` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1093 |
| `RemainingTime` | `GGameState` | `float RemainingTime` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1414 |
| `RemoteRole` | `GActor` | `GNetRole RemoteRole` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 688 |
| `RemoveComponent` | `GActor` | `bool RemoveComponent(GActorComponent component)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 732 |
| `RemovePlayer` | `GGameState` | `void RemovePlayer(GPlayerState playerState)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1515 |
| `RemoveTag` | `GActor` | `bool RemoveTag(string tag)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 612 |
| `RepairArmor` | `GArmorComponent` | `void RepairArmor(float amount)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1748 |
| `ReplicatedState` | `GGameState` | `bool ReplicatedState` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1440 |
| `ResetArmor` | `GArmorComponent` | `void ResetArmor()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1757 |
| `ResetStats` | `GPlayerState` | `void ResetStats()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1365 |
| `Respawn` | `GHealthComponent` | `void Respawn()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 570 |
| `RestartMatch` | `GGameMode` | `virtual void RestartMatch()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2096 |
| `Rotation` | `GActor` | `Quaternion Rotation` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 628 |
| `Scale` | `GActor` | `Vector3 Scale` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 635 |
| `Score` | `GGameMode` | `int Score` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1935 |
| `Score` | `GPlayerState` | `int Score` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1279 |
| `ScoreToWin` | `GGameMode` | `int ScoreToWin` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1932 |
| `SetAborted` | `GGameState` | `void SetAborted()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1498 |
| `SetEnded` | `GGameState` | `void SetEnded(string reason = "")` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1491 |
| `SetHealth` | `GHealthComponent` | `void SetHealth(float health, float armor = -1f)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 561 |
| `SetInProgress` | `GGameState` | `void SetInProgress()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1471 |
| `SetPaused` | `GGameState` | `void SetPaused()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1477 |
| `SetReady` | `GGameState` | `void SetReady()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1464 |
| `SetResumed` | `GGameState` | `void SetResumed()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1484 |
| `SetScore` | `GPlayerState` | `void SetScore(int newScore)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1337 |
| `SetTeamScore` | `GGameState` | `void SetTeamScore(int teamId, int score)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1535 |
| `Shape` | `GCollisionShape` | `GCollisionShape Shape` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 404 |
| `Shutdown` | `GGameWorld` | `void Shutdown()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2422 |
| `SpawnDefaultPawnFor` | `GGameMode` | `virtual GPawn SpawnDefaultPawnFor(GPlayerController playerController)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2119 |
| `SphereRadius` | `GCollisionShape` | `float SphereRadius` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 407 |
| `Start` | `GGameWorld` | `void Start()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2374 |
| `StartCountdown` | `GGameMode` | `virtual void StartCountdown()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2060 |
| `StartMatch` | `GGameMode` | `virtual void StartMatch()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2066 |
| `Tags` | `GActor` | `HashSet<string> Tags` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 603 |
| `TeamId` | `GPlayerState` | `int TeamId` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1274 |
| `TeamScores` | `GGameState` | `Dictionary<int, int> TeamScores` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1421 |
| `Tick` | `GGameWorld` | `void Tick(float deltaTime)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2406 |
| `TickEnabled` | `GActor` | `bool TickEnabled` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 655 |
| `TickPriority` | `GActorComponent` | `int TickPriority` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 198 |
| `TimeSeconds` | `GGameWorld` | `float TimeSeconds` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2240 |
| `Timestamp` | `GDamageEvent` | `float Timestamp` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1618 |
| `TotalScore` | `GGameState` | `int TotalScore` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1424 |
| `TypeResistances` | `GArmorComponent` | `Dictionary<GDamageType, float> TypeResistances` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1698 |
| `UnPossess` | `GController` | `virtual void UnPossess()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1043 |
| `UnbindInput` | `GPlayerController` | `void UnbindInput(string actionName)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1164 |
| `Unpossessed` | `GPawn` | `virtual void Unpossessed()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 980 |
| `UnregisterActor` | `GGameWorld` | `bool UnregisterActor(GActor actor)` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2276 |
| `UnregisterComponent` | `GActorComponent` | `virtual void UnregisterComponent()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 223 |
| `Velocity` | `GMovementComponent` | `Vector3 Velocity` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 302 |
| `World` | `GActor` | `GGameWorld? World` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 661 |
| `WorldDynamicResponse` | `GCollisionShape` | `GCollisionResponse WorldDynamicResponse` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 428 |
| `WorldStaticResponse` | `GCollisionShape` | `GCollisionResponse WorldStaticResponse` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 425 |
| `new` | `GActor` | `T AddComponent<T>() where T : GActorComponent, new()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 707 |
| `new` | `GGameMode` | `readonly List<GPlayerController> PlayerControllers = new()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1907 |
| `new` | `GGameMode` | `readonly List<GPlayerState> PlayerStates = new()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1910 |
| `new` | `GGameState` | `readonly List<GPlayerState> Players = new()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1429 |
| `new` | `GGameWorld` | `T SpawnActor<T>(Vector3 position, T? template = null) where T : GActor, new()` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2315 |
