# 深度说明 · RHI

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 13 |
| 类型声明 | 214 |
| 公开/受保护成员 | 1596 |
| 源码行数 | 11050 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 9 |
| 平均成员/类型 | 7.46 |

---

## 结构画像

本组共 214 个类型声明，类型形态分布：`class` 98、`enum` 57、`struct` 57、`interface` 2。
公开/受保护成员 1596 个，平均每个类型 7.46 个。
命名空间分布：`YamaEngine.RHI` 214。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/RHI/RHIBarrierTracker.cs` | 1617 | 13 | 100 |
| `YamaEngine/RHI/RHICopyEngine.cs` | 1266 | 11 | 116 |
| `YamaEngine/RHI/RHICore.cs` | 1123 | 71 | 307 |
| `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 1118 | 17 | 114 |
| `YamaEngine/RHI/RHIResourceUploader.cs` | 942 | 9 | 73 |
| `YamaEngine/RHI/RHIReadbackManager.cs` | 918 | 7 | 91 |
| `YamaEngine/RHI/RHIDeviceExtensions.cs` | 856 | 13 | 57 |
| `YamaEngine/RHI/RHIDevice.cs` | 795 | 14 | 295 |
| `YamaEngine/RHI/RHIPipelineStateManager.cs` | 593 | 7 | 97 |
| `YamaEngine/RHI/RHIResourceTracker.cs` | 557 | 9 | 57 |
| `YamaEngine/RHI/RHIMissingTypes.cs` | 543 | 31 | 149 |
| `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 457 | 10 | 64 |
| `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 265 | 2 | 76 |

## 行数最高的十个文件

