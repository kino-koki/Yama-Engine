# 签名倒排索引 · `YamaEngine.Core`

> 1373 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 1373 |
| 不同成员名 | 887 |
| 涉及类型 | 154 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AABBCenter` | `GeometryUtils` | `static Vector3 AABBCenter(Vector3 min, Vector3 max)` | `YamaEngine/Core/MathUtils.cs` | 390 |
| `AABBExtents` | `GeometryUtils` | `static Vector3 AABBExtents(Vector3 min, Vector3 max)` | `YamaEngine/Core/MathUtils.cs` | 393 |
| `Abs` | `MathUtils` | `static float Abs(float v)` | `YamaEngine/Core/MathUtils.cs` | 174 |
| `AccumulationFrames` | `PathTracerConfig` | `int AccumulationFrames = 256` | `YamaEngine/Core/EngineBootstrap.cs` | 657 |
| `Action` | `ThreadPoolStats` | `Func<object?> Action` | `YamaEngine/Core/ThreadPoolManager.cs` | 204 |
| `Activate` | `GameFeatureAction` | `abstract void Activate(GameFeaturesSubsystem subsystem)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 431 |
| `Activate` | `GameFeatureAction_AddComponent` | `override void Activate(GameFeaturesSubsystem subsystem)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 468 |
| `Activate` | `GameFeatureAction_InjectConfig` | `override void Activate(GameFeaturesSubsystem subsystem)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 637 |
| `Activate` | `GameFeatureAction_LoadAsset` | `override void Activate(GameFeaturesSubsystem subsystem)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 582 |
| `Activate` | `GameFeatureAction_RegisterSystem` | `override void Activate(GameFeaturesSubsystem subsystem)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 524 |
| `ActivateActions` | `GameFeature` | `List<GameFeatureAction> ActivateActions` | `YamaEngine/Core/GameFeaturesSystem.cs` | 207 |
| `ActivateActions` | `PluginManifest` | `List<PluginManifestAction> ActivateActions` | `YamaEngine/Core/GameFeaturesSystem.cs` | 103 |
| `ActivateDefaultFeatures` | `GameFeaturesSubsystem` | `void ActivateDefaultFeatures()` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1164 |
| `ActivateFeature` | `GameFeaturesSubsystem` | `bool ActivateFeature(string featureName)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1013 |
| `Active` | `SelectionSystem` | `Assets.SceneObject Active` | `YamaEngine/Core/EngineSystems.cs` | 374 |
| `ActiveCamera` | `EngineBootstrap` | `RenderCamera? ActiveCamera` | `YamaEngine/Core/EngineBootstrap.cs` | 487 |
| `ActiveCoroutineCount` | `CoroutineSystem` | `static int ActiveCoroutineCount` | `YamaEngine/Core/CoroutineSystem.cs` | 208 |
| `ActiveFeatureCount` | `GameFeaturesSubsystem` | `int ActiveFeatureCount` | `YamaEngine/Core/GameFeaturesSystem.cs` | 764 |
| `ActiveSubscriptions` | `EventBus` | `static int ActiveSubscriptions` | `YamaEngine/Core/EventBus.cs` | 121 |
| `Add` | `NativeList` | `void Add(T item)` | `YamaEngine/Core/NativeContainers.cs` | 52 |
| `Add` | `SmallBuffer` | `void Add(T item)` | `YamaEngine/Core/NativeContainers.cs` | 179 |
| `Add` | `SparseSet` | `void Add(int externalId, in T value)` | `YamaEngine/Core/NativeContainers.cs` | 333 |
| `Add` | `Token` | `Token Add(T item)` | `YamaEngine/Core/NativeContainers.cs` | 431 |
| `AddLog` | `LogEntry` | `void AddLog(string message, string level = "Info")` | `YamaEngine/Core/EngineSystems.cs` | 467 |
| `AddObject` | `EngineScene` | `void AddObject(SceneObject obj)` | `YamaEngine/Core/EngineCore.cs` | 99 |
| `AddPoint` | `Spline` | `int AddPoint(Vector3 pos)` | `YamaEngine/Core/SplinePath.cs` | 36 |
| `AddRange` | `NativeList` | `void AddRange(ReadOnlySpan<T> items)` | `YamaEngine/Core/NativeContainers.cs` | 60 |
| `AdvanceFrameIndex` | `RHIModule` | `int AdvanceFrameIndex()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 140 |
| `AgentHeight` | `NavMeshConfig` | `float AgentHeight = 2.0f` | `YamaEngine/Core/EngineBootstrap.cs` | 709 |
| `AgentMaxClimb` | `NavMeshConfig` | `float AgentMaxClimb = 0.9f` | `YamaEngine/Core/EngineBootstrap.cs` | 711 |
| `AgentMaxSlope` | `NavMeshConfig` | `float AgentMaxSlope = 45.0f` | `YamaEngine/Core/EngineBootstrap.cs` | 710 |
| `AgentRadius` | `NavMeshConfig` | `float AgentRadius = 0.5f` | `YamaEngine/Core/EngineBootstrap.cs` | 708 |
| `All` | `LocalePresets` | `static readonly IReadOnlyList<LocaleInfo> All = new[]` | `YamaEngine/Core/LocalizationSystem.cs` | 112 |
| `AllCommands` | `CheatManager` | `static IReadOnlyCollection<CheatCommand> AllCommands` | `YamaEngine/Core/CheatManager.cs` | 18 |
| `AllocatedMemoryMB` | `RuntimePerformance` | `long AllocatedMemoryMB` | `YamaEngine/Core/EngineSystems.cs` | 239 |
| `AngleBetween` | `MathUtils` | `static float AngleBetween(Vector3 from, Vector3 to)` | `YamaEngine/Core/MathUtils.cs` | 204 |
| `Animation` | `AnimationModule` | `AnimationSystem Animation` | `YamaEngine/Core/EngineRuntimeModules.cs` | 230 |
| `Animation` | `EngineBootstrap` | `AnimationSystem Animation` | `YamaEngine/Core/EngineBootstrap.cs` | 68 |
| `ApplicationName` | `BootstrapConfig` | `string ApplicationName` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 169 |
| `Arabic` | `LocalePresets` | `static readonly LocaleInfo Arabic =` | `YamaEngine/Core/LocalizationSystem.cs` | 108 |
| `ArrayLength` | `SerializedField` | `object? Value; public int ArrayLength` | `YamaEngine/Core/SerializationSystem.cs` | 19 |
| `AsSpan` | `NativeList` | `Span<T> AsSpan()` | `YamaEngine/Core/NativeContainers.cs` | 98 |
| `Aspect` | `ViewportCamera` | `float Aspect = 1.777f` | `YamaEngine/Core/EngineSystems.cs` | 276 |
| `AspectRatio` | `RenderCamera` | `float AspectRatio = 16.0f / 9.0f` | `YamaEngine/Core/EngineBootstrap.cs` | 759 |
| `AspectRatio` | `SceneCamera` | `float AspectRatio = 16f / 9f` | `YamaEngine/Core/EngineCore.cs` | 176 |
| `Assembly` | `GameFeaturePlugin` | `Assembly? Assembly` | `YamaEngine/Core/GameFeaturesSystem.cs` | 268 |
| `AssetDatabase` | `GameFeaturesSubsystem` | `object? AssetDatabase` | `YamaEngine/Core/GameFeaturesSystem.cs` | 737 |
| `AssetHandle` | `AssetHandle` | `AssetHandle(Guid guid, string typeName, string? debugName = null)` | `YamaEngine/Core/AssetHandle.cs` | 27 |
| `AssetLoadCallback` | `GameFeaturesSubsystem` | `Action<string, string, bool>? AssetLoadCallback` | `YamaEngine/Core/GameFeaturesSystem.cs` | 740 |
| `AssetRootPath` | `EngineConfig` | `string AssetRootPath = "Assets/"` | `YamaEngine/Core/EngineBootstrap.cs` | 592 |
| `AssetUnloadCallback` | `GameFeaturesSubsystem` | `Action<string>? AssetUnloadCallback` | `YamaEngine/Core/GameFeaturesSystem.cs` | 743 |
| `Assets` | `AssetModule` | `AssetDatabase Assets` | `YamaEngine/Core/EngineRuntimeModules.cs` | 181 |
| `Assets` | `EngineBootstrap` | `AssetDatabase Assets` | `YamaEngine/Core/EngineBootstrap.cs` | 74 |
| `Assets` | `EngineSystems` | `AssetDatabase Assets` | `YamaEngine/Core/EngineSystems.cs` | 31 |
| `Audio` | `EngineBootstrap` | `AdvancedAudioEngine Audio` | `YamaEngine/Core/EngineBootstrap.cs` | 77 |
| `Audio` | `WorldModule` | `AdvancedAudioEngine Audio` | `YamaEngine/Core/EngineRuntimeModules.cs` | 410 |
| `AudioBufferSize` | `BootstrapConfig` | `int AudioBufferSize` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 124 |
| `AudioSampleRate` | `BootstrapConfig` | `int AudioSampleRate` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 121 |
| `AudioTime` | `EnginePerformance` | `float AudioTime` | `YamaEngine/Core/EngineCore.cs` | 53 |
| `Author` | `PluginManifest` | `string Author` | `YamaEngine/Core/GameFeaturesSystem.cs` | 88 |
| `AutoRegister` | `EngineModuleAttribute` | `bool AutoRegister` | `YamaEngine/Core/EngineModule.cs` | 448 |
| `AutoRegisterFromAssembly` | `ModuleDiscovery` | `static void AutoRegisterFromAssembly(Assembly? assembly = null)` | `YamaEngine/Core/EngineModule.cs` | 545 |
| `AutoStart` | `SplinePathFollower` | `bool PingPong, Loop, AutoStart = true` | `YamaEngine/Core/SplinePath.cs` | 299 |
| `Autocomplete` | `CheatManager` | `static CheatCommand[] Autocomplete(string prefix)` | `YamaEngine/Core/CheatManager.cs` | 110 |
| `AvgMs` | `PhaseStat` | `double AvgMs` | `YamaEngine/Core/EngineBootstrap.cs` | 845 |
| `BackBuffer` | `SwapChain` | `RHITexture BackBuffer` | `YamaEngine/EngineSubsystemScaffold.cs` | 351 |
| `Backend` | `EngineConfig` | `RHIBackendType Backend = RHIBackendType.Auto` | `YamaEngine/Core/EngineBootstrap.cs` | 571 |
| `BaseDirectory` | `GameFeature` | `string BaseDirectory` | `YamaEngine/Core/GameFeaturesSystem.cs` | 201 |
| `BeginFrame` | `RuntimePerformance` | `void BeginFrame()` | `YamaEngine/Core/EngineSystems.cs` | 246 |
| `BeginPhase` | `EngineStats` | `void BeginPhase(string name)` | `YamaEngine/Core/EngineBootstrap.cs` | 812 |
| `BindECS` | `SaveReplaySystem` | `void BindECS(EntityComponentSystem ecs)` | `YamaEngine/Core/SaveSystem.cs` | 1179 |
| `BounceOut` | `Easing` | `static float BounceOut(float t)` | `YamaEngine/Core/MathUtils.cs` | 321 |
| `BoundingSphereRadius` | `GeometryUtils` | `static float BoundingSphereRadius(Vector3[] vertices)` | `YamaEngine/Core/MathUtils.cs` | 396 |
| `BoundsCenter` | `SceneObject` | `Vector3 BoundsCenter` | `YamaEngine/Core/EngineCore.cs` | 151 |
| `BroadPhaseLayerCount` | `PhysicsConfig` | `int BroadPhaseLayerCount = 12` | `YamaEngine/Core/EngineBootstrap.cs` | 691 |
| `BufferCount` | `SwapChain` | `int BufferCount` | `YamaEngine/EngineSubsystemScaffold.cs` | 346 |
| `BufferSize` | `AudioConfig` | `int BufferSize = 1024` | `YamaEngine/Core/EngineBootstrap.cs` | 719 |
| `CPUTime` | `EnginePerformance` | `float CPUTime` | `YamaEngine/Core/EngineCore.cs` | 58 |
| `CPUUtilization` | `RuntimePerformance` | `float CPUUtilization` | `YamaEngine/Core/EngineSystems.cs` | 238 |
| `Callback` | `TimerEntry` | `Action? Callback` | `YamaEngine/Core/TimeManager.cs` | 316 |
| `Camera` | `RenderContext` | `RenderCamera? Camera` | `YamaEngine/Core/EngineBootstrap.cs` | 742 |
| `Capacity` | `BinarySerializer` | `int Capacity` | `YamaEngine/Core/SerializationSystem.cs` | 32 |
| `Capacity` | `NativeList` | `int Capacity` | `YamaEngine/Core/NativeContainers.cs` | 33 |
| `Capacity` | `RingBuffer` | `int Capacity` | `YamaEngine/Core/NativeContainers.cs` | 235 |
| `Capacity` | `SparseSet` | `int Capacity` | `YamaEngine/Core/NativeContainers.cs` | 307 |
| `CascadeCount` | `ShadowConfig` | `int CascadeCount = 4` | `YamaEngine/Core/EngineBootstrap.cs` | 675 |
| `Category` | `CheatCommand` | `string? Category` | `YamaEngine/Core/CheatManager.cs` | 229 |
| `CbvSrvUavHeap` | `RHIModule` | `RHIDescriptorHeap? CbvSrvUavHeap` | `YamaEngine/Core/EngineRuntimeModules.cs` | 70 |
| `CellHeight` | `NavMeshConfig` | `float CellHeight = 0.2f` | `YamaEngine/Core/EngineBootstrap.cs` | 707 |
| `CellSize` | `NavMeshConfig` | `float CellSize = 0.3f` | `YamaEngine/Core/EngineBootstrap.cs` | 706 |
| `Channel` | `EngineEvent` | `virtual string Channel` | `YamaEngine/Core/EventBus.cs` | 34 |
| `Channel` | `EventHandlerEntry` | `string Channel` | `YamaEngine/Core/EventBus.cs` | 72 |
| `Channels` | `AudioConfig` | `int Channels = 2` | `YamaEngine/Core/EngineBootstrap.cs` | 718 |
| `CheatCommandAttribute` | `CheatCommandAttribute` | `CheatCommandAttribute(string name, string description)` | `YamaEngine/Core/CheatManager.cs` | 238 |
| `Children` | `SerializedField` | `List<SerializedField>? Fields, Children` | `YamaEngine/Core/SerializationSystem.cs` | 20 |
| `ChineseSimplified` | `LocalePresets` | `static readonly LocaleInfo ChineseSimplified =` | `YamaEngine/Core/LocalizationSystem.cs` | 81 |
| `ChineseTraditional` | `LocalePresets` | `static readonly LocaleInfo ChineseTraditional =` | `YamaEngine/Core/LocalizationSystem.cs` | 84 |
| `Clamp` | `MathUtils` | `static float Clamp(float value, float min, float max)` | `YamaEngine/Core/MathUtils.cs` | 120 |
| `Clamp` | `MathUtils` | `static int Clamp(int value, int min, int max)` | `YamaEngine/Core/MathUtils.cs` | 134 |
| `Clamp01` | `MathUtils` | `static float Clamp01(float value)` | `YamaEngine/Core/MathUtils.cs` | 131 |
| `Clear` | `AssetHandleRegistry` | `static void Clear()` | `YamaEngine/Core/AssetHandle.cs` | 86 |
| `Clear` | `EngineScene` | `void Clear()` | `YamaEngine/Core/EngineCore.cs` | 126 |
| `Clear` | `EventBus` | `static void Clear()` | `YamaEngine/Core/EventBus.cs` | 234 |
| `Clear` | `LogEntry` | `void Clear()` | `YamaEngine/Core/EngineSystems.cs` | 488 |
| `Clear` | `NativeList` | `void Clear()` | `YamaEngine/Core/NativeContainers.cs` | 90 |
| `Clear` | `RingBuffer` | `void Clear()` | `YamaEngine/Core/NativeContainers.cs` | 272 |
| `Clear` | `SelectionSystem` | `void Clear()` | `YamaEngine/Core/EngineSystems.cs` | 412 |
| `Clear` | `SmallBuffer` | `void Clear()` | `YamaEngine/Core/NativeContainers.cs` | 201 |
| `Clear` | `SparseSet` | `void Clear()` | `YamaEngine/Core/NativeContainers.cs` | 375 |
| `Clear` | `Spline` | `void Clear()` | `YamaEngine/Core/SplinePath.cs` | 66 |
| `Clear` | `Token` | `void Clear()` | `YamaEngine/Core/NativeContainers.cs` | 480 |
| `ClearMissingRecords` | `Localization` | `void ClearMissingRecords()` | `YamaEngine/Core/LocalizationSystem.cs` | 925 |
| `ClearTimer` | `TimeManager` | `void ClearTimer(TimerHandle handle)` | `YamaEngine/Core/TimeManager.cs` | 266 |
| `ClearTrail` | `ReplayHighlighter` | `void ClearTrail()` | `YamaEngine/Core/SaveSystem.cs` | 1149 |
| `Closed` | `Spline` | `bool Closed` | `YamaEngine/Core/SplinePath.cs` | 29 |
| `ClusterSize` | `MicroClusterConfig` | `int ClusterSize = 128` | `YamaEngine/Core/EngineBootstrap.cs` | 622 |
| `CommandList` | `RenderContext` | `RHICommandList CommandList = null!` | `YamaEngine/Core/EngineBootstrap.cs` | 739 |
| `Comment` | `LocalizedStringEntry` | `string? Comment` | `YamaEngine/Core/LocalizationSystem.cs` | 142 |
| `Completed` | `ThreadPoolStats` | `int Completed` | `YamaEngine/Core/ThreadPoolManager.cs` | 180 |
| `Compress` | `BinarySerializer` | `byte[] Compress()` | `YamaEngine/Core/SerializationSystem.cs` | 292 |
| `Compress` | `SaveSerializer` | `static byte[] Compress(byte[] data)` | `YamaEngine/Core/SaveSystem.cs` | 300 |
| `CompressedLength` | `SaveFileHeader` | `long CompressedLength` | `YamaEngine/Core/SaveSystem.cs` | 67 |
| `ComputeAABB` | `GeometryUtils` | `static void ComputeAABB(Vector3[] vertices, out Vector3 min, out Vector3 max)` | `YamaEngine/Core/MathUtils.cs` | 376 |
| `Config` | `EngineBootstrap` | `EngineConfig Config` | `YamaEngine/Core/EngineBootstrap.cs` | 134 |
| `Configure` | `GameFeatureAction` | `abstract void Configure(Dictionary<string, string> parameters)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 428 |
| `Configure` | `GameFeatureAction_AddComponent` | `override void Configure(Dictionary<string, string> parameters)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 461 |
| `Configure` | `GameFeatureAction_InjectConfig` | `override void Configure(Dictionary<string, string> parameters)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 619 |
| `Configure` | `GameFeatureAction_LoadAsset` | `override void Configure(Dictionary<string, string> parameters)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 574 |
| `Configure` | `GameFeatureAction_RegisterSystem` | `override void Configure(Dictionary<string, string> parameters)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 517 |
| `Contains` | `NativeList` | `bool Contains(T item)` | `YamaEngine/Core/NativeContainers.cs` | 88 |
| `Count` | `NativeList` | `int Count` | `YamaEngine/Core/NativeContainers.cs` | 32 |
| `Count` | `PhaseStat` | `long Count` | `YamaEngine/Core/EngineBootstrap.cs` | 847 |
| `Count` | `RingBuffer` | `int Count` | `YamaEngine/Core/NativeContainers.cs` | 234 |
| `Count` | `SelectionSystem` | `int Count` | `YamaEngine/Core/EngineSystems.cs` | 420 |
| `Count` | `SmallBuffer` | `int Count` | `YamaEngine/Core/NativeContainers.cs` | 158 |
| `Count` | `SparseSet` | `int Count` | `YamaEngine/Core/NativeContainers.cs` | 306 |
| `Count` | `TokenList` | `int Count` | `YamaEngine/Core/NativeContainers.cs` | 418 |
| `CreatedAtLocal` | `SaveSlotInfo` | `DateTime CreatedAtLocal = DateTime.Now` | `YamaEngine/Core/SaveSystem.cs` | 86 |
| `CubicIn` | `Easing` | `static float CubicIn(float t)` | `YamaEngine/Core/MathUtils.cs` | 291 |
| `CubicInOut` | `Easing` | `static float CubicInOut(float t)` | `YamaEngine/Core/MathUtils.cs` | 297 |
| `CubicOut` | `Easing` | `static float CubicOut(float t)` | `YamaEngine/Core/MathUtils.cs` | 294 |
| `Current` | `Enumerator` | `T Current` | `YamaEngine/Core/NativeContainers.cs` | 130 |
| `CurrentBackBufferIndex` | `SwapChain` | `int CurrentBackBufferIndex` | `YamaEngine/EngineSubsystemScaffold.cs` | 348 |
| `CurrentFrame` | `ReplayPlayer` | `int CurrentFrame` | `YamaEngine/Core/SaveSystem.cs` | 828 |
| `CurrentLocale` | `Localization` | `LocaleInfo CurrentLocale` | `YamaEngine/Core/LocalizationSystem.cs` | 480 |
| `CurrentLocale` | `LocalizationStats` | `string CurrentLocale` | `YamaEngine/Core/LocalizationSystem.cs` | 984 |
| `CurrentLocale` | `LocalizationSystem` | `LocaleInfo CurrentLocale` | `YamaEngine/Core/LocalizationSystem.cs` | 1014 |
| `CurrentTableCount` | `Localization` | `int CurrentTableCount` | `YamaEngine/Core/LocalizationSystem.cs` | 496 |
| `CurrentTableEntryCount` | `LocalizationStats` | `int CurrentTableEntryCount` | `YamaEngine/Core/LocalizationSystem.cs` | 992 |
| `CurrentVersion` | `SaveFileHeader` | `const int CurrentVersion = 3` | `YamaEngine/Core/SaveSystem.cs` | 70 |
| `DDGIGridSize` | `ProbeFieldConfig` | `int DDGIGridSize = 32` | `YamaEngine/Core/EngineBootstrap.cs` | 636 |
| `DEG_TO_RAD` | `MathConstants` | `const float DEG_TO_RAD = MathF.PI / 180.0f` | `YamaEngine/Core/MathUtils.cs` | 109 |
| `Data` | `ComponentSnapshot` | `byte[] Data = Array.Empty<byte>()` | `YamaEngine/Core/SaveSystem.cs` | 147 |
| `Data` | `ReplayPlayer` | `ReplayData? Data` | `YamaEngine/Core/SaveSystem.cs` | 824 |
| `Deactivate` | `GameFeatureAction` | `abstract void Deactivate(GameFeaturesSubsystem subsystem)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 434 |
| `Deactivate` | `GameFeatureAction_AddComponent` | `override void Deactivate(GameFeaturesSubsystem subsystem)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 480 |
| `Deactivate` | `GameFeatureAction_InjectConfig` | `override void Deactivate(GameFeaturesSubsystem subsystem)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 652 |
| `Deactivate` | `GameFeatureAction_LoadAsset` | `override void Deactivate(GameFeaturesSubsystem subsystem)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 589 |
| `Deactivate` | `GameFeatureAction_RegisterSystem` | `override void Deactivate(GameFeaturesSubsystem subsystem)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 548 |
| `DeactivateActions` | `GameFeature` | `List<GameFeatureAction> DeactivateActions` | `YamaEngine/Core/GameFeaturesSystem.cs` | 210 |
| `DeactivateActions` | `PluginManifest` | `List<PluginManifestAction> DeactivateActions` | `YamaEngine/Core/GameFeaturesSystem.cs` | 106 |
| `DeactivateFeature` | `GameFeaturesSubsystem` | `bool DeactivateFeature(string featureName)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1062 |
| `DebugName` | `AssetHandle` | `string? DebugName` | `YamaEngine/Core/AssetHandle.cs` | 22 |
| `Decompress` | `BinarySerializer` | `void Decompress(byte[] compressed)` | `YamaEngine/Core/SerializationSystem.cs` | 300 |
| `Decompress` | `SaveSerializer` | `static byte[] Decompress(byte[] compressed)` | `YamaEngine/Core/SaveSystem.cs` | 309 |
| `DefaultFontFamily` | `LocaleInfo` | `string DefaultFontFamily` | `YamaEngine/Core/LocalizationSystem.cs` | 46 |
| `Deg2Rad` | `MathUtils` | `const float Deg2Rad = MathF.PI / 180.0f` | `YamaEngine/Core/MathUtils.cs` | 127 |
| `DelayUntil` | `DeferredEvent` | `double DelayUntil` | `YamaEngine/Core/EventBus.cs` | 91 |
| `DeleteSlot` | `SaveSlotManager` | `void DeleteSlot(int slot)` | `YamaEngine/Core/SaveSystem.cs` | 457 |
| `DeltaTime` | `CoreTime` | `float DeltaTime` | `YamaEngine/Core/EngineSystems.cs` | 209 |
| `DeltaTime` | `EngineTime` | `float DeltaTime` | `YamaEngine/Core/EngineCore.cs` | 9 |
| `DeltaTime` | `GameTimer` | `double DeltaTime` | `YamaEngine/Core/GameTimer.cs` | 27 |
| `DeltaTime` | `RenderContext` | `float DeltaTime` | `YamaEngine/Core/EngineBootstrap.cs` | 744 |
| `DeltaTime` | `Time` | `static float DeltaTime` | `YamaEngine/Core/Time.cs` | 23 |
| `DeltaTime` | `TimeManager` | `float DeltaTime` | `YamaEngine/Core/TimeManager.cs` | 62 |
| `Dependencies` | `AnimationModule` | `override string[] Dependencies` | `YamaEngine/Core/EngineRuntimeModules.cs` | 228 |
| `Dependencies` | `AssetModule` | `override string[] Dependencies` | `YamaEngine/Core/EngineRuntimeModules.cs` | 179 |
| `Dependencies` | `ConfigModule` | `override string[] Dependencies` | `YamaEngine/Core/EngineModule.cs` | 517 |
| `Dependencies` | `ECSModule` | `override string[] Dependencies` | `YamaEngine/Core/EngineRuntimeModules.cs` | 156 |
| `Dependencies` | `EngineModuleBase` | `virtual string[] Dependencies` | `YamaEngine/Core/EngineModule.cs` | 61 |
| `Dependencies` | `GameFeature` | `List<string> Dependencies` | `YamaEngine/Core/GameFeaturesSystem.cs` | 183 |
| `Dependencies` | `InputModule` | `override string[] Dependencies` | `YamaEngine/Core/EngineRuntimeModules.cs` | 513 |
| `Dependencies` | `JobModule` | `override string[] Dependencies` | `YamaEngine/Core/EngineModule.cs` | 483 |
| `Dependencies` | `MaterialModule` | `override string[] Dependencies` | `YamaEngine/Core/EngineRuntimeModules.cs` | 451 |
| `Dependencies` | `NetworkModule` | `override string[] Dependencies` | `YamaEngine/Core/EngineRuntimeModules.cs` | 536 |
| `Dependencies` | `PhysicsModule` | `override string[] Dependencies` | `YamaEngine/Core/EngineRuntimeModules.cs` | 205 |
| `Dependencies` | `PluginManifest` | `List<string> Dependencies` | `YamaEngine/Core/GameFeaturesSystem.cs` | 97 |
| `Dependencies` | `RHIModule` | `override string[] Dependencies` | `YamaEngine/Core/EngineRuntimeModules.cs` | 49 |
| `Dependencies` | `RenderModule` | `override string[] Dependencies` | `YamaEngine/Core/EngineRuntimeModules.cs` | 282 |
| `Dependencies` | `ScriptModule` | `override string[] Dependencies` | `YamaEngine/Core/EngineRuntimeModules.cs` | 254 |
| `Dependencies` | `UIModule` | `override string[] Dependencies` | `YamaEngine/Core/EngineRuntimeModules.cs` | 476 |
| `Dependencies` | `VFSModule` | `override string[] Dependencies` | `YamaEngine/Core/EngineModule.cs` | 532 |
| `Dependencies` | `WorldModule` | `override string[] Dependencies` | `YamaEngine/Core/EngineRuntimeModules.cs` | 406 |
| `DependsOn` | `SubsystemDependency` | `string[] DependsOn` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 217 |
| `Dequeue` | `RingBuffer` | `T Dequeue()` | `YamaEngine/Core/NativeContainers.cs` | 249 |
| `Description` | `CheatCommand` | `string Description` | `YamaEngine/Core/CheatManager.cs` | 225 |
| `Description` | `CheatCommandAttribute` | `string Description` | `YamaEngine/Core/CheatManager.cs` | 237 |
| `Description` | `PluginManifest` | `string Description` | `YamaEngine/Core/GameFeaturesSystem.cs` | 91 |
| `Deserialize` | `SaveSerializer` | `static WorldSnapshot Deserialize(byte[] data)` | `YamaEngine/Core/SaveSystem.cs` | 242 |
| `Device` | `RHIModule` | `RHIDevice Device` | `YamaEngine/Core/EngineRuntimeModules.cs` | 52 |
| `Device` | `RenderContext` | `RHIDevice Device = null!` | `YamaEngine/Core/EngineBootstrap.cs` | 740 |
| `Device` | `SwapChain` | `RHIDevice Device` | `YamaEngine/EngineSubsystemScaffold.cs` | 343 |
| `Direction` | `LocaleInfo` | `TextDirection Direction` | `YamaEngine/Core/LocalizationSystem.cs` | 44 |
| `DiscoverPlugins` | `GameFeaturesSubsystem` | `int DiscoverPlugins(string pluginsDirectory)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 841 |
| `DisplayName` | `GameFeature` | `string DisplayName` | `YamaEngine/Core/GameFeaturesSystem.cs` | 177 |
| `DisplayName` | `PluginManifest` | `string DisplayName` | `YamaEngine/Core/GameFeaturesSystem.cs` | 82 |
| `DisplayName` | `SaveSlotInfo` | `string DisplayName = ""` | `YamaEngine/Core/SaveSystem.cs` | 82 |
| `Dispose` | `EngineBootstrap` | `void Dispose()` | `YamaEngine/Core/EngineBootstrap.cs` | 561 |
| `Dispose` | `Enumerator` | `void Dispose()` | `YamaEngine/Core/NativeContainers.cs` | 134 |
| `Dispose` | `GameFeaturesSubsystem` | `void Dispose()` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1308 |
| `Dispose` | `JobSystemShim` | `void Dispose()` | `YamaEngine/Core/EngineModule.cs` | 508 |
| `Dispose` | `NativeList` | `void Dispose()` | `YamaEngine/Core/NativeContainers.cs` | 116 |
| `Dispose` | `ScopeTimer` | `void Dispose()` | `YamaEngine/Core/GameTimer.cs` | 166 |
| `Dispose` | `SmallBuffer` | `void Dispose()` | `YamaEngine/Core/NativeContainers.cs` | 202 |
| `Dispose` | `SparseSet` | `void Dispose()` | `YamaEngine/Core/NativeContainers.cs` | 396 |
| `Dispose` | `SwapChain` | `void Dispose()` | `YamaEngine/EngineSubsystemScaffold.cs` | 356 |
| `Dispose` | `ThreadPoolStats` | `void Dispose()` | `YamaEngine/Core/ThreadPoolManager.cs` | 188 |
| `Distance` | `ViewportCamera` | `float Distance = 10f` | `YamaEngine/Core/EngineSystems.cs` | 274 |
| `DistanceToAABB` | `MathUtils` | `static float DistanceToAABB(Vector2 point, Vector2 min, Vector2 max)` | `YamaEngine/Core/MathUtils.cs` | 232 |
| `DistanceToSegment` | `MathUtils` | `static float DistanceToSegment(Vector3 point, Vector3 a, Vector3 b)` | `YamaEngine/Core/MathUtils.cs` | 213 |
| `DllPath` | `GameFeature` | `string DllPath` | `YamaEngine/Core/GameFeaturesSystem.cs` | 198 |
| `DllPath` | `GameFeaturePlugin` | `string DllPath` | `YamaEngine/Core/GameFeaturesSystem.cs` | 262 |
| `DllPath` | `PluginManifest` | `string DllPath` | `YamaEngine/Core/GameFeaturesSystem.cs` | 94 |
| `Dolly` | `ViewportCamera` | `void Dolly(Vector3 delta)` | `YamaEngine/Core/EngineSystems.cs` | 321 |
| `DrawCalls` | `EnginePerformance` | `int DrawCalls` | `YamaEngine/Core/EngineCore.cs` | 63 |
| `DrawCalls` | `RuntimePerformance` | `int DrawCalls` | `YamaEngine/Core/EngineSystems.cs` | 240 |
| `DsvHeap` | `RHIModule` | `RHIDescriptorHeap? DsvHeap` | `YamaEngine/Core/EngineRuntimeModules.cs` | 73 |
| `Duration` | `ReplayMetadata` | `float Duration` | `YamaEngine/Core/SaveSystem.cs` | 671 |
| `ECS` | `ECSModule` | `EntityComponentSystem ECS` | `YamaEngine/Core/EngineRuntimeModules.cs` | 158 |
| `ECS` | `EngineBootstrap` | `EntityComponentSystem ECS` | `YamaEngine/Core/EngineBootstrap.cs` | 59 |
| `ECS` | `GameFeaturesSubsystem` | `EntityComponentSystem? ECS` | `YamaEngine/Core/GameFeaturesSystem.cs` | 734 |
| `ECS` | `RenderContext` | `EntityComponentSystem ECS = null!` | `YamaEngine/Core/EngineBootstrap.cs` | 741 |
| `ECS` | `SaveReplaySystem` | `EntityComponentSystem? ECS` | `YamaEngine/Core/SaveSystem.cs` | 1170 |
| `EPSILON` | `MathConstants` | `const float EPSILON = 1e-6f` | `YamaEngine/Core/MathUtils.cs` | 111 |
| `EditorStep` | `TimeManager` | `void EditorStep(float deltaTime)` | `YamaEngine/Core/TimeManager.cs` | 303 |
| `Elapsed` | `Time` | `static double Elapsed` | `YamaEngine/Core/Time.cs` | 41 |
| `ElasticIn` | `Easing` | `static float ElasticIn(float t)` | `YamaEngine/Core/MathUtils.cs` | 307 |
| `ElasticOut` | `Easing` | `static float ElasticOut(float t)` | `YamaEngine/Core/MathUtils.cs` | 314 |
| `Empty` | `FormatArguments` | `static FormatArguments Empty` | `YamaEngine/Core/LocalizationSystem.cs` | 227 |
| `Enable` | `NetworkModule` | `void Enable(NetworkConfig config)` | `YamaEngine/Core/EngineRuntimeModules.cs` | 542 |
| `EnableAdaptiveQuality` | `BootstrapConfig` | `bool EnableAdaptiveQuality` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 151 |
| `EnableAmbientOcclusion` | `RenderingFlags` | `bool EnableAmbientOcclusion = true` | `YamaEngine/Core/EngineSystems.cs` | 365 |
| `EnableAntiAliasing` | `RenderingFlags` | `bool EnableAntiAliasing = true` | `YamaEngine/Core/EngineSystems.cs` | 363 |
| `EnableAudio` | `BootstrapConfig` | `bool EnableAudio` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 118 |
| `EnableAutoExposure` | `PostProcessingConfig` | `bool EnableAutoExposure = true` | `YamaEngine/Core/EngineBootstrap.cs` | 668 |
| `EnableBloom` | `PostProcessingConfig` | `bool EnableBloom = true` | `YamaEngine/Core/EngineBootstrap.cs` | 662 |
| `EnableBloom` | `RenderingFlags` | `bool EnableBloom` | `YamaEngine/Core/EngineSystems.cs` | 364 |
| `EnableChromaticAberration` | `PostProcessingConfig` | `bool EnableChromaticAberration = false` | `YamaEngine/Core/EngineBootstrap.cs` | 665 |
| `EnableDDGI` | `ProbeFieldConfig` | `bool EnableDDGI = true` | `YamaEngine/Core/EngineBootstrap.cs` | 634 |
| `EnableDebugLayer` | `BootstrapConfig` | `bool EnableDebugLayer` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 160 |
| `EnableDebugLayer` | `EngineConfig` | `bool EnableDebugLayer = true` | `YamaEngine/Core/EngineBootstrap.cs` | 572 |
| `EnableDenoiser` | `PathTracerConfig` | `bool EnableDenoiser = true` | `YamaEngine/Core/EngineBootstrap.cs` | 655 |
| `EnableDoF` | `PostProcessingConfig` | `bool EnableDoF = false` | `YamaEngine/Core/EngineBootstrap.cs` | 663 |
| `EnableFilmGrain` | `PostProcessingConfig` | `bool EnableFilmGrain = false` | `YamaEngine/Core/EngineBootstrap.cs` | 667 |
| `EnableGPUValidation` | `EngineConfig` | `bool EnableGPUValidation = false` | `YamaEngine/Core/EngineBootstrap.cs` | 573 |
| `EnableHRTF` | `AudioConfig` | `bool EnableHRTF = true` | `YamaEngine/Core/EngineBootstrap.cs` | 720 |
| `EnableHardwareRasterization` | `MicroClusterConfig` | `bool EnableHardwareRasterization = true` | `YamaEngine/Core/EngineBootstrap.cs` | 626 |
| `EnableHardwareRayTracing` | `ProbeFieldConfig` | `bool EnableHardwareRayTracing = true` | `YamaEngine/Core/EngineBootstrap.cs` | 632 |
| `EnableMicroCluster` | `BootstrapConfig` | `bool EnableMicroCluster` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 94 |
| `EnableMicroCluster` | `EngineConfig` | `bool EnableMicroCluster = true` | `YamaEngine/Core/EngineBootstrap.cs` | 581 |
| `EnableMotionBlur` | `PostProcessingConfig` | `bool EnableMotionBlur = true` | `YamaEngine/Core/EngineBootstrap.cs` | 664 |
| `EnableNetworking` | `EngineConfig` | `bool EnableNetworking = false` | `YamaEngine/Core/EngineBootstrap.cs` | 610 |
| `EnableNeuralSuperResolution` | `BootstrapConfig` | `bool EnableNeuralSuperResolution` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 154 |
| `EnablePathTracing` | `EngineConfig` | `bool EnablePathTracing = false` | `YamaEngine/Core/EngineBootstrap.cs` | 583 |
| `EnableProbeField` | `BootstrapConfig` | `bool EnableProbeField` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 106 |
| `EnableProbeField` | `EngineConfig` | `bool EnableProbeField = true` | `YamaEngine/Core/EngineBootstrap.cs` | 582 |
| `EnableReSTIR` | `PathTracerConfig` | `bool EnableReSTIR = true` | `YamaEngine/Core/EngineBootstrap.cs` | 656 |
| `EnableReverb` | `AudioConfig` | `bool EnableReverb = true` | `YamaEngine/Core/EngineBootstrap.cs` | 721 |
| `EnableScreenSpaceReflections` | `RenderingFlags` | `bool EnableScreenSpaceReflections` | `YamaEngine/Core/EngineSystems.cs` | 366 |
| `EnableShadows` | `RenderingFlags` | `bool EnableShadows = true` | `YamaEngine/Core/EngineSystems.cs` | 362 |
| `EnableSharpening` | `TSRConfig` | `bool EnableSharpening = true` | `YamaEngine/Core/EngineBootstrap.cs` | 645 |
| `EnableSoftwareRasterization` | `MicroClusterConfig` | `bool EnableSoftwareRasterization = true` | `YamaEngine/Core/EngineBootstrap.cs` | 625 |
| `EnableSurfaceCache` | `ProbeFieldConfig` | `bool EnableSurfaceCache = true` | `YamaEngine/Core/EngineBootstrap.cs` | 633 |
| `EnableVSM` | `ShadowConfig` | `bool EnableVSM = false` | `YamaEngine/Core/EngineBootstrap.cs` | 679 |
| `EnableVignette` | `PostProcessingConfig` | `bool EnableVignette = true` | `YamaEngine/Core/EngineBootstrap.cs` | 666 |
| `Enabled` | `ReplayHighlighter` | `bool Enabled = true` | `YamaEngine/Core/SaveSystem.cs` | 1119 |
| `EncodeRgba8` | `PngCodec` | `static byte[] EncodeRgba8(byte[] rgba, int width, int height)` | `YamaEngine/Core/PngCodec.cs` | 20 |
| `EndFrame` | `RuntimePerformance` | `void EndFrame()` | `YamaEngine/Core/EngineSystems.cs` | 255 |
| `EndPhase` | `EngineStats` | `void EndPhase(string name)` | `YamaEngine/Core/EngineBootstrap.cs` | 817 |
| `EngineEvent` | `EventBus` | `static void PublishDelayed<T>(T evt, float delaySeconds) where T : EngineEvent` | `YamaEngine/Core/EventBus.cs` | 148 |
| `EngineEvent` | `EventBus` | `static void SubscribeOnce<T>(Action<T> handler) where T : EngineEvent` | `YamaEngine/Core/EventBus.cs` | 321 |
| `EngineModuleAttribute` | `EngineModuleAttribute` | `EngineModuleAttribute(string name)` | `YamaEngine/Core/EngineModule.cs` | 449 |
| `EngineSystems` | `EngineSystems` | `EngineSystems(string projectPath = "")` | `YamaEngine/Core/EngineSystems.cs` | 55 |
| `EnglishName` | `LocaleInfo` | `string EnglishName` | `YamaEngine/Core/LocalizationSystem.cs` | 38 |
| `EnglishUS` | `LocalePresets` | `static readonly LocaleInfo EnglishUS =` | `YamaEngine/Core/LocalizationSystem.cs` | 78 |
| `Enqueue` | `RingBuffer` | `void Enqueue(T item)` | `YamaEngine/Core/NativeContainers.cs` | 240 |
| `EntityCount` | `SaveFileHeader` | `int EntityCount` | `YamaEngine/Core/SaveSystem.cs` | 63 |
| `EntityCount` | `SaveSlotInfo` | `int EntityCount` | `YamaEngine/Core/SaveSystem.cs` | 94 |
| `EntityId` | `EntitySnapshot` | `int EntityId` | `YamaEngine/Core/SaveSystem.cs` | 131 |
| `EnumerateSlots` | `SaveSlotManager` | `List<SaveSlotInfo> EnumerateSlots()` | `YamaEngine/Core/SaveSystem.cs` | 395 |
| `Equals` | `AssetHandle` | `bool Equals(AssetHandle other)` | `YamaEngine/Core/AssetHandle.cs` | 45 |
| `Equals` | `AssetHandle` | `override bool Equals(object? obj)` | `YamaEngine/Core/AssetHandle.cs` | 46 |
| `Equals` | `EventSubscription` | `bool Equals(EventSubscription other)` | `YamaEngine/Core/EventBus.cs` | 56 |
| `Equals` | `EventSubscription` | `override bool Equals(object? obj)` | `YamaEngine/Core/EventBus.cs` | 57 |
| `Equals` | `ReferenceEqualityComparer` | `new bool Equals(object? x, object? y)` | `YamaEngine/Core/SerializationSystem.cs` | 450 |
| `Equals` | `TimerHandle` | `bool Equals(TimerHandle other)` | `YamaEngine/Core/TimeManager.cs` | 331 |
| `Equals` | `TimerHandle` | `override bool Equals(object? obj)` | `YamaEngine/Core/TimeManager.cs` | 332 |
| `Equals` | `Token` | `bool Equals(Token other)` | `YamaEngine/Core/NativeContainers.cs` | 424 |
| `Equals` | `Token` | `override bool Equals(object? obj)` | `YamaEngine/Core/NativeContainers.cs` | 425 |
| `ErrorMessage` | `CoroutineHandle` | `string? ErrorMessage` | `YamaEngine/Core/CoroutineSystem.cs` | 163 |
| `ErrorMessage` | `ModuleMetadata` | `string? ErrorMessage` | `YamaEngine/Core/EngineModule.cs` | 95 |
| `ErrorMessage` | `SubsystemInfo` | `string? ErrorMessage` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 193 |
| `EstimatedMemoryUsage` | `SubsystemInfo` | `long EstimatedMemoryUsage` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 190 |
| `EvaluateCurvature` | `Spline` | `(Vector3 position, Vector3 tangent, float curvature) EvaluateCurvature(float t)` | `YamaEngine/Core/SplinePath.cs` | 167 |
| `EvaluateDistanceAlong` | `Spline` | `Vector3 EvaluateDistanceAlong(float distance)` | `YamaEngine/Core/SplinePath.cs` | 136 |
| `EvaluatePosition` | `Spline` | `Vector3 EvaluatePosition(float t)` | `YamaEngine/Core/SplinePath.cs` | 68 |
| `EvaluateRotation` | `Spline` | `Quaternion EvaluateRotation(float t)` | `YamaEngine/Core/SplinePath.cs` | 121 |
| `EvaluateTangent` | `Spline` | `Vector3 EvaluateTangent(float t)` | `YamaEngine/Core/SplinePath.cs` | 92 |
| `EvaluateUpVector` | `Spline` | `Vector3 EvaluateUpVector(float t)` | `YamaEngine/Core/SplinePath.cs` | 113 |
| `EvaluateWorldMatrix` | `Spline` | `Matrix4x4 EvaluateWorldMatrix(float t, Vector3 offset = default)` | `YamaEngine/Core/SplinePath.cs` | 129 |
| `Event` | `DeferredEvent` | `EngineEvent Event` | `YamaEngine/Core/EventBus.cs` | 90 |
| `EventFilter` | `SceneUnloadedEvent` | `delegate bool EventFilter(EngineEvent evt)` | `YamaEngine/Core/EventBus.cs` | 45 |
| `EventSubscription` | `EventSubscription` | `EventSubscription(ulong id)` | `YamaEngine/Core/EventBus.cs` | 54 |
| `EventType` | `EventHandlerEntry` | `Type EventType` | `YamaEngine/Core/EventBus.cs` | 67 |
| `Exception` | `TaskHandle` | `Exception? Exception` | `YamaEngine/Core/ThreadPoolManager.cs` | 219 |
| `Execute` | `CheatManager` | `static string Execute(string input)` | `YamaEngine/Core/CheatManager.cs` | 65 |
| `Execute` | `CheatManager` | `static string Execute(string name, string[] args)` | `YamaEngine/Core/CheatManager.cs` | 104 |
| `ExpoIn` | `Easing` | `static float ExpoIn(float t)` | `YamaEngine/Core/MathUtils.cs` | 301 |
| `ExpoOut` | `Easing` | `static float ExpoOut(float t)` | `YamaEngine/Core/MathUtils.cs` | 304 |
| `ExportAsync` | `ReplayExporter` | `async Task ExportAsync(ReplayData data, Func<int, byte[]> frameRenderer)` | `YamaEngine/Core/SaveSystem.cs` | 1001 |
| `ExportMissingKeys` | `Localization` | `string ExportMissingKeys()` | `YamaEngine/Core/LocalizationSystem.cs` | 932 |
| `ExposureCompensation` | `PostProcessingConfig` | `float ExposureCompensation = 0.0f` | `YamaEngine/Core/EngineBootstrap.cs` | 670 |
| `FLOAT_EPSILON` | `MathConstants` | `const float FLOAT_EPSILON = 1.1920929e-7f` | `YamaEngine/Core/MathUtils.cs` | 112 |
| `FOV` | `ViewportCamera` | `float FOV = 50f` | `YamaEngine/Core/EngineSystems.cs` | 275 |
| `FPS` | `CoreTime` | `float FPS = 60f` | `YamaEngine/Core/EngineSystems.cs` | 212 |
| `FPS` | `EngineStats` | `float FPS` | `YamaEngine/Core/EngineBootstrap.cs` | 806 |
| `FPS` | `GameTimer` | `int FPS` | `YamaEngine/Core/GameTimer.cs` | 39 |
| `FPS` | `Time` | `static int FPS` | `YamaEngine/Core/Time.cs` | 47 |
| `FPS` | `TimeManager` | `int FPS` | `YamaEngine/Core/TimeManager.cs` | 83 |
| `FailedModuleCount` | `ModuleManager` | `static int FailedModuleCount` | `YamaEngine/Core/EngineModule.cs` | 146 |
| `FallbackLocale` | `Localization` | `LocaleInfo? FallbackLocale` | `YamaEngine/Core/LocalizationSystem.cs` | 483 |
| `FallbackLocale` | `LocalizationStats` | `string FallbackLocale` | `YamaEngine/Core/LocalizationSystem.cs` | 986 |
| `Far` | `ViewportCamera` | `float Far = 1000f` | `YamaEngine/Core/EngineSystems.cs` | 278 |
| `FarClip` | `SceneCamera` | `float FarClip = 1000f` | `YamaEngine/Core/EngineCore.cs` | 178 |
| `FarLoadRadius` | `WorldStreamingConfig` | `float FarLoadRadius = 2000.0f` | `YamaEngine/Core/EngineBootstrap.cs` | 699 |
| `FarPlane` | `RenderCamera` | `float FarPlane = 5000.0f` | `YamaEngine/Core/EngineBootstrap.cs` | 758 |
| `Feature` | `GameFeatureStateChangedEventArgs` | `GameFeature? Feature` | `YamaEngine/Core/GameFeaturesSystem.cs` | 684 |
| `FeatureCount` | `GameFeaturesSubsystem` | `int FeatureCount` | `YamaEngine/Core/GameFeaturesSystem.cs` | 761 |
| `FeatureName` | `GameFeaturePlugin` | `string FeatureName` | `YamaEngine/Core/GameFeaturesSystem.cs` | 259 |
| `FeatureName` | `GameFeatureStateChangedEventArgs` | `string FeatureName` | `YamaEngine/Core/GameFeaturesSystem.cs` | 675 |
| `FeatureRegistered` | `GameFeaturesSubsystem` | `event Action<GameFeature>? FeatureRegistered` | `YamaEngine/Core/GameFeaturesSystem.cs` | 751 |
| `FeatureStateChanged` | `GameFeaturesSubsystem` | `event EventHandler<GameFeatureStateChangedEventArgs>? FeatureStateChanged` | `YamaEngine/Core/GameFeaturesSystem.cs` | 748 |
| `FeatureUnloaded` | `GameFeaturesSubsystem` | `event Action<GameFeature>? FeatureUnloaded` | `YamaEngine/Core/GameFeaturesSystem.cs` | 754 |
| `FeminineText` | `LocalizedStringEntry` | `string? FeminineText` | `YamaEngine/Core/LocalizationSystem.cs` | 138 |
| `FieldOfView` | `SceneCamera` | `float FieldOfView = 70f` | `YamaEngine/Core/EngineCore.cs` | 175 |
| `Filter` | `EventHandlerEntry` | `EventFilter? Filter` | `YamaEngine/Core/EventBus.cs` | 70 |
| `FilterMode` | `ShadowConfig` | `ShadowFilterMode FilterMode = ShadowFilterMode.PCF_5x5` | `YamaEngine/Core/EngineBootstrap.cs` | 677 |
| `Find` | `LocalePresets` | `static LocaleInfo? Find(string tag)` | `YamaEngine/Core/LocalizationSystem.cs` | 119 |
| `FindClosestPoint` | `Spline` | `float FindClosestPoint(Vector3 worldPos, int samples = 50)` | `YamaEngine/Core/SplinePath.cs` | 142 |
| `FindObject` | `EngineScene` | `SceneObject? FindObject(Guid id)` | `YamaEngine/Core/EngineCore.cs` | 119 |
| `FindType` | `GameFeaturePlugin` | `Type? FindType(string fullName)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 343 |
| `FixedDelta` | `Time` | `static float FixedDelta` | `YamaEngine/Core/Time.cs` | 29 |
| `FixedDelta` | `TimeManager` | `float FixedDelta` | `YamaEngine/Core/TimeManager.cs` | 68 |
| `FixedDeltaTime` | `EngineTime` | `float FixedDeltaTime = 1f / 60f` | `YamaEngine/Core/EngineCore.cs` | 11 |
| `FixedDeltaTime` | `Time` | `static float FixedDeltaTime` | `YamaEngine/Core/Time.cs` | 64 |
| `FixedDeltaTime` | `TimeManager` | `float FixedDeltaTime` | `YamaEngine/Core/TimeManager.cs` | 57 |
| `FixedTimeScale` | `TimeManager` | `float FixedTimeScale` | `YamaEngine/Core/TimeManager.cs` | 93 |
| `FloatToHalf` | `HalfPrecision` | `static ushort FloatToHalf(float f)` | `YamaEngine/Core/MathUtils.cs` | 335 |
| `FocusPlayerId` | `ReplayHighlighter` | `int FocusPlayerId = -1` | `YamaEngine/Core/SaveSystem.cs` | 1117 |
| `FocusPlayerId` | `ReplayMetadata` | `int FocusPlayerId = -1` | `YamaEngine/Core/SaveSystem.cs` | 675 |
| `FocusPlayerId` | `ReplayPlayer` | `int FocusPlayerId = -1` | `YamaEngine/Core/SaveSystem.cs` | 832 |
| `FogDensity` | `EngineScene` | `float FogDensity = 0.01f` | `YamaEngine/Core/EngineCore.cs` | 93 |
| `FogDistance` | `EngineScene` | `float FogDistance = 500f` | `YamaEngine/Core/EngineCore.cs` | 92 |
| `FollowRotation` | `SplinePathFollower` | `Vector3 Offset; public bool FollowRotation = true` | `YamaEngine/Core/SplinePath.cs` | 298 |
| `FontFallback` | `Localization` | `FontFallbackChain FontFallback` | `YamaEngine/Core/LocalizationSystem.cs` | 490 |
| `Format` | `Localization` | `string Format(string text, FormatArguments args)` | `YamaEngine/Core/LocalizationSystem.cs` | 867 |
| `Format` | `Localization` | `string Format(string text, params object[] nameValuePairs)` | `YamaEngine/Core/LocalizationSystem.cs` | 885 |
| `Forward` | `RenderCamera` | `Vector3 Forward` | `YamaEngine/Core/EngineBootstrap.cs` | 771 |
| `Forward` | `SceneCamera` | `Vector3 Forward` | `YamaEngine/Core/EngineCore.cs` | 203 |
| `Forward` | `SceneObject` | `Vector3 Forward` | `YamaEngine/Core/EngineCore.cs` | 165 |
| `Forward` | `ViewportCamera` | `Vector3 Forward` | `YamaEngine/Core/EngineSystems.cs` | 297 |
| `Fov` | `RenderCamera` | `float Fov = 60.0f` | `YamaEngine/Core/EngineBootstrap.cs` | 756 |
| `Frame` | `ReplayFrame` | `int Frame` | `YamaEngine/Core/SaveSystem.cs` | 642 |
| `Frame` | `ViewportCamera` | `void Frame(YamaEngine.Assets.AABB bounds)` | `YamaEngine/Core/EngineSystems.cs` | 332 |
| `FrameCommandLists` | `RHIModule` | `RHICommandList[] FrameCommandLists` | `YamaEngine/Core/EngineRuntimeModules.cs` | 64 |
| `FrameCount` | `CoreTime` | `int FrameCount` | `YamaEngine/Core/EngineSystems.cs` | 211 |
| `FrameCount` | `EngineStats` | `ulong FrameCount` | `YamaEngine/Core/EngineBootstrap.cs` | 807 |
| `FrameCount` | `EngineTime` | `int FrameCount` | `YamaEngine/Core/EngineCore.cs` | 15 |
| `FrameCount` | `GameTimer` | `int FrameCount` | `YamaEngine/Core/GameTimer.cs` | 42 |
| `FrameCount` | `RenderContext` | `ulong FrameCount` | `YamaEngine/Core/EngineBootstrap.cs` | 745 |
| `FrameCount` | `ReplayRecorder` | `int FrameCount` | `YamaEngine/Core/SaveSystem.cs` | 705 |
| `FrameCount` | `Time` | `static ulong FrameCount` | `YamaEngine/Core/Time.cs` | 44 |
| `FrameCount` | `TimeManager` | `ulong FrameCount` | `YamaEngine/Core/TimeManager.cs` | 80 |
| `FrameFence` | `EngineBootstrap` | `RHIFence FrameFence` | `YamaEngine/Core/EngineBootstrap.cs` | 56 |
| `FrameFence` | `RHIModule` | `RHIFence FrameFence` | `YamaEngine/Core/EngineRuntimeModules.cs` | 61 |
| `FrameRate` | `ReplayRecorder` | `float FrameRate = 30f` | `YamaEngine/Core/SaveSystem.cs` | 687 |
| `FrameStartTime` | `RuntimePerformance` | `long FrameStartTime` | `YamaEngine/Core/EngineSystems.cs` | 243 |
| `FrameTime` | `EngineStats` | `float FrameTime` | `YamaEngine/Core/EngineBootstrap.cs` | 805 |
| `FrameTime` | `RuntimePerformance` | `float FrameTime` | `YamaEngine/Core/EngineSystems.cs` | 236 |
| `FramesInFlight` | `RHIModule` | `int FramesInFlight` | `YamaEngine/Core/EngineRuntimeModules.cs` | 67 |
| `French` | `LocalePresets` | `static readonly LocaleInfo French =` | `YamaEngine/Core/LocalizationSystem.cs` | 93 |
| `FromCsv` | `StringTableLoader` | `static StringTable FromCsv(string csv, LocaleInfo locale)` | `YamaEngine/Core/LocalizationSystem.cs` | 304 |
| `FromCsvFile` | `StringTableLoader` | `static StringTable FromCsvFile(string path, LocaleInfo locale)` | `YamaEngine/Core/LocalizationSystem.cs` | 331 |
| `FromJson` | `PluginManifest` | `static PluginManifest? FromJson(string json)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 118 |
| `FromJson` | `StringTableLoader` | `static StringTable FromJson(string json, LocaleInfo locale)` | `YamaEngine/Core/LocalizationSystem.cs` | 265 |
| `FromJsonFile` | `StringTableLoader` | `static StringTable FromJsonFile(string path, LocaleInfo locale)` | `YamaEngine/Core/LocalizationSystem.cs` | 296 |
| `FromManifest` | `GameFeature` | `static GameFeature FromManifest(PluginManifest manifest, string baseDir)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 216 |
| `FromPo` | `StringTableLoader` | `static StringTable FromPo(string po, LocaleInfo locale)` | `YamaEngine/Core/LocalizationSystem.cs` | 381 |
| `FromPoFile` | `StringTableLoader` | `static StringTable FromPoFile(string path, LocaleInfo locale)` | `YamaEngine/Core/LocalizationSystem.cs` | 424 |
| `FrustumCulling` | `SceneCamera` | `bool FrustumCulling = true` | `YamaEngine/Core/EngineCore.cs` | 185 |
| `Fullscreen` | `BootstrapConfig` | `bool Fullscreen` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 79 |
| `GPUAvailableMemoryMB` | `EnginePerformance` | `float GPUAvailableMemoryMB = 8192f` | `YamaEngine/Core/EngineCore.cs` | 59 |
| `GPUUsedMemoryMB` | `EnginePerformance` | `float GPUUsedMemoryMB = 2340f` | `YamaEngine/Core/EngineCore.cs` | 60 |
| `GPUUtilization` | `RuntimePerformance` | `float GPUUtilization` | `YamaEngine/Core/EngineSystems.cs` | 237 |
| `GPUValidationLevel` | `BootstrapConfig` | `int GPUValidationLevel` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 163 |
| `GameFeaturePlugin` | `GameFeaturePlugin` | `GameFeaturePlugin(string featureName, string dllPath)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 276 |
| `GameInstance` | `GameInstance` | `GameInstance(WorldSystemsBootstrap bootstrap)` | `YamaEngine/EngineSubsystemScaffold.cs` | 384 |
| `GameTime` | `Time` | `static double GameTime` | `YamaEngine/Core/Time.cs` | 32 |
| `GameTime` | `TimeManager` | `double GameTime` | `YamaEngine/Core/TimeManager.cs` | 71 |
| `GameTimer` | `GameTimer` | `GameTimer()` | `YamaEngine/Core/GameTimer.cs` | 79 |
| `GenerateReport` | `ModuleManager` | `static string GenerateReport()` | `YamaEngine/Core/EngineModule.cs` | 414 |
| `Generation` | `Token` | `uint Generation` | `YamaEngine/Core/NativeContainers.cs` | 423 |
| `German` | `LocalePresets` | `static readonly LocaleInfo German =` | `YamaEngine/Core/LocalizationSystem.cs` | 96 |
| `Get` | `FontFallbackChain` | `IReadOnlyList<string> Get(string languageCode)` | `YamaEngine/Core/LocalizationSystem.cs` | 167 |
| `Get` | `FormatArguments` | `object? Get(string name)` | `YamaEngine/Core/LocalizationSystem.cs` | 205 |
| `Get` | `Localization` | `string Get(string key)` | `YamaEngine/Core/LocalizationSystem.cs` | 696 |
| `Get` | `Localization` | `string Get(string key, FormatArguments args)` | `YamaEngine/Core/LocalizationSystem.cs` | 702 |
| `Get` | `Localization` | `string Get(string key, params object[] nameValuePairs)` | `YamaEngine/Core/LocalizationSystem.cs` | 716 |
| `Get` | `LocalizationSystem` | `string Get(string key)` | `YamaEngine/Core/LocalizationSystem.cs` | 1030 |
| `Get` | `LocalizationSystem` | `string Get(string key, FormatArguments args)` | `YamaEngine/Core/LocalizationSystem.cs` | 1033 |
| `Get` | `SoftAssetPtr` | `T? Get()` | `YamaEngine/Core/AssetHandle.cs` | 100 |
| `Get` | `SparseSet` | `ref T Get(int externalId)` | `YamaEngine/Core/NativeContainers.cs` | 316 |
| `Get` | `Token` | `T? Get(Token token)` | `YamaEngine/Core/NativeContainers.cs` | 455 |
| `GetAllFeatures` | `GameFeaturesSubsystem` | `IReadOnlyCollection<GameFeature> GetAllFeatures()` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1268 |
| `GetAudioSystem` | `WorldSystemsBootstrap` | `AudioSystem? GetAudioSystem()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 1025 |
| `GetBackBuffer` | `SwapChain` | `RHITexture GetBackBuffer(int index)` | `YamaEngine/EngineSubsystemScaffold.cs` | 352 |
| `GetBackBufferRTV` | `SwapChain` | `RHIDescriptorHandle GetBackBufferRTV(int index)` | `YamaEngine/EngineSubsystemScaffold.cs` | 353 |
| `GetByName` | `ModuleManager` | `static IEngineModule? GetByName(string name)` | `YamaEngine/Core/EngineModule.cs` | 181 |
| `GetConfig` | `WorldSystemsBootstrap` | `BootstrapConfig? GetConfig()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 250 |
| `GetCurrentBootstrap` | `WorldSystemsBootstrap` | `static WorldSystemsBootstrap? GetCurrentBootstrap()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 237 |
| `GetCurrentEvents` | `ReplayHighlighter` | `List<string> GetCurrentEvents(ReplayPlayer player)` | `YamaEngine/Core/SaveSystem.cs` | 1141 |
| `GetCurrentFontFallback` | `Localization` | `IReadOnlyList<string> GetCurrentFontFallback()` | `YamaEngine/Core/LocalizationSystem.cs` | 940 |
| `GetCurrentPrimaryFont` | `Localization` | `string? GetCurrentPrimaryFont()` | `YamaEngine/Core/LocalizationSystem.cs` | 944 |
| `GetCurrentTable` | `Localization` | `StringTable? GetCurrentTable()` | `YamaEngine/Core/LocalizationSystem.cs` | 591 |
| `GetDependencyClosure` | `GameFeaturesSubsystem` | `List<string> GetDependencyClosure(string featureName)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 990 |
| `GetEnumerator` | `NativeList` | `Enumerator GetEnumerator()` | `YamaEngine/Core/NativeContainers.cs` | 120 |
| `GetEnumerator` | `Token` | `IEnumerator<T> GetEnumerator()` | `YamaEngine/Core/NativeContainers.cs` | 488 |
| `GetFeature` | `GameFeaturesSubsystem` | `GameFeature? GetFeature(string name)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1264 |
| `GetFeaturesByState` | `GameFeaturesSubsystem` | `List<GameFeature> GetFeaturesByState(GameFeatureState state)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1271 |
| `GetFixedStepCount` | `TimeManager` | `int GetFixedStepCount(ref float accumulator)` | `YamaEngine/Core/TimeManager.cs` | 202 |
| `GetFocusPosition` | `ReplayPlayer` | `Vector3 GetFocusPosition()` | `YamaEngine/Core/SaveSystem.cs` | 962 |
| `GetFullHelp` | `CheatManager` | `static string GetFullHelp()` | `YamaEngine/Core/CheatManager.cs` | 131 |
| `GetGameInstance` | `WorldSystemsBootstrap` | `GameInstance? GetGameInstance()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 1040 |
| `GetHashCode` | `AssetHandle` | `override int GetHashCode()` | `YamaEngine/Core/AssetHandle.cs` | 47 |
| `GetHashCode` | `EventSubscription` | `override int GetHashCode()` | `YamaEngine/Core/EventBus.cs` | 58 |
| `GetHashCode` | `ReferenceEqualityComparer` | `int GetHashCode(object obj)` | `YamaEngine/Core/SerializationSystem.cs` | 451 |
| `GetHashCode` | `TimerHandle` | `override int GetHashCode()` | `YamaEngine/Core/TimeManager.cs` | 333 |
| `GetHashCode` | `Token` | `override int GetHashCode()` | `YamaEngine/Core/NativeContainers.cs` | 426 |
| `GetHelp` | `CheatManager` | `static string GetHelp(string name)` | `YamaEngine/Core/CheatManager.cs` | 121 |
| `GetInputSystem` | `WorldSystemsBootstrap` | `InputSystem? GetInputSystem()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 1031 |
| `GetLocale` | `Localization` | `LocaleInfo? GetLocale(string tag)` | `YamaEngine/Core/LocalizationSystem.cs` | 545 |
| `GetLogs` | `LogEntry` | `List<LogEntry> GetLogs(string filter = null)` | `YamaEngine/Core/EngineSystems.cs` | 475 |
| `GetMaterialLibrary` | `WorldSystemsBootstrap` | `MaterialLibrary? GetMaterialLibrary()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 1019 |
| `GetMissingRecords` | `Localization` | `IReadOnlyList<MissingStringRecord> GetMissingRecords()` | `YamaEngine/Core/LocalizationSystem.cs` | 919 |
| `GetPhysicsSystem` | `WorldSystemsBootstrap` | `PhysicsSystem? GetPhysicsSystem()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 1028 |
| `GetPoint` | `Spline` | `SplinePoint GetPoint(int i)` | `YamaEngine/Core/SplinePath.cs` | 34 |
| `GetPoints` | `Spline` | `SplinePoint[] GetPoints()` | `YamaEngine/Core/SplinePath.cs` | 177 |
| `GetPrimary` | `FontFallbackChain` | `string? GetPrimary(string languageCode)` | `YamaEngine/Core/LocalizationSystem.cs` | 179 |
| `GetRHIDevice` | `WorldSystemsBootstrap` | `RHIDevice? GetRHIDevice()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 1001 |
| `GetRegisteredComponents` | `GameFeaturesSubsystem` | `IReadOnlyDictionary<Type, string> GetRegisteredComponents()` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1211 |
| `GetRenderGraph` | `WorldSystemsBootstrap` | `RenderGraph? GetRenderGraph()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 1007 |
| `GetReport` | `CoroutineSystem` | `static string GetReport()` | `YamaEngine/Core/CoroutineSystem.cs` | 417 |
| `GetSceneRenderer` | `WorldSystemsBootstrap` | `SceneRendererReal? GetSceneRenderer()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 1010 |
| `GetScriptEngine` | `WorldSystemsBootstrap` | `ScriptEngine? GetScriptEngine()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 1037 |
| `GetSlotMetaPath` | `SaveSlotManager` | `string GetSlotMetaPath(int slot)` | `YamaEngine/Core/SaveSystem.cs` | 392 |
| `GetSlotPath` | `SaveSlotManager` | `string GetSlotPath(int slot)` | `YamaEngine/Core/SaveSystem.cs` | 390 |
| `GetStats` | `Localization` | `LocalizationStats GetStats()` | `YamaEngine/Core/LocalizationSystem.cs` | 950 |
| `GetStats` | `ThreadPoolManager` | `ThreadPoolStats GetStats()` | `YamaEngine/Core/ThreadPoolManager.cs` | 168 |
| `GetStatsText` | `LocalizationSystem` | `string GetStatsText()` | `YamaEngine/Core/LocalizationSystem.cs` | 1040 |
| `GetStatusReport` | `GameFeaturesSubsystem` | `string GetStatusReport()` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1275 |
| `GetSubscriptionReport` | `EventBus` | `static string GetSubscriptionReport()` | `YamaEngine/Core/EventBus.cs` | 360 |
| `GetSubsystem` | `GameFeaturesSubsystem` | `object? GetSubsystem(string name)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 812 |
| `GetSubsystemInfos` | `WorldSystemsBootstrap` | `IReadOnlyList<SubsystemInfo> GetSubsystemInfos()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 1043 |
| `GetSummary` | `RuntimePerformance` | `string GetSummary()` | `YamaEngine/Core/EngineSystems.cs` | 261 |
| `GetSwapChain` | `WorldSystemsBootstrap` | `SwapChain? GetSwapChain()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 1004 |
| `GetTable` | `Localization` | `StringTable? GetTable(string localeTag)` | `YamaEngine/Core/LocalizationSystem.cs` | 587 |
| `GetTerrainRenderer` | `WorldSystemsBootstrap` | `TerrainRenderer? GetTerrainRenderer()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 1022 |
| `GetTimingReport` | `ModuleManager` | `static ModuleTimingInfo[] GetTimingReport()` | `YamaEngine/Core/EngineModule.cs` | 402 |
| `GetUISystem` | `WorldSystemsBootstrap` | `UISystem? GetUISystem()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 1034 |
| `GetWorldRenderPipeline` | `WorldSystemsBootstrap` | `WorldRenderPipeline? GetWorldRenderPipeline()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 1016 |
| `GetWorldRenderer` | `WorldSystemsBootstrap` | `WorldRenderer? GetWorldRenderer()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 1013 |
| `Global` | `YamaRandom` | `static YamaRandom Global` | `YamaEngine/Core/MathUtils.cs` | 30 |
| `GlobalTimeScale` | `EngineSystems` | `float GlobalTimeScale = 1.0f` | `YamaEngine/Core/EngineSystems.cs` | 49 |
| `GraphicsAPI` | `BootstrapConfig` | `GraphicsAPI GraphicsAPI` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 70 |
| `GraphicsQueue` | `EngineBootstrap` | `RHICommandQueue GraphicsQueue` | `YamaEngine/Core/EngineBootstrap.cs` | 50 |
| `GraphicsQueue` | `RHIModule` | `RHICommandQueue GraphicsQueue` | `YamaEngine/Core/EngineRuntimeModules.cs` | 55 |
| `GravityStrength` | `EngineScene` | `float GravityStrength = 9.81f` | `YamaEngine/Core/EngineCore.cs` | 95 |
| `GridCellSize` | `WorldStreamingConfig` | `int GridCellSize = 256` | `YamaEngine/Core/EngineBootstrap.cs` | 697 |
| `Guid` | `AssetHandle` | `Guid Guid` | `YamaEngine/Core/AssetHandle.cs` | 16 |
| `Guid` | `ResourceReference` | `string Guid` | `YamaEngine/Core/SaveSystem.cs` | 109 |
| `HSVToRGB` | `ColorUtils` | `static Vector4 HSVToRGB(float h, float s, float v, float a = 1)` | `YamaEngine/Core/MathUtils.cs` | 413 |
| `HalfToFloat` | `HalfPrecision` | `static float HalfToFloat(ushort h)` | `YamaEngine/Core/MathUtils.cs` | 357 |
| `Handle` | `SoftAssetPtr` | `AssetHandle Handle` | `YamaEngine/Core/AssetHandle.cs` | 98 |
| `Handle` | `ThreadPoolStats` | `TaskHandle Handle` | `YamaEngine/Core/ThreadPoolManager.cs` | 203 |
| `Handle` | `TimerEntry` | `TimerHandle Handle` | `YamaEngine/Core/TimeManager.cs` | 315 |
| `Handled` | `EngineEvent` | `bool Handled` | `YamaEngine/Core/EventBus.cs` | 31 |
| `Handler` | `CheatCommand` | `Func<string[], string>? Handler` | `YamaEngine/Core/CheatManager.cs` | 227 |
| `Has` | `FontFallbackChain` | `bool Has(string languageCode)` | `YamaEngine/Core/LocalizationSystem.cs` | 175 |
| `Has` | `FormatArguments` | `bool Has(string name)` | `YamaEngine/Core/LocalizationSystem.cs` | 221 |
| `Has` | `SparseSet` | `bool Has(int externalId)` | `YamaEngine/Core/NativeContainers.cs` | 309 |
| `HasError` | `CoroutineHandle` | `bool HasError` | `YamaEngine/Core/CoroutineSystem.cs` | 160 |
| `HasError` | `ModuleTimingInfo` | `readonly bool HasError` | `YamaEngine/Core/EngineModule.cs` | 111 |
| `Height` | `RendererConfig` | `int Height = 1080` | `YamaEngine/Core/EngineBootstrap.cs` | 790 |
| `Height` | `ReplayExporter` | `int Height = 1080` | `YamaEngine/Core/SaveSystem.cs` | 987 |
| `Height` | `SwapChain` | `int Height` | `YamaEngine/EngineSubsystemScaffold.cs` | 345 |
| `HexToRGB` | `ColorUtils` | `static Vector4 HexToRGB(uint hex)` | `YamaEngine/Core/MathUtils.cs` | 451 |
| `Hidden` | `CheatCommand` | `bool Hidden` | `YamaEngine/Core/CheatManager.cs` | 228 |
| `History` | `CheatManager` | `static IReadOnlyList<string> History` | `YamaEngine/Core/CheatManager.cs` | 21 |
| `HotInstall` | `GameFeaturesSubsystem` | `bool HotInstall(string manifestPath)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1144 |
| `HotReloadEnabled` | `Localization` | `bool HotReloadEnabled` | `YamaEngine/Core/LocalizationSystem.cs` | 473 |
| `HotUninstall` | `GameFeaturesSubsystem` | `bool HotUninstall(string featureName)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1157 |
| `IDs` | `SparseSet` | `ReadOnlySpan<int> IDs` | `YamaEngine/Core/NativeContainers.cs` | 400 |
| `IEngineModule` | `ModuleManager` | `static T? Get<T>() where T : class, IEngineModule` | `YamaEngine/Core/EngineModule.cs` | 170 |
| `INFINITY` | `MathConstants` | `const float INFINITY = float.PositiveInfinity` | `YamaEngine/Core/MathUtils.cs` | 113 |
| `Id` | `EventHandlerEntry` | `ulong Id` | `YamaEngine/Core/EventBus.cs` | 66 |
| `Id` | `Token` | `uint Id` | `YamaEngine/Core/NativeContainers.cs` | 422 |
| `IndexOf` | `NativeList` | `int IndexOf(T item)` | `YamaEngine/Core/NativeContainers.cs` | 85 |
| `IndirectLightingScale` | `ProbeFieldConfig` | `float IndirectLightingScale = 1.0f` | `YamaEngine/Core/EngineBootstrap.cs` | 638 |
| `InitDuration` | `ModuleMetadata` | `TimeSpan InitDuration` | `YamaEngine/Core/EngineModule.cs` | 93 |
| `InitDuration` | `SubsystemInfo` | `TimeSpan InitDuration` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 187 |
| `InitMs` | `ModuleTimingInfo` | `readonly double InitMs` | `YamaEngine/Core/EngineModule.cs` | 109 |
| `Initialize` | `AnimationModule` | `override bool Initialize()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 232 |
| `Initialize` | `AssetModule` | `override bool Initialize()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 186 |
| `Initialize` | `ConfigModule` | `override bool Initialize()` | `YamaEngine/Core/EngineModule.cs` | 519 |
| `Initialize` | `CoreModule` | `override bool Initialize()` | `YamaEngine/Core/EngineModule.cs` | 460 |
| `Initialize` | `ECSModule` | `override bool Initialize()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 160 |
| `Initialize` | `EngineBootstrap` | `void Initialize(EngineConfig? config = null)` | `YamaEngine/Core/EngineBootstrap.cs` | 164 |
| `Initialize` | `EngineModuleBase` | `virtual bool Initialize()` | `YamaEngine/Core/EngineModule.cs` | 63 |
| `Initialize` | `GameFeaturesSubsystem` | `void Initialize(EntityComponentSystem ecs, object? assetDatabase = null)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 788 |
| `Initialize` | `GameInstance` | `void Initialize()` | `YamaEngine/EngineSubsystemScaffold.cs` | 385 |
| `Initialize` | `InputModule` | `override bool Initialize()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 517 |
| `Initialize` | `JobModule` | `override bool Initialize()` | `YamaEngine/Core/EngineModule.cs` | 487 |
| `Initialize` | `LocalizationSystem` | `void Initialize(string defaultLocaleTag = "en-US", string fallbackLocaleTag = "en-US")` | `YamaEngine/Core/LocalizationSystem.cs` | 1017 |
| `Initialize` | `MaterialModule` | `override bool Initialize()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 455 |
| `Initialize` | `NetworkModule` | `override bool Initialize()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 544 |
| `Initialize` | `PhysicsModule` | `override bool Initialize()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 209 |
| `Initialize` | `PhysicsSystem` | `void Initialize()` | `YamaEngine/EngineSubsystemScaffold.cs` | 367 |
| `Initialize` | `RHIModule` | `override bool Initialize()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 80 |
| `Initialize` | `RenderModule` | `override bool Initialize()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 301 |
| `Initialize` | `ScriptModule` | `override bool Initialize()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 261 |
| `Initialize` | `UIModule` | `override bool Initialize()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 483 |
| `Initialize` | `VFSModule` | `override bool Initialize()` | `YamaEngine/Core/EngineModule.cs` | 534 |
| `Initialize` | `WorldModule` | `override bool Initialize()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 416 |
| `Initialize` | `WorldSystemsBootstrap` | `static WorldSystemsBootstrap Initialize(BootstrapConfig config)` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 317 |
| `InitializeAll` | `ModuleManager` | `static bool InitializeAll()` | `YamaEngine/Core/EngineModule.cs` | 188 |
| `InitializeOrder` | `SubsystemDependency` | `int InitializeOrder` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 218 |
| `InjectConfig` | `GameFeaturesSubsystem` | `void InjectConfig(object subsystem, string key, string value)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 816 |
| `Input` | `EngineBootstrap` | `InputSystem Input` | `YamaEngine/Core/EngineBootstrap.cs` | 98 |
| `Input` | `InputModule` | `InputSystem Input` | `YamaEngine/Core/EngineRuntimeModules.cs` | 515 |
| `InsertPoint` | `Spline` | `void InsertPoint(int index, Vector3 pos)` | `YamaEngine/Core/SplinePath.cs` | 43 |
| `Instance` | `EngineBootstrap` | `static EngineBootstrap Instance` | `YamaEngine/Core/EngineBootstrap.cs` | 40 |
| `Instance` | `GameFeaturesSubsystem` | `static GameFeaturesSubsystem Instance` | `YamaEngine/Core/GameFeaturesSystem.cs` | 706 |
| `Instance` | `Localization` | `static Localization Instance` | `YamaEngine/Core/LocalizationSystem.cs` | 451 |
| `Instance` | `TimeManager` | `static TimeManager Instance` | `YamaEngine/Core/TimeManager.cs` | 25 |
| `Interval` | `TimerEntry` | `float Interval` | `YamaEngine/Core/TimeManager.cs` | 318 |
| `InverseLerp` | `MathUtils` | `static float InverseLerp(float a, float b, float value)` | `YamaEngine/Core/MathUtils.cs` | 150 |
| `IsActive` | `EngineScene` | `bool IsActive = true` | `YamaEngine/Core/EngineCore.cs` | 97 |
| `IsBusy` | `SaveSlotManager` | `bool IsBusy` | `YamaEngine/Core/SaveSystem.cs` | 370 |
| `IsComplete` | `TaskHandle` | `bool IsComplete` | `YamaEngine/Core/ThreadPoolManager.cs` | 217 |
| `IsCompleted` | `CoroutineHandle` | `bool IsCompleted` | `YamaEngine/Core/CoroutineSystem.cs` | 157 |
| `IsDirty` | `EngineScene` | `bool IsDirty` | `YamaEngine/Core/EngineCore.cs` | 96 |
| `IsEditorMode` | `EngineBootstrap` | `bool IsEditorMode` | `YamaEngine/Core/EngineBootstrap.cs` | 143 |
| `IsEmpty` | `RingBuffer` | `bool IsEmpty` | `YamaEngine/Core/NativeContainers.cs` | 237 |
| `IsEmpty` | `SaveSlotInfo` | `bool IsEmpty = true` | `YamaEngine/Core/SaveSystem.cs` | 98 |
| `IsFull` | `RingBuffer` | `bool IsFull` | `YamaEngine/Core/NativeContainers.cs` | 236 |
| `IsGamePaused` | `TimeManager` | `bool IsGamePaused` | `YamaEngine/Core/TimeManager.cs` | 112 |
| `IsInitialized` | `EngineModuleBase` | `bool IsInitialized` | `YamaEngine/Core/EngineModule.cs` | 70 |
| `IsInitialized` | `ModuleManager` | `static bool IsInitialized` | `YamaEngine/Core/EngineModule.cs` | 144 |
| `IsInitialized` | `SubsystemInfo` | `bool IsInitialized` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 184 |
| `IsInitialized` | `WorldSystemsBootstrap` | `bool IsInitialized` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 290 |
| `IsKeyframe` | `ReplayFrame` | `bool IsKeyframe` | `YamaEngine/Core/SaveSystem.cs` | 646 |
| `IsLoaded` | `AssetHandleRegistry` | `static bool IsLoaded(AssetHandle handle)` | `YamaEngine/Core/AssetHandle.cs` | 81 |
| `IsLoaded` | `GameFeaturePlugin` | `bool IsLoaded` | `YamaEngine/Core/GameFeaturesSystem.cs` | 271 |
| `IsLoaded` | `SoftAssetPtr` | `bool IsLoaded` | `YamaEngine/Core/AssetHandle.cs` | 99 |
| `IsLocaleRegistered` | `Localization` | `bool IsLocaleRegistered(string tag)` | `YamaEngine/Core/LocalizationSystem.cs` | 542 |
| `IsMain` | `SceneCamera` | `bool IsMain = true` | `YamaEngine/Core/EngineCore.cs` | 181 |
| `IsOrtho` | `ViewportCamera` | `bool IsOrtho` | `YamaEngine/Core/EngineSystems.cs` | 279 |
| `IsOrthographic` | `SceneCamera` | `bool IsOrthographic` | `YamaEngine/Core/EngineCore.cs` | 180 |
| `IsPaused` | `EngineBootstrap` | `bool IsPaused` | `YamaEngine/Core/EngineBootstrap.cs` | 140 |
| `IsPaused` | `EngineSystems` | `bool IsPaused` | `YamaEngine/Core/EngineSystems.cs` | 48 |
| `IsPaused` | `Time` | `static bool IsPaused` | `YamaEngine/Core/Time.cs` | 57 |
| `IsPaused` | `TimeManager` | `bool IsPaused` | `YamaEngine/Core/TimeManager.cs` | 100 |
| `IsPlaying` | `EngineSystems` | `bool IsPlaying` | `YamaEngine/Core/EngineSystems.cs` | 47 |
| `IsRecording` | `ReplayRecorder` | `bool IsRecording` | `YamaEngine/Core/SaveSystem.cs` | 693 |
| `IsRegistered` | `CheatManager` | `static bool IsRegistered(string name)` | `YamaEngine/Core/CheatManager.cs` | 58 |
| `IsRepeating` | `TimerEntry` | `bool IsRepeating` | `YamaEngine/Core/TimeManager.cs` | 319 |
| `IsRunning` | `CoroutineHandle` | `bool IsRunning` | `YamaEngine/Core/CoroutineSystem.cs` | 154 |
| `IsRunning` | `EngineBootstrap` | `bool IsRunning` | `YamaEngine/Core/EngineBootstrap.cs` | 137 |
| `IsSelected` | `SceneObject` | `bool IsSelected` | `YamaEngine/Core/EngineCore.cs` | 142 |
| `IsServer` | `NetworkConfig` | `bool IsServer = false` | `YamaEngine/Core/EngineBootstrap.cs` | 729 |
| `IsShutdown` | `EngineModuleBase` | `bool IsShutdown` | `YamaEngine/Core/EngineModule.cs` | 73 |
| `IsStatic` | `SceneObject` | `bool IsStatic` | `YamaEngine/Core/EngineCore.cs` | 148 |
| `IsValid` | `AssetHandle` | `bool IsValid` | `YamaEngine/Core/AssetHandle.cs` | 25 |
| `IsValid` | `TimerHandle` | `bool IsValid` | `YamaEngine/Core/TimeManager.cs` | 330 |
| `IsVisible` | `SceneObject` | `bool IsVisible = true` | `YamaEngine/Core/EngineCore.cs` | 141 |
| `Japanese` | `LocalePresets` | `static readonly LocaleInfo Japanese =` | `YamaEngine/Core/LocalizationSystem.cs` | 87 |
| `Key` | `LocalizedStringEntry` | `string Key` | `YamaEngine/Core/LocalizationSystem.cs` | 130 |
| `Key` | `MissingStringRecord` | `readonly string Key` | `YamaEngine/Core/LocalizationSystem.cs` | 237 |
| `KeyframeInterval` | `ReplayRecorder` | `int KeyframeInterval = 60` | `YamaEngine/Core/SaveSystem.cs` | 689 |
| `Korean` | `LocalePresets` | `static readonly LocaleInfo Korean =` | `YamaEngine/Core/LocalizationSystem.cs` | 90 |
| `LanguageCode` | `LocaleInfo` | `string LanguageCode` | `YamaEngine/Core/LocalizationSystem.cs` | 42 |
| `LastMs` | `PhaseStat` | `double LastMs` | `YamaEngine/Core/EngineBootstrap.cs` | 844 |
| `LastSavedAtLocal` | `SaveSlotInfo` | `DateTime LastSavedAtLocal = DateTime.Now` | `YamaEngine/Core/SaveSystem.cs` | 88 |
| `Layer` | `SceneObject` | `int Layer` | `YamaEngine/Core/EngineCore.cs` | 146 |
| `LayerMask` | `SceneObject` | `uint LayerMask = 0xFFFFFFFF` | `YamaEngine/Core/EngineCore.cs` | 147 |
| `Length` | `Spline` | `float Length` | `YamaEngine/Core/SplinePath.cs` | 32 |
| `Lerp` | `MathUtils` | `static float Lerp(float a, float b, float t)` | `YamaEngine/Core/MathUtils.cs` | 138 |
| `Lerp` | `MathUtils` | `static Vector2 Lerp(Vector2 a, Vector2 b, float t)` | `YamaEngine/Core/MathUtils.cs` | 141 |
| `Lerp` | `MathUtils` | `static Vector3 Lerp(Vector3 a, Vector3 b, float t)` | `YamaEngine/Core/MathUtils.cs` | 144 |
| `Lerp` | `MathUtils` | `static Vector4 Lerp(Vector4 a, Vector4 b, float t)` | `YamaEngine/Core/MathUtils.cs` | 147 |
| `Level` | `LogEntry` | `string Level` | `YamaEngine/Core/EngineSystems.cs` | 460 |
| `LevelName` | `ReplayMetadata` | `string LevelName = ""` | `YamaEngine/Core/SaveSystem.cs` | 665 |
| `LevelName` | `SaveFileHeader` | `string LevelName` | `YamaEngine/Core/SaveSystem.cs` | 59 |
| `LevelName` | `SaveSlotInfo` | `string LevelName = ""` | `YamaEngine/Core/SaveSystem.cs` | 84 |
| `LineThickness` | `EditorGrid` | `float LineThickness = 1f` | `YamaEngine/Core/EngineSystems.cs` | 447 |
| `Linear` | `Easing` | `static float Linear(float t)` | `YamaEngine/Core/MathUtils.cs` | 279 |
| `Load` | `GameFeaturePlugin` | `bool Load()` | `YamaEngine/Core/GameFeaturesSystem.cs` | 284 |
| `Load` | `PluginAssemblyLoadContext` | `override Assembly? Load(AssemblyName assemblyName)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 366 |
| `Load` | `ReplayPlayer` | `void Load(ReplayData data)` | `YamaEngine/Core/SaveSystem.cs` | 840 |
| `LoadAssetForFeature` | `GameFeaturesSubsystem` | `void LoadAssetForFeature(GameFeature owner, string path, string assetType, bool blocking)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1240 |
| `LoadAsync` | `SaveSlotManager` | `async Task<WorldSnapshot?> LoadAsync(int slot)` | `YamaEngine/Core/SaveSystem.cs` | 439 |
| `LoadFromFile` | `BinarySerializer` | `void LoadFromFile(string path)` | `YamaEngine/Core/SerializationSystem.cs` | 343 |
| `LoadGameAsync` | `SaveReplaySystem` | `Task<WorldSnapshot?> LoadGameAsync(int slot)` | `YamaEngine/Core/SaveSystem.cs` | 1212 |
| `LoadTable` | `Localization` | `void LoadTable(string path, LocaleInfo locale, string format)` | `YamaEngine/Core/LocalizationSystem.cs` | 599 |
| `LoadTable` | `LocalizationSystem` | `void LoadTable(string path, LocaleInfo locale, string format)` | `YamaEngine/Core/LocalizationSystem.cs` | 1036 |
| `LoadUnmanagedDll` | `PluginAssemblyLoadContext` | `override IntPtr LoadUnmanagedDll(string unmanagedDllName)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 388 |
| `LoadWithVersionCheck` | `SchemaVersion` | `object? LoadWithVersionCheck(byte[] data, int targetVersion)` | `YamaEngine/Core/SerializationSystem.cs` | 436 |
| `LoadedTableCount` | `LocalizationStats` | `int LoadedTableCount` | `YamaEngine/Core/LocalizationSystem.cs` | 990 |
| `LocaleInfo` | `LocaleInfo` | `LocaleInfo(string tag, string englishName, string nativeName,` | `YamaEngine/Core/LocalizationSystem.cs` | 48 |
| `LocaleTag` | `MissingStringRecord` | `readonly string LocaleTag` | `YamaEngine/Core/LocalizationSystem.cs` | 239 |
| `Log` | `EngineSystems` | `void Log(string message)` | `YamaEngine/Core/EngineSystems.cs` | 181 |
| `LogError` | `EngineSystems` | `void LogError(string message)` | `YamaEngine/Core/EngineSystems.cs` | 198 |
| `LogMissingStrings` | `Localization` | `bool LogMissingStrings` | `YamaEngine/Core/LocalizationSystem.cs` | 471 |
| `LogWarning` | `EngineSystems` | `void LogWarning(string message)` | `YamaEngine/Core/EngineSystems.cs` | 192 |
| `LookFrom` | `ViewportCamera` | `void LookFrom(string direction)` | `YamaEngine/Core/EngineSystems.cs` | 339 |
| `Magic` | `SaveFileHeader` | `const uint Magic = 0x41535953; // 'S','Y','S','A' little-endian` | `YamaEngine/Core/SaveSystem.cs` | 53 |
| `MajorLineInterval` | `EditorGrid` | `int MajorLineInterval = 10` | `YamaEngine/Core/EngineSystems.cs` | 446 |
| `ManagedMemoryKB` | `EnginePerformance` | `long ManagedMemoryKB` | `YamaEngine/Core/EngineCore.cs` | 61 |
| `Manifest` | `GameFeature` | `PluginManifest? Manifest` | `YamaEngine/Core/GameFeaturesSystem.cs` | 213 |
| `MasculineText` | `LocalizedStringEntry` | `string? MasculineText` | `YamaEngine/Core/LocalizationSystem.cs` | 136 |
| `MasterVolume` | `EngineConfig` | `float MasterVolume = 1.0f` | `YamaEngine/Core/EngineBootstrap.cs` | 603 |
| `MaterialCount` | `EnginePerformance` | `int MaterialCount` | `YamaEngine/Core/EngineCore.cs` | 67 |
| `MaterialId` | `SceneObject` | `Guid MaterialId` | `YamaEngine/Core/EngineCore.cs` | 150 |
| `MaterialSystem` | `EngineBootstrap` | `MaterialEditorSystem MaterialSystem` | `YamaEngine/Core/EngineBootstrap.cs` | 89 |
| `MaterialSystem` | `MaterialModule` | `MaterialEditorSystem MaterialSystem` | `YamaEngine/Core/EngineRuntimeModules.cs` | 453 |
| `MaxBodies` | `PhysicsConfig` | `int MaxBodies = 65536` | `YamaEngine/Core/EngineBootstrap.cs` | 689 |
| `MaxBounces` | `PathTracerConfig` | `int MaxBounces = 8` | `YamaEngine/Core/EngineBootstrap.cs` | 653 |
| `MaxBounces` | `ProbeFieldConfig` | `int MaxBounces = 2` | `YamaEngine/Core/EngineBootstrap.cs` | 637 |
| `MaxBufferMemory` | `BootstrapConfig` | `ulong MaxBufferMemory` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 85 |
| `MaxClusterGroups` | `MicroClusterConfig` | `int MaxClusterGroups = 1_000_000` | `YamaEngine/Core/EngineBootstrap.cs` | 623 |
| `MaxConcurrentLoads` | `WorldStreamingConfig` | `int MaxConcurrentLoads = 4` | `YamaEngine/Core/EngineBootstrap.cs` | 701 |
| `MaxConnections` | `NetworkConfig` | `int MaxConnections = 64` | `YamaEngine/Core/EngineBootstrap.cs` | 727 |
| `MaxContacts` | `PhysicsConfig` | `int MaxContacts = 32768` | `YamaEngine/Core/EngineBootstrap.cs` | 690 |
| `MaxDelta` | `GameTimer` | `double MaxDelta` | `YamaEngine/Core/GameTimer.cs` | 70 |
| `MaxDeltaTime` | `TimeManager` | `float MaxDeltaTime` | `YamaEngine/Core/TimeManager.cs` | 54 |
| `MaxEntries` | `LogEntry` | `int MaxEntries = 1000` | `YamaEngine/Core/EngineSystems.cs` | 464 |
| `MaxParticles` | `EngineConfig` | `int MaxParticles = 1_000_000` | `YamaEngine/Core/EngineBootstrap.cs` | 599 |
| `MaxSlots` | `SaveSlotManager` | `int MaxSlots = 20` | `YamaEngine/Core/SaveSystem.cs` | 368 |
| `MaxTextureMemory` | `BootstrapConfig` | `ulong MaxTextureMemory` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 82 |
| `MaxTrailPoints` | `ReplayHighlighter` | `int MaxTrailPoints = 300` | `YamaEngine/Core/SaveSystem.cs` | 1125 |
| `MaxVisibleClusters` | `MicroClusterConfig` | `int MaxVisibleClusters = 65536` | `YamaEngine/Core/EngineBootstrap.cs` | 624 |
| `MemoryBudgetMB` | `WorldStreamingConfig` | `long MemoryBudgetMB = 4096` | `YamaEngine/Core/EngineBootstrap.cs` | 700 |
| `MeshAssetId` | `SceneObject` | `Guid MeshAssetId` | `YamaEngine/Core/EngineCore.cs` | 149 |
| `Message` | `LogEntry` | `string Message` | `YamaEngine/Core/EngineSystems.cs` | 459 |
| `MicroCluster` | `EngineBootstrap` | `MicroClusterVirtualGeometry? MicroCluster` | `YamaEngine/Core/EngineBootstrap.cs` | 123 |
| `MicroCluster` | `RenderModule` | `MicroClusterVirtualGeometry? MicroCluster` | `YamaEngine/Core/EngineRuntimeModules.cs` | 286 |
| `MicroCluster` | `RendererConfig` | `MicroClusterVirtualGeometry? MicroCluster` | `YamaEngine/Core/EngineBootstrap.cs` | 791 |
| `MicroClusterClusterMaxTriangles` | `BootstrapConfig` | `int MicroClusterClusterMaxTriangles` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 97 |
| `MicroClusterEnabled` | `WorldSystemsBootstrap` | `bool MicroClusterEnabled` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 293 |
| `MicroClusterVisibilityBufferSize` | `BootstrapConfig` | `int MicroClusterVisibilityBufferSize` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 100 |
| `Microseconds` | `MicroTimer` | `double Microseconds` | `YamaEngine/Core/GameTimer.cs` | 183 |
| `Milliseconds` | `MicroTimer` | `double Milliseconds` | `YamaEngine/Core/GameTimer.cs` | 187 |
| `MinEngineVersion` | `PluginManifest` | `string MinEngineVersion` | `YamaEngine/Core/GameFeaturesSystem.cs` | 112 |
| `MissingKeyCount` | `LocalizationStats` | `int MissingKeyCount` | `YamaEngine/Core/LocalizationSystem.cs` | 994 |
| `MissingStringRecord` | `MissingStringRecord` | `MissingStringRecord(string key, string localeTag)` | `YamaEngine/Core/LocalizationSystem.cs` | 243 |
| `MissingTextFormat` | `Localization` | `string MissingTextFormat` | `YamaEngine/Core/LocalizationSystem.cs` | 469 |
| `Mode` | `DeferredEvent` | `DispatchMode Mode` | `YamaEngine/Core/EventBus.cs` | 92 |
| `Mode` | `GizmoSystem` | `GizmoMode Mode = GizmoMode.Translate` | `YamaEngine/Core/EngineSystems.cs` | 425 |
| `Mode` | `SplinePathFollower` | `PathFollowMode Mode = PathFollowMode.PositionOnly` | `YamaEngine/Core/SplinePath.cs` | 297 |
| `Mode` | `TSRConfig` | `TSRMode Mode = TSRMode.TSR` | `YamaEngine/Core/EngineBootstrap.cs` | 643 |
| `Module` | `GameFeaturePlugin` | `IGameFeatureModule? Module` | `YamaEngine/Core/GameFeaturesSystem.cs` | 274 |
| `Module` | `ModuleMetadata` | `IEngineModule Module` | `YamaEngine/Core/EngineModule.cs` | 91 |
| `ModuleCount` | `ModuleManager` | `static int ModuleCount` | `YamaEngine/Core/EngineModule.cs` | 145 |
| `ModuleMetadata` | `ModuleMetadata` | `ModuleMetadata(IEngineModule module)` | `YamaEngine/Core/EngineModule.cs` | 97 |
| `ModuleTimingInfo` | `ModuleTimingInfo` | `ModuleTimingInfo(string name, ModuleState state, double initMs, double postInitMs, bool hasError)` | `YamaEngine/Core/EngineModule.cs` | 113 |
| `Move` | `SceneCamera` | `void Move(Vector3 offset)` | `YamaEngine/Core/EngineCore.cs` | 207 |
| `MoveNext` | `Enumerator` | `bool MoveNext()` | `YamaEngine/Core/NativeContainers.cs` | 132 |
| `MovementSpeed` | `SceneCamera` | `float MovementSpeed = 10f` | `YamaEngine/Core/EngineCore.cs` | 183 |
| `Name` | `AnimationModule` | `override string Name` | `YamaEngine/Core/EngineRuntimeModules.cs` | 226 |
| `Name` | `AssetModule` | `override string Name` | `YamaEngine/Core/EngineRuntimeModules.cs` | 177 |
| `Name` | `CheatCommand` | `string Name` | `YamaEngine/Core/CheatManager.cs` | 224 |
| `Name` | `CheatCommandAttribute` | `string Name` | `YamaEngine/Core/CheatManager.cs` | 236 |
| `Name` | `ConfigModule` | `override string Name` | `YamaEngine/Core/EngineModule.cs` | 515 |
| `Name` | `CoreModule` | `override string Name` | `YamaEngine/Core/EngineModule.cs` | 457 |
| `Name` | `ECSModule` | `override string Name` | `YamaEngine/Core/EngineRuntimeModules.cs` | 154 |
| `Name` | `EngineModuleAttribute` | `string Name` | `YamaEngine/Core/EngineModule.cs` | 447 |
| `Name` | `EngineModuleBase` | `abstract string Name` | `YamaEngine/Core/EngineModule.cs` | 59 |
| `Name` | `EngineScene` | `string Name = "Untitled"` | `YamaEngine/Core/EngineCore.cs` | 87 |
| `Name` | `EntitySnapshot` | `string Name = ""` | `YamaEngine/Core/SaveSystem.cs` | 133 |
| `Name` | `GameFeature` | `string Name` | `YamaEngine/Core/GameFeaturesSystem.cs` | 174 |
| `Name` | `InputModule` | `override string Name` | `YamaEngine/Core/EngineRuntimeModules.cs` | 511 |
| `Name` | `JobModule` | `override string Name` | `YamaEngine/Core/EngineModule.cs` | 481 |
| `Name` | `MaterialModule` | `override string Name` | `YamaEngine/Core/EngineRuntimeModules.cs` | 449 |
| `Name` | `ModuleTimingInfo` | `readonly string Name` | `YamaEngine/Core/EngineModule.cs` | 107 |
| `Name` | `NetworkModule` | `override string Name` | `YamaEngine/Core/EngineRuntimeModules.cs` | 534 |
| `Name` | `PhysicsModule` | `override string Name` | `YamaEngine/Core/EngineRuntimeModules.cs` | 203 |
| `Name` | `PluginManifest` | `string Name` | `YamaEngine/Core/GameFeaturesSystem.cs` | 79 |
| `Name` | `RHIModule` | `override string Name` | `YamaEngine/Core/EngineRuntimeModules.cs` | 47 |
| `Name` | `RenderModule` | `override string Name` | `YamaEngine/Core/EngineRuntimeModules.cs` | 280 |
| `Name` | `ReplayMetadata` | `string Name = ""` | `YamaEngine/Core/SaveSystem.cs` | 663 |
| `Name` | `SaveReplaySystem` | `string Name` | `YamaEngine/Core/SaveSystem.cs` | 1159 |
| `Name` | `SceneCamera` | `string Name = "Main Camera"` | `YamaEngine/Core/EngineCore.cs` | 172 |
| `Name` | `SceneObject` | `string Name = "New Entity"` | `YamaEngine/Core/EngineCore.cs` | 136 |
| `Name` | `ScriptModule` | `override string Name` | `YamaEngine/Core/EngineRuntimeModules.cs` | 252 |
| `Name` | `SubsystemInfo` | `string Name` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 178 |
| `Name` | `TaskHandle` | `string Name` | `YamaEngine/Core/ThreadPoolManager.cs` | 216 |
| `Name` | `UIModule` | `override string Name` | `YamaEngine/Core/EngineRuntimeModules.cs` | 474 |
| `Name` | `VFSModule` | `override string Name` | `YamaEngine/Core/EngineModule.cs` | 530 |
| `Name` | `WorldModule` | `override string Name` | `YamaEngine/Core/EngineRuntimeModules.cs` | 404 |
| `Names` | `FormatArguments` | `IEnumerable<string> Names` | `YamaEngine/Core/LocalizationSystem.cs` | 224 |
| `NativeList` | `NativeList` | `NativeList(int capacity)` | `YamaEngine/Core/NativeContainers.cs` | 26 |
| `NativeName` | `LocaleInfo` | `string NativeName` | `YamaEngine/Core/LocalizationSystem.cs` | 40 |
| `Navigation` | `EngineBootstrap` | `NavigationSystem Navigation` | `YamaEngine/Core/EngineBootstrap.cs` | 86 |
| `Navigation` | `WorldModule` | `NavigationSystem Navigation` | `YamaEngine/Core/EngineRuntimeModules.cs` | 409 |
| `Near` | `ViewportCamera` | `float Near = 0.1f` | `YamaEngine/Core/EngineSystems.cs` | 277 |
| `NearClip` | `SceneCamera` | `float NearClip = 0.1f` | `YamaEngine/Core/EngineCore.cs` | 177 |
| `NearLoadRadius` | `WorldStreamingConfig` | `float NearLoadRadius = 500.0f` | `YamaEngine/Core/EngineBootstrap.cs` | 698 |
| `NearPlane` | `RenderCamera` | `float NearPlane = 0.1f` | `YamaEngine/Core/EngineBootstrap.cs` | 757 |
| `Network` | `EngineBootstrap` | `NetworkReplicationSystem? Network` | `YamaEngine/Core/EngineBootstrap.cs` | 95 |
| `Network` | `NetworkModule` | `NetworkReplicationSystem? Network` | `YamaEngine/Core/EngineRuntimeModules.cs` | 538 |
| `NetworkTime` | `EnginePerformance` | `float NetworkTime` | `YamaEngine/Core/EngineCore.cs` | 56 |
| `NeutralText` | `LocalizedStringEntry` | `string? NeutralText` | `YamaEngine/Core/LocalizationSystem.cs` | 140 |
| `New` | `AssetHandle` | `static AssetHandle New(string typeName, string? debugName = null)` | `YamaEngine/Core/AssetHandle.cs` | 52 |
| `NewGuid` | `SceneObject` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Core/EngineCore.cs` | 135 |
| `NewState` | `GameFeatureStateChangedEventArgs` | `GameFeatureState NewState` | `YamaEngine/Core/GameFeaturesSystem.cs` | 681 |
| `Next` | `YamaRandom` | `int Next()` | `YamaEngine/Core/MathUtils.cs` | 54 |
| `Next` | `YamaRandom` | `int Next(int max)` | `YamaEngine/Core/MathUtils.cs` | 56 |
| `Next` | `YamaRandom` | `int Next(int min, int max)` | `YamaEngine/Core/MathUtils.cs` | 62 |
| `NextDouble` | `YamaRandom` | `double NextDouble()` | `YamaEngine/Core/MathUtils.cs` | 77 |
| `NextFloat` | `YamaRandom` | `float NextFloat()` | `YamaEngine/Core/MathUtils.cs` | 69 |
| `NextFloat` | `YamaRandom` | `float NextFloat(float min, float max)` | `YamaEngine/Core/MathUtils.cs` | 71 |
| `NextVector2` | `YamaRandom` | `Vector2 NextVector2(float min = 0, float max = 1)` | `YamaEngine/Core/MathUtils.cs` | 79 |
| `NextVector3` | `YamaRandom` | `Vector3 NextVector3(float min = 0, float max = 1)` | `YamaEngine/Core/MathUtils.cs` | 81 |
| `NormalizeAngle` | `MathUtils` | `static float NormalizeAngle(float degrees)` | `YamaEngine/Core/MathUtils.cs` | 186 |
| `NormalizeRadian` | `MathUtils` | `static float NormalizeRadian(float radians)` | `YamaEngine/Core/MathUtils.cs` | 195 |
| `ObjectLayerCount` | `PhysicsConfig` | `int ObjectLayerCount = 4096` | `YamaEngine/Core/EngineBootstrap.cs` | 692 |
| `Offset` | `BinarySerializer` | `int Offset` | `YamaEngine/Core/SerializationSystem.cs` | 31 |
| `OldState` | `GameFeatureStateChangedEventArgs` | `GameFeatureState OldState` | `YamaEngine/Core/GameFeaturesSystem.cs` | 678 |
| `OnCommandExecuted` | `CheatManager` | `static event Action<string, bool, string>? OnCommandExecuted` | `YamaEngine/Core/CheatManager.cs` | 24 |
| `OnEngineStart` | `EngineSystems` | `event Action OnEngineStart` | `YamaEngine/Core/EngineSystems.cs` | 50 |
| `OnEngineStop` | `EngineSystems` | `event Action OnEngineStop` | `YamaEngine/Core/EngineSystems.cs` | 52 |
| `OnEngineTick` | `EngineSystems` | `event Action OnEngineTick` | `YamaEngine/Core/EngineSystems.cs` | 51 |
| `OnFPSChanged` | `GameTimer` | `event Action<int>? OnFPSChanged` | `YamaEngine/Core/GameTimer.cs` | 77 |
| `OnLoadCompleted` | `SaveSlotManager` | `event Action<int, WorldSnapshot?>? OnLoadCompleted` | `YamaEngine/Core/SaveSystem.cs` | 374 |
| `OnLocaleChanged` | `Localization` | `event Action<LocaleInfo, LocaleInfo>? OnLocaleChanged` | `YamaEngine/Core/LocalizationSystem.cs` | 499 |
| `OnLogAdded` | `LogEntry` | `event Action<LogEntry> OnLogAdded` | `YamaEngine/Core/EngineSystems.cs` | 465 |
| `OnLogMessage` | `EngineSystems` | `event Action<string> OnLogMessage` | `YamaEngine/Core/EngineSystems.cs` | 53 |
| `OnLoop` | `SplinePathFollower` | `event Action? OnPathComplete, OnWaypointReached, OnLoop` | `YamaEngine/Core/SplinePath.cs` | 302 |
| `OnMainThreadRequest` | `ThreadPoolManager` | `event Action<Action>? OnMainThreadRequest` | `YamaEngine/Core/ThreadPoolManager.cs` | 114 |
| `OnMissingString` | `Localization` | `event Action<MissingStringRecord>? OnMissingString` | `YamaEngine/Core/LocalizationSystem.cs` | 505 |
| `OnPlaybackFinished` | `ReplayPlayer` | `event Action? OnPlaybackFinished` | `YamaEngine/Core/SaveSystem.cs` | 834 |
| `OnResize` | `EngineBootstrap` | `void OnResize(int width, int height)` | `YamaEngine/Core/EngineBootstrap.cs` | 497 |
| `OnSaveCompleted` | `SaveSlotManager` | `event Action<int>? OnSaveCompleted` | `YamaEngine/Core/SaveSystem.cs` | 372 |
| `OnSelectionChanged` | `SelectionSystem` | `event Action<Assets.SceneObject> OnSelectionChanged` | `YamaEngine/Core/EngineSystems.cs` | 376 |
| `OnTableReloaded` | `Localization` | `event Action<LocaleInfo>? OnTableReloaded` | `YamaEngine/Core/LocalizationSystem.cs` | 502 |
| `OnUnitCircle` | `YamaRandom` | `Vector2 OnUnitCircle()` | `YamaEngine/Core/MathUtils.cs` | 95 |
| `OnUnitSphere` | `YamaRandom` | `Vector3 OnUnitSphere()` | `YamaEngine/Core/MathUtils.cs` | 84 |
| `Optional` | `GameFeatureAction` | `string Optional(string key, string defaultValue = "")` | `YamaEngine/Core/GameFeaturesSystem.cs` | 444 |
| `Orbit` | `ViewportCamera` | `void Orbit(float dx, float dy)` | `YamaEngine/Core/EngineSystems.cs` | 308 |
| `Order` | `SubsystemDependency` | `int Order` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 220 |
| `OrthoSize` | `ViewportCamera` | `float OrthoSize = 10f` | `YamaEngine/Core/EngineSystems.cs` | 280 |
| `OrthographicSize` | `SceneCamera` | `float OrthographicSize = 5f` | `YamaEngine/Core/EngineCore.cs` | 179 |
| `OutputDirectory` | `ReplayExporter` | `string OutputDirectory` | `YamaEngine/Core/SaveSystem.cs` | 983 |
| `OutputWindow` | `EngineConfig` | `IntPtr OutputWindow = IntPtr.Zero` | `YamaEngine/Core/EngineBootstrap.cs` | 577 |
| `Owner` | `GameFeatureAction` | `GameFeature? Owner` | `YamaEngine/Core/GameFeaturesSystem.cs` | 422 |
| `PI` | `MathConstants` | `const float PI = MathF.PI` | `YamaEngine/Core/MathUtils.cs` | 105 |
| `PI2` | `MathConstants` | `const float PI2 = MathF.PI * 2` | `YamaEngine/Core/MathUtils.cs` | 106 |
| `PI_OVER_2` | `MathConstants` | `const float PI_OVER_2 = MathF.PI / 2` | `YamaEngine/Core/MathUtils.cs` | 107 |
| `PI_OVER_4` | `MathConstants` | `const float PI_OVER_4 = MathF.PI / 4` | `YamaEngine/Core/MathUtils.cs` | 108 |
| `Pan` | `ViewportCamera` | `void Pan(float dx, float dy)` | `YamaEngine/Core/EngineSystems.cs` | 315 |
| `Parameters` | `GameFeatureAction` | `Dictionary<string, string> Parameters` | `YamaEngine/Core/GameFeaturesSystem.cs` | 425 |
| `Parameters` | `PluginManifestAction` | `Dictionary<string, string> Parameters` | `YamaEngine/Core/GameFeaturesSystem.cs` | 159 |
| `ParentId` | `EntitySnapshot` | `int ParentId = -1` | `YamaEngine/Core/SaveSystem.cs` | 135 |
| `ParentId` | `SceneObject` | `Guid ParentId` | `YamaEngine/Core/EngineCore.cs` | 145 |
| `Parse` | `AssetHandle` | `static AssetHandle Parse(string guidStr, string typeName, string? debugName = null)` | `YamaEngine/Core/AssetHandle.cs` | 35 |
| `ParticleTime` | `EnginePerformance` | `float ParticleTime` | `YamaEngine/Core/EngineCore.cs` | 54 |
| `Particles` | `EngineBootstrap` | `GPUParticleSystem Particles` | `YamaEngine/Core/EngineBootstrap.cs` | 80 |
| `Particles` | `RenderModule` | `GPUParticleSystem Particles` | `YamaEngine/Core/EngineRuntimeModules.cs` | 295 |
| `Path` | `EngineScene` | `string Path = ""` | `YamaEngine/Core/EngineCore.cs` | 88 |
| `Path` | `ResourceReference` | `string Path` | `YamaEngine/Core/SaveSystem.cs` | 111 |
| `PathTracer` | `EngineBootstrap` | `PathTracer? PathTracer` | `YamaEngine/Core/EngineBootstrap.cs` | 126 |
| `PathTracer` | `RenderModule` | `PathTracer? PathTracer` | `YamaEngine/Core/EngineRuntimeModules.cs` | 289 |
| `PathTracer` | `RendererConfig` | `PathTracer? PathTracer` | `YamaEngine/Core/EngineBootstrap.cs` | 794 |
| `Pause` | `CoroutineHandle` | `void Pause()` | `YamaEngine/Core/CoroutineSystem.cs` | 178 |
| `Pause` | `ReplayPlayer` | `void Pause()` | `YamaEngine/Core/SaveSystem.cs` | 856 |
| `Paused` | `GameTimer` | `bool Paused` | `YamaEngine/Core/GameTimer.cs` | 45 |
| `Peek` | `RingBuffer` | `T Peek()` | `YamaEngine/Core/NativeContainers.cs` | 266 |
| `Pending` | `ThreadPoolStats` | `int Pending` | `YamaEngine/Core/ThreadPoolManager.cs` | 181 |
| `PendingCount` | `ThreadPoolManager` | `int PendingCount` | `YamaEngine/Core/ThreadPoolManager.cs` | 33 |
| `Phases` | `EngineStats` | `IReadOnlyDictionary<string, PhaseStat> Phases` | `YamaEngine/Core/EngineBootstrap.cs` | 834 |
| `Physics` | `EngineBootstrap` | `PhysicsWorldReal Physics` | `YamaEngine/Core/EngineBootstrap.cs` | 65 |
| `PhysicsEngine` | `BootstrapConfig` | `PhysicsEngineType PhysicsEngine` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 130 |
| `PhysicsFixedTimestep` | `BootstrapConfig` | `float PhysicsFixedTimestep` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 133 |
| `PhysicsMaxSubSteps` | `BootstrapConfig` | `int PhysicsMaxSubSteps` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 136 |
| `PhysicsSystem` | `PhysicsSystem` | `PhysicsSystem(object? engineConfig)` | `YamaEngine/EngineSubsystemScaffold.cs` | 364 |
| `PhysicsTime` | `EnginePerformance` | `float PhysicsTime` | `YamaEngine/Core/EngineCore.cs` | 52 |
| `PhysicsWorld` | `PhysicsModule` | `IPhysicsWorld PhysicsWorld` | `YamaEngine/Core/EngineRuntimeModules.cs` | 207 |
| `Pitch` | `ViewportCamera` | `float Pitch = 0.35f` | `YamaEngine/Core/EngineSystems.cs` | 273 |
| `Play` | `ReplayPlayer` | `void Play()` | `YamaEngine/Core/SaveSystem.cs` | 849 |
| `PlayReplay` | `SaveReplaySystem` | `void PlayReplay(ReplayData data)` | `YamaEngine/Core/SaveSystem.cs` | 1197 |
| `PlayTimeSeconds` | `SaveFileHeader` | `float PlayTimeSeconds` | `YamaEngine/Core/SaveSystem.cs` | 61 |
| `PlayTimeSeconds` | `SaveSlotInfo` | `float PlayTimeSeconds` | `YamaEngine/Core/SaveSystem.cs` | 90 |
| `PlaybackSpeed` | `ReplayPlayer` | `float PlaybackSpeed = 1f` | `YamaEngine/Core/SaveSystem.cs` | 830 |
| `Plugin` | `GameFeature` | `GameFeaturePlugin? Plugin` | `YamaEngine/Core/GameFeaturesSystem.cs` | 204 |
| `PluginAssemblyLoadContext` | `PluginAssemblyLoadContext` | `PluginAssemblyLoadContext(string name, string mainAssemblyPath) : base(name, isCollectible: true)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 360 |
| `Plurals` | `LocalizedStringEntry` | `string[]? Plurals` | `YamaEngine/Core/LocalizationSystem.cs` | 134 |
| `PointCount` | `Spline` | `int PointCount` | `YamaEngine/Core/SplinePath.cs` | 30 |
| `PointInTriangle` | `MathUtils` | `static bool PointInTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)` | `YamaEngine/Core/MathUtils.cs` | 253 |
| `Port` | `NetworkConfig` | `int Port = 7777` | `YamaEngine/Core/EngineBootstrap.cs` | 726 |
| `PortugueseBR` | `LocalePresets` | `static readonly LocaleInfo PortugueseBR =` | `YamaEngine/Core/LocalizationSystem.cs` | 102 |
| `Position` | `RenderCamera` | `Vector3 Position` | `YamaEngine/Core/EngineBootstrap.cs` | 754 |
| `Position` | `SceneObject` | `Vector3 Position` | `YamaEngine/Core/EngineCore.cs` | 138 |
| `PostInitDuration` | `ModuleMetadata` | `TimeSpan PostInitDuration` | `YamaEngine/Core/EngineModule.cs` | 94 |
| `PostInitMs` | `ModuleTimingInfo` | `readonly double PostInitMs` | `YamaEngine/Core/EngineModule.cs` | 110 |
| `PostInitialize` | `CoreModule` | `override bool PostInitialize()` | `YamaEngine/Core/EngineModule.cs` | 469 |
| `PostInitialize` | `EngineModuleBase` | `virtual bool PostInitialize()` | `YamaEngine/Core/EngineModule.cs` | 64 |
| `PostProcess` | `EngineBootstrap` | `PostProcessingStack? PostProcess` | `YamaEngine/Core/EngineBootstrap.cs` | 127 |
| `PostProcess` | `RenderModule` | `PostProcessingStack? PostProcess` | `YamaEngine/Core/EngineRuntimeModules.cs` | 290 |
| `PostProcess` | `RendererConfig` | `PostProcessingStack? PostProcess` | `YamaEngine/Core/EngineBootstrap.cs` | 795 |
| `PreShutdown` | `EngineModuleBase` | `virtual void PreShutdown()` | `YamaEngine/Core/EngineModule.cs` | 66 |
| `Present` | `SwapChain` | `void Present(bool vsync)` | `YamaEngine/EngineSubsystemScaffold.cs` | 354 |
| `Priority` | `AnimationModule` | `override int Priority` | `YamaEngine/Core/EngineRuntimeModules.cs` | 227 |
| `Priority` | `AssetModule` | `override int Priority` | `YamaEngine/Core/EngineRuntimeModules.cs` | 178 |
| `Priority` | `ConfigModule` | `override int Priority` | `YamaEngine/Core/EngineModule.cs` | 516 |
| `Priority` | `CoreModule` | `override int Priority` | `YamaEngine/Core/EngineModule.cs` | 458 |
| `Priority` | `ECSModule` | `override int Priority` | `YamaEngine/Core/EngineRuntimeModules.cs` | 155 |
| `Priority` | `EngineModuleBase` | `virtual int Priority` | `YamaEngine/Core/EngineModule.cs` | 60 |
| `Priority` | `EventHandlerEntry` | `int Priority` | `YamaEngine/Core/EventBus.cs` | 71 |
| `Priority` | `InputModule` | `override int Priority` | `YamaEngine/Core/EngineRuntimeModules.cs` | 512 |
| `Priority` | `JobModule` | `override int Priority` | `YamaEngine/Core/EngineModule.cs` | 482 |
| `Priority` | `MaterialModule` | `override int Priority` | `YamaEngine/Core/EngineRuntimeModules.cs` | 450 |
| `Priority` | `NetworkModule` | `override int Priority` | `YamaEngine/Core/EngineRuntimeModules.cs` | 535 |
| `Priority` | `PhysicsModule` | `override int Priority` | `YamaEngine/Core/EngineRuntimeModules.cs` | 204 |
| `Priority` | `RHIModule` | `override int Priority` | `YamaEngine/Core/EngineRuntimeModules.cs` | 48 |
| `Priority` | `RenderModule` | `override int Priority` | `YamaEngine/Core/EngineRuntimeModules.cs` | 281 |
| `Priority` | `ScriptModule` | `override int Priority` | `YamaEngine/Core/EngineRuntimeModules.cs` | 253 |
| `Priority` | `ThreadPoolStats` | `int Priority` | `YamaEngine/Core/ThreadPoolManager.cs` | 205 |
| `Priority` | `UIModule` | `override int Priority` | `YamaEngine/Core/EngineRuntimeModules.cs` | 475 |
| `Priority` | `VFSModule` | `override int Priority` | `YamaEngine/Core/EngineModule.cs` | 531 |
| `Priority` | `WorldModule` | `override int Priority` | `YamaEngine/Core/EngineRuntimeModules.cs` | 405 |
| `ProbeField` | `EngineBootstrap` | `ProbeFieldGlobalIllumination? ProbeField` | `YamaEngine/Core/EngineBootstrap.cs` | 124 |
| `ProbeField` | `RenderModule` | `ProbeFieldGlobalIllumination? ProbeField` | `YamaEngine/Core/EngineRuntimeModules.cs` | 287 |
| `ProbeField` | `RendererConfig` | `ProbeFieldGlobalIllumination? ProbeField` | `YamaEngine/Core/EngineBootstrap.cs` | 792 |
| `ProbeFieldEnabled` | `WorldSystemsBootstrap` | `bool ProbeFieldEnabled` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 296 |
| `ProbeFieldMaxBounces` | `BootstrapConfig` | `int ProbeFieldMaxBounces` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 112 |
| `ProbeFieldSurfaceCacheScale` | `BootstrapConfig` | `float ProbeFieldSurfaceCacheScale` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 109 |
| `ProcessDeferredQueue` | `EventBus` | `static void ProcessDeferredQueue()` | `YamaEngine/Core/EventBus.cs` | 297 |
| `ProjectName` | `EngineSystems` | `string ProjectName = "Untitled"` | `YamaEngine/Core/EngineSystems.cs` | 46 |
| `ProjectPath` | `EngineSystems` | `string ProjectPath = ""` | `YamaEngine/Core/EngineSystems.cs` | 45 |
| `ProjectionMatrix` | `RenderCamera` | `Matrix4x4 ProjectionMatrix` | `YamaEngine/Core/EngineBootstrap.cs` | 765 |
| `ProjectionMatrix` | `SceneCamera` | `Matrix4x4 ProjectionMatrix` | `YamaEngine/Core/EngineCore.cs` | 192 |
| `ProjectionMatrix` | `ViewportCamera` | `Matrix4x4 ProjectionMatrix` | `YamaEngine/Core/EngineSystems.cs` | 293 |
| `Provides` | `GameFeature` | `List<string> Provides` | `YamaEngine/Core/GameFeaturesSystem.cs` | 186 |
| `Provides` | `PluginManifest` | `List<string> Provides` | `YamaEngine/Core/GameFeaturesSystem.cs` | 100 |
| `QuadIn` | `Easing` | `static float QuadIn(float t)` | `YamaEngine/Core/MathUtils.cs` | 282 |
| `QuadInOut` | `Easing` | `static float QuadInOut(float t)` | `YamaEngine/Core/MathUtils.cs` | 288 |
| `QuadOut` | `Easing` | `static float QuadOut(float t)` | `YamaEngine/Core/MathUtils.cs` | 285 |
| `RAD_TO_DEG` | `MathConstants` | `const float RAD_TO_DEG = 180.0f / MathF.PI` | `YamaEngine/Core/MathUtils.cs` | 110 |
| `RGBToHSV` | `ColorUtils` | `static Vector4 RGBToHSV(Vector4 rgb)` | `YamaEngine/Core/MathUtils.cs` | 431 |
| `RHI` | `EngineBootstrap` | `RHIDevice RHI` | `YamaEngine/Core/EngineBootstrap.cs` | 47 |
| `Rad2Deg` | `MathUtils` | `const float Rad2Deg = 180.0f / MathF.PI` | `YamaEngine/Core/MathUtils.cs` | 124 |
| `Radius` | `SceneObject` | `float Radius = 0.5f` | `YamaEngine/Core/EngineCore.cs` | 153 |
| `RayPlaneIntersection` | `MathUtils` | `static bool RayPlaneIntersection(Vector3 rayOrigin, Vector3 rayDir, Vector3 planePoint, Vector3 planeNormal, out float t)` | `YamaEngine/Core/MathUtils.cs` | 240 |
| `ReadBool` | `BinarySerializer` | `bool ReadBool()` | `YamaEngine/Core/SerializationSystem.cs` | 157 |
| `ReadByte` | `BinarySerializer` | `byte ReadByte()` | `YamaEngine/Core/SerializationSystem.cs` | 158 |
| `ReadBytes` | `BinarySerializer` | `byte[] ReadBytes()` | `YamaEngine/Core/SerializationSystem.cs` | 205 |
| `ReadDecimal` | `BinarySerializer` | `decimal ReadDecimal()` | `YamaEngine/Core/SerializationSystem.cs` | 180 |
| `ReadDouble` | `BinarySerializer` | `double ReadDouble()` | `YamaEngine/Core/SerializationSystem.cs` | 179 |
| `ReadFloat` | `BinarySerializer` | `float ReadFloat()` | `YamaEngine/Core/SerializationSystem.cs` | 178 |
| `ReadFloatArray` | `BinarySerializer` | `float[] ReadFloatArray()` | `YamaEngine/Core/SerializationSystem.cs` | 267 |
| `ReadHeader` | `SchemaVersion` | `(int major, int minor, int patch) ReadHeader(BinarySerializer reader)` | `YamaEngine/Core/SerializationSystem.cs` | 421 |
| `ReadInt` | `BinarySerializer` | `int ReadInt()` | `YamaEngine/Core/SerializationSystem.cs` | 171 |
| `ReadIntArray` | `BinarySerializer` | `int[] ReadIntArray()` | `YamaEngine/Core/SerializationSystem.cs` | 253 |
| `ReadLong` | `BinarySerializer` | `long ReadLong()` | `YamaEngine/Core/SerializationSystem.cs` | 177 |
| `ReadObject` | `BinarySerializer` | `object? ReadObject()` | `YamaEngine/Core/SerializationSystem.cs` | 214 |
| `ReadSByte` | `BinarySerializer` | `sbyte ReadSByte()` | `YamaEngine/Core/SerializationSystem.cs` | 159 |
| `ReadShort` | `BinarySerializer` | `short ReadShort()` | `YamaEngine/Core/SerializationSystem.cs` | 165 |
| `ReadString` | `BinarySerializer` | `string ReadString()` | `YamaEngine/Core/SerializationSystem.cs` | 196 |
| `ReadStringArray` | `BinarySerializer` | `string[] ReadStringArray()` | `YamaEngine/Core/SerializationSystem.cs` | 281 |
| `ReadTransform` | `SaveSerializer` | `static void ReadTransform(BitReader reader, out Vector3 pos, out Quaternion rot,` | `YamaEngine/Core/SaveSystem.cs` | 334 |
| `ReadUInt` | `BinarySerializer` | `uint ReadUInt()` | `YamaEngine/Core/SerializationSystem.cs` | 166 |
| `ReadULong` | `BinarySerializer` | `ulong ReadULong()` | `YamaEngine/Core/SerializationSystem.cs` | 172 |
| `ReadUShort` | `BinarySerializer` | `ushort ReadUShort()` | `YamaEngine/Core/SerializationSystem.cs` | 160 |
| `RealDeltaTime` | `CoreTime` | `float RealDeltaTime` | `YamaEngine/Core/EngineSystems.cs` | 210 |
| `RealTime` | `CoreTime` | `float RealTime` | `YamaEngine/Core/EngineSystems.cs` | 208 |
| `RealTime` | `Time` | `static double RealTime` | `YamaEngine/Core/Time.cs` | 38 |
| `RealTime` | `TimeManager` | `double RealTime` | `YamaEngine/Core/TimeManager.cs` | 77 |
| `RealTotalTime` | `EngineTime` | `float RealTotalTime` | `YamaEngine/Core/EngineCore.cs` | 14 |
| `RecordFrameRate` | `ReplayMetadata` | `float RecordFrameRate = 30f` | `YamaEngine/Core/SaveSystem.cs` | 673 |
| `RecordedAt` | `ReplayMetadata` | `DateTime RecordedAt = DateTime.UtcNow` | `YamaEngine/Core/SaveSystem.cs` | 667 |
| `RegionMinSize` | `NavMeshConfig` | `float RegionMinSize = 8.0f` | `YamaEngine/Core/EngineBootstrap.cs` | 712 |
| `Register` | `AssetHandleRegistry` | `static void Register(AssetHandle handle, object obj)` | `YamaEngine/Core/AssetHandle.cs` | 63 |
| `Register` | `CheatManager` | `static CheatCommand Register(string name, string description, Func<string[], string> handler,` | `YamaEngine/Core/CheatManager.cs` | 29 |
| `Register` | `ModuleManager` | `static void Register(IEngineModule module)` | `YamaEngine/Core/EngineModule.cs` | 150 |
| `RegisterAction` | `GameFeaturesSubsystem` | `void RegisterAction(string typeName, Func<GameFeatureAction> factory)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 796 |
| `RegisterActiveSystem` | `GameFeaturesSubsystem` | `void RegisterActiveSystem(GameFeature owner, ISystem system)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1218 |
| `RegisterComponentType` | `GameFeaturesSubsystem` | `void RegisterComponentType(Type componentType, string category)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1197 |
| `RegisterFeature` | `GameFeaturesSubsystem` | `bool RegisterFeature(PluginManifest manifest, string baseDir)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 877 |
| `RegisterFromManifest` | `GameFeaturesSubsystem` | `bool RegisterFromManifest(string manifestPath)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 859 |
| `RegisterLocale` | `Localization` | `void RegisterLocale(LocaleInfo locale)` | `YamaEngine/Core/LocalizationSystem.cs` | 535 |
| `RegisterMigration` | `SchemaVersion` | `void RegisterMigration(int fromVersion, Func<BinarySerializer, object?> migration)` | `YamaEngine/Core/SerializationSystem.cs` | 411 |
| `RegisterMigrator` | `SaveSlotManager` | `void RegisterMigrator(ISaveMigrator migrator)` | `YamaEngine/Core/SaveSystem.cs` | 387 |
| `RegisterSimple` | `CheatManager` | `static CheatCommand RegisterSimple(string name, string description, Func<string> handler, bool hidden = false)` | `YamaEngine/Core/CheatManager.cs` | 45 |
| `RegisterSubsystem` | `GameFeaturesSubsystem` | `void RegisterSubsystem(string name, object subsystem)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 806 |
| `RegisterTable` | `Localization` | `void RegisterTable(StringTable table)` | `YamaEngine/Core/LocalizationSystem.cs` | 580 |
| `RegisteredLocaleCount` | `LocalizationStats` | `int RegisteredLocaleCount` | `YamaEngine/Core/LocalizationSystem.cs` | 988 |
| `RegisteredLocales` | `Localization` | `IReadOnlyCollection<LocaleInfo> RegisteredLocales` | `YamaEngine/Core/LocalizationSystem.cs` | 493 |
| `ReloadTable` | `Localization` | `void ReloadTable(LocaleInfo locale)` | `YamaEngine/Core/LocalizationSystem.cs` | 666 |
| `RemainingTime` | `TimerEntry` | `float RemainingTime` | `YamaEngine/Core/TimeManager.cs` | 317 |
| `Remap` | `MathUtils` | `static float Remap(float value, float inMin, float inMax, float outMin, float outMax)` | `YamaEngine/Core/MathUtils.cs` | 169 |
| `Remove` | `NativeList` | `bool Remove(T item)` | `YamaEngine/Core/NativeContainers.cs` | 77 |
| `Remove` | `SparseSet` | `bool Remove(int externalId)` | `YamaEngine/Core/NativeContainers.cs` | 354 |
| `Remove` | `Token` | `bool Remove(Token token)` | `YamaEngine/Core/NativeContainers.cs` | 463 |
| `RemoveAt` | `NativeList` | `void RemoveAt(int index)` | `YamaEngine/Core/NativeContainers.cs` | 69 |
| `RemoveConfig` | `GameFeaturesSubsystem` | `void RemoveConfig(object subsystem, string key)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 830 |
| `RemoveObject` | `EngineScene` | `bool RemoveObject(Guid id)` | `YamaEngine/Core/EngineCore.cs` | 105 |
| `RemovePoint` | `Spline` | `void RemovePoint(int index)` | `YamaEngine/Core/SplinePath.cs` | 51 |
| `RenderScale` | `TSRConfig` | `float RenderScale = 0.66f; // 渲染分辨率缩放` | `YamaEngine/Core/EngineBootstrap.cs` | 644 |
| `RenderThreadMode` | `BootstrapConfig` | `int RenderThreadMode` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 166 |
| `RenderTime` | `EnginePerformance` | `float RenderTime` | `YamaEngine/Core/EngineCore.cs` | 51 |
| `Renderer` | `EngineBootstrap` | `dynamic Renderer` | `YamaEngine/Core/EngineBootstrap.cs` | 62 |
| `Renderer` | `RenderModule` | `dynamic Renderer` | `YamaEngine/Core/EngineRuntimeModules.cs` | 293 |
| `RendererType` | `EngineConfig` | `RendererType RendererType = RendererType.Deferred` | `YamaEngine/Core/EngineBootstrap.cs` | 578 |
| `ReplayExporter` | `ReplayExporter` | `ReplayExporter(string outputDirectory)` | `YamaEngine/Core/SaveSystem.cs` | 989 |
| `Require` | `GameFeatureAction` | `string Require(string key)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 437 |
| `Reset` | `BinarySerializer` | `void Reset()` | `YamaEngine/Core/SerializationSystem.cs` | 57 |
| `Reset` | `EnginePerformance` | `void Reset()` | `YamaEngine/Core/EngineCore.cs` | 69 |
| `Reset` | `EngineTime` | `void Reset()` | `YamaEngine/Core/EngineCore.cs` | 39 |
| `Reset` | `Enumerator` | `void Reset()` | `YamaEngine/Core/NativeContainers.cs` | 133 |
| `Reset` | `GameTimer` | `void Reset()` | `YamaEngine/Core/GameTimer.cs` | 139 |
| `Reset` | `Localization` | `void Reset()` | `YamaEngine/Core/LocalizationSystem.cs` | 968 |
| `Reset` | `SplinePathFollower` | `void Reset(float progress = 0)` | `YamaEngine/Core/SplinePath.cs` | 339 |
| `Reset` | `TimeManager` | `void Reset()` | `YamaEngine/Core/TimeManager.cs` | 130 |
| `Resize` | `SwapChain` | `void Resize(int w, int h)` | `YamaEngine/EngineSubsystemScaffold.cs` | 355 |
| `ResolveDependencies` | `GameFeaturesSubsystem` | `List<string> ResolveDependencies()` | `YamaEngine/Core/GameFeaturesSystem.cs` | 933 |
| `ResourceReference` | `ResourceReference` | `ResourceReference(string guid, string path, string typeName)` | `YamaEngine/Core/SaveSystem.cs` | 115 |
| `Restart` | `MicroTimer` | `void Restart()` | `YamaEngine/Core/GameTimer.cs` | 190 |
| `Result` | `TaskHandle` | `object? Result` | `YamaEngine/Core/ThreadPoolManager.cs` | 218 |
| `Resume` | `CoroutineHandle` | `void Resume()` | `YamaEngine/Core/CoroutineSystem.cs` | 181 |
| `Reverse` | `SplinePathFollower` | `void Reverse()` | `YamaEngine/Core/SplinePath.cs` | 340 |
| `Right` | `RenderCamera` | `Vector3 Right` | `YamaEngine/Core/EngineBootstrap.cs` | 772 |
| `Right` | `SceneCamera` | `Vector3 Right` | `YamaEngine/Core/EngineCore.cs` | 204 |
| `Right` | `SceneObject` | `Vector3 Right` | `YamaEngine/Core/EngineCore.cs` | 166 |
| `Right` | `ViewportCamera` | `Vector3 Right` | `YamaEngine/Core/EngineSystems.cs` | 306 |
| `RingBuffer` | `RingBuffer` | `RingBuffer(int capacity)` | `YamaEngine/Core/NativeContainers.cs` | 225 |
| `Rotate` | `SceneCamera` | `void Rotate(float yaw, float pitch)` | `YamaEngine/Core/EngineCore.cs` | 208 |
| `Rotation` | `RenderCamera` | `Quaternion Rotation = Quaternion.Identity` | `YamaEngine/Core/EngineBootstrap.cs` | 755 |
| `Rotation` | `SceneCamera` | `Quaternion Rotation = Quaternion.Identity` | `YamaEngine/Core/EngineCore.cs` | 174 |
| `Rotation` | `SceneObject` | `Quaternion Rotation = Quaternion.Identity` | `YamaEngine/Core/EngineCore.cs` | 139 |
| `RtvHeap` | `RHIModule` | `RHIDescriptorHeap? RtvHeap` | `YamaEngine/Core/EngineRuntimeModules.cs` | 72 |
| `RunOnMainThread` | `ThreadPoolManager` | `void RunOnMainThread(Action action)` | `YamaEngine/Core/ThreadPoolManager.cs` | 116 |
| `Russian` | `LocalePresets` | `static readonly LocaleInfo Russian =` | `YamaEngine/Core/LocalizationSystem.cs` | 105 |
| `SampleRate` | `AudioConfig` | `int SampleRate = 48000` | `YamaEngine/Core/EngineBootstrap.cs` | 717 |
| `SamplerHeap` | `RHIModule` | `RHIDescriptorHeap? SamplerHeap` | `YamaEngine/Core/EngineRuntimeModules.cs` | 71 |
| `SamplesPerPixel` | `PathTracerConfig` | `int SamplesPerPixel = 1` | `YamaEngine/Core/EngineBootstrap.cs` | 654 |
| `SaveAsync` | `SaveSlotManager` | `async Task SaveAsync(int slot, EntityComponentSystem ecs, string levelName,` | `YamaEngine/Core/SaveSystem.cs` | 419 |
| `SaveDirectory` | `SaveSlotManager` | `string SaveDirectory` | `YamaEngine/Core/SaveSystem.cs` | 366 |
| `SaveGameAsync` | `SaveReplaySystem` | `Task SaveGameAsync(int slot, string levelName, float playTime,` | `YamaEngine/Core/SaveSystem.cs` | 1204 |
| `SaveReplaySystem` | `SaveReplaySystem` | `SaveReplaySystem(string saveDirectory)` | `YamaEngine/Core/SaveSystem.cs` | 1173 |
| `SaveRgba8` | `PngCodec` | `static void SaveRgba8(string filePath, byte[] rgba, int width, int height)` | `YamaEngine/Core/PngCodec.cs` | 60 |
| `SaveSlotManager` | `SaveSlotManager` | `SaveSlotManager(string saveDirectory)` | `YamaEngine/Core/SaveSystem.cs` | 380 |
| `SaveSlots` | `SaveReplaySystem` | `SaveSlotManager SaveSlots` | `YamaEngine/Core/SaveSystem.cs` | 1162 |
| `SaveToFile` | `BinarySerializer` | `void SaveToFile(string path)` | `YamaEngine/Core/SerializationSystem.cs` | 335 |
| `SaveVersion` | `SaveSlotInfo` | `int SaveVersion` | `YamaEngine/Core/SaveSystem.cs` | 96 |
| `SaveWithHeader` | `SchemaVersion` | `byte[] SaveWithHeader(Action<BinarySerializer> writeData)` | `YamaEngine/Core/SerializationSystem.cs` | 428 |
| `Scale` | `SplinePoint` | `float Scale = 1f, Rotation` | `YamaEngine/Core/SplinePath.cs` | 11 |
| `Schedule` | `ThreadPoolManager` | `TaskHandle Schedule(Func<object?> action, string? name = null, int priority = 0)` | `YamaEngine/Core/ThreadPoolManager.cs` | 57 |
| `ScheduleAsync` | `ThreadPoolManager` | `System.Threading.Tasks.Task<object?> ScheduleAsync(Func<object?> action, string? name = null, int priority = 0)` | `YamaEngine/Core/ThreadPoolManager.cs` | 75 |
| `ScheduleBatch` | `ThreadPoolManager` | `TaskHandle[] ScheduleBatch(IEnumerable<Func<object?>> actions, string? batchName = null)` | `YamaEngine/Core/ThreadPoolManager.cs` | 95 |
| `Scheduled` | `ThreadPoolStats` | `int Scheduled` | `YamaEngine/Core/ThreadPoolManager.cs` | 179 |
| `Scope` | `GameTimer` | `static ScopeTimer Scope(string name)` | `YamaEngine/Core/GameTimer.cs` | 152 |
| `ScriptBackend` | `BootstrapConfig` | `ScriptBackend ScriptBackend` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 142 |
| `ScriptHost` | `EngineSystems` | `YamaScriptHost ScriptHost` | `YamaEngine/Core/EngineSystems.cs` | 43 |
| `ScriptHotReload` | `BootstrapConfig` | `bool ScriptHotReload` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 145 |
| `ScriptSourcePath` | `EngineConfig` | `string ScriptSourcePath = "Scripts/"` | `YamaEngine/Core/EngineBootstrap.cs` | 593 |
| `ScriptTime` | `EnginePerformance` | `float ScriptTime` | `YamaEngine/Core/EngineCore.cs` | 55 |
| `Scripts` | `EngineBootstrap` | `ScriptEngine Scripts` | `YamaEngine/Core/EngineBootstrap.cs` | 71 |
| `Scripts` | `ScriptModule` | `ScriptEngine Scripts` | `YamaEngine/Core/EngineRuntimeModules.cs` | 256 |
| `Seek` | `ReplayPlayer` | `void Seek(int frameIndex)` | `YamaEngine/Core/SaveSystem.cs` | 889 |
| `SegmentCount` | `Spline` | `int SegmentCount` | `YamaEngine/Core/SplinePath.cs` | 31 |
| `Select` | `SelectionSystem` | `void Select(Assets.SceneObject obj, bool additive = false)` | `YamaEngine/Core/EngineSystems.cs` | 378 |
| `Serialize` | `SaveSerializer` | `static byte[] Serialize(WorldSnapshot snapshot)` | `YamaEngine/Core/SaveSystem.cs` | 177 |
| `ServerAddress` | `NetworkConfig` | `string ServerAddress = "127.0.0.1"` | `YamaEngine/Core/EngineBootstrap.cs` | 730 |
| `Set` | `FontFallbackChain` | `void Set(string languageCode, params string[] fontFamilies)` | `YamaEngine/Core/LocalizationSystem.cs` | 160 |
| `SetAssetRoot` | `AssetModule` | `void SetAssetRoot(string path)` | `YamaEngine/Core/EngineRuntimeModules.cs` | 184 |
| `SetConfig` | `RHIModule` | `void SetConfig(EngineConfig config)` | `YamaEngine/Core/EngineRuntimeModules.cs` | 78 |
| `SetConfig` | `RenderModule` | `void SetConfig(EngineConfig config)` | `YamaEngine/Core/EngineRuntimeModules.cs` | 299 |
| `SetConfig` | `WorldModule` | `void SetConfig(EngineConfig config)` | `YamaEngine/Core/EngineRuntimeModules.cs` | 414 |
| `SetFixedTimestep` | `PhysicsSystem` | `void SetFixedTimestep(float step)` | `YamaEngine/EngineSubsystemScaffold.cs` | 365 |
| `SetHandle` | `SoftAssetPtr` | `void SetHandle(AssetHandle handle)` | `YamaEngine/Core/AssetHandle.cs` | 110 |
| `SetInterval` | `TimeManager` | `TimerHandle SetInterval(Action callback, float intervalSeconds)` | `YamaEngine/Core/TimeManager.cs` | 249 |
| `SetIsEditorMode` | `UIModule` | `void SetIsEditorMode(bool isEditor)` | `YamaEngine/Core/EngineRuntimeModules.cs` | 481 |
| `SetLocale` | `Localization` | `void SetLocale(string tag)` | `YamaEngine/Core/LocalizationSystem.cs` | 552 |
| `SetLocale` | `Localization` | `void SetLocale(LocaleInfo locale)` | `YamaEngine/Core/LocalizationSystem.cs` | 565 |
| `SetLocale` | `LocalizationSystem` | `void SetLocale(string tag)` | `YamaEngine/Core/LocalizationSystem.cs` | 1027 |
| `SetMaxSubSteps` | `PhysicsSystem` | `void SetMaxSubSteps(int steps)` | `YamaEngine/EngineSubsystemScaffold.cs` | 366 |
| `SetPlaying` | `EngineSystems` | `void SetPlaying(bool playing)` | `YamaEngine/Core/EngineSystems.cs` | 168 |
| `SetPoint` | `Spline` | `void SetPoint(int index, Vector3 pos)` | `YamaEngine/Core/SplinePath.cs` | 59 |
| `SetProject` | `EngineSystems` | `void SetProject(string projectPath, string projectName)` | `YamaEngine/Core/EngineSystems.cs` | 82 |
| `SetScriptPath` | `ScriptModule` | `void SetScriptPath(string path)` | `YamaEngine/Core/EngineRuntimeModules.cs` | 259 |
| `SetTimeout` | `TimeManager` | `TimerHandle SetTimeout(Action callback, float delaySeconds)` | `YamaEngine/Core/TimeManager.cs` | 228 |
| `SetViewport` | `UISystem` | `void SetViewport(int width, int height)` | `YamaEngine/EngineSubsystemScaffold.cs` | 376 |
| `ShadowBias` | `RenderingFlags` | `float ShadowBias = 0.005f` | `YamaEngine/Core/EngineSystems.cs` | 368 |
| `ShadowDistance` | `RenderingFlags` | `float ShadowDistance = 40f` | `YamaEngine/Core/EngineSystems.cs` | 367 |
| `ShadowDistance` | `ShadowConfig` | `float ShadowDistance = 200.0f` | `YamaEngine/Core/EngineBootstrap.cs` | 678 |
| `ShadowMapResolution` | `ShadowConfig` | `int ShadowMapResolution = 2048` | `YamaEngine/Core/EngineBootstrap.cs` | 676 |
| `ShadowMapSize` | `RenderingFlags` | `int ShadowMapSize = 1024` | `YamaEngine/Core/EngineSystems.cs` | 369 |
| `Shadows` | `EngineBootstrap` | `ShadowSystem? Shadows` | `YamaEngine/Core/EngineBootstrap.cs` | 128 |
| `Shadows` | `RenderModule` | `ShadowSystem Shadows` | `YamaEngine/Core/EngineRuntimeModules.cs` | 285 |
| `Shadows` | `RendererConfig` | `ShadowSystem? Shadows` | `YamaEngine/Core/EngineBootstrap.cs` | 796 |
| `SharpeningAmount` | `TSRConfig` | `float SharpeningAmount = 0.3f` | `YamaEngine/Core/EngineBootstrap.cs` | 646 |
| `ShowFpsCounter` | `RenderingFlags` | `bool ShowFpsCounter = true` | `YamaEngine/Core/EngineSystems.cs` | 358 |
| `ShowGizmos` | `RenderingFlags` | `bool ShowGizmos = true` | `YamaEngine/Core/EngineSystems.cs` | 356 |
| `ShowGrid` | `RenderingFlags` | `bool ShowGrid = true` | `YamaEngine/Core/EngineSystems.cs` | 355 |
| `ShowGrid` | `SceneCamera` | `bool ShowGrid = true` | `YamaEngine/Core/EngineCore.cs` | 184 |
| `ShowSelectionOutline` | `RenderingFlags` | `bool ShowSelectionOutline = true` | `YamaEngine/Core/EngineSystems.cs` | 357 |
| `ShowStatsPanel` | `RenderingFlags` | `bool ShowStatsPanel = true` | `YamaEngine/Core/EngineSystems.cs` | 359 |
| `ShowWorldAxis` | `RenderingFlags` | `bool ShowWorldAxis = true` | `YamaEngine/Core/EngineSystems.cs` | 360 |
| `Shutdown` | `AnimationModule` | `override void Shutdown()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 242 |
| `Shutdown` | `AssetModule` | `override void Shutdown()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 193 |
| `Shutdown` | `ECSModule` | `override void Shutdown()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 167 |
| `Shutdown` | `EngineBootstrap` | `void Shutdown()` | `YamaEngine/Core/EngineBootstrap.cs` | 520 |
| `Shutdown` | `EngineModuleBase` | `virtual void Shutdown()` | `YamaEngine/Core/EngineModule.cs` | 67 |
| `Shutdown` | `InputModule` | `override void Shutdown()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 524 |
| `Shutdown` | `JobModule` | `override void Shutdown()` | `YamaEngine/Core/EngineModule.cs` | 494 |
| `Shutdown` | `LocalizationSystem` | `void Shutdown()` | `YamaEngine/Core/LocalizationSystem.cs` | 1043 |
| `Shutdown` | `MaterialModule` | `override void Shutdown()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 464 |
| `Shutdown` | `NetworkModule` | `override void Shutdown()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 558 |
| `Shutdown` | `PhysicsModule` | `override void Shutdown()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 216 |
| `Shutdown` | `RHIModule` | `override void Shutdown()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 125 |
| `Shutdown` | `RenderModule` | `override void Shutdown()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 384 |
| `Shutdown` | `ScriptModule` | `override void Shutdown()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 270 |
| `Shutdown` | `UIModule` | `override void Shutdown()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 501 |
| `Shutdown` | `WorldModule` | `override void Shutdown()` | `YamaEngine/Core/EngineRuntimeModules.cs` | 434 |
| `Shutdown` | `WorldSystemsBootstrap` | `void Shutdown()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 710 |
| `ShutdownAll` | `ModuleManager` | `static void ShutdownAll()` | `YamaEngine/Core/EngineModule.cs` | 316 |
| `Sign` | `MathUtils` | `static float Sign(float v)` | `YamaEngine/Core/MathUtils.cs` | 178 |
| `Size` | `EditorGrid` | `float Size = 20f` | `YamaEngine/Core/EngineSystems.cs` | 445 |
| `Slerp` | `MathUtils` | `static Quaternion Slerp(Quaternion a, Quaternion b, float t)` | `YamaEngine/Core/MathUtils.cs` | 226 |
| `SlotIndex` | `SaveSlotInfo` | `int SlotIndex` | `YamaEngine/Core/SaveSystem.cs` | 80 |
| `SmallBuffer` | `SmallBuffer` | `SmallBuffer(ReadOnlySpan<T> initial) : this()` | `YamaEngine/Core/NativeContainers.cs` | 152 |
| `SmoothFrameRate` | `EngineTime` | `float SmoothFrameRate = 60f` | `YamaEngine/Core/EngineCore.cs` | 16 |
| `SmoothRotation` | `SplinePathFollower` | `float SmoothRotation = 0.5f` | `YamaEngine/Core/SplinePath.cs` | 300 |
| `SmoothStep` | `MathUtils` | `static float SmoothStep(float t)` | `YamaEngine/Core/MathUtils.cs` | 155 |
| `SmoothStep` | `MathUtils` | `static float SmoothStep(float edge0, float edge1, float x)` | `YamaEngine/Core/MathUtils.cs` | 162 |
| `SmootherStep` | `MathUtils` | `static float SmootherStep(float t)` | `YamaEngine/Core/MathUtils.cs` | 159 |
| `SnapEnabled` | `GizmoSystem` | `bool SnapEnabled` | `YamaEngine/Core/EngineSystems.cs` | 427 |
| `SnapPosition` | `GizmoSystem` | `float SnapPosition = 1f` | `YamaEngine/Core/EngineSystems.cs` | 428 |
| `SnapRotation` | `GizmoSystem` | `float SnapRotation = 15f` | `YamaEngine/Core/EngineSystems.cs` | 429 |
| `SnapScale` | `GizmoSystem` | `float SnapScale = 0.1f` | `YamaEngine/Core/EngineSystems.cs` | 430 |
| `SoftAssetPtr` | `SoftAssetPtr` | `SoftAssetPtr(AssetHandle handle)` | `YamaEngine/Core/AssetHandle.cs` | 107 |
| `SoftAssetPtr` | `SoftAssetPtr` | `SoftAssetPtr()` | `YamaEngine/Core/AssetHandle.cs` | 108 |
| `Space` | `GizmoSystem` | `GizmoSpace Space = GizmoSpace.Local` | `YamaEngine/Core/EngineSystems.cs` | 426 |
| `Spanish` | `LocalePresets` | `static readonly LocaleInfo Spanish =` | `YamaEngine/Core/LocalizationSystem.cs` | 99 |
| `SparseSet` | `SparseSet` | `SparseSet(int maxSparse = 64)` | `YamaEngine/Core/NativeContainers.cs` | 296 |
| `SplinePoint` | `SplinePoint` | `SplinePoint(Vector3 p)` | `YamaEngine/Core/SplinePath.cs` | 13 |
| `Sqrt` | `MathUtils` | `static float Sqrt(float v)` | `YamaEngine/Core/MathUtils.cs` | 182 |
| `Start` | `EngineSystems` | `void Start()` | `YamaEngine/Core/EngineSystems.cs` | 91 |
| `Start` | `SplinePathFollower` | `void Start()` | `YamaEngine/Core/SplinePath.cs` | 337 |
| `StartCoroutine` | `CoroutineSystem` | `static CoroutineHandle StartCoroutine(IEnumerator enumerator, string? name = null)` | `YamaEngine/Core/CoroutineSystem.cs` | 212 |
| `StartCoroutine` | `CoroutineSystem` | `static CoroutineHandle StartCoroutine(IEnumerable enumerable, string? name = null)` | `YamaEngine/Core/CoroutineSystem.cs` | 232 |
| `StartRecording` | `ReplayRecorder` | `void StartRecording(string levelName, int focusPlayerId = -1)` | `YamaEngine/Core/SaveSystem.cs` | 708 |
| `StartRecording` | `SaveReplaySystem` | `void StartRecording(string levelName, int focusPlayerId = -1)` | `YamaEngine/Core/SaveSystem.cs` | 1190 |
| `StartupDiagnostics` | `WorldSystemsBootstrap` | `string StartupDiagnostics()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 898 |
| `State` | `GameFeature` | `GameFeatureState State` | `YamaEngine/Core/GameFeaturesSystem.cs` | 189 |
| `State` | `ModuleMetadata` | `ModuleState State` | `YamaEngine/Core/EngineModule.cs` | 92 |
| `State` | `ModuleTimingInfo` | `readonly ModuleState State` | `YamaEngine/Core/EngineModule.cs` | 108 |
| `State` | `ReplayPlayer` | `ReplayPlaybackState State = ReplayPlaybackState.Stopped` | `YamaEngine/Core/SaveSystem.cs` | 826 |
| `Stats` | `EngineBootstrap` | `EngineStats Stats` | `YamaEngine/Core/EngineBootstrap.cs` | 149 |
| `StepBackward` | `ReplayPlayer` | `void StepBackward()` | `YamaEngine/Core/SaveSystem.cs` | 879 |
| `StepForward` | `ReplayPlayer` | `void StepForward()` | `YamaEngine/Core/SaveSystem.cs` | 867 |
| `Stop` | `CoroutineHandle` | `void Stop()` | `YamaEngine/Core/CoroutineSystem.cs` | 166 |
| `Stop` | `EngineSystems` | `void Stop()` | `YamaEngine/Core/EngineSystems.cs` | 162 |
| `Stop` | `ReplayPlayer` | `void Stop()` | `YamaEngine/Core/SaveSystem.cs` | 859 |
| `Stop` | `SplinePathFollower` | `void Stop()` | `YamaEngine/Core/SplinePath.cs` | 338 |
| `StopAllCoroutines` | `CoroutineSystem` | `static void StopAllCoroutines()` | `YamaEngine/Core/CoroutineSystem.cs` | 258 |
| `StopAllWatchers` | `Localization` | `void StopAllWatchers()` | `YamaEngine/Core/LocalizationSystem.cs` | 676 |
| `StopCoroutine` | `CoroutineSystem` | `static void StopCoroutine(CoroutineHandle handle)` | `YamaEngine/Core/CoroutineSystem.cs` | 248 |
| `StopRecording` | `ReplayRecorder` | `ReplayData StopRecording()` | `YamaEngine/Core/SaveSystem.cs` | 780 |
| `StopRecording` | `SaveReplaySystem` | `ReplayData StopRecording()` | `YamaEngine/Core/SaveSystem.cs` | 1194 |
| `StrongHandler` | `EventHandlerEntry` | `Delegate? StrongHandler` | `YamaEngine/Core/EventBus.cs` | 69 |
| `SubscribeAll` | `EventBus` | `static EventSubscription SubscribeAll(Action<EngineEvent> handler, int priority = -10)` | `YamaEngine/Core/EventBus.cs` | 201 |
| `SubsystemName` | `SubsystemDependency` | `string SubsystemName` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 216 |
| `SuperResolutionQuality` | `BootstrapConfig` | `int SuperResolutionQuality` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 157 |
| `SurfaceCacheResolution` | `ProbeFieldConfig` | `int SurfaceCacheResolution = 512` | `YamaEngine/Core/EngineBootstrap.cs` | 635 |
| `SwapChain` | `EngineBootstrap` | `RHISwapChain? SwapChain` | `YamaEngine/Core/EngineBootstrap.cs` | 53 |
| `SwapChain` | `RHIModule` | `RHISwapChain? SwapChain` | `YamaEngine/Core/EngineRuntimeModules.cs` | 58 |
| `SwapChain` | `SwapChain` | `SwapChain(RHIDevice device, int width, int height, int vsyncMode, bool fullscreen)` | `YamaEngine/EngineSubsystemScaffold.cs` | 334 |
| `T` | `TaskHandle` | `T GetResult<T>()` | `YamaEngine/Core/ThreadPoolManager.cs` | 238 |
| `TSR` | `EngineBootstrap` | `TemporalSuperResolution? TSR` | `YamaEngine/Core/EngineBootstrap.cs` | 125 |
| `TSR` | `RenderModule` | `TemporalSuperResolution? TSR` | `YamaEngine/Core/EngineRuntimeModules.cs` | 288 |
| `TSR` | `RendererConfig` | `TemporalSuperResolution? TSR` | `YamaEngine/Core/EngineBootstrap.cs` | 793 |
| `Tag` | `EventHandlerEntry` | `string? Tag` | `YamaEngine/Core/EventBus.cs` | 73 |
| `Tag` | `LocaleInfo` | `string Tag` | `YamaEngine/Core/LocalizationSystem.cs` | 36 |
| `TangentMode` | `SplinePoint` | `SplineTangentMode TangentMode = SplineTangentMode.Auto` | `YamaEngine/Core/SplinePath.cs` | 12 |
| `Target` | `ViewportCamera` | `Vector3 Target = Vector3.Zero` | `YamaEngine/Core/EngineSystems.cs` | 270 |
| `TargetFrameRate` | `GameTimer` | `double TargetFrameRate` | `YamaEngine/Core/GameTimer.cs` | 59 |
| `TargetTriangleDensity` | `MicroClusterConfig` | `float TargetTriangleDensity = 4.0f; // 每像素目标三角形数` | `YamaEngine/Core/EngineBootstrap.cs` | 627 |
| `Text` | `LocalizedStringEntry` | `string Text` | `YamaEngine/Core/LocalizationSystem.cs` | 132 |
| `TextureCount` | `EnginePerformance` | `int TextureCount` | `YamaEngine/Core/EngineCore.cs` | 66 |
| `ThreadInstance` | `YamaRandom` | `static YamaRandom ThreadInstance` | `YamaEngine/Core/MathUtils.cs` | 27 |
| `ThreadPoolManager` | `ThreadPoolManager` | `ThreadPoolManager(int? threadCount = null)` | `YamaEngine/Core/ThreadPoolManager.cs` | 37 |
| `ThumbnailPath` | `SaveSlotInfo` | `string ThumbnailPath = ""` | `YamaEngine/Core/SaveSystem.cs` | 92 |
| `Tick` | `EngineBootstrap` | `void Tick()` | `YamaEngine/Core/EngineBootstrap.cs` | 328 |
| `Tick` | `EngineSystems` | `void Tick(float realDeltaTime)` | `YamaEngine/Core/EngineSystems.cs` | 97 |
| `Tick` | `GameTimer` | `void Tick()` | `YamaEngine/Core/GameTimer.cs` | 86 |
| `TickRate` | `NetworkConfig` | `float TickRate = 60.0f` | `YamaEngine/Core/EngineBootstrap.cs` | 728 |
| `Time` | `CoreTime` | `float Time` | `YamaEngine/Core/EngineSystems.cs` | 207 |
| `Time` | `ReplayFrame` | `float Time` | `YamaEngine/Core/SaveSystem.cs` | 644 |
| `TimeManager` | `Time` | `static TimeManager TimeManager` | `YamaEngine/Core/Time.cs` | 20 |
| `TimeScale` | `EngineTime` | `float TimeScale = 1f` | `YamaEngine/Core/EngineCore.cs` | 12 |
| `TimeScale` | `GameTimer` | `double TimeScale` | `YamaEngine/Core/GameTimer.cs` | 52 |
| `TimeScale` | `Time` | `static float TimeScale` | `YamaEngine/Core/Time.cs` | 50 |
| `TimeScale` | `TimeManager` | `float TimeScale` | `YamaEngine/Core/TimeManager.cs` | 86 |
| `TimeSincePaused` | `TimeManager` | `double TimeSincePaused` | `YamaEngine/Core/TimeManager.cs` | 115 |
| `Timestamp` | `EngineEvent` | `double Timestamp` | `YamaEngine/Core/EventBus.cs` | 28 |
| `Timestamp` | `LogEntry` | `DateTime Timestamp` | `YamaEngine/Core/EngineSystems.cs` | 458 |
| `Timestamp` | `MissingStringRecord` | `readonly DateTime Timestamp` | `YamaEngine/Core/LocalizationSystem.cs` | 241 |
| `Timestamp` | `WorldSnapshot` | `DateTime Timestamp = DateTime.UtcNow` | `YamaEngine/Core/SaveSystem.cs` | 164 |
| `TimestampUtcTicks` | `SaveFileHeader` | `long TimestampUtcTicks` | `YamaEngine/Core/SaveSystem.cs` | 57 |
| `ToArray` | `NativeList` | `T[] ToArray()` | `YamaEngine/Core/NativeContainers.cs` | 100 |
| `ToJson` | `PluginManifest` | `string ToJson()` | `YamaEngine/Core/GameFeaturesSystem.cs` | 138 |
| `ToString` | `AssetHandle` | `override string ToString()` | `YamaEngine/Core/AssetHandle.cs` | 43 |
| `ToString` | `GameFeature` | `override string ToString()` | `YamaEngine/Core/GameFeaturesSystem.cs` | 242 |
| `ToString` | `GameFeatureStateChangedEventArgs` | `override string ToString()` | `YamaEngine/Core/GameFeaturesSystem.cs` | 686 |
| `ToString` | `LocaleInfo` | `override string ToString()` | `YamaEngine/Core/LocalizationSystem.cs` | 59 |
| `ToString` | `LocalizationStats` | `override string ToString()` | `YamaEngine/Core/LocalizationSystem.cs` | 996 |
| `ToString` | `SubsystemInfo` | `override string ToString()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 195 |
| `ToString` | `ThreadPoolStats` | `override string ToString()` | `YamaEngine/Core/ThreadPoolManager.cs` | 182 |
| `Toggle` | `SelectionSystem` | `void Toggle(Assets.SceneObject obj)` | `YamaEngine/Core/EngineSystems.cs` | 394 |
| `TogglePause` | `EngineSystems` | `void TogglePause()` | `YamaEngine/Core/EngineSystems.cs` | 175 |
| `TonemapOperator` | `PostProcessingConfig` | `TonemapOperator TonemapOperator = TonemapOperator.ACES` | `YamaEngine/Core/EngineBootstrap.cs` | 669 |
| `TotalCompleted` | `ThreadPoolManager` | `int TotalCompleted` | `YamaEngine/Core/ThreadPoolManager.cs` | 30 |
| `TotalErrors` | `EventBus` | `static long TotalErrors` | `YamaEngine/Core/EventBus.cs` | 120 |
| `TotalEventsPublished` | `EventBus` | `static long TotalEventsPublished` | `YamaEngine/Core/EventBus.cs` | 118 |
| `TotalFrames` | `ReplayMetadata` | `int TotalFrames` | `YamaEngine/Core/SaveSystem.cs` | 669 |
| `TotalHandlersExecuted` | `EventBus` | `static long TotalHandlersExecuted` | `YamaEngine/Core/EventBus.cs` | 119 |
| `TotalMs` | `PhaseStat` | `double TotalMs` | `YamaEngine/Core/EngineBootstrap.cs` | 846 |
| `TotalProcessMemoryKB` | `EnginePerformance` | `long TotalProcessMemoryKB` | `YamaEngine/Core/EngineCore.cs` | 62 |
| `TotalScheduled` | `ThreadPoolManager` | `int TotalScheduled` | `YamaEngine/Core/ThreadPoolManager.cs` | 27 |
| `TotalTime` | `EngineTime` | `float TotalTime` | `YamaEngine/Core/EngineCore.cs` | 13 |
| `TotalTime` | `GameTimer` | `double TotalTime` | `YamaEngine/Core/GameTimer.cs` | 33 |
| `TotalUnscaledTime` | `GameTimer` | `double TotalUnscaledTime` | `YamaEngine/Core/GameTimer.cs` | 36 |
| `Transform` | `SceneObject` | `Matrix4x4 Transform` | `YamaEngine/Core/EngineCore.cs` | 155 |
| `TriangleCount` | `EnginePerformance` | `int TriangleCount` | `YamaEngine/Core/EngineCore.cs` | 64 |
| `TriangleCount` | `RuntimePerformance` | `int TriangleCount` | `YamaEngine/Core/EngineSystems.cs` | 241 |
| `TryDequeue` | `RingBuffer` | `bool TryDequeue(out T item)` | `YamaEngine/Core/NativeContainers.cs` | 259 |
| `TryGet` | `Localization` | `bool TryGet(string key, out string text)` | `YamaEngine/Core/LocalizationSystem.cs` | 725 |
| `TryGet` | `SparseSet` | `bool TryGet(int externalId, out T value)` | `YamaEngine/Core/NativeContainers.cs` | 322 |
| `TryGetInt` | `FormatArguments` | `bool TryGetInt(string name, out int value)` | `YamaEngine/Core/LocalizationSystem.cs` | 209 |
| `Type` | `PluginManifestAction` | `string Type` | `YamaEngine/Core/GameFeaturesSystem.cs` | 156 |
| `Type` | `SceneObject` | `string Type = "Empty"` | `YamaEngine/Core/EngineCore.cs` | 137 |
| `Type` | `SerializedField` | `string Name; public SerializedType Type` | `YamaEngine/Core/SerializationSystem.cs` | 18 |
| `Type` | `Spline` | `SplineType Type` | `YamaEngine/Core/SplinePath.cs` | 27 |
| `TypeName` | `AssetHandle` | `string TypeName` | `YamaEngine/Core/AssetHandle.cs` | 19 |
| `TypeName` | `ComponentSnapshot` | `string TypeName = ""` | `YamaEngine/Core/SaveSystem.cs` | 145 |
| `TypeName` | `ResourceReference` | `string TypeName` | `YamaEngine/Core/SaveSystem.cs` | 113 |
| `TypeName` | `SubsystemInfo` | `string TypeName` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 181 |
| `UI` | `EngineBootstrap` | `UmgRoot? UI` | `YamaEngine/Core/EngineBootstrap.cs` | 92 |
| `UI` | `UIModule` | `UmgRoot? UI` | `YamaEngine/Core/EngineRuntimeModules.cs` | 478 |
| `UISystem` | `UISystem` | `UISystem(RHIDevice device, RenderGraph renderGraph)` | `YamaEngine/EngineSubsystemScaffold.cs` | 375 |
| `UncompressedLength` | `SaveFileHeader` | `long UncompressedLength` | `YamaEngine/Core/SaveSystem.cs` | 65 |
| `Unload` | `GameFeaturePlugin` | `bool Unload()` | `YamaEngine/Core/GameFeaturesSystem.cs` | 324 |
| `UnloadAssetForFeature` | `GameFeaturesSubsystem` | `void UnloadAssetForFeature(GameFeature owner, string path)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1252 |
| `Unregister` | `AssetHandleRegistry` | `static void Unregister(AssetHandle handle)` | `YamaEngine/Core/AssetHandle.cs` | 68 |
| `Unregister` | `CheatManager` | `static bool Unregister(string name)` | `YamaEngine/Core/CheatManager.cs` | 55 |
| `UnregisterActiveSystem` | `GameFeaturesSubsystem` | `void UnregisterActiveSystem(GameFeature owner, ISystem system)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1229 |
| `UnregisterComponentType` | `GameFeaturesSubsystem` | `void UnregisterComponentType(Type componentType)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1205 |
| `UnregisterFeature` | `GameFeaturesSubsystem` | `bool UnregisterFeature(string featureName)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1124 |
| `UnscaledDeltaTime` | `EngineTime` | `float UnscaledDeltaTime` | `YamaEngine/Core/EngineCore.cs` | 10 |
| `UnscaledDeltaTime` | `GameTimer` | `double UnscaledDeltaTime` | `YamaEngine/Core/GameTimer.cs` | 30 |
| `UnscaledDeltaTime` | `Time` | `static float UnscaledDeltaTime` | `YamaEngine/Core/Time.cs` | 26 |
| `UnscaledDeltaTime` | `TimeManager` | `float UnscaledDeltaTime` | `YamaEngine/Core/TimeManager.cs` | 65 |
| `UnscaledTime` | `Time` | `static double UnscaledTime` | `YamaEngine/Core/Time.cs` | 35 |
| `UnscaledTime` | `TimeManager` | `double UnscaledTime` | `YamaEngine/Core/TimeManager.cs` | 74 |
| `Unsubscribe` | `EventBus` | `static void Unsubscribe(EventSubscription subscription)` | `YamaEngine/Core/EventBus.cs` | 218 |
| `UnsubscribeByTag` | `EventBus` | `static void UnsubscribeByTag(string tag)` | `YamaEngine/Core/EventBus.cs` | 227 |
| `Up` | `RenderCamera` | `Vector3 Up` | `YamaEngine/Core/EngineBootstrap.cs` | 773 |
| `Up` | `SceneCamera` | `Vector3 Up` | `YamaEngine/Core/EngineCore.cs` | 205 |
| `Up` | `SceneObject` | `Vector3 Up` | `YamaEngine/Core/EngineCore.cs` | 167 |
| `Up` | `ViewportCamera` | `Vector3 Up = Vector3.UnitY` | `YamaEngine/Core/EngineSystems.cs` | 271 |
| `UpVector` | `SplinePoint` | `Vector3 Position, InTangent, OutTangent, UpVector` | `YamaEngine/Core/SplinePath.cs` | 10 |
| `Update` | `CoreTime` | `void Update(float dt, float realDt)` | `YamaEngine/Core/EngineSystems.cs` | 216 |
| `Update` | `CoroutineSystem` | `static void Update()` | `YamaEngine/Core/CoroutineSystem.cs` | 276 |
| `Update` | `EngineModuleBase` | `virtual void Update(float deltaTime)` | `YamaEngine/Core/EngineModule.cs` | 65 |
| `Update` | `EngineStats` | `void Update()` | `YamaEngine/Core/EngineBootstrap.cs` | 836 |
| `Update` | `EngineTime` | `void Update(float dt)` | `YamaEngine/Core/EngineCore.cs` | 20 |
| `Update` | `GameFeaturesSubsystem` | `void Update(float dt)` | `YamaEngine/Core/GameFeaturesSystem.cs` | 1297 |
| `Update` | `ReplayHighlighter` | `void Update(ReplayPlayer player)` | `YamaEngine/Core/SaveSystem.cs` | 1128 |
| `Update` | `ReplayPlayer` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Core/SaveSystem.cs` | 897 |
| `Update` | `ReplayRecorder` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Core/SaveSystem.cs` | 725 |
| `Update` | `SaveReplaySystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Core/SaveSystem.cs` | 1182 |
| `Update` | `SplinePathFollower` | `void Update(float dt, ref Vector3 position, ref Quaternion rotation)` | `YamaEngine/Core/SplinePath.cs` | 304 |
| `Update` | `TimeManager` | `void Update()` | `YamaEngine/Core/TimeManager.cs` | 147 |
| `UpdateAll` | `ModuleManager` | `static void UpdateAll(float deltaTime)` | `YamaEngine/Core/EngineModule.cs` | 292 |
| `UpdateTime` | `EnginePerformance` | `float UpdateTime` | `YamaEngine/Core/EngineCore.cs` | 50 |
| `Usage` | `CheatCommand` | `string Usage` | `YamaEngine/Core/CheatManager.cs` | 226 |
| `UseDeferredRendering` | `RenderingFlags` | `bool UseDeferredRendering = true` | `YamaEngine/Core/EngineSystems.cs` | 361 |
| `VSync` | `EngineConfig` | `bool VSync = true` | `YamaEngine/Core/EngineBootstrap.cs` | 576 |
| `VSync` | `SwapChain` | `bool VSync` | `YamaEngine/EngineSubsystemScaffold.cs` | 347 |
| `VSyncMode` | `BootstrapConfig` | `int VSyncMode` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 88 |
| `ValidateDependencies` | `WorldSystemsBootstrap` | `string ValidateDependencies()` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 824 |
| `Values` | `SparseSet` | `ReadOnlySpan<T> Values` | `YamaEngine/Core/NativeContainers.cs` | 399 |
| `Version` | `GameFeature` | `Version Version` | `YamaEngine/Core/GameFeaturesSystem.cs` | 180 |
| `Version` | `PluginManifest` | `string Version` | `YamaEngine/Core/GameFeaturesSystem.cs` | 85 |
| `Version` | `SaveFileHeader` | `int Version` | `YamaEngine/Core/SaveSystem.cs` | 55 |
| `VertexCount` | `EnginePerformance` | `int VertexCount` | `YamaEngine/Core/EngineCore.cs` | 65 |
| `VertexCount` | `RuntimePerformance` | `int VertexCount` | `YamaEngine/Core/EngineSystems.cs` | 242 |
| `ViewMatrix` | `RenderCamera` | `Matrix4x4 ViewMatrix` | `YamaEngine/Core/EngineBootstrap.cs` | 761 |
| `ViewMatrix` | `SceneCamera` | `Matrix4x4 ViewMatrix` | `YamaEngine/Core/EngineCore.cs` | 187 |
| `ViewMatrix` | `ViewportCamera` | `Matrix4x4 ViewMatrix` | `YamaEngine/Core/EngineSystems.cs` | 282 |
| `ViewProjectionMatrix` | `RenderCamera` | `Matrix4x4 ViewProjectionMatrix` | `YamaEngine/Core/EngineBootstrap.cs` | 769 |
| `Viewport` | `RenderContext` | `RHIViewport Viewport` | `YamaEngine/Core/EngineBootstrap.cs` | 743 |
| `Wait` | `TaskHandle` | `void Wait()` | `YamaEngine/Core/ThreadPoolManager.cs` | 224 |
| `Wait` | `TaskHandle` | `bool Wait(int timeoutMs)` | `YamaEngine/Core/ThreadPoolManager.cs` | 231 |
| `WaitAll` | `ThreadPoolManager` | `void WaitAll(params TaskHandle[] handles)` | `YamaEngine/Core/ThreadPoolManager.cs` | 107 |
| `WaitAll` | `WaitAll` | `WaitAll(params YieldInstruction[] instructions)` | `YamaEngine/Core/CoroutineSystem.cs` | 71 |
| `WaitAny` | `WaitAny` | `WaitAny(params YieldInstruction[] instructions)` | `YamaEngine/Core/CoroutineSystem.cs` | 84 |
| `WaitForFrames` | `WaitForFrames` | `WaitForFrames(int frames)` | `YamaEngine/Core/CoroutineSystem.cs` | 50 |
| `WaitForSeconds` | `WaitForSeconds` | `WaitForSeconds(float seconds)` | `YamaEngine/Core/CoroutineSystem.cs` | 33 |
| `WaitUntil` | `WaitUntil` | `WaitUntil(Func<bool> condition)` | `YamaEngine/Core/CoroutineSystem.cs` | 63 |
| `WeakHandler` | `EventHandlerEntry` | `WeakReference? WeakHandler` | `YamaEngine/Core/EventBus.cs` | 68 |
| `Width` | `RendererConfig` | `int Width = 1920` | `YamaEngine/Core/EngineBootstrap.cs` | 789 |
| `Width` | `ReplayExporter` | `int Width = 1920` | `YamaEngine/Core/SaveSystem.cs` | 985 |
| `Width` | `SwapChain` | `int Width` | `YamaEngine/EngineSubsystemScaffold.cs` | 344 |
| `WindowHeight` | `BootstrapConfig` | `int WindowHeight` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 76 |
| `WindowHeight` | `EngineConfig` | `int WindowHeight = 1080` | `YamaEngine/Core/EngineBootstrap.cs` | 575 |
| `WindowWidth` | `BootstrapConfig` | `int WindowWidth` | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 73 |
| `WindowWidth` | `EngineConfig` | `int WindowWidth = 1920` | `YamaEngine/Core/EngineBootstrap.cs` | 574 |
| `With` | `FormatArguments` | `FormatArguments With(string name, object? value)` | `YamaEngine/Core/LocalizationSystem.cs` | 192 |
| `WithCount` | `FormatArguments` | `FormatArguments WithCount(int count)` | `YamaEngine/Core/LocalizationSystem.cs` | 199 |
| `WithGender` | `FormatArguments` | `FormatArguments WithGender(string gender)` | `YamaEngine/Core/LocalizationSystem.cs` | 202 |
| `WorkerCount` | `JobSystemShim` | `int WorkerCount` | `YamaEngine/Core/EngineModule.cs` | 507 |
| `WorkerCount` | `ThreadPoolManager` | `int WorkerCount` | `YamaEngine/Core/ThreadPoolManager.cs` | 24 |
| `WorkerCount` | `ThreadPoolStats` | `int WorkerCount` | `YamaEngine/Core/ThreadPoolManager.cs` | 178 |
| `WorldStreaming` | `EngineBootstrap` | `WorldStreamingSystem WorldStreaming` | `YamaEngine/Core/EngineBootstrap.cs` | 83 |
| `WorldStreaming` | `WorldModule` | `WorldStreamingSystem WorldStreaming` | `YamaEngine/Core/EngineRuntimeModules.cs` | 408 |
| `WorldStreamingGridTime` | `EnginePerformance` | `float WorldStreamingGridTime` | `YamaEngine/Core/EngineCore.cs` | 57 |
| `Wrap` | `Spline` | `SplineWrapMode Wrap` | `YamaEngine/Core/SplinePath.cs` | 28 |
| `WriteBool` | `BinarySerializer` | `void WriteBool(bool v)` | `YamaEngine/Core/SerializationSystem.cs` | 61 |
| `WriteByte` | `BinarySerializer` | `void WriteByte(byte v)` | `YamaEngine/Core/SerializationSystem.cs` | 62 |
| `WriteBytes` | `BinarySerializer` | `void WriteBytes(byte[] v)` | `YamaEngine/Core/SerializationSystem.cs` | 96 |
| `WriteDecimal` | `BinarySerializer` | `void WriteDecimal(decimal v)` | `YamaEngine/Core/SerializationSystem.cs` | 84 |
| `WriteDouble` | `BinarySerializer` | `void WriteDouble(double v)` | `YamaEngine/Core/SerializationSystem.cs` | 83 |
| `WriteFloat` | `BinarySerializer` | `void WriteFloat(float v)` | `YamaEngine/Core/SerializationSystem.cs` | 82 |
| `WriteFloatArray` | `BinarySerializer` | `void WriteFloatArray(float[] arr)` | `YamaEngine/Core/SerializationSystem.cs` | 261 |
| `WriteHeader` | `SchemaVersion` | `void WriteHeader(BinarySerializer writer)` | `YamaEngine/Core/SerializationSystem.cs` | 413 |
| `WriteInt` | `BinarySerializer` | `void WriteInt(int v)` | `YamaEngine/Core/SerializationSystem.cs` | 70 |
| `WriteIntArray` | `BinarySerializer` | `void WriteIntArray(int[] arr)` | `YamaEngine/Core/SerializationSystem.cs` | 246 |
| `WriteLong` | `BinarySerializer` | `void WriteLong(long v)` | `YamaEngine/Core/SerializationSystem.cs` | 76 |
| `WriteMatrix4x4` | `BinarySerializer` | `void WriteMatrix4x4(System.Numerics.Matrix4x4 m)` | `YamaEngine/Core/SerializationSystem.cs` | 113 |
| `WriteObject` | `BinarySerializer` | `void WriteObject(object? obj)` | `YamaEngine/Core/SerializationSystem.cs` | 123 |
| `WriteQuaternion` | `BinarySerializer` | `void WriteQuaternion(System.Numerics.Quaternion v)` | `YamaEngine/Core/SerializationSystem.cs` | 112 |
| `WriteSByte` | `BinarySerializer` | `void WriteSByte(sbyte v)` | `YamaEngine/Core/SerializationSystem.cs` | 63 |
| `WriteShort` | `BinarySerializer` | `void WriteShort(short v)` | `YamaEngine/Core/SerializationSystem.cs` | 64 |
| `WriteSpan` | `BinarySerializer` | `void WriteSpan(ReadOnlySpan<byte> v)` | `YamaEngine/Core/SerializationSystem.cs` | 103 |
| `WriteString` | `BinarySerializer` | `void WriteString(string? v)` | `YamaEngine/Core/SerializationSystem.cs` | 86 |
| `WriteStringArray` | `BinarySerializer` | `void WriteStringArray(string[] arr)` | `YamaEngine/Core/SerializationSystem.cs` | 275 |
| `WriteTransform` | `SaveSerializer` | `static void WriteTransform(BitWriter writer, Vector3 pos, Quaternion rot,` | `YamaEngine/Core/SaveSystem.cs` | 324 |
| `WriteType` | `BinarySerializer` | `void WriteType(SerializedType t)` | `YamaEngine/Core/SerializationSystem.cs` | 121 |
| `WriteUInt` | `BinarySerializer` | `void WriteUInt(uint v)` | `YamaEngine/Core/SerializationSystem.cs` | 71 |
| `WriteULong` | `BinarySerializer` | `void WriteULong(ulong v)` | `YamaEngine/Core/SerializationSystem.cs` | 77 |
| `WriteUShort` | `BinarySerializer` | `void WriteUShort(ushort v)` | `YamaEngine/Core/SerializationSystem.cs` | 65 |
| `WriteVector3` | `BinarySerializer` | `void WriteVector3(System.Numerics.Vector3 v)` | `YamaEngine/Core/SerializationSystem.cs` | 110 |
| `WriteVector4` | `BinarySerializer` | `void WriteVector4(System.Numerics.Vector4 v)` | `YamaEngine/Core/SerializationSystem.cs` | 111 |
| `YamaRandom` | `YamaRandom` | `YamaRandom(int seed)` | `YamaEngine/Core/MathUtils.cs` | 32 |
| `Yaw` | `ViewportCamera` | `float Yaw = -0.55f` | `YamaEngine/Core/EngineSystems.cs` | 272 |
| `Zoom` | `ViewportCamera` | `void Zoom(float amount)` | `YamaEngine/Core/EngineSystems.cs` | 326 |
| `bBuiltIn` | `GameFeature` | `bool bBuiltIn` | `YamaEngine/Core/GameFeaturesSystem.cs` | 195 |
| `bBuiltIn` | `PluginManifest` | `bool bBuiltIn` | `YamaEngine/Core/GameFeaturesSystem.cs` | 115 |
| `bDefaultEnabled` | `GameFeature` | `bool bDefaultEnabled` | `YamaEngine/Core/GameFeaturesSystem.cs` | 192 |
| `bDefaultEnabled` | `PluginManifest` | `bool bDefaultEnabled` | `YamaEngine/Core/GameFeaturesSystem.cs` | 109 |
| `class` | `AssetHandleRegistry` | `static T? Resolve<T>(AssetHandle handle) where T : class` | `YamaEngine/Core/AssetHandle.cs` | 73 |
| `class` | `CSVSerializer` | `string Serialize<T>(IEnumerable<T> objects) where T : class` | `YamaEngine/Core/SerializationSystem.cs` | 380 |
| `data` | `JsonSerializerWrapper` | `T? DeserializeBinary<T>(byte[] data)` | `YamaEngine/Core/SerializationSystem.cs` | 371 |
| `filter` | `EventBus` | `static EventSubscription Subscribe<T>(Action<T> handler, EventFilter? filter = null,` | `YamaEngine/Core/EventBus.cs` | 160 |
| `handler` | `EventBus` | `static EventSubscription SubscribeWeak<T>(object subscriber, Action<T> handler,` | `YamaEngine/Core/EventBus.cs` | 180 |
| `index` | `NativeList` | `T this[int index]` | `YamaEngine/Core/NativeContainers.cs` | 35 |
| `index` | `RingBuffer` | `T this[int index]` | `YamaEngine/Core/NativeContainers.cs` | 274 |
| `index` | `SmallBuffer` | `T this[int index]` | `YamaEngine/Core/NativeContainers.cs` | 160 |
| `json` | `JsonSerializerWrapper` | `T? Deserialize<T>(string json)` | `YamaEngine/Core/SerializationSystem.cs` | 363 |
| `mode` | `EventBus` | `static void Publish<T>(T evt, DispatchMode mode = DispatchMode.Immediate) where T : EngineEvent` | `YamaEngine/Core/EventBus.cs` | 125 |
| `new` | `AssetHandle` | `static readonly AssetHandle Zero = new(Guid.Empty, string.Empty)` | `YamaEngine/Core/AssetHandle.cs` | 13 |
| `new` | `EditorGrid` | `Vector3 ColorMinor = new(0.3f, 0.3f, 0.3f)` | `YamaEngine/Core/EngineSystems.cs` | 448 |
| `new` | `EditorGrid` | `Vector3 ColorMajor = new(0.5f, 0.5f, 0.5f)` | `YamaEngine/Core/EngineSystems.cs` | 449 |
| `new` | `EditorGrid` | `Vector3 ColorAxisX = new(1f, 0.2f, 0.2f)` | `YamaEngine/Core/EngineSystems.cs` | 450 |
| `new` | `EditorGrid` | `Vector3 ColorAxisZ = new(0.2f, 0.4f, 1f)` | `YamaEngine/Core/EngineSystems.cs` | 451 |
| `new` | `EngineConfig` | `MicroClusterConfig MicroClusterConfig = new()` | `YamaEngine/Core/EngineBootstrap.cs` | 584 |
| `new` | `EngineConfig` | `ProbeFieldConfig ProbeFieldConfig = new()` | `YamaEngine/Core/EngineBootstrap.cs` | 585 |
| `new` | `EngineConfig` | `TSRConfig TSRConfig = new()` | `YamaEngine/Core/EngineBootstrap.cs` | 586 |
| `new` | `EngineConfig` | `PathTracerConfig PathTracerConfig = new()` | `YamaEngine/Core/EngineBootstrap.cs` | 587 |
| `new` | `EngineConfig` | `PostProcessingConfig PostProcessConfig = new()` | `YamaEngine/Core/EngineBootstrap.cs` | 588 |
| `new` | `EngineConfig` | `ShadowConfig ShadowConfig = new()` | `YamaEngine/Core/EngineBootstrap.cs` | 589 |
| `new` | `EngineConfig` | `Vector3 Gravity = new(0, -9.81f, 0)` | `YamaEngine/Core/EngineBootstrap.cs` | 596 |
| `new` | `EngineConfig` | `AudioConfig AudioConfig = new()` | `YamaEngine/Core/EngineBootstrap.cs` | 602 |
| `new` | `EngineConfig` | `WorldStreamingConfig WorldStreamingConfig = new()` | `YamaEngine/Core/EngineBootstrap.cs` | 606 |
| `new` | `EngineConfig` | `NavMeshConfig NavMeshConfig = new()` | `YamaEngine/Core/EngineBootstrap.cs` | 607 |
| `new` | `EngineConfig` | `NetworkConfig NetworkConfig = new()` | `YamaEngine/Core/EngineBootstrap.cs` | 611 |
| `new` | `EngineScene` | `readonly List<SceneObject> Objects = new()` | `YamaEngine/Core/EngineCore.cs` | 89 |
| `new` | `EngineScene` | `Vector3 AmbientColor = new(0.2f, 0.2f, 0.25f)` | `YamaEngine/Core/EngineCore.cs` | 90 |
| `new` | `EngineScene` | `Vector3 SkyColor = new(0.53f, 0.81f, 0.92f)` | `YamaEngine/Core/EngineCore.cs` | 91 |
| `new` | `EngineScene` | `Vector3 FogColor = new(0.7f, 0.75f, 0.8f)` | `YamaEngine/Core/EngineCore.cs` | 94 |
| `new` | `EngineSystems` | `readonly CoreTime Time = new()` | `YamaEngine/Core/EngineSystems.cs` | 20 |
| `new` | `EngineSystems` | `readonly RuntimePerformance Performance = new()` | `YamaEngine/Core/EngineSystems.cs` | 21 |
| `new` | `EngineSystems` | `readonly ConsoleVariableSystem ConsoleVariables = new()` | `YamaEngine/Core/EngineSystems.cs` | 22 |
| `new` | `EngineSystems` | `readonly PhysicsScene Physics = new()` | `YamaEngine/Core/EngineSystems.cs` | 23 |
| `new` | `EngineSystems` | `readonly AudioSystem Audio = new()` | `YamaEngine/Core/EngineSystems.cs` | 24 |
| `new` | `EngineSystems` | `readonly ParticleSystemCore Particles = new()` | `YamaEngine/Core/EngineSystems.cs` | 25 |
| `new` | `EngineSystems` | `readonly List<ParticleEffect> ActiveParticleEffects = new()` | `YamaEngine/Core/EngineSystems.cs` | 26 |
| `new` | `EngineSystems` | `readonly WorldStreamingGridSystem WorldStreamingGrid = new()` | `YamaEngine/Core/EngineSystems.cs` | 27 |
| `new` | `EngineSystems` | `readonly NetworkSystem Network = new()` | `YamaEngine/Core/EngineSystems.cs` | 28 |
| `new` | `EngineSystems` | `readonly InputSystem Input = new()` | `YamaEngine/Core/EngineSystems.cs` | 29 |
| `new` | `EngineSystems` | `readonly DCCBridge DCC = new()` | `YamaEngine/Core/EngineSystems.cs` | 30 |
| `new` | `EngineSystems` | `readonly ViewportCamera ViewportCamera = new()` | `YamaEngine/Core/EngineSystems.cs` | 32 |
| `new` | `EngineSystems` | `readonly RenderingFlags Rendering = new()` | `YamaEngine/Core/EngineSystems.cs` | 33 |
| `new` | `EngineSystems` | `readonly SelectionSystem Selection = new()` | `YamaEngine/Core/EngineSystems.cs` | 34 |
| `new` | `EngineSystems` | `readonly GizmoSystem Gizmo = new()` | `YamaEngine/Core/EngineSystems.cs` | 35 |
| `new` | `EngineSystems` | `readonly EditorGrid EditorGrid = new()` | `YamaEngine/Core/EngineSystems.cs` | 36 |
| `new` | `EngineSystems` | `readonly EditorConsole Console = new()` | `YamaEngine/Core/EngineSystems.cs` | 37 |
| `new` | `EntitySnapshot` | `List<ComponentSnapshot> Components = new()` | `YamaEngine/Core/SaveSystem.cs` | 137 |
| `new` | `LogEntry` | `readonly List<LogEntry> Logs = new()` | `YamaEngine/Core/EngineSystems.cs` | 463 |
| `new` | `ModuleManager` | `static void Register<T>() where T : IEngineModule, new()` | `YamaEngine/Core/EngineModule.cs` | 164 |
| `new` | `PhysicsConfig` | `Vector3 Gravity = new(0, -9.81f, 0)` | `YamaEngine/Core/EngineBootstrap.cs` | 688 |
| `new` | `ReferenceEqualityComparer` | `static readonly ReferenceEqualityComparer Instance = new()` | `YamaEngine/Core/SerializationSystem.cs` | 449 |
| `new` | `ReplayData` | `ReplayMetadata Metadata = new()` | `YamaEngine/Core/SaveSystem.cs` | 800 |
| `new` | `ReplayData` | `List<ReplayFrame> Frames = new()` | `YamaEngine/Core/SaveSystem.cs` | 802 |
| `new` | `ReplayFrame` | `Dictionary<int, byte[]> EntityStates = new()` | `YamaEngine/Core/SaveSystem.cs` | 648 |
| `new` | `ReplayFrame` | `List<int> SpawnedEntities = new()` | `YamaEngine/Core/SaveSystem.cs` | 650 |
| `new` | `ReplayFrame` | `List<int> RemovedEntities = new()` | `YamaEngine/Core/SaveSystem.cs` | 652 |
| `new` | `ReplayFrame` | `List<string> Events = new()` | `YamaEngine/Core/SaveSystem.cs` | 654 |
| `new` | `ReplayHighlighter` | `Vector3 HighlightColor = new(1f, 0.8f, 0.2f)` | `YamaEngine/Core/SaveSystem.cs` | 1121 |
| `new` | `ReplayHighlighter` | `readonly List<Vector3> TrailPoints = new()` | `YamaEngine/Core/SaveSystem.cs` | 1123 |
| `new` | `ReplayMetadata` | `List<string> Players = new()` | `YamaEngine/Core/SaveSystem.cs` | 677 |
| `new` | `ReplayRecorder` | `ReplayMetadata Metadata = new()` | `YamaEngine/Core/SaveSystem.cs` | 691 |
| `new` | `SaveReplaySystem` | `ReplayRecorder Recorder = new()` | `YamaEngine/Core/SaveSystem.cs` | 1164 |
| `new` | `SaveReplaySystem` | `ReplayPlayer Player = new()` | `YamaEngine/Core/SaveSystem.cs` | 1166 |
| `new` | `SaveReplaySystem` | `ReplayHighlighter Highlighter = new()` | `YamaEngine/Core/SaveSystem.cs` | 1168 |
| `new` | `SceneCamera` | `Vector3 Position = new(0, 2, 5)` | `YamaEngine/Core/EngineCore.cs` | 173 |
| `new` | `SceneCamera` | `Vector3 ClearColor = new(0.53f, 0.81f, 0.92f)` | `YamaEngine/Core/EngineCore.cs` | 182 |
| `new` | `SceneObject` | `Vector3 Scale = new(1, 1, 1)` | `YamaEngine/Core/EngineCore.cs` | 140 |
| `new` | `SceneObject` | `readonly Dictionary<string, object> Properties = new()` | `YamaEngine/Core/EngineCore.cs` | 143 |
| `new` | `SceneObject` | `readonly List<SceneObject> Children = new()` | `YamaEngine/Core/EngineCore.cs` | 144 |
| `new` | `SceneObject` | `Vector3 BoundsSize = new(1, 1, 1)` | `YamaEngine/Core/EngineCore.cs` | 152 |
| `new` | `SelectionSystem` | `readonly List<Assets.SceneObject> SelectionList = new()` | `YamaEngine/Core/EngineSystems.cs` | 375 |
| `new` | `SplinePathFollower` | `Spline Spline = new(); public float Speed = 1f, Progress` | `YamaEngine/Core/SplinePath.cs` | 296 |
| `new` | `ViewportCamera` | `Vector3 Position = new(5, 4, 8)` | `YamaEngine/Core/EngineSystems.cs` | 269 |
| `new` | `WorldSnapshot` | `List<EntitySnapshot> Entities = new()` | `YamaEngine/Core/SaveSystem.cs` | 158 |
| `new` | `WorldSnapshot` | `List<ResourceReference> Resources = new()` | `YamaEngine/Core/SaveSystem.cs` | 160 |
| `new` | `WorldSnapshot` | `Dictionary<string, string> GameVariables = new()` | `YamaEngine/Core/SaveSystem.cs` | 162 |
| `obj` | `JsonSerializerWrapper` | `string Serialize<T>(T obj)` | `YamaEngine/Core/SerializationSystem.cs` | 362 |
| `obj` | `JsonSerializerWrapper` | `byte[] SerializeBinary<T>(T obj)` | `YamaEngine/Core/SerializationSystem.cs` | 365 |
| `operator` | `AssetHandle` | `static bool operator ==(AssetHandle left, AssetHandle right)` | `YamaEngine/Core/AssetHandle.cs` | 48 |
| `operator` | `AssetHandle` | `static bool operator !=(AssetHandle left, AssetHandle right)` | `YamaEngine/Core/AssetHandle.cs` | 49 |
| `operator` | `EventSubscription` | `static bool operator ==(EventSubscription a, EventSubscription b)` | `YamaEngine/Core/EventBus.cs` | 59 |
| `operator` | `EventSubscription` | `static bool operator !=(EventSubscription a, EventSubscription b)` | `YamaEngine/Core/EventBus.cs` | 60 |
| `operator` | `TimerHandle` | `static bool operator ==(TimerHandle a, TimerHandle b)` | `YamaEngine/Core/TimeManager.cs` | 349 |
| `operator` | `TimerHandle` | `static bool operator !=(TimerHandle a, TimerHandle b)` | `YamaEngine/Core/TimeManager.cs` | 350 |
| `operator` | `Token` | `static bool operator ==(Token a, Token b)` | `YamaEngine/Core/NativeContainers.cs` | 427 |
| `operator` | `Token` | `static bool operator !=(Token a, Token b)` | `YamaEngine/Core/NativeContainers.cs` | 428 |
| `ptr` | `SoftAssetPtr` | `static implicit operator T?(SoftAssetPtr<T> ptr)` | `YamaEngine/Core/AssetHandle.cs` | 119 |
| `timeout` | `CoroutineSystem` | `static IEnumerator WaitForEvent<T>(float timeout = 0) where T : EngineEvent` | `YamaEngine/Core/CoroutineSystem.cs` | 399 |
| `timeout` | `EventBus` | `static Task<T> WaitFor<T>(float timeout = 0) where T : EngineEvent` | `YamaEngine/Core/EventBus.cs` | 334 |
| `typeId` | `SchemaVersion` | `void RegisterType<T>(int typeId)` | `YamaEngine/Core/SerializationSystem.cs` | 410 |
