# 类型索引 · `YamaEngine.PluginSystem`

> 命名空间 YamaEngine.PluginSystem 下的全部类型声明，按源文件顺序排列。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 类型声明 | 115 |
| 公开/受保护成员 | 904 |
| 涉及源文件 | 8 |

---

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
