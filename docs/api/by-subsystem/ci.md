# API 参考 · ci

> 源码目录 `ci` 下 26 个 C# 文件、26 个类型声明、831 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 26 |
| 类型声明 | 26 |
| 公开/受保护成员 | 831 |
| 带 XML/行注释的类型 | 12 |
| 源码行数（含注释与空行） | 10596 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Tests` — 26 个类型

## 类型与成员

### 源文件 `ci/quarantine-tests/AdvancedNavigationDepthTests.cs`

该文件 417 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AdvancedNavigationDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/AdvancedNavigationDepthTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：32
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / AdvancedNavigationSystem 深度测试。覆盖 CompactHeightfield、NavMeshTile、NavMeshLink、 / NavMeshModifier、NavMeshTileCache LRU、AdvancedPathSmoother、DynamicNavMesh。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestCompactHeightfieldConstruction()` | 24 |  |
| `static void TestCompactHeightfieldWithSpanCount()` | 36 |  |
| `static void TestCompactHeightfieldIndex()` | 48 |  |
| `static void TestCompactHeightfieldAddSpan()` | 57 |  |
| `static void TestNavMeshTileDefaults()` | 68 |  |
| `static void TestNavMeshTileAliases()` | 84 |  |
| `static void TestNavMeshTilePolyCount()` | 94 |  |
| `static void TestNavMeshTileBuildBvhEmpty()` | 101 |  |
| `static void TestNavMeshLinkDefaults()` | 111 |  |
| `static void TestNavMeshLinkToBaseLink()` | 124 |  |
| `static void TestNavMeshLinkTypeValues()` | 142 |  |
| `static void TestModifierDefaults()` | 151 |  |
| `static void TestModifierContainsIgnoreY()` | 161 |  |
| `static void TestModifierContainsWithY()` | 174 |  |
| `static void TestModifierDisabledNotContains()` | 187 |  |
| `static void TestTileCacheDefaults()` | 200 |  |
| `static void TestTileCachePutGet()` | 209 |  |
| `static void TestTileCacheMissNoLoader()` | 224 |  |
| `static void TestTileCacheLoader()` | 232 |  |
| `static void TestTileCacheLRUEviction()` | 248 |  |
| `static void TestTileCacheUnload()` | 267 |  |
| `static void TestTileCacheOverwrite()` | 276 |  |
| `static void TestPathSmootherStringPullStraight()` | 290 |  |
| `static void TestPathSmootherStringPullWithCorner()` | 304 |  |
| `static void TestPathSmootherStringPullEmpty()` | 324 |  |
| `static void TestPathSmootherStringPullSingle()` | 331 |  |
| `static void TestPathSmootherBezierSmooth()` | 341 |  |
| `static void TestDynamicNavMeshDefaults()` | 359 |  |
| `static void TestDynamicNavMeshAddObstacle()` | 371 |  |
| `static void TestDynamicNavMeshAddRemoveModifier()` | 380 |  |
| `static void TestDynamicNavMeshAddLink()` | 394 |  |
| `static void TestNavTileFromNavigation()` | 408 |  |

### 源文件 `ci/quarantine-tests/AudioDSPRealDepthTests.cs`

