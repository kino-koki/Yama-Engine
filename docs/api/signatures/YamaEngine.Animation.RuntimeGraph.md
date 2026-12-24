# 签名倒排索引 · `YamaEngine.Animation.RuntimeGraph`

> 122 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 122 |
| 不同成员名 | 105 |
| 涉及类型 | 20 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Add` | `RootMotionAccumulator` | `void Add(RootMotionDelta delta, float weight)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 757 |
| `AddInput` | `BlendNode` | `void AddInput(AnimGraphNode child, float weight)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 259 |
| `AddKey` | `RuntimeAnimCurve` | `void AddKey(float time, float value)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 795 |
| `AddMember` | `AnimSyncGroup` | `void AddMember(PoseNode node)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 909 |
| `AddNode` | `RuntimeAnimGraph` | `void AddNode(AnimGraphNode node)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 1024 |
| `AddState` | `StateNode` | `void AddState(RuntimeGraphState state)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 396 |
| `All` | `AnimSyncGroupManager` | `IEnumerable<AnimSyncGroup> All` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 1007 |
| `AllNodes` | `RuntimeAnimGraph` | `List<AnimGraphNode> AllNodes` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 1021 |
| `AnimGraphNode` | `AnimGraphNode` | `T AddChild<T>(T child) where T : AnimGraphNode` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 127 |
| `AnimSyncGroup` | `AnimSyncGroup` | `AnimSyncGroup(string name)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 906 |
| `BlendDuration` | `RuntimeGraphTransition` | `float BlendDuration` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 372 |
| `BlendNode` | `BlendNode` | `BlendNode()` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 256 |
| `BoneCount` | `EvaluationContext` | `int BoneCount` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 42 |
| `BoneMask` | `BoneMask` | `BoneMask(int boneCount)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 596 |
| `CachedPose` | `AnimGraphNode` | `AnimPoseOutput? CachedPose` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 97 |
| `Children` | `AnimGraphNode` | `List<AnimGraphNode> Children` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 85 |
| `ClampExtrapolate` | `RuntimeAnimCurve` | `bool ClampExtrapolate` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 793 |
| `Clip` | `PoseNode` | `AnimationClip? Clip` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 149 |
| `Collect` | `RuntimeAnimGraph` | `void Collect(AnimGraphNode? root)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 1030 |
| `ComputeBoneWeights` | `CurveBoneWeightDriver` | `float[] ComputeBoneWeights(Skeleton skeleton)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 854 |
| `Condition` | `RuntimeGraphTransition` | `Func<EvaluationContext, bool> Condition` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 371 |
| `Context` | `RuntimeGraphEvaluator` | `EvaluationContext Context` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 1070 |
| `CurrentScalarWeight` | `CurveBoneWeightDriver` | `float CurrentScalarWeight` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 870 |
| `CurrentStateName` | `StateNode` | `string CurrentStateName` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 388 |
| `CurrentTime` | `EvaluationContext` | `float CurrentTime` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 48 |
| `CurrentTime` | `PoseNode` | `float CurrentTime` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 158 |
| `Curve` | `CurveBoneWeightDriver` | `RuntimeAnimCurve Curve` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 836 |
| `CurveScale` | `CurveBoneWeightDriver` | `float CurveScale` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 851 |
| `DeltaTime` | `EvaluationContext` | `float DeltaTime` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 45 |
| `Empty` | `BoneMask` | `static BoneMask Empty(int boneCount)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 607 |
| `Enabled` | `AnimGraphNode` | `bool Enabled` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 94 |
| `Evaluate` | `AnimGraphNode` | `AnimPoseOutput? Evaluate(EvaluationContext ctx)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 117 |
| `Evaluate` | `RuntimeAnimCurve` | `float Evaluate(float t)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 802 |
| `Evaluate` | `RuntimeGraphEvaluator` | `AnimPoseOutput? Evaluate(float deltaTime)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 1087 |
| `EvaluationContext` | `EvaluationContext` | `EvaluationContext(Skeleton skeleton)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 59 |
| `Extract` | `RootMotionExtractor` | `static RootMotionDelta Extract(AnimationClip clip, Skeleton skeleton, float prevTime, float curTime, int rootBoneIndex)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 732 |
| `ExtractRootMotion` | `PoseNode` | `bool ExtractRootMotion` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 167 |
| `Find` | `AnimSyncGroupManager` | `AnimSyncGroup? Find(string name)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 998 |
| `FrameId` | `EvaluationContext` | `int FrameId` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 51 |
| `From` | `RuntimeGraphTransition` | `string From` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 369 |
| `FromNames` | `BoneMask` | `static BoneMask FromNames(Skeleton skeleton, IEnumerable<string> boneNames, bool includeChildren = true)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 610 |
| `FullBody` | `BoneMask` | `static BoneMask FullBody(int boneCount)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 599 |
| `GetOrCreate` | `AnimSyncGroupManager` | `AnimSyncGroup GetOrCreate(string name)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 988 |
| `GetRootMotion` | `RuntimeGraphEvaluator` | `RootMotionDelta GetRootMotion()` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 1111 |
| `GotoState` | `StateNode` | `void GotoState(string name, bool instant = false)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 409 |
| `Graph` | `RuntimeGraphEvaluator` | `RuntimeAnimGraph Graph` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 1069 |
| `GroupLength` | `AnimSyncGroup` | `float GroupLength` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 925 |
| `Id` | `AnimGraphNode` | `int Id` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 79 |
| `Identity` | `RootMotionDelta` | `static RootMotionDelta Identity` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 712 |
| `Initialize` | `RuntimeAnimGraph` | `void Initialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 1045 |
| `InputValue` | `CurveBoneWeightDriver` | `float InputValue` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 839 |
| `InputWeights` | `BlendNode` | `List<float> InputWeights` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 254 |
| `Keys` | `RuntimeAnimCurve` | `List<(float Time, float Value)> Keys` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 790 |
| `LastEvalFrame` | `AnimGraphNode` | `int LastEvalFrame = -1` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 100 |
| `LayerNode` | `LayerNode` | `LayerNode()` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 654 |
| `Layers` | `LayerNode` | `List<AnimLayer> Layers` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 652 |
| `Leader` | `AnimSyncGroup` | `PoseNode? Leader` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 898 |
| `Length` | `PoseNode` | `float Length` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 180 |
| `Loop` | `PoseNode` | `bool Loop` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 155 |
| `Mask` | `AnimLayer` | `BoneMask? Mask` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 640 |
| `MaxWeight` | `CurveBoneWeightDriver` | `float MaxWeight` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 848 |
| `Members` | `AnimSyncGroup` | `List<PoseNode> Members` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 895 |
| `MinWeight` | `CurveBoneWeightDriver` | `float MinWeight` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 845 |
| `Mode` | `AnimLayer` | `AnimLayerBlendMode Mode` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 642 |
| `Motion` | `RuntimeGraphState` | `AnimGraphNode Motion` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 362 |
| `Name` | `AnimGraphNode` | `string Name` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 82 |
| `Name` | `AnimSyncGroup` | `string Name` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 892 |
| `Name` | `RuntimeGraphState` | `string Name` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 361 |
| `NormalizedTime` | `AnimSyncGroup` | `float NormalizedTime` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 901 |
| `OnEvaluate` | `AnimGraphNode` | `abstract void OnEvaluate(EvaluationContext ctx)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 109 |
| `OnEvaluate` | `BlendNode` | `override void OnEvaluate(EvaluationContext ctx)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 265 |
| `OnEvaluate` | `LayerNode` | `override void OnEvaluate(EvaluationContext ctx)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 656 |
| `OnEvaluate` | `PoseNode` | `override void OnEvaluate(EvaluationContext ctx)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 221 |
| `OnEvaluate` | `SlotNode` | `override void OnEvaluate(EvaluationContext ctx)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 543 |
| `OnEvaluate` | `StateNode` | `override void OnEvaluate(EvaluationContext ctx)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 466 |
| `OnInitialize` | `AnimGraphNode` | `virtual void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 103 |
| `OnInitialize` | `PoseNode` | `override void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 182 |
| `OnInitialize` | `StateNode` | `override void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 402 |
| `OnReset` | `AnimGraphNode` | `virtual void OnReset()` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 112 |
| `OnUpdate` | `AnimGraphNode` | `virtual void OnUpdate(float deltaTime, EvaluationContext ctx)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 106 |
| `OnUpdate` | `PoseNode` | `override void OnUpdate(float deltaTime, EvaluationContext ctx)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 188 |
| `OnUpdate` | `StateNode` | `override void OnUpdate(float deltaTime, EvaluationContext ctx)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 426 |
| `OverrideMask` | `SlotNode` | `bool[]? OverrideMask` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 539 |
| `OverridePose` | `SlotNode` | `AnimPoseOutput? OverridePose` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 533 |
| `OverrideWeight` | `SlotNode` | `float OverrideWeight` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 536 |
| `Parent` | `AnimGraphNode` | `AnimGraphNode? Parent` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 88 |
| `PerBone` | `BoneMask` | `bool[] PerBone` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 594 |
| `PlayRate` | `AnimSyncGroup` | `float PlayRate` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 904 |
| `PlayRate` | `PoseNode` | `float PlayRate` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 152 |
| `PoseNode` | `PoseNode` | `PoseNode()` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 175 |
| `PoseNode` | `PoseNode` | `PoseNode(AnimationClip clip) : this()` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 177 |
| `Rebuild` | `RuntimeGraphEvaluator` | `void Rebuild()` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 1081 |
| `Reset` | `RootMotionAccumulator` | `void Reset()` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 774 |
| `ResetAll` | `RuntimeAnimGraph` | `void ResetAll()` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 1051 |
| `Result` | `RootMotionAccumulator` | `RootMotionDelta Result` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 767 |
| `Root` | `RuntimeAnimGraph` | `AnimGraphNode? Root` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 1018 |
| `RootBoneIndex` | `PoseNode` | `int RootBoneIndex` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 164 |
| `RootMotion` | `EvaluationContext` | `RootMotionAccumulator RootMotion` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 57 |
| `RootMotionWeight` | `PoseNode` | `float RootMotionWeight` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 170 |
| `Rotation` | `RootMotionDelta` | `Quaternion Rotation` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 710 |
| `RuntimeGraphEvaluator` | `RuntimeGraphEvaluator` | `RuntimeGraphEvaluator(Skeleton skeleton, RuntimeAnimGraph graph)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 1072 |
| `SetLeader` | `AnimSyncGroup` | `void SetLeader(PoseNode node)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 919 |
| `SetNormalizedTime` | `AnimSyncGroup` | `void SetNormalizedTime(float t)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 969 |
| `Skeleton` | `EvaluationContext` | `Skeleton Skeleton` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 39 |
| `SlotName` | `SlotNode` | `string SlotName` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 530 |
| `SlotNode` | `SlotNode` | `SlotNode()` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 541 |
| `Source` | `AnimLayer` | `AnimGraphNode? Source` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 639 |
| `Speed` | `RuntimeGraphState` | `float Speed` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 363 |
| `StateNode` | `StateNode` | `StateNode()` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 394 |
| `States` | `StateNode` | `Dictionary<string, RuntimeGraphState> States` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 382 |
| `SyncGroupName` | `PoseNode` | `string? SyncGroupName` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 161 |
| `SyncGroups` | `EvaluationContext` | `AnimSyncGroupManager SyncGroups` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 54 |
| `TargetBones` | `CurveBoneWeightDriver` | `BoneMask? TargetBones` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 842 |
| `Tick` | `AnimSyncGroup` | `void Tick(float deltaTime)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 937 |
| `TickAll` | `AnimSyncGroupManager` | `void TickAll(float deltaTime)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 1002 |
| `To` | `RuntimeGraphTransition` | `string To` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 370 |
| `Transitions` | `StateNode` | `List<RuntimeGraphTransition> Transitions` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 385 |
| `Translation` | `RootMotionDelta` | `Vector3 Translation` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 709 |
| `Triggered` | `RuntimeGraphTransition` | `bool Triggered` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 373 |
| `Weight` | `AnimGraphNode` | `float Weight` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 91 |
| `Weight` | `AnimLayer` | `float Weight` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 641 |
| `s` | `RootMotionDelta` | `static RootMotionDelta operator *(RootMotionDelta d, float s)` | `YamaEngine/Animation/AnimGraphRuntime.cs` | 718 |
