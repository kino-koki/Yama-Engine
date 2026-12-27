# 深度说明 · YamaEngine.Tests

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 225 |
| 类型声明 | 250 |
| 公开/受保护成员 | 3371 |
| 源码行数 | 62094 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 76 |
| 平均成员/类型 | 13.48 |

---

## 结构画像

本组共 250 个类型声明，类型形态分布：`class` 247、`struct` 3。
公开/受保护成员 3371 个，平均每个类型 13.48 个。
命名空间分布：`YamaEngine.Tests` 250。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine.Tests/ApiSurfaceContractTests.cs` | 3275 | 1 | 89 |
| `YamaEngine.Tests/BrickKitTests.cs` | 1184 | 1 | 89 |
| `YamaEngine.Tests/SceneObjectTests.cs` | 983 | 2 | 49 |
| `YamaEngine.Tests/RepoContractTests.cs` | 840 | 1 | 37 |
| `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 824 | 1 | 68 |
| `YamaEngine.Tests/RenderTests.cs` | 801 | 1 | 40 |
| `YamaEngine.Tests/NpcBrainTests.cs` | 778 | 4 | 51 |
| `YamaEngine.Tests/AIControllerDepthTests.cs` | 679 | 1 | 62 |
| `YamaEngine.Tests/CelGOAPDepthTests.cs` | 647 | 1 | 47 |
| `YamaEngine.Tests/AudioRealDecoderTests.cs` | 646 | 1 | 14 |
| `YamaEngine.Tests/MassCrowdDepthTests.cs` | 604 | 1 | 45 |
| `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 585 | 1 | 30 |
| `YamaEngine.Tests/FlowVFXDepthTests.cs` | 578 | 1 | 26 |
| `YamaEngine.Tests/EnhancedPerceptionDepthTests.cs` | 573 | 1 | 46 |
| `YamaEngine.Tests/PostProcessVolumeDepthTests.cs` | 535 | 1 | 14 |
| `YamaEngine.Tests/NavMeshQueryTests.cs` | 534 | 1 | 28 |
| `YamaEngine.Tests/SubsystemExecutionDeepTests.cs` | 530 | 1 | 40 |
| `YamaEngine.Tests/LLMIntelligenceDepthTests.cs` | 521 | 1 | 51 |
| `YamaEngine.Tests/SceneWorldDepthTests.cs` | 520 | 2 | 25 |
| `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 520 | 1 | 27 |
| `YamaEngine.Tests/NavMeshQueryRealDepthTests.cs` | 514 | 1 | 39 |
| `YamaEngine.Tests/ImporterDepthTests.cs` | 509 | 1 | 13 |
| `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 505 | 1 | 33 |
| `YamaEngine.Tests/DataAssetDepthTests.cs` | 486 | 5 | 23 |
| `YamaEngine.Tests/SceneTreeTests.cs` | 474 | 1 | 41 |
| `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 463 | 2 | 25 |
| `YamaEngine.Tests/NavMeshBakingRealDepthTests.cs` | 460 | 1 | 31 |
| `YamaEngine.Tests/AnimationTests.cs` | 459 | 1 | 14 |
| `YamaEngine.Tests/PhysicsRealismTests.cs` | 428 | 1 | 16 |
| `YamaEngine.Tests/TileMapDepthTests.cs` | 427 | 1 | 15 |
| `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 415 | 1 | 26 |
| `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 415 | 1 | 28 |
| `YamaEngine.Tests/YamaScriptHostTests.cs` | 414 | 1 | 32 |
| `YamaEngine.Tests/Light2DDepthTests.cs` | 412 | 1 | 15 |
| `YamaEngine.Tests/NetworkDepthTests.cs` | 403 | 1 | 24 |
| `YamaEngine.Tests/MecanimDepthTests.cs` | 401 | 1 | 20 |
| `YamaEngine.Tests/RealityPhysicsThirteenthTests.cs` | 401 | 1 | 14 |
| `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 389 | 3 | 22 |
| `YamaEngine.Tests/RealityPhysicsEighteenthTests.cs` | 388 | 1 | 10 |
| `YamaEngine.Tests/RuntimeTests.cs` | 380 | 1 | 11 |
| `YamaEngine.Tests/StreamingTests.cs` | 377 | 1 | 22 |
| `YamaEngine.Tests/UIControlsDepthTests.cs` | 366 | 1 | 17 |
| `YamaEngine.Tests/RealityPhysicsSeventeenthTests.cs` | 365 | 1 | 11 |
| `YamaEngine.Tests/VisualBlueprintRuntimeTests.cs` | 363 | 1 | 8 |
| `YamaEngine.Tests/RealityPhysicsTwelfthTests.cs` | 357 | 1 | 12 |
| `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 352 | 1 | 20 |
| `YamaEngine.Tests/AdvancedLightingBridgeTests.cs` | 351 | 1 | 27 |
| `YamaEngine.Tests/RealityPhysicsEleventhTests.cs` | 351 | 1 | 13 |
| `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs` | 349 | 1 | 15 |
| `YamaEngine.Tests/RealityPhysicsFifteenthTests.cs` | 347 | 1 | 14 |
| `YamaEngine.Tests/RealityPhysicsFourthTests.cs` | 346 | 1 | 14 |
| `YamaEngine.Tests/PathTracerBVHTests.cs` | 341 | 1 | 8 |
| `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 333 | 1 | 20 |
| `YamaEngine.Tests/RealityPhysicsTenthTests.cs` | 331 | 1 | 14 |
| `YamaEngine.Tests/CPUParticles2DTests.cs` | 326 | 1 | 16 |
| `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 324 | 1 | 19 |
| `YamaEngine.Tests/VulkanBackendTests.cs` | 310 | 1 | 16 |
| `YamaEngine.Tests/CodeOssBridgeTests.cs` | 308 | 1 | 12 |
| `YamaEngine.Tests/NetworkTests.cs` | 306 | 1 | 15 |
| `YamaEngine.Tests/NpcRuntimeDeepTests.cs` | 306 | 1 | 27 |
| `YamaEngine.Tests/UnityBuildPipelineDepthTests.cs` | 305 | 1 | 19 |
| `YamaEngine.Tests/RealityPhysicsEighthTests.cs` | 304 | 1 | 10 |
| `YamaEngine.Tests/CelShading2DDepthTests.cs` | 302 | 1 | 14 |
| `YamaEngine.Tests/UnityColorGradingDepthTests.cs` | 301 | 1 | 24 |
| `YamaEngine.Tests/YamaScriptBindingTests.cs` | 298 | 1 | 18 |
| `YamaEngine.Tests/StandardShaderDepthTests.cs` | 290 | 1 | 10 |
| `YamaEngine.Tests/TileMapAutotileTests.cs` | 288 | 1 | 20 |
| `YamaEngine.Tests/CoroutineTests.cs` | 287 | 1 | 10 |
| `YamaEngine.Tests/CanvasItemClipTests.cs` | 285 | 1 | 19 |
| `YamaEngine.Tests/YamaLanguageProfileTests.cs` | 285 | 1 | 12 |
| `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 284 | 1 | 24 |
| `YamaEngine.Tests/UnityCoroutineYieldDepthTests.cs` | 283 | 1 | 20 |
| `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 279 | 1 | 19 |
| `YamaEngine.Tests/IKTests.cs` | 274 | 1 | 13 |
| `YamaEngine.Tests/UnitySceneManagerDepthTests.cs` | 273 | 1 | 21 |
| `YamaEngine.Tests/RealityPhysicsFourteenthTests.cs` | 272 | 1 | 13 |
| `YamaEngine.Tests/RealityPhysicsSeventhTests.cs` | 272 | 1 | 12 |
| `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 270 | 1 | 23 |
| `YamaEngine.Tests/SkinningDepthTests.cs` | 270 | 1 | 18 |
| `YamaEngine.Tests/MicroClusterVisibilityTests.cs` | 269 | 1 | 11 |
| `YamaEngine.Tests/RealityPhysicsFifthTests.cs` | 269 | 1 | 12 |
| `YamaEngine.Tests/UILayoutDepthTests.cs` | 269 | 1 | 11 |
| `YamaEngine.Tests/UnityPackageVersionDepthTests.cs` | 265 | 1 | 22 |
| `YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs` | 263 | 1 | 14 |
| `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 263 | 1 | 22 |
| `YamaEngine.Tests/RealityPhysicsSixthTests.cs` | 262 | 1 | 12 |
| `YamaEngine.Tests/AssetHandleDepthTests.cs` | 260 | 3 | 13 |
| `YamaEngine.Tests/NpcRuntimeTests.cs` | 260 | 1 | 23 |
| `YamaEngine.Tests/RealityPhysicsThirdTests.cs` | 260 | 1 | 14 |
| `YamaEngine.Tests/CodeOssMinimalTests.cs` | 259 | 1 | 12 |
| `YamaEngine.Tests/RigidBody2DTests.cs` | 259 | 1 | 15 |
| `YamaEngine.Tests/CodeOssMinimalBridgeTests.cs` | 257 | 1 | 12 |
| `YamaEngine.Tests/UnityAssetBundleDepthTests.cs` | 257 | 1 | 14 |
| `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 256 | 1 | 16 |
| `YamaEngine.Tests/CameraSyncTests.cs` | 255 | 1 | 10 |
| `YamaEngine.Tests/LODDepthTests.cs` | 255 | 1 | 9 |
| `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 253 | 1 | 19 |
| `YamaEngine.Tests/UnityBundleVersionDepthTests.cs` | 251 | 1 | 11 |
| `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs` | 249 | 1 | 15 |
| `YamaEngine.Tests/InputTests.cs` | 249 | 1 | 17 |
| `YamaEngine.Tests/KinematicBody2DTests.cs` | 247 | 1 | 9 |
| `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 244 | 1 | 19 |
| `YamaEngine.Tests/AudioDecoderDepthTests.cs` | 240 | 1 | 12 |
| `YamaEngine.Tests/NpcBrainWiringTests.cs` | 239 | 1 | 12 |
| `YamaEngine.Tests/TweenLifecycleTests.cs` | 239 | 1 | 12 |
| `YamaEngine.Tests/FoundationalDepthTests.cs` | 238 | 1 | 19 |
| `YamaEngine.Tests/RealityPhysicsSixteenthTests.cs` | 235 | 1 | 12 |
| `YamaEngine.Tests/NpcTests.cs` | 234 | 2 | 20 |
| `YamaEngine.Tests/DeferredRenderTests.cs` | 233 | 1 | 15 |
| `YamaEngine.Tests/FormationTests.cs` | 233 | 1 | 12 |
| `YamaEngine.Tests/RemoteInspectorTests.cs` | 233 | 1 | 10 |
| `YamaEngine.Tests/ECSTests.cs` | 232 | 4 | 13 |
| `YamaEngine.Tests/TileMapTests.cs` | 232 | 1 | 16 |
| `YamaEngine.Tests/ControlRigEvaluationTests.cs` | 227 | 1 | 7 |
| `YamaEngine.Tests/Navigation2DTests.cs` | 227 | 1 | 18 |
| `YamaEngine.Tests/UnityAssetDatabaseDepthTests.cs` | 227 | 1 | 11 |
| `YamaEngine.Tests/Sprite2DCameraTests.cs` | 225 | 1 | 13 |
| `YamaEngine.Tests/TimerDepthTests.cs` | 215 | 1 | 13 |
| `YamaEngine.Tests/Area2DTests.cs` | 213 | 1 | 15 |
| `YamaEngine.Tests/MontageNotifyTests.cs` | 211 | 1 | 12 |
| `YamaEngine.Tests/ShaderMaterialTests.cs` | 210 | 1 | 17 |
| `YamaEngine.Tests/CanvasLayerTests.cs` | 208 | 1 | 11 |
| `YamaEngine.Tests/NetworkSessionManagerTests.cs` | 208 | 1 | 9 |
| `YamaEngine.Tests/ORCAAvoidanceTests.cs` | 208 | 1 | 10 |
| `YamaEngine.Tests/ResourceSaverTests.cs` | 208 | 1 | 20 |
| `YamaEngine.Tests/DebugTransportTests.cs` | 207 | 1 | 10 |
| `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 206 | 1 | 17 |
| `YamaEngine.Tests/RpcEndToEndTests.cs` | 203 | 2 | 17 |
| `YamaEngine.Tests/GpuPipelineTests.cs` | 202 | 1 | 10 |
| `YamaEngine.Tests/RealityPhysicsAdvancedTests.cs` | 201 | 1 | 13 |
| `YamaEngine.Tests/AITests.cs` | 200 | 1 | 8 |
| `YamaEngine.Tests/CelRenderLayers2DDepthTests.cs` | 196 | 1 | 12 |
| `YamaEngine.Tests/RaycastShapeTests.cs` | 196 | 1 | 6 |
| `YamaEngine.Tests/BrickCatalogWiringTests.cs` | 193 | 1 | 16 |
| `YamaEngine.Tests/GapAuditTests.cs` | 191 | 1 | 10 |
| `YamaEngine.Tests/HostSessionTests.cs` | 191 | 1 | 8 |
| `YamaEngine.Tests/TerrainDepthTests.cs` | 190 | 1 | 15 |
| `YamaEngine.Tests/NetworkTransportIntegrationTests.cs` | 189 | 1 | 3 |
| `YamaEngine.Tests/AudioMixerDepthTests.cs` | 186 | 1 | 10 |
| `YamaEngine.Tests/SubsystemRegistryTests.cs` | 186 | 1 | 16 |
| `YamaEngine.Tests/Parallax2DTests.cs` | 185 | 1 | 11 |
| `YamaEngine.Tests/CanvasItemDrawTests.cs` | 184 | 1 | 10 |
| `YamaEngine.Tests/Node2DTests.cs` | 184 | 1 | 11 |
| `YamaEngine.Tests/AnimationBlueprintTests.cs` | 182 | 1 | 4 |
| `YamaEngine.Tests/EQSTests.cs` | 181 | 1 | 6 |
| `YamaEngine.Tests/TweenTests.cs` | 180 | 1 | 11 |
| `YamaEngine.Tests/BlendSpace3DTests.cs` | 177 | 1 | 6 |
| `YamaEngine.Tests/ResourceTests.cs` | 177 | 1 | 14 |
| `YamaEngine.Tests/BroadphaseTests.cs` | 176 | 1 | 6 |
| `YamaEngine.Tests/RuntimeRealismTests.cs` | 176 | 1 | 1 |
| `YamaEngine.Tests/Camera2DSmoothingDepthTests.cs` | 175 | 1 | 11 |
| `YamaEngine.Tests/CelGame2DDepthTests.cs` | 174 | 1 | 14 |
| `YamaEngine.Tests/FullBodyIKTests.cs` | 172 | 1 | 6 |
| `YamaEngine.Tests/JobsTests.cs` | 172 | 1 | 8 |
| `YamaEngine.Tests/ReplicationGraphTests.cs` | 172 | 1 | 8 |
| `YamaEngine.Tests/CoreTests.cs` | 171 | 1 | 8 |
| `YamaEngine.Tests/TacticalAnalysisTests.cs` | 171 | 1 | 10 |
| `YamaEngine.Tests/PackageCrashReportingTests.cs` | 168 | 1 | 5 |
| `YamaEngine.Tests/Camera2DDragMarginTests.cs` | 167 | 1 | 12 |
| `YamaEngine.Tests/VFXTests.cs` | 166 | 1 | 6 |
| `YamaEngine.Tests/BlendTree2DModeTests.cs` | 165 | 1 | 8 |
| `YamaEngine.Tests/RuntimeInfrastructureTests.cs` | 165 | 1 | 10 |
| `YamaEngine.Tests/SimulationBridgeTests.cs` | 164 | 1 | 12 |
| `YamaEngine.Tests/TestHelpers.cs` | 164 | 5 | 31 |
| `YamaEngine.Tests/Camera2DViewportDepthTests.cs` | 162 | 1 | 12 |
| `YamaEngine.Tests/EditorTests.cs` | 157 | 1 | 5 |
| `YamaEngine.Tests/GIDepthTests.cs` | 156 | 1 | 9 |
| `YamaEngine.Tests/RealityPhysicsTests.cs` | 156 | 1 | 9 |
| `YamaEngine.Tests/AnimGraphEditorTests.cs` | 154 | 1 | 6 |
| `YamaEngine.Tests/DebugSessionUiTests.cs` | 151 | 1 | 9 |
| `YamaEngine.Tests/BroadphaseRealTests.cs` | 150 | 1 | 5 |
| `YamaEngine.Tests/CodeOssBridgeFifteenthTests.cs` | 150 | 1 | 6 |
| `YamaEngine.Tests/BlueprintEditorIntegrationTests.cs` | 148 | 1 | 6 |
| `YamaEngine.Tests/DataSystemDepthTests.cs` | 147 | 1 | 7 |
| `YamaEngine.Tests/SubsystemExecutionPlanTests.cs` | 147 | 1 | 11 |
| `YamaEngine.Tests/CollisionDetectionTests.cs` | 146 | 1 | 6 |
| `YamaEngine.Tests/CelCameraProjectionDepthTests.cs` | 143 | 1 | 14 |
| `YamaEngine.Tests/SpatialReasoningTests.cs` | 143 | 1 | 11 |
| `YamaEngine.Tests/AnimationStateMachineTests.cs` | 142 | 1 | 4 |
| `YamaEngine.Tests/UnityLightingDepthTests.cs` | 140 | 1 | 10 |
| `YamaEngine.Tests/FixedStepClockTests.cs` | 139 | 1 | 10 |
| `YamaEngine.Tests/PoseAssetTests.cs` | 139 | 1 | 6 |
| `YamaEngine.Tests/ScriptAbiTests.cs` | 138 | 1 | 16 |
| `YamaEngine.Tests/PhysicsEmotionCrowdBridgeTests.cs` | 136 | 1 | 6 |
| `YamaEngine.Tests/CameraMotionDetectorTests.cs` | 134 | 1 | 11 |
| `YamaEngine.Tests/FileSystemDepthTests.cs` | 134 | 1 | 5 |
| `YamaEngine.Tests/ShaderCompileIntegrationTests.cs` | 130 | 1 | 6 |
| `YamaEngine.Tests/MeshTests.cs` | 129 | 1 | 6 |
| `YamaEngine.Tests/UnityEditorSerializationDepthTests.cs` | 129 | 1 | 11 |
| `YamaEngine.Tests/AudioBackendTests.cs` | 124 | 1 | 5 |
| `YamaEngine.Tests/SwarmIntelligenceTests.cs` | 122 | 1 | 6 |
| `YamaEngine.Tests/BuildTests.cs` | 118 | 1 | 2 |
| `YamaEngine.Tests/GameplayTests.cs` | 117 | 1 | 4 |
| `YamaEngine.Tests/AudioEditorIntegrationTests.cs` | 116 | 1 | 6 |
| `YamaEngine.Tests/UnityReflectionProbeDepthTests.cs` | 116 | 1 | 7 |
| `YamaEngine.Tests/YSortTests.cs` | 116 | 1 | 5 |
| `YamaEngine.Tests/AtmosphericScatteringDepthTests.cs` | 115 | 1 | 8 |
| `YamaEngine.Tests/DeferredGpuRendererTests.cs` | 115 | 1 | 3 |
| `YamaEngine.Tests/DataTableDepthTests.cs` | 113 | 2 | 8 |
| `YamaEngine.Tests/GameFrameworkWiringTests.cs` | 111 | 1 | 11 |
| `YamaEngine.Tests/NpcPerceptionRenderLodTests.cs` | 111 | 1 | 3 |
| `YamaEngine.Tests/FrustumCullingTests.cs` | 107 | 1 | 4 |
| `YamaEngine.Tests/EditorAssetPipelineV2Tests.cs` | 106 | 1 | 3 |
| `YamaEngine.Tests/DepthOfFieldTests.cs` | 93 | 1 | 6 |
| `YamaEngine.Tests/MaterialTests.cs` | 92 | 1 | 3 |
| `YamaEngine.Tests/DebugViewModelTests.cs` | 91 | 1 | 4 |
| `YamaEngine.Tests/CapabilityParityMatrixTests.cs` | 84 | 1 | 4 |
| `YamaEngine.Tests/SubsystemExecutionSchedulerTests.cs` | 84 | 1 | 5 |
| `YamaEngine.Tests/AssetDatabaseTests.cs` | 83 | 1 | 2 |
| `YamaEngine.Tests/DiagnosticsTests.cs` | 83 | 1 | 2 |
| `YamaEngine.Tests/BuildPipelineDepthTests.cs` | 81 | 1 | 7 |
| `YamaEngine.Tests/AIControllerTests.cs` | 75 | 1 | 4 |
| `YamaEngine.Tests/AudioNetworkTests.cs` | 75 | 1 | 2 |
| `YamaEngine.Tests/PerceptionTests.cs` | 75 | 1 | 4 |
| `YamaEngine.Tests/SculptTests.cs` | 75 | 1 | 3 |
| `YamaEngine.Tests/SubsystemCapabilityProbeTests.cs` | 75 | 1 | 6 |
| `YamaEngine.Tests/XunitAdapter.cs` | 67 | 1 | 2 |
| `YamaEngine.Tests/CapabilityFeatureLedgerTests.cs` | 65 | 1 | 4 |
| `YamaEngine.Tests/KnownLimitations.cs` | 64 | 2 | 10 |
| `YamaEngine.Tests/PhysicsConstraintTests.cs` | 63 | 1 | 3 |
| `YamaEngine.Tests/ProjectSystemTests.cs` | 58 | 1 | 2 |
| `YamaEngine.Tests/SelfCheckTests.cs` | 54 | 1 | 3 |
| `YamaEngine.Tests/PrefabTests.cs` | 42 | 1 | 1 |
| `YamaEngine.Tests/SceneTests.cs` | 42 | 1 | 1 |
| `YamaEngine.Tests/DccTests.cs` | 24 | 1 | 1 |

