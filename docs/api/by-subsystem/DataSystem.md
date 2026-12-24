# API 参考 · DataSystem

> 源码目录 `DataSystem` 下 9 个 C# 文件、66 个类型声明、595 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 9 |
| 类型声明 | 66 |
| 公开/受保护成员 | 595 |
| 带 XML/行注释的类型 | 59 |
| 源码行数（含注释与空行） | 5916 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.DataSystem` — 66 个类型

## 类型与成员

### 源文件 `YamaEngine/DataSystem/ConfigSystem.cs`

该文件 692 行；下列 8 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text`, `System.Text.Json`

#### `YamaEngine.DataSystem.ConfigType`

- 类别：`public enum`
- 声明位置：`YamaEngine/DataSystem/ConfigSystem.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 配置类型枚举。标识配置所属的子系统。 / /summary>

#### `YamaEngine.DataSystem.ConfigFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/DataSystem/ConfigSystem.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 配置格式枚举。支持多种配置文件格式。 / /summary>

#### `YamaEngine.DataSystem.ConfigValidationRule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/ConfigSystem.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 配置验证规则。用于检查配置值的合法性。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Key` | 54 |  |
| `float? MinValue` | 55 |  |
| `float? MaxValue` | 56 |  |
| `List<string>? AllowedValues` | 57 |  |
| `string? DependsOn` | 58 |  |
| `Func<object?, bool>? CustomValidator` | 59 |  |
| `bool IsReadOnly` | 60 |  |
| `ConfigValidationRule(string key)` | 62 |  |
| `(bool isValid, string error) Validate(object? value)` | 67 |  |

#### `YamaEngine.DataSystem.GameConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/DataSystem/ConfigSystem.cs:113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 游戏配置基类。可热重载的运行时配置容器。 / 类似 UE Config + Unity ScriptableObject，提供分层配置和变更通知。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ConfigType ConfigType` | 116 | summary>配置类型</summary> |
| `string ConfigName` | 119 | summary>配置名称</summary> |
| `event Action<string, object?, object?>? OnConfigChanged` | 122 | summary>配置变更事件（参数：配置键、旧值、新值）</summary> |
| `event Action? OnConfigReloaded` | 125 | summary>配置重载事件</summary> |
| `void NotifyConfigReloaded()` | 128 | summary>触发配置重载事件（供外部 ConfigManager 调用）。</summary> |
| `readonly Dictionary<string, object?> _values = new(StringComparer.OrdinalIgnoreCase)` | 130 |  |
| `readonly Dictionary<string, ConfigValidationRule> _rules = new(StringComparer.OrdinalIgnoreCase)` | 131 |  |
| `T? Get<T>(string key, T? defaultValue = default)` | 136 | summary>获取配置值</summary> |
| `bool Set(string key, object? value)` | 148 | summary>设置配置值（带验证和事件）</summary> |
| `bool Has(string key)` | 168 | summary>判断是否存在指定键</summary> |
| `bool Remove(string key)` | 171 | summary>移除配置键</summary> |
| `IEnumerable<string> GetAllKeys()` | 183 | summary>获取所有配置键</summary> |
| `void Clear()` | 186 | summary>清空所有配置</summary> |
| `void AddValidationRule(ConfigValidationRule rule)` | 189 | summary>添加验证规则</summary> |
| `int GetInt(string key, int defaultValue = 0)` | 194 |  |
| `float GetFloat(string key, float defaultValue = 0)` | 195 |  |
| `bool GetBool(string key, bool defaultValue = false)` | 196 |  |
| `string GetString(string key, string defaultValue = "")` | 197 |  |
| `Vector3 GetVector3(string key, Vector3 defaultValue = default)` | 198 |  |
| `void ImportIni(string ini)` | 203 | summary>从 INI 格式导入</summary> |
| `void ImportJson(string json)` | 219 | summary>从 JSON 格式导入</summary> |
| `void ImportFile(string filePath)` | 239 | summary>从文件导入（自动检测格式）</summary> |
| `string ExportIni()` | 250 | summary>导出为 INI 格式</summary> |
| `string ExportJson()` | 262 | summary>导出为 JSON 格式</summary> |
| `bool SaveToFile(string filePath, ConfigFormat format = ConfigFormat.Ini)` | 268 | summary>保存到文件</summary> |
| `virtual void Reload(string? filePath = null)` | 286 | summary>重载配置</summary> |

#### `YamaEngine.DataSystem.CVarDataType`

- 类别：`public enum`
- 声明位置：`YamaEngine/DataSystem/ConfigSystem.cs:312`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / CVar 类型枚举。控制台变量的数据类型。 / /summary>

#### `YamaEngine.DataSystem.CVar`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/ConfigSystem.cs:326`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 控制台变量（CVar）。运行时可通过控制台修改的配置变量。 / 持久化到用户配置文件。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 328 |  |
| `string Description` | 329 |  |
| `CVarDataType DataType` | 330 |  |
| `object DefaultValue` | 331 |  |
| `object CurrentValue` | 332 |  |
| `float? MinValue` | 333 |  |
| `float? MaxValue` | 334 |  |
| `bool IsReadOnly` | 335 |  |
| `bool PersistToUserConfig` | 336 |  |
| `string Category` | 337 |  |
| `event Action<CVar>? OnChanged` | 339 |  |
| `T GetValue<T>()` | 350 | summary>获取值（类型安全）</summary> |
| `bool SetValue(object value)` | 353 | summary>设置值（带验证）</summary> |
| `void Reset()` | 381 | summary>重置为默认值</summary> |
| `string ValueAsString()` | 384 | summary>转换为字符串</summary> |

#### `YamaEngine.DataSystem.CVarManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/ConfigSystem.cs:390`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / CVar 管理器。管理所有控制台变量的注册、查找、修改和持久化。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static CVarManager Instance` | 393 |  |
| `int Count` | 399 | summary>CVar 数量</summary> |
| `event Action<CVar>? OnCVarRegistered` | 402 | summary>CVar 注册事件</summary> |
| `event Action<CVar, object?, object?>? OnCVarChanged` | 404 | summary>CVar 变更事件</summary> |
| `CVar Register(string name, CVarDataType type, object defaultValue, string description = "")` | 409 | summary>注册一个 CVar</summary> |
| `CVar RegisterInt(string name, int defaultValue, string description = "",` | 423 | summary>注册 Int CVar</summary> |
| `CVar RegisterFloat(string name, float defaultValue, string description = "",` | 433 | summary>注册 Float CVar</summary> |
| `CVar RegisterBool(string name, bool defaultValue, string description = "")` | 443 | summary>注册 Bool CVar</summary> |
| `CVar RegisterString(string name, string defaultValue, string description = "")` | 449 | summary>注册 String CVar</summary> |
| `CVar RegisterVector3(string name, Vector3 defaultValue, string description = "")` | 455 | summary>注册 Vector3 CVar</summary> |
| `CVar RegisterColor(string name, Vector4 defaultValue, string description = "")` | 461 | summary>注册 Color CVar</summary> |
| `CVar? GetCVar(string name)` | 467 | summary>获取 CVar</summary> |
| `T GetCVarValue<T>(string name, T defaultValue = default)` | 471 | summary>获取 CVar 值</summary> |
| `bool SetCVarValue(string name, object value)` | 478 | summary>设置 CVar 值</summary> |
| `List<CVar> GetByCategory(string category)` | 485 | summary>按分类查找 CVar</summary> |
| `List<CVar> GetByPrefix(string prefix)` | 489 | summary>按前缀查找 CVar</summary> |
| `IReadOnlyList<CVar> GetAll()` | 493 | summary>获取所有 CVar</summary> |
| `void ResetAll()` | 496 | summary>重置所有 CVar 到默认值</summary> |
| `bool PersistToFile(string filePath)` | 502 | summary>持久化所有标记了 PersistToUserConfig 的 CVar 到文件</summary> |
| `void LoadFromFile(string filePath)` | 527 | summary>从文件加载 CVar 值（不覆盖不存在的变量）</summary> |