该文件 760 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Linq`, `YamaEngine.Audio`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.AudioDSPRealDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/AudioDSPRealDepthTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：75
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / AudioDSPReal 深度测试。覆盖 AudioFormatDescriptor / AudioBuffer / Biquad / OnePole / Linkwitz-Riley / Allpass / Comb / MovingAverage 滤波器 / FFT / Window

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestAudioSampleFormatEnumValues()` | 23 |  |
| `static void TestFormatDescriptorDefaults()` | 35 |  |
| `static void TestFormatDescriptorCustom()` | 44 |  |
| `static void TestFormatDescriptorDurationSeconds()` | 53 |  |
| `static void TestFormatDescriptorDurationZeroRate()` | 61 |  |
| `static void TestFormatDescriptorBytesPerSample()` | 67 |  |
| `static void TestFormatDescriptorClone()` | 77 |  |
| `static void TestAudioBufferDefaults()` | 89 |  |
| `static void TestAudioBufferChannelAccess()` | 98 |  |
| `static void TestAudioBufferClear()` | 108 |  |
| `static void TestAudioBufferToFromInterleaved()` | 116 |  |
| `static void TestAudioBufferStaticToInterleaved()` | 128 |  |
| `static void TestAudioBufferStaticToPlanar()` | 138 |  |
| `static void TestAudioBufferMixInAndGain()` | 148 |  |
| `static void TestAudioBufferReadFrameRoundTrip()` | 160 |  |
| `static void TestAudioBufferWriteFrame()` | 174 |  |
| `static void TestAudioBufferDispose()` | 185 |  |
| `static void TestBiquadDefaultLowPass()` | 195 |  |
| `static void TestBiquadHighPassDCNearZero()` | 205 |  |
| `static void TestBiquadProcessDCLowPass()` | 213 |  |
| `static void TestBiquadProcessDCHighPass()` | 223 |  |
| `static void TestBiquadReset()` | 232 |  |
| `static void TestBiquadNotchBlocksFrequency()` | 243 |  |
| `static void TestBiquadAllPassGainIsOne()` | 253 |  |
| `static void TestBiquadPeakingEQBoost()` | 264 |  |
| `static void TestOnePoleDefault()` | 275 |  |
| `static void TestOnePoleHighPassDC()` | 284 |  |
| `static void TestOnePoleReset()` | 292 |  |
| `static void TestLinkwitzRileyDefaults()` | 303 |  |
| `static void TestLinkwitzRileyCrossoverSum()` | 310 |  |
| `static void TestLinkwitzRileyLowPassDC()` | 319 |  |
| `static void TestAllpassUnityGain()` | 335 |  |
| `static void TestAllpassFeedbackClamp()` | 356 |  |
| `static void TestAllpassReset()` | 364 |  |
| `static void TestCombFeedbackClamp()` | 376 |  |
| `static void TestCombZeroInputSilence()` | 386 |  |
| `static void TestCombImpulseDecay()` | 394 |  |
| `static void TestMovingAverageDCCapture()` | 411 |  |
| `static void TestMovingAverageSinglePulse()` | 420 |  |
| `static void TestMovingAverageMinLength()` | 433 |  |
| `static void TestMovingAverageReset()` | 440 |  |
| `static void TestFFTPowerOfTwo()` | 451 |  |
| `static void TestFFTLog2()` | 460 |  |
| `static void TestFFTForwardDC()` | 467 |  |
| `static void TestFFTInverseRoundTrip()` | 482 |  |
| `static void TestFFTMagnitude()` | 500 |  |
| `static void TestFFTPowerSpectrum()` | 508 |  |
| `static void TestFFTBinFrequency()` | 516 |  |
| `static void TestFFTFrequencyToBin()` | 524 |  |
| `static void TestWindowRectangular()` | 532 |  |
| `static void TestWindowHannEndsAtZero()` | 538 |  |
| `static void TestWindowHannMidPeak()` | 545 |  |
| `static void TestWindowHammingEndsAtNonZero()` | 551 |  |
| `static void TestWindowBlackmanEndsNearZero()` | 557 |  |
| `static void TestApplyWindowModifies()` | 563 |  |
| `static void TestBesselI0()` | 572 |  |
| `static void TestCompressorDefaults()` | 581 |  |
| `static void TestCompressorRatioClamp()` | 593 |  |
| `static void TestCompressorReleaseClamp()` | 600 |  |
| `static void TestCompressorBelowThresholdNoCompression()` | 607 |  |
| `static void TestCompressorAboveThresholdCompresses()` | 619 |  |
| `static void TestCompressorReset()` | 634 |  |
| `static void TestExpanderDefaults()` | 646 |  |
| `static void TestExpanderRatioClamp()` | 652 |  |
| `static void TestExpanderReleaseClamp()` | 659 |  |
| `static void TestLimiterDefaults()` | 668 |  |
| `static void TestLimiterHardMode()` | 676 |  |
| `static void TestLimiterBrickwall()` | 690 |  |
| `static void TestLimiterLimitModeEnum()` | 700 |  |
| `static void TestNoiseGateDefaults()` | 709 |  |
| `static void TestNoiseGateReleaseClamp()` | 719 |  |
| `static void TestNoiseGateRangeClamp()` | 726 |  |
| `static void TestNoiseGateClosesOnSilence()` | 733 |  |
| `static void TestTransientDesignerDefaults()` | 745 |  |
| `static void TestTransientDesignerSilencePassthrough()` | 752 |  |

### 源文件 `ci/quarantine-tests/CelEQSDepthTests.cs`

