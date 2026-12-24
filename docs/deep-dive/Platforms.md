# 深度说明 · Platforms

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 1 |
| 类型声明 | 16 |
| 公开/受保护成员 | 194 |
| 源码行数 | 994 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 4 |
| 平均成员/类型 | 12.12 |

---

## 结构画像

本组共 16 个类型声明，类型形态分布：`struct` 7、`class` 6、`enum` 2、`interface` 1。
公开/受保护成员 194 个，平均每个类型 12.12 个。
命名空间分布：`YamaEngine.Platforms` 16。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 994 | 16 | 194 |

## 行数最高的十个文件

- `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` — 994 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 16 |
| `System.IO` | 16 |
| `System.Linq` | 16 |
| `System.Runtime.InteropServices` | 16 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Platforms.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `ConsolePlatform` | `enum` | 0 | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 12 |
| `SystemUIType` | `enum` | 0 | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 26 |
| `ControllerState` | `struct` | 24 | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 41 |
| `ConsoleGPUInfo` | `struct` | 10 | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 72 |
| `MemoryInfo` | `struct` | 6 | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 89 |
| `StorageInfo` | `struct` | 6 | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 102 |
| `VibrationParams` | `struct` | 5 | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 115 |
| `Resolution` | `struct` | 4 | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 127 |
| `AchievementInfo` | `struct` | 6 | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 138 |
| `IConsoleSDK` | `interface` | 0 | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 152 |
| `NullConsoleSDK` | `class` | 26 | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 193 |
| `PS5SDKStub` | `class` | 26 | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 288 |
| `XboxSDKStub` | `class` | 27 | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 459 |
| `SwitchSDKStub` | `class` | 26 | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 637 |
| `SteamDeckSDK` | `class` | 26 | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 803 |
| `ConsoleSDKFactory` | `class` | 2 | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 913 |
