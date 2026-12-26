# 深度说明 · Animation

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 40 |
| 类型声明 | 374 |
| 公开/受保护成员 | 2682 |
| 源码行数 | 28386 |
| 命名空间 | 7 |
| 外部 using 命名空间 | 18 |
| 平均成员/类型 | 7.17 |

---

## 结构画像

本组共 374 个类型声明，类型形态分布：`class` 281、`struct` 45、`enum` 41、`interface` 4、`record` 3。
公开/受保护成员 2682 个，平均每个类型 7.17 个。
命名空间分布：`YamaEngine.Animation` 288、`YamaEngine.Animation.ControlRig` 23、`YamaEngine.Animation.RuntimeGraph` 21、`YamaEngine.Animation.BlendSpaces` 15、`YamaEngine.Animation.FootIK` 10、`YamaEngine.Animation.FullBodyIKSystem` 9、`YamaEngine.Animation.Montage` 8。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1758 | 22 | 154 |
| `YamaEngine/Animation/SequencerSystem.cs` | 1489 | 31 | 175 |
| `YamaEngine/Animation/IKSolverSystem.cs` | 1481 | 15 | 124 |
| `YamaEngine/Animation/PoseEvaluationReal.cs` | 1353 | 16 | 136 |
| `YamaEngine/Animation/BlendTreeReal.cs` | 1306 | 16 | 100 |
| `YamaEngine/Animation/MotionMatchingSystem.cs` | 1278 | 13 | 118 |
| `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1257 | 18 | 130 |
| `YamaEngine/Animation/IKSolverReal.cs` | 1238 | 8 | 59 |
| `YamaEngine/Animation/AnimGraphRuntime.cs` | 1159 | 21 | 122 |
| `YamaEngine/Animation/AnimStateMachineReal.cs` | 1096 | 11 | 110 |
| `YamaEngine/Animation/AnimationSystem.cs` | 1093 | 9 | 77 |
| `YamaEngine/Animation/MotionMatchingReal.cs` | 1070 | 7 | 71 |
| `YamaEngine/Animation/AnimPoseNode.cs` | 1049 | 11 | 94 |
| `YamaEngine/Animation/AnimationStateMachine.cs` | 884 | 12 | 129 |
| `YamaEngine/Animation/AnimStateMachineNode.cs` | 872 | 7 | 72 |
| `YamaEngine/Animation/BlendSpaceSystem.cs` | 757 | 12 | 84 |
| `YamaEngine/Animation/AnimationRetargetingReal.cs` | 755 | 3 | 36 |
| `YamaEngine/Animation/FootIKSystem.cs` | 656 | 10 | 56 |
| `YamaEngine/Animation/AnimMontageSystem.cs` | 635 | 8 | 67 |
| `YamaEngine/Animation/AnimBlendNode.cs` | 618 | 6 | 51 |
| `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 613 | 9 | 81 |
| `YamaEngine/Animation/BlendTree.cs` | 487 | 3 | 21 |
| `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 474 | 11 | 54 |
| `YamaEngine/Animation/AnimationClip.cs` | 452 | 9 | 42 |
| `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 438 | 10 | 68 |
| `YamaEngine/Animation/EcsAnimationBridge.cs` | 417 | 1 | 17 |
| `YamaEngine/Animation/BlendSpace3DSystem.cs` | 410 | 3 | 21 |
| `YamaEngine/Animation/FullBodyIK.cs` | 378 | 9 | 45 |
| `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 375 | 12 | 73 |
| `YamaEngine/Animation/TweenEngine.cs` | 359 | 8 | 58 |
| `YamaEngine/Animation/AnimationRigging.cs` | 357 | 6 | 39 |
| `YamaEngine/Animation/AnimationRetargeting.cs` | 355 | 4 | 27 |
| `YamaEngine/Animation/MontageNotifySystem.cs` | 295 | 8 | 42 |
| `YamaEngine/Animation/AnimGraphEvaluator.cs` | 257 | 1 | 7 |
| `YamaEngine/Animation/AnimationCore.cs` | 227 | 9 | 38 |
| `YamaEngine/Animation/PoseAssetSystem.cs` | 204 | 3 | 20 |
| `YamaEngine/Animation/AnimationNodeScript.cs` | 190 | 8 | 39 |
| `YamaEngine/Animation/AnimationRuntime.cs` | 183 | 2 | 13 |
| `YamaEngine/Animation/AnimationRenderBridge.cs` | 58 | 1 | 4 |
| `YamaEngine/Animation/SkinnedMeshAnimatorComponent.cs` | 53 | 1 | 8 |

## 行数最高的十个文件

- `YamaEngine/Animation/MovieRenderQueueSystem.cs` — 1758 行
- `YamaEngine/Animation/SequencerSystem.cs` — 1489 行
- `YamaEngine/Animation/IKSolverSystem.cs` — 1481 行
- `YamaEngine/Animation/PoseEvaluationReal.cs` — 1353 行
- `YamaEngine/Animation/BlendTreeReal.cs` — 1306 行
- `YamaEngine/Animation/MotionMatchingSystem.cs` — 1278 行
- `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` — 1257 行
- `YamaEngine/Animation/IKSolverReal.cs` — 1238 行
- `YamaEngine/Animation/AnimGraphRuntime.cs` — 1159 行
- `YamaEngine/Animation/AnimStateMachineReal.cs` — 1096 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Numerics` | 325 |
| `System.Collections.Generic` | 312 |
| `YamaEngine.Skinning` | 156 |
| `System.Runtime.CompilerServices` | 79 |
| `System.IO` | 65 |
| `YamaEngine.RHI` | 62 |
| `YamaEngine.ECS` | 41 |
| `System.IO.Compression` | 31 |
| `System.Text` | 31 |
| `YamaEngine.Audio` | 31 |
| `YamaEngine.Particles` | 31 |
| `System.Diagnostics` | 22 |
| `System.Threading` | 22 |
| `System.Text.Json` | 21 |
| `YamaEngine.Assets` | 13 |
| `System.Text.Json.Serialization` | 12 |
| `System.Linq` | 8 |
| `YamaEngine.Core` | 8 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EngineApplication` | 1 |
| `PathTracer` | 6 |
| `EntityComponentSystem` | 8 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Animation.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `AnimBlendSpaceNode` | `class` | 12 | `YamaEngine/Animation/AnimBlendNode.cs` | 29 |
| `AnimBlendByBoolNode` | `class` | 9 | `YamaEngine/Animation/AnimBlendNode.cs` | 116 |
| `AnimBlendByEnumNode` | `class` | 9 | `YamaEngine/Animation/AnimBlendNode.cs` | 240 |
| `AnimBlendByIntNode` | `class` | 9 | `YamaEngine/Animation/AnimBlendNode.cs` | 357 |
| `AnimLayeredBoneBlendNode` | `class` | 8 | `YamaEngine/Animation/AnimBlendNode.cs` | 466 |
| `AnimLayerBlendInfo` | `class` | 4 | `YamaEngine/Animation/AnimBlendNode.cs` | 604 |
| `AnimGraphEvaluator` | `class` | 7 | `YamaEngine/Animation/AnimGraphEvaluator.cs` | 23 |
| `AnimGraphNodeRealType` | `enum` | 0 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 27 |
| `AnimGraphContext` | `class` | 17 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 53 |
| `AnimGraphPin` | `class` | 5 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 149 |
| `AnimGraphNodeReal` | `class` | 10 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 173 |
| `ClipGraphNode` | `class` | 7 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 240 |
| `BlendSpace1DGraphNode` | `class` | 5 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 293 |
| `BlendSpace2DGraphNode` | `class` | 6 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 336 |
| `StateMachineGraphNode` | `class` | 4 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 381 |
| `LayeredBlendGraphNode` | `class` | 4 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 437 |
| `AdditiveBlendGraphNode` | `class` | 5 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 476 |
| `IKGraphNode` | `class` | 14 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 520 |
| `TransformBoneGraphNode` | `class` | 0 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 625 |
| `BoneTransformEntry` | `struct` | 9 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 628 |
| `SplineGraphNode` | `class` | 5 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 696 |
| `RagdollGraphNode` | `class` | 8 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 820 |
| `PoseSnapshotGraphNode` | `class` | 10 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 985 |
| `OutputGraphNode` | `class` | 2 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1063 |
| `AnimGraphInstance` | `class` | 19 | `YamaEngine/Animation/AnimGraphEvaluatorReal.cs` | 1092 |
| `EvaluationContext` | `class` | 8 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 36 |
| `AnimGraphNode` | `class` | 14 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 74 |
| `PoseNode` | `class` | 14 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 146 |
| `BlendNode` | `class` | 4 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 251 |
| `RuntimeGraphState` | `class` | 3 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 359 |
| `RuntimeGraphTransition` | `class` | 5 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 367 |
| `StateNode` | `class` | 9 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 379 |
| `SlotNode` | `class` | 6 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 527 |
| `AnimLayerBlendMode` | `enum` | 0 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 580 |
| `BoneMask` | `class` | 5 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 591 |
| `AnimLayer` | `class` | 4 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 637 |
| `LayerNode` | `class` | 3 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 649 |
| `RootMotionDelta` | `struct` | 4 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 707 |
| `RootMotionExtractor` | `class` | 1 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 729 |
| `RootMotionAccumulator` | `class` | 3 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 750 |
| `RuntimeAnimCurve` | `class` | 4 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 787 |
| `CurveBoneWeightDriver` | `class` | 8 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 833 |
| `AnimSyncGroup` | `class` | 11 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 889 |
| `AnimSyncGroupManager` | `class` | 4 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 984 |
| `RuntimeAnimGraph` | `class` | 6 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 1015 |
| `RuntimeGraphEvaluator` | `class` | 6 | `YamaEngine/Animation/AnimGraphRuntime.cs` | 1061 |
| `MontageSection` | `class` | 5 | `YamaEngine/Animation/AnimMontageSystem.cs` | 32 |
| `MontageSlot` | `class` | 2 | `YamaEngine/Animation/AnimMontageSystem.cs` | 57 |
| `MontageSegment` | `class` | 7 | `YamaEngine/Animation/AnimMontageSystem.cs` | 73 |
| `BranchPoint` | `class` | 4 | `YamaEngine/Animation/AnimMontageSystem.cs` | 110 |
| `AnimMontage` | `class` | 15 | `YamaEngine/Animation/AnimMontageSystem.cs` | 136 |
| `MontageSyncGroup` | `class` | 6 | `YamaEngine/Animation/AnimMontageSystem.cs` | 244 |
| `MontageInstanceState` | `enum` | 0 | `YamaEngine/Animation/AnimMontageSystem.cs` | 297 |
| `MontageInstance` | `class` | 28 | `YamaEngine/Animation/AnimMontageSystem.cs` | 314 |
| `AnimNodeScriptVariableType` | `enum` | 0 | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 29 |
| `AnimNodeScriptVariable` | `class` | 11 | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 40 |
| `AnimPoseOutput` | `class` | 12 | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 84 |
| `AnimNodeBase` | `class` | 11 | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 186 |
| `AnimGraph` | `class` | 5 | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 237 |
| `AnimNodeScript` | `class` | 7 | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 275 |
| `AnimNodeScriptEventAction` | `class` | 3 | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 328 |
| `AnimInstance` | `class` | 28 | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 359 |
| `SkeletalMeshComponent` | `class` | 4 | `YamaEngine/Animation/AnimNodeScriptSystem.cs` | 602 |
| `AnimSequencePlayerNode` | `class` | 13 | `YamaEngine/Animation/AnimPoseNode.cs` | 32 |
| `AnimPoseBlendNode` | `class` | 9 | `YamaEngine/Animation/AnimPoseNode.cs` | 150 |
| `AnimSlotNode` | `class` | 8 | `YamaEngine/Animation/AnimPoseNode.cs` | 293 |
| `AnimApplyAdditiveNode` | `class` | 9 | `YamaEngine/Animation/AnimPoseNode.cs` | 371 |
| `AnimModifyBoneSpace` | `enum` | 0 | `YamaEngine/Animation/AnimPoseNode.cs` | 454 |
| `AnimModifyBoneMode` | `enum` | 0 | `YamaEngine/Animation/AnimPoseNode.cs` | 465 |
| `AnimModifyBoneNode` | `class` | 16 | `YamaEngine/Animation/AnimPoseNode.cs` | 479 |
| `AnimCopyBoneNode` | `class` | 11 | `YamaEngine/Animation/AnimPoseNode.cs` | 588 |
| `AnimIKType` | `enum` | 0 | `YamaEngine/Animation/AnimPoseNode.cs` | 653 |
| `AnimIKNode` | `class` | 18 | `YamaEngine/Animation/AnimPoseNode.cs` | 663 |
| `AnimRootMotionNode` | `class` | 10 | `YamaEngine/Animation/AnimPoseNode.cs` | 963 |
| `AnimTransitionBlendMode` | `enum` | 0 | `YamaEngine/Animation/AnimStateMachineNode.cs` | 31 |
| `AnimState` | `class` | 21 | `YamaEngine/Animation/AnimStateMachineNode.cs` | 49 |
| `AnimTransition` | `class` | 12 | `YamaEngine/Animation/AnimStateMachineNode.cs` | 148 |
| `AnimStateHistory` | `class` | 8 | `YamaEngine/Animation/AnimStateMachineNode.cs` | 199 |
| `InertialBlend` | `class` | 8 | `YamaEngine/Animation/AnimStateMachineNode.cs` | 260 |
| `AnimStateMachineNode` | `class` | 22 | `YamaEngine/Animation/AnimStateMachineNode.cs` | 405 |
| `AnimPoseOutputExtensions` | `class` | 1 | `YamaEngine/Animation/AnimStateMachineNode.cs` | 855 |
| `AnimParameterType` | `enum` | 0 | `YamaEngine/Animation/AnimStateMachineReal.cs` | 17 |
| `AnimParameter` | `class` | 16 | `YamaEngine/Animation/AnimStateMachineReal.cs` | 29 |
| `ConditionOperator` | `enum` | 0 | `YamaEngine/Animation/AnimStateMachineReal.cs` | 103 |
| `TransitionCondition` | `class` | 10 | `YamaEngine/Animation/AnimStateMachineReal.cs` | 119 |
| `TransitionType` | `enum` | 0 | `YamaEngine/Animation/AnimStateMachineReal.cs` | 220 |
| `BlendCurveType` | `enum` | 0 | `YamaEngine/Animation/AnimStateMachineReal.cs` | 231 |
| `AnimTransitionReal` | `class` | 20 | `YamaEngine/Animation/AnimStateMachineReal.cs` | 249 |
| `AnimConduit` | `class` | 3 | `YamaEngine/Animation/AnimStateMachineReal.cs` | 382 |
| `AnimStateReal` | `class` | 23 | `YamaEngine/Animation/AnimStateMachineReal.cs` | 416 |
| `ParallelStateEntry` | `class` | 3 | `YamaEngine/Animation/AnimStateMachineReal.cs` | 539 |
| `AnimStateMachineReal` | `class` | 35 | `YamaEngine/Animation/AnimStateMachineReal.cs` | 556 |
| `AnimBlueprintParameterData` | `class` | 7 | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 28 |
| `AnimBlueprintBlendChildData` | `class` | 7 | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 45 |
| `AnimBlueprintBlendTreeData` | `class` | 6 | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 64 |
| `AnimBlueprintStateData` | `class` | 9 | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 87 |
| `AnimBlueprintConditionData` | `class` | 5 | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 107 |
| `AnimBlueprintTransitionData` | `class` | 8 | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 123 |
| `AnimationBlueprintAsset` | `class` | 13 | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 145 |
| `AnimationBlueprintRuntime` | `class` | 3 | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 221 |
| `BlendTreeRealMotion` | `class` | 9 | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 353 |
| `AnimationClipRealConverter` | `class` | 1 | `YamaEngine/Animation/AnimationBlueprintAsset.cs` | 403 |
| `WrapMode` | `enum` | 0 | `YamaEngine/Animation/AnimationClip.cs` | 12 |
| `VectorKeyframe` | `record` | 0 | `YamaEngine/Animation/AnimationClip.cs` | 25 |
| `RotationKeyframe` | `record` | 0 | `YamaEngine/Animation/AnimationClip.cs` | 32 |
| `ScaleKeyframe` | `record` | 0 | `YamaEngine/Animation/AnimationClip.cs` | 35 |
| `IVectorKey` | `interface` | 0 | `YamaEngine/Animation/AnimationClip.cs` | 42 |
| `AnimationEvent` | `class` | 11 | `YamaEngine/Animation/AnimationClip.cs` | 53 |
| `BoneAnimationTrack` | `class` | 6 | `YamaEngine/Animation/AnimationClip.cs` | 100 |
| `IMotion` | `interface` | 0 | `YamaEngine/Animation/AnimationClip.cs` | 128 |
| `AnimationClip` | `class` | 25 | `YamaEngine/Animation/AnimationClip.cs` | 146 |
| `IKMethod` | `enum` | 0 | `YamaEngine/Animation/AnimationCore.cs` | 3 |
| `AnimationBlendMode` | `enum` | 0 | `YamaEngine/Animation/AnimationCore.cs` | 4 |
| `RootMotionMode` | `enum` | 0 | `YamaEngine/Animation/AnimationCore.cs` | 5 |
| `BoneWeight` | `struct` | 3 | `YamaEngine/Animation/AnimationCore.cs` | 7 |
| `RigPose` | `class` | 8 | `YamaEngine/Animation/AnimationCore.cs` | 14 |
| `AnimationClipCore` | `class` | 10 | `YamaEngine/Animation/AnimationCore.cs` | 67 |
| `AnimEvent` | `struct` | 2 | `YamaEngine/Animation/AnimationCore.cs` | 136 |
| `AnimNotify` | `struct` | 2 | `YamaEngine/Animation/AnimationCore.cs` | 144 |
| `AnimStateMachine` | `class` | 13 | `YamaEngine/Animation/AnimationCore.cs` | 150 |
| `AnimationNodeScript` | `class` | 0 | `YamaEngine/Animation/AnimationNodeScript.cs` | 3 |
| `AnimNode` | `class` | 11 | `YamaEngine/Animation/AnimationNodeScript.cs` | 5 |
| `AnimationInstancing` | `class` | 0 | `YamaEngine/Animation/AnimationNodeScript.cs` | 73 |
| `InstanceData` | `class` | 11 | `YamaEngine/Animation/AnimationNodeScript.cs` | 75 |
| `AnimationLODSystem` | `class` | 0 | `YamaEngine/Animation/AnimationNodeScript.cs` | 114 |
| `LODLevel` | `struct` | 12 | `YamaEngine/Animation/AnimationNodeScript.cs` | 116 |
| `RetargetingSystem` | `class` | 0 | `YamaEngine/Animation/AnimationNodeScript.cs` | 164 |
| `BoneMapping` | `struct` | 5 | `YamaEngine/Animation/AnimationNodeScript.cs` | 166 |
| `AnimationRenderBridge` | `class` | 4 | `YamaEngine/Animation/AnimationRenderBridge.cs` | 9 |
| `BoneMapping` | `class` | 4 | `YamaEngine/Animation/AnimationRetargeting.cs` | 7 |
| `SkeletonMapping` | `class` | 11 | `YamaEngine/Animation/AnimationRetargeting.cs` | 27 |
| `RootMotionData` | `struct` | 3 | `YamaEngine/Animation/AnimationRetargeting.cs` | 150 |
| `Retargeter` | `class` | 9 | `YamaEngine/Animation/AnimationRetargeting.cs` | 168 |
| `BoneMappingReal` | `class` | 6 | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 37 |
| `RetargetingSettings` | `class` | 9 | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 71 |
| `AnimationRetargeter` | `class` | 21 | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 119 |
| `RigConstraint` | `class` | 4 | `YamaEngine/Animation/AnimationRigging.cs` | 37 |
| `LookAtConstraint` | `class` | 8 | `YamaEngine/Animation/AnimationRigging.cs` | 49 |
| `AimConstraint` | `class` | 7 | `YamaEngine/Animation/AnimationRigging.cs` | 110 |
| `RotationLimitConstraint` | `class` | 8 | `YamaEngine/Animation/AnimationRigging.cs` | 172 |
| `AnimationRig` | `class` | 8 | `YamaEngine/Animation/AnimationRigging.cs` | 273 |
| `RigPoseMath` | `class` | 4 | `YamaEngine/Animation/AnimationRigging.cs` | 303 |
| `AnimationInstance` | `class` | 6 | `YamaEngine/Animation/AnimationRuntime.cs` | 19 |
| `AnimationRuntime` | `class` | 7 | `YamaEngine/Animation/AnimationRuntime.cs` | 86 |
| `AnimatorParameterType` | `enum` | 0 | `YamaEngine/Animation/AnimationStateMachine.cs` | 7 |
| `AnimatorParameter` | `class` | 14 | `YamaEngine/Animation/AnimationStateMachine.cs` | 20 |
| `AnimatorConditionMode` | `enum` | 0 | `YamaEngine/Animation/AnimationStateMachine.cs` | 63 |
| `AnimatorCondition` | `class` | 6 | `YamaEngine/Animation/AnimationStateMachine.cs` | 80 |
| `AvatarMask` | `class` | 12 | `YamaEngine/Animation/AnimationStateMachine.cs` | 128 |
| `AnimatorLayerBlendingMode` | `enum` | 0 | `YamaEngine/Animation/AnimationStateMachine.cs` | 201 |
| `AnimationTransition` | `class` | 12 | `YamaEngine/Animation/AnimationStateMachine.cs` | 214 |
| `AnimationState` | `class` | 12 | `YamaEngine/Animation/AnimationStateMachine.cs` | 247 |
| `BlendTreeParameterSync` | `class` | 1 | `YamaEngine/Animation/AnimationStateMachine.cs` | 303 |
| `AnimationStateMachine` | `class` | 31 | `YamaEngine/Animation/AnimationStateMachine.cs` | 322 |
| `AnimationLayer` | `class` | 8 | `YamaEngine/Animation/AnimationStateMachine.cs` | 656 |
| `AnimatorController` | `class` | 33 | `YamaEngine/Animation/AnimationStateMachine.cs` | 682 |
| `Animator` | `class` | 18 | `YamaEngine/Animation/AnimationSystem.cs` | 14 |
| `AnimationPoseBlender` | `class` | 5 | `YamaEngine/Animation/AnimationSystem.cs` | 234 |
| `PoseMath` | `class` | 5 | `YamaEngine/Animation/AnimationSystem.cs` | 431 |
| `AnimatorComponent` | `struct` | 17 | `YamaEngine/Animation/AnimationSystem.cs` | 509 |
| `AnimationUpdateSystem` | `class` | 2 | `YamaEngine/Animation/AnimationSystem.cs` | 572 |
| `AnimationSystem` | `class` | 14 | `YamaEngine/Animation/AnimationSystem.cs` | 606 |
| `AnimationCompressionSettings` | `class` | 5 | `YamaEngine/Animation/AnimationSystem.cs` | 754 |
| `AnimationCompressionStats` | `class` | 10 | `YamaEngine/Animation/AnimationSystem.cs` | 769 |
| `AnimationCompression` | `class` | 1 | `YamaEngine/Animation/AnimationSystem.cs` | 791 |
| `BlendSpaceSample3D` | `class` | 4 | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 25 |
| `BlendSpaceTetrahedron` | `struct` | 2 | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 39 |
| `BlendSpace3D` | `class` | 15 | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 49 |
| `BlendSampleWeight` | `struct` | 3 | `YamaEngine/Animation/BlendSpaceSystem.cs` | 25 |
| `BlendSpaceSample1D` | `class` | 5 | `YamaEngine/Animation/BlendSpaceSystem.cs` | 37 |
| `BlendSpaceSample2D` | `class` | 6 | `YamaEngine/Animation/BlendSpaceSystem.cs` | 48 |
| `BlendSpaceBase` | `class` | 9 | `YamaEngine/Animation/BlendSpaceSystem.cs` | 63 |
| `BlendSpace1D` | `class` | 8 | `YamaEngine/Animation/BlendSpaceSystem.cs` | 177 |
| `BlendSpaceGeometry` | `class` | 3 | `YamaEngine/Animation/BlendSpaceSystem.cs` | 286 |
| `BlendSpaceTriangle` | `struct` | 4 | `YamaEngine/Animation/BlendSpaceSystem.cs` | 338 |
| `BlendSpace2D` | `class` | 15 | `YamaEngine/Animation/BlendSpaceSystem.cs` | 354 |
| `BlendSpaceGridPoint` | `class` | 4 | `YamaEngine/Animation/BlendSpaceSystem.cs` | 620 |
| `BlendSpaceGridCell` | `class` | 3 | `YamaEngine/Animation/BlendSpaceSystem.cs` | 632 |
| `BlendSpaceGrid` | `class` | 10 | `YamaEngine/Animation/BlendSpaceSystem.cs` | 644 |
| `BlendSpaceEditorData` | `class` | 14 | `YamaEngine/Animation/BlendSpaceSystem.cs` | 722 |
| `BlendTreeType` | `enum` | 0 | `YamaEngine/Animation/BlendTree.cs` | 9 |
| `BlendTreeChild` | `class` | 7 | `YamaEngine/Animation/BlendTree.cs` | 34 |
| `BlendTree` | `class` | 14 | `YamaEngine/Animation/BlendTree.cs` | 65 |
| `BlendContext` | `class` | 7 | `YamaEngine/Animation/BlendTreeReal.cs` | 21 |
| `BlendNode` | `class` | 10 | `YamaEngine/Animation/BlendTreeReal.cs` | 64 |
| `BlendNodeType` | `enum` | 0 | `YamaEngine/Animation/BlendTreeReal.cs` | 108 |
| `ClipNode` | `class` | 9 | `YamaEngine/Animation/BlendTreeReal.cs` | 128 |
| `BlendSpace1D` | `class` | 0 | `YamaEngine/Animation/BlendTreeReal.cs` | 196 |
| `BlendEntry` | `struct` | 11 | `YamaEngine/Animation/BlendTreeReal.cs` | 199 |
| `BlendSpace2D` | `class` | 0 | `YamaEngine/Animation/BlendTreeReal.cs` | 327 |
| `BlendEntry2D` | `struct` | 14 | `YamaEngine/Animation/BlendTreeReal.cs` | 330 |
| `BoneMask` | `class` | 11 | `YamaEngine/Animation/BlendTreeReal.cs` | 748 |
| `BlendLayer` | `class` | 4 | `YamaEngine/Animation/BlendTreeReal.cs` | 830 |
| `LayeredBlendNode` | `class` | 7 | `YamaEngine/Animation/BlendTreeReal.cs` | 845 |
| `AdditiveType` | `enum` | 0 | `YamaEngine/Animation/BlendTreeReal.cs` | 979 |
| `AdditiveBlendNode` | `class` | 11 | `YamaEngine/Animation/BlendTreeReal.cs` | 995 |
| `SyncMode` | `enum` | 0 | `YamaEngine/Animation/BlendTreeReal.cs` | 1113 |
| `SyncGroupNode` | `class` | 10 | `YamaEngine/Animation/BlendTreeReal.cs` | 1127 |
| `StateMachineBlendNode` | `class` | 6 | `YamaEngine/Animation/BlendTreeReal.cs` | 1269 |
| `RigSpace` | `enum` | 0 | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 21 |
| `RigElementPose` | `struct` | 2 | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 38 |
| `RigSolveContext` | `class` | 6 | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 48 |
| `RigConstraint` | `class` | 7 | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 81 |
| `ParentConstraint` | `class` | 6 | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 109 |
| `AimConstraint` | `class` | 6 | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 130 |
| `TransformConstraint` | `class` | 7 | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 161 |
| `IKConstraint` | `class` | 5 | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 186 |
| `RigSpaceUtil` | `class` | 3 | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 234 |
| `RigHierarchy` | `class` | 7 | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 283 |
| `ControlRigEvaluator` | `class` | 5 | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 360 |
| `RigValueType` | `enum` | 0 | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 22 |
| `RigValue` | `class` | 18 | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 28 |
| `RigTransform` | `struct` | 8 | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 79 |
| `RigElementType` | `enum` | 0 | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 117 |
| `RigElement` | `class` | 4 | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 119 |
| `ControlRigControl` | `class` | 3 | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 129 |
| `RigCurve` | `class` | 4 | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 140 |
| `RigPortSpec` | `class` | 5 | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 168 |
| `RigNodeData` | `class` | 13 | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 179 |
| `ControlRigAsset` | `class` | 10 | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 207 |
| `RigValueConverter` | `class` | 2 | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 258 |
| `RigMath` | `class` | 6 | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 309 |
| `EcsAnimationBridge` | `class` | 17 | `YamaEngine/Animation/EcsAnimationBridge.cs` | 31 |
| `GroundProbeResult` | `struct` | 5 | `YamaEngine/Animation/FootIKSystem.cs` | 31 |
| `IGroundProbe` | `interface` | 0 | `YamaEngine/Animation/FootIKSystem.cs` | 48 |
| `FlatGroundProbe` | `class` | 4 | `YamaEngine/Animation/FootIKSystem.cs` | 61 |
| `FuncGroundProbe` | `class` | 3 | `YamaEngine/Animation/FootIKSystem.cs` | 85 |
| `FootRigMath` | `class` | 4 | `YamaEngine/Animation/FootIKSystem.cs` | 103 |
| `TwoBoneIK` | `class` | 1 | `YamaEngine/Animation/FootIKSystem.cs` | 159 |
| `FootIKLegSetup` | `struct` | 5 | `YamaEngine/Animation/FootIKSystem.cs` | 262 |
| `FootIKLeg` | `class` | 9 | `YamaEngine/Animation/FootIKSystem.cs` | 272 |
| `FootIKWeightCurve` | `class` | 3 | `YamaEngine/Animation/FootIKSystem.cs` | 307 |
| `FootIKSolver` | `class` | 22 | `YamaEngine/Animation/FootIKSystem.cs` | 354 |
| `FullBodyIKChain` | `class` | 7 | `YamaEngine/Animation/FullBodyIK.cs` | 23 |
| `FullBodyIKSolver` | `class` | 4 | `YamaEngine/Animation/FullBodyIK.cs` | 45 |
| `FootLockKey` | `class` | 4 | `YamaEngine/Animation/FullBodyIK.cs` | 155 |
| `FootLockTrack` | `class` | 7 | `YamaEngine/Animation/FullBodyIK.cs` | 164 |
| `FootLockSystem` | `class` | 4 | `YamaEngine/Animation/FullBodyIK.cs` | 191 |
| `FootPlacementState` | `class` | 6 | `YamaEngine/Animation/FullBodyIK.cs` | 238 |
| `FootPlacementSystem` | `class` | 10 | `YamaEngine/Animation/FullBodyIK.cs` | 252 |
| `TwoBoneIK` | `class` | 1 | `YamaEngine/Animation/FullBodyIK.cs` | 310 |
| `IKMath` | `class` | 2 | `YamaEngine/Animation/FullBodyIK.cs` | 354 |
| `IKResult` | `struct` | 5 | `YamaEngine/Animation/IKSolverReal.cs` | 26 |
| `TwoBoneIKSolverReal` | `class` | 7 | `YamaEngine/Animation/IKSolverReal.cs` | 59 |
| `LookAtIKSolver` | `class` | 7 | `YamaEngine/Animation/IKSolverReal.cs` | 279 |
| `FABRIKSolverReal` | `class` | 8 | `YamaEngine/Animation/IKSolverReal.cs` | 401 |
| `CCDIKSolverReal` | `class` | 8 | `YamaEngine/Animation/IKSolverReal.cs` | 671 |
| `LimbIKSolver` | `class` | 9 | `YamaEngine/Animation/IKSolverReal.cs` | 841 |
| `SpringIKSolver` | `class` | 11 | `YamaEngine/Animation/IKSolverReal.cs` | 927 |
| `IKSolverUtilities` | `class` | 4 | `YamaEngine/Animation/IKSolverReal.cs` | 1145 |
| `IKSolverType` | `enum` | 0 | `YamaEngine/Animation/IKSolverSystem.cs` | 37 |
| `IKJoint` | `struct` | 8 | `YamaEngine/Animation/IKSolverSystem.cs` | 70 |
| `IKJointChain` | `class` | 11 | `YamaEngine/Animation/IKSolverSystem.cs` | 108 |
| `IKSolveResult` | `struct` | 5 | `YamaEngine/Animation/IKSolverSystem.cs` | 172 |
| `IKSolver` | `class` | 11 | `YamaEngine/Animation/IKSolverSystem.cs` | 202 |
| `TwoBoneIKSolver` | `class` | 9 | `YamaEngine/Animation/IKSolverSystem.cs` | 268 |
| `FABRIKSolver` | `class` | 7 | `YamaEngine/Animation/IKSolverSystem.cs` | 409 |
| `CCDIKSolver` | `class` | 6 | `YamaEngine/Animation/IKSolverSystem.cs` | 600 |
| `SplineIKSolver` | `class` | 14 | `YamaEngine/Animation/IKSolverSystem.cs` | 734 |
| `FullBodyIK` | `class` | 0 | `YamaEngine/Animation/IKSolverSystem.cs` | 963 |
| `FootIKConfig` | `struct` | 11 | `YamaEngine/Animation/IKSolverSystem.cs` | 968 |
| `HandIKConfig` | `struct` | 10 | `YamaEngine/Animation/IKSolverSystem.cs` | 1012 |
| `BodyIKConfig` | `struct` | 7 | `YamaEngine/Animation/IKSolverSystem.cs` | 1052 |
| `HeadLookIKConfig` | `struct` | 20 | `YamaEngine/Animation/IKSolverSystem.cs` | 1084 |
| `MathUtil` | `class` | 5 | `YamaEngine/Animation/IKSolverSystem.cs` | 1435 |
| `AnimNotifyContext` | `class` | 3 | `YamaEngine/Animation/MontageNotifySystem.cs` | 29 |
| `AnimNotify` | `class` | 3 | `YamaEngine/Animation/MontageNotifySystem.cs` | 37 |
| `AnimNotifyState` | `class` | 5 | `YamaEngine/Animation/MontageNotifySystem.cs` | 48 |
| `MontageNotifyTrack` | `class` | 5 | `YamaEngine/Animation/MontageNotifySystem.cs` | 63 |
| `AnimNotifyLog` | `class` | 3 | `YamaEngine/Animation/MontageNotifySystem.cs` | 81 |
| `MontageNotifyRuntime` | `class` | 8 | `YamaEngine/Animation/MontageNotifySystem.cs` | 92 |
| `MontageSlotLayer` | `class` | 5 | `YamaEngine/Animation/MontageNotifySystem.cs` | 182 |
| `MontageLayerStack` | `class` | 10 | `YamaEngine/Animation/MontageNotifySystem.cs` | 203 |
| `MotionMatchingTrajectory` | `class` | 0 | `YamaEngine/Animation/MotionMatchingReal.cs` | 29 |
| `TrajectoryPoint` | `struct` | 12 | `YamaEngine/Animation/MotionMatchingReal.cs` | 32 |
| `MotionMatchingFeature` | `class` | 16 | `YamaEngine/Animation/MotionMatchingReal.cs` | 197 |
| `MotionMatchingFrame` | `class` | 7 | `YamaEngine/Animation/MotionMatchingReal.cs` | 398 |
| `KDTree` | `class` | 10 | `YamaEngine/Animation/MotionMatchingReal.cs` | 434 |
| `MotionMatchingDatabase` | `class` | 11 | `YamaEngine/Animation/MotionMatchingReal.cs` | 701 |
| `MotionMatchingSolver` | `class` | 15 | `YamaEngine/Animation/MotionMatchingReal.cs` | 808 |
| `TrajectoryFeatures` | `struct` | 5 | `YamaEngine/Animation/MotionMatchingSystem.cs` | 38 |
| `PoseFeatures` | `struct` | 4 | `YamaEngine/Animation/MotionMatchingSystem.cs` | 65 |
| `VelocityFeatures` | `struct` | 4 | `YamaEngine/Animation/MotionMatchingSystem.cs` | 88 |
| `FeatureSet` | `struct` | 5 | `YamaEngine/Animation/MotionMatchingSystem.cs` | 105 |
| `FeatureWeights` | `struct` | 7 | `YamaEngine/Animation/MotionMatchingSystem.cs` | 166 |
| `MotionMatchConfig` | `class` | 15 | `YamaEngine/Animation/MotionMatchingSystem.cs` | 207 |
| `MotionClip` | `class` | 15 | `YamaEngine/Animation/MotionMatchingSystem.cs` | 269 |
| `KDTreeNode` | `class` | 6 | `YamaEngine/Animation/MotionMatchingSystem.cs` | 324 |
| `FeatureKDTree` | `class` | 4 | `YamaEngine/Animation/MotionMatchingSystem.cs` | 349 |
| `MotionDatabase` | `class` | 10 | `YamaEngine/Animation/MotionMatchingSystem.cs` | 540 |
| `MotionMatchState` | `class` | 19 | `YamaEngine/Animation/MotionMatchingSystem.cs` | 790 |
| `MotionMatchingSystem` | `class` | 11 | `YamaEngine/Animation/MotionMatchingSystem.cs` | 860 |
| `InertializationData` | `struct` | 13 | `YamaEngine/Animation/MotionMatchingSystem.cs` | 899 |
| `MovieRenderPassType` | `enum` | 0 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 41 |
| `MovieAntiAliasingMode` | `enum` | 0 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 60 |
| `MovieOutputFormat` | `enum` | 0 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 73 |
| `MovieImageContainer` | `enum` | 0 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 84 |
| `MovieVideoCodec` | `enum` | 0 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 97 |
| `MovieJobState` | `enum` | 0 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 110 |
| `MovieFrameRange` | `struct` | 5 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 133 |
| `MovieQualitySettings` | `class` | 8 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 153 |
| `MovieBakeSettings` | `class` | 5 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 176 |
| `MovieRenderSettings` | `class` | 16 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 198 |
| `MovieRenderJob` | `class` | 23 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 274 |
| `CapturedFrame` | `class` | 11 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 358 |
| `MovieEncoder` | `class` | 6 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 397 |
| `PngEncoder` | `class` | 6 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 418 |
| `ExrEncoder` | `class` | 6 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 534 |
| `JpegEncoder` | `class` | 6 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 584 |
| `TiffEncoder` | `class` | 6 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 927 |
| `FfmpegVideoEncoder` | `class` | 6 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1042 |
| `RenderPassRequest` | `struct` | 8 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1133 |
| `MoviePipeline` | `class` | 10 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1158 |
| `MovieRenderQueue` | `class` | 18 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1462 |
| `MovieRenderQueueSystem` | `class` | 14 | `YamaEngine/Animation/MovieRenderQueueSystem.cs` | 1687 |
| `PoseEntry` | `class` | 6 | `YamaEngine/Animation/PoseAssetSystem.cs` | 23 |
| `PoseAsset` | `class` | 9 | `YamaEngine/Animation/PoseAssetSystem.cs` | 57 |
| `BlendPosesNode` | `class` | 5 | `YamaEngine/Animation/PoseAssetSystem.cs` | 140 |
| `InterpolationMode` | `enum` | 0 | `YamaEngine/Animation/PoseEvaluationReal.cs` | 17 |
| `ExtrapolationMode` | `enum` | 0 | `YamaEngine/Animation/PoseEvaluationReal.cs` | 28 |
| `Axis` | `enum` | 0 | `YamaEngine/Animation/PoseEvaluationReal.cs` | 36 |
| `Transform` | `struct` | 9 | `YamaEngine/Animation/PoseEvaluationReal.cs` | 52 |
| `BonePose` | `struct` | 11 | `YamaEngine/Animation/PoseEvaluationReal.cs` | 124 |
| `BoneTransform` | `struct` | 6 | `YamaEngine/Animation/PoseEvaluationReal.cs` | 216 |
| `FloatKeyframe` | `struct` | 4 | `YamaEngine/Animation/PoseEvaluationReal.cs` | 244 |
| `Vector3Keyframe` | `struct` | 4 | `YamaEngine/Animation/PoseEvaluationReal.cs` | 253 |
| `QuaternionKeyframe` | `struct` | 2 | `YamaEngine/Animation/PoseEvaluationReal.cs` | 262 |
| `Bone` | `class` | 14 | `YamaEngine/Animation/PoseEvaluationReal.cs` | 276 |
| `Skeleton` | `class` | 15 | `YamaEngine/Animation/PoseEvaluationReal.cs` | 345 |
| `SkeletonPose` | `class` | 26 | `YamaEngine/Animation/PoseEvaluationReal.cs` | 524 |
| `KeyframeInterpolation` | `class` | 13 | `YamaEngine/Animation/PoseEvaluationReal.cs` | 803 |
| `BoneTrack` | `class` | 10 | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1103 |
| `AnimationClipReal` | `class` | 13 | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1172 |
| `RootMotionExtractor` | `class` | 9 | `YamaEngine/Animation/PoseEvaluationReal.cs` | 1267 |
| `SequencerInterpolation` | `enum` | 0 | `YamaEngine/Animation/SequencerSystem.cs` | 37 |
| `SequencerPlaybackState` | `enum` | 0 | `YamaEngine/Animation/SequencerSystem.cs` | 54 |
| `SequencerLoopMode` | `enum` | 0 | `YamaEngine/Animation/SequencerSystem.cs` | 69 |
| `TrackType` | `enum` | 0 | `YamaEngine/Animation/SequencerSystem.cs` | 80 |
| `CameraBlendMode` | `enum` | 0 | `YamaEngine/Animation/SequencerSystem.cs` | 105 |
| `FloatKey` | `struct` | 6 | `YamaEngine/Animation/SequencerSystem.cs` | 120 |
| `Vector3Key` | `struct` | 6 | `YamaEngine/Animation/SequencerSystem.cs` | 141 |
| `QuatKey` | `struct` | 4 | `YamaEngine/Animation/SequencerSystem.cs` | 157 |
| `FloatCurve` | `class` | 6 | `YamaEngine/Animation/SequencerSystem.cs` | 178 |
| `Vector3Curve` | `class` | 6 | `YamaEngine/Animation/SequencerSystem.cs` | 250 |
| `QuaternionCurve` | `class` | 4 | `YamaEngine/Animation/SequencerSystem.cs` | 272 |
| `SequenceSection` | `class` | 6 | `YamaEngine/Animation/SequencerSystem.cs` | 332 |
| `SequencerTrack` | `class` | 7 | `YamaEngine/Animation/SequencerSystem.cs` | 367 |
| `TransformTrack` | `class` | 10 | `YamaEngine/Animation/SequencerSystem.cs` | 390 |
| `PropertyTrack` | `class` | 4 | `YamaEngine/Animation/SequencerSystem.cs` | 427 |
| `EventTrack` | `class` | 1 | `YamaEngine/Animation/SequencerSystem.cs` | 448 |
| `SequencerEvent` | `struct` | 9 | `YamaEngine/Animation/SequencerSystem.cs` | 453 |
| `CameraTrack` | `class` | 1 | `YamaEngine/Animation/SequencerSystem.cs` | 506 |
| `CameraCut` | `struct` | 10 | `YamaEngine/Animation/SequencerSystem.cs` | 511 |
| `AudioTrack` | `class` | 9 | `YamaEngine/Animation/SequencerSystem.cs` | 578 |
| `AnimationTrack` | `class` | 7 | `YamaEngine/Animation/SequencerSystem.cs` | 651 |
| `MaterialTrack` | `class` | 6 | `YamaEngine/Animation/SequencerSystem.cs` | 703 |
| `ParticleTrack` | `class` | 6 | `YamaEngine/Animation/SequencerSystem.cs` | 732 |
| `SceneTrack` | `class` | 5 | `YamaEngine/Animation/SequencerSystem.cs` | 777 |
| `SubSequenceTrack` | `class` | 5 | `YamaEngine/Animation/SequencerSystem.cs` | 812 |
| `LevelSequence` | `class` | 10 | `YamaEngine/Animation/SequencerSystem.cs` | 856 |
| `SequencerPlayer` | `class` | 16 | `YamaEngine/Animation/SequencerSystem.cs` | 903 |
| `SequenceRecorder` | `class` | 7 | `YamaEngine/Animation/SequencerSystem.cs` | 1011 |
| `MovieRenderer` | `class` | 9 | `YamaEngine/Animation/SequencerSystem.cs` | 1083 |
| `FbxAnimationExporter` | `class` | 1 | `YamaEngine/Animation/SequencerSystem.cs` | 1278 |
| `SequencerSystem` | `class` | 14 | `YamaEngine/Animation/SequencerSystem.cs` | 1394 |
| `SkinnedMeshAnimatorComponent` | `class` | 8 | `YamaEngine/Animation/SkinnedMeshAnimatorComponent.cs` | 18 |
| `TweenEngine` | `class` | 11 | `YamaEngine/Animation/TweenEngine.cs` | 11 |
| `Easing` | `class` | 15 | `YamaEngine/Animation/TweenEngine.cs` | 172 |
| `ITween` | `interface` | 0 | `YamaEngine/Animation/TweenEngine.cs` | 219 |
| `BaseTween` | `class` | 20 | `YamaEngine/Animation/TweenEngine.cs` | 235 |
| `FloatTween` | `class` | 3 | `YamaEngine/Animation/TweenEngine.cs` | 297 |
| `Vector2Tween` | `class` | 3 | `YamaEngine/Animation/TweenEngine.cs` | 311 |
| `Vector3Tween` | `class` | 3 | `YamaEngine/Animation/TweenEngine.cs` | 327 |
| `Vector4Tween` | `class` | 3 | `YamaEngine/Animation/TweenEngine.cs` | 343 |
