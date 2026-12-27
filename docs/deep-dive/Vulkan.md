# 深度说明 · Vulkan

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 17 |
| 类型声明 | 250 |
| 公开/受保护成员 | 2152 |
| 源码行数 | 20815 |
| 命名空间 | 2 |
| 外部 using 命名空间 | 14 |
| 平均成员/类型 | 8.61 |

---

## 结构画像

本组共 250 个类型声明，类型形态分布：`class` 135、`enum` 80、`struct` 33、`interface` 2。
公开/受保护成员 2152 个，平均每个类型 8.61 个。
命名空间分布：`YamaEngine.Vulkan` 168、`YamaEngine.RHI.Vulkan` 82。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2412 | 10 | 255 |
| `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1993 | 29 | 142 |
| `YamaEngine/Vulkan/VulkanDevice.cs` | 1737 | 3 | 51 |
| `YamaEngine/Vulkan/VulkanInterop.cs` | 1710 | 55 | 685 |
| `YamaEngine/Vulkan/VulkanCommandList.cs` | 1707 | 5 | 98 |
| `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1427 | 18 | 107 |
| `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1193 | 22 | 124 |
| `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1127 | 18 | 128 |
| `YamaEngine/Vulkan/VulkanQueryPool.cs` | 1095 | 19 | 104 |
| `YamaEngine/Vulkan/VulkanResources.cs` | 1092 | 8 | 69 |
| `YamaEngine/Vulkan/VulkanDescriptors.cs` | 824 | 6 | 33 |
| `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 817 | 13 | 86 |
| `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 792 | 11 | 65 |
| `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 776 | 13 | 90 |
| `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 742 | 15 | 74 |
| `YamaEngine/Vulkan/VulkanSwapchain.cs` | 688 | 3 | 32 |
| `YamaEngine/Vulkan/VulkanPipeline.cs` | 683 | 2 | 9 |

## 行数最高的十个文件

