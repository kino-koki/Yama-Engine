# API 参考 · Plugins

> 源码目录 `Plugins` 下 3 个 C# 文件、53 个类型声明、277 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 53 |
| 公开/受保护成员 | 277 |
| 带 XML/行注释的类型 | 52 |
| 源码行数（含注释与空行） | 3260 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Plugins` — 53 个类型

## 类型与成员

### 源文件 `YamaEngine/Plugins/ModFrameworkSystem.cs`

该文件 1320 行；下列 21 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Reflection`, `System.Runtime.Loader`, `System.Text.Json`, `System.Text.Json.Serialization`, `System.Threading`

#### `YamaEngine.Plugins.ModLoadPriority`

- 类别：`public enum`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>Mod 加载优先级。</summary>

#### `YamaEngine.Plugins.ModDependency`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>Mod 依赖。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ModId` | 41 |  |
| `string VersionRange` | 42 |  |
| `bool IsRequired` | 43 |  |
| `bool MatchesVersion(SemanticVersion version)` | 45 |  |

#### `YamaEngine.Plugins.ModManifest`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>Mod 清单。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ModId` | 64 |  |
| `string Name` | 65 |  |
| `string DisplayName` | 66 |  |
| `string Version` | 67 |  |
| `string Author` | 68 |  |
| `string Description` | 69 |  |
| `string EntryPoint` | 70 |  |
| `string AssemblyPath` | 71 |  |
| `ModLoadPriority LoadPriority` | 72 |  |
| `bool AutoEnable` | 73 |  |
| `List<ModDependency> Dependencies` | 74 |  |
| `ModConfigManifest Config` | 75 |  |
| `List<string> Conflicts` | 76 |  |
| `string Category` | 77 |  |
| `string Website` | 78 |  |
| `List<string> Tags` | 79 |  |
| `SemanticVersion GetVersion()` | 81 |  |
| `static ModManifest FromJson(string json)` | 83 |  |
| `static ModManifest FromFile(string filePath)` | 90 |  |
| `string ToJson()` | 96 |  |

#### `YamaEngine.Plugins.ModConfigManifest`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:100`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>Mod 配置清单。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<ModConfigEntry> Entries` | 102 |  |

#### `YamaEngine.Plugins.ModConfigEntry`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:106`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>配置项定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Key` | 108 |  |
| `string Label` | 109 |  |
| `string Description` | 110 |  |
| `string Type` | 111 |  |
| `object DefaultValue` | 112 |  |
| `object MinValue` | 113 |  |
| `object MaxValue` | 114 |  |
| `List<string> Options` | 115 |  |

#### `YamaEngine.Plugins.ModAssetAction`

- 类别：`public enum`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:123`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>Mod 资产操作类型。</summary>

#### `YamaEngine.Plugins.ModAsset`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:132`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>Mod 资产: 覆盖 / 添加 / 替换游戏资产。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssetPath` | 134 |  |
| `string ModSourcePath` | 135 |  |
| `ModAssetAction Action` | 136 |  |
| `string ModId` | 137 |  |
| `long FileSize` | 138 |  |
| `string Checksum` | 139 |  |
| `byte[] LoadData()` | 142 | summary>加载资产数据。</summary> |

#### `YamaEngine.Plugins.AssetOverrideMap`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:150`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>资产覆盖映射表。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void RegisterOverride(ModAsset asset)` | 155 | summary>注册覆盖。</summary> |
| `IReadOnlyList<ModAsset> GetOverrides(string assetPath)` | 166 | summary>获取某资产的所有覆盖 (按加载顺序排列)。</summary> |
| `ModAsset GetActiveOverride(string assetPath)` | 174 | summary>获取最终生效的资产 (最高优先级)。</summary> |
| `List<(string AssetPath, List<ModAsset> Mods)> DetectConflicts()` | 181 | summary>检测资产冲突 (多个 Mod 修改同一资产)。</summary> |
| `IEnumerable<string> OverriddenPaths` | 195 | summary>所有被覆盖的资产路径。</summary> |

#### `YamaEngine.Plugins.ModConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:203`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>Mod 运行时配置 (用户可调参数)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ModConfig(ModConfigManifest manifest, string configFilePath)` | 209 |  |
| `T GetValue<T>(string key)` | 224 |  |
| `void SetValue(string key, object value)` | 235 |  |
| `void Save()` | 275 | summary>保存配置到文件。</summary> |
| `void Load()` | 292 | summary>从文件加载配置。</summary> |

