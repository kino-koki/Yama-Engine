# 深度说明 · Core

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 24 |
| 类型声明 | 185 |
| 公开/受保护成员 | 1391 |
| 源码行数 | 11401 |
| 命名空间 | 3 |
| 外部 using 命名空间 | 42 |
| 平均成员/类型 | 7.52 |

---

## 结构画像

本组共 185 个类型声明，类型形态分布：`class` 134、`struct` 22、`enum` 18、`record` 6、`interface` 5。
公开/受保护成员 1391 个，平均每个类型 7.52 个。
命名空间分布：`YamaEngine.Core` 181、`YamaEngine` 2、`System.Numerics` 2。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Core/GameFeaturesSystem.cs` | 1343 | 15 | 109 |
| `YamaEngine/Core/SaveSystem.cs` | 1214 | 18 | 119 |
| `YamaEngine/Core/LocalizationSystem.cs` | 1045 | 11 | 101 |
| `YamaEngine/Core/WorldSystemsBootstrap.cs` | 1045 | 7 | 63 |
| `YamaEngine/Core/EngineBootstrap.cs` | 849 | 21 | 164 |
| `YamaEngine/Core/EngineModule.cs` | 568 | 13 | 57 |
| `YamaEngine/Core/EngineRuntimeModules.cs` | 560 | 12 | 98 |
| `YamaEngine/Core/NativeContainers.cs` | 495 | 7 | 61 |
| `YamaEngine/Core/EngineSystems.cs` | 493 | 12 | 122 |
| `YamaEngine/Core/MathUtils.cs` | 460 | 7 | 68 |
| `YamaEngine/Core/SerializationSystem.cs` | 451 | 8 | 66 |
| `YamaEngine/Core/CoroutineSystem.cs` | 430 | 10 | 20 |
| `YamaEngine/Core/EventBus.cs` | 387 | 11 | 37 |
| `YamaEngine/Core/TimeManager.cs` | 352 | 3 | 34 |
| `YamaEngine/Core/SplinePath.cs` | 341 | 7 | 36 |
| `YamaEngine/Core/ThreadPoolManager.cs` | 244 | 3 | 28 |
| `YamaEngine/Core/CheatManager.cs` | 243 | 3 | 21 |
| `YamaEngine/Core/EngineCore.cs` | 215 | 5 | 88 |
| `YamaEngine/Core/GameTimer.cs` | 191 | 3 | 19 |
| `YamaEngine/Core/AssetHandle.cs` | 120 | 3 | 26 |
| `YamaEngine/Core/PngCodec.cs` | 115 | 1 | 2 |
| `YamaEngine/Core/EngineFoundation.cs` | 106 | 2 | 34 |
| `YamaEngine/Core/Time.cs` | 70 | 1 | 13 |
| `YamaEngine/Core/MathExtensions.cs` | 64 | 2 | 5 |

## 行数最高的十个文件

- `YamaEngine/Core/GameFeaturesSystem.cs` — 1343 行
- `YamaEngine/Core/SaveSystem.cs` — 1214 行
- `YamaEngine/Core/LocalizationSystem.cs` — 1045 行
- `YamaEngine/Core/WorldSystemsBootstrap.cs` — 1045 行
- `YamaEngine/Core/EngineBootstrap.cs` — 849 行
- `YamaEngine/Core/EngineModule.cs` — 568 行
- `YamaEngine/Core/EngineRuntimeModules.cs` — 560 行
- `YamaEngine/Core/NativeContainers.cs` — 495 行
- `YamaEngine/Core/EngineSystems.cs` — 493 行
- `YamaEngine/Core/MathUtils.cs` — 460 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 144 |
| `System.Runtime.CompilerServices` | 77 |
| `System.Diagnostics` | 74 |
| `YamaEngine.ECS` | 66 |
| `YamaEngine.Networking` | 63 |
| `YamaEngine.Audio` | 52 |
| `YamaEngine.Input` | 52 |
| `System.Text` | 52 |
| `YamaEngine.Physics` | 45 |
| `YamaEngine.Assets` | 45 |
| `YamaEngine.Particles` | 45 |
| `YamaEngine.World` | 45 |
| `System.IO` | 45 |
| `YamaEngine.RHI` | 40 |
| `YamaEngine.Rendering` | 40 |
| `YamaEngine.Scripting` | 40 |
| `System.Threading` | 39 |
| `System.Linq` | 39 |
| `System.Collections.Concurrent` | 33 |
| `YamaEngine.Animation` | 33 |
| `YamaEngine.AI` | 33 |
| `YamaEngine.Editor` | 33 |
| `YamaEngine.Materials` | 33 |
| `YamaEngine.UI` | 33 |
| `YamaEngine.Scenes` | 33 |
| `YamaEngine.Build` | 33 |
| `System.Reflection` | 28 |
| `System.Text.Json` | 26 |
| `System.IO.Compression` | 19 |
| `System.Threading.Tasks` | 18 |
| `System.Collections` | 17 |
| `System.Runtime.Loader` | 15 |
| `System.Text.Json.Serialization` | 15 |
| `System.Text.RegularExpressions` | 14 |
| `YamaEngine.Config` | 12 |
| `YamaEngine.DCC` | 12 |
| `YamaEngine.Scripting.Abi` | 12 |
| `System.Globalization` | 11 |
| `YamaEngine.Localization` | 11 |
| `YamaEngine.GameFramework` | 10 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `SceneRendererReal` | 3 |
| `PathTracer` | 18 |
| `EntityComponentSystem` | 20 |
| `MicroClusterVisibility` | 9 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Core.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `AssetHandle` | `struct` | 14 | `YamaEngine/Core/AssetHandle.cs` | 10 |
| `AssetHandleRegistry` | `class` | 5 | `YamaEngine/Core/AssetHandle.cs` | 59 |
| `SoftAssetPtr` | `class` | 7 | `YamaEngine/Core/AssetHandle.cs` | 93 |
| `CheatManager` | `class` | 12 | `YamaEngine/Core/CheatManager.cs` | 11 |
| `CheatCommand` | `class` | 6 | `YamaEngine/Core/CheatManager.cs` | 222 |
| `CheatCommandAttribute` | `class` | 3 | `YamaEngine/Core/CheatManager.cs` | 234 |
| `YieldInstruction` | `class` | 0 | `YamaEngine/Core/CoroutineSystem.cs` | 22 |
| `WaitForSeconds` | `class` | 1 | `YamaEngine/Core/CoroutineSystem.cs` | 28 |
| `WaitForFrames` | `class` | 1 | `YamaEngine/Core/CoroutineSystem.cs` | 45 |
| `WaitUntil` | `class` | 1 | `YamaEngine/Core/CoroutineSystem.cs` | 60 |
| `WaitAll` | `class` | 1 | `YamaEngine/Core/CoroutineSystem.cs` | 68 |
| `WaitAny` | `class` | 1 | `YamaEngine/Core/CoroutineSystem.cs` | 81 |
| `WaitForFixedUpdate` | `class` | 0 | `YamaEngine/Core/CoroutineSystem.cs` | 94 |
| `WaitForSignal` | `class` | 0 | `YamaEngine/Core/CoroutineSystem.cs` | 107 |
| `CoroutineHandle` | `class` | 7 | `YamaEngine/Core/CoroutineSystem.cs` | 136 |
| `CoroutineSystem` | `class` | 8 | `YamaEngine/Core/CoroutineSystem.cs` | 200 |
| `EngineBootstrap` | `class` | 36 | `YamaEngine/Core/EngineBootstrap.cs` | 33 |
| `EngineConfig` | `class` | 27 | `YamaEngine/Core/EngineBootstrap.cs` | 568 |
| `RendererType` | `enum` | 0 | `YamaEngine/Core/EngineBootstrap.cs` | 614 |
| `MicroClusterConfig` | `class` | 6 | `YamaEngine/Core/EngineBootstrap.cs` | 620 |
| `ProbeFieldConfig` | `class` | 7 | `YamaEngine/Core/EngineBootstrap.cs` | 630 |
| `TSRConfig` | `class` | 4 | `YamaEngine/Core/EngineBootstrap.cs` | 641 |
| `TSRMode` | `enum` | 0 | `YamaEngine/Core/EngineBootstrap.cs` | 649 |
| `PathTracerConfig` | `class` | 5 | `YamaEngine/Core/EngineBootstrap.cs` | 651 |
| `PostProcessingConfig` | `class` | 9 | `YamaEngine/Core/EngineBootstrap.cs` | 660 |
| `ShadowConfig` | `class` | 5 | `YamaEngine/Core/EngineBootstrap.cs` | 673 |
| `PhysicsConfig` | `class` | 5 | `YamaEngine/Core/EngineBootstrap.cs` | 686 |
| `WorldStreamingConfig` | `class` | 5 | `YamaEngine/Core/EngineBootstrap.cs` | 695 |
| `NavMeshConfig` | `class` | 7 | `YamaEngine/Core/EngineBootstrap.cs` | 704 |
| `AudioConfig` | `class` | 5 | `YamaEngine/Core/EngineBootstrap.cs` | 715 |
| `NetworkConfig` | `class` | 5 | `YamaEngine/Core/EngineBootstrap.cs` | 724 |
| `RenderContext` | `class` | 7 | `YamaEngine/Core/EngineBootstrap.cs` | 737 |
| `RenderCamera` | `class` | 12 | `YamaEngine/Core/EngineBootstrap.cs` | 752 |
| `IRenderer` | `interface` | 0 | `YamaEngine/Core/EngineBootstrap.cs` | 780 |
| `RendererConfig` | `class` | 8 | `YamaEngine/Core/EngineBootstrap.cs` | 787 |
| `EngineStats` | `class` | 7 | `YamaEngine/Core/EngineBootstrap.cs` | 803 |
| `PhaseStat` | `class` | 4 | `YamaEngine/Core/EngineBootstrap.cs` | 842 |
| `EngineTime` | `class` | 10 | `YamaEngine/Core/EngineCore.cs` | 7 |
| `EnginePerformance` | `class` | 19 | `YamaEngine/Core/EngineCore.cs` | 48 |
| `EngineScene` | `class` | 15 | `YamaEngine/Core/EngineCore.cs` | 85 |
| `SceneObject` | `class` | 23 | `YamaEngine/Core/EngineCore.cs` | 133 |
| `SceneCamera` | `class` | 21 | `YamaEngine/Core/EngineCore.cs` | 170 |
| `MathHelper` | `class` | 34 | `YamaEngine/Core/EngineFoundation.cs` | 24 |
| `Key` | `enum` | 0 | `YamaEngine/Core/EngineFoundation.cs` | 92 |
| `IEngineModule` | `interface` | 0 | `YamaEngine/Core/EngineModule.cs` | 23 |
| `EngineModuleBase` | `class` | 10 | `YamaEngine/Core/EngineModule.cs` | 57 |
| `ModuleState` | `enum` | 0 | `YamaEngine/Core/EngineModule.cs` | 77 |
| `ModuleMetadata` | `class` | 6 | `YamaEngine/Core/EngineModule.cs` | 89 |
| `ModuleTimingInfo` | `struct` | 6 | `YamaEngine/Core/EngineModule.cs` | 105 |
| `ModuleManager` | `class` | 12 | `YamaEngine/Core/EngineModule.cs` | 135 |
| `EngineModuleAttribute` | `class` | 3 | `YamaEngine/Core/EngineModule.cs` | 445 |
| `CoreModule` | `class` | 4 | `YamaEngine/Core/EngineModule.cs` | 455 |
| `JobModule` | `class` | 5 | `YamaEngine/Core/EngineModule.cs` | 479 |
| `JobSystemShim` | `class` | 2 | `YamaEngine/Core/EngineModule.cs` | 505 |
| `ConfigModule` | `class` | 4 | `YamaEngine/Core/EngineModule.cs` | 513 |
| `VFSModule` | `class` | 4 | `YamaEngine/Core/EngineModule.cs` | 528 |
| `ModuleDiscovery` | `class` | 1 | `YamaEngine/Core/EngineModule.cs` | 542 |
| `RHIModule` | `class` | 17 | `YamaEngine/Core/EngineRuntimeModules.cs` | 45 |
| `ECSModule` | `class` | 6 | `YamaEngine/Core/EngineRuntimeModules.cs` | 152 |
| `AssetModule` | `class` | 7 | `YamaEngine/Core/EngineRuntimeModules.cs` | 175 |
| `PhysicsModule` | `class` | 6 | `YamaEngine/Core/EngineRuntimeModules.cs` | 201 |
| `AnimationModule` | `class` | 6 | `YamaEngine/Core/EngineRuntimeModules.cs` | 224 |
| `ScriptModule` | `class` | 7 | `YamaEngine/Core/EngineRuntimeModules.cs` | 250 |
| `RenderModule` | `class` | 14 | `YamaEngine/Core/EngineRuntimeModules.cs` | 278 |
| `WorldModule` | `class` | 9 | `YamaEngine/Core/EngineRuntimeModules.cs` | 402 |
| `MaterialModule` | `class` | 6 | `YamaEngine/Core/EngineRuntimeModules.cs` | 447 |
| `UIModule` | `class` | 7 | `YamaEngine/Core/EngineRuntimeModules.cs` | 472 |
| `InputModule` | `class` | 6 | `YamaEngine/Core/EngineRuntimeModules.cs` | 509 |
| `NetworkModule` | `class` | 7 | `YamaEngine/Core/EngineRuntimeModules.cs` | 532 |
| `EngineSystems` | `class` | 38 | `YamaEngine/Core/EngineSystems.cs` | 18 |
| `CoreTime` | `class` | 7 | `YamaEngine/Core/EngineSystems.cs` | 205 |
| `RuntimePerformance` | `class` | 11 | `YamaEngine/Core/EngineSystems.cs` | 234 |
| `ViewportCamera` | `class` | 22 | `YamaEngine/Core/EngineSystems.cs` | 267 |
| `RenderingFlags` | `class` | 15 | `YamaEngine/Core/EngineSystems.cs` | 353 |
| `SelectionSystem` | `class` | 7 | `YamaEngine/Core/EngineSystems.cs` | 372 |
| `GizmoSystem` | `class` | 6 | `YamaEngine/Core/EngineSystems.cs` | 423 |
| `GizmoMode` | `enum` | 0 | `YamaEngine/Core/EngineSystems.cs` | 433 |
| `GizmoSpace` | `enum` | 0 | `YamaEngine/Core/EngineSystems.cs` | 438 |
| `EditorGrid` | `class` | 7 | `YamaEngine/Core/EngineSystems.cs` | 443 |
| `EditorConsole` | `class` | 0 | `YamaEngine/Core/EngineSystems.cs` | 454 |
| `LogEntry` | `struct` | 9 | `YamaEngine/Core/EngineSystems.cs` | 456 |
| `EngineEvent` | `record` | 3 | `YamaEngine/Core/EventBus.cs` | 25 |
| `EngineStartedEvent` | `record` | 0 | `YamaEngine/Core/EventBus.cs` | 38 |
| `EngineShutdownEvent` | `record` | 0 | `YamaEngine/Core/EventBus.cs` | 39 |
| `EngineTickEvent` | `record` | 0 | `YamaEngine/Core/EventBus.cs` | 40 |
| `SceneLoadedEvent` | `record` | 0 | `YamaEngine/Core/EventBus.cs` | 41 |
| `SceneUnloadedEvent` | `record` | 1 | `YamaEngine/Core/EventBus.cs` | 42 |
| `EventSubscription` | `struct` | 6 | `YamaEngine/Core/EventBus.cs` | 49 |
| `EventHandlerEntry` | `class` | 8 | `YamaEngine/Core/EventBus.cs` | 64 |
| `DispatchMode` | `enum` | 0 | `YamaEngine/Core/EventBus.cs` | 77 |
| `DeferredEvent` | `class` | 3 | `YamaEngine/Core/EventBus.cs` | 88 |
| `EventBus` | `class` | 16 | `YamaEngine/Core/EventBus.cs` | 105 |
| `GameFeatureState` | `enum` | 0 | `YamaEngine/Core/GameFeaturesSystem.cs` | 48 |
| `PluginManifest` | `class` | 15 | `YamaEngine/Core/GameFeaturesSystem.cs` | 76 |
| `PluginManifestAction` | `class` | 2 | `YamaEngine/Core/GameFeaturesSystem.cs` | 153 |
| `GameFeature` | `class` | 16 | `YamaEngine/Core/GameFeaturesSystem.cs` | 171 |
| `GameFeaturePlugin` | `class` | 9 | `YamaEngine/Core/GameFeaturesSystem.cs` | 256 |
| `PluginAssemblyLoadContext` | `class` | 3 | `YamaEngine/Core/GameFeaturesSystem.cs` | 355 |
| `IGameFeatureModule` | `interface` | 0 | `YamaEngine/Core/GameFeaturesSystem.cs` | 400 |
| `GameFeatureAction` | `class` | 7 | `YamaEngine/Core/GameFeaturesSystem.cs` | 419 |
| `GameFeatureAction_AddComponent` | `class` | 3 | `YamaEngine/Core/GameFeaturesSystem.cs` | 453 |
| `GameFeatureAction_RegisterSystem` | `class` | 3 | `YamaEngine/Core/GameFeaturesSystem.cs` | 506 |
| `GameFeatureAction_LoadAsset` | `class` | 3 | `YamaEngine/Core/GameFeaturesSystem.cs` | 563 |
| `GameFeatureAction_InjectConfig` | `class` | 3 | `YamaEngine/Core/GameFeaturesSystem.cs` | 611 |
| `GameFeatureStateChangedEventArgs` | `class` | 5 | `YamaEngine/Core/GameFeaturesSystem.cs` | 672 |
| `GameFeaturesSubsystem` | `class` | 40 | `YamaEngine/Core/GameFeaturesSystem.cs` | 701 |
| `IConfigurationTarget` | `interface` | 0 | `YamaEngine/Core/GameFeaturesSystem.cs` | 1338 |
| `GameTimer` | `class` | 15 | `YamaEngine/Core/GameTimer.cs` | 9 |
| `ScopeTimer` | `struct` | 1 | `YamaEngine/Core/GameTimer.cs` | 155 |
| `MicroTimer` | `class` | 3 | `YamaEngine/Core/GameTimer.cs` | 178 |
| `LocaleInfo` | `class` | 8 | `YamaEngine/Core/LocalizationSystem.cs` | 33 |
| `TextDirection` | `enum` | 0 | `YamaEngine/Core/LocalizationSystem.cs` | 63 |
| `LocalePresets` | `class` | 13 | `YamaEngine/Core/LocalizationSystem.cs` | 75 |
| `LocalizedStringEntry` | `class` | 7 | `YamaEngine/Core/LocalizationSystem.cs` | 127 |
| `FontFallbackChain` | `class` | 4 | `YamaEngine/Core/LocalizationSystem.cs` | 155 |
| `FormatArguments` | `class` | 8 | `YamaEngine/Core/LocalizationSystem.cs` | 187 |
| `MissingStringRecord` | `struct` | 4 | `YamaEngine/Core/LocalizationSystem.cs` | 234 |
| `StringTableLoader` | `class` | 6 | `YamaEngine/Core/LocalizationSystem.cs` | 262 |
| `Localization` | `class` | 36 | `YamaEngine/Core/LocalizationSystem.cs` | 446 |
| `LocalizationStats` | `class` | 7 | `YamaEngine/Core/LocalizationSystem.cs` | 981 |
| `LocalizationSystem` | `class` | 8 | `YamaEngine/Core/LocalizationSystem.cs` | 1009 |
| `Vector3MathExtensions` | `class` | 4 | `YamaEngine/Core/MathExtensions.cs` | 17 |
| `ReadOnlyListExtensions` | `class` | 1 | `YamaEngine/Core/MathExtensions.cs` | 53 |
| `YamaRandom` | `class` | 13 | `YamaEngine/Core/MathUtils.cs` | 19 |
| `MathConstants` | `class` | 9 | `YamaEngine/Core/MathUtils.cs` | 103 |
| `MathUtils` | `class` | 25 | `YamaEngine/Core/MathUtils.cs` | 117 |
| `Easing` | `class` | 12 | `YamaEngine/Core/MathUtils.cs` | 276 |
| `HalfPrecision` | `class` | 2 | `YamaEngine/Core/MathUtils.cs` | 332 |
| `GeometryUtils` | `class` | 4 | `YamaEngine/Core/MathUtils.cs` | 373 |
| `ColorUtils` | `class` | 3 | `YamaEngine/Core/MathUtils.cs` | 410 |
| `NativeList` | `struct` | 15 | `YamaEngine/Core/NativeContainers.cs` | 21 |
| `Enumerator` | `struct` | 4 | `YamaEngine/Core/NativeContainers.cs` | 124 |
| `SmallBuffer` | `struct` | 6 | `YamaEngine/Core/NativeContainers.cs` | 143 |
| `RingBuffer` | `struct` | 11 | `YamaEngine/Core/NativeContainers.cs` | 218 |
| `SparseSet` | `struct` | 12 | `YamaEngine/Core/NativeContainers.cs` | 289 |
| `TokenList` | `class` | 1 | `YamaEngine/Core/NativeContainers.cs` | 409 |
| `Token` | `struct` | 12 | `YamaEngine/Core/NativeContainers.cs` | 420 |
| `PngCodec` | `class` | 2 | `YamaEngine/Core/PngCodec.cs` | 17 |
| `SaveFileHeader` | `struct` | 9 | `YamaEngine/Core/SaveSystem.cs` | 50 |
| `SaveSlotInfo` | `class` | 10 | `YamaEngine/Core/SaveSystem.cs` | 77 |
| `ResourceReference` | `struct` | 4 | `YamaEngine/Core/SaveSystem.cs` | 106 |
| `EntitySnapshot` | `class` | 4 | `YamaEngine/Core/SaveSystem.cs` | 128 |
| `ComponentSnapshot` | `class` | 2 | `YamaEngine/Core/SaveSystem.cs` | 142 |
| `WorldSnapshot` | `class` | 4 | `YamaEngine/Core/SaveSystem.cs` | 155 |
| `SaveSerializer` | `class` | 6 | `YamaEngine/Core/SaveSystem.cs` | 172 |
| `ISaveMigrator` | `interface` | 0 | `YamaEngine/Core/SaveSystem.cs` | 349 |
| `SaveSlotManager` | `class` | 13 | `YamaEngine/Core/SaveSystem.cs` | 363 |
| `ReplayFrame` | `class` | 7 | `YamaEngine/Core/SaveSystem.cs` | 639 |
| `ReplayMetadata` | `class` | 8 | `YamaEngine/Core/SaveSystem.cs` | 660 |
| `ReplayRecorder` | `class` | 8 | `YamaEngine/Core/SaveSystem.cs` | 684 |
| `ReplayData` | `class` | 2 | `YamaEngine/Core/SaveSystem.cs` | 797 |
| `ReplayPlaybackState` | `enum` | 0 | `YamaEngine/Core/SaveSystem.cs` | 806 |
| `ReplayPlayer` | `class` | 15 | `YamaEngine/Core/SaveSystem.cs` | 821 |
| `ReplayExporter` | `class` | 5 | `YamaEngine/Core/SaveSystem.cs` | 980 |
| `ReplayHighlighter` | `class` | 8 | `YamaEngine/Core/SaveSystem.cs` | 1114 |
| `SaveReplaySystem` | `class` | 14 | `YamaEngine/Core/SaveSystem.cs` | 1156 |
| `SerializedType` | `enum` | 0 | `YamaEngine/Core/SerializationSystem.cs` | 7 |
| `SerializedField` | `struct` | 3 | `YamaEngine/Core/SerializationSystem.cs` | 16 |
| `BinarySerializer` | `class` | 49 | `YamaEngine/Core/SerializationSystem.cs` | 23 |
| `JsonSerializerWrapper` | `class` | 4 | `YamaEngine/Core/SerializationSystem.cs` | 352 |
| `CSVSerializer` | `class` | 1 | `YamaEngine/Core/SerializationSystem.cs` | 377 |
| `VersionedSerializer` | `class` | 0 | `YamaEngine/Core/SerializationSystem.cs` | 400 |
| `SchemaVersion` | `struct` | 6 | `YamaEngine/Core/SerializationSystem.cs` | 402 |
| `ReferenceEqualityComparer` | `class` | 3 | `YamaEngine/Core/SerializationSystem.cs` | 446 |
| `SplineType` | `enum` | 0 | `YamaEngine/Core/SplinePath.cs` | 3 |
| `SplineWrapMode` | `enum` | 0 | `YamaEngine/Core/SplinePath.cs` | 4 |
| `SplineTangentMode` | `enum` | 0 | `YamaEngine/Core/SplinePath.cs` | 5 |
| `PathFollowMode` | `enum` | 0 | `YamaEngine/Core/SplinePath.cs` | 6 |
| `SplinePoint` | `struct` | 4 | `YamaEngine/Core/SplinePath.cs` | 8 |
| `Spline` | `class` | 21 | `YamaEngine/Core/SplinePath.cs` | 16 |
| `SplinePathFollower` | `class` | 11 | `YamaEngine/Core/SplinePath.cs` | 294 |
| `ThreadPoolManager` | `class` | 12 | `YamaEngine/Core/ThreadPoolManager.cs` | 12 |
| `ThreadPoolStats` | `struct` | 9 | `YamaEngine/Core/ThreadPoolManager.cs` | 176 |
| `TaskHandle` | `class` | 7 | `YamaEngine/Core/ThreadPoolManager.cs` | 212 |
| `Time` | `class` | 13 | `YamaEngine/Core/Time.cs` | 17 |
| `TimeManager` | `class` | 23 | `YamaEngine/Core/TimeManager.cs` | 23 |
| `TimerEntry` | `struct` | 5 | `YamaEngine/Core/TimeManager.cs` | 313 |
| `TimerHandle` | `struct` | 6 | `YamaEngine/Core/TimeManager.cs` | 326 |
| `GraphicsAPI` | `enum` | 0 | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 24 |
| `PhysicsEngineType` | `enum` | 0 | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 35 |
| `ScriptBackend` | `enum` | 0 | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 48 |
| `BootstrapConfig` | `class` | 28 | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 64 |
| `SubsystemInfo` | `struct` | 7 | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 175 |
| `SubsystemDependency` | `struct` | 4 | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 214 |
| `WorldSystemsBootstrap` | `class` | 24 | `YamaEngine/Core/WorldSystemsBootstrap.cs` | 227 |