#### `YamaEngine.DataSystem.LayeredConfigManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/ConfigSystem.cs:596`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 分层配置管理器。按优先级合并多层配置： / 默认 → 平台 → 项目 → 用户 → 命令行（高优先级覆盖低优先级）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameConfig MergedConfig` | 602 | summary>合并后的配置（最高优先级）</summary> |
| `event Action<string, object?, object?>? OnConfigChanged` | 605 | summary>配置变更事件</summary> |
| `LayeredConfigManager()` | 607 |  |
| `void Set(ConfigLayer layer, string key, object? value)` | 614 | summary>设置指定层的配置值</summary> |
| `T? Get<T>(string key, T? defaultValue = default)` | 622 | summary>获取合并后的配置值</summary> |
| `GameConfig? GetLayer(ConfigLayer layer)` | 625 | summary>获取指定层的配置</summary> |
| `void ImportLayer(ConfigLayer layer, string filePath)` | 629 | summary>导入配置到指定层</summary> |
| `void ImportCommandLine(string[] args)` | 637 | summary>从命令行参数导入</summary> |
| `bool SaveUserConfig(string filePath)` | 681 | summary>保存用户层配置到文件</summary> |
| `void LoadUserConfig(string filePath)` | 687 | summary>加载用户层配置从文件</summary> |

### 源文件 `YamaEngine/DataSystem/CurveTableSystem.cs`

该文件 493 行；下列 4 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Linq`, `System.Text`, `YamaEngine.Sequencer`

#### `YamaEngine.DataSystem.CurveInterpMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/DataSystem/CurveTableSystem.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 曲线插值模式。 / /summary>

#### `YamaEngine.DataSystem.CurveData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/CurveTableSystem.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 浮点曲线数据（FCurveData）。存储一条曲线的关键帧数组， / 提供采样、长度和遍历能力。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<CurveKeyframe> Keys` | 44 | summary>关键帧列表（按时间排序）</summary> |
| `CurveExtrapolation Extrapolation` | 47 | summary>曲线外采样模式</summary> |
| `float Length` | 50 | summary>曲线长度（最大时间值）</summary> |
| `float MinTime` | 53 | summary>曲线最小时间值</summary> |
| `(float min, float max) ValueRange` | 56 | summary>曲线值范围</summary> |
| `int KeyCount` | 72 | summary>关键帧数量</summary> |
| `void AddKey(CurveKeyframe key)` | 75 | summary>添加关键帧（自动按时间排序插入）</summary> |
| `void AddKey(float time, float value, CurveInterpMode mode = CurveInterpMode.Linear)` | 82 | summary>添加关键帧（简化版）</summary> |
| `bool RemoveKey(float time)` | 88 | summary>移除指定时间的关键帧</summary> |
| `void RemoveKeyAt(int index)` | 102 | summary>移除指定索引的关键帧</summary> |
| `void Clear()` | 109 | summary>清空关键帧</summary> |
| `float Evaluate(float time)` | 115 | summary> |
| `float EvaluateDerivative(float time)` | 173 | summary>获取指定时间处的切线斜率</summary> |

#### `YamaEngine.DataSystem.CurveExtrapolation`

- 类别：`public enum`
- 声明位置：`YamaEngine/DataSystem/CurveTableSystem.cs:229`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 曲线外推模式。 / /summary>

#### `YamaEngine.DataSystem.CurveTable`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/CurveTableSystem.cs:243`
- 继承/泛型尾缀：`: DataAsset`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 曲线表格。存储多条命名曲线的集合。 / 类似 UE UCurveTable，通过名称查找和采样曲线。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CurveCount` | 249 | summary>曲线数量</summary> |
| `IReadOnlyList<string> CurveNames` | 252 | summary>所有曲线名称</summary> |
| `CurveTable()` | 254 |  |
| `void AddCurve(string name, CurveData curve)` | 260 | summary>添加曲线</summary> |
| `bool RemoveCurve(string name)` | 268 | summary>移除曲线</summary> |
| `CurveData? GetCurve(string name)` | 279 | summary>获取曲线</summary> |
| `float Evaluate(string curveName, float time, float defaultValue = 0f)` | 283 | summary>在指定曲线上采样</summary> |
| `float EvaluateDerivative(string curveName, float time, float defaultValue = 0f)` | 291 | summary>在指定曲线上采样切线斜率</summary> |
| `bool HasCurve(string name)` | 299 | summary>判断是否存在指定曲线</summary> |
| `IReadOnlyDictionary<string, CurveData> GetAllCurves()` | 302 | summary>按名称获取所有曲线</summary> |
| `void Clear()` | 305 | summary>清空所有曲线</summary> |
| `int ImportCsv(string csv)` | 319 | summary> |
| `int ImportCsvFile(string filePath)` | 360 | summary>从 CSV 文件导入</summary> |
| `string ExportCsv()` | 367 | summary>导出为 CSV</summary> |
| `bool ExportCsvFile(string filePath)` | 400 | summary>导出为 CSV 文件</summary> |
| `static CurveTable CreateDamageCurveTable(int maxLevel = 100, float baseDamage = 10f, float growth = 1.15f)` | 441 | summary>创建伤害倍率曲线表（按等级→伤害倍率）</summary> |
| `static CurveTable CreateExperienceCurveTable(int maxLevel = 100, float baseExp = 100f, float growth = 1.2f)` | 456 | summary>创建经验曲线表（按等级→所需经验）</summary> |
| `static CurveTable CreateDropRateCurveTable(float maxDifficulty = 10f, float baseRate = 0.1f, float maxRate = 0.8f)` | 471 | summary>创建掉落概率曲线表（按难度→掉落概率 [0,1]）</summary> |
| `static CurveTable CreateDifficultyCurveTable(float maxTimeMinutes = 60f, float startDifficulty = 0.5f, float endDifficulty = 2.0f)` | 482 | summary>创建难度曲线表（按游戏时长→难度系数）</summary> |

### 源文件 `YamaEngine/DataSystem/DataAssetSystem.cs`

该文件 533 行；下列 7 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Text.Json`

#### `YamaEngine.DataSystem.DataAssetCategoryAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/DataAssetSystem.cs:21`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.DataSystem`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Category` | 23 |  |
| `string? Description` | 24 |  |
| `DataAssetCategoryAttribute(string category)` | 26 |  |

#### `YamaEngine.DataSystem.DataAssetDisplayNameAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/DataAssetSystem.cs:37`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.DataSystem`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string DisplayName` | 39 |  |
| `DataAssetDisplayNameAttribute(string displayName)` | 41 |  |

#### `YamaEngine.DataSystem.DataAsset`

- 类别：`public class`
- 声明位置：`YamaEngine/DataSystem/DataAssetSystem.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 数据资产基类。所有可通过编辑器和运行时访问的数据容器均继承此类。 / 类似 UE UDataAsset，支持序列化、分类、标签、蓝图访问。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid AssetId` | 54 | summary>资产唯一标识符</summary> |
| `string AssetName` | 57 | summary>资产名称</summary> |
| `string AssetPath` | 60 | summary>资产文件路径（编辑器内使用）</summary> |
| `string Category` | 63 | summary>资产分类路径（如 "Gameplay/Weapons"）</summary> |
| `List<string> Tags` | 66 | summary>资产标签集合（用于编辑器搜索和过滤）</summary> |
| `bool IsLoaded` | 69 | summary>资产是否已加载到内存</summary> |
| `DateTime LastModified` | 72 | summary>资产最后修改时间</summary> |
| `event Action<DataAsset>? OnLoaded` | 75 | summary>加载状态变更事件</summary> |
| `event Action<DataAsset>? OnUnloaded` | 76 |  |
| `virtual string GetDisplayName()` | 82 | summary> |
| `string[] GetCategories()` | 92 | summary> |
| `virtual void Load()` | 101 | summary>加载资产（子类可重写以执行资源加载）</summary> |
| `virtual void Unload()` | 108 | summary>卸载资产（释放内存中的资源）</summary> |
| `virtual void ResetToDefault()` | 115 | summary>重置资产到默认状态</summary> |

#### `YamaEngine.DataSystem.DataAsset`

- 类别：`public class`
- 声明位置：`YamaEngine/DataSystem/DataAssetSystem.cs:123`
- 继承/泛型尾缀：`<T> : DataAsset where T : DataAsset<T>`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 类型安全的数据资产泛型基类。 / 提供强类型访问和编辑器类型约束。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `T DeepCopy()` | 126 | summary>深度复制此资产（创建一个全新的独立副本）</summary> |

#### `YamaEngine.DataSystem.DataAssetReference`

