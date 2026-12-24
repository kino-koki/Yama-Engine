# API 参考 · PluginSystem

> 源码目录 `PluginSystem` 下 8 个 C# 文件、115 个类型声明、904 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 8 |
| 类型声明 | 115 |
| 公开/受保护成员 | 904 |
| 带 XML/行注释的类型 | 112 |
| 源码行数（含注释与空行） | 8070 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.PluginSystem` — 115 个类型

## 类型与成员

### 源文件 `YamaEngine/PluginSystem/ContentPatchSystem.cs`

该文件 806 行；下列 7 个类型声明。
文件级 using（8）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Reflection`, `System.Reflection.Emit`, `System.Threading`

#### `YamaEngine.PluginSystem.PatchType`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/ContentPatchSystem.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>补丁类型。</summary>

#### `YamaEngine.PluginSystem.PatchTargetType`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/ContentPatchSystem.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>补丁目标类型。</summary>

#### `YamaEngine.PluginSystem.PatchContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ContentPatchSystem.cs:58`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>补丁执行上下文。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MethodBase OriginalMethod` | 61 | summary>原始方法信息。</summary> |
| `object[] Arguments` | 64 | summary>方法参数 (可修改)。</summary> |
| `object? ReturnValue` | 67 | summary>返回值 (Postfix 可修改)。</summary> |
| `object? Instance` | 70 | summary>实例引用 (实例方法)。</summary> |
| `bool CancelOriginal` | 73 | summary>是否取消原方法执行 (Prefix 可设置)。</summary> |
| `bool SkipRemainingPatches` | 76 | summary>是否跳过后续补丁。</summary> |
| `bool ArgumentsModified` | 79 | summary>是否已修改参数。</summary> |
| `bool ReturnValueModified` | 82 | summary>是否已修改返回值。</summary> |
| `Exception? Exception` | 85 | summary>异常 (Finalizer 可处理)。</summary> |
| `string? PatchPluginId` | 88 | summary>补丁提供者插件ID。</summary> |
| `void Cancel()` | 91 | summary>取消原方法执行。</summary> |
| `void SetReturnValue(object value)` | 94 | summary>设置返回值。</summary> |
| `void SetArgument(int index, object value)` | 101 | summary>修改参数。</summary> |
| `T GetArgument<T>(int index)` | 111 | summary>获取参数值。</summary> |
| `T? GetInstance<T>() where T : class` | 119 | summary>获取实例引用。</summary> |
| `override string ToString()` | 121 |  |

#### `YamaEngine.PluginSystem.PatchDescriptor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ContentPatchSystem.cs:132`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>补丁描述符。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PatchId` | 134 |  |
| `string PluginId` | 135 |  |
| `PatchType PatchType` | 136 |  |
| `PatchTargetType TargetType` | 137 |  |
| `MethodBase TargetMethod` | 138 |  |
| `MethodInfo PatchMethod` | 139 |  |
| `object? PatchInstance` | 140 |  |
| `int Priority` | 141 |  |
| `bool IsEnabled` | 142 |  |
| `bool IsApplied` | 143 |  |
| `DateTime AppliedTime` | 144 |  |
| `string? Signature` | 145 |  |
| `List<string> Dependencies` | 146 |  |
| `long InvokeCount` | 149 |  |
| `TimeSpan TotalInvokeTime` | 150 |  |
| `Exception? LastException` | 151 |  |
| `override string ToString()` | 153 |  |

#### `YamaEngine.PluginSystem.PatchSecurityPolicy`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ContentPatchSystem.cs:162`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>补丁安全策略。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool RequireSignature` | 164 |  |
| `bool EnableWhitelist` | 165 |  |
| `bool EnableBlacklist` | 166 |  |
| `HashSet<string> WhitelistedPlugins` | 167 |  |
| `HashSet<string> BlacklistedPlugins` | 168 |  |
| `HashSet<string> WhitelistedMethods` | 169 |  |
| `HashSet<string> BlacklistedMethods` | 170 |  |
| `PluginPermissionFlags RequiredPermissions` | 171 |  |
| `bool CanPatch(string pluginId, MethodBase targetMethod)` | 173 |  |
| `void WhitelistPlugin(string pluginId)` | 196 |  |
| `void BlacklistPlugin(string pluginId)` | 197 |  |
| `void WhitelistMethod(string typeFullName, string methodName)` | 198 |  |
| `void BlacklistMethod(string typeFullName, string methodName)` | 200 |  |

#### `YamaEngine.PluginSystem.PatchInvokeResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/PluginSystem/ContentPatchSystem.cs:209`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>补丁调用结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool OriginalExecuted` | 211 |  |
| `object? ReturnValue` | 212 |  |
| `Exception? Exception` | 213 |  |
| `TimeSpan TotalTime` | 214 |  |
| `int PatchesExecuted` | 215 |  |

