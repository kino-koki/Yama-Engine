# API 参考 · Config

> 源码目录 `Config` 下 2 个 C# 文件、14 个类型声明、95 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 2 |
| 类型声明 | 14 |
| 公开/受保护成员 | 95 |
| 带 XML/行注释的类型 | 4 |
| 源码行数（含注释与空行） | 1036 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Config` — 14 个类型

## 类型与成员

### 源文件 `YamaEngine/Config/ConfigManager.cs`

该文件 428 行；下列 6 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.IO`, `System.Text`, `System.Text.Json`, `System.Text.Json.Serialization`

#### `YamaEngine.Config.ConfigValue`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Config/ConfigManager.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Config`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ConfigValue(object? value)` | 24 |  |
| `bool AsBool` | 26 |  |
| `int AsInt` | 27 |  |
| `float AsFloat` | 28 |  |
| `string AsString` | 29 |  |
| `T As<T>() where T : class` | 31 |  |
| `bool IsNull` | 32 |  |
| `override string ToString()` | 33 |  |

#### `YamaEngine.Config.ConfigLayer`

- 类别：`public enum`
- 声明位置：`YamaEngine/Config/ConfigManager.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Config`

#### `YamaEngine.Config.ConfigChangedEventArgs`

- 类别：`public class`
- 声明位置：`YamaEngine/Config/ConfigManager.cs:53`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Config`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Key` | 55 |  |
| `ConfigValue OldValue` | 56 |  |
| `ConfigValue NewValue` | 57 |  |
| `ConfigLayer SourceLayer` | 58 |  |
| `ConfigChangedEventArgs(string key, ConfigValue oldValue, ConfigValue newValue, ConfigLayer layer)` | 60 |  |

#### `YamaEngine.Config.ConfigSection`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Config/ConfigManager.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Config`
- 源码注释摘要：summary> / 配置节将键分组成逻辑单元。每个节可独立序列化/反序列化。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 77 |  |
| `ConfigSection(string name)` | 79 |  |
| `object? this[string key]` | 81 |  |
| `bool HasKey(string key)` | 93 |  |
| `IEnumerable<string> Keys` | 94 |  |
| `int Count` | 95 |  |
| `void Clear()` | 97 |  |
| `Dictionary<string, object?> ToDictionary()` | 99 |  |
| `void FromDictionary(Dictionary<string, object?> source)` | 107 |  |

#### `YamaEngine.Config.ConfigManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Config/ConfigManager.cs:120`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Config`
- 源码注释摘要：summary> / yama引擎分层配置系统。提供 "引擎默认 → 项目 → 用户 → 命令行" 四层覆盖。 / 自动序列化到 JSON 文件，支持热重载。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ConfigManager Instance` | 123 |  |
| `string ProjectConfigPath` | 130 |  |
| `string UserConfigPath` | 131 |  |
| `event EventHandler<ConfigChangedEventArgs>? OnConfigChanged` | 134 |  |
| `void Initialize(string projectPath, string userPath)` | 146 |  |
| `ConfigValue Get(string section, string key)` | 162 |  |
| `T Get<T>(string section, string key, T defaultValue)` | 174 | summary>获取配置，不存在则返回默认值。</summary> |
| `ConfigSection GetSection(string section)` | 190 | summary>获取配置节的所有键值对。</summary> |
| `IEnumerable<string> GetSectionNames()` | 204 |  |
| `void Set(string section, string key, object? value, ConfigLayer layer = ConfigLayer.User)` | 214 |  |
| `void SetSection(ConfigSection section, ConfigLayer layer = ConfigLayer.User)` | 244 |  |
| `void Save(ConfigLayer layer, string? filePath = null)` | 251 |  |
| `void Reload(ConfigLayer layer, string? filePath = null)` | 279 |  |
| `void RegisterCVar(string section, string key, object? defaultValue)` | 289 | summary>注册一个 CVar 类型键（默认为字符串值）。</summary> |
| `void Reset()` | 397 |  |

#### `YamaEngine.Config.PlatformTraits`

- 类别：`public static class`
- 声明位置：`YamaEngine/Config/ConfigManager.cs:409`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Config`
- 源码注释摘要：summary> / 平台特性检测。引擎预处理器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool IsWindows` | 411 |  |
| `static bool IsLinux` | 412 |  |
| `static bool IsMacOS` | 413 |  |
| `static bool Is64Bit` | 414 |  |
| `static bool IsDevelopment` | 415 |  |
| `static bool IsEditor` | 421 |  |

### 源文件 `YamaEngine/Config/ConsoleVariables.cs`

该文件 608 行；下列 8 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Globalization`