该文件 614 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.AI`, `YamaEngine.GameFramework`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CelEQSDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/CelEQSDepthTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：51
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 环境查询系统（EQS）深度测试。对齐 UE5 Environment Query System。 / 覆盖：QueryItem / Context / Result / 6 Generators / 10 Tests / Query / Manager。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestItemDefaults()` | 43 |  |
| `static void TestItemWithPosition()` | 53 |  |
| `static void TestContextDefaults()` | 63 |  |
| `static void TestContextSetQuerier()` | 73 |  |
| `static void TestResultEmpty()` | 85 |  |
| `static void TestResultSorting()` | 94 |  |
| `static void TestResultInvalidFilter()` | 110 |  |
| `static void TestResultTruncateTo()` | 123 |  |
| `static void TestResultGetTopItems()` | 134 |  |
| `static void TestResultGetRandomTopItem()` | 146 |  |
| `static void TestGenAllActorsOfType()` | 160 |  |
| `static void TestGenAllActorsByTag()` | 172 |  |
| `static void TestGenActorsInRadius()` | 185 |  |
| `static void TestGenPointsInRadius()` | 198 |  |
| `static void TestGenGrid()` | 209 |  |
| `static void TestGenAlongPath()` | 217 |  |
| `static void TestGenCurrentLocation()` | 234 |  |
| `static void TestDistancePreferCloser()` | 245 |  |
| `static void TestDistancePreferFurther()` | 255 |  |
| `static void TestDistanceClamp()` | 263 |  |
| `static void TestTraceVisible()` | 271 |  |
| `static void TestTraceBlocked()` | 280 |  |
| `static void TestTraceOutOfRange()` | 289 |  |
| `static void TestDotForward()` | 298 |  |
| `static void TestDotPerpendicular()` | 307 |  |
| `static void TestAngleSmaller()` | 317 |  |
| `static void TestAnglePerpendicular()` | 326 |  |
| `static void TestPathCost()` | 335 |  |
| `static void TestBlackboardExactMatch()` | 346 |  |
| `static void TestBlackboardOffByOne()` | 355 |  |
| `static void TestNoiseRandom()` | 365 |  |
| `static void TestHeightPreferHigher()` | 377 |  |
| `static void TestCoverWithBlock()` | 385 |  |
| `static void TestCoverNoBlock()` | 395 |  |
| `static void TestMultipleBest()` | 404 |  |
| `static void TestMultipleAverage()` | 418 |  |
| `static void TestCurveLinear()` | 432 |  |
| `static void TestCurveConstant()` | 439 |  |
| `static void TestCurveParabolic()` | 446 |  |
| `static void TestQueryDefaults()` | 456 |  |
| `static void TestQueryExecuteWithDistance()` | 465 |  |
| `static void TestQueryMaxResults()` | 485 |  |
| `static void TestQueryNoGenerator()` | 498 |  |
| `static void TestQueryNoItems()` | 506 |  |
| `static void TestQueryClone()` | 515 |  |
| `static void TestManagerRegisterQuery()` | 529 |  |
| `static void TestManagerExecuteByName()` | 540 |  |
| `static void TestManagerCache()` | 552 |  |
| `static void TestManagerCacheExpired()` | 571 |  |
| `static void TestManagerClearCache()` | 591 |  |
| `static void TestManagerUnregisteredQuery()` | 606 |  |

### 源文件 `ci/quarantine-tests/CelFSMDepthTests.cs`