#### `YamaEngine.Plugins.GameEventType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:320`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>游戏事件类型枚举。</summary>

#### `YamaEngine.Plugins.GameEventArgs`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:343`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>游戏事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameEventType EventType` | 345 |  |
| `string EventName` | 346 |  |
| `Dictionary<string, object> Data` | 347 |  |
| `GameEventArgs(GameEventType eventType, string eventName = null)` | 349 |  |
| `delegate void GameEventCallback(GameEventArgs args)` | 357 | summary>Mod Hook 回调委托。</summary> |

#### `YamaEngine.Plugins.GameToModAPI`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:362`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary> / Mod API: 游戏→Mod 接口 (游戏暴露给 Mod 的能力)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void RegisterHook(GameEventType eventType, GameEventCallback callback)` | 372 | summary>注册事件 Hook。</summary> |
| `void RegisterHook(string eventName, GameEventCallback callback)` | 387 | summary>注册自定义事件 Hook。</summary> |
| `void UnregisterHook(GameEventType eventType, GameEventCallback callback)` | 402 | summary>反注册事件 Hook。</summary> |
| `void UnregisterHook(string eventName, GameEventCallback callback)` | 412 | summary>反注册自定义事件 Hook。</summary> |
| `T GetGameState<T>(string key)` | 458 | summary>读取游戏状态。</summary> |
| `void SetGameState(string key, object value)` | 469 | summary>设置游戏状态 (Mod→游戏数据写入)。</summary> |
| `void ClearHooks(GameEventCallback target = null)` | 478 | summary>清除所有 Hook (Mod 卸载时调用)。</summary> |

#### `YamaEngine.Plugins.ModToGameAPI`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:499`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary> / Mod→游戏 API (Mod 调用游戏功能的接口)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ModToGameAPI(` | 504 |  |
| `T Query<T>(string dataPath)` | 513 | summary>查询游戏数据。</summary> |
| `void Modify(string dataPath, object value)` | 522 | summary>修改游戏数据。</summary> |
| `void Log(string modId, string level, string message)` | 528 | summary>记录 Mod 日志。</summary> |
| `void ShowHUDMessage(string message, float duration = 3f)` | 534 | summary>显示 HUD 消息。</summary> |

#### `YamaEngine.Plugins.ModSandbox`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:545`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>Mod 沙箱: 隔离运行 / 资源访问限制。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ModId` | 553 |  |
| `string SandboxDirectory` | 554 |  |
| `AssemblyLoadContext LoadContext` | 555 |  |
| `ModSandbox(string modId, string sandboxDir, bool isCollectible = true)` | 557 |  |
| `void AllowPath(string path)` | 565 | summary>允许访问的路径白名单。</summary> |
| `void DenyType(string typeName)` | 571 | summary>拒绝加载的类型名。</summary> |
| `bool IsPathAllowed(string path)` | 577 | summary>检查路径是否在沙箱允许范围内。</summary> |
| `bool IsTypeAllowed(Type type)` | 597 | summary>检查类型是否允许加载。</summary> |
| `Assembly LoadAssembly(string assemblyPath)` | 605 | summary>在沙箱中加载程序集。</summary> |
| `void Unload()` | 611 | summary>卸载沙箱。</summary> |

#### `YamaEngine.Plugins.ModLoadOrder`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:622`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>Mod 加载顺序管理。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void SetUserOverride(string modId, int order)` | 628 | summary>用户覆盖加载顺序。</summary> |
| `void RemoveUserOverride(string modId)` | 634 | summary>移除用户覆盖。</summary> |
| `List<string> ComputeOrder(Dictionary<string, ModManifest> manifests)` | 640 | summary>计算最终加载顺序 (拓扑排序 + 优先级 + 用户覆盖)。</summary> |
| `static List<string> DetectCycles(Dictionary<string, ModManifest> manifests)` | 705 | summary>检测循环依赖。</summary> |

