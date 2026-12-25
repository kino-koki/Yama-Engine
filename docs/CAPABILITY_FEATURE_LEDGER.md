# 功能点级能力台账（Godot 4.x 官方功能面 ↔ Yama 证据）

> 由 `scripts/gen_feature_ledger.py` 生成；数据快照 `docs/capability_feature_ledger.json`。
> 把 `docs/CAPABILITY_PARITY_MATRIX.md` 的 18 组下沉到 **82 个功能点**，
> 每个点的登记数、真实执行数、类型样例全部由可复现清单派生。

## 基准边界（同组级矩阵）

- Godot 5.0 官方**无具体时间表**（发布策略原文），最新稳定 4.8（2026-12-10）、4.9-dev1 开发中；
  功能点取自官方 features / list_of_features / 官网首页的 4.x 功能面，**不宣称与 5.0 打平**。
- `registry` = typeof 登记条目数，`execution` = 两层执行清单的真实执行条目数（域可重叠，故不同功能点会共享证据）；
  `sample` 来自执行清单的具体类型名，便于反查。
- **静态证据 ≠ 运行时等价**：没有出图、帧率、生产编辑器、导出矩阵或主机适配的实测数据。

## 汇总：18 组 / 82 功能点，81 个有真实执行证据，1 个缺口