该文件 400 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CelFSMDepthTests`

- 类别：`public sealed class`
- 声明位置：`ci/quarantine-tests/CelFSMDepthTests.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：30
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Flag` | 15 |  |
| `int EnterCount, UpdateCount, ExitCount` | 16 |  |
| `float Accum` | 17 |  |
| `List<string> Log = new()` | 18 |  |
| `void Mark(string s)` | 19 |  |
| `static void TestStateDefaults()` | 29 | summary>State 默认值：名称/空 Tags/0 时长/无回调。</summary> |
| `static void TestStateLifecycleCallbacks()` | 40 | summary>State Enter/Update/Exit 触发对应回调，ElapsedTime 累计。</summary> |
| `static void TestStateAddTransition()` | 56 | summary>AddTransition 创建内嵌转换（源=当前状态）。</summary> |
| `static void TestStateDurationExpiry()` | 66 | summary>IsDurationExpired：MaxDuration=0 永不过期，>0 时到点过期。</summary> |
| `static void TestTransitionEvaluate()` | 86 | summary>Transition.Evaluate：条件满足返回 true，否则 false。</summary> |
| `static void TestTransitionPriorityDefault()` | 94 | summary>Transition 优先级默认 0，数值越小越优先。</summary> |
| `static void TestTransitionOneShot()` | 101 | summary>OneShot 转换触发一次后不再触发，ResetOneShotTransitions 复位。</summary> |
| `static void TestSMStartEntersInitial()` | 115 | summary>AddState 设置初始状态，Start 进入初始状态。</summary> |
| `static void TestSMUpdateBeforeStartNoop()` | 129 | summary>未 Start 时 Update 不推进状态。</summary> |
| `static void TestSMTransitionSwitchesState()` | 141 | summary>转换条件满足时切换状态并触发 OnExit/OnEnter/OnStateChanged。</summary> |
| `static void TestSMGlobalTransition()` | 161 | summary>全局转换（FromState=null）从任何状态都能触发。</summary> |
| `static void TestSMTransitionPriority()` | 177 | summary>优先级高的转换（数值更小）优先选择。</summary> |
| `static void TestSMForceState()` | 192 | summary>ForceState 直接切换状态（绕过条件）。</summary> |
| `static void TestSMStop()` | 204 | summary>Stop 退出当前状态并置 IsRunning=false。</summary> |
| `static void TestSMInternalTransition()` | 217 | summary>状态内转换（State.AddTransition）在 Update 时被检查。</summary> |
| `static void TestSMGetState()` | 232 | summary>GetState/GetStateNames 查询状态。</summary> |
| `static void TestSMOnTransitionCallback()` | 245 | summary>OnTransition 回调在转换时触发。</summary> |
| `static void TestSMHistoryState()` | 261 | summary>EnableHistory + GoToHistoryState 切回上一个状态。</summary> |
| `static void TestParallelSMConcurrent()` | 285 | summary>并行状态机多个独立 SM 同时推进。</summary> |
| `static void TestParallelSMRemoveMachine()` | 312 | summary>并行状态机 RemoveMachine 移除后不再推进。</summary> |
| `static void TestHSMRootPath()` | 333 | summary>层级状态机根状态与 GetCurrentStatePath。</summary> |
| `static void TestHSMForceRootState()` | 346 | summary>ForceRootState 强制切根状态。</summary> |
| `static void TestHSMSubStateMachinePath()` | 357 | summary>SetSubStateMachine + 路径 "Parent.Child"。</summary> |
| `static void TestHSMGetStateAtPath()` | 375 | summary>GetStateAtPath 通过路径找到嵌套状态。</summary> |
| `static void TestHSMGetCurrentStateHierarchy()` | 387 | summary>GetCurrentStateHierarchy 返回当前状态层级列表。</summary> |

### 源文件 `ci/quarantine-tests/CelGOAPDepthTests.cs`

该文件 647 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CelGOAPDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/CelGOAPDepthTests.cs:13`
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

### 源文件 `ci/quarantine-tests/CelStateTreeDepthTests.cs`