#### `YamaEngine.Plugins.ModContentLoader`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:746`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>Mod 内容加载器: 资产覆盖映射 / 热替换。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AssetOverrideMap OverrideMap` | 752 | summary>资产覆盖映射。</summary> |
| `void RegisterModAssets(Mod mod)` | 755 | summary>注册 Mod 资产。</summary> |
| `void UnregisterModAssets(string modId)` | 780 | summary>移除 Mod 资产。</summary> |
| `byte[] GetAssetData(string assetPath)` | 790 | summary>获取最终资产数据。</summary> |
| `string ReportConflicts()` | 799 | summary>检测并报告资产冲突。</summary> |

#### `YamaEngine.Plugins.ModBrowserEntry`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:820`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>Mod 浏览器条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ModId` | 822 |  |
| `string Name` | 823 |  |
| `string DisplayName` | 824 |  |
| `string Version` | 825 |  |
| `string Author` | 826 |  |
| `string Description` | 827 |  |
| `string Category` | 828 |  |
| `float Rating` | 829 |  |
| `int DownloadCount` | 830 |  |
| `List<string> Tags` | 831 |  |
| `string DownloadUrl` | 832 |  |
| `string PreviewImageUrl` | 833 |  |
| `bool IsInstalled` | 834 |  |
| `string InstalledVersion` | 835 |  |
| `bool HasUpdate` | 836 |  |

#### `YamaEngine.Plugins.ModBrowser`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:840`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>Mod 浏览器: 列表 / 搜索 / 安装 / 更新 / 评分 / 分类。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<ModBrowserEntry> Catalog` | 846 |  |
| `event Action<List<ModBrowserEntry>> OnSearchComplete` | 848 |  |
| `event Action<ModBrowserEntry> OnDownloadProgress` | 849 |  |
| `event Action<ModBrowserEntry> OnInstallComplete` | 850 |  |
| `event Action<ModBrowserEntry, Exception> OnInstallFailed` | 851 |  |
| `ModBrowser(string modDirectory, Dictionary<string, ModManifest> installedMods)` | 853 |  |
| `List<ModBrowserEntry> Search(string query, string category = null, int maxResults = 50)` | 860 | summary>搜索 Mod。</summary> |
| `bool InstallMod(ModBrowserEntry entry)` | 890 | summary>安装 Mod。</summary> |
| `void RegisterEntry(ModBrowserEntry entry)` | 912 | summary>注册 Mod 到目录。</summary> |
| `List<string> GetCategories()` | 932 | summary>获取分类列表。</summary> |

#### `YamaEngine.Plugins.Mod`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:943`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>Mod 类: 名称 / 版本 / 作者 / 描述 / 加载优先级 / 启用 / ModId。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ModId` | 945 |  |
| `string Name` | 946 |  |
| `string DisplayName` | 947 |  |
| `SemanticVersion Version` | 948 |  |
| `string Author` | 949 |  |
| `string Description` | 950 |  |
| `ModLoadPriority LoadPriority` | 951 |  |
| `bool IsEnabled` | 952 |  |
| `string ModDirectory` | 957 |  |
| `List<ModAsset> RegisteredAssets` | 958 |  |
| `ModConfig Config` | 959 |  |
| `virtual void OnLoad(GameToModAPI gameApi, ModToGameAPI modApi)` | 963 |  |
| `virtual void OnEnable()` | 964 |  |
| `virtual void OnTick(float deltaTime)` | 965 |  |
| `virtual void OnDisable()` | 966 |  |
| `virtual void OnUnload()` | 967 |  |

#### `YamaEngine.Plugins.ModManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:988`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary> / Mod 管理器: 扫描 / 安装 / 卸载 / 启用 / 禁用 / 依赖解析 / 冲突检测 / 沙箱 / 热加载。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyDictionary<string, Mod> Mods` | 999 |  |
| `ModContentLoader ContentLoader` | 1000 |  |
| `GameToModAPI GameAPI` | 1001 |  |
| `ModToGameAPI ModAPI` | 1002 |  |
| `event Action<Mod> OnModLoaded` | 1004 |  |
| `event Action<Mod> OnModUnloaded` | 1005 |  |
| `event Action<Mod, Exception> OnModError` | 1006 |  |
| `ModManager(string modDirectory,` | 1008 |  |
| `void ScanMods()` | 1017 | summary>扫描 Mod 目录。</summary> |
| `bool LoadAll()` | 1042 | summary>加载所有 Mod。</summary> |
| `bool LoadMod(string modId)` | 1068 | summary>加载单个 Mod。</summary> |
| `bool UnloadMod(string modId)` | 1146 | summary>卸载 Mod。</summary> |
| `bool EnableMod(string modId)` | 1174 | summary>启用 Mod。</summary> |
| `bool DisableMod(string modId)` | 1189 | summary>禁用 Mod。</summary> |
| `bool HotReloadMod(string modId)` | 1204 | summary>Mod 热加载 (开发时 Mod 代码修改→自动重载)。</summary> |
| `void TickAll(float deltaTime)` | 1276 | summary>Tick 所有启用的 Mod。</summary> |
| `void UnloadAll()` | 1290 | summary>卸载所有 Mod。</summary> |
| `Mod GetMod(string modId)` | 1303 | summary>获取 Mod。</summary> |

