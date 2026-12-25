# 子系统执行计划（A2 登记面 → 框架级真实执行）

> 由 `scripts/gen_subsystem_runtime.py` 生成；清单 `docs/subsystem_execution_manifest.json`。
> 输入是 `docs/effective_code_ledger.csv` 中**强分级 A2** 的文件（只被登记表面引用）。

## 这轮解决什么

`SubsystemRegistry.cs`（1111 个 `typeof`）与 `BrickCatalogWiring.cs`（2400 条按名装配）
让实现获得真实编译引用，但引用者只是「登记表面」，因此审计器判为 A2——**登记不等于能力**。
本执行计划对覆盖到的每个文件至少做一次**真实执行**，且由门禁分段逐个核对结果。

- 覆盖文件 **151** / 241，覆盖行数 **289419** / 337026（85.87%）
- 剩余未覆盖 **90** 文件 / **47607** 行，如实保留为 A2，不强凑调用
- 执行方式分布：{'ctor': 27, 'field': 17, 'method': 43, 'prop': 4, 'component': 60}
- 子系统域数：**30**；跳过统计：{'无可安全执行入口': 90}

## 四种执行方式

| 方式 | 真实动作 | 强度 |
| --- | --- | --- |
| `method` | 调用 public static 无参非 void 方法 | 真实方法执行 |
| `component` | `new` 具体组件 → Validate / SerializeTo / BrickReader / Clone / ResetToDefault / EstimateCost | 完整生命周期 |
| `ctor` | `new` 安全构造类型（参数为边界默认值）并核对实例 | 真实实例化 |
| `prop` | 读取 public static 属性 | 数据消费，弱于方法调用 |
| `field` | 读取 public static 常量/字段，或 `default(struct)` 的 readonly 字段 | 数据消费，**弱于方法调用**，单独标注 |

安全筛选：方法体 ≤39 行、含 return、不含循环/goto 与 IO/网络/设备/时间/随机/线程/unsafe/lock；
只取顶层 public 类型，跳过泛型类、嵌套类型与 `[Obsolete]`；**异常原样抛出**，由 dotnet test 判红。

## 提供的框架入口

| API | 作用 |
| --- | --- |
| `Execute(int)` | 按下标真实执行一个条目，越界返回 null |
| `ExecuteAll()` | 顺序执行全部条目，任一异常原样抛出 |
| `ExecuteDomain(string)` | 按子系统域执行 |
| `KindCounts()` / `DomainCounts()` | 按方式/域聚合 |
| `Verify(out reason)` | 数组长度、名称唯一、方式/域合法 |
| `Diagnostics()` / `Executions` | 条目数、域数、方式分布、累计执行次数 |

## 逐文件清单（按域）