该文件 696 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.AI`, `YamaEngine.ECS`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.CelStateTreeDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/CelStateTreeDepthTests.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：68
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / StateTree（状态树）深度测试。对齐 UE5 StateTree。 / 覆盖：枚举 / Handle / Task 生命周期 / 内置任务 / 条件 / 转移 / 资产 / 实例 / ECS 系统 / 调试器。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> Log = new()` | 31 |  |
| `EStateTreeRunStatus TickResult = EStateTreeRunStatus.Running` | 32 |  |
| `RecordingTask(string name)` | 33 |  |
| `override void Enter(StateTreeContext ctx)` | 34 |  |
| `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | 35 |  |
| `override void Exit(StateTreeContext ctx, EStateTreeRunStatus status)` | 36 |  |
| `TrueCondition()` | 42 |  |
| `override bool Evaluate(StateTreeContext ctx)` | 43 |  |
| `FalseCondition()` | 49 |  |
| `override bool Evaluate(StateTreeContext ctx)` | 50 |  |
| `static void TestEnumTransitionType()` | 70 |  |
| `static void TestEnumRunStatus()` | 76 |  |
| `static void TestEnumComparisonOp()` | 82 |  |
| `static void TestEnumBlackboardValueType()` | 87 |  |
| `static void TestHandleInvalidDefault()` | 94 |  |
| `static void TestHandleWithNullInstance()` | 100 |  |
| `static void TestHandleWithZeroEntity()` | 108 |  |
| `static void TestTaskDefaults()` | 119 |  |
| `static void TestTaskEnterExitToggle()` | 127 |  |
| `static void TestWaitTask()` | 140 |  |
| `static void TestWaitTaskSucceeds()` | 150 |  |
| `static void TestWaitTaskResetsOnEnter()` | 160 |  |
| `static void TestSetBlackboardBool()` | 174 |  |
| `static void TestSetBlackboardInt()` | 184 |  |
| `static void TestSetBlackboardFloat()` | 192 |  |
| `static void TestSetBlackboardString()` | 200 |  |
| `static void TestSetBlackboardVector3()` | 208 |  |
| `static void TestSetBlackboardEntityId()` | 217 |  |
| `static void TestPlayAnimationNonLoop()` | 227 |  |
| `static void TestPlayAnimationLoop()` | 238 |  |
| `static void TestBBConditionEqual()` | 250 |  |
| `static void TestBBConditionMissingKey()` | 261 |  |
| `static void TestBBConditionGreaterThan()` | 267 |  |
| `static void TestBBConditionInRange()` | 278 |  |
| `static void TestTimerConditionNotYet()` | 291 |  |
| `static void TestTimerConditionExpired()` | 299 |  |
| `static void TestHasTargetNoKey()` | 310 |  |
| `static void TestHasTargetZeroId()` | 316 |  |
| `static void TestHealthConditionLowHp()` | 325 |  |
| `static void TestHealthConditionHighHp()` | 333 |  |
| `static void TestTransitionEmptyConditionsAlwaysTrue()` | 343 |  |
| `static void TestTransitionCanTransitionGate()` | 349 |  |
| `static void TestTransitionAndLogic()` | 357 |  |
| `static void TestStateEvaluateEnterConditions()` | 367 |  |
| `static void TestStateSortTransitions()` | 377 |  |
| `static void TestAssetAddAndGetState()` | 391 |  |
| `static void TestAssetNextState()` | 401 |  |
| `static void TestAssetDuplicateStateOverwrites()` | 412 |  |
| `static void TestInstanceBind()` | 423 |  |
| `static void TestInstanceBindEmptyAsset()` | 431 |  |
| `static void TestInstanceStart()` | 438 |  |
| `static void TestInstanceStartNoAsset()` | 448 |  |
| `static void TestInstanceStop()` | 455 |  |
| `static void TestInstanceTickTransitionsAfterTimer()` | 466 |  |
| `static void TestInstanceReenterState()` | 481 |  |
| `static void TestInstanceNextStateWraps()` | 502 |  |
| `static void TestInstancePause()` | 519 |  |
| `static void TestInstanceSucceededTransition()` | 531 |  |
| `static void TestInstanceFailedTransition()` | 548 |  |
| `static void TestInstanceReset()` | 564 |  |
| `static void TestInstanceStateDataResetsOnEnter()` | 579 |  |
| `static void TestSystemDefaults()` | 591 |  |
| `static void TestSystemAssignAndTick()` | 602 |  |
| `static void TestSystemTickRateThrottling()` | 618 |  |
| `static void TestSystemDisabledComponent()` | 640 |  |
| `static void TestDebuggerClearFrame()` | 657 |  |
| `static void TestDebuggerGetSnapshot()` | 669 |  |
| `static void TestDebuggerSummary()` | 684 |  |

### 源文件 `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs`

该文件 573 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.AI`, `YamaEngine.GameFramework`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.EnhancedPerceptionDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/EnhancedPerceptionDepthTests.cs:15`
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

### 源文件 `ci/quarantine-tests/LLMIntelligenceDepthTests.cs`

该文件 521 行；下列 1 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.LLMIntelligenceDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/LLMIntelligenceDepthTests.cs:16`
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

### 源文件 `ci/quarantine-tests/MassCrowdDepthTests.cs`

该文件 604 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.AI`, `YamaEngine.Physics`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.MassCrowdDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/MassCrowdDepthTests.cs:14`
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

### 源文件 `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs`

该文件 460 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.NavMeshBakingRealDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/NavMeshBakingRealDepthTests.cs:14`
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

### 源文件 `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs`

该文件 514 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.AI`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.NavMeshQueryRealDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/NavMeshQueryRealDepthTests.cs:15`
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

### 源文件 `ci/quarantine-tests/NpcRuntimeDeepTests.cs`

该文件 306 行；下列 1 个类型声明。
文件级 using（4）：`System.Numerics`, `YamaEngine.NPC.Runtime`, `YamaEngine.Physics.Reality`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.NpcRuntimeDeepTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/NpcRuntimeDeepTests.cs:10`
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