#### `YamaEngine.Plugins.DefaultMod`

- 类别：`internal class`
- 声明位置：`YamaEngine/Plugins/ModFrameworkSystem.cs:1314`
- 继承/泛型尾缀：`: Mod`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>默认 Mod 实现 (无代码 Mod)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override void OnLoad(GameToModAPI gameApi, ModToGameAPI modApi)` | 1316 |  |

### 源文件 `YamaEngine/Plugins/PluginSystem.cs`

该文件 1189 行；下列 13 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Reflection`, `System.Runtime.Loader`, `System.Text.Json`, `System.Text.Json.Serialization`, `System.Threading`

#### `YamaEngine.Plugins.SemanticVersion`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/PluginSystem.cs:28`
- 继承/泛型尾缀：`: IComparable<SemanticVersion>, IEquatable<SemanticVersion>`
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>语义化版本 (SemanticVersion): Major.Minor.Patch-PreRelease+Build</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Major` | 30 |  |
| `int Minor` | 31 |  |
| `int Patch` | 32 |  |
| `string PreRelease` | 33 |  |
| `string Build` | 34 |  |
| `SemanticVersion(int major, int minor, int patch, string preRelease = null, string build = null)` | 36 |  |
| `static SemanticVersion Parse(string version)` | 47 |  |
| `static bool TryParse(string version, out SemanticVersion result)` | 84 |  |
| `bool IsPreRelease` | 98 |  |
| `bool Satisfies(SemanticVersion min, SemanticVersion max)` | 100 |  |
| `int CompareTo(SemanticVersion other)` | 105 |  |
| `bool Equals(SemanticVersion other)` | 125 |  |
| `override bool Equals(object obj)` | 132 |  |
| `override int GetHashCode()` | 133 |  |
| `override string ToString()` | 134 |  |
| `static bool operator <(SemanticVersion a, SemanticVersion b)` | 142 |  |
| `static bool operator >(SemanticVersion a, SemanticVersion b)` | 143 |  |
| `static bool operator <=(SemanticVersion a, SemanticVersion b)` | 144 |  |
| `static bool operator >=(SemanticVersion a, SemanticVersion b)` | 145 |  |
| `static bool operator ==(SemanticVersion a, SemanticVersion b)` | 146 |  |
| `static bool operator !=(SemanticVersion a, SemanticVersion b)` | 147 |  |

#### `YamaEngine.Plugins.VersionRange`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/PluginSystem.cs:151`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>版本范围匹配 (支持 ^1.0.0, >=1.0.0, ~1.2.0, 1.0.0 - 2.0.0)</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string RawExpression` | 153 |  |
| `static VersionRange Parse(string expression)` | 162 |  |
| `static bool TryParse(string expression, out VersionRange result)` | 228 |  |
| `bool Matches(SemanticVersion version)` | 242 |  |
| `override string ToString()` | 244 |  |

#### `YamaEngine.Plugins.PluginState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Plugins/PluginSystem.cs:252`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>插件生命周期状态枚举。</summary>

#### `YamaEngine.Plugins.PluginAPIAttribute`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/PluginSystem.cs:265`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Plugins`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string APIVersion` | 267 |  |
| `string MinEngineVersion` | 268 |  |
| `string MaxEngineVersion` | 269 |  |
| `PluginAPIAttribute(string apiVersion)` | 271 |  |