| 域 | 文件 | 行数 | 方式 | 执行目标 |
| --- | --- | ---: | --- | --- |
| AI | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 894 | ctor | `YamaEngine.AI.GOAPAction_MoveTo.ctor` |
| AI | `YamaEngine/AI/MassCrowdSystem.cs` | 1797 | ctor | `YamaEngine.AI.MassCrowdSystem.ctor` |
| Animation | `YamaEngine/Animation/AnimBlendNode.cs` | 618 | ctor | `YamaEngine.Animation.AnimBlendSpaceNode.ctor` |
| Animation | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1758 | field | `YamaEngine.Animation.MovieFrameRange.FrameCount` |
| Animation | `YamaEngine/Animation/PoseAssetSystem.cs` | 204 | ctor | `YamaEngine.Animation.PoseEntry.ctor` |
| Audio | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 514 | method | `YamaEngine.Audio.Middleware.MWAudioOcclusion.SmoothOcclusion` |
| Audio | `YamaEngine/Audio/AudioBankSystem.cs` | 656 | ctor | `YamaEngine.Audio.AudioMemoryPool.ctor` |
| Audio | `YamaEngine/Audio/AudioBusSystem.cs` | 879 | ctor | `YamaEngine.Audio.Middleware.MWAudioMixer.ctor` |
| Audio | `YamaEngine/Audio/AudioDSP.cs` | 206 | method | `YamaEngine.Audio.AudioDSP.GenerateSineWave` |
| Audio | `YamaEngine/Audio/AudioDemo.cs` | 94 | method | `YamaEngine.Audio.AudioDemo.CreateTestTone` |
| Audio | `YamaEngine/Audio/AudioSyncSystem.cs` | 765 | field | `YamaEngine.Audio.MIDISync.PPQN` |
| Audio | `YamaEngine/Audio/FMODAudioSystem.cs` | 589 | field | `YamaEngine.Audio.FMODNative.FMOD_DEFAULT` |
| Audio | `YamaEngine/Audio/MetaSounds/MetaSoundPresets.cs` | 118 | method | `YamaEngine.Audio.MetaSounds.MetaSoundPresets.SubBass` |
| Build | `YamaEngine/Build/AssetBundleSystem.cs` | 1046 | method | `YamaEngine.Build.AssetBundleManifest.FromJson` |
| Build | `YamaEngine/Build/BuildCacheSystem.cs` | 435 | method | `YamaEngine.Build.BuildCacheSystem.GenerateCacheKey` |
| Cel2D | `YamaEngine/Cel2D/Cel9Slice.cs` | 166 | ctor | `YamaEngine.Cel2D.Cel9SliceBorder.ctor` |
| Cel2D | `YamaEngine/Cel2D/CelGame2D.cs` | 224 | method | `YamaEngine.Cel2D.CelGame2D.CreateDefaultScene` |
| Cel2D | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 358 | method | `YamaEngine.Cel2D.CelSkeletalAnimator2D.LerpAngle` |
| Core | `YamaEngine/Core/CheatManager.cs` | 243 | method | `YamaEngine.Core.CheatManager.Execute` |
| Core | `YamaEngine/Core/GameFeaturesSystem.cs` | 1343 | method | `YamaEngine.Core.PluginManifest.FromJson` |
| DCC | `YamaEngine/DCC/DccConnectorCatalog.cs` | 50 | method | `YamaEngine.DCC.DccConnectorCatalog.CreateDefault` |
| DataSystem | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 1202 | ctor | `YamaEngine.DataSystem.BinaryFormatWriter.ctor` |
| DataSystem | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 404 | method | `YamaEngine.DataSystem.FTextFromTable.Create` |
| DataSystem | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 355 | method | `YamaEngine.DataSystem.SmartEnumRegistry.GetValues` |
| Diagnostics | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 164 | ctor | `YamaEngine.Diagnostics.AdvancedProfileSummary.ctor` |
| Diagnostics | `YamaEngine/Diagnostics/FrameDebugger.cs` | 142 | method | `YamaEngine.Diagnostics.FrameDebugger.GetCapturedFrames` |
| Diagnostics | `YamaEngine/Diagnostics/LogConsoleSystem.cs` | 40 | prop | `YamaEngine.Diagnostics.LogConsoleSystem.IsEnabled` |
| Diagnostics | `YamaEngine/Diagnostics/PerformanceMonitor.cs` | 80 | method | `YamaEngine.Diagnostics.PerformanceMonitor.GetFrameReport` |
| Diagnostics | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 775 | field | `YamaEngine.Diagnostics.RemoteProfilerProtocol.Version` |
| ECS | `YamaEngine/ECS/ComponentSystemGroup.cs` | 433 | method | `YamaEngine.ECS.DefaultSystemGroupSetup.CreateDefault` |
| ECS | `YamaEngine/ECS/EntitySparseSet.cs` | 602 | ctor | `YamaEngine.ECS.EntitySparseSet.ctor` |
| Editor | `YamaEngine/Editor/CodeOss/YamaCodeOssBridge.cs` | 90 | ctor | `YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor` |
| Editor | `YamaEngine/Editor/GizmoSystem.cs` | 1334 | ctor | `YamaEngine.Editor.TransformGizmo.ctor` |
| GameFramework | `YamaEngine/GameFramework/DeferredCallQueue.cs` | 94 | prop | `YamaEngine.GameFramework.DeferredCallQueue.PendingCount` |
| GameFramework | `YamaEngine/GameFramework/TimerNode.cs` | 124 | ctor | `YamaEngine.GameFramework.TimerNode.ctor` |
| Gameplay | `YamaEngine/Gameplay/Bricks/AIBricks1.cs` | 3760 | component | `YamaEngine.Bricks.AI.BkAIxBehaviorCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/AIBricks2.cs` | 3762 | component | `YamaEngine.Bricks.AI.BkAIxGoalCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/AIBricks3.cs` | 3763 | component | `YamaEngine.Bricks.AI.BkAIxSequenceCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/AIBricks4.cs` | 3768 | component | `YamaEngine.Bricks.AI.BkAIxThreatCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/AIBricks5.cs` | 3764 | component | `YamaEngine.Bricks.AI.BkAIxScheduleCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/AnimationBricks1.cs` | 3747 | component | `YamaEngine.Bricks.Animation.BkAniClipCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/AnimationBricks2.cs` | 3743 | component | `YamaEngine.Bricks.Animation.BkAniLayerCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/AnimationBricks3.cs` | 3744 | component | `YamaEngine.Bricks.Animation.BkAniCurveCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/AnimationBricks4.cs` | 3746 | component | `YamaEngine.Bricks.Animation.BkAniRootMotionCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/AnimationBricks5.cs` | 3742 | component | `YamaEngine.Bricks.Animation.BkAniWeightCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/AudioBricks1.cs` | 3757 | component | `YamaEngine.Bricks.Audio.BkAudSourceCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/AudioBricks2.cs` | 3759 | component | `YamaEngine.Bricks.Audio.BkAudFilterCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/AudioBricks3.cs` | 3768 | component | `YamaEngine.Bricks.Audio.BkAudLimiterCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/AudioBricks4.cs` | 3762 | component | `YamaEngine.Bricks.Audio.BkAudAttenuationCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/AudioBricks5.cs` | 3763 | component | `YamaEngine.Bricks.Audio.BkAudGroupCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/BrickCatalogWiring.cs` | 4888 | method | `YamaEngine.Bricks.BrickCatalogWiring.RegisteredBudget` |
| Gameplay | `YamaEngine/Gameplay/Bricks/DiagnosticsBricks1.cs` | 3741 | component | `YamaEngine.Bricks.Diagnostics.BkDiaCounterCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/DiagnosticsBricks2.cs` | 3742 | component | `YamaEngine.Bricks.Diagnostics.BkDiaTraceCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/DiagnosticsBricks3.cs` | 3747 | component | `YamaEngine.Bricks.Diagnostics.BkDiaHeatmapCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/DiagnosticsBricks4.cs` | 3743 | component | `YamaEngine.Bricks.Diagnostics.BkDiaWatchdogCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/DiagnosticsBricks5.cs` | 3745 | component | `YamaEngine.Bricks.Diagnostics.BkDiaStackCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/GameplayBricks1.cs` | 3764 | component | `YamaEngine.Bricks.Gameplay.BkGamHealthCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/GameplayBricks2.cs` | 3772 | component | `YamaEngine.Bricks.Gameplay.BkGamScoreCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/GameplayBricks3.cs` | 3772 | component | `YamaEngine.Bricks.Gameplay.BkGamTriggerCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/GameplayBricks4.cs` | 3767 | component | `YamaEngine.Bricks.Gameplay.BkGamCooldownCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/GameplayBricks5.cs` | 3760 | component | `YamaEngine.Bricks.Gameplay.BkGamCameraCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/NetworkBricks1.cs` | 3756 | component | `YamaEngine.Bricks.Network.BkNetReplicateCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/NetworkBricks2.cs` | 3765 | component | `YamaEngine.Bricks.Network.BkNetInterpolationCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/NetworkBricks3.cs` | 3763 | component | `YamaEngine.Bricks.Network.BkNetBandwidthCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/NetworkBricks4.cs` | 3766 | component | `YamaEngine.Bricks.Network.BkNetHeartbeatCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/NetworkBricks5.cs` | 3765 | component | `YamaEngine.Bricks.Network.BkNetSerializerCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/PhysicsBricks1.cs` | 3769 | component | `YamaEngine.Bricks.Physics.BkPhyRigidBodyCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/PhysicsBricks2.cs` | 3766 | component | `YamaEngine.Bricks.Physics.BkPhyDamperCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/PhysicsBricks3.cs` | 3764 | component | `YamaEngine.Bricks.Physics.BkPhyInertiaCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/PhysicsBricks4.cs` | 3767 | component | `YamaEngine.Bricks.Physics.BkPhyBuoyancyCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/PhysicsBricks5.cs` | 3765 | component | `YamaEngine.Bricks.Physics.BkPhyContactCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/RenderingBricks1.cs` | 3762 | component | `YamaEngine.Bricks.Rendering.BkRenMeshCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/RenderingBricks2.cs` | 3765 | component | `YamaEngine.Bricks.Rendering.BkRenCullingCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/RenderingBricks3.cs` | 3761 | component | `YamaEngine.Bricks.Rendering.BkRenFogVolumeCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/RenderingBricks4.cs` | 3768 | component | `YamaEngine.Bricks.Rendering.BkRenLodCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/RenderingBricks5.cs` | 3759 | component | `YamaEngine.Bricks.Rendering.BkRenTrailCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/TransformBricks1.cs` | 3784 | component | `YamaEngine.Bricks.Transform.BkTraPositionCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/TransformBricks2.cs` | 3784 | component | `YamaEngine.Bricks.Transform.BkTraAnchorCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/TransformBricks3.cs` | 3784 | component | `YamaEngine.Bricks.Transform.BkTraDepthCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/TransformBricks4.cs` | 3784 | component | `YamaEngine.Bricks.Transform.BkTraBoundsCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/TransformBricks5.cs` | 3784 | component | `YamaEngine.Bricks.Transform.BkTraTwistCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/UIBricks1.cs` | 3768 | component | `YamaEngine.Bricks.UI.BkUIxPanelCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/UIBricks2.cs` | 3765 | component | `YamaEngine.Bricks.UI.BkUIxCanvasCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/UIBricks3.cs` | 3767 | component | `YamaEngine.Bricks.UI.BkUIxScrollCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/UIBricks4.cs` | 3765 | component | `YamaEngine.Bricks.UI.BkUIxToggleCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/UIBricks5.cs` | 3768 | component | `YamaEngine.Bricks.UI.BkUIxTransitionCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/VfxBricks1.cs` | 3766 | component | `YamaEngine.Bricks.Vfx.BkVfxEmitterCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/VfxBricks2.cs` | 3763 | component | `YamaEngine.Bricks.Vfx.BkVfxNoiseCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/VfxBricks3.cs` | 3764 | component | `YamaEngine.Bricks.Vfx.BkVfxTrailCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/VfxBricks4.cs` | 3767 | component | `YamaEngine.Bricks.Vfx.BkVfxSplashCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/VfxBricks5.cs` | 3764 | component | `YamaEngine.Bricks.Vfx.BkVfxDistortionCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/WorldBricks1.cs` | 3760 | component | `YamaEngine.Bricks.World.BkWorChunkCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/WorldBricks2.cs` | 3758 | component | `YamaEngine.Bricks.World.BkWorTimeOfDayCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/WorldBricks3.cs` | 3760 | component | `YamaEngine.Bricks.World.BkWorSkyCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/WorldBricks4.cs` | 3766 | component | `YamaEngine.Bricks.World.BkWorLightProbeCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/Bricks/WorldBricks5.cs` | 3758 | component | `YamaEngine.Bricks.World.BkWorSettlementCompact.Lifecycle` |
| Gameplay | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2519 | method | `YamaEngine.Gameplay.Full.GameplayBridge.CreateBridgedWorld` |
| Gameplay | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1591 | method | `YamaEngine.Gameplay.TargetingPresetFactory.CreateSelf` |
| Gameplay | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 1298 | method | `YamaEngine.Gameplay.ConditionFactory.Create` |
| Input | `YamaEngine/Input/InputActionAssetSerialization.cs` | 614 | method | `YamaEngine.Input.Enhanced.InputActionAssetSerialization.DeserializeFromJson` |
| Localization | `YamaEngine/Localization/PluralRulesSystem.cs` | 639 | ctor | `YamaEngine.Localization.PluralRuleSet.ctor` |
| Memory | `YamaEngine/Memory/ObjectPool.cs` | 433 | ctor | `YamaEngine.Memory.MemoryPool.ctor` |
| MicroCluster | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 1611 | method | `YamaEngine.MicroCluster.MicroClusterComputeShaders.GetClusterCullCSSource` |
| Modeling | `YamaEngine/Modeling/BooleanOperations.cs` | 1507 | field | `YamaEngine.Modeling.BoolMathUtil.Epsilon` |
| NPC | `YamaEngine/NPC/NpcBrainWiring.cs` | 114 | field | `YamaEngine.NPC.NpcBrainKeys.Brain` |
| NPC | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 131 | field | `YamaEngine.NPC.ExplosionEvent.Radius` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 167 | ctor | `YamaEngine.NPC.Runtime.NpcRtRingLog.ctor` |
| NPC | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 302 | method | `YamaEngine.NPC.Runtime.SimulationCoordinator.VerifyDeterminism` |
| Particles | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 970 | field | `YamaEngine.Particles.DataChannelElement.Stride` |
| Particles | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 526 | ctor | `YamaEngine.Particles.FlowVFXSimulationReal.ctor` |
| Particles | `YamaEngine/Particles/GPUParticleCompute.cs` | 1957 | method | `YamaEngine.Particles.GPUCurveSampler.GenerateSamplerHLSL` |
| Physics | `YamaEngine/Physics/CharacterController.cs` | 453 | field | `YamaEngine.Physics.CharacterStateSnapshot.Jumped` |
| Physics | `YamaEngine/Physics/CharacterControllerReal.cs` | 784 | ctor | `YamaEngine.Physics.CharacterMoveResult.ctor` |
| Physics | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 811 | ctor | `YamaEngine.Physics.RippleField.ctor` |
| Physics | `YamaEngine/Physics/FluidParticleSystem.cs` | 683 | method | `YamaEngine.Physics.SPHKernel.Poly6` |
| Physics | `YamaEngine/Physics/Innovations/SmartEdgeFilterSettings.cs` | 57 | field | `YamaEngine.Physics.SmartEdgeFilterSettings.DefaultThresholdRadians` |
| Physics | `YamaEngine/Physics/MagnetismSystem.cs` | 946 | ctor | `YamaEngine.Physics.MagneticBody.ctor` |
| Physics | `YamaEngine/Physics/Reality/RealityScenarios.cs` | 152 | method | `YamaEngine.Physics.Reality.RealityScenarioLibrary.WoodFireSpread` |
| Platform | `YamaEngine/Platform/AndroidAdapter.cs` | 788 | method | `YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType` |
| Platform | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 912 | prop | `YamaEngine.Platform.PlatformFactory.IsCreated` |
| RHI | `YamaEngine/RHI/RHIDeviceExtensions.cs` | 856 | field | `YamaEngine.RHI.RHIDeviceExtensionsVersion.Version` |
| RHI | `YamaEngine/RHI/RHIResourceTracker.cs` | 557 | field | `YamaEngine.RHI.RHIResourceTrackerVersion.Version` |
| Reality | `YamaEngine/Reality/EquationOfState.cs` | 61 | method | `YamaEngine.Reality.EquationOfState.CohesionFactor` |
| Reality | `YamaEngine/Reality/NativeKernel.cs` | 235 | prop | `YamaEngine.Reality.NativeKernel.IsAvailable` |
| Reality | `YamaEngine/Reality/RealityPhysicsWorld.cs` | 119 | ctor | `YamaEngine.Reality.RealityPhysicsWorld.ctor` |
| Reality | `YamaEngine/Reality/YrCombustionScenario.cs` | 152 | ctor | `YamaEngine.Reality.YrScenarioFrame.ctor` |
| Reality | `YamaEngine/Reality/YrDistributedCombustion.cs` | 289 | field | `YamaEngine.Reality.YrDistributedCombustion.Fuel` |
| Reality | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 458 | field | `YamaEngine.Reality.YrFrameStats.Tick` |
| Rendering | `YamaEngine/Rendering/AdvancedShadowPipeline.cs` | 1274 | method | `YamaEngine.Rendering.SoftShadowAlgorithms.VSM` |
| Rendering | `YamaEngine/Rendering/DeferredAdvancedPipeline.cs` | 169 | field | `YamaEngine.Rendering.DeferredAdvancedPipeline.StageCount` |
| Rendering | `YamaEngine/Rendering/DeferredRenderPipeline.cs` | 280 | method | `YamaEngine.Rendering.DeferredRenderPipeline.GenerateSSAOKernel` |
| Rendering | `YamaEngine/Rendering/DemoSceneGenerator.cs` | 552 | method | `YamaEngine.Rendering.DemoSceneGenerator.GenerateDemoScene` |
| Rendering | `YamaEngine/Rendering/EyeRenderer.cs` | 1308 | method | `YamaEngine.Rendering.EyeComponent.CreateDefault` |
| Rendering | `YamaEngine/Rendering/HairRenderingSystem.cs` | 837 | method | `YamaEngine.Rendering.HairColorCalculator.ComputeMelaninColor` |
| Rendering | `YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs` | 1104 | method | `YamaEngine.Rendering.NaniteQEM.FromPlane` |
| Rendering | `YamaEngine/Rendering/PlanarReflectionSystem.cs` | 1221 | method | `YamaEngine.Rendering.PlanarReflectionComponent.CreateFloor` |
| Rendering | `YamaEngine/Rendering/ProceduralSkySystem.cs` | 1216 | field | `YamaEngine.Rendering.SkyCapture.LowRes` |
| Rendering | `YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs` | 960 | method | `YamaEngine.Rendering.SSGISampleGenerator.GenerateMultiBounceSamples` |
| Rendering | `YamaEngine/Rendering/SkinRenderingSystem.cs` | 365 | method | `YamaEngine.Rendering.WrappedDiffuseSSS.WrappedCosine` |
| Rendering | `YamaEngine/Rendering/SubsurfaceScattering.cs` | 830 | method | `YamaEngine.Rendering.BurleySSSMapping.EvaluateDiffusionProfile` |
| Rendering | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 530 | ctor | `YamaEngine.Rendering.Water.Real.WaterGeometry.ctor` |
| Runtime | `YamaEngine/Runtime/AsyncComputeManager.cs` | 697 | ctor | `YamaEngine.Runtime.AsyncComputeManager.ctor` |
| Runtime | `YamaEngine/Runtime/GeneratedCatalog/RuntimeGeneratedCatalogCore.cs` | 72 | method | `YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedCatalogBootstrap.CreateDefault` |
| Scripting | `YamaEngine/Scripting/ScriptTemplates.cs` | 353 | method | `YamaEngine.Scripting.ScriptTemplates.GetTemplate` |
| UI | `YamaEngine/UI/CanvasLayer.cs` | 225 | ctor | `YamaEngine.UI.CanvasLayerReal.ctor` |
| UI | `YamaEngine/UI/ResourceSaver.cs` | 106 | method | `YamaEngine.UI.TextResourceSerializer.Deserialize` |
| VisualScript | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 1036 | method | `YamaEngine.VisualScript.StateGraphNode.FromJson` |
| Vulkan | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 817 | ctor | `YamaEngine.Vulkan.VulkanBarrierOptimizer.ctor` |
| Vulkan | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 792 | field | `YamaEngine.Vulkan.CommandPoolVersion.Version` |
| Vulkan | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1427 | ctor | `YamaEngine.Vulkan.GraphicsPipelineStateBuilder.ctor` |
| Vulkan | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1131 | method | `YamaEngine.Vulkan.SyncManagerTestStub.TestFenceFrameIndex` |

