# 签名倒排索引 · `YamaEngine.PluginSystem`

> 904 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 904 |
| 不同成员名 | 647 |
| 涉及类型 | 85 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AccessCount` | `AssetDependencyRecord` | `int AccessCount` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 133 |
| `AccessTime` | `AssetDependencyRecord` | `DateTime AccessTime` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 132 |
| `ActionName` | `ActionTriggeredEvent` | `string? ActionName` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 208 |
| `ActiveCount` | `ModManager` | `int ActiveCount` | `YamaEngine/PluginSystem/ModSystem.cs` | 1091 |
| `ActorId` | `ActorDestroyEvent` | `ulong ActorId` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 150 |
| `ActorId` | `ActorSpawnEvent` | `ulong ActorId` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 144 |
| `ActorType` | `ActorDestroyEvent` | `string? ActorType` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 151 |
| `ActorType` | `ActorSpawnEvent` | `string? ActorType` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 141 |
| `AddAssetFile` | `ModContentPackage` | `void AddAssetFile(string path)` | `YamaEngine/PluginSystem/ModSystem.cs` | 295 |
| `AddFinalizer` | `ContentPatcher` | `string? AddFinalizer(MethodBase targetMethod, MethodInfo finalizerMethod, object? patchInstance = null,` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 294 |
| `AddLevelFilter` | `PluginLogger` | `void AddLevelFilter(PluginLogLevel level)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 691 |
| `AddPostfix` | `ContentPatcher` | `string? AddPostfix(MethodBase targetMethod, MethodInfo postfixMethod, object? patchInstance = null,` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 272 |
| `AddPrefix` | `ContentPatcher` | `string? AddPrefix(MethodBase targetMethod, MethodInfo prefixMethod, object? patchInstance = null,` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 265 |
| `AddProbingPath` | `PluginLoadContext` | `void AddProbingPath(string path)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 832 |
| `AddRedirect` | `PluginAssetProvider` | `void AddRedirect(string fromPath, string toPath, string pluginId, int priority = 100)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 546 |
| `AddReference` | `ScriptHotReloader` | `void AddReference(string assemblyPath)` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 424 |
| `AddReference` | `ScriptHotReloader` | `void AddReference(Assembly assembly)` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 434 |
| `AddReplacement` | `ContentPatcher` | `string? AddReplacement(MethodBase targetMethod, MethodInfo replacementMethod, object? patchInstance = null,` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 287 |
| `AddScriptFile` | `ModContentPackage` | `void AddScriptFile(string path)` | `YamaEngine/PluginSystem/ModSystem.cs` | 296 |
| `AddSearchPath` | `ModManager` | `void AddSearchPath(string path)` | `YamaEngine/PluginSystem/ModSystem.cs` | 500 |
| `AddSearchPath` | `PluginManager` | `void AddSearchPath(string path)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 967 |
| `AddSource` | `PluginMarket` | `void AddSource(MarketSource source)` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 341 |
| `AddSourceDirectory` | `ScriptHotReloader` | `void AddSourceDirectory(string directory)` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 447 |
| `AddTranspiler` | `ContentPatcher` | `string? AddTranspiler(MethodBase targetMethod, MethodInfo transpilerMethod, object? patchInstance = null,` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 279 |
| `AdditionalReferences` | `HotReloadOptions` | `List<string> AdditionalReferences` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 79 |
| `AllowedDomains` | `PluginPermission` | `List<string> AllowedDomains` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 286 |
| `AllowedPaths` | `PluginPermission` | `List<string> AllowedPaths` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 284 |
| `Any` | `VersionRange` | `static VersionRange Any()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 138 |
| `ApiCompatRange` | `ModInfo` | `VersionRange ApiCompatRange` | `YamaEngine/PluginSystem/ModSystem.cs` | 140 |
| `ApiCompatVersion` | `ModInfo` | `string ApiCompatVersion` | `YamaEngine/PluginSystem/ModSystem.cs` | 121 |
| `ApiCompatible` | `ModCompatibilityReport` | `bool ApiCompatible` | `YamaEngine/PluginSystem/ModSystem.cs` | 1125 |
| `ApiKey` | `MarketSource` | `string ApiKey` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 88 |
| `ApiVersion` | `ModManager` | `SemanticVersion ApiVersion` | `YamaEngine/PluginSystem/ModSystem.cs` | 475 |
| `AppliedTime` | `PatchDescriptor` | `DateTime AppliedTime` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 144 |
| `Arguments` | `PatchContext` | `object[] Arguments` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 64 |
| `ArgumentsModified` | `PatchContext` | `bool ArgumentsModified` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 79 |
| `Assembly` | `LoadedPlugin` | `Assembly? Assembly` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 908 |
| `AssemblyData` | `CompileResult` | `byte[]? AssemblyData` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 110 |
| `AssemblyName` | `CompileResult` | `string AssemblyName` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 114 |
| `AssetCount` | `Mod` | `int AssetCount` | `YamaEngine/PluginSystem/ModSystem.cs` | 343 |
| `AssetExists` | `AssetService` | `bool AssetExists(string path)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 216 |
| `AssetExists` | `PluginAssetProvider` | `bool AssetExists(string virtualPath)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 384 |
| `AssetFiles` | `ModContentPackage` | `List<string> AssetFiles` | `YamaEngine/PluginSystem/ModSystem.cs` | 289 |
| `AssetOverrides` | `ModContentPackage` | `List<string> AssetOverrides` | `YamaEngine/PluginSystem/ModSystem.cs` | 293 |
| `AssetOverrides` | `ModManifest` | `List<string> AssetOverrides` | `YamaEngine/PluginSystem/ModSystem.cs` | 180 |
| `AssetPath` | `AssetDependencyRecord` | `string AssetPath` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 129 |
| `AssetPath` | `AssetLoadedEvent` | `string? AssetPath` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 219 |
| `AssetPath` | `AssetReloadedEvent` | `string? AssetPath` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 233 |
| `AssetPath` | `AssetUnloadedEvent` | `string? AssetPath` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 227 |
| `AssetType` | `AssetLoadedEvent` | `string? AssetType` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 220 |
| `AssetType` | `PluginAssetEntry` | `PluginAssetType AssetType` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 73 |
| `AssetsDirectory` | `ModManifest` | `string AssetsDirectory` | `YamaEngine/PluginSystem/ModSystem.cs` | 171 |
| `AssetsPath` | `PluginDescriptor` | `string AssetsPath` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 402 |
| `Author` | `MarketPluginInfo` | `string Author` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 108 |
| `Author` | `MarketSearchRequest` | `string? Author` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 160 |
| `Author` | `ModInfo` | `string Author` | `YamaEngine/PluginSystem/ModSystem.cs` | 113 |
| `Author` | `PluginInfo` | `string Author` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 360 |
| `Author` | `PluginReview` | `string Author` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 235 |
| `AuthorId` | `PluginReview` | `string? AuthorId` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 236 |
| `AutoDiscoverOnStartup` | `PluginManager` | `bool AutoDiscoverOnStartup` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 944 |
| `AutoInstallDependencies` | `PluginMarket` | `bool AutoInstallDependencies` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 302 |
| `AutoReload` | `HotReloadOptions` | `bool AutoReload` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 67 |
| `AutoReload` | `PluginConfig` | `bool AutoReload` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 478 |
| `AutoSortLoadOrder` | `ModManager` | `bool AutoSortLoadOrder` | `YamaEngine/PluginSystem/ModSystem.cs` | 476 |
| `AutoUpdate` | `PluginMarket` | `bool AutoUpdate` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 303 |
| `BaseUrl` | `MarketSource` | `string BaseUrl` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 87 |
| `BlacklistMethod` | `PatchSecurityPolicy` | `void BlacklistMethod(string typeFullName, string methodName)` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 200 |
| `BlacklistPlugin` | `PatchSecurityPolicy` | `void BlacklistPlugin(string pluginId)` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 197 |
| `BlacklistedMethods` | `PatchSecurityPolicy` | `HashSet<string> BlacklistedMethods` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 170 |
| `BlacklistedPlugins` | `PatchSecurityPolicy` | `HashSet<string> BlacklistedPlugins` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 168 |
| `Build` | `SemanticVersion` | `string Build` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 42 |
| `BuiltInPluginsDirectory` | `PluginManager` | `string BuiltInPluginsDirectory` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 943 |
| `Button` | `MouseClickEvent` | `int Button` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 200 |
| `CacheDirectory` | `PluginMarket` | `string CacheDirectory` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 299 |
| `CacheExpiry` | `PluginMarket` | `TimeSpan CacheExpiry` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 301 |
| `CacheKey` | `MarketSearchResult` | `string? CacheKey` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 181 |
| `CachedTime` | `MarketCacheEntry` | `DateTime CachedTime` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 259 |
| `CalculateRating` | `PluginMarket` | `double CalculateRating(string pluginId)` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 930 |
| `CanAccessNetwork` | `PluginPermission` | `bool CanAccessNetwork(string? domain = null)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 321 |
| `CanAccessPath` | `PluginPermission` | `bool CanAccessPath(string path, bool write = false)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 306 |
| `CanPatch` | `PatchSecurityPolicy` | `bool CanPatch(string pluginId, MethodBase targetMethod)` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 173 |
| `CanSafelyRemovePlugin` | `PluginAssetProvider` | `bool CanSafelyRemovePlugin(string pluginId)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 804 |
| `Cancel` | `BeforeReloadEventArgs` | `bool Cancel` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 288 |
| `Cancel` | `PatchContext` | `void Cancel()` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 91 |
| `Cancel` | `PluginEvent` | `virtual void Cancel()` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 56 |
| `CancelDownload` | `PluginMarket` | `bool CancelDownload(string taskId)` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 774 |
| `CancelOriginal` | `PatchContext` | `bool CancelOriginal` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 73 |
| `CaptureExceptions` | `ContentPatcher` | `bool CaptureExceptions` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 246 |
| `CaptureExceptions` | `PluginEventBus` | `bool CaptureExceptions` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 337 |
| `Category` | `MarketPluginInfo` | `string Category` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 111 |
| `Category` | `MarketSearchRequest` | `string? Category` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 159 |
| `Category` | `ModInfo` | `string Category` | `YamaEngine/PluginSystem/ModSystem.cs` | 123 |
| `ChangeType` | `FileChangeInfo` | `WatcherChangeTypes ChangeType` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 136 |
| `ChangedFiles` | `AfterReloadEventArgs` | `List<string> ChangedFiles` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 294 |
| `ChangedFiles` | `BeforeReloadEventArgs` | `List<string> ChangedFiles` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 286 |
| `ChangedFiles` | `ReloadFailedEventArgs` | `List<string> ChangedFiles` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 304 |
| `ChangedFiles` | `ReloadSkippedEventArgs` | `List<string> ChangedFiles` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 312 |
| `Changelog` | `MarketPluginInfo` | `string Changelog` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 128 |
| `Changelog` | `PluginVersionHistory` | `string? Changelog` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 143 |
| `CheckAssetCompatibility` | `PluginAssetProvider` | `bool CheckAssetCompatibility(string virtualPath, VersionRange requiredRange)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 742 |
| `CheckCompatibility` | `ModManager` | `ModCompatibilityReport CheckCompatibility(ModInfo info)` | `YamaEngine/PluginSystem/ModSystem.cs` | 972 |
| `CheckDependencies` | `ModManager` | `List<string> CheckDependencies(ModInfo info)` | `YamaEngine/PluginSystem/ModSystem.cs` | 943 |
| `CheckForUpdates` | `ModManager` | `async Task<bool> CheckForUpdates(string modId)` | `YamaEngine/PluginSystem/ModSystem.cs` | 1053 |
| `CheckUpdatesAsync` | `PluginMarket` | `async Task<List<MarketPluginInfo>> CheckUpdatesAsync()` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 799 |
| `Checksum` | `DownloadTask` | `string? Checksum` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 207 |
| `Checksum` | `ModManifest` | `string Checksum` | `YamaEngine/PluginSystem/ModSystem.cs` | 183 |
| `Checksum` | `PluginAssetEntry` | `string Checksum` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 79 |
| `Cleanup` | `ScriptHotReloader` | `void Cleanup()` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 1083 |
| `Clear` | `ModContentPackage` | `void Clear()` | `YamaEngine/PluginSystem/ModSystem.cs` | 312 |
| `ClearAll` | `ContentPatcher` | `void ClearAll()` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 794 |
| `ClearAllCache` | `PluginMarket` | `void ClearAllCache()` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 1016 |
| `ClearCache` | `PluginAssetProvider` | `void ClearCache()` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 826 |
| `ClearCacheForPlugin` | `PluginAssetProvider` | `void ClearCacheForPlugin(string pluginId)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 834 |
| `ClearDetailCache` | `PluginMarket` | `void ClearDetailCache()` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 1009 |
| `ClearHistory` | `PluginEventBus` | `void ClearHistory()` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 691 |
| `ClearLevelFilter` | `PluginLogger` | `void ClearLevelFilter()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 693 |
| `ClearMappings` | `StateMigrator` | `void ClearMappings()` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 272 |
| `ClearSearchCache` | `PluginMarket` | `void ClearSearchCache()` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 1002 |
| `ClickCount` | `MouseClickEvent` | `int ClickCount` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 202 |
| `Column` | `CompileDiagnostic` | `int Column` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 95 |
| `CommandLine` | `EngineInitEvent` | `string? CommandLine` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 83 |
| `CompareTo` | `SemanticVersion` | `int CompareTo(SemanticVersion? other)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 88 |
| `Compile` | `ScriptHotReloader` | `CompileResult Compile(List<string> sourceFiles, string? assemblyName = null)` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 590 |
| `CompileResult` | `ReloadFailedEventArgs` | `CompileResult? CompileResult` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 306 |
| `CompileTime` | `CompileResult` | `TimeSpan CompileTime` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 113 |
| `CompileTimeoutMs` | `HotReloadOptions` | `int CompileTimeoutMs` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 76 |
| `CompleteTime` | `DownloadTask` | `DateTime? CompleteTime` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 205 |
| `CompletedDownloads` | `PluginMarket` | `int CompletedDownloads` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 317 |
| `ComputeChecksum` | `ModManifest` | `string ComputeChecksum()` | `YamaEngine/PluginSystem/ModSystem.cs` | 234 |
| `ComputeLoadOrder` | `ModManager` | `List<string> ComputeLoadOrder()` | `YamaEngine/PluginSystem/ModSystem.cs` | 772 |
| `Config` | `Mod` | `PluginConfig? Config` | `YamaEngine/PluginSystem/ModSystem.cs` | 333 |
| `Config` | `PluginBase` | `PluginConfig Config` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 755 |
| `Config` | `PluginContext` | `PluginConfig? Config` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 725 |
| `ConfigFile` | `ModManifest` | `string ConfigFile` | `YamaEngine/PluginSystem/ModSystem.cs` | 173 |
| `ConfigPath` | `PluginDescriptor` | `string ConfigPath` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 403 |
| `ConfigValues` | `ModContentPackage` | `Dictionary<string, object> ConfigValues` | `YamaEngine/PluginSystem/ModSystem.cs` | 291 |
| `ConflictType` | `ModConflict` | `ModConflictType ConflictType` | `YamaEngine/PluginSystem/ModSystem.cs` | 270 |
| `Conflicts` | `Mod` | `List<ModConflict> Conflicts` | `YamaEngine/PluginSystem/ModSystem.cs` | 339 |
| `Conflicts` | `PluginInfo` | `List<string> Conflicts` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 364 |
| `Content` | `Mod` | `ModContentPackage Content` | `YamaEngine/PluginSystem/ModSystem.cs` | 332 |
| `Content` | `PluginReview` | `string? Content` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 239 |
| `ContentTypes` | `ModInfo` | `ModContentType ContentTypes` | `YamaEngine/PluginSystem/ModSystem.cs` | 124 |
| `Context` | `LoadedPlugin` | `PluginContext? Context` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 905 |
| `Context` | `PluginBase` | `PluginContext? Context` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 754 |
| `Converter` | `FieldMapping` | `Func<object, object>? Converter` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 154 |
| `CreatedDate` | `MarketPluginInfo` | `DateTime CreatedDate` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 121 |
| `CreatedDate` | `ModInfo` | `DateTime CreatedDate` | `YamaEngine/PluginSystem/ModSystem.cs` | 127 |
| `CreatedDate` | `PluginReview` | `DateTime CreatedDate` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 240 |
| `Data` | `CustomEvent` | `Dictionary<string, object?> Data` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 246 |
| `Data` | `MarketCacheEntry` | `T Data` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 258 |
| `DebounceMs` | `HotReloadOptions` | `int DebounceMs` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 68 |
| `Debug` | `PluginLogger` | `void Debug(string msg)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 648 |
| `DefaultConfig` | `ModManifest` | `Dictionary<string, object> DefaultConfig` | `YamaEngine/PluginSystem/ModSystem.cs` | 179 |
| `DefaultConfig` | `PluginDescriptor` | `Dictionary<string, object> DefaultConfig` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 404 |
| `DeltaTime` | `KeyPressEvent` | `float DeltaTime` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 194 |
| `DeltaTime` | `PostRenderEvent` | `float DeltaTime` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 169 |
| `DeltaTime` | `PreRenderEvent` | `float DeltaTime` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 161 |
| `DeltaTime` | `RenderDebugEvent` | `float DeltaTime` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 182 |
| `DeltaTime` | `RenderUIEvent` | `float DeltaTime` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 176 |
| `DeniedPaths` | `PluginPermission` | `List<string> DeniedPaths` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 285 |
| `Dependencies` | `MarketPluginInfo` | `List<string> Dependencies` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 126 |
| `Dependencies` | `ModInfo` | `List<ModDependency> Dependencies` | `YamaEngine/PluginSystem/ModSystem.cs` | 117 |
| `Dependencies` | `PatchDescriptor` | `List<string> Dependencies` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 146 |
| `Dependencies` | `PluginInfo` | `List<PluginDependency> Dependencies` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 363 |
| `DependentPluginId` | `AssetDependencyRecord` | `string DependentPluginId` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 130 |
| `Description` | `MarketPluginInfo` | `string Description` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 109 |
| `Description` | `ModConflict` | `string Description` | `YamaEngine/PluginSystem/ModSystem.cs` | 274 |
| `Description` | `ModInfo` | `string Description` | `YamaEngine/PluginSystem/ModSystem.cs` | 114 |
| `Description` | `PluginInfo` | `string Description` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 359 |
| `Descriptor` | `LoadedPlugin` | `PluginDescriptor Descriptor` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 903 |
| `Descriptor` | `PluginBase` | `PluginDescriptor? Descriptor` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 752 |
| `Descriptor` | `PluginContext` | `PluginDescriptor Descriptor` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 724 |
| `DetectCircularDependencies` | `PluginServiceRegistry` | `List<List<Type>> DetectCircularDependencies()` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 740 |
| `DetectConflicts` | `ModManager` | `List<ModConflict> DetectConflicts(ModManifest manifest)` | `YamaEngine/PluginSystem/ModSystem.cs` | 840 |
| `DetectConflicts` | `PluginManager` | `List<string> DetectConflicts(List<PluginDescriptor> descriptors)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1109 |
| `Diagnostics` | `CompileResult` | `List<CompileDiagnostic> Diagnostics` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 112 |
| `DisableMod` | `ModManager` | `bool DisableMod(string modId)` | `YamaEngine/PluginSystem/ModSystem.cs` | 747 |
| `DisablePatch` | `ContentPatcher` | `bool DisablePatch(string patchId)` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 425 |
| `DisablePlugin` | `PluginManager` | `bool DisablePlugin(string pluginId)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1370 |
| `DiscoverMods` | `ModManager` | `List<ModManifest> DiscoverMods()` | `YamaEngine/PluginSystem/ModSystem.cs` | 507 |
| `DiscoverPlugins` | `PluginManager` | `List<PluginDescriptor> DiscoverPlugins()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 974 |
| `DiscoveredCount` | `PluginManager` | `int DiscoveredCount` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1433 |
| `DisplayName` | `ModDependency` | `string DisplayName` | `YamaEngine/PluginSystem/ModSystem.cs` | 92 |
| `DisplayName` | `PluginDependency` | `string DisplayName` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 339 |
| `Dispose` | `PluginLogger` | `void Dispose()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 695 |
| `DownloadAsync` | `PluginMarket` | `async Task<DownloadTask?> DownloadAsync(string pluginId, string? downloadUrl = null, long expectedSize = 0, string? checksum = null)` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 607 |
| `DownloadCount` | `MarketPluginInfo` | `long DownloadCount` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 118 |
| `DownloadCount` | `PluginVersionHistory` | `long DownloadCount` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 144 |
| `DownloadDirectory` | `ModManager` | `string DownloadDirectory` | `YamaEngine/PluginSystem/ModSystem.cs` | 471 |
| `DownloadDirectory` | `PluginMarket` | `string DownloadDirectory` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 298 |
| `DownloadSize` | `MarketPluginInfo` | `long DownloadSize` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 117 |
| `DownloadUrl` | `DownloadTask` | `string? DownloadUrl` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 199 |
| `DownloadUrl` | `MarketPluginInfo` | `string DownloadUrl` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 116 |
| `DownloadUrl` | `PluginVersionHistory` | `string? DownloadUrl` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 145 |
| `DownloadedBytes` | `DownloadTask` | `long DownloadedBytes` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 202 |
| `Duration` | `GameEndEvent` | `TimeSpan Duration` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 120 |
| `EditedDate` | `PluginReview` | `DateTime? EditedDate` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 241 |
| `EnableBlacklist` | `PatchSecurityPolicy` | `bool EnableBlacklist` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 166 |
| `EnableCache` | `PluginAssetProvider` | `bool EnableCache` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 186 |
| `EnableCache` | `PluginMarket` | `bool EnableCache` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 300 |
| `EnableHistory` | `PluginEventBus` | `bool EnableHistory` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 335 |
| `EnableMethodInjection` | `PluginServiceRegistry` | `bool EnableMethodInjection` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 254 |
| `EnableMod` | `ModManager` | `bool EnableMod(string modId)` | `YamaEngine/PluginSystem/ModSystem.cs` | 700 |
| `EnablePatch` | `ContentPatcher` | `bool EnablePatch(string patchId)` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 419 |
| `EnablePlugin` | `PluginManager` | `bool EnablePlugin(string pluginId)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1348 |
| `EnablePluginSandbox` | `PluginManager` | `bool EnablePluginSandbox` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 945 |
| `EnableProfiling` | `ContentPatcher` | `bool EnableProfiling` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 245 |
| `EnableProfiling` | `PluginEventBus` | `bool EnableProfiling` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 336 |
| `EnablePropertyInjection` | `PluginServiceRegistry` | `bool EnablePropertyInjection` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 253 |
| `EnableStateMigration` | `HotReloadOptions` | `bool EnableStateMigration` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 74 |
| `EnableWhitelist` | `PatchSecurityPolicy` | `bool EnableWhitelist` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 165 |
| `EndPosition` | `CompileDiagnostic` | `int EndPosition` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 97 |
| `EngineCompatRange` | `ModInfo` | `VersionRange EngineCompatRange` | `YamaEngine/PluginSystem/ModSystem.cs` | 134 |
| `EngineCompatRange` | `PluginInfo` | `VersionRange EngineCompatRange` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 375 |
| `EngineCompatVersion` | `MarketPluginInfo` | `string EngineCompatVersion` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 130 |
| `EngineCompatVersion` | `MarketSearchRequest` | `string? EngineCompatVersion` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 165 |
| `EngineCompatVersion` | `ModInfo` | `string EngineCompatVersion` | `YamaEngine/PluginSystem/ModSystem.cs` | 119 |
| `EngineCompatVersion` | `PluginInfo` | `string EngineCompatVersion` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 367 |
| `EngineCompatible` | `ModCompatibilityReport` | `bool EngineCompatible` | `YamaEngine/PluginSystem/ModSystem.cs` | 1123 |
| `EngineVersion` | `EngineInitEvent` | `SemanticVersion? EngineVersion` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 82 |
| `EngineVersion` | `ModManager` | `SemanticVersion EngineVersion` | `YamaEngine/PluginSystem/ModSystem.cs` | 473 |
| `EngineVersion` | `PluginManager` | `SemanticVersion EngineVersion` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 934 |
| `Entries` | `AssetMountPoint` | `List<PluginAssetEntry> Entries` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 102 |
| `Entry` | `AssetSearchResult` | `PluginAssetEntry Entry` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 146 |
| `EntryClass` | `PluginDescriptor` | `string EntryClass` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 401 |
| `EntryDll` | `PluginDescriptor` | `string EntryDll` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 400 |
| `Equals` | `SemanticVersion` | `bool Equals(SemanticVersion? other)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 100 |
| `Equals` | `SemanticVersion` | `override bool Equals(object? obj)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 104 |
| `Error` | `PluginLogger` | `void Error(string msg)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 652 |
| `Error` | `PluginLogger` | `void Error(string msg, Exception ex)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 653 |
| `ErrorCount` | `CompileResult` | `int ErrorCount` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 119 |
| `ErrorMessage` | `AfterReloadEventArgs` | `string? ErrorMessage` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 298 |
| `ErrorMessage` | `DownloadTask` | `string? ErrorMessage` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 206 |
| `ErrorMessage` | `ReloadFailedEventArgs` | `string? ErrorMessage` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 305 |
| `Errors` | `CompileResult` | `IEnumerable<CompileDiagnostic> Errors` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 117 |
| `EstimatedTimeRemaining` | `DownloadTask` | `TimeSpan? EstimatedTimeRemaining` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 217 |
| `EventBus` | `PluginManager` | `PluginEventBus? EventBus` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 937 |
| `EventName` | `CustomEvent` | `new string? EventName` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 245 |
| `EventName` | `EventHistoryEntry` | `string? EventName` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 296 |
| `EventName` | `PluginEvent` | `virtual string EventName` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 62 |
| `Exception` | `PatchContext` | `Exception? Exception` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 85 |
| `Exception` | `PatchInvokeResult` | `Exception? Exception` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 213 |
| `Exceptions` | `EventHistoryEntry` | `List<Exception> Exceptions` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 303 |
| `Exists` | `PluginAssetEntry` | `bool Exists` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 82 |
| `Expiry` | `MarketCacheEntry` | `TimeSpan Expiry` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 260 |
| `Extension` | `PluginAssetEntry` | `string Extension` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 85 |
| `Factory` | `ServiceDescriptor` | `Func<IServiceProvider, object>? Factory` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 68 |
| `FailedDownloads` | `PluginMarket` | `int FailedDownloads` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 318 |
| `FailedReloads` | `ScriptHotReloader` | `int FailedReloads` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 361 |
| `Fatal` | `PluginLogger` | `void Fatal(string msg)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 654 |
| `Fatal` | `PluginLogger` | `void Fatal(string msg, Exception ex)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 655 |
| `FilePath` | `CompileDiagnostic` | `string FilePath` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 93 |
| `FilePath` | `FileChangeInfo` | `string FilePath` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 135 |
| `FileSize` | `PluginAssetEntry` | `long FileSize` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 77 |
| `Filter` | `EventHandlerRegistration` | `Func<PluginEvent, bool>? Filter` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 281 |
| `FrameTime` | `PostRenderEvent` | `float FrameTime` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 170 |
| `FromPath` | `AssetRedirect` | `string FromPath` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 114 |
| `FullAssetsPath` | `ModManifest` | `string FullAssetsPath` | `YamaEngine/PluginSystem/ModSystem.cs` | 186 |
| `FullAssetsPath` | `PluginDescriptor` | `string FullAssetsPath` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 416 |
| `FullConfigPath` | `ModManifest` | `string FullConfigPath` | `YamaEngine/PluginSystem/ModSystem.cs` | 192 |
| `FullConfigPath` | `PluginDescriptor` | `string FullConfigPath` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 421 |
| `FullDllPath` | `PluginDescriptor` | `string FullDllPath` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 411 |
| `FullLocalizationPath` | `ModManifest` | `string FullLocalizationPath` | `YamaEngine/PluginSystem/ModSystem.cs` | 195 |
| `FullScriptsPath` | `ModManifest` | `string FullScriptsPath` | `YamaEngine/PluginSystem/ModSystem.cs` | 189 |
| `GameCompatRange` | `ModInfo` | `VersionRange GameCompatRange` | `YamaEngine/PluginSystem/ModSystem.cs` | 137 |
| `GameCompatVersion` | `ModInfo` | `string GameCompatVersion` | `YamaEngine/PluginSystem/ModSystem.cs` | 120 |
| `GameCompatible` | `ModCompatibilityReport` | `bool GameCompatible` | `YamaEngine/PluginSystem/ModSystem.cs` | 1124 |
| `GameMode` | `GameStartEvent` | `string? GameMode` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 112 |
| `GameVersion` | `ModManager` | `SemanticVersion GameVersion` | `YamaEngine/PluginSystem/ModSystem.cs` | 474 |
| `GetAccumulatedTime` | `PluginBase` | `TimeSpan GetAccumulatedTime()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 800 |
| `GetActiveDownloads` | `PluginMarket` | `IEnumerable<DownloadTask> GetActiveDownloads()` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 791 |
| `GetActiveMods` | `ModManager` | `IEnumerable<Mod> GetActiveMods()` | `YamaEngine/PluginSystem/ModSystem.cs` | 1077 |
| `GetAllAssets` | `PluginAssetProvider` | `List<PluginAssetEntry> GetAllAssets()` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 684 |
| `GetAllDiscoveredMods` | `ModManager` | `IEnumerable<ModManifest> GetAllDiscoveredMods()` | `YamaEngine/PluginSystem/ModSystem.cs` | 1081 |
| `GetAllDownloads` | `PluginMarket` | `IEnumerable<DownloadTask> GetAllDownloads()` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 788 |
| `GetAllPatches` | `ContentPatcher` | `List<PatchDescriptor> GetAllPatches()` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 707 |
| `GetAssetProvider` | `PluginAssetProvider` | `string? GetAssetProvider(string virtualPath)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 401 |
| `GetAssetVersion` | `PluginAssetProvider` | `SemanticVersion? GetAssetVersion(string virtualPath)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 735 |
| `GetAssetVersions` | `PluginAssetProvider` | `List<PluginAssetEntry> GetAssetVersions(string virtualPath)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 390 |
| `GetAssetsByPlugin` | `PluginAssetProvider` | `List<PluginAssetEntry> GetAssetsByPlugin(string pluginId)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 669 |
| `GetAssetsByTag` | `PluginAssetProvider` | `List<PluginAssetEntry> GetAssetsByTag(string tag)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 651 |
| `GetAssetsByType` | `PluginAssetProvider` | `List<PluginAssetEntry> GetAssetsByType(PluginAssetType type)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 633 |
| `GetDependencies` | `PluginAssetProvider` | `List<AssetDependencyRecord> GetDependencies(string pluginId)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 796 |
| `GetDependents` | `PluginAssetProvider` | `List<string> GetDependents(string pluginId)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 786 |
| `GetDescriptors` | `PluginServiceRegistry` | `List<ServiceDescriptor> GetDescriptors(Type serviceType)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 709 |
| `GetDiscoveredMods` | `ModManager` | `IReadOnlyDictionary<string, ModManifest> GetDiscoveredMods()` | `YamaEngine/PluginSystem/ModSystem.cs` | 546 |
| `GetDiscoveredPlugins` | `PluginManager` | `IReadOnlyDictionary<string, PluginDescriptor> GetDiscoveredPlugins()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1027 |
| `GetEnabledSources` | `PluginMarket` | `List<MarketSource> GetEnabledSources()` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 378 |
| `GetEventStats` | `PluginEventBus` | `Dictionary<string, (int Count, TimeSpan TotalTime)> GetEventStats()` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 659 |
| `GetFormattedDiagnostics` | `CompileResult` | `string GetFormattedDiagnostics()` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 122 |
| `GetHandlerStats` | `PluginEventBus` | `Dictionary<string, (long InvokeCount, TimeSpan TotalTime, Exception? LastException)> GetHandlerStats()` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 673 |
| `GetHashCode` | `SemanticVersion` | `override int GetHashCode()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 105 |
| `GetHistory` | `PluginEventBus` | `IReadOnlyList<EventHistoryEntry> GetHistory(int count = 100)` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 653 |
| `GetImageAsync` | `PluginMarket` | `async Task<byte[]?> GetImageAsync(string imageUrl)` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 1025 |
| `GetInitializationOrder` | `PluginServiceRegistry` | `List<Type> GetInitializationOrder()` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 780 |
| `GetKeys` | `PluginConfig` | `IEnumerable<string> GetKeys()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 514 |
| `GetLoadOrder` | `ModManager` | `IReadOnlyList<string> GetLoadOrder()` | `YamaEngine/PluginSystem/ModSystem.cs` | 816 |
| `GetLoadedAssembly` | `ScriptHotReloader` | `Assembly? GetLoadedAssembly(string name)` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 1064 |
| `GetLoadedPlugins` | `PluginManager` | `IEnumerable<IPlugin> GetLoadedPlugins()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1415 |
| `GetMod` | `ModManager` | `Mod GetMod(string modId)` | `YamaEngine/PluginSystem/ModSystem.cs` | 1073 |
| `GetOverrideChain` | `PluginAssetProvider` | `List<PluginAssetEntry> GetOverrideChain(string virtualPath)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 415 |
| `GetOverrideRecords` | `PluginServiceRegistry` | `IReadOnlyList<ServiceOverrideRecord> GetOverrideRecords()` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 813 |
| `GetPatchCount` | `ContentPatcher` | `int GetPatchCount(MethodBase targetMethod)` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 723 |
| `GetPatchStats` | `ContentPatcher` | `Dictionary<string, (long InvokeCount, TimeSpan TotalTime, Exception? LastException)> GetPatchStats()` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 748 |
| `GetPatches` | `ContentPatcher` | `List<PatchDescriptor> GetPatches(MethodBase targetMethod)` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 691 |
| `GetPatchesByPlugin` | `ContentPatcher` | `List<PatchDescriptor> GetPatchesByPlugin(string pluginId)` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 698 |
| `GetPlugin` | `PluginManager` | `IPlugin? GetPlugin(string pluginId)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1409 |
| `GetPluginDetailsAsync` | `PluginMarket` | `async Task<MarketPluginInfo?> GetPluginDetailsAsync(string pluginId)` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 552 |
| `GetPluginHandlerCount` | `PluginEventBus` | `int GetPluginHandlerCount(string pluginId)` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 713 |
| `GetPluginState` | `PluginManager` | `PluginState GetPluginState(string pluginId)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1419 |
| `GetRegisteredEventTypes` | `PluginEventBus` | `List<Type> GetRegisteredEventTypes()` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 701 |
| `GetRegisteredServiceTypes` | `PluginServiceRegistry` | `List<Type> GetRegisteredServiceTypes()` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 703 |
| `GetReviews` | `PluginMarket` | `List<PluginReview> GetReviews(string pluginId)` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 860 |
| `GetService` | `PluginContext` | `object? GetService(Type serviceType)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 733 |
| `GetService` | `PluginManager` | `object? GetService(Type serviceType)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1446 |
| `GetService` | `PluginServiceRegistry` | `object? GetService(Type serviceType)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 434 |
| `GetServiceProvider` | `PluginServiceRegistry` | `string? GetServiceProvider(Type serviceType)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 816 |
| `GetSourceDirectories` | `ScriptHotReloader` | `IReadOnlyList<string> GetSourceDirectories()` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 1068 |
| `GetSources` | `PluginMarket` | `IReadOnlyList<MarketSource> GetSources()` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 372 |
| `GetStats` | `ContentPatcher` | `string GetStats()` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 740 |
| `GetStats` | `PluginAssetProvider` | `string GetStats()` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 876 |
| `GetStats` | `PluginMarket` | `string GetStats()` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 1063 |
| `GetStats` | `ScriptHotReloader` | `string GetStats()` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 1071 |
| `GetUpdateCount` | `PluginBase` | `int GetUpdateCount()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 801 |
| `Grant` | `PluginPermission` | `bool Grant(PluginPermissionFlags flag)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 298 |
| `Granted` | `PluginPermission` | `PluginPermissionFlags Granted` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 282 |
| `Handler` | `EventHandlerRegistration` | `Delegate Handler` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 278 |
| `HandlerCount` | `EventHistoryEntry` | `int HandlerCount` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 300 |
| `HandlerPluginIds` | `EventHistoryEntry` | `List<string> HandlerPluginIds` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 302 |
| `Has` | `PluginConfig` | `bool Has(string key)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 510 |
| `HasMore` | `MarketSearchResult` | `bool HasMore` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 183 |
| `HasPatches` | `ContentPatcher` | `bool HasPatches(MethodBase targetMethod)` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 716 |
| `HasPermission` | `PluginPermission` | `bool HasPermission(PluginPermissionFlags flag)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 288 |
| `HelpfulCount` | `PluginReview` | `int HelpfulCount` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 242 |
| `Homepage` | `MarketPluginInfo` | `string Homepage` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 124 |
| `Homepage` | `ModInfo` | `string Homepage` | `YamaEngine/PluginSystem/ModSystem.cs` | 116 |
| `IconPath` | `ModInfo` | `string IconPath` | `YamaEngine/PluginSystem/ModSystem.cs` | 115 |
| `IconUrl` | `MarketPluginInfo` | `string IconUrl` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 115 |
| `Id` | `CompileDiagnostic` | `string Id` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 91 |
| `IgnoreGeneratedFiles` | `HotReloadOptions` | `bool IgnoreGeneratedFiles` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 70 |
| `IgnoreTempFiles` | `HotReloadOptions` | `bool IgnoreTempFiles` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 69 |
| `IgnoredDirectories` | `HotReloadOptions` | `List<string> IgnoredDirectories` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 72 |
| `ImplementationType` | `ServiceDescriptor` | `Type? ImplementationType` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 66 |
| `Incompatibilities` | `ModInfo` | `List<string> Incompatibilities` | `YamaEngine/PluginSystem/ModSystem.cs` | 118 |
| `IncompatibleMods` | `ModCompatibilityReport` | `List<string> IncompatibleMods` | `YamaEngine/PluginSystem/ModSystem.cs` | 1127 |
| `IncrementalCompile` | `ScriptHotReloader` | `CompileResult IncrementalCompile(List<string> changedFiles, string? assemblyName = null)` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 717 |
| `Info` | `Mod` | `ModInfo? Info` | `YamaEngine/PluginSystem/ModSystem.cs` | 330 |
| `Info` | `ModManifest` | `ModInfo Info` | `YamaEngine/PluginSystem/ModSystem.cs` | 169 |
| `Info` | `PluginBase` | `abstract PluginInfo Info` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 750 |
| `Info` | `PluginDescriptor` | `PluginInfo Info` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 398 |
| `Info` | `PluginLogger` | `void Info(string msg)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 649 |
| `Initialize` | `AssetService` | `void Initialize()` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 211 |
| `Initialize` | `ConfigService` | `void Initialize()` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 168 |
| `Initialize` | `EventService` | `void Initialize()` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 196 |
| `Initialize` | `LogService` | `void Initialize()` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 152 |
| `InstallDate` | `Mod` | `DateTime InstallDate` | `YamaEngine/PluginSystem/ModSystem.cs` | 336 |
| `InstallFromArchive` | `ModManager` | `bool InstallFromArchive(string archivePath, bool overwrite = false)` | `YamaEngine/PluginSystem/ModSystem.cs` | 553 |
| `InstallFromDirectory` | `ModManager` | `bool InstallFromDirectory(string sourceDir, bool overwrite = false)` | `YamaEngine/PluginSystem/ModSystem.cs` | 628 |
| `InstalledCount` | `ModManager` | `int InstalledCount` | `YamaEngine/PluginSystem/ModSystem.cs` | 1092 |
| `Instance` | `ContentPatcher` | `static ContentPatcher Instance` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 227 |
| `Instance` | `LoadedPlugin` | `IPlugin? Instance` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 904 |
| `Instance` | `ModManager` | `static ModManager Instance` | `YamaEngine/PluginSystem/ModSystem.cs` | 460 |
| `Instance` | `PatchContext` | `object? Instance` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 70 |
| `Instance` | `PluginAssetProvider` | `static PluginAssetProvider Instance` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 162 |
| `Instance` | `PluginEventBus` | `static PluginEventBus Instance` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 315 |
| `Instance` | `PluginManager` | `static PluginManager Instance` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 925 |
| `Instance` | `PluginMarket` | `static PluginMarket Instance` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 274 |
| `Instance` | `PluginServiceRegistry` | `static PluginServiceRegistry Instance` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 228 |
| `Instance` | `ScriptHotReloader` | `static ScriptHotReloader Instance` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 325 |
| `Instance` | `ServiceDescriptor` | `object? Instance` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 67 |
| `InvokeCount` | `EventHandlerRegistration` | `long InvokeCount` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 284 |
| `InvokeCount` | `PatchDescriptor` | `long InvokeCount` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 149 |
| `InvokeWithPatches` | `ContentPatcher` | `PatchInvokeResult InvokeWithPatches(MethodBase targetMethod, object? instance, object[]? arguments,` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 452 |
| `IsActive` | `ModManager` | `bool IsActive(string modId)` | `YamaEngine/PluginSystem/ModSystem.cs` | 1087 |
| `IsActive` | `PluginManager` | `bool IsActive(string pluginId)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1428 |
| `IsApplied` | `PatchDescriptor` | `bool IsApplied` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 143 |
| `IsAssetOverridden` | `PluginAssetProvider` | `bool IsAssetOverridden(string virtualPath)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 408 |
| `IsAsync` | `EventHandlerRegistration` | `bool IsAsync` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 282 |
| `IsAsyncProcessing` | `PluginEventBus` | `bool IsAsyncProcessing` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 338 |
| `IsBuiltIn` | `PluginDescriptor` | `bool IsBuiltIn` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 405 |
| `IsCancelled` | `PluginEvent` | `bool IsCancelled` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 53 |
| `IsCollectible` | `PluginDescriptor` | `bool IsCollectible` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 407 |
| `IsCollectible` | `PluginLoadContext` | `bool IsCollectible` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 816 |
| `IsCompatible` | `ModCompatibilityReport` | `bool IsCompatible` | `YamaEngine/PluginSystem/ModSystem.cs` | 1122 |
| `IsCompatibleWithApi` | `ModInfo` | `bool IsCompatibleWithApi(SemanticVersion apiVersion)` | `YamaEngine/PluginSystem/ModSystem.cs` | 148 |
| `IsCompatibleWithEngine` | `ModInfo` | `bool IsCompatibleWithEngine(SemanticVersion engineVersion)` | `YamaEngine/PluginSystem/ModSystem.cs` | 142 |
| `IsCompatibleWithEngine` | `PluginInfo` | `bool IsCompatibleWithEngine(SemanticVersion engineVersion)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 377 |
| `IsCompatibleWithGame` | `ModInfo` | `bool IsCompatibleWithGame(SemanticVersion gameVersion)` | `YamaEngine/PluginSystem/ModSystem.cs` | 145 |
| `IsEnabled` | `MarketSource` | `bool IsEnabled` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 89 |
| `IsEnabled` | `Mod` | `bool IsEnabled` | `YamaEngine/PluginSystem/ModSystem.cs` | 340 |
| `IsEnabled` | `ModManifest` | `bool IsEnabled` | `YamaEngine/PluginSystem/ModSystem.cs` | 178 |
| `IsEnabled` | `PatchDescriptor` | `bool IsEnabled` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 142 |
| `IsEnabled` | `PluginDescriptor` | `bool IsEnabled` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 406 |
| `IsError` | `CompileDiagnostic` | `bool IsError` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 99 |
| `IsExpired` | `MarketCacheEntry` | `bool IsExpired` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 262 |
| `IsInitialized` | `ServiceDescriptor` | `bool IsInitialized` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 72 |
| `IsInstalled` | `ModManager` | `bool IsInstalled(string modId)` | `YamaEngine/PluginSystem/ModSystem.cs` | 1084 |
| `IsLoaded` | `PluginManager` | `bool IsLoaded(string pluginId)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1425 |
| `IsPreRelease` | `SemanticVersion` | `bool IsPreRelease` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 44 |
| `IsReadOnly` | `AssetMountPoint` | `bool IsReadOnly` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 101 |
| `IsRegistered` | `PluginServiceRegistry` | `bool IsRegistered(Type serviceType)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 715 |
| `IsRepeat` | `KeyPressEvent` | `bool IsRepeat` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 193 |
| `IsRequired` | `ModDependency` | `bool IsRequired` | `YamaEngine/PluginSystem/ModSystem.cs` | 91 |
| `IsRequired` | `PluginDependency` | `bool IsRequired` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 338 |
| `IsWarning` | `CompileDiagnostic` | `bool IsWarning` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 100 |
| `KeyCode` | `KeyPressEvent` | `int KeyCode` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 192 |
| `LastException` | `EventHandlerRegistration` | `Exception? LastException` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 286 |
| `LastException` | `PatchDescriptor` | `Exception? LastException` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 151 |
| `LastLoadTime` | `Mod` | `DateTime LastLoadTime` | `YamaEngine/PluginSystem/ModSystem.cs` | 337 |
| `LastModified` | `PluginAssetEntry` | `DateTime LastModified` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 78 |
| `LastReloadTime` | `ScriptHotReloader` | `DateTime? LastReloadTime` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 365 |
| `Level` | `PluginLogger` | `PluginLogLevel Level` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 612 |
| `License` | `MarketPluginInfo` | `string License` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 123 |
| `License` | `ModInfo` | `string License` | `YamaEngine/PluginSystem/ModSystem.cs` | 126 |
| `License` | `PluginInfo` | `string License` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 362 |
| `Lifetime` | `ServiceDescriptor` | `ServiceLifetime Lifetime` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 69 |
| `Line` | `CompileDiagnostic` | `int Line` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 94 |
| `Load` | `PluginConfig` | `void Load()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 516 |
| `Load` | `PluginLoadContext` | `override Assembly Load(AssemblyName assemblyName)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 838 |
| `LoadAll` | `PluginManager` | `void LoadAll(PluginLoadPhase phase = PluginLoadPhase.PostEngine)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1130 |
| `LoadAsset` | `AssetService` | `byte[] LoadAsset(string path)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 214 |
| `LoadAssetBytes` | `PluginAssetProvider` | `byte[]? LoadAssetBytes(string virtualPath)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 336 |
| `LoadAssetStream` | `PluginAssetProvider` | `Stream? LoadAssetStream(string virtualPath)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 376 |
| `LoadAssetText` | `AssetService` | `string LoadAssetText(string path)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 215 |
| `LoadAssetText` | `PluginAssetProvider` | `string? LoadAssetText(string virtualPath)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 357 |
| `LoadContent` | `Mod` | `void LoadContent()` | `YamaEngine/PluginSystem/ModSystem.cs` | 356 |
| `LoadContext` | `LoadedPlugin` | `PluginLoadContext? LoadContext` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 906 |
| `LoadContext` | `PluginContext` | `PluginLoadContext? LoadContext` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 728 |
| `LoadErrors` | `LoadedPlugin` | `List<string> LoadErrors` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 910 |
| `LoadErrors` | `Mod` | `List<string> LoadErrors` | `YamaEngine/PluginSystem/ModSystem.cs` | 338 |
| `LoadFromFile` | `ModManifest` | `static ModManifest LoadFromFile(string path)` | `YamaEngine/PluginSystem/ModSystem.cs` | 198 |
| `LoadFromFile` | `PluginDescriptor` | `static PluginDescriptor LoadFromFile(string path)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 426 |
| `LoadOrder` | `ModManifest` | `int LoadOrder` | `YamaEngine/PluginSystem/ModSystem.cs` | 176 |
| `LoadPhase` | `PluginInfo` | `PluginLoadPhase LoadPhase` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 368 |
| `LoadPlugin` | `PluginManager` | `bool LoadPlugin(PluginDescriptor descriptor)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1147 |
| `LoadPluginAssembly` | `PluginLoadContext` | `Assembly LoadPluginAssembly(string assemblyPath)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 873 |
| `LoadPriority` | `PluginInfo` | `int LoadPriority` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 366 |
| `LoadTime` | `LoadedPlugin` | `DateTime LoadTime` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 909 |
| `LoadUnmanagedDll` | `PluginLoadContext` | `override IntPtr LoadUnmanagedDll(string unmanagedDllName)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 865 |
| `LoadedAssemblies` | `PluginLoadContext` | `List<Assembly> LoadedAssemblies` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 817 |
| `LoadedCount` | `PluginManager` | `int LoadedCount` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1432 |
| `LocalPath` | `DownloadTask` | `string LocalPath` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 200 |
| `LocalPath` | `MarketSource` | `string LocalPath` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 94 |
| `LocalizationDirectory` | `ModManifest` | `string LocalizationDirectory` | `YamaEngine/PluginSystem/ModSystem.cs` | 174 |
| `LocalizationStrings` | `ModContentPackage` | `Dictionary<string, Dictionary<string, string>> LocalizationStrings` | `YamaEngine/PluginSystem/ModSystem.cs` | 292 |
| `Log` | `LogService` | `void Log(PluginLogLevel level, string message, string? pluginId = null)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 155 |
| `LogDirectory` | `PluginLogger` | `string LogDirectory` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 613 |
| `LogError` | `PluginBase` | `void LogError(string msg)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 797 |
| `LogError` | `PluginBase` | `void LogError(string msg, Exception ex)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 798 |
| `LogInfo` | `PluginBase` | `void LogInfo(string msg)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 795 |
| `LogToConsole` | `PluginLogger` | `bool LogToConsole` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 615 |
| `LogToFile` | `PluginLogger` | `bool LogToFile` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 614 |
| `LogWarning` | `PluginBase` | `void LogWarning(string msg)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 796 |
| `Logger` | `Mod` | `PluginLogger? Logger` | `YamaEngine/PluginSystem/ModSystem.cs` | 334 |
| `Logger` | `PluginBase` | `PluginLogger Logger` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 756 |
| `Logger` | `PluginContext` | `PluginLogger? Logger` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 726 |
| `Major` | `SemanticVersion` | `int Major` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 38 |
| `Manager` | `PluginContext` | `PluginManager? Manager` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 729 |
| `Manifest` | `Mod` | `ModManifest? Manifest` | `YamaEngine/PluginSystem/ModSystem.cs` | 329 |
| `MapName` | `GameStartEvent` | `string? MapName` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 113 |
| `MatchAny` | `VersionRange` | `bool MatchAny` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 131 |
| `MatchReason` | `AssetSearchResult` | `string MatchReason` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 148 |
| `MatchScore` | `AssetSearchResult` | `int MatchScore` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 147 |
| `Matches` | `VersionRange` | `bool Matches(SemanticVersion version)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 188 |
| `MatchesVersion` | `ModDependency` | `bool MatchesVersion(SemanticVersion version)` | `YamaEngine/PluginSystem/ModSystem.cs` | 97 |
| `MatchesVersion` | `PluginDependency` | `bool MatchesVersion(SemanticVersion version)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 344 |
| `Max` | `VersionRange` | `SemanticVersion? Max` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 128 |
| `MaxCacheSize` | `PluginAssetProvider` | `int MaxCacheSize` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 187 |
| `MaxConcurrentDownloads` | `PluginMarket` | `int MaxConcurrentDownloads` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 304 |
| `MaxHistorySize` | `PluginEventBus` | `int MaxHistorySize` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 324 |
| `MaxInclusive` | `VersionRange` | `bool MaxInclusive` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 130 |
| `MaxPatchesPerMethod` | `ContentPatcher` | `int MaxPatchesPerMethod` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 247 |
| `MergeAssets` | `PluginAssetProvider` | `string? MergeAssets(string virtualPathPattern, AssetMergeMode mode = AssetMergeMode.DeepMerge)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 425 |
| `MergeConfig` | `ModContentPackage` | `void MergeConfig(Dictionary<string, object> config)` | `YamaEngine/PluginSystem/ModSystem.cs` | 298 |
| `MergeLocalization` | `ModContentPackage` | `void MergeLocalization(string culture, Dictionary<string, string> strings)` | `YamaEngine/PluginSystem/ModSystem.cs` | 304 |
| `MergeLocalization` | `PluginAssetProvider` | `Dictionary<string, string> MergeLocalization(string culture, string virtualPathPattern = "Localization/*")` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 454 |
| `Message` | `CompileDiagnostic` | `string Message` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 92 |
| `Message` | `MessageEvent` | `string? Message` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 265 |
| `MigrateState` | `StateMigrator` | `void MigrateState(object oldInstance, object newInstance)` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 179 |
| `Min` | `VersionRange` | `SemanticVersion? Min` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 127 |
| `MinInclusive` | `VersionRange` | `bool MinInclusive` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 129 |
| `MinRating` | `MarketSearchRequest` | `double MinRating` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 164 |
| `Minor` | `SemanticVersion` | `int Minor` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 39 |
| `MissingDependencies` | `ModCompatibilityReport` | `List<string> MissingDependencies` | `YamaEngine/PluginSystem/ModSystem.cs` | 1126 |
| `Mod` | `Mod` | `Mod()` | `YamaEngine/PluginSystem/ModSystem.cs` | 347 |
| `Mod` | `Mod` | `Mod(ModManifest manifest)` | `YamaEngine/PluginSystem/ModSystem.cs` | 349 |
| `ModId` | `Mod` | `string ModId` | `YamaEngine/PluginSystem/ModSystem.cs` | 335 |
| `ModId` | `ModCompatibilityReport` | `string ModId` | `YamaEngine/PluginSystem/ModSystem.cs` | 1121 |
| `ModId` | `ModContentPackage` | `string ModId` | `YamaEngine/PluginSystem/ModSystem.cs` | 288 |
| `ModId` | `ModDependency` | `string ModId` | `YamaEngine/PluginSystem/ModSystem.cs` | 89 |
| `ModId` | `ModInfo` | `string ModId` | `YamaEngine/PluginSystem/ModSystem.cs` | 110 |
| `ModId1` | `ModConflict` | `string ModId1` | `YamaEngine/PluginSystem/ModSystem.cs` | 271 |
| `ModId2` | `ModConflict` | `string ModId2` | `YamaEngine/PluginSystem/ModSystem.cs` | 272 |
| `ModPath` | `ModManifest` | `string ModPath` | `YamaEngine/PluginSystem/ModSystem.cs` | 170 |
| `ModerateReview` | `PluginMarket` | `bool ModerateReview(string reviewId, ReviewStatus status)` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 914 |
| `ModsRootDirectory` | `ModManager` | `string ModsRootDirectory` | `YamaEngine/PluginSystem/ModSystem.cs` | 470 |
| `Mount` | `PluginAssetProvider` | `void Mount(string pluginId, string physicalRoot, string virtualRoot, int priority = 100, bool readOnly = true)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 201 |
| `MoveModInLoadOrder` | `ModManager` | `void MoveModInLoadOrder(string modId, int newIndex)` | `YamaEngine/PluginSystem/ModSystem.cs` | 827 |
| `Name` | `MarketPluginInfo` | `string Name` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 107 |
| `Name` | `MarketSource` | `string Name` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 85 |
| `Name` | `ModInfo` | `string Name` | `YamaEngine/PluginSystem/ModSystem.cs` | 111 |
| `Name` | `PluginInfo` | `string Name` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 357 |
| `NewFieldName` | `FieldMapping` | `string NewFieldName` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 151 |
| `NewType` | `FieldMapping` | `Type? NewType` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 153 |
| `NewVersion` | `AssetReloadedEvent` | `string? NewVersion` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 235 |
| `OldFieldName` | `FieldMapping` | `string OldFieldName` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 150 |
| `OldPath` | `FileChangeInfo` | `string? OldPath` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 138 |
| `OldType` | `FieldMapping` | `Type? OldType` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 152 |
| `OldVersion` | `AssetReloadedEvent` | `string? OldVersion` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 234 |
| `OnActivate` | `PluginBase` | `virtual void OnActivate()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 776 |
| `OnAfterReload` | `ScriptHotReloader` | `event EventHandler<AfterReloadEventArgs>? OnAfterReload` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 351 |
| `OnAssetAccessed` | `PluginAssetProvider` | `event Action<string, PluginAssetEntry>? OnAssetAccessed` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 193 |
| `OnAssetMounted` | `PluginAssetProvider` | `event Action<PluginAssetEntry>? OnAssetMounted` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 191 |
| `OnAssetRedirected` | `PluginAssetProvider` | `event Action<string, string>? OnAssetRedirected` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 194 |
| `OnAssetUnmounted` | `PluginAssetProvider` | `event Action<PluginAssetEntry>? OnAssetUnmounted` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 192 |
| `OnBeforeReload` | `ScriptHotReloader` | `event EventHandler<BeforeReloadEventArgs>? OnBeforeReload` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 350 |
| `OnCompileComplete` | `ScriptHotReloader` | `event Action<CompileResult>? OnCompileComplete` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 356 |
| `OnDeactivate` | `PluginBase` | `virtual void OnDeactivate()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 782 |
| `OnDownloadCompleted` | `PluginMarket` | `event Action<DownloadTask>? OnDownloadCompleted` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 309 |
| `OnDownloadFailed` | `PluginMarket` | `event Action<DownloadTask, string>? OnDownloadFailed` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 310 |
| `OnDownloadProgress` | `PluginMarket` | `event Action<DownloadTask>? OnDownloadProgress` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 308 |
| `OnDownloadStarted` | `PluginMarket` | `event Action<DownloadTask>? OnDownloadStarted` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 307 |
| `OnEventPublished` | `PluginEventBus` | `event Action<PluginEvent>? OnEventPublished` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 341 |
| `OnFileChanged` | `ScriptHotReloader` | `event Action<FileChangeInfo>? OnFileChanged` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 354 |
| `OnHandlerException` | `PluginEventBus` | `event Action<PluginEvent, Exception>? OnHandlerException` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 342 |
| `OnLoad` | `PluginBase` | `virtual void OnLoad(PluginContext context)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 762 |
| `OnModConflict` | `ModManager` | `event Action<Mod, ModConflict>? OnModConflict` | `YamaEngine/PluginSystem/ModSystem.cs` | 486 |
| `OnModDisabled` | `ModManager` | `event Action<Mod>? OnModDisabled` | `YamaEngine/PluginSystem/ModSystem.cs` | 485 |
| `OnModEnabled` | `ModManager` | `event Action<Mod>? OnModEnabled` | `YamaEngine/PluginSystem/ModSystem.cs` | 484 |
| `OnModInstalled` | `ModManager` | `event Action<Mod>? OnModInstalled` | `YamaEngine/PluginSystem/ModSystem.cs` | 482 |
| `OnModUninstalled` | `ModManager` | `event Action<Mod>? OnModUninstalled` | `YamaEngine/PluginSystem/ModSystem.cs` | 483 |
| `OnPatchApplied` | `ContentPatcher` | `event Action<PatchDescriptor>? OnPatchApplied` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 250 |
| `OnPatchException` | `ContentPatcher` | `event Action<PatchDescriptor, Exception>? OnPatchException` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 253 |
| `OnPatchInvoked` | `ContentPatcher` | `event Action<PatchDescriptor, PatchContext>? OnPatchInvoked` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 252 |
| `OnPatchRemoved` | `ContentPatcher` | `event Action<PatchDescriptor>? OnPatchRemoved` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 251 |
| `OnPluginActivated` | `PluginManager` | `event Action<IPlugin>? OnPluginActivated` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 953 |
| `OnPluginDeactivated` | `PluginManager` | `event Action<IPlugin>? OnPluginDeactivated` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 954 |
| `OnPluginError` | `PluginManager` | `event Action<string, Exception>? OnPluginError` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 955 |
| `OnPluginLoaded` | `PluginManager` | `event Action<IPlugin>? OnPluginLoaded` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 951 |
| `OnPluginUnloaded` | `PluginManager` | `event Action<IPlugin>? OnPluginUnloaded` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 952 |
| `OnReloadFailed` | `ScriptHotReloader` | `event EventHandler<ReloadFailedEventArgs>? OnReloadFailed` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 352 |
| `OnReloadSkipped` | `ScriptHotReloader` | `event EventHandler<ReloadSkippedEventArgs>? OnReloadSkipped` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 353 |
| `OnReloaded` | `PluginConfig` | `event Action<PluginConfig>? OnReloaded` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 479 |
| `OnReviewSubmitted` | `PluginMarket` | `event Action<PluginReview>? OnReviewSubmitted` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 313 |
| `OnSearchCompleted` | `PluginMarket` | `event Action<MarketSearchResult>? OnSearchCompleted` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 312 |
| `OnServiceOverridden` | `PluginServiceRegistry` | `event Action<ServiceOverrideRecord>? OnServiceOverridden` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 250 |
| `OnServiceRegistered` | `PluginServiceRegistry` | `event Action<ServiceDescriptor>? OnServiceRegistered` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 248 |
| `OnServiceUnregistered` | `PluginServiceRegistry` | `event Action<ServiceDescriptor>? OnServiceUnregistered` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 249 |
| `OnStatusChanged` | `ScriptHotReloader` | `event Action<HotReloadStatus>? OnStatusChanged` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 355 |
| `OnUnload` | `PluginBase` | `virtual void OnUnload()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 769 |
| `OnUpdate` | `PluginBase` | `virtual void OnUpdate(float deltaTime)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 788 |
| `OnUpdateAvailable` | `PluginMarket` | `event Action<MarketPluginInfo>? OnUpdateAvailable` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 311 |
| `Optimize` | `HotReloadOptions` | `bool Optimize` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 77 |
| `Options` | `ScriptHotReloader` | `HotReloadOptions Options` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 328 |
| `OriginalExecuted` | `PatchInvokeResult` | `bool OriginalExecuted` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 211 |
| `OriginalMethod` | `PatchContext` | `MethodBase OriginalMethod` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 61 |
| `OriginalPluginId` | `ServiceOverrideRecord` | `string? OriginalPluginId` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 86 |
| `OutputDirectory` | `HotReloadOptions` | `string OutputDirectory` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 78 |
| `OverridePluginId` | `ServiceOverrideRecord` | `string? OverridePluginId` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 87 |
| `OverrideTime` | `ServiceOverrideRecord` | `DateTime OverrideTime` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 88 |
| `PackMod` | `ModManager` | `bool PackMod(string modId, string outputPath, bool sign = false, bool encrypt = false)` | `YamaEngine/PluginSystem/ModSystem.cs` | 1000 |
| `Page` | `MarketSearchRequest` | `int Page` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 162 |
| `Page` | `MarketSearchResult` | `int Page` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 177 |
| `PageSize` | `MarketSearchRequest` | `int PageSize` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 163 |
| `PageSize` | `MarketSearchResult` | `int PageSize` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 178 |
| `ParentReviewId` | `PluginReview` | `string? ParentReviewId` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 246 |
| `Parse` | `SemanticVersion` | `static SemanticVersion Parse(string version)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 57 |
| `Parse` | `VersionRange` | `static VersionRange Parse(string range)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 140 |
| `Patch` | `SemanticVersion` | `int Patch` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 40 |
| `PatchId` | `PatchDescriptor` | `string PatchId` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 134 |
| `PatchInstance` | `PatchDescriptor` | `object? PatchInstance` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 140 |
| `PatchMethod` | `PatchDescriptor` | `MethodInfo PatchMethod` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 139 |
| `PatchPluginId` | `PatchContext` | `string? PatchPluginId` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 88 |
| `PatchType` | `PatchDescriptor` | `PatchType PatchType` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 136 |
| `PatchedMethodCount` | `ContentPatcher` | `int PatchedMethodCount` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 733 |
| `PatchesExecuted` | `PatchInvokeResult` | `int PatchesExecuted` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 215 |
| `Payload` | `MessageEvent` | `object? Payload` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 266 |
| `PdbData` | `CompileResult` | `byte[]? PdbData` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 111 |
| `Permission` | `PluginBase` | `PluginPermission Permission` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 757 |
| `Permission` | `PluginContext` | `PluginPermission? Permission` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 727 |
| `PhysicalPath` | `PluginAssetEntry` | `string PhysicalPath` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 71 |
| `PhysicalRoot` | `AssetMountPoint` | `string PhysicalRoot` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 98 |
| `PlayerId` | `PlayerJoinEvent` | `ulong PlayerId` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 127 |
| `PlayerId` | `PlayerLeaveEvent` | `ulong PlayerId` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 134 |
| `PlayerName` | `PlayerJoinEvent` | `string? PlayerName` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 126 |
| `PlayerName` | `PlayerLeaveEvent` | `string? PlayerName` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 133 |
| `PluginConfig` | `PluginConfig` | `PluginConfig(string pluginId, string? filePath = null, Dictionary<string, object>? defaults = null)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 481 |
| `PluginContext` | `PluginContext` | `PluginContext(PluginDescriptor descriptor)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 741 |
| `PluginEvent` | `EventService` | `void Publish<T>(T evt) where T : PluginEvent` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 199 |
| `PluginEvent` | `PluginContext` | `void Subscribe<T>(Action<T> handler) where T : PluginEvent` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 736 |
| `PluginEvent` | `PluginContext` | `void Publish<T>(T evt) where T : PluginEvent` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 738 |
| `PluginEvent` | `PluginEventBus` | `void Unsubscribe<T>(Action<T> handler) where T : PluginEvent` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 440 |
| `PluginEvent` | `PluginEventBus` | `void Publish<T>(T evt) where T : PluginEvent` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 457 |
| `PluginEvent` | `PluginEventBus` | `void PublishAsync<T>(T evt) where T : PluginEvent` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 544 |
| `PluginEvent` | `PluginEventBus` | `void Broadcast<T>(T evt) where T : PluginEvent` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 550 |
| `PluginEvent` | `PluginEventBus` | `void Send<T>(T evt, string targetPluginId) where T : PluginEvent` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 556 |
| `PluginEvent` | `PluginEventBus` | `int GetHandlerCount<T>() where T : PluginEvent` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 707 |
| `PluginId` | `AssetLoadedEvent` | `string? PluginId` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 221 |
| `PluginId` | `AssetMountPoint` | `string PluginId` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 97 |
| `PluginId` | `AssetRedirect` | `string PluginId` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 116 |
| `PluginId` | `DownloadTask` | `string PluginId` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 197 |
| `PluginId` | `EventHandlerRegistration` | `string? PluginId` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 279 |
| `PluginId` | `MarketPluginInfo` | `string PluginId` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 106 |
| `PluginId` | `PatchDescriptor` | `string PluginId` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 135 |
| `PluginId` | `PluginAssetEntry` | `string PluginId` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 72 |
| `PluginId` | `PluginConfig` | `string PluginId` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 477 |
| `PluginId` | `PluginDescriptor` | `string PluginId` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 408 |
| `PluginId` | `PluginLogger` | `string PluginId` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 611 |
| `PluginId` | `PluginPermission` | `string PluginId` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 281 |
| `PluginId` | `PluginReview` | `string PluginId` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 234 |
| `PluginId` | `ServiceDescriptor` | `string? PluginId` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 70 |
| `PluginLoadContext` | `PluginLoadContext` | `PluginLoadContext(string pluginPath, bool isCollectible = true)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 819 |
| `PluginLogger` | `PluginLogger` | `PluginLogger(string pluginId, string? logDir = null)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 622 |
| `PluginName` | `DownloadTask` | `string PluginName` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 198 |
| `PluginName` | `PluginDependency` | `string PluginName` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 336 |
| `PluginPath` | `PluginDescriptor` | `string PluginPath` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 399 |
| `PluginPath` | `PluginLoadContext` | `string PluginPath` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 815 |
| `Plugins` | `MarketSearchResult` | `List<MarketPluginInfo> Plugins` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 175 |
| `PluginsRootDirectory` | `PluginManager` | `string PluginsRootDirectory` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 941 |
| `Position` | `ActorSpawnEvent` | `Vector3 Position` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 142 |
| `Position` | `MouseClickEvent` | `Vector2 Position` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 201 |
| `PreRelease` | `SemanticVersion` | `string PreRelease` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 41 |
| `PreferredStrategy` | `HotReloadOptions` | `HotReloadStrategy PreferredStrategy` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 73 |
| `PreprocessorSymbols` | `HotReloadOptions` | `List<string> PreprocessorSymbols` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 80 |
| `Priority` | `AssetMountPoint` | `int Priority` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 100 |
| `Priority` | `AssetRedirect` | `int Priority` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 117 |
| `Priority` | `EventHandlerRegistration` | `EventPriority Priority` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 280 |
| `Priority` | `MarketSource` | `int Priority` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 91 |
| `Priority` | `ModManifest` | `int Priority` | `YamaEngine/PluginSystem/ModSystem.cs` | 177 |
| `Priority` | `PatchDescriptor` | `int Priority` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 141 |
| `Priority` | `PluginAssetEntry` | `int Priority` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 74 |
| `Priority` | `ServiceDescriptor` | `int Priority` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 71 |
| `Progress` | `DownloadTask` | `double Progress` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 211 |
| `ProjectionMatrix` | `PreRenderEvent` | `Matrix4x4 ProjectionMatrix` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 163 |
| `ProviderPluginId` | `AssetDependencyRecord` | `string ProviderPluginId` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 131 |
| `Query` | `MarketSearchRequest` | `string Query` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 157 |
| `Rating` | `MarketPluginInfo` | `double Rating` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 119 |
| `Rating` | `PluginReview` | `double Rating` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 237 |
| `RatingCount` | `MarketPluginInfo` | `int RatingCount` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 120 |
| `Reason` | `PlayerLeaveEvent` | `string? Reason` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 135 |
| `Reason` | `ReloadSkippedEventArgs` | `string? Reason` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 313 |
| `RegisterCustomMigrator` | `StateMigrator` | `void RegisterCustomMigrator(string typeName, Func<object, object, object> migrator)` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 173 |
| `RegisterDependency` | `PluginAssetProvider` | `void RegisterDependency(string assetPath, string dependentPluginId, string providerPluginId)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 773 |
| `RegisterDependency` | `PluginServiceRegistry` | `void RegisterDependency(Type dependent, Type dependency)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 731 |
| `RegisterFieldMapping` | `StateMigrator` | `void RegisterFieldMapping(string typeName, FieldMapping mapping)` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 165 |
| `RegisterFromAssembly` | `PluginServiceRegistry` | `void RegisterFromAssembly(Assembly assembly, string pluginId, int priority = 100)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 661 |
| `RegisteredTime` | `EventHandlerRegistration` | `DateTime RegisteredTime` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 283 |
| `ReleaseDate` | `PluginVersionHistory` | `DateTime ReleaseDate` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 142 |
| `ReloadAsync` | `ScriptHotReloader` | `async Task<AfterReloadEventArgs> ReloadAsync(List<FileChangeInfo> changes)` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 770 |
| `ReloadPlugin` | `PluginManager` | `bool ReloadPlugin(string pluginId)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1317 |
| `ReloadTime` | `AfterReloadEventArgs` | `TimeSpan ReloadTime` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 297 |
| `Remove` | `PluginConfig` | `bool Remove(string key)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 512 |
| `RemoveAllPatches` | `ContentPatcher` | `int RemoveAllPatches(string pluginId)` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 377 |
| `RemoveAllPatchesForMethod` | `ContentPatcher` | `int RemoveAllPatchesForMethod(MethodBase targetMethod)` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 398 |
| `RemoveLevelFilter` | `PluginLogger` | `void RemoveLevelFilter(PluginLogLevel level)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 692 |
| `RemovePatch` | `ContentPatcher` | `bool RemovePatch(string patchId)` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 357 |
| `RemoveRedirects` | `PluginAssetProvider` | `void RemoveRedirects(string pluginId)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 563 |
| `RemoveSource` | `PluginMarket` | `bool RemoveSource(string sourceId)` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 356 |
| `Replies` | `PluginReview` | `List<PluginReview> Replies` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 245 |
| `ReplyToReview` | `PluginMarket` | `bool ReplyToReview(string parentReviewId, PluginReview reply)` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 898 |
| `ReportCount` | `PluginReview` | `int ReportCount` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 243 |
| `ReportReview` | `PluginMarket` | `bool ReportReview(string reviewId, string reason)` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 880 |
| `RequestPermission` | `PluginPermission` | `bool RequestPermission(PluginPermissionFlags flag)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 290 |
| `Requested` | `PluginPermission` | `PluginPermissionFlags Requested` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 283 |
| `RequireSignature` | `PatchSecurityPolicy` | `bool RequireSignature` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 164 |
| `RequiredPermissions` | `PatchSecurityPolicy` | `PluginPermissionFlags RequiredPermissions` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 171 |
| `RequiredPermissions` | `PluginInfo` | `PluginPermissionFlags RequiredPermissions` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 369 |
| `RequiresAuthentication` | `MarketSource` | `bool RequiresAuthentication` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 90 |
| `Resolution` | `ModConflict` | `string Resolution` | `YamaEngine/PluginSystem/ModSystem.cs` | 275 |
| `ResolveAsset` | `PluginAssetProvider` | `PluginAssetEntry? ResolveAsset(string virtualPath)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 312 |
| `ResolveConflicts` | `ModManager` | `void ResolveConflicts()` | `YamaEngine/PluginSystem/ModSystem.cs` | 920 |
| `ResolveDependencies` | `PluginManager` | `List<PluginDescriptor> ResolveDependencies(List<PluginDescriptor> descriptors)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1034 |
| `ResourcePath` | `ModConflict` | `string ResourcePath` | `YamaEngine/PluginSystem/ModSystem.cs` | 273 |
| `Result` | `GameEndEvent` | `string? Result` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 119 |
| `ReturnValue` | `PatchContext` | `object? ReturnValue` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 67 |
| `ReturnValue` | `PatchInvokeResult` | `object? ReturnValue` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 212 |
| `ReturnValueModified` | `PatchContext` | `bool ReturnValueModified` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 82 |
| `ReviewId` | `PluginReview` | `string ReviewId` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 233 |
| `ReviewStatus` | `MarketPluginInfo` | `ReviewStatus ReviewStatus` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 129 |
| `Revoke` | `PluginPermission` | `void Revoke(PluginPermissionFlags flag)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 304 |
| `RollbackPlugin` | `PluginMarket` | `bool RollbackPlugin(string pluginId)` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 848 |
| `Rotation` | `ActorSpawnEvent` | `Vector3 Rotation` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 143 |
| `SafetyCheck` | `ScriptHotReloader` | `bool SafetyCheck(List<string> changedFiles)` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 999 |
| `Save` | `PluginConfig` | `void Save()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 546 |
| `SaveConfig` | `ConfigService` | `void SaveConfig(string pluginId)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 184 |
| `SaveToFile` | `ModManifest` | `void SaveToFile(string? path = null)` | `YamaEngine/PluginSystem/ModSystem.cs` | 214 |
| `SaveToFile` | `PluginDescriptor` | `void SaveToFile(string? path = null)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 443 |
| `Screenshots` | `MarketPluginInfo` | `List<string> Screenshots` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 113 |
| `ScriptCount` | `Mod` | `int ScriptCount` | `YamaEngine/PluginSystem/ModSystem.cs` | 344 |
| `ScriptFiles` | `ModContentPackage` | `List<string> ScriptFiles` | `YamaEngine/PluginSystem/ModSystem.cs` | 290 |
| `ScriptFiles` | `ModManifest` | `List<string> ScriptFiles` | `YamaEngine/PluginSystem/ModSystem.cs` | 181 |
| `ScriptsDirectory` | `ModManifest` | `string ScriptsDirectory` | `YamaEngine/PluginSystem/ModSystem.cs` | 172 |
| `SearchAssets` | `PluginAssetProvider` | `List<AssetSearchResult> SearchAssets(string query, PluginAssetType? typeFilter = null, List<string>? tagFilter = null, int maxResults = 100)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 596 |
| `SearchAsync` | `PluginMarket` | `async Task<MarketSearchResult> SearchAsync(MarketSearchRequest request)` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 388 |
| `SearchTime` | `MarketSearchResult` | `TimeSpan SearchTime` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 180 |
| `SecurityPolicy` | `ContentPatcher` | `PatchSecurityPolicy SecurityPolicy` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 239 |
| `SemanticVersion` | `SemanticVersion` | `SemanticVersion(int major, int minor, int patch, string? preRelease = null, string? build = null)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 46 |
| `SendMessage` | `PluginEventBus` | `void SendMessage(string targetPluginId, string message, object? payload = null, string? sourcePluginId = null)` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 591 |
| `ServiceName` | `AssetService` | `string ServiceName` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 209 |
| `ServiceName` | `ConfigService` | `string ServiceName` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 165 |
| `ServiceName` | `EventService` | `string ServiceName` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 194 |
| `ServiceName` | `LogService` | `string ServiceName` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 150 |
| `ServiceRegistry` | `PluginManager` | `PluginServiceRegistry? ServiceRegistry` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 938 |
| `ServiceType` | `ServiceDescriptor` | `Type ServiceType` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 65 |
| `ServiceType` | `ServiceOverrideRecord` | `Type ServiceType` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 85 |
| `SetArgument` | `PatchContext` | `void SetArgument(int index, object value)` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 101 |
| `SetDefaults` | `PluginConfig` | `void SetDefaults(Dictionary<string, object> defaults)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 597 |
| `SetLoadOrder` | `ModManager` | `void SetLoadOrder(List<string> order)` | `YamaEngine/PluginSystem/ModSystem.cs` | 819 |
| `SetReturnValue` | `PatchContext` | `void SetReturnValue(object value)` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 94 |
| `Severity` | `CompileDiagnostic` | `DiagnosticSeverity Severity` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 90 |
| `Shutdown` | `AssetService` | `void Shutdown()` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 212 |
| `Shutdown` | `ConfigService` | `void Shutdown()` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 169 |
| `Shutdown` | `EventService` | `void Shutdown()` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 197 |
| `Shutdown` | `LogService` | `void Shutdown()` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 153 |
| `ShutdownAll` | `PluginServiceRegistry` | `void ShutdownAll()` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 827 |
| `Signature` | `ModManifest` | `string Signature` | `YamaEngine/PluginSystem/ModSystem.cs` | 182 |
| `Signature` | `PatchDescriptor` | `string? Signature` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 145 |
| `SkipRemainingPatches` | `PatchContext` | `bool SkipRemainingPatches` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 76 |
| `SkippedReloads` | `ScriptHotReloader` | `int SkippedReloads` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 362 |
| `SortMode` | `MarketSearchRequest` | `MarketSortMode SortMode` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 161 |
| `Source` | `ModManifest` | `ModSource Source` | `YamaEngine/PluginSystem/ModSystem.cs` | 175 |
| `SourceFiles` | `CompileResult` | `List<string> SourceFiles` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 115 |
| `SourceId` | `DownloadTask` | `string? SourceId` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 208 |
| `SourceId` | `MarketPluginInfo` | `string SourceId` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 125 |
| `SourceId` | `MarketSource` | `string SourceId` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 84 |
| `SourceIds` | `MarketSearchRequest` | `List<string> SourceIds` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 166 |
| `SourcePluginId` | `EventHistoryEntry` | `string? SourcePluginId` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 298 |
| `SourcePluginId` | `PluginEvent` | `string? SourcePluginId` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 68 |
| `SpeedBytesPerSec` | `DownloadTask` | `double SpeedBytesPerSec` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 214 |
| `StartAsyncProcessing` | `PluginEventBus` | `void StartAsyncProcessing()` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 608 |
| `StartPosition` | `CompileDiagnostic` | `int StartPosition` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 96 |
| `StartTime` | `DownloadTask` | `DateTime StartTime` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 204 |
| `StartWatching` | `PluginConfig` | `void StartWatching()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 567 |
| `StartWatching` | `ScriptHotReloader` | `void StartWatching()` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 462 |
| `State` | `DownloadTask` | `DownloadState State` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 203 |
| `State` | `LoadedPlugin` | `PluginState State` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 907 |
| `State` | `Mod` | `ModState State` | `YamaEngine/PluginSystem/ModSystem.cs` | 331 |
| `State` | `PluginBase` | `PluginState State` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 751 |
| `StateMigrator` | `ScriptHotReloader` | `StateMigrator StateMigrator` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 344 |
| `Status` | `PluginReview` | `ReviewStatus Status` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 244 |
| `Status` | `ScriptHotReloader` | `HotReloadStatus Status` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 329 |
| `StopAsyncProcessing` | `PluginEventBus` | `void StopAsyncProcessing()` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 634 |
| `StopWatching` | `PluginConfig` | `void StopWatching()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 581 |
| `StopWatching` | `ScriptHotReloader` | `void StopWatching()` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 569 |
| `Strategy` | `AfterReloadEventArgs` | `HotReloadStrategy Strategy` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 295 |
| `Strategy` | `BeforeReloadEventArgs` | `HotReloadStrategy Strategy` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 287 |
| `StrictSafetyCheck` | `HotReloadOptions` | `bool StrictSafetyCheck` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 75 |
| `SubmitReview` | `PluginMarket` | `bool SubmitReview(PluginReview review)` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 868 |
| `Success` | `AfterReloadEventArgs` | `bool Success` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 296 |
| `Success` | `CompileResult` | `bool Success` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 109 |
| `SuccessfulReloads` | `ScriptHotReloader` | `int SuccessfulReloads` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 360 |
| `Tags` | `MarketPluginInfo` | `List<string> Tags` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 112 |
| `Tags` | `MarketSearchRequest` | `List<string> Tags` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 158 |
| `Tags` | `ModInfo` | `List<string> Tags` | `YamaEngine/PluginSystem/ModSystem.cs` | 122 |
| `Tags` | `PluginAssetEntry` | `List<string> Tags` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 76 |
| `Tags` | `PluginInfo` | `List<string> Tags` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 365 |
| `TargetMethod` | `PatchDescriptor` | `MethodBase TargetMethod` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 138 |
| `TargetPluginId` | `MessageEvent` | `string? TargetPluginId` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 264 |
| `TargetType` | `PatchDescriptor` | `PatchTargetType TargetType` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 137 |
| `TaskId` | `DownloadTask` | `string TaskId` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 196 |
| `TempDirectory` | `ModManager` | `string TempDirectory` | `YamaEngine/PluginSystem/ModSystem.cs` | 472 |
| `Timestamp` | `EventHistoryEntry` | `DateTime Timestamp` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 297 |
| `Timestamp` | `FileChangeInfo` | `DateTime Timestamp` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 137 |
| `Timestamp` | `PluginEvent` | `DateTime Timestamp` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 65 |
| `Title` | `PluginReview` | `string? Title` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 238 |
| `ToPath` | `AssetRedirect` | `string ToPath` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 115 |
| `ToString` | `AssetDependencyRecord` | `override string ToString()` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 135 |
| `ToString` | `AssetMountPoint` | `override string ToString()` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 104 |
| `ToString` | `AssetRedirect` | `override string ToString()` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 119 |
| `ToString` | `AssetSearchResult` | `override string ToString()` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 150 |
| `ToString` | `CompileDiagnostic` | `override string ToString()` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 102 |
| `ToString` | `DownloadTask` | `override string ToString()` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 222 |
| `ToString` | `FileChangeInfo` | `override string ToString()` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 140 |
| `ToString` | `LoadedPlugin` | `override string ToString()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 913 |
| `ToString` | `MarketPluginInfo` | `override string ToString()` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 135 |
| `ToString` | `MarketSearchRequest` | `override string ToString()` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 168 |
| `ToString` | `MarketSearchResult` | `override string ToString()` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 185 |
| `ToString` | `MarketSource` | `override string ToString()` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 96 |
| `ToString` | `Mod` | `override string ToString()` | `YamaEngine/PluginSystem/ModSystem.cs` | 448 |
| `ToString` | `ModCompatibilityReport` | `override string ToString()` | `YamaEngine/PluginSystem/ModSystem.cs` | 1129 |
| `ToString` | `ModConflict` | `override string ToString()` | `YamaEngine/PluginSystem/ModSystem.cs` | 277 |
| `ToString` | `ModDependency` | `override string ToString()` | `YamaEngine/PluginSystem/ModSystem.cs` | 99 |
| `ToString` | `ModInfo` | `override string ToString()` | `YamaEngine/PluginSystem/ModSystem.cs` | 151 |
| `ToString` | `PatchContext` | `override string ToString()` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 121 |
| `ToString` | `PatchDescriptor` | `override string ToString()` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 153 |
| `ToString` | `PluginAssetEntry` | `override string ToString()` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 87 |
| `ToString` | `PluginDependency` | `override string ToString()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 346 |
| `ToString` | `PluginEvent` | `override string ToString()` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 70 |
| `ToString` | `PluginInfo` | `override string ToString()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 380 |
| `ToString` | `PluginReview` | `override string ToString()` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 248 |
| `ToString` | `PluginVersionHistory` | `override string ToString()` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 147 |
| `ToString` | `SemanticVersion` | `override string ToString()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 106 |
| `ToString` | `ServiceDescriptor` | `override string ToString()` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 74 |
| `ToString` | `ServiceOverrideRecord` | `override string ToString()` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 90 |
| `ToString` | `VersionRange` | `override string ToString()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 204 |
| `TotalBytes` | `DownloadTask` | `long TotalBytes` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 201 |
| `TotalCompileTime` | `ScriptHotReloader` | `TimeSpan TotalCompileTime` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 363 |
| `TotalCount` | `MarketSearchResult` | `int TotalCount` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 176 |
| `TotalDownloads` | `PluginMarket` | `int TotalDownloads` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 316 |
| `TotalHandleTime` | `EventHistoryEntry` | `TimeSpan TotalHandleTime` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 301 |
| `TotalInvokeTime` | `EventHandlerRegistration` | `TimeSpan TotalInvokeTime` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 285 |
| `TotalInvokeTime` | `PatchDescriptor` | `TimeSpan TotalInvokeTime` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 150 |
| `TotalPages` | `MarketSearchResult` | `int TotalPages` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 179 |
| `TotalPatchCount` | `ContentPatcher` | `int TotalPatchCount` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 730 |
| `TotalPatchExceptions` | `ContentPatcher` | `long TotalPatchExceptions` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 257 |
| `TotalPatchInvocations` | `ContentPatcher` | `long TotalPatchInvocations` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 256 |
| `TotalPatchTime` | `ContentPatcher` | `TimeSpan TotalPatchTime` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 258 |
| `TotalReloadTime` | `ScriptHotReloader` | `TimeSpan TotalReloadTime` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 364 |
| `TotalReloads` | `ScriptHotReloader` | `int TotalReloads` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 359 |
| `TotalSizeBytes` | `Mod` | `long TotalSizeBytes` | `YamaEngine/PluginSystem/ModSystem.cs` | 345 |
| `TotalTime` | `PatchInvokeResult` | `TimeSpan TotalTime` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 214 |
| `Trace` | `PluginLogger` | `void Trace(string msg)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 647 |
| `TriggerReload` | `ScriptHotReloader` | `AfterReloadEventArgs TriggerReload(List<string>? files = null)` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 1032 |
| `TriggerReloadForFile` | `ScriptHotReloader` | `AfterReloadEventArgs TriggerReloadForFile(string filePath)` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 1050 |
| `TryLoadFromFile` | `ModManifest` | `static bool TryLoadFromFile(string path, out ModManifest manifest)` | `YamaEngine/PluginSystem/ModSystem.cs` | 221 |
| `TryLoadFromFile` | `PluginDescriptor` | `static bool TryLoadFromFile(string path, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out PluginDescriptor? descriptor)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 451 |
| `TryParse` | `SemanticVersion` | `static bool TryParse(string? version, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out SemanticVersion? result)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 63 |
| `TryUnload` | `PluginLoadContext` | `bool TryUnload()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 884 |
| `Type` | `MarketSource` | `MarketSourceType Type` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 86 |
| `Uncancel` | `PluginEvent` | `void Uncancel()` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 59 |
| `UninstallMod` | `ModManager` | `bool UninstallMod(string modId)` | `YamaEngine/PluginSystem/ModSystem.cs` | 665 |
| `UnloadAll` | `PluginManager` | `void UnloadAll()` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1463 |
| `UnloadContent` | `Mod` | `void UnloadContent()` | `YamaEngine/PluginSystem/ModSystem.cs` | 439 |
| `UnloadPlugin` | `PluginManager` | `bool UnloadPlugin(string pluginId)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1260 |
| `UnloadReference` | `LoadedPlugin` | `WeakReference? UnloadReference` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 911 |
| `Unmount` | `PluginAssetProvider` | `void Unmount(string pluginId)` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 261 |
| `UnregisterAll` | `PluginServiceRegistry` | `void UnregisterAll(string pluginId)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 378 |
| `UnsubscribeAll` | `PluginEventBus` | `void UnsubscribeAll(string pluginId)` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 411 |
| `UpdateAll` | `PluginManager` | `void UpdateAll(float deltaTime)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1387 |
| `UpdateMod` | `ModManager` | `bool UpdateMod(string modId)` | `YamaEngine/PluginSystem/ModSystem.cs` | 1061 |
| `UpdatePluginAsync` | `PluginMarket` | `async Task<bool> UpdatePluginAsync(string pluginId)` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 833 |
| `UpdatedDate` | `MarketPluginInfo` | `DateTime UpdatedDate` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 122 |
| `UpdatedDate` | `ModInfo` | `DateTime UpdatedDate` | `YamaEngine/PluginSystem/ModSystem.cs` | 128 |
| `UploadPluginAsync` | `PluginMarket` | `async Task<bool> UploadPluginAsync(string pluginId, string archivePath, string? changelog = null, ReviewStatus requestedStatus = ReviewStatus.Pending)` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 943 |
| `Uptime` | `EngineShutdownEvent` | `TimeSpan Uptime` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 89 |
| `UserPluginsDirectory` | `PluginManager` | `string UserPluginsDirectory` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 942 |
| `Value` | `ActionTriggeredEvent` | `float Value` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 209 |
| `VerifyChecksum` | `ModManifest` | `bool VerifyChecksum()` | `YamaEngine/PluginSystem/ModSystem.cs` | 256 |
| `Version` | `MarketPluginInfo` | `SemanticVersion Version` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 133 |
| `Version` | `ModInfo` | `SemanticVersion Version` | `YamaEngine/PluginSystem/ModSystem.cs` | 131 |
| `Version` | `PluginAssetEntry` | `SemanticVersion Version` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 75 |
| `Version` | `PluginInfo` | `SemanticVersion Version` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 372 |
| `Version` | `PluginVersionHistory` | `string? Version` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 141 |
| `VersionHistory` | `MarketPluginInfo` | `List<PluginVersionHistory> VersionHistory` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 127 |
| `VersionRange` | `ModDependency` | `VersionRange VersionRange` | `YamaEngine/PluginSystem/ModSystem.cs` | 95 |
| `VersionRange` | `PluginDependency` | `VersionRange VersionRange` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 342 |
| `VersionRangeStr` | `ModDependency` | `string VersionRangeStr` | `YamaEngine/PluginSystem/ModSystem.cs` | 90 |
| `VersionRangeStr` | `PluginDependency` | `string VersionRangeStr` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 337 |
| `VersionStr` | `MarketPluginInfo` | `string VersionStr` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 110 |
| `VersionStr` | `ModInfo` | `string VersionStr` | `YamaEngine/PluginSystem/ModSystem.cs` | 112 |
| `VersionStr` | `PluginInfo` | `string VersionStr` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 358 |
| `Videos` | `MarketPluginInfo` | `List<string> Videos` | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 114 |
| `ViewMatrix` | `PreRenderEvent` | `Matrix4x4 ViewMatrix` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 162 |
| `VirtualPath` | `PluginAssetEntry` | `string VirtualPath` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 70 |
| `VirtualRoot` | `AssetMountPoint` | `string VirtualRoot` | `YamaEngine/PluginSystem/PluginAssetSystem.cs` | 99 |
| `Warning` | `PluginLogger` | `void Warning(string msg)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 650 |
| `Warning` | `PluginLogger` | `void Warning(string msg, Exception ex)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 651 |
| `WarningCount` | `CompileResult` | `int WarningCount` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 120 |
| `Warnings` | `CompileResult` | `IEnumerable<CompileDiagnostic> Warnings` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 118 |
| `WasCancelled` | `EventHistoryEntry` | `bool WasCancelled` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 299 |
| `WatchedExtensions` | `HotReloadOptions` | `List<string> WatchedExtensions` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 71 |
| `Website` | `PluginInfo` | `string Website` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 361 |
| `WhitelistMethod` | `PatchSecurityPolicy` | `void WhitelistMethod(string typeFullName, string methodName)` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 198 |
| `WhitelistPlugin` | `PatchSecurityPolicy` | `void WhitelistPlugin(string pluginId)` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 196 |
| `WhitelistedMethods` | `PatchSecurityPolicy` | `HashSet<string> WhitelistedMethods` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 169 |
| `WhitelistedPlugins` | `PatchSecurityPolicy` | `HashSet<string> WhitelistedPlugins` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 167 |
| `WorkshopItemId` | `ModInfo` | `long WorkshopItemId` | `YamaEngine/PluginSystem/ModSystem.cs` | 125 |
| `WorldName` | `WorldLoadEvent` | `string? WorldName` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 95 |
| `WorldName` | `WorldUnloadEvent` | `string? WorldName` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 102 |
| `WorldPath` | `WorldLoadEvent` | `string? WorldPath` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 96 |
| `Write` | `PluginLogger` | `void Write(PluginLogLevel level, string message)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 657 |
| `b` | `SemanticVersion` | `static bool operator <(SemanticVersion? a, SemanticVersion? b)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 114 |
| `b` | `SemanticVersion` | `static bool operator >(SemanticVersion? a, SemanticVersion? b)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 116 |
| `class` | `PatchContext` | `T? GetInstance<T>() where T : class` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 119 |
| `class` | `PluginContext` | `T? GetService<T>() where T : class` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 732 |
| `class` | `PluginManager` | `T? GetService<T>() where T : class` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1440 |
| `class` | `PluginServiceRegistry` | `T GetService<T>() where T : class` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 428 |
| `class` | `PluginServiceRegistry` | `T GetRequiredService<T>() where T : class` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 443 |
| `class` | `PluginServiceRegistry` | `IEnumerable<T> GetServices<T>() where T : class` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 452 |
| `class` | `PluginServiceRegistry` | `bool IsRegistered<TService>() where TService : class` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 721 |
| `defaultValue` | `ConfigService` | `T GetConfig<T>(string pluginId, string key, T defaultValue = default!)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 171 |
| `defaultValue` | `PluginConfig` | `T Get<T>(string key, T defaultValue = default!)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 490 |
| `filter` | `PluginEventBus` | `void Subscribe<T>(Action<T> handler, string? pluginId, EventPriority priority, Func<T, bool>? filter)` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 356 |
| `index` | `PatchContext` | `T GetArgument<T>(int index)` | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 111 |
| `instance` | `PluginManager` | `void RegisterService<TInterface, TImplementation>(TImplementation? instance = null)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 1452 |
| `instance` | `PluginServiceRegistry` | `void Register<TInterface, TImplementation>(TImplementation? instance = null)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 276 |
| `instance` | `PluginServiceRegistry` | `void Register<TInterface, TImplementation>(ServiceLifetime lifetime, string pluginId, int priority, TImplementation? instance = null)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 283 |
| `key` | `CustomEvent` | `T? GetData<T>(string key)` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 248 |
| `lifetime` | `PluginServiceRegistry` | `void Register<TService>(Func<IServiceProvider, TService> factory, ServiceLifetime lifetime = ServiceLifetime.Singleton, string? pluginId = null, int priority = 100)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 300 |
| `newInstanceFactory` | `StateMigrator` | `void MigrateAllInstances<T>(List<T> oldInstances, Func<T> newInstanceFactory)` | `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs` | 258 |
| `operator` | `SemanticVersion` | `static bool operator ==(SemanticVersion? a, SemanticVersion? b)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 111 |
| `operator` | `SemanticVersion` | `static bool operator !=(SemanticVersion? a, SemanticVersion? b)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 113 |
| `operator` | `SemanticVersion` | `static bool operator <=(SemanticVersion? a, SemanticVersion? b)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 118 |
| `operator` | `SemanticVersion` | `static bool operator >=(SemanticVersion? a, SemanticVersion? b)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 120 |
| `pluginId` | `EventService` | `void Subscribe<T>(Action<T> handler, string? pluginId = null, EventPriority priority = EventPriority.Normal) where T : PluginEvent` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 202 |
| `pluginId` | `PluginEventBus` | `void Subscribe<T>(Action<T> handler, string? pluginId = null, EventPriority priority = EventPriority.Normal)` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 349 |
| `pluginId` | `PluginEventBus` | `void SubscribeAsync<T>(Func<T, Task> handler, string? pluginId = null, EventPriority priority = EventPriority.Normal)` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 384 |
| `pluginId` | `PluginEventBus` | `void Unsubscribe<T>(string? pluginId = null) where T : PluginEvent` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 424 |
| `pluginId` | `PluginServiceRegistry` | `void RegisterInstance<TService>(TService instance, string? pluginId = null, int priority = 100)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 316 |
| `pluginId` | `PluginServiceRegistry` | `bool Unregister<TService>(string? pluginId = null) where TService : class` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 395 |
| `validator` | `PluginConfig` | `bool Validate<T>(string key, Func<T, bool> validator)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 591 |
| `value` | `ConfigService` | `void SetConfig<T>(string pluginId, string key, T value)` | `YamaEngine/PluginSystem/PluginServiceSystem.cs` | 178 |
| `value` | `CustomEvent` | `void SetData<T>(string key, T value)` | `YamaEngine/PluginSystem/PluginEventSystem.cs` | 258 |
| `value` | `PluginConfig` | `void Set<T>(string key, T? value)` | `YamaEngine/PluginSystem/PluginCoreSystem.cs` | 505 |
