# 深度说明 · PluginSystem

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 8 |
| 类型声明 | 115 |
| 公开/受保护成员 | 904 |
| 源码行数 | 8070 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 18 |
| 平均成员/类型 | 7.86 |

---

## 结构画像

本组共 115 个类型声明，类型形态分布：`class` 85、`enum` 20、`interface` 9、`struct` 1。
公开/受保护成员 904 个，平均每个类型 7.86 个。
命名空间分布：`YamaEngine.PluginSystem` 115。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1477 | 18 | 202 |
| `YamaEngine/PluginSystem/ModSystem.cs` | 1136 | 12 | 143 |
| `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 1102 | 13 | 98 |
| `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 1073 | 13 | 142 |
| `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 892 | 8 | 71 |
| `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 856 | 17 | 62 |
| `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 806 | 7 | 84 |
| `YamaEngine/PluginSystem/PluginEventSystem.cs` | 728 | 27 | 102 |

## 行数最高的十个文件

- `YamaEngine/PluginSystem/PluginCoreSystem.cs` — 1477 行
- `YamaEngine/PluginSystem/ModSystem.cs` — 1136 行
- `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` — 1102 行
- `YamaEngine/PluginSystem/PluginMarketSystem.cs` — 1073 行
- `YamaEngine/PluginSystem/PluginAssetSystem.cs` — 892 行
- `YamaEngine/PluginSystem/PluginServiceSystem.cs` — 856 行
- `YamaEngine/PluginSystem/ContentPatchSystem.cs` — 806 行
- `YamaEngine/PluginSystem/PluginEventSystem.cs` — 728 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Concurrent` | 115 |
| `System.Collections.Generic` | 115 |
| `System.Linq` | 115 |
| `System.Numerics` | 115 |
| `System.Threading` | 115 |
| `System.Threading.Tasks` | 83 |
| `System.IO` | 64 |
| `System.Text.Json` | 64 |
| `System.Reflection` | 55 |
| `System.Text.Json.Serialization` | 51 |
| `System.Diagnostics` | 40 |
| `System.Runtime.Loader` | 31 |
| `System.Net.Http` | 13 |
| `Microsoft.CodeAnalysis` | 13 |
| `Microsoft.CodeAnalysis.CSharp` | 13 |
| `Microsoft.CodeAnalysis.Emit` | 13 |
| `System.IO.Compression` | 12 |
| `System.Reflection.Emit` | 7 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/PluginSystem.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `PatchType` | `enum` | 0 | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 28 |
| `PatchTargetType` | `enum` | 0 | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 43 |
| `PatchContext` | `class` | 16 | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 58 |
| `PatchDescriptor` | `class` | 17 | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 132 |
| `PatchSecurityPolicy` | `class` | 13 | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 162 |
| `PatchInvokeResult` | `struct` | 5 | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 209 |
| `ContentPatcher` | `class` | 33 | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 223 |
| `ModState` | `enum` | 0 | `YamaEngine/PluginSystem/ModSystem.cs` | 33 |
| `ModSource` | `enum` | 0 | `YamaEngine/PluginSystem/ModSystem.cs` | 44 |
| `ModContentType` | `enum` | 0 | `YamaEngine/PluginSystem/ModSystem.cs` | 55 |
| `ModConflictType` | `enum` | 0 | `YamaEngine/PluginSystem/ModSystem.cs` | 73 |
| `ModDependency` | `class` | 7 | `YamaEngine/PluginSystem/ModSystem.cs` | 87 |
| `ModInfo` | `class` | 27 | `YamaEngine/PluginSystem/ModSystem.cs` | 108 |
| `ModManifest` | `class` | 24 | `YamaEngine/PluginSystem/ModSystem.cs` | 159 |
| `ModConflict` | `class` | 7 | `YamaEngine/PluginSystem/ModSystem.cs` | 268 |
| `ModContentPackage` | `class` | 11 | `YamaEngine/PluginSystem/ModSystem.cs` | 286 |
| `Mod` | `class` | 20 | `YamaEngine/PluginSystem/ModSystem.cs` | 327 |
| `ModManager` | `class` | 39 | `YamaEngine/PluginSystem/ModSystem.cs` | 456 |
| `ModCompatibilityReport` | `class` | 8 | `YamaEngine/PluginSystem/ModSystem.cs` | 1119 |
| `PluginAssetType` | `enum` | 0 | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 29 |
| `AssetMergeMode` | `enum` | 0 | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 49 |
| `PluginAssetEntry` | `class` | 13 | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 68 |
| `AssetMountPoint` | `class` | 7 | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 95 |
| `AssetRedirect` | `class` | 5 | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 112 |
| `AssetDependencyRecord` | `class` | 6 | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 127 |
| `AssetSearchResult` | `class` | 4 | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 144 |
| `PluginAssetProvider` | `class` | 36 | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 158 |
| `SemanticVersion` | `class` | 20 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 36 |
| `VersionRange` | `class` | 9 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 125 |
| `PluginState` | `enum` | 0 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 220 |
| `PluginLoadPhase` | `enum` | 0 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 235 |
| `PluginLogLevel` | `enum` | 0 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 246 |
| `PluginPermissionFlags` | `enum` | 0 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 263 |
| `PluginPermission` | `class` | 12 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 279 |
| `PluginDependency` | `class` | 7 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 334 |
| `PluginInfo` | `class` | 17 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 355 |
| `PluginDescriptor` | `class` | 17 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 388 |
| `PluginConfig` | `class` | 15 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 469 |
| `PluginLogger` | `class` | 20 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 609 |
| `IPlugin` | `interface` | 0 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 706 |
| `PluginContext` | `class` | 11 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 722 |
| `PluginBase` | `class` | 18 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 748 |
| `PluginLoadContext` | `class` | 9 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 809 |
| `LoadedPlugin` | `class` | 10 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 901 |
| `PluginManager` | `class` | 37 | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 921 |
| `EventPriority` | `enum` | 0 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 27 |
| `PluginEvent` | `class` | 7 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 48 |
| `EngineInitEvent` | `class` | 2 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 80 |
| `EngineShutdownEvent` | `class` | 1 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 87 |
| `WorldLoadEvent` | `class` | 2 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 93 |
| `WorldUnloadEvent` | `class` | 1 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 100 |
| `GameStartEvent` | `class` | 2 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 110 |
| `GameEndEvent` | `class` | 2 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 117 |
| `PlayerJoinEvent` | `class` | 2 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 124 |
| `PlayerLeaveEvent` | `class` | 3 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 131 |
| `ActorSpawnEvent` | `class` | 4 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 139 |
| `ActorDestroyEvent` | `class` | 2 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 148 |
| `PreRenderEvent` | `class` | 3 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 159 |
| `PostRenderEvent` | `class` | 2 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 167 |
| `RenderUIEvent` | `class` | 1 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 174 |
| `RenderDebugEvent` | `class` | 1 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 180 |
| `KeyPressEvent` | `class` | 3 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 190 |
| `MouseClickEvent` | `class` | 3 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 198 |
| `ActionTriggeredEvent` | `class` | 2 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 206 |
| `AssetLoadedEvent` | `class` | 3 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 217 |
| `AssetUnloadedEvent` | `class` | 1 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 225 |
| `AssetReloadedEvent` | `class` | 3 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 231 |
| `CustomEvent` | `class` | 4 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 243 |
| `MessageEvent` | `class` | 3 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 262 |
| `EventHandlerRegistration` | `class` | 9 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 276 |
| `EventHistoryEntry` | `class` | 8 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 294 |
| `PluginEventBus` | `class` | 28 | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 311 |
| `MarketSourceType` | `enum` | 0 | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 32 |
| `MarketSortMode` | `enum` | 0 | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 42 |
| `DownloadState` | `enum` | 0 | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 55 |
| `ReviewStatus` | `enum` | 0 | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 68 |
| `MarketSource` | `class` | 10 | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 82 |
| `MarketPluginInfo` | `class` | 27 | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 104 |
| `PluginVersionHistory` | `class` | 6 | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 139 |
| `MarketSearchRequest` | `class` | 11 | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 155 |
| `MarketSearchResult` | `class` | 9 | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 173 |
| `DownloadTask` | `class` | 17 | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 194 |
| `PluginReview` | `class` | 15 | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 231 |
| `MarketCacheEntry` | `class` | 4 | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 256 |
| `PluginMarket` | `class` | 43 | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 270 |
| `IService` | `interface` | 0 | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 28 |
| `IService` | `interface` | 0 | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 41 |
| `ServiceLifetime` | `enum` | 0 | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 48 |
| `ServiceDescriptor` | `class` | 9 | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 63 |
| `ServiceOverrideRecord` | `class` | 5 | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 83 |
| `ILogService` | `interface` | 0 | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 99 |
| `IConfigService` | `interface` | 0 | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 105 |
| `IEventService` | `interface` | 0 | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 113 |
| `IAssetService` | `interface` | 0 | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 120 |
| `INetworkService` | `interface` | 0 | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 128 |
| `ISaveService` | `interface` | 0 | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 136 |
| `LogService` | `class` | 4 | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 148 |
| `ConfigService` | `class` | 6 | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 163 |
| `EventService` | `class` | 5 | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 192 |
| `AssetService` | `class` | 6 | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 207 |
| `PluginServiceRegistry` | `class` | 27 | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 224 |
| `InjectAttribute` | `class` | 0 | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 851 |
| `HotReloadStrategy` | `enum` | 0 | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 37 |
| `HotReloadStatus` | `enum` | 0 | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 52 |
| `HotReloadOptions` | `class` | 14 | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 65 |
| `CompileDiagnostic` | `class` | 11 | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 88 |
| `CompileResult` | `class` | 12 | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 107 |
| `FileChangeInfo` | `class` | 5 | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 133 |
| `FieldMapping` | `class` | 5 | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 148 |
| `StateMigrator` | `class` | 5 | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 158 |
| `BeforeReloadEventArgs` | `class` | 3 | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 284 |
| `AfterReloadEventArgs` | `class` | 5 | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 292 |
| `ReloadFailedEventArgs` | `class` | 3 | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 302 |
| `ReloadSkippedEventArgs` | `class` | 2 | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 310 |
| `ScriptHotReloader` | `class` | 33 | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 321 |
