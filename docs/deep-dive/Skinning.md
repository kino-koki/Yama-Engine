# 深度说明 · Skinning

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 7 |
| 公开/受保护成员 | 44 |
| 源码行数 | 403 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 4 |
| 平均成员/类型 | 6.29 |

---

## 结构画像

本组共 7 个类型声明，类型形态分布：`class` 6、`record` 1。
公开/受保护成员 44 个，平均每个类型 6.29 个。
命名空间分布：`YamaEngine.Skinning` 7。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Skinning/Skeleton.cs` | 264 | 3 | 35 |
| `YamaEngine/Skinning/SkinBinding.cs` | 96 | 3 | 8 |
| `YamaEngine/Skinning/CpuSkinning.cs` | 43 | 1 | 1 |

## 行数最高的十个文件

- `YamaEngine/Skinning/Skeleton.cs` — 264 行
- `YamaEngine/Skinning/SkinBinding.cs` — 96 行
- `YamaEngine/Skinning/CpuSkinning.cs` — 43 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Numerics` | 7 |
| `System.Text.Json` | 6 |
| `YamaEngine.Modeling` | 4 |
| `YamaEngine.Assets` | 3 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Skinning.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `CpuSkinning` | `class` | 1 | `YamaEngine/Skinning/CpuSkinning.cs` | 6 |
| `Bone` | `class` | 5 | `YamaEngine/Skinning/Skeleton.cs` | 7 |
| `Skeleton` | `class` | 12 | `YamaEngine/Skinning/Skeleton.cs` | 16 |
| `SkeletonPose` | `class` | 18 | `YamaEngine/Skinning/Skeleton.cs` | 154 |
| `struct` | `record` | 0 | `YamaEngine/Skinning/SkinBinding.cs` | 7 |
| `VertexWeight` | `class` | 1 | `YamaEngine/Skinning/SkinBinding.cs` | 9 |
| `SkinBinding` | `class` | 7 | `YamaEngine/Skinning/SkinBinding.cs` | 14 |