- 类别：`public class`
- 声明位置：`YamaEngine/DataSystem/DataAssetSystem.cs:138`
- 继承/泛型尾缀：`<T> where T : DataAsset`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 数据资产弱引用。在编辑器中通过拖拽指定目标资产， / 运行时按需懒加载。避免循环引用和内存浪费。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid TargetAssetId` | 141 | summary>目标资产的 AssetId（序列化时保存此值）</summary> |
| `bool IsLoaded` | 147 | summary>是否已加载目标资产</summary> |
| `string? EditorHintPath` | 150 | summary>编辑器中显示的路径（用于拖拽时的视觉反馈）</summary> |
| `T? Resolve()` | 155 | summary> |
| `void ResetCache()` | 164 | summary>重置缓存（用于热重载时刷新引用）</summary> |
| `bool IsValid` | 170 | summary>是否设置了有效引用</summary> |
| `static implicit operator bool(DataAssetReference<T> reference)` | 172 |  |

#### `YamaEngine.DataSystem.DataAssetRegistry`

- 类别：`public class`
- 声明位置：`YamaEngine/DataSystem/DataAssetSystem.cs:179`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 数据资产全局注册表。按类型、按名称、按标签查找已注册的数据资产。 / 管理所有 DataAsset 实例的生命周期。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 188 | summary>已注册的资产总数</summary> |
| `void Register(DataAsset asset)` | 191 | summary>注册一个数据资产到全局注册表</summary> |
| `bool Unregister(DataAsset asset)` | 230 | summary>取消注册一个数据资产</summary> |
| `DataAsset? GetById(Guid id)` | 256 | summary>按 ID 查找资产</summary> |
| `T? GetById<T>(Guid id) where T : DataAsset` | 260 | summary>按 ID 查找类型安全的资产</summary> |
| `DataAsset? GetByName(string name)` | 264 | summary>按名称查找资产</summary> |
| `T? GetByName<T>(string name) where T : DataAsset` | 268 | summary>按名称查找类型安全的资产</summary> |
| `List<T> GetAllOfType<T>() where T : DataAsset` | 272 | summary>获取指定类型的所有资产</summary> |
| `List<DataAsset> GetByTag(string tag)` | 287 | summary>获取指定标签下的所有资产</summary> |
| `List<DataAsset> GetByCategory(string category)` | 294 | summary>获取指定分类下的所有资产</summary> |
| `IReadOnlyList<DataAsset> GetAll()` | 301 | summary>获取所有已注册资产</summary> |
| `void Clear()` | 305 | summary>清空注册表</summary> |

#### `YamaEngine.DataSystem.DataAssetManager`

- 类别：`public class`
- 声明位置：`YamaEngine/DataSystem/DataAssetSystem.cs:318`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 数据资产管理器。单例模式，管理数据资产的加载、卸载、热重载和引用追踪。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static DataAssetManager? Instance` | 322 | summary>全局单例</summary> |
| `DataAssetRegistry Registry` | 334 | summary>注册表（提供查找能力）</summary> |
| `int AssetCount` | 337 | summary>资产数量</summary> |
| `event Action<DataAsset>? OnAssetLoaded` | 340 | summary>资产加载事件</summary> |
| `event Action<DataAsset>? OnAssetUnloaded` | 342 | summary>资产卸载事件</summary> |
| `event Action<DataAsset>? OnAssetReloaded` | 344 | summary>资产热重载事件</summary> |
| `DataAssetManager()` | 346 |  |
| `static void Initialize()` | 352 | summary>初始化管理器</summary> |
| `void Shutdown()` | 358 | summary>关闭管理器，卸载所有资产</summary> |
| `void RegisterAsset(DataAsset asset)` | 368 | summary>注册一个数据资产</summary> |
| `bool UnregisterAsset(DataAsset asset)` | 376 | summary>取消注册一个数据资产</summary> |
| `T? GetAsset<T>(Guid id) where T : DataAsset` | 384 | summary>按 ID 获取资产（类型安全）</summary> |
| `T? GetAsset<T>(string name) where T : DataAsset` | 388 | summary>按名称获取资产（类型安全）</summary> |
| `DataAsset? GetAsset(Guid id)` | 392 | summary>获取资产（非泛型）</summary> |
| `void AddReference(Guid assetId)` | 396 | summary>增加引用计数</summary> |
| `void ReleaseReference(Guid assetId)` | 403 | summary>减少引用计数。当计数归零时自动卸载资产。</summary> |
| `int GetReferenceCount(Guid assetId)` | 424 | summary>获取引用计数</summary> |
| `void LoadAsset(DataAsset asset)` | 428 | summary>加载资产（若尚未加载）</summary> |
| `T? LoadFromFile<T>(string filePath) where T : DataAsset, new()` | 439 | summary>从 JSON 文件加载并注册数据资产</summary> |
| `bool SaveToFile(DataAsset asset, string filePath)` | 462 | summary>保存数据资产到 JSON 文件</summary> |
| `bool ReloadAsset(Guid assetId)` | 484 | summary>热重载资产（从磁盘重新读取）</summary> |
| `void UnloadAll()` | 522 | summary>卸载所有资产</summary> |

### 源文件 `YamaEngine/DataSystem/DataTableSystem.cs`

该文件 635 行；下列 16 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text`, `System.Text.Json`, `System.Text.Json.Serialization`

#### `YamaEngine.DataSystem.DataTableRow`

- 类别：`public class`
- 声明位置：`YamaEngine/DataSystem/DataTableSystem.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>Base class for all data table rows.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 27 |  |
| `int RowIndex` | 28 |  |
| `virtual void FromDictionary(Dictionary<string, string> fields)` | 29 |  |
| `virtual Dictionary<string, string> ToDictionary()` | 30 |  |

#### `YamaEngine.DataSystem.DataTableValidationResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/DataTableSystem.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>Validation result container.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> Errors` | 36 |  |
| `List<string> Warnings` | 37 |  |
| `bool IsValid` | 38 |  |
| `void AddError(string error)` | 39 |  |
| `void AddWarning(string warning)` | 40 |  |
| `override string ToString()` | 41 |  |

#### `YamaEngine.DataSystem.IDataTableEditorIntegration`

- 类别：`public interface`
- 声明位置：`YamaEngine/DataSystem/DataTableSystem.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>Editor integration interface for table editing support.</summary>

#### `YamaEngine.DataSystem.DataTable`

- 类别：`public class`
- 声明位置：`YamaEngine/DataSystem/DataTableSystem.cs:67`
- 继承/泛型尾缀：`<TRow> where TRow : DataTableRow, new()`
- 公开/受保护成员：40
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>Generic data table with row storage, lookup, sort, filter, and import/export.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TableName` | 75 |  |
| `int RowCount` | 76 |  |
| `IReadOnlyList<string> ColumnNames` | 77 |  |
| `IReadOnlyList<TRow> Rows` | 78 |  |
| `IDataTableEditorIntegration? EditorIntegration` | 79 |  |
| `event Action<TRow>? OnRowAdded` | 81 |  |
| `event Action<string>? OnRowRemoved` | 82 |  |
| `event Action<TRow>? OnRowModified` | 83 |  |
| `event Action? OnTableCleared` | 84 |  |
| `List<string> GetRowNames()` | 86 |  |
| `TRow? FindRow(string name)` | 87 |  |
| `TRow? FindRowByPredicate(Func<TRow, bool> predicate)` | 88 |  |
| `List<TRow> FindAllRows(Func<TRow, bool> predicate)` | 89 |  |
| `TRow? GetRowAt(int index)` | 90 |  |
| `bool ContainsRow(string name)` | 91 |  |
| `bool AddRow(TRow row)` | 93 |  |
| `bool AddOrReplaceRow(TRow row)` | 103 |  |
| `bool RemoveRow(string name)` | 111 |  |
| `bool ModifyRow(string name, Action<TRow> modifier)` | 119 |  |
| `void Merge(DataTable<TRow> other)` | 125 |  |
| `DataTable<TRow> Copy()` | 127 |  |
| `void Clear()` | 134 |  |
| `void Sort(Comparison<TRow> comparison)` | 135 |  |
| `void SortByName()` | 136 |  |
| `DataTable<TRow> Filter(Func<TRow, bool> predicate)` | 138 |  |
| `DataTable<TRow> Paginate(int page, int pageSize)` | 145 |  |
| `int PageCount(int pageSize)` | 146 |  |
| `int ImportCsv(string csv)` | 150 |  |
| `int ImportCsvFile(string filePath)` | 151 |  |
| `string ExportCsv()` | 176 |  |
| `bool ExportCsvFile(string filePath)` | 187 |  |
| `int ImportJson(string json)` | 191 |  |
| `int ImportJsonFile(string filePath)` | 213 |  |
| `string ExportJson()` | 215 |  |
| `bool ExportJsonFile(string filePath)` | 216 |  |
| `byte[] ExportBinary()` | 220 |  |
| `bool ImportBinary(byte[] data)` | 229 |  |
| `DataTableValidationResult Validate()` | 307 |  |
| `IEnumerator<TRow> GetEnumerator()` | 336 |  |
| `IEnumerable<string> RowNames` | 337 |  |

#### `YamaEngine.DataSystem.DataTableImporter`