- `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` — 2412 行
- `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` — 1993 行
- `YamaEngine/Vulkan/VulkanDevice.cs` — 1737 行
- `YamaEngine/Vulkan/VulkanInterop.cs` — 1710 行
- `YamaEngine/Vulkan/VulkanCommandList.cs` — 1707 行
- `YamaEngine/Vulkan/VulkanPipelineCache.cs` — 1427 行
- `YamaEngine/Vulkan/VulkanShaderManager.cs` — 1193 行
- `YamaEngine/Vulkan/VulkanSyncManager.cs` — 1127 行
- `YamaEngine/Vulkan/VulkanQueryPool.cs` — 1095 行
- `YamaEngine/Vulkan/VulkanResources.cs` — 1092 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 250 |
| `System.Runtime.InteropServices` | 250 |
| `Silk.NET.Vulkan` | 195 |
| `System.Runtime.CompilerServices` | 168 |
| `System.Diagnostics` | 153 |
| `System.Threading` | 122 |
| `System.Text` | 66 |
| `System.IO` | 48 |
| `System.Security.Cryptography` | 40 |
| `System.Numerics` | 24 |
| `System.Threading.Tasks` | 23 |
| `Silk.NET.Vulkan.Extensions.EXT` | 23 |
| `Silk.NET.Vulkan.Extensions.KHR` | 16 |
| `System.Collections.Concurrent` | 5 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Vulkan.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `ResourceState` | `struct` | 5 | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 39 |
| `BufferBarrierRequest` | `struct` | 9 | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 49 |
| `ImageBarrierRequest` | `struct` | 10 | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 63 |
| `MemoryBarrierRequest` | `struct` | 4 | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 78 |
| `BarrierOptimizerStats` | `struct` | 7 | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 87 |
| `ResourceStateTracker` | `class` | 9 | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 111 |
| `BarrierBatcher` | `class` | 6 | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 245 |
| `VulkanBarrierOptimizer` | `class` | 12 | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 406 |
| `BarrierPatterns` | `class` | 12 | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 572 |
| `GlobalBarriers` | `class` | 3 | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 680 |
| `BarrierOptimizerMonitor` | `class` | 4 | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 717 |
| `BarrierOptimizerVersion` | `class` | 2 | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 764 |
| `BarrierOptimizerTestStub` | `class` | 3 | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 800 |
| `Win32Interop` | `class` | 2 | `YamaEngine/Vulkan/VulkanCommandList.cs` | 20 |
| `VulkanFence` | `class` | 6 | `YamaEngine/Vulkan/VulkanCommandList.cs` | 33 |
| `VkCommandPoolManager` | `class` | 6 | `YamaEngine/Vulkan/VulkanCommandList.cs` | 95 |
| `VulkanCommandQueue` | `class` | 6 | `YamaEngine/Vulkan/VulkanCommandList.cs` | 186 |
| `VulkanCommandList` | `class` | 78 | `YamaEngine/Vulkan/VulkanCommandList.cs` | 364 |
| `CommandPoolType` | `enum` | 0 | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 35 |
| `CommandBufferLevelExt` | `enum` | 0 | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 48 |
| `CommandPoolStats` | `struct` | 7 | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 55 |
| `CommandPoolWrapper` | `class` | 13 | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 78 |
| `ThreadCommandPools` | `class` | 6 | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 236 |
| `VulkanCommandPoolManager` | `class` | 13 | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 352 |
| `OneTimeCommand` | `struct` | 3 | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 498 |
| `CommandRecordingHelper` | `class` | 7 | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 549 |
| `CommandBufferLeakDetector` | `class` | 10 | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 648 |
| `CommandPoolMonitor` | `class` | 4 | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 714 |
| `CommandPoolVersion` | `class` | 2 | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 761 |
| `DebugColor` | `struct` | 13 | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 35 |
| `DebugMessageSeverity` | `enum` | 0 | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 70 |
| `DebugMessageType` | `enum` | 0 | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 81 |
| `DebugObjectType` | `enum` | 0 | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 90 |
| `DebugMarkerStats` | `struct` | 10 | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 122 |
| `DebugMessenger` | `class` | 3 | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 150 |
| `VulkanDebugMarker` | `class` | 29 | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 234 |
| `DebugScope` | `struct` | 2 | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 482 |
| `QueueDebugScope` | `struct` | 2 | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 505 |
| `DefaultDebugMessageHandler` | `class` | 2 | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 532 |
| `DebugNamingHelper` | `class` | 3 | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 591 |
| `DebugLogger` | `class` | 4 | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 626 |
| `DebugMarkerVersion` | `class` | 2 | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 677 |
| `DebugMarkerExtensions` | `class` | 2 | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 709 |
| `DebugMarkerTestStub` | `class` | 2 | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 730 |
| `DescriptorPoolCreateFlagsExt` | `enum` | 0 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 38 |
| `DescriptorCategory` | `enum` | 0 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 50 |
| `DescriptorPoolQuota` | `struct` | 6 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 67 |
| `DescriptorPoolStats` | `struct` | 7 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 131 |
| `DescriptorPool` | `class` | 10 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 164 |
| `DescriptorPoolHandle` | `struct` | 8 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 299 |
| `DescriptorSetRecycler` | `class` | 4 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 320 |
| `DescriptorPoolGroup` | `class` | 10 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 384 |
| `DescriptorWriter` | `class` | 9 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 590 |
| `BindlessDescriptorManager` | `class` | 12 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 800 |
| `DescriptorSetLayoutCache` | `class` | 5 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1039 |
| `VulkanDescriptorPoolManager` | `class` | 13 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1145 |
| `ThreadLocalDescriptorPool` | `class` | 5 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1298 |
| `DescriptorPoolDebugger` | `class` | 2 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1357 |
| `PipelineLayoutCache` | `class` | 3 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1385 |
| `DescriptorPoolConfigBuilder` | `class` | 4 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1473 |
| `DescriptorUpdateHelper` | `class` | 2 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1501 |
| `IDescriptorAllocator` | `interface` | 0 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1581 |
| `RHIDescriptorAllocator` | `class` | 5 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1590 |
| `DescriptorAllocationHistory` | `class` | 9 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1607 |
| `DescriptorPoolMonitor` | `class` | 4 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1670 |
| `DescriptorPoolVersion` | `class` | 2 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1717 |
| `InlineUniformBlockWriter` | `class` | 4 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1769 |
| `DescriptorAllocationStrategy` | `enum` | 0 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1835 |
| `DescriptorAllocationConfig` | `class` | 6 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1846 |
| `DescriptorPoolManagerFactory` | `class` | 2 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1861 |
| `DescriptorPoolTestStub` | `class` | 2 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1882 |
| `DescriptorPoolGC` | `class` | 5 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1912 |
| `FrameDescriptorTracker` | `class` | 3 | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1957 |
| `VkDescriptorHandleEncoder` | `class` | 1 | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 17 |
| `HandleType` | `enum` | 5 | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 25 |
| `VulkanDescriptorHeap` | `class` | 4 | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 75 |
| `SamplerCache` | `class` | 5 | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 226 |
| `VulkanDescriptorManager` | `class` | 17 | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 396 |
| `SamplerCacheExtensions` | `class` | 1 | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 817 |
| `VulkanNative` | `class` | 4 | `YamaEngine/Vulkan/VulkanDevice.cs` | 43 |
| `VulkanShaderCompiler` | `class` | 5 | `YamaEngine/Vulkan/VulkanDevice.cs` | 72 |
| `VulkanDevice` | `class` | 42 | `YamaEngine/Vulkan/VulkanDevice.cs` | 326 |
| `VkResult` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 77 |
| `VkStructureType` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 102 |
| `VkFormat` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 155 |
| `VkQueueFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 192 |
| `VkBufferUsageFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 193 |
| `VkImageUsageFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 194 |
| `VkImageCreateFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 195 |
| `VkMemoryPropertyFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 196 |
| `VkPipelineStageFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 197 |
| `VkAccessFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 203 |
| `VkImageAspectFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 208 |
| `VkDescriptorSetLayoutCreateFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 209 |
| `VkDescriptorPoolCreateFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 210 |
| `VkShaderStageFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 211 |
| `VkColorComponentFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 216 |
| `VkCommandBufferUsageFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 217 |
| `VkDependencyFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 218 |
| `VkSampleCountFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 219 |
| `VkPipelineCreateFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 220 |
| `VkCompositeAlphaFlagsKHR` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 221 |
| `VkDescriptorBindingFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 222 |
| `VkImageUsageFlagsKHR` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 223 |
| `VkBlendFactor` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 225 |
| `VkBlendOp` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 233 |
| `VkCompareOp` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 239 |
| `VkStencilOp` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 244 |
| `VkCullModeFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 249 |
| `VkPolygonMode` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 251 |
| `VkFrontFace` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 253 |
| `VkPrimitiveTopology` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 255 |
| `VkImageViewType` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 262 |
| `VkDescriptorType` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 264 |
| `VkFilter` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 271 |
| `VkSamplerMipmapMode` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 272 |
| `VkSamplerAddressMode` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 273 |
| `VkBorderColor` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 274 |
| `VkSharingMode` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 275 |
| `VkImageLayout` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 276 |
| `VkDynamicState` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 283 |
| `VkIndexType` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 288 |
| `VkPresentModeKHR` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 289 |
| `VkColorSpaceKHR` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 290 |
| `VkFormatFeatureFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 291 |
| `VkSamplerCreateFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 292 |
| `VkDeviceQueueCreateFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 293 |
| `VkInstanceCreateFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 294 |
| `VkFenceCreateFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 295 |
| `VkSemaphoreCreateFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 296 |
| `VkCommandPoolCreateFlags` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 297 |
| `VkImageTiling` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 298 |
| `VkImageType` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 299 |
| `VkSampleCountFlagBits` | `enum` | 0 | `YamaEngine/Vulkan/VulkanInterop.cs` | 300 |
| `VkComponentSwizzle` | `enum` | 587 | `YamaEngine/Vulkan/VulkanInterop.cs` | 301 |
| `VulkanLoader` | `class` | 7 | `YamaEngine/Vulkan/VulkanInterop.cs` | 1272 |
| `VkApi` | `class` | 91 | `YamaEngine/Vulkan/VulkanInterop.cs` | 1308 |
| `MemoryUsage` | `enum` | 0 | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 38 |
| `AllocationCreateFlags` | `enum` | 32 | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 58 |
| `MemoryBlock` | `class` | 20 | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 149 |
| `MemoryTypePool` | `class` | 30 | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 394 |
| `VulkanMemoryAllocator` | `class` | 22 | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 709 |
| `AllocatorCreateFlags` | `enum` | 10 | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1167 |
| `BudgetStrategy` | `enum` | 43 | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1290 |
| `AllocationStrategy` | `enum` | 56 | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1729 |
| `AllocLogLevel` | `enum` | 13 | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2129 |
| `IAllocatorCallbacks` | `interface` | 29 | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2243 |
| `VulkanRootSignature` | `class` | 3 | `YamaEngine/Vulkan/VulkanPipeline.cs` | 17 |
| `VulkanPipelineState` | `class` | 6 | `YamaEngine/Vulkan/VulkanPipeline.cs` | 112 |
| `PipelineCacheCreateFlagsExt` | `enum` | 0 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 40 |
| `PipelineStateKey` | `struct` | 8 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 56 |
| `PipelineCacheStats` | `struct` | 9 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 69 |
| `PipelineCreateRequest` | `struct` | 7 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 89 |
| `PipelineCreateResult` | `struct` | 7 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 101 |
| `PipelineStateHasher` | `class` | 1 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 120 |
| `PipelineCacheEntry` | `class` | 11 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 245 |
| `BackgroundCompileQueue` | `class` | 7 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 267 |
| `DiskPipelineCache` | `class` | 8 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 363 |
| `VulkanPipelineCache` | `class` | 16 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 490 |
| `VulkanComputePipelineCache` | `class` | 4 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 884 |
| `GraphicsPipelineStateBuilder` | `class` | 13 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 957 |
| `PipelinePreheater` | `class` | 3 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1178 |
| `PipelineCacheMonitor` | `class` | 4 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1215 |
| `PipelineCacheVersion` | `class` | 2 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1262 |
| `ShaderModuleCache` | `class` | 3 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1311 |
| `PipelineCacheStatsExporter` | `class` | 2 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1380 |
| `PipelineCacheTestStub` | `class` | 2 | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1403 |
| `QueryTypeExt` | `enum` | 0 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 39 |
| `PipelineStatisticFlagsExt` | `enum` | 0 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 50 |
| `QueryResultFlagsExt` | `enum` | 0 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 68 |
| `GpuTimestamp` | `struct` | 5 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 82 |
| `GpuTimeRange` | `struct` | 7 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 97 |
| `OcclusionResult` | `struct` | 3 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 111 |
| `PipelineStatsResult` | `struct` | 13 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 119 |
| `QueryPoolStats` | `struct` | 7 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 141 |
| `QueryPool` | `class` | 11 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 163 |
| `TimestampQueryManager` | `class` | 11 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 266 |
| `OcclusionQueryManager` | `class` | 7 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 453 |
| `PipelineStatsQueryManager` | `class` | 6 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 563 |
| `VulkanQueryPoolManager` | `class` | 11 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 692 |
| `GpuProfiler` | `class` | 8 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 815 |
| `FrameTimeTracker` | `class` | 5 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 920 |
| `QueryPoolMonitor` | `class` | 4 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 974 |
| `QueryPoolStatsExporter` | `class` | 1 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 1021 |
| `QueryPoolVersion` | `class` | 2 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 1040 |
| `QueryPoolTestStub` | `class` | 3 | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 1050 |
| `VkFormatMapper` | `class` | 16 | `YamaEngine/Vulkan/VulkanResources.cs` | 17 |
| `VkHelper` | `class` | 5 | `YamaEngine/Vulkan/VulkanResources.cs` | 363 |
| `VkAllocation` | `struct` | 6 | `YamaEngine/Vulkan/VulkanResources.cs` | 409 |
| `VkMemoryAllocator` | `class` | 8 | `YamaEngine/Vulkan/VulkanResources.cs` | 419 |
| `MemoryBlock` | `class` | 10 | `YamaEngine/Vulkan/VulkanResources.cs` | 583 |
| `VulkanBuffer` | `class` | 9 | `YamaEngine/Vulkan/VulkanResources.cs` | 745 |
| `VulkanTexture` | `class` | 9 | `YamaEngine/Vulkan/VulkanResources.cs` | 840 |
| `VkSemaphore` | `class` | 6 | `YamaEngine/Vulkan/VulkanResources.cs` | 1024 |
| `ShaderStageExt` | `enum` | 0 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 41 |
| `ShaderSourceLanguage` | `enum` | 0 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 60 |
| `ShaderOptimizationLevel` | `enum` | 0 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 69 |
| `ShaderCompileResult` | `struct` | 8 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 77 |
| `ShaderReflectionInfo` | `class` | 8 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 93 |
| `DescriptorSetInfo` | `class` | 2 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 106 |
| `DescriptorBindingInfo` | `class` | 7 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 113 |
| `VertexInputAttribute` | `class` | 3 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 125 |
| `ShaderResource` | `class` | 6 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 133 |
| `ShaderManagerStats` | `struct` | 8 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 144 |
| `ShadercNative` | `class` | 30 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 166 |
| `ShadercCompiler` | `class` | 4 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 256 |
| `SpirvDiskCache` | `class` | 5 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 401 |
| `ShaderModuleManager` | `class` | 5 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 477 |
| `SpirvReflector` | `class` | 2 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 573 |
| `ShaderFileWatcher` | `class` | 3 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 683 |
| `VulkanShaderManager` | `class` | 13 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 757 |
| `ShaderProgram` | `class` | 7 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 948 |
| `GlslIncludeProcessor` | `class` | 2 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1021 |
| `ShaderMacros` | `class` | 6 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1095 |
| `ShaderManagerVersion` | `class` | 2 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1136 |
| `ShaderManagerTestStub` | `class` | 3 | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1167 |
| `Win32SurfaceCreateInfoKHR` | `struct` | 5 | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 18 |
| `SwapchainApi` | `class` | 11 | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 37 |
| `VulkanSwapChain` | `class` | 16 | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 110 |
| `ColorSpaceExt` | `enum` | 0 | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 36 |
| `PresentModeStrategy` | `enum` | 0 | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 54 |
| `SwapchainCreateInfo` | `struct` | 13 | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 67 |
| `SwapchainStats` | `struct` | 8 | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 85 |
| `SwapchainImage` | `struct` | 5 | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 101 |
| `SwapchainConfigBuilder` | `class` | 9 | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 115 |
| `HdrMetadata` | `struct` | 11 | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 160 |
| `SurfaceCapabilitiesQuery` | `class` | 7 | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 213 |
| `VulkanSwapchainManager` | `class` | 22 | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 326 |
| `VrrManager` | `class` | 6 | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 618 |
| `FramePacingController` | `class` | 5 | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 659 |
| `SwapchainVersion` | `class` | 2 | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 715 |
| `SwapchainTestStub` | `class` | 2 | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 752 |
| `FenceCreateFlagsExt` | `enum` | 0 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 37 |
| `SyncPrimitiveType` | `enum` | 0 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 45 |
| `SyncHandle` | `struct` | 12 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 53 |
| `SyncManagerStats` | `struct` | 8 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 72 |
| `FencePool` | `class` | 13 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 95 |
| `SemaphorePool` | `class` | 11 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 252 |
| `FrameFenceManager` | `class` | 7 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 390 |
| `SwapchainSemaphoreManager` | `class` | 6 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 454 |
| `SubmitInfoBuilder` | `class` | 8 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 495 |
| `VulkanSyncManager` | `class` | 28 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 579 |
| `BarrierHelper` | `class` | 8 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 762 |
| `VulkanEventManager` | `class` | 7 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 880 |
| `SyncStrategy` | `enum` | 0 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 948 |
| `SyncConfig` | `class` | 5 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 961 |
| `SyncMonitor` | `class` | 4 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 974 |
| `SyncDebugger` | `class` | 6 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1022 |
| `SyncManagerVersion` | `class` | 2 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1075 |
| `SyncManagerTestStub` | `class` | 3 | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1114 |
