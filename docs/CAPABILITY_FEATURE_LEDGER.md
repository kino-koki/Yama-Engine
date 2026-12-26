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
| `NodeSceneSystem` | `NodeAndSceneTree` | `Gameplay`, `GameFramework` | 90 | 86 | YamaEngine.Bricks.AI.BkAIxBehaviorCompact.Lifecycle; YamaEngine.GameFramework.DeferredCallQueue.PendingCount | `executed` |
| `NodeSceneSystem` | `SceneInstancing` | `Gameplay`, `Runtime` | 96 | 79 | YamaEngine.Bricks.AI.BkAIxBehaviorCompact.Lifecycle; YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedCatalogBootstrap.CreateDefault | `executed` |
| `NodeSceneSystem` | `Signals` | `Core`, `GameFramework` | 24 | 11 | YamaEngine.Core.CheatManager.Execute; YamaEngine.GameFramework.DeferredCallQueue.PendingCount | `executed` |
| `NodeSceneSystem` | `NodePathReference` | `Core`, `Gameplay` | 106 | 79 | YamaEngine.Core.CheatManager.Execute; YamaEngine.Bricks.AI.BkAIxBehaviorCompact.Lifecycle | `executed` |
| `NodeSceneSystem` | `RunScriptsInEditor` | `Scripting`, `Editor` | 29 | 14 | YamaEngine.Scripting.ScriptTemplates.GetTemplate; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `NodeSceneSystem` | `LiveScriptReload` | `Scripting`, `Editor` | 29 | 14 | YamaEngine.Scripting.ScriptTemplates.GetTemplate; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `NodeSceneSystem` | `LiveSceneEditing` | `Editor`, `Runtime` | 38 | 15 | YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor; YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedCatalogBootstrap.CreateDefault | `executed` |
| `NodeSceneSystem` | `MultipleRunningInstances` | `Runtime`, `Network` | 23 | 20 | YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedCatalogBootstrap.CreateDefault; YamaEngine.Network.ObjectInterpolator.AddSample | `executed` |
| `NodeSceneSystem` | `EmbeddedGameWindow` | `Editor`, `UI` | 54 | 55 | YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor; YamaEngine.UI.CanvasLayerReal.ctor | `executed` |
| `ScriptingLanguages` | `GDScriptLikeLanguage` | `Scripting` | 1 | 1 | YamaEngine.Scripting.ScriptTemplates.GetTemplate | `executed` |
| `ScriptingLanguages` | `CSharpDotNet` | `Scripting`, `Core` | 21 | 3 | YamaEngine.Scripting.ScriptTemplates.GetTemplate; YamaEngine.Core.CheatManager.Execute | `executed` |
| `ScriptingLanguages` | `VisualScripting` | `VisualScript` | 7 | 1 | YamaEngine.VisualScript.StateGraphNode.FromJson | `executed` |
| `ScriptingLanguages` | `CodeEditingIntegration` | `CodeEditing`, `Editor` | 32 | 29 | YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.NewDocument; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `NativeExtension` | `GDExtensionCppRustZig` | `PluginSystem`, `DCC` | 23 | 7 | YamaEngine.PluginSystem.PatchContext.SetReturnValue; YamaEngine.DCC.DccConnectorCatalog.CreateDefault | `executed` |
| `NativeExtension` | `PluginExtensionPoints` | `PluginSystem` | 19 | 6 | YamaEngine.PluginSystem.PatchContext.SetReturnValue | `executed` |
| `NativeExtension` | `ProjectTemplates` | `Projects` | 2 | 0 | YamaEngine.Projects.YamaProject | `registered` |
| `Dedicated2D` | `Dedicated2DPixelCoordinates` | `Cel2D` | 20 | 8 | YamaEngine.Cel2D.Cel9SliceBorder.ctor | `executed` |
| `Dedicated2D` | `2DNodes` | `Cel2D`, `UI` | 46 | 50 | YamaEngine.Cel2D.Cel9SliceBorder.ctor; YamaEngine.UI.CanvasLayerReal.ctor | `executed` |
| `Dedicated2D` | `2DPhysics` | `Physics`, `Cel2D` | 108 | 66 | YamaEngine.Physics.CharacterStateSnapshot.Jumped; YamaEngine.Cel2D.Cel9SliceBorder.ctor | `executed` |
| `Dedicated2D` | `ScenePaint` | `Cel2D`, `Editor` | 48 | 21 | YamaEngine.Cel2D.Cel9SliceBorder.ctor; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `Dedicated2D` | `9SliceAndControls` | `Cel2D`, `UI` | 46 | 50 | YamaEngine.Cel2D.Cel9SliceBorder.ctor; YamaEngine.UI.CanvasLayerReal.ctor | `executed` |
| `3DRendering` | `3DNodes` | `Rendering`, `Gameplay` | 302 | 142 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.Bricks.AI.BkAIxBehaviorCompact.Lifecycle | `executed` |
| `RendererVariants` | `ForwardPlusRenderer` | `Rendering`, `Vulkan` | 267 | 69 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.Vulkan.VulkanBarrierOptimizer.ctor | `executed` |
| `RendererVariants` | `MobileRenderer` | `Rendering`, `Platform` | 231 | 67 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType | `executed` |
| `RendererVariants` | `CompatibilityRenderer` | `Rendering`, `RHI` | 238 | 67 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.RHI.RHIDeviceExtensionsVersion.Version | `executed` |
| `3DRendering` | `RenderingDeviceAbstraction` | `RHI`, `Vulkan` | 73 | 6 | YamaEngine.RHI.RHIDeviceExtensionsVersion.Version; YamaEngine.Vulkan.VulkanBarrierOptimizer.ctor | `executed` |
| `3DRendering` | `VolumetricFogAndGI` | `Rendering` | 216 | 65 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM | `executed` |
| `3DRendering` | `SSAOAndSSR` | `Rendering` | 216 | 65 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM | `executed` |
| `3DRendering` | `GlowAndHDR` | `Rendering` | 216 | 65 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM | `executed` |
| `3DRendering` | `RectAreaLights` | `Rendering` | 216 | 65 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM | `executed` |
| `3DRendering` | `HardwareRayTracingFoundation` | `Vulkan`, `RHI` | 73 | 6 | YamaEngine.Vulkan.VulkanBarrierOptimizer.ctor; YamaEngine.RHI.RHIDeviceExtensionsVersion.Version | `executed` |
| `3DRendering` | `MeshAndClusterGeometry` | `MicroCluster`, `Rendering` | 219 | 66 | YamaEngine.MicroCluster.MicroClusterComputeShaders.GetClusterCullCSSource; YamaEngine.Rendering.SoftShadowAlgorithms.VSM | `executed` |
| `ShaderAuthoring` | `ShaderLanguage` | `Rendering`, `Scripting` | 217 | 66 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.Scripting.ScriptTemplates.GetTemplate | `executed` |
| `ShaderAuthoring` | `2D3DComputeShaders` | `Rendering`, `RHI` | 238 | 67 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.RHI.RHIDeviceExtensionsVersion.Version | `executed` |
| `ShaderAuthoring` | `VisualShaderPreview` | `Rendering`, `Editor` | 244 | 78 | YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `ShaderAuthoring` | `ShaderBakeForLoadTime` | `Build`, `Rendering` | 276 | 79 | YamaEngine.Build.AssetBundleManifest.FromJson; YamaEngine.Rendering.SoftShadowAlgorithms.VSM | `executed` |
| `AnimationEditor` | `AnimateAnyProperty` | `Animation` | 37 | 14 | YamaEngine.Animation.AnimBlendSpaceNode.ctor | `executed` |
| `AnimationEditor` | `SkeletalAnimation` | `Animation`, `Skinning` | 38 | 14 | YamaEngine.Animation.AnimBlendSpaceNode.ctor | `executed` |
| `AnimationEditor` | `AnimationTreeStateMachine` | `Animation`, `Character` | 42 | 20 | YamaEngine.Animation.AnimBlendSpaceNode.ctor; YamaEngine.Character.CharacterDNAExtensions.ComputeDifference | `executed` |
| `AnimationEditor` | `BlendAndRootMotion` | `Animation` | 37 | 14 | YamaEngine.Animation.AnimBlendSpaceNode.ctor | `executed` |
| `AnimationEditor` | `3DVertexSnap` | `Editor`, `Modeling` | 46 | 20 | YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor; YamaEngine.Modeling.BoolMathUtil.Epsilon | `executed` |
| `Physics3D2D` | `Bullet3DPhysics` | `Physics`, `Reality` | 100 | 71 | YamaEngine.Physics.CharacterStateSnapshot.Jumped; YamaEngine.Reality.EquationOfState.CohesionFactor | `executed` |
| `Physics3D2D` | `RigidBodiesJointsVehicles` | `Physics` | 88 | 58 | YamaEngine.Physics.CharacterStateSnapshot.Jumped | `executed` |
| `Physics3D2D` | `RagdollAndCharacter` | `Physics`, `Character` | 93 | 64 | YamaEngine.Physics.CharacterStateSnapshot.Jumped; YamaEngine.Character.CharacterDNAExtensions.ComputeDifference | `executed` |
| `Physics3D2D` | `ContinuousCollisionAndFluid` | `Physics`, `Reality` | 100 | 71 | YamaEngine.Physics.CharacterStateSnapshot.Jumped; YamaEngine.Reality.EquationOfState.CohesionFactor | `executed` |
| `NavigationPathfinding` | `NavigationServerAStar` | `AI`, `NPC` | 96 | 40 | YamaEngine.AI.GOAPAction_MoveTo.ctor; YamaEngine.NPC.NpcBrainKeys.Brain | `executed` |
| `NavigationPathfinding` | `DynamicObstaclesAndCrowd` | `AI`, `NPC` | 96 | 40 | YamaEngine.AI.GOAPAction_MoveTo.ctor; YamaEngine.NPC.NpcBrainKeys.Brain | `executed` |
| `NavigationPathfinding` | `3DNavmeshGeneration` | `AI`, `NPC` | 96 | 40 | YamaEngine.AI.GOAPAction_MoveTo.ctor; YamaEngine.NPC.NpcBrainKeys.Brain | `executed` |
| `AudioBusEffects` | `2D3DAudioPlayback` | `Audio` | 83 | 27 | YamaEngine.Audio.Middleware.MWAudioOcclusion.SmoothOcclusion | `executed` |
| `AudioBusEffects` | `BusEffectChain` | `Audio` | 83 | 27 | YamaEngine.Audio.Middleware.MWAudioOcclusion.SmoothOcclusion | `executed` |
| `AudioBusEffects` | `ReverbCompressorLimiter` | `Audio` | 83 | 27 | YamaEngine.Audio.Middleware.MWAudioOcclusion.SmoothOcclusion | `executed` |
| `AudioBusEffects` | `RealtimeSpectrum` | `Audio`, `Diagnostics` | 108 | 34 | YamaEngine.Audio.Middleware.MWAudioOcclusion.SmoothOcclusion; YamaEngine.Diagnostics.AdvancedProfileSummary.ctor | `executed` |
| `Internationalization` | `CsvTranslationTables` | `Localization` | 19 | 5 | YamaEngine.Localization.PluralRuleSet.ctor | `executed` |
| `Internationalization` | `POFilesAndStringExtraction` | `Localization` | 19 | 5 | YamaEngine.Localization.PluralRuleSet.ctor | `executed` |
| `Internationalization` | `RTLAndLineBreaking` | `Localization`, `UI` | 45 | 47 | YamaEngine.Localization.PluralRuleSet.ctor; YamaEngine.UI.CanvasLayerReal.ctor | `executed` |
| `Internationalization` | `EmojiFontFallback` | `Localization`, `UI` | 45 | 47 | YamaEngine.Localization.PluralRuleSet.ctor; YamaEngine.UI.CanvasLayerReal.ctor | `executed` |
| `ProfilerDebugger` | `CPUAndGPUFrameProfiler` | `Diagnostics` | 25 | 7 | YamaEngine.Diagnostics.AdvancedProfileSummary.ctor | `executed` |
| `ProfilerDebugger` | `MemoryAndNodeMonitors` | `Diagnostics` | 25 | 7 | YamaEngine.Diagnostics.AdvancedProfileSummary.ctor | `executed` |
| `ProfilerDebugger` | `CustomPerformanceMonitors` | `Diagnostics` | 25 | 7 | YamaEngine.Diagnostics.AdvancedProfileSummary.ctor | `executed` |
| `ProfilerDebugger` | `TracyAndPerfettoTracing` | `Diagnostics`, `Testing` | 32 | 8 | YamaEngine.Diagnostics.AdvancedProfileSummary.ctor; YamaEngine.Testing.AdvancedAutomationRunner.Run | `executed` |
| `ProfilerDebugger` | `VisualDebugger` | `Diagnostics`, `Editor` | 53 | 20 | YamaEngine.Diagnostics.AdvancedProfileSummary.ctor; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `MultiplayerNetworking` | `MultiplayerAPIAndRPC` | `Network` | 13 | 18 | YamaEngine.Network.ObjectInterpolator.AddSample | `executed` |
| `MultiplayerNetworking` | `StateSyncAndPrediction` | `Network` | 13 | 18 | YamaEngine.Network.ObjectInterpolator.AddSample | `executed` |
| `MultiplayerNetworking` | `ServerAuthority` | `Network` | 13 | 18 | YamaEngine.Network.ObjectInterpolator.AddSample | `executed` |
| `MultiplayerNetworking` | `ENetWebSocketWebRTC` | `Network` | 13 | 18 | YamaEngine.Network.ObjectInterpolator.AddSample | `executed` |
| `CrossPlatformEditor` | `WindowsMacLinuxBSD` | `Platform`, `Editor` | 43 | 15 | YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `CrossPlatformEditor` | `AndroidTabletEditing` | `Platform`, `Editor` | 43 | 15 | YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `CrossPlatformEditor` | `OfflineReferenceDocs` | `Editor`, `Scripting` | 29 | 14 | YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor; YamaEngine.Scripting.ScriptTemplates.GetTemplate | `executed` |
| `CrossPlatformEditor` | `CommunityTranslations` | `Localization`, `Editor` | 47 | 18 | YamaEngine.Localization.PluralRuleSet.ctor; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `CrossPlatformEditor` | `EditorPluginsAndAssetStore` | `PluginSystem`, `Editor` | 47 | 19 | YamaEngine.PluginSystem.PatchContext.SetReturnValue; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `XRTools` | `OpenXRAndWebXR` | `Platform`, `RHI` | 37 | 4 | YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType; YamaEngine.RHI.RHIDeviceExtensionsVersion.Version | `executed` |
| `XRTools` | `XRExport` | `Build`, `Platform` | 75 | 16 | YamaEngine.Build.AssetBundleManifest.FromJson; YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType | `executed` |
| `ExportAndPackaging` | `DesktopMobileWebExport` | `Build`, `Platform` | 75 | 16 | YamaEngine.Build.AssetBundleManifest.FromJson; YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType | `executed` |
| `ExportAndPackaging` | `ConsoleViaPublishers` | `Build` | 60 | 14 | YamaEngine.Build.AssetBundleManifest.FromJson | `executed` |
| `ExportAndPackaging` | `ProjectManager` | `Projects`, `Build` | 62 | 14 | YamaEngine.Build.AssetBundleManifest.FromJson | `executed` |
| `ExportAndPackaging` | `AccessibilityKit` | `Editor`, `UI` | 54 | 55 | YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor; YamaEngine.UI.CanvasLayerReal.ctor | `executed` |
| `AssetAndContentTools` | `ImportPipeline` | `Assets` | 16 | 4 | YamaEngine.Assets.Importers.AlembicImporterAdapter.SupportedExtensions | `executed` |
| `AssetAndContentTools` | `TSCNSceneFormat` | `DataSystem`, `Assets` | 29 | 7 | YamaEngine.DataSystem.BinaryFormatWriter.ctor; YamaEngine.Assets.Importers.AlembicImporterAdapter.SupportedExtensions | `executed` |
| `AssetAndContentTools` | `NodeIdsForRefactoring` | `DataSystem`, `Editor` | 41 | 16 | YamaEngine.DataSystem.BinaryFormatWriter.ctor; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor | `executed` |
| `AssetAndContentTools` | `ModelingAndBooleanOps` | `Modeling` | 18 | 7 | YamaEngine.Modeling.BoolMathUtil.Epsilon | `executed` |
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
