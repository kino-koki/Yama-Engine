# 签名倒排索引 · `YamaEngine.Config`

> 95 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 95 |
| 不同成员名 | 80 |
| 涉及类型 | 9 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Action` | `ConsoleCommand` | `Action<string[]> Action` | `YamaEngine/Config/ConsoleVariables.cs` | 150 |
| `AsBool` | `ConfigValue` | `bool AsBool` | `YamaEngine/Config/ConfigManager.cs` | 26 |
| `AsFloat` | `ConfigValue` | `float AsFloat` | `YamaEngine/Config/ConfigManager.cs` | 28 |
| `AsInt` | `ConfigValue` | `int AsInt` | `YamaEngine/Config/ConfigManager.cs` | 27 |
| `AsString` | `ConfigValue` | `string AsString` | `YamaEngine/Config/ConfigManager.cs` | 29 |
| `Category` | `LogLevel` | `string Category` | `YamaEngine/Config/ConsoleVariables.cs` | 135 |
| `Clear` | `ConfigSection` | `void Clear()` | `YamaEngine/Config/ConfigManager.cs` | 97 |
| `CommandCount` | `ConsoleVariableSystem` | `int CommandCount` | `YamaEngine/Config/ConsoleVariables.cs` | 179 |
| `ConfigChangedEventArgs` | `ConfigChangedEventArgs` | `ConfigChangedEventArgs(string key, ConfigValue oldValue, ConfigValue newValue, ConfigLayer layer)` | `YamaEngine/Config/ConfigManager.cs` | 60 |
| `ConfigSection` | `ConfigSection` | `ConfigSection(string name)` | `YamaEngine/Config/ConfigManager.cs` | 79 |
| `ConfigValue` | `ConfigValue` | `ConfigValue(object? value)` | `YamaEngine/Config/ConfigManager.cs` | 24 |
| `ConsoleVariableSystem` | `ConsoleVariableSystem` | `ConsoleVariableSystem()` | `YamaEngine/Config/ConsoleVariables.cs` | 185 |
| `Count` | `ConfigSection` | `int Count` | `YamaEngine/Config/ConfigManager.cs` | 95 |
| `CurrentValue` | `ConsoleVariable` | `string CurrentValue` | `YamaEngine/Config/ConsoleVariables.cs` | 60 |
| `DefaultValue` | `ConsoleVariable` | `string DefaultValue` | `YamaEngine/Config/ConsoleVariables.cs` | 59 |
| `Description` | `ConsoleCommand` | `string Description` | `YamaEngine/Config/ConsoleVariables.cs` | 146 |
| `Description` | `ConsoleVariable` | `string Description` | `YamaEngine/Config/ConsoleVariables.cs` | 56 |
| `Execute` | `ConsoleCommand` | `string Execute(string[] args)` | `YamaEngine/Config/ConsoleVariables.cs` | 153 |
| `ExecuteCommand` | `ConsoleVariableSystem` | `string ExecuteCommand(string commandLine)` | `YamaEngine/Config/ConsoleVariables.cs` | 472 |
| `ExpectedArgs` | `ConsoleCommand` | `int ExpectedArgs` | `YamaEngine/Config/ConsoleVariables.cs` | 148 |
| `FindByFlags` | `ConsoleVariableSystem` | `List<ConsoleVariable> FindByFlags(CVarFlags flags)` | `YamaEngine/Config/ConsoleVariables.cs` | 594 |
| `FindByPrefix` | `ConsoleVariableSystem` | `List<ConsoleVariable> FindByPrefix(string prefix)` | `YamaEngine/Config/ConsoleVariables.cs` | 585 |
| `Flags` | `ConsoleCommand` | `CVarFlags Flags` | `YamaEngine/Config/ConsoleVariables.cs` | 149 |
| `Flags` | `ConsoleVariable` | `CVarFlags Flags` | `YamaEngine/Config/ConsoleVariables.cs` | 58 |
| `FromDictionary` | `ConfigSection` | `void FromDictionary(Dictionary<string, object?> source)` | `YamaEngine/Config/ConfigManager.cs` | 107 |
| `Func` | `ConsoleCommand` | `Func<string[], string>? Func` | `YamaEngine/Config/ConsoleVariables.cs` | 151 |
| `Get` | `ConfigManager` | `ConfigValue Get(string section, string key)` | `YamaEngine/Config/ConfigManager.cs` | 162 |
| `Get` | `ConsoleVariableSystem` | `float Get(string name, float defaultValue)` | `YamaEngine/Config/ConsoleVariables.cs` | 456 |
| `Get` | `ConsoleVariableSystem` | `int Get(string name, int defaultValue)` | `YamaEngine/Config/ConsoleVariables.cs` | 457 |
| `Get` | `ConsoleVariableSystem` | `bool Get(string name, bool defaultValue)` | `YamaEngine/Config/ConsoleVariables.cs` | 458 |
| `Get` | `ConsoleVariableSystem` | `string Get(string name, string defaultValue)` | `YamaEngine/Config/ConsoleVariables.cs` | 459 |
| `GetSection` | `ConfigManager` | `ConfigSection GetSection(string section)` | `YamaEngine/Config/ConfigManager.cs` | 190 |
| `GetSectionNames` | `ConfigManager` | `IEnumerable<string> GetSectionNames()` | `YamaEngine/Config/ConfigManager.cs` | 204 |
| `HasKey` | `ConfigSection` | `bool HasKey(string key)` | `YamaEngine/Config/ConfigManager.cs` | 93 |
| `HistoryCount` | `ConsoleVariableSystem` | `int HistoryCount` | `YamaEngine/Config/ConsoleVariables.cs` | 180 |
| `Initialize` | `ConfigManager` | `void Initialize(string projectPath, string userPath)` | `YamaEngine/Config/ConfigManager.cs` | 146 |
| `Instance` | `ConfigManager` | `static ConfigManager Instance` | `YamaEngine/Config/ConfigManager.cs` | 123 |
| `Is64Bit` | `PlatformTraits` | `static bool Is64Bit` | `YamaEngine/Config/ConfigManager.cs` | 414 |
| `IsDevelopment` | `PlatformTraits` | `static bool IsDevelopment` | `YamaEngine/Config/ConfigManager.cs` | 415 |
| `IsEditor` | `PlatformTraits` | `static bool IsEditor` | `YamaEngine/Config/ConfigManager.cs` | 421 |
| `IsLinux` | `PlatformTraits` | `static bool IsLinux` | `YamaEngine/Config/ConfigManager.cs` | 412 |
| `IsMacOS` | `PlatformTraits` | `static bool IsMacOS` | `YamaEngine/Config/ConfigManager.cs` | 413 |
| `IsNull` | `ConfigValue` | `bool IsNull` | `YamaEngine/Config/ConfigManager.cs` | 32 |
| `IsWindows` | `PlatformTraits` | `static bool IsWindows` | `YamaEngine/Config/ConfigManager.cs` | 411 |
| `Key` | `ConfigChangedEventArgs` | `string Key` | `YamaEngine/Config/ConfigManager.cs` | 55 |
| `Keys` | `ConfigSection` | `IEnumerable<string> Keys` | `YamaEngine/Config/ConfigManager.cs` | 94 |
| `Level` | `LogLevel` | `LogLevel Level` | `YamaEngine/Config/ConsoleVariables.cs` | 133 |
| `LoadConfig` | `ConsoleVariableSystem` | `void LoadConfig(string path)` | `YamaEngine/Config/ConsoleVariables.cs` | 553 |
| `Log` | `ConsoleVariableSystem` | `void Log(ConsoleLogMessage.LogLevel level, string message, string category = "Console")` | `YamaEngine/Config/ConsoleVariables.cs` | 510 |
| `MaxValue` | `ConsoleVariable` | `float MaxValue` | `YamaEngine/Config/ConsoleVariables.cs` | 62 |
| `Message` | `LogLevel` | `string Message` | `YamaEngine/Config/ConsoleVariables.cs` | 132 |
| `MinValue` | `ConsoleVariable` | `float MinValue` | `YamaEngine/Config/ConsoleVariables.cs` | 61 |
| `Name` | `ConfigSection` | `string Name` | `YamaEngine/Config/ConfigManager.cs` | 77 |
| `Name` | `ConsoleCommand` | `string Name` | `YamaEngine/Config/ConsoleVariables.cs` | 145 |
| `Name` | `ConsoleVariable` | `string Name` | `YamaEngine/Config/ConsoleVariables.cs` | 55 |
| `NewValue` | `ConfigChangedEventArgs` | `ConfigValue NewValue` | `YamaEngine/Config/ConfigManager.cs` | 57 |
| `OldValue` | `ConfigChangedEventArgs` | `ConfigValue OldValue` | `YamaEngine/Config/ConfigManager.cs` | 56 |
| `OnChanged` | `ConsoleVariable` | `Action<ConsoleVariable>? OnChanged` | `YamaEngine/Config/ConsoleVariables.cs` | 65 |
| `OnConfigChanged` | `ConfigManager` | `event EventHandler<ConfigChangedEventArgs>? OnConfigChanged` | `YamaEngine/Config/ConfigManager.cs` | 134 |
| `OnLogMessage` | `ConsoleVariableSystem` | `event Action<ConsoleLogMessage>? OnLogMessage` | `YamaEngine/Config/ConsoleVariables.cs` | 181 |
| `OnVariableChanged` | `ConsoleVariableSystem` | `event Action<string, string>? OnVariableChanged` | `YamaEngine/Config/ConsoleVariables.cs` | 183 |
| `Order` | `ConsoleVariable` | `int Order` | `YamaEngine/Config/ConsoleVariables.cs` | 64 |
| `ProjectConfigPath` | `ConfigManager` | `string ProjectConfigPath` | `YamaEngine/Config/ConfigManager.cs` | 130 |
| `Register` | `ConsoleVariableSystem` | `ConsoleVariable Register(string name, string defaultValue, string description, CVarFlags flags = CVarFlags.SaveToConfig, float min = float.MinValue, float max = float.MaxValue)` | `YamaEngine/Config/ConsoleVariables.cs` | 405 |
| `RegisterCVar` | `ConfigManager` | `void RegisterCVar(string section, string key, object? defaultValue)` | `YamaEngine/Config/ConfigManager.cs` | 289 |
| `RegisterCommand` | `ConsoleVariableSystem` | `void RegisterCommand(string name, string description, Action<string[]> action, CVarFlags flags = CVarFlags.None, string usage = "")` | `YamaEngine/Config/ConsoleVariables.cs` | 425 |
| `RegisterCommand` | `ConsoleVariableSystem` | `void RegisterCommand(string name, string description, Func<string[], string> func, CVarFlags flags = CVarFlags.None, string usage = "")` | `YamaEngine/Config/ConsoleVariables.cs` | 437 |
| `Reload` | `ConfigManager` | `void Reload(ConfigLayer layer, string? filePath = null)` | `YamaEngine/Config/ConfigManager.cs` | 279 |
| `Reset` | `ConfigManager` | `void Reset()` | `YamaEngine/Config/ConfigManager.cs` | 397 |
| `Reset` | `ConsoleVariable` | `void Reset()` | `YamaEngine/Config/ConsoleVariables.cs` | 123 |
| `ResetAll` | `ConsoleVariableSystem` | `void ResetAll()` | `YamaEngine/Config/ConsoleVariables.cs` | 603 |
| `Save` | `ConfigManager` | `void Save(ConfigLayer layer, string? filePath = null)` | `YamaEngine/Config/ConfigManager.cs` | 251 |
| `SaveConfig` | `ConsoleVariableSystem` | `void SaveConfig(string path)` | `YamaEngine/Config/ConsoleVariables.cs` | 535 |
| `Set` | `ConfigManager` | `void Set(string section, string key, object? value, ConfigLayer layer = ConfigLayer.User)` | `YamaEngine/Config/ConfigManager.cs` | 214 |
| `SetSection` | `ConfigManager` | `void SetSection(ConfigSection section, ConfigLayer layer = ConfigLayer.User)` | `YamaEngine/Config/ConfigManager.cs` | 244 |
| `SetValue` | `ConsoleVariable` | `void SetValue(object value)` | `YamaEngine/Config/ConsoleVariables.cs` | 95 |
| `SourceLayer` | `ConfigChangedEventArgs` | `ConfigLayer SourceLayer` | `YamaEngine/Config/ConfigManager.cs` | 58 |
| `T` | `ConsoleVariable` | `T GetAs<T>()` | `YamaEngine/Config/ConsoleVariables.cs` | 67 |
| `Timestamp` | `LogLevel` | `DateTime Timestamp` | `YamaEngine/Config/ConsoleVariables.cs` | 134 |
| `ToDictionary` | `ConfigSection` | `Dictionary<string, object?> ToDictionary()` | `YamaEngine/Config/ConfigManager.cs` | 99 |
| `ToString` | `ConfigValue` | `override string ToString()` | `YamaEngine/Config/ConfigManager.cs` | 33 |
| `ToString` | `LogLevel` | `override string ToString()` | `YamaEngine/Config/ConsoleVariables.cs` | 137 |
| `TrySet` | `ConsoleVariableSystem` | `bool TrySet(string name, string value)` | `YamaEngine/Config/ConsoleVariables.cs` | 461 |
| `Type` | `ConsoleVariable` | `CVarType Type` | `YamaEngine/Config/ConsoleVariables.cs` | 57 |
| `Usage` | `ConsoleCommand` | `string Usage` | `YamaEngine/Config/ConsoleVariables.cs` | 147 |
| `UserConfigPath` | `ConfigManager` | `string UserConfigPath` | `YamaEngine/Config/ConfigManager.cs` | 131 |
| `VariableCount` | `ConsoleVariableSystem` | `int VariableCount` | `YamaEngine/Config/ConsoleVariables.cs` | 178 |
| `class` | `ConfigValue` | `T As<T>() where T : class` | `YamaEngine/Config/ConfigManager.cs` | 31 |
| `defaultValue` | `ConfigManager` | `T Get<T>(string section, string key, T defaultValue)` | `YamaEngine/Config/ConfigManager.cs` | 174 |
| `defaultValue` | `ConsoleVariableSystem` | `T Get<T>(string name, T defaultValue)` | `YamaEngine/Config/ConsoleVariables.cs` | 449 |
| `key` | `ConfigSection` | `object? this[string key]` | `YamaEngine/Config/ConfigManager.cs` | 81 |
| `new` | `ConsoleVariable` | `List<string> AllowedValues = new()` | `YamaEngine/Config/ConsoleVariables.cs` | 63 |
| `new` | `ConsoleVariableSystem` | `readonly Dictionary<string, ConsoleVariable> Variables = new(StringComparer.OrdinalIgnoreCase)` | `YamaEngine/Config/ConsoleVariables.cs` | 170 |
| `new` | `ConsoleVariableSystem` | `readonly Dictionary<string, ConsoleCommand> Commands = new(StringComparer.OrdinalIgnoreCase)` | `YamaEngine/Config/ConsoleVariables.cs` | 171 |
| `new` | `ConsoleVariableSystem` | `readonly List<ConsoleLogMessage> History = new()` | `YamaEngine/Config/ConsoleVariables.cs` | 172 |