- 类别：`public static class`
- 声明位置：`YamaEngine/DataSystem/DataTableSystem.cs:345`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>Standalone data table importer supporting CSV, JSON, XML, and binary formats.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static DataTable<TRow> ImportFromCsv<TRow>(string filePath) where TRow : DataTableRow, new()` | 347 |  |
| `static DataTable<TRow> ImportFromJson<TRow>(string filePath) where TRow : DataTableRow, new()` | 354 |  |
| `static DataTable<TRow> ImportFromBinary<TRow>(string filePath) where TRow : DataTableRow, new()` | 361 |  |
| `static DataTable<TRow> ImportFromDirectory<TRow>(string directory, string searchPattern = "*.csv") where TRow : DataTableRow, new()` | 368 |  |
| `static DataTable<TRow> Import<TRow>(string filePath) where TRow : DataTableRow, new()` | 383 | summary>Import with automatic format detection based on file extension.</summary> |

#### `YamaEngine.DataSystem.DataTableExporter`

- 类别：`public static class`
- 声明位置：`YamaEngine/DataSystem/DataTableSystem.cs:391`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>Standalone data table exporter supporting multiple formats.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool ExportToCsv<TRow>(DataTable<TRow> table, string filePath) where TRow : DataTableRow, new()` | 393 |  |
| `static bool ExportToJson<TRow>(DataTable<TRow> table, string filePath) where TRow : DataTableRow, new()` | 394 |  |
| `static bool ExportToBinary<TRow>(DataTable<TRow> table, string filePath) where TRow : DataTableRow, new()` | 395 |  |
| `static bool Export<TRow>(DataTable<TRow> table, string filePath) where TRow : DataTableRow, new()` | 397 |  |

#### `YamaEngine.DataSystem.CurveType`

- 类别：`public enum`
- 声明位置：`YamaEngine/DataSystem/DataTableSystem.cs:409`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DataSystem`

#### `YamaEngine.DataSystem.VectorCurveData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/DataTableSystem.cs:414`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>Vector curve data: 3 float curves for X/Y/Z.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CurveData X` | 416 |  |
| `float Length` | 417 |  |
| `void AddKey(float time, Vector3 value, CurveInterpMode mode = CurveInterpMode.Linear)` | 418 |  |
| `Vector3 Evaluate(float time)` | 419 |  |
| `Vector3 EvaluateDerivative(float time)` | 420 |  |

#### `YamaEngine.DataSystem.SimpleCurveData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/DataTableSystem.cs:424`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>Simple curve: single keyframe pair (start, end) with interpolation.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float StartTime` | 426 |  |
| `float EndTime` | 427 |  |
| `float StartValue` | 428 |  |
| `float EndValue` | 429 |  |
| `CurveInterpMode InterpMode` | 430 |  |
| `float Duration` | 431 |  |
| `float Evaluate(float time)` | 432 |  |

#### `YamaEngine.DataSystem.ConfigLayer`

- 类别：`public enum`
- 声明位置：`YamaEngine/DataSystem/DataTableSystem.cs:441`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DataSystem`

#### `YamaEngine.DataSystem.ConfigManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/DataTableSystem.cs:447`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>Config manager with hierarchical override layers: Default -> Platform -> Project -> User -> CommandLine.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<string, object?, object?>? OnConfigChanged` | 451 |  |
| `ConfigManager()` | 453 |  |
| `T? Get<T>(string key, T? defaultValue = default)` | 460 | summary>Get config value with layer priority (CommandLine > User > Project > Platform > Default).</summary> |
| `bool Set(string key, object? value, ConfigLayer layer = ConfigLayer.Project)` | 472 | summary>Set config value at a specific layer.</summary> |
| `bool Has(string key)` | 478 |  |
| `bool Remove(string key, ConfigLayer layer = ConfigLayer.Project)` | 479 |  |
| `IEnumerable<string> GetAllKeys()` | 480 |  |
| `void AddValidationRule(ConfigValidationRule rule)` | 482 |  |
| `GameConfig GetLayer(ConfigLayer layer)` | 483 |  |
| `void LoadLayer(ConfigLayer layer, string filePath)` | 486 | summary>Load config from file into specified layer.</summary> |
| `void LoadCommandLine(string[] args)` | 489 | summary>Load command-line arguments (key=value or /key:value format).</summary> |
| `Dictionary<string, object?> GetAllMerged()` | 502 | summary>Get all values merged into a single dictionary (layer override applied).</summary> |
| `void ReloadAll()` | 514 |  |

#### `YamaEngine.DataSystem.SmartObjectInteractionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/DataSystem/DataTableSystem.cs:522`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>Smart object interaction type.</summary>

#### `YamaEngine.DataSystem.SmartObjectSlot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/DataTableSystem.cs:525`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>Smart object interaction slot definition.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SlotName` | 527 |  |
| `SmartObjectInteractionType InteractionType` | 528 |  |
| `string? RequiredTag` | 529 |  |
| `float InteractionDuration` | 530 |  |
| `int MaxUses` | 531 |  |
| `int CurrentUses` | 532 |  |
| `bool IsAvailable` | 533 |  |
| `bool RequiresApproach` | 534 |  |
| `float ApproachDistance` | 535 |  |
| `Dictionary<string, object?> Parameters` | 536 |  |

#### `YamaEngine.DataSystem.SmartObjectDefinition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/DataTableSystem.cs:540`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>Smart object definition: an interactable game world object with multiple interaction slots.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ObjectId` | 542 |  |
| `string DisplayName` | 543 |  |
| `string? Description` | 544 |  |
| `List<string> Tags` | 545 |  |
| `Dictionary<string, SmartObjectSlot> Slots` | 546 |  |
| `Vector3 Position` | 547 |  |
| `float InteractionRadius` | 548 |  |
| `bool IsEnabled` | 549 |  |
| `string? AssociatedAssetPath` | 550 |  |
| `SmartObjectSlot? FindSlot(string slotName)` | 552 |  |
| `List<SmartObjectSlot> GetAvailableSlots()` | 553 |  |
| `bool HasTag(string tag)` | 554 |  |
| `void AddSlot(SmartObjectSlot slot)` | 555 |  |
| `bool RemoveSlot(string slotName)` | 556 |  |

#### `YamaEngine.DataSystem.SmartObjectQuery`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/DataTableSystem.cs:560`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>Smart object query parameters for finding matching objects.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string>? RequiredTags` | 562 |  |
| `SmartObjectInteractionType? InteractionType` | 563 |  |
| `float? MaxDistance` | 564 |  |
| `Vector3 QueryOrigin` | 565 |  |
| `bool EnabledOnly` | 566 |  |

#### `YamaEngine.DataSystem.SmartObjectSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/DataTableSystem.cs:570`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>Smart object system: manages and queries interactable objects in the game world.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<string, string, int>? OnInteraction; // objectId, slotName, entityId` | 573 |  |
| `event Action<string>? OnObjectAdded` | 574 |  |
| `event Action<string>? OnObjectRemoved` | 575 |  |
| `int Count` | 577 |  |
| `void Register(SmartObjectDefinition obj)` | 579 |  |
| `bool Unregister(string objectId)` | 586 |  |
| `SmartObjectDefinition? Find(string objectId)` | 587 |  |
| `bool Contains(string objectId)` | 588 |  |
| `IEnumerable<SmartObjectDefinition> GetAll()` | 589 |  |
| `void Clear()` | 590 |  |
| `List<SmartObjectDefinition> Query(SmartObjectQuery query)` | 593 | summary>Query smart objects matching criteria.</summary> |
| `SmartObjectDefinition? FindNearest(Vector3 position, float maxDistance = float.MaxValue, List<string>? requiredTags = null)` | 608 | summary>Find the nearest smart object to a position.</summary> |
| `bool TryInteract(string objectId, string slotName, int entityId, Vector3 entityPosition)` | 622 | summary>Try to interact with a smart object's slot.</summary> |
| `void ResetAllUses()` | 633 | summary>Reset all slot use counts (for level reset, etc.).</summary> |

### 源文件 `YamaEngine/DataSystem/EngineSerializerReal.cs`