## 行数最高的十个文件

- `YamaEngine.Tests/ApiSurfaceContractTests.cs` — 3275 行
- `YamaEngine.Tests/BrickKitTests.cs` — 1184 行
- `YamaEngine.Tests/SceneObjectTests.cs` — 983 行
- `YamaEngine.Tests/RepoContractTests.cs` — 840 行
- `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` — 824 行
- `YamaEngine.Tests/RenderTests.cs` — 801 行
- `YamaEngine.Tests/NpcBrainTests.cs` — 778 行
- `YamaEngine.Tests/AIControllerDepthTests.cs` — 679 行
- `YamaEngine.Tests/CelGOAPDepthTests.cs` — 647 行
- `YamaEngine.Tests/AudioRealDecoderTests.cs` — 646 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `YamaEngine.Tests.TestHelpers` | 206 |
| `System.Numerics` | 148 |
| `System.Collections.Generic` | 114 |
| `System.Linq` | 68 |
| `System.IO` | 62 |
| `YamaEngine.UI` | 29 |
| `YamaEngine.AI` | 28 |
| `YamaEngine.Assets` | 23 |
| `YamaEngine.Rendering` | 21 |
| `YamaEngine.Reality` | 18 |
| `System.Text.Json` | 17 |
| `System.Text` | 13 |
| `YamaEngine.Core` | 13 |
| `YamaEngine.GameFramework` | 12 |
| `YamaEngine.Animation` | 12 |
| `YamaEngine.ECS` | 12 |
| `YamaEngine.NPC` | 11 |
| `YamaEngine.Cel2D` | 11 |
| `System.Threading` | 10 |
| `YamaEngine.Modeling` | 10 |
| `YamaEngine.Editor.CodeOss` | 10 |
| `YamaEngine.Runtime` | 10 |
| `YamaEngine.Build` | 9 |
| `YamaEngine.Scenes` | 9 |
| `System.Threading.Tasks` | 8 |
| `YamaEngine.Network` | 8 |
| `YamaEngine.DataSystem` | 8 |
| `YamaEngine.Gameplay` | 8 |
| `YamaEngine.Input` | 8 |
| `YamaEngine.Diagnostics` | 7 |
| `System.Reflection` | 6 |
| `System.Net` | 6 |
| `YamaEngine.Audio` | 6 |
| `YamaEngine.Physics` | 6 |
| `YamaEngine.Editor` | 5 |
| `YamaEngine.CodeEditing` | 5 |
| `YamaEngine.Scripting.Abi` | 5 |
| `YamaEngine.Skinning` | 4 |
| `YamaEngine.Editor.Panels` | 3 |
| `YamaEngine.Vulkan` | 3 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EngineApplication` | 1 |
| `SceneRendererReal` | 1 |
| `PathTracer` | 56 |
| `EntityComponentSystem` | 13 |
| `MicroClusterVisibility` | 13 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/YamaEngine.Tests.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `AIControllerDepthTests` | `class` | 62 | `YamaEngine.Tests/AIControllerDepthTests.cs` | 16 |
| `AIControllerTests` | `class` | 4 | `YamaEngine.Tests/AIControllerTests.cs` | 11 |
| `AITests` | `class` | 8 | `YamaEngine.Tests/AITests.cs` | 14 |
| `AdvancedLightingBridgeTests` | `class` | 27 | `YamaEngine.Tests/AdvancedLightingBridgeTests.cs` | 12 |
| `AiNpcIntegrationTests` | `class` | 24 | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 23 |
| `KimodoTestJson` | `class` | 1 | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 455 |
| `AnimGraphEditorTests` | `class` | 6 | `YamaEngine.Tests/AnimGraphEditorTests.cs` | 20 |
| `AnimatedSpriteEditorTests` | `class` | 19 | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 10 |
| `AnimationBlueprintTests` | `class` | 4 | `YamaEngine.Tests/AnimationBlueprintTests.cs` | 18 |
| `AnimationPlayerExtraDepthTests` | `class` | 15 | `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs` | 10 |
| `AnimationStateMachineTests` | `class` | 4 | `YamaEngine.Tests/AnimationStateMachineTests.cs` | 18 |
| `AnimationTests` | `class` | 14 | `YamaEngine.Tests/AnimationTests.cs` | 18 |
| `ApiSurfaceContractTests` | `class` | 89 | `YamaEngine.Tests/ApiSurfaceContractTests.cs` | 13 |
| `Area2DTests` | `class` | 15 | `YamaEngine.Tests/Area2DTests.cs` | 12 |
| `AssetDatabaseTests` | `class` | 2 | `YamaEngine.Tests/AssetDatabaseTests.cs` | 12 |
| `FakeTexture` | `class` | 0 | `YamaEngine.Tests/AssetHandleDepthTests.cs` | 14 |
| `FakeMesh` | `class` | 0 | `YamaEngine.Tests/AssetHandleDepthTests.cs` | 15 |
| `AssetHandleDepthTests` | `class` | 13 | `YamaEngine.Tests/AssetHandleDepthTests.cs` | 17 |
| `AtmosphericScatteringDepthTests` | `class` | 8 | `YamaEngine.Tests/AtmosphericScatteringDepthTests.cs` | 15 |
| `AudioBackendTests` | `class` | 5 | `YamaEngine.Tests/AudioBackendTests.cs` | 18 |
| `AudioDecoderDepthTests` | `class` | 12 | `YamaEngine.Tests/AudioDecoderDepthTests.cs` | 13 |
| `AudioEditorIntegrationTests` | `class` | 6 | `YamaEngine.Tests/AudioEditorIntegrationTests.cs` | 17 |
| `AudioMixerDepthTests` | `class` | 10 | `YamaEngine.Tests/AudioMixerDepthTests.cs` | 18 |
| `AudioNetworkTests` | `class` | 2 | `YamaEngine.Tests/AudioNetworkTests.cs` | 14 |
| `AudioRealDecoderTests` | `class` | 14 | `YamaEngine.Tests/AudioRealDecoderTests.cs` | 15 |
| `CsvRow` | `class` | 3 | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 18 |
| `JsonPayload` | `class` | 3 | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 25 |
| `BinarySerializerDepthTests` | `class` | 16 | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 32 |
| `BlendSpace3DTests` | `class` | 6 | `YamaEngine.Tests/BlendSpace3DTests.cs` | 19 |
| `BlendTree2DModeTests` | `class` | 8 | `YamaEngine.Tests/BlendTree2DModeTests.cs` | 11 |
| `BlueprintEditorIntegrationTests` | `class` | 6 | `YamaEngine.Tests/BlueprintEditorIntegrationTests.cs` | 21 |
| `BrickCatalogWiringTests` | `class` | 16 | `YamaEngine.Tests/BrickCatalogWiringTests.cs` | 9 |
| `BrickKitTests` | `class` | 89 | `YamaEngine.Tests/BrickKitTests.cs` | 13 |
| `BroadphaseRealTests` | `class` | 5 | `YamaEngine.Tests/BroadphaseRealTests.cs` | 15 |
| `BroadphaseTests` | `class` | 6 | `YamaEngine.Tests/BroadphaseTests.cs` | 14 |
| `BuildPipelineDepthTests` | `class` | 7 | `YamaEngine.Tests/BuildPipelineDepthTests.cs` | 12 |
| `BuildTests` | `class` | 2 | `YamaEngine.Tests/BuildTests.cs` | 13 |
| `CPUParticles2DTests` | `class` | 16 | `YamaEngine.Tests/CPUParticles2DTests.cs` | 11 |
| `Camera2DDragMarginTests` | `class` | 12 | `YamaEngine.Tests/Camera2DDragMarginTests.cs` | 10 |
| `Camera2DSmoothingDepthTests` | `class` | 11 | `YamaEngine.Tests/Camera2DSmoothingDepthTests.cs` | 10 |
| `Camera2DViewportDepthTests` | `class` | 12 | `YamaEngine.Tests/Camera2DViewportDepthTests.cs` | 10 |
| `CameraMotionDetectorTests` | `class` | 11 | `YamaEngine.Tests/CameraMotionDetectorTests.cs` | 12 |
| `CameraSyncTests` | `class` | 10 | `YamaEngine.Tests/CameraSyncTests.cs` | 14 |
| `CanvasItemClipTests` | `class` | 19 | `YamaEngine.Tests/CanvasItemClipTests.cs` | 10 |
| `CanvasItemDrawTests` | `class` | 10 | `YamaEngine.Tests/CanvasItemDrawTests.cs` | 12 |
| `CanvasLayerTests` | `class` | 11 | `YamaEngine.Tests/CanvasLayerTests.cs` | 12 |
| `CapabilityFeatureLedgerTests` | `class` | 4 | `YamaEngine.Tests/CapabilityFeatureLedgerTests.cs` | 9 |
| `CapabilityParityMatrixTests` | `class` | 4 | `YamaEngine.Tests/CapabilityParityMatrixTests.cs` | 9 |
| `CelAnimStateMachine2DDepthTests` | `class` | 14 | `YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs` | 14 |
| `CelBehaviorTreeV2DepthTests` | `class` | 68 | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 13 |
| `CelCameraProjectionDepthTests` | `class` | 14 | `YamaEngine.Tests/CelCameraProjectionDepthTests.cs` | 9 |
| `CelGOAPDepthTests` | `class` | 47 | `YamaEngine.Tests/CelGOAPDepthTests.cs` | 13 |
| `CelGame2DDepthTests` | `class` | 14 | `YamaEngine.Tests/CelGame2DDepthTests.cs` | 10 |
| `CelParticleSystem2DDepthTests` | `class` | 20 | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 17 |
| `CelPhysics2DDepthTests` | `class` | 23 | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 11 |
| `CelRenderLayers2DDepthTests` | `class` | 12 | `YamaEngine.Tests/CelRenderLayers2DDepthTests.cs` | 17 |
| `CelRendering2DDepthTests` | `class` | 26 | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 15 |
| `CelShading2DDepthTests` | `class` | 14 | `YamaEngine.Tests/CelShading2DDepthTests.cs` | 14 |
| `CelSkeletalAnimation2DDepthTests` | `class` | 20 | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 18 |
| `CelSpriteAtlasDepthTests` | `class` | 17 | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 13 |
| `CelZoneGraphDepthTests` | `class` | 33 | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 11 |
| `CodeOssBridgeFifteenthTests` | `class` | 6 | `YamaEngine.Tests/CodeOssBridgeFifteenthTests.cs` | 12 |
| `CodeOssBridgeTests` | `class` | 12 | `YamaEngine.Tests/CodeOssBridgeTests.cs` | 15 |
| `CodeOssMinimalBridgeTests` | `class` | 12 | `YamaEngine.Tests/CodeOssMinimalBridgeTests.cs` | 15 |
| `CodeOssMinimalTests` | `class` | 12 | `YamaEngine.Tests/CodeOssMinimalTests.cs` | 18 |
| `CollisionDetectionTests` | `class` | 6 | `YamaEngine.Tests/CollisionDetectionTests.cs` | 13 |
| `ControlRigEvaluationTests` | `class` | 7 | `YamaEngine.Tests/ControlRigEvaluationTests.cs` | 21 |
| `CoreTests` | `class` | 8 | `YamaEngine.Tests/CoreTests.cs` | 12 |
| `CoroutineTests` | `class` | 10 | `YamaEngine.Tests/CoroutineTests.cs` | 14 |
| `TestSwordData` | `class` | 3 | `YamaEngine.Tests/DataAssetDepthTests.cs` | 22 |
| `PlainData` | `class` | 2 | `YamaEngine.Tests/DataAssetDepthTests.cs` | 29 |
| `BaseCreatureData` | `class` | 0 | `YamaEngine.Tests/DataAssetDepthTests.cs` | 35 |
| `DragonData` | `class` | 1 | `YamaEngine.Tests/DataAssetDepthTests.cs` | 36 |
| `DataAssetDepthTests` | `class` | 17 | `YamaEngine.Tests/DataAssetDepthTests.cs` | 41 |
| `DataSystemDepthTests` | `class` | 7 | `YamaEngine.Tests/DataSystemDepthTests.cs` | 12 |
| `DataTableDepthTests` | `class` | 6 | `YamaEngine.Tests/DataTableDepthTests.cs` | 13 |
| `TestRow` | `class` | 2 | `YamaEngine.Tests/DataTableDepthTests.cs` | 106 |
| `DccTests` | `class` | 1 | `YamaEngine.Tests/DccTests.cs` | 11 |
| `DebugSessionUiTests` | `class` | 9 | `YamaEngine.Tests/DebugSessionUiTests.cs` | 13 |
| `DebugTransportTests` | `class` | 10 | `YamaEngine.Tests/DebugTransportTests.cs` | 15 |
| `DebugViewModelTests` | `class` | 4 | `YamaEngine.Tests/DebugViewModelTests.cs` | 14 |
| `DeferredAdvancedPipelineTests` | `class` | 15 | `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs` | 21 |
| `DeferredGpuRendererTests` | `class` | 3 | `YamaEngine.Tests/DeferredGpuRendererTests.cs` | 15 |
| `DeferredRenderTests` | `class` | 15 | `YamaEngine.Tests/DeferredRenderTests.cs` | 11 |
| `DepthOfFieldTests` | `class` | 6 | `YamaEngine.Tests/DepthOfFieldTests.cs` | 13 |
| `DiagnosticsTests` | `class` | 2 | `YamaEngine.Tests/DiagnosticsTests.cs` | 14 |
| `ECSTests` | `class` | 0 | `YamaEngine.Tests/ECSTests.cs` | 14 |
| `TestPosition` | `struct` | 0 | `YamaEngine.Tests/ECSTests.cs` | 17 |
| `TestVelocity` | `struct` | 0 | `YamaEngine.Tests/ECSTests.cs` | 18 |
| `TestTag` | `struct` | 13 | `YamaEngine.Tests/ECSTests.cs` | 19 |
| `EQSTests` | `class` | 6 | `YamaEngine.Tests/EQSTests.cs` | 19 |
| `EditorAssetPipelineV2Tests` | `class` | 3 | `YamaEngine.Tests/EditorAssetPipelineV2Tests.cs` | 11 |
| `EditorTests` | `class` | 5 | `YamaEngine.Tests/EditorTests.cs` | 13 |
| `EnhancedPerceptionDepthTests` | `class` | 46 | `YamaEngine.Tests/EnhancedPerceptionDepthTests.cs` | 15 |
| `FileSystemDepthTests` | `class` | 5 | `YamaEngine.Tests/FileSystemDepthTests.cs` | 12 |
| `FixedStepClockTests` | `class` | 10 | `YamaEngine.Tests/FixedStepClockTests.cs` | 11 |
| `FlowVFXDepthTests` | `class` | 26 | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 19 |
| `FormationTests` | `class` | 12 | `YamaEngine.Tests/FormationTests.cs` | 15 |
| `FoundationalDepthTests` | `class` | 19 | `YamaEngine.Tests/FoundationalDepthTests.cs` | 13 |
| `FrustumCullingTests` | `class` | 4 | `YamaEngine.Tests/FrustumCullingTests.cs` | 14 |
| `FullBodyIKTests` | `class` | 6 | `YamaEngine.Tests/FullBodyIKTests.cs` | 19 |
| `GIDepthTests` | `class` | 9 | `YamaEngine.Tests/GIDepthTests.cs` | 18 |
| `GameFrameworkWiringTests` | `class` | 11 | `YamaEngine.Tests/GameFrameworkWiringTests.cs` | 17 |
| `GameplayTests` | `class` | 4 | `YamaEngine.Tests/GameplayTests.cs` | 12 |
| `GapAuditTests` | `class` | 10 | `YamaEngine.Tests/GapAuditTests.cs` | 12 |
| `GodotResourceLoaderTests` | `class` | 22 | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 10 |
| `GpuPipelineTests` | `class` | 10 | `YamaEngine.Tests/GpuPipelineTests.cs` | 14 |
| `HostSessionTests` | `class` | 8 | `YamaEngine.Tests/HostSessionTests.cs` | 13 |
| `IKTests` | `class` | 13 | `YamaEngine.Tests/IKTests.cs` | 14 |
| `ImporterDepthTests` | `class` | 13 | `YamaEngine.Tests/ImporterDepthTests.cs` | 15 |
| `InputTests` | `class` | 17 | `YamaEngine.Tests/InputTests.cs` | 13 |
| `JobsTests` | `class` | 8 | `YamaEngine.Tests/JobsTests.cs` | 13 |
| `KinematicBody2DTests` | `class` | 9 | `YamaEngine.Tests/KinematicBody2DTests.cs` | 11 |
| `KnownLimitations` | `class` | 0 | `YamaEngine.Tests/KnownLimitations.cs` | 21 |
| `Gap` | `class` | 10 | `YamaEngine.Tests/KnownLimitations.cs` | 23 |
| `LLMIntelligenceDepthTests` | `class` | 51 | `YamaEngine.Tests/LLMIntelligenceDepthTests.cs` | 16 |
| `LODDepthTests` | `class` | 9 | `YamaEngine.Tests/LODDepthTests.cs` | 19 |
| `Light2DDepthTests` | `class` | 15 | `YamaEngine.Tests/Light2DDepthTests.cs` | 15 |
| `MassCrowdDepthTests` | `class` | 45 | `YamaEngine.Tests/MassCrowdDepthTests.cs` | 14 |
| `MaterialTests` | `class` | 3 | `YamaEngine.Tests/MaterialTests.cs` | 12 |
| `MecanimDepthTests` | `class` | 20 | `YamaEngine.Tests/MecanimDepthTests.cs` | 22 |
| `MeshTests` | `class` | 6 | `YamaEngine.Tests/MeshTests.cs` | 12 |
| `MicroClusterVisibilityTests` | `class` | 11 | `YamaEngine.Tests/MicroClusterVisibilityTests.cs` | 20 |
| `MontageNotifyTests` | `class` | 12 | `YamaEngine.Tests/MontageNotifyTests.cs` | 19 |
| `MovieRenderAndPngTests` | `class` | 28 | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 16 |
| `NavMeshBakingRealDepthTests` | `class` | 31 | `YamaEngine.Tests/NavMeshBakingRealDepthTests.cs` | 14 |
| `NavMeshQueryRealDepthTests` | `class` | 39 | `YamaEngine.Tests/NavMeshQueryRealDepthTests.cs` | 15 |
| `NavMeshQueryTests` | `class` | 28 | `YamaEngine.Tests/NavMeshQueryTests.cs` | 16 |
| `Navigation2DTests` | `class` | 18 | `YamaEngine.Tests/Navigation2DTests.cs` | 11 |
| `NetworkDepthTests` | `class` | 24 | `YamaEngine.Tests/NetworkDepthTests.cs` | 21 |
| `NetworkSessionManagerTests` | `class` | 9 | `YamaEngine.Tests/NetworkSessionManagerTests.cs` | 21 |
| `NetworkTests` | `class` | 15 | `YamaEngine.Tests/NetworkTests.cs` | 21 |
| `NetworkTransportIntegrationTests` | `class` | 3 | `YamaEngine.Tests/NetworkTransportIntegrationTests.cs` | 20 |
| `Node2DTests` | `class` | 11 | `YamaEngine.Tests/Node2DTests.cs` | 12 |
| `IntentLLMProvider` | `class` | 7 | `YamaEngine.Tests/NpcBrainTests.cs` | 17 |
| `NpcBrainTests` | `class` | 38 | `YamaEngine.Tests/NpcBrainTests.cs` | 39 |
| `NpcRoutineGeneratorTestAccess` | `class` | 1 | `YamaEngine.Tests/NpcBrainTests.cs` | 751 |
| `FailLLMProvider` | `class` | 5 | `YamaEngine.Tests/NpcBrainTests.cs` | 763 |
| `NpcBrainWiringTests` | `class` | 12 | `YamaEngine.Tests/NpcBrainWiringTests.cs` | 14 |
| `NpcPerceptionRenderLodTests` | `class` | 3 | `YamaEngine.Tests/NpcPerceptionRenderLodTests.cs` | 15 |
| `NpcRuntimeDeepTests` | `class` | 27 | `YamaEngine.Tests/NpcRuntimeDeepTests.cs` | 10 |
| `NpcRuntimeTests` | `class` | 23 | `YamaEngine.Tests/NpcRuntimeTests.cs` | 9 |
| `MockLLMProvider` | `class` | 7 | `YamaEngine.Tests/NpcTests.cs` | 14 |
| `NpcTests` | `class` | 13 | `YamaEngine.Tests/NpcTests.cs` | 42 |
| `ORCAAvoidanceTests` | `class` | 10 | `YamaEngine.Tests/ORCAAvoidanceTests.cs` | 15 |
| `PackageCrashReportingTests` | `class` | 5 | `YamaEngine.Tests/PackageCrashReportingTests.cs` | 19 |
| `Parallax2DTests` | `class` | 11 | `YamaEngine.Tests/Parallax2DTests.cs` | 13 |
| `PathTracerBVHTests` | `class` | 8 | `YamaEngine.Tests/PathTracerBVHTests.cs` | 15 |
| `PerceptionTests` | `class` | 4 | `YamaEngine.Tests/PerceptionTests.cs` | 12 |
| `PhysicsConstraintTests` | `class` | 3 | `YamaEngine.Tests/PhysicsConstraintTests.cs` | 11 |
| `PhysicsEmotionCrowdBridgeTests` | `class` | 6 | `YamaEngine.Tests/PhysicsEmotionCrowdBridgeTests.cs` | 13 |
| `PhysicsRealismTests` | `class` | 16 | `YamaEngine.Tests/PhysicsRealismTests.cs` | 15 |
| `PoseAssetTests` | `class` | 6 | `YamaEngine.Tests/PoseAssetTests.cs` | 18 |
| `PostProcessVolumeDepthTests` | `class` | 14 | `YamaEngine.Tests/PostProcessVolumeDepthTests.cs` | 17 |
| `PrefabTests` | `class` | 1 | `YamaEngine.Tests/PrefabTests.cs` | 12 |
| `ProjectSystemTests` | `class` | 2 | `YamaEngine.Tests/ProjectSystemTests.cs` | 12 |
| `RaycastShapeTests` | `class` | 6 | `YamaEngine.Tests/RaycastShapeTests.cs` | 14 |
| `RealityPhysicsAdvancedTests` | `class` | 13 | `YamaEngine.Tests/RealityPhysicsAdvancedTests.cs` | 10 |
| `RealityPhysicsEighteenthTests` | `class` | 10 | `YamaEngine.Tests/RealityPhysicsEighteenthTests.cs` | 13 |
| `RealityPhysicsEighthTests` | `class` | 10 | `YamaEngine.Tests/RealityPhysicsEighthTests.cs` | 11 |
| `RealityPhysicsEleventhTests` | `class` | 13 | `YamaEngine.Tests/RealityPhysicsEleventhTests.cs` | 10 |
| `RealityPhysicsFifteenthTests` | `class` | 14 | `YamaEngine.Tests/RealityPhysicsFifteenthTests.cs` | 11 |
| `RealityPhysicsFifthTests` | `class` | 12 | `YamaEngine.Tests/RealityPhysicsFifthTests.cs` | 10 |
| `RealityPhysicsFourteenthTests` | `class` | 13 | `YamaEngine.Tests/RealityPhysicsFourteenthTests.cs` | 10 |
| `RealityPhysicsFourthTests` | `class` | 14 | `YamaEngine.Tests/RealityPhysicsFourthTests.cs` | 11 |
| `RealityPhysicsSeventeenthTests` | `class` | 11 | `YamaEngine.Tests/RealityPhysicsSeventeenthTests.cs` | 12 |
| `RealityPhysicsSeventhTests` | `class` | 12 | `YamaEngine.Tests/RealityPhysicsSeventhTests.cs` | 11 |
| `RealityPhysicsSixteenthTests` | `class` | 12 | `YamaEngine.Tests/RealityPhysicsSixteenthTests.cs` | 11 |
| `RealityPhysicsSixthTests` | `class` | 12 | `YamaEngine.Tests/RealityPhysicsSixthTests.cs` | 11 |
| `RealityPhysicsTenthTests` | `class` | 14 | `YamaEngine.Tests/RealityPhysicsTenthTests.cs` | 10 |
| `RealityPhysicsTests` | `class` | 9 | `YamaEngine.Tests/RealityPhysicsTests.cs` | 10 |
| `RealityPhysicsThirdTests` | `class` | 14 | `YamaEngine.Tests/RealityPhysicsThirdTests.cs` | 11 |
| `RealityPhysicsThirteenthTests` | `class` | 14 | `YamaEngine.Tests/RealityPhysicsThirteenthTests.cs` | 10 |
| `RealityPhysicsTwelfthTests` | `class` | 12 | `YamaEngine.Tests/RealityPhysicsTwelfthTests.cs` | 10 |
| `RemoteInspectorTests` | `class` | 10 | `YamaEngine.Tests/RemoteInspectorTests.cs` | 15 |
| `RenderTests` | `class` | 40 | `YamaEngine.Tests/RenderTests.cs` | 15 |
| `ReplicationGraphTests` | `class` | 8 | `YamaEngine.Tests/ReplicationGraphTests.cs` | 21 |
| `RepoContractTests` | `class` | 37 | `YamaEngine.Tests/RepoContractTests.cs` | 23 |
| `ResourceSaverTests` | `class` | 20 | `YamaEngine.Tests/ResourceSaverTests.cs` | 11 |
| `ResourceTests` | `class` | 14 | `YamaEngine.Tests/ResourceTests.cs` | 12 |
| `RigidBody2DRotationTests` | `class` | 19 | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 10 |
| `RigidBody2DTests` | `class` | 15 | `YamaEngine.Tests/RigidBody2DTests.cs` | 10 |
| `RpcEndToEndTests` | `class` | 0 | `YamaEngine.Tests/RpcEndToEndTests.cs` | 18 |
| `RpcEchoTarget` | `class` | 17 | `YamaEngine.Tests/RpcEndToEndTests.cs` | 21 |
| `RuntimeInfrastructureTests` | `class` | 10 | `YamaEngine.Tests/RuntimeInfrastructureTests.cs` | 11 |
| `RuntimeRealismTests` | `class` | 1 | `YamaEngine.Tests/RuntimeRealismTests.cs` | 11 |
| `RuntimeTests` | `class` | 11 | `YamaEngine.Tests/RuntimeTests.cs` | 16 |
| `SceneObjectTests` | `class` | 0 | `YamaEngine.Tests/SceneObjectTests.cs` | 14 |
| `CounterComponent` | `class` | 49 | `YamaEngine.Tests/SceneObjectTests.cs` | 17 |
| `SceneTests` | `class` | 1 | `YamaEngine.Tests/SceneTests.cs` | 12 |
| `SceneTreeTests` | `class` | 41 | `YamaEngine.Tests/SceneTreeTests.cs` | 13 |
| `CountingSystem` | `class` | 6 | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 20 |
| `SceneWorldDepthTests` | `class` | 19 | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 30 |
| `ScriptAbiTests` | `class` | 16 | `YamaEngine.Tests/ScriptAbiTests.cs` | 11 |
| `SculptTests` | `class` | 3 | `YamaEngine.Tests/SculptTests.cs` | 11 |
| `SelfCheckTests` | `class` | 3 | `YamaEngine.Tests/SelfCheckTests.cs` | 11 |
| `ShaderCompileIntegrationTests` | `class` | 6 | `YamaEngine.Tests/ShaderCompileIntegrationTests.cs` | 21 |
| `ShaderGraphDepthTests` | `class` | 27 | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 22 |
| `ShaderMaterialTests` | `class` | 17 | `YamaEngine.Tests/ShaderMaterialTests.cs` | 10 |
| `ShurikenParticleDepthTests` | `class` | 30 | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 20 |
| `SimulationBridgeTests` | `class` | 12 | `YamaEngine.Tests/SimulationBridgeTests.cs` | 10 |
| `SkinningDepthTests` | `class` | 18 | `YamaEngine.Tests/SkinningDepthTests.cs` | 18 |
| `SpatialReasoningTests` | `class` | 11 | `YamaEngine.Tests/SpatialReasoningTests.cs` | 13 |
| `Sprite2DCameraTests` | `class` | 13 | `YamaEngine.Tests/Sprite2DCameraTests.cs` | 13 |
| `StandardShaderDepthTests` | `class` | 10 | `YamaEngine.Tests/StandardShaderDepthTests.cs` | 19 |
| `StreamingTests` | `class` | 22 | `YamaEngine.Tests/StreamingTests.cs` | 15 |
| `SubsystemCapabilityProbeTests` | `class` | 6 | `YamaEngine.Tests/SubsystemCapabilityProbeTests.cs` | 9 |
| `SubsystemExecutionDeepTests` | `class` | 40 | `YamaEngine.Tests/SubsystemExecutionDeepTests.cs` | 9 |
| `SubsystemExecutionPlanTests` | `class` | 11 | `YamaEngine.Tests/SubsystemExecutionPlanTests.cs` | 10 |
| `SubsystemExecutionSchedulerTests` | `class` | 5 | `YamaEngine.Tests/SubsystemExecutionSchedulerTests.cs` | 9 |
| `SubsystemRegistryTests` | `class` | 16 | `YamaEngine.Tests/SubsystemRegistryTests.cs` | 10 |
| `SwarmIntelligenceTests` | `class` | 6 | `YamaEngine.Tests/SwarmIntelligenceTests.cs` | 14 |
| `TacticalAnalysisTests` | `class` | 10 | `YamaEngine.Tests/TacticalAnalysisTests.cs` | 14 |
| `TerrainDepthTests` | `class` | 15 | `YamaEngine.Tests/TerrainDepthTests.cs` | 18 |
| `TestHelpers` | `class` | 7 | `YamaEngine.Tests/TestHelpers.cs` | 15 |
| `RuntimeCounterComponent` | `class` | 5 | `YamaEngine.Tests/TestHelpers.cs` | 95 |
| `RuntimeInputMoverComponent` | `class` | 7 | `YamaEngine.Tests/TestHelpers.cs` | 116 |
| `TrackingActor` | `class` | 6 | `YamaEngine.Tests/TestHelpers.cs` | 143 |
| `TrackingComponent` | `class` | 6 | `YamaEngine.Tests/TestHelpers.cs` | 154 |
| `TileMapAutotileTests` | `class` | 20 | `YamaEngine.Tests/TileMapAutotileTests.cs` | 10 |
| `TileMapDepthTests` | `class` | 15 | `YamaEngine.Tests/TileMapDepthTests.cs` | 17 |
| `TileMapTests` | `class` | 16 | `YamaEngine.Tests/TileMapTests.cs` | 11 |
| `TimerDepthTests` | `class` | 13 | `YamaEngine.Tests/TimerDepthTests.cs` | 9 |
| `TweenLifecycleTests` | `class` | 12 | `YamaEngine.Tests/TweenLifecycleTests.cs` | 11 |
| `TweenTests` | `class` | 11 | `YamaEngine.Tests/TweenTests.cs` | 11 |
| `UIControlsDepthTests` | `class` | 17 | `YamaEngine.Tests/UIControlsDepthTests.cs` | 23 |
| `UILayoutDepthTests` | `class` | 11 | `YamaEngine.Tests/UILayoutDepthTests.cs` | 10 |
| `UnityAssetBundleDepthTests` | `class` | 14 | `YamaEngine.Tests/UnityAssetBundleDepthTests.cs` | 11 |
| `UnityAssetDatabaseDepthTests` | `class` | 11 | `YamaEngine.Tests/UnityAssetDatabaseDepthTests.cs` | 11 |
| `UnityBuildPipelineDepthTests` | `class` | 19 | `YamaEngine.Tests/UnityBuildPipelineDepthTests.cs` | 11 |
| `UnityBundleVersionDepthTests` | `class` | 11 | `YamaEngine.Tests/UnityBundleVersionDepthTests.cs` | 11 |
| `UnityColorGradingDepthTests` | `class` | 24 | `YamaEngine.Tests/UnityColorGradingDepthTests.cs` | 12 |
| `UnityCoroutineYieldDepthTests` | `class` | 20 | `YamaEngine.Tests/UnityCoroutineYieldDepthTests.cs` | 12 |
| `UnityEditorSerializationDepthTests` | `class` | 11 | `YamaEngine.Tests/UnityEditorSerializationDepthTests.cs` | 10 |
| `UnityLightingDepthTests` | `class` | 10 | `YamaEngine.Tests/UnityLightingDepthTests.cs` | 12 |
| `UnityPackageVersionDepthTests` | `class` | 22 | `YamaEngine.Tests/UnityPackageVersionDepthTests.cs` | 10 |
| `UnityPhysicsDepthTests` | `class` | 24 | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 12 |
| `UnityPostProcessDepthTests` | `class` | 16 | `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 13 |
| `UnityReflectionProbeDepthTests` | `class` | 7 | `YamaEngine.Tests/UnityReflectionProbeDepthTests.cs` | 11 |
| `UnitySceneManagerDepthTests` | `class` | 21 | `YamaEngine.Tests/UnitySceneManagerDepthTests.cs` | 10 |
| `UtilityAIAndPathSmootherTests` | `class` | 19 | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 15 |
| `VFXTests` | `class` | 6 | `YamaEngine.Tests/VFXTests.cs` | 13 |
| `VisualBlueprintRuntimeTests` | `class` | 8 | `YamaEngine.Tests/VisualBlueprintRuntimeTests.cs` | 22 |
| `VulkanBackendTests` | `class` | 16 | `YamaEngine.Tests/VulkanBackendTests.cs` | 17 |
| `XunitAdapter` | `class` | 2 | `YamaEngine.Tests/XunitAdapter.cs` | 18 |
| `YSortTests` | `class` | 5 | `YamaEngine.Tests/YSortTests.cs` | 12 |
| `YamaLanguageProfileTests` | `class` | 12 | `YamaEngine.Tests/YamaLanguageProfileTests.cs` | 16 |
| `YamaScriptBindingLoaderTests` | `class` | 19 | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 14 |
| `YamaScriptBindingTests` | `class` | 18 | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 15 |
| `YamaScriptHostTests` | `class` | 32 | `YamaEngine.Tests/YamaScriptHostTests.cs` | 19 |