#### `YamaEngine.Plugins.PluginDependency`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/PluginSystem.cs:278`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>插件依赖: 名称 / 版本范围 / 是否必须。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 280 |  |
| `string VersionRange` | 281 |  |
| `bool IsRequired` | 282 |  |
| `bool MatchesVersion(SemanticVersion version)` | 284 |  |

#### `YamaEngine.Plugins.PluginManifest`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/PluginSystem.cs:294`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>插件清单文件 (JSON 格式)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 304 | summary>插件名称。</summary> |
| `string DisplayName` | 307 | summary>插件显示名称。</summary> |
| `string Version` | 310 | summary>版本。</summary> |
| `string Author` | 313 | summary>作者。</summary> |
| `string Description` | 316 | summary>描述。</summary> |
| `string APIVersion` | 319 | summary>API 版本。</summary> |
| `string MinEngineVersion` | 322 | summary>最低引擎版本。</summary> |
| `string EntryPoint` | 325 | summary>入口类型全名。</summary> |
| `string AssemblyPath` | 328 | summary>插件程序集文件名。</summary> |
| `List<PluginDependency> Dependencies` | 331 | summary>依赖列表。</summary> |
| `List<PluginModuleManifest> Modules` | 334 | summary>模块列表。</summary> |
| `bool AutoEnable` | 337 | summary>是否在启动时自动启用。</summary> |
| `List<string> Conflicts` | 340 | summary>冲突的插件名称列表。</summary> |
| `SemanticVersion GetVersion()` | 342 |  |
| `SemanticVersion GetAPIVersion()` | 343 |  |
| `SemanticVersion GetMinEngineVersion()` | 344 |  |
| `static PluginManifest FromJson(string json)` | 346 |  |
| `static PluginManifest FromFile(string filePath)` | 354 |  |
| `string ToJson()` | 360 |  |

#### `YamaEngine.Plugins.PluginModuleManifest`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/PluginSystem.cs:364`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>模块清单。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 366 |  |
| `string Type` | 367 |  |
| `Dictionary<string, object> Settings` | 368 |  |

#### `YamaEngine.Plugins.PluginModule`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/PluginSystem.cs:372`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>插件模块: 子系统注册 / 服务注册。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 374 |  |
| `Type ModuleType` | 375 |  |
| `Dictionary<string, object> Settings` | 376 |  |
| `T CreateInstance<T>(Plugin owner) where T : class` | 381 | summary>初始化模块实例。</summary> |
| `T GetInstance<T>() where T : class` | 389 | summary>获取模块实例。</summary> |
| `void DestroyInstance()` | 392 | summary>销毁模块实例。</summary> |

#### `YamaEngine.Plugins.PluginConflictInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/PluginSystem.cs:400`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>冲突检测结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PluginA` | 402 |  |
| `string PluginB` | 403 |  |
| `string Reason` | 404 |  |
| `string Suggestion` | 405 |  |
| `override string ToString()` | 407 |  |

#### `YamaEngine.Plugins.Plugin`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Plugins/PluginSystem.cs:417`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary> / 所有插件的基类。提供名称 / 版本 / 作者 / 描述 / 状态 / 依赖列表 / 模块列表 / 生命周期。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 420 | summary>插件名称。</summary> |
| `string DisplayName` | 423 | summary>显示名称。</summary> |
| `SemanticVersion Version` | 426 | summary>版本。</summary> |
| `string Author` | 429 | summary>作者。</summary> |
| `string Description` | 432 | summary>描述。</summary> |
| `SemanticVersion APIVersion` | 435 | summary>API 版本。</summary> |
| `PluginState State` | 438 | summary>当前状态。</summary> |
| `List<PluginDependency> Dependencies` | 441 | summary>依赖列表。</summary> |
| `List<PluginModule> Modules` | 444 | summary>模块列表。</summary> |
| `PluginManifest Manifest` | 447 | summary>清单。</summary> |
| `string PluginDirectory` | 456 | summary>插件目录路径。</summary> |
| `virtual void OnLoad()` | 461 | summary>插件加载时调用 (从 Unloaded → Loaded)。</summary> |
| `virtual void OnEnable()` | 464 | summary>插件启用时调用 (从 Loaded → Active)。</summary> |
| `virtual void OnTick(float deltaTime)` | 467 | summary>每帧更新。</summary> |
| `virtual void OnDisable()` | 470 | summary>插件禁用时调用。</summary> |
| `virtual void OnUnload()` | 473 | summary>插件卸载时调用 (→ Unloaded)。</summary> |