该文件 1202 行；下列 4 个类型声明。
文件级 using（8）：`System`, `System.Collections`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Reflection`, `System.Text`

#### `YamaEngine.DataSystem.BinaryFormatWriter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/EngineSerializerReal.cs:26`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：26
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>二进制格式Writer。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const uint MagicNumber = 0x53534E45; // "SSNE" = Yama Serial Number Engine` | 32 | summary>魔数。</summary> |
| `BinaryFormatWriter()` | 34 |  |
| `void WriteHeader(int version, long typeHash, int fieldCount)` | 41 | summary>写入文件头（Magic + Version + TypeHash + FieldCount）。</summary> |
| `void WriteByte(byte value)` | 49 |  |
| `void WriteBool(bool value)` | 50 |  |
| `void WriteShort(short value)` | 51 |  |
| `void WriteUShort(ushort value)` | 52 |  |
| `void WriteInt(int value)` | 53 |  |
| `void WriteUInt(uint value)` | 54 |  |
| `void WriteLong(long value)` | 55 |  |
| `void WriteULong(ulong value)` | 56 |  |
| `void WriteFloat(float value)` | 57 |  |
| `void WriteDouble(double value)` | 58 |  |
| `void WriteString(string? value)` | 59 |  |
| `void WriteBytes(byte[]? value)` | 70 |  |
| `void WriteVector2(Vector2 value)` | 81 |  |
| `void WriteVector3(Vector3 value)` | 82 |  |
| `void WriteVector4(Vector4 value)` | 83 |  |
| `void WriteQuaternion(Quaternion value)` | 84 |  |
| `void WriteMatrix4x4(Matrix4x4 value)` | 88 |  |
| `void WriteGuid(Guid value)` | 95 |  |
| `void WriteNullMarker(bool isNull)` | 98 | summary>写入null标记（0x00=null, 0xFF=not null）。</summary> |
| `void WriteFieldTag(string fieldName, int typeIndex)` | 101 | summary>写入字段标签（名称+类型索引）。</summary> |
| `void WriteTypeInfo(string typeName, long typeHash)` | 108 | summary>写入类型信息。</summary> |
| `byte[] ToArray()` | 115 | summary>获取最终字节。</summary> |
| `void Dispose()` | 121 |  |

#### `YamaEngine.DataSystem.BinaryFormatReader`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/EngineSerializerReal.cs:129`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：26
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>二进制格式Reader。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BinaryFormatReader(byte[] data)` | 134 |  |
| `bool ReadHeader(out int version, out long typeHash, out int fieldCount)` | 141 | summary>读取并验证文件头。</summary> |
| `byte ReadByte()` | 150 |  |
| `bool ReadBool()` | 151 |  |
| `short ReadShort()` | 152 |  |
| `ushort ReadUShort()` | 153 |  |
| `int ReadInt()` | 154 |  |
| `uint ReadUInt()` | 155 |  |
| `long ReadLong()` | 156 |  |
| `ulong ReadULong()` | 157 |  |
| `float ReadFloat()` | 158 |  |
| `double ReadDouble()` | 159 |  |
| `string? ReadString()` | 160 |  |
| `byte[]? ReadBytes()` | 167 |  |
| `Vector2 ReadVector2()` | 187 |  |
| `Vector3 ReadVector3()` | 188 |  |
| `Vector4 ReadVector4()` | 189 |  |
| `Quaternion ReadQuaternion()` | 190 |  |
| `Matrix4x4 ReadMatrix4x4()` | 191 |  |
| `Guid ReadGuid()` | 199 |  |
| `bool ReadNullMarker()` | 208 | summary>读取null标记。</summary> |
| `void ReadFieldTag(out string? fieldName, out int typeIndex)` | 211 | summary>读取字段标签。</summary> |
| `void ReadTypeInfo(out string? typeName, out long typeHash)` | 218 | summary>读取类型信息。</summary> |
| `int RemainingBytes` | 225 | summary>剩余字节数。</summary> |
| `void CheckCount(int count, string what)` | 231 | summary> |
| `void Dispose()` | 240 |  |

#### `YamaEngine.DataSystem.EngineSerializer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/EngineSerializerReal.cs:260`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 引擎序列化器：支持反射遍历字段+二进制序列化。 / 类型分派:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Version` | 267 |  |
| `byte[] SerializeObject(object obj)` | 276 | summary> |
| `T? DeserializeObject<T>(byte[] data) where T : class, new()` | 320 | summary> |

#### `YamaEngine.DataSystem.JsonEngineSerializer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/EngineSerializerReal.cs:733`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / JSON引擎序列化器：反射→JSON字符串。 / 类型处理: 日期→ISO8601, Vector3→[x,y,z], 枚举→名称

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Formatted` | 740 | summary>是否使用格式化输出（缩进）。</summary> |
| `int IndentSize` | 743 | summary>缩进大小。</summary> |
| `string SerializeToJson(object obj)` | 748 | summary> |
| `T? DeserializeFromJson<T>(string json) where T : class, new()` | 763 | summary> |

### 源文件 `YamaEngine/DataSystem/LocalizationStringSystem.cs`

该文件 404 行；下列 6 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.Linq`, `System.Text`, `System.Text.RegularExpressions`

#### `YamaEngine.DataSystem.FTextMarkupType`

- 类别：`public enum`
- 声明位置：`YamaEngine/DataSystem/LocalizationStringSystem.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 字符串标记类型。标识文本的本地化语义。 / /summary>

#### `YamaEngine.DataSystem.FText`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/LocalizationStringSystem.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / FText：本地化文本。yama引擎的核心文本类型。 / 携带 Key、Namespace、格式化参数和标记类型。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FTextMarkupType MarkupType` | 43 | summary>文本标记类型</summary> |
| `string Key` | 46 | summary>本地化键（命名空间.键）</summary> |
| `string Namespace` | 49 | summary>命名空间</summary> |
| `string SourceString` | 52 | summary>源字符串（未本地化的原始文本或格式模板）</summary> |
| `List<FTextArgument> Arguments` | 55 | summary>格式化参数列表</summary> |
| `FText(FTextMarkupType markupType, string key, string namespaceName, string sourceString)` | 60 |  |
| `string FullKey` | 70 | summary>获取完整键名</summary> |
| `bool IsEmpty` | 73 | summary>是否为空文本</summary> |
| `bool IsTranslatable` | 76 | summary>是否需要本地化</summary> |
| `FText WithArgument(FTextArgument argument)` | 81 | summary>添加格式化参数</summary> |
| `FText With(string name, string value)` | 88 | summary>添加命名格式化参数（字符串值）</summary> |
| `FText With(string name, int value)` | 95 | summary>添加命名格式化参数（整数值）</summary> |
| `FText With(string name, float value)` | 102 | summary>添加命名格式化参数（浮点值）</summary> |
| `FText With(string name, FText value)` | 109 | summary>添加命名格式化参数（FText 嵌套）</summary> |
| `string Format()` | 119 | summary> |
| `string Format(FTextFormatter formatter)` | 138 | summary>使用指定的格式化器格式化</summary> |
| `static FText Translatable(string key, string sourceString, string namespaceName = "Default")` | 167 | summary>创建 Translatable 类型 FText</summary> |
| `static FText Literal(string text)` | 171 | summary>创建 Literal 类型 FText（不翻译的纯文本）</summary> |
| `static FText Plural(string key, string sourceString, int count, string namespaceName = "Default")` | 175 | summary>创建 Plural 类型 FText</summary> |
| `static FText Gender(string key, string sourceString, string gender, string namespaceName = "Default")` | 180 | summary>创建 Gender 类型 FText</summary> |
| `static FText Duration(float seconds, bool showHours = false)` | 185 | summary>创建 Duration 类型 FText</summary> |
| `override string ToString()` | 190 |  |

#### `YamaEngine.DataSystem.FTextArgument`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/LocalizationStringSystem.cs:196`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / FTextArgument：格式化参数。支持字符串、数字、FText 嵌套和富文本。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 199 | summary>参数名称</summary> |
| `object? Value` | 202 | summary>参数值</summary> |
| `string? NumberFormat` | 205 | summary>数字格式字符串（可选）</summary> |
| `FTextArgument(string name, object? value)` | 207 |  |
| `string GetValueString()` | 214 | summary>获取值的字符串表示</summary> |

#### `YamaEngine.DataSystem.FTextFormatter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/LocalizationStringSystem.cs:236`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / FTextFormat：格式化参数处理器。处理 {name}、数字格式化、复数和性别变体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string LanguageCode` | 241 | summary>当前语言代码（影响复数和数字格式）</summary> |
| `CultureInfo Culture` | 244 | summary>当前语言文化信息</summary> |
| `FTextFormatter WithGlobalArg(string name, object? value)` | 247 | summary>设置全局参数（适用于所有格式化调用）</summary> |
| `string Format(FText text)` | 254 | summary>格式化 FText</summary> |
| `string Format(string template, params (string name, object? value)[] args)` | 299 | summary>格式化简单字符串模板</summary> |

#### `YamaEngine.DataSystem.FTextFromString`

