# 深度说明 · Jobs

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 1 |
| 类型声明 | 11 |
| 公开/受保护成员 | 39 |
| 源码行数 | 551 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 5 |
| 平均成员/类型 | 3.55 |

---

## 结构画像

本组共 11 个类型声明，类型形态分布：`class` 5、`interface` 3、`struct` 2、`enum` 1。
公开/受保护成员 39 个，平均每个类型 3.55 个。
命名空间分布：`YamaEngine.Jobs` 11。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Jobs/JobSystem.cs` | 551 | 11 | 39 |

## 行数最高的十个文件

- `YamaEngine/Jobs/JobSystem.cs` — 551 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Concurrent` | 11 |
| `System.Collections.Generic` | 11 |
| `System.Diagnostics` | 11 |
| `System.Runtime.CompilerServices` | 11 |
| `System.Threading` | 11 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Jobs.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `IJob` | `interface` | 0 | `YamaEngine/Jobs/JobSystem.cs` | 20 |
| `IJob` | `interface` | 0 | `YamaEngine/Jobs/JobSystem.cs` | 26 |
| `JobPriority` | `enum` | 0 | `YamaEngine/Jobs/JobSystem.cs` | 32 |
| `JobHandle` | `struct` | 9 | `YamaEngine/Jobs/JobSystem.cs` | 46 |
| `IJobParallelFor` | `interface` | 0 | `YamaEngine/Jobs/JobSystem.cs` | 84 |
| `WorkStealingDeque` | `class` | 5 | `YamaEngine/Jobs/JobSystem.cs` | 93 |
| `JobEntry` | `struct` | 4 | `YamaEngine/Jobs/JobSystem.cs` | 137 |
| `CombinedJobState` | `class` | 2 | `YamaEngine/Jobs/JobSystem.cs` | 146 |
| `JobSystem` | `class` | 16 | `YamaEngine/Jobs/JobSystem.cs` | 164 |
| `JobCompletionState` | `class` | 2 | `YamaEngine/Jobs/JobSystem.cs` | 533 |
| `NativeJob` | `class` | 1 | `YamaEngine/Jobs/JobSystem.cs` | 542 |
