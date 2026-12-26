# 签名倒排索引 · `YamaEngine.Animation`

> 2190 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 2190 |
| 不同成员名 | 1225 |
| 涉及类型 | 236 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Accumulate` | `BonePose` | `BonePose Accumulate(BonePose other)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 168 |
| `ActionName` | `AnimNodeScriptEventAction` | `string ActionName` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 331 |
| `Active` | `InertializationData` | `bool Active` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 901 |
| `Active` | `InstanceData` | `bool Active = true` | `YamaEngine/Animation/AnimationNodeScript.cs` | 79 |
| `ActiveCameraEntityId` | `CameraCut` | `int ActiveCameraEntityId = -1` | `YamaEngine/Animation/SequencerSystem.cs` | 527 |
| `ActiveCount` | `AnimationRuntime` | `int ActiveCount` | `YamaEngine/Animation/AnimationRuntime.cs` | 173 |
| `ActiveCount` | `TweenEngine` | `static int ActiveCount` | `YamaEngine/Animation/TweenEngine.cs` | 20 |
| `ActiveTransition` | `AnimStateMachineNode` | `AnimTransition? ActiveTransition` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 449 |
| `AddAnyStateTransition` | `AnimStateMachineNode` | `AnimTransition AddAnyStateTransition(string toState, AnimTransitionRuleDelegate? rule = null, float crossfade = 0.25f)` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 490 |
| `AddAnyStateTransition` | `AnimationStateMachine` | `AnimationTransition AddAnyStateTransition(string toState,` | `YamaEngine/Animation/AnimationStateMachine.cs` | 416 |
| `AddBlendTreeState1D` | `AnimationBlueprintAsset` | `AnimBlueprintStateData AddBlendTreeState1D(string name, string parameterX)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 191 |
| `AddBone` | `Skeleton` | `int AddBone(Bone bone)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 361 |
| `AddBone` | `Skeleton` | `int AddBone(string name, int parentIndex, Vector3 localPosition)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 375 |
| `AddBool` | `AnimationBlueprintAsset` | `AnimBlueprintParameterData AddBool(string name, bool defaultValue = false)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 163 |
| `AddBool` | `AnimationStateMachine` | `AnimatorParameter AddBool(string name, bool value = false)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 370 |
| `AddBool` | `AnimatorController` | `AnimatorParameter AddBool(string name, bool value = false)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 738 |
| `AddBoolParameter` | `AnimStateMachineReal` | `void AddBoolParameter(string name, bool value = false)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 645 |
| `AddBranchPoint` | `AnimMontage` | `BranchPoint AddBranchPoint(float timeSeconds, string notifyName)` | `YamaEngine/Animation/AnimMontageSystem.cs` | 206 |
| `AddChannel` | `AnimBlendByEnumNode` | `void AddChannel(int enumValue, AnimNodeBase pose)` | `YamaEngine/Animation/AnimBlendNode.cs` | 261 |
| `AddChannel` | `AnimBlendByIntNode` | `void AddChannel(int key, AnimNodeBase pose)` | `YamaEngine/Animation/AnimBlendNode.cs` | 378 |
| `AddChild` | `AnimBlueprintBlendTreeData` | `AnimBlueprintBlendChildData AddChild(string clipPath, float threshold)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 71 |
| `AddChild` | `AnimBlueprintBlendTreeData` | `AnimBlueprintBlendChildData AddChild(string clipPath, float x, float y)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 78 |
| `AddChild` | `BlendTree` | `BlendTreeChild AddChild(IMotion motion, float threshold)` | `YamaEngine/Animation/BlendTree.cs` | 119 |
| `AddChild` | `BlendTree` | `BlendTreeChild AddChild(IMotion motion, Vector2 position2D)` | `YamaEngine/Animation/BlendTree.cs` | 127 |
| `AddClip` | `MotionDatabase` | `void AddClip(MotionClip clip)` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 582 |
| `AddClipState` | `AnimationBlueprintAsset` | `AnimBlueprintStateData AddClipState(string name, string clipPath, float speed = 1f, bool loop = true)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 177 |
| `AddClipState` | `AnimationBlueprintAsset` | `AnimBlueprintStateData AddClipState(string name, Guid clipId, float speed = 1f, bool loop = true)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 184 |
| `AddCondition` | `AnimationTransition` | `AnimationTransition AddCondition(string parameter, AnimatorConditionMode mode, float threshold = 0f)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 239 |
| `AddConstraint` | `AnimationRig` | `void AddConstraint(RigConstraint constraint)` | `YamaEngine/Animation/AnimationRigging.cs` | 281 |
| `AddControlPoint` | `SplineIKSolver` | `void AddControlPoint(Vector3 position)` | `YamaEngine/Animation/IKSolverSystem.cs` | 943 |
| `AddEntry` | `BlendEntry` | `void AddEntry(BlendNode node, float position)` | `YamaEngine/Animation/BlendTreeReal.cs` | 218 |
| `AddEntry` | `BlendEntry2D` | `void AddEntry(BlendNode node, Vector2 position)` | `YamaEngine/Animation/BlendTreeReal.cs` | 350 |
| `AddEntry` | `BlendEntry2D` | `void AddEntry(BlendNode node, float x, float y)` | `YamaEngine/Animation/BlendTreeReal.cs` | 358 |
| `AddEvent` | `AnimationClip` | `void AddEvent(AnimationEvent evt)` | `YamaEngine/Animation/AnimationClip.cs` | 289 |
| `AddEvent` | `AnimationClip` | `void AddEvent(string name, float timeSeconds)` | `YamaEngine/Animation/AnimationClip.cs` | 295 |
| `AddFloat` | `AnimationBlueprintAsset` | `AnimBlueprintParameterData AddFloat(string name, float defaultValue = 0f)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 156 |
| `AddFloat` | `AnimationStateMachine` | `AnimatorParameter AddFloat(string name, float value = 0f)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 377 |
| `AddFloat` | `AnimatorController` | `AnimatorParameter AddFloat(string name, float value = 0f)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 741 |
| `AddFloatParameter` | `AnimStateMachineReal` | `void AddFloatParameter(string name, float value = 0f)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 648 |
| `AddInput` | `BlendPosesNode` | `void AddInput(int poseIndex, float weight)` | `YamaEngine/Animation/PoseAssetSystem.cs` | 149 |
| `AddInputLink` | `AnimNodeBase` | `void AddInputLink(AnimNodeBase child)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 222 |
| `AddInstance` | `InstanceData` | `InstanceData AddInstance(Vector3 position, Quaternion rotation, Vector3 scale)` | `YamaEngine/Animation/AnimationNodeScript.cs` | 89 |
| `AddInstance` | `MontageSyncGroup` | `void AddInstance(MontageInstance instance)` | `YamaEngine/Animation/AnimMontageSystem.cs` | 253 |
| `AddInt` | `AnimationStateMachine` | `AnimatorParameter AddInt(string name, int value = 0)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 384 |
| `AddInt` | `AnimatorController` | `AnimatorParameter AddInt(string name, int value = 0)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 744 |
| `AddIntParameter` | `AnimStateMachineReal` | `void AddIntParameter(string name, int value = 0)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 651 |
| `AddJoint` | `IKJointChain` | `void AddJoint(IKJoint joint)` | `YamaEngine/Animation/IKSolverSystem.cs` | 128 |
| `AddKey` | `FloatCurve` | `void AddKey(FloatKey key)` | `YamaEngine/Animation/SequencerSystem.cs` | 189 |
| `AddKey` | `QuaternionCurve` | `void AddKey(QuatKey key)` | `YamaEngine/Animation/SequencerSystem.cs` | 280 |
| `AddKey` | `Vector3Curve` | `void AddKey(float time, Vector3 value, SequencerInterpolation mode = SequencerInterpolation.Bezier)` | `YamaEngine/Animation/SequencerSystem.cs` | 261 |
| `AddLayer` | `AnimLayeredBoneBlendNode` | `void AddLayer(AnimNodeBase pose, float weight, string[]? boneFilter = null, float blendDepth = 1f)` | `YamaEngine/Animation/AnimBlendNode.cs` | 498 |
| `AddLayer` | `AnimatorController` | `AnimationLayer AddLayer(AnimationStateMachine stateMachine)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 718 |
| `AddLayer` | `AnimatorController` | `AnimationLayer AddLayer(string name, AnimationStateMachine stateMachine)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 725 |
| `AddLayer` | `LayeredBlendNode` | `void AddLayer(BlendNode node, float weight, BoneMask? mask = null, bool additive = false)` | `YamaEngine/Animation/BlendTreeReal.cs` | 855 |
| `AddLevel` | `LODLevel` | `void AddLevel(LODLevel l)` | `YamaEngine/Animation/AnimationNodeScript.cs` | 134 |
| `AddMapping` | `BoneMapping` | `void AddMapping(string src, string tgt, bool mirror = false, float rotAdjust = 0)` | `YamaEngine/Animation/AnimationNodeScript.cs` | 175 |
| `AddNode` | `AnimGraph` | `void AddNode(AnimNodeBase node)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 246 |
| `AddNode` | `AnimGraphInstance` | `void AddNode(AnimGraphNodeReal node)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1122 |
| `AddNode` | `AnimNode` | `AnimNode AddNode(string name, string type)` | `YamaEngine/Animation/AnimationNodeScript.cs` | 19 |
| `AddNode` | `SyncGroupNode` | `void AddNode(BlendNode node)` | `YamaEngine/Animation/BlendTreeReal.cs` | 1140 |
| `AddParameter` | `AnimStateMachineReal` | `void AddParameter(AnimParameter param)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 639 |
| `AddParameter` | `AnimationStateMachine` | `void AddParameter(AnimatorParameter parameter)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 364 |
| `AddParameter` | `AnimatorController` | `AnimatorParameter AddParameter(AnimatorParameter parameter)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 732 |
| `AddPose` | `AnimPoseBlendNode` | `void AddPose(AnimNodeBase pose, float weight = 1f)` | `YamaEngine/Animation/AnimPoseNode.cs` | 167 |
| `AddPose` | `PoseAsset` | `PoseEntry AddPose(string name)` | `YamaEngine/Animation/PoseAssetSystem.cs` | 72 |
| `AddRotationKey` | `AnimationClip` | `void AddRotationKey(string boneName, float timeSeconds, Quaternion value)` | `YamaEngine/Animation/AnimationClip.cs` | 204 |
| `AddScaleKey` | `AnimationClip` | `void AddScaleKey(string boneName, float timeSeconds, Vector3 value)` | `YamaEngine/Animation/AnimationClip.cs` | 212 |
| `AddSection` | `AnimMontage` | `MontageSection AddSection(string name, float length, string nextSection = "")` | `YamaEngine/Animation/AnimMontageSystem.cs` | 170 |
| `AddSegment` | `AnimMontage` | `MontageSegment AddSegment(AnimationClip clip, float startTime, float endTime, string slotName = "DefaultSlot")` | `YamaEngine/Animation/AnimMontageSystem.cs` | 192 |
| `AddSlot` | `AnimMontage` | `MontageSlot AddSlot(string name)` | `YamaEngine/Animation/AnimMontageSystem.cs` | 184 |
| `AddSolver` | `AnimationRig` | `void AddSolver(IKSolver solver)` | `YamaEngine/Animation/AnimationRigging.cs` | 280 |
| `AddState` | `AnimStateMachine` | `AnimState AddState(string name, AnimationClipCore? clip = null)` | `YamaEngine/Animation/AnimationCore.cs` | 161 |
| `AddState` | `AnimStateMachineNode` | `AnimState AddState(string name, AnimNodeBase? animation = null)` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 467 |
| `AddState` | `AnimStateMachineReal` | `int AddState(AnimStateReal state)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 591 |
| `AddState` | `AnimStateMachineReal` | `int AddState(string name, BlendNode node)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 599 |
| `AddState` | `AnimationStateMachine` | `AnimationState AddState(string name, IMotion? motion = null)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 351 |
| `AddState` | `AnimationStateMachine` | `AnimationState AddState(string name, AnimationClip clip)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 362 |
| `AddState` | `Animator` | `void AddState(string name, AnimationClip clip)` | `YamaEngine/Animation/AnimationSystem.cs` | 64 |
| `AddTransition` | `AnimStateMachine` | `void AddTransition(string from, string to, Func<AnimStateMachine, bool> condition, float duration = 0.2f)` | `YamaEngine/Animation/AnimationCore.cs` | 167 |
| `AddTransition` | `AnimStateMachineNode` | `AnimTransition AddTransition(string fromState, string toState, AnimTransitionRuleDelegate? rule = null, float crossfade = 0.25f)` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 479 |
| `AddTransition` | `AnimStateReal` | `void AddTransition(AnimTransitionReal transition)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 516 |
| `AddTransition` | `AnimStateReal` | `AnimTransitionReal AddTransition(int targetIndex, float duration = 0.2f)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 523 |
| `AddTransition` | `AnimationBlueprintAsset` | `AnimBlueprintTransitionData AddTransition(string from, string to,` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 202 |
| `AddTransition` | `AnimationState` | `AnimationTransition AddTransition(string toState)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 278 |
| `AddTransition` | `AnimationState` | `AnimationTransition AddTransition(string toState, bool hasExitTime, float exitTime = 1f,` | `YamaEngine/Animation/AnimationStateMachine.cs` | 281 |
| `AddTransition` | `AnimationStateMachine` | `AnimationTransition AddTransition(string fromState, string toState,` | `YamaEngine/Animation/AnimationStateMachine.cs` | 398 |
| `AddTranslationKey` | `AnimationClip` | `void AddTranslationKey(string boneName, float timeSeconds, Vector3 value)` | `YamaEngine/Animation/AnimationClip.cs` | 196 |
| `AddTrigger` | `AnimationBlueprintAsset` | `AnimBlueprintParameterData AddTrigger(string name)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 170 |
| `AddTrigger` | `AnimationStateMachine` | `AnimatorParameter AddTrigger(string name)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 391 |
| `AddTrigger` | `AnimatorController` | `AnimatorParameter AddTrigger(string name)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 747 |
| `AddTriggerParameter` | `AnimStateMachineReal` | `void AddTriggerParameter(string name)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 654 |
| `AddVariable` | `AnimNodeScript` | `AnimNodeScriptVariable AddVariable(string name, AnimNodeScriptVariableType type, object? defaultValue = null)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 293 |
| `AdditiveBasePose` | `AdditiveBlendNode` | `SkeletonPose? AdditiveBasePose` | `YamaEngine/Animation/BlendTreeReal.cs` | 999 |
| `AdditiveBlend` | `BonePose` | `static BonePose AdditiveBlend(` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 194 |
| `AdditiveBlend` | `SkeletonPose` | `void AdditiveBlend(SkeletonPose additive, SkeletonPose additiveBase, float weight)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 737 |
| `AdditiveBlendGraphNode` | `AdditiveBlendGraphNode` | `AdditiveBlendGraphNode()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 481 |
| `AdditiveBlendNode` | `AdditiveBlendNode` | `AdditiveBlendNode()` | `YamaEngine/Animation/BlendTreeReal.cs` | 1004 |
| `AdditiveBlendNode` | `AdditiveBlendNode` | `AdditiveBlendNode(BlendNode baseNode, BlendNode additiveNode, SkeletonPose? additiveBase = null)` | `YamaEngine/Animation/BlendTreeReal.cs` | 1009 |
| `AdditiveMode` | `AdditiveBlendNode` | `AdditiveType AdditiveMode` | `YamaEngine/Animation/BlendTreeReal.cs` | 1001 |
| `AdditiveNode` | `AdditiveBlendNode` | `BlendNode? AdditiveNode` | `YamaEngine/Animation/BlendTreeReal.cs` | 998 |
| `AdditivePose` | `AnimApplyAdditiveNode` | `AnimNodeBase? AdditivePose` | `YamaEngine/Animation/AnimPoseNode.cs` | 377 |
| `AdditiveWeight` | `AnimApplyAdditiveNode` | `float AdditiveWeight` | `YamaEngine/Animation/AnimPoseNode.cs` | 380 |
| `AdjustSpeed` | `BodyIKConfig` | `float AdjustSpeed` | `YamaEngine/Animation/IKSolverSystem.cs` | 1067 |
| `Advance` | `AnimStateReal` | `void Advance(float deltaTime)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 483 |
| `Advance` | `BaseTween` | `virtual void Advance(float dt)` | `YamaEngine/Animation/TweenEngine.cs` | 255 |
| `AimAxis` | `AimConstraint` | `Vector3 AimAxis` | `YamaEngine/Animation/AnimationRigging.cs` | 113 |
| `AimConstraint` | `AimConstraint` | `AimConstraint()` | `YamaEngine/Animation/AnimationRigging.cs` | 118 |
| `AlignDirections` | `IKSolverUtilities` | `static Quaternion AlignDirections(Vector3 from, Vector3 to)` | `YamaEngine/Animation/IKSolverReal.cs` | 1153 |
| `AllNodes` | `AnimGraph` | `List<AnimNodeBase> AllNodes` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 243 |
| `AllowStretching` | `FABRIKSolver` | `bool AllowStretching` | `YamaEngine/Animation/IKSolverSystem.cs` | 423 |
| `Alpha` | `AnimIKNode` | `float Alpha` | `YamaEngine/Animation/AnimPoseNode.cs` | 685 |
| `Alpha` | `InertializationData` | `float Alpha` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 906 |
| `AlphaChain` | `AnimIKNode` | `float AlphaChain` | `YamaEngine/Animation/AnimPoseNode.cs` | 688 |
| `AngleDiff` | `MathUtil` | `static float AngleDiff(float a, float b)` | `YamaEngine/Animation/IKSolverSystem.cs` | 1444 |
| `AngularVelocityY` | `VelocityFeatures` | `float AngularVelocityY` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 97 |
| `AnimApplyAdditiveNode` | `AnimApplyAdditiveNode` | `AnimApplyAdditiveNode()` | `YamaEngine/Animation/AnimPoseNode.cs` | 387 |
| `AnimBlendByBoolNode` | `AnimBlendByBoolNode` | `AnimBlendByBoolNode()` | `YamaEngine/Animation/AnimBlendNode.cs` | 135 |
| `AnimBlendByEnumNode` | `AnimBlendByEnumNode` | `AnimBlendByEnumNode()` | `YamaEngine/Animation/AnimBlendNode.cs` | 255 |
| `AnimBlendByIntNode` | `AnimBlendByIntNode` | `AnimBlendByIntNode()` | `YamaEngine/Animation/AnimBlendNode.cs` | 372 |
| `AnimBlendSpaceNode` | `AnimBlendSpaceNode` | `AnimBlendSpaceNode()` | `YamaEngine/Animation/AnimBlendNode.cs` | 55 |
| `AnimBlueprintBlendChildData` | `AnimBlueprintBlendChildData` | `AnimBlueprintBlendChildData()` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 55 |
| `AnimBlueprintBlendChildData` | `AnimBlueprintBlendChildData` | `AnimBlueprintBlendChildData(string clipPath, float threshold)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 56 |
| `AnimBlueprintConditionData` | `AnimBlueprintConditionData` | `AnimBlueprintConditionData()` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 113 |
| `AnimBlueprintConditionData` | `AnimBlueprintConditionData` | `AnimBlueprintConditionData(string parameter, AnimatorConditionMode mode, float threshold = 0f)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 114 |
| `AnimBlueprintParameterData` | `AnimBlueprintParameterData` | `AnimBlueprintParameterData()` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 36 |
| `AnimBlueprintParameterData` | `AnimBlueprintParameterData` | `AnimBlueprintParameterData(string name, AnimatorParameterType type)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 37 |
| `AnimBlueprintStateData` | `AnimBlueprintStateData` | `AnimBlueprintStateData()` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 99 |
| `AnimBlueprintStateData` | `AnimBlueprintStateData` | `AnimBlueprintStateData(string name)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 100 |
| `AnimBlueprintTransitionData` | `AnimBlueprintTransitionData` | `AnimBlueprintTransitionData()` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 132 |
| `AnimBlueprintTransitionData` | `AnimBlueprintTransitionData` | `AnimBlueprintTransitionData(string from, string to)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 133 |
| `AnimCopyBoneNode` | `AnimCopyBoneNode` | `AnimCopyBoneNode()` | `YamaEngine/Animation/AnimPoseNode.cs` | 611 |
| `AnimGraph` | `AnimNodeScript` | `AnimGraph AnimGraph` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 281 |
| `AnimGraphEvaluator` | `AnimGraphEvaluator` | `AnimGraphEvaluator(Skeleton skeleton, AnimGraph graph)` | `YamaEngine/Animation/AnimGraphEvaluator.cs` | 49 |
| `AnimGraphNodeReal` | `AnimGraphNodeReal` | `AnimGraphNodeReal()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 190 |
| `AnimGraphPin` | `AnimGraphPin` | `AnimGraphPin()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 155 |
| `AnimGraphPin` | `AnimGraphPin` | `AnimGraphPin(string name, int nodeId)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 157 |
| `AnimIKNode` | `AnimIKNode` | `AnimIKNode()` | `YamaEngine/Animation/AnimPoseNode.cs` | 710 |
| `AnimInstance` | `AnimInstance` | `AnimInstance(AnimNodeScript nodescript, Skeleton skeleton)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 395 |
| `AnimInstance` | `SkeletalMeshComponent` | `AnimInstance? AnimInstance` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 606 |
| `AnimLayeredBoneBlendNode` | `AnimLayeredBoneBlendNode` | `AnimLayeredBoneBlendNode()` | `YamaEngine/Animation/AnimBlendNode.cs` | 477 |
| `AnimModifyBoneNode` | `AnimModifyBoneNode` | `AnimModifyBoneNode()` | `YamaEngine/Animation/AnimPoseNode.cs` | 509 |
| `AnimNodeScriptVariable` | `AnimNodeScriptVariable` | `AnimNodeScriptVariable()` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 54 |
| `AnimNodeScriptVariable` | `AnimNodeScriptVariable` | `AnimNodeScriptVariable(string name, AnimNodeScriptVariableType type)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 56 |
| `AnimParameter` | `AnimParameter` | `AnimParameter()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 41 |
| `AnimParameter` | `AnimParameter` | `AnimParameter(string name, AnimParameterType type)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 43 |
| `AnimPoseBlendNode` | `AnimPoseBlendNode` | `AnimPoseBlendNode()` | `YamaEngine/Animation/AnimPoseNode.cs` | 161 |
| `AnimRootMotionNode` | `AnimRootMotionNode` | `AnimRootMotionNode()` | `YamaEngine/Animation/AnimPoseNode.cs` | 986 |
| `AnimSequencePlayerNode` | `AnimSequencePlayerNode` | `AnimSequencePlayerNode()` | `YamaEngine/Animation/AnimPoseNode.cs` | 57 |
| `AnimSequencePlayerNode` | `AnimSequencePlayerNode` | `AnimSequencePlayerNode(AnimationClip clip) : this()` | `YamaEngine/Animation/AnimPoseNode.cs` | 62 |
| `AnimSlotNode` | `AnimSlotNode` | `AnimSlotNode()` | `YamaEngine/Animation/AnimPoseNode.cs` | 307 |
| `AnimState` | `AnimState` | `AnimState()` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 114 |
| `AnimState` | `AnimState` | `AnimState(string name, AnimNodeBase? animation = null)` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 116 |
| `AnimStateMachineNode` | `AnimStateMachineNode` | `AnimStateMachineNode()` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 457 |
| `AnimStateMachineReal` | `AnimStateMachineReal` | `AnimStateMachineReal()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 584 |
| `AnimStateReal` | `AnimStateReal` | `AnimStateReal()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 441 |
| `AnimStateReal` | `AnimStateReal` | `AnimStateReal(string name, BlendNode node)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 443 |
| `AnimTransition` | `AnimTransition` | `AnimTransition()` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 181 |
| `AnimTransition` | `AnimTransition` | `AnimTransition(string fromState, string toState, AnimTransitionRuleDelegate? rule = null)` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 183 |
| `AnimTransitionReal` | `AnimTransitionReal` | `AnimTransitionReal()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 278 |
| `AnimTransitionReal` | `AnimTransitionReal` | `AnimTransitionReal(int source, int target, float duration = 0.2f)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 280 |
| `Animation` | `AnimSequencePlayerNode` | `AnimationClip? Animation` | `YamaEngine/Animation/AnimPoseNode.cs` | 35 |
| `Animation` | `AnimState` | `AnimNodeBase? Animation` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 55 |
| `AnimationAsset` | `MotionClip` | `AnimationClip AnimationAsset` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 272 |
| `AnimationBlueprintId` | `AnimatorComponent` | `Guid AnimationBlueprintId` | `YamaEngine/Animation/AnimationSystem.cs` | 524 |
| `AnimationClip` | `AnimationClip` | `AnimationClip()` | `YamaEngine/Animation/AnimationClip.cs` | 182 |
| `AnimationClip` | `AnimationClip` | `AnimationClip(string name, float lengthSeconds, bool looping = false)` | `YamaEngine/Animation/AnimationClip.cs` | 185 |
| `AnimationClip` | `SkinnedMeshAnimatorComponent` | `AnimationClip? AnimationClip` | `YamaEngine/Animation/SkinnedMeshAnimatorComponent.cs` | 26 |
| `AnimationClipId` | `AnimatorComponent` | `Guid AnimationClipId` | `YamaEngine/Animation/AnimationSystem.cs` | 530 |
| `AnimationEvent` | `AnimationEvent` | `AnimationEvent()` | `YamaEngine/Animation/AnimationClip.cs` | 64 |
| `AnimationEvent` | `AnimationEvent` | `AnimationEvent(string name, float timeSeconds)` | `YamaEngine/Animation/AnimationClip.cs` | 66 |
| `AnimationEvent` | `AnimationEvent` | `AnimationEvent(string name, float timeSeconds, float floatParameter)` | `YamaEngine/Animation/AnimationClip.cs` | 72 |
| `AnimationEvent` | `AnimationEvent` | `AnimationEvent(string name, float timeSeconds, int intParameter)` | `YamaEngine/Animation/AnimationClip.cs` | 78 |
| `AnimationInstance` | `AnimationInstance` | `AnimationInstance(SceneObject owner, Skeleton skeleton)` | `YamaEngine/Animation/AnimationRuntime.cs` | 33 |
| `AnimationInstancing` | `InstanceData` | `AnimationInstancing(AnimationClipCore? clip)` | `YamaEngine/Animation/AnimationNodeScript.cs` | 87 |
| `AnimationLODSystem` | `LODLevel` | `AnimationLODSystem()` | `YamaEngine/Animation/AnimationNodeScript.cs` | 126 |
| `AnimationLayer` | `AnimationLayer` | `AnimationLayer(AnimationStateMachine stateMachine)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 665 |
| `AnimationLayer` | `AnimationLayer` | `AnimationLayer(string name, AnimationStateMachine stateMachine) : this(stateMachine)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 670 |
| `AnimationState` | `AnimationState` | `AnimationState()` | `YamaEngine/Animation/AnimationStateMachine.cs` | 263 |
| `AnimationState` | `AnimationState` | `AnimationState(string name, IMotion? motion = null) : this()` | `YamaEngine/Animation/AnimationStateMachine.cs` | 265 |
| `AnimationTransition` | `AnimationTransition` | `AnimationTransition()` | `YamaEngine/Animation/AnimationStateMachine.cs` | 231 |
| `AnimationTransition` | `AnimationTransition` | `AnimationTransition(string fromState, string toState) : this()` | `YamaEngine/Animation/AnimationStateMachine.cs` | 233 |
| `Animator` | `AnimationInstance` | `Animator Animator` | `YamaEngine/Animation/AnimationRuntime.cs` | 28 |
| `Animator` | `Animator` | `Animator(Skeleton skeleton)` | `YamaEngine/Animation/AnimationSystem.cs` | 54 |
| `Animator` | `AnimatorComponent` | `Animator Animator` | `YamaEngine/Animation/AnimationSystem.cs` | 511 |
| `AnimatorComponent` | `AnimatorComponent` | `AnimatorComponent(Animator? animator = null)` | `YamaEngine/Animation/AnimationSystem.cs` | 547 |
| `AnimatorCondition` | `AnimatorCondition` | `AnimatorCondition()` | `YamaEngine/Animation/AnimationStateMachine.cs` | 86 |
| `AnimatorCondition` | `AnimatorCondition` | `AnimatorCondition(string parameter, AnimatorConditionMode mode, float threshold = 0f)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 88 |
| `AnimatorController` | `AnimatorController` | `AnimatorController(Skeleton skeleton)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 708 |
| `AnimatorParameter` | `AnimatorParameter` | `AnimatorParameter(string name, AnimatorParameterType type)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 31 |
| `AnkleIndex` | `FootIKConfig` | `int AnkleIndex` | `YamaEngine/Animation/IKSolverSystem.cs` | 976 |
| `AntiAliasing` | `MovieRenderSettings` | `MovieAntiAliasingMode AntiAliasing = MovieAntiAliasingMode.TAA` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 219 |
| `AnyStateTransitions` | `AnimStateMachineNode` | `List<AnimTransition> AnyStateTransitions` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 414 |
| `AnyStateTransitions` | `AnimationStateMachine` | `List<AnimationTransition> AnyStateTransitions` | `YamaEngine/Animation/AnimationStateMachine.cs` | 326 |
| `AovName` | `CapturedFrame` | `string? AovName` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 369 |
| `AovName` | `RenderPassRequest` | `string? AovName` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1140 |
| `Apply` | `AimConstraint` | `override void Apply(Skeleton skeleton, SkeletonPose pose)` | `YamaEngine/Animation/AnimationRigging.cs` | 120 |
| `Apply` | `AnimationRig` | `void Apply(Skeleton skeleton, SkeletonPose pose)` | `YamaEngine/Animation/AnimationRigging.cs` | 283 |
| `Apply` | `Easing` | `static float Apply(string name, float t)` | `YamaEngine/Animation/TweenEngine.cs` | 199 |
| `Apply` | `InertialBlend` | `void Apply(Skeleton skeleton, AnimPoseOutput targetPose, float deltaTime)` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 315 |
| `Apply` | `LookAtConstraint` | `override void Apply(Skeleton skeleton, SkeletonPose pose)` | `YamaEngine/Animation/AnimationRigging.cs` | 67 |
| `Apply` | `RigConstraint` | `abstract void Apply(Skeleton skeleton, SkeletonPose pose)` | `YamaEngine/Animation/AnimationRigging.cs` | 42 |
| `Apply` | `RotationLimitConstraint` | `override void Apply(Skeleton skeleton, SkeletonPose pose)` | `YamaEngine/Animation/AnimationRigging.cs` | 191 |
| `ApplyAdditive` | `RigPose` | `void ApplyAdditive(RigPose additive)` | `YamaEngine/Animation/AnimationCore.cs` | 36 |
| `ApplyLOD` | `LODLevel` | `void ApplyLOD(AnimationClipCore clip, int lod)` | `YamaEngine/Animation/AnimationNodeScript.cs` | 152 |
| `ApplyRootMotion` | `Animator` | `bool ApplyRootMotion` | `YamaEngine/Animation/AnimationSystem.cs` | 45 |
| `ApplyRootMotion` | `AnimatorController` | `bool ApplyRootMotion` | `YamaEngine/Animation/AnimationStateMachine.cs` | 692 |
| `ApplyRootMotion` | `BlendSpace` | `bool ApplyRootMotion` | `YamaEngine/EngineSubsystemScaffold.cs` | 223 |
| `ApplyRootMotionToTransform` | `AnimatorComponent` | `bool ApplyRootMotionToTransform` | `YamaEngine/Animation/AnimationSystem.cs` | 513 |
| `ApplyTo` | `AnimationBlueprintRuntime` | `static void ApplyTo(Animator animator, AnimatorController controller)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 293 |
| `ApplyToPose` | `PoseAsset` | `void ApplyToPose(int poseIndex, SkeletonPose pose)` | `YamaEngine/Animation/PoseAssetSystem.cs` | 122 |
| `ArcLengthSamples` | `SplineIKSolver` | `int ArcLengthSamples` | `YamaEngine/Animation/IKSolverSystem.cs` | 754 |
| `Asset` | `BlendPosesNode` | `PoseAsset? Asset` | `YamaEngine/Animation/PoseAssetSystem.cs` | 143 |
| `Audio` | `AudioTrack` | `AudioSystem? Audio` | `YamaEngine/Animation/SequencerSystem.cs` | 583 |
| `Audio` | `SequencerSystem` | `AudioSystem? Audio` | `YamaEngine/Animation/SequencerSystem.cs` | 1408 |
| `AutoLoop` | `ClipNode` | `bool AutoLoop` | `YamaEngine/Animation/BlendTreeReal.cs` | 133 |
| `AutoPlay` | `SkinnedMeshAnimatorComponent` | `bool AutoPlay` | `YamaEngine/Animation/SkinnedMeshAnimatorComponent.cs` | 32 |
| `AvatarMask` | `AvatarMask` | `AvatarMask()` | `YamaEngine/Animation/AnimationStateMachine.cs` | 137 |
| `AvatarMask` | `AvatarMask` | `AvatarMask(bool defaultPass)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 139 |
| `Axis` | `LookAtConstraint` | `Vector3 Axis` | `YamaEngine/Animation/AnimationRigging.cs` | 54 |
| `BakeLighting` | `MovieBakeSettings` | `bool BakeLighting = false` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 179 |
| `BakeReflectionCaptures` | `MovieBakeSettings` | `bool BakeReflectionCaptures = false` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 181 |
| `BakeSkinLUT` | `MovieBakeSettings` | `bool BakeSkinLUT = false` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 183 |
| `BakeSkylight` | `MovieBakeSettings` | `bool BakeSkylight = false` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 185 |
| `BaseLayer` | `LayeredBlendNode` | `BlendNode? BaseLayer` | `YamaEngine/Animation/BlendTreeReal.cs` | 847 |
| `BaseNode` | `AdditiveBlendNode` | `BlendNode? BaseNode` | `YamaEngine/Animation/BlendTreeReal.cs` | 997 |
| `BasePose` | `AnimApplyAdditiveNode` | `AnimNodeBase? BasePose` | `YamaEngine/Animation/AnimPoseNode.cs` | 374 |
| `BasePose` | `AnimLayeredBoneBlendNode` | `AnimNodeBase? BasePose` | `YamaEngine/Animation/AnimBlendNode.cs` | 469 |
| `BasePose` | `AnimSlotNode` | `AnimNodeBase? BasePose` | `YamaEngine/Animation/AnimPoseNode.cs` | 299 |
| `BeginJob` | `ExrEncoder` | `override void BeginJob(MovieRenderJob job)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 543 |
| `BeginJob` | `FfmpegVideoEncoder` | `override void BeginJob(MovieRenderJob job)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1054 |
| `BeginJob` | `JpegEncoder` | `override void BeginJob(MovieRenderJob job)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 628 |
| `BeginJob` | `MovieEncoder` | `abstract void BeginJob(MovieRenderJob job)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 405 |
| `BeginJob` | `PngEncoder` | `override void BeginJob(MovieRenderJob job)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 426 |
| `BeginJob` | `TiffEncoder` | `override void BeginJob(MovieRenderJob job)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 934 |
| `BestMatchClip` | `MotionMatchState` | `int BestMatchClip` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 829 |
| `BestMatchCost` | `MotionMatchState` | `float BestMatchCost` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 835 |
| `BestMatchFrame` | `MotionMatchState` | `int BestMatchFrame` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 832 |
| `BindTrackDefaults` | `SequencerSystem` | `void BindTrackDefaults(SequencerTrack track)` | `YamaEngine/Animation/SequencerSystem.cs` | 1470 |
| `Blend` | `AnimationPoseBlender` | `static SkeletonPose Blend(Skeleton skeleton, SkeletonPose a, SkeletonPose b, float weight)` | `YamaEngine/Animation/AnimationSystem.cs` | 240 |
| `Blend` | `BlendPosesNode` | `AnimPoseOutput Blend()` | `YamaEngine/Animation/PoseAssetSystem.cs` | 158 |
| `Blend` | `CameraCut` | `CameraBlendMode Blend` | `YamaEngine/Animation/SequencerSystem.cs` | 518 |
| `Blend` | `SkeletonPose` | `static SkeletonPose Blend(SkeletonPose a, SkeletonPose b, float alpha)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 714 |
| `BlendAdditive` | `AnimationPoseBlender` | `static void BlendAdditive(Skeleton skeleton, SkeletonPose @base, SkeletonPose additive,` | `YamaEngine/Animation/AnimationSystem.cs` | 299 |
| `BlendCurve` | `AnimTransitionReal` | `BlendCurveType BlendCurve` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 256 |
| `BlendDepth` | `AnimLayerBlendInfo` | `float BlendDepth` | `YamaEngine/Animation/AnimBlendNode.cs` | 616 |
| `BlendDuration` | `CameraCut` | `float BlendDuration` | `YamaEngine/Animation/SequencerSystem.cs` | 520 |
| `BlendDuration` | `MotionMatchState` | `float BlendDuration` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 820 |
| `BlendInTime` | `AnimMontage` | `float BlendInTime` | `YamaEngine/Animation/AnimMontageSystem.cs` | 157 |
| `BlendInTime` | `AnimState` | `float BlendInTime` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 72 |
| `BlendInTime` | `MontageInstance` | `float BlendInTime` | `YamaEngine/Animation/AnimMontageSystem.cs` | 328 |
| `BlendLayer` | `AnimationPoseBlender` | `static void BlendLayer(Skeleton skeleton, SkeletonPose @base, SkeletonPose layer,` | `YamaEngine/Animation/AnimationSystem.cs` | 331 |
| `BlendMany` | `AnimationPoseBlender` | `static SkeletonPose BlendMany(Skeleton skeleton, IReadOnlyList<SkeletonPose> poses, IReadOnlyList<float> weights)` | `YamaEngine/Animation/AnimationSystem.cs` | 366 |
| `BlendMasked` | `AnimationPoseBlender` | `static SkeletonPose BlendMasked(Skeleton skeleton, SkeletonPose a, SkeletonPose b,` | `YamaEngine/Animation/AnimationSystem.cs` | 264 |
| `BlendMode` | `AnimTransition` | `AnimTransitionBlendMode BlendMode` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 163 |
| `BlendNode` | `AdditiveBlendGraphNode` | `AdditiveBlendNode? BlendNode` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 478 |
| `BlendNode` | `LayeredBlendGraphNode` | `LayeredBlendNode? BlendNode` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 439 |
| `BlendOutTime` | `AnimMontage` | `float BlendOutTime` | `YamaEngine/Animation/AnimMontageSystem.cs` | 160 |
| `BlendOutTime` | `AnimState` | `float BlendOutTime` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 75 |
| `BlendOutTime` | `MontageInstance` | `float BlendOutTime` | `YamaEngine/Animation/AnimMontageSystem.cs` | 331 |
| `BlendParameter` | `BlendTree` | `string BlendParameter` | `YamaEngine/Animation/BlendTree.cs` | 71 |
| `BlendParameterX` | `AnimBlendSpaceNode` | `float BlendParameterX` | `YamaEngine/Animation/AnimBlendNode.cs` | 35 |
| `BlendParameterX` | `BlendSpace` | `float BlendParameterX` | `YamaEngine/EngineSubsystemScaffold.cs` | 221 |
| `BlendParameterY` | `AnimBlendSpaceNode` | `float BlendParameterY` | `YamaEngine/Animation/AnimBlendNode.cs` | 38 |
| `BlendParameterY` | `BlendSpace` | `float BlendParameterY` | `YamaEngine/EngineSubsystemScaffold.cs` | 222 |
| `BlendParameterY` | `BlendTree` | `string BlendParameterY` | `YamaEngine/Animation/BlendTree.cs` | 73 |
| `BlendProgress` | `CameraCut` | `float BlendProgress = 1f` | `YamaEngine/Animation/SequencerSystem.cs` | 531 |
| `BlendProgress` | `MontageInstance` | `float BlendProgress` | `YamaEngine/Animation/AnimMontageSystem.cs` | 350 |
| `BlendSpace` | `AnimBlendSpaceNode` | `BlendSpace? BlendSpace` | `YamaEngine/Animation/AnimBlendNode.cs` | 32 |
| `BlendSpace` | `BlendSpace1DGraphNode` | `BlendSpace1D? BlendSpace` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 295 |
| `BlendSpace` | `BlendSpace2DGraphNode` | `BlendSpace2D? BlendSpace` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 338 |
| `BlendSpace1D` | `BlendEntry` | `BlendSpace1D()` | `YamaEngine/Animation/BlendTreeReal.cs` | 212 |
| `BlendSpace1DGraphNode` | `BlendSpace1DGraphNode` | `BlendSpace1DGraphNode()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 298 |
| `BlendSpace2D` | `BlendEntry2D` | `BlendSpace2D()` | `YamaEngine/Animation/BlendTreeReal.cs` | 345 |
| `BlendSpace2DGraphNode` | `BlendSpace2DGraphNode` | `BlendSpace2DGraphNode()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 342 |
| `BlendStartPose` | `MotionMatchingSolver` | `SkeletonPose? BlendStartPose` | `YamaEngine/Animation/MotionMatchingReal.cs` | 832 |
| `BlendTargetClipIndex` | `MotionMatchState` | `int BlendTargetClipIndex` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 811 |
| `BlendTargetFrame` | `MotionMatchState` | `int BlendTargetFrame` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 817 |
| `BlendTargetTime` | `MotionMatchState` | `float BlendTargetTime` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 814 |
| `BlendTime` | `AnimBlendByBoolNode` | `float BlendTime` | `YamaEngine/Animation/AnimBlendNode.cs` | 128 |
| `BlendTime` | `AnimBlendByEnumNode` | `float BlendTime` | `YamaEngine/Animation/AnimBlendNode.cs` | 249 |
| `BlendTime` | `AnimBlendByIntNode` | `float BlendTime` | `YamaEngine/Animation/AnimBlendNode.cs` | 366 |
| `BlendTime` | `MotionMatchingSolver` | `float BlendTime` | `YamaEngine/Animation/MotionMatchingReal.cs` | 826 |
| `BlendTimer` | `MotionMatchState` | `float BlendTimer` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 823 |
| `BlendTo` | `RigPose` | `void BlendTo(RigPose target, float alpha)` | `YamaEngine/Animation/AnimationCore.cs` | 25 |
| `BlendTree` | `AnimBlueprintStateData` | `AnimBlueprintBlendTreeData BlendTree` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 95 |
| `BlendTree` | `BlendTree` | `BlendTree()` | `YamaEngine/Animation/BlendTree.cs` | 107 |
| `BlendTree` | `BlendTree` | `BlendTree(string name, BlendTreeType type)` | `YamaEngine/Animation/BlendTree.cs` | 109 |
| `BlendTreeChild` | `BlendTreeChild` | `BlendTreeChild()` | `YamaEngine/Animation/BlendTree.cs` | 44 |
| `BlendTreeChild` | `BlendTreeChild` | `BlendTreeChild(IMotion motion, float threshold)` | `YamaEngine/Animation/BlendTree.cs` | 46 |
| `BlendTreeChild` | `BlendTreeChild` | `BlendTreeChild(IMotion motion, Vector2 position2D)` | `YamaEngine/Animation/BlendTree.cs` | 52 |
| `BlendTreeRealMotion` | `BlendTreeRealMotion` | `BlendTreeRealMotion(BlendNode root, float length = 1f)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 369 |
| `BlendWeight` | `Animator` | `float BlendWeight` | `YamaEngine/Animation/AnimationSystem.cs` | 30 |
| `BlendWeight` | `MotionMatchState` | `float BlendWeight` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 808 |
| `BlendWeight` | `PoseSnapshotGraphNode` | `float BlendWeight` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 997 |
| `BlendWeight` | `RagdollGraphNode` | `float BlendWeight` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 832 |
| `BlendWeightParam` | `PoseSnapshotGraphNode` | `string? BlendWeightParam` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1000 |
| `BlendWeightParam` | `RagdollGraphNode` | `string? BlendWeightParam` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 835 |
| `BlendWith` | `SkeletonPose` | `void BlendWith(SkeletonPose other, float alpha)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 727 |
| `Blending` | `MotionMatchingSolver` | `SkeletonPose? Blending(MotionMatchingFrame? currentFrame,` | `YamaEngine/Animation/MotionMatchingReal.cs` | 1058 |
| `BlendingMode` | `AnimationLayer` | `AnimatorLayerBlendingMode BlendingMode` | `YamaEngine/Animation/AnimationStateMachine.cs` | 662 |
| `BodyIK` | `HeadLookIKConfig` | `BodyIKConfig BodyIK` | `YamaEngine/Animation/IKSolverSystem.cs` | 1134 |
| `BodyIKConfig` | `BodyIKConfig` | `BodyIKConfig()` | `YamaEngine/Animation/IKSolverSystem.cs` | 1072 |
| `Bone` | `Bone` | `Bone()` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 305 |
| `Bone` | `Bone` | `Bone(string name, int parentIndex)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 307 |
| `Bone` | `Bone` | `Bone(string name, int parentIndex, Transform restTransform)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 313 |
| `BoneChain` | `RagdollGraphNode` | `List<int> BoneChain` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 823 |
| `BoneChain` | `SplineGraphNode` | `List<int> BoneChain` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 702 |
| `BoneCount` | `AnimPoseOutput` | `int BoneCount` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 87 |
| `BoneCount` | `BoneMask` | `int BoneCount` | `YamaEngine/Animation/BlendTreeReal.cs` | 751 |
| `BoneCount` | `PoseEntry` | `int BoneCount` | `YamaEngine/Animation/PoseAssetSystem.cs` | 36 |
| `BoneCount` | `PoseFeatures` | `int BoneCount` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 68 |
| `BoneCount` | `RigPose` | `int BoneCount` | `YamaEngine/Animation/AnimationCore.cs` | 18 |
| `BoneCount` | `Skeleton` | `int BoneCount` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 354 |
| `BoneCount` | `SkeletonPose` | `int BoneCount` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 532 |
| `BoneFilter` | `AnimApplyAdditiveNode` | `HashSet<string> BoneFilter` | `YamaEngine/Animation/AnimPoseNode.cs` | 383 |
| `BoneFilter` | `AnimLayerBlendInfo` | `HashSet<string> BoneFilter` | `YamaEngine/Animation/AnimBlendNode.cs` | 613 |
| `BoneIndex` | `AimConstraint` | `int BoneIndex` | `YamaEngine/Animation/AnimationRigging.cs` | 112 |
| `BoneIndex` | `AnimNodeScriptVariable` | `int BoneIndex` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 52 |
| `BoneIndex` | `BoneTrack` | `int BoneIndex` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1105 |
| `BoneIndex` | `BoneTransformEntry` | `int BoneIndex` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 630 |
| `BoneIndex` | `LookAtConstraint` | `int BoneIndex` | `YamaEngine/Animation/AnimationRigging.cs` | 51 |
| `BoneIndex` | `RotationLimitConstraint` | `int BoneIndex` | `YamaEngine/Animation/AnimationRigging.cs` | 174 |
| `BoneLength` | `IKJoint` | `float BoneLength` | `YamaEngine/Animation/IKSolverSystem.cs` | 79 |
| `BoneMapping` | `BoneMapping` | `BoneMapping()` | `YamaEngine/Animation/AnimationRetargeting.cs` | 12 |
| `BoneMapping` | `BoneMapping` | `BoneMapping(string sourceBone, string targetBone)` | `YamaEngine/Animation/AnimationRetargeting.cs` | 14 |
| `BoneMappings` | `AnimationRetargeter` | `Dictionary<int, BoneMappingReal> BoneMappings` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 131 |
| `BoneMask` | `BoneMask` | `BoneMask(int boneCount)` | `YamaEngine/Animation/BlendTreeReal.cs` | 753 |
| `BoneMask` | `BoneMask` | `BoneMask(Skeleton skeleton) : this(skeleton?.BoneCount ?? 0)` | `YamaEngine/Animation/BlendTreeReal.cs` | 760 |
| `BoneMatrices` | `AnimationInstance` | `Matrix4x4[]? BoneMatrices` | `YamaEngine/Animation/AnimationRuntime.cs` | 31 |
| `BoneMatrices` | `AnimatorComponent` | `Matrix4x4[]? BoneMatrices` | `YamaEngine/Animation/AnimationSystem.cs` | 544 |
| `BoneMatrices` | `InstanceData` | `Matrix4x4[] BoneMatrices = Array.Empty<Matrix4x4>()` | `YamaEngine/Animation/AnimationNodeScript.cs` | 77 |
| `BoneName` | `AnimModifyBoneNode` | `string BoneName` | `YamaEngine/Animation/AnimPoseNode.cs` | 482 |
| `BoneName` | `AnimNodeScriptVariable` | `string BoneName` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 51 |
| `BoneName` | `BoneAnimationTrack` | `string BoneName` | `YamaEngine/Animation/AnimationClip.cs` | 102 |
| `BoneName` | `BoneMappingReal` | `string BoneName` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 46 |
| `BoneName` | `BoneTrack` | `string BoneName` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1106 |
| `BoneNameToIndex` | `Skeleton` | `Dictionary<string, int> BoneNameToIndex` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 348 |
| `BoneNames` | `PoseFeatures` | `string[] BoneNames` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 71 |
| `BonePose` | `BonePose` | `static readonly BonePose Identity = new BonePose(` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 130 |
| `BonePose` | `BonePose` | `BonePose(Vector3 position, Quaternion rotation, Vector3 scale)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 134 |
| `BonePose` | `BoneTransform` | `static implicit operator BonePose(BoneTransform bt)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 231 |
| `BonePoses` | `SkeletonPose` | `BonePose[] BonePoses` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 526 |
| `BoneTransform` | `BoneTransform` | `BoneTransform(Vector3 translation, Quaternion rotation, Vector3 scale)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 223 |
| `BoneTransform` | `BoneTransform` | `static implicit operator BoneTransform(BonePose bp)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 235 |
| `BoneTransforms` | `BoneTransformEntry` | `List<BoneTransformEntry> BoneTransforms` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 637 |
| `BoneWeight` | `LODLevel` | `float Distance; public float SampleRate; public float BoneWeight` | `YamaEngine/Animation/AnimationNodeScript.cs` | 118 |
| `Bones` | `Skeleton` | `List<Bone> Bones` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 347 |
| `Bool` | `AnimParameter` | `static AnimParameter Bool(string name, bool value = false)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 49 |
| `Bool` | `AnimatorParameter` | `static AnimatorParameter Bool(string name, bool value = false)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 37 |
| `BoolParameters` | `AnimGraphContext` | `Dictionary<string, bool> BoolParameters` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 77 |
| `BoolParameters` | `AnimGraphInstance` | `Dictionary<string, bool> BoolParameters` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1107 |
| `BoolValue` | `AnimBlendByBoolNode` | `bool BoolValue` | `YamaEngine/Animation/AnimBlendNode.cs` | 119 |
| `BoolValue` | `AnimNodeScriptVariable` | `bool BoolValue` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 48 |
| `BoolValue` | `AnimParameter` | `bool BoolValue` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 34 |
| `BoolValue` | `AnimatorParameter` | `bool BoolValue` | `YamaEngine/Animation/AnimationStateMachine.cs` | 25 |
| `BounceOut` | `Easing` | `static float BounceOut(float t)` | `YamaEngine/Animation/TweenEngine.cs` | 186 |
| `BranchPoints` | `AnimMontage` | `List<BranchPoint> BranchPoints` | `YamaEngine/Animation/AnimMontageSystem.cs` | 154 |
| `Build` | `AnimationBlueprintRuntime` | `static AnimatorController Build(AnimationBlueprintAsset asset, Skeleton skeleton,` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 230 |
| `Build` | `FeatureKDTree` | `void Build(List<(int clip, int frame, float[] features)> dataPoints)` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 370 |
| `Build` | `KDTree` | `void Build(List<MotionMatchingFrame> frames)` | `YamaEngine/Animation/MotionMatchingReal.cs` | 455 |
| `Build` | `MotionDatabase` | `void Build()` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 590 |
| `Build` | `MotionMatchingDatabase` | `void Build(List<AnimationClipReal>? clips, Skeleton? skeleton,` | `YamaEngine/Animation/MotionMatchingReal.cs` | 732 |
| `Build` | `SkeletonMapping` | `static SkeletonMapping Build(Skeleton source, Skeleton target)` | `YamaEngine/Animation/AnimationRetargeting.cs` | 54 |
| `Build` | `SkeletonMapping` | `static SkeletonMapping Build(Skeleton source, Skeleton target, IEnumerable<BoneMapping> explicitMappings)` | `YamaEngine/Animation/AnimationRetargeting.cs` | 74 |
| `BuildAndApply` | `AnimationBlueprintRuntime` | `static AnimatorController BuildAndApply(AnimationBlueprintAsset asset, Animator animator,` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 300 |
| `BuildBoneMapping` | `AnimationRetargeter` | `static Dictionary<int, int> BuildBoneMapping(` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 739 |
| `BuildDatabase` | `MotionMatchingSolver` | `void BuildDatabase(List<AnimationClipReal>? clips, Skeleton? skeleton,` | `YamaEngine/Animation/MotionMatchingReal.cs` | 845 |
| `BuildDesired` | `TrajectoryPoint` | `void BuildDesired(Vector3 currentPosition, Vector3 desiredVelocity,` | `YamaEngine/Animation/MotionMatchingReal.cs` | 125 |
| `BuildFromRootMotion` | `TrajectoryPoint` | `void BuildFromRootMotion(RootMotionExtractor extractor, float currentTime)` | `YamaEngine/Animation/MotionMatchingReal.cs` | 62 |
| `BuildSkinMatrices` | `RigPose` | `Matrix4x4[] BuildSkinMatrices(Matrix4x4[] bindTransformInv)` | `YamaEngine/Animation/AnimationCore.cs` | 46 |
| `BurstCount` | `ParticleTrack` | `float BurstCount = 50f` | `YamaEngine/Animation/SequencerSystem.cs` | 741 |
| `BytesPerPixel` | `CapturedFrame` | `int BytesPerPixel` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 378 |
| `CCDIKSolver` | `CCDIKSolver` | `CCDIKSolver(int maxIterations = 10, float tolerance = 0.001f)` | `YamaEngine/Animation/IKSolverSystem.cs` | 613 |
| `CCDSolver` | `IKGraphNode` | `CCDIKSolverReal CCDSolver` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 527 |
| `CalculateLength` | `AnimState` | `float CalculateLength()` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 123 |
| `Callback` | `AnimNotify` | `Action<object>? Callback` | `YamaEngine/Animation/AnimationCore.cs` | 147 |
| `CameraEntityId` | `CameraCut` | `int CameraEntityId` | `YamaEngine/Animation/SequencerSystem.cs` | 516 |
| `CanInterrupt` | `AnimTransitionReal` | `bool CanInterrupt` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 260 |
| `Cancel` | `BaseTween` | `void Cancel()` | `YamaEngine/Animation/TweenEngine.cs` | 290 |
| `Cancel` | `MovieRenderQueue` | `void Cancel(MovieRenderJob job)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1552 |
| `Cancel` | `MovieRenderQueueSystem` | `void Cancel(MovieRenderJob job)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1749 |
| `Capture` | `PoseSnapshotGraphNode` | `void Capture()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1035 |
| `CapturePose` | `PoseAsset` | `void CapturePose(int poseIndex, SkeletonPose pose)` | `YamaEngine/Animation/PoseAssetSystem.cs` | 91 |
| `CaptureRate` | `SequenceRecorder` | `float CaptureRate = 60f` | `YamaEngine/Animation/SequencerSystem.cs` | 1014 |
| `CaptureRequested` | `PoseSnapshotGraphNode` | `bool CaptureRequested` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 991 |
| `CaptureTransition` | `InertialBlend` | `void CaptureTransition(Skeleton skeleton, AnimPoseOutput fromPose, AnimPoseOutput toPose)` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 295 |
| `CatmullRomInterpolate` | `SplineIKSolver` | `Vector3 CatmullRomInterpolate(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t, float alpha = 0.5f)` | `YamaEngine/Animation/IKSolverSystem.cs` | 765 |
| `CenterOfMass` | `MotionMatchingFeature` | `Vector3 CenterOfMass` | `YamaEngine/Animation/MotionMatchingReal.cs` | 230 |
| `Chain` | `CCDIKSolverReal` | `List<int> Chain` | `YamaEngine/Animation/IKSolverReal.cs` | 674 |
| `Chain` | `FABRIKSolverReal` | `List<int> Chain` | `YamaEngine/Animation/IKSolverReal.cs` | 404 |
| `Chain` | `IKSolveResult` | `IKJointChain Chain` | `YamaEngine/Animation/IKSolverSystem.cs` | 175 |
| `Chain` | `LookAtIKSolver` | `List<int> Chain` | `YamaEngine/Animation/IKSolverReal.cs` | 282 |
| `Chain` | `SpringIKSolver` | `List<int> Chain` | `YamaEngine/Animation/IKSolverReal.cs` | 930 |
| `ChainLength` | `IKSolver` | `int ChainLength` | `YamaEngine/Animation/IKSolverSystem.cs` | 208 |
| `CharacterFacing` | `MotionMatchingSystem` | `float CharacterFacing` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 878 |
| `CharacterPosition` | `MotionMatchingSystem` | `Vector3 CharacterPosition` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 875 |
| `CheckConditions` | `AnimTransitionReal` | `bool CheckConditions(Dictionary<string, AnimParameter> parameters)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 288 |
| `Children` | `AnimBlueprintBlendTreeData` | `List<AnimBlueprintBlendChildData> Children` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 69 |
| `Children` | `BlendNode` | `List<BlendNode> Children` | `YamaEngine/Animation/BlendTreeReal.cs` | 68 |
| `Children` | `BlendTree` | `List<BlendTreeChild> Children` | `YamaEngine/Animation/BlendTree.cs` | 75 |
| `ClampToReachable` | `IKSolverUtilities` | `static Vector3 ClampToReachable(` | `YamaEngine/Animation/IKSolverReal.cs` | 1195 |
| `Clear` | `AnimStateHistory` | `void Clear()` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 248 |
| `Clear` | `AnimationRuntime` | `void Clear()` | `YamaEngine/Animation/AnimationRuntime.cs` | 178 |
| `Clear` | `LODLevel` | `void Clear()` | `YamaEngine/Animation/AnimationNodeScript.cs` | 135 |
| `Clear` | `MontageSyncGroup` | `void Clear()` | `YamaEngine/Animation/AnimMontageSystem.cs` | 289 |
| `ClearCache` | `AnimGraphContext` | `void ClearCache()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 114 |
| `ClearCompleted` | `MovieRenderQueue` | `void ClearCompleted()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1603 |
| `ClearEntityCache` | `EcsAnimationBridge` | `void ClearEntityCache(int entityId)` | `YamaEngine/Animation/EcsAnimationBridge.cs` | 406 |
| `ClearHandTarget` | `HeadLookIKConfig` | `void ClearHandTarget(bool isLeft)` | `YamaEngine/Animation/IKSolverSystem.cs` | 1421 |
| `ClearInputs` | `BlendPosesNode` | `void ClearInputs()` | `YamaEngine/Animation/PoseAssetSystem.cs` | 155 |
| `ClearRuntimeAssets` | `EcsAnimationBridge` | `void ClearRuntimeAssets()` | `YamaEngine/Animation/EcsAnimationBridge.cs` | 333 |
| `ClearSnapshot` | `PoseSnapshotGraphNode` | `void ClearSnapshot()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1041 |
| `Clip` | `AnimNode` | `AnimationClipCore? Clip` | `YamaEngine/Animation/AnimationNodeScript.cs` | 12 |
| `Clip` | `AnimState` | `AnimationClipCore? Clip` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 61 |
| `Clip` | `ClipGraphNode` | `AnimationClipReal? Clip` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 242 |
| `Clip` | `ClipNode` | `AnimationClipReal? Clip` | `YamaEngine/Animation/BlendTreeReal.cs` | 130 |
| `Clip` | `MontageSegment` | `AnimationClip? Clip` | `YamaEngine/Animation/AnimMontageSystem.cs` | 76 |
| `Clip` | `MotionMatchingFrame` | `AnimationClipReal Clip` | `YamaEngine/Animation/MotionMatchingReal.cs` | 419 |
| `Clip` | `RootMotionExtractor` | `AnimationClipReal Clip` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1269 |
| `ClipGraphNode` | `ClipGraphNode` | `ClipGraphNode()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 247 |
| `ClipId` | `AnimBlueprintBlendChildData` | `Guid ClipId` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 48 |
| `ClipId` | `AnimBlueprintStateData` | `Guid ClipId` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 92 |
| `ClipIndex` | `MotionMatchingFrame` | `int ClipIndex` | `YamaEngine/Animation/MotionMatchingReal.cs` | 401 |
| `ClipName` | `AudioTrack` | `string ClipName = string.Empty` | `YamaEngine/Animation/SequencerSystem.cs` | 585 |
| `ClipNode` | `ClipNode` | `ClipNode()` | `YamaEngine/Animation/BlendTreeReal.cs` | 135 |
| `ClipNode` | `ClipNode` | `ClipNode(AnimationClipReal clip) : this()` | `YamaEngine/Animation/BlendTreeReal.cs` | 140 |
| `ClipPath` | `AnimBlueprintBlendChildData` | `string ClipPath` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 47 |
| `ClipPath` | `AnimBlueprintStateData` | `string ClipPath` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 91 |
| `Clips` | `MotionDatabase` | `List<MotionClip> Clips` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 543 |
| `Clips` | `MotionMatchingDatabase` | `List<AnimationClipReal> Clips` | `YamaEngine/Animation/MotionMatchingReal.cs` | 707 |
| `Clone` | `AnimNodeScriptVariable` | `AnimNodeScriptVariable Clone()` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 63 |
| `Clone` | `AnimParameter` | `AnimParameter Clone()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 84 |
| `Clone` | `AnimPoseOutput` | `AnimPoseOutput Clone()` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 165 |
| `Clone` | `AnimationEvent` | `AnimationEvent Clone()` | `YamaEngine/Animation/AnimationClip.cs` | 84 |
| `Clone` | `BlendContext` | `BlendContext Clone()` | `YamaEngine/Animation/BlendTreeReal.cs` | 42 |
| `Clone` | `BoneMask` | `BoneMask Clone()` | `YamaEngine/Animation/BlendTreeReal.cs` | 815 |
| `Clone` | `IKJointChain` | `IKJointChain Clone()` | `YamaEngine/Animation/IKSolverSystem.cs` | 160 |
| `Clone` | `MovieRenderSettings` | `MovieRenderSettings Clone()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 232 |
| `Clone` | `Skeleton` | `Skeleton Clone()` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 505 |
| `Clone` | `SkeletonPose` | `SkeletonPose Clone()` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 761 |
| `Clone` | `Transform` | `Transform Clone()` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 104 |
| `Color` | `TweenEngine` | `static ITween Color(System.Numerics.Vector4 from, System.Numerics.Vector4 to, float duration, Action<System.Numerics.Vector4> onUpdate)` | `YamaEngine/Animation/TweenEngine.cs` | 134 |
| `Completed` | `BaseTween` | `bool Completed` | `YamaEngine/Animation/TweenEngine.cs` | 239 |
| `ComponentTransform` | `AnimGraphContext` | `Matrix4x4 ComponentTransform` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 62 |
| `ComponentTransform` | `AnimGraphInstance` | `Matrix4x4 ComponentTransform` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1116 |
| `ComponentTypeName` | `SceneTrack` | `string ComponentTypeName = string.Empty` | `YamaEngine/Animation/SequencerSystem.cs` | 786 |
| `Compress` | `AnimationCompression` | `static AnimationCompressionStats Compress(AnimationClip clip,` | `YamaEngine/Animation/AnimationSystem.cs` | 803 |
| `CompressedRotationKeys` | `AnimationCompressionStats` | `int CompressedRotationKeys` | `YamaEngine/Animation/AnimationSystem.cs` | 775 |
| `CompressedScaleKeys` | `AnimationCompressionStats` | `int CompressedScaleKeys` | `YamaEngine/Animation/AnimationSystem.cs` | 776 |
| `CompressedTranslationKeys` | `AnimationCompressionStats` | `int CompressedTranslationKeys` | `YamaEngine/Animation/AnimationSystem.cs` | 774 |
| `CompressionRatio` | `AnimationCompressionStats` | `float CompressionRatio` | `YamaEngine/Animation/AnimationSystem.cs` | 780 |
| `ComputeBoneLengthRatio` | `AnimationRetargeter` | `static float ComputeBoneLengthRatio(` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 719 |
| `ComputeBoneMatrices` | `AnimationInstance` | `void ComputeBoneMatrices()` | `YamaEngine/Animation/AnimationRuntime.cs` | 44 |
| `ComputeBoneWorldMatrices` | `AnimationRenderBridge` | `static Matrix4x4[] ComputeBoneWorldMatrices(SkeletonPose pose, Skeleton skeleton)` | `YamaEngine/Animation/AnimationRenderBridge.cs` | 14 |
| `ComputeCost` | `MotionDatabase` | `float ComputeCost(float[] goalFeatures, float[] clipFeatures, FeatureWeights weights)` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 720 |
| `ComputeFromClip` | `MotionMatchingFeature` | `static MotionMatchingFeature ComputeFromClip(` | `YamaEngine/Animation/MotionMatchingReal.cs` | 320 |
| `ComputeSkinningMatrices` | `AnimationRenderBridge` | `static Matrix4x4[] ComputeSkinningMatrices(Matrix4x4[] boneWorldMatrices, SkinBinding skinBinding)` | `YamaEngine/Animation/AnimationRenderBridge.cs` | 23 |
| `ComputeWeights` | `BlendTree` | `void ComputeWeights()` | `YamaEngine/Animation/BlendTree.cs` | 144 |
| `ComputeWorldMatrices` | `RigPose` | `Matrix4x4[] ComputeWorldMatrices()` | `YamaEngine/Animation/AnimationCore.cs` | 55 |
| `ComputeWorldMatrices` | `Skeleton` | `Matrix4x4[] ComputeWorldMatrices(SkeletonPose pose = null)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 465 |
| `Condition` | `AnimTransition` | `Func<AnimStateMachine, bool>? Condition` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 175 |
| `Conditions` | `AnimBlueprintTransitionData` | `List<AnimBlueprintConditionData> Conditions` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 130 |
| `Conditions` | `AnimConduit` | `List<TransitionCondition> Conditions` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 385 |
| `Conditions` | `AnimTransitionReal` | `List<TransitionCondition> Conditions` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 257 |
| `Conditions` | `AnimationTransition` | `List<AnimatorCondition> Conditions` | `YamaEngine/Animation/AnimationStateMachine.cs` | 218 |
| `Conduits` | `AnimStateReal` | `List<AnimConduit> Conduits` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 421 |
| `Config` | `MotionDatabase` | `MotionMatchConfig Config` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 549 |
| `Config` | `MotionMatchingSystem` | `MotionMatchConfig Config` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 863 |
| `Connect` | `AnimGraphInstance` | `void Connect(int sourceNodeId, int targetNodeId, int targetPinIndex = 0)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1133 |
| `Connect` | `AnimNode` | `void Connect(string from, string to)` | `YamaEngine/Animation/AnimationNodeScript.cs` | 24 |
| `ConnectedNodeId` | `AnimGraphPin` | `int ConnectedNodeId` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 153 |
| `Constraints` | `AnimationRig` | `List<RigConstraint> Constraints` | `YamaEngine/Animation/AnimationRigging.cs` | 277 |
| `ConsumeTrigger` | `AnimParameter` | `void ConsumeTrigger()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 72 |
| `ConsumeTriggers` | `AnimTransitionReal` | `void ConsumeTriggers(Dictionary<string, AnimParameter> parameters)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 351 |
| `Context` | `BlendTreeRealMotion` | `BlendContext Context` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 364 |
| `ControlPoints` | `SplineGraphNode` | `List<Vector3> ControlPoints` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 699 |
| `ControlPoints` | `SplineIKSolver` | `List<Vector3> ControlPoints` | `YamaEngine/Animation/IKSolverSystem.cs` | 739 |
| `Controller` | `Animator` | `AnimatorController? Controller` | `YamaEngine/Animation/AnimationSystem.cs` | 39 |
| `Converged` | `IKResult` | `bool Converged` | `YamaEngine/Animation/IKSolverReal.cs` | 29 |
| `Converged` | `IKSolveResult` | `bool Converged` | `YamaEngine/Animation/IKSolverSystem.cs` | 181 |
| `Convert` | `AnimationClipRealConverter` | `static AnimationClipReal Convert(AnimationClip clip, Skeleton skeleton)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 405 |
| `CopyFrom` | `AnimPoseOutputExtensions` | `static void CopyFrom(this AnimPoseOutput target, AnimPoseOutput source)` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 857 |
| `CopyFrom` | `SkeletonPose` | `void CopyFrom(SkeletonPose other)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 753 |
| `CopyFromSkeletonPose` | `AnimPoseOutput` | `void CopyFromSkeletonPose(Skeleton skeleton, SkeletonPose pose)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 124 |
| `CopyFromSkeletonPose` | `AnimPoseOutput` | `void CopyFromSkeletonPose(Skeleton skeleton, object? pose)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 136 |
| `CostBlendRate` | `MotionMatchConfig` | `float CostBlendRate` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 235 |
| `CostThreshold` | `MotionMatchConfig` | `float CostThreshold` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 244 |
| `Count` | `AnimStateHistory` | `int Count` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 225 |
| `Count` | `IKJointChain` | `int Count` | `YamaEngine/Animation/IKSolverSystem.cs` | 114 |
| `Count` | `MontageSyncGroup` | `int Count` | `YamaEngine/Animation/AnimMontageSystem.cs` | 286 |
| `Create` | `AnimPoseOutput` | `static AnimPoseOutput Create(int boneCount)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 106 |
| `CreateBindPose` | `Skeleton` | `SkeletonPose CreateBindPose()` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 451 |
| `CreateBiped` | `Skeleton` | `static Skeleton CreateBiped(string name = "Biped")` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 389 |
| `CreateFromDiff` | `AnimationClipCore` | `static AnimationClipCore CreateFromDiff(AnimationClipCore a, AnimationClipCore b, float blendWeight)` | `YamaEngine/Animation/AnimationCore.cs` | 120 |
| `CreateInstance` | `AnimNodeScript` | `AnimInstance CreateInstance(Skeleton skeleton)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 312 |
| `CreateMovieRenderer` | `SequencerSystem` | `MovieRenderer CreateMovieRenderer()` | `YamaEngine/Animation/SequencerSystem.cs` | 1444 |
| `CreatePlayer` | `SequencerSystem` | `SequencerPlayer CreatePlayer(LevelSequence seq)` | `YamaEngine/Animation/SequencerSystem.cs` | 1428 |
| `CreateRecorder` | `SequencerSystem` | `SequenceRecorder CreateRecorder(SequencerPlayer player)` | `YamaEngine/Animation/SequencerSystem.cs` | 1436 |
| `CrossFade` | `Animator` | `void CrossFade(string stateName, float durationSeconds)` | `YamaEngine/Animation/AnimationSystem.cs` | 89 |
| `CrossfadeDuration` | `AnimTransition` | `float CrossfadeDuration` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 160 |
| `CubicIn` | `Easing` | `static float CubicIn(float t)` | `YamaEngine/Animation/TweenEngine.cs` | 178 |
| `CubicInOut` | `Easing` | `static float CubicInOut(float t)` | `YamaEngine/Animation/TweenEngine.cs` | 180 |
| `CubicOut` | `Easing` | `static float CubicOut(float t)` | `YamaEngine/Animation/TweenEngine.cs` | 179 |
| `Current` | `AnimStateMachine` | `AnimState? Current` | `YamaEngine/Animation/AnimationCore.cs` | 156 |
| `CurrentBoneMatrices` | `SkinnedMeshAnimatorComponent` | `System.Numerics.Matrix4x4[]? CurrentBoneMatrices` | `YamaEngine/Animation/SkinnedMeshAnimatorComponent.cs` | 41 |
| `CurrentClipIndex` | `MotionMatchState` | `int CurrentClipIndex` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 793 |
| `CurrentFrame` | `MotionMatchState` | `int CurrentFrame` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 799 |
| `CurrentFrame` | `MovieRenderJob` | `int CurrentFrame = -1` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 305 |
| `CurrentFrameIndex` | `MotionMatchingSolver` | `int CurrentFrameIndex` | `YamaEngine/Animation/MotionMatchingReal.cs` | 820 |
| `CurrentLOD` | `AnimGraphEvaluator` | `int CurrentLOD` | `YamaEngine/Animation/AnimGraphEvaluator.cs` | 44 |
| `CurrentLOD` | `AnimNodeBase` | `int CurrentLOD` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 195 |
| `CurrentLOD` | `LODLevel` | `int CurrentLOD` | `YamaEngine/Animation/AnimationNodeScript.cs` | 137 |
| `CurrentPose` | `AnimGraphInstance` | `SkeletonPose? CurrentPose` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1113 |
| `CurrentPose` | `AnimInstance` | `SkeletonPose CurrentPose` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 377 |
| `CurrentPose` | `Animator` | `SkeletonPose CurrentPose` | `YamaEngine/Animation/AnimationSystem.cs` | 36 |
| `CurrentPose` | `AnimatorController` | `SkeletonPose CurrentPose` | `YamaEngine/Animation/AnimationStateMachine.cs` | 689 |
| `CurrentSectionIndex` | `MontageInstance` | `int CurrentSectionIndex` | `YamaEngine/Animation/AnimMontageSystem.cs` | 347 |
| `CurrentState` | `AnimStateMachineNode` | `AnimState? CurrentState` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 452 |
| `CurrentState` | `AnimationStateMachine` | `AnimationState? CurrentState` | `YamaEngine/Animation/AnimationStateMachine.cs` | 330 |
| `CurrentState` | `AnimatorComponent` | `string CurrentState` | `YamaEngine/Animation/AnimationSystem.cs` | 532 |
| `CurrentStateIndex` | `AnimStateMachineReal` | `int CurrentStateIndex` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 562 |
| `CurrentStateName` | `AnimStateMachineNode` | `string CurrentStateName` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 435 |
| `CurrentStateName` | `AnimationStateMachine` | `string CurrentStateName` | `YamaEngine/Animation/AnimationStateMachine.cs` | 331 |
| `CurrentStateName` | `Animator` | `string CurrentStateName` | `YamaEngine/Animation/AnimationSystem.cs` | 24 |
| `CurrentStateName` | `AnimatorController` | `string CurrentStateName` | `YamaEngine/Animation/AnimationStateMachine.cs` | 699 |
| `CurrentStateName` | `SkinnedMeshAnimatorComponent` | `string CurrentStateName` | `YamaEngine/Animation/SkinnedMeshAnimatorComponent.cs` | 29 |
| `CurrentTime` | `AnimBlendSpaceNode` | `float CurrentTime` | `YamaEngine/Animation/AnimBlendNode.cs` | 50 |
| `CurrentTime` | `AnimGraphContext` | `float CurrentTime` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 59 |
| `CurrentTime` | `AnimSequencePlayerNode` | `float CurrentTime` | `YamaEngine/Animation/AnimPoseNode.cs` | 53 |
| `CurrentTime` | `AnimState` | `float CurrentTime` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 108 |
| `CurrentTime` | `AnimStateMachine` | `float CurrentTime` | `YamaEngine/Animation/AnimationCore.cs` | 157 |
| `CurrentTime` | `AnimStateReal` | `float CurrentTime` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 435 |
| `CurrentTime` | `AnimationSystem` | `float CurrentTime` | `YamaEngine/Animation/AnimationSystem.cs` | 618 |
| `CurrentTime` | `Animator` | `float CurrentTime` | `YamaEngine/Animation/AnimationSystem.cs` | 27 |
| `CurrentTime` | `AnimatorComponent` | `float CurrentTime` | `YamaEngine/Animation/AnimationSystem.cs` | 538 |
| `CurrentTime` | `BlendContext` | `float CurrentTime` | `YamaEngine/Animation/BlendTreeReal.cs` | 24 |
| `CurrentTime` | `ClipGraphNode` | `float CurrentTime` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 244 |
| `CurrentTime` | `ClipNode` | `float CurrentTime` | `YamaEngine/Animation/BlendTreeReal.cs` | 132 |
| `CurrentTime` | `MontageInstance` | `float CurrentTime` | `YamaEngine/Animation/AnimMontageSystem.cs` | 339 |
| `CurrentTime` | `MotionMatchState` | `float CurrentTime` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 796 |
| `CurrentTime` | `MotionMatchingSolver` | `float CurrentTime` | `YamaEngine/Animation/MotionMatchingReal.cs` | 823 |
| `CurrentTime` | `SequencerPlayer` | `float CurrentTime` | `YamaEngine/Animation/SequencerSystem.cs` | 915 |
| `CurrentTransition` | `AnimStateMachineReal` | `AnimTransitionReal? CurrentTransition` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 566 |
| `CurrentValue` | `BlendEntry` | `float CurrentValue` | `YamaEngine/Animation/BlendTreeReal.cs` | 207 |
| `CurrentValue` | `BlendEntry2D` | `Vector2 CurrentValue` | `YamaEngine/Animation/BlendTreeReal.cs` | 339 |
| `CurrentVelocity` | `MotionMatchingSystem` | `Vector3 CurrentVelocity` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 890 |
| `CustomCurve` | `AnimTransitionReal` | `List<FloatKeyframe>? CustomCurve` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 269 |
| `CycleOffset` | `AnimationState` | `float CycleOffset` | `YamaEngine/Animation/AnimationStateMachine.cs` | 252 |
| `Damping` | `RagdollGraphNode` | `float Damping` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 829 |
| `Damping` | `SpringIKSolver` | `float Damping` | `YamaEngine/Animation/IKSolverReal.cs` | 939 |
| `DampingFactor` | `CCDIKSolver` | `float DampingFactor` | `YamaEngine/Animation/IKSolverSystem.cs` | 605 |
| `DampingRatio` | `InertialBlend` | `float DampingRatio` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 271 |
| `Data` | `AnimEvent` | `object? Data` | `YamaEngine/Animation/AnimationCore.cs` | 139 |
| `DataIndex` | `KDTreeNode` | `int DataIndex` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 339 |
| `Database` | `MotionMatchingSolver` | `MotionMatchingDatabase Database` | `YamaEngine/Animation/MotionMatchingReal.cs` | 811 |
| `Database` | `MotionMatchingSystem` | `MotionDatabase Database` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 866 |
| `DeepClone` | `Bone` | `Bone DeepClone()` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 320 |
| `Default` | `FeatureWeights` | `static FeatureWeights Default` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 184 |
| `DefaultBool` | `AnimBlueprintParameterData` | `bool DefaultBool` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 33 |
| `DefaultFloat` | `AnimBlueprintParameterData` | `float DefaultFloat` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 32 |
| `DefaultInt` | `AnimBlueprintParameterData` | `int DefaultInt` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 34 |
| `DefaultPass` | `AvatarMask` | `bool DefaultPass` | `YamaEngine/Animation/AnimationStateMachine.cs` | 135 |
| `DefaultSettings` | `MovieRenderQueueSystem` | `MovieRenderSettings DefaultSettings` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1694 |
| `DefaultSlotName` | `AnimMontage` | `string DefaultSlotName` | `YamaEngine/Animation/AnimMontageSystem.cs` | 163 |
| `DefaultState` | `AnimStateMachineNode` | `string DefaultState` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 417 |
| `DefaultState` | `AnimationBlueprintAsset` | `string DefaultState` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 149 |
| `DefaultState` | `AnimationStateMachine` | `string DefaultState` | `YamaEngine/Animation/AnimationStateMachine.cs` | 328 |
| `Delay` | `BaseTween` | `float Delay` | `YamaEngine/Animation/TweenEngine.cs` | 248 |
| `Delay` | `TweenEngine` | `static ITween Delay(float seconds, Action onComplete)` | `YamaEngine/Animation/TweenEngine.cs` | 143 |
| `DeltaRotation` | `AnimRootMotionNode` | `Quaternion DeltaRotation` | `YamaEngine/Animation/AnimPoseNode.cs` | 978 |
| `DeltaTime` | `AnimGraphContext` | `float DeltaTime` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 56 |
| `DeltaTime` | `BlendContext` | `float DeltaTime` | `YamaEngine/Animation/BlendTreeReal.cs` | 23 |
| `DeltaTranslation` | `AnimRootMotionNode` | `Vector3 DeltaTranslation` | `YamaEngine/Animation/AnimPoseNode.cs` | 975 |
| `Dequeue` | `MovieRenderQueue` | `bool Dequeue(MovieRenderJob job)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1541 |
| `DesiredSpeed` | `MotionMatchingSystem` | `float DesiredSpeed` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 887 |
| `DestinationOffset` | `AnimTransition` | `float DestinationOffset` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 169 |
| `Device` | `MoviePipeline` | `RHIDevice? Device` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1161 |
| `Device` | `MovieRenderQueueSystem` | `RHIDevice? Device` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1690 |
| `Device` | `SequencerSystem` | `RHIDevice? Device` | `YamaEngine/Animation/SequencerSystem.cs` | 1404 |
| `Disable` | `AvatarMask` | `AvatarMask Disable(string boneName)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 165 |
| `DisableAll` | `BoneMask` | `void DisableAll()` | `YamaEngine/Animation/BlendTreeReal.cs` | 785 |
| `DisableBlendShapes` | `LODLevel` | `bool DisableIK, DisablePhysics, DisableBlendShapes` | `YamaEngine/Animation/AnimationNodeScript.cs` | 119 |
| `DisabledBones` | `AvatarMask` | `HashSet<string> DisabledBones` | `YamaEngine/Animation/AnimationStateMachine.cs` | 134 |
| `Dispose` | `AnimationSystem` | `void Dispose()` | `YamaEngine/Animation/AnimationSystem.cs` | 733 |
| `Dispose` | `EcsAnimationBridge` | `void Dispose()` | `YamaEngine/Animation/EcsAnimationBridge.cs` | 60 |
| `Dispose` | `ExrEncoder` | `override void Dispose()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 580 |
| `Dispose` | `FfmpegVideoEncoder` | `override void Dispose()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1117 |
| `Dispose` | `JpegEncoder` | `override void Dispose()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 644 |
| `Dispose` | `MovieEncoder` | `abstract void Dispose()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 411 |
| `Dispose` | `MoviePipeline` | `void Dispose()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1443 |
| `Dispose` | `MovieRenderQueue` | `void Dispose()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1666 |
| `Dispose` | `MovieRenderQueueSystem` | `void Dispose()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1751 |
| `Dispose` | `MovieRenderer` | `void Dispose()` | `YamaEngine/Animation/SequencerSystem.cs` | 1261 |
| `Dispose` | `PngEncoder` | `override void Dispose()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 441 |
| `Dispose` | `TiffEncoder` | `override void Dispose()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 950 |
| `Distance` | `MotionMatchingFeature` | `static float Distance(float[] a, float[] b)` | `YamaEngine/Animation/MotionMatchingReal.cs` | 304 |
| `Dt` | `SpringIKSolver` | `float Dt` | `YamaEngine/Animation/IKSolverReal.cs` | 945 |
| `Duration` | `AnimBlueprintTransitionData` | `float Duration` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 129 |
| `Duration` | `AnimTransition` | `float Duration = 0.2f` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 177 |
| `Duration` | `AnimTransitionReal` | `float Duration` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 254 |
| `Duration` | `AnimationClip` | `float Duration` | `YamaEngine/Animation/AnimationClip.cs` | 153 |
| `Duration` | `AnimationClipReal` | `float Duration` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1176 |
| `Duration` | `AnimatorComponent` | `float Duration` | `YamaEngine/Animation/AnimationSystem.cs` | 540 |
| `Duration` | `BaseTween` | `float Duration` | `YamaEngine/Animation/TweenEngine.cs` | 243 |
| `Duration` | `InertialBlend` | `float Duration` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 268 |
| `Duration` | `InertializationData` | `float Duration` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 905 |
| `Duration` | `LevelSequence` | `float Duration` | `YamaEngine/Animation/SequencerSystem.cs` | 872 |
| `Duration` | `MotionClip` | `float Duration` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 287 |
| `Duration` | `SequenceSection` | `float Duration = 1f` | `YamaEngine/Animation/SequencerSystem.cs` | 337 |
| `Easing` | `BaseTween` | `string Easing` | `YamaEngine/Animation/TweenEngine.cs` | 244 |
| `Ecs` | `SceneTrack` | `EntityComponentSystem? Ecs` | `YamaEngine/Animation/SequencerSystem.cs` | 784 |
| `Ecs` | `SequencerSystem` | `EntityComponentSystem? Ecs` | `YamaEngine/Animation/SequencerSystem.cs` | 1406 |
| `Ecs` | `TransformTrack` | `EntityComponentSystem? Ecs` | `YamaEngine/Animation/SequencerSystem.cs` | 397 |
| `EcsAnimationBridge` | `EcsAnimationBridge` | `EcsAnimationBridge(EntityComponentSystem ecs, AssetDatabase? assetDb = null)` | `YamaEngine/Animation/EcsAnimationBridge.cs` | 54 |
| `EffectorBoneName` | `AnimIKNode` | `string EffectorBoneName` | `YamaEngine/Animation/AnimPoseNode.cs` | 676 |
| `EffectorTargetPosition` | `AnimIKNode` | `Vector3 EffectorTargetPosition` | `YamaEngine/Animation/AnimPoseNode.cs` | 679 |
| `EffectorTargetRotation` | `AnimIKNode` | `Quaternion EffectorTargetRotation` | `YamaEngine/Animation/AnimPoseNode.cs` | 682 |
| `ElapsedTime` | `AnimTransitionReal` | `float ElapsedTime` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 275 |
| `ElasticOut` | `Easing` | `static float ElasticOut(float t)` | `YamaEngine/Animation/TweenEngine.cs` | 193 |
| `ElbowHint` | `HandIKConfig` | `Vector3 ElbowHint` | `YamaEngine/Animation/IKSolverSystem.cs` | 1035 |
| `ElbowIndex` | `HandIKConfig` | `int ElbowIndex` | `YamaEngine/Animation/IKSolverSystem.cs` | 1019 |
| `EmitterIndex` | `ParticleTrack` | `int EmitterIndex` | `YamaEngine/Animation/SequencerSystem.cs` | 739 |
| `Enable` | `AvatarMask` | `AvatarMask Enable(string boneName)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 158 |
| `EnableAA` | `MovieRenderer` | `bool EnableAA = true` | `YamaEngine/Animation/SequencerSystem.cs` | 1090 |
| `EnableAll` | `BoneMask` | `void EnableAll()` | `YamaEngine/Animation/BlendTreeReal.cs` | 778 |
| `EnableBoneAndChildren` | `BoneMask` | `void EnableBoneAndChildren(Skeleton skeleton, int boneIndex)` | `YamaEngine/Animation/BlendTreeReal.cs` | 792 |
| `EnableFootRotation` | `FootIKConfig` | `bool EnableFootRotation` | `YamaEngine/Animation/IKSolverSystem.cs` | 988 |
| `EnableJointLimits` | `IKSolver` | `bool EnableJointLimits` | `YamaEngine/Animation/IKSolverSystem.cs` | 220 |
| `EnablePosition` | `TransformTrack` | `bool EnablePosition = true` | `YamaEngine/Animation/SequencerSystem.cs` | 406 |
| `EnableRayTracing` | `MovieQualitySettings` | `bool EnableRayTracing = false` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 158 |
| `EnableRotation` | `TransformTrack` | `bool EnableRotation = true` | `YamaEngine/Animation/SequencerSystem.cs` | 407 |
| `EnableScale` | `TransformTrack` | `bool EnableScale = true` | `YamaEngine/Animation/SequencerSystem.cs` | 408 |
| `EnableTemporalSuperResolution` | `MovieQualitySettings` | `bool EnableTemporalSuperResolution = false` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 164 |
| `Enabled` | `AnimationRig` | `bool Enabled` | `YamaEngine/Animation/AnimationRigging.cs` | 278 |
| `Enabled` | `AnimatorComponent` | `bool Enabled` | `YamaEngine/Animation/AnimationSystem.cs` | 514 |
| `Enabled` | `BodyIKConfig` | `bool Enabled` | `YamaEngine/Animation/IKSolverSystem.cs` | 1070 |
| `Enabled` | `BoneMask` | `bool[] Enabled` | `YamaEngine/Animation/BlendTreeReal.cs` | 750 |
| `Enabled` | `HandIKConfig` | `bool Enabled` | `YamaEngine/Animation/IKSolverSystem.cs` | 1032 |
| `Enabled` | `HeadLookIKConfig` | `bool Enabled` | `YamaEngine/Animation/IKSolverSystem.cs` | 1105 |
| `Enabled` | `RigConstraint` | `bool Enabled` | `YamaEngine/Animation/AnimationRigging.cs` | 41 |
| `Enabled` | `SequencerTrack` | `bool Enabled = true` | `YamaEngine/Animation/SequencerSystem.cs` | 374 |
| `EnabledBones` | `AvatarMask` | `HashSet<string> EnabledBones` | `YamaEngine/Animation/AnimationStateMachine.cs` | 132 |
| `EncodeFrame` | `ExrEncoder` | `override void EncodeFrame(CapturedFrame frame)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 551 |
| `EncodeFrame` | `FfmpegVideoEncoder` | `override void EncodeFrame(CapturedFrame frame)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1101 |
| `EncodeFrame` | `JpegEncoder` | `override void EncodeFrame(CapturedFrame frame)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 635 |
| `EncodeFrame` | `MovieEncoder` | `abstract void EncodeFrame(CapturedFrame frame)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 407 |
| `EncodeFrame` | `PngEncoder` | `override void EncodeFrame(CapturedFrame frame)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 433 |
| `EncodeFrame` | `TiffEncoder` | `override void EncodeFrame(CapturedFrame frame)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 941 |
| `EncodeProgress` | `MovieRenderJob` | `float EncodeProgress` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 319 |
| `EndBoneIndex` | `LimbIKSolver` | `int EndBoneIndex` | `YamaEngine/Animation/IKSolverReal.cs` | 848 |
| `EndBoneIndex` | `TwoBoneIKSolverReal` | `int EndBoneIndex` | `YamaEngine/Animation/IKSolverReal.cs` | 66 |
| `EndEffectorPosition` | `IKJointChain` | `Vector3 EndEffectorPosition` | `YamaEngine/Animation/IKSolverSystem.cs` | 145 |
| `EndEffectorTolerance` | `FABRIKSolver` | `float EndEffectorTolerance` | `YamaEngine/Animation/IKSolverSystem.cs` | 420 |
| `EndFrame` | `MovieFrameRange` | `int EndFrame` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 138 |
| `EndNotifyName` | `MontageSection` | `string EndNotifyName` | `YamaEngine/Animation/AnimMontageSystem.cs` | 47 |
| `EndTime` | `LevelSequence` | `float EndTime = 10f` | `YamaEngine/Animation/SequencerSystem.cs` | 867 |
| `EndTime` | `MontageSegment` | `float EndTime` | `YamaEngine/Animation/AnimMontageSystem.cs` | 82 |
| `EndTime` | `MotionClip` | `float EndTime` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 284 |
| `EndTimeUtc` | `MovieRenderJob` | `DateTime EndTimeUtc` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 309 |
| `Enqueue` | `MovieRenderQueue` | `int Enqueue(MovieRenderJob job)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1517 |
| `EnqueueRange` | `MovieRenderQueue` | `void EnqueueRange(IEnumerable<MovieRenderJob> jobs)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1535 |
| `Enter` | `AnimStateReal` | `void Enter()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 502 |
| `Entries` | `BlendEntry` | `List<BlendEntry> Entries` | `YamaEngine/Animation/BlendTreeReal.cs` | 205 |
| `Entries` | `BlendEntry2D` | `List<BlendEntry2D> Entries` | `YamaEngine/Animation/BlendTreeReal.cs` | 336 |
| `EntryRule` | `AnimState` | `Func<AnimInstance, bool>? EntryRule` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 87 |
| `EnumValue` | `AnimBlendByEnumNode` | `int EnumValue` | `YamaEngine/Animation/AnimBlendNode.cs` | 246 |
| `ErrorMessage` | `MovieRenderJob` | `string? ErrorMessage` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 311 |
| `EstimatedTimeRemaining` | `MovieRenderJob` | `TimeSpan EstimatedTimeRemaining` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 324 |
| `Evaluate` | `AdditiveBlendNode` | `override SkeletonPose? Evaluate(BlendContext context)` | `YamaEngine/Animation/BlendTreeReal.cs` | 1019 |
| `Evaluate` | `AnimConduit` | `bool Evaluate(Dictionary<string, AnimParameter> parameters)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 391 |
| `Evaluate` | `AnimGraphEvaluator` | `AnimPoseOutput Evaluate(float deltaTime)` | `YamaEngine/Animation/AnimGraphEvaluator.cs` | 66 |
| `Evaluate` | `AnimGraphNodeReal` | `SkeletonPose? Evaluate(AnimGraphContext context)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 199 |
| `Evaluate` | `AnimNode` | `Func<AnimNode, float, RigPose, RigPose>? Evaluate` | `YamaEngine/Animation/AnimationNodeScript.cs` | 13 |
| `Evaluate` | `AnimNode` | `void Evaluate(float time, RigPose pose)` | `YamaEngine/Animation/AnimationNodeScript.cs` | 26 |
| `Evaluate` | `AnimStateReal` | `SkeletonPose? Evaluate(BlendContext context)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 466 |
| `Evaluate` | `AnimationClipReal` | `void Evaluate(float time, SkeletonPose pose)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1205 |
| `Evaluate` | `AnimationClipReal` | `SkeletonPose Evaluate(float time, Skeleton skeleton)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1239 |
| `Evaluate` | `AnimationTrack` | `override void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Animation/SequencerSystem.cs` | 666 |
| `Evaluate` | `AnimatorCondition` | `bool Evaluate(IReadOnlyDictionary<string, AnimatorParameter> parameters)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 95 |
| `Evaluate` | `AudioTrack` | `override void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Animation/SequencerSystem.cs` | 599 |
| `Evaluate` | `BlendEntry` | `override SkeletonPose? Evaluate(BlendContext context)` | `YamaEngine/Animation/BlendTreeReal.cs` | 235 |
| `Evaluate` | `BlendEntry2D` | `override SkeletonPose? Evaluate(BlendContext context)` | `YamaEngine/Animation/BlendTreeReal.cs` | 535 |
| `Evaluate` | `BlendNode` | `abstract SkeletonPose? Evaluate(BlendContext context)` | `YamaEngine/Animation/BlendTreeReal.cs` | 78 |
| `Evaluate` | `BoneTrack` | `void Evaluate(float time, BonePose[] bonePoses)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1119 |
| `Evaluate` | `CameraCut` | `override void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Animation/SequencerSystem.cs` | 535 |
| `Evaluate` | `ClipNode` | `override SkeletonPose? Evaluate(BlendContext context)` | `YamaEngine/Animation/BlendTreeReal.cs` | 147 |
| `Evaluate` | `FloatCurve` | `float Evaluate(float t)` | `YamaEngine/Animation/SequencerSystem.cs` | 205 |
| `Evaluate` | `InertializationData` | `SkeletonPose Evaluate()` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 1196 |
| `Evaluate` | `LayeredBlendNode` | `override SkeletonPose? Evaluate(BlendContext context)` | `YamaEngine/Animation/BlendTreeReal.cs` | 869 |
| `Evaluate` | `MaterialTrack` | `override void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Animation/SequencerSystem.cs` | 716 |
| `Evaluate` | `ParticleTrack` | `override void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Animation/SequencerSystem.cs` | 745 |
| `Evaluate` | `PoseAsset` | `AnimPoseOutput Evaluate(int poseIndex)` | `YamaEngine/Animation/PoseAssetSystem.cs` | 105 |
| `Evaluate` | `PropertyTrack` | `override void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Animation/SequencerSystem.cs` | 436 |
| `Evaluate` | `QuaternionCurve` | `Quaternion Evaluate(float t)` | `YamaEngine/Animation/SequencerSystem.cs` | 287 |
| `Evaluate` | `SceneTrack` | `override void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Animation/SequencerSystem.cs` | 788 |
| `Evaluate` | `SequencerEvent` | `override void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Animation/SequencerSystem.cs` | 469 |
| `Evaluate` | `SequencerTrack` | `abstract void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Animation/SequencerSystem.cs` | 381 |
| `Evaluate` | `StateMachineBlendNode` | `override SkeletonPose? Evaluate(BlendContext context)` | `YamaEngine/Animation/BlendTreeReal.cs` | 1283 |
| `Evaluate` | `SubSequenceTrack` | `override void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Animation/SequencerSystem.cs` | 821 |
| `Evaluate` | `SyncGroupNode` | `override SkeletonPose? Evaluate(BlendContext context)` | `YamaEngine/Animation/BlendTreeReal.cs` | 1180 |
| `Evaluate` | `TransformTrack` | `override void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Animation/SequencerSystem.cs` | 410 |
| `Evaluate` | `TransitionCondition` | `bool Evaluate(AnimParameter parameter)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 154 |
| `Evaluate` | `Vector3Curve` | `Vector3 Evaluate(float t)` | `YamaEngine/Animation/SequencerSystem.cs` | 268 |
| `EvaluateAnimation` | `AnimInstance` | `virtual void EvaluateAnimation(float deltaTime)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 430 |
| `EvaluateBlendCurve` | `AnimTransitionReal` | `float EvaluateBlendCurve(float t)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 318 |
| `EvaluateFloatCurve` | `KeyframeInterpolation` | `static float EvaluateFloatCurve(` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 946 |
| `EvaluateInternal` | `AdditiveBlendGraphNode` | `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 487 |
| `EvaluateInternal` | `AnimGraphNodeReal` | `abstract SkeletonPose? EvaluateInternal(AnimGraphContext context)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 214 |
| `EvaluateInternal` | `BlendSpace1DGraphNode` | `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 305 |
| `EvaluateInternal` | `BlendSpace2DGraphNode` | `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 350 |
| `EvaluateInternal` | `BoneTransformEntry` | `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 647 |
| `EvaluateInternal` | `ClipGraphNode` | `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 252 |
| `EvaluateInternal` | `IKGraphNode` | `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 544 |
| `EvaluateInternal` | `LayeredBlendGraphNode` | `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 447 |
| `EvaluateInternal` | `OutputGraphNode` | `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1071 |
| `EvaluateInternal` | `PoseSnapshotGraphNode` | `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1007 |
| `EvaluateInternal` | `RagdollGraphNode` | `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 848 |
| `EvaluateInternal` | `SplineGraphNode` | `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 712 |
| `EvaluateInternal` | `StateMachineGraphNode` | `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 390 |
| `EvaluateQuaternionCurve` | `KeyframeInterpolation` | `static Quaternion EvaluateQuaternionCurve(` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1023 |
| `EvaluateVector3Curve` | `KeyframeInterpolation` | `static Vector3 EvaluateVector3Curve(` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 985 |
| `EventGraphActions` | `AnimNodeScript` | `List<AnimNodeScriptEventAction> EventGraphActions` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 284 |
| `Events` | `AnimationClip` | `List<AnimationEvent> Events` | `YamaEngine/Animation/AnimationClip.cs` | 168 |
| `Execute` | `AnimNodeScriptEventAction` | `void Execute(AnimInstance instance)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 337 |
| `Execute` | `MoviePipeline` | `void Execute(MovieRenderJob job, Func<bool>? cancelToken = null)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1196 |
| `Exit` | `AnimStateReal` | `void Exit()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 509 |
| `ExitRule` | `AnimState` | `Func<AnimInstance, bool>? ExitRule` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 90 |
| `ExitTime` | `AnimBlueprintTransitionData` | `float ExitTime` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 128 |
| `ExitTime` | `AnimTransitionReal` | `float ExitTime` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 272 |
| `ExitTime` | `AnimationTransition` | `float ExitTime` | `YamaEngine/Animation/AnimationStateMachine.cs` | 221 |
| `ExplicitTime` | `AnimSequencePlayerNode` | `float ExplicitTime` | `YamaEngine/Animation/AnimPoseNode.cs` | 47 |
| `ExpoIn` | `Easing` | `static float ExpoIn(float t)` | `YamaEngine/Animation/TweenEngine.cs` | 184 |
| `ExpoOut` | `Easing` | `static float ExpoOut(float t)` | `YamaEngine/Animation/TweenEngine.cs` | 185 |
| `Export` | `FbxAnimationExporter` | `static void Export(TransformTrack track, string path, float frameRate = 30f)` | `YamaEngine/Animation/SequencerSystem.cs` | 1286 |
| `ExrBitDepth` | `MovieRenderSettings` | `int ExrBitDepth = 16` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 229 |
| `ExtractDeltaMotion` | `RootMotionExtractor` | `Transform ExtractDeltaMotion(float prevTime, float currTime)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1300 |
| `ExtractRootMotion` | `Retargeter` | `RootMotionData ExtractRootMotion(SkeletonPose sourcePose)` | `YamaEngine/Animation/AnimationRetargeting.cs` | 246 |
| `ExtractRootMotion` | `RootMotionExtractor` | `Transform ExtractRootMotion(float time)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1282 |
| `FABRIKSolver` | `FABRIKSolver` | `FABRIKSolver(int maxIterations = 10, float tolerance = 0.001f)` | `YamaEngine/Animation/IKSolverSystem.cs` | 428 |
| `FABRIKSolver` | `IKGraphNode` | `FABRIKSolverReal FABRIKSolver` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 526 |
| `FabrikChainBones` | `AnimIKNode` | `List<string> FabrikChainBones` | `YamaEngine/Animation/AnimPoseNode.cs` | 698 |
| `FabrikMaxIterations` | `AnimIKNode` | `int FabrikMaxIterations` | `YamaEngine/Animation/AnimPoseNode.cs` | 701 |
| `FabrikTolerance` | `AnimIKNode` | `float FabrikTolerance` | `YamaEngine/Animation/AnimPoseNode.cs` | 704 |
| `Facing` | `TrajectoryPoint` | `Vector3 Facing` | `YamaEngine/Animation/MotionMatchingReal.cs` | 36 |
| `FacingAngles` | `TrajectoryFeatures` | `float[] FacingAngles` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 51 |
| `FalsePose` | `AnimBlendByBoolNode` | `AnimNodeBase? FalsePose` | `YamaEngine/Animation/AnimBlendNode.cs` | 125 |
| `Feature` | `MotionMatchingFrame` | `MotionMatchingFeature Feature` | `YamaEngine/Animation/MotionMatchingReal.cs` | 410 |
| `FeatureArray` | `MotionMatchingFrame` | `float[] FeatureArray` | `YamaEngine/Animation/MotionMatchingReal.cs` | 413 |
| `FeatureDimension` | `MotionDatabase` | `int FeatureDimension` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 555 |
| `FeatureKDTree` | `FeatureKDTree` | `FeatureKDTree(int dimensions)` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 364 |
| `FeatureWeights` | `MotionMatchingSolver` | `float[]? FeatureWeights` | `YamaEngine/Animation/MotionMatchingReal.cs` | 817 |
| `Features` | `MotionClip` | `FeatureSet[] Features` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 293 |
| `FfmpegPath` | `MovieRenderSettings` | `string FfmpegPath = "ffmpeg"` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 225 |
| `FinalError` | `IKResult` | `float FinalError` | `YamaEngine/Animation/IKSolverReal.cs` | 31 |
| `FinalError` | `IKSolveResult` | `float FinalError` | `YamaEngine/Animation/IKSolverSystem.cs` | 178 |
| `Finalize` | `ExrEncoder` | `override void Finalize()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 579 |
| `Finalize` | `FfmpegVideoEncoder` | `override void Finalize()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1109 |
| `Finalize` | `JpegEncoder` | `override void Finalize()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 643 |
| `Finalize` | `MovieEncoder` | `abstract void Finalize()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 409 |
| `Finalize` | `PngEncoder` | `override void Finalize()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 440 |
| `Finalize` | `TiffEncoder` | `override void Finalize()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 949 |
| `FindBestMatch` | `MotionMatchingSolver` | `MotionMatchingFrame? FindBestMatch(MotionMatchingFeature currentFeature,` | `YamaEngine/Animation/MotionMatchingReal.cs` | 857 |
| `FindBone` | `Skeleton` | `int FindBone(string name)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 382 |
| `FindKNearest` | `KDTree` | `List<(MotionMatchingFrame frame, float distance)> FindKNearest(` | `YamaEngine/Animation/MotionMatchingReal.cs` | 635 |
| `FindNearest` | `KDTree` | `MotionMatchingFrame? FindNearest(float[] query, float[]? weights = null)` | `YamaEngine/Animation/MotionMatchingReal.cs` | 571 |
| `FindSectionIndex` | `AnimMontage` | `int FindSectionIndex(string name)` | `YamaEngine/Animation/AnimMontageSystem.cs` | 218 |
| `FindTrack` | `AnimationClip` | `BoneAnimationTrack? FindTrack(string boneName)` | `YamaEngine/Animation/AnimationClip.cs` | 229 |
| `FindTrack` | `AnimationClipReal` | `BoneTrack FindTrack(int boneIndex)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1182 |
| `FindTrack` | `AnimationClipReal` | `BoneTrack FindTrack(string boneName)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1190 |
| `FiredEventsThisFrame` | `AnimationStateMachine` | `List<AnimationEvent> FiredEventsThisFrame` | `YamaEngine/Animation/AnimationStateMachine.cs` | 339 |
| `FiredEventsThisFrame` | `AnimatorController` | `List<AnimationEvent> FiredEventsThisFrame` | `YamaEngine/Animation/AnimationStateMachine.cs` | 697 |
| `FixedDuration` | `AnimationTransition` | `bool FixedDuration` | `YamaEngine/Animation/AnimationStateMachine.cs` | 225 |
| `FlatFeatures` | `MotionClip` | `float[][] FlatFeatures` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 296 |
| `Flatten` | `FeatureSet` | `float[] Flatten()` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 133 |
| `Float` | `AnimParameter` | `static AnimParameter Float(string name, float value = 0f)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 52 |
| `Float` | `AnimatorParameter` | `static AnimatorParameter Float(string name, float value = 0f)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 40 |
| `FloatKey` | `FloatKey` | `FloatKey(float time, float value, SequencerInterpolation mode = SequencerInterpolation.Bezier)` | `YamaEngine/Animation/SequencerSystem.cs` | 133 |
| `FloatParam` | `SequencerEvent` | `float FloatParam` | `YamaEngine/Animation/SequencerSystem.cs` | 457 |
| `FloatParameter` | `AnimationEvent` | `float FloatParameter` | `YamaEngine/Animation/AnimationClip.cs` | 57 |
| `FloatValue` | `AnimNodeScriptVariable` | `float FloatValue` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 46 |
| `FloatValue` | `AnimParameter` | `float FloatValue` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 35 |
| `FloatValue` | `AnimatorParameter` | `float FloatValue` | `YamaEngine/Animation/AnimationStateMachine.cs` | 26 |
| `FootBoneNames` | `RetargetingSettings` | `List<string> FootBoneNames` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 92 |
| `FootIKConfig` | `FootIKConfig` | `FootIKConfig(float upperLen, float lowerLen, float groundOffset = 0f)` | `YamaEngine/Animation/IKSolverSystem.cs` | 996 |
| `FootIKConfig` | `HeadLookIKConfig` | `FootIKConfig LeftFootIK = new FootIKConfig(0.45f, 0.43f, 0.05f)` | `YamaEngine/Animation/IKSolverSystem.cs` | 1122 |
| `FootIKConfig` | `HeadLookIKConfig` | `FootIKConfig RightFootIK = new FootIKConfig(0.45f, 0.43f, 0.05f)` | `YamaEngine/Animation/IKSolverSystem.cs` | 1125 |
| `ForceTransition` | `AnimStateMachineReal` | `void ForceTransition(int targetStateIndex, float duration = 0.2f)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 1047 |
| `ForceTransition` | `AnimStateMachineReal` | `void ForceTransition(string stateName, float duration = 0.2f)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 1062 |
| `ForwardAxis` | `LookAtIKSolver` | `Vector3 ForwardAxis` | `YamaEngine/Animation/IKSolverReal.cs` | 288 |
| `FrameCount` | `AnimationClipReal` | `int FrameCount` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1198 |
| `FrameCount` | `MotionClip` | `int FrameCount` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 290 |
| `FrameCount` | `MotionMatchingDatabase` | `int FrameCount` | `YamaEngine/Animation/MotionMatchingReal.cs` | 796 |
| `FrameCount` | `MovieFrameRange` | `readonly int FrameCount` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 141 |
| `FrameCounter` | `AnimGraphContext` | `int FrameCounter` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 83 |
| `FrameIndex` | `CapturedFrame` | `int FrameIndex` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 361 |
| `FrameIndex` | `MotionMatchingFrame` | `int FrameIndex` | `YamaEngine/Animation/MotionMatchingReal.cs` | 407 |
| `FrameIndex` | `RenderPassRequest` | `int FrameIndex` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1148 |
| `FrameRange` | `MovieRenderJob` | `MovieFrameRange FrameRange` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 285 |
| `FrameRate` | `AnimationClipCore` | `string Name; public float Duration; public float FrameRate = 30` | `YamaEngine/Animation/AnimationCore.cs` | 69 |
| `FrameRate` | `AnimationClipReal` | `float FrameRate` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1177 |
| `FrameRate` | `LevelSequence` | `float FrameRate = 30f` | `YamaEngine/Animation/SequencerSystem.cs` | 869 |
| `FrameRate` | `MovieRenderSettings` | `float FrameRate = 24f` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 205 |
| `FrameToTime` | `MovieFrameRange` | `readonly float FrameToTime(int frame, float frameRate)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 146 |
| `Frames` | `MotionMatchingDatabase` | `List<MotionMatchingFrame> Frames` | `YamaEngine/Animation/MotionMatchingReal.cs` | 704 |
| `FramesEncoded` | `MovieRenderJob` | `int FramesEncoded` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 303 |
| `FramesRendered` | `MovieRenderJob` | `int FramesRendered` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 301 |
| `From` | `AnimBlueprintTransitionData` | `string From` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 125 |
| `FromBoneNames` | `BoneMask` | `static BoneMask FromBoneNames(Skeleton skeleton, IEnumerable<string> boneNames, bool enableListed = true)` | `YamaEngine/Animation/BlendTreeReal.cs` | 801 |
| `FromHDR` | `CapturedFrame` | `static CapturedFrame FromHDR(int frame, int w, int h, float[] rgba, MovieRenderPassType pass, string? aov = null)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 385 |
| `FromLDR` | `CapturedFrame` | `static CapturedFrame FromLDR(int frame, int w, int h, byte[] rgba, MovieRenderPassType pass, string? aov = null)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 381 |
| `FromMatrix` | `BonePose` | `static BonePose FromMatrix(Matrix4x4 m)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 157 |
| `FromMatrix` | `Transform` | `static Transform FromMatrix(Matrix4x4 m)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 80 |
| `FromState` | `AnimTransition` | `string FromState` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 151 |
| `FromState` | `AnimationTransition` | `string FromState` | `YamaEngine/Animation/AnimationStateMachine.cs` | 216 |
| `FromTo` | `TweenEngine` | `static ITween FromTo(float from, float to, float duration, Action<float> onUpdate)` | `YamaEngine/Animation/TweenEngine.cs` | 97 |
| `FromTransform` | `BonePose` | `static BonePose FromTransform(Transform t)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 143 |
| `FullBody` | `AvatarMask` | `static AvatarMask FullBody()` | `YamaEngine/Animation/AnimationStateMachine.cs` | 173 |
| `FutureCount` | `TrajectoryPoint` | `int FutureCount` | `YamaEngine/Animation/MotionMatchingReal.cs` | 47 |
| `GetAllJobs` | `MovieRenderQueue` | `List<MovieRenderJob> GetAllJobs()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1577 |
| `GetAnimator` | `EcsAnimationBridge` | `Animator? GetAnimator(int entityId)` | `YamaEngine/Animation/EcsAnimationBridge.cs` | 412 |
| `GetBoneIndex` | `AnimInstance` | `int GetBoneIndex(string name)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 529 |
| `GetBoneLocalToWorldMatrixArray` | `SkeletonPose` | `Matrix4x4[] GetBoneLocalToWorldMatrixArray()` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 702 |
| `GetBoneMapping` | `AnimationRetargeter` | `BoneMappingReal GetBoneMapping(int sourceBoneIndex)` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 617 |
| `GetBoneMapping` | `AnimationRetargeter` | `BoneMappingReal GetBoneMapping(string boneName)` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 626 |
| `GetBonePass` | `AvatarMask` | `bool GetBonePass(string boneName)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 144 |
| `GetBonePass` | `AvatarMask` | `bool GetBonePass(int boneIndex, Skeleton skeleton)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 151 |
| `GetBonePose` | `SkeletonPose` | `BonePose GetBonePose(int boneIndex)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 574 |
| `GetBoneWorldTransform` | `SkeletonPose` | `Matrix4x4 GetBoneWorldTransform(int boneIndex)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 678 |
| `GetBool` | `AnimInstance` | `bool GetBool(string name)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 511 |
| `GetBool` | `AnimationStateMachine` | `bool GetBool(string name)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 464 |
| `GetBool` | `AnimatorController` | `bool GetBool(string name)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 780 |
| `GetBoolParameter` | `AnimGraphContext` | `bool GetBoolParameter(string name)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 101 |
| `GetBoolParameter` | `AnimGraphInstance` | `bool GetBoolParameter(string name)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1171 |
| `GetCached` | `AnimGraphContext` | `SkeletonPose? GetCached(int nodeId)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 128 |
| `GetCached` | `BlendNode` | `SkeletonPose? GetCached(float frame)` | `YamaEngine/Animation/BlendTreeReal.cs` | 93 |
| `GetCachedOutput` | `AnimGraphEvaluator` | `AnimPoseOutput? GetCachedOutput()` | `YamaEngine/Animation/AnimGraphEvaluator.cs` | 112 |
| `GetChain` | `Skeleton` | `List<int> GetChain(int fromBone, int toBone)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 432 |
| `GetChildren` | `Skeleton` | `List<int> GetChildren(int boneIndex)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 419 |
| `GetCurrentLOD` | `LODLevel` | `LODLevel GetCurrentLOD()` | `YamaEngine/Animation/AnimationNodeScript.cs` | 150 |
| `GetCurrentPose` | `AnimGraphInstance` | `SkeletonPose? GetCurrentPose()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1252 |
| `GetCurrentPose` | `AnimStateMachineReal` | `SkeletonPose? GetCurrentPose(Skeleton skeleton)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 954 |
| `GetCurrentPose` | `MotionMatchingSolver` | `SkeletonPose? GetCurrentPose()` | `YamaEngine/Animation/MotionMatchingReal.cs` | 1049 |
| `GetCurrentState` | `AnimStateMachineReal` | `AnimStateReal? GetCurrentState()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 605 |
| `GetCurrentStateDuration` | `AnimStateMachineReal` | `float GetCurrentStateDuration()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 621 |
| `GetCurrentStateNormalizedTime` | `AnimationStateMachine` | `float GetCurrentStateNormalizedTime()` | `YamaEngine/Animation/AnimationStateMachine.cs` | 648 |
| `GetDuration` | `AdditiveBlendNode` | `override float GetDuration()` | `YamaEngine/Animation/BlendTreeReal.cs` | 1091 |
| `GetDuration` | `AnimStateReal` | `float GetDuration()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 450 |
| `GetDuration` | `BlendEntry` | `override float GetDuration()` | `YamaEngine/Animation/BlendTreeReal.cs` | 302 |
| `GetDuration` | `BlendEntry2D` | `override float GetDuration()` | `YamaEngine/Animation/BlendTreeReal.cs` | 725 |
| `GetDuration` | `BlendNode` | `virtual float GetDuration()` | `YamaEngine/Animation/BlendTreeReal.cs` | 90 |
| `GetDuration` | `ClipNode` | `override float GetDuration()` | `YamaEngine/Animation/BlendTreeReal.cs` | 175 |
| `GetDuration` | `LayeredBlendNode` | `override float GetDuration()` | `YamaEngine/Animation/BlendTreeReal.cs` | 959 |
| `GetDuration` | `StateMachineBlendNode` | `override float GetDuration()` | `YamaEngine/Animation/BlendTreeReal.cs` | 1295 |
| `GetDuration` | `SyncGroupNode` | `override float GetDuration()` | `YamaEngine/Animation/BlendTreeReal.cs` | 1148 |
| `GetEventsAtTime` | `AnimationClipCore` | `AnimEvent[] GetEventsAtTime(float time, float prevTime)` | `YamaEngine/Animation/AnimationCore.cs` | 98 |
| `GetFloat` | `AnimInstance` | `float GetFloat(string name)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 493 |
| `GetFloat` | `AnimationStateMachine` | `float GetFloat(string name)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 467 |
| `GetFloat` | `AnimatorController` | `float GetFloat(string name)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 783 |
| `GetFrame` | `MotionMatchingDatabase` | `MotionMatchingFrame? GetFrame(int index)` | `YamaEngine/Animation/MotionMatchingReal.cs` | 789 |
| `GetInputPose` | `AnimGraphNodeReal` | `SkeletonPose? GetInputPose(int pinIndex, AnimGraphContext context)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 220 |
| `GetInstance` | `AnimationRuntime` | `AnimationInstance? GetInstance(SceneObject owner)` | `YamaEngine/Animation/AnimationRuntime.cs` | 117 |
| `GetInt` | `AnimInstance` | `int GetInt(string name)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 502 |
| `GetInt` | `AnimationStateMachine` | `int GetInt(string name)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 470 |
| `GetInt` | `AnimatorController` | `int GetInt(string name)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 786 |
| `GetInverseBindMatrices` | `Skeleton` | `Matrix4x4[] GetInverseBindMatrices()` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 484 |
| `GetJobsByState` | `MovieRenderQueue` | `List<MovieRenderJob> GetJobsByState(MovieJobState state)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1590 |
| `GetJointTransforms` | `InertializationData` | `List<BoneTransform> GetJointTransforms()` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 1250 |
| `GetLevel` | `LODLevel` | `LODLevel GetLevel(int i)` | `YamaEngine/Animation/AnimationNodeScript.cs` | 136 |
| `GetNode` | `AnimGraphInstance` | `AnimGraphNodeReal? GetNode(int nodeId)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1141 |
| `GetNormalizedTime` | `AnimStateMachine` | `float GetNormalizedTime()` | `YamaEngine/Animation/AnimationCore.cs` | 224 |
| `GetNormalizedTime` | `AnimStateReal` | `float GetNormalizedTime()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 458 |
| `GetOutputNode` | `AnimGraphInstance` | `AnimGraphNodeReal? GetOutputNode()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1147 |
| `GetParameter` | `AnimGraphContext` | `float GetParameter(string name)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 87 |
| `GetParameter` | `AnimGraphInstance` | `float GetParameter(string name)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1165 |
| `GetParameter` | `AnimStateMachineReal` | `AnimParameter? GetParameter(string name)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 686 |
| `GetParameter` | `BlendContext` | `float GetParameter(string name)` | `YamaEngine/Animation/BlendTreeReal.cs` | 30 |
| `GetPreviousState` | `AnimStateHistory` | `string? GetPreviousState(int offset = 1)` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 236 |
| `GetPreviousState` | `AnimStateMachineReal` | `AnimStateReal? GetPreviousState()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 613 |
| `GetRootAngularVelocity` | `RootMotionExtractor` | `Vector3 GetRootAngularVelocity(float time, float dt = 0.0166f)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1340 |
| `GetRootPosition` | `RootMotionExtractor` | `Vector3 GetRootPosition(float time)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1314 |
| `GetRootRotation` | `RootMotionExtractor` | `Quaternion GetRootRotation(float time)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1323 |
| `GetRootVelocity` | `RootMotionExtractor` | `Vector3 GetRootVelocity(float time, float dt = 0.0166f)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1332 |
| `GetRotation` | `SkeletonPose` | `Quaternion GetRotation(int boneIndex)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 585 |
| `GetScaleOffset` | `SkeletonPose` | `Vector3 GetScaleOffset(int boneIndex)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 614 |
| `GetSegmentsForSlot` | `AnimMontage` | `List<MontageSegment> GetSegmentsForSlot(string slotName)` | `YamaEngine/Animation/AnimMontageSystem.cs` | 226 |
| `GetSequence` | `SequencerSystem` | `LevelSequence? GetSequence(Guid id)` | `YamaEngine/Animation/SequencerSystem.cs` | 1416 |
| `GetSequenceByName` | `SequencerSystem` | `LevelSequence? GetSequenceByName(string name)` | `YamaEngine/Animation/SequencerSystem.cs` | 1420 |
| `GetSlotWeight` | `MontageInstance` | `float GetSlotWeight(string slotName)` | `YamaEngine/Animation/AnimMontageSystem.cs` | 630 |
| `GetState` | `Animator` | `AnimationClip? GetState(string name)` | `YamaEngine/Animation/AnimationSystem.cs` | 71 |
| `GetTimeRange` | `BoneTrack` | `(float start, float end) GetTimeRange()` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1141 |
| `GetTotalDuration` | `AnimStateMachineReal` | `float GetTotalDuration()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 627 |
| `GetTransitionAlpha` | `AnimStateMachineReal` | `float GetTransitionAlpha()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 1090 |
| `GetTransitionProgress` | `AnimStateMachineReal` | `float GetTransitionProgress()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 1082 |
| `GetTranslationOffset` | `SkeletonPose` | `Vector3 GetTranslationOffset(int boneIndex)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 597 |
| `GetUnmappedSourceBones` | `AnimationRetargeter` | `List<string> GetUnmappedSourceBones()` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 644 |
| `GetUnmappedTargetBones` | `AnimationRetargeter` | `List<string> GetUnmappedTargetBones()` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 660 |
| `GetVector3` | `AnimInstance` | `Vector3 GetVector3(string name)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 520 |
| `GetWeights` | `BlendTree` | `float[] GetWeights()` | `YamaEngine/Animation/BlendTree.cs` | 479 |
| `GetWorldPosition` | `PoseMath` | `static Vector3 GetWorldPosition(Matrix4x4[] world, int index)` | `YamaEngine/Animation/AnimationSystem.cs` | 433 |
| `GetWorldPosition` | `RigPoseMath` | `static Vector3 GetWorldPosition(Matrix4x4[] world, int index)` | `YamaEngine/Animation/AnimationRigging.cs` | 305 |
| `GetWorldRotation` | `PoseMath` | `static Quaternion GetWorldRotation(Skeleton skeleton, SkeletonPose pose, int index)` | `YamaEngine/Animation/AnimationSystem.cs` | 440 |
| `GetWorldRotation` | `RigPoseMath` | `static Quaternion GetWorldRotation(Skeleton skeleton, SkeletonPose pose, int index)` | `YamaEngine/Animation/AnimationRigging.cs` | 312 |
| `GlobalConduits` | `AnimStateMachineReal` | `List<AnimConduit> GlobalConduits` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 575 |
| `GlobalIlluminationQuality` | `MovieQualitySettings` | `int GlobalIlluminationQuality = 2` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 170 |
| `GlobalTime` | `AnimationSystem` | `float GlobalTime` | `YamaEngine/Animation/AnimationSystem.cs` | 616 |
| `GlobalWeight` | `HeadLookIKConfig` | `float GlobalWeight` | `YamaEngine/Animation/IKSolverSystem.cs` | 1146 |
| `GoalFeatureVector` | `MotionMatchState` | `float[] GoalFeatureVector` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 805 |
| `GoalFeatures` | `MotionMatchState` | `FeatureSet GoalFeatures` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 802 |
| `GpuIndex` | `MovieRenderJob` | `int GpuIndex = 0` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 295 |
| `Gravity` | `RagdollGraphNode` | `Vector3 Gravity` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 826 |
| `GroundHeight` | `RetargetingSettings` | `float GroundHeight` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 101 |
| `GroundOffset` | `FootIKConfig` | `float GroundOffset` | `YamaEngine/Animation/IKSolverSystem.cs` | 979 |
| `Guid` | `AnimationClip` | `string Guid` | `YamaEngine/Animation/AnimationClip.cs` | 149 |
| `HandIKConfig` | `HandIKConfig` | `HandIKConfig(float upperLen, float lowerLen)` | `YamaEngine/Animation/IKSolverSystem.cs` | 1037 |
| `HandIKConfig` | `HeadLookIKConfig` | `HandIKConfig LeftHandIK = new HandIKConfig(0.3f, 0.28f)` | `YamaEngine/Animation/IKSolverSystem.cs` | 1128 |
| `HandIKConfig` | `HeadLookIKConfig` | `HandIKConfig RightHandIK = new HandIKConfig(0.3f, 0.28f)` | `YamaEngine/Animation/IKSolverSystem.cs` | 1131 |
| `HasData` | `BoneAnimationTrack` | `bool HasData` | `YamaEngine/Animation/AnimationClip.cs` | 107 |
| `HasEntered` | `AnimStateReal` | `bool HasEntered` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 439 |
| `HasExitTime` | `AnimBlueprintTransitionData` | `bool HasExitTime` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 127 |
| `HasExitTime` | `AnimationTransition` | `bool HasExitTime` | `YamaEngine/Animation/AnimationStateMachine.cs` | 219 |
| `HasFinished` | `AnimStateMachine` | `bool HasFinished()` | `YamaEngine/Animation/AnimationCore.cs` | 225 |
| `HasMapping` | `SkeletonMapping` | `bool HasMapping(int sourceBoneIndex)` | `YamaEngine/Animation/AnimationRetargeting.cs` | 100 |
| `HeadBoneIndex` | `HeadLookIKConfig` | `int HeadBoneIndex` | `YamaEngine/Animation/IKSolverSystem.cs` | 1087 |
| `HeadLookIKConfig` | `HeadLookIKConfig` | `HeadLookIKConfig()` | `YamaEngine/Animation/IKSolverSystem.cs` | 1107 |
| `HeadLookIKConfig` | `HeadLookIKConfig` | `HeadLookIKConfig HeadLookIK = new HeadLookIKConfig()` | `YamaEngine/Animation/IKSolverSystem.cs` | 1137 |
| `Height` | `CapturedFrame` | `int Height` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 365 |
| `Height` | `MovieRenderSettings` | `int Height = 1080` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 203 |
| `Height` | `MovieRenderer` | `int Height = 1080` | `YamaEngine/Animation/SequencerSystem.cs` | 1094 |
| `Height` | `RenderPassRequest` | `int Height` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1144 |
| `HeightRatio` | `AnimationRetargeter` | `float HeightRatio` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 134 |
| `HipIndex` | `FootIKConfig` | `int HipIndex` | `YamaEngine/Animation/IKSolverSystem.cs` | 974 |
| `History` | `AnimStateMachineNode` | `AnimStateHistory History` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 420 |
| `HistoryEntry` | `AnimStateHistory` | `HistoryEntry(string name, float time)` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 207 |
| `IKGraphNode` | `IKGraphNode` | `IKGraphNode()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 539 |
| `IKJoint` | `IKJoint` | `IKJoint(Vector3 position, Quaternion rotation, float boneLength)` | `YamaEngine/Animation/IKSolverSystem.cs` | 93 |
| `IKJointChain` | `IKJointChain` | `IKJointChain()` | `YamaEngine/Animation/IKSolverSystem.cs` | 119 |
| `IKJointChain` | `IKJointChain` | `IKJointChain(int capacity)` | `YamaEngine/Animation/IKSolverSystem.cs` | 121 |
| `IKResult` | `IKResult` | `IKResult(Vector3[] positions, bool converged, int iterations, float error)` | `YamaEngine/Animation/IKSolverReal.cs` | 33 |
| `IKSolveResult` | `IKSolveResult` | `IKSolveResult(IKJointChain chain, float error, bool converged, int iters)` | `YamaEngine/Animation/IKSolverSystem.cs` | 186 |
| `IKTargetBoneNames` | `RetargetingSettings` | `List<string> IKTargetBoneNames` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 98 |
| `IKType` | `AnimIKNode` | `AnimIKType IKType` | `YamaEngine/Animation/AnimPoseNode.cs` | 666 |
| `Id` | `AnimGraphNodeReal` | `int Id` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 176 |
| `Id` | `AnimationBlueprintAsset` | `Guid Id` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 147 |
| `Id` | `BaseTween` | `int Id` | `YamaEngine/Animation/TweenEngine.cs` | 237 |
| `Identity` | `RootMotionData` | `static RootMotionData Identity` | `YamaEngine/Animation/AnimationRetargeting.cs` | 155 |
| `IkPass` | `AnimationLayer` | `bool IkPass` | `YamaEngine/Animation/AnimationStateMachine.cs` | 663 |
| `ImageContainer` | `MovieRenderSettings` | `MovieImageContainer ImageContainer = MovieImageContainer.PNG` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 209 |
| `ImageFormat` | `MovieRenderer` | `string ImageFormat = "png"` | `YamaEngine/Animation/SequencerSystem.cs` | 1088 |
| `InTangent` | `FloatKey` | `Vector2 InTangent` | `YamaEngine/Animation/SequencerSystem.cs` | 127 |
| `InTangent` | `Vector3Key` | `Vector3 InTangent` | `YamaEngine/Animation/SequencerSystem.cs` | 145 |
| `Index` | `Bone` | `int Index` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 283 |
| `Index3` | `BoneWeight` | `int Index0, Index1, Index2, Index3` | `YamaEngine/Animation/AnimationCore.cs` | 9 |
| `InertialBlend` | `InertialBlend` | `InertialBlend(int boneCount)` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 282 |
| `Inertialization` | `InertializationData` | `InertializationData Inertialization` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 909 |
| `InitialStateIndex` | `AnimStateMachineReal` | `int InitialStateIndex` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 561 |
| `Initialize` | `AnimGraph` | `void Initialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 253 |
| `Initialize` | `AnimStateMachineReal` | `void Initialize()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 696 |
| `Initialize` | `AnimationRetargeter` | `void Initialize()` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 148 |
| `Initialize` | `AnimationSystem` | `void Initialize(RHIDevice device, RHICommandQueue graphicsQueue)` | `YamaEngine/Animation/AnimationSystem.cs` | 634 |
| `Initialize` | `InertializationData` | `void Initialize(MotionMatchConfig config, MotionDatabase database)` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 914 |
| `Initialize` | `MovieRenderQueueSystem` | `void Initialize(int gpuCount = 1)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1706 |
| `InputLinks` | `AnimNodeBase` | `List<AnimNodeBase> InputLinks` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 201 |
| `InputPins` | `AnimGraphNodeReal` | `List<AnimGraphPin> InputPins` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 185 |
| `InputPose` | `AnimCopyBoneNode` | `AnimNodeBase? InputPose` | `YamaEngine/Animation/AnimPoseNode.cs` | 606 |
| `InputPose` | `AnimIKNode` | `AnimNodeBase? InputPose` | `YamaEngine/Animation/AnimPoseNode.cs` | 694 |
| `InputPose` | `AnimModifyBoneNode` | `AnimNodeBase? InputPose` | `YamaEngine/Animation/AnimPoseNode.cs` | 504 |
| `InputPose` | `AnimRootMotionNode` | `AnimNodeBase? InputPose` | `YamaEngine/Animation/AnimPoseNode.cs` | 972 |
| `InputPoses` | `AnimPoseBlendNode` | `List<AnimNodeBase> InputPoses` | `YamaEngine/Animation/AnimPoseNode.cs` | 153 |
| `Inputs` | `BlendPosesNode` | `List<(int Index, float Weight)> Inputs` | `YamaEngine/Animation/PoseAssetSystem.cs` | 146 |
| `InstanceCount` | `InstanceData` | `int InstanceCount` | `YamaEngine/Animation/AnimationNodeScript.cs` | 96 |
| `Instances` | `InstanceData` | `IReadOnlyList<InstanceData> Instances` | `YamaEngine/Animation/AnimationNodeScript.cs` | 97 |
| `Int` | `AnimParameter` | `static AnimParameter Int(string name, int value = 0)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 55 |
| `Int` | `AnimatorParameter` | `static AnimatorParameter Int(string name, int value = 0)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 43 |
| `IntParam` | `SequencerEvent` | `int IntParam` | `YamaEngine/Animation/SequencerSystem.cs` | 458 |
| `IntParameter` | `AnimationEvent` | `int IntParameter` | `YamaEngine/Animation/AnimationClip.cs` | 58 |
| `IntValue` | `AnimBlendByIntNode` | `int IntValue` | `YamaEngine/Animation/AnimBlendNode.cs` | 363 |
| `IntValue` | `AnimNodeScriptVariable` | `int IntValue` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 47 |
| `IntValue` | `AnimParameter` | `int IntValue` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 36 |
| `IntValue` | `AnimatorParameter` | `int IntValue` | `YamaEngine/Animation/AnimationStateMachine.cs` | 27 |
| `Interpolate` | `BonePose` | `static BonePose Interpolate(BonePose a, BonePose b, float t)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 181 |
| `InterpolateConstant` | `KeyframeInterpolation` | `static float InterpolateConstant(float a, float b, float t)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 929 |
| `InterpolateConstant` | `KeyframeInterpolation` | `static Vector3 InterpolateConstant(Vector3 a, Vector3 b, float t)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 932 |
| `InterpolateConstant` | `KeyframeInterpolation` | `static Quaternion InterpolateConstant(Quaternion a, Quaternion b, float t)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 935 |
| `InterpolateCubic` | `KeyframeInterpolation` | `static float InterpolateCubic(` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 830 |
| `InterpolateCubic` | `KeyframeInterpolation` | `static Vector3 InterpolateCubic(` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 843 |
| `InterpolateLinear` | `KeyframeInterpolation` | `static float InterpolateLinear(float a, float b, float t)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 810 |
| `InterpolateLinear` | `KeyframeInterpolation` | `static Vector3 InterpolateLinear(Vector3 a, Vector3 b, float t)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 814 |
| `InterpolateQuaternionLinear` | `KeyframeInterpolation` | `static Quaternion InterpolateQuaternionLinear(Quaternion a, Quaternion b, float t)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 864 |
| `InterpolateQuaternionSlerp` | `KeyframeInterpolation` | `static Quaternion InterpolateQuaternionSlerp(Quaternion a, Quaternion b, float t)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 884 |
| `InterruptionEnabled` | `AnimationTransition` | `bool InterruptionEnabled` | `YamaEngine/Animation/AnimationStateMachine.cs` | 229 |
| `InverseBindMatrix` | `Bone` | `Matrix4x4 InverseBindMatrix` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 281 |
| `InverseCondition` | `AnimTransition` | `bool InverseCondition` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 179 |
| `Invoke` | `BaseTween` | `abstract void Invoke()` | `YamaEngine/Animation/TweenEngine.cs` | 280 |
| `Invoke` | `FloatTween` | `override void Invoke()` | `YamaEngine/Animation/TweenEngine.cs` | 302 |
| `Invoke` | `Vector2Tween` | `override void Invoke()` | `YamaEngine/Animation/TweenEngine.cs` | 316 |
| `Invoke` | `Vector3Tween` | `override void Invoke()` | `YamaEngine/Animation/TweenEngine.cs` | 332 |
| `Invoke` | `Vector4Tween` | `override void Invoke()` | `YamaEngine/Animation/TweenEngine.cs` | 348 |
| `Is2D` | `AnimBlueprintBlendTreeData` | `bool Is2D` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 66 |
| `Is3D` | `AudioTrack` | `bool Is3D = true` | `YamaEngine/Animation/SequencerSystem.cs` | 589 |
| `IsActive` | `AnimTransitionReal` | `bool IsActive` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 276 |
| `IsActive` | `InertialBlend` | `bool IsActive` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 277 |
| `IsActive` | `MontageInstance` | `bool IsActive` | `YamaEngine/Animation/AnimMontageSystem.cs` | 353 |
| `IsAdditive` | `BlendLayer` | `bool IsAdditive` | `YamaEngine/Animation/BlendTreeReal.cs` | 837 |
| `IsBlending` | `MotionMatchState` | `bool IsBlending` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 826 |
| `IsBlendingOut` | `MontageInstance` | `bool IsBlendingOut` | `YamaEngine/Animation/AnimMontageSystem.cs` | 356 |
| `IsBuilt` | `MotionDatabase` | `bool IsBuilt` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 558 |
| `IsCached` | `AnimGraphContext` | `bool IsCached(int nodeId)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 121 |
| `IsDisposed` | `AnimationSystem` | `bool IsDisposed` | `YamaEngine/Animation/AnimationSystem.cs` | 622 |
| `IsEmpty` | `FloatCurve` | `bool IsEmpty` | `YamaEngine/Animation/SequencerSystem.cs` | 186 |
| `IsEmpty` | `QuaternionCurve` | `bool IsEmpty` | `YamaEngine/Animation/SequencerSystem.cs` | 278 |
| `IsEmpty` | `Vector3Curve` | `bool IsEmpty` | `YamaEngine/Animation/SequencerSystem.cs` | 259 |
| `IsEnabled` | `BoneMask` | `bool IsEnabled(int boneIndex)` | `YamaEngine/Animation/BlendTreeReal.cs` | 772 |
| `IsFinished` | `MontageInstance` | `bool IsFinished` | `YamaEngine/Animation/AnimMontageSystem.cs` | 359 |
| `IsFinished` | `SequencerPlayer` | `bool IsFinished` | `YamaEngine/Animation/SequencerSystem.cs` | 919 |
| `IsHDR` | `CapturedFrame` | `bool IsHDR` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 371 |
| `IsInState` | `AnimStateMachine` | `bool IsInState(string name)` | `YamaEngine/Animation/AnimationCore.cs` | 222 |
| `IsInitialized` | `AnimationSystem` | `bool IsInitialized` | `YamaEngine/Animation/AnimationSystem.cs` | 620 |
| `IsInitialized` | `MotionMatchingSystem` | `bool IsInitialized` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 872 |
| `IsLeaf` | `KDTree` | `bool IsLeaf` | `YamaEngine/Animation/MotionMatchingReal.cs` | 443 |
| `IsLeaf` | `KDTreeNode` | `bool IsLeaf` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 342 |
| `IsLooping` | `BlendTreeRealMotion` | `bool IsLooping` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 361 |
| `IsNestedStateMachine` | `AnimStateReal` | `bool IsNestedStateMachine` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 427 |
| `IsPaused` | `MovieRenderQueue` | `bool IsPaused` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1488 |
| `IsPlaying` | `AnimState` | `bool IsPlaying` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 111 |
| `IsPlaying` | `AnimatorComponent` | `bool IsPlaying` | `YamaEngine/Animation/AnimationSystem.cs` | 534 |
| `IsPlaying` | `SequencerPlayer` | `bool IsPlaying` | `YamaEngine/Animation/SequencerSystem.cs` | 917 |
| `IsRecording` | `SequenceRecorder` | `bool IsRecording` | `YamaEngine/Animation/SequencerSystem.cs` | 1016 |
| `IsRegistered` | `SkinnedMeshAnimatorComponent` | `bool IsRegistered` | `YamaEngine/Animation/SkinnedMeshAnimatorComponent.cs` | 35 |
| `IsRunning` | `MovieRenderQueue` | `bool IsRunning` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1486 |
| `IsTransitioning` | `AnimStateMachineNode` | `bool IsTransitioning` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 441 |
| `IsTransitioning` | `AnimStateMachineReal` | `bool IsTransitioning` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 1079 |
| `IsTransitioning` | `AnimationStateMachine` | `bool IsTransitioning` | `YamaEngine/Animation/AnimationStateMachine.cs` | 333 |
| `IsTransitioning` | `AnimatorController` | `bool IsTransitioning` | `YamaEngine/Animation/AnimationStateMachine.cs` | 701 |
| `IsTriggerActive` | `AnimParameter` | `bool IsTriggerActive` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 82 |
| `IsValid` | `IKSolver` | `virtual bool IsValid(Skeleton skeleton)` | `YamaEngine/Animation/IKSolverSystem.cs` | 240 |
| `Iterations` | `IKResult` | `int Iterations` | `YamaEngine/Animation/IKSolverReal.cs` | 30 |
| `IterationsUsed` | `IKSolveResult` | `int IterationsUsed` | `YamaEngine/Animation/IKSolverSystem.cs` | 184 |
| `Job` | `RenderPassRequest` | `MovieRenderJob Job` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1136 |
| `JointTarget` | `TwoBoneIKSolver` | `Vector3 JointTarget` | `YamaEngine/Animation/IKSolverSystem.cs` | 273 |
| `Joints` | `IKJointChain` | `List<IKJoint> Joints` | `YamaEngine/Animation/IKSolverSystem.cs` | 111 |
| `JumpInput` | `MotionMatchingSystem` | `bool JumpInput` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 884 |
| `JumpToSection` | `MontageInstance` | `void JumpToSection(string sectionName)` | `YamaEngine/Animation/AnimMontageSystem.cs` | 499 |
| `JumpToSection` | `MontageInstance` | `void JumpToSection(int sectionIndex)` | `YamaEngine/Animation/AnimMontageSystem.cs` | 506 |
| `KDTree` | `MotionDatabase` | `FeatureKDTree KDTree` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 546 |
| `KNearestCandidates` | `MotionMatchConfig` | `int KNearestCandidates` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 256 |
| `KeyBoneNames` | `MotionMatchConfig` | `string[] KeyBoneNames` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 210 |
| `KeyCount` | `FloatCurve` | `int KeyCount` | `YamaEngine/Animation/SequencerSystem.cs` | 185 |
| `Keys` | `FloatCurve` | `IReadOnlyList<FloatKey> Keys` | `YamaEngine/Animation/SequencerSystem.cs` | 184 |
| `Keys` | `QuaternionCurve` | `IReadOnlyList<QuatKey> Keys` | `YamaEngine/Animation/SequencerSystem.cs` | 277 |
| `KillAll` | `TweenEngine` | `static void KillAll()` | `YamaEngine/Animation/TweenEngine.cs` | 73 |
| `KillWhere` | `TweenEngine` | `static void KillWhere(Func<ITween, bool> predicate)` | `YamaEngine/Animation/TweenEngine.cs` | 81 |
| `KneeIndex` | `FootIKConfig` | `int KneeIndex` | `YamaEngine/Animation/IKSolverSystem.cs` | 975 |
| `LODBoneCount` | `AnimGraphContext` | `int LODBoneCount` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 68 |
| `LODBoneCount` | `AnimGraphInstance` | `int LODBoneCount` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1119 |
| `LODPass` | `AnimNodeBase` | `bool LODPass` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 198 |
| `LODThreshold` | `AnimNodeBase` | `int LODThreshold` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 192 |
| `LastKeyTime` | `BoneAnimationTrack` | `float LastKeyTime` | `YamaEngine/Animation/AnimationClip.cs` | 110 |
| `LastUpdateAnimatorCount` | `AnimationSystem` | `int LastUpdateAnimatorCount` | `YamaEngine/Animation/AnimationSystem.cs` | 624 |
| `LastUpdateMs` | `AnimationSystem` | `float LastUpdateMs` | `YamaEngine/Animation/AnimationSystem.cs` | 626 |
| `LayeredBlendGraphNode` | `LayeredBlendGraphNode` | `LayeredBlendGraphNode()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 441 |
| `LayeredBlendNode` | `LayeredBlendNode` | `LayeredBlendNode()` | `YamaEngine/Animation/BlendTreeReal.cs` | 850 |
| `Layers` | `AnimLayeredBoneBlendNode` | `List<AnimLayerBlendInfo> Layers` | `YamaEngine/Animation/AnimBlendNode.cs` | 472 |
| `Layers` | `AnimatorController` | `List<AnimationLayer> Layers` | `YamaEngine/Animation/AnimationStateMachine.cs` | 686 |
| `Layers` | `LayeredBlendNode` | `List<BlendLayer> Layers` | `YamaEngine/Animation/BlendTreeReal.cs` | 848 |
| `LeafSize` | `KDTree` | `int LeafSize` | `YamaEngine/Animation/MotionMatchingReal.cs` | 450 |
| `Left` | `KDTree` | `KDNode? Left` | `YamaEngine/Animation/MotionMatchingReal.cs` | 440 |
| `Left` | `KDTreeNode` | `KDTreeNode Left` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 333 |
| `LeftFootBoneIndex` | `MotionMatchingDatabase` | `int LeftFootBoneIndex` | `YamaEngine/Animation/MotionMatchingReal.cs` | 716 |
| `LeftFootContact` | `MotionMatchingFeature` | `float LeftFootContact` | `YamaEngine/Animation/MotionMatchingReal.cs` | 212 |
| `LeftFootPosition` | `MotionMatchingFeature` | `Vector3 LeftFootPosition` | `YamaEngine/Animation/MotionMatchingReal.cs` | 218 |
| `LeftFootVelocity` | `MotionMatchingFeature` | `Vector3 LeftFootVelocity` | `YamaEngine/Animation/MotionMatchingReal.cs` | 224 |
| `Length` | `BlendTreeRealMotion` | `float Length` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 360 |
| `Length` | `MontageSegment` | `float Length` | `YamaEngine/Animation/AnimMontageSystem.cs` | 91 |
| `LengthRatio` | `BoneMappingReal` | `float LengthRatio` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 52 |
| `LengthRatios` | `SkeletonMapping` | `float[] LengthRatios` | `YamaEngine/Animation/AnimationRetargeting.cs` | 39 |
| `LengthSeconds` | `AnimMontage` | `float LengthSeconds` | `YamaEngine/Animation/AnimMontageSystem.cs` | 142 |
| `LengthSeconds` | `AnimationClip` | `float LengthSeconds` | `YamaEngine/Animation/AnimationClip.cs` | 151 |
| `LengthSeconds` | `BlendSpace` | `float LengthSeconds` | `YamaEngine/EngineSubsystemScaffold.cs` | 224 |
| `LengthSeconds` | `MontageSection` | `float LengthSeconds` | `YamaEngine/Animation/AnimMontageSystem.cs` | 41 |
| `Lerp` | `MathUtil` | `static float Lerp(float a, float b, float t)` | `YamaEngine/Animation/IKSolverSystem.cs` | 1438 |
| `Lerp` | `MathUtil` | `static Vector3 Lerp(Vector3 a, Vector3 b, float t)` | `YamaEngine/Animation/IKSolverSystem.cs` | 1441 |
| `Lerp` | `Transform` | `static Transform Lerp(Transform a, Transform b, float t)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 107 |
| `LerpAngle` | `MathUtil` | `static float LerpAngle(float a, float b, float t)` | `YamaEngine/Animation/IKSolverSystem.cs` | 1453 |
| `LevelCount` | `LODLevel` | `int LevelCount` | `YamaEngine/Animation/AnimationNodeScript.cs` | 138 |
| `LiftSmoothSpeed` | `FootIKConfig` | `float LiftSmoothSpeed` | `YamaEngine/Animation/IKSolverSystem.cs` | 991 |
| `LightingBakeQuality` | `MovieBakeSettings` | `int LightingBakeQuality = 2` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 187 |
| `LimbSolver` | `IKGraphNode` | `LimbIKSolver LimbSolver` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 528 |
| `Linear` | `Easing` | `static float Linear(float t)` | `YamaEngine/Animation/TweenEngine.cs` | 174 |
| `LocalPosition` | `Bone` | `Vector3 LocalPosition` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 287 |
| `LocalRotation` | `Bone` | `Quaternion LocalRotation` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 293 |
| `LocalScale` | `Bone` | `Vector3 LocalScale` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 299 |
| `LocalToWorld` | `IKSolverUtilities` | `static Quaternion LocalToWorld(Quaternion localRot, Quaternion parentWorldRot)` | `YamaEngine/Animation/IKSolverReal.cs` | 1233 |
| `LocalToWorld` | `SkeletonPose` | `void LocalToWorld()` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 642 |
| `LocalTransforms` | `SkeletonPose` | `List<BoneTransform> LocalTransforms` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 531 |
| `Locked` | `IKJoint` | `bool Locked` | `YamaEngine/Animation/IKSolverSystem.cs` | 88 |
| `Locked` | `SequencerTrack` | `bool Locked` | `YamaEngine/Animation/SequencerSystem.cs` | 376 |
| `LookAt` | `MathUtil` | `static Quaternion LookAt(Vector3 forward, Vector3 up)` | `YamaEngine/Animation/IKSolverSystem.cs` | 1462 |
| `LookAtConstraint` | `LookAtConstraint` | `LookAtConstraint()` | `YamaEngine/Animation/AnimationRigging.cs` | 59 |
| `LookAtConstraint` | `LookAtConstraint` | `LookAtConstraint(int boneIndex, Vector3 targetPosition) : this()` | `YamaEngine/Animation/AnimationRigging.cs` | 61 |
| `LookAtSolver` | `IKGraphNode` | `LookAtIKSolver LookAtSolver` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 525 |
| `LookTarget` | `HeadLookIKConfig` | `Vector3 LookTarget` | `YamaEngine/Animation/IKSolverSystem.cs` | 1093 |
| `Loop` | `AnimBlueprintStateData` | `bool Loop` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 97 |
| `Loop` | `AnimNode` | `bool Loop = true, Mirror` | `YamaEngine/Animation/AnimationNodeScript.cs` | 11 |
| `Loop` | `AnimState` | `bool Loop = true` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 65 |
| `Loop` | `AnimationClipReal` | `bool Loop` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1178 |
| `Loop` | `AnimatorComponent` | `bool Loop` | `YamaEngine/Animation/AnimationSystem.cs` | 542 |
| `Loop` | `AudioTrack` | `bool Loop` | `YamaEngine/Animation/SequencerSystem.cs` | 593 |
| `Loop` | `ClipGraphNode` | `bool Loop` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 245 |
| `Loop` | `MotionClip` | `bool Loop` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 311 |
| `Loop` | `SequenceSection` | `bool Loop` | `YamaEngine/Animation/SequencerSystem.cs` | 341 |
| `LoopCount` | `BaseTween` | `int LoopCount` | `YamaEngine/Animation/TweenEngine.cs` | 242 |
| `LoopMode` | `SequencerPlayer` | `SequencerLoopMode LoopMode = SequencerLoopMode.None` | `YamaEngine/Animation/SequencerSystem.cs` | 910 |
| `Looping` | `AnimationClip` | `bool Looping` | `YamaEngine/Animation/AnimationClip.cs` | 160 |
| `LowerBoneLength` | `TwoBoneIKSolver` | `float LowerBoneLength` | `YamaEngine/Animation/IKSolverSystem.cs` | 279 |
| `LowerBoneName` | `AnimIKNode` | `string LowerBoneName` | `YamaEngine/Animation/AnimPoseNode.cs` | 673 |
| `MaintainBoneLength` | `TwoBoneIKSolver` | `bool MaintainBoneLength` | `YamaEngine/Animation/IKSolverSystem.cs` | 285 |
| `MapToSource` | `SkeletonMapping` | `int MapToSource(int targetBoneIndex)` | `YamaEngine/Animation/AnimationRetargeting.cs` | 106 |
| `MapToTarget` | `SkeletonMapping` | `int MapToTarget(int sourceBoneIndex)` | `YamaEngine/Animation/AnimationRetargeting.cs` | 103 |
| `Mapping` | `Retargeter` | `SkeletonMapping Mapping` | `YamaEngine/Animation/AnimationRetargeting.cs` | 170 |
| `Mask` | `AnimationLayer` | `AvatarMask? Mask` | `YamaEngine/Animation/AnimationStateMachine.cs` | 660 |
| `Mask` | `BlendLayer` | `BoneMask? Mask` | `YamaEngine/Animation/BlendTreeReal.cs` | 834 |
| `Mask` | `ParallelStateEntry` | `BoneMask? Mask` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 543 |
| `MaxAdjustment` | `FootIKConfig` | `float MaxAdjustment` | `YamaEngine/Animation/IKSolverSystem.cs` | 985 |
| `MaxAngleChange` | `CCDIKSolverReal` | `float MaxAngleChange` | `YamaEngine/Animation/IKSolverReal.cs` | 686 |
| `MaxAnglePerBone` | `LookAtIKSolver` | `float MaxAnglePerBone` | `YamaEngine/Animation/IKSolverReal.cs` | 291 |
| `MaxAnglePerJoint` | `CCDIKSolver` | `float MaxAnglePerJoint` | `YamaEngine/Animation/IKSolverSystem.cs` | 608 |
| `MaxBlendDuration` | `MotionMatchConfig` | `float MaxBlendDuration` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 241 |
| `MaxBones` | `LODLevel` | `int MaxBones` | `YamaEngine/Animation/AnimationNodeScript.cs` | 120 |
| `MaxCGHeight` | `BodyIKConfig` | `float MaxCGHeight` | `YamaEngine/Animation/IKSolverSystem.cs` | 1064 |
| `MaxConcurrentJobs` | `MovieRenderQueue` | `int MaxConcurrentJobs` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1484 |
| `MaxConstraintIterations` | `SpringIKSolver` | `int MaxConstraintIterations` | `YamaEngine/Animation/IKSolverReal.cs` | 948 |
| `MaxEntries` | `AnimStateHistory` | `int MaxEntries` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 218 |
| `MaxIterations` | `CCDIKSolverReal` | `int MaxIterations` | `YamaEngine/Animation/IKSolverReal.cs` | 680 |
| `MaxIterations` | `FABRIKSolverReal` | `int MaxIterations` | `YamaEngine/Animation/IKSolverReal.cs` | 413 |
| `MaxIterations` | `IKSolver` | `int MaxIterations` | `YamaEngine/Animation/IKSolverSystem.cs` | 211 |
| `MaxLeanForward` | `BodyIKConfig` | `float MaxLeanForward` | `YamaEngine/Animation/IKSolverSystem.cs` | 1055 |
| `MaxLeanSide` | `BodyIKConfig` | `float MaxLeanSide` | `YamaEngine/Animation/IKSolverSystem.cs` | 1058 |
| `MaxPitchAngle` | `HeadLookIKConfig` | `float MaxPitchAngle` | `YamaEngine/Animation/IKSolverSystem.cs` | 1096 |
| `MaxResidentClips` | `AnimationSystem` | `int MaxResidentClips` | `YamaEngine/Animation/AnimationSystem.cs` | 629 |
| `MaxRotation` | `IKJoint` | `Vector3 MaxRotation` | `YamaEngine/Animation/IKSolverSystem.cs` | 85 |
| `MaxRotationError` | `AnimationCompressionSettings` | `float MaxRotationError` | `YamaEngine/Animation/AnimationSystem.cs` | 759 |
| `MaxScaleError` | `AnimationCompressionSettings` | `float MaxScaleError` | `YamaEngine/Animation/AnimationSystem.cs` | 761 |
| `MaxStretch` | `FABRIKSolver` | `float MaxStretch` | `YamaEngine/Animation/IKSolverSystem.cs` | 426 |
| `MaxTransitionSpeed` | `MotionMatchConfig` | `float MaxTransitionSpeed` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 250 |
| `MaxTranslationError` | `AnimationCompressionSettings` | `float MaxTranslationError` | `YamaEngine/Animation/AnimationSystem.cs` | 757 |
| `MaxYawAngle` | `HeadLookIKConfig` | `float MaxYawAngle` | `YamaEngine/Animation/IKSolverSystem.cs` | 1099 |
| `MidBoneIndex` | `LimbIKSolver` | `int MidBoneIndex` | `YamaEngine/Animation/IKSolverReal.cs` | 846 |
| `MidBoneIndex` | `TwoBoneIKSolverReal` | `int MidBoneIndex` | `YamaEngine/Animation/IKSolverReal.cs` | 64 |
| `MinBlendDuration` | `MotionMatchConfig` | `float MinBlendDuration` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 238 |
| `MinCGHeight` | `BodyIKConfig` | `float MinCGHeight` | `YamaEngine/Animation/IKSolverSystem.cs` | 1061 |
| `MinKeysToCompress` | `AnimationCompressionSettings` | `int MinKeysToCompress` | `YamaEngine/Animation/AnimationSystem.cs` | 765 |
| `MinRotation` | `IKJoint` | `Vector3 MinRotation` | `YamaEngine/Animation/IKSolverSystem.cs` | 82 |
| `Mirror` | `BoneMapping` | `bool Mirror` | `YamaEngine/Animation/AnimationNodeScript.cs` | 170 |
| `Mirror` | `SkeletonPose` | `void Mirror(Axis mirrorAxis)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 769 |
| `Mode` | `AnimBlueprintConditionData` | `AnimatorConditionMode Mode` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 110 |
| `Mode` | `AnimatorCondition` | `AnimatorConditionMode Mode` | `YamaEngine/Animation/AnimationStateMachine.cs` | 83 |
| `Mode` | `FloatKey` | `SequencerInterpolation Mode` | `YamaEngine/Animation/SequencerSystem.cs` | 131 |
| `Mode` | `QuatKey` | `SequencerInterpolation Mode` | `YamaEngine/Animation/SequencerSystem.cs` | 161 |
| `Mode` | `SyncGroupNode` | `SyncMode Mode` | `YamaEngine/Animation/BlendTreeReal.cs` | 1130 |
| `Mode` | `Vector3Key` | `SequencerInterpolation Mode` | `YamaEngine/Animation/SequencerSystem.cs` | 147 |
| `Montage` | `MontageInstance` | `AnimMontage Montage` | `YamaEngine/Animation/AnimMontageSystem.cs` | 317 |
| `MontageInstance` | `MontageInstance` | `MontageInstance(AnimMontage montage, Skeleton skeleton)` | `YamaEngine/Animation/AnimMontageSystem.cs` | 381 |
| `MontageWeight` | `AnimSlotNode` | `float MontageWeight` | `YamaEngine/Animation/AnimPoseNode.cs` | 305 |
| `Montage_JumpToSection` | `AnimInstance` | `void Montage_JumpToSection(MontageInstance instance, string sectionName)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 476 |
| `Montage_Play` | `AnimInstance` | `MontageInstance? Montage_Play(AnimMontage montage, float blendInTime = -1f, float playRate = 1f)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 452 |
| `Montage_Stop` | `AnimInstance` | `void Montage_Stop(MontageInstance instance, float blendOutTime = -1f)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 467 |
| `Montage_StopAll` | `AnimInstance` | `void Montage_StopAll(float blendOutTime = 0.25f)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 483 |
| `Motion` | `AnimationState` | `IMotion? Motion` | `YamaEngine/Animation/AnimationStateMachine.cs` | 250 |
| `Motion` | `BlendTreeChild` | `IMotion Motion` | `YamaEngine/Animation/BlendTree.cs` | 36 |
| `MotionDatabase` | `MotionDatabase` | `MotionDatabase(MotionMatchConfig config)` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 560 |
| `MotionMatchState` | `MotionMatchState` | `MotionMatchState()` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 846 |
| `MotionMatchingTrajectory` | `TrajectoryPoint` | `MotionMatchingTrajectory()` | `YamaEngine/Animation/MotionMatchingReal.cs` | 52 |
| `MoveDirection` | `MotionMatchingSystem` | `Vector2 MoveDirection` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 881 |
| `MovieFrameRange` | `MovieFrameRange` | `MovieFrameRange(int start, int end)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 143 |
| `MoviePipeline` | `MoviePipeline` | `MoviePipeline(RHIDevice? device, SequencerSystem? sequencer)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1185 |
| `MovieRenderQueue` | `MovieRenderQueue` | `MovieRenderQueue(RHIDevice? device, SequencerSystem? sequencer, int maxConcurrent = 1)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1499 |
| `MovieRenderer` | `MovieRenderer` | `MovieRenderer(RHIDevice? device)` | `YamaEngine/Animation/SequencerSystem.cs` | 1103 |
| `Name` | `AnimBlueprintParameterData` | `string Name` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 30 |
| `Name` | `AnimBlueprintStateData` | `string Name` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 89 |
| `Name` | `AnimConduit` | `string Name` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 384 |
| `Name` | `AnimGraphNodeReal` | `string Name` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 179 |
| `Name` | `AnimGraphPin` | `string Name` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 151 |
| `Name` | `AnimMontage` | `string Name` | `YamaEngine/Animation/AnimMontageSystem.cs` | 139 |
| `Name` | `AnimNode` | `string Name = "", Type = ""` | `YamaEngine/Animation/AnimationNodeScript.cs` | 7 |
| `Name` | `AnimNodeScript` | `string Name` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 278 |
| `Name` | `AnimNodeScriptVariable` | `string Name` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 42 |
| `Name` | `AnimParameter` | `string Name` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 31 |
| `Name` | `AnimState` | `string Name` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 52 |
| `Name` | `AnimStateMachine` | `string Name = "Default"` | `YamaEngine/Animation/AnimationCore.cs` | 152 |
| `Name` | `AnimStateReal` | `string Name` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 418 |
| `Name` | `AnimTransitionReal` | `string Name` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 251 |
| `Name` | `AnimationBlueprintAsset` | `string Name` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 148 |
| `Name` | `AnimationClip` | `string Name` | `YamaEngine/Animation/AnimationClip.cs` | 150 |
| `Name` | `AnimationClipReal` | `string Name` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1174 |
| `Name` | `AnimationEvent` | `string Name` | `YamaEngine/Animation/AnimationClip.cs` | 55 |
| `Name` | `AnimationLayer` | `string Name` | `YamaEngine/Animation/AnimationStateMachine.cs` | 658 |
| `Name` | `AnimationRig` | `string Name` | `YamaEngine/Animation/AnimationRigging.cs` | 275 |
| `Name` | `AnimationState` | `string Name` | `YamaEngine/Animation/AnimationStateMachine.cs` | 249 |
| `Name` | `AnimationStateMachine` | `string Name` | `YamaEngine/Animation/AnimationStateMachine.cs` | 324 |
| `Name` | `AnimationUpdateSystem` | `string Name` | `YamaEngine/Animation/AnimationSystem.cs` | 574 |
| `Name` | `AnimatorController` | `string Name` | `YamaEngine/Animation/AnimationStateMachine.cs` | 684 |
| `Name` | `AnimatorParameter` | `string Name` | `YamaEngine/Animation/AnimationStateMachine.cs` | 22 |
| `Name` | `AvatarMask` | `string Name` | `YamaEngine/Animation/AnimationStateMachine.cs` | 130 |
| `Name` | `BlendNode` | `string Name` | `YamaEngine/Animation/BlendTreeReal.cs` | 66 |
| `Name` | `BlendTree` | `string Name` | `YamaEngine/Animation/BlendTree.cs` | 67 |
| `Name` | `BlendTreeRealMotion` | `string Name` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 359 |
| `Name` | `Bone` | `string Name` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 278 |
| `Name` | `ExrEncoder` | `override string Name` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 536 |
| `Name` | `FfmpegVideoEncoder` | `override string Name` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1044 |
| `Name` | `IKSolver` | `string Name` | `YamaEngine/Animation/IKSolverSystem.cs` | 235 |
| `Name` | `JpegEncoder` | `override string Name` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 586 |
| `Name` | `LevelSequence` | `string Name = "LevelSequence"` | `YamaEngine/Animation/SequencerSystem.cs` | 861 |
| `Name` | `MontageSection` | `string Name` | `YamaEngine/Animation/AnimMontageSystem.cs` | 35 |
| `Name` | `MontageSlot` | `string Name` | `YamaEngine/Animation/AnimMontageSystem.cs` | 60 |
| `Name` | `MontageSyncGroup` | `string Name` | `YamaEngine/Animation/AnimMontageSystem.cs` | 247 |
| `Name` | `MotionClip` | `string Name` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 278 |
| `Name` | `MovieEncoder` | `abstract string Name` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 400 |
| `Name` | `MovieRenderJob` | `string Name = "MovieJob"` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 279 |
| `Name` | `PngEncoder` | `override string Name` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 420 |
| `Name` | `PoseAsset` | `string Name = "PoseAsset"` | `YamaEngine/Animation/PoseAssetSystem.cs` | 59 |
| `Name` | `PoseEntry` | `string Name = ""` | `YamaEngine/Animation/PoseAssetSystem.cs` | 25 |
| `Name` | `RigConstraint` | `string Name` | `YamaEngine/Animation/AnimationRigging.cs` | 39 |
| `Name` | `SequencerEvent` | `string Name` | `YamaEngine/Animation/SequencerSystem.cs` | 456 |
| `Name` | `SequencerTrack` | `string Name = string.Empty` | `YamaEngine/Animation/SequencerSystem.cs` | 370 |
| `Name` | `SkeletalMeshComponent` | `string Name` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 604 |
| `Name` | `SkinnedMeshAnimatorComponent` | `string Name` | `YamaEngine/Animation/SkinnedMeshAnimatorComponent.cs` | 20 |
| `Name` | `TiffEncoder` | `override string Name` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 929 |
| `NativeInitializeAnimation` | `AnimInstance` | `virtual void NativeInitializeAnimation()` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 409 |
| `NativeThreadSafeUpdateAnimation` | `AnimInstance` | `virtual void NativeThreadSafeUpdateAnimation()` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 426 |
| `NativeUpdateAnimation` | `AnimInstance` | `virtual void NativeUpdateAnimation(float deltaTime)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 418 |
| `NeckBoneIndex` | `HeadLookIKConfig` | `int NeckBoneIndex` | `YamaEngine/Animation/IKSolverSystem.cs` | 1090 |
| `NestedStateMachine` | `AnimStateReal` | `AnimStateMachineReal? NestedStateMachine` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 424 |
| `NewGuid` | `LevelSequence` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Animation/SequencerSystem.cs` | 859 |
| `NewGuid` | `MovieRenderJob` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 277 |
| `NextSection` | `MontageSection` | `string NextSection` | `YamaEngine/Animation/AnimMontageSystem.cs` | 44 |
| `NextStateName` | `AnimationStateMachine` | `string NextStateName` | `YamaEngine/Animation/AnimationStateMachine.cs` | 332 |
| `NextStateName` | `AnimatorController` | `string NextStateName` | `YamaEngine/Animation/AnimationStateMachine.cs` | 700 |
| `Node` | `AnimStateReal` | `BlendNode? Node` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 419 |
| `Node` | `BlendEntry` | `BlendNode? Node` | `YamaEngine/Animation/BlendTreeReal.cs` | 201 |
| `Node` | `BlendEntry2D` | `BlendNode? Node` | `YamaEngine/Animation/BlendTreeReal.cs` | 332 |
| `Node` | `BlendLayer` | `BlendNode? Node` | `YamaEngine/Animation/BlendTreeReal.cs` | 832 |
| `NodeCache` | `AnimGraphContext` | `Dictionary<int, SkeletonPose?> NodeCache` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 80 |
| `NodeId` | `AnimGraphPin` | `int NodeId` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 152 |
| `NodeName` | `AnimNodeBase` | `string NodeName` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 189 |
| `NodeScript` | `AnimInstance` | `AnimNodeScript NodeScript` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 362 |
| `NodeType` | `AnimGraphNodeReal` | `AnimGraphNodeRealType NodeType` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 182 |
| `NodeType` | `BlendNode` | `BlendNodeType NodeType` | `YamaEngine/Animation/BlendTreeReal.cs` | 67 |
| `Nodes` | `AnimGraphInstance` | `Dictionary<int, AnimGraphNodeReal> Nodes` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1095 |
| `Normalize` | `BoneWeight` | `void Normalize()` | `YamaEngine/Animation/AnimationCore.cs` | 11 |
| `NormalizeToTPose` | `Retargeter` | `SkeletonPose NormalizeToTPose()` | `YamaEngine/Animation/AnimationRetargeting.cs` | 290 |
| `NormalizedTime` | `AnimState` | `float NormalizedTime` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 98 |
| `NormalizedTime` | `AnimationState` | `float NormalizedTime` | `YamaEngine/Animation/AnimationStateMachine.cs` | 260 |
| `NormalizedTime` | `MontageInstance` | `float NormalizedTime` | `YamaEngine/Animation/AnimMontageSystem.cs` | 342 |
| `NormalizedTime` | `SyncGroupNode` | `float NormalizedTime` | `YamaEngine/Animation/BlendTreeReal.cs` | 1132 |
| `Notifies` | `AnimState` | `List<AnimNotify> Notifies = new List<AnimNotify>()` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 69 |
| `NotifyName` | `BranchPoint` | `string NotifyName` | `YamaEngine/Animation/AnimMontageSystem.cs` | 116 |
| `ObjectParameter` | `AnimationEvent` | `object? ObjectParameter` | `YamaEngine/Animation/AnimationClip.cs` | 60 |
| `OnAnimationError` | `EcsAnimationBridge` | `event Action<int, string>? OnAnimationError` | `YamaEngine/Animation/EcsAnimationBridge.cs` | 48 |
| `OnBranchPoint` | `MontageInstance` | `Action<MontageInstance, BranchPoint>? OnBranchPoint` | `YamaEngine/Animation/AnimMontageSystem.cs` | 378 |
| `OnCancel` | `BaseTween` | `Action? OnCancel` | `YamaEngine/Animation/TweenEngine.cs` | 247 |
| `OnComplete` | `BaseTween` | `Action? OnComplete` | `YamaEngine/Animation/TweenEngine.cs` | 245 |
| `OnEnter` | `AnimStateReal` | `Action? OnEnter` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 430 |
| `OnEvaluate` | `AnimApplyAdditiveNode` | `override void OnEvaluate(AnimPoseOutput output)` | `YamaEngine/Animation/AnimPoseNode.cs` | 405 |
| `OnEvaluate` | `AnimBlendByBoolNode` | `override void OnEvaluate(AnimPoseOutput output)` | `YamaEngine/Animation/AnimBlendNode.cs` | 171 |
| `OnEvaluate` | `AnimBlendByEnumNode` | `override void OnEvaluate(AnimPoseOutput output)` | `YamaEngine/Animation/AnimBlendNode.cs` | 296 |
| `OnEvaluate` | `AnimBlendByIntNode` | `override void OnEvaluate(AnimPoseOutput output)` | `YamaEngine/Animation/AnimBlendNode.cs` | 413 |
| `OnEvaluate` | `AnimBlendSpaceNode` | `override void OnEvaluate(AnimPoseOutput output)` | `YamaEngine/Animation/AnimBlendNode.cs` | 81 |
| `OnEvaluate` | `AnimCopyBoneNode` | `override void OnEvaluate(AnimPoseOutput output)` | `YamaEngine/Animation/AnimPoseNode.cs` | 628 |
| `OnEvaluate` | `AnimIKNode` | `override void OnEvaluate(AnimPoseOutput output)` | `YamaEngine/Animation/AnimPoseNode.cs` | 735 |
| `OnEvaluate` | `AnimLayeredBoneBlendNode` | `override void OnEvaluate(AnimPoseOutput output)` | `YamaEngine/Animation/AnimBlendNode.cs` | 514 |
| `OnEvaluate` | `AnimModifyBoneNode` | `override void OnEvaluate(AnimPoseOutput output)` | `YamaEngine/Animation/AnimPoseNode.cs` | 526 |
| `OnEvaluate` | `AnimNodeBase` | `abstract void OnEvaluate(AnimPoseOutput output)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 216 |
| `OnEvaluate` | `AnimPoseBlendNode` | `override void OnEvaluate(AnimPoseOutput output)` | `YamaEngine/Animation/AnimPoseNode.cs` | 188 |
| `OnEvaluate` | `AnimRootMotionNode` | `override void OnEvaluate(AnimPoseOutput output)` | `YamaEngine/Animation/AnimPoseNode.cs` | 1004 |
| `OnEvaluate` | `AnimSequencePlayerNode` | `override void OnEvaluate(AnimPoseOutput output)` | `YamaEngine/Animation/AnimPoseNode.cs` | 94 |
| `OnEvaluate` | `AnimSlotNode` | `override void OnEvaluate(AnimPoseOutput output)` | `YamaEngine/Animation/AnimPoseNode.cs` | 322 |
| `OnEvaluate` | `AnimStateMachineNode` | `override void OnEvaluate(AnimPoseOutput output)` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 599 |
| `OnEvent` | `SequencerEvent` | `event Action<SequencerEvent>? OnEvent` | `YamaEngine/Animation/SequencerSystem.cs` | 465 |
| `OnExit` | `AnimStateReal` | `Action? OnExit` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 431 |
| `OnFinished` | `MontageInstance` | `Action<MontageInstance>? OnFinished` | `YamaEngine/Animation/AnimMontageSystem.cs` | 369 |
| `OnFinished` | `SequencerPlayer` | `event Action? OnFinished` | `YamaEngine/Animation/SequencerSystem.cs` | 924 |
| `OnFrameRendered` | `MoviePipeline` | `event Action<MovieRenderJob, int, MovieRenderPassType, float>? OnFrameRendered` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1173 |
| `OnInitialize` | `AnimApplyAdditiveNode` | `override void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimPoseNode.cs` | 392 |
| `OnInitialize` | `AnimBlendByBoolNode` | `override void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimBlendNode.cs` | 140 |
| `OnInitialize` | `AnimBlendByEnumNode` | `override void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimBlendNode.cs` | 267 |
| `OnInitialize` | `AnimBlendByIntNode` | `override void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimBlendNode.cs` | 384 |
| `OnInitialize` | `AnimBlendSpaceNode` | `override void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimBlendNode.cs` | 60 |
| `OnInitialize` | `AnimCopyBoneNode` | `override void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimPoseNode.cs` | 616 |
| `OnInitialize` | `AnimIKNode` | `override void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimPoseNode.cs` | 715 |
| `OnInitialize` | `AnimLayeredBoneBlendNode` | `override void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimBlendNode.cs` | 482 |
| `OnInitialize` | `AnimModifyBoneNode` | `override void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimPoseNode.cs` | 514 |
| `OnInitialize` | `AnimNodeBase` | `virtual void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 210 |
| `OnInitialize` | `AnimPoseBlendNode` | `override void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimPoseNode.cs` | 176 |
| `OnInitialize` | `AnimRootMotionNode` | `override void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimPoseNode.cs` | 991 |
| `OnInitialize` | `AnimSequencePlayerNode` | `override void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimPoseNode.cs` | 67 |
| `OnInitialize` | `AnimSlotNode` | `override void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimPoseNode.cs` | 312 |
| `OnInitialize` | `AnimStateMachineNode` | `override void OnInitialize(Skeleton skeleton)` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 534 |
| `OnInterrupted` | `MontageInstance` | `Action<MontageInstance>? OnInterrupted` | `YamaEngine/Animation/AnimMontageSystem.cs` | 372 |
| `OnJobCompleted` | `MoviePipeline` | `event Action<MovieRenderJob>? OnJobCompleted` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1175 |
| `OnJobFailed` | `MoviePipeline` | `event Action<MovieRenderJob, string>? OnJobFailed` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1177 |
| `OnJobStateChanged` | `MovieRenderQueue` | `event Action<MovieRenderJob>? OnJobStateChanged` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1491 |
| `OnRenderFrame` | `MovieRenderer` | `Action<int, int>? OnRenderFrame` | `YamaEngine/Animation/SequencerSystem.cs` | 1101 |
| `OnRenderPass` | `MoviePipeline` | `Func<RenderPassRequest, RHITexture?>? OnRenderPass` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1170 |
| `OnRenderPass` | `MovieRenderQueueSystem` | `Func<RenderPassRequest, RHITexture?>? OnRenderPass` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1699 |
| `OnReset` | `AnimApplyAdditiveNode` | `override void OnReset()` | `YamaEngine/Animation/AnimPoseNode.cs` | 442 |
| `OnReset` | `AnimBlendByBoolNode` | `override void OnReset()` | `YamaEngine/Animation/AnimBlendNode.cs` | 207 |
| `OnReset` | `AnimBlendByEnumNode` | `override void OnReset()` | `YamaEngine/Animation/AnimBlendNode.cs` | 325 |
| `OnReset` | `AnimBlendByIntNode` | `override void OnReset()` | `YamaEngine/Animation/AnimBlendNode.cs` | 433 |
| `OnReset` | `AnimBlendSpaceNode` | `override void OnReset()` | `YamaEngine/Animation/AnimBlendNode.cs` | 102 |
| `OnReset` | `AnimCopyBoneNode` | `override void OnReset()` | `YamaEngine/Animation/AnimPoseNode.cs` | 642 |
| `OnReset` | `AnimIKNode` | `override void OnReset()` | `YamaEngine/Animation/AnimPoseNode.cs` | 886 |
| `OnReset` | `AnimLayeredBoneBlendNode` | `override void OnReset()` | `YamaEngine/Animation/AnimBlendNode.cs` | 533 |
| `OnReset` | `AnimModifyBoneNode` | `override void OnReset()` | `YamaEngine/Animation/AnimPoseNode.cs` | 574 |
| `OnReset` | `AnimNodeBase` | `virtual void OnReset()` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 219 |
| `OnReset` | `AnimPoseBlendNode` | `override void OnReset()` | `YamaEngine/Animation/AnimPoseNode.cs` | 276 |
| `OnReset` | `AnimRootMotionNode` | `override void OnReset()` | `YamaEngine/Animation/AnimPoseNode.cs` | 1041 |
| `OnReset` | `AnimSequencePlayerNode` | `override void OnReset()` | `YamaEngine/Animation/AnimPoseNode.cs` | 109 |
| `OnReset` | `AnimSlotNode` | `override void OnReset()` | `YamaEngine/Animation/AnimPoseNode.cs` | 357 |
| `OnReset` | `AnimStateMachineNode` | `override void OnReset()` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 686 |
| `OnSectionEnd` | `MontageInstance` | `Action<MontageInstance, string>? OnSectionEnd` | `YamaEngine/Animation/AnimMontageSystem.cs` | 375 |
| `OnStart` | `BaseTween` | `Action? OnStart` | `YamaEngine/Animation/TweenEngine.cs` | 246 |
| `OnStateExit` | `AnimStateMachine` | `event Action<string, string>? OnStateEnter, OnStateExit` | `YamaEngine/Animation/AnimationCore.cs` | 159 |
| `OnTimeChanged` | `SequencerPlayer` | `event Action<float>? OnTimeChanged` | `YamaEngine/Animation/SequencerSystem.cs` | 922 |
| `OnTrigger` | `BranchPoint` | `Action<MontageInstance>? OnTrigger` | `YamaEngine/Animation/AnimMontageSystem.cs` | 122 |
| `OnUpdate` | `AnimApplyAdditiveNode` | `override void OnUpdate(float deltaTime)` | `YamaEngine/Animation/AnimPoseNode.cs` | 399 |
| `OnUpdate` | `AnimBlendByBoolNode` | `override void OnUpdate(float deltaTime)` | `YamaEngine/Animation/AnimBlendNode.cs` | 147 |
| `OnUpdate` | `AnimBlendByEnumNode` | `override void OnUpdate(float deltaTime)` | `YamaEngine/Animation/AnimBlendNode.cs` | 274 |
| `OnUpdate` | `AnimBlendByIntNode` | `override void OnUpdate(float deltaTime)` | `YamaEngine/Animation/AnimBlendNode.cs` | 391 |
| `OnUpdate` | `AnimBlendSpaceNode` | `override void OnUpdate(float deltaTime)` | `YamaEngine/Animation/AnimBlendNode.cs` | 66 |
| `OnUpdate` | `AnimCopyBoneNode` | `override void OnUpdate(float deltaTime)` | `YamaEngine/Animation/AnimPoseNode.cs` | 623 |
| `OnUpdate` | `AnimIKNode` | `override void OnUpdate(float deltaTime)` | `YamaEngine/Animation/AnimPoseNode.cs` | 730 |
| `OnUpdate` | `AnimLayeredBoneBlendNode` | `override void OnUpdate(float deltaTime)` | `YamaEngine/Animation/AnimBlendNode.cs` | 490 |
| `OnUpdate` | `AnimModifyBoneNode` | `override void OnUpdate(float deltaTime)` | `YamaEngine/Animation/AnimPoseNode.cs` | 521 |
| `OnUpdate` | `AnimNodeBase` | `virtual void OnUpdate(float deltaTime)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 213 |
| `OnUpdate` | `AnimPoseBlendNode` | `override void OnUpdate(float deltaTime)` | `YamaEngine/Animation/AnimPoseNode.cs` | 182 |
| `OnUpdate` | `AnimRootMotionNode` | `override void OnUpdate(float deltaTime)` | `YamaEngine/Animation/AnimPoseNode.cs` | 999 |
| `OnUpdate` | `AnimSequencePlayerNode` | `override void OnUpdate(float deltaTime)` | `YamaEngine/Animation/AnimPoseNode.cs` | 73 |
| `OnUpdate` | `AnimSlotNode` | `override void OnUpdate(float deltaTime)` | `YamaEngine/Animation/AnimPoseNode.cs` | 317 |
| `OnUpdate` | `AnimStateMachineNode` | `override void OnUpdate(float deltaTime)` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 560 |
| `OnUpdate` | `AnimStateReal` | `Action<float>? OnUpdate` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 432 |
| `OnUpdate` | `FloatTween` | `Action<float>? OnUpdate` | `YamaEngine/Animation/TweenEngine.cs` | 300 |
| `OnUpdate` | `Vector2Tween` | `Action<System.Numerics.Vector2>? OnUpdate` | `YamaEngine/Animation/TweenEngine.cs` | 314 |
| `OnUpdate` | `Vector3Tween` | `Action<System.Numerics.Vector3>? OnUpdate` | `YamaEngine/Animation/TweenEngine.cs` | 330 |
| `OnUpdate` | `Vector4Tween` | `Action<System.Numerics.Vector4>? OnUpdate` | `YamaEngine/Animation/TweenEngine.cs` | 346 |
| `OnUpdateWorld` | `MoviePipeline` | `Action<float>? OnUpdateWorld` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1179 |
| `OnUpdateWorld` | `MovieRenderQueueSystem` | `Action<float>? OnUpdateWorld` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1701 |
| `Operator` | `TransitionCondition` | `ConditionOperator Operator` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 122 |
| `OriginalRotationKeys` | `AnimationCompressionStats` | `int OriginalRotationKeys` | `YamaEngine/Animation/AnimationSystem.cs` | 772 |
| `OriginalScaleKeys` | `AnimationCompressionStats` | `int OriginalScaleKeys` | `YamaEngine/Animation/AnimationSystem.cs` | 773 |
| `OriginalTranslationKeys` | `AnimationCompressionStats` | `int OriginalTranslationKeys` | `YamaEngine/Animation/AnimationSystem.cs` | 771 |
| `OutTangent` | `FloatKey` | `Vector2 OutTangent` | `YamaEngine/Animation/SequencerSystem.cs` | 129 |
| `OutTangent` | `Vector3Key` | `Vector3 OutTangent` | `YamaEngine/Animation/SequencerSystem.cs` | 146 |
| `OutputDirectory` | `MovieRenderSettings` | `string OutputDirectory = "MovieRenderOutput"` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 217 |
| `OutputDirectory` | `MovieRenderer` | `string OutputDirectory = "MovieFrames"` | `YamaEngine/Animation/SequencerSystem.cs` | 1086 |
| `OutputFormat` | `MovieRenderSettings` | `MovieOutputFormat OutputFormat = MovieOutputFormat.ImageSequence` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 207 |
| `OutputGraphNode` | `OutputGraphNode` | `OutputGraphNode()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1065 |
| `OutputNode` | `AnimNode` | `AnimNode? OutputNode` | `YamaEngine/Animation/AnimationNodeScript.cs` | 17 |
| `OutputNodeId` | `AnimGraphInstance` | `int OutputNodeId` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1098 |
| `OutputPath` | `MovieRenderJob` | `string OutputPath` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 337 |
| `OutputPin` | `AnimGraphNodeReal` | `AnimGraphPin OutputPin` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 188 |
| `OutputPose` | `AnimNodeBase` | `AnimPoseOutput OutputPose` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 204 |
| `OverallProgress` | `MovieRenderJob` | `float OverallProgress` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 321 |
| `OverwriteExisting` | `MovieRenderSettings` | `bool OverwriteExisting = true` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 227 |
| `Owner` | `AnimationInstance` | `SceneObject Owner` | `YamaEngine/Animation/AnimationRuntime.cs` | 22 |
| `OwnerRef` | `AnimInstance` | `WeakReference<object>? OwnerRef` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 371 |
| `ParallelStates` | `AnimStateMachineReal` | `List<ParallelStateEntry> ParallelStates` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 569 |
| `Parameter` | `AnimBlueprintConditionData` | `string Parameter` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 109 |
| `Parameter` | `AnimatorCondition` | `string Parameter` | `YamaEngine/Animation/AnimationStateMachine.cs` | 82 |
| `ParameterName` | `BlendEntry` | `string ParameterName` | `YamaEngine/Animation/BlendTreeReal.cs` | 206 |
| `ParameterName` | `BlendSpace1DGraphNode` | `string ParameterName` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 296 |
| `ParameterName` | `TransitionCondition` | `string ParameterName` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 121 |
| `ParameterValueX` | `BlendTree` | `float ParameterValueX` | `YamaEngine/Animation/BlendTree.cs` | 81 |
| `ParameterValueY` | `BlendTree` | `float ParameterValueY` | `YamaEngine/Animation/BlendTree.cs` | 82 |
| `ParameterX` | `AnimBlueprintBlendTreeData` | `string ParameterX` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 67 |
| `ParameterX` | `BlendEntry2D` | `string ParameterX` | `YamaEngine/Animation/BlendTreeReal.cs` | 337 |
| `ParameterX` | `BlendSpace2DGraphNode` | `string ParameterX` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 339 |
| `ParameterY` | `AnimBlueprintBlendTreeData` | `string ParameterY` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 68 |
| `ParameterY` | `BlendEntry2D` | `string ParameterY` | `YamaEngine/Animation/BlendTreeReal.cs` | 338 |
| `ParameterY` | `BlendSpace2DGraphNode` | `string ParameterY` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 340 |
| `Parameters` | `AnimGraphContext` | `Dictionary<string, float> Parameters` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 74 |
| `Parameters` | `AnimGraphInstance` | `Dictionary<string, float> Parameters` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1104 |
| `Parameters` | `AnimNodeScriptEventAction` | `Dictionary<string, string> Parameters` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 334 |
| `Parameters` | `AnimStateMachineReal` | `Dictionary<string, AnimParameter> Parameters` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 559 |
| `Parameters` | `AnimationBlueprintAsset` | `List<AnimBlueprintParameterData> Parameters` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 150 |
| `Parameters` | `AnimationStateMachine` | `Dictionary<string, AnimatorParameter> Parameters` | `YamaEngine/Animation/AnimationStateMachine.cs` | 327 |
| `Parameters` | `AnimatorController` | `Dictionary<string, AnimatorParameter> Parameters` | `YamaEngine/Animation/AnimationStateMachine.cs` | 687 |
| `Parameters` | `BlendContext` | `Dictionary<string, float> Parameters` | `YamaEngine/Animation/BlendTreeReal.cs` | 26 |
| `ParentIndex` | `Bone` | `int ParentIndex` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 279 |
| `ParentIndices` | `RigPose` | `float[] BoneLengths; public int[] ParentIndices` | `YamaEngine/Animation/AnimationCore.cs` | 17 |
| `ParticleSystem` | `ParticleTrack` | `GPUParticleSystem? ParticleSystem` | `YamaEngine/Animation/SequencerSystem.cs` | 737 |
| `Particles` | `SequencerSystem` | `GPUParticleSystem? Particles` | `YamaEngine/Animation/SequencerSystem.cs` | 1410 |
| `PassType` | `CapturedFrame` | `MovieRenderPassType PassType` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 367 |
| `PassType` | `RenderPassRequest` | `MovieRenderPassType PassType` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1138 |
| `PastCount` | `TrajectoryPoint` | `int PastCount` | `YamaEngine/Animation/MotionMatchingReal.cs` | 44 |
| `PastFrames` | `MotionMatchConfig` | `int PastFrames` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 229 |
| `PathTracerMaxBounces` | `MovieQualitySettings` | `int PathTracerMaxBounces = 8` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 162 |
| `PathTracerSamples` | `MovieQualitySettings` | `int PathTracerSamples = 0` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 160 |
| `Pause` | `EcsAnimationBridge` | `void Pause(int entityId)` | `YamaEngine/Animation/EcsAnimationBridge.cs` | 355 |
| `Pause` | `MovieRenderQueue` | `void Pause()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1567 |
| `Pause` | `MovieRenderQueueSystem` | `void Pause()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1743 |
| `Pause` | `SequencerPlayer` | `void Pause()` | `YamaEngine/Animation/SequencerSystem.cs` | 937 |
| `Paused` | `BaseTween` | `bool Paused` | `YamaEngine/Animation/TweenEngine.cs` | 238 |
| `Play` | `AnimStateMachineNode` | `void Play(string stateName, float time = 0f)` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 509 |
| `Play` | `AnimationStateMachine` | `void Play(string stateName, float time = 0f)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 477 |
| `Play` | `Animator` | `void Play(string stateName)` | `YamaEngine/Animation/AnimationSystem.cs` | 74 |
| `Play` | `AnimatorController` | `void Play(string stateName, int layerIndex = 0)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 789 |
| `Play` | `EcsAnimationBridge` | `void Play(int entityId, string stateName)` | `YamaEngine/Animation/EcsAnimationBridge.cs` | 345 |
| `Play` | `SequencerPlayer` | `void Play()` | `YamaEngine/Animation/SequencerSystem.cs` | 929 |
| `PlayAnimation` | `AnimationRuntime` | `void PlayAnimation(SceneObject owner, Skeleton skeleton, AnimationClip clip, string stateName = "Default")` | `YamaEngine/Animation/AnimationRuntime.cs` | 98 |
| `PlayRate` | `AnimBlendSpaceNode` | `float PlayRate` | `YamaEngine/Animation/AnimBlendNode.cs` | 41 |
| `PlayRate` | `AnimSequencePlayerNode` | `float PlayRate` | `YamaEngine/Animation/AnimPoseNode.cs` | 38 |
| `PlayRate` | `AnimState` | `float PlayRate` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 84 |
| `PlayRate` | `MontageInstance` | `float PlayRate` | `YamaEngine/Animation/AnimMontageSystem.cs` | 325 |
| `PlayRate` | `MontageSegment` | `float PlayRate` | `YamaEngine/Animation/AnimMontageSystem.cs` | 85 |
| `PlayRate` | `MotionClip` | `float PlayRate` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 308 |
| `PlaybackRate` | `AnimationTrack` | `float PlaybackRate = 1f` | `YamaEngine/Animation/SequencerSystem.cs` | 662 |
| `PlaybackRate` | `SequencerPlayer` | `float PlaybackRate = 1f` | `YamaEngine/Animation/SequencerSystem.cs` | 912 |
| `PlaybackSpeed` | `AnimStateReal` | `float PlaybackSpeed` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 436 |
| `PlaybackSpeed` | `AnimatorComponent` | `float PlaybackSpeed = 1f` | `YamaEngine/Animation/AnimationSystem.cs` | 536 |
| `PlaybackSpeed` | `ClipGraphNode` | `float PlaybackSpeed` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 243 |
| `PlaybackSpeed` | `ClipNode` | `float PlaybackSpeed` | `YamaEngine/Animation/BlendTreeReal.cs` | 131 |
| `PlaybackSpeed` | `SyncGroupNode` | `float PlaybackSpeed` | `YamaEngine/Animation/BlendTreeReal.cs` | 1133 |
| `PlaybackTime` | `BlendEntry` | `float PlaybackTime` | `YamaEngine/Animation/BlendTreeReal.cs` | 208 |
| `PlaybackTime` | `BlendEntry2D` | `float PlaybackTime` | `YamaEngine/Animation/BlendTreeReal.cs` | 340 |
| `PointCount` | `TrajectoryFeatures` | `int PointCount` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 41 |
| `Points` | `TrajectoryPoint` | `List<TrajectoryPoint> Points` | `YamaEngine/Animation/MotionMatchingReal.cs` | 41 |
| `PoleTarget` | `LimbIKSolver` | `Vector3 PoleTarget` | `YamaEngine/Animation/IKSolverReal.cs` | 856 |
| `PoleTarget` | `TwoBoneIKSolverReal` | `Vector3 PoleTarget` | `YamaEngine/Animation/IKSolverReal.cs` | 69 |
| `PoleTargets` | `FABRIKSolverReal` | `List<Vector3> PoleTargets` | `YamaEngine/Animation/IKSolverReal.cs` | 410 |
| `PoleVectorPosition` | `AnimIKNode` | `Vector3 PoleVectorPosition` | `YamaEngine/Animation/AnimPoseNode.cs` | 691 |
| `PollEvents` | `AnimationClip` | `List<AnimationEvent> PollEvents(float previousTime, float currentTime)` | `YamaEngine/Animation/AnimationClip.cs` | 310 |
| `Pose` | `AnimLayerBlendInfo` | `AnimNodeBase? Pose` | `YamaEngine/Animation/AnimBlendNode.cs` | 607 |
| `Pose` | `FeatureSet` | `PoseFeatures Pose` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 111 |
| `Pose` | `MotionMatchingFrame` | `SkeletonPose Pose` | `YamaEngine/Animation/MotionMatchingReal.cs` | 416 |
| `PoseAsset` | `PoseAsset` | `PoseAsset(Skeleton skeleton)` | `YamaEngine/Animation/PoseAssetSystem.cs` | 66 |
| `PoseBoneWeights` | `FeatureWeights` | `float[] PoseBoneWeights` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 181 |
| `PoseChannels` | `AnimBlendByEnumNode` | `Dictionary<int, AnimNodeBase> PoseChannels` | `YamaEngine/Animation/AnimBlendNode.cs` | 243 |
| `PoseChannels` | `AnimBlendByIntNode` | `Dictionary<int, AnimNodeBase> PoseChannels` | `YamaEngine/Animation/AnimBlendNode.cs` | 360 |
| `PoseEntry` | `PoseEntry` | `PoseEntry(string name, int boneCount)` | `YamaEngine/Animation/PoseAssetSystem.cs` | 38 |
| `PoseFeatures` | `PoseFeatures` | `PoseFeatures(int boneCount)` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 77 |
| `PosePostProcess` | `AnimationRuntime` | `event Action<AnimationInstance>? PosePostProcess` | `YamaEngine/Animation/AnimationRuntime.cs` | 135 |
| `PoseSnapshotGraphNode` | `PoseSnapshotGraphNode` | `PoseSnapshotGraphNode()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1002 |
| `PoseWeight` | `FeatureWeights` | `float PoseWeight` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 172 |
| `Poses` | `PoseAsset` | `List<PoseEntry> Poses` | `YamaEngine/Animation/PoseAssetSystem.cs` | 64 |
| `Position` | `BlendEntry` | `float Position` | `YamaEngine/Animation/BlendTreeReal.cs` | 202 |
| `Position` | `BlendEntry2D` | `Vector2 Position` | `YamaEngine/Animation/BlendTreeReal.cs` | 333 |
| `Position` | `BonePose` | `Vector3 Position` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 126 |
| `Position` | `IKJoint` | `Vector3 Position` | `YamaEngine/Animation/IKSolverSystem.cs` | 73 |
| `Position` | `TrajectoryPoint` | `Vector3 Position` | `YamaEngine/Animation/MotionMatchingReal.cs` | 34 |
| `Position2D` | `BlendTreeChild` | `Vector2 Position2D` | `YamaEngine/Animation/BlendTree.cs` | 38 |
| `PositionAdjust` | `BoneMapping` | `float RotationAdjust, PositionAdjust` | `YamaEngine/Animation/AnimationNodeScript.cs` | 169 |
| `PositionDelta` | `BoneTransformEntry` | `Vector3 PositionDelta` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 631 |
| `PositionDelta` | `RootMotionData` | `Vector3 PositionDelta` | `YamaEngine/Animation/AnimationRetargeting.cs` | 152 |
| `PositionInterpolation` | `BoneTrack` | `InterpolationMode PositionInterpolation` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1111 |
| `PositionKeys` | `BoneTrack` | `List<Vector3Keyframe> PositionKeys` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1107 |
| `PositionWeight` | `LimbIKSolver` | `float PositionWeight` | `YamaEngine/Animation/IKSolverReal.cs` | 859 |
| `Positions` | `IKResult` | `Vector3[] Positions` | `YamaEngine/Animation/IKSolverReal.cs` | 28 |
| `Positions` | `TrajectoryFeatures` | `Vector3[] Positions` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 48 |
| `PredictionFrames` | `MotionMatchConfig` | `int PredictionFrames` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 226 |
| `PredictionTime` | `MotionMatchConfig` | `float PredictionTime` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 223 |
| `PreserveEndKeys` | `AnimationCompressionSettings` | `bool PreserveEndKeys` | `YamaEngine/Animation/AnimationSystem.cs` | 763 |
| `PreserveFootContact` | `RetargetingSettings` | `bool PreserveFootContact` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 77 |
| `PreserveRotations` | `RetargetingSettings` | `bool PreserveRotations` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 83 |
| `PreserveScale` | `RetargetingSettings` | `bool PreserveScale` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 89 |
| `PreviousCameraEntityId` | `CameraCut` | `int PreviousCameraEntityId = -1` | `YamaEngine/Animation/SequencerSystem.cs` | 529 |
| `PreviousCost` | `MotionMatchState` | `float PreviousCost` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 838 |
| `PreviousPositions` | `InertializationData` | `Vector3[] PreviousPositions` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 902 |
| `PreviousRotations` | `InertializationData` | `Quaternion[] PreviousRotations` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 903 |
| `PreviousState` | `AnimStateMachineNode` | `AnimState? PreviousState` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 455 |
| `PreviousStateIndex` | `AnimStateMachineReal` | `int PreviousStateIndex` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 563 |
| `PreviousStateName` | `AnimStateMachineNode` | `string PreviousStateName` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 438 |
| `Priority` | `HeadLookIKConfig` | `int Priority` | `YamaEngine/Animation/IKSolverSystem.cs` | 1149 |
| `Priority` | `MotionClip` | `float Priority` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 314 |
| `Priority` | `MovieRenderJob` | `int Priority = 0` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 293 |
| `Progress` | `InertialBlend` | `float Progress` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 280 |
| `QuadIn` | `Easing` | `static float QuadIn(float t)` | `YamaEngine/Animation/TweenEngine.cs` | 175 |
| `QuadInOut` | `Easing` | `static float QuadInOut(float t)` | `YamaEngine/Animation/TweenEngine.cs` | 177 |
| `QuadOut` | `Easing` | `static float QuadOut(float t)` | `YamaEngine/Animation/TweenEngine.cs` | 176 |
| `QuatKey` | `QuatKey` | `QuatKey(float time, Quaternion value, SequencerInterpolation mode = SequencerInterpolation.Bezier)` | `YamaEngine/Animation/SequencerSystem.cs` | 163 |
| `QueryKNearest` | `FeatureKDTree` | `List<(int clip, int frame, float dist)> QueryKNearest(float[] query, int k)` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 446 |
| `QueryNearest` | `FeatureKDTree` | `(int clip, int frame, float dist) QueryNearest(float[] query)` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 429 |
| `Queue` | `MovieRenderQueueSystem` | `MovieRenderQueue? Queue` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1696 |
| `RagdollGraphNode` | `RagdollGraphNode` | `RagdollGraphNode()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 843 |
| `RaycastDistance` | `FootIKConfig` | `float RaycastDistance` | `YamaEngine/Animation/IKSolverSystem.cs` | 994 |
| `Read` | `AnimationClip` | `static AnimationClip Read(string path)` | `YamaEngine/Animation/AnimationClip.cs` | 360 |
| `RecalculateDuration` | `AnimationClipReal` | `void RecalculateDuration()` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1247 |
| `RecalculateLength` | `AnimationClip` | `void RecalculateLength()` | `YamaEngine/Animation/AnimationClip.cs` | 221 |
| `Recommended` | `FeatureWeights` | `static FeatureWeights Recommended` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 192 |
| `RecomputeLength` | `IKJointChain` | `void RecomputeLength()` | `YamaEngine/Animation/IKSolverSystem.cs` | 148 |
| `Record` | `AnimStateHistory` | `void Record(string stateName, float timeSeconds)` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 228 |
| `RegisterAnimator` | `AnimationSystem` | `void RegisterAnimator(Animator animator)` | `YamaEngine/Animation/AnimationSystem.cs` | 649 |
| `RegisterBlueprint` | `EcsAnimationBridge` | `void RegisterBlueprint(AnimationBlueprintAsset asset)` | `YamaEngine/Animation/EcsAnimationBridge.cs` | 326 |
| `RegisterClip` | `EcsAnimationBridge` | `void RegisterClip(Guid id, AnimationClip clip)` | `YamaEngine/Animation/EcsAnimationBridge.cs` | 319 |
| `RegisterRenderCallback` | `MovieRenderQueueSystem` | `void RegisterRenderCallback(Func<RenderPassRequest, RHITexture?> onRenderPass)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1714 |
| `RegisterSequence` | `SequencerSystem` | `void RegisterSequence(LevelSequence seq)` | `YamaEngine/Animation/SequencerSystem.cs` | 1413 |
| `RegisterSkeleton` | `EcsAnimationBridge` | `void RegisterSkeleton(Guid id, Skeleton skeleton)` | `YamaEngine/Animation/EcsAnimationBridge.cs` | 312 |
| `RegisterTransform` | `SequenceRecorder` | `void RegisterTransform(EntityComponentSystem ecs, int entityId, TransformTrack track)` | `YamaEngine/Animation/SequencerSystem.cs` | 1032 |
| `RegisterWorldUpdate` | `MovieRenderQueueSystem` | `void RegisterWorldUpdate(Action<float> onUpdateWorld)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1721 |
| `ReleaseClip` | `AnimationSystem` | `void ReleaseClip(AnimationClip clip)` | `YamaEngine/Animation/AnimationSystem.cs` | 676 |
| `RemainingBlendTime` | `MotionMatchingSolver` | `float RemainingBlendTime` | `YamaEngine/Animation/MotionMatchingReal.cs` | 829 |
| `RemoveInstance` | `InstanceData` | `void RemoveInstance(InstanceData inst)` | `YamaEngine/Animation/AnimationNodeScript.cs` | 95 |
| `RemoveInstance` | `MontageSyncGroup` | `void RemoveInstance(MontageInstance instance)` | `YamaEngine/Animation/AnimMontageSystem.cs` | 260 |
| `RemoveKeyAt` | `FloatCurve` | `bool RemoveKeyAt(float time, float epsilon = 1e-4f)` | `YamaEngine/Animation/SequencerSystem.cs` | 192 |
| `RemovePlayer` | `SequencerSystem` | `void RemovePlayer(SequencerPlayer player)` | `YamaEngine/Animation/SequencerSystem.cs` | 1447 |
| `Render` | `MovieRenderer` | `void Render(SequencerPlayer player)` | `YamaEngine/Animation/SequencerSystem.cs` | 1109 |
| `RenderProgress` | `MovieRenderJob` | `float RenderProgress` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 317 |
| `Reset` | `AdditiveBlendGraphNode` | `override void Reset()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 506 |
| `Reset` | `AdditiveBlendNode` | `override void Reset()` | `YamaEngine/Animation/BlendTreeReal.cs` | 1098 |
| `Reset` | `AnimGraphEvaluator` | `void Reset()` | `YamaEngine/Animation/AnimGraphEvaluator.cs` | 115 |
| `Reset` | `AnimGraphInstance` | `void Reset()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1177 |
| `Reset` | `AnimGraphNodeReal` | `virtual void Reset()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 229 |
| `Reset` | `AnimStateMachineReal` | `void Reset()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 708 |
| `Reset` | `AnimStateReal` | `void Reset()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 496 |
| `Reset` | `AnimTransitionReal` | `void Reset()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 365 |
| `Reset` | `AnimationTrack` | `override void Reset()` | `YamaEngine/Animation/SequencerSystem.cs` | 693 |
| `Reset` | `AudioTrack` | `override void Reset()` | `YamaEngine/Animation/SequencerSystem.cs` | 639 |
| `Reset` | `BaseTween` | `virtual void Reset()` | `YamaEngine/Animation/TweenEngine.cs` | 282 |
| `Reset` | `BlendEntry` | `override void Reset()` | `YamaEngine/Animation/BlendTreeReal.cs` | 310 |
| `Reset` | `BlendEntry2D` | `override void Reset()` | `YamaEngine/Animation/BlendTreeReal.cs` | 733 |
| `Reset` | `BlendNode` | `virtual void Reset()` | `YamaEngine/Animation/BlendTreeReal.cs` | 81 |
| `Reset` | `BlendSpace1DGraphNode` | `override void Reset()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 322 |
| `Reset` | `BlendSpace2DGraphNode` | `override void Reset()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 367 |
| `Reset` | `BlendTreeRealMotion` | `void Reset()` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 391 |
| `Reset` | `CameraCut` | `override void Reset()` | `YamaEngine/Animation/SequencerSystem.cs` | 565 |
| `Reset` | `ClipGraphNode` | `override void Reset()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 279 |
| `Reset` | `ClipNode` | `override void Reset()` | `YamaEngine/Animation/BlendTreeReal.cs` | 180 |
| `Reset` | `IKGraphNode` | `override void Reset()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 610 |
| `Reset` | `InertialBlend` | `void Reset()` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 365 |
| `Reset` | `InertializationData` | `void Reset()` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 1269 |
| `Reset` | `LayeredBlendGraphNode` | `override void Reset()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 462 |
| `Reset` | `LayeredBlendNode` | `override void Reset()` | `YamaEngine/Animation/BlendTreeReal.cs` | 967 |
| `Reset` | `MovieRenderJob` | `void Reset()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 340 |
| `Reset` | `ParticleTrack` | `override void Reset()` | `YamaEngine/Animation/SequencerSystem.cs` | 771 |
| `Reset` | `PoseSnapshotGraphNode` | `override void Reset()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1047 |
| `Reset` | `RagdollGraphNode` | `override void Reset()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 968 |
| `Reset` | `SequencerEvent` | `override void Reset()` | `YamaEngine/Animation/SequencerSystem.cs` | 494 |
| `Reset` | `SequencerTrack` | `virtual void Reset()` | `YamaEngine/Animation/SequencerSystem.cs` | 384 |
| `Reset` | `SpringIKSolver` | `void Reset()` | `YamaEngine/Animation/IKSolverReal.cs` | 1131 |
| `Reset` | `StateMachineBlendNode` | `override void Reset()` | `YamaEngine/Animation/BlendTreeReal.cs` | 1300 |
| `Reset` | `StateMachineGraphNode` | `override void Reset()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 423 |
| `Reset` | `SubSequenceTrack` | `override void Reset()` | `YamaEngine/Animation/SequencerSystem.cs` | 845 |
| `Reset` | `SyncGroupNode` | `override void Reset()` | `YamaEngine/Animation/BlendTreeReal.cs` | 1254 |
| `ResetAll` | `AnimGraph` | `void ResetAll()` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 260 |
| `ResetAll` | `LevelSequence` | `void ResetAll()` | `YamaEngine/Animation/SequencerSystem.cs` | 889 |
| `ResetEvents` | `AnimationClip` | `void ResetEvents()` | `YamaEngine/Animation/AnimationClip.cs` | 298 |
| `ResetPlayback` | `AnimState` | `void ResetPlayback()` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 132 |
| `ResetRootMotion` | `AnimInstance` | `void ResetRootMotion()` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 588 |
| `ResetRootMotion` | `Animator` | `void ResetRootMotion()` | `YamaEngine/Animation/AnimationSystem.cs` | 220 |
| `ResetRootMotion` | `AnimatorController` | `void ResetRootMotion()` | `YamaEngine/Animation/AnimationStateMachine.cs` | 876 |
| `ResetRootMotion` | `Retargeter` | `void ResetRootMotion()` | `YamaEngine/Animation/AnimationRetargeting.cs` | 278 |
| `ResetTrigger` | `AnimationStateMachine` | `void ResetTrigger(string name)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 458 |
| `ResetTrigger` | `AnimatorController` | `void ResetTrigger(string name)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 774 |
| `ResetTrigger` | `AnimatorParameter` | `void ResetTrigger()` | `YamaEngine/Animation/AnimationStateMachine.cs` | 54 |
| `ResolveStateIndex` | `AnimStateMachineNode` | `int ResolveStateIndex(string name)` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 501 |
| `ResponsiveBlend` | `MotionMatchConfig` | `bool ResponsiveBlend` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 253 |
| `RestTransform` | `Bone` | `Transform RestTransform` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 280 |
| `Resume` | `MovieRenderQueue` | `void Resume()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1570 |
| `Resume` | `MovieRenderQueueSystem` | `void Resume()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1746 |
| `Resume` | `SequencerPlayer` | `void Resume()` | `YamaEngine/Animation/SequencerSystem.cs` | 940 |
| `RetainClip` | `AnimationSystem` | `void RetainClip(AnimationClip clip)` | `YamaEngine/Animation/AnimationSystem.cs` | 666 |
| `Retarget` | `AnimationRetargeter` | `static AnimationClipReal Retarget(` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 686 |
| `Retarget` | `AnimationRetargeter` | `static SkeletonPose Retarget(` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 702 |
| `Retarget` | `BoneMapping` | `RigPose Retarget(RigPose sourcePose, RigPose targetPose, Vector3 sourceVel, Vector3 targetVel)` | `YamaEngine/Animation/AnimationNodeScript.cs` | 178 |
| `RetargetClip` | `AnimationRetargeter` | `AnimationClipReal RetargetClip(` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 262 |
| `RetargetClip` | `Retargeter` | `AnimationClip RetargetClip(AnimationClip sourceClip, int samplesPerSecond = 30)` | `YamaEngine/Animation/AnimationRetargeting.cs` | 301 |
| `RetargetIKTarget` | `AnimationRetargeter` | `Vector3 RetargetIKTarget(Vector3 sourceIKTarget)` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 589 |
| `RetargetPose` | `AnimationRetargeter` | `SkeletonPose RetargetPose(` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 476 |
| `RetargetPose` | `Retargeter` | `SkeletonPose RetargetPose(SkeletonPose sourcePose)` | `YamaEngine/Animation/AnimationRetargeting.cs` | 204 |
| `RetargetPosition` | `AnimationRetargeter` | `Vector3 RetargetPosition(Vector3 sourcePosition, Vector3 rootPosition)` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 603 |
| `RetargetRootMotion` | `AnimationRetargeter` | `Transform RetargetRootMotion(Transform sourceDelta)` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 572 |
| `Retargeter` | `Retargeter` | `Retargeter(SkeletonMapping mapping)` | `YamaEngine/Animation/AnimationRetargeting.cs` | 182 |
| `Reverse` | `BaseTween` | `bool Reverse` | `YamaEngine/Animation/TweenEngine.cs` | 240 |
| `Rgba8` | `CapturedFrame` | `byte[]? Rgba8` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 373 |
| `RgbaF` | `CapturedFrame` | `float[]? RgbaF` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 375 |
| `Rig` | `Animator` | `AnimationRig? Rig` | `YamaEngine/Animation/AnimationSystem.cs` | 42 |
| `Rig` | `AnimatorController` | `AnimationRig? Rig` | `YamaEngine/Animation/AnimationStateMachine.cs` | 688 |
| `Right` | `KDTree` | `KDNode? Right` | `YamaEngine/Animation/MotionMatchingReal.cs` | 441 |
| `Right` | `KDTreeNode` | `KDTreeNode Right` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 336 |
| `RightFootBoneIndex` | `MotionMatchingDatabase` | `int RightFootBoneIndex` | `YamaEngine/Animation/MotionMatchingReal.cs` | 719 |
| `RightFootContact` | `MotionMatchingFeature` | `float RightFootContact` | `YamaEngine/Animation/MotionMatchingReal.cs` | 215 |
| `RightFootPosition` | `MotionMatchingFeature` | `Vector3 RightFootPosition` | `YamaEngine/Animation/MotionMatchingReal.cs` | 221 |
| `RightFootVelocity` | `MotionMatchingFeature` | `Vector3 RightFootVelocity` | `YamaEngine/Animation/MotionMatchingReal.cs` | 227 |
| `RollAngle` | `SplineIKSolver` | `float RollAngle` | `YamaEngine/Animation/IKSolverSystem.cs` | 745 |
| `Root` | `BlendTreeRealMotion` | `BlendNode Root` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 367 |
| `RootAcceleration` | `MotionMatchingFeature` | `Vector3 RootAcceleration` | `YamaEngine/Animation/MotionMatchingReal.cs` | 206 |
| `RootBone` | `Skeleton` | `Bone RootBone` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 351 |
| `RootBoneIndex` | `AnimatorController` | `int RootBoneIndex` | `YamaEngine/Animation/AnimationStateMachine.cs` | 693 |
| `RootBoneIndex` | `LimbIKSolver` | `int RootBoneIndex` | `YamaEngine/Animation/IKSolverReal.cs` | 844 |
| `RootBoneIndex` | `MotionMatchingDatabase` | `int RootBoneIndex` | `YamaEngine/Animation/MotionMatchingReal.cs` | 713 |
| `RootBoneIndex` | `RootMotionExtractor` | `int RootBoneIndex` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1270 |
| `RootBoneIndex` | `Skeleton` | `int RootBoneIndex` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 349 |
| `RootBoneIndex` | `TwoBoneIKSolverReal` | `int RootBoneIndex` | `YamaEngine/Animation/IKSolverReal.cs` | 62 |
| `RootBoneName` | `AnimRootMotionNode` | `string RootBoneName` | `YamaEngine/Animation/AnimPoseNode.cs` | 969 |
| `RootBoneName` | `Retargeter` | `string? RootBoneName` | `YamaEngine/Animation/AnimationRetargeting.cs` | 174 |
| `RootFacing` | `MotionMatchingFeature` | `Vector3 RootFacing` | `YamaEngine/Animation/MotionMatchingReal.cs` | 209 |
| `RootMotion` | `Animator` | `RootMotionData RootMotion` | `YamaEngine/Animation/AnimationSystem.cs` | 46 |
| `RootMotion` | `AnimatorController` | `RootMotionData RootMotion` | `YamaEngine/Animation/AnimationStateMachine.cs` | 694 |
| `RootMotion` | `SkeletonPose` | `Vector3? RootMotion` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 529 |
| `RootMotionDeltaRotation` | `AnimInstance` | `Quaternion RootMotionDeltaRotation` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 381 |
| `RootMotionDeltaRotation` | `AnimPoseOutput` | `Quaternion RootMotionDeltaRotation = Quaternion.Identity` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 103 |
| `RootMotionDeltaTranslation` | `AnimInstance` | `Vector3 RootMotionDeltaTranslation` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 380 |
| `RootMotionDeltaTranslation` | `AnimPoseOutput` | `Vector3 RootMotionDeltaTranslation` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 102 |
| `RootMotionExtractor` | `RootMotionExtractor` | `RootMotionExtractor(AnimationClipReal clip, int rootBoneIndex = 0)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1272 |
| `RootMotionTrack` | `AnimationClipReal` | `BoneTrack RootMotionTrack` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1179 |
| `RootNode` | `AnimGraph` | `AnimNodeBase RootNode` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 240 |
| `RootPosition` | `IKJointChain` | `Vector3 RootPosition` | `YamaEngine/Animation/IKSolverSystem.cs` | 142 |
| `RootPosition` | `MotionMatchingFeature` | `Vector3 RootPosition` | `YamaEngine/Animation/MotionMatchingReal.cs` | 200 |
| `RootPositions` | `MotionClip` | `Vector3[] RootPositions` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 299 |
| `RootScaleRatio` | `SkeletonMapping` | `float RootScaleRatio` | `YamaEngine/Animation/AnimationRetargeting.cs` | 133 |
| `RootVelocities` | `MotionClip` | `Vector3[] RootVelocities` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 302 |
| `RootVelocity` | `MotionMatchingFeature` | `Vector3 RootVelocity` | `YamaEngine/Animation/MotionMatchingReal.cs` | 203 |
| `RootVelocityXZ` | `VelocityFeatures` | `Vector2 RootVelocityXZ` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 91 |
| `RootVelocityY` | `VelocityFeatures` | `float RootVelocityY` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 94 |
| `Rotation` | `AnimModifyBoneNode` | `Quaternion Rotation` | `YamaEngine/Animation/AnimPoseNode.cs` | 488 |
| `Rotation` | `BonePose` | `Quaternion Rotation` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 127 |
| `Rotation` | `BoneTransform` | `Quaternion Rotation` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 219 |
| `Rotation` | `IKJoint` | `Quaternion Rotation` | `YamaEngine/Animation/IKSolverSystem.cs` | 76 |
| `Rotation` | `InstanceData` | `Quaternion Rotation = Quaternion.Identity` | `YamaEngine/Animation/AnimationNodeScript.cs` | 81 |
| `Rotation` | `Transform` | `Quaternion Rotation` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 55 |
| `RotationDelta` | `BoneTransformEntry` | `Quaternion RotationDelta` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 632 |
| `RotationDelta` | `RootMotionData` | `Quaternion RotationDelta` | `YamaEngine/Animation/AnimationRetargeting.cs` | 153 |
| `RotationFromTo` | `PoseMath` | `static Quaternion RotationFromTo(Vector3 from, Vector3 to)` | `YamaEngine/Animation/AnimationSystem.cs` | 463 |
| `RotationFromTo` | `RigPoseMath` | `static Quaternion RotationFromTo(Vector3 from, Vector3 to)` | `YamaEngine/Animation/AnimationRigging.cs` | 335 |
| `RotationInterpolation` | `BoneTrack` | `InterpolationMode RotationInterpolation` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1112 |
| `RotationKeys` | `BoneAnimationTrack` | `List<RotationKeyframe> RotationKeys` | `YamaEngine/Animation/AnimationClip.cs` | 104 |
| `RotationKeys` | `BoneTrack` | `List<QuaternionKeyframe> RotationKeys` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1108 |
| `RotationLimitConstraint` | `RotationLimitConstraint` | `RotationLimitConstraint()` | `YamaEngine/Animation/AnimationRigging.cs` | 184 |
| `RotationLimitConstraint` | `RotationLimitConstraint` | `RotationLimitConstraint(int boneIndex) : this()` | `YamaEngine/Animation/AnimationRigging.cs` | 186 |
| `RotationMode` | `AnimModifyBoneNode` | `AnimModifyBoneMode RotationMode` | `YamaEngine/Animation/AnimPoseNode.cs` | 500 |
| `RotationSpace` | `AnimModifyBoneNode` | `AnimModifyBoneSpace RotationSpace` | `YamaEngine/Animation/AnimPoseNode.cs` | 495 |
| `RotationWeight` | `LimbIKSolver` | `float RotationWeight` | `YamaEngine/Animation/IKSolverReal.cs` | 861 |
| `Rotations` | `AnimPoseOutput` | `Quaternion[] Rotations` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 93 |
| `Rotations` | `PoseEntry` | `Quaternion[] Rotations` | `YamaEngine/Animation/PoseAssetSystem.cs` | 31 |
| `Rotations` | `PoseFeatures` | `Vector3[] Rotations` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 75 |
| `RuntimeClip` | `AnimatorComponent` | `AnimationClip? RuntimeClip` | `YamaEngine/Animation/AnimationSystem.cs` | 522 |
| `RuntimeController` | `AnimatorComponent` | `AnimatorController? RuntimeController` | `YamaEngine/Animation/AnimationSystem.cs` | 526 |
| `RuntimeSkeleton` | `AnimatorComponent` | `Skeleton? RuntimeSkeleton` | `YamaEngine/Animation/AnimationSystem.cs` | 520 |
| `Sample` | `AnimationClip` | `SkeletonPose Sample(Skeleton skeleton, float timeSeconds)` | `YamaEngine/Animation/AnimationClip.cs` | 244 |
| `Sample` | `AnimationClipCore` | `(Vector3 pos, Quaternion rot, Vector3 scale) Sample(int boneIndex, float time, bool loop = true)` | `YamaEngine/Animation/AnimationCore.cs` | 76 |
| `Sample` | `AnimationClipReal` | `void Sample(int frameIndex, SkeletonPose pose)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1230 |
| `Sample` | `AnimationState` | `SkeletonPose Sample(Skeleton skeleton, IReadOnlyDictionary<string, AnimatorParameter>? parameters)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 271 |
| `Sample` | `BlendSpace` | `object? Sample(object? skeleton, float time)` | `YamaEngine/EngineSubsystemScaffold.cs` | 226 |
| `Sample` | `BlendTree` | `SkeletonPose Sample(Skeleton skeleton, float timeSeconds)` | `YamaEngine/Animation/BlendTree.cs` | 382 |
| `Sample` | `BlendTreeRealMotion` | `SkeletonPose Sample(Skeleton skeleton, float timeSeconds)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 379 |
| `Sample` | `MontageSegment` | `SkeletonPose Sample(Skeleton skeleton, float localTime)` | `YamaEngine/Animation/AnimMontageSystem.cs` | 94 |
| `SampleAndComputeSkinningMatrices` | `AnimationRenderBridge` | `static Matrix4x4[] SampleAndComputeSkinningMatrices(AnimationClip clip, Skeleton skeleton, SkinBinding skinBinding, float time)` | `YamaEngine/Animation/AnimationRenderBridge.cs` | 52 |
| `SampleAndComputeWorldMatrices` | `AnimationRenderBridge` | `static Matrix4x4[] SampleAndComputeWorldMatrices(AnimationClip clip, Skeleton skeleton, float time)` | `YamaEngine/Animation/AnimationRenderBridge.cs` | 40 |
| `SampleCurrentPose` | `MontageInstance` | `AnimPoseOutput? SampleCurrentPose()` | `YamaEngine/Animation/AnimMontageSystem.cs` | 577 |
| `SampleInterval` | `TrajectoryPoint` | `float SampleInterval` | `YamaEngine/Animation/MotionMatchingReal.cs` | 50 |
| `SamplePose` | `AnimStateMachine` | `void SamplePose(RigPose pose, float deltaTime)` | `YamaEngine/Animation/AnimationCore.cs` | 205 |
| `SamplePose` | `AnimationClipCore` | `void SamplePose(RigPose pose, float time, bool loop = true)` | `YamaEngine/Animation/AnimationCore.cs` | 109 |
| `SampleRate` | `MotionMatchConfig` | `int SampleRate` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 259 |
| `SampleRate` | `MotionMatchingDatabase` | `float SampleRate` | `YamaEngine/Animation/MotionMatchingReal.cs` | 722 |
| `SampleSpline` | `SplineIKSolver` | `Vector3 SampleSpline(float t)` | `YamaEngine/Animation/IKSolverSystem.cs` | 785 |
| `SampleSplineTangent` | `SplineIKSolver` | `Vector3 SampleSplineTangent(float t)` | `YamaEngine/Animation/IKSolverSystem.cs` | 808 |
| `SampleTrack` | `AnimationClip` | `void SampleTrack(Skeleton skeleton, SkeletonPose pose, BoneAnimationTrack track, float timeSeconds)` | `YamaEngine/Animation/AnimationClip.cs` | 269 |
| `SamplesPerPixel` | `MovieQualitySettings` | `int SamplesPerPixel = 1` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 156 |
| `Scale` | `AnimModifyBoneNode` | `Vector3 Scale` | `YamaEngine/Animation/AnimPoseNode.cs` | 491 |
| `Scale` | `BonePose` | `Vector3 Scale` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 128 |
| `Scale` | `BoneTransform` | `Vector3 Scale` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 220 |
| `Scale` | `InstanceData` | `Vector3 Position, Scale = Vector3.One` | `YamaEngine/Animation/AnimationNodeScript.cs` | 80 |
| `Scale` | `Transform` | `Vector3 Scale` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 56 |
| `ScaleDelta` | `BoneTransformEntry` | `Vector3 ScaleDelta` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 633 |
| `ScaleIKTargets` | `RetargetingSettings` | `bool ScaleIKTargets` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 80 |
| `ScaleInterpolation` | `BoneTrack` | `InterpolationMode ScaleInterpolation` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1113 |
| `ScaleKeys` | `BoneAnimationTrack` | `List<ScaleKeyframe> ScaleKeys` | `YamaEngine/Animation/AnimationClip.cs` | 105 |
| `ScaleKeys` | `BoneTrack` | `List<Vector3Keyframe> ScaleKeys` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1109 |
| `ScaleMode` | `AnimModifyBoneNode` | `AnimModifyBoneMode ScaleMode` | `YamaEngine/Animation/AnimPoseNode.cs` | 501 |
| `ScaleRootMotion` | `RetargetingSettings` | `bool ScaleRootMotion` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 74 |
| `ScaleSpace` | `AnimModifyBoneNode` | `AnimModifyBoneSpace ScaleSpace` | `YamaEngine/Animation/AnimPoseNode.cs` | 496 |
| `ScaleTranslations` | `RetargetingSettings` | `bool ScaleTranslations` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 86 |
| `Scales` | `AnimPoseOutput` | `Vector3[] Scales` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 96 |
| `Scales` | `PoseEntry` | `Vector3[] Scales` | `YamaEngine/Animation/PoseAssetSystem.cs` | 34 |
| `Scales` | `RigPose` | `Vector3[] Positions; public Quaternion[] Rotations; public Vector3[] Scales` | `YamaEngine/Animation/AnimationCore.cs` | 16 |
| `Search` | `MotionMatchingSolver` | `MotionMatchingFrame? Search(float[] query, int searchRadius)` | `YamaEngine/Animation/MotionMatchingReal.cs` | 932 |
| `SearchCooldown` | `MotionMatchState` | `float SearchCooldown` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 841 |
| `SearchInterval` | `MotionMatchingSolver` | `float SearchInterval` | `YamaEngine/Animation/MotionMatchingReal.cs` | 837 |
| `SearchInterval` | `MotionMatchingSystem` | `float SearchInterval` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 893 |
| `SearchWindowRadius` | `MotionMatchConfig` | `float SearchWindowRadius` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 247 |
| `Sections` | `AnimMontage` | `List<MontageSection> Sections` | `YamaEngine/Animation/AnimMontageSystem.cs` | 145 |
| `Seek` | `SequencerPlayer` | `void Seek(float time)` | `YamaEngine/Animation/SequencerSystem.cs` | 952 |
| `SegmentIndices` | `MontageSection` | `List<int> SegmentIndices` | `YamaEngine/Animation/AnimMontageSystem.cs` | 38 |
| `SegmentIndices` | `MontageSlot` | `List<int> SegmentIndices` | `YamaEngine/Animation/AnimMontageSystem.cs` | 63 |
| `Segments` | `AnimMontage` | `List<MontageSegment> Segments` | `YamaEngine/Animation/AnimMontageSystem.cs` | 151 |
| `SelectLOD` | `LODLevel` | `int SelectLOD(Vector3 cameraPos, Vector3 objectPos)` | `YamaEngine/Animation/AnimationNodeScript.cs` | 140 |
| `Sequence` | `MovieRenderJob` | `LevelSequence? Sequence` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 281 |
| `Sequence` | `SequencerPlayer` | `LevelSequence Sequence` | `YamaEngine/Animation/SequencerSystem.cs` | 906 |
| `SequenceRecorder` | `SequenceRecorder` | `SequenceRecorder(SequencerPlayer player)` | `YamaEngine/Animation/SequencerSystem.cs` | 1025 |
| `SequenceTime` | `RenderPassRequest` | `float SequenceTime` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1146 |
| `Sequencer` | `MoviePipeline` | `SequencerSystem? Sequencer` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1163 |
| `Sequencer` | `MovieRenderQueueSystem` | `SequencerSystem? Sequencer` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1692 |
| `SequencerPlayer` | `SequencerPlayer` | `SequencerPlayer(LevelSequence sequence)` | `YamaEngine/Animation/SequencerSystem.cs` | 926 |
| `SequencerTrack` | `LevelSequence` | `IEnumerable<SequencerTrack> GetTracks<T>() where T : SequencerTrack` | `YamaEngine/Animation/SequencerSystem.cs` | 875 |
| `SetBone` | `BoneMask` | `void SetBone(int boneIndex, bool enabled)` | `YamaEngine/Animation/BlendTreeReal.cs` | 764 |
| `SetBone` | `PoseAsset` | `void SetBone(int poseIndex, int boneIndex, Vector3 translation, Quaternion rotation, Vector3 scale)` | `YamaEngine/Animation/PoseAssetSystem.cs` | 80 |
| `SetBonePose` | `SkeletonPose` | `void SetBonePose(int boneIndex, BonePose pose)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 577 |
| `SetBoneReference` | `AnimInstance` | `void SetBoneReference(string name, string boneName)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 536 |
| `SetBool` | `AnimInstance` | `void SetBool(string name, bool value)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 514 |
| `SetBool` | `AnimStateMachineReal` | `void SetBool(string name, bool value)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 672 |
| `SetBool` | `AnimationStateMachine` | `void SetBool(string name, bool value)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 434 |
| `SetBool` | `AnimatorController` | `void SetBool(string name, bool value)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 750 |
| `SetBool` | `EcsAnimationBridge` | `void SetBool(int entityId, string name, bool value)` | `YamaEngine/Animation/EcsAnimationBridge.cs` | 386 |
| `SetBoolParameter` | `AnimGraphContext` | `void SetBoolParameter(string name, bool value)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 108 |
| `SetBoolParameter` | `AnimGraphInstance` | `void SetBoolParameter(string name, bool value)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1159 |
| `SetCache` | `BlendNode` | `void SetCache(SkeletonPose pose, float frame)` | `YamaEngine/Animation/BlendTreeReal.cs` | 100 |
| `SetCached` | `AnimGraphContext` | `void SetCached(int nodeId, SkeletonPose? pose)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 135 |
| `SetControlPoint` | `SplineIKSolver` | `void SetControlPoint(int index, Vector3 position)` | `YamaEngine/Animation/IKSolverSystem.cs` | 934 |
| `SetFloat` | `AnimInstance` | `void SetFloat(string name, float value)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 496 |
| `SetFloat` | `AnimStateMachineReal` | `void SetFloat(string name, float value)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 665 |
| `SetFloat` | `AnimationStateMachine` | `void SetFloat(string name, float value)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 440 |
| `SetFloat` | `AnimatorController` | `void SetFloat(string name, float value)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 756 |
| `SetFloat` | `EcsAnimationBridge` | `void SetFloat(int entityId, string name, float value)` | `YamaEngine/Animation/EcsAnimationBridge.cs` | 376 |
| `SetHandTarget` | `HeadLookIKConfig` | `void SetHandTarget(bool isLeft, Vector3 position, Quaternion rotation)` | `YamaEngine/Animation/IKSolverSystem.cs` | 1402 |
| `SetHeadLookTarget` | `HeadLookIKConfig` | `void SetHeadLookTarget(Vector3 target)` | `YamaEngine/Animation/IKSolverSystem.cs` | 1393 |
| `SetInput` | `InertializationData` | `void SetInput(Vector2 moveDir, float speed, bool jump)` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 1259 |
| `SetInt` | `AnimInstance` | `void SetInt(string name, int value)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 505 |
| `SetInt` | `AnimStateMachineReal` | `void SetInt(string name, int value)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 679 |
| `SetInt` | `AnimationStateMachine` | `void SetInt(string name, int value)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 446 |
| `SetInt` | `AnimatorController` | `void SetInt(string name, int value)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 762 |
| `SetJoint` | `IKJointChain` | `void SetJoint(int index, IKJoint joint)` | `YamaEngine/Animation/IKSolverSystem.cs` | 135 |
| `SetNormalizedTime` | `MontageInstance` | `void SetNormalizedTime(float normalizedTime)` | `YamaEngine/Animation/AnimMontageSystem.cs` | 519 |
| `SetParameter` | `AnimGraphContext` | `void SetParameter(string name, float value)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 94 |
| `SetParameter` | `AnimGraphInstance` | `void SetParameter(string name, float value)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1153 |
| `SetParameter` | `BlendContext` | `void SetParameter(string name, float value)` | `YamaEngine/Animation/BlendTreeReal.cs` | 37 |
| `SetParameter` | `BlendTreeRealMotion` | `void SetParameter(string name, float value)` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 377 |
| `SetRenderCallback` | `MovieRenderQueue` | `void SetRenderCallback(Func<RenderPassRequest, RHITexture?> onRenderPass)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1649 |
| `SetRotation` | `SkeletonPose` | `void SetRotation(int boneIndex, Quaternion rotation)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 588 |
| `SetScaleOffset` | `SkeletonPose` | `void SetScaleOffset(int boneIndex, Vector3 scaleMult)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 625 |
| `SetState` | `AnimStateMachine` | `void SetState(string name, bool force = false)` | `YamaEngine/Animation/AnimationCore.cs` | 173 |
| `SetTime` | `Animator` | `void SetTime(float time)` | `YamaEngine/Animation/AnimationSystem.cs` | 106 |
| `SetTime` | `EcsAnimationBridge` | `void SetTime(int entityId, float time)` | `YamaEngine/Animation/EcsAnimationBridge.cs` | 364 |
| `SetToBindPose` | `RigPose` | `void SetToBindPose(Vector3[] bindPosePos, Quaternion[] bindPoseRot)` | `YamaEngine/Animation/AnimationCore.cs` | 20 |
| `SetTranslationOffset` | `SkeletonPose` | `void SetTranslationOffset(int boneIndex, Vector3 offset)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 604 |
| `SetTrigger` | `AnimParameter` | `void SetTrigger()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 62 |
| `SetTrigger` | `AnimStateMachineReal` | `void SetTrigger(string name)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 658 |
| `SetTrigger` | `AnimationStateMachine` | `void SetTrigger(string name)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 452 |
| `SetTrigger` | `AnimatorController` | `void SetTrigger(string name)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 768 |
| `SetTrigger` | `AnimatorParameter` | `void SetTrigger()` | `YamaEngine/Animation/AnimationStateMachine.cs` | 49 |
| `SetTrigger` | `EcsAnimationBridge` | `void SetTrigger(int entityId, string name)` | `YamaEngine/Animation/EcsAnimationBridge.cs` | 396 |
| `SetVector3` | `AnimInstance` | `void SetVector3(string name, Vector3 value)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 523 |
| `SetWorldRotation` | `PoseMath` | `static void SetWorldRotation(Skeleton skeleton, SkeletonPose pose, int index, Quaternion worldRot)` | `YamaEngine/Animation/AnimationSystem.cs` | 453 |
| `SetWorldRotation` | `RigPoseMath` | `static void SetWorldRotation(Skeleton skeleton, SkeletonPose pose, int index, Quaternion worldRot)` | `YamaEngine/Animation/AnimationRigging.cs` | 325 |
| `SetWorldUpdateCallback` | `MovieRenderQueue` | `void SetWorldUpdateCallback(Action<float> onUpdateWorld)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1655 |
| `Setter` | `PropertyTrack` | `Action<float>? Setter` | `YamaEngine/Animation/SequencerSystem.cs` | 432 |
| `Settings` | `AnimationRetargeter` | `RetargetingSettings Settings` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 128 |
| `ShadowQuality` | `MovieQualitySettings` | `int ShadowQuality = 2` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 168 |
| `ShoulderIndex` | `HandIKConfig` | `int ShoulderIndex` | `YamaEngine/Animation/IKSolverSystem.cs` | 1018 |
| `SineIn` | `Easing` | `static float SineIn(float t)` | `YamaEngine/Animation/TweenEngine.cs` | 181 |
| `SineInOut` | `Easing` | `static float SineInOut(float t)` | `YamaEngine/Animation/TweenEngine.cs` | 183 |
| `SineOut` | `Easing` | `static float SineOut(float t)` | `YamaEngine/Animation/TweenEngine.cs` | 182 |
| `SkeletalMeshComponent` | `AnimInstance` | `SkeletalMeshComponent? SkeletalMeshComponent` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 368 |
| `SkeletalMeshComponent` | `SkeletalMeshComponent` | `SkeletalMeshComponent(Skeleton skeleton)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 608 |
| `Skeleton` | `AnimGraphContext` | `Skeleton? Skeleton` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 71 |
| `Skeleton` | `AnimGraphInstance` | `Skeleton? Skeleton` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1101 |
| `Skeleton` | `AnimInstance` | `Skeleton Skeleton` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 365 |
| `Skeleton` | `AnimationInstance` | `Skeleton Skeleton` | `YamaEngine/Animation/AnimationRuntime.cs` | 25 |
| `Skeleton` | `Animator` | `Skeleton Skeleton` | `YamaEngine/Animation/AnimationSystem.cs` | 48 |
| `Skeleton` | `AnimatorController` | `Skeleton Skeleton` | `YamaEngine/Animation/AnimationStateMachine.cs` | 685 |
| `Skeleton` | `BlendContext` | `Skeleton? Skeleton` | `YamaEngine/Animation/BlendTreeReal.cs` | 25 |
| `Skeleton` | `MontageInstance` | `Skeleton Skeleton` | `YamaEngine/Animation/AnimMontageSystem.cs` | 320 |
| `Skeleton` | `MotionClip` | `Skeleton Skeleton` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 275 |
| `Skeleton` | `MotionMatchingDatabase` | `Skeleton? Skeleton` | `YamaEngine/Animation/MotionMatchingReal.cs` | 710 |
| `Skeleton` | `PoseAsset` | `Skeleton Skeleton` | `YamaEngine/Animation/PoseAssetSystem.cs` | 62 |
| `Skeleton` | `SkeletalMeshComponent` | `Skeleton Skeleton` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 605 |
| `Skeleton` | `SkeletonPose` | `Skeleton Skeleton` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 527 |
| `Skeleton` | `SkinnedMeshAnimatorComponent` | `Skeleton? Skeleton` | `YamaEngine/Animation/SkinnedMeshAnimatorComponent.cs` | 23 |
| `SkeletonId` | `AnimatorComponent` | `Guid SkeletonId` | `YamaEngine/Animation/AnimationSystem.cs` | 528 |
| `SkeletonPose` | `SkeletonPose` | `SkeletonPose(Skeleton skeleton)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 534 |
| `SkeletonPose` | `SkeletonPose` | `SkeletonPose(Skeleton skeleton, BonePose[] poses)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 546 |
| `SkeletonPose` | `SkeletonPose` | `SkeletonPose(int boneCount)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 556 |
| `SlotName` | `AnimSlotNode` | `string SlotName` | `YamaEngine/Animation/AnimPoseNode.cs` | 296 |
| `SlotName` | `MontageSegment` | `string SlotName` | `YamaEngine/Animation/AnimMontageSystem.cs` | 88 |
| `Slots` | `AnimMontage` | `List<MontageSlot> Slots` | `YamaEngine/Animation/AnimMontageSystem.cs` | 148 |
| `Snapshot` | `PoseSnapshotGraphNode` | `SkeletonPose? Snapshot` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 988 |
| `SocketOffset` | `Bone` | `Vector3 SocketOffset` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 282 |
| `Solve` | `CCDIKSolver` | `override IKSolveResult Solve(IKJointChain chain, Vector3 target, Vector3? hint = null)` | `YamaEngine/Animation/IKSolverSystem.cs` | 619 |
| `Solve` | `CCDIKSolverReal` | `static IKResult Solve(` | `YamaEngine/Animation/IKSolverReal.cs` | 696 |
| `Solve` | `CCDIKSolverReal` | `void Solve(SkeletonPose pose, Matrix4x4 componentTransform)` | `YamaEngine/Animation/IKSolverReal.cs` | 768 |
| `Solve` | `FABRIKSolver` | `override IKSolveResult Solve(IKJointChain chain, Vector3 target, Vector3? hint = null)` | `YamaEngine/Animation/IKSolverSystem.cs` | 447 |
| `Solve` | `FABRIKSolverReal` | `static IKResult Solve(` | `YamaEngine/Animation/IKSolverReal.cs` | 431 |
| `Solve` | `FABRIKSolverReal` | `void Solve(SkeletonPose pose, Matrix4x4 componentTransform)` | `YamaEngine/Animation/IKSolverReal.cs` | 521 |
| `Solve` | `HeadLookIKConfig` | `void Solve(` | `YamaEngine/Animation/IKSolverSystem.cs` | 1166 |
| `Solve` | `IKSolver` | `abstract IKSolveResult Solve(IKJointChain chain, Vector3 target, Vector3? hint = null)` | `YamaEngine/Animation/IKSolverSystem.cs` | 229 |
| `Solve` | `IKSolver` | `virtual void Solve(Skeleton skeleton, SkeletonPose pose)` | `YamaEngine/Animation/IKSolverSystem.cs` | 246 |
| `Solve` | `LimbIKSolver` | `void Solve(SkeletonPose pose, Matrix4x4 componentTransform)` | `YamaEngine/Animation/IKSolverReal.cs` | 866 |
| `Solve` | `LookAtIKSolver` | `void Solve(SkeletonPose pose, Matrix4x4 componentTransform)` | `YamaEngine/Animation/IKSolverReal.cs` | 306 |
| `Solve` | `SplineIKSolver` | `override IKSolveResult Solve(IKJointChain chain, Vector3 target, Vector3? hint = null)` | `YamaEngine/Animation/IKSolverSystem.cs` | 865 |
| `Solve` | `SpringIKSolver` | `static IKResult Solve(` | `YamaEngine/Animation/IKSolverReal.cs` | 962 |
| `Solve` | `SpringIKSolver` | `void Solve(SkeletonPose pose, Matrix4x4 componentTransform)` | `YamaEngine/Animation/IKSolverReal.cs` | 1060 |
| `Solve` | `TwoBoneIKSolver` | `override IKSolveResult Solve(IKJointChain chain, Vector3 target, Vector3? hint = null)` | `YamaEngine/Animation/IKSolverSystem.cs` | 299 |
| `Solve` | `TwoBoneIKSolverReal` | `static Vector3[] Solve(` | `YamaEngine/Animation/IKSolverReal.cs` | 86 |
| `Solve` | `TwoBoneIKSolverReal` | `void Solve(SkeletonPose pose, Vector3 target, Matrix4x4 componentTransform)` | `YamaEngine/Animation/IKSolverReal.cs` | 168 |
| `SolveMultiTarget` | `FABRIKSolver` | `IKSolveResult SolveMultiTarget(IKJointChain chain, List<(Vector3 Target, float Weight)> targets)` | `YamaEngine/Animation/IKSolverSystem.cs` | 538 |
| `Solver` | `FootIKConfig` | `TwoBoneIKSolver Solver` | `YamaEngine/Animation/IKSolverSystem.cs` | 971 |
| `Solver` | `HandIKConfig` | `TwoBoneIKSolver Solver` | `YamaEngine/Animation/IKSolverSystem.cs` | 1015 |
| `SolverType` | `CCDIKSolver` | `override IKSolverType SolverType` | `YamaEngine/Animation/IKSolverSystem.cs` | 602 |
| `SolverType` | `FABRIKSolver` | `override IKSolverType SolverType` | `YamaEngine/Animation/IKSolverSystem.cs` | 411 |
| `SolverType` | `IKGraphNode` | `IKSolverType SolverType` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 523 |
| `SolverType` | `IKSolver` | `abstract IKSolverType SolverType` | `YamaEngine/Animation/IKSolverSystem.cs` | 205 |
| `SolverType` | `SplineIKSolver` | `override IKSolverType SolverType` | `YamaEngine/Animation/IKSolverSystem.cs` | 736 |
| `SolverType` | `TwoBoneIKSolver` | `override IKSolverType SolverType` | `YamaEngine/Animation/IKSolverSystem.cs` | 270 |
| `Solvers` | `AnimationRig` | `List<IKSolver> Solvers` | `YamaEngine/Animation/AnimationRigging.cs` | 276 |
| `Source` | `SkeletonMapping` | `Skeleton Source` | `YamaEngine/Animation/AnimationRetargeting.cs` | 30 |
| `SourceBone` | `BoneMapping` | `string SourceBone` | `YamaEngine/Animation/AnimationRetargeting.cs` | 9 |
| `SourceBoneIndex` | `BoneMappingReal` | `int SourceBoneIndex` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 40 |
| `SourceBoneName` | `AnimCopyBoneNode` | `string SourceBoneName` | `YamaEngine/Animation/AnimPoseNode.cs` | 591 |
| `SourceHeight` | `AnimationRetargeter` | `float SourceHeight` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 137 |
| `SourceKeepsAdvancing` | `AnimTransitionReal` | `bool SourceKeepsAdvancing` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 263 |
| `SourceLength` | `BoneMappingReal` | `float SourceLength` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 58 |
| `SourceOffset` | `SequenceSection` | `float SourceOffset` | `YamaEngine/Animation/SequencerSystem.cs` | 343 |
| `SourcePositions` | `AimConstraint` | `List<Vector3> SourcePositions` | `YamaEngine/Animation/AnimationRigging.cs` | 115 |
| `SourceSkeleton` | `AnimationRetargeter` | `Skeleton SourceSkeleton` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 122 |
| `SourceStateIndex` | `AnimTransitionReal` | `int SourceStateIndex` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 252 |
| `SourceToTarget` | `SkeletonMapping` | `int[] SourceToTarget` | `YamaEngine/Animation/AnimationRetargeting.cs` | 35 |
| `SourceWeights` | `AimConstraint` | `List<float> SourceWeights` | `YamaEngine/Animation/AnimationRigging.cs` | 116 |
| `SpecifiedNodeIndex` | `SyncGroupNode` | `int SpecifiedNodeIndex` | `YamaEngine/Animation/BlendTreeReal.cs` | 1131 |
| `Speed` | `AnimBlueprintStateData` | `float Speed` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 96 |
| `Speed` | `AnimState` | `float Speed = 1f` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 63 |
| `Speed` | `AnimationClip` | `float Speed` | `YamaEngine/Animation/AnimationClip.cs` | 169 |
| `Speed` | `AnimationClipCore` | `bool Loop; public float Speed = 1f` | `YamaEngine/Animation/AnimationCore.cs` | 70 |
| `Speed` | `AnimationState` | `float Speed` | `YamaEngine/Animation/AnimationStateMachine.cs` | 251 |
| `Speed` | `BlendTreeChild` | `float Speed` | `YamaEngine/Animation/BlendTree.cs` | 39 |
| `SplineGraphNode` | `SplineGraphNode` | `SplineGraphNode()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 707 |
| `SplineIKSolver` | `SplineIKSolver` | `SplineIKSolver()` | `YamaEngine/Animation/IKSolverSystem.cs` | 756 |
| `SplineResolution` | `SplineIKSolver` | `int SplineResolution` | `YamaEngine/Animation/IKSolverSystem.cs` | 742 |
| `SplitDimension` | `KDTree` | `int SplitDimension` | `YamaEngine/Animation/MotionMatchingReal.cs` | 438 |
| `SplitDimension` | `KDTreeNode` | `int SplitDimension` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 327 |
| `SplitValue` | `KDTree` | `float SplitValue` | `YamaEngine/Animation/MotionMatchingReal.cs` | 439 |
| `SplitValue` | `KDTreeNode` | `float SplitValue` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 330 |
| `SpringSolver` | `IKGraphNode` | `SpringIKSolver SpringSolver` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 529 |
| `StabilityCounter` | `MotionMatchState` | `int StabilityCounter` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 844 |
| `Start` | `SequenceRecorder` | `void Start()` | `YamaEngine/Animation/SequencerSystem.cs` | 1038 |
| `Start` | `SequenceSection` | `float Start` | `YamaEngine/Animation/SequencerSystem.cs` | 335 |
| `StartBlendIn` | `MontageInstance` | `void StartBlendIn(float? blendTime = null)` | `YamaEngine/Animation/AnimMontageSystem.cs` | 397 |
| `StartBlendOut` | `MontageInstance` | `void StartBlendOut(float? blendTime = null)` | `YamaEngine/Animation/AnimMontageSystem.cs` | 407 |
| `StartFrame` | `MovieFrameRange` | `int StartFrame` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 136 |
| `StartPosition` | `AnimBlendSpaceNode` | `float StartPosition` | `YamaEngine/Animation/AnimBlendNode.cs` | 44 |
| `StartPosition` | `AnimSequencePlayerNode` | `float StartPosition` | `YamaEngine/Animation/AnimPoseNode.cs` | 41 |
| `StartTime` | `LevelSequence` | `float StartTime` | `YamaEngine/Animation/SequencerSystem.cs` | 865 |
| `StartTime` | `MontageSegment` | `float StartTime` | `YamaEngine/Animation/AnimMontageSystem.cs` | 79 |
| `StartTime` | `MotionClip` | `float StartTime` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 281 |
| `StartTimeUtc` | `MovieRenderJob` | `DateTime StartTimeUtc` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 307 |
| `State` | `MontageInstance` | `MontageInstanceState State` | `YamaEngine/Animation/AnimMontageSystem.cs` | 336 |
| `State` | `MotionMatchingSystem` | `MotionMatchState State` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 869 |
| `State` | `MovieRenderJob` | `MovieJobState State = MovieJobState.Queued` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 299 |
| `State` | `ParallelStateEntry` | `AnimStateReal? State` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 541 |
| `State` | `SequencerPlayer` | `SequencerPlaybackState State = SequencerPlaybackState.Stopped` | `YamaEngine/Animation/SequencerSystem.cs` | 908 |
| `StateMachine` | `AnimationLayer` | `AnimationStateMachine StateMachine` | `YamaEngine/Animation/AnimationStateMachine.cs` | 659 |
| `StateMachine` | `StateMachineBlendNode` | `AnimStateMachineReal? StateMachine` | `YamaEngine/Animation/BlendTreeReal.cs` | 1271 |
| `StateMachine` | `StateMachineGraphNode` | `AnimStateMachineReal? StateMachine` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 383 |
| `StateMachineBlendNode` | `StateMachineBlendNode` | `StateMachineBlendNode()` | `YamaEngine/Animation/BlendTreeReal.cs` | 1273 |
| `StateMachineBlendNode` | `StateMachineBlendNode` | `StateMachineBlendNode(AnimStateMachineReal stateMachine) : this()` | `YamaEngine/Animation/BlendTreeReal.cs` | 1278 |
| `StateMachineGraphNode` | `StateMachineGraphNode` | `StateMachineGraphNode()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 385 |
| `StateName` | `AnimStateHistory` | `readonly string StateName` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 204 |
| `StateName` | `AnimationTrack` | `string StateName = string.Empty` | `YamaEngine/Animation/SequencerSystem.cs` | 658 |
| `States` | `AnimStateMachineNode` | `List<AnimState> States` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 408 |
| `States` | `AnimStateMachineReal` | `List<AnimStateReal> States` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 558 |
| `States` | `AnimationBlueprintAsset` | `List<AnimBlueprintStateData> States` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 151 |
| `States` | `AnimationStateMachine` | `List<AnimationState> States` | `YamaEngine/Animation/AnimationStateMachine.cs` | 325 |
| `Stiffness` | `SpringIKSolver` | `float Stiffness` | `YamaEngine/Animation/IKSolverReal.cs` | 936 |
| `Stop` | `SequenceRecorder` | `void Stop()` | `YamaEngine/Animation/SequencerSystem.cs` | 1046 |
| `Stop` | `SequencerPlayer` | `void Stop()` | `YamaEngine/Animation/SequencerSystem.cs` | 943 |
| `StopAll` | `SequencerSystem` | `void StopAll()` | `YamaEngine/Animation/SequencerSystem.cs` | 1461 |
| `StopAnimation` | `AnimationRuntime` | `void StopAnimation(SceneObject owner)` | `YamaEngine/Animation/AnimationRuntime.cs` | 125 |
| `StretchFactor` | `TwoBoneIKSolver` | `float StretchFactor` | `YamaEngine/Animation/IKSolverSystem.cs` | 282 |
| `StringParam` | `SequencerEvent` | `string StringParam` | `YamaEngine/Animation/SequencerSystem.cs` | 459 |
| `StringParameter` | `AnimationEvent` | `string StringParameter` | `YamaEngine/Animation/AnimationClip.cs` | 59 |
| `SubPlayer` | `SubSequenceTrack` | `SequencerPlayer? SubPlayer` | `YamaEngine/Animation/SequencerSystem.cs` | 819 |
| `SubSequence` | `SubSequenceTrack` | `LevelSequence? SubSequence` | `YamaEngine/Animation/SequencerSystem.cs` | 817 |
| `SubmitJob` | `MovieRenderQueueSystem` | `MovieRenderJob SubmitJob(LevelSequence sequence, string name, MovieFrameRange range, int priority = 0)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1728 |
| `SubscribeFrameRendered` | `MovieRenderQueue` | `void SubscribeFrameRendered(Action<MovieRenderJob, int, MovieRenderPassType, float> handler)` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1661 |
| `Substeps` | `SpringIKSolver` | `int Substeps` | `YamaEngine/Animation/IKSolverReal.cs` | 942 |
| `SupportedFormat` | `ExrEncoder` | `override MovieOutputFormat SupportedFormat` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 537 |
| `SupportedFormat` | `FfmpegVideoEncoder` | `override MovieOutputFormat SupportedFormat` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1045 |
| `SupportedFormat` | `JpegEncoder` | `override MovieOutputFormat SupportedFormat` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 587 |
| `SupportedFormat` | `MovieEncoder` | `abstract MovieOutputFormat SupportedFormat` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 402 |
| `SupportedFormat` | `PngEncoder` | `override MovieOutputFormat SupportedFormat` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 421 |
| `SupportedFormat` | `TiffEncoder` | `override MovieOutputFormat SupportedFormat` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 930 |
| `SwingLimit` | `RotationLimitConstraint` | `float SwingLimit` | `YamaEngine/Animation/AnimationRigging.cs` | 182 |
| `Sync` | `MontageSyncGroup` | `void Sync()` | `YamaEngine/Animation/AnimMontageSystem.cs` | 269 |
| `SyncBlendTreeParameters` | `BlendTreeParameterSync` | `static void SyncBlendTreeParameters(IMotion motion, IReadOnlyDictionary<string, AnimatorParameter>? parameters)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 305 |
| `SyncGroup` | `MontageInstance` | `MontageSyncGroup? SyncGroup` | `YamaEngine/Animation/AnimMontageSystem.cs` | 362 |
| `SyncGroupNode` | `SyncGroupNode` | `SyncGroupNode()` | `YamaEngine/Animation/BlendTreeReal.cs` | 1135 |
| `SyncedNodes` | `SyncGroupNode` | `List<BlendNode> SyncedNodes` | `YamaEngine/Animation/BlendTreeReal.cs` | 1129 |
| `Tag` | `AnimationState` | `string Tag` | `YamaEngine/Animation/AnimationStateMachine.cs` | 253 |
| `Tags` | `MotionClip` | `HashSet<string> Tags` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 305 |
| `TangentIn` | `FloatKeyframe` | `float TangentIn` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 248 |
| `TangentIn` | `Vector3Keyframe` | `Vector3 TangentIn` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 257 |
| `TangentOut` | `FloatKeyframe` | `float TangentOut` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 249 |
| `TangentOut` | `Vector3Keyframe` | `Vector3 TangentOut` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 258 |
| `Target` | `CCDIKSolverReal` | `Vector3 Target` | `YamaEngine/Animation/IKSolverReal.cs` | 677 |
| `Target` | `FABRIKSolverReal` | `Vector3 Target` | `YamaEngine/Animation/IKSolverReal.cs` | 407 |
| `Target` | `LookAtIKSolver` | `Vector3 Target` | `YamaEngine/Animation/IKSolverReal.cs` | 285 |
| `Target` | `RenderPassRequest` | `RHITexture? Target` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1150 |
| `Target` | `SkeletonMapping` | `Skeleton Target` | `YamaEngine/Animation/AnimationRetargeting.cs` | 32 |
| `Target` | `SpringIKSolver` | `Vector3 Target` | `YamaEngine/Animation/IKSolverReal.cs` | 933 |
| `TargetAnimator` | `AnimationTrack` | `Animator? TargetAnimator` | `YamaEngine/Animation/SequencerSystem.cs` | 656 |
| `TargetBone` | `BoneMapping` | `string TargetBone` | `YamaEngine/Animation/AnimationRetargeting.cs` | 10 |
| `TargetBone` | `BoneMapping` | `string SourceBone, TargetBone` | `YamaEngine/Animation/AnimationNodeScript.cs` | 168 |
| `TargetBoneIndex` | `BoneMappingReal` | `int TargetBoneIndex` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 43 |
| `TargetBoneName` | `AnimCopyBoneNode` | `string TargetBoneName` | `YamaEngine/Animation/AnimPoseNode.cs` | 594 |
| `TargetEntityId` | `TransformTrack` | `int TargetEntityId` | `YamaEngine/Animation/SequencerSystem.cs` | 395 |
| `TargetHeight` | `AnimationRetargeter` | `float TargetHeight` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 140 |
| `TargetLength` | `BoneMappingReal` | `float TargetLength` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 61 |
| `TargetPosition` | `HandIKConfig` | `Vector3 TargetPosition` | `YamaEngine/Animation/IKSolverSystem.cs` | 1026 |
| `TargetPosition` | `LimbIKSolver` | `Vector3 TargetPosition` | `YamaEngine/Animation/IKSolverReal.cs` | 851 |
| `TargetPosition` | `LookAtConstraint` | `Vector3 TargetPosition` | `YamaEngine/Animation/AnimationRigging.cs` | 52 |
| `TargetRotation` | `HandIKConfig` | `Quaternion TargetRotation` | `YamaEngine/Animation/IKSolverSystem.cs` | 1029 |
| `TargetRotation` | `LimbIKSolver` | `Quaternion TargetRotation` | `YamaEngine/Animation/IKSolverReal.cs` | 853 |
| `TargetSkeleton` | `AnimationRetargeter` | `Skeleton TargetSkeleton` | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 125 |
| `TargetSkeletonGuid` | `AnimNodeScript` | `string TargetSkeletonGuid` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 290 |
| `TargetStartsFromZero` | `AnimTransitionReal` | `bool TargetStartsFromZero` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 266 |
| `TargetStateIndex` | `AnimTransitionReal` | `int TargetStateIndex` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 253 |
| `TargetStateName` | `Animator` | `string TargetStateName` | `YamaEngine/Animation/AnimationSystem.cs` | 25 |
| `TargetToSource` | `SkeletonMapping` | `int[] TargetToSource` | `YamaEngine/Animation/AnimationRetargeting.cs` | 37 |
| `TargetXParam` | `IKGraphNode` | `string? TargetXParam` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 532 |
| `TargetYParam` | `IKGraphNode` | `string? TargetYParam` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 533 |
| `TargetZParam` | `IKGraphNode` | `string? TargetZParam` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 534 |
| `TemporalSuperResolutionScale` | `MovieQualitySettings` | `float TemporalSuperResolutionScale = 1f` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 166 |
| `Tension` | `SplineGraphNode` | `float Tension` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 705 |
| `Tension` | `SplineIKSolver` | `float Tension` | `YamaEngine/Animation/IKSolverSystem.cs` | 748 |
| `Threshold` | `AnimBlueprintBlendChildData` | `float Threshold` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 50 |
| `Threshold` | `AnimBlueprintConditionData` | `float Threshold` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 111 |
| `Threshold` | `AnimatorCondition` | `float Threshold` | `YamaEngine/Animation/AnimationStateMachine.cs` | 84 |
| `Threshold` | `BlendTreeChild` | `float Threshold` | `YamaEngine/Animation/BlendTree.cs` | 37 |
| `ThresholdBool` | `TransitionCondition` | `bool ThresholdBool` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 125 |
| `ThresholdFloat` | `TransitionCondition` | `float ThresholdFloat` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 123 |
| `ThresholdInt` | `TransitionCondition` | `int ThresholdInt` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 124 |
| `Tick` | `AnimGraphInstance` | `SkeletonPose? Tick(float deltaTime)` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1190 |
| `Tick` | `AnimStateMachine` | `void Tick(float dt)` | `YamaEngine/Animation/AnimationCore.cs` | 185 |
| `Tick` | `AnimStateMachineReal` | `void Tick(float deltaTime)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 735 |
| `Time` | `AnimEvent` | `string Name, Parameter; public float Time` | `YamaEngine/Animation/AnimationCore.cs` | 138 |
| `Time` | `AnimNotify` | `string Name; public float Time` | `YamaEngine/Animation/AnimationCore.cs` | 146 |
| `Time` | `CameraCut` | `float Time` | `YamaEngine/Animation/SequencerSystem.cs` | 514 |
| `Time` | `FloatKey` | `float Time` | `YamaEngine/Animation/SequencerSystem.cs` | 123 |
| `Time` | `FloatKeyframe` | `float Time` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 246 |
| `Time` | `InstanceData` | `float Time` | `YamaEngine/Animation/AnimationNodeScript.cs` | 78 |
| `Time` | `MotionMatchingFrame` | `float Time` | `YamaEngine/Animation/MotionMatchingReal.cs` | 404 |
| `Time` | `QuatKey` | `float Time` | `YamaEngine/Animation/SequencerSystem.cs` | 159 |
| `Time` | `QuaternionKeyframe` | `float Time` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 264 |
| `Time` | `SequencerEvent` | `float Time` | `YamaEngine/Animation/SequencerSystem.cs` | 455 |
| `Time` | `Vector3Key` | `float Time` | `YamaEngine/Animation/SequencerSystem.cs` | 143 |
| `Time` | `Vector3Keyframe` | `float Time` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 255 |
| `TimeRemapCurve` | `AnimSequencePlayerNode` | `List<Vector2> TimeRemapCurve` | `YamaEngine/Animation/AnimPoseNode.cs` | 50 |
| `TimeScale` | `SequenceSection` | `float TimeScale = 1f` | `YamaEngine/Animation/SequencerSystem.cs` | 339 |
| `TimeSeconds` | `AnimStateHistory` | `readonly float TimeSeconds` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 205 |
| `TimeSeconds` | `AnimationEvent` | `float TimeSeconds` | `YamaEngine/Animation/AnimationClip.cs` | 56 |
| `TimeSeconds` | `BranchPoint` | `float TimeSeconds` | `YamaEngine/Animation/AnimMontageSystem.cs` | 113 |
| `TimeSinceLastSearch` | `MotionMatchingSolver` | `float TimeSinceLastSearch` | `YamaEngine/Animation/MotionMatchingReal.cs` | 840 |
| `Timer` | `InertializationData` | `float Timer` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 904 |
| `To` | `AnimBlueprintTransitionData` | `string To` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 126 |
| `To` | `FloatTween` | `float From, To` | `YamaEngine/Animation/TweenEngine.cs` | 299 |
| `To` | `TweenEngine` | `static ITween To(float from, float to, float duration, Action<float> onUpdate)` | `YamaEngine/Animation/TweenEngine.cs` | 88 |
| `To` | `TweenEngine` | `static ITween To(System.Numerics.Vector2 from, System.Numerics.Vector2 to, float duration, Action<System.Numerics.Vector2> onUpdate)` | `YamaEngine/Animation/TweenEngine.cs` | 103 |
| `To` | `TweenEngine` | `static ITween To(System.Numerics.Vector3 from, System.Numerics.Vector3 to, float duration, Action<System.Numerics.Vector3> onUpdate)` | `YamaEngine/Animation/TweenEngine.cs` | 112 |
| `To` | `TweenEngine` | `static ITween To(System.Numerics.Vector4 from, System.Numerics.Vector4 to, float duration, Action<System.Numerics.Vector4> onUpdate)` | `YamaEngine/Animation/TweenEngine.cs` | 121 |
| `To` | `Vector2Tween` | `System.Numerics.Vector2 From, To` | `YamaEngine/Animation/TweenEngine.cs` | 313 |
| `To` | `Vector3Tween` | `System.Numerics.Vector3 From, To` | `YamaEngine/Animation/TweenEngine.cs` | 329 |
| `To` | `Vector4Tween` | `System.Numerics.Vector4 From, To` | `YamaEngine/Animation/TweenEngine.cs` | 345 |
| `ToFloatArray` | `MotionMatchingFeature` | `float[] ToFloatArray()` | `YamaEngine/Animation/MotionMatchingReal.cs` | 239 |
| `ToFloatArray` | `TrajectoryPoint` | `float[] ToFloatArray()` | `YamaEngine/Animation/MotionMatchingReal.cs` | 167 |
| `ToMatrix` | `BonePose` | `Matrix4x4 ToMatrix()` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 148 |
| `ToMatrix` | `Transform` | `Matrix4x4 ToMatrix()` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 71 |
| `ToState` | `AnimTransition` | `string ToState` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 154 |
| `ToState` | `AnimationTransition` | `string ToState` | `YamaEngine/Animation/AnimationStateMachine.cs` | 217 |
| `ToString` | `AnimationCompressionStats` | `override string ToString()` | `YamaEngine/Animation/AnimationSystem.cs` | 782 |
| `ToString` | `AnimatorParameter` | `override string ToString()` | `YamaEngine/Animation/AnimationStateMachine.cs` | 59 |
| `ToString` | `Bone` | `override string ToString()` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 333 |
| `Tolerance` | `CCDIKSolverReal` | `float Tolerance` | `YamaEngine/Animation/IKSolverReal.cs` | 683 |
| `Tolerance` | `FABRIKSolverReal` | `float Tolerance` | `YamaEngine/Animation/IKSolverReal.cs` | 416 |
| `Tolerance` | `IKSolver` | `float Tolerance` | `YamaEngine/Animation/IKSolverSystem.cs` | 214 |
| `TotalCompressed` | `AnimationCompressionStats` | `int TotalCompressed` | `YamaEngine/Animation/AnimationSystem.cs` | 779 |
| `TotalDimensions` | `FeatureSet` | `int TotalDimensions` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 117 |
| `TotalFeatureCount` | `VelocityFeatures` | `float TotalFeatureCount` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 99 |
| `TotalFrames` | `MotionDatabase` | `int TotalFrames` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 552 |
| `TotalFrames` | `MovieRenderJob` | `int TotalFrames` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 314 |
| `TotalLength` | `IKJointChain` | `float TotalLength` | `YamaEngine/Animation/IKSolverSystem.cs` | 117 |
| `TotalOriginal` | `AnimationCompressionStats` | `int TotalOriginal` | `YamaEngine/Animation/AnimationSystem.cs` | 778 |
| `TotalTrajectoryPoints` | `MotionMatchConfig` | `int TotalTrajectoryPoints` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 232 |
| `TrackSpeed` | `HeadLookIKConfig` | `float TrackSpeed` | `YamaEngine/Animation/IKSolverSystem.cs` | 1102 |
| `Tracks` | `AnimationClip` | `List<BoneAnimationTrack> Tracks` | `YamaEngine/Animation/AnimationClip.cs` | 167 |
| `Tracks` | `AnimationClipReal` | `List<BoneTrack> Tracks` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1175 |
| `Trajectory` | `FeatureSet` | `TrajectoryFeatures Trajectory` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 108 |
| `Trajectory` | `MotionMatchingFeature` | `MotionMatchingTrajectory Trajectory` | `YamaEngine/Animation/MotionMatchingReal.cs` | 233 |
| `TrajectoryFeatures` | `TrajectoryFeatures` | `TrajectoryFeatures(int pointCount)` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 53 |
| `TrajectoryPointWeights` | `FeatureWeights` | `float[] TrajectoryPointWeights` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 178 |
| `TrajectoryWeight` | `FeatureWeights` | `float TrajectoryWeight` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 169 |
| `TransferRootMotion` | `Retargeter` | `bool TransferRootMotion` | `YamaEngine/Animation/AnimationRetargeting.cs` | 172 |
| `Transform` | `Transform` | `static readonly Transform Identity = new Transform(` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 58 |
| `Transform` | `Transform` | `Transform(Vector3 translation, Quaternion rotation, Vector3 scale)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 62 |
| `TransformBoneGraphNode` | `BoneTransformEntry` | `TransformBoneGraphNode()` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 642 |
| `TransitionCondition` | `TransitionCondition` | `TransitionCondition()` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 127 |
| `TransitionCondition` | `TransitionCondition` | `TransitionCondition(string paramName, ConditionOperator op, float threshold)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 129 |
| `TransitionCondition` | `TransitionCondition` | `TransitionCondition(string paramName, ConditionOperator op, int threshold)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 136 |
| `TransitionCondition` | `TransitionCondition` | `TransitionCondition(string paramName, ConditionOperator op, bool threshold)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 143 |
| `TransitionDuration` | `AnimationTransition` | `float TransitionDuration` | `YamaEngine/Animation/AnimationStateMachine.cs` | 223 |
| `TransitionOffset` | `AnimationTransition` | `float TransitionOffset` | `YamaEngine/Animation/AnimationStateMachine.cs` | 227 |
| `TransitionProgress` | `AnimStateMachineNode` | `float TransitionProgress` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 444 |
| `TransitionProgress` | `AnimationStateMachine` | `float TransitionProgress` | `YamaEngine/Animation/AnimationStateMachine.cs` | 334 |
| `TransitionProgress` | `AnimatorController` | `float TransitionProgress` | `YamaEngine/Animation/AnimationStateMachine.cs` | 702 |
| `TransitionRule` | `AnimTransition` | `AnimTransitionRuleDelegate? TransitionRule` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 157 |
| `Transitions` | `AnimState` | `List<AnimTransition> Transitions = new List<AnimTransition>()` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 67 |
| `Transitions` | `AnimStateMachineNode` | `List<AnimTransition> Transitions` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 411 |
| `Transitions` | `AnimStateReal` | `List<AnimTransitionReal> Transitions` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 420 |
| `Transitions` | `AnimationBlueprintAsset` | `List<AnimBlueprintTransitionData> Transitions` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 152 |
| `Transitions` | `AnimationState` | `List<AnimationTransition> Transitions` | `YamaEngine/Animation/AnimationStateMachine.cs` | 254 |
| `Translation` | `AnimModifyBoneNode` | `Vector3 Translation` | `YamaEngine/Animation/AnimPoseNode.cs` | 485 |
| `Translation` | `BoneTransform` | `Vector3 Translation` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 218 |
| `Translation` | `Transform` | `Vector3 Translation` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 54 |
| `TranslationKeys` | `BoneAnimationTrack` | `List<VectorKeyframe> TranslationKeys` | `YamaEngine/Animation/AnimationClip.cs` | 103 |
| `TranslationMode` | `AnimModifyBoneNode` | `AnimModifyBoneMode TranslationMode` | `YamaEngine/Animation/AnimPoseNode.cs` | 499 |
| `TranslationSpace` | `AnimModifyBoneNode` | `AnimModifyBoneSpace TranslationSpace` | `YamaEngine/Animation/AnimPoseNode.cs` | 494 |
| `Translations` | `AnimPoseOutput` | `Vector3[] Translations` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 90 |
| `Translations` | `PoseEntry` | `Vector3[] Translations` | `YamaEngine/Animation/PoseAssetSystem.cs` | 28 |
| `Tree` | `MotionMatchingDatabase` | `KDTree? Tree` | `YamaEngine/Animation/MotionMatchingReal.cs` | 725 |
| `Triangulate` | `BlendEntry2D` | `void Triangulate()` | `YamaEngine/Animation/BlendTreeReal.cs` | 369 |
| `Trigger` | `AnimParameter` | `static AnimParameter Trigger(string name)` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 58 |
| `Trigger` | `AnimatorParameter` | `static AnimatorParameter Trigger(string name)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 46 |
| `TriggerCondition` | `BranchPoint` | `Func<MontageInstance, bool>? TriggerCondition` | `YamaEngine/Animation/AnimMontageSystem.cs` | 119 |
| `TriggerConsumed` | `AnimParameter` | `bool TriggerConsumed` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 39 |
| `TriggerValue` | `AnimatorParameter` | `bool TriggerValue` | `YamaEngine/Animation/AnimationStateMachine.cs` | 29 |
| `TruePose` | `AnimBlendByBoolNode` | `AnimNodeBase? TruePose` | `YamaEngine/Animation/AnimBlendNode.cs` | 122 |
| `TryGetLocalTime` | `SequenceSection` | `bool TryGetLocalTime(float sequenceTime, out float localTime)` | `YamaEngine/Animation/SequencerSystem.cs` | 346 |
| `TwistAxis` | `RotationLimitConstraint` | `Vector3 TwistAxis` | `YamaEngine/Animation/AnimationRigging.cs` | 176 |
| `TwistMax` | `RotationLimitConstraint` | `float TwistMax` | `YamaEngine/Animation/AnimationRigging.cs` | 180 |
| `TwistMin` | `RotationLimitConstraint` | `float TwistMin` | `YamaEngine/Animation/AnimationRigging.cs` | 178 |
| `TwoBoneIKSolver` | `TwoBoneIKSolver` | `TwoBoneIKSolver()` | `YamaEngine/Animation/IKSolverSystem.cs` | 287 |
| `TwoBoneIKSolver` | `TwoBoneIKSolver` | `TwoBoneIKSolver(float upperLength, float lowerLength)` | `YamaEngine/Animation/IKSolverSystem.cs` | 292 |
| `TwoBoneSolver` | `IKGraphNode` | `TwoBoneIKSolverReal TwoBoneSolver` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 524 |
| `Type` | `AnimBlueprintParameterData` | `AnimatorParameterType Type` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 31 |
| `Type` | `AnimNodeScriptVariable` | `AnimNodeScriptVariableType Type` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 43 |
| `Type` | `AnimParameter` | `AnimParameterType Type` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 32 |
| `Type` | `AnimTransitionReal` | `TransitionType Type` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 255 |
| `Type` | `AnimationTrack` | `override TrackType Type` | `YamaEngine/Animation/SequencerSystem.cs` | 653 |
| `Type` | `AnimatorParameter` | `AnimatorParameterType Type` | `YamaEngine/Animation/AnimationStateMachine.cs` | 23 |
| `Type` | `AudioTrack` | `override TrackType Type` | `YamaEngine/Animation/SequencerSystem.cs` | 580 |
| `Type` | `BlendTree` | `BlendTreeType Type` | `YamaEngine/Animation/BlendTree.cs` | 68 |
| `Type` | `CameraTrack` | `override TrackType Type` | `YamaEngine/Animation/SequencerSystem.cs` | 508 |
| `Type` | `EventTrack` | `override TrackType Type` | `YamaEngine/Animation/SequencerSystem.cs` | 450 |
| `Type` | `IKSolver` | `string Type` | `YamaEngine/Animation/IKSolverSystem.cs` | 237 |
| `Type` | `MaterialTrack` | `override TrackType Type` | `YamaEngine/Animation/SequencerSystem.cs` | 705 |
| `Type` | `ParticleTrack` | `override TrackType Type` | `YamaEngine/Animation/SequencerSystem.cs` | 734 |
| `Type` | `PropertyTrack` | `override TrackType Type` | `YamaEngine/Animation/SequencerSystem.cs` | 429 |
| `Type` | `SceneTrack` | `override TrackType Type` | `YamaEngine/Animation/SequencerSystem.cs` | 779 |
| `Type` | `SequencerTrack` | `abstract TrackType Type` | `YamaEngine/Animation/SequencerSystem.cs` | 372 |
| `Type` | `SubSequenceTrack` | `override TrackType Type` | `YamaEngine/Animation/SequencerSystem.cs` | 814 |
| `Type` | `TransformTrack` | `override TrackType Type` | `YamaEngine/Animation/SequencerSystem.cs` | 392 |
| `UnregisterAnimator` | `AnimationSystem` | `void UnregisterAnimator(Animator animator)` | `YamaEngine/Animation/AnimationSystem.cs` | 657 |
| `UpAxis` | `AimConstraint` | `Vector3 UpAxis` | `YamaEngine/Animation/AnimationRigging.cs` | 114 |
| `UpVector` | `LookAtConstraint` | `Vector3 UpVector` | `YamaEngine/Animation/AnimationRigging.cs` | 56 |
| `Update` | `AnimationRuntime` | `void Update(float deltaTime)` | `YamaEngine/Animation/AnimationRuntime.cs` | 141 |
| `Update` | `AnimationStateMachine` | `SkeletonPose Update(Skeleton skeleton, float dt,` | `YamaEngine/Animation/AnimationStateMachine.cs` | 494 |
| `Update` | `AnimationSystem` | `void Update(float dt)` | `YamaEngine/Animation/AnimationSystem.cs` | 691 |
| `Update` | `AnimationUpdateSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Animation/AnimationSystem.cs` | 576 |
| `Update` | `Animator` | `void Update(float deltaTime)` | `YamaEngine/Animation/AnimationSystem.cs` | 122 |
| `Update` | `AnimatorController` | `SkeletonPose Update(float dt)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 799 |
| `Update` | `EcsAnimationBridge` | `void Update(float deltaTime)` | `YamaEngine/Animation/EcsAnimationBridge.cs` | 75 |
| `Update` | `InertializationData` | `void Update(float deltaTime)` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 936 |
| `Update` | `InstanceData` | `void Update(float dt, RigPose bindPose, Matrix4x4[] bindInv)` | `YamaEngine/Animation/AnimationNodeScript.cs` | 99 |
| `Update` | `MontageInstance` | `void Update(float deltaTime)` | `YamaEngine/Animation/AnimMontageSystem.cs` | 419 |
| `Update` | `MotionMatchingSolver` | `SkeletonPose? Update(float dt, MotionMatchingFeature currentFeature,` | `YamaEngine/Animation/MotionMatchingReal.cs` | 967 |
| `Update` | `SequenceRecorder` | `void Update(float deltaTime)` | `YamaEngine/Animation/SequencerSystem.cs` | 1053 |
| `Update` | `SequencerPlayer` | `void Update(float deltaTime)` | `YamaEngine/Animation/SequencerSystem.cs` | 960 |
| `Update` | `SequencerSystem` | `void Update(float deltaTime)` | `YamaEngine/Animation/SequencerSystem.cs` | 1452 |
| `Update` | `SkinnedMeshAnimatorComponent` | `void Update(float deltaTime, SceneObject owner)` | `YamaEngine/Animation/SkinnedMeshAnimatorComponent.cs` | 47 |
| `Update` | `TweenEngine` | `static void Update(double deltaTime)` | `YamaEngine/Animation/TweenEngine.cs` | 23 |
| `UpdateStateMachines` | `EcsAnimationBridge` | `void UpdateStateMachines(float deltaTime)` | `YamaEngine/Animation/EcsAnimationBridge.cs` | 170 |
| `UpperBody` | `AvatarMask` | `static AvatarMask UpperBody(Skeleton skeleton, string pelvisBoneName)` | `YamaEngine/Animation/AnimationStateMachine.cs` | 179 |
| `UpperBoneLength` | `TwoBoneIKSolver` | `float UpperBoneLength` | `YamaEngine/Animation/IKSolverSystem.cs` | 276 |
| `UpperBoneName` | `AnimIKNode` | `string UpperBoneName` | `YamaEngine/Animation/AnimPoseNode.cs` | 670 |
| `UseAngleLimits` | `CCDIKSolver` | `bool UseAngleLimits` | `YamaEngine/Animation/IKSolverSystem.cs` | 611 |
| `UseArcLengthParameterization` | `SplineIKSolver` | `bool UseArcLengthParameterization` | `YamaEngine/Animation/IKSolverSystem.cs` | 751 |
| `UseBlendTree` | `AnimBlueprintStateData` | `bool UseBlendTree` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 94 |
| `UseComponentSpace` | `LookAtIKSolver` | `bool UseComponentSpace` | `YamaEngine/Animation/IKSolverReal.cs` | 297 |
| `UseParallelStates` | `AnimStateMachineReal` | `bool UseParallelStates` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 572 |
| `UseSnapshot` | `PoseSnapshotGraphNode` | `bool UseSnapshot` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 994 |
| `UseUpVector` | `LookAtConstraint` | `bool UseUpVector` | `YamaEngine/Animation/AnimationRigging.cs` | 57 |
| `UserData` | `BaseTween` | `object? UserData` | `YamaEngine/Animation/TweenEngine.cs` | 249 |
| `UsesSlot` | `MontageInstance` | `bool UsesSlot(string slotName)` | `YamaEngine/Animation/AnimMontageSystem.cs` | 620 |
| `Validate` | `AnimationRig` | `bool Validate(Skeleton skeleton, out List<string> errors)` | `YamaEngine/Animation/AnimationRigging.cs` | 292 |
| `Value` | `FloatKey` | `float Value` | `YamaEngine/Animation/SequencerSystem.cs` | 125 |
| `Value` | `FloatKeyframe` | `float Value` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 247 |
| `Value` | `QuatKey` | `Quaternion Value` | `YamaEngine/Animation/SequencerSystem.cs` | 160 |
| `Value` | `QuaternionKeyframe` | `Quaternion Value` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 265 |
| `Value` | `Vector3Key` | `Vector3 Value` | `YamaEngine/Animation/SequencerSystem.cs` | 144 |
| `Value` | `Vector3Keyframe` | `Vector3 Value` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 256 |
| `Variables` | `AnimInstance` | `Dictionary<string, AnimNodeScriptVariable> Variables` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 374 |
| `Variables` | `AnimNodeScript` | `List<AnimNodeScriptVariable> Variables` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 287 |
| `Vector3Key` | `Vector3Key` | `Vector3Key(float time, Vector3 value, SequencerInterpolation mode = SequencerInterpolation.Bezier)` | `YamaEngine/Animation/SequencerSystem.cs` | 149 |
| `Vector3Value` | `AnimNodeScriptVariable` | `Vector3 Vector3Value` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 49 |
| `Velocity` | `FeatureSet` | `VelocityFeatures Velocity` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 114 |
| `Velocity` | `TrajectoryPoint` | `Vector3 Velocity` | `YamaEngine/Animation/MotionMatchingReal.cs` | 35 |
| `VelocityWeight` | `FeatureWeights` | `float VelocityWeight` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 175 |
| `VelocityXZ` | `TrajectoryFeatures` | `Vector2[] VelocityXZ` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 45 |
| `Version` | `AnimationClip` | `int Version` | `YamaEngine/Animation/AnimationClip.cs` | 148 |
| `VideoBitrateKbps` | `MovieRenderSettings` | `int VideoBitrateKbps = 0` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 213 |
| `VideoCodec` | `MovieRenderSettings` | `MovieVideoCodec VideoCodec = MovieVideoCodec.H264` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 211 |
| `VideoGopSize` | `MovieRenderSettings` | `int VideoGopSize = 0` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 215 |
| `WasInState` | `AnimStateMachine` | `bool WasInState(string name)` | `YamaEngine/Animation/AnimationCore.cs` | 223 |
| `Weight` | `AdditiveBlendNode` | `float Weight` | `YamaEngine/Animation/BlendTreeReal.cs` | 1000 |
| `Weight` | `AnimLayerBlendInfo` | `float Weight` | `YamaEngine/Animation/AnimBlendNode.cs` | 610 |
| `Weight` | `AnimNode` | `float Weight = 1f, Speed = 1f` | `YamaEngine/Animation/AnimationNodeScript.cs` | 10 |
| `Weight` | `AnimationLayer` | `float Weight` | `YamaEngine/Animation/AnimationStateMachine.cs` | 661 |
| `Weight` | `BlendLayer` | `float Weight` | `YamaEngine/Animation/BlendTreeReal.cs` | 833 |
| `Weight` | `BoneTransformEntry` | `float Weight` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 634 |
| `Weight` | `CCDIKSolverReal` | `float Weight` | `YamaEngine/Animation/IKSolverReal.cs` | 689 |
| `Weight` | `FABRIKSolverReal` | `float Weight` | `YamaEngine/Animation/IKSolverReal.cs` | 419 |
| `Weight` | `FootIKConfig` | `float Weight` | `YamaEngine/Animation/IKSolverSystem.cs` | 982 |
| `Weight` | `HandIKConfig` | `float Weight` | `YamaEngine/Animation/IKSolverSystem.cs` | 1023 |
| `Weight` | `IKJoint` | `float Weight` | `YamaEngine/Animation/IKSolverSystem.cs` | 91 |
| `Weight` | `IKSolver` | `float Weight` | `YamaEngine/Animation/IKSolverSystem.cs` | 217 |
| `Weight` | `LookAtIKSolver` | `float Weight` | `YamaEngine/Animation/IKSolverReal.cs` | 294 |
| `Weight` | `ParallelStateEntry` | `float Weight` | `YamaEngine/Animation/AnimStateMachineReal.cs` | 542 |
| `Weight` | `RigConstraint` | `float Weight` | `YamaEngine/Animation/AnimationRigging.cs` | 40 |
| `Weight` | `SpringIKSolver` | `float Weight` | `YamaEngine/Animation/IKSolverReal.cs` | 951 |
| `Weight` | `TwoBoneIKSolverReal` | `float Weight` | `YamaEngine/Animation/IKSolverReal.cs` | 72 |
| `Weight3` | `BoneWeight` | `float Weight0, Weight1, Weight2, Weight3` | `YamaEngine/Animation/AnimationCore.cs` | 10 |
| `WeightParam` | `BoneTransformEntry` | `string? WeightParam` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 640 |
| `WeightParam` | `IKGraphNode` | `string? WeightParam` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 537 |
| `WeightParameter` | `AdditiveBlendGraphNode` | `string? WeightParameter` | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 479 |
| `WeightParameter` | `AdditiveBlendNode` | `string? WeightParameter` | `YamaEngine/Animation/BlendTreeReal.cs` | 1002 |
| `WeightedDistance` | `MotionMatchingFeature` | `static float WeightedDistance(float[] a, float[] b, float[]? weights)` | `YamaEngine/Animation/MotionMatchingReal.cs` | 287 |
| `Weights` | `AnimPoseBlendNode` | `List<float> Weights` | `YamaEngine/Animation/AnimPoseNode.cs` | 156 |
| `Weights` | `MotionMatchConfig` | `FeatureWeights Weights` | `YamaEngine/Animation/MotionMatchingSystem.cs` | 220 |
| `Width` | `CapturedFrame` | `int Width` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 363 |
| `Width` | `MovieRenderSettings` | `int Width = 1920` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 201 |
| `Width` | `MovieRenderer` | `int Width = 1920` | `YamaEngine/Animation/SequencerSystem.cs` | 1092 |
| `Width` | `RenderPassRequest` | `int Width` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1142 |
| `WorldPosition` | `AudioTrack` | `Vector3 WorldPosition` | `YamaEngine/Animation/SequencerSystem.cs` | 591 |
| `WorldToLocal` | `IKSolverUtilities` | `static Quaternion WorldToLocal(Quaternion worldRot, Quaternion parentWorldRot)` | `YamaEngine/Animation/IKSolverReal.cs` | 1223 |
| `WorldToLocal` | `SkeletonPose` | `void WorldToLocal()` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 662 |
| `WrapMode` | `AnimationClip` | `WrapMode WrapMode` | `YamaEngine/Animation/AnimationClip.cs` | 166 |
| `WrapTime` | `KeyframeInterpolation` | `static float WrapTime(float time, float startTime, float endTime, ExtrapolationMode mode)` | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1071 |
| `WristIndex` | `HandIKConfig` | `int WristIndex` | `YamaEngine/Animation/IKSolverSystem.cs` | 1020 |
| `Write` | `AnimationClip` | `void Write(string path)` | `YamaEngine/Animation/AnimationClip.cs` | 342 |
| `WriteToSkeletonPose` | `AnimPoseOutput` | `void WriteToSkeletonPose(Skeleton skeleton, SkeletonPose pose)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 153 |
| `X` | `AnimBlueprintBlendChildData` | `float X` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 52 |
| `X` | `Vector3Curve` | `FloatCurve X` | `YamaEngine/Animation/SequencerSystem.cs` | 256 |
| `Y` | `AnimBlueprintBlendChildData` | `float Y` | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 53 |
| `Y` | `Vector3Curve` | `FloatCurve Y` | `YamaEngine/Animation/SequencerSystem.cs` | 257 |
| `YoYo` | `BaseTween` | `bool YoYo` | `YamaEngine/Animation/TweenEngine.cs` | 241 |
| `Z` | `Vector3Curve` | `FloatCurve Z` | `YamaEngine/Animation/SequencerSystem.cs` | 258 |
| `_cachedFrame` | `BlendNode` | `float _cachedFrame = -1f` | `YamaEngine/Animation/BlendTreeReal.cs` | 72 |
| `_cachedPose` | `BlendNode` | `SkeletonPose? _cachedPose` | `YamaEngine/Animation/BlendTreeReal.cs` | 71 |
| `_delayRemaining` | `BaseTween` | `float _delayRemaining` | `YamaEngine/Animation/TweenEngine.cs` | 253 |
| `_elapsed` | `BaseTween` | `float _elapsed` | `YamaEngine/Animation/TweenEngine.cs` | 251 |
| `_started` | `BaseTween` | `bool _started` | `YamaEngine/Animation/TweenEngine.cs` | 252 |
| `bAutoplay` | `AnimState` | `bool bAutoplay` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 81 |
| `bCopyRotation` | `AnimCopyBoneNode` | `bool bCopyRotation` | `YamaEngine/Animation/AnimPoseNode.cs` | 600 |
| `bCopyScale` | `AnimCopyBoneNode` | `bool bCopyScale` | `YamaEngine/Animation/AnimPoseNode.cs` | 603 |
| `bCopyTranslation` | `AnimCopyBoneNode` | `bool bCopyTranslation` | `YamaEngine/Animation/AnimPoseNode.cs` | 597 |
| `bEnableCaching` | `AnimGraphEvaluator` | `bool bEnableCaching` | `YamaEngine/Animation/AnimGraphEvaluator.cs` | 38 |
| `bEnableLazyEvaluation` | `AnimGraphEvaluator` | `bool bEnableLazyEvaluation` | `YamaEngine/Animation/AnimGraphEvaluator.cs` | 41 |
| `bEnableRootMotion` | `AnimRootMotionNode` | `bool bEnableRootMotion` | `YamaEngine/Animation/AnimPoseNode.cs` | 966 |
| `bInterruptionEnabled` | `AnimTransition` | `bool bInterruptionEnabled` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 166 |
| `bLoop` | `AnimBlendSpaceNode` | `bool bLoop` | `YamaEngine/Animation/AnimBlendNode.cs` | 47 |
| `bLoop` | `AnimSequencePlayerNode` | `bool bLoop` | `YamaEngine/Animation/AnimPoseNode.cs` | 44 |
| `bLoop` | `AnimState` | `bool bLoop` | `YamaEngine/Animation/AnimStateMachineNode.cs` | 78 |
| `bNormalizeWeights` | `AnimPoseBlendNode` | `bool bNormalizeWeights` | `YamaEngine/Animation/AnimPoseNode.cs` | 159 |
| `new` | `AnimNode` | `List<AnimNode> Inputs = new()` | `YamaEngine/Animation/AnimationNodeScript.cs` | 8 |
| `new` | `AnimNode` | `List<(float pos, string name)> BlendPositions = new()` | `YamaEngine/Animation/AnimationNodeScript.cs` | 9 |
| `new` | `AnimPoseOutput` | `Dictionary<string, float> Curves = new(StringComparer.OrdinalIgnoreCase)` | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 99 |
| `new` | `AnimationClipCore` | `Dictionary<int, Vector3[]> PositionKeys = new()` | `YamaEngine/Animation/AnimationCore.cs` | 71 |
| `new` | `AnimationClipCore` | `Dictionary<int, Quaternion[]> RotationKeys = new()` | `YamaEngine/Animation/AnimationCore.cs` | 72 |
| `new` | `AnimationClipCore` | `Dictionary<int, Vector3[]> ScaleKeys = new()` | `YamaEngine/Animation/AnimationCore.cs` | 73 |
| `new` | `AnimationClipCore` | `bool HasEvents; public List<AnimEvent> Events = new()` | `YamaEngine/Animation/AnimationCore.cs` | 74 |
| `new` | `AnimationTrack` | `FloatCurve WeightCurve = new()` | `YamaEngine/Animation/SequencerSystem.cs` | 660 |
| `new` | `AudioTrack` | `FloatCurve VolumeCurve = new()` | `YamaEngine/Animation/SequencerSystem.cs` | 587 |
| `new` | `CameraCut` | `readonly List<CameraCut> Cuts = new()` | `YamaEngine/Animation/SequencerSystem.cs` | 524 |
| `new` | `LevelSequence` | `readonly List<SequencerTrack> Tracks = new()` | `YamaEngine/Animation/SequencerSystem.cs` | 863 |
| `new` | `LevelSequence` | `T AddTrack<T>(string name) where T : SequencerTrack, new()` | `YamaEngine/Animation/SequencerSystem.cs` | 881 |
| `new` | `MaterialTrack` | `readonly Dictionary<string, Action<float>> ScalarBindings = new()` | `YamaEngine/Animation/SequencerSystem.cs` | 708 |
| `new` | `MaterialTrack` | `readonly Dictionary<string, FloatCurve> ScalarCurves = new()` | `YamaEngine/Animation/SequencerSystem.cs` | 710 |
| `new` | `MaterialTrack` | `readonly Dictionary<string, Action<Vector3>> VectorBindings = new()` | `YamaEngine/Animation/SequencerSystem.cs` | 712 |
| `new` | `MaterialTrack` | `readonly Dictionary<string, Vector3Curve> VectorCurves = new()` | `YamaEngine/Animation/SequencerSystem.cs` | 714 |
| `new` | `MovieRenderJob` | `MovieRenderSettings Settings = new()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 283 |
| `new` | `MovieRenderJob` | `readonly HashSet<MovieRenderPassType> Passes = new()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 289 |
| `new` | `MovieRenderJob` | `readonly List<string> AovNames = new()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 291 |
| `new` | `MovieRenderSettings` | `MovieBakeSettings Bake = new()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 221 |
| `new` | `MovieRenderSettings` | `MovieQualitySettings Quality = new()` | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 223 |
| `new` | `PropertyTrack` | `FloatCurve Curve = new()` | `YamaEngine/Animation/SequencerSystem.cs` | 434 |
| `new` | `SceneTrack` | `readonly List<int> TargetEntityIds = new()` | `YamaEngine/Animation/SequencerSystem.cs` | 782 |
| `new` | `SequencerEvent` | `readonly List<SequencerEvent> Events = new()` | `YamaEngine/Animation/SequencerSystem.cs` | 463 |
| `new` | `SequencerTrack` | `readonly List<SequenceSection> Sections = new()` | `YamaEngine/Animation/SequencerSystem.cs` | 378 |
| `new` | `TransformTrack` | `Vector3Curve Position = new()` | `YamaEngine/Animation/SequencerSystem.cs` | 400 |
| `new` | `TransformTrack` | `QuaternionCurve Rotation = new()` | `YamaEngine/Animation/SequencerSystem.cs` | 402 |
| `new` | `TransformTrack` | `Vector3Curve Scale = new()` | `YamaEngine/Animation/SequencerSystem.cs` | 404 |
| `nodes` | `KDTree` | `MotionMatchingFrame? Frame; // Only for leaf nodes` | `YamaEngine/Animation/MotionMatchingReal.cs` | 442 |
| `static` | `PoseMath` | `static (Quaternion swing, Quaternion twist) DecomposeSwingTwist(Quaternion q, Vector3 axis)` | `YamaEngine/Animation/AnimationSystem.cs` | 485 |
| `time` | `TrajectoryPoint` | `float Time; // Relative to current time (negative = past, positive = future)` | `YamaEngine/Animation/MotionMatchingReal.cs` | 37 |