#### `YamaEngine.Plugins.PluginServiceLocator`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/PluginSystem.cs:492`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary> / 服务定位器: 插件间通信，避免硬引用。 / 通过注册/查询接口类型获取服务实例。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Register<T>(T service) where T : class` | 500 | summary>注册服务。</summary> |
| `void Register<T>(string name, T service) where T : class` | 510 | summary>注册命名服务 (同一接口多个实现)。</summary> |
| `T GetService<T>() where T : class` | 525 | summary>获取服务。</summary> |
| `bool TryGetService<T>(out T service) where T : class` | 536 | summary>尝试获取服务。</summary> |
| `List<T> GetNamedServices<T>(string name) where T : class` | 543 | summary>获取命名服务列表。</summary> |
| `void Unregister<T>() where T : class` | 557 | summary>反注册服务。</summary> |
| `void Unregister<T>(string name, T service) where T : class` | 566 | summary>反注册命名服务。</summary> |
| `bool IsRegistered<T>() where T : class` | 579 | summary>是否已注册某服务。</summary> |
| `void Clear()` | 585 | summary>清除所有服务。</summary> |

#### `YamaEngine.Plugins.PluginDependencyResolver`

- 类别：`internal class`
- 声明位置：`YamaEngine/Plugins/PluginSystem.cs:602`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary> / 插件依赖解析器: 拓扑排序 / 循环依赖检测 / 缺失依赖报告。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<string> ResolveLoadOrder(Dictionary<string, PluginManifest> manifests)` | 608 | summary> |
| `static List<string> DetectCycles(Dictionary<string, PluginManifest> manifests)` | 654 | summary>检测循环依赖。</summary> |
| `static List<(string Plugin, PluginDependency Dependency)> DetectMissingDependencies(` | 694 | summary>检测缺失依赖。</summary> |
| `static List<(string Plugin, PluginDependency Dependency, SemanticVersion InstalledVersion)>` | 712 | summary>检测版本不兼容的依赖。</summary> |

#### `YamaEngine.Plugins.PluginManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/PluginSystem.cs:741`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary> / 插件管理器: 扫描 / 加载 / 卸载 / 启用 / 禁用 / 热加载 / 冲突检测。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyDictionary<string, Plugin> Plugins` | 752 | summary>所有已注册插件。</summary> |
| `PluginServiceLocator ServiceLocator` | 755 | summary>服务定位器。</summary> |
| `IReadOnlyList<PluginConflictInfo> Conflicts` | 758 | summary>冲突列表。</summary> |
| `event Action<Plugin> OnBeforeReload` | 761 | summary>热重载事件: 加载前。</summary> |
| `event Action<Plugin> OnAfterReload` | 764 | summary>热重载事件: 加载后。</summary> |
| `event Action<Plugin, Exception> OnReloadFailed` | 767 | summary>热重载事件: 加载失败。</summary> |
| `PluginManager(string pluginDirectory, string engineVersion = "1.0.0")` | 769 |  |
| `void ScanPlugins()` | 776 | summary>扫描插件目录。</summary> |
| `void DetectConflicts()` | 801 | summary>检测冲突。</summary> |
| `bool LoadAll()` | 845 | summary>加载所有插件 (按依赖顺序)。</summary> |
| `bool LoadPlugin(string name)` | 890 | summary>加载单个插件。</summary> |
| `bool UnloadPlugin(string name)` | 982 | summary>卸载单个插件。</summary> |
| `bool EnablePlugin(string name)` | 1013 | summary>启用插件。</summary> |
| `bool DisablePlugin(string name)` | 1035 | summary>禁用插件。</summary> |
| `bool HotReloadPlugin(string name)` | 1056 | summary>热加载: 运行时替换 DLL。</summary> |
| `void TickAll(float deltaTime)` | 1142 | summary>Tick 所有 Active 插件。</summary> |
| `void UnloadAll()` | 1160 | summary>卸载所有插件。</summary> |
| `Plugin GetPlugin(string name)` | 1178 | summary>获取插件。</summary> |

### 源文件 `YamaEngine/Plugins/ScriptHotReloadSystem.cs`

该文件 751 行；下列 19 个类型声明。
文件级 using（10）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Reflection`, `System.Runtime.Loader`, `System.Text`, `System.Text.Json`, `System.Threading`

#### `YamaEngine.Plugins.StateMigrationStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:287`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>热重载状态迁移策略枚举。</summary>

#### `YamaEngine.Plugins.StateMigrationStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:318`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>热重载状态迁移策略枚举。</summary>

#### `YamaEngine.Plugins.StateMigrationStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:350`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>热重载状态迁移策略枚举。</summary>

#### `YamaEngine.Plugins.StateMigrationStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:390`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>热重载状态迁移策略枚举。</summary>

#### `YamaEngine.Plugins.StateMigrationConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:401`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>状态迁移配置。</summary>

#### `YamaEngine.Plugins.StateMigrationStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:433`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>热重载状态迁移策略枚举。</summary>

#### `YamaEngine.Plugins.StateMigrationConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:444`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>状态迁移配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StateMigrationStrategy Strategy` | 447 | summary>迁移策略。</summary> |

#### `YamaEngine.Plugins.StateMigrationStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:477`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>热重载状态迁移策略枚举。</summary>

#### `YamaEngine.Plugins.StateMigrationConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:488`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>状态迁移配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StateMigrationStrategy Strategy` | 491 | summary>迁移策略。</summary> |

#### `YamaEngine.Plugins.StateMigrationStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:523`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>热重载状态迁移策略枚举。</summary>

#### `YamaEngine.Plugins.StateMigrationConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:534`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>状态迁移配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StateMigrationStrategy Strategy` | 537 | summary>迁移策略。</summary> |
| `Func<object, object, object> CustomMigrator` | 540 | summary>自定义迁移回调 (CustomMigration 策略时使用)。</summary> |

#### `YamaEngine.Plugins.StateMigrationStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:570`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>热重载状态迁移策略枚举。</summary>

#### `YamaEngine.Plugins.StateMigrationConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:581`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>状态迁移配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StateMigrationStrategy Strategy` | 584 | summary>迁移策略。</summary> |
| `Func<object, object, object> CustomMigrator` | 587 | summary>自定义迁移回调 (CustomMigration 策略时使用)。</summary> |
| `HashSetusing System` | 590 | summary>要排除迁移的属性名列表。</summary> |

#### `YamaEngine.Plugins.StateMigrationStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:620`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>热重载状态迁移策略枚举。</summary>

#### `YamaEngine.Plugins.StateMigrationConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:631`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>状态迁移配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StateMigrationStrategy Strategy` | 634 | summary>迁移策略。</summary> |
| `Func<object, object, object> CustomMigrator` | 637 | summary>自定义迁移回调 (CustomMigration 策略时使用)。</summary> |
| `HashSet<string> ExcludeProperties` | 640 | summary>要排除迁移的属性名列表。</summary> |

#### `YamaEngine.Plugins.StateMigrationStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:672`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>热重载状态迁移策略枚举。</summary>

#### `YamaEngine.Plugins.StateMigrationConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:683`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>状态迁移配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StateMigrationStrategy Strategy` | 686 | summary>迁移策略。</summary> |
| `Func<object, object, object> CustomMigrator` | 689 | summary>自定义迁移回调 (CustomMigration 策略时使用)。</summary> |
| `HashSet<string> ExcludeProperties` | 692 | summary>要排除迁移的属性名列表。</summary> |

#### `YamaEngine.Plugins.StateMigrationStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:725`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>热重载状态迁移策略枚举。</summary>

#### `YamaEngine.Plugins.StateMigrationConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Plugins/ScriptHotReloadSystem.cs:736`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Plugins`
- 源码注释摘要：summary>状态迁移配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StateMigrationStrategy Strategy` | 739 | summary>迁移策略。</summary> |
| `Func<object, object, object> CustomMigrator` | 742 | summary>自定义迁移回调 (CustomMigration 策略时使用)。</summary> |
| `HashSet<string> ExcludeProperties` | 745 | summary>要排除迁移的属性名列表。</summary> |
| `bool UseJsonIntermediate` | 748 | summary>是否使用 JSON 序列化中间层 (PreserveState 策略)。</summary> |

