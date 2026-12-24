# 类型索引 · `YamaEngine.RHI.Vulkan`

> 命名空间 YamaEngine.RHI.Vulkan 下的全部类型声明，按源文件顺序排列。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 类型声明 | 82 |
| 公开/受保护成员 | 977 |
| 涉及源文件 | 7 |

---

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `Win32Interop` | `class` | 2 | `YamaEngine/Vulkan/VulkanCommandList.cs` | 20 |
| `VulkanFence` | `class` | 6 | `YamaEngine/Vulkan/VulkanCommandList.cs` | 33 |
| `VkCommandPoolManager` | `class` | 6 | `YamaEngine/Vulkan/VulkanCommandList.cs` | 95 |
| `VulkanCommandQueue` | `class` | 6 | `YamaEngine/Vulkan/VulkanCommandList.cs` | 186 |
| `VulkanCommandList` | `class` | 78 | `YamaEngine/Vulkan/VulkanCommandList.cs` | 364 |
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
| `VulkanRootSignature` | `class` | 3 | `YamaEngine/Vulkan/VulkanPipeline.cs` | 17 |
| `VulkanPipelineState` | `class` | 6 | `YamaEngine/Vulkan/VulkanPipeline.cs` | 112 |
| `VkFormatMapper` | `class` | 16 | `YamaEngine/Vulkan/VulkanResources.cs` | 17 |
| `VkHelper` | `class` | 5 | `YamaEngine/Vulkan/VulkanResources.cs` | 363 |
| `VkAllocation` | `struct` | 6 | `YamaEngine/Vulkan/VulkanResources.cs` | 409 |
| `VkMemoryAllocator` | `class` | 8 | `YamaEngine/Vulkan/VulkanResources.cs` | 419 |
| `MemoryBlock` | `class` | 10 | `YamaEngine/Vulkan/VulkanResources.cs` | 583 |
| `VulkanBuffer` | `class` | 9 | `YamaEngine/Vulkan/VulkanResources.cs` | 745 |
| `VulkanTexture` | `class` | 9 | `YamaEngine/Vulkan/VulkanResources.cs` | 840 |
| `VkSemaphore` | `class` | 6 | `YamaEngine/Vulkan/VulkanResources.cs` | 1024 |
| `Win32SurfaceCreateInfoKHR` | `struct` | 5 | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 18 |
| `SwapchainApi` | `class` | 11 | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 37 |
| `VulkanSwapChain` | `class` | 16 | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 110 |
