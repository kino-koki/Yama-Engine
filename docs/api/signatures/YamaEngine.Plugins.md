# 签名倒排索引 · `YamaEngine.Plugins`

> 277 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 277 |
| 不同成员名 | 179 |
| 涉及类型 | 31 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `APIVersion` | `Plugin` | `SemanticVersion APIVersion` | `YamaEngine/Plugins/PluginSystem.cs` | 435 |
| `APIVersion` | `PluginAPIAttribute` | `string APIVersion` | `YamaEngine/Plugins/PluginSystem.cs` | 267 |
| `APIVersion` | `PluginManifest` | `string APIVersion` | `YamaEngine/Plugins/PluginSystem.cs` | 319 |
| `Action` | `ModAsset` | `ModAssetAction Action` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 136 |
| `AllowPath` | `ModSandbox` | `void AllowPath(string path)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 565 |
| `AssemblyPath` | `ModManifest` | `string AssemblyPath` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 71 |
| `AssemblyPath` | `PluginManifest` | `string AssemblyPath` | `YamaEngine/Plugins/PluginSystem.cs` | 328 |
| `AssetPath` | `ModAsset` | `string AssetPath` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 134 |
| `Author` | `Mod` | `string Author` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 949 |
| `Author` | `ModBrowserEntry` | `string Author` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 826 |
| `Author` | `ModManifest` | `string Author` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 68 |
| `Author` | `Plugin` | `string Author` | `YamaEngine/Plugins/PluginSystem.cs` | 429 |
| `Author` | `PluginManifest` | `string Author` | `YamaEngine/Plugins/PluginSystem.cs` | 313 |
| `AutoEnable` | `ModManifest` | `bool AutoEnable` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 73 |
| `AutoEnable` | `PluginManifest` | `bool AutoEnable` | `YamaEngine/Plugins/PluginSystem.cs` | 337 |
| `Build` | `SemanticVersion` | `string Build` | `YamaEngine/Plugins/PluginSystem.cs` | 34 |
| `Catalog` | `ModBrowser` | `IReadOnlyList<ModBrowserEntry> Catalog` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 846 |
| `Category` | `ModBrowserEntry` | `string Category` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 828 |
| `Category` | `ModManifest` | `string Category` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 77 |
| `Checksum` | `ModAsset` | `string Checksum` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 139 |
| `Clear` | `PluginServiceLocator` | `void Clear()` | `YamaEngine/Plugins/PluginSystem.cs` | 585 |
| `ClearHooks` | `GameToModAPI` | `void ClearHooks(GameEventCallback target = null)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 478 |
| `CompareTo` | `SemanticVersion` | `int CompareTo(SemanticVersion other)` | `YamaEngine/Plugins/PluginSystem.cs` | 105 |
| `ComputeOrder` | `ModLoadOrder` | `List<string> ComputeOrder(Dictionary<string, ModManifest> manifests)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 640 |
| `Config` | `Mod` | `ModConfig Config` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 959 |
| `Config` | `ModManifest` | `ModConfigManifest Config` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 75 |
| `Conflicts` | `ModManifest` | `List<string> Conflicts` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 76 |
| `Conflicts` | `PluginManager` | `IReadOnlyList<PluginConflictInfo> Conflicts` | `YamaEngine/Plugins/PluginSystem.cs` | 758 |
| `Conflicts` | `PluginManifest` | `List<string> Conflicts` | `YamaEngine/Plugins/PluginSystem.cs` | 340 |
| `ContentLoader` | `ModManager` | `ModContentLoader ContentLoader` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1000 |
| `CustomMigrator` | `StateMigrationConfig` | `Func<object, object, object> CustomMigrator` | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 540 |
| `CustomMigrator` | `StateMigrationConfig` | `Func<object, object, object> CustomMigrator` | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 587 |
| `CustomMigrator` | `StateMigrationConfig` | `Func<object, object, object> CustomMigrator` | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 637 |
| `CustomMigrator` | `StateMigrationConfig` | `Func<object, object, object> CustomMigrator` | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 689 |
| `CustomMigrator` | `StateMigrationConfig` | `Func<object, object, object> CustomMigrator` | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 742 |
| `Data` | `GameEventArgs` | `Dictionary<string, object> Data` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 347 |
| `DefaultValue` | `ModConfigEntry` | `object DefaultValue` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 112 |
| `DenyType` | `ModSandbox` | `void DenyType(string typeName)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 571 |
| `Dependencies` | `ModManifest` | `List<ModDependency> Dependencies` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 74 |
| `Dependencies` | `Plugin` | `List<PluginDependency> Dependencies` | `YamaEngine/Plugins/PluginSystem.cs` | 441 |
| `Dependencies` | `PluginManifest` | `List<PluginDependency> Dependencies` | `YamaEngine/Plugins/PluginSystem.cs` | 331 |
| `Description` | `Mod` | `string Description` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 950 |
| `Description` | `ModBrowserEntry` | `string Description` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 827 |
| `Description` | `ModConfigEntry` | `string Description` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 110 |
| `Description` | `ModManifest` | `string Description` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 69 |
| `Description` | `Plugin` | `string Description` | `YamaEngine/Plugins/PluginSystem.cs` | 432 |
| `Description` | `PluginManifest` | `string Description` | `YamaEngine/Plugins/PluginSystem.cs` | 316 |
| `DestroyInstance` | `PluginModule` | `void DestroyInstance()` | `YamaEngine/Plugins/PluginSystem.cs` | 392 |
| `DetectConflicts` | `AssetOverrideMap` | `List<(string AssetPath, List<ModAsset> Mods)> DetectConflicts()` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 181 |
| `DetectConflicts` | `PluginManager` | `void DetectConflicts()` | `YamaEngine/Plugins/PluginSystem.cs` | 801 |
| `DetectCycles` | `ModLoadOrder` | `static List<string> DetectCycles(Dictionary<string, ModManifest> manifests)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 705 |
| `DetectCycles` | `PluginDependencyResolver` | `static List<string> DetectCycles(Dictionary<string, PluginManifest> manifests)` | `YamaEngine/Plugins/PluginSystem.cs` | 654 |
| `DetectMissingDependencies` | `PluginDependencyResolver` | `static List<(string Plugin, PluginDependency Dependency)> DetectMissingDependencies(` | `YamaEngine/Plugins/PluginSystem.cs` | 694 |
| `DisableMod` | `ModManager` | `bool DisableMod(string modId)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1189 |
| `DisablePlugin` | `PluginManager` | `bool DisablePlugin(string name)` | `YamaEngine/Plugins/PluginSystem.cs` | 1035 |
| `DisplayName` | `Mod` | `string DisplayName` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 947 |
| `DisplayName` | `ModBrowserEntry` | `string DisplayName` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 824 |
| `DisplayName` | `ModManifest` | `string DisplayName` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 66 |
| `DisplayName` | `Plugin` | `string DisplayName` | `YamaEngine/Plugins/PluginSystem.cs` | 423 |
| `DisplayName` | `PluginManifest` | `string DisplayName` | `YamaEngine/Plugins/PluginSystem.cs` | 307 |
| `DownloadCount` | `ModBrowserEntry` | `int DownloadCount` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 830 |
| `DownloadUrl` | `ModBrowserEntry` | `string DownloadUrl` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 832 |
| `EnableMod` | `ModManager` | `bool EnableMod(string modId)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1174 |
| `EnablePlugin` | `PluginManager` | `bool EnablePlugin(string name)` | `YamaEngine/Plugins/PluginSystem.cs` | 1013 |
| `Entries` | `ModConfigManifest` | `List<ModConfigEntry> Entries` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 102 |
| `EntryPoint` | `ModManifest` | `string EntryPoint` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 70 |
| `EntryPoint` | `PluginManifest` | `string EntryPoint` | `YamaEngine/Plugins/PluginSystem.cs` | 325 |
| `Equals` | `SemanticVersion` | `bool Equals(SemanticVersion other)` | `YamaEngine/Plugins/PluginSystem.cs` | 125 |
| `Equals` | `SemanticVersion` | `override bool Equals(object obj)` | `YamaEngine/Plugins/PluginSystem.cs` | 132 |
| `EventName` | `GameEventArgs` | `string EventName` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 346 |
| `EventType` | `GameEventArgs` | `GameEventType EventType` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 345 |
| `ExcludeProperties` | `StateMigrationConfig` | `HashSet<string> ExcludeProperties` | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 640 |
| `ExcludeProperties` | `StateMigrationConfig` | `HashSet<string> ExcludeProperties` | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 692 |
| `ExcludeProperties` | `StateMigrationConfig` | `HashSet<string> ExcludeProperties` | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 745 |
| `FileSize` | `ModAsset` | `long FileSize` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 138 |
| `FromFile` | `ModManifest` | `static ModManifest FromFile(string filePath)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 90 |
| `FromFile` | `PluginManifest` | `static PluginManifest FromFile(string filePath)` | `YamaEngine/Plugins/PluginSystem.cs` | 354 |
| `FromJson` | `ModManifest` | `static ModManifest FromJson(string json)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 83 |
| `FromJson` | `PluginManifest` | `static PluginManifest FromJson(string json)` | `YamaEngine/Plugins/PluginSystem.cs` | 346 |
| `GameAPI` | `ModManager` | `GameToModAPI GameAPI` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1001 |
| `GameEventArgs` | `GameEventArgs` | `GameEventArgs(GameEventType eventType, string eventName = null)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 349 |
| `GameEventCallback` | `GameEventArgs` | `delegate void GameEventCallback(GameEventArgs args)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 357 |
| `GetAPIVersion` | `PluginManifest` | `SemanticVersion GetAPIVersion()` | `YamaEngine/Plugins/PluginSystem.cs` | 343 |
| `GetActiveOverride` | `AssetOverrideMap` | `ModAsset GetActiveOverride(string assetPath)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 174 |
| `GetAssetData` | `ModContentLoader` | `byte[] GetAssetData(string assetPath)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 790 |
| `GetCategories` | `ModBrowser` | `List<string> GetCategories()` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 932 |
| `GetHashCode` | `SemanticVersion` | `override int GetHashCode()` | `YamaEngine/Plugins/PluginSystem.cs` | 133 |
| `GetMinEngineVersion` | `PluginManifest` | `SemanticVersion GetMinEngineVersion()` | `YamaEngine/Plugins/PluginSystem.cs` | 344 |
| `GetMod` | `ModManager` | `Mod GetMod(string modId)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1303 |
| `GetOverrides` | `AssetOverrideMap` | `IReadOnlyList<ModAsset> GetOverrides(string assetPath)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 166 |
| `GetPlugin` | `PluginManager` | `Plugin GetPlugin(string name)` | `YamaEngine/Plugins/PluginSystem.cs` | 1178 |
| `GetVersion` | `ModManifest` | `SemanticVersion GetVersion()` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 81 |
| `GetVersion` | `PluginManifest` | `SemanticVersion GetVersion()` | `YamaEngine/Plugins/PluginSystem.cs` | 342 |
| `HasUpdate` | `ModBrowserEntry` | `bool HasUpdate` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 836 |
| `HotReloadMod` | `ModManager` | `bool HotReloadMod(string modId)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1204 |
| `HotReloadPlugin` | `PluginManager` | `bool HotReloadPlugin(string name)` | `YamaEngine/Plugins/PluginSystem.cs` | 1056 |
| `InstallMod` | `ModBrowser` | `bool InstallMod(ModBrowserEntry entry)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 890 |
| `InstalledVersion` | `ModBrowserEntry` | `string InstalledVersion` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 835 |
| `InstalledVersion` | `PluginDependencyResolver` | `static List<(string Plugin, PluginDependency Dependency, SemanticVersion InstalledVersion)>` | `YamaEngine/Plugins/PluginSystem.cs` | 712 |
| `IsEnabled` | `Mod` | `bool IsEnabled` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 952 |
| `IsInstalled` | `ModBrowserEntry` | `bool IsInstalled` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 834 |
| `IsPathAllowed` | `ModSandbox` | `bool IsPathAllowed(string path)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 577 |
| `IsPreRelease` | `SemanticVersion` | `bool IsPreRelease` | `YamaEngine/Plugins/PluginSystem.cs` | 98 |
| `IsRequired` | `ModDependency` | `bool IsRequired` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 43 |
| `IsRequired` | `PluginDependency` | `bool IsRequired` | `YamaEngine/Plugins/PluginSystem.cs` | 282 |
| `IsTypeAllowed` | `ModSandbox` | `bool IsTypeAllowed(Type type)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 597 |
| `Key` | `ModConfigEntry` | `string Key` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 108 |
| `Label` | `ModConfigEntry` | `string Label` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 109 |
| `Load` | `ModConfig` | `void Load()` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 292 |
| `LoadAll` | `ModManager` | `bool LoadAll()` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1042 |
| `LoadAll` | `PluginManager` | `bool LoadAll()` | `YamaEngine/Plugins/PluginSystem.cs` | 845 |
| `LoadAssembly` | `ModSandbox` | `Assembly LoadAssembly(string assemblyPath)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 605 |
| `LoadContext` | `ModSandbox` | `AssemblyLoadContext LoadContext` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 555 |
| `LoadData` | `ModAsset` | `byte[] LoadData()` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 142 |
| `LoadMod` | `ModManager` | `bool LoadMod(string modId)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1068 |
| `LoadPlugin` | `PluginManager` | `bool LoadPlugin(string name)` | `YamaEngine/Plugins/PluginSystem.cs` | 890 |
| `LoadPriority` | `Mod` | `ModLoadPriority LoadPriority` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 951 |
| `LoadPriority` | `ModManifest` | `ModLoadPriority LoadPriority` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 72 |
| `Log` | `ModToGameAPI` | `void Log(string modId, string level, string message)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 528 |
| `Major` | `SemanticVersion` | `int Major` | `YamaEngine/Plugins/PluginSystem.cs` | 30 |
| `Manifest` | `Plugin` | `PluginManifest Manifest` | `YamaEngine/Plugins/PluginSystem.cs` | 447 |
| `Matches` | `VersionRange` | `bool Matches(SemanticVersion version)` | `YamaEngine/Plugins/PluginSystem.cs` | 242 |
| `MatchesVersion` | `ModDependency` | `bool MatchesVersion(SemanticVersion version)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 45 |
| `MatchesVersion` | `PluginDependency` | `bool MatchesVersion(SemanticVersion version)` | `YamaEngine/Plugins/PluginSystem.cs` | 284 |
| `MaxEngineVersion` | `PluginAPIAttribute` | `string MaxEngineVersion` | `YamaEngine/Plugins/PluginSystem.cs` | 269 |
| `MaxValue` | `ModConfigEntry` | `object MaxValue` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 114 |
| `MinEngineVersion` | `PluginAPIAttribute` | `string MinEngineVersion` | `YamaEngine/Plugins/PluginSystem.cs` | 268 |
| `MinEngineVersion` | `PluginManifest` | `string MinEngineVersion` | `YamaEngine/Plugins/PluginSystem.cs` | 322 |
| `MinValue` | `ModConfigEntry` | `object MinValue` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 113 |
| `Minor` | `SemanticVersion` | `int Minor` | `YamaEngine/Plugins/PluginSystem.cs` | 31 |
| `ModAPI` | `ModManager` | `ModToGameAPI ModAPI` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1002 |
| `ModBrowser` | `ModBrowser` | `ModBrowser(string modDirectory, Dictionary<string, ModManifest> installedMods)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 853 |
| `ModConfig` | `ModConfig` | `ModConfig(ModConfigManifest manifest, string configFilePath)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 209 |
| `ModDirectory` | `Mod` | `string ModDirectory` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 957 |
| `ModId` | `Mod` | `string ModId` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 945 |
| `ModId` | `ModAsset` | `string ModId` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 137 |
| `ModId` | `ModBrowserEntry` | `string ModId` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 822 |
| `ModId` | `ModDependency` | `string ModId` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 41 |
| `ModId` | `ModManifest` | `string ModId` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 64 |
| `ModId` | `ModSandbox` | `string ModId` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 553 |
| `ModManager` | `ModManager` | `ModManager(string modDirectory,` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1008 |
| `ModSandbox` | `ModSandbox` | `ModSandbox(string modId, string sandboxDir, bool isCollectible = true)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 557 |
| `ModSourcePath` | `ModAsset` | `string ModSourcePath` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 135 |
| `ModToGameAPI` | `ModToGameAPI` | `ModToGameAPI(` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 504 |
| `Modify` | `ModToGameAPI` | `void Modify(string dataPath, object value)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 522 |
| `Mods` | `ModManager` | `IReadOnlyDictionary<string, Mod> Mods` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 999 |
| `ModuleType` | `PluginModule` | `Type ModuleType` | `YamaEngine/Plugins/PluginSystem.cs` | 375 |
| `Modules` | `Plugin` | `List<PluginModule> Modules` | `YamaEngine/Plugins/PluginSystem.cs` | 444 |
| `Modules` | `PluginManifest` | `List<PluginModuleManifest> Modules` | `YamaEngine/Plugins/PluginSystem.cs` | 334 |
| `Name` | `Mod` | `string Name` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 946 |
| `Name` | `ModBrowserEntry` | `string Name` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 823 |
| `Name` | `ModManifest` | `string Name` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 65 |
| `Name` | `Plugin` | `string Name` | `YamaEngine/Plugins/PluginSystem.cs` | 420 |
| `Name` | `PluginDependency` | `string Name` | `YamaEngine/Plugins/PluginSystem.cs` | 280 |
| `Name` | `PluginManifest` | `string Name` | `YamaEngine/Plugins/PluginSystem.cs` | 304 |
| `Name` | `PluginModule` | `string Name` | `YamaEngine/Plugins/PluginSystem.cs` | 374 |
| `Name` | `PluginModuleManifest` | `string Name` | `YamaEngine/Plugins/PluginSystem.cs` | 366 |
| `OnAfterReload` | `PluginManager` | `event Action<Plugin> OnAfterReload` | `YamaEngine/Plugins/PluginSystem.cs` | 764 |
| `OnBeforeReload` | `PluginManager` | `event Action<Plugin> OnBeforeReload` | `YamaEngine/Plugins/PluginSystem.cs` | 761 |
| `OnDisable` | `Mod` | `virtual void OnDisable()` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 966 |
| `OnDisable` | `Plugin` | `virtual void OnDisable()` | `YamaEngine/Plugins/PluginSystem.cs` | 470 |
| `OnDownloadProgress` | `ModBrowser` | `event Action<ModBrowserEntry> OnDownloadProgress` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 849 |
| `OnEnable` | `Mod` | `virtual void OnEnable()` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 964 |
| `OnEnable` | `Plugin` | `virtual void OnEnable()` | `YamaEngine/Plugins/PluginSystem.cs` | 464 |
| `OnInstallComplete` | `ModBrowser` | `event Action<ModBrowserEntry> OnInstallComplete` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 850 |
| `OnInstallFailed` | `ModBrowser` | `event Action<ModBrowserEntry, Exception> OnInstallFailed` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 851 |
| `OnLoad` | `DefaultMod` | `override void OnLoad(GameToModAPI gameApi, ModToGameAPI modApi)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1316 |
| `OnLoad` | `Mod` | `virtual void OnLoad(GameToModAPI gameApi, ModToGameAPI modApi)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 963 |
| `OnLoad` | `Plugin` | `virtual void OnLoad()` | `YamaEngine/Plugins/PluginSystem.cs` | 461 |
| `OnModError` | `ModManager` | `event Action<Mod, Exception> OnModError` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1006 |
| `OnModLoaded` | `ModManager` | `event Action<Mod> OnModLoaded` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1004 |
| `OnModUnloaded` | `ModManager` | `event Action<Mod> OnModUnloaded` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1005 |
| `OnReloadFailed` | `PluginManager` | `event Action<Plugin, Exception> OnReloadFailed` | `YamaEngine/Plugins/PluginSystem.cs` | 767 |
| `OnSearchComplete` | `ModBrowser` | `event Action<List<ModBrowserEntry>> OnSearchComplete` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 848 |
| `OnTick` | `Mod` | `virtual void OnTick(float deltaTime)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 965 |
| `OnTick` | `Plugin` | `virtual void OnTick(float deltaTime)` | `YamaEngine/Plugins/PluginSystem.cs` | 467 |
| `OnUnload` | `Mod` | `virtual void OnUnload()` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 967 |
| `OnUnload` | `Plugin` | `virtual void OnUnload()` | `YamaEngine/Plugins/PluginSystem.cs` | 473 |
| `Options` | `ModConfigEntry` | `List<string> Options` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 115 |
| `OverriddenPaths` | `AssetOverrideMap` | `IEnumerable<string> OverriddenPaths` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 195 |
| `OverrideMap` | `ModContentLoader` | `AssetOverrideMap OverrideMap` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 752 |
| `Parse` | `SemanticVersion` | `static SemanticVersion Parse(string version)` | `YamaEngine/Plugins/PluginSystem.cs` | 47 |
| `Parse` | `VersionRange` | `static VersionRange Parse(string expression)` | `YamaEngine/Plugins/PluginSystem.cs` | 162 |
| `Patch` | `SemanticVersion` | `int Patch` | `YamaEngine/Plugins/PluginSystem.cs` | 32 |
| `PluginA` | `PluginConflictInfo` | `string PluginA` | `YamaEngine/Plugins/PluginSystem.cs` | 402 |
| `PluginAPIAttribute` | `PluginAPIAttribute` | `PluginAPIAttribute(string apiVersion)` | `YamaEngine/Plugins/PluginSystem.cs` | 271 |
| `PluginB` | `PluginConflictInfo` | `string PluginB` | `YamaEngine/Plugins/PluginSystem.cs` | 403 |
| `PluginDirectory` | `Plugin` | `string PluginDirectory` | `YamaEngine/Plugins/PluginSystem.cs` | 456 |
| `PluginManager` | `PluginManager` | `PluginManager(string pluginDirectory, string engineVersion = "1.0.0")` | `YamaEngine/Plugins/PluginSystem.cs` | 769 |
| `Plugins` | `PluginManager` | `IReadOnlyDictionary<string, Plugin> Plugins` | `YamaEngine/Plugins/PluginSystem.cs` | 752 |
| `PreRelease` | `SemanticVersion` | `string PreRelease` | `YamaEngine/Plugins/PluginSystem.cs` | 33 |
| `PreviewImageUrl` | `ModBrowserEntry` | `string PreviewImageUrl` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 833 |
| `Rating` | `ModBrowserEntry` | `float Rating` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 829 |
| `RawExpression` | `VersionRange` | `string RawExpression` | `YamaEngine/Plugins/PluginSystem.cs` | 153 |
| `Reason` | `PluginConflictInfo` | `string Reason` | `YamaEngine/Plugins/PluginSystem.cs` | 404 |
| `RegisterEntry` | `ModBrowser` | `void RegisterEntry(ModBrowserEntry entry)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 912 |
| `RegisterHook` | `GameToModAPI` | `void RegisterHook(GameEventType eventType, GameEventCallback callback)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 372 |
| `RegisterHook` | `GameToModAPI` | `void RegisterHook(string eventName, GameEventCallback callback)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 387 |
| `RegisterModAssets` | `ModContentLoader` | `void RegisterModAssets(Mod mod)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 755 |
| `RegisterOverride` | `AssetOverrideMap` | `void RegisterOverride(ModAsset asset)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 155 |
| `RegisteredAssets` | `Mod` | `List<ModAsset> RegisteredAssets` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 958 |
| `RemoveUserOverride` | `ModLoadOrder` | `void RemoveUserOverride(string modId)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 634 |
| `ReportConflicts` | `ModContentLoader` | `string ReportConflicts()` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 799 |
| `ResolveLoadOrder` | `PluginDependencyResolver` | `static List<string> ResolveLoadOrder(Dictionary<string, PluginManifest> manifests)` | `YamaEngine/Plugins/PluginSystem.cs` | 608 |
| `SandboxDirectory` | `ModSandbox` | `string SandboxDirectory` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 554 |
| `Satisfies` | `SemanticVersion` | `bool Satisfies(SemanticVersion min, SemanticVersion max)` | `YamaEngine/Plugins/PluginSystem.cs` | 100 |
| `Save` | `ModConfig` | `void Save()` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 275 |
| `ScanMods` | `ModManager` | `void ScanMods()` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1017 |
| `ScanPlugins` | `PluginManager` | `void ScanPlugins()` | `YamaEngine/Plugins/PluginSystem.cs` | 776 |
| `Search` | `ModBrowser` | `List<ModBrowserEntry> Search(string query, string category = null, int maxResults = 50)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 860 |
| `SemanticVersion` | `SemanticVersion` | `SemanticVersion(int major, int minor, int patch, string preRelease = null, string build = null)` | `YamaEngine/Plugins/PluginSystem.cs` | 36 |
| `ServiceLocator` | `PluginManager` | `PluginServiceLocator ServiceLocator` | `YamaEngine/Plugins/PluginSystem.cs` | 755 |
| `SetGameState` | `GameToModAPI` | `void SetGameState(string key, object value)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 469 |
| `SetUserOverride` | `ModLoadOrder` | `void SetUserOverride(string modId, int order)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 628 |
| `SetValue` | `ModConfig` | `void SetValue(string key, object value)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 235 |
| `Settings` | `PluginModule` | `Dictionary<string, object> Settings` | `YamaEngine/Plugins/PluginSystem.cs` | 376 |
| `Settings` | `PluginModuleManifest` | `Dictionary<string, object> Settings` | `YamaEngine/Plugins/PluginSystem.cs` | 368 |
| `ShowHUDMessage` | `ModToGameAPI` | `void ShowHUDMessage(string message, float duration = 3f)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 534 |
| `State` | `Plugin` | `PluginState State` | `YamaEngine/Plugins/PluginSystem.cs` | 438 |
| `Strategy` | `StateMigrationConfig` | `StateMigrationStrategy Strategy` | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 447 |
| `Strategy` | `StateMigrationConfig` | `StateMigrationStrategy Strategy` | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 491 |
| `Strategy` | `StateMigrationConfig` | `StateMigrationStrategy Strategy` | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 537 |
| `Strategy` | `StateMigrationConfig` | `StateMigrationStrategy Strategy` | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 584 |
| `Strategy` | `StateMigrationConfig` | `StateMigrationStrategy Strategy` | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 634 |
| `Strategy` | `StateMigrationConfig` | `StateMigrationStrategy Strategy` | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 686 |
| `Strategy` | `StateMigrationConfig` | `StateMigrationStrategy Strategy` | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 739 |
| `Suggestion` | `PluginConflictInfo` | `string Suggestion` | `YamaEngine/Plugins/PluginSystem.cs` | 405 |
| `System` | `StateMigrationConfig` | `HashSetusing System` | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 590 |
| `Tags` | `ModBrowserEntry` | `List<string> Tags` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 831 |
| `Tags` | `ModManifest` | `List<string> Tags` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 79 |
| `TickAll` | `ModManager` | `void TickAll(float deltaTime)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1276 |
| `TickAll` | `PluginManager` | `void TickAll(float deltaTime)` | `YamaEngine/Plugins/PluginSystem.cs` | 1142 |
| `ToJson` | `ModManifest` | `string ToJson()` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 96 |
| `ToJson` | `PluginManifest` | `string ToJson()` | `YamaEngine/Plugins/PluginSystem.cs` | 360 |
| `ToString` | `PluginConflictInfo` | `override string ToString()` | `YamaEngine/Plugins/PluginSystem.cs` | 407 |
| `ToString` | `SemanticVersion` | `override string ToString()` | `YamaEngine/Plugins/PluginSystem.cs` | 134 |
| `ToString` | `VersionRange` | `override string ToString()` | `YamaEngine/Plugins/PluginSystem.cs` | 244 |
| `TryParse` | `SemanticVersion` | `static bool TryParse(string version, out SemanticVersion result)` | `YamaEngine/Plugins/PluginSystem.cs` | 84 |
| `TryParse` | `VersionRange` | `static bool TryParse(string expression, out VersionRange result)` | `YamaEngine/Plugins/PluginSystem.cs` | 228 |
| `Type` | `ModConfigEntry` | `string Type` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 111 |
| `Type` | `PluginModuleManifest` | `string Type` | `YamaEngine/Plugins/PluginSystem.cs` | 367 |
| `Unload` | `ModSandbox` | `void Unload()` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 611 |
| `UnloadAll` | `ModManager` | `void UnloadAll()` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1290 |
| `UnloadAll` | `PluginManager` | `void UnloadAll()` | `YamaEngine/Plugins/PluginSystem.cs` | 1160 |
| `UnloadMod` | `ModManager` | `bool UnloadMod(string modId)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1146 |
| `UnloadPlugin` | `PluginManager` | `bool UnloadPlugin(string name)` | `YamaEngine/Plugins/PluginSystem.cs` | 982 |
| `UnregisterHook` | `GameToModAPI` | `void UnregisterHook(GameEventType eventType, GameEventCallback callback)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 402 |
| `UnregisterHook` | `GameToModAPI` | `void UnregisterHook(string eventName, GameEventCallback callback)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 412 |
| `UnregisterModAssets` | `ModContentLoader` | `void UnregisterModAssets(string modId)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 780 |
| `UseJsonIntermediate` | `StateMigrationConfig` | `bool UseJsonIntermediate` | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 748 |
| `Version` | `Mod` | `SemanticVersion Version` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 948 |
| `Version` | `ModBrowserEntry` | `string Version` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 825 |
| `Version` | `ModManifest` | `string Version` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 67 |
| `Version` | `Plugin` | `SemanticVersion Version` | `YamaEngine/Plugins/PluginSystem.cs` | 426 |
| `Version` | `PluginManifest` | `string Version` | `YamaEngine/Plugins/PluginSystem.cs` | 310 |
| `VersionRange` | `ModDependency` | `string VersionRange` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 42 |
| `VersionRange` | `PluginDependency` | `string VersionRange` | `YamaEngine/Plugins/PluginSystem.cs` | 281 |
| `Website` | `ModManifest` | `string Website` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 78 |
| `b` | `SemanticVersion` | `static bool operator <(SemanticVersion a, SemanticVersion b)` | `YamaEngine/Plugins/PluginSystem.cs` | 142 |
| `b` | `SemanticVersion` | `static bool operator >(SemanticVersion a, SemanticVersion b)` | `YamaEngine/Plugins/PluginSystem.cs` | 143 |
| `class` | `PluginModule` | `T CreateInstance<T>(Plugin owner) where T : class` | `YamaEngine/Plugins/PluginSystem.cs` | 381 |
| `class` | `PluginModule` | `T GetInstance<T>() where T : class` | `YamaEngine/Plugins/PluginSystem.cs` | 389 |
| `class` | `PluginServiceLocator` | `void Register<T>(T service) where T : class` | `YamaEngine/Plugins/PluginSystem.cs` | 500 |
| `class` | `PluginServiceLocator` | `void Register<T>(string name, T service) where T : class` | `YamaEngine/Plugins/PluginSystem.cs` | 510 |
| `class` | `PluginServiceLocator` | `T GetService<T>() where T : class` | `YamaEngine/Plugins/PluginSystem.cs` | 525 |
| `class` | `PluginServiceLocator` | `bool TryGetService<T>(out T service) where T : class` | `YamaEngine/Plugins/PluginSystem.cs` | 536 |
| `class` | `PluginServiceLocator` | `List<T> GetNamedServices<T>(string name) where T : class` | `YamaEngine/Plugins/PluginSystem.cs` | 543 |
| `class` | `PluginServiceLocator` | `void Unregister<T>() where T : class` | `YamaEngine/Plugins/PluginSystem.cs` | 557 |
| `class` | `PluginServiceLocator` | `void Unregister<T>(string name, T service) where T : class` | `YamaEngine/Plugins/PluginSystem.cs` | 566 |
| `class` | `PluginServiceLocator` | `bool IsRegistered<T>() where T : class` | `YamaEngine/Plugins/PluginSystem.cs` | 579 |
| `dataPath` | `ModToGameAPI` | `T Query<T>(string dataPath)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 513 |
| `key` | `GameToModAPI` | `T GetGameState<T>(string key)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 458 |
| `key` | `ModConfig` | `T GetValue<T>(string key)` | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 224 |
| `operator` | `SemanticVersion` | `static bool operator <=(SemanticVersion a, SemanticVersion b)` | `YamaEngine/Plugins/PluginSystem.cs` | 144 |
| `operator` | `SemanticVersion` | `static bool operator >=(SemanticVersion a, SemanticVersion b)` | `YamaEngine/Plugins/PluginSystem.cs` | 145 |
| `operator` | `SemanticVersion` | `static bool operator ==(SemanticVersion a, SemanticVersion b)` | `YamaEngine/Plugins/PluginSystem.cs` | 146 |
| `operator` | `SemanticVersion` | `static bool operator !=(SemanticVersion a, SemanticVersion b)` | `YamaEngine/Plugins/PluginSystem.cs` | 147 |
