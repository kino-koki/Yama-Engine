# 深度说明 · YamaCLI

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 5 |
| 类型声明 | 5 |
| 公开/受保护成员 | 15 |
| 源码行数 | 918 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 11 |
| 平均成员/类型 | 3.0 |

---

## 结构画像

本组共 5 个类型声明，类型形态分布：`class` 5。
公开/受保护成员 15 个，平均每个类型 3.0 个。
命名空间分布：`YamaCLI` 5。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaCLI/Program.cs` | 248 | 1 | 1 |
| `YamaCLI/SceneCommand.cs` | 188 | 1 | 1 |
| `YamaCLI/CookCommand.cs` | 172 | 1 | 1 |
| `YamaCLI/CliSupport.cs` | 158 | 1 | 11 |
| `YamaCLI/ExportCommand.cs` | 152 | 1 | 1 |

## 行数最高的十个文件

- `YamaCLI/Program.cs` — 248 行
- `YamaCLI/SceneCommand.cs` — 188 行
- `YamaCLI/CookCommand.cs` — 172 行
- `YamaCLI/CliSupport.cs` — 158 行
- `YamaCLI/ExportCommand.cs` — 152 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Text.Json.Nodes` | 4 |
| `System.Text.Json` | 3 |
| `YamaEngine.Assets` | 3 |
| `YamaEngine.Projects` | 3 |
| `System.Security.Cryptography` | 2 |
| `System.Text` | 1 |
| `YamaEngine.Core` | 1 |
| `YamaEngine.Runtime` | 1 |
| `System.Globalization` | 1 |
| `System.Numerics` | 1 |
| `YamaEngine.Scenes` | 1 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/YamaCLI.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `Cli` | `class` | 11 | `YamaCLI/CliSupport.cs` | 14 |
| `CookCommand` | `class` | 1 | `YamaCLI/CookCommand.cs` | 19 |
| `ExportCommand` | `class` | 1 | `YamaCLI/ExportCommand.cs` | 13 |
| `Program` | `class` | 1 | `YamaCLI/Program.cs` | 12 |
| `SceneCommand` | `class` | 1 | `YamaCLI/SceneCommand.cs` | 19 |