#### `YamaEngine.Config.CVarType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Config/ConsoleVariables.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Config`

#### `YamaEngine.Config.CVarFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/Config/ConsoleVariables.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Config`

#### `YamaEngine.Config.LogLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Config/ConsoleVariables.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Config`
- 源码注释摘要：summary> / 引擎级日志级别。供 Logger / 各子系统统一引用（YamaEngine.Config.LogLevel）。 / 数值顺序与严重程度递增一致，便于按阈值过滤。

#### `YamaEngine.Config.ConsoleVariable`

- 类别：`public class`
- 声明位置：`YamaEngine/Config/ConsoleVariables.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Config`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 55 |  |
| `string Description` | 56 |  |
| `CVarType Type` | 57 |  |
| `CVarFlags Flags` | 58 |  |
| `string DefaultValue` | 59 |  |
| `string CurrentValue` | 60 |  |
| `float MinValue` | 61 |  |
| `float MaxValue` | 62 |  |
| `List<string> AllowedValues = new()` | 63 |  |
| `int Order` | 64 |  |
| `Action<ConsoleVariable>? OnChanged` | 65 |  |
| `T GetAs<T>()` | 67 |  |
| `void SetValue(object value)` | 95 |  |
| `void Reset()` | 123 |  |

#### `YamaEngine.Config.ConsoleLogMessage`

- 类别：`public class`
- 声明位置：`YamaEngine/Config/ConsoleVariables.cs:129`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Config`

#### `YamaEngine.Config.LogLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Config/ConsoleVariables.cs:131`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Config`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Message` | 132 |  |
| `LogLevel Level` | 133 |  |
| `DateTime Timestamp` | 134 |  |
| `string Category` | 135 |  |
| `override string ToString()` | 137 |  |

#### `YamaEngine.Config.ConsoleCommand`

- 类别：`public class`
- 声明位置：`YamaEngine/Config/ConsoleVariables.cs:143`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Config`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 145 |  |
| `string Description` | 146 |  |
| `string Usage` | 147 |  |
| `int ExpectedArgs` | 148 |  |
| `CVarFlags Flags` | 149 |  |
| `Action<string[]> Action` | 150 |  |
| `Func<string[], string>? Func` | 151 |  |
| `string Execute(string[] args)` | 153 |  |

#### `YamaEngine.Config.ConsoleVariableSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Config/ConsoleVariables.cs:168`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Config`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Dictionary<string, ConsoleVariable> Variables = new(StringComparer.OrdinalIgnoreCase)` | 170 |  |
| `readonly Dictionary<string, ConsoleCommand> Commands = new(StringComparer.OrdinalIgnoreCase)` | 171 |  |
| `readonly List<ConsoleLogMessage> History = new()` | 172 |  |
| `int VariableCount` | 178 |  |
| `int CommandCount` | 179 |  |
| `int HistoryCount` | 180 |  |
| `event Action<ConsoleLogMessage>? OnLogMessage` | 181 |  |
| `event Action<string, string>? OnVariableChanged` | 183 | summary>变量值变更事件 (name, newValue)。</summary> |
| `ConsoleVariableSystem()` | 185 |  |
| `ConsoleVariable Register(string name, string defaultValue, string description, CVarFlags flags = CVarFlags.SaveToConfig, float min = float.MinValue, float max = float.MaxValue)` | 405 |  |
| `void RegisterCommand(string name, string description, Action<string[]> action, CVarFlags flags = CVarFlags.None, string usage = "")` | 425 |  |
| `void RegisterCommand(string name, string description, Func<string[], string> func, CVarFlags flags = CVarFlags.None, string usage = "")` | 437 |  |
| `T Get<T>(string name, T defaultValue)` | 449 |  |
| `float Get(string name, float defaultValue)` | 456 |  |
| `int Get(string name, int defaultValue)` | 457 |  |
| `bool Get(string name, bool defaultValue)` | 458 |  |
| `string Get(string name, string defaultValue)` | 459 |  |
| `bool TrySet(string name, string value)` | 461 |  |
| `string ExecuteCommand(string commandLine)` | 472 |  |
| `void Log(ConsoleLogMessage.LogLevel level, string message, string category = "Console")` | 510 |  |
| `void SaveConfig(string path)` | 535 |  |
| `void LoadConfig(string path)` | 553 |  |
| `List<ConsoleVariable> FindByPrefix(string prefix)` | 585 |  |
| `List<ConsoleVariable> FindByFlags(CVarFlags flags)` | 594 |  |
| `void ResetAll()` | 603 |  |