- 类别：`public static class`
- 声明位置：`YamaEngine/DataSystem/LocalizationStringSystem.cs:368`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / FTextFromString：从纯字符串创建的非本地化 FText。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static FText Create(string text)` | 371 | summary>创建纯字符串 FText（不翻译）</summary> |
| `static FText Create(string template, params (string name, object? value)[] args)` | 374 | summary>创建带格式化参数的纯字符串 FText</summary> |

#### `YamaEngine.DataSystem.FTextFromTable`

- 类别：`public static class`
- 声明位置：`YamaEngine/DataSystem/LocalizationStringSystem.cs:387`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / FTextFromTable：从字符串表查找创建的 FText。 / 在运行时解析时通过 Core.Localization 查找实际翻译。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static FText Create(string key, string namespaceName = "Default")` | 390 | summary>创建从字符串表查找的 FText</summary> |
| `static FText Create(string key, string namespaceName, params (string name, object? value)[] args)` | 396 | summary>创建从字符串表查找的 FText（带参数）</summary> |

### 源文件 `YamaEngine/DataSystem/RuntimeSerializer.cs`

该文件 1083 行；下列 13 个类型声明。
文件级 using（10）：`System`, `System.Collections`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Reflection`, `System.Text`, `System.Text.Json`

#### `YamaEngine.DataSystem.FieldType`

- 类别：`public enum`
- 声明位置：`YamaEngine/DataSystem/RuntimeSerializer.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 字段类型枚举。定义序列化器支持的所有基础类型。 / /summary>

#### `YamaEngine.DataSystem.SerializedAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/RuntimeSerializer.cs:55`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.DataSystem`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? FieldName` | 57 |  |
| `int Order` | 58 |  |
| `SerializedAttribute()` | 60 |  |
| `SerializedAttribute(string? fieldName)` | 61 |  |

#### `YamaEngine.DataSystem.NonSerializedAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/RuntimeSerializer.cs:68`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DataSystem`

#### `YamaEngine.DataSystem.VersionAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/RuntimeSerializer.cs:75`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.DataSystem`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int VersionNumber` | 77 |  |
| `string? MigrationCallback` | 78 |  |
| `VersionAttribute(int version)` | 80 |  |

#### `YamaEngine.DataSystem.ISerializable`

- 类别：`public interface`
- 声明位置：`YamaEngine/DataSystem/RuntimeSerializer.cs:89`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 可序列化接口。实现此接口的对象支持自定义序列化/反序列化逻辑。 / /summary>

#### `YamaEngine.DataSystem.PropertySerializer`

- 类别：`public class`
- 声明位置：`YamaEngine/DataSystem/RuntimeSerializer.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：53
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 属性序列化器。支持所有基础类型、集合类型和嵌套对象的序列化/反序列化。 / 提供统一的 Read/Write API，底层可切换二进制或 JSON 实现。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SerializationVersion` | 113 | summary>当前序列化版本</summary> |
| `IEnumerable<string> PropertyNames` | 116 | summary>所有已写入/读取的属性名</summary> |
| `void Write(string name, byte value)` | 120 |  |
| `void Write(string name, sbyte value)` | 121 |  |
| `void Write(string name, short value)` | 122 |  |
| `void Write(string name, ushort value)` | 123 |  |
| `void Write(string name, int value)` | 124 |  |
| `void Write(string name, uint value)` | 125 |  |
| `void Write(string name, long value)` | 126 |  |
| `void Write(string name, ulong value)` | 127 |  |
| `void Write(string name, float value)` | 128 |  |
| `void Write(string name, double value)` | 129 |  |
| `void Write(string name, bool value)` | 130 |  |
| `void Write(string name, string? value)` | 131 |  |
| `void Write(string name, Vector2 value)` | 132 |  |
| `void Write(string name, Vector3 value)` | 133 |  |
| `void Write(string name, Vector4 value)` | 134 |  |
| `void Write(string name, Quaternion value)` | 135 |  |
| `void Write(string name, Matrix4x4 value)` | 136 |  |
| `void Write(string name, Guid value)` | 137 |  |
| `void Write(string name, DateTime value)` | 138 |  |
| `void Write(string name, Enum value)` | 139 |  |
| `void Write(string name, byte[]? value)` | 140 |  |
| `void WriteObjectRef<T>(string name, T? obj) where T : class` | 143 | summary>写入对象引用（使用对象ID替代直接引用，处理循环引用）</summary> |
| `void WriteObject(string name, ISerializable? obj)` | 155 | summary>写入嵌套对象</summary> |
| `void WriteArray<T>(string name, IList<T>? list)` | 169 | summary>写入集合</summary> |
| `void WriteMap<TKey, TValue>(string name, IDictionary<TKey, TValue>? dict)` | 180 | summary>写入字典</summary> |
| `byte ReadByte(string name, byte defaultValue = 0)` | 196 |  |
| `sbyte ReadSByte(string name, sbyte defaultValue = 0)` | 197 |  |
| `short ReadInt16(string name, short defaultValue = 0)` | 198 |  |
| `ushort ReadUInt16(string name, ushort defaultValue = 0)` | 199 |  |
| `int ReadInt32(string name, int defaultValue = 0)` | 200 |  |
| `uint ReadUInt32(string name, uint defaultValue = 0)` | 201 |  |
| `long ReadInt64(string name, long defaultValue = 0)` | 202 |  |
| `ulong ReadUInt64(string name, ulong defaultValue = 0)` | 203 |  |
| `float ReadSingle(string name, float defaultValue = 0)` | 204 |  |
| `double ReadDouble(string name, double defaultValue = 0)` | 205 |  |
| `bool ReadBool(string name, bool defaultValue = false)` | 206 |  |
| `string ReadString(string name, string defaultValue = "")` | 207 |  |
| `Vector2 ReadVector2(string name, Vector2 defaultValue = default)` | 208 |  |
| `Vector3 ReadVector3(string name, Vector3 defaultValue = default)` | 209 |  |
| `Vector4 ReadVector4(string name, Vector4 defaultValue = default)` | 210 |  |
| `Quaternion ReadQuaternion(string name, Quaternion defaultValue = default)` | 211 |  |
| `Matrix4x4 ReadMatrix4x4(string name, Matrix4x4 defaultValue = default)` | 212 |  |
| `Guid ReadGuid(string name, Guid defaultValue = default)` | 213 |  |
| `DateTime ReadDateTime(string name, DateTime defaultValue = default)` | 214 |  |
| `byte[] ReadBytes(string name, byte[]? defaultValue = null)` | 215 |  |
| `TEnum ReadEnum<TEnum>(string name, TEnum defaultValue = default) where TEnum : struct, Enum` | 218 | summary>读取 Enum（按名称或整数值）</summary> |
| `object? ReadEnumValue(string name, Type enumType)` | 229 | summary>读取 Enum 值（非泛型，用于反射路径）。</summary> |
| `T? ReadObjectRef<T>(string name, Func<int, T?> resolver) where T : class` | 240 | summary>读取对象引用（从对象ID还原）</summary> |
| `void ReadObject(string name, ISerializable obj)` | 248 | summary>读取嵌套对象</summary> |
| `List<T> ReadArray<T>(string name)` | 258 | summary>读取集合</summary> |
| `Dictionary<TKey, TValue> ReadMap<TKey, TValue>(string name)` | 271 | summary>读取字典</summary> |

#### `YamaEngine.DataSystem.BinarySerializer`

- 类别：`public static class`
- 声明位置：`YamaEngine/DataSystem/RuntimeSerializer.cs:401`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 二进制格式序列化器。紧凑、版本兼容、支持前向/后向兼容。 / 每个字段写入类型标记 + 字段名 + 值，未知字段可跳过。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static byte[] Serialize(ISerializable obj)` | 432 | summary> |
| `static byte[] SerializeProperties(PropertySerializer serializer)` | 455 | summary> |
| `static T? Deserialize<T>(byte[] data) where T : ISerializable, new()` | 468 | summary> |
| `static PropertySerializer DeserializeProperties(byte[] data)` | 499 | summary> |

#### `YamaEngine.DataSystem.JsonSerializer2`

- 类别：`public static class`
- 声明位置：`YamaEngine/DataSystem/RuntimeSerializer.cs:760`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / JSON 格式序列化器。基于 System.Text.Json，提供可读性和版本兼容性。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string SerializeToJson(ISerializable obj)` | 770 | summary>将 ISerializable 对象序列化为 JSON 字符串</summary> |
| `static T? DeserializeFromJson<T>(string json) where T : ISerializable, new()` | 778 | summary>从 JSON 字符串反序列化为 ISerializable 对象</summary> |
| `static string SerializeProperties(PropertySerializer serializer)` | 793 | summary>将 PropertySerializer 的属性序列化为 JSON</summary> |
| `static PropertySerializer DeserializeProperties(string json)` | 799 | summary>从 JSON 反序列化到 PropertySerializer</summary> |