- `YamaEngine/RHI/RHIBarrierTracker.cs` — 1617 行
- `YamaEngine/RHI/RHICopyEngine.cs` — 1266 行
- `YamaEngine/RHI/RHICore.cs` — 1123 行
- `YamaEngine/RHI/RHIRenderPassBuilder.cs` — 1118 行
- `YamaEngine/RHI/RHIResourceUploader.cs` — 942 行
- `YamaEngine/RHI/RHIReadbackManager.cs` — 918 行
- `YamaEngine/RHI/RHIDeviceExtensions.cs` — 856 行
- `YamaEngine/RHI/RHIDevice.cs` — 795 行
- `YamaEngine/RHI/RHIPipelineStateManager.cs` — 593 行
- `YamaEngine/RHI/RHIResourceTracker.cs` — 557 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 183 |
| `System.Runtime.InteropServices` | 124 |
| `System.Diagnostics` | 96 |
| `System.Runtime.CompilerServices` | 96 |
| `System.Numerics` | 87 |
| `System.Text` | 44 |
| `System.Threading` | 18 |
| `System.Linq` | 17 |
| `YamaEngine.Rendering` | 15 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/RHI.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `RHIBarrierTracker` | `class` | 43 | `YamaEngine/RHI/RHIBarrierTracker.cs` | 29 |
| `RHIBarrierType` | `enum` | 0 | `YamaEngine/RHI/RHIBarrierTracker.cs` | 910 |
| `RHIBarrier` | `struct` | 7 | `YamaEngine/RHI/RHIBarrierTracker.cs` | 918 |
| `BarrierStats` | `struct` | 10 | `YamaEngine/RHI/RHIBarrierTracker.cs` | 940 |
| `ResourceStateInfo` | `struct` | 11 | `YamaEngine/RHI/RHIBarrierTracker.cs` | 955 |
| `BarrierBatchScope` | `struct` | 2 | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1077 |
| `BarrierTrackerExtensions` | `class` | 4 | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1098 |
| `BarrierValidator` | `class` | 7 | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1168 |
| `BarrierHistoryLogger` | `class` | 8 | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1298 |
| `BarrierOptimizationAnalyzer` | `class` | 4 | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1406 |
| `OptimizationSuggestion` | `class` | 4 | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1568 |
| `SuggestionSeverity` | `enum` | 0 | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1578 |
| `IRHICommandList` | `interface` | 0 | `YamaEngine/RHI/RHIBarrierTracker.cs` | 1592 |
| `RHICopyEngine` | `class` | 44 | `YamaEngine/RHI/RHICopyEngine.cs` | 31 |
| `TextureCopyFootprint` | `struct` | 7 | `YamaEngine/RHI/RHICopyEngine.cs` | 750 |
| `UploadRingBuffer` | `class` | 11 | `YamaEngine/RHI/RHICopyEngine.cs` | 774 |
| `UploadAllocation` | `struct` | 7 | `YamaEngine/RHI/RHICopyEngine.cs` | 958 |
| `CopyCommandListPool` | `class` | 7 | `YamaEngine/RHI/RHICopyEngine.cs` | 991 |
| `CopyCommandList` | `class` | 11 | `YamaEngine/RHI/RHICopyEngine.cs` | 1053 |
| `CopyStats` | `class` | 13 | `YamaEngine/RHI/RHICopyEngine.cs` | 1130 |
| `CopyEngineExtensions` | `class` | 3 | `YamaEngine/RHI/RHICopyEngine.cs` | 1186 |
| `RHICopyEngineInternal` | `class` | 1 | `YamaEngine/RHI/RHICopyEngine.cs` | 1213 |
| `RHICopyEngineUtil` | `class` | 6 | `YamaEngine/RHI/RHICopyEngine.cs` | 1221 |
| `TextureCopyFootprint` | `struct` | 6 | `YamaEngine/RHI/RHICopyEngine.cs` | 1256 |
| `RHIFormat` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 12 |
| `RHIFormatUtils` | `class` | 4 | `YamaEngine/RHI/RHICore.cs` | 46 |
| `RHIBlend` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 86 |
| `RHIBlendOp` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 95 |
| `RHIColorWriteMask` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 99 |
| `RHIComparison` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 109 |
| `RHIStencilOp` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 111 |
| `RHICullMode` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 113 |
| `RHIFillMode` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 115 |
| `RHIPrimitiveTopology` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 117 |
| `RHIShaderStage` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 126 |
| `RHIShaderModel` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 134 |
| `RHIResourceHeapType` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 153 |
| `RHIComparisonFunc` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 158 |
| `RHIPrimitiveTopologyType` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 161 |
| `RHIBorderColor` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 164 |
| `RHIResourceState` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 166 |
| `RHIDescriptorHeapType` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 196 |
| `RHIQueueType` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 198 |
| `RHIFilter` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 200 |
| `RHITextureAddressMode` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 212 |
| `RHIResourceDimension` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 214 |
| `RHITextureType` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 217 |
| `RHIPipelineType` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 231 |
| `RHIRootSignatureFlags` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 235 |
| `RHIInputClassification` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 251 |
| `RHIDepthWriteMask` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 254 |
| `RHIBlendDesc` | `struct` | 6 | `YamaEngine/RHI/RHICore.cs` | 261 |
| `RHIRenderTargetBlend` | `struct` | 11 | `YamaEngine/RHI/RHICore.cs` | 310 |
| `RHIDepthStencilDesc` | `struct` | 12 | `YamaEngine/RHI/RHICore.cs` | 338 |
| `RHIDepthStencilOp` | `struct` | 5 | `YamaEngine/RHI/RHICore.cs` | 387 |
| `RHIDepthDesc` | `struct` | 12 | `YamaEngine/RHI/RHICore.cs` | 404 |
| `RHIRasterizerDesc` | `struct` | 14 | `YamaEngine/RHI/RHICore.cs` | 428 |
| `RHISamplerDesc` | `struct` | 23 | `YamaEngine/RHI/RHICore.cs` | 472 |
| `RHIBufferDesc` | `struct` | 18 | `YamaEngine/RHI/RHICore.cs` | 552 |
| `RHIBufferFlags` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 588 |
| `RHITextureDesc` | `struct` | 18 | `YamaEngine/RHI/RHICore.cs` | 607 |
| `RHITextureFlags` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 650 |
| `RHIClearValue` | `struct` | 4 | `YamaEngine/RHI/RHICore.cs` | 670 |
| `RHIClearValueHelper` | `class` | 2 | `YamaEngine/RHI/RHICore.cs` | 678 |
| `RHIViewport` | `struct` | 11 | `YamaEngine/RHI/RHICore.cs` | 690 |
| `RHIScissorRect` | `struct` | 7 | `YamaEngine/RHI/RHICore.cs` | 709 |
| `RHIRect` | `struct` | 9 | `YamaEngine/RHI/RHICore.cs` | 723 |
| `RHIShaderBytecode` | `struct` | 6 | `YamaEngine/RHI/RHICore.cs` | 743 |
| `RHIInputElement` | `struct` | 9 | `YamaEngine/RHI/RHICore.cs` | 761 |
| `RHIGraphicsPipelineDesc` | `class` | 47 | `YamaEngine/RHI/RHICore.cs` | 791 |
| `RHIComputePipelineDesc` | `class` | 4 | `YamaEngine/RHI/RHICore.cs` | 893 |
| `RHIMeshPipelineDesc` | `class` | 9 | `YamaEngine/RHI/RHICore.cs` | 903 |
| `RHIResourceBarrier` | `struct` | 5 | `YamaEngine/RHI/RHICore.cs` | 921 |
| `RHICBVDesc` | `struct` | 3 | `YamaEngine/RHI/RHICore.cs` | 936 |
| `RHISRVDimension` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 949 |
| `RHISRVDesc` | `struct` | 11 | `YamaEngine/RHI/RHICore.cs` | 953 |
| `RHIUAVDesc` | `struct` | 8 | `YamaEngine/RHI/RHICore.cs` | 968 |
| `RHIRootParameterType` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 984 |
| `RHIShaderVisibility` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 986 |
| `RHIRootParameter` | `struct` | 5 | `YamaEngine/RHI/RHICore.cs` | 988 |
| `RHIRootDescriptorTable` | `struct` | 1 | `YamaEngine/RHI/RHICore.cs` | 997 |
| `RHIRootDescriptorRange` | `struct` | 5 | `YamaEngine/RHI/RHICore.cs` | 1002 |
| `RHIDescriptorRangeType` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 1011 |
| `RHIRootConstants` | `struct` | 3 | `YamaEngine/RHI/RHICore.cs` | 1013 |
| `RHIRootDescriptor` | `struct` | 2 | `YamaEngine/RHI/RHICore.cs` | 1020 |
| `RHIRootSignatureDesc` | `class` | 10 | `YamaEngine/RHI/RHICore.cs` | 1026 |
| `RHIFenceFlags` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 1048 |
| `RHISwapEffect` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 1054 |
| `RHISwapChainDesc` | `struct` | 9 | `YamaEngine/RHI/RHICore.cs` | 1056 |
| `RHIShader` | `class` | 4 | `YamaEngine/RHI/RHICore.cs` | 1074 |
| `RHIPipeline` | `class` | 3 | `YamaEngine/RHI/RHICore.cs` | 1085 |
| `RHISampler` | `class` | 3 | `YamaEngine/RHI/RHICore.cs` | 1093 |
| `RHIStencilOpDesc` | `struct` | 4 | `YamaEngine/RHI/RHICore.cs` | 1101 |
| `RHICpuAccess` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 1111 |
| `RHICompareFunction` | `enum` | 0 | `YamaEngine/RHI/RHICore.cs` | 1119 |
| `RHIDescriptorType` | `enum` | 0 | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 29 |
| `RHIDescriptorHandle` | `struct` | 14 | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 42 |
| `RHIDescriptorTable` | `struct` | 9 | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 74 |
| `DescriptorAllocatorStats` | `struct` | 6 | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 91 |
| `DescriptorHeap` | `class` | 7 | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 117 |
| `RHIDescriptorAllocator` | `class` | 7 | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 191 |
| `RHIDescriptorWriter` | `class` | 7 | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 321 |
| `RHIDescriptorBinding` | `struct` | 7 | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 394 |
| `RHIFrameDescriptorAllocator` | `class` | 5 | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 413 |
| `RHIDescriptorAllocatorVersion` | `class` | 2 | `YamaEngine/RHI/RHIDescriptorAllocator.cs` | 450 |
| `RHIResource` | `class` | 8 | `YamaEngine/RHI/RHIDevice.cs` | 11 |
| `RHIBuffer` | `class` | 3 | `YamaEngine/RHI/RHIDevice.cs` | 23 |
| `RHITexture` | `class` | 8 | `YamaEngine/RHI/RHIDevice.cs` | 31 |
| `RHIDescriptorHeap` | `class` | 10 | `YamaEngine/RHI/RHIDevice.cs` | 50 |
| `RHIRootSignature` | `class` | 3 | `YamaEngine/RHI/RHIDevice.cs` | 69 |
| `RHIPipelineState` | `class` | 3 | `YamaEngine/RHI/RHIDevice.cs` | 80 |
| `RHIFence` | `class` | 6 | `YamaEngine/RHI/RHIDevice.cs` | 91 |
| `RHISwapChain` | `class` | 13 | `YamaEngine/RHI/RHIDevice.cs` | 105 |
| `RHICommandQueue` | `class` | 7 | `YamaEngine/RHI/RHIDevice.cs` | 127 |
| `RHICommandList` | `class` | 131 | `YamaEngine/RHI/RHIDevice.cs` | 142 |
| `RHIDevice` | `class` | 94 | `YamaEngine/RHI/RHIDevice.cs` | 436 |
| `RHIDeviceDescriptor` | `class` | 7 | `YamaEngine/RHI/RHIDevice.cs` | 748 |
| `RHIBackendType` | `enum` | 0 | `YamaEngine/RHI/RHIDevice.cs` | 771 |
| `RHIDeviceFactory` | `class` | 2 | `YamaEngine/RHI/RHIDevice.cs` | 773 |
| `RHIBufferExtensions` | `class` | 15 | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 33 |
| `RHITextureExtensions` | `class` | 9 | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 234 |
| `RHISamplerExtensions` | `class` | 6 | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 423 |
| `RHIShaderExtensions` | `class` | 2 | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 529 |
| `RHIPipelineExtensions` | `class` | 2 | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 571 |
| `RHIResourceLifetimeExtensions` | `class` | 3 | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 613 |
| `RHIDeviceQueryExtensions` | `class` | 3 | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 647 |
| `RHISyncExtensions` | `class` | 2 | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 708 |
| `RHIDeviceInfoExtensions` | `class` | 2 | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 736 |
| `RHIResourceSet` | `class` | 5 | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 760 |
| `RHIDebugExtensions` | `class` | 4 | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 806 |
| `RHIEventScope` | `struct` | 2 | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 834 |
| `RHIDeviceExtensionsVersion` | `class` | 2 | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 849 |
| `RHIDeviceImmediateExtensions` | `class` | 61 | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 19 |
| `RHICommandListAdapter` | `class` | 15 | `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs` | 242 |
| `RHITextureUsage` | `enum` | 0 | `YamaEngine/RHI/RHIMissingTypes.cs` | 29 |
| `RHIBufferUsage` | `enum` | 0 | `YamaEngine/RHI/RHIMissingTypes.cs` | 45 |
| `RHIBindFlags` | `enum` | 0 | `YamaEngine/RHI/RHIMissingTypes.cs` | 74 |
| `RHIUsage` | `enum` | 0 | `YamaEngine/RHI/RHIMissingTypes.cs` | 93 |
| `RHIComparisonFunction` | `enum` | 0 | `YamaEngine/RHI/RHIMissingTypes.cs` | 105 |
| `RHIMapMode` | `enum` | 0 | `YamaEngine/RHI/RHIMissingTypes.cs` | 118 |
| `RHIPixelFormat` | `enum` | 0 | `YamaEngine/RHI/RHIMissingTypes.cs` | 126 |
| `RHIFormatUsage` | `enum` | 0 | `YamaEngine/RHI/RHIMissingTypes.cs` | 154 |
| `RHIFormatProperties` | `struct` | 6 | `YamaEngine/RHI/RHIMissingTypes.cs` | 170 |
| `RHIDeviceInfo` | `struct` | 8 | `YamaEngine/RHI/RHIMissingTypes.cs` | 181 |
| `RHIFenceDesc` | `struct` | 2 | `YamaEngine/RHI/RHIMissingTypes.cs` | 194 |
| `RHIDeviceCapabilities` | `class` | 25 | `YamaEngine/RHI/RHIMissingTypes.cs` | 201 |
| `RHIRenderPass` | `class` | 2 | `YamaEngine/RHI/RHIMissingTypes.cs` | 237 |
| `RHIShaderDesc` | `struct` | 5 | `YamaEngine/RHI/RHIMissingTypes.cs` | 244 |
| `RHITimerQuery` | `class` | 2 | `YamaEngine/RHI/RHIMissingTypes.cs` | 258 |
| `RHITimestampQueryHeap` | `class` | 3 | `YamaEngine/RHI/RHIMissingTypes.cs` | 266 |
| `RHIMaterial` | `class` | 3 | `YamaEngine/RHI/RHIMissingTypes.cs` | 274 |
| `RHIRasterizerState` | `class` | 14 | `YamaEngine/RHI/RHIMissingTypes.cs` | 286 |
| `RHIDepthStencilState` | `class` | 10 | `YamaEngine/RHI/RHIMissingTypes.cs` | 320 |
| `RHIInputLayoutDesc` | `struct` | 6 | `YamaEngine/RHI/RHIMissingTypes.cs` | 350 |
| `RHIRenderTargetBlendDesc` | `struct` | 8 | `YamaEngine/RHI/RHIMissingTypes.cs` | 366 |
| `RHIBlendStateDesc` | `class` | 3 | `YamaEngine/RHI/RHIMissingTypes.cs` | 379 |
| `RHIRasterizerStateDesc` | `struct` | 6 | `YamaEngine/RHI/RHIMissingTypes.cs` | 387 |
| `RHIDepthStencilStateDesc` | `class` | 4 | `YamaEngine/RHI/RHIMissingTypes.cs` | 398 |
| `RHIGraphicPipeDescriptor` | `class` | 23 | `YamaEngine/RHI/RHIMissingTypes.cs` | 407 |
| `RHIComputePipeDescriptor` | `class` | 3 | `YamaEngine/RHI/RHIMissingTypes.cs` | 492 |
| `RHIConstantBuffer` | `class` | 4 | `YamaEngine/RHI/RHIMissingTypes.cs` | 504 |
| `RHIShaderResourceView` | `class` | 2 | `YamaEngine/RHI/RHIMissingTypes.cs` | 515 |
| `RHIDSVDimension` | `enum` | 0 | `YamaEngine/RHI/RHIMissingTypes.cs` | 522 |
| `RHIDSVDesc` | `struct` | 4 | `YamaEngine/RHI/RHIMissingTypes.cs` | 525 |
| `RHIMesh` | `class` | 6 | `YamaEngine/RHI/RHIMissingTypes.cs` | 534 |
| `RHIPipelineStateKey` | `struct` | 8 | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 30 |
| `PipelineStateManagerStats` | `struct` | 7 | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 43 |
| `RHIPipelineStateDesc` | `class` | 42 | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 64 |
| `PipelineStateEntry` | `class` | 6 | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 229 |
| `RHIPipelineStateManager` | `class` | 10 | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 246 |
| `RHIPipelineStateBuilder` | `class` | 22 | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 454 |
| `RHIPipelineStateManagerVersion` | `class` | 2 | `YamaEngine/RHI/RHIPipelineStateManager.cs` | 586 |
| `RHIReadbackManager` | `class` | 31 | `YamaEngine/RHI/RHIReadbackManager.cs` | 32 |
| `ReadbackType` | `enum` | 14 | `YamaEngine/RHI/RHIReadbackManager.cs` | 618 |
| `ReadbackFrameBuffer` | `class` | 9 | `YamaEngine/RHI/RHIReadbackManager.cs` | 651 |
| `ReadbackAllocation` | `struct` | 9 | `YamaEngine/RHI/RHIReadbackManager.cs` | 754 |
| `ReadbackResult` | `class` | 14 | `YamaEngine/RHI/RHIReadbackManager.cs` | 768 |
| `ReadbackStats` | `class` | 12 | `YamaEngine/RHI/RHIReadbackManager.cs` | 826 |
| `ReadbackManagerExtensions` | `class` | 2 | `YamaEngine/RHI/RHIReadbackManager.cs` | 879 |
| `RHIRenderPassBuilder` | `class` | 27 | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 43 |
| `RHIRenderPassDesc` | `class` | 14 | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 469 |
| `RenderPassColorAttachment` | `struct` | 10 | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 535 |
| `RenderPassDepthAttachment` | `struct` | 11 | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 551 |
| `ClearColorValue` | `struct` | 9 | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 567 |
| `RHILoadOp` | `enum` | 0 | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 587 |
| `RHIStoreOp` | `enum` | 0 | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 598 |
| `RHIRenderPassExecutor` | `class` | 11 | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 616 |
| `RenderPassStats` | `class` | 3 | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 841 |
| `RenderPassScope` | `struct` | 2 | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 856 |
| `RenderPassExecutorExtensions` | `class` | 1 | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 875 |
| `RenderPassSequence` | `class` | 15 | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 893 |
| `PassDependencyGraph` | `class` | 6 | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 1003 |
| `IRHICommandList` | `interface` | 0 | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 1072 |
| `RHIRenderTargetView` | `struct` | 2 | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 1083 |
| `RHIDepthStencilView` | `struct` | 3 | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 1090 |
| `RHIResourceUsage` | `enum` | 0 | `YamaEngine/RHI/RHIRenderPassBuilder.cs` | 1107 |
| `RHIResourceCategory` | `enum` | 0 | `YamaEngine/RHI/RHIResourceTracker.cs` | 30 |
| `RHIResourceEntry` | `class` | 12 | `YamaEngine/RHI/RHIResourceTracker.cs` | 55 |
| `ResourceTrackerStats` | `struct` | 8 | `YamaEngine/RHI/RHIResourceTracker.cs` | 72 |
| `RHIResourceTracker` | `class` | 17 | `YamaEngine/RHI/RHIResourceTracker.cs` | 108 |
| `RHIResourceSizeEstimator` | `class` | 5 | `YamaEngine/RHI/RHIResourceTracker.cs` | 357 |
| `RHIResourceNaming` | `class` | 2 | `YamaEngine/RHI/RHIResourceTracker.cs` | 394 |
| `RHIResourceMonitor` | `class` | 4 | `YamaEngine/RHI/RHIResourceTracker.cs` | 420 |
| `RHIResourcePool` | `class` | 7 | `YamaEngine/RHI/RHIResourceTracker.cs` | 470 |
| `RHIResourceTrackerVersion` | `class` | 2 | `YamaEngine/RHI/RHIResourceTracker.cs` | 550 |
| `RHIResourceUploader` | `class` | 18 | `YamaEngine/RHI/RHIResourceUploader.cs` | 34 |
| `StreamingTextureState` | `struct` | 23 | `YamaEngine/RHI/RHIResourceUploader.cs` | 414 |
| `UploadPriority` | `enum` | 0 | `YamaEngine/RHI/RHIResourceUploader.cs` | 656 |
| `UploadStats` | `class` | 12 | `YamaEngine/RHI/RHIResourceUploader.cs` | 669 |
| `UploadPriorityComparer` | `class` | 1 | `YamaEngine/RHI/RHIResourceUploader.cs` | 721 |
| `PriorityQueue` | `class` | 8 | `YamaEngine/RHI/RHIResourceUploader.cs` | 733 |
| `RHIResourceLoader` | `class` | 11 | `YamaEngine/RHI/RHIResourceUploader.cs` | 830 |
| `ResourceType` | `enum` | 0 | `YamaEngine/RHI/RHIResourceUploader.cs` | 926 |
| `LoadState` | `enum` | 0 | `YamaEngine/RHI/RHIResourceUploader.cs` | 934 |
