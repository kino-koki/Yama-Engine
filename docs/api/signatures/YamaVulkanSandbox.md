# 签名倒排索引 · `YamaVulkanSandbox`

> 32 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 32 |
| 不同成员名 | 29 |
| 涉及类型 | 2 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `1` | `DeferredPBRSandbox` | `uint InstanceCount;  // 1 = visible, 0 = culled` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 202 |
| `100` | `DeferredPBRSandbox` | `uint FirstIndex;   // 100` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 192 |
| `104` | `DeferredPBRSandbox` | `uint BaseVertex;   // 104` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 193 |
| `108` | `DeferredPBRSandbox` | `uint Pad;          // 108` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 194 |
| `63` | `DeferredPBRSandbox` | `Matrix4x4 World;   // 0-63` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 188 |
| `96` | `DeferredPBRSandbox` | `uint IndexCount;   // 96` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 191 |
| `Color` | `DeferredPBRSandbox` | `Vector4 Color` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 175 |
| `DeferredPBRSandbox` | `DeferredPBRSandbox` | `DeferredPBRSandbox(IWindow window)` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 234 |
| `Dispose` | `DeferredPBRSandbox` | `void Dispose()` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 3307 |
| `Dispose` | `VulkanTriangleRenderer` | `void Dispose()` | `YamaVulkanSandbox/VulkanTriangleRenderer.cs` | 947 |
| `IndexCount` | `DeferredPBRSandbox` | `uint IndexCount` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 173 |
| `IndexOffset` | `DeferredPBRSandbox` | `uint IndexOffset` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 172 |
| `Initialize` | `DeferredPBRSandbox` | `void Initialize()` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 239 |
| `Initialize` | `VulkanTriangleRenderer` | `void Initialize()` | `YamaVulkanSandbox/VulkanTriangleRenderer.cs` | 241 |
| `ItemCount` | `DeferredPBRSandbox` | `uint ItemCount` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 218 |
| `P0` | `DeferredPBRSandbox` | `Vector4 P0` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 212 |
| `P1` | `DeferredPBRSandbox` | `Vector4 P1` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 213 |
| `P2` | `DeferredPBRSandbox` | `Vector4 P2` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 214 |
| `P3` | `DeferredPBRSandbox` | `Vector4 P3` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 215 |
| `P4` | `DeferredPBRSandbox` | `Vector4 P4` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 216 |
| `P5` | `DeferredPBRSandbox` | `Vector4 P5` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 217 |
| `PBR` | `DeferredPBRSandbox` | `Vector4 PBR` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 176 |
| `RenderFrame` | `DeferredPBRSandbox` | `void RenderFrame()` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 270 |
| `RenderFrame` | `VulkanTriangleRenderer` | `void RenderFrame()` | `YamaVulkanSandbox/VulkanTriangleRenderer.cs` | 260 |
| `VulkanTriangleRenderer` | `VulkanTriangleRenderer` | `VulkanTriangleRenderer(IWindow window)` | `YamaVulkanSandbox/VulkanTriangleRenderer.cs` | 236 |
| `World` | `DeferredPBRSandbox` | `Matrix4x4 World` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 174 |
| `baseInstance` | `DeferredPBRSandbox` | `uint FirstInstance;  // baseInstance = itemIndex + 1` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 205 |
| `baseVertex` | `DeferredPBRSandbox` | `int VertexOffset;    // baseVertex` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 204 |
| `firstIndex` | `DeferredPBRSandbox` | `uint FirstIndex;     // firstIndex` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 203 |
| `indexCount` | `DeferredPBRSandbox` | `uint VertexCount;    // indexCount` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 201 |
| `x` | `DeferredPBRSandbox` | `Vector4 PBR;       // 80-95  x=roughness, y=ao, z=emissiveStrength` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 190 |
| `xyz` | `DeferredPBRSandbox` | `Vector4 Color;     // 64-79  xyz=albedo, w=metallic` | `YamaVulkanSandbox/DeferredPBRSandbox.cs` | 189 |
