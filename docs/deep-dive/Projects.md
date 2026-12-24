# 深度说明 · Projects

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 1 |
| 类型声明 | 2 |
| 公开/受保护成员 | 11 |
| 源码行数 | 126 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 1 |
| 平均成员/类型 | 5.5 |

---

## 结构画像

本组共 2 个类型声明，类型形态分布：`class` 2。
公开/受保护成员 11 个，平均每个类型 5.5 个。
命名空间分布：`YamaEngine.Projects` 2。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Projects/ProjectSystem.cs` | 126 | 2 | 11 |

## 行数最高的十个文件

- `YamaEngine/Projects/ProjectSystem.cs` — 126 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Text.Json` | 2 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Projects.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `YamaProject` | `class` | 7 | `YamaEngine/Projects/ProjectSystem.cs` | 5 |
| `ProjectSystem` | `class` | 4 | `YamaEngine/Projects/ProjectSystem.cs` | 27 |