### 源文件 `ci/quarantine-tests/NpcRuntimeRegression.cs`

该文件 183 行；下列 1 个类型声明。
文件级 using（5）：`System.Numerics`, `System.Reflection`, `YamaEngine.NPC.Runtime`, `YamaEngine.Physics.Reality`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.NpcRuntimeRegression`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/NpcRuntimeRegression.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestRtRingLogEvictsOldest()` | 15 |  |
| `static void TestRtRingLogByActorAndSnapshot()` | 28 |  |
| `static void TestRtConflictResolverPrefersReflexOverLlm()` | 46 |  |
| `static void TestRtConflictResolverTieBreakBySequence()` | 56 |  |
| `static void TestRtConflictMergeBatchOnePerActor()` | 64 |  |
| `static void TestRtScaleProbe1000ActorsRespectsBudget()` | 83 |  |
| `static void TestRtScaleProbeIsDeterministic()` | 99 |  |
| `static void TestRealityScenarioWoodFireIgnitesAndConserves()` | 110 |  |
| `static void TestRealityScenarioHydrogenProducesWater()` | 119 |  |
| `static void TestRealityScenarioSteelFracturesUnderHeat()` | 127 |  |
| `static void TestRealityScenarioLibraryAllDeterministic()` | 135 |  |
| `static void TestRealityStressWalkStaysFiniteAndConserved()` | 143 |  |
| `static void TestRealityMassLedgerNetGasIsConsistent()` | 151 |  |
| `static void RunAll()` | 168 | summary> |

### 源文件 `ci/quarantine-tests/NpcRuntimeTests.cs`

该文件 260 行；下列 1 个类型声明。
文件级 using（3）：`System.Numerics`, `YamaEngine.NPC.Runtime`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.NpcRuntimeTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/NpcRuntimeTests.cs:9`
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

### 源文件 `ci/quarantine-tests/RealityCombustionDistributedTests.cs`

该文件 209 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Reality`

#### `YamaEngine.Tests.RealityCombustionDistributedTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/RealityCombustionDistributedTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / 分布式反应–扩散燃烧回归：逐格点组分场 + 共享温度场。 / 覆盖：总包反应配平、元素守恒（反应+扩散下不变）、限流反应物（当量比）、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestR7ElementInventoryConservedUnderBurn()` | 59 | summary>元素守恒：点火充分燃烧前后 C/H/O 总量不变（反应配平 + 扩散守恒）。</summary> |
| `static void TestR7CompleteCombustionWithExcessOxidizer()` | 79 | summary>氧化剂过量 -> 完全燃烧：燃料趋尽，产物按计量比生成，账本平衡。</summary> |
| `static void TestR7OxidizerStarvedIncompleteCombustion()` | 100 | summary>氧化剂匮乏 -> 不完全燃烧：氧气耗尽而燃料剩余（限流反应物）。</summary> |
| `static void TestR7NoFuelNoHeatReleased()` | 119 | summary>无燃料 -> 不产生任何热量（杜绝隐式能量）。</summary> |
| `static void TestR7NoOxidizerNoHeatReleased()` | 128 | summary>无氧化剂 -> 不产生任何热量。</summary> |
| `static void TestR7FlameFrontPropagatesFromIgnitionSource()` | 139 | summary> |
| `static void TestR7DeterministicReplay()` | 162 | summary>逐位确定性：两次相同初始条件的运行产生完全相同的快照。</summary> |
| `static void TestR7NoIgnitionNoReactionBelowIgnitionPoint()` | 179 | summary>燃点门控：未达燃点时即使有燃料+氧化剂也不反应。</summary> |
| `static void TestR7OverallReactionIsBalanced()` | 191 | summary>构造即校验总包反应配平（CH4+2O2->CO2+2H2O 对 C/H/O 净计量和为 0）。</summary> |

### 源文件 `ci/quarantine-tests/SimulationBridgeTests.cs`

