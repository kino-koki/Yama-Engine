# API 参考 · YamaVulkanSandbox

> 源码目录 `YamaVulkanSandbox` 下 4 个 C# 文件、4 个类型声明、32 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 4 |
| 类型声明 | 4 |
| 公开/受保护成员 | 32 |
| 带 XML/行注释的类型 | 0 |
| 源码行数（含注释与空行） | 4555 |
| 涉及命名空间 | 2 |

---

## 本组命名空间

- `YamaVulkanSandbox` — 3 个类型
- `(global)` — 1 个类型

## 类型与成员

### 源文件 `YamaVulkanSandbox/DeferredPBRSandbox.cs`

该文件 3443 行；下列 1 个类型声明。
文件级 using（12）：`Silk.NET.Core`, `Silk.NET.Core.Native`, `Silk.NET.Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Extensions.EXT`, `Silk.NET.Vulkan.Extensions.KHR`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `Silk.NET.Windowing`, `System`, `System.IO`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaVulkanSandbox.DeferredPBRSandbox`

- 类别：`internal unsafe class`
- 声明位置：`YamaVulkanSandbox/DeferredPBRSandbox.cs:26`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：28
- 命名空间：`YamaVulkanSandbox`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint IndexOffset` | 172 |  |
| `uint IndexCount` | 173 |  |
| `Matrix4x4 World` | 174 |  |
| `Vector4 Color` | 175 |  |
| `Vector4 PBR` | 176 |  |
| `Matrix4x4 World;   // 0-63` | 188 |  |
| `Vector4 Color;     // 64-79  xyz=albedo, w=metallic` | 189 |  |
| `Vector4 PBR;       // 80-95  x=roughness, y=ao, z=emissiveStrength` | 190 |  |
| `uint IndexCount;   // 96` | 191 |  |
| `uint FirstIndex;   // 100` | 192 |  |
| `uint BaseVertex;   // 104` | 193 |  |
| `uint Pad;          // 108` | 194 |  |
| `uint VertexCount;    // indexCount` | 201 |  |
| `uint InstanceCount;  // 1 = visible, 0 = culled` | 202 |  |
| `uint FirstIndex;     // firstIndex` | 203 |  |
| `int VertexOffset;    // baseVertex` | 204 |  |
| `uint FirstInstance;  // baseInstance = itemIndex + 1` | 205 |  |
| `Vector4 P0` | 212 |  |
| `Vector4 P1` | 213 |  |
| `Vector4 P2` | 214 |  |
| `Vector4 P3` | 215 |  |
| `Vector4 P4` | 216 |  |
| `Vector4 P5` | 217 |  |
| `uint ItemCount` | 218 |  |
| `DeferredPBRSandbox(IWindow window)` | 234 |  |
| `void Initialize()` | 239 |  |
| `void RenderFrame()` | 270 |  |
| `void Dispose()` | 3307 |  |

### 源文件 `YamaVulkanSandbox/InspectTypes.cs`

该文件 64 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Reflection`

#### `InspectTypes`

- 类别：`internal class`
- 声明位置：`YamaVulkanSandbox/InspectTypes.cs:4`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`(global)`

### 源文件 `YamaVulkanSandbox/Program.cs`

该文件 72 行；下列 1 个类型声明。
文件级 using（3）：`Silk.NET.Core`, `Silk.NET.Maths`, `Silk.NET.Windowing`

#### `YamaVulkanSandbox.Program`

- 类别：`internal static class`
- 声明位置：`YamaVulkanSandbox/Program.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaVulkanSandbox`

### 源文件 `YamaVulkanSandbox/VulkanTriangleRenderer.cs`

该文件 976 行；下列 1 个类型声明。
文件级 using（9）：`Silk.NET.Core`, `Silk.NET.Core.Native`, `Silk.NET.Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Extensions.KHR`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `Silk.NET.Windowing`, `System`, `System.Runtime.InteropServices`

#### `YamaVulkanSandbox.VulkanTriangleRenderer`

- 类别：`internal unsafe class`
- 声明位置：`YamaVulkanSandbox/VulkanTriangleRenderer.cs:18`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaVulkanSandbox`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VulkanTriangleRenderer(IWindow window)` | 236 |  |
| `void Initialize()` | 241 |  |
| `void RenderFrame()` | 260 |  |
| `void Dispose()` | 947 |  |

