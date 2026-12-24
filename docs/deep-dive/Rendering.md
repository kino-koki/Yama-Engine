# 深度说明 · Rendering

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 127 |
| 类型声明 | 1214 |
| 公开/受保护成员 | 9341 |
| 源码行数 | 99291 |
| 命名空间 | 4 |
| 外部 using 命名空间 | 29 |
| 平均成员/类型 | 7.69 |

---

## 结构画像

本组共 1214 个类型声明，类型形态分布：`class` 646、`struct` 390、`enum` 168、`interface` 7、`record` 3。
公开/受保护成员 9341 个，平均每个类型 7.69 个。
命名空间分布：`YamaEngine.Rendering` 1192、`YamaEngine.RHI` 11、`YamaEngine.Rendering.Water.Real` 10、`YamaEngine.Rendering.Water.Real.Tests` 1。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 3080 | 48 | 249 |
| `YamaEngine/Rendering/RenderGraphV2.cs` | 2477 | 34 | 259 |
| `YamaEngine/Rendering/ColorGradingSystem.cs` | 2465 | 29 | 194 |
| `YamaEngine/Rendering/AtmosphereRenderer.cs` | 2147 | 16 | 190 |
| `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 2125 | 24 | 181 |
| `YamaEngine/Rendering/RenderPrimitives.cs` | 2096 | 15 | 151 |
| `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 1855 | 24 | 195 |
| `YamaEngine/Rendering/SparseShadowAtlases.cs` | 1819 | 21 | 195 |
| `YamaEngine/Rendering/VisibilityBufferRenderer.cs` | 1661 | 11 | 119 |
| `YamaEngine/Rendering/RayTracingReflections.cs` | 1563 | 25 | 163 |
| `YamaEngine/Rendering/SceneRendererReal.cs` | 1525 | 2 | 37 |
| `YamaEngine/Rendering/ShadowSystem.cs` | 1507 | 22 | 169 |
| `YamaEngine/Rendering/HairRenderer.cs` | 1494 | 11 | 115 |
| `YamaEngine/Rendering/WaterRenderer.cs` | 1476 | 20 | 210 |
| `YamaEngine/Rendering/PostProcessStack.cs` | 1471 | 7 | 58 |
| `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 1395 | 21 | 166 |
| `YamaEngine/Rendering/ShadowFilteringSystem.cs` | 1351 | 14 | 91 |
| `YamaEngine/Rendering/LumenGlobalIllumination.cs` | 1327 | 10 | 107 |
| `YamaEngine/Rendering/EyeRenderer.cs` | 1308 | 15 | 108 |
| `YamaEngine/Rendering/AdvancedShadowPipeline.cs` | 1274 | 13 | 111 |
| `YamaEngine/Rendering/CrowdRenderingSystem.cs` | 1256 | 15 | 138 |
| `YamaEngine/Rendering/GlobalIlluminationProbe.cs` | 1255 | 16 | 127 |
| `YamaEngine/Rendering/MeshImportPipeline.cs` | 1247 | 3 | 44 |
| `YamaEngine/Rendering/WorldRenderPipeline.cs` | 1229 | 7 | 99 |
| `YamaEngine/Rendering/RayTracedShadows.cs` | 1224 | 19 | 153 |
| `YamaEngine/Rendering/PlanarReflectionSystem.cs` | 1221 | 10 | 108 |
| `YamaEngine/Rendering/ProceduralSkySystem.cs` | 1216 | 16 | 146 |
| `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 1209 | 19 | 169 |
| `YamaEngine/Rendering/SparseShadowAtlas.cs` | 1180 | 15 | 95 |
| `YamaEngine/Rendering/MeshShaderRenderer.cs` | 1156 | 2 | 100 |
| `YamaEngine/Rendering/VegetationSystem.cs` | 1142 | 16 | 155 |
| `YamaEngine/Rendering/ReSTIRDirectIllumination.cs` | 1116 | 8 | 68 |
| `YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs` | 1104 | 13 | 107 |
| `YamaEngine/Rendering/VulkanRenderDevice.cs` | 1065 | 1 | 16 |
| `YamaEngine/Rendering/ScreenSpaceReflections.cs` | 1061 | 9 | 63 |
| `YamaEngine/Rendering/WaterInteractionSystem.cs` | 1059 | 14 | 125 |
| `YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs` | 1034 | 13 | 94 |
| `YamaEngine/Rendering/PostProcessVolume.cs` | 1016 | 23 | 139 |
| `YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs` | 960 | 13 | 89 |
| `YamaEngine/Rendering/WorldShaders.cs` | 949 | 6 | 12 |
| `YamaEngine/Rendering/LightweightLightingSystem.cs` | 934 | 11 | 84 |
| `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 927 | 17 | 115 |
| `YamaEngine/Rendering/VolumetricFogSystem.cs` | 922 | 12 | 123 |
| `YamaEngine/Rendering/VariableRateShading.cs` | 910 | 9 | 77 |
| `YamaEngine/Rendering/ForwardRenderer.cs` | 898 | 7 | 76 |
| `YamaEngine/Rendering/AdvancedPBRShading.cs` | 896 | 12 | 76 |
| `YamaEngine/Rendering/WorldIntegrationHelper.cs` | 889 | 4 | 26 |
| `YamaEngine/Rendering/DecalRenderer.cs` | 880 | 11 | 93 |
| `YamaEngine/Rendering/EfficientGIApproximation.cs` | 877 | 8 | 57 |
| `YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs` | 863 | 8 | 84 |
| `YamaEngine/Rendering/LensFlareSystem.cs` | 852 | 11 | 95 |
| `YamaEngine/Rendering/PathTracer.cs` | 851 | 10 | 105 |
| `YamaEngine/Rendering/RenderGraph.cs` | 846 | 13 | 76 |
| `YamaEngine/Rendering/HairRenderingSystem.cs` | 837 | 14 | 95 |
| `YamaEngine/Rendering/SubsurfaceScattering.cs` | 830 | 11 | 70 |
| `YamaEngine/Rendering/DecalSystem.cs` | 829 | 13 | 63 |
| `YamaEngine/Rendering/BuiltinShaders.cs` | 783 | 19 | 43 |
| `YamaEngine/Rendering/ChromaticAberrationVignette.cs` | 766 | 13 | 81 |
| `YamaEngine/Rendering/NeuralSuperResolution.cs` | 763 | 4 | 27 |
| `YamaEngine/Rendering/PostProcessingStack.cs` | 762 | 8 | 105 |
| `YamaEngine/Rendering/DepthOfFieldEffect.cs` | 726 | 7 | 39 |
| `YamaEngine/Rendering/SVGFDenoiser.cs` | 722 | 7 | 48 |
| `YamaEngine/Rendering/HybridLightingRenderer.cs` | 702 | 10 | 100 |
| `YamaEngine/Rendering/BloomEffect.cs` | 681 | 6 | 46 |
| `YamaEngine/Rendering/AdaptiveQualitySystem.cs` | 672 | 5 | 48 |
| `YamaEngine/Rendering/EditorGridRenderer.cs` | 628 | 7 | 39 |
| `YamaEngine/Rendering/TemporalSuperResolution.cs` | 611 | 8 | 72 |
| `YamaEngine/Rendering/GpuDeferredPipeline.cs` | 610 | 8 | 83 |
| `YamaEngine/Rendering/GPUDrivenPipeline.cs` | 570 | 8 | 73 |
| `YamaEngine/Rendering/GPUScene.cs` | 558 | 7 | 63 |
| `YamaEngine/Rendering/DemoSceneGenerator.cs` | 552 | 2 | 15 |
| `YamaEngine/Rendering/Water/Real/Tests.cs` | 545 | 1 | 8 |
| `YamaEngine/Rendering/PostProcessSystem.cs` | 530 | 1 | 32 |
| `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 530 | 6 | 44 |
| `YamaEngine/Rendering/AtmosphericScattering.cs` | 525 | 8 | 84 |
| `YamaEngine/Rendering/LightResolveProcessor.cs` | 514 | 12 | 95 |
| `YamaEngine/Rendering/VolumetricFogRenderer.cs` | 508 | 9 | 101 |
| `YamaEngine/Rendering/TextureManager.cs` | 506 | 3 | 29 |
| `YamaEngine/Rendering/MotionBlurEffect.cs` | 487 | 6 | 37 |
| `YamaEngine/Rendering/MaterialSystem.cs` | 477 | 5 | 58 |
| `YamaEngine/Rendering/DeferredGpuRenderer.cs` | 438 | 3 | 21 |
| `YamaEngine/Rendering/RenderPipeline.cs` | 424 | 36 | 95 |
| `YamaEngine/Rendering/BuiltinShadersGLSL.cs` | 420 | 5 | 35 |
| `YamaEngine/Rendering/ClusteredLighting.cs` | 398 | 6 | 53 |
| `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 397 | 3 | 40 |
| `YamaEngine/Rendering/RenderAbstraction.cs` | 365 | 13 | 78 |
| `YamaEngine/Rendering/SkinRenderingSystem.cs` | 365 | 8 | 61 |
| `YamaEngine/Rendering/TemporalAntiAliasing.cs` | 359 | 3 | 47 |
| `YamaEngine/Rendering/ShadowMapSystem.cs` | 356 | 4 | 12 |
| `YamaEngine/Rendering/DeferredShadersGLSL.cs` | 351 | 1 | 6 |
| `YamaEngine/Rendering/ParticleRenderer.cs` | 341 | 2 | 12 |
| `YamaEngine/Rendering/VolumetricCloudRenderer.cs` | 319 | 5 | 78 |
| `YamaEngine/Rendering/EyeRenderingSystem.cs` | 317 | 7 | 62 |
| `YamaEngine/Rendering/ClusteredForwardRenderer.cs` | 303 | 7 | 57 |
| `YamaEngine/Rendering/MultiResolutionRenderer.cs` | 301 | 5 | 52 |
| `YamaEngine/Rendering/HybridShading.cs` | 286 | 9 | 37 |
| `YamaEngine/Rendering/WaterRendering.cs` | 283 | 12 | 51 |
| `YamaEngine/Rendering/DeferredRenderPipeline.cs` | 280 | 4 | 29 |
| `YamaEngine/Rendering/Water/Real/WaterTextureGenerator.cs` | 280 | 1 | 5 |
| `YamaEngine/Rendering/MeshShaderPipeline.cs` | 278 | 5 | 34 |
| `YamaEngine/Rendering/ColorGrading.cs` | 271 | 11 | 37 |
| `YamaEngine/Rendering/ParticleShaders.cs` | 269 | 6 | 15 |
| `YamaEngine/Rendering/DepthOfFieldProcessor.cs` | 264 | 4 | 48 |
| `YamaEngine/Rendering/EditorPostProcess.cs` | 258 | 1 | 21 |
| `YamaEngine/Rendering/PathTracerBVHBuilder.cs` | 255 | 2 | 6 |
| `YamaEngine/Rendering/ToneMappingStack.cs` | 255 | 5 | 52 |
| `YamaEngine/Rendering/TerrainRenderer.cs` | 252 | 3 | 38 |
| `YamaEngine/Rendering/AdvancedVisibility.cs` | 248 | 10 | 35 |
| `YamaEngine/Rendering/AdditionalEffectShadersGLSL.cs` | 236 | 1 | 6 |
| `YamaEngine/Rendering/IBLShadersGLSL.cs` | 236 | 1 | 4 |
| `YamaEngine/Rendering/BloomSystem.cs` | 230 | 6 | 61 |
| `YamaEngine/Rendering/DynamicResolutionScaler.cs` | 229 | 5 | 48 |
| `YamaEngine/Rendering/PostProcessStackGLSL.cs` | 225 | 1 | 9 |
| `YamaEngine/Rendering/TemporalAntiAliasingV2.cs` | 223 | 5 | 51 |
| `YamaEngine/Rendering/MotionBlurSystem.cs` | 222 | 6 | 54 |
| `YamaEngine/Rendering/VirtualGeometry.cs` | 214 | 8 | 21 |
| `YamaEngine/Rendering/WorldRenderer.cs` | 197 | 3 | 35 |
| `YamaEngine/Rendering/RenderGapAudit.cs` | 192 | 3 | 17 |
| `YamaEngine/Rendering/SoftwareRasterizer.cs` | 188 | 6 | 46 |
| `YamaEngine/Rendering/SkinnedMeshShaders.cs` | 185 | 3 | 3 |
| `YamaEngine/Rendering/DeferredAdvancedPipeline.cs` | 169 | 1 | 11 |
| `YamaEngine/Rendering/SceneRendererIntegrationTypes.cs` | 158 | 7 | 25 |
| `YamaEngine/Rendering/GpuShaderCompiler.cs` | 157 | 2 | 10 |
| `YamaEngine/Rendering/TerrainShaders.cs` | 140 | 9 | 4 |
| `YamaEngine/Rendering/AtmosphereShadersGLSL.cs` | 134 | 1 | 2 |
| `YamaEngine/Rendering/VolumetricClouds.cs` | 113 | 3 | 14 |
| `YamaEngine/Rendering/Matrix4x4Utility.cs` | 26 | 1 | 3 |

## 行数最高的十个文件

- `YamaEngine/Rendering/FoliageRenderingSystem.cs` — 3080 行
- `YamaEngine/Rendering/RenderGraphV2.cs` — 2477 行
- `YamaEngine/Rendering/ColorGradingSystem.cs` — 2465 行
- `YamaEngine/Rendering/AtmosphereRenderer.cs` — 2147 行
- `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` — 2125 行
- `YamaEngine/Rendering/RenderPrimitives.cs` — 2096 行
- `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` — 1855 行
- `YamaEngine/Rendering/SparseShadowAtlases.cs` — 1819 行
- `YamaEngine/Rendering/VisibilityBufferRenderer.cs` — 1661 行
- `YamaEngine/Rendering/RayTracingReflections.cs` — 1563 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Numerics` | 1100 |
| `System.Runtime.InteropServices` | 967 |
| `System.Collections.Generic` | 891 |
| `YamaEngine.Shaders` | 727 |
| `System.Runtime.CompilerServices` | 285 |
| `YamaEngine.ECS` | 156 |
| `YamaEngine.Core` | 130 |
| `System.Linq` | 130 |
| `System.Text` | 103 |
| `System.Diagnostics` | 99 |
| `YamaEngine.World` | 92 |
| `System.IO` | 49 |
| `YamaEngine.Modeling` | 47 |
| `YamaEngine.Rendering.MatrixMath` | 43 |
| `System.Collections.Concurrent` | 36 |
| `YamaEngine.Assets` | 32 |
| `YamaEngine.Animation` | 28 |
| `YamaEngine.MicroCluster` | 28 |
| `YamaEngine.Particles` | 16 |
| `YamaEngine.AI` | 15 |
| `YamaEngine.Diagnostics` | 15 |
| `YamaEngine.Vulkan` | 13 |
| `YamaEngine.Skinning` | 13 |
| `YamaEngine.ShaderGraph` | 5 |
| `System.Globalization` | 3 |
| `YamaEngine.Assets.Importers` | 3 |
| `YamaEngine.DCC` | 3 |
| `System.Reflection` | 3 |
| `YamaEngine.VFX` | 2 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EngineApplication` | 1 |
| `SceneRendererReal` | 22 |
| `ReSTIRPipeline` | 2 |
| `SVGFPipeline` | 2 |
| `PathTracer` | 97 |
| `EntityComponentSystem` | 20 |
| `MicroClusterVisibility` | 11 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Rendering.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `QualityLevel` | `enum` | 0 | `YamaEngine/Rendering/AdaptiveQualitySystem.cs` | 29 |
| `DegradationStep` | `enum` | 0 | `YamaEngine/Rendering/AdaptiveQualitySystem.cs` | 50 |
| `QualityPreset` | `class` | 14 | `YamaEngine/Rendering/AdaptiveQualitySystem.cs` | 76 |
| `AdaptiveQualityState` | `struct` | 9 | `YamaEngine/Rendering/AdaptiveQualitySystem.cs` | 199 |
| `AdaptiveQualitySystem` | `class` | 25 | `YamaEngine/Rendering/AdaptiveQualitySystem.cs` | 230 |
| `AdditionalEffectShadersGLSL` | `class` | 6 | `YamaEngine/Rendering/AdditionalEffectShadersGLSL.cs` | 16 |
| `PBRMath` | `class` | 7 | `YamaEngine/Rendering/AdvancedPBRShading.cs` | 34 |
| `AdvancedMaterialParameters` | `struct` | 24 | `YamaEngine/Rendering/AdvancedPBRShading.cs` | 87 |
| `GGXNDF` | `class` | 6 | `YamaEngine/Rendering/AdvancedPBRShading.cs` | 171 |
| `DisneyPrincipledBRDF` | `class` | 2 | `YamaEngine/Rendering/AdvancedPBRShading.cs` | 243 |
| `BurleyDiffuse` | `class` | 1 | `YamaEngine/Rendering/AdvancedPBRShading.cs` | 434 |
| `SubsurfaceScattering` | `class` | 2 | `YamaEngine/Rendering/AdvancedPBRShading.cs` | 477 |
| `CharlieSheen` | `class` | 1 | `YamaEngine/Rendering/AdvancedPBRShading.cs` | 573 |
| `ClothShading` | `class` | 1 | `YamaEngine/Rendering/AdvancedPBRShading.cs` | 602 |
| `EyeShading` | `class` | 2 | `YamaEngine/Rendering/AdvancedPBRShading.cs` | 651 |
| `MaterialLayering` | `class` | 0 | `YamaEngine/Rendering/AdvancedPBRShading.cs` | 729 |
| `MaterialLayer` | `struct` | 5 | `YamaEngine/Rendering/AdvancedPBRShading.cs` | 732 |
| `AdvancedPBRCB` | `struct` | 25 | `YamaEngine/Rendering/AdvancedPBRShading.cs` | 868 |
| `AdvancedShadowQuality` | `enum` | 0 | `YamaEngine/Rendering/AdvancedShadowPipeline.cs` | 40 |
| `ShadowLODMode` | `enum` | 0 | `YamaEngine/Rendering/AdvancedShadowPipeline.cs` | 43 |
| `PointLightShadowMode` | `enum` | 0 | `YamaEngine/Rendering/AdvancedShadowPipeline.cs` | 54 |
| `AdvancedShadowConfig` | `class` | 32 | `YamaEngine/Rendering/AdvancedShadowPipeline.cs` | 63 |
| `AdaptiveCascadeSplitter` | `class` | 2 | `YamaEngine/Rendering/AdvancedShadowPipeline.cs` | 144 |
| `LiSPSMCalculator` | `class` | 1 | `YamaEngine/Rendering/AdvancedShadowPipeline.cs` | 244 |
| `SoftShadowAlgorithms` | `class` | 7 | `YamaEngine/Rendering/AdvancedShadowPipeline.cs` | 345 |
| `PointLightShadowRenderer` | `class` | 2 | `YamaEngine/Rendering/AdvancedShadowPipeline.cs` | 568 |
| `PointLightShadowConstants` | `struct` | 16 | `YamaEngine/Rendering/AdvancedShadowPipeline.cs` | 583 |
| `ShadowFilterEnhanced` | `class` | 6 | `YamaEngine/Rendering/AdvancedShadowPipeline.cs` | 742 |
| `ShadowLODSystem` | `class` | 4 | `YamaEngine/Rendering/AdvancedShadowPipeline.cs` | 863 |
| `AdvancedShadowPipeline` | `class` | 0 | `YamaEngine/Rendering/AdvancedShadowPipeline.cs` | 916 |
| `AdvancedShadowConstants` | `struct` | 41 | `YamaEngine/Rendering/AdvancedShadowPipeline.cs` | 934 |
| `HzbOcclusionBuffer` | `class` | 8 | `YamaEngine/Rendering/AdvancedVisibility.cs` | 5 |
| `GpuDrawCandidate` | `class` | 9 | `YamaEngine/Rendering/AdvancedVisibility.cs` | 107 |
| `GpuDrawCommand` | `class` | 5 | `YamaEngine/Rendering/AdvancedVisibility.cs` | 126 |
| `GpuDrivenDrawList` | `class` | 4 | `YamaEngine/Rendering/AdvancedVisibility.cs` | 135 |
| `GpuDrivenDrawListBuilder` | `class` | 1 | `YamaEngine/Rendering/AdvancedVisibility.cs` | 143 |
| `AdvancedVisibilityStats` | `class` | 1 | `YamaEngine/Rendering/AdvancedVisibility.cs` | 181 |
| `SparseShadowAtlasRequest` | `record` | 0 | `YamaEngine/Rendering/AdvancedVisibility.cs` | 197 |
| `VSMAllocatedPage` | `record` | 0 | `YamaEngine/Rendering/AdvancedVisibility.cs` | 199 |
| `SparseShadowAtlasPlan` | `class` | 4 | `YamaEngine/Rendering/AdvancedVisibility.cs` | 201 |
| `SparseShadowAtlasScheduler` | `class` | 3 | `YamaEngine/Rendering/AdvancedVisibility.cs` | 209 |
| `AtmosphereSettings` | `class` | 39 | `YamaEngine/Rendering/AtmosphereRenderer.cs` | 21 |
| `AtmosphereLUT` | `class` | 15 | `YamaEngine/Rendering/AtmosphereRenderer.cs` | 121 |
| `AtmospherePhysics` | `class` | 12 | `YamaEngine/Rendering/AtmosphereRenderer.cs` | 163 |
| `CloudNoiseGenerator` | `class` | 16 | `YamaEngine/Rendering/AtmosphereRenderer.cs` | 418 |
| `VolumetricCloudRenderer` | `class` | 10 | `YamaEngine/Rendering/AtmosphereRenderer.cs` | 697 |
| `CloudShadowRenderer` | `class` | 4 | `YamaEngine/Rendering/AtmosphereRenderer.cs` | 986 |
| `GodRayRenderer` | `class` | 5 | `YamaEngine/Rendering/AtmosphereRenderer.cs` | 1046 |
| `OceanRenderer` | `class` | 17 | `YamaEngine/Rendering/AtmosphereRenderer.cs` | 1171 |
| `GerstnerWaveParams` | `struct` | 5 | `YamaEngine/Rendering/AtmosphereRenderer.cs` | 1646 |
| `CloudMarchCB` | `struct` | 11 | `YamaEngine/Rendering/AtmosphereRenderer.cs` | 1662 |
| `GodRayCB` | `struct` | 7 | `YamaEngine/Rendering/AtmosphereRenderer.cs` | 1690 |
| `AtmosphereRenderer` | `class` | 15 | `YamaEngine/Rendering/AtmosphereRenderer.cs` | 1713 |
| `SkyPrecomputeCB` | `struct` | 12 | `YamaEngine/Rendering/AtmosphereRenderer.cs` | 2013 |
| `SkyRenderCB` | `struct` | 7 | `YamaEngine/Rendering/AtmosphereRenderer.cs` | 2043 |
| `RootParam` | `class` | 3 | `YamaEngine/Rendering/AtmosphereRenderer.cs` | 2063 |
| `Complex` | `struct` | 12 | `YamaEngine/Rendering/AtmosphereRenderer.cs` | 2113 |
| `AtmosphereShadersGLSL` | `class` | 2 | `YamaEngine/Rendering/AtmosphereShadersGLSL.cs` | 17 |
| `AtmosphericModel` | `enum` | 0 | `YamaEngine/Rendering/AtmosphericScattering.cs` | 24 |
| `AtmosphericConfig` | `class` | 37 | `YamaEngine/Rendering/AtmosphericScattering.cs` | 41 |
| `RayleighScattering` | `class` | 4 | `YamaEngine/Rendering/AtmosphericScattering.cs` | 132 |
| `MieScattering` | `class` | 4 | `YamaEngine/Rendering/AtmosphericScattering.cs` | 178 |
| `AtmosphericOptics` | `class` | 3 | `YamaEngine/Rendering/AtmosphericScattering.cs` | 219 |
| `TransmittanceLUTGenerator` | `class` | 1 | `YamaEngine/Rendering/AtmosphericScattering.cs` | 293 |
| `AtmosphericCB` | `struct` | 26 | `YamaEngine/Rendering/AtmosphericScattering.cs` | 339 |
| `AtmosphericScattering` | `class` | 9 | `YamaEngine/Rendering/AtmosphericScattering.cs` | 375 |
| `BloomSettings` | `struct` | 12 | `YamaEngine/Rendering/BloomEffect.cs` | 28 |
| `BloomDownSampleCB` | `struct` | 4 | `YamaEngine/Rendering/BloomEffect.cs` | 123 |
| `BloomUpSampleCB` | `struct` | 4 | `YamaEngine/Rendering/BloomEffect.cs` | 132 |
| `BloomMipChain` | `class` | 1 | `YamaEngine/Rendering/BloomEffect.cs` | 151 |
| `MipLevel` | `struct` | 14 | `YamaEngine/Rendering/BloomEffect.cs` | 157 |
| `BloomPipeline` | `class` | 11 | `YamaEngine/Rendering/BloomEffect.cs` | 289 |
| `BloomConfig` | `class` | 21 | `YamaEngine/Rendering/BloomSystem.cs` | 21 |
| `BloomPrefilterCB` | `struct` | 8 | `YamaEngine/Rendering/BloomSystem.cs` | 56 |
| `BloomDownsampleCB` | `struct` | 3 | `YamaEngine/Rendering/BloomSystem.cs` | 69 |
| `BloomUpsampleCB` | `struct` | 7 | `YamaEngine/Rendering/BloomSystem.cs` | 77 |
| `BloomCompositeCB` | `struct` | 14 | `YamaEngine/Rendering/BloomSystem.cs` | 89 |
| `BloomSystem` | `class` | 8 | `YamaEngine/Rendering/BloomSystem.cs` | 107 |
| `BuiltinShaders` | `class` | 0 | `YamaEngine/Rendering/BuiltinShaders.cs` | 22 |
| `FrameConstants` | `struct` | 9 | `YamaEngine/Rendering/BuiltinShaders.cs` | 29 |
| `ObjectConstants` | `struct` | 7 | `YamaEngine/Rendering/BuiltinShaders.cs` | 43 |
| `ShadowConstants` | `struct` | 4 | `YamaEngine/Rendering/BuiltinShaders.cs` | 55 |
| `LineConstants` | `struct` | 3 | `YamaEngine/Rendering/BuiltinShaders.cs` | 64 |
| `VSInput` | `struct` | 0 | `YamaEngine/Rendering/BuiltinShaders.cs` | 101 |
| `VSOutput` | `struct` | 1 | `YamaEngine/Rendering/BuiltinShaders.cs` | 108 |
| `PSInput` | `struct` | 1 | `YamaEngine/Rendering/BuiltinShaders.cs` | 181 |
| `VSInput` | `struct` | 0 | `YamaEngine/Rendering/BuiltinShaders.cs` | 284 |
| `VSOutput` | `struct` | 1 | `YamaEngine/Rendering/BuiltinShaders.cs` | 290 |
| `PSInput` | `struct` | 7 | `YamaEngine/Rendering/BuiltinShaders.cs` | 310 |
| `VSInput` | `struct` | 0 | `YamaEngine/Rendering/BuiltinShaders.cs` | 461 |
| `VSOutput` | `struct` | 1 | `YamaEngine/Rendering/BuiltinShaders.cs` | 469 |
| `PSInput` | `struct` | 1 | `YamaEngine/Rendering/BuiltinShaders.cs` | 530 |
| `VSInput` | `struct` | 0 | `YamaEngine/Rendering/BuiltinShaders.cs` | 614 |
| `VSOutput` | `struct` | 1 | `YamaEngine/Rendering/BuiltinShaders.cs` | 620 |
| `PSInput` | `struct` | 1 | `YamaEngine/Rendering/BuiltinShaders.cs` | 650 |
| `PSInput` | `struct` | 1 | `YamaEngine/Rendering/BuiltinShaders.cs` | 680 |
| `PSInput` | `struct` | 5 | `YamaEngine/Rendering/BuiltinShaders.cs` | 716 |
| `BuiltinShadersGLSL` | `class` | 0 | `YamaEngine/Rendering/BuiltinShadersGLSL.cs` | 32 |
| `FrameConstants` | `struct` | 9 | `YamaEngine/Rendering/BuiltinShadersGLSL.cs` | 39 |
| `ObjectConstants` | `struct` | 7 | `YamaEngine/Rendering/BuiltinShadersGLSL.cs` | 53 |
| `ShadowConstants` | `struct` | 4 | `YamaEngine/Rendering/BuiltinShadersGLSL.cs` | 65 |
| `LineConstants` | `struct` | 15 | `YamaEngine/Rendering/BuiltinShadersGLSL.cs` | 74 |
| `CascadeSplitMode` | `enum` | 0 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 35 |
| `CascadeQuality` | `enum` | 0 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 48 |
| `ShadowFilterMethod` | `enum` | 0 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 61 |
| `CascadeShadowConfig` | `class` | 29 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 84 |
| `CascadeData` | `class` | 19 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 228 |
| `BoundingBox` | `struct` | 15 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 303 |
| `RenderableItem` | `class` | 12 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 400 |
| `CSMShadowVSConstants` | `struct` | 4 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 422 |
| `CSMShadowPSConstants` | `struct` | 23 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 432 |
| `CSMSplitCB` | `struct` | 5 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 461 |
| `CascadeSplitCalculator` | `class` | 3 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 475 |
| `CascadeCuller` | `class` | 4 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 624 |
| `OrthoProjectionBuilder` | `class` | 3 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 750 |
| `CSMShadowMapResources` | `class` | 10 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 857 |
| `CascadeShadowMapRenderer` | `class` | 26 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 995 |
| `ShadowMapSampler` | `class` | 3 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 1609 |
| `CameraData` | `class` | 19 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 1760 |
| `RHIConstantBuffer` | `class` | 5 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 1804 |
| `RHIDepthStencilView` | `class` | 2 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 1813 |
| `RHIShaderResourceView` | `class` | 1 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 1820 |
| `RHIDSVDesc` | `struct` | 4 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 1825 |
| `RHIDSVDimension` | `enum` | 0 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 1833 |
| `RHIMesh` | `class` | 4 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 1835 |
| `RendererViewExtensions` | `class` | 4 | `YamaEngine/Rendering/CascadeShadowMapRenderer.cs` | 1844 |
| `ChromaticAberrationSettings` | `struct` | 5 | `YamaEngine/Rendering/ChromaticAberrationVignette.cs` | 25 |
| `ChromaticAberrationEffect` | `class` | 2 | `YamaEngine/Rendering/ChromaticAberrationVignette.cs` | 54 |
| `VignetteSettings` | `struct` | 7 | `YamaEngine/Rendering/ChromaticAberrationVignette.cs` | 129 |
| `VignetteEffect` | `class` | 1 | `YamaEngine/Rendering/ChromaticAberrationVignette.cs` | 163 |
| `FilmGrainType` | `enum` | 0 | `YamaEngine/Rendering/ChromaticAberrationVignette.cs` | 203 |
| `FilmGrainSettings` | `struct` | 7 | `YamaEngine/Rendering/ChromaticAberrationVignette.cs` | 215 |
| `FilmGrainEffect` | `class` | 4 | `YamaEngine/Rendering/ChromaticAberrationVignette.cs` | 250 |
| `ToneMappingSettings` | `struct` | 5 | `YamaEngine/Rendering/ChromaticAberrationVignette.cs` | 336 |
| `GodRaySettings` | `struct` | 7 | `YamaEngine/Rendering/ChromaticAberrationVignette.cs` | 360 |
| `FXAASettings` | `struct` | 5 | `YamaEngine/Rendering/ChromaticAberrationVignette.cs` | 389 |
| `ColorGradingSettings` | `struct` | 25 | `YamaEngine/Rendering/ChromaticAberrationVignette.cs` | 418 |
| `ColorGradingEffect` | `class` | 7 | `YamaEngine/Rendering/ChromaticAberrationVignette.cs` | 509 |
| `LensEffectPipeline` | `class` | 6 | `YamaEngine/Rendering/ChromaticAberrationVignette.cs` | 679 |
| `ClusterForwardRendererConfig` | `class` | 21 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 36 |
| `LightCullingPrecision` | `enum` | 0 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 83 |
| `TransparentSortMode` | `enum` | 0 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 92 |
| `ClusterCoord` | `struct` | 8 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 106 |
| `ClusterAABB` | `struct` | 10 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 124 |
| `GPUClusterData` | `struct` | 4 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 191 |
| `ClusterForwardCB` | `struct` | 21 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 201 |
| `CFRCsmCB` | `struct` | 15 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 228 |
| `ClusterGridBuilder` | `class` | 12 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 252 |
| `ClusterCompactResult` | `class` | 4 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 498 |
| `ZPrePassRenderer` | `class` | 5 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 511 |
| `OpaqueForwardPass` | `class` | 4 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 583 |
| `OITRenderer` | `class` | 7 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 681 |
| `CSMManager` | `class` | 7 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 744 |
| `PBRMaterial` | `class` | 10 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 917 |
| `RenderMeshInstance` | `class` | 12 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 932 |
| `RenderObjectCB` | `struct` | 7 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 950 |
| `ClusterForwardStats` | `struct` | 13 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 962 |
| `ClusterForwardRenderer` | `class` | 9 | `YamaEngine/Rendering/ClusterForwardRenderer.cs` | 980 |
| `ClusteredForwardConfig` | `class` | 15 | `YamaEngine/Rendering/ClusteredForwardRenderer.cs` | 29 |
| `FPTileData` | `struct` | 4 | `YamaEngine/Rendering/ClusteredForwardRenderer.cs` | 50 |
| `FPLightingCB` | `struct` | 14 | `YamaEngine/Rendering/ClusteredForwardRenderer.cs` | 60 |
| `FPTileDepthReducer` | `class` | 6 | `YamaEngine/Rendering/ClusteredForwardRenderer.cs` | 79 |
| `FPLightCuller` | `class` | 8 | `YamaEngine/Rendering/ClusteredForwardRenderer.cs` | 118 |
| `FPStats` | `struct` | 2 | `YamaEngine/Rendering/ClusteredForwardRenderer.cs` | 208 |
| `ClusteredForwardRenderer` | `class` | 8 | `YamaEngine/Rendering/ClusteredForwardRenderer.cs` | 215 |
| `LightType` | `enum` | 0 | `YamaEngine/Rendering/ClusteredLighting.cs` | 25 |
| `GPULight` | `struct` | 11 | `YamaEngine/Rendering/ClusteredLighting.cs` | 40 |
| `ClusteredLightingSettings` | `class` | 9 | `YamaEngine/Rendering/ClusteredLighting.cs` | 56 |
| `ClusterLightData` | `struct` | 4 | `YamaEngine/Rendering/ClusteredLighting.cs` | 80 |
| `ClusteredLightingCB` | `struct` | 14 | `YamaEngine/Rendering/ClusteredLighting.cs` | 90 |
| `ClusteredLighting` | `class` | 15 | `YamaEngine/Rendering/ClusteredLighting.cs` | 111 |
| `TonemapOperator` | `enum` | 0 | `YamaEngine/Rendering/ColorGrading.cs` | 3 |
| `ColorSpace` | `enum` | 0 | `YamaEngine/Rendering/ColorGrading.cs` | 4 |
| `WhiteBalanceMode` | `enum` | 0 | `YamaEngine/Rendering/ColorGrading.cs` | 5 |
| `LutResolution` | `enum` | 0 | `YamaEngine/Rendering/ColorGrading.cs` | 6 |
| `ColorGrading` | `class` | 15 | `YamaEngine/Rendering/ColorGrading.cs` | 9 |
| `BloomEffect` | `class` | 5 | `YamaEngine/Rendering/ColorGrading.cs` | 180 |
| `MotionBlurEffect` | `class` | 2 | `YamaEngine/Rendering/ColorGrading.cs` | 207 |
| `DepthOfFieldEffect` | `class` | 3 | `YamaEngine/Rendering/ColorGrading.cs` | 213 |
| `Quality` | `enum` | 2 | `YamaEngine/Rendering/ColorGrading.cs` | 218 |
| `LensFlareEffect` | `class` | 5 | `YamaEngine/Rendering/ColorGrading.cs` | 228 |
| `SSAOEffect` | `class` | 5 | `YamaEngine/Rendering/ColorGrading.cs` | 249 |
| `LUTFormat` | `enum` | 0 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 37 |
| `LUTDimension` | `enum` | 0 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 50 |
| `LUTInterpolation` | `enum` | 0 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 59 |
| `ColorGradingSpace` | `enum` | 0 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 70 |
| `FilmEmulationPreset` | `enum` | 0 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 87 |
| `TonalRange` | `enum` | 0 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 105 |
| `LUT3D` | `class` | 12 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 119 |
| `LUT1D` | `class` | 6 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 241 |
| `ASC_CDL` | `struct` | 7 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 293 |
| `ColorGradingParams` | `class` | 41 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 337 |
| `Matrix3x3` | `struct` | 6 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 469 |
| `LUTLoader` | `class` | 7 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 506 |
| `ColorSpaceTransform` | `class` | 10 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 750 |
| `WhiteBalance` | `class` | 1 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 849 |
| `FilmGrainGenerator` | `class` | 1 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 925 |
| `FilmEmulationPresets` | `class` | 2 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 990 |
| `ColorGradingCB` | `struct` | 37 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 1123 |
| `ColorGradingSystem` | `class` | 15 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 1179 |
| `ColorGradingPresetManager` | `class` | 7 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 1688 |
| `CurvePoint` | `struct` | 3 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 1789 |
| `ToneCurve` | `class` | 6 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 1798 |
| `ColorGradingVolume` | `class` | 8 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 1943 |
| `ColorGradingVolumeManager` | `class` | 4 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 1989 |
| `GamutChecker` | `class` | 3 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 2042 |
| `WaveformGenerator` | `class` | 4 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 2084 |
| `LUTGenerator` | `class` | 7 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 2214 |
| `LUTBaker` | `class` | 3 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 2357 |
| `HDRDisplayMode` | `enum` | 0 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 2398 |
| `HDROutput` | `class` | 4 | `YamaEngine/Rendering/ColorGradingSystem.cs` | 2408 |
| `CrowdAnimationLod` | `enum` | 0 | `YamaEngine/Rendering/CrowdRenderingSystem.cs` | 33 |
| `CrowdAnimationState` | `enum` | 0 | `YamaEngine/Rendering/CrowdRenderingSystem.cs` | 47 |
| `CrowdGroupBehavior` | `enum` | 0 | `YamaEngine/Rendering/CrowdRenderingSystem.cs` | 64 |
| `MassEntityChunk` | `class` | 17 | `YamaEngine/Rendering/CrowdRenderingSystem.cs` | 88 |
| `MassEntityHandle` | `struct` | 9 | `YamaEngine/Rendering/CrowdRenderingSystem.cs` | 161 |
| `MassEntityWorld` | `class` | 7 | `YamaEngine/Rendering/CrowdRenderingSystem.cs` | 184 |
| `CrowdAgentProxy` | `struct` | 13 | `YamaEngine/Rendering/CrowdRenderingSystem.cs` | 252 |
| `CrowdVariantConfig` | `class` | 8 | `YamaEngine/Rendering/CrowdRenderingSystem.cs` | 320 |
| `FlowField` | `class` | 11 | `YamaEngine/Rendering/CrowdRenderingSystem.cs` | 356 |
| `CrowdGroup` | `class` | 9 | `YamaEngine/Rendering/CrowdRenderingSystem.cs` | 508 |
| `VertexAnimationTexture` | `class` | 9 | `YamaEngine/Rendering/CrowdRenderingSystem.cs` | 541 |
| `CrowdInstanceData` | `struct` | 8 | `YamaEngine/Rendering/CrowdRenderingSystem.cs` | 586 |
| `CrowdRenderBatch` | `class` | 6 | `YamaEngine/Rendering/CrowdRenderingSystem.cs` | 610 |
| `CrowdRenderingSystem` | `class` | 33 | `YamaEngine/Rendering/CrowdRenderingSystem.cs` | 635 |
| `CrowdRenderStats` | `class` | 8 | `YamaEngine/Rendering/CrowdRenderingSystem.cs` | 1234 |
| `DecalBlendMode` | `enum` | 0 | `YamaEngine/Rendering/DecalRenderer.cs` | 34 |
| `DecalType` | `enum` | 0 | `YamaEngine/Rendering/DecalRenderer.cs` | 59 |
| `DecalData` | `class` | 27 | `YamaEngine/Rendering/DecalRenderer.cs` | 78 |
| `DecalCB` | `struct` | 10 | `YamaEngine/Rendering/DecalRenderer.cs` | 227 |
| `DecalPoolCB` | `struct` | 7 | `YamaEngine/Rendering/DecalRenderer.cs` | 243 |
| `DecalGPUData` | `struct` | 10 | `YamaEngine/Rendering/DecalRenderer.cs` | 256 |
| `DecalAtlas` | `class` | 11 | `YamaEngine/Rendering/DecalRenderer.cs` | 279 |
| `DecalPool` | `class` | 10 | `YamaEngine/Rendering/DecalRenderer.cs` | 382 |
| `DecalRenderer` | `class` | 14 | `YamaEngine/Rendering/DecalRenderer.cs` | 562 |
| `RHIDeviceExt` | `interface` | 0 | `YamaEngine/Rendering/DecalRenderer.cs` | 865 |
| `RHIStructuredBuffer` | `class` | 4 | `YamaEngine/Rendering/DecalRenderer.cs` | 873 |
| `DecalDepthBiasMode` | `enum` | 0 | `YamaEngine/Rendering/DecalSystem.cs` | 40 |
| `DecalMaterial` | `class` | 6 | `YamaEngine/Rendering/DecalSystem.cs` | 55 |
| `DecalComponent` | `struct` | 16 | `YamaEngine/Rendering/DecalSystem.cs` | 75 |
| `DecalVertex` | `struct` | 3 | `YamaEngine/Rendering/DecalSystem.cs` | 150 |
| `DecalMeshBuilder` | `class` | 3 | `YamaEngine/Rendering/DecalSystem.cs` | 164 |
| `DecalProjector` | `class` | 3 | `YamaEngine/Rendering/DecalSystem.cs` | 269 |
| `DecalLifecycle` | `class` | 2 | `YamaEngine/Rendering/DecalSystem.cs` | 310 |
| `DecalSortMethod` | `enum` | 0 | `YamaEngine/Rendering/DecalSystem.cs` | 369 |
| `DecalSorter` | `class` | 1 | `YamaEngine/Rendering/DecalSystem.cs` | 380 |
| `DecalPresetType` | `enum` | 0 | `YamaEngine/Rendering/DecalSystem.cs` | 425 |
| `DecalPreset` | `class` | 2 | `YamaEngine/Rendering/DecalSystem.cs` | 436 |
| `DecalRenderResources` | `class` | 16 | `YamaEngine/Rendering/DecalSystem.cs` | 492 |
| `DecalSystem` | `class` | 11 | `YamaEngine/Rendering/DecalSystem.cs` | 752 |
| `DeferredAdvancedPipeline` | `class` | 11 | `YamaEngine/Rendering/DeferredAdvancedPipeline.cs` | 25 |
| `DeferredLightingUBO` | `struct` | 8 | `YamaEngine/Rendering/DeferredGpuRenderer.cs` | 27 |
| `DeferredMaterialUBO` | `struct` | 3 | `YamaEngine/Rendering/DeferredGpuRenderer.cs` | 49 |
| `DeferredGpuRenderer` | `class` | 10 | `YamaEngine/Rendering/DeferredGpuRenderer.cs` | 62 |
| `DeferredLightKind` | `enum` | 0 | `YamaEngine/Rendering/DeferredRenderPipeline.cs` | 26 |
| `DeferredLight` | `struct` | 13 | `YamaEngine/Rendering/DeferredRenderPipeline.cs` | 35 |
| `DeferredSurface` | `struct` | 9 | `YamaEngine/Rendering/DeferredRenderPipeline.cs` | 73 |
| `DeferredRenderPipeline` | `class` | 7 | `YamaEngine/Rendering/DeferredRenderPipeline.cs` | 97 |
| `DeferredShadersGLSL` | `class` | 6 | `YamaEngine/Rendering/DeferredShadersGLSL.cs` | 22 |
| `DemoSceneGenerator` | `class` | 7 | `YamaEngine/Rendering/DemoSceneGenerator.cs` | 21 |
| `DemoMesh` | `struct` | 8 | `YamaEngine/Rendering/DemoSceneGenerator.cs` | 526 |
| `BokehShape` | `enum` | 0 | `YamaEngine/Rendering/DepthOfFieldEffect.cs` | 25 |
| `DepthOfFieldSettings` | `struct` | 12 | `YamaEngine/Rendering/DepthOfFieldEffect.cs` | 47 |
| `DOFCoCCB` | `struct` | 8 | `YamaEngine/Rendering/DepthOfFieldEffect.cs` | 141 |
| `DOFBlurCB` | `struct` | 4 | `YamaEngine/Rendering/DepthOfFieldEffect.cs` | 154 |
| `DOFCompositeCB` | `struct` | 2 | `YamaEngine/Rendering/DepthOfFieldEffect.cs` | 163 |
| `BokehKernel` | `class` | 5 | `YamaEngine/Rendering/DepthOfFieldEffect.cs` | 177 |
| `DepthOfFieldPipeline` | `class` | 8 | `YamaEngine/Rendering/DepthOfFieldEffect.cs` | 425 |
| `BokehShapeV2` | `enum` | 0 | `YamaEngine/Rendering/DepthOfFieldProcessor.cs` | 20 |
| `DOFProcessorConfig` | `class` | 23 | `YamaEngine/Rendering/DepthOfFieldProcessor.cs` | 22 |
| `DOFProcessorCB` | `struct` | 18 | `YamaEngine/Rendering/DepthOfFieldProcessor.cs` | 87 |
| `DepthOfFieldProcessor` | `class` | 7 | `YamaEngine/Rendering/DepthOfFieldProcessor.cs` | 109 |
| `DRSState` | `enum` | 0 | `YamaEngine/Rendering/DynamicResolutionScaler.cs` | 32 |
| `DRSConfig` | `class` | 19 | `YamaEngine/Rendering/DynamicResolutionScaler.cs` | 35 |
| `DRSStats` | `struct` | 9 | `YamaEngine/Rendering/DynamicResolutionScaler.cs` | 60 |
| `DynamicResolutionScaler` | `class` | 13 | `YamaEngine/Rendering/DynamicResolutionScaler.cs` | 74 |
| `DRSUpsampleCB` | `struct` | 7 | `YamaEngine/Rendering/DynamicResolutionScaler.cs` | 219 |
| `GridVertex` | `struct` | 4 | `YamaEngine/Rendering/EditorGridRenderer.cs` | 45 |
| `GridSettings` | `class` | 14 | `YamaEngine/Rendering/EditorGridRenderer.cs` | 72 |
| `GridRenderData` | `class` | 6 | `YamaEngine/Rendering/EditorGridRenderer.cs` | 141 |
| `GridRenderer` | `class` | 8 | `YamaEngine/Rendering/EditorGridRenderer.cs` | 171 |
| `VSInput` | `struct` | 0 | `YamaEngine/Rendering/EditorGridRenderer.cs` | 508 |
| `VSOutput` | `struct` | 0 | `YamaEngine/Rendering/EditorGridRenderer.cs` | 514 |
| `PSInput` | `struct` | 7 | `YamaEngine/Rendering/EditorGridRenderer.cs` | 529 |
| `EditorPostProcessController` | `class` | 21 | `YamaEngine/Rendering/EditorPostProcess.cs` | 21 |
| `SH2Coefficients` | `struct` | 10 | `YamaEngine/Rendering/EfficientGIApproximation.cs` | 49 |
| `IrradianceProbe` | `struct` | 6 | `YamaEngine/Rendering/EfficientGIApproximation.cs` | 149 |
| `SparseIrradianceProbeField` | `class` | 11 | `YamaEngine/Rendering/EfficientGIApproximation.cs` | 167 |
| `LightweightLPV` | `class` | 9 | `YamaEngine/Rendering/EfficientGIApproximation.cs` | 410 |
| `ScreenSpaceGI` | `class` | 4 | `YamaEngine/Rendering/EfficientGIApproximation.cs` | 515 |
| `TemporalGIAccumulator` | `class` | 5 | `YamaEngine/Rendering/EfficientGIApproximation.cs` | 605 |
| `GIQualityLevel` | `enum` | 0 | `YamaEngine/Rendering/EfficientGIApproximation.cs` | 672 |
| `EfficientGIPipeline` | `class` | 12 | `YamaEngine/Rendering/EfficientGIApproximation.cs` | 689 |
| `EyeRegion` | `enum` | 0 | `YamaEngine/Rendering/EyeRenderer.cs` | 41 |
| `EyeAnatomy` | `class` | 14 | `YamaEngine/Rendering/EyeRenderer.cs` | 65 |
| `EyeComponent` | `struct` | 20 | `YamaEngine/Rendering/EyeRenderer.cs` | 119 |
| `EyeVertex` | `struct` | 4 | `YamaEngine/Rendering/EyeRenderer.cs` | 213 |
| `EyeMesh` | `class` | 7 | `YamaEngine/Rendering/EyeRenderer.cs` | 228 |
| `EyeMeshGenerator` | `class` | 5 | `YamaEngine/Rendering/EyeRenderer.cs` | 265 |
| `IrisTextureGenerator` | `class` | 4 | `YamaEngine/Rendering/EyeRenderer.cs` | 488 |
| `CorneaOptics` | `class` | 0 | `YamaEngine/Rendering/EyeRenderer.cs` | 639 |
| `CorneaRefractParams` | `struct` | 7 | `YamaEngine/Rendering/EyeRenderer.cs` | 644 |
| `GazeTracker` | `class` | 7 | `YamaEngine/Rendering/EyeRenderer.cs` | 702 |
| `EyelidAnimator` | `class` | 2 | `YamaEngine/Rendering/EyeRenderer.cs` | 773 |
| `EyeRenderer` | `class` | 8 | `YamaEngine/Rendering/EyeRenderer.cs` | 851 |
| `EyeShaderConstants` | `struct` | 17 | `YamaEngine/Rendering/EyeRenderer.cs` | 1127 |
| `EyeRenderSystem` | `class` | 7 | `YamaEngine/Rendering/EyeRenderer.cs` | 1174 |
| `BinocularEyeRenderer` | `class` | 6 | `YamaEngine/Rendering/EyeRenderer.cs` | 1264 |
| `EyeShadingMode` | `enum` | 0 | `YamaEngine/Rendering/EyeRenderingSystem.cs` | 32 |
| `EyeParameters` | `class` | 21 | `YamaEngine/Rendering/EyeRenderingSystem.cs` | 47 |
| `IrisRefraction` | `class` | 2 | `YamaEngine/Rendering/EyeRenderingSystem.cs` | 98 |
| `CorneaSpecularParams` | `class` | 6 | `YamaEngine/Rendering/EyeRenderingSystem.cs` | 145 |
| `CorneaSpecular` | `class` | 1 | `YamaEngine/Rendering/EyeRenderingSystem.cs` | 162 |
| `EyeRenderingCB` | `struct` | 23 | `YamaEngine/Rendering/EyeRenderingSystem.cs` | 201 |
| `EyeRenderingSystem` | `class` | 9 | `YamaEngine/Rendering/EyeRenderingSystem.cs` | 233 |
| `FoliageConstants` | `class` | 15 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 36 |
| `FoliageType` | `enum` | 0 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 90 |
| `FoliageLODLevel` | `enum` | 0 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 113 |
| `FoliageWindQuality` | `enum` | 0 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 128 |
| `Season` | `enum` | 0 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 142 |
| `GrassRenderMode` | `enum` | 0 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 151 |
| `ImposterBakeMode` | `enum` | 0 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 162 |
| `ImposterReconstructionMode` | `enum` | 0 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 173 |
| `FoliageAlphaMode` | `enum` | 0 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 184 |
| `FoliageInstance` | `struct` | 8 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 202 |
| `IndirectDrawArgs` | `struct` | 5 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 225 |
| `GrassBillboardInstance` | `struct` | 2 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 236 |
| `ImposterVertex` | `struct` | 4 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 246 |
| `FoliageTypeParams` | `struct` | 6 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 260 |
| `FoliageRenderConfig` | `class` | 22 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 281 |
| `OctahedralMapping` | `class` | 4 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 413 |
| `WindFieldParams` | `class` | 9 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 518 |
| `WindFieldCalculator` | `class` | 4 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 541 |
| `ImposterBakeRequest` | `class` | 11 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 698 |
| `ImposterBakeResult` | `class` | 10 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 725 |
| `ImposterBaker` | `class` | 10 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 750 |
| `FoliageTypeDesc` | `class` | 25 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 1019 |
| `FoliageCuller` | `class` | 4 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 1122 |
| `SeasonSystem` | `class` | 9 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 1228 |
| `FoliageInteractionPoint` | `struct` | 7 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 1326 |
| `FoliageInteractionSystem` | `class` | 9 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 1345 |
| `TreeRenderer` | `class` | 7 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 1518 |
| `LeafParticle` | `struct` | 9 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 1764 |
| `LeafFallSystem` | `class` | 8 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 1778 |
| `FoliageSSS` | `class` | 3 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 1948 |
| `FoliageAlphaTest` | `class` | 3 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 2012 |
| `FoliageShadowRenderer` | `class` | 4 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 2059 |
| `FoliageDistributionParams` | `class` | 11 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 2150 |
| `FoliageDistributor` | `class` | 1 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 2177 |
| `FoliageGI` | `class` | 6 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 2276 |
| `FoliageRenderPipeline` | `class` | 12 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 2348 |
| `FoliageShaders` | `class` | 1 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 2520 |
| `FoliageInstance` | `struct` | 0 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 2524 |
| `VSOutput` | `struct` | 1 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 2549 |
| `PSInput` | `struct` | 1 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 2612 |
| `FoliageInstance` | `struct` | 0 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 2672 |
| `VSOutput` | `struct` | 1 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 2691 |
| `PSInput` | `struct` | 2 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 2749 |
| `FoliageInstance` | `struct` | 0 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 2825 |
| `IndirectDrawArgs` | `struct` | 0 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 2833 |
| `FoliageDebugVisualizer` | `class` | 3 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 2926 |
| `FoliageUtils` | `class` | 5 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 2965 |
| `FoliageTypeManager` | `class` | 7 | `YamaEngine/Rendering/FoliageRenderingSystem.cs` | 3022 |
| `ForwardRendererSettings` | `class` | 15 | `YamaEngine/Rendering/ForwardRenderer.cs` | 30 |
| `ForwardCascadesCB` | `struct` | 7 | `YamaEngine/Rendering/ForwardRenderer.cs` | 66 |
| `ForwardClusterCB` | `struct` | 10 | `YamaEngine/Rendering/ForwardRenderer.cs` | 83 |
| `ForwardShadingCB` | `struct` | 14 | `YamaEngine/Rendering/ForwardRenderer.cs` | 99 |
| `ForwardPointLight` | `struct` | 8 | `YamaEngine/Rendering/ForwardRenderer.cs` | 119 |
| `ForwardRenderResult` | `class` | 5 | `YamaEngine/Rendering/ForwardRenderer.cs` | 140 |
| `ForwardRenderer` | `class` | 17 | `YamaEngine/Rendering/ForwardRenderer.cs` | 157 |
| `GPUDrivenPipelineSettings` | `class` | 8 | `YamaEngine/Rendering/GPUDrivenPipeline.cs` | 26 |
| `InstanceCullCB` | `struct` | 10 | `YamaEngine/Rendering/GPUDrivenPipeline.cs` | 48 |
| `ClusterCullCB` | `struct` | 10 | `YamaEngine/Rendering/GPUDrivenPipeline.cs` | 64 |
| `DrawMergeCB` | `struct` | 4 | `YamaEngine/Rendering/GPUDrivenPipeline.cs` | 80 |
| `VisibilityGenCB` | `struct` | 8 | `YamaEngine/Rendering/GPUDrivenPipeline.cs` | 90 |
| `MegaDrawRecord` | `struct` | 4 | `YamaEngine/Rendering/GPUDrivenPipeline.cs` | 104 |
| `GPUDrivenPipelineStats` | `class` | 8 | `YamaEngine/Rendering/GPUDrivenPipeline.cs` | 117 |
| `GPUDrivenPipeline` | `class` | 21 | `YamaEngine/Rendering/GPUDrivenPipeline.cs` | 141 |
| `GPUInstanceData` | `struct` | 16 | `YamaEngine/Rendering/GPUScene.cs` | 26 |
| `DrawIndexedIndirectArgs` | `struct` | 5 | `YamaEngine/Rendering/GPUScene.cs` | 87 |
| `DispatchMeshIndirectArgs` | `struct` | 3 | `YamaEngine/Rendering/GPUScene.cs` | 98 |
| `ClusterDrawArgs` | `struct` | 4 | `YamaEngine/Rendering/GPUScene.cs` | 107 |
| `VisibilityFeedback` | `struct` | 4 | `YamaEngine/Rendering/GPUScene.cs` | 117 |
| `HZBConstants` | `struct` | 6 | `YamaEngine/Rendering/GPUScene.cs` | 131 |
| `GPUScene` | `class` | 25 | `YamaEngine/Rendering/GPUScene.cs` | 145 |
| `GeometryBufferChannel` | `enum` | 0 | `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 32 |
| `ShadingModel` | `enum` | 0 | `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 45 |
| `GeometryBufferMaterialFlags` | `enum` | 0 | `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 63 |
| `GeometryBufferFormats` | `class` | 13 | `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 77 |
| `GeometryBufferPixel` | `struct` | 14 | `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 137 |
| `GeometryBufferGenCB` | `struct` | 14 | `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 157 |
| `GeometryBufferObjectCB` | `struct` | 9 | `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 177 |
| `NormalEncodeMethod` | `enum` | 0 | `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 195 |
| `NormalCodec` | `class` | 6 | `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 203 |
| `GeometryBufferConfig` | `class` | 15 | `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 274 |
| `GeometryBufferDebugMode` | `enum` | 0 | `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 347 |
| `GeometryBufferResources` | `class` | 13 | `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 369 |
| `GeometryBufferPipelineCache` | `class` | 5 | `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 491 |
| `GeometryBufferStats` | `struct` | 10 | `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 558 |
| `GeometryBufferGenerator` | `class` | 9 | `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 576 |
| `GeometryBufferReader` | `class` | 4 | `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 832 |
| `GeometryBufferCompression` | `class` | 3 | `YamaEngine/Rendering/GeometryBufferGenerator.cs` | 901 |
| `SHOrder` | `enum` | 0 | `YamaEngine/Rendering/GlobalIlluminationProbe.cs` | 43 |
| `SphericalHarmonics` | `class` | 7 | `YamaEngine/Rendering/GlobalIlluminationProbe.cs` | 55 |
| `GIProbe` | `struct` | 12 | `YamaEngine/Rendering/GlobalIlluminationProbe.cs` | 157 |
| `ProbeGrid` | `class` | 13 | `YamaEngine/Rendering/GlobalIlluminationProbe.cs` | 225 |
| `ProbeVolume` | `class` | 11 | `YamaEngine/Rendering/GlobalIlluminationProbe.cs` | 386 |
| `IrradianceVolume` | `class` | 9 | `YamaEngine/Rendering/GlobalIlluminationProbe.cs` | 435 |
| `Vector3i` | `struct` | 3 | `YamaEngine/Rendering/GlobalIlluminationProbe.cs` | 534 |
| `ProbeBaker` | `class` | 8 | `YamaEngine/Rendering/GlobalIlluminationProbe.cs` | 545 |
| `DynamicGIProbe` | `class` | 7 | `YamaEngine/Rendering/GlobalIlluminationProbe.cs` | 696 |
| `ReflectionProbeMode` | `enum` | 0 | `YamaEngine/Rendering/GlobalIlluminationProbe.cs` | 759 |
| `ReflectionProbe` | `class` | 20 | `YamaEngine/Rendering/GlobalIlluminationProbe.cs` | 774 |
| `ProbeBlendMode` | `enum` | 0 | `YamaEngine/Rendering/GlobalIlluminationProbe.cs` | 877 |
| `ProbeBlending` | `class` | 7 | `YamaEngine/Rendering/GlobalIlluminationProbe.cs` | 892 |
| `GIProbeVolumeComponent` | `struct` | 6 | `YamaEngine/Rendering/GlobalIlluminationProbe.cs` | 1031 |
| `ReflectionProbeComponent` | `struct` | 9 | `YamaEngine/Rendering/GlobalIlluminationProbe.cs` | 1050 |
| `GlobalIlluminationProbeSystem` | `class` | 15 | `YamaEngine/Rendering/GlobalIlluminationProbe.cs` | 1077 |
| `GpuPassKind` | `enum` | 0 | `YamaEngine/Rendering/GpuDeferredPipeline.cs` | 26 |
| `GpuRenderTarget` | `struct` | 6 | `YamaEngine/Rendering/GpuDeferredPipeline.cs` | 36 |
| `GpuPassRecord` | `class` | 10 | `YamaEngine/Rendering/GpuDeferredPipeline.cs` | 53 |
| `GpuPipelineDesc` | `class` | 6 | `YamaEngine/Rendering/GpuDeferredPipeline.cs` | 68 |
| `GpuPipelineStats` | `class` | 20 | `YamaEngine/Rendering/GpuDeferredPipeline.cs` | 79 |
| `GpuFramePlan` | `class` | 10 | `YamaEngine/Rendering/GpuDeferredPipeline.cs` | 106 |
| `GpuDeferredPipeline` | `class` | 25 | `YamaEngine/Rendering/GpuDeferredPipeline.cs` | 160 |
| `GpuPipelineBridge` | `class` | 6 | `YamaEngine/Rendering/GpuDeferredPipeline.cs` | 555 |
| `GpuShaderCompileResult` | `struct` | 7 | `YamaEngine/Rendering/GpuShaderCompiler.cs` | 19 |
| `GpuShaderCompiler` | `class` | 3 | `YamaEngine/Rendering/GpuShaderCompiler.cs` | 40 |
| `HairSettings` | `class` | 33 | `YamaEngine/Rendering/HairRenderer.cs` | 20 |
| `MarschnerBSDF` | `class` | 11 | `YamaEngine/Rendering/HairRenderer.cs` | 111 |
| `HairStrandVertex` | `struct` | 7 | `YamaEngine/Rendering/HairRenderer.cs` | 343 |
| `HairStrand` | `struct` | 7 | `YamaEngine/Rendering/HairRenderer.cs` | 366 |
| `HairAsset` | `class` | 7 | `YamaEngine/Rendering/HairRenderer.cs` | 388 |
| `HairPBDSimulator` | `class` | 4 | `YamaEngine/Rendering/HairRenderer.cs` | 477 |
| `HairStrandRenderer` | `class` | 8 | `YamaEngine/Rendering/HairRenderer.cs` | 803 |
| `ShellFurRenderer` | `class` | 3 | `YamaEngine/Rendering/HairRenderer.cs` | 1144 |
| `HairRenderCB` | `struct` | 16 | `YamaEngine/Rendering/HairRenderer.cs` | 1338 |
| `ShellFurCB` | `struct` | 10 | `YamaEngine/Rendering/HairRenderer.cs` | 1376 |
| `HairRenderer` | `class` | 9 | `YamaEngine/Rendering/HairRenderer.cs` | 1406 |
| `HairShadingModel` | `enum` | 0 | `YamaEngine/Rendering/HairRenderingSystem.cs` | 34 |
| `HairGeometryType` | `enum` | 0 | `YamaEngine/Rendering/HairRenderingSystem.cs` | 47 |
| `HairRenderingConfig` | `class` | 23 | `YamaEngine/Rendering/HairRenderingSystem.cs` | 64 |
| `HairQuality` | `enum` | 0 | `YamaEngine/Rendering/HairRenderingSystem.cs` | 178 |
| `HairColorMode` | `enum` | 0 | `YamaEngine/Rendering/HairRenderingSystem.cs` | 181 |
| `HairColorParams` | `struct` | 14 | `YamaEngine/Rendering/HairRenderingSystem.cs` | 197 |
| `HairColorCalculator` | `class` | 3 | `YamaEngine/Rendering/HairRenderingSystem.cs` | 259 |
| `KajiyaKayHair` | `class` | 3 | `YamaEngine/Rendering/HairRenderingSystem.cs` | 327 |
| `MarschnerParams` | `struct` | 11 | `YamaEngine/Rendering/HairRenderingSystem.cs` | 391 |
| `MarschnerHair` | `class` | 6 | `YamaEngine/Rendering/HairRenderingSystem.cs` | 432 |
| `HairMultipleScattering` | `class` | 1 | `YamaEngine/Rendering/HairRenderingSystem.cs` | 550 |
| `HairWindSimulator` | `class` | 3 | `YamaEngine/Rendering/HairRenderingSystem.cs` | 589 |
| `HairRenderingCB` | `struct` | 22 | `YamaEngine/Rendering/HairRenderingSystem.cs` | 638 |
| `HairRenderingSystem` | `class` | 9 | `YamaEngine/Rendering/HairRenderingSystem.cs` | 669 |
| `GeometryBufferSettings` | `class` | 4 | `YamaEngine/Rendering/HybridLightingRenderer.cs` | 26 |
| `AmbientOcclusionSettings` | `class` | 4 | `YamaEngine/Rendering/HybridLightingRenderer.cs` | 35 |
| `LightingSettings` | `class` | 6 | `YamaEngine/Rendering/HybridLightingRenderer.cs` | 43 |
| `AntialiasingSettings` | `class` | 3 | `YamaEngine/Rendering/HybridLightingRenderer.cs` | 53 |
| `DeferredRenderCB` | `struct` | 26 | `YamaEngine/Rendering/HybridLightingRenderer.cs` | 62 |
| `LightingConstants` | `struct` | 14 | `YamaEngine/Rendering/HybridLightingRenderer.cs` | 93 |
| `LightData` | `struct` | 9 | `YamaEngine/Rendering/HybridLightingRenderer.cs` | 112 |
| `AOMethod` | `enum` | 0 | `YamaEngine/Rendering/HybridLightingRenderer.cs` | 125 |
| `AAMethod` | `enum` | 2 | `YamaEngine/Rendering/HybridLightingRenderer.cs` | 126 |
| `HybridLightingRenderer` | `class` | 32 | `YamaEngine/Rendering/HybridLightingRenderer.cs` | 131 |
| `GeometryBufferTexture` | `enum` | 0 | `YamaEngine/Rendering/HybridShading.cs` | 3 |
| `GeometryBuffer` | `class` | 4 | `YamaEngine/Rendering/HybridShading.cs` | 6 |
| `PunctualLight` | `struct` | 3 | `YamaEngine/Rendering/HybridShading.cs` | 29 |
| `LightGridCell` | `struct` | 1 | `YamaEngine/Rendering/HybridShading.cs` | 36 |
| `ClusteredLightCulling` | `class` | 3 | `YamaEngine/Rendering/HybridShading.cs` | 41 |
| `MaterialShaderParams` | `struct` | 5 | `YamaEngine/Rendering/HybridShading.cs` | 89 |
| `ShaderEvaluator` | `class` | 3 | `YamaEngine/Rendering/HybridShading.cs` | 98 |
| `ShaderLibrary` | `class` | 14 | `YamaEngine/Rendering/HybridShading.cs` | 141 |
| `GeometryHelpers` | `class` | 4 | `YamaEngine/Rendering/HybridShading.cs` | 229 |
| `IBLShadersGLSL` | `class` | 4 | `YamaEngine/Rendering/IBLShadersGLSL.cs` | 19 |
| `LensFlareElementType` | `enum` | 0 | `YamaEngine/Rendering/LensFlareSystem.cs` | 33 |
| `LensFlareElement` | `class` | 12 | `YamaEngine/Rendering/LensFlareSystem.cs` | 59 |
| `LensFlareAsset` | `class` | 8 | `YamaEngine/Rendering/LensFlareSystem.cs` | 102 |
| `LensFlareComponent` | `struct` | 8 | `YamaEngine/Rendering/LensFlareSystem.cs` | 181 |
| `LensDirtTexture` | `class` | 7 | `YamaEngine/Rendering/LensFlareSystem.cs` | 213 |
| `AnamorphicFlare` | `class` | 7 | `YamaEngine/Rendering/LensFlareSystem.cs` | 266 |
| `AnamorphicFlareParams` | `struct` | 6 | `YamaEngine/Rendering/LensFlareSystem.cs` | 300 |
| `LensFlareOcclusion` | `class` | 8 | `YamaEngine/Rendering/LensFlareSystem.cs` | 316 |
| `LensFlarePerLightCB` | `struct` | 14 | `YamaEngine/Rendering/LensFlareSystem.cs` | 390 |
| `LensFlareElementCB` | `struct` | 13 | `YamaEngine/Rendering/LensFlareSystem.cs` | 424 |
| `LensFlareRenderer` | `class` | 12 | `YamaEngine/Rendering/LensFlareSystem.cs` | 445 |
| `LightResolveMode` | `enum` | 0 | `YamaEngine/Rendering/LightResolveProcessor.cs` | 30 |
| `LightResolveConfig` | `class` | 21 | `YamaEngine/Rendering/LightResolveProcessor.cs` | 37 |
| `LightResolveCB` | `struct` | 19 | `YamaEngine/Rendering/LightResolveProcessor.cs` | 64 |
| `TiledLightData` | `struct` | 4 | `YamaEngine/Rendering/LightResolveProcessor.cs` | 89 |
| `LightingResult` | `struct` | 5 | `YamaEngine/Rendering/LightResolveProcessor.cs` | 99 |
| `BRDFUtility` | `class` | 10 | `YamaEngine/Rendering/LightResolveProcessor.cs` | 113 |
| `TiledLightCuller` | `class` | 8 | `YamaEngine/Rendering/LightResolveProcessor.cs` | 221 |
| `ClusterDeferredLightCuller` | `class` | 5 | `YamaEngine/Rendering/LightResolveProcessor.cs` | 286 |
| `LightResolveStats` | `struct` | 4 | `YamaEngine/Rendering/LightResolveProcessor.cs` | 333 |
| `LightResolveProcessor` | `class` | 9 | `YamaEngine/Rendering/LightResolveProcessor.cs` | 342 |
| `DeferredComposite` | `class` | 3 | `YamaEngine/Rendering/LightResolveProcessor.cs` | 456 |
| `DeferredIBL` | `class` | 7 | `YamaEngine/Rendering/LightResolveProcessor.cs` | 484 |
| `LightingQualityLevel` | `enum` | 0 | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 36 |
| `LightweightLightingConfig` | `class` | 26 | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 53 |
| `ScreenSpaceGodRays` | `class` | 4 | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 171 |
| `LightweightLensFlare` | `class` | 4 | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 238 |
| `LUTColorGrading` | `class` | 12 | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 315 |
| `ColorGradingPreset` | `enum` | 0 | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 494 |
| `VolumetricLightBeam` | `class` | 9 | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 511 |
| `AtmosphericScatteringApprox` | `class` | 12 | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 573 |
| `LightweightBloom` | `class` | 4 | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 658 |
| `ToneMapper` | `class` | 3 | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 784 |
| `LightweightLightingPipeline` | `class` | 10 | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 823 |
| `LumenQualityLevel` | `enum` | 0 | `YamaEngine/Rendering/LumenGlobalIllumination.cs` | 30 |
| `LumenGIConfig` | `class` | 23 | `YamaEngine/Rendering/LumenGlobalIllumination.cs` | 33 |
| `OctahedralParameterization` | `class` | 3 | `YamaEngine/Rendering/LumenGlobalIllumination.cs` | 123 |
| `LumenSurfaceCache` | `class` | 3 | `YamaEngine/Rendering/LumenGlobalIllumination.cs` | 184 |
| `SurfaceCachePage` | `struct` | 14 | `YamaEngine/Rendering/LumenGlobalIllumination.cs` | 219 |
| `LumenIrradianceProbe` | `struct` | 9 | `YamaEngine/Rendering/LumenGlobalIllumination.cs` | 533 |
| `LumenProbeField` | `class` | 10 | `YamaEngine/Rendering/LumenGlobalIllumination.cs` | 605 |
| `LumenDenoiser` | `class` | 8 | `YamaEngine/Rendering/LumenGlobalIllumination.cs` | 851 |
| `LumenGlobalIllumination` | `class` | 0 | `YamaEngine/Rendering/LumenGlobalIllumination.cs` | 989 |
| `LumenConstants` | `struct` | 37 | `YamaEngine/Rendering/LumenGlobalIllumination.cs` | 1011 |
| `MaterialTextureType` | `enum` | 0 | `YamaEngine/Rendering/MaterialSystem.cs` | 28 |
| `MaterialTextureSlot` | `class` | 10 | `YamaEngine/Rendering/MaterialSystem.cs` | 45 |
| `MaterialProperties` | `struct` | 13 | `YamaEngine/Rendering/MaterialSystem.cs` | 91 |
| `MaterialAsset` | `class` | 17 | `YamaEngine/Rendering/MaterialSystem.cs` | 167 |
| `MaterialInstance` | `class` | 18 | `YamaEngine/Rendering/MaterialSystem.cs` | 326 |
| `Matrix4x4Utility` | `class` | 3 | `YamaEngine/Rendering/Matrix4x4Utility.cs` | 9 |
| `ImportedMeshResult` | `struct` | 7 | `YamaEngine/Rendering/MeshImportPipeline.cs` | 46 |
| `ImportedMaterial` | `struct` | 11 | `YamaEngine/Rendering/MeshImportPipeline.cs` | 77 |
| `MeshImportPipeline` | `class` | 26 | `YamaEngine/Rendering/MeshImportPipeline.cs` | 125 |
| `MeshShaderConstants` | `struct` | 4 | `YamaEngine/Rendering/MeshShaderPipeline.cs` | 23 |
| `ASDispatchArgs` | `struct` | 4 | `YamaEngine/Rendering/MeshShaderPipeline.cs` | 40 |
| `MeshShaderCB` | `struct` | 10 | `YamaEngine/Rendering/MeshShaderPipeline.cs` | 54 |
| `MeshShaderPipeline` | `class` | 10 | `YamaEngine/Rendering/MeshShaderPipeline.cs` | 73 |
| `HybridRasterStrategy` | `class` | 6 | `YamaEngine/Rendering/MeshShaderPipeline.cs` | 243 |
| `MeshShaderDebugMode` | `enum` | 36 | `YamaEngine/Rendering/MeshShaderRenderer.cs` | 123 |
| `MeshletCullReason` | `enum` | 64 | `YamaEngine/Rendering/MeshShaderRenderer.cs` | 246 |
| `MicroClusterConstants` | `class` | 6 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 27 |
| `MicroClusterClusterGroup` | `struct` | 9 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 57 |
| `MicroClusterVertex` | `struct` | 6 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 81 |
| `MicroClusterTriangle` | `struct` | 3 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 97 |
| `MicroClusterQuadricError` | `struct` | 4 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 113 |
| `MicroClusterClusterizationResult` | `class` | 8 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 146 |
| `MicroClusterMeshAsset` | `class` | 13 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 171 |
| `MicroClusterPageTable` | `class` | 8 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 213 |
| `MicroClusterPhysicalPage` | `class` | 4 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 291 |
| `MicroClusterPage` | `struct` | 14 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 308 |
| `MicroClusterPageTableEntry` | `struct` | 4 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 346 |
| `MicroClusterPagePacker` | `class` | 3 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 363 |
| `MicroClusterGPUPageTable` | `class` | 11 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 449 |
| `MicroClusterLODEvaluator` | `class` | 3 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 567 |
| `MicroClusterStreamingManager` | `class` | 4 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 628 |
| `MicroClusterCullResult` | `class` | 7 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 673 |
| `MicroClusterVisibilityBuffer` | `class` | 6 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 702 |
| `MicroClusterMeshShaderArgs` | `struct` | 4 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 758 |
| `MicroClusterCullCB` | `struct` | 12 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 771 |
| `MicroClusterClusterBuilder` | `class` | 1 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 791 |
| `MicroClusterRenderer` | `class` | 0 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 1070 |
| `MicroClusterFrameConstants` | `struct` | 34 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 1119 |
| `HZBBuildConstants` | `struct` | 15 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 1661 |
| `MicroClusterVirtualGeometry` | `class` | 2 | `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs` | 2110 |
| `MotionBlurSettings` | `struct` | 8 | `YamaEngine/Rendering/MotionBlurEffect.cs` | 27 |
| `MBTileMaxCB` | `struct` | 3 | `YamaEngine/Rendering/MotionBlurEffect.cs` | 90 |
| `MBNeighborMaxCB` | `struct` | 3 | `YamaEngine/Rendering/MotionBlurEffect.cs` | 98 |
| `MBReconstructCB` | `struct` | 6 | `YamaEngine/Rendering/MotionBlurEffect.cs` | 106 |
| `VelocityBuffer` | `class` | 7 | `YamaEngine/Rendering/MotionBlurEffect.cs` | 126 |
| `MotionBlurPipeline` | `class` | 10 | `YamaEngine/Rendering/MotionBlurEffect.cs` | 233 |
| `MotionBlurQuality` | `enum` | 0 | `YamaEngine/Rendering/MotionBlurSystem.cs` | 23 |
| `MotionBlurConfig` | `class` | 18 | `YamaEngine/Rendering/MotionBlurSystem.cs` | 25 |
| `MotionBlurCB` | `struct` | 12 | `YamaEngine/Rendering/MotionBlurSystem.cs` | 54 |
| `CameraMotionData` | `struct` | 12 | `YamaEngine/Rendering/MotionBlurSystem.cs` | 71 |
| `MotionBlurTile` | `struct` | 4 | `YamaEngine/Rendering/MotionBlurSystem.cs` | 109 |
| `MotionBlurSystem` | `class` | 8 | `YamaEngine/Rendering/MotionBlurSystem.cs` | 117 |
| `ResolutionRegion` | `class` | 17 | `YamaEngine/Rendering/MultiResolutionRenderer.cs` | 31 |
| `UpsampleMethod` | `enum` | 0 | `YamaEngine/Rendering/MultiResolutionRenderer.cs` | 69 |
| `MultiResolutionConfig` | `class` | 18 | `YamaEngine/Rendering/MultiResolutionRenderer.cs` | 72 |
| `MultiResolutionRenderer` | `class` | 10 | `YamaEngine/Rendering/MultiResolutionRenderer.cs` | 96 |
| `MultiResUpsampleCB` | `struct` | 7 | `YamaEngine/Rendering/MultiResolutionRenderer.cs` | 291 |
| `NaniteEnhancedConstants` | `class` | 6 | `YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs` | 38 |
| `NaniteQualityLevel` | `enum` | 0 | `YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs` | 55 |
| `NaniteEnhancedConfig` | `class` | 11 | `YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs` | 58 |
| `NaniteEnhancedCluster` | `struct` | 22 | `YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs` | 98 |
| `NaniteEnhancedVertex` | `struct` | 7 | `YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs` | 127 |
| `NaniteEnhancedTriangle` | `struct` | 3 | `YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs` | 140 |
| `NaniteQEM` | `struct` | 5 | `YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs` | 149 |
| `NaniteMeshProcessor` | `class` | 5 | `YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs` | 191 |
| `NaniteVisibilityCulling` | `class` | 11 | `YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs` | 504 |
| `NaniteVisibilityRasterizer` | `class` | 9 | `YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs` | 704 |
| `NaniteVirtualGeometryEnhanced` | `class` | 0 | `YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs` | 903 |
| `NaniteConstants` | `struct` | 21 | `YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs` | 921 |
| `NaniteEnhancedMeshAsset` | `class` | 7 | `YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs` | 1094 |
| `NeuralSRModel` | `enum` | 0 | `YamaEngine/Rendering/NeuralSuperResolution.cs` | 32 |
| `SRQualityMode` | `enum` | 0 | `YamaEngine/Rendering/NeuralSuperResolution.cs` | 51 |
| `NeuralSRConfig` | `class` | 9 | `YamaEngine/Rendering/NeuralSuperResolution.cs` | 70 |
| `NeuralSuperResolution` | `class` | 18 | `YamaEngine/Rendering/NeuralSuperResolution.cs` | 109 |
| `ParticleData` | `struct` | 7 | `YamaEngine/Rendering/ParticleRenderer.cs` | 24 |
| `ParticleRenderer` | `class` | 5 | `YamaEngine/Rendering/ParticleRenderer.cs` | 38 |
| `ParticleShaders` | `class` | 0 | `YamaEngine/Rendering/ParticleShaders.cs` | 18 |
| `ParticleFrameConstants` | `struct` | 3 | `YamaEngine/Rendering/ParticleShaders.cs` | 25 |
| `ParticleEmitterConstants` | `struct` | 7 | `YamaEngine/Rendering/ParticleShaders.cs` | 33 |
| `VSInput` | `struct` | 0 | `YamaEngine/Rendering/ParticleShaders.cs` | 67 |
| `VSOutput` | `struct` | 1 | `YamaEngine/Rendering/ParticleShaders.cs` | 74 |
| `PSInput` | `struct` | 4 | `YamaEngine/Rendering/ParticleShaders.cs` | 96 |
| `PathTracerMode` | `enum` | 0 | `YamaEngine/Rendering/PathTracer.cs` | 26 |
| `PathTracerSettings` | `class` | 18 | `YamaEngine/Rendering/PathTracer.cs` | 39 |
| `PathTracerReservoir` | `struct` | 8 | `YamaEngine/Rendering/PathTracer.cs` | 84 |
| `PathTracerBVHNode` | `struct` | 5 | `YamaEngine/Rendering/PathTracer.cs` | 133 |
| `PathTracerVertex` | `struct` | 6 | `YamaEngine/Rendering/PathTracer.cs` | 150 |
| `PathTracerAccelerationStructure` | `class` | 12 | `YamaEngine/Rendering/PathTracer.cs` | 170 |
| `PathTracerEnvironmentSampler` | `class` | 8 | `YamaEngine/Rendering/PathTracer.cs` | 346 |
| `PathTracerCB` | `struct` | 24 | `YamaEngine/Rendering/PathTracer.cs` | 444 |
| `PathTracerSvgfCB` | `struct` | 8 | `YamaEngine/Rendering/PathTracer.cs` | 474 |
| `PathTracer` | `class` | 16 | `YamaEngine/Rendering/PathTracer.cs` | 489 |
| `PathTracerBVHBuildResult` | `class` | 5 | `YamaEngine/Rendering/PathTracerBVHBuilder.cs` | 25 |
| `PathTracerBVHBuilder` | `class` | 1 | `YamaEngine/Rendering/PathTracerBVHBuilder.cs` | 40 |
| `PlanarReflectionSettings` | `class` | 13 | `YamaEngine/Rendering/PlanarReflectionSystem.cs` | 45 |
| `PlanarReflectionComponent` | `struct` | 14 | `YamaEngine/Rendering/PlanarReflectionSystem.cs` | 102 |
| `PlanarReflectionCB` | `struct` | 13 | `YamaEngine/Rendering/PlanarReflectionSystem.cs` | 172 |
| `PlanarReflectionResult` | `class` | 14 | `YamaEngine/Rendering/PlanarReflectionSystem.cs` | 222 |
| `PlanarReflectionMath` | `class` | 10 | `YamaEngine/Rendering/PlanarReflectionSystem.cs` | 288 |
| `PooledReflectionRT` | `class` | 9 | `YamaEngine/Rendering/PlanarReflectionSystem.cs` | 465 |
| `ReflectionRenderTargetPool` | `class` | 6 | `YamaEngine/Rendering/PlanarReflectionSystem.cs` | 482 |
| `PlanarReflectionRenderer` | `class` | 6 | `YamaEngine/Rendering/PlanarReflectionSystem.cs` | 676 |
| `PlanarReflectionDebugger` | `class` | 3 | `YamaEngine/Rendering/PlanarReflectionSystem.cs` | 847 |
| `PlanarReflectionSystem` | `class` | 20 | `YamaEngine/Rendering/PlanarReflectionSystem.cs` | 900 |
| `PostProcessEffectType` | `enum` | 0 | `YamaEngine/Rendering/PostProcessStack.cs` | 28 |
| `VolumeBoundsType` | `enum` | 0 | `YamaEngine/Rendering/PostProcessStack.cs` | 63 |
| `PostProcessProfile` | `class` | 14 | `YamaEngine/Rendering/PostProcessStack.cs` | 86 |
| `PostProcessMaterial` | `class` | 4 | `YamaEngine/Rendering/PostProcessStack.cs` | 201 |
| `TextureSlot` | `enum` | 12 | `YamaEngine/Rendering/PostProcessStack.cs` | 225 |
| `PostProcessStack` | `class` | 0 | `YamaEngine/Rendering/PostProcessStack.cs` | 403 |
| `PipelineStage` | `enum` | 28 | `YamaEngine/Rendering/PostProcessStack.cs` | 412 |
| `PostProcessStackGLSL` | `class` | 9 | `YamaEngine/Rendering/PostProcessStackGLSL.cs` | 13 |
| `PostProcessSystem` | `class` | 32 | `YamaEngine/Rendering/PostProcessSystem.cs` | 18 |
| `VolumeShape` | `enum` | 0 | `YamaEngine/Rendering/PostProcessVolume.cs` | 28 |
| `VolumeBlendMode` | `enum` | 0 | `YamaEngine/Rendering/PostProcessVolume.cs` | 41 |
| `SsaoQuality` | `enum` | 0 | `YamaEngine/Rendering/PostProcessVolume.cs` | 54 |
| `SsrQuality` | `enum` | 0 | `YamaEngine/Rendering/PostProcessVolume.cs` | 57 |
| `ExposureOverride` | `struct` | 9 | `YamaEngine/Rendering/PostProcessVolume.cs` | 65 |
| `DepthOfFieldOverride` | `struct` | 8 | `YamaEngine/Rendering/PostProcessVolume.cs` | 81 |
| `MotionBlurOverride` | `struct` | 4 | `YamaEngine/Rendering/PostProcessVolume.cs` | 94 |
| `BloomOverride` | `struct` | 6 | `YamaEngine/Rendering/PostProcessVolume.cs` | 103 |
| `LensFlareOverride` | `struct` | 4 | `YamaEngine/Rendering/PostProcessVolume.cs` | 114 |
| `ChromaticAberrationOverride` | `struct` | 4 | `YamaEngine/Rendering/PostProcessVolume.cs` | 123 |
| `VignetteOverride` | `struct` | 6 | `YamaEngine/Rendering/PostProcessVolume.cs` | 132 |
| `FilmGrainOverride` | `struct` | 5 | `YamaEngine/Rendering/PostProcessVolume.cs` | 143 |
| `TonemappingOverride` | `struct` | 3 | `YamaEngine/Rendering/PostProcessVolume.cs` | 153 |
| `ColorGradingOverride` | `struct` | 11 | `YamaEngine/Rendering/PostProcessVolume.cs` | 161 |
| `SsaoOverride` | `struct` | 6 | `YamaEngine/Rendering/PostProcessVolume.cs` | 177 |
| `SsrOverride` | `struct` | 5 | `YamaEngine/Rendering/PostProcessVolume.cs` | 188 |
| `OutputScaleOverride` | `struct` | 2 | `YamaEngine/Rendering/PostProcessVolume.cs` | 198 |
| `PostProcessSettings` | `struct` | 15 | `YamaEngine/Rendering/PostProcessVolume.cs` | 209 |
| `Contribution` | `struct` | 6 | `YamaEngine/Rendering/PostProcessVolume.cs` | 301 |
| `PostProcessVolume` | `class` | 26 | `YamaEngine/Rendering/PostProcessVolume.cs` | 635 |
| `VolumeStack` | `class` | 7 | `YamaEngine/Rendering/PostProcessVolume.cs` | 824 |
| `PostProcessVolumeComponent` | `struct` | 4 | `YamaEngine/Rendering/PostProcessVolume.cs` | 867 |
| `VolumeBlendSystem` | `class` | 8 | `YamaEngine/Rendering/PostProcessVolume.cs` | 889 |
| `PostProcessingSettings` | `class` | 49 | `YamaEngine/Rendering/PostProcessingStack.cs` | 20 |
| `PostProcessCB` | `struct` | 4 | `YamaEngine/Rendering/PostProcessingStack.cs` | 145 |
| `PostProcessBloomCB` | `struct` | 5 | `YamaEngine/Rendering/PostProcessingStack.cs` | 155 |
| `PostProcessDoFCB` | `struct` | 8 | `YamaEngine/Rendering/PostProcessingStack.cs` | 166 |
| `PostProcessMotionBlurCB` | `struct` | 8 | `YamaEngine/Rendering/PostProcessingStack.cs` | 180 |
| `PostProcessTonemapCB` | `struct` | 12 | `YamaEngine/Rendering/PostProcessingStack.cs` | 194 |
| `PostProcessExposureCB` | `struct` | 8 | `YamaEngine/Rendering/PostProcessingStack.cs` | 212 |
| `PostProcessingStack` | `class` | 11 | `YamaEngine/Rendering/PostProcessingStack.cs` | 228 |
| `ProbeFieldQualityLevel` | `enum` | 0 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 25 |
| `ProbeFieldTraceMode` | `enum` | 0 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 28 |
| `ProbeFieldGISettings` | `class` | 27 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 41 |
| `ProbeFieldProbe` | `struct` | 6 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 146 |
| `ProbeFieldProbeGrid` | `class` | 10 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 193 |
| `ProbeFieldSurfaceCache` | `class` | 13 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 317 |
| `ProbeFieldVoxelScene` | `class` | 9 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 449 |
| `ProbeFieldSSGICB` | `struct` | 12 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 539 |
| `ProbeFieldGatherCB` | `struct` | 11 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 557 |
| `ProbeFieldSvgfCB` | `struct` | 9 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 574 |
| `ProbeFieldProbeState` | `enum` | 0 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 593 |
| `ProbeFieldProbeStateData` | `struct` | 6 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 607 |
| `ProbeFieldOctahedralEncoder` | `class` | 3 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 627 |
| `ProbeFieldCard` | `struct` | 10 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 668 |
| `ProbeFieldSurfaceCacheUpdatePolicy` | `class` | 3 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 697 |
| `ProbeFieldSparseVoxelOctree` | `class` | 4 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 759 |
| `SVONode` | `struct` | 7 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 778 |
| `ProbeFieldHiZTracer` | `class` | 3 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 848 |
| `HiZTraceCB` | `struct` | 11 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 861 |
| `ProbeFieldMotionVectorCB` | `struct` | 4 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 896 |
| `ProbeFieldGlobalIllumination` | `class` | 18 | `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs` | 915 |
| `SkyModel` | `enum` | 0 | `YamaEngine/Rendering/ProceduralSkySystem.cs` | 52 |
| `SkyBakeMode` | `enum` | 0 | `YamaEngine/Rendering/ProceduralSkySystem.cs` | 63 |
| `SkyCaptureTrigger` | `enum` | 0 | `YamaEngine/Rendering/ProceduralSkySystem.cs` | 72 |
| `SkyAtmosphereConfig` | `class` | 15 | `YamaEngine/Rendering/ProceduralSkySystem.cs` | 92 |
| `ProceduralSkyComponent` | `struct` | 9 | `YamaEngine/Rendering/ProceduralSkySystem.cs` | 157 |
| `ProceduralSkyCB` | `struct` | 19 | `YamaEngine/Rendering/ProceduralSkySystem.cs` | 185 |
| `StarfieldCB` | `struct` | 9 | `YamaEngine/Rendering/ProceduralSkySystem.cs` | 229 |
| `CelestialDiskCB` | `struct` | 8 | `YamaEngine/Rendering/ProceduralSkySystem.cs` | 251 |
| `CubemapBakeCB` | `struct` | 13 | `YamaEngine/Rendering/ProceduralSkySystem.cs` | 273 |
| `SunPositionCalculator` | `class` | 3 | `YamaEngine/Rendering/ProceduralSkySystem.cs` | 313 |
| `StarfieldRenderer` | `class` | 0 | `YamaEngine/Rendering/ProceduralSkySystem.cs` | 434 |
| `StarPoint` | `struct` | 14 | `YamaEngine/Rendering/ProceduralSkySystem.cs` | 438 |
| `ProceduralSkyRenderer` | `class` | 23 | `YamaEngine/Rendering/ProceduralSkySystem.cs` | 633 |
| `SkyCapture` | `class` | 12 | `YamaEngine/Rendering/ProceduralSkySystem.cs` | 949 |
| `DayNightCycleRenderer` | `class` | 7 | `YamaEngine/Rendering/ProceduralSkySystem.cs` | 1073 |
| `ProceduralSkySystem` | `class` | 14 | `YamaEngine/Rendering/ProceduralSkySystem.cs` | 1121 |
| `RayTracedShadowMode` | `enum` | 0 | `YamaEngine/Rendering/RayTracedShadows.cs` | 30 |
| `RTShadowQuality` | `enum` | 0 | `YamaEngine/Rendering/RayTracedShadows.cs` | 45 |
| `RTLightType` | `enum` | 0 | `YamaEngine/Rendering/RayTracedShadows.cs` | 58 |
| `RayTracedShadowConfig` | `class` | 26 | `YamaEngine/Rendering/RayTracedShadows.cs` | 73 |
| `RTShadowDebugView` | `enum` | 0 | `YamaEngine/Rendering/RayTracedShadows.cs` | 191 |
| `TLASInstance` | `class` | 10 | `YamaEngine/Rendering/RayTracedShadows.cs` | 206 |
| `BLASData` | `class` | 11 | `YamaEngine/Rendering/RayTracedShadows.cs` | 221 |
| `RTShadowCB` | `struct` | 24 | `YamaEngine/Rendering/RayTracedShadows.cs` | 244 |
| `ShadowRayPayload` | `struct` | 5 | `YamaEngine/Rendering/RayTracedShadows.cs` | 275 |
| `ShadowHitAttributes` | `struct` | 4 | `YamaEngine/Rendering/RayTracedShadows.cs` | 291 |
| `LightSampler` | `class` | 5 | `YamaEngine/Rendering/RayTracedShadows.cs` | 304 |
| `ReSTIRSample` | `struct` | 6 | `YamaEngine/Rendering/RayTracedShadows.cs` | 427 |
| `ReSTIRShadowPass` | `class` | 7 | `YamaEngine/Rendering/RayTracedShadows.cs` | 438 |
| `RTShadowTemporalAccumulator` | `class` | 8 | `YamaEngine/Rendering/RayTracedShadows.cs` | 559 |
| `RTShadowSpatialFilter` | `class` | 4 | `YamaEngine/Rendering/RayTracedShadows.cs` | 658 |
| `RayTracedShadowRenderer` | `class` | 13 | `YamaEngine/Rendering/RayTracedShadows.cs` | 735 |
| `RTAOIntegration` | `class` | 10 | `YamaEngine/Rendering/RayTracedShadows.cs` | 1056 |
| `RHIConstantBuffer` | `class` | 0 | `YamaEngine/Rendering/RayTracedShadows.cs` | 1133 |
| `RayTracedCommandListCompatibility` | `class` | 20 | `YamaEngine/Rendering/RayTracedShadows.cs` | 1142 |
| `RHIRayTracingGeometryType` | `enum` | 0 | `YamaEngine/Rendering/RayTracingReflections.cs` | 17 |
| `RHIAccelerationStructureLevel` | `enum` | 0 | `YamaEngine/Rendering/RayTracingReflections.cs` | 26 |
| `RHIAccelerationStructureBuildFlags` | `enum` | 0 | `YamaEngine/Rendering/RayTracingReflections.cs` | 36 |
| `RHIHitGroupDesc` | `struct` | 6 | `YamaEngine/Rendering/RayTracingReflections.cs` | 54 |
| `RHIRayTracingPipelineDesc` | `class` | 10 | `YamaEngine/Rendering/RayTracingReflections.cs` | 75 |
| `RHIRayTracingPipeline` | `class` | 3 | `YamaEngine/Rendering/RayTracingReflections.cs` | 103 |
| `RHIAccelerationStructure` | `class` | 5 | `YamaEngine/Rendering/RayTracingReflections.cs` | 121 |
| `RHIShaderBindingTableDesc` | `class` | 4 | `YamaEngine/Rendering/RayTracingReflections.cs` | 141 |
| `RHISBTEntry` | `struct` | 2 | `YamaEngine/Rendering/RayTracingReflections.cs` | 155 |
| `RHIShaderBindingTable` | `class` | 10 | `YamaEngine/Rendering/RayTracingReflections.cs` | 164 |
| `RHIRayTracingCommandListExtensions` | `class` | 3 | `YamaEngine/Rendering/RayTracingReflections.cs` | 199 |
| `RTReflectionQuality` | `enum` | 0 | `YamaEngine/Rendering/RayTracingReflections.cs` | 241 |
| `RTRayTypes` | `class` | 5 | `YamaEngine/Rendering/RayTracingReflections.cs` | 254 |
| `RTReflectionSettings` | `class` | 16 | `YamaEngine/Rendering/RayTracingReflections.cs` | 269 |
| `RTDenoiserType` | `enum` | 0 | `YamaEngine/Rendering/RayTracingReflections.cs` | 306 |
| `RefractionMaterial` | `struct` | 8 | `YamaEngine/Rendering/RayTracingReflections.cs` | 321 |
| `RTReflectionConstants` | `struct` | 18 | `YamaEngine/Rendering/RayTracingReflections.cs` | 349 |
| `RTDenoiserConstants` | `struct` | 11 | `YamaEngine/Rendering/RayTracingReflections.cs` | 391 |
| `RTAccelerationStructureManager` | `class` | 13 | `YamaEngine/Rendering/RayTracingReflections.cs` | 421 |
| `RTPipelineManager` | `class` | 8 | `YamaEngine/Rendering/RayTracingReflections.cs` | 525 |
| `SBTBuilder` | `class` | 4 | `YamaEngine/Rendering/RayTracingReflections.cs` | 729 |
| `RTDenoiser` | `class` | 6 | `YamaEngine/Rendering/RayTracingReflections.cs` | 850 |
| `RTShadowRenderer` | `class` | 6 | `YamaEngine/Rendering/RayTracingReflections.cs` | 1079 |
| `RTAmbientOcclusion` | `class` | 6 | `YamaEngine/Rendering/RayTracingReflections.cs` | 1169 |
| `RayTracingReflections` | `class` | 19 | `YamaEngine/Rendering/RayTracingReflections.cs` | 1247 |
| `ReSTIRConfig` | `class` | 10 | `YamaEngine/Rendering/ReSTIRDirectIllumination.cs` | 33 |
| `LightSample` | `struct` | 7 | `YamaEngine/Rendering/ReSTIRDirectIllumination.cs` | 60 |
| `TemporalReservoir` | `struct` | 9 | `YamaEngine/Rendering/ReSTIRDirectIllumination.cs` | 90 |
| `SpatialReservoir` | `struct` | 6 | `YamaEngine/Rendering/ReSTIRDirectIllumination.cs` | 200 |
| `LightTreeNode` | `struct` | 12 | `YamaEngine/Rendering/ReSTIRDirectIllumination.cs` | 219 |
| `LightTreeImportanceSampling` | `class` | 5 | `YamaEngine/Rendering/ReSTIRDirectIllumination.cs` | 257 |
| `ReSTIRPipeline` | `class` | 4 | `YamaEngine/Rendering/ReSTIRDirectIllumination.cs` | 683 |
| `ReSTIRCB` | `struct` | 15 | `YamaEngine/Rendering/ReSTIRDirectIllumination.cs` | 1098 |
| `IRenderDevice` | `interface` | 0 | `YamaEngine/Rendering/RenderAbstraction.cs` | 12 |
| `IResizableRenderDevice` | `interface` | 0 | `YamaEngine/Rendering/RenderAbstraction.cs` | 24 |
| `IRenderScene` | `interface` | 0 | `YamaEngine/Rendering/RenderAbstraction.cs` | 32 |
| `NullRenderDevice` | `class` | 5 | `YamaEngine/Rendering/RenderAbstraction.cs` | 41 |
| `RenderSceneBuilder` | `class` | 2 | `YamaEngine/Rendering/RenderAbstraction.cs` | 94 |
| `RenderSceneSnapshot` | `class` | 6 | `YamaEngine/Rendering/RenderAbstraction.cs` | 259 |
| `RenderMesh` | `class` | 13 | `YamaEngine/Rendering/RenderAbstraction.cs` | 269 |
| `RenderSkinnedMesh` | `class` | 10 | `YamaEngine/Rendering/RenderAbstraction.cs` | 290 |
| `RenderMaterial` | `class` | 5 | `YamaEngine/Rendering/RenderAbstraction.cs` | 304 |
| `RenderCamera` | `class` | 8 | `YamaEngine/Rendering/RenderAbstraction.cs` | 313 |
| `RenderLight` | `class` | 8 | `YamaEngine/Rendering/RenderAbstraction.cs` | 325 |
| `RenderDeviceCapabilities` | `class` | 4 | `YamaEngine/Rendering/RenderAbstraction.cs` | 337 |
| `FrameStats` | `class` | 17 | `YamaEngine/Rendering/RenderAbstraction.cs` | 345 |
| `GapStatus` | `enum` | 0 | `YamaEngine/Rendering/RenderGapAudit.cs` | 17 |
| `RenderGapItem` | `class` | 4 | `YamaEngine/Rendering/RenderGapAudit.cs` | 20 |
| `RenderGapReport` | `class` | 13 | `YamaEngine/Rendering/RenderGapAudit.cs` | 29 |
| `RenderGraphResourceType` | `enum` | 0 | `YamaEngine/Rendering/RenderGraph.cs` | 24 |
| `RenderGraphResourceFlags` | `enum` | 0 | `YamaEngine/Rendering/RenderGraph.cs` | 35 |
| `RenderGraphResourceDesc` | `class` | 14 | `YamaEngine/Rendering/RenderGraph.cs` | 53 |
| `RenderGraphResourceHandle` | `struct` | 11 | `YamaEngine/Rendering/RenderGraph.cs` | 99 |
| `RenderGraphPassType` | `enum` | 0 | `YamaEngine/Rendering/RenderGraph.cs` | 123 |
| `RenderGraphPass` | `class` | 8 | `YamaEngine/Rendering/RenderGraph.cs` | 133 |
| `RenderGraphResourceAccess` | `enum` | 0 | `YamaEngine/Rendering/RenderGraph.cs` | 180 |
| `CompiledRenderPass` | `class` | 5 | `YamaEngine/Rendering/RenderGraph.cs` | 195 |
| `RenderGraphResourceLifetime` | `class` | 5 | `YamaEngine/Rendering/RenderGraph.cs` | 205 |
| `RenderGraphContext` | `class` | 4 | `YamaEngine/Rendering/RenderGraph.cs` | 215 |
| `RenderGraphCompilationResult` | `class` | 7 | `YamaEngine/Rendering/RenderGraph.cs` | 252 |
| `RenderGraphStats` | `struct` | 3 | `YamaEngine/Rendering/RenderGraph.cs` | 273 |
| `RenderGraph` | `class` | 19 | `YamaEngine/Rendering/RenderGraph.cs` | 283 |
| `RG2ResourceType` | `enum` | 0 | `YamaEngine/Rendering/RenderGraphV2.cs` | 47 |
| `RG2ResourceFlags` | `enum` | 0 | `YamaEngine/Rendering/RenderGraphV2.cs` | 59 |
| `RG2PassType` | `enum` | 0 | `YamaEngine/Rendering/RenderGraphV2.cs` | 76 |
| `RG2ResourceAccess` | `enum` | 0 | `YamaEngine/Rendering/RenderGraphV2.cs` | 88 |
| `RG2ResourceDesc` | `struct` | 18 | `YamaEngine/Rendering/RenderGraphV2.cs` | 112 |
| `RG2Handle` | `struct` | 14 | `YamaEngine/Rendering/RenderGraphV2.cs` | 228 |
| `RG2Pass` | `class` | 22 | `YamaEngine/Rendering/RenderGraphV2.cs` | 265 |
| `RG2ResourceRef` | `struct` | 3 | `YamaEngine/Rendering/RenderGraphV2.cs` | 370 |
| `RG2PassBuilder` | `class` | 4 | `YamaEngine/Rendering/RenderGraphV2.cs` | 383 |
| `RG2AliasGroup` | `class` | 5 | `YamaEngine/Rendering/RenderGraphV2.cs` | 428 |
| `RG2ResourceEntry` | `class` | 13 | `YamaEngine/Rendering/RenderGraphV2.cs` | 443 |
| `RG2LifetimeManager` | `class` | 8 | `YamaEngine/Rendering/RenderGraphV2.cs` | 465 |
| `RG2BarrierBatcher` | `class` | 2 | `YamaEngine/Rendering/RenderGraphV2.cs` | 597 |
| `RG2BarrierRecord` | `struct` | 5 | `YamaEngine/Rendering/RenderGraphV2.cs` | 645 |
| `RG2AsyncComputeScheduler` | `class` | 5 | `YamaEngine/Rendering/RenderGraphV2.cs` | 664 |
| `RG2PassDependencyGraph` | `class` | 5 | `YamaEngine/Rendering/RenderGraphV2.cs` | 738 |
| `RG2CompiledPlan` | `class` | 7 | `YamaEngine/Rendering/RenderGraphV2.cs` | 860 |
| `RG2CompileStats` | `struct` | 9 | `YamaEngine/Rendering/RenderGraphV2.cs` | 888 |
| `RG2PassStats` | `struct` | 7 | `YamaEngine/Rendering/RenderGraphV2.cs` | 902 |
| `RG2ExecutionContext` | `class` | 7 | `YamaEngine/Rendering/RenderGraphV2.cs` | 914 |
| `RenderGraphV2` | `class` | 37 | `YamaEngine/Rendering/RenderGraphV2.cs` | 996 |
| `RG2Builder` | `class` | 10 | `YamaEngine/Rendering/RenderGraphV2.cs` | 1737 |
| `RG2DebugView` | `class` | 8 | `YamaEngine/Rendering/RenderGraphV2.cs` | 1801 |
| `RG2Profiler` | `class` | 9 | `YamaEngine/Rendering/RenderGraphV2.cs` | 1838 |
| `RG2Validator` | `class` | 1 | `YamaEngine/Rendering/RenderGraphV2.cs` | 1911 |
| `RG2PassTemplates` | `class` | 9 | `YamaEngine/Rendering/RenderGraphV2.cs` | 1963 |
| `RG2AliasHeap` | `class` | 6 | `YamaEngine/Rendering/RenderGraphV2.cs` | 2081 |
| `RG2ResourcePool` | `class` | 5 | `YamaEngine/Rendering/RenderGraphV2.cs` | 2133 |
| `RG2TimeSlicedExecutor` | `class` | 6 | `YamaEngine/Rendering/RenderGraphV2.cs` | 2197 |
| `RG2Blackboard` | `class` | 7 | `YamaEngine/Rendering/RenderGraphV2.cs` | 2265 |
| `RG2BlackboardExtensions` | `class` | 1 | `YamaEngine/Rendering/RenderGraphV2.cs` | 2304 |
| `RG2ExecutionContextExtensions` | `class` | 5 | `YamaEngine/Rendering/RenderGraphV2.cs` | 2322 |
| `RG2FrameStats` | `class` | 12 | `YamaEngine/Rendering/RenderGraphV2.cs` | 2389 |
| `RG2FrameStatsCollector` | `class` | 9 | `YamaEngine/Rendering/RenderGraphV2.cs` | 2412 |
| `RenderPath` | `enum` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 9 |
| `ShadowQuality` | `enum` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 10 |
| `AntiAliasing` | `enum` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 11 |
| `ReflectionMethod` | `enum` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 12 |
| `GlobalIllumination` | `enum` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 13 |
| `RenderFeatureFlags` | `enum` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 16 |
| `RenderPipelineSettings` | `class` | 9 | `YamaEngine/Rendering/RenderPipeline.cs` | 28 |
| `AABB` | `struct` | 17 | `YamaEngine/Rendering/RenderPipeline.cs` | 46 |
| `Sphere` | `struct` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 83 |
| `Plane` | `struct` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 84 |
| `Ray` | `struct` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 85 |
| `IntersectionResult` | `enum` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 87 |
| `Frustum` | `struct` | 3 | `YamaEngine/Rendering/RenderPipeline.cs` | 89 |
| `ViewData` | `struct` | 5 | `YamaEngine/Rendering/RenderPipeline.cs` | 124 |
| `FrameResourcePool` | `class` | 4 | `YamaEngine/Rendering/RenderPipeline.cs` | 137 |
| `GPUDrivenCullingSystem` | `class` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 153 |
| `VisibleInstance` | `struct` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 155 |
| `DrawCommand` | `struct` | 4 | `YamaEngine/Rendering/RenderPipeline.cs` | 156 |
| `IRenderPass` | `interface` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 182 |
| `BaseRenderPass` | `class` | 4 | `YamaEngine/Rendering/RenderPipeline.cs` | 184 |
| `ShadowMapPass` | `class` | 5 | `YamaEngine/Rendering/RenderPipeline.cs` | 192 |
| `SSAOPass` | `class` | 5 | `YamaEngine/Rendering/RenderPipeline.cs` | 214 |
| `BloomPass` | `class` | 4 | `YamaEngine/Rendering/RenderPipeline.cs` | 234 |
| `TonemappingPass` | `class` | 5 | `YamaEngine/Rendering/RenderPipeline.cs` | 242 |
| `DepthOfFieldPass` | `class` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 251 |
| `MotionBlurPass` | `class` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 252 |
| `ScreenSpaceReflectionPass` | `class` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 253 |
| `GeometryBufferPass` | `class` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 254 |
| `MainLightingPass` | `class` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 255 |
| `PresentPass` | `class` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 256 |
| `SceneRenderData` | `class` | 5 | `YamaEngine/Rendering/RenderPipeline.cs` | 262 |
| `VirtualTextureSystem` | `class` | 0 | `YamaEngine/Rendering/RenderPipeline.cs` | 275 |
| `Page` | `struct` | 3 | `YamaEngine/Rendering/RenderPipeline.cs` | 277 |
| `LightManager` | `class` | 10 | `YamaEngine/Rendering/RenderPipeline.cs` | 312 |
| `DecalManager` | `class` | 5 | `YamaEngine/Rendering/RenderPipeline.cs` | 343 |
| `RenderPipeline` | `class` | 7 | `YamaEngine/Rendering/RenderPipeline.cs` | 365 |
| `RenderVertex` | `struct` | 6 | `YamaEngine/Rendering/RenderPrimitives.cs` | 50 |
| `VertexData` | `struct` | 8 | `YamaEngine/Rendering/RenderPrimitives.cs` | 77 |
| `PBRVertex` | `struct` | 7 | `YamaEngine/Rendering/RenderPrimitives.cs` | 112 |
| `WorldConstants` | `struct` | 11 | `YamaEngine/Rendering/RenderPrimitives.cs` | 143 |
| `MaterialConstants` | `struct` | 13 | `YamaEngine/Rendering/RenderPrimitives.cs` | 172 |
| `MeshRenderResource` | `class` | 10 | `YamaEngine/Rendering/RenderPrimitives.cs` | 201 |
| `MeshGpuResource` | `class` | 12 | `YamaEngine/Rendering/RenderPrimitives.cs` | 308 |
| `ShaderCompileResult` | `class` | 7 | `YamaEngine/Rendering/RenderPrimitives.cs` | 433 |
| `PipelineStateCache` | `class` | 4 | `YamaEngine/Rendering/RenderPrimitives.cs` | 476 |
| `GpuConstantBuffer` | `class` | 12 | `YamaEngine/Rendering/RenderPrimitives.cs` | 562 |
| `PipelineStateObject` | `class` | 9 | `YamaEngine/Rendering/RenderPrimitives.cs` | 678 |
| `ConstantBuffer` | `class` | 7 | `YamaEngine/Rendering/RenderPrimitives.cs` | 1025 |
| `RenderItem` | `class` | 10 | `YamaEngine/Rendering/RenderPrimitives.cs` | 1088 |
| `SceneRenderer` | `class` | 16 | `YamaEngine/Rendering/RenderPrimitives.cs` | 1173 |
| `SimpleSceneRenderer` | `class` | 19 | `YamaEngine/Rendering/RenderPrimitives.cs` | 1530 |
| `SVGFConfig` | `class` | 12 | `YamaEngine/Rendering/SVGFDenoiser.cs` | 30 |
| `DenoisePixelData` | `struct` | 10 | `YamaEngine/Rendering/SVGFDenoiser.cs` | 61 |
| `AtrousWaveletFilter` | `class` | 3 | `YamaEngine/Rendering/SVGFDenoiser.cs` | 93 |
| `TemporalAccumulation` | `class` | 3 | `YamaEngine/Rendering/SVGFDenoiser.cs` | 264 |
| `VarianceGuidedFiltering` | `class` | 2 | `YamaEngine/Rendering/SVGFDenoiser.cs` | 494 |
| `SVGFPipeline` | `class` | 3 | `YamaEngine/Rendering/SVGFDenoiser.cs` | 613 |
| `SVGFCB` | `struct` | 15 | `YamaEngine/Rendering/SVGFDenoiser.cs` | 704 |
| `SceneViewInfo` | `class` | 4 | `YamaEngine/Rendering/SceneRendererIntegrationTypes.cs` | 36 |
| `ViewFrustum` | `struct` | 5 | `YamaEngine/Rendering/SceneRendererIntegrationTypes.cs` | 51 |
| `SceneCullResult` | `class` | 2 | `YamaEngine/Rendering/SceneRendererIntegrationTypes.cs` | 68 |
| `SceneRenderView` | `class` | 4 | `YamaEngine/Rendering/SceneRendererIntegrationTypes.cs` | 83 |
| `SceneStreamingRequest` | `class` | 4 | `YamaEngine/Rendering/SceneRendererIntegrationTypes.cs` | 99 |
| `RenderPrimitive` | `class` | 2 | `YamaEngine/Rendering/SceneRendererIntegrationTypes.cs` | 115 |
| `SceneResourceManager` | `class` | 4 | `YamaEngine/Rendering/SceneRendererIntegrationTypes.cs` | 127 |
| `MeshGPUResources` | `class` | 7 | `YamaEngine/Rendering/SceneRendererReal.cs` | 44 |
| `SceneRendererReal` | `class` | 30 | `YamaEngine/Rendering/SceneRendererReal.cs` | 76 |
| `AOAlgorithm` | `enum` | 0 | `YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs` | 40 |
| `AOQualityPreset` | `enum` | 0 | `YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs` | 51 |
| `AOBlurMode` | `enum` | 0 | `YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs` | 64 |
| `SSAOConfig` | `class` | 24 | `YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs` | 79 |
| `SSAOKernelGenerator` | `class` | 3 | `YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs` | 205 |
| `GTAOCalculator` | `class` | 2 | `YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs` | 307 |
| `SSAOCB` | `struct` | 27 | `YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs` | 486 |
| `AOBlurCB` | `struct` | 6 | `YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs` | 519 |
| `AOUpsampleCB` | `struct` | 5 | `YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs` | 531 |
| `AOTemporalCB` | `struct` | 6 | `YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs` | 542 |
| `AOResult` | `struct` | 4 | `YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs` | 558 |
| `ScreenSpaceAmbientOcclusion` | `class` | 13 | `YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs` | 574 |
| `AOParameterTransition` | `class` | 4 | `YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs` | 989 |
| `SSGIMode` | `enum` | 0 | `YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs` | 35 |
| `SSGISampleStrategy` | `enum` | 0 | `YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs` | 43 |
| `SSGIQuality` | `enum` | 0 | `YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs` | 53 |
| `SSGIConfig` | `class` | 23 | `YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs` | 66 |
| `SSGISampleGenerator` | `class` | 4 | `YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs` | 130 |
| `SSGICB` | `struct` | 26 | `YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs` | 199 |
| `HiZBuilder` | `class` | 6 | `YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs` | 235 |
| `MultiBounceGIDiffuser` | `class` | 7 | `YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs` | 341 |
| `ATrousFilter` | `class` | 5 | `YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs` | 477 |
| `SSGIResult` | `struct` | 5 | `YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs` | 563 |
| `ScreenSpaceGlobalIllumination` | `class` | 10 | `YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs` | 573 |
| `SSGIDebugView` | `class` | 1 | `YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs` | 925 |
| `GIBrightnessEstimator` | `class` | 2 | `YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs` | 942 |
| `ScreenSpaceReflectionConfig` | `class` | 16 | `YamaEngine/Rendering/ScreenSpaceReflections.cs` | 29 |
| `HZBBuilder` | `class` | 6 | `YamaEngine/Rendering/ScreenSpaceReflections.cs` | 74 |
| `RayHitResult` | `struct` | 7 | `YamaEngine/Rendering/ScreenSpaceReflections.cs` | 213 |
| `RayMarcher` | `class` | 2 | `YamaEngine/Rendering/ScreenSpaceReflections.cs` | 232 |
| `SSGIRayResult` | `struct` | 6 | `YamaEngine/Rendering/ScreenSpaceReflections.cs` | 376 |
| `SSGIIntegrator` | `class` | 4 | `YamaEngine/Rendering/ScreenSpaceReflections.cs` | 393 |
| `FSR2Upscaler` | `class` | 3 | `YamaEngine/Rendering/ScreenSpaceReflections.cs` | 636 |
| `ScreenSpaceReflectionSystem` | `class` | 2 | `YamaEngine/Rendering/ScreenSpaceReflections.cs` | 905 |
| `SSRSSGICB` | `struct` | 17 | `YamaEngine/Rendering/ScreenSpaceReflections.cs` | 1041 |
| `ShadowFilterType` | `enum` | 0 | `YamaEngine/Rendering/ShadowFilteringSystem.cs` | 30 |
| `ShadowFilterQuality` | `enum` | 0 | `YamaEngine/Rendering/ShadowFilteringSystem.cs` | 57 |
| `ShadowFilterConfig` | `class` | 24 | `YamaEngine/Rendering/ShadowFilteringSystem.cs` | 71 |
| `ShadowSampleGenerator` | `class` | 9 | `YamaEngine/Rendering/ShadowFilteringSystem.cs` | 187 |
| `PCFFilter` | `class` | 3 | `YamaEngine/Rendering/ShadowFilteringSystem.cs` | 292 |
| `PCSSFilter` | `class` | 5 | `YamaEngine/Rendering/ShadowFilteringSystem.cs` | 408 |
| `VSMFilter` | `class` | 5 | `YamaEngine/Rendering/ShadowFilteringSystem.cs` | 598 |
| `EVSMFilter` | `class` | 3 | `YamaEngine/Rendering/ShadowFilteringSystem.cs` | 686 |
| `MSMFilter` | `class` | 5 | `YamaEngine/Rendering/ShadowFilteringSystem.cs` | 745 |
| `SummedAreaTable` | `class` | 5 | `YamaEngine/Rendering/ShadowFilteringSystem.cs` | 844 |
| `ShadowFilterCB` | `struct` | 11 | `YamaEngine/Rendering/ShadowFilteringSystem.cs` | 930 |
| `ShadowFilterPass` | `class` | 6 | `YamaEngine/Rendering/ShadowFilteringSystem.cs` | 946 |
| `AdaptiveShadowFilter` | `class` | 5 | `YamaEngine/Rendering/ShadowFilteringSystem.cs` | 1072 |
| `ShadowFilteringSystem` | `class` | 10 | `YamaEngine/Rendering/ShadowFilteringSystem.cs` | 1164 |
| `ShadowMapSystem` | `class` | 1 | `YamaEngine/Rendering/ShadowMapSystem.cs` | 19 |
| `ShadowConstants` | `struct` | 10 | `YamaEngine/Rendering/ShadowMapSystem.cs` | 51 |
| `VSInput` | `struct` | 0 | `YamaEngine/Rendering/ShadowMapSystem.cs` | 222 |
| `VSOutput` | `struct` | 1 | `YamaEngine/Rendering/ShadowMapSystem.cs` | 227 |
| `ShadowFilterMode` | `enum` | 0 | `YamaEngine/Rendering/ShadowSystem.cs` | 14 |
| `ShadowAtlasPackMode` | `enum` | 0 | `YamaEngine/Rendering/ShadowSystem.cs` | 26 |
| `CascadeSplitScheme` | `enum` | 0 | `YamaEngine/Rendering/ShadowSystem.cs` | 33 |
| `ShadowBias` | `struct` | 8 | `YamaEngine/Rendering/ShadowSystem.cs` | 46 |
| `ShadowSettings` | `class` | 35 | `YamaEngine/Rendering/ShadowSystem.cs` | 90 |
| `CascadeFrustum` | `class` | 12 | `YamaEngine/Rendering/ShadowSystem.cs` | 152 |
| `ShadowFrustumComputer` | `class` | 4 | `YamaEngine/Rendering/ShadowSystem.cs` | 169 |
| `ShadowAtlasRect` | `struct` | 8 | `YamaEngine/Rendering/ShadowSystem.cs` | 332 |
| `ShadowAtlasPacker` | `class` | 10 | `YamaEngine/Rendering/ShadowSystem.cs` | 346 |
| `ShadowKernelGenerator` | `class` | 3 | `YamaEngine/Rendering/ShadowSystem.cs` | 571 |
| `VarianceShadowMap` | `class` | 5 | `YamaEngine/Rendering/ShadowSystem.cs` | 690 |
| `ShadowMapType` | `enum` | 0 | `YamaEngine/Rendering/ShadowSystem.cs` | 749 |
| `ShadowMapHandle` | `class` | 14 | `YamaEngine/Rendering/ShadowSystem.cs` | 751 |
| `DirectionalShadowHandle` | `class` | 8 | `YamaEngine/Rendering/ShadowSystem.cs` | 772 |
| `DirectionalShadowRenderer` | `class` | 3 | `YamaEngine/Rendering/ShadowSystem.cs` | 788 |
| `PointShadowRenderer` | `class` | 3 | `YamaEngine/Rendering/ShadowSystem.cs` | 901 |
| `SpotShadowRenderer` | `class` | 2 | `YamaEngine/Rendering/ShadowSystem.cs` | 967 |
| `ShadowCascadesCB` | `struct` | 14 | `YamaEngine/Rendering/ShadowSystem.cs` | 1024 |
| `ShadowPerLightCB` | `struct` | 9 | `YamaEngine/Rendering/ShadowSystem.cs` | 1043 |
| `ShadowAtlasResources` | `class` | 10 | `YamaEngine/Rendering/ShadowSystem.cs` | 1060 |
| `ShadowSystem` | `class` | 16 | `YamaEngine/Rendering/ShadowSystem.cs` | 1085 |
| `MatrixMath` | `class` | 5 | `YamaEngine/Rendering/ShadowSystem.cs` | 1477 |
| `SSSMethod` | `enum` | 0 | `YamaEngine/Rendering/SkinRenderingSystem.cs` | 32 |
| `SkinType` | `enum` | 0 | `YamaEngine/Rendering/SkinRenderingSystem.cs` | 49 |
| `SkinRenderingConfig` | `class` | 21 | `YamaEngine/Rendering/SkinRenderingSystem.cs` | 66 |
| `WrappedDiffuseSSS` | `class` | 2 | `YamaEngine/Rendering/SkinRenderingSystem.cs` | 126 |
| `PreIntegratedSkinBRDF` | `class` | 2 | `YamaEngine/Rendering/SkinRenderingSystem.cs` | 156 |
| `SubsurfaceProfile` | `class` | 11 | `YamaEngine/Rendering/SkinRenderingSystem.cs` | 204 |
| `SkinRenderingCB` | `struct` | 17 | `YamaEngine/Rendering/SkinRenderingSystem.cs` | 261 |
| `SkinRenderingSystem` | `class` | 8 | `YamaEngine/Rendering/SkinRenderingSystem.cs` | 287 |
| `SkinnedMeshShaders` | `class` | 1 | `YamaEngine/Rendering/SkinnedMeshShaders.cs` | 15 |
| `SkinnedVSInput` | `struct` | 0 | `YamaEngine/Rendering/SkinnedMeshShaders.cs` | 53 |
| `VSOutput` | `struct` | 2 | `YamaEngine/Rendering/SkinnedMeshShaders.cs` | 62 |
| `SoftwareRasterConstants` | `class` | 5 | `YamaEngine/Rendering/SoftwareRasterizer.cs` | 30 |
| `VisibilityBufferPixel` | `struct` | 14 | `YamaEngine/Rendering/SoftwareRasterizer.cs` | 49 |
| `BinTriangleRef` | `struct` | 4 | `YamaEngine/Rendering/SoftwareRasterizer.cs` | 126 |
| `BinHeader` | `struct` | 4 | `YamaEngine/Rendering/SoftwareRasterizer.cs` | 140 |
| `SoftwareRasterCB` | `struct` | 10 | `YamaEngine/Rendering/SoftwareRasterizer.cs` | 154 |
| `AttributeDecodeCB` | `struct` | 9 | `YamaEngine/Rendering/SoftwareRasterizer.cs` | 170 |
| `SparseShadowAtlasConfig` | `class` | 13 | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 30 |
| `VSMPageState` | `enum` | 0 | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 67 |
| `VSMPage` | `struct` | 9 | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 80 |
| `PhysicalPageAllocation` | `struct` | 2 | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 105 |
| `VSMPageTable` | `class` | 10 | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 116 |
| `CascadeViewInfo` | `struct` | 7 | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 313 |
| `LightViewMatrixCalculation` | `class` | 3 | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 332 |
| `RasterizationRequest` | `struct` | 3 | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 540 |
| `MeshCluster` | `struct` | 8 | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 551 |
| `RasterizationPipeline` | `class` | 4 | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 571 |
| `VisibilityCache` | `class` | 8 | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 795 |
| `PageStreamRequest` | `struct` | 3 | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 875 |
| `PageStreaming` | `class` | 4 | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 886 |
| `SparseShadowAtlasSystem` | `class` | 4 | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 1009 |
| `VSMCB` | `struct` | 17 | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 1160 |
| `VSMConstants` | `class` | 14 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 39 |
| `VSMLightType` | `enum` | 0 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 105 |
| `PhysicalPageState` | `enum` | 0 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 116 |
| `SparseShadowAtlasPage` | `struct` | 18 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 135 |
| `PhysicalPageAddress` | `struct` | 13 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 189 |
| `PageTableEntry` | `struct` | 10 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 229 |
| `PageTable` | `class` | 12 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 281 |
| `PageAllocator` | `class` | 9 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 368 |
| `DirtyPageTracker` | `class` | 7 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 515 |
| `PhysicalShadowMap` | `class` | 10 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 588 |
| `SparseShadowAtlasCache` | `class` | 12 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 661 |
| `DirectionalVSM` | `class` | 7 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 722 |
| `PointVSM` | `class` | 6 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 752 |
| `SpotVSM` | `class` | 6 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 776 |
| `VSMGpuResources` | `class` | 16 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 804 |
| `VSMConstantsCB` | `struct` | 14 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 857 |
| `VSMPageRenderTask` | `struct` | 8 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 900 |
| `VSMPageRequest` | `struct` | 8 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 922 |
| `VSMStats` | `class` | 8 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 939 |
| `IShadowProvider` | `interface` | 0 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 972 |
| `SparseShadowAtlasManager` | `class` | 17 | `YamaEngine/Rendering/SparseShadowAtlases.cs` | 995 |
| `SSSQualityLevel` | `enum` | 0 | `YamaEngine/Rendering/SubsurfaceScattering.cs` | 30 |
| `SSSMaterialParams` | `struct` | 11 | `YamaEngine/Rendering/SubsurfaceScattering.cs` | 47 |
| `SSSLayerParams` | `struct` | 6 | `YamaEngine/Rendering/SubsurfaceScattering.cs` | 105 |
| `SSSKernelSample` | `struct` | 3 | `YamaEngine/Rendering/SubsurfaceScattering.cs` | 133 |
| `SeparableSSSKernel` | `class` | 5 | `YamaEngine/Rendering/SubsurfaceScattering.cs` | 148 |
| `BurleySSSMapping` | `class` | 0 | `YamaEngine/Rendering/SubsurfaceScattering.cs` | 246 |
| `BurleyProfile` | `struct` | 6 | `YamaEngine/Rendering/SubsurfaceScattering.cs` | 250 |
| `PreintegratedSkinBRDF` | `class` | 7 | `YamaEngine/Rendering/SubsurfaceScattering.cs` | 313 |
| `SSSTransmissionCB` | `struct` | 7 | `YamaEngine/Rendering/SubsurfaceScattering.cs` | 379 |
| `SSSConstantsCB` | `struct` | 13 | `YamaEngine/Rendering/SubsurfaceScattering.cs` | 399 |
| `ScreenSpaceSSS` | `class` | 12 | `YamaEngine/Rendering/SubsurfaceScattering.cs` | 438 |
| `TAASettings` | `class` | 13 | `YamaEngine/Rendering/TemporalAntiAliasing.cs` | 24 |
| `TAACB` | `struct` | 20 | `YamaEngine/Rendering/TemporalAntiAliasing.cs` | 56 |
| `TemporalAntiAliasing` | `class` | 14 | `YamaEngine/Rendering/TemporalAntiAliasing.cs` | 84 |
| `TAAJitterPattern` | `enum` | 0 | `YamaEngine/Rendering/TemporalAntiAliasingV2.cs` | 24 |
| `TAAV2Config` | `class` | 23 | `YamaEngine/Rendering/TemporalAntiAliasingV2.cs` | 26 |
| `TAAV2CB` | `struct` | 14 | `YamaEngine/Rendering/TemporalAntiAliasingV2.cs` | 55 |
| `HaltonSequence` | `class` | 4 | `YamaEngine/Rendering/TemporalAntiAliasingV2.cs` | 73 |
| `TemporalAntiAliasingV2` | `class` | 10 | `YamaEngine/Rendering/TemporalAntiAliasingV2.cs` | 119 |
| `TSRQuality` | `enum` | 0 | `YamaEngine/Rendering/TemporalSuperResolution.cs` | 24 |
| `TSRBackend` | `enum` | 0 | `YamaEngine/Rendering/TemporalSuperResolution.cs` | 37 |
| `TemporalSuperResolutionSettings` | `class` | 4 | `YamaEngine/Rendering/TemporalSuperResolution.cs` | 50 |
| `TSRSettings` | `class` | 18 | `YamaEngine/Rendering/TemporalSuperResolution.cs` | 59 |
| `TSRAccumCB` | `struct` | 20 | `YamaEngine/Rendering/TemporalSuperResolution.cs` | 127 |
| `TSRUpscaleCB` | `struct` | 9 | `YamaEngine/Rendering/TemporalSuperResolution.cs` | 153 |
| `ITSRExternalUpscaler` | `interface` | 0 | `YamaEngine/Rendering/TemporalSuperResolution.cs` | 167 |
| `TemporalSuperResolution` | `class` | 21 | `YamaEngine/Rendering/TemporalSuperResolution.cs` | 185 |
| `TSREnhancedQuality` | `enum` | 0 | `YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs` | 38 |
| `TSRUpsampleFilter` | `enum` | 0 | `YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs` | 41 |
| `TSREnhancedConfig` | `class` | 22 | `YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs` | 44 |
| `YCoCgColorSpace` | `class` | 5 | `YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs` | 114 |
| `TSRUpsampleFilters` | `class` | 5 | `YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs` | 162 |
| `TSRMotionVectorCalculator` | `class` | 7 | `YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs` | 262 |
| `TemporalSuperResolutionEnhanced` | `class` | 0 | `YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs` | 387 |
| `TSREnhancedConstants` | `struct` | 45 | `YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs` | 417 |
| `TerrainRenderer` | `class` | 27 | `YamaEngine/Rendering/TerrainRenderer.cs` | 11 |
| `TerrainVertex` | `struct` | 3 | `YamaEngine/Rendering/TerrainRenderer.cs` | 234 |
| `TerrainConstants` | `struct` | 8 | `YamaEngine/Rendering/TerrainRenderer.cs` | 241 |
| `TerrainShaders` | `class` | 1 | `YamaEngine/Rendering/TerrainShaders.cs` | 3 |
| `VSInput` | `struct` | 0 | `YamaEngine/Rendering/TerrainShaders.cs` | 15 |
| `VSOutput` | `struct` | 1 | `YamaEngine/Rendering/TerrainShaders.cs` | 20 |
| `PSInput` | `struct` | 1 | `YamaEngine/Rendering/TerrainShaders.cs` | 49 |
| `HSInput` | `struct` | 0 | `YamaEngine/Rendering/TerrainShaders.cs` | 79 |
| `HSOutput` | `struct` | 0 | `YamaEngine/Rendering/TerrainShaders.cs` | 80 |
| `HSConstantOutput` | `struct` | 1 | `YamaEngine/Rendering/TerrainShaders.cs` | 81 |
| `DSInput` | `struct` | 0 | `YamaEngine/Rendering/TerrainShaders.cs` | 105 |
| `DSOutput` | `struct` | 0 | `YamaEngine/Rendering/TerrainShaders.cs` | 110 |
| `TextureFormat` | `enum` | 0 | `YamaEngine/Rendering/TextureManager.cs` | 28 |
| `TextureImportSettings` | `class` | 7 | `YamaEngine/Rendering/TextureManager.cs` | 45 |
| `TextureManager` | `class` | 22 | `YamaEngine/Rendering/TextureManager.cs` | 76 |
| `ToneMappingMode` | `enum` | 0 | `YamaEngine/Rendering/ToneMappingStack.cs` | 29 |
| `ToneMappingConfig` | `class` | 19 | `YamaEngine/Rendering/ToneMappingStack.cs` | 31 |
| `ToneMappingCB` | `struct` | 15 | `YamaEngine/Rendering/ToneMappingStack.cs` | 56 |
| `ToneMappingFunctions` | `class` | 9 | `YamaEngine/Rendering/ToneMappingStack.cs` | 76 |
| `ToneMappingStack` | `class` | 9 | `YamaEngine/Rendering/ToneMappingStack.cs` | 181 |
| `ShadingRate` | `enum` | 0 | `YamaEngine/Rendering/VariableRateShading.cs` | 41 |
| `ShadingRateCombiner` | `enum` | 0 | `YamaEngine/Rendering/VariableRateShading.cs` | 66 |
| `VRSDriverMode` | `enum` | 0 | `YamaEngine/Rendering/VariableRateShading.cs` | 79 |
| `VRSConfig` | `class` | 20 | `YamaEngine/Rendering/VariableRateShading.cs` | 94 |
| `FoveatedVRSConfig` | `class` | 14 | `YamaEngine/Rendering/VariableRateShading.cs` | 189 |
| `VRSTool` | `class` | 4 | `YamaEngine/Rendering/VariableRateShading.cs` | 263 |
| `VRSTextureGenerator` | `class` | 13 | `YamaEngine/Rendering/VariableRateShading.cs` | 352 |
| `VariableRateShadingManager` | `class` | 13 | `YamaEngine/Rendering/VariableRateShading.cs` | 754 |
| `VRSPassCB` | `struct` | 13 | `YamaEngine/Rendering/VariableRateShading.cs` | 894 |
| `VegetationConstants` | `class` | 9 | `YamaEngine/Rendering/VegetationSystem.cs` | 33 |
| `VegetationLODLevel` | `enum` | 0 | `YamaEngine/Rendering/VegetationSystem.cs` | 64 |
| `WindQuality` | `enum` | 0 | `YamaEngine/Rendering/VegetationSystem.cs` | 79 |
| `VegetationInstance` | `struct` | 5 | `YamaEngine/Rendering/VegetationSystem.cs` | 104 |
| `VegetationDistributionParams` | `struct` | 13 | `YamaEngine/Rendering/VegetationSystem.cs` | 122 |
| `VegetationTypeDesc` | `class` | 10 | `YamaEngine/Rendering/VegetationSystem.cs` | 151 |
| `VegetationCullCB` | `struct` | 17 | `YamaEngine/Rendering/VegetationSystem.cs` | 181 |
| `WindCB` | `struct` | 11 | `YamaEngine/Rendering/VegetationSystem.cs` | 214 |
| `VegetationScatterCB` | `struct` | 10 | `YamaEngine/Rendering/VegetationSystem.cs` | 240 |
| `VegetationDensityMap` | `class` | 10 | `YamaEngine/Rendering/VegetationSystem.cs` | 272 |
| `WindAnimationSystem` | `class` | 8 | `YamaEngine/Rendering/VegetationSystem.cs` | 345 |
| `VegetationDistributionGenerator` | `class` | 11 | `YamaEngine/Rendering/VegetationSystem.cs` | 417 |
| `VegetationLODManager` | `class` | 12 | `YamaEngine/Rendering/VegetationSystem.cs` | 576 |
| `VegetationImposterGenerator` | `class` | 11 | `YamaEngine/Rendering/VegetationSystem.cs` | 775 |
| `MicroClusterVegetationBridge` | `class` | 9 | `YamaEngine/Rendering/VegetationSystem.cs` | 927 |
| `VegetationSystem` | `class` | 19 | `YamaEngine/Rendering/VegetationSystem.cs` | 992 |
| `struct` | `record` | 0 | `YamaEngine/Rendering/VirtualGeometry.cs` | 6 |
| `VirtualGeometryAsset` | `class` | 2 | `YamaEngine/Rendering/VirtualGeometry.cs` | 8 |
| `VirtualGeometryCluster` | `class` | 9 | `YamaEngine/Rendering/VirtualGeometry.cs` | 14 |
| `VirtualGeometryBuilder` | `class` | 1 | `YamaEngine/Rendering/VirtualGeometry.cs` | 27 |
| `VirtualGeometrySelection` | `class` | 3 | `YamaEngine/Rendering/VirtualGeometry.cs` | 125 |
| `VirtualGeometryLodSelector` | `class` | 1 | `YamaEngine/Rendering/VirtualGeometry.cs` | 132 |
| `VirtualGeometryDrawList` | `class` | 4 | `YamaEngine/Rendering/VirtualGeometry.cs` | 170 |
| `VirtualGeometryDrawListBuilder` | `class` | 1 | `YamaEngine/Rendering/VirtualGeometry.cs` | 178 |
| `VisibilityInstanceData` | `struct` | 10 | `YamaEngine/Rendering/VisibilityBufferRenderer.cs` | 55 |
| `VisibilityVertex` | `struct` | 6 | `YamaEngine/Rendering/VisibilityBufferRenderer.cs` | 90 |
| `VisibilityBufferConfig` | `class` | 16 | `YamaEngine/Rendering/VisibilityBufferRenderer.cs` | 101 |
| `VisibilityDebugMode` | `enum` | 0 | `YamaEngine/Rendering/VisibilityBufferRenderer.cs` | 177 |
| `SoftwareRasterizer` | `class` | 35 | `YamaEngine/Rendering/VisibilityBufferRenderer.cs` | 197 |
| `VisibilityBufferRenderer` | `class` | 20 | `YamaEngine/Rendering/VisibilityBufferRenderer.cs` | 937 |
| `VisibilityRenderCB` | `struct` | 10 | `YamaEngine/Rendering/VisibilityBufferRenderer.cs` | 1397 |
| `VisibilityBufferStats` | `struct` | 9 | `YamaEngine/Rendering/VisibilityBufferRenderer.cs` | 1416 |
| `VisibilityAttributeReconstructor` | `class` | 3 | `YamaEngine/Rendering/VisibilityBufferRenderer.cs` | 1443 |
| `MeshletGenerator` | `class` | 2 | `YamaEngine/Rendering/VisibilityBufferRenderer.cs` | 1526 |
| `Meshlet` | `struct` | 8 | `YamaEngine/Rendering/VisibilityBufferRenderer.cs` | 1536 |
| `CloudPreset` | `enum` | 0 | `YamaEngine/Rendering/VolumetricCloudRenderer.cs` | 28 |
| `VolumetricCloudConfig` | `class` | 36 | `YamaEngine/Rendering/VolumetricCloudRenderer.cs` | 45 |
| `CloudCB` | `struct` | 39 | `YamaEngine/Rendering/VolumetricCloudRenderer.cs` | 130 |
| `CloudDensitySampler` | `class` | 2 | `YamaEngine/Rendering/VolumetricCloudRenderer.cs` | 178 |
| `CloudLUTGenerator` | `class` | 1 | `YamaEngine/Rendering/VolumetricCloudRenderer.cs` | 264 |
| `CloudLayerConfig` | `struct` | 10 | `YamaEngine/Rendering/VolumetricClouds.cs` | 3 |
| `TextureShape` | `enum` | 0 | `YamaEngine/Rendering/VolumetricClouds.cs` | 17 |
| `CloudSimulation` | `class` | 4 | `YamaEngine/Rendering/VolumetricClouds.cs` | 19 |
| `VolumetricFogMode` | `enum` | 0 | `YamaEngine/Rendering/VolumetricFogRenderer.cs` | 25 |
| `FogScatteringModel` | `enum` | 0 | `YamaEngine/Rendering/VolumetricFogRenderer.cs` | 36 |
| `VolumetricFogConfig` | `class` | 36 | `YamaEngine/Rendering/VolumetricFogRenderer.cs` | 53 |
| `FogVolume` | `class` | 8 | `YamaEngine/Rendering/VolumetricFogRenderer.cs` | 137 |
| `ScatteringFunctions` | `class` | 6 | `YamaEngine/Rendering/VolumetricFogRenderer.cs` | 183 |
| `VolumetricFogCB` | `struct` | 30 | `YamaEngine/Rendering/VolumetricFogRenderer.cs` | 252 |
| `FroxelGrid` | `class` | 11 | `YamaEngine/Rendering/VolumetricFogRenderer.cs` | 294 |
| `FroxelToWorldParams` | `struct` | 6 | `YamaEngine/Rendering/VolumetricFogRenderer.cs` | 385 |
| `EpipolarFogSampler` | `class` | 4 | `YamaEngine/Rendering/VolumetricFogRenderer.cs` | 426 |
| `FogVolumeShape` | `enum` | 0 | `YamaEngine/Rendering/VolumetricFogSystem.cs` | 47 |
| `FogDensityFalloff` | `enum` | 0 | `YamaEngine/Rendering/VolumetricFogSystem.cs` | 58 |
| `FogBlendMode` | `enum` | 0 | `YamaEngine/Rendering/VolumetricFogSystem.cs` | 69 |
| `VolumetricFogComponent` | `struct` | 9 | `YamaEngine/Rendering/VolumetricFogSystem.cs` | 88 |
| `FogMaterial` | `class` | 8 | `YamaEngine/Rendering/VolumetricFogSystem.cs` | 119 |
| `LocalFogVolume` | `class` | 7 | `YamaEngine/Rendering/VolumetricFogSystem.cs` | 170 |
| `ExponentialHeightFog` | `class` | 10 | `YamaEngine/Rendering/VolumetricFogSystem.cs` | 227 |
| `FroxelCB` | `struct` | 14 | `YamaEngine/Rendering/VolumetricFogSystem.cs` | 268 |
| `FogLightCB` | `struct` | 10 | `YamaEngine/Rendering/VolumetricFogSystem.cs` | 301 |
| `VolumetricFogRenderCB` | `struct` | 11 | `YamaEngine/Rendering/VolumetricFogSystem.cs` | 327 |
| `VolumetricFogRenderer` | `class` | 34 | `YamaEngine/Rendering/VolumetricFogSystem.cs` | 363 |
| `VolumetricFogSystem` | `class` | 20 | `YamaEngine/Rendering/VolumetricFogSystem.cs` | 827 |
| `VulkanRenderDevice` | `class` | 16 | `YamaEngine/Rendering/VulkanRenderDevice.cs` | 40 |
| `EfficientWaterRenderer` | `class` | 8 | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 13 |
| `WaterGeometry` | `class` | 11 | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 422 |
| `WaterRenderContext` | `class` | 6 | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 448 |
| `WaterRenderData` | `class` | 7 | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 463 |
| `WaterVertex` | `struct` | 5 | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 495 |
| `WaterRenderSettings` | `class` | 7 | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 507 |
| `ShallowWaterSolver` | `class` | 15 | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 11 |
| `WaterPhysicsSettings` | `class` | 6 | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 344 |
| `WaterPhysicsConstants` | `class` | 19 | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 368 |
| `RealWaterEffectTests` | `class` | 8 | `YamaEngine/Rendering/Water/Real/Tests.cs` | 9 |
| `WaterTextureGenerator` | `class` | 5 | `YamaEngine/Rendering/Water/Real/WaterTextureGenerator.cs` | 11 |
| `WaterInteractionType` | `enum` | 0 | `YamaEngine/Rendering/WaterInteractionSystem.cs` | 48 |
| `WaterBodyType` | `enum` | 0 | `YamaEngine/Rendering/WaterInteractionSystem.cs` | 65 |
| `SplashShape` | `enum` | 0 | `YamaEngine/Rendering/WaterInteractionSystem.cs` | 76 |
| `WaterInteractionComponent` | `struct` | 10 | `YamaEngine/Rendering/WaterInteractionSystem.cs` | 93 |
| `RippleSimCB` | `struct` | 10 | `YamaEngine/Rendering/WaterInteractionSystem.cs` | 123 |
| `RippleImpulse` | `struct` | 3 | `YamaEngine/Rendering/WaterInteractionSystem.cs` | 148 |
| `FoamSimCB` | `struct` | 10 | `YamaEngine/Rendering/WaterInteractionSystem.cs` | 160 |
| `WetnessCB` | `struct` | 8 | `YamaEngine/Rendering/WaterInteractionSystem.cs` | 186 |
| `RippleSimulation` | `class` | 15 | `YamaEngine/Rendering/WaterInteractionSystem.cs` | 215 |
| `SplashParticleGenerator` | `class` | 11 | `YamaEngine/Rendering/WaterInteractionSystem.cs` | 444 |
| `FoamSimulation` | `class` | 13 | `YamaEngine/Rendering/WaterInteractionSystem.cs` | 592 |
| `WetnessMap` | `class` | 11 | `YamaEngine/Rendering/WaterInteractionSystem.cs` | 724 |
| `WaterBodyInteraction` | `class` | 11 | `YamaEngine/Rendering/WaterInteractionSystem.cs` | 829 |
| `WaterInteractionSystem` | `class` | 23 | `YamaEngine/Rendering/WaterInteractionSystem.cs` | 902 |
| `WaterConstants` | `class` | 8 | `YamaEngine/Rendering/WaterRenderer.cs` | 31 |
| `WaterMeshType` | `enum` | 0 | `YamaEngine/Rendering/WaterRenderer.cs` | 59 |
| `FoamMethod` | `enum` | 0 | `YamaEngine/Rendering/WaterRenderer.cs` | 70 |
| `FFTUpdateMode` | `enum` | 0 | `YamaEngine/Rendering/WaterRenderer.cs` | 83 |
| `FFTSimCB` | `struct` | 14 | `YamaEngine/Rendering/WaterRenderer.cs` | 97 |
| `WaterRenderCB` | `struct` | 26 | `YamaEngine/Rendering/WaterRenderer.cs` | 129 |
| `FFTButterflyCB` | `struct` | 4 | `YamaEngine/Rendering/WaterRenderer.cs` | 187 |
| `UnderwaterCB` | `struct` | 14 | `YamaEngine/Rendering/WaterRenderer.cs` | 201 |
| `BuoyancySample` | `struct` | 4 | `YamaEngine/Rendering/WaterRenderer.cs` | 235 |
| `BuoyancyCB` | `struct` | 10 | `YamaEngine/Rendering/WaterRenderer.cs` | 249 |
| `FFTWaveSimulator` | `class` | 23 | `YamaEngine/Rendering/WaterRenderer.cs` | 281 |
| `WaterMeshGenerator` | `class` | 7 | `YamaEngine/Rendering/WaterRenderer.cs` | 552 |
| `WaterMaterial` | `class` | 22 | `YamaEngine/Rendering/WaterRenderer.cs` | 632 |
| `WaterFoamRenderer` | `class` | 10 | `YamaEngine/Rendering/WaterRenderer.cs` | 711 |
| `WaterFlowField` | `class` | 7 | `YamaEngine/Rendering/WaterRenderer.cs` | 809 |
| `BuoyancyCalculator` | `class` | 6 | `YamaEngine/Rendering/WaterRenderer.cs` | 863 |
| `WaterSSR` | `class` | 8 | `YamaEngine/Rendering/WaterRenderer.cs` | 967 |
| `WaterVolumetricScattering` | `class` | 11 | `YamaEngine/Rendering/WaterRenderer.cs` | 1055 |
| `UnderwaterPostProcess` | `class` | 6 | `YamaEngine/Rendering/WaterRenderer.cs` | 1151 |
| `WaterRenderer` | `class` | 30 | `YamaEngine/Rendering/WaterRenderer.cs` | 1226 |
| `WaterQuality` | `enum` | 0 | `YamaEngine/Rendering/WaterRendering.cs` | 4 |
| `WaterRenderMode` | `enum` | 0 | `YamaEngine/Rendering/WaterRendering.cs` | 5 |
| `ShoreBlendMode` | `enum` | 0 | `YamaEngine/Rendering/WaterRendering.cs` | 6 |
| `WaterConfig` | `struct` | 13 | `YamaEngine/Rendering/WaterRendering.cs` | 8 |
| `GerstnerWave` | `struct` | 4 | `YamaEngine/Rendering/WaterRendering.cs` | 25 |
| `WaterWaveSimulation` | `class` | 5 | `YamaEngine/Rendering/WaterRendering.cs` | 50 |
| `WaterBody` | `class` | 10 | `YamaEngine/Rendering/WaterRendering.cs` | 100 |
| `WaterManager` | `class` | 9 | `YamaEngine/Rendering/WaterRendering.cs` | 149 |
| `WaterInteraction` | `class` | 0 | `YamaEngine/Rendering/WaterRendering.cs` | 196 |
| `FloatData` | `struct` | 6 | `YamaEngine/Rendering/WaterRendering.cs` | 198 |
| `ShorelineGenerator` | `class` | 0 | `YamaEngine/Rendering/WaterRendering.cs` | 237 |
| `ShorePoint` | `struct` | 4 | `YamaEngine/Rendering/WaterRendering.cs` | 239 |
| `RenderPass` | `enum` | 0 | `YamaEngine/Rendering/WorldIntegrationHelper.cs` | 21 |
| `RenderPassFlags` | `enum` | 0 | `YamaEngine/Rendering/WorldIntegrationHelper.cs` | 69 |
| `WorldIntegrationHelper` | `class` | 8 | `YamaEngine/Rendering/WorldIntegrationHelper.cs` | 87 |
| `EngineSubsystemRegistry` | `class` | 18 | `YamaEngine/Rendering/WorldIntegrationHelper.cs` | 526 |
| `RenderPassClearFlags` | `enum` | 0 | `YamaEngine/Rendering/WorldRenderPipeline.cs` | 41 |
| `RenderPassConfig` | `class` | 12 | `YamaEngine/Rendering/WorldRenderPipeline.cs` | 62 |
| `RenderPassStats` | `struct` | 11 | `YamaEngine/Rendering/WorldRenderPipeline.cs` | 200 |
| `RenderTargetDesc` | `struct` | 9 | `YamaEngine/Rendering/WorldRenderPipeline.cs` | 258 |
| `WorldRenderContext` | `class` | 17 | `YamaEngine/Rendering/WorldRenderPipeline.cs` | 286 |
| `RenderPassRecord` | `struct` | 6 | `YamaEngine/Rendering/WorldRenderPipeline.cs` | 338 |
| `WorldRenderPipeline` | `class` | 44 | `YamaEngine/Rendering/WorldRenderPipeline.cs` | 357 |
| `WorldRenderer` | `class` | 22 | `YamaEngine/Rendering/WorldRenderer.cs` | 13 |
| `WorldChunk` | `class` | 8 | `YamaEngine/Rendering/WorldRenderer.cs` | 166 |
| `Vector2Int` | `struct` | 5 | `YamaEngine/Rendering/WorldRenderer.cs` | 187 |
| `WorldShaders` | `class` | 1 | `YamaEngine/Rendering/WorldShaders.cs` | 25 |
| `GeometryBufferOutput` | `struct` | 0 | `YamaEngine/Rendering/WorldShaders.cs` | 65 |
| `VertexInput` | `struct` | 0 | `YamaEngine/Rendering/WorldShaders.cs` | 74 |
| `VSOutputDepth` | `struct` | 0 | `YamaEngine/Rendering/WorldShaders.cs` | 83 |
| `VSOutputGeometryBuffer` | `struct` | 0 | `YamaEngine/Rendering/WorldShaders.cs` | 89 |
| `VSOutputFullscreen` | `struct` | 11 | `YamaEngine/Rendering/WorldShaders.cs` | 100 |
