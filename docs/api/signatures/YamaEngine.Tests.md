# 签名倒排索引 · `YamaEngine.Tests`

> 3522 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 3522 |
| 不同成员名 | 3355 |
| 涉及类型 | 243 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Accum` | `CelFSMDepthTests` | `float Accum` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 17 |
| `AlignToByte` | `AudioRealDecoderTests` | `void AlignToByte()` | `YamaEngine.Tests/AudioRealDecoderTests.cs` | 472 |
| `AllEntriesWellFormed` | `Gap` | `static bool AllEntriesWellFormed()` | `YamaEngine.Tests/KnownLimitations.cs` | 54 |
| `AllTestCases` | `XunitAdapter` | `static IEnumerable<object[]> AllTestCases()` | `YamaEngine.Tests/XunitAdapter.cs` | 20 |
| `AllocatedBytes` | `RenderTests` | `override ulong AllocatedBytes` | `YamaEngine.Tests/RenderTests.cs` | 790 |
| `AnimationClipSamplesBoneKeyframes` | `AnimationTests` | `void AnimationClipSamplesBoneKeyframes()` | `YamaEngine/Testing/AnimationTests.cs` | 83 |
| `AnimatorCrossFadesBetweenStates` | `AnimationTests` | `void AnimatorCrossFadesBetweenStates()` | `YamaEngine/Testing/AnimationTests.cs` | 100 |
| `Apply` | `NpcRuntimeDeepTests` | `bool Apply(NpcRtCommand c)` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 119 |
| `ApplyDamage` | `RpcEchoTarget` | `void ApplyDamage(int amount)` | `YamaEngine.Tests/RpcEndToEndTests.cs` | 30 |
| `AssertTrue` | `TestHelpers` | `static void AssertTrue(bool condition, string message)` | `YamaEngine.Tests/TestHelpers.cs` | 26 |
| `AssetDependencyGraphReportsMissingReferences` | `AssetTests` | `void AssetDependencyGraphReportsMissingReferences()` | `YamaEngine/Testing/AssetTests.cs` | 114 |
| `AssetDependencyGraphTracksSceneAndPrefabReferences` | `AssetTests` | `void AssetDependencyGraphTracksSceneAndPrefabReferences()` | `YamaEngine/Testing/AssetTests.cs` | 71 |
| `AssetImportCreatesStableMeta` | `AssetTests` | `void AssetImportCreatesStableMeta()` | `YamaEngine/Testing/AssetTests.cs` | 42 |
| `Awake` | `CounterComponent` | `override void Awake()` | `YamaEngine.Tests/SceneObjectTests.cs` | 20 |
| `Awake` | `SceneTreeTests` | `override void Awake()` | `YamaEngine.Tests/SceneTreeTests.cs` | 25 |
| `Awake` | `SceneTreeTests` | `override void Awake()` | `YamaEngine.Tests/SceneTreeTests.cs` | 48 |
| `AwakeCalls` | `CounterComponent` | `int EnableCalls, DisableCalls, UpdateCalls, AwakeCalls` | `YamaEngine.Tests/SceneObjectTests.cs` | 19 |
| `Begin` | `MontageNotifyTests` | `override void Begin(YamaEngine.Animation.Montage.AnimNotifyContext ctx)` | `YamaEngine.Tests/MontageNotifyTests.cs` | 179 |
| `BeginCount` | `MontageNotifyTests` | `int BeginCount` | `YamaEngine.Tests/MontageNotifyTests.cs` | 177 |
| `BeginPlayCount` | `GameFrameworkWiringTests` | `int BeginPlayCount` | `YamaEngine.Tests/GameFrameworkWiringTests.cs` | 22 |
| `BeginPlayCount` | `TrackingActor` | `int BeginPlayCount` | `YamaEngine/Testing/GameplayTests.cs` | 118 |
| `BeginPlayCount` | `TrackingActor` | `int BeginPlayCount` | `YamaEngine.Tests/TestHelpers.cs` | 145 |
| `BeginPlayCount` | `TrackingComponent` | `int BeginPlayCount` | `YamaEngine/Testing/GameplayTests.cs` | 129 |
| `BeginPlayCount` | `TrackingComponent` | `int BeginPlayCount` | `YamaEngine.Tests/TestHelpers.cs` | 156 |
| `BuildPipelineCookCopiesAssets` | `BuildTests` | `void BuildPipelineCookCopiesAssets()` | `YamaEngine/Testing/BuildTests.cs` | 83 |
| `BuildPipelineExportsPlayableDemoLayout` | `BuildTests` | `void BuildPipelineExportsPlayableDemoLayout()` | `YamaEngine/Testing/BuildTests.cs` | 13 |
| `BuildPipelineWritesBuildReport` | `BuildTests` | `void BuildPipelineWritesBuildReport()` | `YamaEngine/Testing/BuildTests.cs` | 44 |
| `ByteCount` | `AudioRealDecoderTests` | `int ByteCount` | `YamaEngine.Tests/AudioRealDecoderTests.cs` | 485 |
| `ChatAsync` | `FailLLMProvider` | `Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine.Tests/NpcBrainTests.cs` | 767 |
| `ChatAsync` | `IntentLLMProvider` | `Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine.Tests/NpcBrainTests.cs` | 23 |
| `ChatAsync` | `MockLLMProvider` | `Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine.Tests/NpcTests.cs` | 20 |
| `CloseAsync` | `AiNpcIntegrationTests` | `Task CloseAsync(CancellationToken ct)` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 440 |
| `CompleteAsync` | `FailLLMProvider` | `Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine.Tests/NpcBrainTests.cs` | 770 |
| `CompleteAsync` | `IntentLLMProvider` | `Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine.Tests/NpcBrainTests.cs` | 26 |
| `CompleteAsync` | `MockLLMProvider` | `Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine.Tests/NpcTests.cs` | 29 |
| `CompleteReply` | `IntentLLMProvider` | `string CompleteReply` | `YamaEngine.Tests/NpcBrainTests.cs` | 20 |
| `ComponentAddAndGet` | `EcsTests` | `void ComponentAddAndGet()` | `YamaEngine/Testing/EcsTests.cs` | 21 |
| `ComponentQuery` | `EcsTests` | `void ComponentQuery()` | `YamaEngine/Testing/EcsTests.cs` | 31 |
| `ComponentSerialization` | `AssetTests` | `void ComponentSerialization()` | `YamaEngine/Testing/AssetTests.cs` | 34 |
| `ConnectAsync` | `AiNpcIntegrationTests` | `Task ConnectAsync(Uri uri, CancellationToken ct)` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 422 |
| `Count` | `Gap` | `static int Count` | `YamaEngine.Tests/KnownLimitations.cs` | 46 |
| `CpuSkinningDeformsMeshWithPose` | `AnimationTests` | `void CpuSkinningDeformsMeshWithPose()` | `YamaEngine/Testing/AnimationTests.cs` | 67 |
| `CreateSculptPlane` | `TestHelpers` | `static EditableMesh CreateSculptPlane()` | `YamaEngine.Tests/TestHelpers.cs` | 59 |
| `CurrentState` | `RenderTests` | `override RHIResourceState CurrentState` | `YamaEngine.Tests/RenderTests.cs` | 788 |
| `Damage` | `TestSwordData` | `float Damage` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 25 |
| `DamageApplied` | `RpcEchoTarget` | `int DamageApplied` | `YamaEngine.Tests/RpcEndToEndTests.cs` | 23 |
| `Description` | `PlainData` | `string Description` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 32 |
| `DestroyCalls` | `RepoContractTests` | `int DestroyCalls` | `YamaEngine.Tests/RepoContractTests.cs` | 809 |
| `DestroyCalls` | `SceneTreeTests` | `int AwakeCalls, StartCalls, EnableCalls, DisableCalls, UpdateCalls, DestroyCalls` | `YamaEngine.Tests/SceneTreeTests.cs` | 22 |
| `DestroyCalls` | `YamaScriptHostTests` | `int DestroyCalls` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 396 |
| `Destroyed` | `CountingSystem` | `bool Created, Destroyed` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 24 |
| `Dispose` | `RenderTests` | `override void Dispose()` | `YamaEngine.Tests/RenderTests.cs` | 791 |
| `Dispose` | `ResourceTests` | `void Dispose()` | `YamaEngine.Tests/ResourceTests.cs` | 22 |
| `DisposeAsync` | `AiNpcIntegrationTests` | `ValueTask DisposeAsync()` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 447 |
| `Disposed` | `ResourceTests` | `bool Disposed` | `YamaEngine.Tests/ResourceTests.cs` | 21 |
| `EditableMeshCubeSaveLoadRoundtrip` | `ModelingTests` | `void EditableMeshCubeSaveLoadRoundtrip()` | `YamaEngine/Testing/ModelingTests.cs` | 12 |
| `EditorCommandStackUndoRedoCreateAndDelete` | `EditorTests` | `void EditorCommandStackUndoRedoCreateAndDelete()` | `YamaEngine/Testing/EditorTests.cs` | 12 |
| `EditorCommandStackUndoRedoMoveAndPropertyEdit` | `EditorTests` | `void EditorCommandStackUndoRedoMoveAndPropertyEdit()` | `YamaEngine/Testing/EditorTests.cs` | 51 |
| `EmbedAsync` | `FailLLMProvider` | `Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine.Tests/NpcBrainTests.cs` | 773 |
| `EmbedAsync` | `IntentLLMProvider` | `Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine.Tests/NpcBrainTests.cs` | 32 |
| `EmbedAsync` | `MockLLMProvider` | `Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine.Tests/NpcTests.cs` | 32 |
| `EmptySceneRoundtrip` | `SceneTests` | `void EmptySceneRoundtrip()` | `YamaEngine/Testing/SceneTests.cs` | 102 |
| `Enchantments` | `TestSwordData` | `List<string> Enchantments` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 26 |
| `Encode` | `AudioRealDecoderTests` | `static byte[] Encode(int[][] channels, int sampleRate, int bps, FlacStereoMode mode)` | `YamaEngine.Tests/AudioRealDecoderTests.cs` | 207 |
| `End` | `MontageNotifyTests` | `override void End(YamaEngine.Animation.Montage.AnimNotifyContext ctx)` | `YamaEngine.Tests/MontageNotifyTests.cs` | 180 |
| `EndCount` | `MontageNotifyTests` | `int EndCount` | `YamaEngine.Tests/MontageNotifyTests.cs` | 178 |
| `EndPlayCount` | `GameFrameworkWiringTests` | `int EndPlayCount` | `YamaEngine.Tests/GameFrameworkWiringTests.cs` | 24 |
| `EndPlayCount` | `TrackingActor` | `int EndPlayCount` | `YamaEngine/Testing/GameplayTests.cs` | 120 |
| `EndPlayCount` | `TrackingActor` | `int EndPlayCount` | `YamaEngine.Tests/TestHelpers.cs` | 147 |
| `EndPlayCount` | `TrackingComponent` | `int EndPlayCount` | `YamaEngine/Testing/GameplayTests.cs` | 131 |
| `EndPlayCount` | `TrackingComponent` | `int EndPlayCount` | `YamaEngine.Tests/TestHelpers.cs` | 158 |
| `EngineDiagnosticsFindsMissingProjectFilesAndSceneReferences` | `DiagnosticsTests` | `void EngineDiagnosticsFindsMissingProjectFilesAndSceneReferences()` | `YamaEngine/Testing/DiagnosticsTests.cs` | 50 |
| `EngineDiagnosticsReportsHealthyProject` | `DiagnosticsTests` | `void EngineDiagnosticsReportsHealthyProject()` | `YamaEngine/Testing/DiagnosticsTests.cs` | 12 |
| `Enter` | `CelStateTreeDepthTests` | `override void Enter(StateTreeContext ctx)` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 34 |
| `EntityCreation` | `EcsTests` | `void EntityCreation()` | `YamaEngine/Testing/EcsTests.cs` | 13 |
| `Evaluate` | `CelStateTreeDepthTests` | `override bool Evaluate(StateTreeContext ctx)` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 43 |
| `Evaluate` | `CelStateTreeDepthTests` | `override bool Evaluate(StateTreeContext ctx)` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 50 |
| `EvidenceRun` | `Gap` | `string EvidenceRun` | `YamaEngine.Tests/KnownLimitations.cs` | 30 |
| `Exception` | `TestHelpers` | `static void AssertThrows<TEx>(Action action, string message) where TEx : Exception` | `YamaEngine.Tests/TestHelpers.cs` | 42 |
| `Execute` | `CelBehaviorTreeV2DepthTests` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 148 |
| `Execute` | `JobsTests` | `void Execute()` | `YamaEngine.Tests/JobsTests.cs` | 169 |
| `Exists` | `GodotResourceLoaderTests` | `bool Exists(string path)` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 31 |
| `Exists` | `GodotResourceLoaderTests` | `bool Exists(string path)` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 41 |
| `Exists` | `ResourceSaverTests` | `bool Exists(string path)` | `YamaEngine.Tests/ResourceSaverTests.cs` | 41 |
| `Exists` | `ResourceSaverTests` | `bool Exists(string path)` | `YamaEngine.Tests/ResourceSaverTests.cs` | 54 |
| `Exit` | `CelStateTreeDepthTests` | `override void Exit(StateTreeContext ctx, EStateTreeRunStatus status)` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 36 |
| `ExitCount` | `CelFSMDepthTests` | `int EnterCount, UpdateCount, ExitCount` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 16 |
| `FakeKimodoSource` | `AiNpcIntegrationTests` | `FakeKimodoSource(KimodoMotionResponse motion)` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 386 |
| `FalseCondition` | `CelStateTreeDepthTests` | `FalseCondition()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 49 |
| `FindNearestWalkable` | `SpatialReasoningTests` | `Vector3 FindNearestWalkable(Vector3 pos, float maxDist = 10f)` | `YamaEngine.Tests/SpatialReasoningTests.cs` | 34 |
| `FindNearestWalkable` | `TacticalAnalysisTests` | `Vector3 FindNearestWalkable(Vector3 pos, float maxDist = 10f)` | `YamaEngine.Tests/TacticalAnalysisTests.cs` | 26 |
| `Fire` | `MontageNotifyTests` | `override void Fire(YamaEngine.Animation.Montage.AnimNotifyContext ctx)` | `YamaEngine.Tests/MontageNotifyTests.cs` | 172 |
| `FireCount` | `MontageNotifyTests` | `int FireCount` | `YamaEngine.Tests/MontageNotifyTests.cs` | 171 |
| `FixPath` | `Gap` | `string FixPath` | `YamaEngine.Tests/KnownLimitations.cs` | 29 |
| `Flag` | `CelFSMDepthTests` | `bool Flag` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 15 |
| `FromDictionary` | `TestRow` | `override void FromDictionary(System.Collections.Generic.Dictionary<string, string> fields)` | `YamaEngine.Tests/DataTableDepthTests.cs` | 110 |
| `GameplayActorLifecycleAndComponentTick` | `GameplayTests` | `void GameplayActorLifecycleAndComponentTick()` | `YamaEngine/Testing/GameplayTests.cs` | 12 |
| `GameplayWorldDestroysActorAndStopsTicking` | `GameplayTests` | `void GameplayWorldDestroysActorAndStopsTicking()` | `YamaEngine/Testing/GameplayTests.cs` | 97 |
| `GameplayWorldSpawnsDefaultPlayerAndScoresMatch` | `GameplayTests` | `void GameplayWorldSpawnsDefaultPlayerAndScoresMatch()` | `YamaEngine/Testing/GameplayTests.cs` | 71 |
| `Gaps` | `Gap` | `static IReadOnlyList<Gap> Gaps` | `YamaEngine.Tests/KnownLimitations.cs` | 45 |
| `GenerateAsync` | `AiNpcIntegrationTests` | `Task<KimodoMotionResponse> GenerateAsync(KimodoGenerateRequest request, CancellationToken ct = default)` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 391 |
| `GetGroundHeight` | `SpatialReasoningTests` | `float GetGroundHeight(Vector3 pos)` | `YamaEngine.Tests/SpatialReasoningTests.cs` | 33 |
| `GetGroundHeight` | `TacticalAnalysisTests` | `float GetGroundHeight(Vector3 pos)` | `YamaEngine.Tests/TacticalAnalysisTests.cs` | 25 |
| `GlobalFailures` | `TestHelpers` | `static int GlobalFailures = 0` | `YamaEngine.Tests/TestHelpers.cs` | 22 |
| `Health` | `JsonPayload` | `int Health` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 27 |
| `Health` | `UnityEditorSerializationDepthTests` | `float Health = 100f` | `ci/quarantine-tests/UnityEditorSerializationDepthTests.cs` | 127 |
| `HealthAsync` | `AiNpcIntegrationTests` | `Task<KimodoHealthResponse> HealthAsync(CancellationToken ct = default)` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 388 |
| `Heuristic` | `NpcRoutineGeneratorTestAccess` | `static NpcSchedule Heuristic(NpcCharacter npc)` | `YamaEngine.Tests/NpcBrainTests.cs` | 753 |
| `Id` | `CsvRow` | `int Id` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 20 |
| `Id` | `Gap` | `string Id` | `YamaEngine.Tests/KnownLimitations.cs` | 25 |
| `Id` | `ResourceTests` | `int Id` | `YamaEngine.Tests/ResourceTests.cs` | 20 |
| `InputUpdateCount` | `RuntimeInputMoverComponent` | `int InputUpdateCount` | `YamaEngine.Tests/TestHelpers.cs` | 121 |
| `IsBlocked` | `SpatialReasoningTests` | `bool IsBlocked(Vector3 from, Vector3 to)` | `YamaEngine.Tests/SpatialReasoningTests.cs` | 23 |
| `IsBlocked` | `TacticalAnalysisTests` | `bool IsBlocked(Vector3 from, Vector3 to)` | `YamaEngine.Tests/TacticalAnalysisTests.cs` | 22 |
| `IsComplete` | `AIControllerDepthTests` | `override bool IsComplete(AIController controller)` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 252 |
| `IsConnected` | `AiNpcIntegrationTests` | `bool IsConnected` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 418 |
| `IsSkipped` | `Gap` | `static bool IsSkipped(string? typeName, string methodName)` | `YamaEngine.Tests/KnownLimitations.cs` | 48 |
| `IsWalkable` | `SpatialReasoningTests` | `bool IsWalkable(Vector3 pos)` | `YamaEngine.Tests/SpatialReasoningTests.cs` | 31 |
| `IsWalkable` | `TacticalAnalysisTests` | `bool IsWalkable(Vector3 pos)` | `YamaEngine.Tests/TacticalAnalysisTests.cs` | 23 |
| `KeepWaiting` | `UnityCoroutineYieldDepthTests` | `override bool KeepWaiting` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 75 |
| `LODGeneration` | `RenderTests` | `void LODGeneration()` | `YamaEngine/Testing/RenderTests.cs` | 26 |
| `LambdaIJob` | `JobsTests` | `LambdaIJob(Action action)` | `YamaEngine.Tests/JobsTests.cs` | 168 |
| `LastConversation` | `MockLLMProvider` | `LLMConversation? LastConversation` | `YamaEngine.Tests/NpcTests.cs` | 18 |
| `LastDt` | `CountingSystem` | `float LastDt` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 23 |
| `LastDt` | `SceneTreeTests` | `float LastDt` | `YamaEngine.Tests/SceneTreeTests.cs` | 23 |
| `LastDt` | `SceneTreeTests` | `float LastDt` | `YamaEngine.Tests/SceneTreeTests.cs` | 45 |
| `LastMessage` | `RpcEchoTarget` | `string? LastMessage` | `YamaEngine.Tests/RpcEndToEndTests.cs` | 24 |
| `LastMovement` | `RuntimeInputMoverComponent` | `Vector2 LastMovement` | `YamaEngine.Tests/TestHelpers.cs` | 123 |
| `LastPosition` | `RpcEchoTarget` | `Vector3 LastPosition` | `YamaEngine.Tests/RpcEndToEndTests.cs` | 26 |
| `LastPrompt` | `IntentLLMProvider` | `string? LastPrompt` | `YamaEngine.Tests/NpcBrainTests.cs` | 21 |
| `LastRequestBody` | `AiNpcIntegrationTests` | `string LastRequestBody` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 399 |
| `LastRequestUri` | `AiNpcIntegrationTests` | `Uri? LastRequestUri` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 398 |
| `LastValue` | `RpcEchoTarget` | `float LastValue` | `YamaEngine.Tests/RpcEndToEndTests.cs` | 25 |
| `Lcg` | `AudioRealDecoderTests` | `Lcg(uint seed)` | `YamaEngine.Tests/AudioRealDecoderTests.cs` | 193 |
| `Level` | `PlainData` | `int Level` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 31 |
| `Load` | `GodotResourceLoaderTests` | `Resource Load(string path, GodotResourceLoader loader)` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 32 |
| `Load` | `GodotResourceLoaderTests` | `Resource Load(string path, GodotResourceLoader loader)` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 42 |
| `Load` | `ResourceSaverTests` | `Resource Load(string path, GodotResourceLoader loader)` | `YamaEngine.Tests/ResourceSaverTests.cs` | 42 |
| `Load` | `ResourceSaverTests` | `Resource Load(string path, GodotResourceLoader loader)` | `YamaEngine.Tests/ResourceSaverTests.cs` | 55 |
| `Mark` | `CelFSMDepthTests` | `void Mark(string s)` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 19 |
| `MaterialGraphDetectsCyclesAndMissingMaster` | `MaterialTests` | `void MaterialGraphDetectsCyclesAndMissingMaster()` | `YamaEngine/Testing/MaterialTests.cs` | 70 |
| `MaterialGraphEvaluatesPbrPreviewAndRoundtrips` | `MaterialTests` | `void MaterialGraphEvaluatesPbrPreviewAndRoundtrips()` | `YamaEngine/Testing/MaterialTests.cs` | 39 |
| `MatrixMultiply` | `MathTests` | `void MatrixMultiply()` | `YamaEngine/Testing/MathTests.cs` | 53 |
| `Measured` | `Gap` | `string Measured` | `YamaEngine.Tests/KnownLimitations.cs` | 27 |
| `MeshBooleanUnion` | `RenderTests` | `void MeshBooleanUnion()` | `YamaEngine/Testing/RenderTests.cs` | 41 |
| `MeshCreation` | `RenderTests` | `void MeshCreation()` | `YamaEngine/Testing/RenderTests.cs` | 13 |
| `MeshEditBevelEdgeChamfersTriangle` | `ModelingTests` | `void MeshEditBevelEdgeChamfersTriangle()` | `YamaEngine/Testing/ModelingTests.cs` | 66 |
| `MeshEditExtrudeFaceCreatesCapAndSideWalls` | `ModelingTests` | `void MeshEditExtrudeFaceCreatesCapAndSideWalls()` | `YamaEngine/Testing/ModelingTests.cs` | 37 |
| `MeshEditInsetFaceShrinksRingTowardsCentroid` | `ModelingTests` | `void MeshEditInsetFaceShrinksRingTowardsCentroid()` | `YamaEngine/Testing/ModelingTests.cs` | 52 |
| `MeshEditLoopCutSplitsSharedEdge` | `ModelingTests` | `void MeshEditLoopCutSplitsSharedEdge()` | `YamaEngine/Testing/ModelingTests.cs` | 99 |
| `MeshLODLevels` | `RenderTests` | `void MeshLODLevels()` | `YamaEngine/Testing/RenderTests.cs` | 61 |
| `Name` | `CsvRow` | `string Name` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 21 |
| `Name` | `RenderTests` | `override string Name` | `YamaEngine.Tests/RenderTests.cs` | 789 |
| `Name` | `RuntimeCounterComponent` | `string Name` | `YamaEngine.Tests/TestHelpers.cs` | 99 |
| `Name` | `RuntimeInputMoverComponent` | `string Name` | `YamaEngine.Tests/TestHelpers.cs` | 120 |
| `Name` | `RuntimeTests` | `string Name` | `YamaEngine/Testing/RuntimeTests.cs` | 134 |
| `Name` | `TestRow` | `string Name` | `YamaEngine.Tests/DataTableDepthTests.cs` | 108 |
| `Next` | `AudioRealDecoderTests` | `int Next(int lo, int hi)` | `YamaEngine.Tests/AudioRealDecoderTests.cs` | 194 |
| `NullRenderDeviceExecutesCompiledRenderGraph` | `RenderTests` | `void NullRenderDeviceExecutesCompiledRenderGraph()` | `YamaEngine/Testing/RenderTests.cs` | 180 |
| `NullRenderDeviceReturnsFrameStats` | `RenderTests` | `void NullRenderDeviceReturnsFrameStats()` | `YamaEngine/Testing/RenderTests.cs` | 114 |
| `OnAbort` | `CelBehaviorTreeV2DepthTests` | `override void OnAbort(BTContext context)` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 154 |
| `OnBeginPlay` | `GameFrameworkWiringTests` | `override void OnBeginPlay()` | `YamaEngine.Tests/GameFrameworkWiringTests.cs` | 26 |
| `OnBeginPlay` | `TrackingActor` | `override void OnBeginPlay()` | `YamaEngine/Testing/GameplayTests.cs` | 122 |
| `OnBeginPlay` | `TrackingActor` | `override void OnBeginPlay()` | `YamaEngine.Tests/TestHelpers.cs` | 149 |
| `OnBeginPlay` | `TrackingComponent` | `override void OnBeginPlay()` | `YamaEngine/Testing/GameplayTests.cs` | 134 |
| `OnBeginPlay` | `TrackingComponent` | `override void OnBeginPlay()` | `YamaEngine.Tests/TestHelpers.cs` | 160 |
| `OnCreate` | `CountingSystem` | `override void OnCreate()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 25 |
| `OnDestroy` | `CountingSystem` | `override void OnDestroy()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 26 |
| `OnDestroy` | `RepoContractTests` | `void OnDestroy()` | `YamaEngine.Tests/RepoContractTests.cs` | 751 |
| `OnDestroy` | `RepoContractTests` | `void OnDestroy()` | `YamaEngine.Tests/RepoContractTests.cs` | 813 |
| `OnDestroy` | `SceneTreeTests` | `override void OnDestroy()` | `YamaEngine.Tests/SceneTreeTests.cs` | 30 |
| `OnDestroy` | `SceneTreeTests` | `override void OnDestroy()` | `YamaEngine.Tests/SceneTreeTests.cs` | 53 |
| `OnDestroy` | `ScriptAbiTests` | `void OnDestroy()` | `YamaEngine.Tests/ScriptAbiTests.cs` | 127 |
| `OnDestroy` | `ScriptAbiTests` | `void OnDestroy()` | `YamaEngine.Tests/ScriptAbiTests.cs` | 135 |
| `OnDestroy` | `YamaScriptBindingLoaderTests` | `void OnDestroy()` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 321 |
| `OnDestroy` | `YamaScriptBindingTests` | `void OnDestroy()` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 295 |
| `OnDestroy` | `YamaScriptHostTests` | `void OnDestroy()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 402 |
| `OnDestroy` | `YamaScriptHostTests` | `void OnDestroy()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 411 |
| `OnDestroyCalls` | `SceneTreeTests` | `int UpdateCalls, OnDestroyCalls` | `YamaEngine.Tests/SceneTreeTests.cs` | 44 |
| `OnDisable` | `CounterComponent` | `override void OnDisable()` | `YamaEngine.Tests/SceneObjectTests.cs` | 22 |
| `OnDisable` | `SceneTreeTests` | `override void OnDisable()` | `YamaEngine.Tests/SceneTreeTests.cs` | 28 |
| `OnDisable` | `SceneTreeTests` | `override void OnDisable()` | `YamaEngine.Tests/SceneTreeTests.cs` | 51 |
| `OnEnable` | `CounterComponent` | `override void OnEnable()` | `YamaEngine.Tests/SceneObjectTests.cs` | 21 |
| `OnEnable` | `SceneTreeTests` | `override void OnEnable()` | `YamaEngine.Tests/SceneTreeTests.cs` | 27 |
| `OnEnable` | `SceneTreeTests` | `override void OnEnable()` | `YamaEngine.Tests/SceneTreeTests.cs` | 50 |
| `OnEndPlay` | `GameFrameworkWiringTests` | `override void OnEndPlay()` | `YamaEngine.Tests/GameFrameworkWiringTests.cs` | 28 |
| `OnEndPlay` | `TrackingActor` | `override void OnEndPlay()` | `YamaEngine/Testing/GameplayTests.cs` | 124 |
| `OnEndPlay` | `TrackingActor` | `override void OnEndPlay()` | `YamaEngine.Tests/TestHelpers.cs` | 151 |
| `OnEndPlay` | `TrackingComponent` | `override void OnEndPlay()` | `YamaEngine/Testing/GameplayTests.cs` | 139 |
| `OnEndPlay` | `TrackingComponent` | `override void OnEndPlay()` | `YamaEngine.Tests/TestHelpers.cs` | 162 |
| `OnPhysics` | `RepoContractTests` | `void OnPhysics(double deltaSeconds)` | `YamaEngine.Tests/RepoContractTests.cs` | 750 |
| `OnPhysics` | `RepoContractTests` | `void OnPhysics(double deltaSeconds)` | `YamaEngine.Tests/RepoContractTests.cs` | 812 |
| `OnPhysics` | `ScriptAbiTests` | `void OnPhysics(double deltaSeconds)` | `YamaEngine.Tests/ScriptAbiTests.cs` | 126 |
| `OnPhysics` | `ScriptAbiTests` | `void OnPhysics(double deltaSeconds)` | `YamaEngine.Tests/ScriptAbiTests.cs` | 134 |
| `OnPhysics` | `YamaScriptBindingLoaderTests` | `void OnPhysics(double deltaSeconds)` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 320 |
| `OnPhysics` | `YamaScriptBindingTests` | `void OnPhysics(double deltaSeconds)` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 294 |
| `OnPhysics` | `YamaScriptHostTests` | `void OnPhysics(double deltaSeconds)` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 400 |
| `OnPhysics` | `YamaScriptHostTests` | `void OnPhysics(double deltaSeconds)` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 410 |
| `OnProcess` | `RepoContractTests` | `void OnProcess(double deltaSeconds)` | `YamaEngine.Tests/RepoContractTests.cs` | 749 |
| `OnProcess` | `RepoContractTests` | `void OnProcess(double deltaSeconds)` | `YamaEngine.Tests/RepoContractTests.cs` | 811 |
| `OnProcess` | `ScriptAbiTests` | `void OnProcess(double deltaSeconds)` | `YamaEngine.Tests/ScriptAbiTests.cs` | 125 |
| `OnProcess` | `ScriptAbiTests` | `void OnProcess(double deltaSeconds)` | `YamaEngine.Tests/ScriptAbiTests.cs` | 133 |
| `OnProcess` | `YamaScriptBindingLoaderTests` | `void OnProcess(double deltaSeconds)` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 319 |
| `OnProcess` | `YamaScriptBindingTests` | `void OnProcess(double deltaSeconds)` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 293 |
| `OnProcess` | `YamaScriptHostTests` | `void OnProcess(double deltaSeconds)` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 399 |
| `OnProcess` | `YamaScriptHostTests` | `void OnProcess(double deltaSeconds)` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 408 |
| `OnReady` | `RepoContractTests` | `void OnReady()` | `YamaEngine.Tests/RepoContractTests.cs` | 748 |
| `OnReady` | `RepoContractTests` | `void OnReady()` | `YamaEngine.Tests/RepoContractTests.cs` | 810 |
| `OnReady` | `ScriptAbiTests` | `void OnReady()` | `YamaEngine.Tests/ScriptAbiTests.cs` | 124 |
| `OnReady` | `ScriptAbiTests` | `void OnReady()` | `YamaEngine.Tests/ScriptAbiTests.cs` | 132 |
| `OnReady` | `YamaScriptBindingLoaderTests` | `void OnReady()` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 318 |
| `OnReady` | `YamaScriptBindingTests` | `void OnReady()` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 292 |
| `OnReady` | `YamaScriptHostTests` | `void OnReady()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 398 |
| `OnReady` | `YamaScriptHostTests` | `void OnReady()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 407 |
| `OnTick` | `GameFrameworkWiringTests` | `override void OnTick(float deltaTime)` | `YamaEngine.Tests/GameFrameworkWiringTests.cs` | 27 |
| `OnTick` | `GameFrameworkWiringTests` | `override void OnTick(float deltaTime)` | `YamaEngine.Tests/GameFrameworkWiringTests.cs` | 36 |
| `OnTick` | `TrackingActor` | `override void OnTick(float deltaTime)` | `YamaEngine/Testing/GameplayTests.cs` | 123 |
| `OnTick` | `TrackingActor` | `override void OnTick(float deltaTime)` | `YamaEngine.Tests/TestHelpers.cs` | 150 |
| `OnTick` | `TrackingComponent` | `override void OnTick(float deltaTime)` | `YamaEngine/Testing/GameplayTests.cs` | 135 |
| `OnTick` | `TrackingComponent` | `override void OnTick(float deltaTime)` | `YamaEngine.Tests/TestHelpers.cs` | 161 |
| `OnUpdate` | `CountingSystem` | `override void OnUpdate(float dt)` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 27 |
| `OnUpdate` | `TestTag` | `override void OnUpdate(float dt)` | `YamaEngine.Tests/ECSTests.cs` | 32 |
| `OrderComponent` | `SceneTreeTests` | `OrderComponent(string name)` | `YamaEngine.Tests/SceneTreeTests.cs` | 47 |
| `OrderRecordingSystem` | `TestTag` | `OrderRecordingSystem(string name, List<string> order)` | `YamaEngine.Tests/ECSTests.cs` | 26 |
| `PatchByte` | `AudioRealDecoderTests` | `void PatchByte(int index, byte value)` | `YamaEngine.Tests/AudioRealDecoderTests.cs` | 487 |
| `PbrMaterialSaveLoadAndMeta` | `MaterialTests` | `void PbrMaterialSaveLoadAndMeta()` | `YamaEngine/Testing/MaterialTests.cs` | 12 |
| `PhysicsCalls` | `RepoContractTests` | `int PhysicsCalls` | `YamaEngine.Tests/RepoContractTests.cs` | 747 |
| `PhysicsCalls` | `RepoContractTests` | `int PhysicsCalls` | `YamaEngine.Tests/RepoContractTests.cs` | 808 |
| `PhysicsCalls` | `YamaScriptHostTests` | `int PhysicsCalls` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 395 |
| `PhysicsDeltas` | `YamaScriptHostTests` | `readonly List<double> PhysicsDeltas = new List<double>()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 397 |
| `Platform` | `FailLLMProvider` | `LLMPlatform Platform` | `YamaEngine.Tests/NpcBrainTests.cs` | 765 |
| `Platform` | `IntentLLMProvider` | `LLMPlatform Platform` | `YamaEngine.Tests/NpcBrainTests.cs` | 19 |
| `Platform` | `MockLLMProvider` | `LLMPlatform Platform` | `YamaEngine.Tests/NpcTests.cs` | 16 |
| `PlayerControllerPossessesPawnAndDrivesMovement` | `GameplayTests` | `void PlayerControllerPossessesPawnAndDrivesMovement()` | `YamaEngine/Testing/GameplayTests.cs` | 44 |
| `PlayerName` | `JsonPayload` | `string PlayerName` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 28 |
| `Pos` | `NetworkTests` | `float Pos` | `YamaEngine.Tests/NetworkTests.cs` | 128 |
| `Position` | `ReplicationGraphTests` | `Vector3 Position` | `YamaEngine.Tests/ReplicationGraphTests.cs` | 169 |
| `PrefabSaveAndInstantiateRoundtrip` | `SceneTests` | `void PrefabSaveAndInstantiateRoundtrip()` | `YamaEngine/Testing/SceneTests.cs` | 41 |
| `ProcessCalls` | `RepoContractTests` | `int ProcessCalls` | `YamaEngine.Tests/RepoContractTests.cs` | 746 |
| `ProcessCalls` | `RepoContractTests` | `int ProcessCalls` | `YamaEngine.Tests/RepoContractTests.cs` | 807 |
| `ProcessCalls` | `YamaScriptHostTests` | `int ProcessCalls` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 394 |
| `ProjectSystemCreatesBasic3DProject` | `SceneTests` | `void ProjectSystemCreatesBasic3DProject()` | `YamaEngine/Testing/SceneTests.cs` | 70 |
| `Push` | `AiNpcIntegrationTests` | `void Push(string json)` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 420 |
| `QuaternionIdentity` | `MathTests` | `void QuaternionIdentity()` | `YamaEngine/Testing/MathTests.cs` | 43 |
| `QueryWalkablePoints` | `SpatialReasoningTests` | `List<Vector3> QueryWalkablePoints(Vector3 center, float radius)` | `YamaEngine.Tests/SpatialReasoningTests.cs` | 32 |
| `QueryWalkablePoints` | `TacticalAnalysisTests` | `List<Vector3> QueryWalkablePoints(Vector3 center, float radius)` | `YamaEngine.Tests/TacticalAnalysisTests.cs` | 24 |
| `RaycastHit` | `PhysicsTests` | `void RaycastHit()` | `YamaEngine/Testing/PhysicsTests.cs` | 13 |
| `RaycastMiss` | `PhysicsTests` | `void RaycastMiss()` | `YamaEngine/Testing/PhysicsTests.cs` | 35 |
| `Ready` | `ScriptAbiTests` | `int Ready` | `YamaEngine.Tests/ScriptAbiTests.cs` | 123 |
| `Ready` | `YamaScriptBindingLoaderTests` | `int Ready` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 317 |
| `Ready` | `YamaScriptBindingTests` | `int Ready` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 291 |
| `ReadyCalls` | `RepoContractTests` | `int ReadyCalls` | `YamaEngine.Tests/RepoContractTests.cs` | 806 |
| `ReadyCalls` | `YamaScriptHostTests` | `int ReadyCalls` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 393 |
| `ReceiveAsync` | `AiNpcIntegrationTests` | `async Task<string?> ReceiveAsync(CancellationToken ct)` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 434 |
| `RecordFailure` | `TestHelpers` | `static void RecordFailure()` | `YamaEngine.Tests/TestHelpers.cs` | 24 |
| `RecordingTask` | `CelStateTreeDepthTests` | `RecordingTask(string name)` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 33 |
| `RegularUpdateCount` | `RuntimeInputMoverComponent` | `int RegularUpdateCount` | `YamaEngine.Tests/TestHelpers.cs` | 122 |
| `RenderGraphCompilesPassDependencies` | `RenderTests` | `void RenderGraphCompilesPassDependencies()` | `YamaEngine/Testing/RenderTests.cs` | 136 |
| `RenderGraphDetectsCyclicResourceDependencies` | `RenderTests` | `void RenderGraphDetectsCyclicResourceDependencies()` | `YamaEngine/Testing/RenderTests.cs` | 162 |
| `RenderSceneBuilderCreatesStableSnapshot` | `RenderTests` | `void RenderSceneBuilderCreatesStableSnapshot()` | `YamaEngine/Testing/RenderTests.cs` | 77 |
| `Reply` | `MockLLMProvider` | `string Reply` | `YamaEngine.Tests/NpcTests.cs` | 17 |
| `Result` | `UnityCoroutineYieldDepthTests` | `bool Result` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 74 |
| `RowIndex` | `TestRow` | `int RowIndex` | `YamaEngine.Tests/DataTableDepthTests.cs` | 109 |
| `Run` | `RuntimeRealismTests` | `static int Run()` | `YamaEngine.Tests/RuntimeRealismTests.cs` | 13 |
| `RunAll` | `NpcRuntimeRegression` | `static void RunAll()` | `ci/quarantine-tests/NpcRuntimeRegression.cs` | 168 |
| `RunTestCase` | `XunitAdapter` | `void RunTestCase(string typeName, string methodName)` | `YamaEngine.Tests/XunitAdapter.cs` | 46 |
| `RuntimeCounterComponent` | `RuntimeCounterComponent` | `RuntimeCounterComponent(Vector3 velocity)` | `YamaEngine.Tests/TestHelpers.cs` | 103 |
| `RuntimeCounterComponent` | `RuntimeTests` | `RuntimeCounterComponent(System.Numerics.Vector3 velocity)` | `YamaEngine/Testing/RuntimeTests.cs` | 138 |
| `RuntimeGameLoopRunsFixedStepsWithAccumulator` | `RuntimeTests` | `void RuntimeGameLoopRunsFixedStepsWithAccumulator()` | `YamaEngine/Testing/RuntimeTests.cs` | 94 |
| `RuntimeGameLoopTicksComponentsAndRendersFrame` | `RuntimeTests` | `void RuntimeGameLoopTicksComponentsAndRendersFrame()` | `YamaEngine/Testing/RuntimeTests.cs` | 61 |
| `RuntimeInputMoverComponent` | `RuntimeInputMoverComponent` | `RuntimeInputMoverComponent(float speed)` | `YamaEngine.Tests/TestHelpers.cs` | 125 |
| `RuntimeSceneLoaderLoadsExportedDemoPackage` | `RuntimeTests` | `void RuntimeSceneLoaderLoadsExportedDemoPackage()` | `YamaEngine/Testing/RuntimeTests.cs` | 12 |
| `RuntimeSceneLoaderReportsMissingPackageFiles` | `RuntimeTests` | `void RuntimeSceneLoaderReportsMissingPackageFiles()` | `YamaEngine/Testing/RuntimeTests.cs` | 47 |
| `SceneEntitiesCount` | `AssetTests` | `void SceneEntitiesCount()` | `YamaEngine/Testing/AssetTests.cs` | 25 |
| `SceneJsonFormatVersion` | `SceneTests` | `void SceneJsonFormatVersion()` | `YamaEngine/Testing/SceneTests.cs` | 86 |
| `SceneJsonRoundtrip` | `AssetTests` | `void SceneJsonRoundtrip()` | `YamaEngine/Testing/AssetTests.cs` | 13 |
| `SceneSerializerSaveLoadRoundtrip` | `SceneTests` | `void SceneSerializerSaveLoadRoundtrip()` | `YamaEngine/Testing/SceneTests.cs` | 12 |
| `Score` | `CsvRow` | `float Score` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 22 |
| `SendAsync` | `AiNpcIntegrationTests` | `override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 403 |
| `SendAsync` | `AiNpcIntegrationTests` | `Task SendAsync(string text, CancellationToken ct)` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 428 |
| `SetMessage` | `RpcEchoTarget` | `void SetMessage(string message, float value)` | `YamaEngine.Tests/RpcEndToEndTests.cs` | 33 |
| `SetPosition` | `RpcEchoTarget` | `void SetPosition(Vector3 position)` | `YamaEngine.Tests/RpcEndToEndTests.cs` | 40 |
| `SkeletonCreateBipedHierarchy` | `AnimationTests` | `void SkeletonCreateBipedHierarchy()` | `YamaEngine/Testing/AnimationTests.cs` | 12 |
| `SkeletonRoundtripWithMeta` | `AnimationTests` | `void SkeletonRoundtripWithMeta()` | `YamaEngine/Testing/AnimationTests.cs` | 29 |
| `SkinBindingAutoWeightsAreNormalized` | `AnimationTests` | `void SkinBindingAutoWeightsAreNormalized()` | `YamaEngine/Testing/AnimationTests.cs` | 50 |
| `Spawn` | `JsonPayload` | `Vector3 Spawn` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 29 |
| `Speed` | `DebugSessionUiTests` | `double Speed = 7.5` | `YamaEngine.Tests/DebugSessionUiTests.cs` | 24 |
| `Speed` | `RepoContractTests` | `double Speed = 3.5` | `YamaEngine.Tests/RepoContractTests.cs` | 687 |
| `Speed` | `YamaScriptHostTests` | `double Speed` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 392 |
| `SphereCast` | `PhysicsTests` | `void SphereCast()` | `YamaEngine/Testing/PhysicsTests.cs` | 24 |
| `Start` | `SceneTreeTests` | `override void Start()` | `YamaEngine.Tests/SceneTreeTests.cs` | 26 |
| `Start` | `SceneTreeTests` | `override void Start()` | `YamaEngine.Tests/SceneTreeTests.cs` | 49 |
| `StaticCalls` | `RpcEchoTarget` | `static int StaticCalls` | `YamaEngine.Tests/RpcEndToEndTests.cs` | 27 |
| `StaticPing` | `RpcEchoTarget` | `static void StaticPing(int tick)` | `YamaEngine.Tests/RpcEndToEndTests.cs` | 43 |
| `Stop` | `NpcRuntimeDeepTests` | `void Stop(string id)` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 121 |
| `StreamChatAsync` | `FailLLMProvider` | `Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | `YamaEngine.Tests/NpcBrainTests.cs` | 776 |
| `StreamChatAsync` | `IntentLLMProvider` | `Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | `YamaEngine.Tests/NpcBrainTests.cs` | 35 |
| `StreamChatAsync` | `MockLLMProvider` | `Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | `YamaEngine.Tests/NpcTests.cs` | 35 |
| `StubHttpHandler` | `AiNpcIntegrationTests` | `StubHttpHandler(string response)` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 401 |
| `SysInput` | `TestTag` | `SysInput(List<string> o) : base("Input", o)` | `YamaEngine.Tests/ECSTests.cs` | 87 |
| `SysPhysics` | `TestTag` | `SysPhysics(List<string> o) : base("Physics", o)` | `YamaEngine.Tests/ECSTests.cs` | 91 |
| `SysRender` | `TestTag` | `SysRender(List<string> o) : base("Render", o)` | `YamaEngine.Tests/ECSTests.cs` | 95 |
| `SystemUpdate` | `EcsTests` | `void SystemUpdate()` | `YamaEngine/Testing/EcsTests.cs` | 45 |
| `Target` | `Gap` | `string Target` | `YamaEngine.Tests/KnownLimitations.cs` | 28 |
| `Test9SliceBorderIsZero` | `CelRendering2DDepthTests` | `static void Test9SliceBorderIsZero()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 191 |
| `Test9SliceBuildSprites` | `CelRendering2DDepthTests` | `static void Test9SliceBuildSprites()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 215 |
| `Test9SliceCenterStretches` | `CelRendering2DDepthTests` | `static void Test9SliceCenterStretches()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 138 |
| `Test9SliceCenterUV` | `CelRendering2DDepthTests` | `static void Test9SliceCenterUV()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 152 |
| `Test9SliceCornersKeepBorderSize` | `CelRendering2DDepthTests` | `static void Test9SliceCornersKeepBorderSize()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 121 |
| `Test9SliceInvalidRegion` | `CelRendering2DDepthTests` | `static void Test9SliceInvalidRegion()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 181 |
| `Test9SliceProduces9Quads` | `CelRendering2DDepthTests` | `static void Test9SliceProduces9Quads()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 112 |
| `Test9SliceSmallDestClips` | `CelRendering2DDepthTests` | `static void Test9SliceSmallDestClips()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 171 |
| `Test9SliceToSprite` | `CelRendering2DDepthTests` | `static void Test9SliceToSprite()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 200 |
| `TestAABBGeometry` | `BroadphaseTests` | `static void TestAABBGeometry()` | `YamaEngine.Tests/BroadphaseTests.cs` | 41 |
| `TestAABBOcclusionAdd` | `EnhancedPerceptionDepthTests` | `static void TestAABBOcclusionAdd()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 85 |
| `TestAABBOcclusionBehind` | `EnhancedPerceptionDepthTests` | `static void TestAABBOcclusionBehind()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 121 |
| `TestAABBOcclusionBlocked` | `EnhancedPerceptionDepthTests` | `static void TestAABBOcclusionBlocked()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 95 |
| `TestAABBOcclusionClear` | `EnhancedPerceptionDepthTests` | `static void TestAABBOcclusionClear()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 103 |
| `TestAABBOcclusionMiss` | `EnhancedPerceptionDepthTests` | `static void TestAABBOcclusionMiss()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 113 |
| `TestAABBSlabRaycast` | `BroadphaseTests` | `static void TestAABBSlabRaycast()` | `YamaEngine.Tests/BroadphaseTests.cs` | 60 |
| `TestAIControllerPerceptionDrivesStateMachine` | `GameFrameworkWiringTests` | `static void TestAIControllerPerceptionDrivesStateMachine()` | `YamaEngine.Tests/GameFrameworkWiringTests.cs` | 83 |
| `TestAIControllerPossessInitializesPerception` | `AIControllerTests` | `static void TestAIControllerPossessInitializesPerception()` | `YamaEngine.Tests/AIControllerTests.cs` | 14 |
| `TestAIControllerRunEQSQueryEndToEnd` | `EQSTests` | `static void TestAIControllerRunEQSQueryEndToEnd()` | `YamaEngine.Tests/EQSTests.cs` | 147 |
| `TestAIControllerTickAIDrivenByWorld` | `GameFrameworkWiringTests` | `static void TestAIControllerTickAIDrivenByWorld()` | `YamaEngine.Tests/GameFrameworkWiringTests.cs` | 63 |
| `TestAIControllerTickAIDrivesPerception` | `AIControllerTests` | `static void TestAIControllerTickAIDrivesPerception()` | `YamaEngine.Tests/AIControllerTests.cs` | 27 |
| `TestAIControllerTickAIStateMachineRuns` | `AIControllerTests` | `static void TestAIControllerTickAIStateMachineRuns()` | `YamaEngine.Tests/AIControllerTests.cs` | 57 |
| `TestAIControllerTickAIUpdatesMemory` | `AIControllerTests` | `static void TestAIControllerTickAIUpdatesMemory()` | `YamaEngine.Tests/AIControllerTests.cs` | 42 |
| `TestAIStateCallbacks` | `AIControllerDepthTests` | `static void TestAIStateCallbacks()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 134 |
| `TestAIStateDefaults` | `AIControllerDepthTests` | `static void TestAIStateDefaults()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 85 |
| `TestAIStateDurationExpiredNoLimit` | `AIControllerDepthTests` | `static void TestAIStateDurationExpiredNoLimit()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 116 |
| `TestAIStateDurationExpiredWithLimit` | `AIControllerDepthTests` | `static void TestAIStateDurationExpiredWithLimit()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 124 |
| `TestAIStateEnterResetElapsedTime` | `AIControllerDepthTests` | `static void TestAIStateEnterResetElapsedTime()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 98 |
| `TestAIStateTypeValues` | `AIControllerDepthTests` | `static void TestAIStateTypeValues()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 52 |
| `TestAIStateUpdateAccumulates` | `AIControllerDepthTests` | `static void TestAIStateUpdateAccumulates()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 107 |
| `TestAbiChecksAreNotSilentlySkipped` | `SelfCheckTests` | `void TestAbiChecksAreNotSilentlySkipped()` | `YamaEngine.Tests/SelfCheckTests.cs` | 47 |
| `TestAbiSelfChecksAreDiscovered` | `SelfCheckTests` | `void TestAbiSelfChecksAreDiscovered()` | `YamaEngine.Tests/SelfCheckTests.cs` | 14 |
| `TestAbortDecorator` | `CelBehaviorTreeV2DepthTests` | `TestAbortDecorator(BTNodeV2 child, Action onAbort) : base(child)` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 147 |
| `TestAccelMergeMeshesRemapsIndices` | `PathTracerBVHTests` | `static void TestAccelMergeMeshesRemapsIndices()` | `YamaEngine.Tests/PathTracerBVHTests.cs` | 161 |
| `TestActionAnchorRescue` | `UtilityAIAndPathSmootherTests` | `static void TestActionAnchorRescue()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 135 |
| `TestActionBaseWeight` | `UtilityAIAndPathSmootherTests` | `static void TestActionBaseWeight()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 146 |
| `TestActionCanExecuteWithValidator` | `CelGOAPDepthTests` | `static void TestActionCanExecuteWithValidator()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 135 |
| `TestActionCustomEvaluateCost` | `AIControllerDepthTests` | `static void TestActionCustomEvaluateCost()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 255 |
| `TestActionDefaults` | `AIControllerDepthTests` | `static void TestActionDefaults()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 213 |
| `TestActionDefaults` | `CelGOAPDepthTests` | `static void TestActionDefaults()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 115 |
| `TestActionEmptyConsiderationsReturnsOne` | `UtilityAIAndPathSmootherTests` | `static void TestActionEmptyConsiderationsReturnsOne()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 157 |
| `TestActionEvaluateScore` | `AIControllerDepthTests` | `static void TestActionEvaluateScore()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 223 |
| `TestActionEvaluateScoreUnavailable` | `AIControllerDepthTests` | `static void TestActionEvaluateScoreUnavailable()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 230 |
| `TestActionExecute` | `CelGOAPDepthTests` | `static void TestActionExecute()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 156 |
| `TestActionExecuteAbort` | `AIControllerDepthTests` | `static void TestActionExecuteAbort()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 237 |
| `TestActionGetCostWithMultiplier` | `CelGOAPDepthTests` | `static void TestActionGetCostWithMultiplier()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 146 |
| `TestActionMinimum` | `UtilityAIAndPathSmootherTests` | `static void TestActionMinimum()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 124 |
| `TestActionMultiplyZeroKills` | `UtilityAIAndPathSmootherTests` | `static void TestActionMultiplyZeroKills()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 113 |
| `TestActionNoExecutorDefaultsTrue` | `CelGOAPDepthTests` | `static void TestActionNoExecutorDefaultsTrue()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 166 |
| `TestActionPreconditionsMet` | `CelGOAPDepthTests` | `static void TestActionPreconditionsMet()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 125 |
| `TestActionStub` | `AIControllerDepthTests` | `TestActionStub()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 251 |
| `TestAdaptiveSubstepsCatchFastBullet` | `PhysicsRealismTests` | `static void TestAdaptiveSubstepsCatchFastBullet()` | `YamaEngine.Tests/PhysicsRealismTests.cs` | 366 |
| `TestAdaptiveSubstepsDisabledMatchesSingleStep` | `PhysicsRealismTests` | `static void TestAdaptiveSubstepsDisabledMatchesSingleStep()` | `YamaEngine.Tests/PhysicsRealismTests.cs` | 410 |
| `TestAddAgentSequentialId` | `ORCAAvoidanceTests` | `static void TestAddAgentSequentialId()` | `YamaEngine.Tests/ORCAAvoidanceTests.cs` | 45 |
| `TestAddAnimatedSpriteCreatesPlayer` | `CelGame2DDepthTests` | `static void TestAddAnimatedSpriteCreatesPlayer()` | `YamaEngine.Tests/CelGame2DDepthTests.cs` | 51 |
| `TestAddAnimationAndListNames` | `AnimatedSpriteEditorTests` | `static void TestAddAnimationAndListNames()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 45 |
| `TestAddBoneReturnsIndex` | `SkinningDepthTests` | `static void TestAddBoneReturnsIndex()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 262 |
| `TestAddGrid` | `CelSpriteAtlasDepthTests` | `static void TestAddGrid()` | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 150 |
| `TestAddGridBadCellThrows` | `CelSpriteAtlasDepthTests` | `static void TestAddGridBadCellThrows()` | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 174 |
| `TestAddGridMarginSpacing` | `CelSpriteAtlasDepthTests` | `static void TestAddGridMarginSpacing()` | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 164 |
| `TestAddHasGet` | `AnimationPlayerExtraDepthTests` | `static void TestAddHasGet()` | `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs` | 54 |
| `TestAddLayerSortedByIndex` | `CelRenderLayers2DDepthTests` | `static void TestAddLayerSortedByIndex()` | `YamaEngine.Tests/CelRenderLayers2DDepthTests.cs` | 47 |
| `TestAddNodeFillsDefaults` | `ShaderGraphDepthTests` | `static void TestAddNodeFillsDefaults()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 60 |
| `TestAddObstacle` | `ORCAAvoidanceTests` | `static void TestAddObstacle()` | `YamaEngine.Tests/ORCAAvoidanceTests.cs` | 57 |
| `TestAddOverwrites` | `AnimationPlayerExtraDepthTests` | `static void TestAddOverwrites()` | `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs` | 69 |
| `TestAddRegion` | `CelSpriteAtlasDepthTests` | `static void TestAddRegion()` | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 74 |
| `TestAddRegionBadSizeThrows` | `CelSpriteAtlasDepthTests` | `static void TestAddRegionBadSizeThrows()` | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 106 |
| `TestAddRegionEmptyNameThrows` | `CelSpriteAtlasDepthTests` | `static void TestAddRegionEmptyNameThrows()` | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 96 |
| `TestAddRegionSameNameOverwrites` | `CelSpriteAtlasDepthTests` | `static void TestAddRegionSameNameOverwrites()` | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 85 |
| `TestAddSpriteLayerRouting` | `CelGame2DDepthTests` | `static void TestAddSpriteLayerRouting()` | `YamaEngine.Tests/CelGame2DDepthTests.cs` | 37 |
| `TestAdditionalEffectShadersValid` | `GapAuditTests` | `static void TestAdditionalEffectShadersValid()` | `YamaEngine.Tests/GapAuditTests.cs` | 49 |
| `TestAdditiveBlendLayerAddsRotationDelta` | `AnimationTests` | `static void TestAdditiveBlendLayerAddsRotationDelta()` | `YamaEngine.Tests/AnimationTests.cs` | 369 |
| `TestAdvAdvectionIdentityAtZeroVelocity` | `RealityPhysicsAdvancedTests` | `static void TestAdvAdvectionIdentityAtZeroVelocity()` | `YamaEngine.Tests/RealityPhysicsAdvancedTests.cs` | 135 |
| `TestAdvAngularMomentumConservedExactly` | `RealityPhysicsAdvancedTests` | `static void TestAdvAngularMomentumConservedExactly()` | `YamaEngine.Tests/RealityPhysicsAdvancedTests.cs` | 18 |
| `TestAdvAnisotropicPrecession` | `RealityPhysicsAdvancedTests` | `static void TestAdvAnisotropicPrecession()` | `YamaEngine.Tests/RealityPhysicsAdvancedTests.cs` | 30 |
| `TestAdvBoussinesqBuoyancy` | `RealityPhysicsAdvancedTests` | `static void TestAdvBoussinesqBuoyancy()` | `YamaEngine.Tests/RealityPhysicsAdvancedTests.cs` | 124 |
| `TestAdvCcdSpherePlane` | `RealityPhysicsAdvancedTests` | `static void TestAdvCcdSpherePlane()` | `YamaEngine.Tests/RealityPhysicsAdvancedTests.cs` | 85 |
| `TestAdvCcdSphereSphere` | `RealityPhysicsAdvancedTests` | `static void TestAdvCcdSphereSphere()` | `YamaEngine.Tests/RealityPhysicsAdvancedTests.cs` | 100 |
| `TestAdvCoulombDynamicClamp` | `RealityPhysicsAdvancedTests` | `static void TestAdvCoulombDynamicClamp()` | `YamaEngine.Tests/RealityPhysicsAdvancedTests.cs` | 74 |
| `TestAdvCoulombStaticStopsSliding` | `RealityPhysicsAdvancedTests` | `static void TestAdvCoulombStaticStopsSliding()` | `YamaEngine.Tests/RealityPhysicsAdvancedTests.cs` | 63 |
| `TestAdvCsrDensityMatchesFullPairwise` | `RealityPhysicsAdvancedTests` | `static void TestAdvCsrDensityMatchesFullPairwise()` | `YamaEngine.Tests/RealityPhysicsAdvancedTests.cs` | 155 |
| `TestAdvQuaternionNormalization` | `RealityPhysicsAdvancedTests` | `static void TestAdvQuaternionNormalization()` | `YamaEngine.Tests/RealityPhysicsAdvancedTests.cs` | 52 |
| `TestAdvTaitEquationOfState` | `RealityPhysicsAdvancedTests` | `static void TestAdvTaitEquationOfState()` | `YamaEngine.Tests/RealityPhysicsAdvancedTests.cs` | 112 |
| `TestAdvTorqueChangesAngularMomentum` | `RealityPhysicsAdvancedTests` | `static void TestAdvTorqueChangesAngularMomentum()` | `YamaEngine.Tests/RealityPhysicsAdvancedTests.cs` | 43 |
| `TestAdvVorticityConfinementZeroOnUniformField` | `RealityPhysicsAdvancedTests` | `static void TestAdvVorticityConfinementZeroOnUniformField()` | `YamaEngine.Tests/RealityPhysicsAdvancedTests.cs` | 143 |
| `TestAdvWorldBuoyancyStepIsFinite` | `RealityPhysicsAdvancedTests` | `static void TestAdvWorldBuoyancyStepIsFinite()` | `YamaEngine.Tests/RealityPhysicsAdvancedTests.cs` | 181 |
| `TestAdvancedUILayoutSolvesFlexibleRowsAndColumns` | `RuntimeInfrastructureTests` | `static void TestAdvancedUILayoutSolvesFlexibleRowsAndColumns()` | `YamaEngine.Tests/RuntimeInfrastructureTests.cs` | 13 |
| `TestAdvancedVisibilityWritesFrameStats` | `RenderTests` | `static void TestAdvancedVisibilityWritesFrameStats()` | `YamaEngine.Tests/RenderTests.cs` | 239 |
| `TestAgentStateValues` | `MassCrowdDepthTests` | `static void TestAgentStateValues()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 28 |
| `TestAiNpcActionFusionAndBargeIn` | `AiNpcIntegrationTests` | `static void TestAiNpcActionFusionAndBargeIn()` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 222 |
| `TestAiNpcAgentSharesMindModelWithNpcBrain` | `AiNpcIntegrationTests` | `static void TestAiNpcAgentSharesMindModelWithNpcBrain()` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 277 |
| `TestAimConstraintPointsAtTarget` | `ControlRigEvaluationTests` | `static void TestAimConstraintPointsAtTarget()` | `YamaEngine.Tests/ControlRigEvaluationTests.cs` | 83 |
| `TestAimOffsetAdditiveWeightInterpolation` | `AnimationTests` | `static void TestAimOffsetAdditiveWeightInterpolation()` | `YamaEngine.Tests/AnimationTests.cs` | 414 |
| `TestAlignmentBehaviorMatchesNeighborVelocity` | `AITests` | `static void TestAlignmentBehaviorMatchesNeighborVelocity()` | `YamaEngine.Tests/AITests.cs` | 142 |
| `TestAllFeaturePlanIncludesNewPasses` | `GapAuditTests` | `static void TestAllFeaturePlanIncludesNewPasses()` | `YamaEngine.Tests/GapAuditTests.cs` | 70 |
| `TestAllJsonSchemasAreValid` | `RepoContractTests` | `void TestAllJsonSchemasAreValid()` | `YamaEngine.Tests/RepoContractTests.cs` | 71 |
| `TestAllOperators` | `UnityPackageVersionDepthTests` | `static void TestAllOperators()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 252 |
| `TestAllocatorAlignment` | `VulkanBackendTests` | `static void TestAllocatorAlignment()` | `YamaEngine.Tests/VulkanBackendTests.cs` | 203 |
| `TestAllocatorFragmentation` | `VulkanBackendTests` | `static void TestAllocatorFragmentation()` | `YamaEngine.Tests/VulkanBackendTests.cs` | 219 |
| `TestAllowMultipleComponents` | `SceneTreeTests` | `static void TestAllowMultipleComponents()` | `YamaEngine.Tests/SceneTreeTests.cs` | 241 |
| `TestAllpassFeedbackClamp` | `AudioDSPRealDepthTests` | `static void TestAllpassFeedbackClamp()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 356 |
| `TestAllpassReset` | `AudioDSPRealDepthTests` | `static void TestAllpassReset()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 364 |
| `TestAllpassUnityGain` | `AudioDSPRealDepthTests` | `static void TestAllpassUnityGain()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 335 |
| `TestAlwaysRelevantObject` | `ReplicationGraphTests` | `static void TestAlwaysRelevantObject()` | `YamaEngine.Tests/ReplicationGraphTests.cs` | 47 |
| `TestAlwaysRelevantToConnection` | `ReplicationGraphTests` | `static void TestAlwaysRelevantToConnection()` | `YamaEngine.Tests/ReplicationGraphTests.cs` | 63 |
| `TestAmbientOcclusionMode` | `UnityLightingDepthTests` | `static void TestAmbientOcclusionMode()` | `YamaEngine.Tests/UnityLightingDepthTests.cs` | 109 |
| `TestAnchoredPositionRoundTrip` | `UILayoutDepthTests` | `static void TestAnchoredPositionRoundTrip()` | `YamaEngine.Tests/UILayoutDepthTests.cs` | 42 |
| `TestAngleBetweenZeroVectorSafe` | `FoundationalDepthTests` | `static void TestAngleBetweenZeroVectorSafe()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 149 |
| `TestAnglePerpendicular` | `CelEQSDepthTests` | `static void TestAnglePerpendicular()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 326 |
| `TestAngleSmaller` | `CelEQSDepthTests` | `static void TestAngleSmaller()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 317 |
| `TestAngularImpulseAccumulates` | `RigidBody2DRotationTests` | `static void TestAngularImpulseAccumulates()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 92 |
| `TestAngularMomentumConservation` | `PhysicsRealismTests` | `static void TestAngularMomentumConservation()` | `YamaEngine.Tests/PhysicsRealismTests.cs` | 144 |
| `TestAngularSleep` | `RigidBody2DRotationTests` | `static void TestAngularSleep()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 210 |
| `TestAnimNotifyFiresOnceAtTime` | `MontageNotifyTests` | `static void TestAnimNotifyFiresOnceAtTime()` | `YamaEngine.Tests/MontageNotifyTests.cs` | 22 |
| `TestAnimNotifyStateBeginEnd` | `MontageNotifyTests` | `static void TestAnimNotifyStateBeginEnd()` | `YamaEngine.Tests/MontageNotifyTests.cs` | 44 |
| `TestAnimSpriteFrameAdvancement` | `AnimatedSpriteEditorTests` | `static void TestAnimSpriteFrameAdvancement()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 165 |
| `TestAnimSpriteLoopWrap` | `AnimatedSpriteEditorTests` | `static void TestAnimSpriteLoopWrap()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 184 |
| `TestAnimSpriteNonLoopEnd` | `AnimatedSpriteEditorTests` | `static void TestAnimSpriteNonLoopEnd()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 196 |
| `TestAnimSpritePauseStopsFrameAdvance` | `AnimatedSpriteEditorTests` | `static void TestAnimSpritePauseStopsFrameAdvance()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 261 |
| `TestAnimSpritePlayUnknownThrows` | `AnimatedSpriteEditorTests` | `static void TestAnimSpritePlayUnknownThrows()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 253 |
| `TestAnimSpriteSpeedScale` | `AnimatedSpriteEditorTests` | `static void TestAnimSpriteSpeedScale()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 213 |
| `TestAnimSpriteSpeedScaleZero` | `AnimatedSpriteEditorTests` | `static void TestAnimSpriteSpeedScaleZero()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 225 |
| `TestAnimSpriteStateMachine` | `AnimatedSpriteEditorTests` | `static void TestAnimSpriteStateMachine()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 144 |
| `TestAnimSpriteSwitchAnimation` | `AnimatedSpriteEditorTests` | `static void TestAnimSpriteSwitchAnimation()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 235 |
| `TestAnimSyncGroupKeepsDifferentLengthClipsInPhase` | `AnimationTests` | `static void TestAnimSyncGroupKeepsDifferentLengthClipsInPhase()` | `YamaEngine.Tests/AnimationTests.cs` | 332 |
| `TestAnimatedSprite2DFrameAdvances` | `Sprite2DCameraTests` | `static void TestAnimatedSprite2DFrameAdvances()` | `YamaEngine.Tests/Sprite2DCameraTests.cs` | 60 |
| `TestAnimatedSprite2DLoopWraps` | `Sprite2DCameraTests` | `static void TestAnimatedSprite2DLoopWraps()` | `YamaEngine.Tests/Sprite2DCameraTests.cs` | 79 |
| `TestAnimatedSprite2DNonLoopStopsAtEnd` | `Sprite2DCameraTests` | `static void TestAnimatedSprite2DNonLoopStopsAtEnd()` | `YamaEngine.Tests/Sprite2DCameraTests.cs` | 96 |
| `TestAnimatedSprite2DPauseResume` | `Sprite2DCameraTests` | `static void TestAnimatedSprite2DPauseResume()` | `YamaEngine.Tests/Sprite2DCameraTests.cs` | 118 |
| `TestAnimatedSprite2DSpeedScale` | `Sprite2DCameraTests` | `static void TestAnimatedSprite2DSpeedScale()` | `YamaEngine.Tests/Sprite2DCameraTests.cs` | 140 |
| `TestAnimationBlueprintBlendTreeStateInterpolates` | `AnimationBlueprintTests` | `static void TestAnimationBlueprintBlendTreeStateInterpolates()` | `YamaEngine.Tests/AnimationBlueprintTests.cs` | 75 |
| `TestAnimationBlueprintBuildsControllerAndFillsHook` | `AnimationBlueprintTests` | `static void TestAnimationBlueprintBuildsControllerAndFillsHook()` | `YamaEngine.Tests/AnimationBlueprintTests.cs` | 42 |
| `TestAnimationClipLoopsAndRoundtrips` | `AnimationTests` | `static void TestAnimationClipLoopsAndRoundtrips(string tempRoot)` | `YamaEngine.Tests/AnimationTests.cs` | 104 |
| `TestAnimationClipSamplesBoneKeyframes` | `AnimationTests` | `static void TestAnimationClipSamplesBoneKeyframes()` | `YamaEngine.Tests/AnimationTests.cs` | 88 |
| `TestAnimationCompressionRemovesRedundantCollinearKeys` | `AnimationTests` | `static void TestAnimationCompressionRemovesRedundantCollinearKeys()` | `YamaEngine.Tests/AnimationTests.cs` | 246 |
| `TestAnimationPlayerLoopWrapsWithoutFinish` | `CounterComponent` | `static void TestAnimationPlayerLoopWrapsWithoutFinish()` | `YamaEngine.Tests/SceneObjectTests.cs` | 836 |
| `TestAnimationPlayerPauseResumeHoldsPosition` | `CounterComponent` | `static void TestAnimationPlayerPauseResumeHoldsPosition()` | `YamaEngine.Tests/SceneObjectTests.cs` | 860 |
| `TestAnimationPlayerPlayOnceFinishesAndEmits` | `CounterComponent` | `static void TestAnimationPlayerPlayOnceFinishesAndEmits()` | `YamaEngine.Tests/SceneObjectTests.cs` | 810 |
| `TestAnimationPlayerQueuePlaysNextAfterFinish` | `CounterComponent` | `static void TestAnimationPlayerQueuePlaysNextAfterFinish()` | `YamaEngine.Tests/SceneObjectTests.cs` | 930 |
| `TestAnimationPlayerSeekJumpsPosition` | `CounterComponent` | `static void TestAnimationPlayerSeekJumpsPosition()` | `YamaEngine.Tests/SceneObjectTests.cs` | 912 |
| `TestAnimationPlayerSpeedScaleScalesAdvance` | `CounterComponent` | `static void TestAnimationPlayerSpeedScaleScalesAdvance()` | `YamaEngine.Tests/SceneObjectTests.cs` | 887 |
| `TestAnimationPlayerValueTrackEmitsValueChanged` | `CounterComponent` | `static void TestAnimationPlayerValueTrackEmitsValueChanged()` | `YamaEngine.Tests/SceneObjectTests.cs` | 956 |
| `TestAnimationTimelineSamplesEasingAndLoops` | `RuntimeInfrastructureTests` | `static void TestAnimationTimelineSamplesEasingAndLoops()` | `YamaEngine.Tests/RuntimeInfrastructureTests.cs` | 66 |
| `TestAnimatorControllerFiresEvents` | `AnimationStateMachineTests` | `static void TestAnimatorControllerFiresEvents()` | `YamaEngine.Tests/AnimationStateMachineTests.cs` | 72 |
| `TestAnimatorControllerTransitionsOnParameter` | `AnimationStateMachineTests` | `static void TestAnimatorControllerTransitionsOnParameter()` | `YamaEngine.Tests/AnimationStateMachineTests.cs` | 41 |
| `TestAnimatorCrossFadesBetweenStates` | `AnimationTests` | `static void TestAnimatorCrossFadesBetweenStates()` | `YamaEngine.Tests/AnimationTests.cs` | 123 |
| `TestAnimatorDelegatesToController` | `AnimationStateMachineTests` | `static void TestAnimatorDelegatesToController()` | `YamaEngine.Tests/AnimationStateMachineTests.cs` | 125 |
| `TestAnimatorLoop` | `CelSkeletalAnimation2DDepthTests` | `static void TestAnimatorLoop()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 245 |
| `TestAnimatorNoLoopStop` | `CelSkeletalAnimation2DDepthTests` | `static void TestAnimatorNoLoopStop()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 261 |
| `TestAnimatorPauseResumeStop` | `CelSkeletalAnimation2DDepthTests` | `static void TestAnimatorPauseResumeStop()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 292 |
| `TestAnimatorPlayUpdate` | `CelSkeletalAnimation2DDepthTests` | `static void TestAnimatorPlayUpdate()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 222 |
| `TestAnimatorPlaybackSpeed` | `CelSkeletalAnimation2DDepthTests` | `static void TestAnimatorPlaybackSpeed()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 277 |
| `TestApplyAngularImpulse` | `RigidBody2DRotationTests` | `static void TestApplyAngularImpulse()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 82 |
| `TestApplyAngularImpulseThenStep` | `RigidBody2DRotationTests` | `static void TestApplyAngularImpulseThenStep()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 198 |
| `TestApplyForce` | `RigidBody2DTests` | `static void TestApplyForce()` | `YamaEngine.Tests/RigidBody2DTests.cs` | 63 |
| `TestApplyHeuristicRespectsCustomSchedule` | `NpcBrainTests` | `static void TestApplyHeuristicRespectsCustomSchedule()` | `YamaEngine.Tests/NpcBrainTests.cs` | 158 |
| `TestApplyImpulse` | `RigidBody2DTests` | `static void TestApplyImpulse()` | `YamaEngine.Tests/RigidBody2DTests.cs` | 54 |
| `TestApplyImpulseChangesVelocity` | `CelPhysics2DDepthTests` | `static void TestApplyImpulseChangesVelocity()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 76 |
| `TestApplyToPostProcessingStack` | `PostProcessVolumeDepthTests` | `static void TestApplyToPostProcessingStack()` | `YamaEngine.Tests/PostProcessVolumeDepthTests.cs` | 323 |
| `TestApplyTorque` | `RigidBody2DRotationTests` | `static void TestApplyTorque()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 101 |
| `TestApplyWindowModifies` | `AudioDSPRealDepthTests` | `static void TestApplyWindowModifies()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 563 |
| `TestAreaAABBFalloff` | `Light2DDepthTests` | `static void TestAreaAABBFalloff()` | `YamaEngine.Tests/Light2DDepthTests.cs` | 137 |
| `TestAreaCostAccumulates` | `NavMeshQueryTests` | `static void TestAreaCostAccumulates()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 395 |
| `TestAreaRotation` | `Light2DDepthTests` | `static void TestAreaRotation()` | `YamaEngine.Tests/Light2DDepthTests.cs` | 167 |
| `TestArrivalBehaviorSlowsNearTarget` | `AITests` | `static void TestArrivalBehaviorSlowsNearTarget()` | `YamaEngine.Tests/AITests.cs` | 107 |
| `TestAssetAddAndGetState` | `CelStateTreeDepthTests` | `static void TestAssetAddAndGetState()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 391 |
| `TestAssetDatabaseCtor` | `UnityAssetDatabaseDepthTests` | `static void TestAssetDatabaseCtor()` | `ci/quarantine-tests/UnityAssetDatabaseDepthTests.cs` | 79 |
| `TestAssetDependencyGraphReportsMissingReferences` | `AssetDatabaseTests` | `static void TestAssetDependencyGraphReportsMissingReferences(string tempRoot)` | `YamaEngine.Tests/AssetDatabaseTests.cs` | 61 |
| `TestAssetDependencyGraphTracksSceneAndPrefabReferences` | `AssetDatabaseTests` | `static void TestAssetDependencyGraphTracksSceneAndPrefabReferences(string tempRoot)` | `YamaEngine.Tests/AssetDatabaseTests.cs` | 14 |
| `TestAssetDuplicateStateOverwrites` | `CelStateTreeDepthTests` | `static void TestAssetDuplicateStateOverwrites()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 412 |
| `TestAssetImportCreatesStableMeta` | `ProjectSystemTests` | `static void TestAssetImportCreatesStableMeta(string tempRoot)` | `YamaEngine.Tests/ProjectSystemTests.cs` | 30 |
| `TestAssetImportPipelineImportsChangedTextAndBuildsCatalog` | `EditorAssetPipelineV2Tests` | `static void TestAssetImportPipelineImportsChangedTextAndBuildsCatalog(string tempRoot)` | `YamaEngine.Tests/EditorAssetPipelineV2Tests.cs` | 74 |
| `TestAssetMetadataCachePath` | `UnityAssetDatabaseDepthTests` | `static void TestAssetMetadataCachePath()` | `ci/quarantine-tests/UnityAssetDatabaseDepthTests.cs` | 65 |
| `TestAssetMetadataDefaults` | `UnityAssetDatabaseDepthTests` | `static void TestAssetMetadataDefaults()` | `ci/quarantine-tests/UnityAssetDatabaseDepthTests.cs` | 51 |
| `TestAssetNextState` | `CelStateTreeDepthTests` | `static void TestAssetNextState()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 401 |
| `TestAssetRefLoadState` | `UnityAssetBundleDepthTests` | `static void TestAssetRefLoadState()` | `YamaEngine.Tests/UnityAssetBundleDepthTests.cs` | 37 |
| `TestAssetRefSourceBundle` | `UnityAssetBundleDepthTests` | `static void TestAssetRefSourceBundle()` | `YamaEngine.Tests/UnityAssetBundleDepthTests.cs` | 48 |
| `TestAssetTypeValues` | `UnityAssetBundleDepthTests` | `static void TestAssetTypeValues()` | `YamaEngine.Tests/UnityAssetBundleDepthTests.cs` | 20 |
| `TestAssetTypeValues` | `UnityAssetDatabaseDepthTests` | `static void TestAssetTypeValues()` | `ci/quarantine-tests/UnityAssetDatabaseDepthTests.cs` | 23 |
| `TestAssignCreatesLayerAndAdds` | `CelRenderLayers2DDepthTests` | `static void TestAssignCreatesLayerAndAdds()` | `YamaEngine.Tests/CelRenderLayers2DDepthTests.cs` | 98 |
| `TestAssignDoesNotCopyList` | `CelRenderLayers2DDepthTests` | `static void TestAssignDoesNotCopyList()` | `YamaEngine.Tests/CelRenderLayers2DDepthTests.cs` | 171 |
| `TestAssignFixedOrder` | `FormationTests` | `static void TestAssignFixedOrder()` | `YamaEngine.Tests/FormationTests.cs` | 133 |
| `TestAssignNearest` | `FormationTests` | `static void TestAssignNearest()` | `YamaEngine.Tests/FormationTests.cs` | 112 |
| `TestAssignPriority` | `FormationTests` | `static void TestAssignPriority()` | `YamaEngine.Tests/FormationTests.cs` | 155 |
| `TestAssignRoleBased` | `FormationTests` | `static void TestAssignRoleBased()` | `YamaEngine.Tests/FormationTests.cs` | 177 |
| `TestAssignRolesOrder` | `TacticalAnalysisTests` | `static void TestAssignRolesOrder()` | `YamaEngine.Tests/TacticalAnalysisTests.cs` | 156 |
| `TestAtlasCtorDefaults` | `CelSpriteAtlasDepthTests` | `static void TestAtlasCtorDefaults()` | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 65 |
| `TestAtmosphereShadersValid` | `GapAuditTests` | `static void TestAtmosphereShadersValid()` | `YamaEngine.Tests/GapAuditTests.cs` | 35 |
| `TestAttackActionDefaults` | `AIControllerDepthTests` | `static void TestAttackActionDefaults()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 280 |
| `TestAttentionBudgetSums` | `EnhancedPerceptionDepthTests` | `static void TestAttentionBudgetSums()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 326 |
| `TestAttentionEmpty` | `EnhancedPerceptionDepthTests` | `static void TestAttentionEmpty()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 305 |
| `TestAttentionHighestThreatIsFocus` | `EnhancedPerceptionDepthTests` | `static void TestAttentionHighestThreatIsFocus()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 344 |
| `TestAttentionIsTracked` | `EnhancedPerceptionDepthTests` | `static void TestAttentionIsTracked()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 360 |
| `TestAttentionSingleTarget` | `EnhancedPerceptionDepthTests` | `static void TestAttentionSingleTarget()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 314 |
| `TestAudioBridgeAvailableBackends` | `AudioEditorIntegrationTests` | `static void TestAudioBridgeAvailableBackends()` | `YamaEngine.Tests/AudioEditorIntegrationTests.cs` | 47 |
| `TestAudioBridgeBackendDisplayName` | `AudioEditorIntegrationTests` | `static void TestAudioBridgeBackendDisplayName()` | `YamaEngine.Tests/AudioEditorIntegrationTests.cs` | 64 |
| `TestAudioBridgeBackendSelectorDummy` | `AudioEditorIntegrationTests` | `static void TestAudioBridgeBackendSelectorDummy()` | `YamaEngine.Tests/AudioEditorIntegrationTests.cs` | 34 |
| `TestAudioBridgeBackendSelectorSoftware` | `AudioEditorIntegrationTests` | `static void TestAudioBridgeBackendSelectorSoftware()` | `YamaEngine.Tests/AudioEditorIntegrationTests.cs` | 20 |
| `TestAudioBridgeVolumeControls` | `AudioEditorIntegrationTests` | `static void TestAudioBridgeVolumeControls()` | `YamaEngine.Tests/AudioEditorIntegrationTests.cs` | 80 |
| `TestAudioBufferChannelAccess` | `AudioDSPRealDepthTests` | `static void TestAudioBufferChannelAccess()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 98 |
| `TestAudioBufferClear` | `AudioDSPRealDepthTests` | `static void TestAudioBufferClear()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 108 |
| `TestAudioBufferDefaults` | `AudioDSPRealDepthTests` | `static void TestAudioBufferDefaults()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 89 |
| `TestAudioBufferDispose` | `AudioDSPRealDepthTests` | `static void TestAudioBufferDispose()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 185 |
| `TestAudioBufferMixInAndGain` | `AudioDSPRealDepthTests` | `static void TestAudioBufferMixInAndGain()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 148 |
| `TestAudioBufferReadFrameRoundTrip` | `AudioDSPRealDepthTests` | `static void TestAudioBufferReadFrameRoundTrip()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 160 |
| `TestAudioBufferStaticToInterleaved` | `AudioDSPRealDepthTests` | `static void TestAudioBufferStaticToInterleaved()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 128 |
| `TestAudioBufferStaticToPlanar` | `AudioDSPRealDepthTests` | `static void TestAudioBufferStaticToPlanar()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 138 |
| `TestAudioBufferToFromInterleaved` | `AudioDSPRealDepthTests` | `static void TestAudioBufferToFromInterleaved()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 116 |
| `TestAudioBufferWriteFrame` | `AudioDSPRealDepthTests` | `static void TestAudioBufferWriteFrame()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 174 |
| `TestAudioDspSineRmsAndLowPass` | `AudioNetworkTests` | `static void TestAudioDspSineRmsAndLowPass()` | `YamaEngine.Tests/AudioNetworkTests.cs` | 23 |
| `TestAudioSampleFormatEnumValues` | `AudioDSPRealDepthTests` | `static void TestAudioSampleFormatEnumValues()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 23 |
| `TestAudioSettingsPanelRegistered` | `AudioEditorIntegrationTests` | `static void TestAudioSettingsPanelRegistered()` | `YamaEngine.Tests/AudioEditorIntegrationTests.cs` | 107 |
| `TestAutoBindInverseBindCount` | `SkinningDepthTests` | `static void TestAutoBindInverseBindCount()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 188 |
| `TestAutoBindMaxInfluencesOne` | `SkinningDepthTests` | `static void TestAutoBindMaxInfluencesOne()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 171 |
| `TestAutoBindWeightsNormalized` | `SkinningDepthTests` | `static void TestAutoBindWeightsNormalized()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 156 |
| `TestAutoFillLayer` | `TileMapDepthTests` | `static void TestAutoFillLayer()` | `YamaEngine.Tests/TileMapDepthTests.cs` | 287 |
| `TestAutoFillLayerNoRules` | `TileMapDepthTests` | `static void TestAutoFillLayerNoRules()` | `YamaEngine.Tests/TileMapDepthTests.cs` | 337 |
| `TestAutoTilePickGreedy` | `TileMapDepthTests` | `static void TestAutoTilePickGreedy()` | `YamaEngine.Tests/TileMapDepthTests.cs` | 204 |
| `TestAutoTilePickNoMatch` | `TileMapDepthTests` | `static void TestAutoTilePickNoMatch()` | `YamaEngine.Tests/TileMapDepthTests.cs` | 241 |
| `TestAutomationRunnerFiltersRetriesAndReports` | `RuntimeInfrastructureTests` | `static void TestAutomationRunnerFiltersRetriesAndReports()` | `YamaEngine.Tests/RuntimeInfrastructureTests.cs` | 118 |
| `TestAutostart` | `TimerDepthTests` | `static void TestAutostart()` | `YamaEngine.Tests/TimerDepthTests.cs` | 110 |
| `TestAverageRelevantConnections` | `ReplicationGraphTests` | `static void TestAverageRelevantConnections()` | `YamaEngine.Tests/ReplicationGraphTests.cs` | 113 |
| `TestBBCheckEqualBool` | `CelBehaviorTreeV2DepthTests` | `static void TestBBCheckEqualBool()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 418 |
| `TestBBCheckEqualInt` | `CelBehaviorTreeV2DepthTests` | `static void TestBBCheckEqualInt()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 431 |
| `TestBBCheckGreaterLess` | `CelBehaviorTreeV2DepthTests` | `static void TestBBCheckGreaterLess()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 442 |
| `TestBBCheckIsSetIsNotSet` | `CelBehaviorTreeV2DepthTests` | `static void TestBBCheckIsSetIsNotSet()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 454 |
| `TestBBCheckNotEqualInt` | `CelBehaviorTreeV2DepthTests` | `static void TestBBCheckNotEqualInt()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 465 |
| `TestBBClear` | `CelBehaviorTreeV2DepthTests` | `static void TestBBClear()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 68 |
| `TestBBConditionEqual` | `CelStateTreeDepthTests` | `static void TestBBConditionEqual()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 250 |
| `TestBBConditionGreaterThan` | `CelStateTreeDepthTests` | `static void TestBBConditionGreaterThan()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 267 |
| `TestBBConditionInRange` | `CelStateTreeDepthTests` | `static void TestBBConditionInRange()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 278 |
| `TestBBConditionMissingKey` | `CelStateTreeDepthTests` | `static void TestBBConditionMissingKey()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 261 |
| `TestBBDefaults` | `CelBehaviorTreeV2DepthTests` | `static void TestBBDefaults()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 33 |
| `TestBBDynamicFallback` | `CelBehaviorTreeV2DepthTests` | `static void TestBBDynamicFallback()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 55 |
| `TestBBSerializeRoundtrip` | `CelBehaviorTreeV2DepthTests` | `static void TestBBSerializeRoundtrip()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 78 |
| `TestBBTypeSafeAccessors` | `CelBehaviorTreeV2DepthTests` | `static void TestBBTypeSafeAccessors()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 42 |
| `TestBRDFMetallicShiftsFresnel` | `DeferredAdvancedPipelineTests` | `static void TestBRDFMetallicShiftsFresnel()` | `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs` | 278 |
| `TestBRDFNdotLZeroSpecularZero` | `DeferredAdvancedPipelineTests` | `static void TestBRDFNdotLZeroSpecularZero()` | `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs` | 260 |
| `TestBRDFProducesNonZeroResult` | `DeferredAdvancedPipelineTests` | `static void TestBRDFProducesNonZeroResult()` | `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs` | 244 |
| `TestBTServiceSyncsIntentToBlackboard` | `NpcBrainWiringTests` | `static void TestBTServiceSyncsIntentToBlackboard()` | `YamaEngine.Tests/NpcBrainWiringTests.cs` | 92 |
| `TestBTTaskNpcIntentExecutesGoToToCompletion` | `NpcBrainWiringTests` | `static void TestBTTaskNpcIntentExecutesGoToToCompletion()` | `YamaEngine.Tests/NpcBrainWiringTests.cs` | 18 |
| `TestBTTaskNpcIntentFailsWithoutBrain` | `NpcBrainWiringTests` | `static void TestBTTaskNpcIntentFailsWithoutBrain()` | `YamaEngine.Tests/NpcBrainWiringTests.cs` | 46 |
| `TestBTTaskNpcIntentFleeMovesAway` | `NpcBrainWiringTests` | `static void TestBTTaskNpcIntentFleeMovesAway()` | `YamaEngine.Tests/NpcBrainWiringTests.cs` | 72 |
| `TestBTTaskNpcIntentTalkToSucceedsImmediately` | `NpcBrainWiringTests` | `static void TestBTTaskNpcIntentTalkToSucceedsImmediately()` | `YamaEngine.Tests/NpcBrainWiringTests.cs` | 56 |
| `TestBVHChildrenAdjacentAndBoundsNest` | `PathTracerBVHTests` | `static void TestBVHChildrenAdjacentAndBoundsNest()` | `YamaEngine.Tests/PathTracerBVHTests.cs` | 49 |
| `TestBVHCoversAllTrianglesExactlyOnce` | `PathTracerBVHTests` | `static void TestBVHCoversAllTrianglesExactlyOnce()` | `YamaEngine.Tests/PathTracerBVHTests.cs` | 41 |
| `TestBVHDuplicateCentroidsStillSplits` | `PathTracerBVHTests` | `static void TestBVHDuplicateCentroidsStillSplits()` | `YamaEngine.Tests/PathTracerBVHTests.cs` | 105 |
| `TestBVHIndexLayoutPreservesVertexIndices` | `PathTracerBVHTests` | `static void TestBVHIndexLayoutPreservesVertexIndices()` | `YamaEngine.Tests/PathTracerBVHTests.cs` | 146 |
| `TestBVHLargeMeshDepthAndLayout` | `PathTracerBVHTests` | `static void TestBVHLargeMeshDepthAndLayout()` | `YamaEngine.Tests/PathTracerBVHTests.cs` | 129 |
| `TestBVHRayTraversalClosestHit` | `PathTracerBVHTests` | `static void TestBVHRayTraversalClosestHit()` | `YamaEngine.Tests/PathTracerBVHTests.cs` | 87 |
| `TestBVHSingleTriangleLeaf` | `PathTracerBVHTests` | `static void TestBVHSingleTriangleLeaf()` | `YamaEngine.Tests/PathTracerBVHTests.cs` | 18 |
| `TestBakeEmptyGeometry` | `NavMeshBakingRealDepthTests` | `static void TestBakeEmptyGeometry()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 382 |
| `TestBakeFlatQuad` | `NavMeshBakingRealDepthTests` | `static void TestBakeFlatQuad()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 409 |
| `TestBakeResultSetLogAndTimings` | `NavMeshBakingRealDepthTests` | `static void TestBakeResultSetLogAndTimings()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 446 |
| `TestBakerRealConstruction` | `NavMeshBakingRealDepthTests` | `static void TestBakerRealConstruction()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 370 |
| `TestBakingLightType` | `UnityLightingDepthTests` | `static void TestBakingLightType()` | `YamaEngine.Tests/UnityLightingDepthTests.cs` | 133 |
| `TestBatchCountProperty` | `CelRendering2DDepthTests` | `static void TestBatchCountProperty()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 103 |
| `TestBatchSolid` | `Navigation2DTests` | `static void TestBatchSolid()` | `YamaEngine.Tests/Navigation2DTests.cs` | 190 |
| `TestBeginFrameResetsState` | `MicroClusterVisibilityTests` | `static void TestBeginFrameResetsState()` | `YamaEngine.Tests/MicroClusterVisibilityTests.cs` | 93 |
| `TestBeginPlaySetVariablePrintStringChain` | `VisualBlueprintRuntimeTests` | `static void TestBeginPlaySetVariablePrintStringChain()` | `YamaEngine.Tests/VisualBlueprintRuntimeTests.cs` | 51 |
| `TestBehaviorNodeDefaults` | `LLMIntelligenceDepthTests` | `static void TestBehaviorNodeDefaults()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 285 |
| `TestBehaviorTypeValues` | `MassCrowdDepthTests` | `static void TestBehaviorTypeValues()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 36 |
| `TestBenchmarkRunnerWarmsUpMeasuresAndComparesBaseline` | `RuntimeInfrastructureTests` | `static void TestBenchmarkRunnerWarmsUpMeasuresAndComparesBaseline()` | `YamaEngine.Tests/RuntimeInfrastructureTests.cs` | 135 |
| `TestBesselI0` | `AudioDSPRealDepthTests` | `static void TestBesselI0()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 572 |
| `TestBinaryFormatReaderCorruptBytesLengthThrows` | `DataSystemDepthTests` | `static void TestBinaryFormatReaderCorruptBytesLengthThrows()` | `YamaEngine.Tests/DataSystemDepthTests.cs` | 37 |
| `TestBinaryFormatReaderCorruptStringLengthThrows` | `DataSystemDepthTests` | `static void TestBinaryFormatReaderCorruptStringLengthThrows()` | `YamaEngine.Tests/DataSystemDepthTests.cs` | 15 |
| `TestBinaryFormatReaderRoundTripStillWorks` | `DataSystemDepthTests` | `static void TestBinaryFormatReaderRoundTripStillWorks()` | `YamaEngine.Tests/DataSystemDepthTests.cs` | 58 |
| `TestBinaryFormatReaderTruncatedStreamThrows` | `DataSystemDepthTests` | `static void TestBinaryFormatReaderTruncatedStreamThrows()` | `YamaEngine.Tests/DataSystemDepthTests.cs` | 77 |
| `TestBinarySerializerCorruptLengthPrefixThrows` | `FoundationalDepthTests` | `static void TestBinarySerializerCorruptLengthPrefixThrows()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 52 |
| `TestBinarySerializerReadUnderflowThrows` | `FoundationalDepthTests` | `static void TestBinarySerializerReadUnderflowThrows()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 33 |
| `TestBinarySerializerRoundTripStillWorks` | `FoundationalDepthTests` | `static void TestBinarySerializerRoundTripStillWorks()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 88 |
| `TestBinarySerializerUnknownTypeTagThrows` | `FoundationalDepthTests` | `static void TestBinarySerializerUnknownTypeTagThrows()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 70 |
| `TestBinarySerializerWriteOverflowThrows` | `FoundationalDepthTests` | `static void TestBinarySerializerWriteOverflowThrows()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 16 |
| `TestBindSpriteSyncsSourceRect` | `CelAnimStateMachine2DDepthTests` | `static void TestBindSpriteSyncsSourceRect()` | `YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs` | 183 |
| `TestBiquadAllPassGainIsOne` | `AudioDSPRealDepthTests` | `static void TestBiquadAllPassGainIsOne()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 253 |
| `TestBiquadDefaultLowPass` | `AudioDSPRealDepthTests` | `static void TestBiquadDefaultLowPass()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 195 |
| `TestBiquadHighPassDCNearZero` | `AudioDSPRealDepthTests` | `static void TestBiquadHighPassDCNearZero()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 205 |
| `TestBiquadNotchBlocksFrequency` | `AudioDSPRealDepthTests` | `static void TestBiquadNotchBlocksFrequency()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 243 |
| `TestBiquadPeakingEQBoost` | `AudioDSPRealDepthTests` | `static void TestBiquadPeakingEQBoost()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 264 |
| `TestBiquadProcessDCHighPass` | `AudioDSPRealDepthTests` | `static void TestBiquadProcessDCHighPass()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 223 |
| `TestBiquadProcessDCLowPass` | `AudioDSPRealDepthTests` | `static void TestBiquadProcessDCLowPass()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 213 |
| `TestBiquadReset` | `AudioDSPRealDepthTests` | `static void TestBiquadReset()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 232 |
| `TestBitPackRoundTrip` | `NetworkTests` | `static void TestBitPackRoundTrip()` | `YamaEngine.Tests/NetworkTests.cs` | 270 |
| `TestBitReaderSignExtendsSignedInt` | `NetworkTests` | `static void TestBitReaderSignExtendsSignedInt()` | `YamaEngine.Tests/NetworkTests.cs` | 290 |
| `TestBitUnpackerReadBytesExceedsBufferThrows` | `NetworkDepthTests` | `static void TestBitUnpackerReadBytesExceedsBufferThrows()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 308 |
| `TestBitUnpackerReadBytesHugeCountThrows` | `NetworkDepthTests` | `static void TestBitUnpackerReadBytesHugeCountThrows()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 298 |
| `TestBlackboardExactMatch` | `CelEQSDepthTests` | `static void TestBlackboardExactMatch()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 346 |
| `TestBlackboardOffByOne` | `CelEQSDepthTests` | `static void TestBlackboardOffByOne()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 355 |
| `TestBlendCurves` | `MecanimDepthTests` | `static void TestBlendCurves()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 235 |
| `TestBlendCustomCurve` | `UnityCinemachineDepthTests` | `static void TestBlendCustomCurve()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 91 |
| `TestBlendDefaults` | `UnityCinemachineDepthTests` | `static void TestBlendDefaults()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 53 |
| `TestBlendEaseInOut` | `UnityCinemachineDepthTests` | `static void TestBlendEaseInOut()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 83 |
| `TestBlendHardCut` | `UnityCinemachineDepthTests` | `static void TestBlendHardCut()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 73 |
| `TestBlendLinearUpdate` | `UnityCinemachineDepthTests` | `static void TestBlendLinearUpdate()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 62 |
| `TestBlendPosesNodeSingleFull` | `PoseAssetTests` | `static void TestBlendPosesNodeSingleFull()` | `YamaEngine.Tests/PoseAssetTests.cs` | 103 |
| `TestBlendPosesNodeWeighted` | `PoseAssetTests` | `static void TestBlendPosesNodeWeighted()` | `YamaEngine.Tests/PoseAssetTests.cs` | 81 |
| `TestBlendPosesNodeWeightedRotation` | `PoseAssetTests` | `static void TestBlendPosesNodeWeightedRotation()` | `YamaEngine.Tests/PoseAssetTests.cs` | 120 |
| `TestBlendResetRestores` | `UnityCinemachineDepthTests` | `static void TestBlendResetRestores()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 111 |
| `TestBlendTreeRealMotionBridgesGraph` | `AnimationBlueprintTests` | `static void TestBlendTreeRealMotionBridgesGraph()` | `YamaEngine.Tests/AnimationBlueprintTests.cs` | 104 |
| `TestBlendTreeStateMotionInterpolates` | `AnimationStateMachineTests` | `static void TestBlendTreeStateMotionInterpolates()` | `YamaEngine.Tests/AnimationStateMachineTests.cs` | 98 |
| `TestBlendZeroDurationInstantComplete` | `UnityCinemachineDepthTests` | `static void TestBlendZeroDurationInstantComplete()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 103 |
| `TestBloomDefaults` | `UnityPostProcessDepthTests` | `static void TestBloomDefaults()` | `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 73 |
| `TestBloomIntensityScaling` | `UnityPostProcessDepthTests` | `static void TestBloomIntensityScaling()` | `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 87 |
| `TestBloomKernel` | `UnityColorGradingDepthTests` | `static void TestBloomKernel()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 236 |
| `TestBloomPrefilter` | `UnityColorGradingDepthTests` | `static void TestBloomPrefilter()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 248 |
| `TestBlueprintAssetJsonRoundtrip` | `BlueprintEditorIntegrationTests` | `static void TestBlueprintAssetJsonRoundtrip()` | `YamaEngine.Tests/BlueprintEditorIntegrationTests.cs` | 45 |
| `TestBlueprintClassVariablesAndInstance` | `BlueprintEditorIntegrationTests` | `static void TestBlueprintClassVariablesAndInstance()` | `YamaEngine.Tests/BlueprintEditorIntegrationTests.cs` | 72 |
| `TestBlueprintEditorPanelAddNode` | `BlueprintEditorIntegrationTests` | `static void TestBlueprintEditorPanelAddNode()` | `YamaEngine.Tests/BlueprintEditorIntegrationTests.cs` | 110 |
| `TestBlueprintEditorPanelRegistered` | `BlueprintEditorIntegrationTests` | `static void TestBlueprintEditorPanelRegistered()` | `YamaEngine.Tests/BlueprintEditorIntegrationTests.cs` | 139 |
| `TestBlueprintEditorPanelUndoRedo` | `BlueprintEditorIntegrationTests` | `static void TestBlueprintEditorPanelUndoRedo()` | `YamaEngine.Tests/BlueprintEditorIntegrationTests.cs` | 123 |
| `TestBlueprintInstanceBeginPlayExecutes` | `BlueprintEditorIntegrationTests` | `static void TestBlueprintInstanceBeginPlayExecutes()` | `YamaEngine.Tests/BlueprintEditorIntegrationTests.cs` | 90 |
| `TestBlueprintJsonRoundtripPreservesExecution` | `VisualBlueprintRuntimeTests` | `static void TestBlueprintJsonRoundtripPreservesExecution()` | `YamaEngine.Tests/VisualBlueprintRuntimeTests.cs` | 319 |
| `TestBodyRecomputeMass` | `CelPhysics2DDepthTests` | `static void TestBodyRecomputeMass()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 56 |
| `TestBokehBladeSamples` | `DepthOfFieldTests` | `static void TestBokehBladeSamples()` | `YamaEngine.Tests/DepthOfFieldTests.cs` | 82 |
| `TestBokehCircularSamples` | `DepthOfFieldTests` | `static void TestBokehCircularSamples()` | `YamaEngine.Tests/DepthOfFieldTests.cs` | 53 |
| `TestBokehHexagonalSamples` | `DepthOfFieldTests` | `static void TestBokehHexagonalSamples()` | `YamaEngine.Tests/DepthOfFieldTests.cs` | 69 |
| `TestBoneDefaults` | `CelSkeletalAnimation2DDepthTests` | `static void TestBoneDefaults()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 25 |
| `TestBoolConditionOperators` | `MecanimDepthTests` | `static void TestBoolConditionOperators()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 127 |
| `TestBounceElastic` | `RigidBody2DTests` | `static void TestBounceElastic()` | `YamaEngine.Tests/RigidBody2DTests.cs` | 90 |
| `TestBoxBoxOverlap` | `CelPhysics2DDepthTests` | `static void TestBoxBoxOverlap()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 165 |
| `TestBoxBoxSeparate` | `CelPhysics2DDepthTests` | `static void TestBoxBoxSeparate()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 176 |
| `TestBoxComputeWeight` | `PostProcessVolumeDepthTests` | `static void TestBoxComputeWeight()` | `YamaEngine.Tests/PostProcessVolumeDepthTests.cs` | 54 |
| `TestBoxInertiaPositive` | `CelPhysics2DDepthTests` | `static void TestBoxInertiaPositive()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 44 |
| `TestBoxMass` | `CelPhysics2DDepthTests` | `static void TestBoxMass()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 25 |
| `TestBoxOnGroundSettlesFinite` | `PhysicsRealismTests` | `static void TestBoxOnGroundSettlesFinite()` | `YamaEngine.Tests/PhysicsRealismTests.cs` | 207 |
| `TestBoxShapeRaycastSlabAndNormal` | `RaycastShapeTests` | `static void TestBoxShapeRaycastSlabAndNormal()` | `YamaEngine.Tests/RaycastShapeTests.cs` | 48 |
| `TestBrainAddCameraPrioritySort` | `UnityCinemachineDepthTests` | `static void TestBrainAddCameraPrioritySort()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 277 |
| `TestBrainAddNullThrows` | `UnityCinemachineDepthTests` | `static void TestBrainAddNullThrows()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 292 |
| `TestBrainFallbackWhenNoneActive` | `UnityCinemachineDepthTests` | `static void TestBrainFallbackWhenNoneActive()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 334 |
| `TestBrainInitialState` | `UnityCinemachineDepthTests` | `static void TestBrainInitialState()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 267 |
| `TestBrainPrioritySwitchWithBlend` | `UnityCinemachineDepthTests` | `static void TestBrainPrioritySwitchWithBlend()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 343 |
| `TestBrainRemoveCamera` | `UnityCinemachineDepthTests` | `static void TestBrainRemoveCamera()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 301 |
| `TestBrainTriggerImpulse` | `UnityCinemachineDepthTests` | `static void TestBrainTriggerImpulse()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 388 |
| `TestBrainUpdateActivatesHighestPriority` | `UnityCinemachineDepthTests` | `static void TestBrainUpdateActivatesHighestPriority()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 311 |
| `TestBrainUpdateInactiveSkipped` | `UnityCinemachineDepthTests` | `static void TestBrainUpdateInactiveSkipped()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 322 |
| `TestBrainUserOverride` | `UnityCinemachineDepthTests` | `static void TestBrainUserOverride()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 362 |
| `TestBrainUserOverrideBlocksUpdate` | `UnityCinemachineDepthTests` | `static void TestBrainUserOverrideBlocksUpdate()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 376 |
| `TestBranchConditionalExecution` | `VisualBlueprintRuntimeTests` | `static void TestBranchConditionalExecution()` | `YamaEngine.Tests/VisualBlueprintRuntimeTests.cs` | 141 |
| `TestBridgeStatsDetectNewPasses` | `GapAuditTests` | `static void TestBridgeStatsDetectNewPasses()` | `YamaEngine.Tests/GapAuditTests.cs` | 107 |
| `TestBufferBarrierAccessOverlapLogic` | `VulkanBackendTests` | `static void TestBufferBarrierAccessOverlapLogic()` | `YamaEngine.Tests/VulkanBackendTests.cs` | 68 |
| `TestBuildBehaviorPrompt` | `LLMIntelligenceDepthTests` | `static void TestBuildBehaviorPrompt()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 329 |
| `TestBuildConfigurationCustom` | `UnityBuildPipelineDepthTests` | `static void TestBuildConfigurationCustom()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 106 |
| `TestBuildConfigurationDefaults` | `UnityBuildPipelineDepthTests` | `static void TestBuildConfigurationDefaults()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 83 |
| `TestBuildFrameCameraFollowSync` | `CelGame2DDepthTests` | `static void TestBuildFrameCameraFollowSync()` | `YamaEngine.Tests/CelGame2DDepthTests.cs` | 87 |
| `TestBuildFrameCollectsSprites` | `CelGame2DDepthTests` | `static void TestBuildFrameCollectsSprites()` | `YamaEngine.Tests/CelGame2DDepthTests.cs` | 64 |
| `TestBuildFrameSyncsCamera` | `CelGame2DDepthTests` | `static void TestBuildFrameSyncsCamera()` | `YamaEngine.Tests/CelGame2DDepthTests.cs` | 77 |
| `TestBuildIntentPromptInjectsMentality` | `NpcBrainTests` | `static void TestBuildIntentPromptInjectsMentality()` | `YamaEngine.Tests/NpcBrainTests.cs` | 73 |
| `TestBuildPayloadEncodesMethodId` | `RpcEchoTarget` | `static void TestBuildPayloadEncodesMethodId()` | `YamaEngine.Tests/RpcEndToEndTests.cs` | 189 |
| `TestBuildPipelineDescsProduceRhiDescs` | `GpuPipelineTests` | `static void TestBuildPipelineDescsProduceRhiDescs()` | `YamaEngine.Tests/GpuPipelineTests.cs` | 130 |
| `TestBuildPipelineExportsPlayableDemoLayout` | `BuildTests` | `static void TestBuildPipelineExportsPlayableDemoLayout(string tempRoot)` | `YamaEngine.Tests/BuildTests.cs` | 15 |
| `TestBuildPipelineWritesBuildReport` | `BuildTests` | `static void TestBuildPipelineWritesBuildReport(string tempRoot)` | `YamaEngine.Tests/BuildTests.cs` | 46 |
| `TestBuildProjectionValid` | `CelCameraProjectionDepthTests` | `static void TestBuildProjectionValid()` | `YamaEngine.Tests/CelCameraProjectionDepthTests.cs` | 93 |
| `TestBuildStatusValues` | `UnityBuildPipelineDepthTests` | `static void TestBuildStatusValues()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 69 |
| `TestBuildTargetValues` | `UnityBuildPipelineDepthTests` | `static void TestBuildTargetValues()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 20 |
| `TestBuildTree` | `LLMIntelligenceDepthTests` | `static void TestBuildTree()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 319 |
| `TestBuildTypeValues` | `UnityBuildPipelineDepthTests` | `static void TestBuildTypeValues()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 36 |
| `TestBuildValidationAndCodeHealthDetectActionableIssues` | `RuntimeInfrastructureTests` | `static void TestBuildValidationAndCodeHealthDetectActionableIssues()` | `YamaEngine.Tests/RuntimeInfrastructureTests.cs` | 147 |
| `TestBuilderActionAndGoal` | `CelGOAPDepthTests` | `static void TestBuilderActionAndGoal()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 540 |
| `TestBuilderBlackboardCheckNode` | `CelBehaviorTreeV2DepthTests` | `static void TestBuilderBlackboardCheckNode()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 767 |
| `TestBuilderDecorators` | `CelBehaviorTreeV2DepthTests` | `static void TestBuilderDecorators()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 746 |
| `TestBuilderDynamicGoal` | `CelGOAPDepthTests` | `static void TestBuilderDynamicGoal()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 558 |
| `TestBuilderEmptyThrows` | `CelBehaviorTreeV2DepthTests` | `static void TestBuilderEmptyThrows()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 796 |
| `TestBuilderNested` | `CelBehaviorTreeV2DepthTests` | `static void TestBuilderNested()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 721 |
| `TestBuilderSelector` | `CelBehaviorTreeV2DepthTests` | `static void TestBuilderSelector()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 708 |
| `TestBuilderSimpleSequence` | `CelBehaviorTreeV2DepthTests` | `static void TestBuilderSimpleSequence()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 690 |
| `TestBuilderUnclosedThrows` | `CelBehaviorTreeV2DepthTests` | `static void TestBuilderUnclosedThrows()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 785 |
| `TestBuilderWaitAndMoveTo` | `CelBehaviorTreeV2DepthTests` | `static void TestBuilderWaitAndMoveTo()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 804 |
| `TestBundleBuildEntryDefaults` | `UnityBuildPipelineDepthTests` | `static void TestBundleBuildEntryDefaults()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 247 |
| `TestBundleClear` | `UnityAssetBundleDepthTests` | `static void TestBundleClear()` | `YamaEngine.Tests/UnityAssetBundleDepthTests.cs` | 172 |
| `TestBundleCompressionValues` | `UnityBuildPipelineDepthTests` | `static void TestBundleCompressionValues()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 259 |
| `TestBundleGetByName` | `UnityAssetBundleDepthTests` | `static void TestBundleGetByName()` | `YamaEngine.Tests/UnityAssetBundleDepthTests.cs` | 79 |
| `TestBundleLoadAllByType` | `UnityAssetBundleDepthTests` | `static void TestBundleLoadAllByType()` | `YamaEngine.Tests/UnityAssetBundleDepthTests.cs` | 107 |
| `TestBundleLoadOrCreate` | `UnityAssetBundleDepthTests` | `static void TestBundleLoadOrCreate()` | `YamaEngine.Tests/UnityAssetBundleDepthTests.cs` | 146 |
| `TestBundleLoadStateValues` | `UnityBuildPipelineDepthTests` | `static void TestBundleLoadStateValues()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 278 |
| `TestBundleLoadTyped` | `UnityAssetBundleDepthTests` | `static void TestBundleLoadTyped()` | `YamaEngine.Tests/UnityAssetBundleDepthTests.cs` | 127 |
| `TestBundleRegisterAndCount` | `UnityAssetBundleDepthTests` | `static void TestBundleRegisterAndCount()` | `YamaEngine.Tests/UnityAssetBundleDepthTests.cs` | 63 |
| `TestBundleRegisterOverwrite` | `UnityAssetBundleDepthTests` | `static void TestBundleRegisterOverwrite()` | `YamaEngine.Tests/UnityAssetBundleDepthTests.cs` | 93 |
| `TestBundleRuleTypeValues` | `UnityBuildPipelineDepthTests` | `static void TestBundleRuleTypeValues()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 267 |
| `TestBurstEmissionDeterministicCount` | `VFXTests` | `static void TestBurstEmissionDeterministicCount()` | `YamaEngine.Tests/VFXTests.cs` | 77 |
| `TestBusEffectiveVolumeCascade` | `AudioMixerDepthTests` | `static void TestBusEffectiveVolumeCascade()` | `YamaEngine.Tests/AudioMixerDepthTests.cs` | 25 |
| `TestButtonClickDownTrigger` | `UIControlsDepthTests` | `static void TestButtonClickDownTrigger()` | `YamaEngine.Tests/UIControlsDepthTests.cs` | 69 |
| `TestButtonClickUpDefault` | `UIControlsDepthTests` | `static void TestButtonClickUpDefault()` | `YamaEngine.Tests/UIControlsDepthTests.cs` | 47 |
| `TestButtonDesiredSize` | `UIControlsDepthTests` | `static void TestButtonDesiredSize()` | `YamaEngine.Tests/UIControlsDepthTests.cs` | 344 |
| `TestButtonDisabledIgnoresClick` | `UIControlsDepthTests` | `static void TestButtonDisabledIgnoresClick()` | `YamaEngine.Tests/UIControlsDepthTests.cs` | 104 |
| `TestButtonHoverStateTransition` | `UIControlsDepthTests` | `static void TestButtonHoverStateTransition()` | `YamaEngine.Tests/UIControlsDepthTests.cs` | 86 |
| `TestButtonNonLeftIgnored` | `UIControlsDepthTests` | `static void TestButtonNonLeftIgnored()` | `YamaEngine.Tests/UIControlsDepthTests.cs` | 122 |
| `TestBytesRoundTrip` | `BinarySerializerDepthTests` | `static void TestBytesRoundTrip()` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 87 |
| `TestCCDMode` | `UnityPhysicsDepthTests` | `static void TestCCDMode()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 204 |
| `TestCCDReachableConverges` | `IKTests` | `static void TestCCDReachableConverges()` | `YamaEngine.Tests/IKTests.cs` | 143 |
| `TestCCDUnreachableStretch` | `IKTests` | `static void TestCCDUnreachableStretch()` | `YamaEngine.Tests/IKTests.cs` | 164 |
| `TestCacheAddGetReturnsSameInstance` | `ResourceTests` | `static void TestCacheAddGetReturnsSameInstance()` | `YamaEngine.Tests/ResourceTests.cs` | 26 |
| `TestCacheClearDisposesAll` | `ResourceTests` | `static void TestCacheClearDisposesAll()` | `YamaEngine.Tests/ResourceTests.cs` | 117 |
| `TestCacheCount` | `GodotResourceLoaderTests` | `static void TestCacheCount()` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 248 |
| `TestCacheEvictionDisposesResource` | `ResourceTests` | `static void TestCacheEvictionDisposesResource()` | `YamaEngine.Tests/ResourceTests.cs` | 104 |
| `TestCacheEvictsLeastRecentlyUsed` | `ResourceTests` | `static void TestCacheEvictsLeastRecentlyUsed()` | `YamaEngine.Tests/ResourceTests.cs` | 48 |
| `TestCacheMissReturnsNull` | `ResourceTests` | `static void TestCacheMissReturnsNull()` | `YamaEngine.Tests/ResourceTests.cs` | 39 |
| `TestCachePathNormalization` | `ResourceTests` | `static void TestCachePathNormalization()` | `YamaEngine.Tests/ResourceTests.cs` | 143 |
| `TestCachePlainObjectNoDisposeCrash` | `ResourceTests` | `static void TestCachePlainObjectNoDisposeCrash()` | `YamaEngine.Tests/ResourceTests.cs` | 169 |
| `TestCacheReAddUpdatesExisting` | `ResourceTests` | `static void TestCacheReAddUpdatesExisting()` | `YamaEngine.Tests/ResourceTests.cs` | 74 |
| `TestCacheRemoveDisposesResource` | `ResourceTests` | `static void TestCacheRemoveDisposesResource()` | `YamaEngine.Tests/ResourceTests.cs` | 87 |
| `TestCacheTotalSizeBytesAccumulates` | `ResourceTests` | `static void TestCacheTotalSizeBytesAccumulates()` | `YamaEngine.Tests/ResourceTests.cs` | 131 |
| `TestCacheUnlimitedCapacity` | `ResourceTests` | `static void TestCacheUnlimitedCapacity()` | `YamaEngine.Tests/ResourceTests.cs` | 157 |
| `TestCalculateMassBox` | `UnityPhysicsDepthTests` | `static void TestCalculateMassBox()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 76 |
| `TestCalculateMassSphere` | `UnityPhysicsDepthTests` | `static void TestCalculateMassSphere()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 86 |
| `TestCallback` | `TweenLifecycleTests` | `static void TestCallback()` | `YamaEngine.Tests/TweenLifecycleTests.cs` | 85 |
| `TestCallbackOrder` | `TweenLifecycleTests` | `static void TestCallbackOrder()` | `YamaEngine.Tests/TweenLifecycleTests.cs` | 101 |
| `TestCamera2DCurrentSwitch` | `Sprite2DCameraTests` | `static void TestCamera2DCurrentSwitch()` | `YamaEngine.Tests/Sprite2DCameraTests.cs` | 210 |
| `TestCamera2DLimitBounds` | `Sprite2DCameraTests` | `static void TestCamera2DLimitBounds()` | `YamaEngine.Tests/Sprite2DCameraTests.cs` | 189 |
| `TestCamera2DWorldToScreen` | `Sprite2DCameraTests` | `static void TestCamera2DWorldToScreen()` | `YamaEngine.Tests/Sprite2DCameraTests.cs` | 155 |
| `TestCamera2DZoomProjection` | `Sprite2DCameraTests` | `static void TestCamera2DZoomProjection()` | `YamaEngine.Tests/Sprite2DCameraTests.cs` | 170 |
| `TestCameraClampBigWorld` | `CelRendering2DDepthTests` | `static void TestCameraClampBigWorld()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 300 |
| `TestCameraClampSmallWorld` | `CelRendering2DDepthTests` | `static void TestCameraClampSmallWorld()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 321 |
| `TestCameraDeadZoneBreak` | `CelRendering2DDepthTests` | `static void TestCameraDeadZoneBreak()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 271 |
| `TestCameraDeadZoneHolds` | `CelRendering2DDepthTests` | `static void TestCameraDeadZoneHolds()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 253 |
| `TestCameraDefaults` | `CelCameraProjectionDepthTests` | `static void TestCameraDefaults()` | `YamaEngine.Tests/CelCameraProjectionDepthTests.cs` | 12 |
| `TestCameraDefaults` | `CelRendering2DDepthTests` | `static void TestCameraDefaults()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 224 |
| `TestCameraDirectLerp` | `CelRendering2DDepthTests` | `static void TestCameraDirectLerp()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 285 |
| `TestCameraNoiseEvaluate` | `UnityCinemachineDepthTests` | `static void TestCameraNoiseEvaluate()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 203 |
| `TestCameraNoiseLayers` | `UnityCinemachineDepthTests` | `static void TestCameraNoiseLayers()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 211 |
| `TestCameraShakeDecay` | `CelRendering2DDepthTests` | `static void TestCameraShakeDecay()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 354 |
| `TestCameraShakeDefaults` | `UnityCinemachineDepthTests` | `static void TestCameraShakeDefaults()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 159 |
| `TestCameraShakeLifecycle` | `UnityCinemachineDepthTests` | `static void TestCameraShakeLifecycle()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 170 |
| `TestCameraShakeReset` | `UnityCinemachineDepthTests` | `static void TestCameraShakeReset()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 192 |
| `TestCameraShakeStopManual` | `UnityCinemachineDepthTests` | `static void TestCameraShakeStopManual()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 182 |
| `TestCameraSnapToTarget` | `CelRendering2DDepthTests` | `static void TestCameraSnapToTarget()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 239 |
| `TestCameraZeroDtNoOp` | `CelRendering2DDepthTests` | `static void TestCameraZeroDtNoOp()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 378 |
| `TestCameraZoomAffectsClamp` | `CelRendering2DDepthTests` | `static void TestCameraZoomAffectsClamp()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 338 |
| `TestCanvasLayerAddRemoveChild` | `CanvasLayerTests` | `static void TestCanvasLayerAddRemoveChild()` | `YamaEngine.Tests/CanvasLayerTests.cs` | 156 |
| `TestCanvasLayerFollowViewport` | `CanvasLayerTests` | `static void TestCanvasLayerFollowViewport()` | `YamaEngine.Tests/CanvasLayerTests.cs` | 107 |
| `TestCanvasLayerFollowViewportZoom` | `CanvasLayerTests` | `static void TestCanvasLayerFollowViewportZoom()` | `YamaEngine.Tests/CanvasLayerTests.cs` | 136 |
| `TestCanvasLayerGetVisibleLayers` | `CanvasLayerTests` | `static void TestCanvasLayerGetVisibleLayers()` | `YamaEngine.Tests/CanvasLayerTests.cs` | 51 |
| `TestCanvasLayerHiddenLayerSkippedInRenderOrder` | `CanvasLayerTests` | `static void TestCanvasLayerHiddenLayerSkippedInRenderOrder()` | `YamaEngine.Tests/CanvasLayerTests.cs` | 35 |
| `TestCanvasLayerOffsetTranslation` | `CanvasLayerTests` | `static void TestCanvasLayerOffsetTranslation()` | `YamaEngine.Tests/CanvasLayerTests.cs` | 70 |
| `TestCanvasLayerRotation90` | `CanvasLayerTests` | `static void TestCanvasLayerRotation90()` | `YamaEngine.Tests/CanvasLayerTests.cs` | 93 |
| `TestCanvasLayerScaleTransform` | `CanvasLayerTests` | `static void TestCanvasLayerScaleTransform()` | `YamaEngine.Tests/CanvasLayerTests.cs` | 81 |
| `TestCanvasLayerSortsByLayerAscending` | `CanvasLayerTests` | `static void TestCanvasLayerSortsByLayerAscending()` | `YamaEngine.Tests/CanvasLayerTests.cs` | 15 |
| `TestCanvasLayerStackLookup` | `CanvasLayerTests` | `static void TestCanvasLayerStackLookup()` | `YamaEngine.Tests/CanvasLayerTests.cs` | 173 |
| `TestCanvasLayerStackRemove` | `CanvasLayerTests` | `static void TestCanvasLayerStackRemove()` | `YamaEngine.Tests/CanvasLayerTests.cs` | 190 |
| `TestCapabilityMatrixIsWellFormed` | `RepoContractTests` | `void TestCapabilityMatrixIsWellFormed()` | `YamaEngine.Tests/RepoContractTests.cs` | 52 |
| `TestCapsuleCircleOverlap` | `Area2DTests` | `static void TestCapsuleCircleOverlap()` | `YamaEngine.Tests/Area2DTests.cs` | 123 |
| `TestCapsuleComputeWeight` | `PostProcessVolumeDepthTests` | `static void TestCapsuleComputeWeight()` | `YamaEngine.Tests/PostProcessVolumeDepthTests.cs` | 139 |
| `TestCapsuleShapeRaycastCylinderAndCaps` | `RaycastShapeTests` | `static void TestCapsuleShapeRaycastCylinderAndCaps()` | `YamaEngine.Tests/RaycastShapeTests.cs` | 149 |
| `TestCapturedFrameBytesPerPixel` | `MovieRenderAndPngTests` | `static void TestCapturedFrameBytesPerPixel()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 291 |
| `TestCascadeLinearEqualSpacing` | `DeferredRenderTests` | `static void TestCascadeLinearEqualSpacing()` | `YamaEngine.Tests/DeferredRenderTests.cs` | 76 |
| `TestCascadePracticalLogWeightBoundaries` | `DeferredRenderTests` | `static void TestCascadePracticalLogWeightBoundaries()` | `YamaEngine.Tests/DeferredRenderTests.cs` | 89 |
| `TestCascadePracticalSplitsMonotonic` | `DeferredRenderTests` | `static void TestCascadePracticalSplitsMonotonic()` | `YamaEngine.Tests/DeferredRenderTests.cs` | 54 |
| `TestCascadeSplitsAreMonotonic` | `DeferredAdvancedPipelineTests` | `static void TestCascadeSplitsAreMonotonic()` | `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs` | 33 |
| `TestCascadeSplitsCountClamped` | `DeferredAdvancedPipelineTests` | `static void TestCascadeSplitsCountClamped()` | `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs` | 60 |
| `TestCascadeSplitsCoverFullRange` | `DeferredAdvancedPipelineTests` | `static void TestCascadeSplitsCoverFullRange()` | `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs` | 50 |
| `TestCase` | `Gap` | `string TestCase` | `YamaEngine.Tests/KnownLimitations.cs` | 26 |
| `TestCategoriesMultiAndFallback` | `DataAssetDepthTests` | `static void TestCategoriesMultiAndFallback()` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 58 |
| `TestCbufferLayout` | `StandardShaderDepthTests` | `static void TestCbufferLayout()` | `YamaEngine.Tests/StandardShaderDepthTests.cs` | 154 |
| `TestCbufferLittleEndian` | `StandardShaderDepthTests` | `static void TestCbufferLittleEndian()` | `YamaEngine.Tests/StandardShaderDepthTests.cs` | 207 |
| `TestCenterAnchorRect` | `UILayoutDepthTests` | `static void TestCenterAnchorRect()` | `YamaEngine.Tests/UILayoutDepthTests.cs` | 52 |
| `TestChain` | `TweenLifecycleTests` | `static void TestChain()` | `YamaEngine.Tests/TweenLifecycleTests.cs` | 171 |
| `TestChangeShaderMarksDirty` | `ShaderMaterialTests` | `static void TestChangeShaderMarksDirty()` | `YamaEngine.Tests/ShaderMaterialTests.cs` | 177 |
| `TestChaseActionDefaults` | `AIControllerDepthTests` | `static void TestChaseActionDefaults()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 272 |
| `TestCheckBoxThreeState` | `UIControlsDepthTests` | `static void TestCheckBoxThreeState()` | `YamaEngine.Tests/UIControlsDepthTests.cs` | 214 |
| `TestCheckBoxToggle` | `UIControlsDepthTests` | `static void TestCheckBoxToggle()` | `YamaEngine.Tests/UIControlsDepthTests.cs` | 192 |
| `TestChildRotationPropagatesFromParent` | `SceneTreeTests` | `static void TestChildRotationPropagatesFromParent()` | `YamaEngine.Tests/SceneTreeTests.cs` | 95 |
| `TestChildScalePropagatesFromParent` | `SceneTreeTests` | `static void TestChildScalePropagatesFromParent()` | `YamaEngine.Tests/SceneTreeTests.cs` | 112 |
| `TestChildWorldPositionComposesParent` | `SceneTreeTests` | `static void TestChildWorldPositionComposesParent()` | `YamaEngine.Tests/SceneTreeTests.cs` | 80 |
| `TestChunkAddRemove` | `MassCrowdDepthTests` | `static void TestChunkAddRemove()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 71 |
| `TestChunkAgentView` | `MassCrowdDepthTests` | `static void TestChunkAgentView()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 93 |
| `TestChunkCapacity` | `MassCrowdDepthTests` | `static void TestChunkCapacity()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 66 |
| `TestChunkFill` | `MassCrowdDepthTests` | `static void TestChunkFill()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 84 |
| `TestCircleCircleDepthAndNormal` | `CelPhysics2DDepthTests` | `static void TestCircleCircleDepthAndNormal()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 142 |
| `TestCircleCircleOverlap` | `Area2DTests` | `static void TestCircleCircleOverlap()` | `YamaEngine.Tests/Area2DTests.cs` | 29 |
| `TestCircleCircleSeparate` | `Area2DTests` | `static void TestCircleCircleSeparate()` | `YamaEngine.Tests/Area2DTests.cs` | 48 |
| `TestCircleCircleSeparate` | `CelPhysics2DDepthTests` | `static void TestCircleCircleSeparate()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 133 |
| `TestCircleMass` | `CelPhysics2DDepthTests` | `static void TestCircleMass()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 16 |
| `TestCircleRadiusAndAngle` | `FormationTests` | `static void TestCircleRadiusAndAngle()` | `YamaEngine.Tests/FormationTests.cs` | 71 |
| `TestCircleRectOverlap` | `Area2DTests` | `static void TestCircleRectOverlap()` | `YamaEngine.Tests/Area2DTests.cs` | 109 |
| `TestClampModifierBounds` | `InputTests` | `static void TestClampModifierBounds()` | `YamaEngine.Tests/InputTests.cs` | 89 |
| `TestClear` | `CelParticleSystem2DDepthTests` | `static void TestClear()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 208 |
| `TestClear` | `CelSpriteAtlasDepthTests` | `static void TestClear()` | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 184 |
| `TestClear` | `EnhancedPerceptionDepthTests` | `static void TestClear()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 548 |
| `TestClearAllAnimations` | `AnimatedSpriteEditorTests` | `static void TestClearAllAnimations()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 135 |
| `TestClearCache` | `GodotResourceLoaderTests` | `static void TestClearCache()` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 130 |
| `TestClearClipData` | `CanvasItemClipTests` | `static void TestClearClipData()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 248 |
| `TestClearDrawCommandsEmptiesBuffer` | `CanvasItemDrawTests` | `static void TestClearDrawCommandsEmptiesBuffer()` | `YamaEngine.Tests/CanvasItemDrawTests.cs` | 99 |
| `TestClearLayer` | `TileMapTests` | `static void TestClearLayer()` | `YamaEngine.Tests/TileMapTests.cs` | 83 |
| `TestClearLayerAndGetUsedCells` | `TileMapDepthTests` | `static void TestClearLayerAndGetUsedCells()` | `YamaEngine.Tests/TileMapDepthTests.cs` | 118 |
| `TestClearParameters` | `ShaderMaterialTests` | `static void TestClearParameters()` | `YamaEngine.Tests/ShaderMaterialTests.cs` | 147 |
| `TestClearResetsState` | `VulkanBackendTests` | `static void TestClearResetsState()` | `YamaEngine.Tests/VulkanBackendTests.cs` | 91 |
| `TestClearShotCameraDefaults` | `UnityCinemachineDepthTests` | `static void TestClearShotCameraDefaults()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 474 |
| `TestClearShotCameraEvaluatesBest` | `UnityCinemachineDepthTests` | `static void TestClearShotCameraEvaluatesBest()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 483 |
| `TestClearThreadedTasks` | `GodotResourceLoaderTests` | `static void TestClearThreadedTasks()` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 235 |
| `TestClientPredictorAdvancesState` | `NetworkTests` | `static void TestClientPredictorAdvancesState()` | `YamaEngine.Tests/NetworkTests.cs` | 149 |
| `TestClientPredictorCorrectionOnMismatch` | `NetworkTests` | `static void TestClientPredictorCorrectionOnMismatch()` | `YamaEngine.Tests/NetworkTests.cs` | 181 |
| `TestClientPredictorNoCorrectionOnMatch` | `NetworkTests` | `static void TestClientPredictorNoCorrectionOnMatch()` | `YamaEngine.Tests/NetworkTests.cs` | 169 |
| `TestClipAddFramesBatch` | `CelShading2DDepthTests` | `static void TestClipAddFramesBatch()` | `YamaEngine.Tests/CelShading2DDepthTests.cs` | 288 |
| `TestClipDuration` | `CelSkeletalAnimation2DDepthTests` | `static void TestClipDuration()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 192 |
| `TestClipFramesAndDuration` | `CelShading2DDepthTests` | `static void TestClipFramesAndDuration()` | `YamaEngine.Tests/CelShading2DDepthTests.cs` | 62 |
| `TestClipModeAndDrawStillClips` | `CanvasItemClipTests` | `static void TestClipModeAndDrawStillClips()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 261 |
| `TestClipRectDefaultFallback` | `CanvasItemClipTests` | `static void TestClipRectDefaultFallback()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 124 |
| `TestClipRectFallbackToVisibilityRect` | `CanvasItemClipTests` | `static void TestClipRectFallbackToVisibilityRect()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 113 |
| `TestClipRectLocal` | `CanvasItemClipTests` | `static void TestClipRectLocal()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 61 |
| `TestClipSampleMultiTrack` | `CelSkeletalAnimation2DDepthTests` | `static void TestClipSampleMultiTrack()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 207 |
| `TestClippedWhenOutside` | `CanvasItemClipTests` | `static void TestClippedWhenOutside()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 147 |
| `TestCloneIsolation` | `Light2DDepthTests` | `static void TestCloneIsolation()` | `YamaEngine.Tests/Light2DDepthTests.cs` | 231 |
| `TestClosestPtPointSegment` | `NavMeshBakingRealDepthTests` | `static void TestClosestPtPointSegment()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 94 |
| `TestClosestPtPointSegmentDegenerate` | `NavMeshBakingRealDepthTests` | `static void TestClosestPtPointSegmentDegenerate()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 115 |
| `TestCoCFarFieldMonotonicSaturates` | `DepthOfFieldTests` | `static void TestCoCFarFieldMonotonicSaturates()` | `YamaEngine.Tests/DepthOfFieldTests.cs` | 42 |
| `TestCoCFocusPlaneZero` | `DepthOfFieldTests` | `static void TestCoCFocusPlaneZero()` | `YamaEngine.Tests/DepthOfFieldTests.cs` | 20 |
| `TestCoCNearFieldMonotonicSaturates` | `DepthOfFieldTests` | `static void TestCoCNearFieldMonotonicSaturates()` | `YamaEngine.Tests/DepthOfFieldTests.cs` | 29 |
| `TestCodeGenFresnel` | `ShaderGraphDepthTests` | `static void TestCodeGenFresnel()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 384 |
| `TestCodeGenLerpDefaults` | `ShaderGraphDepthTests` | `static void TestCodeGenLerpDefaults()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 398 |
| `TestCodeGenPbrMaster` | `ShaderGraphDepthTests` | `static void TestCodeGenPbrMaster()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 364 |
| `TestCodeGenTextureSample` | `ShaderGraphDepthTests` | `static void TestCodeGenTextureSample()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 413 |
| `TestCodeOptimizationValues` | `UnityBuildPipelineDepthTests` | `static void TestCodeOptimizationValues()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 51 |
| `TestCodeOssMinimalProfileIsPinnedAndTuanIsCallable` | `RepoContractTests` | `void TestCodeOssMinimalProfileIsPinnedAndTuanIsCallable()` | `YamaEngine.Tests/RepoContractTests.cs` | 319 |
| `TestCodeOssUpstreamLockPinnedAndCleanProduct` | `RepoContractTests` | `void TestCodeOssUpstreamLockPinnedAndCleanProduct()` | `YamaEngine.Tests/RepoContractTests.cs` | 206 |
| `TestCodeWorkspaceGeneratorCreatesVsCodeCompatibleProject` | `EditorTests` | `static void TestCodeWorkspaceGeneratorCreatesVsCodeCompatibleProject(string tempRoot)` | `YamaEngine.Tests/EditorTests.cs` | 90 |
| `TestCohesionBehaviorSeeksGroupCenter` | `AITests` | `static void TestCohesionBehaviorSeeksGroupCenter()` | `YamaEngine.Tests/AITests.cs` | 155 |
| `TestColliderBox` | `UnityPhysicsDepthTests` | `static void TestColliderBox()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 125 |
| `TestColliderBoxCenter` | `UnityPhysicsDepthTests` | `static void TestColliderBoxCenter()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 137 |
| `TestColliderCapsule` | `UnityPhysicsDepthTests` | `static void TestColliderCapsule()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 152 |
| `TestColliderRaycastFlatGround` | `TerrainDepthTests` | `static void TestColliderRaycastFlatGround()` | `YamaEngine.Tests/TerrainDepthTests.cs` | 148 |
| `TestColliderSampleEmbedded` | `TerrainDepthTests` | `static void TestColliderSampleEmbedded()` | `YamaEngine.Tests/TerrainDepthTests.cs` | 159 |
| `TestColliderSphere` | `UnityPhysicsDepthTests` | `static void TestColliderSphere()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 144 |
| `TestCollisionMaskFilter` | `KinematicBody2DTests` | `static void TestCollisionMaskFilter()` | `YamaEngine.Tests/KinematicBody2DTests.cs` | 165 |
| `TestCollisionMaskFilter` | `RigidBody2DTests` | `static void TestCollisionMaskFilter()` | `YamaEngine.Tests/RigidBody2DTests.cs` | 210 |
| `TestCollisionMaskHit` | `KinematicBody2DTests` | `static void TestCollisionMaskHit()` | `YamaEngine.Tests/KinematicBody2DTests.cs` | 192 |
| `TestColorCurveCustomGradient` | `ShurikenParticleDepthTests` | `static void TestColorCurveCustomGradient()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 160 |
| `TestColorCurveDefault` | `ShurikenParticleDepthTests` | `static void TestColorCurveDefault()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 135 |
| `TestColorFixed` | `CPUParticles2DTests` | `static void TestColorFixed()` | `YamaEngine.Tests/CPUParticles2DTests.cs` | 249 |
| `TestColorGradingContrast` | `UnityPostProcessDepthTests` | `static void TestColorGradingContrast()` | `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 195 |
| `TestColorGradingDesaturate` | `UnityPostProcessDepthTests` | `static void TestColorGradingDesaturate()` | `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 174 |
| `TestColorGradingIdentity` | `UnityPostProcessDepthTests` | `static void TestColorGradingIdentity()` | `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 161 |
| `TestColorGradingSaturationBoost` | `UnityPostProcessDepthTests` | `static void TestColorGradingSaturationBoost()` | `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 185 |
| `TestColorGradingTemperature` | `UnityPostProcessDepthTests` | `static void TestColorGradingTemperature()` | `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 207 |
| `TestColorInterpolation` | `CelParticleSystem2DDepthTests` | `static void TestColorInterpolation()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 125 |
| `TestColorModuleDefaultAlphaFade` | `ShurikenParticleDepthTests` | `static void TestColorModuleDefaultAlphaFade()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 150 |
| `TestColorModuleFadeAlpha` | `ShurikenParticleDepthTests` | `static void TestColorModuleFadeAlpha()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 401 |
| `TestColorParameter` | `ShaderMaterialTests` | `static void TestColorParameter()` | `YamaEngine.Tests/ShaderMaterialTests.cs` | 114 |
| `TestColorRampEmpty` | `CPUParticles2DTests` | `static void TestColorRampEmpty()` | `YamaEngine.Tests/CPUParticles2DTests.cs` | 303 |
| `TestColorRampGradient` | `CPUParticles2DTests` | `static void TestColorRampGradient()` | `YamaEngine.Tests/CPUParticles2DTests.cs` | 213 |
| `TestColorRampSingleStop` | `CPUParticles2DTests` | `static void TestColorRampSingleStop()` | `YamaEngine.Tests/CPUParticles2DTests.cs` | 293 |
| `TestColorSpaceValues` | `UnityColorGradingDepthTests` | `static void TestColorSpaceValues()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 42 |
| `TestColumnAlongNegativeZ` | `FormationTests` | `static void TestColumnAlongNegativeZ()` | `YamaEngine.Tests/FormationTests.cs` | 43 |
| `TestCombFeedbackClamp` | `AudioDSPRealDepthTests` | `static void TestCombFeedbackClamp()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 376 |
| `TestCombImpulseDecay` | `AudioDSPRealDepthTests` | `static void TestCombImpulseDecay()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 394 |
| `TestCombZeroInputSilence` | `AudioDSPRealDepthTests` | `static void TestCombZeroInputSilence()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 386 |
| `TestCombineFrictionAverage` | `UnityPhysicsDepthTests` | `static void TestCombineFrictionAverage()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 44 |
| `TestCombineFrictionMax` | `UnityPhysicsDepthTests` | `static void TestCombineFrictionMax()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 60 |
| `TestCombineFrictionMin` | `UnityPhysicsDepthTests` | `static void TestCombineFrictionMin()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 52 |
| `TestCombineHandleWaitsAllPrerequisites` | `JobsTests` | `static void TestCombineHandleWaitsAllPrerequisites()` | `YamaEngine.Tests/JobsTests.cs` | 69 |
| `TestCombineRestitutionMultiply` | `UnityPhysicsDepthTests` | `static void TestCombineRestitutionMultiply()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 68 |
| `TestComboBoxSelection` | `UIControlsDepthTests` | `static void TestComboBoxSelection()` | `YamaEngine.Tests/UIControlsDepthTests.cs` | 230 |
| `TestCommunicationAIMessageDefaults` | `AIControllerDepthTests` | `static void TestCommunicationAIMessageDefaults()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 609 |
| `TestCommunicationBroadcastToTeam` | `AIControllerDepthTests` | `static void TestCommunicationBroadcastToTeam()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 574 |
| `TestCommunicationDefaults` | `AIControllerDepthTests` | `static void TestCommunicationDefaults()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 546 |
| `TestCommunicationMessageExpiry` | `AIControllerDepthTests` | `static void TestCommunicationMessageExpiry()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 595 |
| `TestCommunicationRegisterMember` | `AIControllerDepthTests` | `static void TestCommunicationRegisterMember()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 553 |
| `TestCommunicationUnregisterMember` | `AIControllerDepthTests` | `static void TestCommunicationUnregisterMember()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 563 |
| `TestCompactHeightfieldAddSpan` | `AdvancedNavigationDepthTests` | `static void TestCompactHeightfieldAddSpan()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 57 |
| `TestCompactHeightfieldConstruction` | `AdvancedNavigationDepthTests` | `static void TestCompactHeightfieldConstruction()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 24 |
| `TestCompactHeightfieldIndex` | `AdvancedNavigationDepthTests` | `static void TestCompactHeightfieldIndex()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 48 |
| `TestCompactHeightfieldWithSpanCount` | `AdvancedNavigationDepthTests` | `static void TestCompactHeightfieldWithSpanCount()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 36 |
| `TestCompactSpanConnections` | `NavMeshBakingRealDepthTests` | `static void TestCompactSpanConnections()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 343 |
| `TestCompactSpanMaxConnections` | `NavMeshBakingRealDepthTests` | `static void TestCompactSpanMaxConnections()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 363 |
| `TestCompareToNull` | `UnityPackageVersionDepthTests` | `static void TestCompareToNull()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 200 |
| `TestCompareToPrecedence` | `UnityPackageVersionDepthTests` | `static void TestCompareToPrecedence()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 166 |
| `TestCompareToPrereleaseBeforeRelease` | `UnityPackageVersionDepthTests` | `static void TestCompareToPrereleaseBeforeRelease()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 181 |
| `TestCompareToPrereleaseLexical` | `UnityPackageVersionDepthTests` | `static void TestCompareToPrereleaseLexical()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 191 |
| `TestCompareVersionsAdded` | `UnityBundleVersionDepthTests` | `static void TestCompareVersionsAdded()` | `ci/quarantine-tests/UnityBundleVersionDepthTests.cs` | 140 |
| `TestCompareVersionsMixed` | `UnityBundleVersionDepthTests` | `static void TestCompareVersionsMixed()` | `ci/quarantine-tests/UnityBundleVersionDepthTests.cs` | 223 |
| `TestCompareVersionsModified` | `UnityBundleVersionDepthTests` | `static void TestCompareVersionsModified()` | `ci/quarantine-tests/UnityBundleVersionDepthTests.cs` | 183 |
| `TestCompareVersionsNoDiff` | `UnityBundleVersionDepthTests` | `static void TestCompareVersionsNoDiff()` | `ci/quarantine-tests/UnityBundleVersionDepthTests.cs` | 121 |
| `TestCompareVersionsRemoved` | `UnityBundleVersionDepthTests` | `static void TestCompareVersionsRemoved()` | `ci/quarantine-tests/UnityBundleVersionDepthTests.cs` | 163 |
| `TestCompareVersionsSameHashNoMod` | `UnityBundleVersionDepthTests` | `static void TestCompareVersionsSameHashNoMod()` | `ci/quarantine-tests/UnityBundleVersionDepthTests.cs` | 204 |
| `TestComponentAwakeRunsOnAdd` | `SceneTreeTests` | `static void TestComponentAwakeRunsOnAdd()` | `YamaEngine.Tests/SceneTreeTests.cs` | 255 |
| `TestComponentDefaults` | `EnhancedPerceptionDepthTests` | `static void TestComponentDefaults()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 379 |
| `TestComponentQueryAPI` | `SceneTreeTests` | `static void TestComponentQueryAPI()` | `YamaEngine.Tests/SceneTreeTests.cs` | 284 |
| `TestComponentRemoveCallsDestroy` | `SceneTreeTests` | `static void TestComponentRemoveCallsDestroy()` | `YamaEngine.Tests/SceneTreeTests.cs` | 266 |
| `TestComponentSetTransformProviders` | `EnhancedPerceptionDepthTests` | `static void TestComponentSetTransformProviders()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 396 |
| `TestComponentUniquenessEnforced` | `SceneTreeTests` | `static void TestComponentUniquenessEnforced()` | `YamaEngine.Tests/SceneTreeTests.cs` | 227 |
| `TestComponentWithOwner` | `EnhancedPerceptionDepthTests` | `static void TestComponentWithOwner()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 389 |
| `TestCompoundShapeRaycastNearestChild` | `RaycastShapeTests` | `static void TestCompoundShapeRaycastNearestChild()` | `YamaEngine.Tests/RaycastShapeTests.cs` | 180 |
| `TestCompressDecompress` | `BinarySerializerDepthTests` | `static void TestCompressDecompress()` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 198 |
| `TestCompressionAlgorithmValues` | `UnityBuildPipelineDepthTests` | `static void TestCompressionAlgorithmValues()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 60 |
| `TestCompressorAboveThresholdCompresses` | `AudioDSPRealDepthTests` | `static void TestCompressorAboveThresholdCompresses()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 619 |
| `TestCompressorBelowThresholdNoCompression` | `AudioDSPRealDepthTests` | `static void TestCompressorBelowThresholdNoCompression()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 607 |
| `TestCompressorDefaults` | `AudioDSPRealDepthTests` | `static void TestCompressorDefaults()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 581 |
| `TestCompressorRatioClamp` | `AudioDSPRealDepthTests` | `static void TestCompressorRatioClamp()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 593 |
| `TestCompressorReleaseClamp` | `AudioDSPRealDepthTests` | `static void TestCompressorReleaseClamp()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 600 |
| `TestCompressorReset` | `AudioDSPRealDepthTests` | `static void TestCompressorReset()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 634 |
| `TestComputeAABBEmptyThrows` | `FoundationalDepthTests` | `static void TestComputeAABBEmptyThrows()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 164 |
| `TestComputeDoesNotMutate` | `Camera2DDragMarginTests` | `static void TestComputeDoesNotMutate()` | `YamaEngine.Tests/Camera2DDragMarginTests.cs` | 129 |
| `TestConditionPassesAndFails` | `CelBehaviorTreeV2DepthTests` | `static void TestConditionPassesAndFails()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 505 |
| `TestConditionTransition` | `CelAnimStateMachine2DDepthTests` | `static void TestConditionTransition()` | `YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs` | 100 |
| `TestConfigCtor` | `LLMIntelligenceDepthTests` | `static void TestConfigCtor()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 61 |
| `TestConfigDefaults` | `LLMIntelligenceDepthTests` | `static void TestConfigDefaults()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 46 |
| `TestConfigDefaults` | `MassCrowdDepthTests` | `static void TestConfigDefaults()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 567 |
| `TestConfigRoundtrip` | `AiNpcIntegrationTests` | `static void TestConfigRoundtrip(string tempRoot)` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 25 |
| `TestConfigureFromFileInitializesAndReports` | `PackageCrashReportingTests` | `static void TestConfigureFromFileInitializesAndReports()` | `YamaEngine.Tests/PackageCrashReportingTests.cs` | 112 |
| `TestConnectFanoutFromOutput` | `ShaderGraphDepthTests` | `static void TestConnectFanoutFromOutput()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 194 |
| `TestConnectIncompatibleTypes` | `ShaderGraphDepthTests` | `static void TestConnectIncompatibleTypes()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 164 |
| `TestConnectReplacesExisting` | `ShaderGraphDepthTests` | `static void TestConnectReplacesExisting()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 177 |
| `TestConnectSuccess` | `ShaderGraphDepthTests` | `static void TestConnectSuccess()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 150 |
| `TestConnectedRegistersPlayerAndLobbyState` | `NetworkSessionManagerTests` | `static void TestConnectedRegistersPlayerAndLobbyState()` | `YamaEngine.Tests/NetworkSessionManagerTests.cs` | 26 |
| `TestConnectionMoveUpdatesRelevance` | `ReplicationGraphTests` | `static void TestConnectionMoveUpdatesRelevance()` | `YamaEngine.Tests/ReplicationGraphTests.cs` | 82 |
| `TestConsiderationDisabledReturnsOne` | `UtilityAIAndPathSmootherTests` | `static void TestConsiderationDisabledReturnsOne()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 105 |
| `TestConsiderationInvertInput` | `UtilityAIAndPathSmootherTests` | `static void TestConsiderationInvertInput()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 88 |
| `TestConsiderationWeightPow` | `UtilityAIAndPathSmootherTests` | `static void TestConsiderationWeightPow()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 75 |
| `TestConstruction` | `Navigation2DTests` | `static void TestConstruction()` | `YamaEngine.Tests/Navigation2DTests.cs` | 34 |
| `TestContactEventFires` | `CelPhysics2DDepthTests` | `static void TestContactEventFires()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 225 |
| `TestContainsAndTryGet` | `CelSpriteAtlasDepthTests` | `static void TestContainsAndTryGet()` | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 136 |
| `TestContextDefaults` | `CelEQSDepthTests` | `static void TestContextDefaults()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 63 |
| `TestContextMemory` | `CelGOAPDepthTests` | `static void TestContextMemory()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 230 |
| `TestContextSetQuerier` | `CelEQSDepthTests` | `static void TestContextSetQuerier()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 73 |
| `TestContinuousEmission` | `CPUParticles2DTests` | `static void TestContinuousEmission()` | `YamaEngine.Tests/CPUParticles2DTests.cs` | 53 |
| `TestContinuousEmissionOneSecond` | `CPUParticles2DTests` | `static void TestContinuousEmissionOneSecond()` | `YamaEngine.Tests/CPUParticles2DTests.cs` | 63 |
| `TestContinuousOverlap` | `CPUParticles2DTests` | `static void TestContinuousOverlap()` | `YamaEngine.Tests/CPUParticles2DTests.cs` | 313 |
| `TestContrastIncrease` | `UnityColorGradingDepthTests` | `static void TestContrastIncrease()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 148 |
| `TestControlRigEvaluateWritesBones` | `ControlRigEvaluationTests` | `static void TestControlRigEvaluateWritesBones()` | `YamaEngine.Tests/ControlRigEvaluationTests.cs` | 196 |
| `TestControllerDefaultActionsRegistered` | `AIControllerDepthTests` | `static void TestControllerDefaultActionsRegistered()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 642 |
| `TestControllerDefaultStatesRegistered` | `AIControllerDepthTests` | `static void TestControllerDefaultStatesRegistered()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 633 |
| `TestControllerDefaults` | `AIControllerDepthTests` | `static void TestControllerDefaults()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 622 |
| `TestControllerForceState` | `AIControllerDepthTests` | `static void TestControllerForceState()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 663 |
| `TestControllerOnStateChanged` | `AIControllerDepthTests` | `static void TestControllerOnStateChanged()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 670 |
| `TestControllerTeamRegistration` | `AIControllerDepthTests` | `static void TestControllerTeamRegistration()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 649 |
| `TestConvergesToTarget` | `Camera2DSmoothingDepthTests` | `static void TestConvergesToTarget()` | `YamaEngine.Tests/Camera2DSmoothingDepthTests.cs` | 102 |
| `TestConversationAppend` | `LLMIntelligenceDepthTests` | `static void TestConversationAppend()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 106 |
| `TestConversationClear` | `LLMIntelligenceDepthTests` | `static void TestConversationClear()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 154 |
| `TestConversationId` | `LLMIntelligenceDepthTests` | `static void TestConversationId()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 164 |
| `TestConversationSetSystem` | `LLMIntelligenceDepthTests` | `static void TestConversationSetSystem()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 115 |
| `TestConversationTruncateDropsOld` | `LLMIntelligenceDepthTests` | `static void TestConversationTruncateDropsOld()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 143 |
| `TestConversationTruncateKeepsSystem` | `LLMIntelligenceDepthTests` | `static void TestConversationTruncateKeepsSystem()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 128 |
| `TestConvexComputeWeight` | `PostProcessVolumeDepthTests` | `static void TestConvexComputeWeight()` | `YamaEngine.Tests/PostProcessVolumeDepthTests.cs` | 165 |
| `TestConvexHullFallback` | `BlendSpace3DTests` | `static void TestConvexHullFallback()` | `YamaEngine.Tests/BlendSpace3DTests.cs` | 122 |
| `TestCookShaderEmptyVariantListProducesHeaderOnly` | `ShaderCompileIntegrationTests` | `static void TestCookShaderEmptyVariantListProducesHeaderOnly()` | `YamaEngine.Tests/ShaderCompileIntegrationTests.cs` | 118 |
| `TestCookShaderProducesWellFormedBlob` | `ShaderCompileIntegrationTests` | `static void TestCookShaderProducesWellFormedBlob()` | `YamaEngine.Tests/ShaderCompileIntegrationTests.cs` | 48 |
| `TestCookShaderVariantsDistinct` | `ShaderCompileIntegrationTests` | `static void TestCookShaderVariantsDistinct()` | `YamaEngine.Tests/ShaderCompileIntegrationTests.cs` | 77 |
| `TestCookTextureHugeSizeThrows` | `BuildPipelineDepthTests` | `static void TestCookTextureHugeSizeThrows()` | `YamaEngine.Tests/BuildPipelineDepthTests.cs` | 37 |
| `TestCookTextureInvalidChannelsThrows` | `BuildPipelineDepthTests` | `static void TestCookTextureInvalidChannelsThrows()` | `YamaEngine.Tests/BuildPipelineDepthTests.cs` | 54 |
| `TestCookTextureNegativeSizeThrows` | `BuildPipelineDepthTests` | `static void TestCookTextureNegativeSizeThrows()` | `YamaEngine.Tests/BuildPipelineDepthTests.cs` | 46 |
| `TestCookTextureNullSourceThrows` | `BuildPipelineDepthTests` | `static void TestCookTextureNullSourceThrows()` | `YamaEngine.Tests/BuildPipelineDepthTests.cs` | 74 |
| `TestCookTextureSourceTooSmallThrows` | `BuildPipelineDepthTests` | `static void TestCookTextureSourceTooSmallThrows()` | `YamaEngine.Tests/BuildPipelineDepthTests.cs` | 64 |
| `TestCookTextureValid` | `BuildPipelineDepthTests` | `static void TestCookTextureValid()` | `YamaEngine.Tests/BuildPipelineDepthTests.cs` | 20 |
| `TestCookTextureZeroSizeThrows` | `BuildPipelineDepthTests` | `static void TestCookTextureZeroSizeThrows()` | `YamaEngine.Tests/BuildPipelineDepthTests.cs` | 29 |
| `TestCoolDownBlocksAfterSuccess` | `CelBehaviorTreeV2DepthTests` | `static void TestCoolDownBlocksAfterSuccess()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 402 |
| `TestCoordinateConversion` | `TileMapDepthTests` | `static void TestCoordinateConversion()` | `YamaEngine.Tests/TileMapDepthTests.cs` | 144 |
| `TestCoroutineBasicAdvanceAndComplete` | `CoroutineTests` | `static void TestCoroutineBasicAdvanceAndComplete()` | `YamaEngine.Tests/CoroutineTests.cs` | 24 |
| `TestCoroutineCustomYield` | `UnityCoroutineYieldDepthTests` | `static void TestCoroutineCustomYield()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 255 |
| `TestCoroutineExceptionTerminates` | `CoroutineTests` | `static void TestCoroutineExceptionTerminates()` | `YamaEngine.Tests/CoroutineTests.cs` | 194 |
| `TestCoroutineNested` | `UnityCoroutineYieldDepthTests` | `static void TestCoroutineNested()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 227 |
| `TestCoroutineNestedSubRoutine` | `CoroutineTests` | `static void TestCoroutineNestedSubRoutine()` | `YamaEngine.Tests/CoroutineTests.cs` | 111 |
| `TestCoroutineNullYield` | `UnityCoroutineYieldDepthTests` | `static void TestCoroutineNullYield()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 181 |
| `TestCoroutineOneFrame` | `UnityCoroutineYieldDepthTests` | `static void TestCoroutineOneFrame()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 95 |
| `TestCoroutinePauseAndResume` | `CoroutineTests` | `static void TestCoroutinePauseAndResume()` | `YamaEngine.Tests/CoroutineTests.cs` | 140 |
| `TestCoroutineStartState` | `UnityCoroutineYieldDepthTests` | `static void TestCoroutineStartState()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 83 |
| `TestCoroutineStopAll` | `CoroutineTests` | `static void TestCoroutineStopAll()` | `YamaEngine.Tests/CoroutineTests.cs` | 217 |
| `TestCoroutineStopAll` | `UnityCoroutineYieldDepthTests` | `static void TestCoroutineStopAll()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 216 |
| `TestCoroutineStopCoroutine` | `CoroutineTests` | `static void TestCoroutineStopCoroutine()` | `YamaEngine.Tests/CoroutineTests.cs` | 169 |
| `TestCoroutineStopEarly` | `UnityCoroutineYieldDepthTests` | `static void TestCoroutineStopEarly()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 196 |
| `TestCoroutineWaitEndOfFrame` | `UnityCoroutineYieldDepthTests` | `static void TestCoroutineWaitEndOfFrame()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 145 |
| `TestCoroutineWaitFixedUpdate` | `UnityCoroutineYieldDepthTests` | `static void TestCoroutineWaitFixedUpdate()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 164 |
| `TestCoroutineWaitForFrames` | `CoroutineTests` | `static void TestCoroutineWaitForFrames()` | `YamaEngine.Tests/CoroutineTests.cs` | 83 |
| `TestCoroutineWaitForSeconds` | `UnityCoroutineYieldDepthTests` | `static void TestCoroutineWaitForSeconds()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 106 |
| `TestCoroutineWaitForSignal` | `CoroutineTests` | `static void TestCoroutineWaitForSignal()` | `YamaEngine.Tests/CoroutineTests.cs` | 236 |
| `TestCoroutineWaitForSignalDisconnectOnStop` | `CoroutineTests` | `static void TestCoroutineWaitForSignalDisconnectOnStop()` | `YamaEngine.Tests/CoroutineTests.cs` | 268 |
| `TestCoroutineWaitSecondsFixedPhase` | `UnityCoroutineYieldDepthTests` | `static void TestCoroutineWaitSecondsFixedPhase()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 127 |
| `TestCoroutineWaitUntilPredicate` | `CoroutineTests` | `static void TestCoroutineWaitUntilPredicate()` | `YamaEngine.Tests/CoroutineTests.cs` | 57 |
| `TestCoverInteractionExists` | `SmartObjectsDepthTests` | `static void TestCoverInteractionExists()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 728 |
| `TestCoverNoBlock` | `CelEQSDepthTests` | `static void TestCoverNoBlock()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 395 |
| `TestCoverWithBlock` | `CelEQSDepthTests` | `static void TestCoverWithBlock()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 385 |
| `TestCpuSkinningBindPoseIdentity` | `SkinningDepthTests` | `static void TestCpuSkinningBindPoseIdentity()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 199 |
| `TestCpuSkinningDeformMovesVertices` | `SkinningDepthTests` | `static void TestCpuSkinningDeformMovesVertices()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 217 |
| `TestCpuSkinningDeformRotatesVertices` | `SkinningDepthTests` | `static void TestCpuSkinningDeformRotatesVertices()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 235 |
| `TestCpuSkinningDeformsMeshWithPose` | `AnimationTests` | `static void TestCpuSkinningDeformsMeshWithPose()` | `YamaEngine.Tests/AnimationTests.cs` | 73 |
| `TestCrashReporterBuildsDeterministicBundle` | `RuntimeInfrastructureTests` | `static void TestCrashReporterBuildsDeterministicBundle()` | `YamaEngine.Tests/RuntimeInfrastructureTests.cs` | 104 |
| `TestCrashReporterConfigRoundtrip` | `PackageCrashReportingTests` | `static void TestCrashReporterConfigRoundtrip()` | `YamaEngine.Tests/PackageCrashReportingTests.cs` | 35 |
| `TestCrc32KnownVector` | `NetworkTests` | `static void TestCrc32KnownVector()` | `YamaEngine.Tests/NetworkTests.cs` | 256 |
| `TestCreateDefaultScene` | `CelGame2DDepthTests` | `static void TestCreateDefaultScene()` | `YamaEngine.Tests/CelGame2DDepthTests.cs` | 167 |
| `TestCreateSessionHostTransitionsToInRoom` | `NetworkSessionManagerTests` | `static void TestCreateSessionHostTransitionsToInRoom()` | `YamaEngine.Tests/NetworkSessionManagerTests.cs` | 64 |
| `TestCross2D` | `NavMeshBakingRealDepthTests` | `static void TestCross2D()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 127 |
| `TestCrossfadeTransitionProgress` | `MecanimDepthTests` | `static void TestCrossfadeTransitionProgress()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 193 |
| `TestCsvSerializer` | `BinarySerializerDepthTests` | `static void TestCsvSerializer()` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 351 |
| `TestCtor` | `UnityPackageVersionDepthTests` | `static void TestCtor()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 241 |
| `TestCtorCreatesDirectory` | `UnityBundleVersionDepthTests` | `static void TestCtorCreatesDirectory()` | `ci/quarantine-tests/UnityBundleVersionDepthTests.cs` | 16 |
| `TestCurrentSceneNameSettable` | `UnityAssetDatabaseDepthTests` | `static void TestCurrentSceneNameSettable()` | `ci/quarantine-tests/UnityAssetDatabaseDepthTests.cs` | 216 |
| `TestCurrentStateIndexTracksOrder` | `CelAnimStateMachine2DDepthTests` | `static void TestCurrentStateIndexTracksOrder()` | `YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs` | 231 |
| `TestCurveBake` | `ShurikenParticleDepthTests` | `static void TestCurveBake()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 118 |
| `TestCurveBezier` | `ShurikenParticleDepthTests` | `static void TestCurveBezier()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 107 |
| `TestCurveConstant` | `CelEQSDepthTests` | `static void TestCurveConstant()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 439 |
| `TestCurveConstant` | `ShurikenParticleDepthTests` | `static void TestCurveConstant()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 61 |
| `TestCurveLinear` | `CelEQSDepthTests` | `static void TestCurveLinear()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 432 |
| `TestCurveLinear` | `ShurikenParticleDepthTests` | `static void TestCurveLinear()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 71 |
| `TestCurveLinearMultiKey` | `ShurikenParticleDepthTests` | `static void TestCurveLinearMultiKey()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 85 |
| `TestCurveModifierGamma` | `InputTests` | `static void TestCurveModifierGamma()` | `YamaEngine.Tests/InputTests.cs` | 102 |
| `TestCurveParabolic` | `CelEQSDepthTests` | `static void TestCurveParabolic()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 446 |
| `TestCurveTwoConstants` | `ShurikenParticleDepthTests` | `static void TestCurveTwoConstants()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 97 |
| `TestCustomCellSize` | `TileMapTests` | `static void TestCustomCellSize()` | `YamaEngine.Tests/TileMapTests.cs` | 165 |
| `TestCustomYieldAbstract` | `UnityCoroutineYieldDepthTests` | `static void TestCustomYieldAbstract()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 67 |
| `TestCustomYieldKeepWaiting` | `UnityCoroutineYieldDepthTests` | `static void TestCustomYieldKeepWaiting()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 58 |
| `TestCutoutAlphaCutoff` | `StandardShaderDepthTests` | `static void TestCutoutAlphaCutoff()` | `YamaEngine.Tests/StandardShaderDepthTests.cs` | 136 |
| `TestCycleReparentForbidden` | `SceneTreeTests` | `static void TestCycleReparentForbidden()` | `YamaEngine.Tests/SceneTreeTests.cs` | 174 |
| `TestDataAllocateDefaults` | `FlowVFXDepthTests` | `static void TestDataAllocateDefaults()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 37 |
| `TestDataNormalizedLife` | `FlowVFXDepthTests` | `static void TestDataNormalizedLife()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 68 |
| `TestDataPoolFullAndReuse` | `FlowVFXDepthTests` | `static void TestDataPoolFullAndReuse()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 52 |
| `TestDataReset` | `FlowVFXDepthTests` | `static void TestDataReset()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 89 |
| `TestDbCustomCellSize` | `SmartObjectsDepthTests` | `static void TestDbCustomCellSize()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 117 |
| `TestDbDefaults` | `SmartObjectsDepthTests` | `static void TestDbDefaults()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 110 |
| `TestDbEnumerateObjectIds` | `SmartObjectsDepthTests` | `static void TestDbEnumerateObjectIds()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 185 |
| `TestDbGetEntryGetSlot` | `SmartObjectsDepthTests` | `static void TestDbGetEntryGetSlot()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 170 |
| `TestDbRegisterAssignsId` | `SmartObjectsDepthTests` | `static void TestDbRegisterAssignsId()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 125 |
| `TestDbRegisterNullReturnsZero` | `SmartObjectsDepthTests` | `static void TestDbRegisterNullReturnsZero()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 146 |
| `TestDbRegisterPreservesId` | `SmartObjectsDepthTests` | `static void TestDbRegisterPreservesId()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 135 |
| `TestDbUnregister` | `SmartObjectsDepthTests` | `static void TestDbUnregister()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 152 |
| `TestDbUnregisterUnknownSafe` | `SmartObjectsDepthTests` | `static void TestDbUnregisterUnknownSafe()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 164 |
| `TestDccConnectorCatalogKeepsExternalToolsOutOfCore` | `DccTests` | `static void TestDccConnectorCatalogKeepsExternalToolsOutOfCore()` | `YamaEngine.Tests/DccTests.cs` | 13 |
| `TestDeadZoneInnerRemapsAndZeroes` | `InputTests` | `static void TestDeadZoneInnerRemapsAndZeroes()` | `YamaEngine.Tests/InputTests.cs` | 22 |
| `TestDeadZoneRadialVector2` | `InputTests` | `static void TestDeadZoneRadialVector2()` | `YamaEngine.Tests/InputTests.cs` | 41 |
| `TestDebuggerClearFrame` | `CelStateTreeDepthTests` | `static void TestDebuggerClearFrame()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 657 |
| `TestDebuggerFlatSlopeZero` | `TerrainDepthTests` | `static void TestDebuggerFlatSlopeZero()` | `YamaEngine.Tests/TerrainDepthTests.cs` | 172 |
| `TestDebuggerGetSnapshot` | `CelStateTreeDepthTests` | `static void TestDebuggerGetSnapshot()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 669 |
| `TestDebuggerProfile` | `TerrainDepthTests` | `static void TestDebuggerProfile()` | `YamaEngine.Tests/TerrainDepthTests.cs` | 182 |
| `TestDebuggerSummary` | `CelStateTreeDepthTests` | `static void TestDebuggerSummary()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 684 |
| `TestDecalLifecycleFadesOutAndExpires` | `RenderTests` | `static void TestDecalLifecycleFadesOutAndExpires()` | `YamaEngine.Tests/RenderTests.cs` | 454 |
| `TestDecalProjectorComputesWorldToLocalMapping` | `RenderTests` | `static void TestDecalProjectorComputesWorldToLocalMapping()` | `YamaEngine.Tests/RenderTests.cs` | 432 |
| `TestDecalSorterOrdersFarToNearForBackToFront` | `RenderTests` | `static void TestDecalSorterOrdersFarToNearForBackToFront()` | `YamaEngine.Tests/RenderTests.cs` | 473 |
| `TestDecideAsyncAppliesIntentFromLLM` | `NpcBrainTests` | `static void TestDecideAsyncAppliesIntentFromLLM()` | `YamaEngine.Tests/NpcBrainTests.cs` | 100 |
| `TestDecideAsyncFallsBackToHeuristicOnBadJson` | `NpcBrainTests` | `static void TestDecideAsyncFallsBackToHeuristicOnBadJson()` | `YamaEngine.Tests/NpcBrainTests.cs` | 123 |
| `TestDecideAsyncNoFallbackReturnsNull` | `NpcBrainTests` | `static void TestDecideAsyncNoFallbackReturnsNull()` | `YamaEngine.Tests/NpcBrainTests.cs` | 141 |
| `TestDecisionMakerDecideBestAction` | `AIControllerDepthTests` | `static void TestDecisionMakerDecideBestAction()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 347 |
| `TestDecisionMakerDefaults` | `AIControllerDepthTests` | `static void TestDecisionMakerDefaults()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 328 |
| `TestDecisionMakerExecuteBestAction` | `AIControllerDepthTests` | `static void TestDecisionMakerExecuteBestAction()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 373 |
| `TestDecisionMakerForceAction` | `AIControllerDepthTests` | `static void TestDecisionMakerForceAction()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 425 |
| `TestDecisionMakerNoAvailableAction` | `AIControllerDepthTests` | `static void TestDecisionMakerNoAvailableAction()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 362 |
| `TestDecisionMakerOnActionChanged` | `AIControllerDepthTests` | `static void TestDecisionMakerOnActionChanged()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 383 |
| `TestDecisionMakerRegisterUnregister` | `AIControllerDepthTests` | `static void TestDecisionMakerRegisterUnregister()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 335 |
| `TestDecisionMakerUpdate` | `AIControllerDepthTests` | `static void TestDecisionMakerUpdate()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 403 |
| `TestDeepCopyIndependence` | `DataAssetDepthTests` | `static void TestDeepCopyIndependence()` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 111 |
| `TestDefaultClipModeDisabled` | `CanvasItemClipTests` | `static void TestDefaultClipModeDisabled()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 43 |
| `TestDefaultDeferredGraphHasFourPasses` | `DeferredRenderTests` | `static void TestDefaultDeferredGraphHasFourPasses()` | `YamaEngine.Tests/DeferredRenderTests.cs` | 187 |
| `TestDefaultDeferredGraphResources` | `DeferredRenderTests` | `static void TestDefaultDeferredGraphResources()` | `YamaEngine.Tests/DeferredRenderTests.cs` | 197 |
| `TestDefaultFilter` | `NavMeshQueryRealDepthTests` | `static void TestDefaultFilter()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 207 |
| `TestDefaultPlanExcludesOptionalPasses` | `GapAuditTests` | `static void TestDefaultPlanExcludesOptionalPasses()` | `YamaEngine.Tests/GapAuditTests.cs` | 91 |
| `TestDefaultState` | `AnimationPlayerExtraDepthTests` | `static void TestDefaultState()` | `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs` | 41 |
| `TestDefaults` | `Camera2DDragMarginTests` | `static void TestDefaults()` | `YamaEngine.Tests/Camera2DDragMarginTests.cs` | 20 |
| `TestDefaults` | `Camera2DSmoothingDepthTests` | `static void TestDefaults()` | `YamaEngine.Tests/Camera2DSmoothingDepthTests.cs` | 28 |
| `TestDefaults` | `DataAssetDepthTests` | `static void TestDefaults()` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 74 |
| `TestDefaults` | `TimerDepthTests` | `static void TestDefaults()` | `YamaEngine.Tests/TimerDepthTests.cs` | 32 |
| `TestDeferredCallExceptionDoesNotBlockQueue` | `CounterComponent` | `static void TestDeferredCallExceptionDoesNotBlockQueue()` | `YamaEngine.Tests/SceneObjectTests.cs` | 643 |
| `TestDeferredCallFlushesAtEndOfFrame` | `CounterComponent` | `static void TestDeferredCallFlushesAtEndOfFrame()` | `YamaEngine.Tests/SceneObjectTests.cs` | 583 |
| `TestDeferredCallNoReentrantFlush` | `CounterComponent` | `static void TestDeferredCallNoReentrantFlush()` | `YamaEngine.Tests/SceneObjectTests.cs` | 623 |
| `TestDeferredCallPreservesOrder` | `CounterComponent` | `static void TestDeferredCallPreservesOrder()` | `YamaEngine.Tests/SceneObjectTests.cs` | 597 |
| `TestDeferredCallSafeSceneMutation` | `CounterComponent` | `static void TestDeferredCallSafeSceneMutation()` | `YamaEngine.Tests/SceneObjectTests.cs` | 655 |
| `TestDeferredCallWithArgs` | `CounterComponent` | `static void TestDeferredCallWithArgs()` | `YamaEngine.Tests/SceneObjectTests.cs` | 613 |
| `TestDeferredGpuPlanCompleteness` | `DeferredGpuRendererTests` | `static void TestDeferredGpuPlanCompleteness()` | `YamaEngine.Tests/DeferredGpuRendererTests.cs` | 44 |
| `TestDeferredGpuShadersCompile` | `DeferredGpuRendererTests` | `static void TestDeferredGpuShadersCompile()` | `YamaEngine.Tests/DeferredGpuRendererTests.cs` | 73 |
| `TestDeferredGraphExecutesWithNullDevice` | `DeferredRenderTests` | `static void TestDeferredGraphExecutesWithNullDevice()` | `YamaEngine.Tests/DeferredRenderTests.cs` | 214 |
| `TestDeferredLightBackfaceZero` | `DeferredRenderTests` | `static void TestDeferredLightBackfaceZero()` | `YamaEngine.Tests/DeferredRenderTests.cs` | 135 |
| `TestDeferredLightDirectionalNonZero` | `DeferredRenderTests` | `static void TestDeferredLightDirectionalNonZero()` | `YamaEngine.Tests/DeferredRenderTests.cs` | 124 |
| `TestDeferredLightMetalNoDiffuse` | `DeferredRenderTests` | `static void TestDeferredLightMetalNoDiffuse()` | `YamaEngine.Tests/DeferredRenderTests.cs` | 145 |
| `TestDeferredLightingShaderValid` | `GpuPipelineTests` | `static void TestDeferredLightingShaderValid()` | `YamaEngine.Tests/GpuPipelineTests.cs` | 32 |
| `TestDeferredPointLightAttenuation` | `DeferredRenderTests` | `static void TestDeferredPointLightAttenuation()` | `YamaEngine.Tests/DeferredRenderTests.cs` | 157 |
| `TestDeferredUboLayouts` | `DeferredGpuRendererTests` | `static void TestDeferredUboLayouts()` | `YamaEngine.Tests/DeferredGpuRendererTests.cs` | 18 |
| `TestDelay` | `TweenLifecycleTests` | `static void TestDelay()` | `YamaEngine.Tests/TweenLifecycleTests.cs` | 36 |
| `TestDelayZero` | `TweenLifecycleTests` | `static void TestDelayZero()` | `YamaEngine.Tests/TweenLifecycleTests.cs` | 54 |
| `TestDependencyLoad` | `GodotResourceLoaderTests` | `static void TestDependencyLoad()` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 158 |
| `TestDescriptorLayoutHashDeterminism` | `VulkanBackendTests` | `static void TestDescriptorLayoutHashDeterminism()` | `YamaEngine.Tests/VulkanBackendTests.cs` | 120 |
| `TestDescriptorQuotaCheck` | `VulkanBackendTests` | `static void TestDescriptorQuotaCheck()` | `YamaEngine.Tests/VulkanBackendTests.cs` | 145 |
| `TestDiagonalAllowed` | `Navigation2DTests` | `static void TestDiagonalAllowed()` | `YamaEngine.Tests/Navigation2DTests.cs` | 150 |
| `TestDiagonalCornerBlocked` | `Navigation2DTests` | `static void TestDiagonalCornerBlocked()` | `YamaEngine.Tests/Navigation2DTests.cs` | 136 |
| `TestDiamondLayers` | `FormationTests` | `static void TestDiamondLayers()` | `YamaEngine.Tests/FormationTests.cs` | 92 |
| `TestDirectionSpread` | `CelParticleSystem2DDepthTests` | `static void TestDirectionSpread()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 277 |
| `TestDirectionalIrradiance` | `GIDepthTests` | `static void TestDirectionalIrradiance()` | `YamaEngine.Tests/GIDepthTests.cs` | 59 |
| `TestDirectionalLambert` | `Light2DDepthTests` | `static void TestDirectionalLambert()` | `YamaEngine.Tests/Light2DDepthTests.cs` | 39 |
| `TestDirectionalLightNoRange` | `UnityLightingDepthTests` | `static void TestDirectionalLightNoRange()` | `YamaEngine.Tests/UnityLightingDepthTests.cs` | 64 |
| `TestDirectionalModesDifferAtSmallRadius` | `BlendTree2DModeTests` | `static void TestDirectionalModesDifferAtSmallRadius()` | `YamaEngine.Tests/BlendTree2DModeTests.cs` | 97 |
| `TestDirectionalNoNormal` | `Light2DDepthTests` | `static void TestDirectionalNoNormal()` | `YamaEngine.Tests/Light2DDepthTests.cs` | 20 |
| `TestDisabledFollowsTargetDirectly` | `Camera2DDragMarginTests` | `static void TestDisabledFollowsTargetDirectly()` | `YamaEngine.Tests/Camera2DDragMarginTests.cs` | 53 |
| `TestDisabledLight` | `Light2DDepthTests` | `static void TestDisabledLight()` | `YamaEngine.Tests/Light2DDepthTests.cs` | 199 |
| `TestDisabledNoMove` | `Camera2DSmoothingDepthTests` | `static void TestDisabledNoMove()` | `YamaEngine.Tests/Camera2DSmoothingDepthTests.cs` | 38 |
| `TestDisabledVolume` | `PostProcessVolumeDepthTests` | `static void TestDisabledVolume()` | `YamaEngine.Tests/PostProcessVolumeDepthTests.cs` | 125 |
| `TestDiscInertia` | `RigidBody2DRotationTests` | `static void TestDiscInertia()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 57 |
| `TestDisconnect` | `ShaderGraphDepthTests` | `static void TestDisconnect()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 211 |
| `TestDisconnectCleansUpPlayerAndState` | `NetworkSessionManagerTests` | `static void TestDisconnectCleansUpPlayerAndState()` | `YamaEngine.Tests/NetworkSessionManagerTests.cs` | 46 |
| `TestDisplayNameAttributeAndFallback` | `DataAssetDepthTests` | `static void TestDisplayNameAttributeAndFallback()` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 48 |
| `TestDistanceClamp` | `CelEQSDepthTests` | `static void TestDistanceClamp()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 263 |
| `TestDistancePreferCloser` | `CelEQSDepthTests` | `static void TestDistancePreferCloser()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 245 |
| `TestDistancePreferFurther` | `CelEQSDepthTests` | `static void TestDistancePreferFurther()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 255 |
| `TestDistanceToSegmentDegenerateSegment` | `FoundationalDepthTests` | `static void TestDistanceToSegmentDegenerateSegment()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 156 |
| `TestDoFComputeCoC` | `UnityColorGradingDepthTests` | `static void TestDoFComputeCoC()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 255 |
| `TestDoFQualityEnum` | `UnityColorGradingDepthTests` | `static void TestDoFQualityEnum()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 264 |
| `TestDoOnceFiresOnlyOnce` | `VisualBlueprintRuntimeTests` | `static void TestDoOnceFiresOnlyOnce()` | `YamaEngine.Tests/VisualBlueprintRuntimeTests.cs` | 180 |
| `TestDot2D` | `NavMeshBakingRealDepthTests` | `static void TestDot2D()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 134 |
| `TestDotForward` | `CelEQSDepthTests` | `static void TestDotForward()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 298 |
| `TestDotPerpendicular` | `CelEQSDepthTests` | `static void TestDotPerpendicular()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 307 |
| `TestDoubleSidedFlag` | `StandardShaderDepthTests` | `static void TestDoubleSidedFlag()` | `YamaEngine.Tests/StandardShaderDepthTests.cs` | 275 |
| `TestDragDecelerates` | `CelParticleSystem2DDepthTests` | `static void TestDragDecelerates()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 164 |
| `TestDragMarginFollowWhenOutside` | `Camera2DDragMarginTests` | `static void TestDragMarginFollowWhenOutside()` | `YamaEngine.Tests/Camera2DDragMarginTests.cs` | 102 |
| `TestDragMarginWithSmoothing` | `Camera2DDragMarginTests` | `static void TestDragMarginWithSmoothing()` | `YamaEngine.Tests/Camera2DDragMarginTests.cs` | 88 |
| `TestDrawCircleRecordsCommand` | `CanvasItemDrawTests` | `static void TestDrawCircleRecordsCommand()` | `YamaEngine.Tests/CanvasItemDrawTests.cs` | 53 |
| `TestDrawLineRecordsCommand` | `CanvasItemDrawTests` | `static void TestDrawLineRecordsCommand()` | `YamaEngine.Tests/CanvasItemDrawTests.cs` | 37 |
| `TestDrawPolygonRecordsVertices` | `CanvasItemDrawTests` | `static void TestDrawPolygonRecordsVertices()` | `YamaEngine.Tests/CanvasItemDrawTests.cs` | 68 |
| `TestDrawPolylineRecordsCommand` | `CanvasItemDrawTests` | `static void TestDrawPolylineRecordsCommand()` | `YamaEngine.Tests/CanvasItemDrawTests.cs` | 84 |
| `TestDrawRectRecordsCommand` | `CanvasItemDrawTests` | `static void TestDrawRectRecordsCommand()` | `YamaEngine.Tests/CanvasItemDrawTests.cs` | 18 |
| `TestDuckingStateMachine` | `AudioMixerDepthTests` | `static void TestDuckingStateMachine()` | `YamaEngine.Tests/AudioMixerDepthTests.cs` | 95 |
| `TestDynamicAABBTreeInsertQueryRemove` | `BroadphaseRealTests` | `static void TestDynamicAABBTreeInsertQueryRemove()` | `YamaEngine.Tests/BroadphaseRealTests.cs` | 28 |
| `TestDynamicAABBTreeOverlapPairs` | `BroadphaseRealTests` | `static void TestDynamicAABBTreeOverlapPairs()` | `YamaEngine.Tests/BroadphaseRealTests.cs` | 53 |
| `TestDynamicNavMeshAddLink` | `AdvancedNavigationDepthTests` | `static void TestDynamicNavMeshAddLink()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 394 |
| `TestDynamicNavMeshAddObstacle` | `AdvancedNavigationDepthTests` | `static void TestDynamicNavMeshAddObstacle()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 371 |
| `TestDynamicNavMeshAddRemoveModifier` | `AdvancedNavigationDepthTests` | `static void TestDynamicNavMeshAddRemoveModifier()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 380 |
| `TestDynamicNavMeshDefaults` | `AdvancedNavigationDepthTests` | `static void TestDynamicNavMeshDefaults()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 359 |
| `TestDynamicObstacleContainsPoint` | `NavMeshQueryTests` | `static void TestDynamicObstacleContainsPoint()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 409 |
| `TestDynamicObstacleInactive` | `NavMeshQueryTests` | `static void TestDynamicObstacleInactive()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 427 |
| `TestDynamicObstacleInfluenceAndCarve` | `NavMeshQueryTests` | `static void TestDynamicObstacleInfluenceAndCarve()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 436 |
| `TestDynamicTreeRemoveReflectsInQuery` | `BroadphaseTests` | `static void TestDynamicTreeRemoveReflectsInQuery()` | `YamaEngine.Tests/BroadphaseTests.cs` | 154 |
| `TestEQSActorsInRadiusWithDistanceSorts` | `EQSTests` | `static void TestEQSActorsInRadiusWithDistanceSorts()` | `YamaEngine.Tests/EQSTests.cs` | 22 |
| `TestEQSGridGeneratorProducesExpectedCount` | `EQSTests` | `static void TestEQSGridGeneratorProducesExpectedCount()` | `YamaEngine.Tests/EQSTests.cs` | 55 |
| `TestEQSManagerCaching` | `EQSTests` | `static void TestEQSManagerCaching()` | `YamaEngine.Tests/EQSTests.cs` | 112 |
| `TestEQSMaxResultsTruncates` | `EQSTests` | `static void TestEQSMaxResultsTruncates()` | `YamaEngine.Tests/EQSTests.cs` | 69 |
| `TestEQSTestTraceUsesRaycast` | `EQSTests` | `static void TestEQSTestTraceUsesRaycast()` | `YamaEngine.Tests/EQSTests.cs` | 90 |
| `TestEasingEndpoints` | `CoreTests` | `static void TestEasingEndpoints()` | `YamaEngine.Tests/CoreTests.cs` | 91 |
| `TestEccentricImpulse` | `RigidBody2DRotationTests` | `static void TestEccentricImpulse()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 139 |
| `TestEccentricImpulseDirection` | `RigidBody2DRotationTests` | `static void TestEccentricImpulseDirection()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 150 |
| `TestEccentricImpulseNoTorque` | `RigidBody2DRotationTests` | `static void TestEccentricImpulseNoTorque()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 159 |
| `TestEcsBridgeFillsControllerFromBlueprint` | `AnimationBlueprintTests` | `static void TestEcsBridgeFillsControllerFromBlueprint()` | `YamaEngine.Tests/AnimationBlueprintTests.cs` | 138 |
| `TestEcsComponents` | `SmartObjectsDepthTests` | `static void TestEcsComponents()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 597 |
| `TestEcsSystemDefaults` | `SmartObjectsDepthTests` | `static void TestEcsSystemDefaults()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 615 |
| `TestEcsSystemRegisterObject` | `SmartObjectsDepthTests` | `static void TestEcsSystemRegisterObject()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 625 |
| `TestEcsSystemRegisterObjectNoEntity` | `SmartObjectsDepthTests` | `static void TestEcsSystemRegisterObjectNoEntity()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 641 |
| `TestEcsSystemUpdateCleansDeadObject` | `SmartObjectsDepthTests` | `static void TestEcsSystemUpdateCleansDeadObject()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 668 |
| `TestEcsSystemUpdateCleansDeadUser` | `SmartObjectsDepthTests` | `static void TestEcsSystemUpdateCleansDeadUser()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 683 |
| `TestEcsSystemUpdateSyncsTransform` | `SmartObjectsDepthTests` | `static void TestEcsSystemUpdateSyncsTransform()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 649 |
| `TestEditableMeshCubeSaveLoadRoundtrip` | `MeshTests` | `static void TestEditableMeshCubeSaveLoadRoundtrip(string tempRoot)` | `YamaEngine.Tests/MeshTests.cs` | 14 |
| `TestEditableTextBoxMaxLength` | `UIControlsDepthTests` | `static void TestEditableTextBoxMaxLength()` | `YamaEngine.Tests/UIControlsDepthTests.cs` | 331 |
| `TestEditableTextBoxTextInput` | `UIControlsDepthTests` | `static void TestEditableTextBoxTextInput()` | `YamaEngine.Tests/UIControlsDepthTests.cs` | 303 |
| `TestEditorCommandStackUndoRedoCreateAndDelete` | `EditorTests` | `static void TestEditorCommandStackUndoRedoCreateAndDelete(string tempRoot)` | `YamaEngine.Tests/EditorTests.cs` | 15 |
| `TestEditorCommandStackUndoRedoMoveAndPropertyEdit` | `EditorTests` | `static void TestEditorCommandStackUndoRedoMoveAndPropertyEdit(string tempRoot)` | `YamaEngine.Tests/EditorTests.cs` | 54 |
| `TestEditorWorkflowPreventsHierarchyCyclesAndSupportsUndo` | `EditorAssetPipelineV2Tests` | `static void TestEditorWorkflowPreventsHierarchyCyclesAndSupportsUndo()` | `YamaEngine.Tests/EditorAssetPipelineV2Tests.cs` | 13 |
| `TestEffectiveRectNoClip` | `CanvasItemClipTests` | `static void TestEffectiveRectNoClip()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 197 |
| `TestEffectiveRectNoIntersect` | `CanvasItemClipTests` | `static void TestEffectiveRectNoIntersect()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 223 |
| `TestEffectiveRectPartialIntersect` | `CanvasItemClipTests` | `static void TestEffectiveRectPartialIntersect()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 207 |
| `TestEmissionHDR` | `StandardShaderDepthTests` | `static void TestEmissionHDR()` | `YamaEngine.Tests/StandardShaderDepthTests.cs` | 261 |
| `TestEmitBurst` | `CelParticleSystem2DDepthTests` | `static void TestEmitBurst()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 63 |
| `TestEmitRate` | `CelParticleSystem2DDepthTests` | `static void TestEmitRate()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 74 |
| `TestEmitterBoxShape` | `ShurikenParticleDepthTests` | `static void TestEmitterBoxShape()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 277 |
| `TestEmitterBurst` | `ShurikenParticleDepthTests` | `static void TestEmitterBurst()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 304 |
| `TestEmitterBurstMode` | `FlowVFXDepthTests` | `static void TestEmitterBurstMode()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 236 |
| `TestEmitterConeShape` | `ShurikenParticleDepthTests` | `static void TestEmitterConeShape()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 248 |
| `TestEmitterDefaults` | `CelParticleSystem2DDepthTests` | `static void TestEmitterDefaults()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 50 |
| `TestEmitterDelayGate` | `FlowVFXDepthTests` | `static void TestEmitterDelayGate()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 186 |
| `TestEmitterMaxLoopsEnds` | `FlowVFXDepthTests` | `static void TestEmitterMaxLoopsEnds()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 210 |
| `TestEmitterRateEmission` | `ShurikenParticleDepthTests` | `static void TestEmitterRateEmission()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 230 |
| `TestEmitterRateMode` | `FlowVFXDepthTests` | `static void TestEmitterRateMode()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 163 |
| `TestEmittingFalseStopsNew` | `CPUParticles2DTests` | `static void TestEmittingFalseStopsNew()` | `YamaEngine.Tests/CPUParticles2DTests.cs` | 141 |
| `TestEmotionApplyClamp` | `LLMIntelligenceDepthTests` | `static void TestEmotionApplyClamp()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 369 |
| `TestEmotionApplyNormal` | `LLMIntelligenceDepthTests` | `static void TestEmotionApplyNormal()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 379 |
| `TestEmotionDominantTracksHighest` | `NpcTests` | `static void TestEmotionDominantTracksHighest()` | `YamaEngine.Tests/NpcTests.cs` | 71 |
| `TestEmotionMoodLabel` | `LLMIntelligenceDepthTests` | `static void TestEmotionMoodLabel()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 355 |
| `TestEmotionTriggerDecayAndDominant` | `NpcTests` | `static void TestEmotionTriggerDecayAndDominant()` | `YamaEngine.Tests/NpcTests.cs` | 58 |
| `TestEnabledMoves` | `Camera2DSmoothingDepthTests` | `static void TestEnabledMoves()` | `YamaEngine.Tests/Camera2DSmoothingDepthTests.cs` | 48 |
| `TestEncoderSupportedFormats` | `MovieRenderAndPngTests` | `static void TestEncoderSupportedFormats()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 301 |
| `TestEndToEndCullPipeline` | `MicroClusterVisibilityTests` | `static void TestEndToEndCullPipeline()` | `YamaEngine.Tests/MicroClusterVisibilityTests.cs` | 168 |
| `TestEngineDiagnosticsFindsMissingProjectFilesAndSceneReferences` | `DiagnosticsTests` | `static void TestEngineDiagnosticsFindsMissingProjectFilesAndSceneReferences(string tempRoot)` | `YamaEngine.Tests/DiagnosticsTests.cs` | 53 |
| `TestEngineDiagnosticsReportsHealthyProject` | `DiagnosticsTests` | `static void TestEngineDiagnosticsReportsHealthyProject(string tempRoot)` | `YamaEngine.Tests/DiagnosticsTests.cs` | 16 |
| `TestEngineSoftwareBackendIntegration` | `AudioBackendTests` | `static void TestEngineSoftwareBackendIntegration()` | `YamaEngine.Tests/AudioBackendTests.cs` | 114 |
| `TestEnterAppliesSpeed` | `CelAnimStateMachine2DDepthTests` | `static void TestEnterAppliesSpeed()` | `YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs` | 171 |
| `TestEnterSetsCurrentState` | `CelAnimStateMachine2DDepthTests` | `static void TestEnterSetsCurrentState()` | `YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs` | 52 |
| `TestEnterThenExit` | `Area2DTests` | `static void TestEnterThenExit()` | `YamaEngine.Tests/Area2DTests.cs` | 62 |
| `TestEnterUnknownStateReturnsFalse` | `CelAnimStateMachine2DDepthTests` | `static void TestEnterUnknownStateReturnsFalse()` | `YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs` | 71 |
| `TestEntityManagerLifecycleComponentsEvents` | `TestTag` | `static void TestEntityManagerLifecycleComponentsEvents()` | `YamaEngine.Tests/ECSTests.cs` | 150 |
| `TestEntityManagerQueryAllOfNoneOf` | `TestTag` | `static void TestEntityManagerQueryAllOfNoneOf()` | `YamaEngine.Tests/ECSTests.cs` | 175 |
| `TestEntityManagerRemoveComponentMigratesArchetype` | `TestTag` | `static void TestEntityManagerRemoveComponentMigratesArchetype()` | `YamaEngine.Tests/ECSTests.cs` | 207 |
| `TestEnumBlackboardValueType` | `CelStateTreeDepthTests` | `static void TestEnumBlackboardValueType()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 87 |
| `TestEnumComparisonOp` | `CelStateTreeDepthTests` | `static void TestEnumComparisonOp()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 82 |
| `TestEnumRunStatus` | `CelStateTreeDepthTests` | `static void TestEnumRunStatus()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 76 |
| `TestEnumTransitionType` | `CelStateTreeDepthTests` | `static void TestEnumTransitionType()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 70 |
| `TestEnumValues` | `UnityCinemachineDepthTests` | `static void TestEnumValues()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 24 |
| `TestEqualsDistinguishesPrerelease` | `UnityPackageVersionDepthTests` | `static void TestEqualsDistinguishesPrerelease()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 221 |
| `TestEqualsIgnoresBuild` | `UnityPackageVersionDepthTests` | `static void TestEqualsIgnoresBuild()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 211 |
| `TestEraseCell` | `TileMapTests` | `static void TestEraseCell()` | `YamaEngine.Tests/TileMapTests.cs` | 43 |
| `TestEventQueueDispatch` | `ShurikenParticleDepthTests` | `static void TestEventQueueDispatch()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 540 |
| `TestEventRouterCapturesTargetsBubblesAndStopsPropagation` | `RuntimeInfrastructureTests` | `static void TestEventRouterCapturesTargetsBubblesAndStopsPropagation()` | `YamaEngine.Tests/RuntimeInfrastructureTests.cs` | 47 |
| `TestExecuteGraphTopologicalComputation` | `VisualBlueprintRuntimeTests` | `static void TestExecuteGraphTopologicalComputation()` | `YamaEngine.Tests/VisualBlueprintRuntimeTests.cs` | 265 |
| `TestExecutorAbort` | `CelGOAPDepthTests` | `static void TestExecutorAbort()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 476 |
| `TestExecutorDefaults` | `CelGOAPDepthTests` | `static void TestExecutorDefaults()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 387 |
| `TestExecutorFailsWhenNoPlan` | `CelGOAPDepthTests` | `static void TestExecutorFailsWhenNoPlan()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 427 |
| `TestExecutorForceReplan` | `CelGOAPDepthTests` | `static void TestExecutorForceReplan()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 458 |
| `TestExecutorOnActionEvents` | `CelGOAPDepthTests` | `static void TestExecutorOnActionEvents()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 493 |
| `TestExecutorPlanProgress` | `CelGOAPDepthTests` | `static void TestExecutorPlanProgress()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 440 |
| `TestExecutorPlansAndExecutes` | `CelGOAPDepthTests` | `static void TestExecutorPlansAndExecutes()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 400 |
| `TestExitTimeGate` | `MecanimDepthTests` | `static void TestExitTimeGate()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 261 |
| `TestExpanderDefaults` | `AudioDSPRealDepthTests` | `static void TestExpanderDefaults()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 646 |
| `TestExpanderRatioClamp` | `AudioDSPRealDepthTests` | `static void TestExpanderRatioClamp()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 652 |
| `TestExpanderReleaseClamp` | `AudioDSPRealDepthTests` | `static void TestExpanderReleaseClamp()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 659 |
| `TestExplosionEndToEndArousalKeepsAgentInHighDetailLod` | `PhysicsEmotionCrowdBridgeTests` | `static void TestExplosionEndToEndArousalKeepsAgentInHighDetailLod()` | `YamaEngine.Tests/PhysicsEmotionCrowdBridgeTests.cs` | 110 |
| `TestExplosionIgnoresStaticAndOutOfRadius` | `PhysicsEmotionCrowdBridgeTests` | `static void TestExplosionIgnoresStaticAndOutOfRadius()` | `YamaEngine.Tests/PhysicsEmotionCrowdBridgeTests.cs` | 40 |
| `TestExplosionOutOfRangeDoesNotAffectNpc` | `PhysicsEmotionCrowdBridgeTests` | `static void TestExplosionOutOfRangeDoesNotAffectNpc()` | `YamaEngine.Tests/PhysicsEmotionCrowdBridgeTests.cs` | 74 |
| `TestExplosionPushesCrowdAgentAndRaisesArousal` | `PhysicsEmotionCrowdBridgeTests` | `static void TestExplosionPushesCrowdAgentAndRaisesArousal()` | `YamaEngine.Tests/PhysicsEmotionCrowdBridgeTests.cs` | 85 |
| `TestExplosionPushesDynamicBodies` | `PhysicsEmotionCrowdBridgeTests` | `static void TestExplosionPushesDynamicBodies()` | `YamaEngine.Tests/PhysicsEmotionCrowdBridgeTests.cs` | 25 |
| `TestExplosionTriggersNpcFear` | `PhysicsEmotionCrowdBridgeTests` | `static void TestExplosionTriggersNpcFear()` | `YamaEngine.Tests/PhysicsEmotionCrowdBridgeTests.cs` | 60 |
| `TestExponentialDecay` | `Camera2DSmoothingDepthTests` | `static void TestExponentialDecay()` | `YamaEngine.Tests/Camera2DSmoothingDepthTests.cs` | 158 |
| `TestExponentialHeightFogDensityAndTransmittance` | `RenderTests` | `static void TestExponentialHeightFogDensityAndTransmittance()` | `YamaEngine.Tests/RenderTests.cs` | 703 |
| `TestExposureAutoAdapt` | `UnityPostProcessDepthTests` | `static void TestExposureAutoAdapt()` | `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 236 |
| `TestExposureManual` | `UnityPostProcessDepthTests` | `static void TestExposureManual()` | `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 223 |
| `TestExternalCodeEditorBridgeKeepsVsCodeOutOfRuntimeCore` | `EditorTests` | `static void TestExternalCodeEditorBridgeKeepsVsCodeOutOfRuntimeCore(string tempRoot)` | `YamaEngine.Tests/EditorTests.cs` | 139 |
| `TestFABRIKAlreadyAtTarget` | `IKTests` | `static void TestFABRIKAlreadyAtTarget()` | `YamaEngine.Tests/IKTests.cs` | 71 |
| `TestFABRIKAndCCDBothConvergeSameTarget` | `IKTests` | `static void TestFABRIKAndCCDBothConvergeSameTarget()` | `YamaEngine.Tests/IKTests.cs` | 200 |
| `TestFABRIKFourJointPreservesAllLengths` | `IKTests` | `static void TestFABRIKFourJointPreservesAllLengths()` | `YamaEngine.Tests/IKTests.cs` | 180 |
| `TestFABRIKReachableTarget` | `IKTests` | `static void TestFABRIKReachableTarget()` | `YamaEngine.Tests/IKTests.cs` | 25 |
| `TestFABRIKUnreachableStretch` | `IKTests` | `static void TestFABRIKUnreachableStretch()` | `YamaEngine.Tests/IKTests.cs` | 49 |
| `TestFFTBinFrequency` | `AudioDSPRealDepthTests` | `static void TestFFTBinFrequency()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 516 |
| `TestFFTForwardDC` | `AudioDSPRealDepthTests` | `static void TestFFTForwardDC()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 467 |
| `TestFFTFrequencyToBin` | `AudioDSPRealDepthTests` | `static void TestFFTFrequencyToBin()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 524 |
| `TestFFTInverseRoundTrip` | `AudioDSPRealDepthTests` | `static void TestFFTInverseRoundTrip()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 482 |
| `TestFFTLog2` | `AudioDSPRealDepthTests` | `static void TestFFTLog2()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 460 |
| `TestFFTMagnitude` | `AudioDSPRealDepthTests` | `static void TestFFTMagnitude()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 500 |
| `TestFFTPowerOfTwo` | `AudioDSPRealDepthTests` | `static void TestFFTPowerOfTwo()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 451 |
| `TestFFTPowerSpectrum` | `AudioDSPRealDepthTests` | `static void TestFFTPowerSpectrum()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 508 |
| `TestFactoryCleanup` | `TweenLifecycleTests` | `static void TestFactoryCleanup()` | `YamaEngine.Tests/TweenLifecycleTests.cs` | 205 |
| `TestFamilyForPlatforms` | `LLMIntelligenceDepthTests` | `static void TestFamilyForPlatforms()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 199 |
| `TestFbxArrayLengthPrefixTooLargeThrows` | `ImporterDepthTests` | `static void TestFbxArrayLengthPrefixTooLargeThrows()` | `YamaEngine.Tests/ImporterDepthTests.cs` | 69 |
| `TestFbxRawLengthPrefixTooLargeThrows` | `ImporterDepthTests` | `static void TestFbxRawLengthPrefixTooLargeThrows()` | `YamaEngine.Tests/ImporterDepthTests.cs` | 96 |
| `TestFenceFrameIndex` | `VulkanBackendTests` | `static void TestFenceFrameIndex()` | `YamaEngine.Tests/VulkanBackendTests.cs` | 285 |
| `TestFillCountMatches` | `TileMapAutotileTests` | `static void TestFillCountMatches()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 213 |
| `TestFillHorizontalStrip` | `TileMapAutotileTests` | `static void TestFillHorizontalStrip()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 189 |
| `TestFillNoRules` | `TileMapAutotileTests` | `static void TestFillNoRules()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 166 |
| `TestFillQuadBlock` | `TileMapAutotileTests` | `static void TestFillQuadBlock()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 265 |
| `TestFillSingleCell` | `TileMapAutotileTests` | `static void TestFillSingleCell()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 175 |
| `TestFilterCustomAreaCost` | `NavMeshQueryTests` | `static void TestFilterCustomAreaCost()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 335 |
| `TestFilterDefaults` | `NavMeshQueryRealDepthTests` | `static void TestFilterDefaults()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 145 |
| `TestFilterDefaults` | `NavMeshQueryTests` | `static void TestFilterDefaults()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 321 |
| `TestFilterExcludeFlags` | `NavMeshQueryTests` | `static void TestFilterExcludeFlags()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 348 |
| `TestFilterGetCost` | `NavMeshQueryRealDepthTests` | `static void TestFilterGetCost()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 172 |
| `TestFilterHearing` | `EnhancedPerceptionDepthTests` | `static void TestFilterHearing()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 193 |
| `TestFilterIsPassableExclude` | `NavMeshQueryRealDepthTests` | `static void TestFilterIsPassableExclude()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 163 |
| `TestFilterIsPassableInclude` | `NavMeshQueryRealDepthTests` | `static void TestFilterIsPassableInclude()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 154 |
| `TestFilterSightCamouflageReduces` | `EnhancedPerceptionDepthTests` | `static void TestFilterSightCamouflageReduces()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 171 |
| `TestFilterSightFOVMiss` | `EnhancedPerceptionDepthTests` | `static void TestFilterSightFOVMiss()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 161 |
| `TestFilterSightInRange` | `EnhancedPerceptionDepthTests` | `static void TestFilterSightInRange()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 140 |
| `TestFilterSightOcclusion` | `EnhancedPerceptionDepthTests` | `static void TestFilterSightOcclusion()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 182 |
| `TestFilterSightOutOfRange` | `EnhancedPerceptionDepthTests` | `static void TestFilterSightOutOfRange()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 151 |
| `TestFindBoneNotFound` | `SkinningDepthTests` | `static void TestFindBoneNotFound()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 254 |
| `TestFindComponentsOfTypeReturnsInstances` | `CounterComponent` | `static void TestFindComponentsOfTypeReturnsInstances()` | `YamaEngine.Tests/SceneObjectTests.cs` | 149 |
| `TestFindLanesInRadius` | `CelZoneGraphDepthTests` | `static void TestFindLanesInRadius()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 233 |
| `TestFindNearestLane` | `CelZoneGraphDepthTests` | `static void TestFindNearestLane()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 205 |
| `TestFindNearestLaneSkipsRestricted` | `CelZoneGraphDepthTests` | `static void TestFindNearestLaneSkipsRestricted()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 220 |
| `TestFindNearestPolyHit` | `NavMeshQueryRealDepthTests` | `static void TestFindNearestPolyHit()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 365 |
| `TestFindNearestPolyHit` | `NavMeshQueryTests` | `static void TestFindNearestPolyHit()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 78 |
| `TestFindNearestPolyMiss` | `NavMeshQueryTests` | `static void TestFindNearestPolyMiss()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 95 |
| `TestFindNearestShapeInside` | `CelZoneGraphDepthTests` | `static void TestFindNearestShapeInside()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 248 |
| `TestFindObjectsOfTypeFiltersActiveAndType` | `CounterComponent` | `static void TestFindObjectsOfTypeFiltersActiveAndType()` | `YamaEngine.Tests/SceneObjectTests.cs` | 119 |
| `TestFindPairsLayerMaskAndStaticFilter` | `BroadphaseTests` | `static void TestFindPairsLayerMaskAndStaticFilter()` | `YamaEngine.Tests/BroadphaseTests.cs` | 106 |
| `TestFindPathFiltered` | `NavMeshQueryRealDepthTests` | `static void TestFindPathFiltered()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 347 |
| `TestFindPathInvalidRef` | `NavMeshQueryRealDepthTests` | `static void TestFindPathInvalidRef()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 322 |
| `TestFindPathInvalidRef` | `NavMeshQueryTests` | `static void TestFindPathInvalidRef()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 251 |
| `TestFindPathLinear` | `NavMeshQueryRealDepthTests` | `static void TestFindPathLinear()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 332 |
| `TestFindPathReachable` | `NavMeshQueryTests` | `static void TestFindPathReachable()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 216 |
| `TestFindPathSamePoly` | `NavMeshQueryTests` | `static void TestFindPathSamePoly()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 236 |
| `TestFindPathSameRef` | `NavMeshQueryRealDepthTests` | `static void TestFindPathSameRef()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 311 |
| `TestFindSafestPoint` | `SpatialReasoningTests` | `static void TestFindSafestPoint()` | `YamaEngine.Tests/SpatialReasoningTests.cs` | 111 |
| `TestFinishStopsPlaying` | `AnimationPlayerExtraDepthTests` | `static void TestFinishStopsPlaying()` | `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs` | 222 |
| `TestFinishedEvent` | `TweenLifecycleTests` | `static void TestFinishedEvent()` | `YamaEngine.Tests/TweenLifecycleTests.cs` | 119 |
| `TestFinishedOnlyOnFinalEnd` | `TweenLifecycleTests` | `static void TestFinishedOnlyOnFinalEnd()` | `YamaEngine.Tests/TweenLifecycleTests.cs` | 138 |
| `TestFireRequiresFromState` | `CelAnimStateMachine2DDepthTests` | `static void TestFireRequiresFromState()` | `YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs` | 150 |
| `TestFireTrigger` | `CelAnimStateMachine2DDepthTests` | `static void TestFireTrigger()` | `YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs` | 123 |
| `TestFlacChirpStereoMd5` | `AudioRealDecoderTests` | `static void TestFlacChirpStereoMd5()` | `YamaEngine.Tests/AudioRealDecoderTests.cs` | 65 |
| `TestFlacRoundTrip` | `AudioRealDecoderTests` | `static void TestFlacRoundTrip()` | `YamaEngine.Tests/AudioRealDecoderTests.cs` | 97 |
| `TestFlacSineBitExact` | `AudioRealDecoderTests` | `static void TestFlacSineBitExact()` | `YamaEngine.Tests/AudioRealDecoderTests.cs` | 42 |
| `TestFlattenParticles` | `CelRenderLayers2DDepthTests` | `static void TestFlattenParticles()` | `YamaEngine.Tests/CelRenderLayers2DDepthTests.cs` | 181 |
| `TestFlattenSpritesOrder` | `CelRenderLayers2DDepthTests` | `static void TestFlattenSpritesOrder()` | `YamaEngine.Tests/CelRenderLayers2DDepthTests.cs` | 111 |
| `TestFleeActionDefaults` | `AIControllerDepthTests` | `static void TestFleeActionDefaults()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 288 |
| `TestFleeBehaviorMovesAway` | `MassCrowdDepthTests` | `static void TestFleeBehaviorMovesAway()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 290 |
| `TestFloatConditionOperators` | `MecanimDepthTests` | `static void TestFloatConditionOperators()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 102 |
| `TestFloatQuantizationRoundTrip` | `NetworkTests` | `static void TestFloatQuantizationRoundTrip()` | `YamaEngine.Tests/NetworkTests.cs` | 227 |
| `TestFloorNormalDefault` | `KinematicBody2DTests` | `static void TestFloorNormalDefault()` | `YamaEngine.Tests/KinematicBody2DTests.cs` | 240 |
| `TestFlowFieldDirectionTowardGoal` | `SwarmIntelligenceTests` | `static void TestFlowFieldDirectionTowardGoal()` | `YamaEngine.Tests/SwarmIntelligenceTests.cs` | 57 |
| `TestFlowFieldIntegration` | `SwarmIntelligenceTests` | `static void TestFlowFieldIntegration()` | `YamaEngine.Tests/SwarmIntelligenceTests.cs` | 21 |
| `TestFlowFieldObstacleBlocks` | `SwarmIntelligenceTests` | `static void TestFlowFieldObstacleBlocks()` | `YamaEngine.Tests/SwarmIntelligenceTests.cs` | 39 |
| `TestFlushDrainsPendingJobs` | `JobsTests` | `static void TestFlushDrainsPendingJobs()` | `YamaEngine.Tests/JobsTests.cs` | 125 |
| `TestFollowCameraDefaults` | `UnityCinemachineDepthTests` | `static void TestFollowCameraDefaults()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 400 |
| `TestFootContactExtractionByFrame` | `AiNpcIntegrationTests` | `static void TestFootContactExtractionByFrame()` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 85 |
| `TestFootLockHoldsPosition` | `FullBodyIKTests` | `static void TestFootLockHoldsPosition()` | `YamaEngine.Tests/FullBodyIKTests.cs` | 78 |
| `TestFootLockUnlockReleases` | `FullBodyIKTests` | `static void TestFootLockUnlockReleases()` | `YamaEngine.Tests/FullBodyIKTests.cs` | 113 |
| `TestFootPlacementAdvancesPhase` | `FullBodyIKTests` | `static void TestFootPlacementAdvancesPhase()` | `YamaEngine.Tests/FullBodyIKTests.cs` | 160 |
| `TestFootPlacementGeneratesAlternatingTargets` | `FullBodyIKTests` | `static void TestFootPlacementGeneratesAlternatingTargets()` | `YamaEngine.Tests/FullBodyIKTests.cs` | 137 |
| `TestForceCustomDirection` | `ShurikenParticleDepthTests` | `static void TestForceCustomDirection()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 378 |
| `TestForceGravity` | `ShurikenParticleDepthTests` | `static void TestForceGravity()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 364 |
| `TestForceReportGeneratesReportFile` | `PackageCrashReportingTests` | `static void TestForceReportGeneratesReportFile()` | `YamaEngine.Tests/PackageCrashReportingTests.cs` | 147 |
| `TestForceTransition` | `MecanimDepthTests` | `static void TestForceTransition()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 360 |
| `TestForgettingCurveReinforce` | `EnhancedPerceptionDepthTests` | `static void TestForgettingCurveReinforce()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 247 |
| `TestForgettingCurveRetention` | `EnhancedPerceptionDepthTests` | `static void TestForgettingCurveRetention()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 237 |
| `TestFormatDescriptorBytesPerSample` | `AudioDSPRealDepthTests` | `static void TestFormatDescriptorBytesPerSample()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 67 |
| `TestFormatDescriptorClone` | `AudioDSPRealDepthTests` | `static void TestFormatDescriptorClone()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 77 |
| `TestFormatDescriptorCustom` | `AudioDSPRealDepthTests` | `static void TestFormatDescriptorCustom()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 44 |
| `TestFormatDescriptorDefaults` | `AudioDSPRealDepthTests` | `static void TestFormatDescriptorDefaults()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 35 |
| `TestFormatDescriptorDurationSeconds` | `AudioDSPRealDepthTests` | `static void TestFormatDescriptorDurationSeconds()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 53 |
| `TestFormatDescriptorDurationZeroRate` | `AudioDSPRealDepthTests` | `static void TestFormatDescriptorDurationZeroRate()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 61 |
| `TestFormationAddMember` | `MassCrowdDepthTests` | `static void TestFormationAddMember()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 442 |
| `TestFormationCreateGroup` | `MassCrowdDepthTests` | `static void TestFormationCreateGroup()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 432 |
| `TestFormationOffsetCircle` | `MassCrowdDepthTests` | `static void TestFormationOffsetCircle()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 454 |
| `TestFormationOffsetColumn` | `MassCrowdDepthTests` | `static void TestFormationOffsetColumn()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 465 |
| `TestFormationOffsetLine` | `MassCrowdDepthTests` | `static void TestFormationOffsetLine()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 475 |
| `TestFormationOffsetNone` | `MassCrowdDepthTests` | `static void TestFormationOffsetNone()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 486 |
| `TestFormationTypeValues` | `MassCrowdDepthTests` | `static void TestFormationTypeValues()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 54 |
| `TestFormationUpdateGroups` | `MassCrowdDepthTests` | `static void TestFormationUpdateGroups()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 494 |
| `TestFramePlanBuildsGbufferMrt8` | `GpuPipelineTests` | `static void TestFramePlanBuildsGbufferMrt8()` | `YamaEngine.Tests/GpuPipelineTests.cs` | 62 |
| `TestFramePlanPassOrder` | `GpuPipelineTests` | `static void TestFramePlanPassOrder()` | `YamaEngine.Tests/GpuPipelineTests.cs` | 77 |
| `TestFramePlanRespectsFeatureFlags` | `GpuPipelineTests` | `static void TestFramePlanRespectsFeatureFlags()` | `YamaEngine.Tests/GpuPipelineTests.cs` | 107 |
| `TestFrameRangeCountInclusive` | `MovieRenderAndPngTests` | `static void TestFrameRangeCountInclusive()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 60 |
| `TestFrameRangeFrameToTime` | `MovieRenderAndPngTests` | `static void TestFrameRangeFrameToTime()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 80 |
| `TestFrameRangeFrameToTimeZeroRate` | `MovieRenderAndPngTests` | `static void TestFrameRangeFrameToTimeZeroRate()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 87 |
| `TestFrameRangeReversedClampsToSingle` | `MovieRenderAndPngTests` | `static void TestFrameRangeReversedClampsToSingle()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 72 |
| `TestFrameRangeSingleFrame` | `MovieRenderAndPngTests` | `static void TestFrameRangeSingleFrame()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 66 |
| `TestFrameRateIndependence` | `Camera2DSmoothingDepthTests` | `static void TestFrameRateIndependence()` | `YamaEngine.Tests/Camera2DSmoothingDepthTests.cs` | 81 |
| `TestFramingDeclaredPayloadExceedsReceivedReturnsNull` | `NetworkDepthTests` | `static void TestFramingDeclaredPayloadExceedsReceivedReturnsNull()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 389 |
| `TestFreeFallDisplacementMatchesAnalytic` | `PhysicsRealismTests` | `static void TestFreeFallDisplacementMatchesAnalytic()` | `YamaEngine.Tests/PhysicsRealismTests.cs` | 60 |
| `TestFreeFallEnergyConservation` | `PhysicsRealismTests` | `static void TestFreeFallEnergyConservation()` | `YamaEngine.Tests/PhysicsRealismTests.cs` | 162 |
| `TestFreeFallVelocityMatchesAnalytic` | `PhysicsRealismTests` | `static void TestFreeFallVelocityMatchesAnalytic()` | `YamaEngine.Tests/PhysicsRealismTests.cs` | 45 |
| `TestFreeLookRigPosition` | `UnityCinemachineDepthTests` | `static void TestFreeLookRigPosition()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 416 |
| `TestFreeMove` | `KinematicBody2DTests` | `static void TestFreeMove()` | `YamaEngine.Tests/KinematicBody2DTests.cs` | 36 |
| `TestFreeformCartesianBarycentric` | `BlendTree2DModeTests` | `static void TestFreeformCartesianBarycentric()` | `YamaEngine.Tests/BlendTree2DModeTests.cs` | 136 |
| `TestFreeformDirectional45Degrees` | `BlendTree2DModeTests` | `static void TestFreeformDirectional45Degrees()` | `YamaEngine.Tests/BlendTree2DModeTests.cs` | 120 |
| `TestFreeformDirectionalRadiusIndependent` | `BlendTree2DModeTests` | `static void TestFreeformDirectionalRadiusIndependent()` | `YamaEngine.Tests/BlendTree2DModeTests.cs` | 80 |
| `TestFrictionTangent` | `RigidBody2DTests` | `static void TestFrictionTangent()` | `YamaEngine.Tests/RigidBody2DTests.cs` | 100 |
| `TestFrustumCullingSelectsVisibleClusters` | `MicroClusterVisibilityTests` | `static void TestFrustumCullingSelectsVisibleClusters()` | `YamaEngine.Tests/MicroClusterVisibilityTests.cs` | 49 |
| `TestFrustumExtractsSixNormalizedPlanes` | `FrustumCullingTests` | `static void TestFrustumExtractsSixNormalizedPlanes()` | `YamaEngine.Tests/FrustumCullingTests.cs` | 26 |
| `TestFrustumIntersectsTriState` | `FrustumCullingTests` | `static void TestFrustumIntersectsTriState()` | `YamaEngine.Tests/FrustumCullingTests.cs` | 40 |
| `TestFullBodyIKPriorityOrdering` | `FullBodyIKTests` | `static void TestFullBodyIKPriorityOrdering()` | `YamaEngine.Tests/FullBodyIKTests.cs` | 48 |
| `TestFullBodyIKReachesTarget` | `FullBodyIKTests` | `static void TestFullBodyIKReachesTarget()` | `YamaEngine.Tests/FullBodyIKTests.cs` | 22 |
| `TestFullChainLLMDecisionDrivesBehaviorTree` | `NpcBrainWiringTests` | `static void TestFullChainLLMDecisionDrivesBehaviorTree()` | `YamaEngine.Tests/NpcBrainWiringTests.cs` | 209 |
| `TestFullPipelineEndToEnd` | `DeferredAdvancedPipelineTests` | `static void TestFullPipelineEndToEnd()` | `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs` | 309 |
| `TestFullSessionPipelineEndToEnd` | `NetworkSessionManagerTests` | `static void TestFullSessionPipelineEndToEnd()` | `YamaEngine.Tests/NetworkSessionManagerTests.cs` | 145 |
| `TestFunnelBypassesCorner` | `UtilityAIAndPathSmootherTests` | `static void TestFunnelBypassesCorner()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 197 |
| `TestFunnelEmptyPortals` | `UtilityAIAndPathSmootherTests` | `static void TestFunnelEmptyPortals()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 166 |
| `TestFunnelStraightCorridor` | `UtilityAIAndPathSmootherTests` | `static void TestFunnelStraightCorridor()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 178 |
| `TestGBufferNormalEncodingAxisAligned` | `DeferredRenderTests` | `static void TestGBufferNormalEncodingAxisAligned()` | `YamaEngine.Tests/DeferredRenderTests.cs` | 33 |
| `TestGBufferPackDecodeRoundtrip` | `DeferredRenderTests` | `static void TestGBufferPackDecodeRoundtrip()` | `YamaEngine.Tests/DeferredRenderTests.cs` | 15 |
| `TestGBufferShadingModelPacked` | `DeferredRenderTests` | `static void TestGBufferShadingModelPacked()` | `YamaEngine.Tests/DeferredRenderTests.cs` | 44 |
| `TestGGXBrdfAnalyticValues` | `RenderTests` | `static void TestGGXBrdfAnalyticValues()` | `YamaEngine.Tests/RenderTests.cs` | 556 |
| `TestGIProbeAccumulateQuery` | `GIDepthTests` | `static void TestGIProbeAccumulateQuery()` | `YamaEngine.Tests/GIDepthTests.cs` | 79 |
| `TestGJKRaycast` | `CollisionDetectionTests` | `static void TestGJKRaycast()` | `YamaEngine.Tests/CollisionDetectionTests.cs` | 132 |
| `TestGJKSphereIntersectAndSeparate` | `CollisionDetectionTests` | `static void TestGJKSphereIntersectAndSeparate()` | `YamaEngine.Tests/CollisionDetectionTests.cs` | 107 |
| `TestGMAIDefaults` | `LLMIntelligenceDepthTests` | `static void TestGMAIDefaults()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 439 |
| `TestGMAIEnemyStatMultiplier` | `LLMIntelligenceDepthTests` | `static void TestGMAIEnemyStatMultiplier()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 448 |
| `TestGMAIHistoryWindow` | `LLMIntelligenceDepthTests` | `static void TestGMAIHistoryWindow()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 494 |
| `TestGMAIObserveAdaptsGradually` | `LLMIntelligenceDepthTests` | `static void TestGMAIObserveAdaptsGradually()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 484 |
| `TestGMAIObserveHighPerformance` | `LLMIntelligenceDepthTests` | `static void TestGMAIObserveHighPerformance()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 459 |
| `TestGMAIObserveLowPerformance` | `LLMIntelligenceDepthTests` | `static void TestGMAIObserveLowPerformance()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 472 |
| `TestGPUCullingSystemAccumulatesVisibleAndCulled` | `FrustumCullingTests` | `static void TestGPUCullingSystemAccumulatesVisibleAndCulled()` | `YamaEngine.Tests/FrustumCullingTests.cs` | 80 |
| `TestGTAOFlatSurfaceHasNoOcclusion` | `DeferredAdvancedPipelineTests` | `static void TestGTAOFlatSurfaceHasNoOcclusion()` | `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs` | 114 |
| `TestGTAOSkyPixelsReturnFullVisibility` | `DeferredAdvancedPipelineTests` | `static void TestGTAOSkyPixelsReturnFullVisibility()` | `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs` | 135 |
| `TestGameClampsDeltaTime` | `CelGame2DDepthTests` | `static void TestGameClampsDeltaTime()` | `YamaEngine.Tests/CelGame2DDepthTests.cs` | 128 |
| `TestGameDefaults` | `CelGame2DDepthTests` | `static void TestGameDefaults()` | `YamaEngine.Tests/CelGame2DDepthTests.cs` | 121 |
| `TestGameEventDefaults` | `LLMIntelligenceDepthTests` | `static void TestGameEventDefaults()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 513 |
| `TestGameFrameworkActorTicksInWorld` | `GameFrameworkWiringTests` | `static void TestGameFrameworkActorTicksInWorld()` | `YamaEngine.Tests/GameFrameworkWiringTests.cs` | 44 |
| `TestGameObjectAddComponent` | `UnitySceneManagerDepthTests` | `static void TestGameObjectAddComponent()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 242 |
| `TestGameObjectDefaults` | `UnitySceneManagerDepthTests` | `static void TestGameObjectDefaults()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 228 |
| `TestGameObjectMetadata` | `SceneTreeTests` | `static void TestGameObjectMetadata()` | `YamaEngine.Tests/SceneTreeTests.cs` | 297 |
| `TestGameObjectNamed` | `UnitySceneManagerDepthTests` | `static void TestGameObjectNamed()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 235 |
| `TestGameObjectTryGetComponent` | `UnitySceneManagerDepthTests` | `static void TestGameObjectTryGetComponent()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 259 |
| `TestGameSetSceneEvent` | `CelGame2DDepthTests` | `static void TestGameSetSceneEvent()` | `YamaEngine.Tests/CelGame2DDepthTests.cs` | 145 |
| `TestGameSmallDtNotClamped` | `CelGame2DDepthTests` | `static void TestGameSmallDtNotClamped()` | `YamaEngine.Tests/CelGame2DDepthTests.cs` | 137 |
| `TestGameUpdateDrivesCurrentScene` | `CelGame2DDepthTests` | `static void TestGameUpdateDrivesCurrentScene()` | `YamaEngine.Tests/CelGame2DDepthTests.cs` | 157 |
| `TestGameplayActorLifecycleAndComponentTick` | `GameplayTests` | `static void TestGameplayActorLifecycleAndComponentTick()` | `YamaEngine.Tests/GameplayTests.cs` | 14 |
| `TestGameplayWorldDestroysActorAndStopsTicking` | `GameplayTests` | `static void TestGameplayWorldDestroysActorAndStopsTicking()` | `YamaEngine.Tests/GameplayTests.cs` | 101 |
| `TestGameplayWorldSpawnsDefaultPlayerAndScoresMatch` | `GameplayTests` | `static void TestGameplayWorldSpawnsDefaultPlayerAndScoresMatch()` | `YamaEngine.Tests/GameplayTests.cs` | 72 |
| `TestGapAuditAllFeaturesHighCoverage` | `GapAuditTests` | `static void TestGapAuditAllFeaturesHighCoverage()` | `YamaEngine.Tests/GapAuditTests.cs` | 133 |
| `TestGapAuditIslandDetection` | `GapAuditTests` | `static void TestGapAuditIslandDetection()` | `YamaEngine.Tests/GapAuditTests.cs` | 151 |
| `TestGapAuditPassBridgeMatch` | `GapAuditTests` | `static void TestGapAuditPassBridgeMatch()` | `YamaEngine.Tests/GapAuditTests.cs` | 168 |
| `TestGapAuditSummaryContainsMetrics` | `GapAuditTests` | `static void TestGapAuditSummaryContainsMetrics()` | `YamaEngine.Tests/GapAuditTests.cs` | 182 |
| `TestGaussianCurvePeak` | `UtilityAIAndPathSmootherTests` | `static void TestGaussianCurvePeak()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 50 |
| `TestGbufferShadersValidAndMrt8` | `GpuPipelineTests` | `static void TestGbufferShadersValidAndMrt8()` | `YamaEngine.Tests/GpuPipelineTests.cs` | 18 |
| `TestGenActorsInRadius` | `CelEQSDepthTests` | `static void TestGenActorsInRadius()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 185 |
| `TestGenAllActorsByTag` | `CelEQSDepthTests` | `static void TestGenAllActorsByTag()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 172 |
| `TestGenAllActorsOfType` | `CelEQSDepthTests` | `static void TestGenAllActorsOfType()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 160 |
| `TestGenAlongPath` | `CelEQSDepthTests` | `static void TestGenAlongPath()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 217 |
| `TestGenCurrentLocation` | `CelEQSDepthTests` | `static void TestGenCurrentLocation()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 234 |
| `TestGenGrid` | `CelEQSDepthTests` | `static void TestGenGrid()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 209 |
| `TestGenPointsInRadius` | `CelEQSDepthTests` | `static void TestGenPointsInRadius()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 198 |
| `TestGenerateSlotsZero` | `FormationTests` | `static void TestGenerateSlotsZero()` | `YamaEngine.Tests/FormationTests.cs` | 105 |
| `TestGeometryComputeBoundsManual` | `NavMeshBakingRealDepthTests` | `static void TestGeometryComputeBoundsManual()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 245 |
| `TestGeometryComputeNormalsAndBounds` | `NavMeshBakingRealDepthTests` | `static void TestGeometryComputeNormalsAndBounds()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 220 |
| `TestGeometryDefaults` | `NavMeshBakingRealDepthTests` | `static void TestGeometryDefaults()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 211 |
| `TestGetActiveScene` | `UnitySceneManagerDepthTests` | `static void TestGetActiveScene()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 216 |
| `TestGetAgentTargetPositionUnregistered` | `FormationTests` | `static void TestGetAgentTargetPositionUnregistered()` | `YamaEngine.Tests/FormationTests.cs` | 226 |
| `TestGetAgentTargetPositionWithRotation` | `FormationTests` | `static void TestGetAgentTargetPositionWithRotation()` | `YamaEngine.Tests/FormationTests.cs` | 203 |
| `TestGetAllAssetsByType` | `UnityAssetDatabaseDepthTests` | `static void TestGetAllAssetsByType()` | `ci/quarantine-tests/UnityAssetDatabaseDepthTests.cs` | 169 |
| `TestGetAssetByGuid` | `UnityAssetDatabaseDepthTests` | `static void TestGetAssetByGuid()` | `ci/quarantine-tests/UnityAssetDatabaseDepthTests.cs` | 115 |
| `TestGetAssetByGuidString` | `UnityAssetDatabaseDepthTests` | `static void TestGetAssetByGuidString()` | `ci/quarantine-tests/UnityAssetDatabaseDepthTests.cs` | 132 |
| `TestGetAssetByPath` | `UnityAssetDatabaseDepthTests` | `static void TestGetAssetByPath()` | `ci/quarantine-tests/UnityAssetDatabaseDepthTests.cs` | 153 |
| `TestGetAutoTileMask` | `TileMapDepthTests` | `static void TestGetAutoTileMask()` | `YamaEngine.Tests/TileMapDepthTests.cs` | 257 |
| `TestGetConnectedLanes` | `CelZoneGraphDepthTests` | `static void TestGetConnectedLanes()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 263 |
| `TestGetFrameCount` | `AnimatedSpriteEditorTests` | `static void TestGetFrameCount()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 88 |
| `TestGetMissingReturnsNull` | `ShaderMaterialTests` | `static void TestGetMissingReturnsNull()` | `YamaEngine.Tests/ShaderMaterialTests.cs` | 94 |
| `TestGetOrCreateLayer` | `CelRenderLayers2DDepthTests` | `static void TestGetOrCreateLayer()` | `YamaEngine.Tests/CelRenderLayers2DDepthTests.cs` | 61 |
| `TestGetParameterObject` | `ShaderMaterialTests` | `static void TestGetParameterObject()` | `YamaEngine.Tests/ShaderMaterialTests.cs` | 85 |
| `TestGetParameterTyped` | `ShaderMaterialTests` | `static void TestGetParameterTyped()` | `YamaEngine.Tests/ShaderMaterialTests.cs` | 101 |
| `TestGetRegionMissing` | `CelSpriteAtlasDepthTests` | `static void TestGetRegionMissing()` | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 116 |
| `TestGetSceneAt` | `UnitySceneManagerDepthTests` | `static void TestGetSceneAt()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 190 |
| `TestGetSceneByBuildIndex` | `UnitySceneManagerDepthTests` | `static void TestGetSceneByBuildIndex()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 203 |
| `TestGetSceneByName` | `UnitySceneManagerDepthTests` | `static void TestGetSceneByName()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 178 |
| `TestGetSourceRect` | `CelSpriteAtlasDepthTests` | `static void TestGetSourceRect()` | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 125 |
| `TestGetUsedCells` | `TileMapTests` | `static void TestGetUsedCells()` | `YamaEngine.Tests/TileMapTests.cs` | 97 |
| `TestGlobalClipRectNoTransform` | `CanvasItemClipTests` | `static void TestGlobalClipRectNoTransform()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 75 |
| `TestGlobalClipRectWithScale` | `CanvasItemClipTests` | `static void TestGlobalClipRectWithScale()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 102 |
| `TestGlobalClipRectWithTranslation` | `CanvasItemClipTests` | `static void TestGlobalClipRectWithTranslation()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 87 |
| `TestGlobalConduitBlocks` | `MecanimDepthTests` | `static void TestGlobalConduitBlocks()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 337 |
| `TestGltfDataUriAccepted` | `ImporterDepthTests` | `static void TestGltfDataUriAccepted()` | `YamaEngine.Tests/ImporterDepthTests.cs` | 272 |
| `TestGltfExternalBufferPathTraversalRejected` | `ImporterDepthTests` | `static void TestGltfExternalBufferPathTraversalRejected()` | `YamaEngine.Tests/ImporterDepthTests.cs` | 248 |
| `TestGoalCoolDown` | `CelGOAPDepthTests` | `static void TestGoalCoolDown()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 204 |
| `TestGoalDefaults` | `CelGOAPDepthTests` | `static void TestGoalDefaults()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 175 |
| `TestGoalDynamicPriority` | `CelGOAPDepthTests` | `static void TestGoalDynamicPriority()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 183 |
| `TestGoalInvalidWhenAlreadyAchieved` | `CelGOAPDepthTests` | `static void TestGoalInvalidWhenAlreadyAchieved()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 192 |
| `TestGoalIsValidFunc` | `CelGOAPDepthTests` | `static void TestGoalIsValidFunc()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 217 |
| `TestGoapPlannerGeneratesOrderedPlan` | `AITests` | `static void TestGoapPlannerGeneratesOrderedPlan()` | `YamaEngine.Tests/AITests.cs` | 54 |
| `TestGoapWorldStateSemantics` | `AITests` | `static void TestGoapWorldStateSemantics()` | `YamaEngine.Tests/AITests.cs` | 22 |
| `TestGpuDrivenDrawListBuildsVisibleCommands` | `RenderTests` | `static void TestGpuDrivenDrawListBuildsVisibleCommands()` | `YamaEngine.Tests/RenderTests.cs` | 186 |
| `TestGpuDrivenDrawListSortsBySortKey` | `RenderTests` | `static void TestGpuDrivenDrawListSortsBySortKey()` | `YamaEngine.Tests/RenderTests.cs` | 274 |
| `TestGpuInstanceDataFromTransform` | `RenderTests` | `static void TestGpuInstanceDataFromTransform()` | `YamaEngine.Tests/RenderTests.cs` | 734 |
| `TestGpuPipelineBridgeExecutesPasses` | `GpuPipelineTests` | `static void TestGpuPipelineBridgeExecutesPasses()` | `YamaEngine.Tests/GpuPipelineTests.cs` | 189 |
| `TestGpuShaderCompilerDeterministic` | `GpuPipelineTests` | `static void TestGpuShaderCompilerDeterministic()` | `YamaEngine.Tests/GpuPipelineTests.cs` | 156 |
| `TestGpuShaderCompilerRejectsEmpty` | `GpuPipelineTests` | `static void TestGpuShaderCompilerRejectsEmpty()` | `YamaEngine.Tests/GpuPipelineTests.cs` | 181 |
| `TestGraphDataCRUD` | `CelZoneGraphDepthTests` | `static void TestGraphDataCRUD()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 181 |
| `TestGrassGenerationAndVisible` | `TerrainDepthTests` | `static void TestGrassGenerationAndVisible()` | `YamaEngine.Tests/TerrainDepthTests.cs` | 100 |
| `TestGravityAffectsVelocity` | `CelParticleSystem2DDepthTests` | `static void TestGravityAffectsVelocity()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 145 |
| `TestGravityDirectionDefault` | `CelPhysics2DDepthTests` | `static void TestGravityDirectionDefault()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 108 |
| `TestGravityIntegration` | `CPUParticles2DTests` | `static void TestGravityIntegration()` | `YamaEngine.Tests/CPUParticles2DTests.cs` | 110 |
| `TestGravityIntegration` | `RigidBody2DTests` | `static void TestGravityIntegration()` | `YamaEngine.Tests/RigidBody2DTests.cs` | 35 |
| `TestGravityIntegrationVelocity` | `CelPhysics2DDepthTests` | `static void TestGravityIntegrationVelocity()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 97 |
| `TestGravityScaleZero` | `RigidBody2DTests` | `static void TestGravityScaleZero()` | `YamaEngine.Tests/RigidBody2DTests.cs` | 46 |
| `TestGravitySemiImplicitEuler` | `VFXTests` | `static void TestGravitySemiImplicitEuler()` | `YamaEngine.Tests/VFXTests.cs` | 31 |
| `TestGridLayout2x2` | `UILayoutDepthTests` | `static void TestGridLayout2x2()` | `YamaEngine.Tests/UILayoutDepthTests.cs` | 227 |
| `TestGroupDefaults` | `MassCrowdDepthTests` | `static void TestGroupDefaults()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 555 |
| `TestGroupInactiveExcludedFromQuery` | `CounterComponent` | `static void TestGroupInactiveExcludedFromQuery()` | `YamaEngine.Tests/SceneObjectTests.cs` | 244 |
| `TestGroupMembershipAndQuery` | `CounterComponent` | `static void TestGroupMembershipAndQuery()` | `YamaEngine.Tests/SceneObjectTests.cs` | 210 |
| `TestHSMForceRootState` | `CelFSMDepthTests` | `static void TestHSMForceRootState()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 346 |
| `TestHSMGetCurrentStateHierarchy` | `CelFSMDepthTests` | `static void TestHSMGetCurrentStateHierarchy()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 387 |
| `TestHSMGetStateAtPath` | `CelFSMDepthTests` | `static void TestHSMGetStateAtPath()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 375 |
| `TestHSMRootPath` | `CelFSMDepthTests` | `static void TestHSMRootPath()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 333 |
| `TestHSMSubStateMachinePath` | `CelFSMDepthTests` | `static void TestHSMSubStateMachinePath()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 357 |
| `TestHalfDimensionsUnaffectedByRotation` | `Camera2DViewportDepthTests` | `static void TestHalfDimensionsUnaffectedByRotation()` | `YamaEngine.Tests/Camera2DViewportDepthTests.cs` | 140 |
| `TestHalfPrecisionUnderflowSafe` | `FoundationalDepthTests` | `static void TestHalfPrecisionUnderflowSafe()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 193 |
| `TestHaltonSequenceMatchesKnownValues` | `RenderTests` | `static void TestHaltonSequenceMatchesKnownValues()` | `YamaEngine.Tests/RenderTests.cs` | 366 |
| `TestHandleEquality` | `AssetHandleDepthTests` | `static void TestHandleEquality()` | `YamaEngine.Tests/AssetHandleDepthTests.cs` | 73 |
| `TestHandleInvalidDefault` | `CelStateTreeDepthTests` | `static void TestHandleInvalidDefault()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 94 |
| `TestHandleNew` | `AssetHandleDepthTests` | `static void TestHandleNew()` | `YamaEngine.Tests/AssetHandleDepthTests.cs` | 32 |
| `TestHandleParse` | `AssetHandleDepthTests` | `static void TestHandleParse()` | `YamaEngine.Tests/AssetHandleDepthTests.cs` | 47 |
| `TestHandleToString` | `AssetHandleDepthTests` | `static void TestHandleToString()` | `YamaEngine.Tests/AssetHandleDepthTests.cs` | 62 |
| `TestHandleWithNullInstance` | `CelStateTreeDepthTests` | `static void TestHandleWithNullInstance()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 100 |
| `TestHandleWithZeroEntity` | `CelStateTreeDepthTests` | `static void TestHandleWithZeroEntity()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 108 |
| `TestHandleZero` | `AssetHandleDepthTests` | `static void TestHandleZero()` | `YamaEngine.Tests/AssetHandleDepthTests.cs` | 24 |
| `TestHasParameter` | `ShaderMaterialTests` | `static void TestHasParameter()` | `YamaEngine.Tests/ShaderMaterialTests.cs` | 126 |
| `TestHasTargetNoKey` | `CelStateTreeDepthTests` | `static void TestHasTargetNoKey()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 310 |
| `TestHasTargetZeroId` | `CelStateTreeDepthTests` | `static void TestHasTargetZeroId()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 316 |
| `TestHeadOnCollisionDeflects` | `ORCAAvoidanceTests` | `static void TestHeadOnCollisionDeflects()` | `YamaEngine.Tests/ORCAAvoidanceTests.cs` | 92 |
| `TestHeaderMagicAndDefaults` | `NavMeshQueryRealDepthTests` | `static void TestHeaderMagicAndDefaults()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 68 |
| `TestHealActionDefaults` | `AIControllerDepthTests` | `static void TestHealActionDefaults()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 311 |
| `TestHealthConditionHighHp` | `CelStateTreeDepthTests` | `static void TestHealthConditionHighHp()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 333 |
| `TestHealthConditionLowHp` | `CelStateTreeDepthTests` | `static void TestHealthConditionLowHp()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 325 |
| `TestHearingMaxAgeExpire` | `EnhancedPerceptionDepthTests` | `static void TestHearingMaxAgeExpire()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 500 |
| `TestHearingSenseReportNoise` | `EnhancedPerceptionDepthTests` | `static void TestHearingSenseReportNoise()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 485 |
| `TestHeartbeatAndUpdateNoThrow` | `NetworkSessionManagerTests` | `static void TestHeartbeatAndUpdateNoThrow()` | `YamaEngine.Tests/NetworkSessionManagerTests.cs` | 200 |
| `TestHeightPreferHigher` | `CelEQSDepthTests` | `static void TestHeightPreferHigher()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 377 |
| `TestHeightfieldConstruction` | `NavMeshBakingRealDepthTests` | `static void TestHeightfieldConstruction()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 310 |
| `TestHeightfieldIndex` | `NavMeshBakingRealDepthTests` | `static void TestHeightfieldIndex()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 324 |
| `TestHeightfieldMinDimensions` | `NavMeshBakingRealDepthTests` | `static void TestHeightfieldMinDimensions()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 334 |
| `TestHeightfieldShapeRaycast` | `RaycastShapeTests` | `static void TestHeightfieldShapeRaycast()` | `YamaEngine.Tests/RaycastShapeTests.cs` | 114 |
| `TestHeightmapAddHill` | `TerrainDepthTests` | `static void TestHeightmapAddHill()` | `YamaEngine.Tests/TerrainDepthTests.cs` | 64 |
| `TestHeightmapBilinearSample` | `TerrainDepthTests` | `static void TestHeightmapBilinearSample()` | `YamaEngine.Tests/TerrainDepthTests.cs` | 35 |
| `TestHeightmapFlatNormalUp` | `TerrainDepthTests` | `static void TestHeightmapFlatNormalUp()` | `YamaEngine.Tests/TerrainDepthTests.cs` | 54 |
| `TestHeightmapOutsideReturnsZero` | `TerrainDepthTests` | `static void TestHeightmapOutsideReturnsZero()` | `YamaEngine.Tests/TerrainDepthTests.cs` | 45 |
| `TestHeightmapSetClamp` | `TerrainDepthTests` | `static void TestHeightmapSetClamp()` | `YamaEngine.Tests/TerrainDepthTests.cs` | 25 |
| `TestHenyeyGreensteinPhaseFunction` | `RenderTests` | `static void TestHenyeyGreensteinPhaseFunction()` | `YamaEngine.Tests/RenderTests.cs` | 718 |
| `TestHiddenLayerFiltered` | `CelRenderLayers2DDepthTests` | `static void TestHiddenLayerFiltered()` | `YamaEngine.Tests/CelRenderLayers2DDepthTests.cs` | 128 |
| `TestHideInInspectorIsMarker` | `UnityEditorSerializationDepthTests` | `static void TestHideInInspectorIsMarker()` | `ci/quarantine-tests/UnityEditorSerializationDepthTests.cs` | 50 |
| `TestHierarchyTraversal` | `SceneTreeTests` | `static void TestHierarchyTraversal()` | `YamaEngine.Tests/SceneTreeTests.cs` | 148 |
| `TestHighCostAreaStillReachable` | `NavMeshQueryTests` | `static void TestHighCostAreaStillReachable()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 378 |
| `TestHighSpeedFastApproach` | `Camera2DSmoothingDepthTests` | `static void TestHighSpeedFastApproach()` | `YamaEngine.Tests/Camera2DSmoothingDepthTests.cs` | 64 |
| `TestHitsCeiling` | `KinematicBody2DTests` | `static void TestHitsCeiling()` | `YamaEngine.Tests/KinematicBody2DTests.cs` | 113 |
| `TestHitsWall` | `KinematicBody2DTests` | `static void TestHitsWall()` | `YamaEngine.Tests/KinematicBody2DTests.cs` | 85 |
| `TestHoldModifierGatesByHoldTime` | `InputTests` | `static void TestHoldModifierGatesByHoldTime()` | `YamaEngine.Tests/InputTests.cs` | 163 |
| `TestHorizontalLayoutStacksRight` | `UILayoutDepthTests` | `static void TestHorizontalLayoutStacksRight()` | `YamaEngine.Tests/UILayoutDepthTests.cs` | 196 |
| `TestHzbHierarchicalDepthPyramid` | `RenderTests` | `static void TestHzbHierarchicalDepthPyramid()` | `YamaEngine.Tests/RenderTests.cs` | 675 |
| `TestHzbOcclusionBufferRejectsHiddenBounds` | `RenderTests` | `static void TestHzbOcclusionBufferRejectsHiddenBounds()` | `YamaEngine.Tests/RenderTests.cs` | 168 |
| `TestIKConstraintReachesTarget` | `ControlRigEvaluationTests` | `static void TestIKConstraintReachesTarget()` | `YamaEngine.Tests/ControlRigEvaluationTests.cs` | 118 |
| `TestIblShadersValid` | `GapAuditTests` | `static void TestIblShadersValid()` | `YamaEngine.Tests/GapAuditTests.cs` | 16 |
| `TestIdentityCenter` | `Camera2DViewportDepthTests` | `static void TestIdentityCenter()` | `YamaEngine.Tests/Camera2DViewportDepthTests.cs` | 23 |
| `TestIgnoreCache` | `GodotResourceLoaderTests` | `static void TestIgnoreCache()` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 144 |
| `TestImageTintColorAndStretch` | `UIControlsDepthTests` | `static void TestImageTintColorAndStretch()` | `YamaEngine.Tests/UIControlsDepthTests.cs` | 354 |
| `TestImportBinaryEmptyFails` | `DataTableDepthTests` | `static void TestImportBinaryEmptyFails()` | `YamaEngine.Tests/DataTableDepthTests.cs` | 52 |
| `TestImportBinaryHugeColCountRejected` | `DataTableDepthTests` | `static void TestImportBinaryHugeColCountRejected()` | `YamaEngine.Tests/DataTableDepthTests.cs` | 71 |
| `TestImportBinaryHugeStringPrefixNoOom` | `DataTableDepthTests` | `static void TestImportBinaryHugeStringPrefixNoOom()` | `YamaEngine.Tests/DataTableDepthTests.cs` | 83 |
| `TestImportBinaryMalformedVarintRejected` | `DataTableDepthTests` | `static void TestImportBinaryMalformedVarintRejected()` | `YamaEngine.Tests/DataTableDepthTests.cs` | 93 |
| `TestImportBinaryNegativeRowCountRejected` | `DataTableDepthTests` | `static void TestImportBinaryNegativeRowCountRejected()` | `YamaEngine.Tests/DataTableDepthTests.cs` | 59 |
| `TestImportBinaryValid` | `DataTableDepthTests` | `static void TestImportBinaryValid()` | `YamaEngine.Tests/DataTableDepthTests.cs` | 45 |
| `TestImpulseListenerChannelFilter` | `UnityCinemachineDepthTests` | `static void TestImpulseListenerChannelFilter()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 242 |
| `TestImpulseListenerDefaults` | `UnityCinemachineDepthTests` | `static void TestImpulseListenerDefaults()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 224 |
| `TestImpulseListenerDisabledIgnores` | `UnityCinemachineDepthTests` | `static void TestImpulseListenerDisabledIgnores()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 234 |
| `TestImpulseListenerReceiveStarts` | `UnityCinemachineDepthTests` | `static void TestImpulseListenerReceiveStarts()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 253 |
| `TestImpulseMomentumTheorem` | `PhysicsRealismTests` | `static void TestImpulseMomentumTheorem()` | `YamaEngine.Tests/PhysicsRealismTests.cs` | 109 |
| `TestInBounds` | `Navigation2DTests` | `static void TestInBounds()` | `YamaEngine.Tests/Navigation2DTests.cs` | 44 |
| `TestInEngineCodeEditorEditsSavesAndReportsDiagnostics` | `EditorTests` | `static void TestInEngineCodeEditorEditsSavesAndReportsDiagnostics(string tempRoot)` | `YamaEngine.Tests/EditorTests.cs` | 112 |
| `TestInactiveSkipsUpdate` | `CounterComponent` | `static void TestInactiveSkipsUpdate()` | `YamaEngine.Tests/SceneObjectTests.cs` | 50 |
| `TestInertiaOverride` | `RigidBody2DRotationTests` | `static void TestInertiaOverride()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 72 |
| `TestInertiaOverrideZeroFallsBack` | `RigidBody2DRotationTests` | `static void TestInertiaOverrideZeroFallsBack()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 178 |
| `TestInfiniteRangeVolume` | `PostProcessVolumeDepthTests` | `static void TestInfiniteRangeVolume()` | `YamaEngine.Tests/PostProcessVolumeDepthTests.cs` | 99 |
| `TestInfluenceMapDecayAndClear` | `SwarmIntelligenceTests` | `static void TestInfluenceMapDecayAndClear()` | `YamaEngine.Tests/SwarmIntelligenceTests.cs` | 87 |
| `TestInfluenceMapGaussian` | `SwarmIntelligenceTests` | `static void TestInfluenceMapGaussian()` | `YamaEngine.Tests/SwarmIntelligenceTests.cs` | 70 |
| `TestInfluenceMapSample` | `SwarmIntelligenceTests` | `static void TestInfluenceMapSample()` | `YamaEngine.Tests/SwarmIntelligenceTests.cs` | 105 |
| `TestInitialStateIndex` | `MecanimDepthTests` | `static void TestInitialStateIndex()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 371 |
| `TestInitialVelocity` | `CPUParticles2DTests` | `static void TestInitialVelocity()` | `YamaEngine.Tests/CPUParticles2DTests.cs` | 90 |
| `TestInitialVelocityWithGravity` | `VFXTests` | `static void TestInitialVelocityWithGravity()` | `YamaEngine.Tests/VFXTests.cs` | 145 |
| `TestInsertFrameAtPosition` | `AnimatedSpriteEditorTests` | `static void TestInsertFrameAtPosition()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 96 |
| `TestInsertFrameClampIndex` | `AnimatedSpriteEditorTests` | `static void TestInsertFrameClampIndex()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 107 |
| `TestInspectorSessionRejectsWrongValueTypes` | `EditorAssetPipelineV2Tests` | `static void TestInspectorSessionRejectsWrongValueTypes()` | `YamaEngine.Tests/EditorAssetPipelineV2Tests.cs` | 47 |
| `TestInstanceBind` | `CelStateTreeDepthTests` | `static void TestInstanceBind()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 423 |
| `TestInstanceBindEmptyAsset` | `CelStateTreeDepthTests` | `static void TestInstanceBindEmptyAsset()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 431 |
| `TestInstanceFailedTransition` | `CelStateTreeDepthTests` | `static void TestInstanceFailedTransition()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 548 |
| `TestInstanceNextStateWraps` | `CelStateTreeDepthTests` | `static void TestInstanceNextStateWraps()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 502 |
| `TestInstancePause` | `CelStateTreeDepthTests` | `static void TestInstancePause()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 519 |
| `TestInstanceReenterState` | `CelStateTreeDepthTests` | `static void TestInstanceReenterState()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 481 |
| `TestInstanceReset` | `CelStateTreeDepthTests` | `static void TestInstanceReset()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 564 |
| `TestInstanceStart` | `CelStateTreeDepthTests` | `static void TestInstanceStart()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 438 |
| `TestInstanceStartNoAsset` | `CelStateTreeDepthTests` | `static void TestInstanceStartNoAsset()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 448 |
| `TestInstanceStateDataResetsOnEnter` | `CelStateTreeDepthTests` | `static void TestInstanceStateDataResetsOnEnter()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 579 |
| `TestInstanceStop` | `CelStateTreeDepthTests` | `static void TestInstanceStop()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 455 |
| `TestInstanceSucceededTransition` | `CelStateTreeDepthTests` | `static void TestInstanceSucceededTransition()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 531 |
| `TestInstanceTickTransitionsAfterTimer` | `CelStateTreeDepthTests` | `static void TestInstanceTickTransitionsAfterTimer()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 466 |
| `TestInstantTransition` | `MecanimDepthTests` | `static void TestInstantTransition()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 174 |
| `TestInstantiateDeepCopiesHierarchy` | `CounterComponent` | `static void TestInstantiateDeepCopiesHierarchy()` | `YamaEngine.Tests/SceneObjectTests.cs` | 70 |
| `TestInstantiateIsIndependent` | `CounterComponent` | `static void TestInstantiateIsIndependent()` | `YamaEngine.Tests/SceneObjectTests.cs` | 106 |
| `TestIntConditionOperators` | `MecanimDepthTests` | `static void TestIntConditionOperators()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 117 |
| `TestIntegrateRotation` | `RigidBody2DRotationTests` | `static void TestIntegrateRotation()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 118 |
| `TestIntegrationFullCycle` | `CelGOAPDepthTests` | `static void TestIntegrationFullCycle()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 616 |
| `TestIntegrationMultipleSeekAgents` | `MassCrowdDepthTests` | `static void TestIntegrationMultipleSeekAgents()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 577 |
| `TestInteractionInterface` | `SmartObjectsDepthTests` | `static void TestInteractionInterface()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 708 |
| `TestInterestGraphObserverLifecycle` | `NetworkSessionManagerTests` | `static void TestInterestGraphObserverLifecycle()` | `YamaEngine.Tests/NetworkSessionManagerTests.cs` | 131 |
| `TestInterval` | `TweenLifecycleTests` | `static void TestInterval()` | `YamaEngine.Tests/TweenLifecycleTests.cs` | 66 |
| `TestIntervalAsGroupAnchor` | `TweenLifecycleTests` | `static void TestIntervalAsGroupAnchor()` | `YamaEngine.Tests/TweenLifecycleTests.cs` | 224 |
| `TestInvalidConstruction` | `Navigation2DTests` | `static void TestInvalidConstruction()` | `YamaEngine.Tests/Navigation2DTests.cs` | 219 |
| `TestInvalidLayerBounds` | `TileMapTests` | `static void TestInvalidLayerBounds()` | `YamaEngine.Tests/TileMapTests.cs` | 110 |
| `TestInvertModifierComponents` | `InputTests` | `static void TestInvertModifierComponents()` | `YamaEngine.Tests/InputTests.cs` | 77 |
| `TestInverter` | `CelBehaviorTreeV2DepthTests` | `static void TestInverter()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 319 |
| `TestInverterPassthroughRunning` | `CelBehaviorTreeV2DepthTests` | `static void TestInverterPassthroughRunning()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 329 |
| `TestIsFinishedAfterNoLoopClip` | `CelAnimStateMachine2DDepthTests` | `static void TestIsFinishedAfterNoLoopClip()` | `YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs` | 203 |
| `TestIsInViewDirectionBehind` | `StreamingTests` | `static void TestIsInViewDirectionBehind()` | `YamaEngine.Tests/StreamingTests.cs` | 78 |
| `TestIsInViewDirectionForward` | `StreamingTests` | `static void TestIsInViewDirectionForward()` | `YamaEngine.Tests/StreamingTests.cs` | 68 |
| `TestIsInViewDirectionOutsideFOV` | `StreamingTests` | `static void TestIsInViewDirectionOutsideFOV()` | `YamaEngine.Tests/StreamingTests.cs` | 88 |
| `TestItemDefaults` | `CelEQSDepthTests` | `static void TestItemDefaults()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 43 |
| `TestItemWithPosition` | `CelEQSDepthTests` | `static void TestItemWithPosition()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 53 |
| `TestJobEstimatedTimeRemaining` | `MovieRenderAndPngTests` | `static void TestJobEstimatedTimeRemaining()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 112 |
| `TestJobEstimatedTimeRemainingZeroWhenNotRendering` | `MovieRenderAndPngTests` | `static void TestJobEstimatedTimeRemainingZeroWhenNotRendering()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 127 |
| `TestJobOutputPathCombinesSettingsAndName` | `MovieRenderAndPngTests` | `static void TestJobOutputPathCombinesSettingsAndName()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 149 |
| `TestJobProgressPercentages` | `MovieRenderAndPngTests` | `static void TestJobProgressPercentages()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 96 |
| `TestJobResetRestoresQueued` | `MovieRenderAndPngTests` | `static void TestJobResetRestoresQueued()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 135 |
| `TestJoinSessionClientTransitionsToInRoom` | `NetworkSessionManagerTests` | `static void TestJoinSessionClientTransitionsToInRoom()` | `YamaEngine.Tests/NetworkSessionManagerTests.cs` | 77 |
| `TestJpegEncoderWritesSoiEoi` | `MovieRenderAndPngTests` | `static void TestJpegEncoderWritesSoiEoi()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 331 |
| `TestJpegScaleQuantTableQualityClamp` | `MovieRenderAndPngTests` | `static void TestJpegScaleQuantTableQualityClamp()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 353 |
| `TestJsonSaveLoadRoundTrip` | `DataAssetDepthTests` | `static void TestJsonSaveLoadRoundTrip()` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 371 |
| `TestJsonWrapper` | `BinarySerializerDepthTests` | `static void TestJsonWrapper()` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 325 |
| `TestJumpFilter` | `NavMeshQueryRealDepthTests` | `static void TestJumpFilter()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 200 |
| `TestKill` | `TweenLifecycleTests` | `static void TestKill()` | `YamaEngine.Tests/TweenLifecycleTests.cs` | 188 |
| `TestKimodoConverterProducesPlayableClip` | `AiNpcIntegrationTests` | `static void TestKimodoConverterProducesPlayableClip()` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 40 |
| `TestKimodoConverterRetargetsExistingSkeleton` | `AiNpcIntegrationTests` | `static void TestKimodoConverterRetargetsExistingSkeleton()` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 71 |
| `TestKimodoHttpClientRoundtrip` | `AiNpcIntegrationTests` | `static void TestKimodoHttpClientRoundtrip()` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 174 |
| `TestKineticFrictionDeceleration` | `PhysicsRealismTests` | `static void TestKineticFrictionDeceleration()` | `YamaEngine.Tests/PhysicsRealismTests.cs` | 261 |
| `TestKnownLimitationsAreExplicitAndMinimal` | `SelfCheckTests` | `void TestKnownLimitationsAreExplicitAndMinimal()` | `YamaEngine.Tests/SelfCheckTests.cs` | 23 |
| `TestLLMConfigFactoryCreateClientIsReady` | `NpcBrainWiringTests` | `static void TestLLMConfigFactoryCreateClientIsReady()` | `YamaEngine.Tests/NpcBrainWiringTests.cs` | 201 |
| `TestLLMConfigFactoryDeepSeekSetsEndpoint` | `NpcBrainWiringTests` | `static void TestLLMConfigFactoryDeepSeekSetsEndpoint()` | `YamaEngine.Tests/NpcBrainWiringTests.cs` | 161 |
| `TestLLMConfigFactoryFromEnvironment` | `NpcBrainWiringTests` | `static void TestLLMConfigFactoryFromEnvironment()` | `YamaEngine.Tests/NpcBrainWiringTests.cs` | 179 |
| `TestLLMConfigFactoryLocalOllama` | `NpcBrainWiringTests` | `static void TestLLMConfigFactoryLocalOllama()` | `YamaEngine.Tests/NpcBrainWiringTests.cs` | 170 |
| `TestLLMPlatformValues` | `LLMIntelligenceDepthTests` | `static void TestLLMPlatformValues()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 26 |
| `TestLLMRoleValues` | `LLMIntelligenceDepthTests` | `static void TestLLMRoleValues()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 36 |
| `TestLODChainDefault5Levels` | `LODDepthTests` | `static void TestLODChainDefault5Levels()` | `YamaEngine.Tests/LODDepthTests.cs` | 119 |
| `TestLODControllerCoverageSelection` | `LODDepthTests` | `static void TestLODControllerCoverageSelection()` | `YamaEngine.Tests/LODDepthTests.cs` | 155 |
| `TestLODControllerCrossFadeTransition` | `LODDepthTests` | `static void TestLODControllerCrossFadeTransition()` | `YamaEngine.Tests/LODDepthTests.cs` | 233 |
| `TestLODControllerGroupSync` | `LODDepthTests` | `static void TestLODControllerGroupSync()` | `YamaEngine.Tests/LODDepthTests.cs` | 201 |
| `TestLODControllerHysteresisNoFlicker` | `LODDepthTests` | `static void TestLODControllerHysteresisNoFlicker()` | `YamaEngine.Tests/LODDepthTests.cs` | 173 |
| `TestLTMEncounterAndConfidence` | `EnhancedPerceptionDepthTests` | `static void TestLTMEncounterAndConfidence()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 256 |
| `TestLTMGetEntry` | `EnhancedPerceptionDepthTests` | `static void TestLTMGetEntry()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 267 |
| `TestLTMMultipleEncounters` | `EnhancedPerceptionDepthTests` | `static void TestLTMMultipleEncounters()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 278 |
| `TestLandInelastic` | `RigidBody2DTests` | `static void TestLandInelastic()` | `YamaEngine.Tests/RigidBody2DTests.cs` | 79 |
| `TestLandsOnFloor` | `KinematicBody2DTests` | `static void TestLandsOnFloor()` | `YamaEngine.Tests/KinematicBody2DTests.cs` | 55 |
| `TestLaneContainsPointXZ` | `CelZoneGraphDepthTests` | `static void TestLaneContainsPointXZ()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 99 |
| `TestLaneDefaults` | `CelZoneGraphDepthTests` | `static void TestLaneDefaults()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 23 |
| `TestLaneGetClosestPoint` | `CelZoneGraphDepthTests` | `static void TestLaneGetClosestPoint()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 79 |
| `TestLaneGetPositionAtDistancePolyline` | `CelZoneGraphDepthTests` | `static void TestLaneGetPositionAtDistancePolyline()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 64 |
| `TestLaneGetPositionAtT` | `CelZoneGraphDepthTests` | `static void TestLaneGetPositionAtT()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 52 |
| `TestLaneGetTAtClosestPoint` | `CelZoneGraphDepthTests` | `static void TestLaneGetTAtClosestPoint()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 89 |
| `TestLaneLength` | `CelZoneGraphDepthTests` | `static void TestLaneLength()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 33 |
| `TestLaneRightVec` | `CelZoneGraphDepthTests` | `static void TestLaneRightVec()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 42 |
| `TestLaneTagQueries` | `CelZoneGraphDepthTests` | `static void TestLaneTagQueries()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 107 |
| `TestLateralPassSmallDeflection` | `ORCAAvoidanceTests` | `static void TestLateralPassSmallDeflection()` | `YamaEngine.Tests/ORCAAvoidanceTests.cs` | 158 |
| `TestLayerCollisionMask` | `UnityPhysicsDepthTests` | `static void TestLayerCollisionMask()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 276 |
| `TestLayerCollisionMatrixCustom` | `UnityPhysicsDepthTests` | `static void TestLayerCollisionMatrixCustom()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 251 |
| `TestLayerCollisionMatrixDefaults` | `UnityPhysicsDepthTests` | `static void TestLayerCollisionMatrixDefaults()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 241 |
| `TestLayerDefaults` | `CelRenderLayers2DDepthTests` | `static void TestLayerDefaults()` | `YamaEngine.Tests/CelRenderLayers2DDepthTests.cs` | 25 |
| `TestLayerMaskGetMask` | `UnityPhysicsDepthTests` | `static void TestLayerMaskGetMask()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 229 |
| `TestLayerNamedCtor` | `CelRenderLayers2DDepthTests` | `static void TestLayerNamedCtor()` | `YamaEngine.Tests/CelRenderLayers2DDepthTests.cs` | 39 |
| `TestLayeredBoneBlendMasksUpperBodyOnly` | `AnimationTests` | `static void TestLayeredBoneBlendMasksUpperBodyOnly()` | `YamaEngine.Tests/AnimationTests.cs` | 286 |
| `TestLayoutChangeNeedsBarrier` | `VulkanBackendTests` | `static void TestLayoutChangeNeedsBarrier()` | `YamaEngine.Tests/VulkanBackendTests.cs` | 51 |
| `TestLeaveRoomReturnsToLobby` | `NetworkSessionManagerTests` | `static void TestLeaveRoomReturnsToLobby()` | `YamaEngine.Tests/NetworkSessionManagerTests.cs` | 93 |
| `TestLensFlareGhosts` | `UnityColorGradingDepthTests` | `static void TestLensFlareGhosts()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 271 |
| `TestLerpAngleShortestArc` | `CelSkeletalAnimation2DDepthTests` | `static void TestLerpAngleShortestArc()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 321 |
| `TestLifecycleDispatcherIsolation` | `ScriptAbiTests` | `static void TestLifecycleDispatcherIsolation()` | `YamaEngine.Tests/ScriptAbiTests.cs` | 86 |
| `TestLifetimeAgingKill` | `ShurikenParticleDepthTests` | `static void TestLifetimeAgingKill()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 325 |
| `TestLifetimeExpiryRecycles` | `VFXTests` | `static void TestLifetimeExpiryRecycles()` | `YamaEngine.Tests/VFXTests.cs` | 56 |
| `TestLifetimeNoKill` | `ShurikenParticleDepthTests` | `static void TestLifetimeNoKill()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 346 |
| `TestLifetimeRecycle` | `CPUParticles2DTests` | `static void TestLifetimeRecycle()` | `YamaEngine.Tests/CPUParticles2DTests.cs` | 129 |
| `TestLiftGammaGainNeutral` | `UnityColorGradingDepthTests` | `static void TestLiftGammaGainNeutral()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 115 |
| `TestLightComponentDefaults` | `UnityLightingDepthTests` | `static void TestLightComponentDefaults()` | `YamaEngine.Tests/UnityLightingDepthTests.cs` | 33 |
| `TestLightTypeValues` | `UnityLightingDepthTests` | `static void TestLightTypeValues()` | `YamaEngine.Tests/UnityLightingDepthTests.cs` | 24 |
| `TestLightmapModeValues` | `UnityLightingDepthTests` | `static void TestLightmapModeValues()` | `YamaEngine.Tests/UnityLightingDepthTests.cs` | 101 |
| `TestLightmapSettingsCustom` | `UnityLightingDepthTests` | `static void TestLightmapSettingsCustom()` | `YamaEngine.Tests/UnityLightingDepthTests.cs` | 116 |
| `TestLightmapSettingsDefaults` | `UnityLightingDepthTests` | `static void TestLightmapSettingsDefaults()` | `YamaEngine.Tests/UnityLightingDepthTests.cs` | 88 |
| `TestLimitClampsCamera` | `Camera2DViewportDepthTests` | `static void TestLimitClampsCamera()` | `YamaEngine.Tests/Camera2DViewportDepthTests.cs` | 123 |
| `TestLimiterBrickwall` | `AudioDSPRealDepthTests` | `static void TestLimiterBrickwall()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 690 |
| `TestLimiterDefaults` | `AudioDSPRealDepthTests` | `static void TestLimiterDefaults()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 668 |
| `TestLimiterHardMode` | `AudioDSPRealDepthTests` | `static void TestLimiterHardMode()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 676 |
| `TestLimiterLimitModeEnum` | `AudioDSPRealDepthTests` | `static void TestLimiterLimitModeEnum()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 700 |
| `TestLineSymmetryAndSpacing` | `FormationTests` | `static void TestLineSymmetryAndSpacing()` | `YamaEngine.Tests/FormationTests.cs` | 29 |
| `TestLinearCurveEndpoints` | `UtilityAIAndPathSmootherTests` | `static void TestLinearCurveEndpoints()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 32 |
| `TestLinkwitzRileyCrossoverSum` | `AudioDSPRealDepthTests` | `static void TestLinkwitzRileyCrossoverSum()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 310 |
| `TestLinkwitzRileyDefaults` | `AudioDSPRealDepthTests` | `static void TestLinkwitzRileyDefaults()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 303 |
| `TestLinkwitzRileyLowPassDC` | `AudioDSPRealDepthTests` | `static void TestLinkwitzRileyLowPassDC()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 319 |
| `TestLoadCacheHit` | `GodotResourceLoaderTests` | `static void TestLoadCacheHit()` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 87 |
| `TestLoadCreatesAndCaches` | `GodotResourceLoaderTests` | `static void TestLoadCreatesAndCaches()` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 73 |
| `TestLoadFromFileMissing` | `DataAssetDepthTests` | `static void TestLoadFromFileMissing()` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 419 |
| `TestLoadMissing` | `GodotResourceLoaderTests` | `static void TestLoadMissing()` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 100 |
| `TestLoadSceneAdditive` | `UnitySceneManagerDepthTests` | `static void TestLoadSceneAdditive()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 100 |
| `TestLoadSceneExisting` | `UnitySceneManagerDepthTests` | `static void TestLoadSceneExisting()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 89 |
| `TestLoadSceneModeValues` | `UnitySceneManagerDepthTests` | `static void TestLoadSceneModeValues()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 19 |
| `TestLoadSceneSingle` | `UnitySceneManagerDepthTests` | `static void TestLoadSceneSingle()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 76 |
| `TestLoadUnloadEvents` | `DataAssetDepthTests` | `static void TestLoadUnloadEvents()` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 88 |
| `TestLoadedBundleRefCount` | `UnityBuildPipelineDepthTests` | `static void TestLoadedBundleRefCount()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 288 |
| `TestLocalRuleAddRule` | `LLMIntelligenceDepthTests` | `static void TestLocalRuleAddRule()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 275 |
| `TestLocalRuleEmptyInput` | `LLMIntelligenceDepthTests` | `static void TestLocalRuleEmptyInput()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 268 |
| `TestLocalRuleFallback` | `LLMIntelligenceDepthTests` | `static void TestLocalRuleFallback()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 261 |
| `TestLocalRuleKnownKeyword` | `LLMIntelligenceDepthTests` | `static void TestLocalRuleKnownKeyword()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 254 |
| `TestLocalToMapFloor` | `TileMapTests` | `static void TestLocalToMapFloor()` | `YamaEngine.Tests/TileMapTests.cs` | 131 |
| `TestLodSelectsParentWhenProjectedSmall` | `MicroClusterVisibilityTests` | `static void TestLodSelectsParentWhenProjectedSmall()` | `YamaEngine.Tests/MicroClusterVisibilityTests.cs` | 66 |
| `TestLodValues` | `MassCrowdDepthTests` | `static void TestLodValues()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 47 |
| `TestLogisticCurveCenterAndTails` | `UtilityAIAndPathSmootherTests` | `static void TestLogisticCurveCenterAndTails()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 41 |
| `TestLookAtCameraDefaults` | `UnityCinemachineDepthTests` | `static void TestLookAtCameraDefaults()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 408 |
| `TestLoop` | `TimerDepthTests` | `static void TestLoop()` | `YamaEngine.Tests/TimerDepthTests.cs` | 64 |
| `TestLoopNoDrift` | `TimerDepthTests` | `static void TestLoopNoDrift()` | `YamaEngine.Tests/TimerDepthTests.cs` | 182 |
| `TestLoopStaysPlaying` | `AnimationPlayerExtraDepthTests` | `static void TestLoopStaysPlaying()` | `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs` | 237 |
| `TestLumenProbeSHReconstructsUniformRadiance` | `RenderTests` | `static void TestLumenProbeSHReconstructsUniformRadiance()` | `YamaEngine.Tests/RenderTests.cs` | 406 |
| `TestLutResolutionValues` | `UnityColorGradingDepthTests` | `static void TestLutResolutionValues()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 62 |
| `TestManagerAllocateCustom` | `MassCrowdDepthTests` | `static void TestManagerAllocateCustom()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 129 |
| `TestManagerAllocateDefaults` | `MassCrowdDepthTests` | `static void TestManagerAllocateDefaults()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 112 |
| `TestManagerAssetLoadedEvent` | `DataAssetDepthTests` | `static void TestManagerAssetLoadedEvent()` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 347 |
| `TestManagerBatchAllocate` | `MassCrowdDepthTests` | `static void TestManagerBatchAllocate()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 138 |
| `TestManagerCache` | `CelEQSDepthTests` | `static void TestManagerCache()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 552 |
| `TestManagerCacheExpired` | `CelEQSDepthTests` | `static void TestManagerCacheExpired()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 571 |
| `TestManagerClear` | `MassCrowdDepthTests` | `static void TestManagerClear()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 226 |
| `TestManagerClearCache` | `CelEQSDepthTests` | `static void TestManagerClearCache()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 591 |
| `TestManagerExecuteByName` | `CelEQSDepthTests` | `static void TestManagerExecuteByName()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 540 |
| `TestManagerForEachChunk` | `MassCrowdDepthTests` | `static void TestManagerForEachChunk()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 204 |
| `TestManagerFree` | `MassCrowdDepthTests` | `static void TestManagerFree()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 146 |
| `TestManagerGetAgentIdByLocation` | `MassCrowdDepthTests` | `static void TestManagerGetAgentIdByLocation()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 214 |
| `TestManagerGetAsset` | `DataAssetDepthTests` | `static void TestManagerGetAsset()` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 323 |
| `TestManagerGetInvalidAgent` | `MassCrowdDepthTests` | `static void TestManagerGetInvalidAgent()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 164 |
| `TestManagerHasAgent` | `MassCrowdDepthTests` | `static void TestManagerHasAgent()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 156 |
| `TestManagerInitialState` | `UnitySceneManagerDepthTests` | `static void TestManagerInitialState()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 67 |
| `TestManagerPatrolLoop` | `MassCrowdDepthTests` | `static void TestManagerPatrolLoop()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 193 |
| `TestManagerRefCounts` | `DataAssetDepthTests` | `static void TestManagerRefCounts()` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 287 |
| `TestManagerRegisterQuery` | `CelEQSDepthTests` | `static void TestManagerRegisterQuery()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 529 |
| `TestManagerReserve` | `MassCrowdDepthTests` | `static void TestManagerReserve()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 171 |
| `TestManagerSetPath` | `MassCrowdDepthTests` | `static void TestManagerSetPath()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 180 |
| `TestManagerUnregisteredQuery` | `CelEQSDepthTests` | `static void TestManagerUnregisteredQuery()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 606 |
| `TestManifestComputed` | `UnityBuildPipelineDepthTests` | `static void TestManifestComputed()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 146 |
| `TestManifestDefaults` | `UnityBuildPipelineDepthTests` | `static void TestManifestDefaults()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 135 |
| `TestManifestDependencyChain` | `UnityBuildPipelineDepthTests` | `static void TestManifestDependencyChain()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 222 |
| `TestManifestDependencyChainUnknown` | `UnityBuildPipelineDepthTests` | `static void TestManifestDependencyChainUnknown()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 237 |
| `TestManifestJsonRoundTrip` | `UnityBuildPipelineDepthTests` | `static void TestManifestJsonRoundTrip()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 166 |
| `TestManifestSaveLoad` | `UnityBuildPipelineDepthTests` | `static void TestManifestSaveLoad()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 197 |
| `TestManifoldCircleBox` | `CelPhysics2DDepthTests` | `static void TestManifoldCircleBox()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 154 |
| `TestManualDirty` | `ShaderMaterialTests` | `static void TestManualDirty()` | `YamaEngine.Tests/ShaderMaterialTests.cs` | 191 |
| `TestMapToLocal` | `TileMapTests` | `static void TestMapToLocal()` | `YamaEngine.Tests/TileMapTests.cs` | 120 |
| `TestMapToWorldWithTranslation` | `TileMapTests` | `static void TestMapToWorldWithTranslation()` | `YamaEngine.Tests/TileMapTests.cs` | 156 |
| `TestMaskAllNeighbors` | `TileMapAutotileTests` | `static void TestMaskAllNeighbors()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 154 |
| `TestMaskDiagonal` | `TileMapAutotileTests` | `static void TestMaskDiagonal()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 129 |
| `TestMaskFourCardinal` | `TileMapAutotileTests` | `static void TestMaskFourCardinal()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 111 |
| `TestMaskIsolated` | `TileMapAutotileTests` | `static void TestMaskIsolated()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 101 |
| `TestMaskNonTerrainNeighbor` | `TileMapAutotileTests` | `static void TestMaskNonTerrainNeighbor()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 143 |
| `TestMassIndependentFall` | `PhysicsRealismTests` | `static void TestMassIndependentFall()` | `YamaEngine.Tests/PhysicsRealismTests.cs` | 76 |
| `TestMasterBusFinalOutputVolume` | `AudioMixerDepthTests` | `static void TestMasterBusFinalOutputVolume()` | `YamaEngine.Tests/AudioMixerDepthTests.cs` | 38 |
| `TestMaterialAssetComputeTextureFlags` | `RenderTests` | `static void TestMaterialAssetComputeTextureFlags()` | `YamaEngine.Tests/RenderTests.cs` | 520 |
| `TestMaterialClone` | `CelShading2DDepthTests` | `static void TestMaterialClone()` | `YamaEngine.Tests/CelShading2DDepthTests.cs` | 36 |
| `TestMaterialClone` | `UnityPhysicsDepthTests` | `static void TestMaterialClone()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 94 |
| `TestMaterialDefaults` | `CelShading2DDepthTests` | `static void TestMaterialDefaults()` | `YamaEngine.Tests/CelShading2DDepthTests.cs` | 19 |
| `TestMaterialDefaults` | `UnityPhysicsDepthTests` | `static void TestMaterialDefaults()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 24 |
| `TestMaterialGraphCompilesToHlsl` | `ShaderCompileIntegrationTests` | `static void TestMaterialGraphCompilesToHlsl()` | `YamaEngine.Tests/ShaderCompileIntegrationTests.cs` | 29 |
| `TestMaterialGraphDetectsCyclesAndMissingMaster` | `MaterialTests` | `static void TestMaterialGraphDetectsCyclesAndMissingMaster()` | `YamaEngine.Tests/MaterialTests.cs` | 76 |
| `TestMaterialGraphEvaluatesPbrPreviewAndRoundtrips` | `MaterialTests` | `static void TestMaterialGraphEvaluatesPbrPreviewAndRoundtrips(string tempRoot)` | `YamaEngine.Tests/MaterialTests.cs` | 41 |
| `TestMaterialInitialState` | `ShaderMaterialTests` | `static void TestMaterialInitialState()` | `YamaEngine.Tests/ShaderMaterialTests.cs` | 63 |
| `TestMaterialInstanceResolvesOverridesAndFallbacks` | `RenderTests` | `static void TestMaterialInstanceResolvesOverridesAndFallbacks()` | `YamaEngine.Tests/RenderTests.cs` | 493 |
| `TestMaterialParameterizedCtor` | `UnityPhysicsDepthTests` | `static void TestMaterialParameterizedCtor()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 35 |
| `TestMaterialPresets` | `UnityPhysicsDepthTests` | `static void TestMaterialPresets()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 105 |
| `TestMathUtilsLerpInverseLerp` | `CoreTests` | `static void TestMathUtilsLerpInverseLerp()` | `YamaEngine.Tests/CoreTests.cs` | 61 |
| `TestMathUtilsSmoothStep` | `CoreTests` | `static void TestMathUtilsSmoothStep()` | `YamaEngine.Tests/CoreTests.cs` | 74 |
| `TestMatrix4x4` | `BinarySerializerDepthTests` | `static void TestMatrix4x4()` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 152 |
| `TestMaxParticlesCap` | `CelParticleSystem2DDepthTests` | `static void TestMaxParticlesCap()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 200 |
| `TestMazePathValid` | `Navigation2DTests` | `static void TestMazePathValid()` | `YamaEngine.Tests/Navigation2DTests.cs` | 203 |
| `TestMemoryCachePlan` | `CelGOAPDepthTests` | `static void TestMemoryCachePlan()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 515 |
| `TestMemoryCapacityEvictsWeakest` | `NpcTests` | `static void TestMemoryCapacityEvictsWeakest()` | `YamaEngine.Tests/NpcTests.cs` | 95 |
| `TestMemoryClearAll` | `AIControllerDepthTests` | `static void TestMemoryClearAll()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 516 |
| `TestMemoryDefaults` | `AIControllerDepthTests` | `static void TestMemoryDefaults()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 438 |
| `TestMemoryEntryDefaults` | `LLMIntelligenceDepthTests` | `static void TestMemoryEntryDefaults()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 347 |
| `TestMemoryForgetAfterTime` | `AIControllerDepthTests` | `static void TestMemoryForgetAfterTime()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 506 |
| `TestMemoryGetClosestTarget` | `AIControllerDepthTests` | `static void TestMemoryGetClosestTarget()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 487 |
| `TestMemoryGetHighestThreatTarget` | `AIControllerDepthTests` | `static void TestMemoryGetHighestThreatTarget()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 497 |
| `TestMemoryGetKnownTargets` | `AIControllerDepthTests` | `static void TestMemoryGetKnownTargets()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 479 |
| `TestMemoryGetLastKnownPosition` | `AIControllerDepthTests` | `static void TestMemoryGetLastKnownPosition()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 454 |
| `TestMemoryGetLastKnownPositionAny` | `AIControllerDepthTests` | `static void TestMemoryGetLastKnownPositionAny()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 471 |
| `TestMemoryGetLastKnownPositionUnknown` | `AIControllerDepthTests` | `static void TestMemoryGetLastKnownPositionUnknown()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 464 |
| `TestMemoryIntegratesWithComponent` | `EnhancedPerceptionDepthTests` | `static void TestMemoryIntegratesWithComponent()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 561 |
| `TestMemoryOnTargetForgotten` | `AIControllerDepthTests` | `static void TestMemoryOnTargetForgotten()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 525 |
| `TestMemoryOnThreatChanged` | `AIControllerDepthTests` | `static void TestMemoryOnThreatChanged()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 535 |
| `TestMemoryRecordSeen` | `CelGOAPDepthTests` | `static void TestMemoryRecordSeen()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 528 |
| `TestMemoryRememberDecayForgetAndSummarize` | `NpcTests` | `static void TestMemoryRememberDecayForgetAndSummarize()` | `YamaEngine.Tests/NpcTests.cs` | 81 |
| `TestMemorySystemRecord` | `EnhancedPerceptionDepthTests` | `static void TestMemorySystemRecord()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 292 |
| `TestMemoryTypeSelection` | `VulkanBackendTests` | `static void TestMemoryTypeSelection()` | `YamaEngine.Tests/VulkanBackendTests.cs` | 161 |
| `TestMemoryUpdateTarget` | `AIControllerDepthTests` | `static void TestMemoryUpdateTarget()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 446 |
| `TestMeshEditBevelEdgeChamfersTriangle` | `MeshTests` | `static void TestMeshEditBevelEdgeChamfersTriangle()` | `YamaEngine.Tests/MeshTests.cs` | 78 |
| `TestMeshEditExtrudeFaceCreatesCapAndSideWalls` | `MeshTests` | `static void TestMeshEditExtrudeFaceCreatesCapAndSideWalls()` | `YamaEngine.Tests/MeshTests.cs` | 39 |
| `TestMeshEditInsetFaceShrinksRingTowardsCentroid` | `MeshTests` | `static void TestMeshEditInsetFaceShrinksRingTowardsCentroid()` | `YamaEngine.Tests/MeshTests.cs` | 59 |
| `TestMeshEditLoopCutSplitsSharedEdge` | `MeshTests` | `static void TestMeshEditLoopCutSplitsSharedEdge()` | `YamaEngine.Tests/MeshTests.cs` | 93 |
| `TestMeshShapeRaycastMollerTrumbore` | `RaycastShapeTests` | `static void TestMeshShapeRaycastMollerTrumbore()` | `YamaEngine.Tests/RaycastShapeTests.cs` | 77 |
| `TestMessageDefaults` | `LLMIntelligenceDepthTests` | `static void TestMessageDefaults()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 79 |
| `TestMessageRoleName` | `LLMIntelligenceDepthTests` | `static void TestMessageRoleName()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 71 |
| `TestMessageTypeValues` | `AIControllerDepthTests` | `static void TestMessageTypeValues()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 68 |
| `TestMetallicWorkflow` | `StandardShaderDepthTests` | `static void TestMetallicWorkflow()` | `YamaEngine.Tests/StandardShaderDepthTests.cs` | 51 |
| `TestMieDualLobeEqualWeight` | `AtmosphericScatteringDepthTests` | `static void TestMieDualLobeEqualWeight()` | `YamaEngine.Tests/AtmosphericScatteringDepthTests.cs` | 61 |
| `TestMiePhaseForwardPeak` | `AtmosphericScatteringDepthTests` | `static void TestMiePhaseForwardPeak()` | `YamaEngine.Tests/AtmosphericScatteringDepthTests.cs` | 52 |
| `TestMigrationTriggered` | `BinarySerializerDepthTests` | `static void TestMigrationTriggered()` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 295 |
| `TestModifierContainsIgnoreY` | `AdvancedNavigationDepthTests` | `static void TestModifierContainsIgnoreY()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 161 |
| `TestModifierContainsWithY` | `AdvancedNavigationDepthTests` | `static void TestModifierContainsWithY()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 174 |
| `TestModifierDefaults` | `AdvancedNavigationDepthTests` | `static void TestModifierDefaults()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 151 |
| `TestModifierDisabledNotContains` | `AdvancedNavigationDepthTests` | `static void TestModifierDisabledNotContains()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 187 |
| `TestModifierPipelineChainsInOrder` | `InputTests` | `static void TestModifierPipelineChainsInOrder()` | `YamaEngine.Tests/InputTests.cs` | 146 |
| `TestModifierVolumeCostOverride` | `NavMeshQueryTests` | `static void TestModifierVolumeCostOverride()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 463 |
| `TestModifierVolumeDisable` | `NavMeshQueryTests` | `static void TestModifierVolumeDisable()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 448 |
| `TestModifierVolumeInactive` | `NavMeshQueryTests` | `static void TestModifierVolumeInactive()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 477 |
| `TestModuleColorUpdate` | `FlowVFXDepthTests` | `static void TestModuleColorUpdate()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 292 |
| `TestModuleCurlNoiseNonZero` | `FlowVFXDepthTests` | `static void TestModuleCurlNoiseNonZero()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 396 |
| `TestModuleDragLinear` | `FlowVFXDepthTests` | `static void TestModuleDragLinear()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 277 |
| `TestModuleGravity` | `FlowVFXDepthTests` | `static void TestModuleGravity()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 262 |
| `TestModuleOrbitDecay` | `FlowVFXDepthTests` | `static void TestModuleOrbitDecay()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 358 |
| `TestModuleSizeUpdate` | `FlowVFXDepthTests` | `static void TestModuleSizeUpdate()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 315 |
| `TestModuleVelocityLock` | `FlowVFXDepthTests` | `static void TestModuleVelocityLock()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 380 |
| `TestModuleVortexTangential` | `FlowVFXDepthTests` | `static void TestModuleVortexTangential()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 335 |
| `TestMonitorableSymmetry` | `Area2DTests` | `static void TestMonitorableSymmetry()` | `YamaEngine.Tests/Area2DTests.cs` | 150 |
| `TestMonitoringDisabled` | `Area2DTests` | `static void TestMonitoringDisabled()` | `YamaEngine.Tests/Area2DTests.cs` | 165 |
| `TestMontageLayerAddRemove` | `MontageNotifyTests` | `static void TestMontageLayerAddRemove()` | `YamaEngine.Tests/MontageNotifyTests.cs` | 123 |
| `TestMontageLayerBlendWeights` | `MontageNotifyTests` | `static void TestMontageLayerBlendWeights()` | `YamaEngine.Tests/MontageNotifyTests.cs` | 89 |
| `TestMontageNotifyTrackMultipleTracks` | `MontageNotifyTests` | `static void TestMontageNotifyTrackMultipleTracks()` | `YamaEngine.Tests/MontageNotifyTests.cs` | 68 |
| `TestMossLiveDuplexTransport` | `AiNpcIntegrationTests` | `static void TestMossLiveDuplexTransport()` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 191 |
| `TestMotionBlurDefaults` | `UnityColorGradingDepthTests` | `static void TestMotionBlurDefaults()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 290 |
| `TestMotionMatchingSelectsBestMatchByVelocity` | `AnimationTests` | `static void TestMotionMatchingSelectsBestMatchByVelocity()` | `YamaEngine.Tests/AnimationTests.cs` | 162 |
| `TestMotionPostProcessorPipelineIsStable` | `AiNpcIntegrationTests` | `static void TestMotionPostProcessorPipelineIsStable()` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 114 |
| `TestMountPrefixBoundaryNotConfused` | `FileSystemDepthTests` | `static void TestMountPrefixBoundaryNotConfused(string tempRoot)` | `YamaEngine.Tests/FileSystemDepthTests.cs` | 89 |
| `TestMountRootSliceRelativePath` | `FileSystemDepthTests` | `static void TestMountRootSliceRelativePath(string tempRoot)` | `YamaEngine.Tests/FileSystemDepthTests.cs` | 114 |
| `TestMoveAlongSurfaceReachesTarget` | `NavMeshQueryTests` | `static void TestMoveAlongSurfaceReachesTarget()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 200 |
| `TestMoveAlongSurfaceStopsAtWall` | `NavMeshQueryTests` | `static void TestMoveAlongSurfaceStopsAtWall()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 184 |
| `TestMoveToOnAbortCallback` | `CelBehaviorTreeV2DepthTests` | `static void TestMoveToOnAbortCallback()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 588 |
| `TestMoveToReachesTarget` | `CelBehaviorTreeV2DepthTests` | `static void TestMoveToReachesTarget()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 568 |
| `TestMoveToRunningWhenFar` | `CelBehaviorTreeV2DepthTests` | `static void TestMoveToRunningWhenFar()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 580 |
| `TestMovingAverageDCCapture` | `AudioDSPRealDepthTests` | `static void TestMovingAverageDCCapture()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 411 |
| `TestMovingAverageMinLength` | `AudioDSPRealDepthTests` | `static void TestMovingAverageMinLength()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 433 |
| `TestMovingAverageReset` | `AudioDSPRealDepthTests` | `static void TestMovingAverageReset()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 440 |
| `TestMovingAverageSinglePulse` | `AudioDSPRealDepthTests` | `static void TestMovingAverageSinglePulse()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 420 |
| `TestMp3GaplessTrimContract` | `AudioRealDecoderTests` | `static void TestMp3GaplessTrimContract()` | `YamaEngine.Tests/AudioRealDecoderTests.cs` | 536 |
| `TestMp3SineDecode` | `AudioRealDecoderTests` | `static void TestMp3SineDecode()` | `YamaEngine.Tests/AudioRealDecoderTests.cs` | 513 |
| `TestMultiConditionAND` | `MecanimDepthTests` | `static void TestMultiConditionAND()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 153 |
| `TestMultiUserSlot` | `SmartObjectsDepthTests` | `static void TestMultiUserSlot()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 310 |
| `TestMultipleAncestorClipping` | `CanvasItemClipTests` | `static void TestMultipleAncestorClipping()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 161 |
| `TestMultipleAreas` | `Area2DTests` | `static void TestMultipleAreas()` | `YamaEngine.Tests/Area2DTests.cs` | 192 |
| `TestMultipleAverage` | `CelEQSDepthTests` | `static void TestMultipleAverage()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 418 |
| `TestMultipleBest` | `CelEQSDepthTests` | `static void TestMultipleBest()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 404 |
| `TestMultipleLayersIndependent` | `TileMapTests` | `static void TestMultipleLayersIndependent()` | `YamaEngine.Tests/TileMapTests.cs` | 67 |
| `TestMultipleSavesOverwrite` | `ResourceSaverTests` | `static void TestMultipleSavesOverwrite()` | `YamaEngine.Tests/ResourceSaverTests.cs` | 165 |
| `TestNaniteQEMPlaneZeroError` | `RenderTests` | `static void TestNaniteQEMPlaneZeroError()` | `YamaEngine.Tests/RenderTests.cs` | 538 |
| `TestNavMeshAddTileReturnsRef` | `NavMeshQueryRealDepthTests` | `static void TestNavMeshAddTileReturnsRef()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 227 |
| `TestNavMeshAreaDefaults` | `NavMeshQueryRealDepthTests` | `static void TestNavMeshAreaDefaults()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 492 |
| `TestNavMeshConstruction` | `NavMeshQueryRealDepthTests` | `static void TestNavMeshConstruction()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 217 |
| `TestNavMeshDeserializeHugeVertexCountThrows` | `ImporterDepthTests` | `static void TestNavMeshDeserializeHugeVertexCountThrows()` | `YamaEngine.Tests/ImporterDepthTests.cs` | 313 |
| `TestNavMeshDeserializeVertexCountExceedsDataThrows` | `ImporterDepthTests` | `static void TestNavMeshDeserializeVertexCountExceedsDataThrows()` | `YamaEngine.Tests/ImporterDepthTests.cs` | 333 |
| `TestNavMeshDetailMeshSampleHeight` | `ImporterDepthTests` | `static void TestNavMeshDetailMeshSampleHeight()` | `YamaEngine.Tests/ImporterDepthTests.cs` | 355 |
| `TestNavMeshDetailMeshSlopeInterpolation` | `ImporterDepthTests` | `static void TestNavMeshDetailMeshSlopeInterpolation()` | `YamaEngine.Tests/ImporterDepthTests.cs` | 406 |
| `TestNavMeshGetPoly` | `NavMeshQueryRealDepthTests` | `static void TestNavMeshGetPoly()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 265 |
| `TestNavMeshGetTileAt` | `NavMeshQueryRealDepthTests` | `static void TestNavMeshGetTileAt()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 237 |
| `TestNavMeshGetTileByRef` | `NavMeshQueryRealDepthTests` | `static void TestNavMeshGetTileByRef()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 277 |
| `TestNavMeshLinkDefaults` | `AdvancedNavigationDepthTests` | `static void TestNavMeshLinkDefaults()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 111 |
| `TestNavMeshLinkToBaseLink` | `AdvancedNavigationDepthTests` | `static void TestNavMeshLinkToBaseLink()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 124 |
| `TestNavMeshLinkTypeValues` | `AdvancedNavigationDepthTests` | `static void TestNavMeshLinkTypeValues()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 142 |
| `TestNavMeshLinkTypes` | `NavMeshQueryTests` | `static void TestNavMeshLinkTypes()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 520 |
| `TestNavMeshObstacleContains` | `NavMeshQueryRealDepthTests` | `static void TestNavMeshObstacleContains()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 453 |
| `TestNavMeshObstacleDefaults` | `NavMeshQueryRealDepthTests` | `static void TestNavMeshObstacleDefaults()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 470 |
| `TestNavMeshObstacles` | `NavMeshQueryRealDepthTests` | `static void TestNavMeshObstacles()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 286 |
| `TestNavMeshPolyDefaults` | `NavMeshQueryRealDepthTests` | `static void TestNavMeshPolyDefaults()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 119 |
| `TestNavMeshPolyImplicitConversion` | `NavMeshQueryRealDepthTests` | `static void TestNavMeshPolyImplicitConversion()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 129 |
| `TestNavMeshRemoveTile` | `NavMeshQueryRealDepthTests` | `static void TestNavMeshRemoveTile()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 244 |
| `TestNavMeshTileAliases` | `AdvancedNavigationDepthTests` | `static void TestNavMeshTileAliases()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 84 |
| `TestNavMeshTileBuildBvhEmpty` | `AdvancedNavigationDepthTests` | `static void TestNavMeshTileBuildBvhEmpty()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 101 |
| `TestNavMeshTileDefaults` | `AdvancedNavigationDepthTests` | `static void TestNavMeshTileDefaults()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 68 |
| `TestNavMeshTilePolyCount` | `AdvancedNavigationDepthTests` | `static void TestNavMeshTilePolyCount()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 94 |
| `TestNavMeshUpdateTile` | `NavMeshQueryRealDepthTests` | `static void TestNavMeshUpdateTile()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 297 |
| `TestNavMeshWorldToTile` | `NavMeshQueryRealDepthTests` | `static void TestNavMeshWorldToTile()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 252 |
| `TestNavPathConstruction` | `NavMeshQueryRealDepthTests` | `static void TestNavPathConstruction()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 406 |
| `TestNavPathEmpty` | `NavMeshQueryRealDepthTests` | `static void TestNavPathEmpty()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 419 |
| `TestNavPathSetPoints` | `NavMeshQueryRealDepthTests` | `static void TestNavPathSetPoints()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 433 |
| `TestNavPathSinglePoint` | `NavMeshQueryRealDepthTests` | `static void TestNavPathSinglePoint()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 426 |
| `TestNavPathTypeAndStateEnums` | `NavMeshQueryRealDepthTests` | `static void TestNavPathTypeAndStateEnums()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 481 |
| `TestNavPathTypeDefaults` | `NavMeshQueryRealDepthTests` | `static void TestNavPathTypeDefaults()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 446 |
| `TestNavTileFromNavigation` | `AdvancedNavigationDepthTests` | `static void TestNavTileFromNavigation()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 408 |
| `TestNegativeDirectionClamp` | `Camera2DDragMarginTests` | `static void TestNegativeDirectionClamp()` | `YamaEngine.Tests/Camera2DDragMarginTests.cs` | 76 |
| `TestNeighborBitValues` | `TileMapAutotileTests` | `static void TestNeighborBitValues()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 34 |
| `TestNeighborFlagsCombine` | `TileMapAutotileTests` | `static void TestNeighborFlagsCombine()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 43 |
| `TestNetworkReaderReadByteArrayHugeLengthThrows` | `NetworkDepthTests` | `static void TestNetworkReaderReadByteArrayHugeLengthThrows()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 270 |
| `TestNetworkReaderReadBytesHugeCountThrows` | `NetworkDepthTests` | `static void TestNetworkReaderReadBytesHugeCountThrows()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 254 |
| `TestNetworkReaderReadBytesValidRoundTrip` | `NetworkDepthTests` | `static void TestNetworkReaderReadBytesValidRoundTrip()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 283 |
| `TestNetworkSerializationRoundTrip` | `AudioNetworkTests` | `static void TestNetworkSerializationRoundTrip()` | `YamaEngine.Tests/AudioNetworkTests.cs` | 49 |
| `TestNetworkValueSerializerMathRoundTrip` | `NetworkTests` | `static void TestNetworkValueSerializerMathRoundTrip()` | `YamaEngine.Tests/NetworkTests.cs` | 49 |
| `TestNetworkValueSerializerPrimitiveRoundTrip` | `NetworkTests` | `static void TestNetworkValueSerializerPrimitiveRoundTrip()` | `YamaEngine.Tests/NetworkTests.cs` | 36 |
| `TestNeutralIdentityStages` | `UnityColorGradingDepthTests` | `static void TestNeutralIdentityStages()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 103 |
| `TestNoAutostart` | `TimerDepthTests` | `static void TestNoAutostart()` | `YamaEngine.Tests/TimerDepthTests.cs` | 126 |
| `TestNoForeignEngineCopyrightHeadersInSources` | `RepoContractTests` | `void TestNoForeignEngineCopyrightHeadersInSources()` | `YamaEngine.Tests/RepoContractTests.cs` | 255 |
| `TestNoForeignEngineSourceUrlsInWholeSources` | `RepoContractTests` | `void TestNoForeignEngineSourceUrlsInWholeSources()` | `YamaEngine.Tests/RepoContractTests.cs` | 817 |
| `TestNoOp` | `CelBehaviorTreeV2DepthTests` | `static void TestNoOp()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 517 |
| `TestNoPath` | `Navigation2DTests` | `static void TestNoPath()` | `YamaEngine.Tests/Navigation2DTests.cs` | 107 |
| `TestNoShapeInfiniteInertia` | `RigidBody2DRotationTests` | `static void TestNoShapeInfiniteInertia()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 169 |
| `TestNoShapePassesThrough` | `KinematicBody2DTests` | `static void TestNoShapePassesThrough()` | `YamaEngine.Tests/KinematicBody2DTests.cs` | 217 |
| `TestNoShapeSkipped` | `Area2DTests` | `static void TestNoShapeSkipped()` | `YamaEngine.Tests/Area2DTests.cs` | 179 |
| `TestNoSleepWhenDisabled` | `RigidBody2DTests` | `static void TestNoSleepWhenDisabled()` | `YamaEngine.Tests/RigidBody2DTests.cs` | 122 |
| `TestNoSleepWhenSpinning` | `RigidBody2DRotationTests` | `static void TestNoSleepWhenSpinning()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 223 |
| `TestNode2DAddChildEstablishesHierarchy` | `Node2DTests` | `static void TestNode2DAddChildEstablishesHierarchy()` | `YamaEngine.Tests/Node2DTests.cs` | 15 |
| `TestNode2DGlobalTransformAccumulatesParent` | `Node2DTests` | `static void TestNode2DGlobalTransformAccumulatesParent()` | `YamaEngine.Tests/Node2DTests.cs` | 42 |
| `TestNode2DHiddenSubtreeExcludedFromRender` | `Node2DTests` | `static void TestNode2DHiddenSubtreeExcludedFromRender()` | `YamaEngine.Tests/Node2DTests.cs` | 145 |
| `TestNode2DModulateAccumulates` | `Node2DTests` | `static void TestNode2DModulateAccumulates()` | `YamaEngine.Tests/Node2DTests.cs` | 165 |
| `TestNode2DParentRotationAffectsChild` | `Node2DTests` | `static void TestNode2DParentRotationAffectsChild()` | `YamaEngine.Tests/Node2DTests.cs` | 54 |
| `TestNode2DSelfHiddenNotVisibleInTree` | `Node2DTests` | `static void TestNode2DSelfHiddenNotVisibleInTree()` | `YamaEngine.Tests/Node2DTests.cs` | 110 |
| `TestNode2DSetGlobalPositionInverts` | `Node2DTests` | `static void TestNode2DSetGlobalPositionInverts()` | `YamaEngine.Tests/Node2DTests.cs` | 67 |
| `TestNode2DSetParentReparents` | `Node2DTests` | `static void TestNode2DSetParentReparents()` | `YamaEngine.Tests/Node2DTests.cs` | 27 |
| `TestNode2DToGlobalToLocalRoundTrip` | `Node2DTests` | `static void TestNode2DToGlobalToLocalRoundTrip()` | `YamaEngine.Tests/Node2DTests.cs` | 83 |
| `TestNode2DVisibilityPropagates` | `Node2DTests` | `static void TestNode2DVisibilityPropagates()` | `YamaEngine.Tests/Node2DTests.cs` | 96 |
| `TestNode2DZIndexRenderOrder` | `Node2DTests` | `static void TestNode2DZIndexRenderOrder()` | `YamaEngine.Tests/Node2DTests.cs` | 118 |
| `TestNodeAbort` | `CelBehaviorTreeV2DepthTests` | `static void TestNodeAbort()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 129 |
| `TestNodeAddChild` | `CelBehaviorTreeV2DepthTests` | `static void TestNodeAddChild()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 106 |
| `TestNodeDefaults` | `CelBehaviorTreeV2DepthTests` | `static void TestNodeDefaults()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 96 |
| `TestNodeHandleTableLifecycle` | `ScriptAbiTests` | `static void TestNodeHandleTableLifecycle()` | `YamaEngine.Tests/ScriptAbiTests.cs` | 32 |
| `TestNodePreviewFactories` | `ShaderGraphDepthTests` | `static void TestNodePreviewFactories()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 500 |
| `TestNodeReset` | `CelBehaviorTreeV2DepthTests` | `static void TestNodeReset()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 116 |
| `TestNoiseGateClosesOnSilence` | `AudioDSPRealDepthTests` | `static void TestNoiseGateClosesOnSilence()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 733 |
| `TestNoiseGateDefaults` | `AudioDSPRealDepthTests` | `static void TestNoiseGateDefaults()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 709 |
| `TestNoiseGateRangeClamp` | `AudioDSPRealDepthTests` | `static void TestNoiseGateRangeClamp()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 726 |
| `TestNoiseGateReleaseClamp` | `AudioDSPRealDepthTests` | `static void TestNoiseGateReleaseClamp()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 719 |
| `TestNoiseRandom` | `CelEQSDepthTests` | `static void TestNoiseRandom()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 365 |
| `TestNonLoopAccumTimeout` | `CelParticleSystem2DDepthTests` | `static void TestNonLoopAccumTimeout()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 334 |
| `TestNonLoopEmitterTimeout` | `CelParticleSystem2DDepthTests` | `static void TestNonLoopEmitterTimeout()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 258 |
| `TestNormalizePathClampsTraversal` | `FileSystemDepthTests` | `static void TestNormalizePathClampsTraversal()` | `YamaEngine.Tests/FileSystemDepthTests.cs` | 15 |
| `TestNotClippedWhenInside` | `CanvasItemClipTests` | `static void TestNotClippedWhenInside()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 133 |
| `TestNotifyLogCapturesEvents` | `MontageNotifyTests` | `static void TestNotifyLogCapturesEvents()` | `YamaEngine.Tests/MontageNotifyTests.cs` | 143 |
| `TestNpcBrainHeuristicWithPerceptionFleesThreat` | `NpcBrainTests` | `static void TestNpcBrainHeuristicWithPerceptionFleesThreat()` | `YamaEngine.Tests/NpcBrainTests.cs` | 592 |
| `TestNpcBrainHeuristicWithPerceptionSocializesWhenSafe` | `NpcBrainTests` | `static void TestNpcBrainHeuristicWithPerceptionSocializesWhenSafe()` | `YamaEngine.Tests/NpcBrainTests.cs` | 610 |
| `TestNpcCharacterTickDecaysMentality` | `NpcTests` | `static void TestNpcCharacterTickDecaysMentality()` | `YamaEngine.Tests/NpcTests.cs` | 142 |
| `TestNpcDecisionSystemTick` | `NpcBrainTests` | `static void TestNpcDecisionSystemTick()` | `YamaEngine.Tests/NpcBrainTests.cs` | 507 |
| `TestNpcDialogueLLMRoundtrip` | `NpcTests` | `static void TestNpcDialogueLLMRoundtrip()` | `YamaEngine.Tests/NpcTests.cs` | 191 |
| `TestNpcDialogueSystemPromptInjectsMentality` | `NpcTests` | `static void TestNpcDialogueSystemPromptInjectsMentality()` | `YamaEngine.Tests/NpcTests.cs` | 169 |
| `TestNpcFearFeedsCrowdArousalBridge` | `NpcPerceptionRenderLodTests` | `static void TestNpcFearFeedsCrowdArousalBridge()` | `YamaEngine.Tests/NpcPerceptionRenderLodTests.cs` | 79 |
| `TestNpcInteractUpdatesRelationships` | `NpcTests` | `static void TestNpcInteractUpdatesRelationships()` | `YamaEngine.Tests/NpcTests.cs` | 156 |
| `TestNpcNeedsEvolveOverTimeAndTriggerGoals` | `NpcBrainTests` | `static void TestNpcNeedsEvolveOverTimeAndTriggerGoals()` | `YamaEngine.Tests/NpcBrainTests.cs` | 632 |
| `TestNpcNeedsFeedIntentPromptContext` | `NpcBrainTests` | `static void TestNpcNeedsFeedIntentPromptContext()` | `YamaEngine.Tests/NpcBrainTests.cs` | 680 |
| `TestNpcNeedsMostUrgentRespectsPersonalityWeights` | `NpcBrainTests` | `static void TestNpcNeedsMostUrgentRespectsPersonalityWeights()` | `YamaEngine.Tests/NpcBrainTests.cs` | 694 |
| `TestNpcNeedsSatisfactionReducesUrgency` | `NpcBrainTests` | `static void TestNpcNeedsSatisfactionReducesUrgency()` | `YamaEngine.Tests/NpcBrainTests.cs` | 657 |
| `TestNpcNeedsSatisfyClampsToZeroOnOverSatisfaction` | `NpcBrainTests` | `static void TestNpcNeedsSatisfyClampsToZeroOnOverSatisfaction()` | `YamaEngine.Tests/NpcBrainTests.cs` | 715 |
| `TestNpcNeedsSleepRestoresEnergy` | `NpcBrainTests` | `static void TestNpcNeedsSleepRestoresEnergy()` | `YamaEngine.Tests/NpcBrainTests.cs` | 730 |
| `TestNpcPerceptionDescribeFormsReadableContext` | `NpcBrainTests` | `static void TestNpcPerceptionDescribeFormsReadableContext()` | `YamaEngine.Tests/NpcBrainTests.cs` | 576 |
| `TestNpcPerceptionDetectsThreatAndTriggersFear` | `NpcBrainTests` | `static void TestNpcPerceptionDetectsThreatAndTriggersFear()` | `YamaEngine.Tests/NpcBrainTests.cs` | 553 |
| `TestNpcPerceptionScanDetectsNearbyAndFiltersRange` | `NpcBrainTests` | `static void TestNpcPerceptionScanDetectsNearbyAndFiltersRange()` | `YamaEngine.Tests/NpcBrainTests.cs` | 537 |
| `TestNpcToNpcConversationFallsBackOnLLMFailure` | `NpcBrainTests` | `static void TestNpcToNpcConversationFallsBackOnLLMFailure()` | `YamaEngine.Tests/NpcBrainTests.cs` | 392 |
| `TestNpcToNpcConversationGeneratesLinesAndUpdatesMemory` | `NpcBrainTests` | `static void TestNpcToNpcConversationGeneratesLinesAndUpdatesMemory()` | `YamaEngine.Tests/NpcBrainTests.cs` | 370 |
| `TestNpcToNpcConversationPositiveSentimentRaisesRelationship` | `NpcBrainTests` | `static void TestNpcToNpcConversationPositiveSentimentRaisesRelationship()` | `YamaEngine.Tests/NpcBrainTests.cs` | 409 |
| `TestNpcWorldTicksAndFinds` | `NpcTests` | `static void TestNpcWorldTicksAndFinds()` | `YamaEngine.Tests/NpcTests.cs` | 223 |
| `TestNullParameterThrows` | `ShaderMaterialTests` | `static void TestNullParameterThrows()` | `YamaEngine.Tests/ShaderMaterialTests.cs` | 201 |
| `TestNullRenderDeviceExecutesCompiledRenderGraph` | `RenderTests` | `static void TestNullRenderDeviceExecutesCompiledRenderGraph()` | `YamaEngine.Tests/RenderTests.cs` | 143 |
| `TestNullRenderDeviceReturnsFrameStats` | `RenderTests` | `static void TestNullRenderDeviceReturnsFrameStats(string tempRoot)` | `YamaEngine.Tests/RenderTests.cs` | 62 |
| `TestObjectMoveUpdatesRelevance` | `ReplicationGraphTests` | `static void TestObjectMoveUpdatesRelevance()` | `YamaEngine.Tests/ReplicationGraphTests.cs` | 99 |
| `TestObstacleLeftNormal` | `ORCAAvoidanceTests` | `static void TestObstacleLeftNormal()` | `YamaEngine.Tests/ORCAAvoidanceTests.cs` | 34 |
| `TestObstacleORCAPlaneGenerated` | `ORCAAvoidanceTests` | `static void TestObstacleORCAPlaneGenerated()` | `YamaEngine.Tests/ORCAAvoidanceTests.cs` | 186 |
| `TestOctahedralEncodingProducesValidRange` | `DeferredAdvancedPipelineTests` | `static void TestOctahedralEncodingProducesValidRange()` | `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs` | 227 |
| `TestOctahedralEncodingRoundTrip` | `DeferredAdvancedPipelineTests` | `static void TestOctahedralEncodingRoundTrip()` | `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs` | 205 |
| `TestOctahedralParameterizationRoundTripsUnitVectors` | `RenderTests` | `static void TestOctahedralParameterizationRoundTripsUnitVectors()` | `YamaEngine.Tests/RenderTests.cs` | 395 |
| `TestOffMeshConnectionData` | `NavMeshQueryTests` | `static void TestOffMeshConnectionData()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 502 |
| `TestOnLostEvent` | `EnhancedPerceptionDepthTests` | `static void TestOnLostEvent()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 467 |
| `TestOneAncestorClipsEnough` | `CanvasItemClipTests` | `static void TestOneAncestorClipsEnough()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 180 |
| `TestOnePoleDefault` | `AudioDSPRealDepthTests` | `static void TestOnePoleDefault()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 275 |
| `TestOnePoleHighPassDC` | `AudioDSPRealDepthTests` | `static void TestOnePoleHighPassDC()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 284 |
| `TestOnePoleReset` | `AudioDSPRealDepthTests` | `static void TestOnePoleReset()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 292 |
| `TestOneShot` | `TimerDepthTests` | `static void TestOneShot()` | `YamaEngine.Tests/TimerDepthTests.cs` | 45 |
| `TestOneShotAllDie` | `CPUParticles2DTests` | `static void TestOneShotAllDie()` | `YamaEngine.Tests/CPUParticles2DTests.cs` | 185 |
| `TestOneShotBurst` | `CPUParticles2DTests` | `static void TestOneShotBurst()` | `YamaEngine.Tests/CPUParticles2DTests.cs` | 168 |
| `TestOneShotHalfExplosiveness` | `CPUParticles2DTests` | `static void TestOneShotHalfExplosiveness()` | `YamaEngine.Tests/CPUParticles2DTests.cs` | 201 |
| `TestOpenALBackendNoThrowWhenNativeMissing` | `AudioBackendTests` | `static void TestOpenALBackendNoThrowWhenNativeMissing()` | `YamaEngine.Tests/AudioBackendTests.cs` | 87 |
| `TestOperatorEval` | `UnityColorGradingDepthTests` | `static void TestOperatorEval()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 223 |
| `TestOperatorNames` | `UnityColorGradingDepthTests` | `static void TestOperatorNames()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 215 |
| `TestOrthographicFrustumTriState` | `FrustumCullingTests` | `static void TestOrthographicFrustumTriState()` | `YamaEngine.Tests/FrustumCullingTests.cs` | 63 |
| `TestOutOfBoundsPath` | `Navigation2DTests` | `static void TestOutOfBoundsPath()` | `YamaEngine.Tests/Navigation2DTests.cs` | 128 |
| `TestPackageAddBundle` | `UnityAssetBundleDepthTests` | `static void TestPackageAddBundle()` | `YamaEngine.Tests/UnityAssetBundleDepthTests.cs` | 190 |
| `TestPackageDisablesCrashReporting` | `PackageCrashReportingTests` | `static void TestPackageDisablesCrashReporting()` | `YamaEngine.Tests/PackageCrashReportingTests.cs` | 91 |
| `TestPackageGeneratesCrashReporterConfig` | `PackageCrashReportingTests` | `static void TestPackageGeneratesCrashReporterConfig()` | `YamaEngine.Tests/PackageCrashReportingTests.cs` | 57 |
| `TestPackageResolveAll` | `UnityAssetBundleDepthTests` | `static void TestPackageResolveAll()` | `YamaEngine.Tests/UnityAssetBundleDepthTests.cs` | 243 |
| `TestPackageResolveByBundleName` | `UnityAssetBundleDepthTests` | `static void TestPackageResolveByBundleName()` | `YamaEngine.Tests/UnityAssetBundleDepthTests.cs` | 206 |
| `TestPackageResolveGlobal` | `UnityAssetBundleDepthTests` | `static void TestPackageResolveGlobal()` | `YamaEngine.Tests/UnityAssetBundleDepthTests.cs` | 227 |
| `TestPackedSceneInstantiateIndependent` | `CounterComponent` | `static void TestPackedSceneInstantiateIndependent()` | `YamaEngine.Tests/SceneObjectTests.cs` | 416 |
| `TestPackedSceneInstantiateMultiple` | `CounterComponent` | `static void TestPackedSceneInstantiateMultiple()` | `YamaEngine.Tests/SceneObjectTests.cs` | 439 |
| `TestPanelBuildPreview` | `AnimGraphEditorTests` | `static void TestPanelBuildPreview()` | `YamaEngine.Tests/AnimGraphEditorTests.cs` | 36 |
| `TestPanelOpenNewAsset` | `AnimGraphEditorTests` | `static void TestPanelOpenNewAsset()` | `YamaEngine.Tests/AnimGraphEditorTests.cs` | 23 |
| `TestPanelParametersDriveState` | `AnimGraphEditorTests` | `static void TestPanelParametersDriveState()` | `YamaEngine.Tests/AnimGraphEditorTests.cs` | 56 |
| `TestPanelRegisteredInMainWindow` | `AnimGraphEditorTests` | `static void TestPanelRegisteredInMainWindow()` | `YamaEngine.Tests/AnimGraphEditorTests.cs` | 122 |
| `TestPanelSetTrigger` | `AnimGraphEditorTests` | `static void TestPanelSetTrigger()` | `YamaEngine.Tests/AnimGraphEditorTests.cs` | 77 |
| `TestPanelTickPreviewAdvancesState` | `AnimGraphEditorTests` | `static void TestPanelTickPreviewAdvancesState()` | `YamaEngine.Tests/AnimGraphEditorTests.cs` | 102 |
| `TestParallaxIgnoreCameraZoomFlag` | `Parallax2DTests` | `static void TestParallaxIgnoreCameraZoomFlag()` | `YamaEngine.Tests/Parallax2DTests.cs` | 170 |
| `TestParallaxLayerAddRemove` | `Parallax2DTests` | `static void TestParallaxLayerAddRemove()` | `YamaEngine.Tests/Parallax2DTests.cs` | 126 |
| `TestParallaxLayerHalfSpeed` | `Parallax2DTests` | `static void TestParallaxLayerHalfSpeed()` | `YamaEngine.Tests/Parallax2DTests.cs` | 53 |
| `TestParallaxLayerMotionMirroringWraps` | `Parallax2DTests` | `static void TestParallaxLayerMotionMirroringWraps()` | `YamaEngine.Tests/Parallax2DTests.cs` | 78 |
| `TestParallaxLayerMotionScaleOneFollowsWorld` | `Parallax2DTests` | `static void TestParallaxLayerMotionScaleOneFollowsWorld()` | `YamaEngine.Tests/Parallax2DTests.cs` | 37 |
| `TestParallaxLayerMotionScaleZeroStaysFixed` | `Parallax2DTests` | `static void TestParallaxLayerMotionScaleZeroStaysFixed()` | `YamaEngine.Tests/Parallax2DTests.cs` | 16 |
| `TestParallaxMultipleLayersDifferentScales` | `Parallax2DTests` | `static void TestParallaxMultipleLayersDifferentScales()` | `YamaEngine.Tests/Parallax2DTests.cs` | 152 |
| `TestParallaxNullCameraSafe` | `Parallax2DTests` | `static void TestParallaxNullCameraSafe()` | `YamaEngine.Tests/Parallax2DTests.cs` | 114 |
| `TestParallaxPredictScreenOffset` | `Parallax2DTests` | `static void TestParallaxPredictScreenOffset()` | `YamaEngine.Tests/Parallax2DTests.cs` | 141 |
| `TestParallaxScrollBaseOffsetAdds` | `Parallax2DTests` | `static void TestParallaxScrollBaseOffsetAdds()` | `YamaEngine.Tests/Parallax2DTests.cs` | 96 |
| `TestParallaxScrollOffsetEqualsNegativeCamera` | `Parallax2DTests` | `static void TestParallaxScrollOffsetEqualsNegativeCamera()` | `YamaEngine.Tests/Parallax2DTests.cs` | 67 |
| `TestParallelForBatchSizeOneEachIndexSeparate` | `JobsTests` | `static void TestParallelForBatchSizeOneEachIndexSeparate()` | `YamaEngine.Tests/JobsTests.cs` | 142 |
| `TestParallelForCoversAllIndicesWithRemainder` | `JobsTests` | `static void TestParallelForCoversAllIndicesWithRemainder()` | `YamaEngine.Tests/JobsTests.cs` | 16 |
| `TestParallelRunningChild` | `CelBehaviorTreeV2DepthTests` | `static void TestParallelRunningChild()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 272 |
| `TestParallelSMConcurrent` | `CelFSMDepthTests` | `static void TestParallelSMConcurrent()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 285 |
| `TestParallelSMRemoveMachine` | `CelFSMDepthTests` | `static void TestParallelSMRemoveMachine()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 312 |
| `TestParallelSuccessAll` | `CelBehaviorTreeV2DepthTests` | `static void TestParallelSuccessAll()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 245 |
| `TestParallelSuccessAllOneFails` | `CelBehaviorTreeV2DepthTests` | `static void TestParallelSuccessAllOneFails()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 254 |
| `TestParallelSuccessAny` | `CelBehaviorTreeV2DepthTests` | `static void TestParallelSuccessAny()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 263 |
| `TestParameterFactories` | `MecanimDepthTests` | `static void TestParameterFactories()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 42 |
| `TestParentChildRect` | `UILayoutDepthTests` | `static void TestParentChildRect()` | `YamaEngine.Tests/UILayoutDepthTests.cs` | 87 |
| `TestParentConstraintMaintainsOffset` | `ControlRigEvaluationTests` | `static void TestParentConstraintMaintainsOffset()` | `YamaEngine.Tests/ControlRigEvaluationTests.cs` | 50 |
| `TestParseBuild` | `UnityPackageVersionDepthTests` | `static void TestParseBuild()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 61 |
| `TestParseDefaultValueVariants` | `VisualBlueprintRuntimeTests` | `static void TestParseDefaultValueVariants()` | `YamaEngine.Tests/VisualBlueprintRuntimeTests.cs` | 297 |
| `TestParseEmpty` | `UnityPackageVersionDepthTests` | `static void TestParseEmpty()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 30 |
| `TestParseFull` | `UnityPackageVersionDepthTests` | `static void TestParseFull()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 70 |
| `TestParseIntentInvalidReturnsNull` | `NpcBrainTests` | `static void TestParseIntentInvalidReturnsNull()` | `YamaEngine.Tests/NpcBrainTests.cs` | 63 |
| `TestParseIntentMarkdownCodeBlock` | `NpcBrainTests` | `static void TestParseIntentMarkdownCodeBlock()` | `YamaEngine.Tests/NpcBrainTests.cs` | 56 |
| `TestParseIntentPlainJson` | `NpcBrainTests` | `static void TestParseIntentPlainJson()` | `YamaEngine.Tests/NpcBrainTests.cs` | 43 |
| `TestParsePartial` | `UnityPackageVersionDepthTests` | `static void TestParsePartial()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 81 |
| `TestParsePrerelease` | `UnityPackageVersionDepthTests` | `static void TestParsePrerelease()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 51 |
| `TestParseSimple` | `UnityPackageVersionDepthTests` | `static void TestParseSimple()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 19 |
| `TestParseSpecEmpty` | `LLMIntelligenceDepthTests` | `static void TestParseSpecEmpty()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 312 |
| `TestParseSpecInvalid` | `LLMIntelligenceDepthTests` | `static void TestParseSpecInvalid()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 306 |
| `TestParseSpecValid` | `LLMIntelligenceDepthTests` | `static void TestParseSpecValid()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 294 |
| `TestParseVPrefix` | `UnityPackageVersionDepthTests` | `static void TestParseVPrefix()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 42 |
| `TestParticleDefaults` | `CelParticleSystem2DDepthTests` | `static void TestParticleDefaults()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 34 |
| `TestPathAroundWall` | `Navigation2DTests` | `static void TestPathAroundWall()` | `YamaEngine.Tests/Navigation2DTests.cs` | 91 |
| `TestPathCameraMovesAlong` | `UnityCinemachineDepthTests` | `static void TestPathCameraMovesAlong()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 436 |
| `TestPathCameraRequiresTwoPoints` | `UnityCinemachineDepthTests` | `static void TestPathCameraRequiresTwoPoints()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 426 |
| `TestPathCost` | `CelEQSDepthTests` | `static void TestPathCost()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 335 |
| `TestPathFindSharpCorners` | `UtilityAIAndPathSmootherTests` | `static void TestPathFindSharpCorners()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 244 |
| `TestPathLength` | `Navigation2DTests` | `static void TestPathLength()` | `YamaEngine.Tests/Navigation2DTests.cs` | 159 |
| `TestPathOptimizationCornersAndTortuosity` | `AITests` | `static void TestPathOptimizationCornersAndTortuosity()` | `YamaEngine.Tests/AITests.cs` | 169 |
| `TestPathReverse` | `UtilityAIAndPathSmootherTests` | `static void TestPathReverse()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 234 |
| `TestPathSmootherBezierSmooth` | `AdvancedNavigationDepthTests` | `static void TestPathSmootherBezierSmooth()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 341 |
| `TestPathSmootherStringPullEmpty` | `AdvancedNavigationDepthTests` | `static void TestPathSmootherStringPullEmpty()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 324 |
| `TestPathSmootherStringPullSingle` | `AdvancedNavigationDepthTests` | `static void TestPathSmootherStringPullSingle()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 331 |
| `TestPathSmootherStringPullStraight` | `AdvancedNavigationDepthTests` | `static void TestPathSmootherStringPullStraight()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 290 |
| `TestPathSmootherStringPullWithCorner` | `AdvancedNavigationDepthTests` | `static void TestPathSmootherStringPullWithCorner()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 304 |
| `TestPathTortuosity` | `UtilityAIAndPathSmootherTests` | `static void TestPathTortuosity()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 222 |
| `TestPathfinderAvoidsRestricted` | `CelZoneGraphDepthTests` | `static void TestPathfinderAvoidsRestricted()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 350 |
| `TestPathfinderHeuristic` | `CelZoneGraphDepthTests` | `static void TestPathfinderHeuristic()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 402 |
| `TestPathfinderLaneCost` | `CelZoneGraphDepthTests` | `static void TestPathfinderLaneCost()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 367 |
| `TestPathfinderSameLane` | `CelZoneGraphDepthTests` | `static void TestPathfinderSameLane()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 322 |
| `TestPathfinderTwoLaneChain` | `CelZoneGraphDepthTests` | `static void TestPathfinderTwoLaneChain()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 333 |
| `TestPatrolActionDefaults` | `AIControllerDepthTests` | `static void TestPatrolActionDefaults()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 265 |
| `TestPatrolBehaviorNoLoop` | `MassCrowdDepthTests` | `static void TestPatrolBehaviorNoLoop()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 335 |
| `TestPatrolBehaviorWithLoop` | `MassCrowdDepthTests` | `static void TestPatrolBehaviorWithLoop()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 355 |
| `TestPatrolSentryInteractionExists` | `SmartObjectsDepthTests` | `static void TestPatrolSentryInteractionExists()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 734 |
| `TestPbrMaterialSaveLoadAndMeta` | `MaterialTests` | `static void TestPbrMaterialSaveLoadAndMeta(string tempRoot)` | `YamaEngine.Tests/MaterialTests.cs` | 14 |
| `TestPerceptionDrivenLodDropsCalmToBillboardFarAway` | `NpcPerceptionRenderLodTests` | `static void TestPerceptionDrivenLodDropsCalmToBillboardFarAway()` | `YamaEngine.Tests/NpcPerceptionRenderLodTests.cs` | 56 |
| `TestPerceptionDrivenLodKeepsArousedNpcsInDetail` | `NpcPerceptionRenderLodTests` | `static void TestPerceptionDrivenLodKeepsArousedNpcsInDetail()` | `YamaEngine.Tests/NpcPerceptionRenderLodTests.cs` | 28 |
| `TestPerceptionEventValues` | `EnhancedPerceptionDepthTests` | `static void TestPerceptionEventValues()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 40 |
| `TestPerceptionForgetRemovesTarget` | `PerceptionTests` | `static void TestPerceptionForgetRemovesTarget()` | `YamaEngine.Tests/PerceptionTests.cs` | 50 |
| `TestPerceptionRegistersDefaultSenses` | `PerceptionTests` | `static void TestPerceptionRegistersDefaultSenses()` | `YamaEngine.Tests/PerceptionTests.cs` | 15 |
| `TestPerceptionStimulusTriggersOnTargetAdded` | `PerceptionTests` | `static void TestPerceptionStimulusTriggersOnTargetAdded()` | `YamaEngine.Tests/PerceptionTests.cs` | 27 |
| `TestPerceptionUpdateAdvancesTime` | `PerceptionTests` | `static void TestPerceptionUpdateAdvancesTime()` | `YamaEngine.Tests/PerceptionTests.cs` | 67 |
| `TestPersonaDefaults` | `LLMIntelligenceDepthTests` | `static void TestPersonaDefaults()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 338 |
| `TestPersonalityClampsAndDescribes` | `NpcTests` | `static void TestPersonalityClampsAndDescribes()` | `YamaEngine.Tests/NpcTests.cs` | 46 |
| `TestPhysicsEngineCreatesConstraints` | `PhysicsConstraintTests` | `static void TestPhysicsEngineCreatesConstraints()` | `YamaEngine.Tests/PhysicsConstraintTests.cs` | 22 |
| `TestPhysicsEngineSpringMaintainsFiniteState` | `PhysicsConstraintTests` | `static void TestPhysicsEngineSpringMaintainsFiniteState()` | `YamaEngine.Tests/PhysicsConstraintTests.cs` | 49 |
| `TestPhysicsEngineStepWithConstraints` | `PhysicsConstraintTests` | `static void TestPhysicsEngineStepWithConstraints()` | `YamaEngine.Tests/PhysicsConstraintTests.cs` | 35 |
| `TestPhysicsLayerEnumValues` | `UnityPhysicsDepthTests` | `static void TestPhysicsLayerEnumValues()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 217 |
| `TestPickAutoTileNoWrite` | `TileMapAutotileTests` | `static void TestPickAutoTileNoWrite()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 227 |
| `TestPickAutoTileQuery` | `TileMapDepthTests` | `static void TestPickAutoTileQuery()` | `YamaEngine.Tests/TileMapDepthTests.cs` | 375 |
| `TestPickFallsBackToLessSpecific` | `TileMapAutotileTests` | `static void TestPickFallsBackToLessSpecific()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 91 |
| `TestPickMostSpecific` | `TileMapAutotileTests` | `static void TestPickMostSpecific()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 79 |
| `TestPickNoCandidates` | `TileMapAutotileTests` | `static void TestPickNoCandidates()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 53 |
| `TestPickRequiresTemplateSubset` | `TileMapAutotileTests` | `static void TestPickRequiresTemplateSubset()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 69 |
| `TestPickWildcard` | `TileMapAutotileTests` | `static void TestPickWildcard()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 60 |
| `TestPipelineCacheHitRate` | `VulkanBackendTests` | `static void TestPipelineCacheHitRate()` | `YamaEngine.Tests/VulkanBackendTests.cs` | 255 |
| `TestPipelineEventQueue` | `ShurikenParticleDepthTests` | `static void TestPipelineEventQueue()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 518 |
| `TestPipelineFullUpdate` | `ShurikenParticleDepthTests` | `static void TestPipelineFullUpdate()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 559 |
| `TestPipelineGetOrAdd` | `ShurikenParticleDepthTests` | `static void TestPipelineGetOrAdd()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 507 |
| `TestPipelineModuleOrdering` | `ShurikenParticleDepthTests` | `static void TestPipelineModuleOrdering()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 488 |
| `TestPipelineStateHash` | `VulkanBackendTests` | `static void TestPipelineStateHash()` | `YamaEngine.Tests/VulkanBackendTests.cs` | 243 |
| `TestPlaneFeasible` | `ORCAAvoidanceTests` | `static void TestPlaneFeasible()` | `YamaEngine.Tests/ORCAAvoidanceTests.cs` | 22 |
| `TestPlannerDefaults` | `CelGOAPDepthTests` | `static void TestPlannerDefaults()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 243 |
| `TestPlannerMultiStepPlan` | `CelGOAPDepthTests` | `static void TestPlannerMultiStepPlan()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 285 |
| `TestPlannerNoPlanWhenImpossible` | `CelGOAPDepthTests` | `static void TestPlannerNoPlanWhenImpossible()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 311 |
| `TestPlannerPickGoalHighestPriority` | `CelGOAPDepthTests` | `static void TestPlannerPickGoalHighestPriority()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 342 |
| `TestPlannerPickGoalSkipsInvalid` | `CelGOAPDepthTests` | `static void TestPlannerPickGoalSkipsInvalid()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 356 |
| `TestPlannerPrefersLowCost` | `CelGOAPDepthTests` | `static void TestPlannerPrefersLowCost()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 321 |
| `TestPlannerRegisterRemoveActions` | `CelGOAPDepthTests` | `static void TestPlannerRegisterRemoveActions()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 252 |
| `TestPlannerSimplePlan` | `CelGOAPDepthTests` | `static void TestPlannerSimplePlan()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 261 |
| `TestPlannerStats` | `CelGOAPDepthTests` | `static void TestPlannerStats()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 371 |
| `TestPlayAdvances` | `AnimationPlayerExtraDepthTests` | `static void TestPlayAdvances()` | `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs` | 102 |
| `TestPlayAnimationLoop` | `CelStateTreeDepthTests` | `static void TestPlayAnimationLoop()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 238 |
| `TestPlayAnimationNoWait` | `CelBehaviorTreeV2DepthTests` | `static void TestPlayAnimationNoWait()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 600 |
| `TestPlayAnimationNonLoop` | `CelStateTreeDepthTests` | `static void TestPlayAnimationNonLoop()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 227 |
| `TestPlayAnimationWaitComplete` | `CelBehaviorTreeV2DepthTests` | `static void TestPlayAnimationWaitComplete()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 610 |
| `TestPlayRestarts` | `AnimationPlayerExtraDepthTests` | `static void TestPlayRestarts()` | `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs` | 130 |
| `TestPlayStarts` | `AnimationPlayerExtraDepthTests` | `static void TestPlayStarts()` | `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs` | 89 |
| `TestPlayUnknownThrows` | `AnimationPlayerExtraDepthTests` | `static void TestPlayUnknownThrows()` | `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs` | 80 |
| `TestPlayerControllerPossessesPawnAndDrivesMovement` | `GameplayTests` | `static void TestPlayerControllerPossessesPawnAndDrivesMovement()` | `YamaEngine.Tests/GameplayTests.cs` | 45 |
| `TestPlayerFrameAdvance` | `CelShading2DDepthTests` | `static void TestPlayerFrameAdvance()` | `YamaEngine.Tests/CelShading2DDepthTests.cs` | 107 |
| `TestPlayerLoop` | `CelShading2DDepthTests` | `static void TestPlayerLoop()` | `YamaEngine.Tests/CelShading2DDepthTests.cs` | 136 |
| `TestPlayerNoClipSafe` | `CelShading2DDepthTests` | `static void TestPlayerNoClipSafe()` | `YamaEngine.Tests/CelShading2DDepthTests.cs` | 243 |
| `TestPlayerNoLoopEnd` | `CelShading2DDepthTests` | `static void TestPlayerNoLoopEnd()` | `YamaEngine.Tests/CelShading2DDepthTests.cs` | 156 |
| `TestPlayerNormalizedTime` | `CelShading2DDepthTests` | `static void TestPlayerNormalizedTime()` | `YamaEngine.Tests/CelShading2DDepthTests.cs` | 252 |
| `TestPlayerPauseFreezesTime` | `CelShading2DDepthTests` | `static void TestPlayerPauseFreezesTime()` | `YamaEngine.Tests/CelShading2DDepthTests.cs` | 201 |
| `TestPlayerPlaybackSpeed` | `CelShading2DDepthTests` | `static void TestPlayerPlaybackSpeed()` | `YamaEngine.Tests/CelShading2DDepthTests.cs` | 173 |
| `TestPlayerSnapshotDefaults` | `LLMIntelligenceDepthTests` | `static void TestPlayerSnapshotDefaults()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 505 |
| `TestPlayerStateTransitions` | `CelShading2DDepthTests` | `static void TestPlayerStateTransitions()` | `YamaEngine.Tests/CelShading2DDepthTests.cs` | 80 |
| `TestPlayerStopResets` | `CelShading2DDepthTests` | `static void TestPlayerStopResets()` | `YamaEngine.Tests/CelShading2DDepthTests.cs` | 222 |
| `TestPlyHugeElementCountThrows` | `ImporterDepthTests` | `static void TestPlyHugeElementCountThrows()` | `YamaEngine.Tests/ImporterDepthTests.cs` | 159 |
| `TestPlyHugeFaceIndexCountThrows` | `ImporterDepthTests` | `static void TestPlyHugeFaceIndexCountThrows()` | `YamaEngine.Tests/ImporterDepthTests.cs` | 182 |
| `TestPlyTruncatedBinaryThrows` | `ImporterDepthTests` | `static void TestPlyTruncatedBinaryThrows()` | `YamaEngine.Tests/ImporterDepthTests.cs` | 216 |
| `TestPngChunkLengthExceedsFileThrows` | `ImporterDepthTests` | `static void TestPngChunkLengthExceedsFileThrows()` | `YamaEngine.Tests/ImporterDepthTests.cs` | 457 |
| `TestPngCodecHasIendChunk` | `MovieRenderAndPngTests` | `static void TestPngCodecHasIendChunk()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 250 |
| `TestPngCodecIhdrCrcValid` | `MovieRenderAndPngTests` | `static void TestPngCodecIhdrCrcValid()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 237 |
| `TestPngCodecIhdrDimensions` | `MovieRenderAndPngTests` | `static void TestPngCodecIhdrDimensions()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 225 |
| `TestPngCodecProducesValidSignature` | `MovieRenderAndPngTests` | `static void TestPngCodecProducesValidSignature()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 216 |
| `TestPngCodecRoundtripPixelData` | `MovieRenderAndPngTests` | `static void TestPngCodecRoundtripPixelData()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 261 |
| `TestPngEncoderWritesValidPngToDisk` | `MovieRenderAndPngTests` | `static void TestPngEncoderWritesValidPngToDisk()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 311 |
| `TestPngIhdrDimensionOverflowThrows` | `ImporterDepthTests` | `static void TestPngIhdrDimensionOverflowThrows()` | `YamaEngine.Tests/ImporterDepthTests.cs` | 484 |
| `TestPointDistanceFalloff` | `Light2DDepthTests` | `static void TestPointDistanceFalloff()` | `YamaEngine.Tests/Light2DDepthTests.cs` | 81 |
| `TestPointInPoly` | `NavMeshQueryRealDepthTests` | `static void TestPointInPoly()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 377 |
| `TestPointInPoly` | `NavMeshQueryTests` | `static void TestPointInPoly()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 110 |
| `TestPointInTriangle` | `NavMeshBakingRealDepthTests` | `static void TestPointInTriangle()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 58 |
| `TestPointInTriangleDegenerate` | `FoundationalDepthTests` | `static void TestPointInTriangleDegenerate()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 173 |
| `TestPointInTriangleDegenerate` | `NavMeshBakingRealDepthTests` | `static void TestPointInTriangleDegenerate()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 69 |
| `TestPointNearZeroDistance` | `Light2DDepthTests` | `static void TestPointNearZeroDistance()` | `YamaEngine.Tests/Light2DDepthTests.cs` | 119 |
| `TestPolyRefBitPacking` | `NavMeshQueryRealDepthTests` | `static void TestPolyRefBitPacking()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 82 |
| `TestPolyRefInvalid` | `NavMeshQueryRealDepthTests` | `static void TestPolyRefInvalid()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 91 |
| `TestPolyRefPacking` | `NavMeshQueryTests` | `static void TestPolyRefPacking()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 264 |
| `TestPolyRefSaltMask` | `NavMeshQueryRealDepthTests` | `static void TestPolyRefSaltMask()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 100 |
| `TestPolyRefToString` | `NavMeshQueryRealDepthTests` | `static void TestPolyRefToString()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 108 |
| `TestPolygonMass` | `CelPhysics2DDepthTests` | `static void TestPolygonMass()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 34 |
| `TestPolygonPolygonOverlap` | `CelPhysics2DDepthTests` | `static void TestPolygonPolygonOverlap()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 185 |
| `TestPoolGetReleaseReusesInstance` | `CounterComponent` | `static void TestPoolGetReleaseReusesInstance()` | `YamaEngine.Tests/SceneObjectTests.cs` | 165 |
| `TestPoolRespectsMaxSize` | `CounterComponent` | `static void TestPoolRespectsMaxSize()` | `YamaEngine.Tests/SceneObjectTests.cs` | 193 |
| `TestPoolSlotReuseAfterExpiry` | `VFXTests` | `static void TestPoolSlotReuseAfterExpiry()` | `YamaEngine.Tests/VFXTests.cs` | 125 |
| `TestPopulateCullResultFillsIds` | `MicroClusterVisibilityTests` | `static void TestPopulateCullResultFillsIds()` | `YamaEngine.Tests/MicroClusterVisibilityTests.cs` | 109 |
| `TestPoseAssetAddAndSetBone` | `PoseAssetTests` | `static void TestPoseAssetAddAndSetBone()` | `YamaEngine.Tests/PoseAssetTests.cs` | 21 |
| `TestPoseAssetApplyToPose` | `PoseAssetTests` | `static void TestPoseAssetApplyToPose()` | `YamaEngine.Tests/PoseAssetTests.cs` | 62 |
| `TestPoseAssetCapturePose` | `PoseAssetTests` | `static void TestPoseAssetCapturePose()` | `YamaEngine.Tests/PoseAssetTests.cs` | 41 |
| `TestPoseCloneIndependence` | `SkinningDepthTests` | `static void TestPoseCloneIndependence()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 141 |
| `TestPoseCopyFrom` | `SkinningDepthTests` | `static void TestPoseCopyFrom()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 124 |
| `TestPoseDefaults` | `CelSkeletalAnimation2DDepthTests` | `static void TestPoseDefaults()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 36 |
| `TestPoseRootMotion` | `SkinningDepthTests` | `static void TestPoseRootMotion()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 98 |
| `TestPoseTranslateAccumulates` | `SkinningDepthTests` | `static void TestPoseTranslateAccumulates()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 109 |
| `TestPositionAdvanceNoGravity` | `CPUParticles2DTests` | `static void TestPositionAdvanceNoGravity()` | `YamaEngine.Tests/CPUParticles2DTests.cs` | 101 |
| `TestPositionAlias` | `CelCameraProjectionDepthTests` | `static void TestPositionAlias()` | `YamaEngine.Tests/CelCameraProjectionDepthTests.cs` | 30 |
| `TestPostProcessStackShadersValid` | `GpuPipelineTests` | `static void TestPostProcessStackShadersValid()` | `YamaEngine.Tests/GpuPipelineTests.cs` | 44 |
| `TestPrecisionPrefix` | `ShaderGraphDepthTests` | `static void TestPrecisionPrefix()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 438 |
| `TestPredictiveLoaderReset` | `StreamingTests` | `static void TestPredictiveLoaderReset()` | `YamaEngine.Tests/StreamingTests.cs` | 143 |
| `TestPredictiveLoaderStationaryNoPrediction` | `StreamingTests` | `static void TestPredictiveLoaderStationaryNoPrediction()` | `YamaEngine.Tests/StreamingTests.cs` | 124 |
| `TestPredictiveLoaderVelocityPrediction` | `StreamingTests` | `static void TestPredictiveLoaderVelocityPrediction()` | `YamaEngine.Tests/StreamingTests.cs` | 99 |
| `TestPrefabSaveAndInstantiateRoundtrip` | `PrefabTests` | `static void TestPrefabSaveAndInstantiateRoundtrip(string tempRoot)` | `YamaEngine.Tests/PrefabTests.cs` | 14 |
| `TestPresetAttack` | `CelGOAPDepthTests` | `static void TestPresetAttack()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 577 |
| `TestPresetFlee` | `CelGOAPDepthTests` | `static void TestPresetFlee()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 599 |
| `TestPresetMoveTo` | `CelGOAPDepthTests` | `static void TestPresetMoveTo()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 569 |
| `TestPresetOpenDoor` | `CelGOAPDepthTests` | `static void TestPresetOpenDoor()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 606 |
| `TestPresetPickup` | `CelGOAPDepthTests` | `static void TestPresetPickup()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 592 |
| `TestPresetReload` | `CelGOAPDepthTests` | `static void TestPresetReload()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 585 |
| `TestPressTriggerRequiresStartedState` | `InputTests` | `static void TestPressTriggerRequiresStartedState()` | `YamaEngine.Tests/InputTests.cs` | 185 |
| `TestPrimitivesRoundTrip` | `BinarySerializerDepthTests` | `static void TestPrimitivesRoundTrip()` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 42 |
| `TestProbeBlendMode` | `UnityReflectionProbeDepthTests` | `static void TestProbeBlendMode()` | `YamaEngine.Tests/UnityReflectionProbeDepthTests.cs` | 32 |
| `TestProbeBlendingWallVisibility` | `GIDepthTests` | `static void TestProbeBlendingWallVisibility()` | `YamaEngine.Tests/GIDepthTests.cs` | 143 |
| `TestProbeGridConstruction` | `GIDepthTests` | `static void TestProbeGridConstruction()` | `YamaEngine.Tests/GIDepthTests.cs` | 97 |
| `TestProbeGridCullEmbedded` | `GIDepthTests` | `static void TestProbeGridCullEmbedded()` | `YamaEngine.Tests/GIDepthTests.cs` | 126 |
| `TestProbeGridSampleClamped` | `GIDepthTests` | `static void TestProbeGridSampleClamped()` | `YamaEngine.Tests/GIDepthTests.cs` | 106 |
| `TestProcessModeAlwaysRunsWhenPaused` | `CounterComponent` | `static void TestProcessModeAlwaysRunsWhenPaused()` | `YamaEngine.Tests/SceneObjectTests.cs` | 696 |
| `TestProcessModeDisabledNeverRuns` | `CounterComponent` | `static void TestProcessModeDisabledNeverRuns()` | `YamaEngine.Tests/SceneObjectTests.cs` | 742 |
| `TestProcessModeInactiveOverridesAlways` | `CounterComponent` | `static void TestProcessModeInactiveOverridesAlways()` | `YamaEngine.Tests/SceneObjectTests.cs` | 792 |
| `TestProcessModeInheritDefaultsToPausable` | `CounterComponent` | `static void TestProcessModeInheritDefaultsToPausable()` | `YamaEngine.Tests/SceneObjectTests.cs` | 768 |
| `TestProcessModePausableSkipsWhenPaused` | `CounterComponent` | `static void TestProcessModePausableSkipsWhenPaused()` | `YamaEngine.Tests/SceneObjectTests.cs` | 670 |
| `TestProcessModeWhenPausedOnlyRunsWhenPaused` | `CounterComponent` | `static void TestProcessModeWhenPausedOnlyRunsWhenPaused()` | `YamaEngine.Tests/SceneObjectTests.cs` | 718 |
| `TestProfilerAggregatesSamplesAndExportsPercentiles` | `RuntimeInfrastructureTests` | `static void TestProfilerAggregatesSamplesAndExportsPercentiles()` | `YamaEngine.Tests/RuntimeInfrastructureTests.cs` | 77 |
| `TestProgressBarAnimation` | `UIControlsDepthTests` | `static void TestProgressBarAnimation()` | `YamaEngine.Tests/UIControlsDepthTests.cs` | 263 |
| `TestProjectPoint` | `NavMeshQueryTests` | `static void TestProjectPoint()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 125 |
| `TestProjectSystemCreatesBasic3DProject` | `ProjectSystemTests` | `static void TestProjectSystemCreatesBasic3DProject(string tempRoot)` | `YamaEngine.Tests/ProjectSystemTests.cs` | 14 |
| `TestProjectileMatchesParabola` | `PhysicsRealismTests` | `static void TestProjectileMatchesParabola()` | `YamaEngine.Tests/PhysicsRealismTests.cs` | 90 |
| `TestProjectionCenterToOrigin` | `CelCameraProjectionDepthTests` | `static void TestProjectionCenterToOrigin()` | `YamaEngine.Tests/CelCameraProjectionDepthTests.cs` | 103 |
| `TestProjectionLinearity` | `Camera2DViewportDepthTests` | `static void TestProjectionLinearity()` | `YamaEngine.Tests/Camera2DViewportDepthTests.cs` | 149 |
| `TestProjectionRightEdge` | `CelCameraProjectionDepthTests` | `static void TestProjectionRightEdge()` | `YamaEngine.Tests/CelCameraProjectionDepthTests.cs` | 115 |
| `TestProjectionTopFlipped` | `CelCameraProjectionDepthTests` | `static void TestProjectionTopFlipped()` | `YamaEngine.Tests/CelCameraProjectionDepthTests.cs` | 125 |
| `TestProjectionZoomNarrows` | `CelCameraProjectionDepthTests` | `static void TestProjectionZoomNarrows()` | `YamaEngine.Tests/CelCameraProjectionDepthTests.cs` | 135 |
| `TestPropertyBagMigration` | `ScriptAbiTests` | `static void TestPropertyBagMigration()` | `YamaEngine.Tests/ScriptAbiTests.cs` | 45 |
| `TestPropertyBagReflectionCapture` | `ScriptAbiTests` | `static void TestPropertyBagReflectionCapture()` | `YamaEngine.Tests/ScriptAbiTests.cs` | 59 |
| `TestPropertyHlslMapping` | `ShaderGraphDepthTests` | `static void TestPropertyHlslMapping()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 477 |
| `TestPropertyManagement` | `ShaderGraphDepthTests` | `static void TestPropertyManagement()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 456 |
| `TestPropertyValidationBounds` | `StandardShaderDepthTests` | `static void TestPropertyValidationBounds()` | `YamaEngine.Tests/StandardShaderDepthTests.cs` | 227 |
| `TestPureNodeDataFlowFeedsPrint` | `VisualBlueprintRuntimeTests` | `static void TestPureNodeDataFlowFeedsPrint()` | `YamaEngine.Tests/VisualBlueprintRuntimeTests.cs` | 211 |
| `TestQEMatrixOffPlaneError` | `LODDepthTests` | `static void TestQEMatrixOffPlaneError()` | `YamaEngine.Tests/LODDepthTests.cs` | 92 |
| `TestQEMatrixPlaneZeroError` | `LODDepthTests` | `static void TestQEMatrixPlaneZeroError()` | `YamaEngine.Tests/LODDepthTests.cs` | 81 |
| `TestQuantizeBands` | `CelParticleSystem2DDepthTests` | `static void TestQuantizeBands()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 244 |
| `TestQueryAABBConsistencyAcrossAlgorithms` | `BroadphaseTests` | `static void TestQueryAABBConsistencyAcrossAlgorithms()` | `YamaEngine.Tests/BroadphaseTests.cs` | 80 |
| `TestQueryClone` | `CelEQSDepthTests` | `static void TestQueryClone()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 515 |
| `TestQueryDefaults` | `CelEQSDepthTests` | `static void TestQueryDefaults()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 456 |
| `TestQueryDisabledEntry` | `SmartObjectsDepthTests` | `static void TestQueryDisabledEntry()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 536 |
| `TestQueryDistanceFilter` | `SmartObjectsDepthTests` | `static void TestQueryDistanceFilter()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 393 |
| `TestQueryEmptyDb` | `SmartObjectsDepthTests` | `static void TestQueryEmptyDb()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 335 |
| `TestQueryExcludedTags` | `SmartObjectsDepthTests` | `static void TestQueryExcludedTags()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 377 |
| `TestQueryExecuteWithDistance` | `CelEQSDepthTests` | `static void TestQueryExecuteWithDistance()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 465 |
| `TestQueryFilterDefault` | `UnityPhysicsDepthTests` | `static void TestQueryFilterDefault()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 165 |
| `TestQueryFilterExplicitIgnore` | `UnityPhysicsDepthTests` | `static void TestQueryFilterExplicitIgnore()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 181 |
| `TestQueryFilterIgnoreTriggers` | `UnityPhysicsDepthTests` | `static void TestQueryFilterIgnoreTriggers()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 172 |
| `TestQueryMaxResults` | `CelEQSDepthTests` | `static void TestQueryMaxResults()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 485 |
| `TestQueryMaxResultsTruncation` | `SmartObjectsDepthTests` | `static void TestQueryMaxResultsTruncation()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 464 |
| `TestQueryNearestSort` | `SmartObjectsDepthTests` | `static void TestQueryNearestSort()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 426 |
| `TestQueryNoGenerator` | `CelEQSDepthTests` | `static void TestQueryNoGenerator()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 498 |
| `TestQueryNoItems` | `CelEQSDepthTests` | `static void TestQueryNoItems()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 506 |
| `TestQueryOccupiedFilteredOut` | `SmartObjectsDepthTests` | `static void TestQueryOccupiedFilteredOut()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 410 |
| `TestQueryPrioritySort` | `SmartObjectsDepthTests` | `static void TestQueryPrioritySort()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 445 |
| `TestQueryResultFields` | `SmartObjectsDepthTests` | `static void TestQueryResultFields()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 550 |
| `TestQueryReturnsMatch` | `SmartObjectsDepthTests` | `static void TestQueryReturnsMatch()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 343 |
| `TestQuerySlotLevelValidation` | `SmartObjectsDepthTests` | `static void TestQuerySlotLevelValidation()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 509 |
| `TestQuerySortModeValues` | `SmartObjectsDepthTests` | `static void TestQuerySortModeValues()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 56 |
| `TestQueryTagUnion` | `SmartObjectsDepthTests` | `static void TestQueryTagUnion()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 361 |
| `TestQueryValidationCondition` | `SmartObjectsDepthTests` | `static void TestQueryValidationCondition()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 481 |
| `TestQuestActivateAdvanceComplete` | `NpcBrainTests` | `static void TestQuestActivateAdvanceComplete()` | `YamaEngine.Tests/NpcBrainTests.cs` | 233 |
| `TestQuestFail` | `NpcBrainTests` | `static void TestQuestFail()` | `YamaEngine.Tests/NpcBrainTests.cs` | 257 |
| `TestQuestParseInvalid` | `LLMIntelligenceDepthTests` | `static void TestQuestParseInvalid()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 403 |
| `TestQuestParseValid` | `LLMIntelligenceDepthTests` | `static void TestQuestParseValid()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 390 |
| `TestQuestRuleGenerateDifficulty1` | `LLMIntelligenceDepthTests` | `static void TestQuestRuleGenerateDifficulty1()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 409 |
| `TestQuestRuleGenerateDifficulty5` | `LLMIntelligenceDepthTests` | `static void TestQuestRuleGenerateDifficulty5()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 419 |
| `TestQuestSpecDefaults` | `LLMIntelligenceDepthTests` | `static void TestQuestSpecDefaults()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 428 |
| `TestQuestSystemIgnoresMismatchedTarget` | `NpcBrainTests` | `static void TestQuestSystemIgnoresMismatchedTarget()` | `YamaEngine.Tests/NpcBrainTests.cs` | 288 |
| `TestQuestSystemReportProgressTriggersEvent` | `NpcBrainTests` | `static void TestQuestSystemReportProgressTriggersEvent()` | `YamaEngine.Tests/NpcBrainTests.cs` | 266 |
| `TestQueueConcurrencyClampedToAtLeastOne` | `MovieRenderAndPngTests` | `static void TestQueueConcurrencyClampedToAtLeastOne()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 192 |
| `TestQueueDequeueMarksCanceled` | `MovieRenderAndPngTests` | `static void TestQueueDequeueMarksCanceled()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 180 |
| `TestQueueEnqueueSortsByPriorityDesc` | `MovieRenderAndPngTests` | `static void TestQueueEnqueueSortsByPriorityDesc()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 158 |
| `TestQueuePauseResume` | `MovieRenderAndPngTests` | `static void TestQueuePauseResume()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 203 |
| `TestR10CaEarliestToiAllPicksSmallest` | `RealityPhysicsTenthTests` | `static void TestR10CaEarliestToiAllPicksSmallest()` | `YamaEngine.Tests/RealityPhysicsTenthTests.cs` | 141 |
| `TestR10CaIsDeterministic` | `RealityPhysicsTenthTests` | `static void TestR10CaIsDeterministic()` | `YamaEngine.Tests/RealityPhysicsTenthTests.cs` | 95 |
| `TestR10CaIterationCountIsBounded` | `RealityPhysicsTenthTests` | `static void TestR10CaIterationCountIsBounded()` | `YamaEngine.Tests/RealityPhysicsTenthTests.cs` | 108 |
| `TestR10CaMonotonicInAngularSpeed` | `RealityPhysicsTenthTests` | `static void TestR10CaMonotonicInAngularSpeed()` | `YamaEngine.Tests/RealityPhysicsTenthTests.cs` | 127 |
| `TestR10CaSeparatedBodiesReturnMinusOne` | `RealityPhysicsTenthTests` | `static void TestR10CaSeparatedBodiesReturnMinusOne()` | `YamaEngine.Tests/RealityPhysicsTenthTests.cs` | 81 |
| `TestR10CaVersusInflationAcrossSpinRegimes` | `RealityPhysicsTenthTests` | `static void TestR10CaVersusInflationAcrossSpinRegimes()` | `YamaEngine.Tests/RealityPhysicsTenthTests.cs` | 45 |
| `TestR10CaZeroSpinApproachesAnalyticToi` | `RealityPhysicsTenthTests` | `static void TestR10CaZeroSpinApproachesAnalyticToi()` | `YamaEngine.Tests/RealityPhysicsTenthTests.cs` | 26 |
| `TestR10ContactReductionDeterministicAndCovers` | `RealityPhysicsTenthTests` | `static void TestR10ContactReductionDeterministicAndCovers()` | `YamaEngine.Tests/RealityPhysicsTenthTests.cs` | 249 |
| `TestR10ContactReductionKeepsDeepestAndIsBounded` | `RealityPhysicsTenthTests` | `static void TestR10ContactReductionKeepsDeepestAndIsBounded()` | `YamaEngine.Tests/RealityPhysicsTenthTests.cs` | 230 |
| `TestR10MultiFaceIdsAreUniqueAndBounded` | `RealityPhysicsTenthTests` | `static void TestR10MultiFaceIdsAreUniqueAndBounded()` | `YamaEngine.Tests/RealityPhysicsTenthTests.cs` | 163 |
| `TestR10MultiFaceIsDeterministic` | `RealityPhysicsTenthTests` | `static void TestR10MultiFaceIsDeterministic()` | `YamaEngine.Tests/RealityPhysicsTenthTests.cs` | 198 |
| `TestR10MultiFacePointsInsideOwnReferenceFace` | `RealityPhysicsTenthTests` | `static void TestR10MultiFacePointsInsideOwnReferenceFace()` | `YamaEngine.Tests/RealityPhysicsTenthTests.cs` | 182 |
| `TestR10MultiFaceReducedIsBounded` | `RealityPhysicsTenthTests` | `static void TestR10MultiFaceReducedIsBounded()` | `YamaEngine.Tests/RealityPhysicsTenthTests.cs` | 217 |
| `TestR10PipelineNewSwitchesDefaultOffAndZeroRegression` | `RealityPhysicsTenthTests` | `static void TestR10PipelineNewSwitchesDefaultOffAndZeroRegression()` | `YamaEngine.Tests/RealityPhysicsTenthTests.cs` | 272 |
| `TestR11FullCaEarliestToiAllPicksSmallest` | `RealityPhysicsEleventhTests` | `static void TestR11FullCaEarliestToiAllPicksSmallest()` | `YamaEngine.Tests/RealityPhysicsEleventhTests.cs` | 178 |
| `TestR11FullCaIsDeterministic` | `RealityPhysicsEleventhTests` | `static void TestR11FullCaIsDeterministic()` | `YamaEngine.Tests/RealityPhysicsEleventhTests.cs` | 108 |
| `TestR11FullCaIsNoEarlierThanLinearCaWithSpin` | `RealityPhysicsEleventhTests` | `static void TestR11FullCaIsNoEarlierThanLinearCaWithSpin()` | `YamaEngine.Tests/RealityPhysicsEleventhTests.cs` | 58 |
| `TestR11FullCaIterationCountIsBounded` | `RealityPhysicsEleventhTests` | `static void TestR11FullCaIterationCountIsBounded()` | `YamaEngine.Tests/RealityPhysicsEleventhTests.cs` | 121 |
| `TestR11FullCaMatchesLinearCaAtZeroSpin` | `RealityPhysicsEleventhTests` | `static void TestR11FullCaMatchesLinearCaAtZeroSpin()` | `YamaEngine.Tests/RealityPhysicsEleventhTests.cs` | 43 |
| `TestR11FullCaSeparatedBodiesReturnMinusOne` | `RealityPhysicsEleventhTests` | `static void TestR11FullCaSeparatedBodiesReturnMinusOne()` | `YamaEngine.Tests/RealityPhysicsEleventhTests.cs` | 164 |
| `TestR11FullCaZeroSpinApproachesAnalyticToi` | `RealityPhysicsEleventhTests` | `static void TestR11FullCaZeroSpinApproachesAnalyticToi()` | `YamaEngine.Tests/RealityPhysicsEleventhTests.cs` | 27 |
| `TestR11IncidentFaceForPicksOppositeNormal` | `RealityPhysicsEleventhTests` | `static void TestR11IncidentFaceForPicksOppositeNormal()` | `YamaEngine.Tests/RealityPhysicsEleventhTests.cs` | 220 |
| `TestR11IntegrateOrientationIdentityAndNorm` | `RealityPhysicsEleventhTests` | `static void TestR11IntegrateOrientationIdentityAndNorm()` | `YamaEngine.Tests/RealityPhysicsEleventhTests.cs` | 96 |
| `TestR11IntegrateOrientationMatchesRigidBodyIntegration` | `RealityPhysicsEleventhTests` | `static void TestR11IntegrateOrientationMatchesRigidBodyIntegration()` | `YamaEngine.Tests/RealityPhysicsEleventhTests.cs` | 78 |
| `TestR11MultiFaceStillDeterministicAfterPerFaceChange` | `RealityPhysicsEleventhTests` | `static void TestR11MultiFaceStillDeterministicAfterPerFaceChange()` | `YamaEngine.Tests/RealityPhysicsEleventhTests.cs` | 234 |
| `TestR11PerFaceIncidentPointsStayInsideOwnFace` | `RealityPhysicsEleventhTests` | `static void TestR11PerFaceIncidentPointsStayInsideOwnFace()` | `YamaEngine.Tests/RealityPhysicsEleventhTests.cs` | 200 |
| `TestR11PipelineFullCaSwitchDefaultOffAndNoRegression` | `RealityPhysicsEleventhTests` | `static void TestR11PipelineFullCaSwitchDefaultOffAndNoRegression()` | `YamaEngine.Tests/RealityPhysicsEleventhTests.cs` | 314 |
| `TestR11ReduceByWrenchKeepsDeepestAndIsBounded` | `RealityPhysicsEleventhTests` | `static void TestR11ReduceByWrenchKeepsDeepestAndIsBounded()` | `YamaEngine.Tests/RealityPhysicsEleventhTests.cs` | 256 |
| `TestR11WrenchReductionDiffersFromGeometricOnCollinearSet` | `RealityPhysicsEleventhTests` | `static void TestR11WrenchReductionDiffersFromGeometricOnCollinearSet()` | `YamaEngine.Tests/RealityPhysicsEleventhTests.cs` | 279 |
| `TestR12AmCaEarliestToiAllPicksSmallest` | `RealityPhysicsTwelfthTests` | `static void TestR12AmCaEarliestToiAllPicksSmallest()` | `YamaEngine.Tests/RealityPhysicsTwelfthTests.cs` | 148 |
| `TestR12AmCaIsDeterministic` | `RealityPhysicsTwelfthTests` | `static void TestR12AmCaIsDeterministic()` | `YamaEngine.Tests/RealityPhysicsTwelfthTests.cs` | 87 |
| `TestR12AmCaNeverMissesWhenConservativeSweepReportsHit` | `RealityPhysicsTwelfthTests` | `static void TestR12AmCaNeverMissesWhenConservativeSweepReportsHit()` | `YamaEngine.Tests/RealityPhysicsTwelfthTests.cs` | 119 |
| `TestR12AmCaSeparatedBodiesReturnMinusOne` | `RealityPhysicsTwelfthTests` | `static void TestR12AmCaSeparatedBodiesReturnMinusOne()` | `YamaEngine.Tests/RealityPhysicsTwelfthTests.cs` | 104 |
| `TestR12AmCaZeroSpinMatchesFullRotationalCa` | `RealityPhysicsTwelfthTests` | `static void TestR12AmCaZeroSpinMatchesFullRotationalCa()` | `YamaEngine.Tests/RealityPhysicsTwelfthTests.cs` | 71 |
| `TestR12AmOrientationMatchesRigidBodyUnderAnisotropicInertia` | `RealityPhysicsTwelfthTests` | `static void TestR12AmOrientationMatchesRigidBodyUnderAnisotropicInertia()` | `YamaEngine.Tests/RealityPhysicsTwelfthTests.cs` | 36 |
| `TestR12AmOrientationPrecessesWhileConstantOmegaDoesNot` | `RealityPhysicsTwelfthTests` | `static void TestR12AmOrientationPrecessesWhileConstantOmegaDoesNot()` | `YamaEngine.Tests/RealityPhysicsTwelfthTests.cs` | 55 |
| `TestR12ContactJacobianReductionDiffersFromWrench` | `RealityPhysicsTwelfthTests` | `static void TestR12ContactJacobianReductionDiffersFromWrench()` | `YamaEngine.Tests/RealityPhysicsTwelfthTests.cs` | 241 |
| `TestR12ContactJacobianRowHasTangentLeverArms` | `RealityPhysicsTwelfthTests` | `static void TestR12ContactJacobianRowHasTangentLeverArms()` | `YamaEngine.Tests/RealityPhysicsTwelfthTests.cs` | 220 |
| `TestR12ContactJacobianWeightsChangeSelection` | `RealityPhysicsTwelfthTests` | `static void TestR12ContactJacobianWeightsChangeSelection()` | `YamaEngine.Tests/RealityPhysicsTwelfthTests.cs` | 276 |
| `TestR12FaceCandidatesNeverIncludeOppositeSide` | `RealityPhysicsTwelfthTests` | `static void TestR12FaceCandidatesNeverIncludeOppositeSide()` | `YamaEngine.Tests/RealityPhysicsTwelfthTests.cs` | 174 |
| `TestR12FaceCandidatesStillInsideOwnReferenceFace` | `RealityPhysicsTwelfthTests` | `static void TestR12FaceCandidatesStillInsideOwnReferenceFace()` | `YamaEngine.Tests/RealityPhysicsTwelfthTests.cs` | 195 |
| `TestR12MultiFaceBuildIsDeterministicAfterCandidateFix` | `RealityPhysicsTwelfthTests` | `static void TestR12MultiFaceBuildIsDeterministicAfterCandidateFix()` | `YamaEngine.Tests/RealityPhysicsTwelfthTests.cs` | 300 |
| `TestR12PipelineAmCaSwitchDefaultOffAndNoRegression` | `RealityPhysicsTwelfthTests` | `static void TestR12PipelineAmCaSwitchDefaultOffAndNoRegression()` | `YamaEngine.Tests/RealityPhysicsTwelfthTests.cs` | 321 |
| `TestR13EffectiveMassChangesSelection` | `RealityPhysicsThirteenthTests` | `static void TestR13EffectiveMassChangesSelection()` | `YamaEngine.Tests/RealityPhysicsThirteenthTests.cs` | 330 |
| `TestR13EffectiveMassGrowsWithLeverArm` | `RealityPhysicsThirteenthTests` | `static void TestR13EffectiveMassGrowsWithLeverArm()` | `YamaEngine.Tests/RealityPhysicsThirteenthTests.cs` | 181 |
| `TestR13EffectiveMassRespectsAnisotropicInertia` | `RealityPhysicsThirteenthTests` | `static void TestR13EffectiveMassRespectsAnisotropicInertia()` | `YamaEngine.Tests/RealityPhysicsThirteenthTests.cs` | 211 |
| `TestR13FrictionConeProjectionAndMembership` | `RealityPhysicsThirteenthTests` | `static void TestR13FrictionConeProjectionAndMembership()` | `YamaEngine.Tests/RealityPhysicsThirteenthTests.cs` | 236 |
| `TestR13ReduceByEffectiveMassIsBoundedAndDeterministic` | `RealityPhysicsThirteenthTests` | `static void TestR13ReduceByEffectiveMassIsBoundedAndDeterministic()` | `YamaEngine.Tests/RealityPhysicsThirteenthTests.cs` | 296 |
| `TestR13SecantAccelerationMechanismIsTriggered` | `RealityPhysicsThirteenthTests` | `static void TestR13SecantAccelerationMechanismIsTriggered()` | `YamaEngine.Tests/RealityPhysicsThirteenthTests.cs` | 81 |
| `TestR13SecantEarliestToiAllPicksSmallest` | `RealityPhysicsThirteenthTests` | `static void TestR13SecantEarliestToiAllPicksSmallest()` | `YamaEngine.Tests/RealityPhysicsThirteenthTests.cs` | 155 |
| `TestR13SecantIsDeterministic` | `RealityPhysicsThirteenthTests` | `static void TestR13SecantIsDeterministic()` | `YamaEngine.Tests/RealityPhysicsThirteenthTests.cs` | 123 |
| `TestR13SecantMatchesAmCaWithAngularMomentum` | `RealityPhysicsThirteenthTests` | `static void TestR13SecantMatchesAmCaWithAngularMomentum()` | `YamaEngine.Tests/RealityPhysicsThirteenthTests.cs` | 52 |
| `TestR13SecantPipelineSwitchDefaultOffAndNoRegression` | `RealityPhysicsThirteenthTests` | `static void TestR13SecantPipelineSwitchDefaultOffAndNoRegression()` | `YamaEngine.Tests/RealityPhysicsThirteenthTests.cs` | 365 |
| `TestR13SecantSeparatedBodiesReturnMinusOne` | `RealityPhysicsThirteenthTests` | `static void TestR13SecantSeparatedBodiesReturnMinusOne()` | `YamaEngine.Tests/RealityPhysicsThirteenthTests.cs` | 140 |
| `TestR13SecantZeroAngularMomentumMatchesAmCa` | `RealityPhysicsThirteenthTests` | `static void TestR13SecantZeroAngularMomentumMatchesAmCa()` | `YamaEngine.Tests/RealityPhysicsThirteenthTests.cs` | 35 |
| `TestR13TangentialConeScaleIsBoundedByMu` | `RealityPhysicsThirteenthTests` | `static void TestR13TangentialConeScaleIsBoundedByMu()` | `YamaEngine.Tests/RealityPhysicsThirteenthTests.cs` | 258 |
| `TestR13WeightedContactRowIs18DAndDeterministic` | `RealityPhysicsThirteenthTests` | `static void TestR13WeightedContactRowIs18DAndDeterministic()` | `YamaEngine.Tests/RealityPhysicsThirteenthTests.cs` | 276 |
| `TestR14BridgeCleanBuildAndCommandRouting` | `CodeOssBridgeTests` | `static void TestR14BridgeCleanBuildAndCommandRouting()` | `YamaEngine.Tests/CodeOssBridgeTests.cs` | 194 |
| `TestR14BuildKSymmetricAndMatchesScalarDiagonal` | `RealityPhysicsFourteenthTests` | `static void TestR14BuildKSymmetricAndMatchesScalarDiagonal()` | `YamaEngine.Tests/RealityPhysicsFourteenthTests.cs` | 34 |
| `TestR14CholeskyReconstructsK` | `RealityPhysicsFourteenthTests` | `static void TestR14CholeskyReconstructsK()` | `YamaEngine.Tests/RealityPhysicsFourteenthTests.cs` | 50 |
| `TestR14CoupledRowIs18DNormalizedAndDeterministic` | `RealityPhysicsFourteenthTests` | `static void TestR14CoupledRowIs18DNormalizedAndDeterministic()` | `YamaEngine.Tests/RealityPhysicsFourteenthTests.cs` | 142 |
| `TestR14CouplingChangesSelectionVsScalarReduction` | `RealityPhysicsFourteenthTests` | `static void TestR14CouplingChangesSelectionVsScalarReduction()` | `YamaEngine.Tests/RealityPhysicsFourteenthTests.cs` | 204 |
| `TestR14DapBreakpointsAndStackTrace` | `CodeOssBridgeTests` | `static void TestR14DapBreakpointsAndStackTrace()` | `YamaEngine.Tests/CodeOssBridgeTests.cs` | 151 |
| `TestR14DiagonalKDegeneratesToScalarWeightedRow` | `RealityPhysicsFourteenthTests` | `static void TestR14DiagonalKDegeneratesToScalarWeightedRow()` | `YamaEngine.Tests/RealityPhysicsFourteenthTests.cs` | 114 |
| `TestR14ExtensionManifestIsWellFormed` | `CodeOssBridgeTests` | `static void TestR14ExtensionManifestIsWellFormed()` | `YamaEngine.Tests/CodeOssBridgeTests.cs` | 177 |
| `TestR14GitmodulesPinsCodeOssTag` | `CodeOssBridgeTests` | `static void TestR14GitmodulesPinsCodeOssTag()` | `YamaEngine.Tests/CodeOssBridgeTests.cs` | 72 |
| `TestR14InverseSqrtWhitenessIdentity` | `RealityPhysicsFourteenthTests` | `static void TestR14InverseSqrtWhitenessIdentity()` | `YamaEngine.Tests/RealityPhysicsFourteenthTests.cs` | 98 |
| `TestR14JacobiEigenDiagonalizesK` | `RealityPhysicsFourteenthTests` | `static void TestR14JacobiEigenDiagonalizesK()` | `YamaEngine.Tests/RealityPhysicsFourteenthTests.cs` | 79 |
| `TestR14JacobiIsDeterministic` | `RealityPhysicsFourteenthTests` | `static void TestR14JacobiIsDeterministic()` | `YamaEngine.Tests/RealityPhysicsFourteenthTests.cs` | 242 |
| `TestR14JsonRpcQuoteEscapesAndBadFrames` | `CodeOssBridgeTests` | `static void TestR14JsonRpcQuoteEscapesAndBadFrames()` | `YamaEngine.Tests/CodeOssBridgeTests.cs` | 97 |
| `TestR14LeverArmGrowsKAndCoupling` | `RealityPhysicsFourteenthTests` | `static void TestR14LeverArmGrowsKAndCoupling()` | `YamaEngine.Tests/RealityPhysicsFourteenthTests.cs` | 160 |
| `TestR14LspContentLengthFrameRoundTrip` | `CodeOssBridgeTests` | `static void TestR14LspContentLengthFrameRoundTrip()` | `YamaEngine.Tests/CodeOssBridgeTests.cs` | 82 |
| `TestR14LspRequestsAndResponseParsing` | `CodeOssBridgeTests` | `static void TestR14LspRequestsAndResponseParsing()` | `YamaEngine.Tests/CodeOssBridgeTests.cs` | 121 |
| `TestR14NoForeignEngineCopyrightHeadersInSources` | `CodeOssBridgeTests` | `static void TestR14NoForeignEngineCopyrightHeadersInSources()` | `YamaEngine.Tests/CodeOssBridgeTests.cs` | 237 |
| `TestR14NoRegressionOnDefaultPipelinePath` | `RealityPhysicsFourteenthTests` | `static void TestR14NoRegressionOnDefaultPipelinePath()` | `YamaEngine.Tests/RealityPhysicsFourteenthTests.cs` | 254 |
| `TestR14OffDiagonalKProducesMeasurableDifference` | `RealityPhysicsFourteenthTests` | `static void TestR14OffDiagonalKProducesMeasurableDifference()` | `YamaEngine.Tests/RealityPhysicsFourteenthTests.cs` | 130 |
| `TestR14ProductJsonIsCleanMitBuild` | `CodeOssBridgeTests` | `static void TestR14ProductJsonIsCleanMitBuild()` | `YamaEngine.Tests/CodeOssBridgeTests.cs` | 42 |
| `TestR14ReduceByCoupledMassIsBoundedAndDeterministic` | `RealityPhysicsFourteenthTests` | `static void TestR14ReduceByCoupledMassIsBoundedAndDeterministic()` | `YamaEngine.Tests/RealityPhysicsFourteenthTests.cs` | 175 |
| `TestR14SelfResearchBoundarySpdxCoversAllPackages` | `CodeOssBridgeTests` | `static void TestR14SelfResearchBoundarySpdxCoversAllPackages()` | `YamaEngine.Tests/CodeOssBridgeTests.cs` | 213 |
| `TestR14SingularContextDoesNotCrash` | `RealityPhysicsFourteenthTests` | `static void TestR14SingularContextDoesNotCrash()` | `YamaEngine.Tests/RealityPhysicsFourteenthTests.cs` | 226 |
| `TestR14SolveKxEqualsB` | `RealityPhysicsFourteenthTests` | `static void TestR14SolveKxEqualsB()` | `YamaEngine.Tests/RealityPhysicsFourteenthTests.cs` | 68 |
| `TestR14TuanIntegrationContractIsComplete` | `CodeOssBridgeTests` | `static void TestR14TuanIntegrationContractIsComplete()` | `YamaEngine.Tests/CodeOssBridgeTests.cs` | 264 |
| `TestR14UpstreamLockPinsExactCommit` | `CodeOssBridgeTests` | `static void TestR14UpstreamLockPinsExactCommit()` | `YamaEngine.Tests/CodeOssBridgeTests.cs` | 60 |
| `TestR15AnisotropicSceneProducesRealCoupling` | `RealityPhysicsFifteenthTests` | `static void TestR15AnisotropicSceneProducesRealCoupling()` | `YamaEngine.Tests/RealityPhysicsFifteenthTests.cs` | 131 |
| `TestR15BridgeRoutesEveryCommandIncludingNewOne` | `CodeOssBridgeFifteenthTests` | `static void TestR15BridgeRoutesEveryCommandIncludingNewOne()` | `YamaEngine.Tests/CodeOssBridgeFifteenthTests.cs` | 128 |
| `TestR15CoupledConservesLinearMomentum` | `RealityPhysicsFifteenthTests` | `static void TestR15CoupledConservesLinearMomentum()` | `YamaEngine.Tests/RealityPhysicsFifteenthTests.cs` | 163 |
| `TestR15CoupledConservesTotalAngularMomentum` | `RealityPhysicsFifteenthTests` | `static void TestR15CoupledConservesTotalAngularMomentum()` | `YamaEngine.Tests/RealityPhysicsFifteenthTests.cs` | 179 |
| `TestR15CoupledLambdaInsideFrictionCone` | `RealityPhysicsFifteenthTests` | `static void TestR15CoupledLambdaInsideFrictionCone()` | `YamaEngine.Tests/RealityPhysicsFifteenthTests.cs` | 193 |
| `TestR15CoupledNormalVelocityConverges` | `RealityPhysicsFifteenthTests` | `static void TestR15CoupledNormalVelocityConverges()` | `YamaEngine.Tests/RealityPhysicsFifteenthTests.cs` | 211 |
| `TestR15CoupledSnapshotFormatUnchanged` | `RealityPhysicsFifteenthTests` | `static void TestR15CoupledSnapshotFormatUnchanged()` | `YamaEngine.Tests/RealityPhysicsFifteenthTests.cs` | 305 |
| `TestR15CoupledVsScalarProducesMeasurableDifference` | `RealityPhysicsFifteenthTests` | `static void TestR15CoupledVsScalarProducesMeasurableDifference()` | `YamaEngine.Tests/RealityPhysicsFifteenthTests.cs` | 147 |
| `TestR15DapEvaluateAndSeqMonotonic` | `CodeOssBridgeFifteenthTests` | `static void TestR15DapEvaluateAndSeqMonotonic()` | `YamaEngine.Tests/CodeOssBridgeFifteenthTests.cs` | 88 |
| `TestR15DapExceptionBreakpoints` | `CodeOssBridgeFifteenthTests` | `static void TestR15DapExceptionBreakpoints()` | `YamaEngine.Tests/CodeOssBridgeFifteenthTests.cs` | 70 |
| `TestR15DiagonalKDegeneratesToScalarSolverBitwise` | `RealityPhysicsFifteenthTests` | `static void TestR15DiagonalKDegeneratesToScalarSolverBitwise()` | `YamaEngine.Tests/RealityPhysicsFifteenthTests.cs` | 98 |
| `TestR15LastKMatchesIndependentBuild` | `RealityPhysicsFifteenthTests` | `static void TestR15LastKMatchesIndependentBuild()` | `YamaEngine.Tests/RealityPhysicsFifteenthTests.cs` | 265 |
| `TestR15LspCompletionAndDefinition` | `CodeOssBridgeFifteenthTests` | `static void TestR15LspCompletionAndDefinition()` | `YamaEngine.Tests/CodeOssBridgeFifteenthTests.cs` | 42 |
| `TestR15LspDidChangeAndFrameRoundTrip` | `CodeOssBridgeFifteenthTests` | `static void TestR15LspDidChangeAndFrameRoundTrip()` | `YamaEngine.Tests/CodeOssBridgeFifteenthTests.cs` | 19 |
| `TestR15ManifestHasCoupledMassCommand` | `CodeOssBridgeFifteenthTests` | `static void TestR15ManifestHasCoupledMassCommand()` | `YamaEngine.Tests/CodeOssBridgeFifteenthTests.cs` | 107 |
| `TestR15NoRegressionOnDefaultPipelinePath` | `RealityPhysicsFifteenthTests` | `static void TestR15NoRegressionOnDefaultPipelinePath()` | `YamaEngine.Tests/RealityPhysicsFifteenthTests.cs` | 328 |
| `TestR15OffPathLeavesTraceEmptyAndIsDeterministic` | `RealityPhysicsFifteenthTests` | `static void TestR15OffPathLeavesTraceEmptyAndIsDeterministic()` | `YamaEngine.Tests/RealityPhysicsFifteenthTests.cs` | 118 |
| `TestR15PipelineSwitchIsWiredAndDefaultOff` | `RealityPhysicsFifteenthTests` | `static void TestR15PipelineSwitchIsWiredAndDefaultOff()` | `YamaEngine.Tests/RealityPhysicsFifteenthTests.cs` | 284 |
| `TestR15SingularContextFallsBackSafely` | `RealityPhysicsFifteenthTests` | `static void TestR15SingularContextFallsBackSafely()` | `YamaEngine.Tests/RealityPhysicsFifteenthTests.cs` | 227 |
| `TestR15TraceIsDeterministic` | `RealityPhysicsFifteenthTests` | `static void TestR15TraceIsDeterministic()` | `YamaEngine.Tests/RealityPhysicsFifteenthTests.cs` | 246 |
| `TestR16CoupledReductionDiffersFromScalarReduction` | `RealityPhysicsSixteenthTests` | `static void TestR16CoupledReductionDiffersFromScalarReduction()` | `YamaEngine.Tests/RealityPhysicsSixteenthTests.cs` | 63 |
| `TestR16CoupledReductionPreservesDeepestPoint` | `RealityPhysicsSixteenthTests` | `static void TestR16CoupledReductionPreservesDeepestPoint()` | `YamaEngine.Tests/RealityPhysicsSixteenthTests.cs` | 76 |
| `TestR16DefaultPipelineNoRegression` | `RealityPhysicsSixteenthTests` | `static void TestR16DefaultPipelineNoRegression()` | `YamaEngine.Tests/RealityPhysicsSixteenthTests.cs` | 215 |
| `TestR16EmptyInputIsSafe` | `RealityPhysicsSixteenthTests` | `static void TestR16EmptyInputIsSafe()` | `YamaEngine.Tests/RealityPhysicsSixteenthTests.cs` | 99 |
| `TestR16NarrowPhaseDefaultOffIsBitwiseUnchanged` | `RealityPhysicsSixteenthTests` | `static void TestR16NarrowPhaseDefaultOffIsBitwiseUnchanged()` | `YamaEngine.Tests/RealityPhysicsSixteenthTests.cs` | 137 |
| `TestR16NarrowPhaseSwitchIsWiredAndBounded` | `RealityPhysicsSixteenthTests` | `static void TestR16NarrowPhaseSwitchIsWiredAndBounded()` | `YamaEngine.Tests/RealityPhysicsSixteenthTests.cs` | 158 |
| `TestR16PipelineForwardsReductionSwitch` | `RealityPhysicsSixteenthTests` | `static void TestR16PipelineForwardsReductionSwitch()` | `YamaEngine.Tests/RealityPhysicsSixteenthTests.cs` | 175 |
| `TestR16ReduceMaxParameterIsRespected` | `RealityPhysicsSixteenthTests` | `static void TestR16ReduceMaxParameterIsRespected()` | `YamaEngine.Tests/RealityPhysicsSixteenthTests.cs` | 52 |
| `TestR16ReduceStaticEntryIsBoundedAndDeterministic` | `RealityPhysicsSixteenthTests` | `static void TestR16ReduceStaticEntryIsBoundedAndDeterministic()` | `YamaEngine.Tests/RealityPhysicsSixteenthTests.cs` | 33 |
| `TestR16ReductionDoesNotChangeSnapshotFormat` | `RealityPhysicsSixteenthTests` | `static void TestR16ReductionDoesNotChangeSnapshotFormat()` | `YamaEngine.Tests/RealityPhysicsSixteenthTests.cs` | 192 |
| `TestR16SingularMassReductionIsSafe` | `RealityPhysicsSixteenthTests` | `static void TestR16SingularMassReductionIsSafe()` | `YamaEngine.Tests/RealityPhysicsSixteenthTests.cs` | 87 |
| `TestR16StaticEntryMatchesDirectMatrixCall` | `RealityPhysicsSixteenthTests` | `static void TestR16StaticEntryMatchesDirectMatrixCall()` | `YamaEngine.Tests/RealityPhysicsSixteenthTests.cs` | 106 |
| `TestR17BuildGlobalKIsSymmetricAndHasCrossCoupling` | `RealityPhysicsSeventeenthTests` | `static void TestR17BuildGlobalKIsSymmetricAndHasCrossCoupling()` | `YamaEngine.Tests/RealityPhysicsSeventeenthTests.cs` | 119 |
| `TestR17CholeskyRoundTripSolvesKxEqualsB` | `RealityPhysicsSeventeenthTests` | `static void TestR17CholeskyRoundTripSolvesKxEqualsB()` | `YamaEngine.Tests/RealityPhysicsSeventeenthTests.cs` | 166 |
| `TestR17CholeskySingularMatrixFallsBack` | `RealityPhysicsSeventeenthTests` | `static void TestR17CholeskySingularMatrixFallsBack()` | `YamaEngine.Tests/RealityPhysicsSeventeenthTests.cs` | 188 |
| `TestR17DefaultOffLeavesEmptyTraceAndIsBitwiseDeterministic` | `RealityPhysicsSeventeenthTests` | `static void TestR17DefaultOffLeavesEmptyTraceAndIsBitwiseDeterministic()` | `YamaEngine.Tests/RealityPhysicsSeventeenthTests.cs` | 103 |
| `TestR17DiagonalBlocksMatchSinglePointBuildKBitwise` | `RealityPhysicsSeventeenthTests` | `static void TestR17DiagonalBlocksMatchSinglePointBuildKBitwise()` | `YamaEngine.Tests/RealityPhysicsSeventeenthTests.cs` | 138 |
| `TestR17GlobalConservesLinearAndAngularMomentum` | `RealityPhysicsSeventeenthTests` | `static void TestR17GlobalConservesLinearAndAngularMomentum()` | `YamaEngine.Tests/RealityPhysicsSeventeenthTests.cs` | 227 |
| `TestR17GlobalLambdaInsideFrictionCone` | `RealityPhysicsSeventeenthTests` | `static void TestR17GlobalLambdaInsideFrictionCone()` | `YamaEngine.Tests/RealityPhysicsSeventeenthTests.cs` | 246 |
| `TestR17GlobalNormalVelocityConverges` | `RealityPhysicsSeventeenthTests` | `static void TestR17GlobalNormalVelocityConverges()` | `YamaEngine.Tests/RealityPhysicsSeventeenthTests.cs` | 266 |
| `TestR17GlobalTraceIsDeterministic` | `RealityPhysicsSeventeenthTests` | `static void TestR17GlobalTraceIsDeterministic()` | `YamaEngine.Tests/RealityPhysicsSeventeenthTests.cs` | 284 |
| `TestR17PipelineSwitchAndThreeWayLinkage` | `RealityPhysicsSeventeenthTests` | `static void TestR17PipelineSwitchAndThreeWayLinkage()` | `YamaEngine.Tests/RealityPhysicsSeventeenthTests.cs` | 323 |
| `TestR17SingularContextFallsBackSafely` | `RealityPhysicsSeventeenthTests` | `static void TestR17SingularContextFallsBackSafely()` | `YamaEngine.Tests/RealityPhysicsSeventeenthTests.cs` | 304 |
| `TestR17TwoPointGlobalVsSequentialProducesMeasurableDifference` | `RealityPhysicsSeventeenthTests` | `static void TestR17TwoPointGlobalVsSequentialProducesMeasurableDifference()` | `YamaEngine.Tests/RealityPhysicsSeventeenthTests.cs` | 203 |
| `TestR18DirectDefaultIsBitwiseZeroRegression` | `RealityPhysicsEighteenthTests` | `static void TestR18DirectDefaultIsBitwiseZeroRegression()` | `YamaEngine.Tests/RealityPhysicsEighteenthTests.cs` | 121 |
| `TestR18GaussSeidelFasterThanJacobiOnWellConditioned` | `RealityPhysicsEighteenthTests` | `static void TestR18GaussSeidelFasterThanJacobiOnWellConditioned()` | `YamaEngine.Tests/RealityPhysicsEighteenthTests.cs` | 186 |
| `TestR18IllConditionedGaussSeidelFallsBackToDirectBitwise` | `RealityPhysicsEighteenthTests` | `static void TestR18IllConditionedGaussSeidelFallsBackToDirectBitwise()` | `YamaEngine.Tests/RealityPhysicsEighteenthTests.cs` | 213 |
| `TestR18IllConditionedJacobiFallsBackToDirectBitwise` | `RealityPhysicsEighteenthTests` | `static void TestR18IllConditionedJacobiFallsBackToDirectBitwise()` | `YamaEngine.Tests/RealityPhysicsEighteenthTests.cs` | 201 |
| `TestR18IllConditionedPCGSolutionDriftIsCaughtByDualGate` | `RealityPhysicsEighteenthTests` | `static void TestR18IllConditionedPCGSolutionDriftIsCaughtByDualGate()` | `YamaEngine.Tests/RealityPhysicsEighteenthTests.cs` | 225 |
| `TestR18IterativeModesConserveMomentumAndStayInsideCone` | `RealityPhysicsEighteenthTests` | `static void TestR18IterativeModesConserveMomentumAndStayInsideCone()` | `YamaEngine.Tests/RealityPhysicsEighteenthTests.cs` | 306 |
| `TestR18IterativeTraceIsBitwiseDeterministic` | `RealityPhysicsEighteenthTests` | `static void TestR18IterativeTraceIsBitwiseDeterministic()` | `YamaEngine.Tests/RealityPhysicsEighteenthTests.cs` | 243 |
| `TestR18NonPositiveDefiniteBlocksAreRejectedAndNoNaNEver` | `RealityPhysicsEighteenthTests` | `static void TestR18NonPositiveDefiniteBlocksAreRejectedAndNoNaNEver()` | `YamaEngine.Tests/RealityPhysicsEighteenthTests.cs` | 272 |
| `TestR18PipelineFourSwitchLinkageKeepsSnapshotIntact` | `RealityPhysicsEighteenthTests` | `static void TestR18PipelineFourSwitchLinkageKeepsSnapshotIntact()` | `YamaEngine.Tests/RealityPhysicsEighteenthTests.cs` | 341 |
| `TestR18WellConditionedBlockGaussSeidelConverges` | `RealityPhysicsEighteenthTests` | `static void TestR18WellConditionedBlockGaussSeidelConverges()` | `YamaEngine.Tests/RealityPhysicsEighteenthTests.cs` | 164 |
| `TestR18WellConditionedBlockJacobiConverges` | `RealityPhysicsEighteenthTests` | `static void TestR18WellConditionedBlockJacobiConverges()` | `YamaEngine.Tests/RealityPhysicsEighteenthTests.cs` | 149 |
| `TestR18WellConditionedPreconditionedCGConverges` | `RealityPhysicsEighteenthTests` | `static void TestR18WellConditionedPreconditionedCGConverges()` | `YamaEngine.Tests/RealityPhysicsEighteenthTests.cs` | 175 |
| `TestR19CiGateDoesNotClaimElectronCompile` | `CodeOssMinimalTests` | `static void TestR19CiGateDoesNotClaimElectronCompile()` | `YamaEngine.Tests/CodeOssMinimalTests.cs` | 152 |
| `TestR19CliEntryPointIsStandalone` | `CodeOssMinimalTests` | `static void TestR19CliEntryPointIsStandalone()` | `YamaEngine.Tests/CodeOssMinimalTests.cs` | 200 |
| `TestR19ConfigSha256MatchesEveryRealFile` | `CodeOssMinimalTests` | `static void TestR19ConfigSha256MatchesEveryRealFile()` | `YamaEngine.Tests/CodeOssMinimalTests.cs` | 119 |
| `TestR19ContractDeclaresCallableActionsAnd13By13` | `CodeOssMinimalTests` | `static void TestR19ContractDeclaresCallableActionsAnd13By13()` | `YamaEngine.Tests/CodeOssMinimalTests.cs` | 214 |
| `TestR19McpToolsCallDelegatesToBridge` | `CodeOssMinimalTests` | `static void TestR19McpToolsCallDelegatesToBridge()` | `YamaEngine.Tests/CodeOssMinimalTests.cs` | 186 |
| `TestR19MinimalBuildScriptIsOfflineAndFailClosed` | `CodeOssMinimalTests` | `static void TestR19MinimalBuildScriptIsOfflineAndFailClosed()` | `YamaEngine.Tests/CodeOssMinimalTests.cs` | 138 |
| `TestR19MinimalExclusionsCoverEveryHeavySurface` | `CodeOssMinimalTests` | `static void TestR19MinimalExclusionsCoverEveryHeavySurface()` | `YamaEngine.Tests/CodeOssMinimalTests.cs` | 86 |
| `TestR19MinimalLockPinsLatestStableTag` | `CodeOssMinimalTests` | `static void TestR19MinimalLockPinsLatestStableTag()` | `YamaEngine.Tests/CodeOssMinimalTests.cs` | 61 |
| `TestR19MinimalProfileIsWebOnlyAndNotCompiled` | `CodeOssMinimalTests` | `static void TestR19MinimalProfileIsWebOnlyAndNotCompiled()` | `YamaEngine.Tests/CodeOssMinimalTests.cs` | 75 |
| `TestR19NoFalseClaimOfBuiltWorkbench` | `CodeOssMinimalTests` | `static void TestR19NoFalseClaimOfBuiltWorkbench()` | `YamaEngine.Tests/CodeOssMinimalTests.cs` | 235 |
| `TestR19ProductJsonDeclaresMinimalProfile` | `CodeOssMinimalTests` | `static void TestR19ProductJsonDeclaresMinimalProfile()` | `YamaEngine.Tests/CodeOssMinimalTests.cs` | 97 |
| `TestR19TuAnBridgeReallyInvokesReadOnlyActions` | `CodeOssMinimalTests` | `static void TestR19TuAnBridgeReallyInvokesReadOnlyActions()` | `YamaEngine.Tests/CodeOssMinimalTests.cs` | 168 |
| `TestR20BridgeRoutesEveryMinimalCommand` | `CodeOssMinimalBridgeTests` | `static void TestR20BridgeRoutesEveryMinimalCommand()` | `YamaEngine.Tests/CodeOssMinimalBridgeTests.cs` | 63 |
| `TestR20CompiledFlagCannotBeFaked` | `CodeOssMinimalBridgeTests` | `static void TestR20CompiledFlagCannotBeFaked()` | `YamaEngine.Tests/CodeOssMinimalBridgeTests.cs` | 116 |
| `TestR20CsharpGateCoversPythonBehaviour` | `CodeOssMinimalBridgeTests` | `static void TestR20CsharpGateCoversPythonBehaviour()` | `YamaEngine.Tests/CodeOssMinimalBridgeTests.cs` | 196 |
| `TestR20FetchScriptNoElectronCompileClaim` | `CodeOssMinimalBridgeTests` | `static void TestR20FetchScriptNoElectronCompileClaim()` | `YamaEngine.Tests/CodeOssMinimalBridgeTests.cs` | 143 |
| `TestR20GateTemplateIsHonestAndCsharpEquivalentExists` | `CodeOssMinimalBridgeTests` | `static void TestR20GateTemplateIsHonestAndCsharpEquivalentExists()` | `YamaEngine.Tests/CodeOssMinimalBridgeTests.cs` | 170 |
| `TestR20ManifestExposesTenCommands` | `CodeOssMinimalBridgeTests` | `static void TestR20ManifestExposesTenCommands()` | `YamaEngine.Tests/CodeOssMinimalBridgeTests.cs` | 48 |
| `TestR20MinimalCheckGuardsAgainstFetchDrift` | `CodeOssMinimalBridgeTests` | `static void TestR20MinimalCheckGuardsAgainstFetchDrift()` | `YamaEngine.Tests/CodeOssMinimalBridgeTests.cs` | 157 |
| `TestR20MissingMinimalSectionCannotFakeGreen` | `CodeOssMinimalBridgeTests` | `static void TestR20MissingMinimalSectionCannotFakeGreen()` | `YamaEngine.Tests/CodeOssMinimalBridgeTests.cs` | 104 |
| `TestR20NoElectronExclusionCannotBeDropped` | `CodeOssMinimalBridgeTests` | `static void TestR20NoElectronExclusionCannotBeDropped()` | `YamaEngine.Tests/CodeOssMinimalBridgeTests.cs` | 129 |
| `TestR20ProductParsesMinimalSectionFromRealFile` | `CodeOssMinimalBridgeTests` | `static void TestR20ProductParsesMinimalSectionFromRealFile()` | `YamaEngine.Tests/CodeOssMinimalBridgeTests.cs` | 89 |
| `TestR20TuanContractDeclaresRealCiGate` | `CodeOssMinimalBridgeTests` | `static void TestR20TuanContractDeclaresRealCiGate()` | `YamaEngine.Tests/CodeOssMinimalBridgeTests.cs` | 236 |
| `TestR20UpstreamLockDeclaresMinimalAndNotCompiled` | `CodeOssMinimalBridgeTests` | `static void TestR20UpstreamLockDeclaresMinimalAndNotCompiled()` | `YamaEngine.Tests/CodeOssMinimalBridgeTests.cs` | 217 |
| `TestR21BridgeRoutesAllFourteenCommands` | `YamaLanguageProfileTests` | `static void TestR21BridgeRoutesAllFourteenCommands()` | `YamaEngine.Tests/YamaLanguageProfileTests.cs` | 181 |
| `TestR21EveryTemplatePassesProjectContract` | `YamaLanguageProfileTests` | `static void TestR21EveryTemplatePassesProjectContract()` | `YamaEngine.Tests/YamaLanguageProfileTests.cs` | 217 |
| `TestR21ExtensionManifestHasFourteenCommandsAndYamaLanguage` | `YamaLanguageProfileTests` | `static void TestR21ExtensionManifestHasFourteenCommandsAndYamaLanguage()` | `YamaEngine.Tests/YamaLanguageProfileTests.cs` | 157 |
| `TestR21IsYamaFirstAndFailClosedOnTampering` | `YamaLanguageProfileTests` | `static void TestR21IsYamaFirstAndFailClosedOnTampering()` | `YamaEngine.Tests/YamaLanguageProfileTests.cs` | 123 |
| `TestR21ManifestLanguagesExcludeOptionalModules` | `YamaLanguageProfileTests` | `static void TestR21ManifestLanguagesExcludeOptionalModules()` | `YamaEngine.Tests/YamaLanguageProfileTests.cs` | 142 |
| `TestR21OptionalModulesAreUninstalledAndRemovable` | `YamaLanguageProfileTests` | `static void TestR21OptionalModulesAreUninstalledAndRemovable()` | `YamaEngine.Tests/YamaLanguageProfileTests.cs` | 73 |
| `TestR21ParsedProfileMatchesBuiltIn` | `YamaLanguageProfileTests` | `static void TestR21ParsedProfileMatchesBuiltIn()` | `YamaEngine.Tests/YamaLanguageProfileTests.cs` | 109 |
| `TestR21ProductDeclaresYamaFirstLanguage` | `YamaLanguageProfileTests` | `static void TestR21ProductDeclaresYamaFirstLanguage()` | `YamaEngine.Tests/YamaLanguageProfileTests.cs` | 205 |
| `TestR21ProfileDeclaresYamaPrimaryAndEnforced` | `YamaLanguageProfileTests` | `static void TestR21ProfileDeclaresYamaPrimaryAndEnforced()` | `YamaEngine.Tests/YamaLanguageProfileTests.cs` | 55 |
| `TestR21ProjectGateScriptIsOfflineAndFailClosed` | `YamaLanguageProfileTests` | `static void TestR21ProjectGateScriptIsOfflineAndFailClosed()` | `YamaEngine.Tests/YamaLanguageProfileTests.cs` | 234 |
| `TestR21SevenConfigDigestsAndHonestBoundary` | `YamaLanguageProfileTests` | `static void TestR21SevenConfigDigestsAndHonestBoundary()` | `YamaEngine.Tests/YamaLanguageProfileTests.cs` | 253 |
| `TestR21SystemLanguagesAreRetainedButNotGameAuthoring` | `YamaLanguageProfileTests` | `static void TestR21SystemLanguagesAreRetainedButNotGameAuthoring()` | `YamaEngine.Tests/YamaLanguageProfileTests.cs` | 95 |
| `TestR22AllTemplateDeclarationsParse` | `YamaScriptBindingTests` | `static void TestR22AllTemplateDeclarationsParse()` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 139 |
| `TestR22BadLifecycleHookIsRejected` | `YamaScriptBindingTests` | `static void TestR22BadLifecycleHookIsRejected()` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 209 |
| `TestR22CreateBindingReallyRestoresAbi` | `YamaScriptBindingTests` | `static void TestR22CreateBindingReallyRestoresAbi()` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 219 |
| `TestR22ExampleDeclarationParsesStrictly` | `YamaScriptBindingTests` | `static void TestR22ExampleDeclarationParsesStrictly()` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 124 |
| `TestR22IllegalKindIsRejected` | `YamaScriptBindingTests` | `static void TestR22IllegalKindIsRejected()` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 183 |
| `TestR22LanguageProfileDeclaresHonestScriptBinding` | `YamaScriptBindingTests` | `static void TestR22LanguageProfileDeclaresHonestScriptBinding()` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 104 |
| `TestR22NineConfigDigestsAndSpecDocNoLongerStale` | `YamaScriptBindingTests` | `static void TestR22NineConfigDigestsAndSpecDocNoLongerStale()` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 266 |
| `TestR22ProjectContractsPointAtScriptFolder` | `YamaScriptBindingTests` | `static void TestR22ProjectContractsPointAtScriptFolder()` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 152 |
| `TestR22SchemaDeclaresStrictBindingContract` | `YamaScriptBindingTests` | `static void TestR22SchemaDeclaresStrictBindingContract()` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 77 |
| `TestR22SignalsAndLifecycleDoNotFakeWiring` | `YamaScriptBindingTests` | `static void TestR22SignalsAndLifecycleDoNotFakeWiring()` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 250 |
| `TestR22UnregisteredTypeIsFailClosed` | `YamaScriptBindingTests` | `static void TestR22UnregisteredTypeIsFailClosed()` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 238 |
| `TestR22VariantValuesRoundTripExactly` | `YamaScriptBindingTests` | `static void TestR22VariantValuesRoundTripExactly()` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 168 |
| `TestR22WrongValueTypeIsRejected` | `YamaScriptBindingTests` | `static void TestR22WrongValueTypeIsRejected()` | `YamaEngine.Tests/YamaScriptBindingTests.cs` | 197 |
| `TestR23AllTemplateDeclarationsTargetRealSceneObjects` | `YamaScriptBindingLoaderTests` | `static void TestR23AllTemplateDeclarationsTargetRealSceneObjects()` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 95 |
| `TestR23DeclarationParserIsStrictOnTarget` | `YamaScriptBindingLoaderTests` | `static void TestR23DeclarationParserIsStrictOnTarget()` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 143 |
| `TestR23DeclarationParserRejectsExtraTypedValueField` | `YamaScriptBindingLoaderTests` | `static void TestR23DeclarationParserRejectsExtraTypedValueField()` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 172 |
| `TestR23DeclarationParserRejectsUnknownTopLevelField` | `YamaScriptBindingLoaderTests` | `static void TestR23DeclarationParserRejectsUnknownTopLevelField()` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 162 |
| `TestR23LanguageProfileDeclaresYscriptAndRuntimeLoader` | `YamaScriptBindingLoaderTests` | `static void TestR23LanguageProfileDeclaresYscriptAndRuntimeLoader()` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 79 |
| `TestR23LoaderIsFailClosedOnMalformedDeclaration` | `YamaScriptBindingLoaderTests` | `static void TestR23LoaderIsFailClosedOnMalformedDeclaration()` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 228 |
| `TestR23LoaderIsFailClosedOnUnregisteredType` | `YamaScriptBindingLoaderTests` | `static void TestR23LoaderIsFailClosedOnUnregisteredType()` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 204 |
| `TestR23LoaderIsFailClosedOnUnresolvedNode` | `YamaScriptBindingLoaderTests` | `static void TestR23LoaderIsFailClosedOnUnresolvedNode()` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 217 |
| `TestR23LoaderLoadsRealProjectDeclarations` | `YamaScriptBindingLoaderTests` | `static void TestR23LoaderLoadsRealProjectDeclarations()` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 182 |
| `TestR23LoaderRegistersOnlyRealLifecycleImplementations` | `YamaScriptBindingLoaderTests` | `static void TestR23LoaderRegistersOnlyRealLifecycleImplementations()` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 249 |
| `TestR23LoaderRejectsMissingOrEmptyScriptsFolder` | `YamaScriptBindingLoaderTests` | `static void TestR23LoaderRejectsMissingOrEmptyScriptsFolder()` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 275 |
| `TestR23NineDigestsAndProjectEntryPoint` | `YamaScriptBindingLoaderTests` | `static void TestR23NineDigestsAndProjectEntryPoint()` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 297 |
| `TestR23NoLegacyYamaDeclarationsRemain` | `YamaScriptBindingLoaderTests` | `static void TestR23NoLegacyYamaDeclarationsRemain()` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 119 |
| `TestR23SchemaRequiresTargetAndSingleExtension` | `YamaScriptBindingLoaderTests` | `static void TestR23SchemaRequiresTargetAndSingleExtension()` | `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 61 |
| `TestR24ConditionalFrameBreakpoint` | `YamaScriptHostTests` | `static void TestR24ConditionalFrameBreakpoint()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 218 |
| `TestR24ContractsAndDocsDeclareHonestBoundary` | `YamaScriptHostTests` | `static void TestR24ContractsAndDocsDeclareHonestBoundary()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 260 |
| `TestR24DebugContinueResumesFrameDrive` | `YamaScriptHostTests` | `static void TestR24DebugContinueResumesFrameDrive()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 161 |
| `TestR24DetachClearsStateAndStopsDrive` | `YamaScriptHostTests` | `static void TestR24DetachClearsStateAndStopsDrive()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 246 |
| `TestR24EngineSystemsExposesScriptHost` | `YamaScriptHostTests` | `static void TestR24EngineSystemsExposesScriptHost()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 65 |
| `TestR24FrameBreakpointExposesLocalsAndCallStack` | `YamaScriptHostTests` | `static void TestR24FrameBreakpointExposesLocalsAndCallStack()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 195 |
| `TestR24FrameBreakpointStopsFrameDrive` | `YamaScriptHostTests` | `static void TestR24FrameBreakpointStopsFrameDrive()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 138 |
| `TestR24HitCountBreakpointFiresOnSecondFrame` | `YamaScriptHostTests` | `static void TestR24HitCountBreakpointFiresOnSecondFrame()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 179 |
| `TestR24HostAttachDrivesProcessAndPhysics` | `YamaScriptHostTests` | `static void TestR24HostAttachDrivesProcessAndPhysics()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 77 |
| `TestR24HostRejectsUncleanLoadResult` | `YamaScriptHostTests` | `static void TestR24HostRejectsUncleanLoadResult()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 119 |
| `TestR24HostSkipsScriptsWhenEngineIsPaused` | `YamaScriptHostTests` | `static void TestR24HostSkipsScriptsWhenEngineIsPaused()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 102 |
| `TestR24LifecycleExceptionIsIsolatedAndExposed` | `YamaScriptHostTests` | `static void TestR24LifecycleExceptionIsIsolatedAndExposed()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 232 |
| `TestR25BreakpointFreezesPhysicsClock` | `YamaScriptHostTests` | `static void TestR25BreakpointFreezesPhysicsClock()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 309 |
| `TestR25ConstructorRejectsInvalidConfiguration` | `FixedStepClockTests` | `static void TestR25ConstructorRejectsInvalidConfiguration()` | `YamaEngine.Tests/FixedStepClockTests.cs` | 98 |
| `TestR25ContractsDeclareSchedulingOnlyBoundary` | `YamaScriptHostTests` | `static void TestR25ContractsDeclareSchedulingOnlyBoundary()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 367 |
| `TestR25CustomStepAndMaxAreHonored` | `FixedStepClockTests` | `static void TestR25CustomStepAndMaxAreHonored()` | `YamaEngine.Tests/FixedStepClockTests.cs` | 85 |
| `TestR25DefaultConfigurationIsOneSixtiethAtEightSteps` | `FixedStepClockTests` | `static void TestR25DefaultConfigurationIsOneSixtiethAtEightSteps()` | `YamaEngine.Tests/FixedStepClockTests.cs` | 18 |
| `TestR25EnginePauseDoesNotAdvancePhysicsClock` | `YamaScriptHostTests` | `static void TestR25EnginePauseDoesNotAdvancePhysicsClock()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 326 |
| `TestR25EveryPhysicsStepReceivesConstantDelta` | `YamaScriptHostTests` | `static void TestR25EveryPhysicsStepReceivesConstantDelta()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 339 |
| `TestR25ExactStepLeavesNoAccumulatedTime` | `FixedStepClockTests` | `static void TestR25ExactStepLeavesNoAccumulatedTime()` | `YamaEngine.Tests/FixedStepClockTests.cs` | 51 |
| `TestR25FrameShorterThanStepProducesZeroSteps` | `FixedStepClockTests` | `static void TestR25FrameShorterThanStepProducesZeroSteps()` | `YamaEngine.Tests/FixedStepClockTests.cs` | 29 |
| `TestR25IllegalDeltaIsRejectedWithoutStateChange` | `FixedStepClockTests` | `static void TestR25IllegalDeltaIsRejectedWithoutStateChange()` | `YamaEngine.Tests/FixedStepClockTests.cs` | 71 |
| `TestR25LongHitchIsClampedAndDroppedTimeIsObservable` | `FixedStepClockTests` | `static void TestR25LongHitchIsClampedAndDroppedTimeIsObservable()` | `YamaEngine.Tests/FixedStepClockTests.cs` | 59 |
| `TestR25MaxStepsClampIsExposedThroughHost` | `YamaScriptHostTests` | `static void TestR25MaxStepsClampIsExposedThroughHost()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 354 |
| `TestR25PhysicsUsesFixedStepNotOnePerFrame` | `YamaScriptHostTests` | `static void TestR25PhysicsUsesFixedStepNotOnePerFrame()` | `YamaEngine.Tests/YamaScriptHostTests.cs` | 293 |
| `TestR25ResetClearsEveryObservableCounter` | `FixedStepClockTests` | `static void TestR25ResetClearsEveryObservableCounter()` | `YamaEngine.Tests/FixedStepClockTests.cs` | 114 |
| `TestR25SixtyExactFramesProduceSixtyStepsWithoutDrift` | `FixedStepClockTests` | `static void TestR25SixtyExactFramesProduceSixtyStepsWithoutDrift()` | `YamaEngine.Tests/FixedStepClockTests.cs` | 127 |
| `TestR25TwoShortFramesProduceExactlyOneStep` | `FixedStepClockTests` | `static void TestR25TwoShortFramesProduceExactlyOneStep()` | `YamaEngine.Tests/FixedStepClockTests.cs` | 38 |
| `TestR26AdapterContinueAndStackTrace` | `DebugTransportTests` | `static void TestR26AdapterContinueAndStackTrace()` | `YamaEngine.Tests/DebugTransportTests.cs` | 122 |
| `TestR26AdapterEvaluateAndExceptionFilters` | `DebugTransportTests` | `static void TestR26AdapterEvaluateAndExceptionFilters()` | `YamaEngine.Tests/DebugTransportTests.cs` | 146 |
| `TestR26AdapterSetBreakpointsDrivesRealSession` | `DebugTransportTests` | `static void TestR26AdapterSetBreakpointsDrivesRealSession()` | `YamaEngine.Tests/DebugTransportTests.cs` | 99 |
| `TestR26BreakpointHitPushesFrameStateIntoViewModel` | `DebugSessionUiTests` | `static void TestR26BreakpointHitPushesFrameStateIntoViewModel()` | `YamaEngine.Tests/DebugSessionUiTests.cs` | 50 |
| `TestR26ContinueClearsStaleHitSnapshot` | `DebugSessionUiTests` | `static void TestR26ContinueClearsStaleHitSnapshot()` | `YamaEngine.Tests/DebugSessionUiTests.cs` | 68 |
| `TestR26DebugBreakpointLinesFollowSession` | `DebugSessionUiTests` | `static void TestR26DebugBreakpointLinesFollowSession()` | `YamaEngine.Tests/DebugSessionUiTests.cs` | 138 |
| `TestR26DisposeUnsubscribes` | `DebugSessionUiTests` | `static void TestR26DisposeUnsubscribes()` | `YamaEngine.Tests/DebugSessionUiTests.cs` | 130 |
| `TestR26FrameChannelCarriesMultipleFramesInOrder` | `DebugTransportTests` | `static void TestR26FrameChannelCarriesMultipleFramesInOrder()` | `YamaEngine.Tests/DebugTransportTests.cs` | 80 |
| `TestR26FrameCodecCleanEofAndTruncatedBody` | `DebugTransportTests` | `static void TestR26FrameCodecCleanEofAndTruncatedBody()` | `YamaEngine.Tests/DebugTransportTests.cs` | 71 |
| `TestR26FrameCodecRejectsMissingHeader` | `DebugTransportTests` | `static void TestR26FrameCodecRejectsMissingHeader()` | `YamaEngine.Tests/DebugTransportTests.cs` | 54 |
| `TestR26FrameCodecRejectsNonIntegerAndOversized` | `DebugTransportTests` | `static void TestR26FrameCodecRejectsNonIntegerAndOversized()` | `YamaEngine.Tests/DebugTransportTests.cs` | 61 |
| `TestR26FrameCodecRoundtrip` | `DebugTransportTests` | `static void TestR26FrameCodecRoundtrip()` | `YamaEngine.Tests/DebugTransportTests.cs` | 30 |
| `TestR26FrameCodecUsesUtf8ByteLength` | `DebugTransportTests` | `static void TestR26FrameCodecUsesUtf8ByteLength()` | `YamaEngine.Tests/DebugTransportTests.cs` | 42 |
| `TestR26FullDapLoopOverStreamChannelAndUnknownCommand` | `DebugTransportTests` | `static void TestR26FullDapLoopOverStreamChannelAndUnknownCommand()` | `YamaEngine.Tests/DebugTransportTests.cs` | 167 |
| `TestR26PropertyChangedFiresForDebugBindings` | `DebugSessionUiTests` | `static void TestR26PropertyChangedFiresForDebugBindings()` | `YamaEngine.Tests/DebugSessionUiTests.cs` | 83 |
| `TestR26RebindingSessionUnsubscribesOldOne` | `DebugSessionUiTests` | `static void TestR26RebindingSessionUnsubscribesOldOne()` | `YamaEngine.Tests/DebugSessionUiTests.cs` | 97 |
| `TestR26StopDebugUnsubscribes` | `DebugSessionUiTests` | `static void TestR26StopDebugUnsubscribes()` | `YamaEngine.Tests/DebugSessionUiTests.cs` | 116 |
| `TestR26ViewModelStartsWithNoSubscription` | `DebugSessionUiTests` | `static void TestR26ViewModelStartsWithNoSubscription()` | `YamaEngine.Tests/DebugSessionUiTests.cs` | 37 |
| `TestR27EditorEngineAdapterOfflineFallback` | `RemoteInspectorTests` | `static void TestR27EditorEngineAdapterOfflineFallback()` | `YamaEngine.Tests/RemoteInspectorTests.cs` | 190 |
| `TestR27InspectNodeDispatchReturnsProperties` | `RemoteInspectorTests` | `static void TestR27InspectNodeDispatchReturnsProperties()` | `YamaEngine.Tests/RemoteInspectorTests.cs` | 79 |
| `TestR27InspectorStoreRegistersAndSnapshots` | `RemoteInspectorTests` | `static void TestR27InspectorStoreRegistersAndSnapshots()` | `YamaEngine.Tests/RemoteInspectorTests.cs` | 37 |
| `TestR27NamedPipeHostCreatesRealStreams` | `RemoteInspectorTests` | `static void TestR27NamedPipeHostCreatesRealStreams()` | `YamaEngine.Tests/RemoteInspectorTests.cs` | 205 |
| `TestR27ServeOneOverFrameChannelRoundtrip` | `RemoteInspectorTests` | `static void TestR27ServeOneOverFrameChannelRoundtrip()` | `YamaEngine.Tests/RemoteInspectorTests.cs` | 160 |
| `TestR27SetPropertyDispatchReportsNotPersisted` | `RemoteInspectorTests` | `static void TestR27SetPropertyDispatchReportsNotPersisted()` | `YamaEngine.Tests/RemoteInspectorTests.cs` | 106 |
| `TestR27SetPropertyMutatesMemoryButNeverPersists` | `RemoteInspectorTests` | `static void TestR27SetPropertyMutatesMemoryButNeverPersists()` | `YamaEngine.Tests/RemoteInspectorTests.cs` | 53 |
| `TestR27SetPropertyOnMissingNodeFailsExplicitly` | `RemoteInspectorTests` | `static void TestR27SetPropertyOnMissingNodeFailsExplicitly()` | `YamaEngine.Tests/RemoteInspectorTests.cs` | 66 |
| `TestR27UnknownTypeAndMalformedJsonFailClosed` | `RemoteInspectorTests` | `static void TestR27UnknownTypeAndMalformedJsonFailClosed()` | `YamaEngine.Tests/RemoteInspectorTests.cs` | 123 |
| `TestR27WatchAndPauseAndLocalsDispatch` | `RemoteInspectorTests` | `static void TestR27WatchAndPauseAndLocalsDispatch()` | `YamaEngine.Tests/RemoteInspectorTests.cs` | 138 |
| `TestR28AdapterCaptureApplyRoundtripOnRealController` | `CameraSyncTests` | `static void TestR28AdapterCaptureApplyRoundtripOnRealController()` | `YamaEngine.Tests/CameraSyncTests.cs` | 220 |
| `TestR28AdapterOfflineFallbackDoesNotLie` | `CameraSyncTests` | `static void TestR28AdapterOfflineFallbackDoesNotLie()` | `YamaEngine.Tests/CameraSyncTests.cs` | 240 |
| `TestR28EndpointFrameLoopRoundtrip` | `CameraSyncTests` | `static void TestR28EndpointFrameLoopRoundtrip()` | `YamaEngine.Tests/CameraSyncTests.cs` | 150 |
| `TestR28EndpointSendPoseHelperAndFailClosed` | `CameraSyncTests` | `static void TestR28EndpointSendPoseHelperAndFailClosed()` | `YamaEngine.Tests/CameraSyncTests.cs` | 189 |
| `TestR28LinkPushLocalAssignsRevisionAndOutbound` | `CameraSyncTests` | `static void TestR28LinkPushLocalAssignsRevisionAndOutbound()` | `YamaEngine.Tests/CameraSyncTests.cs` | 69 |
| `TestR28LinkStateSnapshotRestoresBitExact` | `CameraSyncTests` | `static void TestR28LinkStateSnapshotRestoresBitExact()` | `YamaEngine.Tests/CameraSyncTests.cs` | 127 |
| `TestR28PoseFromJsonRejectsMissingFields` | `CameraSyncTests` | `static void TestR28PoseFromJsonRejectsMissingFields()` | `YamaEngine.Tests/CameraSyncTests.cs` | 57 |
| `TestR28PoseJsonRoundtripIsBitExact` | `CameraSyncTests` | `static void TestR28PoseJsonRoundtripIsBitExact()` | `YamaEngine.Tests/CameraSyncTests.cs` | 41 |
| `TestR28RemoteApplyNeverEchoesBack` | `CameraSyncTests` | `static void TestR28RemoteApplyNeverEchoesBack()` | `YamaEngine.Tests/CameraSyncTests.cs` | 85 |
| `TestR28SameRevisionDivergenceIsExplicitConflict` | `CameraSyncTests` | `static void TestR28SameRevisionDivergenceIsExplicitConflict()` | `YamaEngine.Tests/CameraSyncTests.cs` | 107 |
| `TestR29FactoryRejectsEmptyEndpointAndIsDeterministic` | `HostSessionTests` | `static void TestR29FactoryRejectsEmptyEndpointAndIsDeterministic()` | `YamaEngine.Tests/HostSessionTests.cs` | 158 |
| `TestR29HostResponsesAreWellFormed` | `HostSessionTests` | `static void TestR29HostResponsesAreWellFormed()` | `YamaEngine.Tests/HostSessionTests.cs` | 172 |
| `TestR29IllegalTransitionIsFailClosed` | `HostSessionTests` | `static void TestR29IllegalTransitionIsFailClosed()` | `YamaEngine.Tests/HostSessionTests.cs` | 54 |
| `TestR29PausedFreezesDispatchButObservable` | `HostSessionTests` | `static void TestR29PausedFreezesDispatchButObservable()` | `YamaEngine.Tests/HostSessionTests.cs` | 104 |
| `TestR29SnapshotRestoreIsBitExact` | `HostSessionTests` | `static void TestR29SnapshotRestoreIsBitExact()` | `YamaEngine.Tests/HostSessionTests.cs` | 133 |
| `TestR29StartCreatesThreeChannelsAndRuns` | `HostSessionTests` | `static void TestR29StartCreatesThreeChannelsAndRuns()` | `YamaEngine.Tests/HostSessionTests.cs` | 40 |
| `TestR29StopAndResetLifecycle` | `HostSessionTests` | `static void TestR29StopAndResetLifecycle()` | `YamaEngine.Tests/HostSessionTests.cs` | 121 |
| `TestR29TickDispatchesDapInspectorCameraInPriority` | `HostSessionTests` | `static void TestR29TickDispatchesDapInspectorCameraInPriority()` | `YamaEngine.Tests/HostSessionTests.cs` | 73 |
| `TestR29ViewModelAggregatesCameraInspectorAndExportsJson` | `DebugViewModelTests` | `static void TestR29ViewModelAggregatesCameraInspectorAndExportsJson()` | `YamaEngine.Tests/DebugViewModelTests.cs` | 51 |
| `TestR29ViewModelRaisesPropertyChangedOnHostRefresh` | `DebugViewModelTests` | `static void TestR29ViewModelRaisesPropertyChangedOnHostRefresh()` | `YamaEngine.Tests/DebugViewModelTests.cs` | 21 |
| `TestR29ViewModelSubscribesDebugStateAndBreakpoint` | `DebugViewModelTests` | `static void TestR29ViewModelSubscribesDebugStateAndBreakpoint()` | `YamaEngine.Tests/DebugViewModelTests.cs` | 36 |
| `TestR29ViewModelUnsubscribeStopsUpdates` | `DebugViewModelTests` | `static void TestR29ViewModelUnsubscribeStopsUpdates()` | `YamaEngine.Tests/DebugViewModelTests.cs` | 75 |
| `TestR3ArrheniusMonotonicAndConservation` | `RealityPhysicsThirdTests` | `static void TestR3ArrheniusMonotonicAndConservation()` | `YamaEngine.Tests/RealityPhysicsThirdTests.cs` | 184 |
| `TestR3FixedClockStepsAndAlpha` | `RealityPhysicsThirdTests` | `static void TestR3FixedClockStepsAndAlpha()` | `YamaEngine.Tests/RealityPhysicsThirdTests.cs` | 220 |
| `TestR3FluidRigidBoundaryProjection` | `RealityPhysicsThirdTests` | `static void TestR3FluidRigidBoundaryProjection()` | `YamaEngine.Tests/RealityPhysicsThirdTests.cs` | 128 |
| `TestR3FluidRigidSurfaceVelocity` | `RealityPhysicsThirdTests` | `static void TestR3FluidRigidSurfaceVelocity()` | `YamaEngine.Tests/RealityPhysicsThirdTests.cs` | 112 |
| `TestR3IslandSplitAndSleep` | `RealityPhysicsThirdTests` | `static void TestR3IslandSplitAndSleep()` | `YamaEngine.Tests/RealityPhysicsThirdTests.cs` | 146 |
| `TestR3Mat3InverseRoundTrip` | `RealityPhysicsThirdTests` | `static void TestR3Mat3InverseRoundTrip()` | `YamaEngine.Tests/RealityPhysicsThirdTests.cs` | 19 |
| `TestR3PolarExtractionRotation` | `RealityPhysicsThirdTests` | `static void TestR3PolarExtractionRotation()` | `YamaEngine.Tests/RealityPhysicsThirdTests.cs` | 29 |
| `TestR3ReactionBalancing` | `RealityPhysicsThirdTests` | `static void TestR3ReactionBalancing()` | `YamaEngine.Tests/RealityPhysicsThirdTests.cs` | 160 |
| `TestR3SatOverlapDepthAndNormal` | `RealityPhysicsThirdTests` | `static void TestR3SatOverlapDepthAndNormal()` | `YamaEngine.Tests/RealityPhysicsThirdTests.cs` | 91 |
| `TestR3SatRotatedBoxUsesCrossAxes` | `RealityPhysicsThirdTests` | `static void TestR3SatRotatedBoxUsesCrossAxes()` | `YamaEngine.Tests/RealityPhysicsThirdTests.cs` | 101 |
| `TestR3SatSeparatedBoxes` | `RealityPhysicsThirdTests` | `static void TestR3SatSeparatedBoxes()` | `YamaEngine.Tests/RealityPhysicsThirdTests.cs` | 83 |
| `TestR3ShapeMatchPureTranslation` | `RealityPhysicsThirdTests` | `static void TestR3ShapeMatchPureTranslation()` | `YamaEngine.Tests/RealityPhysicsThirdTests.cs` | 46 |
| `TestR3ShapeMatchRecoversRotation` | `RealityPhysicsThirdTests` | `static void TestR3ShapeMatchRecoversRotation()` | `YamaEngine.Tests/RealityPhysicsThirdTests.cs` | 61 |
| `TestR3WorldFixedStepAndCovarianceParity` | `RealityPhysicsThirdTests` | `static void TestR3WorldFixedStepAndCovarianceParity()` | `YamaEngine.Tests/RealityPhysicsThirdTests.cs` | 234 |
| `TestR4BallJointPositionProjection` | `RealityPhysicsFourthTests` | `static void TestR4BallJointPositionProjection()` | `YamaEngine.Tests/RealityPhysicsFourthTests.cs` | 174 |
| `TestR4CombustionScenarioIsConservativeAndDeterministic` | `RealityPhysicsFourthTests` | `static void TestR4CombustionScenarioIsConservativeAndDeterministic()` | `YamaEngine.Tests/RealityPhysicsFourthTests.cs` | 269 |
| `TestR4ContactConservesTotalMomenta` | `RealityPhysicsFourthTests` | `static void TestR4ContactConservesTotalMomenta()` | `YamaEngine.Tests/RealityPhysicsFourthTests.cs` | 66 |
| `TestR4ContactInelasticStopsApproach` | `RealityPhysicsFourthTests` | `static void TestR4ContactInelasticStopsApproach()` | `YamaEngine.Tests/RealityPhysicsFourthTests.cs` | 47 |
| `TestR4ContactRestitutionBounces` | `RealityPhysicsFourthTests` | `static void TestR4ContactRestitutionBounces()` | `YamaEngine.Tests/RealityPhysicsFourthTests.cs` | 26 |
| `TestR4FrictionConeProjection` | `RealityPhysicsFourthTests` | `static void TestR4FrictionConeProjection()` | `YamaEngine.Tests/RealityPhysicsFourthTests.cs` | 93 |
| `TestR4HingeLocksTransverseAngularVelocity` | `RealityPhysicsFourthTests` | `static void TestR4HingeLocksTransverseAngularVelocity()` | `YamaEngine.Tests/RealityPhysicsFourthTests.cs` | 214 |
| `TestR4NoFuelScenarioDoesNotHeat` | `RealityPhysicsFourthTests` | `static void TestR4NoFuelScenarioDoesNotHeat()` | `YamaEngine.Tests/RealityPhysicsFourthTests.cs` | 292 |
| `TestR4PositionCorrectionDoesNotInjectEnergy` | `RealityPhysicsFourthTests` | `static void TestR4PositionCorrectionDoesNotInjectEnergy()` | `YamaEngine.Tests/RealityPhysicsFourthTests.cs` | 156 |
| `TestR4RollbackChecksumAndRewind` | `RealityPhysicsFourthTests` | `static void TestR4RollbackChecksumAndRewind()` | `YamaEngine.Tests/RealityPhysicsFourthTests.cs` | 302 |
| `TestR4SliderKeepsAxialFreedom` | `RealityPhysicsFourthTests` | `static void TestR4SliderKeepsAxialFreedom()` | `YamaEngine.Tests/RealityPhysicsFourthTests.cs` | 192 |
| `TestR4VolumeConstraintRecoversVolume` | `RealityPhysicsFourthTests` | `static void TestR4VolumeConstraintRecoversVolume()` | `YamaEngine.Tests/RealityPhysicsFourthTests.cs` | 250 |
| `TestR4VolumeGradientsSumToZero` | `RealityPhysicsFourthTests` | `static void TestR4VolumeGradientsSumToZero()` | `YamaEngine.Tests/RealityPhysicsFourthTests.cs` | 237 |
| `TestR4WarmStartAppliesCachedImpulse` | `RealityPhysicsFourthTests` | `static void TestR4WarmStartAppliesCachedImpulse()` | `YamaEngine.Tests/RealityPhysicsFourthTests.cs` | 116 |
| `TestR5AabbEnclosesRotatedObbVertices` | `RealityPhysicsFifthTests` | `static void TestR5AabbEnclosesRotatedObbVertices()` | `YamaEngine.Tests/RealityPhysicsFifthTests.cs` | 35 |
| `TestR5AabbFromAxisAlignedObb` | `RealityPhysicsFifthTests` | `static void TestR5AabbFromAxisAlignedObb()` | `YamaEngine.Tests/RealityPhysicsFifthTests.cs` | 26 |
| `TestR5CcdSweepReportsApproach` | `RealityPhysicsFifthTests` | `static void TestR5CcdSweepReportsApproach()` | `YamaEngine.Tests/RealityPhysicsFifthTests.cs` | 166 |
| `TestR5ManifoldIsDeterministic` | `RealityPhysicsFifthTests` | `static void TestR5ManifoldIsDeterministic()` | `YamaEngine.Tests/RealityPhysicsFifthTests.cs` | 115 |
| `TestR5ManifoldPointCountIsBounded` | `RealityPhysicsFifthTests` | `static void TestR5ManifoldPointCountIsBounded()` | `YamaEngine.Tests/RealityPhysicsFifthTests.cs` | 85 |
| `TestR5ManifoldPointsNearContactPlane` | `RealityPhysicsFifthTests` | `static void TestR5ManifoldPointsNearContactPlane()` | `YamaEngine.Tests/RealityPhysicsFifthTests.cs` | 98 |
| `TestR5NarrowPhaseGeneratesContacts` | `RealityPhysicsFifthTests` | `static void TestR5NarrowPhaseGeneratesContacts()` | `YamaEngine.Tests/RealityPhysicsFifthTests.cs` | 128 |
| `TestR5NarrowPhaseNoHitYieldsNoContacts` | `RealityPhysicsFifthTests` | `static void TestR5NarrowPhaseNoHitYieldsNoContacts()` | `YamaEngine.Tests/RealityPhysicsFifthTests.cs` | 150 |
| `TestR5PipelineConservesTotalMomenta` | `RealityPhysicsFifthTests` | `static void TestR5PipelineConservesTotalMomenta()` | `YamaEngine.Tests/RealityPhysicsFifthTests.cs` | 199 |
| `TestR5PipelineDeterministicAndRollbackReplay` | `RealityPhysicsFifthTests` | `static void TestR5PipelineDeterministicAndRollbackReplay()` | `YamaEngine.Tests/RealityPhysicsFifthTests.cs` | 227 |
| `TestR5PipelineFixedStepsAdvanceTick` | `RealityPhysicsFifthTests` | `static void TestR5PipelineFixedStepsAdvanceTick()` | `YamaEngine.Tests/RealityPhysicsFifthTests.cs` | 185 |
| `TestR5SapFindsOverlappingPairs` | `RealityPhysicsFifthTests` | `static void TestR5SapFindsOverlappingPairs()` | `YamaEngine.Tests/RealityPhysicsFifthTests.cs` | 46 |
| `TestR5SapNoFalsePositiveWhenSeparated` | `RealityPhysicsFifthTests` | `static void TestR5SapNoFalsePositiveWhenSeparated()` | `YamaEngine.Tests/RealityPhysicsFifthTests.cs` | 59 |
| `TestR5SapOrderIsDeterministic` | `RealityPhysicsFifthTests` | `static void TestR5SapOrderIsDeterministic()` | `YamaEngine.Tests/RealityPhysicsFifthTests.cs` | 70 |
| `TestR6ConventionalStepMissesTunneling` | `RealityPhysicsSixthTests` | `static void TestR6ConventionalStepMissesTunneling()` | `YamaEngine.Tests/RealityPhysicsSixthTests.cs` | 90 |
| `TestR6StepDispatchesToToiWhenEnabled` | `RealityPhysicsSixthTests` | `static void TestR6StepDispatchesToToiWhenEnabled()` | `YamaEngine.Tests/RealityPhysicsSixthTests.cs` | 248 |
| `TestR6SweptToiHeadOnApproach` | `RealityPhysicsSixthTests` | `static void TestR6SweptToiHeadOnApproach()` | `YamaEngine.Tests/RealityPhysicsSixthTests.cs` | 30 |
| `TestR6SweptToiIsDeterministic` | `RealityPhysicsSixthTests` | `static void TestR6SweptToiIsDeterministic()` | `YamaEngine.Tests/RealityPhysicsSixthTests.cs` | 73 |
| `TestR6SweptToiLateralMiss` | `RealityPhysicsSixthTests` | `static void TestR6SweptToiLateralMiss()` | `YamaEngine.Tests/RealityPhysicsSixthTests.cs` | 52 |
| `TestR6SweptToiRotatedBoxUsesCrossAxes` | `RealityPhysicsSixthTests` | `static void TestR6SweptToiRotatedBoxUsesCrossAxes()` | `YamaEngine.Tests/RealityPhysicsSixthTests.cs` | 61 |
| `TestR6SweptToiSeparatedReturnsMinusOne` | `RealityPhysicsSixthTests` | `static void TestR6SweptToiSeparatedReturnsMinusOne()` | `YamaEngine.Tests/RealityPhysicsSixthTests.cs` | 40 |
| `TestR6ToiRollbackReplay` | `RealityPhysicsSixthTests` | `static void TestR6ToiRollbackReplay()` | `YamaEngine.Tests/RealityPhysicsSixthTests.cs` | 221 |
| `TestR6ToiStepCapturesTunneling` | `RealityPhysicsSixthTests` | `static void TestR6ToiStepCapturesTunneling()` | `YamaEngine.Tests/RealityPhysicsSixthTests.cs` | 104 |
| `TestR6ToiStepConservesLinearMomentum` | `RealityPhysicsSixthTests` | `static void TestR6ToiStepConservesLinearMomentum()` | `YamaEngine.Tests/RealityPhysicsSixthTests.cs` | 119 |
| `TestR6ToiStepConservesTotalAngularMomentum` | `RealityPhysicsSixthTests` | `static void TestR6ToiStepConservesTotalAngularMomentum()` | `YamaEngine.Tests/RealityPhysicsSixthTests.cs` | 136 |
| `TestR6ToiStepDeterministicSnapshot` | `RealityPhysicsSixthTests` | `static void TestR6ToiStepDeterministicSnapshot()` | `YamaEngine.Tests/RealityPhysicsSixthTests.cs` | 199 |
| `TestR6ToiStepJointsStillSolved` | `RealityPhysicsSixthTests` | `static void TestR6ToiStepJointsStillSolved()` | `YamaEngine.Tests/RealityPhysicsSixthTests.cs` | 179 |
| `TestR6ToiSubstepCountIsBounded` | `RealityPhysicsSixthTests` | `static void TestR6ToiSubstepCountIsBounded()` | `YamaEngine.Tests/RealityPhysicsSixthTests.cs` | 163 |
| `TestR7AngularInflationNeverReportsLater` | `RealityPhysicsSeventhTests` | `static void TestR7AngularInflationNeverReportsLater()` | `YamaEngine.Tests/RealityPhysicsSeventhTests.cs` | 215 |
| `TestR7BvhFindsOverlappingPairs` | `RealityPhysicsSeventhTests` | `static void TestR7BvhFindsOverlappingPairs()` | `YamaEngine.Tests/RealityPhysicsSeventhTests.cs` | 29 |
| `TestR7BvhHeightIsLogarithmic` | `RealityPhysicsSeventhTests` | `static void TestR7BvhHeightIsLogarithmic()` | `YamaEngine.Tests/RealityPhysicsSeventhTests.cs` | 56 |
| `TestR7BvhIsDeterministic` | `RealityPhysicsSeventhTests` | `static void TestR7BvhIsDeterministic()` | `YamaEngine.Tests/RealityPhysicsSeventhTests.cs` | 72 |
| `TestR7BvhSeparatedYieldsNoPairs` | `RealityPhysicsSeventhTests` | `static void TestR7BvhSeparatedYieldsNoPairs()` | `YamaEngine.Tests/RealityPhysicsSeventhTests.cs` | 44 |
| `TestR7CompleteCombustionWithExcessOxidizer` | `RealityCombustionDistributedTests` | `static void TestR7CompleteCombustionWithExcessOxidizer()` | `ci/quarantine-tests/RealityCombustionDistributedTests.cs` | 79 |
| `TestR7DeterministicReplay` | `RealityCombustionDistributedTests` | `static void TestR7DeterministicReplay()` | `ci/quarantine-tests/RealityCombustionDistributedTests.cs` | 162 |
| `TestR7ElementInventoryConservedUnderBurn` | `RealityCombustionDistributedTests` | `static void TestR7ElementInventoryConservedUnderBurn()` | `ci/quarantine-tests/RealityCombustionDistributedTests.cs` | 59 |
| `TestR7FaceClippingIsDeterministic` | `RealityPhysicsSeventhTests` | `static void TestR7FaceClippingIsDeterministic()` | `YamaEngine.Tests/RealityPhysicsSeventhTests.cs` | 199 |
| `TestR7FaceClippingPointsInsideReferenceFace` | `RealityPhysicsSeventhTests` | `static void TestR7FaceClippingPointsInsideReferenceFace()` | `YamaEngine.Tests/RealityPhysicsSeventhTests.cs` | 186 |
| `TestR7FaceClippingProducesBoundedPoints` | `RealityPhysicsSeventhTests` | `static void TestR7FaceClippingProducesBoundedPoints()` | `YamaEngine.Tests/RealityPhysicsSeventhTests.cs` | 173 |
| `TestR7FlameFrontPropagatesFromIgnitionSource` | `RealityCombustionDistributedTests` | `static void TestR7FlameFrontPropagatesFromIgnitionSource()` | `ci/quarantine-tests/RealityCombustionDistributedTests.cs` | 139 |
| `TestR7NoFuelNoHeatReleased` | `RealityCombustionDistributedTests` | `static void TestR7NoFuelNoHeatReleased()` | `ci/quarantine-tests/RealityCombustionDistributedTests.cs` | 119 |
| `TestR7NoIgnitionNoReactionBelowIgnitionPoint` | `RealityCombustionDistributedTests` | `static void TestR7NoIgnitionNoReactionBelowIgnitionPoint()` | `ci/quarantine-tests/RealityCombustionDistributedTests.cs` | 179 |
| `TestR7NoOxidizerNoHeatReleased` | `RealityCombustionDistributedTests` | `static void TestR7NoOxidizerNoHeatReleased()` | `ci/quarantine-tests/RealityCombustionDistributedTests.cs` | 128 |
| `TestR7OverallReactionIsBalanced` | `RealityCombustionDistributedTests` | `static void TestR7OverallReactionIsBalanced()` | `ci/quarantine-tests/RealityCombustionDistributedTests.cs` | 191 |
| `TestR7OxidizerStarvedIncompleteCombustion` | `RealityCombustionDistributedTests` | `static void TestR7OxidizerStarvedIncompleteCombustion()` | `ci/quarantine-tests/RealityCombustionDistributedTests.cs` | 100 |
| `TestR7PipelineBvhSwitchReducesCcdPairs` | `RealityPhysicsSeventhTests` | `static void TestR7PipelineBvhSwitchReducesCcdPairs()` | `YamaEngine.Tests/RealityPhysicsSeventhTests.cs` | 232 |
| `TestR7PipelineFaceClippingSwitchChangesManifold` | `RealityPhysicsSeventhTests` | `static void TestR7PipelineFaceClippingSwitchChangesManifold()` | `YamaEngine.Tests/RealityPhysicsSeventhTests.cs` | 246 |
| `TestR7SweptBoxEnclosesWholeTrajectory` | `RealityPhysicsSeventhTests` | `static void TestR7SweptBoxEnclosesWholeTrajectory()` | `YamaEngine.Tests/RealityPhysicsSeventhTests.cs` | 91 |
| `TestR7SweptPairsCatchesTunnelingPair` | `RealityPhysicsSeventhTests` | `static void TestR7SweptPairsCatchesTunnelingPair()` | `YamaEngine.Tests/RealityPhysicsSeventhTests.cs` | 106 |
| `TestR7SweptPairsIsSupersetOfAllToiHits` | `RealityPhysicsSeventhTests` | `static void TestR7SweptPairsIsSupersetOfAllToiHits()` | `YamaEngine.Tests/RealityPhysicsSeventhTests.cs` | 127 |
| `TestR7SweptPairsMuchSmallerThanQuadratic` | `RealityPhysicsSeventhTests` | `static void TestR7SweptPairsMuchSmallerThanQuadratic()` | `YamaEngine.Tests/RealityPhysicsSeventhTests.cs` | 155 |
| `TestR8DefaultSwitchesKeepLegacyBehavior` | `RealityPhysicsEighthTests` | `static void TestR8DefaultSwitchesKeepLegacyBehavior()` | `YamaEngine.Tests/RealityPhysicsEighthTests.cs` | 234 |
| `TestR8DynamicTreeFindsOverlappingPairs` | `RealityPhysicsEighthTests` | `static void TestR8DynamicTreeFindsOverlappingPairs()` | `YamaEngine.Tests/RealityPhysicsEighthTests.cs` | 38 |
| `TestR8DynamicTreeHeightIsLogarithmic` | `RealityPhysicsEighthTests` | `static void TestR8DynamicTreeHeightIsLogarithmic()` | `YamaEngine.Tests/RealityPhysicsEighthTests.cs` | 63 |
| `TestR8DynamicTreeIsDeterministic` | `RealityPhysicsEighthTests` | `static void TestR8DynamicTreeIsDeterministic()` | `YamaEngine.Tests/RealityPhysicsEighthTests.cs` | 92 |
| `TestR8DynamicTreeMatchesStaticBvhParity` | `RealityPhysicsEighthTests` | `static void TestR8DynamicTreeMatchesStaticBvhParity()` | `YamaEngine.Tests/RealityPhysicsEighthTests.cs` | 77 |
| `TestR8DynamicTreePipelineMatchesSap` | `RealityPhysicsEighthTests` | `static void TestR8DynamicTreePipelineMatchesSap()` | `YamaEngine.Tests/RealityPhysicsEighthTests.cs` | 253 |
| `TestR8DynamicTreeRemoveAndReinsert` | `RealityPhysicsEighthTests` | `static void TestR8DynamicTreeRemoveAndReinsert()` | `YamaEngine.Tests/RealityPhysicsEighthTests.cs` | 127 |
| `TestR8DynamicTreeSeparatedYieldsNoPairs` | `RealityPhysicsEighthTests` | `static void TestR8DynamicTreeSeparatedYieldsNoPairs()` | `YamaEngine.Tests/RealityPhysicsEighthTests.cs` | 52 |
| `TestR8DynamicTreeUpdateReusesLeafWhenFatContains` | `RealityPhysicsEighthTests` | `static void TestR8DynamicTreeUpdateReusesLeafWhenFatContains()` | `YamaEngine.Tests/RealityPhysicsEighthTests.cs` | 105 |
| `TestR8FaceClippingIdsAreStableAndBounded` | `RealityPhysicsEighthTests` | `static void TestR8FaceClippingIdsAreStableAndBounded()` | `YamaEngine.Tests/RealityPhysicsEighthTests.cs` | 143 |
| `TestR8LegacySnapshotStillRestores` | `RealityPhysicsEighthTests` | `static void TestR8LegacySnapshotStillRestores()` | `YamaEngine.Tests/RealityPhysicsEighthTests.cs` | 215 |
| `TestR8PointWarmCachePersistsAcrossFrames` | `RealityPhysicsEighthTests` | `static void TestR8PointWarmCachePersistsAcrossFrames()` | `YamaEngine.Tests/RealityPhysicsEighthTests.cs` | 171 |
| `TestR8PointWarmExportImportIsDeterministic` | `RealityPhysicsEighthTests` | `static void TestR8PointWarmExportImportIsDeterministic()` | `YamaEngine.Tests/RealityPhysicsEighthTests.cs` | 196 |
| `TestR8PointWarmRollbackReplay` | `RealityPhysicsEighthTests` | `static void TestR8PointWarmRollbackReplay()` | `YamaEngine.Tests/RealityPhysicsEighthTests.cs` | 276 |
| `TestRVO_ClampToMaxSpeed` | `MassCrowdDepthTests` | `static void TestRVO_ClampToMaxSpeed()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 408 |
| `TestRVO_HeadOnAvoidance` | `MassCrowdDepthTests` | `static void TestRVO_HeadOnAvoidance()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 393 |
| `TestRVO_NoNeighbors` | `MassCrowdDepthTests` | `static void TestRVO_NoNeighbors()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 383 |
| `TestRVO_TwoNeighbors` | `MassCrowdDepthTests` | `static void TestRVO_TwoNeighbors()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 417 |
| `TestRallyActionDefaults` | `AIControllerDepthTests` | `static void TestRallyActionDefaults()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 319 |
| `TestRandomSelectorEventuallySucceeds` | `CelBehaviorTreeV2DepthTests` | `static void TestRandomSelectorEventuallySucceeds()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 283 |
| `TestRateEmissionAccumulator` | `VFXTests` | `static void TestRateEmissionAccumulator()` | `YamaEngine.Tests/VFXTests.cs` | 103 |
| `TestRayAABBStatic` | `EnhancedPerceptionDepthTests` | `static void TestRayAABBStatic()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 129 |
| `TestRayMarcherEscapesScreenAndHitsWall` | `RenderTests` | `static void TestRayMarcherEscapesScreenAndHitsWall()` | `YamaEngine.Tests/RenderTests.cs` | 755 |
| `TestRaycastAllCandidatesOnPath` | `BroadphaseTests` | `static void TestRaycastAllCandidatesOnPath()` | `YamaEngine.Tests/BroadphaseTests.cs` | 135 |
| `TestRaycastCrossesPoly` | `NavMeshQueryTests` | `static void TestRaycastCrossesPoly()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 139 |
| `TestRaycastHitCircle` | `CelPhysics2DDepthTests` | `static void TestRaycastHitCircle()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 237 |
| `TestRaycastHitsBoundary` | `NavMeshQueryTests` | `static void TestRaycastHitsBoundary()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 160 |
| `TestRaycastMiss` | `CelPhysics2DDepthTests` | `static void TestRaycastMiss()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 251 |
| `TestRaycastNearest` | `CelPhysics2DDepthTests` | `static void TestRaycastNearest()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 260 |
| `TestRayleighBlueScattersMore` | `AtmosphericScatteringDepthTests` | `static void TestRayleighBlueScattersMore()` | `YamaEngine.Tests/AtmosphericScatteringDepthTests.cs` | 18 |
| `TestRayleighOpticalDepthZeroHeight` | `AtmosphericScatteringDepthTests` | `static void TestRayleighOpticalDepthZeroHeight()` | `YamaEngine.Tests/AtmosphericScatteringDepthTests.cs` | 42 |
| `TestRayleighPhaseSymmetric` | `AtmosphericScatteringDepthTests` | `static void TestRayleighPhaseSymmetric()` | `YamaEngine.Tests/AtmosphericScatteringDepthTests.cs` | 30 |
| `TestRcContextDefaults` | `NavMeshBakingRealDepthTests` | `static void TestRcContextDefaults()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 143 |
| `TestRcContextDisableLog` | `NavMeshBakingRealDepthTests` | `static void TestRcContextDisableLog()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 154 |
| `TestRcContextLogLevels` | `NavMeshBakingRealDepthTests` | `static void TestRcContextLogLevels()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 161 |
| `TestRcContextProgress` | `NavMeshBakingRealDepthTests` | `static void TestRcContextProgress()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 177 |
| `TestRcContextStartStopTimer` | `NavMeshBakingRealDepthTests` | `static void TestRcContextStartStopTimer()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 188 |
| `TestRcLogLevelValues` | `NavMeshBakingRealDepthTests` | `static void TestRcLogLevelValues()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 201 |
| `TestRcMathBasicFuncs` | `NavMeshBakingRealDepthTests` | `static void TestRcMathBasicFuncs()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 37 |
| `TestRcMathConstants` | `NavMeshBakingRealDepthTests` | `static void TestRcMathConstants()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 24 |
| `TestReEnterResetsFrame` | `CelAnimStateMachine2DDepthTests` | `static void TestReEnterResetsFrame()` | `YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs` | 218 |
| `TestReSTIRLightTreeCdfSampling` | `RenderTests` | `static void TestReSTIRLightTreeCdfSampling()` | `YamaEngine.Tests/RenderTests.cs` | 626 |
| `TestReSTIRReservoirWeightAndAcceptance` | `RenderTests` | `static void TestReSTIRReservoirWeightAndAcceptance()` | `YamaEngine.Tests/RenderTests.cs` | 651 |
| `TestReSTIRTemporalReservoirRis` | `RenderTests` | `static void TestReSTIRTemporalReservoirRis()` | `YamaEngine.Tests/RenderTests.cs` | 599 |
| `TestReadArrayHugeCountClampedNoOom` | `NetworkDepthTests` | `static void TestReadArrayHugeCountClampedNoOom()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 84 |
| `TestReadBitsPackedOver32BitsThrows` | `NetworkDepthTests` | `static void TestReadBitsPackedOver32BitsThrows()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 157 |
| `TestReadBitsPackedOver5GroupsThrows` | `NetworkDepthTests` | `static void TestReadBitsPackedOver5GroupsThrows()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 171 |
| `TestReadBitsPackedValidZero` | `NetworkDepthTests` | `static void TestReadBitsPackedValidZero()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 147 |
| `TestReadBytesLengthPrefixExceedsRemainingThrows` | `NetworkDepthTests` | `static void TestReadBytesLengthPrefixExceedsRemainingThrows()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 53 |
| `TestReadBytesRawExceedsRemainingThrows` | `NetworkDepthTests` | `static void TestReadBytesRawExceedsRemainingThrows()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 342 |
| `TestReadBytesRawValidRoundTrip` | `NetworkDepthTests` | `static void TestReadBytesRawValidRoundTrip()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 352 |
| `TestReadBytesValidRoundTrip` | `NetworkDepthTests` | `static void TestReadBytesValidRoundTrip()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 68 |
| `TestReadCollectionNegativeCountReturnsEmpty` | `NetworkDepthTests` | `static void TestReadCollectionNegativeCountReturnsEmpty()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 132 |
| `TestReadDictionaryHugeCountClampedNoOom` | `NetworkDepthTests` | `static void TestReadDictionaryHugeCountClampedNoOom()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 116 |
| `TestReadListHugeCountClampedNoOom` | `NetworkDepthTests` | `static void TestReadListHugeCountClampedNoOom()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 101 |
| `TestReadRawBytesBadDestinationRangeThrows` | `NetworkDepthTests` | `static void TestReadRawBytesBadDestinationRangeThrows()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 364 |
| `TestReadRawBytesExceedsRemainingThrows` | `NetworkDepthTests` | `static void TestReadRawBytesExceedsRemainingThrows()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 375 |
| `TestReadStringLengthPrefixExceedsRemainingThrows` | `NetworkDepthTests` | `static void TestReadStringLengthPrefixExceedsRemainingThrows()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 28 |
| `TestReadStringValidRoundTrip` | `NetworkDepthTests` | `static void TestReadStringValidRoundTrip()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 44 |
| `TestReadbackOnCompletedRegistersOneShot` | `MovieRenderAndPngTests` | `static void TestReadbackOnCompletedRegistersOneShot()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 20 |
| `TestReadbackOnCompletedValidatesArgs` | `MovieRenderAndPngTests` | `static void TestReadbackOnCompletedValidatesArgs()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 29 |
| `TestReadbackResultToString` | `MovieRenderAndPngTests` | `static void TestReadbackResultToString()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 38 |
| `TestReadbackStatsResetAndAccumulate` | `MovieRenderAndPngTests` | `static void TestReadbackStatsResetAndAccumulate()` | `YamaEngine.Tests/MovieRenderAndPngTests.cs` | 47 |
| `TestRealityActiveSetEnabledStillConserves` | `NpcRuntimeDeepTests` | `static void TestRealityActiveSetEnabledStillConserves()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 296 |
| `TestRealityActiveSetOnlyMarksChangedCells` | `NpcRuntimeDeepTests` | `static void TestRealityActiveSetOnlyMarksChangedCells()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 258 |
| `TestRealityConservationLedgerClosed` | `RealityPhysicsTests` | `static void TestRealityConservationLedgerClosed()` | `YamaEngine.Tests/RealityPhysicsTests.cs` | 18 |
| `TestRealityFractureEnergyNonNegative` | `RealityPhysicsTests` | `static void TestRealityFractureEnergyNonNegative()` | `YamaEngine.Tests/RealityPhysicsTests.cs` | 108 |
| `TestRealityGasPressureRatioIsLinearInKelvin` | `NpcRuntimeDeepTests` | `static void TestRealityGasPressureRatioIsLinearInKelvin()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 187 |
| `TestRealityIdealGasStandardState` | `NpcRuntimeDeepTests` | `static void TestRealityIdealGasStandardState()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 178 |
| `TestRealityMassLedgerNetGasIsConsistent` | `NpcRuntimeRegression` | `static void TestRealityMassLedgerNetGasIsConsistent()` | `ci/quarantine-tests/NpcRuntimeRegression.cs` | 151 |
| `TestRealityNativeFallbackParity` | `RealityPhysicsTests` | `static void TestRealityNativeFallbackParity()` | `YamaEngine.Tests/RealityPhysicsTests.cs` | 123 |
| `TestRealityPbfDensityFiniteAndConverging` | `RealityPhysicsTests` | `static void TestRealityPbfDensityFiniteAndConverging()` | `YamaEngine.Tests/RealityPhysicsTests.cs` | 76 |
| `TestRealityReversibleEquilibriumKTrend` | `NpcRuntimeDeepTests` | `static void TestRealityReversibleEquilibriumKTrend()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 210 |
| `TestRealityReversibleReactionConservesElements` | `NpcRuntimeDeepTests` | `static void TestRealityReversibleReactionConservesElements()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 220 |
| `TestRealityScenarioHydrogenProducesWater` | `NpcRuntimeRegression` | `static void TestRealityScenarioHydrogenProducesWater()` | `ci/quarantine-tests/NpcRuntimeRegression.cs` | 119 |
| `TestRealityScenarioLibraryAllDeterministic` | `NpcRuntimeRegression` | `static void TestRealityScenarioLibraryAllDeterministic()` | `ci/quarantine-tests/NpcRuntimeRegression.cs` | 135 |
| `TestRealityScenarioSteelFracturesUnderHeat` | `NpcRuntimeRegression` | `static void TestRealityScenarioSteelFracturesUnderHeat()` | `ci/quarantine-tests/NpcRuntimeRegression.cs` | 127 |
| `TestRealityScenarioWoodFireIgnitesAndConserves` | `NpcRuntimeRegression` | `static void TestRealityScenarioWoodFireIgnitesAndConserves()` | `ci/quarantine-tests/NpcRuntimeRegression.cs` | 110 |
| `TestRealitySchemaRejectsFutureVersion` | `NpcRuntimeDeepTests` | `static void TestRealitySchemaRejectsFutureVersion()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 272 |
| `TestRealitySpatialHashDeterministic` | `RealityPhysicsTests` | `static void TestRealitySpatialHashDeterministic()` | `YamaEngine.Tests/RealityPhysicsTests.cs` | 61 |
| `TestRealityStressWalkStaysFiniteAndConserved` | `NpcRuntimeRegression` | `static void TestRealityStressWalkStaysFiniteAndConserved()` | `ci/quarantine-tests/NpcRuntimeRegression.cs` | 143 |
| `TestRealityThermalExpansionStressScales` | `NpcRuntimeDeepTests` | `static void TestRealityThermalExpansionStressScales()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 243 |
| `TestRealityThermalSofteningAndStress` | `RealityPhysicsTests` | `static void TestRealityThermalSofteningAndStress()` | `YamaEngine.Tests/RealityPhysicsTests.cs` | 93 |
| `TestRealityVesselBurstConservesMoles` | `NpcRuntimeDeepTests` | `static void TestRealityVesselBurstConservesMoles()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 194 |
| `TestRealityWorldDeterministicReplay` | `RealityPhysicsTests` | `static void TestRealityWorldDeterministicReplay()` | `YamaEngine.Tests/RealityPhysicsTests.cs` | 135 |
| `TestRealityWorldSnapshotCarriesSchemaAndVessels` | `NpcRuntimeDeepTests` | `static void TestRealityWorldSnapshotCarriesSchemaAndVessels()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 281 |
| `TestRealityXpbdDistanceConverges` | `RealityPhysicsTests` | `static void TestRealityXpbdDistanceConverges()` | `YamaEngine.Tests/RealityPhysicsTests.cs` | 28 |
| `TestRealityXpbdSubstepIndependence` | `RealityPhysicsTests` | `static void TestRealityXpbdSubstepIndependence()` | `YamaEngine.Tests/RealityPhysicsTests.cs` | 42 |
| `TestRearEndDeflectsAndSlows` | `ORCAAvoidanceTests` | `static void TestRearEndDeflectsAndSlows()` | `YamaEngine.Tests/ORCAAvoidanceTests.cs` | 128 |
| `TestRecordVersionKeepsHistory` | `UnityBundleVersionDepthTests` | `static void TestRecordVersionKeepsHistory()` | `ci/quarantine-tests/UnityBundleVersionDepthTests.cs` | 53 |
| `TestRecordVersionMultipleBundles` | `UnityBundleVersionDepthTests` | `static void TestRecordVersionMultipleBundles()` | `ci/quarantine-tests/UnityBundleVersionDepthTests.cs` | 78 |
| `TestRecordVersionReload` | `UnityBundleVersionDepthTests` | `static void TestRecordVersionReload()` | `ci/quarantine-tests/UnityBundleVersionDepthTests.cs` | 97 |
| `TestRecordVersionWritesFile` | `UnityBundleVersionDepthTests` | `static void TestRecordVersionWritesFile()` | `ci/quarantine-tests/UnityBundleVersionDepthTests.cs` | 32 |
| `TestRectInertia` | `RigidBody2DRotationTests` | `static void TestRectInertia()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 64 |
| `TestRectRectOverlap` | `Area2DTests` | `static void TestRectRectOverlap()` | `YamaEngine.Tests/Area2DTests.cs` | 83 |
| `TestRectRectSeparateOnY` | `Area2DTests` | `static void TestRectRectSeparateOnY()` | `YamaEngine.Tests/Area2DTests.cs` | 96 |
| `TestRectTransformDefaults` | `UILayoutDepthTests` | `static void TestRectTransformDefaults()` | `YamaEngine.Tests/UILayoutDepthTests.cs` | 23 |
| `TestRectangle2D` | `CelRendering2DDepthTests` | `static void TestRectangle2D()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 400 |
| `TestRectsIntersectHelper` | `CanvasItemClipTests` | `static void TestRectsIntersectHelper()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 238 |
| `TestRedundantImageBarrierEliminated` | `VulkanBackendTests` | `static void TestRedundantImageBarrierEliminated()` | `YamaEngine.Tests/VulkanBackendTests.cs` | 36 |
| `TestReferenceIsValid` | `DataAssetDepthTests` | `static void TestReferenceIsValid()` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 143 |
| `TestReferenceResolveLifecycle` | `DataAssetDepthTests` | `static void TestReferenceResolveLifecycle()` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 158 |
| `TestReflectionProbeDefaults` | `UnityReflectionProbeDepthTests` | `static void TestReflectionProbeDefaults()` | `YamaEngine.Tests/UnityReflectionProbeDepthTests.cs` | 44 |
| `TestReflectionProbeInterval` | `UnityReflectionProbeDepthTests` | `static void TestReflectionProbeInterval()` | `YamaEngine.Tests/UnityReflectionProbeDepthTests.cs` | 89 |
| `TestReflectionProbeMode` | `UnityReflectionProbeDepthTests` | `static void TestReflectionProbeMode()` | `YamaEngine.Tests/UnityReflectionProbeDepthTests.cs` | 23 |
| `TestReflectionProbeParallax` | `UnityReflectionProbeDepthTests` | `static void TestReflectionProbeParallax()` | `YamaEngine.Tests/UnityReflectionProbeDepthTests.cs` | 58 |
| `TestReflectionProbePriority` | `UnityReflectionProbeDepthTests` | `static void TestReflectionProbePriority()` | `YamaEngine.Tests/UnityReflectionProbeDepthTests.cs` | 104 |
| `TestReflectionProbeRealtime` | `UnityReflectionProbeDepthTests` | `static void TestReflectionProbeRealtime()` | `YamaEngine.Tests/UnityReflectionProbeDepthTests.cs` | 73 |
| `TestRegionCenterSize` | `CelSpriteAtlasDepthTests` | `static void TestRegionCenterSize()` | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 34 |
| `TestRegionIsValid` | `CelSpriteAtlasDepthTests` | `static void TestRegionIsValid()` | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 18 |
| `TestRegionSourceRectInvalidFallback` | `CelSpriteAtlasDepthTests` | `static void TestRegionSourceRectInvalidFallback()` | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 55 |
| `TestRegionSourceRectNormalized` | `CelSpriteAtlasDepthTests` | `static void TestRegionSourceRectNormalized()` | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 44 |
| `TestRegionsOrdered` | `CelSpriteAtlasDepthTests` | `static void TestRegionsOrdered()` | `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs` | 196 |
| `TestRegisterAsset` | `UnityAssetDatabaseDepthTests` | `static void TestRegisterAsset()` | `ci/quarantine-tests/UnityAssetDatabaseDepthTests.cs` | 96 |
| `TestRegisterDefaultSenses` | `EnhancedPerceptionDepthTests` | `static void TestRegisterDefaultSenses()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 406 |
| `TestRegisterRemoveClearClusters` | `MicroClusterVisibilityTests` | `static void TestRegisterRemoveClearClusters()` | `YamaEngine.Tests/MicroClusterVisibilityTests.cs` | 145 |
| `TestRegisterSerializer` | `ResourceSaverTests` | `static void TestRegisterSerializer()` | `YamaEngine.Tests/ResourceSaverTests.cs` | 90 |
| `TestRegisterTargetFromActor` | `EnhancedPerceptionDepthTests` | `static void TestRegisterTargetFromActor()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 413 |
| `TestRegistryClear` | `AssetHandleDepthTests` | `static void TestRegistryClear()` | `YamaEngine.Tests/AssetHandleDepthTests.cs` | 166 |
| `TestRegistryDuplicateIdThrows` | `DataAssetDepthTests` | `static void TestRegistryDuplicateIdThrows()` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 198 |
| `TestRegistryLookup` | `DataAssetDepthTests` | `static void TestRegistryLookup()` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 213 |
| `TestRegistryRegisterResolve` | `AssetHandleDepthTests` | `static void TestRegistryRegisterResolve()` | `YamaEngine.Tests/AssetHandleDepthTests.cs` | 96 |
| `TestRegistryResolveZero` | `AssetHandleDepthTests` | `static void TestRegistryResolveZero()` | `YamaEngine.Tests/AssetHandleDepthTests.cs` | 117 |
| `TestRegistryUnregister` | `AssetHandleDepthTests` | `static void TestRegistryUnregister()` | `YamaEngine.Tests/AssetHandleDepthTests.cs` | 126 |
| `TestRegistryUnregister` | `DataAssetDepthTests` | `static void TestRegistryUnregister()` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 263 |
| `TestRegistryWeakReferenceSemantics` | `AssetHandleDepthTests` | `static void TestRegistryWeakReferenceSemantics()` | `YamaEngine.Tests/AssetHandleDepthTests.cs` | 144 |
| `TestRelationshipBidirectionalChange` | `NpcTests` | `static void TestRelationshipBidirectionalChange()` | `YamaEngine.Tests/NpcTests.cs` | 107 |
| `TestReleaseTriggerNoPriorPressReturnsNone` | `InputTests` | `static void TestReleaseTriggerNoPriorPressReturnsNone()` | `YamaEngine.Tests/InputTests.cs` | 200 |
| `TestRelevanceByDistance` | `ReplicationGraphTests` | `static void TestRelevanceByDistance()` | `YamaEngine.Tests/ReplicationGraphTests.cs` | 26 |
| `TestReloadAsset` | `DataAssetDepthTests` | `static void TestReloadAsset()` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 429 |
| `TestRemoveAndClear` | `CelRenderLayers2DDepthTests` | `static void TestRemoveAndClear()` | `YamaEngine.Tests/CelRenderLayers2DDepthTests.cs` | 83 |
| `TestRemoveAnimation` | `AnimatedSpriteEditorTests` | `static void TestRemoveAnimation()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 59 |
| `TestRemoveAsset` | `UnityAssetDatabaseDepthTests` | `static void TestRemoveAsset()` | `ci/quarantine-tests/UnityAssetDatabaseDepthTests.cs` | 191 |
| `TestRemoveFrame` | `AnimatedSpriteEditorTests` | `static void TestRemoveFrame()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 116 |
| `TestRemoveNodeCascadesConnections` | `ShaderGraphDepthTests` | `static void TestRemoveNodeCascadesConnections()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 74 |
| `TestRemoveParameter` | `ShaderMaterialTests` | `static void TestRemoveParameter()` | `YamaEngine.Tests/ShaderMaterialTests.cs` | 135 |
| `TestRenderGraphCompilesPassDependencies` | `RenderTests` | `static void TestRenderGraphCompilesPassDependencies()` | `YamaEngine.Tests/RenderTests.cs` | 85 |
| `TestRenderGraphDetectsCyclicResourceDependencies` | `RenderTests` | `static void TestRenderGraphDetectsCyclicResourceDependencies()` | `YamaEngine.Tests/RenderTests.cs` | 116 |
| `TestRenderGraphReportsResourceLifetimesAndStats` | `RenderTests` | `static void TestRenderGraphReportsResourceLifetimesAndStats()` | `YamaEngine.Tests/RenderTests.cs` | 131 |
| `TestRenderModeRenderQueue` | `StandardShaderDepthTests` | `static void TestRenderModeRenderQueue()` | `YamaEngine.Tests/StandardShaderDepthTests.cs` | 108 |
| `TestRenderSceneBuilderCreatesStableSnapshot` | `RenderTests` | `static void TestRenderSceneBuilderCreatesStableSnapshot(string tempRoot)` | `YamaEngine.Tests/RenderTests.cs` | 17 |
| `TestRepeaterCount` | `CelBehaviorTreeV2DepthTests` | `static void TestRepeaterCount()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 338 |
| `TestRepeaterFailureStops` | `CelBehaviorTreeV2DepthTests` | `static void TestRepeaterFailureStops()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 359 |
| `TestRepeaterInfinite` | `CelBehaviorTreeV2DepthTests` | `static void TestRepeaterInfinite()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 348 |
| `TestRepeaterRepeatOnFailure` | `CelBehaviorTreeV2DepthTests` | `static void TestRepeaterRepeatOnFailure()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 368 |
| `TestReplicatedPropertyDirtyTracking` | `NetworkTests` | `static void TestReplicatedPropertyDirtyTracking()` | `YamaEngine.Tests/NetworkTests.cs` | 70 |
| `TestReplicatedPropertySerializeRoundTrip` | `NetworkTests` | `static void TestReplicatedPropertySerializeRoundTrip()` | `YamaEngine.Tests/NetworkTests.cs` | 103 |
| `TestReplicatedPropertyShouldReplicate` | `NetworkTests` | `static void TestReplicatedPropertyShouldReplicate()` | `YamaEngine.Tests/NetworkTests.cs` | 87 |
| `TestReplicatorGatesByInterest` | `ReplicationGraphTests` | `static void TestReplicatorGatesByInterest()` | `YamaEngine.Tests/ReplicationGraphTests.cs` | 135 |
| `TestReportDecisions` | `TacticalAnalysisTests` | `static void TestReportDecisions()` | `YamaEngine.Tests/TacticalAnalysisTests.cs` | 102 |
| `TestRequireComponentAllowMultiple` | `UnityEditorSerializationDepthTests` | `static void TestRequireComponentAllowMultiple()` | `ci/quarantine-tests/UnityEditorSerializationDepthTests.cs` | 74 |
| `TestRequireComponentInherited` | `UnityEditorSerializationDepthTests` | `static void TestRequireComponentInherited()` | `ci/quarantine-tests/UnityEditorSerializationDepthTests.cs` | 104 |
| `TestRequireComponentNullThrows` | `UnityEditorSerializationDepthTests` | `static void TestRequireComponentNullThrows()` | `ci/quarantine-tests/UnityEditorSerializationDepthTests.cs` | 65 |
| `TestRequireComponentStoresType` | `UnityEditorSerializationDepthTests` | `static void TestRequireComponentStoresType()` | `ci/quarantine-tests/UnityEditorSerializationDepthTests.cs` | 58 |
| `TestRequiredDocumentationExists` | `RepoContractTests` | `void TestRequiredDocumentationExists()` | `YamaEngine.Tests/RepoContractTests.cs` | 158 |
| `TestReserveDisabledFails` | `SmartObjectsDepthTests` | `static void TestReserveDisabledFails()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 282 |
| `TestReserveRelease` | `SmartObjectsDepthTests` | `static void TestReserveRelease()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 264 |
| `TestReserveUnknownSlotFails` | `SmartObjectsDepthTests` | `static void TestReserveUnknownSlotFails()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 304 |
| `TestReserveWrongUserReleaseFails` | `SmartObjectsDepthTests` | `static void TestReserveWrongUserReleaseFails()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 291 |
| `TestReset` | `BinarySerializerDepthTests` | `static void TestReset()` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 244 |
| `TestResourceRefCount` | `GodotResourceLoaderTests` | `static void TestResourceRefCount()` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 53 |
| `TestResourceType` | `GodotResourceLoaderTests` | `static void TestResourceType()` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 66 |
| `TestResponseCurveClampsInput` | `UtilityAIAndPathSmootherTests` | `static void TestResponseCurveClampsInput()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 67 |
| `TestResponseDefaultsAndToString` | `LLMIntelligenceDepthTests` | `static void TestResponseDefaultsAndToString()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 96 |
| `TestRestart` | `CPUParticles2DTests` | `static void TestRestart()` | `YamaEngine.Tests/CPUParticles2DTests.cs` | 277 |
| `TestRestitutionBounceHeightRatio` | `PhysicsRealismTests` | `static void TestRestitutionBounceHeightRatio()` | `YamaEngine.Tests/PhysicsRealismTests.cs` | 281 |
| `TestResultEmpty` | `CelEQSDepthTests` | `static void TestResultEmpty()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 85 |
| `TestResultGetRandomTopItem` | `CelEQSDepthTests` | `static void TestResultGetRandomTopItem()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 146 |
| `TestResultGetTopItems` | `CelEQSDepthTests` | `static void TestResultGetTopItems()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 134 |
| `TestResultInvalidFilter` | `CelEQSDepthTests` | `static void TestResultInvalidFilter()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 110 |
| `TestResultSorting` | `CelEQSDepthTests` | `static void TestResultSorting()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 94 |
| `TestResultTruncateTo` | `CelEQSDepthTests` | `static void TestResultTruncateTo()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 123 |
| `TestRigAddRemoveClear` | `Light2DDepthTests` | `static void TestRigAddRemoveClear()` | `YamaEngine.Tests/Light2DDepthTests.cs` | 263 |
| `TestRigColorMultiLight` | `Light2DDepthTests` | `static void TestRigColorMultiLight()` | `YamaEngine.Tests/Light2DDepthTests.cs` | 379 |
| `TestRigColorNoLight` | `Light2DDepthTests` | `static void TestRigColorNoLight()` | `YamaEngine.Tests/Light2DDepthTests.cs` | 361 |
| `TestRigColorSingleDominant` | `Light2DDepthTests` | `static void TestRigColorSingleDominant()` | `YamaEngine.Tests/Light2DDepthTests.cs` | 337 |
| `TestRigEvaluateShading` | `Light2DDepthTests` | `static void TestRigEvaluateShading()` | `YamaEngine.Tests/Light2DDepthTests.cs` | 284 |
| `TestRigHierarchyComputesGlobals` | `ControlRigEvaluationTests` | `static void TestRigHierarchyComputesGlobals()` | `YamaEngine.Tests/ControlRigEvaluationTests.cs` | 24 |
| `TestRigShadingStack` | `Light2DDepthTests` | `static void TestRigShadingStack()` | `YamaEngine.Tests/Light2DDepthTests.cs` | 323 |
| `TestRigidbodyConstraints` | `UnityPhysicsDepthTests` | `static void TestRigidbodyConstraints()` | `YamaEngine.Tests/UnityPhysicsDepthTests.cs` | 194 |
| `TestRingBufferDequeueEmptyThrows` | `FoundationalDepthTests` | `static void TestRingBufferDequeueEmptyThrows()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 115 |
| `TestRingBufferZeroCapacityRejected` | `FoundationalDepthTests` | `static void TestRingBufferZeroCapacityRejected()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 106 |
| `TestRoleTraits` | `TacticalAnalysisTests` | `static void TestRoleTraits()` | `YamaEngine.Tests/TacticalAnalysisTests.cs` | 33 |
| `TestRootMotionExtractionTranslationAndVelocity` | `AnimationTests` | `static void TestRootMotionExtractionTranslationAndVelocity()` | `YamaEngine.Tests/AnimationTests.cs` | 207 |
| `TestRootTransformIdentity` | `SceneTreeTests` | `static void TestRootTransformIdentity()` | `YamaEngine.Tests/SceneTreeTests.cs` | 64 |
| `TestRotation90MapsRightToUp` | `Camera2DViewportDepthTests` | `static void TestRotation90MapsRightToUp()` | `YamaEngine.Tests/Camera2DViewportDepthTests.cs` | 78 |
| `TestRotationForwardToScreenRight` | `Camera2DViewportDepthTests` | `static void TestRotationForwardToScreenRight()` | `YamaEngine.Tests/Camera2DViewportDepthTests.cs` | 90 |
| `TestRotationIntegration` | `ShurikenParticleDepthTests` | `static void TestRotationIntegration()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 470 |
| `TestRotationSpeed` | `CelParticleSystem2DDepthTests` | `static void TestRotationSpeed()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 183 |
| `TestRotationTrackSlerp` | `AnimationPlayerExtraDepthTests` | `static void TestRotationTrackSlerp()` | `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs` | 144 |
| `TestRotationTwoSteps` | `RigidBody2DRotationTests` | `static void TestRotationTwoSteps()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 127 |
| `TestRound20EngineSideBridgeExposesMinimalBuild` | `RepoContractTests` | `void TestRound20EngineSideBridgeExposesMinimalBuild()` | `YamaEngine.Tests/RepoContractTests.cs` | 365 |
| `TestRound21YamaFirstLanguageProfileIsEnforced` | `RepoContractTests` | `void TestRound21YamaFirstLanguageProfileIsEnforced()` | `YamaEngine.Tests/RepoContractTests.cs` | 406 |
| `TestRound22YamaScriptDeclarationRestoresBindingAbi` | `RepoContractTests` | `void TestRound22YamaScriptDeclarationRestoresBindingAbi()` | `YamaEngine.Tests/RepoContractTests.cs` | 439 |
| `TestRound23RuntimeLoaderConsumesProjectDeclarations` | `RepoContractTests` | `void TestRound23RuntimeLoaderConsumesProjectDeclarations()` | `YamaEngine.Tests/RepoContractTests.cs` | 468 |
| `TestRound24EngineSystemsDrivesScriptHostInRealFrameLoop` | `RepoContractTests` | `void TestRound24EngineSystemsDrivesScriptHostInRealFrameLoop()` | `YamaEngine.Tests/RepoContractTests.cs` | 755 |
| `TestRound25FixedStepClockIsDeterministicAndFreezesOnPause` | `RepoContractTests` | `void TestRound25FixedStepClockIsDeterministicAndFreezesOnPause()` | `YamaEngine.Tests/RepoContractTests.cs` | 691 |
| `TestRound26BreakpointUiAndDapLoopAreWired` | `RepoContractTests` | `void TestRound26BreakpointUiAndDapLoopAreWired()` | `YamaEngine.Tests/RepoContractTests.cs` | 639 |
| `TestRound27RemoteInspectorPipeAndProtocolAreWired` | `RepoContractTests` | `void TestRound27RemoteInspectorPipeAndProtocolAreWired()` | `YamaEngine.Tests/RepoContractTests.cs` | 596 |
| `TestRound28CameraSyncLoopIsWired` | `RepoContractTests` | `void TestRound28CameraSyncLoopIsWired()` | `YamaEngine.Tests/RepoContractTests.cs` | 542 |
| `TestRound29HostSessionAndViewModelAreWired` | `RepoContractTests` | `void TestRound29HostSessionAndViewModelAreWired()` | `YamaEngine.Tests/RepoContractTests.cs` | 495 |
| `TestRoundTripIdentity` | `CelCameraProjectionDepthTests` | `static void TestRoundTripIdentity()` | `YamaEngine.Tests/CelCameraProjectionDepthTests.cs` | 65 |
| `TestRoundTripNoRotation` | `Camera2DViewportDepthTests` | `static void TestRoundTripNoRotation()` | `YamaEngine.Tests/Camera2DViewportDepthTests.cs` | 51 |
| `TestRoundTripStable` | `ResourceSaverTests` | `static void TestRoundTripStable()` | `YamaEngine.Tests/ResourceSaverTests.cs` | 177 |
| `TestRoundTripWithRotation` | `Camera2DViewportDepthTests` | `static void TestRoundTripWithRotation()` | `YamaEngine.Tests/Camera2DViewportDepthTests.cs` | 62 |
| `TestRoundTripZoomed` | `CelCameraProjectionDepthTests` | `static void TestRoundTripZoomed()` | `YamaEngine.Tests/CelCameraProjectionDepthTests.cs` | 75 |
| `TestRoutineGeneratorFallsBackHeuristically` | `NpcBrainTests` | `static void TestRoutineGeneratorFallsBackHeuristically()` | `YamaEngine.Tests/NpcBrainTests.cs` | 445 |
| `TestRoutineGeneratorOccupationShapesWorkHours` | `NpcBrainTests` | `static void TestRoutineGeneratorOccupationShapesWorkHours()` | `YamaEngine.Tests/NpcBrainTests.cs` | 460 |
| `TestRoutineGeneratorParsesLLMJson` | `NpcBrainTests` | `static void TestRoutineGeneratorParsesLLMJson()` | `YamaEngine.Tests/NpcBrainTests.cs` | 428 |
| `TestRpcCallStatsTracked` | `RpcEchoTarget` | `static void TestRpcCallStatsTracked()` | `YamaEngine.Tests/RpcEndToEndTests.cs` | 175 |
| `TestRpcDeserializeDecimalBadCountThrows` | `NetworkDepthTests` | `static void TestRpcDeserializeDecimalBadCountThrows()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 322 |
| `TestRpcIntParameterInvokesInstance` | `RpcEchoTarget` | `static void TestRpcIntParameterInvokesInstance()` | `YamaEngine.Tests/RpcEndToEndTests.cs` | 77 |
| `TestRpcMissingTargetResolverReportsError` | `RpcEchoTarget` | `static void TestRpcMissingTargetResolverReportsError()` | `YamaEngine.Tests/RpcEndToEndTests.cs` | 135 |
| `TestRpcStaticMethodInvokedWithoutTarget` | `RpcEchoTarget` | `static void TestRpcStaticMethodInvokedWithoutTarget()` | `YamaEngine.Tests/RpcEndToEndTests.cs` | 118 |
| `TestRpcStringFloatParametersInvokeInstance` | `RpcEchoTarget` | `static void TestRpcStringFloatParametersInvokeInstance()` | `YamaEngine.Tests/RpcEndToEndTests.cs` | 91 |
| `TestRpcUnresolvedTargetReportsError` | `RpcEchoTarget` | `static void TestRpcUnresolvedTargetReportsError()` | `YamaEngine.Tests/RpcEndToEndTests.cs` | 155 |
| `TestRpcVector3ParameterInvokesInstance` | `RpcEchoTarget` | `static void TestRpcVector3ParameterInvokesInstance()` | `YamaEngine.Tests/RpcEndToEndTests.cs` | 104 |
| `TestRtBeliefContradictionLowersConfidence` | `NpcRuntimeDeepTests` | `static void TestRtBeliefContradictionLowersConfidence()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 27 |
| `TestRtBeliefFusionAccumulatesEvidence` | `NpcRuntimeDeepTests` | `static void TestRtBeliefFusionAccumulatesEvidence()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 14 |
| `TestRtBeliefStaleDecaysAndEvicts` | `NpcRuntimeDeepTests` | `static void TestRtBeliefStaleDecaysAndEvicts()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 39 |
| `TestRtBeliefTopThreatAndSnapshot` | `NpcRuntimeDeepTests` | `static void TestRtBeliefTopThreatAndSnapshot()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 49 |
| `TestRtBlackboardScopeShadowing` | `NpcRuntimeTests` | `static void TestRtBlackboardScopeShadowing()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 33 |
| `TestRtBlackboardSnapshotRoundtrip` | `NpcRuntimeTests` | `static void TestRtBlackboardSnapshotRoundtrip()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 57 |
| `TestRtBlackboardTtlAndSweep` | `NpcRuntimeTests` | `static void TestRtBlackboardTtlAndSweep()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 45 |
| `TestRtConflictMergeBatchOnePerActor` | `NpcRuntimeRegression` | `static void TestRtConflictMergeBatchOnePerActor()` | `ci/quarantine-tests/NpcRuntimeRegression.cs` | 64 |
| `TestRtConflictResolverPrefersReflexOverLlm` | `NpcRuntimeRegression` | `static void TestRtConflictResolverPrefersReflexOverLlm()` | `ci/quarantine-tests/NpcRuntimeRegression.cs` | 46 |
| `TestRtConflictResolverTieBreakBySequence` | `NpcRuntimeRegression` | `static void TestRtConflictResolverTieBreakBySequence()` | `ci/quarantine-tests/NpcRuntimeRegression.cs` | 56 |
| `TestRtFairnessDiagnoseReportsWait` | `NpcRuntimeDeepTests` | `static void TestRtFairnessDiagnoseReportsWait()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 88 |
| `TestRtFairnessNoStarvation` | `NpcRuntimeDeepTests` | `static void TestRtFairnessNoStarvation()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 65 |
| `TestRtFairnessPrefersLongestWait` | `NpcRuntimeDeepTests` | `static void TestRtFairnessPrefersLongestWait()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 73 |
| `TestRtGuardBudgetIsEnforced` | `NpcRuntimeTests` | `static void TestRtGuardBudgetIsEnforced()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 188 |
| `TestRtGuardClampsRangesAndExtractsMarkdown` | `NpcRuntimeTests` | `static void TestRtGuardClampsRangesAndExtractsMarkdown()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 176 |
| `TestRtGuardHeuristicFleePointsAwayFromThreat` | `NpcRuntimeTests` | `static void TestRtGuardHeuristicFleePointsAwayFromThreat()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 197 |
| `TestRtGuardRejectsPromptInjection` | `NpcRuntimeTests` | `static void TestRtGuardRejectsPromptInjection()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 166 |
| `TestRtGuardRejectsUnknownKind` | `NpcRuntimeTests` | `static void TestRtGuardRejectsUnknownKind()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 158 |
| `TestRtMemoryConsolidationAndForgetting` | `NpcRuntimeTests` | `static void TestRtMemoryConsolidationAndForgetting()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 80 |
| `TestRtMemoryRecallRanking` | `NpcRuntimeTests` | `static void TestRtMemoryRecallRanking()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 69 |
| `TestRtMemoryRumorDecaysConfidence` | `NpcRuntimeTests` | `static void TestRtMemoryRumorDecaysConfidence()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 89 |
| `TestRtMemorySnapshotRoundtrip` | `NpcRuntimeTests` | `static void TestRtMemorySnapshotRoundtrip()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 102 |
| `TestRtMotivationHysteresisPrefersCurrent` | `NpcRuntimeTests` | `static void TestRtMotivationHysteresisPrefersCurrent()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 147 |
| `TestRtMotivationThreatDominates` | `NpcRuntimeTests` | `static void TestRtMotivationThreatDominates()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 136 |
| `TestRtRandomIsDeterministic` | `NpcRuntimeTests` | `static void TestRtRandomIsDeterministic()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 11 |
| `TestRtRingLogByActorAndSnapshot` | `NpcRuntimeRegression` | `static void TestRtRingLogByActorAndSnapshot()` | `ci/quarantine-tests/NpcRuntimeRegression.cs` | 28 |
| `TestRtRingLogEvictsOldest` | `NpcRuntimeRegression` | `static void TestRtRingLogEvictsOldest()` | `ci/quarantine-tests/NpcRuntimeRegression.cs` | 15 |
| `TestRtScaleProbe1000ActorsRespectsBudget` | `NpcRuntimeRegression` | `static void TestRtScaleProbe1000ActorsRespectsBudget()` | `ci/quarantine-tests/NpcRuntimeRegression.cs` | 83 |
| `TestRtScaleProbeIsDeterministic` | `NpcRuntimeRegression` | `static void TestRtScaleProbeIsDeterministic()` | `ci/quarantine-tests/NpcRuntimeRegression.cs` | 99 |
| `TestRtSocialContagionScalesWithTrust` | `NpcRuntimeTests` | `static void TestRtSocialContagionScalesWithTrust()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 126 |
| `TestRtSocialTriangleTension` | `NpcRuntimeTests` | `static void TestRtSocialTriangleTension()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 114 |
| `TestRtStateBagRoundtrip` | `NpcRuntimeTests` | `static void TestRtStateBagRoundtrip()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 19 |
| `TestRtWaypointExecutorWrapsInner` | `NpcRuntimeDeepTests` | `static void TestRtWaypointExecutorWrapsInner()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 163 |
| `TestRtWaypointPlannerDetectsStuckAndReplans` | `NpcRuntimeDeepTests` | `static void TestRtWaypointPlannerDetectsStuckAndReplans()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 142 |
| `TestRtWaypointPlannerProducesQueueAndArrives` | `NpcRuntimeDeepTests` | `static void TestRtWaypointPlannerProducesQueueAndArrives()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 124 |
| `TestRtWaypointPlannerSnapshotRoundtrip` | `NpcRuntimeDeepTests` | `static void TestRtWaypointPlannerSnapshotRoundtrip()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 152 |
| `TestRtWorldBudgetStillRespectedAfterFairness` | `NpcRuntimeDeepTests` | `static void TestRtWorldBudgetStillRespectedAfterFairness()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 99 |
| `TestRtWorldCommandsAreAlwaysWhitelisted` | `NpcRuntimeTests` | `static void TestRtWorldCommandsAreAlwaysWhitelisted()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 207 |
| `TestRtWorldIsDeterministicFromSnapshot` | `NpcRuntimeTests` | `static void TestRtWorldIsDeterministicFromSnapshot()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 241 |
| `TestRtWorldLodReducesDecisionFrequency` | `NpcRuntimeTests` | `static void TestRtWorldLodReducesDecisionFrequency()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 250 |
| `TestRtWorldRespectsDecisionBudget` | `NpcRuntimeTests` | `static void TestRtWorldRespectsDecisionBudget()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 219 |
| `TestRtWorldSnapshotRoundtripIsExact` | `NpcRuntimeTests` | `static void TestRtWorldSnapshotRoundtripIsExact()` | `ci/quarantine-tests/NpcRuntimeTests.cs` | 227 |
| `TestRulesCandidateCount` | `TileMapAutotileTests` | `static void TestRulesCandidateCount()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 255 |
| `TestRulesRoundTrip` | `TileMapAutotileTests` | `static void TestRulesRoundTrip()` | `YamaEngine.Tests/TileMapAutotileTests.cs` | 241 |
| `TestRuntimeCoroutineAndStateMachineAdvanceDeterministically` | `RuntimeTests` | `static void TestRuntimeCoroutineAndStateMachineAdvanceDeterministically()` | `YamaEngine.Tests/RuntimeTests.cs` | 307 |
| `TestRuntimeGameLoopAdvancesTotalTimeAcrossFrames` | `RuntimeTests` | `static void TestRuntimeGameLoopAdvancesTotalTimeAcrossFrames()` | `YamaEngine.Tests/RuntimeTests.cs` | 173 |
| `TestRuntimeGameLoopDropsExcessAccumulatedTime` | `RuntimeTests` | `static void TestRuntimeGameLoopDropsExcessAccumulatedTime()` | `YamaEngine.Tests/RuntimeTests.cs` | 143 |
| `TestRuntimeGameLoopReportsInputFrameStats` | `RuntimeTests` | `static void TestRuntimeGameLoopReportsInputFrameStats()` | `YamaEngine.Tests/RuntimeTests.cs` | 245 |
| `TestRuntimeGameLoopRunsFixedStepsWithAccumulator` | `RuntimeTests` | `static void TestRuntimeGameLoopRunsFixedStepsWithAccumulator()` | `YamaEngine.Tests/RuntimeTests.cs` | 103 |
| `TestRuntimeGameLoopSamplesInputBeforeComponents` | `RuntimeTests` | `static void TestRuntimeGameLoopSamplesInputBeforeComponents()` | `YamaEngine.Tests/RuntimeTests.cs` | 208 |
| `TestRuntimeGameLoopTicksComponentsAndRendersFrame` | `RuntimeTests` | `static void TestRuntimeGameLoopTicksComponentsAndRendersFrame()` | `YamaEngine.Tests/RuntimeTests.cs` | 69 |
| `TestRuntimeLifecycleBridgeCreatesAndSyncsEcsEntity` | `RuntimeTests` | `static void TestRuntimeLifecycleBridgeCreatesAndSyncsEcsEntity()` | `YamaEngine.Tests/RuntimeTests.cs` | 279 |
| `TestRuntimeSaveGameStoreRoundtripsVariablesAndObjectTransforms` | `RuntimeTests` | `static void TestRuntimeSaveGameStoreRoundtripsVariablesAndObjectTransforms()` | `YamaEngine.Tests/RuntimeTests.cs` | 348 |
| `TestRuntimeSceneLoaderLoadsExportedDemoPackage` | `RuntimeTests` | `static void TestRuntimeSceneLoaderLoadsExportedDemoPackage(string tempRoot)` | `YamaEngine.Tests/RuntimeTests.cs` | 18 |
| `TestRuntimeSceneLoaderReportsMissingPackageFiles` | `RuntimeTests` | `static void TestRuntimeSceneLoaderReportsMissingPackageFiles(string tempRoot)` | `YamaEngine.Tests/RuntimeTests.cs` | 56 |
| `TestRuntimeSerializerBytesRoundTrip` | `DataSystemDepthTests` | `static void TestRuntimeSerializerBytesRoundTrip()` | `YamaEngine.Tests/DataSystemDepthTests.cs` | 136 |
| `TestRuntimeSerializerFakeBytesLengthThrows` | `DataSystemDepthTests` | `static void TestRuntimeSerializerFakeBytesLengthThrows()` | `YamaEngine.Tests/DataSystemDepthTests.cs` | 116 |
| `TestRuntimeSerializerFakePropertyCountThrows` | `DataSystemDepthTests` | `static void TestRuntimeSerializerFakePropertyCountThrows()` | `YamaEngine.Tests/DataSystemDepthTests.cs` | 100 |
| `TestSATAABBNormalSymmetry` | `CollisionDetectionTests` | `static void TestSATAABBNormalSymmetry()` | `YamaEngine.Tests/CollisionDetectionTests.cs` | 96 |
| `TestSATAABBvsAABB` | `CollisionDetectionTests` | `static void TestSATAABBvsAABB()` | `YamaEngine.Tests/CollisionDetectionTests.cs` | 22 |
| `TestSATOBBvsOBB` | `CollisionDetectionTests` | `static void TestSATOBBvsOBB()` | `YamaEngine.Tests/CollisionDetectionTests.cs` | 47 |
| `TestSATSpherevsOBB` | `CollisionDetectionTests` | `static void TestSATSpherevsOBB()` | `YamaEngine.Tests/CollisionDetectionTests.cs` | 71 |
| `TestSH4BasisCount` | `GIDepthTests` | `static void TestSH4BasisCount()` | `YamaEngine.Tests/GIDepthTests.cs` | 35 |
| `TestSH9BasisConstants` | `GIDepthTests` | `static void TestSH9BasisConstants()` | `YamaEngine.Tests/GIDepthTests.cs` | 24 |
| `TestSMForceState` | `CelFSMDepthTests` | `static void TestSMForceState()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 192 |
| `TestSMGetState` | `CelFSMDepthTests` | `static void TestSMGetState()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 232 |
| `TestSMGlobalTransition` | `CelFSMDepthTests` | `static void TestSMGlobalTransition()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 161 |
| `TestSMHistoryState` | `CelFSMDepthTests` | `static void TestSMHistoryState()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 261 |
| `TestSMInternalTransition` | `CelFSMDepthTests` | `static void TestSMInternalTransition()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 217 |
| `TestSMOnTransitionCallback` | `CelFSMDepthTests` | `static void TestSMOnTransitionCallback()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 245 |
| `TestSMStartEntersInitial` | `CelFSMDepthTests` | `static void TestSMStartEntersInitial()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 115 |
| `TestSMStop` | `CelFSMDepthTests` | `static void TestSMStop()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 204 |
| `TestSMTransitionPriority` | `CelFSMDepthTests` | `static void TestSMTransitionPriority()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 177 |
| `TestSMTransitionSwitchesState` | `CelFSMDepthTests` | `static void TestSMTransitionSwitchesState()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 141 |
| `TestSMUpdateBeforeStartNoop` | `CelFSMDepthTests` | `static void TestSMUpdateBeforeStartNoop()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 129 |
| `TestSOAAliveFlags` | `ShurikenParticleDepthTests` | `static void TestSOAAliveFlags()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 195 |
| `TestSOAAllocateSlot` | `ShurikenParticleDepthTests` | `static void TestSOAAllocateSlot()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 184 |
| `TestSOAClearRecount` | `ShurikenParticleDepthTests` | `static void TestSOAClearRecount()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 206 |
| `TestSOAExhausted` | `ShurikenParticleDepthTests` | `static void TestSOAExhausted()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 218 |
| `TestSSAOKernel` | `UnityColorGradingDepthTests` | `static void TestSSAOKernel()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 279 |
| `TestSSAOKernelHemisphere` | `DeferredRenderTests` | `static void TestSSAOKernelHemisphere()` | `YamaEngine.Tests/DeferredRenderTests.cs` | 105 |
| `TestSSAOKernelIsHemisphereDistribution` | `DeferredAdvancedPipelineTests` | `static void TestSSAOKernelIsHemisphereDistribution()` | `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs` | 94 |
| `TestSSAOKernelSampleCountAndWeights` | `DeferredAdvancedPipelineTests` | `static void TestSSAOKernelSampleCountAndWeights()` | `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs` | 75 |
| `TestSSEParserBasic` | `LLMIntelligenceDepthTests` | `static void TestSSEParserBasic()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 210 |
| `TestSSEParserEmptyStream` | `LLMIntelligenceDepthTests` | `static void TestSSEParserEmptyStream()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 244 |
| `TestSSEParserMultilineData` | `LLMIntelligenceDepthTests` | `static void TestSSEParserMultilineData()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 233 |
| `TestSSEParserWithEventType` | `LLMIntelligenceDepthTests` | `static void TestSSEParserWithEventType()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 222 |
| `TestSTMExpire` | `EnhancedPerceptionDepthTests` | `static void TestSTMExpire()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 216 |
| `TestSTMForget` | `EnhancedPerceptionDepthTests` | `static void TestSTMForget()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 226 |
| `TestSTMRecordAndLastKnown` | `EnhancedPerceptionDepthTests` | `static void TestSTMRecordAndLastKnown()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 206 |
| `TestSameStartEnd` | `Navigation2DTests` | `static void TestSameStartEnd()` | `YamaEngine.Tests/Navigation2DTests.cs` | 83 |
| `TestSatisfiesAny` | `UnityPackageVersionDepthTests` | `static void TestSatisfiesAny()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 94 |
| `TestSatisfiesCaret` | `UnityPackageVersionDepthTests` | `static void TestSatisfiesCaret()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 112 |
| `TestSatisfiesCaretNoPrerelease` | `UnityPackageVersionDepthTests` | `static void TestSatisfiesCaretNoPrerelease()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 155 |
| `TestSatisfiesComparison` | `UnityPackageVersionDepthTests` | `static void TestSatisfiesComparison()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 142 |
| `TestSatisfiesExact` | `UnityPackageVersionDepthTests` | `static void TestSatisfiesExact()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 103 |
| `TestSatisfiesTilde` | `UnityPackageVersionDepthTests` | `static void TestSatisfiesTilde()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 129 |
| `TestSaturationZeroGrayscale` | `UnityColorGradingDepthTests` | `static void TestSaturationZeroGrayscale()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 135 |
| `TestSaveLoadFile` | `BinarySerializerDepthTests` | `static void TestSaveLoadFile()` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 214 |
| `TestSaveMultipleResources` | `ResourceSaverTests` | `static void TestSaveMultipleResources()` | `YamaEngine.Tests/ResourceSaverTests.cs` | 192 |
| `TestSaveNullArguments` | `ResourceSaverTests` | `static void TestSaveNullArguments()` | `YamaEngine.Tests/ResourceSaverTests.cs` | 142 |
| `TestSaveRoundTripViaLoader` | `ResourceSaverTests` | `static void TestSaveRoundTripViaLoader()` | `YamaEngine.Tests/ResourceSaverTests.cs` | 115 |
| `TestSaveUnregisteredTypeThrows` | `ResourceSaverTests` | `static void TestSaveUnregisteredTypeThrows()` | `YamaEngine.Tests/ResourceSaverTests.cs` | 131 |
| `TestSaveWithHeaderRoundTrip` | `BinarySerializerDepthTests` | `static void TestSaveWithHeaderRoundTrip()` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 277 |
| `TestSaveWritesAndSetsPath` | `ResourceSaverTests` | `static void TestSaveWritesAndSetsPath()` | `YamaEngine.Tests/ResourceSaverTests.cs` | 101 |
| `TestScaleModifierUniformAndPerAxis` | `InputTests` | `static void TestScaleModifierUniformAndPerAxis()` | `YamaEngine.Tests/InputTests.cs` | 60 |
| `TestScaleTrackDrivesTransform` | `AnimationPlayerExtraDepthTests` | `static void TestScaleTrackDrivesTransform()` | `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs` | 162 |
| `TestSceneAllGameObjectsRecursiveCount` | `SceneTreeTests` | `static void TestSceneAllGameObjectsRecursiveCount()` | `YamaEngine.Tests/SceneTreeTests.cs` | 457 |
| `TestSceneDefaults` | `CelGame2DDepthTests` | `static void TestSceneDefaults()` | `YamaEngine.Tests/CelGame2DDepthTests.cs` | 13 |
| `TestSceneDestroyCallsOnDestroy` | `SceneTreeTests` | `static void TestSceneDestroyCallsOnDestroy()` | `YamaEngine.Tests/SceneTreeTests.cs` | 361 |
| `TestSceneFindGameObjectRecursive` | `SceneTreeTests` | `static void TestSceneFindGameObjectRecursive()` | `YamaEngine.Tests/SceneTreeTests.cs` | 390 |
| `TestSceneFindGameObjectsInLayer` | `SceneTreeTests` | `static void TestSceneFindGameObjectsInLayer()` | `YamaEngine.Tests/SceneTreeTests.cs` | 438 |
| `TestSceneFindGameObjectsWithTag` | `SceneTreeTests` | `static void TestSceneFindGameObjectsWithTag()` | `YamaEngine.Tests/SceneTreeTests.cs` | 409 |
| `TestSceneInitializeRunsAwakeThenStart` | `SceneTreeTests` | `static void TestSceneInitializeRunsAwakeThenStart()` | `YamaEngine.Tests/SceneTreeTests.cs` | 312 |
| `TestSceneLifecycleStateValues` | `UnitySceneManagerDepthTests` | `static void TestSceneLifecycleStateValues()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 27 |
| `TestSceneManagerAutoSaveAndTrySave` | `SceneWorldDepthTests` | `static void TestSceneManagerAutoSaveAndTrySave()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 192 |
| `TestSceneManagerLoadSaveRoundtrip` | `SceneWorldDepthTests` | `static void TestSceneManagerLoadSaveRoundtrip()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 56 |
| `TestSceneManagerNewScene` | `SceneWorldDepthTests` | `static void TestSceneManagerNewScene()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 37 |
| `TestSceneManagerPushSubAndInstantiate` | `SceneWorldDepthTests` | `static void TestSceneManagerPushSubAndInstantiate()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 161 |
| `TestSceneManagerRealAdditiveAndSetActive` | `SceneWorldDepthTests` | `static void TestSceneManagerRealAdditiveAndSetActive()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 429 |
| `TestSceneManagerRealEvents` | `SceneWorldDepthTests` | `static void TestSceneManagerRealEvents()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 468 |
| `TestSceneManagerRealSceneDataProvider` | `SceneWorldDepthTests` | `static void TestSceneManagerRealSceneDataProvider()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 493 |
| `TestSceneManagerRealSingle` | `SceneWorldDepthTests` | `static void TestSceneManagerRealSingle()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 412 |
| `TestSceneManagerRealUnloadAdditive` | `SceneWorldDepthTests` | `static void TestSceneManagerRealUnloadAdditive()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 453 |
| `TestSceneManagerSwitchPopStack` | `SceneWorldDepthTests` | `static void TestSceneManagerSwitchPopStack()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 112 |
| `TestSceneRealCtor` | `UnitySceneManagerDepthTests` | `static void TestSceneRealCtor()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 55 |
| `TestSceneRealDefaults` | `UnitySceneManagerDepthTests` | `static void TestSceneRealDefaults()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 42 |
| `TestSceneSerializerSaveLoadRoundtrip` | `SceneTests` | `static void TestSceneSerializerSaveLoadRoundtrip(string tempRoot)` | `YamaEngine.Tests/SceneTests.cs` | 14 |
| `TestSceneUpdateAdvancesTime` | `CelGame2DDepthTests` | `static void TestSceneUpdateAdvancesTime()` | `YamaEngine.Tests/CelGame2DDepthTests.cs` | 23 |
| `TestSceneUpdateDrivesComponents` | `SceneTreeTests` | `static void TestSceneUpdateDrivesComponents()` | `YamaEngine.Tests/SceneTreeTests.cs` | 345 |
| `TestScheduleActivityByHour` | `NpcTests` | `static void TestScheduleActivityByHour()` | `YamaEngine.Tests/NpcTests.cs` | 120 |
| `TestScheduleActivityCrossMidnight` | `NpcTests` | `static void TestScheduleActivityCrossMidnight()` | `YamaEngine.Tests/NpcTests.cs` | 129 |
| `TestScheduleDependencyOrdering` | `JobsTests` | `static void TestScheduleDependencyOrdering()` | `YamaEngine.Tests/JobsTests.cs` | 42 |
| `TestSchedulerNoDependencyKeepsRegistrationOrder` | `TestTag` | `static void TestSchedulerNoDependencyKeepsRegistrationOrder()` | `YamaEngine.Tests/ECSTests.cs` | 119 |
| `TestSchedulerRespectsDependencyChain` | `TestTag` | `static void TestSchedulerRespectsDependencyChain()` | `YamaEngine.Tests/ECSTests.cs` | 99 |
| `TestSchedulerSkipsDisabledSystem` | `TestTag` | `static void TestSchedulerSkipsDisabledSystem()` | `YamaEngine.Tests/ECSTests.cs` | 133 |
| `TestScreenSizeThresholdsMonotonicDecrease` | `LODDepthTests` | `static void TestScreenSizeThresholdsMonotonicDecrease()` | `YamaEngine.Tests/LODDepthTests.cs` | 137 |
| `TestScreenToWorldCenter` | `CelCameraProjectionDepthTests` | `static void TestScreenToWorldCenter()` | `YamaEngine.Tests/CelCameraProjectionDepthTests.cs` | 57 |
| `TestScriptAbiIsCompiledIntoSameAssembly` | `RepoContractTests` | `void TestScriptAbiIsCompiledIntoSameAssembly()` | `YamaEngine.Tests/RepoContractTests.cs` | 174 |
| `TestScriptBackendValues` | `UnityBuildPipelineDepthTests` | `static void TestScriptBackendValues()` | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 44 |
| `TestScriptRegistryAndBinding` | `ScriptAbiTests` | `static void TestScriptRegistryAndBinding()` | `YamaEngine.Tests/ScriptAbiTests.cs` | 96 |
| `TestScriptVariantRoundtrip` | `ScriptAbiTests` | `static void TestScriptVariantRoundtrip()` | `YamaEngine.Tests/ScriptAbiTests.cs` | 18 |
| `TestSculptGrabBrushMovesVerticesWithFalloffAndMask` | `SculptTests` | `static void TestSculptGrabBrushMovesVerticesWithFalloffAndMask()` | `YamaEngine.Tests/SculptTests.cs` | 52 |
| `TestSculptInflateBrushMovesVerticesAlongNormals` | `SculptTests` | `static void TestSculptInflateBrushMovesVerticesAlongNormals()` | `YamaEngine.Tests/SculptTests.cs` | 13 |
| `TestSculptSmoothBrushReducesSurfaceNoise` | `SculptTests` | `static void TestSculptSmoothBrushReducesSurfaceNoise()` | `YamaEngine.Tests/SculptTests.cs` | 32 |
| `TestSearchActionDefaults` | `AIControllerDepthTests` | `static void TestSearchActionDefaults()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 296 |
| `TestSeekBehaviorDrivesTowardTarget` | `AITests` | `static void TestSeekBehaviorDrivesTowardTarget()` | `YamaEngine.Tests/AITests.cs` | 96 |
| `TestSeekBehaviorMovesTowardTarget` | `MassCrowdDepthTests` | `static void TestSeekBehaviorMovesTowardTarget()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 263 |
| `TestSegmentInterpolationPose` | `BlendSpace3DTests` | `static void TestSegmentInterpolationPose()` | `YamaEngine.Tests/BlendSpace3DTests.cs` | 99 |
| `TestSelectLodBoundaryPrecision` | `StreamingTests` | `static void TestSelectLodBoundaryPrecision()` | `YamaEngine.Tests/StreamingTests.cs` | 345 |
| `TestSelectLodDistanceBranches` | `StreamingTests` | `static void TestSelectLodDistanceBranches()` | `YamaEngine.Tests/StreamingTests.cs` | 323 |
| `TestSelectorAllFailure` | `CelBehaviorTreeV2DepthTests` | `static void TestSelectorAllFailure()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 219 |
| `TestSelectorFallsThroughFailure` | `CelBehaviorTreeV2DepthTests` | `static void TestSelectorFallsThroughFailure()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 231 |
| `TestSelectorFirstSuccess` | `CelBehaviorTreeV2DepthTests` | `static void TestSelectorFirstSuccess()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 206 |
| `TestSelfResearchBoundarySpdxCoversEveryPackageReference` | `RepoContractTests` | `void TestSelfResearchBoundarySpdxCoversEveryPackageReference()` | `YamaEngine.Tests/RepoContractTests.cs` | 183 |
| `TestSenseChannelFlags` | `EnhancedPerceptionDepthTests` | `static void TestSenseChannelFlags()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 30 |
| `TestSeparationBehaviorPushesAwayFromNeighbors` | `AITests` | `static void TestSeparationBehaviorPushesAwayFromNeighbors()` | `YamaEngine.Tests/AITests.cs` | 126 |
| `TestSequenceAllSuccess` | `CelBehaviorTreeV2DepthTests` | `static void TestSequenceAllSuccess()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 159 |
| `TestSequenceFailure` | `CelBehaviorTreeV2DepthTests` | `static void TestSequenceFailure()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 169 |
| `TestSequenceRunningCarriesOver` | `CelBehaviorTreeV2DepthTests` | `static void TestSequenceRunningCarriesOver()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 180 |
| `TestSequenceStaysRunningUntilAllDone` | `CelBehaviorTreeV2DepthTests` | `static void TestSequenceStaysRunningUntilAllDone()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 190 |
| `TestSerializeFieldDefaults` | `UnityEditorSerializationDepthTests` | `static void TestSerializeFieldDefaults()` | `ci/quarantine-tests/UnityEditorSerializationDepthTests.cs` | 18 |
| `TestSerializeFieldNotMultiple` | `UnityEditorSerializationDepthTests` | `static void TestSerializeFieldNotMultiple()` | `ci/quarantine-tests/UnityEditorSerializationDepthTests.cs` | 97 |
| `TestSerializeFieldRange` | `UnityEditorSerializationDepthTests` | `static void TestSerializeFieldRange()` | `ci/quarantine-tests/UnityEditorSerializationDepthTests.cs` | 36 |
| `TestSerializeFieldTooltipCtor` | `UnityEditorSerializationDepthTests` | `static void TestSerializeFieldTooltipCtor()` | `ci/quarantine-tests/UnityEditorSerializationDepthTests.cs` | 27 |
| `TestSerializeFieldUsageOnField` | `UnityEditorSerializationDepthTests` | `static void TestSerializeFieldUsageOnField()` | `ci/quarantine-tests/UnityEditorSerializationDepthTests.cs` | 85 |
| `TestSerializedTypeEnum` | `BinarySerializerDepthTests` | `static void TestSerializedTypeEnum()` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 380 |
| `TestSerializerWrongTypeThrows` | `ResourceSaverTests` | `static void TestSerializerWrongTypeThrows()` | `YamaEngine.Tests/ResourceSaverTests.cs` | 156 |
| `TestSetActiveScene` | `UnitySceneManagerDepthTests` | `static void TestSetActiveScene()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 150 |
| `TestSetActiveSceneUnloadedThrows` | `UnitySceneManagerDepthTests` | `static void TestSetActiveSceneUnloadedThrows()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 163 |
| `TestSetActiveTogglesEnableDisable` | `CounterComponent` | `static void TestSetActiveTogglesEnableDisable()` | `YamaEngine.Tests/SceneObjectTests.cs` | 27 |
| `TestSetAndGetFps` | `AnimatedSpriteEditorTests` | `static void TestSetAndGetFps()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 70 |
| `TestSetAndGetLoop` | `AnimatedSpriteEditorTests` | `static void TestSetAndGetLoop()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 79 |
| `TestSetBlackboardBool` | `CelStateTreeDepthTests` | `static void TestSetBlackboardBool()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 174 |
| `TestSetBlackboardEntityId` | `CelStateTreeDepthTests` | `static void TestSetBlackboardEntityId()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 217 |
| `TestSetBlackboardFloat` | `CelStateTreeDepthTests` | `static void TestSetBlackboardFloat()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 192 |
| `TestSetBlackboardInt` | `CelStateTreeDepthTests` | `static void TestSetBlackboardInt()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 184 |
| `TestSetBlackboardString` | `CelStateTreeDepthTests` | `static void TestSetBlackboardString()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 200 |
| `TestSetBlackboardVector3` | `CelStateTreeDepthTests` | `static void TestSetBlackboardVector3()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 208 |
| `TestSetCellNegativeErases` | `TileMapTests` | `static void TestSetCellNegativeErases()` | `YamaEngine.Tests/TileMapTests.cs` | 56 |
| `TestSetClipMode` | `CanvasItemClipTests` | `static void TestSetClipMode()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 51 |
| `TestSetGetCell` | `TileMapTests` | `static void TestSetGetCell()` | `YamaEngine.Tests/TileMapTests.cs` | 31 |
| `TestSetGetEraseCell` | `TileMapDepthTests` | `static void TestSetGetEraseCell()` | `YamaEngine.Tests/TileMapDepthTests.cs` | 91 |
| `TestSetGetFrameRegion` | `AnimatedSpriteEditorTests` | `static void TestSetGetFrameRegion()` | `YamaEngine.Tests/AnimatedSpriteEditorTests.cs` | 126 |
| `TestSetParallel` | `TweenLifecycleTests` | `static void TestSetParallel()` | `YamaEngine.Tests/TweenLifecycleTests.cs` | 155 |
| `TestSetParameterMarksDirty` | `ShaderMaterialTests` | `static void TestSetParameterMarksDirty()` | `YamaEngine.Tests/ShaderMaterialTests.cs` | 73 |
| `TestSetPoseChain` | `CelSkeletalAnimation2DDepthTests` | `static void TestSetPoseChain()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 65 |
| `TestSetPoseRotationChain` | `CelSkeletalAnimation2DDepthTests` | `static void TestSetPoseRotationChain()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 83 |
| `TestSetStaticZeroMass` | `CelPhysics2DDepthTests` | `static void TestSetStaticZeroMass()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 67 |
| `TestSetVariableStoresComputedValue` | `VisualBlueprintRuntimeTests` | `static void TestSetVariableStoresComputedValue()` | `YamaEngine.Tests/VisualBlueprintRuntimeTests.cs` | 95 |
| `TestSettingsBlendEnumByPriority` | `PostProcessVolumeDepthTests` | `static void TestSettingsBlendEnumByPriority()` | `YamaEngine.Tests/PostProcessVolumeDepthTests.cs` | 291 |
| `TestSettingsBlendPriorityAndWeight` | `PostProcessVolumeDepthTests` | `static void TestSettingsBlendPriorityAndWeight()` | `YamaEngine.Tests/PostProcessVolumeDepthTests.cs` | 253 |
| `TestSettingsBlendSingleOverride` | `PostProcessVolumeDepthTests` | `static void TestSettingsBlendSingleOverride()` | `YamaEngine.Tests/PostProcessVolumeDepthTests.cs` | 217 |
| `TestSettingsDefaults` | `UnityColorGradingDepthTests` | `static void TestSettingsDefaults()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 75 |
| `TestShaderCacheHitOnSecondCompile` | `ShaderCompileIntegrationTests` | `static void TestShaderCacheHitOnSecondCompile()` | `YamaEngine.Tests/ShaderCompileIntegrationTests.cs` | 104 |
| `TestShaderCompileKeywordVariantDistinct` | `ShaderCompileIntegrationTests` | `static void TestShaderCompileKeywordVariantDistinct()` | `YamaEngine.Tests/ShaderCompileIntegrationTests.cs` | 89 |
| `TestShaderDeclareChain` | `ShaderMaterialTests` | `static void TestShaderDeclareChain()` | `YamaEngine.Tests/ShaderMaterialTests.cs` | 54 |
| `TestShaderDeclareUniform` | `ShaderMaterialTests` | `static void TestShaderDeclareUniform()` | `YamaEngine.Tests/ShaderMaterialTests.cs` | 33 |
| `TestShaderDefaultMode` | `ShaderMaterialTests` | `static void TestShaderDefaultMode()` | `YamaEngine.Tests/ShaderMaterialTests.cs` | 45 |
| `TestShadowBiasDefault` | `UnityLightingDepthTests` | `static void TestShadowBiasDefault()` | `YamaEngine.Tests/UnityLightingDepthTests.cs` | 77 |
| `TestShapeBoundsAndCenter` | `CelZoneGraphDepthTests` | `static void TestShapeBoundsAndCenter()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 123 |
| `TestShapeBox` | `CelParticleSystem2DDepthTests` | `static void TestShapeBox()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 314 |
| `TestShapeCircle` | `CelParticleSystem2DDepthTests` | `static void TestShapeCircle()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 295 |
| `TestShapeContainsPoint` | `CelZoneGraphDepthTests` | `static void TestShapeContainsPoint()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 138 |
| `TestShapeOffset` | `Area2DTests` | `static void TestShapeOffset()` | `YamaEngine.Tests/Area2DTests.cs` | 136 |
| `TestShouldLoadByDistance` | `StreamingTests` | `static void TestShouldLoadByDistance()` | `YamaEngine.Tests/StreamingTests.cs` | 364 |
| `TestShutdownClears` | `DataAssetDepthTests` | `static void TestShutdownClears()` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 472 |
| `TestSightSenseDetectsTarget` | `EnhancedPerceptionDepthTests` | `static void TestSightSenseDetectsTarget()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 434 |
| `TestSightSenseMissesBehind` | `EnhancedPerceptionDepthTests` | `static void TestSightSenseMissesBehind()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 455 |
| `TestSignalBusIsolation` | `ScriptAbiTests` | `static void TestSignalBusIsolation()` | `YamaEngine.Tests/ScriptAbiTests.cs` | 71 |
| `TestSignalConnectEmitOrder` | `CounterComponent` | `static void TestSignalConnectEmitOrder()` | `YamaEngine.Tests/SceneObjectTests.cs` | 262 |
| `TestSignalDisconnectAndHasSignal` | `CounterComponent` | `static void TestSignalDisconnectAndHasSignal()` | `YamaEngine.Tests/SceneObjectTests.cs` | 301 |
| `TestSignalOneShotAndArgs` | `CounterComponent` | `static void TestSignalOneShotAndArgs()` | `YamaEngine.Tests/SceneObjectTests.cs` | 279 |
| `TestSimBridgeBurstBecomesNpcThreatBelief` | `SimulationBridgeTests` | `static void TestSimBridgeBurstBecomesNpcThreatBelief()` | `ci/quarantine-tests/SimulationBridgeTests.cs` | 27 |
| `TestSimBridgeCellToWorldIsStable` | `SimulationBridgeTests` | `static void TestSimBridgeCellToWorldIsStable()` | `ci/quarantine-tests/SimulationBridgeTests.cs` | 103 |
| `TestSimBridgeChemPerceptIsValenced` | `SimulationBridgeTests` | `static void TestSimBridgeChemPerceptIsValenced()` | `ci/quarantine-tests/SimulationBridgeTests.cs` | 45 |
| `TestSimBridgeConservationGatePasses` | `SimulationBridgeTests` | `static void TestSimBridgeConservationGatePasses()` | `ci/quarantine-tests/SimulationBridgeTests.cs` | 58 |
| `TestSimBridgeEventBacklogIsBoundedAndReported` | `SimulationBridgeTests` | `static void TestSimBridgeEventBacklogIsBoundedAndReported()` | `ci/quarantine-tests/SimulationBridgeTests.cs` | 151 |
| `TestSimBridgeEventsAreNeverBridgedTwice` | `SimulationBridgeTests` | `static void TestSimBridgeEventsAreNeverBridgedTwice()` | `ci/quarantine-tests/SimulationBridgeTests.cs` | 130 |
| `TestSimBridgeGateRejectsBadReport` | `SimulationBridgeTests` | `static void TestSimBridgeGateRejectsBadReport()` | `ci/quarantine-tests/SimulationBridgeTests.cs` | 68 |
| `TestSimBridgeHeatRequestsAreValidated` | `SimulationBridgeTests` | `static void TestSimBridgeHeatRequestsAreValidated()` | `ci/quarantine-tests/SimulationBridgeTests.cs` | 12 |
| `TestSimBridgeIsDeterministicFromSnapshot` | `SimulationBridgeTests` | `static void TestSimBridgeIsDeterministicFromSnapshot()` | `ci/quarantine-tests/SimulationBridgeTests.cs` | 92 |
| `TestSimBridgeSnapshotRoundtripIsExact` | `SimulationBridgeTests` | `static void TestSimBridgeSnapshotRoundtripIsExact()` | `ci/quarantine-tests/SimulationBridgeTests.cs` | 78 |
| `TestSimChaosIsDeterministic` | `SimulationBridgeTests` | `static void TestSimChaosIsDeterministic()` | `ci/quarantine-tests/SimulationBridgeTests.cs` | 123 |
| `TestSimChaosRejectsNonFiniteAndStaysFinite` | `SimulationBridgeTests` | `static void TestSimChaosRejectsNonFiniteAndStaysFinite()` | `ci/quarantine-tests/SimulationBridgeTests.cs` | 114 |
| `TestSimDeathEvents` | `FlowVFXDepthTests` | `static void TestSimDeathEvents()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 483 |
| `TestSimFullPipelineColorFade` | `FlowVFXDepthTests` | `static void TestSimFullPipelineColorFade()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 509 |
| `TestSimGravityAndCull` | `FlowVFXDepthTests` | `static void TestSimGravityAndCull()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 458 |
| `TestSimParticleBudget` | `FlowVFXDepthTests` | `static void TestSimParticleBudget()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 552 |
| `TestSimPauseStop` | `FlowVFXDepthTests` | `static void TestSimPauseStop()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 441 |
| `TestSimSpawnerRate` | `FlowVFXDepthTests` | `static void TestSimSpawnerRate()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 422 |
| `TestSimTotalSpawned` | `FlowVFXDepthTests` | `static void TestSimTotalSpawned()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 566 |
| `TestSimpleDirectionalFullMagnitude` | `BlendTree2DModeTests` | `static void TestSimpleDirectionalFullMagnitude()` | `YamaEngine.Tests/BlendTree2DModeTests.cs` | 64 |
| `TestSimpleDirectionalMagnitudeScale` | `BlendTree2DModeTests` | `static void TestSimpleDirectionalMagnitudeScale()` | `YamaEngine.Tests/BlendTree2DModeTests.cs` | 47 |
| `TestSimpleDirectionalSampleNoTranslation` | `BlendTree2DModeTests` | `static void TestSimpleDirectionalSampleNoTranslation()` | `YamaEngine.Tests/BlendTree2DModeTests.cs` | 151 |
| `TestSimpleDirectionalZeroVectorNoMotion` | `BlendTree2DModeTests` | `static void TestSimpleDirectionalZeroVectorNoMotion()` | `YamaEngine.Tests/BlendTree2DModeTests.cs` | 26 |
| `TestSimplePathOffset` | `Navigation2DTests` | `static void TestSimplePathOffset()` | `YamaEngine.Tests/Navigation2DTests.cs` | 180 |
| `TestSimplePathWorldCoords` | `Navigation2DTests` | `static void TestSimplePathWorldCoords()` | `YamaEngine.Tests/Navigation2DTests.cs` | 167 |
| `TestSimplifierReducesTriangles` | `LODDepthTests` | `static void TestSimplifierReducesTriangles()` | `YamaEngine.Tests/LODDepthTests.cs` | 103 |
| `TestSingleJobCompleteSemantics` | `JobsTests` | `static void TestSingleJobCompleteSemantics()` | `YamaEngine.Tests/JobsTests.cs` | 110 |
| `TestSitInteractionDefaults` | `SmartObjectsDepthTests` | `static void TestSitInteractionDefaults()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 717 |
| `TestSizeDeltaRoundTrip` | `UILayoutDepthTests` | `static void TestSizeDeltaRoundTrip()` | `YamaEngine.Tests/UILayoutDepthTests.cs` | 33 |
| `TestSizeInterpolation` | `CelParticleSystem2DDepthTests` | `static void TestSizeInterpolation()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 106 |
| `TestSizeModuleIndependentAxes` | `ShurikenParticleDepthTests` | `static void TestSizeModuleIndependentAxes()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 443 |
| `TestSizeModuleOverLifetime` | `ShurikenParticleDepthTests` | `static void TestSizeModuleOverLifetime()` | `YamaEngine.Tests/ShurikenParticleDepthTests.cs` | 419 |
| `TestSkeletonAddBoneOrder` | `CelSkeletalAnimation2DDepthTests` | `static void TestSkeletonAddBoneOrder()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 49 |
| `TestSkeletonCreateBipedHierarchy` | `AnimationTests` | `static void TestSkeletonCreateBipedHierarchy()` | `YamaEngine.Tests/AnimationTests.cs` | 20 |
| `TestSkeletonRoundtripWithMeta` | `AnimationTests` | `static void TestSkeletonRoundtripWithMeta(string tempRoot)` | `YamaEngine.Tests/AnimationTests.cs` | 36 |
| `TestSkinBindingAutoWeightsAreNormalized` | `AnimationTests` | `static void TestSkinBindingAutoWeightsAreNormalized()` | `YamaEngine.Tests/AnimationTests.cs` | 57 |
| `TestSkinningBlend` | `CelSkeletalAnimation2DDepthTests` | `static void TestSkinningBlend()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 127 |
| `TestSkinningNoWeights` | `CelSkeletalAnimation2DDepthTests` | `static void TestSkinningNoWeights()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 115 |
| `TestSkyColorHorizonBrighter` | `AtmosphericScatteringDepthTests` | `static void TestSkyColorHorizonBrighter()` | `YamaEngine.Tests/AtmosphericScatteringDepthTests.cs` | 82 |
| `TestSleepOnLowVelocity` | `RigidBody2DTests` | `static void TestSleepOnLowVelocity()` | `YamaEngine.Tests/RigidBody2DTests.cs` | 111 |
| `TestSleepingSkipsStep` | `RigidBody2DTests` | `static void TestSleepingSkipsStep()` | `YamaEngine.Tests/RigidBody2DTests.cs` | 239 |
| `TestSlideAlongWall` | `KinematicBody2DTests` | `static void TestSlideAlongWall()` | `YamaEngine.Tests/KinematicBody2DTests.cs` | 139 |
| `TestSliderDragUpdatesValue` | `UIControlsDepthTests` | `static void TestSliderDragUpdatesValue()` | `YamaEngine.Tests/UIControlsDepthTests.cs` | 138 |
| `TestSliderScroll` | `UIControlsDepthTests` | `static void TestSliderScroll()` | `YamaEngine.Tests/UIControlsDepthTests.cs` | 172 |
| `TestSliderStepSize` | `UIControlsDepthTests` | `static void TestSliderStepSize()` | `YamaEngine.Tests/UIControlsDepthTests.cs` | 161 |
| `TestSlotDefaults` | `SmartObjectsDepthTests` | `static void TestSlotDefaults()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 95 |
| `TestSlotRefEquality` | `SmartObjectsDepthTests` | `static void TestSlotRefEquality()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 73 |
| `TestSlotRefToString` | `SmartObjectsDepthTests` | `static void TestSlotRefToString()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 85 |
| `TestSlotRefValidity` | `SmartObjectsDepthTests` | `static void TestSlotRefValidity()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 65 |
| `TestSlotStateValues` | `SmartObjectsDepthTests` | `static void TestSlotStateValues()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 48 |
| `TestSlotWorldTransform` | `SmartObjectsDepthTests` | `static void TestSlotWorldTransform()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 197 |
| `TestSlotWorldTransformWithRotation` | `SmartObjectsDepthTests` | `static void TestSlotWorldTransformWithRotation()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 240 |
| `TestSlotWorldTransformWithScale` | `SmartObjectsDepthTests` | `static void TestSlotWorldTransformWithScale()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 221 |
| `TestSlowTapTriggerRequiresMinHoldTime` | `InputTests` | `static void TestSlowTapTriggerRequiresMinHoldTime()` | `YamaEngine.Tests/InputTests.cs` | 230 |
| `TestSmellSenseDropScent` | `EnhancedPerceptionDepthTests` | `static void TestSmellSenseDropScent()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 516 |
| `TestSmoothModifierEMAConverges` | `InputTests` | `static void TestSmoothModifierEMAConverges()` | `YamaEngine.Tests/InputTests.cs` | 131 |
| `TestSmoothnessToRoughnessMapping` | `StandardShaderDepthTests` | `static void TestSmoothnessToRoughnessMapping()` | `YamaEngine.Tests/StandardShaderDepthTests.cs` | 80 |
| `TestSnapshotLinearTransition` | `AudioMixerDepthTests` | `static void TestSnapshotLinearTransition()` | `YamaEngine.Tests/AudioMixerDepthTests.cs` | 70 |
| `TestSnapshotLoadUnknownReturnsFalse` | `AudioMixerDepthTests` | `static void TestSnapshotLoadUnknownReturnsFalse()` | `YamaEngine.Tests/AudioMixerDepthTests.cs` | 62 |
| `TestSnapshotSaveLoadInstant` | `AudioMixerDepthTests` | `static void TestSnapshotSaveLoadInstant()` | `YamaEngine.Tests/AudioMixerDepthTests.cs` | 49 |
| `TestSocialSimulationCooldownSuppressesRepeat` | `NpcBrainTests` | `static void TestSocialSimulationCooldownSuppressesRepeat()` | `YamaEngine.Tests/NpcBrainTests.cs` | 354 |
| `TestSocialSimulationGeneratesEventForNearbySocialPair` | `NpcBrainTests` | `static void TestSocialSimulationGeneratesEventForNearbySocialPair()` | `YamaEngine.Tests/NpcBrainTests.cs` | 313 |
| `TestSocialSimulationRespectsRadiusAndActivity` | `NpcBrainTests` | `static void TestSocialSimulationRespectsRadiusAndActivity()` | `YamaEngine.Tests/NpcBrainTests.cs` | 334 |
| `TestSocialSimulationTriggersConversation` | `NpcBrainTests` | `static void TestSocialSimulationTriggersConversation()` | `YamaEngine.Tests/NpcBrainTests.cs` | 475 |
| `TestSoftPtrDefault` | `AssetHandleDepthTests` | `static void TestSoftPtrDefault()` | `YamaEngine.Tests/AssetHandleDepthTests.cs` | 185 |
| `TestSoftPtrLazyLoad` | `AssetHandleDepthTests` | `static void TestSoftPtrLazyLoad()` | `YamaEngine.Tests/AssetHandleDepthTests.cs` | 195 |
| `TestSoftPtrSetHandleResetsCache` | `AssetHandleDepthTests` | `static void TestSoftPtrSetHandleResetsCache()` | `YamaEngine.Tests/AssetHandleDepthTests.cs` | 226 |
| `TestSoftwareBackendCapturesPcm` | `AudioBackendTests` | `static void TestSoftwareBackendCapturesPcm()` | `YamaEngine.Tests/AudioBackendTests.cs` | 21 |
| `TestSoftwareBackendClearAndShutdown` | `AudioBackendTests` | `static void TestSoftwareBackendClearAndShutdown()` | `YamaEngine.Tests/AudioBackendTests.cs` | 70 |
| `TestSoftwareBackendExportWav16` | `AudioBackendTests` | `static void TestSoftwareBackendExportWav16()` | `YamaEngine.Tests/AudioBackendTests.cs` | 42 |
| `TestSolidOutOfBounds` | `Navigation2DTests` | `static void TestSolidOutOfBounds()` | `YamaEngine.Tests/Navigation2DTests.cs` | 65 |
| `TestSolidStartOrEnd` | `Navigation2DTests` | `static void TestSolidStartOrEnd()` | `YamaEngine.Tests/Navigation2DTests.cs` | 116 |
| `TestSolidToggle` | `Navigation2DTests` | `static void TestSolidToggle()` | `YamaEngine.Tests/Navigation2DTests.cs` | 55 |
| `TestSolveLP_NoConstraintSpeedClamp` | `ORCAAvoidanceTests` | `static void TestSolveLP_NoConstraintSpeedClamp()` | `YamaEngine.Tests/ORCAAvoidanceTests.cs` | 82 |
| `TestSolveLP_ProjectsOntoConstraint` | `ORCAAvoidanceTests` | `static void TestSolveLP_ProjectsOntoConstraint()` | `YamaEngine.Tests/ORCAAvoidanceTests.cs` | 67 |
| `TestSortByMaterial` | `FlowVFXDepthTests` | `static void TestSortByMaterial()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 148 |
| `TestSortDistanceDescending` | `FlowVFXDepthTests` | `static void TestSortDistanceDescending()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 125 |
| `TestSortLifeAscending` | `FlowVFXDepthTests` | `static void TestSortLifeAscending()` | `YamaEngine.Tests/FlowVFXDepthTests.cs` | 138 |
| `TestSorterBatchByTextureThenZ` | `CelRendering2DDepthTests` | `static void TestSorterBatchByTextureThenZ()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 72 |
| `TestSorterEmptyInput` | `CelRendering2DDepthTests` | `static void TestSorterEmptyInput()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 94 |
| `TestSorterYOrder` | `CelRendering2DDepthTests` | `static void TestSorterYOrder()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 40 |
| `TestSorterZOrder` | `CelRendering2DDepthTests` | `static void TestSorterZOrder()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 23 |
| `TestSorterZTieBreakX` | `CelRendering2DDepthTests` | `static void TestSorterZTieBreakX()` | `YamaEngine.Tests/CelRendering2DDepthTests.cs` | 56 |
| `TestSpaceConversionRoundtrip` | `ControlRigEvaluationTests` | `static void TestSpaceConversionRoundtrip()` | `YamaEngine.Tests/ControlRigEvaluationTests.cs` | 182 |
| `TestSpanClone` | `NavMeshBakingRealDepthTests` | `static void TestSpanClone()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 298 |
| `TestSpanDefaults` | `NavMeshBakingRealDepthTests` | `static void TestSpanDefaults()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 282 |
| `TestSpanHeight` | `NavMeshBakingRealDepthTests` | `static void TestSpanHeight()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 292 |
| `TestSparseSetNegativeIdRejected` | `FoundationalDepthTests` | `static void TestSparseSetNegativeIdRejected()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 125 |
| `TestSparseSetSwapRemovePreservesDense` | `TestTag` | `static void TestSparseSetSwapRemovePreservesDense()` | `YamaEngine.Tests/ECSTests.cs` | 36 |
| `TestSparseSetVersionInvalidationAndRecycle` | `TestTag` | `static void TestSparseSetVersionInvalidationAndRecycle()` | `YamaEngine.Tests/ECSTests.cs` | 62 |
| `TestSparseShadowAtlasSchedulerAllocatesPagesByLightPriority` | `RenderTests` | `static void TestSparseShadowAtlasSchedulerAllocatesPagesByLightPriority()` | `YamaEngine.Tests/RenderTests.cs` | 221 |
| `TestSparseShadowAtlasSchedulerRejectsInvalidBudget` | `RenderTests` | `static void TestSparseShadowAtlasSchedulerRejectsInvalidBudget()` | `YamaEngine.Tests/RenderTests.cs` | 312 |
| `TestSparseShadowAtlasSchedulerSkipsZeroPageRequest` | `RenderTests` | `static void TestSparseShadowAtlasSchedulerSkipsZeroPageRequest()` | `YamaEngine.Tests/RenderTests.cs` | 294 |
| `TestSpatialHashAddLaneNear` | `CelZoneGraphDepthTests` | `static void TestSpatialHashAddLaneNear()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 165 |
| `TestSpatialHashCellSize` | `CelZoneGraphDepthTests` | `static void TestSpatialHashCellSize()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 154 |
| `TestSpatialHashGridQueryAndPairs` | `BroadphaseRealTests` | `static void TestSpatialHashGridQueryAndPairs()` | `YamaEngine.Tests/BroadphaseRealTests.cs` | 75 |
| `TestSpatialHashGridSeparatesDisjointCells` | `BroadphaseRealTests` | `static void TestSpatialHashGridSeparatesDisjointCells()` | `YamaEngine.Tests/BroadphaseRealTests.cs` | 106 |
| `TestSpatializerDistanceAttenuation` | `AudioMixerDepthTests` | `static void TestSpatializerDistanceAttenuation()` | `YamaEngine.Tests/AudioMixerDepthTests.cs` | 134 |
| `TestSpatializerDoppler` | `AudioMixerDepthTests` | `static void TestSpatializerDoppler()` | `YamaEngine.Tests/AudioMixerDepthTests.cs` | 159 |
| `TestSpatializerPropagationDelay` | `AudioMixerDepthTests` | `static void TestSpatializerPropagationDelay()` | `YamaEngine.Tests/AudioMixerDepthTests.cs` | 178 |
| `TestSpatializerStereoPan` | `AudioMixerDepthTests` | `static void TestSpatializerStereoPan()` | `YamaEngine.Tests/AudioMixerDepthTests.cs` | 149 |
| `TestSpawnerDespawn` | `MassCrowdDepthTests` | `static void TestSpawnerDespawn()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 532 |
| `TestSpawnerDespawnUnknown` | `MassCrowdDepthTests` | `static void TestSpawnerDespawnUnknown()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 544 |
| `TestSpawnerSpawnAt` | `MassCrowdDepthTests` | `static void TestSpawnerSpawnAt()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 521 |
| `TestSpeedScaleReset` | `AnimationPlayerExtraDepthTests` | `static void TestSpeedScaleReset()` | `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs` | 209 |
| `TestSphereComputeWeight` | `PostProcessVolumeDepthTests` | `static void TestSphereComputeWeight()` | `YamaEngine.Tests/PostProcessVolumeDepthTests.cs` | 22 |
| `TestSphereShapeRaycast` | `RaycastShapeTests` | `static void TestSphereShapeRaycast()` | `YamaEngine.Tests/RaycastShapeTests.cs` | 23 |
| `TestSplatmapBilinearSample` | `TerrainDepthTests` | `static void TestSplatmapBilinearSample()` | `YamaEngine.Tests/TerrainDepthTests.cs` | 85 |
| `TestSplatmapSetClamp` | `TerrainDepthTests` | `static void TestSplatmapSetClamp()` | `YamaEngine.Tests/TerrainDepthTests.cs` | 75 |
| `TestSpotLightCone` | `UnityLightingDepthTests` | `static void TestSpotLightCone()` | `YamaEngine.Tests/UnityLightingDepthTests.cs` | 50 |
| `TestSpringIKConvergenceFlag` | `IKTests` | `static void TestSpringIKConvergenceFlag()` | `YamaEngine.Tests/IKTests.cs` | 263 |
| `TestSpringIKHighStiffnessMovesTowardTarget` | `IKTests` | `static void TestSpringIKHighStiffnessMovesTowardTarget()` | `YamaEngine.Tests/IKTests.cs` | 220 |
| `TestSpringIKZeroStiffnessChainStays` | `IKTests` | `static void TestSpringIKZeroStiffnessChainStays()` | `YamaEngine.Tests/IKTests.cs` | 247 |
| `TestSprite2DCenterGlobalWithOffset` | `Sprite2DCameraTests` | `static void TestSprite2DCenterGlobalWithOffset()` | `YamaEngine.Tests/Sprite2DCameraTests.cs` | 25 |
| `TestSprite2DFlipFlags` | `Sprite2DCameraTests` | `static void TestSprite2DFlipFlags()` | `YamaEngine.Tests/Sprite2DCameraTests.cs` | 35 |
| `TestSprite2DInheritsTransform` | `Sprite2DCameraTests` | `static void TestSprite2DInheritsTransform()` | `YamaEngine.Tests/Sprite2DCameraTests.cs` | 16 |
| `TestSpriteDataDefaults` | `CelShading2DDepthTests` | `static void TestSpriteDataDefaults()` | `YamaEngine.Tests/CelShading2DDepthTests.cs` | 275 |
| `TestSpriteFramesRegisterAndCount` | `Sprite2DCameraTests` | `static void TestSpriteFramesRegisterAndCount()` | `YamaEngine.Tests/Sprite2DCameraTests.cs` | 45 |
| `TestSquadCenterHealthCohesion` | `TacticalAnalysisTests` | `static void TestSquadCenterHealthCohesion()` | `YamaEngine.Tests/TacticalAnalysisTests.cs` | 52 |
| `TestSquadCohesionDropsWhenSpread` | `TacticalAnalysisTests` | `static void TestSquadCohesionDropsWhenSpread()` | `YamaEngine.Tests/TacticalAnalysisTests.cs` | 72 |
| `TestStackStability` | `PhysicsRealismTests` | `static void TestStackStability()` | `YamaEngine.Tests/PhysicsRealismTests.cs` | 323 |
| `TestStandardDefaults` | `StandardShaderDepthTests` | `static void TestStandardDefaults()` | `YamaEngine.Tests/StandardShaderDepthTests.cs` | 32 |
| `TestStartEndGameStateAndEvents` | `NetworkSessionManagerTests` | `static void TestStartEndGameStateAndEvents()` | `YamaEngine.Tests/NetworkSessionManagerTests.cs` | 109 |
| `TestStateAddTransition` | `CelFSMDepthTests` | `static void TestStateAddTransition()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 56 |
| `TestStateDefaults` | `CelAnimStateMachine2DDepthTests` | `static void TestStateDefaults()` | `YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs` | 27 |
| `TestStateDefaults` | `CelFSMDepthTests` | `static void TestStateDefaults()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 29 |
| `TestStateDrivenCameraOnStateChanged` | `UnityCinemachineDepthTests` | `static void TestStateDrivenCameraOnStateChanged()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 465 |
| `TestStateDrivenCameraSwitch` | `UnityCinemachineDepthTests` | `static void TestStateDrivenCameraSwitch()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 447 |
| `TestStateDurationExpiry` | `CelFSMDepthTests` | `static void TestStateDurationExpiry()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 66 |
| `TestStateEvaluateEnterConditions` | `CelStateTreeDepthTests` | `static void TestStateEvaluateEnterConditions()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 367 |
| `TestStateLifecycleCallbacks` | `CelFSMDepthTests` | `static void TestStateLifecycleCallbacks()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 40 |
| `TestStateLifecycleCallbacks` | `MecanimDepthTests` | `static void TestStateLifecycleCallbacks()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 295 |
| `TestStateMachineParameterSetters` | `MecanimDepthTests` | `static void TestStateMachineParameterSetters()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 78 |
| `TestStateMachineReset` | `MecanimDepthTests` | `static void TestStateMachineReset()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 381 |
| `TestStateSortTransitions` | `CelStateTreeDepthTests` | `static void TestStateSortTransitions()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 377 |
| `TestStateTreeTaskNpcIntentExecutesGoTo` | `NpcBrainWiringTests` | `static void TestStateTreeTaskNpcIntentExecutesGoTo()` | `YamaEngine.Tests/NpcBrainWiringTests.cs` | 119 |
| `TestStateTreeTaskNpcIntentFailsWithoutBrain` | `NpcBrainWiringTests` | `static void TestStateTreeTaskNpcIntentFailsWithoutBrain()` | `YamaEngine.Tests/NpcBrainWiringTests.cs` | 147 |
| `TestStaticBodyImmovable` | `CelPhysics2DDepthTests` | `static void TestStaticBodyImmovable()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 213 |
| `TestStaticFrictionBreaksAboveThreshold` | `PhysicsRealismTests` | `static void TestStaticFrictionBreaksAboveThreshold()` | `YamaEngine.Tests/PhysicsRealismTests.cs` | 245 |
| `TestStaticFrictionHoldsBelowThreshold` | `PhysicsRealismTests` | `static void TestStaticFrictionHoldsBelowThreshold()` | `YamaEngine.Tests/PhysicsRealismTests.cs` | 229 |
| `TestStaticImpulseNoEffect` | `CelPhysics2DDepthTests` | `static void TestStaticImpulseNoEffect()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 86 |
| `TestSteerTowards90Deg` | `MassCrowdDepthTests` | `static void TestSteerTowards90Deg()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 246 |
| `TestSteerTowardsAligned` | `MassCrowdDepthTests` | `static void TestSteerTowardsAligned()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 238 |
| `TestSteerTowardsZeroDir` | `MassCrowdDepthTests` | `static void TestSteerTowardsZeroDir()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 254 |
| `TestStepCurveHardSwitch` | `UtilityAIAndPathSmootherTests` | `static void TestStepCurveHardSwitch()` | `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs` | 58 |
| `TestStepModifierQuantizes` | `InputTests` | `static void TestStepModifierQuantizes()` | `YamaEngine.Tests/InputTests.cs` | 111 |
| `TestStimulusDefaults` | `EnhancedPerceptionDepthTests` | `static void TestStimulusDefaults()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 72 |
| `TestStop` | `TimerDepthTests` | `static void TestStop()` | `YamaEngine.Tests/TimerDepthTests.cs` | 78 |
| `TestStopClearsExecution` | `NpcBrainTests` | `static void TestStopClearsExecution()` | `YamaEngine.Tests/NpcBrainTests.cs` | 220 |
| `TestStopClearsQueue` | `AnimationPlayerExtraDepthTests` | `static void TestStopClearsQueue()` | `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs` | 193 |
| `TestStopResets` | `AnimationPlayerExtraDepthTests` | `static void TestStopResets()` | `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs` | 115 |
| `TestStraightPath` | `Navigation2DTests` | `static void TestStraightPath()` | `YamaEngine.Tests/Navigation2DTests.cs` | 73 |
| `TestStreamingGridForceLoadCell` | `StreamingTests` | `static void TestStreamingGridForceLoadCell()` | `YamaEngine.Tests/StreamingTests.cs` | 268 |
| `TestStreamingGridGetCellAt` | `StreamingTests` | `static void TestStreamingGridGetCellAt()` | `YamaEngine.Tests/StreamingTests.cs` | 253 |
| `TestStreamingGridGetCellsInRadius` | `StreamingTests` | `static void TestStreamingGridGetCellsInRadius()` | `YamaEngine.Tests/StreamingTests.cs` | 303 |
| `TestStreamingGridRegisterEntity` | `StreamingTests` | `static void TestStreamingGridRegisterEntity()` | `YamaEngine.Tests/StreamingTests.cs` | 281 |
| `TestStreamingOutMakesClusterInvisible` | `MicroClusterVisibilityTests` | `static void TestStreamingOutMakesClusterInvisible()` | `YamaEngine.Tests/MicroClusterVisibilityTests.cs` | 124 |
| `TestStreamingPriorityDistanceOrdering` | `StreamingTests` | `static void TestStreamingPriorityDistanceOrdering()` | `YamaEngine.Tests/StreamingTests.cs` | 38 |
| `TestStreamingPriorityFormula` | `StreamingTests` | `static void TestStreamingPriorityFormula()` | `YamaEngine.Tests/StreamingTests.cs` | 59 |
| `TestStreamingPriorityGameplayForced` | `StreamingTests` | `static void TestStreamingPriorityGameplayForced()` | `YamaEngine.Tests/StreamingTests.cs` | 22 |
| `TestStreamingPriorityHysteresis` | `StreamingTests` | `static void TestStreamingPriorityHysteresis()` | `YamaEngine.Tests/StreamingTests.cs` | 30 |
| `TestStreamingPriorityInViewBonus` | `StreamingTests` | `static void TestStreamingPriorityInViewBonus()` | `YamaEngine.Tests/StreamingTests.cs` | 48 |
| `TestStretchAnchor` | `UILayoutDepthTests` | `static void TestStretchAnchor()` | `YamaEngine.Tests/UILayoutDepthTests.cs` | 67 |
| `TestStringRoundTrip` | `BinarySerializerDepthTests` | `static void TestStringRoundTrip()` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 71 |
| `TestStructuredLoggerRedactsAndRoutesEntries` | `RuntimeInfrastructureTests` | `static void TestStructuredLoggerRedactsAndRoutesEntries()` | `YamaEngine.Tests/RuntimeInfrastructureTests.cs` | 91 |
| `TestStyleCascadeResolvesVariablesStatesAndSpecificity` | `RuntimeInfrastructureTests` | `static void TestStyleCascadeResolvesVariablesStatesAndSpecificity()` | `YamaEngine.Tests/RuntimeInfrastructureTests.cs` | 32 |
| `TestSwapchainImageCountSelection` | `VulkanBackendTests` | `static void TestSwapchainImageCountSelection()` | `YamaEngine.Tests/VulkanBackendTests.cs` | 294 |
| `TestSweepAndPruneDetectsOverlapAndPredictive` | `BroadphaseRealTests` | `static void TestSweepAndPruneDetectsOverlapAndPredictive()` | `YamaEngine.Tests/BroadphaseRealTests.cs` | 117 |
| `TestSwimFilter` | `NavMeshQueryRealDepthTests` | `static void TestSwimFilter()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 193 |
| `TestSwimFilter` | `NavMeshQueryTests` | `static void TestSwimFilter()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 370 |
| `TestSwizzleModifierReorders` | `InputTests` | `static void TestSwizzleModifierReorders()` | `YamaEngine.Tests/InputTests.cs` | 122 |
| `TestSymmetricNoMove` | `Camera2DDragMarginTests` | `static void TestSymmetricNoMove()` | `YamaEngine.Tests/Camera2DDragMarginTests.cs` | 140 |
| `TestSyncTimeoutConversion` | `VulkanBackendTests` | `static void TestSyncTimeoutConversion()` | `YamaEngine.Tests/VulkanBackendTests.cs` | 272 |
| `TestSystemAssignAndTick` | `CelStateTreeDepthTests` | `static void TestSystemAssignAndTick()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 602 |
| `TestSystemDefaults` | `CelStateTreeDepthTests` | `static void TestSystemDefaults()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 591 |
| `TestSystemDefaults` | `CelZoneGraphDepthTests` | `static void TestSystemDefaults()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 420 |
| `TestSystemDisabledComponent` | `CelStateTreeDepthTests` | `static void TestSystemDisabledComponent()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 640 |
| `TestSystemFindPathToPosition` | `CelZoneGraphDepthTests` | `static void TestSystemFindPathToPosition()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 485 |
| `TestSystemRegisterAgent` | `CelZoneGraphDepthTests` | `static void TestSystemRegisterAgent()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 441 |
| `TestSystemRegisterAgentIdempotent` | `CelZoneGraphDepthTests` | `static void TestSystemRegisterAgentIdempotent()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 453 |
| `TestSystemSetGraph` | `CelZoneGraphDepthTests` | `static void TestSystemSetGraph()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 430 |
| `TestSystemTickRateThrottling` | `CelStateTreeDepthTests` | `static void TestSystemTickRateThrottling()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 618 |
| `TestSystemUpdateBindsNearestLane` | `CelZoneGraphDepthTests` | `static void TestSystemUpdateBindsNearestLane()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 464 |
| `TestTagFlags` | `SmartObjectsDepthTests` | `static void TestTagFlags()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 40 |
| `TestTagValues` | `SmartObjectsDepthTests` | `static void TestTagValues()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 25 |
| `TestTapModifierShortPressOnly` | `InputTests` | `static void TestTapModifierShortPressOnly()` | `YamaEngine.Tests/InputTests.cs` | 174 |
| `TestTapTriggerNoPriorPressDoesNotFire` | `InputTests` | `static void TestTapTriggerNoPriorPressDoesNotFire()` | `YamaEngine.Tests/InputTests.cs` | 215 |
| `TestTargetChange` | `Camera2DSmoothingDepthTests` | `static void TestTargetChange()` | `YamaEngine.Tests/Camera2DSmoothingDepthTests.cs` | 134 |
| `TestTargetDefaults` | `EnhancedPerceptionDepthTests` | `static void TestTargetDefaults()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 50 |
| `TestTargetInsideMarginNoMove` | `Camera2DDragMarginTests` | `static void TestTargetInsideMarginNoMove()` | `YamaEngine.Tests/Camera2DDragMarginTests.cs` | 29 |
| `TestTargetOutsideMarginClamped` | `Camera2DDragMarginTests` | `static void TestTargetOutsideMarginClamped()` | `YamaEngine.Tests/Camera2DDragMarginTests.cs` | 41 |
| `TestTargetRoundTrip` | `Camera2DSmoothingDepthTests` | `static void TestTargetRoundTrip()` | `YamaEngine.Tests/Camera2DSmoothingDepthTests.cs` | 149 |
| `TestTargetSyncFromActor` | `EnhancedPerceptionDepthTests` | `static void TestTargetSyncFromActor()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 63 |
| `TestTaskDefaults` | `CelStateTreeDepthTests` | `static void TestTaskDefaults()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 119 |
| `TestTaskEnterExitToggle` | `CelStateTreeDepthTests` | `static void TestTaskEnterExitToggle()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 127 |
| `TestTaskExceptionBecomesError` | `CelBehaviorTreeV2DepthTests` | `static void TestTaskExceptionBecomesError()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 557 |
| `TestTaskLambda` | `CelBehaviorTreeV2DepthTests` | `static void TestTaskLambda()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 550 |
| `TestTemplatesAndExportContractsAreValid` | `RepoContractTests` | `void TestTemplatesAndExportContractsAreValid()` | `YamaEngine.Tests/RepoContractTests.cs` | 102 |
| `TestTetrahedralBarycentric` | `BlendSpace3DTests` | `static void TestTetrahedralBarycentric()` | `YamaEngine.Tests/BlendSpace3DTests.cs` | 41 |
| `TestTetrahedralizeValid` | `BlendSpace3DTests` | `static void TestTetrahedralizeValid()` | `YamaEngine.Tests/BlendSpace3DTests.cs` | 145 |
| `TestTextBlockDesiredSize` | `UIControlsDepthTests` | `static void TestTextBlockDesiredSize()` | `YamaEngine.Tests/UIControlsDepthTests.cs` | 283 |
| `TestTextSerializerEmpty` | `ResourceSaverTests` | `static void TestTextSerializerEmpty()` | `YamaEngine.Tests/ResourceSaverTests.cs` | 81 |
| `TestTextSerializerEscaping` | `ResourceSaverTests` | `static void TestTextSerializerEscaping()` | `YamaEngine.Tests/ResourceSaverTests.cs` | 71 |
| `TestTextSerializerRoundTrip` | `ResourceSaverTests` | `static void TestTextSerializerRoundTrip()` | `YamaEngine.Tests/ResourceSaverTests.cs` | 60 |
| `TestThirdPartyInventoryMatchesCsprojAndSubmodule` | `RepoContractTests` | `void TestThirdPartyInventoryMatchesCsprojAndSubmodule()` | `YamaEngine.Tests/RepoContractTests.cs` | 281 |
| `TestThreadedGetStatusUnknown` | `GodotResourceLoaderTests` | `static void TestThreadedGetStatusUnknown()` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 228 |
| `TestThreadedLoadCaches` | `GodotResourceLoaderTests` | `static void TestThreadedLoadCaches()` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 203 |
| `TestThreadedLoadFailed` | `GodotResourceLoaderTests` | `static void TestThreadedLoadFailed()` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 190 |
| `TestThreadedLoadFlow` | `GodotResourceLoaderTests` | `static void TestThreadedLoadFlow()` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 170 |
| `TestThreadedRequestDedup` | `GodotResourceLoaderTests` | `static void TestThreadedRequestDedup()` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 217 |
| `TestThreatClear` | `SpatialReasoningTests` | `static void TestThreatClear()` | `YamaEngine.Tests/SpatialReasoningTests.cs` | 133 |
| `TestThreatDecay` | `SpatialReasoningTests` | `static void TestThreatDecay()` | `YamaEngine.Tests/SpatialReasoningTests.cs` | 93 |
| `TestThreatFalloff` | `SpatialReasoningTests` | `static void TestThreatFalloff()` | `YamaEngine.Tests/SpatialReasoningTests.cs` | 55 |
| `TestThreatLosBlock` | `SpatialReasoningTests` | `static void TestThreatLosBlock()` | `YamaEngine.Tests/SpatialReasoningTests.cs` | 74 |
| `TestTickFleeMovesAwayFromThreat` | `NpcBrainTests` | `static void TestTickFleeMovesAwayFromThreat()` | `YamaEngine.Tests/NpcBrainTests.cs` | 195 |
| `TestTickGoToMovesNpcTowardsGoal` | `NpcBrainTests` | `static void TestTickGoToMovesNpcTowardsGoal()` | `YamaEngine.Tests/NpcBrainTests.cs` | 174 |
| `TestTickTalkToKeepsPosition` | `NpcBrainTests` | `static void TestTickTalkToKeepsPosition()` | `YamaEngine.Tests/NpcBrainTests.cs` | 210 |
| `TestTileCacheDefaults` | `AdvancedNavigationDepthTests` | `static void TestTileCacheDefaults()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 200 |
| `TestTileCacheLRUEviction` | `AdvancedNavigationDepthTests` | `static void TestTileCacheLRUEviction()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 248 |
| `TestTileCacheLoader` | `AdvancedNavigationDepthTests` | `static void TestTileCacheLoader()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 232 |
| `TestTileCacheMissNoLoader` | `AdvancedNavigationDepthTests` | `static void TestTileCacheMissNoLoader()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 224 |
| `TestTileCacheOverwrite` | `AdvancedNavigationDepthTests` | `static void TestTileCacheOverwrite()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 276 |
| `TestTileCachePutGet` | `AdvancedNavigationDepthTests` | `static void TestTileCachePutGet()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 209 |
| `TestTileCacheUnload` | `AdvancedNavigationDepthTests` | `static void TestTileCacheUnload()` | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 267 |
| `TestTileCustomData` | `TileMapDepthTests` | `static void TestTileCustomData()` | `YamaEngine.Tests/TileMapDepthTests.cs` | 57 |
| `TestTileCustomData` | `TileMapTests` | `static void TestTileCustomData()` | `YamaEngine.Tests/TileMapTests.cs` | 204 |
| `TestTileMapLayers` | `TileMapDepthTests` | `static void TestTileMapLayers()` | `YamaEngine.Tests/TileMapDepthTests.cs` | 71 |
| `TestTileNeighborBits` | `TileMapDepthTests` | `static void TestTileNeighborBits()` | `YamaEngine.Tests/TileMapDepthTests.cs` | 348 |
| `TestTileSaltInvalidatesRefs` | `NavMeshQueryTests` | `static void TestTileSaltInvalidatesRefs()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 488 |
| `TestTileSetAddGet` | `TileMapTests` | `static void TestTileSetAddGet()` | `YamaEngine.Tests/TileMapTests.cs` | 176 |
| `TestTileSetCRUD` | `TileMapDepthTests` | `static void TestTileSetCRUD()` | `YamaEngine.Tests/TileMapDepthTests.cs` | 22 |
| `TestTileSetRemove` | `TileMapTests` | `static void TestTileSetRemove()` | `YamaEngine.Tests/TileMapTests.cs` | 191 |
| `TestTiledLightDirectionalAlwaysIncluded` | `DeferredAdvancedPipelineTests` | `static void TestTiledLightDirectionalAlwaysIncluded()` | `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs` | 178 |
| `TestTiledLightNearLightAssignedToTile` | `DeferredAdvancedPipelineTests` | `static void TestTiledLightNearLightAssignedToTile()` | `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs` | 155 |
| `TestTimeAdvance` | `ShaderMaterialTests` | `static void TestTimeAdvance()` | `YamaEngine.Tests/ShaderMaterialTests.cs` | 158 |
| `TestTimeLeftZeroWhenStopped` | `TimerDepthTests` | `static void TestTimeLeftZeroWhenStopped()` | `YamaEngine.Tests/TimerDepthTests.cs` | 193 |
| `TestTimeManagerEditorStepAccumulation` | `CoreTests` | `static void TestTimeManagerEditorStepAccumulation()` | `YamaEngine.Tests/CoreTests.cs` | 143 |
| `TestTimeManagerFixedStepAccumulator` | `CoreTests` | `static void TestTimeManagerFixedStepAccumulator()` | `YamaEngine.Tests/CoreTests.cs` | 107 |
| `TestTimeManagerFrameCountNoDoubleIncrement` | `FoundationalDepthTests` | `static void TestTimeManagerFrameCountNoDoubleIncrement()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 220 |
| `TestTimeManagerNegativeTimeoutRejected` | `FoundationalDepthTests` | `static void TestTimeManagerNegativeTimeoutRejected()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 200 |
| `TestTimeManagerNonPositiveIntervalRejected` | `FoundationalDepthTests` | `static void TestTimeManagerNonPositiveIntervalRejected()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 210 |
| `TestTimeScaleClampsToZero` | `CoreTests` | `static void TestTimeScaleClampsToZero()` | `YamaEngine.Tests/CoreTests.cs` | 159 |
| `TestTimeScaleDouble` | `TimerDepthTests` | `static void TestTimeScaleDouble()` | `YamaEngine.Tests/TimerDepthTests.cs` | 136 |
| `TestTimeScaleHalf` | `TimerDepthTests` | `static void TestTimeScaleHalf()` | `YamaEngine.Tests/TimerDepthTests.cs` | 165 |
| `TestTimeScaleZero` | `TimerDepthTests` | `static void TestTimeScaleZero()` | `YamaEngine.Tests/TimerDepthTests.cs` | 150 |
| `TestTimeoutCount` | `TimerDepthTests` | `static void TestTimeoutCount()` | `YamaEngine.Tests/TimerDepthTests.cs` | 205 |
| `TestTimeoutElapses` | `CelBehaviorTreeV2DepthTests` | `static void TestTimeoutElapses()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 380 |
| `TestTimeoutResetsOnSuccess` | `CelBehaviorTreeV2DepthTests` | `static void TestTimeoutResetsOnSuccess()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 389 |
| `TestTimerConditionExpired` | `CelStateTreeDepthTests` | `static void TestTimerConditionExpired()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 299 |
| `TestTimerConditionNotYet` | `CelStateTreeDepthTests` | `static void TestTimerConditionNotYet()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 291 |
| `TestTimerLoopRestarts` | `CounterComponent` | `static void TestTimerLoopRestarts()` | `YamaEngine.Tests/SceneObjectTests.cs` | 349 |
| `TestTimerOneShotEmitsAndStops` | `CounterComponent` | `static void TestTimerOneShotEmitsAndStops()` | `YamaEngine.Tests/SceneObjectTests.cs` | 318 |
| `TestTimerStopCancelsWithoutFire` | `CounterComponent` | `static void TestTimerStopCancelsWithoutFire()` | `YamaEngine.Tests/SceneObjectTests.cs` | 373 |
| `TestTimerWaitTimeChangeResetsCountdown` | `CounterComponent` | `static void TestTimerWaitTimeChangeResetsCountdown()` | `YamaEngine.Tests/SceneObjectTests.cs` | 393 |
| `TestTimestampToMs` | `VulkanBackendTests` | `static void TestTimestampToMs()` | `YamaEngine.Tests/VulkanBackendTests.cs` | 190 |
| `TestToSpriteDataEmptyPath` | `CelParticleSystem2DDepthTests` | `static void TestToSpriteDataEmptyPath()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 218 |
| `TestToSpriteDataGenerates` | `CelParticleSystem2DDepthTests` | `static void TestToSpriteDataGenerates()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 227 |
| `TestToString` | `UnityPackageVersionDepthTests` | `static void TestToString()` | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 231 |
| `TestToggleEnabled` | `Camera2DDragMarginTests` | `static void TestToggleEnabled()` | `YamaEngine.Tests/Camera2DDragMarginTests.cs` | 155 |
| `TestTokenEstimatorChinese` | `LLMIntelligenceDepthTests` | `static void TestTokenEstimatorChinese()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 186 |
| `TestTokenEstimatorEmpty` | `LLMIntelligenceDepthTests` | `static void TestTokenEstimatorEmpty()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 173 |
| `TestTokenEstimatorEnglish` | `LLMIntelligenceDepthTests` | `static void TestTokenEstimatorEnglish()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 179 |
| `TestTokenEstimatorMinOne` | `LLMIntelligenceDepthTests` | `static void TestTokenEstimatorMinOne()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 193 |
| `TestTokenListGenerationInvalidatesStaleToken` | `FoundationalDepthTests` | `static void TestTokenListGenerationInvalidatesStaleToken()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 135 |
| `TestTonemapACES` | `UnityColorGradingDepthTests` | `static void TestTonemapACES()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 195 |
| `TestTonemapACES` | `UnityPostProcessDepthTests` | `static void TestTonemapACES()` | `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 122 |
| `TestTonemapAgXNeutralRange` | `UnityPostProcessDepthTests` | `static void TestTonemapAgXNeutralRange()` | `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 133 |
| `TestTonemapExposureScaling` | `UnityPostProcessDepthTests` | `static void TestTonemapExposureScaling()` | `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 146 |
| `TestTonemapLinearExposure` | `UnityColorGradingDepthTests` | `static void TestTonemapLinearExposure()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 174 |
| `TestTonemapLinearIdentity` | `UnityColorGradingDepthTests` | `static void TestTonemapLinearIdentity()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 165 |
| `TestTonemapNone` | `UnityColorGradingDepthTests` | `static void TestTonemapNone()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 206 |
| `TestTonemapOperatorValues` | `UnityColorGradingDepthTests` | `static void TestTonemapOperatorValues()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 32 |
| `TestTonemapReinhard` | `UnityColorGradingDepthTests` | `static void TestTonemapReinhard()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 183 |
| `TestTonemapReinhard` | `UnityPostProcessDepthTests` | `static void TestTonemapReinhard()` | `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 103 |
| `TestTopLeftAnchor` | `UILayoutDepthTests` | `static void TestTopLeftAnchor()` | `YamaEngine.Tests/UILayoutDepthTests.cs` | 78 |
| `TestTopologicalSortNoOutput` | `ShaderGraphDepthTests` | `static void TestTopologicalSortNoOutput()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 351 |
| `TestTopologicalSortOrder` | `ShaderGraphDepthTests` | `static void TestTopologicalSortOrder()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 327 |
| `TestTorqueAccumulates` | `RigidBody2DRotationTests` | `static void TestTorqueAccumulates()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 109 |
| `TestTorqueAngularAcceleration` | `PhysicsRealismTests` | `static void TestTorqueAngularAcceleration()` | `YamaEngine.Tests/PhysicsRealismTests.cs` | 126 |
| `TestTouchSenseReportTouch` | `EnhancedPerceptionDepthTests` | `static void TestTouchSenseReportTouch()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 530 |
| `TestTraceBlocked` | `CelEQSDepthTests` | `static void TestTraceBlocked()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 280 |
| `TestTraceOutOfRange` | `CelEQSDepthTests` | `static void TestTraceOutOfRange()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 289 |
| `TestTraceVisible` | `CelEQSDepthTests` | `static void TestTraceVisible()` | `ci/quarantine-tests/CelEQSDepthTests.cs` | 271 |
| `TestTrackClampRange` | `CelSkeletalAnimation2DDepthTests` | `static void TestTrackClampRange()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 181 |
| `TestTrackEmpty` | `CelSkeletalAnimation2DDepthTests` | `static void TestTrackEmpty()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 147 |
| `TestTrackLinearInterp` | `CelSkeletalAnimation2DDepthTests` | `static void TestTrackLinearInterp()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 165 |
| `TestTrackSingleKey` | `CelSkeletalAnimation2DDepthTests` | `static void TestTrackSingleKey()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 156 |
| `TestTransformConstraintMatchesSource` | `ControlRigEvaluationTests` | `static void TestTransformConstraintMatchesSource()` | `YamaEngine.Tests/ControlRigEvaluationTests.cs` | 149 |
| `TestTransformPoint` | `CelSkeletalAnimation2DDepthTests` | `static void TestTransformPoint()` | `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs` | 101 |
| `TestTransformPointRoundTrip` | `SceneTreeTests` | `static void TestTransformPointRoundTrip()` | `YamaEngine.Tests/SceneTreeTests.cs` | 213 |
| `TestTransientDesignerDefaults` | `AudioDSPRealDepthTests` | `static void TestTransientDesignerDefaults()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 745 |
| `TestTransientDesignerSilencePassthrough` | `AudioDSPRealDepthTests` | `static void TestTransientDesignerSilencePassthrough()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 752 |
| `TestTransitionAlphaLinear` | `MecanimDepthTests` | `static void TestTransitionAlphaLinear()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 217 |
| `TestTransitionAndLogic` | `CelStateTreeDepthTests` | `static void TestTransitionAndLogic()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 357 |
| `TestTransitionCanTransitionGate` | `CelStateTreeDepthTests` | `static void TestTransitionCanTransitionGate()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 349 |
| `TestTransitionCtor` | `AIControllerDepthTests` | `static void TestTransitionCtor()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 164 |
| `TestTransitionDefaults` | `AIControllerDepthTests` | `static void TestTransitionDefaults()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 154 |
| `TestTransitionDefaults` | `CelAnimStateMachine2DDepthTests` | `static void TestTransitionDefaults()` | `YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs` | 41 |
| `TestTransitionEmptyConditionsAlwaysTrue` | `CelStateTreeDepthTests` | `static void TestTransitionEmptyConditionsAlwaysTrue()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 343 |
| `TestTransitionEvaluate` | `CelFSMDepthTests` | `static void TestTransitionEvaluate()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 86 |
| `TestTransitionEvaluateFalse` | `AIControllerDepthTests` | `static void TestTransitionEvaluateFalse()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 178 |
| `TestTransitionEvaluateTrue` | `AIControllerDepthTests` | `static void TestTransitionEvaluateTrue()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 172 |
| `TestTransitionNoCondition` | `AIControllerDepthTests` | `static void TestTransitionNoCondition()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 184 |
| `TestTransitionNoInterrupt` | `MecanimDepthTests` | `static void TestTransitionNoInterrupt()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 315 |
| `TestTransitionOnTransitionCallback` | `AIControllerDepthTests` | `static void TestTransitionOnTransitionCallback()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 198 |
| `TestTransitionOneShot` | `AIControllerDepthTests` | `static void TestTransitionOneShot()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 191 |
| `TestTransitionOneShot` | `CelFSMDepthTests` | `static void TestTransitionOneShot()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 101 |
| `TestTransitionPriorityDefault` | `CelFSMDepthTests` | `static void TestTransitionPriorityDefault()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 94 |
| `TestTransitionRestartsClip` | `CelAnimStateMachine2DDepthTests` | `static void TestTransitionRestartsClip()` | `YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs` | 245 |
| `TestTranslateProjection` | `Camera2DViewportDepthTests` | `static void TestTranslateProjection()` | `YamaEngine.Tests/Camera2DViewportDepthTests.cs` | 33 |
| `TestTranslationTrackDrivesTransform` | `AnimationPlayerExtraDepthTests` | `static void TestTranslationTrackDrivesTransform()` | `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs` | 178 |
| `TestTransmittanceBeerLambert` | `AtmosphericScatteringDepthTests` | `static void TestTransmittanceBeerLambert()` | `YamaEngine.Tests/AtmosphericScatteringDepthTests.cs` | 71 |
| `TestTransmittanceLUTGenerate` | `AtmosphericScatteringDepthTests` | `static void TestTransmittanceLUTGenerate()` | `YamaEngine.Tests/AtmosphericScatteringDepthTests.cs` | 104 |
| `TestTreeAbort` | `CelBehaviorTreeV2DepthTests` | `static void TestTreeAbort()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 666 |
| `TestTreeDefaults` | `CelBehaviorTreeV2DepthTests` | `static void TestTreeDefaults()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 626 |
| `TestTreeGenerationHeightFilter` | `TerrainDepthTests` | `static void TestTreeGenerationHeightFilter()` | `YamaEngine.Tests/TerrainDepthTests.cs` | 113 |
| `TestTreeResetClearsBlackboard` | `CelBehaviorTreeV2DepthTests` | `static void TestTreeResetClearsBlackboard()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 678 |
| `TestTreeTickInactive` | `CelBehaviorTreeV2DepthTests` | `static void TestTreeTickInactive()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 643 |
| `TestTreeTickIntervalThrottles` | `CelBehaviorTreeV2DepthTests` | `static void TestTreeTickIntervalThrottles()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 652 |
| `TestTreeTickNoContext` | `CelBehaviorTreeV2DepthTests` | `static void TestTreeTickNoContext()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 636 |
| `TestTriArea2D` | `NavMeshBakingRealDepthTests` | `static void TestTriArea2D()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 83 |
| `TestTriggerAutoConsume` | `MecanimDepthTests` | `static void TestTriggerAutoConsume()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 277 |
| `TestTriggerCondition` | `MecanimDepthTests` | `static void TestTriggerCondition()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 140 |
| `TestTriggerSetConsume` | `MecanimDepthTests` | `static void TestTriggerSetConsume()` | `YamaEngine.Tests/MecanimDepthTests.cs` | 62 |
| `TestTriggerStateEnumValues` | `InputTests` | `static void TestTriggerStateEnumValues()` | `YamaEngine.Tests/InputTests.cs` | 241 |
| `TestTuanCliIntegrationContract` | `RepoContractTests` | `void TestTuanCliIntegrationContract()` | `YamaEngine.Tests/RepoContractTests.cs` | 231 |
| `TestTweenCallbackStep` | `CounterComponent` | `static void TestTweenCallbackStep()` | `YamaEngine.Tests/SceneObjectTests.cs` | 523 |
| `TestTweenCubicInOutMidpointHalf` | `TweenTests` | `static void TestTweenCubicInOutMidpointHalf()` | `YamaEngine.Tests/TweenTests.cs` | 54 |
| `TestTweenDrivesOpacity` | `TweenTests` | `static void TestTweenDrivesOpacity()` | `YamaEngine.Tests/TweenTests.cs` | 138 |
| `TestTweenDrivesRotation` | `TweenTests` | `static void TestTweenDrivesRotation()` | `YamaEngine.Tests/TweenTests.cs` | 127 |
| `TestTweenEaseKnownValues` | `CounterComponent` | `static void TestTweenEaseKnownValues()` | `YamaEngine.Tests/SceneObjectTests.cs` | 456 |
| `TestTweenFactoryUpdatesAndCleans` | `TweenTests` | `static void TestTweenFactoryUpdatesAndCleans()` | `YamaEngine.Tests/TweenTests.cs` | 149 |
| `TestTweenFloatStepEasedProgress` | `CounterComponent` | `static void TestTweenFloatStepEasedProgress()` | `YamaEngine.Tests/SceneObjectTests.cs` | 475 |
| `TestTweenLinearMovesPosition` | `TweenTests` | `static void TestTweenLinearMovesPosition()` | `YamaEngine.Tests/TweenTests.cs` | 16 |
| `TestTweenLoops` | `CounterComponent` | `static void TestTweenLoops()` | `YamaEngine.Tests/SceneObjectTests.cs` | 541 |
| `TestTweenLoopsTwice` | `TweenTests` | `static void TestTweenLoopsTwice()` | `YamaEngine.Tests/TweenTests.cs` | 93 |
| `TestTweenParallelSteps` | `TweenTests` | `static void TestTweenParallelSteps()` | `YamaEngine.Tests/TweenTests.cs` | 79 |
| `TestTweenPauseResume` | `CounterComponent` | `static void TestTweenPauseResume()` | `YamaEngine.Tests/SceneObjectTests.cs` | 559 |
| `TestTweenQuadInSlowStart` | `TweenTests` | `static void TestTweenQuadInSlowStart()` | `YamaEngine.Tests/TweenTests.cs` | 37 |
| `TestTweenSequentialSteps` | `CounterComponent` | `static void TestTweenSequentialSteps()` | `YamaEngine.Tests/SceneObjectTests.cs` | 497 |
| `TestTweenSequentialSteps` | `TweenTests` | `static void TestTweenSequentialSteps()` | `YamaEngine.Tests/TweenTests.cs` | 61 |
| `TestTweenSineOutFastStart` | `TweenTests` | `static void TestTweenSineOutFastStart()` | `YamaEngine.Tests/TweenTests.cs` | 46 |
| `TestTweenSpeedScaleDoubles` | `TweenTests` | `static void TestTweenSpeedScaleDoubles()` | `YamaEngine.Tests/TweenTests.cs` | 113 |
| `TestTwoBoneIKReachablePoleY` | `IKTests` | `static void TestTwoBoneIKReachablePoleY()` | `YamaEngine.Tests/IKTests.cs` | 85 |
| `TestTwoBoneIKTargetAtRootFolds` | `IKTests` | `static void TestTwoBoneIKTargetAtRootFolds()` | `YamaEngine.Tests/IKTests.cs` | 126 |
| `TestTwoBoneIKUnreachableClamps` | `IKTests` | `static void TestTwoBoneIKUnreachableClamps()` | `YamaEngine.Tests/IKTests.cs` | 110 |
| `TestTypeBoolNonTexture` | `ShaderGraphDepthTests` | `static void TestTypeBoolNonTexture()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 128 |
| `TestTypeFloatBroadcast` | `ShaderGraphDepthTests` | `static void TestTypeFloatBroadcast()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 109 |
| `TestTypeHighToLowTruncate` | `ShaderGraphDepthTests` | `static void TestTypeHighToLowTruncate()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 118 |
| `TestTypeSame` | `ShaderGraphDepthTests` | `static void TestTypeSame()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 100 |
| `TestTypeTextureSameOnly` | `ShaderGraphDepthTests` | `static void TestTypeTextureSameOnly()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 138 |
| `TestTypedArrays` | `BinarySerializerDepthTests` | `static void TestTypedArrays()` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 105 |
| `TestUdpFragmentHugeTotalFragmentsDroppedNoOom` | `NetworkDepthTests` | `static void TestUdpFragmentHugeTotalFragmentsDroppedNoOom()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 189 |
| `TestUdpFragmentSmallValidNotDropped` | `NetworkDepthTests` | `static void TestUdpFragmentSmallValidNotDropped()` | `YamaEngine.Tests/NetworkDepthTests.cs` | 222 |
| `TestUdpLoopbackDeliversMultiParameter` | `NetworkTransportIntegrationTests` | `static void TestUdpLoopbackDeliversMultiParameter()` | `YamaEngine.Tests/NetworkTransportIntegrationTests.cs` | 122 |
| `TestUdpLoopbackDeliversRpcToInstance` | `NetworkTransportIntegrationTests` | `static void TestUdpLoopbackDeliversRpcToInstance()` | `YamaEngine.Tests/NetworkTransportIntegrationTests.cs` | 73 |
| `TestUdpLoopbackDeliversStaticRpc` | `NetworkTransportIntegrationTests` | `static void TestUdpLoopbackDeliversStaticRpc()` | `YamaEngine.Tests/NetworkTransportIntegrationTests.cs` | 155 |
| `TestUniformIrradianceReconstruction` | `GIDepthTests` | `static void TestUniformIrradianceReconstruction()` | `YamaEngine.Tests/GIDepthTests.cs` | 42 |
| `TestUnlitEmissiveIgnoresLight` | `DeferredRenderTests` | `static void TestUnlitEmissiveIgnoresLight()` | `YamaEngine.Tests/DeferredRenderTests.cs` | 171 |
| `TestUnload` | `GodotResourceLoaderTests` | `static void TestUnload()` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 108 |
| `TestUnloadActiveScene` | `UnitySceneManagerDepthTests` | `static void TestUnloadActiveScene()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 140 |
| `TestUnloadNotCached` | `GodotResourceLoaderTests` | `static void TestUnloadNotCached()` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 122 |
| `TestUnloadScene` | `UnitySceneManagerDepthTests` | `static void TestUnloadScene()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 115 |
| `TestUnloadSceneNull` | `UnitySceneManagerDepthTests` | `static void TestUnloadSceneNull()` | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 132 |
| `TestUnparentReturnsToRoot` | `SceneTreeTests` | `static void TestUnparentReturnsToRoot()` | `YamaEngine.Tests/SceneTreeTests.cs` | 195 |
| `TestUnregisterTarget` | `EnhancedPerceptionDepthTests` | `static void TestUnregisterTarget()` | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 424 |
| `TestUntilSuccessMaxAttempts` | `CelBehaviorTreeV2DepthTests` | `static void TestUntilSuccessMaxAttempts()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 492 |
| `TestUntilSuccessRetries` | `CelBehaviorTreeV2DepthTests` | `static void TestUntilSuccessRetries()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 478 |
| `TestUntrackedImageNeedsUndefinedTransition` | `VulkanBackendTests` | `static void TestUntrackedImageNeedsUndefinedTransition()` | `YamaEngine.Tests/VulkanBackendTests.cs` | 20 |
| `TestUpdateAdvancesClip` | `CelAnimStateMachine2DDepthTests` | `static void TestUpdateAdvancesClip()` | `YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs` | 80 |
| `TestUpdateFrameMarksDirty` | `ShaderMaterialTests` | `static void TestUpdateFrameMarksDirty()` | `YamaEngine.Tests/ShaderMaterialTests.cs` | 167 |
| `TestUpdateRemovesExpired` | `CelParticleSystem2DDepthTests` | `static void TestUpdateRemovesExpired()` | `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs` | 88 |
| `TestUpdateTransformRecalculatesWorld` | `SmartObjectsDepthTests` | `static void TestUpdateTransformRecalculatesWorld()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 572 |
| `TestUpdateTransformUnknownSafe` | `SmartObjectsDepthTests` | `static void TestUpdateTransformUnknownSafe()` | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 589 |
| `TestUpdateWritesCameraFollowBack` | `CelGame2DDepthTests` | `static void TestUpdateWritesCameraFollowBack()` | `YamaEngine.Tests/CelGame2DDepthTests.cs` | 102 |
| `TestUsageTotalTokens` | `LLMIntelligenceDepthTests` | `static void TestUsageTotalTokens()` | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 90 |
| `TestUseCoverActionDefaults` | `AIControllerDepthTests` | `static void TestUseCoverActionDefaults()` | `YamaEngine.Tests/AIControllerDepthTests.cs` | 304 |
| `TestUvUnwrapperPlanarBoxAndSphericalProjection` | `MeshTests` | `static void TestUvUnwrapperPlanarBoxAndSphericalProjection()` | `YamaEngine.Tests/MeshTests.cs` | 112 |
| `TestVFileSystemTraversalCannotEscapeMountRoot` | `FileSystemDepthTests` | `static void TestVFileSystemTraversalCannotEscapeMountRoot(string tempRoot)` | `YamaEngine.Tests/FileSystemDepthTests.cs` | 26 |
| `TestVFileSystemTraversalDoesNotHitOutside` | `FileSystemDepthTests` | `static void TestVFileSystemTraversalDoesNotHitOutside(string tempRoot)` | `YamaEngine.Tests/FileSystemDepthTests.cs` | 63 |
| `TestVSymmetry` | `FormationTests` | `static void TestVSymmetry()` | `YamaEngine.Tests/FormationTests.cs` | 55 |
| `TestValidateCycleDetection` | `ShaderGraphDepthTests` | `static void TestValidateCycleDetection()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 267 |
| `TestValidateEmptyName` | `SkinningDepthTests` | `static void TestValidateEmptyName()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 56 |
| `TestValidateEmptySkeleton` | `SkinningDepthTests` | `static void TestValidateEmptySkeleton()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 26 |
| `TestValidateMissingOutput` | `ShaderGraphDepthTests` | `static void TestValidateMissingOutput()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 232 |
| `TestValidateParentForwardRef` | `SkinningDepthTests` | `static void TestValidateParentForwardRef()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 45 |
| `TestValidateParentIndexOutOfRange` | `SkinningDepthTests` | `static void TestValidateParentIndexOutOfRange()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 35 |
| `TestValidateRequiredPin` | `ShaderGraphDepthTests` | `static void TestValidateRequiredPin()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 288 |
| `TestValidateTypeMismatch` | `ShaderGraphDepthTests` | `static void TestValidateTypeMismatch()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 244 |
| `TestValidateValidGraph` | `ShaderGraphDepthTests` | `static void TestValidateValidGraph()` | `YamaEngine.Tests/ShaderGraphDepthTests.cs` | 303 |
| `TestVarIntRoundTrip` | `NetworkTests` | `static void TestVarIntRoundTrip()` | `YamaEngine.Tests/NetworkTests.cs` | 206 |
| `TestVector2I` | `TileMapDepthTests` | `static void TestVector2I()` | `YamaEngine.Tests/TileMapDepthTests.cs` | 407 |
| `TestVector2IEquality` | `TileMapTests` | `static void TestVector2IEquality()` | `YamaEngine.Tests/TileMapTests.cs` | 215 |
| `TestVectorTypes` | `BinarySerializerDepthTests` | `static void TestVectorTypes()` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 131 |
| `TestVersionedHeaderRoundTrip` | `BinarySerializerDepthTests` | `static void TestVersionedHeaderRoundTrip()` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 261 |
| `TestVerticalClamp` | `Camera2DDragMarginTests` | `static void TestVerticalClamp()` | `YamaEngine.Tests/Camera2DDragMarginTests.cs` | 64 |
| `TestVerticalLayoutSpacing` | `UILayoutDepthTests` | `static void TestVerticalLayoutSpacing()` | `YamaEngine.Tests/UILayoutDepthTests.cs` | 165 |
| `TestVerticalLayoutStacksDown` | `UILayoutDepthTests` | `static void TestVerticalLayoutStacksDown()` | `YamaEngine.Tests/UILayoutDepthTests.cs` | 133 |
| `TestVirtualCameraDefaults` | `UnityCinemachineDepthTests` | `static void TestVirtualCameraDefaults()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 124 |
| `TestVirtualCameraNamePriorityCtor` | `UnityCinemachineDepthTests` | `static void TestVirtualCameraNamePriorityCtor()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 148 |
| `TestVirtualCameraSetDirectState` | `UnityCinemachineDepthTests` | `static void TestVirtualCameraSetDirectState()` | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 136 |
| `TestVirtualGeometryBuilderCreatesMeshClusters` | `RenderTests` | `static void TestVirtualGeometryBuilderCreatesMeshClusters()` | `YamaEngine.Tests/RenderTests.cs` | 320 |
| `TestVirtualGeometryDrawListUsesHzbOcclusion` | `RenderTests` | `static void TestVirtualGeometryDrawListUsesHzbOcclusion()` | `YamaEngine.Tests/RenderTests.cs` | 345 |
| `TestVirtualGeometryLodSelectorChoosesLowerDetailAtDistance` | `RenderTests` | `static void TestVirtualGeometryLodSelectorChoosesLowerDetailAtDistance()` | `YamaEngine.Tests/RenderTests.cs` | 333 |
| `TestVirtualGeometryLodSelectorPicksLodByError` | `RenderTests` | `static void TestVirtualGeometryLodSelectorPicksLodByError()` | `YamaEngine.Tests/RenderTests.cs` | 572 |
| `TestVisibilityManagerDistanceCulling` | `StreamingTests` | `static void TestVisibilityManagerDistanceCulling()` | `YamaEngine.Tests/StreamingTests.cs` | 202 |
| `TestVisibilityManagerInFrustum` | `StreamingTests` | `static void TestVisibilityManagerInFrustum()` | `YamaEngine.Tests/StreamingTests.cs` | 225 |
| `TestVisibilityRectLocalAccess` | `CanvasItemClipTests` | `static void TestVisibilityRectLocalAccess()` | `YamaEngine.Tests/CanvasItemClipTests.cs` | 273 |
| `TestVisibleBoundsNoLimit` | `Camera2DViewportDepthTests` | `static void TestVisibleBoundsNoLimit()` | `YamaEngine.Tests/Camera2DViewportDepthTests.cs` | 102 |
| `TestVisibleBoundsZoom` | `Camera2DViewportDepthTests` | `static void TestVisibleBoundsZoom()` | `YamaEngine.Tests/Camera2DViewportDepthTests.cs` | 114 |
| `TestVisibleUpToInclusive` | `CelRenderLayers2DDepthTests` | `static void TestVisibleUpToInclusive()` | `YamaEngine.Tests/CelRenderLayers2DDepthTests.cs` | 158 |
| `TestVolumeAddEffectAndPriority` | `UnityPostProcessDepthTests` | `static void TestVolumeAddEffectAndPriority()` | `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 52 |
| `TestVolumeBlendSystemCameraOutside` | `PostProcessVolumeDepthTests` | `static void TestVolumeBlendSystemCameraOutside()` | `YamaEngine.Tests/PostProcessVolumeDepthTests.cs` | 399 |
| `TestVolumeBlendSystemPrioritySort` | `PostProcessVolumeDepthTests` | `static void TestVolumeBlendSystemPrioritySort()` | `YamaEngine.Tests/PostProcessVolumeDepthTests.cs` | 433 |
| `TestVolumeBlendSystemRemoveAndClear` | `PostProcessVolumeDepthTests` | `static void TestVolumeBlendSystemRemoveAndClear()` | `YamaEngine.Tests/PostProcessVolumeDepthTests.cs` | 493 |
| `TestVolumeBlendSystemUpdate` | `PostProcessVolumeDepthTests` | `static void TestVolumeBlendSystemUpdate()` | `YamaEngine.Tests/PostProcessVolumeDepthTests.cs` | 362 |
| `TestVolumeGlobalAlwaysContains` | `UnityPostProcessDepthTests` | `static void TestVolumeGlobalAlwaysContains()` | `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 28 |
| `TestVolumeLocalAABB` | `UnityPostProcessDepthTests` | `static void TestVolumeLocalAABB()` | `YamaEngine.Tests/UnityPostProcessDepthTests.cs` | 36 |
| `TestVorbisSineDecode` | `AudioRealDecoderTests` | `static void TestVorbisSineDecode()` | `YamaEngine.Tests/AudioRealDecoderTests.cs` | 494 |
| `TestVoxelConfigDefaults` | `NavMeshBakingRealDepthTests` | `static void TestVoxelConfigDefaults()` | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 261 |
| `TestWSAccessors` | `CelGOAPDepthTests` | `static void TestWSAccessors()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 33 |
| `TestWSApplyEffects` | `CelGOAPDepthTests` | `static void TestWSApplyEffects()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 88 |
| `TestWSClone` | `CelGOAPDepthTests` | `static void TestWSClone()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 54 |
| `TestWSDefaults` | `CelGOAPDepthTests` | `static void TestWSDefaults()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 23 |
| `TestWSDistanceTo` | `CelGOAPDepthTests` | `static void TestWSDistanceTo()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 66 |
| `TestWSFingerprint` | `CelGOAPDepthTests` | `static void TestWSFingerprint()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 101 |
| `TestWSHasKey` | `CelGOAPDepthTests` | `static void TestWSHasKey()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 43 |
| `TestWSSatisfies` | `CelGOAPDepthTests` | `static void TestWSSatisfies()` | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 76 |
| `TestWait` | `CelBehaviorTreeV2DepthTests` | `static void TestWait()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 523 |
| `TestWaitForConditionMet` | `CelBehaviorTreeV2DepthTests` | `static void TestWaitForConditionMet()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 540 |
| `TestWaitForConditionTimeout` | `CelBehaviorTreeV2DepthTests` | `static void TestWaitForConditionTimeout()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 532 |
| `TestWaitForEndOfFrameMarker` | `UnityCoroutineYieldDepthTests` | `static void TestWaitForEndOfFrameMarker()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 44 |
| `TestWaitForFixedUpdateMarker` | `UnityCoroutineYieldDepthTests` | `static void TestWaitForFixedUpdateMarker()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 51 |
| `TestWaitForSecondsClampNegative` | `UnityCoroutineYieldDepthTests` | `static void TestWaitForSecondsClampNegative()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 30 |
| `TestWaitForSecondsStores` | `UnityCoroutineYieldDepthTests` | `static void TestWaitForSecondsStores()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 23 |
| `TestWaitForSecondsZero` | `UnityCoroutineYieldDepthTests` | `static void TestWaitForSecondsZero()` | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 37 |
| `TestWaitTask` | `CelStateTreeDepthTests` | `static void TestWaitTask()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 140 |
| `TestWaitTaskResetsOnEnter` | `CelStateTreeDepthTests` | `static void TestWaitTaskResetsOnEnter()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 160 |
| `TestWaitTaskSucceeds` | `CelStateTreeDepthTests` | `static void TestWaitTaskSucceeds()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 150 |
| `TestWaitTimeResetWhileRunning` | `TimerDepthTests` | `static void TestWaitTimeResetWhileRunning()` | `YamaEngine.Tests/TimerDepthTests.cs` | 94 |
| `TestWakeUpRestoresRotation` | `RigidBody2DRotationTests` | `static void TestWakeUpRestoresRotation()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 236 |
| `TestWalkFilter` | `NavMeshQueryRealDepthTests` | `static void TestWalkFilter()` | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 183 |
| `TestWalkFilter` | `NavMeshQueryTests` | `static void TestWalkFilter()` | `YamaEngine.Tests/NavMeshQueryTests.cs` | 360 |
| `TestWanderBehaviorProducesVelocity` | `MassCrowdDepthTests` | `static void TestWanderBehaviorProducesVelocity()` | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 313 |
| `TestWaterWaveHeight` | `TerrainDepthTests` | `static void TestWaterWaveHeight()` | `YamaEngine.Tests/TerrainDepthTests.cs` | 128 |
| `TestWaterWaveNormal` | `TerrainDepthTests` | `static void TestWaterWaveNormal()` | `YamaEngine.Tests/TerrainDepthTests.cs` | 138 |
| `TestWavChunkSizeBeyondFileThrows` | `AudioDecoderDepthTests` | `static void TestWavChunkSizeBeyondFileThrows()` | `YamaEngine.Tests/AudioDecoderDepthTests.cs` | 90 |
| `TestWavDataBlockOutOfRangeThrows` | `AudioDecoderDepthTests` | `static void TestWavDataBlockOutOfRangeThrows()` | `YamaEngine.Tests/AudioDecoderDepthTests.cs` | 121 |
| `TestWavDecodeAllNotLoadedThrows` | `AudioDecoderDepthTests` | `static void TestWavDecodeAllNotLoadedThrows()` | `YamaEngine.Tests/AudioDecoderDepthTests.cs` | 233 |
| `TestWavDecodeRangeBeyondEndEmpty` | `AudioDecoderDepthTests` | `static void TestWavDecodeRangeBeyondEndEmpty()` | `YamaEngine.Tests/AudioDecoderDepthTests.cs` | 194 |
| `TestWavDecodeRangeNegativeThrows` | `AudioDecoderDepthTests` | `static void TestWavDecodeRangeNegativeThrows()` | `YamaEngine.Tests/AudioDecoderDepthTests.cs` | 185 |
| `TestWavHugeLoopCountClamped` | `AudioDecoderDepthTests` | `static void TestWavHugeLoopCountClamped()` | `YamaEngine.Tests/AudioDecoderDepthTests.cs` | 135 |
| `TestWavImaAdpcmBadBlockAlignThrows` | `AudioDecoderDepthTests` | `static void TestWavImaAdpcmBadBlockAlignThrows()` | `YamaEngine.Tests/AudioDecoderDepthTests.cs` | 204 |
| `TestWavInvalidBitsThrows` | `AudioDecoderDepthTests` | `static void TestWavInvalidBitsThrows()` | `YamaEngine.Tests/AudioDecoderDepthTests.cs` | 111 |
| `TestWavMissingRiffThrows` | `AudioDecoderDepthTests` | `static void TestWavMissingRiffThrows()` | `YamaEngine.Tests/AudioDecoderDepthTests.cs` | 80 |
| `TestWavTooShortThrows` | `AudioDecoderDepthTests` | `static void TestWavTooShortThrows()` | `YamaEngine.Tests/AudioDecoderDepthTests.cs` | 72 |
| `TestWavValidDecode` | `AudioDecoderDepthTests` | `static void TestWavValidDecode()` | `YamaEngine.Tests/AudioDecoderDepthTests.cs` | 57 |
| `TestWavZeroChannelsThrows` | `AudioDecoderDepthTests` | `static void TestWavZeroChannelsThrows()` | `YamaEngine.Tests/AudioDecoderDepthTests.cs` | 101 |
| `TestWeight` | `RigidBody2DTests` | `static void TestWeight()` | `YamaEngine.Tests/RigidBody2DTests.cs` | 71 |
| `TestWeightAtSamplePoint` | `BlendSpace3DTests` | `static void TestWeightAtSamplePoint()` | `YamaEngine.Tests/BlendSpace3DTests.cs` | 22 |
| `TestWeightedRandomNoChildren` | `CelBehaviorTreeV2DepthTests` | `static void TestWeightedRandomNoChildren()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 310 |
| `TestWeightedRandomSelectsOnlyChild` | `CelBehaviorTreeV2DepthTests` | `static void TestWeightedRandomSelectsOnlyChild()` | `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs` | 300 |
| `TestWeightsSumToOneAndNonNegative` | `BlendSpace3DTests` | `static void TestWeightsSumToOneAndNonNegative()` | `YamaEngine.Tests/BlendSpace3DTests.cs` | 64 |
| `TestWhiteBalanceModeValues` | `UnityColorGradingDepthTests` | `static void TestWhiteBalanceModeValues()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 54 |
| `TestWhiteBalanceWarm` | `UnityColorGradingDepthTests` | `static void TestWhiteBalanceWarm()` | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 123 |
| `TestWindowBlackmanEndsNearZero` | `AudioDSPRealDepthTests` | `static void TestWindowBlackmanEndsNearZero()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 557 |
| `TestWindowHammingEndsAtNonZero` | `AudioDSPRealDepthTests` | `static void TestWindowHammingEndsAtNonZero()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 551 |
| `TestWindowHannEndsAtZero` | `AudioDSPRealDepthTests` | `static void TestWindowHannEndsAtZero()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 538 |
| `TestWindowHannMidPeak` | `AudioDSPRealDepthTests` | `static void TestWindowHannMidPeak()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 545 |
| `TestWindowRectangular` | `AudioDSPRealDepthTests` | `static void TestWindowRectangular()` | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 532 |
| `TestWorldBounce` | `RigidBody2DTests` | `static void TestWorldBounce()` | `YamaEngine.Tests/RigidBody2DTests.cs` | 151 |
| `TestWorldCompositionGetLevelsNearSorted` | `StreamingTests` | `static void TestWorldCompositionGetLevelsNearSorted()` | `YamaEngine.Tests/StreamingTests.cs` | 163 |
| `TestWorldCompositionUpdatePriorities` | `StreamingTests` | `static void TestWorldCompositionUpdatePriorities()` | `YamaEngine.Tests/StreamingTests.cs` | 184 |
| `TestWorldCoordinateConversion` | `TileMapDepthTests` | `static void TestWorldCoordinateConversion()` | `YamaEngine.Tests/TileMapDepthTests.cs` | 176 |
| `TestWorldDrawCommandsApplyRotation` | `CanvasItemDrawTests` | `static void TestWorldDrawCommandsApplyRotation()` | `YamaEngine.Tests/CanvasItemDrawTests.cs` | 126 |
| `TestWorldDrawCommandsApplyScale` | `CanvasItemDrawTests` | `static void TestWorldDrawCommandsApplyScale()` | `YamaEngine.Tests/CanvasItemDrawTests.cs` | 138 |
| `TestWorldDrawCommandsApplyTranslation` | `CanvasItemDrawTests` | `static void TestWorldDrawCommandsApplyTranslation()` | `YamaEngine.Tests/CanvasItemDrawTests.cs` | 111 |
| `TestWorldDrawCommandsInheritParentTransform` | `CanvasItemDrawTests` | `static void TestWorldDrawCommandsInheritParentTransform()` | `YamaEngine.Tests/CanvasItemDrawTests.cs` | 151 |
| `TestWorldFreeFall` | `RigidBody2DTests` | `static void TestWorldFreeFall()` | `YamaEngine.Tests/RigidBody2DTests.cs` | 132 |
| `TestWorldManagerDefaults` | `SceneWorldDepthTests` | `static void TestWorldManagerDefaults()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 339 |
| `TestWorldManagerTransferEntity` | `SceneWorldDepthTests` | `static void TestWorldManagerTransferEntity()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 381 |
| `TestWorldManagerUpdateAll` | `SceneWorldDepthTests` | `static void TestWorldManagerUpdateAll()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 363 |
| `TestWorldMatrixHierarchy` | `SkinningDepthTests` | `static void TestWorldMatrixHierarchy()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 65 |
| `TestWorldMatrixRotationAccumulation` | `SkinningDepthTests` | `static void TestWorldMatrixRotationAccumulation()` | `YamaEngine.Tests/SkinningDepthTests.cs` | 81 |
| `TestWorldPositionStaysOnReparent` | `SceneTreeTests` | `static void TestWorldPositionStaysOnReparent()` | `YamaEngine.Tests/SceneTreeTests.cs` | 127 |
| `TestWorldRealAddSystemAndUpdate` | `SceneWorldDepthTests` | `static void TestWorldRealAddSystemAndUpdate()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 239 |
| `TestWorldRealDefaults` | `SceneWorldDepthTests` | `static void TestWorldRealDefaults()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 223 |
| `TestWorldRealFixedStep` | `SceneWorldDepthTests` | `static void TestWorldRealFixedStep()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 256 |
| `TestWorldRealPauseAndTimeScale` | `SceneWorldDepthTests` | `static void TestWorldRealPauseAndTimeScale()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 279 |
| `TestWorldRealQueryCache` | `SceneWorldDepthTests` | `static void TestWorldRealQueryCache()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 323 |
| `TestWorldRealStartStop` | `SceneWorldDepthTests` | `static void TestWorldRealStartStop()` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 301 |
| `TestWorldResolvesOverlap` | `CelPhysics2DDepthTests` | `static void TestWorldResolvesOverlap()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 200 |
| `TestWorldRestsOnFloor` | `RigidBody2DTests` | `static void TestWorldRestsOnFloor()` | `YamaEngine.Tests/RigidBody2DTests.cs` | 181 |
| `TestWorldStepRotates` | `RigidBody2DRotationTests` | `static void TestWorldStepRotates()` | `YamaEngine.Tests/RigidBody2DRotationTests.cs` | 186 |
| `TestWorldToMapWithTranslation` | `TileMapTests` | `static void TestWorldToMapWithTranslation()` | `YamaEngine.Tests/TileMapTests.cs` | 146 |
| `TestWorldToScreenCenter` | `CelCameraProjectionDepthTests` | `static void TestWorldToScreenCenter()` | `YamaEngine.Tests/CelCameraProjectionDepthTests.cs` | 40 |
| `TestWorldToScreenRight` | `CelCameraProjectionDepthTests` | `static void TestWorldToScreenRight()` | `YamaEngine.Tests/CelCameraProjectionDepthTests.cs` | 48 |
| `TestWriteReadObject` | `BinarySerializerDepthTests` | `static void TestWriteReadObject()` | `YamaEngine.Tests/BinarySerializerDepthTests.cs` | 176 |
| `TestYAxisFollow` | `Camera2DSmoothingDepthTests` | `static void TestYAxisFollow()` | `YamaEngine.Tests/Camera2DSmoothingDepthTests.cs` | 123 |
| `TestYCoCgColorSpaceRoundTrips` | `RenderTests` | `static void TestYCoCgColorSpaceRoundTrips()` | `YamaEngine.Tests/RenderTests.cs` | 379 |
| `TestYSortDisabledKeepsTreeOrder` | `YSortTests` | `static void TestYSortDisabledKeepsTreeOrder()` | `YamaEngine.Tests/YSortTests.cs` | 35 |
| `TestYSortRespectsZIndexFirst` | `YSortTests` | `static void TestYSortRespectsZIndexFirst()` | `YamaEngine.Tests/YSortTests.cs` | 78 |
| `TestYSortSortsByGlobalY` | `YSortTests` | `static void TestYSortSortsByGlobalY()` | `YamaEngine.Tests/YSortTests.cs` | 15 |
| `TestYSortStableForEqualY` | `YSortTests` | `static void TestYSortStableForEqualY()` | `YamaEngine.Tests/YSortTests.cs` | 95 |
| `TestYSortUsesGlobalYFromParent` | `YSortTests` | `static void TestYSortUsesGlobalYFromParent()` | `YamaEngine.Tests/YSortTests.cs` | 52 |
| `TestYamaRandomNextNonPositiveRejected` | `FoundationalDepthTests` | `static void TestYamaRandomNextNonPositiveRejected()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 229 |
| `TestYamaRandomRangeSemantics` | `CoreTests` | `static void TestYamaRandomRangeSemantics()` | `YamaEngine.Tests/CoreTests.cs` | 38 |
| `TestYamaRandomSeedReproducibility` | `CoreTests` | `static void TestYamaRandomSeedReproducibility()` | `YamaEngine.Tests/CoreTests.cs` | 21 |
| `TestYamaRandomZeroSeedNonDegenerate` | `FoundationalDepthTests` | `static void TestYamaRandomZeroSeedNonDegenerate()` | `YamaEngine.Tests/FoundationalDepthTests.cs` | 183 |
| `TestZeroDeltaTimeNoStep` | `CelPhysics2DDepthTests` | `static void TestZeroDeltaTimeNoStep()` | `YamaEngine.Tests/CelPhysics2DDepthTests.cs` | 116 |
| `TestZeroIntensity` | `Light2DDepthTests` | `static void TestZeroIntensity()` | `YamaEngine.Tests/Light2DDepthTests.cs` | 215 |
| `TestZeroMarginImmediateFollow` | `Camera2DDragMarginTests` | `static void TestZeroMarginImmediateFollow()` | `YamaEngine.Tests/Camera2DDragMarginTests.cs` | 117 |
| `TestZeroOpacityLayerFiltered` | `CelRenderLayers2DDepthTests` | `static void TestZeroOpacityLayerFiltered()` | `YamaEngine.Tests/CelRenderLayers2DDepthTests.cs` | 144 |
| `TestZeroSpeedNoMove` | `Camera2DSmoothingDepthTests` | `static void TestZeroSpeedNoMove()` | `YamaEngine.Tests/Camera2DSmoothingDepthTests.cs` | 113 |
| `TestZonePathBasics` | `CelZoneGraphDepthTests` | `static void TestZonePathBasics()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 281 |
| `TestZonePathGetPositionAtDistance` | `CelZoneGraphDepthTests` | `static void TestZonePathGetPositionAtDistance()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 294 |
| `TestZonePathGetPositionAtT` | `CelZoneGraphDepthTests` | `static void TestZonePathGetPositionAtT()` | `YamaEngine.Tests/CelZoneGraphDepthTests.cs` | 310 |
| `TestZoomClampedToOne` | `CelCameraProjectionDepthTests` | `static void TestZoomClampedToOne()` | `YamaEngine.Tests/CelCameraProjectionDepthTests.cs` | 21 |
| `TestZoomIn` | `Camera2DViewportDepthTests` | `static void TestZoomIn()` | `YamaEngine.Tests/Camera2DViewportDepthTests.cs` | 42 |
| `TestZoomScalesScreenOffset` | `CelCameraProjectionDepthTests` | `static void TestZoomScalesScreenOffset()` | `YamaEngine.Tests/CelCameraProjectionDepthTests.cs` | 85 |
| `Tick` | `CelStateTreeDepthTests` | `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 35 |
| `Tick` | `NpcRuntimeDeepTests` | `void Tick(string id, float dt)` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 120 |
| `TickCount` | `GameFrameworkWiringTests` | `int TickCount` | `YamaEngine.Tests/GameFrameworkWiringTests.cs` | 23 |
| `TickCount` | `GameFrameworkWiringTests` | `int TickCount` | `YamaEngine.Tests/GameFrameworkWiringTests.cs` | 34 |
| `TickCount` | `TrackingActor` | `int TickCount` | `YamaEngine/Testing/GameplayTests.cs` | 119 |
| `TickCount` | `TrackingActor` | `int TickCount` | `YamaEngine.Tests/TestHelpers.cs` | 146 |
| `TickCount` | `TrackingComponent` | `int TickCount` | `YamaEngine/Testing/GameplayTests.cs` | 130 |
| `TickCount` | `TrackingComponent` | `int TickCount` | `YamaEngine.Tests/TestHelpers.cs` | 157 |
| `TickEnabled` | `TrackingComponent` | `bool TickEnabled` | `YamaEngine/Testing/GameplayTests.cs` | 132 |
| `TickResult` | `CelStateTreeDepthTests` | `EStateTreeRunStatus TickResult = EStateTreeRunStatus.Running` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 32 |
| `Ticks` | `NpcRuntimeDeepTests` | `int Ticks` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 118 |
| `ToBytes` | `AudioRealDecoderTests` | `byte[] ToBytes()` | `YamaEngine.Tests/AudioRealDecoderTests.cs` | 477 |
| `ToDictionary` | `TestRow` | `override System.Collections.Generic.Dictionary<string, string> ToDictionary()` | `YamaEngine.Tests/DataTableDepthTests.cs` | 111 |
| `TotalDeltaSeconds` | `RuntimeCounterComponent` | `float TotalDeltaSeconds` | `YamaEngine.Tests/TestHelpers.cs` | 101 |
| `TotalDeltaSeconds` | `RuntimeTests` | `float TotalDeltaSeconds` | `YamaEngine/Testing/RuntimeTests.cs` | 136 |
| `TriangleArea` | `TestHelpers` | `static float TriangleArea(EditableMesh mesh, MeshFace face)` | `YamaEngine.Tests/TestHelpers.cs` | 86 |
| `TrueCondition` | `CelStateTreeDepthTests` | `TrueCondition()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 42 |
| `Update` | `CounterComponent` | `override void Update(float dt)` | `YamaEngine.Tests/SceneObjectTests.cs` | 23 |
| `Update` | `RuntimeCounterComponent` | `void Update(float deltaTime, SceneObject owner)` | `YamaEngine.Tests/TestHelpers.cs` | 108 |
| `Update` | `RuntimeInputMoverComponent` | `void Update(float deltaTime, SceneObject owner)` | `YamaEngine.Tests/TestHelpers.cs` | 137 |
| `Update` | `RuntimeTests` | `void Update(float deltaTime, YamaEngine.Assets.SceneObject owner)` | `YamaEngine/Testing/RuntimeTests.cs` | 140 |
| `Update` | `SceneTreeTests` | `override void Update(float dt)` | `YamaEngine.Tests/SceneTreeTests.cs` | 29 |
| `Update` | `SceneTreeTests` | `override void Update(float dt)` | `YamaEngine.Tests/SceneTreeTests.cs` | 52 |
| `UpdateCount` | `CountingSystem` | `int UpdateCount` | `YamaEngine.Tests/SceneWorldDepthTests.cs` | 22 |
| `UpdateCount` | `RuntimeCounterComponent` | `int UpdateCount` | `YamaEngine.Tests/TestHelpers.cs` | 100 |
| `UpdateCount` | `RuntimeTests` | `int UpdateCount` | `YamaEngine/Testing/RuntimeTests.cs` | 135 |
| `UpdateInput` | `RuntimeInputMoverComponent` | `void UpdateInput(float deltaTime, SceneObject owner, InputSystem input)` | `YamaEngine.Tests/TestHelpers.cs` | 130 |
| `UvUnwrapperPlanarBoxAndSphericalProjection` | `ModelingTests` | `void UvUnwrapperPlanarBoxAndSphericalProjection()` | `YamaEngine/Testing/ModelingTests.cs` | 82 |
| `Value` | `SceneTreeTests` | `int Value` | `YamaEngine.Tests/SceneTreeTests.cs` | 37 |
| `Vector3Addition` | `MathTests` | `void Vector3Addition()` | `YamaEngine/Testing/MathTests.cs` | 13 |
| `Vector3Cross` | `MathTests` | `void Vector3Cross()` | `YamaEngine/Testing/MathTests.cs` | 32 |
| `Vector3Dot` | `MathTests` | `void Vector3Dot()` | `YamaEngine/Testing/MathTests.cs` | 24 |
| `Vector3Length` | `MathTests` | `void Vector3Length()` | `YamaEngine/Testing/MathTests.cs` | 64 |
| `Vel` | `NetworkTests` | `float Vel` | `YamaEngine.Tests/NetworkTests.cs` | 133 |
| `WeaponName` | `TestSwordData` | `string WeaponName` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 24 |
| `Wings` | `DragonData` | `int Wings` | `YamaEngine.Tests/DataAssetDepthTests.cs` | 38 |
| `Wire` | `Area2DTests` | `void Wire(Area2D area)` | `YamaEngine.Tests/Area2DTests.cs` | 21 |
| `Write` | `ResourceSaverTests` | `void Write(string path, string data)` | `YamaEngine.Tests/ResourceSaverTests.cs` | 40 |
| `Write` | `ResourceSaverTests` | `void Write(string path, string data)` | `YamaEngine.Tests/ResourceSaverTests.cs` | 53 |
| `WriteBits` | `AudioRealDecoderTests` | `void WriteBits(int value, int count)` | `YamaEngine.Tests/AudioRealDecoderTests.cs` | 456 |
| `message` | `TestHelpers` | `static void AssertEqual<T>(T expected, T actual, string message)` | `YamaEngine.Tests/TestHelpers.cs` | 31 |
| `new` | `AiNpcIntegrationTests` | `readonly List<string> Sent = new()` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 417 |
| `new` | `Area2DTests` | `List<string> Entered = new()` | `YamaEngine.Tests/Area2DTests.cs` | 19 |
| `new` | `Area2DTests` | `List<string> Exited = new()` | `YamaEngine.Tests/Area2DTests.cs` | 20 |
| `new` | `CelFSMDepthTests` | `List<string> Log = new()` | `ci/quarantine-tests/CelFSMDepthTests.cs` | 18 |
| `new` | `CelStateTreeDepthTests` | `List<string> Log = new()` | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 31 |
| `new` | `GodotResourceLoaderTests` | `readonly Dictionary<string, string> Files = new(StringComparer.OrdinalIgnoreCase)` | `YamaEngine.Tests/GodotResourceLoaderTests.cs` | 30 |
| `new` | `KimodoTestJson` | `static readonly JsonSerializerOptions Options = new()` | `YamaEngine.Tests/AiNpcIntegrationTests.cs` | 457 |
| `new` | `NpcRuntimeDeepTests` | `readonly List<NpcRtCommand> Applied = new()` | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 117 |
| `new` | `ResourceSaverTests` | `readonly Dictionary<string, string> Files = new(StringComparer.OrdinalIgnoreCase)` | `YamaEngine.Tests/ResourceSaverTests.cs` | 39 |
| `new` | `ResourceSaverTests` | `readonly Dictionary<string, string> Files = new(StringComparer.OrdinalIgnoreCase)` | `YamaEngine.Tests/ResourceSaverTests.cs` | 52 |
| `new` | `SceneTreeTests` | `readonly System.Collections.Generic.List<string> Log = new()` | `YamaEngine.Tests/SceneTreeTests.cs` | 43 |
| `new` | `SpatialReasoningTests` | `List<(Vector3 min, Vector3 max)> Boxes = new()` | `YamaEngine.Tests/SpatialReasoningTests.cs` | 22 |