该文件 164 行；下列 1 个类型声明。
文件级 using（4）：`System.Numerics`, `YamaEngine.NPC.Runtime`, `YamaEngine.Physics.Reality`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.SimulationBridgeTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/SimulationBridgeTests.cs:10`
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

### 源文件 `ci/quarantine-tests/SmartObjectsDepthTests.cs`

该文件 740 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.AI`, `YamaEngine.ECS`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.SmartObjectsDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/SmartObjectsDepthTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：51
- 命名空间：`YamaEngine.Tests`
- 源码注释摘要：summary> / Smart Objects 智能物体系统深度测试。覆盖槽位定义/标签过滤/空间哈希查询 / 排序模式/预留释放/多用户容量/校验委托/ECS 组件与系统同步。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestTagValues()` | 25 |  |
| `static void TestTagFlags()` | 40 |  |
| `static void TestSlotStateValues()` | 48 |  |
| `static void TestQuerySortModeValues()` | 56 |  |
| `static void TestSlotRefValidity()` | 65 |  |
| `static void TestSlotRefEquality()` | 73 |  |
| `static void TestSlotRefToString()` | 85 |  |
| `static void TestSlotDefaults()` | 95 |  |
| `static void TestDbDefaults()` | 110 |  |
| `static void TestDbCustomCellSize()` | 117 |  |
| `static void TestDbRegisterAssignsId()` | 125 |  |
| `static void TestDbRegisterPreservesId()` | 135 |  |
| `static void TestDbRegisterNullReturnsZero()` | 146 |  |
| `static void TestDbUnregister()` | 152 |  |
| `static void TestDbUnregisterUnknownSafe()` | 164 |  |
| `static void TestDbGetEntryGetSlot()` | 170 |  |
| `static void TestDbEnumerateObjectIds()` | 185 |  |
| `static void TestSlotWorldTransform()` | 197 |  |
| `static void TestSlotWorldTransformWithScale()` | 221 |  |
| `static void TestSlotWorldTransformWithRotation()` | 240 |  |
| `static void TestReserveRelease()` | 264 |  |
| `static void TestReserveDisabledFails()` | 282 |  |
| `static void TestReserveWrongUserReleaseFails()` | 291 |  |
| `static void TestReserveUnknownSlotFails()` | 304 |  |
| `static void TestMultiUserSlot()` | 310 |  |
| `static void TestQueryEmptyDb()` | 335 |  |
| `static void TestQueryReturnsMatch()` | 343 |  |
| `static void TestQueryTagUnion()` | 361 |  |
| `static void TestQueryExcludedTags()` | 377 |  |
| `static void TestQueryDistanceFilter()` | 393 |  |
| `static void TestQueryOccupiedFilteredOut()` | 410 |  |
| `static void TestQueryNearestSort()` | 426 |  |
| `static void TestQueryPrioritySort()` | 445 |  |
| `static void TestQueryMaxResultsTruncation()` | 464 |  |
| `static void TestQueryValidationCondition()` | 481 |  |
| `static void TestQuerySlotLevelValidation()` | 509 |  |
| `static void TestQueryDisabledEntry()` | 536 |  |
| `static void TestQueryResultFields()` | 550 |  |
| `static void TestUpdateTransformRecalculatesWorld()` | 572 |  |
| `static void TestUpdateTransformUnknownSafe()` | 589 |  |
| `static void TestEcsComponents()` | 597 |  |
| `static void TestEcsSystemDefaults()` | 615 |  |
| `static void TestEcsSystemRegisterObject()` | 625 |  |
| `static void TestEcsSystemRegisterObjectNoEntity()` | 641 |  |
| `static void TestEcsSystemUpdateSyncsTransform()` | 649 |  |
| `static void TestEcsSystemUpdateCleansDeadObject()` | 668 |  |
| `static void TestEcsSystemUpdateCleansDeadUser()` | 683 |  |
| `static void TestInteractionInterface()` | 708 |  |
| `static void TestSitInteractionDefaults()` | 717 |  |
| `static void TestCoverInteractionExists()` | 728 |  |
| `static void TestPatrolSentryInteractionExists()` | 734 |  |

### 源文件 `ci/quarantine-tests/UnityAssetDatabaseDepthTests.cs`

该文件 227 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.IO`, `YamaEngine.Assets`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityAssetDatabaseDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/UnityAssetDatabaseDepthTests.cs:11`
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

### 源文件 `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs`

该文件 305 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Linq`, `YamaEngine.Build`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityBuildPipelineDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/UnityBuildPipelineDepthTests.cs:11`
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

### 源文件 `ci/quarantine-tests/UnityBundleVersionDepthTests.cs`

该文件 251 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.IO`, `YamaEngine.Build`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityBundleVersionDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/UnityBundleVersionDepthTests.cs:11`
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

### 源文件 `ci/quarantine-tests/UnityCinemachineDepthTests.cs`

该文件 494 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Sequencer`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityCinemachineDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/UnityCinemachineDepthTests.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：41
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestEnumValues()` | 24 |  |
| `static void TestBlendDefaults()` | 53 |  |
| `static void TestBlendLinearUpdate()` | 62 |  |
| `static void TestBlendHardCut()` | 73 |  |
| `static void TestBlendEaseInOut()` | 83 |  |
| `static void TestBlendCustomCurve()` | 91 |  |
| `static void TestBlendZeroDurationInstantComplete()` | 103 |  |
| `static void TestBlendResetRestores()` | 111 |  |
| `static void TestVirtualCameraDefaults()` | 124 |  |
| `static void TestVirtualCameraSetDirectState()` | 136 |  |
| `static void TestVirtualCameraNamePriorityCtor()` | 148 |  |
| `static void TestCameraShakeDefaults()` | 159 |  |
| `static void TestCameraShakeLifecycle()` | 170 |  |
| `static void TestCameraShakeStopManual()` | 182 |  |
| `static void TestCameraShakeReset()` | 192 |  |
| `static void TestCameraNoiseEvaluate()` | 203 |  |
| `static void TestCameraNoiseLayers()` | 211 |  |
| `static void TestImpulseListenerDefaults()` | 224 |  |
| `static void TestImpulseListenerDisabledIgnores()` | 234 |  |
| `static void TestImpulseListenerChannelFilter()` | 242 |  |
| `static void TestImpulseListenerReceiveStarts()` | 253 |  |
| `static void TestBrainInitialState()` | 267 |  |
| `static void TestBrainAddCameraPrioritySort()` | 277 |  |
| `static void TestBrainAddNullThrows()` | 292 |  |
| `static void TestBrainRemoveCamera()` | 301 |  |
| `static void TestBrainUpdateActivatesHighestPriority()` | 311 |  |
| `static void TestBrainUpdateInactiveSkipped()` | 322 |  |
| `static void TestBrainFallbackWhenNoneActive()` | 334 |  |
| `static void TestBrainPrioritySwitchWithBlend()` | 343 |  |
| `static void TestBrainUserOverride()` | 362 |  |
| `static void TestBrainUserOverrideBlocksUpdate()` | 376 |  |
| `static void TestBrainTriggerImpulse()` | 388 |  |
| `static void TestFollowCameraDefaults()` | 400 |  |
| `static void TestLookAtCameraDefaults()` | 408 |  |
| `static void TestFreeLookRigPosition()` | 416 |  |
| `static void TestPathCameraRequiresTwoPoints()` | 426 |  |
| `static void TestPathCameraMovesAlong()` | 436 |  |
| `static void TestStateDrivenCameraSwitch()` | 447 |  |
| `static void TestStateDrivenCameraOnStateChanged()` | 465 |  |
| `static void TestClearShotCameraDefaults()` | 474 |  |
| `static void TestClearShotCameraEvaluatesBest()` | 483 |  |

### 源文件 `ci/quarantine-tests/UnityColorGradingDepthTests.cs`

该文件 301 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Rendering`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityColorGradingDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/UnityColorGradingDepthTests.cs:12`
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

### 源文件 `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs`

该文件 283 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections`, `System.Collections.Generic`, `YamaEngine.Scripting`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityCoroutineYieldDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs:12`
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

### 源文件 `ci/quarantine-tests/UnityEditorSerializationDepthTests.cs`

该文件 129 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Linq`, `YamaEngine.Scripting`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityEditorSerializationDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/UnityEditorSerializationDepthTests.cs:10`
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

### 源文件 `ci/quarantine-tests/UnityPackageVersionDepthTests.cs`

该文件 265 行；下列 1 个类型声明。
文件级 using（3）：`System`, `YamaEngine.Packages`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnityPackageVersionDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/UnityPackageVersionDepthTests.cs:10`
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

### 源文件 `ci/quarantine-tests/UnitySceneManagerDepthTests.cs`

该文件 273 行；下列 1 个类型声明。
文件级 using（3）：`System`, `YamaEngine.GameFramework`, `static YamaEngine.Tests.TestHelpers`

#### `YamaEngine.Tests.UnitySceneManagerDepthTests`

- 类别：`public static class`
- 声明位置：`ci/quarantine-tests/UnitySceneManagerDepthTests.cs:10`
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

