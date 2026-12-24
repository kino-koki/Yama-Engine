# 深度说明 · YamaVulkanSandbox

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 4 |
| 类型声明 | 4 |
| 公开/受保护成员 | 32 |
| 源码行数 | 4555 |
| 命名空间 | 2 |
| 外部 using 命名空间 | 11 |
| 平均成员/类型 | 8.0 |

---

## 结构画像

本组共 4 个类型声明，类型形态分布：`class` 4。
公开/受保护成员 32 个，平均每个类型 8.0 个。
命名空间分布：`YamaVulkanSandbox` 3、`(global)` 1。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 3443 | 1 | 28 |
| `YamaVulkanSandbox/VulkanTriangleRenderer.cs` | 976 | 1 | 4 |
| `YamaVulkanSandbox/Program.cs` | 72 | 1 | 0 |
| `YamaVulkanSandbox/InspectTypes.cs` | 64 | 1 | 0 |

## 行数最高的十个文件

- `YamaVulkanSandbox/DeferredPBRSandbox.cs` — 3443 行
- `YamaVulkanSandbox/VulkanTriangleRenderer.cs` — 976 行
- `YamaVulkanSandbox/Program.cs` — 72 行
- `YamaVulkanSandbox/InspectTypes.cs` — 64 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `Silk.NET.Core` | 3 |
| `Silk.NET.Windowing` | 3 |
| `System.Runtime.InteropServices` | 2 |
| `Silk.NET.Core.Native` | 2 |
| `Silk.NET.Vulkan` | 2 |
| `Silk.NET.Vulkan.Extensions.KHR` | 2 |
| `System.IO` | 1 |
| `System.Numerics` | 1 |
| `Silk.NET.Vulkan.Extensions.EXT` | 1 |
| `System.Reflection` | 1 |
| `Silk.NET.Maths` | 1 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/YamaVulkanSandbox.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `DeferredPBRSandbox` | `class` | 28 | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 26 |
| `InspectTypes` | `class` | 0 | `YamaVulkanSandbox/InspectTypes.cs` | 4 |
| `Program` | `class` | 0 | `YamaVulkanSandbox/Program.cs` | 12 |
| `VulkanTriangleRenderer` | `class` | 4 | `YamaVulkanSandbox/VulkanTriangleRenderer.cs` | 18 |
