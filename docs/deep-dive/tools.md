# 深度说明 · tools

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 4 |
| 公开/受保护成员 | 4 |
| 源码行数 | 231 |
| 命名空间 | 2 |
| 外部 using 命名空间 | 2 |
| 平均成员/类型 | 1.0 |

---

## 结构画像

本组共 4 个类型声明，类型形态分布：`class` 4。
公开/受保护成员 4 个，平均每个类型 1.0 个。
命名空间分布：`PhysDiag` 3、`(global)` 1。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `tools/NanRepro/Program.cs` | 96 | 1 | 1 |
| `tools/NanRepro/ManifoldDiag.cs` | 82 | 2 | 2 |
| `tools/NanRepro/FrictionKineticDiag.cs` | 53 | 1 | 1 |

## 行数最高的十个文件

- `tools/NanRepro/Program.cs` — 96 行
- `tools/NanRepro/ManifoldDiag.cs` — 82 行
- `tools/NanRepro/FrictionKineticDiag.cs` — 53 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Numerics` | 4 |
| `YamaEngine.Physics.Real` | 4 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/tools.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `FrictionKineticDiag` | `class` | 1 | `tools/NanRepro/FrictionKineticDiag.cs` | 9 |
| `ManifoldDiag` | `class` | 1 | `tools/NanRepro/ManifoldDiag.cs` | 9 |
| `EngineExt` | `class` | 1 | `tools/NanRepro/ManifoldDiag.cs` | 69 |
| `NanRepro` | `class` | 1 | `tools/NanRepro/Program.cs` | 5 |
