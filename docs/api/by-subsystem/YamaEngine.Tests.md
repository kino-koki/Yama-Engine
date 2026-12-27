# API 参考 · YamaEngine.Tests

> 源码目录 `YamaEngine.Tests` 下 225 个 C# 文件、250 个类型声明、3371 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 225 |
| 类型声明 | 250 |
| 公开/受保护成员 | 3371 |
| 带 XML/行注释的类型 | 85 |
| 源码行数（含注释与空行） | 62094 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Tests` — 250 个类型

## 类型与成员

### 源文件 `YamaEngine.Tests/AIControllerDepthTests.cs`

该文件 679 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.AI`, `YamaEngine.AI.AIController = AIController`, `YamaEngine.GameFramework`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AIControllerDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/AIControllerDepthTests.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：62
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / AIController 深度测试。对齐 UE5 AIController + Utility AI 决策。 / 覆盖：AIStateType/AIState/AIStateTransition/AIAction/AIDecisionMaker

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAIStateTypeValues()` | 52 |  |
| `static void TestMessageTypeValues()` | 68 |  |
| `static void TestAIStateDefaults()` | 85 |  |
| `static void TestAIStateEnterResetElapsedTime()` | 98 |  |
| `static void TestAIStateUpdateAccumulates()` | 107 |  |
| `static void TestAIStateDurationExpiredNoLimit()` | 116 |  |
| `static void TestAIStateDurationExpiredWithLimit()` | 124 |  |
| `static void TestAIStateCallbacks()` | 134 |  |
| `static void TestTransitionDefaults()` | 154 |  |
| `static void TestTransitionCtor()` | 164 |  |
| `static void TestTransitionEvaluateTrue()` | 172 |  |
| `static void TestTransitionEvaluateFalse()` | 178 |  |
| `static void TestTransitionNoCondition()` | 184 |  |
| `static void TestTransitionOneShot()` | 191 |  |
| `static void TestTransitionOnTransitionCallback()` | 198 |  |
| `static void TestActionDefaults()` | 213 |  |
| `static void TestActionEvaluateScore()` | 223 |  |
| `static void TestActionEvaluateScoreUnavailable()` | 230 |  |
| `static void TestActionExecuteAbort()` | 237 |  |
| `TestActionStub()` | 251 |  |
| `override bool IsComplete(AIController controller)` | 252 |  |
| `static void TestActionCustomEvaluateCost()` | 255 |  |
| `static void TestPatrolActionDefaults()` | 265 |  |
| `static void TestChaseActionDefaults()` | 272 |  |
| `static void TestAttackActionDefaults()` | 280 |  |
| `static void TestFleeActionDefaults()` | 288 |  |
| `static void TestSearchActionDefaults()` | 296 |  |
| `static void TestUseCoverActionDefaults()` | 304 |  |
| `static void TestHealActionDefaults()` | 311 |  |
| `static void TestRallyActionDefaults()` | 319 |  |
| `static void TestDecisionMakerDefaults()` | 328 |  |
| `static void TestDecisionMakerRegisterUnregister()` | 335 |  |
| `static void TestDecisionMakerDecideBestAction()` | 347 |  |
| `static void TestDecisionMakerNoAvailableAction()` | 362 |  |
| `static void TestDecisionMakerExecuteBestAction()` | 373 |  |
| `static void TestDecisionMakerOnActionChanged()` | 383 |  |
| `static void TestDecisionMakerUpdate()` | 403 |  |
| `static void TestDecisionMakerForceAction()` | 425 |  |
| `static void TestMemoryDefaults()` | 438 |  |
| `static void TestMemoryUpdateTarget()` | 446 |  |
| `static void TestMemoryGetLastKnownPosition()` | 454 |  |
| `static void TestMemoryGetLastKnownPositionUnknown()` | 464 |  |
| `static void TestMemoryGetLastKnownPositionAny()` | 471 |  |
| `static void TestMemoryGetKnownTargets()` | 479 |  |
| `static void TestMemoryGetClosestTarget()` | 487 |  |
| `static void TestMemoryGetHighestThreatTarget()` | 497 |  |
| `static void TestMemoryForgetAfterTime()` | 506 |  |
| `static void TestMemoryClearAll()` | 516 |  |
| `static void TestMemoryOnTargetForgotten()` | 525 |  |
| `static void TestMemoryOnThreatChanged()` | 535 |  |
| `static void TestCommunicationDefaults()` | 546 |  |
| `static void TestCommunicationRegisterMember()` | 553 |  |
| `static void TestCommunicationUnregisterMember()` | 563 |  |
| `static void TestCommunicationBroadcastToTeam()` | 574 |  |
| `static void TestCommunicationMessageExpiry()` | 595 |  |
| `static void TestCommunicationAIMessageDefaults()` | 609 |  |
| `static void TestControllerDefaults()` | 622 |  |
| `static void TestControllerDefaultStatesRegistered()` | 633 |  |
| `static void TestControllerDefaultActionsRegistered()` | 642 |  |
| `static void TestControllerTeamRegistration()` | 649 |  |
| `static void TestControllerForceState()` | 663 |  |
| `static void TestControllerOnStateChanged()` | 670 |  |

### 源文件 `YamaEngine.Tests/AIControllerTests.cs`

该文件 75 行；下列 1 个类型声明。
文件级 using（3）：`System`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AIControllerTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/AIControllerTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>AIController TickAI 链路验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAIControllerPossessInitializesPerception()` | 14 | summary>Possess 应绑定 OwnerPawn 并注册默认感官。</summary> |
| `static void TestAIControllerTickAIDrivesPerception()` | 27 | summary>TickAI 应驱动感知：已注入刺激保留在已知列表。</summary> |
| `static void TestAIControllerTickAIUpdatesMemory()` | 42 | summary>TickAI 应把感知目标写入记忆（感知→记忆闭环）。</summary> |
| `static void TestAIControllerTickAIStateMachineRuns()` | 57 | summary>TickAI 应驱动状态机且可重复调用（不抛异常）。</summary> |

### 源文件 `YamaEngine.Tests/AITests.cs`

该文件 200 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AITests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/AITests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestGoapWorldStateSemantics()` | 22 |  |
| `static void TestGoapPlannerGeneratesOrderedPlan()` | 54 |  |
| `static void TestSeekBehaviorDrivesTowardTarget()` | 96 |  |
| `static void TestArrivalBehaviorSlowsNearTarget()` | 107 |  |
| `static void TestSeparationBehaviorPushesAwayFromNeighbors()` | 126 |  |
| `static void TestAlignmentBehaviorMatchesNeighborVelocity()` | 142 |  |
| `static void TestCohesionBehaviorSeeksGroupCenter()` | 155 |  |
| `static void TestPathOptimizationCornersAndTortuosity()` | 169 |  |

### 源文件 `YamaEngine.Tests/AdvancedLightingBridgeTests.cs`

该文件 351 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `System.Reflection`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AdvancedLightingBridgeTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/AdvancedLightingBridgeTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAdvancedLightingInputValidation()` | 69 |  |
| `static void TestAdvancedLightingDisabledSkips()` | 83 |  |
| `static void TestAdvancedLightingExecuteChain()` | 94 |  |
| `static void TestAdvancedLightingFrameAdvance()` | 111 |  |
| `static void TestAdvancedLightingResizeResetsDenoiser()` | 123 |  |
| `static void TestAdvancedLightingNoisyColorOverride()` | 135 |  |
| `static void TestAdvancedLightingInvalidInputSkips()` | 150 |  |
| `static void TestAdvancedLightingResetKeepsCounters()` | 159 |  |
| `static void TestAdvancedLightingDiagnosticsParseable()` | 171 |  |
| `static void TestAdvancedLightingSceneRendererWiring()` | 186 |  |
| `int Calls` | 211 |  |
| `FixedFrameSource(AdvancedLightingFrameInput? input)` | 212 |  |
| `AdvancedLightingFrameInput? GetFrame(int width, int height)` | 213 |  |
| `static void TestAdvancedLightingDriverNoSourceSkips()` | 222 |  |
| `static void TestAdvancedLightingDriverValidSourceDrives()` | 231 |  |
| `static void TestAdvancedLightingDriverSourceRemovalSkips()` | 249 |  |
| `static void TestAdvancedLightingDriverInvalidInputOrSizeSkips()` | 261 |  |
| `static void TestAdvancedLightingDriverDisabledSkips()` | 274 |  |
| `int RenderCalls` | 290 |  |
| `int LastWidth, LastHeight` | 291 |  |
| `float LastDeltaTime` | 292 |  |
| `Vector3 LastCameraPos` | 293 |  |
| `void Render(YamaEngine.RHI.RHICommandList cmdList, in Matrix4x4 view,` | 295 |  |
| `static void TestPathTracerHookInterfaceIsImplementedByRealTracer()` | 304 |  |
| `static void TestPathTracerHookPolicyRejectsUnconfiguredPaths()` | 315 |  |
| `static void TestPathTracerHookPolicyAcceptsConfiguredPath()` | 327 |  |
| `static void TestPathTracerHookDiagnosticsReflectsRegistration()` | 342 |  |

### 源文件 `YamaEngine.Tests/AiNpcIntegrationTests.cs`

该文件 463 行；下列 2 个类型声明。
文件级 using（18）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Net`, `System.Net.Http`, `System.Numerics`, `System.Text`, `System.Text.Json`, `System.Threading`, `System.Threading.Channels`, `System.Threading.Tasks`, `YamaEngine.Animation`, `YamaEngine.Animation.Skeleton = Skeleton`, `YamaEngine.Assets`, `YamaEngine.NPC`, `YamaEngine.NPC.AiNpc`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AiNpcIntegrationTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/AiNpcIntegrationTests.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>AI NPC 正式接入测试：Kimodo 动作协议/转换 + MOSS-Live 全双工 + 融合状态机。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestConfigRoundtrip(string tempRoot)` | 25 |  |
| `static void TestKimodoConverterProducesPlayableClip()` | 40 |  |
| `static void TestKimodoConverterRetargetsExistingSkeleton()` | 71 |  |
| `static void TestFootContactExtractionByFrame()` | 85 | summary>Unity5 深度：足部接触提取按帧推进，无数据时回退为全程触地。</summary> |
| `static void TestMotionPostProcessorPipelineIsStable()` | 114 | summary> |
| `static void TestKimodoHttpClientRoundtrip()` | 174 |  |
| `static void TestMossLiveDuplexTransport()` | 191 |  |
| `static void TestAiNpcActionFusionAndBargeIn()` | 222 |  |
| `static void TestAiNpcAgentSharesMindModelWithNpcBrain()` | 277 | summary>语音/动作 Agent 绑定 NpcBrain 后：人格注入完整心智、情绪回写、对话记忆回写。</summary> |
| `FakeKimodoSource(KimodoMotionResponse motion)` | 386 |  |
| `Task<KimodoHealthResponse> HealthAsync(CancellationToken ct = default)` | 388 |  |
| `Task<KimodoMotionResponse> GenerateAsync(KimodoGenerateRequest request, CancellationToken ct = default)` | 391 |  |
| `Uri? LastRequestUri` | 398 |  |
| `string LastRequestBody` | 399 |  |
| `StubHttpHandler(string response)` | 401 |  |
| `override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)` | 403 |  |
| `readonly List<string> Sent = new()` | 417 |  |
| `bool IsConnected` | 418 |  |
| `void Push(string json)` | 420 |  |
| `Task ConnectAsync(Uri uri, CancellationToken ct)` | 422 |  |
| `Task SendAsync(string text, CancellationToken ct)` | 428 |  |
| `async Task<string?> ReceiveAsync(CancellationToken ct)` | 434 |  |
| `Task CloseAsync(CancellationToken ct)` | 440 |  |
| `ValueTask DisposeAsync()` | 447 |  |

#### `YamaEngine.Tests.KimodoTestJson`

- 类别：`internal static class`
- 声明位置：`YamaEngine.Tests/AiNpcIntegrationTests.cs:455`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly JsonSerializerOptions Options = new()` | 457 |  |

### 源文件 `YamaEngine.Tests/AnimGraphEditorTests.cs`

该文件 154 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Numerics`, `YamaEngine.Animation`, `YamaEngine.Editor`, `YamaEngine.Editor.Panels`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AnimGraphEditorTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/AnimGraphEditorTests.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>动画蓝图编辑器面板验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestPanelOpenNewAsset()` | 23 | summary>新建资产并打开。</summary> |
| `static void TestPanelBuildPreview()` | 36 | summary>从资产构建预览运行时。</summary> |
| `static void TestPanelParametersDriveState()` | 56 | summary>SetFloat 驱动状态转移（Speed > 阈值 → Idle→Run）。</summary> |
| `static void TestPanelSetTrigger()` | 77 | summary>SetTrigger 驱动转移。</summary> |
| `static void TestPanelTickPreviewAdvancesState()` | 102 | summary>TickPreview 推进状态时间。</summary> |
| `static void TestPanelRegisteredInMainWindow()` | 122 | summary>面板注册属性（可注册到 MainEditorWindow 的 EditorPanel）。</summary> |

### 源文件 `YamaEngine.Tests/AnimatedSpriteEditorTests.cs`

该文件 279 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AnimatedSpriteEditorTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/AnimatedSpriteEditorTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAddAnimationAndListNames()` | 45 |  |
| `static void TestRemoveAnimation()` | 59 |  |
| `static void TestSetAndGetFps()` | 70 |  |
| `static void TestSetAndGetLoop()` | 79 |  |
| `static void TestGetFrameCount()` | 88 |  |
| `static void TestInsertFrameAtPosition()` | 96 |  |
| `static void TestInsertFrameClampIndex()` | 107 |  |
| `static void TestRemoveFrame()` | 116 |  |
| `static void TestSetGetFrameRegion()` | 126 |  |
| `static void TestClearAllAnimations()` | 135 |  |
| `static void TestAnimSpriteStateMachine()` | 144 |  |
| `static void TestAnimSpriteFrameAdvancement()` | 165 |  |
| `static void TestAnimSpriteLoopWrap()` | 184 |  |
| `static void TestAnimSpriteNonLoopEnd()` | 196 |  |
| `static void TestAnimSpriteSpeedScale()` | 213 |  |
| `static void TestAnimSpriteSpeedScaleZero()` | 225 |  |
| `static void TestAnimSpriteSwitchAnimation()` | 235 |  |
| `static void TestAnimSpritePlayUnknownThrows()` | 253 |  |
| `static void TestAnimSpritePauseStopsFrameAdvance()` | 261 |  |

### 源文件 `YamaEngine.Tests/AnimationBlueprintTests.cs`

该文件 182 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Animation`, `YamaEngine.ECS`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AnimationBlueprintTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/AnimationBlueprintTests.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>动画蓝图 (数据驱动 AnimatorController) 运行时填充验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAnimationBlueprintBuildsControllerAndFillsHook()` | 42 | summary>资产 → 工厂 → Animator.Controller 挂载 → Idle→Run 转移 (钩子已填充)。</summary> |
| `static void TestAnimationBlueprintBlendTreeStateInterpolates()` | 75 | summary>资产 1D 混合树状态应按 Speed 权重混合输出。</summary> |
| `static void TestBlendTreeRealMotionBridgesGraph()` | 104 | summary>BlendTreeReal (BlendNode 图) 应可作为状态机 Motion (断连缺口闭合)。</summary> |
| `static void TestEcsBridgeFillsControllerFromBlueprint()` | 138 | summary>EcsAnimationBridge 应从蓝图资产填充 Animator.Controller (资源管线填充)。</summary> |

### 源文件 `YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs`

该文件 249 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.GameFramework`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AnimationPlayerExtraDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/AnimationPlayerExtraDepthTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestDefaultState()` | 41 |  |
| `static void TestAddHasGet()` | 54 |  |
| `static void TestAddOverwrites()` | 69 |  |
| `static void TestPlayUnknownThrows()` | 80 |  |
| `static void TestPlayStarts()` | 89 |  |
| `static void TestPlayAdvances()` | 102 |  |
| `static void TestStopResets()` | 115 |  |
| `static void TestPlayRestarts()` | 130 |  |
| `static void TestRotationTrackSlerp()` | 144 |  |
| `static void TestScaleTrackDrivesTransform()` | 162 |  |
| `static void TestTranslationTrackDrivesTransform()` | 178 |  |
| `static void TestStopClearsQueue()` | 193 |  |
| `static void TestSpeedScaleReset()` | 209 |  |
| `static void TestFinishStopsPlaying()` | 222 |  |
| `static void TestLoopStaysPlaying()` | 237 |  |

### 源文件 `YamaEngine.Tests/AnimationStateMachineTests.cs`

该文件 142 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Linq`, `System.Numerics`, `YamaEngine.Animation`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AnimationStateMachineTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/AnimationStateMachineTests.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>AnimatorController / 状态机 / BlendTree 验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAnimatorControllerTransitionsOnParameter()` | 41 | summary>参数条件应驱动 Idle→Run 转移。</summary> |
| `static void TestAnimatorControllerFiresEvents()` | 72 | summary>跨越剪辑事件时间点应触发事件。</summary> |
| `static void TestBlendTreeStateMotionInterpolates()` | 98 | summary>BlendTree(1D) 作为状态 Motion 应按参数权重混合输出。</summary> |
| `static void TestAnimatorDelegatesToController()` | 125 | summary>Animator.Controller 应委托到 AnimatorController 管线。</summary> |

### 源文件 `YamaEngine.Tests/AnimationTests.cs`

该文件 459 行；下列 1 个类型声明。
文件级 using（12）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.Animation`, `YamaEngine.Animation.RuntimeGraph`, `YamaEngine.Assets`, `YamaEngine.Modeling`, `YamaEngine.Skinning`, `YamaEngine.Skinning.Skeleton = Skeleton`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AnimationTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/AnimationTests.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSkeletonCreateBipedHierarchy()` | 20 |  |
| `static void TestSkeletonRoundtripWithMeta(string tempRoot)` | 36 |  |
| `static void TestSkinBindingAutoWeightsAreNormalized()` | 57 |  |
| `static void TestCpuSkinningDeformsMeshWithPose()` | 73 |  |
| `static void TestAnimationClipSamplesBoneKeyframes()` | 88 |  |
| `static void TestAnimationClipLoopsAndRoundtrips(string tempRoot)` | 104 |  |
| `static void TestAnimatorCrossFadesBetweenStates()` | 123 |  |
| `static void TestMotionMatchingSelectsBestMatchByVelocity()` | 162 | summary> |
| `static void TestRootMotionExtractionTranslationAndVelocity()` | 207 | summary> |
| `static void TestAnimationCompressionRemovesRedundantCollinearKeys()` | 246 | summary> |
| `static void TestLayeredBoneBlendMasksUpperBodyOnly()` | 286 | summary> |
| `static void TestAnimSyncGroupKeepsDifferentLengthClipsInPhase()` | 332 | summary> |
| `static void TestAdditiveBlendLayerAddsRotationDelta()` | 369 | summary> |
| `static void TestAimOffsetAdditiveWeightInterpolation()` | 414 | summary> |

### 源文件 `YamaEngine.Tests/ApiSurfaceContractTests.cs`

该文件 3275 行；下列 1 个类型声明。
文件级 using（2）：`System.Reflection`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.ApiSurfaceContractTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/ApiSurfaceContractTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：89
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestApiSurface_AI_0()` | 21 |  |
| `static void TestApiSurface_Animation_0()` | 37 |  |
| `static void TestApiSurface_Animation_1()` | 77 |  |
| `static void TestApiSurface_Audio_0()` | 92 |  |
| `static void TestApiSurface_Core_0()` | 110 |  |
| `static void TestApiSurface_Diagnostics_0()` | 138 |  |
| `static void TestApiSurface_Gameplay_0()` | 146 |  |
| `static void TestApiSurface_Gameplay_1()` | 186 |  |
| `static void TestApiSurface_Gameplay_2()` | 226 |  |
| `static void TestApiSurface_Gameplay_3()` | 266 |  |
| `static void TestApiSurface_Gameplay_4()` | 306 |  |
| `static void TestApiSurface_Gameplay_5()` | 346 |  |
| `static void TestApiSurface_Gameplay_6()` | 386 |  |
| `static void TestApiSurface_Gameplay_7()` | 426 |  |
| `static void TestApiSurface_Gameplay_8()` | 466 |  |
| `static void TestApiSurface_Gameplay_9()` | 506 |  |
| `static void TestApiSurface_Gameplay_10()` | 546 |  |
| `static void TestApiSurface_Gameplay_11()` | 586 |  |
| `static void TestApiSurface_Gameplay_12()` | 626 |  |
| `static void TestApiSurface_Gameplay_13()` | 666 |  |
| `static void TestApiSurface_Gameplay_14()` | 706 |  |
| `static void TestApiSurface_Gameplay_15()` | 746 |  |
| `static void TestApiSurface_Gameplay_16()` | 786 |  |
| `static void TestApiSurface_Gameplay_17()` | 826 |  |
| `static void TestApiSurface_Gameplay_18()` | 866 |  |
| `static void TestApiSurface_Gameplay_19()` | 906 |  |
| `static void TestApiSurface_Gameplay_20()` | 946 |  |
| `static void TestApiSurface_Gameplay_21()` | 986 |  |
| `static void TestApiSurface_Gameplay_22()` | 1026 |  |
| `static void TestApiSurface_Gameplay_23()` | 1066 |  |
| `static void TestApiSurface_Gameplay_24()` | 1106 |  |
| `static void TestApiSurface_Gameplay_25()` | 1146 |  |
| `static void TestApiSurface_Gameplay_26()` | 1186 |  |
| `static void TestApiSurface_Gameplay_27()` | 1226 |  |
| `static void TestApiSurface_Gameplay_28()` | 1266 |  |
| `static void TestApiSurface_Gameplay_29()` | 1306 |  |
| `static void TestApiSurface_Gameplay_30()` | 1346 |  |
| `static void TestApiSurface_Gameplay_31()` | 1386 |  |
| `static void TestApiSurface_Gameplay_32()` | 1426 |  |
| `static void TestApiSurface_Gameplay_33()` | 1466 |  |
| `static void TestApiSurface_Gameplay_34()` | 1506 |  |
| `static void TestApiSurface_Gameplay_35()` | 1546 |  |
| `static void TestApiSurface_Gameplay_36()` | 1586 |  |
| `static void TestApiSurface_Gameplay_37()` | 1626 |  |
| `static void TestApiSurface_Gameplay_38()` | 1666 |  |
| `static void TestApiSurface_Gameplay_39()` | 1706 |  |
| `static void TestApiSurface_Gameplay_40()` | 1746 |  |
| `static void TestApiSurface_Gameplay_41()` | 1786 |  |
| `static void TestApiSurface_Gameplay_42()` | 1826 |  |
| `static void TestApiSurface_Gameplay_43()` | 1866 |  |
| `static void TestApiSurface_Gameplay_44()` | 1906 |  |
| `static void TestApiSurface_Gameplay_45()` | 1946 |  |
| `static void TestApiSurface_Gameplay_46()` | 1986 |  |
| `static void TestApiSurface_Gameplay_47()` | 2026 |  |
| `static void TestApiSurface_Gameplay_48()` | 2066 |  |
| `static void TestApiSurface_Gameplay_49()` | 2106 |  |
| `static void TestApiSurface_Gameplay_50()` | 2146 |  |
| `static void TestApiSurface_Gameplay_51()` | 2186 |  |
| `static void TestApiSurface_Gameplay_52()` | 2226 |  |
| `static void TestApiSurface_Gameplay_53()` | 2266 |  |
| `static void TestApiSurface_Gameplay_54()` | 2306 |  |
| `static void TestApiSurface_Gameplay_55()` | 2346 |  |
| `static void TestApiSurface_Gameplay_56()` | 2386 |  |
| `static void TestApiSurface_Gameplay_57()` | 2426 |  |
| `static void TestApiSurface_Gameplay_58()` | 2466 |  |
| `static void TestApiSurface_Gameplay_59()` | 2506 |  |
| `static void TestApiSurface_Gameplay_60()` | 2546 |  |
| `static void TestApiSurface_Gameplay_61()` | 2586 |  |
| `static void TestApiSurface_Gameplay_62()` | 2626 |  |
| `static void TestApiSurface_Gameplay_63()` | 2666 |  |
| `static void TestApiSurface_Gameplay_64()` | 2706 |  |
| `static void TestApiSurface_Gameplay_65()` | 2746 |  |
| `static void TestApiSurface_Gameplay_66()` | 2786 |  |
| `static void TestApiSurface_Gameplay_67()` | 2826 |  |
| `static void TestApiSurface_Gameplay_68()` | 2866 |  |
| `static void TestApiSurface_Gameplay_69()` | 2906 |  |
| `static void TestApiSurface_NPC_0()` | 2923 |  |
| `static void TestApiSurface_NPC_1()` | 2963 |  |
| `static void TestApiSurface_NPC_2()` | 3003 |  |
| `static void TestApiSurface_NPC_3()` | 3043 |  |
| `static void TestApiSurface_Network_0()` | 3059 |  |
| `static void TestApiSurface_Physics_0()` | 3075 |  |
| `static void TestApiSurface_Physics_1()` | 3115 |  |
| `static void TestApiSurface_Rendering_0()` | 3127 |  |
| `static void TestApiSurface_Rendering_1()` | 3167 |  |
| `static void TestApiSurface_Rendering_2()` | 3207 |  |
| `static void TestApiSurface_UI_0()` | 3241 |  |
| `static void TestApiSurface_VisualScript_0()` | 3254 |  |
| `static void TestApiSurface_World_0()` | 3263 |  |

### 源文件 `YamaEngine.Tests/Area2DTests.cs`

该文件 213 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.Area2DTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/Area2DTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> Entered = new()` | 19 |  |
| `List<string> Exited = new()` | 20 |  |
| `void Wire(Area2D area)` | 21 |  |
| `static void TestCircleCircleOverlap()` | 29 |  |
| `static void TestCircleCircleSeparate()` | 48 |  |
| `static void TestEnterThenExit()` | 62 |  |
| `static void TestRectRectOverlap()` | 83 |  |
| `static void TestRectRectSeparateOnY()` | 96 |  |
| `static void TestCircleRectOverlap()` | 109 |  |
| `static void TestCapsuleCircleOverlap()` | 123 |  |
| `static void TestShapeOffset()` | 136 |  |
| `static void TestMonitorableSymmetry()` | 150 |  |
| `static void TestMonitoringDisabled()` | 165 |  |
| `static void TestNoShapeSkipped()` | 179 |  |
| `static void TestMultipleAreas()` | 192 |  |

### 源文件 `YamaEngine.Tests/AssetDatabaseTests.cs`

该文件 83 行；下列 1 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.Prefabs`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AssetDatabaseTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/AssetDatabaseTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAssetDependencyGraphTracksSceneAndPrefabReferences(string tempRoot)` | 14 |  |
| `static void TestAssetDependencyGraphReportsMissingReferences(string tempRoot)` | 61 |  |

### 源文件 `YamaEngine.Tests/AssetHandleDepthTests.cs`

该文件 260 行；下列 3 个类型声明。
文件级 using（3）：`System`, `YamaEngine.Core`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.FakeTexture`

- 类别：`public class`
- 声明位置：`YamaEngine.Tests/AssetHandleDepthTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Tests`

#### `YamaEngine.Tests.FakeMesh`

- 类别：`public class`
- 声明位置：`YamaEngine.Tests/AssetHandleDepthTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Tests`

#### `YamaEngine.Tests.AssetHandleDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/AssetHandleDepthTests.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestHandleZero()` | 24 | summary>Zero handle：Guid=Empty/TypeName=空/IsValid=false。</summary> |
| `static void TestHandleNew()` | 32 | summary>New 生成有效句柄，DebugName 可选。</summary> |
| `static void TestHandleParse()` | 47 | summary>Parse 合法 Guid 字符串成功，非法字符串回退 Zero。</summary> |
| `static void TestHandleToString()` | 62 | summary>ToString 形如 "guid:N:TypeName"。</summary> |
| `static void TestHandleEquality()` | 73 | summary>Equals/==/!= 仅比较 Guid+TypeName，DebugName 不参与。</summary> |
| `static void TestRegistryRegisterResolve()` | 96 | summary>Register/Resolve round-trip，Resolve<T> 类型匹配返回实例。</summary> |
| `static void TestRegistryResolveZero()` | 117 | summary>Resolve Zero handle 返回 null（不查表）。</summary> |
| `static void TestRegistryUnregister()` | 126 | summary>Unregister 后 Resolve 返回 null，IsLoaded=false。</summary> |
| `static void TestRegistryWeakReferenceSemantics()` | 144 | summary>WeakReference 语义：无强引用时对象可被 GC，Resolve 返回 null。</summary> |
| `static void TestRegistryClear()` | 166 | summary>Clear 清空所有句柄。</summary> |
| `static void TestSoftPtrDefault()` | 185 | summary>默认构造：Handle=Zero/IsLoaded=false/Get()=null。</summary> |
| `static void TestSoftPtrLazyLoad()` | 195 | summary>Get() 懒加载：注册前 null，注册后命中，缓存生效。</summary> |
| `static void TestSoftPtrSetHandleResetsCache()` | 226 | summary>SetHandle 切换到不同 handle 重置缓存；切到相同 handle 不重置。</summary> |

### 源文件 `YamaEngine.Tests/AtmosphericScatteringDepthTests.cs`

该文件 115 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AtmosphericScatteringDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/AtmosphericScatteringDepthTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestRayleighBlueScattersMore()` | 18 | summary>Rayleigh 截面基准值：550nm 处 RGB=(5.8,13.5,33.1)e-6，蓝光>红光。</summary> |
| `static void TestRayleighPhaseSymmetric()` | 30 | summary>Rayleigh 相位函数对称：phase(1)≈phase(-1)，均大于 phase(0)。</summary> |
| `static void TestRayleighOpticalDepthZeroHeight()` | 42 | summary>Rayleigh 光学深度：height=0, baseDensity=1, pathLength=1 → OD=1；高海拔密度衰减。</summary> |
| `static void TestMiePhaseForwardPeak()` | 52 | summary>Mie Henyey-Greenstein 前向峰值：phase(1) >> phase(-1) for g=0.76。</summary> |
| `static void TestMieDualLobeEqualWeight()` | 61 | summary>Mie 双 lobe：等权重时 = 简单 HG 的算术平均。</summary> |
| `static void TestTransmittanceBeerLambert()` | 71 | summary>Transmittance Beer-Lambert：OD=0→T=1，OD=1→T≈e⁻¹≈0.368。</summary> |
| `static void TestSkyColorHorizonBrighter()` | 82 | summary>SkyColor 地平线增强：地平线方向亮度 > 天顶方向。</summary> |
| `static void TestTransmittanceLUTGenerate()` | 104 | summary>TransmittanceLUT 生成：尺寸正确，透射率值∈(0,1]。</summary> |

### 源文件 `YamaEngine.Tests/AudioBackendTests.cs`

该文件 124 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Linq`, `System.Text`, `YamaEngine.Audio`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AudioBackendTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/AudioBackendTests.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>音频后端验证套件（对齐 UE4.7 跨平台音频设备后端）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSoftwareBackendCapturesPcm()` | 21 | summary>SoftwareAudioBackend 捕获提交的 PCM。</summary> |
| `static void TestSoftwareBackendExportWav16()` | 42 | summary>SoftwareAudioBackend 导出 16-bit WAV。</summary> |
| `static void TestSoftwareBackendClearAndShutdown()` | 70 | summary>SoftwareAudioBackend Clear/Shutdown 重置。</summary> |
| `static void TestOpenALBackendNoThrowWhenNativeMissing()` | 87 | summary>OpenALSoftBackend 原生库缺失时优雅回退 (不抛异常)。</summary> |
| `static void TestEngineSoftwareBackendIntegration()` | 114 | summary>AdvancedAudioEngine 软件后端集成。</summary> |

### 源文件 `YamaEngine.Tests/AudioDecoderDepthTests.cs`

该文件 240 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.IO`, `YamaEngine.Audio`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AudioDecoderDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/AudioDecoderDepthTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestWavValidDecode()` | 57 |  |
| `static void TestWavTooShortThrows()` | 72 |  |
| `static void TestWavMissingRiffThrows()` | 80 |  |
| `static void TestWavChunkSizeBeyondFileThrows()` | 90 |  |
| `static void TestWavZeroChannelsThrows()` | 101 |  |
| `static void TestWavInvalidBitsThrows()` | 111 |  |
| `static void TestWavDataBlockOutOfRangeThrows()` | 121 |  |
| `static void TestWavHugeLoopCountClamped()` | 135 |  |
| `static void TestWavDecodeRangeNegativeThrows()` | 185 |  |
| `static void TestWavDecodeRangeBeyondEndEmpty()` | 194 |  |
| `static void TestWavImaAdpcmBadBlockAlignThrows()` | 204 |  |
| `static void TestWavDecodeAllNotLoadedThrows()` | 233 |  |

### 源文件 `YamaEngine.Tests/AudioEditorIntegrationTests.cs`

该文件 116 行；下列 1 个类型声明。
文件级 using（4）：`YamaEngine.Audio`, `YamaEngine.Editor`, `YamaEngine.Editor.Panels`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AudioEditorIntegrationTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/AudioEditorIntegrationTests.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>音频编辑器集成（后端选择器 UI 能力）验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAudioBridgeBackendSelectorSoftware()` | 20 | summary>EditorAudioBridge 后端选择器：Software 后端（纯 C# 离线）应初始化成功且类型正确。</summary> |
| `static void TestAudioBridgeBackendSelectorDummy()` | 34 | summary>EditorAudioBridge 后端选择器：Dummy 后端（无输出）应初始化成功。</summary> |
| `static void TestAudioBridgeAvailableBackends()` | 47 | summary>AvailableBackends 应包含全部 5 种可选后端。</summary> |
| `static void TestAudioBridgeBackendDisplayName()` | 64 | summary>GetBackendDisplayName 应为每种后端提供可读名称。</summary> |
| `static void TestAudioBridgeVolumeControls()` | 80 | summary>音量控制：MasterVolume 夹取、IsMuted、SoundClass 音量设置/读取。</summary> |
| `static void TestAudioSettingsPanelRegistered()` | 107 | summary>AudioSettingsPanel 应注册为 EditorPanel 子类且标题为"音频设置"。</summary> |

### 源文件 `YamaEngine.Tests/AudioMixerDepthTests.cs`

该文件 186 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `YamaEngine.Audio`, `YamaEngine.Audio.Middleware`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AudioMixerDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/AudioMixerDepthTests.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestBusEffectiveVolumeCascade()` | 25 | summary>父子总线级联 GetEffectiveVolume 相乘；Mute 置零。</summary> |
| `static void TestMasterBusFinalOutputVolume()` | 38 | summary>MasterBus 最终输出 = Device * System * 级联（默认 1*1*1）。</summary> |
| `static void TestSnapshotSaveLoadInstant()` | 49 | summary>SaveSnapshot 记录总线音量；LoadSnapshot 瞬间恢复。</summary> |
| `static void TestSnapshotLoadUnknownReturnsFalse()` | 62 | summary>LoadSnapshot 不存在的名字返回 false。</summary> |
| `static void TestSnapshotLinearTransition()` | 70 | summary>TransitionToSnapshot(Linear) 中间态总线音量线性插值；结束后到达目标值。</summary> |
| `static void TestDuckingStateMachine()` | 95 | summary>音频避让状态机：Idle → Attacking → Sustaining → Releasing → Idle。</summary> |
| `static void TestSpatializerDistanceAttenuation()` | 134 | summary>距离衰减：源在 MinDistance 内不衰减，超出 MaxDistance 归零。</summary> |
| `static void TestSpatializerStereoPan()` | 149 | summary>立体声 pan：源在正右方 → 右耳增益 > 左耳；正左方反之。</summary> |
| `static void TestSpatializerDoppler()` | 159 | summary>多普勒：声源朝向听者移动 → 音调升高 (>1)；远离 → 降低 (<1)。</summary> |
| `static void TestSpatializerPropagationDelay()` | 178 | summary>传播延迟 = distance / SpeedOfSound。</summary> |

### 源文件 `YamaEngine.Tests/AudioNetworkTests.cs`

该文件 75 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Linq`, `System.Numerics`, `YamaEngine.Audio`, `YamaEngine.Network`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AudioNetworkTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/AudioNetworkTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAudioDspSineRmsAndLowPass()` | 23 |  |
| `static void TestNetworkSerializationRoundTrip()` | 49 |  |

### 源文件 `YamaEngine.Tests/AudioRealDecoderTests.cs`

该文件 646 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.IO`, `YamaEngine.Audio`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AudioRealDecoderTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/AudioRealDecoderTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestFlacSineBitExact()` | 42 |  |
| `static void TestFlacChirpStereoMd5()` | 65 |  |
| `static void TestFlacRoundTrip()` | 97 |  |
| `Lcg(uint seed)` | 193 |  |
| `int Next(int lo, int hi)` | 194 |  |
| `static byte[] Encode(int[][] channels, int sampleRate, int bps, FlacStereoMode mode)` | 207 |  |
| `void WriteBits(int value, int count)` | 456 |  |
| `void AlignToByte()` | 472 |  |
| `byte[] ToBytes()` | 477 |  |
| `int ByteCount` | 485 |  |
| `void PatchByte(int index, byte value)` | 487 |  |
| `static void TestVorbisSineDecode()` | 494 |  |
| `static void TestMp3SineDecode()` | 513 |  |
| `static void TestMp3GaplessTrimContract()` | 536 | summary> |

### 源文件 `YamaEngine.Tests/BinarySerializerDepthTests.cs`

该文件 389 行；下列 3 个类型声明。
文件级 using（6）：`System`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.Core`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CsvRow`

- 类别：`public class`
- 声明位置：`YamaEngine.Tests/BinarySerializerDepthTests.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 20 |  |
| `string Name` | 21 |  |
| `float Score` | 22 |  |

#### `YamaEngine.Tests.JsonPayload`

- 类别：`public class`
- 声明位置：`YamaEngine.Tests/BinarySerializerDepthTests.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Health` | 27 |  |
| `string PlayerName` | 28 |  |
| `Vector3 Spawn` | 29 |  |

#### `YamaEngine.Tests.BinarySerializerDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/BinarySerializerDepthTests.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestPrimitivesRoundTrip()` | 42 | summary>Bool/Byte/SByte/Short/UShort/Int/UInt/Long/ULong/Float/Double/Decimal round-trip。</summary> |
| `static void TestStringRoundTrip()` | 71 | summary>字符串 round-trip，含 null。</summary> |
| `static void TestBytesRoundTrip()` | 87 | summary>WriteBytes/ReadBytes round-trip。</summary> |
| `static void TestTypedArrays()` | 105 | summary>WriteIntArray/FloatArray/StringArray round-trip。</summary> |
| `static void TestVectorTypes()` | 131 | summary>Vector3/Vector4/Quaternion round-trip（用 ReadObject tagged union）。</summary> |
| `static void TestMatrix4x4()` | 152 | summary>Matrix4x4 round-trip（按 M11..M44 行主序，验证 translation M41/M42/M43）。</summary> |
| `static void TestWriteReadObject()` | 176 | summary>WriteObject 支持基础类型 tagged union round-trip。</summary> |
| `static void TestCompressDecompress()` | 198 | summary>Compress 输出可 Decompress 回原数据；重复数据压缩后体积显著缩小。</summary> |
| `static void TestSaveLoadFile()` | 214 | summary>SaveToFile → LoadFromFile 字段保持一致（同实例 LoadFromFile 重置 _offset）。</summary> |
| `static void TestReset()` | 244 | summary>Reset 清空 Offset，可复用同一 writer。</summary> |
| `static void TestVersionedHeaderRoundTrip()` | 261 | summary>WriteHeader/ReadHeader round-trip 版本号。</summary> |
| `static void TestSaveWithHeaderRoundTrip()` | 277 | summary>SaveWithHeader → LoadWithVersionCheck round-trip（版本匹配，无 migration）。</summary> |
| `static void TestMigrationTriggered()` | 295 | summary>Migration 触发：major < targetVersion 时应用注册的 migration。</summary> |
| `static void TestJsonWrapper()` | 325 | summary>JSON 序列化使用 camelCase 命名；binary round-trip 字段保持。</summary> |
| `static void TestCsvSerializer()` | 351 | summary>CSV 输出表头 + 行数据 + 含逗号字段正确转义。</summary> |
| `static void TestSerializedTypeEnum()` | 380 | summary>SerializedType 关键枚举值存在。</summary> |

### 源文件 `YamaEngine.Tests/BlendSpace3DTests.cs`

该文件 177 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Animation.BlendSpaces`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.BlendSpace3DTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/BlendSpace3DTests.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>BlendSpace3D 三维混合空间验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestWeightAtSamplePoint()` | 22 | summary>查询点恰在某样本点 → 该样本权重 1。</summary> |
| `static void TestTetrahedralBarycentric()` | 41 | summary>正四面体质心 → 4 样本各约 0.25（重心插值）。</summary> |
| `static void TestWeightsSumToOneAndNonNegative()` | 64 | summary>各查询点权重和恒为 1 且非负（凸包内/外）。</summary> |
| `static void TestSegmentInterpolationPose()` | 99 | summary>2 样本线段插值 → 中点姿势混合为两剪辑平均。</summary> |
| `static void TestConvexHullFallback()` | 122 | summary>凸包外查询 → 最近 4 样本反距离加权（和=1）。</summary> |
| `static void TestTetrahedralizeValid()` | 145 | summary>Delaunay 四面体化：非空且顶点均为真实样本。</summary> |

### 源文件 `YamaEngine.Tests/BlendTree2DModeTests.cs`

该文件 165 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Animation`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.BlendTree2DModeTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/BlendTree2DModeTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>BlendTree 2D 混合模式（Unity 5 Mecanim 语义）验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSimpleDirectionalZeroVectorNoMotion()` | 26 |  |
| `static void TestSimpleDirectionalMagnitudeScale()` | 47 |  |
| `static void TestSimpleDirectionalFullMagnitude()` | 64 |  |
| `static void TestFreeformDirectionalRadiusIndependent()` | 80 |  |
| `static void TestDirectionalModesDifferAtSmallRadius()` | 97 |  |
| `static void TestFreeformDirectional45Degrees()` | 120 |  |
| `static void TestFreeformCartesianBarycentric()` | 136 |  |
| `static void TestSimpleDirectionalSampleNoTranslation()` | 151 |  |

### 源文件 `YamaEngine.Tests/BlueprintEditorIntegrationTests.cs`

该文件 148 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Editor`, `YamaEngine.Editor.Panels`, `YamaEngine.VisualScript`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.BlueprintEditorIntegrationTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/BlueprintEditorIntegrationTests.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>可视化蓝图编辑器交互 UX 验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestBlueprintAssetJsonRoundtrip()` | 45 | summary>BlueprintAsset JSON 往返：变量 + 事件图 + 元数据完整保留。</summary> |
| `static void TestBlueprintClassVariablesAndInstance()` | 72 | summary>BlueprintClass 变量 + Instantiate：变量定义与运行时读写。</summary> |
| `static void TestBlueprintInstanceBeginPlayExecutes()` | 90 | summary>BlueprintInstance.BeginPlay 事件驱动：BeginPlay→PrintString 捕获运行时日志。</summary> |
| `static void TestBlueprintEditorPanelAddNode()` | 110 | summary>BlueprintEditorPanel：NewBlueprint + AddNode 添加节点到画布。</summary> |
| `static void TestBlueprintEditorPanelUndoRedo()` | 123 | summary>BlueprintEditorPanel：AddNode → Undo → Redo（撤销/重做）。</summary> |
| `static void TestBlueprintEditorPanelRegistered()` | 139 | summary>BlueprintEditorPanel：注册为 EditorPanel 子类且标题正确。</summary> |

### 源文件 `YamaEngine.Tests/BrickCatalogWiringTests.cs`

该文件 193 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `YamaEngine.Bricks`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.BrickCatalogWiringTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/BrickCatalogWiringTests.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestWiringCatalogShape()` | 12 |  |
| `static void TestWiringEveryComponentExecutable()` | 25 |  |
| `static void TestWiringRegisteredBudgetAndDiagnostics()` | 51 |  |
| `static void TestWiringAttach_Transform()` | 63 |  |
| `static void TestWiringAttach_Rendering()` | 73 |  |
| `static void TestWiringAttach_Physics()` | 83 |  |
| `static void TestWiringAttach_Audio()` | 93 |  |
| `static void TestWiringAttach_AI()` | 103 |  |
| `static void TestWiringAttach_UI()` | 113 |  |
| `static void TestWiringAttach_Gameplay()` | 123 |  |
| `static void TestWiringAttach_Network()` | 133 |  |
| `static void TestWiringAttach_Animation()` | 143 |  |
| `static void TestWiringAttach_Vfx()` | 153 |  |
| `static void TestWiringAttach_World()` | 163 |  |
| `static void TestWiringAttach_Diagnostics()` | 173 |  |
| `static void TestWiringAttachBatchAndUnknown()` | 183 |  |

### 源文件 `YamaEngine.Tests/BrickKitTests.cs`

该文件 1184 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `YamaEngine.Bricks`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.BrickKitTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/BrickKitTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：89
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestBrickSceneCreateFindDestroy()` | 16 |  |
| `static void TestBrickScenePoolReuse()` | 28 |  |
| `static void TestBrickWriterReaderRoundtrip()` | 38 |  |
| `static void TestBrickChangeSetDrain()` | 51 |  |
| `static void TestBrickPoolRentReturn()` | 64 |  |
| `static void TestBrickBatchSchedulerBudgetSlice()` | 76 |  |
| `static void TestBrickBudgetLedger()` | 90 |  |
| `static void TestBrickCostVisitorNoClosure()` | 101 |  |
| `static void TestBrickPrefabCloneIndependence()` | 111 |  |
| `static void TestBrickSceneQueryCache()` | 122 |  |
| `static void TestBrickTickBudgeted()` | 135 |  |
| `static void TestBrickDiagnosticsDescribe()` | 144 |  |
| `static void TestBrickHotPathCounter()` | 154 |  |
| `static void TestBrickCursorZeroAllocWalk()` | 164 |  |
| `static void TestBrickEntitySerializeContainsKind()` | 174 |  |
| `static void TestBrickEntityTotalCost()` | 184 |  |
| `static void TestBrickFillScratch()` | 192 |  |
| `static void TestBrick_Transform_0Contract()` | 200 |  |
| `static void TestBrick_Transform_0CloneSerialize()` | 212 |  |
| `static void TestBrick_Transform_0StrategyAndReset()` | 226 |  |
| `static void TestBrick_Transform_137Contract()` | 241 |  |
| `static void TestBrick_Transform_137CloneSerialize()` | 253 |  |
| `static void TestBrick_Transform_137StrategyAndReset()` | 267 |  |
| `static void TestBrick_Rendering_0Contract()` | 282 |  |
| `static void TestBrick_Rendering_0CloneSerialize()` | 294 |  |
| `static void TestBrick_Rendering_0StrategyAndReset()` | 308 |  |
| `static void TestBrick_Rendering_137Contract()` | 323 |  |
| `static void TestBrick_Rendering_137CloneSerialize()` | 335 |  |
| `static void TestBrick_Rendering_137StrategyAndReset()` | 349 |  |
| `static void TestBrick_Physics_0Contract()` | 364 |  |
| `static void TestBrick_Physics_0CloneSerialize()` | 376 |  |
| `static void TestBrick_Physics_0StrategyAndReset()` | 390 |  |
| `static void TestBrick_Physics_137Contract()` | 405 |  |
| `static void TestBrick_Physics_137CloneSerialize()` | 417 |  |
| `static void TestBrick_Physics_137StrategyAndReset()` | 431 |  |
| `static void TestBrick_Audio_0Contract()` | 446 |  |
| `static void TestBrick_Audio_0CloneSerialize()` | 458 |  |
| `static void TestBrick_Audio_0StrategyAndReset()` | 472 |  |
| `static void TestBrick_Audio_137Contract()` | 487 |  |
| `static void TestBrick_Audio_137CloneSerialize()` | 499 |  |
| `static void TestBrick_Audio_137StrategyAndReset()` | 513 |  |
| `static void TestBrick_AI_0Contract()` | 528 |  |
| `static void TestBrick_AI_0CloneSerialize()` | 540 |  |
| `static void TestBrick_AI_0StrategyAndReset()` | 554 |  |
| `static void TestBrick_AI_137Contract()` | 569 |  |
| `static void TestBrick_AI_137CloneSerialize()` | 581 |  |
| `static void TestBrick_AI_137StrategyAndReset()` | 595 |  |
| `static void TestBrick_UI_0Contract()` | 610 |  |
| `static void TestBrick_UI_0CloneSerialize()` | 622 |  |
| `static void TestBrick_UI_0StrategyAndReset()` | 636 |  |
| `static void TestBrick_UI_137Contract()` | 651 |  |
| `static void TestBrick_UI_137CloneSerialize()` | 663 |  |
| `static void TestBrick_UI_137StrategyAndReset()` | 677 |  |
| `static void TestBrick_Gameplay_0Contract()` | 692 |  |
| `static void TestBrick_Gameplay_0CloneSerialize()` | 704 |  |
| `static void TestBrick_Gameplay_0StrategyAndReset()` | 718 |  |
| `static void TestBrick_Gameplay_137Contract()` | 733 |  |
| `static void TestBrick_Gameplay_137CloneSerialize()` | 745 |  |
| `static void TestBrick_Gameplay_137StrategyAndReset()` | 759 |  |
| `static void TestBrick_Network_0Contract()` | 774 |  |
| `static void TestBrick_Network_0CloneSerialize()` | 786 |  |
| `static void TestBrick_Network_0StrategyAndReset()` | 800 |  |
| `static void TestBrick_Network_137Contract()` | 815 |  |
| `static void TestBrick_Network_137CloneSerialize()` | 827 |  |
| `static void TestBrick_Network_137StrategyAndReset()` | 841 |  |
| `static void TestBrick_Animation_0Contract()` | 856 |  |
| `static void TestBrick_Animation_0CloneSerialize()` | 868 |  |
| `static void TestBrick_Animation_0StrategyAndReset()` | 882 |  |
| `static void TestBrick_Animation_137Contract()` | 897 |  |
| `static void TestBrick_Animation_137CloneSerialize()` | 909 |  |
| `static void TestBrick_Animation_137StrategyAndReset()` | 923 |  |
| `static void TestBrick_Vfx_0Contract()` | 938 |  |
| `static void TestBrick_Vfx_0CloneSerialize()` | 950 |  |
| `static void TestBrick_Vfx_0StrategyAndReset()` | 964 |  |
| `static void TestBrick_Vfx_137Contract()` | 979 |  |
| `static void TestBrick_Vfx_137CloneSerialize()` | 991 |  |
| `static void TestBrick_Vfx_137StrategyAndReset()` | 1005 |  |
| `static void TestBrick_World_0Contract()` | 1020 |  |
| `static void TestBrick_World_0CloneSerialize()` | 1032 |  |
| `static void TestBrick_World_0StrategyAndReset()` | 1046 |  |
| `static void TestBrick_World_137Contract()` | 1061 |  |
| `static void TestBrick_World_137CloneSerialize()` | 1073 |  |
| `static void TestBrick_World_137StrategyAndReset()` | 1087 |  |
| `static void TestBrick_Diagnostics_0Contract()` | 1102 |  |
| `static void TestBrick_Diagnostics_0CloneSerialize()` | 1114 |  |
| `static void TestBrick_Diagnostics_0StrategyAndReset()` | 1128 |  |
| `static void TestBrick_Diagnostics_137Contract()` | 1143 |  |
| `static void TestBrick_Diagnostics_137CloneSerialize()` | 1155 |  |
| `static void TestBrick_Diagnostics_137StrategyAndReset()` | 1169 |  |

### 源文件 `YamaEngine.Tests/BroadphaseRealTests.cs`

该文件 150 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `YamaEngine.Physics`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.BroadphaseRealTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/BroadphaseRealTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestDynamicAABBTreeInsertQueryRemove()` | 28 |  |
| `static void TestDynamicAABBTreeOverlapPairs()` | 53 |  |
| `static void TestSpatialHashGridQueryAndPairs()` | 75 |  |
| `static void TestSpatialHashGridSeparatesDisjointCells()` | 106 |  |
| `static void TestSweepAndPruneDetectsOverlapAndPredictive()` | 117 |  |

### 源文件 `YamaEngine.Tests/BroadphaseTests.cs`

该文件 176 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Physics`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.BroadphaseTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/BroadphaseTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAABBGeometry()` | 41 |  |
| `static void TestAABBSlabRaycast()` | 60 |  |
| `static void TestQueryAABBConsistencyAcrossAlgorithms()` | 80 |  |
| `static void TestFindPairsLayerMaskAndStaticFilter()` | 106 |  |
| `static void TestRaycastAllCandidatesOnPath()` | 135 |  |
| `static void TestDynamicTreeRemoveReflectsInQuery()` | 154 |  |

### 源文件 `YamaEngine.Tests/BuildPipelineDepthTests.cs`

该文件 81 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.IO`, `YamaEngine.Build`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.BuildPipelineDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/BuildPipelineDepthTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestCookTextureValid()` | 20 |  |
| `static void TestCookTextureZeroSizeThrows()` | 29 |  |
| `static void TestCookTextureHugeSizeThrows()` | 37 |  |
| `static void TestCookTextureNegativeSizeThrows()` | 46 |  |
| `static void TestCookTextureInvalidChannelsThrows()` | 54 |  |
| `static void TestCookTextureSourceTooSmallThrows()` | 64 |  |
| `static void TestCookTextureNullSourceThrows()` | 74 |  |

### 源文件 `YamaEngine.Tests/BuildTests.cs`

该文件 118 行；下列 1 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text.Json`, `YamaEngine.Assets`, `YamaEngine.Build`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.BuildTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/BuildTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestBuildPipelineExportsPlayableDemoLayout(string tempRoot)` | 15 |  |
| `static void TestBuildPipelineWritesBuildReport(string tempRoot)` | 46 |  |

### 源文件 `YamaEngine.Tests/CPUParticles2DTests.cs`

该文件 326 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CPUParticles2DTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CPUParticles2DTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestContinuousEmission()` | 53 |  |
| `static void TestContinuousEmissionOneSecond()` | 63 |  |
| `static void TestInitialVelocity()` | 90 |  |
| `static void TestPositionAdvanceNoGravity()` | 101 |  |
| `static void TestGravityIntegration()` | 110 |  |
| `static void TestLifetimeRecycle()` | 129 |  |
| `static void TestEmittingFalseStopsNew()` | 141 |  |
| `static void TestOneShotBurst()` | 168 |  |
| `static void TestOneShotAllDie()` | 185 |  |
| `static void TestOneShotHalfExplosiveness()` | 201 |  |
| `static void TestColorRampGradient()` | 213 |  |
| `static void TestColorFixed()` | 249 |  |
| `static void TestRestart()` | 277 |  |
| `static void TestColorRampSingleStop()` | 293 |  |
| `static void TestColorRampEmpty()` | 303 |  |
| `static void TestContinuousOverlap()` | 313 |  |

### 源文件 `YamaEngine.Tests/Camera2DDragMarginTests.cs`

该文件 167 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.Camera2DDragMarginTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/Camera2DDragMarginTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestDefaults()` | 20 |  |
| `static void TestTargetInsideMarginNoMove()` | 29 |  |
| `static void TestTargetOutsideMarginClamped()` | 41 |  |
| `static void TestDisabledFollowsTargetDirectly()` | 53 |  |
| `static void TestVerticalClamp()` | 64 |  |
| `static void TestNegativeDirectionClamp()` | 76 |  |
| `static void TestDragMarginWithSmoothing()` | 88 |  |
| `static void TestDragMarginFollowWhenOutside()` | 102 |  |
| `static void TestZeroMarginImmediateFollow()` | 117 |  |
| `static void TestComputeDoesNotMutate()` | 129 |  |
| `static void TestSymmetricNoMove()` | 140 |  |
| `static void TestToggleEnabled()` | 155 |  |

### 源文件 `YamaEngine.Tests/Camera2DSmoothingDepthTests.cs`

该文件 175 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.Camera2DSmoothingDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/Camera2DSmoothingDepthTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestDefaults()` | 28 |  |
| `static void TestDisabledNoMove()` | 38 |  |
| `static void TestEnabledMoves()` | 48 |  |
| `static void TestHighSpeedFastApproach()` | 64 |  |
| `static void TestFrameRateIndependence()` | 81 |  |
| `static void TestConvergesToTarget()` | 102 |  |
| `static void TestZeroSpeedNoMove()` | 113 |  |
| `static void TestYAxisFollow()` | 123 |  |
| `static void TestTargetChange()` | 134 |  |
| `static void TestTargetRoundTrip()` | 149 |  |
| `static void TestExponentialDecay()` | 158 |  |

### 源文件 `YamaEngine.Tests/Camera2DViewportDepthTests.cs`

该文件 162 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.Camera2DViewportDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/Camera2DViewportDepthTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestIdentityCenter()` | 23 |  |
| `static void TestTranslateProjection()` | 33 |  |
| `static void TestZoomIn()` | 42 |  |
| `static void TestRoundTripNoRotation()` | 51 |  |
| `static void TestRoundTripWithRotation()` | 62 |  |
| `static void TestRotation90MapsRightToUp()` | 78 |  |
| `static void TestRotationForwardToScreenRight()` | 90 |  |
| `static void TestVisibleBoundsNoLimit()` | 102 |  |
| `static void TestVisibleBoundsZoom()` | 114 |  |
| `static void TestLimitClampsCamera()` | 123 |  |
| `static void TestHalfDimensionsUnaffectedByRotation()` | 140 |  |
| `static void TestProjectionLinearity()` | 149 |  |

### 源文件 `YamaEngine.Tests/CameraMotionDetectorTests.cs`

该文件 134 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `System.Reflection`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CameraMotionDetectorTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CameraMotionDetectorTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestCameraMotionFirstFrameResetsAndStoresHistory()` | 24 |  |
| `static void TestCameraMotionStaticFrameDoesNotReset()` | 32 |  |
| `static void TestCameraMotionTranslationResets()` | 40 |  |
| `static void TestCameraMotionViewChangeResets()` | 48 |  |
| `static void TestCameraMotionProjectionChangeResets()` | 56 |  |
| `static void TestCameraMotionSubEpsilonNoiseIgnored()` | 64 |  |
| `static void TestCameraMotionHistoryAdvancesEveryFrame()` | 74 |  |
| `static void TestCameraMotionResetClearsHistory()` | 89 |  |
| `static void TestCameraMotionRejectsInvalidEpsilon()` | 99 |  |
| `static void TestCameraMotionDetectorHasNoRhiDependency()` | 108 |  |
| `static void TestPathTracerUsesCameraMotionDetector()` | 123 |  |

### 源文件 `YamaEngine.Tests/CameraSyncTests.cs`

该文件 255 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.IO`, `System.Text.Json`, `YamaEngine.Editor.CodeOss`

#### `YamaEngine.Tests.CameraSyncTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CameraSyncTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第二十八轮回归（10 项）：E7 编辑器↔运行时相机 transform 双向同步。 / 覆盖逐位 pose / JSON 往返、echo suppression、显式冲突、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR28PoseJsonRoundtripIsBitExact()` | 41 |  |
| `static void TestR28PoseFromJsonRejectsMissingFields()` | 57 |  |
| `static void TestR28LinkPushLocalAssignsRevisionAndOutbound()` | 69 |  |
| `static void TestR28RemoteApplyNeverEchoesBack()` | 85 |  |
| `static void TestR28SameRevisionDivergenceIsExplicitConflict()` | 107 |  |
| `static void TestR28LinkStateSnapshotRestoresBitExact()` | 127 |  |
| `static void TestR28EndpointFrameLoopRoundtrip()` | 150 |  |
| `static void TestR28EndpointSendPoseHelperAndFailClosed()` | 189 |  |
| `static void TestR28AdapterCaptureApplyRoundtripOnRealController()` | 220 |  |
| `static void TestR28AdapterOfflineFallbackDoesNotLie()` | 240 |  |

### 源文件 `YamaEngine.Tests/CanvasItemClipTests.cs`

该文件 285 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CanvasItemClipTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CanvasItemClipTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestDefaultClipModeDisabled()` | 43 |  |
| `static void TestSetClipMode()` | 51 |  |
| `static void TestClipRectLocal()` | 61 |  |
| `static void TestGlobalClipRectNoTransform()` | 75 |  |
| `static void TestGlobalClipRectWithTranslation()` | 87 |  |
| `static void TestGlobalClipRectWithScale()` | 102 |  |
| `static void TestClipRectFallbackToVisibilityRect()` | 113 |  |
| `static void TestClipRectDefaultFallback()` | 124 |  |
| `static void TestNotClippedWhenInside()` | 133 |  |
| `static void TestClippedWhenOutside()` | 147 |  |
| `static void TestMultipleAncestorClipping()` | 161 |  |
| `static void TestOneAncestorClipsEnough()` | 180 |  |
| `static void TestEffectiveRectNoClip()` | 197 |  |
| `static void TestEffectiveRectPartialIntersect()` | 207 |  |
| `static void TestEffectiveRectNoIntersect()` | 223 |  |
| `static void TestRectsIntersectHelper()` | 238 |  |
| `static void TestClearClipData()` | 248 |  |
| `static void TestClipModeAndDrawStillClips()` | 261 |  |
| `static void TestVisibilityRectLocalAccess()` | 273 |  |

### 源文件 `YamaEngine.Tests/CanvasItemDrawTests.cs`

该文件 184 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CanvasItemDrawTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CanvasItemDrawTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestDrawRectRecordsCommand()` | 18 |  |
| `static void TestDrawLineRecordsCommand()` | 37 |  |
| `static void TestDrawCircleRecordsCommand()` | 53 |  |
| `static void TestDrawPolygonRecordsVertices()` | 68 |  |
| `static void TestDrawPolylineRecordsCommand()` | 84 |  |
| `static void TestClearDrawCommandsEmptiesBuffer()` | 99 |  |
| `static void TestWorldDrawCommandsApplyTranslation()` | 111 |  |
| `static void TestWorldDrawCommandsApplyRotation()` | 126 |  |
| `static void TestWorldDrawCommandsApplyScale()` | 138 |  |
| `static void TestWorldDrawCommandsInheritParentTransform()` | 151 |  |

### 源文件 `YamaEngine.Tests/CanvasLayerTests.cs`

该文件 208 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CanvasLayerTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CanvasLayerTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestCanvasLayerSortsByLayerAscending()` | 15 |  |
| `static void TestCanvasLayerHiddenLayerSkippedInRenderOrder()` | 35 |  |
| `static void TestCanvasLayerGetVisibleLayers()` | 51 |  |
| `static void TestCanvasLayerOffsetTranslation()` | 70 |  |
| `static void TestCanvasLayerScaleTransform()` | 81 |  |
| `static void TestCanvasLayerRotation90()` | 93 |  |
| `static void TestCanvasLayerFollowViewport()` | 107 |  |
| `static void TestCanvasLayerFollowViewportZoom()` | 136 |  |
| `static void TestCanvasLayerAddRemoveChild()` | 156 |  |
| `static void TestCanvasLayerStackLookup()` | 173 |  |
| `static void TestCanvasLayerStackRemove()` | 190 |  |

### 源文件 `YamaEngine.Tests/CapabilityFeatureLedgerTests.cs`

该文件 65 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `YamaEngine.Diagnostics`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CapabilityFeatureLedgerTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CapabilityFeatureLedgerTests.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestFeatureLedgerShape()` | 11 |  |
| `static void TestFeatureLedgerUniqueAndLegal()` | 23 |  |
| `static void TestFeatureLedgerGroupCoverage()` | 38 |  |
| `static void TestFeatureLedgerGapsAreHonest()` | 56 |  |

### 源文件 `YamaEngine.Tests/CapabilityParityMatrixTests.cs`

该文件 84 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `YamaEngine.Diagnostics`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CapabilityParityMatrixTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CapabilityParityMatrixTests.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestParityShape()` | 11 |  |
| `static void TestParityGroupsUniqueAndLegal()` | 22 |  |
| `static void TestParityExecutionEvidence()` | 40 |  |
| `static void TestParityGapsAreHonest()` | 67 |  |

### 源文件 `YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs`

该文件 263 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Cel2D`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CelAnimStateMachine2DDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CelAnimStateMachine2DDepthTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestStateDefaults()` | 27 |  |
| `static void TestTransitionDefaults()` | 41 |  |
| `static void TestEnterSetsCurrentState()` | 52 |  |
| `static void TestEnterUnknownStateReturnsFalse()` | 71 |  |
| `static void TestUpdateAdvancesClip()` | 80 |  |
| `static void TestConditionTransition()` | 100 |  |
| `static void TestFireTrigger()` | 123 |  |
| `static void TestFireRequiresFromState()` | 150 |  |
| `static void TestEnterAppliesSpeed()` | 171 |  |
| `static void TestBindSpriteSyncsSourceRect()` | 183 |  |
| `static void TestIsFinishedAfterNoLoopClip()` | 203 |  |
| `static void TestReEnterResetsFrame()` | 218 |  |
| `static void TestCurrentStateIndexTracksOrder()` | 231 |  |
| `static void TestTransitionRestartsClip()` | 245 |  |

### 源文件 `YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs`

该文件 824 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CelBehaviorTreeV2DepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CelBehaviorTreeV2DepthTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：68
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 行为树 V2（Blackboard + 装饰器 + 组合节点 + Builder）深度测试。 / 对齐 UE5 BehaviorTree / Behavior Designer。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestBBDefaults()` | 33 |  |
| `static void TestBBTypeSafeAccessors()` | 42 |  |
| `static void TestBBDynamicFallback()` | 55 |  |
| `static void TestBBClear()` | 68 |  |
| `static void TestBBSerializeRoundtrip()` | 78 |  |
| `static void TestNodeDefaults()` | 96 |  |
| `static void TestNodeAddChild()` | 106 |  |
| `static void TestNodeReset()` | 116 |  |
| `static void TestNodeAbort()` | 129 |  |
| `TestAbortDecorator(BTNodeV2 child, Action onAbort) : base(child)` | 147 |  |
| `override BTNodeStatus Execute(BTContext context)` | 148 |  |
| `override void OnAbort(BTContext context)` | 154 |  |
| `static void TestSequenceAllSuccess()` | 159 |  |
| `static void TestSequenceFailure()` | 169 |  |
| `static void TestSequenceRunningCarriesOver()` | 180 |  |
| `static void TestSequenceStaysRunningUntilAllDone()` | 190 |  |
| `static void TestSelectorFirstSuccess()` | 206 |  |
| `static void TestSelectorAllFailure()` | 219 |  |
| `static void TestSelectorFallsThroughFailure()` | 231 |  |
| `static void TestParallelSuccessAll()` | 245 |  |
| `static void TestParallelSuccessAllOneFails()` | 254 |  |
| `static void TestParallelSuccessAny()` | 263 |  |
| `static void TestParallelRunningChild()` | 272 |  |
| `static void TestRandomSelectorEventuallySucceeds()` | 283 |  |
| `static void TestWeightedRandomSelectsOnlyChild()` | 300 |  |
| `static void TestWeightedRandomNoChildren()` | 310 |  |
| `static void TestInverter()` | 319 |  |
| `static void TestInverterPassthroughRunning()` | 329 |  |
| `static void TestRepeaterCount()` | 338 |  |
| `static void TestRepeaterInfinite()` | 348 |  |
| `static void TestRepeaterFailureStops()` | 359 |  |
| `static void TestRepeaterRepeatOnFailure()` | 368 |  |
| `static void TestTimeoutElapses()` | 380 |  |
| `static void TestTimeoutResetsOnSuccess()` | 389 |  |
| `static void TestCoolDownBlocksAfterSuccess()` | 402 |  |
| `static void TestBBCheckEqualBool()` | 418 |  |
| `static void TestBBCheckEqualInt()` | 431 |  |
| `static void TestBBCheckGreaterLess()` | 442 |  |
| `static void TestBBCheckIsSetIsNotSet()` | 454 |  |
| `static void TestBBCheckNotEqualInt()` | 465 |  |
| `static void TestUntilSuccessRetries()` | 478 |  |
| `static void TestUntilSuccessMaxAttempts()` | 492 |  |
| `static void TestConditionPassesAndFails()` | 505 |  |
| `static void TestNoOp()` | 517 |  |
| `static void TestWait()` | 523 |  |
| `static void TestWaitForConditionTimeout()` | 532 |  |
| `static void TestWaitForConditionMet()` | 540 |  |
| `static void TestTaskLambda()` | 550 |  |
| `static void TestTaskExceptionBecomesError()` | 557 |  |
| `static void TestMoveToReachesTarget()` | 568 |  |
| `static void TestMoveToRunningWhenFar()` | 580 |  |
| `static void TestMoveToOnAbortCallback()` | 588 |  |
| `static void TestPlayAnimationNoWait()` | 600 |  |
| `static void TestPlayAnimationWaitComplete()` | 610 |  |
| `static void TestTreeDefaults()` | 626 |  |
| `static void TestTreeTickNoContext()` | 636 |  |
| `static void TestTreeTickInactive()` | 643 |  |
| `static void TestTreeTickIntervalThrottles()` | 652 |  |
| `static void TestTreeAbort()` | 666 |  |
| `static void TestTreeResetClearsBlackboard()` | 678 |  |
| `static void TestBuilderSimpleSequence()` | 690 |  |
| `static void TestBuilderSelector()` | 708 |  |
| `static void TestBuilderNested()` | 721 |  |
| `static void TestBuilderDecorators()` | 746 |  |
| `static void TestBuilderBlackboardCheckNode()` | 767 |  |
| `static void TestBuilderUnclosedThrows()` | 785 |  |
| `static void TestBuilderEmptyThrows()` | 796 |  |
| `static void TestBuilderWaitAndMoveTo()` | 804 |  |

### 源文件 `YamaEngine.Tests/CelCameraProjectionDepthTests.cs`

该文件 143 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Cel2D`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CelCameraProjectionDepthTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/CelCameraProjectionDepthTests.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestCameraDefaults()` | 12 | summary>构造默认值：Zoom=1，ClearColor alpha=1。</summary> |
| `static void TestZoomClampedToOne()` | 21 | summary>Zoom<=0 钳制为 1（防除零）。</summary> |
| `static void TestPositionAlias()` | 30 | summary>Position 别名读写 Center。</summary> |
| `static void TestWorldToScreenCenter()` | 40 | summary>WorldToScreen：相机中心点 → 视口中心。</summary> |
| `static void TestWorldToScreenRight()` | 48 | summary>WorldToScreen：+X 世界点 → 屏幕右侧（Y 向下体系）。</summary> |
| `static void TestScreenToWorldCenter()` | 57 | summary>ScreenToWorld：视口中心 → 相机中心世界点。</summary> |
| `static void TestRoundTripIdentity()` | 65 | summary>WorldToScreen/ScreenToWorld 往返恒等（Zoom=1）。</summary> |
| `static void TestRoundTripZoomed()` | 75 | summary>往返恒等（Zoom=2）。</summary> |
| `static void TestZoomScalesScreenOffset()` | 85 | summary>Zoom 放大：屏幕偏移 = 世界偏移 × Zoom。</summary> |
| `static void TestBuildProjectionValid()` | 93 | summary>BuildProjection 返回有效矩阵（对角非全零，行列式非零）。</summary> |
| `static void TestProjectionCenterToOrigin()` | 103 | summary>BuildProjection：相机中心点投影到裁剪空间原点（NDC 中心）。</summary> |
| `static void TestProjectionRightEdge()` | 115 | summary>BuildProjection：世界 +X 边界投影到 NDC X=+1（Y 向下体系右为正）。</summary> |
| `static void TestProjectionTopFlipped()` | 125 | summary>BuildProjection：世界顶部（Y 小）投影到 NDC Y=+1（Y 向下翻转）。</summary> |
| `static void TestProjectionZoomNarrows()` | 135 | summary>Zoom 反映到投影：Zoom=2 时世界范围减半（视野更小）。</summary> |

### 源文件 `YamaEngine.Tests/CelGOAPDepthTests.cs`

该文件 647 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CelGOAPDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CelGOAPDepthTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：47
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / GOAP 规划器（A* 状态空间搜索 + 执行器 + 记忆 + Domain Builder）深度测试。 / 对齐 F.E.A.R. GOAP / Orkin GDC 2005 / UE5 Gameplay Ability System。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestWSDefaults()` | 23 |  |
| `static void TestWSAccessors()` | 33 |  |
| `static void TestWSHasKey()` | 43 |  |
| `static void TestWSClone()` | 54 |  |
| `static void TestWSDistanceTo()` | 66 |  |
| `static void TestWSSatisfies()` | 76 |  |
| `static void TestWSApplyEffects()` | 88 |  |
| `static void TestWSFingerprint()` | 101 |  |
| `static void TestActionDefaults()` | 115 |  |
| `static void TestActionPreconditionsMet()` | 125 |  |
| `static void TestActionCanExecuteWithValidator()` | 135 |  |
| `static void TestActionGetCostWithMultiplier()` | 146 |  |
| `static void TestActionExecute()` | 156 |  |
| `static void TestActionNoExecutorDefaultsTrue()` | 166 |  |
| `static void TestGoalDefaults()` | 175 |  |
| `static void TestGoalDynamicPriority()` | 183 |  |
| `static void TestGoalInvalidWhenAlreadyAchieved()` | 192 |  |
| `static void TestGoalCoolDown()` | 204 |  |
| `static void TestGoalIsValidFunc()` | 217 |  |
| `static void TestContextMemory()` | 230 |  |
| `static void TestPlannerDefaults()` | 243 |  |
| `static void TestPlannerRegisterRemoveActions()` | 252 |  |
| `static void TestPlannerSimplePlan()` | 261 |  |
| `static void TestPlannerMultiStepPlan()` | 285 |  |
| `static void TestPlannerNoPlanWhenImpossible()` | 311 |  |
| `static void TestPlannerPrefersLowCost()` | 321 |  |
| `static void TestPlannerPickGoalHighestPriority()` | 342 |  |
| `static void TestPlannerPickGoalSkipsInvalid()` | 356 |  |
| `static void TestPlannerStats()` | 371 |  |
| `static void TestExecutorDefaults()` | 387 |  |
| `static void TestExecutorPlansAndExecutes()` | 400 |  |
| `static void TestExecutorFailsWhenNoPlan()` | 427 |  |
| `static void TestExecutorPlanProgress()` | 440 |  |
| `static void TestExecutorForceReplan()` | 458 |  |
| `static void TestExecutorAbort()` | 476 |  |
| `static void TestExecutorOnActionEvents()` | 493 |  |
| `static void TestMemoryCachePlan()` | 515 |  |
| `static void TestMemoryRecordSeen()` | 528 |  |
| `static void TestBuilderActionAndGoal()` | 540 |  |
| `static void TestBuilderDynamicGoal()` | 558 |  |
| `static void TestPresetMoveTo()` | 569 |  |
| `static void TestPresetAttack()` | 577 |  |
| `static void TestPresetReload()` | 585 |  |
| `static void TestPresetPickup()` | 592 |  |
| `static void TestPresetFlee()` | 599 |  |
| `static void TestPresetOpenDoor()` | 606 |  |
| `static void TestIntegrationFullCycle()` | 616 |  |

### 源文件 `YamaEngine.Tests/CelGame2DDepthTests.cs`

该文件 174 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Cel2D`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CelGame2DDepthTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/CelGame2DDepthTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSceneDefaults()` | 13 | summary>场景默认值：名称/背景色/Time=0/未暂停。</summary> |
| `static void TestSceneUpdateAdvancesTime()` | 23 | summary>Update 推进 Time；零 dt 或暂停不推进。</summary> |
| `static void TestAddSpriteLayerRouting()` | 37 | summary>AddSprite 未指定层进顶层 Sprites；指定层进 Layers 并可见扁平化。</summary> |
| `static void TestAddAnimatedSpriteCreatesPlayer()` | 51 | summary>AddAnimatedSprite 创建播放器并加入 Animators。</summary> |
| `static void TestBuildFrameCollectsSprites()` | 64 | summary>BuildFrame 收集顶层+分层精灵，批次非空。</summary> |
| `static void TestBuildFrameSyncsCamera()` | 77 | summary>BuildFrame 相机投影/视口同步到帧。</summary> |
| `static void TestBuildFrameCameraFollowSync()` | 87 | summary>BuildFrame 相机跟随已推进位置（Update 后同步）。</summary> |
| `static void TestUpdateWritesCameraFollowBack()` | 102 | summary>相机跟随 Update 后 Camera.Position 被 WriteBack。</summary> |
| `static void TestGameDefaults()` | 121 | summary>CelGame2D 默认持有一个场景。</summary> |
| `static void TestGameClampsDeltaTime()` | 128 | summary>MaxDeltaTime 钳制大 dt（防止跳帧）。</summary> |
| `static void TestGameSmallDtNotClamped()` | 137 | summary>小 dt 不被钳制（正常推进）。</summary> |
| `static void TestGameSetSceneEvent()` | 145 | summary>SetScene 切换场景并触发 OnSceneChanged 事件。</summary> |
| `static void TestGameUpdateDrivesCurrentScene()` | 157 | summary>Update 作用于当前场景（推进其 Time）。</summary> |
| `static void TestCreateDefaultScene()` | 167 | summary>CreateDefaultScene 辅助：设置视口与相机跟随。</summary> |

### 源文件 `YamaEngine.Tests/CelParticleSystem2DDepthTests.cs`

该文件 352 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Linq`, `System.Numerics`, `YamaEngine.Cel2D`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CelParticleSystem2DDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CelParticleSystem2DDepthTests.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestParticleDefaults()` | 34 |  |
| `static void TestEmitterDefaults()` | 50 |  |
| `static void TestEmitBurst()` | 63 |  |
| `static void TestEmitRate()` | 74 |  |
| `static void TestUpdateRemovesExpired()` | 88 |  |
| `static void TestSizeInterpolation()` | 106 |  |
| `static void TestColorInterpolation()` | 125 |  |
| `static void TestGravityAffectsVelocity()` | 145 |  |
| `static void TestDragDecelerates()` | 164 |  |
| `static void TestRotationSpeed()` | 183 |  |
| `static void TestMaxParticlesCap()` | 200 |  |
| `static void TestClear()` | 208 |  |
| `static void TestToSpriteDataEmptyPath()` | 218 |  |
| `static void TestToSpriteDataGenerates()` | 227 |  |
| `static void TestQuantizeBands()` | 244 |  |
| `static void TestNonLoopEmitterTimeout()` | 258 |  |
| `static void TestDirectionSpread()` | 277 |  |
| `static void TestShapeCircle()` | 295 |  |
| `static void TestShapeBox()` | 314 |  |
| `static void TestNonLoopAccumTimeout()` | 334 |  |

### 源文件 `YamaEngine.Tests/CelPhysics2DDepthTests.cs`

该文件 270 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Cel2D`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CelPhysics2DDepthTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/CelPhysics2DDepthTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestCircleMass()` | 16 | summary>圆形质量 = π·r²·ρ。</summary> |
| `static void TestBoxMass()` | 25 | summary>盒质量 = (2hw)·(2hh)·ρ。</summary> |
| `static void TestPolygonMass()` | 34 | summary>多边形质量（鞋带公式）：单位正方形面积=4。</summary> |
| `static void TestBoxInertiaPositive()` | 44 | summary>盒转动惯量 = m·(hw²+hh²)/3（此处按实现 (2hw)²·(2hh)²/12 = m·(w²+h²)/12）。</summary> |
| `static void TestBodyRecomputeMass()` | 56 | summary>刚体重算质量：InverseMass = 1/Mass。</summary> |
| `static void TestSetStaticZeroMass()` | 67 | summary>SetStatic(true) 后质量归零、逆质量为零（不可被力推动）。</summary> |
| `static void TestApplyImpulseChangesVelocity()` | 76 | summary>冲量-动量：v += J·invMass（J=2, m=π → Δv=2/π）。</summary> |
| `static void TestStaticImpulseNoEffect()` | 86 | summary>静态体施加冲量无效果（invMass=0 直接返回）。</summary> |
| `static void TestGravityIntegrationVelocity()` | 97 | summary>自由落体：v += g·dt（半隐式欧拉对恒加速度精确）。</summary> |
| `static void TestGravityDirectionDefault()` | 108 | summary>重力方向：默认 Gravity.Y 为正（向下，+Y）。</summary> |
| `static void TestZeroDeltaTimeNoStep()` | 116 | summary>零 deltaTime 不推进（位置/速度不变）。</summary> |
| `static void TestCircleCircleSeparate()` | 133 | summary>两圆分离不碰撞。</summary> |
| `static void TestCircleCircleDepthAndNormal()` | 142 | summary>两圆重叠：深度 = ra+rb-dist，法线从 A 指向 B。</summary> |
| `static void TestManifoldCircleBox()` | 154 | summary>Test() 派发：圆 vs 盒重叠命中，法线从 A(圆) 指向 B(盒)。</summary> |
| `static void TestBoxBoxOverlap()` | 165 | summary>盒-盒 SAT：轴向对齐重叠命中。</summary> |
| `static void TestBoxBoxSeparate()` | 176 | summary>盒-盒分离不命中。</summary> |
| `static void TestPolygonPolygonOverlap()` | 185 | summary>凸多边形-凸多边形 SAT 命中。</summary> |
| `static void TestWorldResolvesOverlap()` | 200 | summary>重叠圆被位置校正推开（深度减小）。重叠 1.0 &gt; slop 0.5 才校正。</summary> |
| `static void TestStaticBodyImmovable()` | 213 | summary>静态体不动：动态圆撞静态圆，静态圆位置不变。</summary> |
| `static void TestContactEventFires()` | 225 | summary>接触事件 OnContact 触发。</summary> |
| `static void TestRaycastHitCircle()` | 237 | summary>射线命中圆：距离 = 到圆心距 - 半径。</summary> |
| `static void TestRaycastMiss()` | 251 | summary>射线未命中返回 null。</summary> |
| `static void TestRaycastNearest()` | 260 | summary>射线取最近命中（多个圆取最小距离）。</summary> |

### 源文件 `YamaEngine.Tests/CelRenderLayers2DDepthTests.cs`

该文件 196 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.Cel2D`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CelRenderLayers2DDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CelRenderLayers2DDepthTests.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestLayerDefaults()` | 25 |  |
| `static void TestLayerNamedCtor()` | 39 |  |
| `static void TestAddLayerSortedByIndex()` | 47 |  |
| `static void TestGetOrCreateLayer()` | 61 |  |
| `static void TestRemoveAndClear()` | 83 |  |
| `static void TestAssignCreatesLayerAndAdds()` | 98 |  |
| `static void TestFlattenSpritesOrder()` | 111 |  |
| `static void TestHiddenLayerFiltered()` | 128 |  |
| `static void TestZeroOpacityLayerFiltered()` | 144 |  |
| `static void TestVisibleUpToInclusive()` | 158 |  |
| `static void TestAssignDoesNotCopyList()` | 171 |  |
| `static void TestFlattenParticles()` | 181 |  |

### 源文件 `YamaEngine.Tests/CelRendering2DDepthTests.cs`

该文件 415 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Cel2D`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CelRendering2DDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CelRendering2DDepthTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSorterZOrder()` | 23 |  |
| `static void TestSorterYOrder()` | 40 |  |
| `static void TestSorterZTieBreakX()` | 56 |  |
| `static void TestSorterBatchByTextureThenZ()` | 72 |  |
| `static void TestSorterEmptyInput()` | 94 |  |
| `static void TestBatchCountProperty()` | 103 |  |
| `static void Test9SliceProduces9Quads()` | 112 |  |
| `static void Test9SliceCornersKeepBorderSize()` | 121 |  |
| `static void Test9SliceCenterStretches()` | 138 |  |
| `static void Test9SliceCenterUV()` | 152 |  |
| `static void Test9SliceSmallDestClips()` | 171 |  |
| `static void Test9SliceInvalidRegion()` | 181 |  |
| `static void Test9SliceBorderIsZero()` | 191 |  |
| `static void Test9SliceToSprite()` | 200 |  |
| `static void Test9SliceBuildSprites()` | 215 |  |
| `static void TestCameraDefaults()` | 224 |  |
| `static void TestCameraSnapToTarget()` | 239 |  |
| `static void TestCameraDeadZoneHolds()` | 253 |  |
| `static void TestCameraDeadZoneBreak()` | 271 |  |
| `static void TestCameraDirectLerp()` | 285 |  |
| `static void TestCameraClampBigWorld()` | 300 |  |
| `static void TestCameraClampSmallWorld()` | 321 |  |
| `static void TestCameraZoomAffectsClamp()` | 338 |  |
| `static void TestCameraShakeDecay()` | 354 |  |
| `static void TestCameraZeroDtNoOp()` | 378 |  |
| `static void TestRectangle2D()` | 400 |  |

### 源文件 `YamaEngine.Tests/CelShading2DDepthTests.cs`

该文件 302 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Cel2D`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CelShading2DDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CelShading2DDepthTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestMaterialDefaults()` | 19 |  |
| `static void TestMaterialClone()` | 36 |  |
| `static void TestClipFramesAndDuration()` | 62 |  |
| `static void TestPlayerStateTransitions()` | 80 |  |
| `static void TestPlayerFrameAdvance()` | 107 |  |
| `static void TestPlayerLoop()` | 136 |  |
| `static void TestPlayerNoLoopEnd()` | 156 |  |
| `static void TestPlayerPlaybackSpeed()` | 173 |  |
| `static void TestPlayerPauseFreezesTime()` | 201 |  |
| `static void TestPlayerStopResets()` | 222 |  |
| `static void TestPlayerNoClipSafe()` | 243 |  |
| `static void TestPlayerNormalizedTime()` | 252 |  |
| `static void TestSpriteDataDefaults()` | 275 |  |
| `static void TestClipAddFramesBatch()` | 288 |  |

### 源文件 `YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs`

该文件 333 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Cel2D`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CelSkeletalAnimation2DDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CelSkeletalAnimation2DDepthTests.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestBoneDefaults()` | 25 |  |
| `static void TestPoseDefaults()` | 36 |  |
| `static void TestSkeletonAddBoneOrder()` | 49 |  |
| `static void TestSetPoseChain()` | 65 |  |
| `static void TestSetPoseRotationChain()` | 83 |  |
| `static void TestTransformPoint()` | 101 |  |
| `static void TestSkinningNoWeights()` | 115 |  |
| `static void TestSkinningBlend()` | 127 |  |
| `static void TestTrackEmpty()` | 147 |  |
| `static void TestTrackSingleKey()` | 156 |  |
| `static void TestTrackLinearInterp()` | 165 |  |
| `static void TestTrackClampRange()` | 181 |  |
| `static void TestClipDuration()` | 192 |  |
| `static void TestClipSampleMultiTrack()` | 207 |  |
| `static void TestAnimatorPlayUpdate()` | 222 |  |
| `static void TestAnimatorLoop()` | 245 |  |
| `static void TestAnimatorNoLoopStop()` | 261 |  |
| `static void TestAnimatorPlaybackSpeed()` | 277 |  |
| `static void TestAnimatorPauseResumeStop()` | 292 |  |
| `static void TestLerpAngleShortestArc()` | 321 |  |

### 源文件 `YamaEngine.Tests/CelSpriteAtlasDepthTests.cs`

该文件 206 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Cel2D`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CelSpriteAtlasDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CelSpriteAtlasDepthTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestRegionIsValid()` | 18 |  |
| `static void TestRegionCenterSize()` | 34 |  |
| `static void TestRegionSourceRectNormalized()` | 44 |  |
| `static void TestRegionSourceRectInvalidFallback()` | 55 |  |
| `static void TestAtlasCtorDefaults()` | 65 |  |
| `static void TestAddRegion()` | 74 |  |
| `static void TestAddRegionSameNameOverwrites()` | 85 |  |
| `static void TestAddRegionEmptyNameThrows()` | 96 |  |
| `static void TestAddRegionBadSizeThrows()` | 106 |  |
| `static void TestGetRegionMissing()` | 116 |  |
| `static void TestGetSourceRect()` | 125 |  |
| `static void TestContainsAndTryGet()` | 136 |  |
| `static void TestAddGrid()` | 150 |  |
| `static void TestAddGridMarginSpacing()` | 164 |  |
| `static void TestAddGridBadCellThrows()` | 174 |  |
| `static void TestClear()` | 184 |  |
| `static void TestRegionsOrdered()` | 196 |  |

### 源文件 `YamaEngine.Tests/CelZoneGraphDepthTests.cs`

该文件 505 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.AI`, `YamaEngine.ECS`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CelZoneGraphDepthTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/CelZoneGraphDepthTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：33
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestLaneDefaults()` | 23 | summary>车道默认属性：Direction=TwoWay, ConnectedLanes 为空, LaneId 正确。</summary> |
| `static void TestLaneLength()` | 33 | summary>车道长度 = 两端点直线距离。</summary> |
| `static void TestLaneRightVec()` | 42 | summary>RightVec 垂直于 +X 方向车道（叉乘 +X×+Y=+Z）。</summary> |
| `static void TestLaneGetPositionAtT()` | 52 | summary>GetPositionAtT(0)=Start，GetPositionAtT(1)=End，中点 t=0.5。</summary> |
| `static void TestLaneGetPositionAtDistancePolyline()` | 64 | summary>GetPositionAtDistance 按弧长插值（折线两段）。</summary> |
| `static void TestLaneGetClosestPoint()` | 79 | summary>GetClosestPoint 把外部点投影到车道中心线。</summary> |
| `static void TestLaneGetTAtClosestPoint()` | 89 | summary>GetTAtClosestPoint：起点侧→0，终点侧→1，中点→0.5。</summary> |
| `static void TestLaneContainsPointXZ()` | 99 | summary>ContainsPointXZ：点在半宽内=true，超出=false。</summary> |
| `static void TestLaneTagQueries()` | 107 | summary>HasTag/HasAllTags/HasAnyTag 位掩码查询。</summary> |
| `static void TestShapeBoundsAndCenter()` | 123 | summary>ZoneShape 包围盒与中心计算。</summary> |
| `static void TestShapeContainsPoint()` | 138 | summary>ZoneShape.ContainsPoint 射线法：内部=true，外部=false。</summary> |
| `static void TestSpatialHashCellSize()` | 154 | summary>空间哈希 CellSize 钳制与 WorldToCell。</summary> |
| `static void TestSpatialHashAddLaneNear()` | 165 | summary>AddLane + GetLanesNear 能找到附近车道。</summary> |
| `static void TestGraphDataCRUD()` | 181 | summary>ZoneGraphData 增删查 + LaneCount/ShapeCount。</summary> |
| `static void TestFindNearestLane()` | 205 | summary>FindNearestLane 返回最近的可通行车道。</summary> |
| `static void TestFindNearestLaneSkipsRestricted()` | 220 | summary>FindNearestLane 过滤 Restricted 车道。</summary> |
| `static void TestFindLanesInRadius()` | 233 | summary>FindLanesInRadius 返回半径内车道并按距离排序。</summary> |
| `static void TestFindNearestShapeInside()` | 248 | summary>FindNearestShape 返回包含点的形状。</summary> |
| `static void TestGetConnectedLanes()` | 263 | summary>GetConnectedLanes 返回下游连接的车道对象。</summary> |
| `static void TestZonePathBasics()` | 281 | summary>ZonePath 基础属性：IsValid/SegmentCount/TotalLength。</summary> |
| `static void TestZonePathGetPositionAtDistance()` | 294 | summary>ZonePath.GetPositionAtDistance 沿多车道路径取位置。</summary> |
| `static void TestZonePathGetPositionAtT()` | 310 | summary>ZonePath.GetPositionAtT(0)=起点，GetPositionAtT(1)=终点。</summary> |
| `static void TestPathfinderSameLane()` | 322 | summary>ZonePathfinder.FindPath 直连车道返回单节点路径。</summary> |
| `static void TestPathfinderTwoLaneChain()` | 333 | summary>ZonePathfinder.FindPath 两车道串联寻路。</summary> |
| `static void TestPathfinderAvoidsRestricted()` | 350 | summary>ZonePathfinder 避开 Restricted 车道（走更长的可行路径）。</summary> |
| `static void TestPathfinderLaneCost()` | 367 | summary>LaneCost：Restricted 返回 MaxValue，偏好标签降低代价。</summary> |
| `static void TestPathfinderHeuristic()` | 402 | summary>Heuristic = 两车道终点 XZ 距离。</summary> |
| `static void TestSystemDefaults()` | 420 | summary>ZoneGraphSystem 构造后 Graph/Pathfinder 非空，Active 已设置。</summary> |
| `static void TestSystemSetGraph()` | 430 | summary>SetGraph 替换内部图并重建寻路器。</summary> |
| `static void TestSystemRegisterAgent()` | 441 | summary>RegisterAgent 挂载 ZoneGraphComponent。</summary> |
| `static void TestSystemRegisterAgentIdempotent()` | 453 | summary>RegisterAgent 重复调用幂等（不重复添加组件）。</summary> |
| `static void TestSystemUpdateBindsNearestLane()` | 464 | summary>Update 将代理绑定到最近车道（CurrentLaneId 被更新）。</summary> |
| `static void TestSystemFindPathToPosition()` | 485 | summary>FindPathToPosition 通过 ECS 规划跨车道路径。</summary> |

### 源文件 `YamaEngine.Tests/CodeOssBridgeFifteenthTests.cs`

该文件 150 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Text`, `System.Text.Json`, `YamaEngine.Editor.CodeOss`

#### `YamaEngine.Tests.CodeOssBridgeFifteenthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CodeOssBridgeFifteenthTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第十五轮回归（6 项）：自研 Code - OSS 桥接协议面扩展 / （LSP didChange/completion/definition、DAP 异常断点/求值、新命令路由）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR15LspDidChangeAndFrameRoundTrip()` | 19 |  |
| `static void TestR15LspCompletionAndDefinition()` | 42 |  |
| `static void TestR15DapExceptionBreakpoints()` | 70 |  |
| `static void TestR15DapEvaluateAndSeqMonotonic()` | 88 |  |
| `static void TestR15ManifestHasCoupledMassCommand()` | 107 |  |
| `static void TestR15BridgeRoutesEveryCommandIncludingNewOne()` | 128 |  |

### 源文件 `YamaEngine.Tests/CodeOssBridgeTests.cs`

该文件 308 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.IO`, `System.Text`, `System.Text.Json`, `YamaEngine.Editor.CodeOss`, `YamaEngine.Reality`

#### `YamaEngine.Tests.CodeOssBridgeTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CodeOssBridgeTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第十四轮回归（12 项）：Code - OSS 干净 MIT 构建 + 自研 LSP/DAP 桥接 / + Tuan-CLI 适配层契约。反射发现，进入现有 build.yml 的 Test step。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR14ProductJsonIsCleanMitBuild()` | 42 |  |
| `static void TestR14UpstreamLockPinsExactCommit()` | 60 |  |
| `static void TestR14GitmodulesPinsCodeOssTag()` | 72 |  |
| `static void TestR14LspContentLengthFrameRoundTrip()` | 82 |  |
| `static void TestR14JsonRpcQuoteEscapesAndBadFrames()` | 97 |  |
| `static void TestR14LspRequestsAndResponseParsing()` | 121 |  |
| `static void TestR14DapBreakpointsAndStackTrace()` | 151 |  |
| `static void TestR14ExtensionManifestIsWellFormed()` | 177 |  |
| `static void TestR14BridgeCleanBuildAndCommandRouting()` | 194 |  |
| `static void TestR14SelfResearchBoundarySpdxCoversAllPackages()` | 213 |  |
| `static void TestR14NoForeignEngineCopyrightHeadersInSources()` | 237 |  |
| `static void TestR14TuanIntegrationContractIsComplete()` | 264 |  |

### 源文件 `YamaEngine.Tests/CodeOssMinimalBridgeTests.cs`

该文件 257 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.IO`, `System.Text.Json`, `YamaEngine.Editor.CodeOss`

#### `YamaEngine.Tests.CodeOssMinimalBridgeTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CodeOssMinimalBridgeTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第二十轮完善回归（10 项）：不是为了「有测试」，而是证明第十九轮的最轻量 / 构建面与 Tuan 被调用能力真的接进了 C# 引擎侧三个桥接类，而不只是

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR20ManifestExposesTenCommands()` | 48 |  |
| `static void TestR20BridgeRoutesEveryMinimalCommand()` | 63 |  |
| `static void TestR20ProductParsesMinimalSectionFromRealFile()` | 89 |  |
| `static void TestR20MissingMinimalSectionCannotFakeGreen()` | 104 |  |
| `static void TestR20CompiledFlagCannotBeFaked()` | 116 |  |
| `static void TestR20NoElectronExclusionCannotBeDropped()` | 129 |  |
| `static void TestR20FetchScriptNoElectronCompileClaim()` | 143 |  |
| `static void TestR20MinimalCheckGuardsAgainstFetchDrift()` | 157 |  |
| `static void TestR20GateTemplateIsHonestAndCsharpEquivalentExists()` | 170 |  |
| `static void TestR20CsharpGateCoversPythonBehaviour()` | 196 |  |
| `static void TestR20UpstreamLockDeclaresMinimalAndNotCompiled()` | 217 |  |
| `static void TestR20TuanContractDeclaresRealCiGate()` | 236 |  |

### 源文件 `YamaEngine.Tests/CodeOssMinimalTests.cs`

该文件 259 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Security.Cryptography`, `System.Text.Json`

#### `YamaEngine.Tests.CodeOssMinimalTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CodeOssMinimalTests.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第十九轮回归（12 项）：Code - OSS 1.148.0 最轻量 web-only 干净 MIT / 构建面 + Tuan-CLI 真实被调用能力。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR19MinimalLockPinsLatestStableTag()` | 61 |  |
| `static void TestR19MinimalProfileIsWebOnlyAndNotCompiled()` | 75 |  |
| `static void TestR19MinimalExclusionsCoverEveryHeavySurface()` | 86 |  |
| `static void TestR19ProductJsonDeclaresMinimalProfile()` | 97 |  |
| `static void TestR19ConfigSha256MatchesEveryRealFile()` | 119 |  |
| `static void TestR19MinimalBuildScriptIsOfflineAndFailClosed()` | 138 |  |
| `static void TestR19CiGateDoesNotClaimElectronCompile()` | 152 |  |
| `static void TestR19TuAnBridgeReallyInvokesReadOnlyActions()` | 168 |  |
| `static void TestR19McpToolsCallDelegatesToBridge()` | 186 |  |
| `static void TestR19CliEntryPointIsStandalone()` | 200 |  |
| `static void TestR19ContractDeclaresCallableActionsAnd13By13()` | 214 |  |
| `static void TestR19NoFalseClaimOfBuiltWorkbench()` | 235 |  |

### 源文件 `YamaEngine.Tests/CollisionDetectionTests.cs`

该文件 146 行；下列 1 个类型声明。
文件级 using（3）：`System`, `YamaEngine.Physics`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CollisionDetectionTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CollisionDetectionTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSATAABBvsAABB()` | 22 |  |
| `static void TestSATOBBvsOBB()` | 47 |  |
| `static void TestSATSpherevsOBB()` | 71 |  |
| `static void TestSATAABBNormalSymmetry()` | 96 |  |
| `static void TestGJKSphereIntersectAndSeparate()` | 107 |  |
| `static void TestGJKRaycast()` | 132 |  |

### 源文件 `YamaEngine.Tests/ControlRigEvaluationTests.cs`

该文件 227 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Animation.ControlRig`, `YamaEngine.Skinning`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.ControlRigEvaluationTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/ControlRigEvaluationTests.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>Control Rig 约束求值器验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestRigHierarchyComputesGlobals()` | 24 | summary>层次求值：父先子，全局变换正确。</summary> |
| `static void TestParentConstraintMaintainsOffset()` | 50 | summary>父级约束：目标元素维持相对父元素的偏移。</summary> |
| `static void TestAimConstraintPointsAtTarget()` | 83 | summary>瞄准约束：AimAxis 指向目标元素。</summary> |
| `static void TestIKConstraintReachesTarget()` | 118 | summary>IK 约束：两骨链末端解算到目标。</summary> |
| `static void TestTransformConstraintMatchesSource()` | 149 | summary>变换约束：目标匹配源元素的位置/旋转。</summary> |
| `static void TestSpaceConversionRoundtrip()` | 182 | summary>空间转换：Local→World→Local 往返。</summary> |
| `static void TestControlRigEvaluateWritesBones()` | 196 | summary>端到端：控制输入 → 约束 → 骨骼写回。</summary> |

### 源文件 `YamaEngine.Tests/CoreTests.cs`

该文件 171 行；下列 1 个类型声明。
文件级 using（3）：`System`, `YamaEngine.Core`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CoreTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CoreTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestYamaRandomSeedReproducibility()` | 21 |  |
| `static void TestYamaRandomRangeSemantics()` | 38 |  |
| `static void TestMathUtilsLerpInverseLerp()` | 61 |  |
| `static void TestMathUtilsSmoothStep()` | 74 |  |
| `static void TestEasingEndpoints()` | 91 |  |
| `static void TestTimeManagerFixedStepAccumulator()` | 107 |  |
| `static void TestTimeManagerEditorStepAccumulation()` | 143 |  |
| `static void TestTimeScaleClampsToZero()` | 159 |  |

### 源文件 `YamaEngine.Tests/CoroutineTests.cs`

该文件 287 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections`, `YamaEngine.Core`, `YamaEngine.GameFramework`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CoroutineTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/CoroutineTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestCoroutineBasicAdvanceAndComplete()` | 24 |  |
| `static void TestCoroutineWaitUntilPredicate()` | 57 |  |
| `static void TestCoroutineWaitForFrames()` | 83 |  |
| `static void TestCoroutineNestedSubRoutine()` | 111 |  |
| `static void TestCoroutinePauseAndResume()` | 140 |  |
| `static void TestCoroutineStopCoroutine()` | 169 |  |
| `static void TestCoroutineExceptionTerminates()` | 194 |  |
| `static void TestCoroutineStopAll()` | 217 |  |
| `static void TestCoroutineWaitForSignal()` | 236 |  |
| `static void TestCoroutineWaitForSignalDisconnectOnStop()` | 267 |  |

### 源文件 `YamaEngine.Tests/DataAssetDepthTests.cs`

该文件 486 行；下列 5 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `YamaEngine.DataSystem`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.TestSwordData`

- 类别：`public class`
- 声明位置：`YamaEngine.Tests/DataAssetDepthTests.cs:22`
- 继承/泛型尾缀：`: DataAsset<TestSwordData>`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string WeaponName` | 24 |  |
| `float Damage` | 25 |  |
| `List<string> Enchantments` | 26 |  |

#### `YamaEngine.Tests.PlainData`

- 类别：`public class`
- 声明位置：`YamaEngine.Tests/DataAssetDepthTests.cs:29`
- 继承/泛型尾缀：`: DataAsset<PlainData>`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Level` | 31 |  |
| `string Description` | 32 |  |

#### `YamaEngine.Tests.BaseCreatureData`

- 类别：`public class`
- 声明位置：`YamaEngine.Tests/DataAssetDepthTests.cs:35`
- 继承/泛型尾缀：`: DataAsset`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Tests`

#### `YamaEngine.Tests.DragonData`

- 类别：`public class`
- 声明位置：`YamaEngine.Tests/DataAssetDepthTests.cs:36`
- 继承/泛型尾缀：`: BaseCreatureData`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Wings` | 38 |  |

#### `YamaEngine.Tests.DataAssetDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/DataAssetDepthTests.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestDisplayNameAttributeAndFallback()` | 48 | summary>GetDisplayName 读 [DataAssetDisplayName]，无属性则回退类名。</summary> |
| `static void TestCategoriesMultiAndFallback()` | 58 | summary>GetCategories 读多个 [DataAssetCategory]，无属性则回退 Category 字段。</summary> |
| `static void TestDefaults()` | 74 | summary>AssetId 默认非空 Guid；AssetName 默认值。</summary> |
| `static void TestLoadUnloadEvents()` | 88 | summary>Load 切换 IsLoaded + 触发 OnLoaded；Unload 反之。</summary> |
| `static void TestDeepCopyIndependence()` | 111 | summary>DeepCopy 创建独立副本，修改原不影响副本。</summary> |
| `static void TestReferenceIsValid()` | 143 | summary>TargetAssetId=Guid.Empty → IsValid=false；有效 ID → true。</summary> |
| `static void TestReferenceResolveLifecycle()` | 158 | summary>Resolve 懒加载：未注册返回 null；注册后返回实例；ResetCache 后可重新 Resolve。</summary> |
| `static void TestRegistryDuplicateIdThrows()` | 198 | summary>重复 ID Register 抛 InvalidOperationException。</summary> |
| `static void TestRegistryLookup()` | 213 | summary>GetById/GetByName/GetAllOfType/GetByTag/GetByCategory 查找。</summary> |
| `static void TestRegistryUnregister()` | 263 | summary>Unregister 后各索引清除，Count 递减。</summary> |
| `static void TestManagerRefCounts()` | 287 | summary>LoadAsset AddReference; AddReference/ReleaseReference 归零自动 Unload。</summary> |
| `static void TestManagerGetAsset()` | 323 | summary>RegisterAsset 后 GetAsset<T>(id) 和 GetAsset<T>(name) 命中。</summary> |
| `static void TestManagerAssetLoadedEvent()` | 347 | summary>OnAssetLoaded 事件通过 RegisterAsset 的 OnLoaded 转发。</summary> |
| `static void TestJsonSaveLoadRoundTrip()` | 371 | summary>SaveToFile → LoadFromFile 字段保持一致。</summary> |
| `static void TestLoadFromFileMissing()` | 419 | summary>LoadFromFile 文件不存在返回 null。</summary> |
| `static void TestReloadAsset()` | 429 | summary>ReloadAsset 从磁盘重读，保留 ID，事件触发。</summary> |
| `static void TestShutdownClears()` | 472 | summary>Shutdown 后 Instance 置 null，所有资产 Unload。</summary> |

### 源文件 `YamaEngine.Tests/DataSystemDepthTests.cs`

该文件 147 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.IO`, `YamaEngine.DataSystem`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.DataSystemDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/DataSystemDepthTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestBinaryFormatReaderCorruptStringLengthThrows()` | 15 |  |
| `static void TestBinaryFormatReaderCorruptBytesLengthThrows()` | 37 |  |
| `static void TestBinaryFormatReaderRoundTripStillWorks()` | 58 |  |
| `static void TestBinaryFormatReaderTruncatedStreamThrows()` | 77 |  |
| `static void TestRuntimeSerializerFakePropertyCountThrows()` | 100 |  |
| `static void TestRuntimeSerializerFakeBytesLengthThrows()` | 116 |  |
| `static void TestRuntimeSerializerBytesRoundTrip()` | 136 |  |

### 源文件 `YamaEngine.Tests/DataTableDepthTests.cs`

该文件 113 行；下列 2 个类型声明。
文件级 using（5）：`System`, `System.IO`, `System.Text`, `YamaEngine.DataSystem`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.DataTableDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/DataTableDepthTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestImportBinaryValid()` | 45 |  |
| `static void TestImportBinaryEmptyFails()` | 52 |  |
| `static void TestImportBinaryNegativeRowCountRejected()` | 59 |  |
| `static void TestImportBinaryHugeColCountRejected()` | 71 |  |
| `static void TestImportBinaryHugeStringPrefixNoOom()` | 83 |  |
| `static void TestImportBinaryMalformedVarintRejected()` | 93 |  |

#### `YamaEngine.Tests.TestRow`

- 类别：`public class`
- 声明位置：`YamaEngine.Tests/DataTableDepthTests.cs:106`
- 继承/泛型尾缀：`: DataTableRow`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override void FromDictionary(System.Collections.Generic.Dictionary<string, string> fields)` | 110 |  |
| `override System.Collections.Generic.Dictionary<string, string> ToDictionary()` | 111 |  |

### 源文件 `YamaEngine.Tests/DccTests.cs`

该文件 24 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.DCC`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.DccTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/DccTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestDccConnectorCatalogKeepsExternalToolsOutOfCore()` | 13 |  |

### 源文件 `YamaEngine.Tests/DebugSessionUiTests.cs`

该文件 151 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `YamaEngine.CodeEditing`

#### `YamaEngine.Tests.DebugSessionUiTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/DebugSessionUiTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第二十六轮回归（8 项）：断点 UI **真的订阅** BreakpointHit / StateChanged。 / 全部走真实 CodeEditorViewModel + 真实 DebugSession，不是只测一个

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double Speed = 7.5` | 24 |  |
| `static void TestR26ViewModelStartsWithNoSubscription()` | 37 |  |
| `static void TestR26BreakpointHitPushesFrameStateIntoViewModel()` | 50 |  |
| `static void TestR26ContinueClearsStaleHitSnapshot()` | 68 |  |
| `static void TestR26PropertyChangedFiresForDebugBindings()` | 83 |  |
| `static void TestR26RebindingSessionUnsubscribesOldOne()` | 97 |  |
| `static void TestR26StopDebugUnsubscribes()` | 116 |  |
| `static void TestR26DisposeUnsubscribes()` | 130 |  |
| `static void TestR26DebugBreakpointLinesFollowSession()` | 138 |  |

### 源文件 `YamaEngine.Tests/DebugTransportTests.cs`

该文件 207 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.IO`, `System.Text`, `System.Text.Json`, `YamaEngine.CodeEditing`, `YamaEngine.Editor.CodeOss`

#### `YamaEngine.Tests.DebugTransportTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/DebugTransportTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第二十六轮回归（10 项）：YamaDapClient 生成的帧不再是「没人消费的字符串」。 / 覆盖标准 Content-Length 帧边界、Stream 双工通道、会话适配器闭环。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR26FrameCodecRoundtrip()` | 30 |  |
| `static void TestR26FrameCodecUsesUtf8ByteLength()` | 42 |  |
| `static void TestR26FrameCodecRejectsMissingHeader()` | 54 |  |
| `static void TestR26FrameCodecRejectsNonIntegerAndOversized()` | 61 |  |
| `static void TestR26FrameCodecCleanEofAndTruncatedBody()` | 71 |  |
| `static void TestR26FrameChannelCarriesMultipleFramesInOrder()` | 80 |  |
| `static void TestR26AdapterSetBreakpointsDrivesRealSession()` | 99 |  |
| `static void TestR26AdapterContinueAndStackTrace()` | 122 |  |
| `static void TestR26AdapterEvaluateAndExceptionFilters()` | 146 |  |
| `static void TestR26FullDapLoopOverStreamChannelAndUnknownCommand()` | 167 |  |

### 源文件 `YamaEngine.Tests/DebugViewModelTests.cs`

该文件 91 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.ComponentModel`, `System.Text.Json`, `YamaEngine.CodeEditing`, `YamaEngine.Editor.CodeOss`

#### `YamaEngine.Tests.DebugViewModelTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/DebugViewModelTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第二十九轮回归（4 项）：纯 C# 统一调试绑定源。 / 覆盖 PropertyChanged、宿主状态聚合、相机/检查器喂入、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR29ViewModelRaisesPropertyChangedOnHostRefresh()` | 21 |  |
| `static void TestR29ViewModelSubscribesDebugStateAndBreakpoint()` | 36 |  |
| `static void TestR29ViewModelAggregatesCameraInspectorAndExportsJson()` | 51 |  |
| `static void TestR29ViewModelUnsubscribeStopsUpdates()` | 75 |  |

### 源文件 `YamaEngine.Tests/DeferredAdvancedPipelineTests.cs`

该文件 349 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.DeferredAdvancedPipelineTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/DeferredAdvancedPipelineTests.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>CPU 延迟渲染高级阶段协调器测试。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestCascadeSplitsAreMonotonic()` | 33 |  |
| `static void TestCascadeSplitsCoverFullRange()` | 50 |  |
| `static void TestCascadeSplitsCountClamped()` | 60 |  |
| `static void TestSSAOKernelSampleCountAndWeights()` | 75 |  |
| `static void TestSSAOKernelIsHemisphereDistribution()` | 94 |  |
| `static void TestGTAOFlatSurfaceHasNoOcclusion()` | 114 |  |
| `static void TestGTAOSkyPixelsReturnFullVisibility()` | 135 |  |
| `static void TestTiledLightNearLightAssignedToTile()` | 155 |  |
| `static void TestTiledLightDirectionalAlwaysIncluded()` | 178 |  |
| `static void TestOctahedralEncodingRoundTrip()` | 205 |  |
| `static void TestOctahedralEncodingProducesValidRange()` | 227 |  |
| `static void TestBRDFProducesNonZeroResult()` | 244 |  |
| `static void TestBRDFNdotLZeroSpecularZero()` | 260 |  |
| `static void TestBRDFMetallicShiftsFresnel()` | 278 |  |
| `static void TestFullPipelineEndToEnd()` | 309 |  |

### 源文件 `YamaEngine.Tests/DeferredGpuRendererTests.cs`

该文件 115 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Numerics`, `System.Text`, `YamaEngine.Rendering`, `YamaEngine.Vulkan`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.DeferredGpuRendererTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/DeferredGpuRendererTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestDeferredUboLayouts()` | 18 |  |
| `static void TestDeferredGpuPlanCompleteness()` | 44 |  |
| `static void TestDeferredGpuShadersCompile()` | 73 |  |

### 源文件 `YamaEngine.Tests/DeferredRenderTests.cs`

该文件 233 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Linq`, `System.Numerics`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.DeferredRenderTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/DeferredRenderTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestGBufferPackDecodeRoundtrip()` | 15 |  |
| `static void TestGBufferNormalEncodingAxisAligned()` | 33 |  |
| `static void TestGBufferShadingModelPacked()` | 44 |  |
| `static void TestCascadePracticalSplitsMonotonic()` | 54 |  |
| `static void TestCascadeLinearEqualSpacing()` | 76 |  |
| `static void TestCascadePracticalLogWeightBoundaries()` | 89 |  |
| `static void TestSSAOKernelHemisphere()` | 105 |  |
| `static void TestDeferredLightDirectionalNonZero()` | 124 |  |
| `static void TestDeferredLightBackfaceZero()` | 135 |  |
| `static void TestDeferredLightMetalNoDiffuse()` | 145 |  |
| `static void TestDeferredPointLightAttenuation()` | 157 |  |
| `static void TestUnlitEmissiveIgnoresLight()` | 171 |  |
| `static void TestDefaultDeferredGraphHasFourPasses()` | 187 |  |
| `static void TestDefaultDeferredGraphResources()` | 197 |  |
| `static void TestDeferredGraphExecutesWithNullDevice()` | 214 |  |

### 源文件 `YamaEngine.Tests/DepthOfFieldTests.cs`

该文件 93 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `YamaEngine.Rendering`, `static YamaEngine.Rendering.BokehKernel`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.DepthOfFieldTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/DepthOfFieldTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestCoCFocusPlaneZero()` | 20 |  |
| `static void TestCoCNearFieldMonotonicSaturates()` | 29 |  |
| `static void TestCoCFarFieldMonotonicSaturates()` | 42 |  |
| `static void TestBokehCircularSamples()` | 53 |  |
| `static void TestBokehHexagonalSamples()` | 69 |  |
| `static void TestBokehBladeSamples()` | 82 |  |

### 源文件 `YamaEngine.Tests/DiagnosticsTests.cs`

该文件 83 行；下列 1 个类型声明。
文件级 using（10）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.Build`, `YamaEngine.Diagnostics`, `YamaEngine.Projects`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.DiagnosticsTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/DiagnosticsTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestEngineDiagnosticsReportsHealthyProject(string tempRoot)` | 16 |  |
| `static void TestEngineDiagnosticsFindsMissingProjectFilesAndSceneReferences(string tempRoot)` | 53 |  |

### 源文件 `YamaEngine.Tests/ECSTests.cs`

该文件 232 行；下列 4 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.ECSTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/ECSTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Tests`

#### `YamaEngine.Tests.TestPosition`

- 类别：`public struct`
- 声明位置：`YamaEngine.Tests/ECSTests.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Tests`

#### `YamaEngine.Tests.TestVelocity`

- 类别：`public struct`
- 声明位置：`YamaEngine.Tests/ECSTests.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Tests`

#### `YamaEngine.Tests.TestTag`

- 类别：`public struct`
- 声明位置：`YamaEngine.Tests/ECSTests.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `OrderRecordingSystem(string name, List<string> order)` | 26 |  |
| `override void OnUpdate(float dt)` | 32 |  |
| `static void TestSparseSetSwapRemovePreservesDense()` | 36 |  |
| `static void TestSparseSetVersionInvalidationAndRecycle()` | 62 |  |
| `SysInput(List<string> o) : base("Input", o)` | 87 |  |
| `SysPhysics(List<string> o) : base("Physics", o)` | 91 |  |
| `SysRender(List<string> o) : base("Render", o)` | 95 |  |
| `static void TestSchedulerRespectsDependencyChain()` | 99 |  |
| `static void TestSchedulerNoDependencyKeepsRegistrationOrder()` | 119 |  |
| `static void TestSchedulerSkipsDisabledSystem()` | 133 |  |
| `static void TestEntityManagerLifecycleComponentsEvents()` | 150 |  |
| `static void TestEntityManagerQueryAllOfNoneOf()` | 175 |  |
| `static void TestEntityManagerRemoveComponentMigratesArchetype()` | 207 |  |

### 源文件 `YamaEngine.Tests/EQSTests.cs`

该文件 181 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `YamaEngine.AI`, `YamaEngine.Gameplay`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.EQSTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/EQSTests.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>环境查询系统验证套件（对齐 UE EQS）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestEQSActorsInRadiusWithDistanceSorts()` | 22 | summary>ActorsInRadius 生成器 + Distance 测试应选出半径内最近的目标为最佳项。</summary> |
| `static void TestEQSGridGeneratorProducesExpectedCount()` | 55 | summary>Grid 生成器应产生 Rows x Columns 个候选 (确定性计数)。</summary> |
| `static void TestEQSMaxResultsTruncates()` | 69 | summary>MaxResults 应截断结果集 (回归: 此前声明但从未应用)。</summary> |
| `static void TestEQSTestTraceUsesRaycast()` | 90 | summary>Trace 测试应依据 RaycastCheck 回调判定可见/遮挡得分。</summary> |
| `static void TestEQSManagerCaching()` | 112 | summary>EQSManager 缓存应命中有效期内结果, 过期后重新查询。</summary> |
| `static void TestAIControllerRunEQSQueryEndToEnd()` | 147 | summary>AIController.RunEQSQuery 端到端: 世界 Actor → 生成 → 测试 → 最佳项。</summary> |

### 源文件 `YamaEngine.Tests/EditorAssetPipelineV2Tests.cs`

该文件 106 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `YamaEngine.Assets`, `YamaEngine.Editor`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.EditorAssetPipelineV2Tests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/EditorAssetPipelineV2Tests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestEditorWorkflowPreventsHierarchyCyclesAndSupportsUndo()` | 13 |  |
| `static void TestInspectorSessionRejectsWrongValueTypes()` | 47 |  |
| `static void TestAssetImportPipelineImportsChangedTextAndBuildsCatalog(string tempRoot)` | 74 |  |

### 源文件 `YamaEngine.Tests/EditorTests.cs`

该文件 157 行；下列 1 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.CodeEditing`, `YamaEngine.Editor`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.EditorTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/EditorTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestEditorCommandStackUndoRedoCreateAndDelete(string tempRoot)` | 15 |  |
| `static void TestEditorCommandStackUndoRedoMoveAndPropertyEdit(string tempRoot)` | 54 |  |
| `static void TestCodeWorkspaceGeneratorCreatesVsCodeCompatibleProject(string tempRoot)` | 90 |  |
| `static void TestInEngineCodeEditorEditsSavesAndReportsDiagnostics(string tempRoot)` | 112 |  |
| `static void TestExternalCodeEditorBridgeKeepsVsCodeOutOfRuntimeCore(string tempRoot)` | 139 |  |

### 源文件 `YamaEngine.Tests/EnhancedPerceptionDepthTests.cs`

该文件 573 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.AI`, `YamaEngine.GameFramework`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.EnhancedPerceptionDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/EnhancedPerceptionDepthTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：46
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 增强感知系统（Enhanced Perception System）深度测试。对齐 UE5 AI Perception。 / 覆盖：感知通道/目标/刺激、AABB 遮挡、感知过滤、四通道感官、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSenseChannelFlags()` | 30 |  |
| `static void TestPerceptionEventValues()` | 40 |  |
| `static void TestTargetDefaults()` | 50 |  |
| `static void TestTargetSyncFromActor()` | 63 |  |
| `static void TestStimulusDefaults()` | 72 |  |
| `static void TestAABBOcclusionAdd()` | 85 |  |
| `static void TestAABBOcclusionBlocked()` | 95 |  |
| `static void TestAABBOcclusionClear()` | 103 |  |
| `static void TestAABBOcclusionMiss()` | 113 |  |
| `static void TestAABBOcclusionBehind()` | 121 |  |
| `static void TestRayAABBStatic()` | 129 |  |
| `static void TestFilterSightInRange()` | 140 |  |
| `static void TestFilterSightOutOfRange()` | 151 |  |
| `static void TestFilterSightFOVMiss()` | 161 |  |
| `static void TestFilterSightCamouflageReduces()` | 171 |  |
| `static void TestFilterSightOcclusion()` | 182 |  |
| `static void TestFilterHearing()` | 193 |  |
| `static void TestSTMRecordAndLastKnown()` | 206 |  |
| `static void TestSTMExpire()` | 216 |  |
| `static void TestSTMForget()` | 226 |  |
| `static void TestForgettingCurveRetention()` | 237 |  |
| `static void TestForgettingCurveReinforce()` | 247 |  |
| `static void TestLTMEncounterAndConfidence()` | 256 |  |
| `static void TestLTMGetEntry()` | 267 |  |
| `static void TestLTMMultipleEncounters()` | 278 |  |
| `static void TestMemorySystemRecord()` | 292 |  |
| `static void TestAttentionEmpty()` | 305 |  |
| `static void TestAttentionSingleTarget()` | 314 |  |
| `static void TestAttentionBudgetSums()` | 326 |  |
| `static void TestAttentionHighestThreatIsFocus()` | 344 |  |
| `static void TestAttentionIsTracked()` | 360 |  |
| `static void TestComponentDefaults()` | 379 |  |
| `static void TestComponentWithOwner()` | 389 |  |
| `static void TestComponentSetTransformProviders()` | 396 |  |
| `static void TestRegisterDefaultSenses()` | 406 |  |
| `static void TestRegisterTargetFromActor()` | 413 |  |
| `static void TestUnregisterTarget()` | 424 |  |
| `static void TestSightSenseDetectsTarget()` | 434 |  |
| `static void TestSightSenseMissesBehind()` | 455 |  |
| `static void TestOnLostEvent()` | 467 |  |
| `static void TestHearingSenseReportNoise()` | 485 |  |
| `static void TestHearingMaxAgeExpire()` | 500 |  |
| `static void TestSmellSenseDropScent()` | 516 |  |
| `static void TestTouchSenseReportTouch()` | 530 |  |
| `static void TestClear()` | 548 |  |
| `static void TestMemoryIntegratesWithComponent()` | 561 |  |

### 源文件 `YamaEngine.Tests/FileSystemDepthTests.cs`

该文件 134 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.IO`, `YamaEngine.Assets`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.FileSystemDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/FileSystemDepthTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestNormalizePathClampsTraversal()` | 15 |  |
| `static void TestVFileSystemTraversalCannotEscapeMountRoot(string tempRoot)` | 26 |  |
| `static void TestVFileSystemTraversalDoesNotHitOutside(string tempRoot)` | 63 |  |
| `static void TestMountPrefixBoundaryNotConfused(string tempRoot)` | 89 |  |
| `static void TestMountRootSliceRelativePath(string tempRoot)` | 114 |  |

### 源文件 `YamaEngine.Tests/FixedStepClockTests.cs`

该文件 139 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Scripting.Abi`

#### `YamaEngine.Tests.FixedStepClockTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/FixedStepClockTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第二十五轮回归（10 项）：FixedStepClock 是纯函数式累加器—— / 不读 Stopwatch、不持全局状态、不碰渲染；同一串输入永远同一串输出。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR25DefaultConfigurationIsOneSixtiethAtEightSteps()` | 18 |  |
| `static void TestR25FrameShorterThanStepProducesZeroSteps()` | 29 |  |
| `static void TestR25TwoShortFramesProduceExactlyOneStep()` | 38 |  |
| `static void TestR25ExactStepLeavesNoAccumulatedTime()` | 51 |  |
| `static void TestR25LongHitchIsClampedAndDroppedTimeIsObservable()` | 59 |  |
| `static void TestR25IllegalDeltaIsRejectedWithoutStateChange()` | 71 |  |
| `static void TestR25CustomStepAndMaxAreHonored()` | 85 |  |
| `static void TestR25ConstructorRejectsInvalidConfiguration()` | 98 |  |
| `static void TestR25ResetClearsEveryObservableCounter()` | 114 |  |
| `static void TestR25SixtyExactFramesProduceSixtyStepsWithoutDrift()` | 127 |  |

### 源文件 `YamaEngine.Tests/FlowVFXDepthTests.cs`

该文件 578 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Linq`, `System.Numerics`, `YamaEngine.Particles`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.FlowVFXDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/FlowVFXDepthTests.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestDataAllocateDefaults()` | 37 | summary>Allocate 分配唯一槽位、InitDefaults 写默认值。</summary> |
| `static void TestDataPoolFullAndReuse()` | 52 | summary>池满时 Allocate 返回 -1；Release 回收后可复用。</summary> |
| `static void TestDataNormalizedLife()` | 68 | summary>GetNormalizedLife = Life/MaxLife（1=刚出生, 0=即将死亡）。</summary> |
| `static void TestDataReset()` | 89 | summary>Reset 清空活跃列表、回收所有槽位。</summary> |
| `static void TestSortDistanceDescending()` | 125 | summary>距离降序排序：远→近（距离大→小）。</summary> |
| `static void TestSortLifeAscending()` | 138 | summary>生命升序排序：即将死亡的在前。</summary> |
| `static void TestSortByMaterial()` | 148 | summary>按材质 ID 排序（CustomData.X）。</summary> |
| `static void TestEmitterRateMode()` | 163 | summary>Rate 模式：每秒 60 个，1/60s 应发 1 个（含累积）。</summary> |
| `static void TestEmitterDelayGate()` | 186 | summary>Delay 期间不发；Delay 结束后开始发。</summary> |
| `static void TestEmitterMaxLoopsEnds()` | 210 | summary>MaxLoops 限制循环：单循环 Duration=0.5s、MaxLoops=2 → 约 1s 后 End。</summary> |
| `static void TestEmitterBurstMode()` | 236 | summary>Burst 列表按时间触发一次。</summary> |
| `static void TestModuleGravity()` | 262 | summary>GravityModule 让速度沿重力方向累积（a=g·dt，与质量无关时）。</summary> |
| `static void TestModuleDragLinear()` | 277 | summary>DragModule 让速度衰减（Quadratic=false 为线性阻力）。</summary> |
| `static void TestModuleColorUpdate()` | 292 | summary>ColorUpdateModule 按生命 t 插值 StartColor→EndColor。</summary> |
| `static void TestModuleSizeUpdate()` | 315 | summary>SizeUpdateModule 按生命 t 插值 StartSize→EndSize。</summary> |
| `static void TestModuleVortexTangential()` | 335 | summary>VortexModule 产生切向速度（vortex 只改速度，不改位置）。</summary> |
| `static void TestModuleOrbitDecay()` | 358 | summary>OrbitModule 围绕中心旋转 + RadiusDecay 径向收缩。</summary> |
| `static void TestModuleVelocityLock()` | 380 | summary>VelocityConstrainModule LockY 锁定 Y 轴速度。</summary> |
| `static void TestModuleCurlNoiseNonZero()` | 396 | summary>CurlNoiseForceModule 对静止粒子施加非零速度扰动。</summary> |
| `static void TestSimSpawnerRate()` | 422 | summary>Spawner.Rate + Simulation：发射粒子数符合预期。</summary> |
| `static void TestSimPauseStop()` | 441 | summary>IsPaused 暂停时不更新；IsRunning=false 停止。</summary> |
| `static void TestSimGravityAndCull()` | 458 | summary>Gravity + LifetimeUpdate：粒子受重力下落、生命归零后被淘汰。</summary> |
| `static void TestSimDeathEvents()` | 483 | summary>事件队列：粒子死亡产生 Death 事件。</summary> |
| `static void TestSimFullPipelineColorFade()` | 509 | summary>Spawn+Update+Death 完整管线：颜色渐变贯穿粒子生命周期。</summary> |
| `static void TestSimParticleBudget()` | 552 | summary>FrameBudgetManager 粒子预算：MaxActiveParticles 满时不超发。</summary> |
| `static void TestSimTotalSpawned()` | 566 | summary>TotalSpawned 累计统计正确。</summary> |

### 源文件 `YamaEngine.Tests/FormationTests.cs`

该文件 233 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.FormationTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/FormationTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestLineSymmetryAndSpacing()` | 29 |  |
| `static void TestColumnAlongNegativeZ()` | 43 |  |
| `static void TestVSymmetry()` | 55 |  |
| `static void TestCircleRadiusAndAngle()` | 71 |  |
| `static void TestDiamondLayers()` | 92 |  |
| `static void TestGenerateSlotsZero()` | 105 |  |
| `static void TestAssignNearest()` | 112 |  |
| `static void TestAssignFixedOrder()` | 133 |  |
| `static void TestAssignPriority()` | 155 |  |
| `static void TestAssignRoleBased()` | 177 |  |
| `static void TestGetAgentTargetPositionWithRotation()` | 203 |  |
| `static void TestGetAgentTargetPositionUnregistered()` | 226 |  |

### 源文件 `YamaEngine.Tests/FoundationalDepthTests.cs`

该文件 238 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Core`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.FoundationalDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/FoundationalDepthTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestBinarySerializerWriteOverflowThrows()` | 16 |  |
| `static void TestBinarySerializerReadUnderflowThrows()` | 33 |  |
| `static void TestBinarySerializerCorruptLengthPrefixThrows()` | 52 |  |
| `static void TestBinarySerializerUnknownTypeTagThrows()` | 70 |  |
| `static void TestBinarySerializerRoundTripStillWorks()` | 88 |  |
| `static void TestRingBufferZeroCapacityRejected()` | 106 |  |
| `static void TestRingBufferDequeueEmptyThrows()` | 115 |  |
| `static void TestSparseSetNegativeIdRejected()` | 125 |  |
| `static void TestTokenListGenerationInvalidatesStaleToken()` | 135 |  |
| `static void TestAngleBetweenZeroVectorSafe()` | 149 |  |
| `static void TestDistanceToSegmentDegenerateSegment()` | 156 |  |
| `static void TestComputeAABBEmptyThrows()` | 164 |  |
| `static void TestPointInTriangleDegenerate()` | 173 |  |
| `static void TestYamaRandomZeroSeedNonDegenerate()` | 183 |  |
| `static void TestHalfPrecisionUnderflowSafe()` | 193 |  |
| `static void TestTimeManagerNegativeTimeoutRejected()` | 200 |  |
| `static void TestTimeManagerNonPositiveIntervalRejected()` | 210 |  |
| `static void TestTimeManagerFrameCountNoDoubleIncrement()` | 220 |  |
| `static void TestYamaRandomNextNonPositiveRejected()` | 229 |  |

### 源文件 `YamaEngine.Tests/FrustumCullingTests.cs`

该文件 107 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.FrustumCullingTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/FrustumCullingTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestFrustumExtractsSixNormalizedPlanes()` | 26 |  |
| `static void TestFrustumIntersectsTriState()` | 40 |  |
| `static void TestOrthographicFrustumTriState()` | 63 |  |
| `static void TestGPUCullingSystemAccumulatesVisibleAndCulled()` | 80 |  |

### 源文件 `YamaEngine.Tests/FullBodyIKTests.cs`

该文件 172 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `YamaEngine.Animation.FullBodyIKSystem`, `YamaEngine.Skinning`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.FullBodyIKTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/FullBodyIKTests.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>Full Body IK / 脚部锁定 / 脚部放置验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestFullBodyIKReachesTarget()` | 22 | summary>FBIK：腿链到达端到端目标。</summary> |
| `static void TestFullBodyIKPriorityOrdering()` | 48 | summary>FBIK：优先级——高优先级链的末端更接近其目标。</summary> |
| `static void TestFootLockHoldsPosition()` | 78 | summary>脚部锁定：锁定区间内保持世界位置。</summary> |
| `static void TestFootLockUnlockReleases()` | 113 | summary>脚部锁定：非锁定区间释放（脚部自由）。</summary> |
| `static void TestFootPlacementGeneratesAlternatingTargets()` | 137 | summary>脚部放置：双足交替目标点。</summary> |
| `static void TestFootPlacementAdvancesPhase()` | 160 | summary>脚部放置：步态相位推进。</summary> |

### 源文件 `YamaEngine.Tests/GIDepthTests.cs`

该文件 156 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.GIDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/GIDepthTests.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSH9BasisConstants()` | 24 | summary>SH9 基函数：Y00 恒为 0.282095（归一化常数）；Z+ 方向 Y10 分量最大。</summary> |
| `static void TestSH4BasisCount()` | 35 | summary>SH4 基函数共 4 个。</summary> |
| `static void TestUniformIrradianceReconstruction()` | 42 | summary>均匀环境光：全方向投影 → 归一化 → 任意法线重建辐照度均相等。</summary> |
| `static void TestDirectionalIrradiance()` | 59 | summary>方向性环境光：Z+ 强光照 → Z+ 法线辐照度 > X+ 法线。</summary> |
| `static void TestGIProbeAccumulateQuery()` | 79 | summary>GIProbe 访问器：Accumulate → NormalizeSH → QueryIrradiance。</summary> |
| `static void TestProbeGridConstruction()` | 97 | summary>ProbeGrid 构造：分辨率/ProbeCount/Extent。</summary> |
| `static void TestProbeGridSampleClamped()` | 106 | summary>SampleIrradianceTrilinear：网格外位置回退到边界探针，不崩溃。</summary> |
| `static void TestProbeGridCullEmbedded()` | 126 | summary>CullEmbeddedProbes：实体内部探针被剔除，外部保留。</summary> |
| `static void TestProbeBlendingWallVisibility()` | 143 | summary>ProbeBlending 穿墙可见性：设置墙两侧不可见后影响混合。</summary> |

### 源文件 `YamaEngine.Tests/GameFrameworkWiringTests.cs`

该文件 111 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `YamaEngine.AI`, `YamaEngine.Gameplay`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.GameFrameworkWiringTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/GameFrameworkWiringTests.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>GameFramework (体系 B) 与 GameplayWorld (体系 A) 接线验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BeginPlayCount` | 22 |  |
| `int TickCount` | 23 |  |
| `int EndPlayCount` | 24 |  |
| `override void OnBeginPlay()` | 26 |  |
| `override void OnTick(float deltaTime)` | 27 |  |
| `override void OnEndPlay()` | 28 |  |
| `int TickCount` | 34 |  |
| `override void OnTick(float deltaTime)` | 36 |  |
| `static void TestGameFrameworkActorTicksInWorld()` | 44 | summary>体系 B Actor 注册进世界应被 BeginPlay + 逐帧 Tick + EndPlay。</summary> |
| `static void TestAIControllerTickAIDrivenByWorld()` | 63 | summary>AIController 经世界逐帧驱动 TickAI (AI 闭环通电)。</summary> |
| `static void TestAIControllerPerceptionDrivesStateMachine()` | 83 | summary>世界驱动的感知刺激应驱动状态机 Idle→Alert→Chase→Attack (端到端)。</summary> |

### 源文件 `YamaEngine.Tests/GameplayTests.cs`

该文件 117 行；下列 1 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.Gameplay`, `YamaEngine.Input`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.GameplayTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/GameplayTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestGameplayActorLifecycleAndComponentTick()` | 14 |  |
| `static void TestPlayerControllerPossessesPawnAndDrivesMovement()` | 45 |  |
| `static void TestGameplayWorldSpawnsDefaultPlayerAndScoresMatch()` | 72 |  |
| `static void TestGameplayWorldDestroysActorAndStopsTicking()` | 101 |  |

### 源文件 `YamaEngine.Tests/GapAuditTests.cs`

该文件 191 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Linq`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.GapAuditTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/GapAuditTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestIblShadersValid()` | 16 |  |
| `static void TestAtmosphereShadersValid()` | 35 |  |
| `static void TestAdditionalEffectShadersValid()` | 49 |  |
| `static void TestAllFeaturePlanIncludesNewPasses()` | 70 |  |
| `static void TestDefaultPlanExcludesOptionalPasses()` | 91 |  |
| `static void TestBridgeStatsDetectNewPasses()` | 107 |  |
| `static void TestGapAuditAllFeaturesHighCoverage()` | 133 |  |
| `static void TestGapAuditIslandDetection()` | 151 |  |
| `static void TestGapAuditPassBridgeMatch()` | 168 |  |
| `static void TestGapAuditSummaryContainsMetrics()` | 182 |  |

### 源文件 `YamaEngine.Tests/GodotResourceLoaderTests.cs`

该文件 263 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.GodotResourceLoaderTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/GodotResourceLoaderTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Dictionary<string, string> Files = new(StringComparer.OrdinalIgnoreCase)` | 30 |  |
| `bool Exists(string path)` | 31 |  |
| `Resource Load(string path, GodotResourceLoader loader)` | 32 |  |
| `bool Exists(string path)` | 41 |  |
| `Resource Load(string path, GodotResourceLoader loader)` | 42 |  |
| `static void TestResourceRefCount()` | 53 |  |
| `static void TestResourceType()` | 66 |  |
| `static void TestLoadCreatesAndCaches()` | 73 |  |
| `static void TestLoadCacheHit()` | 87 |  |
| `static void TestLoadMissing()` | 100 |  |
| `static void TestUnload()` | 108 |  |
| `static void TestUnloadNotCached()` | 122 |  |
| `static void TestClearCache()` | 130 |  |
| `static void TestIgnoreCache()` | 144 |  |
| `static void TestDependencyLoad()` | 158 |  |
| `static void TestThreadedLoadFlow()` | 170 |  |
| `static void TestThreadedLoadFailed()` | 190 |  |
| `static void TestThreadedLoadCaches()` | 203 |  |
| `static void TestThreadedRequestDedup()` | 217 |  |
| `static void TestThreadedGetStatusUnknown()` | 228 |  |
| `static void TestClearThreadedTasks()` | 235 |  |
| `static void TestCacheCount()` | 248 |  |

### 源文件 `YamaEngine.Tests/GpuPipelineTests.cs`

该文件 202 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Linq`, `YamaEngine.RHI`, `YamaEngine.Rendering`, `YamaEngine.Vulkan`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.GpuPipelineTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/GpuPipelineTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestGbufferShadersValidAndMrt8()` | 18 |  |
| `static void TestDeferredLightingShaderValid()` | 32 |  |
| `static void TestPostProcessStackShadersValid()` | 44 |  |
| `static void TestFramePlanBuildsGbufferMrt8()` | 62 |  |
| `static void TestFramePlanPassOrder()` | 77 |  |
| `static void TestFramePlanRespectsFeatureFlags()` | 107 |  |
| `static void TestBuildPipelineDescsProduceRhiDescs()` | 130 |  |
| `static void TestGpuShaderCompilerDeterministic()` | 156 |  |
| `static void TestGpuShaderCompilerRejectsEmpty()` | 181 |  |
| `static void TestGpuPipelineBridgeExecutesPasses()` | 189 |  |

### 源文件 `YamaEngine.Tests/HostSessionTests.cs`

该文件 191 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.IO`, `System.Text.Json`, `YamaEngine.Editor.CodeOss`

#### `YamaEngine.Tests.HostSessionTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/HostSessionTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第二十九轮回归（8 项）：单一宿主会话编排器。 / 覆盖确定性状态机、非法转移 fail-closed、三通道统一分发、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR29StartCreatesThreeChannelsAndRuns()` | 40 |  |
| `static void TestR29IllegalTransitionIsFailClosed()` | 54 |  |
| `static void TestR29TickDispatchesDapInspectorCameraInPriority()` | 73 |  |
| `static void TestR29PausedFreezesDispatchButObservable()` | 104 |  |
| `static void TestR29StopAndResetLifecycle()` | 121 |  |
| `static void TestR29SnapshotRestoreIsBitExact()` | 133 |  |
| `static void TestR29FactoryRejectsEmptyEndpointAndIsDeterministic()` | 158 |  |
| `static void TestR29HostResponsesAreWellFormed()` | 172 |  |

### 源文件 `YamaEngine.Tests/IKTests.cs`

该文件 274 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Animation`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.IKTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/IKTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestFABRIKReachableTarget()` | 25 |  |
| `static void TestFABRIKUnreachableStretch()` | 49 |  |
| `static void TestFABRIKAlreadyAtTarget()` | 71 |  |
| `static void TestTwoBoneIKReachablePoleY()` | 85 |  |
| `static void TestTwoBoneIKUnreachableClamps()` | 110 |  |
| `static void TestTwoBoneIKTargetAtRootFolds()` | 126 |  |
| `static void TestCCDReachableConverges()` | 143 |  |
| `static void TestCCDUnreachableStretch()` | 164 |  |
| `static void TestFABRIKFourJointPreservesAllLengths()` | 180 |  |
| `static void TestFABRIKAndCCDBothConvergeSameTarget()` | 200 |  |
| `static void TestSpringIKHighStiffnessMovesTowardTarget()` | 220 |  |
| `static void TestSpringIKZeroStiffnessChainStays()` | 247 |  |
| `static void TestSpringIKConvergenceFlag()` | 263 |  |

### 源文件 `YamaEngine.Tests/ImporterDepthTests.cs`

该文件 509 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.IO`, `System.Numerics`, `System.Text`, `YamaEngine.Assets.Importers`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.ImporterDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/ImporterDepthTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 未受信二进制导入器的深度防御测试。 / 验证损坏长度前缀/元素计数不会导致 OOM、IndexOutOfRange 或静默截断，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestFbxArrayLengthPrefixTooLargeThrows()` | 68 |  |
| `static void TestFbxRawLengthPrefixTooLargeThrows()` | 95 |  |
| `static void TestPlyHugeElementCountThrows()` | 158 |  |
| `static void TestPlyHugeFaceIndexCountThrows()` | 181 |  |
| `static void TestPlyTruncatedBinaryThrows()` | 215 |  |
| `static void TestGltfExternalBufferPathTraversalRejected()` | 247 | summary> |
| `static void TestGltfDataUriAccepted()` | 271 | summary>合法的 data: URI 与同目录相对路径应正常工作。</summary> |
| `static void TestNavMeshDeserializeHugeVertexCountThrows()` | 312 | summary> |
| `static void TestNavMeshDeserializeVertexCountExceedsDataThrows()` | 332 | summary> |
| `static void TestNavMeshDetailMeshSampleHeight()` | 354 | summary> |
| `static void TestNavMeshDetailMeshSlopeInterpolation()` | 405 | summary> |
| `static void TestPngChunkLengthExceedsFileThrows()` | 456 | summary> |
| `static void TestPngIhdrDimensionOverflowThrows()` | 483 | summary> |

### 源文件 `YamaEngine.Tests/InputTests.cs`

该文件 249 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Input.Enhanced`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.InputTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/InputTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestDeadZoneInnerRemapsAndZeroes()` | 22 |  |
| `static void TestDeadZoneRadialVector2()` | 41 |  |
| `static void TestScaleModifierUniformAndPerAxis()` | 60 |  |
| `static void TestInvertModifierComponents()` | 77 |  |
| `static void TestClampModifierBounds()` | 89 |  |
| `static void TestCurveModifierGamma()` | 102 |  |
| `static void TestStepModifierQuantizes()` | 111 |  |
| `static void TestSwizzleModifierReorders()` | 122 |  |
| `static void TestSmoothModifierEMAConverges()` | 131 |  |
| `static void TestModifierPipelineChainsInOrder()` | 146 |  |
| `static void TestHoldModifierGatesByHoldTime()` | 163 |  |
| `static void TestTapModifierShortPressOnly()` | 174 |  |
| `static void TestPressTriggerRequiresStartedState()` | 185 |  |
| `static void TestReleaseTriggerNoPriorPressReturnsNone()` | 200 |  |
| `static void TestTapTriggerNoPriorPressDoesNotFire()` | 215 |  |
| `static void TestSlowTapTriggerRequiresMinHoldTime()` | 230 |  |
| `static void TestTriggerStateEnumValues()` | 241 |  |

### 源文件 `YamaEngine.Tests/JobsTests.cs`

该文件 172 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Threading`, `YamaEngine.Runtime`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.JobsTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/JobsTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestParallelForCoversAllIndicesWithRemainder()` | 16 |  |
| `static void TestScheduleDependencyOrdering()` | 42 |  |
| `static void TestCombineHandleWaitsAllPrerequisites()` | 69 |  |
| `static void TestSingleJobCompleteSemantics()` | 110 |  |
| `static void TestFlushDrainsPendingJobs()` | 125 |  |
| `static void TestParallelForBatchSizeOneEachIndexSeparate()` | 142 |  |
| `LambdaIJob(Action action)` | 168 |  |
| `void Execute()` | 169 |  |

### 源文件 `YamaEngine.Tests/KinematicBody2DTests.cs`

该文件 247 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.KinematicBody2DTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/KinematicBody2DTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestFreeMove()` | 36 |  |
| `static void TestLandsOnFloor()` | 55 |  |
| `static void TestHitsWall()` | 85 |  |
| `static void TestHitsCeiling()` | 113 |  |
| `static void TestSlideAlongWall()` | 139 |  |
| `static void TestCollisionMaskFilter()` | 165 |  |
| `static void TestCollisionMaskHit()` | 192 |  |
| `static void TestNoShapePassesThrough()` | 217 |  |
| `static void TestFloorNormalDefault()` | 240 |  |

### 源文件 `YamaEngine.Tests/KnownLimitations.cs`

该文件 64 行；下列 2 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Linq`

#### `YamaEngine.Tests.KnownLimitations`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/KnownLimitations.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 已知限制看板（2026-11-25 云端 CI 实测基线，第九轮：3 条 → 0 条，全部收敛）。 / 1. 只登记「自研实现与第三方参考工具的一致性」尚未达标的验证用例；

#### `YamaEngine.Tests.Gap`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/KnownLimitations.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 25 |  |
| `string TestCase` | 26 |  |
| `string Measured` | 27 |  |
| `string Target` | 28 |  |
| `string FixPath` | 29 |  |
| `string EvidenceRun` | 30 |  |
| `static IReadOnlyList<Gap> Gaps` | 45 |  |
| `static int Count` | 46 |  |
| `static bool IsSkipped(string? typeName, string methodName)` | 48 |  |
| `static bool AllEntriesWellFormed()` | 54 |  |

### 源文件 `YamaEngine.Tests/LLMIntelligenceDepthTests.cs`

该文件 521 行；下列 1 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.LLMIntelligenceDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/LLMIntelligenceDepthTests.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：51
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / LLM 智能系统深度测试。覆盖对话上下文/token 估计/SSE 解析/本地规则回退 / LLM→行为树转换/NPC 对话情感/任务生成器/GameMasterAI DDA。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestLLMPlatformValues()` | 26 |  |
| `static void TestLLMRoleValues()` | 36 |  |
| `static void TestConfigDefaults()` | 46 |  |
| `static void TestConfigCtor()` | 61 |  |
| `static void TestMessageRoleName()` | 71 |  |
| `static void TestMessageDefaults()` | 79 |  |
| `static void TestUsageTotalTokens()` | 90 |  |
| `static void TestResponseDefaultsAndToString()` | 96 |  |
| `static void TestConversationAppend()` | 106 |  |
| `static void TestConversationSetSystem()` | 115 |  |
| `static void TestConversationTruncateKeepsSystem()` | 128 |  |
| `static void TestConversationTruncateDropsOld()` | 143 |  |
| `static void TestConversationClear()` | 154 |  |
| `static void TestConversationId()` | 164 |  |
| `static void TestTokenEstimatorEmpty()` | 173 |  |
| `static void TestTokenEstimatorEnglish()` | 179 |  |
| `static void TestTokenEstimatorChinese()` | 186 |  |
| `static void TestTokenEstimatorMinOne()` | 193 |  |
| `static void TestFamilyForPlatforms()` | 199 |  |
| `static void TestSSEParserBasic()` | 210 |  |
| `static void TestSSEParserWithEventType()` | 222 |  |
| `static void TestSSEParserMultilineData()` | 233 |  |
| `static void TestSSEParserEmptyStream()` | 244 |  |
| `static void TestLocalRuleKnownKeyword()` | 254 |  |
| `static void TestLocalRuleFallback()` | 261 |  |
| `static void TestLocalRuleEmptyInput()` | 268 |  |
| `static void TestLocalRuleAddRule()` | 275 |  |
| `static void TestBehaviorNodeDefaults()` | 285 |  |
| `static void TestParseSpecValid()` | 294 |  |
| `static void TestParseSpecInvalid()` | 306 |  |
| `static void TestParseSpecEmpty()` | 312 |  |
| `static void TestBuildTree()` | 319 |  |
| `static void TestBuildBehaviorPrompt()` | 329 |  |
| `static void TestPersonaDefaults()` | 338 |  |
| `static void TestMemoryEntryDefaults()` | 347 |  |
| `static void TestEmotionMoodLabel()` | 355 |  |
| `static void TestEmotionApplyClamp()` | 369 |  |
| `static void TestEmotionApplyNormal()` | 379 |  |
| `static void TestQuestParseValid()` | 390 |  |
| `static void TestQuestParseInvalid()` | 403 |  |
| `static void TestQuestRuleGenerateDifficulty1()` | 409 |  |
| `static void TestQuestRuleGenerateDifficulty5()` | 419 |  |
| `static void TestQuestSpecDefaults()` | 428 |  |
| `static void TestGMAIDefaults()` | 439 |  |
| `static void TestGMAIEnemyStatMultiplier()` | 448 |  |
| `static void TestGMAIObserveHighPerformance()` | 459 |  |
| `static void TestGMAIObserveLowPerformance()` | 472 |  |
| `static void TestGMAIObserveAdaptsGradually()` | 484 |  |
| `static void TestGMAIHistoryWindow()` | 494 |  |
| `static void TestPlayerSnapshotDefaults()` | 505 |  |
| `static void TestGameEventDefaults()` | 513 |  |

### 源文件 `YamaEngine.Tests/LODDepthTests.cs`

该文件 255 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Processing`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.LODDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/LODDepthTests.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestQEMatrixPlaneZeroError()` | 81 | summary>QEMatrix 从平面构建后计算误差为 0（点在平面上）。</summary> |
| `static void TestQEMatrixOffPlaneError()` | 92 | summary>QEMatrix 平面外点误差为距离平方。</summary> |
| `static void TestSimplifierReducesTriangles()` | 103 | summary>QEMeshSimplifier.Simplify 减少三角形数到目标。</summary> |
| `static void TestLODChainDefault5Levels()` | 119 | summary>LODChainGenerator 默认生成 5 级 LOD。</summary> |
| `static void TestScreenSizeThresholdsMonotonicDecrease()` | 137 | summary>ComputeScreenSizeThresholds 阈值单调递减。</summary> |
| `static void TestLODControllerCoverageSelection()` | 155 | summary>LODSwitchController：高覆盖率选 LOD0，低覆盖率选高 LOD。</summary> |
| `static void TestLODControllerHysteresisNoFlicker()` | 173 | summary>Hysteresis 防闪烁：切换后小幅波动（±5%）不回切。</summary> |
| `static void TestLODControllerGroupSync()` | 201 | summary>UpdateGroupLOD：所有 Mesh 同步到同一 LOD 级别。</summary> |
| `static void TestLODControllerCrossFadeTransition()` | 233 | summary>CrossFade 过渡：切换后 CrossFadeProgress 逐渐递增。</summary> |

### 源文件 `YamaEngine.Tests/Light2DDepthTests.cs`

该文件 412 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Cel2D`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.Light2DDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/Light2DDepthTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestDirectionalNoNormal()` | 20 |  |
| `static void TestDirectionalLambert()` | 39 |  |
| `static void TestPointDistanceFalloff()` | 81 |  |
| `static void TestPointNearZeroDistance()` | 119 |  |
| `static void TestAreaAABBFalloff()` | 137 |  |
| `static void TestAreaRotation()` | 167 |  |
| `static void TestDisabledLight()` | 199 |  |
| `static void TestZeroIntensity()` | 215 |  |
| `static void TestCloneIsolation()` | 231 |  |
| `static void TestRigAddRemoveClear()` | 263 |  |
| `static void TestRigEvaluateShading()` | 284 |  |
| `static void TestRigShadingStack()` | 323 |  |
| `static void TestRigColorSingleDominant()` | 337 |  |
| `static void TestRigColorNoLight()` | 361 |  |
| `static void TestRigColorMultiLight()` | 379 |  |

### 源文件 `YamaEngine.Tests/MassCrowdDepthTests.cs`

该文件 604 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.AI`, `YamaEngine.Physics`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.MassCrowdDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/MassCrowdDepthTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：45
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / Mass Crowd 群体行为系统深度测试。对齐 UE5 Mass Entity + Mass Crowd。 / 覆盖：SOA Chunk / EntityManager / 行为处理器 / RVO 避障 / 编队 / 生成器。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAgentStateValues()` | 28 |  |
| `static void TestBehaviorTypeValues()` | 36 |  |
| `static void TestLodValues()` | 47 |  |
| `static void TestFormationTypeValues()` | 54 |  |
| `static void TestChunkCapacity()` | 66 |  |
| `static void TestChunkAddRemove()` | 71 |  |
| `static void TestChunkFill()` | 84 |  |
| `static void TestChunkAgentView()` | 93 |  |
| `static void TestManagerAllocateDefaults()` | 112 |  |
| `static void TestManagerAllocateCustom()` | 129 |  |
| `static void TestManagerBatchAllocate()` | 138 |  |
| `static void TestManagerFree()` | 146 |  |
| `static void TestManagerHasAgent()` | 156 |  |
| `static void TestManagerGetInvalidAgent()` | 164 |  |
| `static void TestManagerReserve()` | 171 |  |
| `static void TestManagerSetPath()` | 180 |  |
| `static void TestManagerPatrolLoop()` | 193 |  |
| `static void TestManagerForEachChunk()` | 204 |  |
| `static void TestManagerGetAgentIdByLocation()` | 214 |  |
| `static void TestManagerClear()` | 226 |  |
| `static void TestSteerTowardsAligned()` | 238 |  |
| `static void TestSteerTowards90Deg()` | 246 |  |
| `static void TestSteerTowardsZeroDir()` | 254 |  |
| `static void TestSeekBehaviorMovesTowardTarget()` | 263 |  |
| `static void TestFleeBehaviorMovesAway()` | 290 |  |
| `static void TestWanderBehaviorProducesVelocity()` | 313 |  |
| `static void TestPatrolBehaviorNoLoop()` | 335 |  |
| `static void TestPatrolBehaviorWithLoop()` | 355 |  |
| `static void TestRVO_NoNeighbors()` | 383 |  |
| `static void TestRVO_HeadOnAvoidance()` | 393 |  |
| `static void TestRVO_ClampToMaxSpeed()` | 408 |  |
| `static void TestRVO_TwoNeighbors()` | 417 |  |
| `static void TestFormationCreateGroup()` | 432 |  |
| `static void TestFormationAddMember()` | 442 |  |
| `static void TestFormationOffsetCircle()` | 454 |  |
| `static void TestFormationOffsetColumn()` | 465 |  |
| `static void TestFormationOffsetLine()` | 475 |  |
| `static void TestFormationOffsetNone()` | 486 |  |
| `static void TestFormationUpdateGroups()` | 494 |  |
| `static void TestSpawnerSpawnAt()` | 521 |  |
| `static void TestSpawnerDespawn()` | 532 |  |
| `static void TestSpawnerDespawnUnknown()` | 544 |  |
| `static void TestGroupDefaults()` | 555 |  |
| `static void TestConfigDefaults()` | 567 |  |
| `static void TestIntegrationMultipleSeekAgents()` | 577 |  |

### 源文件 `YamaEngine.Tests/MaterialTests.cs`

该文件 92 行；下列 1 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.Materials`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.MaterialTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/MaterialTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestPbrMaterialSaveLoadAndMeta(string tempRoot)` | 14 |  |
| `static void TestMaterialGraphEvaluatesPbrPreviewAndRoundtrips(string tempRoot)` | 41 |  |
| `static void TestMaterialGraphDetectsCyclesAndMissingMaster()` | 76 |  |

### 源文件 `YamaEngine.Tests/MecanimDepthTests.cs`

该文件 401 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `YamaEngine.Animation`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.MecanimDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/MecanimDepthTests.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestParameterFactories()` | 42 | summary>参数工厂方法：Bool/Float/Int/Trigger 类型与初值。</summary> |
| `static void TestTriggerSetConsume()` | 62 | summary>Trigger Set/Consume：Set 激活，Consume 复位，IsTriggerActive 语义。</summary> |
| `static void TestStateMachineParameterSetters()` | 78 | summary>状态机 SetTrigger/SetFloat/SetBool/SetInt 代理。</summary> |
| `static void TestFloatConditionOperators()` | 102 | summary>Float 条件：Greater/GreaterEqual/Less/LessEqual/Equals。</summary> |
| `static void TestIntConditionOperators()` | 117 | summary>Int 条件：Equals/Greater/Less 等。</summary> |
| `static void TestBoolConditionOperators()` | 127 | summary>Bool 条件：IsTrue/IsFalse/Equals。</summary> |
| `static void TestTriggerCondition()` | 140 | summary>Trigger 条件：仅当活跃时满足。</summary> |
| `static void TestMultiConditionAND()` | 153 | summary>多条件 AND：全部满足才触发。</summary> |
| `static void TestInstantTransition()` | 174 | summary>Instant 转移：条件满足立即切换，无过渡过程。</summary> |
| `static void TestCrossfadeTransitionProgress()` | 193 | summary>Crossfade 转移：进度 0→1，完成后切换。</summary> |
| `static void TestTransitionAlphaLinear()` | 217 | summary>混合 alpha：线性曲线下进度=alpha。</summary> |
| `static void TestBlendCurves()` | 235 | summary>BlendCurve 求值：Linear/EaseIn/EaseOut/EaseInOut。</summary> |
| `static void TestExitTimeGate()` | 261 | summary>ExitTime：归一化时间未达门槛不触发。</summary> |
| `static void TestTriggerAutoConsume()` | 277 | summary>Trigger 自动消耗：转移触发后 Trigger 复位。</summary> |
| `static void TestStateLifecycleCallbacks()` | 295 | summary>状态生命周期回调：OnEnter/OnExit 触发。</summary> |
| `static void TestTransitionNoInterrupt()` | 315 | summary>CanInterrupt=false：过渡进行中不被新条件打断。</summary> |
| `static void TestGlobalConduitBlocks()` | 337 | summary>Conduit 全局守卫：守卫 false 时阻止所有转移。</summary> |
| `static void TestForceTransition()` | 360 | summary>ForceTransition：忽略条件强制切换。</summary> |
| `static void TestInitialStateIndex()` | 371 | summary>初始状态：Initialize 进入 InitialStateIndex。</summary> |
| `static void TestStateMachineReset()` | 381 | summary>Reset：回到初始状态，清空过渡。</summary> |

### 源文件 `YamaEngine.Tests/MeshTests.cs`

该文件 129 行；下列 1 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.Modeling`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.MeshTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/MeshTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestEditableMeshCubeSaveLoadRoundtrip(string tempRoot)` | 14 |  |
| `static void TestMeshEditExtrudeFaceCreatesCapAndSideWalls()` | 39 |  |
| `static void TestMeshEditInsetFaceShrinksRingTowardsCentroid()` | 59 |  |
| `static void TestMeshEditBevelEdgeChamfersTriangle()` | 78 |  |
| `static void TestMeshEditLoopCutSplitsSharedEdge()` | 93 |  |
| `static void TestUvUnwrapperPlanarBoxAndSphericalProjection()` | 112 |  |

### 源文件 `YamaEngine.Tests/MicroClusterVisibilityTests.cs`

该文件 269 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `YamaEngine.MicroCluster`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.MicroClusterVisibilityTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/MicroClusterVisibilityTests.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>MicroCluster 可见性系统验证套件（对齐 UE4.7 Nanite/MicroCluster 可见性缓冲）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestFrustumCullingSelectsVisibleClusters()` | 49 | summary>视锥剔除: 视锥内聚类可见, 视锥外/背后聚类被剔除。</summary> |
| `static void TestLodSelectsParentWhenProjectedSmall()` | 66 | summary>LOD 选择: 远距离小子聚类回退父聚类, 近距离选自身。</summary> |
| `static void TestBeginFrameResetsState()` | 93 | summary>帧生命周期: BeginFrame 清空上一帧可见性并递增 FrameIndex。</summary> |
| `static void TestPopulateCullResultFillsIds()` | 109 | summary>PopulateCullResult: 填入正确的聚类 ID。</summary> |
| `static void TestStreamingOutMakesClusterInvisible()` | 124 | summary>流式加载: HandleStreamingRequest 卸载后即使视锥内也不可见。</summary> |
| `static void TestRegisterRemoveClearClusters()` | 145 | summary>聚类注册/移除/清空: 自动分配 ID / RemoveCluster / ClearClusters。</summary> |
| `static void TestEndToEndCullPipeline()` | 168 | summary>端到端剔除管线: 注册多聚类 → 剔除 → 验证可见集 + 剔除计数。</summary> |
| `static void TestAutoIdSkipsExplicitIds()` | 198 | summary>自动分配的 ID 不得撞上已显式注册的小 ID 并覆盖字典。</summary> |
| `static void TestAutoIdAfterHighExplicitId()` | 214 | summary>显式大 ID 之后连续自动分配，均不得冲突。</summary> |
| `static void TestDuplicateExplicitIdGetsUniqueId()` | 233 | summary>重复显式 ID 应被重新分配，且不得覆盖先注册者。</summary> |
| `static void TestRemoveClusterClearsVisibleState()` | 249 | summary>移除当前帧可见的聚类后，可见集合与剔除结果必须同步收敛。</summary> |

### 源文件 `YamaEngine.Tests/MontageNotifyTests.cs`

该文件 211 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `YamaEngine.Animation`, `YamaEngine.Animation.Montage`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.MontageNotifyTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/MontageNotifyTests.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>蒙太奇通知系统 + 分层验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAnimNotifyFiresOnceAtTime()` | 22 | summary>瞬时通知在 TriggerTime 触发一次且不重复。</summary> |
| `static void TestAnimNotifyStateBeginEnd()` | 44 | summary>持续通知进入区间 Begin、离开 End。</summary> |
| `static void TestMontageNotifyTrackMultipleTracks()` | 68 | summary>多轨道并行，各自通知独立触发。</summary> |
| `static void TestMontageLayerBlendWeights()` | 89 | summary>蒙太奇分层：上层蒙版覆盖 + 权重合成。</summary> |
| `static void TestMontageLayerAddRemove()` | 123 | summary>蒙太奇分层：添加/移除/设置权重/获取层。</summary> |
| `static void TestNotifyLogCapturesEvents()` | 143 | summary>通知事件日志记录 Fire/Begin/End。</summary> |
| `int FireCount` | 171 |  |
| `override void Fire(YamaEngine.Animation.Montage.AnimNotifyContext ctx)` | 172 |  |
| `int BeginCount` | 177 |  |
| `int EndCount` | 178 |  |
| `override void Begin(YamaEngine.Animation.Montage.AnimNotifyContext ctx)` | 179 |  |
| `override void End(YamaEngine.Animation.Montage.AnimNotifyContext ctx)` | 180 |  |

### 源文件 `YamaEngine.Tests/MovieRenderAndPngTests.cs`

该文件 415 行；下列 1 个类型声明。
文件级 using（8）：`System`, `System.IO`, `System.Linq`, `System.Reflection`, `YamaEngine.Animation`, `YamaEngine.Core`, `YamaEngine.RHI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.MovieRenderAndPngTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/MovieRenderAndPngTests.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 电影渲染队列（MovieRenderQueueSystem）与 PNG 编解码器的 CPU 可测测试。 / 覆盖：帧范围计算、进度/耗时估算、优先级队列排序、编码器工厂选型、PNG 字节结构。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestReadbackOnCompletedRegistersOneShot()` | 20 |  |
| `static void TestReadbackOnCompletedValidatesArgs()` | 29 |  |
| `static void TestReadbackResultToString()` | 38 |  |
| `static void TestReadbackStatsResetAndAccumulate()` | 47 |  |
| `static void TestFrameRangeCountInclusive()` | 60 |  |
| `static void TestFrameRangeSingleFrame()` | 66 |  |
| `static void TestFrameRangeReversedClampsToSingle()` | 72 |  |
| `static void TestFrameRangeFrameToTime()` | 80 |  |
| `static void TestFrameRangeFrameToTimeZeroRate()` | 87 |  |
| `static void TestJobProgressPercentages()` | 96 |  |
| `static void TestJobEstimatedTimeRemaining()` | 112 |  |
| `static void TestJobEstimatedTimeRemainingZeroWhenNotRendering()` | 127 |  |
| `static void TestJobResetRestoresQueued()` | 135 |  |
| `static void TestJobOutputPathCombinesSettingsAndName()` | 149 |  |
| `static void TestQueueEnqueueSortsByPriorityDesc()` | 158 |  |
| `static void TestQueueDequeueMarksCanceled()` | 180 |  |
| `static void TestQueueConcurrencyClampedToAtLeastOne()` | 192 |  |
| `static void TestQueuePauseResume()` | 203 |  |
| `static void TestPngCodecProducesValidSignature()` | 216 |  |
| `static void TestPngCodecIhdrDimensions()` | 225 |  |
| `static void TestPngCodecIhdrCrcValid()` | 237 |  |
| `static void TestPngCodecHasIendChunk()` | 250 |  |
| `static void TestPngCodecRoundtripPixelData()` | 261 |  |
| `static void TestCapturedFrameBytesPerPixel()` | 291 |  |
| `static void TestEncoderSupportedFormats()` | 301 |  |
| `static void TestPngEncoderWritesValidPngToDisk()` | 311 |  |
| `static void TestJpegEncoderWritesSoiEoi()` | 331 |  |
| `static void TestJpegScaleQuantTableQualityClamp()` | 353 |  |

### 源文件 `YamaEngine.Tests/NavMeshBakingRealDepthTests.cs`

该文件 460 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.NavMeshBakingRealDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/NavMeshBakingRealDepthTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：31
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / NavMeshBakingReal 深度测试。覆盖 Recast 烘焙管线的核心数据结构、纯数学函数、 / RcContext 日志/计时、NavMeshGeometry 法线与包围盒、端到端 Bake 小场景。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestRcMathConstants()` | 24 |  |
| `static void TestRcMathBasicFuncs()` | 37 |  |
| `static void TestPointInTriangle()` | 58 |  |
| `static void TestPointInTriangleDegenerate()` | 69 |  |
| `static void TestTriArea2D()` | 83 |  |
| `static void TestClosestPtPointSegment()` | 94 |  |
| `static void TestClosestPtPointSegmentDegenerate()` | 115 |  |
| `static void TestCross2D()` | 127 |  |
| `static void TestDot2D()` | 134 |  |
| `static void TestRcContextDefaults()` | 143 |  |
| `static void TestRcContextDisableLog()` | 154 |  |
| `static void TestRcContextLogLevels()` | 161 |  |
| `static void TestRcContextProgress()` | 177 |  |
| `static void TestRcContextStartStopTimer()` | 188 |  |
| `static void TestRcLogLevelValues()` | 201 |  |
| `static void TestGeometryDefaults()` | 211 |  |
| `static void TestGeometryComputeNormalsAndBounds()` | 220 |  |
| `static void TestGeometryComputeBoundsManual()` | 245 |  |
| `static void TestVoxelConfigDefaults()` | 261 |  |
| `static void TestSpanDefaults()` | 282 |  |
| `static void TestSpanHeight()` | 292 |  |
| `static void TestSpanClone()` | 298 |  |
| `static void TestHeightfieldConstruction()` | 310 |  |
| `static void TestHeightfieldIndex()` | 324 |  |
| `static void TestHeightfieldMinDimensions()` | 334 |  |
| `static void TestCompactSpanConnections()` | 343 |  |
| `static void TestCompactSpanMaxConnections()` | 363 |  |
| `static void TestBakerRealConstruction()` | 370 |  |
| `static void TestBakeEmptyGeometry()` | 382 |  |
| `static void TestBakeFlatQuad()` | 409 |  |
| `static void TestBakeResultSetLogAndTimings()` | 446 |  |

### 源文件 `YamaEngine.Tests/NavMeshQueryRealDepthTests.cs`

该文件 514 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.NavMeshQueryRealDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/NavMeshQueryRealDepthTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：39
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / NavMeshQueryReal 深度测试。覆盖 NavMeshHeader / NavMeshPolyRef 位编码 / NavMeshPoly / NavMeshFilter 派生类 / NavMesh Tile CRUD / 二叉堆 / A* 寻路

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestHeaderMagicAndDefaults()` | 68 |  |
| `static void TestPolyRefBitPacking()` | 82 |  |
| `static void TestPolyRefInvalid()` | 91 |  |
| `static void TestPolyRefSaltMask()` | 100 |  |
| `static void TestPolyRefToString()` | 108 |  |
| `static void TestNavMeshPolyDefaults()` | 119 |  |
| `static void TestNavMeshPolyImplicitConversion()` | 129 |  |
| `static void TestFilterDefaults()` | 145 |  |
| `static void TestFilterIsPassableInclude()` | 154 |  |
| `static void TestFilterIsPassableExclude()` | 163 |  |
| `static void TestFilterGetCost()` | 172 |  |
| `static void TestWalkFilter()` | 183 |  |
| `static void TestSwimFilter()` | 193 |  |
| `static void TestJumpFilter()` | 200 |  |
| `static void TestDefaultFilter()` | 207 |  |
| `static void TestNavMeshConstruction()` | 217 |  |
| `static void TestNavMeshAddTileReturnsRef()` | 227 |  |
| `static void TestNavMeshGetTileAt()` | 237 |  |
| `static void TestNavMeshRemoveTile()` | 244 |  |
| `static void TestNavMeshWorldToTile()` | 252 |  |
| `static void TestNavMeshGetPoly()` | 265 |  |
| `static void TestNavMeshGetTileByRef()` | 277 |  |
| `static void TestNavMeshObstacles()` | 286 |  |
| `static void TestNavMeshUpdateTile()` | 297 |  |
| `static void TestFindPathSameRef()` | 311 |  |
| `static void TestFindPathInvalidRef()` | 322 |  |
| `static void TestFindPathLinear()` | 332 |  |
| `static void TestFindPathFiltered()` | 347 |  |
| `static void TestFindNearestPolyHit()` | 365 |  |
| `static void TestPointInPoly()` | 377 |  |
| `static void TestNavPathConstruction()` | 406 |  |
| `static void TestNavPathEmpty()` | 419 |  |
| `static void TestNavPathSinglePoint()` | 426 |  |
| `static void TestNavPathSetPoints()` | 433 |  |
| `static void TestNavPathTypeDefaults()` | 446 |  |
| `static void TestNavMeshObstacleContains()` | 453 |  |
| `static void TestNavMeshObstacleDefaults()` | 470 |  |
| `static void TestNavPathTypeAndStateEnums()` | 481 |  |
| `static void TestNavMeshAreaDefaults()` | 492 |  |

### 源文件 `YamaEngine.Tests/NavMeshQueryTests.cs`

该文件 534 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.AI`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.NavMeshQueryTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/NavMeshQueryTests.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestFindNearestPolyHit()` | 78 |  |
| `static void TestFindNearestPolyMiss()` | 95 |  |
| `static void TestPointInPoly()` | 110 |  |
| `static void TestProjectPoint()` | 125 |  |
| `static void TestRaycastCrossesPoly()` | 139 |  |
| `static void TestRaycastHitsBoundary()` | 160 |  |
| `static void TestMoveAlongSurfaceStopsAtWall()` | 184 |  |
| `static void TestMoveAlongSurfaceReachesTarget()` | 200 |  |
| `static void TestFindPathReachable()` | 216 |  |
| `static void TestFindPathSamePoly()` | 236 |  |
| `static void TestFindPathInvalidRef()` | 251 |  |
| `static void TestPolyRefPacking()` | 264 |  |
| `static void TestFilterDefaults()` | 321 |  |
| `static void TestFilterCustomAreaCost()` | 335 |  |
| `static void TestFilterExcludeFlags()` | 348 |  |
| `static void TestWalkFilter()` | 360 |  |
| `static void TestSwimFilter()` | 370 |  |
| `static void TestHighCostAreaStillReachable()` | 378 |  |
| `static void TestAreaCostAccumulates()` | 395 |  |
| `static void TestDynamicObstacleContainsPoint()` | 409 |  |
| `static void TestDynamicObstacleInactive()` | 427 |  |
| `static void TestDynamicObstacleInfluenceAndCarve()` | 436 |  |
| `static void TestModifierVolumeDisable()` | 448 |  |
| `static void TestModifierVolumeCostOverride()` | 463 |  |
| `static void TestModifierVolumeInactive()` | 477 |  |
| `static void TestTileSaltInvalidatesRefs()` | 488 |  |
| `static void TestOffMeshConnectionData()` | 502 |  |
| `static void TestNavMeshLinkTypes()` | 520 |  |

### 源文件 `YamaEngine.Tests/Navigation2DTests.cs`

该文件 227 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.Navigation2DTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/Navigation2DTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestConstruction()` | 34 |  |
| `static void TestInBounds()` | 44 |  |
| `static void TestSolidToggle()` | 55 |  |
| `static void TestSolidOutOfBounds()` | 65 |  |
| `static void TestStraightPath()` | 73 |  |
| `static void TestSameStartEnd()` | 83 |  |
| `static void TestPathAroundWall()` | 91 |  |
| `static void TestNoPath()` | 107 |  |
| `static void TestSolidStartOrEnd()` | 116 |  |
| `static void TestOutOfBoundsPath()` | 128 |  |
| `static void TestDiagonalCornerBlocked()` | 136 |  |
| `static void TestDiagonalAllowed()` | 150 |  |
| `static void TestPathLength()` | 159 |  |
| `static void TestSimplePathWorldCoords()` | 167 |  |
| `static void TestSimplePathOffset()` | 180 |  |
| `static void TestBatchSolid()` | 190 |  |
| `static void TestMazePathValid()` | 203 |  |
| `static void TestInvalidConstruction()` | 219 |  |

### 源文件 `YamaEngine.Tests/NetworkDepthTests.cs`

该文件 403 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Buffers.Binary`, `System.IO`, `System.Net`, `System.Reflection`, `YamaEngine.Network`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.NetworkDepthTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/NetworkDepthTests.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>网络层防御性深度验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestReadStringLengthPrefixExceedsRemainingThrows()` | 28 | summary>ReadString 声明长度超出剩余字节应抛 InvalidDataException（而非静默返回空串）。</summary> |
| `static void TestReadStringValidRoundTrip()` | 44 | summary>ReadString 合法往返仍应正常工作。</summary> |
| `static void TestReadBytesLengthPrefixExceedsRemainingThrows()` | 53 | summary>ReadBytes 声明长度超出剩余字节应抛 InvalidDataException（而非静默截断）。</summary> |
| `static void TestReadBytesValidRoundTrip()` | 68 | summary>ReadBytes 合法往返仍应正常工作。</summary> |
| `static void TestReadArrayHugeCountClampedNoOom()` | 84 | summary>ReadArray 声明巨值 count 应被钳制到剩余字节数，不触发 OOM。</summary> |
| `static void TestReadListHugeCountClampedNoOom()` | 101 | summary>ReadList 声明巨值 count 应被钳制到剩余字节数，不触发 OOM。</summary> |
| `static void TestReadDictionaryHugeCountClampedNoOom()` | 116 | summary>ReadDictionary 声明巨值 count 应被钳制到剩余字节数，不触发 OOM。</summary> |
| `static void TestReadCollectionNegativeCountReturnsEmpty()` | 132 | summary>负 count 应被钳制为 0，返回空集合。</summary> |
| `static void TestReadBitsPackedValidZero()` | 147 | summary>合法 VarInt (0) 应往返正确。</summary> |
| `static void TestReadBitsPackedOver32BitsThrows()` | 157 | summary>第 5 组 (shift=28) chunk 高位非零 → 编码超 32 位, 应抛 InvalidDataException。</summary> |
| `static void TestReadBitsPackedOver5GroupsThrows()` | 171 | summary>超过 5 组仍标记继续 → 应抛 InvalidDataException（而非静默截断）。</summary> |
| `static void TestUdpFragmentHugeTotalFragmentsDroppedNoOom()` | 189 | summary> |
| `static void TestUdpFragmentSmallValidNotDropped()` | 222 | summary>合法小分片 (totalFragments=1) 应能被正常处理（重组交付或缓冲）。</summary> |
| `static void TestNetworkReaderReadBytesHugeCountThrows()` | 254 | summary>ReadBytes 声明 int.MaxValue 应抛异常而非 OOM（_position+count 溢出绕过检查修复）。</summary> |
| `static void TestNetworkReaderReadByteArrayHugeLengthThrows()` | 270 | summary>ReadByteArray 声明巨值长度应抛异常而非 OOM。</summary> |
| `static void TestNetworkReaderReadBytesValidRoundTrip()` | 283 | summary>合法 ReadBytes 往返仍应正常工作。</summary> |
| `static void TestBitUnpackerReadBytesHugeCountThrows()` | 298 | summary>BitUnpacker.ReadBytes 声明巨值 count 应抛异常而非 OOM。</summary> |
| `static void TestBitUnpackerReadBytesExceedsBufferThrows()` | 308 | summary>BitUnpacker.ReadBytes 声明超剩余 count 应抛异常而非静默截断。</summary> |
| `static void TestRpcDeserializeDecimalBadCountThrows()` | 322 | summary>decimal 参数 count != 4 应抛异常（防 new int[count] OOM）。</summary> |
| `static void TestReadBytesRawExceedsRemainingThrows()` | 342 | summary>ReadBytesRaw 声明长度超剩余应抛 InvalidDataException（而非静默短读）。</summary> |
| `static void TestReadBytesRawValidRoundTrip()` | 352 | summary>ReadBytesRaw 合法长度应精确返回所请求字节。</summary> |
| `static void TestReadRawBytesBadDestinationRangeThrows()` | 364 | summary>ReadRawBytes 目标数组范围非法应抛 ArgumentOutOfRangeException。</summary> |
| `static void TestReadRawBytesExceedsRemainingThrows()` | 375 | summary>ReadRawBytes 声明长度超剩余应抛 InvalidDataException（而非静默短读）。</summary> |
| `static void TestFramingDeclaredPayloadExceedsReceivedReturnsNull()` | 389 | summary>帧头声明负载长度超过实际接收字节应返回 null（不静默截断半个负载）。</summary> |

### 源文件 `YamaEngine.Tests/NetworkSessionManagerTests.cs`

该文件 208 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Net`, `YamaEngine.Network`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.NetworkSessionManagerTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/NetworkSessionManagerTests.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>网络会话管理验证套件（对齐 UE4.7 GameSession / UNetConnection 生命周期）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestConnectedRegistersPlayerAndLobbyState()` | 26 | summary>连接到达: 注册玩家 + Lobby 状态 + OnPlayerJoinedSession。</summary> |
| `static void TestDisconnectCleansUpPlayerAndState()` | 46 | summary>连接断开: 离开房间 + 清理 + 回到 None + OnPlayerLeftSession。</summary> |
| `static void TestCreateSessionHostTransitionsToInRoom()` | 64 | summary>创建会话 (房主): InRoom + RoomId + 房主角色。</summary> |
| `static void TestJoinSessionClientTransitionsToInRoom()` | 77 | summary>加入会话 (客户端): InRoom + RoomId + 成员加入。</summary> |
| `static void TestLeaveRoomReturnsToLobby()` | 93 | summary>离开房间: 回到 Lobby + 清空 RoomId。</summary> |
| `static void TestStartEndGameStateAndEvents()` | 109 | summary>开始/结束游戏: InGame/Lobby 转换 + 事件。</summary> |
| `static void TestInterestGraphObserverLifecycle()` | 131 | summary>兴趣图观察者生命周期: 连接加入, 断开移除 (无运输层也能移除)。</summary> |
| `static void TestFullSessionPipelineEndToEnd()` | 145 | summary>端到端管线: 连接 → 建房 → 入房 → 开始 → 结束 → 离开 → 断开。</summary> |
| `static void TestHeartbeatAndUpdateNoThrow()` | 200 | summary>心跳/更新不抛异常。</summary> |

### 源文件 `YamaEngine.Tests/NetworkTests.cs`

该文件 306 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Network`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.NetworkTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/NetworkTests.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>网络子系统验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestNetworkValueSerializerPrimitiveRoundTrip()` | 36 | summary>基元类型应可往返序列化。</summary> |
| `static void TestNetworkValueSerializerMathRoundTrip()` | 49 | summary>数学类型应可往返序列化。</summary> |
| `static void TestReplicatedPropertyDirtyTracking()` | 70 | summary>SetValue 仅在值变化时置脏。</summary> |
| `static void TestReplicatedPropertyShouldReplicate()` | 87 | summary>ShouldReplicate: 脏 + 条件函数共同决定。</summary> |
| `static void TestReplicatedPropertySerializeRoundTrip()` | 103 | summary>Serialize 后应清脏、更新 LastSyncedValue 并可往返读取。</summary> |
| `float Pos` | 128 |  |
| `float Vel` | 133 |  |
| `static void TestClientPredictorAdvancesState()` | 149 | summary>Predict 应按输入逐步推进状态并应用回调。</summary> |
| `static void TestClientPredictorNoCorrectionOnMatch()` | 169 | summary>服务端状态与预测一致时应确认(不纠正)。</summary> |
| `static void TestClientPredictorCorrectionOnMismatch()` | 181 | summary>服务端状态与预测不一致时应回滚重放并纠正。</summary> |
| `static void TestVarIntRoundTrip()` | 206 | summary>无符号/有符号 VarInt 应可往返 (NetworkWriterReal 位打包)。</summary> |
| `static void TestFloatQuantizationRoundTrip()` | 227 | summary>量化/反量化应保持误差在量化步长内。</summary> |
| `static void TestCrc32KnownVector()` | 256 | summary>CRC32 已知向量校验 (IEEE 802.3)。</summary> |
| `static void TestBitPackRoundTrip()` | 270 | summary>位级打包应可往返。</summary> |
| `static void TestBitReaderSignExtendsSignedInt()` | 290 | summary>位级有符号整数读应做符号扩展 (补码)。</summary> |

### 源文件 `YamaEngine.Tests/NetworkTransportIntegrationTests.cs`

该文件 189 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Net`, `System.Threading`, `YamaEngine.Network`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.NetworkTransportIntegrationTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/NetworkTransportIntegrationTests.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>网络真实传输层（socket）集成验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestUdpLoopbackDeliversRpcToInstance()` | 73 | summary>真实 UDP 回环：客户端 BuildPayload → Send → 服务器 Receive → ReceiveAndExecute 实例方法真实调用。</summary> |
| `static void TestUdpLoopbackDeliversMultiParameter()` | 122 | summary>真实 UDP 回环：多参数（int/float/string）完整投递。</summary> |
| `static void TestUdpLoopbackDeliversStaticRpc()` | 155 | summary>真实 UDP 回环：静态 RPC 方法执行（无需目标实例）。</summary> |

### 源文件 `YamaEngine.Tests/Node2DTests.cs`

该文件 184 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.Node2DTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/Node2DTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestNode2DAddChildEstablishesHierarchy()` | 15 |  |
| `static void TestNode2DSetParentReparents()` | 27 |  |
| `static void TestNode2DGlobalTransformAccumulatesParent()` | 42 |  |
| `static void TestNode2DParentRotationAffectsChild()` | 54 |  |
| `static void TestNode2DSetGlobalPositionInverts()` | 67 |  |
| `static void TestNode2DToGlobalToLocalRoundTrip()` | 83 |  |
| `static void TestNode2DVisibilityPropagates()` | 96 |  |
| `static void TestNode2DSelfHiddenNotVisibleInTree()` | 110 |  |
| `static void TestNode2DZIndexRenderOrder()` | 118 |  |
| `static void TestNode2DHiddenSubtreeExcludedFromRender()` | 145 |  |
| `static void TestNode2DModulateAccumulates()` | 165 |  |

### 源文件 `YamaEngine.Tests/NpcBrainTests.cs`

该文件 778 行；下列 4 个类型声明。
文件级 using（8）：`System`, `System.Linq`, `System.Numerics`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.AI`, `YamaEngine.NPC`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.IntentLLMProvider`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/NpcBrainTests.cs:17`
- 继承/泛型尾缀：`: ILLMProvider`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>离线 mock LLM provider（用于大脑决策测试）：CompleteAsync 返回可配置 JSON。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LLMPlatform Platform` | 19 |  |
| `string CompleteReply` | 20 |  |
| `string? LastPrompt` | 21 |  |
| `Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | 23 |  |
| `Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | 26 |  |
| `Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | 32 |  |
| `Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | 35 |  |

#### `YamaEngine.Tests.NpcBrainTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/NpcBrainTests.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：38
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestParseIntentPlainJson()` | 43 |  |
| `static void TestParseIntentMarkdownCodeBlock()` | 56 |  |
| `static void TestParseIntentInvalidReturnsNull()` | 63 |  |
| `static void TestBuildIntentPromptInjectsMentality()` | 73 |  |
| `static void TestDecideAsyncAppliesIntentFromLLM()` | 100 |  |
| `static void TestDecideAsyncFallsBackToHeuristicOnBadJson()` | 123 |  |
| `static void TestDecideAsyncNoFallbackReturnsNull()` | 141 |  |
| `static void TestApplyHeuristicRespectsCustomSchedule()` | 158 |  |
| `static void TestTickGoToMovesNpcTowardsGoal()` | 174 |  |
| `static void TestTickFleeMovesAwayFromThreat()` | 195 |  |
| `static void TestTickTalkToKeepsPosition()` | 210 |  |
| `static void TestStopClearsExecution()` | 220 |  |
| `static void TestQuestActivateAdvanceComplete()` | 233 |  |
| `static void TestQuestFail()` | 257 |  |
| `static void TestQuestSystemReportProgressTriggersEvent()` | 266 |  |
| `static void TestQuestSystemIgnoresMismatchedTarget()` | 288 |  |
| `static void TestSocialSimulationGeneratesEventForNearbySocialPair()` | 313 |  |
| `static void TestSocialSimulationRespectsRadiusAndActivity()` | 334 |  |
| `static void TestSocialSimulationCooldownSuppressesRepeat()` | 354 |  |
| `static void TestNpcToNpcConversationGeneratesLinesAndUpdatesMemory()` | 370 |  |
| `static void TestNpcToNpcConversationFallsBackOnLLMFailure()` | 392 |  |
| `static void TestNpcToNpcConversationPositiveSentimentRaisesRelationship()` | 409 |  |
| `static void TestRoutineGeneratorParsesLLMJson()` | 428 |  |
| `static void TestRoutineGeneratorFallsBackHeuristically()` | 445 |  |
| `static void TestRoutineGeneratorOccupationShapesWorkHours()` | 460 |  |
| `static void TestSocialSimulationTriggersConversation()` | 475 | summary>验证社交模拟异步更新：社交事件触发真实 LLM 对话并影响关系。</summary> |
| `static void TestNpcDecisionSystemTick()` | 507 | summary>验证 ECS 决策系统：注册 NPC 后推进帧，触发决策并执行移动。</summary> |
| `static void TestNpcPerceptionScanDetectsNearbyAndFiltersRange()` | 537 |  |
| `static void TestNpcPerceptionDetectsThreatAndTriggersFear()` | 553 |  |
| `static void TestNpcPerceptionDescribeFormsReadableContext()` | 576 |  |
| `static void TestNpcBrainHeuristicWithPerceptionFleesThreat()` | 592 |  |
| `static void TestNpcBrainHeuristicWithPerceptionSocializesWhenSafe()` | 610 |  |
| `static void TestNpcNeedsEvolveOverTimeAndTriggerGoals()` | 632 |  |
| `static void TestNpcNeedsSatisfactionReducesUrgency()` | 657 |  |
| `static void TestNpcNeedsFeedIntentPromptContext()` | 680 |  |
| `static void TestNpcNeedsMostUrgentRespectsPersonalityWeights()` | 694 |  |
| `static void TestNpcNeedsSatisfyClampsToZeroOnOverSatisfaction()` | 715 |  |
| `static void TestNpcNeedsSleepRestoresEnergy()` | 730 |  |

#### `YamaEngine.Tests.NpcRoutineGeneratorTestAccess`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/NpcBrainTests.cs:751`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>暴露启发式日程给测试（不污染公共 API）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static NpcSchedule Heuristic(NpcCharacter npc)` | 753 |  |

#### `YamaEngine.Tests.FailLLMProvider`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/NpcBrainTests.cs:763`
- 继承/泛型尾缀：`: ILLMProvider`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>始终失败的 LLM provider（触发本地回退路径测试）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LLMPlatform Platform` | 765 |  |
| `Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | 767 |  |
| `Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | 770 |  |
| `Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | 773 |  |
| `Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | 776 |  |

### 源文件 `YamaEngine.Tests/NpcBrainWiringTests.cs`

该文件 239 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `YamaEngine.AI`, `YamaEngine.NPC`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.NpcBrainWiringTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/NpcBrainWiringTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestBTTaskNpcIntentExecutesGoToToCompletion()` | 18 |  |
| `static void TestBTTaskNpcIntentFailsWithoutBrain()` | 46 |  |
| `static void TestBTTaskNpcIntentTalkToSucceedsImmediately()` | 56 |  |
| `static void TestBTTaskNpcIntentFleeMovesAway()` | 72 |  |
| `static void TestBTServiceSyncsIntentToBlackboard()` | 92 |  |
| `static void TestStateTreeTaskNpcIntentExecutesGoTo()` | 119 |  |
| `static void TestStateTreeTaskNpcIntentFailsWithoutBrain()` | 147 |  |
| `static void TestLLMConfigFactoryDeepSeekSetsEndpoint()` | 161 |  |
| `static void TestLLMConfigFactoryLocalOllama()` | 170 |  |
| `static void TestLLMConfigFactoryFromEnvironment()` | 179 |  |
| `static void TestLLMConfigFactoryCreateClientIsReady()` | 201 |  |
| `static void TestFullChainLLMDecisionDrivesBehaviorTree()` | 209 |  |

### 源文件 `YamaEngine.Tests/NpcPerceptionRenderLodTests.cs`

该文件 111 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Linq`, `System.Numerics`, `YamaEngine.NPC`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.NpcPerceptionRenderLodTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/NpcPerceptionRenderLodTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / NPC 感知驱动的渲染 LOD 集成测试。 / 验证：情绪唤醒度高的代理（逃跑/战斗）在高距保持高细节 LOD，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestPerceptionDrivenLodKeepsArousedNpcsInDetail()` | 28 |  |
| `static void TestPerceptionDrivenLodDropsCalmToBillboardFarAway()` | 56 |  |
| `static void TestNpcFearFeedsCrowdArousalBridge()` | 79 |  |

### 源文件 `YamaEngine.Tests/NpcRuntimeDeepTests.cs`

该文件 306 行；下列 1 个类型声明。
文件级 using（4）：`System.Numerics`, `YamaEngine.NPC.Runtime`, `YamaEngine.Physics.Reality`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.NpcRuntimeDeepTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/NpcRuntimeDeepTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestRtBeliefFusionAccumulatesEvidence()` | 14 |  |
| `static void TestRtBeliefContradictionLowersConfidence()` | 27 |  |
| `static void TestRtBeliefStaleDecaysAndEvicts()` | 39 |  |
| `static void TestRtBeliefTopThreatAndSnapshot()` | 49 |  |
| `static void TestRtFairnessNoStarvation()` | 65 |  |
| `static void TestRtFairnessPrefersLongestWait()` | 73 |  |
| `static void TestRtFairnessDiagnoseReportsWait()` | 88 |  |
| `static void TestRtWorldBudgetStillRespectedAfterFairness()` | 99 |  |
| `readonly List<NpcRtCommand> Applied = new()` | 117 |  |
| `int Ticks` | 118 |  |
| `bool Apply(NpcRtCommand c)` | 119 |  |
| `void Tick(string id, float dt)` | 120 |  |
| `void Stop(string id)` | 121 |  |
| `static void TestRtWaypointPlannerProducesQueueAndArrives()` | 124 |  |
| `static void TestRtWaypointPlannerDetectsStuckAndReplans()` | 142 |  |
| `static void TestRtWaypointPlannerSnapshotRoundtrip()` | 152 |  |
| `static void TestRtWaypointExecutorWrapsInner()` | 163 |  |
| `static void TestRealityIdealGasStandardState()` | 178 |  |
| `static void TestRealityGasPressureRatioIsLinearInKelvin()` | 187 |  |
| `static void TestRealityVesselBurstConservesMoles()` | 194 |  |
| `static void TestRealityReversibleEquilibriumKTrend()` | 210 |  |
| `static void TestRealityReversibleReactionConservesElements()` | 220 |  |
| `static void TestRealityThermalExpansionStressScales()` | 243 |  |
| `static void TestRealityActiveSetOnlyMarksChangedCells()` | 258 |  |
| `static void TestRealitySchemaRejectsFutureVersion()` | 272 |  |
| `static void TestRealityWorldSnapshotCarriesSchemaAndVessels()` | 281 |  |
| `static void TestRealityActiveSetEnabledStillConserves()` | 296 |  |

### 源文件 `YamaEngine.Tests/NpcRuntimeTests.cs`

该文件 260 行；下列 1 个类型声明。
文件级 using（3）：`System.Numerics`, `YamaEngine.NPC.Runtime`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.NpcRuntimeTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/NpcRuntimeTests.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestRtRandomIsDeterministic()` | 11 |  |
| `static void TestRtStateBagRoundtrip()` | 19 |  |
| `static void TestRtBlackboardScopeShadowing()` | 33 |  |
| `static void TestRtBlackboardTtlAndSweep()` | 45 |  |
| `static void TestRtBlackboardSnapshotRoundtrip()` | 57 |  |
| `static void TestRtMemoryRecallRanking()` | 69 |  |
| `static void TestRtMemoryConsolidationAndForgetting()` | 80 |  |
| `static void TestRtMemoryRumorDecaysConfidence()` | 89 |  |
| `static void TestRtMemorySnapshotRoundtrip()` | 102 |  |
| `static void TestRtSocialTriangleTension()` | 114 |  |
| `static void TestRtSocialContagionScalesWithTrust()` | 126 |  |
| `static void TestRtMotivationThreatDominates()` | 136 |  |
| `static void TestRtMotivationHysteresisPrefersCurrent()` | 147 |  |
| `static void TestRtGuardRejectsUnknownKind()` | 158 |  |
| `static void TestRtGuardRejectsPromptInjection()` | 166 |  |
| `static void TestRtGuardClampsRangesAndExtractsMarkdown()` | 176 |  |
| `static void TestRtGuardBudgetIsEnforced()` | 188 |  |
| `static void TestRtGuardHeuristicFleePointsAwayFromThreat()` | 197 |  |
| `static void TestRtWorldCommandsAreAlwaysWhitelisted()` | 207 |  |
| `static void TestRtWorldRespectsDecisionBudget()` | 219 |  |
| `static void TestRtWorldSnapshotRoundtripIsExact()` | 227 |  |
| `static void TestRtWorldIsDeterministicFromSnapshot()` | 241 |  |
| `static void TestRtWorldLodReducesDecisionFrequency()` | 250 |  |

### 源文件 `YamaEngine.Tests/NpcTests.cs`

该文件 234 行；下列 2 个类型声明。
文件级 using（7）：`System`, `System.Linq`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.AI`, `YamaEngine.NPC`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.MockLLMProvider`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/NpcTests.cs:14`
- 继承/泛型尾缀：`: ILLMProvider`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>离线 mock LLM provider：返回固定回复，不触网。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LLMPlatform Platform` | 16 |  |
| `string Reply` | 17 |  |
| `LLMConversation? LastConversation` | 18 |  |
| `Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | 20 |  |
| `Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | 29 |  |
| `Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | 32 |  |
| `Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | 35 |  |

#### `YamaEngine.Tests.NpcTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/NpcTests.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestPersonalityClampsAndDescribes()` | 46 |  |
| `static void TestEmotionTriggerDecayAndDominant()` | 58 |  |
| `static void TestEmotionDominantTracksHighest()` | 71 |  |
| `static void TestMemoryRememberDecayForgetAndSummarize()` | 81 |  |
| `static void TestMemoryCapacityEvictsWeakest()` | 95 |  |
| `static void TestRelationshipBidirectionalChange()` | 107 |  |
| `static void TestScheduleActivityByHour()` | 120 |  |
| `static void TestScheduleActivityCrossMidnight()` | 129 |  |
| `static void TestNpcCharacterTickDecaysMentality()` | 142 |  |
| `static void TestNpcInteractUpdatesRelationships()` | 156 |  |
| `static void TestNpcDialogueSystemPromptInjectsMentality()` | 169 |  |
| `static void TestNpcDialogueLLMRoundtrip()` | 191 |  |
| `static void TestNpcWorldTicksAndFinds()` | 223 |  |

### 源文件 `YamaEngine.Tests/ORCAAvoidanceTests.cs`

该文件 208 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.ORCAAvoidanceTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/ORCAAvoidanceTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestPlaneFeasible()` | 22 |  |
| `static void TestObstacleLeftNormal()` | 34 |  |
| `static void TestAddAgentSequentialId()` | 45 |  |
| `static void TestAddObstacle()` | 57 |  |
| `static void TestSolveLP_ProjectsOntoConstraint()` | 67 |  |
| `static void TestSolveLP_NoConstraintSpeedClamp()` | 82 |  |
| `static void TestHeadOnCollisionDeflects()` | 92 |  |
| `static void TestRearEndDeflectsAndSlows()` | 128 |  |
| `static void TestLateralPassSmallDeflection()` | 158 |  |
| `static void TestObstacleORCAPlaneGenerated()` | 186 |  |

### 源文件 `YamaEngine.Tests/PackageCrashReportingTests.cs`

该文件 168 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.IO`, `System.Linq`, `YamaEngine.Build`, `YamaEngine.Diagnostics`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.PackageCrashReportingTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/PackageCrashReportingTests.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>打包崩溃上报集成验证套件（对齐 UE4.7 打包 + 崩溃上报闭环）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestCrashReporterConfigRoundtrip()` | 35 | summary>CrashReporterConfig JSON 往返保留字段。</summary> |
| `static void TestPackageGeneratesCrashReporterConfig()` | 57 | summary>PackageBuilder 启用崩溃上报 → 生成 CrashReporterConfig.json。</summary> |
| `static void TestPackageDisablesCrashReporting()` | 91 | summary>PackageBuilder 禁用崩溃上报 → 不生成配置。</summary> |
| `static void TestConfigureFromFileInitializesAndReports()` | 112 | summary>ConfigureFromFile → ForceReport 落盘崩溃报告 (端到端)。</summary> |
| `static void TestForceReportGeneratesReportFile()` | 147 | summary>CrashReporter.Initialize → ForceReport 生成报告文件。</summary> |

### 源文件 `YamaEngine.Tests/Parallax2DTests.cs`

该文件 185 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.Parallax2DTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/Parallax2DTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestParallaxLayerMotionScaleZeroStaysFixed()` | 16 |  |
| `static void TestParallaxLayerMotionScaleOneFollowsWorld()` | 37 |  |
| `static void TestParallaxLayerHalfSpeed()` | 53 |  |
| `static void TestParallaxScrollOffsetEqualsNegativeCamera()` | 67 |  |
| `static void TestParallaxLayerMotionMirroringWraps()` | 78 |  |
| `static void TestParallaxScrollBaseOffsetAdds()` | 96 |  |
| `static void TestParallaxNullCameraSafe()` | 114 |  |
| `static void TestParallaxLayerAddRemove()` | 126 |  |
| `static void TestParallaxPredictScreenOffset()` | 141 |  |
| `static void TestParallaxMultipleLayersDifferentScales()` | 152 |  |
| `static void TestParallaxIgnoreCameraZoomFlag()` | 170 |  |

### 源文件 `YamaEngine.Tests/PathTracerBVHTests.cs`

该文件 341 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.PathTracerBVHTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/PathTracerBVHTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestBVHSingleTriangleLeaf()` | 18 |  |
| `static void TestBVHCoversAllTrianglesExactlyOnce()` | 41 |  |
| `static void TestBVHChildrenAdjacentAndBoundsNest()` | 49 |  |
| `static void TestBVHRayTraversalClosestHit()` | 87 |  |
| `static void TestBVHDuplicateCentroidsStillSplits()` | 105 |  |
| `static void TestBVHLargeMeshDepthAndLayout()` | 129 |  |
| `static void TestBVHIndexLayoutPreservesVertexIndices()` | 146 |  |
| `static void TestAccelMergeMeshesRemapsIndices()` | 161 |  |

### 源文件 `YamaEngine.Tests/PerceptionTests.cs`

该文件 75 行；下列 1 个类型声明。
文件级 using（4）：`System`, `YamaEngine.AI`, `YamaEngine.GameFramework`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.PerceptionTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/PerceptionTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>AI 感知系统验证套件（对齐 UE AI Perception / Sense / Stimulus）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestPerceptionRegistersDefaultSenses()` | 15 | summary>Initialize 应绑定 OwnerPawn 并注册默认感官。</summary> |
| `static void TestPerceptionStimulusTriggersOnTargetAdded()` | 27 | summary>RegisterStimulus 应触发 OnTargetAdded 并进入已知列表。</summary> |
| `static void TestPerceptionForgetRemovesTarget()` | 50 | summary>ForgetTarget 应触发 OnTargetLost 并从已知列表移除。</summary> |
| `static void TestPerceptionUpdateAdvancesTime()` | 67 | summary>Update 应可重复调用且不抛异常（空目标时安全）。</summary> |

### 源文件 `YamaEngine.Tests/PhysicsConstraintTests.cs`

该文件 63 行；下列 1 个类型声明。
文件级 using（3）：`System`, `YamaEngine.Physics.Real`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.PhysicsConstraintTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/PhysicsConstraintTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>RealPhysicsEngine 约束/关节验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestPhysicsEngineCreatesConstraints()` | 22 | summary>CreateHingeConstraint/CreateSpringConstraint 应注册到引擎。</summary> |
| `static void TestPhysicsEngineStepWithConstraints()` | 35 | summary>Step 应在含约束时安全求解（不抛异常、可重复）。</summary> |
| `static void TestPhysicsEngineSpringMaintainsFiniteState()` | 49 | summary>Spring 约束在 Step 后应保持刚体有效（无 NaN 位置）。</summary> |

### 源文件 `YamaEngine.Tests/PhysicsEmotionCrowdBridgeTests.cs`

该文件 136 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Numerics`, `YamaEngine.NPC`, `YamaEngine.Physics.Real`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.PhysicsEmotionCrowdBridgeTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/PhysicsEmotionCrowdBridgeTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 跨域联动测试：物理爆炸 → NPC 恐惧 → 人群代理位移 → 渲染 LOD。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestExplosionPushesDynamicBodies()` | 25 |  |
| `static void TestExplosionIgnoresStaticAndOutOfRadius()` | 40 |  |
| `static void TestExplosionTriggersNpcFear()` | 60 |  |
| `static void TestExplosionOutOfRangeDoesNotAffectNpc()` | 74 |  |
| `static void TestExplosionPushesCrowdAgentAndRaisesArousal()` | 85 |  |
| `static void TestExplosionEndToEndArousalKeepsAgentInHighDetailLod()` | 110 |  |

### 源文件 `YamaEngine.Tests/PhysicsRealismTests.cs`

该文件 428 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Physics.Real`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.PhysicsRealismTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/PhysicsRealismTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>RealPhysicsEngine 真实物理正确性验证套件（解析解对照）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestFreeFallVelocityMatchesAnalytic()` | 45 | summary>1. 自由落体末速度 = g·t（半隐式欧拉对恒加速度精确）。</summary> |
| `static void TestFreeFallDisplacementMatchesAnalytic()` | 60 | summary>2. 自由落体位移符合解析解（半隐式欧拉一阶上界 ½g·t·dt 内）。</summary> |
| `static void TestMassIndependentFall()` | 76 | summary>3. 伽利略：质量无关的坠落（轻重物体同速）。</summary> |
| `static void TestProjectileMatchesParabola()` | 90 | summary>4. 抛体运动符合抛物线（x=vx·t 精确，y 在半隐式欧拉界内）。</summary> |
| `static void TestImpulseMomentumTheorem()` | 109 | summary>5. 冲量-动量定理：Δp = J（J=6, m=2 → v=3）。</summary> |
| `static void TestTorqueAngularAcceleration()` | 126 | summary>6. 转动定律：α = τ/I（球 I=0.4mr²，r=1, m=1 → I=0.4；τ=2 → α=5）。</summary> |
| `static void TestAngularMomentumConservation()` | 144 | summary>7. 角动量守恒：无外扭矩时 L=I·ω 恒定（偏心冲量后无碰撞）。</summary> |
| `static void TestFreeFallEnergyConservation()` | 162 | summary>8. 能量守恒：自由落体 ½mv² ≈ mgh（阻尼=0，半隐式欧拉一阶偏差）。</summary> |
| `static void TestBoxOnGroundSettlesFinite()` | 207 | summary>9a. 诊断：盒子自然沉降于地面，无外力，应保持有限（隔离接触求解稳定性）。</summary> |
| `static void TestStaticFrictionHoldsBelowThreshold()` | 229 | summary>9. 静摩擦：水平力 &lt; μmg 时块保持静止（F=5 &lt; μmg≈7.85）。</summary> |
| `static void TestStaticFrictionBreaksAboveThreshold()` | 245 | summary>10. 静摩擦：水平力 &gt; μmg 时块滑动（F=15 &gt; 7.85）。</summary> |
| `static void TestKineticFrictionDeceleration()` | 261 | summary>11. 动摩擦：无外力时以 a=μg 减速（μ=0.5，v0=5 → t=0.48s 后 v≈2.6）。</summary> |
| `static void TestRestitutionBounceHeightRatio()` | 281 | summary>12. 恢复系数：反弹高度比 e=√(h1/h0)（球 e=0.9 落至混凝土）。</summary> |
| `static void TestStackStability()` | 323 | summary>13. 堆叠稳定性：5 个方块堆叠在静力地面上不塌陷。</summary> |
| `static void TestAdaptiveSubstepsCatchFastBullet()` | 366 | summary> |
| `static void TestAdaptiveSubstepsDisabledMatchesSingleStep()` | 410 | summary>15. 自适应子步关闭时行为与固定 1 子步一致（低速自由落体结果不变，向后兼容）。</summary> |

### 源文件 `YamaEngine.Tests/PoseAssetTests.cs`

该文件 139 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Animation`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.PoseAssetTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/PoseAssetTests.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>PoseAsset / BlendPosesNode 验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestPoseAssetAddAndSetBone()` | 21 | summary>姿态变换读写。</summary> |
| `static void TestPoseAssetCapturePose()` | 41 | summary>从 SkeletonPose 捕获姿态。</summary> |
| `static void TestPoseAssetApplyToPose()` | 62 | summary>写回 SkeletonPose。</summary> |
| `static void TestBlendPosesNodeWeighted()` | 81 | summary>等权混合（平移平均）。</summary> |
| `static void TestBlendPosesNodeSingleFull()` | 103 | summary>单姿态全权重。</summary> |
| `static void TestBlendPosesNodeWeightedRotation()` | 120 | summary>旋转混合（Slerp 45°）。</summary> |

### 源文件 `YamaEngine.Tests/PostProcessVolumeDepthTests.cs`

该文件 535 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.PostProcessVolumeDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/PostProcessVolumeDepthTests.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSphereComputeWeight()` | 22 |  |
| `static void TestBoxComputeWeight()` | 54 |  |
| `static void TestInfiniteRangeVolume()` | 99 |  |
| `static void TestDisabledVolume()` | 125 |  |
| `static void TestCapsuleComputeWeight()` | 139 |  |
| `static void TestConvexComputeWeight()` | 165 |  |
| `static void TestSettingsBlendSingleOverride()` | 217 |  |
| `static void TestSettingsBlendPriorityAndWeight()` | 253 |  |
| `static void TestSettingsBlendEnumByPriority()` | 291 |  |
| `static void TestApplyToPostProcessingStack()` | 323 |  |
| `static void TestVolumeBlendSystemUpdate()` | 362 |  |
| `static void TestVolumeBlendSystemCameraOutside()` | 399 |  |
| `static void TestVolumeBlendSystemPrioritySort()` | 433 |  |
| `static void TestVolumeBlendSystemRemoveAndClear()` | 493 |  |

### 源文件 `YamaEngine.Tests/PrefabTests.cs`

该文件 42 行；下列 1 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.Prefabs`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.PrefabTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/PrefabTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestPrefabSaveAndInstantiateRoundtrip(string tempRoot)` | 14 |  |

### 源文件 `YamaEngine.Tests/ProjectSystemTests.cs`

该文件 58 行；下列 1 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.Projects`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.ProjectSystemTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/ProjectSystemTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestProjectSystemCreatesBasic3DProject(string tempRoot)` | 14 |  |
| `static void TestAssetImportCreatesStableMeta(string tempRoot)` | 30 |  |

### 源文件 `YamaEngine.Tests/RaycastShapeTests.cs`

该文件 196 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Physics`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.RaycastShapeTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RaycastShapeTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSphereShapeRaycast()` | 23 |  |
| `static void TestBoxShapeRaycastSlabAndNormal()` | 48 |  |
| `static void TestMeshShapeRaycastMollerTrumbore()` | 77 |  |
| `static void TestHeightfieldShapeRaycast()` | 114 |  |
| `static void TestCapsuleShapeRaycastCylinderAndCaps()` | 149 |  |
| `static void TestCompoundShapeRaycastNearestChild()` | 180 |  |

### 源文件 `YamaEngine.Tests/RealityPhysicsAdvancedTests.cs`

该文件 201 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityPhysicsAdvancedTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RealityPhysicsAdvancedTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第二批真实物理能力的回归测试：刚体角动量、摩擦锥、CCD、状态方程、 / 热浮力/对流/涡量、CSR 邻域加速一致性。全部进入 CI 的 Test step 真实执行。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAdvAngularMomentumConservedExactly()` | 18 |  |
| `static void TestAdvAnisotropicPrecession()` | 30 |  |
| `static void TestAdvTorqueChangesAngularMomentum()` | 43 |  |
| `static void TestAdvQuaternionNormalization()` | 52 |  |
| `static void TestAdvCoulombStaticStopsSliding()` | 63 |  |
| `static void TestAdvCoulombDynamicClamp()` | 74 |  |
| `static void TestAdvCcdSpherePlane()` | 85 |  |
| `static void TestAdvCcdSphereSphere()` | 100 |  |
| `static void TestAdvTaitEquationOfState()` | 112 |  |
| `static void TestAdvBoussinesqBuoyancy()` | 124 |  |
| `static void TestAdvAdvectionIdentityAtZeroVelocity()` | 135 |  |
| `static void TestAdvCsrDensityMatchesFullPairwise()` | 155 |  |
| `static void TestAdvWorldBuoyancyStepIsFinite()` | 181 |  |

### 源文件 `YamaEngine.Tests/RealityPhysicsEighteenthTests.cs`

该文件 388 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityPhysicsEighteenthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RealityPhysicsEighteenthTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第十八轮数值回归（12 项）：块线性求解器谱系（Direct / 块 Jacobi / 块 Gauss-Seidel / 块预条件 CG）+ 诚实收敛诊断 + 双判据安全退回。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR18DirectDefaultIsBitwiseZeroRegression()` | 121 |  |
| `static void TestR18WellConditionedBlockJacobiConverges()` | 149 |  |
| `static void TestR18WellConditionedBlockGaussSeidelConverges()` | 164 |  |
| `static void TestR18WellConditionedPreconditionedCGConverges()` | 175 |  |
| `static void TestR18GaussSeidelFasterThanJacobiOnWellConditioned()` | 186 |  |
| `static void TestR18IllConditionedJacobiFallsBackToDirectBitwise()` | 201 |  |
| `static void TestR18IllConditionedGaussSeidelFallsBackToDirectBitwise()` | 213 |  |
| `static void TestR18IllConditionedPCGSolutionDriftIsCaughtByDualGate()` | 225 |  |
| `static void TestR18IterativeTraceIsBitwiseDeterministic()` | 243 |  |
| `static void TestR18PipelineFourSwitchLinkageKeepsSnapshotIntact()` | 341 |  |

### 源文件 `YamaEngine.Tests/RealityPhysicsEighthTests.cs`

该文件 304 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityPhysicsEighthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RealityPhysicsEighthTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第八轮回归（14 项）：增量动态 AABB 树、与静态 BVH 的 parity、 / 逐点持久 warm start、快照向前兼容与回滚重放。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR8DynamicTreeFindsOverlappingPairs()` | 38 |  |
| `static void TestR8DynamicTreeSeparatedYieldsNoPairs()` | 52 |  |
| `static void TestR8DynamicTreeHeightIsLogarithmic()` | 63 |  |
| `static void TestR8DynamicTreeMatchesStaticBvhParity()` | 77 |  |
| `static void TestR8DynamicTreeUpdateReusesLeafWhenFatContains()` | 105 |  |
| `static void TestR8DynamicTreeRemoveAndReinsert()` | 127 |  |
| `static void TestR8LegacySnapshotStillRestores()` | 215 |  |
| `static void TestR8DefaultSwitchesKeepLegacyBehavior()` | 234 |  |
| `static void TestR8DynamicTreePipelineMatchesSap()` | 253 |  |
| `static void TestR8PointWarmRollbackReplay()` | 276 |  |

### 源文件 `YamaEngine.Tests/RealityPhysicsEleventhTests.cs`

该文件 351 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityPhysicsEleventhTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RealityPhysicsEleventhTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第十一轮回归（14 项）：完整旋转 CA、多面各自入射面、wrench 独立性缩减。 / 全部进入现有 build.yml 的 Test step 真实执行。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR11FullCaZeroSpinApproachesAnalyticToi()` | 27 |  |
| `static void TestR11FullCaMatchesLinearCaAtZeroSpin()` | 43 |  |
| `static void TestR11FullCaIsNoEarlierThanLinearCaWithSpin()` | 58 |  |
| `static void TestR11IntegrateOrientationMatchesRigidBodyIntegration()` | 78 |  |
| `static void TestR11IntegrateOrientationIdentityAndNorm()` | 96 |  |
| `static void TestR11FullCaIsDeterministic()` | 108 |  |
| `static void TestR11FullCaIterationCountIsBounded()` | 121 |  |
| `static void TestR11FullCaSeparatedBodiesReturnMinusOne()` | 164 |  |
| `static void TestR11FullCaEarliestToiAllPicksSmallest()` | 178 |  |
| `static void TestR11PerFaceIncidentPointsStayInsideOwnFace()` | 200 |  |
| `static void TestR11IncidentFaceForPicksOppositeNormal()` | 220 |  |
| `static void TestR11MultiFaceStillDeterministicAfterPerFaceChange()` | 234 |  |
| `static void TestR11WrenchReductionDiffersFromGeometricOnCollinearSet()` | 279 |  |

### 源文件 `YamaEngine.Tests/RealityPhysicsFifteenthTests.cs`

该文件 347 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityPhysicsFifteenthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RealityPhysicsFifteenthTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第十五轮物理回归（14 项）：3×3 耦合块求解**真实接入** YrContactSolver / YrPhysicsPipeline，默认关闭零回归、对角退化逐位 parity、守恒与可观测 trace。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR15DiagonalKDegeneratesToScalarSolverBitwise()` | 98 |  |
| `static void TestR15OffPathLeavesTraceEmptyAndIsDeterministic()` | 118 |  |
| `static void TestR15AnisotropicSceneProducesRealCoupling()` | 131 |  |
| `static void TestR15CoupledVsScalarProducesMeasurableDifference()` | 147 |  |
| `static void TestR15CoupledConservesLinearMomentum()` | 163 |  |
| `static void TestR15CoupledConservesTotalAngularMomentum()` | 179 |  |
| `static void TestR15CoupledLambdaInsideFrictionCone()` | 193 |  |
| `static void TestR15CoupledNormalVelocityConverges()` | 211 |  |
| `static void TestR15SingularContextFallsBackSafely()` | 227 |  |
| `static void TestR15TraceIsDeterministic()` | 246 |  |
| `static void TestR15LastKMatchesIndependentBuild()` | 265 |  |
| `static void TestR15PipelineSwitchIsWiredAndDefaultOff()` | 284 |  |
| `static void TestR15CoupledSnapshotFormatUnchanged()` | 305 |  |
| `static void TestR15NoRegressionOnDefaultPipelinePath()` | 328 |  |

### 源文件 `YamaEngine.Tests/RealityPhysicsFifthTests.cs`

该文件 269 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityPhysicsFifthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RealityPhysicsFifthTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第五轮回归（14 项）：宽相 SAP、接触流形、窄相链、统一管线、 / 守恒与回滚重放。全部进入现有 build.yml 的 Test step 真实执行。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR5AabbFromAxisAlignedObb()` | 26 |  |
| `static void TestR5AabbEnclosesRotatedObbVertices()` | 35 |  |
| `static void TestR5SapNoFalsePositiveWhenSeparated()` | 59 |  |
| `static void TestR5SapOrderIsDeterministic()` | 70 |  |
| `static void TestR5ManifoldPointCountIsBounded()` | 85 |  |
| `static void TestR5ManifoldPointsNearContactPlane()` | 98 |  |
| `static void TestR5ManifoldIsDeterministic()` | 115 |  |
| `static void TestR5NarrowPhaseNoHitYieldsNoContacts()` | 150 |  |
| `static void TestR5CcdSweepReportsApproach()` | 166 |  |
| `static void TestR5PipelineFixedStepsAdvanceTick()` | 185 |  |
| `static void TestR5PipelineConservesTotalMomenta()` | 199 |  |
| `static void TestR5PipelineDeterministicAndRollbackReplay()` | 227 |  |

### 源文件 `YamaEngine.Tests/RealityPhysicsFourteenthTests.cs`

该文件 272 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityPhysicsFourteenthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RealityPhysicsFourteenthTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第十四轮物理回归（14 项）：完整 3×3 接触有效质量矩阵的非对角耦合。 / 进入现有 build.yml 的 Test step 真实执行。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR14BuildKSymmetricAndMatchesScalarDiagonal()` | 34 |  |
| `static void TestR14CholeskyReconstructsK()` | 50 |  |
| `static void TestR14SolveKxEqualsB()` | 68 |  |
| `static void TestR14JacobiEigenDiagonalizesK()` | 79 |  |
| `static void TestR14InverseSqrtWhitenessIdentity()` | 98 |  |
| `static void TestR14DiagonalKDegeneratesToScalarWeightedRow()` | 114 |  |
| `static void TestR14OffDiagonalKProducesMeasurableDifference()` | 130 |  |
| `static void TestR14CoupledRowIs18DNormalizedAndDeterministic()` | 142 |  |
| `static void TestR14LeverArmGrowsKAndCoupling()` | 160 |  |
| `static void TestR14ReduceByCoupledMassIsBoundedAndDeterministic()` | 175 |  |
| `static void TestR14CouplingChangesSelectionVsScalarReduction()` | 204 |  |
| `static void TestR14SingularContextDoesNotCrash()` | 226 |  |
| `static void TestR14NoRegressionOnDefaultPipelinePath()` | 254 |  |

### 源文件 `YamaEngine.Tests/RealityPhysicsFourthTests.cs`

该文件 346 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityPhysicsFourthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RealityPhysicsFourthTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第四轮真实物理回归（14 项）：序列冲量接触链、关节自由度、 / 四面体体积约束、燃烧端到端场景、确定性回滚。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR4ContactRestitutionBounces()` | 26 |  |
| `static void TestR4ContactInelasticStopsApproach()` | 47 |  |
| `static void TestR4ContactConservesTotalMomenta()` | 66 |  |
| `static void TestR4FrictionConeProjection()` | 93 |  |
| `static void TestR4WarmStartAppliesCachedImpulse()` | 116 |  |
| `static void TestR4PositionCorrectionDoesNotInjectEnergy()` | 156 |  |
| `static void TestR4BallJointPositionProjection()` | 174 |  |
| `static void TestR4SliderKeepsAxialFreedom()` | 192 |  |
| `static void TestR4HingeLocksTransverseAngularVelocity()` | 214 |  |
| `static void TestR4VolumeGradientsSumToZero()` | 237 |  |
| `static void TestR4VolumeConstraintRecoversVolume()` | 250 |  |
| `static void TestR4CombustionScenarioIsConservativeAndDeterministic()` | 269 |  |
| `static void TestR4NoFuelScenarioDoesNotHeat()` | 292 |  |
| `static void TestR4RollbackChecksumAndRewind()` | 302 |  |

### 源文件 `YamaEngine.Tests/RealityPhysicsSeventeenthTests.cs`

该文件 365 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityPhysicsSeventeenthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RealityPhysicsSeventeenthTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第十七轮物理回归（12 项）：跨接触点 3m×3m 全局块耦合求解接进 / YrContactSolver / YrPhysicsPipeline，默认关闭零回归、对角块 parity、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR17DefaultOffLeavesEmptyTraceAndIsBitwiseDeterministic()` | 103 |  |
| `static void TestR17BuildGlobalKIsSymmetricAndHasCrossCoupling()` | 119 |  |
| `static void TestR17DiagonalBlocksMatchSinglePointBuildKBitwise()` | 138 |  |
| `static void TestR17CholeskyRoundTripSolvesKxEqualsB()` | 166 |  |
| `static void TestR17CholeskySingularMatrixFallsBack()` | 188 |  |
| `static void TestR17TwoPointGlobalVsSequentialProducesMeasurableDifference()` | 203 |  |
| `static void TestR17GlobalConservesLinearAndAngularMomentum()` | 227 |  |
| `static void TestR17GlobalLambdaInsideFrictionCone()` | 246 |  |
| `static void TestR17GlobalTraceIsDeterministic()` | 284 |  |
| `static void TestR17SingularContextFallsBackSafely()` | 304 |  |
| `static void TestR17PipelineSwitchAndThreeWayLinkage()` | 323 |  |

### 源文件 `YamaEngine.Tests/RealityPhysicsSeventhTests.cs`

该文件 272 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityPhysicsSeventhTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RealityPhysicsSeventhTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第七轮回归（14 项）：扫掠 AABB BVH 规模化、不漏报 parity、 / Sutherland-Hodgman 面裁剪流形、角速度保守 CCD、管线开关。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR7BvhFindsOverlappingPairs()` | 29 |  |
| `static void TestR7BvhSeparatedYieldsNoPairs()` | 44 |  |
| `static void TestR7BvhHeightIsLogarithmic()` | 56 |  |
| `static void TestR7BvhIsDeterministic()` | 72 |  |
| `static void TestR7SweptPairsCatchesTunnelingPair()` | 106 | summary>关键：当前分离、整帧会撞的高速对必须出现在 BVH 候选里。</summary> |
| `static void TestR7SweptPairsIsSupersetOfAllToiHits()` | 127 | summary>parity：所有真正有 TOI 的对，必须都在扫掠 BVH 候选超集里。</summary> |
| `static void TestR7SweptPairsMuchSmallerThanQuadratic()` | 155 |  |
| `static void TestR7FaceClippingProducesBoundedPoints()` | 173 |  |
| `static void TestR7FaceClippingPointsInsideReferenceFace()` | 186 |  |
| `static void TestR7AngularInflationNeverReportsLater()` | 215 |  |
| `static void TestR7PipelineBvhSwitchReducesCcdPairs()` | 232 |  |
| `static void TestR7PipelineFaceClippingSwitchChangesManifold()` | 246 |  |

### 源文件 `YamaEngine.Tests/RealityPhysicsSixteenthTests.cs`

该文件 235 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityPhysicsSixteenthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RealityPhysicsSixteenthTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第十六轮物理回归（12 项）：耦合质量选点缩减接入 YrNarrowPhase / YrPhysicsPipeline，默认关闭零回归、可判定选点差异与守恒语义。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR16ReduceStaticEntryIsBoundedAndDeterministic()` | 33 |  |
| `static void TestR16ReduceMaxParameterIsRespected()` | 52 |  |
| `static void TestR16CoupledReductionDiffersFromScalarReduction()` | 63 |  |
| `static void TestR16CoupledReductionPreservesDeepestPoint()` | 76 |  |
| `static void TestR16SingularMassReductionIsSafe()` | 87 |  |
| `static void TestR16EmptyInputIsSafe()` | 99 |  |
| `static void TestR16StaticEntryMatchesDirectMatrixCall()` | 106 |  |
| `static void TestR16NarrowPhaseDefaultOffIsBitwiseUnchanged()` | 137 |  |
| `static void TestR16NarrowPhaseSwitchIsWiredAndBounded()` | 158 |  |
| `static void TestR16PipelineForwardsReductionSwitch()` | 175 |  |
| `static void TestR16ReductionDoesNotChangeSnapshotFormat()` | 192 |  |
| `static void TestR16DefaultPipelineNoRegression()` | 215 |  |

### 源文件 `YamaEngine.Tests/RealityPhysicsSixthTests.cs`

该文件 262 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityPhysicsSixthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RealityPhysicsSixthTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第六轮回归（14 项）：15 轴扫掠 TOI、连续碰撞子步回退、 / 纯速度级求解下的严格动量/角动量守恒、确定性与回滚重放。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR6SweptToiHeadOnApproach()` | 30 |  |
| `static void TestR6SweptToiSeparatedReturnsMinusOne()` | 40 |  |
| `static void TestR6SweptToiLateralMiss()` | 52 |  |
| `static void TestR6SweptToiRotatedBoxUsesCrossAxes()` | 61 |  |
| `static void TestR6SweptToiIsDeterministic()` | 73 |  |
| `static void TestR6ConventionalStepMissesTunneling()` | 90 | summary>关键对照：常规单步先求解后积分，初始宽相分离 → 完全漏检穿透。</summary> |
| `static void TestR6ToiStepCapturesTunneling()` | 104 |  |
| `static void TestR6ToiStepConservesLinearMomentum()` | 119 |  |
| `static void TestR6ToiStepConservesTotalAngularMomentum()` | 136 |  |
| `static void TestR6ToiSubstepCountIsBounded()` | 163 |  |
| `static void TestR6ToiStepJointsStillSolved()` | 179 |  |
| `static void TestR6ToiStepDeterministicSnapshot()` | 199 |  |

### 源文件 `YamaEngine.Tests/RealityPhysicsTenthTests.cs`

该文件 331 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityPhysicsTenthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RealityPhysicsTenthTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第十轮回归（14 项）：精确 CA、多面接触流形、接触缩减、管线开关。 / 全部进入现有 build.yml 的 Test step 真实执行。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR10CaZeroSpinApproachesAnalyticToi()` | 26 |  |
| `static void TestR10CaVersusInflationAcrossSpinRegimes()` | 45 |  |
| `static void TestR10CaSeparatedBodiesReturnMinusOne()` | 81 |  |
| `static void TestR10CaIsDeterministic()` | 95 |  |
| `static void TestR10CaIterationCountIsBounded()` | 108 |  |
| `static void TestR10CaMonotonicInAngularSpeed()` | 127 |  |
| `static void TestR10CaEarliestToiAllPicksSmallest()` | 141 |  |
| `static void TestR10MultiFaceIdsAreUniqueAndBounded()` | 163 |  |
| `static void TestR10MultiFacePointsInsideOwnReferenceFace()` | 182 |  |
| `static void TestR10MultiFaceIsDeterministic()` | 198 |  |
| `static void TestR10MultiFaceReducedIsBounded()` | 217 |  |
| `static void TestR10ContactReductionKeepsDeepestAndIsBounded()` | 230 |  |
| `static void TestR10ContactReductionDeterministicAndCovers()` | 249 |  |
| `static void TestR10PipelineNewSwitchesDefaultOffAndZeroRegression()` | 272 |  |

### 源文件 `YamaEngine.Tests/RealityPhysicsTests.cs`

该文件 156 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityPhysicsTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RealityPhysicsTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 真实物理内核的回归测试（纯 C#，无外部依赖，被 XunitAdapter 反射发现， / 因此每次 CI 的 Test step 都会真实执行）。校验的是确定性与守恒，不是画面。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestRealityConservationLedgerClosed()` | 18 |  |
| `static void TestRealityXpbdDistanceConverges()` | 28 |  |
| `static void TestRealityXpbdSubstepIndependence()` | 42 |  |
| `static void TestRealitySpatialHashDeterministic()` | 61 |  |
| `static void TestRealityPbfDensityFiniteAndConverging()` | 76 |  |
| `static void TestRealityThermalSofteningAndStress()` | 93 |  |
| `static void TestRealityFractureEnergyNonNegative()` | 108 |  |
| `static void TestRealityNativeFallbackParity()` | 123 |  |
| `static void TestRealityWorldDeterministicReplay()` | 135 |  |

### 源文件 `YamaEngine.Tests/RealityPhysicsThirdTests.cs`

该文件 260 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityPhysicsThirdTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RealityPhysicsThirdTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第三轮真实物理回归（14 项）：矩阵/极分解、形状匹配、凸体 SAT、 / 流固双向耦合、约束岛休眠、Arrhenius 网络、固定步时钟、Rust 同构热点。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR3Mat3InverseRoundTrip()` | 19 |  |
| `static void TestR3PolarExtractionRotation()` | 29 |  |
| `static void TestR3ShapeMatchPureTranslation()` | 46 |  |
| `static void TestR3ShapeMatchRecoversRotation()` | 61 |  |
| `static void TestR3SatSeparatedBoxes()` | 83 |  |
| `static void TestR3SatOverlapDepthAndNormal()` | 91 |  |
| `static void TestR3SatRotatedBoxUsesCrossAxes()` | 101 |  |
| `static void TestR3FluidRigidSurfaceVelocity()` | 112 |  |
| `static void TestR3FluidRigidBoundaryProjection()` | 128 |  |
| `static void TestR3IslandSplitAndSleep()` | 146 |  |
| `static void TestR3ReactionBalancing()` | 160 |  |
| `static void TestR3ArrheniusMonotonicAndConservation()` | 184 |  |
| `static void TestR3FixedClockStepsAndAlpha()` | 220 |  |
| `static void TestR3WorldFixedStepAndCovarianceParity()` | 234 |  |

### 源文件 `YamaEngine.Tests/RealityPhysicsThirteenthTests.cs`

该文件 401 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityPhysicsThirteenthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RealityPhysicsThirteenthTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第十三轮回归（14 项）：割线加速 CA、两体有效质量矩阵、摩擦锥缩减。 / 全部进入现有 build.yml 的 Test step 真实执行。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR13SecantZeroAngularMomentumMatchesAmCa()` | 35 |  |
| `static void TestR13SecantMatchesAmCaWithAngularMomentum()` | 52 |  |
| `static void TestR13SecantAccelerationMechanismIsTriggered()` | 81 |  |
| `static void TestR13SecantIsDeterministic()` | 123 |  |
| `static void TestR13SecantSeparatedBodiesReturnMinusOne()` | 140 |  |
| `static void TestR13SecantEarliestToiAllPicksSmallest()` | 155 |  |
| `static void TestR13EffectiveMassGrowsWithLeverArm()` | 181 |  |
| `static void TestR13EffectiveMassRespectsAnisotropicInertia()` | 211 |  |
| `static void TestR13FrictionConeProjectionAndMembership()` | 236 |  |
| `static void TestR13TangentialConeScaleIsBoundedByMu()` | 258 |  |
| `static void TestR13WeightedContactRowIs18DAndDeterministic()` | 276 |  |
| `static void TestR13ReduceByEffectiveMassIsBoundedAndDeterministic()` | 296 |  |
| `static void TestR13EffectiveMassChangesSelection()` | 330 |  |
| `static void TestR13SecantPipelineSwitchDefaultOffAndNoRegression()` | 365 |  |

### 源文件 `YamaEngine.Tests/RealityPhysicsTwelfthTests.cs`

该文件 357 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityPhysicsTwelfthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RealityPhysicsTwelfthTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第十二轮回归（14 项）：角动量版 CA、参考面候选修正、18D 接触 Jacobian 缩减。 / 全部进入现有 build.yml 的 Test step 真实执行。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR12AmOrientationMatchesRigidBodyUnderAnisotropicInertia()` | 36 |  |
| `static void TestR12AmOrientationPrecessesWhileConstantOmegaDoesNot()` | 55 |  |
| `static void TestR12AmCaZeroSpinMatchesFullRotationalCa()` | 71 |  |
| `static void TestR12AmCaIsDeterministic()` | 87 |  |
| `static void TestR12AmCaSeparatedBodiesReturnMinusOne()` | 104 |  |
| `static void TestR12AmCaNeverMissesWhenConservativeSweepReportsHit()` | 119 |  |
| `static void TestR12AmCaEarliestToiAllPicksSmallest()` | 148 |  |
| `static void TestR12FaceCandidatesNeverIncludeOppositeSide()` | 174 |  |
| `static void TestR12FaceCandidatesStillInsideOwnReferenceFace()` | 195 |  |
| `static void TestR12ContactJacobianRowHasTangentLeverArms()` | 220 |  |
| `static void TestR12ContactJacobianReductionDiffersFromWrench()` | 241 |  |
| `static void TestR12MultiFaceBuildIsDeterministicAfterCandidateFix()` | 300 |  |

### 源文件 `YamaEngine.Tests/RemoteInspectorTests.cs`

该文件 233 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.IO`, `System.Text.Json`, `YamaEngine.Editor.CodeOss`

#### `YamaEngine.Tests.RemoteInspectorTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RemoteInspectorTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第二十七轮回归（10 项）：E8 远程检查器。 / 覆盖属性注册表「改动不持久化」硬语义、schema 六类消息的服务端分发、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR27InspectorStoreRegistersAndSnapshots()` | 37 |  |
| `static void TestR27SetPropertyMutatesMemoryButNeverPersists()` | 53 |  |
| `static void TestR27SetPropertyOnMissingNodeFailsExplicitly()` | 66 |  |
| `static void TestR27InspectNodeDispatchReturnsProperties()` | 79 |  |
| `static void TestR27SetPropertyDispatchReportsNotPersisted()` | 106 |  |
| `static void TestR27UnknownTypeAndMalformedJsonFailClosed()` | 123 |  |
| `static void TestR27WatchAndPauseAndLocalsDispatch()` | 138 |  |
| `static void TestR27ServeOneOverFrameChannelRoundtrip()` | 160 |  |
| `static void TestR27EditorEngineAdapterOfflineFallback()` | 190 |  |
| `static void TestR27NamedPipeHostCreatesRealStreams()` | 205 |  |

### 源文件 `YamaEngine.Tests/RenderTests.cs`

该文件 801 行；下列 1 个类型声明。
文件级 using（11）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.ECS`, `YamaEngine.Modeling`, `YamaEngine.RHI`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.RenderTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RenderTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：40
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestRenderSceneBuilderCreatesStableSnapshot(string tempRoot)` | 17 |  |
| `static void TestNullRenderDeviceReturnsFrameStats(string tempRoot)` | 62 |  |
| `static void TestRenderGraphCompilesPassDependencies()` | 85 |  |
| `static void TestRenderGraphDetectsCyclicResourceDependencies()` | 116 |  |
| `static void TestRenderGraphReportsResourceLifetimesAndStats()` | 131 |  |
| `static void TestNullRenderDeviceExecutesCompiledRenderGraph()` | 143 |  |
| `static void TestHzbOcclusionBufferRejectsHiddenBounds()` | 168 |  |
| `static void TestGpuDrivenDrawListBuildsVisibleCommands()` | 186 |  |
| `static void TestSparseShadowAtlasSchedulerAllocatesPagesByLightPriority()` | 221 |  |
| `static void TestAdvancedVisibilityWritesFrameStats()` | 239 |  |
| `static void TestGpuDrivenDrawListSortsBySortKey()` | 274 | summary>GpuDrivenDrawListBuilder 无 HZB 时应按 SortKey 升序排列命令。</summary> |
| `static void TestSparseShadowAtlasSchedulerSkipsZeroPageRequest()` | 294 | summary>SparseShadowAtlasScheduler 应跳过 0 页请求，只分配真实请求。</summary> |
| `static void TestSparseShadowAtlasSchedulerRejectsInvalidBudget()` | 312 | summary>SparseShadowAtlasScheduler 应拒绝非法预算（0 或负数）。</summary> |
| `static void TestVirtualGeometryBuilderCreatesMeshClusters()` | 320 |  |
| `static void TestVirtualGeometryLodSelectorChoosesLowerDetailAtDistance()` | 333 |  |
| `static void TestVirtualGeometryDrawListUsesHzbOcclusion()` | 345 |  |
| `static void TestHaltonSequenceMatchesKnownValues()` | 366 |  |
| `static void TestYCoCgColorSpaceRoundTrips()` | 379 |  |
| `static void TestOctahedralParameterizationRoundTripsUnitVectors()` | 395 |  |
| `static void TestLumenProbeSHReconstructsUniformRadiance()` | 406 |  |
| `static void TestDecalProjectorComputesWorldToLocalMapping()` | 432 |  |
| `static void TestDecalLifecycleFadesOutAndExpires()` | 454 |  |
| `static void TestDecalSorterOrdersFarToNearForBackToFront()` | 473 |  |
| `static void TestMaterialInstanceResolvesOverridesAndFallbacks()` | 493 |  |
| `static void TestMaterialAssetComputeTextureFlags()` | 520 |  |
| `static void TestNaniteQEMPlaneZeroError()` | 538 |  |
| `static void TestGGXBrdfAnalyticValues()` | 556 |  |
| `static void TestVirtualGeometryLodSelectorPicksLodByError()` | 572 |  |
| `static void TestReSTIRTemporalReservoirRis()` | 599 |  |
| `static void TestReSTIRLightTreeCdfSampling()` | 626 |  |
| `static void TestReSTIRReservoirWeightAndAcceptance()` | 651 |  |
| `static void TestHzbHierarchicalDepthPyramid()` | 675 |  |
| `static void TestExponentialHeightFogDensityAndTransmittance()` | 703 |  |
| `static void TestHenyeyGreensteinPhaseFunction()` | 718 |  |
| `static void TestGpuInstanceDataFromTransform()` | 734 |  |
| `static void TestRayMarcherEscapesScreenAndHitsWall()` | 755 |  |
| `override RHIResourceState CurrentState` | 788 |  |
| `override string Name` | 789 |  |
| `override ulong AllocatedBytes` | 790 |  |
| `override void Dispose()` | 791 |  |

### 源文件 `YamaEngine.Tests/ReplicationGraphTests.cs`

该文件 172 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Net`, `System.Numerics`, `YamaEngine.Network`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.ReplicationGraphTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/ReplicationGraphTests.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>复制图 / 兴趣管理验证套件（对齐 UE Replication Graph）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestRelevanceByDistance()` | 26 | summary>距离相关性: 仅视野内连接相关, 超出 viewRadius+objectRadius 不相关。</summary> |
| `static void TestAlwaysRelevantObject()` | 47 | summary>常相关对象应发送给所有连接 (无视距离)。</summary> |
| `static void TestAlwaysRelevantToConnection()` | 63 | summary>恒相关连接 (所有者/观战) 即使超距仍相关。</summary> |
| `static void TestConnectionMoveUpdatesRelevance()` | 82 | summary>连接移动后相关性应更新。</summary> |
| `static void TestObjectMoveUpdatesRelevance()` | 99 | summary>对象移动后相关性应更新。</summary> |
| `static void TestAverageRelevantConnections()` | 113 | summary>平均相关连接统计应反映兴趣裁剪。</summary> |
| `static void TestReplicatorGatesByInterest()` | 135 | summary>NetworkObjectReplicator 兴趣门控: 设图后仅相关连接被发送。</summary> |
| `Vector3 Position` | 169 |  |

### 源文件 `YamaEngine.Tests/RepoContractTests.cs`

该文件 840 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Text.Json`, `Xunit`, `YamaEngine.Editor.CodeOss`

#### `YamaEngine.Tests.RepoContractTests`

- 类别：`public class`
- 声明位置：`YamaEngine.Tests/RepoContractTests.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：37
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 仓库契约门禁（xUnit [Fact]，进入现有 build.yml 的 Test step）。 / 背景：本轮探测确认推送 token 的 scope 仅为 `repo`，写入

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void TestCapabilityMatrixIsWellFormed()` | 52 |  |
| `void TestAllJsonSchemasAreValid()` | 71 |  |
| `void TestTemplatesAndExportContractsAreValid()` | 102 |  |
| `void TestRequiredDocumentationExists()` | 158 |  |
| `void TestScriptAbiIsCompiledIntoSameAssembly()` | 174 |  |
| `void TestSelfResearchBoundarySpdxCoversEveryPackageReference()` | 183 |  |
| `void TestCodeOssUpstreamLockPinnedAndCleanProduct()` | 206 |  |
| `void TestTuanCliIntegrationContract()` | 231 |  |
| `void TestNoForeignEngineCopyrightHeadersInSources()` | 255 |  |
| `void TestThirdPartyInventoryMatchesCsprojAndSubmodule()` | 281 |  |
| `void TestCodeOssMinimalProfileIsPinnedAndTuanIsCallable()` | 319 |  |
| `void TestRound20EngineSideBridgeExposesMinimalBuild()` | 365 |  |
| `void TestRound21YamaFirstLanguageProfileIsEnforced()` | 406 |  |
| `void TestRound22YamaScriptDeclarationRestoresBindingAbi()` | 439 |  |
| `void TestRound23RuntimeLoaderConsumesProjectDeclarations()` | 468 |  |
| `void TestRound29HostSessionAndViewModelAreWired()` | 495 |  |
| `void TestRound28CameraSyncLoopIsWired()` | 542 |  |
| `void TestRound27RemoteInspectorPipeAndProtocolAreWired()` | 596 |  |
| `void TestRound26BreakpointUiAndDapLoopAreWired()` | 639 |  |
| `double Speed = 3.5` | 687 |  |
| `void TestRound25FixedStepClockIsDeterministicAndFreezesOnPause()` | 691 |  |
| `int ProcessCalls` | 746 |  |
| `int PhysicsCalls` | 747 |  |
| `void OnReady()` | 748 |  |
| `void OnProcess(double deltaSeconds)` | 749 |  |
| `void OnPhysics(double deltaSeconds)` | 750 |  |
| `void OnDestroy()` | 751 |  |
| `void TestRound24EngineSystemsDrivesScriptHostInRealFrameLoop()` | 755 |  |
| `int ReadyCalls` | 806 |  |
| `int ProcessCalls` | 807 |  |
| `int PhysicsCalls` | 808 |  |
| `int DestroyCalls` | 809 |  |
| `void OnReady()` | 810 |  |
| `void OnProcess(double deltaSeconds)` | 811 |  |
| `void OnPhysics(double deltaSeconds)` | 812 |  |
| `void OnDestroy()` | 813 |  |
| `void TestNoForeignEngineSourceUrlsInWholeSources()` | 817 |  |

### 源文件 `YamaEngine.Tests/ResourceSaverTests.cs`

该文件 208 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.ResourceSaverTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/ResourceSaverTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Dictionary<string, string> Files = new(StringComparer.OrdinalIgnoreCase)` | 39 |  |
| `void Write(string path, string data)` | 40 |  |
| `bool Exists(string path)` | 41 |  |
| `Resource Load(string path, GodotResourceLoader loader)` | 42 |  |
| `readonly Dictionary<string, string> Files = new(StringComparer.OrdinalIgnoreCase)` | 52 |  |
| `void Write(string path, string data)` | 53 |  |
| `bool Exists(string path)` | 54 |  |
| `Resource Load(string path, GodotResourceLoader loader)` | 55 |  |
| `static void TestTextSerializerRoundTrip()` | 60 |  |
| `static void TestTextSerializerEscaping()` | 71 |  |
| `static void TestTextSerializerEmpty()` | 81 |  |
| `static void TestRegisterSerializer()` | 90 |  |
| `static void TestSaveWritesAndSetsPath()` | 101 |  |
| `static void TestSaveRoundTripViaLoader()` | 115 |  |
| `static void TestSaveUnregisteredTypeThrows()` | 131 |  |
| `static void TestSaveNullArguments()` | 142 |  |
| `static void TestSerializerWrongTypeThrows()` | 156 |  |
| `static void TestMultipleSavesOverwrite()` | 165 |  |
| `static void TestRoundTripStable()` | 177 |  |
| `static void TestSaveMultipleResources()` | 192 |  |

### 源文件 `YamaEngine.Tests/ResourceTests.cs`

该文件 177 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.IO`, `YamaEngine.Assets`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.ResourceTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/ResourceTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 20 |  |
| `bool Disposed` | 21 |  |
| `void Dispose()` | 22 |  |
| `static void TestCacheAddGetReturnsSameInstance()` | 26 |  |
| `static void TestCacheMissReturnsNull()` | 39 |  |
| `static void TestCacheEvictsLeastRecentlyUsed()` | 48 |  |
| `static void TestCacheReAddUpdatesExisting()` | 74 |  |
| `static void TestCacheRemoveDisposesResource()` | 87 |  |
| `static void TestCacheEvictionDisposesResource()` | 104 |  |
| `static void TestCacheClearDisposesAll()` | 117 |  |
| `static void TestCacheTotalSizeBytesAccumulates()` | 131 |  |
| `static void TestCachePathNormalization()` | 143 |  |
| `static void TestCacheUnlimitedCapacity()` | 157 |  |
| `static void TestCachePlainObjectNoDisposeCrash()` | 169 |  |

### 源文件 `YamaEngine.Tests/RigidBody2DRotationTests.cs`

该文件 244 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.RigidBody2DRotationTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RigidBody2DRotationTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestDiscInertia()` | 57 |  |
| `static void TestRectInertia()` | 64 |  |
| `static void TestInertiaOverride()` | 72 |  |
| `static void TestApplyAngularImpulse()` | 82 |  |
| `static void TestAngularImpulseAccumulates()` | 92 |  |
| `static void TestApplyTorque()` | 101 |  |
| `static void TestTorqueAccumulates()` | 109 |  |
| `static void TestIntegrateRotation()` | 118 |  |
| `static void TestRotationTwoSteps()` | 127 |  |
| `static void TestEccentricImpulse()` | 139 |  |
| `static void TestEccentricImpulseDirection()` | 150 |  |
| `static void TestEccentricImpulseNoTorque()` | 159 |  |
| `static void TestNoShapeInfiniteInertia()` | 169 |  |
| `static void TestInertiaOverrideZeroFallsBack()` | 178 |  |
| `static void TestWorldStepRotates()` | 186 |  |
| `static void TestApplyAngularImpulseThenStep()` | 198 |  |
| `static void TestAngularSleep()` | 210 |  |
| `static void TestNoSleepWhenSpinning()` | 223 |  |
| `static void TestWakeUpRestoresRotation()` | 236 |  |

### 源文件 `YamaEngine.Tests/RigidBody2DTests.cs`

该文件 259 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.RigidBody2DTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RigidBody2DTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestGravityIntegration()` | 35 |  |
| `static void TestGravityScaleZero()` | 46 |  |
| `static void TestApplyImpulse()` | 54 |  |
| `static void TestApplyForce()` | 63 |  |
| `static void TestWeight()` | 71 |  |
| `static void TestLandInelastic()` | 79 |  |
| `static void TestBounceElastic()` | 90 |  |
| `static void TestFrictionTangent()` | 100 |  |
| `static void TestSleepOnLowVelocity()` | 111 |  |
| `static void TestNoSleepWhenDisabled()` | 122 |  |
| `static void TestWorldFreeFall()` | 132 |  |
| `static void TestWorldBounce()` | 151 |  |
| `static void TestWorldRestsOnFloor()` | 181 |  |
| `static void TestCollisionMaskFilter()` | 210 |  |
| `static void TestSleepingSkipsStep()` | 239 |  |

### 源文件 `YamaEngine.Tests/RpcEndToEndTests.cs`

该文件 203 行；下列 2 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Network`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.RpcEndToEndTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/RpcEndToEndTests.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>RPC 端到端闭环验证套件。</summary>

#### `YamaEngine.Tests.RpcEchoTarget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/RpcEndToEndTests.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>RPC 目标对象（实例 + 静态方法，标记 [Rpc]）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int DamageApplied` | 23 |  |
| `string? LastMessage` | 24 |  |
| `float LastValue` | 25 |  |
| `Vector3 LastPosition` | 26 |  |
| `static int StaticCalls` | 27 |  |
| `void ApplyDamage(int amount)` | 30 |  |
| `void SetMessage(string message, float value)` | 33 |  |
| `void SetPosition(Vector3 position)` | 40 |  |
| `static void StaticPing(int tick)` | 43 |  |
| `static void TestRpcIntParameterInvokesInstance()` | 77 | summary>int 参数 RPC：BuildPayload → ReceiveAndExecute → 实例方法真实调用。</summary> |
| `static void TestRpcStringFloatParametersInvokeInstance()` | 91 | summary>string + float 多参数 RPC。</summary> |
| `static void TestRpcVector3ParameterInvokesInstance()` | 104 | summary>Vector3 参数 RPC。</summary> |
| `static void TestRpcStaticMethodInvokedWithoutTarget()` | 118 | summary>静态 RPC 方法无需目标实例。</summary> |
| `static void TestRpcMissingTargetResolverReportsError()` | 135 | summary>未注册 TargetResolver 时，实例 RPC 应上报错误而非静默失败。</summary> |
| `static void TestRpcUnresolvedTargetReportsError()` | 155 | summary>TargetResolver 无法解析目标实例时应上报错误。</summary> |
| `static void TestRpcCallStatsTracked()` | 175 | summary>调用统计：GetCallStats 记录发送字节与接收次数。</summary> |
| `static void TestBuildPayloadEncodesMethodId()` | 189 | summary>BuildPayload 与 SendRpc 共用序列化路径：负载为 methodId + 参数。</summary> |

### 源文件 `YamaEngine.Tests/RuntimeInfrastructureTests.cs`

该文件 165 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `YamaEngine.Build`, `YamaEngine.Diagnostics`, `YamaEngine.Testing`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.RuntimeInfrastructureTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RuntimeInfrastructureTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAdvancedUILayoutSolvesFlexibleRowsAndColumns()` | 13 |  |
| `static void TestStyleCascadeResolvesVariablesStatesAndSpecificity()` | 32 |  |
| `static void TestEventRouterCapturesTargetsBubblesAndStopsPropagation()` | 47 |  |
| `static void TestAnimationTimelineSamplesEasingAndLoops()` | 66 |  |
| `static void TestProfilerAggregatesSamplesAndExportsPercentiles()` | 77 |  |
| `static void TestStructuredLoggerRedactsAndRoutesEntries()` | 91 |  |
| `static void TestCrashReporterBuildsDeterministicBundle()` | 104 |  |
| `static void TestAutomationRunnerFiltersRetriesAndReports()` | 118 |  |
| `static void TestBenchmarkRunnerWarmsUpMeasuresAndComparesBaseline()` | 135 |  |
| `static void TestBuildValidationAndCodeHealthDetectActionableIssues()` | 147 |  |

### 源文件 `YamaEngine.Tests/RuntimeRealismTests.cs`

该文件 176 行；下列 1 个类型声明。
文件级 using（1）：`YamaEngine.ECS`

#### `YamaEngine.Tests.RuntimeRealismTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RuntimeRealismTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int Run()` | 13 |  |

### 源文件 `YamaEngine.Tests/RuntimeTests.cs`

该文件 380 行；下列 1 个类型声明。
文件级 using（12）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.Build`, `YamaEngine.Input`, `YamaEngine.Rendering`, `YamaEngine.Runtime`, `YamaEngine.Scenes`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.RuntimeTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/RuntimeTests.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestRuntimeSceneLoaderLoadsExportedDemoPackage(string tempRoot)` | 18 |  |
| `static void TestRuntimeSceneLoaderReportsMissingPackageFiles(string tempRoot)` | 56 |  |
| `static void TestRuntimeGameLoopTicksComponentsAndRendersFrame()` | 69 |  |
| `static void TestRuntimeGameLoopRunsFixedStepsWithAccumulator()` | 103 |  |
| `static void TestRuntimeGameLoopDropsExcessAccumulatedTime()` | 143 |  |
| `static void TestRuntimeGameLoopAdvancesTotalTimeAcrossFrames()` | 173 |  |
| `static void TestRuntimeGameLoopSamplesInputBeforeComponents()` | 208 |  |
| `static void TestRuntimeGameLoopReportsInputFrameStats()` | 245 |  |
| `static void TestRuntimeLifecycleBridgeCreatesAndSyncsEcsEntity()` | 279 |  |
| `static void TestRuntimeCoroutineAndStateMachineAdvanceDeterministically()` | 307 |  |
| `static void TestRuntimeSaveGameStoreRoundtripsVariablesAndObjectTransforms()` | 348 |  |

### 源文件 `YamaEngine.Tests/SceneObjectTests.cs`

该文件 983 行；下列 2 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Core`, `YamaEngine.GameFramework`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.SceneObjectTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/SceneObjectTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Tests`

#### `YamaEngine.Tests.CounterComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/SceneObjectTests.cs:17`
- 继承/泛型尾缀：`: ComponentReal`
- 公开/受保护成员：49
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EnableCalls, DisableCalls, UpdateCalls, AwakeCalls` | 19 |  |
| `override void Awake()` | 20 |  |
| `override void OnEnable()` | 21 |  |
| `override void OnDisable()` | 22 |  |
| `override void Update(float dt)` | 23 |  |
| `static void TestSetActiveTogglesEnableDisable()` | 27 |  |
| `static void TestInactiveSkipsUpdate()` | 50 |  |
| `static void TestInstantiateDeepCopiesHierarchy()` | 70 |  |
| `static void TestInstantiateIsIndependent()` | 106 |  |
| `static void TestFindObjectsOfTypeFiltersActiveAndType()` | 119 |  |
| `static void TestFindComponentsOfTypeReturnsInstances()` | 149 |  |
| `static void TestPoolGetReleaseReusesInstance()` | 165 |  |
| `static void TestPoolRespectsMaxSize()` | 193 |  |
| `static void TestGroupMembershipAndQuery()` | 210 |  |
| `static void TestGroupInactiveExcludedFromQuery()` | 244 |  |
| `static void TestSignalConnectEmitOrder()` | 262 |  |
| `static void TestSignalOneShotAndArgs()` | 279 |  |
| `static void TestSignalDisconnectAndHasSignal()` | 301 |  |
| `static void TestTimerOneShotEmitsAndStops()` | 318 |  |
| `static void TestTimerLoopRestarts()` | 349 |  |
| `static void TestTimerStopCancelsWithoutFire()` | 373 |  |
| `static void TestTimerWaitTimeChangeResetsCountdown()` | 393 |  |
| `static void TestPackedSceneInstantiateIndependent()` | 416 |  |
| `static void TestPackedSceneInstantiateMultiple()` | 439 |  |
| `static void TestTweenEaseKnownValues()` | 456 |  |
| `static void TestTweenFloatStepEasedProgress()` | 475 |  |
| `static void TestTweenSequentialSteps()` | 497 |  |
| `static void TestTweenCallbackStep()` | 523 |  |
| `static void TestTweenLoops()` | 541 |  |
| `static void TestTweenPauseResume()` | 559 |  |
| `static void TestDeferredCallFlushesAtEndOfFrame()` | 583 |  |
| `static void TestDeferredCallPreservesOrder()` | 597 |  |
| `static void TestDeferredCallWithArgs()` | 613 |  |
| `static void TestDeferredCallNoReentrantFlush()` | 623 |  |
| `static void TestDeferredCallExceptionDoesNotBlockQueue()` | 643 |  |
| `static void TestDeferredCallSafeSceneMutation()` | 655 |  |
| `static void TestProcessModePausableSkipsWhenPaused()` | 670 |  |
| `static void TestProcessModeAlwaysRunsWhenPaused()` | 696 |  |
| `static void TestProcessModeWhenPausedOnlyRunsWhenPaused()` | 718 |  |
| `static void TestProcessModeDisabledNeverRuns()` | 742 |  |
| `static void TestProcessModeInheritDefaultsToPausable()` | 768 |  |
| `static void TestProcessModeInactiveOverridesAlways()` | 792 |  |
| `static void TestAnimationPlayerPlayOnceFinishesAndEmits()` | 810 |  |
| `static void TestAnimationPlayerLoopWrapsWithoutFinish()` | 836 |  |
| `static void TestAnimationPlayerPauseResumeHoldsPosition()` | 860 |  |
| `static void TestAnimationPlayerSpeedScaleScalesAdvance()` | 887 |  |
| `static void TestAnimationPlayerSeekJumpsPosition()` | 912 |  |
| `static void TestAnimationPlayerQueuePlaysNextAfterFinish()` | 930 |  |
| `static void TestAnimationPlayerValueTrackEmitsValueChanged()` | 956 |  |

### 源文件 `YamaEngine.Tests/SceneTests.cs`

该文件 42 行；下列 1 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.Scenes`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.SceneTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/SceneTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSceneSerializerSaveLoadRoundtrip(string tempRoot)` | 14 |  |

### 源文件 `YamaEngine.Tests/SceneTreeTests.cs`

该文件 474 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.GameFramework`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.SceneTreeTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/SceneTreeTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：41
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AwakeCalls, StartCalls, EnableCalls, DisableCalls, UpdateCalls, DestroyCalls` | 22 |  |
| `float LastDt` | 23 |  |
| `override void Awake()` | 25 |  |
| `override void Start()` | 26 |  |
| `override void OnEnable()` | 27 |  |
| `override void OnDisable()` | 28 |  |
| `override void Update(float dt)` | 29 |  |
| `override void OnDestroy()` | 30 |  |
| `int Value` | 37 |  |
| `readonly System.Collections.Generic.List<string> Log = new()` | 43 |  |
| `int UpdateCalls, OnDestroyCalls` | 44 |  |
| `float LastDt` | 45 |  |
| `OrderComponent(string name)` | 47 |  |
| `override void Awake()` | 48 |  |
| `override void Start()` | 49 |  |
| `override void OnEnable()` | 50 |  |
| `override void OnDisable()` | 51 |  |
| `override void Update(float dt)` | 52 |  |
| `override void OnDestroy()` | 53 |  |
| `static void TestRootTransformIdentity()` | 64 |  |
| `static void TestChildWorldPositionComposesParent()` | 80 |  |
| `static void TestChildRotationPropagatesFromParent()` | 95 |  |
| `static void TestChildScalePropagatesFromParent()` | 112 |  |
| `static void TestWorldPositionStaysOnReparent()` | 127 |  |
| `static void TestHierarchyTraversal()` | 148 |  |
| `static void TestCycleReparentForbidden()` | 174 |  |
| `static void TestUnparentReturnsToRoot()` | 195 |  |
| `static void TestTransformPointRoundTrip()` | 213 |  |
| `static void TestComponentUniquenessEnforced()` | 227 |  |
| `static void TestAllowMultipleComponents()` | 241 |  |
| `static void TestComponentAwakeRunsOnAdd()` | 255 |  |
| `static void TestComponentRemoveCallsDestroy()` | 266 |  |
| `static void TestComponentQueryAPI()` | 284 |  |
| `static void TestGameObjectMetadata()` | 297 |  |
| `static void TestSceneInitializeRunsAwakeThenStart()` | 312 |  |
| `static void TestSceneUpdateDrivesComponents()` | 345 |  |
| `static void TestSceneDestroyCallsOnDestroy()` | 361 |  |
| `static void TestSceneFindGameObjectRecursive()` | 390 |  |
| `static void TestSceneFindGameObjectsWithTag()` | 409 |  |
| `static void TestSceneFindGameObjectsInLayer()` | 438 |  |
| `static void TestSceneAllGameObjectsRecursiveCount()` | 457 |  |

### 源文件 `YamaEngine.Tests/SceneWorldDepthTests.cs`

该文件 520 行；下列 2 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `YamaEngine.ECS`, `YamaEngine.GameFramework`, `YamaEngine.Scenes`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CountingSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/SceneWorldDepthTests.cs:20`
- 继承/泛型尾缀：`: SystemBaseReal`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int UpdateCount` | 22 |  |
| `float LastDt` | 23 |  |
| `bool Created, Destroyed` | 24 |  |
| `override void OnCreate()` | 25 |  |
| `override void OnDestroy()` | 26 |  |
| `override void OnUpdate(float dt)` | 27 |  |

#### `YamaEngine.Tests.SceneWorldDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/SceneWorldDepthTests.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSceneManagerNewScene()` | 37 | summary>NewScene 清空当前场景并重置 IsDirty/Path。</summary> |
| `static void TestSceneManagerLoadSaveRoundtrip()` | 56 | summary>LoadScene(SceneData) 重建实体 + SaveCurrentScene 落盘 + 重载 round-trip。</summary> |
| `static void TestSceneManagerSwitchPopStack()` | 112 | summary>SwitchScene 压栈 + PopScene 恢复，ClearSceneStack 清空栈。</summary> |
| `static void TestSceneManagerPushSubAndInstantiate()` | 161 | summary>PushSubScene 不清空 ECS；InstantiateScene 追加实体。</summary> |
| `static void TestSceneManagerAutoSaveAndTrySave()` | 192 | summary>AutoSaveNow 立即落盘；TrySaveCurrentScene 错误不抛。</summary> |
| `static void TestWorldRealDefaults()` | 223 | summary>WorldReal.Create 默认 5 个系统组，按序为 Initialization/PreUpdate/Update/PostUpdate/Presentation。</summary> |
| `static void TestWorldRealAddSystemAndUpdate()` | 239 | summary>AddSystem 注册 + OnCreate 触发 + OnUpdate 计数。</summary> |
| `static void TestWorldRealFixedStep()` | 256 | summary>固定步长累积器：dt 小于 FixedDeltaTime 时不步进，累积到阈值才步进。</summary> |
| `static void TestWorldRealPauseAndTimeScale()` | 279 | summary>暂停 TimeScale=0 / IsPaused 时 DeltaTime 与 FrameCount 行为。</summary> |
| `static void TestWorldRealStartStop()` | 301 | summary>Start/Stop 触发事件 + 重复 Start 幂等。</summary> |
| `static void TestWorldRealQueryCache()` | 323 | summary>GetOrCreateQuery 缓存命中：同参数返回同一实例。</summary> |
| `static void TestWorldManagerDefaults()` | 339 | summary>构造时自动创建 DefaultWorld；CreateWorld 名字唯一化。</summary> |
| `static void TestWorldManagerUpdateAll()` | 363 | summary>UpdateAll 只更新 IsRunning=true 的 World。</summary> |
| `static void TestWorldManagerTransferEntity()` | 381 | summary>TransferEntity 跨 World 复制实体名与组件数据。</summary> |
| `static void TestSceneManagerRealSingle()` | 412 | summary>LoadScene Single 卸载旧场景、加载新场景并自动激活。</summary> |
| `static void TestSceneManagerRealAdditiveAndSetActive()` | 429 | summary>LoadScene Additive 叠加场景不卸载主场景；SetActiveScene 手动切换。</summary> |
| `static void TestSceneManagerRealUnloadAdditive()` | 453 | summary>UnloadAdditive 仅卸载最后加载的叠加场景，保留主场景。</summary> |
| `static void TestSceneManagerRealEvents()` | 468 | summary>事件顺序：OnSceneLoaded/OnActiveSceneChanged/OnSceneUnloaded 均触发。</summary> |
| `static void TestSceneManagerRealSceneDataProvider()` | 493 | summary>SceneDataProvider 注入 JSON 数据 → 场景反序列化出 GameObject 层级。</summary> |

### 源文件 `YamaEngine.Tests/ScriptAbiTests.cs`

该文件 138 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `YamaEngine.Scripting.Abi`

#### `YamaEngine.Tests.ScriptAbiTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/ScriptAbiTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / L2 绑定 ABI 的确定性自检。不依赖 xunit / 文件 / GPU / 网络， / 由 XunitAdapter 反射发现 public static void Test* 并执行。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestScriptVariantRoundtrip()` | 18 |  |
| `static void TestNodeHandleTableLifecycle()` | 32 |  |
| `static void TestPropertyBagMigration()` | 45 |  |
| `static void TestPropertyBagReflectionCapture()` | 59 |  |
| `static void TestSignalBusIsolation()` | 71 |  |
| `static void TestLifecycleDispatcherIsolation()` | 86 |  |
| `static void TestScriptRegistryAndBinding()` | 96 |  |
| `int Ready` | 123 |  |
| `void OnReady()` | 124 |  |
| `void OnProcess(double deltaSeconds)` | 125 |  |
| `void OnPhysics(double deltaSeconds)` | 126 |  |
| `void OnDestroy()` | 127 |  |
| `void OnReady()` | 132 |  |
| `void OnProcess(double deltaSeconds)` | 133 |  |
| `void OnPhysics(double deltaSeconds)` | 134 |  |
| `void OnDestroy()` | 135 |  |

### 源文件 `YamaEngine.Tests/SculptTests.cs`

该文件 75 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.Modeling`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.SculptTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/SculptTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSculptInflateBrushMovesVerticesAlongNormals()` | 13 |  |
| `static void TestSculptSmoothBrushReducesSurfaceNoise()` | 32 |  |
| `static void TestSculptGrabBrushMovesVerticesWithFalloffAndMask()` | 52 |  |

### 源文件 `YamaEngine.Tests/SelfCheckTests.cs`

该文件 54 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Linq`, `Xunit`

#### `YamaEngine.Tests.SelfCheckTests`

- 类别：`public class`
- 声明位置：`YamaEngine.Tests/SelfCheckTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 门禁元测试：证明 ABI 自检进入回归门禁，且已知限制看板字段完整、条目受控、 / 已修用例不会被悄悄藏回去。这是 CI 绿灯可信度的结构性校验。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void TestAbiSelfChecksAreDiscovered()` | 14 |  |
| `void TestKnownLimitationsAreExplicitAndMinimal()` | 23 |  |
| `void TestAbiChecksAreNotSilentlySkipped()` | 47 |  |

### 源文件 `YamaEngine.Tests/ShaderCompileIntegrationTests.cs`

该文件 130 行；下列 1 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Text`, `YamaEngine.Build`, `YamaEngine.Materials`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.ShaderCompileIntegrationTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/ShaderCompileIntegrationTests.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>着色器编译集成验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestMaterialGraphCompilesToHlsl()` | 29 | summary>材质图 → ShaderGraphCompiler 应生成含入口点的真实 HLSL 源码。</summary> |
| `static void TestCookShaderProducesWellFormedBlob()` | 48 | summary>CookShader 应产出格式良好、可完整解析的着色器 blob。</summary> |
| `static void TestCookShaderVariantsDistinct()` | 77 | summary>不同 define 变体应产生不同的编译字节码。</summary> |
| `static void TestShaderCompileKeywordVariantDistinct()` | 89 | summary>不同启用关键字应产生不同的内容哈希（Permutation 变体）。</summary> |
| `static void TestShaderCacheHitOnSecondCompile()` | 104 | summary>同图同选项二次编译应命中 ShaderCache。</summary> |
| `static void TestCookShaderEmptyVariantListProducesHeaderOnly()` | 118 | summary>空变体列表 → 仅头部（magic + 0 变体）。</summary> |

### 源文件 `YamaEngine.Tests/ShaderGraphDepthTests.cs`

该文件 520 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Linq`, `System.Numerics`, `YamaEngine.ShaderGraph`, `YamaEngine.ShaderGraph.ShaderGraph = ShaderGraphType`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.ShaderGraphDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/ShaderGraphDepthTests.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAddNodeFillsDefaults()` | 60 | summary>AddNode 应填充 NodeType/Title 默认值，GetNode 按 ID 查找。</summary> |
| `static void TestRemoveNodeCascadesConnections()` | 74 | summary>RemoveNode 应级联移除相关连接；若为主节点则清空 OutputNodeId。</summary> |
| `static void TestTypeSame()` | 100 | summary>同类型兼容。</summary> |
| `static void TestTypeFloatBroadcast()` | 109 | summary>Float 可广播到任意向量维度（含 Matrix）。</summary> |
| `static void TestTypeHighToLowTruncate()` | 118 | summary>高维向量可截取到低维。</summary> |
| `static void TestTypeBoolNonTexture()` | 128 | summary>Bool 可连到非纹理类型；不能连到纹理/SamplerState。</summary> |
| `static void TestTypeTextureSameOnly()` | 138 | summary>纹理类型仅同型兼容；SamplerState 不兼容纹理。</summary> |
| `static void TestConnectSuccess()` | 150 | summary>类型兼容 → Connect 返回连接并写 dstPin.Connection。</summary> |
| `static void TestConnectIncompatibleTypes()` | 164 | summary>类型不兼容 → Connect 返回 null，不写入连接。</summary> |
| `static void TestConnectReplacesExisting()` | 177 | summary>输入引脚已有连接 → 新连接应替换旧的（单输入引脚）。</summary> |
| `static void TestConnectFanoutFromOutput()` | 194 | summary>输出引脚可扇出到多个不同输入引脚。</summary> |
| `static void TestDisconnect()` | 211 | summary>Disconnect 应按连接 ID 移除并返回 true。</summary> |
| `static void TestValidateMissingOutput()` | 232 | summary>缺主节点且无 OutputNodeId → 验证失败。</summary> |
| `static void TestValidateTypeMismatch()` | 244 | summary>类型不匹配的连接 → 验证报告类型错误（绕过 Connect 类型检查直接注入）。</summary> |
| `static void TestValidateCycleDetection()` | 267 | summary>HasCycle：正常 DAG 无循环；自环/反环 → true。</summary> |
| `static void TestValidateRequiredPin()` | 288 | summary>必需引脚未连接 → 验证报告必需引脚错误。</summary> |
| `static void TestValidateValidGraph()` | 303 | summary>合法图：所有必需引脚连接 + 类型匹配 + 无环 → IsValid。</summary> |
| `static void TestTopologicalSortOrder()` | 327 | summary>拓扑排序：上游节点在下游之前，仅含从主节点可达的节点。</summary> |
| `static void TestTopologicalSortNoOutput()` | 351 | summary>无主节点 → 拓扑排序返回空列表。</summary> |
| `static void TestCodeGenPbrMaster()` | 364 | summary>PBRMasterNode 生成 OUT.xxx 赋值，IsMasterNode=true。</summary> |
| `static void TestCodeGenFresnel()` | 384 | summary>FresnelNode 生成含 pow/dot/saturate 的 HLSL 表达式。</summary> |
| `static void TestCodeGenLerpDefaults()` | 398 | summary>LerpNode 生成 lerp(A, B, T) 表达式；未连接引脚回退默认值。</summary> |
| `static void TestCodeGenTextureSample()` | 413 | summary>TextureSampleNode 生成 Sample 调用并暴露 RGBA/R/G/B/A 输出。</summary> |
| `static void TestPrecisionPrefix()` | 438 | summary>PrecisionPrefix 影响 HLSL 类型前缀（half/float/double）。</summary> |
| `static void TestPropertyManagement()` | 456 | summary>AddProperty/GetProperty：按名称查找、DisplayName 回退 Name。</summary> |
| `static void TestPropertyHlslMapping()` | 477 | summary>ShaderProperty HlslType/HlslDefaultValue/ToPinType 映射。</summary> |
| `static void TestNodePreviewFactories()` | 500 | summary>NodePreviewData 工厂方法设置正确的 Mode 与值。</summary> |

### 源文件 `YamaEngine.Tests/ShaderMaterialTests.cs`

该文件 210 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.ShaderMaterialTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/ShaderMaterialTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestShaderDeclareUniform()` | 33 |  |
| `static void TestShaderDefaultMode()` | 45 |  |
| `static void TestShaderDeclareChain()` | 54 |  |
| `static void TestMaterialInitialState()` | 63 |  |
| `static void TestSetParameterMarksDirty()` | 73 |  |
| `static void TestGetParameterObject()` | 85 |  |
| `static void TestGetMissingReturnsNull()` | 94 |  |
| `static void TestGetParameterTyped()` | 101 |  |
| `static void TestColorParameter()` | 114 |  |
| `static void TestHasParameter()` | 126 |  |
| `static void TestRemoveParameter()` | 135 |  |
| `static void TestClearParameters()` | 147 |  |
| `static void TestTimeAdvance()` | 158 |  |
| `static void TestUpdateFrameMarksDirty()` | 167 |  |
| `static void TestChangeShaderMarksDirty()` | 177 |  |
| `static void TestManualDirty()` | 191 |  |
| `static void TestNullParameterThrows()` | 201 |  |

### 源文件 `YamaEngine.Tests/ShurikenParticleDepthTests.cs`

该文件 585 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Particles`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.ShurikenParticleDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/ShurikenParticleDepthTests.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：30
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestCurveConstant()` | 61 | summary>Constant 模式：始终返回固定值。</summary> |
| `static void TestCurveLinear()` | 71 | summary>Linear 模式：关键帧之间线性插值，t 越界后 Clamp。</summary> |
| `static void TestCurveLinearMultiKey()` | 85 | summary>Linear 多关键帧：3 点曲线中间段插值。</summary> |
| `static void TestCurveTwoConstants()` | 97 | summary>TwoConstants 模式：在 min/max 之间按随机因子取值。</summary> |
| `static void TestCurveBezier()` | 107 | summary>Bezier 模式：Hermite 插值，切线导出控制点。</summary> |
| `static void TestCurveBake()` | 118 | summary>Bake：烘焙采样数组，首尾值与曲线边界一致。</summary> |
| `static void TestColorCurveDefault()` | 135 | summary>ColorCurve 默认：RGBA 全为常量 1（白、不透明）。</summary> |
| `static void TestColorModuleDefaultAlphaFade()` | 150 | summary>ColorModuleV2 默认 ColorOverLifetime：Alpha 从 1 渐变到 0。</summary> |
| `static void TestColorCurveCustomGradient()` | 160 | summary>ColorCurve 自定义：红色渐变到蓝色。</summary> |
| `static void TestSOAAllocateSlot()` | 184 | summary>SOA 槽位分配：AllocateSlot 按顺序返回空闲位。</summary> |
| `static void TestSOAAliveFlags()` | 195 | summary>SOA IsAlive/MarkDead：标记语义正确。</summary> |
| `static void TestSOAClearRecount()` | 206 | summary>SOA Clear/RecountAlive：清空全部存活计数归零。</summary> |
| `static void TestSOAExhausted()` | 218 | summary>SOA 槽位耗尽：全满后返回 -1。</summary> |
| `static void TestEmitterRateEmission()` | 230 | summary>Emitter 速率发射：固定 rate + dt 累积。</summary> |
| `static void TestEmitterConeShape()` | 248 | summary>Emitter Cone 形状：粒子分布在锥体范围内。</summary> |
| `static void TestEmitterBoxShape()` | 277 | summary>Emitter Box 形状：粒子位置在 BoxExtents 内。</summary> |
| `static void TestEmitterBurst()` | 304 | summary>Emitter Burst 脉冲：到时间后一次性发射固定数量。</summary> |
| `static void TestLifetimeAgingKill()` | 325 | summary>Lifetime：粒子年龄增长，超过寿命后死亡。</summary> |
| `static void TestLifetimeNoKill()` | 346 | summary>Lifetime KillOnLifetimeEnd=false：超时不杀粒子。</summary> |
| `static void TestForceGravity()` | 364 | summary>Force 重力：速度按 -9.81*dt 累积。</summary> |
| `static void TestForceCustomDirection()` | 378 | summary>Force 自定义方向：X/Z 也可施加力。</summary> |
| `static void TestColorModuleFadeAlpha()` | 401 | summary>ColorModule：Alpha 随生命周期衰减。</summary> |
| `static void TestSizeModuleOverLifetime()` | 419 | summary>SizeModule：尺寸随生命周期曲线变化。</summary> |
| `static void TestSizeModuleIndependentAxes()` | 443 | summary>SizeModule AspectRatioLocked=false：X/Y 独立曲线。</summary> |
| `static void TestRotationIntegration()` | 470 | summary>Rotation：角速度积分旋转角。</summary> |
| `static void TestPipelineModuleOrdering()` | 488 | summary>Pipeline 模块排序：按 ExecutionOrder 升序执行。</summary> |
| `static void TestPipelineGetOrAdd()` | 507 | summary>Pipeline GetOrAdd：同名模块单例。</summary> |
| `static void TestPipelineEventQueue()` | 518 | summary>Pipeline 事件队列：Emitter Spawned 事件入队。</summary> |
| `static void TestEventQueueDispatch()` | 540 | summary>ParticleEventQueue Subscribe/Dispatch：事件派发到订阅者。</summary> |
| `static void TestPipelineFullUpdate()` | 559 | summary>集成：Emitter + Lifetime + Force + Color + Size 全管线 Update。</summary> |

### 源文件 `YamaEngine.Tests/SimulationBridgeTests.cs`

该文件 164 行；下列 1 个类型声明。
文件级 using（4）：`System.Numerics`, `YamaEngine.NPC.Runtime`, `YamaEngine.Physics.Reality`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.SimulationBridgeTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/SimulationBridgeTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSimBridgeHeatRequestsAreValidated()` | 12 |  |
| `static void TestSimBridgeBurstBecomesNpcThreatBelief()` | 27 |  |
| `static void TestSimBridgeChemPerceptIsValenced()` | 45 |  |
| `static void TestSimBridgeConservationGatePasses()` | 58 |  |
| `static void TestSimBridgeGateRejectsBadReport()` | 68 |  |
| `static void TestSimBridgeSnapshotRoundtripIsExact()` | 78 |  |
| `static void TestSimBridgeIsDeterministicFromSnapshot()` | 92 |  |
| `static void TestSimBridgeCellToWorldIsStable()` | 103 |  |
| `static void TestSimChaosRejectsNonFiniteAndStaysFinite()` | 114 |  |
| `static void TestSimChaosIsDeterministic()` | 123 |  |
| `static void TestSimBridgeEventsAreNeverBridgedTwice()` | 130 |  |
| `static void TestSimBridgeEventBacklogIsBoundedAndReported()` | 151 |  |

### 源文件 `YamaEngine.Tests/SkinningDepthTests.cs`

该文件 270 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Linq`, `System.Numerics`, `YamaEngine.Modeling`, `YamaEngine.Skinning`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.SkinningDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/SkinningDepthTests.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestValidateEmptySkeleton()` | 26 | summary>Skeleton.Validate：空骨架报错。</summary> |
| `static void TestValidateParentIndexOutOfRange()` | 35 | summary>Skeleton.Validate：父索引越界报错。</summary> |
| `static void TestValidateParentForwardRef()` | 45 | summary>Skeleton.Validate：父索引前向引用报错（父不能在自己之后）。</summary> |
| `static void TestValidateEmptyName()` | 56 | summary>Skeleton.Validate：空名报错。</summary> |
| `static void TestWorldMatrixHierarchy()` | 65 | summary>ComputeWorldMatrices：父子累积，子=局部×父世界。</summary> |
| `static void TestWorldMatrixRotationAccumulation()` | 81 | summary>ComputeWorldMatrices：旋转沿链累积。</summary> |
| `static void TestPoseRootMotion()` | 98 | summary>SkeletonPose.RootMotion：GetTranslationOffset 可设根位移。</summary> |
| `static void TestPoseTranslateAccumulates()` | 109 | summary>SkeletonPose.Translate：叠加根位移并传播到世界矩阵。</summary> |
| `static void TestPoseCopyFrom()` | 124 | summary>SkeletonPose.CopyFrom：复制后旋转一致。</summary> |
| `static void TestPoseCloneIndependence()` | 141 | summary>SkeletonPose.Clone：克隆后独立，修改原不影响克隆。</summary> |
| `static void TestAutoBindWeightsNormalized()` | 156 | summary>SkinBinding.AutoBind：权重归一化到 1.0。</summary> |
| `static void TestAutoBindMaxInfluencesOne()` | 171 | summary>SkinBinding.AutoBind：maxInfluences=1 → 单骨骼绑定。</summary> |
| `static void TestAutoBindInverseBindCount()` | 188 | summary>SkinBinding.AutoBind：InverseBindPoses 数量=骨骼数。</summary> |
| `static void TestCpuSkinningBindPoseIdentity()` | 199 | summary>CpuSkinning.Deform：绑定姿态下变形≈0（返回原位置）。</summary> |
| `static void TestCpuSkinningDeformMovesVertices()` | 217 | summary>CpuSkinning.Deform：位移骨骼后顶点跟随移动。</summary> |
| `static void TestCpuSkinningDeformRotatesVertices()` | 235 | summary>CpuSkinning.Deform：旋转骨骼后顶点跟随旋转。</summary> |
| `static void TestFindBoneNotFound()` | 254 | summary>Skeleton.FindBone：找不到返回 -1。</summary> |
| `static void TestAddBoneReturnsIndex()` | 262 | summary>Skeleton.AddBone：返回新骨骼索引。</summary> |

### 源文件 `YamaEngine.Tests/SpatialReasoningTests.cs`

该文件 143 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.SpatialReasoningTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/SpatialReasoningTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<(Vector3 min, Vector3 max)> Boxes = new()` | 22 |  |
| `bool IsBlocked(Vector3 from, Vector3 to)` | 23 |  |
| `bool IsWalkable(Vector3 pos)` | 31 |  |
| `List<Vector3> QueryWalkablePoints(Vector3 center, float radius)` | 32 |  |
| `float GetGroundHeight(Vector3 pos)` | 33 |  |
| `Vector3 FindNearestWalkable(Vector3 pos, float maxDist = 10f)` | 34 |  |
| `static void TestThreatFalloff()` | 55 |  |
| `static void TestThreatLosBlock()` | 74 |  |
| `static void TestThreatDecay()` | 93 |  |
| `static void TestFindSafestPoint()` | 111 |  |
| `static void TestThreatClear()` | 133 |  |

### 源文件 `YamaEngine.Tests/Sprite2DCameraTests.cs`

该文件 225 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.Sprite2DCameraTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/Sprite2DCameraTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSprite2DInheritsTransform()` | 16 |  |
| `static void TestSprite2DCenterGlobalWithOffset()` | 25 |  |
| `static void TestSprite2DFlipFlags()` | 35 |  |
| `static void TestSpriteFramesRegisterAndCount()` | 45 |  |
| `static void TestAnimatedSprite2DFrameAdvances()` | 60 |  |
| `static void TestAnimatedSprite2DLoopWraps()` | 79 |  |
| `static void TestAnimatedSprite2DNonLoopStopsAtEnd()` | 96 |  |
| `static void TestAnimatedSprite2DPauseResume()` | 118 |  |
| `static void TestAnimatedSprite2DSpeedScale()` | 140 |  |
| `static void TestCamera2DWorldToScreen()` | 155 |  |
| `static void TestCamera2DZoomProjection()` | 170 |  |
| `static void TestCamera2DLimitBounds()` | 189 |  |
| `static void TestCamera2DCurrentSwitch()` | 210 |  |

### 源文件 `YamaEngine.Tests/StandardShaderDepthTests.cs`

该文件 290 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Linq`, `System.Numerics`, `YamaEngine.Materials`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.StandardShaderDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/StandardShaderDepthTests.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestStandardDefaults()` | 32 | summary>Standard Shader 默认属性应与 Unity 一致：白 Albedo、Smoothness 0.5、Metallic 0。</summary> |
| `static void TestMetallicWorkflow()` | 51 | summary>Metallic 工作流：金属度改变反射率语义。</summary> |
| `static void TestSmoothnessToRoughnessMapping()` | 80 | summary>Unity Smoothness ↔ 引擎 Roughness 映射（Roughness = 1 - Smoothness）。</summary> |
| `static void TestRenderModeRenderQueue()` | 108 | summary>RenderMode → RenderQueue 映射（Unity 约定：Opaque 2000 / Cutout 2450 / Transparent 3000）。</summary> |
| `static void TestCutoutAlphaCutoff()` | 136 | summary>Cutout 模式下 AlphaCutoff 阈值应写入 cbuffer BlendParams.x。</summary> |
| `static void TestCbufferLayout()` | 154 | summary>GPU cbuffer 字节布局：5×float4=80 字节，字段偏移正确。</summary> |
| `static void TestCbufferLittleEndian()` | 207 | summary>小端字节序验证：float 逐字节符合 x86/x64 小端布局。</summary> |
| `static void TestPropertyValidationBounds()` | 227 | summary>属性校验：各参数越界应被 Validate 捕获。</summary> |
| `static void TestEmissionHDR()` | 261 | summary>Emission 属性：颜色 + 强度打包进 cbuffer[1]，强度可 >1（HDR）。</summary> |
| `static void TestDoubleSidedFlag()` | 275 | summary>DoubleSided 标志打包进 cbuffer[4].z（1=双面 / 0=单面）。</summary> |

### 源文件 `YamaEngine.Tests/StreamingTests.cs`

该文件 377 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.World`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.StreamingTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/StreamingTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestStreamingPriorityGameplayForced()` | 22 |  |
| `static void TestStreamingPriorityHysteresis()` | 30 |  |
| `static void TestStreamingPriorityDistanceOrdering()` | 38 |  |
| `static void TestStreamingPriorityInViewBonus()` | 48 |  |
| `static void TestStreamingPriorityFormula()` | 59 |  |
| `static void TestIsInViewDirectionForward()` | 68 |  |
| `static void TestIsInViewDirectionBehind()` | 78 |  |
| `static void TestIsInViewDirectionOutsideFOV()` | 88 |  |
| `static void TestPredictiveLoaderVelocityPrediction()` | 99 |  |
| `static void TestPredictiveLoaderStationaryNoPrediction()` | 124 |  |
| `static void TestPredictiveLoaderReset()` | 143 |  |
| `static void TestWorldCompositionGetLevelsNearSorted()` | 163 |  |
| `static void TestWorldCompositionUpdatePriorities()` | 184 |  |
| `static void TestVisibilityManagerDistanceCulling()` | 202 |  |
| `static void TestVisibilityManagerInFrustum()` | 225 |  |
| `static void TestStreamingGridGetCellAt()` | 253 |  |
| `static void TestStreamingGridForceLoadCell()` | 268 |  |
| `static void TestStreamingGridRegisterEntity()` | 281 |  |
| `static void TestStreamingGridGetCellsInRadius()` | 303 |  |
| `static void TestSelectLodDistanceBranches()` | 323 |  |
| `static void TestSelectLodBoundaryPrecision()` | 345 |  |
| `static void TestShouldLoadByDistance()` | 364 |  |

### 源文件 `YamaEngine.Tests/SubsystemCapabilityProbeTests.cs`

该文件 75 行；下列 1 个类型声明。
文件级 using（3）：`System`, `YamaEngine.Diagnostics`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.SubsystemCapabilityProbeTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/SubsystemCapabilityProbeTests.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestCapabilityProbeShape()` | 12 |  |
| `static void TestCapabilityProbeNamesUnique()` | 22 |  |
| `static void TestCapabilityProbeInvoke_000_010()` | 34 |  |
| `static void TestCapabilityProbeInvoke_010_020()` | 45 |  |
| `static void TestCapabilityProbeInvoke_020_025()` | 56 |  |
| `static void TestCapabilityProbeInvokeAll()` | 67 |  |

### 源文件 `YamaEngine.Tests/SubsystemExecutionDeepTests.cs`

该文件 530 行；下列 1 个类型声明。
文件级 using（3）：`System`, `YamaEngine.Runtime`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.SubsystemExecutionDeepTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/SubsystemExecutionDeepTests.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：40
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestDeepShape()` | 11 |  |
| `static void TestDeepKindCounts()` | 20 |  |
| `static void TestDeepRun_000_010()` | 39 |  |
| `static void TestDeepRun_010_020()` | 52 |  |
| `static void TestDeepRun_020_030()` | 65 |  |
| `static void TestDeepRun_030_040()` | 78 |  |
| `static void TestDeepRun_040_050()` | 91 |  |
| `static void TestDeepRun_050_060()` | 104 |  |
| `static void TestDeepRun_060_070()` | 117 |  |
| `static void TestDeepRun_070_080()` | 130 |  |
| `static void TestDeepRun_080_090()` | 143 |  |
| `static void TestDeepRun_090_100()` | 156 |  |
| `static void TestDeepRun_100_110()` | 169 |  |
| `static void TestDeepRun_110_120()` | 182 |  |
| `static void TestDeepRun_120_130()` | 195 |  |
| `static void TestDeepRun_130_140()` | 208 |  |
| `static void TestDeepRun_140_150()` | 221 |  |
| `static void TestDeepRun_150_160()` | 234 |  |
| `static void TestDeepRun_160_170()` | 247 |  |
| `static void TestDeepRun_170_180()` | 260 |  |
| `static void TestDeepRun_180_190()` | 273 |  |
| `static void TestDeepRun_190_200()` | 286 |  |
| `static void TestDeepRun_200_210()` | 299 |  |
| `static void TestDeepRun_210_220()` | 312 |  |
| `static void TestDeepRun_220_230()` | 325 |  |
| `static void TestDeepRun_230_240()` | 338 |  |
| `static void TestDeepRun_240_250()` | 351 |  |
| `static void TestDeepRun_250_260()` | 364 |  |
| `static void TestDeepRun_260_270()` | 377 |  |
| `static void TestDeepRun_270_280()` | 390 |  |
| `static void TestDeepRun_280_290()` | 403 |  |
| `static void TestDeepRun_290_300()` | 416 |  |
| `static void TestDeepRun_300_310()` | 429 |  |
| `static void TestDeepRun_310_320()` | 442 |  |
| `static void TestDeepRun_320_330()` | 455 |  |
| `static void TestDeepRun_330_340()` | 468 |  |
| `static void TestDeepRun_340_350()` | 481 |  |
| `static void TestDeepSecondRunDoesNotThrow()` | 494 |  |
| `static void TestDeepNoDiagnostics()` | 509 |  |
| `static void TestDeepRunAllAndDiagnostics()` | 519 |  |

### 源文件 `YamaEngine.Tests/SubsystemExecutionPlanTests.cs`

该文件 147 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `YamaEngine.Runtime`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.SubsystemExecutionPlanTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/SubsystemExecutionPlanTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestExecutionPlanShape()` | 13 |  |
| `static void TestExecutionPlanKindCounts()` | 25 |  |
| `static void TestExecutionPlanRun_000_020()` | 47 |  |
| `static void TestExecutionPlanRun_020_040()` | 58 |  |
| `static void TestExecutionPlanRun_040_060()` | 69 |  |
| `static void TestExecutionPlanRun_060_080()` | 80 |  |
| `static void TestExecutionPlanRun_080_100()` | 91 |  |
| `static void TestExecutionPlanRun_100_120()` | 102 |  |
| `static void TestExecutionPlanRun_120_140()` | 113 |  |
| `static void TestExecutionPlanRun_140_150()` | 124 |  |
| `static void TestExecutionPlanRunAllAndDiagnostics()` | 135 |  |

### 源文件 `YamaEngine.Tests/SubsystemExecutionSchedulerTests.cs`

该文件 84 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `YamaEngine.Runtime`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.SubsystemExecutionSchedulerTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/SubsystemExecutionSchedulerTests.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSchedulerShape()` | 11 |  |
| `static void TestSchedulerExecuteAtBounds()` | 24 |  |
| `static void TestSchedulerOneFrameSlice()` | 32 |  |
| `static void TestSchedulerRunToCompletion()` | 47 |  |
| `static void TestSchedulerDomainLedger()` | 70 |  |

### 源文件 `YamaEngine.Tests/SubsystemRegistryTests.cs`

该文件 186 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `YamaEngine.Diagnostics`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.SubsystemRegistryTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/SubsystemRegistryTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSubsystemRegistryShape()` | 13 |  |
| `static void TestSubsystemRegistryTypes_0000_0200()` | 23 |  |
| `static void TestSubsystemRegistryTypes_0200_0400()` | 40 |  |
| `static void TestSubsystemRegistryTypes_0400_0600()` | 57 |  |
| `static void TestSubsystemRegistryTypes_0600_0800()` | 74 |  |
| `static void TestSubsystemRegistryTypes_0800_1000()` | 91 |  |
| `static void TestSubsystemRegistryTypes_1000_1111()` | 108 |  |
| `static void TestSubsystemRegistryFindUnknown()` | 125 |  |
| `static void TestSubsystemRegistryDomainCounts()` | 135 |  |
| `static void TestSubsystemRegistryDomain_AI()` | 148 |  |
| `static void TestSubsystemRegistryDomain_Animation()` | 153 |  |
| `static void TestSubsystemRegistryDomain_Assets()` | 158 |  |
| `static void TestSubsystemRegistryDomain_Audio()` | 163 |  |
| `static void TestSubsystemRegistryDomain_Build()` | 168 |  |
| `static void TestSubsystemRegistryDomain_Cel2D()` | 173 |  |
| `static void TestSubsystemRegistryDiagnostics()` | 178 |  |

### 源文件 `YamaEngine.Tests/SwarmIntelligenceTests.cs`

该文件 122 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.SwarmIntelligenceTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/SwarmIntelligenceTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestFlowFieldIntegration()` | 21 |  |
| `static void TestFlowFieldObstacleBlocks()` | 39 |  |
| `static void TestFlowFieldDirectionTowardGoal()` | 57 |  |
| `static void TestInfluenceMapGaussian()` | 70 |  |
| `static void TestInfluenceMapDecayAndClear()` | 87 |  |
| `static void TestInfluenceMapSample()` | 105 |  |

### 源文件 `YamaEngine.Tests/TacticalAnalysisTests.cs`

该文件 171 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.TacticalAnalysisTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/TacticalAnalysisTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsBlocked(Vector3 from, Vector3 to)` | 22 |  |
| `bool IsWalkable(Vector3 pos)` | 23 |  |
| `List<Vector3> QueryWalkablePoints(Vector3 center, float radius)` | 24 |  |
| `float GetGroundHeight(Vector3 pos)` | 25 |  |
| `Vector3 FindNearestWalkable(Vector3 pos, float maxDist = 10f)` | 26 |  |
| `static void TestRoleTraits()` | 33 |  |
| `static void TestSquadCenterHealthCohesion()` | 52 |  |
| `static void TestSquadCohesionDropsWhenSpread()` | 72 |  |
| `static void TestReportDecisions()` | 102 |  |
| `static void TestAssignRolesOrder()` | 156 |  |

### 源文件 `YamaEngine.Tests/TerrainDepthTests.cs`

该文件 190 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.World`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.TerrainDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/TerrainDepthTests.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestHeightmapSetClamp()` | 25 | summary>Get/Set/Clamp：超过 MaxHeight 截断，负值截 0。</summary> |
| `static void TestHeightmapBilinearSample()` | 35 | summary>双线性采样：平坦地形中心采样应等于设定值。</summary> |
| `static void TestHeightmapOutsideReturnsZero()` | 45 | summary>边界外采样返回 0。</summary> |
| `static void TestHeightmapFlatNormalUp()` | 54 | summary>法线计算：平坦地形法线朝上（0,1,0）。</summary> |
| `static void TestHeightmapAddHill()` | 64 | summary>AddHill：中心点应比边缘高。</summary> |
| `static void TestSplatmapSetClamp()` | 75 | summary>Set/Get/Clamp：权重 [0,1] 范围。</summary> |
| `static void TestSplatmapBilinearSample()` | 85 | summary>双线性采样：4个角全设权重1后中心采样应返回1。</summary> |
| `static void TestGrassGenerationAndVisible()` | 100 | summary>草生成：在地形上方才生成（Y>0.1）；Visible 距离裁剪。</summary> |
| `static void TestTreeGenerationHeightFilter()` | 113 | summary>树生成：高度过滤（mn=1, mx=450），Visible 距离裁剪。</summary> |
| `static void TestWaterWaveHeight()` | 128 | summary>WaveHeight：不同时间波形应变化；波幅受 WaveAmplitude 控制。</summary> |
| `static void TestWaterWaveNormal()` | 138 | summary>WaveNormal：法线应接近 (0,1,0)（微幅波）。</summary> |
| `static void TestColliderRaycastFlatGround()` | 148 | summary>Raycast：垂直向下应命中平地（t>0, hitPoint.Y≈0）。</summary> |
| `static void TestColliderSampleEmbedded()` | 159 | summary>Sample 嵌入判定：物体低于地形高度应返回 true。</summary> |
| `static void TestDebuggerFlatSlopeZero()` | 172 | summary>SampleAt：平地坡度≈0，非水下。</summary> |
| `static void TestDebuggerProfile()` | 182 | summary>GetProfile：格式含 Res/Size/H range。</summary> |

### 源文件 `YamaEngine.Tests/TestHelpers.cs`

该文件 164 行；下列 5 个类型声明。
文件级 using（11）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.Gameplay`, `YamaEngine.Input`, `YamaEngine.Modeling`, `YamaEngine.Runtime`, `YamaEngine.Scenes`

#### `YamaEngine.Tests.TestHelpers`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/TestHelpers.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int GlobalFailures = 0` | 22 | summary> |
| `static void RecordFailure()` | 24 |  |
| `static void AssertTrue(bool condition, string message)` | 26 |  |
| `static void AssertEqual<T>(T expected, T actual, string message)` | 31 |  |
| `static void AssertThrows<TEx>(Action action, string message) where TEx : Exception` | 42 | summary> |
| `static EditableMesh CreateSculptPlane()` | 59 |  |
| `static float TriangleArea(EditableMesh mesh, MeshFace face)` | 86 |  |

#### `YamaEngine.Tests.RuntimeCounterComponent`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine.Tests/TestHelpers.cs:95`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 99 |  |
| `int UpdateCount` | 100 |  |
| `float TotalDeltaSeconds` | 101 |  |
| `RuntimeCounterComponent(Vector3 velocity)` | 103 |  |
| `void Update(float deltaTime, SceneObject owner)` | 108 |  |

#### `YamaEngine.Tests.RuntimeInputMoverComponent`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine.Tests/TestHelpers.cs:116`
- 继承/泛型尾缀：`: IComponent, IRuntimeInputComponent`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 120 |  |
| `int InputUpdateCount` | 121 |  |
| `int RegularUpdateCount` | 122 |  |
| `Vector2 LastMovement` | 123 |  |
| `RuntimeInputMoverComponent(float speed)` | 125 |  |
| `void UpdateInput(float deltaTime, SceneObject owner, InputSystem input)` | 130 |  |
| `void Update(float deltaTime, SceneObject owner)` | 137 |  |

#### `YamaEngine.Tests.TrackingActor`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine.Tests/TestHelpers.cs:143`
- 继承/泛型尾缀：`: Actor`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BeginPlayCount` | 145 |  |
| `int TickCount` | 146 |  |
| `int EndPlayCount` | 147 |  |
| `override void OnBeginPlay()` | 149 |  |
| `override void OnTick(float deltaTime)` | 150 |  |
| `override void OnEndPlay()` | 151 |  |

#### `YamaEngine.Tests.TrackingComponent`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine.Tests/TestHelpers.cs:154`
- 继承/泛型尾缀：`: ActorComponent`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BeginPlayCount` | 156 |  |
| `int TickCount` | 157 |  |
| `int EndPlayCount` | 158 |  |
| `override void OnBeginPlay()` | 160 |  |
| `override void OnTick(float deltaTime)` | 161 |  |
| `override void OnEndPlay()` | 162 |  |

### 源文件 `YamaEngine.Tests/TileMapAutotileTests.cs`

该文件 288 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.TileMapAutotileTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/TileMapAutotileTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestNeighborBitValues()` | 34 |  |
| `static void TestNeighborFlagsCombine()` | 43 |  |
| `static void TestPickNoCandidates()` | 53 |  |
| `static void TestPickWildcard()` | 60 |  |
| `static void TestPickRequiresTemplateSubset()` | 69 |  |
| `static void TestPickMostSpecific()` | 79 |  |
| `static void TestPickFallsBackToLessSpecific()` | 91 |  |
| `static void TestMaskIsolated()` | 101 |  |
| `static void TestMaskFourCardinal()` | 111 |  |
| `static void TestMaskDiagonal()` | 129 |  |
| `static void TestMaskNonTerrainNeighbor()` | 143 |  |
| `static void TestMaskAllNeighbors()` | 154 |  |
| `static void TestFillNoRules()` | 166 |  |
| `static void TestFillSingleCell()` | 175 |  |
| `static void TestFillHorizontalStrip()` | 189 |  |
| `static void TestFillCountMatches()` | 213 |  |
| `static void TestPickAutoTileNoWrite()` | 227 |  |
| `static void TestRulesRoundTrip()` | 241 |  |
| `static void TestRulesCandidateCount()` | 255 |  |
| `static void TestFillQuadBlock()` | 265 |  |

### 源文件 `YamaEngine.Tests/TileMapDepthTests.cs`

该文件 427 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.TileMapDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/TileMapDepthTests.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestTileSetCRUD()` | 22 |  |
| `static void TestTileCustomData()` | 57 |  |
| `static void TestTileMapLayers()` | 71 |  |
| `static void TestSetGetEraseCell()` | 91 |  |
| `static void TestClearLayerAndGetUsedCells()` | 118 |  |
| `static void TestCoordinateConversion()` | 144 |  |
| `static void TestWorldCoordinateConversion()` | 176 |  |
| `static void TestAutoTilePickGreedy()` | 204 |  |
| `static void TestAutoTilePickNoMatch()` | 241 |  |
| `static void TestGetAutoTileMask()` | 257 |  |
| `static void TestAutoFillLayer()` | 287 |  |
| `static void TestAutoFillLayerNoRules()` | 337 |  |
| `static void TestTileNeighborBits()` | 348 |  |
| `static void TestPickAutoTileQuery()` | 375 |  |
| `static void TestVector2I()` | 407 |  |

### 源文件 `YamaEngine.Tests/TileMapTests.cs`

该文件 232 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.TileMapTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/TileMapTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSetGetCell()` | 31 |  |
| `static void TestEraseCell()` | 43 |  |
| `static void TestSetCellNegativeErases()` | 56 |  |
| `static void TestMultipleLayersIndependent()` | 67 |  |
| `static void TestClearLayer()` | 83 |  |
| `static void TestGetUsedCells()` | 97 |  |
| `static void TestInvalidLayerBounds()` | 110 |  |
| `static void TestMapToLocal()` | 120 |  |
| `static void TestLocalToMapFloor()` | 131 |  |
| `static void TestWorldToMapWithTranslation()` | 146 |  |
| `static void TestMapToWorldWithTranslation()` | 156 |  |
| `static void TestCustomCellSize()` | 165 |  |
| `static void TestTileSetAddGet()` | 176 |  |
| `static void TestTileSetRemove()` | 191 |  |
| `static void TestTileCustomData()` | 204 |  |
| `static void TestVector2IEquality()` | 215 |  |

### 源文件 `YamaEngine.Tests/TimerDepthTests.cs`

该文件 215 行；下列 1 个类型声明。
文件级 using（3）：`System`, `YamaEngine.GameFramework`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.TimerDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/TimerDepthTests.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestDefaults()` | 32 |  |
| `static void TestOneShot()` | 45 |  |
| `static void TestLoop()` | 64 |  |
| `static void TestStop()` | 78 |  |
| `static void TestWaitTimeResetWhileRunning()` | 94 |  |
| `static void TestAutostart()` | 110 |  |
| `static void TestNoAutostart()` | 126 |  |
| `static void TestTimeScaleDouble()` | 136 |  |
| `static void TestTimeScaleZero()` | 150 |  |
| `static void TestTimeScaleHalf()` | 165 |  |
| `static void TestLoopNoDrift()` | 182 |  |
| `static void TestTimeLeftZeroWhenStopped()` | 193 |  |
| `static void TestTimeoutCount()` | 205 |  |

### 源文件 `YamaEngine.Tests/TweenLifecycleTests.cs`

该文件 239 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.TweenLifecycleTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/TweenLifecycleTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestDelay()` | 36 |  |
| `static void TestDelayZero()` | 54 |  |
| `static void TestInterval()` | 66 |  |
| `static void TestCallback()` | 85 |  |
| `static void TestCallbackOrder()` | 101 |  |
| `static void TestFinishedEvent()` | 119 |  |
| `static void TestFinishedOnlyOnFinalEnd()` | 138 |  |
| `static void TestSetParallel()` | 155 |  |
| `static void TestChain()` | 171 |  |
| `static void TestKill()` | 188 |  |
| `static void TestFactoryCleanup()` | 205 |  |
| `static void TestIntervalAsGroupAnchor()` | 224 |  |

### 源文件 `YamaEngine.Tests/TweenTests.cs`

该文件 180 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.TweenTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/TweenTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestTweenLinearMovesPosition()` | 16 |  |
| `static void TestTweenQuadInSlowStart()` | 37 |  |
| `static void TestTweenSineOutFastStart()` | 46 |  |
| `static void TestTweenCubicInOutMidpointHalf()` | 54 |  |
| `static void TestTweenSequentialSteps()` | 61 |  |
| `static void TestTweenParallelSteps()` | 79 |  |
| `static void TestTweenLoopsTwice()` | 93 |  |
| `static void TestTweenSpeedScaleDoubles()` | 113 |  |
| `static void TestTweenDrivesRotation()` | 127 |  |
| `static void TestTweenDrivesOpacity()` | 138 |  |
| `static void TestTweenFactoryUpdatesAndCleans()` | 149 |  |

### 源文件 `YamaEngine.Tests/UIControlsDepthTests.cs`

该文件 366 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Input`, `YamaEngine.UI`, `YamaEngine.UI.ButtonState = UI_ButtonState`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UIControlsDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/UIControlsDepthTests.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / Unity5 uGUI 控件交互层深度验证（Button/Image/TextBlock/Slider/CheckBox/ComboBox/ProgressBar/EditableTextBox）。 / 对应 Unity 5 的 UnityEngine.UI 控件事件/状态机：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestButtonClickUpDefault()` | 47 | summary>ClickMethod.Up（默认）：按下不触发，抬起触发一次。</summary> |
| `static void TestButtonClickDownTrigger()` | 69 | summary>ClickMethod.Down：按下立即触发，抬起不再触发。</summary> |
| `static void TestButtonHoverStateTransition()` | 86 | summary>Hover 状态机：进入悬停置 Hovered，离开回 Normal。</summary> |
| `static void TestButtonDisabledIgnoresClick()` | 104 | summary>禁用按钮：HitTest 过滤，鼠标事件不触达。</summary> |
| `static void TestButtonNonLeftIgnored()` | 122 | summary>非左键点击被忽略。</summary> |
| `static void TestSliderDragUpdatesValue()` | 138 | summary>Slider 拖拽：down/move/up 更新 Value。</summary> |
| `static void TestSliderStepSize()` | 161 | summary>Slider StepSize：value 落到 step 的整数倍。</summary> |
| `static void TestSliderScroll()` | 172 | summary>Slider 滚轮：delta>0 增、delta<0 减，clamp 到 [Min,Max]。</summary> |
| `static void TestCheckBoxToggle()` | 192 | summary>CheckBox 二态切换：Unchecked ↔ Checked。</summary> |
| `static void TestCheckBoxThreeState()` | 214 | summary>CheckBox 三态循环：Unchecked → Checked → Indeterminate → Unchecked。</summary> |
| `static void TestComboBoxSelection()` | 230 | summary>ComboBox 打开下拉并选择选项。</summary> |
| `static void TestProgressBarAnimation()` | 263 | summary>ProgressBar Tick 平滑动画：displayPercent 逐渐趋近 Percent。</summary> |
| `static void TestTextBlockDesiredSize()` | 283 | summary>TextBlock 内容测量：单行 + AutoWrap。</summary> |
| `static void TestEditableTextBoxTextInput()` | 303 | summary>EditableTextBox 输入管线：focus + text input + Backspace。</summary> |
| `static void TestEditableTextBoxMaxLength()` | 331 | summary>EditableTextBox MaxLength 截断输入。</summary> |
| `static void TestButtonDesiredSize()` | 344 | summary>Button desired size 综合文本与图片。</summary> |
| `static void TestImageTintColorAndStretch()` | 354 | summary>Image TintColor + NineSlice 切换（基础 setter）。</summary> |

### 源文件 `YamaEngine.Tests/UILayoutDepthTests.cs`

该文件 269 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UILayoutDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/UILayoutDepthTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestRectTransformDefaults()` | 23 |  |
| `static void TestSizeDeltaRoundTrip()` | 33 |  |
| `static void TestAnchoredPositionRoundTrip()` | 42 |  |
| `static void TestCenterAnchorRect()` | 52 |  |
| `static void TestStretchAnchor()` | 67 |  |
| `static void TestTopLeftAnchor()` | 78 |  |
| `static void TestParentChildRect()` | 87 |  |
| `static void TestVerticalLayoutStacksDown()` | 133 |  |
| `static void TestVerticalLayoutSpacing()` | 165 |  |
| `static void TestHorizontalLayoutStacksRight()` | 196 |  |
| `static void TestGridLayout2x2()` | 227 |  |

### 源文件 `YamaEngine.Tests/UnityAssetBundleDepthTests.cs`

该文件 257 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Linq`, `YamaEngine.Packages`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityAssetBundleDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/UnityAssetBundleDepthTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAssetTypeValues()` | 20 | summary>AssetType 完整类别与 Unity 对齐。</summary> |
| `static void TestAssetRefLoadState()` | 37 | summary>AssetRef 默认未加载；赋 Handle 后 IsLoaded=true。</summary> |
| `static void TestAssetRefSourceBundle()` | 48 | summary>SourceBundle 自动归属。</summary> |
| `static void TestBundleRegisterAndCount()` | 63 | summary>Register + Contains + Count。</summary> |
| `static void TestBundleGetByName()` | 79 | summary>Get 按名查找资源。</summary> |
| `static void TestBundleRegisterOverwrite()` | 93 | summary>同名 Register 覆盖（按 Name 唯一）。</summary> |
| `static void TestBundleLoadAllByType()` | 107 | summary>LoadAll 按类型枚举。</summary> |
| `static void TestBundleLoadTyped()` | 127 | summary>Load<T> 仅在 Handle 类型匹配时返回。</summary> |
| `static void TestBundleLoadOrCreate()` | 146 | summary>LoadOrCreate：未加载时调用 loader 创建并缓存。</summary> |
| `static void TestBundleClear()` | 172 | summary>Clear 清空全部资源。</summary> |
| `static void TestPackageAddBundle()` | 190 | summary>AddBundle + BundleCount + BundleNames。</summary> |
| `static void TestPackageResolveByBundleName()` | 206 | summary>Resolve 按 bundleName 精确解析。</summary> |
| `static void TestPackageResolveGlobal()` | 227 | summary>Resolve 全局首匹配（不指定 bundleName）。</summary> |
| `static void TestPackageResolveAll()` | 243 | summary>ResolveAll 聚合所有 Bundle 的同类型资源。</summary> |

### 源文件 `YamaEngine.Tests/UnityAssetDatabaseDepthTests.cs`

该文件 227 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.IO`, `YamaEngine.Assets`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityAssetDatabaseDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/UnityAssetDatabaseDepthTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAssetTypeValues()` | 23 | summary>AssetType 19 个值覆盖引擎全部资源类型。</summary> |
| `static void TestAssetMetadataDefaults()` | 51 | summary>AssetMetadata 默认值。</summary> |
| `static void TestAssetMetadataCachePath()` | 65 | summary>AssetMetadata.GetCachePath 使用 GUID 构造两级路径。</summary> |
| `static void TestAssetDatabaseCtor()` | 79 | summary>构造后初始状态（Library 子目录自动创建）。</summary> |
| `static void TestRegisterAsset()` | 96 | summary>RegisterAsset 注册后可通过 GUID 查询。</summary> |
| `static void TestGetAssetByGuid()` | 115 | summary>GetAsset(Guid) 按 GUID 查询。</summary> |
| `static void TestGetAssetByGuidString()` | 132 | summary>GetAssetByGuid(string) 支持字符串 GUID。</summary> |
| `static void TestGetAssetByPath()` | 153 | summary>GetAsset(path) 按路径查询（不同于 GetAsset(Guid)）。</summary> |
| `static void TestGetAllAssetsByType()` | 169 | summary>GetAllAssets 按类型过滤。</summary> |
| `static void TestRemoveAsset()` | 191 | summary>RemoveAsset 按 GUID 删除并清空索引。</summary> |
| `static void TestCurrentSceneNameSettable()` | 216 | summary>CurrentSceneName 可写。</summary> |

### 源文件 `YamaEngine.Tests/UnityBuildPipelineDepthTests.cs`

该文件 305 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Linq`, `YamaEngine.Build`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityBuildPipelineDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/UnityBuildPipelineDepthTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestBuildTargetValues()` | 20 | summary>BuildTarget 覆盖主流平台：桌面/移动/主机/Web。</summary> |
| `static void TestBuildTypeValues()` | 36 | summary>BuildType 三态：Debug/Release/Shipping。</summary> |
| `static void TestScriptBackendValues()` | 44 | summary>ScriptBackend 两态：Mono/IL2CPP。</summary> |
| `static void TestCodeOptimizationValues()` | 51 | summary>CodeOptimization 四级：None/Speed/Size/Full。</summary> |
| `static void TestCompressionAlgorithmValues()` | 60 | summary>CompressionAlgorithm 四种：None/LZ4/LZMA/Zlib。</summary> |
| `static void TestBuildStatusValues()` | 69 | summary>BuildStatus 五态：Idle/Running/Success/Failed/Cancelled。</summary> |
| `static void TestBuildConfigurationDefaults()` | 83 | summary>BuildConfiguration.Default 默认字段。</summary> |
| `static void TestBuildConfigurationCustom()` | 106 | summary>BuildConfiguration 可自定义字段。</summary> |
| `static void TestManifestDefaults()` | 135 | summary>AssetBundleManifest 默认字段：Version=1/AppVersion=1.0.0。</summary> |
| `static void TestManifestComputed()` | 146 | summary>AssetBundleManifest 添加 Bundle 后 BundleCount/TotalSizeBytes 计算。</summary> |
| `static void TestManifestJsonRoundTrip()` | 166 | summary>AssetBundleManifest ToJson/FromJson 往返保持字段。</summary> |
| `static void TestManifestSaveLoad()` | 197 | summary>AssetBundleManifest Save/Load 文件往返。</summary> |
| `static void TestManifestDependencyChain()` | 222 | summary>GetDependencyChain 递归依赖（A→B→C）。</summary> |
| `static void TestManifestDependencyChainUnknown()` | 237 | summary>GetDependencyChain 未知 bundle 返回 [bundleName]（自身）。</summary> |
| `static void TestBundleBuildEntryDefaults()` | 247 | summary>BundleBuildEntry 默认字段。</summary> |
| `static void TestBundleCompressionValues()` | 259 | summary>BundleCompression 枚举三态。</summary> |
| `static void TestBundleRuleTypeValues()` | 267 | summary>BundleRuleType 枚举覆盖 6 种打包规则。</summary> |
| `static void TestBundleLoadStateValues()` | 278 | summary>BundleLoadState 五态。</summary> |
| `static void TestLoadedBundleRefCount()` | 288 | summary>LoadedBundle AddRef/Release 引用计数（归零时返回 true）。</summary> |

### 源文件 `YamaEngine.Tests/UnityBundleVersionDepthTests.cs`

该文件 251 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.IO`, `YamaEngine.Build`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityBundleVersionDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/UnityBundleVersionDepthTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestCtorCreatesDirectory()` | 16 | summary>构造 BundleVersionManager 会创建 versionRootPath 目录。</summary> |
| `static void TestRecordVersionWritesFile()` | 32 | summary>RecordVersion 写入 .version.json 文件。</summary> |
| `static void TestRecordVersionKeepsHistory()` | 53 | summary>RecordVersion 多次记录同一 bundle，历史保留（≤20 条）。</summary> |
| `static void TestRecordVersionMultipleBundles()` | 78 | summary>RecordVersion 不同 bundle 写入不同文件。</summary> |
| `static void TestRecordVersionReload()` | 97 | summary>RecordVersion 加载历史：重启 Manager 后状态保持。</summary> |
| `static void TestCompareVersionsNoDiff()` | 121 | summary>CompareVersions 空对空无差异。</summary> |
| `static void TestCompareVersionsAdded()` | 140 | summary>CompareVersions 新增 Bundle 出现在 Added。</summary> |
| `static void TestCompareVersionsRemoved()` | 163 | summary>CompareVersions 删除 Bundle 出现在 Removed。</summary> |
| `static void TestCompareVersionsModified()` | 183 | summary>CompareVersions Hash 变化的 Bundle 出现在 Modified。</summary> |
| `static void TestCompareVersionsSameHashNoMod()` | 204 | summary>CompareVersions Hash 相同的同名 Bundle 不算 Modified。</summary> |
| `static void TestCompareVersionsMixed()` | 223 | summary>CompareVersions 综合：同时含 Added/Removed/Modified。</summary> |

### 源文件 `YamaEngine.Tests/UnityColorGradingDepthTests.cs`

该文件 301 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityColorGradingDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/UnityColorGradingDepthTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestTonemapOperatorValues()` | 32 | summary>TonemapOperator 11 个算子。</summary> |
| `static void TestColorSpaceValues()` | 42 | summary>ColorSpace 6 个色彩空间。</summary> |
| `static void TestWhiteBalanceModeValues()` | 54 | summary>WhiteBalanceMode 9 个白平衡预设。</summary> |
| `static void TestLutResolutionValues()` | 62 | summary>LutResolution 三档分辨率对应数值。</summary> |
| `static void TestSettingsDefaults()` | 75 | summary>ColorGradingSettings.Default 中性参数。</summary> |
| `static void TestNeutralIdentityStages()` | 103 | summary>中性参数下各阶段应为恒等（不变换）。</summary> |
| `static void TestLiftGammaGainNeutral()` | 115 | summary>LiftGammaGain 中性参数（Gain=1/Gamma=1/Lift=0）恒等。</summary> |
| `static void TestWhiteBalanceWarm()` | 123 | summary>ApplyWhiteBalance 色温暖化：升 R 降 B。</summary> |
| `static void TestSaturationZeroGrayscale()` | 135 | summary>ApplySaturation 灰度饱和：饱和度 0 → 全通道等于亮度。</summary> |
| `static void TestContrastIncrease()` | 148 | summary>ApplyContrast 提高：偏离中点的分量被放大。</summary> |
| `static void TestTonemapLinearIdentity()` | 165 | summary>Linear 算子：Exposure=1 时恒等。</summary> |
| `static void TestTonemapLinearExposure()` | 174 | summary>Linear 算子乘 Exposure。</summary> |
| `static void TestTonemapReinhard()` | 183 | summary>Reinhard 压缩高光：输出低于输入且 <1。</summary> |
| `static void TestTonemapACES()` | 195 | summary>ACES 压缩到 [0,1]。</summary> |
| `static void TestTonemapNone()` | 206 | summary>None 算子走 default 分支：等同 Linear（乘 Exposure）。</summary> |
| `static void TestOperatorNames()` | 215 | summary>OperatorNames 静态表 7 项。</summary> |
| `static void TestOperatorEval()` | 223 | summary>OperatorEval 返回 RGB 三分量。</summary> |
| `static void TestBloomKernel()` | 236 | summary>BloomEffect.GenerateKernel 归一化（和≈1）。</summary> |
| `static void TestBloomPrefilter()` | 248 | summary>BloomEffect.Prefilter 低于阈值返回 0。</summary> |
| `static void TestDoFComputeCoC()` | 255 | summary>DepthOfFieldEffect.ComputeCoC 焦点处模糊=0。</summary> |
| `static void TestDoFQualityEnum()` | 264 | summary>DoF Quality 枚举与默认档位。</summary> |
| `static void TestLensFlareGhosts()` | 271 | summary>LensFlareEffect.GenerateGhostPositions 长度=GhostCount*2。</summary> |
| `static void TestSSAOKernel()` | 279 | summary>SSAOEffect.GenerateSampleKernel 确定性输出（种子 42）。</summary> |
| `static void TestMotionBlurDefaults()` | 290 | summary>MotionBlurEffect 默认字段。</summary> |

### 源文件 `YamaEngine.Tests/UnityCoroutineYieldDepthTests.cs`

该文件 283 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections`, `System.Collections.Generic`, `YamaEngine.Scripting`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityCoroutineYieldDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/UnityCoroutineYieldDepthTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestWaitForSecondsStores()` | 23 | summary>WaitForSeconds 保存秒数。</summary> |
| `static void TestWaitForSecondsClampNegative()` | 30 | summary>WaitForSeconds 负数 clamp 到 0。</summary> |
| `static void TestWaitForSecondsZero()` | 37 | summary>WaitForSeconds 零值。</summary> |
| `static void TestWaitForEndOfFrameMarker()` | 44 | summary>WaitForEndOfFrame 是标记类。</summary> |
| `static void TestWaitForFixedUpdateMarker()` | 51 | summary>WaitForFixedUpdate 是标记类。</summary> |
| `static void TestCustomYieldKeepWaiting()` | 58 | summary>CustomYieldInstruction 抽象类：KeepWaiting 由子类实现。</summary> |
| `static void TestCustomYieldAbstract()` | 67 | summary>CustomYieldInstruction 不可直接实例化。</summary> |
| `bool Result` | 74 |  |
| `override bool KeepWaiting` | 75 |  |
| `static void TestCoroutineStartState()` | 83 | summary>StartCoroutine 返回 Coroutine，IsRunning=true / IsDone=false。</summary> |
| `static void TestCoroutineOneFrame()` | 95 | summary>Coroutine 跑完一帧后 IsDone=true。</summary> |
| `static void TestCoroutineWaitForSeconds()` | 106 | summary>WaitForSeconds(1.0) 需要 1 秒 Update 才恢复。</summary> |
| `static void TestCoroutineWaitSecondsFixedPhase()` | 127 | summary>WaitForSeconds 在 FixedUpdate phase 不推进。</summary> |
| `static void TestCoroutineWaitEndOfFrame()` | 145 | summary>WaitForEndOfFrame 需 EndOfFrame phase 才恢复。</summary> |
| `static void TestCoroutineWaitFixedUpdate()` | 164 | summary>WaitForFixedUpdate 需 FixedUpdate phase 才恢复。</summary> |
| `static void TestCoroutineNullYield()` | 181 | summary>null/yield return 0 → 等一帧。</summary> |
| `static void TestCoroutineStopEarly()` | 196 | summary>StopCoroutine(Coroutine) 立即结束。</summary> |
| `static void TestCoroutineStopAll()` | 216 | summary>StopAllCoroutines 结束所有。</summary> |
| `static void TestCoroutineNested()` | 227 | summary>嵌套 yield（IEnumerator）链式执行：一帧内跑完子例程。</summary> |
| `static void TestCoroutineCustomYield()` | 255 | summary>CustomYieldInstruction 驱动 KeepWaiting=false 时恢复。</summary> |

### 源文件 `YamaEngine.Tests/UnityEditorSerializationDepthTests.cs`

该文件 129 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Linq`, `YamaEngine.Scripting`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityEditorSerializationDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/UnityEditorSerializationDepthTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSerializeFieldDefaults()` | 18 | summary>SerializeFieldAttribute 默认：Tooltip null，Range NaN。</summary> |
| `static void TestSerializeFieldTooltipCtor()` | 27 | summary>SerializeFieldAttribute(string tooltip) 构造。</summary> |
| `static void TestSerializeFieldRange()` | 36 | summary>SerializeField 可在对象初始化时设置 Tooltip/RangeMin/RangeMax。</summary> |
| `static void TestHideInInspectorIsMarker()` | 50 | summary>HideInInspector 是纯标记属性（无成员）。</summary> |
| `static void TestRequireComponentStoresType()` | 58 | summary>RequireComponent(Type) 构造并暴露 RequiredType。</summary> |
| `static void TestRequireComponentNullThrows()` | 65 | summary>RequireComponent null 构造抛 ArgumentNullException。</summary> |
| `static void TestRequireComponentAllowMultiple()` | 74 | summary>RequireComponent AllowMultiple=true：同一类型可叠加多个。</summary> |
| `static void TestSerializeFieldUsageOnField()` | 85 | summary>SerializeField 是 AttributeTargets.Field 的属性（字段上可读到）。</summary> |
| `static void TestSerializeFieldNotMultiple()` | 97 | summary>SerializeField 单字段重复标记时仍可读取（AllowMultiple=false 不会报错）。</summary> |
| `static void TestRequireComponentInherited()` | 104 | summary>RequireComponent Inherited=true：子类继承父类标记。</summary> |
| `float Health = 100f` | 127 |  |

### 源文件 `YamaEngine.Tests/UnityLightingDepthTests.cs`

该文件 140 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `YamaEngine.ECS`, `YamaEngine.Processing`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityLightingDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/UnityLightingDepthTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestLightTypeValues()` | 24 | summary>LightType 四种类型枚举存在。</summary> |
| `static void TestLightComponentDefaults()` | 33 | summary>LightComponent 默认值：白光、强度 1、范围 10。</summary> |
| `static void TestSpotLightCone()` | 50 | summary>Spot 灯内外锥角约束：inner < outer。</summary> |
| `static void TestDirectionalLightNoRange()` | 64 | summary>Directional 灯不使用 Range（忽略范围）。</summary> |
| `static void TestShadowBiasDefault()` | 77 | summary>阴影偏移 ShadowBias 默认 0.005（抗痤疮）。</summary> |
| `static void TestLightmapSettingsDefaults()` | 88 | summary>LightmapSettings 默认值：512 分辨率、DirectAndIndirect 模式。</summary> |
| `static void TestLightmapModeValues()` | 101 | summary>LightmapMode 三态。</summary> |
| `static void TestAmbientOcclusionMode()` | 109 | summary>AmbientOcclusionMode 两种算法。</summary> |
| `static void TestLightmapSettingsCustom()` | 116 | summary>自定义 LightmapSettings：高分辨率 + 多次反弹。</summary> |
| `static void TestBakingLightType()` | 133 | summary>BakingLightType 枚举：与实时 LightType 对齐。</summary> |

### 源文件 `YamaEngine.Tests/UnityPackageVersionDepthTests.cs`

该文件 265 行；下列 1 个类型声明。
文件级 using（3）：`System`, `YamaEngine.Packages`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityPackageVersionDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/UnityPackageVersionDepthTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestParseSimple()` | 19 | summary>Parse 简单版本 "1.2.3"。</summary> |
| `static void TestParseEmpty()` | 30 | summary>Parse 空白 → (0,0,0)。</summary> |
| `static void TestParseVPrefix()` | 42 | summary>Parse 带 v 前缀 "v2.0.1"。</summary> |
| `static void TestParsePrerelease()` | 51 | summary>Parse 带 prerelease "1.0.0-alpha"。</summary> |
| `static void TestParseBuild()` | 61 | summary>Parse 带 build 元数据 "1.0.0+build.123"。</summary> |
| `static void TestParseFull()` | 70 | summary>Parse 完整 "v1.2.3-rc.1+meta.456"。</summary> |
| `static void TestParsePartial()` | 81 | summary>Parse 部分版本 "1.2" → Patch 默认 0。</summary> |
| `static void TestSatisfiesAny()` | 94 | summary>Satisfies("*") 和空串始终匹配。</summary> |
| `static void TestSatisfiesExact()` | 103 | summary>Satisfies 精确匹配 "1.2.3"。</summary> |
| `static void TestSatisfiesCaret()` | 112 | summary>Satisfies "^1.2.3" 允许同主版本升级。</summary> |
| `static void TestSatisfiesTilde()` | 129 | summary>Satisfies "~1.2.3" 允许同次版本补丁升级。</summary> |
| `static void TestSatisfiesComparison()` | 142 | summary>Satisfies 比较运算符 >=/<=/>/。</summary> |
| `static void TestSatisfiesCaretNoPrerelease()` | 155 | summary>Satisfies ^ 范围不允许 prerelease。</summary> |
| `static void TestCompareToPrecedence()` | 166 | summary>CompareTo 按 Major > Minor > Patch 优先级。</summary> |
| `static void TestCompareToPrereleaseBeforeRelease()` | 181 | summary>CompareTo prerelease 排在 release 前（SemVer 规范）。</summary> |
| `static void TestCompareToPrereleaseLexical()` | 191 | summary>CompareTo 不同 prerelease 字符串按字典序。</summary> |
| `static void TestCompareToNull()` | 200 | summary>CompareTo null 返回 1（任何版本 > null）。</summary> |
| `static void TestEqualsIgnoresBuild()` | 211 | summary>Equals 比较 Major/Minor/Patch/Prerelease（忽略 Build）。</summary> |
| `static void TestEqualsDistinguishesPrerelease()` | 221 | summary>Equals 区分 Prerelease。</summary> |
| `static void TestToString()` | 231 | summary>ToString 还原 "M.m.p[-pre][+build]"。</summary> |
| `static void TestCtor()` | 241 | summary>构造函数直接构造版本。</summary> |
| `static void TestAllOperators()` | 252 | summary>比较运算符 ==/!=/</>/<=/>= 全套。</summary> |

### 源文件 `YamaEngine.Tests/UnityPhysicsDepthTests.cs`

该文件 284 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Physics`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityPhysicsDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/UnityPhysicsDepthTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestMaterialDefaults()` | 24 | summary>默认材质：摩擦 0.6、弹性 0.2、密度 1000。</summary> |
| `static void TestMaterialParameterizedCtor()` | 35 | summary>带参构造：friction/restitution/density 直接生效。</summary> |
| `static void TestCombineFrictionAverage()` | 44 | summary>CombineFriction：Average 取平均。</summary> |
| `static void TestCombineFrictionMin()` | 52 | summary>CombineFriction：Min 取最小。</summary> |
| `static void TestCombineFrictionMax()` | 60 | summary>CombineFriction：Max 取最大。</summary> |
| `static void TestCombineRestitutionMultiply()` | 68 | summary>CombineRestitution：Multiply 取乘积。</summary> |
| `static void TestCalculateMassBox()` | 76 | summary>CalculateMassBox：立方体积×密度。</summary> |
| `static void TestCalculateMassSphere()` | 86 | summary>CalculateMassSphere：球体积×密度。</summary> |
| `static void TestMaterialClone()` | 94 | summary>Clone：深拷贝，修改克隆不影响原。</summary> |
| `static void TestMaterialPresets()` | 105 | summary>Presets：Metal/Wood/Rubber/Ice 命名查找。</summary> |
| `static void TestColliderBox()` | 125 | summary>CreateBox 字段。</summary> |
| `static void TestColliderBoxCenter()` | 137 | summary>CreateBox 自定义中心。</summary> |
| `static void TestColliderSphere()` | 144 | summary>CreateSphere 字段。</summary> |
| `static void TestColliderCapsule()` | 152 | summary>CreateCapsule 字段。</summary> |
| `static void TestQueryFilterDefault()` | 165 | summary>默认 Filter 不忽略任何 body。</summary> |
| `static void TestQueryFilterIgnoreTriggers()` | 172 | summary>IgnoreTriggers：isSensor=true 被过滤。</summary> |
| `static void TestQueryFilterExplicitIgnore()` | 181 | summary>IgnoreDynamic / IgnoreStatic + 显式忽略列表。</summary> |
| `static void TestRigidbodyConstraints()` | 194 | summary>Constraints flags 组合。</summary> |
| `static void TestCCDMode()` | 204 | summary>CCDMode 三态。</summary> |
| `static void TestPhysicsLayerEnumValues()` | 217 | summary>PhysicsLayer 预设层值与 Unity 约定一致。</summary> |
| `static void TestLayerMaskGetMask()` | 229 | summary>PhysicsLayerMask.GetMask 单层/多层/索引。</summary> |
| `static void TestLayerCollisionMatrixDefaults()` | 241 | summary>碰撞矩阵默认配置：Default 层与 Weapon/Environment 碰撞。</summary> |
| `static void TestLayerCollisionMatrixCustom()` | 251 | summary>碰撞矩阵自定义掩码 + 索引器。</summary> |
| `static void TestLayerCollisionMask()` | 276 | summary>GetCollisionMask 返回该层碰撞掩码。</summary> |

### 源文件 `YamaEngine.Tests/UnityPostProcessDepthTests.cs`

该文件 256 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.VFX`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityPostProcessDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/UnityPostProcessDepthTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestVolumeGlobalAlwaysContains()` | 28 | summary>全局体积恒真。</summary> |
| `static void TestVolumeLocalAABB()` | 36 | summary>局部体积 AABB 判定。</summary> |
| `static void TestVolumeAddEffectAndPriority()` | 52 | summary>AddEffect 入列，Priority 用于混合排序。</summary> |
| `static void TestBloomDefaults()` | 73 | summary>Bloom 默认阈值/强度/半分辨率需求。</summary> |
| `static void TestBloomIntensityScaling()` | 87 | summary>Bloom 强度受 BlendWeight/GlobalIntensity 缩放（CPU 逻辑验证）。</summary> |
| `static void TestTonemapReinhard()` | 103 | summary>Reinhard：白点映射到 0.5，单调递增，输出 <1。</summary> |
| `static void TestTonemapACES()` | 122 | summary>ACES 高光压缩到 1 附近，暗部保持。</summary> |
| `static void TestTonemapAgXNeutralRange()` | 133 | summary>AgX / Neutral 均归一化到 [0,1]。</summary> |
| `static void TestTonemapExposureScaling()` | 146 | summary>曝光缩放：exposure 线性缩放输入。</summary> |
| `static void TestColorGradingIdentity()` | 161 | summary>恒等分级：默认参数不改变颜色。</summary> |
| `static void TestColorGradingDesaturate()` | 174 | summary>饱和度 0 → 去色为灰度（亮度）。</summary> |
| `static void TestColorGradingSaturationBoost()` | 185 | summary>饱和度提升。</summary> |
| `static void TestColorGradingContrast()` | 195 | summary>对比度缩放。</summary> |
| `static void TestColorGradingTemperature()` | 207 | summary>色温偏移：暖色 R 增 B 减。</summary> |
| `static void TestExposureManual()` | 223 | summary>手动曝光：EV 直接生效。</summary> |
| `static void TestExposureAutoAdapt()` | 236 | summary>自动曝光：暗场景提高 EV，亮场景降低，并 clamp。</summary> |

### 源文件 `YamaEngine.Tests/UnityReflectionProbeDepthTests.cs`

该文件 116 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityReflectionProbeDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/UnityReflectionProbeDepthTests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestReflectionProbeMode()` | 23 | summary>ReflectionProbeMode 三态：Baked/Realtime/Interval。</summary> |
| `static void TestProbeBlendMode()` | 32 | summary>ProbeBlendMode 四态：Nearest/Trilinear/Weighted。</summary> |
| `static void TestReflectionProbeDefaults()` | 44 | summary>默认字段：Baked 模式、Range 500、Resolution 128、Parallax 开启。</summary> |
| `static void TestReflectionProbeParallax()` | 58 | summary>视差校正：ParallaxHalfExtents 定义盒体大小。</summary> |
| `static void TestReflectionProbeRealtime()` | 73 | summary>Realtime 模式 + 短间隔刷新。</summary> |
| `static void TestReflectionProbeInterval()` | 89 | summary>Interval 模式：定时刷新（介于 Baked 和 Realtime）。</summary> |
| `static void TestReflectionProbePriority()` | 104 | summary>多个探针：优先级决定混合权重顺序。</summary> |

### 源文件 `YamaEngine.Tests/UnitySceneManagerDepthTests.cs`

该文件 273 行；下列 1 个类型声明。
文件级 using（3）：`System`, `YamaEngine.GameFramework`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnitySceneManagerDepthTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/UnitySceneManagerDepthTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestLoadSceneModeValues()` | 19 | summary>LoadSceneMode 三态（比 Unity 多一个 UnloadAdditive）。</summary> |
| `static void TestSceneLifecycleStateValues()` | 27 | summary>SceneLifecycleState 六态。</summary> |
| `static void TestSceneRealDefaults()` | 42 | summary>SceneReal 默认构造（name="")：BuildIndex=-1，IsLoaded=false，State=Unloaded。</summary> |
| `static void TestSceneRealCtor()` | 55 | summary>SceneReal 构造函数传 Name/Path。</summary> |
| `static void TestManagerInitialState()` | 67 | summary>初始状态：0 场景，无 ActiveScene。</summary> |
| `static void TestLoadSceneSingle()` | 76 | summary>LoadScene 创建场景并设为 Active。</summary> |
| `static void TestLoadSceneExisting()` | 89 | summary>LoadScene Single 模式重复加载：先 UnloadAll 再新建 → 返回新实例。</summary> |
| `static void TestLoadSceneAdditive()` | 100 | summary>LoadScene Additive 不切换 ActiveScene。</summary> |
| `static void TestUnloadScene()` | 115 | summary>UnloadScene 卸载后场景不再在列表。</summary> |
| `static void TestUnloadSceneNull()` | 132 | summary>UnloadScene(null) no-op 不抛。</summary> |
| `static void TestUnloadActiveScene()` | 140 | summary>UnloadScene 卸载 Active 场景后 Active 切到剩余场景或 null。</summary> |
| `static void TestSetActiveScene()` | 150 | summary>SetActiveScene 切换 Active 场景。</summary> |
| `static void TestSetActiveSceneUnloadedThrows()` | 163 | summary>SetActiveScene 未加载场景抛异常。</summary> |
| `static void TestGetSceneByName()` | 178 | summary>GetSceneByName 按名字查找。</summary> |
| `static void TestGetSceneAt()` | 190 | summary>GetSceneAt 按索引查找（越界返回 null）。</summary> |
| `static void TestGetSceneByBuildIndex()` | 203 | summary>GetSceneByBuildIndex：LoadScene 不设置 BuildIndex（恒 -1）→ 查不到任何场景。</summary> |
| `static void TestGetActiveScene()` | 216 | summary>GetActiveScene 返回当前 Active 场景。</summary> |
| `static void TestGameObjectDefaults()` | 228 | summary>GameObjectReal 默认构造 Name="GameObject"。</summary> |
| `static void TestGameObjectNamed()` | 235 | summary>GameObjectReal 自定义 Name。</summary> |
| `static void TestGameObjectAddComponent()` | 242 | summary>AddComponent&lt;T&gt; 单组件约束：非 [AllowMultiple] 时重复添加抛 InvalidOperationException。</summary> |
| `static void TestGameObjectTryGetComponent()` | 259 | summary>TryGetComponent 成功/失败。</summary> |

### 源文件 `YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs`

该文件 253 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UtilityAIAndPathSmootherTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/UtilityAIAndPathSmootherTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestLinearCurveEndpoints()` | 32 |  |
| `static void TestLogisticCurveCenterAndTails()` | 41 |  |
| `static void TestGaussianCurvePeak()` | 50 |  |
| `static void TestStepCurveHardSwitch()` | 58 |  |
| `static void TestResponseCurveClampsInput()` | 67 |  |
| `static void TestConsiderationWeightPow()` | 75 |  |
| `static void TestConsiderationInvertInput()` | 88 |  |
| `static void TestConsiderationDisabledReturnsOne()` | 105 |  |
| `static void TestActionMultiplyZeroKills()` | 113 |  |
| `static void TestActionMinimum()` | 124 |  |
| `static void TestActionAnchorRescue()` | 135 |  |
| `static void TestActionBaseWeight()` | 146 |  |
| `static void TestActionEmptyConsiderationsReturnsOne()` | 157 |  |
| `static void TestFunnelEmptyPortals()` | 166 |  |
| `static void TestFunnelStraightCorridor()` | 178 |  |
| `static void TestFunnelBypassesCorner()` | 197 |  |
| `static void TestPathTortuosity()` | 222 |  |
| `static void TestPathReverse()` | 234 |  |
| `static void TestPathFindSharpCorners()` | 244 |  |

### 源文件 `YamaEngine.Tests/VFXTests.cs`

该文件 166 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.VFX`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.VFXTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/VFXTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestGravitySemiImplicitEuler()` | 31 |  |
| `static void TestLifetimeExpiryRecycles()` | 56 |  |
| `static void TestBurstEmissionDeterministicCount()` | 77 |  |
| `static void TestRateEmissionAccumulator()` | 103 |  |
| `static void TestPoolSlotReuseAfterExpiry()` | 125 |  |
| `static void TestInitialVelocityWithGravity()` | 145 |  |

### 源文件 `YamaEngine.Tests/VisualBlueprintRuntimeTests.cs`

该文件 363 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.UI`, `YamaEngine.VisualScript`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.VisualBlueprintRuntimeTests`

- 类别：`public sealed class`
- 声明位置：`YamaEngine.Tests/VisualBlueprintRuntimeTests.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary>可视化蓝图节点图运行时执行验证套件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestBeginPlaySetVariablePrintStringChain()` | 51 | summary>BeginPlay → SetVariable → PrintString：图变量写入并捕获日志。</summary> |
| `static void TestSetVariableStoresComputedValue()` | 95 | summary>BeginPlay → SetVariable → PrintString：SetVariable 写入纯节点计算值。</summary> |
| `static void TestBranchConditionalExecution()` | 141 | summary>Branch 条件执行：True/False 分支只激活选定输出。</summary> |
| `static void TestDoOnceFiresOnlyOnce()` | 180 | summary>DoOnce 状态机：执行流只触发一次。</summary> |
| `static void TestPureNodeDataFlowFeedsPrint()` | 211 | summary>数据流多跳：GetVariable → Multiply → ToString → PrintString（纯节点链）。</summary> |
| `static void TestExecuteGraphTopologicalComputation()` | 265 | summary>ExecuteGraph 拓扑排序执行全部节点（含纯数据节点）。</summary> |
| `static void TestParseDefaultValueVariants()` | 297 | summary>ParseDefaultValue 各类型解析。</summary> |
| `static void TestBlueprintJsonRoundtripPreservesExecution()` | 319 | summary>JSON 序列化往返后仍可执行（运行时状态不序列化）。</summary> |

### 源文件 `YamaEngine.Tests/VulkanBackendTests.cs`

该文件 310 行；下列 1 个类型声明。
文件级 using（6）：`Silk.NET.Vulkan`, `Silk.NET.Vulkan.Buffer = VkBuffer`, `System`, `System.Collections.Generic`, `YamaEngine.Vulkan`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.VulkanBackendTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/VulkanBackendTests.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestUntrackedImageNeedsUndefinedTransition()` | 20 |  |
| `static void TestRedundantImageBarrierEliminated()` | 36 |  |
| `static void TestLayoutChangeNeedsBarrier()` | 51 |  |
| `static void TestBufferBarrierAccessOverlapLogic()` | 68 |  |
| `static void TestClearResetsState()` | 91 |  |
| `static void TestDescriptorLayoutHashDeterminism()` | 120 |  |
| `static void TestDescriptorQuotaCheck()` | 145 |  |
| `static void TestMemoryTypeSelection()` | 161 |  |
| `static void TestTimestampToMs()` | 190 |  |
| `static void TestAllocatorAlignment()` | 203 |  |
| `static void TestAllocatorFragmentation()` | 219 |  |
| `static void TestPipelineStateHash()` | 243 |  |
| `static void TestPipelineCacheHitRate()` | 255 |  |
| `static void TestSyncTimeoutConversion()` | 272 |  |
| `static void TestFenceFrameIndex()` | 285 |  |
| `static void TestSwapchainImageCountSelection()` | 294 |  |

### 源文件 `YamaEngine.Tests/XunitAdapter.cs`

该文件 67 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Reflection`, `Xunit`

#### `YamaEngine.Tests.XunitAdapter`

- 类别：`public class`
- 声明位置：`YamaEngine.Tests/XunitAdapter.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / xUnit 适配器：反射发现并执行本程序集中所有 `public static void Test*(...)` 方法。 / 兼容无参方法与 (string tempRoot) 方法；异常原样重抛，CI 失败即真实失败。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static IEnumerable<object[]> AllTestCases()` | 20 |  |
| `void RunTestCase(string typeName, string methodName)` | 46 |  |

### 源文件 `YamaEngine.Tests/YSortTests.cs`

该文件 116 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.UI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.YSortTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/YSortTests.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestYSortSortsByGlobalY()` | 15 |  |
| `static void TestYSortDisabledKeepsTreeOrder()` | 35 |  |
| `static void TestYSortUsesGlobalYFromParent()` | 52 |  |
| `static void TestYSortRespectsZIndexFirst()` | 78 |  |
| `static void TestYSortStableForEqualY()` | 95 |  |

### 源文件 `YamaEngine.Tests/YamaLanguageProfileTests.cs`

该文件 285 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.IO`, `System.Security.Cryptography`, `System.Text`, `System.Text.Json`, `YamaEngine.Editor.CodeOss`

#### `YamaEngine.Tests.YamaLanguageProfileTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/YamaLanguageProfileTests.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第二十一轮回归（12 项）：YAMA 主语言面收口。 / 证明「强制用 YAMA 开发游戏 + 部分语言模块化可拆」是**可判定事实**，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR21ProfileDeclaresYamaPrimaryAndEnforced()` | 55 |  |
| `static void TestR21OptionalModulesAreUninstalledAndRemovable()` | 73 |  |
| `static void TestR21SystemLanguagesAreRetainedButNotGameAuthoring()` | 95 |  |
| `static void TestR21ParsedProfileMatchesBuiltIn()` | 109 |  |
| `static void TestR21IsYamaFirstAndFailClosedOnTampering()` | 123 |  |
| `static void TestR21ManifestLanguagesExcludeOptionalModules()` | 142 |  |
| `static void TestR21ExtensionManifestHasFourteenCommandsAndYamaLanguage()` | 157 |  |
| `static void TestR21BridgeRoutesAllFourteenCommands()` | 181 |  |
| `static void TestR21ProductDeclaresYamaFirstLanguage()` | 205 |  |
| `static void TestR21EveryTemplatePassesProjectContract()` | 217 |  |
| `static void TestR21ProjectGateScriptIsOfflineAndFailClosed()` | 234 |  |
| `static void TestR21SevenConfigDigestsAndHonestBoundary()` | 253 |  |

### 源文件 `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs`

该文件 324 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.IO`, `System.Text.Json`, `YamaEngine.Scripting.Abi`

#### `YamaEngine.Tests.YamaScriptBindingLoaderTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/YamaScriptBindingLoaderTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第二十三轮回归（14 项）：声明 → 运行时加载器 → L2 绑定 ABI 的真实链路。 / 锁住三件事：声明带 target 且指向真实场景对象、加载器 fail-closed、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR23SchemaRequiresTargetAndSingleExtension()` | 61 |  |
| `static void TestR23LanguageProfileDeclaresYscriptAndRuntimeLoader()` | 79 |  |
| `static void TestR23AllTemplateDeclarationsTargetRealSceneObjects()` | 95 |  |
| `static void TestR23NoLegacyYamaDeclarationsRemain()` | 119 |  |
| `static void TestR23DeclarationParserIsStrictOnTarget()` | 143 |  |
| `static void TestR23DeclarationParserRejectsUnknownTopLevelField()` | 162 |  |
| `static void TestR23DeclarationParserRejectsExtraTypedValueField()` | 172 |  |
| `static void TestR23LoaderLoadsRealProjectDeclarations()` | 182 |  |
| `static void TestR23LoaderIsFailClosedOnUnregisteredType()` | 204 |  |
| `static void TestR23LoaderIsFailClosedOnUnresolvedNode()` | 217 |  |
| `static void TestR23LoaderIsFailClosedOnMalformedDeclaration()` | 228 |  |
| `static void TestR23LoaderRegistersOnlyRealLifecycleImplementations()` | 249 |  |
| `static void TestR23LoaderRejectsMissingOrEmptyScriptsFolder()` | 275 |  |
| `static void TestR23NineDigestsAndProjectEntryPoint()` | 297 |  |
| `int Ready` | 317 |  |
| `void OnReady()` | 318 |  |
| `void OnProcess(double deltaSeconds)` | 319 |  |
| `void OnPhysics(double deltaSeconds)` | 320 |  |
| `void OnDestroy()` | 321 |  |

### 源文件 `YamaEngine.Tests/YamaScriptBindingTests.cs`

该文件 298 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.IO`, `System.Text.Json`, `YamaEngine.Scripting.Abi`

#### `YamaEngine.Tests.YamaScriptBindingTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/YamaScriptBindingTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第二十二轮回归（12 项）：YAMA 行为层声明 → 已实现 L2 绑定 ABI 的真实接线。 / 证明「用 YAMA 开发游戏」不只是摆场景，还能声明行为并被还原成

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR22SchemaDeclaresStrictBindingContract()` | 77 |  |
| `static void TestR22LanguageProfileDeclaresHonestScriptBinding()` | 104 |  |
| `static void TestR22ExampleDeclarationParsesStrictly()` | 124 |  |
| `static void TestR22AllTemplateDeclarationsParse()` | 139 |  |
| `static void TestR22ProjectContractsPointAtScriptFolder()` | 152 |  |
| `static void TestR22VariantValuesRoundTripExactly()` | 168 |  |
| `static void TestR22IllegalKindIsRejected()` | 183 |  |
| `static void TestR22WrongValueTypeIsRejected()` | 197 |  |
| `static void TestR22BadLifecycleHookIsRejected()` | 209 |  |
| `static void TestR22CreateBindingReallyRestoresAbi()` | 219 |  |
| `static void TestR22UnregisteredTypeIsFailClosed()` | 238 |  |
| `static void TestR22SignalsAndLifecycleDoNotFakeWiring()` | 250 |  |
| `static void TestR22NineConfigDigestsAndSpecDocNoLongerStale()` | 266 |  |
| `int Ready` | 291 |  |
| `void OnReady()` | 292 |  |
| `void OnProcess(double deltaSeconds)` | 293 |  |
| `void OnPhysics(double deltaSeconds)` | 294 |  |
| `void OnDestroy()` | 295 |  |

### 源文件 `YamaEngine.Tests/YamaScriptHostTests.cs`

该文件 414 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.IO`, `System.Text.Json`, `YamaEngine.CodeEditing`, `YamaEngine.Core`, `YamaEngine.Scripting.Abi`

#### `YamaEngine.Tests.YamaScriptHostTests`

- 类别：`public static class`
- 声明位置：`YamaEngine.Tests/YamaScriptHostTests.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：32
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 第二十四轮回归（12 项）+ 第二十五轮固定步长（6 项）： / 声明 → ScriptBinding → **真实帧循环** → 生命周期派发 / 帧级断点暂停

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR24EngineSystemsExposesScriptHost()` | 65 |  |
| `static void TestR24HostAttachDrivesProcessAndPhysics()` | 77 |  |
| `static void TestR24HostSkipsScriptsWhenEngineIsPaused()` | 102 |  |
| `static void TestR24HostRejectsUncleanLoadResult()` | 119 |  |
| `static void TestR24FrameBreakpointStopsFrameDrive()` | 138 |  |
| `static void TestR24DebugContinueResumesFrameDrive()` | 161 |  |
| `static void TestR24HitCountBreakpointFiresOnSecondFrame()` | 179 |  |
| `static void TestR24FrameBreakpointExposesLocalsAndCallStack()` | 195 |  |
| `static void TestR24ConditionalFrameBreakpoint()` | 218 |  |
| `static void TestR24LifecycleExceptionIsIsolatedAndExposed()` | 232 |  |
| `static void TestR24DetachClearsStateAndStopsDrive()` | 246 |  |
| `static void TestR24ContractsAndDocsDeclareHonestBoundary()` | 260 |  |
| `static void TestR25PhysicsUsesFixedStepNotOnePerFrame()` | 293 |  |
| `static void TestR25BreakpointFreezesPhysicsClock()` | 309 |  |
| `static void TestR25EnginePauseDoesNotAdvancePhysicsClock()` | 326 |  |
| `static void TestR25EveryPhysicsStepReceivesConstantDelta()` | 339 |  |
| `static void TestR25MaxStepsClampIsExposedThroughHost()` | 354 |  |
| `static void TestR25ContractsDeclareSchedulingOnlyBoundary()` | 367 |  |
| `double Speed` | 392 |  |
| `int ReadyCalls` | 393 |  |
| `int ProcessCalls` | 394 |  |
| `int PhysicsCalls` | 395 |  |
| `int DestroyCalls` | 396 |  |
| `readonly List<double> PhysicsDeltas = new List<double>()` | 397 |  |
| `void OnReady()` | 398 |  |
| `void OnProcess(double deltaSeconds)` | 399 |  |
| `void OnPhysics(double deltaSeconds)` | 400 |  |
| `void OnDestroy()` | 402 |  |
| `void OnReady()` | 407 |  |
| `void OnProcess(double deltaSeconds)` | 408 |  |
| `void OnPhysics(double deltaSeconds)` | 410 |  |
| `void OnDestroy()` | 411 |  |

