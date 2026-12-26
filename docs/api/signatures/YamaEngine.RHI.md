# 签名倒排索引 · `YamaEngine.RHI`

> 1639 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 1639 |
| 不同成员名 | 965 |
| 涉及类型 | 163 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `0xFFFFFFFF` | `RHIResourceBarrier` | `uint Subresource; // 0xFFFFFFFF = all` | `YamaEngine/RHI/RHICore.cs` | 926 |
| `1` | `RHIBarrier` | `int Subresource; // -1 = all` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 925 |
| `A` | `ClearColorValue` | `float R, G, B, A` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 569 |
| `API` | `RHIDeviceDescriptor` | `YamaEngine.Core.GraphicsAPI API` | `YamaEngine/RHI/RHIDevice.cs` | 751 |
| `AS` | `RHIMeshPipelineDesc` | `RHIShaderBytecode? MS, PS, AS` | `YamaEngine/RHI/RHICore.cs` | 906 |
| `Acquire` | `CopyCommandListPool` | `CopyCommandList Acquire()` | `YamaEngine/RHI/RHICopyEngine.cs` | 1014 |
| `Acquire` | `RHIResourcePool` | `TResource Acquire(TKey key)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 487 |
| `ActiveResources` | `ResourceTrackerStats` | `int ActiveResources` | `YamaEngine/RHI/RHIResourceTracker.cs` | 76 |
| `AdapterName` | `RHIDevice` | `abstract string AdapterName` | `YamaEngine/RHI/RHIDevice.cs` | 438 |
| `Add` | `RenderPassSequence` | `RenderPassSequence Add(RHIRenderPassDesc desc, string name = null,` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 913 |
| `AddBlendState` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder AddBlendState(uint index, RHIRenderTargetBlend blend)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 517 |
| `AddColorAttachment` | `RHIRenderPassBuilder` | `RHIRenderPassBuilder AddColorAttachment(` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 141 |
| `AddColorAttachmentWithResolve` | `RHIRenderPassBuilder` | `RHIRenderPassBuilder AddColorAttachmentWithResolve(` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 169 |
| `AddEdge` | `PassDependencyGraph` | `void AddEdge(int from, int to)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 1017 |
| `AddRef` | `RHIResourceTracker` | `void AddRef(ulong id)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 207 |
| `AdditiveBlend` | `RHIBlendDesc` | `static RHIBlendDesc AdditiveBlend` | `YamaEngine/RHI/RHICore.cs` | 274 |
| `AddressU` | `RHISamplerDesc` | `RHITextureAddressMode AddressU` | `YamaEngine/RHI/RHICore.cs` | 475 |
| `AddressV` | `RHISamplerDesc` | `RHITextureAddressMode AddressV` | `YamaEngine/RHI/RHICore.cs` | 476 |
| `AddressW` | `RHISamplerDesc` | `RHITextureAddressMode AddressW` | `YamaEngine/RHI/RHICore.cs` | 477 |
| `AliasingBarrier` | `RHIBarrierTracker` | `void AliasingBarrier(RHIResource before, RHIResource after)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 515 |
| `AliasingBarriers` | `BarrierStats` | `int AliasingBarriers` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 945 |
| `AlignUp` | `RHICopyEngine` | `static ulong AlignUp(ulong value, ulong alignment)` | `YamaEngine/RHI/RHICopyEngine.cs` | 651 |
| `AlignUp` | `RHICopyEngine` | `static int AlignUp(int value, int alignment)` | `YamaEngine/RHI/RHICopyEngine.cs` | 658 |
| `AlignUp` | `RHICopyEngineUtil` | `static ulong AlignUp(ulong value, ulong alignment)` | `YamaEngine/RHI/RHICopyEngine.cs` | 1237 |
| `AlignUp` | `RHICopyEngineUtil` | `static int AlignUp(int value, int alignment)` | `YamaEngine/RHI/RHICopyEngine.cs` | 1243 |
| `AlignedByteOffset` | `RHIInputElement` | `int AlignedByteOffset` | `YamaEngine/RHI/RHICore.cs` | 767 |
| `AlignedByteOffset` | `RHIInputLayoutDesc` | `int AlignedByteOffset` | `YamaEngine/RHI/RHIMissingTypes.cs` | 356 |
| `AllSubresources` | `RHIBarrierTracker` | `const int AllSubresources = -1` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 346 |
| `AllocBuffer` | `ReadbackType` | `RHIResource AllocBuffer` | `YamaEngine/RHI/RHIReadbackManager.cs` | 639 |
| `AllocOffset` | `ReadbackType` | `ulong AllocOffset` | `YamaEngine/RHI/RHIReadbackManager.cs` | 640 |
| `Allocate` | `DescriptorHeap` | `RHIDescriptorHandle Allocate()` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 139 |
| `Allocate` | `RHIDescriptorAllocator` | `RHIDescriptorHandle Allocate(RHIDescriptorType type)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 219 |
| `Allocate` | `RHIDescriptorHeap` | `abstract RHIDescriptorHandle Allocate()` | `YamaEngine/RHI/RHIDevice.cs` | 60 |
| `Allocate` | `RHIFrameDescriptorAllocator` | `RHIDescriptorHandle Allocate(RHIDescriptorType type)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 427 |
| `Allocate` | `ReadbackFrameBuffer` | `ReadbackAllocation Allocate(ulong size, ulong alignment = 256)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 686 |
| `Allocate` | `UploadRingBuffer` | `UploadAllocation Allocate(ulong size, ulong alignment = 256)` | `YamaEngine/RHI/RHICopyEngine.cs` | 830 |
| `AllocateRange` | `DescriptorHeap` | `RHIDescriptorTable AllocateRange(uint count)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 156 |
| `AllocateRange` | `RHIDescriptorAllocator` | `RHIDescriptorTable AllocateRange(RHIDescriptorType type, uint count)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 237 |
| `AllocateRange` | `RHIFrameDescriptorAllocator` | `RHIDescriptorTable AllocateRange(RHIDescriptorType type, uint count)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 430 |
| `AllocatedBytes` | `RHIResource` | `abstract ulong AllocatedBytes` | `YamaEngine/RHI/RHIDevice.cs` | 18 |
| `AllocatedCount` | `RHIDescriptorHeap` | `virtual int AllocatedCount` | `YamaEngine/RHI/RHIDevice.cs` | 55 |
| `AllocationCount` | `ReadbackFrameBuffer` | `int AllocationCount` | `YamaEngine/RHI/RHIReadbackManager.cs` | 666 |
| `AllocationCount` | `UploadRingBuffer` | `int AllocationCount` | `YamaEngine/RHI/RHICopyEngine.cs` | 805 |
| `Allocator` | `RHIDescriptorAllocatorVersion` | `const string Description = "YamaEngine RHI Descriptor Allocator (backend-agnostic)"` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 453 |
| `AllowInputAssembler` | `RHIRootSignatureDesc` | `bool AllowInputAssembler` | `YamaEngine/RHI/RHICore.cs` | 1030 |
| `AllowResourceOverride` | `RHIRootSignatureDesc` | `bool AllowResourceOverride` | `YamaEngine/RHI/RHICore.cs` | 1031 |
| `AlphaBlend` | `RHIBlendDesc` | `static RHIBlendDesc AlphaBlend` | `YamaEngine/RHI/RHICore.cs` | 291 |
| `AlphaTestEnable` | `RHIGraphicPipeDescriptor` | `bool AlphaTestEnable` | `YamaEngine/RHI/RHIMissingTypes.cs` | 429 |
| `AlphaToCoverageEnable` | `RHIBlendDesc` | `bool AlphaToCoverageEnable` | `YamaEngine/RHI/RHICore.cs` | 263 |
| `AlphaToCoverageEnable` | `RHIBlendStateDesc` | `bool AlphaToCoverageEnable` | `YamaEngine/RHI/RHIMissingTypes.cs` | 381 |
| `AlphaToCoverageEnable` | `RHIGraphicsPipelineDesc` | `bool AlphaToCoverageEnable` | `YamaEngine/RHI/RHICore.cs` | 875 |
| `AlphaToCoverageEnable` | `RHIPipelineStateDesc` | `bool AlphaToCoverageEnable = false` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 94 |
| `AmplificationShader` | `RHIGraphicsPipelineDesc` | `RHIShader? AmplificationShader` | `YamaEngine/RHI/RHICore.cs` | 827 |
| `AmplificationShader` | `RHIPipelineStateDesc` | `RHIShader? AmplificationShader` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 73 |
| `Analyze` | `BarrierOptimizationAnalyzer` | `void Analyze()` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1422 |
| `AnalyzeDependencies` | `RenderPassSequence` | `PassDependencyGraph AnalyzeDependencies()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 956 |
| `AnisotropicWrap` | `RHISamplerDesc` | `static RHISamplerDesc AnisotropicWrap` | `YamaEngine/RHI/RHICore.cs` | 519 |
| `AntialiasedLineEnable` | `RHIGraphicsPipelineDesc` | `bool AntialiasedLineEnable` | `YamaEngine/RHI/RHICore.cs` | 889 |
| `AntialiasedLineEnable` | `RHIPipelineStateDesc` | `bool AntialiasedLineEnable = false` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 90 |
| `AntialiasedLineEnable` | `RHIRasterizerDesc` | `bool AntialiasedLineEnable` | `YamaEngine/RHI/RHICore.cs` | 438 |
| `AntialiasedLineEnable` | `RHIRasterizerState` | `bool AntialiasedLineEnable` | `YamaEngine/RHI/RHIMissingTypes.cs` | 297 |
| `AnyHitEntry` | `RHIHitGroupDesc` | `string? AnyHitEntry` | `YamaEngine/Rendering/RayTracingReflections.cs` | 61 |
| `ApplicationName` | `RHIDeviceDescriptor` | `string ApplicationName = string.Empty` | `YamaEngine/RHI/RHIDevice.cs` | 757 |
| `ArraySize` | `RHIDSVDesc` | `int ArraySize` | `YamaEngine/RHI/RHIMissingTypes.cs` | 530 |
| `ArraySize` | `RHISRVDesc` | `uint ArraySize` | `YamaEngine/RHI/RHICore.cs` | 961 |
| `ArraySize` | `RHITexture` | `virtual int ArraySize` | `YamaEngine/RHI/RHIDevice.cs` | 36 |
| `ArraySize` | `RHITextureDesc` | `int ArraySize` | `YamaEngine/RHI/RHICore.cs` | 631 |
| `ArraySize` | `RHIUAVDesc` | `uint ArraySize` | `YamaEngine/RHI/RHICore.cs` | 976 |
| `AsSpan` | `ReadbackResult` | `unsafe Span<byte> AsSpan()` | `YamaEngine/RHI/RHIReadbackManager.cs` | 781 |
| `AsyncUploadCount` | `UploadStats` | `int AsyncUploadCount` | `YamaEngine/RHI/RHIResourceUploader.cs` | 672 |
| `AutoBarriers` | `RHICopyEngine` | `bool AutoBarriers` | `YamaEngine/RHI/RHICopyEngine.cs` | 65 |
| `AutoBarriers` | `RHIRenderPassExecutor` | `bool AutoBarriers` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 634 |
| `AutoClear` | `RHIRenderPassExecutor` | `bool AutoClear` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 637 |
| `AvailableVRAM` | `RHIDevice` | `virtual ulong AvailableVRAM` | `YamaEngine/RHI/RHIDevice.cs` | 456 |
| `BackFace` | `RHIDepthDesc` | `RHIDepthStencilOp BackFace` | `YamaEngine/RHI/RHICore.cs` | 413 |
| `BackFace` | `RHIDepthStencilDesc` | `RHIDepthStencilOp BackFace` | `YamaEngine/RHI/RHICore.cs` | 347 |
| `BackFace` | `RHIPipelineStateDesc` | `RHIStencilOpDesc BackFace` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 104 |
| `Backend` | `RHIDeviceInfo` | `RHIBackendType Backend` | `YamaEngine/RHI/RHIMissingTypes.cs` | 185 |
| `BarrierBatchScope` | `BarrierBatchScope` | `BarrierBatchScope(RHIBarrierTracker tracker, IRHICommandList cmdList)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1082 |
| `BarrierHistoryLogger` | `BarrierHistoryLogger` | `BarrierHistoryLogger(int capacity = 1024)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1313 |
| `BarrierOptimizationAnalyzer` | `BarrierOptimizationAnalyzer` | `BarrierOptimizationAnalyzer(RHIBarrierTracker tracker, BarrierHistoryLogger history)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1415 |
| `BarrierValidator` | `BarrierValidator` | `BarrierValidator(RHIBarrierTracker tracker)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1188 |
| `BaseShaderRegister` | `RHIRootDescriptorRange` | `uint BaseShaderRegister` | `YamaEngine/RHI/RHICore.cs` | 1006 |
| `BatchCopyBuffers` | `RHICopyEngine` | `void BatchCopyBuffers(params (RHIResource src, RHIResource dst, ulong size)[] copies)` | `YamaEngine/RHI/RHICopyEngine.cs` | 504 |
| `BatchCount` | `BarrierStats` | `int BatchCount` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 949 |
| `BatchCount` | `CopyStats` | `int BatchCount` | `YamaEngine/RHI/RHICopyEngine.cs` | 1138 |
| `BatchMode` | `RHICopyEngine` | `bool BatchMode` | `YamaEngine/RHI/RHICopyEngine.cs` | 68 |
| `BatchUploadBuffers` | `RHICopyEngine` | `void BatchUploadBuffers(params (RHIResource buffer, ulong offset, byte[] data)[] uploads)` | `YamaEngine/RHI/RHICopyEngine.cs` | 493 |
| `Begin` | `RHIRenderPassExecutor` | `void Begin(RHIRenderPassDesc desc)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 650 |
| `BeginBatch` | `RHIBarrierTracker` | `void BeginBatch()` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 597 |
| `BeginDebugEvent` | `RHICommandList` | `virtual void BeginDebugEvent(string name, uint p0 = 0, uint p1 = 0, uint p2 = 0, uint p3 = 0)` | `YamaEngine/RHI/RHIDevice.cs` | 216 |
| `BeginEvent` | `RHIDebugExtensions` | `static void BeginEvent(this RHICommandList cmd, string name)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 815 |
| `BeginFrame` | `RHIBarrierTracker` | `void BeginFrame(ulong frameIndex)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 157 |
| `BeginFrame` | `RHICopyEngine` | `void BeginFrame(ulong frameIndex)` | `YamaEngine/RHI/RHICopyEngine.cs` | 119 |
| `BeginFrame` | `RHIReadbackManager` | `void BeginFrame(ulong frameIndex)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 213 |
| `BeginFrame` | `RHIResourceUploader` | `void BeginFrame(ulong frameIndex)` | `YamaEngine/RHI/RHIResourceUploader.cs` | 132 |
| `BeginFrame` | `UploadRingBuffer` | `void BeginFrame(ulong frame)` | `YamaEngine/RHI/RHICopyEngine.cs` | 893 |
| `BeginSplitBarrier` | `ResourceStateInfo` | `void BeginSplitBarrier(RHIResource resource, RHIResourceState targetState)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 975 |
| `BindConstantBuffer` | `RHIDescriptorWriter` | `RHIDescriptorWriter BindConstantBuffer(uint slot, RHIBuffer buffer,` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 325 |
| `BindFlags` | `RHIBufferDesc` | `RHIBindFlags BindFlags` | `YamaEngine/RHI/RHICore.cs` | 576 |
| `BindFlags` | `RHITextureDesc` | `RHIBindFlags BindFlags` | `YamaEngine/RHI/RHICore.cs` | 645 |
| `BindSampler` | `RHIDescriptorWriter` | `RHIDescriptorWriter BindSampler(uint slot, RHISampler sampler)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 377 |
| `BindShaderResource` | `RHIDescriptorWriter` | `RHIDescriptorWriter BindShaderResource(uint slot, RHITexture texture,` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 339 |
| `BindUnorderedAccess` | `RHIDescriptorWriter` | `RHIDescriptorWriter BindUnorderedAccess(uint slot, RHITexture texture)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 352 |
| `BindUnorderedAccess` | `RHIDescriptorWriter` | `RHIDescriptorWriter BindUnorderedAccess(uint slot, RHIBuffer buffer,` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 363 |
| `Black` | `ClearColorValue` | `static ClearColorValue Black` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 576 |
| `BlendEnable` | `RHIRenderTargetBlend` | `bool BlendEnable` | `YamaEngine/RHI/RHICore.cs` | 312 |
| `BlendEnable` | `RHIRenderTargetBlendDesc` | `bool BlendEnable` | `YamaEngine/RHI/RHIMissingTypes.cs` | 368 |
| `BlendOp` | `RHIRenderTargetBlend` | `RHIBlendOp BlendOp` | `YamaEngine/RHI/RHICore.cs` | 316 |
| `BlendOp` | `RHIRenderTargetBlendDesc` | `RHIBlendOp BlendOp` | `YamaEngine/RHI/RHIMissingTypes.cs` | 371 |
| `BlendOpAlpha` | `RHIRenderTargetBlend` | `RHIBlendOp BlendOpAlpha` | `YamaEngine/RHI/RHICore.cs` | 319 |
| `BlendOpAlpha` | `RHIRenderTargetBlendDesc` | `RHIBlendOp BlendOpAlpha` | `YamaEngine/RHI/RHIMissingTypes.cs` | 374 |
| `BlendState` | `RHIGraphicsPipelineDesc` | `RHIBlendDesc BlendState = RHIBlendDesc.Default` | `YamaEngine/RHI/RHICore.cs` | 800 |
| `BlendState` | `RHIMeshPipelineDesc` | `RHIBlendDesc BlendState = RHIBlendDesc.Default` | `YamaEngine/RHI/RHICore.cs` | 907 |
| `Blue` | `ClearColorValue` | `static ClearColorValue Blue` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 581 |
| `BorderColor` | `RHISamplerDesc` | `Vector4 BorderColor` | `YamaEngine/RHI/RHICore.cs` | 481 |
| `Bottom` | `RHIRect` | `int Bottom` | `YamaEngine/RHI/RHICore.cs` | 728 |
| `Bottom` | `RHIScissorRect` | `int Bottom` | `YamaEngine/RHI/RHICore.cs` | 714 |
| `BudgetExceededCount` | `UploadStats` | `int BudgetExceededCount` | `YamaEngine/RHI/RHIResourceUploader.cs` | 674 |
| `Buffer` | `RHIDescriptorBinding` | `RHIBuffer Buffer` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 398 |
| `Buffer` | `ReadbackAllocation` | `RHIResource Buffer` | `YamaEngine/RHI/RHIReadbackManager.cs` | 756 |
| `Buffer` | `ReadbackResult` | `RHIResource Buffer` | `YamaEngine/RHI/RHIReadbackManager.cs` | 771 |
| `Buffer` | `UploadAllocation` | `RHIResource Buffer` | `YamaEngine/RHI/RHICopyEngine.cs` | 960 |
| `Buffer` | `UploadRingBuffer` | `RHIResource Buffer` | `YamaEngine/RHI/RHICopyEngine.cs` | 808 |
| `BufferAlignment` | `RHICopyEngine` | `const ulong BufferAlignment = 256` | `YamaEngine/RHI/RHICopyEngine.cs` | 44 |
| `BufferCount` | `RHISwapChain` | `virtual int BufferCount` | `YamaEngine/RHI/RHIDevice.cs` | 110 |
| `BufferCount` | `RHISwapChainDesc` | `int BufferCount` | `YamaEngine/RHI/RHICore.cs` | 1061 |
| `BufferDesc` | `RHIResource` | `virtual RHIBufferDesc? BufferDesc` | `YamaEngine/RHI/RHIDevice.cs` | 14 |
| `BufferLocation` | `RHICBVDesc` | `ulong BufferLocation` | `YamaEngine/RHI/RHICore.cs` | 938 |
| `BufferOffset` | `RHICBVDesc` | `ulong BufferOffset` | `YamaEngine/RHI/RHICore.cs` | 942 |
| `BufferReadbackCount` | `ReadbackStats` | `int BufferReadbackCount` | `YamaEngine/RHI/RHIReadbackManager.cs` | 827 |
| `BufferSize` | `ReadbackFrameBuffer` | `ulong BufferSize` | `YamaEngine/RHI/RHIReadbackManager.cs` | 660 |
| `BufferSize` | `UploadRingBuffer` | `ulong BufferSize` | `YamaEngine/RHI/RHICopyEngine.cs` | 796 |
| `BufferToBufferCount` | `CopyStats` | `int BufferToBufferCount` | `YamaEngine/RHI/RHICopyEngine.cs` | 1134 |
| `BufferUploadCount` | `CopyStats` | `int BufferUploadCount` | `YamaEngine/RHI/RHICopyEngine.cs` | 1132 |
| `Build` | `RHIDescriptorWriter` | `IReadOnlyList<RHIDescriptorBinding> Build()` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 388 |
| `Build` | `RHIPipelineStateBuilder` | `RHIPipelineStateDesc Build()` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 579 |
| `Build` | `RHIRenderPassBuilder` | `RHIRenderPassDesc Build()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 290 |
| `BuildAccelerationStructure` | `RHIRayTracingCommandListExtensions` | `static void BuildAccelerationStructure(this RHICommandList cmd,` | `YamaEngine/Rendering/RayTracingReflections.cs` | 205 |
| `BuildFlags` | `RHIAccelerationStructure` | `abstract RHIAccelerationStructureBuildFlags BuildFlags` | `YamaEngine/Rendering/RayTracingReflections.cs` | 126 |
| `Bytecode` | `RHIShader` | `RHIShaderBytecode Bytecode` | `YamaEngine/RHI/RHICore.cs` | 1077 |
| `Bytecode` | `RHIShaderBytecode` | `byte[] Bytecode` | `YamaEngine/RHI/RHICore.cs` | 745 |
| `Bytecode` | `RHIShaderDesc` | `byte[] Bytecode` | `YamaEngine/RHI/RHIMissingTypes.cs` | 247 |
| `BytesPerPixel` | `RHIFormatUtils` | `static int BytesPerPixel(RHIFormat fmt)` | `YamaEngine/RHI/RHICore.cs` | 48 |
| `CS` | `RHIComputePipelineDesc` | `RHIShaderBytecode? CS` | `YamaEngine/RHI/RHICore.cs` | 896 |
| `CS` | `RHIGraphicsPipelineDesc` | `RHIShaderBytecode? VS, PS, GS, HS, DS, MS, AS, CS` | `YamaEngine/RHI/RHICore.cs` | 794 |
| `CacheHits` | `PipelineStateManagerStats` | `int CacheHits` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 46 |
| `CacheHits` | `RHIRenderPassBuilder` | `static int CacheHits` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 398 |
| `CacheMisses` | `PipelineStateManagerStats` | `int CacheMisses` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 47 |
| `CacheMisses` | `RHIRenderPassBuilder` | `static int CacheMisses` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 401 |
| `CacheSize` | `RHIRenderPassBuilder` | `static int CacheSize` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 404 |
| `CalculateTextureUploadSize` | `RHICopyEngine` | `static ulong CalculateTextureUploadSize(int width, int height, RHIFormat format,` | `YamaEngine/RHI/RHICopyEngine.cs` | 666 |
| `CalculateTextureUploadSize` | `RHICopyEngineUtil` | `static ulong CalculateTextureUploadSize(int width, int height, RHIFormat format,` | `YamaEngine/RHI/RHICopyEngine.cs` | 1248 |
| `Callback` | `RenderPassSequence` | `Action<IRHICommandList> Callback` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 996 |
| `CancelUpload` | `RHIResourceUploader` | `bool CancelUpload(long taskId)` | `YamaEngine/RHI/RHIResourceUploader.cs` | 299 |
| `CancelledUploadCount` | `UploadStats` | `int CancelledUploadCount` | `YamaEngine/RHI/RHIResourceUploader.cs` | 675 |
| `Capabilities` | `RHIDevice` | `virtual RHIDeviceCapabilities Capabilities` | `YamaEngine/RHI/RHIDevice.cs` | 459 |
| `Capacity` | `BarrierHistoryLogger` | `int Capacity` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1308 |
| `Capacity` | `DescriptorHeap` | `uint Capacity` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 128 |
| `Capacity` | `RHIDescriptorHeap` | `virtual int Capacity` | `YamaEngine/RHI/RHIDevice.cs` | 53 |
| `Capacity` | `RHITimestampQueryHeap` | `int Capacity` | `YamaEngine/RHI/RHIMissingTypes.cs` | 268 |
| `Category` | `OptimizationSuggestion` | `string Category` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1571 |
| `Category` | `RHIResourceEntry` | `RHIResourceCategory Category` | `YamaEngine/RHI/RHIResourceTracker.cs` | 59 |
| `CheckRayTracingSupport` | `RHIDeviceImmediateExtensions` | `static bool CheckRayTracingSupport(this RHIDevice d)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 157 |
| `CleanupIdle` | `ResourceStateInfo` | `int CleanupIdle(ulong maxIdleFrames = 300)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1044 |
| `Clear` | `BarrierHistoryLogger` | `void Clear()` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1372 |
| `Clear` | `BarrierValidator` | `void Clear()` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1260 |
| `Clear` | `PriorityQueue` | `void Clear()` | `YamaEngine/RHI/RHIResourceUploader.cs` | 817 |
| `Clear` | `RHIDescriptorWriter` | `void Clear()` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 390 |
| `Clear` | `RHIResourcePool` | `void Clear()` | `YamaEngine/RHI/RHIResourceTracker.cs` | 532 |
| `Clear` | `RHIResourceTracker` | `void Clear()` | `YamaEngine/RHI/RHIResourceTracker.cs` | 331 |
| `Clear` | `RenderPassSequence` | `void Clear()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 981 |
| `ClearAll` | `RHIBarrierTracker` | `void ClearAll()` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 898 |
| `ClearAll` | `RHIPipelineStateManager` | `void ClearAll()` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 392 |
| `ClearCache` | `RHIRenderPassBuilder` | `static void ClearCache()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 407 |
| `ClearColor` | `RHIRenderPassExecutor` | `void ClearColor(int index, float r, float g, float b, float a)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 813 |
| `ClearColor` | `RenderPassColorAttachment` | `ClearColorValue ClearColor` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 543 |
| `ClearColorValue` | `ClearColorValue` | `ClearColorValue(float r, float g, float b, float a)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 571 |
| `ClearCompleted` | `ReadbackFrameBuffer` | `void ClearCompleted()` | `YamaEngine/RHI/RHIReadbackManager.cs` | 725 |
| `ClearDepth` | `RenderPassDepthAttachment` | `float ClearDepth` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 559 |
| `ClearDepthStencil` | `RHICommandList` | `virtual void ClearDepthStencil(RHITexture target, float depth = 1.0f, byte stencil = 0)` | `YamaEngine/RHI/RHIDevice.cs` | 197 |
| `ClearDepthStencil` | `RHIDeviceImmediateExtensions` | `static void ClearDepthStencil(this RHIDevice d, RHITexture rt, float depth = 1f, byte stencil = 0)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 96 |
| `ClearDepthStencil` | `RHIRenderPassExecutor` | `void ClearDepthStencil(bool clearDepth, bool clearStencil, float depth, uint stencil)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 823 |
| `ClearDepthStencilView` | `RHICommandList` | `abstract void ClearDepthStencilView(RHIDescriptorHandle dsvHandle, bool clearDepth, bool clearStencil, float depth, byte stencil)` | `YamaEngine/RHI/RHIDevice.cs` | 171 |
| `ClearDepthStencilView` | `RHICommandList` | `virtual void ClearDepthStencilView(RHIDescriptorHandle dsvHandle, float depth, byte stencil)` | `YamaEngine/RHI/RHIDevice.cs` | 319 |
| `ClearDepthStencilView` | `RHICommandList` | `virtual void ClearDepthStencilView(RHIDescriptorHandle dsvHandle, float depth, byte stencil, int clearFlags)` | `YamaEngine/RHI/RHIDevice.cs` | 397 |
| `ClearDepthStencilView` | `RHICommandList` | `virtual void ClearDepthStencilView(RHITexture texture, RHIResourceState state, bool clearDepth, float depth)` | `YamaEngine/RHI/RHIDevice.cs` | 402 |
| `ClearDepthStencilView` | `RHICommandListAdapter` | `void ClearDepthStencilView(bool clearDepth, bool clearStencil, float depth, uint stencil)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 260 |
| `ClearRenderTarget` | `RHICommandList` | `virtual void ClearRenderTarget(RHITexture target, Vector4 color)` | `YamaEngine/RHI/RHIDevice.cs` | 196 |
| `ClearRenderTarget` | `RHIDeviceImmediateExtensions` | `static void ClearRenderTarget(this RHIDevice d, RHITexture rt, Vector4 color)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 94 |
| `ClearRenderTargetView` | `RHICommandList` | `abstract void ClearRenderTargetView(RHIDescriptorHandle rtvHandle, in Vector4 clearColor)` | `YamaEngine/RHI/RHIDevice.cs` | 170 |
| `ClearRenderTargetView` | `RHICommandList` | `virtual void ClearRenderTargetView(RHIDescriptorHandle rtvHandle, Vector4 clearColor)` | `YamaEngine/RHI/RHIDevice.cs` | 322 |
| `ClearRenderTargetView` | `RHICommandList` | `virtual void ClearRenderTargetView(RHITexture texture, RHIResourceState state, Vector4 clearColor)` | `YamaEngine/RHI/RHIDevice.cs` | 401 |
| `ClearRenderTargetView` | `RHICommandListAdapter` | `void ClearRenderTargetView(int index, float r, float g, float b, float a)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 259 |
| `ClearStencil` | `RenderPassDepthAttachment` | `uint ClearStencil` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 560 |
| `ClearUAV` | `RHIDeviceImmediateExtensions` | `static void ClearUAV(this RHIDevice d, RHITexture tex, Vector4 value)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 121 |
| `ClearUAV` | `RHIDeviceImmediateExtensions` | `static void ClearUAV(this RHIDevice d, RHIBuffer buf, Vector4 value)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 127 |
| `ClearUAV` | `RHIDeviceImmediateExtensions` | `static void ClearUAV(this RHICommandList cl, RHITexture tex, Vector4 value)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 129 |
| `ClearUAV` | `RHIDeviceImmediateExtensions` | `static void ClearUAV(this RHICommandList cl, RHIBuffer buf, Vector4 value)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 131 |
| `ClearUAVUint` | `RHICommandList` | `virtual void ClearUAVUint(RHIBuffer buffer, uint value)` | `YamaEngine/RHI/RHIDevice.cs` | 242 |
| `Close` | `CopyCommandList` | `void Close()` | `YamaEngine/RHI/RHICopyEngine.cs` | 1076 |
| `Close` | `RHICommandList` | `abstract void Close()` | `YamaEngine/RHI/RHIDevice.cs` | 150 |
| `ClosestHitEntry` | `RHIHitGroupDesc` | `string? ClosestHitEntry` | `YamaEngine/Rendering/RayTracingReflections.cs` | 59 |
| `Color` | `RHIClearValue` | `Vector4 Color` | `YamaEngine/RHI/RHICore.cs` | 673 |
| `Color` | `RHIClearValueHelper` | `static RHIClearValue Color(RHIFormat fmt, Vector4 color)` | `YamaEngine/RHI/RHICore.cs` | 680 |
| `ColorAttachmentCount` | `RHIRenderPassDesc` | `int ColorAttachmentCount` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 482 |
| `ColorAttachments` | `RHIRenderPassDesc` | `RenderPassColorAttachment[] ColorAttachments` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 471 |
| `ColorFormats` | `RHIGraphicPipeDescriptor` | `RHIFormat[] ColorFormats = Array.Empty<RHIFormat>()` | `YamaEngine/RHI/RHIMissingTypes.cs` | 418 |
| `ColorOnly` | `RHIRenderPassBuilder` | `static RHIRenderPassDesc ColorOnly(RHIResource color, RHIFormat format,` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 351 |
| `ColorWriteMask` | `RHIGraphicPipeDescriptor` | `RHIColorWriteMask ColorWriteMask = RHIColorWriteMask.All` | `YamaEngine/RHI/RHIMissingTypes.cs` | 428 |
| `CommonState` | `RHIBarrierTracker` | `RHIResourceState CommonState` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 49 |
| `Compare` | `UploadPriorityComparer` | `int Compare(UploadPriority x, UploadPriority y)` | `YamaEngine/RHI/RHIResourceUploader.cs` | 723 |
| `CompareFunction` | `RHISamplerDesc` | `RHICompareFunction CompareFunction` | `YamaEngine/RHI/RHICore.cs` | 496 |
| `ComparisonFunc` | `RHISamplerDesc` | `RHIComparison ComparisonFunc` | `YamaEngine/RHI/RHICore.cs` | 480 |
| `CompileShader` | `RHIDevice` | `abstract RHIShaderBytecode CompileShader(string hlslSource, string entryPoint,` | `YamaEngine/RHI/RHIDevice.cs` | 607 |
| `CompileShaderFromFile` | `RHIDevice` | `abstract RHIShaderBytecode CompileShaderFromFile(string filePath, string entryPoint,` | `YamaEngine/RHI/RHIDevice.cs` | 609 |
| `CompleteFrame` | `ReadbackResult` | `ulong CompleteFrame` | `YamaEngine/RHI/RHIReadbackManager.cs` | 778 |
| `Completed` | `StreamingTextureState` | `bool Completed` | `YamaEngine/RHI/RHIResourceUploader.cs` | 651 |
| `CompletedCount` | `RHIReadbackManager` | `int CompletedCount` | `YamaEngine/RHI/RHIReadbackManager.cs` | 88 |
| `CompletedCount` | `ReadbackStats` | `int CompletedCount` | `YamaEngine/RHI/RHIReadbackManager.cs` | 830 |
| `CompletedTaskCount` | `UploadStats` | `int CompletedTaskCount` | `YamaEngine/RHI/RHIResourceUploader.cs` | 673 |
| `CompletedValue` | `RHIFence` | `abstract ulong CompletedValue` | `YamaEngine/RHI/RHIDevice.cs` | 94 |
| `CompletionFrame` | `ReadbackType` | `ulong CompletionFrame` | `YamaEngine/RHI/RHIReadbackManager.cs` | 638 |
| `ComputeKey` | `RHIPipelineStateDesc` | `RHIPipelineStateKey ComputeKey()` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 135 |
| `ComputeShader` | `RHIComputePipeDescriptor` | `RHIShader? ComputeShader` | `YamaEngine/RHI/RHIMissingTypes.cs` | 494 |
| `ComputeShader` | `RHIComputePipelineDesc` | `RHIShader? ComputeShader` | `YamaEngine/RHI/RHICore.cs` | 898 |
| `ConservativeRaster` | `RHIGraphicsPipelineDesc` | `bool ConservativeRaster` | `YamaEngine/RHI/RHICore.cs` | 885 |
| `ConservativeRaster` | `RHIPipelineStateDesc` | `bool ConservativeRaster = false` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 91 |
| `ConservativeRaster` | `RHIRasterizerDesc` | `bool ConservativeRaster` | `YamaEngine/RHI/RHICore.cs` | 439 |
| `ConservativeRaster` | `RHIRasterizerState` | `bool ConservativeRaster` | `YamaEngine/RHI/RHIMissingTypes.cs` | 294 |
| `ConstantBuffers` | `RHIRootSignatureDesc` | `RHIRootDescriptorRange[]? ConstantBuffers` | `YamaEngine/RHI/RHICore.cs` | 1036 |
| `Constants` | `RHIRootParameter` | `RHIRootConstants? Constants` | `YamaEngine/RHI/RHICore.cs` | 993 |
| `Copy` | `CopyStats` | `void Copy(CopyStats other)` | `YamaEngine/RHI/RHICopyEngine.cs` | 1157 |
| `Copy` | `ReadbackStats` | `void Copy(ReadbackStats other)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 850 |
| `Copy` | `UploadStats` | `void Copy(UploadStats other)` | `YamaEngine/RHI/RHIResourceUploader.cs` | 694 |
| `CopyBuffer` | `RHICopyEngine` | `void CopyBuffer(RHIResource srcBuffer, RHIResource dstBuffer)` | `YamaEngine/RHI/RHICopyEngine.cs` | 274 |
| `CopyBufferRegion` | `CopyCommandList` | `void CopyBufferRegion(RHIResource src, ulong srcOffset,` | `YamaEngine/RHI/RHICopyEngine.cs` | 1088 |
| `CopyBufferRegion` | `RHICommandList` | `abstract void CopyBufferRegion(RHIBuffer dst, ulong dstOffset, RHIBuffer src, ulong srcOffset, ulong numBytes)` | `YamaEngine/RHI/RHIDevice.cs` | 157 |
| `CopyBufferRegion` | `RHICommandListAdapter` | `void CopyBufferRegion(RHIResource src, ulong srcOffset, RHIResource dst, ulong dstOffset, ulong size)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 250 |
| `CopyBufferToBuffer` | `RHICopyEngine` | `void CopyBufferToBuffer(RHIResource srcBuffer, ulong srcOffset,` | `YamaEngine/RHI/RHICopyEngine.cs` | 230 |
| `CopyBufferToTexture` | `CopyCommandList` | `void CopyBufferToTexture(RHIResource srcBuffer, RHICopyEngineUtil.TextureCopyFootprint footprint,` | `YamaEngine/RHI/RHICopyEngine.cs` | 1094 |
| `CopyCommandList` | `CopyCommandList` | `CopyCommandList(RHIDevice device)` | `YamaEngine/RHI/RHICopyEngine.cs` | 1063 |
| `CopyCommandListPool` | `CopyCommandListPool` | `CopyCommandListPool(RHIDevice device)` | `YamaEngine/RHI/RHICopyEngine.cs` | 1008 |
| `CopyResource` | `RHICommandList` | `abstract void CopyResource(RHIResource dst, RHIResource src)` | `YamaEngine/RHI/RHIDevice.cs` | 158 |
| `CopyResource` | `RHICommandListAdapter` | `void CopyResource(RHIResource src, RHIResource dst)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 249 |
| `CopyTexture` | `RHIDeviceImmediateExtensions` | `static void CopyTexture(this RHIDevice d, RHITexture dst, RHITexture src)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 139 |
| `CopyTextureRegion` | `RHICommandList` | `abstract void CopyTextureRegion(RHITexture dst, uint dstSubresource, uint dstX, uint dstY, uint dstZ,` | `YamaEngine/RHI/RHIDevice.cs` | 159 |
| `CopyTextureRegion` | `RHICommandList` | `virtual void CopyTextureRegion(RHITexture dst, int dstSubresource, int dstX, int dstY, int dstZ,` | `YamaEngine/RHI/RHIDevice.cs` | 300 |
| `CopyTextureRegion` | `RHICommandList` | `virtual void CopyTextureRegion(RHITexture dst, int x, int y, int z,` | `YamaEngine/RHI/RHIDevice.cs` | 306 |
| `CopyTextureRegion` | `RHICommandList` | `virtual void CopyTextureRegion(RHITexture dst, RHITexture src, int dstX, int dstY, int srcX, int srcY, int w, int h)` | `YamaEngine/RHI/RHIDevice.cs` | 315 |
| `CopyTextureRegion` | `RHICommandListAdapter` | `void CopyTextureRegion(RHIResource src, int srcSub, RHIResource dst, int dstSub)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 252 |
| `CopyTextureRegion` | `RHIDeviceImmediateExtensions` | `static void CopyTextureRegion(this RHIDevice d, RHITexture dst, int x, int y, int z,` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 136 |
| `CopyTextureRegion` | `RHIDeviceImmediateExtensions` | `static void CopyTextureRegion(this RHIDevice d, RHITexture dst, RHITexture src, int mipLevel)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 142 |
| `CopyTextureToBuffer` | `CopyCommandList` | `void CopyTextureToBuffer(RHIResource src, int srcMip, int srcArray,` | `YamaEngine/RHI/RHICopyEngine.cs` | 1109 |
| `CopyTextureToBuffer` | `RHICopyEngine` | `void CopyTextureToBuffer(RHIResource srcTexture, int srcMip, int srcArray,` | `YamaEngine/RHI/RHICopyEngine.cs` | 447 |
| `CopyTextureToTexture` | `CopyCommandList` | `void CopyTextureToTexture(RHIResource src, int srcMip, int srcArray,` | `YamaEngine/RHI/RHICopyEngine.cs` | 1102 |
| `CopyTextureToTexture` | `RHICopyEngine` | `void CopyTextureToTexture(RHIResource srcTexture, int srcMip, int srcArray,` | `YamaEngine/RHI/RHICopyEngine.cs` | 400 |
| `Count` | `BarrierHistoryLogger` | `int Count` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1311 |
| `Count` | `PriorityQueue` | `int Count` | `YamaEngine/RHI/RHIResourceUploader.cs` | 748 |
| `Count` | `RHIDescriptorTable` | `readonly uint Count` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 77 |
| `Count` | `RHIResourceSet` | `int Count` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 783 |
| `Count` | `RenderPassSequence` | `int Count` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 901 |
| `CountByCategory` | `ResourceTrackerStats` | `Dictionary<RHIResourceCategory, int> CountByCategory` | `YamaEngine/RHI/RHIResourceTracker.cs` | 78 |
| `CountByType` | `DescriptorAllocatorStats` | `Dictionary<RHIDescriptorType, int> CountByType` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 97 |
| `CpuAccess` | `RHIBufferDesc` | `RHICpuAccess CpuAccess` | `YamaEngine/RHI/RHICore.cs` | 571 |
| `CpuAddress` | `ReadbackResult` | `IntPtr CpuAddress` | `YamaEngine/RHI/RHIReadbackManager.cs` | 774 |
| `CpuAddress` | `UploadAllocation` | `IntPtr CpuAddress` | `YamaEngine/RHI/RHICopyEngine.cs` | 964 |
| `CpuHandle` | `RHIDescriptorHandle` | `ulong CpuHandle` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 49 |
| `Create` | `RHIDevice` | `static RHIDevice Create(RHIDeviceDescriptor desc)` | `YamaEngine/RHI/RHIDevice.cs` | 731 |
| `Create` | `RHIDeviceFactory` | `static RHIDevice Create(RHIBackendType? backend = null, bool enableDebug = false, bool enableGpuBasedValidation = false)` | `YamaEngine/RHI/RHIDevice.cs` | 777 |
| `CreateAnisotropicSampler` | `RHISamplerExtensions` | `static RHISampler CreateAnisotropicSampler(this RHIDevice device, uint maxAniso = 16,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 501 |
| `CreateBatch` | `BarrierTrackerExtensions` | `static BarrierBatchScope CreateBatch(this RHIBarrierTracker tracker, IRHICommandList cmdList)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1101 |
| `CreateBuffer` | `RHIDevice` | `abstract RHIBuffer CreateBuffer(in RHIBufferDesc desc, string name = "")` | `YamaEngine/RHI/RHIDevice.cs` | 472 |
| `CreateBuffer` | `RHIDevice` | `virtual RHIBuffer CreateBuffer(byte[] data, RHIBufferUsage usage, string name = "")` | `YamaEngine/RHI/RHIDevice.cs` | 477 |
| `CreateBuffer` | `RHIDevice` | `virtual RHIBuffer CreateBuffer(uint[] data, RHIBufferUsage usage, string name = "")` | `YamaEngine/RHI/RHIDevice.cs` | 490 |
| `CreateBuffer` | `RHIDevice` | `virtual RHIBuffer CreateBuffer(ulong sizeInBytes, RHIBufferUsage usage, string name = "")` | `YamaEngine/RHI/RHIDevice.cs` | 504 |
| `CreateBuffer` | `RHIDevice` | `virtual RHIBuffer CreateBuffer(ulong sizeInBytes, ulong stride, RHIBufferUsage usage, string name = "")` | `YamaEngine/RHI/RHIDevice.cs` | 508 |
| `CreateBufferWithData` | `RHIBufferExtensions` | `static RHIBuffer CreateBufferWithData(this RHIDevice device, byte[] data,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 169 |
| `CreateCBV` | `RHIDevice` | `abstract RHIDescriptorHandle CreateCBV(RHIBuffer buffer, ulong offset, uint sizeInBytes)` | `YamaEngine/RHI/RHIDevice.cs` | 542 |
| `CreateCommandList` | `RHIDevice` | `abstract RHICommandList CreateCommandList(RHIQueueType type, string name = "")` | `YamaEngine/RHI/RHIDevice.cs` | 588 |
| `CreateCommittedBuffer` | `RHIDevice` | `abstract RHIBuffer CreateCommittedBuffer(in RHIBufferDesc desc, byte[] initialData, string name = "")` | `YamaEngine/RHI/RHIDevice.cs` | 473 |
| `CreateComputePipeline` | `RHIDevice` | `virtual RHIPipeline CreateComputePipeline(RHIComputePipelineDesc desc)` | `YamaEngine/RHI/RHIDevice.cs` | 719 |
| `CreateComputePipeline` | `RHIPipelineExtensions` | `static RHIPipeline CreateComputePipeline(this RHIDevice device,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 595 |
| `CreateComputePipelineState` | `RHIDevice` | `abstract RHIPipelineState CreateComputePipelineState(in RHIComputePipelineDesc desc, string name = "")` | `YamaEngine/RHI/RHIDevice.cs` | 584 |
| `CreateConstantBuffer` | `RHIDeviceImmediateExtensions` | `static RHIBuffer CreateConstantBuffer(this RHIDevice d, uint size, string name = "")` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 162 |
| `CreateConstantBuffer` | `RHIDeviceImmediateExtensions` | `static RHIBuffer CreateConstantBuffer(this RHIDevice d, ulong size, string name = "")` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 167 |
| `CreateCopyCommandList` | `RHIDeviceImmediateExtensions` | `static IRHICommandList CreateCopyCommandList(this RHIDevice d, RHIQueueType type, string name = "")` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 228 |
| `CreateDSV` | `RHIDevice` | `abstract RHIDescriptorHandle CreateDSV(RHITexture texture, uint mipSlice = 0, uint arraySlice = 0)` | `YamaEngine/RHI/RHIDevice.cs` | 547 |
| `CreateDepthStencil` | `RHITextureExtensions` | `static RHITexture CreateDepthStencil(this RHIDevice device, uint width, uint height,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 367 |
| `CreateDepthStencilView` | `RHIDeviceImmediateExtensions` | `static RHITexture CreateDepthStencilView(this RHIDevice d, uint w, uint h, RHIFormat fmt, string name = "")` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 170 |
| `CreateDescriptorHeap` | `RHIDevice` | `abstract RHIDescriptorHeap CreateDescriptorHeap(RHIDescriptorHeapType type, int capacity, bool shaderVisible = true)` | `YamaEngine/RHI/RHIDevice.cs` | 539 |
| `CreateFence` | `RHIDevice` | `abstract RHIFence CreateFence(ulong initialValue, string name = "")` | `YamaEngine/RHI/RHIDevice.cs` | 597 |
| `CreateFence` | `RHIDevice` | `virtual RHIFence CreateFence(RHIFenceDesc desc)` | `YamaEngine/RHI/RHIDevice.cs` | 643 |
| `CreateGraphicsPipeline` | `RHIDevice` | `virtual RHIPipeline CreateGraphicsPipeline(RHIGraphicsPipelineDesc desc)` | `YamaEngine/RHI/RHIDevice.cs` | 718 |
| `CreateGraphicsPipelineState` | `RHIDevice` | `abstract RHIPipelineState CreateGraphicsPipelineState(in RHIGraphicsPipelineDesc desc, string name = "")` | `YamaEngine/RHI/RHIDevice.cs` | 583 |
| `CreateIndexBuffer` | `RHIBufferExtensions` | `static RHIBuffer CreateIndexBuffer(this RHIDevice device, ulong size,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 51 |
| `CreateIndirectBuffer` | `RHIBufferExtensions` | `static RHIBuffer CreateIndirectBuffer(this RHIDevice device, ulong size,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 156 |
| `CreateLinearSampler` | `RHISamplerExtensions` | `static RHISampler CreateLinearSampler(this RHIDevice device, string? name = null)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 426 |
| `CreateMesh` | `RHIDeviceImmediateExtensions` | `static RHIMesh CreateMesh(this RHIDevice d, object? desc = null)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 180 |
| `CreateMesh` | `RHIDeviceImmediateExtensions` | `static RHIMesh CreateMesh(this RHIDevice d, byte[] vertexData, int[] indices,` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 184 |
| `CreateMeshPipelineState` | `RHIDevice` | `abstract RHIPipelineState CreateMeshPipelineState(in RHIMeshPipelineDesc desc, string name = "")` | `YamaEngine/RHI/RHIDevice.cs` | 585 |
| `CreateMirrorSampler` | `RHISamplerExtensions` | `static RHISampler CreateMirrorSampler(this RHIDevice device, string? name = null)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 470 |
| `CreatePipelineState` | `RHIDeviceImmediateExtensions` | `static RHIPipelineState CreatePipelineState(this RHIDevice d, in RHIGraphicsPipelineDesc desc, string name = "")` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 175 |
| `CreatePointSampler` | `RHISamplerExtensions` | `static RHISampler CreatePointSampler(this RHIDevice device, string? name = null)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 442 |
| `CreateRTV` | `RHIDevice` | `abstract RHIDescriptorHandle CreateRTV(RHITexture texture, uint mipSlice = 0, uint arraySlice = 0)` | `YamaEngine/RHI/RHIDevice.cs` | 546 |
| `CreateReadbackBuffer` | `RHIBufferExtensions` | `static RHIBuffer CreateReadbackBuffer(this RHIDevice device, ulong size,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 110 |
| `CreateRenderTarget` | `RHITextureExtensions` | `static RHITexture CreateRenderTarget(this RHIDevice device, uint width, uint height,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 346 |
| `CreateRenderTargetTexture` | `RHIDeviceImmediateExtensions` | `static RHITexture CreateRenderTargetTexture(this RHIDevice d, uint w, uint h, RHIFormat fmt, string name = "")` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 172 |
| `CreateRootSignature` | `RHIDevice` | `abstract RHIRootSignature CreateRootSignature(in RHIRootSignatureDesc desc, string name = "")` | `YamaEngine/RHI/RHIDevice.cs` | 580 |
| `CreateSRV` | `RHIDevice` | `abstract RHIDescriptorHandle CreateSRV(RHIBuffer buffer, RHIFormat format, bool isStructured, uint firstElement, uint numElements, uint structureStride)` | `YamaEngine/RHI/RHIDevice.cs` | 543 |
| `CreateSRV` | `RHIDevice` | `virtual RHIDescriptorHandle CreateSRV(RHITexture texture, uint mostDetailedMip = 0, uint mipLevels = 0)` | `YamaEngine/RHI/RHIDevice.cs` | 552 |
| `CreateSRV` | `RHIDevice` | `virtual RHIDescriptorHandle CreateSRV(RHITexture texture, RHISRVDesc desc)` | `YamaEngine/RHI/RHIDevice.cs` | 558 |
| `CreateSRV` | `RHIDevice` | `virtual RHIDescriptorHandle CreateSRV(RHIBuffer buffer, RHISRVDesc desc)` | `YamaEngine/RHI/RHIDevice.cs` | 562 |
| `CreateSampler` | `RHIDevice` | `abstract RHIDescriptorHandle CreateSampler(RHISamplerDesc desc)` | `YamaEngine/RHI/RHIDevice.cs` | 548 |
| `CreateShader` | `RHIDevice` | `virtual RHIShader CreateShader(RHIShaderDesc desc)` | `YamaEngine/RHI/RHIDevice.cs` | 717 |
| `CreateShaderFromBytecode` | `RHIShaderExtensions` | `static RHIShader CreateShaderFromBytecode(this RHIDevice device,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 532 |
| `CreateShaderFromSource` | `RHIShaderExtensions` | `static RHIShader CreateShaderFromSource(this RHIDevice device,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 549 |
| `CreateShadowSampler` | `RHISamplerExtensions` | `static RHISampler CreateShadowSampler(this RHIDevice device, string? name = null)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 484 |
| `CreateSignaledFence` | `RHISyncExtensions` | `static RHIFence CreateSignaledFence(this RHIDevice device, ulong initialValue = 1)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 711 |
| `CreateSimpleGraphicsPipeline` | `RHIPipelineExtensions` | `static RHIPipeline CreateSimpleGraphicsPipeline(this RHIDevice device,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 574 |
| `CreateStagingBuffer` | `RHIBufferExtensions` | `static RHIBuffer CreateStagingBuffer(this RHIDevice device, ulong size,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 96 |
| `CreateStorageBuffer` | `RHIBufferExtensions` | `static RHIBuffer CreateStorageBuffer(this RHIDevice device, ulong size,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 81 |
| `CreateStorageImage` | `RHITextureExtensions` | `static RHITexture CreateStorageImage(this RHIDevice device, uint width, uint height,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 388 |
| `CreateStructuredBuffer` | `RHIBufferExtensions` | `static RHIBuffer CreateStructuredBuffer(this RHIDevice device, uint elementCount,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 124 |
| `CreateSwapChain` | `RHIDevice` | `abstract RHISwapChain CreateSwapChain(IntPtr hwnd, int width, int height,` | `YamaEngine/RHI/RHIDevice.cs` | 600 |
| `CreateSwapChain` | `RHIDevice` | `virtual RHISwapChain CreateSwapChain(IntPtr hwnd, int width, int height,` | `YamaEngine/RHI/RHIDevice.cs` | 602 |
| `CreateTexelBuffer` | `RHIBufferExtensions` | `static RHIBuffer CreateTexelBuffer(this RHIDevice device, ulong size,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 141 |
| `CreateTexture` | `RHIDevice` | `abstract RHITexture CreateTexture(in RHITextureDesc desc, string name = "")` | `YamaEngine/RHI/RHIDevice.cs` | 474 |
| `CreateTexture2D` | `RHITextureExtensions` | `static RHITexture CreateTexture2D(this RHIDevice device, uint width, uint height,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 237 |
| `CreateTexture2D` | `RHITextureExtensions` | `static RHITexture CreateTexture2D(this RHIDevice device, int width, int height,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 259 |
| `CreateTexture2DArray` | `RHITextureExtensions` | `static RHITexture CreateTexture2DArray(this RHIDevice device, uint width, uint height,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 323 |
| `CreateTexture3D` | `RHITextureExtensions` | `static RHITexture CreateTexture3D(this RHIDevice device, uint width, uint height, uint depth,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 279 |
| `CreateTextureCube` | `RHITextureExtensions` | `static RHITexture CreateTextureCube(this RHIDevice device, uint size,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 301 |
| `CreateTextureWithData` | `RHITextureExtensions` | `static RHITexture CreateTextureWithData(this RHIDevice device,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 409 |
| `CreateTimerQuery` | `RHIDeviceImmediateExtensions` | `static RHITimerQuery CreateTimerQuery(this RHIDevice d, string name = "")` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 178 |
| `CreateUAV` | `RHIDevice` | `abstract RHIDescriptorHandle CreateUAV(RHIBuffer buffer, RHIFormat format, bool isStructured,` | `YamaEngine/RHI/RHIDevice.cs` | 544 |
| `CreateUAV` | `RHIDevice` | `virtual RHIDescriptorHandle CreateUAV(RHITexture texture, uint mipSlice = 0)` | `YamaEngine/RHI/RHIDevice.cs` | 554 |
| `CreateUAV` | `RHIDevice` | `virtual RHIDescriptorHandle CreateUAV(RHITexture texture, RHIUAVDesc desc)` | `YamaEngine/RHI/RHIDevice.cs` | 560 |
| `CreateUAV` | `RHIDevice` | `virtual RHIDescriptorHandle CreateUAV(RHIBuffer buffer, RHIUAVDesc desc)` | `YamaEngine/RHI/RHIDevice.cs` | 567 |
| `CreateUniformBuffer` | `RHIBufferExtensions` | `static RHIBuffer CreateUniformBuffer(this RHIDevice device, ulong size,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 66 |
| `CreateUploadBuffer` | `RHIDevice` | `virtual RHIBuffer CreateUploadBuffer(ulong sizeInBytes, string name = "")` | `YamaEngine/RHI/RHIDevice.cs` | 529 |
| `CreateVertexBuffer` | `RHIBufferExtensions` | `static RHIBuffer CreateVertexBuffer(this RHIDevice device, ulong size,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 36 |
| `CreateWrapSampler` | `RHISamplerExtensions` | `static RHISampler CreateWrapSampler(this RHIDevice device, string? name = null)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 456 |
| `CreatedAt` | `PipelineStateEntry` | `DateTime CreatedAt` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 234 |
| `CreatedAt` | `RHIResourceEntry` | `DateTime CreatedAt` | `YamaEngine/RHI/RHIResourceTracker.cs` | 63 |
| `CreatedCount` | `RHIResourcePool` | `int CreatedCount(TKey key)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 527 |
| `CreatedFrame` | `RHIResourceEntry` | `long CreatedFrame` | `YamaEngine/RHI/RHIResourceTracker.cs` | 64 |
| `CullBack` | `RHIRasterizerState` | `static RHIRasterizerState CullBack` | `YamaEngine/RHI/RHIMissingTypes.cs` | 301 |
| `CullMode` | `RHIGraphicPipeDescriptor` | `RHICullMode CullMode = RHICullMode.Back` | `YamaEngine/RHI/RHIMissingTypes.cs` | 427 |
| `CullMode` | `RHIGraphicsPipelineDesc` | `RHICullMode CullMode` | `YamaEngine/RHI/RHICore.cs` | 856 |
| `CullMode` | `RHIPipelineStateDesc` | `RHICullMode CullMode = RHICullMode.Back` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 83 |
| `CullMode` | `RHIRasterizerDesc` | `RHICullMode CullMode` | `YamaEngine/RHI/RHICore.cs` | 431 |
| `CullMode` | `RHIRasterizerState` | `RHICullMode CullMode = RHICullMode.Back` | `YamaEngine/RHI/RHIMissingTypes.cs` | 288 |
| `CullMode` | `RHIRasterizerStateDesc` | `RHICullMode CullMode` | `YamaEngine/RHI/RHIMissingTypes.cs` | 389 |
| `CullNone` | `RHIRasterizerState` | `static RHIRasterizerState CullNone` | `YamaEngine/RHI/RHIMissingTypes.cs` | 300 |
| `CurrentBackBufferIndex` | `RHISwapChain` | `abstract int CurrentBackBufferIndex` | `YamaEngine/RHI/RHIDevice.cs` | 111 |
| `CurrentFrameUploadBytes` | `RHIResourceUploader` | `ulong CurrentFrameUploadBytes` | `YamaEngine/RHI/RHIResourceUploader.cs` | 65 |
| `CurrentInUse` | `DescriptorAllocatorStats` | `int CurrentInUse` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 95 |
| `CurrentIndex` | `RenderPassSequence` | `int CurrentIndex` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 904 |
| `CurrentMipLevel` | `StreamingTextureState` | `int CurrentMipLevel` | `YamaEngine/RHI/RHIResourceUploader.cs` | 417 |
| `CurrentPass` | `RHIRenderPassExecutor` | `RHIRenderPassDesc CurrentPass` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 628 |
| `CurrentState` | `RHIAccelerationStructure` | `override RHIResourceState CurrentState` | `YamaEngine/Rendering/RayTracingReflections.cs` | 133 |
| `CurrentState` | `RHIResource` | `abstract RHIResourceState CurrentState` | `YamaEngine/RHI/RHIDevice.cs` | 16 |
| `CurrentState` | `ResourceStateInfo` | `RHIResourceState CurrentState` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 961 |
| `CurrentUsage` | `UploadRingBuffer` | `ulong CurrentUsage` | `YamaEngine/RHI/RHICopyEngine.cs` | 799 |
| `CurrentlyCached` | `PipelineStateManagerStats` | `int CurrentlyCached` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 48 |
| `DSVFormat` | `RHIGraphicsPipelineDesc` | `RHIFormat DSVFormat = RHIFormat.Unknown` | `YamaEngine/RHI/RHICore.cs` | 804 |
| `DSVFormat` | `RHIMeshPipelineDesc` | `RHIFormat DSVFormat = RHIFormat.Unknown` | `YamaEngine/RHI/RHICore.cs` | 911 |
| `DSVFormat` | `RHIPipelineStateDesc` | `RHIFormat DSVFormat = RHIFormat.Unknown` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 108 |
| `Data` | `StreamingTextureState` | `byte[] Data` | `YamaEngine/RHI/RHIResourceUploader.cs` | 645 |
| `DebugName` | `RHIBufferDesc` | `string? DebugName` | `YamaEngine/RHI/RHICore.cs` | 575 |
| `DebugName` | `RHITexture` | `virtual string DebugName` | `YamaEngine/RHI/RHIDevice.cs` | 42 |
| `DebugName` | `RHITextureDesc` | `string? DebugName` | `YamaEngine/RHI/RHICore.cs` | 644 |
| `DedicatedSystemMemory` | `RHIDevice` | `abstract ulong DedicatedSystemMemory` | `YamaEngine/RHI/RHIDevice.cs` | 440 |
| `DedicatedSystemMemory` | `RHIDeviceInfo` | `ulong DedicatedSystemMemory` | `YamaEngine/RHI/RHIMissingTypes.cs` | 187 |
| `DedicatedVideoMemory` | `RHIDevice` | `abstract ulong DedicatedVideoMemory` | `YamaEngine/RHI/RHIDevice.cs` | 439 |
| `DedicatedVideoMemory` | `RHIDeviceInfo` | `ulong DedicatedVideoMemory` | `YamaEngine/RHI/RHIMissingTypes.cs` | 186 |
| `Default` | `RHIBlendDesc` | `static RHIBlendDesc Default` | `YamaEngine/RHI/RHICore.cs` | 267 |
| `Default` | `RHIDepthDesc` | `static RHIDepthDesc Default` | `YamaEngine/RHI/RHICore.cs` | 415 |
| `Default` | `RHIDepthStencilDesc` | `static RHIDepthDesc Default` | `YamaEngine/RHI/RHICore.cs` | 349 |
| `Default` | `RHIDepthStencilOp` | `static RHIDepthStencilOp Default` | `YamaEngine/RHI/RHICore.cs` | 394 |
| `Default` | `RHIDepthStencilState` | `static RHIDepthStencilState Default` | `YamaEngine/RHI/RHIMissingTypes.cs` | 329 |
| `Default` | `RHIRasterizerDesc` | `static RHIRasterizerDesc Default` | `YamaEngine/RHI/RHICore.cs` | 441 |
| `Default` | `RHIRasterizerState` | `static RHIRasterizerState Default` | `YamaEngine/RHI/RHIMissingTypes.cs` | 299 |
| `DefaultReadbackBufferSize` | `RHIReadbackManager` | `const ulong DefaultReadbackBufferSize = 64 * 1024 * 1024` | `YamaEngine/RHI/RHIReadbackManager.cs` | 42 |
| `DefaultUploadBufferSize` | `RHICopyEngine` | `const ulong DefaultUploadBufferSize = 256 * 1024 * 1024` | `YamaEngine/RHI/RHICopyEngine.cs` | 38 |
| `Depth` | `RHIClearValue` | `float Depth` | `YamaEngine/RHI/RHICore.cs` | 674 |
| `Depth` | `RHIClearValueHelper` | `static RHIClearValue Depth(float depth = 1.0f, byte stencil = 0, RHIFormat fmt = RHIFormat.D32_Float)` | `YamaEngine/RHI/RHICore.cs` | 681 |
| `Depth` | `RHITexture` | `virtual int Depth` | `YamaEngine/RHI/RHIDevice.cs` | 35 |
| `Depth` | `RHITextureDesc` | `int Depth` | `YamaEngine/RHI/RHICore.cs` | 626 |
| `Depth` | `TextureCopyFootprint` | `int Depth` | `YamaEngine/RHI/RHICopyEngine.cs` | 756 |
| `Depth` | `TextureCopyFootprint` | `int Depth` | `YamaEngine/RHI/RHICopyEngine.cs` | 1262 |
| `DepthAttachment` | `RHIRenderPassDesc` | `RenderPassDepthAttachment DepthAttachment` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 473 |
| `DepthBias` | `RHIGraphicPipeDescriptor` | `int DepthBias` | `YamaEngine/RHI/RHIMissingTypes.cs` | 430 |
| `DepthBias` | `RHIGraphicsPipelineDesc` | `int DepthBias` | `YamaEngine/RHI/RHICore.cs` | 862 |
| `DepthBias` | `RHIPipelineStateDesc` | `int DepthBias = 0` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 85 |
| `DepthBias` | `RHIRasterizerDesc` | `int DepthBias` | `YamaEngine/RHI/RHICore.cs` | 433 |
| `DepthBias` | `RHIRasterizerState` | `int DepthBias` | `YamaEngine/RHI/RHIMissingTypes.cs` | 290 |
| `DepthBias` | `RHIRasterizerStateDesc` | `int DepthBias` | `YamaEngine/RHI/RHIMissingTypes.cs` | 391 |
| `DepthBiasClamp` | `RHIGraphicPipeDescriptor` | `float DepthBiasClamp` | `YamaEngine/RHI/RHIMissingTypes.cs` | 432 |
| `DepthBiasClamp` | `RHIGraphicsPipelineDesc` | `float DepthBiasClamp` | `YamaEngine/RHI/RHICore.cs` | 868 |
| `DepthBiasClamp` | `RHIPipelineStateDesc` | `float DepthBiasClamp = 0` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 86 |
| `DepthBiasClamp` | `RHIRasterizerDesc` | `float DepthBiasClamp` | `YamaEngine/RHI/RHICore.cs` | 434 |
| `DepthBiasClamp` | `RHIRasterizerState` | `float DepthBiasClamp` | `YamaEngine/RHI/RHIMissingTypes.cs` | 291 |
| `DepthBiasClamp` | `RHIRasterizerStateDesc` | `float DepthBiasClamp` | `YamaEngine/RHI/RHIMissingTypes.cs` | 392 |
| `DepthBiasSlopeScale` | `RHIGraphicPipeDescriptor` | `float DepthBiasSlopeScale` | `YamaEngine/RHI/RHIMissingTypes.cs` | 431 |
| `DepthClipEnable` | `RHIGraphicsPipelineDesc` | `bool DepthClipEnable = true` | `YamaEngine/RHI/RHICore.cs` | 887 |
| `DepthClipEnable` | `RHIPipelineStateDesc` | `bool DepthClipEnable = true` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 88 |
| `DepthClipEnable` | `RHIRasterizerDesc` | `bool DepthClipEnable` | `YamaEngine/RHI/RHICore.cs` | 436 |
| `DepthClipEnable` | `RHIRasterizerState` | `bool DepthClipEnable = true` | `YamaEngine/RHI/RHIMissingTypes.cs` | 293 |
| `DepthClipEnable` | `RHIRasterizerStateDesc` | `bool DepthClipEnable` | `YamaEngine/RHI/RHIMissingTypes.cs` | 394 |
| `DepthCompare` | `RHIGraphicPipeDescriptor` | `RHICompareFunction DepthCompare = RHICompareFunction.Less` | `YamaEngine/RHI/RHIMissingTypes.cs` | 426 |
| `DepthEnable` | `RHIDepthDesc` | `bool DepthEnable` | `YamaEngine/RHI/RHICore.cs` | 406 |
| `DepthEnable` | `RHIDepthStencilDesc` | `bool DepthEnable` | `YamaEngine/RHI/RHICore.cs` | 340 |
| `DepthEnable` | `RHIDepthStencilState` | `bool DepthEnable = true` | `YamaEngine/RHI/RHIMissingTypes.cs` | 322 |
| `DepthEnable` | `RHIDepthStencilStateDesc` | `bool DepthEnable = true` | `YamaEngine/RHI/RHIMissingTypes.cs` | 400 |
| `DepthEnable` | `RHIGraphicPipeDescriptor` | `bool DepthEnable = true` | `YamaEngine/RHI/RHIMissingTypes.cs` | 424 |
| `DepthEnable` | `RHIGraphicsPipelineDesc` | `bool DepthEnable = true` | `YamaEngine/RHI/RHICore.cs` | 878 |
| `DepthEnable` | `RHIPipelineStateDesc` | `bool DepthEnable = true` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 99 |
| `DepthFunc` | `RHIDepthDesc` | `RHIComparison DepthFunc` | `YamaEngine/RHI/RHICore.cs` | 408 |
| `DepthFunc` | `RHIDepthStencilDesc` | `RHIComparison DepthFunc` | `YamaEngine/RHI/RHICore.cs` | 342 |
| `DepthFunc` | `RHIDepthStencilState` | `RHIComparisonFunction DepthFunc = RHIComparisonFunction.Less` | `YamaEngine/RHI/RHIMissingTypes.cs` | 324 |
| `DepthFunc` | `RHIDepthStencilStateDesc` | `RHIComparisonFunction DepthFunc = RHIComparisonFunction.Less` | `YamaEngine/RHI/RHIMissingTypes.cs` | 402 |
| `DepthFunc` | `RHIGraphicsPipelineDesc` | `RHICompareFunction DepthFunc = RHICompareFunction.Less` | `YamaEngine/RHI/RHICore.cs` | 880 |
| `DepthFunc` | `RHIPipelineStateDesc` | `RHICompareFunction DepthFunc = RHICompareFunction.Less` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 101 |
| `DepthLoadOp` | `RenderPassDepthAttachment` | `RHILoadOp DepthLoadOp` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 555 |
| `DepthOnly` | `RHIRenderPassBuilder` | `static RHIRenderPassDesc DepthOnly(RHIResource depth, RHIFormat format,` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 361 |
| `DepthOrArraySize` | `RHITextureDesc` | `int DepthOrArraySize` | `YamaEngine/RHI/RHICore.cs` | 613 |
| `DepthRead` | `RHIDepthDesc` | `static RHIDepthDesc DepthRead` | `YamaEngine/RHI/RHICore.cs` | 423 |
| `DepthRead` | `RHIDepthStencilDesc` | `static RHIDepthDesc DepthRead` | `YamaEngine/RHI/RHICore.cs` | 369 |
| `DepthStencilFormat` | `RHIGraphicPipeDescriptor` | `RHIFormat DepthStencilFormat = RHIFormat.Unknown` | `YamaEngine/RHI/RHIMissingTypes.cs` | 419 |
| `DepthStencilFormat` | `RHIGraphicsPipelineDesc` | `RHIFormat DepthStencilFormat` | `YamaEngine/RHI/RHICore.cs` | 821 |
| `DepthStencilFormat` | `RHIPipelineStateDesc` | `RHIPixelFormat? DepthStencilFormat` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 126 |
| `DepthStencilState` | `RHIGraphicPipeDescriptor` | `RHIDepthStencilState DepthStencilState = RHIDepthStencilState.Default` | `YamaEngine/RHI/RHIMissingTypes.cs` | 421 |
| `DepthStencilState` | `RHIGraphicsPipelineDesc` | `RHIDepthDesc DepthStencilState = RHIDepthDesc.Default` | `YamaEngine/RHI/RHICore.cs` | 801 |
| `DepthStencilState` | `RHIMeshPipelineDesc` | `RHIDepthDesc DepthStencilState = RHIDepthDesc.Default` | `YamaEngine/RHI/RHICore.cs` | 908 |
| `DepthStencilState` | `RHIPipelineStateDesc` | `RHIDepthStencilState? DepthStencilState` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 120 |
| `DepthStoreOp` | `RenderPassDepthAttachment` | `RHIStoreOp DepthStoreOp` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 556 |
| `DepthWrite` | `RHIDepthDesc` | `static RHIDepthDesc DepthWrite` | `YamaEngine/RHI/RHICore.cs` | 424 |
| `DepthWrite` | `RHIDepthStencilDesc` | `static RHIDepthDesc DepthWrite` | `YamaEngine/RHI/RHICore.cs` | 377 |
| `DepthWrite` | `RHIGraphicPipeDescriptor` | `bool DepthWrite = true` | `YamaEngine/RHI/RHIMissingTypes.cs` | 425 |
| `DepthWriteEnable` | `RHIDepthDesc` | `bool DepthWriteEnable` | `YamaEngine/RHI/RHICore.cs` | 407 |
| `DepthWriteEnable` | `RHIDepthStencilDesc` | `bool DepthWriteEnable` | `YamaEngine/RHI/RHICore.cs` | 341 |
| `DepthWriteEnable` | `RHIDepthStencilState` | `bool DepthWriteEnable = true` | `YamaEngine/RHI/RHIMissingTypes.cs` | 323 |
| `DepthWriteEnable` | `RHIDepthStencilStateDesc` | `bool DepthWriteEnable = true` | `YamaEngine/RHI/RHIMissingTypes.cs` | 401 |
| `DepthWriteEnable` | `RHIGraphicsPipelineDesc` | `bool DepthWriteEnable = true` | `YamaEngine/RHI/RHICore.cs` | 879 |
| `DepthWriteEnable` | `RHIPipelineStateDesc` | `bool DepthWriteEnable = true` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 100 |
| `Dequeue` | `PriorityQueue` | `TElement Dequeue()` | `YamaEngine/RHI/RHIResourceUploader.cs` | 764 |
| `Desc` | `PipelineStateEntry` | `RHIPipelineStateDesc Desc = null!` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 233 |
| `Desc` | `RHIBuffer` | `virtual RHIBufferDesc? Desc` | `YamaEngine/RHI/RHIDevice.cs` | 28 |
| `Desc` | `RHIRenderPass` | `RHIRenderPassDesc Desc` | `YamaEngine/RHI/RHIMissingTypes.cs` | 239 |
| `Desc` | `RHISampler` | `RHISamplerDesc Desc` | `YamaEngine/RHI/RHICore.cs` | 1096 |
| `Desc` | `RenderPassSequence` | `RHIRenderPassDesc Desc` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 994 |
| `Description` | `RHIDeviceExtensionsVersion` | `const string Description = "YamaEngine RHI Device Extensions"` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 852 |
| `Descriptor` | `RHIRootParameter` | `RHIRootDescriptor? Descriptor` | `YamaEngine/RHI/RHICore.cs` | 994 |
| `DescriptorSize` | `RHIDescriptorHeap` | `virtual uint DescriptorSize` | `YamaEngine/RHI/RHIDevice.cs` | 54 |
| `DescriptorTable` | `RHIRootParameter` | `RHIRootDescriptorTable? DescriptorTable` | `YamaEngine/RHI/RHICore.cs` | 992 |
| `DestBlend` | `RHIRenderTargetBlend` | `RHIBlend DestBlend` | `YamaEngine/RHI/RHICore.cs` | 315 |
| `DestBlend` | `RHIRenderTargetBlendDesc` | `RHIBlendOp DestBlend` | `YamaEngine/RHI/RHIMissingTypes.cs` | 370 |
| `DestBlendAlpha` | `RHIRenderTargetBlend` | `RHIBlend DestBlendAlpha` | `YamaEngine/RHI/RHICore.cs` | 318 |
| `DestBlendAlpha` | `RHIRenderTargetBlendDesc` | `RHIBlendOp DestBlendAlpha` | `YamaEngine/RHI/RHIMissingTypes.cs` | 373 |
| `DestroyDeferred` | `RHIResourceTracker` | `void DestroyDeferred(RHIResource resource, ulong framesToWait = DefaultDeferredFrames)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 192 |
| `DestroyResource` | `RHIDevice` | `virtual void DestroyResource(RHIResource resource)` | `YamaEngine/RHI/RHIDevice.cs` | 658 |
| `DeviceName` | `RHIDeviceInfo` | `string DeviceName` | `YamaEngine/RHI/RHIMissingTypes.cs` | 183 |
| `Dimension` | `RHISRVDesc` | `RHIResourceDimension Dimension` | `YamaEngine/RHI/RHICore.cs` | 956 |
| `Dimension` | `RHITextureDesc` | `RHIResourceDimension Dimension` | `YamaEngine/RHI/RHICore.cs` | 609 |
| `Dimension` | `RHIUAVDesc` | `RHIResourceDimension Dimension` | `YamaEngine/RHI/RHICore.cs` | 971 |
| `Disabled` | `RHIDepthStencilState` | `static RHIDepthStencilState Disabled` | `YamaEngine/RHI/RHIMissingTypes.cs` | 333 |
| `Disabled` | `RHIRenderTargetBlend` | `static RHIRenderTargetBlend Disabled` | `YamaEngine/RHI/RHICore.cs` | 322 |
| `Dispatch` | `RHICommandList` | `virtual void Dispatch(uint groupCountX, uint groupCountY, uint groupCountZ)` | `YamaEngine/RHI/RHIDevice.cs` | 271 |
| `Dispatch` | `RHICommandList` | `virtual void Dispatch(int x, int y, int z)` | `YamaEngine/RHI/RHIDevice.cs` | 362 |
| `Dispatch` | `RHICommandListAdapter` | `void Dispatch(uint x, uint y, uint z)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 256 |
| `Dispatch` | `RHIDeviceImmediateExtensions` | `static void Dispatch(this RHIDevice d, int x, int y, int z)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 102 |
| `Dispatch` | `RHIDeviceImmediateExtensions` | `static void Dispatch(this RHIDevice d, uint x, uint y, uint z)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 104 |
| `DispatchIndirect` | `RHICommandList` | `abstract void DispatchIndirect(RHIBuffer argsBuffer, ulong argsOffset)` | `YamaEngine/RHI/RHIDevice.cs` | 272 |
| `DispatchMesh` | `RHICommandList` | `abstract void DispatchMesh(uint groupCountX, uint groupCountY, uint groupCountZ)` | `YamaEngine/RHI/RHIDevice.cs` | 270 |
| `DispatchMesh` | `RHICommandList` | `virtual void DispatchMesh(int x, int y, int z)` | `YamaEngine/RHI/RHIDevice.cs` | 361 |
| `DispatchMesh` | `RHIDeviceImmediateExtensions` | `static void DispatchMesh(this RHIDevice d, int x, int y, int z)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 106 |
| `DispatchMeshIndirect` | `RHIDeviceImmediateExtensions` | `static void DispatchMeshIndirect(this RHIDevice d, RHIBuffer args, ulong offset = 0)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 108 |
| `DispatchRays` | `RHIRayTracingCommandListExtensions` | `static void DispatchRays(this RHICommandList cmd,` | `YamaEngine/Rendering/RayTracingReflections.cs` | 210 |
| `Dispose` | `BarrierBatchScope` | `void Dispose()` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1089 |
| `Dispose` | `CopyCommandList` | `void Dispose()` | `YamaEngine/RHI/RHICopyEngine.cs` | 1117 |
| `Dispose` | `CopyCommandListPool` | `void Dispose()` | `YamaEngine/RHI/RHICopyEngine.cs` | 1039 |
| `Dispose` | `RHIBarrierTracker` | `void Dispose()` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 135 |
| `Dispose` | `RHICommandList` | `abstract void Dispose()` | `YamaEngine/RHI/RHIDevice.cs` | 429 |
| `Dispose` | `RHICommandQueue` | `abstract void Dispose()` | `YamaEngine/RHI/RHIDevice.cs` | 135 |
| `Dispose` | `RHIConstantBuffer` | `void Dispose()` | `YamaEngine/RHI/RHIMissingTypes.cs` | 511 |
| `Dispose` | `RHICopyEngine` | `void Dispose()` | `YamaEngine/RHI/RHICopyEngine.cs` | 96 |
| `Dispose` | `RHIDescriptorAllocator` | `void Dispose()` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 306 |
| `Dispose` | `RHIDescriptorHeap` | `abstract void Dispose()` | `YamaEngine/RHI/RHIDevice.cs` | 62 |
| `Dispose` | `RHIDevice` | `abstract void Dispose()` | `YamaEngine/RHI/RHIDevice.cs` | 613 |
| `Dispose` | `RHIEventScope` | `void Dispose()` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 842 |
| `Dispose` | `RHIFence` | `abstract void Dispose()` | `YamaEngine/RHI/RHIDevice.cs` | 98 |
| `Dispose` | `RHIFrameDescriptorAllocator` | `void Dispose()` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 440 |
| `Dispose` | `RHIMesh` | `void Dispose()` | `YamaEngine/RHI/RHIMissingTypes.cs` | 541 |
| `Dispose` | `RHIPipeline` | `void Dispose()` | `YamaEngine/RHI/RHICore.cs` | 1089 |
| `Dispose` | `RHIPipelineState` | `abstract void Dispose()` | `YamaEngine/RHI/RHIDevice.cs` | 84 |
| `Dispose` | `RHIPipelineStateManager` | `void Dispose()` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 443 |
| `Dispose` | `RHIReadbackManager` | `void Dispose()` | `YamaEngine/RHI/RHIReadbackManager.cs` | 186 |
| `Dispose` | `RHIRenderPassExecutor` | `void Dispose()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 830 |
| `Dispose` | `RHIResource` | `abstract void Dispose()` | `YamaEngine/RHI/RHIDevice.cs` | 20 |
| `Dispose` | `RHIResourceLifetimeExtensions` | `void Dispose()` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 633 |
| `Dispose` | `RHIResourceLoader` | `void Dispose()` | `YamaEngine/RHI/RHIResourceUploader.cs` | 908 |
| `Dispose` | `RHIResourceMonitor` | `void Dispose()` | `YamaEngine/RHI/RHIResourceTracker.cs` | 456 |
| `Dispose` | `RHIResourcePool` | `void Dispose()` | `YamaEngine/RHI/RHIResourceTracker.cs` | 543 |
| `Dispose` | `RHIResourceSet` | `void Dispose()` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 788 |
| `Dispose` | `RHIResourceTracker` | `void Dispose()` | `YamaEngine/RHI/RHIResourceTracker.cs` | 340 |
| `Dispose` | `RHIResourceUploader` | `void Dispose()` | `YamaEngine/RHI/RHIResourceUploader.cs` | 107 |
| `Dispose` | `RHIRootSignature` | `abstract void Dispose()` | `YamaEngine/RHI/RHIDevice.cs` | 73 |
| `Dispose` | `RHISampler` | `void Dispose()` | `YamaEngine/RHI/RHICore.cs` | 1097 |
| `Dispose` | `RHIShaderBindingTable` | `void Dispose()` | `YamaEngine/Rendering/RayTracingReflections.cs` | 186 |
| `Dispose` | `RHIShaderResourceView` | `void Dispose()` | `YamaEngine/RHI/RHIMissingTypes.cs` | 518 |
| `Dispose` | `RHISwapChain` | `abstract void Dispose()` | `YamaEngine/RHI/RHIDevice.cs` | 120 |
| `Dispose` | `RHITimerQuery` | `void Dispose()` | `YamaEngine/RHI/RHIMissingTypes.cs` | 262 |
| `Dispose` | `RHITimestampQueryHeap` | `void Dispose()` | `YamaEngine/RHI/RHIMissingTypes.cs` | 270 |
| `Dispose` | `ReadbackFrameBuffer` | `void Dispose()` | `YamaEngine/RHI/RHIReadbackManager.cs` | 745 |
| `Dispose` | `RenderPassScope` | `void Dispose()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 866 |
| `Dispose` | `RenderPassSequence` | `void Dispose()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 987 |
| `Dispose` | `UploadAllocation` | `void Dispose()` | `YamaEngine/RHI/RHICopyEngine.cs` | 977 |
| `Dispose` | `UploadRingBuffer` | `void Dispose()` | `YamaEngine/RHI/RHICopyEngine.cs` | 950 |
| `DomainShader` | `RHIGraphicPipeDescriptor` | `RHIShader? DomainShader` | `YamaEngine/RHI/RHIMissingTypes.cs` | 414 |
| `DomainShader` | `RHIGraphicsPipelineDesc` | `RHIShader? DomainShader` | `YamaEngine/RHI/RHICore.cs` | 835 |
| `DomainShader` | `RHIPipelineStateDesc` | `RHIShader? DomainShader` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 71 |
| `Draw` | `RHICommandList` | `virtual void Draw(uint vertexCount, uint instanceCount = 1)` | `YamaEngine/RHI/RHIDevice.cs` | 219 |
| `Draw` | `RHICommandListAdapter` | `void Draw(uint vertexCount, uint instanceCount = 1)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 254 |
| `DrawIndexed` | `RHICommandList` | `virtual void DrawIndexed(uint indexCount, uint instanceCount = 1, uint indexOffset = 0, int baseVertex = 0)` | `YamaEngine/RHI/RHIDevice.cs` | 220 |
| `DrawIndexed` | `RHICommandList` | `virtual void DrawIndexed(int indexCount, int instanceCount, int startIndex, int baseVertex, int startInstance)` | `YamaEngine/RHI/RHIDevice.cs` | 222 |
| `DrawIndexed` | `RHICommandListAdapter` | `void DrawIndexed(uint indexCount, uint instanceCount = 1)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 255 |
| `DrawIndexed` | `RHIDeviceImmediateExtensions` | `static void DrawIndexed(this RHIDevice d, uint count, uint instanceCount = 1)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 110 |
| `DrawIndexed` | `RHIDeviceImmediateExtensions` | `static void DrawIndexed(this RHIDevice d, int count, int instanceCount = 1)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 112 |
| `DrawIndexed` | `RHIDeviceImmediateExtensions` | `static void DrawIndexed(this RHIDevice d, int count, int instanceCount, int startIndex, int baseVertex, int startInstance)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 115 |
| `DrawIndexedInstanced` | `RHICommandList` | `abstract void DrawIndexedInstanced(uint indexCountPerInstance, uint instanceCount, uint startIndex, int baseVertex, uint startInstance)` | `YamaEngine/RHI/RHIDevice.cs` | 268 |
| `DrawIndexedInstanced` | `RHICommandList` | `virtual void DrawIndexedInstanced(int indexCountPerInstance, int instanceCount, int startIndex, int baseVertex, int startInstance)` | `YamaEngine/RHI/RHIDevice.cs` | 357 |
| `DrawIndexedInstanced` | `RHICommandList` | `virtual void DrawIndexedInstanced(uint indexCountPerInstance, uint instanceCount, uint startIndex, uint baseVertex, uint startInstance)` | `YamaEngine/RHI/RHIDevice.cs` | 359 |
| `DrawIndexedInstancedIndirect` | `RHICommandList` | `abstract void DrawIndexedInstancedIndirect(RHIBuffer argsBuffer, ulong argsOffset)` | `YamaEngine/RHI/RHIDevice.cs` | 269 |
| `DrawInstanced` | `RHICommandList` | `abstract void DrawInstanced(uint vertexCountPerInstance, uint instanceCount, uint startVertex, uint startInstance)` | `YamaEngine/RHI/RHIDevice.cs` | 267 |
| `DrawInstanced` | `RHICommandList` | `virtual void DrawInstanced(int vertexCountPerInstance, int instanceCount, int startVertex, int startInstance)` | `YamaEngine/RHI/RHIDevice.cs` | 355 |
| `DriverVersion` | `RHIDeviceInfo` | `string DriverVersion` | `YamaEngine/RHI/RHIMissingTypes.cs` | 189 |
| `DstArraySlice` | `RHICopyEngine` | `int DstMip, DstArraySlice` | `YamaEngine/RHI/RHICopyEngine.cs` | 739 |
| `DstArraySlice` | `StreamingTextureState` | `int DstArraySlice` | `YamaEngine/RHI/RHIResourceUploader.cs` | 644 |
| `DstMip` | `StreamingTextureState` | `int DstMip` | `YamaEngine/RHI/RHIResourceUploader.cs` | 643 |
| `DstOffset` | `RHICopyEngine` | `ulong DstOffset` | `YamaEngine/RHI/RHICopyEngine.cs` | 735 |
| `DstOffset` | `StreamingTextureState` | `ulong DstOffset` | `YamaEngine/RHI/RHIResourceUploader.cs` | 642 |
| `DstResource` | `RHICopyEngine` | `RHIResource DstResource` | `YamaEngine/RHI/RHICopyEngine.cs` | 732 |
| `DstResource` | `StreamingTextureState` | `RHIResource DstResource` | `YamaEngine/RHI/RHIResourceUploader.cs` | 641 |
| `DumpLeaks` | `RHIResourceTracker` | `void DumpLeaks(System.IO.TextWriter writer)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 303 |
| `EdgeCount` | `PassDependencyGraph` | `int EdgeCount` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 1010 |
| `ElapsedMilliseconds` | `RHITimerQuery` | `double ElapsedMilliseconds` | `YamaEngine/RHI/RHIMissingTypes.cs` | 261 |
| `EnableAutoDecay` | `RHIBarrierTracker` | `bool EnableAutoDecay` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 98 |
| `EnableBarrierMerging` | `RHIBarrierTracker` | `bool EnableBarrierMerging` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 101 |
| `EnableDebugLayer` | `RHIDeviceDescriptor` | `bool EnableDebugLayer` | `YamaEngine/RHI/RHIDevice.cs` | 753 |
| `EnableImplicitPromotion` | `RHIBarrierTracker` | `bool EnableImplicitPromotion` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 95 |
| `Enabled` | `BarrierValidator` | `bool Enabled` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1176 |
| `End` | `RHIRenderPassExecutor` | `void End()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 696 |
| `EndBatch` | `RHIBarrierTracker` | `void EndBatch(IRHICommandList cmdList)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 607 |
| `EndDebugEvent` | `RHICommandList` | `virtual void EndDebugEvent()` | `YamaEngine/RHI/RHIDevice.cs` | 217 |
| `EndEvent` | `RHIDebugExtensions` | `static void EndEvent(this RHICommandList cmd)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 821 |
| `EndFrame` | `RHIBarrierTracker` | `void EndFrame(IRHICommandList cmdList)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 191 |
| `EndFrame` | `RHICopyEngine` | `void EndFrame()` | `YamaEngine/RHI/RHICopyEngine.cs` | 132 |
| `EndFrame` | `RHIReadbackManager` | `void EndFrame()` | `YamaEngine/RHI/RHIReadbackManager.cs` | 223 |
| `EndFrame` | `RHIResourceUploader` | `void EndFrame()` | `YamaEngine/RHI/RHIResourceUploader.cs` | 142 |
| `EndFrame` | `UploadRingBuffer` | `void EndFrame()` | `YamaEngine/RHI/RHICopyEngine.cs` | 899 |
| `EndRenderPass` | `RHICommandListAdapter` | `void EndRenderPass()` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 263 |
| `EndSplitBarrier` | `ResourceStateInfo` | `void EndSplitBarrier(RHIResource resource, RHIResourceState targetState)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1004 |
| `Enqueue` | `PriorityQueue` | `void Enqueue(TElement element, TPriority priority)` | `YamaEngine/RHI/RHIResourceUploader.cs` | 750 |
| `EnqueueFrame` | `StreamingTextureState` | `ulong EnqueueFrame` | `YamaEngine/RHI/RHIResourceUploader.cs` | 650 |
| `EntryPoint` | `RHIShaderBytecode` | `string EntryPoint` | `YamaEngine/RHI/RHICore.cs` | 746 |
| `EntryPoint` | `RHIShaderDesc` | `string EntryPoint` | `YamaEngine/RHI/RHIMissingTypes.cs` | 249 |
| `Equals` | `RHIDescriptorHandle` | `bool Equals(RHIDescriptorHandle other)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 66 |
| `Equals` | `RHIDescriptorHandle` | `override bool Equals(object obj)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 67 |
| `Equals` | `RHIDescriptorTable` | `bool Equals(RHIDescriptorTable other)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 85 |
| `Equals` | `RHIDescriptorTable` | `override bool Equals(object obj)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 86 |
| `Equals` | `RHIPipelineStateKey` | `bool Equals(RHIPipelineStateKey other)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 34 |
| `Equals` | `RHIPipelineStateKey` | `override bool Equals(object? obj)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 35 |
| `Errors` | `BarrierValidator` | `IReadOnlyList<string> Errors` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1186 |
| `EstimateBufferSize` | `RHIResourceSizeEstimator` | `static ulong EstimateBufferSize(RHIBufferDesc desc)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 360 |
| `EstimatePipelineSize` | `RHIResourceSizeEstimator` | `static ulong EstimatePipelineSize()` | `YamaEngine/RHI/RHIResourceTracker.cs` | 386 |
| `EstimateSamplerSize` | `RHIResourceSizeEstimator` | `static ulong EstimateSamplerSize()` | `YamaEngine/RHI/RHIResourceTracker.cs` | 379 |
| `EstimateShaderSize` | `RHIResourceSizeEstimator` | `static ulong EstimateShaderSize(RHIShaderDesc desc)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 382 |
| `EstimateTextureSize` | `RHIResourceSizeEstimator` | `static ulong EstimateTextureSize(RHITextureDesc desc)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 363 |
| `EstimatedSize` | `RHIResourceEntry` | `ulong EstimatedSize` | `YamaEngine/RHI/RHIResourceTracker.cs` | 62 |
| `EstimatedTotalMemory` | `ResourceTrackerStats` | `ulong EstimatedTotalMemory` | `YamaEngine/RHI/RHIResourceTracker.cs` | 79 |
| `EventScope` | `RHIDebugExtensions` | `static RHIEventScope EventScope(this RHICommandList cmd, string name)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 827 |
| `EvictUnused` | `RHIPipelineStateManager` | `void EvictUnused(long maxIdleFrames)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 370 |
| `EvictedCount` | `PipelineStateManagerStats` | `int EvictedCount` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 49 |
| `EvictedCount` | `ReadbackStats` | `int EvictedCount` | `YamaEngine/RHI/RHIReadbackManager.cs` | 833 |
| `Execute` | `CopyCommandList` | `void Execute()` | `YamaEngine/RHI/RHICopyEngine.cs` | 1083 |
| `Execute` | `RHICommandList` | `virtual void Execute()` | `YamaEngine/RHI/RHIDevice.cs` | 230 |
| `Execute` | `RenderPassSequence` | `void Execute(IRHICommandList cmdList)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 944 |
| `ExecuteCommandList` | `RHIDeviceImmediateExtensions` | `static void ExecuteCommandList(this RHIDevice d, RHICommandList cmd)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 218 |
| `ExecuteCommandList` | `RHIDeviceImmediateExtensions` | `static void ExecuteCommandList(this RHIDevice d, IRHICommandList cmdList, RHIQueueType type)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 230 |
| `ExecuteCommandLists` | `RHICommandQueue` | `abstract void ExecuteCommandLists(params RHICommandList[] commandLists)` | `YamaEngine/RHI/RHIDevice.cs` | 131 |
| `ExecuteIndirect` | `RHICommandList` | `virtual void ExecuteIndirect(RHIBuffer argsBuffer, ulong argsOffset)` | `YamaEngine/RHI/RHIDevice.cs` | 252 |
| `ExportName` | `RHISBTEntry` | `string ExportName` | `YamaEngine/Rendering/RayTracingReflections.cs` | 158 |
| `FailedCount` | `ReadbackStats` | `int FailedCount` | `YamaEngine/RHI/RHIReadbackManager.cs` | 832 |
| `FillMode` | `RHIGraphicsPipelineDesc` | `RHIFillMode FillMode` | `YamaEngine/RHI/RHICore.cs` | 850 |
| `FillMode` | `RHIPipelineStateDesc` | `RHIFillMode FillMode = RHIFillMode.Solid` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 82 |
| `FillMode` | `RHIRasterizerDesc` | `RHIFillMode FillMode` | `YamaEngine/RHI/RHICore.cs` | 430 |
| `FillMode` | `RHIRasterizerState` | `RHIFillMode FillMode = RHIFillMode.Solid` | `YamaEngine/RHI/RHIMissingTypes.cs` | 289 |
| `FillMode` | `RHIRasterizerStateDesc` | `RHIFillMode FillMode` | `YamaEngine/RHI/RHIMissingTypes.cs` | 390 |
| `Filter` | `RHISamplerDesc` | `RHIFilter Filter` | `YamaEngine/RHI/RHICore.cs` | 474 |
| `FinalState` | `RenderPassColorAttachment` | `RHIResourceState FinalState` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 545 |
| `FinalState` | `RenderPassDepthAttachment` | `RHIResourceState FinalState` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 562 |
| `FindEntry` | `RHIResourceTracker` | `RHIResourceEntry FindEntry(RHIResource resource)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 280 |
| `FinishRenderTarget` | `BarrierTrackerExtensions` | `static void FinishRenderTarget(this RHIBarrierTracker tracker,` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1138 |
| `First2DArraySlice` | `RHISRVDesc` | `uint First2DArraySlice` | `YamaEngine/RHI/RHICore.cs` | 960 |
| `FirstArraySlice` | `RHIDSVDesc` | `int FirstArraySlice` | `YamaEngine/RHI/RHIMissingTypes.cs` | 529 |
| `FirstArraySlice` | `RHIUAVDesc` | `uint FirstArraySlice` | `YamaEngine/RHI/RHICore.cs` | 975 |
| `FirstElement` | `RHISRVDesc` | `uint FirstElement` | `YamaEngine/RHI/RHICore.cs` | 958 |
| `FirstElement` | `RHIUAVDesc` | `uint FirstElement` | `YamaEngine/RHI/RHICore.cs` | 972 |
| `Flags` | `RHIBufferDesc` | `RHIBufferFlags Flags` | `YamaEngine/RHI/RHICore.cs` | 557 |
| `Flags` | `RHIRootSignatureDesc` | `RHIRootSignatureFlags Flags = RHIRootSignatureFlags.None` | `YamaEngine/RHI/RHICore.cs` | 1033 |
| `Flags` | `RHITextureDesc` | `RHITextureFlags Flags` | `YamaEngine/RHI/RHICore.cs` | 617 |
| `Flush` | `RHIBarrierTracker` | `void Flush(IRHICommandList cmdList)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 629 |
| `Flush` | `RHICommandQueue` | `abstract void Flush()` | `YamaEngine/RHI/RHIDevice.cs` | 134 |
| `Flush` | `RHICopyEngine` | `void Flush()` | `YamaEngine/RHI/RHICopyEngine.cs` | 515 |
| `Format` | `RHIBufferDesc` | `RHIFormat Format` | `YamaEngine/RHI/RHICore.cs` | 555 |
| `Format` | `RHIClearValue` | `RHIFormat Format` | `YamaEngine/RHI/RHICore.cs` | 672 |
| `Format` | `RHICopyEngine` | `RHIFormat Format` | `YamaEngine/RHI/RHICopyEngine.cs` | 741 |
| `Format` | `RHIDSVDesc` | `RHIFormat Format` | `YamaEngine/RHI/RHIMissingTypes.cs` | 527 |
| `Format` | `RHIDepthStencilView` | `RHIFormat Format` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 1093 |
| `Format` | `RHIInputElement` | `RHIFormat Format` | `YamaEngine/RHI/RHICore.cs` | 765 |
| `Format` | `RHIInputLayoutDesc` | `RHIPixelFormat Format` | `YamaEngine/RHI/RHIMissingTypes.cs` | 354 |
| `Format` | `RHIRenderTargetView` | `RHIFormat Format` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 1086 |
| `Format` | `RHISRVDesc` | `RHIFormat Format` | `YamaEngine/RHI/RHICore.cs` | 955 |
| `Format` | `RHIShaderResourceView` | `RHIFormat Format` | `YamaEngine/RHI/RHIMissingTypes.cs` | 517 |
| `Format` | `RHISwapChain` | `virtual RHIFormat Format` | `YamaEngine/RHI/RHIDevice.cs` | 109 |
| `Format` | `RHISwapChainDesc` | `RHIFormat Format` | `YamaEngine/RHI/RHICore.cs` | 1060 |
| `Format` | `RHITexture` | `virtual RHIFormat Format` | `YamaEngine/RHI/RHIDevice.cs` | 37 |
| `Format` | `RHITextureDesc` | `RHIFormat Format` | `YamaEngine/RHI/RHICore.cs` | 610 |
| `Format` | `RHIUAVDesc` | `RHIFormat Format` | `YamaEngine/RHI/RHICore.cs` | 970 |
| `Format` | `ReadbackAllocation` | `RHIFormat Format` | `YamaEngine/RHI/RHIReadbackManager.cs` | 761 |
| `Format` | `ReadbackResult` | `RHIFormat Format` | `YamaEngine/RHI/RHIReadbackManager.cs` | 776 |
| `Format` | `ReadbackType` | `RHIFormat Format` | `YamaEngine/RHI/RHIReadbackManager.cs` | 633 |
| `Format` | `RenderPassColorAttachment` | `RHIFormat Format` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 538 |
| `Format` | `RenderPassDepthAttachment` | `RHIFormat Format` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 554 |
| `Format` | `StreamingTextureState` | `RHIFormat Format` | `YamaEngine/RHI/RHIResourceUploader.cs` | 648 |
| `Format` | `TextureCopyFootprint` | `RHIFormat Format` | `YamaEngine/RHI/RHICopyEngine.cs` | 757 |
| `Format` | `TextureCopyFootprint` | `RHIFormat Format` | `YamaEngine/RHI/RHICopyEngine.cs` | 1263 |
| `FormatBytes` | `RHICopyEngineUtil` | `static string FormatBytes(ulong bytes)` | `YamaEngine/RHI/RHICopyEngine.cs` | 1231 |
| `FormatBytesInternal` | `RHICopyEngineInternal` | `static string FormatBytesInternal(ulong bytes)` | `YamaEngine/RHI/RHICopyEngine.cs` | 1215 |
| `FormatBytesInternal` | `RHICopyEngineUtil` | `static string FormatBytesInternal(ulong bytes)` | `YamaEngine/RHI/RHICopyEngine.cs` | 1234 |
| `FormatBytesStatic` | `RHICopyEngineUtil` | `static string FormatBytesStatic(ulong bytes)` | `YamaEngine/RHI/RHICopyEngine.cs` | 1223 |
| `Frame` | `UploadAllocation` | `ulong Frame` | `YamaEngine/RHI/RHICopyEngine.cs` | 963 |
| `FrameUploadBudget` | `RHIResourceUploader` | `ulong FrameUploadBudget` | `YamaEngine/RHI/RHIResourceUploader.cs` | 58 |
| `Free` | `DescriptorHeap` | `void Free(RHIDescriptorHandle handle)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 170 |
| `Free` | `RHIDescriptorAllocator` | `void Free(RHIDescriptorHandle handle)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 253 |
| `Free` | `RHIDescriptorHeap` | `abstract void Free(RHIDescriptorHandle handle)` | `YamaEngine/RHI/RHIDevice.cs` | 61 |
| `FreeCount` | `DescriptorHeap` | `int FreeCount` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 130 |
| `FreeCount` | `RHIResourcePool` | `int FreeCount(TKey key)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 519 |
| `FrontCounterClockwise` | `RHIGraphicsPipelineDesc` | `bool FrontCounterClockwise = true` | `YamaEngine/RHI/RHICore.cs` | 884 |
| `FrontCounterClockwise` | `RHIPipelineStateDesc` | `bool FrontCounterClockwise = true` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 84 |
| `FrontCounterClockwise` | `RHIRasterizerDesc` | `bool FrontCounterClockwise` | `YamaEngine/RHI/RHICore.cs` | 432 |
| `FrontCounterClockwise` | `RHIRasterizerState` | `bool FrontCounterClockwise = true` | `YamaEngine/RHI/RHIMissingTypes.cs` | 295 |
| `FrontFace` | `RHIDepthDesc` | `RHIDepthStencilOp FrontFace` | `YamaEngine/RHI/RHICore.cs` | 412 |
| `FrontFace` | `RHIDepthStencilDesc` | `RHIDepthStencilOp FrontFace` | `YamaEngine/RHI/RHICore.cs` | 346 |
| `FrontFace` | `RHIDepthStencilState` | `RHIStencilOpDesc FrontFace` | `YamaEngine/RHI/RHIMissingTypes.cs` | 326 |
| `FrontFace` | `RHIGraphicsPipelineDesc` | `RHIStencilOpDesc FrontFace` | `YamaEngine/RHI/RHICore.cs` | 882 |
| `FrontFace` | `RHIPipelineStateDesc` | `RHIStencilOpDesc FrontFace` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 103 |
| `GPUValidationLevel` | `RHIDeviceDescriptor` | `int GPUValidationLevel` | `YamaEngine/RHI/RHIDevice.cs` | 755 |
| `GenerateDefaultName` | `RHIResourceNaming` | `static string GenerateDefaultName(RHIResourceCategory category, string suffix = null)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 397 |
| `GenerateMipmaps` | `RHIResourceUploader` | `void GenerateMipmaps(RHIResource texture, int baseWidth, int baseHeight,` | `YamaEngine/RHI/RHIResourceUploader.cs` | 393 |
| `GenerateMips` | `RHICommandList` | `virtual void GenerateMips(RHITexture texture)` | `YamaEngine/RHI/RHIDevice.cs` | 234 |
| `GenerateReport` | `BarrierHistoryLogger` | `string GenerateReport(int maxEntries = 50)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1382 |
| `GenerateReport` | `BarrierOptimizationAnalyzer` | `string GenerateReport()` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1540 |
| `GenerateReport` | `RHIBarrierTracker` | `string GenerateReport()` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 860 |
| `GenerateReport` | `RHICopyEngine` | `string GenerateReport()` | `YamaEngine/RHI/RHICopyEngine.cs` | 677 |
| `GenerateReport` | `RHIReadbackManager` | `string GenerateReport()` | `YamaEngine/RHI/RHIReadbackManager.cs` | 576 |
| `GenerateReport` | `StreamingTextureState` | `string GenerateReport()` | `YamaEngine/RHI/RHIResourceUploader.cs` | 588 |
| `GeometryShader` | `RHIGraphicPipeDescriptor` | `RHIShader? GeometryShader` | `YamaEngine/RHI/RHIMissingTypes.cs` | 412 |
| `GeometryShader` | `RHIGraphicsPipelineDesc` | `RHIShader? GeometryShader` | `YamaEngine/RHI/RHICore.cs` | 833 |
| `GeometryShader` | `RHIPipelineStateDesc` | `RHIShader? GeometryShader` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 69 |
| `GeometryType` | `RHIHitGroupDesc` | `RHIRayTracingGeometryType GeometryType` | `YamaEngine/Rendering/RayTracingReflections.cs` | 65 |
| `GetAllEntries` | `RHIResourceTracker` | `List<RHIResourceEntry> GetAllEntries()` | `YamaEngine/RHI/RHIResourceTracker.cs` | 325 |
| `GetAllResourceStates` | `RHIBarrierTracker` | `List<ResourceStateInfo> GetAllResourceStates()` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 813 |
| `GetAndRemoveResult` | `RHIReadbackManager` | `ReadbackResult GetAndRemoveResult(long requestId)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 341 |
| `GetBackBuffer` | `RHISwapChain` | `abstract RHITexture GetBackBuffer(int index)` | `YamaEngine/RHI/RHIDevice.cs` | 114 |
| `GetBackBufferRTV` | `RHISwapChain` | `abstract RHIDescriptorHandle GetBackBufferRTV(int index)` | `YamaEngine/RHI/RHIDevice.cs` | 115 |
| `GetBackend` | `RHIDevice` | `virtual RHIBackendType GetBackend()` | `YamaEngine/RHI/RHIDevice.cs` | 680 |
| `GetBackendName` | `RHIDeviceInfoExtensions` | `static string GetBackendName(this RHIDevice device)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 749 |
| `GetByResource` | `BarrierHistoryLogger` | `List<(RHIBarrierTracker.RHIBarrier barrier, ulong frame)> GetByResource(RHIResource resource, int maxResults = 100)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1352 |
| `GetCacheStats` | `RHIRenderPassBuilder` | `static string GetCacheStats()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 419 |
| `GetCapabilities` | `RHIDeviceQueryExtensions` | `static RHIDeviceCapabilities GetCapabilities(this RHIDevice device)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 650 |
| `GetCapabilities2` | `RHIDeviceImmediateExtensions` | `static RHIDeviceCapabilities GetCapabilities2(this RHIDevice d)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 154 |
| `GetCommandQueue` | `RHIDevice` | `abstract RHICommandQueue GetCommandQueue(RHIQueueType type)` | `YamaEngine/RHI/RHIDevice.cs` | 469 |
| `GetCompletedAllocations` | `ReadbackFrameBuffer` | `List<ReadbackAllocation> GetCompletedAllocations(ulong currentFrame)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 717 |
| `GetCurrentBackBuffer` | `RHISwapChain` | `abstract RHITexture GetCurrentBackBuffer()` | `YamaEngine/RHI/RHIDevice.cs` | 116 |
| `GetCurrentBackBufferRTV` | `RHISwapChain` | `abstract RHIDescriptorHandle GetCurrentBackBufferRTV()` | `YamaEngine/RHI/RHIDevice.cs` | 117 |
| `GetDeviceInfo` | `RHIDevice` | `virtual RHIDeviceInfo GetDeviceInfo()` | `YamaEngine/RHI/RHIDevice.cs` | 667 |
| `GetDeviceInfoString` | `RHIDeviceInfoExtensions` | `static string GetDeviceInfoString(this RHIDevice device)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 739 |
| `GetEntry` | `RHIResourceTracker` | `RHIResourceEntry GetEntry(ulong id)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 294 |
| `GetFormatProperties` | `RHIDeviceQueryExtensions` | `static RHIFormatProperties GetFormatProperties(this RHIDevice device, RHIFormat format)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 680 |
| `GetHashCode` | `RHIDescriptorHandle` | `override int GetHashCode()` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 68 |
| `GetHashCode` | `RHIDescriptorTable` | `override int GetHashCode()` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 87 |
| `GetHashCode` | `RHIPipelineStateKey` | `override int GetHashCode()` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 36 |
| `GetHistory` | `RHIResourceMonitor` | `ResourceTrackerStats[] GetHistory()` | `YamaEngine/RHI/RHIResourceTracker.cs` | 451 |
| `GetLoadState` | `RHIResourceLoader` | `LoadState GetLoadState(string path)` | `YamaEngine/RHI/RHIResourceUploader.cs` | 892 |
| `GetMaxBufferBindings` | `RHIDevice` | `virtual int GetMaxBufferBindings()` | `YamaEngine/RHI/RHIDevice.cs` | 687 |
| `GetMaxComputeWorkgroupSize` | `RHIDevice` | `virtual int GetMaxComputeWorkgroupSize()` | `YamaEngine/RHI/RHIDevice.cs` | 698 |
| `GetMaxComputeWorkgroupX` | `RHIDevice` | `virtual int GetMaxComputeWorkgroupX()` | `YamaEngine/RHI/RHIDevice.cs` | 695 |
| `GetMaxComputeWorkgroupY` | `RHIDevice` | `virtual int GetMaxComputeWorkgroupY()` | `YamaEngine/RHI/RHIDevice.cs` | 696 |
| `GetMaxComputeWorkgroupZ` | `RHIDevice` | `virtual int GetMaxComputeWorkgroupZ()` | `YamaEngine/RHI/RHIDevice.cs` | 697 |
| `GetMaxSamplerBindings` | `RHIDevice` | `virtual int GetMaxSamplerBindings()` | `YamaEngine/RHI/RHIDevice.cs` | 688 |
| `GetMaxStorageBufferSize` | `RHIDevice` | `virtual long GetMaxStorageBufferSize()` | `YamaEngine/RHI/RHIDevice.cs` | 691 |
| `GetMaxTextureArrayLayers` | `RHIDevice` | `virtual int GetMaxTextureArrayLayers()` | `YamaEngine/RHI/RHIDevice.cs` | 686 |
| `GetMaxTextureSize2D` | `RHIDevice` | `virtual int GetMaxTextureSize2D()` | `YamaEngine/RHI/RHIDevice.cs` | 683 |
| `GetMaxTextureSize3D` | `RHIDevice` | `virtual int GetMaxTextureSize3D()` | `YamaEngine/RHI/RHIDevice.cs` | 684 |
| `GetMaxTextureSizeCube` | `RHIDevice` | `virtual int GetMaxTextureSizeCube()` | `YamaEngine/RHI/RHIDevice.cs` | 685 |
| `GetMaxUAVBindings` | `RHIDevice` | `virtual int GetMaxUAVBindings()` | `YamaEngine/RHI/RHIDevice.cs` | 689 |
| `GetMaxUniformBufferSize` | `RHIDevice` | `virtual long GetMaxUniformBufferSize()` | `YamaEngine/RHI/RHIDevice.cs` | 690 |
| `GetOrCreate` | `RHIPipelineStateManager` | `RHIPipeline GetOrCreate(RHIPipelineStateDesc desc)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 264 |
| `GetOrCreateSampler` | `RHIDevice` | `virtual RHIDescriptorHandle GetOrCreateSampler(RHISamplerDesc desc)` | `YamaEngine/RHI/RHIDevice.cs` | 549 |
| `GetRecent` | `BarrierHistoryLogger` | `List<(RHIBarrierTracker.RHIBarrier barrier, ulong frame)> GetRecent(int n)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1335 |
| `GetReport` | `BarrierValidator` | `string GetReport()` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1267 |
| `GetResult` | `RHIReadbackManager` | `ReadbackResult GetResult(long requestId)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 328 |
| `GetResultData` | `RHIReadbackManager` | `byte[] GetResultData(long requestId)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 357 |
| `GetShaderIdentifier` | `RHIRayTracingPipeline` | `abstract byte[] GetShaderIdentifier(string exportName)` | `YamaEngine/Rendering/RayTracingReflections.cs` | 111 |
| `GetState` | `RHIBarrierTracker` | `RHIResourceState GetState(RHIResource resource)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 259 |
| `GetStats` | `RHIDescriptorAllocator` | `DescriptorAllocatorStats GetStats()` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 304 |
| `GetStats` | `RHIResourceTracker` | `ResourceTrackerStats GetStats()` | `YamaEngine/RHI/RHIResourceTracker.cs` | 322 |
| `GetStatus` | `ReadbackFrameBuffer` | `string GetStatus()` | `YamaEngine/RHI/RHIReadbackManager.cs` | 732 |
| `GetStatus` | `UploadRingBuffer` | `string GetStatus()` | `YamaEngine/RHI/RHICopyEngine.cs` | 941 |
| `GetStorageBufferAlignment` | `RHIDevice` | `virtual int GetStorageBufferAlignment()` | `YamaEngine/RHI/RHIDevice.cs` | 693 |
| `GetStreamingState` | `StreamingTextureState` | `StreamingTextureState? GetStreamingState(RHIResource texture)` | `YamaEngine/RHI/RHIResourceUploader.cs` | 520 |
| `GetSubresourceState` | `RHIBarrierTracker` | `RHIResourceState GetSubresourceState(RHIResource resource, int subresource)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 269 |
| `GetTexelBufferAlignment` | `RHIDevice` | `virtual int GetTexelBufferAlignment()` | `YamaEngine/RHI/RHIDevice.cs` | 694 |
| `GetTimestampDeltaMs` | `RHIReadbackManager` | `float GetTimestampDeltaMs(long requestId, int index0, int index1)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 560 |
| `GetTimestampResults` | `RHIReadbackManager` | `ulong[] GetTimestampResults(long requestId)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 552 |
| `GetUniformBufferAlignment` | `RHIDevice` | `virtual int GetUniformBufferAlignment()` | `YamaEngine/RHI/RHIDevice.cs` | 692 |
| `GlobalRootSignature` | `RHIRayTracingPipelineDesc` | `RHIRootSignature? GlobalRootSignature` | `YamaEngine/Rendering/RayTracingReflections.cs` | 94 |
| `GpuHandle` | `RHIDescriptorHandle` | `ulong GpuHandle` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 51 |
| `GpuVirtualAddress` | `RHIAccelerationStructure` | `override ulong GpuVirtualAddress` | `YamaEngine/Rendering/RayTracingReflections.cs` | 128 |
| `GpuVirtualAddress` | `RHIConstantBuffer` | `ulong GpuVirtualAddress` | `YamaEngine/RHI/RHIMissingTypes.cs` | 506 |
| `GpuVirtualAddress` | `RHIResource` | `virtual ulong GpuVirtualAddress` | `YamaEngine/RHI/RHIDevice.cs` | 13 |
| `Green` | `ClearColorValue` | `static ClearColorValue Green` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 580 |
| `HWND` | `RHISwapChainDesc` | `IntPtr OutputWindow; // HWND` | `YamaEngine/RHI/RHICore.cs` | 1065 |
| `HasDepth` | `RHIRenderPassDesc` | `bool HasDepth` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 472 |
| `HasResolve` | `RHIRenderPassDesc` | `bool HasResolve` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 485 |
| `HasResolve` | `RenderPassColorAttachment` | `bool HasResolve` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 547 |
| `Hash` | `RHIPipelineStateKey` | `readonly ulong Hash` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 32 |
| `Hash` | `RHIRenderPassDesc` | `long Hash` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 479 |
| `HeapType` | `RHIBufferDesc` | `RHIResourceHeapType HeapType` | `YamaEngine/RHI/RHICore.cs` | 556 |
| `Height` | `RHICopyEngine` | `int Width, Height` | `YamaEngine/RHI/RHICopyEngine.cs` | 740 |
| `Height` | `RHIRect` | `int Height` | `YamaEngine/RHI/RHICore.cs` | 736 |
| `Height` | `RHIRenderPassDesc` | `uint Height` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 476 |
| `Height` | `RHIScissorRect` | `int Height` | `YamaEngine/RHI/RHICore.cs` | 718 |
| `Height` | `RHISwapChain` | `virtual int Height` | `YamaEngine/RHI/RHIDevice.cs` | 108 |
| `Height` | `RHISwapChainDesc` | `int Height` | `YamaEngine/RHI/RHICore.cs` | 1059 |
| `Height` | `RHITexture` | `virtual int Height` | `YamaEngine/RHI/RHIDevice.cs` | 34 |
| `Height` | `RHITextureDesc` | `int Height` | `YamaEngine/RHI/RHICore.cs` | 612 |
| `Height` | `RHIViewport` | `float Height` | `YamaEngine/RHI/RHICore.cs` | 695 |
| `Height` | `ReadbackAllocation` | `int Width, Height` | `YamaEngine/RHI/RHIReadbackManager.cs` | 760 |
| `Height` | `ReadbackResult` | `int Width, Height` | `YamaEngine/RHI/RHIReadbackManager.cs` | 775 |
| `Height` | `ReadbackType` | `int Width, Height` | `YamaEngine/RHI/RHIReadbackManager.cs` | 632 |
| `Height` | `StreamingTextureState` | `int Width, Height` | `YamaEngine/RHI/RHIResourceUploader.cs` | 646 |
| `Height` | `TextureCopyFootprint` | `int Height` | `YamaEngine/RHI/RHICopyEngine.cs` | 755 |
| `Height` | `TextureCopyFootprint` | `int Height` | `YamaEngine/RHI/RHICopyEngine.cs` | 1261 |
| `HitGroupBuffer` | `RHIShaderBindingTable` | `RHIBuffer? HitGroupBuffer` | `YamaEngine/Rendering/RayTracingReflections.cs` | 171 |
| `HitGroupCount` | `RHIShaderBindingTable` | `int HitGroupCount` | `YamaEngine/Rendering/RayTracingReflections.cs` | 183 |
| `HitGroupGpuVA` | `RHIShaderBindingTable` | `ulong HitGroupGpuVA` | `YamaEngine/Rendering/RayTracingReflections.cs` | 177 |
| `HitGroups` | `RHIRayTracingPipelineDesc` | `RHIHitGroupDesc[] HitGroups = Array.Empty<RHIHitGroupDesc>()` | `YamaEngine/Rendering/RayTracingReflections.cs` | 86 |
| `HitRate` | `PipelineStateManagerStats` | `float HitRate` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 51 |
| `HoldResource` | `RHIResourceLifetimeExtensions` | `static IDisposable HoldResource(this RHIDevice device, RHIResource resource)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 616 |
| `HullShader` | `RHIGraphicPipeDescriptor` | `RHIShader? HullShader` | `YamaEngine/RHI/RHIMissingTypes.cs` | 413 |
| `HullShader` | `RHIGraphicsPipelineDesc` | `RHIShader? HullShader` | `YamaEngine/RHI/RHICore.cs` | 834 |
| `HullShader` | `RHIPipelineStateDesc` | `RHIShader? HullShader` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 70 |
| `IASetIndexBuffer` | `RHICommandList` | `abstract void IASetIndexBuffer(RHIBuffer buffer, ulong offset, uint sizeInBytes, RHIFormat format)` | `YamaEngine/RHI/RHIDevice.cs` | 264 |
| `IASetIndexBuffer` | `RHICommandList` | `virtual void IASetIndexBuffer(RHIBuffer buffer, int sizeInBytes, RHIFormat format)` | `YamaEngine/RHI/RHIDevice.cs` | 350 |
| `IASetIndexBuffer` | `RHICommandList` | `virtual void IASetIndexBuffer(RHIBuffer buffer, RHIFormat format)` | `YamaEngine/RHI/RHIDevice.cs` | 352 |
| `IASetIndexBuffer` | `RHICommandList` | `virtual void IASetIndexBuffer(RHIBuffer buffer, RHIFormat format, ulong offset)` | `YamaEngine/RHI/RHIDevice.cs` | 393 |
| `IASetPrimitiveTopology` | `RHICommandList` | `abstract void IASetPrimitiveTopology(RHIPrimitiveTopology topology)` | `YamaEngine/RHI/RHIDevice.cs` | 262 |
| `IASetVertexBuffers` | `RHICommandList` | `abstract void IASetVertexBuffers(uint startSlot, RHIBuffer buffer, ulong offset, uint stride, uint sizeInBytes)` | `YamaEngine/RHI/RHIDevice.cs` | 263 |
| `IASetVertexBuffers` | `RHICommandList` | `virtual void IASetVertexBuffers(int startSlot, RHIBuffer buffer, ulong offset, int stride, int sizeInBytes)` | `YamaEngine/RHI/RHIDevice.cs` | 346 |
| `IASetVertexBuffers` | `RHICommandList` | `virtual void IASetVertexBuffers(int startSlot, RHIBuffer buffer, int stride)` | `YamaEngine/RHI/RHIDevice.cs` | 348 |
| `IASetVertexBuffers` | `RHICommandList` | `virtual void IASetVertexBuffers(int startSlot, RHIBuffer buffer, int stride, ulong offset)` | `YamaEngine/RHI/RHIDevice.cs` | 389 |
| `Id` | `RHIResourceEntry` | `ulong Id` | `YamaEngine/RHI/RHIResourceTracker.cs` | 57 |
| `Id` | `RHIShader` | `ulong Id` | `YamaEngine/RHI/RHICore.cs` | 1081 |
| `Id` | `ReadbackType` | `long Id` | `YamaEngine/RHI/RHIReadbackManager.cs` | 627 |
| `Id` | `StreamingTextureState` | `long Id` | `YamaEngine/RHI/RHIResourceUploader.cs` | 639 |
| `ImmediateCommandList` | `RHIDevice` | `virtual RHICommandList? ImmediateCommandList` | `YamaEngine/RHI/RHIDevice.cs` | 593 |
| `InFlightTaskCount` | `RHIResourceUploader` | `int InFlightTaskCount` | `YamaEngine/RHI/RHIResourceUploader.cs` | 86 |
| `InPass` | `RHIRenderPassExecutor` | `bool InPass` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 625 |
| `IndependentBlendEnable` | `RHIBlendDesc` | `bool IndependentBlendEnable` | `YamaEngine/RHI/RHICore.cs` | 264 |
| `IndependentBlendEnable` | `RHIBlendStateDesc` | `bool IndependentBlendEnable` | `YamaEngine/RHI/RHIMissingTypes.cs` | 382 |
| `IndependentBlendEnable` | `RHIGraphicsPipelineDesc` | `bool IndependentBlendEnable` | `YamaEngine/RHI/RHICore.cs` | 876 |
| `IndependentBlendEnable` | `RHIPipelineStateDesc` | `bool IndependentBlendEnable = false` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 95 |
| `Index` | `RHIDescriptorHandle` | `int Index` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 53 |
| `IndexBuffer` | `RHIMesh` | `RHIBuffer? IndexBuffer` | `YamaEngine/RHI/RHIMissingTypes.cs` | 537 |
| `IndexCount` | `RHIMesh` | `int IndexCount` | `YamaEngine/RHI/RHIMissingTypes.cs` | 540 |
| `InitialState` | `RenderPassColorAttachment` | `RHIResourceState InitialState` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 544 |
| `InitialState` | `RenderPassDepthAttachment` | `RHIResourceState InitialState` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 561 |
| `InitialValue` | `RHIFenceDesc` | `ulong InitialValue` | `YamaEngine/RHI/RHIMissingTypes.cs` | 196 |
| `Inner` | `CopyCommandList` | `IRHICommandList Inner` | `YamaEngine/RHI/RHICopyEngine.cs` | 1060 |
| `Inner` | `RHICommandListAdapter` | `RHICommandList Inner` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 245 |
| `InputElements` | `RHIGraphicsPipelineDesc` | `RHIInputElement[] InputElements` | `YamaEngine/RHI/RHICore.cs` | 838 |
| `InputElements` | `RHIPipelineStateDesc` | `RHIInputElement[]? InputElements` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 76 |
| `InputLayout` | `RHIGraphicsPipelineDesc` | `RHIInputElement[] InputLayout = Array.Empty<RHIInputElement>()` | `YamaEngine/RHI/RHICore.cs` | 798 |
| `InputLayout` | `RHIPipelineStateDesc` | `RHIInputLayoutDesc[]? InputLayout` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 122 |
| `InputSlot` | `RHIInputElement` | `int InputSlot` | `YamaEngine/RHI/RHICore.cs` | 766 |
| `InputSlot` | `RHIInputLayoutDesc` | `int InputSlot` | `YamaEngine/RHI/RHIMissingTypes.cs` | 355 |
| `InstanceDataStepRate` | `RHIInputElement` | `int InstanceDataStepRate` | `YamaEngine/RHI/RHICore.cs` | 769 |
| `IntersectionEntry` | `RHIHitGroupDesc` | `string? IntersectionEntry` | `YamaEngine/Rendering/RayTracingReflections.cs` | 63 |
| `Invalidate` | `RHIPipelineStateManager` | `void Invalidate(RHIPipelineStateKey key)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 318 |
| `InvalidateByShader` | `RHIPipelineStateManager` | `void InvalidateByShader(RHIShader shader)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 332 |
| `IsBuilt` | `RHIAccelerationStructure` | `abstract bool IsBuilt` | `YamaEngine/Rendering/RayTracingReflections.cs` | 130 |
| `IsComplete` | `StreamingTextureState` | `bool IsComplete` | `YamaEngine/RHI/RHIResourceUploader.cs` | 419 |
| `IsCompressed` | `RHIFormatUtils` | `static bool IsCompressed(RHIFormat fmt)` | `YamaEngine/RHI/RHICore.cs` | 77 |
| `IsConstantBuffer` | `RHIBufferDesc` | `bool IsConstantBuffer` | `YamaEngine/RHI/RHICore.cs` | 579 |
| `IsDepthFormat` | `RHIFormatUtils` | `static bool IsDepthFormat(RHIFormat fmt)` | `YamaEngine/RHI/RHICore.cs` | 73 |
| `IsIndexBuffer` | `RHIBufferDesc` | `bool IsIndexBuffer` | `YamaEngine/RHI/RHICore.cs` | 581 |
| `IsIndirectArgs` | `RHIBufferDesc` | `bool IsIndirectArgs` | `YamaEngine/RHI/RHICore.cs` | 584 |
| `IsInvalid` | `RHIDescriptorHandle` | `bool IsInvalid` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 56 |
| `IsMSAA` | `RHIRenderPassDesc` | `bool IsMSAA` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 497 |
| `IsOpen` | `CopyCommandList` | `bool IsOpen` | `YamaEngine/RHI/RHICopyEngine.cs` | 1061 |
| `IsPerVertex` | `RHIInputElement` | `bool IsPerVertex` | `YamaEngine/RHI/RHICore.cs` | 768 |
| `IsProcedural` | `RHIHitGroupDesc` | `readonly bool IsProcedural` | `YamaEngine/Rendering/RayTracingReflections.cs` | 68 |
| `IsReady` | `RHIReadbackManager` | `bool IsReady(long requestId)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 320 |
| `IsSRGB` | `RHIFormatUtils` | `static bool IsSRGB(RHIFormat fmt)` | `YamaEngine/RHI/RHICore.cs` | 80 |
| `IsStructured` | `RHIBufferDesc` | `bool IsStructured` | `YamaEngine/RHI/RHICore.cs` | 580 |
| `IsTexture` | `RHIBarrierTracker` | `bool IsTexture` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 43 |
| `IsTexture` | `ResourceStateInfo` | `bool IsTexture` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 958 |
| `IsUnorderedAccess` | `RHIBufferDesc` | `bool IsUnorderedAccess` | `YamaEngine/RHI/RHICore.cs` | 583 |
| `IsValid` | `RHIDescriptorHandle` | `bool IsValid` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 55 |
| `IsValid` | `RHIDescriptorTable` | `bool IsValid` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 79 |
| `IsValid` | `RHIMaterial` | `bool IsValid` | `YamaEngine/RHI/RHIMissingTypes.cs` | 278 |
| `IsValid` | `RHIShaderBytecode` | `bool IsValid` | `YamaEngine/RHI/RHICore.cs` | 753 |
| `IsValid` | `ReadbackAllocation` | `bool IsValid` | `YamaEngine/RHI/RHIReadbackManager.cs` | 755 |
| `IsVertexBuffer` | `RHIBufferDesc` | `bool IsVertexBuffer` | `YamaEngine/RHI/RHICore.cs` | 582 |
| `Key` | `PipelineStateEntry` | `RHIPipelineStateKey Key` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 231 |
| `LastFrameStats` | `RHIBarrierTracker` | `ref readonly BarrierStats LastFrameStats` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 113 |
| `LastFrameStats` | `RHICopyEngine` | `ref readonly CopyStats LastFrameStats` | `YamaEngine/RHI/RHICopyEngine.cs` | 74 |
| `LastFrameStats` | `RHIReadbackManager` | `ref readonly ReadbackStats LastFrameStats` | `YamaEngine/RHI/RHIReadbackManager.cs` | 82 |
| `LastFrameStats` | `RHIResourceUploader` | `ref readonly UploadStats LastFrameStats` | `YamaEngine/RHI/RHIResourceUploader.cs` | 71 |
| `LastUsedFrame` | `PipelineStateEntry` | `long LastUsedFrame` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 235 |
| `LastUsedFrame` | `RHIBarrierTracker` | `ulong LastUsedFrame` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 45 |
| `LastUsedFrame` | `RHIResourceEntry` | `long LastUsedFrame` | `YamaEngine/RHI/RHIResourceTracker.cs` | 65 |
| `LastUsedFrame` | `ResourceStateInfo` | `ulong LastUsedFrame` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 963 |
| `Layers` | `RHIRenderPassDesc` | `uint Layers` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 477 |
| `LeakCount` | `ResourceTrackerStats` | `int LeakCount` | `YamaEngine/RHI/RHIResourceTracker.cs` | 80 |
| `Left` | `RHIRect` | `int Left` | `YamaEngine/RHI/RHICore.cs` | 725 |
| `Left` | `RHIScissorRect` | `int Left` | `YamaEngine/RHI/RHICore.cs` | 711 |
| `Level` | `RHIAccelerationStructure` | `abstract RHIAccelerationStructureLevel Level` | `YamaEngine/Rendering/RayTracingReflections.cs` | 124 |
| `LinearWrap` | `RHISamplerDesc` | `static RHISamplerDesc LinearWrap` | `YamaEngine/RHI/RHICore.cs` | 511 |
| `LoadMeshAsync` | `RHIResourceLoader` | `long LoadMeshAsync(string path, RHIResource vertexBuffer, RHIResource indexBuffer,` | `YamaEngine/RHI/RHIResourceUploader.cs` | 872 |
| `LoadOp` | `RenderPassColorAttachment` | `RHILoadOp LoadOp` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 539 |
| `LoadTextureAsync` | `RHIResourceLoader` | `long LoadTextureAsync(string path, RHIResource dstTexture,` | `YamaEngine/RHI/RHIResourceUploader.cs` | 849 |
| `LoadedCount` | `RHIResourceLoader` | `int LoadedCount` | `YamaEngine/RHI/RHIResourceUploader.cs` | 838 |
| `LocalRootArgs` | `RHISBTEntry` | `byte[] LocalRootArgs` | `YamaEngine/Rendering/RayTracingReflections.cs` | 160 |
| `LocalRootSignatures` | `RHIRayTracingPipelineDesc` | `RHIRootSignature?[] LocalRootSignatures = Array.Empty<RHIRootSignature?>()` | `YamaEngine/Rendering/RayTracingReflections.cs` | 96 |
| `Log` | `BarrierHistoryLogger` | `void Log(in RHIBarrierTracker.RHIBarrier barrier, ulong frame)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1323 |
| `LogicOpEnable` | `RHIRenderTargetBlend` | `bool LogicOpEnable` | `YamaEngine/RHI/RHICore.cs` | 313 |
| `MSAA` | `RHIRenderPassBuilder` | `static RHIRenderPassDesc MSAA(RHIResource msaaColor, RHIResource resolveColor,` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 371 |
| `Manager` | `RHIPipelineStateManagerVersion` | `const string Description = "YamaEngine RHI Pipeline State Manager (PSO cache + builder)"` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 589 |
| `MapBuffer` | `RHIBufferExtensions` | `static IntPtr MapBuffer(this RHIDevice device, RHIBuffer buffer,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 216 |
| `MapBuffer` | `RHIDeviceImmediateExtensions` | `static IntPtr MapBuffer(this RHIDevice d, RHIResource buffer, ulong offset, ulong size)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 224 |
| `MapBufferRange` | `RHIDevice` | `virtual IntPtr MapBufferRange(RHIBuffer buffer, ulong offset, ulong size, RHIMapMode mode = RHIMapMode.Write)` | `YamaEngine/RHI/RHIDevice.cs` | 518 |
| `MapReadbackBuffer` | `RHIDeviceImmediateExtensions` | `static void MapReadbackBuffer(this RHIDevice d, RHIBuffer buf, out byte[] data)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 195 |
| `MapReadbackBuffer` | `RHIDeviceImmediateExtensions` | `static IntPtr MapReadbackBuffer(this RHIDevice d, RHIBuffer buf, RHIMapMode mode = RHIMapMode.Read)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 201 |
| `MapReadbackBuffer` | `RHIDeviceImmediateExtensions` | `static IntPtr MapReadbackBuffer(this RHIDevice d, RHIResource buffer, ulong offset, ulong size)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 226 |
| `MaxAnisotropy` | `RHISamplerDesc` | `int MaxAnisotropy` | `YamaEngine/RHI/RHICore.cs` | 479 |
| `MaxAttributeSizeInBytes` | `RHIRayTracingPipelineDesc` | `int MaxAttributeSizeInBytes = 8` | `YamaEngine/Rendering/RayTracingReflections.cs` | 90 |
| `MaxBufferBindings` | `RHIDeviceCapabilities` | `int MaxBufferBindings` | `YamaEngine/RHI/RHIMissingTypes.cs` | 207 |
| `MaxBufferMemory` | `RHIDeviceDescriptor` | `ulong MaxBufferMemory` | `YamaEngine/RHI/RHIDevice.cs` | 761 |
| `MaxColorAttachments` | `RHIRenderPassBuilder` | `const int MaxColorAttachments = 8` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 66 |
| `MaxComputeWorkgroupSize` | `RHIDeviceCapabilities` | `int MaxComputeWorkgroupSize` | `YamaEngine/RHI/RHIMissingTypes.cs` | 218 |
| `MaxComputeWorkgroupX` | `RHIDeviceCapabilities` | `int MaxComputeWorkgroupX` | `YamaEngine/RHI/RHIMissingTypes.cs` | 215 |
| `MaxComputeWorkgroupY` | `RHIDeviceCapabilities` | `int MaxComputeWorkgroupY` | `YamaEngine/RHI/RHIMissingTypes.cs` | 216 |
| `MaxComputeWorkgroupZ` | `RHIDeviceCapabilities` | `int MaxComputeWorkgroupZ` | `YamaEngine/RHI/RHIMissingTypes.cs` | 217 |
| `MaxDepth` | `RHIViewport` | `float MaxDepth` | `YamaEngine/RHI/RHICore.cs` | 697 |
| `MaxFeatureLevel` | `RHIDevice` | `abstract string MaxFeatureLevel` | `YamaEngine/RHI/RHIDevice.cs` | 449 |
| `MaxLOD` | `RHISamplerDesc` | `float MaxLOD` | `YamaEngine/RHI/RHICore.cs` | 483 |
| `MaxLod` | `RHISamplerDesc` | `float MaxLod` | `YamaEngine/RHI/RHICore.cs` | 495 |
| `MaxPayloadSizeInBytes` | `RHIRayTracingPipelineDesc` | `int MaxPayloadSizeInBytes = 32` | `YamaEngine/Rendering/RayTracingReflections.cs` | 88 |
| `MaxReadbackSize` | `RHIReadbackManager` | `const ulong MaxReadbackSize = 16 * 1024 * 1024` | `YamaEngine/RHI/RHIReadbackManager.cs` | 45 |
| `MaxRecursionDepth` | `RHIRayTracingPipelineDesc` | `int MaxRecursionDepth = 4` | `YamaEngine/Rendering/RayTracingReflections.cs` | 92 |
| `MaxResultCacheSize` | `RHIReadbackManager` | `int MaxResultCacheSize` | `YamaEngine/RHI/RHIReadbackManager.cs` | 76 |
| `MaxSamplerBindings` | `RHIDeviceCapabilities` | `int MaxSamplerBindings` | `YamaEngine/RHI/RHIMissingTypes.cs` | 208 |
| `MaxShaderModel` | `RHIDevice` | `abstract RHIShaderModel MaxShaderModel` | `YamaEngine/RHI/RHIDevice.cs` | 442 |
| `MaxSingleAllocation` | `RHICopyEngine` | `const ulong MaxSingleAllocation = 16 * 1024 * 1024` | `YamaEngine/RHI/RHICopyEngine.cs` | 41 |
| `MaxStorageBufferSize` | `RHIDeviceCapabilities` | `long MaxStorageBufferSize` | `YamaEngine/RHI/RHIMissingTypes.cs` | 211 |
| `MaxTextureArrayLayers` | `RHIDeviceCapabilities` | `int MaxTextureArrayLayers` | `YamaEngine/RHI/RHIMissingTypes.cs` | 206 |
| `MaxTextureMemory` | `RHIDeviceDescriptor` | `ulong MaxTextureMemory` | `YamaEngine/RHI/RHIDevice.cs` | 759 |
| `MaxTextureSize2D` | `RHIDeviceCapabilities` | `int MaxTextureSize2D` | `YamaEngine/RHI/RHIMissingTypes.cs` | 203 |
| `MaxTextureSize3D` | `RHIDeviceCapabilities` | `int MaxTextureSize3D` | `YamaEngine/RHI/RHIMissingTypes.cs` | 204 |
| `MaxTextureSizeCube` | `RHIDeviceCapabilities` | `int MaxTextureSizeCube` | `YamaEngine/RHI/RHIMissingTypes.cs` | 205 |
| `MaxUAVBindings` | `RHIDeviceCapabilities` | `int MaxUAVBindings` | `YamaEngine/RHI/RHIMissingTypes.cs` | 209 |
| `MaxUniformBufferSize` | `RHIDeviceCapabilities` | `long MaxUniformBufferSize` | `YamaEngine/RHI/RHIMissingTypes.cs` | 210 |
| `MergedBarriers` | `BarrierStats` | `int MergedBarriers` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 948 |
| `MeshShader` | `RHIGraphicPipeDescriptor` | `RHIShader? MeshShader` | `YamaEngine/RHI/RHIMissingTypes.cs` | 415 |
| `MeshShader` | `RHIGraphicsPipelineDesc` | `RHIShader? MeshShader` | `YamaEngine/RHI/RHICore.cs` | 836 |
| `MeshShader` | `RHIPipelineStateDesc` | `RHIShader? MeshShader` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 72 |
| `Message` | `OptimizationSuggestion` | `string Message` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1572 |
| `MinDepth` | `RHIViewport` | `float MinDepth` | `YamaEngine/RHI/RHICore.cs` | 696 |
| `MinLOD` | `RHISamplerDesc` | `float MinLOD` | `YamaEngine/RHI/RHICore.cs` | 482 |
| `MinLod` | `RHISamplerDesc` | `float MinLod` | `YamaEngine/RHI/RHICore.cs` | 494 |
| `MipLODBias` | `RHISamplerDesc` | `float MipLODBias` | `YamaEngine/RHI/RHICore.cs` | 478 |
| `MipLevels` | `RHISRVDesc` | `uint MipLevels` | `YamaEngine/RHI/RHICore.cs` | 963 |
| `MipLevels` | `RHITexture` | `virtual int MipLevels` | `YamaEngine/RHI/RHIDevice.cs` | 38 |
| `MipLevels` | `RHITextureDesc` | `int MipLevels` | `YamaEngine/RHI/RHICore.cs` | 614 |
| `MipLevels` | `StreamingTextureState` | `int MipLevels` | `YamaEngine/RHI/RHIResourceUploader.cs` | 647 |
| `MipSlice` | `RHIUAVDesc` | `uint MipSlice` | `YamaEngine/RHI/RHICore.cs` | 974 |
| `MipmapGenCount` | `UploadStats` | `int MipmapGenCount` | `YamaEngine/RHI/RHIResourceUploader.cs` | 676 |
| `MiscFlags` | `RHITextureDesc` | `uint MiscFlags` | `YamaEngine/RHI/RHICore.cs` | 646 |
| `MissBuffer` | `RHIShaderBindingTable` | `RHIBuffer? MissBuffer` | `YamaEngine/Rendering/RayTracingReflections.cs` | 169 |
| `MissCount` | `RHIShaderBindingTable` | `int MissCount` | `YamaEngine/Rendering/RayTracingReflections.cs` | 181 |
| `MissEntries` | `RHIRayTracingPipelineDesc` | `string[] MissEntries = Array.Empty<string>()` | `YamaEngine/Rendering/RayTracingReflections.cs` | 84 |
| `MissGpuVA` | `RHIShaderBindingTable` | `ulong MissGpuVA` | `YamaEngine/Rendering/RayTracingReflections.cs` | 175 |
| `MostDetailedMip` | `RHISRVDesc` | `uint MostDetailedMip` | `YamaEngine/RHI/RHICore.cs` | 962 |
| `MultisampleEnable` | `RHIGraphicsPipelineDesc` | `bool MultisampleEnable` | `YamaEngine/RHI/RHICore.cs` | 888 |
| `MultisampleEnable` | `RHIPipelineStateDesc` | `bool MultisampleEnable = false` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 89 |
| `MultisampleEnable` | `RHIRasterizerDesc` | `bool MultisampleEnable` | `YamaEngine/RHI/RHICore.cs` | 437 |
| `MultisampleEnable` | `RHIRasterizerState` | `bool MultisampleEnable` | `YamaEngine/RHI/RHIMissingTypes.cs` | 296 |
| `Name` | `RHIBufferDesc` | `string? Name` | `YamaEngine/RHI/RHICore.cs` | 572 |
| `Name` | `RHICommandList` | `abstract string Name` | `YamaEngine/RHI/RHIDevice.cs` | 144 |
| `Name` | `RHICommandQueue` | `virtual string Name` | `YamaEngine/RHI/RHIDevice.cs` | 130 |
| `Name` | `RHIComputePipeDescriptor` | `string? Name` | `YamaEngine/RHI/RHIMissingTypes.cs` | 496 |
| `Name` | `RHIComputePipelineDesc` | `string Name = ""` | `YamaEngine/RHI/RHICore.cs` | 895 |
| `Name` | `RHIDescriptorHeap` | `virtual string Name` | `YamaEngine/RHI/RHIDevice.cs` | 57 |
| `Name` | `RHIDevice` | `virtual string Name` | `YamaEngine/RHI/RHIDevice.cs` | 450 |
| `Name` | `RHIFence` | `virtual string Name` | `YamaEngine/RHI/RHIDevice.cs` | 93 |
| `Name` | `RHIFenceDesc` | `string Name` | `YamaEngine/RHI/RHIMissingTypes.cs` | 197 |
| `Name` | `RHIGraphicPipeDescriptor` | `string Name = ""` | `YamaEngine/RHI/RHIMissingTypes.cs` | 409 |
| `Name` | `RHIGraphicsPipelineDesc` | `string Name = ""` | `YamaEngine/RHI/RHICore.cs` | 793 |
| `Name` | `RHIHitGroupDesc` | `string Name` | `YamaEngine/Rendering/RayTracingReflections.cs` | 57 |
| `Name` | `RHIMaterial` | `string Name` | `YamaEngine/RHI/RHIMissingTypes.cs` | 276 |
| `Name` | `RHIMeshPipelineDesc` | `string Name = ""` | `YamaEngine/RHI/RHICore.cs` | 905 |
| `Name` | `RHIPipeline` | `string Name` | `YamaEngine/RHI/RHICore.cs` | 1087 |
| `Name` | `RHIPipelineState` | `abstract string Name` | `YamaEngine/RHI/RHIDevice.cs` | 82 |
| `Name` | `RHIPipelineStateDesc` | `string? Name` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 114 |
| `Name` | `RHIRayTracingPipelineDesc` | `string Name = ""` | `YamaEngine/Rendering/RayTracingReflections.cs` | 78 |
| `Name` | `RHIRenderPassDesc` | `string Name` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 478 |
| `Name` | `RHIResource` | `abstract string Name` | `YamaEngine/RHI/RHIDevice.cs` | 17 |
| `Name` | `RHIResourceEntry` | `string Name` | `YamaEngine/RHI/RHIResourceTracker.cs` | 61 |
| `Name` | `RHIRootSignature` | `abstract string Name` | `YamaEngine/RHI/RHIDevice.cs` | 72 |
| `Name` | `RHISampler` | `string Name` | `YamaEngine/RHI/RHICore.cs` | 1095 |
| `Name` | `RHISamplerDesc` | `string? Name` | `YamaEngine/RHI/RHICore.cs` | 501 |
| `Name` | `RHIShader` | `string Name` | `YamaEngine/RHI/RHICore.cs` | 1076 |
| `Name` | `RHIShaderBytecode` | `string Name` | `YamaEngine/RHI/RHICore.cs` | 748 |
| `Name` | `RHIShaderDesc` | `string Name` | `YamaEngine/RHI/RHIMissingTypes.cs` | 250 |
| `Name` | `RHISwapChain` | `virtual string Name` | `YamaEngine/RHI/RHIDevice.cs` | 112 |
| `Name` | `RHITextureDesc` | `string? Name` | `YamaEngine/RHI/RHICore.cs` | 641 |
| `Name` | `RenderPassSequence` | `string Name` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 995 |
| `NameBatch` | `RHIResourceNaming` | `static void NameBatch(RHIResourceTracker tracker, RHIResource[] resources,` | `YamaEngine/RHI/RHIResourceTracker.cs` | 403 |
| `Native` | `RHIDescriptorHandle` | `readonly ulong Native` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 44 |
| `NoCull` | `RHIRasterizerDesc` | `static RHIRasterizerDesc NoCull` | `YamaEngine/RHI/RHICore.cs` | 450 |
| `NodeCount` | `PassDependencyGraph` | `int NodeCount` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 1009 |
| `None` | `RHIDepthDesc` | `static RHIDepthDesc None` | `YamaEngine/RHI/RHICore.cs` | 422 |
| `None` | `RHIDepthStencilDesc` | `static RHIDepthDesc None` | `YamaEngine/RHI/RHICore.cs` | 361 |
| `Null` | `RHIDescriptorHandle` | `static RHIDescriptorHandle Null` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 57 |
| `Null` | `RHIDescriptorTable` | `static RHIDescriptorTable Null` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 80 |
| `Num32BitValues` | `RHIRootConstants` | `int Num32BitValues` | `YamaEngine/RHI/RHICore.cs` | 1015 |
| `NumDescriptors` | `RHIRootDescriptorRange` | `int NumDescriptors` | `YamaEngine/RHI/RHICore.cs` | 1005 |
| `NumElements` | `RHISRVDesc` | `uint NumElements` | `YamaEngine/RHI/RHICore.cs` | 959 |
| `NumElements` | `RHIUAVDesc` | `uint NumElements` | `YamaEngine/RHI/RHICore.cs` | 973 |
| `NumFrames` | `RHIReadbackManager` | `const int NumFrames = 3` | `YamaEngine/RHI/RHIReadbackManager.cs` | 39 |
| `NumParameters` | `RHIRootSignature` | `virtual int NumParameters` | `YamaEngine/RHI/RHIDevice.cs` | 71 |
| `NumRenderTargets` | `RHIGraphicsPipelineDesc` | `int NumRenderTargets` | `YamaEngine/RHI/RHICore.cs` | 890 |
| `NumSubresources` | `RHIBarrierTracker` | `int NumSubresources` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 44 |
| `NumSubresources` | `ResourceStateInfo` | `int NumSubresources` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 959 |
| `OMSetBlendFactor` | `RHICommandList` | `abstract void OMSetBlendFactor(in Vector4 blendFactor)` | `YamaEngine/RHI/RHIDevice.cs` | 276 |
| `OMSetRenderTargets` | `RHICommandList` | `abstract void OMSetRenderTargets(RHIDescriptorHandle[] rtvHandles, RHIDescriptorHandle? dsvHandle)` | `YamaEngine/RHI/RHIDevice.cs` | 174 |
| `OMSetStencilRef` | `RHICommandList` | `abstract void OMSetStencilRef(uint refValue)` | `YamaEngine/RHI/RHIDevice.cs` | 275 |
| `OMSetStencilRef` | `RHICommandList` | `virtual void OMSetStencilRef(int refValue)` | `YamaEngine/RHI/RHIDevice.cs` | 364 |
| `Offset` | `RHIDescriptorBinding` | `ulong Offset` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 401 |
| `Offset` | `ReadbackAllocation` | `ulong Offset` | `YamaEngine/RHI/RHIReadbackManager.cs` | 757 |
| `Offset` | `ReadbackResult` | `ulong Offset` | `YamaEngine/RHI/RHIReadbackManager.cs` | 772 |
| `Offset` | `TextureCopyFootprint` | `ulong Offset` | `YamaEngine/RHI/RHICopyEngine.cs` | 752 |
| `Offset` | `TextureCopyFootprint` | `ulong Offset` | `YamaEngine/RHI/RHICopyEngine.cs` | 1258 |
| `Offset` | `UploadAllocation` | `ulong Offset` | `YamaEngine/RHI/RHICopyEngine.cs` | 961 |
| `OffsetInDescriptorsFromTableStart` | `RHIRootDescriptorRange` | `int OffsetInDescriptorsFromTableStart` | `YamaEngine/RHI/RHICore.cs` | 1008 |
| `OnCompleted` | `RHIReadbackManager` | `bool OnCompleted(long requestId, ReadbackCompletedHandler handler)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 120 |
| `OnDeviceReset` | `ResourceStateInfo` | `void OnDeviceReset()` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1030 |
| `OnFrameEnd` | `RHIFrameDescriptorAllocator` | `void OnFrameEnd()` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 433 |
| `OnReadbackCompleted` | `RHIReadbackManager` | `event ReadbackCompletedHandler? OnReadbackCompleted` | `YamaEngine/RHI/RHIReadbackManager.cs` | 111 |
| `OnStatsUpdated` | `RHIResourceMonitor` | `event Action<ResourceTrackerStats> OnStatsUpdated` | `YamaEngine/RHI/RHIResourceTracker.cs` | 429 |
| `Opaque` | `RHIRenderTargetBlend` | `static RHIRenderTargetBlend Opaque` | `YamaEngine/RHI/RHICore.cs` | 334 |
| `Open` | `CopyCommandList` | `void Open()` | `YamaEngine/RHI/RHICopyEngine.cs` | 1069 |
| `Open` | `RHICommandList` | `virtual void Open()` | `YamaEngine/RHI/RHIDevice.cs` | 148 |
| `OptimizedClearValue` | `RHITextureDesc` | `RHIClearValue? OptimizedClearValue` | `YamaEngine/RHI/RHICore.cs` | 618 |
| `ParameterType` | `RHIRootParameter` | `RHIRootParameterType ParameterType` | `YamaEngine/RHI/RHICore.cs` | 990 |
| `Parameters` | `RHIRootSignatureDesc` | `RHIRootParameter[] Parameters = Array.Empty<RHIRootParameter>()` | `YamaEngine/RHI/RHICore.cs` | 1028 |
| `PassDependencyGraph` | `PassDependencyGraph` | `PassDependencyGraph(int nodeCount)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 1012 |
| `PatchControlPointCount` | `RHIGraphicsPipelineDesc` | `int PatchControlPointCount` | `YamaEngine/RHI/RHICore.cs` | 807 |
| `Path` | `RHIResourceLoader` | `string Path` | `YamaEngine/RHI/RHIResourceUploader.cs` | 918 |
| `PeakPendingBarriers` | `BarrierStats` | `int PeakPendingBarriers` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 950 |
| `PeakPendingOps` | `CopyStats` | `int PeakPendingOps` | `YamaEngine/RHI/RHICopyEngine.cs` | 1139 |
| `PeakPoolSize` | `CopyCommandListPool` | `int PeakPoolSize` | `YamaEngine/RHI/RHICopyEngine.cs` | 1006 |
| `PeakUsage` | `UploadRingBuffer` | `ulong PeakUsage` | `YamaEngine/RHI/RHICopyEngine.cs` | 802 |
| `Peek` | `PriorityQueue` | `TElement Peek()` | `YamaEngine/RHI/RHIResourceUploader.cs` | 795 |
| `PendingBarrierCount` | `RHIBarrierTracker` | `int PendingBarrierCount` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 119 |
| `PendingCount` | `RHIReadbackManager` | `int PendingCount` | `YamaEngine/RHI/RHIReadbackManager.cs` | 85 |
| `PendingDestroy` | `ResourceTrackerStats` | `int PendingDestroy` | `YamaEngine/RHI/RHIResourceTracker.cs` | 77 |
| `PendingTaskCount` | `RHIResourceUploader` | `int PendingTaskCount` | `YamaEngine/RHI/RHIResourceUploader.cs` | 74 |
| `Pipeline` | `PipelineStateEntry` | `RHIPipeline Pipeline = null!` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 232 |
| `Pipeline` | `RHIShaderBindingTableDesc` | `RHIRayTracingPipeline? Pipeline` | `YamaEngine/Rendering/RayTracingReflections.cs` | 144 |
| `PipelineType` | `RHIPipelineState` | `abstract RHIPipelineType PipelineType` | `YamaEngine/RHI/RHIDevice.cs` | 83 |
| `PipelineType` | `RHIRayTracingPipeline` | `override RHIPipelineType PipelineType` | `YamaEngine/Rendering/RayTracingReflections.cs` | 106 |
| `PixelShader` | `RHIGraphicPipeDescriptor` | `RHIShader? PixelShader` | `YamaEngine/RHI/RHIMissingTypes.cs` | 411 |
| `PixelShader` | `RHIGraphicsPipelineDesc` | `RHIShader? PixelShader` | `YamaEngine/RHI/RHICore.cs` | 797 |
| `PixelShader` | `RHIPipelineStateDesc` | `RHIShader? PixelShader` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 68 |
| `PlaneSlice` | `RHISRVDesc` | `uint PlaneSlice` | `YamaEngine/RHI/RHICore.cs` | 964 |
| `PlaneSlice` | `RHIUAVDesc` | `uint PlaneSlice` | `YamaEngine/RHI/RHICore.cs` | 977 |
| `PointClamp` | `RHISamplerDesc` | `static RHISamplerDesc PointClamp` | `YamaEngine/RHI/RHICore.cs` | 527 |
| `PoolCount` | `DescriptorAllocatorStats` | `int PoolCount` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 96 |
| `PoolSize` | `CopyCommandListPool` | `int PoolSize` | `YamaEngine/RHI/RHICopyEngine.cs` | 1003 |
| `PostProcess` | `RHIRenderPassBuilder` | `static RHIRenderPassDesc PostProcess(RHIResource color, RHIFormat format,` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 385 |
| `PostRender` | `RHIBarrierTracker` | `void PostRender(IRHICommandList cmdList, RHIResource renderTarget, bool toPresent = false)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 773 |
| `PreferredBackend` | `RHIDeviceFactory` | `static RHIBackendType PreferredBackend` | `YamaEngine/RHI/RHIDevice.cs` | 775 |
| `PrepareForCompute` | `RHIBarrierTracker` | `void PrepareForCompute(IRHICommandList cmdList, params RHIResource[] uavs)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 760 |
| `PrepareForCopy` | `RHIBarrierTracker` | `void PrepareForCopy(IRHICommandList cmdList, RHIResource src, RHIResource dst)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 736 |
| `PrepareForRead` | `RHIBarrierTracker` | `void PrepareForRead(IRHICommandList cmdList, params RHIResource[] resources)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 782 |
| `PrepareForRender` | `RHIBarrierTracker` | `void PrepareForRender(IRHICommandList cmdList, params RHIResource[] renderTargets)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 747 |
| `PrepareUAVWrite` | `RHIBarrierTracker` | `void PrepareUAVWrite(IRHICommandList cmdList, params RHIResource[] uavs)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 796 |
| `Present` | `RHISwapChain` | `abstract void Present(bool vsync)` | `YamaEngine/RHI/RHIDevice.cs` | 118 |
| `PrimitiveTopology` | `RHIGraphicPipeDescriptor` | `RHIPrimitiveTopology PrimitiveTopology = RHIPrimitiveTopology.TriangleList` | `YamaEngine/RHI/RHIMissingTypes.cs` | 422 |
| `PrimitiveTopology` | `RHIGraphicsPipelineDesc` | `RHIPrimitiveTopology PrimitiveTopology = RHIPrimitiveTopology.TriangleList` | `YamaEngine/RHI/RHICore.cs` | 799 |
| `PrimitiveTopology` | `RHIPipelineStateDesc` | `RHIPrimitiveTopology PrimitiveTopology` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 128 |
| `Priority` | `StreamingTextureState` | `UploadPriority Priority` | `YamaEngine/RHI/RHIResourceUploader.cs` | 649 |
| `PriorityQueue` | `PriorityQueue` | `PriorityQueue()` | `YamaEngine/RHI/RHIResourceUploader.cs` | 738 |
| `PriorityQueue` | `PriorityQueue` | `PriorityQueue(IComparer<TPriority> comparer)` | `YamaEngine/RHI/RHIResourceUploader.cs` | 743 |
| `ProcessDeferredReleases` | `RHIDevice` | `void ProcessDeferredReleases(ulong completedFenceValue)` | `YamaEngine/RHI/RHIDevice.cs` | 626 |
| `QueryFormatProperties` | `RHIDevice` | `virtual RHIFormatProperties QueryFormatProperties(RHIFormat format)` | `YamaEngine/RHI/RHIDevice.cs` | 701 |
| `QueueType` | `RHICommandList` | `virtual RHIQueueType QueueType` | `YamaEngine/RHI/RHIDevice.cs` | 145 |
| `QueueType` | `RHICommandQueue` | `virtual RHIQueueType QueueType` | `YamaEngine/RHI/RHIDevice.cs` | 129 |
| `RHIBarrierTracker` | `RHIBarrierTracker` | `RHIBarrierTracker()` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 125 |
| `RHICommandListAdapter` | `RHICommandListAdapter` | `RHICommandListAdapter(RHICommandList inner)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 246 |
| `RHICopyEngine` | `RHICopyEngine` | `RHICopyEngine(RHIDevice device, RHIBarrierTracker barrierTracker = null,` | `YamaEngine/RHI/RHICopyEngine.cs` | 80 |
| `RHIDepthDesc` | `RHIDepthStencilState` | `static implicit operator RHIDepthDesc(RHIDepthStencilState s)` | `YamaEngine/RHI/RHIMissingTypes.cs` | 336 |
| `RHIDescriptorAllocator` | `RHIDescriptorAllocator` | `RHIDescriptorAllocator()` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 201 |
| `RHIDescriptorHandle` | `RHIDescriptorHandle` | `RHIDescriptorHandle(ulong n, RHIDescriptorType t)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 59 |
| `RHIDescriptorTable` | `RHIDescriptorTable` | `RHIDescriptorTable(ulong start, uint count, RHIDescriptorType type)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 82 |
| `RHIDeviceDescriptor` | `RHIDeviceDescriptor` | `RHIDeviceDescriptor()` | `YamaEngine/RHI/RHIDevice.cs` | 764 |
| `RHIEventScope` | `RHIEventScope` | `RHIEventScope(RHICommandList cmd, string name)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 837 |
| `RHIFrameDescriptorAllocator` | `RHIFrameDescriptorAllocator` | `RHIFrameDescriptorAllocator(int framesInFlight = 2)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 419 |
| `RHIGraphicsPipelineDesc` | `RHIGraphicPipeDescriptor` | `static implicit operator RHIGraphicsPipelineDesc(RHIGraphicPipeDescriptor d)` | `YamaEngine/RHI/RHIMissingTypes.cs` | 435 |
| `RHIGraphicsPipelineDesc` | `RHIPipelineStateDesc` | `static implicit operator RHIGraphicsPipelineDesc(RHIPipelineStateDesc d)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 191 |
| `RHIInputElement` | `RHIInputElement` | `RHIInputElement(string semantic, RHIFormat format, int slot = 0, int offset = -1)` | `YamaEngine/RHI/RHICore.cs` | 771 |
| `RHIInputElement` | `RHIInputElement` | `RHIInputElement(string semantic, int semanticIndex, RHIFormat format,` | `YamaEngine/RHI/RHICore.cs` | 778 |
| `RHIInputLayoutDesc` | `RHIInputLayoutDesc` | `RHIInputLayoutDesc(string semantic, int index, RHIPixelFormat format, int slot = 0, int offset = -1)` | `YamaEngine/RHI/RHIMissingTypes.cs` | 358 |
| `RHIMaterial` | `RHIMaterial` | `RHIMaterial(string name)` | `YamaEngine/RHI/RHIMissingTypes.cs` | 277 |
| `RHIPipelineStateKey` | `RHIPipelineStateKey` | `RHIPipelineStateKey(ulong hash)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 33 |
| `RHIPipelineStateManager` | `RHIPipelineStateManager` | `RHIPipelineStateManager(RHIDevice device)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 257 |
| `RHIRasterizerDesc` | `RHIRasterizerState` | `static implicit operator RHIRasterizerDesc(RHIRasterizerState s)` | `YamaEngine/RHI/RHIMissingTypes.cs` | 304 |
| `RHIReadbackManager` | `RHIReadbackManager` | `RHIReadbackManager(RHIDevice device, RHICopyEngine copyEngine,` | `YamaEngine/RHI/RHIReadbackManager.cs` | 164 |
| `RHIRect` | `RHIRect` | `RHIRect(int l, int t, int r, int b)` | `YamaEngine/RHI/RHICore.cs` | 730 |
| `RHIRenderPass` | `RHIRenderPass` | `RHIRenderPass(RHIRenderPassDesc desc)` | `YamaEngine/RHI/RHIMissingTypes.cs` | 240 |
| `RHIRenderPassBuilder` | `RHIRenderPassBuilder` | `RHIRenderPassBuilder()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 73 |
| `RHIRenderPassBuilder` | `RHIRenderPassBuilder` | `RHIRenderPassBuilder(uint width, uint height) : this()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 79 |
| `RHIRenderPassExecutor` | `RHIRenderPassExecutor` | `RHIRenderPassExecutor(RHIDevice device, IRHICommandList cmdList,` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 639 |
| `RHIResource` | `RHIResourceSet` | `T Add<T>(T resource) where T : RHIResource` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 769 |
| `RHIResourceBarrier` | `RHIResourceBarrier` | `RHIResourceBarrier(RHIResource res, RHIResourceState before, RHIResourceState after, uint sub = 0xFFFFFFFF)` | `YamaEngine/RHI/RHICore.cs` | 928 |
| `RHIResourceLoader` | `RHIResourceLoader` | `RHIResourceLoader(RHIDevice device, RHIResourceUploader uploader)` | `YamaEngine/RHI/RHIResourceUploader.cs` | 840 |
| `RHIResourceMonitor` | `RHIResourceMonitor` | `RHIResourceMonitor(RHIResourceTracker tracker, TimeSpan? interval = null)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 431 |
| `RHIResourcePool` | `RHIResourcePool` | `RHIResourcePool(Func<TKey, TResource> factory, Action<TResource> destroy,` | `YamaEngine/RHI/RHIResourceTracker.cs` | 479 |
| `RHIResourceSet` | `RHIResourceSet` | `RHIResourceSet(RHIDevice device)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 767 |
| `RHIResourceTracker` | `RHIResourceTracker` | `RHIResourceTracker(bool captureStackTraces = false)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 124 |
| `RHIResourceUploader` | `RHIResourceUploader` | `RHIResourceUploader(RHIDevice device, RHICopyEngine copyEngine,` | `YamaEngine/RHI/RHIResourceUploader.cs` | 92 |
| `RHIScissorRect` | `RHIScissorRect` | `RHIScissorRect(int l, int t, int r, int b)` | `YamaEngine/RHI/RHICore.cs` | 716 |
| `RHIShaderBytecode` | `RHIShaderBytecode` | `RHIShaderBytecode(byte[] bytecode, string entryPoint, RHIShaderStage stage, string name = "")` | `YamaEngine/RHI/RHICore.cs` | 750 |
| `RHITimestampQueryHeap` | `RHITimestampQueryHeap` | `RHITimestampQueryHeap(int capacity)` | `YamaEngine/RHI/RHIMissingTypes.cs` | 269 |
| `RHIViewport` | `RHIViewport` | `RHIViewport(float w, float h) : this(0, 0, w, h, 0, 1)` | `YamaEngine/RHI/RHICore.cs` | 702 |
| `RHIViewport` | `RHIViewport` | `RHIViewport(float x, float y, float w, float h) : this(x, y, w, h, 0, 1)` | `YamaEngine/RHI/RHICore.cs` | 703 |
| `RHIViewport` | `RHIViewport` | `RHIViewport(float x, float y, float w, float h, float minZ, float maxZ)` | `YamaEngine/RHI/RHICore.cs` | 704 |
| `RSSetScissorRect` | `RHICommandList` | `abstract void RSSetScissorRect(int left, int top, int right, int bottom)` | `YamaEngine/RHI/RHIDevice.cs` | 177 |
| `RSSetScissorRect` | `RHICommandList` | `void RSSetScissorRect(RHIScissorRect rect)` | `YamaEngine/RHI/RHIDevice.cs` | 370 |
| `RSSetScissorRects` | `RHICommandList` | `abstract void RSSetScissorRects(RHIRect[] rects)` | `YamaEngine/RHI/RHIDevice.cs` | 178 |
| `RSSetScissorRects` | `RHICommandList` | `void RSSetScissorRects(RHIScissorRect[] rects)` | `YamaEngine/RHI/RHIDevice.cs` | 380 |
| `RSSetViewport` | `RHICommandList` | `abstract void RSSetViewport(float x, float y, float width, float height, float minDepth, float maxDepth)` | `YamaEngine/RHI/RHIDevice.cs` | 175 |
| `RSSetViewports` | `RHICommandList` | `abstract void RSSetViewports(RHIViewport[] viewports)` | `YamaEngine/RHI/RHIDevice.cs` | 176 |
| `RTVFormats` | `RHIGraphicsPipelineDesc` | `RHIFormat[] RTVFormats =` | `YamaEngine/RHI/RHICore.cs` | 803 |
| `RTVFormats` | `RHIMeshPipelineDesc` | `RHIFormat[] RTVFormats =` | `YamaEngine/RHI/RHICore.cs` | 910 |
| `RTVFormats` | `RHIPipelineStateDesc` | `RHIFormat[]? RTVFormats` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 107 |
| `RangeType` | `RHIRootDescriptorRange` | `RHIDescriptorRangeType RangeType` | `YamaEngine/RHI/RHICore.cs` | 1004 |
| `Ranges` | `RHIRootDescriptorTable` | `RHIRootDescriptorRange[] Ranges` | `YamaEngine/RHI/RHICore.cs` | 999 |
| `RasterizerState` | `RHIGraphicPipeDescriptor` | `RHIRasterizerState RasterizerState = RHIRasterizerState.Default` | `YamaEngine/RHI/RHIMissingTypes.cs` | 420 |
| `RasterizerState` | `RHIGraphicsPipelineDesc` | `RHIRasterizerDesc RasterizerState = RHIRasterizerDesc.Default` | `YamaEngine/RHI/RHICore.cs` | 802 |
| `RasterizerState` | `RHIMeshPipelineDesc` | `RHIRasterizerDesc RasterizerState = RHIRasterizerDesc.Default` | `YamaEngine/RHI/RHICore.cs` | 909 |
| `RasterizerState` | `RHIPipelineStateDesc` | `RHIRasterizerState? RasterizerState` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 118 |
| `RayGenBuffer` | `RHIShaderBindingTable` | `RHIBuffer? RayGenBuffer` | `YamaEngine/Rendering/RayTracingReflections.cs` | 167 |
| `RayGenEntry` | `RHIRayTracingPipelineDesc` | `string RayGenEntry = "RayGen"` | `YamaEngine/Rendering/RayTracingReflections.cs` | 82 |
| `RayGenGpuVA` | `RHIShaderBindingTable` | `ulong RayGenGpuVA` | `YamaEngine/Rendering/RayTracingReflections.cs` | 173 |
| `ReadOnly` | `RHIDepthStencilState` | `static RHIDepthStencilState ReadOnly` | `YamaEngine/RHI/RHIMissingTypes.cs` | 330 |
| `ReadOnlyDepth` | `RHIDepthStencilView` | `bool ReadOnlyDepth` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 1094 |
| `ReadOnlyDepth` | `RenderPassDepthAttachment` | `bool ReadOnlyDepth` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 563 |
| `ReadResources` | `RenderPassSequence` | `List<RHIResource> ReadResources` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 997 |
| `ReadTexture` | `RHICommandList` | `virtual void ReadTexture(RHITexture texture, RHIBuffer readBackBuffer, int offset)` | `YamaEngine/RHI/RHIDevice.cs` | 232 |
| `ReadTexture` | `RHICommandList` | `virtual void ReadTexture(RHITexture texture, byte[] readBackBuffer, int offset)` | `YamaEngine/RHI/RHIDevice.cs` | 407 |
| `ReadbackBufferSync` | `ReadbackManagerExtensions` | `static byte[] ReadbackBufferSync(this RHIReadbackManager manager,` | `YamaEngine/RHI/RHIReadbackManager.cs` | 881 |
| `ReadbackCompletedHandler` | `RHIReadbackManager` | `delegate void ReadbackCompletedHandler(ReadbackResult result)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 95 |
| `ReadbackFrameBuffer` | `ReadbackFrameBuffer` | `ReadbackFrameBuffer(RHIDevice device, ulong size)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 668 |
| `ReadbackFrameDelay` | `RHIReadbackManager` | `const int ReadbackFrameDelay = 2` | `YamaEngine/RHI/RHIReadbackManager.cs` | 48 |
| `ReadbackTexture` | `RHIDeviceImmediateExtensions` | `static void ReadbackTexture(this RHIDevice d, RHITexture tex, out byte[] data)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 203 |
| `ReadbackTextureRegion` | `RHIDeviceImmediateExtensions` | `static void ReadbackTextureRegion(this RHIDevice d, RHITexture tex, int x, int y, int w, int h, out byte[] data)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 204 |
| `ReadbackTextureSync` | `ReadbackManagerExtensions` | `static byte[] ReadbackTextureSync(this RHIReadbackManager manager,` | `YamaEngine/RHI/RHIReadbackManager.cs` | 900 |
| `Reads` | `RenderPassSequence` | `RenderPassSequence Reads(RHIResource resource)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 928 |
| `Red` | `ClearColorValue` | `static ClearColorValue Red` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 579 |
| `RefCount` | `RHIResourceEntry` | `int RefCount` | `YamaEngine/RHI/RHIResourceTracker.cs` | 66 |
| `Register` | `RHIBarrierTracker` | `void Register(RHIResource resource, RHIResourceState initialState, int numSubresources = 1)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 213 |
| `Register` | `RHIResourceTracker` | `ulong Register(RHIResource resource, RHIResourceCategory category,` | `YamaEngine/RHI/RHIResourceTracker.cs` | 134 |
| `RegisterSpace` | `RHIRootConstants` | `uint RegisterSpace` | `YamaEngine/RHI/RHICore.cs` | 1017 |
| `RegisterSpace` | `RHIRootDescriptor` | `uint RegisterSpace` | `YamaEngine/RHI/RHICore.cs` | 1023 |
| `RegisterSpace` | `RHIRootDescriptorRange` | `uint RegisterSpace` | `YamaEngine/RHI/RHICore.cs` | 1007 |
| `RegisterSpace` | `RHISamplerDesc` | `uint RegisterSpace` | `YamaEngine/RHI/RHICore.cs` | 490 |
| `Release` | `RHIResourcePool` | `void Release(TKey key, TResource resource)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 503 |
| `Release` | `RHIResourceTracker` | `bool Release(ulong id)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 217 |
| `ReleaseAfterFrame` | `RHIDevice` | `void ReleaseAfterFrame(RHIResource resource, RHIFence fence)` | `YamaEngine/RHI/RHIDevice.cs` | 619 |
| `ReleaseResult` | `RHIReadbackManager` | `void ReleaseResult(long requestId)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 392 |
| `Remove` | `RHIResourceSet` | `void Remove(RHIResource resource)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 778 |
| `RemoveCompletedCallback` | `RHIReadbackManager` | `bool RemoveCompletedCallback(long requestId)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 138 |
| `RenderPass` | `RHIGraphicsPipelineDesc` | `RHIRenderPass? RenderPass` | `YamaEngine/RHI/RHICore.cs` | 810 |
| `RenderPassScope` | `RenderPassScope` | `RenderPassScope(RHIRenderPassExecutor executor, RHIRenderPassDesc desc)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 860 |
| `RenderPassSequence` | `RenderPassSequence` | `RenderPassSequence(RHIRenderPassExecutor executor, RHIBarrierTracker barrierTracker = null)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 906 |
| `RenderTargetBlends` | `RHIGraphicsPipelineDesc` | `RHIRenderTargetBlend[] RenderTargetBlends = Array.Empty<RHIRenderTargetBlend>()` | `YamaEngine/RHI/RHICore.cs` | 877 |
| `RenderTargetBlends` | `RHIPipelineStateDesc` | `RHIRenderTargetBlend[]? RenderTargetBlends` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 96 |
| `RenderTargetFormats` | `RHIGraphicPipeDescriptor` | `RHIFormat[] RenderTargetFormats = Array.Empty<RHIFormat>()` | `YamaEngine/RHI/RHIMissingTypes.cs` | 417 |
| `RenderTargetFormats` | `RHIGraphicsPipelineDesc` | `RHIFormat[] RenderTargetFormats` | `YamaEngine/RHI/RHICore.cs` | 816 |
| `RenderTargetFormats` | `RHIPipelineStateDesc` | `RHIPixelFormat[]? RenderTargetFormats` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 124 |
| `RenderTargetWriteMask` | `RHIRenderTargetBlend` | `byte RenderTargetWriteMask` | `YamaEngine/RHI/RHICore.cs` | 320 |
| `RenderTargets` | `RHIBlendDesc` | `RHIRenderTargetBlend[] RenderTargets` | `YamaEngine/RHI/RHICore.cs` | 265 |
| `RenderTargets` | `RHIBlendStateDesc` | `RHIRenderTargetBlendDesc[] RenderTargets = Array.Empty<RHIRenderTargetBlendDesc>()` | `YamaEngine/RHI/RHIMissingTypes.cs` | 383 |
| `RequestBufferReadback` | `RHIReadbackManager` | `long RequestBufferReadback(RHIResource srcBuffer, ulong offset, ulong size)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 247 |
| `RequestFrame` | `ReadbackType` | `ulong RequestFrame` | `YamaEngine/RHI/RHIReadbackManager.cs` | 636 |
| `RequestId` | `ReadbackAllocation` | `long RequestId` | `YamaEngine/RHI/RHIReadbackManager.cs` | 759 |
| `RequestId` | `ReadbackResult` | `long RequestId` | `YamaEngine/RHI/RHIReadbackManager.cs` | 769 |
| `RequestScreenshot` | `RHIReadbackManager` | `long RequestScreenshot(RHIResource srcTexture, int width, int height, RHIFormat format)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 516 |
| `RequestTextureReadback` | `RHIReadbackManager` | `long RequestTextureReadback(RHIResource srcTexture, int mip, int arraySlice,` | `YamaEngine/RHI/RHIReadbackManager.cs` | 275 |
| `RequestTimestampReadback` | `RHIReadbackManager` | `long RequestTimestampReadback(RHIResource queryResultBuffer, ulong offset, int queryCount)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 544 |
| `Reset` | `CopyStats` | `void Reset()` | `YamaEngine/RHI/RHICopyEngine.cs` | 1143 |
| `Reset` | `RHICommandList` | `abstract void Reset(RHIPipelineState? initialState = null)` | `YamaEngine/RHI/RHIDevice.cs` | 149 |
| `Reset` | `RHIRenderPassBuilder` | `RHIRenderPassBuilder Reset()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 86 |
| `Reset` | `ReadbackStats` | `void Reset()` | `YamaEngine/RHI/RHIReadbackManager.cs` | 837 |
| `Reset` | `UploadStats` | `void Reset()` | `YamaEngine/RHI/RHIResourceUploader.cs` | 681 |
| `ResetFence` | `RHIDevice` | `virtual void ResetFence(RHIFence fence)` | `YamaEngine/RHI/RHIDevice.cs` | 655 |
| `ResetTo` | `RHIBarrierTracker` | `void ResetTo(RHIResourceState state)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 66 |
| `Resize` | `RHISwapChain` | `abstract void Resize(int newWidth, int newHeight)` | `YamaEngine/RHI/RHIDevice.cs` | 119 |
| `ResolveStoreOp` | `RenderPassColorAttachment` | `RHIStoreOp ResolveStoreOp` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 542 |
| `ResolveTexture` | `RenderPassColorAttachment` | `RHIResource ResolveTexture` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 541 |
| `Resource` | `RHIBarrier` | `RHIResource Resource` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 921 |
| `Resource` | `RHIBarrierTracker` | `RHIResource Resource` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 41 |
| `Resource` | `RHIDepthStencilView` | `RHIResource Resource` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 1092 |
| `Resource` | `RHIRenderTargetView` | `RHIResource Resource` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 1085 |
| `Resource` | `RHIResourceBarrier` | `RHIResource Resource` | `YamaEngine/RHI/RHICore.cs` | 923 |
| `Resource` | `RHIResourceEntry` | `RHIResource Resource` | `YamaEngine/RHI/RHIResourceTracker.cs` | 58 |
| `Resource` | `RHIResourceLoader` | `RHIResource Resource` | `YamaEngine/RHI/RHIResourceUploader.cs` | 920 |
| `Resource` | `ResourceStateInfo` | `RHIResource Resource` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 957 |
| `ResourceBarrier` | `RHICommandList` | `abstract void ResourceBarrier(RHIResource resource, RHIResourceState stateBefore, RHIResourceState stateAfter, uint subresource = 0xFFFFFFFF)` | `YamaEngine/RHI/RHIDevice.cs` | 153 |
| `ResourceBarrier` | `RHICommandListAdapter` | `void ResourceBarrier(IReadOnlyList<RHIBarrierTracker.RHIBarrier> barriers)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 248 |
| `ResourceHolder` | `RHIResourceLifetimeExtensions` | `ResourceHolder(RHIDevice device, RHIResource res)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 627 |
| `ResourceMinLODClamp` | `RHISRVDesc` | `float ResourceMinLODClamp` | `YamaEngine/RHI/RHICore.cs` | 965 |
| `ResourceStateEntry` | `RHIBarrierTracker` | `ResourceStateEntry(RHIResource resource, bool isTexture, int numSubresources)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 51 |
| `ResultRetrievedCount` | `ReadbackStats` | `int ResultRetrievedCount` | `YamaEngine/RHI/RHIReadbackManager.cs` | 831 |
| `Return` | `CopyCommandListPool` | `void Return(CopyCommandList cmdList)` | `YamaEngine/RHI/RHICopyEngine.cs` | 1028 |
| `Right` | `RHIRect` | `int Right` | `YamaEngine/RHI/RHICore.cs` | 727 |
| `Right` | `RHIScissorRect` | `int Right` | `YamaEngine/RHI/RHICore.cs` | 713 |
| `RootSignature` | `RHIComputePipeDescriptor` | `RHIRootSignatureDesc? RootSignature` | `YamaEngine/RHI/RHIMissingTypes.cs` | 495 |
| `RootSignature` | `RHIComputePipelineDesc` | `RHIRootSignature? RootSignature` | `YamaEngine/RHI/RHICore.cs` | 900 |
| `RootSignature` | `RHIGraphicsPipelineDesc` | `RHIRootSignature? RootSignature` | `YamaEngine/RHI/RHICore.cs` | 812 |
| `RootSignature` | `RHIMeshPipelineDesc` | `RHIRootSignature? RootSignature` | `YamaEngine/RHI/RHICore.cs` | 914 |
| `RootSignature` | `RHIPipelineStateDesc` | `RHIRootSignature? RootSignature` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 113 |
| `RowPitch` | `RHICopyEngine` | `int RowPitch` | `YamaEngine/RHI/RHICopyEngine.cs` | 742 |
| `RowPitch` | `ReadbackAllocation` | `int RowPitch` | `YamaEngine/RHI/RHIReadbackManager.cs` | 762 |
| `RowPitch` | `ReadbackResult` | `int RowPitch` | `YamaEngine/RHI/RHIReadbackManager.cs` | 777 |
| `RowPitch` | `TextureCopyFootprint` | `ulong RowPitch` | `YamaEngine/RHI/RHICopyEngine.cs` | 753 |
| `RowPitch` | `TextureCopyFootprint` | `ulong RowPitch` | `YamaEngine/RHI/RHICopyEngine.cs` | 1259 |
| `SRVCount` | `RHIRootSignatureDesc` | `int SRVCount` | `YamaEngine/RHI/RHICore.cs` | 1039 |
| `SampleCount` | `RHIGraphicsPipelineDesc` | `int SampleCount = 1` | `YamaEngine/RHI/RHICore.cs` | 805 |
| `SampleCount` | `RHIMeshPipelineDesc` | `int SampleCount = 1` | `YamaEngine/RHI/RHICore.cs` | 912 |
| `SampleCount` | `RHIPipelineStateDesc` | `uint SampleCount = 1` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 109 |
| `SampleCount` | `RHISwapChainDesc` | `int SampleCount` | `YamaEngine/RHI/RHICore.cs` | 1064 |
| `SampleCount` | `RHITexture` | `virtual int SampleCount` | `YamaEngine/RHI/RHIDevice.cs` | 39 |
| `SampleCount` | `RHITextureDesc` | `int SampleCount` | `YamaEngine/RHI/RHICore.cs` | 615 |
| `SampleMask` | `RHIPipelineStateDesc` | `uint SampleMask = 0xFFFFFFFF` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 110 |
| `SampleQuality` | `RHITextureDesc` | `int SampleQuality` | `YamaEngine/RHI/RHICore.cs` | 616 |
| `Sampler` | `RHIDescriptorBinding` | `RHISampler Sampler` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 400 |
| `SamplerCount` | `RHIRootSignatureDesc` | `int SamplerCount` | `YamaEngine/RHI/RHICore.cs` | 1040 |
| `Samples` | `RHIRenderPassDesc` | `uint Samples` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 474 |
| `SaveScreenshot` | `RHIReadbackManager` | `bool SaveScreenshot(long requestId, string filePath)` | `YamaEngine/RHI/RHIReadbackManager.cs` | 524 |
| `Scope` | `RenderPassExecutorExtensions` | `static RenderPassScope Scope(this RHIRenderPassExecutor executor, RHIRenderPassDesc desc)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 878 |
| `SemanticIndex` | `RHIInputElement` | `int SemanticIndex` | `YamaEngine/RHI/RHICore.cs` | 764 |
| `SemanticIndex` | `RHIInputLayoutDesc` | `int SemanticIndex` | `YamaEngine/RHI/RHIMissingTypes.cs` | 353 |
| `SemanticName` | `RHIInputElement` | `string SemanticName` | `YamaEngine/RHI/RHICore.cs` | 763 |
| `SemanticName` | `RHIInputLayoutDesc` | `string SemanticName` | `YamaEngine/RHI/RHIMissingTypes.cs` | 352 |
| `SetAccelerationStructure` | `RHICommandList` | `virtual void SetAccelerationStructure(uint rootParameterIndex, object accel)` | `YamaEngine/RHI/RHIDevice.cs` | 250 |
| `SetAdditiveBlend` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetAdditiveBlend()` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 559 |
| `SetAlphaBlend` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetAlphaBlend()` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 542 |
| `SetAmplificationShader` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetAmplificationShader(RHIShader shader)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 476 |
| `SetClearColor` | `RHIRenderPassBuilder` | `RHIRenderPassBuilder SetClearColor(int index, float r, float g, float b, float a)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 198 |
| `SetClearDepth` | `RHIRenderPassBuilder` | `RHIRenderPassBuilder SetClearDepth(float depth)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 255 |
| `SetClearStencil` | `RHIRenderPassBuilder` | `RHIRenderPassBuilder SetClearStencil(uint stencil)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 264 |
| `SetColorAttachmentStates` | `RHIRenderPassBuilder` | `RHIRenderPassBuilder SetColorAttachmentStates(int index,` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 209 |
| `SetComputeRootConstantBuffer` | `RHICommandList` | `virtual void SetComputeRootConstantBuffer(uint rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDevice.cs` | 247 |
| `SetComputeRootConstantBufferView` | `RHICommandList` | `abstract void SetComputeRootConstantBufferView(uint rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDevice.cs` | 187 |
| `SetComputeRootConstantBufferView` | `RHICommandList` | `virtual void SetComputeRootConstantBufferView(int rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDevice.cs` | 331 |
| `SetComputeRootConstantBufferView` | `RHICommandList` | `virtual void SetComputeRootConstantBufferView(uint rootParameterIndex, ulong gpuAddress)` | `YamaEngine/RHI/RHIDevice.cs` | 340 |
| `SetComputeRootDescriptorTable` | `RHICommandList` | `abstract void SetComputeRootDescriptorTable(uint rootParameterIndex, RHIDescriptorHandle handle)` | `YamaEngine/RHI/RHIDevice.cs` | 185 |
| `SetComputeRootDescriptorTable` | `RHICommandList` | `virtual void SetComputeRootDescriptorTable(int rootParameterIndex, RHIDescriptorHandle handle)` | `YamaEngine/RHI/RHIDevice.cs` | 327 |
| `SetComputeRootShaderResourceView` | `RHICommandList` | `virtual void SetComputeRootShaderResourceView(uint rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDevice.cs` | 190 |
| `SetComputeRootShaderResourceView` | `RHICommandList` | `virtual void SetComputeRootShaderResourceView(uint rootParameterIndex, ulong gpuAddress)` | `YamaEngine/RHI/RHIDevice.cs` | 342 |
| `SetComputeRootShaderResourceView` | `RHICommandList` | `virtual void SetComputeRootShaderResourceView(int rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDevice.cs` | 412 |
| `SetComputeRootShaderResourceView` | `RHICommandList` | `virtual void SetComputeRootShaderResourceView(int rootParameterIndex, ulong gpuAddress)` | `YamaEngine/RHI/RHIDevice.cs` | 414 |
| `SetComputeRootSignature` | `RHICommandList` | `abstract void SetComputeRootSignature(RHIRootSignature rootSig)` | `YamaEngine/RHI/RHIDevice.cs` | 183 |
| `SetComputeRootUnorderedAccessView` | `RHICommandList` | `virtual void SetComputeRootUnorderedAccessView(uint rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDevice.cs` | 224 |
| `SetComputeRootUnorderedAccessView` | `RHICommandList` | `virtual void SetComputeRootUnorderedAccessView(uint rootParameterIndex, ulong gpuAddress)` | `YamaEngine/RHI/RHIDevice.cs` | 344 |
| `SetComputeRootUnorderedAccessView` | `RHICommandList` | `virtual void SetComputeRootUnorderedAccessView(int rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDevice.cs` | 416 |
| `SetComputeRootUnorderedAccessView` | `RHICommandList` | `virtual void SetComputeRootUnorderedAccessView(int rootParameterIndex, ulong gpuAddress)` | `YamaEngine/RHI/RHIDevice.cs` | 418 |
| `SetConstantBuffer` | `RHICommandList` | `virtual void SetConstantBuffer(RHIBuffer buffer, uint slot, ulong offset = 0, uint size = 0)` | `YamaEngine/RHI/RHIDevice.cs` | 200 |
| `SetConstantBuffer` | `RHIDeviceImmediateExtensions` | `static void SetConstantBuffer(this RHIDevice d, RHIBuffer buffer, uint slot, ulong offset = 0, uint size = 0)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 67 |
| `SetConstantBuffer` | `RHIDeviceImmediateExtensions` | `static void SetConstantBuffer(this RHIDevice d, int slot, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 69 |
| `SetCullMode` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetCullMode(RHICullMode mode)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 488 |
| `SetCurrentCommandList` | `RHIDevice` | `virtual void SetCurrentCommandList(RHICommandList cmd)` | `YamaEngine/RHI/RHIDevice.cs` | 594 |
| `SetDefaultBlend` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetDefaultBlend()` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 531 |
| `SetDepthAttachment` | `RHIRenderPassBuilder` | `RHIRenderPassBuilder SetDepthAttachment(` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 225 |
| `SetDepthReadOnly` | `RHIRenderPassBuilder` | `RHIRenderPassBuilder SetDepthReadOnly(bool readOnly)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 273 |
| `SetDepthStencilView` | `RHICommandList` | `virtual void SetDepthStencilView(RHIDescriptorHandle dsv)` | `YamaEngine/RHI/RHIDevice.cs` | 228 |
| `SetDepthTest` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetDepthTest(bool enable, bool write, RHICompareFunction func = RHICompareFunction.Less)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 491 |
| `SetDomainShader` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetDomainShader(RHIShader shader)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 470 |
| `SetEventOnCompletion` | `RHIFence` | `virtual bool SetEventOnCompletion(ulong value, IntPtr waitEvent)` | `YamaEngine/RHI/RHIDevice.cs` | 96 |
| `SetFillMode` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetFillMode(RHIFillMode mode)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 485 |
| `SetGeometryShader` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetGeometryShader(RHIShader shader)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 464 |
| `SetGraphicsPipeline` | `RHICommandList` | `virtual void SetGraphicsPipeline(RHIPipelineState pso)` | `YamaEngine/RHI/RHIDevice.cs` | 238 |
| `SetGraphicsPipeline` | `RHICommandList` | `virtual void SetGraphicsPipeline(RHIPipeline pipeline)` | `YamaEngine/RHI/RHIDevice.cs` | 405 |
| `SetGraphicsRootConstantBuffer` | `RHICommandList` | `virtual void SetGraphicsRootConstantBuffer(uint rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDevice.cs` | 244 |
| `SetGraphicsRootConstantBufferView` | `RHICommandList` | `abstract void SetGraphicsRootConstantBufferView(uint rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDevice.cs` | 186 |
| `SetGraphicsRootConstantBufferView` | `RHICommandList` | `virtual void SetGraphicsRootConstantBufferView(int rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDevice.cs` | 329 |
| `SetGraphicsRootConstantBufferView` | `RHICommandList` | `virtual void SetGraphicsRootConstantBufferView(uint rootParameterIndex, ulong gpuAddress)` | `YamaEngine/RHI/RHIDevice.cs` | 339 |
| `SetGraphicsRootDescriptorTable` | `RHICommandList` | `abstract void SetGraphicsRootDescriptorTable(uint rootParameterIndex, RHIDescriptorHandle handle)` | `YamaEngine/RHI/RHIDevice.cs` | 184 |
| `SetGraphicsRootDescriptorTable` | `RHICommandList` | `virtual void SetGraphicsRootDescriptorTable(int rootParameterIndex, RHIDescriptorHandle handle)` | `YamaEngine/RHI/RHIDevice.cs` | 325 |
| `SetGraphicsRootShaderResourceView` | `RHICommandList` | `abstract void SetGraphicsRootShaderResourceView(uint rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDevice.cs` | 188 |
| `SetGraphicsRootShaderResourceView` | `RHICommandList` | `virtual void SetGraphicsRootShaderResourceView(int rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDevice.cs` | 333 |
| `SetGraphicsRootShaderResourceView` | `RHICommandList` | `virtual void SetGraphicsRootShaderResourceView(uint rootParameterIndex, ulong gpuAddress)` | `YamaEngine/RHI/RHIDevice.cs` | 341 |
| `SetGraphicsRootSignature` | `RHICommandList` | `abstract void SetGraphicsRootSignature(RHIRootSignature rootSig)` | `YamaEngine/RHI/RHIDevice.cs` | 182 |
| `SetGraphicsRootUnorderedAccessView` | `RHICommandList` | `abstract void SetGraphicsRootUnorderedAccessView(uint rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDevice.cs` | 189 |
| `SetGraphicsRootUnorderedAccessView` | `RHICommandList` | `virtual void SetGraphicsRootUnorderedAccessView(int rootParameterIndex, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDevice.cs` | 335 |
| `SetGraphicsRootUnorderedAccessView` | `RHICommandList` | `virtual void SetGraphicsRootUnorderedAccessView(uint rootParameterIndex, ulong gpuAddress)` | `YamaEngine/RHI/RHIDevice.cs` | 343 |
| `SetHullShader` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetHullShader(RHIShader shader)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 467 |
| `SetIndexBuffer` | `RHICommandList` | `virtual void SetIndexBuffer(RHIBuffer buffer, RHIFormat format, ulong offset = 0)` | `YamaEngine/RHI/RHIDevice.cs` | 199 |
| `SetInputLayout` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetInputLayout(RHIInputElement[] elements)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 479 |
| `SetLayers` | `RHIRenderPassBuilder` | `RHIRenderPassBuilder SetLayers(uint layers)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 121 |
| `SetMeshShader` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetMeshShader(RHIShader shader)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 473 |
| `SetName` | `RHIDebugExtensions` | `static void SetName(this RHIDevice device, RHIResource resource, string name)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 809 |
| `SetName` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetName(string name)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 576 |
| `SetName` | `RHIRenderPassBuilder` | `RHIRenderPassBuilder SetName(string name)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 128 |
| `SetName` | `RHIResourceTracker` | `void SetName(ulong id, string name)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 238 |
| `SetNoBlend` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetNoBlend()` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 525 |
| `SetPipelineState` | `RHICommandList` | `abstract void SetPipelineState(RHIPipelineState pso)` | `YamaEngine/RHI/RHIDevice.cs` | 181 |
| `SetPipelineState` | `RHIDeviceImmediateExtensions` | `static void SetPipelineState(this RHIDevice d, RHIPipelineState pso)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 81 |
| `SetPixelShader` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetPixelShader(RHIShader shader)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 461 |
| `SetRaytracingPipeline` | `RHIRayTracingCommandListExtensions` | `static void SetRaytracingPipeline(this RHICommandList cmd,` | `YamaEngine/Rendering/RayTracingReflections.cs` | 215 |
| `SetRenderTarget` | `RHICommandList` | `virtual void SetRenderTarget(RHITexture? target, RHITexture? depthStencil = null)` | `YamaEngine/RHI/RHIDevice.cs` | 194 |
| `SetRenderTarget` | `RHIDeviceImmediateExtensions` | `static void SetRenderTarget(this RHIDevice d, RHITexture rt, RHITexture? dsv = null)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 92 |
| `SetRenderTargetFormats` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetRenderTargetFormats(RHIFormat[] formats, RHIFormat dsvFormat = RHIFormat.Unknown)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 507 |
| `SetRenderTargets` | `RHICommandList` | `virtual void SetRenderTargets(RHITexture[] renderTargets, RHITexture? depthStencil = null)` | `YamaEngine/RHI/RHIDevice.cs` | 193 |
| `SetRenderTargets` | `RHICommandListAdapter` | `void SetRenderTargets(RHIRenderTargetView[] rtvs, RHIDepthStencilView? dsv)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 258 |
| `SetRenderTargets` | `RHIDeviceImmediateExtensions` | `static void SetRenderTargets(this RHIDevice d, RHITexture[] rts, RHITexture? dsv = null)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 90 |
| `SetResourceName` | `RHIDevice` | `virtual void SetResourceName(RHIResource resource, string name)` | `YamaEngine/RHI/RHIDevice.cs` | 661 |
| `SetRootSignature` | `RHIDeviceImmediateExtensions` | `static void SetRootSignature(this RHIDevice d, RHIRootSignature rs, bool isCompute = false)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 83 |
| `SetSampleCount` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetSampleCount(uint count)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 514 |
| `SetSampler` | `RHICommandList` | `virtual void SetSampler(uint slot, RHISamplerDesc desc)` | `YamaEngine/RHI/RHIDevice.cs` | 218 |
| `SetSampler` | `RHIDeviceImmediateExtensions` | `static void SetSampler(this RHIDevice d, int slot, RHISamplerDesc desc)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 75 |
| `SetSamples` | `RHIRenderPassBuilder` | `RHIRenderPassBuilder SetSamples(uint samples)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 112 |
| `SetScissor` | `RHICommandListAdapter` | `void SetScissor(RHIRect scissor)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 262 |
| `SetScissorRect` | `RHICommandList` | `void SetScissorRect(int left, int top, int right, int bottom)` | `YamaEngine/RHI/RHIDevice.cs` | 296 |
| `SetScissorRect` | `RHICommandList` | `void SetScissorRect(RHIScissorRect rect)` | `YamaEngine/RHI/RHIDevice.cs` | 369 |
| `SetScissorRects` | `RHICommandList` | `void SetScissorRects(RHIRect[] rects)` | `YamaEngine/RHI/RHIDevice.cs` | 297 |
| `SetScissorRects` | `RHICommandList` | `void SetScissorRects(RHIScissorRect[] rects)` | `YamaEngine/RHI/RHIDevice.cs` | 373 |
| `SetShaderResource` | `RHICommandList` | `virtual void SetShaderResource(RHIBuffer buffer, uint slot)` | `YamaEngine/RHI/RHIDevice.cs` | 201 |
| `SetShaderResource` | `RHICommandList` | `virtual void SetShaderResource(RHITexture texture, uint slot)` | `YamaEngine/RHI/RHIDevice.cs` | 202 |
| `SetShaderResource` | `RHIDeviceImmediateExtensions` | `static void SetShaderResource(this RHIDevice d, int slot, RHITexture tex)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 27 |
| `SetShaderResource` | `RHIDeviceImmediateExtensions` | `static void SetShaderResource(this RHIDevice d, int slot, RHIBuffer buf)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 29 |
| `SetShaderResource` | `RHIDeviceImmediateExtensions` | `static void SetShaderResource(this RHIDevice d, int slot, object res)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 31 |
| `SetShaderResource` | `RHIDeviceImmediateExtensions` | `static void SetShaderResource(this RHIDevice d, int slot, RHITexture tex, int mipLevel)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 56 |
| `SetShaderResourceView` | `RHICommandList` | `virtual void SetShaderResourceView(RHIBuffer buffer, uint slot)` | `YamaEngine/RHI/RHIDevice.cs` | 203 |
| `SetShaderResourceView` | `RHICommandList` | `virtual void SetShaderResourceView(RHITexture texture, uint slot)` | `YamaEngine/RHI/RHIDevice.cs` | 204 |
| `SetShaderResourceView` | `RHICommandList` | `virtual void SetShaderResourceView(ShaderStage stage, int slot, RHITexture texture)` | `YamaEngine/RHI/RHIDevice.cs` | 208 |
| `SetShaderResourceView` | `RHICommandList` | `virtual void SetShaderResourceView(ShaderStage stage, int slot, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDevice.cs` | 210 |
| `SetShaderResourceView` | `RHIDeviceImmediateExtensions` | `static void SetShaderResourceView(this RHIDevice d, int slot, RHITexture tex)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 62 |
| `SetShaderResourceView` | `RHIDeviceImmediateExtensions` | `static void SetShaderResourceView(this RHIDevice d, int slot, RHIBuffer buf)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 64 |
| `SetShadingRate` | `RHIDeviceImmediateExtensions` | `static void SetShadingRate(this RHIDevice d, int x, int y = 0, int combiner = 0)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 148 |
| `SetShadingRateImage` | `RHIDeviceImmediateExtensions` | `static void SetShadingRateImage(this RHIDevice d, RHITexture? image = null, int combiner = 0)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 149 |
| `SetSize` | `RHIRenderPassBuilder` | `RHIRenderPassBuilder SetSize(uint width, uint height)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 104 |
| `SetState` | `RHIBarrierTracker` | `void SetState(RHIResource resource, RHIResourceState state, int numSubresources = 1)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 245 |
| `SetStencilTest` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetStencilTest(bool enable, RHIStencilOpDesc front, RHIStencilOpDesc back)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 499 |
| `SetTexture` | `RHICommandList` | `virtual void SetTexture(uint slot, RHITexture texture)` | `YamaEngine/RHI/RHIDevice.cs` | 240 |
| `SetTopology` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetTopology(RHIPrimitiveTopology topo)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 482 |
| `SetUnorderedAccessView` | `RHICommandList` | `virtual void SetUnorderedAccessView(RHIBuffer buffer, uint slot)` | `YamaEngine/RHI/RHIDevice.cs` | 205 |
| `SetUnorderedAccessView` | `RHICommandList` | `virtual void SetUnorderedAccessView(RHITexture texture, uint slot)` | `YamaEngine/RHI/RHIDevice.cs` | 206 |
| `SetUnorderedAccessView` | `RHICommandList` | `virtual void SetUnorderedAccessView(ShaderStage stage, int slot, RHITexture texture)` | `YamaEngine/RHI/RHIDevice.cs` | 212 |
| `SetUnorderedAccessView` | `RHICommandList` | `virtual void SetUnorderedAccessView(ShaderStage stage, int slot, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDevice.cs` | 214 |
| `SetUnorderedAccessView` | `RHIDeviceImmediateExtensions` | `static void SetUnorderedAccessView(this RHIDevice d, int slot, RHITexture tex)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 41 |
| `SetUnorderedAccessView` | `RHIDeviceImmediateExtensions` | `static void SetUnorderedAccessView(this RHIDevice d, int slot, RHIBuffer buf)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 43 |
| `SetUnorderedAccessView` | `RHIDeviceImmediateExtensions` | `static void SetUnorderedAccessView(this RHIDevice d, int slot, object res)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 45 |
| `SetUnorderedAccessView` | `RHIDeviceImmediateExtensions` | `static void SetUnorderedAccessView(this RHIDevice d, int slot, RHITexture tex, int mipLevel)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 59 |
| `SetVertexBuffer` | `RHICommandList` | `virtual void SetVertexBuffer(uint slot, RHIBuffer buffer, uint stride, ulong offset = 0)` | `YamaEngine/RHI/RHIDevice.cs` | 198 |
| `SetVertexBuffer` | `RHICommandList` | `virtual void SetVertexBuffer(uint slot, RHIBuffer buffer, int stride, ulong offset = 0)` | `YamaEngine/RHI/RHIDevice.cs` | 409 |
| `SetVertexShader` | `RHIPipelineStateBuilder` | `RHIPipelineStateBuilder SetVertexShader(RHIShader shader)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 458 |
| `SetViewport` | `RHICommandList` | `void SetViewport(float x, float y, float w, float h, float minZ = 0f, float maxZ = 1f)` | `YamaEngine/RHI/RHIDevice.cs` | 292 |
| `SetViewport` | `RHICommandList` | `void SetViewport(RHIViewport vp)` | `YamaEngine/RHI/RHIDevice.cs` | 294 |
| `SetViewport` | `RHICommandListAdapter` | `void SetViewport(RHIViewport viewport)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 261 |
| `SetViewport` | `RHIDeviceImmediateExtensions` | `static void SetViewport(this RHIDevice d, float x, float y, float w, float h)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 88 |
| `SetViewports` | `RHICommandList` | `void SetViewports(RHIViewport[] vps)` | `YamaEngine/RHI/RHIDevice.cs` | 295 |
| `SetupRenderTarget` | `BarrierTrackerExtensions` | `static void SetupRenderTarget(this RHIBarrierTracker tracker,` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1119 |
| `Severity` | `OptimizationSuggestion` | `SuggestionSeverity Severity` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1570 |
| `ShaderIdentifierSize` | `RHIRayTracingPipeline` | `abstract int ShaderIdentifierSize` | `YamaEngine/Rendering/RayTracingReflections.cs` | 114 |
| `ShaderLibrary` | `RHIRayTracingPipelineDesc` | `RHIShaderBytecode? ShaderLibrary` | `YamaEngine/Rendering/RayTracingReflections.cs` | 80 |
| `ShaderModel` | `RHIDeviceInfo` | `string ShaderModel` | `YamaEngine/RHI/RHIMissingTypes.cs` | 190 |
| `ShaderRegister` | `RHIRootConstants` | `uint ShaderRegister` | `YamaEngine/RHI/RHICore.cs` | 1016 |
| `ShaderRegister` | `RHIRootDescriptor` | `uint ShaderRegister` | `YamaEngine/RHI/RHICore.cs` | 1022 |
| `ShaderRegister` | `RHISamplerDesc` | `uint ShaderRegister` | `YamaEngine/RHI/RHICore.cs` | 489 |
| `ShaderResources` | `RHIRootSignatureDesc` | `RHIRootDescriptorRange[]? ShaderResources` | `YamaEngine/RHI/RHICore.cs` | 1038 |
| `ShaderVisibility` | `RHIRootParameter` | `RHIShaderVisibility ShaderVisibility` | `YamaEngine/RHI/RHICore.cs` | 991 |
| `ShaderVisibility` | `RHISamplerDesc` | `RHIShaderVisibility ShaderVisibility` | `YamaEngine/RHI/RHICore.cs` | 491 |
| `ShaderVisible` | `RHIDescriptorHeap` | `virtual bool ShaderVisible` | `YamaEngine/RHI/RHIDevice.cs` | 56 |
| `Shadow` | `RHIRasterizerDesc` | `static RHIRasterizerDesc Shadow` | `YamaEngine/RHI/RHICore.cs` | 462 |
| `ShadowComparison` | `RHISamplerDesc` | `bool ShadowComparison` | `YamaEngine/RHI/RHICore.cs` | 486 |
| `ShadowSampler` | `RHISamplerDesc` | `static RHISamplerDesc ShadowSampler` | `YamaEngine/RHI/RHICore.cs` | 535 |
| `SharedSystemMemory` | `RHIDevice` | `abstract ulong SharedSystemMemory` | `YamaEngine/RHI/RHIDevice.cs` | 441 |
| `SharedSystemMemory` | `RHIDeviceInfo` | `ulong SharedSystemMemory` | `YamaEngine/RHI/RHIMissingTypes.cs` | 188 |
| `Signal` | `RHICommandQueue` | `abstract void Signal(RHIFence fence, ulong value)` | `YamaEngine/RHI/RHIDevice.cs` | 132 |
| `Signal` | `RHIFence` | `abstract void Signal(ulong value)` | `YamaEngine/RHI/RHIDevice.cs` | 95 |
| `Simple` | `RHIRenderPassBuilder` | `static RHIRenderPassDesc Simple(RHIResource color, RHIResource depth,` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 340 |
| `Size` | `RHIBuffer` | `override ulong Size` | `YamaEngine/RHI/RHIDevice.cs` | 25 |
| `Size` | `RHIBufferDesc` | `ulong Size` | `YamaEngine/RHI/RHICore.cs` | 561 |
| `Size` | `RHICopyEngine` | `ulong Size` | `YamaEngine/RHI/RHICopyEngine.cs` | 737 |
| `Size` | `RHIDescriptorBinding` | `ulong Size` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 402 |
| `Size` | `RHIResource` | `virtual ulong Size` | `YamaEngine/RHI/RHIDevice.cs` | 19 |
| `Size` | `ReadbackAllocation` | `ulong Size` | `YamaEngine/RHI/RHIReadbackManager.cs` | 758 |
| `Size` | `ReadbackResult` | `ulong Size` | `YamaEngine/RHI/RHIReadbackManager.cs` | 773 |
| `Size` | `ReadbackType` | `ulong Size` | `YamaEngine/RHI/RHIReadbackManager.cs` | 635 |
| `Size` | `UploadAllocation` | `ulong Size` | `YamaEngine/RHI/RHICopyEngine.cs` | 962 |
| `SizeInBytes` | `RHIBufferDesc` | `ulong SizeInBytes` | `YamaEngine/RHI/RHICore.cs` | 554 |
| `SizeInBytes` | `RHICBVDesc` | `uint SizeInBytes` | `YamaEngine/RHI/RHICore.cs` | 939 |
| `SkippedByDecay` | `BarrierStats` | `int SkippedByDecay` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 947 |
| `SkippedByPromotion` | `BarrierStats` | `int SkippedByPromotion` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 946 |
| `SlicePitch` | `RHICopyEngine` | `int SlicePitch` | `YamaEngine/RHI/RHICopyEngine.cs` | 743 |
| `SlicePitch` | `ReadbackType` | `int RowPitch, SlicePitch` | `YamaEngine/RHI/RHIReadbackManager.cs` | 634 |
| `SlopeScaledDepthBias` | `RHIGraphicsPipelineDesc` | `float SlopeScaledDepthBias` | `YamaEngine/RHI/RHICore.cs` | 886 |
| `SlopeScaledDepthBias` | `RHIPipelineStateDesc` | `float SlopeScaledDepthBias = 0` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 87 |
| `SlopeScaledDepthBias` | `RHIRasterizerDesc` | `float SlopeScaledDepthBias` | `YamaEngine/RHI/RHICore.cs` | 435 |
| `SlopeScaledDepthBias` | `RHIRasterizerState` | `float SlopeScaledDepthBias` | `YamaEngine/RHI/RHIMissingTypes.cs` | 292 |
| `SlopeScaledDepthBias` | `RHIRasterizerStateDesc` | `float SlopeScaledDepthBias` | `YamaEngine/RHI/RHIMissingTypes.cs` | 393 |
| `Slot` | `RHIDescriptorBinding` | `uint Slot` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 396 |
| `Source` | `RHIShaderDesc` | `string Source` | `YamaEngine/RHI/RHIMissingTypes.cs` | 248 |
| `SourceState` | `RHIBarrier` | `RHIResourceState SourceState` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 923 |
| `Span` | `UploadAllocation` | `unsafe Span<byte> Span` | `YamaEngine/RHI/RHICopyEngine.cs` | 967 |
| `SrcArray` | `RHICopyEngine` | `int SrcArray` | `YamaEngine/RHI/RHICopyEngine.cs` | 746 |
| `SrcArraySlice` | `RHICopyEngine` | `int SrcMip, SrcArraySlice` | `YamaEngine/RHI/RHICopyEngine.cs` | 738 |
| `SrcArraySlice` | `ReadbackType` | `int SrcMip, SrcArraySlice` | `YamaEngine/RHI/RHIReadbackManager.cs` | 631 |
| `SrcBlend` | `RHIRenderTargetBlend` | `RHIBlend SrcBlend` | `YamaEngine/RHI/RHICore.cs` | 314 |
| `SrcBlend` | `RHIRenderTargetBlendDesc` | `RHIBlendOp SrcBlend` | `YamaEngine/RHI/RHIMissingTypes.cs` | 369 |
| `SrcBlendAlpha` | `RHIRenderTargetBlend` | `RHIBlend SrcBlendAlpha` | `YamaEngine/RHI/RHICore.cs` | 317 |
| `SrcBlendAlpha` | `RHIRenderTargetBlendDesc` | `RHIBlendOp SrcBlendAlpha` | `YamaEngine/RHI/RHIMissingTypes.cs` | 372 |
| `SrcOffset` | `RHICopyEngine` | `ulong SrcOffset` | `YamaEngine/RHI/RHICopyEngine.cs` | 734 |
| `SrcOffset` | `ReadbackType` | `ulong SrcOffset` | `YamaEngine/RHI/RHIReadbackManager.cs` | 630 |
| `SrcResource` | `RHICopyEngine` | `RHIResource SrcResource` | `YamaEngine/RHI/RHICopyEngine.cs` | 731 |
| `SrcResource` | `ReadbackType` | `RHIResource SrcResource` | `YamaEngine/RHI/RHIReadbackManager.cs` | 629 |
| `Stage` | `RHIShader` | `RHIShaderStage Stage` | `YamaEngine/RHI/RHICore.cs` | 1078 |
| `Stage` | `RHIShaderBytecode` | `RHIShaderStage Stage` | `YamaEngine/RHI/RHICore.cs` | 747 |
| `Stage` | `RHIShaderDesc` | `RHIShaderStage Stage` | `YamaEngine/RHI/RHIMissingTypes.cs` | 246 |
| `StartHandle` | `RHIDescriptorHeap` | `RHIDescriptorHandle StartHandle` | `YamaEngine/RHI/RHIDevice.cs` | 58 |
| `StartHandle` | `RHIDescriptorTable` | `readonly ulong StartHandle` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 76 |
| `StartStreamingTexture` | `StreamingTextureState` | `void StartStreamingTexture(RHIResource texture, byte[] fullData,` | `YamaEngine/RHI/RHIResourceUploader.cs` | 427 |
| `State` | `RHIResourceEntry` | `RHIResourceState State` | `YamaEngine/RHI/RHIResourceTracker.cs` | 60 |
| `State` | `RHIResourceLoader` | `LoadState State` | `YamaEngine/RHI/RHIResourceUploader.cs` | 921 |
| `StateAfter` | `RHIResourceBarrier` | `RHIResourceState StateAfter` | `YamaEngine/RHI/RHICore.cs` | 925 |
| `StateBefore` | `RHIResourceBarrier` | `RHIResourceState StateBefore` | `YamaEngine/RHI/RHICore.cs` | 924 |
| `StaticSamplers` | `RHIGraphicsPipelineDesc` | `RHISamplerDesc[] StaticSamplers = Array.Empty<RHISamplerDesc>()` | `YamaEngine/RHI/RHICore.cs` | 808 |
| `StaticSamplers` | `RHIRootSignatureDesc` | `RHISamplerDesc[] StaticSamplers = Array.Empty<RHISamplerDesc>()` | `YamaEngine/RHI/RHICore.cs` | 1029 |
| `Stats` | `RHIBarrierTracker` | `ref readonly BarrierStats Stats` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 110 |
| `Stats` | `RHICopyEngine` | `ref readonly CopyStats Stats` | `YamaEngine/RHI/RHICopyEngine.cs` | 71 |
| `Stats` | `RHIDescriptorAllocator` | `ref DescriptorAllocatorStats Stats` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 199 |
| `Stats` | `RHIPipelineStateManager` | `ref PipelineStateManagerStats Stats` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 255 |
| `Stats` | `RHIReadbackManager` | `ref readonly ReadbackStats Stats` | `YamaEngine/RHI/RHIReadbackManager.cs` | 79 |
| `Stats` | `RHIRenderPassExecutor` | `RenderPassStats Stats` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 631 |
| `Stats` | `RHIResourceTracker` | `ref ResourceTrackerStats Stats` | `YamaEngine/RHI/RHIResourceTracker.cs` | 122 |
| `Stats` | `RHIResourceUploader` | `ref readonly UploadStats Stats` | `YamaEngine/RHI/RHIResourceUploader.cs` | 68 |
| `Stencil` | `RHIClearValue` | `byte Stencil` | `YamaEngine/RHI/RHICore.cs` | 675 |
| `StencilDepthFailOp` | `RHIDepthStencilOp` | `RHIStencilOp StencilDepthFailOp` | `YamaEngine/RHI/RHICore.cs` | 390 |
| `StencilDepthFailOp` | `RHIStencilOpDesc` | `RHIStencilOp StencilDepthFailOp` | `YamaEngine/RHI/RHICore.cs` | 1104 |
| `StencilEnable` | `RHIDepthDesc` | `bool StencilEnable` | `YamaEngine/RHI/RHICore.cs` | 409 |
| `StencilEnable` | `RHIDepthStencilDesc` | `bool StencilEnable` | `YamaEngine/RHI/RHICore.cs` | 343 |
| `StencilEnable` | `RHIDepthStencilState` | `bool StencilEnable` | `YamaEngine/RHI/RHIMissingTypes.cs` | 325 |
| `StencilEnable` | `RHIDepthStencilStateDesc` | `bool StencilEnable` | `YamaEngine/RHI/RHIMissingTypes.cs` | 403 |
| `StencilEnable` | `RHIGraphicsPipelineDesc` | `bool StencilEnable` | `YamaEngine/RHI/RHICore.cs` | 881 |
| `StencilEnable` | `RHIPipelineStateDesc` | `bool StencilEnable = false` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 102 |
| `StencilFailOp` | `RHIDepthStencilOp` | `RHIStencilOp StencilFailOp` | `YamaEngine/RHI/RHICore.cs` | 389 |
| `StencilFailOp` | `RHIStencilOpDesc` | `RHIStencilOp StencilFailOp` | `YamaEngine/RHI/RHICore.cs` | 1103 |
| `StencilFunc` | `RHIDepthStencilOp` | `RHIComparison StencilFunc` | `YamaEngine/RHI/RHICore.cs` | 392 |
| `StencilFunc` | `RHIStencilOpDesc` | `RHIComparisonFunc StencilFunc` | `YamaEngine/RHI/RHICore.cs` | 1106 |
| `StencilLoadOp` | `RenderPassDepthAttachment` | `RHILoadOp StencilLoadOp` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 557 |
| `StencilPassOp` | `RHIDepthStencilOp` | `RHIStencilOp StencilPassOp` | `YamaEngine/RHI/RHICore.cs` | 391 |
| `StencilPassOp` | `RHIStencilOpDesc` | `RHIStencilOp StencilPassOp` | `YamaEngine/RHI/RHICore.cs` | 1105 |
| `StencilReadMask` | `RHIDepthDesc` | `byte StencilReadMask` | `YamaEngine/RHI/RHICore.cs` | 410 |
| `StencilReadMask` | `RHIDepthStencilDesc` | `byte StencilReadMask` | `YamaEngine/RHI/RHICore.cs` | 344 |
| `StencilStoreOp` | `RenderPassDepthAttachment` | `RHIStoreOp StencilStoreOp` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 558 |
| `StencilWriteMask` | `RHIDepthDesc` | `byte StencilWriteMask` | `YamaEngine/RHI/RHICore.cs` | 411 |
| `StencilWriteMask` | `RHIDepthStencilDesc` | `byte StencilWriteMask` | `YamaEngine/RHI/RHICore.cs` | 345 |
| `StorageBufferAlignment` | `RHIDeviceCapabilities` | `int StorageBufferAlignment` | `YamaEngine/RHI/RHIMissingTypes.cs` | 213 |
| `StoreOp` | `RenderPassColorAttachment` | `RHIStoreOp StoreOp` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 540 |
| `StreamingTextureCount` | `UploadStats` | `int StreamingTextureCount` | `YamaEngine/RHI/RHIResourceUploader.cs` | 677 |
| `Stride` | `RHIBuffer` | `virtual uint Stride` | `YamaEngine/RHI/RHIDevice.cs` | 26 |
| `Stride` | `RHIBufferDesc` | `ulong Stride` | `YamaEngine/RHI/RHICore.cs` | 558 |
| `Stride` | `RHIShaderBindingTable` | `uint Stride` | `YamaEngine/Rendering/RayTracingReflections.cs` | 179 |
| `StructureByteStride` | `RHIBufferDesc` | `ulong StructureByteStride` | `YamaEngine/RHI/RHICore.cs` | 577 |
| `SubmittedCount` | `ReadbackStats` | `int SubmittedCount` | `YamaEngine/RHI/RHIReadbackManager.cs` | 829 |
| `SubresourceStates` | `RHIBarrierTracker` | `RHIResourceState[] SubresourceStates` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 42 |
| `SubresourceStates` | `ResourceStateInfo` | `RHIResourceState[] SubresourceStates` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 962 |
| `Suggestions` | `BarrierOptimizationAnalyzer` | `IReadOnlyList<OptimizationSuggestion> Suggestions` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1413 |
| `SupportsBindless` | `RHIDevice` | `virtual bool SupportsBindless()` | `YamaEngine/RHI/RHIDevice.cs` | 714 |
| `SupportsBindless` | `RHIDeviceCapabilities` | `bool SupportsBindless` | `YamaEngine/RHI/RHIMissingTypes.cs` | 224 |
| `SupportsBlendable` | `RHIFormatProperties` | `bool SupportsBlendable` | `YamaEngine/RHI/RHIMissingTypes.cs` | 176 |
| `SupportsDepthStencil` | `RHIFormatProperties` | `bool SupportsDepthStencil` | `YamaEngine/RHI/RHIMissingTypes.cs` | 174 |
| `SupportsFormatUsage` | `RHIDeviceQueryExtensions` | `static bool SupportsFormatUsage(this RHIDevice device, RHIFormat format,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 686 |
| `SupportsGeometryShader` | `RHIDevice` | `virtual bool SupportsGeometryShader()` | `YamaEngine/RHI/RHIDevice.cs` | 713 |
| `SupportsGeometryShader` | `RHIDeviceCapabilities` | `bool SupportsGeometryShader` | `YamaEngine/RHI/RHIMissingTypes.cs` | 220 |
| `SupportsMeshShader` | `RHIDevice` | `virtual bool SupportsMeshShader` | `YamaEngine/RHI/RHIDevice.cs` | 445 |
| `SupportsMeshShader` | `RHIDeviceCapabilities` | `bool SupportsMeshShader` | `YamaEngine/RHI/RHIMissingTypes.cs` | 221 |
| `SupportsMeshShaders` | `RHIDevice` | `abstract bool SupportsMeshShaders` | `YamaEngine/RHI/RHIDevice.cs` | 443 |
| `SupportsMeshShaders` | `RHIDeviceCapabilities` | `bool SupportsMeshShaders` | `YamaEngine/RHI/RHIMissingTypes.cs` | 227 |
| `SupportsMultisampling` | `RHIFormatProperties` | `bool SupportsMultisampling` | `YamaEngine/RHI/RHIMissingTypes.cs` | 177 |
| `SupportsRayTracing` | `RHIDevice` | `abstract bool SupportsRayTracing` | `YamaEngine/RHI/RHIDevice.cs` | 446 |
| `SupportsRayTracing` | `RHIDeviceCapabilities` | `bool SupportsRayTracing` | `YamaEngine/RHI/RHIMissingTypes.cs` | 222 |
| `SupportsRaytracing` | `RHIDeviceCapabilities` | `bool SupportsRaytracing` | `YamaEngine/RHI/RHIMissingTypes.cs` | 229 |
| `SupportsRenderTarget` | `RHIFormatProperties` | `bool SupportsRenderTarget` | `YamaEngine/RHI/RHIMissingTypes.cs` | 173 |
| `SupportsSamplerFeedback` | `RHIDevice` | `abstract bool SupportsSamplerFeedback` | `YamaEngine/RHI/RHIDevice.cs` | 448 |
| `SupportsShaderResource` | `RHIFormatProperties` | `bool SupportsShaderResource` | `YamaEngine/RHI/RHIMissingTypes.cs` | 172 |
| `SupportsSuperResolution` | `RHIDeviceImmediateExtensions` | `static bool SupportsSuperResolution(this RHIDevice d)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 156 |
| `SupportsTessellation` | `RHIDevice` | `virtual bool SupportsTessellation()` | `YamaEngine/RHI/RHIDevice.cs` | 712 |
| `SupportsTessellation` | `RHIDeviceCapabilities` | `bool SupportsTessellation` | `YamaEngine/RHI/RHIMissingTypes.cs` | 219 |
| `SupportsUnorderedAccess` | `RHIFormatProperties` | `bool SupportsUnorderedAccess` | `YamaEngine/RHI/RHIMissingTypes.cs` | 175 |
| `SupportsVRS` | `RHIDeviceCapabilities` | `bool SupportsVRS` | `YamaEngine/RHI/RHIMissingTypes.cs` | 228 |
| `SupportsVariableRateShading` | `RHIDevice` | `abstract bool SupportsVariableRateShading` | `YamaEngine/RHI/RHIDevice.cs` | 447 |
| `SupportsVariableRateShading` | `RHIDeviceCapabilities` | `bool SupportsVariableRateShading` | `YamaEngine/RHI/RHIMissingTypes.cs` | 223 |
| `SwapEffect` | `RHISwapChainDesc` | `RHISwapEffect SwapEffect` | `YamaEngine/RHI/RHICore.cs` | 1063 |
| `SyncUploadCount` | `UploadStats` | `int SyncUploadCount` | `YamaEngine/RHI/RHIResourceUploader.cs` | 671 |
| `TargetFrameIndex` | `ReadbackType` | `int TargetFrameIndex` | `YamaEngine/RHI/RHIReadbackManager.cs` | 637 |
| `TargetMipLevel` | `StreamingTextureState` | `int TargetMipLevel` | `YamaEngine/RHI/RHIResourceUploader.cs` | 418 |
| `TargetState` | `RHIBarrier` | `RHIResourceState TargetState` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 924 |
| `TexelBufferAlignment` | `RHIDeviceCapabilities` | `int TexelBufferAlignment` | `YamaEngine/RHI/RHIMissingTypes.cs` | 214 |
| `Texture` | `RHIDescriptorBinding` | `RHITexture Texture` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 399 |
| `Texture` | `RenderPassColorAttachment` | `RHIResource Texture` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 537 |
| `Texture` | `RenderPassDepthAttachment` | `RHIResource Texture` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 553 |
| `Texture` | `StreamingTextureState` | `RHIResource Texture` | `YamaEngine/RHI/RHIResourceUploader.cs` | 416 |
| `TextureAlignment` | `RHICopyEngine` | `const ulong TextureAlignment = 512` | `YamaEngine/RHI/RHICopyEngine.cs` | 45 |
| `TextureCopyFootprint` | `TextureCopyFootprint` | `static implicit operator RHICopyEngineUtil.TextureCopyFootprint(TextureCopyFootprint f)` | `YamaEngine/RHI/RHICopyEngine.cs` | 760 |
| `TextureDesc` | `RHIResource` | `virtual RHITextureDesc? TextureDesc` | `YamaEngine/RHI/RHIDevice.cs` | 15 |
| `TextureReadbackCount` | `ReadbackStats` | `int TextureReadbackCount` | `YamaEngine/RHI/RHIReadbackManager.cs` | 828 |
| `TextureToBufferCount` | `CopyStats` | `int TextureToBufferCount` | `YamaEngine/RHI/RHICopyEngine.cs` | 1136 |
| `TextureToTextureCount` | `CopyStats` | `int TextureToTextureCount` | `YamaEngine/RHI/RHICopyEngine.cs` | 1135 |
| `TextureUploadCount` | `CopyStats` | `int TextureUploadCount` | `YamaEngine/RHI/RHICopyEngine.cs` | 1133 |
| `TickFrame` | `RHIPipelineStateManager` | `void TickFrame(long frameIndex)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 363 |
| `TickFrame` | `RHIResourceTracker` | `void TickFrame(long frameIndex, Action<RHIResource> destroyCallback)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 248 |
| `ToArray` | `ReadbackResult` | `byte[] ToArray()` | `YamaEngine/RHI/RHIReadbackManager.cs` | 789 |
| `ToDebugString` | `PassDependencyGraph` | `string ToDebugString()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 1055 |
| `ToDetailedString` | `RHIRenderPassDesc` | `string ToDetailedString()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 506 |
| `ToString` | `ClearColorValue` | `override string ToString()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 583 |
| `ToString` | `CopyStats` | `override string ToString()` | `YamaEngine/RHI/RHICopyEngine.cs` | 1171 |
| `ToString` | `DescriptorAllocatorStats` | `override string ToString()` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 99 |
| `ToString` | `OptimizationSuggestion` | `override string ToString()` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1574 |
| `ToString` | `PipelineStateManagerStats` | `override string ToString()` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 54 |
| `ToString` | `RHIBarrier` | `override string ToString()` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 927 |
| `ToString` | `RHIPipelineStateKey` | `override string ToString()` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 39 |
| `ToString` | `RHIRenderPassDesc` | `override string ToString()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 499 |
| `ToString` | `ReadbackResult` | `override string ToString()` | `YamaEngine/RHI/RHIReadbackManager.cs` | 813 |
| `ToString` | `ReadbackStats` | `override string ToString()` | `YamaEngine/RHI/RHIReadbackManager.cs` | 863 |
| `ToString` | `RenderPassStats` | `override string ToString()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 846 |
| `ToString` | `ResourceTrackerStats` | `override string ToString()` | `YamaEngine/RHI/RHIResourceTracker.cs` | 82 |
| `ToString` | `UploadStats` | `override string ToString()` | `YamaEngine/RHI/RHIResourceUploader.cs` | 707 |
| `Top` | `RHIRect` | `int Top` | `YamaEngine/RHI/RHICore.cs` | 726 |
| `Top` | `RHIScissorRect` | `int Top` | `YamaEngine/RHI/RHICore.cs` | 712 |
| `TopLeftX` | `RHIViewport` | `float TopLeftX` | `YamaEngine/RHI/RHICore.cs` | 692 |
| `TopLeftY` | `RHIViewport` | `float TopLeftY` | `YamaEngine/RHI/RHICore.cs` | 693 |
| `TopologicalSort` | `PassDependencyGraph` | `List<int> TopologicalSort()` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 1026 |
| `Topology` | `RHIGraphicsPipelineDesc` | `RHIPrimitiveTopology Topology` | `YamaEngine/RHI/RHICore.cs` | 844 |
| `Topology` | `RHIPipelineStateDesc` | `RHIPrimitiveTopology Topology = RHIPrimitiveTopology.TriangleList` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 79 |
| `TotalAllocated` | `DescriptorAllocatorStats` | `int TotalAllocated` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 93 |
| `TotalBarriers` | `BarrierStats` | `int TotalBarriers` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 942 |
| `TotalBytesCopied` | `CopyStats` | `ulong TotalBytesCopied` | `YamaEngine/RHI/RHICopyEngine.cs` | 1141 |
| `TotalBytesQueued` | `UploadStats` | `ulong TotalBytesQueued` | `YamaEngine/RHI/RHIResourceUploader.cs` | 679 |
| `TotalBytesReadback` | `ReadbackStats` | `ulong TotalBytesReadback` | `YamaEngine/RHI/RHIReadbackManager.cs` | 835 |
| `TotalBytesRequested` | `ReadbackStats` | `ulong TotalBytesRequested` | `YamaEngine/RHI/RHIReadbackManager.cs` | 834 |
| `TotalBytesUploaded` | `CopyStats` | `ulong TotalBytesUploaded` | `YamaEngine/RHI/RHICopyEngine.cs` | 1140 |
| `TotalBytesUploaded` | `UploadStats` | `ulong TotalBytesUploaded` | `YamaEngine/RHI/RHIResourceUploader.cs` | 678 |
| `TotalClears` | `RenderPassStats` | `int TotalClears` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 844 |
| `TotalCopyCommands` | `CopyStats` | `int TotalCopyCommands` | `YamaEngine/RHI/RHICopyEngine.cs` | 1137 |
| `TotalCreated` | `CopyCommandListPool` | `int TotalCreated` | `YamaEngine/RHI/RHICopyEngine.cs` | 1000 |
| `TotalCreated` | `PipelineStateManagerStats` | `int TotalCreated` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 45 |
| `TotalFreed` | `DescriptorAllocatorStats` | `int TotalFreed` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 94 |
| `TotalPasses` | `RenderPassStats` | `int TotalPasses` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 843 |
| `TotalResourcesCreated` | `ResourceTrackerStats` | `int TotalResourcesCreated` | `YamaEngine/RHI/RHIResourceTracker.cs` | 74 |
| `TotalResourcesDestroyed` | `ResourceTrackerStats` | `int TotalResourcesDestroyed` | `YamaEngine/RHI/RHIResourceTracker.cs` | 75 |
| `TotalVRAM` | `RHIDevice` | `virtual ulong TotalVRAM` | `YamaEngine/RHI/RHIDevice.cs` | 453 |
| `Touch` | `RHIResourceTracker` | `void Touch(ulong id)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 228 |
| `TrackedResourceCount` | `RHIBarrierTracker` | `int TrackedResourceCount` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 116 |
| `TrackedResources` | `BarrierStats` | `int TrackedResources` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 951 |
| `Tracker` | `RHIResourceTrackerVersion` | `const string Description = "YamaEngine RHI Resource Tracker (leak detection + deferred destruction)"` | `YamaEngine/RHI/RHIResourceTracker.cs` | 553 |
| `TransitionBarrier` | `RHICommandList` | `void TransitionBarrier(RHIResource res, RHIResourceState before, RHIResourceState after)` | `YamaEngine/RHI/RHIDevice.cs` | 279 |
| `TransitionBarriers` | `BarrierStats` | `int TransitionBarriers` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 943 |
| `TransitionMultiple` | `BarrierTrackerExtensions` | `static void TransitionMultiple(this RHIBarrierTracker tracker,` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1107 |
| `TransitionTo` | `RHIBarrierTracker` | `void TransitionTo(RHIResource resource, RHIResourceState targetState)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 287 |
| `TransitionTo` | `RHIBarrierTracker` | `void TransitionTo(RHIResource resource, RHIResourceState targetState,` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 299 |
| `TransitionTo` | `RHICommandList` | `void TransitionTo(RHIResource res, RHIResourceState targetState)` | `YamaEngine/RHI/RHIDevice.cs` | 282 |
| `Transparent` | `ClearColorValue` | `static ClearColorValue Transparent` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 578 |
| `TryDequeue` | `PriorityQueue` | `bool TryDequeue(out TElement element, out TPriority priority)` | `YamaEngine/RHI/RHIResourceUploader.cs` | 803 |
| `TryGet` | `RHIPipelineStateManager` | `bool TryGet(RHIPipelineStateKey key, out RHIPipeline pipeline)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 300 |
| `Type` | `DescriptorHeap` | `RHIDescriptorType Type` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 127 |
| `Type` | `RHIBarrier` | `RHIBarrierType Type` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 920 |
| `Type` | `RHICopyEngine` | `CopyOpType Type` | `YamaEngine/RHI/RHICopyEngine.cs` | 730 |
| `Type` | `RHIDescriptorBinding` | `RHIDescriptorType Type` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 397 |
| `Type` | `RHIDescriptorHandle` | `readonly RHIDescriptorType Type` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 45 |
| `Type` | `RHIDescriptorHeap` | `virtual RHIDescriptorHeapType Type` | `YamaEngine/RHI/RHIDevice.cs` | 52 |
| `Type` | `RHIDescriptorTable` | `readonly RHIDescriptorType Type` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 78 |
| `Type` | `RHIGraphicsPipelineDesc` | `RHIPipelineType Type` | `YamaEngine/RHI/RHICore.cs` | 813 |
| `Type` | `RHIPipeline` | `RHIPipelineType Type` | `YamaEngine/RHI/RHICore.cs` | 1088 |
| `Type` | `RHIResourceLoader` | `ResourceType Type` | `YamaEngine/RHI/RHIResourceUploader.cs` | 919 |
| `Type` | `RHITextureDesc` | `RHITextureType Type` | `YamaEngine/RHI/RHICore.cs` | 621 |
| `Type` | `ReadbackAllocation` | `RHIReadbackManager.ReadbackType Type` | `YamaEngine/RHI/RHIReadbackManager.cs` | 763 |
| `Type` | `ReadbackResult` | `RHIReadbackManager.ReadbackType Type` | `YamaEngine/RHI/RHIReadbackManager.cs` | 770 |
| `Type` | `ReadbackType` | `ReadbackType Type` | `YamaEngine/RHI/RHIReadbackManager.cs` | 628 |
| `Type` | `StreamingTextureState` | `UploadTaskType Type` | `YamaEngine/RHI/RHIResourceUploader.cs` | 640 |
| `UAVBarrier` | `RHIBarrierTracker` | `void UAVBarrier(RHIResource resource)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 498 |
| `UAVBarrier` | `RHICommandList` | `abstract void UAVBarrier(RHIResource? resource)` | `YamaEngine/RHI/RHIDevice.cs` | 154 |
| `UAVBarriers` | `BarrierStats` | `int UAVBarriers` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 944 |
| `UniformBufferAlignment` | `RHIDeviceCapabilities` | `int UniformBufferAlignment` | `YamaEngine/RHI/RHIMissingTypes.cs` | 212 |
| `UniformState` | `RHIBarrierTracker` | `bool UniformState` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 48 |
| `UniformState` | `ResourceStateInfo` | `bool UniformState` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 960 |
| `UnmapBuffer` | `RHIBufferExtensions` | `static void UnmapBuffer(this RHIDevice device, RHIBuffer buffer)` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 223 |
| `UnmapBufferRange` | `RHIDevice` | `virtual void UnmapBufferRange(RHIBuffer buffer)` | `YamaEngine/RHI/RHIDevice.cs` | 520 |
| `UnorderedAccessViews` | `RHIRootSignatureDesc` | `RHIRootDescriptorRange[]? UnorderedAccessViews` | `YamaEngine/RHI/RHICore.cs` | 1041 |
| `Unregister` | `RHIBarrierTracker` | `void Unregister(RHIResource resource)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 235 |
| `Unregister` | `RHIResourceTracker` | `void Unregister(ulong id)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 174 |
| `Update` | `RHIResourceLoader` | `void Update()` | `YamaEngine/RHI/RHIResourceUploader.cs` | 903 |
| `UpdateBuffer` | `RHIBufferExtensions` | `static void UpdateBuffer(this RHIDevice device, RHIBuffer buffer,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 187 |
| `UpdateBuffer` | `RHIDevice` | `virtual void UpdateBuffer(RHIBuffer buffer, ulong dstOffset, byte[] srcData, int srcOffset, int srcLength)` | `YamaEngine/RHI/RHIDevice.cs` | 726 |
| `UpdateBufferData` | `RHIBufferExtensions` | `static void UpdateBufferData(this RHIDevice device, RHIBuffer buffer,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 207 |
| `UpdateBufferRange` | `RHIDevice` | `virtual void UpdateBufferRange(RHIBuffer buffer, ulong dstOffset, byte[] srcData, int srcOffset, int srcLength)` | `YamaEngine/RHI/RHIDevice.cs` | 521 |
| `UpdateStreamingTextures` | `StreamingTextureState` | `void UpdateStreamingTextures(byte[] fullData, int baseWidth, int baseHeight,` | `YamaEngine/RHI/RHIResourceUploader.cs` | 470 |
| `UpdateSubresources` | `RHICommandList` | `virtual void UpdateSubresources(RHIResource dst, RHIResource src, ulong dstOffset, ulong srcOffset, ulong numBytes)` | `YamaEngine/RHI/RHIDevice.cs` | 422 |
| `UpdateSubresources` | `RHICommandList` | `virtual void UpdateSubresources(RHIResource dst, RHIResource src, ulong dstOffset)` | `YamaEngine/RHI/RHIDevice.cs` | 426 |
| `UpdateTexture` | `RHIDevice` | `virtual void UpdateTexture(RHITexture texture, int dstX, int dstY, int dstZ,` | `YamaEngine/RHI/RHIDevice.cs` | 722 |
| `UpdateTextureData` | `RHIDeviceImmediateExtensions` | `static void UpdateTextureData(this RHIDevice d, RHITexture tex, byte[] data)` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 215 |
| `UploadBuffer` | `RHICopyEngine` | `RHIResource UploadBuffer` | `YamaEngine/RHI/RHICopyEngine.cs` | 733 |
| `UploadBufferAsync` | `RHIResourceUploader` | `long UploadBufferAsync(RHIResource buffer, ulong offset,` | `YamaEngine/RHI/RHIResourceUploader.cs` | 205 |
| `UploadBufferImmediate` | `RHIResourceUploader` | `void UploadBufferImmediate(RHIResource buffer, ulong offset,` | `YamaEngine/RHI/RHIResourceUploader.cs` | 158 |
| `UploadIndexBuffer` | `CopyEngineExtensions` | `static void UploadIndexBuffer(this RHICopyEngine engine, RHIResource buffer,` | `YamaEngine/RHI/RHICopyEngine.cs` | 1196 |
| `UploadOffset` | `RHICopyEngine` | `ulong UploadOffset` | `YamaEngine/RHI/RHICopyEngine.cs` | 736 |
| `UploadRingBuffer` | `UploadRingBuffer` | `UploadRingBuffer(RHIDevice device, ulong size)` | `YamaEngine/RHI/RHICopyEngine.cs` | 810 |
| `UploadTextureAsync` | `RHIResourceUploader` | `long UploadTextureAsync(RHIResource texture, int mip, int arraySlice,` | `YamaEngine/RHI/RHIResourceUploader.cs` | 232 |
| `UploadTextureFull` | `RHICopyEngine` | `void UploadTextureFull(RHIResource dstTexture,` | `YamaEngine/RHI/RHICopyEngine.cs` | 365 |
| `UploadTextureFullAsync` | `RHIResourceUploader` | `long UploadTextureFullAsync(RHIResource texture, byte[] data,` | `YamaEngine/RHI/RHIResourceUploader.cs` | 265 |
| `UploadTextureFullImmediate` | `RHIResourceUploader` | `void UploadTextureFullImmediate(RHIResource texture, ReadOnlySpan<byte> data,` | `YamaEngine/RHI/RHIResourceUploader.cs` | 183 |
| `UploadTextureImmediate` | `RHIResourceUploader` | `void UploadTextureImmediate(RHIResource texture, int mip, int arraySlice,` | `YamaEngine/RHI/RHIResourceUploader.cs` | 170 |
| `UploadToBuffer` | `RHICopyEngine` | `void UploadToBuffer(RHIResource dstBuffer, ulong dstOffset,` | `YamaEngine/RHI/RHICopyEngine.cs` | 154 |
| `UploadToBuffer` | `RHIDevice` | `virtual void UploadToBuffer(RHIBuffer dest, byte[] data, ulong destOffset = 0)` | `YamaEngine/RHI/RHIDevice.cs` | 534 |
| `UploadToTexture` | `RHICopyEngine` | `void UploadToTexture(RHIResource dstTexture, int dstMip, int dstArraySlice,` | `YamaEngine/RHI/RHICopyEngine.cs` | 289 |
| `UploadToTexture` | `RHIDevice` | `virtual void UploadToTexture(RHITexture dest, ReadOnlySpan<byte> data, int width, int height, int mipIndex = 0, int sliceIndex = 0)` | `YamaEngine/RHI/RHIDevice.cs` | 536 |
| `Usage` | `RHIBufferDesc` | `RHIBufferUsage Usage` | `YamaEngine/RHI/RHICore.cs` | 566 |
| `Usage` | `RHITextureDesc` | `RHITextureUsage Usage` | `YamaEngine/RHI/RHICore.cs` | 636 |
| `UseCopyQueue` | `RHICopyEngine` | `bool UseCopyQueue` | `YamaEngine/RHI/RHICopyEngine.cs` | 62 |
| `UseCount` | `PipelineStateEntry` | `int UseCount` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 236 |
| `UsedCount` | `DescriptorHeap` | `int UsedCount` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 129 |
| `UsedSize` | `ReadbackFrameBuffer` | `ulong UsedSize` | `YamaEngine/RHI/RHIReadbackManager.cs` | 663 |
| `Validate` | `BarrierValidator` | `bool Validate(in RHIBarrierTracker.RHIBarrier barrier)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1194 |
| `ValidateState` | `RHIBarrierTracker` | `bool ValidateState(RHIResource resource, RHIResourceState expected, out string errorMsg)` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 836 |
| `VendorName` | `RHIDeviceInfo` | `string VendorName` | `YamaEngine/RHI/RHIMissingTypes.cs` | 184 |
| `Version` | `RHIDescriptorAllocatorVersion` | `const string Version = "1.0.0"` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 452 |
| `Version` | `RHIDeviceExtensionsVersion` | `const string Version = "1.0.0"` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 851 |
| `Version` | `RHIPipelineStateManagerVersion` | `const string Version = "1.0.0"` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 588 |
| `Version` | `RHIResourceTrackerVersion` | `const string Version = "1.0.0"` | `YamaEngine/RHI/RHIResourceTracker.cs` | 552 |
| `VertexBuffer` | `RHIMesh` | `RHIBuffer? VertexBuffer` | `YamaEngine/RHI/RHIMissingTypes.cs` | 536 |
| `VertexCount` | `RHIMesh` | `int VertexCount` | `YamaEngine/RHI/RHIMissingTypes.cs` | 539 |
| `VertexShader` | `RHIGraphicPipeDescriptor` | `RHIShader? VertexShader` | `YamaEngine/RHI/RHIMissingTypes.cs` | 410 |
| `VertexShader` | `RHIGraphicsPipelineDesc` | `RHIShader? VertexShader` | `YamaEngine/RHI/RHICore.cs` | 796 |
| `VertexShader` | `RHIPipelineStateDesc` | `RHIShader? VertexShader` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 67 |
| `VertexStride` | `RHIMesh` | `int VertexStride` | `YamaEngine/RHI/RHIMissingTypes.cs` | 538 |
| `ViewDimension` | `RHIDSVDesc` | `RHIDSVDimension ViewDimension` | `YamaEngine/RHI/RHIMissingTypes.cs` | 528 |
| `ViewDimension` | `RHISRVDesc` | `RHISRVDimension ViewDimension` | `YamaEngine/RHI/RHICore.cs` | 957 |
| `Wait` | `RHICommandQueue` | `abstract void Wait(RHIFence fence, ulong value)` | `YamaEngine/RHI/RHIDevice.cs` | 133 |
| `Wait` | `RHIFence` | `abstract void Wait(ulong value, uint timeoutMs = uint.MaxValue)` | `YamaEngine/RHI/RHIDevice.cs` | 97 |
| `WaitAndReset` | `RHISyncExtensions` | `static bool WaitAndReset(this RHIDevice device, RHIFence fence,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 722 |
| `WaitForCompletion` | `StreamingTextureState` | `void WaitForCompletion()` | `YamaEngine/RHI/RHIResourceUploader.cs` | 534 |
| `WaitForFence` | `RHIDevice` | `virtual bool WaitForFence(RHIFence fence, ulong timeoutMs = 1000)` | `YamaEngine/RHI/RHIDevice.cs` | 647 |
| `WaitForTask` | `StreamingTextureState` | `bool WaitForTask(long taskId, int timeoutMs = -1)` | `YamaEngine/RHI/RHIResourceUploader.cs` | 557 |
| `Warnings` | `BarrierValidator` | `IReadOnlyList<string> Warnings` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1183 |
| `White` | `ClearColorValue` | `static ClearColorValue White` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 577 |
| `Width` | `RHIRect` | `int Width` | `YamaEngine/RHI/RHICore.cs` | 735 |
| `Width` | `RHIRenderPassDesc` | `uint Width` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 475 |
| `Width` | `RHIScissorRect` | `int Width` | `YamaEngine/RHI/RHICore.cs` | 717 |
| `Width` | `RHISwapChain` | `virtual int Width` | `YamaEngine/RHI/RHIDevice.cs` | 107 |
| `Width` | `RHISwapChainDesc` | `int Width` | `YamaEngine/RHI/RHICore.cs` | 1058 |
| `Width` | `RHITexture` | `virtual int Width` | `YamaEngine/RHI/RHIDevice.cs` | 33 |
| `Width` | `RHITextureDesc` | `int Width` | `YamaEngine/RHI/RHICore.cs` | 611 |
| `Width` | `RHIViewport` | `float Width` | `YamaEngine/RHI/RHICore.cs` | 694 |
| `Width` | `TextureCopyFootprint` | `int Width` | `YamaEngine/RHI/RHICopyEngine.cs` | 754 |
| `Width` | `TextureCopyFootprint` | `int Width` | `YamaEngine/RHI/RHICopyEngine.cs` | 1260 |
| `Windowed` | `RHISwapChainDesc` | `bool Windowed` | `YamaEngine/RHI/RHICore.cs` | 1062 |
| `Wireframe` | `RHIRasterizerDesc` | `static RHIRasterizerDesc Wireframe` | `YamaEngine/RHI/RHICore.cs` | 456 |
| `WriteMask` | `RHIRenderTargetBlendDesc` | `RHIColorWriteMask WriteMask` | `YamaEngine/RHI/RHIMissingTypes.cs` | 375 |
| `Writes` | `RenderPassSequence` | `RenderPassSequence Writes(RHIResource resource)` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 936 |
| `WrittenResources` | `RenderPassSequence` | `List<RHIResource> WrittenResources` | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 998 |
| `X` | `RHIRect` | `int X` | `YamaEngine/RHI/RHICore.cs` | 733 |
| `X` | `RHIViewport` | `float X` | `YamaEngine/RHI/RHICore.cs` | 699 |
| `Y` | `RHIRect` | `int Y` | `YamaEngine/RHI/RHICore.cs` | 734 |
| `Y` | `RHIViewport` | `float Y` | `YamaEngine/RHI/RHICore.cs` | 700 |
| `buffer` | `CopyEngineExtensions` | `static void UploadVertexBuffer<T>(this RHICopyEngine engine, RHIResource buffer,` | `YamaEngine/RHI/RHICopyEngine.cs` | 1189 |
| `buffer` | `CopyEngineExtensions` | `static void UploadConstantBuffer<T>(this RHICopyEngine engine, RHIResource buffer,` | `YamaEngine/RHI/RHICopyEngine.cs` | 1203 |
| `buffer` | `RHIBufferExtensions` | `static void UpdateBuffer<T>(this RHIDevice device, RHIBuffer buffer,` | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 198 |
| `destOffset` | `RHIDevice` | `abstract void UploadToBuffer<T>(RHIBuffer dest, ReadOnlySpan<T> data, ulong destOffset = 0) where T : struct` | `YamaEngine/RHI/RHIDevice.cs` | 533 |
| `destOffset` | `RHIDevice` | `virtual void UploadToBuffer<T>(RHIBuffer dest, Span<T> data, ulong destOffset = 0) where T : struct` | `YamaEngine/RHI/RHIDevice.cs` | 574 |
| `destOffset` | `RHIDevice` | `virtual void UploadToBuffer<T>(RHIBuffer dest, T[] data, ulong destOffset = 0) where T : struct` | `YamaEngine/RHI/RHIDevice.cs` | 576 |
| `destOffsetIn32BitValues` | `RHICommandList` | `virtual void SetGraphicsRoot32BitConstants<T>(uint rootParameterIndex, ref T data, uint destOffsetIn32BitValues = 0) where T : struct` | `YamaEngine/RHI/RHIDevice.cs` | 256 |
| `destOffsetIn32BitValues` | `RHICommandList` | `virtual void SetComputeRoot32BitConstants<T>(uint rootParameterIndex, ref T data, uint destOffsetIn32BitValues = 0) where T : struct` | `YamaEngine/RHI/RHIDevice.cs` | 258 |
| `dstOffset` | `RHICopyEngine` | `void UploadToBuffer<T>(RHIResource dstBuffer, ulong dstOffset,` | `YamaEngine/RHI/RHICopyEngine.cs` | 207 |
| `new` | `RHIDepthStencilState` | `RHIStencilOpDesc BackFace = new()` | `YamaEngine/RHI/RHIMissingTypes.cs` | 327 |
| `new` | `RHIGraphicsPipelineDesc` | `RHIStencilOpDesc BackFace = new()` | `YamaEngine/RHI/RHICore.cs` | 883 |
| `new` | `RHISamplerDesc` | `static readonly RHISamplerDesc LinearClamp = new()` | `YamaEngine/RHI/RHICore.cs` | 503 |
| `new` | `RHIShaderBindingTableDesc` | `RHISBTEntry RayGen = new()` | `YamaEngine/Rendering/RayTracingReflections.cs` | 146 |
| `new` | `RHIShaderBindingTableDesc` | `List<RHISBTEntry> Miss = new()` | `YamaEngine/Rendering/RayTracingReflections.cs` | 148 |
| `new` | `RHIShaderBindingTableDesc` | `List<RHISBTEntry> HitGroups = new()` | `YamaEngine/Rendering/RayTracingReflections.cs` | 150 |
| `operator` | `RHIDescriptorHandle` | `static bool operator ==(RHIDescriptorHandle a, RHIDescriptorHandle b)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 69 |
| `operator` | `RHIDescriptorHandle` | `static bool operator !=(RHIDescriptorHandle a, RHIDescriptorHandle b)` | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 70 |
| `operator` | `RHIPipelineStateKey` | `static bool operator ==(RHIPipelineStateKey a, RHIPipelineStateKey b)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 37 |
| `operator` | `RHIPipelineStateKey` | `static bool operator !=(RHIPipelineStateKey a, RHIPipelineStateKey b)` | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 38 |
| `struct` | `RHICommandList` | `virtual void UpdateSubresources<T>(RHIResource dst, int subresource, T[] data) where T : struct` | `YamaEngine/RHI/RHIDevice.cs` | 163 |
| `struct` | `RHICommandList` | `abstract unsafe void SetGraphicsRoot32BitConstants<T>(uint rootParameterIndex, uint num32BitValues, in T data, uint destOffsetIn32BitValues) where T : struct` | `YamaEngine/RHI/RHIDevice.cs` | 253 |
| `struct` | `RHICommandList` | `abstract unsafe void SetComputeRoot32BitConstants<T>(uint rootParameterIndex, uint num32BitValues, in T data, uint destOffsetIn32BitValues) where T : struct` | `YamaEngine/RHI/RHIDevice.cs` | 254 |
| `struct` | `RHIConstantBuffer` | `void UpdateData<T>(ref T data) where T : struct` | `YamaEngine/RHI/RHIMissingTypes.cs` | 508 |
| `struct` | `RHIConstantBuffer` | `void UpdateData<T>(T data) where T : struct` | `YamaEngine/RHI/RHIMissingTypes.cs` | 510 |
| `struct` | `RHICopyEngine` | `void UploadToBuffer<T>(RHIResource dstBuffer, ulong dstOffset, in T data) where T : struct` | `YamaEngine/RHI/RHICopyEngine.cs` | 218 |
| `struct` | `RHIDeviceImmediateExtensions` | `static void SetConstantBuffer<T>(this RHIDevice d, int slot, RHIConstantBuffer<T> buffer) where T : struct` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 71 |
| `struct` | `RHIDeviceImmediateExtensions` | `static void SetRootConstantBuffer<T>(this RHIDevice d, int slot, RHIConstantBuffer<T> buffer) where T : struct` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 73 |
| `struct` | `RHIDeviceImmediateExtensions` | `static void ReadbackTexture<T>(this RHIDevice d, RHITexture tex, out T[] data) where T : struct` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 206 |
| `struct` | `RHIDeviceImmediateExtensions` | `static void ReadbackTextureRegion<T>(this RHIDevice d, RHITexture tex, int x, int y, int w, int h, out T[] data) where T : struct` | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 209 |
| `struct` | `RHIReadbackManager` | `T[] GetResultData<T>(long requestId) where T : struct` | `YamaEngine/RHI/RHIReadbackManager.cs` | 370 |
| `struct` | `ReadbackResult` | `T[] ToArray<T>() where T : struct` | `YamaEngine/RHI/RHIReadbackManager.cs` | 797 |
| `unchecked` | `RHIGraphicsPipelineDesc` | `int SampleMask = unchecked((int)0xFFFFFFFF)` | `YamaEngine/RHI/RHICore.cs` | 806 |
| `创建时的调用栈` | `RHIResourceEntry` | `string StackTrace;  // 创建时的调用栈 (调试用)` | `YamaEngine/RHI/RHIResourceTracker.cs` | 67 |
| `垂直同步开关` | `RHISwapChainDesc` | `bool VSync; // 垂直同步开关` | `YamaEngine/RHI/RHICore.cs` | 1066 |
| `多少帧后销毁` | `RHIResourceEntry` | `ulong DeferredDestroyFrame;  // 多少帧后销毁` | `YamaEngine/RHI/RHIResourceTracker.cs` | 68 |
| `用` | `RHIBarrier` | `RHIResource ResourceBefore; // 仅 Aliasing 用` | `YamaEngine/RHI/RHIBarrierTracker.cs` | 922 |