#### `YamaEngine.DataSystem.DeltaSerializer`

- 类别：`public static class`
- 声明位置：`YamaEngine/DataSystem/RuntimeSerializer.cs:838`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 差异序列化器。只序列化变更的字段，用于网络同步和增量保存。 / 比较两个 PropertySerializer 实例，输出差异集合。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<DeltaChange> ComputeDelta(PropertySerializer baseline, PropertySerializer current)` | 844 | summary> |
| `static void ApplyDelta(PropertySerializer target, List<DeltaChange> changes)` | 884 | summary>将差异应用到 PropertySerializer</summary> |
| `static string SerializeDelta(List<DeltaChange> changes)` | 902 | summary>将差异序列化为 JSON</summary> |

#### `YamaEngine.DataSystem.DeltaChangeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/DataSystem/RuntimeSerializer.cs:922`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>差异变更类型</summary>

#### `YamaEngine.DataSystem.DeltaChange`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/RuntimeSerializer.cs:930`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>单个字段的差异变更</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FieldName` | 932 |  |
| `DeltaChangeType ChangeType` | 933 |  |
| `object? OldValue` | 934 |  |
| `object? NewValue` | 935 |  |

#### `YamaEngine.DataSystem.ReflectionSerializer`

- 类别：`public static class`
- 声明位置：`YamaEngine/DataSystem/RuntimeSerializer.cs:946`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 基于反射的自动序列化器。扫描标记了 [Serialized] 的字段/属性， / 自动进行序列化/反序列化，无需手动实现 ISerializable。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void AutoSerialize(object obj, PropertySerializer serializer)` | 949 | summary>自动序列化对象（基于 [Serialized] 标记）</summary> |
| `static void AutoDeserialize(object obj, PropertySerializer serializer)` | 983 | summary>自动反序列化对象（基于 [Serialized] 标记）</summary> |

#### `YamaEngine.DataSystem.YamaRuntimeHelpers`

- 类别：`internal static class`
- 声明位置：`YamaEngine/DataSystem/RuntimeSerializer.cs:1079`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 运行时辅助工具类。委托到 System.Runtime.CompilerServices.RuntimeHelpers。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int GetObjectHashCode(object obj)` | 1081 |  |

### 源文件 `YamaEngine/DataSystem/SmartEnumSystem.cs`

该文件 355 行；下列 3 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Reflection`

#### `YamaEngine.DataSystem.SmartEnum`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/DataSystem/SmartEnumSystem.cs:20`
- 继承/泛型尾缀：`<T> where T : SmartEnum<T>`
- 公开/受保护成员：39
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 智能枚举泛型基类。所有智能枚举必须继承此类。 / 用法：public class WeaponType : SmartEnum&lt;WeaponType&gt; { ... }

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Value` | 28 | summary>枚举值（整数标识）</summary> |
| `string DisplayName` | 31 | summary>显示名称（用于 UI 显示）</summary> |
| `string Description` | 34 | summary>描述信息</summary> |
| `List<string> Tags` | 37 | summary>标签集合（用于分类和搜索）</summary> |
| `Dictionary<string, object> Metadata` | 40 | summary>自定义元数据</summary> |
| `string Name` | 43 | summary>内部名称（代码中使用的标识符名）</summary> |
| `SmartEnum(int value, string name) : this(value, name, name)` | 45 |  |
| `SmartEnum(int value, string name, string displayName)` | 47 |  |
| `static void EnsureInitialized()` | 78 | summary>确保注册表已初始化</summary> |
| `static T? FromValue(int value)` | 86 | summary>按值查找</summary> |
| `static T? FromName(string name)` | 93 | summary>按名称查找</summary> |
| `static T? FromDisplayName(string displayName)` | 100 | summary>按显示名称查找</summary> |
| `static bool TryFromValue(int value, out T? result)` | 107 | summary>尝试按值查找</summary> |
| `static bool TryFromName(string name, out T? result)` | 114 | summary>尝试按名称查找</summary> |
| `static bool TryFromDisplayName(string displayName, out T? result)` | 121 | summary>尝试按显示名称查找</summary> |
| `static T? Parse(string input)` | 128 | summary>解析（按名称或值字符串）</summary> |
| `static bool TryParse(string input, out T? result)` | 137 | summary>尝试解析</summary> |
| `static IReadOnlyList<T> GetAll()` | 149 | summary>获取所有已注册的枚举值</summary> |
| `static List<int> GetAllValues()` | 156 | summary>获取所有枚举值的值列表</summary> |
| `static List<string> GetAllNames()` | 159 | summary>获取所有枚举值的名称列表</summary> |
| `static List<string> GetAllDisplayNames()` | 162 | summary>获取所有枚举值的显示名称列表</summary> |
| `static int Count` | 165 | summary>获取枚举值数量</summary> |
| `static bool IsValid(int value)` | 170 | summary>判断指定值是否是有效的枚举值</summary> |
| `static bool IsValidName(string name)` | 177 | summary>判断指定名称是否是有效的枚举值</summary> |
| `static bool InRange(int value, int minValue, int maxValue)` | 184 | summary>判断指定值是否在指定范围内</summary> |
| `static int MinValue` | 190 | summary>获取最小值</summary> |
| `static int MaxValue` | 193 | summary>获取最大值</summary> |
| `string ToNameString()` | 198 | summary>序列化为名称字符串</summary> |
| `string ToValueString()` | 201 | summary>序列化为值字符串</summary> |
| `static T? FromNameString(string nameStr)` | 204 | summary>从名称字符串反序列化</summary> |
| `static T? FromValueString(string valueStr)` | 207 | summary>从值字符串反序列化</summary> |
| `static List<T> GetByTag(string tag)` | 217 | summary>按标签查找枚举值</summary> |
| `static List<T> FilterByTags(params string[] tags)` | 223 | summary>按标签过滤</summary> |
| `override bool Equals(object? obj)` | 231 |  |
| `override int GetHashCode()` | 237 |  |
| `override string ToString()` | 239 |  |
| `static bool operator ==(SmartEnum<T>? a, SmartEnum<T>? b)` | 241 |  |
| `static bool operator !=(SmartEnum<T>? a, SmartEnum<T>? b)` | 248 |  |
| `static explicit operator int(SmartEnum<T> e)` | 250 |  |

#### `YamaEngine.DataSystem.SmartEnumExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/DataSystem/SmartEnumSystem.cs:260`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / SmartEnum 扩展方法。提供 DisplayName、Description、Tags、ToList 等便捷方法。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string GetDisplayName<T>(this SmartEnum<T> e) where T : SmartEnum<T>` | 263 | summary>获取显示名称</summary> |
| `static string GetDescription<T>(this SmartEnum<T> e) where T : SmartEnum<T>` | 267 | summary>获取描述</summary> |
| `static IReadOnlyList<string> GetTags<T>(this SmartEnum<T> e) where T : SmartEnum<T>` | 271 | summary>获取标签列表</summary> |
| `static bool HasTag<T>(this SmartEnum<T> e, string tag) where T : SmartEnum<T>` | 275 | summary>判断是否有指定标签</summary> |
| `static List<T> ToList<T>() where T : SmartEnum<T>` | 279 | summary>获取所有枚举值列表</summary> |
| `static List<(int value, string displayName)> ToDropdownItems<T>()` | 282 | summary>获取下拉列表项（用于 UI）</summary> |
| `static Dictionary<int, string> ToDictionary<T>()` | 287 | summary>获取键值对字典</summary> |
| `static TMeta? GetMeta<T, TMeta>(this SmartEnum<T> e, string key)` | 292 | summary>获取元数据值</summary> |
| `static TMeta? GetMetaRef<T, TMeta>(this SmartEnum<T> e, string key)` | 301 | summary>获取元数据值（引用类型）</summary> |

#### `YamaEngine.DataSystem.SmartEnumRegistry`

- 类别：`public static class`
- 声明位置：`YamaEngine/DataSystem/SmartEnumSystem.cs:318`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 全局智能枚举注册表。管理所有 SmartEnum 类型及其值。 / 提供跨类型的枚举查找和统计。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void RegisterEnumType<T>() where T : SmartEnum<T>` | 323 | summary>注册一个智能枚举类型</summary> |
| `static List<T> GetValues<T>() where T : SmartEnum<T>` | 334 | summary>获取指定类型的所有枚举值</summary> |
| `static IReadOnlyList<object>? GetValues(string typeName)` | 337 | summary>按类型名获取枚举值列表</summary> |
| `static IReadOnlyList<Type> GetRegisteredTypes()` | 346 | summary>获取所有已注册的枚举类型</summary> |
| `static object? Parse(Type enumType, string valueStr)` | 349 | summary>按值字符串解析指定类型的枚举值</summary> |

### 源文件 `YamaEngine/DataSystem/TagSystem.cs`

该文件 519 行；下列 5 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Text`

