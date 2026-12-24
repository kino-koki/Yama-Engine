# 深度说明 · Config

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 2 |
| 类型声明 | 14 |
| 公开/受保护成员 | 95 |
| 源码行数 | 1036 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 6 |
| 平均成员/类型 | 6.79 |

---

## 结构画像

本组共 14 个类型声明，类型形态分布：`class` 8、`enum` 5、`struct` 1。
公开/受保护成员 95 个，平均每个类型 6.79 个。
命名空间分布：`YamaEngine.Config` 14。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Config/ConsoleVariables.cs` | 608 | 8 | 52 |
| `YamaEngine/Config/ConfigManager.cs` | 428 | 6 | 43 |

## 行数最高的十个文件

- `YamaEngine/Config/ConsoleVariables.cs` — 608 行
- `YamaEngine/Config/ConfigManager.cs` — 428 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 14 |
| `System.Globalization` | 8 |
| `System.IO` | 6 |
| `System.Text` | 6 |
| `System.Text.Json` | 6 |
| `System.Text.Json.Serialization` | 6 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Config.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `ConfigValue` | `struct` | 8 | `YamaEngine/Config/ConfigManager.cs` | 20 |
| `ConfigLayer` | `enum` | 0 | `YamaEngine/Config/ConfigManager.cs` | 37 |
| `ConfigChangedEventArgs` | `class` | 5 | `YamaEngine/Config/ConfigManager.cs` | 53 |
| `ConfigSection` | `class` | 9 | `YamaEngine/Config/ConfigManager.cs` | 73 |
| `ConfigManager` | `class` | 15 | `YamaEngine/Config/ConfigManager.cs` | 120 |
| `PlatformTraits` | `class` | 6 | `YamaEngine/Config/ConfigManager.cs` | 409 |
| `CVarType` | `enum` | 0 | `YamaEngine/Config/ConsoleVariables.cs` | 7 |
| `CVarFlags` | `enum` | 0 | `YamaEngine/Config/ConsoleVariables.cs` | 19 |
| `LogLevel` | `enum` | 0 | `YamaEngine/Config/ConsoleVariables.cs` | 41 |
| `ConsoleVariable` | `class` | 14 | `YamaEngine/Config/ConsoleVariables.cs` | 53 |
| `ConsoleLogMessage` | `class` | 0 | `YamaEngine/Config/ConsoleVariables.cs` | 129 |
| `LogLevel` | `enum` | 5 | `YamaEngine/Config/ConsoleVariables.cs` | 131 |
| `ConsoleCommand` | `class` | 8 | `YamaEngine/Config/ConsoleVariables.cs` | 143 |
| `ConsoleVariableSystem` | `class` | 25 | `YamaEngine/Config/ConsoleVariables.cs` | 168 |
