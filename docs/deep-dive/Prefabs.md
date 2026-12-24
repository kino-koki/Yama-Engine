# 深度说明 · Prefabs

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 1 |
| 类型声明 | 7 |
| 公开/受保护成员 | 44 |
| 源码行数 | 563 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 4 |
| 平均成员/类型 | 6.29 |

---

## 结构画像

本组共 7 个类型声明，类型形态分布：`class` 5、`record` 2。
公开/受保护成员 44 个，平均每个类型 6.29 个。
命名空间分布：`YamaEngine.Prefabs` 7。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Prefabs/PrefabSystem.cs` | 563 | 7 | 44 |

## 行数最高的十个文件

- `YamaEngine/Prefabs/PrefabSystem.cs` — 563 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Numerics` | 7 |
| `System.Text.Json` | 7 |
| `YamaEngine.Assets` | 7 |
| `System.Linq` | 7 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Prefabs.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `PrefabAsset` | `class` | 6 | `YamaEngine/Prefabs/PrefabSystem.cs` | 8 |
| `PrefabObject` | `class` | 14 | `YamaEngine/Prefabs/PrefabSystem.cs` | 20 |
| `PrefabOverride` | `class` | 2 | `YamaEngine/Prefabs/PrefabSystem.cs` | 40 |
| `PrefabInstanceData` | `class` | 3 | `YamaEngine/Prefabs/PrefabSystem.cs` | 49 |
| `struct` | `record` | 4 | `YamaEngine/Prefabs/PrefabSystem.cs` | 56 |
| `struct` | `record` | 3 | `YamaEngine/Prefabs/PrefabSystem.cs` | 64 |
| `PrefabSystem` | `class` | 12 | `YamaEngine/Prefabs/PrefabSystem.cs` | 71 |