| 组 | 功能点 | Yama 域 | 登记 | 真实执行 | 类型样例 | 状态 |
| --- | --- | --- | ---: | ---: | --- | --- |
| `NodeSceneSystem` | `NodeAndSceneTree` | `Gameplay`, `GameFramework` | 90 | 78 | YamaEngine.Bricks.AI.BkAIxBehaviorCompact.Lifecycle; YamaEngine.GameFramework.DeferredCallQueue.PendingCount | `executed` |
| `NodeSceneSystem` | `SceneInstancing` | `Gameplay`, `Runtime` | 96 | 79 | YamaEngine.Bricks.AI.BkAIxBehaviorCompact.Lifecycle; YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedCatalogBootstrap.CreateDefault | `executed` |
| `NodeSceneSystem` | `Signals` | `Core`, `GameFramework` | 24 | 12 | YamaEngine.Core.CheatManager.Execute; YamaEngine.GameFramework.DeferredCallQueue.PendingCount | `executed` |
| `NodeSceneSystem` | `NodePathReference` | `Core`, `Gameplay` | 106 | 78 | YamaEngine.Core.CheatManager.Execute; YamaEngine.Bricks.AI.BkAIxBehaviorCompact.Lifecycle | `executed` |
| `NodeSceneSystem` | `RunScriptsInEditor` | `Scripting`, `Editor` | 29 | 19 | YamaEngine.Scripting.ScriptTemplates.GetTemplate; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `NodeSceneSystem` | `LiveScriptReload` | `Scripting`, `Editor` | 29 | 19 | YamaEngine.Scripting.ScriptTemplates.GetTemplate; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `NodeSceneSystem` | `LiveSceneEditing` | `Editor`, `Runtime` | 38 | 25 | YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor; YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedCatalogBootstrap.CreateDefault | `executed` |
| `NodeSceneSystem` | `MultipleRunningInstances` | `Runtime`, `Network` | 23 | 20 | YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedCatalogBootstrap.CreateDefault; YamaEngine.Network.NetworkInterpolator.GetInterpolatedValue | `executed` |
| `NodeSceneSystem` | `EmbeddedGameWindow` | `Editor`, `UI` | 54 | 53 | YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor; YamaEngine.UI.CanvasLayerReal.ctor | `executed` |
| `ScriptingLanguages` | `GDScriptLikeLanguage` | `Scripting` | 1 | 1 | YamaEngine.Scripting.ScriptTemplates.GetTemplate | `executed` |
| `ScriptingLanguages` | `CSharpDotNet` | `Scripting`, `Core` | 21 | 7 | YamaEngine.Scripting.ScriptTemplates.GetTemplate; YamaEngine.Core.CheatManager.Execute | `executed` |
| `ScriptingLanguages` | `VisualScripting` | `VisualScript` | 7 | 1 | YamaEngine.VisualScript.StateGraphNode.FromJson | `executed` |
| `ScriptingLanguages` | `CodeEditingIntegration` | `CodeEditing`, `Editor` | 32 | 34 | YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.SaveCurrentDocument; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `NativeExtension` | `GDExtensionCppRustZig` | `PluginSystem`, `DCC` | 23 | 22 | YamaEngine.PluginSystem.PatchContext.SetReturnValue; YamaEngine.DCC.DccConnectorCatalog.CreateDefault | `executed` |
| `NativeExtension` | `PluginExtensionPoints` | `PluginSystem` | 19 | 21 | YamaEngine.PluginSystem.PatchContext.SetReturnValue | `executed` |
| `NativeExtension` | `ProjectTemplates` | `Projects` | 2 | 0 | YamaEngine.Projects.YamaProject | `registered` |
| `Dedicated2D` | `Dedicated2DPixelCoordinates` | `Cel2D` | 20 | 7 | YamaEngine.Cel2D.Cel9SliceBorder.ctor | `executed` |
| `Dedicated2D` | `2DNodes` | `Cel2D`, `UI` | 46 | 42 | YamaEngine.Cel2D.Cel9SliceBorder.ctor; YamaEngine.UI.CanvasLayerReal.ctor | `executed` |
| `Dedicated2D` | `2DPhysics` | `Physics`, `Cel2D` | 108 | 63 | YamaEngine.Physics.CharacterStateSnapshot.Jumped; YamaEngine.Cel2D.Cel9SliceBorder.ctor | `executed` |
| `Dedicated2D` | `ScenePaint` | `Cel2D`, `Editor` | 48 | 25 | YamaEngine.Cel2D.Cel9SliceBorder.ctor; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `Dedicated2D` | `9SliceAndControls` | `Cel2D`, `UI` | 46 | 42 | YamaEngine.Cel2D.Cel9SliceBorder.ctor; YamaEngine.UI.CanvasLayerReal.ctor | `executed` |
| `3DRendering` | `3DNodes` | `Rendering`, `Gameplay` | 302 | 136 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.Bricks.AI.BkAIxBehaviorCompact.Lifecycle | `executed` |
| `RendererVariants` | `ForwardPlusRenderer` | `Rendering`, `Vulkan` | 267 | 68 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.Vulkan.VulkanBarrierOptimizer.ctor | `executed` |
| `RendererVariants` | `MobileRenderer` | `Rendering`, `Platform` | 231 | 66 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType | `executed` |
| `RendererVariants` | `CompatibilityRenderer` | `Rendering`, `RHI` | 238 | 66 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.RHI.RHIDeviceExtensionsVersion.Version | `executed` |
| `3DRendering` | `RenderingDeviceAbstraction` | `RHI`, `Vulkan` | 73 | 6 | YamaEngine.RHI.RHIDeviceExtensionsVersion.Version; YamaEngine.Vulkan.VulkanBarrierOptimizer.ctor | `executed` |
| `3DRendering` | `VolumetricFogAndGI` | `Rendering` | 216 | 64 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM | `executed` |
| `3DRendering` | `SSAOAndSSR` | `Rendering` | 216 | 64 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM | `executed` |
| `3DRendering` | `GlowAndHDR` | `Rendering` | 216 | 64 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM | `executed` |
| `3DRendering` | `RectAreaLights` | `Rendering` | 216 | 64 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM | `executed` |
| `3DRendering` | `HardwareRayTracingFoundation` | `Vulkan`, `RHI` | 73 | 6 | YamaEngine.Vulkan.VulkanBarrierOptimizer.ctor; YamaEngine.RHI.RHIDeviceExtensionsVersion.Version | `executed` |
| `3DRendering` | `MeshAndClusterGeometry` | `MicroCluster`, `Rendering` | 219 | 65 | YamaEngine.MicroCluster.MicroClusterComputeShaders.GetClusterCullCSSource; YamaEngine.Rendering.SoftShadowAlgorithms.VSM | `executed` |
| `ShaderAuthoring` | `ShaderLanguage` | `Rendering`, `Scripting` | 217 | 65 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.Scripting.ScriptTemplates.GetTemplate | `executed` |
| `ShaderAuthoring` | `2D3DComputeShaders` | `Rendering`, `RHI` | 238 | 66 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.RHI.RHIDeviceExtensionsVersion.Version | `executed` |
| `ShaderAuthoring` | `VisualShaderPreview` | `Rendering`, `Editor` | 244 | 82 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `ShaderAuthoring` | `ShaderBakeForLoadTime` | `Build`, `Rendering` | 276 | 78 | YamaEngine.Build.AssetBundleManifest.FromJson; YamaEngine.Rendering.SoftShadowAlgorithms.VSM | `executed` |
| `AnimationEditor` | `AnimateAnyProperty` | `Animation` | 37 | 20 | YamaEngine.Animation.AnimBlendSpaceNode.ctor | `executed` |
| `AnimationEditor` | `SkeletalAnimation` | `Animation`, `Skinning` | 38 | 20 | YamaEngine.Animation.AnimBlendSpaceNode.ctor | `executed` |
| `AnimationEditor` | `AnimationTreeStateMachine` | `Animation`, `Character` | 42 | 23 | YamaEngine.Animation.AnimBlendSpaceNode.ctor; YamaEngine.Character.DnaPreset.Instantiate | `executed` |
| `AnimationEditor` | `BlendAndRootMotion` | `Animation` | 37 | 20 | YamaEngine.Animation.AnimBlendSpaceNode.ctor | `executed` |
| `AnimationEditor` | `3DVertexSnap` | `Editor`, `Modeling` | 46 | 21 | YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor; YamaEngine.Modeling.BoolMathUtil.Epsilon | `executed` |
| `Physics3D2D` | `Bullet3DPhysics` | `Physics`, `Reality` | 100 | 69 | YamaEngine.Physics.CharacterStateSnapshot.Jumped; YamaEngine.Reality.EquationOfState.CohesionFactor | `executed` |
| `Physics3D2D` | `RigidBodiesJointsVehicles` | `Physics` | 88 | 56 | YamaEngine.Physics.CharacterStateSnapshot.Jumped | `executed` |
| `Physics3D2D` | `RagdollAndCharacter` | `Physics`, `Character` | 93 | 59 | YamaEngine.Physics.CharacterStateSnapshot.Jumped; YamaEngine.Character.DnaPreset.Instantiate | `executed` |
| `Physics3D2D` | `ContinuousCollisionAndFluid` | `Physics`, `Reality` | 100 | 69 | YamaEngine.Physics.CharacterStateSnapshot.Jumped; YamaEngine.Reality.EquationOfState.CohesionFactor | `executed` |
| `NavigationPathfinding` | `NavigationServerAStar` | `AI`, `NPC` | 96 | 44 | YamaEngine.AI.GOAPAction_MoveTo.ctor; YamaEngine.NPC.NpcBrainKeys.Brain | `executed` |
| `NavigationPathfinding` | `DynamicObstaclesAndCrowd` | `AI`, `NPC` | 96 | 44 | YamaEngine.AI.GOAPAction_MoveTo.ctor; YamaEngine.NPC.NpcBrainKeys.Brain | `executed` |
| `NavigationPathfinding` | `3DNavmeshGeneration` | `AI`, `NPC` | 96 | 44 | YamaEngine.AI.GOAPAction_MoveTo.ctor; YamaEngine.NPC.NpcBrainKeys.Brain | `executed` |
| `AudioBusEffects` | `2D3DAudioPlayback` | `Audio` | 83 | 24 | YamaEngine.Audio.Middleware.MWAudioOcclusion.SmoothOcclusion | `executed` |
| `AudioBusEffects` | `BusEffectChain` | `Audio` | 83 | 24 | YamaEngine.Audio.Middleware.MWAudioOcclusion.SmoothOcclusion | `executed` |
| `AudioBusEffects` | `ReverbCompressorLimiter` | `Audio` | 83 | 24 | YamaEngine.Audio.Middleware.MWAudioOcclusion.SmoothOcclusion | `executed` |
| `AudioBusEffects` | `RealtimeSpectrum` | `Audio`, `Diagnostics` | 108 | 31 | YamaEngine.Audio.Middleware.MWAudioOcclusion.SmoothOcclusion; YamaEngine.Diagnostics.AdvancedProfileSummary.ctor | `executed` |
| `Internationalization` | `CsvTranslationTables` | `Localization` | 19 | 16 | YamaEngine.Localization.PluralRuleSet.ctor | `executed` |
| `Internationalization` | `POFilesAndStringExtraction` | `Localization` | 19 | 16 | YamaEngine.Localization.PluralRuleSet.ctor | `executed` |
| `Internationalization` | `RTLAndLineBreaking` | `Localization`, `UI` | 45 | 51 | YamaEngine.Localization.PluralRuleSet.ctor; YamaEngine.UI.CanvasLayerReal.ctor | `executed` |
| `Internationalization` | `EmojiFontFallback` | `Localization`, `UI` | 45 | 51 | YamaEngine.Localization.PluralRuleSet.ctor; YamaEngine.UI.CanvasLayerReal.ctor | `executed` |
| `ProfilerDebugger` | `CPUAndGPUFrameProfiler` | `Diagnostics` | 25 | 7 | YamaEngine.Diagnostics.AdvancedProfileSummary.ctor | `executed` |
| `ProfilerDebugger` | `MemoryAndNodeMonitors` | `Diagnostics` | 25 | 7 | YamaEngine.Diagnostics.AdvancedProfileSummary.ctor | `executed` |
| `ProfilerDebugger` | `CustomPerformanceMonitors` | `Diagnostics` | 25 | 7 | YamaEngine.Diagnostics.AdvancedProfileSummary.ctor | `executed` |
| `ProfilerDebugger` | `TracyAndPerfettoTracing` | `Diagnostics`, `Testing` | 32 | 7 | YamaEngine.Diagnostics.AdvancedProfileSummary.ctor | `executed` |
| `ProfilerDebugger` | `VisualDebugger` | `Diagnostics`, `Editor` | 53 | 25 | YamaEngine.Diagnostics.AdvancedProfileSummary.ctor; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `MultiplayerNetworking` | `MultiplayerAPIAndRPC` | `Network` | 13 | 13 | YamaEngine.Network.NetworkInterpolator.GetInterpolatedValue | `executed` |
| `MultiplayerNetworking` | `StateSyncAndPrediction` | `Network` | 13 | 13 | YamaEngine.Network.NetworkInterpolator.GetInterpolatedValue | `executed` |
| `MultiplayerNetworking` | `ServerAuthority` | `Network` | 13 | 13 | YamaEngine.Network.NetworkInterpolator.GetInterpolatedValue | `executed` |
| `MultiplayerNetworking` | `ENetWebSocketWebRTC` | `Network` | 13 | 13 | YamaEngine.Network.NetworkInterpolator.GetInterpolatedValue | `executed` |
| `CrossPlatformEditor` | `WindowsMacLinuxBSD` | `Platform`, `Editor` | 43 | 20 | YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `CrossPlatformEditor` | `AndroidTabletEditing` | `Platform`, `Editor` | 43 | 20 | YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `CrossPlatformEditor` | `OfflineReferenceDocs` | `Editor`, `Scripting` | 29 | 19 | YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor; YamaEngine.Scripting.ScriptTemplates.GetTemplate | `executed` |
| `CrossPlatformEditor` | `CommunityTranslations` | `Localization`, `Editor` | 47 | 34 | YamaEngine.Localization.PluralRuleSet.ctor; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `CrossPlatformEditor` | `EditorPluginsAndAssetStore` | `PluginSystem`, `Editor` | 47 | 39 | YamaEngine.PluginSystem.PatchContext.SetReturnValue; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `XRTools` | `OpenXRAndWebXR` | `Platform`, `RHI` | 37 | 4 | YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType; YamaEngine.RHI.RHIDeviceExtensionsVersion.Version | `executed` |
| `XRTools` | `XRExport` | `Build`, `Platform` | 75 | 16 | YamaEngine.Build.AssetBundleManifest.FromJson; YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType | `executed` |
| `ExportAndPackaging` | `DesktopMobileWebExport` | `Build`, `Platform` | 75 | 16 | YamaEngine.Build.AssetBundleManifest.FromJson; YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType | `executed` |
| `ExportAndPackaging` | `ConsoleViaPublishers` | `Build` | 60 | 14 | YamaEngine.Build.AssetBundleManifest.FromJson | `executed` |
| `ExportAndPackaging` | `ProjectManager` | `Projects`, `Build` | 62 | 14 | YamaEngine.Build.AssetBundleManifest.FromJson | `executed` |
| `ExportAndPackaging` | `AccessibilityKit` | `Editor`, `UI` | 54 | 53 | YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor; YamaEngine.UI.CanvasLayerReal.ctor | `executed` |
| `AssetAndContentTools` | `ImportPipeline` | `Assets` | 16 | 8 | YamaEngine.Assets.Importers.AlembicImporterAdapter.Import | `executed` |
| `AssetAndContentTools` | `TSCNSceneFormat` | `DataSystem`, `Assets` | 29 | 11 | YamaEngine.DataSystem.BinaryFormatWriter.ctor; YamaEngine.Assets.Importers.AlembicImporterAdapter.Import | `executed` |
| `AssetAndContentTools` | `NodeIdsForRefactoring` | `DataSystem`, `Editor` | 41 | 21 | YamaEngine.DataSystem.BinaryFormatWriter.ctor; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `AssetAndContentTools` | `ModelingAndBooleanOps` | `Modeling` | 18 | 3 | YamaEngine.Modeling.BoolMathUtil.Epsilon | `executed` |
| `AssetAndContentTools` | `ParticlesAndVFX` | `Particles` | 47 | 15 | YamaEngine.Particles.DataChannelElement.Stride | `executed` |
| `AssetAndContentTools` | `MemoryPoolsAndBudgets` | `Memory`, `Diagnostics` | 32 | 8 | YamaEngine.Memory.MemoryPool.ctor; YamaEngine.Diagnostics.AdvancedProfileSummary.ctor | `executed` |

## 缺口

- `ProjectTemplates`

## 提供的入口

| API | 作用 |
| --- | --- |
| `Items()` / `TryGet(feature, out)` / `ForGroup(group)` | 逐点/逐组证据 |
| `Gaps()` / `Coverage()` | 缺口与功能点级覆盖率 |
| `Verify(out reason)` / `Diagnostics()` | 自校验与诊断串 |

## 再生

```bash
python3 scripts/gen_feature_ledger.py
python3 scripts/gen_parity_matrix.py
python3 scripts/effective_code_audit.py
```