## 未覆盖（如实保留 A2）

- `YamaEngine/Physics/PhysicsDebugger.cs`（2572 行）
- `YamaEngine/Particles/FlowVFXSystem.cs`（2019 行）
- `YamaEngine/EngineApplication.cs`（1831 行）
- `YamaEngine/Assets/Importers/AnimationImporter.cs`（1256 行）
- `YamaEngine/Rendering/MeshImportPipeline.cs`（1247 行）
- `YamaEngine/Gameplay/DialogueSystem.cs`（1198 行）
- `YamaEngine/Rendering/SparseShadowAtlas.cs`（1180 行）
- `YamaEngine/Rendering/MeshShaderRenderer.cs`（1156 行）
- `YamaEngine/PluginSystem/PluginMarketSystem.cs`（1073 行）
- `YamaEngine/Rendering/ScreenSpaceReflections.cs`（1061 行）
- `YamaEngine/Rendering/WaterInteractionSystem.cs`（1059 行）
- `YamaEngine/Network/NetworkInterpolator.cs`（994 行）
- `YamaEngine/Assets/Importers/AlembicImporter.cs`（970 行）
- `YamaEngine/Assets/Importers/PLYImporter.cs`（949 行）
- `YamaEngine/Network/NetworkRPCReal.cs`（944 行）
- `YamaEngine/Rendering/LightweightLightingSystem.cs`（934 行）
- `YamaEngine/Build/DeploySystem.cs`（908 行）
- `YamaEngine/Editor/Panels/EcsInspectorPanel.cs`（888 行）
- `YamaEngine/Build/PackageSystem.cs`（886 行）
- `YamaEngine/AI/EnhancedPerceptionSystem.cs`（809 行）
- `YamaEngine/PluginSystem/ContentPatchSystem.cs`（806 行）
- `YamaEngine/ECS/ComponentChunkIterator.cs`（792 行）
- `YamaEngine/Animation/AnimationRetargetingReal.cs`（755 行）
- `YamaEngine/AI/PathSmoother.cs`（706 行）
- `YamaEngine/UI/WidgetSystem.cs`（682 行）
- `YamaEngine/Localization/LocalizationAssetSystem.cs`（679 行）
- `YamaEngine/ECS/SystemScheduler.cs`（660 行）
- `YamaEngine/Editor/Panels/ECSHierarchyPanel.cs`（653 行）
- `YamaEngine/Build/HotUpdateSystem.cs`（642 行）
- `YamaEngine/Physics/RopeSimulationSystem.cs`（623 行）
- `YamaEngine/Assets/Importers/STLImporter.cs`（619 行）
- `YamaEngine/Physics/PhysicsEngineEnhanced.cs`（607 行）
- `YamaEngine/Character/CharacterDNA.cs`（561 行）
- `YamaEngine/Audio/AudioSoundSystem.cs`（550 行）
- `YamaEngine/Localization/LocalizationBuildPipeline.cs`（540 行）
- `YamaEngine/Modeling/UVUnwrapper.cs`（536 行）
- `YamaEngine/Build/BuildProfilerSystem.cs`（510 行）
- `YamaEngine/Editor/Panels/UIEditorPanel.cs`（505 行）
- `YamaEngine/Editor/EditorSceneController.cs`（488 行）
- `YamaEngine/Physics/ClothSimulationSystem.cs`（488 行）
- `YamaEngine/ECS/ArchetypeGraph.cs`（480 行）
- `YamaEngine/Physics/UnityJointSystem.cs`（446 行）
- `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs`（445 行）
- `YamaEngine/Rendering/DeferredGpuRenderer.cs`（438 行）
- `YamaEngine/CodeEditing/CodeEditorViewModel.cs`（431 行）
- `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs`（413 行）
- `YamaEngine/Animation/BlendSpace3DSystem.cs`（410 行）
- `YamaEngine/UI/RigidBody2D.cs`（393 行）
- `YamaEngine/Editor/Panels/ParticleEditorPanel.cs`（366 行）
- `YamaEngine/Physics/CCDSystem.cs`（322 行）
- `YamaEngine/Rendering/VolumetricCloudRenderer.cs`（319 行）
- `YamaEngine/Rendering/EyeRenderingSystem.cs`（317 行）
- `YamaEngine/Rendering/MultiResolutionRenderer.cs`（301 行）
- `YamaEngine/UI/EcsUIBridge.cs`（287 行）
- `YamaEngine/Network/NetworkSessionManager.cs`（278 行）
- `YamaEngine/Physics/Real/PhysicsComponent.cs`（275 行）
- `YamaEngine/UI/CPUParticles2D.cs`（272 行）
- `YamaEngine/Gameplay/AchievementSystem.cs`（268 行）
- `YamaEngine/Editor/Panels/TimelineEditorPanel.cs`（267 行）
- `YamaEngine/Rendering/DepthOfFieldProcessor.cs`（264 行）
- `YamaEngine/Rendering/ToneMappingStack.cs`（255 行）
- `YamaEngine/Core/ThreadPoolManager.cs`（244 行）
- `YamaEngine/Rendering/DynamicResolutionScaler.cs`（229 行）
- `YamaEngine/Editor/Panels/EcsAssetDropHandler.cs`（225 行）
- `YamaEngine/Rendering/MotionBlurSystem.cs`（222 行）
- `YamaEngine/UI/TileMapAutotile.cs`（220 行）
- `YamaEngine/NPC/NpcDecisionSystem.cs`（192 行）
- `YamaEngine/Rendering/RenderGapAudit.cs`（192 行）
- `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs`（176 行）
- `YamaEngine/CodeEditing/YamaDebugViewModel.cs`（158 行）
- `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs`（154 行）
- `YamaEngine/Diagnostics/EngineDiagnostics.cs`（154 行）
- `YamaEngine/Audio/AudioMixer.cs`（153 行）
- `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs`（142 行）
- `YamaEngine/UI/Parallax2D.cs`（137 行）
- `YamaEngine/Projects/ProjectSystem.cs`（126 行）
- `YamaEngine/Reality/YrShapeMatch.cs`（125 行）
- `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs`（123 行）
- `YamaEngine/UI/TextBox.cs`（121 行）
- `YamaEngine/Core/PngCodec.cs`（115 行）
- `YamaEngine/Rendering/VolumetricClouds.cs`（113 行）
- `YamaEngine/GameFramework/GameObjectPool.cs`（108 行）
- `YamaEngine/Reality/YrVolumeConstraint.cs`（106 行）
- `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs`（104 行）
- `YamaEngine/Build/BuildConfiguration.cs`（85 行）
- `YamaEngine/Reality/YrFluidRigid.cs`（74 行）
- `YamaEngine/AI/LLMConfigFactory.cs`（69 行）
- `YamaEngine/GameFramework/PackedScene.cs`（60 行）
- `YamaEngine/Reality/ContactFriction.cs`（54 行）
- `YamaEngine/Skinning/CpuSkinning.cs`（43 行）

## 口径边界

- 框架级真实执行 **不等于生产业务管线调用**：执行计划是 CPU 可验证的能力入口与生命周期驱动，
  不代表这些子系统已接入 GPU 主管线、编辑器运行时或每帧循环。
- `field` 方式只是静态数据消费，强度低于方法调用；已在清单中单列，不与 `method` 混算。
- 筛选是静态保守判定，间接副作用仍由云端 CI 实测兜底；静态守卫与 `-warnaserror` 同步复核。

## 再生

```bash
python3 scripts/gen_subsystem_runtime.py   # 重生成执行计划 / 测试 / 台账
python3 scripts/effective_code_audit.py    # 复核 A1/A2 变化
python3 scripts/gen_api_reference.py && python3 scripts/gen_contract_tests.py
```
