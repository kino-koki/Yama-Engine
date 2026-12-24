# 签名倒排索引 · `YamaEngine.RHI.Vulkan`

> 977 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 977 |
| 不同成员名 | 703 |
| 涉及类型 | 30 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `16` | `VkComponentSwizzle` | `fixed byte PipelineCacheUUID[16]` | `YamaEngine/Vulkan/VulkanInterop.cs` | 371 |
| `16` | `VkComponentSwizzle` | `fixed byte MemoryHeapsPadding[16 * 16]; // VkMemoryHeap is 16 bytes, max 16` | `YamaEngine/Vulkan/VulkanInterop.cs` | 491 |
| `2` | `VkComponentSwizzle` | `fixed uint MaxViewportDimensions[2]` | `YamaEngine/Vulkan/VulkanInterop.cs` | 440 |
| `2` | `VkComponentSwizzle` | `fixed float ViewportBoundsRange[2]` | `YamaEngine/Vulkan/VulkanInterop.cs` | 441 |
| `2` | `VkComponentSwizzle` | `fixed float PointSizeRange[2]` | `YamaEngine/Vulkan/VulkanInterop.cs` | 474 |
| `2` | `VkComponentSwizzle` | `fixed float LineWidthRange[2]` | `YamaEngine/Vulkan/VulkanInterop.cs` | 475 |
| `256` | `VkComponentSwizzle` | `fixed byte DeviceName[256]` | `YamaEngine/Vulkan/VulkanInterop.cs` | 370 |
| `3` | `VkComponentSwizzle` | `fixed uint MaxComputeWorkGroupCount[3]` | `YamaEngine/Vulkan/VulkanInterop.cs` | 429 |
| `3` | `VkComponentSwizzle` | `fixed uint MaxComputeWorkGroupSize[3]` | `YamaEngine/Vulkan/VulkanInterop.cs` | 431 |
| `32` | `VkComponentSwizzle` | `fixed byte MemoryTypesPadding[8 * 16]; // VkMemoryType is 8 bytes, max 32` | `YamaEngine/Vulkan/VulkanInterop.cs` | 489 |
| `4` | `VkComponentSwizzle` | `fixed float BlendConstants[4]` | `YamaEngine/Vulkan/VulkanInterop.cs` | 876 |
| `4` | `VkComponentSwizzle` | `fixed float Float32[4]` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1153 |
| `4` | `VkComponentSwizzle` | `fixed int Int32[4]` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1154 |
| `4` | `VkComponentSwizzle` | `fixed uint Uint32[4]` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1155 |
| `A` | `VkComponentSwizzle` | `VkComponentSwizzle A` | `YamaEngine/Vulkan/VulkanInterop.cs` | 652 |
| `AcquireNextImage` | `SwapchainApi` | `Result AcquireNextImage(Device device, SwapchainKHR swapchain, ulong timeout,` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 88 |
| `AcquireNextImage` | `VulkanSwapChain` | `uint AcquireNextImage(ulong timeout = ulong.MaxValue)` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 386 |
| `AcquireNextImageKHR` | `VkApi` | `VkResult AcquireNextImageKHR(ulong swapchain, ulong timeout, ulong semaphore, ulong fence, uint* pImageIndex)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1689 |
| `AdapterName` | `VulkanDevice` | `override unsafe string AdapterName` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1123 |
| `AddressModeU` | `VkComponentSwizzle` | `VkSamplerAddressMode AddressModeU` | `YamaEngine/Vulkan/VulkanInterop.cs` | 705 |
| `AddressModeV` | `VkComponentSwizzle` | `VkSamplerAddressMode AddressModeV` | `YamaEngine/Vulkan/VulkanInterop.cs` | 706 |
| `AddressModeW` | `VkComponentSwizzle` | `VkSamplerAddressMode AddressModeW` | `YamaEngine/Vulkan/VulkanInterop.cs` | 707 |
| `Alignment` | `VkComponentSwizzle` | `ulong Alignment` | `YamaEngine/Vulkan/VulkanInterop.cs` | 572 |
| `Allocate` | `VkMemoryAllocator` | `VkAllocation Allocate(MemoryRequirements reqs, MemoryPropertyFlags preferredFlags)` | `YamaEngine/Vulkan/VulkanResources.cs` | 442 |
| `Allocate` | `VulkanDescriptorHeap` | `override RHIDescriptorHandle Allocate()` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 181 |
| `AllocateCommandBuffers` | `VkApi` | `VkResult AllocateCommandBuffers(VkCommandBufferAllocateInfo* pAllocInfo, ulong* pCmdBuffers)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1609 |
| `AllocateDescriptorSets` | `VkApi` | `VkResult AllocateDescriptorSets(VkDescriptorSetAllocateInfo* pAllocInfo, ulong* pSets)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1599 |
| `AllocateForBuffer` | `VkMemoryAllocator` | `VkAllocation AllocateForBuffer(Buffer buffer, MemoryPropertyFlags preferredFlags)` | `YamaEngine/Vulkan/VulkanResources.cs` | 455 |
| `AllocateForImage` | `VkMemoryAllocator` | `VkAllocation AllocateForImage(Image image, MemoryPropertyFlags preferredFlags)` | `YamaEngine/Vulkan/VulkanResources.cs` | 464 |
| `AllocateMemory` | `VkApi` | `VkResult AllocateMemory(VkMemoryAllocateInfo* pAllocInfo, IntPtr pAllocator, out ulong pMemory)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1555 |
| `AllocatedBytes` | `VulkanBuffer` | `override ulong AllocatedBytes` | `YamaEngine/Vulkan/VulkanResources.cs` | 815 |
| `AllocatedBytes` | `VulkanTexture` | `override ulong AllocatedBytes` | `YamaEngine/Vulkan/VulkanResources.cs` | 992 |
| `AllocationSize` | `VkComponentSwizzle` | `ulong AllocationSize` | `YamaEngine/Vulkan/VulkanInterop.cs` | 581 |
| `AlphaBlendOp` | `VkComponentSwizzle` | `VkBlendOp AlphaBlendOp` | `YamaEngine/Vulkan/VulkanInterop.cs` | 862 |
| `AlphaToCoverageEnable` | `VkComponentSwizzle` | `Bool32 AlphaToCoverageEnable` | `YamaEngine/Vulkan/VulkanInterop.cs` | 820 |
| `AlphaToOne` | `VkComponentSwizzle` | `Bool32 AlphaToOne` | `YamaEngine/Vulkan/VulkanInterop.cs` | 528 |
| `AlphaToOneEnable` | `VkComponentSwizzle` | `Bool32 AlphaToOneEnable` | `YamaEngine/Vulkan/VulkanInterop.cs` | 821 |
| `AnisotropyEnable` | `VkComponentSwizzle` | `Bool32 AnisotropyEnable` | `YamaEngine/Vulkan/VulkanInterop.cs` | 709 |
| `ApiVersion` | `VkComponentSwizzle` | `uint ApiVersion` | `YamaEngine/Vulkan/VulkanInterop.cs` | 316 |
| `ApiVersion` | `VkComponentSwizzle` | `uint ApiVersion` | `YamaEngine/Vulkan/VulkanInterop.cs` | 365 |
| `ApplicationVersion` | `VkComponentSwizzle` | `uint ApplicationVersion` | `YamaEngine/Vulkan/VulkanInterop.cs` | 317 |
| `ArrayLayer` | `VkComponentSwizzle` | `uint ArrayLayer` | `YamaEngine/Vulkan/VulkanInterop.cs` | 670 |
| `ArrayLayers` | `VkComponentSwizzle` | `uint ArrayLayers` | `YamaEngine/Vulkan/VulkanInterop.cs` | 618 |
| `ArrayPitch` | `VkComponentSwizzle` | `ulong ArrayPitch` | `YamaEngine/Vulkan/VulkanInterop.cs` | 679 |
| `AspectMask` | `VkComponentSwizzle` | `VkImageAspectFlags AspectMask` | `YamaEngine/Vulkan/VulkanInterop.cs` | 658 |
| `AspectMask` | `VkComponentSwizzle` | `VkImageAspectFlags AspectMask` | `YamaEngine/Vulkan/VulkanInterop.cs` | 668 |
| `AttachmentCount` | `VkComponentSwizzle` | `uint AttachmentCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 874 |
| `B` | `VkComponentSwizzle` | `VkComponentSwizzle B` | `YamaEngine/Vulkan/VulkanInterop.cs` | 651 |
| `Back` | `VkComponentSwizzle` | `VkStencilOpState Back` | `YamaEngine/Vulkan/VulkanInterop.cs` | 848 |
| `BaseArrayLayer` | `VkComponentSwizzle` | `uint BaseArrayLayer` | `YamaEngine/Vulkan/VulkanInterop.cs` | 661 |
| `BaseMipLevel` | `VkComponentSwizzle` | `uint BaseMipLevel` | `YamaEngine/Vulkan/VulkanInterop.cs` | 659 |
| `BasePipelineHandle` | `VkComponentSwizzle` | `VkPipeline BasePipelineHandle` | `YamaEngine/Vulkan/VulkanInterop.cs` | 928 |
| `BasePipelineHandle` | `VkComponentSwizzle` | `VkPipeline BasePipelineHandle` | `YamaEngine/Vulkan/VulkanInterop.cs` | 940 |
| `BasePipelineIndex` | `VkComponentSwizzle` | `int BasePipelineIndex` | `YamaEngine/Vulkan/VulkanInterop.cs` | 929 |
| `BasePipelineIndex` | `VkComponentSwizzle` | `int BasePipelineIndex` | `YamaEngine/Vulkan/VulkanInterop.cs` | 941 |
| `BeginCommandBuffer` | `VkApi` | `VkResult BeginCommandBuffer(ulong cmdBuffer, VkCommandBufferBeginInfo* pBeginInfo)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1613 |
| `BindBufferMemory` | `VkApi` | `VkResult BindBufferMemory(ulong buffer, ulong memory, ulong memoryOffset)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1559 |
| `BindImageMemory` | `VkApi` | `VkResult BindImageMemory(ulong image, ulong memory, ulong memoryOffset)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1561 |
| `Binding` | `VkComponentSwizzle` | `uint Binding` | `YamaEngine/Vulkan/VulkanInterop.cs` | 744 |
| `Binding` | `VkComponentSwizzle` | `uint Binding` | `YamaEngine/Vulkan/VulkanInterop.cs` | 753 |
| `Binding` | `VkComponentSwizzle` | `uint Binding` | `YamaEngine/Vulkan/VulkanInterop.cs` | 959 |
| `BindingCount` | `VkComponentSwizzle` | `uint BindingCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 972 |
| `BindlessSet` | `VulkanDescriptorManager` | `DescriptorSet BindlessSet` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 428 |
| `BlendEnable` | `VkComponentSwizzle` | `Bool32 BlendEnable` | `YamaEngine/Vulkan/VulkanInterop.cs` | 856 |
| `BorderColor` | `VkComponentSwizzle` | `VkBorderColor BorderColor` | `YamaEngine/Vulkan/VulkanInterop.cs` | 715 |
| `Buffer` | `VkComponentSwizzle` | `VkBuffer Buffer` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1007 |
| `Buffer` | `VkComponentSwizzle` | `VkBuffer Buffer` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1117 |
| `BufferDesc` | `VulkanBuffer` | `override RHIBufferDesc? BufferDesc` | `YamaEngine/Vulkan/VulkanResources.cs` | 811 |
| `BufferDesc` | `VulkanTexture` | `override RHIBufferDesc? BufferDesc` | `YamaEngine/Vulkan/VulkanResources.cs` | 988 |
| `BufferImageGranularity` | `VkComponentSwizzle` | `ulong BufferImageGranularity` | `YamaEngine/Vulkan/VulkanInterop.cs` | 388 |
| `BufferImageHeight` | `VkComponentSwizzle` | `uint BufferImageHeight` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1136 |
| `BufferOffset` | `VkComponentSwizzle` | `ulong BufferOffset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1134 |
| `BufferRowLength` | `VkComponentSwizzle` | `uint BufferRowLength` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1135 |
| `Check` | `VkHelper` | `static void Check(Result result, string message = "Vulkan operation failed")` | `YamaEngine/Vulkan/VulkanResources.cs` | 365 |
| `ClearDepthStencilView` | `VulkanCommandList` | `override void ClearDepthStencilView(RHIDescriptorHandle dsvHandle, bool clearDepth, bool clearStencil, float depth, byte stencil)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 921 |
| `ClearDepthStencilView` | `VulkanCommandList` | `override void ClearDepthStencilView(RHIDescriptorHandle dsv, float depth, byte stencil, int flags = 3)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 927 |
| `ClearRenderTargetView` | `VulkanCommandList` | `override void ClearRenderTargetView(RHIDescriptorHandle rtvHandle, in Vector4 clearColor)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 850 |
| `ClearRenderTargetView` | `VulkanCommandList` | `override void ClearRenderTargetView(RHIDescriptorHandle rtv, Vector4 color)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 857 |
| `Clipped` | `VkComponentSwizzle` | `Bool32 Clipped` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1213 |
| `Close` | `VulkanCommandList` | `override void Close()` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 448 |
| `CmdBindDescriptorSets` | `VkApi` | `void CmdBindDescriptorSets(ulong cmdBuffer, int bindPoint, ulong layout, uint firstSet, uint count, ulong* pSets, uint dynCount, uint* pDynOffsets)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1654 |
| `CmdBindIndexBuffer` | `VkApi` | `void CmdBindIndexBuffer(ulong cmdBuffer, ulong buffer, ulong offset, VkIndexType type)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1658 |
| `CmdBindPipeline` | `VkApi` | `void CmdBindPipeline(ulong cmdBuffer, int bindPoint, ulong pipeline)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1652 |
| `CmdBindVertexBuffers` | `VkApi` | `void CmdBindVertexBuffers(ulong cmdBuffer, uint first, uint count, ulong* pBuffers, ulong* pOffsets)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1656 |
| `CmdClearColorImage` | `VkApi` | `void CmdClearColorImage(ulong cmdBuffer, ulong image, VkImageLayout layout, VkClearColorValue* pColor, uint count, VkImageSubresourceRange* pRanges)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1644 |
| `CmdClearDepthStencilImage` | `VkApi` | `void CmdClearDepthStencilImage(ulong cmdBuffer, ulong image, VkImageLayout layout, VkClearDepthStencilValue* pDS, uint count, VkImageSubresourceRange* pRanges)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1646 |
| `CmdCopyBuffer` | `VkApi` | `void CmdCopyBuffer(ulong cmdBuffer, ulong src, ulong dst, uint count, VkBufferCopy* pRegions)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1640 |
| `CmdCopyBufferToImage` | `VkApi` | `void CmdCopyBufferToImage(ulong cmdBuffer, ulong srcBuffer, ulong dstImage, VkImageLayout layout, uint count, VkBufferImageCopy* pRegions)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1642 |
| `CmdDispatch` | `VkApi` | `void CmdDispatch(ulong cmdBuffer, uint x, uint y, uint z)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1668 |
| `CmdDispatchIndirect` | `VkApi` | `void CmdDispatchIndirect(ulong cmdBuffer, ulong buffer, ulong offset)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1670 |
| `CmdDraw` | `VkApi` | `void CmdDraw(ulong cmdBuffer, uint vertexCount, uint instanceCount, uint firstVertex, uint firstInstance)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1660 |
| `CmdDrawIndexed` | `VkApi` | `void CmdDrawIndexed(ulong cmdBuffer, uint indexCount, uint instanceCount, uint firstIndex, int vertexOffset, uint firstInstance)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1662 |
| `CmdDrawIndexedIndirect` | `VkApi` | `void CmdDrawIndexedIndirect(ulong cmdBuffer, ulong buffer, ulong offset, uint count, uint stride)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1666 |
| `CmdDrawIndirect` | `VkApi` | `void CmdDrawIndirect(ulong cmdBuffer, ulong buffer, ulong offset, uint count, uint stride)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1664 |
| `CmdFillBuffer` | `VkApi` | `void CmdFillBuffer(ulong cmdBuffer, ulong dstBuffer, ulong dstOffset, ulong size, uint data)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1678 |
| `CmdPipelineBarrier` | `VkApi` | `void CmdPipelineBarrier(ulong cmdBuffer, VkPipelineStageFlags src, VkPipelineStageFlags dst, VkDependencyFlags dep, uint mbCount, void* pMB, uint bmbCount, void* pBMB, uint imbCount, VkImageMemoryBarrier* pIMB)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1638 |
| `CmdPushConstants` | `VkApi` | `void CmdPushConstants(ulong cmdBuffer, ulong layout, VkShaderStageFlags stage, uint offset, uint size, void* pValues)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1680 |
| `CmdSetBlendConstants` | `VkApi` | `void CmdSetBlendConstants(ulong cmdBuffer, float* pConstants)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1674 |
| `CmdSetScissor` | `VkApi` | `void CmdSetScissor(ulong cmdBuffer, uint first, uint count, VkRect2D* pScissors)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1650 |
| `CmdSetStencilRef` | `VkApi` | `void CmdSetStencilRef(ulong cmdBuffer, int faceMask, uint reference)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1672 |
| `CmdSetViewport` | `VkApi` | `void CmdSetViewport(ulong cmdBuffer, uint first, uint count, VkViewport* pViewports)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1648 |
| `CmdUpdateBuffer` | `VkApi` | `void CmdUpdateBuffer(ulong cmdBuffer, ulong dstBuffer, ulong dstOffset, uint dataSize, void* pData)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1676 |
| `CodeSize` | `VkComponentSwizzle` | `ulong CodeSize` | `YamaEngine/Vulkan/VulkanInterop.cs` | 725 |
| `Color` | `VkComponentSwizzle` | `VkClearColorValue Color` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1168 |
| `ColorAttachmentCount` | `VkComponentSwizzle` | `uint ColorAttachmentCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 950 |
| `ColorBlendOp` | `VkComponentSwizzle` | `VkBlendOp ColorBlendOp` | `YamaEngine/Vulkan/VulkanInterop.cs` | 859 |
| `ColorSpace` | `VkComponentSwizzle` | `VkColorSpaceKHR ColorSpace` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1191 |
| `ColorWriteMask` | `VkComponentSwizzle` | `VkColorComponentFlags ColorWriteMask` | `YamaEngine/Vulkan/VulkanInterop.cs` | 863 |
| `CommandBufferCount` | `VkComponentSwizzle` | `uint CommandBufferCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1051 |
| `CommandBufferCount` | `VkComponentSwizzle` | `uint CommandBufferCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1071 |
| `CommandPool` | `VkComponentSwizzle` | `VkCommandPool CommandPool` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1049 |
| `CompareEnable` | `VkComponentSwizzle` | `Bool32 CompareEnable` | `YamaEngine/Vulkan/VulkanInterop.cs` | 711 |
| `CompareMask` | `VkComponentSwizzle` | `uint CompareMask` | `YamaEngine/Vulkan/VulkanInterop.cs` | 831 |
| `CompareOp` | `VkComponentSwizzle` | `VkCompareOp CompareOp` | `YamaEngine/Vulkan/VulkanInterop.cs` | 712 |
| `CompareOp` | `VkComponentSwizzle` | `VkCompareOp CompareOp` | `YamaEngine/Vulkan/VulkanInterop.cs` | 830 |
| `Compile` | `VulkanShaderCompiler` | `byte[] Compile(string source, string entryPoint, RHIShaderStage stage, string fileName = "shader.glsl")` | `YamaEngine/Vulkan/VulkanDevice.cs` | 205 |
| `CompileFromFile` | `VulkanShaderCompiler` | `byte[] CompileFromFile(string path, string entryPoint, RHIShaderStage stage)` | `YamaEngine/Vulkan/VulkanDevice.cs` | 263 |
| `CompileShader` | `VulkanDevice` | `override RHIShaderBytecode CompileShader(string hlslSource, string entryPoint,` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1647 |
| `CompileShaderFromFile` | `VulkanDevice` | `override RHIShaderBytecode CompileShaderFromFile(string filePath, string entryPoint,` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1661 |
| `CompletedValue` | `VulkanFence` | `override ulong CompletedValue` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 45 |
| `Components` | `VkComponentSwizzle` | `VkComponentMapping Components` | `YamaEngine/Vulkan/VulkanInterop.cs` | 692 |
| `CompositeAlpha` | `VkComponentSwizzle` | `VkCompositeAlphaFlagsKHR CompositeAlpha` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1211 |
| `ConstantID` | `VkComponentSwizzle` | `uint ConstantID` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1252 |
| `CopyBufferRegion` | `VulkanCommandList` | `override void CopyBufferRegion(RHIBuffer dst, ulong dstOffset, RHIBuffer src, ulong srcOffset, ulong numBytes)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 641 |
| `CopyResource` | `VulkanCommandList` | `override void CopyResource(RHIResource dst, RHIResource src)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 727 |
| `CopyTextureRegion` | `VulkanCommandList` | `override void CopyTextureRegion(RHITexture dst, uint dstSubresource, uint dstX, uint dstY, uint dstZ,` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 650 |
| `CopyTextureRegion` | `VulkanCommandList` | `void CopyTextureRegion(RHITexture dst, int dstX, int dstY, int dstZ,` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 658 |
| `CreateBuffer` | `VkApi` | `VkResult CreateBuffer(VkBufferCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pBuffer)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1541 |
| `CreateBuffer` | `VulkanDevice` | `override RHIBuffer CreateBuffer(in RHIBufferDesc desc, string name = "")` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1217 |
| `CreateCBV` | `VulkanDescriptorManager` | `RHIDescriptorHandle CreateCBV(VulkanBuffer buffer, RHICBVDesc? desc)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 432 |
| `CreateCBV` | `VulkanDevice` | `override RHIDescriptorHandle CreateCBV(RHIBuffer buffer, ulong offset, uint sizeInBytes)` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1401 |
| `CreateCombinedImageSampler` | `VulkanDescriptorManager` | `RHIDescriptorHandle CreateCombinedImageSampler(VulkanTexture texture, RHISamplerDesc samplerDesc)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 710 |
| `CreateCommandList` | `VulkanDevice` | `override RHICommandList CreateCommandList(RHIQueueType type, string name = "")` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1593 |
| `CreateCommandPool` | `VkApi` | `VkResult CreateCommandPool(VkCommandPoolCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pPool)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1605 |
| `CreateCommittedBuffer` | `VulkanDevice` | `override RHIBuffer CreateCommittedBuffer(in RHIBufferDesc desc, byte[] initialData, string name = "")` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1237 |
| `CreateComputePipelineState` | `VulkanDevice` | `override RHIPipelineState CreateComputePipelineState(in RHIComputePipelineDesc desc, string name = "")` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1548 |
| `CreateComputePipelines` | `VkApi` | `VkResult CreateComputePipelines(ulong cache, uint count, VkComputePipelineCreateInfo* pCreateInfos, IntPtr pAllocator, ulong* pPipelines)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1587 |
| `CreateDSV` | `VulkanDescriptorManager` | `RHIDescriptorHandle CreateDSV(VulkanTexture texture, int mipSlice, int arraySlice)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 618 |
| `CreateDSV` | `VulkanDevice` | `override RHIDescriptorHandle CreateDSV(RHITexture texture, uint mipSlice = 0, uint arraySlice = 0)` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1447 |
| `CreateDescriptorHeap` | `VulkanDevice` | `override RHIDescriptorHeap CreateDescriptorHeap(RHIDescriptorHeapType type,` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1390 |
| `CreateDescriptorPool` | `VkApi` | `VkResult CreateDescriptorPool(VkDescriptorPoolCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pPool)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1595 |
| `CreateDescriptorSetLayout` | `VkApi` | `VkResult CreateDescriptorSetLayout(VkDescriptorSetLayoutCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pSetLayout)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1591 |
| `CreateDevice` | `VkApi` | `VkResult CreateDevice(ulong physicalDevice, VkDeviceCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pDevice)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1533 |
| `CreateFence` | `VkApi` | `VkResult CreateFence(VkFenceCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pFence)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1627 |
| `CreateFence` | `VulkanDevice` | `override RHIFence CreateFence(ulong initialValue, string name = "")` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1605 |
| `CreateGraphicsPipelineState` | `VulkanDevice` | `override RHIPipelineState CreateGraphicsPipelineState(in RHIGraphicsPipelineDesc desc, string name = "")` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1522 |
| `CreateGraphicsPipelines` | `VkApi` | `VkResult CreateGraphicsPipelines(ulong cache, uint count, VkGraphicsPipelineCreateInfo* pCreateInfos, IntPtr pAllocator, ulong* pPipelines)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1585 |
| `CreateImage` | `VkApi` | `VkResult CreateImage(VkImageCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pImage)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1547 |
| `CreateImageView` | `VkApi` | `VkResult CreateImageView(VkImageViewCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pView)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1569 |
| `CreateInstance` | `VulkanLoader` | `static extern VkResult CreateInstance(VkInstanceCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pInstance)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1289 |
| `CreateMeshPipelineState` | `VulkanDevice` | `override RHIPipelineState CreateMeshPipelineState(in RHIMeshPipelineDesc desc, string name = "")` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1567 |
| `CreatePipelineLayout` | `VkApi` | `VkResult CreatePipelineLayout(VkPipelineLayoutCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pLayout)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1581 |
| `CreateRTV` | `VulkanDescriptorManager` | `RHIDescriptorHandle CreateRTV(VulkanTexture texture, int mipSlice, int arraySlice)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 573 |
| `CreateRTV` | `VulkanDevice` | `override RHIDescriptorHandle CreateRTV(RHITexture texture, uint mipSlice = 0, uint arraySlice = 0)` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1441 |
| `CreateRootSignature` | `VulkanDevice` | `override RHIRootSignature CreateRootSignature(in RHIRootSignatureDesc desc, string name = "")` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1507 |
| `CreateSRV` | `VulkanDescriptorManager` | `RHIDescriptorHandle CreateSRV(RHIResource resource, RHISRVDesc? desc)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 465 |
| `CreateSRV` | `VulkanDevice` | `override RHIDescriptorHandle CreateSRV(RHIBuffer buffer, RHIFormat format,` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1412 |
| `CreateSRV` | `VulkanDevice` | `override RHIDescriptorHandle CreateSRV(RHITexture texture, uint mostDetailedMip = 0, uint mipLevels = 0)` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1455 |
| `CreateSRV` | `VulkanDevice` | `override RHIDescriptorHandle CreateSRV(RHITexture texture, RHISRVDesc desc)` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1480 |
| `CreateSampler` | `VkApi` | `VkResult CreateSampler(VkSamplerCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pSampler)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1573 |
| `CreateSampler` | `VulkanDevice` | `override RHIDescriptorHandle CreateSampler(RHISamplerDesc desc)` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1495 |
| `CreateSemaphore` | `VkApi` | `VkResult CreateSemaphore(VkSemaphoreCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pSemaphore)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1623 |
| `CreateShaderModule` | `VkApi` | `VkResult CreateShaderModule(VkShaderModuleCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pModule)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1577 |
| `CreateSwapChain` | `VulkanDevice` | `override RHISwapChain CreateSwapChain(IntPtr hwnd, int width, int height,` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1619 |
| `CreateSwapchain` | `SwapchainApi` | `Result CreateSwapchain(Device device, SwapchainCreateInfoKHR* pCreateInfo, AllocationCallbacks* pAllocator,` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 76 |
| `CreateSwapchainKHR` | `VkApi` | `VkResult CreateSwapchainKHR(VkSwapchainCreateInfoKHR* pCreateInfo, IntPtr pAllocator, out ulong pSwapchain)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1683 |
| `CreateTexture` | `VulkanDevice` | `override RHITexture CreateTexture(in RHITextureDesc desc, string name = "")` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1227 |
| `CreateUAV` | `VulkanDescriptorManager` | `RHIDescriptorHandle CreateUAV(RHIResource resource, RHIUAVDesc? desc)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 519 |
| `CreateUAV` | `VulkanDevice` | `override RHIDescriptorHandle CreateUAV(RHIBuffer buffer, RHIFormat format,` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1426 |
| `CreateUAV` | `VulkanDevice` | `override RHIDescriptorHandle CreateUAV(RHITexture texture, uint mipSlice = 0)` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1468 |
| `CreateUAV` | `VulkanDevice` | `override RHIDescriptorHandle CreateUAV(RHITexture texture, RHIUAVDesc desc)` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1486 |
| `CreateUpdateTemplate` | `VulkanDescriptorManager` | `DescriptorUpdateTemplate CreateUpdateTemplate(` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 741 |
| `CreateUploadBuffer` | `VulkanDevice` | `override RHIBuffer CreateUploadBuffer(ulong sizeInBytes, string name = "")` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1257 |
| `CreateView` | `VulkanTexture` | `ImageView CreateView(uint baseMip, uint levelCount, uint baseLayer, uint layerCount)` | `YamaEngine/Vulkan/VulkanResources.cs` | 962 |
| `CullMode` | `VkComponentSwizzle` | `VkCullModeFlags CullMode` | `YamaEngine/Vulkan/VulkanInterop.cs` | 801 |
| `CurrentBackBufferIndex` | `VulkanSwapChain` | `override int CurrentBackBufferIndex` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 540 |
| `CurrentExtent` | `VkComponentSwizzle` | `VkExtent2D CurrentExtent` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1177 |
| `CurrentState` | `VulkanBuffer` | `override RHIResourceState CurrentState` | `YamaEngine/Vulkan/VulkanResources.cs` | 813 |
| `CurrentState` | `VulkanTexture` | `override RHIResourceState CurrentState` | `YamaEngine/Vulkan/VulkanResources.cs` | 990 |
| `CurrentTransform` | `VkComponentSwizzle` | `uint CurrentTransform` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1182 |
| `DataSize` | `VkComponentSwizzle` | `ulong DataSize` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1262 |
| `DedicatedSystemMemory` | `VulkanDevice` | `override ulong DedicatedSystemMemory` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1148 |
| `DedicatedVideoMemory` | `VulkanDevice` | `override ulong DedicatedVideoMemory` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1133 |
| `Depth` | `VkComponentSwizzle` | `float Depth` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1161 |
| `DepthAttachmentFormat` | `VkComponentSwizzle` | `VkFormat DepthAttachmentFormat` | `YamaEngine/Vulkan/VulkanInterop.cs` | 952 |
| `DepthBiasClamp` | `VkComponentSwizzle` | `Bool32 DepthBiasClamp` | `YamaEngine/Vulkan/VulkanInterop.cs` | 523 |
| `DepthBiasClamp` | `VkComponentSwizzle` | `float DepthBiasClamp` | `YamaEngine/Vulkan/VulkanInterop.cs` | 805 |
| `DepthBiasConstantFactor` | `VkComponentSwizzle` | `float DepthBiasConstantFactor` | `YamaEngine/Vulkan/VulkanInterop.cs` | 804 |
| `DepthBiasEnable` | `VkComponentSwizzle` | `Bool32 DepthBiasEnable` | `YamaEngine/Vulkan/VulkanInterop.cs` | 803 |
| `DepthBiasSlopeFactor` | `VkComponentSwizzle` | `float DepthBiasSlopeFactor` | `YamaEngine/Vulkan/VulkanInterop.cs` | 806 |
| `DepthBounds` | `VkComponentSwizzle` | `Bool32 DepthBounds` | `YamaEngine/Vulkan/VulkanInterop.cs` | 525 |
| `DepthBoundsTestEnable` | `VkComponentSwizzle` | `Bool32 DepthBoundsTestEnable` | `YamaEngine/Vulkan/VulkanInterop.cs` | 845 |
| `DepthClamp` | `VkComponentSwizzle` | `Bool32 DepthClamp` | `YamaEngine/Vulkan/VulkanInterop.cs` | 522 |
| `DepthClampEnable` | `VkComponentSwizzle` | `Bool32 DepthClampEnable` | `YamaEngine/Vulkan/VulkanInterop.cs` | 798 |
| `DepthCompareOp` | `VkComponentSwizzle` | `VkCompareOp DepthCompareOp` | `YamaEngine/Vulkan/VulkanInterop.cs` | 844 |
| `DepthFailOp` | `VkComponentSwizzle` | `VkStencilOp DepthFailOp` | `YamaEngine/Vulkan/VulkanInterop.cs` | 829 |
| `DepthPitch` | `VkComponentSwizzle` | `ulong DepthPitch` | `YamaEngine/Vulkan/VulkanInterop.cs` | 680 |
| `DepthStencil` | `VkComponentSwizzle` | `VkClearDepthStencilValue DepthStencil` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1169 |
| `DepthTestEnable` | `VkComponentSwizzle` | `Bool32 DepthTestEnable` | `YamaEngine/Vulkan/VulkanInterop.cs` | 842 |
| `DepthWriteEnable` | `VkComponentSwizzle` | `Bool32 DepthWriteEnable` | `YamaEngine/Vulkan/VulkanInterop.cs` | 843 |
| `DescriptorCount` | `VkComponentSwizzle` | `uint DescriptorCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 961 |
| `DescriptorCount` | `VkComponentSwizzle` | `uint DescriptorCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 980 |
| `DescriptorCount` | `VkComponentSwizzle` | `uint DescriptorCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1028 |
| `DescriptorPool` | `VkComponentSwizzle` | `VkDescriptorPool DescriptorPool` | `YamaEngine/Vulkan/VulkanInterop.cs` | 999 |
| `DescriptorSetCount` | `VkComponentSwizzle` | `uint DescriptorSetCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1000 |
| `DescriptorType` | `VkComponentSwizzle` | `VkDescriptorType DescriptorType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 960 |
| `DescriptorType` | `VkComponentSwizzle` | `VkDescriptorType DescriptorType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1029 |
| `DestroyBuffer` | `VkApi` | `void DestroyBuffer(ulong buffer, IntPtr pAllocator)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1543 |
| `DestroyCommandPool` | `VkApi` | `void DestroyCommandPool(ulong pool, IntPtr pAllocator)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1607 |
| `DestroyDescriptorPool` | `VkApi` | `void DestroyDescriptorPool(ulong pool, IntPtr pAllocator)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1597 |
| `DestroyDescriptorSetLayout` | `VkApi` | `void DestroyDescriptorSetLayout(ulong layout, IntPtr pAllocator)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1593 |
| `DestroyDevice` | `VkApi` | `void DestroyDevice(IntPtr pAllocator)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1535 |
| `DestroyFence` | `VkApi` | `void DestroyFence(ulong fence, IntPtr pAllocator)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1629 |
| `DestroyImage` | `VkApi` | `void DestroyImage(ulong image, IntPtr pAllocator)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1549 |
| `DestroyImageView` | `VkApi` | `void DestroyImageView(ulong imageView, IntPtr pAllocator)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1571 |
| `DestroyInstance` | `VkApi` | `void DestroyInstance(IntPtr allocator)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1521 |
| `DestroyPipeline` | `VkApi` | `void DestroyPipeline(ulong pipeline, IntPtr pAllocator)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1589 |
| `DestroyPipelineLayout` | `VkApi` | `void DestroyPipelineLayout(ulong layout, IntPtr pAllocator)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1583 |
| `DestroySampler` | `VkApi` | `void DestroySampler(ulong sampler, IntPtr pAllocator)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1575 |
| `DestroySemaphore` | `VkApi` | `void DestroySemaphore(ulong semaphore, IntPtr pAllocator)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1625 |
| `DestroyShaderModule` | `VkApi` | `void DestroyShaderModule(ulong module, IntPtr pAllocator)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1579 |
| `DestroySurfaceKHR` | `SwapchainApi` | `void DestroySurfaceKHR(Instance instance, SurfaceKHR surface, AllocationCallbacks* pAllocator)` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 106 |
| `DestroySurfaceKHR` | `VkApi` | `void DestroySurfaceKHR(ulong surface, IntPtr pAllocator)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1699 |
| `DestroySwapchain` | `SwapchainApi` | `void DestroySwapchain(Device device, SwapchainKHR swapchain, AllocationCallbacks* pAllocator)` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 100 |
| `DestroySwapchainKHR` | `VkApi` | `void DestroySwapchainKHR(ulong swapchain, IntPtr pAllocator)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1685 |
| `DeviceID` | `VkComponentSwizzle` | `uint DeviceID` | `YamaEngine/Vulkan/VulkanInterop.cs` | 368 |
| `DeviceType` | `VkComponentSwizzle` | `int DeviceType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 369 |
| `DeviceWaitIdle` | `VkApi` | `void DeviceWaitIdle()` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1539 |
| `DiscreteQueuePriorities` | `VkComponentSwizzle` | `uint DiscreteQueuePriorities` | `YamaEngine/Vulkan/VulkanInterop.cs` | 473 |
| `Dispatch` | `VulkanCommandList` | `override void Dispatch(uint groupCountX, uint groupCountY, uint groupCountZ)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1537 |
| `Dispatch` | `VulkanCommandList` | `override void Dispatch(int groupCountX, int groupCountY, int groupCountZ)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1568 |
| `DispatchIndirect` | `VulkanCommandList` | `override void DispatchIndirect(RHIBuffer argsBuffer, ulong argsOffset)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1573 |
| `DispatchMesh` | `VulkanCommandList` | `override void DispatchMesh(uint groupCountX, uint groupCountY, uint groupCountZ)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1530 |
| `DispatchMesh` | `VulkanCommandList` | `override void DispatchMesh(int groupCountX, int groupCountY, int groupCountZ)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1562 |
| `Dispose` | `MemoryBlock` | `void Dispose()` | `YamaEngine/Vulkan/VulkanResources.cs` | 724 |
| `Dispose` | `SamplerCache` | `void Dispose()` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 376 |
| `Dispose` | `VkCommandPoolManager` | `void Dispose()` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 167 |
| `Dispose` | `VkMemoryAllocator` | `void Dispose()` | `YamaEngine/Vulkan/VulkanResources.cs` | 566 |
| `Dispose` | `VkSemaphore` | `void Dispose()` | `YamaEngine/Vulkan/VulkanResources.cs` | 1084 |
| `Dispose` | `VulkanBuffer` | `override void Dispose()` | `YamaEngine/Vulkan/VulkanResources.cs` | 824 |
| `Dispose` | `VulkanCommandList` | `override void Dispose()` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1695 |
| `Dispose` | `VulkanCommandQueue` | `override void Dispose()` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 351 |
| `Dispose` | `VulkanDescriptorHeap` | `override void Dispose()` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 203 |
| `Dispose` | `VulkanDescriptorManager` | `void Dispose()` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 791 |
| `Dispose` | `VulkanDevice` | `override void Dispose()` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1693 |
| `Dispose` | `VulkanFence` | `override void Dispose()` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 82 |
| `Dispose` | `VulkanPipelineState` | `override void Dispose()` | `YamaEngine/Vulkan/VulkanPipeline.cs` | 671 |
| `Dispose` | `VulkanRootSignature` | `override unsafe void Dispose()` | `YamaEngine/Vulkan/VulkanPipeline.cs` | 94 |
| `Dispose` | `VulkanShaderCompiler` | `void Dispose()` | `YamaEngine/Vulkan/VulkanDevice.cs` | 286 |
| `Dispose` | `VulkanSwapChain` | `override void Dispose()` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 652 |
| `Dispose` | `VulkanTexture` | `override void Dispose()` | `YamaEngine/Vulkan/VulkanResources.cs` | 994 |
| `DrawIndexedInstanced` | `VulkanCommandList` | `override void DrawIndexedInstanced(uint indexCountPerInstance, uint instanceCount, uint startIndex, int baseVertex, uint startInstance)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1523 |
| `DrawIndexedInstanced` | `VulkanCommandList` | `override void DrawIndexedInstanced(int indexCount, int instanceCount, int startIndex, int baseVertex, int startInstance)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1550 |
| `DrawIndexedInstancedIndirect` | `VulkanCommandList` | `override void DrawIndexedInstancedIndirect(RHIBuffer argsBuffer, ulong argsOffset)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1556 |
| `DrawIndirectFirstInstance` | `VkComponentSwizzle` | `Bool32 DrawIndirectFirstInstance` | `YamaEngine/Vulkan/VulkanInterop.cs` | 521 |
| `DrawInstanced` | `VulkanCommandList` | `override void DrawInstanced(uint vertexCountPerInstance, uint instanceCount, uint startVertex, uint startInstance)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1517 |
| `DrawInstanced` | `VulkanCommandList` | `override void DrawInstanced(int vertexCount, int instanceCount, int startVertex, int startInstance)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1544 |
| `DriverVersion` | `VkComponentSwizzle` | `uint DriverVersion` | `YamaEngine/Vulkan/VulkanInterop.cs` | 366 |
| `DstAccessMask` | `VkComponentSwizzle` | `VkAccessFlags DstAccessMask` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1099 |
| `DstAccessMask` | `VkComponentSwizzle` | `VkAccessFlags DstAccessMask` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1114 |
| `DstAccessMask` | `VkComponentSwizzle` | `VkAccessFlags DstAccessMask` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1128 |
| `DstAlphaBlendFactor` | `VkComponentSwizzle` | `VkBlendFactor DstAlphaBlendFactor` | `YamaEngine/Vulkan/VulkanInterop.cs` | 861 |
| `DstArrayElement` | `VkComponentSwizzle` | `uint DstArrayElement` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1027 |
| `DstBinding` | `VkComponentSwizzle` | `uint DstBinding` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1026 |
| `DstColorBlendFactor` | `VkComponentSwizzle` | `VkBlendFactor DstColorBlendFactor` | `YamaEngine/Vulkan/VulkanInterop.cs` | 858 |
| `DstOffset` | `VkComponentSwizzle` | `ulong DstOffset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1146 |
| `DstQueueFamilyIndex` | `VkComponentSwizzle` | `uint DstQueueFamilyIndex` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1103 |
| `DstQueueFamilyIndex` | `VkComponentSwizzle` | `uint DstQueueFamilyIndex` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1116 |
| `DstSet` | `VkComponentSwizzle` | `VkDescriptorSet DstSet` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1025 |
| `DualSrcBlend` | `VkComponentSwizzle` | `Bool32 DualSrcBlend` | `YamaEngine/Vulkan/VulkanInterop.cs` | 518 |
| `DynamicStateCount` | `VkComponentSwizzle` | `uint DynamicStateCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 885 |
| `EnabledExtensionCount` | `VkComponentSwizzle` | `uint EnabledExtensionCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 332 |
| `EnabledExtensionCount` | `VkComponentSwizzle` | `uint EnabledExtensionCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 357 |
| `EnabledLayerCount` | `VkComponentSwizzle` | `uint EnabledLayerCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 330 |
| `EnabledLayerCount` | `VkComponentSwizzle` | `uint EnabledLayerCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 355 |
| `EncodeImageView` | `HandleType` | `static RHIDescriptorHandle EncodeImageView(HandleType type, ImageView view)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 44 |
| `EncodeIndex` | `HandleType` | `static RHIDescriptorHandle EncodeIndex(HandleType type, int index)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 34 |
| `EndCommandBuffer` | `VkApi` | `VkResult EndCommandBuffer(ulong cmdBuffer)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1615 |
| `EngineVersion` | `VkComponentSwizzle` | `uint EngineVersion` | `YamaEngine/Vulkan/VulkanInterop.cs` | 319 |
| `Enum` | `VkHelper` | `static bool HasFlag<T>(T value, T flag) where T : struct, Enum` | `YamaEngine/Vulkan/VulkanResources.cs` | 397 |
| `EnumerateInstanceExtensionProperties` | `VulkanLoader` | `static extern VkResult EnumerateInstanceExtensionProperties(IntPtr pLayerName, uint* pPropertyCount, void* pProperties)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1283 |
| `EnumerateInstanceExtensionProperties` | `VulkanNative` | `static extern Result EnumerateInstanceExtensionProperties(` | `YamaEngine/Vulkan/VulkanDevice.cs` | 49 |
| `EnumerateInstanceLayerProperties` | `VulkanLoader` | `static extern VkResult EnumerateInstanceLayerProperties(uint* pPropertyCount, void* pProperties)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1286 |
| `EnumerateInstanceLayerProperties` | `VulkanNative` | `static extern Result EnumerateInstanceLayerProperties(` | `YamaEngine/Vulkan/VulkanDevice.cs` | 54 |
| `EnumerateInstanceVersion` | `VulkanLoader` | `static extern VkResult EnumerateInstanceVersion(out uint pApiVersion)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1280 |
| `EnumeratePhysicalDevices` | `VkApi` | `VkResult EnumeratePhysicalDevices(uint* pCount, ulong* pPhysicalDevices)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1523 |
| `ExecuteCommandLists` | `VulkanCommandQueue` | `override void ExecuteCommandLists(RHICommandList[] commandLists)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 201 |
| `Extent` | `VkComponentSwizzle` | `VkExtent3D Extent` | `YamaEngine/Vulkan/VulkanInterop.cs` | 616 |
| `FailOp` | `VkComponentSwizzle` | `VkStencilOp FailOp` | `YamaEngine/Vulkan/VulkanInterop.cs` | 827 |
| `FillModeNonSolid` | `VkComponentSwizzle` | `Bool32 FillModeNonSolid` | `YamaEngine/Vulkan/VulkanInterop.cs` | 524 |
| `FindMemoryType` | `VkHelper` | `static uint FindMemoryType(PhysicalDeviceMemoryProperties memProps, uint typeFilter, MemoryPropertyFlags props)` | `YamaEngine/Vulkan/VulkanResources.cs` | 386 |
| `Flags` | `VkComponentSwizzle` | `VkInstanceCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 328 |
| `Flags` | `VkComponentSwizzle` | `VkDeviceQueueCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 341 |
| `Flags` | `VkComponentSwizzle` | `VkInstanceCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 352 |
| `Flags` | `VkComponentSwizzle` | `uint Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 505 |
| `Flags` | `VkComponentSwizzle` | `VkInstanceCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 605 |
| `Flags` | `VkComponentSwizzle` | `VkImageCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 613 |
| `Flags` | `VkComponentSwizzle` | `VkInstanceCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 688 |
| `Flags` | `VkComponentSwizzle` | `VkSamplerCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 701 |
| `Flags` | `VkComponentSwizzle` | `VkInstanceCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 724 |
| `Flags` | `VkComponentSwizzle` | `VkPipelineCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 734 |
| `Flags` | `VkComponentSwizzle` | `VkInstanceCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 763 |
| `Flags` | `VkComponentSwizzle` | `VkInstanceCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 775 |
| `Flags` | `VkComponentSwizzle` | `VkInstanceCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 785 |
| `Flags` | `VkComponentSwizzle` | `VkInstanceCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 797 |
| `Flags` | `VkComponentSwizzle` | `VkInstanceCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 815 |
| `Flags` | `VkComponentSwizzle` | `VkInstanceCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 841 |
| `Flags` | `VkComponentSwizzle` | `VkInstanceCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 871 |
| `Flags` | `VkComponentSwizzle` | `VkInstanceCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 884 |
| `Flags` | `VkComponentSwizzle` | `VkInstanceCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 894 |
| `Flags` | `VkComponentSwizzle` | `VkPipelineCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 914 |
| `Flags` | `VkComponentSwizzle` | `VkPipelineCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 937 |
| `Flags` | `VkComponentSwizzle` | `VkDescriptorSetLayoutCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 971 |
| `Flags` | `VkComponentSwizzle` | `VkDescriptorPoolCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 988 |
| `Flags` | `VkComponentSwizzle` | `VkCommandPoolCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1040 |
| `Flags` | `VkComponentSwizzle` | `VkCommandBufferUsageFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1059 |
| `Flags` | `VkComponentSwizzle` | `VkSemaphoreCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1082 |
| `Flags` | `VkComponentSwizzle` | `VkFenceCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1090 |
| `Flags` | `VkComponentSwizzle` | `VkInstanceCreateFlags Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1199 |
| `Flags` | `VkComponentSwizzle` | `uint Flags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1244 |
| `Flags` | `Win32SurfaceCreateInfoKHR` | `uint Flags` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 22 |
| `Flush` | `VulkanCommandQueue` | `override void Flush()` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 346 |
| `FlushMappedMemoryRanges` | `VkApi` | `VkResult FlushMappedMemoryRanges(uint count, VkMappedMemoryRange* pRanges)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1567 |
| `Format` | `VkComponentSwizzle` | `VkFormat Format` | `YamaEngine/Vulkan/VulkanInterop.cs` | 615 |
| `Format` | `VkComponentSwizzle` | `VkFormat Format` | `YamaEngine/Vulkan/VulkanInterop.cs` | 691 |
| `Format` | `VkComponentSwizzle` | `VkFormat Format` | `YamaEngine/Vulkan/VulkanInterop.cs` | 754 |
| `Format` | `VkComponentSwizzle` | `VkFormat Format` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1190 |
| `FragmentStoresAndAtomics` | `VkComponentSwizzle` | `Bool32 FragmentStoresAndAtomics` | `YamaEngine/Vulkan/VulkanInterop.cs` | 537 |
| `FramebufferColorSampleCounts` | `VkComponentSwizzle` | `uint FramebufferColorSampleCounts` | `YamaEngine/Vulkan/VulkanInterop.cs` | 457 |
| `FramebufferDepthSampleCounts` | `VkComponentSwizzle` | `uint FramebufferDepthSampleCounts` | `YamaEngine/Vulkan/VulkanInterop.cs` | 458 |
| `FramebufferNoAttachmentsSampleCounts` | `VkComponentSwizzle` | `uint FramebufferNoAttachmentsSampleCounts` | `YamaEngine/Vulkan/VulkanInterop.cs` | 460 |
| `FramebufferStencilSampleCounts` | `VkComponentSwizzle` | `uint FramebufferStencilSampleCounts` | `YamaEngine/Vulkan/VulkanInterop.cs` | 459 |
| `Free` | `MemoryBlock` | `void Free(VkAllocation alloc)` | `YamaEngine/Vulkan/VulkanResources.cs` | 677 |
| `Free` | `VkMemoryAllocator` | `void Free(VkAllocation alloc)` | `YamaEngine/Vulkan/VulkanResources.cs` | 526 |
| `Free` | `VulkanDescriptorHeap` | `override void Free(RHIDescriptorHandle handle)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 196 |
| `FreeCommandBuffers` | `VkApi` | `void FreeCommandBuffers(ulong pool, uint count, ulong* pCmdBuffers)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1611 |
| `FreeDSV` | `VulkanDescriptorManager` | `void FreeDSV(RHIDescriptorHandle handle)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 696 |
| `FreeDescriptorSets` | `VkApi` | `VkResult FreeDescriptorSets(ulong pool, uint count, ulong* pSets)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1601 |
| `FreeMemory` | `VkApi` | `void FreeMemory(ulong memory, IntPtr pAllocator)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1557 |
| `FreeRTV` | `VulkanDescriptorManager` | `void FreeRTV(RHIDescriptorHandle handle)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 683 |
| `FromVkFormat` | `VkFormatMapper` | `static RHIFormat FromVkFormat(Format fmt)` | `YamaEngine/Vulkan/VulkanResources.cs` | 89 |
| `Front` | `VkComponentSwizzle` | `VkStencilOpState Front` | `YamaEngine/Vulkan/VulkanInterop.cs` | 847 |
| `FrontFace` | `VkComponentSwizzle` | `VkFrontFace FrontFace` | `YamaEngine/Vulkan/VulkanInterop.cs` | 802 |
| `FullDrawIndexUint32` | `VkComponentSwizzle` | `Bool32 FullDrawIndexUint32` | `YamaEngine/Vulkan/VulkanInterop.cs` | 512 |
| `G` | `VkComponentSwizzle` | `VkComponentSwizzle G` | `YamaEngine/Vulkan/VulkanInterop.cs` | 650 |
| `GeometryShader` | `VkComponentSwizzle` | `Bool32 GeometryShader` | `YamaEngine/Vulkan/VulkanInterop.cs` | 515 |
| `GetAspectMask` | `VkFormatMapper` | `static ImageAspectFlags GetAspectMask(Format fmt)` | `YamaEngine/Vulkan/VulkanResources.cs` | 310 |
| `GetBackBuffer` | `VulkanSwapChain` | `override RHITexture GetBackBuffer(int index)` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 546 |
| `GetBackBufferRTV` | `VulkanSwapChain` | `override RHIDescriptorHandle GetBackBufferRTV(int index)` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 579 |
| `GetBufferMemoryRequirements` | `VkApi` | `void GetBufferMemoryRequirements(ulong buffer, VkMemoryRequirements* pMemReq)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1545 |
| `GetCommandQueue` | `VulkanDevice` | `override RHICommandQueue GetCommandQueue(RHIQueueType type)` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1199 |
| `GetCurrentBackBuffer` | `VulkanSwapChain` | `override RHITexture GetCurrentBackBuffer()` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 594 |
| `GetCurrentBackBufferRTV` | `VulkanSwapChain` | `override RHIDescriptorHandle GetCurrentBackBufferRTV()` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 602 |
| `GetCurrentImage` | `VulkanSwapChain` | `Image GetCurrentImage()` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 454 |
| `GetCurrentImageView` | `VulkanSwapChain` | `ImageView GetCurrentImageView()` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 449 |
| `GetDSV` | `VulkanDescriptorManager` | `ImageView GetDSV(RHIDescriptorHandle handle)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 665 |
| `GetDSVTexture` | `VulkanDescriptorManager` | `VulkanTexture GetDSVTexture(RHIDescriptorHandle handle)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 677 |
| `GetDescriptorIndex` | `HandleType` | `static int GetDescriptorIndex(RHIDescriptorHandle handle)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 59 |
| `GetDeviceProcAddr` | `VulkanNative` | `static extern IntPtr GetDeviceProcAddr(Device device, byte* pName)` | `YamaEngine/Vulkan/VulkanDevice.cs` | 63 |
| `GetDeviceQueue` | `VkApi` | `void GetDeviceQueue(uint queueFamilyIndex, uint queueIndex, out ulong pQueue)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1537 |
| `GetFenceStatus` | `VkApi` | `VkResult GetFenceStatus(ulong fence)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1635 |
| `GetHandleType` | `HandleType` | `static HandleType GetHandleType(RHIDescriptorHandle handle)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 54 |
| `GetImageMemoryRequirements` | `VkApi` | `void GetImageMemoryRequirements(ulong image, VkMemoryRequirements* pMemReq)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1551 |
| `GetImageSubresourceLayout` | `VkApi` | `void GetImageSubresourceLayout(ulong image, VkImageSubresource* pSub, VkSubresourceLayout* pLayout)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1553 |
| `GetImageView` | `HandleType` | `static ImageView GetImageView(RHIDescriptorHandle handle)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 64 |
| `GetInstanceProcAddr` | `VulkanLoader` | `static extern IntPtr GetInstanceProcAddr(ulong instance, sbyte* pName)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1277 |
| `GetInstanceProcAddr` | `VulkanNative` | `static extern IntPtr GetInstanceProcAddr(Instance instance, byte* pName)` | `YamaEngine/Vulkan/VulkanDevice.cs` | 59 |
| `GetMappedPointer` | `VulkanBuffer` | `void* GetMappedPointer()` | `YamaEngine/Vulkan/VulkanResources.cs` | 817 |
| `GetModuleHandle` | `VulkanLoader` | `static extern IntPtr GetModuleHandle(string? lpModuleName)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1292 |
| `GetOrCreateBuffer` | `VkCommandPoolManager` | `CommandBuffer GetOrCreateBuffer(int threadId)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 109 |
| `GetOrCreatePool` | `VkCommandPoolManager` | `CommandPool GetOrCreatePool(int threadId)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 134 |
| `GetOrCreateSampler` | `SamplerCache` | `RHIDescriptorHandle GetOrCreateSampler(RHISamplerDesc desc)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 252 |
| `GetPhysicalDeviceFeatures` | `VkApi` | `void GetPhysicalDeviceFeatures(ulong physicalDevice, VkPhysicalDeviceFeatures* pFeatures)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1529 |
| `GetPhysicalDeviceMemoryProperties` | `VkApi` | `void GetPhysicalDeviceMemoryProperties(ulong physicalDevice, VkPhysicalDeviceMemoryProperties* pMemoryProperties)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1527 |
| `GetPhysicalDeviceProperties` | `VkApi` | `void GetPhysicalDeviceProperties(ulong physicalDevice, VkPhysicalDeviceProperties* pProperties)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1525 |
| `GetPhysicalDeviceQueueFamilyProperties` | `VkApi` | `void GetPhysicalDeviceQueueFamilyProperties(ulong physicalDevice, uint* pCount, VkQueueFamilyProperties* pProps)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1531 |
| `GetPhysicalDeviceSurfaceCapabilitiesKHR` | `SwapchainApi` | `Result GetPhysicalDeviceSurfaceCapabilitiesKHR(PhysicalDevice physicalDevice, SurfaceKHR surface,` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 59 |
| `GetPhysicalDeviceSurfaceCapabilitiesKHR` | `VkApi` | `VkResult GetPhysicalDeviceSurfaceCapabilitiesKHR(ulong physicalDevice, ulong surface, VkSurfaceCapabilitiesKHR* pCaps)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1693 |
| `GetPhysicalDeviceSurfaceFormatsKHR` | `SwapchainApi` | `Result GetPhysicalDeviceSurfaceFormatsKHR(PhysicalDevice physicalDevice, SurfaceKHR surface,` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 68 |
| `GetPhysicalDeviceSurfaceFormatsKHR` | `VkApi` | `VkResult GetPhysicalDeviceSurfaceFormatsKHR(ulong physicalDevice, ulong surface, uint* pCount, VkSurfaceFormatKHR* pFormats)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1695 |
| `GetPhysicalDeviceSurfacePresentModesKHR` | `SwapchainApi` | `Result GetPhysicalDeviceSurfacePresentModesKHR(PhysicalDevice physicalDevice, SurfaceKHR surface,` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 72 |
| `GetPhysicalDeviceSurfacePresentModesKHR` | `VkApi` | `VkResult GetPhysicalDeviceSurfacePresentModesKHR(ulong physicalDevice, ulong surface, uint* pCount, VkPresentModeKHR* pModes)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1697 |
| `GetPhysicalDeviceWin32PresentationSupportKHR` | `SwapchainApi` | `Bool32 GetPhysicalDeviceWin32PresentationSupportKHR(PhysicalDevice physicalDevice, uint queueFamily)` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 103 |
| `GetPhysicalDeviceWin32PresentationSupportKHR` | `VkApi` | `Bool32 GetPhysicalDeviceWin32PresentationSupportKHR(ulong physicalDevice, uint queueFamilyIndex)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1701 |
| `GetPipelineCacheData` | `VulkanDevice` | `byte[] GetPipelineCacheData()` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1050 |
| `GetRTV` | `VulkanDescriptorManager` | `ImageView GetRTV(RHIDescriptorHandle handle)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 659 |
| `GetRTVTexture` | `VulkanDescriptorManager` | `VulkanTexture GetRTVTexture(RHIDescriptorHandle handle)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 671 |
| `GetSampler` | `SamplerCache` | `Sampler GetSampler(int index)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 244 |
| `GetSampler` | `SamplerCacheExtensions` | `static Sampler GetSampler(this SamplerCache cache, int index)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 819 |
| `GetSwapchainImages` | `SwapchainApi` | `Result GetSwapchainImages(Device device, SwapchainKHR swapchain, uint* pSwapchainImageCount, Image* pSwapchainImages)` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 85 |
| `GetSwapchainImagesKHR` | `VkApi` | `VkResult GetSwapchainImagesKHR(ulong swapchain, uint* pCount, ulong* pImages)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1687 |
| `GetUtf8Ptr` | `VulkanLoader` | `static IntPtr GetUtf8Ptr(string s)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1294 |
| `GetValue` | `VkSemaphore` | `ulong GetValue()` | `YamaEngine/Vulkan/VulkanResources.cs` | 1051 |
| `GpuVirtualAddress` | `VulkanBuffer` | `override ulong GpuVirtualAddress` | `YamaEngine/Vulkan/VulkanResources.cs` | 810 |
| `GpuVirtualAddress` | `VulkanTexture` | `override ulong GpuVirtualAddress` | `YamaEngine/Vulkan/VulkanResources.cs` | 987 |
| `Handle` | `VkSemaphore` | `Semaphore Handle` | `YamaEngine/Vulkan/VulkanResources.cs` | 1026 |
| `HeapIndex` | `VkComponentSwizzle` | `uint HeapIndex` | `YamaEngine/Vulkan/VulkanInterop.cs` | 498 |
| `Hinstance` | `VkComponentSwizzle` | `IntPtr Hinstance` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1245 |
| `Hinstance` | `Win32SurfaceCreateInfoKHR` | `IntPtr Hinstance` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 23 |
| `Hwnd` | `VkComponentSwizzle` | `IntPtr Hwnd` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1246 |
| `Hwnd` | `Win32SurfaceCreateInfoKHR` | `IntPtr Hwnd` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 24 |
| `IASetIndexBuffer` | `VulkanCommandList` | `override void IASetIndexBuffer(RHIBuffer buffer, ulong offset, uint sizeInBytes, RHIFormat format)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1497 |
| `IASetIndexBuffer` | `VulkanCommandList` | `override void IASetIndexBuffer(RHIBuffer buffer, RHIFormat format, ulong offset)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1502 |
| `IASetPrimitiveTopology` | `VulkanCommandList` | `override void IASetPrimitiveTopology(RHIPrimitiveTopology topology)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1477 |
| `IASetVertexBuffers` | `VulkanCommandList` | `override void IASetVertexBuffers(uint startSlot, RHIBuffer buffer, ulong offset, uint stride, uint sizeInBytes)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1483 |
| `IASetVertexBuffers` | `VulkanCommandList` | `new void IASetVertexBuffers(int startSlot, RHIBuffer buffer, ulong stride, ulong offset)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1489 |
| `Image` | `VkComponentSwizzle` | `VkImage Image` | `YamaEngine/Vulkan/VulkanInterop.cs` | 689 |
| `Image` | `VkComponentSwizzle` | `VkImage Image` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1104 |
| `ImageArrayLayers` | `VkComponentSwizzle` | `uint ImageArrayLayers` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1205 |
| `ImageColorSpace` | `VkComponentSwizzle` | `VkColorSpaceKHR ImageColorSpace` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1203 |
| `ImageCubeArray` | `VkComponentSwizzle` | `Bool32 ImageCubeArray` | `YamaEngine/Vulkan/VulkanInterop.cs` | 513 |
| `ImageExtent` | `VkComponentSwizzle` | `VkExtent3D ImageExtent` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1139 |
| `ImageExtent` | `VkComponentSwizzle` | `VkExtent2D ImageExtent` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1204 |
| `ImageFormat` | `VkComponentSwizzle` | `VkFormat ImageFormat` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1202 |
| `ImageLayout` | `VkComponentSwizzle` | `VkImageLayout ImageLayout` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1017 |
| `ImageOffset` | `VkComponentSwizzle` | `VkOffset3D ImageOffset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1138 |
| `ImageSharingMode` | `VkComponentSwizzle` | `VkSharingMode ImageSharingMode` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1207 |
| `ImageSubresource` | `VkComponentSwizzle` | `VkImageSubresource ImageSubresource` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1137 |
| `ImageType` | `VkComponentSwizzle` | `VkImageType ImageType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 614 |
| `ImageUsage` | `VkComponentSwizzle` | `VkImageUsageFlags ImageUsage` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1206 |
| `ImageView` | `VkComponentSwizzle` | `VkImageView ImageView` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1016 |
| `IndependentBlend` | `VkComponentSwizzle` | `Bool32 IndependentBlend` | `YamaEngine/Vulkan/VulkanInterop.cs` | 514 |
| `InheritedQueries` | `VkComponentSwizzle` | `Bool32 InheritedQueries` | `YamaEngine/Vulkan/VulkanInterop.cs` | 565 |
| `InitialLayout` | `VkComponentSwizzle` | `VkImageLayout InitialLayout` | `YamaEngine/Vulkan/VulkanInterop.cs` | 625 |
| `InputRate` | `VkComponentSwizzle` | `int InputRate` | `YamaEngine/Vulkan/VulkanInterop.cs` | 746 |
| `IsAvailable` | `VulkanShaderCompiler` | `bool IsAvailable` | `YamaEngine/Vulkan/VulkanDevice.cs` | 163 |
| `IsDedicated` | `VkAllocation` | `bool IsDedicated` | `YamaEngine/Vulkan/VulkanResources.cs` | 415 |
| `LargePoints` | `VkComponentSwizzle` | `Bool32 LargePoints` | `YamaEngine/Vulkan/VulkanInterop.cs` | 527 |
| `LayerCount` | `VkComponentSwizzle` | `uint LayerCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 662 |
| `Layout` | `VkComponentSwizzle` | `VkPipelineLayout Layout` | `YamaEngine/Vulkan/VulkanInterop.cs` | 925 |
| `Layout` | `VkComponentSwizzle` | `VkPipelineLayout Layout` | `YamaEngine/Vulkan/VulkanInterop.cs` | 939 |
| `Level` | `VkComponentSwizzle` | `int Level` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1050 |
| `LevelCount` | `VkComponentSwizzle` | `uint LevelCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 660 |
| `Limits` | `VkComponentSwizzle` | `VkPhysicalDeviceLimits Limits` | `YamaEngine/Vulkan/VulkanInterop.cs` | 372 |
| `LineWidth` | `VkComponentSwizzle` | `float LineWidth` | `YamaEngine/Vulkan/VulkanInterop.cs` | 807 |
| `LineWidthGranularity` | `VkComponentSwizzle` | `float LineWidthGranularity` | `YamaEngine/Vulkan/VulkanInterop.cs` | 477 |
| `Location` | `VkComponentSwizzle` | `uint Location` | `YamaEngine/Vulkan/VulkanInterop.cs` | 752 |
| `LogicOp` | `VkComponentSwizzle` | `Bool32 LogicOp` | `YamaEngine/Vulkan/VulkanInterop.cs` | 519 |
| `LogicOp` | `VkComponentSwizzle` | `int LogicOp` | `YamaEngine/Vulkan/VulkanInterop.cs` | 873 |
| `LogicOpEnable` | `VkComponentSwizzle` | `Bool32 LogicOpEnable` | `YamaEngine/Vulkan/VulkanInterop.cs` | 872 |
| `MagFilter` | `VkComponentSwizzle` | `VkFilter MagFilter` | `YamaEngine/Vulkan/VulkanInterop.cs` | 702 |
| `Map` | `VkMemoryAllocator` | `void* Map(VkAllocation alloc)` | `YamaEngine/Vulkan/VulkanResources.cs` | 549 |
| `MapEntryCount` | `VkComponentSwizzle` | `uint MapEntryCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1260 |
| `MapMemory` | `VkApi` | `VkResult MapMemory(ulong memory, ulong offset, ulong size, uint flags, out IntPtr ppData)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1563 |
| `MappedPtr` | `MemoryBlock` | `void* MappedPtr` | `YamaEngine/Vulkan/VulkanResources.cs` | 592 |
| `MappedPtr` | `VkAllocation` | `void* MappedPtr` | `YamaEngine/Vulkan/VulkanResources.cs` | 416 |
| `MaxAnisotropy` | `VkComponentSwizzle` | `float MaxAnisotropy` | `YamaEngine/Vulkan/VulkanInterop.cs` | 710 |
| `MaxBoundDescriptorSets` | `VkComponentSwizzle` | `uint MaxBoundDescriptorSets` | `YamaEngine/Vulkan/VulkanInterop.cs` | 390 |
| `MaxClipDistances` | `VkComponentSwizzle` | `uint MaxClipDistances` | `YamaEngine/Vulkan/VulkanInterop.cs` | 470 |
| `MaxColorAttachments` | `VkComponentSwizzle` | `uint MaxColorAttachments` | `YamaEngine/Vulkan/VulkanInterop.cs` | 461 |
| `MaxCombinedClipAndCullDistances` | `VkComponentSwizzle` | `uint MaxCombinedClipAndCullDistances` | `YamaEngine/Vulkan/VulkanInterop.cs` | 472 |
| `MaxComputeSharedMemorySize` | `VkComponentSwizzle` | `uint MaxComputeSharedMemorySize` | `YamaEngine/Vulkan/VulkanInterop.cs` | 428 |
| `MaxComputeWorkGroupInvocations` | `VkComponentSwizzle` | `uint MaxComputeWorkGroupInvocations` | `YamaEngine/Vulkan/VulkanInterop.cs` | 430 |
| `MaxCullDistances` | `VkComponentSwizzle` | `uint MaxCullDistances` | `YamaEngine/Vulkan/VulkanInterop.cs` | 471 |
| `MaxDepthBounds` | `VkComponentSwizzle` | `float MaxDepthBounds` | `YamaEngine/Vulkan/VulkanInterop.cs` | 850 |
| `MaxDescriptorSetInputAttachments` | `VkComponentSwizzle` | `uint MaxDescriptorSetInputAttachments` | `YamaEngine/Vulkan/VulkanInterop.cs` | 405 |
| `MaxDescriptorSetSampledImages` | `VkComponentSwizzle` | `uint MaxDescriptorSetSampledImages` | `YamaEngine/Vulkan/VulkanInterop.cs` | 403 |
| `MaxDescriptorSetSamplers` | `VkComponentSwizzle` | `uint MaxDescriptorSetSamplers` | `YamaEngine/Vulkan/VulkanInterop.cs` | 398 |
| `MaxDescriptorSetStorageBuffers` | `VkComponentSwizzle` | `uint MaxDescriptorSetStorageBuffers` | `YamaEngine/Vulkan/VulkanInterop.cs` | 401 |
| `MaxDescriptorSetStorageBuffersDynamic` | `VkComponentSwizzle` | `uint MaxDescriptorSetStorageBuffersDynamic` | `YamaEngine/Vulkan/VulkanInterop.cs` | 402 |
| `MaxDescriptorSetStorageImages` | `VkComponentSwizzle` | `uint MaxDescriptorSetStorageImages` | `YamaEngine/Vulkan/VulkanInterop.cs` | 404 |
| `MaxDescriptorSetUniformBuffers` | `VkComponentSwizzle` | `uint MaxDescriptorSetUniformBuffers` | `YamaEngine/Vulkan/VulkanInterop.cs` | 399 |
| `MaxDescriptorSetUniformBuffersDynamic` | `VkComponentSwizzle` | `uint MaxDescriptorSetUniformBuffersDynamic` | `YamaEngine/Vulkan/VulkanInterop.cs` | 400 |
| `MaxDrawIndexedIndexValue` | `VkComponentSwizzle` | `uint MaxDrawIndexedIndexValue` | `YamaEngine/Vulkan/VulkanInterop.cs` | 435 |
| `MaxDrawIndirectCount` | `VkComponentSwizzle` | `uint MaxDrawIndirectCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 436 |
| `MaxFeatureLevel` | `VulkanDevice` | `override string MaxFeatureLevel` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1182 |
| `MaxFragmentCombinedOutputResources` | `VkComponentSwizzle` | `uint MaxFragmentCombinedOutputResources` | `YamaEngine/Vulkan/VulkanInterop.cs` | 427 |
| `MaxFragmentDualSrcAttachments` | `VkComponentSwizzle` | `uint MaxFragmentDualSrcAttachments` | `YamaEngine/Vulkan/VulkanInterop.cs` | 426 |
| `MaxFragmentInputComponents` | `VkComponentSwizzle` | `uint MaxFragmentInputComponents` | `YamaEngine/Vulkan/VulkanInterop.cs` | 424 |
| `MaxFragmentOutputAttachments` | `VkComponentSwizzle` | `uint MaxFragmentOutputAttachments` | `YamaEngine/Vulkan/VulkanInterop.cs` | 425 |
| `MaxFramebufferHeight` | `VkComponentSwizzle` | `uint MaxFramebufferHeight` | `YamaEngine/Vulkan/VulkanInterop.cs` | 455 |
| `MaxFramebufferLayers` | `VkComponentSwizzle` | `uint MaxFramebufferLayers` | `YamaEngine/Vulkan/VulkanInterop.cs` | 456 |
| `MaxFramebufferWidth` | `VkComponentSwizzle` | `uint MaxFramebufferWidth` | `YamaEngine/Vulkan/VulkanInterop.cs` | 454 |
| `MaxGeometryInputComponents` | `VkComponentSwizzle` | `uint MaxGeometryInputComponents` | `YamaEngine/Vulkan/VulkanInterop.cs` | 420 |
| `MaxGeometryOutputComponents` | `VkComponentSwizzle` | `uint MaxGeometryOutputComponents` | `YamaEngine/Vulkan/VulkanInterop.cs` | 421 |
| `MaxGeometryOutputVertices` | `VkComponentSwizzle` | `uint MaxGeometryOutputVertices` | `YamaEngine/Vulkan/VulkanInterop.cs` | 422 |
| `MaxGeometryShaderInvocations` | `VkComponentSwizzle` | `uint MaxGeometryShaderInvocations` | `YamaEngine/Vulkan/VulkanInterop.cs` | 419 |
| `MaxGeometryTotalOutputComponents` | `VkComponentSwizzle` | `uint MaxGeometryTotalOutputComponents` | `YamaEngine/Vulkan/VulkanInterop.cs` | 423 |
| `MaxImageArrayLayers` | `VkComponentSwizzle` | `uint MaxImageArrayLayers` | `YamaEngine/Vulkan/VulkanInterop.cs` | 381 |
| `MaxImageArrayLayers` | `VkComponentSwizzle` | `uint MaxImageArrayLayers` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1180 |
| `MaxImageCount` | `VkComponentSwizzle` | `uint MaxImageCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1176 |
| `MaxImageDimension2D` | `VkComponentSwizzle` | `uint MaxImageDimension2D` | `YamaEngine/Vulkan/VulkanInterop.cs` | 378 |
| `MaxImageDimension3D` | `VkComponentSwizzle` | `uint MaxImageDimension3D` | `YamaEngine/Vulkan/VulkanInterop.cs` | 379 |
| `MaxImageDimensionCube` | `VkComponentSwizzle` | `uint MaxImageDimensionCube` | `YamaEngine/Vulkan/VulkanInterop.cs` | 380 |
| `MaxImageExtent` | `VkComponentSwizzle` | `VkExtent2D MaxImageExtent` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1179 |
| `MaxInterpolationOffset` | `VkComponentSwizzle` | `float MaxInterpolationOffset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 452 |
| `MaxLod` | `VkComponentSwizzle` | `float MaxLod` | `YamaEngine/Vulkan/VulkanInterop.cs` | 714 |
| `MaxMemoryAllocationCount` | `VkComponentSwizzle` | `uint MaxMemoryAllocationCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 386 |
| `MaxPerStageDescriptorInputAttachments` | `VkComponentSwizzle` | `uint MaxPerStageDescriptorInputAttachments` | `YamaEngine/Vulkan/VulkanInterop.cs` | 396 |
| `MaxPerStageDescriptorSampledImages` | `VkComponentSwizzle` | `uint MaxPerStageDescriptorSampledImages` | `YamaEngine/Vulkan/VulkanInterop.cs` | 394 |
| `MaxPerStageDescriptorSamplers` | `VkComponentSwizzle` | `uint MaxPerStageDescriptorSamplers` | `YamaEngine/Vulkan/VulkanInterop.cs` | 391 |
| `MaxPerStageDescriptorStorageBuffers` | `VkComponentSwizzle` | `uint MaxPerStageDescriptorStorageBuffers` | `YamaEngine/Vulkan/VulkanInterop.cs` | 393 |
| `MaxPerStageDescriptorStorageImages` | `VkComponentSwizzle` | `uint MaxPerStageDescriptorStorageImages` | `YamaEngine/Vulkan/VulkanInterop.cs` | 395 |
| `MaxPerStageDescriptorUniformBuffers` | `VkComponentSwizzle` | `uint MaxPerStageDescriptorUniformBuffers` | `YamaEngine/Vulkan/VulkanInterop.cs` | 392 |
| `MaxPerStageResources` | `VkComponentSwizzle` | `uint MaxPerStageResources` | `YamaEngine/Vulkan/VulkanInterop.cs` | 397 |
| `MaxPushConstantsSize` | `VkComponentSwizzle` | `uint MaxPushConstantsSize` | `YamaEngine/Vulkan/VulkanInterop.cs` | 385 |
| `MaxSampleMaskWords` | `VkComponentSwizzle` | `uint MaxSampleMaskWords` | `YamaEngine/Vulkan/VulkanInterop.cs` | 467 |
| `MaxSamplerAllocationCount` | `VkComponentSwizzle` | `uint MaxSamplerAllocationCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 387 |
| `MaxSamplerAnisotropy` | `VkComponentSwizzle` | `float MaxSamplerAnisotropy` | `YamaEngine/Vulkan/VulkanInterop.cs` | 438 |
| `MaxSamplerLodBias` | `VkComponentSwizzle` | `float MaxSamplerLodBias` | `YamaEngine/Vulkan/VulkanInterop.cs` | 437 |
| `MaxSets` | `VkComponentSwizzle` | `uint MaxSets` | `YamaEngine/Vulkan/VulkanInterop.cs` | 989 |
| `MaxShaderModel` | `VulkanDevice` | `override RHIShaderModel MaxShaderModel` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1166 |
| `MaxStorageBufferRange` | `VkComponentSwizzle` | `uint MaxStorageBufferRange` | `YamaEngine/Vulkan/VulkanInterop.cs` | 384 |
| `MaxTessellationControlPerPatchOutputComponents` | `VkComponentSwizzle` | `uint MaxTessellationControlPerPatchOutputComponents` | `YamaEngine/Vulkan/VulkanInterop.cs` | 415 |
| `MaxTessellationControlPerVertexInputComponents` | `VkComponentSwizzle` | `uint MaxTessellationControlPerVertexInputComponents` | `YamaEngine/Vulkan/VulkanInterop.cs` | 413 |
| `MaxTessellationControlPerVertexOutputComponents` | `VkComponentSwizzle` | `uint MaxTessellationControlPerVertexOutputComponents` | `YamaEngine/Vulkan/VulkanInterop.cs` | 414 |
| `MaxTessellationControlTotalOutputComponents` | `VkComponentSwizzle` | `uint MaxTessellationControlTotalOutputComponents` | `YamaEngine/Vulkan/VulkanInterop.cs` | 416 |
| `MaxTessellationEvaluationInputComponents` | `VkComponentSwizzle` | `uint MaxTessellationEvaluationInputComponents` | `YamaEngine/Vulkan/VulkanInterop.cs` | 417 |
| `MaxTessellationEvaluationOutputComponents` | `VkComponentSwizzle` | `uint MaxTessellationEvaluationOutputComponents` | `YamaEngine/Vulkan/VulkanInterop.cs` | 418 |
| `MaxTessellationGenerationLevel` | `VkComponentSwizzle` | `uint MaxTessellationGenerationLevel` | `YamaEngine/Vulkan/VulkanInterop.cs` | 411 |
| `MaxTessellationPatchSize` | `VkComponentSwizzle` | `uint MaxTessellationPatchSize` | `YamaEngine/Vulkan/VulkanInterop.cs` | 412 |
| `MaxTexelBufferElements` | `VkComponentSwizzle` | `uint MaxTexelBufferElements` | `YamaEngine/Vulkan/VulkanInterop.cs` | 382 |
| `MaxTexelGatherOffset` | `VkComponentSwizzle` | `uint MaxTexelGatherOffset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 450 |
| `MaxTexelOffset` | `VkComponentSwizzle` | `uint MaxTexelOffset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 448 |
| `MaxUniformBufferRange` | `VkComponentSwizzle` | `uint MaxUniformBufferRange` | `YamaEngine/Vulkan/VulkanInterop.cs` | 383 |
| `MaxVertexInputAttributeOffset` | `VkComponentSwizzle` | `uint MaxVertexInputAttributeOffset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 408 |
| `MaxVertexInputAttributes` | `VkComponentSwizzle` | `uint MaxVertexInputAttributes` | `YamaEngine/Vulkan/VulkanInterop.cs` | 406 |
| `MaxVertexInputBindingStride` | `VkComponentSwizzle` | `uint MaxVertexInputBindingStride` | `YamaEngine/Vulkan/VulkanInterop.cs` | 409 |
| `MaxVertexInputBindings` | `VkComponentSwizzle` | `uint MaxVertexInputBindings` | `YamaEngine/Vulkan/VulkanInterop.cs` | 407 |
| `MaxVertexOutputComponents` | `VkComponentSwizzle` | `uint MaxVertexOutputComponents` | `YamaEngine/Vulkan/VulkanInterop.cs` | 410 |
| `MaxViewports` | `VkComponentSwizzle` | `uint MaxViewports` | `YamaEngine/Vulkan/VulkanInterop.cs` | 439 |
| `Memory` | `MemoryBlock` | `DeviceMemory Memory` | `YamaEngine/Vulkan/VulkanResources.cs` | 589 |
| `Memory` | `VkAllocation` | `DeviceMemory Memory` | `YamaEngine/Vulkan/VulkanResources.cs` | 411 |
| `Memory` | `VkComponentSwizzle` | `VkDeviceMemory Memory` | `YamaEngine/Vulkan/VulkanInterop.cs` | 590 |
| `MemoryBlock` | `MemoryBlock` | `MemoryBlock(Vk vk, Device device, uint memoryTypeIndex, ulong size,` | `YamaEngine/Vulkan/VulkanResources.cs` | 595 |
| `MemoryHeapCount` | `VkComponentSwizzle` | `uint MemoryHeapCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 490 |
| `MemoryTypeBits` | `VkComponentSwizzle` | `uint MemoryTypeBits` | `YamaEngine/Vulkan/VulkanInterop.cs` | 573 |
| `MemoryTypeCount` | `VkComponentSwizzle` | `uint MemoryTypeCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 488 |
| `MemoryTypeIndex` | `MemoryBlock` | `uint MemoryTypeIndex` | `YamaEngine/Vulkan/VulkanResources.cs` | 591 |
| `MemoryTypeIndex` | `VkAllocation` | `uint MemoryTypeIndex` | `YamaEngine/Vulkan/VulkanResources.cs` | 414 |
| `MemoryTypeIndex` | `VkComponentSwizzle` | `uint MemoryTypeIndex` | `YamaEngine/Vulkan/VulkanInterop.cs` | 582 |
| `MinDepthBounds` | `VkComponentSwizzle` | `float MinDepthBounds` | `YamaEngine/Vulkan/VulkanInterop.cs` | 849 |
| `MinFilter` | `VkComponentSwizzle` | `VkFilter MinFilter` | `YamaEngine/Vulkan/VulkanInterop.cs` | 703 |
| `MinImageCount` | `VkComponentSwizzle` | `uint MinImageCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1175 |
| `MinImageCount` | `VkComponentSwizzle` | `uint MinImageCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1201 |
| `MinImageExtent` | `VkComponentSwizzle` | `VkExtent2D MinImageExtent` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1178 |
| `MinImageTransferGranularity` | `VkComponentSwizzle` | `VkExtent3D MinImageTransferGranularity` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1236 |
| `MinInterpolationOffset` | `VkComponentSwizzle` | `float MinInterpolationOffset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 451 |
| `MinLod` | `VkComponentSwizzle` | `float MinLod` | `YamaEngine/Vulkan/VulkanInterop.cs` | 713 |
| `MinMemoryMapAlignment` | `VkComponentSwizzle` | `ulong MinMemoryMapAlignment` | `YamaEngine/Vulkan/VulkanInterop.cs` | 443 |
| `MinSampleShading` | `VkComponentSwizzle` | `float MinSampleShading` | `YamaEngine/Vulkan/VulkanInterop.cs` | 818 |
| `MinStorageBufferOffsetAlignment` | `VkComponentSwizzle` | `ulong MinStorageBufferOffsetAlignment` | `YamaEngine/Vulkan/VulkanInterop.cs` | 446 |
| `MinTexelBufferOffsetAlignment` | `VkComponentSwizzle` | `ulong MinTexelBufferOffsetAlignment` | `YamaEngine/Vulkan/VulkanInterop.cs` | 444 |
| `MinTexelGatherOffset` | `VkComponentSwizzle` | `int MinTexelGatherOffset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 449 |
| `MinTexelOffset` | `VkComponentSwizzle` | `int MinTexelOffset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 447 |
| `MinUniformBufferOffsetAlignment` | `VkComponentSwizzle` | `ulong MinUniformBufferOffsetAlignment` | `YamaEngine/Vulkan/VulkanInterop.cs` | 445 |
| `MipLevel` | `VkComponentSwizzle` | `uint MipLevel` | `YamaEngine/Vulkan/VulkanInterop.cs` | 669 |
| `MipLevels` | `VkComponentSwizzle` | `uint MipLevels` | `YamaEngine/Vulkan/VulkanInterop.cs` | 617 |
| `MipLodBias` | `VkComponentSwizzle` | `float MipLodBias` | `YamaEngine/Vulkan/VulkanInterop.cs` | 708 |
| `MipmapMode` | `VkComponentSwizzle` | `VkSamplerMipmapMode MipmapMode` | `YamaEngine/Vulkan/VulkanInterop.cs` | 704 |
| `MipmapPrecisionBits` | `VkComponentSwizzle` | `uint MipmapPrecisionBits` | `YamaEngine/Vulkan/VulkanInterop.cs` | 434 |
| `Module` | `VkComponentSwizzle` | `VkShaderModule Module` | `YamaEngine/Vulkan/VulkanInterop.cs` | 736 |
| `MultiDrawIndirect` | `VkComponentSwizzle` | `Bool32 MultiDrawIndirect` | `YamaEngine/Vulkan/VulkanInterop.cs` | 520 |
| `MultiViewport` | `VkComponentSwizzle` | `Bool32 MultiViewport` | `YamaEngine/Vulkan/VulkanInterop.cs` | 529 |
| `Name` | `VulkanBuffer` | `override string Name` | `YamaEngine/Vulkan/VulkanResources.cs` | 814 |
| `Name` | `VulkanCommandList` | `override string Name` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 420 |
| `Name` | `VulkanPipelineState` | `override string Name` | `YamaEngine/Vulkan/VulkanPipeline.cs` | 668 |
| `Name` | `VulkanRootSignature` | `override string Name` | `YamaEngine/Vulkan/VulkanPipeline.cs` | 92 |
| `Name` | `VulkanTexture` | `override string Name` | `YamaEngine/Vulkan/VulkanResources.cs` | 991 |
| `NewLayout` | `VkComponentSwizzle` | `VkImageLayout NewLayout` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1101 |
| `NonCoherentAtomSize` | `VkComponentSwizzle` | `uint NonCoherentAtomSize` | `YamaEngine/Vulkan/VulkanInterop.cs` | 482 |
| `OMSetBlendFactor` | `VulkanCommandList` | `override void OMSetBlendFactor(in Vector4 blendFactor)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1588 |
| `OMSetRenderTargets` | `VulkanCommandList` | `override void OMSetRenderTargets(RHIDescriptorHandle[] rtvs, RHIDescriptorHandle? dsv)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 983 |
| `OMSetStencilRef` | `VulkanCommandList` | `override void OMSetStencilRef(uint refValue)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1582 |
| `OcclusionQueryPrecise` | `VkComponentSwizzle` | `Bool32 OcclusionQueryPrecise` | `YamaEngine/Vulkan/VulkanInterop.cs` | 534 |
| `Offset` | `MemoryBlock` | `ulong Offset` | `YamaEngine/Vulkan/VulkanResources.cs` | 736 |
| `Offset` | `VkAllocation` | `ulong Offset` | `YamaEngine/Vulkan/VulkanResources.cs` | 412 |
| `Offset` | `VkComponentSwizzle` | `ulong Offset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 591 |
| `Offset` | `VkComponentSwizzle` | `ulong Offset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 676 |
| `Offset` | `VkComponentSwizzle` | `uint Offset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 755 |
| `Offset` | `VkComponentSwizzle` | `uint Offset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 905 |
| `Offset` | `VkComponentSwizzle` | `ulong Offset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1008 |
| `Offset` | `VkComponentSwizzle` | `ulong Offset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1118 |
| `Offset` | `VkComponentSwizzle` | `uint Offset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1253 |
| `OldLayout` | `VkComponentSwizzle` | `VkImageLayout OldLayout` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1100 |
| `OldSwapchain` | `VkComponentSwizzle` | `VkSwapchainKHR OldSwapchain` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1214 |
| `Open` | `VulkanCommandList` | `override void Open()` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 425 |
| `OptimalBufferCopyOffsetAlignment` | `VkComponentSwizzle` | `ulong OptimalBufferCopyOffsetAlignment` | `YamaEngine/Vulkan/VulkanInterop.cs` | 480 |
| `OptimalBufferCopyRowPitchAlignment` | `VkComponentSwizzle` | `ulong OptimalBufferCopyRowPitchAlignment` | `YamaEngine/Vulkan/VulkanInterop.cs` | 481 |
| `PApplicationInfo` | `VkComponentSwizzle` | `VkApplicationInfo* PApplicationInfo` | `YamaEngine/Vulkan/VulkanInterop.cs` | 329 |
| `PApplicationName` | `VkComponentSwizzle` | `IntPtr PApplicationName` | `YamaEngine/Vulkan/VulkanInterop.cs` | 318 |
| `PAttachments` | `VkComponentSwizzle` | `VkPipelineColorBlendAttachmentState* PAttachments` | `YamaEngine/Vulkan/VulkanInterop.cs` | 875 |
| `PBindings` | `VkComponentSwizzle` | `VkDescriptorSetLayoutBinding* PBindings` | `YamaEngine/Vulkan/VulkanInterop.cs` | 973 |
| `PCode` | `VkComponentSwizzle` | `uint* PCode` | `YamaEngine/Vulkan/VulkanInterop.cs` | 726 |
| `PColorAttachmentFormats` | `VkComponentSwizzle` | `VkFormat* PColorAttachmentFormats` | `YamaEngine/Vulkan/VulkanInterop.cs` | 951 |
| `PColorBlendState` | `VkComponentSwizzle` | `VkPipelineColorBlendStateCreateInfo* PColorBlendState` | `YamaEngine/Vulkan/VulkanInterop.cs` | 923 |
| `PCommandBuffers` | `VkComponentSwizzle` | `VkCommandBuffer* PCommandBuffers` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1072 |
| `PDepthStencilState` | `VkComponentSwizzle` | `VkPipelineDepthStencilStateCreateInfo* PDepthStencilState` | `YamaEngine/Vulkan/VulkanInterop.cs` | 922 |
| `PDynamicState` | `VkComponentSwizzle` | `VkPipelineDynamicStateCreateInfo* PDynamicState` | `YamaEngine/Vulkan/VulkanInterop.cs` | 924 |
| `PDynamicStates` | `VkComponentSwizzle` | `VkDynamicState* PDynamicStates` | `YamaEngine/Vulkan/VulkanInterop.cs` | 886 |
| `PEnabledFeatures` | `VkComponentSwizzle` | `VkPhysicalDeviceFeatures* PEnabledFeatures` | `YamaEngine/Vulkan/VulkanInterop.cs` | 359 |
| `PEngineName` | `VkComponentSwizzle` | `IntPtr PEngineName` | `YamaEngine/Vulkan/VulkanInterop.cs` | 320 |
| `PImageIndices` | `VkComponentSwizzle` | `uint* PImageIndices` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1226 |
| `PImageInfo` | `VkComponentSwizzle` | `VkDescriptorImageInfo* PImageInfo` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1030 |
| `PImmutableSamplers` | `VkComponentSwizzle` | `IntPtr PImmutableSamplers` | `YamaEngine/Vulkan/VulkanInterop.cs` | 963 |
| `PInheritanceInfo` | `VkComponentSwizzle` | `IntPtr PInheritanceInfo` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1060 |
| `PInputAssemblyState` | `VkComponentSwizzle` | `IntPtr PInputAssemblyState` | `YamaEngine/Vulkan/VulkanInterop.cs` | 918 |
| `PMultisampleState` | `VkComponentSwizzle` | `VkPipelineMultisampleStateCreateInfo* PMultisampleState` | `YamaEngine/Vulkan/VulkanInterop.cs` | 921 |
| `PName` | `VkComponentSwizzle` | `IntPtr PName` | `YamaEngine/Vulkan/VulkanInterop.cs` | 737 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 315 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 327 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 340 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 351 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 580 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 589 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 599 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 612 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 687 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 700 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 723 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 733 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 762 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 774 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 784 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 796 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 814 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 840 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 870 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 883 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 893 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 913 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 936 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 948 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 970 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 987 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 998 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1024 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1039 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1048 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1058 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1067 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1081 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1089 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1097 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1112 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1126 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1198 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1221 |
| `PNext` | `VkComponentSwizzle` | `IntPtr PNext` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1243 |
| `PNext` | `Win32SurfaceCreateInfoKHR` | `void* PNext` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 21 |
| `PQueueCreateInfos` | `VkComponentSwizzle` | `VkDeviceQueueCreateInfo* PQueueCreateInfos` | `YamaEngine/Vulkan/VulkanInterop.cs` | 354 |
| `PQueueFamilyIndices` | `VkComponentSwizzle` | `uint* PQueueFamilyIndices` | `YamaEngine/Vulkan/VulkanInterop.cs` | 603 |
| `PQueueFamilyIndices` | `VkComponentSwizzle` | `uint* PQueueFamilyIndices` | `YamaEngine/Vulkan/VulkanInterop.cs` | 624 |
| `PQueueFamilyIndices` | `VkComponentSwizzle` | `uint* PQueueFamilyIndices` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1209 |
| `PQueuePriorities` | `VkComponentSwizzle` | `float* PQueuePriorities` | `YamaEngine/Vulkan/VulkanInterop.cs` | 344 |
| `PRasterizationState` | `VkComponentSwizzle` | `VkPipelineRasterizationStateCreateInfo* PRasterizationState` | `YamaEngine/Vulkan/VulkanInterop.cs` | 920 |
| `PResults` | `VkComponentSwizzle` | `VkResult* PResults` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1227 |
| `PSampleMask` | `VkComponentSwizzle` | `IntPtr PSampleMask` | `YamaEngine/Vulkan/VulkanInterop.cs` | 819 |
| `PScissors` | `VkComponentSwizzle` | `VkRect2D* PScissors` | `YamaEngine/Vulkan/VulkanInterop.cs` | 789 |
| `PSetLayouts` | `VkComponentSwizzle` | `VkDescriptorSetLayout* PSetLayouts` | `YamaEngine/Vulkan/VulkanInterop.cs` | 896 |
| `PSetLayouts` | `VkComponentSwizzle` | `VkDescriptorSetLayout* PSetLayouts` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1001 |
| `PSignalSemaphores` | `VkComponentSwizzle` | `ulong* PSignalSemaphores` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1074 |
| `PSpecializationInfo` | `VkComponentSwizzle` | `IntPtr PSpecializationInfo` | `YamaEngine/Vulkan/VulkanInterop.cs` | 738 |
| `PStages` | `VkComponentSwizzle` | `VkPipelineShaderStageCreateInfo* PStages` | `YamaEngine/Vulkan/VulkanInterop.cs` | 916 |
| `PSwapchains` | `VkComponentSwizzle` | `VkSwapchainKHR* PSwapchains` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1225 |
| `PTexelBufferView` | `VkComponentSwizzle` | `IntPtr PTexelBufferView` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1032 |
| `PVertexAttributeDescriptions` | `VkComponentSwizzle` | `VkVertexInputAttributeDescription* PVertexAttributeDescriptions` | `YamaEngine/Vulkan/VulkanInterop.cs` | 767 |
| `PVertexBindingDescriptions` | `VkComponentSwizzle` | `VkVertexInputBindingDescription* PVertexBindingDescriptions` | `YamaEngine/Vulkan/VulkanInterop.cs` | 765 |
| `PVertexInputState` | `VkComponentSwizzle` | `IntPtr PVertexInputState` | `YamaEngine/Vulkan/VulkanInterop.cs` | 917 |
| `PViewportState` | `VkComponentSwizzle` | `VkPipelineViewportStateCreateInfo* PViewportState` | `YamaEngine/Vulkan/VulkanInterop.cs` | 919 |
| `PViewports` | `VkComponentSwizzle` | `VkViewport* PViewports` | `YamaEngine/Vulkan/VulkanInterop.cs` | 787 |
| `PWaitDstStageMask` | `VkComponentSwizzle` | `VkPipelineStageFlags* PWaitDstStageMask` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1070 |
| `PWaitSemaphores` | `VkComponentSwizzle` | `ulong* PWaitSemaphores` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1069 |
| `PWaitSemaphores` | `VkComponentSwizzle` | `ulong* PWaitSemaphores` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1223 |
| `PassOp` | `VkComponentSwizzle` | `VkStencilOp PassOp` | `YamaEngine/Vulkan/VulkanInterop.cs` | 828 |
| `PipelineStatisticsQuery` | `VkComponentSwizzle` | `Bool32 PipelineStatisticsQuery` | `YamaEngine/Vulkan/VulkanInterop.cs` | 535 |
| `PipelineType` | `VulkanPipelineState` | `override RHIPipelineType PipelineType` | `YamaEngine/Vulkan/VulkanPipeline.cs` | 669 |
| `PointSizeGranularity` | `VkComponentSwizzle` | `float PointSizeGranularity` | `YamaEngine/Vulkan/VulkanInterop.cs` | 476 |
| `PolygonMode` | `VkComponentSwizzle` | `VkPolygonMode PolygonMode` | `YamaEngine/Vulkan/VulkanInterop.cs` | 800 |
| `PoolSizeCount` | `VkComponentSwizzle` | `uint PoolSizeCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 990 |
| `PpEnabledExtensionNames` | `VkComponentSwizzle` | `IntPtr PpEnabledExtensionNames` | `YamaEngine/Vulkan/VulkanInterop.cs` | 333 |
| `PpEnabledExtensionNames` | `VkComponentSwizzle` | `IntPtr PpEnabledExtensionNames` | `YamaEngine/Vulkan/VulkanInterop.cs` | 358 |
| `PpEnabledLayerNames` | `VkComponentSwizzle` | `IntPtr PpEnabledLayerNames` | `YamaEngine/Vulkan/VulkanInterop.cs` | 331 |
| `PpEnabledLayerNames` | `VkComponentSwizzle` | `IntPtr PpEnabledLayerNames` | `YamaEngine/Vulkan/VulkanInterop.cs` | 356 |
| `PreTransform` | `VkComponentSwizzle` | `uint PreTransform` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1210 |
| `Present` | `VulkanSwapChain` | `void Present(VulkanCommandQueue queue, VulkanCommandList? cmdList = null)` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 400 |
| `Present` | `VulkanSwapChain` | `override void Present(bool vsync)` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 610 |
| `Present` | `VulkanSwapChain` | `void Present(int vsync)` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 619 |
| `PresentMode` | `VkComponentSwizzle` | `VkPresentModeKHR PresentMode` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1212 |
| `PrimitiveRestartEnable` | `VkComponentSwizzle` | `Bool32 PrimitiveRestartEnable` | `YamaEngine/Vulkan/VulkanInterop.cs` | 777 |
| `PropertyFlags` | `VkComponentSwizzle` | `VkMemoryPropertyFlags PropertyFlags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 497 |
| `PtrToString` | `VkHelper` | `static unsafe string PtrToString(byte* ptr)` | `YamaEngine/Vulkan/VulkanResources.cs` | 378 |
| `PushConstantRangeCount` | `VkComponentSwizzle` | `uint PushConstantRangeCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 897 |
| `QueueCount` | `VkComponentSwizzle` | `uint QueueCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 343 |
| `QueueCount` | `VkComponentSwizzle` | `uint QueueCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1234 |
| `QueueCreateInfoCount` | `VkComponentSwizzle` | `uint QueueCreateInfoCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 353 |
| `QueueFamilyIndex` | `VkComponentSwizzle` | `uint QueueFamilyIndex` | `YamaEngine/Vulkan/VulkanInterop.cs` | 342 |
| `QueueFamilyIndex` | `VkComponentSwizzle` | `uint QueueFamilyIndex` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1041 |
| `QueueFamilyIndexCount` | `VkComponentSwizzle` | `uint QueueFamilyIndexCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 602 |
| `QueueFamilyIndexCount` | `VkComponentSwizzle` | `uint QueueFamilyIndexCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 623 |
| `QueueFamilyIndexCount` | `VkComponentSwizzle` | `uint QueueFamilyIndexCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1208 |
| `QueueFlags` | `VkComponentSwizzle` | `VkQueueFlags QueueFlags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1233 |
| `QueuePresent` | `SwapchainApi` | `Result QueuePresent(Queue queue, PresentInfoKHR* pPresentInfo)` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 97 |
| `QueuePresentKHR` | `VkApi` | `VkResult QueuePresentKHR(ulong queue, VkPresentInfoKHR* pPresentInfo)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1691 |
| `QueueSubmit` | `VkApi` | `VkResult QueueSubmit(ulong queue, uint count, VkSubmitInfo* pSubmits, ulong fence)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1619 |
| `QueueType` | `VulkanCommandList` | `override RHIQueueType QueueType` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 421 |
| `QueueWaitIdle` | `VkApi` | `void QueueWaitIdle(ulong queue)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1621 |
| `R` | `VkComponentSwizzle` | `VkComponentSwizzle R` | `YamaEngine/Vulkan/VulkanInterop.cs` | 649 |
| `RSSetScissorRect` | `VulkanCommandList` | `override void RSSetScissorRect(int left, int top, int right, int bottom)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1090 |
| `RSSetScissorRects` | `VulkanCommandList` | `override void RSSetScissorRects(RHIRect[] rects)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1097 |
| `RSSetViewport` | `VulkanCommandList` | `override void RSSetViewport(float x, float y, float width, float height, float minDepth, float maxDepth)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1073 |
| `RSSetViewports` | `VulkanCommandList` | `override void RSSetViewports(RHIViewport[] viewports)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1080 |
| `Range` | `VkComponentSwizzle` | `ulong Range` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1009 |
| `RasterizationSamples` | `VkComponentSwizzle` | `VkSampleCountFlags RasterizationSamples` | `YamaEngine/Vulkan/VulkanInterop.cs` | 816 |
| `RasterizerDiscardEnable` | `VkComponentSwizzle` | `Bool32 RasterizerDiscardEnable` | `YamaEngine/Vulkan/VulkanInterop.cs` | 799 |
| `Reference` | `VkComponentSwizzle` | `uint Reference` | `YamaEngine/Vulkan/VulkanInterop.cs` | 833 |
| `RenderPass` | `VkComponentSwizzle` | `VkRenderPass RenderPass` | `YamaEngine/Vulkan/VulkanInterop.cs` | 926 |
| `Reset` | `VulkanCommandList` | `override void Reset(RHIPipelineState? initialState = null)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 463 |
| `ResetCommandBuffer` | `VkApi` | `VkResult ResetCommandBuffer(ulong cmdBuffer, uint flags)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1617 |
| `ResetEvent` | `Win32Interop` | `static extern bool ResetEvent(IntPtr hEvent)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 26 |
| `ResetFences` | `VkApi` | `VkResult ResetFences(uint count, ulong* pFences)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1633 |
| `ResetPools` | `VkCommandPoolManager` | `void ResetPools()` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 145 |
| `Resize` | `VulkanSwapChain` | `void Resize(uint width, uint height)` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 460 |
| `Resize` | `VulkanSwapChain` | `override void Resize(int width, int height)` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 646 |
| `ResourceBarrier` | `VulkanCommandList` | `override void ResourceBarrier(RHIResource resource, RHIResourceState stateBefore,` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 498 |
| `ResourceBarrier` | `VulkanCommandList` | `new void ResourceBarrier(RHIResourceBarrier barrier)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 519 |
| `ResourceBarriers` | `VulkanCommandList` | `new void ResourceBarriers(RHIResourceBarrier[] barriers)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 525 |
| `ReturnBuffer` | `VkCommandPoolManager` | `void ReturnBuffer(int threadId, CommandBuffer cmd)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 139 |
| `RobustBufferAccess` | `VkComponentSwizzle` | `Bool32 RobustBufferAccess` | `YamaEngine/Vulkan/VulkanInterop.cs` | 511 |
| `RowPitch` | `VkComponentSwizzle` | `ulong RowPitch` | `YamaEngine/Vulkan/VulkanInterop.cs` | 678 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 314 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 326 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 339 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 350 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 579 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 588 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 598 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 611 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 686 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 699 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 722 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 732 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 761 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 773 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 783 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 795 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 813 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 839 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 869 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 882 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 892 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 912 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 935 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 947 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 969 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 986 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 997 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1023 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1038 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1047 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1057 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1066 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1080 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1088 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1096 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1111 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1125 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1197 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1220 |
| `SType` | `VkComponentSwizzle` | `VkStructureType SType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1242 |
| `SType` | `Win32SurfaceCreateInfoKHR` | `StructureType SType` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 20 |
| `SampleRateShading` | `VkComponentSwizzle` | `Bool32 SampleRateShading` | `YamaEngine/Vulkan/VulkanInterop.cs` | 517 |
| `SampleShadingEnable` | `VkComponentSwizzle` | `Bool32 SampleShadingEnable` | `YamaEngine/Vulkan/VulkanInterop.cs` | 817 |
| `SampledImageColorSampleCounts` | `VkComponentSwizzle` | `uint SampledImageColorSampleCounts` | `YamaEngine/Vulkan/VulkanInterop.cs` | 462 |
| `SampledImageDepthSampleCounts` | `VkComponentSwizzle` | `uint SampledImageDepthSampleCounts` | `YamaEngine/Vulkan/VulkanInterop.cs` | 464 |
| `SampledImageIntegerSampleCounts` | `VkComponentSwizzle` | `uint SampledImageIntegerSampleCounts` | `YamaEngine/Vulkan/VulkanInterop.cs` | 463 |
| `SampledImageStencilSampleCounts` | `VkComponentSwizzle` | `uint SampledImageStencilSampleCounts` | `YamaEngine/Vulkan/VulkanInterop.cs` | 465 |
| `Sampler` | `VkComponentSwizzle` | `VkSampler Sampler` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1015 |
| `SamplerAnisotropy` | `VkComponentSwizzle` | `Bool32 SamplerAnisotropy` | `YamaEngine/Vulkan/VulkanInterop.cs` | 530 |
| `SamplerCache` | `SamplerCache` | `SamplerCache(VulkanDevice device, int maxSamplers = 2048)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 236 |
| `SamplerHeap` | `SamplerCache` | `VulkanDescriptorHeap SamplerHeap` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 242 |
| `SamplerSet` | `VulkanDescriptorManager` | `DescriptorSet SamplerSet` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 429 |
| `Samples` | `VkComponentSwizzle` | `VkSampleCountFlags Samples` | `YamaEngine/Vulkan/VulkanInterop.cs` | 619 |
| `ScissorCount` | `VkComponentSwizzle` | `uint ScissorCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 788 |
| `SetBlendFactor` | `VulkanCommandList` | `new void SetBlendFactor(Vector4 blendFactor)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1607 |
| `SetComputeRoot32BitConstants` | `VulkanCommandList` | `new void SetComputeRoot32BitConstants(int rootParamIndex, int num32BitValues, IntPtr data, int destOffset)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1405 |
| `SetComputeRootConstantBufferView` | `VulkanCommandList` | `override void SetComputeRootConstantBufferView(uint rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1305 |
| `SetComputeRootConstantBufferView` | `VulkanCommandList` | `override void SetComputeRootConstantBufferView(uint rootParameterIndex, ulong gpuAddress)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1311 |
| `SetComputeRootConstantBufferView` | `VulkanCommandList` | `new void SetComputeRootConstantBufferView(int rootParamIndex, ulong gpuVA)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1342 |
| `SetComputeRootDescriptorTable` | `VulkanCommandList` | `override void SetComputeRootDescriptorTable(uint rootParameterIndex, RHIDescriptorHandle handle)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1293 |
| `SetComputeRootDescriptorTable` | `VulkanCommandList` | `override void SetComputeRootDescriptorTable(int rootParamIndex, RHIDescriptorHandle handle)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1298 |
| `SetComputeRootShaderResourceView` | `VulkanCommandList` | `override void SetComputeRootShaderResourceView(uint rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1317 |
| `SetComputeRootShaderResourceView` | `VulkanCommandList` | `override void SetComputeRootShaderResourceView(uint rootParameterIndex, ulong gpuAddress)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1323 |
| `SetComputeRootShaderResourceView` | `VulkanCommandList` | `new void SetComputeRootShaderResourceView(int rootParamIndex, ulong gpuVA)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1347 |
| `SetComputeRootSignature` | `VulkanCommandList` | `override void SetComputeRootSignature(RHIRootSignature rootSig)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1189 |
| `SetComputeRootUnorderedAccessView` | `VulkanCommandList` | `override void SetComputeRootUnorderedAccessView(uint rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1329 |
| `SetComputeRootUnorderedAccessView` | `VulkanCommandList` | `override void SetComputeRootUnorderedAccessView(uint rootParameterIndex, ulong gpuAddress)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1335 |
| `SetComputeRootUnorderedAccessView` | `VulkanCommandList` | `new void SetComputeRootUnorderedAccessView(int rootParamIndex, ulong gpuVA)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1352 |
| `SetEvent` | `Win32Interop` | `static extern bool SetEvent(IntPtr hEvent)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 23 |
| `SetEventOnCompletion` | `VulkanFence` | `override bool SetEventOnCompletion(ulong value, IntPtr waitEvent)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 52 |
| `SetGraphicsRoot32BitConstants` | `VulkanCommandList` | `new void SetGraphicsRoot32BitConstants(int rootParamIndex, int num32BitValues, IntPtr data, int destOffset)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1368 |
| `SetGraphicsRootConstantBufferView` | `VulkanCommandList` | `override void SetGraphicsRootConstantBufferView(uint rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1240 |
| `SetGraphicsRootConstantBufferView` | `VulkanCommandList` | `override void SetGraphicsRootConstantBufferView(uint rootParameterIndex, ulong gpuAddress)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1246 |
| `SetGraphicsRootConstantBufferView` | `VulkanCommandList` | `new void SetGraphicsRootConstantBufferView(int rootParamIndex, ulong gpuVA)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1277 |
| `SetGraphicsRootDescriptorTable` | `VulkanCommandList` | `override void SetGraphicsRootDescriptorTable(uint rootParameterIndex, RHIDescriptorHandle handle)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1227 |
| `SetGraphicsRootDescriptorTable` | `VulkanCommandList` | `override void SetGraphicsRootDescriptorTable(int rootParamIndex, RHIDescriptorHandle handle)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1232 |
| `SetGraphicsRootShaderResourceView` | `VulkanCommandList` | `override void SetGraphicsRootShaderResourceView(uint rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1252 |
| `SetGraphicsRootShaderResourceView` | `VulkanCommandList` | `override void SetGraphicsRootShaderResourceView(uint rootParameterIndex, ulong gpuAddress)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1258 |
| `SetGraphicsRootShaderResourceView` | `VulkanCommandList` | `new void SetGraphicsRootShaderResourceView(int rootParamIndex, ulong gpuVA)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1282 |
| `SetGraphicsRootSignature` | `VulkanCommandList` | `override void SetGraphicsRootSignature(RHIRootSignature rootSig)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1180 |
| `SetGraphicsRootUnorderedAccessView` | `VulkanCommandList` | `override void SetGraphicsRootUnorderedAccessView(uint rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1264 |
| `SetGraphicsRootUnorderedAccessView` | `VulkanCommandList` | `override void SetGraphicsRootUnorderedAccessView(uint rootParameterIndex, ulong gpuAddress)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1270 |
| `SetGraphicsRootUnorderedAccessView` | `VulkanCommandList` | `new void SetGraphicsRootUnorderedAccessView(int rootParamIndex, ulong gpuVA)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1287 |
| `SetLayoutCount` | `VkComponentSwizzle` | `uint SetLayoutCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 895 |
| `SetPipelineState` | `VulkanCommandList` | `override void SetPipelineState(RHIPipelineState pso)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1162 |
| `SetPredication` | `VulkanCommandList` | `new void SetPredication(RHIBuffer buffer, ulong alignedBufferOffset, bool opEqual)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1618 |
| `SetScissorRect` | `VulkanCommandList` | `new void SetScissorRect(RHIScissorRect rect)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1122 |
| `SetScissorRects` | `VulkanCommandList` | `new void SetScissorRects(RHIScissorRect[] rects)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1129 |
| `SetStencilRef` | `VulkanCommandList` | `new void SetStencilRef(uint refValue)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1601 |
| `SetViewport` | `VulkanCommandList` | `new void SetViewport(RHIViewport viewport)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1109 |
| `SetViewports` | `VulkanCommandList` | `new void SetViewports(RHIViewport[] viewports)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1116 |
| `ShaderClipDistance` | `VkComponentSwizzle` | `Bool32 ShaderClipDistance` | `YamaEngine/Vulkan/VulkanInterop.cs` | 548 |
| `ShaderCullDistance` | `VkComponentSwizzle` | `Bool32 ShaderCullDistance` | `YamaEngine/Vulkan/VulkanInterop.cs` | 549 |
| `ShaderFloat64` | `VkComponentSwizzle` | `Bool32 ShaderFloat64` | `YamaEngine/Vulkan/VulkanInterop.cs` | 550 |
| `ShaderImageGatherExtended` | `VkComponentSwizzle` | `Bool32 ShaderImageGatherExtended` | `YamaEngine/Vulkan/VulkanInterop.cs` | 539 |
| `ShaderInt16` | `VkComponentSwizzle` | `Bool32 ShaderInt16` | `YamaEngine/Vulkan/VulkanInterop.cs` | 552 |
| `ShaderInt64` | `VkComponentSwizzle` | `Bool32 ShaderInt64` | `YamaEngine/Vulkan/VulkanInterop.cs` | 551 |
| `ShaderResourceMinLod` | `VkComponentSwizzle` | `Bool32 ShaderResourceMinLod` | `YamaEngine/Vulkan/VulkanInterop.cs` | 554 |
| `ShaderResourceResidency` | `VkComponentSwizzle` | `Bool32 ShaderResourceResidency` | `YamaEngine/Vulkan/VulkanInterop.cs` | 553 |
| `ShaderSampledImageArrayDynamicIndexing` | `VkComponentSwizzle` | `Bool32 ShaderSampledImageArrayDynamicIndexing` | `YamaEngine/Vulkan/VulkanInterop.cs` | 545 |
| `ShaderStorageBufferArrayDynamicIndexing` | `VkComponentSwizzle` | `Bool32 ShaderStorageBufferArrayDynamicIndexing` | `YamaEngine/Vulkan/VulkanInterop.cs` | 546 |
| `ShaderStorageImageArrayDynamicIndexing` | `VkComponentSwizzle` | `Bool32 ShaderStorageImageArrayDynamicIndexing` | `YamaEngine/Vulkan/VulkanInterop.cs` | 547 |
| `ShaderStorageImageExtendedFormats` | `VkComponentSwizzle` | `Bool32 ShaderStorageImageExtendedFormats` | `YamaEngine/Vulkan/VulkanInterop.cs` | 540 |
| `ShaderStorageImageMultisample` | `VkComponentSwizzle` | `Bool32 ShaderStorageImageMultisample` | `YamaEngine/Vulkan/VulkanInterop.cs` | 541 |
| `ShaderStorageImageReadWithoutFormat` | `VkComponentSwizzle` | `Bool32 ShaderStorageImageReadWithoutFormat` | `YamaEngine/Vulkan/VulkanInterop.cs` | 542 |
| `ShaderStorageImageWriteWithoutFormat` | `VkComponentSwizzle` | `Bool32 ShaderStorageImageWriteWithoutFormat` | `YamaEngine/Vulkan/VulkanInterop.cs` | 543 |
| `ShaderTessellationAndGeometryPointSize` | `VkComponentSwizzle` | `Bool32 ShaderTessellationAndGeometryPointSize` | `YamaEngine/Vulkan/VulkanInterop.cs` | 538 |
| `ShaderUniformBufferArrayDynamicIndexing` | `VkComponentSwizzle` | `Bool32 ShaderUniformBufferArrayDynamicIndexing` | `YamaEngine/Vulkan/VulkanInterop.cs` | 544 |
| `SharedSystemMemory` | `VulkanDevice` | `override ulong SharedSystemMemory` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1151 |
| `SharingMode` | `VkComponentSwizzle` | `VkSharingMode SharingMode` | `YamaEngine/Vulkan/VulkanInterop.cs` | 601 |
| `SharingMode` | `VkComponentSwizzle` | `VkSharingMode SharingMode` | `YamaEngine/Vulkan/VulkanInterop.cs` | 622 |
| `Signal` | `VkSemaphore` | `void Signal(ulong value)` | `YamaEngine/Vulkan/VulkanResources.cs` | 1058 |
| `Signal` | `VulkanCommandQueue` | `override void Signal(RHIFence fence, ulong value)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 285 |
| `Signal` | `VulkanFence` | `override void Signal(ulong value)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 47 |
| `SignalSemaphoreCount` | `VkComponentSwizzle` | `uint SignalSemaphoreCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1073 |
| `Size` | `MemoryBlock` | `ulong Size` | `YamaEngine/Vulkan/VulkanResources.cs` | 590 |
| `Size` | `MemoryBlock` | `ulong Size` | `YamaEngine/Vulkan/VulkanResources.cs` | 737 |
| `Size` | `VkAllocation` | `ulong Size` | `YamaEngine/Vulkan/VulkanResources.cs` | 413 |
| `Size` | `VkComponentSwizzle` | `ulong Size` | `YamaEngine/Vulkan/VulkanInterop.cs` | 504 |
| `Size` | `VkComponentSwizzle` | `ulong Size` | `YamaEngine/Vulkan/VulkanInterop.cs` | 571 |
| `Size` | `VkComponentSwizzle` | `ulong Size` | `YamaEngine/Vulkan/VulkanInterop.cs` | 592 |
| `Size` | `VkComponentSwizzle` | `ulong Size` | `YamaEngine/Vulkan/VulkanInterop.cs` | 604 |
| `Size` | `VkComponentSwizzle` | `ulong Size` | `YamaEngine/Vulkan/VulkanInterop.cs` | 677 |
| `Size` | `VkComponentSwizzle` | `uint Size` | `YamaEngine/Vulkan/VulkanInterop.cs` | 906 |
| `Size` | `VkComponentSwizzle` | `ulong Size` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1119 |
| `Size` | `VkComponentSwizzle` | `ulong Size` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1147 |
| `Size` | `VkComponentSwizzle` | `uint Size` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1254 |
| `SparseAddressSpaceSize` | `VkComponentSwizzle` | `ulong SparseAddressSpaceSize` | `YamaEngine/Vulkan/VulkanInterop.cs` | 389 |
| `SparseBinding` | `VkComponentSwizzle` | `Bool32 SparseBinding` | `YamaEngine/Vulkan/VulkanInterop.cs` | 555 |
| `SparseResidency16Samples` | `VkComponentSwizzle` | `Bool32 SparseResidency16Samples` | `YamaEngine/Vulkan/VulkanInterop.cs` | 562 |
| `SparseResidency2Samples` | `VkComponentSwizzle` | `Bool32 SparseResidency2Samples` | `YamaEngine/Vulkan/VulkanInterop.cs` | 559 |
| `SparseResidency4Samples` | `VkComponentSwizzle` | `Bool32 SparseResidency4Samples` | `YamaEngine/Vulkan/VulkanInterop.cs` | 560 |
| `SparseResidency8Samples` | `VkComponentSwizzle` | `Bool32 SparseResidency8Samples` | `YamaEngine/Vulkan/VulkanInterop.cs` | 561 |
| `SparseResidencyAliased` | `VkComponentSwizzle` | `Bool32 SparseResidencyAliased` | `YamaEngine/Vulkan/VulkanInterop.cs` | 563 |
| `SparseResidencyBuffer` | `VkComponentSwizzle` | `Bool32 SparseResidencyBuffer` | `YamaEngine/Vulkan/VulkanInterop.cs` | 556 |
| `SparseResidencyImage2D` | `VkComponentSwizzle` | `Bool32 SparseResidencyImage2D` | `YamaEngine/Vulkan/VulkanInterop.cs` | 557 |
| `SparseResidencyImage3D` | `VkComponentSwizzle` | `Bool32 SparseResidencyImage3D` | `YamaEngine/Vulkan/VulkanInterop.cs` | 558 |
| `SrcAccessMask` | `VkComponentSwizzle` | `VkAccessFlags SrcAccessMask` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1098 |
| `SrcAccessMask` | `VkComponentSwizzle` | `VkAccessFlags SrcAccessMask` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1113 |
| `SrcAccessMask` | `VkComponentSwizzle` | `VkAccessFlags SrcAccessMask` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1127 |
| `SrcAlphaBlendFactor` | `VkComponentSwizzle` | `VkBlendFactor SrcAlphaBlendFactor` | `YamaEngine/Vulkan/VulkanInterop.cs` | 860 |
| `SrcColorBlendFactor` | `VkComponentSwizzle` | `VkBlendFactor SrcColorBlendFactor` | `YamaEngine/Vulkan/VulkanInterop.cs` | 857 |
| `SrcOffset` | `VkComponentSwizzle` | `ulong SrcOffset` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1145 |
| `SrcQueueFamilyIndex` | `VkComponentSwizzle` | `uint SrcQueueFamilyIndex` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1102 |
| `SrcQueueFamilyIndex` | `VkComponentSwizzle` | `uint SrcQueueFamilyIndex` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1115 |
| `Stage` | `VkComponentSwizzle` | `VkShaderStageFlags Stage` | `YamaEngine/Vulkan/VulkanInterop.cs` | 735 |
| `Stage` | `VkComponentSwizzle` | `VkPipelineShaderStageCreateInfo Stage` | `YamaEngine/Vulkan/VulkanInterop.cs` | 938 |
| `StageCount` | `VkComponentSwizzle` | `uint StageCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 915 |
| `StageFlags` | `VkComponentSwizzle` | `VkShaderStageFlags StageFlags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 904 |
| `StageFlags` | `VkComponentSwizzle` | `VkShaderStageFlags StageFlags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 962 |
| `StandardSampleLocations` | `VkComponentSwizzle` | `Bool32 StandardSampleLocations` | `YamaEngine/Vulkan/VulkanInterop.cs` | 479 |
| `Stencil` | `VkComponentSwizzle` | `uint Stencil` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1162 |
| `StencilAttachmentFormat` | `VkComponentSwizzle` | `VkFormat StencilAttachmentFormat` | `YamaEngine/Vulkan/VulkanInterop.cs` | 953 |
| `StencilTestEnable` | `VkComponentSwizzle` | `Bool32 StencilTestEnable` | `YamaEngine/Vulkan/VulkanInterop.cs` | 846 |
| `StorageImageSampleCounts` | `VkComponentSwizzle` | `uint StorageImageSampleCounts` | `YamaEngine/Vulkan/VulkanInterop.cs` | 466 |
| `StrictLines` | `VkComponentSwizzle` | `Bool32 StrictLines` | `YamaEngine/Vulkan/VulkanInterop.cs` | 478 |
| `Stride` | `VkComponentSwizzle` | `uint Stride` | `YamaEngine/Vulkan/VulkanInterop.cs` | 745 |
| `StringToUtf8` | `VkHelper` | `static byte[] StringToUtf8(string s)` | `YamaEngine/Vulkan/VulkanResources.cs` | 371 |
| `SubPixelInterpolationOffsetBits` | `VkComponentSwizzle` | `uint SubPixelInterpolationOffsetBits` | `YamaEngine/Vulkan/VulkanInterop.cs` | 453 |
| `SubPixelPrecisionBits` | `VkComponentSwizzle` | `uint SubPixelPrecisionBits` | `YamaEngine/Vulkan/VulkanInterop.cs` | 432 |
| `SubTexelPrecisionBits` | `VkComponentSwizzle` | `uint SubTexelPrecisionBits` | `YamaEngine/Vulkan/VulkanInterop.cs` | 433 |
| `Subpass` | `VkComponentSwizzle` | `uint Subpass` | `YamaEngine/Vulkan/VulkanInterop.cs` | 927 |
| `SubresourceRange` | `VkComponentSwizzle` | `VkImageSubresourceRange SubresourceRange` | `YamaEngine/Vulkan/VulkanInterop.cs` | 693 |
| `SubresourceRange` | `VkComponentSwizzle` | `VkImageSubresourceRange SubresourceRange` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1105 |
| `SupportedCompositeAlpha` | `VkComponentSwizzle` | `uint SupportedCompositeAlpha` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1183 |
| `SupportedTransforms` | `VkComponentSwizzle` | `uint SupportedTransforms` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1181 |
| `SupportedUsageFlags` | `VkComponentSwizzle` | `uint SupportedUsageFlags` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1184 |
| `SupportsMeshShaders` | `VulkanDevice` | `override bool SupportsMeshShaders` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1170 |
| `SupportsRayTracing` | `VulkanDevice` | `override bool SupportsRayTracing` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1173 |
| `SupportsSamplerFeedback` | `VulkanDevice` | `override bool SupportsSamplerFeedback` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1179 |
| `SupportsVariableRateShading` | `VulkanDevice` | `override bool SupportsVariableRateShading` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1176 |
| `Surface` | `VkComponentSwizzle` | `VkSurfaceKHR Surface` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1200 |
| `SwapchainApi` | `SwapchainApi` | `SwapchainApi(VulkanDevice device)` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 46 |
| `SwapchainCount` | `VkComponentSwizzle` | `uint SwapchainCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1224 |
| `TessellationShader` | `VkComponentSwizzle` | `Bool32 TessellationShader` | `YamaEngine/Vulkan/VulkanInterop.cs` | 516 |
| `TextureCompressionASTC_LDR` | `VkComponentSwizzle` | `Bool32 TextureCompressionASTC_LDR` | `YamaEngine/Vulkan/VulkanInterop.cs` | 532 |
| `TextureCompressionBC` | `VkComponentSwizzle` | `Bool32 TextureCompressionBC` | `YamaEngine/Vulkan/VulkanInterop.cs` | 533 |
| `TextureCompressionETC2` | `VkComponentSwizzle` | `Bool32 TextureCompressionETC2` | `YamaEngine/Vulkan/VulkanInterop.cs` | 531 |
| `TextureDesc` | `VulkanBuffer` | `override RHITextureDesc? TextureDesc` | `YamaEngine/Vulkan/VulkanResources.cs` | 812 |
| `TextureDesc` | `VulkanTexture` | `override RHITextureDesc? TextureDesc` | `YamaEngine/Vulkan/VulkanResources.cs` | 989 |
| `Tiling` | `VkComponentSwizzle` | `VkImageTiling Tiling` | `YamaEngine/Vulkan/VulkanInterop.cs` | 620 |
| `TimestampComputeAndGraphics` | `VkComponentSwizzle` | `Bool32 TimestampComputeAndGraphics` | `YamaEngine/Vulkan/VulkanInterop.cs` | 468 |
| `TimestampPeriod` | `VkComponentSwizzle` | `float TimestampPeriod` | `YamaEngine/Vulkan/VulkanInterop.cs` | 469 |
| `TimestampValidBits` | `VkComponentSwizzle` | `uint TimestampValidBits` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1235 |
| `ToVkAddressMode` | `VkFormatMapper` | `static SamplerAddressMode ToVkAddressMode(RHITextureAddressMode m)` | `YamaEngine/Vulkan/VulkanResources.cs` | 285 |
| `ToVkBlendFactor` | `VkFormatMapper` | `static BlendFactor ToVkBlendFactor(RHIBlend b)` | `YamaEngine/Vulkan/VulkanResources.cs` | 145 |
| `ToVkBlendOp` | `VkFormatMapper` | `static BlendOp ToVkBlendOp(RHIBlendOp op)` | `YamaEngine/Vulkan/VulkanResources.cs` | 170 |
| `ToVkCompareOp` | `VkFormatMapper` | `static CompareOp ToVkCompareOp(RHIComparison c)` | `YamaEngine/Vulkan/VulkanResources.cs` | 183 |
| `ToVkCullMode` | `VkFormatMapper` | `static CullModeFlags ToVkCullMode(RHICullMode c)` | `YamaEngine/Vulkan/VulkanResources.cs` | 215 |
| `ToVkDescriptorType` | `VkFormatMapper` | `static DescriptorType ToVkDescriptorType(RHIRootParameterType t)` | `YamaEngine/Vulkan/VulkanResources.cs` | 298 |
| `ToVkFormat` | `VkFormatMapper` | `static Format ToVkFormat(RHIFormat fmt)` | `YamaEngine/Vulkan/VulkanResources.cs` | 19 |
| `ToVkPolygonMode` | `VkFormatMapper` | `static PolygonMode ToVkPolygonMode(RHIFillMode f)` | `YamaEngine/Vulkan/VulkanResources.cs` | 226 |
| `ToVkSampleCount` | `VkFormatMapper` | `static SampleCountFlags ToVkSampleCount(int sampleCount)` | `YamaEngine/Vulkan/VulkanResources.cs` | 343 |
| `ToVkShaderStage` | `VkFormatMapper` | `static ShaderStageFlags ToVkShaderStage(RHIShaderStage s)` | `YamaEngine/Vulkan/VulkanResources.cs` | 251 |
| `ToVkShaderVisibility` | `VkFormatMapper` | `static ShaderStageFlags ToVkShaderVisibility(RHIShaderVisibility v)` | `YamaEngine/Vulkan/VulkanResources.cs` | 269 |
| `ToVkStencilOp` | `VkFormatMapper` | `static StencilOp ToVkStencilOp(RHIStencilOp op)` | `YamaEngine/Vulkan/VulkanResources.cs` | 199 |
| `ToVkTopology` | `VkFormatMapper` | `static PrimitiveTopology ToVkTopology(RHIPrimitiveTopology t)` | `YamaEngine/Vulkan/VulkanResources.cs` | 236 |
| `Topology` | `VkComponentSwizzle` | `VkPrimitiveTopology Topology` | `YamaEngine/Vulkan/VulkanInterop.cs` | 776 |
| `TransitionToPresentLayout` | `VulkanSwapChain` | `void TransitionToPresentLayout(VulkanCommandList cmdList)` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 506 |
| `TryAllocate` | `MemoryBlock` | `bool TryAllocate(MemoryRequirements reqs, out VkAllocation alloc)` | `YamaEngine/Vulkan/VulkanResources.cs` | 626 |
| `Type` | `VkComponentSwizzle` | `VkDescriptorType Type` | `YamaEngine/Vulkan/VulkanInterop.cs` | 979 |
| `TypeShift` | `VkDescriptorHandleEncoder` | `const ulong TypeShift = 60` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 23 |
| `UAVBarrier` | `VulkanCommandList` | `override void UAVBarrier(RHIResource? resource)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 505 |
| `Unmap` | `VkMemoryAllocator` | `void Unmap(VkAllocation alloc)` | `YamaEngine/Vulkan/VulkanResources.cs` | 560 |
| `UnmapMemory` | `VkApi` | `void UnmapMemory(ulong memory)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1565 |
| `UnnormalizedCoordinates` | `VkComponentSwizzle` | `Bool32 UnnormalizedCoordinates` | `YamaEngine/Vulkan/VulkanInterop.cs` | 716 |
| `UpdateDescriptorSets` | `VkApi` | `void UpdateDescriptorSets(uint writeCount, VkWriteDescriptorSet* pWrites, uint copyCount, void* pCopies)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1603 |
| `UploadToTexture` | `VulkanDevice` | `override void UploadToTexture(RHITexture dest, ReadOnlySpan<byte> data,` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1329 |
| `Usage` | `VkComponentSwizzle` | `VkBufferUsageFlags Usage` | `YamaEngine/Vulkan/VulkanInterop.cs` | 600 |
| `Usage` | `VkComponentSwizzle` | `VkImageUsageFlags Usage` | `YamaEngine/Vulkan/VulkanInterop.cs` | 621 |
| `VariableMultisampleRate` | `VkComponentSwizzle` | `Bool32 VariableMultisampleRate` | `YamaEngine/Vulkan/VulkanInterop.cs` | 564 |
| `VendorID` | `VkComponentSwizzle` | `uint VendorID` | `YamaEngine/Vulkan/VulkanInterop.cs` | 367 |
| `VertexAttributeDescriptionCount` | `VkComponentSwizzle` | `uint VertexAttributeDescriptionCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 766 |
| `VertexBindingDescriptionCount` | `VkComponentSwizzle` | `uint VertexBindingDescriptionCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 764 |
| `VertexPipelineStoresAndAtomics` | `VkComponentSwizzle` | `Bool32 VertexPipelineStoresAndAtomics` | `YamaEngine/Vulkan/VulkanInterop.cs` | 536 |
| `ViewMask` | `VkComponentSwizzle` | `uint ViewMask` | `YamaEngine/Vulkan/VulkanInterop.cs` | 949 |
| `ViewType` | `VkComponentSwizzle` | `VkImageViewType ViewType` | `YamaEngine/Vulkan/VulkanInterop.cs` | 690 |
| `ViewportCount` | `VkComponentSwizzle` | `uint ViewportCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 786 |
| `ViewportSubPixelBits` | `VkComponentSwizzle` | `uint ViewportSubPixelBits` | `YamaEngine/Vulkan/VulkanInterop.cs` | 442 |
| `VkApi` | `VkApi` | `VkApi(ulong instance, ulong device)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1519 |
| `VkCommandPoolManager` | `VkCommandPoolManager` | `VkCommandPoolManager(VulkanDevice device, uint queueFamilyIndex)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 103 |
| `VkMemoryAllocator` | `VkMemoryAllocator` | `VkMemoryAllocator(Vk vk, Device device, PhysicalDevice physicalDevice)` | `YamaEngine/Vulkan/VulkanResources.cs` | 431 |
| `VkSemaphore` | `VkSemaphore` | `VkSemaphore(VulkanDevice device, ulong initialValue = 0)` | `YamaEngine/Vulkan/VulkanResources.cs` | 1030 |
| `VulkanBuffer` | `VulkanBuffer` | `VulkanBuffer(VulkanDevice device, RHIBufferDesc desc)` | `YamaEngine/Vulkan/VulkanResources.cs` | 756 |
| `VulkanCommandList` | `VulkanCommandList` | `VulkanCommandList(VulkanDevice device, RHIQueueType type, string name)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 398 |
| `VulkanCommandQueue` | `VulkanCommandQueue` | `VulkanCommandQueue(VulkanDevice device, RHIQueueType type, uint queueFamilyIndex, Queue queue)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 193 |
| `VulkanDescriptorHeap` | `VulkanDescriptorHeap` | `VulkanDescriptorHeap(VulkanDevice device, RHIDescriptorHeapType type, int capacity, bool shaderVisible)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 87 |
| `VulkanDescriptorManager` | `VulkanDescriptorManager` | `VulkanDescriptorManager(VulkanDevice device, int maxResources = 1000000, int maxSamplers = 2048)` | `YamaEngine/Vulkan/VulkanDescriptors.cs` | 417 |
| `VulkanDevice` | `VulkanDevice` | `VulkanDevice(bool enableDebug, bool enableGpuBasedValidation)` | `YamaEngine/Vulkan/VulkanDevice.cs` | 395 |
| `VulkanDevice` | `VulkanDevice` | `VulkanDevice(bool enableDebug)` | `YamaEngine/Vulkan/VulkanDevice.cs` | 404 |
| `VulkanFence` | `VulkanFence` | `VulkanFence(VulkanDevice device, ulong initialValue)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 39 |
| `VulkanPipelineState` | `VulkanPipelineState` | `VulkanPipelineState(VulkanDevice device, RHIGraphicsPipelineDesc desc, VulkanRootSignature rootSig)` | `YamaEngine/Vulkan/VulkanPipeline.cs` | 122 |
| `VulkanPipelineState` | `VulkanPipelineState` | `VulkanPipelineState(VulkanDevice device, RHIComputePipelineDesc desc, VulkanRootSignature rootSig)` | `YamaEngine/Vulkan/VulkanPipeline.cs` | 133 |
| `VulkanPipelineState` | `VulkanPipelineState` | `VulkanPipelineState(VulkanDevice device, RHIMeshPipelineDesc desc, VulkanRootSignature rootSig)` | `YamaEngine/Vulkan/VulkanPipeline.cs` | 144 |
| `VulkanRootSignature` | `VulkanRootSignature` | `VulkanRootSignature(VulkanDevice device, RHIRootSignatureDesc desc)` | `YamaEngine/Vulkan/VulkanPipeline.cs` | 28 |
| `VulkanShaderCompiler` | `VulkanShaderCompiler` | `VulkanShaderCompiler()` | `YamaEngine/Vulkan/VulkanDevice.cs` | 165 |
| `VulkanSwapChain` | `VulkanSwapChain` | `VulkanSwapChain(VulkanDevice device, IntPtr hwnd, RHISwapChainDesc desc)` | `YamaEngine/Vulkan/VulkanSwapchain.cs` | 160 |
| `VulkanTexture` | `VulkanTexture` | `VulkanTexture(VulkanDevice device, RHITextureDesc desc)` | `YamaEngine/Vulkan/VulkanResources.cs` | 853 |
| `Wait` | `VkSemaphore` | `void Wait(ulong value, ulong timeoutNs = ulong.MaxValue)` | `YamaEngine/Vulkan/VulkanResources.cs` | 1070 |
| `Wait` | `VulkanCommandQueue` | `override void Wait(RHIFence fence, ulong value)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 340 |
| `Wait` | `VulkanFence` | `override void Wait(ulong value, uint timeoutMs = uint.MaxValue)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 76 |
| `WaitForFences` | `VkApi` | `VkResult WaitForFences(uint count, ulong* pFences, Bool32 waitAll, ulong timeout)` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1631 |
| `WaitIdle` | `VulkanDevice` | `void WaitIdle()` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1680 |
| `WaitSemaphoreCount` | `VkComponentSwizzle` | `uint WaitSemaphoreCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1068 |
| `WaitSemaphoreCount` | `VkComponentSwizzle` | `uint WaitSemaphoreCount` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1222 |
| `WideLines` | `VkComponentSwizzle` | `Bool32 WideLines` | `YamaEngine/Vulkan/VulkanInterop.cs` | 526 |
| `WriteMask` | `VkComponentSwizzle` | `uint WriteMask` | `YamaEngine/Vulkan/VulkanInterop.cs` | 832 |
| `destOffset` | `VulkanDevice` | `override void UploadToBuffer<T>(RHIBuffer dest, ReadOnlySpan<T> data, ulong destOffset = 0)` | `YamaEngine/Vulkan/VulkanDevice.cs` | 1285 |
| `destOffsetIn32BitValues` | `VulkanCommandList` | `override unsafe void SetGraphicsRoot32BitConstants<T>(uint rootParameterIndex, uint num32BitValues, in T data, uint destOffsetIn32BitValues)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1358 |
| `destOffsetIn32BitValues` | `VulkanCommandList` | `override unsafe void SetComputeRoot32BitConstants<T>(uint rootParameterIndex, uint num32BitValues, in T data, uint destOffsetIn32BitValues)` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 1395 |
| `pBufferInfo` | `VkComponentSwizzle` | `VkDescriptorBufferInfo* pBufferInfo` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1031 |
| `pData` | `VkComponentSwizzle` | `IntPtr pData` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1263 |
| `pMapEntries` | `VkComponentSwizzle` | `VkSpecializationMapEntry* pMapEntries` | `YamaEngine/Vulkan/VulkanInterop.cs` | 1261 |
| `pPoolSizes` | `VkComponentSwizzle` | `VkDescriptorPoolSize* pPoolSizes` | `YamaEngine/Vulkan/VulkanInterop.cs` | 991 |
| `pPushConstantRanges` | `VkComponentSwizzle` | `VkPushConstantRange* pPushConstantRanges` | `YamaEngine/Vulkan/VulkanInterop.cs` | 898 |
| `static` | `VkFormatMapper` | `static (ImageLayout, AccessFlags, PipelineStageFlags) ResourceStateToVk(RHIResourceState state)` | `YamaEngine/Vulkan/VulkanResources.cs` | 319 |
| `struct` | `VulkanCommandList` | `override void UpdateSubresources<T>(RHIResource dst, int subresource, T[] data) where T : struct` | `YamaEngine/Vulkan/VulkanCommandList.cs` | 769 |
