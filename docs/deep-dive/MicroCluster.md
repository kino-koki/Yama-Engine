# 深度说明 · MicroCluster

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 5 |
| 类型声明 | 29 |
| 公开/受保护成员 | 191 |
| 源码行数 | 3816 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 9 |
| 平均成员/类型 | 6.59 |

---

## 结构画像

本组共 29 个类型声明，类型形态分布：`struct` 17、`class` 12。
公开/受保护成员 191 个，平均每个类型 6.59 个。
命名空间分布：`YamaEngine.MicroCluster` 29。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 1611 | 15 | 28 |
| `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 1514 | 9 | 103 |
| `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 422 | 1 | 34 |
| `YamaEngine/MicroCluster/MicroClusterStreaming.cs` | 138 | 2 | 11 |
| `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 131 | 2 | 15 |

## 行数最高的十个文件

- `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` — 1611 行
- `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` — 1514 行
- `YamaEngine/MicroCluster/MicroClusterVisibility.cs` — 422 行
- `YamaEngine/MicroCluster/MicroClusterStreaming.cs` — 138 行
- `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` — 131 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Runtime.InteropServices` | 24 |
| `YamaEngine.Rendering` | 16 |
| `System.Collections.Generic` | 14 |
| `System.IO` | 11 |
| `System.Text` | 9 |
| `YamaEngine.RHI` | 5 |
| `System.Numerics` | 3 |
| `System.Linq` | 2 |
| `System.Threading.Tasks` | 2 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `MicroClusterVisibility` | 6 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/MicroCluster.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `MicroClusterClusterizer` | `class` | 8 | `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 13 |
| `Triangle` | `class` | 7 | `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 100 |
| `MicroClusterClusterData` | `struct` | 8 | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 22 |
| `MicroClusterVisibilityResult` | `struct` | 5 | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 97 |
| `MicroClusterComputeShaders` | `class` | 1 | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 136 |
| `ClusterData` | `struct` | 0 | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 166 |
| `QuantizedVertex` | `struct` | 0 | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 182 |
| `ClusterTriangle` | `struct` | 0 | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 192 |
| `VisibleClusterEntry` | `struct` | 0 | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 201 |
| `FrustumPlanes` | `struct` | 0 | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 212 |
| `EdgeCollapseCandidate` | `struct` | 2 | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 220 |
| `VS_INPUT` | `struct` | 0 | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 638 |
| `VS_OUTPUT` | `struct` | 1 | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 647 |
| `PS_INPUT` | `struct` | 2 | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 796 |
| `IMPOSTOR_VS_INPUT` | `struct` | 0 | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 1255 |
| `IMPOSTOR_VS_OUTPUT` | `struct` | 1 | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 1265 |
| `IMPOSTOR_PS_INPUT` | `struct` | 8 | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 1430 |
| `MicroClusterCluster` | `class` | 25 | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 27 |
| `ClusterVertex` | `struct` | 4 | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 174 |
| `Mesh` | `class` | 11 | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 195 |
| `BitStream` | `class` | 11 | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 244 |
| `PositionQuantizer` | `class` | 4 | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 410 |
| `NormalOctahedralEncoder` | `class` | 4 | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 491 |
| `MicroClusterFileHeader` | `struct` | 16 | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 626 |
| `MicroClusterMeshHeader` | `struct` | 18 | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 726 |
| `MicroClusterDataCompression` | `class` | 10 | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 828 |
| `MicroClusterStreaming` | `class` | 6 | `YamaEngine/MicroCluster/MicroClusterStreaming.cs` | 13 |
| `MicroClusterPage` | `class` | 5 | `YamaEngine/MicroCluster/MicroClusterStreaming.cs` | 130 |
| `MicroClusterVisibility` | `class` | 34 | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 16 |