#### `YamaEngine.DataSystem.GameplayTag`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/TagSystem.cs:21`
- 继承/泛型尾缀：`: IEquatable<GameplayTag>, IComparable<GameplayTag>`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / GameplayTag：层级标签。每个标签可以有父标签。 / 例如 "Weapon.Sword.Fire" 的父链为：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TagName` | 27 | summary>标签的完整字符串（如 "Weapon.Sword.Fire"）</summary> |
| `string ShortName` | 30 | summary>标签的简短名称（最后一段，如 "Fire"）</summary> |
| `GameplayTag? ParentTag` | 33 | summary>父标签（null 表示根标签）</summary> |
| `int Depth` | 36 | summary>标签深度（层数，根标签为 1）</summary> |
| `string RequestedName` | 39 | summary>标签请求名称（用于编辑器显示的简短路径）</summary> |
| `string Comment` | 42 | summary>标签注释</summary> |
| `static GameplayTag Get(string tagName)` | 56 | summary> |
| `static bool TryGet(string tagName, out GameplayTag? tag)` | 79 | summary>尝试获取标签（不存在返回 false）</summary> |
| `static IReadOnlyList<GameplayTag> GetAllTags()` | 86 | summary>获取所有已注册的标签</summary> |
| `bool Matches(GameplayTag other)` | 89 | summary>判断此标签是否匹配或包含指定标签</summary> |
| `bool IsChildOf(GameplayTag parent)` | 99 | summary>判断此标签是否是指定标签的子标签（或自身）</summary> |
| `string[] GetTagHierarchy()` | 116 | summary>获取从根到此标签的完整路径</summary> |
| `bool Equals(GameplayTag? other)` | 129 |  |
| `override bool Equals(object? obj)` | 132 |  |
| `override int GetHashCode()` | 134 |  |
| `override string ToString()` | 136 |  |
| `int CompareTo(GameplayTag? other)` | 138 |  |
| `static bool operator ==(GameplayTag? a, GameplayTag? b)` | 141 |  |
| `static bool operator !=(GameplayTag? a, GameplayTag? b)` | 143 |  |

#### `YamaEngine.DataSystem.GameplayTagContainer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/TagSystem.cs:154`
- 继承/泛型尾缀：`: IEquatable<GameplayTagContainer>`
- 公开/受保护成员：30
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 标签集合。管理一组 GameplayTag，支持添加/移除/包含/过滤/匹配 / 联合/交集/差集操作。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 159 | summary>标签数量</summary> |
| `bool IsEmpty` | 162 | summary>是否为空</summary> |
| `event Action<GameplayTag>? OnTagAdded` | 165 | summary>标签添加事件</summary> |
| `event Action<GameplayTag>? OnTagRemoved` | 167 | summary>标签移除事件</summary> |
| `bool Add(GameplayTag tag)` | 170 | summary>添加标签</summary> |
| `bool Add(string tagName)` | 182 | summary>通过字符串添加标签</summary> |
| `void AddRange(params GameplayTag[] tags)` | 185 | summary>添加多个标签</summary> |
| `void AddRange(params string[] tagNames)` | 191 | summary>添加字符串标签数组</summary> |
| `void AddTags(GameplayTagContainer other)` | 197 | summary>添加另一个容器的所有标签（联合）</summary> |
| `bool Remove(GameplayTag tag)` | 204 | summary>移除标签</summary> |
| `bool Remove(string tagName)` | 215 | summary>通过字符串移除标签</summary> |
| `void RemoveTags(GameplayTagContainer other)` | 223 | summary>移除另一个容器的所有标签（差集）</summary> |
| `bool Contains(GameplayTag tag)` | 230 | summary>判断是否包含指定标签（精确匹配）</summary> |
| `bool Contains(string tagName)` | 233 | summary>判断是否包含指定标签（字符串匹配）</summary> |
| `bool ContainsTagOrChild(GameplayTag tag)` | 242 | summary> |
| `bool Matches(GameplayTagContainer other)` | 248 | summary>判断此容器是否匹配指定容器（包含对方的任何标签或子标签）</summary> |
| `bool ContainsAll(GameplayTagContainer other)` | 255 | summary>判断此容器是否完全包含指定容器的所有标签</summary> |
| `bool HasAny(GameplayTagContainer other)` | 262 | summary>判断此容器是否有任何标签与指定容器重叠</summary> |
| `bool HasAnyMatching(GameplayTagContainer other)` | 269 | summary>判断此容器是否有任何标签匹配指定标签（包含子标签）</summary> |
| `GameplayTagContainer Filter(Func<GameplayTag, bool> predicate)` | 276 | summary>过滤标签（返回新容器，只包含满足条件的标签）</summary> |
| `IReadOnlyList<GameplayTag> GetAllTags()` | 285 | summary>获取所有标签</summary> |
| `List<string> GetAllTagNames()` | 288 | summary>获取所有标签名</summary> |
| `void Clear()` | 291 | summary>清空所有标签</summary> |
| `GameplayTagContainer Union(GameplayTagContainer other)` | 299 | summary>联合（返回新容器 = this + other）</summary> |
| `GameplayTagContainer Intersect(GameplayTagContainer other)` | 308 | summary>交集（返回新容器 = this ∩ other）</summary> |
| `GameplayTagContainer Except(GameplayTagContainer other)` | 318 | summary>差集（返回新容器 = this - other）</summary> |
| `bool Equals(GameplayTagContainer? other)` | 327 |  |
| `override bool Equals(object? obj)` | 334 |  |
| `override int GetHashCode()` | 336 |  |
| `override string ToString()` | 343 |  |

#### `YamaEngine.DataSystem.TagQueryMatchMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/DataSystem/TagSystem.cs:351`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary>标签查询匹配模式</summary>

#### `YamaEngine.DataSystem.TagQuery`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/TagSystem.cs:364`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 标签查询。定义一组标签的匹配条件，用于过滤和查询。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TagQueryMatchMode MatchMode` | 367 | summary>匹配模式</summary> |
| `TagQuery Require(GameplayTag tag)` | 376 | summary>添加必需标签</summary> |
| `TagQuery Require(string tagName)` | 377 |  |
| `TagQuery Exclude(GameplayTag tag)` | 380 | summary>添加排除标签</summary> |
| `TagQuery Exclude(string tagName)` | 381 |  |
| `bool Matches(GameplayTagContainer container)` | 384 | summary>判断指定标签容器是否匹配此查询</summary> |
| `GameplayTagContainer RequiredTags` | 403 | summary>获取必需标签的只读容器</summary> |
| `GameplayTagContainer ExcludedTags` | 414 | summary>获取排除标签的只读容器</summary> |

#### `YamaEngine.DataSystem.GameplayTagManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DataSystem/TagSystem.cs:432`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.DataSystem`
- 源码注释摘要：summary> / 全局标签管理器。管理标签注册表、标签树、标签查询和建议。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayTagManager Instance` | 435 |  |
| `event Action<GameplayTag>? OnTagRegistered` | 441 | summary>标签注册事件</summary> |
| `event Action<GameplayTag>? OnTagChanged` | 443 | summary>标签变更事件</summary> |
| `GameplayTag RegisterTag(string tagName)` | 448 | summary>注册一个标签（等同于 GameplayTag.Get）</summary> |
| `void RegisterTags(params string[] tagNames)` | 472 | summary>批量注册标签</summary> |
| `GameplayTag? GetTag(string tagName)` | 478 | summary>获取标签</summary> |
| `bool HasTag(string tagName)` | 482 | summary>判断标签是否存在</summary> |
| `List<GameplayTag> GetChildTags(string parentTagName)` | 485 | summary>获取子标签列表</summary> |
| `IReadOnlyList<GameplayTag> GetAllTags()` | 491 | summary>获取所有已注册标签</summary> |
| `List<GameplayTag> SearchTags(string prefix, int maxResults = 20)` | 494 | summary>按前缀搜索标签（自动补全建议）</summary> |
| `List<GameplayTagContainer> Query(TagQuery query, IEnumerable<GameplayTagContainer> sources)` | 504 | summary>执行标签查询</summary> |
| `void Clear()` | 513 | summary>清空所有标签</summary> |