#### `YamaEngine.PluginSystem.ContentPatcher`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ContentPatchSystem.cs:223`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：33
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>运行时补丁系统 (类似 Harmony / MonoMod)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ContentPatcher Instance` | 227 |  |
| `PatchSecurityPolicy SecurityPolicy` | 239 |  |
| `bool EnableProfiling` | 245 |  |
| `bool CaptureExceptions` | 246 |  |
| `int MaxPatchesPerMethod` | 247 |  |
| `event Action<PatchDescriptor>? OnPatchApplied` | 250 |  |
| `event Action<PatchDescriptor>? OnPatchRemoved` | 251 |  |
| `event Action<PatchDescriptor, PatchContext>? OnPatchInvoked` | 252 |  |
| `event Action<PatchDescriptor, Exception>? OnPatchException` | 253 |  |
| `long TotalPatchInvocations` | 256 |  |
| `long TotalPatchExceptions` | 257 |  |
| `TimeSpan TotalPatchTime` | 258 |  |
| `string? AddPrefix(MethodBase targetMethod, MethodInfo prefixMethod, object? patchInstance = null,` | 265 | summary>添加前缀补丁。</summary> |
| `string? AddPostfix(MethodBase targetMethod, MethodInfo postfixMethod, object? patchInstance = null,` | 272 | summary>添加后缀补丁。</summary> |
| `string? AddTranspiler(MethodBase targetMethod, MethodInfo transpilerMethod, object? patchInstance = null,` | 279 | summary>添加 Transpiler 补丁 (IL 级修改)。</summary> |
| `string? AddReplacement(MethodBase targetMethod, MethodInfo replacementMethod, object? patchInstance = null,` | 287 | summary>替换方法体。</summary> |
| `string? AddFinalizer(MethodBase targetMethod, MethodInfo finalizerMethod, object? patchInstance = null,` | 294 | summary>添加 Finalizer (异常处理)。</summary> |
| `bool RemovePatch(string patchId)` | 357 | summary>移除补丁。</summary> |
| `int RemoveAllPatches(string pluginId)` | 377 | summary>移除插件的所有补丁。</summary> |
| `int RemoveAllPatchesForMethod(MethodBase targetMethod)` | 398 | summary>移除目标方法的所有补丁。</summary> |
| `bool EnablePatch(string patchId)` | 419 | summary>启用补丁。</summary> |
| `bool DisablePatch(string patchId)` | 425 | summary>禁用补丁。</summary> |
| `PatchInvokeResult InvokeWithPatches(MethodBase targetMethod, object? instance, object[]? arguments,` | 452 | summary>执行补丁链 (前缀 → 原方法 → 后缀)。</summary> |
| `List<PatchDescriptor> GetPatches(MethodBase targetMethod)` | 691 | summary>获取方法的所有补丁。</summary> |
| `List<PatchDescriptor> GetPatchesByPlugin(string pluginId)` | 698 | summary>获取插件的所有补丁。</summary> |
| `List<PatchDescriptor> GetAllPatches()` | 707 | summary>获取所有补丁。</summary> |
| `bool HasPatches(MethodBase targetMethod)` | 716 | summary>方法是否有补丁。</summary> |
| `int GetPatchCount(MethodBase targetMethod)` | 723 | summary>获取补丁数量。</summary> |
| `int TotalPatchCount` | 730 | summary>获取总补丁数量。</summary> |
| `int PatchedMethodCount` | 733 | summary>获取已修补的方法数量。</summary> |
| `string GetStats()` | 740 | summary>获取补丁统计。</summary> |
| `Dictionary<string, (long InvokeCount, TimeSpan TotalTime, Exception? LastException)> GetPatchStats()` | 748 | summary>获取补丁调用统计。</summary> |
| `void ClearAll()` | 794 | summary>清除所有补丁。</summary> |

### 源文件 `YamaEngine/PluginSystem/ModSystem.cs`

该文件 1136 行；下列 12 个类型声明。
文件级 using（11）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.IO`, `System.IO.Compression`, `System.Linq`, `System.Numerics`, `System.Text.Json`, `System.Text.Json.Serialization`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.PluginSystem.ModState`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/ModSystem.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>Mod 状态。</summary>

#### `YamaEngine.PluginSystem.ModSource`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/ModSystem.cs:44`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>Mod 来源类型。</summary>

#### `YamaEngine.PluginSystem.ModContentType`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/ModSystem.cs:55`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`

#### `YamaEngine.PluginSystem.ModConflictType`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/ModSystem.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>Mod 冲突类型。</summary>

#### `YamaEngine.PluginSystem.ModDependency`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ModSystem.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>Mod 依赖描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ModId` | 89 |  |
| `string VersionRangeStr` | 90 |  |
| `bool IsRequired` | 91 |  |
| `string DisplayName` | 92 |  |
| `VersionRange VersionRange` | 95 |  |
| `bool MatchesVersion(SemanticVersion version)` | 97 |  |
| `override string ToString()` | 99 |  |

#### `YamaEngine.PluginSystem.ModInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ModSystem.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>Mod 元数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ModId` | 110 |  |
| `string Name` | 111 |  |
| `string VersionStr` | 112 |  |
| `string Author` | 113 |  |
| `string Description` | 114 |  |
| `string IconPath` | 115 |  |
| `string Homepage` | 116 |  |
| `List<ModDependency> Dependencies` | 117 |  |
| `List<string> Incompatibilities` | 118 |  |
| `string EngineCompatVersion` | 119 |  |
| `string GameCompatVersion` | 120 |  |
| `string ApiCompatVersion` | 121 |  |
| `List<string> Tags` | 122 |  |
| `string Category` | 123 |  |
| `ModContentType ContentTypes` | 124 |  |
| `long WorkshopItemId` | 125 |  |
| `string License` | 126 |  |
| `DateTime CreatedDate` | 127 |  |
| `DateTime UpdatedDate` | 128 |  |
| `SemanticVersion Version` | 131 |  |
| `VersionRange EngineCompatRange` | 134 |  |
| `VersionRange GameCompatRange` | 137 |  |
| `VersionRange ApiCompatRange` | 140 |  |
| `bool IsCompatibleWithEngine(SemanticVersion engineVersion)` | 142 |  |
| `bool IsCompatibleWithGame(SemanticVersion gameVersion)` | 145 |  |
| `bool IsCompatibleWithApi(SemanticVersion apiVersion)` | 148 |  |
| `override string ToString()` | 151 |  |

#### `YamaEngine.PluginSystem.ModManifest`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ModSystem.cs:159`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>Mod 清单文件 (.mod JSON)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ModInfo Info` | 169 |  |
| `string ModPath` | 170 |  |
| `string AssetsDirectory` | 171 |  |
| `string ScriptsDirectory` | 172 |  |
| `string ConfigFile` | 173 |  |
| `string LocalizationDirectory` | 174 |  |
| `ModSource Source` | 175 |  |
| `int LoadOrder` | 176 |  |
| `int Priority` | 177 |  |
| `bool IsEnabled` | 178 |  |
| `Dictionary<string, object> DefaultConfig` | 179 |  |
| `List<string> AssetOverrides` | 180 |  |
| `List<string> ScriptFiles` | 181 |  |
| `string Signature` | 182 |  |
| `string Checksum` | 183 |  |
| `string FullAssetsPath` | 186 |  |
| `string FullScriptsPath` | 189 |  |
| `string FullConfigPath` | 192 |  |
| `string FullLocalizationPath` | 195 |  |
| `static ModManifest LoadFromFile(string path)` | 198 | summary>从 .mod 文件加载清单。</summary> |
| `void SaveToFile(string? path = null)` | 214 | summary>保存清单到文件。</summary> |
| `static bool TryLoadFromFile(string path, out ModManifest manifest)` | 221 |  |
| `string ComputeChecksum()` | 234 | summary>计算校验和。</summary> |
| `bool VerifyChecksum()` | 256 | summary>验证完整性。</summary> |

#### `YamaEngine.PluginSystem.ModConflict`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ModSystem.cs:268`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>Mod 冲突描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ModConflictType ConflictType` | 270 |  |
| `string ModId1` | 271 |  |
| `string ModId2` | 272 |  |
| `string ResourcePath` | 273 |  |
| `string Description` | 274 |  |
| `string Resolution` | 275 |  |
| `override string ToString()` | 277 |  |

#### `YamaEngine.PluginSystem.ModContentPackage`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ModSystem.cs:286`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>Mod 内容包。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ModId` | 288 |  |
| `List<string> AssetFiles` | 289 |  |
| `List<string> ScriptFiles` | 290 |  |
| `Dictionary<string, object> ConfigValues` | 291 |  |
| `Dictionary<string, Dictionary<string, string>> LocalizationStrings` | 292 |  |
| `List<string> AssetOverrides` | 293 |  |
| `void AddAssetFile(string path)` | 295 |  |
| `void AddScriptFile(string path)` | 296 |  |
| `void MergeConfig(Dictionary<string, object> config)` | 298 |  |
| `void MergeLocalization(string culture, Dictionary<string, string> strings)` | 304 |  |
| `void Clear()` | 312 |  |

#### `YamaEngine.PluginSystem.Mod`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ModSystem.cs:327`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>Mod 实例。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ModManifest? Manifest` | 329 |  |
| `ModInfo? Info` | 330 |  |
| `ModState State` | 331 |  |
| `ModContentPackage Content` | 332 |  |
| `PluginConfig? Config` | 333 |  |
| `PluginLogger? Logger` | 334 |  |
| `string ModId` | 335 |  |
| `DateTime InstallDate` | 336 |  |
| `DateTime LastLoadTime` | 337 |  |
| `List<string> LoadErrors` | 338 |  |
| `List<ModConflict> Conflicts` | 339 |  |
| `bool IsEnabled` | 340 |  |
| `int AssetCount` | 343 |  |
| `int ScriptCount` | 344 |  |
| `long TotalSizeBytes` | 345 |  |
| `Mod()` | 347 |  |
| `Mod(ModManifest manifest)` | 349 |  |
| `void LoadContent()` | 356 | summary>加载 Mod 内容。</summary> |
| `void UnloadContent()` | 439 | summary>卸载 Mod 内容。</summary> |
| `override string ToString()` | 448 |  |

#### `YamaEngine.PluginSystem.ModManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ModSystem.cs:456`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：39
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>Mod 管理器 (单例)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ModManager Instance` | 460 |  |
| `string ModsRootDirectory` | 470 |  |
| `string DownloadDirectory` | 471 |  |
| `string TempDirectory` | 472 |  |
| `SemanticVersion EngineVersion` | 473 |  |
| `SemanticVersion GameVersion` | 474 |  |
| `SemanticVersion ApiVersion` | 475 |  |
| `bool AutoSortLoadOrder` | 476 |  |
| `event Action<Mod>? OnModInstalled` | 482 |  |
| `event Action<Mod>? OnModUninstalled` | 483 |  |
| `event Action<Mod>? OnModEnabled` | 484 |  |
| `event Action<Mod>? OnModDisabled` | 485 |  |
| `event Action<Mod, ModConflict>? OnModConflict` | 486 |  |
| `void AddSearchPath(string path)` | 500 | summary>添加搜索路径。</summary> |
| `List<ModManifest> DiscoverMods()` | 507 | summary>发现所有可用 Mod。</summary> |
| `IReadOnlyDictionary<string, ModManifest> GetDiscoveredMods()` | 546 | summary>获取所有已发现的 Mod。</summary> |
| `bool InstallFromArchive(string archivePath, bool overwrite = false)` | 553 | summary>从压缩包安装 Mod。</summary> |
| `bool InstallFromDirectory(string sourceDir, bool overwrite = false)` | 628 | summary>从目录安装 Mod。</summary> |
| `bool UninstallMod(string modId)` | 665 | summary>卸载 Mod (删除文件)。</summary> |
| `bool EnableMod(string modId)` | 700 | summary>启用 Mod。</summary> |
| `bool DisableMod(string modId)` | 747 | summary>禁用 Mod。</summary> |
| `List<string> ComputeLoadOrder()` | 772 | summary>计算加载顺序 (拓扑排序 + 优先级)。</summary> |
| `IReadOnlyList<string> GetLoadOrder()` | 816 | summary>获取当前加载顺序。</summary> |
| `void SetLoadOrder(List<string> order)` | 819 | summary>手动设置加载顺序。</summary> |
| `void MoveModInLoadOrder(string modId, int newIndex)` | 827 | summary>移动 Mod 在加载顺序中的位置。</summary> |
| `List<ModConflict> DetectConflicts(ModManifest manifest)` | 840 | summary>检测 Mod 冲突。</summary> |
| `void ResolveConflicts()` | 920 | summary>解决冲突 (按优先级)。</summary> |
| `List<string> CheckDependencies(ModInfo info)` | 943 | summary>检查缺失的必需依赖。</summary> |
| `ModCompatibilityReport CheckCompatibility(ModInfo info)` | 972 | summary>检查兼容性。</summary> |
| `bool PackMod(string modId, string outputPath, bool sign = false, bool encrypt = false)` | 1000 | summary>打包 Mod 为 .modpak 压缩包。</summary> |
| `async Task<bool> CheckForUpdates(string modId)` | 1053 | summary>检查 Mod 更新。</summary> |
| `bool UpdateMod(string modId)` | 1061 | summary>更新 Mod。</summary> |
| `Mod GetMod(string modId)` | 1073 | summary>获取 Mod。</summary> |
| `IEnumerable<Mod> GetActiveMods()` | 1077 | summary>获取所有活跃 Mod。</summary> |
| `IEnumerable<ModManifest> GetAllDiscoveredMods()` | 1081 | summary>获取所有已发现的 Mod。</summary> |
| `bool IsInstalled(string modId)` | 1084 | summary>Mod 是否已安装。</summary> |
| `bool IsActive(string modId)` | 1087 | summary>Mod 是否活跃。</summary> |
| `int ActiveCount` | 1091 | summary>获取 Mod 数量。</summary> |
| `int InstalledCount` | 1092 |  |

#### `YamaEngine.PluginSystem.ModCompatibilityReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ModSystem.cs:1119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>Mod 兼容性报告。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ModId` | 1121 |  |
| `bool IsCompatible` | 1122 |  |
| `bool EngineCompatible` | 1123 |  |
| `bool GameCompatible` | 1124 |  |
| `bool ApiCompatible` | 1125 |  |
| `List<string> MissingDependencies` | 1126 |  |
| `List<string> IncompatibleMods` | 1127 |  |
| `override string ToString()` | 1129 |  |

### 源文件 `YamaEngine/PluginSystem/PluginAssetSystem.cs`

该文件 892 行；下列 8 个类型声明。
文件级 using（9）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text.Json`, `System.Text.Json.Serialization`, `System.Threading`

#### `YamaEngine.PluginSystem.PluginAssetType`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/PluginAssetSystem.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>资产类型。</summary>

#### `YamaEngine.PluginSystem.AssetMergeMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/PluginAssetSystem.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>资产合并模式。</summary>

#### `YamaEngine.PluginSystem.PluginAssetEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginAssetSystem.cs:68`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件资产条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string VirtualPath` | 70 |  |
| `string PhysicalPath` | 71 |  |
| `string PluginId` | 72 |  |
| `PluginAssetType AssetType` | 73 |  |
| `int Priority` | 74 |  |
| `SemanticVersion Version` | 75 |  |
| `List<string> Tags` | 76 |  |
| `long FileSize` | 77 |  |
| `DateTime LastModified` | 78 |  |
| `string Checksum` | 79 |  |
| `bool Exists` | 82 |  |
| `string Extension` | 85 |  |
| `override string ToString()` | 87 |  |

#### `YamaEngine.PluginSystem.AssetMountPoint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginAssetSystem.cs:95`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>资产挂载点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PluginId` | 97 |  |
| `string PhysicalRoot` | 98 |  |
| `string VirtualRoot` | 99 |  |
| `int Priority` | 100 |  |
| `bool IsReadOnly` | 101 |  |
| `List<PluginAssetEntry> Entries` | 102 |  |
| `override string ToString()` | 104 |  |

#### `YamaEngine.PluginSystem.AssetRedirect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginAssetSystem.cs:112`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>资产重定向规则。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FromPath` | 114 |  |
| `string ToPath` | 115 |  |
| `string PluginId` | 116 |  |
| `int Priority` | 117 |  |
| `override string ToString()` | 119 |  |

#### `YamaEngine.PluginSystem.AssetDependencyRecord`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginAssetSystem.cs:127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>资产依赖记录。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssetPath` | 129 |  |
| `string DependentPluginId` | 130 |  |
| `string ProviderPluginId` | 131 |  |
| `DateTime AccessTime` | 132 |  |
| `int AccessCount` | 133 |  |
| `override string ToString()` | 135 |  |

#### `YamaEngine.PluginSystem.AssetSearchResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginAssetSystem.cs:144`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>资产搜索结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PluginAssetEntry Entry` | 146 |  |
| `int MatchScore` | 147 |  |
| `string MatchReason` | 148 |  |
| `override string ToString()` | 150 |  |

#### `YamaEngine.PluginSystem.PluginAssetProvider`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginAssetSystem.cs:158`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：36
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件资产提供者 (管理插件资产的挂载/覆盖/合并/重定向/搜索)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PluginAssetProvider Instance` | 162 |  |
| `bool EnableCache` | 186 |  |
| `int MaxCacheSize` | 187 |  |
| `event Action<PluginAssetEntry>? OnAssetMounted` | 191 |  |
| `event Action<PluginAssetEntry>? OnAssetUnmounted` | 192 |  |
| `event Action<string, PluginAssetEntry>? OnAssetAccessed` | 193 |  |
| `event Action<string, string>? OnAssetRedirected` | 194 |  |
| `void Mount(string pluginId, string physicalRoot, string virtualRoot, int priority = 100, bool readOnly = true)` | 201 | summary>挂载插件资产目录。</summary> |
| `void Unmount(string pluginId)` | 261 | summary>卸载插件资产。</summary> |
| `PluginAssetEntry? ResolveAsset(string virtualPath)` | 312 | summary>解析虚拟路径 (考虑重定向和优先级)。</summary> |
| `byte[]? LoadAssetBytes(string virtualPath)` | 336 | summary>读取资产字节。</summary> |
| `string? LoadAssetText(string virtualPath)` | 357 | summary>读取资产文本。</summary> |
| `Stream? LoadAssetStream(string virtualPath)` | 376 | summary>读取资产流。</summary> |
| `bool AssetExists(string virtualPath)` | 384 | summary>资产是否存在。</summary> |
| `List<PluginAssetEntry> GetAssetVersions(string virtualPath)` | 390 | summary>获取资产所有版本 (不同插件提供的同一资产)。</summary> |
| `string? GetAssetProvider(string virtualPath)` | 401 | summary>获取资产提供者 (按优先级)。</summary> |
| `bool IsAssetOverridden(string virtualPath)` | 408 | summary>检查资产是否被覆盖。</summary> |
| `List<PluginAssetEntry> GetOverrideChain(string virtualPath)` | 415 | summary>获取覆盖链。</summary> |
| `string? MergeAssets(string virtualPathPattern, AssetMergeMode mode = AssetMergeMode.DeepMerge)` | 425 | summary>合并资产 (配置/数据表/本地化)。</summary> |
| `Dictionary<string, string> MergeLocalization(string culture, string virtualPathPattern = "Localization/*")` | 454 | summary>合并本地化字符串。</summary> |
| `void AddRedirect(string fromPath, string toPath, string pluginId, int priority = 100)` | 546 | summary>添加重定向规则。</summary> |
| `void RemoveRedirects(string pluginId)` | 563 | summary>移除重定向规则。</summary> |
| `List<AssetSearchResult> SearchAssets(string query, PluginAssetType? typeFilter = null, List<string>? tagFilter = null, int maxResults = 100)` | 596 | summary>跨插件搜索资产。</summary> |
| `List<PluginAssetEntry> GetAssetsByType(PluginAssetType type)` | 633 | summary>按类型搜索。</summary> |
| `List<PluginAssetEntry> GetAssetsByTag(string tag)` | 651 | summary>按标签搜索。</summary> |
| `List<PluginAssetEntry> GetAssetsByPlugin(string pluginId)` | 669 | summary>按插件搜索。</summary> |
| `List<PluginAssetEntry> GetAllAssets()` | 684 | summary>获取所有资产。</summary> |
| `SemanticVersion? GetAssetVersion(string virtualPath)` | 735 | summary>获取资产版本。</summary> |
| `bool CheckAssetCompatibility(string virtualPath, VersionRange requiredRange)` | 742 | summary>检查资产版本兼容性。</summary> |
| `void RegisterDependency(string assetPath, string dependentPluginId, string providerPluginId)` | 773 | summary>记录资产依赖 (插件A 依赖插件B的资产)。</summary> |
| `List<string> GetDependents(string pluginId)` | 786 | summary>检查插件是否被其他插件依赖。</summary> |
| `List<AssetDependencyRecord> GetDependencies(string pluginId)` | 796 | summary>获取插件提供的资产被依赖情况。</summary> |
| `bool CanSafelyRemovePlugin(string pluginId)` | 804 | summary>检查是否可以安全删除插件 (无其他插件依赖其资产)。</summary> |
| `void ClearCache()` | 826 | summary>清除缓存。</summary> |
| `void ClearCacheForPlugin(string pluginId)` | 834 | summary>清除插件缓存。</summary> |
| `string GetStats()` | 876 | summary>获取统计信息。</summary> |

### 源文件 `YamaEngine/PluginSystem/PluginCoreSystem.cs`

该文件 1477 行；下列 18 个类型声明。
文件级 using（12）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Reflection`, `System.Runtime.Loader`, `System.Text.Json`, `System.Text.Json.Serialization`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.PluginSystem.SemanticVersion`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:36`
- 继承/泛型尾缀：`: IComparable<SemanticVersion>, IEquatable<SemanticVersion>`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>语义化版本 (Major.Minor.Patch-PreRelease+Build)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Major` | 38 |  |
| `int Minor` | 39 |  |
| `int Patch` | 40 |  |
| `string PreRelease` | 41 |  |
| `string Build` | 42 |  |
| `bool IsPreRelease` | 44 |  |
| `SemanticVersion(int major, int minor, int patch, string? preRelease = null, string? build = null)` | 46 |  |
| `static SemanticVersion Parse(string version)` | 57 |  |
| `static bool TryParse(string? version, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out SemanticVersion? result)` | 63 |  |
| `int CompareTo(SemanticVersion? other)` | 88 |  |
| `bool Equals(SemanticVersion? other)` | 100 |  |
| `override bool Equals(object? obj)` | 104 |  |
| `override int GetHashCode()` | 105 |  |
| `override string ToString()` | 106 |  |
| `static bool operator ==(SemanticVersion? a, SemanticVersion? b)` | 111 |  |
| `static bool operator !=(SemanticVersion? a, SemanticVersion? b)` | 113 |  |
| `static bool operator <(SemanticVersion? a, SemanticVersion? b)` | 114 |  |
| `static bool operator >(SemanticVersion? a, SemanticVersion? b)` | 116 |  |
| `static bool operator <=(SemanticVersion? a, SemanticVersion? b)` | 118 |  |
| `static bool operator >=(SemanticVersion? a, SemanticVersion? b)` | 120 |  |

#### `YamaEngine.PluginSystem.VersionRange`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:125`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>版本范围匹配 (支持 *, ^1.2, ~1.2.3, >=1.0 &lt;2.0 等)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SemanticVersion? Min` | 127 |  |
| `SemanticVersion? Max` | 128 |  |
| `bool MinInclusive` | 129 |  |
| `bool MaxInclusive` | 130 |  |
| `bool MatchAny` | 131 |  |
| `static VersionRange Any()` | 138 |  |
| `static VersionRange Parse(string range)` | 140 |  |
| `bool Matches(SemanticVersion version)` | 188 |  |
| `override string ToString()` | 204 |  |

#### `YamaEngine.PluginSystem.PluginState`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:220`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件状态。</summary>

#### `YamaEngine.PluginSystem.PluginLoadPhase`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:235`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件加载阶段。</summary>

#### `YamaEngine.PluginSystem.PluginLogLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:246`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>日志级别。</summary>

#### `YamaEngine.PluginSystem.PluginPermissionFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:263`
- 继承/泛型尾缀：`: ulong`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`

#### `YamaEngine.PluginSystem.PluginPermission`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:279`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件权限。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PluginId` | 281 |  |
| `PluginPermissionFlags Granted` | 282 |  |
| `PluginPermissionFlags Requested` | 283 |  |
| `List<string> AllowedPaths` | 284 |  |
| `List<string> DeniedPaths` | 285 |  |
| `List<string> AllowedDomains` | 286 |  |
| `bool HasPermission(PluginPermissionFlags flag)` | 288 |  |
| `bool RequestPermission(PluginPermissionFlags flag)` | 290 |  |
| `bool Grant(PluginPermissionFlags flag)` | 298 |  |
| `void Revoke(PluginPermissionFlags flag)` | 304 |  |
| `bool CanAccessPath(string path, bool write = false)` | 306 |  |
| `bool CanAccessNetwork(string? domain = null)` | 321 |  |

#### `YamaEngine.PluginSystem.PluginDependency`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:334`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件依赖描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PluginName` | 336 |  |
| `string VersionRangeStr` | 337 |  |
| `bool IsRequired` | 338 |  |
| `string DisplayName` | 339 |  |
| `VersionRange VersionRange` | 342 |  |
| `bool MatchesVersion(SemanticVersion version)` | 344 |  |
| `override string ToString()` | 346 |  |

#### `YamaEngine.PluginSystem.PluginInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:355`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件元数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 357 |  |
| `string VersionStr` | 358 |  |
| `string Description` | 359 |  |
| `string Author` | 360 |  |
| `string Website` | 361 |  |
| `string License` | 362 |  |
| `List<PluginDependency> Dependencies` | 363 |  |
| `List<string> Conflicts` | 364 |  |
| `List<string> Tags` | 365 |  |
| `int LoadPriority` | 366 |  |
| `string EngineCompatVersion` | 367 |  |
| `PluginLoadPhase LoadPhase` | 368 |  |
| `PluginPermissionFlags RequiredPermissions` | 369 |  |
| `SemanticVersion Version` | 372 |  |
| `VersionRange EngineCompatRange` | 375 |  |
| `bool IsCompatibleWithEngine(SemanticVersion engineVersion)` | 377 |  |
| `override string ToString()` | 380 |  |

#### `YamaEngine.PluginSystem.PluginDescriptor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:388`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件描述符 (从 .plugin.json 解析)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PluginInfo Info` | 398 |  |
| `string PluginPath` | 399 |  |
| `string EntryDll` | 400 |  |
| `string EntryClass` | 401 |  |
| `string AssetsPath` | 402 |  |
| `string ConfigPath` | 403 |  |
| `Dictionary<string, object> DefaultConfig` | 404 |  |
| `bool IsBuiltIn` | 405 |  |
| `bool IsEnabled` | 406 |  |
| `bool IsCollectible` | 407 |  |
| `string PluginId` | 408 |  |
| `string FullDllPath` | 411 |  |
| `string FullAssetsPath` | 416 |  |
| `string FullConfigPath` | 421 |  |
| `static PluginDescriptor LoadFromFile(string path)` | 426 | summary>从 .plugin.json 文件加载描述符。</summary> |
| `void SaveToFile(string? path = null)` | 443 | summary>保存描述符到 .plugin.json。</summary> |
| `static bool TryLoadFromFile(string path, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out PluginDescriptor? descriptor)` | 451 | summary>尝试加载描述符 (不抛异常)。</summary> |

#### `YamaEngine.PluginSystem.PluginConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:469`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件配置 (独立 / 持久化 / 热重载)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PluginId` | 477 |  |
| `bool AutoReload` | 478 |  |
| `event Action<PluginConfig>? OnReloaded` | 479 |  |
| `PluginConfig(string pluginId, string? filePath = null, Dictionary<string, object>? defaults = null)` | 481 |  |
| `T Get<T>(string key, T defaultValue = default!)` | 490 |  |
| `void Set<T>(string key, T? value)` | 505 |  |
| `bool Has(string key)` | 510 |  |
| `bool Remove(string key)` | 512 |  |
| `IEnumerable<string> GetKeys()` | 514 |  |
| `void Load()` | 516 |  |
| `void Save()` | 546 |  |
| `void StartWatching()` | 567 |  |
| `void StopWatching()` | 581 |  |
| `bool Validate<T>(string key, Func<T, bool> validator)` | 591 |  |
| `void SetDefaults(Dictionary<string, object> defaults)` | 597 |  |

#### `YamaEngine.PluginSystem.PluginLogger`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:609`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件专属日志。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PluginId` | 611 |  |
| `PluginLogLevel Level` | 612 |  |
| `string LogDirectory` | 613 |  |
| `bool LogToFile` | 614 |  |
| `bool LogToConsole` | 615 |  |
| `PluginLogger(string pluginId, string? logDir = null)` | 622 |  |
| `void Trace(string msg)` | 647 |  |
| `void Debug(string msg)` | 648 |  |
| `void Info(string msg)` | 649 |  |
| `void Warning(string msg)` | 650 |  |
| `void Warning(string msg, Exception ex)` | 651 |  |
| `void Error(string msg)` | 652 |  |
| `void Error(string msg, Exception ex)` | 653 |  |
| `void Fatal(string msg)` | 654 |  |
| `void Fatal(string msg, Exception ex)` | 655 |  |
| `void Write(PluginLogLevel level, string message)` | 657 |  |
| `void AddLevelFilter(PluginLogLevel level)` | 691 |  |
| `void RemoveLevelFilter(PluginLogLevel level)` | 692 |  |
| `void ClearLevelFilter()` | 693 |  |
| `void Dispose()` | 695 |  |

#### `YamaEngine.PluginSystem.IPlugin`

- 类别：`public interface`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:706`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件接口。</summary>

#### `YamaEngine.PluginSystem.PluginContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:722`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件运行时上下文。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PluginDescriptor Descriptor` | 724 |  |
| `PluginConfig? Config` | 725 |  |
| `PluginLogger? Logger` | 726 |  |
| `PluginPermission? Permission` | 727 |  |
| `PluginLoadContext? LoadContext` | 728 |  |
| `PluginManager? Manager` | 729 |  |
| `T? GetService<T>() where T : class` | 732 |  |
| `object? GetService(Type serviceType)` | 733 |  |
| `void Subscribe<T>(Action<T> handler) where T : PluginEvent` | 736 |  |
| `void Publish<T>(T evt) where T : PluginEvent` | 738 |  |
| `PluginContext(PluginDescriptor descriptor)` | 741 |  |

#### `YamaEngine.PluginSystem.PluginBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:748`
- 继承/泛型尾缀：`: IPlugin`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件基类。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract PluginInfo Info` | 750 |  |
| `PluginState State` | 751 |  |
| `PluginDescriptor? Descriptor` | 752 |  |
| `PluginContext? Context` | 754 |  |
| `PluginConfig Config` | 755 |  |
| `PluginLogger Logger` | 756 |  |
| `PluginPermission Permission` | 757 |  |
| `virtual void OnLoad(PluginContext context)` | 762 |  |
| `virtual void OnUnload()` | 769 |  |
| `virtual void OnActivate()` | 776 |  |
| `virtual void OnDeactivate()` | 782 |  |
| `virtual void OnUpdate(float deltaTime)` | 788 |  |
| `void LogInfo(string msg)` | 795 |  |
| `void LogWarning(string msg)` | 796 |  |
| `void LogError(string msg)` | 797 |  |
| `void LogError(string msg, Exception ex)` | 798 |  |
| `TimeSpan GetAccumulatedTime()` | 800 |  |
| `int GetUpdateCount()` | 801 |  |

#### `YamaEngine.PluginSystem.PluginLoadContext`

- 类别：`public class`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:809`
- 继承/泛型尾缀：`: AssemblyLoadContext`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件加载上下文 (AssemblyLoadContext 隔离 / 可卸载)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PluginPath` | 815 |  |
| `bool IsCollectible` | 816 |  |
| `List<Assembly> LoadedAssemblies` | 817 |  |
| `PluginLoadContext(string pluginPath, bool isCollectible = true)` | 819 |  |
| `void AddProbingPath(string path)` | 832 |  |
| `override Assembly Load(AssemblyName assemblyName)` | 838 |  |
| `override IntPtr LoadUnmanagedDll(string unmanagedDllName)` | 865 |  |
| `Assembly LoadPluginAssembly(string assemblyPath)` | 873 |  |
| `bool TryUnload()` | 884 | summary>尝试卸载 (仅 collectible 上下文)。</summary> |

#### `YamaEngine.PluginSystem.LoadedPlugin`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:901`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>已加载的插件实例容器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PluginDescriptor Descriptor` | 903 |  |
| `IPlugin? Instance` | 904 |  |
| `PluginContext? Context` | 905 |  |
| `PluginLoadContext? LoadContext` | 906 |  |
| `PluginState State` | 907 |  |
| `Assembly? Assembly` | 908 |  |
| `DateTime LoadTime` | 909 |  |
| `List<string> LoadErrors` | 910 |  |
| `WeakReference? UnloadReference` | 911 |  |
| `override string ToString()` | 913 |  |

#### `YamaEngine.PluginSystem.PluginManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginCoreSystem.cs:921`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：37
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件管理器 (单例)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PluginManager Instance` | 925 |  |
| `SemanticVersion EngineVersion` | 934 |  |
| `PluginEventBus? EventBus` | 937 |  |
| `PluginServiceRegistry? ServiceRegistry` | 938 |  |
| `string PluginsRootDirectory` | 941 |  |
| `string UserPluginsDirectory` | 942 |  |
| `string BuiltInPluginsDirectory` | 943 |  |
| `bool AutoDiscoverOnStartup` | 944 |  |
| `bool EnablePluginSandbox` | 945 |  |
| `event Action<IPlugin>? OnPluginLoaded` | 951 |  |
| `event Action<IPlugin>? OnPluginUnloaded` | 952 |  |
| `event Action<IPlugin>? OnPluginActivated` | 953 |  |
| `event Action<IPlugin>? OnPluginDeactivated` | 954 |  |
| `event Action<string, Exception>? OnPluginError` | 955 |  |
| `void AddSearchPath(string path)` | 967 | summary>添加搜索路径。</summary> |
| `List<PluginDescriptor> DiscoverPlugins()` | 974 | summary>发现所有可用插件。</summary> |
| `IReadOnlyDictionary<string, PluginDescriptor> GetDiscoveredPlugins()` | 1027 | summary>获取所有已发现的插件描述符。</summary> |
| `List<PluginDescriptor> ResolveDependencies(List<PluginDescriptor> descriptors)` | 1034 | summary>解析依赖关系，返回拓扑排序后的加载顺序。</summary> |
| `List<string> DetectConflicts(List<PluginDescriptor> descriptors)` | 1109 | summary>检测冲突。</summary> |
| `void LoadAll(PluginLoadPhase phase = PluginLoadPhase.PostEngine)` | 1130 | summary>加载所有已发现的插件 (按依赖顺序)。</summary> |
| `bool LoadPlugin(PluginDescriptor descriptor)` | 1147 | summary>加载单个插件。</summary> |
| `bool UnloadPlugin(string pluginId)` | 1260 | summary>卸载插件。</summary> |
| `bool ReloadPlugin(string pluginId)` | 1317 | summary>重新加载插件。</summary> |
| `bool EnablePlugin(string pluginId)` | 1348 | summary>启用插件。</summary> |
| `bool DisablePlugin(string pluginId)` | 1370 | summary>禁用插件。</summary> |
| `void UpdateAll(float deltaTime)` | 1387 | summary>更新所有活跃插件。</summary> |
| `IPlugin? GetPlugin(string pluginId)` | 1409 | summary>获取已加载的插件。</summary> |
| `IEnumerable<IPlugin> GetLoadedPlugins()` | 1415 | summary>获取所有已加载插件。</summary> |
| `PluginState GetPluginState(string pluginId)` | 1419 | summary>获取插件状态。</summary> |
| `bool IsLoaded(string pluginId)` | 1425 | summary>插件是否已加载。</summary> |
| `bool IsActive(string pluginId)` | 1428 | summary>插件是否处于活跃状态。</summary> |
| `int LoadedCount` | 1432 | summary>获取插件数量。</summary> |
| `int DiscoveredCount` | 1433 |  |
| `T? GetService<T>() where T : class` | 1440 | summary>获取服务。</summary> |
| `object? GetService(Type serviceType)` | 1446 | summary>获取服务。</summary> |
| `void RegisterService<TInterface, TImplementation>(TImplementation? instance = null)` | 1452 | summary>注册服务。</summary> |
| `void UnloadAll()` | 1463 | summary>卸载所有插件。</summary> |

### 源文件 `YamaEngine/PluginSystem/PluginEventSystem.cs`

该文件 728 行；下列 27 个类型声明。
文件级 using（8）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `System.Numerics`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.PluginSystem.EventPriority`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>事件处理器优先级。</summary>

#### `YamaEngine.PluginSystem.PluginEvent`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>可取消事件基类。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsCancelled` | 53 | summary>事件是否已被取消。</summary> |
| `virtual void Cancel()` | 56 | summary>取消事件 (阻止后续处理器和引擎默认行为)。</summary> |
| `void Uncancel()` | 59 | summary>恢复事件。</summary> |
| `virtual string EventName` | 62 | summary>事件名称。</summary> |
| `DateTime Timestamp` | 65 | summary>事件时间戳。</summary> |
| `string? SourcePluginId` | 68 | summary>事件来源插件ID。</summary> |
| `override string ToString()` | 70 |  |

#### `YamaEngine.PluginSystem.EngineInitEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:80`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>引擎初始化事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SemanticVersion? EngineVersion` | 82 |  |
| `string? CommandLine` | 83 |  |

#### `YamaEngine.PluginSystem.EngineShutdownEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:87`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>引擎关闭事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TimeSpan Uptime` | 89 |  |

#### `YamaEngine.PluginSystem.WorldLoadEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:93`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>世界加载事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? WorldName` | 95 |  |
| `string? WorldPath` | 96 |  |

#### `YamaEngine.PluginSystem.WorldUnloadEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:100`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>世界卸载事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? WorldName` | 102 |  |

#### `YamaEngine.PluginSystem.GameStartEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:110`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>游戏开始事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? GameMode` | 112 |  |
| `string? MapName` | 113 |  |

#### `YamaEngine.PluginSystem.GameEndEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:117`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>游戏结束事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Result` | 119 |  |
| `TimeSpan Duration` | 120 |  |

#### `YamaEngine.PluginSystem.PlayerJoinEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:124`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>玩家加入事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? PlayerName` | 126 |  |
| `ulong PlayerId` | 127 |  |

#### `YamaEngine.PluginSystem.PlayerLeaveEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:131`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>玩家离开事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? PlayerName` | 133 |  |
| `ulong PlayerId` | 134 |  |
| `string? Reason` | 135 |  |

#### `YamaEngine.PluginSystem.ActorSpawnEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:139`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>Actor 生成事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? ActorType` | 141 |  |
| `Vector3 Position` | 142 |  |
| `Vector3 Rotation` | 143 |  |
| `ulong ActorId` | 144 |  |

#### `YamaEngine.PluginSystem.ActorDestroyEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:148`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>Actor 销毁事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong ActorId` | 150 |  |
| `string? ActorType` | 151 |  |

#### `YamaEngine.PluginSystem.PreRenderEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:159`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>渲染前事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DeltaTime` | 161 |  |
| `Matrix4x4 ViewMatrix` | 162 |  |
| `Matrix4x4 ProjectionMatrix` | 163 |  |

#### `YamaEngine.PluginSystem.PostRenderEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:167`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>渲染后事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DeltaTime` | 169 |  |
| `float FrameTime` | 170 |  |

#### `YamaEngine.PluginSystem.RenderUIEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:174`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>UI 渲染事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DeltaTime` | 176 |  |

#### `YamaEngine.PluginSystem.RenderDebugEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:180`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>调试渲染事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DeltaTime` | 182 |  |

#### `YamaEngine.PluginSystem.KeyPressEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:190`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>按键事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int KeyCode` | 192 |  |
| `bool IsRepeat` | 193 |  |
| `float DeltaTime` | 194 |  |

#### `YamaEngine.PluginSystem.MouseClickEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:198`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>鼠标点击事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Button` | 200 |  |
| `Vector2 Position` | 201 |  |
| `int ClickCount` | 202 |  |

#### `YamaEngine.PluginSystem.ActionTriggeredEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:206`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>动作触发事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? ActionName` | 208 |  |
| `float Value` | 209 |  |

#### `YamaEngine.PluginSystem.AssetLoadedEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:217`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>资产加载事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? AssetPath` | 219 |  |
| `string? AssetType` | 220 |  |
| `string? PluginId` | 221 |  |

#### `YamaEngine.PluginSystem.AssetUnloadedEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:225`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>资产卸载事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? AssetPath` | 227 |  |

#### `YamaEngine.PluginSystem.AssetReloadedEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:231`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>资产重载事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? AssetPath` | 233 |  |
| `string? OldVersion` | 234 |  |
| `string? NewVersion` | 235 |  |

#### `YamaEngine.PluginSystem.CustomEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:243`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>通用自定义事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `new string? EventName` | 245 |  |
| `Dictionary<string, object?> Data` | 246 |  |
| `T? GetData<T>(string key)` | 248 |  |
| `void SetData<T>(string key, T value)` | 258 |  |

#### `YamaEngine.PluginSystem.MessageEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:262`
- 继承/泛型尾缀：`: PluginEvent`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>消息事件 (插件间消息传递)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? TargetPluginId` | 264 |  |
| `string? Message` | 265 |  |
| `object? Payload` | 266 |  |

#### `YamaEngine.PluginSystem.EventHandlerRegistration`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:276`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>事件处理器注册信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Delegate Handler` | 278 |  |
| `string? PluginId` | 279 |  |
| `EventPriority Priority` | 280 |  |
| `Func<PluginEvent, bool>? Filter` | 281 |  |
| `bool IsAsync` | 282 |  |
| `DateTime RegisteredTime` | 283 |  |
| `long InvokeCount` | 284 |  |
| `TimeSpan TotalInvokeTime` | 285 |  |
| `Exception? LastException` | 286 |  |

#### `YamaEngine.PluginSystem.EventHistoryEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:294`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>事件历史记录。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? EventName` | 296 |  |
| `DateTime Timestamp` | 297 |  |
| `string? SourcePluginId` | 298 |  |
| `bool WasCancelled` | 299 |  |
| `int HandlerCount` | 300 |  |
| `TimeSpan TotalHandleTime` | 301 |  |
| `List<string> HandlerPluginIds` | 302 |  |
| `List<Exception> Exceptions` | 303 |  |

#### `YamaEngine.PluginSystem.PluginEventBus`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginEventSystem.cs:311`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>跨插件事件总线。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PluginEventBus Instance` | 315 |  |
| `int MaxHistorySize` | 324 |  |
| `bool EnableHistory` | 335 |  |
| `bool EnableProfiling` | 336 |  |
| `bool CaptureExceptions` | 337 |  |
| `bool IsAsyncProcessing` | 338 |  |
| `event Action<PluginEvent>? OnEventPublished` | 341 |  |
| `event Action<PluginEvent, Exception>? OnHandlerException` | 342 |  |
| `void Subscribe<T>(Action<T> handler, string? pluginId = null, EventPriority priority = EventPriority.Normal)` | 349 | summary>注册事件处理器。</summary> |
| `void Subscribe<T>(Action<T> handler, string? pluginId, EventPriority priority, Func<T, bool>? filter)` | 356 | summary>注册带过滤器的事件处理器。</summary> |
| `void SubscribeAsync<T>(Func<T, Task> handler, string? pluginId = null, EventPriority priority = EventPriority.Normal)` | 384 | summary>注册异步事件处理器。</summary> |
| `void UnsubscribeAll(string pluginId)` | 411 | summary>注销插件的所有事件处理器。</summary> |
| `void Unsubscribe<T>(string? pluginId = null) where T : PluginEvent` | 424 | summary>注销特定事件的所有处理器。</summary> |
| `void Unsubscribe<T>(Action<T> handler) where T : PluginEvent` | 440 | summary>注销单个处理器。</summary> |
| `void Publish<T>(T evt) where T : PluginEvent` | 457 | summary>同步发布事件。</summary> |
| `void PublishAsync<T>(T evt) where T : PluginEvent` | 544 | summary>异步发布事件。</summary> |
| `void Broadcast<T>(T evt) where T : PluginEvent` | 550 | summary>广播事件 (所有处理器)。</summary> |
| `void Send<T>(T evt, string targetPluginId) where T : PluginEvent` | 556 | summary>定向发布事件 (仅指定插件)。</summary> |
| `void SendMessage(string targetPluginId, string message, object? payload = null, string? sourcePluginId = null)` | 591 | summary>发送消息给指定插件。</summary> |
| `void StartAsyncProcessing()` | 608 | summary>启动异步事件处理。</summary> |
| `void StopAsyncProcessing()` | 634 | summary>停止异步事件处理。</summary> |
| `IReadOnlyList<EventHistoryEntry> GetHistory(int count = 100)` | 653 | summary>获取事件历史。</summary> |
| `Dictionary<string, (int Count, TimeSpan TotalTime)> GetEventStats()` | 659 | summary>获取事件统计。</summary> |
| `Dictionary<string, (long InvokeCount, TimeSpan TotalTime, Exception? LastException)> GetHandlerStats()` | 673 | summary>获取处理器统计。</summary> |
| `void ClearHistory()` | 691 | summary>清除历史。</summary> |
| `List<Type> GetRegisteredEventTypes()` | 701 | summary>获取已注册的事件类型。</summary> |
| `int GetHandlerCount<T>() where T : PluginEvent` | 707 | summary>获取事件处理器数量。</summary> |
| `int GetPluginHandlerCount(string pluginId)` | 713 | summary>获取插件注册的事件处理器数量。</summary> |

### 源文件 `YamaEngine/PluginSystem/PluginMarketSystem.cs`

该文件 1073 行；下列 13 个类型声明。
文件级 using（11）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Net.Http`, `System.Numerics`, `System.Text.Json`, `System.Text.Json.Serialization`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.PluginSystem.MarketSourceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/PluginMarketSystem.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>市场源类型。</summary>

#### `YamaEngine.PluginSystem.MarketSortMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/PluginMarketSystem.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>搜索排序方式。</summary>

#### `YamaEngine.PluginSystem.DownloadState`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/PluginMarketSystem.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>下载状态。</summary>

#### `YamaEngine.PluginSystem.ReviewStatus`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/PluginMarketSystem.cs:68`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>审核状态。</summary>

#### `YamaEngine.PluginSystem.MarketSource`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginMarketSystem.cs:82`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>市场源。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SourceId` | 84 |  |
| `string Name` | 85 |  |
| `MarketSourceType Type` | 86 |  |
| `string BaseUrl` | 87 |  |
| `string ApiKey` | 88 |  |
| `bool IsEnabled` | 89 |  |
| `bool RequiresAuthentication` | 90 |  |
| `int Priority` | 91 |  |
| `string LocalPath` | 94 |  |
| `override string ToString()` | 96 |  |

#### `YamaEngine.PluginSystem.MarketPluginInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginMarketSystem.cs:104`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>市场中的插件信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PluginId` | 106 |  |
| `string Name` | 107 |  |
| `string Author` | 108 |  |
| `string Description` | 109 |  |
| `string VersionStr` | 110 |  |
| `string Category` | 111 |  |
| `List<string> Tags` | 112 |  |
| `List<string> Screenshots` | 113 |  |
| `List<string> Videos` | 114 |  |
| `string IconUrl` | 115 |  |
| `string DownloadUrl` | 116 |  |
| `long DownloadSize` | 117 |  |
| `long DownloadCount` | 118 |  |
| `double Rating` | 119 |  |
| `int RatingCount` | 120 |  |
| `DateTime CreatedDate` | 121 |  |
| `DateTime UpdatedDate` | 122 |  |
| `string License` | 123 |  |
| `string Homepage` | 124 |  |
| `string SourceId` | 125 |  |
| `List<string> Dependencies` | 126 |  |
| `List<PluginVersionHistory> VersionHistory` | 127 |  |
| `string Changelog` | 128 |  |
| `ReviewStatus ReviewStatus` | 129 |  |
| `string EngineCompatVersion` | 130 |  |
| `SemanticVersion Version` | 133 |  |
| `override string ToString()` | 135 |  |

#### `YamaEngine.PluginSystem.PluginVersionHistory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginMarketSystem.cs:139`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>版本历史记录。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Version` | 141 |  |
| `DateTime ReleaseDate` | 142 |  |
| `string? Changelog` | 143 |  |
| `long DownloadCount` | 144 |  |
| `string? DownloadUrl` | 145 |  |
| `override string ToString()` | 147 |  |

#### `YamaEngine.PluginSystem.MarketSearchRequest`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginMarketSystem.cs:155`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>搜索请求。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Query` | 157 |  |
| `List<string> Tags` | 158 |  |
| `string? Category` | 159 |  |
| `string? Author` | 160 |  |
| `MarketSortMode SortMode` | 161 |  |
| `int Page` | 162 |  |
| `int PageSize` | 163 |  |
| `double MinRating` | 164 |  |
| `string? EngineCompatVersion` | 165 |  |
| `List<string> SourceIds` | 166 |  |
| `override string ToString()` | 168 |  |

#### `YamaEngine.PluginSystem.MarketSearchResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginMarketSystem.cs:173`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>搜索结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<MarketPluginInfo> Plugins` | 175 |  |
| `int TotalCount` | 176 |  |
| `int Page` | 177 |  |
| `int PageSize` | 178 |  |
| `int TotalPages` | 179 |  |
| `TimeSpan SearchTime` | 180 |  |
| `string? CacheKey` | 181 |  |
| `bool HasMore` | 183 |  |
| `override string ToString()` | 185 |  |

#### `YamaEngine.PluginSystem.DownloadTask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginMarketSystem.cs:194`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>下载任务。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TaskId` | 196 |  |
| `string PluginId` | 197 |  |
| `string PluginName` | 198 |  |
| `string? DownloadUrl` | 199 |  |
| `string LocalPath` | 200 |  |
| `long TotalBytes` | 201 |  |
| `long DownloadedBytes` | 202 |  |
| `DownloadState State` | 203 |  |
| `DateTime StartTime` | 204 |  |
| `DateTime? CompleteTime` | 205 |  |
| `string? ErrorMessage` | 206 |  |
| `string? Checksum` | 207 |  |
| `string? SourceId` | 208 |  |
| `double Progress` | 211 |  |
| `double SpeedBytesPerSec` | 214 |  |
| `TimeSpan? EstimatedTimeRemaining` | 217 |  |
| `override string ToString()` | 222 |  |

#### `YamaEngine.PluginSystem.PluginReview`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginMarketSystem.cs:231`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件评论。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ReviewId` | 233 |  |
| `string PluginId` | 234 |  |
| `string Author` | 235 |  |
| `string? AuthorId` | 236 |  |
| `double Rating` | 237 |  |
| `string? Title` | 238 |  |
| `string? Content` | 239 |  |
| `DateTime CreatedDate` | 240 |  |
| `DateTime? EditedDate` | 241 |  |
| `int HelpfulCount` | 242 |  |
| `int ReportCount` | 243 |  |
| `ReviewStatus Status` | 244 |  |
| `List<PluginReview> Replies` | 245 |  |
| `string? ParentReviewId` | 246 |  |
| `override string ToString()` | 248 |  |

#### `YamaEngine.PluginSystem.MarketCacheEntry`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginMarketSystem.cs:256`
- 继承/泛型尾缀：`<T>`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>市场缓存项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `T Data` | 258 |  |
| `DateTime CachedTime` | 259 |  |
| `TimeSpan Expiry` | 260 |  |
| `bool IsExpired` | 262 |  |

#### `YamaEngine.PluginSystem.PluginMarket`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginMarketSystem.cs:270`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：43
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件市场客户端。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PluginMarket Instance` | 274 |  |
| `string DownloadDirectory` | 298 |  |
| `string CacheDirectory` | 299 |  |
| `bool EnableCache` | 300 |  |
| `TimeSpan CacheExpiry` | 301 |  |
| `bool AutoInstallDependencies` | 302 |  |
| `bool AutoUpdate` | 303 |  |
| `int MaxConcurrentDownloads` | 304 |  |
| `event Action<DownloadTask>? OnDownloadStarted` | 307 |  |
| `event Action<DownloadTask>? OnDownloadProgress` | 308 |  |
| `event Action<DownloadTask>? OnDownloadCompleted` | 309 |  |
| `event Action<DownloadTask, string>? OnDownloadFailed` | 310 |  |
| `event Action<MarketPluginInfo>? OnUpdateAvailable` | 311 |  |
| `event Action<MarketSearchResult>? OnSearchCompleted` | 312 |  |
| `event Action<PluginReview>? OnReviewSubmitted` | 313 |  |
| `int TotalDownloads` | 316 |  |
| `int CompletedDownloads` | 317 |  |
| `int FailedDownloads` | 318 |  |
| `void AddSource(MarketSource source)` | 341 | summary>添加市场源。</summary> |
| `bool RemoveSource(string sourceId)` | 356 | summary>移除市场源。</summary> |
| `IReadOnlyList<MarketSource> GetSources()` | 372 | summary>获取所有市场源。</summary> |
| `List<MarketSource> GetEnabledSources()` | 378 | summary>获取启用的市场源。</summary> |
| `async Task<MarketSearchResult> SearchAsync(MarketSearchRequest request)` | 388 | summary>搜索插件。</summary> |
| `async Task<MarketPluginInfo?> GetPluginDetailsAsync(string pluginId)` | 552 | summary>获取插件详情。</summary> |
| `async Task<DownloadTask?> DownloadAsync(string pluginId, string? downloadUrl = null, long expectedSize = 0, string? checksum = null)` | 607 | summary>下载插件。</summary> |
| `bool CancelDownload(string taskId)` | 774 | summary>取消下载。</summary> |
| `IEnumerable<DownloadTask> GetAllDownloads()` | 788 | summary>获取所有下载任务。</summary> |
| `IEnumerable<DownloadTask> GetActiveDownloads()` | 791 | summary>获取活跃下载。</summary> |
| `async Task<List<MarketPluginInfo>> CheckUpdatesAsync()` | 799 | summary>检查更新。</summary> |
| `async Task<bool> UpdatePluginAsync(string pluginId)` | 833 | summary>更新插件。</summary> |
| `bool RollbackPlugin(string pluginId)` | 848 | summary>回滚到上一版本。</summary> |
| `List<PluginReview> GetReviews(string pluginId)` | 860 | summary>获取插件评论。</summary> |
| `bool SubmitReview(PluginReview review)` | 868 | summary>提交评论。</summary> |
| `bool ReportReview(string reviewId, string reason)` | 880 | summary>举报评论。</summary> |
| `bool ReplyToReview(string parentReviewId, PluginReview reply)` | 898 | summary>回复评论。</summary> |
| `bool ModerateReview(string reviewId, ReviewStatus status)` | 914 | summary>审核评论。</summary> |
| `double CalculateRating(string pluginId)` | 930 | summary>计算插件评分。</summary> |
| `async Task<bool> UploadPluginAsync(string pluginId, string archivePath, string? changelog = null, ReviewStatus requestedStatus = ReviewStatus.Pending)` | 943 | summary>上传插件到市场。</summary> |
| `void ClearSearchCache()` | 1002 | summary>清除搜索缓存。</summary> |
| `void ClearDetailCache()` | 1009 | summary>清除详情缓存。</summary> |
| `void ClearAllCache()` | 1016 | summary>清除所有缓存。</summary> |
| `async Task<byte[]?> GetImageAsync(string imageUrl)` | 1025 | summary>获取图片 (带缓存)。</summary> |
| `string GetStats()` | 1063 | summary>获取统计信息。</summary> |

### 源文件 `YamaEngine/PluginSystem/PluginServiceSystem.cs`

该文件 856 行；下列 17 个类型声明。
文件级 using（7）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Reflection`, `System.Threading`

#### `YamaEngine.PluginSystem.IService`

- 类别：`public interface`
- 声明位置：`YamaEngine/PluginSystem/PluginServiceSystem.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>服务接口。</summary>

#### `YamaEngine.PluginSystem.IService`

- 类别：`public interface`
- 声明位置：`YamaEngine/PluginSystem/PluginServiceSystem.cs:41`
- 继承/泛型尾缀：`<T> : IService where T : class`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>服务接口 (泛型)。</summary>

#### `YamaEngine.PluginSystem.ServiceLifetime`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/PluginServiceSystem.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>服务生命周期。</summary>

#### `YamaEngine.PluginSystem.ServiceDescriptor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginServiceSystem.cs:63`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>服务描述符。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Type ServiceType` | 65 |  |
| `Type? ImplementationType` | 66 |  |
| `object? Instance` | 67 |  |
| `Func<IServiceProvider, object>? Factory` | 68 |  |
| `ServiceLifetime Lifetime` | 69 |  |
| `string? PluginId` | 70 |  |
| `int Priority` | 71 |  |
| `bool IsInitialized` | 72 |  |
| `override string ToString()` | 74 |  |

#### `YamaEngine.PluginSystem.ServiceOverrideRecord`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginServiceSystem.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>服务覆盖记录。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Type ServiceType` | 85 |  |
| `string? OriginalPluginId` | 86 |  |
| `string? OverridePluginId` | 87 |  |
| `DateTime OverrideTime` | 88 |  |
| `override string ToString()` | 90 |  |

#### `YamaEngine.PluginSystem.ILogService`

- 类别：`public interface`
- 声明位置：`YamaEngine/PluginSystem/PluginServiceSystem.cs:99`
- 继承/泛型尾缀：`: IService`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>日志服务接口。</summary>

#### `YamaEngine.PluginSystem.IConfigService`

- 类别：`public interface`
- 声明位置：`YamaEngine/PluginSystem/PluginServiceSystem.cs:105`
- 继承/泛型尾缀：`: IService`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>配置服务接口。</summary>

#### `YamaEngine.PluginSystem.IEventService`

- 类别：`public interface`
- 声明位置：`YamaEngine/PluginSystem/PluginServiceSystem.cs:113`
- 继承/泛型尾缀：`: IService`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>事件服务接口。</summary>

#### `YamaEngine.PluginSystem.IAssetService`

- 类别：`public interface`
- 声明位置：`YamaEngine/PluginSystem/PluginServiceSystem.cs:120`
- 继承/泛型尾缀：`: IService`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>资产服务接口。</summary>

#### `YamaEngine.PluginSystem.INetworkService`

- 类别：`public interface`
- 声明位置：`YamaEngine/PluginSystem/PluginServiceSystem.cs:128`
- 继承/泛型尾缀：`: IService`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>网络服务接口。</summary>

#### `YamaEngine.PluginSystem.ISaveService`

- 类别：`public interface`
- 声明位置：`YamaEngine/PluginSystem/PluginServiceSystem.cs:136`
- 继承/泛型尾缀：`: IService`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>存档服务接口。</summary>

#### `YamaEngine.PluginSystem.LogService`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginServiceSystem.cs:148`
- 继承/泛型尾缀：`: ILogService`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>内置日志服务。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ServiceName` | 150 |  |
| `void Initialize()` | 152 |  |
| `void Shutdown()` | 153 |  |
| `void Log(PluginLogLevel level, string message, string? pluginId = null)` | 155 |  |

#### `YamaEngine.PluginSystem.ConfigService`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginServiceSystem.cs:163`
- 继承/泛型尾缀：`: IConfigService`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>内置配置服务。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ServiceName` | 165 |  |
| `void Initialize()` | 168 |  |
| `void Shutdown()` | 169 |  |
| `T GetConfig<T>(string pluginId, string key, T defaultValue = default!)` | 171 |  |
| `void SetConfig<T>(string pluginId, string key, T value)` | 178 |  |
| `void SaveConfig(string pluginId)` | 184 |  |

#### `YamaEngine.PluginSystem.EventService`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginServiceSystem.cs:192`
- 继承/泛型尾缀：`: IEventService`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>内置事件服务。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ServiceName` | 194 |  |
| `void Initialize()` | 196 |  |
| `void Shutdown()` | 197 |  |
| `void Publish<T>(T evt) where T : PluginEvent` | 199 |  |
| `void Subscribe<T>(Action<T> handler, string? pluginId = null, EventPriority priority = EventPriority.Normal) where T : PluginEvent` | 202 |  |

#### `YamaEngine.PluginSystem.AssetService`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginServiceSystem.cs:207`
- 继承/泛型尾缀：`: IAssetService`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>内置资产服务。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ServiceName` | 209 |  |
| `void Initialize()` | 211 |  |
| `void Shutdown()` | 212 |  |
| `byte[] LoadAsset(string path)` | 214 |  |
| `string LoadAssetText(string path)` | 215 |  |
| `bool AssetExists(string path)` | 216 |  |

#### `YamaEngine.PluginSystem.PluginServiceRegistry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginServiceSystem.cs:224`
- 继承/泛型尾缀：`: IServiceProvider`
- 公开/受保护成员：27
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>插件服务注册表 (依赖注入容器)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PluginServiceRegistry Instance` | 228 |  |
| `event Action<ServiceDescriptor>? OnServiceRegistered` | 248 |  |
| `event Action<ServiceDescriptor>? OnServiceUnregistered` | 249 |  |
| `event Action<ServiceOverrideRecord>? OnServiceOverridden` | 250 |  |
| `bool EnablePropertyInjection` | 253 |  |
| `bool EnableMethodInjection` | 254 |  |
| `void Register<TInterface, TImplementation>(TImplementation? instance = null)` | 276 | summary>注册服务 (接口→实现)。</summary> |
| `void Register<TInterface, TImplementation>(ServiceLifetime lifetime, string pluginId, int priority, TImplementation? instance = null)` | 283 | summary>注册服务 (带生命周期)。</summary> |
| `void Register<TService>(Func<IServiceProvider, TService> factory, ServiceLifetime lifetime = ServiceLifetime.Singleton, string? pluginId = null, int priority = 100)` | 300 | summary>注册服务 (带工厂)。</summary> |
| `void RegisterInstance<TService>(TService instance, string? pluginId = null, int priority = 100)` | 316 | summary>注册服务实例 (单例)。</summary> |
| `void UnregisterAll(string pluginId)` | 378 | summary>注销插件的所有服务。</summary> |
| `bool Unregister<TService>(string? pluginId = null) where TService : class` | 395 | summary>注销特定服务。</summary> |
| `T GetService<T>() where T : class` | 428 | summary>获取服务 (泛型)。</summary> |
| `object? GetService(Type serviceType)` | 434 | summary>获取服务。</summary> |
| `T GetRequiredService<T>() where T : class` | 443 | summary>获取必需服务 (不存在则抛异常)。</summary> |
| `IEnumerable<T> GetServices<T>() where T : class` | 452 | summary>获取所有实现。</summary> |
| `void RegisterFromAssembly(Assembly assembly, string pluginId, int priority = 100)` | 661 | summary>从程序集扫描并注册服务。</summary> |
| `List<Type> GetRegisteredServiceTypes()` | 703 | summary>获取所有已注册的服务类型。</summary> |
| `List<ServiceDescriptor> GetDescriptors(Type serviceType)` | 709 | summary>获取服务的所有描述符。</summary> |
| `bool IsRegistered(Type serviceType)` | 715 | summary>服务是否已注册。</summary> |
| `bool IsRegistered<TService>() where TService : class` | 721 | summary>服务是否已注册。</summary> |
| `void RegisterDependency(Type dependent, Type dependency)` | 731 | summary>注册服务依赖。</summary> |
| `List<List<Type>> DetectCircularDependencies()` | 740 | summary>检测循环依赖。</summary> |
| `List<Type> GetInitializationOrder()` | 780 | summary>获取服务依赖的初始化顺序 (拓扑排序)。</summary> |
| `IReadOnlyList<ServiceOverrideRecord> GetOverrideRecords()` | 813 | summary>获取服务覆盖记录。</summary> |
| `string? GetServiceProvider(Type serviceType)` | 816 | summary>获取服务的提供者插件。</summary> |
| `void ShutdownAll()` | 827 | summary>关闭所有服务。</summary> |

#### `YamaEngine.PluginSystem.InjectAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/PluginServiceSystem.cs:851`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`

### 源文件 `YamaEngine/PluginSystem/ScriptHotReloadSystem.cs`

该文件 1102 行；下列 13 个类型声明。
文件级 using（15）：`Microsoft.CodeAnalysis`, `Microsoft.CodeAnalysis.CSharp`, `Microsoft.CodeAnalysis.Emit`, `System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Reflection`, `System.Runtime.Loader`, `System.Text.Json`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.PluginSystem.HotReloadStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/ScriptHotReloadSystem.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>热重载策略。</summary>

#### `YamaEngine.PluginSystem.HotReloadStatus`

- 类别：`public enum`
- 声明位置：`YamaEngine/PluginSystem/ScriptHotReloadSystem.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>热重载状态。</summary>

#### `YamaEngine.PluginSystem.HotReloadOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ScriptHotReloadSystem.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>热重载选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool AutoReload` | 67 |  |
| `int DebounceMs` | 68 |  |
| `bool IgnoreTempFiles` | 69 |  |
| `bool IgnoreGeneratedFiles` | 70 |  |
| `List<string> WatchedExtensions` | 71 |  |
| `List<string> IgnoredDirectories` | 72 |  |
| `HotReloadStrategy PreferredStrategy` | 73 |  |
| `bool EnableStateMigration` | 74 |  |
| `bool StrictSafetyCheck` | 75 |  |
| `int CompileTimeoutMs` | 76 |  |
| `bool Optimize` | 77 |  |
| `string OutputDirectory` | 78 |  |
| `List<string> AdditionalReferences` | 79 |  |
| `List<string> PreprocessorSymbols` | 80 |  |

#### `YamaEngine.PluginSystem.CompileDiagnostic`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ScriptHotReloadSystem.cs:88`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>编译错误/警告。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DiagnosticSeverity Severity` | 90 |  |
| `string Id` | 91 |  |
| `string Message` | 92 |  |
| `string FilePath` | 93 |  |
| `int Line` | 94 |  |
| `int Column` | 95 |  |
| `int StartPosition` | 96 |  |
| `int EndPosition` | 97 |  |
| `bool IsError` | 99 |  |
| `bool IsWarning` | 100 |  |
| `override string ToString()` | 102 |  |

#### `YamaEngine.PluginSystem.CompileResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ScriptHotReloadSystem.cs:107`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>编译结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 109 |  |
| `byte[]? AssemblyData` | 110 |  |
| `byte[]? PdbData` | 111 |  |
| `List<CompileDiagnostic> Diagnostics` | 112 |  |
| `TimeSpan CompileTime` | 113 |  |
| `string AssemblyName` | 114 |  |
| `List<string> SourceFiles` | 115 |  |
| `IEnumerable<CompileDiagnostic> Errors` | 117 |  |
| `IEnumerable<CompileDiagnostic> Warnings` | 118 |  |
| `int ErrorCount` | 119 |  |
| `int WarningCount` | 120 |  |
| `string GetFormattedDiagnostics()` | 122 |  |

#### `YamaEngine.PluginSystem.FileChangeInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ScriptHotReloadSystem.cs:133`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>文件变更信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FilePath` | 135 |  |
| `WatcherChangeTypes ChangeType` | 136 |  |
| `DateTime Timestamp` | 137 |  |
| `string? OldPath` | 138 |  |
| `override string ToString()` | 140 |  |

#### `YamaEngine.PluginSystem.FieldMapping`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ScriptHotReloadSystem.cs:148`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>字段映射信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string OldFieldName` | 150 |  |
| `string NewFieldName` | 151 |  |
| `Type? OldType` | 152 |  |
| `Type? NewType` | 153 |  |
| `Func<object, object>? Converter` | 154 |  |

#### `YamaEngine.PluginSystem.StateMigrator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ScriptHotReloadSystem.cs:158`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>状态迁移器 (旧对象→新对象状态迁移)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void RegisterFieldMapping(string typeName, FieldMapping mapping)` | 165 | summary>注册字段映射。</summary> |
| `void RegisterCustomMigrator(string typeName, Func<object, object, object> migrator)` | 173 | summary>注册自定义迁移回调。</summary> |
| `void MigrateState(object oldInstance, object newInstance)` | 179 | summary>迁移状态。</summary> |
| `void MigrateAllInstances<T>(List<T> oldInstances, Func<T> newInstanceFactory)` | 258 | summary>迁移所有实例。</summary> |
| `void ClearMappings()` | 272 | summary>清除映射。</summary> |

#### `YamaEngine.PluginSystem.BeforeReloadEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ScriptHotReloadSystem.cs:284`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>热重载前事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> ChangedFiles` | 286 |  |
| `HotReloadStrategy Strategy` | 287 |  |
| `bool Cancel` | 288 |  |

#### `YamaEngine.PluginSystem.AfterReloadEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ScriptHotReloadSystem.cs:292`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>热重载后事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> ChangedFiles` | 294 |  |
| `HotReloadStrategy Strategy` | 295 |  |
| `bool Success` | 296 |  |
| `TimeSpan ReloadTime` | 297 |  |
| `string? ErrorMessage` | 298 |  |

#### `YamaEngine.PluginSystem.ReloadFailedEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ScriptHotReloadSystem.cs:302`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>热重载失败事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> ChangedFiles` | 304 |  |
| `string? ErrorMessage` | 305 |  |
| `CompileResult? CompileResult` | 306 |  |

#### `YamaEngine.PluginSystem.ReloadSkippedEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ScriptHotReloadSystem.cs:310`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>热重载跳过事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> ChangedFiles` | 312 |  |
| `string? Reason` | 313 |  |

#### `YamaEngine.PluginSystem.ScriptHotReloader`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/PluginSystem/ScriptHotReloadSystem.cs:321`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：33
- 命名空间：`YamaEngine.PluginSystem`
- 源码注释摘要：summary>脚本热重载管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ScriptHotReloader Instance` | 325 |  |
| `HotReloadOptions Options` | 328 |  |
| `HotReloadStatus Status` | 329 |  |
| `StateMigrator StateMigrator` | 344 |  |
| `event EventHandler<BeforeReloadEventArgs>? OnBeforeReload` | 350 |  |
| `event EventHandler<AfterReloadEventArgs>? OnAfterReload` | 351 |  |
| `event EventHandler<ReloadFailedEventArgs>? OnReloadFailed` | 352 |  |
| `event EventHandler<ReloadSkippedEventArgs>? OnReloadSkipped` | 353 |  |
| `event Action<FileChangeInfo>? OnFileChanged` | 354 |  |
| `event Action<HotReloadStatus>? OnStatusChanged` | 355 |  |
| `event Action<CompileResult>? OnCompileComplete` | 356 |  |
| `int TotalReloads` | 359 |  |
| `int SuccessfulReloads` | 360 |  |
| `int FailedReloads` | 361 |  |
| `int SkippedReloads` | 362 |  |
| `TimeSpan TotalCompileTime` | 363 |  |
| `TimeSpan TotalReloadTime` | 364 |  |
| `DateTime? LastReloadTime` | 365 |  |
| `void AddReference(string assemblyPath)` | 424 | summary>添加程序集引用。</summary> |
| `void AddReference(Assembly assembly)` | 434 | summary>添加程序集引用。</summary> |
| `void AddSourceDirectory(string directory)` | 447 | summary>添加源码监视目录。</summary> |
| `void StartWatching()` | 462 | summary>开始监视。</summary> |
| `void StopWatching()` | 569 | summary>停止监视。</summary> |
| `CompileResult Compile(List<string> sourceFiles, string? assemblyName = null)` | 590 | summary>编译源文件。</summary> |
| `CompileResult IncrementalCompile(List<string> changedFiles, string? assemblyName = null)` | 717 | summary>增量编译 (只编译变更的文件)。</summary> |
| `async Task<AfterReloadEventArgs> ReloadAsync(List<FileChangeInfo> changes)` | 770 | summary>执行热重载 (异步)。</summary> |
| `bool SafetyCheck(List<string> changedFiles)` | 999 | summary>安全检查: 确认可以安全重载。</summary> |
| `AfterReloadEventArgs TriggerReload(List<string>? files = null)` | 1032 | summary>手动触发热重载。</summary> |
| `AfterReloadEventArgs TriggerReloadForFile(string filePath)` | 1050 | summary>触发单文件热重载。</summary> |
| `Assembly? GetLoadedAssembly(string name)` | 1064 | summary>获取已加载的程序集。</summary> |
| `IReadOnlyList<string> GetSourceDirectories()` | 1068 | summary>获取所有监视目录。</summary> |
| `string GetStats()` | 1071 | summary>获取统计信息。</summary> |
| `void Cleanup()` | 1083 | summary>清理所有已加载上下文。</summary> |

