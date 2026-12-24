# API 参考 · Animation

> 源码目录 `Animation` 下 40 个 C# 文件、374 个类型声明、2682 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 40 |
| 类型声明 | 374 |
| 公开/受保护成员 | 2682 |
| 带 XML/行注释的类型 | 333 |
| 源码行数（含注释与空行） | 28389 |
| 涉及命名空间 | 7 |

---

## 本组命名空间

- `YamaEngine.Animation` — 288 个类型
- `YamaEngine.Animation.ControlRig` — 23 个类型
- `YamaEngine.Animation.RuntimeGraph` — 21 个类型
- `YamaEngine.Animation.BlendSpaces` — 15 个类型
- `YamaEngine.Animation.FootIK` — 10 个类型
- `YamaEngine.Animation.FullBodyIKSystem` — 9 个类型
- `YamaEngine.Animation.Montage` — 8 个类型

## 类型与成员

### 源文件 `YamaEngine/Animation/AnimBlendNode.cs`

该文件 618 行；下列 6 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.AnimBlendSpaceNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimBlendNode.cs:29`
- 继承/泛型尾缀：`: AnimNodeBase`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 混合空间动画节点。直接播放一个 BlendSpace 资源，根据参数坐标采样。 / 相当于 UE5 的 BlendSpacePlayer 节点。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BlendSpace? BlendSpace` | 32 | summary>混合空间资源引用。</summary> |
| `float BlendParameterX` | 35 | summary>混合参数 X。</summary> |
| `float BlendParameterY` | 38 | summary>混合参数 Y（2D 混合空间使用）。</summary> |
| `float PlayRate` | 41 | summary>播放速率。</summary> |
| `float StartPosition` | 44 | summary>起始位置（标准化时间 [0,1]）。</summary> |
| `bool bLoop` | 47 | summary>是否循环。</summary> |
| `float CurrentTime` | 50 | summary>当前播放时间（秒）。</summary> |
| `AnimBlendSpaceNode()` | 55 |  |
| `override void OnInitialize(Skeleton skeleton)` | 60 |  |
| `override void OnUpdate(float deltaTime)` | 66 |  |
| `override void OnEvaluate(AnimPoseOutput output)` | 81 |  |
| `override void OnReset()` | 102 |  |

#### `YamaEngine.Animation.AnimBlendByBoolNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimBlendNode.cs:116`
- 继承/泛型尾缀：`: AnimNodeBase`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 根据布尔值在两个输入姿势之间切换。 / 相当于 UE5 的 Blend Poses by Bool 节点。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool BoolValue` | 119 | summary>布尔值输入。</summary> |
| `AnimNodeBase? TruePose` | 122 | summary>True 时的姿势。</summary> |
| `AnimNodeBase? FalsePose` | 125 | summary>False 时的姿势。</summary> |
| `float BlendTime` | 128 | summary>切换过渡时长（秒）。为 0 时瞬时切换。</summary> |
| `AnimBlendByBoolNode()` | 135 |  |
| `override void OnInitialize(Skeleton skeleton)` | 140 |  |
| `override void OnUpdate(float deltaTime)` | 147 |  |
| `override void OnEvaluate(AnimPoseOutput output)` | 171 |  |
| `override void OnReset()` | 207 |  |

#### `YamaEngine.Animation.AnimBlendByEnumNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimBlendNode.cs:240`
- 继承/泛型尾缀：`: AnimNodeBase`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 根据枚举值在多个输入姿势之间选择/混合。 / 每个枚举值对应一个通道姿势。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<int, AnimNodeBase> PoseChannels` | 243 | summary>枚举值到姿势的映射。</summary> |
| `int EnumValue` | 246 | summary>当前枚举值。</summary> |
| `float BlendTime` | 249 | summary>过渡时长（秒）。</summary> |
| `AnimBlendByEnumNode()` | 255 |  |
| `void AddChannel(int enumValue, AnimNodeBase pose)` | 261 | summary>添加枚举通道。</summary> |
| `override void OnInitialize(Skeleton skeleton)` | 267 |  |
| `override void OnUpdate(float deltaTime)` | 274 |  |
| `override void OnEvaluate(AnimPoseOutput output)` | 296 |  |
| `override void OnReset()` | 325 |  |

#### `YamaEngine.Animation.AnimBlendByIntNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimBlendNode.cs:357`
- 继承/泛型尾缀：`: AnimNodeBase`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 根据整数值在多个输入姿势之间选择。 / 相当于 UE5 的 Blend Poses by Int 节点。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<int, AnimNodeBase> PoseChannels` | 360 | summary>整数键值到姿势的映射。</summary> |
| `int IntValue` | 363 | summary>当前整数键值。</summary> |
| `float BlendTime` | 366 | summary>过渡时长（秒）。</summary> |
| `AnimBlendByIntNode()` | 372 |  |
| `void AddChannel(int key, AnimNodeBase pose)` | 378 | summary>添加整数通道。</summary> |
| `override void OnInitialize(Skeleton skeleton)` | 384 |  |
| `override void OnUpdate(float deltaTime)` | 391 |  |
| `override void OnEvaluate(AnimPoseOutput output)` | 413 |  |
| `override void OnReset()` | 433 |  |

#### `YamaEngine.Animation.AnimLayeredBoneBlendNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimBlendNode.cs:466`
- 继承/泛型尾缀：`: AnimNodeBase`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 分层骨骼混合节点。将多个输入层按骨骼名称过滤后叠加到基础姿态上。 / 每层可指定权重、混合深度和骨骼过滤器。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimNodeBase? BasePose` | 469 | summary>基础姿势（通常来自下层状态机）。</summary> |
| `List<AnimLayerBlendInfo> Layers` | 472 | summary>分层列表。</summary> |
| `AnimLayeredBoneBlendNode()` | 477 |  |
| `override void OnInitialize(Skeleton skeleton)` | 482 |  |
| `override void OnUpdate(float deltaTime)` | 490 |  |
| `void AddLayer(AnimNodeBase pose, float weight, string[]? boneFilter = null, float blendDepth = 1f)` | 498 | summary>添加层。</summary> |
| `override void OnEvaluate(AnimPoseOutput output)` | 514 |  |
| `override void OnReset()` | 533 |  |

#### `YamaEngine.Animation.AnimLayerBlendInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimBlendNode.cs:604`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 分层骨骼混合中的单层信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimNodeBase? Pose` | 607 | summary>该层的姿势输入。</summary> |
| `float Weight` | 610 | summary>混合权重 [0, 1]。</summary> |
| `HashSet<string> BoneFilter` | 613 | summary>骨骼过滤器（为空时影响全身）。</summary> |
| `float BlendDepth` | 616 | summary>混合深度。从过滤骨骼向下影响多少层子骨骼。0 表示仅影响过滤骨骼本身。</summary> |

### 源文件 `YamaEngine/Animation/AnimGraphEvaluator.cs`

该文件 257 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.AnimGraphEvaluator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluator.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 动画图评估器。接收 AnimGraph 并每帧评估输出最终姿态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool bEnableCaching` | 38 | summary>是否启用缓存姿势优化。</summary> |
| `bool bEnableLazyEvaluation` | 41 | summary>是否启用惰性评估（跳过 LOD 未通过的分支）。</summary> |
| `int CurrentLOD` | 44 | summary>当前 LOD 级别。</summary> |
| `AnimGraphEvaluator(Skeleton skeleton, AnimGraph graph)` | 49 |  |
| `AnimPoseOutput Evaluate(float deltaTime)` | 66 | summary>评估整个动画图，生成最终输出。</summary> |
| `AnimPoseOutput? GetCachedOutput()` | 112 | summary>获取缓存的输出（如果尚未评估）。</summary> |
| `void Reset()` | 115 | summary>重置评估器。</summary> |

### 源文件 `YamaEngine/Animation/AnimGraphEvaluatorReal.cs`

该文件 1257 行；下列 18 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Animation.AnimGraphNodeRealType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Type of animation graph node.</summary>

#### `YamaEngine.Animation.AnimGraphContext`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Evaluation context passed through the animation graph during evaluation. / Carries delta time, current time, component transform, LOD settings,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DeltaTime` | 56 | summary>Delta time for this frame (seconds).</summary> |
| `float CurrentTime` | 59 | summary>Accumulated current time (seconds).</summary> |
| `Matrix4x4 ComponentTransform` | 62 | summary>Component (actor) world transform.</summary> |
| `int LODBoneCount` | 68 | summary> |
| `Skeleton? Skeleton` | 71 | summary>Skeleton reference.</summary> |
| `Dictionary<string, float> Parameters` | 74 | summary>Parameter values (shared with the graph instance).</summary> |
| `Dictionary<string, bool> BoolParameters` | 77 | summary>Bool parameter values.</summary> |
| `Dictionary<int, SkeletonPose?> NodeCache` | 80 | summary>Per-frame node evaluation cache: node ID -> evaluated pose.</summary> |
| `int FrameCounter` | 83 | summary>Frame counter for cache invalidation.</summary> |
| `float GetParameter(string name)` | 87 |  |
| `void SetParameter(string name, float value)` | 94 |  |
| `bool GetBoolParameter(string name)` | 101 |  |
| `void SetBoolParameter(string name, bool value)` | 108 |  |
| `void ClearCache()` | 114 | summary>Clear the per-frame node cache.</summary> |
| `bool IsCached(int nodeId)` | 121 |  |
| `SkeletonPose? GetCached(int nodeId)` | 128 |  |
| `void SetCached(int nodeId, SkeletonPose? pose)` | 135 |  |

#### `YamaEngine.Animation.AnimGraphPin`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:149`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A pin on a graph node. Input pins receive poses from connected output pins. / Output pins provide the node's evaluated pose to downstream nodes.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 151 |  |
| `int NodeId` | 152 |  |
| `int ConnectedNodeId` | 153 |  |
| `AnimGraphPin()` | 155 |  |
| `AnimGraphPin(string name, int nodeId)` | 157 |  |

#### `YamaEngine.Animation.AnimGraphNodeReal`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:173`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Abstract base class for all animation graph nodes. Each node has an ID, / a type, input pins, an output pin, and an Evaluate method that produces

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 176 | summary>Unique node ID within the graph.</summary> |
| `string Name` | 179 | summary>Node name (for editor display).</summary> |
| `AnimGraphNodeRealType NodeType` | 182 | summary>Node type.</summary> |
| `List<AnimGraphPin> InputPins` | 185 | summary>Input pins (poses from upstream nodes).</summary> |
| `AnimGraphPin OutputPin` | 188 | summary>Output pin (pose for downstream nodes).</summary> |
| `AnimGraphNodeReal()` | 190 |  |
| `SkeletonPose? Evaluate(AnimGraphContext context)` | 199 | summary> |
| `abstract SkeletonPose? EvaluateInternal(AnimGraphContext context)` | 214 | summary>Internal evaluation logic (implemented by subclasses).</summary> |
| `SkeletonPose? GetInputPose(int pinIndex, AnimGraphContext context)` | 220 | summary> |
| `virtual void Reset()` | 229 | summary>Reset the node's internal state.</summary> |

#### `YamaEngine.Animation.ClipGraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:240`
- 继承/泛型尾缀：`: AnimGraphNodeReal`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Clip graph node: samples an AnimationClipReal at the current playback time. / Playback time advances by DeltaTime * PlaybackSpeed each frame.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimationClipReal? Clip` | 242 |  |
| `float PlaybackSpeed` | 243 |  |
| `float CurrentTime` | 244 |  |
| `bool Loop` | 245 |  |
| `ClipGraphNode()` | 247 |  |
| `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | 252 |  |
| `override void Reset()` | 279 |  |

#### `YamaEngine.Animation.BlendSpace1DGraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:293`
- 继承/泛型尾缀：`: AnimGraphNodeReal`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 1D blend space graph node. Delegates to a BlendSpace1D blend node. / Reads the axis value from a graph parameter.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BlendSpace1D? BlendSpace` | 295 |  |
| `string ParameterName` | 296 |  |
| `BlendSpace1DGraphNode()` | 298 |  |
| `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | 305 |  |
| `override void Reset()` | 322 |  |

#### `YamaEngine.Animation.BlendSpace2DGraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:336`
- 继承/泛型尾缀：`: AnimGraphNodeReal`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 2D blend space graph node. Delegates to a BlendSpace2D blend node. / Reads X and Y axis values from graph parameters.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BlendSpace2D? BlendSpace` | 338 |  |
| `string ParameterX` | 339 |  |
| `string ParameterY` | 340 |  |
| `BlendSpace2DGraphNode()` | 342 |  |
| `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | 350 |  |
| `override void Reset()` | 367 |  |

#### `YamaEngine.Animation.StateMachineGraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:381`
- 继承/泛型尾缀：`: AnimGraphNodeReal`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / State machine graph node. Wraps an AnimStateMachineReal. Ticks the / state machine each frame and returns the current blended pose.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimStateMachineReal? StateMachine` | 383 |  |
| `StateMachineGraphNode()` | 385 |  |
| `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | 390 |  |
| `override void Reset()` | 423 |  |

#### `YamaEngine.Animation.LayeredBlendGraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:437`
- 继承/泛型尾缀：`: AnimGraphNodeReal`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Layered blend graph node. Delegates to a LayeredBlendNode. Input pins / provide the base layer and overlay layer poses.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LayeredBlendNode? BlendNode` | 439 |  |
| `LayeredBlendGraphNode()` | 441 |  |
| `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | 447 |  |
| `override void Reset()` | 462 |  |

#### `YamaEngine.Animation.AdditiveBlendGraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:476`
- 继承/泛型尾缀：`: AnimGraphNodeReal`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Additive blend graph node. Delegates to an AdditiveBlendNode. / Reads the blend weight from a graph parameter.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AdditiveBlendNode? BlendNode` | 478 |  |
| `string? WeightParameter` | 479 |  |
| `AdditiveBlendGraphNode()` | 481 |  |
| `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | 487 |  |
| `override void Reset()` | 506 |  |

#### `YamaEngine.Animation.IKGraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:520`
- 继承/泛型尾缀：`: AnimGraphNodeReal`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / IK graph node. Applies an IK solver to the input pose. / Reads the IK target position and weight from graph parameters.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IKSolverType SolverType` | 523 |  |
| `TwoBoneIKSolverReal TwoBoneSolver` | 524 |  |
| `LookAtIKSolver LookAtSolver` | 525 |  |
| `FABRIKSolverReal FABRIKSolver` | 526 |  |
| `CCDIKSolverReal CCDSolver` | 527 |  |
| `LimbIKSolver LimbSolver` | 528 |  |
| `SpringIKSolver SpringSolver` | 529 |  |
| `string? TargetXParam` | 532 | summary>Parameter name for the IK target position (X, Y, Z as separate params or combined).</summary> |
| `string? TargetYParam` | 533 |  |
| `string? TargetZParam` | 534 |  |
| `string? WeightParam` | 537 | summary>Parameter name for the IK weight.</summary> |
| `IKGraphNode()` | 539 |  |
| `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | 544 |  |
| `override void Reset()` | 610 |  |

#### `YamaEngine.Animation.TransformBoneGraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:625`
- 继承/泛型尾缀：`: AnimGraphNodeReal`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Transform bone graph node. Applies a transform (position/rotation/scale) / to specific bones in the input pose. Useful for procedural bone adjustments

#### `YamaEngine.Animation.BoneTransformEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:628`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>A bone transform entry.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BoneIndex` | 630 |  |
| `Vector3 PositionDelta` | 631 |  |
| `Quaternion RotationDelta` | 632 |  |
| `Vector3 ScaleDelta` | 633 |  |
| `float Weight` | 634 |  |
| `List<BoneTransformEntry> BoneTransforms` | 637 |  |
| `string? WeightParam` | 640 | summary>Parameter name for the overall weight.</summary> |
| `TransformBoneGraphNode()` | 642 |  |
| `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | 647 |  |

#### `YamaEngine.Animation.SplineGraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:696`
- 继承/泛型尾缀：`: AnimGraphNodeReal`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Spline graph node. Distributes a chain of bones along a Catmull-Rom spline. / The spline is defined by control points read from parameters or set directly.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> ControlPoints` | 699 | summary>Control points defining the Catmull-Rom spline.</summary> |
| `List<int> BoneChain` | 702 | summary>Bone indices to distribute along the spline (root to tip).</summary> |
| `float Tension` | 705 | summary>Tension parameter for the spline (0 = uniform, higher = tighter).</summary> |
| `SplineGraphNode()` | 707 |  |
| `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | 712 |  |

#### `YamaEngine.Animation.RagdollGraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:820`
- 继承/泛型尾缀：`: AnimGraphNodeReal`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Ragdoll graph node. Simulates a simple physics ragdoll by applying / gravity and velocity to bones, with distance constraints to maintain

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<int> BoneChain` | 823 | summary>Bone indices in the ragdoll chain (root to extremities).</summary> |
| `Vector3 Gravity` | 826 | summary>Gravity acceleration.</summary> |
| `float Damping` | 829 | summary>Damping coefficient.</summary> |
| `float BlendWeight` | 832 | summary>Blend weight between animated pose (0) and physics pose (1).</summary> |
| `string? BlendWeightParam` | 835 | summary>Parameter name for the blend weight.</summary> |
| `RagdollGraphNode()` | 843 |  |
| `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | 848 |  |
| `override void Reset()` | 968 |  |

#### `YamaEngine.Animation.PoseSnapshotGraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:985`
- 继承/泛型尾缀：`: AnimGraphNodeReal`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Pose snapshot graph node. Captures the current input pose and can / replay it later. Useful for freeze-frame effects, pose blending, or

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SkeletonPose? Snapshot` | 988 | summary>The stored snapshot pose.</summary> |
| `bool CaptureRequested` | 991 | summary>If true, capture a snapshot on the next evaluation.</summary> |
| `bool UseSnapshot` | 994 | summary>If true, output the snapshot instead of the live input.</summary> |
| `float BlendWeight` | 997 | summary>Blend weight between live input (0) and snapshot (1).</summary> |
| `string? BlendWeightParam` | 1000 | summary>Parameter name for the blend weight.</summary> |
| `PoseSnapshotGraphNode()` | 1002 |  |
| `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | 1007 |  |
| `void Capture()` | 1035 | summary>Request a snapshot capture on the next evaluation.</summary> |
| `void ClearSnapshot()` | 1041 | summary>Clear the stored snapshot.</summary> |
| `override void Reset()` | 1047 |  |

#### `YamaEngine.Animation.OutputGraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:1063`
- 继承/泛型尾缀：`: AnimGraphNodeReal`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Output graph node. This is the root of the evaluation: the graph / instance evaluates this node, which simply returns its input pose.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `OutputGraphNode()` | 1065 |  |
| `override SkeletonPose? EvaluateInternal(AnimGraphContext context)` | 1071 |  |

#### `YamaEngine.Animation.AnimGraphInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimGraphEvaluatorReal.cs:1092`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Animation graph instance. Holds the graph's node collection, per-node / runtime state, parameter values, and the Tick method that evaluates

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<int, AnimGraphNodeReal> Nodes` | 1095 | summary>All nodes in the graph, keyed by ID.</summary> |
| `int OutputNodeId` | 1098 | summary>The output node ID (root of evaluation).</summary> |
| `Skeleton? Skeleton` | 1101 | summary>The skeleton for this instance.</summary> |
| `Dictionary<string, float> Parameters` | 1104 | summary>Float parameter values.</summary> |
| `Dictionary<string, bool> BoolParameters` | 1107 | summary>Bool parameter values.</summary> |
| `SkeletonPose? CurrentPose` | 1113 | summary>The last evaluated output pose.</summary> |
| `Matrix4x4 ComponentTransform` | 1116 | summary>Component (actor) world transform.</summary> |
| `int LODBoneCount` | 1119 | summary>LOD bone count (0 or negative = all bones).</summary> |
| `void AddNode(AnimGraphNodeReal node)` | 1122 | summary>Add a node to the graph.</summary> |
| `void Connect(int sourceNodeId, int targetNodeId, int targetPinIndex = 0)` | 1133 | summary> |
| `AnimGraphNodeReal? GetNode(int nodeId)` | 1141 | summary>Get a node by ID.</summary> |
| `AnimGraphNodeReal? GetOutputNode()` | 1147 | summary>Get the output node.</summary> |
| `void SetParameter(string name, float value)` | 1153 | summary>Set a float parameter.</summary> |
| `void SetBoolParameter(string name, bool value)` | 1159 | summary>Set a bool parameter.</summary> |
| `float GetParameter(string name)` | 1165 | summary>Get a float parameter.</summary> |
| `bool GetBoolParameter(string name)` | 1171 | summary>Get a bool parameter.</summary> |
| `void Reset()` | 1177 | summary>Reset all nodes (clear playback state).</summary> |
| `SkeletonPose? Tick(float deltaTime)` | 1190 | summary> |
| `SkeletonPose? GetCurrentPose()` | 1252 | summary> |

### 源文件 `YamaEngine/Animation/AnimGraphRuntime.cs`

该文件 1159 行；下列 21 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.RuntimeGraph.EvaluationContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary> / 单帧求值上下文。在整张图求值期间共享，携带骨架、骨骼数、时间、同步组与根运动累加器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Skeleton Skeleton` | 39 | summary>目标骨架。</summary> |
| `int BoneCount` | 42 | summary>骨骼数（缓存以避免频繁访问）。</summary> |
| `float DeltaTime` | 45 | summary>本帧增量时间（秒）。</summary> |
| `float CurrentTime` | 48 | summary>累计运行时间（秒）。</summary> |
| `int FrameId` | 51 | summary>当前帧 ID，用于节点姿势缓存判定。</summary> |
| `AnimSyncGroupManager SyncGroups` | 54 | summary>同步组管理器。</summary> |
| `RootMotionAccumulator RootMotion` | 57 | summary>根运动累加器（各 PoseNode 提取后累加）。</summary> |
| `EvaluationContext(Skeleton skeleton)` | 59 |  |

#### `YamaEngine.Animation.RuntimeGraph.AnimGraphNode`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:74`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary> / 运行时动画图节点基类。所有节点（Pose/Blend/State/Slot/Layer）均继承此类。 / 提供：子节点列表、权重、启用开关、本帧姿势缓存与生命周期回调。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 79 | summary>节点唯一标识（自动分配）。</summary> |
| `string Name` | 82 | summary>节点名称（调试用）。</summary> |
| `List<AnimGraphNode> Children` | 85 | summary>子节点列表。</summary> |
| `AnimGraphNode? Parent` | 88 | summary>父节点（拓扑排序与依赖追踪用）。</summary> |
| `float Weight` | 91 | summary>节点权重（混合时使用）。</summary> |
| `bool Enabled` | 94 | summary>是否启用。</summary> |
| `AnimPoseOutput? CachedPose` | 97 | summary>本帧求值输出（缓存）。</summary> |
| `int LastEvalFrame = -1` | 100 | summary>上次求值的帧 ID。</summary> |
| `virtual void OnInitialize(Skeleton skeleton)` | 103 | summary>初始化（图初始化时调用一次）。</summary> |
| `virtual void OnUpdate(float deltaTime, EvaluationContext ctx)` | 106 | summary>每帧更新逻辑（在求值前调用）。</summary> |
| `abstract void OnEvaluate(EvaluationContext ctx)` | 109 | summary>求值：生成输出姿势并写入 <see cref="CachedPose"/>。</summary> |
| `virtual void OnReset()` | 112 | summary>重置节点状态。</summary> |
| `AnimPoseOutput? Evaluate(EvaluationContext ctx)` | 117 | summary> |
| `T AddChild<T>(T child) where T : AnimGraphNode` | 127 | summary>添加子节点并建立父子关系。</summary> |

#### `YamaEngine.Animation.RuntimeGraph.PoseNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:146`
- 继承/泛型尾缀：`: AnimGraphNode`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary> / 姿势节点：播放一个 <see cref="AnimationClip"/>，是动画图的叶子节点。 / 支持播放速率、循环、同步组、根运动提取。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimationClip? Clip` | 149 | summary>动画剪辑引用。</summary> |
| `float PlayRate` | 152 | summary>播放速率。</summary> |
| `bool Loop` | 155 | summary>是否循环。</summary> |
| `float CurrentTime` | 158 | summary>当前播放时间（秒）。</summary> |
| `string? SyncGroupName` | 161 | summary>同步组名称（非空时由同步组驱动时间）。</summary> |
| `int RootBoneIndex` | 164 | summary>根骨骼索引（-1 表示使用 0 号骨骼）。用于根运动提取。</summary> |
| `bool ExtractRootMotion` | 167 | summary>是否提取根运动。</summary> |
| `float RootMotionWeight` | 170 | summary>本节点对根运动的贡献权重。</summary> |
| `PoseNode()` | 175 |  |
| `PoseNode(AnimationClip clip) : this()` | 177 |  |
| `float Length` | 180 | summary>剪辑长度（秒），无剪辑时返回 0。</summary> |
| `override void OnInitialize(Skeleton skeleton)` | 182 |  |
| `override void OnUpdate(float deltaTime, EvaluationContext ctx)` | 188 |  |
| `override void OnEvaluate(EvaluationContext ctx)` | 221 |  |

#### `YamaEngine.Animation.RuntimeGraph.BlendNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:251`
- 继承/泛型尾缀：`: AnimGraphNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary> / 混合节点：将多个子节点的输出按权重加权混合。 / 平移/缩放使用线性插值加权求和，旋转使用顺序球面插值（按归一化权重）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<float> InputWeights` | 254 | summary>每个子节点对应的权重（与 <see cref="AnimGraphNode.Children"/> 一一对应）。</summary> |
| `BlendNode()` | 256 |  |
| `void AddInput(AnimGraphNode child, float weight)` | 259 | summary>添加一个带权重的子节点。</summary> |
| `override void OnEvaluate(EvaluationContext ctx)` | 265 |  |

#### `YamaEngine.Animation.RuntimeGraph.RuntimeGraphState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:359`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary>运行时动画图状态：名称 + 运动节点 + 播放速率。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 361 |  |
| `AnimGraphNode Motion` | 362 |  |
| `float Speed` | 363 |  |

#### `YamaEngine.Animation.RuntimeGraph.RuntimeGraphTransition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:367`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary>状态转换：源 -> 目标 + 条件 + 混合时长。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string From` | 369 |  |
| `string To` | 370 |  |
| `Func<EvaluationContext, bool> Condition` | 371 |  |
| `float BlendDuration` | 372 |  |
| `bool Triggered` | 373 |  |

#### `YamaEngine.Animation.RuntimeGraph.StateNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:379`
- 继承/泛型尾缀：`: AnimGraphNode`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary> / 状态机节点：在多个状态间转换，转换时按时长混合上一状态与目标状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<string, RuntimeGraphState> States` | 382 | summary>所有状态。</summary> |
| `List<RuntimeGraphTransition> Transitions` | 385 | summary>转换规则。</summary> |
| `string CurrentStateName` | 388 | summary>当前状态名。</summary> |
| `StateNode()` | 394 |  |
| `void AddState(RuntimeGraphState state)` | 396 |  |
| `override void OnInitialize(Skeleton skeleton)` | 402 |  |
| `void GotoState(string name, bool instant = false)` | 409 | summary>强制跳转到指定状态（不经过混合）。</summary> |
| `override void OnUpdate(float deltaTime, EvaluationContext ctx)` | 426 |  |
| `override void OnEvaluate(EvaluationContext ctx)` | 466 |  |

#### `YamaEngine.Animation.RuntimeGraph.SlotNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:527`
- 继承/泛型尾缀：`: AnimGraphNode`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary> / 插槽节点：默认输出基础子节点的姿势，可被外部设置的 OverridePose 按权重覆盖。 / 用于蒙太奇、上层动画注入等场景。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SlotName` | 530 | summary>插槽名称。</summary> |
| `AnimPoseOutput? OverridePose` | 533 | summary>外部覆盖姿势（由蒙太奇系统设置）。</summary> |
| `float OverrideWeight` | 536 | summary>覆盖权重 [0,1]。</summary> |
| `bool[]? OverrideMask` | 539 | summary>覆盖骨骼掩码（null 表示全身）。</summary> |
| `SlotNode()` | 541 |  |
| `override void OnEvaluate(EvaluationContext ctx)` | 543 |  |

#### `YamaEngine.Animation.RuntimeGraph.AnimLayerBlendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:580`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary>动画层混合模式。</summary>

#### `YamaEngine.Animation.RuntimeGraph.BoneMask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:591`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary>骨骼掩码：决定层作用于哪些骨骼。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool[] PerBone` | 594 | summary>每骨骼开关。</summary> |
| `BoneMask(int boneCount)` | 596 |  |
| `static BoneMask FullBody(int boneCount)` | 599 | summary>全身掩码（全部为 true）。</summary> |
| `static BoneMask Empty(int boneCount)` | 607 | summary>空掩码（全部为 false）。</summary> |
| `static BoneMask FromNames(Skeleton skeleton, IEnumerable<string> boneNames, bool includeChildren = true)` | 610 | summary>从骨骼名称集合构造掩码（含子骨骼）。</summary> |

#### `YamaEngine.Animation.RuntimeGraph.AnimLayer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:637`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary>动画层：源节点 + 掩码 + 权重 + 模式。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimGraphNode? Source` | 639 |  |
| `BoneMask? Mask` | 640 |  |
| `float Weight` | 641 |  |
| `AnimLayerBlendMode Mode` | 642 |  |

#### `YamaEngine.Animation.RuntimeGraph.LayerNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:649`
- 继承/泛型尾缀：`: AnimGraphNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary> / 分层混合节点：子节点 0 为基础姿势，<see cref="Layers"/> 为叠加其上的各动画层。 / 支持 Replace / Additive / Weighted 三种模式，并按骨骼掩码限制作用范围。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<AnimLayer> Layers` | 652 | summary>动画层列表。</summary> |
| `LayerNode()` | 654 |  |
| `override void OnEvaluate(EvaluationContext ctx)` | 656 |  |

#### `YamaEngine.Animation.RuntimeGraph.RootMotionDelta`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:707`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary>根运动增量（单帧）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Translation` | 709 |  |
| `Quaternion Rotation` | 710 |  |
| `static RootMotionDelta Identity` | 712 |  |
| `static RootMotionDelta operator *(RootMotionDelta d, float s)` | 718 |  |

#### `YamaEngine.Animation.RuntimeGraph.RootMotionExtractor`

- 类别：`public static class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:729`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary> / 根运动提取器：从动画剪辑在两个时间点采样根骨骼，计算位移与旋转增量。 / 根骨骼的局部平移偏移 / 旋转变化即为根运动（根骨骼无父骨骼，世界=局部）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RootMotionDelta Extract(AnimationClip clip, Skeleton skeleton, float prevTime, float curTime, int rootBoneIndex)` | 732 | summary>提取 [prevTime, curTime] 区间内根骨骼的运动增量。</summary> |

#### `YamaEngine.Animation.RuntimeGraph.RootMotionAccumulator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:750`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary>根运动累加器：按权重累加多个来源的根运动增量并合成最终结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Add(RootMotionDelta delta, float weight)` | 757 | summary>累加一个来源的根运动增量。</summary> |
| `RootMotionDelta Result` | 767 | summary>当前合成的根运动增量。</summary> |
| `void Reset()` | 774 | summary>重置（每帧求值前调用）。</summary> |

#### `YamaEngine.Animation.RuntimeGraph.RuntimeAnimCurve`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:787`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary>简单的浮点动画曲线（线性插值，键按时间升序）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<(float Time, float Value)> Keys` | 790 | summary>键列表（时间, 值）。</summary> |
| `bool ClampExtrapolate` | 793 | summary>采样前 / 后的取值策略。</summary> |
| `void AddKey(float time, float value)` | 795 |  |
| `float Evaluate(float t)` | 802 | summary>在时间 t 处求值。</summary> |

#### `YamaEngine.Animation.RuntimeGraph.CurveBoneWeightDriver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:833`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary> / 曲线骨骼权重驱动器：将一条 <see cref="RuntimeAnimCurve"/> 的求值结果映射为每骨骼权重。 / 可用于驱动 IK / 层 / 变形目标的影响权重。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RuntimeAnimCurve Curve` | 836 | summary>驱动曲线。</summary> |
| `float InputValue` | 839 | summary>曲线输入值（时间或任意参数）。</summary> |
| `BoneMask? TargetBones` | 842 | summary>作用骨骼掩码（null 表示全身）。</summary> |
| `float MinWeight` | 845 | summary>权重下限（曲线值为 0 时的权重）。</summary> |
| `float MaxWeight` | 848 | summary>权重上限（曲线值为 1 时的权重）。</summary> |
| `float CurveScale` | 851 | summary>曲线值缩放（默认曲线输出 [0,1]）。</summary> |
| `float[] ComputeBoneWeights(Skeleton skeleton)` | 854 | summary>计算每骨骼权重数组。</summary> |
| `float CurrentScalarWeight` | 870 | summary>当前标量权重（曲线求值后映射到 [MinWeight, MaxWeight]）。</summary> |

#### `YamaEngine.Animation.RuntimeGraph.AnimSyncGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:889`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary> / 动画同步组：同组内的 <see cref="PoseNode"/> 共享同一归一化进度（0..1）， / 使不同长度的动画在相位上保持同步（例如上下半身共用一个周期）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 892 | summary>组名。</summary> |
| `List<PoseNode> Members` | 895 | summary>组成员。</summary> |
| `PoseNode? Leader` | 898 | summary>组长（其长度作为同步基准；为 null 时使用最长成员）。</summary> |
| `float NormalizedTime` | 901 | summary>当前归一化进度 [0,1)。</summary> |
| `float PlayRate` | 904 | summary>同步组播放速率。</summary> |
| `AnimSyncGroup(string name)` | 906 |  |
| `void AddMember(PoseNode node)` | 909 | summary>添加成员。</summary> |
| `void SetLeader(PoseNode node)` | 919 | summary>设置组长。</summary> |
| `float GroupLength` | 925 | summary>基准长度（秒）。</summary> |
| `void Tick(float deltaTime)` | 937 | summary>每帧推进：更新归一化进度并写入各成员的当前时间。</summary> |
| `void SetNormalizedTime(float t)` | 969 | summary>跳转到指定归一化时间（所有成员）。</summary> |

#### `YamaEngine.Animation.RuntimeGraph.AnimSyncGroupManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:984`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary>同步组管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimSyncGroup GetOrCreate(string name)` | 988 |  |
| `AnimSyncGroup? Find(string name)` | 998 |  |
| `void TickAll(float deltaTime)` | 1002 | summary>推进所有同步组。</summary> |
| `IEnumerable<AnimSyncGroup> All` | 1007 |  |

#### `YamaEngine.Animation.RuntimeGraph.RuntimeAnimGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:1015`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary>运行时动画图：持有根节点与全部节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimGraphNode? Root` | 1018 | summary>根节点。</summary> |
| `List<AnimGraphNode> AllNodes` | 1021 | summary>全部节点（含根与所有子节点）。</summary> |
| `void AddNode(AnimGraphNode node)` | 1024 | summary>添加节点。</summary> |
| `void Collect(AnimGraphNode? root)` | 1030 | summary>递归收集以 root 为根的所有节点到 AllNodes。</summary> |
| `void Initialize(Skeleton skeleton)` | 1045 | summary>初始化所有节点。</summary> |
| `void ResetAll()` | 1051 | summary>重置所有节点。</summary> |

#### `YamaEngine.Animation.RuntimeGraph.RuntimeGraphEvaluator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimGraphRuntime.cs:1061`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation.RuntimeGraph`
- 源码注释摘要：summary> / 运行时图求值器：对图进行拓扑排序，按依赖顺序（叶子->根）求值， / 同帧内节点结果缓存（<see cref="AnimGraphNode.Evaluate"/> 保证）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RuntimeAnimGraph Graph` | 1069 |  |
| `EvaluationContext Context` | 1070 |  |
| `RuntimeGraphEvaluator(Skeleton skeleton, RuntimeAnimGraph graph)` | 1072 |  |
| `void Rebuild()` | 1081 | summary>重建拓扑求值顺序（图结构变化后调用）。</summary> |
| `AnimPoseOutput? Evaluate(float deltaTime)` | 1087 | summary>每帧求值入口，返回根节点的输出姿势。</summary> |
| `RootMotionDelta GetRootMotion()` | 1111 | summary>当前帧合成的根运动增量。</summary> |

### 源文件 `YamaEngine/Animation/AnimMontageSystem.cs`

该文件 638 行；下列 8 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.MontageSection`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimMontageSystem.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 蒙太奇段。定义一段连续动画，由多个 Segment 组成。 / 段可以顺序播放或根据分支点跳转。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 35 | summary>段名称。</summary> |
| `List<int> SegmentIndices` | 38 | summary>该段包含的片段索引列表。</summary> |
| `float LengthSeconds` | 41 | summary>段的总时长（秒）。</summary> |
| `string NextSection` | 44 | summary>播放完成后自动过渡到的下一个段名称。</summary> |
| `string EndNotifyName` | 47 | summary>该段播放完成的 Notify 事件名称。</summary> |

#### `YamaEngine.Animation.MontageSlot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimMontageSystem.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 蒙太奇插槽。蒙太奇通过插槽名称注入动画图的 Slot 节点。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 60 | summary>插槽名称。</summary> |
| `List<int> SegmentIndices` | 63 | summary>该插槽中的片段索引列表。</summary> |

#### `YamaEngine.Animation.MontageSegment`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimMontageSystem.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 蒙太奇中的单个动画片段。引用 AnimationClip 并在指定时间范围内播放。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimationClip? Clip` | 76 | summary>动画剪辑引用。</summary> |
| `float StartTime` | 79 | summary>起始时间（秒，在剪辑内）。</summary> |
| `float EndTime` | 82 | summary>结束时间（秒，在剪辑内）。</summary> |
| `float PlayRate` | 85 | summary>播放速率。</summary> |
| `string SlotName` | 88 | summary>所属插槽名称。</summary> |
| `float Length` | 91 | summary>片段时长。</summary> |
| `SkeletonPose Sample(Skeleton skeleton, float localTime)` | 94 | summary>在指定时间采样该片段。</summary> |

#### `YamaEngine.Animation.BranchPoint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimMontageSystem.cs:110`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 蒙太奇分支点。在指定时间触发 Notify 事件。 / 可用于触发音效、粒子、游戏逻辑或段跳转。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TimeSeconds` | 113 | summary>触发时间（秒，相对于片段起始）。</summary> |
| `string NotifyName` | 116 | summary>Notify 名称。</summary> |
| `Func<MontageInstance, bool>? TriggerCondition` | 119 | summary>触发条件。</summary> |
| `Action<MontageInstance>? OnTrigger` | 122 | summary>触发回调。</summary> |

#### `YamaEngine.Animation.AnimMontage`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimMontageSystem.cs:136`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 蒙太奇资产。类似 UE5 的 UAnimMontage。 / 包含段（Sections）、插槽（Slots）、片段（Segments）、分支点（BranchPoints）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 139 | summary>蒙太奇名称。</summary> |
| `float LengthSeconds` | 142 | summary>总时长（秒）。</summary> |
| `List<MontageSection> Sections` | 145 | summary>段列表。</summary> |
| `List<MontageSlot> Slots` | 148 | summary>插槽列表。</summary> |
| `List<MontageSegment> Segments` | 151 | summary>片段列表。</summary> |
| `List<BranchPoint> BranchPoints` | 154 | summary>分支点列表。</summary> |
| `float BlendInTime` | 157 | summary>默认淡入时间（秒）。</summary> |
| `float BlendOutTime` | 160 | summary>默认淡出时间（秒）。</summary> |
| `string DefaultSlotName` | 163 | summary>默认插槽名称。</summary> |
| `MontageSection AddSection(string name, float length, string nextSection = "")` | 170 | summary>添加一个段。</summary> |
| `MontageSlot AddSlot(string name)` | 184 | summary>添加一个插槽。</summary> |
| `MontageSegment AddSegment(AnimationClip clip, float startTime, float endTime, string slotName = "DefaultSlot")` | 192 | summary>添加一个片段。</summary> |
| `BranchPoint AddBranchPoint(float timeSeconds, string notifyName)` | 206 | summary>添加一个分支点。</summary> |
| `int FindSectionIndex(string name)` | 218 | summary>查找段索引。</summary> |
| `List<MontageSegment> GetSegmentsForSlot(string slotName)` | 226 | summary>获取指定插槽的所有片段。</summary> |

#### `YamaEngine.Animation.MontageSyncGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimMontageSystem.cs:244`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 蒙太奇同步组。多个蒙太奇实例可加入同一同步组， / 确保它们的播放进度在组内同步（用于多人游戏或镜像动画）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 247 | summary>组名称。</summary> |
| `void AddInstance(MontageInstance instance)` | 253 | summary>添加实例到同步组。</summary> |
| `void RemoveInstance(MontageInstance instance)` | 260 | summary>移除实例。</summary> |
| `void Sync()` | 269 | summary> |
| `int Count` | 286 | summary>同步组内的实例数量。</summary> |
| `void Clear()` | 289 | summary>清除所有实例。</summary> |

#### `YamaEngine.Animation.MontageInstanceState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimMontageSystem.cs:297`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>蒙太奇实例状态。</summary>

#### `YamaEngine.Animation.MontageInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimMontageSystem.cs:314`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 蒙太奇运行时实例。管理蒙太奇的播放状态、进度、淡入淡出。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimMontage Montage` | 317 | summary>所属蒙太奇资产。</summary> |
| `Skeleton Skeleton` | 320 | summary>目标骨架。</summary> |
| `float PlayRate` | 325 | summary>播放速率。</summary> |
| `float BlendInTime` | 328 | summary>淡入时间（秒）。</summary> |
| `float BlendOutTime` | 331 | summary>淡出时间（秒）。</summary> |
| `MontageInstanceState State` | 336 | summary>当前状态。</summary> |
| `float CurrentTime` | 339 | summary>播放进度（秒）。</summary> |
| `float NormalizedTime` | 342 | summary>标准化播放时间 [0, 1]。</summary> |
| `int CurrentSectionIndex` | 347 | summary>当前段索引。</summary> |
| `float BlendProgress` | 350 | summary>淡入淡出进度 [0, 1]。</summary> |
| `bool IsActive` | 353 | summary>是否处于活动状态。</summary> |
| `bool IsBlendingOut` | 356 | summary>是否正在淡出。</summary> |
| `bool IsFinished` | 359 | summary>是否已完成。</summary> |
| `MontageSyncGroup? SyncGroup` | 362 | summary>可选同步组。</summary> |
| `Action<MontageInstance>? OnFinished` | 370 | summary>完成回调。</summary> |
| `Action<MontageInstance>? OnInterrupted` | 373 | summary>中断回调。</summary> |
| `Action<MontageInstance, string>? OnSectionEnd` | 376 | summary>段结束回调。</summary> |
| `Action<MontageInstance, BranchPoint>? OnBranchPoint` | 379 | summary>分支点触发回调。</summary> |
| `MontageInstance(AnimMontage montage, Skeleton skeleton)` | 382 | summary>构造函数。</summary> |
| `void StartBlendIn(float? blendTime = null)` | 398 | summary>开始淡入。</summary> |
| `void StartBlendOut(float? blendTime = null)` | 409 | summary>开始淡出。</summary> |
| `void Update(float deltaTime)` | 421 | summary>每帧更新。</summary> |
| `void JumpToSection(string sectionName)` | 501 | summary>跳转到指定段。</summary> |
| `void JumpToSection(int sectionIndex)` | 508 | summary>跳转到指定段索引。</summary> |
| `void SetNormalizedTime(float normalizedTime)` | 522 | summary>设置标准化时间。</summary> |
| `AnimPoseOutput? SampleCurrentPose()` | 580 | summary>采样当前帧的蒙太奇姿态。</summary> |
| `bool UsesSlot(string slotName)` | 623 | summary>检查是否使用指定插槽。</summary> |
| `float GetSlotWeight(string slotName)` | 633 | summary>获取指定插槽的混合权重。</summary> |

### 源文件 `YamaEngine/Animation/AnimNodeScriptSystem.cs`

该文件 613 行；下列 9 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.AnimNodeScriptVariableType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimNodeScriptSystem.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>蓝图变量类型。</summary>

#### `YamaEngine.Animation.AnimNodeScriptVariable`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimNodeScriptSystem.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>蓝图变量定义，包含名称/类型/默认值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 42 |  |
| `AnimNodeScriptVariableType Type` | 43 |  |
| `float FloatValue` | 46 |  |
| `int IntValue` | 47 |  |
| `bool BoolValue` | 48 |  |
| `Vector3 Vector3Value` | 49 |  |
| `string BoneName` | 51 | summary>骨骼引用（骨骼名称 -> 运行时解析为索引）。</summary> |
| `int BoneIndex` | 52 |  |
| `AnimNodeScriptVariable()` | 54 |  |
| `AnimNodeScriptVariable(string name, AnimNodeScriptVariableType type)` | 56 |  |
| `AnimNodeScriptVariable Clone()` | 63 | summary>创建变量的深拷贝。</summary> |

#### `YamaEngine.Animation.AnimPoseOutput`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimNodeScriptSystem.cs:84`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>动画节点评估输出，包含局部空间骨骼变换数组。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BoneCount` | 87 | summary>骨骼数。</summary> |
| `Vector3[] Translations` | 90 | summary>局部空间平移偏移（相对于绑定姿态）。</summary> |
| `Quaternion[] Rotations` | 93 | summary>局部空间旋转。</summary> |
| `Vector3[] Scales` | 96 | summary>局部空间缩放偏移。</summary> |
| `Dictionary<string, float> Curves = new(StringComparer.OrdinalIgnoreCase)` | 99 | summary>曲线值（名称到浮点值的映射，用于 MorphTarget/材质参数）。</summary> |
| `Vector3 RootMotionDeltaTranslation` | 102 | summary>根骨骼运动增量（delta 位移 + 旋转）。</summary> |
| `Quaternion RootMotionDeltaRotation = Quaternion.Identity` | 103 |  |
| `static AnimPoseOutput Create(int boneCount)` | 106 | summary>构建指定骨骼数的空输出。</summary> |
| `void CopyFromSkeletonPose(Skeleton skeleton, SkeletonPose pose)` | 124 | summary>从 SkeletonPose 复制数据。</summary> |
| `void CopyFromSkeletonPose(Skeleton skeleton, object? pose)` | 136 | summary>兼容重载：从以 object 形式返回的姿势复制（混合空间占位返回类型）。</summary> |
| `void WriteToSkeletonPose(Skeleton skeleton, SkeletonPose pose)` | 153 | summary>写入 SkeletonPose。</summary> |
| `AnimPoseOutput Clone()` | 165 | summary>深拷贝。</summary> |

#### `YamaEngine.Animation.AnimNodeBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Animation/AnimNodeScriptSystem.cs:186`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 动画节点基类。所有动画图的节点（状态机、混合空间、姿势节点等）都继承此类。 / 类似 UE4/UE5 的 FAnimNode_Base。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string NodeName` | 189 | summary>节点名称（调试用）。</summary> |
| `int LODThreshold` | 192 | summary>节点的 LOD 阈值。当骨骼网格体的 LOD 级别大于此值时跳过评估。</summary> |
| `int CurrentLOD` | 195 | summary>当前 LOD 级别（由评估器设置）。</summary> |
| `bool LODPass` | 198 | summary>是否已通过 LOD 检查。</summary> |
| `List<AnimNodeBase> InputLinks` | 201 | summary>输入连接列表（子节点）。</summary> |
| `AnimPoseOutput OutputPose` | 204 | summary>评估输出。</summary> |
| `virtual void OnInitialize(Skeleton skeleton)` | 210 | summary>初始化节点。</summary> |
| `virtual void OnUpdate(float deltaTime)` | 213 | summary>每帧更新逻辑。</summary> |
| `abstract void OnEvaluate(AnimPoseOutput output)` | 216 | summary>评估节点，生成输出姿态。</summary> |
| `virtual void OnReset()` | 219 | summary>重置节点状态（用于回放/重新初始化）。</summary> |
| `void AddInputLink(AnimNodeBase child)` | 222 | summary>添加输入连接。</summary> |

#### `YamaEngine.Animation.AnimGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimNodeScriptSystem.cs:237`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 动画图表。包含动画节点树（状态机 + 混合空间 + 姿势混合链）以及事件图表引用。 / AnimGraph 是 AnimNodeScript 的核心资产内容。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimNodeBase RootNode` | 240 | summary>根节点。通常是 AnimStateMachineNode 或 AnimPoseBlendNode。</summary> |
| `List<AnimNodeBase> AllNodes` | 243 | summary>所有节点列表（用于拓扑排序和生命周期管理）。</summary> |
| `void AddNode(AnimNodeBase node)` | 246 | summary>添加节点并注册到图。</summary> |
| `void Initialize(Skeleton skeleton)` | 253 | summary>初始化所有节点。</summary> |
| `void ResetAll()` | 260 | summary>重置所有节点。</summary> |

#### `YamaEngine.Animation.AnimNodeScript`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimNodeScriptSystem.cs:275`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 动画蓝图资产。类似 UE5 的 UAnimNodeScript。 / 包含动画图表（AnimGraph）、事件图表（EventGraph/C# 脚本化逻辑）和暴露的变量。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 278 | summary>蓝图名称。</summary> |
| `AnimGraph AnimGraph` | 281 | summary>动画图表（姿势评估图）。</summary> |
| `List<AnimNodeScriptEventAction> EventGraphActions` | 284 | summary>事件图表中的脚本动作列表（序列化委托）。</summary> |
| `List<AnimNodeScriptVariable> Variables` | 287 | summary>蓝图中暴露的参数定义。</summary> |
| `string TargetSkeletonGuid` | 290 | summary>目标骨架的 GUID（用于资产验证）。</summary> |
| `AnimNodeScriptVariable AddVariable(string name, AnimNodeScriptVariableType type, object? defaultValue = null)` | 293 | summary>添加变量。</summary> |
| `AnimInstance CreateInstance(Skeleton skeleton)` | 312 | summary>创建该动画蓝图的一个运行时实例。</summary> |

#### `YamaEngine.Animation.AnimNodeScriptEventAction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimNodeScriptSystem.cs:328`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 事件图表中的单个动作。可序列化为函数名+参数字典， / 运行时由 AnimInstance 执行。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ActionName` | 331 | summary>动作名称/函数签名。</summary> |
| `Dictionary<string, string> Parameters` | 334 | summary>参数列表（字符串键值对）。</summary> |
| `void Execute(AnimInstance instance)` | 337 | summary>执行此动作。</summary> |

#### `YamaEngine.Animation.AnimInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimNodeScriptSystem.cs:359`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 运行时动画实例。类似 UE5 的 UAnimInstance。 / 每帧流程：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimNodeScript NodeScript` | 362 | summary>所属动画蓝图资产。</summary> |
| `Skeleton Skeleton` | 365 | summary>目标骨架。</summary> |
| `SkeletalMeshComponent? SkeletalMeshComponent` | 368 | summary>骨架网格组件引用（外部设置）。</summary> |
| `WeakReference<object>? OwnerRef` | 371 | summary>拥有者 Pawn/Entity（外部设置，弱引用避免 GC 问题）。</summary> |
| `Dictionary<string, AnimNodeScriptVariable> Variables` | 374 | summary>蓝图变量运行时值存储（名称到值）。</summary> |
| `SkeletonPose CurrentPose` | 377 | summary>当前评估出的局部空间姿态。</summary> |
| `Vector3 RootMotionDeltaTranslation` | 380 | summary>当前帧评估输出的根运动增量。</summary> |
| `Quaternion RootMotionDeltaRotation` | 381 |  |
| `AnimInstance(AnimNodeScript nodescript, Skeleton skeleton)` | 395 | summary>初始化回调钩子。（子类可重写）</summary> |
| `virtual void NativeInitializeAnimation()` | 409 | summary>初始化时调用。子类可在此钩子中设置初始变量值。</summary> |
| `virtual void NativeUpdateAnimation(float deltaTime)` | 418 | summary>每帧更新（主线程）。由外部每帧调用。</summary> |
| `virtual void NativeThreadSafeUpdateAnimation()` | 426 | summary>工作线程安全更新（可选）。</summary> |
| `virtual void EvaluateAnimation(float deltaTime)` | 430 | summary>评估动画图，输出最终姿态。由外部每帧调用。</summary> |
| `MontageInstance? Montage_Play(AnimMontage montage, float blendInTime = -1f, float playRate = 1f)` | 452 | summary>播放蒙太奇。</summary> |
| `void Montage_Stop(MontageInstance instance, float blendOutTime = -1f)` | 467 | summary>停止蒙太奇。</summary> |
| `void Montage_JumpToSection(MontageInstance instance, string sectionName)` | 476 | summary>跳转到蒙太奇的指定段。</summary> |
| `void Montage_StopAll(float blendOutTime = 0.25f)` | 483 | summary>停止所有蒙太奇。</summary> |
| `float GetFloat(string name)` | 493 |  |
| `void SetFloat(string name, float value)` | 496 |  |
| `int GetInt(string name)` | 502 |  |
| `void SetInt(string name, int value)` | 505 |  |
| `bool GetBool(string name)` | 511 |  |
| `void SetBool(string name, bool value)` | 514 |  |
| `Vector3 GetVector3(string name)` | 520 |  |
| `void SetVector3(string name, Vector3 value)` | 523 |  |
| `int GetBoneIndex(string name)` | 529 |  |
| `void SetBoneReference(string name, string boneName)` | 536 |  |
| `void ResetRootMotion()` | 588 | summary>重置根运动跟踪。</summary> |

#### `YamaEngine.Animation.SkeletalMeshComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimNodeScriptSystem.cs:602`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 骨架网格体组件（轻量封装，用于 AnimInstance 引用）。 / 完整的 SkeletalMeshComponent 在引擎其他位置定义，此处仅为引用桥接。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 604 |  |
| `Skeleton Skeleton` | 605 |  |
| `AnimInstance? AnimInstance` | 606 |  |
| `SkeletalMeshComponent(Skeleton skeleton)` | 608 |  |

### 源文件 `YamaEngine/Animation/AnimPoseNode.cs`

该文件 1049 行；下列 11 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.AnimSequencePlayerNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimPoseNode.cs:32`
- 继承/泛型尾缀：`: AnimNodeBase`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 播放一个动画序列。是动画图的叶子节点。 / 相当于 UE5 的 AnimSequencePlayer 节点。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimationClip? Animation` | 35 | summary>动画剪辑引用。</summary> |
| `float PlayRate` | 38 | summary>播放速率。</summary> |
| `float StartPosition` | 41 | summary>起始位置（标准化时间 [0,1]）。</summary> |
| `bool bLoop` | 44 | summary>是否循环。</summary> |
| `float ExplicitTime` | 47 | summary>显式时间设置（若 >= 0 则覆盖内部时间）。</summary> |
| `List<Vector2> TimeRemapCurve` | 50 | summary>时间重映射曲线。键为原时间，值为重映射后的时间。</summary> |
| `float CurrentTime` | 53 | summary>当前播放时间（秒）。</summary> |
| `AnimSequencePlayerNode()` | 57 |  |
| `AnimSequencePlayerNode(AnimationClip clip) : this()` | 62 |  |
| `override void OnInitialize(Skeleton skeleton)` | 67 |  |
| `override void OnUpdate(float deltaTime)` | 73 |  |
| `override void OnEvaluate(AnimPoseOutput output)` | 94 |  |
| `override void OnReset()` | 109 |  |

#### `YamaEngine.Animation.AnimPoseBlendNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimPoseNode.cs:150`
- 继承/泛型尾缀：`: AnimNodeBase`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 将多个输入姿势按权重混合在一起。权重会归一化。 / 相当于 UE5 的 Blend Poses Together 节点。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<AnimNodeBase> InputPoses` | 153 | summary>输入姿势列表。</summary> |
| `List<float> Weights` | 156 | summary>每个输入姿势的权重。</summary> |
| `bool bNormalizeWeights` | 159 | summary>是否自动归一化权重。</summary> |
| `AnimPoseBlendNode()` | 161 |  |
| `void AddPose(AnimNodeBase pose, float weight = 1f)` | 167 | summary>添加一个输入姿势及权重。</summary> |
| `override void OnInitialize(Skeleton skeleton)` | 176 |  |
| `override void OnUpdate(float deltaTime)` | 182 |  |
| `override void OnEvaluate(AnimPoseOutput output)` | 188 |  |
| `override void OnReset()` | 276 |  |

#### `YamaEngine.Animation.AnimSlotNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimPoseNode.cs:293`
- 继承/泛型尾缀：`: AnimNodeBase`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 插槽节点。蒙太奇通过插槽名称注入到此节点。 / 当有蒙太奇播放时，插槽节点输出蒙太奇姿态；

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SlotName` | 296 | summary>插槽名称。</summary> |
| `AnimNodeBase? BasePose` | 299 | summary>基础姿势（下层动画图）。</summary> |
| `float MontageWeight` | 305 | summary>蒙太奇混合权重。</summary> |
| `AnimSlotNode()` | 307 |  |
| `override void OnInitialize(Skeleton skeleton)` | 312 |  |
| `override void OnUpdate(float deltaTime)` | 317 |  |
| `override void OnEvaluate(AnimPoseOutput output)` | 322 |  |
| `override void OnReset()` | 357 |  |

#### `YamaEngine.Animation.AnimApplyAdditiveNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimPoseNode.cs:371`
- 继承/泛型尾缀：`: AnimNodeBase`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 将叠加姿态以加法方式应用到基础姿态上。 / 相当于 UE5 的 Apply Additive 节点。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimNodeBase? BasePose` | 374 | summary>基础姿势。</summary> |
| `AnimNodeBase? AdditivePose` | 377 | summary>叠加姿势。</summary> |
| `float AdditiveWeight` | 380 | summary>叠加权重。</summary> |
| `HashSet<string> BoneFilter` | 383 | summary>叠加骨骼过滤器（为空时影响全身）。</summary> |
| `AnimApplyAdditiveNode()` | 387 |  |
| `override void OnInitialize(Skeleton skeleton)` | 392 |  |
| `override void OnUpdate(float deltaTime)` | 399 |  |
| `override void OnEvaluate(AnimPoseOutput output)` | 405 |  |
| `override void OnReset()` | 442 |  |

#### `YamaEngine.Animation.AnimModifyBoneSpace`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimPoseNode.cs:454`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>变换空间选择。</summary>

#### `YamaEngine.Animation.AnimModifyBoneMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimPoseNode.cs:465`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>变换模式。</summary>

#### `YamaEngine.Animation.AnimModifyBoneNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimPoseNode.cs:479`
- 继承/泛型尾缀：`: AnimNodeBase`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 修改指定骨骼的变换。支持平移/旋转/缩放，可选择变换空间和混合模式。 / 相当于 UE5 的 Modify Bone 节点。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string BoneName` | 482 | summary>要修改的骨骼名称。</summary> |
| `Vector3 Translation` | 485 | summary>平移值。</summary> |
| `Quaternion Rotation` | 488 | summary>旋转值。</summary> |
| `Vector3 Scale` | 491 | summary>缩放值。</summary> |
| `AnimModifyBoneSpace TranslationSpace` | 494 | summary>变换空间。</summary> |
| `AnimModifyBoneSpace RotationSpace` | 495 |  |
| `AnimModifyBoneSpace ScaleSpace` | 496 |  |
| `AnimModifyBoneMode TranslationMode` | 499 | summary>平移模式。</summary> |
| `AnimModifyBoneMode RotationMode` | 500 |  |
| `AnimModifyBoneMode ScaleMode` | 501 |  |
| `AnimNodeBase? InputPose` | 504 | summary>输入姿势。</summary> |
| `AnimModifyBoneNode()` | 509 |  |
| `override void OnInitialize(Skeleton skeleton)` | 514 |  |
| `override void OnUpdate(float deltaTime)` | 521 |  |
| `override void OnEvaluate(AnimPoseOutput output)` | 526 |  |
| `override void OnReset()` | 574 |  |

#### `YamaEngine.Animation.AnimCopyBoneNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimPoseNode.cs:588`
- 继承/泛型尾缀：`: AnimNodeBase`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 将源骨骼的变换复制到目标骨骼。 / 相当于 UE5 的 Copy Bone 节点。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SourceBoneName` | 591 | summary>源骨骼名称。</summary> |
| `string TargetBoneName` | 594 | summary>目标骨骼名称。</summary> |
| `bool bCopyTranslation` | 597 | summary>是否复制平移。</summary> |
| `bool bCopyRotation` | 600 | summary>是否复制旋转。</summary> |
| `bool bCopyScale` | 603 | summary>是否复制缩放。</summary> |
| `AnimNodeBase? InputPose` | 606 | summary>输入姿势。</summary> |
| `AnimCopyBoneNode()` | 611 |  |
| `override void OnInitialize(Skeleton skeleton)` | 616 |  |
| `override void OnUpdate(float deltaTime)` | 623 |  |
| `override void OnEvaluate(AnimPoseOutput output)` | 628 |  |
| `override void OnReset()` | 642 |  |

#### `YamaEngine.Animation.AnimIKType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimPoseNode.cs:653`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>IK 求解器类型。</summary>

#### `YamaEngine.Animation.AnimIKNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimPoseNode.cs:663`
- 继承/泛型尾缀：`: AnimNodeBase`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / IK 动画节点。支持 TwoBoneIK 和 FABRIK 求解。 / 相当于 UE5 的 Two Bone IK / FABRIK 节点。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimIKType IKType` | 666 | summary>IK 求解器类型。</summary> |
| `string UpperBoneName` | 670 | summary>上臂骨骼名称。</summary> |
| `string LowerBoneName` | 673 | summary>前臂骨骼名称。</summary> |
| `string EffectorBoneName` | 676 | summary>手部/末端骨骼名称。</summary> |
| `Vector3 EffectorTargetPosition` | 679 | summary>目标位置（世界空间）。</summary> |
| `Quaternion EffectorTargetRotation` | 682 | summary>目标旋转。</summary> |
| `float Alpha` | 685 | summary>影响权重 [0, 1]。</summary> |
| `float AlphaChain` | 688 | summary>链式权重（影响子骨骼的程度）。</summary> |
| `Vector3 PoleVectorPosition` | 691 | summary>极向量位置（用于控制 TwoBoneIK 弯曲方向）。</summary> |
| `AnimNodeBase? InputPose` | 694 | summary>输入姿势。</summary> |
| `List<string> FabrikChainBones` | 698 | summary>FABRIK 链的骨骼名称列表。</summary> |
| `int FabrikMaxIterations` | 701 | summary>FABRIK 最大迭代次数。</summary> |
| `float FabrikTolerance` | 704 | summary>FABRIK 收敛容差。</summary> |
| `AnimIKNode()` | 710 |  |
| `override void OnInitialize(Skeleton skeleton)` | 715 |  |
| `override void OnUpdate(float deltaTime)` | 730 |  |
| `override void OnEvaluate(AnimPoseOutput output)` | 735 |  |
| `override void OnReset()` | 886 |  |

#### `YamaEngine.Animation.AnimRootMotionNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimPoseNode.cs:963`
- 继承/泛型尾缀：`: AnimNodeBase`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 根骨骼运动提取和使能节点。控制是否启用根运动， / 并将根运动增量输出以供移动组件使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool bEnableRootMotion` | 966 | summary>是否启用根运动提取。</summary> |
| `string RootBoneName` | 969 | summary>根骨骼名称。</summary> |
| `AnimNodeBase? InputPose` | 972 | summary>输入姿势。</summary> |
| `Vector3 DeltaTranslation` | 975 | summary>提取到的根运动平移增量（每帧）。</summary> |
| `Quaternion DeltaRotation` | 978 | summary>提取到的根运动旋转增量（每帧）。</summary> |
| `AnimRootMotionNode()` | 986 |  |
| `override void OnInitialize(Skeleton skeleton)` | 991 |  |
| `override void OnUpdate(float deltaTime)` | 999 |  |
| `override void OnEvaluate(AnimPoseOutput output)` | 1004 |  |
| `override void OnReset()` | 1041 |  |

### 源文件 `YamaEngine/Animation/AnimStateMachineNode.cs`

该文件 872 行；下列 7 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.AnimTransitionBlendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimStateMachineNode.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>状态转换的混合模式。</summary>

#### `YamaEngine.Animation.AnimState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimStateMachineNode.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 状态机中的单个状态。每个状态可持有对 AnimNodeBase 子图的引用， / 定义淡入/淡出时间、循环设置等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 52 | summary>状态名称。</summary> |
| `AnimNodeBase? Animation` | 55 | summary>状态内的动画子图（可以是序列播放器、混合空间等）。</summary> |
| `AnimationClipCore? Clip` | 61 | summary>关联的动画剪辑。</summary> |
| `float Speed = 1f` | 63 | summary>播放速率。</summary> |
| `bool Loop = true` | 65 | summary>是否循环播放。</summary> |
| `List<AnimTransition> Transitions = new List<AnimTransition>()` | 67 | summary>输出到其它状态的转换列表。</summary> |
| `List<AnimNotify> Notifies = new List<AnimNotify>()` | 69 | summary>本状态的动画通知列表。</summary> |
| `float BlendInTime` | 72 | summary>淡入时间（秒）。</summary> |
| `float BlendOutTime` | 75 | summary>淡出时间（秒）。</summary> |
| `bool bLoop` | 78 | summary>是否循环播放。</summary> |
| `bool bAutoplay` | 81 | summary>是否自动播放（状态激活时立即开始播放）。</summary> |
| `float PlayRate` | 84 | summary>动画播放速率。</summary> |
| `Func<AnimInstance, bool>? EntryRule` | 87 | summary>可选的状态入口规则（额外条件判断）。</summary> |
| `Func<AnimInstance, bool>? ExitRule` | 90 | summary>可选的状态退出规则。</summary> |
| `float NormalizedTime` | 98 | summary>标准化播放时间 [0, 1)。</summary> |
| `float CurrentTime` | 108 | summary>当前播放时间（秒）。</summary> |
| `bool IsPlaying` | 111 | summary>是否正在播放。</summary> |
| `AnimState()` | 114 | summary>构造函数。</summary> |
| `AnimState(string name, AnimNodeBase? animation = null)` | 116 |  |
| `float CalculateLength()` | 123 | summary>计算状态动画的总长度。</summary> |
| `void ResetPlayback()` | 132 | summary>重置播放状态。</summary> |

#### `YamaEngine.Animation.AnimTransition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimStateMachineNode.cs:148`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 定义从一个状态到另一个状态的转换。包含转换条件（C# 委托）、 / 淡入淡出时长和混合模式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FromState` | 151 | summary>源状态名称（为空表示 AnyState）。</summary> |
| `string ToState` | 154 | summary>目标状态名称。</summary> |
| `AnimTransitionRuleDelegate? TransitionRule` | 157 | summary>转换条件委托。返回 true 时触发转换。</summary> |
| `float CrossfadeDuration` | 160 | summary>交叉淡入淡出时长（秒）。</summary> |
| `AnimTransitionBlendMode BlendMode` | 163 | summary>混合模式。</summary> |
| `bool bInterruptionEnabled` | 166 | summary>是否可中断（允许其他转换打断此转换）。</summary> |
| `float DestinationOffset` | 169 | summary>目标状态的起始偏移（标准化时间 [0,1]）。</summary> |
| `Func<AnimStateMachine, bool>? Condition` | 175 | summary>转换触发条件。</summary> |
| `float Duration = 0.2f` | 177 | summary>转换时长（秒）。</summary> |
| `bool InverseCondition` | 179 | summary>是否反转条件（取反）。</summary> |
| `AnimTransition()` | 181 |  |
| `AnimTransition(string fromState, string toState, AnimTransitionRuleDelegate? rule = null)` | 183 |  |

#### `YamaEngine.Animation.AnimStateHistory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimStateMachineNode.cs:199`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 状态历史记录。保存之前访问的状态信息，支持跨淡入淡出的状态记忆。 / 可用于实现"返回到上一个状态"等逻辑。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string StateName` | 204 |  |
| `readonly float TimeSeconds` | 205 |  |
| `HistoryEntry(string name, float time)` | 207 |  |
| `int MaxEntries` | 218 | summary>最大历史记录数。</summary> |
| `int Count` | 225 | summary>当前历史条目数。</summary> |
| `void Record(string stateName, float timeSeconds)` | 228 | summary>记录一个状态访问。</summary> |
| `string? GetPreviousState(int offset = 1)` | 236 | summary>获取上一个状态名称。</summary> |
| `void Clear()` | 248 | summary>清除历史。</summary> |

#### `YamaEngine.Animation.InertialBlend`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimStateMachineNode.cs:260`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 惯性化过渡混合器。在状态转换时记录源姿态相对于目标姿态的偏移， / 然后用弹簧-阻尼模型将偏移指数衰减到零，产生平滑的惯性过渡效果。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Duration` | 268 | summary>过渡持续时间（秒）。</summary> |
| `float DampingRatio` | 271 | summary>阻尼比（1.0 = 临界阻尼）。</summary> |
| `bool IsActive` | 277 | summary>是否正在进行惯性化过渡。</summary> |
| `float Progress` | 280 | summary>当前进度 [0,1]。</summary> |
| `InertialBlend(int boneCount)` | 282 |  |
| `void CaptureTransition(Skeleton skeleton, AnimPoseOutput fromPose, AnimPoseOutput toPose)` | 295 | summary>在转换发生时调用，记录从源姿态到目标姿态的偏移。</summary> |
| `void Apply(Skeleton skeleton, AnimPoseOutput targetPose, float deltaTime)` | 315 | summary>每帧更新，将惯性化偏移应用到目标姿态。</summary> |
| `void Reset()` | 365 | summary>重置所有偏移。</summary> |

#### `YamaEngine.Animation.AnimStateMachineNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimStateMachineNode.cs:405`
- 继承/泛型尾缀：`: AnimNodeBase`
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 状态机动画节点。是 AnimNodeBase 的子类，可在动画图表中作为节点存在。 / 内部管理一组 AnimState 和 AnimTransition，运行独立的子状态机。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<AnimState> States` | 408 | summary>状态列表。</summary> |
| `List<AnimTransition> Transitions` | 411 | summary>状态间转换列表。</summary> |
| `List<AnimTransition> AnyStateTransitions` | 414 | summary>AnyState 转换（从任意状态出发，但不包含当前状态）。</summary> |
| `string DefaultState` | 417 | summary>默认状态名称（状态机激活时进入此状态）。</summary> |
| `AnimStateHistory History` | 420 | summary>状态历史记录。</summary> |
| `string CurrentStateName` | 435 | summary>当前状态名称。</summary> |
| `string PreviousStateName` | 438 | summary>上一状态名称。</summary> |
| `bool IsTransitioning` | 441 | summary>是否正在转换。</summary> |
| `float TransitionProgress` | 444 | summary>转换进度 [0, 1]。</summary> |
| `AnimTransition? ActiveTransition` | 449 | summary>活动转换。</summary> |
| `AnimState? CurrentState` | 452 | summary>当前状态对象。</summary> |
| `AnimState? PreviousState` | 455 | summary>上一状态对象。</summary> |
| `AnimStateMachineNode()` | 457 |  |
| `AnimState AddState(string name, AnimNodeBase? animation = null)` | 467 | summary>添加状态。</summary> |
| `AnimTransition AddTransition(string fromState, string toState, AnimTransitionRuleDelegate? rule = null, float crossfade = 0.25f)` | 479 | summary>添加状态转换。</summary> |
| `AnimTransition AddAnyStateTransition(string toState, AnimTransitionRuleDelegate? rule = null, float crossfade = 0.25f)` | 490 | summary>添加 AnyState 转换。</summary> |
| `int ResolveStateIndex(string name)` | 501 | summary>获取指定名称的状态索引。</summary> |
| `void Play(string stateName, float time = 0f)` | 509 | summary>跳转到指定状态。</summary> |
| `override void OnInitialize(Skeleton skeleton)` | 534 |  |
| `override void OnUpdate(float deltaTime)` | 560 |  |
| `override void OnEvaluate(AnimPoseOutput output)` | 599 |  |
| `override void OnReset()` | 686 |  |

#### `YamaEngine.Animation.AnimPoseOutputExtensions`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Animation/AnimStateMachineNode.cs:855`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void CopyFrom(this AnimPoseOutput target, AnimPoseOutput source)` | 857 |  |

### 源文件 `YamaEngine/Animation/AnimStateMachineReal.cs`

该文件 1096 行；下列 11 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Animation.AnimParameterType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimStateMachineReal.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Type of animation parameter.</summary>

#### `YamaEngine.Animation.AnimParameter`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimStateMachineReal.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / An animation parameter: Bool, Float, Int, or Trigger. / Trigger parameters auto-reset to false after being consumed by a transition.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 31 |  |
| `AnimParameterType Type` | 32 |  |
| `bool BoolValue` | 34 |  |
| `float FloatValue` | 35 |  |
| `int IntValue` | 36 |  |
| `bool TriggerConsumed` | 39 | summary>Whether this trigger has been consumed (auto-resets).</summary> |
| `AnimParameter()` | 41 |  |
| `AnimParameter(string name, AnimParameterType type)` | 43 |  |
| `static AnimParameter Bool(string name, bool value = false)` | 49 |  |
| `static AnimParameter Float(string name, float value = 0f)` | 52 |  |
| `static AnimParameter Int(string name, int value = 0)` | 55 |  |
| `static AnimParameter Trigger(string name)` | 58 |  |
| `void SetTrigger()` | 62 | summary>Set a trigger parameter (fires it; will be consumed by next transition).</summary> |
| `void ConsumeTrigger()` | 72 | summary>Consume a trigger (called by the state machine after a transition fires).</summary> |
| `bool IsTriggerActive` | 82 | summary>Check if a trigger is currently active (set but not consumed).</summary> |
| `AnimParameter Clone()` | 84 |  |

#### `YamaEngine.Animation.ConditionOperator`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimStateMachineReal.cs:103`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Comparison operator for transition conditions.</summary>

#### `YamaEngine.Animation.TransitionCondition`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimStateMachineReal.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A single condition on a parameter. Compares the parameter's value / against a threshold using the specified operator.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ParameterName` | 121 |  |
| `ConditionOperator Operator` | 122 |  |
| `float ThresholdFloat` | 123 |  |
| `int ThresholdInt` | 124 |  |
| `bool ThresholdBool` | 125 |  |
| `TransitionCondition()` | 127 |  |
| `TransitionCondition(string paramName, ConditionOperator op, float threshold)` | 129 |  |
| `TransitionCondition(string paramName, ConditionOperator op, int threshold)` | 136 |  |
| `TransitionCondition(string paramName, ConditionOperator op, bool threshold)` | 143 |  |
| `bool Evaluate(AnimParameter parameter)` | 154 | summary> |

#### `YamaEngine.Animation.TransitionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimStateMachineReal.cs:220`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Type of state transition.</summary>

#### `YamaEngine.Animation.BlendCurveType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimStateMachineReal.cs:231`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Blend curve shape for transitions.</summary>

#### `YamaEngine.Animation.AnimTransitionReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimStateMachineReal.cs:249`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A transition from one animation state to another. Has a duration, / transition type, blend curve, and a list of conditions that must all

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 251 |  |
| `int SourceStateIndex` | 252 |  |
| `int TargetStateIndex` | 253 |  |
| `float Duration` | 254 |  |
| `TransitionType Type` | 255 |  |
| `BlendCurveType BlendCurve` | 256 |  |
| `List<TransitionCondition> Conditions` | 257 |  |
| `bool CanInterrupt` | 260 | summary>Whether this transition can be interrupted by other transitions.</summary> |
| `bool SourceKeepsAdvancing` | 263 | summary>If true, the source state keeps advancing during the transition.</summary> |
| `bool TargetStartsFromZero` | 266 | summary>If true, the target state starts from time 0 when the transition begins.</summary> |
| `List<FloatKeyframe>? CustomCurve` | 269 | summary>Custom keyframe curve for Curve transition type (time 0..1 → alpha 0..1).</summary> |
| `float ExitTime` | 272 | summary>Exit time condition: transition fires when source state reaches this normalized time (0..1). -1 = no exit time.</summary> |
| `float ElapsedTime` | 275 |  |
| `bool IsActive` | 276 |  |
| `AnimTransitionReal()` | 278 |  |
| `AnimTransitionReal(int source, int target, float duration = 0.2f)` | 280 |  |
| `bool CheckConditions(Dictionary<string, AnimParameter> parameters)` | 288 | summary>Check if all conditions are satisfied for this transition.</summary> |
| `float EvaluateBlendCurve(float t)` | 318 | summary>Evaluate the blend curve at normalized time t (0..1).</summary> |
| `void ConsumeTriggers(Dictionary<string, AnimParameter> parameters)` | 351 | summary>Consume trigger parameters used by this transition's conditions.</summary> |
| `void Reset()` | 365 |  |

#### `YamaEngine.Animation.AnimConduit`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimStateMachineReal.cs:382`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A conduit is a guard condition placed between states. It filters which / transitions are allowed to fire. A conduit returns true to allow the

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 384 |  |
| `List<TransitionCondition> Conditions` | 385 |  |
| `bool Evaluate(Dictionary<string, AnimParameter> parameters)` | 391 | summary> |

#### `YamaEngine.Animation.AnimStateReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimStateMachineReal.cs:416`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / An animation state. Contains a blend node (which produces the pose), / a list of outgoing transitions, and enter/exit/update event callbacks.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 418 |  |
| `BlendNode? Node` | 419 |  |
| `List<AnimTransitionReal> Transitions` | 420 |  |
| `List<AnimConduit> Conduits` | 421 |  |
| `AnimStateMachineReal? NestedStateMachine` | 424 | summary>If set, this state is a nested state machine (for hierarchical FSMs).</summary> |
| `bool IsNestedStateMachine` | 427 | summary>Whether this state is a nested state machine.</summary> |
| `Action? OnEnter` | 430 |  |
| `Action? OnExit` | 431 |  |
| `Action<float>? OnUpdate` | 432 |  |
| `float CurrentTime` | 435 | summary>Playback time within this state.</summary> |
| `float PlaybackSpeed` | 436 |  |
| `bool HasEntered` | 439 | summary>Whether this state has been entered (for one-shot enter events).</summary> |
| `AnimStateReal()` | 441 |  |
| `AnimStateReal(string name, BlendNode node)` | 443 |  |
| `float GetDuration()` | 450 | summary>Get the duration of this state's blend node.</summary> |
| `float GetNormalizedTime()` | 458 | summary>Get the normalized playback time (0..1).</summary> |
| `SkeletonPose? Evaluate(BlendContext context)` | 466 | summary>Evaluate the pose for this state.</summary> |
| `void Advance(float deltaTime)` | 483 | summary>Advance the state's playback time.</summary> |
| `void Reset()` | 496 | summary>重置状态播放状态。</summary> |
| `void Enter()` | 502 |  |
| `void Exit()` | 509 |  |
| `void AddTransition(AnimTransitionReal transition)` | 516 | summary>Add a transition to another state.</summary> |
| `AnimTransitionReal AddTransition(int targetIndex, float duration = 0.2f)` | 523 | summary>Convenience: add a transition by target index and duration.</summary> |

#### `YamaEngine.Animation.ParallelStateEntry`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimStateMachineReal.cs:539`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A parallel state entry: a state with a weight. Multiple parallel states / are active simultaneously, and their results are blended by weight.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimStateReal? State` | 541 |  |
| `float Weight` | 542 |  |
| `BoneMask? Mask` | 543 |  |

#### `YamaEngine.Animation.AnimStateMachineReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimStateMachineReal.cs:556`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：35
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Real animation state machine. Manages a collection of states, transitions / between them based on parameter conditions, and produces a blended pose

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<AnimStateReal> States` | 558 |  |
| `Dictionary<string, AnimParameter> Parameters` | 559 |  |
| `int InitialStateIndex` | 561 |  |
| `int CurrentStateIndex` | 562 |  |
| `int PreviousStateIndex` | 563 |  |
| `AnimTransitionReal? CurrentTransition` | 566 | summary>The currently active transition (null if none).</summary> |
| `List<ParallelStateEntry> ParallelStates` | 569 | summary>Parallel states that run concurrently with the main state.</summary> |
| `bool UseParallelStates` | 572 | summary>Whether to use parallel state blending.</summary> |
| `List<AnimConduit> GlobalConduits` | 575 | summary>Conduits that apply globally to all transitions.</summary> |
| `AnimStateMachineReal()` | 584 |  |
| `int AddState(AnimStateReal state)` | 591 | summary>Add a state to the state machine.</summary> |
| `int AddState(string name, BlendNode node)` | 599 | summary>Convenience: add a state with a name and blend node.</summary> |
| `AnimStateReal? GetCurrentState()` | 605 | summary>Get the current state, or null if not initialized.</summary> |
| `AnimStateReal? GetPreviousState()` | 613 | summary>Get the previous state, or null.</summary> |
| `float GetCurrentStateDuration()` | 621 | summary>Get the current state's duration.</summary> |
| `float GetTotalDuration()` | 627 | summary>Get the total duration of the state machine (max of all states).</summary> |
| `void AddParameter(AnimParameter param)` | 639 |  |
| `void AddBoolParameter(string name, bool value = false)` | 645 |  |
| `void AddFloatParameter(string name, float value = 0f)` | 648 |  |
| `void AddIntParameter(string name, int value = 0)` | 651 |  |
| `void AddTriggerParameter(string name)` | 654 |  |
| `void SetTrigger(string name)` | 658 | summary>Set a trigger parameter (fires it).</summary> |
| `void SetFloat(string name, float value)` | 665 | summary>Set a float parameter value.</summary> |
| `void SetBool(string name, bool value)` | 672 | summary>Set a bool parameter value.</summary> |
| `void SetInt(string name, int value)` | 679 | summary>Set an int parameter value.</summary> |
| `AnimParameter? GetParameter(string name)` | 686 | summary>Get a parameter by name. Returns null if not found.</summary> |
| `void Initialize()` | 696 | summary>Initialize the state machine: enter the initial state.</summary> |
| `void Reset()` | 708 | summary>Reset the state machine to its initial state.</summary> |
| `void Tick(float deltaTime)` | 735 | summary> |
| `SkeletonPose? GetCurrentPose(Skeleton skeleton)` | 954 | summary> |
| `void ForceTransition(int targetStateIndex, float duration = 0.2f)` | 1047 | summary>Force a transition to the specified state index, ignoring conditions.</summary> |
| `void ForceTransition(string stateName, float duration = 0.2f)` | 1062 | summary>Force a transition to the state with the given name.</summary> |
| `bool IsTransitioning` | 1079 | summary>Is the state machine currently transitioning between states?</summary> |
| `float GetTransitionProgress()` | 1082 | summary>Get the current transition progress (0..1), or 0 if not transitioning.</summary> |
| `float GetTransitionAlpha()` | 1090 | summary>Get the current transition alpha (after blend curve evaluation).</summary> |

### 源文件 `YamaEngine/Animation/AnimationBlueprintAsset.cs`

该文件 438 行；下列 10 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Animation.AnimBlueprintParameterData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationBlueprintAsset.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>蓝图参数数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 30 |  |
| `AnimatorParameterType Type` | 31 |  |
| `float DefaultFloat` | 32 |  |
| `bool DefaultBool` | 33 |  |
| `int DefaultInt` | 34 |  |
| `AnimBlueprintParameterData()` | 36 |  |
| `AnimBlueprintParameterData(string name, AnimatorParameterType type)` | 37 |  |

#### `YamaEngine.Animation.AnimBlueprintBlendChildData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationBlueprintAsset.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>混合树子项数据 (引用一个剪辑 + 轴位置)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ClipPath` | 47 |  |
| `Guid ClipId` | 48 |  |
| `float Threshold` | 50 | summary>1D 混合轴位置。</summary> |
| `float X` | 52 | summary>2D 混合位置。</summary> |
| `float Y` | 53 |  |
| `AnimBlueprintBlendChildData()` | 55 |  |
| `AnimBlueprintBlendChildData(string clipPath, float threshold)` | 56 |  |

#### `YamaEngine.Animation.AnimBlueprintBlendTreeData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationBlueprintAsset.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>混合树数据 (1D / 2D)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Is2D` | 66 |  |
| `string ParameterX` | 67 |  |
| `string ParameterY` | 68 |  |
| `List<AnimBlueprintBlendChildData> Children` | 69 |  |
| `AnimBlueprintBlendChildData AddChild(string clipPath, float threshold)` | 71 |  |
| `AnimBlueprintBlendChildData AddChild(string clipPath, float x, float y)` | 78 |  |

#### `YamaEngine.Animation.AnimBlueprintStateData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationBlueprintAsset.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>状态数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 89 |  |
| `string ClipPath` | 91 | summary>剪辑资产路径 (优先 ClipId 解析)。</summary> |
| `Guid ClipId` | 92 |  |
| `bool UseBlendTree` | 94 | summary>该状态使用混合树 Motion。</summary> |
| `AnimBlueprintBlendTreeData BlendTree` | 95 |  |
| `float Speed` | 96 |  |
| `bool Loop` | 97 |  |
| `AnimBlueprintStateData()` | 99 |  |
| `AnimBlueprintStateData(string name)` | 100 |  |

#### `YamaEngine.Animation.AnimBlueprintConditionData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationBlueprintAsset.cs:107`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>转移条件数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Parameter` | 109 |  |
| `AnimatorConditionMode Mode` | 110 |  |
| `float Threshold` | 111 |  |
| `AnimBlueprintConditionData()` | 113 |  |
| `AnimBlueprintConditionData(string parameter, AnimatorConditionMode mode, float threshold = 0f)` | 114 |  |

#### `YamaEngine.Animation.AnimBlueprintTransitionData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationBlueprintAsset.cs:123`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>状态转移数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string From` | 125 |  |
| `string To` | 126 |  |
| `bool HasExitTime` | 127 |  |
| `float ExitTime` | 128 |  |
| `float Duration` | 129 |  |
| `List<AnimBlueprintConditionData> Conditions` | 130 |  |
| `AnimBlueprintTransitionData()` | 132 |  |
| `AnimBlueprintTransitionData(string from, string to)` | 133 |  |

#### `YamaEngine.Animation.AnimationBlueprintAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationBlueprintAsset.cs:145`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 动画蓝图资产。描述一个多状态动画控制器图: 参数/状态(剪辑或混合树)/转移(条件)。 / 作为资产可序列化 (由编辑器/资源管线写入), 运行时经

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 147 |  |
| `string Name` | 148 |  |
| `string DefaultState` | 149 |  |
| `List<AnimBlueprintParameterData> Parameters` | 150 |  |
| `List<AnimBlueprintStateData> States` | 151 |  |
| `List<AnimBlueprintTransitionData> Transitions` | 152 |  |
| `AnimBlueprintParameterData AddFloat(string name, float defaultValue = 0f)` | 156 |  |
| `AnimBlueprintParameterData AddBool(string name, bool defaultValue = false)` | 163 |  |
| `AnimBlueprintParameterData AddTrigger(string name)` | 170 |  |
| `AnimBlueprintStateData AddClipState(string name, string clipPath, float speed = 1f, bool loop = true)` | 177 |  |
| `AnimBlueprintStateData AddClipState(string name, Guid clipId, float speed = 1f, bool loop = true)` | 184 |  |
| `AnimBlueprintStateData AddBlendTreeState1D(string name, string parameterX)` | 191 |  |
| `AnimBlueprintTransitionData AddTransition(string from, string to,` | 202 |  |

#### `YamaEngine.Animation.AnimationBlueprintRuntime`

- 类别：`public static class`
- 声明位置：`YamaEngine/Animation/AnimationBlueprintAsset.cs:221`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 动画蓝图运行时工厂。把 <see cref="AnimationBlueprintAsset"/> 数据转换为一个 / 活的 <see cref="AnimatorController"/> (含状态机/混合树/参数/转移), 并可挂到

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static AnimatorController Build(AnimationBlueprintAsset asset, Skeleton skeleton,` | 230 | summary> |
| `static void ApplyTo(Animator animator, AnimatorController controller)` | 293 | summary>把已构建的控制器挂到 Animator.Controller (填充委托钩子)。</summary> |
| `static AnimatorController BuildAndApply(AnimationBlueprintAsset asset, Animator animator,` | 300 | summary>构建并挂载, 一步完成。返回控制器。</summary> |

#### `YamaEngine.Animation.BlendTreeRealMotion`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationBlueprintAsset.cs:353`
- 继承/泛型尾缀：`: IMotion`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 把 <see cref="BlendTreeReal"/> 的 <see cref="BlendNode"/> 图桥接为 / see cref="IMotion"/>, 使真实混合节点图可作为状态机 Motion 参与

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 359 |  |
| `float Length` | 360 |  |
| `bool IsLooping` | 361 |  |
| `BlendContext Context` | 364 | summary>底层真实混合上下文 (可设置 DeltaTime/参数)。</summary> |
| `BlendNode Root` | 367 | summary>被桥接的根节点。</summary> |
| `BlendTreeRealMotion(BlendNode root, float length = 1f)` | 369 |  |
| `void SetParameter(string name, float value)` | 377 | summary>设置混合参数 (如 Speed)。</summary> |
| `SkeletonPose Sample(Skeleton skeleton, float timeSeconds)` | 379 |  |
| `void Reset()` | 391 |  |

#### `YamaEngine.Animation.AnimationClipRealConverter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Animation/AnimationBlueprintAsset.cs:403`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 把活 <see cref="AnimationClip"/> (动画运行时剪辑) 转换为 / see cref="AnimationClipReal"/> (BlendTreeReal 图使用的剪辑)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static AnimationClipReal Convert(AnimationClip clip, Skeleton skeleton)` | 405 |  |

### 源文件 `YamaEngine/Animation/AnimationClip.cs`

该文件 452 行；下列 9 个类型声明。
文件级 using（4）：`System.Numerics`, `System.Text.Json`, `YamaEngine.Assets`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.WrapMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimationClip.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Determines how an <see cref="AnimationClip"/> handles time that falls outside / of the [0, LengthSeconds] range while sampling.

#### `YamaEngine.Animation.VectorKeyframe`

- 类别：`public sealed record`
- 声明位置：`YamaEngine/Animation/AnimationClip.cs:25`
- 继承/泛型尾缀：`(float TimeSeconds, Vector3 Value) : IVectorKey`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>A keyframe holding a vector value (used for translation and scale tracks).</summary>

#### `YamaEngine.Animation.RotationKeyframe`

- 类别：`public sealed record`
- 声明位置：`YamaEngine/Animation/AnimationClip.cs:32`
- 继承/泛型尾缀：`(float TimeSeconds, Quaternion Value)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>A keyframe holding a quaternion rotation.</summary>

#### `YamaEngine.Animation.ScaleKeyframe`

- 类别：`public sealed record`
- 声明位置：`YamaEngine/Animation/AnimationClip.cs:35`
- 继承/泛型尾缀：`(float TimeSeconds, Vector3 Value) : IVectorKey`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>A keyframe holding a per-axis scale value.</summary>

#### `YamaEngine.Animation.IVectorKey`

- 类别：`internal interface`
- 声明位置：`YamaEngine/Animation/AnimationClip.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Allows translation/scale keyframe lists to share a single vector sampler.</summary>

#### `YamaEngine.Animation.AnimationEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationClip.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / An event fired by an <see cref="AnimationClip"/> when playback crosses a specific / time. Events carry an optional typed payload and are surfaced through the

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 55 |  |
| `float TimeSeconds` | 56 |  |
| `float FloatParameter` | 57 |  |
| `int IntParameter` | 58 |  |
| `string StringParameter` | 59 |  |
| `object? ObjectParameter` | 60 |  |
| `AnimationEvent()` | 64 |  |
| `AnimationEvent(string name, float timeSeconds)` | 66 |  |
| `AnimationEvent(string name, float timeSeconds, float floatParameter)` | 72 |  |
| `AnimationEvent(string name, float timeSeconds, int intParameter)` | 78 |  |
| `AnimationEvent Clone()` | 84 |  |

#### `YamaEngine.Animation.BoneAnimationTrack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationClip.cs:100`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A per-bone animation track containing optional translation, rotation and scale / keyframe curves. Keyframes are kept sorted ascending by time.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string BoneName` | 102 |  |
| `List<VectorKeyframe> TranslationKeys` | 103 |  |
| `List<RotationKeyframe> RotationKeys` | 104 |  |
| `List<ScaleKeyframe> ScaleKeys` | 105 |  |
| `bool HasData` | 107 |  |
| `float LastKeyTime` | 110 |  |

#### `YamaEngine.Animation.IMotion`

- 类别：`public interface`
- 声明位置：`YamaEngine/Animation/AnimationClip.cs:128`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A playable motion. Concrete implementations are <see cref="AnimationClip"/> and / see cref="BlendTree"/>. The interface allows the state machine to treat both

#### `YamaEngine.Animation.AnimationClip`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationClip.cs:146`
- 继承/泛型尾缀：`: IMotion`
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A complete animation clip: a collection of per-bone keyframe tracks plus metadata / and events. Clips can be sampled at arbitrary times and support looping, ping-pong

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Version` | 148 |  |
| `string Guid` | 149 |  |
| `string Name` | 150 |  |
| `float LengthSeconds` | 151 |  |
| `float Duration` | 153 | summary>动画时长（秒），等价于 LengthSeconds。</summary> |
| `bool Looping` | 160 | summary> |
| `WrapMode WrapMode` | 166 |  |
| `List<BoneAnimationTrack> Tracks` | 167 |  |
| `List<AnimationEvent> Events` | 168 |  |
| `float Speed` | 169 |  |
| `AnimationClip()` | 182 |  |
| `AnimationClip(string name, float lengthSeconds, bool looping = false)` | 185 | summary>Create a clip wrapping a single bone track for convenience.</summary> |
| `void AddTranslationKey(string boneName, float timeSeconds, Vector3 value)` | 196 |  |
| `void AddRotationKey(string boneName, float timeSeconds, Quaternion value)` | 204 |  |
| `void AddScaleKey(string boneName, float timeSeconds, Vector3 value)` | 212 |  |
| `void RecalculateLength()` | 221 | summary>Recompute <see cref="LengthSeconds"/> from the latest keyframe across all tracks.</summary> |
| `BoneAnimationTrack? FindTrack(string boneName)` | 229 |  |
| `SkeletonPose Sample(Skeleton skeleton, float timeSeconds)` | 244 | summary> |
| `void SampleTrack(Skeleton skeleton, SkeletonPose pose, BoneAnimationTrack track, float timeSeconds)` | 269 | summary> |
| `void AddEvent(AnimationEvent evt)` | 289 |  |
| `void AddEvent(string name, float timeSeconds)` | 295 |  |
| `void ResetEvents()` | 298 | summary>Clear the fired flag on all events so they can fire again on the next pass.</summary> |
| `List<AnimationEvent> PollEvents(float previousTime, float currentTime)` | 310 | summary> |
| `void Write(string path)` | 342 |  |
| `static AnimationClip Read(string path)` | 360 |  |

### 源文件 `YamaEngine/Animation/AnimationCore.cs`

该文件 227 行；下列 9 个类型声明。

#### `YamaEngine.Animation.IKMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimationCore.cs:3`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`

#### `YamaEngine.Animation.AnimationBlendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimationCore.cs:4`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`

#### `YamaEngine.Animation.RootMotionMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimationCore.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`

#### `YamaEngine.Animation.BoneWeight`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/AnimationCore.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Index0, Index1, Index2, Index3` | 9 |  |
| `float Weight0, Weight1, Weight2, Weight3` | 10 |  |
| `void Normalize()` | 11 |  |

#### `YamaEngine.Animation.RigPose`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationCore.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3[] Positions; public Quaternion[] Rotations; public Vector3[] Scales` | 16 |  |
| `float[] BoneLengths; public int[] ParentIndices` | 17 |  |
| `int BoneCount` | 18 |  |
| `void SetToBindPose(Vector3[] bindPosePos, Quaternion[] bindPoseRot)` | 20 |  |
| `void BlendTo(RigPose target, float alpha)` | 25 |  |
| `void ApplyAdditive(RigPose additive)` | 36 |  |
| `Matrix4x4[] BuildSkinMatrices(Matrix4x4[] bindTransformInv)` | 46 |  |
| `Matrix4x4[] ComputeWorldMatrices()` | 55 |  |

#### `YamaEngine.Animation.AnimationClipCore`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationCore.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name; public float Duration; public float FrameRate = 30` | 69 |  |
| `bool Loop; public float Speed = 1f` | 70 |  |
| `Dictionary<int, Vector3[]> PositionKeys = new()` | 71 |  |
| `Dictionary<int, Quaternion[]> RotationKeys = new()` | 72 |  |
| `Dictionary<int, Vector3[]> ScaleKeys = new()` | 73 |  |
| `bool HasEvents; public List<AnimEvent> Events = new()` | 74 |  |
| `(Vector3 pos, Quaternion rot, Vector3 scale) Sample(int boneIndex, float time, bool loop = true)` | 76 |  |
| `AnimEvent[] GetEventsAtTime(float time, float prevTime)` | 98 |  |
| `void SamplePose(RigPose pose, float time, bool loop = true)` | 109 |  |
| `static AnimationClipCore CreateFromDiff(AnimationClipCore a, AnimationClipCore b, float blendWeight)` | 120 |  |

#### `YamaEngine.Animation.AnimEvent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/AnimationCore.cs:136`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name, Parameter; public float Time` | 138 |  |
| `object? Data` | 139 |  |

#### `YamaEngine.Animation.AnimNotify`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/AnimationCore.cs:144`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name; public float Time` | 146 |  |
| `Action<object>? Callback` | 147 |  |

#### `YamaEngine.Animation.AnimStateMachine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationCore.cs:150`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Default"` | 152 |  |
| `AnimState? Current` | 156 |  |
| `float CurrentTime` | 157 |  |
| `event Action<string, string>? OnStateEnter, OnStateExit` | 159 |  |
| `AnimState AddState(string name, AnimationClipCore? clip = null)` | 161 |  |
| `void AddTransition(string from, string to, Func<AnimStateMachine, bool> condition, float duration = 0.2f)` | 167 |  |
| `void SetState(string name, bool force = false)` | 173 |  |
| `void Tick(float dt)` | 185 |  |
| `void SamplePose(RigPose pose, float deltaTime)` | 205 |  |
| `bool IsInState(string name)` | 222 |  |
| `bool WasInState(string name)` | 223 |  |
| `float GetNormalizedTime()` | 224 |  |
| `bool HasFinished()` | 225 |  |

### 源文件 `YamaEngine/Animation/AnimationNodeScript.cs`

该文件 190 行；下列 8 个类型声明。

#### `YamaEngine.Animation.AnimationNodeScript`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationNodeScript.cs:3`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`

#### `YamaEngine.Animation.AnimNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimationNodeScript.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "", Type = ""` | 7 |  |
| `List<AnimNode> Inputs = new()` | 8 |  |
| `List<(float pos, string name)> BlendPositions = new()` | 9 |  |
| `float Weight = 1f, Speed = 1f` | 10 |  |
| `bool Loop = true, Mirror` | 11 |  |
| `AnimationClipCore? Clip` | 12 |  |
| `Func<AnimNode, float, RigPose, RigPose>? Evaluate` | 13 |  |
| `AnimNode? OutputNode` | 17 |  |
| `AnimNode AddNode(string name, string type)` | 19 |  |
| `void Connect(string from, string to)` | 24 |  |
| `void Evaluate(float time, RigPose pose)` | 26 |  |

#### `YamaEngine.Animation.AnimationInstancing`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationNodeScript.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`

#### `YamaEngine.Animation.InstanceData`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimationNodeScript.cs:75`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4[] BoneMatrices = Array.Empty<Matrix4x4>()` | 77 |  |
| `float Time` | 78 |  |
| `bool Active = true` | 79 |  |
| `Vector3 Position, Scale = Vector3.One` | 80 |  |
| `Quaternion Rotation = Quaternion.Identity` | 81 |  |
| `AnimationInstancing(AnimationClipCore? clip)` | 87 |  |
| `InstanceData AddInstance(Vector3 position, Quaternion rotation, Vector3 scale)` | 89 |  |
| `void RemoveInstance(InstanceData inst)` | 95 |  |
| `int InstanceCount` | 96 |  |
| `IReadOnlyList<InstanceData> Instances` | 97 |  |
| `void Update(float dt, RigPose bindPose, Matrix4x4[] bindInv)` | 99 |  |

#### `YamaEngine.Animation.AnimationLODSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationNodeScript.cs:114`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`

#### `YamaEngine.Animation.LODLevel`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/AnimationNodeScript.cs:116`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Distance; public float SampleRate; public float BoneWeight` | 118 |  |
| `bool DisableIK, DisablePhysics, DisableBlendShapes` | 119 |  |
| `int MaxBones` | 120 |  |
| `AnimationLODSystem()` | 126 |  |
| `void AddLevel(LODLevel l)` | 134 |  |
| `void Clear()` | 135 |  |
| `LODLevel GetLevel(int i)` | 136 |  |
| `int CurrentLOD` | 137 |  |
| `int LevelCount` | 138 |  |
| `int SelectLOD(Vector3 cameraPos, Vector3 objectPos)` | 140 |  |
| `LODLevel GetCurrentLOD()` | 150 |  |
| `void ApplyLOD(AnimationClipCore clip, int lod)` | 152 |  |

#### `YamaEngine.Animation.RetargetingSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationNodeScript.cs:164`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`

#### `YamaEngine.Animation.BoneMapping`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/AnimationNodeScript.cs:166`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SourceBone, TargetBone` | 168 |  |
| `float RotationAdjust, PositionAdjust` | 169 |  |
| `bool Mirror` | 170 |  |
| `void AddMapping(string src, string tgt, bool mirror = false, float rotAdjust = 0)` | 175 |  |
| `RigPose Retarget(RigPose sourcePose, RigPose targetPose, Vector3 sourceVel, Vector3 targetVel)` | 178 |  |

### 源文件 `YamaEngine/Animation/AnimationRenderBridge.cs`

该文件 58 行；下列 1 个类型声明。
文件级 using（2）：`System.Numerics`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.AnimationRenderBridge`

- 类别：`public static class`
- 声明位置：`YamaEngine/Animation/AnimationRenderBridge.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 动画→渲染桥接器。将 SkeletonPose / AnimationClip 转换为骨骼矩阵数组，供 GPU 蒙皮使用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Matrix4x4[] ComputeBoneWorldMatrices(SkeletonPose pose, Skeleton skeleton)` | 14 | summary> |
| `static Matrix4x4[] ComputeSkinningMatrices(Matrix4x4[] boneWorldMatrices, SkinBinding skinBinding)` | 23 | summary> |
| `static Matrix4x4[] SampleAndComputeWorldMatrices(AnimationClip clip, Skeleton skeleton, float time)` | 40 | summary> |
| `static Matrix4x4[] SampleAndComputeSkinningMatrices(AnimationClip clip, Skeleton skeleton, SkinBinding skinBinding, float time)` | 52 | summary> |

### 源文件 `YamaEngine/Animation/AnimationRetargeting.cs`

该文件 355 行；下列 4 个类型声明。
文件级 using（2）：`System.Numerics`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.BoneMapping`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationRetargeting.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>An explicit mapping between a single source bone and a single target bone.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SourceBone` | 9 |  |
| `string TargetBone` | 10 |  |
| `BoneMapping()` | 12 |  |
| `BoneMapping(string sourceBone, string targetBone)` | 14 |  |

#### `YamaEngine.Animation.SkeletonMapping`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationRetargeting.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Describes how bones in one skeleton correspond to bones in another. Built either / automatically (by matching bone names) or from an explicit list of

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Skeleton Source` | 30 | summary>The skeleton the source animation was authored for.</summary> |
| `Skeleton Target` | 32 | summary>The skeleton the animation is being retargeted onto.</summary> |
| `int[] SourceToTarget` | 35 | summary>Indexed by source bone: gives the matching target bone index, or -1.</summary> |
| `int[] TargetToSource` | 37 | summary>Indexed by target bone: gives the matching source bone index, or -1.</summary> |
| `float[] LengthRatios` | 39 | summary>Indexed by target bone: target offset length / source offset length.</summary> |
| `static SkeletonMapping Build(Skeleton source, Skeleton target)` | 54 | summary>Build a mapping by matching bone names between the two skeletons.</summary> |
| `static SkeletonMapping Build(Skeleton source, Skeleton target, IEnumerable<BoneMapping> explicitMappings)` | 74 | summary>Build a mapping from an explicit list, falling back to name matching for the rest.</summary> |
| `bool HasMapping(int sourceBoneIndex)` | 100 |  |
| `int MapToTarget(int sourceBoneIndex)` | 103 |  |
| `int MapToSource(int targetBoneIndex)` | 106 |  |
| `float RootScaleRatio` | 133 | summary>Overall height ratio (target root height / source root height) for root motion scaling.</summary> |

#### `YamaEngine.Animation.RootMotionData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/AnimationRetargeting.cs:150`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A frame-to-frame delta of the root bone's transform, used to drive character / movement (root motion) independently of the retargeted pose.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 PositionDelta` | 152 |  |
| `Quaternion RotationDelta` | 153 |  |
| `static RootMotionData Identity` | 155 |  |

#### `YamaEngine.Animation.Retargeter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationRetargeting.cs:168`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Retargets animation from a source skeleton onto a target skeleton. The core idea is / to treat each bone's rotation as a delta relative to its bind pose and apply that

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SkeletonMapping Mapping` | 170 |  |
| `bool TransferRootMotion` | 172 | summary>When true, root translation deltas are extracted and scaled for the target.</summary> |
| `string? RootBoneName` | 174 | summary>Name of the root bone (defaults to each skeleton's first bone).</summary> |
| `Retargeter(SkeletonMapping mapping)` | 182 |  |
| `SkeletonPose RetargetPose(SkeletonPose sourcePose)` | 204 | summary> |
| `RootMotionData ExtractRootMotion(SkeletonPose sourcePose)` | 246 | summary> |
| `void ResetRootMotion()` | 278 | summary>Reset the root motion tracker (e.g. when switching animations).</summary> |
| `SkeletonPose NormalizeToTPose()` | 290 | summary> |
| `AnimationClip RetargetClip(AnimationClip sourceClip, int samplesPerSecond = 30)` | 301 | summary> |

### 源文件 `YamaEngine/Animation/AnimationRetargetingReal.cs`

该文件 755 行；下列 3 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Animation.BoneMappingReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimationRetargetingReal.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Bone mapping between a source and target skeleton. Maps by bone name, / storing the source bone index, target bone index, and the bone-length

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SourceBoneIndex` | 40 | summary>Source bone index in the source skeleton.</summary> |
| `int TargetBoneIndex` | 43 | summary>Target bone index in the target skeleton.</summary> |
| `string BoneName` | 46 | summary>Bone name (same in both skeletons).</summary> |
| `float LengthRatio` | 52 | summary> |
| `float SourceLength` | 58 | summary> |
| `float TargetLength` | 61 | summary>The bone length in the target skeleton.</summary> |

#### `YamaEngine.Animation.RetargetingSettings`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimationRetargetingReal.cs:71`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Settings that control the retargeting behavior. / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool ScaleRootMotion` | 74 | summary>If true, scale root motion by the overall skeleton height ratio.</summary> |
| `bool PreserveFootContact` | 77 | summary>If true, preserve foot contact by clamping foot Y to 0.</summary> |
| `bool ScaleIKTargets` | 80 | summary>If true, scale IK target positions by the target skeleton ratio.</summary> |
| `bool PreserveRotations` | 83 | summary>If true, preserve local rotations (recommended).</summary> |
| `bool ScaleTranslations` | 86 | summary>If true, scale local translations by bone-length ratios.</summary> |
| `bool PreserveScale` | 89 | summary>If true, preserve scale values.</summary> |
| `List<string> FootBoneNames` | 92 | summary>Names of foot bones (for ground contact preservation).</summary> |
| `List<string> IKTargetBoneNames` | 98 | summary>Names of IK target bones (for IK target scaling).</summary> |
| `float GroundHeight` | 101 | summary>Ground plane height (Y coordinate for foot contact).</summary> |

#### `YamaEngine.Animation.AnimationRetargeter`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/AnimationRetargetingReal.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Animation retargeter. Transfers animation data from a source skeleton / to a target skeleton by matching bone names and adjusting translations

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Skeleton SourceSkeleton` | 122 | summary>Source skeleton.</summary> |
| `Skeleton TargetSkeleton` | 125 | summary>Target skeleton.</summary> |
| `RetargetingSettings Settings` | 128 | summary>Retargeting settings.</summary> |
| `Dictionary<int, BoneMappingReal> BoneMappings` | 131 | summary>Bone mappings (source index -> mapping).</summary> |
| `float HeightRatio` | 134 | summary>Overall height ratio (target / source).</summary> |
| `float SourceHeight` | 137 | summary>Source skeleton height (root to feet).</summary> |
| `float TargetHeight` | 140 | summary>Target skeleton height (root to feet).</summary> |
| `void Initialize()` | 148 | summary> |
| `AnimationClipReal RetargetClip(` | 262 | summary> |
| `SkeletonPose RetargetPose(` | 476 | summary> |
| `Transform RetargetRootMotion(Transform sourceDelta)` | 572 | summary> |
| `Vector3 RetargetIKTarget(Vector3 sourceIKTarget)` | 589 | summary> |
| `Vector3 RetargetPosition(Vector3 sourcePosition, Vector3 rootPosition)` | 603 | summary> |
| `BoneMappingReal GetBoneMapping(int sourceBoneIndex)` | 617 | summary> |
| `BoneMappingReal GetBoneMapping(string boneName)` | 626 | summary> |
| `List<string> GetUnmappedSourceBones()` | 644 | summary> |
| `List<string> GetUnmappedTargetBones()` | 660 | summary> |
| `static AnimationClipReal Retarget(` | 686 | summary> |
| `static SkeletonPose Retarget(` | 702 | summary> |
| `static float ComputeBoneLengthRatio(` | 719 | summary> |
| `static Dictionary<int, int> BuildBoneMapping(` | 739 | summary> |

### 源文件 `YamaEngine/Animation/AnimationRigging.cs`

该文件 357 行；下列 6 个类型声明。
文件级 using（2）：`System.Numerics`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.RigConstraint`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Animation/AnimationRigging.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Base class for runtime rig constraints applied after animation sampling.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 39 |  |
| `float Weight` | 40 |  |
| `bool Enabled` | 41 |  |
| `abstract void Apply(Skeleton skeleton, SkeletonPose pose)` | 42 |  |

#### `YamaEngine.Animation.LookAtConstraint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationRigging.cs:49`
- 继承/泛型尾缀：`: RigConstraint`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Rotates a bone so a chosen local axis points toward a world-space target / position. This is the workhorse behind head-tracking, weapon-aim and look-at rigs.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BoneIndex` | 51 |  |
| `Vector3 TargetPosition` | 52 |  |
| `Vector3 Axis` | 54 | summary>Local axis that should point at the target (default forward -Z).</summary> |
| `Vector3 UpVector` | 56 | summary>Optional world up vector used to stabilise roll.</summary> |
| `bool UseUpVector` | 57 |  |
| `LookAtConstraint()` | 59 |  |
| `LookAtConstraint(int boneIndex, Vector3 targetPosition) : this()` | 61 |  |
| `override void Apply(Skeleton skeleton, SkeletonPose pose)` | 67 |  |

#### `YamaEngine.Animation.AimConstraint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationRigging.cs:110`
- 继承/泛型尾缀：`: RigConstraint`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Aims one or more source bones at a target and applies the resulting rotation to a / constrained bone. Supports weighted multi-source averaging like Unity's aim constraint.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BoneIndex` | 112 |  |
| `Vector3 AimAxis` | 113 |  |
| `Vector3 UpAxis` | 114 |  |
| `List<Vector3> SourcePositions` | 115 |  |
| `List<float> SourceWeights` | 116 |  |
| `AimConstraint()` | 118 |  |
| `override void Apply(Skeleton skeleton, SkeletonPose pose)` | 120 |  |

#### `YamaEngine.Animation.RotationLimitConstraint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationRigging.cs:172`
- 继承/泛型尾缀：`: RigConstraint`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Limits a bone's local rotation using a twist-and-swing decomposition around a / configurable axis. Twist is clamped to [TwistMin, TwistMax] degrees and swing is

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BoneIndex` | 174 |  |
| `Vector3 TwistAxis` | 176 | summary>Local axis the twist rotates around (should be normalised).</summary> |
| `float TwistMin` | 178 | summary>Minimum twist angle in degrees.</summary> |
| `float TwistMax` | 180 | summary>Maximum twist angle in degrees.</summary> |
| `float SwingLimit` | 182 | summary>Maximum swing (cone) half-angle in degrees.</summary> |
| `RotationLimitConstraint()` | 184 |  |
| `RotationLimitConstraint(int boneIndex) : this()` | 186 |  |
| `override void Apply(Skeleton skeleton, SkeletonPose pose)` | 191 |  |

#### `YamaEngine.Animation.AnimationRig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationRigging.cs:273`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A collection of IK solvers and constraints. Solvers run first (in order), then / constraints. The rig is applied to a pose after animation evaluation.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 275 |  |
| `List<IKSolver> Solvers` | 276 |  |
| `List<RigConstraint> Constraints` | 277 |  |
| `bool Enabled` | 278 |  |
| `void AddSolver(IKSolver solver)` | 280 |  |
| `void AddConstraint(RigConstraint constraint)` | 281 |  |
| `void Apply(Skeleton skeleton, SkeletonPose pose)` | 283 |  |
| `bool Validate(Skeleton skeleton, out List<string> errors)` | 292 |  |

#### `YamaEngine.Animation.RigPoseMath`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Animation/AnimationRigging.cs:303`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Low-level helpers for converting between local and world bone transforms.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 GetWorldPosition(Matrix4x4[] world, int index)` | 305 |  |
| `static Quaternion GetWorldRotation(Skeleton skeleton, SkeletonPose pose, int index)` | 312 | summary> |
| `static void SetWorldRotation(Skeleton skeleton, SkeletonPose pose, int index, Quaternion worldRot)` | 325 | summary>Set a bone's local rotation so its world rotation matches <paramref name="worldRot"/>.</summary> |
| `static Quaternion RotationFromTo(Vector3 from, Vector3 to)` | 335 | summary>Shortest-arc rotation that maps direction <paramref name="from"/> to <paramref name="to"/>.</summary> |

### 源文件 `YamaEngine/Animation/AnimationRuntime.cs`

该文件 183 行；下列 2 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.AnimationInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationRuntime.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 单个场景对象的动画运行状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SceneObject Owner` | 22 | summary>所属场景对象。</summary> |
| `Skeleton Skeleton` | 25 | summary>骨骼骨架。</summary> |
| `Animator Animator` | 28 | summary>底层 Animator（Legacy API）。</summary> |
| `Matrix4x4[]? BoneMatrices` | 31 | summary>当前采样得到的骨骼变换矩阵（World Space）。</summary> |
| `AnimationInstance(SceneObject owner, Skeleton skeleton)` | 33 |  |
| `void ComputeBoneMatrices()` | 44 | summary> |

#### `YamaEngine.Animation.AnimationRuntime`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationRuntime.cs:86`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 动画运行时管理器。封装 AnimationSystem，为 SceneObject 提供播放/更新接口。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void PlayAnimation(SceneObject owner, Skeleton skeleton, AnimationClip clip, string stateName = "Default")` | 98 | summary> |
| `AnimationInstance? GetInstance(SceneObject owner)` | 117 | summary> |
| `void StopAnimation(SceneObject owner)` | 125 | summary> |
| `event Action<AnimationInstance>? PosePostProcess` | 135 | summary> |
| `void Update(float deltaTime)` | 141 | summary> |
| `int ActiveCount` | 173 | summary> |
| `void Clear()` | 178 | summary> |

### 源文件 `YamaEngine/Animation/AnimationStateMachine.cs`

该文件 884 行；下列 12 个类型声明。
文件级 using（2）：`System.Numerics`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.AnimatorParameterType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimationStateMachine.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>The data type stored by an <see cref="AnimatorParameter"/>.</summary>

#### `YamaEngine.Animation.AnimatorParameter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationStateMachine.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A named, typed value that drives transition conditions. Parameters are shared / across all layers of an <see cref="AnimatorController"/> and can be set from game

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 22 |  |
| `AnimatorParameterType Type` | 23 |  |
| `bool BoolValue` | 25 |  |
| `float FloatValue` | 26 |  |
| `int IntValue` | 27 |  |
| `bool TriggerValue` | 29 | summary>Triggers are boolean-like but auto-reset once consumed by a transition.</summary> |
| `AnimatorParameter(string name, AnimatorParameterType type)` | 31 |  |
| `static AnimatorParameter Bool(string name, bool value = false)` | 37 |  |
| `static AnimatorParameter Float(string name, float value = 0f)` | 40 |  |
| `static AnimatorParameter Int(string name, int value = 0)` | 43 |  |
| `static AnimatorParameter Trigger(string name)` | 46 |  |
| `void SetTrigger()` | 49 |  |
| `void ResetTrigger()` | 54 |  |
| `override string ToString()` | 59 |  |

#### `YamaEngine.Animation.AnimatorConditionMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimationStateMachine.cs:63`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>The comparison applied by an <see cref="AnimatorCondition"/>.</summary>

#### `YamaEngine.Animation.AnimatorCondition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationStateMachine.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>A single boolean test against a parameter. All conditions on a transition are AND-ed.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Parameter` | 82 |  |
| `AnimatorConditionMode Mode` | 83 |  |
| `float Threshold` | 84 |  |
| `AnimatorCondition()` | 86 |  |
| `AnimatorCondition(string parameter, AnimatorConditionMode mode, float threshold = 0f)` | 88 |  |
| `bool Evaluate(IReadOnlyDictionary<string, AnimatorParameter> parameters)` | 95 |  |

#### `YamaEngine.Animation.AvatarMask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationStateMachine.cs:128`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Determines which bones a layer affects. Bones not present in the mask fall back to / see cref="DefaultPass"/> (true by default, meaning "everything passes" / full body).

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 130 |  |
| `HashSet<string> EnabledBones` | 132 | summary>Bone names explicitly enabled. Absent names use <see cref="DefaultPass"/>.</summary> |
| `HashSet<string> DisabledBones` | 134 | summary>Bone names explicitly disabled. Takes precedence over EnabledBones.</summary> |
| `bool DefaultPass` | 135 |  |
| `AvatarMask()` | 137 |  |
| `AvatarMask(bool defaultPass)` | 139 |  |
| `bool GetBonePass(string boneName)` | 144 |  |
| `bool GetBonePass(int boneIndex, Skeleton skeleton)` | 151 |  |
| `AvatarMask Enable(string boneName)` | 158 |  |
| `AvatarMask Disable(string boneName)` | 165 |  |
| `static AvatarMask FullBody()` | 173 | summary>A mask that passes every bone (full body).</summary> |
| `static AvatarMask UpperBody(Skeleton skeleton, string pelvisBoneName)` | 179 | summary> |

#### `YamaEngine.Animation.AnimatorLayerBlendingMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/AnimationStateMachine.cs:201`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>How a layer combines with the layers beneath it.</summary>

#### `YamaEngine.Animation.AnimationTransition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationStateMachine.cs:214`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A directed edge between two states. Fires when all <see cref="Conditions"/> are met / and (if <see cref="HasExitTime"/>) the source state reaches <see cref="ExitTime"/>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FromState` | 216 |  |
| `string ToState` | 217 |  |
| `List<AnimatorCondition> Conditions` | 218 |  |
| `bool HasExitTime` | 219 |  |
| `float ExitTime` | 221 | summary>Normalised time in [0,1] (or &gt;1 for looping clips) at which the transition may exit.</summary> |
| `float TransitionDuration` | 223 | summary>Duration of the cross-fade. Seconds if <see cref="FixedDuration"/>, else normalised.</summary> |
| `bool FixedDuration` | 225 | summary>If true, <see cref="TransitionDuration"/> is in seconds; otherwise it is a fraction of the source length.</summary> |
| `float TransitionOffset` | 227 | summary>Normalised start offset applied to the destination state's playback time.</summary> |
| `bool InterruptionEnabled` | 229 | summary>Whether this transition can be interrupted by another transition firing.</summary> |
| `AnimationTransition()` | 231 |  |
| `AnimationTransition(string fromState, string toState) : this()` | 233 |  |
| `AnimationTransition AddCondition(string parameter, AnimatorConditionMode mode, float threshold = 0f)` | 239 |  |

#### `YamaEngine.Animation.AnimationState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationStateMachine.cs:247`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>A node in the state machine: a named motion plus its outgoing transitions.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 249 |  |
| `IMotion? Motion` | 250 |  |
| `float Speed` | 251 |  |
| `float CycleOffset` | 252 |  |
| `string Tag` | 253 |  |
| `List<AnimationTransition> Transitions` | 254 |  |
| `float NormalizedTime` | 260 |  |
| `AnimationState()` | 263 |  |
| `AnimationState(string name, IMotion? motion = null) : this()` | 265 |  |
| `SkeletonPose Sample(Skeleton skeleton, IReadOnlyDictionary<string, AnimatorParameter>? parameters)` | 271 |  |
| `AnimationTransition AddTransition(string toState)` | 278 |  |
| `AnimationTransition AddTransition(string toState, bool hasExitTime, float exitTime = 1f,` | 281 |  |

#### `YamaEngine.Animation.BlendTreeParameterSync`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Animation/AnimationStateMachine.cs:303`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void SyncBlendTreeParameters(IMotion motion, IReadOnlyDictionary<string, AnimatorParameter>? parameters)` | 305 |  |

#### `YamaEngine.Animation.AnimationStateMachine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationStateMachine.cs:322`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：31
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A single state machine: states, any-state transitions, parameters and the runtime / that advances playback and resolves transitions. One state machine drives one

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 324 |  |
| `List<AnimationState> States` | 325 |  |
| `List<AnimationTransition> AnyStateTransitions` | 326 |  |
| `Dictionary<string, AnimatorParameter> Parameters` | 327 |  |
| `string DefaultState` | 328 |  |
| `AnimationState? CurrentState` | 330 |  |
| `string CurrentStateName` | 331 |  |
| `string NextStateName` | 332 |  |
| `bool IsTransitioning` | 333 |  |
| `float TransitionProgress` | 334 |  |
| `List<AnimationEvent> FiredEventsThisFrame` | 339 | summary>Animation events fired during the most recent <see cref="Update"/> call.</summary> |
| `AnimationState AddState(string name, IMotion? motion = null)` | 351 |  |
| `AnimationState AddState(string name, AnimationClip clip)` | 362 |  |
| `void AddParameter(AnimatorParameter parameter)` | 364 |  |
| `AnimatorParameter AddBool(string name, bool value = false)` | 370 |  |
| `AnimatorParameter AddFloat(string name, float value = 0f)` | 377 |  |
| `AnimatorParameter AddInt(string name, int value = 0)` | 384 |  |
| `AnimatorParameter AddTrigger(string name)` | 391 |  |
| `AnimationTransition AddTransition(string fromState, string toState,` | 398 |  |
| `AnimationTransition AddAnyStateTransition(string toState,` | 416 |  |
| `void SetBool(string name, bool value)` | 434 |  |
| `void SetFloat(string name, float value)` | 440 |  |
| `void SetInt(string name, int value)` | 446 |  |
| `void SetTrigger(string name)` | 452 |  |
| `void ResetTrigger(string name)` | 458 |  |
| `bool GetBool(string name)` | 464 |  |
| `float GetFloat(string name)` | 467 |  |
| `int GetInt(string name)` | 470 |  |
| `void Play(string stateName, float time = 0f)` | 477 |  |
| `SkeletonPose Update(Skeleton skeleton, float dt,` | 494 | summary> |
| `float GetCurrentStateNormalizedTime()` | 648 | summary>Current normalised playback time of the active state (0..1, may exceed 1 when looping).</summary> |

#### `YamaEngine.Animation.AnimationLayer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationStateMachine.cs:656`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A single layer of an <see cref="AnimatorController"/>. Each layer runs its own / state machine, optionally masked to a subset of bones and blended additively or as

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 658 |  |
| `AnimationStateMachine StateMachine` | 659 |  |
| `AvatarMask? Mask` | 660 |  |
| `float Weight` | 661 |  |
| `AnimatorLayerBlendingMode BlendingMode` | 662 |  |
| `bool IkPass` | 663 |  |
| `AnimationLayer(AnimationStateMachine stateMachine)` | 665 |  |
| `AnimationLayer(string name, AnimationStateMachine stateMachine) : this(stateMachine)` | 670 |  |

#### `YamaEngine.Animation.AnimatorController`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationStateMachine.cs:682`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：33
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / The top-level animation controller. Owns the shared parameter store and one or more / see cref="AnimationLayer"/>s, evaluates them each frame, blends the results and

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 684 |  |
| `Skeleton Skeleton` | 685 |  |
| `List<AnimationLayer> Layers` | 686 |  |
| `Dictionary<string, AnimatorParameter> Parameters` | 687 |  |
| `AnimationRig? Rig` | 688 |  |
| `SkeletonPose CurrentPose` | 689 |  |
| `bool ApplyRootMotion` | 692 | summary>When enabled, the controller tracks per-frame root-bone motion deltas.</summary> |
| `int RootBoneIndex` | 693 |  |
| `RootMotionData RootMotion` | 694 |  |
| `List<AnimationEvent> FiredEventsThisFrame` | 697 | summary>Animation events fired across all layers during the last update.</summary> |
| `string CurrentStateName` | 699 |  |
| `string NextStateName` | 700 |  |
| `bool IsTransitioning` | 701 |  |
| `float TransitionProgress` | 702 |  |
| `AnimatorController(Skeleton skeleton)` | 708 |  |
| `AnimationLayer AddLayer(AnimationStateMachine stateMachine)` | 718 |  |
| `AnimationLayer AddLayer(string name, AnimationStateMachine stateMachine)` | 725 |  |
| `AnimatorParameter AddParameter(AnimatorParameter parameter)` | 732 |  |
| `AnimatorParameter AddBool(string name, bool value = false)` | 738 |  |
| `AnimatorParameter AddFloat(string name, float value = 0f)` | 741 |  |
| `AnimatorParameter AddInt(string name, int value = 0)` | 744 |  |
| `AnimatorParameter AddTrigger(string name)` | 747 |  |
| `void SetBool(string name, bool value)` | 750 |  |
| `void SetFloat(string name, float value)` | 756 |  |
| `void SetInt(string name, int value)` | 762 |  |
| `void SetTrigger(string name)` | 768 |  |
| `void ResetTrigger(string name)` | 774 |  |
| `bool GetBool(string name)` | 780 |  |
| `float GetFloat(string name)` | 783 |  |
| `int GetInt(string name)` | 786 |  |
| `void Play(string stateName, int layerIndex = 0)` | 789 |  |
| `SkeletonPose Update(float dt)` | 799 |  |
| `void ResetRootMotion()` | 876 |  |

### 源文件 `YamaEngine/Animation/AnimationSystem.cs`

该文件 1093 行；下列 9 个类型声明。
文件级 using（4）：`System.Numerics`, `YamaEngine.ECS`, `YamaEngine.RHI`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.Animator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationSystem.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / The legacy lightweight animator. Provides a simple named-state graph with instant / playback and timed cross-fades, and is fully backward compatible with earlier

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string CurrentStateName` | 24 |  |
| `string TargetStateName` | 25 |  |
| `float CurrentTime` | 27 | summary>当前播放时间 (秒)。</summary> |
| `float BlendWeight` | 30 | summary>Cross-fade progress in [0,1] (1 when no transition is active).</summary> |
| `SkeletonPose CurrentPose` | 36 |  |
| `AnimatorController? Controller` | 39 | summary>Optional full controller. When set, <see cref="Update"/> delegates to it.</summary> |
| `AnimationRig? Rig` | 42 | summary>Optional runtime rig applied after pose evaluation (legacy mode).</summary> |
| `bool ApplyRootMotion` | 45 | summary>When true, per-frame root-bone motion deltas are tracked in <see cref="RootMotion"/>.</summary> |
| `RootMotionData RootMotion` | 46 |  |
| `Skeleton Skeleton` | 48 |  |
| `Animator(Skeleton skeleton)` | 54 |  |
| `void AddState(string name, AnimationClip clip)` | 64 |  |
| `AnimationClip? GetState(string name)` | 71 |  |
| `void Play(string stateName)` | 74 |  |
| `void CrossFade(string stateName, float durationSeconds)` | 89 |  |
| `void SetTime(float time)` | 106 | summary>设置当前播放时间（秒）。用于轨道/时序跳转。</summary> |
| `void Update(float deltaTime)` | 122 |  |
| `void ResetRootMotion()` | 220 |  |

#### `YamaEngine.Animation.AnimationPoseBlender`

- 类别：`public static class`
- 声明位置：`YamaEngine/Animation/AnimationSystem.cs:234`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Static utilities for blending <see cref="SkeletonPose"/>s. Supports simple two-pose / blends (with scale), masked blends, additive blends, multi-pose weighted blends and

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static SkeletonPose Blend(Skeleton skeleton, SkeletonPose a, SkeletonPose b, float weight)` | 240 | summary> |
| `static SkeletonPose BlendMasked(Skeleton skeleton, SkeletonPose a, SkeletonPose b,` | 264 | summary> |
| `static void BlendAdditive(Skeleton skeleton, SkeletonPose @base, SkeletonPose additive,` | 299 | summary> |
| `static void BlendLayer(Skeleton skeleton, SkeletonPose @base, SkeletonPose layer,` | 331 | summary> |
| `static SkeletonPose BlendMany(Skeleton skeleton, IReadOnlyList<SkeletonPose> poses, IReadOnlyList<float> weights)` | 366 | summary> |

#### `YamaEngine.Animation.PoseMath`

- 类别：`public static class`
- 声明位置：`YamaEngine/Animation/AnimationSystem.cs:431`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / General-purpose helpers for converting between local and world bone transforms. / These complement <see cref="YamaEngine.Skinning.Skeleton.ComputeWorldMatrices"/>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 GetWorldPosition(Matrix4x4[] world, int index)` | 433 |  |
| `static Quaternion GetWorldRotation(Skeleton skeleton, SkeletonPose pose, int index)` | 440 | summary> |
| `static void SetWorldRotation(Skeleton skeleton, SkeletonPose pose, int index, Quaternion worldRot)` | 453 | summary>Set a bone's local rotation so its world rotation equals <paramref name="worldRot"/>.</summary> |
| `static Quaternion RotationFromTo(Vector3 from, Vector3 to)` | 463 | summary>Shortest-arc rotation mapping direction <paramref name="from"/> to <paramref name="to"/>.</summary> |
| `static (Quaternion swing, Quaternion twist) DecomposeSwingTwist(Quaternion q, Vector3 axis)` | 485 | summary>Decompose a rotation into a swing (off-axis) and twist (around <paramref name="axis"/>) pair.</summary> |

#### `YamaEngine.Animation.AnimatorComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/AnimationSystem.cs:509`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / ECS component binding an entity to an <see cref="Animator"/>. The animator (and any / attached <see cref="AnimatorController"/>) is advanced each frame by the

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Animator Animator` | 511 |  |
| `bool ApplyRootMotionToTransform` | 513 | summary>When true, root-motion deltas are applied to the entity's TransformComponent.</summary> |
| `bool Enabled` | 514 |  |
| `Skeleton? RuntimeSkeleton` | 520 | summary>运行时骨骼资源（按 SkeletonId 解析）。</summary> |
| `AnimationClip? RuntimeClip` | 522 | summary>运行时动画剪辑资源（按 AnimationClipId 解析）。</summary> |
| `Guid AnimationBlueprintId` | 524 | summary>动画蓝图资产 Id (按 AnimationBlueprintId 解析为 AnimatorController)。</summary> |
| `AnimatorController? RuntimeController` | 526 | summary>已构建的运行时控制器 (由 EcsAnimationBridge 从蓝图资产填充)。</summary> |
| `Guid SkeletonId` | 528 | summary>骨骼资源 Id。</summary> |
| `Guid AnimationClipId` | 530 | summary>动画剪辑资源 Id。</summary> |
| `string CurrentState` | 532 | summary>当前播放的状态名。</summary> |
| `bool IsPlaying` | 534 | summary>是否正在播放。</summary> |
| `float PlaybackSpeed = 1f` | 536 | summary>播放速度倍率。</summary> |
| `float CurrentTime` | 538 | summary>当前播放时间（秒）。</summary> |
| `float Duration` | 540 | summary>动画时长（秒）。</summary> |
| `bool Loop` | 542 | summary>是否循环播放。</summary> |
| `Matrix4x4[]? BoneMatrices` | 544 | summary>计算后的全局骨骼变换矩阵。</summary> |
| `AnimatorComponent(Animator? animator = null)` | 547 | summary>显式构造（字段初始值设定项要求）。</summary> |

#### `YamaEngine.Animation.AnimationUpdateSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationSystem.cs:572`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / ECS system that ticks every <see cref="AnimatorComponent"/> each frame and optionally / writes root motion into the owning entity's transform.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 574 |  |
| `void Update(float dt, EntityComponentSystem ecs)` | 576 |  |

#### `YamaEngine.Animation.AnimationSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationSystem.cs:606`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 动画系统管理器。负责初始化和管理动画播放、混合树、状态机等子系统。 / 提供独立的 (非 ECS) Animator 注册与更新、动画剪辑引用计数管理、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float GlobalTime` | 616 | summary>全局动画时钟 (秒)</summary> |
| `float CurrentTime` | 618 | summary>当前播放时间 (秒)，等价于 GlobalTime。</summary> |
| `bool IsInitialized` | 620 | summary>是否已初始化</summary> |
| `bool IsDisposed` | 622 | summary>是否已释放</summary> |
| `int LastUpdateAnimatorCount` | 624 | summary>本帧处理的 Animator 数量 (调试用)</summary> |
| `float LastUpdateMs` | 626 | summary>本帧更新耗时 (毫秒, 调试用)</summary> |
| `int MaxResidentClips` | 629 | summary>最大允许同时驻留的动画剪辑数 (超过时触发 LRU 淘汰)</summary> |
| `void Initialize(RHIDevice device, RHICommandQueue graphicsQueue)` | 634 | summary> |
| `void RegisterAnimator(Animator animator)` | 649 | summary> |
| `void UnregisterAnimator(Animator animator)` | 657 | summary>取消注册独立 Animator。</summary> |
| `void RetainClip(AnimationClip clip)` | 666 | summary> |
| `void ReleaseClip(AnimationClip clip)` | 676 | summary> |
| `void Update(float dt)` | 691 | summary> |
| `void Dispose()` | 733 | summary> |

#### `YamaEngine.Animation.AnimationCompressionSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationSystem.cs:754`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>动画压缩配置参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxTranslationError` | 757 | summary>平移轨道最大允许误差 (世界单位, 默认 0.1cm)</summary> |
| `float MaxRotationError` | 759 | summary>旋转轨道最大允许角度误差 (弧度, 默认 ~0.3°)</summary> |
| `float MaxScaleError` | 761 | summary>缩放轨道最大允许误差</summary> |
| `bool PreserveEndKeys` | 763 | summary>是否保留首尾关键帧 (始终为 true 以保证边界精度)</summary> |
| `int MinKeysToCompress` | 765 | summary>最少关键帧数 (低于此数不压缩)</summary> |

#### `YamaEngine.Animation.AnimationCompressionStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/AnimationSystem.cs:769`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>动画压缩结果统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int OriginalTranslationKeys` | 771 |  |
| `int OriginalRotationKeys` | 772 |  |
| `int OriginalScaleKeys` | 773 |  |
| `int CompressedTranslationKeys` | 774 |  |
| `int CompressedRotationKeys` | 775 |  |
| `int CompressedScaleKeys` | 776 |  |
| `int TotalOriginal` | 778 |  |
| `int TotalCompressed` | 779 |  |
| `float CompressionRatio` | 780 |  |
| `override string ToString()` | 782 |  |

#### `YamaEngine.Animation.AnimationCompression`

- 类别：`public static class`
- 声明位置：`YamaEngine/Animation/AnimationSystem.cs:791`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 动画压缩器。对 <see cref="AnimationClip"/> 的每条轨道执行关键帧抽取, / 移除可由相邻关键帧线性/球面插值重建的冗余帧, 从而降低内存占用和采样开销。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static AnimationCompressionStats Compress(AnimationClip clip,` | 803 | summary> |

### 源文件 `YamaEngine/Animation/BlendSpace3DSystem.cs`

该文件 410 行；下列 3 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.BlendSpaces.BlendSpaceSample3D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/BlendSpace3DSystem.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation.BlendSpaces`
- 源码注释摘要：summary>3D 混合空间样本：剪辑 + 三维坐标。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimationClip Clip` | 27 |  |
| `Vector3 Position` | 28 |  |
| `float RuntimeWeight` | 29 |  |
| `BlendSpaceSample3D(AnimationClip clip, Vector3 position)` | 31 |  |

#### `YamaEngine.Animation.BlendSpaces.BlendSpaceTetrahedron`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Animation/BlendSpace3DSystem.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Animation.BlendSpaces`
- 源码注释摘要：summary>四面体：4 个样本顶点索引（均为真实样本点）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int A, B, C, D` | 41 |  |
| `BlendSpaceTetrahedron(int a, int b, int c, int d)` | 42 |  |

#### `YamaEngine.Animation.BlendSpaces.BlendSpace3D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/BlendSpace3DSystem.cs:49`
- 继承/泛型尾缀：`: BlendSpaceBase`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Animation.BlendSpaces`
- 源码注释摘要：summary> / 三维混合空间。对应 UE 的 UBlendSpace：最多三个轴（X/Y/Z）的离散样本点， / 样本点构成凸包并被 Delaunay 四面体化，查询点按四面体重心坐标插值。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<BlendSpaceSample3D> Samples` | 52 | summary>样本列表。</summary> |
| `float BlendParameterX` | 54 |  |
| `float BlendParameterY` | 55 |  |
| `float BlendParameterZ` | 56 |  |
| `Vector3 BlendPosition` | 59 | summary>当前查询坐标（三维）。</summary> |
| `BlendSpace3D(Skeleton skeleton) : base(skeleton)` | 68 |  |
| `void AddSample(AnimationClip clip, Vector3 position)` | 71 | summary>添加样本。</summary> |
| `void AddSample(AnimationClip clip, float x, float y, float z)` | 79 | summary>添加样本（坐标分量形式）。</summary> |
| `void MarkDirty()` | 83 | summary>标记脏（样本变更后需重建四面体）。</summary> |
| `void Rebuild()` | 86 | summary>重建四面体与长度。</summary> |
| `List<BlendSpaceTetrahedron> GetTetrahedra()` | 96 | summary>获取四面体集合（必要时重建）。</summary> |
| `List<BlendSpaceTetrahedron> Tetrahedralize()` | 103 | summary>四面体化（暴露给编辑器使用）。</summary> |
| `List<BlendSampleWeight> GetSampleWeights(Vector3 pos)` | 114 | summary> |
| `AnimPoseOutput Sample()` | 157 | summary>按当前 BlendPosition 与内部时间采样输出姿势。</summary> |
| `AnimPoseOutput Sample(Vector3 pos, float time)` | 163 | summary>按指定坐标与时间采样输出姿势。</summary> |

### 源文件 `YamaEngine/Animation/BlendSpaceSystem.cs`

该文件 757 行；下列 12 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.BlendSpaces.BlendSampleWeight`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Animation/BlendSpaceSystem.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation.BlendSpaces`
- 源码注释摘要：summary>单个样本的混合权重结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Index` | 27 |  |
| `readonly float Weight` | 28 |  |
| `BlendSampleWeight(int index, float weight)` | 29 |  |

#### `YamaEngine.Animation.BlendSpaces.BlendSpaceSample1D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/BlendSpaceSystem.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation.BlendSpaces`
- 源码注释摘要：summary>1D 混合空间样本：动画剪辑 + 单轴阈值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimationClip Clip` | 39 |  |
| `float X` | 40 |  |
| `float RuntimeWeight` | 42 | summary>本帧求得的混合权重（运行期临时值）。</summary> |
| `BlendSpaceSample1D()` | 43 |  |
| `BlendSpaceSample1D(AnimationClip clip, float x)` | 44 |  |

#### `YamaEngine.Animation.BlendSpaces.BlendSpaceSample2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/BlendSpaceSystem.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation.BlendSpaces`
- 源码注释摘要：summary>2D 混合空间样本：动画剪辑 + 二维坐标。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimationClip Clip` | 50 |  |
| `Vector2 Position` | 51 |  |
| `float RuntimeWeight` | 52 |  |
| `BlendSpaceSample2D()` | 53 |  |
| `BlendSpaceSample2D(AnimationClip clip, Vector2 position)` | 54 |  |
| `BlendSpaceSample2D(AnimationClip clip, float x, float y)` | 55 |  |

#### `YamaEngine.Animation.BlendSpaces.BlendSpaceBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Animation/BlendSpaceSystem.cs:63`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation.BlendSpaces`
- 源码注释摘要：summary>混合空间基类：管理骨架、内部播放时间与姿势混合辅助。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Skeleton Skeleton` | 66 | summary>目标骨架。</summary> |
| `bool Loop` | 69 | summary>是否循环。</summary> |
| `float PlayRate` | 72 | summary>播放速率。</summary> |
| `float CurrentTime` | 75 | summary>当前播放时间（秒）。</summary> |
| `float LengthSeconds` | 78 | summary>混合空间长度（取所有样本动画的最大长度）。</summary> |
| `BlendSpaceBase(Skeleton skeleton)` | 80 |  |
| `virtual void Tick(float deltaTime)` | 86 | summary>推进内部播放时间。</summary> |
| `AnimPoseOutput SampleClip(AnimationClip clip, float time, int boneCount)` | 99 | summary>采样一个剪辑到 AnimPoseOutput（按指定时间，自动循环/钳制）。</summary> |
| `static void BlendPoses(AnimPoseOutput dst, AnimPoseOutput[] poses, float[] weights, int count)` | 113 | summary>按权重混合多个姿势到 dst。</summary> |

#### `YamaEngine.Animation.BlendSpaces.BlendSpace1D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/BlendSpaceSystem.cs:177`
- 继承/泛型尾缀：`: BlendSpaceBase`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation.BlendSpaces`
- 源码注释摘要：summary> / 一维混合空间。样本按单轴阈值（X）升序排列，查询时找到相邻的两个样本线性插值。 / 典型用途：按速度混合 Idle/Walk/Run。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<BlendSpaceSample1D> Samples` | 180 | summary>样本列表（添加后自动按 X 排序）。</summary> |
| `float BlendParameter` | 183 | summary>当前混合参数（X 轴值）。</summary> |
| `BlendSpace1D(Skeleton skeleton) : base(skeleton)` | 187 |  |
| `void AddSample(AnimationClip clip, float x)` | 190 | summary>添加样本。</summary> |
| `void Rebuild()` | 198 | summary>确保样本按 X 排序并重算长度。</summary> |
| `List<BlendSampleWeight> GetSampleWeights(float x)` | 210 | summary> |
| `AnimPoseOutput Sample()` | 246 | summary>按当前 BlendParameter 与内部时间采样输出姿势。</summary> |
| `AnimPoseOutput Sample(float x, float time)` | 252 | summary>按指定参数与时间采样输出姿势。</summary> |

#### `YamaEngine.Animation.BlendSpaces.BlendSpaceGeometry`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Animation/BlendSpaceSystem.cs:286`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation.BlendSpaces`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Orient(Vector2 a, Vector2 b, Vector2 c)` | 289 | summary>二维方向判定：&gt;0 为 CCW，&lt;0 为 CW，0 共线。</summary> |
| `static bool InCircle(Vector2 a, Vector2 b, Vector2 c, Vector2 d)` | 293 | summary>点 d 是否在三角形 (a,b,c) 的外接圆内（与方向无关）。</summary> |
| `static void Barycentric(Vector2 a, Vector2 b, Vector2 c, Vector2 p, out float u, out float v, out float w)` | 311 | summary>计算点 p 相对三角形 (a,b,c) 的重心坐标 (u,v,w)，u 对应 a。</summary> |

#### `YamaEngine.Animation.BlendSpaces.BlendSpaceTriangle`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Animation/BlendSpaceSystem.cs:338`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation.BlendSpaces`
- 源码注释摘要：summary>混合空间三角形：三个样本索引。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int A` | 340 |  |
| `readonly int B` | 341 |  |
| `readonly int C` | 342 |  |
| `BlendSpaceTriangle(int a, int b, int c)` | 343 |  |

#### `YamaEngine.Animation.BlendSpaces.BlendSpace2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/BlendSpaceSystem.cs:354`
- 继承/泛型尾缀：`: BlendSpaceBase`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Animation.BlendSpaces`
- 源码注释摘要：summary> / 二维混合空间。样本散布在二维平面，使用 Delaunay 三角剖分构建三角网， / 查询点落在三角形内时用重心坐标插值；落在凸包外时取最近 3 个样本反距离加权。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<BlendSpaceSample2D> Samples` | 357 | summary>样本列表。</summary> |
| `float BlendParameterX` | 360 | summary>当前混合参数（X 轴）。</summary> |
| `float BlendParameterY` | 363 | summary>当前混合参数（Y 轴）。</summary> |
| `Vector2 BlendPosition` | 366 | summary>当前查询坐标。</summary> |
| `BlendSpace2D(Skeleton skeleton) : base(skeleton)` | 375 |  |
| `void AddSample(AnimationClip clip, Vector2 position)` | 378 | summary>添加样本。</summary> |
| `void AddSample(AnimationClip clip, float x, float y)` | 386 | summary>添加样本（坐标分量形式）。</summary> |
| `void MarkDirty()` | 390 | summary>标记脏（样本变更后需重建三角网）。</summary> |
| `void Rebuild()` | 393 | summary>重建三角网与长度。</summary> |
| `List<BlendSpaceTriangle> GetTriangles()` | 403 | summary>获取三角网（必要时重建）。</summary> |
| `List<BlendSpaceTriangle> Triangulate()` | 410 | summary>三角剖分（暴露给编辑器使用）。</summary> |
| `List<BlendSampleWeight> GetSampleWeights(Vector2 pos)` | 421 | summary> |
| `List<BlendSampleWeight> NearestThreeWeights(Vector2 pos)` | 462 | summary>取最近 3 个样本，按反距离加权。</summary> |
| `AnimPoseOutput Sample()` | 497 | summary>按当前 BlendPosition 与内部时间采样输出姿势。</summary> |
| `AnimPoseOutput Sample(Vector2 pos, float time)` | 503 | summary>按指定坐标与时间采样输出姿势。</summary> |

#### `YamaEngine.Animation.BlendSpaces.BlendSpaceGridPoint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/BlendSpaceSystem.cs:620`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation.BlendSpaces`
- 源码注释摘要：summary>网格点：编辑器预览用的混合权重。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int IX` | 622 |  |
| `int IY` | 623 |  |
| `Vector2 Center` | 624 |  |
| `List<BlendSampleWeight> Weights` | 626 | summary>该网格点处各样本的混合权重。</summary> |

#### `YamaEngine.Animation.BlendSpaces.BlendSpaceGridCell`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/BlendSpaceSystem.cs:632`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation.BlendSpaces`
- 源码注释摘要：summary> / 网格单元：由 4 个相邻网格点构成的四边形，供编辑器高亮与拾取。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int IX` | 634 |  |
| `int IY` | 635 |  |
| `(int p00, int p10, int p01, int p11) Corners` | 637 | summary>四个角点的索引（Points 数组中的索引）。</summary> |

#### `YamaEngine.Animation.BlendSpaces.BlendSpaceGrid`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/BlendSpaceSystem.cs:644`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation.BlendSpaces`
- 源码注释摘要：summary> / 混合空间网格：在轴范围内按行列采样，缓存每个网格点的混合权重。 / 供编辑器渲染权重热力图与采样预览。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MinX` | 647 | summary>X 轴最小值。</summary> |
| `float MaxX` | 649 | summary>X 轴最大值。</summary> |
| `float MinY` | 651 | summary>Y 轴最小值。</summary> |
| `float MaxY` | 653 | summary>Y 轴最大值。</summary> |
| `int DivisionsX` | 655 | summary>X 方向分段数。</summary> |
| `int DivisionsY` | 657 | summary>Y 方向分段数。</summary> |
| `BlendSpaceGridPoint[,] Points` | 660 | summary>网格点（[DivisionsY+1, DivisionsX+1]）。</summary> |
| `List<BlendSpaceGridCell> Cells` | 663 | summary>网格单元。</summary> |
| `void Build(BlendSpace2D blendSpace)` | 666 | summary>根据 2D 混合空间构建网格。</summary> |
| `BlendSpaceGridPoint? GetPoint(int ix, int iy)` | 712 | summary>获取指定行列的网格点。</summary> |

#### `YamaEngine.Animation.BlendSpaces.BlendSpaceEditorData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/BlendSpaceSystem.cs:722`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Animation.BlendSpaces`
- 源码注释摘要：summary> / 混合空间编辑器数据：轴配置、显示开关、三角网与网格缓存。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AxisNameX` | 724 |  |
| `string AxisNameY` | 725 |  |
| `float MinX` | 726 |  |
| `float MaxX` | 727 |  |
| `float MinY` | 728 |  |
| `float MaxY` | 729 |  |
| `int GridDivisionsX` | 730 |  |
| `int GridDivisionsY` | 731 |  |
| `bool ShowGrid` | 732 |  |
| `bool ShowTriangles` | 733 |  |
| `bool ShowSampleLabels` | 734 |  |
| `List<BlendSpaceTriangle> Triangles` | 737 | summary>三角网缓存。</summary> |
| `BlendSpaceGrid Grid` | 740 | summary>网格缓存。</summary> |
| `void Rebuild(BlendSpace2D blendSpace)` | 743 | summary>重建编辑器数据（样本变更后调用）。</summary> |

### 源文件 `YamaEngine/Animation/BlendTree.cs`

该文件 487 行；下列 3 个类型声明。
文件级 using（2）：`System.Numerics`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.BlendTreeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/BlendTree.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / The dimensional layout and weighting strategy used by a <see cref="BlendTree"/>. / /summary>

#### `YamaEngine.Animation.BlendTreeChild`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/BlendTree.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A single child motion inside a <see cref="BlendTree"/>. For 1D trees only / see cref="Threshold"/> is used; for 2D trees <see cref="Position2D"/> is used.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IMotion Motion` | 36 |  |
| `float Threshold` | 37 |  |
| `Vector2 Position2D` | 38 |  |
| `float Speed` | 39 |  |
| `BlendTreeChild()` | 44 |  |
| `BlendTreeChild(IMotion motion, float threshold)` | 46 |  |
| `BlendTreeChild(IMotion motion, Vector2 position2D)` | 52 |  |

#### `YamaEngine.Animation.BlendTree`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/BlendTree.cs:65`
- 继承/泛型尾缀：`: IMotion`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A blend tree that interpolates between several child motions (clips or nested / blend trees) based on one or two parameters. Implements <see cref="IMotion"/> so it

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 67 |  |
| `BlendTreeType Type` | 68 |  |
| `string BlendParameter` | 71 | summary>Name of the parameter used for the X / primary axis.</summary> |
| `string BlendParameterY` | 73 | summary>Name of the parameter used for the Y axis (2D trees only).</summary> |
| `List<BlendTreeChild> Children` | 75 |  |
| `float ParameterValueX` | 81 | summary> |
| `float ParameterValueY` | 82 |  |
| `BlendTree()` | 107 |  |
| `BlendTree(string name, BlendTreeType type)` | 109 |  |
| `BlendTreeChild AddChild(IMotion motion, float threshold)` | 119 |  |
| `BlendTreeChild AddChild(IMotion motion, Vector2 position2D)` | 127 |  |
| `void ComputeWeights()` | 144 | summary> |
| `SkeletonPose Sample(Skeleton skeleton, float timeSeconds)` | 382 | summary> |
| `float[] GetWeights()` | 479 | summary>Return the computed weights for diagnostic/preview purposes.</summary> |

### 源文件 `YamaEngine/Animation/BlendTreeReal.cs`

该文件 1306 行；下列 16 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Animation.BlendContext`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/BlendTreeReal.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Context passed to every blend node during evaluation. Carries delta time, / current playback time, skeleton reference, and a parameter map for

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DeltaTime` | 23 |  |
| `float CurrentTime` | 24 |  |
| `Skeleton? Skeleton` | 25 |  |
| `Dictionary<string, float> Parameters` | 26 |  |
| `float GetParameter(string name)` | 30 |  |
| `void SetParameter(string name, float value)` | 37 |  |
| `BlendContext Clone()` | 42 |  |

#### `YamaEngine.Animation.BlendNode`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Animation/BlendTreeReal.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Base class for all blend tree nodes. Each node evaluates to a SkeletonPose / given a BlendContext. Nodes can have child nodes forming a tree.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 66 |  |
| `BlendNodeType NodeType` | 67 |  |
| `List<BlendNode> Children` | 68 |  |
| `SkeletonPose? _cachedPose` | 71 | summary>Cache for the last evaluated pose (avoids re-evaluation within a frame).</summary> |
| `float _cachedFrame = -1f` | 72 |  |
| `abstract SkeletonPose? Evaluate(BlendContext context)` | 78 | summary> |
| `virtual void Reset()` | 81 | summary>Reset playback state (time, events) for this node and children.</summary> |
| `virtual float GetDuration()` | 90 | summary>Get the effective duration of this node (for sync groups).</summary> |
| `SkeletonPose? GetCached(float frame)` | 93 | summary>Return cached pose if still valid for the given frame, else null.</summary> |
| `void SetCache(SkeletonPose pose, float frame)` | 100 |  |

#### `YamaEngine.Animation.BlendNodeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/BlendTreeReal.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Type of blend node, for editor/runtime introspection.</summary>

#### `YamaEngine.Animation.ClipNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/BlendTreeReal.cs:128`
- 继承/泛型尾缀：`: BlendNode`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Leaf blend node holding an AnimationClipReal. Evaluates by sampling / the clip at the current playback time, advancing time by DeltaTime.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimationClipReal? Clip` | 130 |  |
| `float PlaybackSpeed` | 131 |  |
| `float CurrentTime` | 132 |  |
| `bool AutoLoop` | 133 |  |
| `ClipNode()` | 135 |  |
| `ClipNode(AnimationClipReal clip) : this()` | 140 |  |
| `override SkeletonPose? Evaluate(BlendContext context)` | 147 |  |
| `override float GetDuration()` | 175 |  |
| `override void Reset()` | 180 |  |

#### `YamaEngine.Animation.BlendSpace1D`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/BlendTreeReal.cs:196`
- 继承/泛型尾缀：`: BlendNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / One-dimensional blend space. Child clip nodes are placed along a single / axis. Given an input value, the two adjacent clips are found and their

#### `YamaEngine.Animation.BlendEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/BlendTreeReal.cs:199`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Entry in the 1D blend space: a child node with an axis position.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BlendNode? Node` | 201 |  |
| `float Position` | 202 |  |
| `List<BlendEntry> Entries` | 205 |  |
| `string ParameterName` | 206 |  |
| `float CurrentValue` | 207 |  |
| `float PlaybackTime` | 208 |  |
| `BlendSpace1D()` | 212 |  |
| `void AddEntry(BlendNode node, float position)` | 218 | summary>Add a child node at a given axis position.</summary> |
| `override SkeletonPose? Evaluate(BlendContext context)` | 235 |  |
| `override float GetDuration()` | 302 |  |
| `override void Reset()` | 310 |  |

#### `YamaEngine.Animation.BlendSpace2D`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/BlendTreeReal.cs:327`
- 继承/泛型尾缀：`: BlendNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Two-dimensional blend space. Child clip nodes are placed on a 2D plane. / A Delaunay triangulation connects the points into triangles. Given an

#### `YamaEngine.Animation.BlendEntry2D`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/BlendTreeReal.cs:330`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Entry in the 2D blend space.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BlendNode? Node` | 332 |  |
| `Vector2 Position` | 333 |  |
| `List<BlendEntry2D> Entries` | 336 |  |
| `string ParameterX` | 337 |  |
| `string ParameterY` | 338 |  |
| `Vector2 CurrentValue` | 339 |  |
| `float PlaybackTime` | 340 |  |
| `BlendSpace2D()` | 345 |  |
| `void AddEntry(BlendNode node, Vector2 position)` | 350 |  |
| `void AddEntry(BlendNode node, float x, float y)` | 358 |  |
| `void Triangulate()` | 369 | summary> |
| `override SkeletonPose? Evaluate(BlendContext context)` | 535 |  |
| `override float GetDuration()` | 725 |  |
| `override void Reset()` | 733 |  |

#### `YamaEngine.Animation.BoneMask`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/BlendTreeReal.cs:748`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A bone mask: a boolean array indexed by bone index. Used by / LayeredBlendNode to control which bones each overlay layer affects.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool[] Enabled` | 750 |  |
| `int BoneCount` | 751 |  |
| `BoneMask(int boneCount)` | 753 |  |
| `BoneMask(Skeleton skeleton) : this(skeleton?.BoneCount ?? 0)` | 760 |  |
| `void SetBone(int boneIndex, bool enabled)` | 764 |  |
| `bool IsEnabled(int boneIndex)` | 772 |  |
| `void EnableAll()` | 778 | summary>Enable all bones.</summary> |
| `void DisableAll()` | 785 | summary>Disable all bones.</summary> |
| `void EnableBoneAndChildren(Skeleton skeleton, int boneIndex)` | 792 | summary>Enable a bone and all of its descendants.</summary> |
| `static BoneMask FromBoneNames(Skeleton skeleton, IEnumerable<string> boneNames, bool enableListed = true)` | 801 | summary>Create a mask from a list of bone names.</summary> |
| `BoneMask Clone()` | 815 |  |

#### `YamaEngine.Animation.BlendLayer`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/BlendTreeReal.cs:830`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / An overlay layer in a layered blend: a child node, a weight, and a bone mask. / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BlendNode? Node` | 832 |  |
| `float Weight` | 833 |  |
| `BoneMask? Mask` | 834 |  |
| `bool IsAdditive` | 837 | summary>If true, this layer is blended additively rather than overriding.</summary> |

#### `YamaEngine.Animation.LayeredBlendNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/BlendTreeReal.cs:845`
- 继承/泛型尾缀：`: BlendNode`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Layered blend node: evaluates a base layer, then applies overlay layers / on top. Each overlay layer has a weight and an optional bone mask that

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BlendNode? BaseLayer` | 847 |  |
| `List<BlendLayer> Layers` | 848 |  |
| `LayeredBlendNode()` | 850 |  |
| `void AddLayer(BlendNode node, float weight, BoneMask? mask = null, bool additive = false)` | 855 |  |
| `override SkeletonPose? Evaluate(BlendContext context)` | 869 |  |
| `override float GetDuration()` | 959 |  |
| `override void Reset()` | 967 |  |

#### `YamaEngine.Animation.AdditiveType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/BlendTreeReal.cs:979`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Type of additive blending.</summary>

#### `YamaEngine.Animation.AdditiveBlendNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/BlendTreeReal.cs:995`
- 继承/泛型尾缀：`: BlendNode`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Additive blend node: result = base + (additive - additiveBase) * weight. / The additiveBase is typically the first frame of the additive clip (rest pose).

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BlendNode? BaseNode` | 997 |  |
| `BlendNode? AdditiveNode` | 998 |  |
| `SkeletonPose? AdditiveBasePose` | 999 |  |
| `float Weight` | 1000 |  |
| `AdditiveType AdditiveMode` | 1001 |  |
| `string? WeightParameter` | 1002 |  |
| `AdditiveBlendNode()` | 1004 |  |
| `AdditiveBlendNode(BlendNode baseNode, BlendNode additiveNode, SkeletonPose? additiveBase = null)` | 1009 |  |
| `override SkeletonPose? Evaluate(BlendContext context)` | 1019 |  |
| `override float GetDuration()` | 1091 |  |
| `override void Reset()` | 1098 |  |

#### `YamaEngine.Animation.SyncMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/BlendTreeReal.cs:1113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / How the sync group determines its playback duration. / /summary>

#### `YamaEngine.Animation.SyncGroupNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/BlendTreeReal.cs:1127`
- 继承/泛型尾缀：`: BlendNode`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Synchronized group node: plays multiple child nodes in sync. All children / share the same normalized playback time (0..1 mapped to each clip's duration).

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<BlendNode> SyncedNodes` | 1129 |  |
| `SyncMode Mode` | 1130 |  |
| `int SpecifiedNodeIndex` | 1131 |  |
| `float NormalizedTime` | 1132 |  |
| `float PlaybackSpeed` | 1133 |  |
| `SyncGroupNode()` | 1135 |  |
| `void AddNode(BlendNode node)` | 1140 |  |
| `override float GetDuration()` | 1148 | summary>Compute the effective duration based on the sync mode.</summary> |
| `override SkeletonPose? Evaluate(BlendContext context)` | 1180 |  |
| `override void Reset()` | 1254 |  |

#### `YamaEngine.Animation.StateMachineBlendNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/BlendTreeReal.cs:1269`
- 继承/泛型尾缀：`: BlendNode`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Blend node that wraps an AnimStateMachineReal. Evaluation delegates to / the state machine's Tick + GetCurrentPose.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimStateMachineReal? StateMachine` | 1271 |  |
| `StateMachineBlendNode()` | 1273 |  |
| `StateMachineBlendNode(AnimStateMachineReal stateMachine) : this()` | 1278 |  |
| `override SkeletonPose? Evaluate(BlendContext context)` | 1283 |  |
| `override float GetDuration()` | 1295 |  |
| `override void Reset()` | 1300 |  |

### 源文件 `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs`

该文件 474 行；下列 11 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Animation.ControlRig.RigSpace`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation.ControlRig`

#### `YamaEngine.Animation.ControlRig.RigElementPose`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Animation.ControlRig`
- 源码注释摘要：summary>求值过程中的元素变换缓存（局部 + 全局）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RigTransform Local` | 40 |  |
| `RigTransform Global` | 41 |  |

#### `YamaEngine.Animation.ControlRig.RigSolveContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation.ControlRig`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RigElementPose[] Poses` | 51 | summary>可变的元素姿态数组（约束可直接写 Global，求值器据此回算局部并传播）。</summary> |
| `List<int> Modified` | 53 | summary>约束修改过的元素索引（求值器处理）。</summary> |
| `Func<int, int> GetParent` | 54 |  |
| `RigTransform GetGlobal(int index)` | 56 |  |
| `RigTransform GetParentGlobal(int index)` | 62 |  |
| `void SetGlobal(int index, RigTransform global)` | 68 |  |

#### `YamaEngine.Animation.ControlRig.RigConstraint`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:81`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation.ControlRig`
- 源码注释摘要：summary>Control Rig 约束基类。子类实现具体约束语义，权重混合由基类工具完成。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 83 |  |
| `int TargetElement = -1` | 85 | summary>被约束元素在资产 Elements 中的索引。</summary> |
| `float Weight = 1f` | 87 | summary>混合权重 [0..1]。</summary> |
| `bool Enabled = true` | 88 |  |
| `abstract string TypeName` | 90 |  |
| `abstract void Apply(RigSolveContext ctx)` | 93 | summary>把约束期望变换写入 ctx（经 ctx.SetGlobal 追踪被修改元素）。</summary> |
| `static RigTransform Blend(RigTransform from, RigTransform to, float w)` | 96 |  |

#### `YamaEngine.Animation.ControlRig.ParentConstraint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:109`
- 继承/泛型尾缀：`: RigConstraint`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation.ControlRig`
- 源码注释摘要：summary>父级约束：目标元素维持相对父元素（或世界）的偏移。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ParentElement = -1` | 111 |  |
| `RigSpace ParentSpace = RigSpace.Parent` | 112 |  |
| `bool MaintainOffset = true` | 114 | summary>保持父级初始偏移（否则用 Offset）。</summary> |
| `RigTransform Offset = RigTransform.Identity` | 115 |  |
| `override string TypeName` | 117 |  |
| `override void Apply(RigSolveContext ctx)` | 119 |  |

#### `YamaEngine.Animation.ControlRig.AimConstraint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:130`
- 继承/泛型尾缀：`: RigConstraint`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation.ControlRig`
- 源码注释摘要：summary>瞄准约束：目标元素的 AimAxis 指向另一元素。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AimTarget = -1` | 132 |  |
| `RigSpace AimSpace = RigSpace.World` | 133 |  |
| `Vector3 AimAxis = Vector3.UnitX` | 134 |  |
| `bool MaintainPosition = true` | 135 |  |
| `override string TypeName` | 137 |  |
| `override void Apply(RigSolveContext ctx)` | 139 |  |

#### `YamaEngine.Animation.ControlRig.TransformConstraint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:161`
- 继承/泛型尾缀：`: RigConstraint`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation.ControlRig`
- 源码注释摘要：summary>变换约束：匹配另一元素的变换（按通道 + 权重）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SourceElement = -1` | 163 |  |
| `RigSpace SourceSpace = RigSpace.Parent` | 164 |  |
| `bool MatchTranslation = true` | 165 |  |
| `bool MatchRotation = true` | 166 |  |
| `bool MatchScale = false` | 167 |  |
| `override string TypeName` | 169 |  |
| `override void Apply(RigSolveContext ctx)` | 171 |  |

#### `YamaEngine.Animation.ControlRig.IKConstraint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:186`
- 继承/泛型尾缀：`: RigConstraint`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation.ControlRig`
- 源码注释摘要：summary>IK 约束：末端元素经两骨链解算到目标位置（复用 TwoBoneIKSolverReal）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 TargetPosition` | 189 | summary>目标位置（在 TargetSpace 中）。</summary> |
| `RigSpace TargetSpace = RigSpace.World` | 190 |  |
| `int PoleTarget = -1` | 192 | summary>极向目标元素（弯曲方向）；-1 时用原始中间关节方向。</summary> |
| `override string TypeName` | 194 |  |
| `override void Apply(RigSolveContext ctx)` | 196 |  |

#### `YamaEngine.Animation.ControlRig.RigSpaceUtil`

- 类别：`public static class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:234`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation.ControlRig`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RigTransform ToWorld(RigTransform t, RigSpace space, RigTransform parentGlobal)` | 237 | summary>把局部/父/世界空间变换转为世界空间。</summary> |
| `static Vector3 ToWorldPosition(Vector3 p, RigSpace space, RigTransform parentGlobal)` | 257 | summary>把位置从指定空间转换到世界。</summary> |
| `static RigTransform ToLocal(RigTransform world, RigTransform parentGlobal)` | 264 | summary>把世界变换转到父局部空间。</summary> |

#### `YamaEngine.Animation.ControlRig.RigHierarchy`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:283`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation.ControlRig`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<RigElement> Elements` | 287 |  |
| `int AddElement(RigElement element)` | 289 |  |
| `int FindElement(string name)` | 295 |  |
| `RigElement? GetElement(string name)` | 302 |  |
| `int GetParentIndex(int index)` | 308 |  |
| `void ComputeGlobals(IReadOnlyList<RigTransform> locals, List<RigTransform> globals)` | 315 | summary> |
| `void Propagate(int index, IReadOnlyList<RigTransform> locals, List<RigTransform> globals)` | 331 | summary>从第 index 个元素开始前向传播子树（用于约束修正后重算）。</summary> |

#### `YamaEngine.Animation.ControlRig.ControlRigEvaluator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:360`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation.ControlRig`
- 源码注释摘要：summary> / Control Rig 求值管线。把控制输入 + 约束应用到骨骼姿态。 / 流程：基线局部 → 全局 → 逐约束修正（父先子）→ 传播 → 骨骼写回。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ControlRigEvaluator(ControlRigAsset asset)` | 366 |  |
| `RigHierarchy Hierarchy` | 372 |  |
| `void Evaluate(ControlRigAsset asset, YamaEngine.Skinning.Skeleton skeleton, YamaEngine.Skinning.SkeletonPose pose,` | 378 | summary> |
| `void WriteToPose(YamaEngine.Skinning.Skeleton skeleton, YamaEngine.Skinning.SkeletonPose pose)` | 451 | summary>把元素全局变换写回骨骼姿态（元素名 == 骨骼名时）。</summary> |
| `RigTransform GetGlobal(int index)` | 473 | summary>便捷：返回某元素的全局变换。</summary> |

### 源文件 `YamaEngine/Animation/ControlRig/ControlRigCore.cs`

该文件 375 行；下列 12 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `System.Text.Json`, `System.Text.Json.Serialization`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.ControlRig.RigValueType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigCore.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation.ControlRig`

#### `YamaEngine.Animation.ControlRig.RigValue`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigCore.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Animation.ControlRig`
- 源码注释摘要：summary>引脚上流动的值。重量级实时求值场景里节点数有限，装箱开销可忽略。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RigValueType Type` | 30 |  |
| `object? Data` | 31 |  |
| `static RigValue Transform(RigTransform t)` | 33 |  |
| `static RigValue Vector3(System.Numerics.Vector3 v)` | 34 |  |
| `static RigValue Float(float f)` | 35 |  |
| `static RigValue Int(int i)` | 36 |  |
| `static RigValue Bool(bool b)` | 37 |  |
| `static RigValue String(string s)` | 38 |  |
| `static RigValue Quaternion(System.Numerics.Quaternion q)` | 39 |  |
| `static RigValue BoneIndex(int i)` | 40 |  |
| `RigTransform AsTransform()` | 42 |  |
| `System.Numerics.Vector3 AsVector3()` | 48 |  |
| `float AsFloat()` | 55 |  |
| `int AsInt()` | 63 |  |
| `bool AsBool()` | 64 |  |
| `string AsString()` | 65 |  |
| `System.Numerics.Quaternion AsQuaternion()` | 66 |  |
| `int AsBoneIndex()` | 72 |  |

#### `YamaEngine.Animation.ControlRig.RigTransform`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigCore.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation.ControlRig`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Translation` | 81 |  |
| `Quaternion Rotation` | 82 |  |
| `Vector3 Scale` | 83 |  |
| `static readonly RigTransform Identity = new()` | 85 |  |
| `RigTransform(Vector3 translation, Quaternion rotation, Vector3 scale)` | 92 |  |
| `Matrix4x4 ToMatrix()` | 97 |  |
| `static RigTransform FromMatrix(Matrix4x4 m)` | 100 |  |
| `RigTransform Inverse()` | 106 |  |

#### `YamaEngine.Animation.ControlRig.RigElementType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigCore.cs:117`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation.ControlRig`

#### `YamaEngine.Animation.ControlRig.RigElement`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigCore.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation.ControlRig`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 121 |  |
| `RigElementType Type = RigElementType.Null` | 122 |  |
| `int ParentIndex = -1` | 124 | summary>在元素空间中的父级索引（控制/空对象可挂到骨骼或另一控制下）。</summary> |
| `RigTransform InitialTransform = RigTransform.Identity` | 125 |  |

#### `YamaEngine.Animation.ControlRig.ControlRigControl`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigCore.cs:129`
- 继承/泛型尾缀：`: RigElement`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation.ControlRig`
- 源码注释摘要：summary>可被外部驱动的可编辑控制点（对标 UE5 ControlRig Control）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RigTransform Current = RigTransform.Identity` | 132 | summary>运行时当前值（由动画/图内 SetControlValue / 外部 SetControl 更新）。</summary> |
| `ControlRigControl()` | 134 |  |
| `void Reset()` | 136 |  |

#### `YamaEngine.Animation.ControlRig.RigCurve`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigCore.cs:140`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation.ControlRig`
- 源码注释摘要：summary>标量曲线，按时间采样（对标 UE5 Rig Curve，用于程序化驱动控制）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 142 |  |
| `float[] Times = Array.Empty<float>()` | 143 |  |
| `float[] Values = Array.Empty<float>()` | 144 |  |
| `float Sample(float t)` | 146 |  |

#### `YamaEngine.Animation.ControlRig.RigPortSpec`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigCore.cs:168`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation.ControlRig`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 170 |  |
| `RigValueType Type = RigValueType.Transform` | 171 |  |
| `RigValue? Default` | 173 | summary>未连接时的默认值。</summary> |
| `string? ConnectedFromNode` | 175 | summary>数据连接来源（上游节点 id 与输出端口名）。</summary> |
| `string? ConnectedFromPort` | 176 |  |

#### `YamaEngine.Animation.ControlRig.RigNodeData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigCore.cs:179`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Animation.ControlRig`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id = Guid.NewGuid().ToString("N")[..8]` | 181 |  |
| `string TypeName = ""` | 183 | summary>节点类型标识（工厂据此实例化对应运行时节点）。</summary> |
| `string Title = ""` | 184 |  |
| `Dictionary<string, RigValue> Params = new()` | 186 | summary>节点配置参数（骨骼名、权重、轴等），以 RigValue 承载保证可序列化。</summary> |
| `List<RigPortSpec> Inputs = new()` | 187 |  |
| `List<RigPortSpec> Outputs = new()` | 188 |  |
| `string? ExecuteNext` | 190 | summary>执行链后继（顺序节点用；纯数据节点为 null，由数据依赖按需拉取）。</summary> |
| `string ParamStr(string n, string d = "")` | 192 |  |
| `float ParamF(string n, float d = 0)` | 193 |  |
| `int ParamI(string n, int d = 0)` | 194 |  |
| `bool ParamB(string n, bool d = false)` | 195 |  |
| `RigPortSpec In(string name, RigValueType type, RigValue? def = null)` | 197 |  |
| `RigPortSpec Out(string name, RigValueType type)` | 199 |  |

#### `YamaEngine.Animation.ControlRig.ControlRigAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigCore.cs:207`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation.ControlRig`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "ControlRig"` | 209 |  |
| `List<RigElement> Elements = new()` | 210 |  |
| `List<RigCurve> Curves = new()` | 211 |  |
| `List<RigNodeData> Nodes = new()` | 212 |  |
| `string EntryNodeId = ""` | 213 |  |
| `List<RigConstraint> Constraints = new()` | 215 | summary>约束系统（Parent / Aim / IK / Transform），按元素顺序应用。</summary> |
| `ControlRigControl? FindControl(string name)` | 217 |  |
| `RigCurve? FindCurve(string name)` | 224 |  |
| `void Save(string path)` | 238 |  |
| `static ControlRigAsset Load(string path)` | 244 |  |

#### `YamaEngine.Animation.ControlRig.RigValueConverter`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigCore.cs:258`
- 继承/泛型尾缀：`: JsonConverter<RigValue>`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Animation.ControlRig`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override RigValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)` | 260 |  |
| `override void Write(Utf8JsonWriter writer, RigValue value, JsonSerializerOptions options)` | 289 |  |

#### `YamaEngine.Animation.ControlRig.RigMath`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Animation/ControlRig/ControlRigCore.cs:309`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation.ControlRig`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Matrix4x4 LocalMatrix(Skeleton sk, SkeletonPose pose, int idx)` | 311 |  |
| `static Matrix4x4 WorldMatrix(Skeleton sk, SkeletonPose pose, int idx)` | 320 |  |
| `static RigTransform WorldTransform(Skeleton sk, SkeletonPose pose, int idx)` | 328 |  |
| `static void SetWorldTransform(Skeleton sk, SkeletonPose pose, int idx, RigTransform world)` | 332 | summary>将一个骨骼的世界变换设为指定值（推导局部变换写回姿态）。</summary> |
| `static void SetWorldRotation(Skeleton sk, SkeletonPose pose, int idx, Quaternion worldRot)` | 352 | summary>仅设置骨骼世界旋转，保持世界位置与缩放不变。</summary> |
| `static Quaternion RotationFromTo(Vector3 from, Vector3 to)` | 359 | summary>最短弧旋转：将方向 from 对齐到 to。</summary> |

### 源文件 `YamaEngine/Animation/EcsAnimationBridge.cs`

该文件 417 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.ECS`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.EcsAnimationBridge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/EcsAnimationBridge.cs:31`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / ECS 动画系统桥接器。将 ECS 实体上的 <see cref="AnimatorComponent"/> 驱动为实际的骨骼动画， / 结果矩阵写回组件供渲染器使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<int, string>? OnAnimationError` | 48 | summary>动画采样异常事件。</summary> |
| `EcsAnimationBridge(EntityComponentSystem ecs, AssetDatabase? assetDb = null)` | 54 |  |
| `void Dispose()` | 60 |  |
| `void Update(float deltaTime)` | 75 | summary> |
| `void UpdateStateMachines(float deltaTime)` | 170 | summary> |
| `void RegisterSkeleton(Guid id, Skeleton skeleton)` | 312 | summary>注册运行时骨骼资源 (供 SkeletonId 解析)。</summary> |
| `void RegisterClip(Guid id, AnimationClip clip)` | 319 | summary>注册运行时动画剪辑资源 (供 AnimationClipId / 蓝图剪辑解析)。</summary> |
| `void RegisterBlueprint(AnimationBlueprintAsset asset)` | 326 | summary>注册动画蓝图资产 (供 AnimationBlueprintId 解析为 AnimatorController)。</summary> |
| `void ClearRuntimeAssets()` | 333 | summary>清空全部运行时资产缓存。</summary> |
| `void Play(int entityId, string stateName)` | 345 | summary>为指定实体播放动画状态。</summary> |
| `void Pause(int entityId)` | 355 | summary>暂停指定实体的动画。</summary> |
| `void SetTime(int entityId, float time)` | 364 | summary>设置播放时间。</summary> |
| `void SetFloat(int entityId, string name, float value)` | 376 | summary>设置动画参数（Float）。</summary> |
| `void SetBool(int entityId, string name, bool value)` | 386 | summary>设置动画参数（Bool）。</summary> |
| `void SetTrigger(int entityId, string name)` | 396 | summary>触发器参数。</summary> |
| `void ClearEntityCache(int entityId)` | 406 | summary>清理指定实体的动画缓存。</summary> |
| `Animator? GetAnimator(int entityId)` | 412 | summary>获取指定实体当前使用的运行时 Animator (如尚未创建返回 null)。</summary> |

### 源文件 `YamaEngine/Animation/FootIKSystem.cs`

该文件 656 行；下列 10 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.FootIK.GroundProbeResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/FootIKSystem.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation.FootIK`
- 源码注释摘要：summary>地面探测结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Hit` | 34 | summary>是否命中地面。</summary> |
| `Vector3 Point` | 36 | summary>命中点世界坐标。</summary> |
| `Vector3 Normal` | 38 | summary>命中点法线（朝上）。</summary> |
| `float Distance` | 40 | summary>射线行进距离。</summary> |
| `static GroundProbeResult Miss` | 42 |  |

#### `YamaEngine.Animation.FootIK.IGroundProbe`

- 类别：`public interface`
- 声明位置：`YamaEngine/Animation/FootIKSystem.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation.FootIK`
- 源码注释摘要：summary> / 地面探测接口。由物理系统或自定义逻辑实现，供 FootIKSolver 进行射线检测。 / /summary>

#### `YamaEngine.Animation.FootIK.FlatGroundProbe`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/FootIKSystem.cs:61`
- 继承/泛型尾缀：`: IGroundProbe`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation.FootIK`
- 源码注释摘要：summary> / 平地探测：在固定高度 y=GroundHeight 的水平面上检测，法线恒为上方向。 / 用于无物理场景下的测试与占位。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float GroundHeight` | 63 |  |
| `Vector3 Up` | 64 |  |
| `bool IsValid` | 65 |  |
| `GroundProbeResult Trace(Vector3 origin, Vector3 direction, float maxDistance)` | 67 |  |

#### `YamaEngine.Animation.FootIK.FuncGroundProbe`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/FootIKSystem.cs:85`
- 继承/泛型尾缀：`: IGroundProbe`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation.FootIK`
- 源码注释摘要：summary>基于委托的地面探测：将 Trace 转发给外部函数（接入真实物理）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsValid` | 88 |  |
| `FuncGroundProbe(Func<Vector3, Vector3, float, GroundProbeResult> trace)` | 90 |  |
| `GroundProbeResult Trace(Vector3 origin, Vector3 direction, float maxDistance)` | 95 |  |

#### `YamaEngine.Animation.FootIK.FootRigMath`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Animation/FootIKSystem.cs:103`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation.FootIK`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 GetWorldPosition(Matrix4x4[] world, int index)` | 105 |  |
| `static Quaternion GetWorldRotation(Skeleton skeleton, SkeletonPose pose, int index)` | 109 | summary>骨骼世界旋转（沿父链组合局部旋转：world = parent * local）。</summary> |
| `static void SetWorldRotation(Skeleton skeleton, SkeletonPose pose, int index, Quaternion worldRot)` | 122 | summary>设置骨骼局部旋转使其世界旋转等于 worldRot。</summary> |
| `static Quaternion RotationFromTo(Vector3 from, Vector3 to)` | 132 | summary>最短弧旋转：把方向 from 映射到 to。</summary> |

#### `YamaEngine.Animation.FootIK.TwoBoneIK`

- 类别：`public static class`
- 声明位置：`YamaEngine/Animation/FootIKSystem.cs:159`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Animation.FootIK`
- 源码注释摘要：summary> / 两骨骼 IK 求解参数与结果。求解 root(大腿)-mid(小腿)-tip(脚) 三骨链， / 使 tip 到达目标位置，并可选对齐目标朝向。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Solve(` | 175 | summary> |

#### `YamaEngine.Animation.FootIK.FootIKLegSetup`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/FootIKSystem.cs:262`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation.FootIK`
- 源码注释摘要：summary>一条腿的骨骼索引配置（大腿-小腿-脚，可选脚趾）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ThighIndex` | 264 |  |
| `int CalfIndex` | 265 |  |
| `int FootIndex` | 266 |  |
| `int ToeIndex` | 267 |  |
| `bool IsValid` | 268 |  |

#### `YamaEngine.Animation.FootIK.FootIKLeg`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/FootIKSystem.cs:272`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation.FootIK`
- 源码注释摘要：summary>单条腿的运行期 IK 状态（含平滑量）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FootIKLegSetup Setup` | 275 | summary>骨骼配置。</summary> |
| `float TargetWeight` | 278 | summary>目标 IK 权重（由外部运动逻辑设置，如站立/行走=1，腾空=0）。</summary> |
| `float CurrentWeight` | 281 | summary>当前平滑后的 IK 权重。</summary> |
| `Vector3 SmoothedFootPosition` | 284 | summary>平滑后的脚部目标位置（世界）。</summary> |
| `Vector3 SmoothedNormal` | 287 | summary>平滑后的地面法线。</summary> |
| `bool Initialized` | 290 | summary>是否已初始化（首帧直接捕捉目标值）。</summary> |
| `bool Grounded` | 293 | summary>上一帧是否触地。</summary> |
| `float KneeForwardBias` | 296 | summary>膝部弯曲方向提示偏移（沿上方向上偏移，使膝盖向前弯）。</summary> |
| `float FootOffset` | 299 | summary>该腿的脚部偏移（沿上方向，高于地面的距离）。</summary> |

#### `YamaEngine.Animation.FootIK.FootIKWeightCurve`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/FootIKSystem.cs:307`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation.FootIK`
- 源码注释摘要：summary>按移动速度映射脚部 IK 目标权重的曲线（线性键）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void AddKey(float speed, float weight)` | 311 |  |
| `float Evaluate(float speed)` | 317 |  |
| `static FootIKWeightCurve DefaultLocomotion()` | 335 | summary>默认曲线：静止=1，行走=1，奔跑=0.4。</summary> |

#### `YamaEngine.Animation.FootIK.FootIKSolver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/FootIKSystem.cs:354`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Animation.FootIK`
- 源码注释摘要：summary> / 脚部 IK 求解器。对一组腿执行地面追踪 + 两骨骼 IK + 脚部法线对齐， / 并在站立/行走/腾空之间平滑过渡 IK 权重，必要时下沉髋部以使脚部贴合地面。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<FootIKLeg> Legs` | 357 | summary>腿部列表（通常左、右各一条）。</summary> |
| `IGroundProbe? GroundProbe` | 360 | summary>地面探测器。</summary> |
| `Vector3 UpVector` | 363 | summary>全局上方向（默认 +Y）。</summary> |
| `float ProbeStartHeight` | 366 | summary>射线起始高于脚部的距离。</summary> |
| `float ProbeDistance` | 369 | summary>射线最大长度。</summary> |
| `float FootOffset` | 372 | summary>默认脚部离地偏移（沿上方向）。</summary> |
| `float TotalWeight` | 375 | summary>全局 IK 权重。</summary> |
| `float WeightLerpSpeed` | 378 | summary>权重平滑速率（越大越快，1/秒量级）。</summary> |
| `float PositionLerpSpeed` | 381 | summary>位置平滑速率。</summary> |
| `float NormalLerpSpeed` | 384 | summary>法线平滑速率。</summary> |
| `bool AlignFootToNormal` | 387 | summary>是否按地面法线对齐脚部（保留航向）。</summary> |
| `bool MaintainFootRotation` | 390 | summary>反向 IK：为 true 时脚部朝向保持不变，仅弯曲腿骨。</summary> |
| `Vector3 FootForwardAxis` | 393 | summary>脚部“前方”轴（用于提取航向），默认 +Z。</summary> |
| `bool EnableHipAdjustment` | 396 | summary>是否启用髋部下沉补偿。</summary> |
| `int HipBoneIndex` | 399 | summary>髋部骨骼索引（默认 0）。</summary> |
| `float HipAdjustWeight` | 402 | summary>髋部下沉权重。</summary> |
| `float HipLerpSpeed` | 405 | summary>髋部下沉平滑速率。</summary> |
| `FootIKWeightCurve? WeightCurve` | 408 | summary>按速度映射目标权重的曲线（可选）。</summary> |
| `FootIKSolver()` | 412 |  |
| `FootIKLeg AddLeg(FootIKLegSetup setup)` | 415 | summary>添加一条腿。</summary> |
| `void SetLocomotion(float speed, bool grounded)` | 425 | summary>设置移动状态，自动更新各腿目标权重。</summary> |
| `void Solve(Skeleton skeleton, SkeletonPose pose, float deltaTime)` | 441 | summary> |

### 源文件 `YamaEngine/Animation/FullBodyIK.cs`

该文件 378 行；下列 9 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Animation.FullBodyIKSystem.FullBodyIKChain`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/FullBodyIK.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation.FullBodyIKSystem`
- 源码注释摘要：summary>一条 IK 链：根→末端骨骼索引序列 + 端到端目标 + 优先级。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int[] BoneIndices = Array.Empty<int>()` | 26 | summary>链上骨骼索引（根→末端）。</summary> |
| `Vector3 TargetPosition` | 28 | summary>世界空间端到端目标。</summary> |
| `Vector3 PoleVector = Vector3.Zero` | 30 | summary>弯曲/极向偏好（世界空间，可选）。</summary> |
| `float Weight = 1f` | 32 | summary>混合权重 [0..1]。</summary> |
| `int Priority = 0` | 34 | summary>优先级（低先解，高后解覆盖）。</summary> |
| `int Iterations = 8` | 36 | summary>FABRIK 迭代次数。</summary> |
| `bool IsValid` | 38 |  |

#### `YamaEngine.Animation.FullBodyIKSystem.FullBodyIKSolver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/FullBodyIK.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation.FullBodyIKSystem`
- 源码注释摘要：summary> / Full Body IK 求解器：多链 FABRIK，按优先级迭代，逐链解算后写回骨骼局部旋转。 / 复用 Skinning.Skeleton/SkeletonPose。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<FullBodyIKChain> Chains` | 47 |  |
| `int MaxPasses = 4` | 49 | summary>全局迭代次数（跨链收敛）。</summary> |
| `float Damping = 0.001f` | 50 |  |
| `void Solve(YamaEngine.Skinning.Skeleton skeleton, YamaEngine.Skinning.SkeletonPose pose, float deltaTime)` | 56 | summary>求解并把结果写入 pose（骨骼局部旋转）。</summary> |

#### `YamaEngine.Animation.FullBodyIKSystem.FootLockKey`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/FullBodyIK.cs:155`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation.FullBodyIKSystem`
- 源码注释摘要：summary>脚部锁定关键帧：时间点 + 是否锁定。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 157 |  |
| `bool Locked` | 158 |  |
| `FootLockKey()` | 159 |  |
| `FootLockKey(float time, bool locked)` | 160 |  |

#### `YamaEngine.Animation.FullBodyIKSystem.FootLockTrack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/FullBodyIK.cs:164`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation.FullBodyIKSystem`
- 源码注释摘要：summary>单只脚的锁定轨道。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FootBoneIndex = -1` | 166 |  |
| `int ThighIndex = -1` | 168 | summary>大腿-小腿-脚链（用于锁定期间保持位置）。</summary> |
| `int CalfIndex = -1` | 169 |  |
| `List<FootLockKey> Keys = new()` | 170 |  |
| `Vector3 LockedWorldPosition` | 172 | summary>锁定时的世界位置（由系统在锁定时捕获）。</summary> |
| `bool IsLockedAt(float time)` | 173 |  |
| `bool HasKeys` | 185 |  |

#### `YamaEngine.Animation.FullBodyIKSystem.FootLockSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/FullBodyIK.cs:191`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation.FullBodyIKSystem`
- 源码注释摘要：summary> / 脚部锁定系统：在锁定区间内保持脚部骨骼的世界位置不变（用腿链两骨 IK 达位）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<FootLockTrack> Tracks` | 193 |  |
| `float Weight = 1f` | 195 | summary>IK 权重（锁定强度）。</summary> |
| `int Iterations = 16` | 197 | summary>每次求解的 FABRIK 迭代次数。</summary> |
| `void Solve(YamaEngine.Skinning.Skeleton skeleton, YamaEngine.Skinning.SkeletonPose pose, float animTime)` | 202 | summary>求解。animTime 为动画时间，用于查询锁定区间。</summary> |

#### `YamaEngine.Animation.FullBodyIKSystem.FootPlacementState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/FullBodyIK.cs:238`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation.FullBodyIKSystem`
- 源码注释摘要：summary>单只脚的放置状态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FootBoneIndex = -1` | 240 |  |
| `Vector3 HomePosition;       // 绑定/原位` | 241 |  |
| `Vector3 CurrentTarget;      // 当前目标点` | 242 |  |
| `Vector3 PreviousTarget;     // 上一目标点` | 243 |  |
| `bool Placed;                // 本步已放置` | 244 |  |
| `float Phase;                // 步态相位 [0..1]` | 245 |  |

#### `YamaEngine.Animation.FullBodyIKSystem.FootPlacementSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/FullBodyIK.cs:252`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation.FullBodyIKSystem`
- 源码注释摘要：summary> / 程序化脚部放置：按步频/步幅/周期生成交替脚部目标点（相对根运动）。 / 用于无动画数据时的步态驱动，或作为 IK 目标来源。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<FootPlacementState> Feet` | 254 |  |
| `float StepFrequency = 2f` | 256 | summary>步频（步/秒，每只脚）。</summary> |
| `float StepLength = 0.6f` | 258 | summary>步幅（米）。</summary> |
| `float LiftHeight = 0.1f` | 260 | summary>脚部抬升高度。</summary> |
| `float StanceWidth = 0.2f` | 262 | summary>侧向间距（双足分开）。</summary> |
| `Vector3 Up = Vector3.UnitY` | 263 |  |
| `Vector3 Forward = Vector3.UnitZ` | 264 |  |
| `FootPlacementState AddFoot(int footBoneIndex, Vector3 homePosition)` | 270 | summary>添加一只脚（footBoneIndex + 原位）。</summary> |
| `void Update(float deltaTime, Vector3 rootWorldPosition)` | 278 | summary>推进步态并更新每只脚的目标点。deltaTime 秒。</summary> |
| `float GetPhase(int footIndex)` | 306 | summary>当前某只脚的步态相位（供动画同步）。</summary> |

#### `YamaEngine.Animation.FullBodyIKSystem.TwoBoneIK`

- 类别：`public static class`
- 声明位置：`YamaEngine/Animation/FullBodyIK.cs:310`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Animation.FullBodyIKSystem`
- 源码注释摘要：summary>复用 FootIKSystem 的两骨 IK 解算（纯几何，返回关节位置）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3[] Solve(Vector3 rootPos, Vector3 midPos, Vector3 endPos, Vector3 target, Vector3 poleTarget)` | 312 |  |

#### `YamaEngine.Animation.FullBodyIKSystem.IKMath`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Animation/FullBodyIK.cs:354`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Animation.FullBodyIKSystem`
- 源码注释摘要：summary>共享 IK 数学工具（矩阵旋转提取 + 方向间旋转）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Quaternion ExtractRotation(Matrix4x4 m)` | 356 |  |
| `static Quaternion RotationFromTo(Vector3 from, Vector3 to)` | 362 |  |

### 源文件 `YamaEngine/Animation/IKSolverReal.cs`

该文件 1238 行；下列 8 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Animation.IKResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/IKSolverReal.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Result of an IK solve: the solved chain positions, whether the target / was reached within tolerance, and the number of iterations used.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3[] Positions` | 28 |  |
| `bool Converged` | 29 |  |
| `int Iterations` | 30 |  |
| `float FinalError` | 31 |  |
| `IKResult(Vector3[] positions, bool converged, int iterations, float error)` | 33 |  |

#### `YamaEngine.Animation.TwoBoneIKSolverReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/IKSolverReal.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Analytic two-bone IK solver. Given a root joint (e.g. shoulder), a mid / joint (e.g. elbow), and an end effector (e.g. hand), computes new

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int RootBoneIndex` | 62 | summary>Index of the root bone (e.g. upper arm).</summary> |
| `int MidBoneIndex` | 64 | summary>Index of the mid bone (e.g. forearm).</summary> |
| `int EndBoneIndex` | 66 | summary>Index of the end-effector bone (e.g. hand).</summary> |
| `Vector3 PoleTarget` | 69 | summary>Pole vector target (bend direction). The mid joint bends towards this.</summary> |
| `float Weight` | 72 | summary>Blend weight [0..1] of the IK correction.</summary> |
| `static Vector3[] Solve(` | 86 | summary> |
| `void Solve(SkeletonPose pose, Vector3 target, Matrix4x4 componentTransform)` | 168 | summary> |

#### `YamaEngine.Animation.LookAtIKSolver`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/IKSolverReal.cs:279`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Look-at IK solver. Rotates a chain of bones so that the final bone's / forward direction points toward the target. Each bone's rotation is

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<int> Chain` | 282 | summary>Chain of bone indices from root to tip (e.g. spine bones).</summary> |
| `Vector3 Target` | 285 | summary>Target position in world space.</summary> |
| `Vector3 ForwardAxis` | 288 | summary>Forward axis of the end bone (local space). Default is +Z.</summary> |
| `float MaxAnglePerBone` | 291 | summary>Maximum rotation angle per bone (radians).</summary> |
| `float Weight` | 294 | summary>Blend weight [0..1].</summary> |
| `bool UseComponentSpace` | 297 | summary>Chain space: World or Component.</summary> |
| `void Solve(SkeletonPose pose, Matrix4x4 componentTransform)` | 306 | summary> |

#### `YamaEngine.Animation.FABRIKSolverReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/IKSolverReal.cs:401`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / FABRIK (Forward And Backward Reaching Inverse Kinematics) solver. / Algorithm:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<int> Chain` | 404 | summary>Chain of bone indices from root to end effector.</summary> |
| `Vector3 Target` | 407 | summary>Target position for the end effector.</summary> |
| `List<Vector3> PoleTargets` | 410 | summary>Pole targets for each chain segment (optional, can be null).</summary> |
| `int MaxIterations` | 413 | summary>Maximum number of iterations.</summary> |
| `float Tolerance` | 416 | summary>Convergence tolerance (distance from target).</summary> |
| `float Weight` | 419 | summary>Blend weight [0..1].</summary> |
| `static IKResult Solve(` | 431 | summary> |
| `void Solve(SkeletonPose pose, Matrix4x4 componentTransform)` | 521 | summary> |

#### `YamaEngine.Animation.CCDIKSolverReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/IKSolverReal.cs:671`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / CCD (Cyclic Coordinate Descent) IK solver. / Algorithm:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<int> Chain` | 674 | summary>Chain of bone indices from root to end effector.</summary> |
| `Vector3 Target` | 677 | summary>Target position.</summary> |
| `int MaxIterations` | 680 | summary>Maximum iterations.</summary> |
| `float Tolerance` | 683 | summary>Convergence tolerance.</summary> |
| `float MaxAngleChange` | 686 | summary>Maximum angle change per joint per iteration (radians). 0 = unlimited.</summary> |
| `float Weight` | 689 | summary>Blend weight.</summary> |
| `static IKResult Solve(` | 696 | summary> |
| `void Solve(SkeletonPose pose, Matrix4x4 componentTransform)` | 768 | summary>Solve CCD and apply to a SkeletonPose.</summary> |

#### `YamaEngine.Animation.LimbIKSolver`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/IKSolverReal.cs:841`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Limb IK solver: combines two-bone IK for the knee/elbow with a foot/hand / rotation correction that aligns the end effector to a desired orientation.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int RootBoneIndex` | 844 | summary>Root bone (hip or shoulder).</summary> |
| `int MidBoneIndex` | 846 | summary>Mid bone (knee or elbow).</summary> |
| `int EndBoneIndex` | 848 | summary>End bone (ankle or wrist).</summary> |
| `Vector3 TargetPosition` | 851 | summary>IK target position for the end effector.</summary> |
| `Quaternion TargetRotation` | 853 | summary>Desired rotation for the end effector (foot/hand orientation).</summary> |
| `Vector3 PoleTarget` | 856 | summary>Pole vector target for bend direction.</summary> |
| `float PositionWeight` | 859 | summary>Blend weight for position IK.</summary> |
| `float RotationWeight` | 861 | summary>Blend weight for rotation correction.</summary> |
| `void Solve(SkeletonPose pose, Matrix4x4 componentTransform)` | 866 | summary>Solve limb IK and apply to the pose.</summary> |

#### `YamaEngine.Animation.SpringIKSolver`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/IKSolverReal.cs:927`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Spring IK solver. Models each bone segment as a spring-damper system. / The end effector is pulled towards the target by a spring force, and

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<int> Chain` | 930 | summary>Chain of bone indices from root to end effector.</summary> |
| `Vector3 Target` | 933 | summary>Target position for the end effector.</summary> |
| `float Stiffness` | 936 | summary>Spring stiffness (force per unit distance).</summary> |
| `float Damping` | 939 | summary>Damping coefficient (resistance to motion).</summary> |
| `int Substeps` | 942 | summary>Number of simulation substeps per solve.</summary> |
| `float Dt` | 945 | summary>Simulation timestep.</summary> |
| `int MaxConstraintIterations` | 948 | summary>Maximum iterations for constraint satisfaction.</summary> |
| `float Weight` | 951 | summary>Blend weight.</summary> |
| `static IKResult Solve(` | 962 | summary> |
| `void Solve(SkeletonPose pose, Matrix4x4 componentTransform)` | 1060 | summary>Solve spring IK and apply to a SkeletonPose.</summary> |
| `void Reset()` | 1131 | summary>Reset the solver's internal velocity state.</summary> |

#### `YamaEngine.Animation.IKSolverUtilities`

- 类别：`public static class`
- 声明位置：`YamaEngine/Animation/IKSolverReal.cs:1145`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Utility functions shared across IK solvers. / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Quaternion AlignDirections(Vector3 from, Vector3 to)` | 1153 |  |
| `static Vector3 ClampToReachable(` | 1195 |  |
| `static Quaternion WorldToLocal(Quaternion worldRot, Quaternion parentWorldRot)` | 1223 |  |
| `static Quaternion LocalToWorld(Quaternion localRot, Quaternion parentWorldRot)` | 1233 |  |

### 源文件 `YamaEngine/Animation/IKSolverSystem.cs`

该文件 1481 行；下列 15 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Animation.IKSolverType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/IKSolverSystem.cs:37`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / IK 解算器类型。标识不同的 IK 算法，用于在 IK 管线中按需切换解算器。 / /summary>

#### `YamaEngine.Animation.IKJoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/IKSolverSystem.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / IK 关节。存储单个关节的位置、旋转和约束信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 73 | summary>关节世界空间位置。</summary> |
| `Quaternion Rotation` | 76 | summary>关节世界空间旋转。</summary> |
| `float BoneLength` | 79 | summary>到父关节的骨骼长度（不变量）。</summary> |
| `Vector3 MinRotation` | 82 | summary>最小旋转限制（度）。</summary> |
| `Vector3 MaxRotation` | 85 | summary>最大旋转限制（度）。</summary> |
| `bool Locked` | 88 | summary>是否锁定该关节（锁定后IK不修改其位置/旋转）。</summary> |
| `float Weight` | 91 | summary>关节权重（0~1，用于混合IK效果）。</summary> |
| `IKJoint(Vector3 position, Quaternion rotation, float boneLength)` | 93 |  |

#### `YamaEngine.Animation.IKJointChain`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/IKSolverSystem.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / IK 链 —— 一组有序的关节，从根到末端效应器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<IKJoint> Joints` | 111 | summary>关节列表（索引0=根关节，末尾=末端效应器）。</summary> |
| `int Count` | 114 | summary>关节数量。</summary> |
| `float TotalLength` | 117 | summary>链总长度。</summary> |
| `IKJointChain()` | 119 |  |
| `IKJointChain(int capacity)` | 121 |  |
| `void AddJoint(IKJoint joint)` | 128 | summary>添加关节并更新链总长度。</summary> |
| `void SetJoint(int index, IKJoint joint)` | 135 | summary>设置指定索引的关节。</summary> |
| `Vector3 RootPosition` | 142 | summary>获取根关节位置。</summary> |
| `Vector3 EndEffectorPosition` | 145 | summary>获取末端效应器位置。</summary> |
| `void RecomputeLength()` | 148 | summary>重新计算链总长度。</summary> |
| `IKJointChain Clone()` | 160 | summary>创建深拷贝。</summary> |

#### `YamaEngine.Animation.IKSolveResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/IKSolverSystem.cs:172`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / IK 解算结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IKJointChain Chain` | 175 | summary>解算后的关节链。</summary> |
| `float FinalError` | 178 | summary>末端效应器与目标的最终误差。</summary> |
| `bool Converged` | 181 | summary>是否在容差范围内收敛。</summary> |
| `int IterationsUsed` | 184 | summary>实际使用的迭代次数。</summary> |
| `IKSolveResult(IKJointChain chain, float error, bool converged, int iters)` | 186 |  |

#### `YamaEngine.Animation.IKSolver`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Animation/IKSolverSystem.cs:202`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / IK 解算器基类。所有 IK 算法共享的参数和接口。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract IKSolverType SolverType` | 205 | summary>解算器类型。</summary> |
| `int ChainLength` | 208 | summary>骨骼链长度（关节数）。</summary> |
| `int MaxIterations` | 211 | summary>最大迭代次数。</summary> |
| `float Tolerance` | 214 | summary>收敛容差（世界空间单位）。</summary> |
| `float Weight` | 217 | summary>IK 权重（0~1，用于与其他动画混合）。</summary> |
| `bool EnableJointLimits` | 220 | summary>是否启用关节角度限制。</summary> |
| `abstract IKSolveResult Solve(IKJointChain chain, Vector3 target, Vector3? hint = null)` | 229 | summary> |
| `string Name` | 235 | summary>解算器显示名称。</summary> |
| `string Type` | 237 | summary>解算器类型描述文本。</summary> |
| `virtual bool IsValid(Skeleton skeleton)` | 240 | summary>校验该解算器是否可用于指定骨骼。默认视为有效。</summary> |
| `virtual void Solve(Skeleton skeleton, SkeletonPose pose)` | 246 | summary> |

#### `YamaEngine.Animation.TwoBoneIKSolver`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/IKSolverSystem.cs:268`
- 继承/泛型尾缀：`: IKSolver`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 双骨IK解算器。使用余弦定理的解析解法，适用于两段骨骼链（如手臂、腿）。 / 算法步骤：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override IKSolverType SolverType` | 270 |  |
| `Vector3 JointTarget` | 273 | summary>JointTarget —— 肘部/膝盖弯曲方向引导点。</summary> |
| `float UpperBoneLength` | 276 | summary>上段骨骼长度（如大臂/大腿）。</summary> |
| `float LowerBoneLength` | 279 | summary>下段骨骼长度（如前臂/小腿）。</summary> |
| `float StretchFactor` | 282 | summary>目标不可达时的拉伸系数（0=不拉伸，1=完全拉伸到目标）。</summary> |
| `bool MaintainBoneLength` | 285 | summary>是否保持骨骼长度不变（不拉伸）。</summary> |
| `TwoBoneIKSolver()` | 287 |  |
| `TwoBoneIKSolver(float upperLength, float lowerLength)` | 292 |  |
| `override IKSolveResult Solve(IKJointChain chain, Vector3 target, Vector3? hint = null)` | 299 |  |

#### `YamaEngine.Animation.FABRIKSolver`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/IKSolverSystem.cs:409`
- 继承/泛型尾缀：`: IKSolver`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / FABRIK（Forward And Backward Reaching Inverse Kinematics）解算器。 / 适用于任意长度的骨骼链。算法交替执行两个阶段：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override IKSolverType SolverType` | 411 |  |
| `float EndEffectorTolerance` | 420 | summary>末端效应器容差（小于此值认为收敛）。</summary> |
| `bool AllowStretching` | 423 | summary>目标不可达时的行为：true=拉伸到目标，false=向目标方向尽量伸直。</summary> |
| `float MaxStretch` | 426 | summary>拉伸系数（AllowStretching=true时生效）。</summary> |
| `FABRIKSolver(int maxIterations = 10, float tolerance = 0.001f)` | 428 |  |
| `override IKSolveResult Solve(IKJointChain chain, Vector3 target, Vector3? hint = null)` | 447 |  |
| `IKSolveResult SolveMultiTarget(IKJointChain chain, List<(Vector3 Target, float Weight)> targets)` | 538 | summary> |

#### `YamaEngine.Animation.CCDIKSolver`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/IKSolverSystem.cs:600`
- 继承/泛型尾缀：`: IKSolver`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / CCD（Cyclic Coordinate Descent）IK 解算器。 / 算法步骤：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override IKSolverType SolverType` | 602 |  |
| `float DampingFactor` | 605 | summary>每关节旋转速度衰减（越靠近根的关节旋转越小）。</summary> |
| `float MaxAnglePerJoint` | 608 | summary>单关节最大旋转角度（弧度）。</summary> |
| `bool UseAngleLimits` | 611 | summary>角度限制模式。</summary> |
| `CCDIKSolver(int maxIterations = 10, float tolerance = 0.001f)` | 613 |  |
| `override IKSolveResult Solve(IKJointChain chain, Vector3 target, Vector3? hint = null)` | 619 |  |

#### `YamaEngine.Animation.SplineIKSolver`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/IKSolverSystem.cs:734`
- 继承/泛型尾缀：`: IKSolver`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 样条IK解算器。使用 Catmull-Rom 样条曲线拟合控制点， / 骨骼链跟随样条曲线分布。适用于尾巴、触手、链条等柔软结构。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override IKSolverType SolverType` | 736 |  |
| `List<Vector3> ControlPoints` | 739 | summary>控制点列表（世界空间位置）。</summary> |
| `int SplineResolution` | 742 | summary>样条曲线细分精度（每段采样数）。</summary> |
| `float RollAngle` | 745 | summary>滚动（Roll）角度偏移（弧度），控制骨骼沿样条的旋转。</summary> |
| `float Tension` | 748 | summary>曲线张力（Catmull-Rom 参数，0.5=标准Catmull-Rom）。</summary> |
| `bool UseArcLengthParameterization` | 751 | summary>是否重新参数化样条为等弧长。</summary> |
| `int ArcLengthSamples` | 754 | summary>等弧长采样精度。</summary> |
| `SplineIKSolver()` | 756 |  |
| `Vector3 CatmullRomInterpolate(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t, float alpha = 0.5f)` | 765 | summary> |
| `Vector3 SampleSpline(float t)` | 785 | summary> |
| `Vector3 SampleSplineTangent(float t)` | 808 | summary> |
| `override IKSolveResult Solve(IKJointChain chain, Vector3 target, Vector3? hint = null)` | 865 |  |
| `void SetControlPoint(int index, Vector3 position)` | 934 | summary> |
| `void AddControlPoint(Vector3 position)` | 943 | summary> |

#### `YamaEngine.Animation.FullBodyIK`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/IKSolverSystem.cs:963`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 全身IK系统。综合处理双脚锁定、双手目标、躯干平衡、头部追踪的完整IK方案。 / 组成部分：

#### `YamaEngine.Animation.FootIKConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/IKSolverSystem.cs:968`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>脚部IK配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TwoBoneIKSolver Solver` | 971 | summary>IK解算器。</summary> |
| `int HipIndex` | 974 | summary>脚部骨骼链索引（hip -> knee -> ankle）。</summary> |
| `int KneeIndex` | 975 |  |
| `int AnkleIndex` | 976 |  |
| `float GroundOffset` | 979 | summary>地面高度偏移。</summary> |
| `float Weight` | 982 | summary>IK启用权重。</summary> |
| `float MaxAdjustment` | 985 | summary>最大IK调整高度。</summary> |
| `bool EnableFootRotation` | 988 | summary>是否启用脚部旋转IK（脚掌贴合地面坡度）。</summary> |
| `float LiftSmoothSpeed` | 991 | summary>脚部抬起平滑过渡速度。</summary> |
| `float RaycastDistance` | 994 | summary>地面检测射线起点（脚底向下）。</summary> |
| `FootIKConfig(float upperLen, float lowerLen, float groundOffset = 0f)` | 996 |  |

#### `YamaEngine.Animation.HandIKConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/IKSolverSystem.cs:1012`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>手部IK配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TwoBoneIKSolver Solver` | 1015 | summary>IK解算器。</summary> |
| `int ShoulderIndex` | 1018 | summary>手部骨骼链索引（shoulder -> elbow -> wrist）。</summary> |
| `int ElbowIndex` | 1019 |  |
| `int WristIndex` | 1020 |  |
| `float Weight` | 1023 | summary>IK启用权重。</summary> |
| `Vector3 TargetPosition` | 1026 | summary>手部目标位置（世界空间）。</summary> |
| `Quaternion TargetRotation` | 1029 | summary>手部目标旋转（世界空间）。</summary> |
| `bool Enabled` | 1032 | summary>是否启用。</summary> |
| `Vector3 ElbowHint` | 1035 | summary>肘部弯曲方向。</summary> |
| `HandIKConfig(float upperLen, float lowerLen)` | 1037 |  |

#### `YamaEngine.Animation.BodyIKConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/IKSolverSystem.cs:1052`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>躯干IK配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxLeanForward` | 1055 | summary>躯干最大前倾角度（度）。</summary> |
| `float MaxLeanSide` | 1058 | summary>躯干最大侧倾角度（度）。</summary> |
| `float MinCGHeight` | 1061 | summary>重心高度调整范围。</summary> |
| `float MaxCGHeight` | 1064 | summary>重心高度调整范围。</summary> |
| `float AdjustSpeed` | 1067 | summary>躯干调整速度。</summary> |
| `bool Enabled` | 1070 | summary>是否启用。</summary> |
| `BodyIKConfig()` | 1072 |  |

#### `YamaEngine.Animation.HeadLookIKConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/IKSolverSystem.cs:1084`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>头部追踪IK配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int HeadBoneIndex` | 1087 | summary>头部骨骼索引。</summary> |
| `int NeckBoneIndex` | 1090 | summary>颈部骨骼索引。</summary> |
| `Vector3 LookTarget` | 1093 | summary>追踪目标位置。</summary> |
| `float MaxPitchAngle` | 1096 | summary>最大上下旋转角度（度）。</summary> |
| `float MaxYawAngle` | 1099 | summary>最大左右旋转角度（度）。</summary> |
| `float TrackSpeed` | 1102 | summary>追踪速度。</summary> |
| `bool Enabled` | 1105 | summary>是否启用。</summary> |
| `HeadLookIKConfig()` | 1107 |  |
| `FootIKConfig LeftFootIK = new FootIKConfig(0.45f, 0.43f, 0.05f)` | 1122 | summary>左脚IK。</summary> |
| `FootIKConfig RightFootIK = new FootIKConfig(0.45f, 0.43f, 0.05f)` | 1125 | summary>右脚IK。</summary> |
| `HandIKConfig LeftHandIK = new HandIKConfig(0.3f, 0.28f)` | 1128 | summary>左手IK。</summary> |
| `HandIKConfig RightHandIK = new HandIKConfig(0.3f, 0.28f)` | 1131 | summary>右手IK。</summary> |
| `BodyIKConfig BodyIK` | 1134 | summary>躯干IK。</summary> |
| `HeadLookIKConfig HeadLookIK = new HeadLookIKConfig()` | 1137 | summary>头部追踪IK。</summary> |
| `float GlobalWeight` | 1146 | summary>全身IK总权重。</summary> |
| `int Priority` | 1149 | summary>解算优先级（数字越大越优先）。</summary> |
| `void Solve(` | 1166 | summary> |
| `void SetHeadLookTarget(Vector3 target)` | 1393 | summary> |
| `void SetHandTarget(bool isLeft, Vector3 position, Quaternion rotation)` | 1402 | summary> |
| `void ClearHandTarget(bool isLeft)` | 1421 | summary> |

#### `YamaEngine.Animation.MathUtil`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Animation/IKSolverSystem.cs:1435`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / IK系统通用数学工具类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Lerp(float a, float b, float t)` | 1438 | summary>线性插值。</summary> |
| `static Vector3 Lerp(Vector3 a, Vector3 b, float t)` | 1441 | summary>Vector3 线性插值。</summary> |
| `static float AngleDiff(float a, float b)` | 1444 | summary>角度差（归一化到 -PI ~ PI）。</summary> |
| `static float LerpAngle(float a, float b, float t)` | 1453 | summary>角度线性插值（处理环绕）。</summary> |
| `static Quaternion LookAt(Vector3 forward, Vector3 up)` | 1462 | summary> |

### 源文件 `YamaEngine/Animation/MontageNotifySystem.cs`

该文件 295 行；下列 8 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.Montage.AnimNotifyContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/MontageNotifySystem.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation.Montage`
- 源码注释摘要：summary>通知上下文：提供给 Fire/Begin/End 回调。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MontageInstance? Instance` | 31 |  |
| `Skeleton? Skeleton` | 32 |  |
| `float Time` | 33 |  |

#### `YamaEngine.Animation.Montage.AnimNotify`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Animation/MontageNotifySystem.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation.Montage`
- 源码注释摘要：summary>瞬时通知基类（对应 UE UAnimNotify）。触发一次。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 39 |  |
| `float TriggerTime` | 40 |  |
| `virtual void Fire(AnimNotifyContext ctx)` | 44 | summary>触发回调（子类覆写）。</summary> |

#### `YamaEngine.Animation.Montage.AnimNotifyState`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Animation/MontageNotifySystem.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation.Montage`
- 源码注释摘要：summary>持续状态通知基类（对应 UE UAnimNotifyState）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 50 |  |
| `float StartTime` | 51 |  |
| `float EndTime` | 52 |  |
| `virtual void Begin(AnimNotifyContext ctx)` | 56 | summary>进入区间回调。</summary> |
| `virtual void End(AnimNotifyContext ctx)` | 59 | summary>离开区间回调。</summary> |

#### `YamaEngine.Animation.Montage.MontageNotifyTrack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/MontageNotifySystem.cs:63`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation.Montage`
- 源码注释摘要：summary>命名通知轨道（对应 UE UAnimNotifyTrack）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TrackName = "DefaultTrack"` | 65 |  |
| `List<AnimNotify> Notifies` | 66 |  |
| `List<AnimNotifyState> States` | 67 |  |
| `void AddNotify(AnimNotify notify)` | 69 |  |
| `void AddState(AnimNotifyState state)` | 74 |  |

#### `YamaEngine.Animation.Montage.AnimNotifyLog`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/MontageNotifySystem.cs:81`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation.Montage`
- 源码注释摘要：summary>通知事件日志。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> Events` | 83 |  |
| `void Log(string message)` | 84 |  |
| `void Clear()` | 85 |  |

#### `YamaEngine.Animation.Montage.MontageNotifyRuntime`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/MontageNotifySystem.cs:92`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation.Montage`
- 源码注释摘要：summary> / 蒙太奇通知运行时：绑定到 MontageInstance，逐帧评估所有通知轨道的 / 瞬时通知与持续状态通知，并把事件写入日志。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimNotifyLog Log` | 97 |  |
| `event Action<AnimNotify>? NotifyFired` | 100 | summary>瞬时通知触发事件。</summary> |
| `event Action<AnimNotifyState>? StateBegan` | 103 | summary>状态通知进入事件。</summary> |
| `event Action<AnimNotifyState>? StateEnded` | 106 | summary>状态通知离开事件。</summary> |
| `MontageNotifyRuntime(MontageInstance instance, IEnumerable<MontageNotifyTrack> tracks)` | 108 |  |
| `IReadOnlyList<MontageNotifyTrack> Tracks` | 114 |  |
| `void Tick(float deltaTime)` | 117 | summary>逐帧评估通知（基于实例当前时间）。</summary> |
| `void Reset()` | 166 | summary>重置所有通知/状态的触发标志（重新播放时调用）。</summary> |

#### `YamaEngine.Animation.Montage.MontageSlotLayer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/MontageNotifySystem.cs:182`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation.Montage`
- 源码注释摘要：summary>单个槽位层：SlotName + Weight + 蒙太奇实例 + 可选骨骼蒙版。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SlotName = "DefaultSlot"` | 184 |  |
| `float Weight = 1f` | 185 |  |
| `MontageInstance? Instance` | 186 |  |
| `HashSet<string>? Mask` | 189 | summary>骨骼蒙版（null = 影响全部骨骼；否则仅影响集合内骨骼）。</summary> |
| `MontageSlotLayer(string slotName, MontageInstance instance, float weight = 1f)` | 191 |  |

#### `YamaEngine.Animation.Montage.MontageLayerStack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/MontageNotifySystem.cs:203`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation.Montage`
- 源码注释摘要：summary> / 蒙太奇分层栈：多个槽位层叠加合成最终姿势。 / 底层（低权重）先呈现，上层按权重覆盖（对应 UE 多 Slot 蒙太奇叠加）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Skeleton Skeleton` | 205 |  |
| `MontageLayerStack(Skeleton skeleton)` | 209 |  |
| `IReadOnlyList<MontageSlotLayer> Layers` | 214 |  |
| `MontageSlotLayer AddLayer(string slotName, MontageInstance instance, float weight = 1f)` | 217 | summary>添加槽位层。</summary> |
| `bool RemoveLayer(string slotName)` | 225 | summary>移除指定槽位层。</summary> |
| `bool RemoveInstance(MontageInstance instance)` | 231 | summary>移除指定实例对应的层。</summary> |
| `void SetLayerWeight(string slotName, float weight)` | 237 | summary>设置槽位层权重。</summary> |
| `MontageSlotLayer? GetLayer(string slotName)` | 244 | summary>获取槽位层。</summary> |
| `void Clear()` | 252 |  |
| `AnimPoseOutput SampleBlendedPose()` | 258 | summary> |

### 源文件 `YamaEngine/Animation/MotionMatchingReal.cs`

该文件 1070 行；下列 7 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Animation.MotionMatchingTrajectory`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MotionMatchingReal.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A motion trajectory: a sequence of past and future sampling points. / Each point stores position, velocity, and facing direction.

#### `YamaEngine.Animation.TrajectoryPoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/MotionMatchingReal.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Trajectory points: position, velocity, facing direction.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 34 |  |
| `Vector3 Velocity` | 35 |  |
| `Vector3 Facing` | 36 |  |
| `float Time; // Relative to current time (negative = past, positive = future)` | 37 |  |
| `List<TrajectoryPoint> Points` | 41 | summary>Trajectory sampling points (past + future).</summary> |
| `int PastCount` | 44 | summary>Number of past samples.</summary> |
| `int FutureCount` | 47 | summary>Number of future samples.</summary> |
| `float SampleInterval` | 50 | summary>Time interval between samples (seconds).</summary> |
| `MotionMatchingTrajectory()` | 52 |  |
| `void BuildFromRootMotion(RootMotionExtractor extractor, float currentTime)` | 62 | summary> |
| `void BuildDesired(Vector3 currentPosition, Vector3 desiredVelocity,` | 125 | summary> |
| `float[] ToFloatArray()` | 167 | summary>Convert the trajectory to a flat float array for feature comparison.</summary> |

#### `YamaEngine.Animation.MotionMatchingFeature`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MotionMatchingReal.cs:197`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Feature vector for motion matching. Encapsulates the character's / current state: root position, velocity, acceleration, future trajectory,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 RootPosition` | 200 | summary>Root bone position in world space.</summary> |
| `Vector3 RootVelocity` | 203 | summary>Root bone velocity (units per second).</summary> |
| `Vector3 RootAcceleration` | 206 | summary>Root bone acceleration (units per second squared).</summary> |
| `Vector3 RootFacing` | 209 | summary>Root facing direction (forward vector).</summary> |
| `float LeftFootContact` | 212 | summary>Left foot contact state (1 = grounded, 0 = in air).</summary> |
| `float RightFootContact` | 215 | summary>Right foot contact state (1 = grounded, 0 = in air).</summary> |
| `Vector3 LeftFootPosition` | 218 | summary>Left foot position in world space.</summary> |
| `Vector3 RightFootPosition` | 221 | summary>Right foot position in world space.</summary> |
| `Vector3 LeftFootVelocity` | 224 | summary>Left foot velocity.</summary> |
| `Vector3 RightFootVelocity` | 227 | summary>Right foot velocity.</summary> |
| `Vector3 CenterOfMass` | 230 | summary>Center of mass position.</summary> |
| `MotionMatchingTrajectory Trajectory` | 233 | summary>Future trajectory samples.</summary> |
| `float[] ToFloatArray()` | 239 | summary> |
| `static float WeightedDistance(float[] a, float[] b, float[]? weights)` | 287 | summary> |
| `static float Distance(float[] a, float[] b)` | 304 | summary> |
| `static MotionMatchingFeature ComputeFromClip(` | 320 | summary> |

#### `YamaEngine.Animation.MotionMatchingFrame`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MotionMatchingReal.cs:398`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A single frame in the motion matching database. Stores the source clip, / time, feature vector, and the sampled pose.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ClipIndex` | 401 | summary>Source clip index in the database.</summary> |
| `float Time` | 404 | summary>Time within the source clip.</summary> |
| `int FrameIndex` | 407 | summary>Frame index (for reference).</summary> |
| `MotionMatchingFeature Feature` | 410 | summary>Computed feature vector.</summary> |
| `float[] FeatureArray` | 413 | summary>Cached float array of the feature.</summary> |
| `SkeletonPose Pose` | 416 | summary>Sampled pose at this frame.</summary> |
| `AnimationClipReal Clip` | 419 | summary>Source clip reference.</summary> |

#### `YamaEngine.Animation.KDTree`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MotionMatchingReal.cs:434`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A kd-tree (k-dimensional tree) for efficient nearest-neighbor search / in feature space. Each leaf stores a MotionMatchingFrame.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SplitDimension` | 438 |  |
| `float SplitValue` | 439 |  |
| `KDNode? Left` | 440 |  |
| `KDNode? Right` | 441 |  |
| `MotionMatchingFrame? Frame; // Only for leaf nodes` | 442 |  |
| `bool IsLeaf` | 443 |  |
| `int LeafSize` | 450 | summary>Maximum number of frames in a leaf node before splitting.</summary> |
| `void Build(List<MotionMatchingFrame> frames)` | 455 | summary> |
| `MotionMatchingFrame? FindNearest(float[] query, float[]? weights = null)` | 571 | summary> |
| `List<(MotionMatchingFrame frame, float distance)> FindKNearest(` | 635 | summary> |

#### `YamaEngine.Animation.MotionMatchingDatabase`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MotionMatchingReal.cs:701`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Motion matching database. Stores precomputed frames with features and / poses. Built from a set of animation clips by sampling each clip at

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<MotionMatchingFrame> Frames` | 704 | summary>All frames in the database.</summary> |
| `List<AnimationClipReal> Clips` | 707 | summary>Source clips used to build the database.</summary> |
| `Skeleton? Skeleton` | 710 | summary>Skeleton used for pose sampling.</summary> |
| `int RootBoneIndex` | 713 | summary>Root bone index for feature extraction.</summary> |
| `int LeftFootBoneIndex` | 716 | summary>Left foot bone index.</summary> |
| `int RightFootBoneIndex` | 719 | summary>Right foot bone index.</summary> |
| `float SampleRate` | 722 | summary>Sampling rate (frames per second).</summary> |
| `KDTree? Tree` | 725 | summary>KD-tree for accelerated nearest-neighbor search.</summary> |
| `void Build(List<AnimationClipReal>? clips, Skeleton? skeleton,` | 732 | summary> |
| `MotionMatchingFrame? GetFrame(int index)` | 789 | summary>Get a frame by its global index.</summary> |
| `int FrameCount` | 796 | summary>Total number of frames in the database.</summary> |

#### `YamaEngine.Animation.MotionMatchingSolver`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MotionMatchingReal.cs:808`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Motion matching solver. Builds the database, searches for the best / matching frame, and handles blending between the current frame and

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MotionMatchingDatabase Database` | 811 | summary>The motion matching database.</summary> |
| `float[]? FeatureWeights` | 817 | summary> |
| `int CurrentFrameIndex` | 820 | summary>Currently playing frame index in the database.</summary> |
| `float CurrentTime` | 823 | summary>Current playback time within the matched clip.</summary> |
| `float BlendTime` | 826 | summary>Blending duration when switching to a new match (seconds).</summary> |
| `float RemainingBlendTime` | 829 | summary>Remaining blend time (0 = not blending).</summary> |
| `SkeletonPose? BlendStartPose` | 832 | summary>Pose at the start of the blend (for crossfading).</summary> |
| `float SearchInterval` | 837 | summary> |
| `float TimeSinceLastSearch` | 840 | summary>Time since the last search.</summary> |
| `void BuildDatabase(List<AnimationClipReal>? clips, Skeleton? skeleton,` | 845 | summary> |
| `MotionMatchingFrame? FindBestMatch(MotionMatchingFeature currentFeature,` | 857 | summary> |
| `MotionMatchingFrame? Search(float[] query, int searchRadius)` | 932 | summary> |
| `SkeletonPose? Update(float dt, MotionMatchingFeature currentFeature,` | 967 | summary> |
| `SkeletonPose? GetCurrentPose()` | 1049 | summary>Get the current pose without advancing time.</summary> |
| `SkeletonPose? Blending(MotionMatchingFrame? currentFrame,` | 1058 | summary> |

### 源文件 `YamaEngine/Animation/MotionMatchingSystem.cs`

该文件 1278 行；下列 13 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Animation.TrajectoryFeatures`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/MotionMatchingSystem.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 轨迹特征 —— 描述角色未来运动轨迹。 / 记录当前位置 + 未来N帧预测位置的 VelocityXZ。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PointCount` | 41 | summary>轨迹采样点数量（含当前帧）。</summary> |
| `Vector2[] VelocityXZ` | 45 | summary>轨迹采样点（XZ 平面上的速度向量）。</summary> |
| `Vector3[] Positions` | 48 | summary>轨迹采样点（世界空间位置）。</summary> |
| `float[] FacingAngles` | 51 | summary>轨迹采样点对应的偏航角度。</summary> |
| `TrajectoryFeatures(int pointCount)` | 53 |  |

#### `YamaEngine.Animation.PoseFeatures`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/MotionMatchingSystem.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 姿态特征 —— 描述当前关键骨骼的 LocalRotation。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BoneCount` | 68 | summary>关键骨骼数量。</summary> |
| `string[] BoneNames` | 71 | summary>关键骨骼名称列表。</summary> |
| `Vector3[] Rotations` | 75 | summary>关键骨骼的 LocalRotation（四元数转 Euler 角，压缩存储）。</summary> |
| `PoseFeatures(int boneCount)` | 77 |  |

#### `YamaEngine.Animation.VelocityFeatures`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/MotionMatchingSystem.cs:88`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 速度特征 —— 描述根骨骼的速度信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 RootVelocityXZ` | 91 | summary>根骨骼 XZ 平面速度。</summary> |
| `float RootVelocityY` | 94 | summary>根骨骼 Y 轴速度（垂直方向）。</summary> |
| `float AngularVelocityY` | 97 | summary>根骨骼 XZ 平面角速度（偏航速率）。</summary> |
| `float TotalFeatureCount` | 99 |  |

#### `YamaEngine.Animation.FeatureSet`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/MotionMatchingSystem.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 完整特征集 —— 单帧动画的全部特征向量。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TrajectoryFeatures Trajectory` | 108 | summary>轨迹特征。</summary> |
| `PoseFeatures Pose` | 111 | summary>姿态特征。</summary> |
| `VelocityFeatures Velocity` | 114 | summary>速度特征。</summary> |
| `int TotalDimensions` | 117 | summary>计算总特征维度。</summary> |
| `float[] Flatten()` | 133 | summary> |

#### `YamaEngine.Animation.FeatureWeights`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/MotionMatchingSystem.cs:166`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 特征权重 —— 每个特征维度的权重，用于代价函数计算。 / Cost = Sigma( weight_i * (feature_i_goal - feature_i_clip)^2 )

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TrajectoryWeight` | 169 | summary>轨迹特征权重。</summary> |
| `float PoseWeight` | 172 | summary>姿态特征权重。</summary> |
| `float VelocityWeight` | 175 | summary>速度特征权重。</summary> |
| `float[] TrajectoryPointWeights` | 178 | summary>各轨迹点的独立权重（可按时间衰减）。</summary> |
| `float[] PoseBoneWeights` | 181 | summary>各骨骼姿态的独立权重（重要骨骼权重更高）。</summary> |
| `static FeatureWeights Default` | 184 | summary>创建默认权重（均匀）。</summary> |
| `static FeatureWeights Recommended` | 192 | summary>创建推荐的权重配置。</summary> |

#### `YamaEngine.Animation.MotionMatchConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MotionMatchingSystem.cs:207`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Motion Matching 配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string[] KeyBoneNames` | 210 | summary>特征集定义（骨骼列表等）。</summary> |
| `FeatureWeights Weights` | 220 | summary>特征权重。</summary> |
| `float PredictionTime` | 223 | summary>预测未来时间（秒）。</summary> |
| `int PredictionFrames` | 226 | summary>预测帧数。</summary> |
| `int PastFrames` | 229 | summary>过去轨迹帧数。</summary> |
| `int TotalTrajectoryPoints` | 232 | summary>总轨迹点数 = PastFrames + 1（当前） + PredictionFrames。</summary> |
| `float CostBlendRate` | 235 | summary>混合过渡速度。</summary> |
| `float MinBlendDuration` | 238 | summary>混合过渡最小持续时间（秒）。</summary> |
| `float MaxBlendDuration` | 241 | summary>混合过渡最大持续时间（秒）。</summary> |
| `float CostThreshold` | 244 | summary>Cost阈值 —— 低于此值不触发过渡。</summary> |
| `float SearchWindowRadius` | 247 | summary>搜索窗口大小（±秒）—— 在当前帧附近搜索候选帧。</summary> |
| `float MaxTransitionSpeed` | 250 | summary>最大过渡速度限制（避免跳帧过大）。</summary> |
| `bool ResponsiveBlend` | 253 | summary>是否启用响应式混合（Cost越大混合越快）。</summary> |
| `int KNearestCandidates` | 256 | summary>KD-Tree 最近邻搜索候选数。</summary> |
| `int SampleRate` | 259 | summary>每秒采样率（数据库采样帧率）。</summary> |

#### `YamaEngine.Animation.MotionClip`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MotionMatchingSystem.cs:269`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 单个动画片段。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimationClip AnimationAsset` | 272 | summary>动画资源引用。</summary> |
| `Skeleton Skeleton` | 275 | summary>该片段绑定的骨骼（采样时使用）。</summary> |
| `string Name` | 278 | summary>片段名称。</summary> |
| `float StartTime` | 281 | summary>起始时间（秒）。</summary> |
| `float EndTime` | 284 | summary>结束时间（秒）。</summary> |
| `float Duration` | 287 | summary>片段总时长。</summary> |
| `int FrameCount` | 290 | summary>采样帧数。</summary> |
| `FeatureSet[] Features` | 293 | summary>预计算的特征数据（每帧一个 FeatureSet）。</summary> |
| `float[][] FlatFeatures` | 296 | summary>展平的特征向量（每帧一个 float[]，用于KD-Tree搜索）。</summary> |
| `Vector3[] RootPositions` | 299 | summary>根运动轨迹（每帧的世界空间位置）。</summary> |
| `Vector3[] RootVelocities` | 302 | summary>根运动速度（每帧）。</summary> |
| `HashSet<string> Tags` | 305 | summary>标签（如"locomotion"、"jump"、"idle"）。</summary> |
| `float PlayRate` | 308 | summary>播放速率。</summary> |
| `bool Loop` | 311 | summary>是否循环播放。</summary> |
| `float Priority` | 314 | summary>优先级（标签匹配时使用）。</summary> |

#### `YamaEngine.Animation.KDTreeNode`

- 类别：`internal class`
- 声明位置：`YamaEngine/Animation/MotionMatchingSystem.cs:324`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / KD-Tree 节点。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SplitDimension` | 327 | summary>分裂维度。</summary> |
| `float SplitValue` | 330 | summary>分裂值。</summary> |
| `KDTreeNode Left` | 333 | summary>左子树。</summary> |
| `KDTreeNode Right` | 336 | summary>右子树。</summary> |
| `int DataIndex` | 339 | summary>数据索引（叶子节点）。</summary> |
| `bool IsLeaf` | 342 | summary>是否为叶子节点。</summary> |

#### `YamaEngine.Animation.FeatureKDTree`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MotionMatchingSystem.cs:349`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / KD-Tree 用于高维特征空间的快速最近邻搜索。 / 避免暴力遍历所有帧的特征向量。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FeatureKDTree(int dimensions)` | 364 | summary>构造KD-Tree。</summary> |
| `void Build(List<(int clip, int frame, float[] features)> dataPoints)` | 370 | summary>构建KD-Tree。</summary> |
| `(int clip, int frame, float dist) QueryNearest(float[] query)` | 429 | summary> |
| `List<(int clip, int frame, float dist)> QueryKNearest(float[] query, int k)` | 446 | summary> |

#### `YamaEngine.Animation.MotionDatabase`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MotionMatchingSystem.cs:540`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 动画数据库。存储所有动画片段及其预计算特征，提供 KD-Tree 加速搜索。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<MotionClip> Clips` | 543 | summary>所有动画片段。</summary> |
| `FeatureKDTree KDTree` | 546 | summary>KD-Tree 加速结构。</summary> |
| `MotionMatchConfig Config` | 549 | summary>配置。</summary> |
| `int TotalFrames` | 552 | summary>总帧数。</summary> |
| `int FeatureDimension` | 555 | summary>特征维度。</summary> |
| `bool IsBuilt` | 558 | summary>是否已构建。</summary> |
| `MotionDatabase(MotionMatchConfig config)` | 560 |  |
| `void AddClip(MotionClip clip)` | 582 | summary> |
| `void Build()` | 590 | summary> |
| `float ComputeCost(float[] goalFeatures, float[] clipFeatures, FeatureWeights weights)` | 720 | summary> |

#### `YamaEngine.Animation.MotionMatchState`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MotionMatchingSystem.cs:790`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Motion Matching 匹配状态。记录当前匹配的位置、混合过渡信息等。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CurrentClipIndex` | 793 | summary>当前播放的动画片段索引。</summary> |
| `float CurrentTime` | 796 | summary>当前播放时间（秒）。</summary> |
| `int CurrentFrame` | 799 | summary>当前帧索引。</summary> |
| `FeatureSet GoalFeatures` | 802 | summary>目标特征（从游戏逻辑/玩家输入获得）。</summary> |
| `float[] GoalFeatureVector` | 805 | summary>展平后的目标特征向量。</summary> |
| `float BlendWeight` | 808 | summary>混合权重（0=完全使用当前clip，1=完全切换到目标）。</summary> |
| `int BlendTargetClipIndex` | 811 | summary>混合过渡目标（目标clip索引）。</summary> |
| `float BlendTargetTime` | 814 | summary>混合过渡目标时间。</summary> |
| `int BlendTargetFrame` | 817 | summary>混合过渡目标帧索引。</summary> |
| `float BlendDuration` | 820 | summary>混合过渡持续时间。</summary> |
| `float BlendTimer` | 823 | summary>混合过渡计时器。</summary> |
| `bool IsBlending` | 826 | summary>是否正在混合过渡中。</summary> |
| `int BestMatchClip` | 829 | summary>最佳匹配帧索引。</summary> |
| `int BestMatchFrame` | 832 | summary>最佳匹配帧帧索引。</summary> |
| `float BestMatchCost` | 835 | summary>最佳匹配Cost。</summary> |
| `float PreviousCost` | 838 | summary>上次匹配的Cost（用于检测Cost变化）。</summary> |
| `float SearchCooldown` | 841 | summary>搜索冷却时间（避免频繁搜索）。</summary> |
| `int StabilityCounter` | 844 | summary>连续匹配同一clip的帧数（稳定化）。</summary> |
| `MotionMatchState()` | 846 |  |

#### `YamaEngine.Animation.MotionMatchingSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MotionMatchingSystem.cs:860`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Motion Matching 主系统。每帧执行完整的匹配管线。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MotionMatchConfig Config` | 863 | summary>配置。</summary> |
| `MotionDatabase Database` | 866 | summary>动画数据库。</summary> |
| `MotionMatchState State` | 869 | summary>当前匹配状态。</summary> |
| `bool IsInitialized` | 872 | summary>是否已初始化。</summary> |
| `Vector3 CharacterPosition` | 875 | summary>角色当前位置。</summary> |
| `float CharacterFacing` | 878 | summary>角色当前朝向（偏航角）。</summary> |
| `Vector2 MoveDirection` | 881 | summary>玩家输入：移动方向（XZ平面）。</summary> |
| `bool JumpInput` | 884 | summary>玩家输入：是否跳跃。</summary> |
| `float DesiredSpeed` | 887 | summary>玩家输入：期望速度。</summary> |
| `Vector3 CurrentVelocity` | 890 | summary>当前实际速度。</summary> |
| `float SearchInterval` | 893 | summary>搜索间隔（秒）。</summary> |

#### `YamaEngine.Animation.InertializationData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/MotionMatchingSystem.cs:899`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>惯性化数据（可选，用于更平滑过渡）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Active` | 901 |  |
| `Vector3[] PreviousPositions` | 902 |  |
| `Quaternion[] PreviousRotations` | 903 |  |
| `float Timer` | 904 |  |
| `float Duration` | 905 |  |
| `float Alpha` | 906 |  |
| `InertializationData Inertialization` | 909 |  |
| `void Initialize(MotionMatchConfig config, MotionDatabase database)` | 914 | summary> |
| `void Update(float deltaTime)` | 936 | summary> |
| `SkeletonPose Evaluate()` | 1196 | summary> |
| `List<BoneTransform> GetJointTransforms()` | 1250 | summary> |
| `void SetInput(Vector2 moveDir, float speed, bool jump)` | 1259 | summary> |
| `void Reset()` | 1269 | summary> |

### 源文件 `YamaEngine/Animation/MovieRenderQueueSystem.cs`

该文件 1758 行；下列 22 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Threading`, `YamaEngine.RHI`

#### `YamaEngine.Animation.MovieRenderPassType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 电影渲染通道类型。每个通道对应一类需要单独烘焙并落盘的图像数据。 / 多通道输出用于后期合成（Nuke/AE/Resolve）与特效制作。

#### `YamaEngine.Animation.MovieAntiAliasingMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:60`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>抗锯齿模式。离线渲染通常使用 TAA 以获得高质量边缘。</summary>

#### `YamaEngine.Animation.MovieOutputFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 输出格式大类。决定编码器选型：图像序列、视频文件，或 HDR 浮点序列。 / /summary>

#### `YamaEngine.Animation.MovieImageContainer`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:84`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>图像序列容器格式（ImageSequence / HDR 模式下使用）。</summary>

#### `YamaEngine.Animation.MovieVideoCodec`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:97`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>视频编码器（Video 模式下使用）。</summary>

#### `YamaEngine.Animation.MovieJobState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:110`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>渲染作业在队列中的生命周期状态。</summary>

#### `YamaEngine.Animation.MovieFrameRange`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:133`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 渲染帧范围（以帧为单位，含端点）。可只渲染序列的一个子区间。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int StartFrame` | 136 | summary>起始帧索引（从 0 计）。</summary> |
| `int EndFrame` | 138 | summary>结束帧索引（含）。</summary> |
| `readonly int FrameCount` | 141 | summary>帧数（含两端）。</summary> |
| `MovieFrameRange(int start, int end)` | 143 |  |
| `readonly float FrameToTime(int frame, float frameRate)` | 146 | summary>把帧索引转换为序列时间（秒）。</summary> |

#### `YamaEngine.Animation.MovieQualitySettings`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:153`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 渲染质量设置。控制采样数、光线追踪开关与路径追踪采样等高端渲染参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SamplesPerPixel = 1` | 156 | summary>每像素采样数 (Samples Per Pixel)，空间多重采样。1 表示关闭 MSAA。</summary> |
| `bool EnableRayTracing = false` | 158 | summary>是否启用光线追踪（反射/阴影/GI 走 RT 管线）。</summary> |
| `int PathTracerSamples = 0` | 160 | summary>路径追踪每像素采样数（离线高质量模式，如 64/256/1024）。</summary> |
| `int PathTracerMaxBounces = 8` | 162 | summary>路径追踪最大弹射次数（光线反弹深度）。</summary> |
| `bool EnableTemporalSuperResolution = false` | 164 | summary>是否启用时域超分辨率 (TSR) 放大，以低分辨率渲染再放大。</summary> |
| `float TemporalSuperResolutionScale = 1f` | 166 | summary>TSR 放大倍数（如 2.0 表示以一半分辨率渲染再放大 2 倍）。</summary> |
| `int ShadowQuality = 2` | 168 | summary>阴影质量等级 (0=低 ... 3=电影级)。</summary> |
| `int GlobalIlluminationQuality = 2` | 170 | summary>全局光照质量等级 (0=关 ... 3=ProbeField 高)。</summary> |

#### `YamaEngine.Animation.MovieBakeSettings`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:176`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 烘焙设置。控制渲染前是否预先烘焙静态光照与反射捕获，提升质量与一致性。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool BakeLighting = false` | 179 | summary>渲染前烘焙静态全局光照（Lightmass / 路径追踪 GI 烘焙）。</summary> |
| `bool BakeReflectionCaptures = false` | 181 | summary>烘焙反射捕获 (Reflection Captures) 以保证反射稳定。</summary> |
| `bool BakeSkinLUT = false` | 183 | summary>烘焙皮肤预集成 LUT 与次表面散射剖面。</summary> |
| `bool BakeSkylight = false` | 185 | summary>烘焙天空光照 (Skylight) 的辐照度卷积。</summary> |
| `int LightingBakeQuality = 2` | 187 | summary>光照烘焙质量 (0=预览 ... 3=产品级)。</summary> |

#### `YamaEngine.Animation.MovieRenderSettings`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:198`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 全局电影渲染设置。作为作业的默认输出配置，也可被单个作业覆盖。 / 集中管理分辨率、帧率、格式、编码器与输出根目录。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width = 1920` | 201 | summary>输出分辨率宽（像素）。</summary> |
| `int Height = 1080` | 203 | summary>输出分辨率高（像素）。</summary> |
| `float FrameRate = 24f` | 205 | summary>输出帧率（fps）。应与序列帧率一致以保证时间对齐。</summary> |
| `MovieOutputFormat OutputFormat = MovieOutputFormat.ImageSequence` | 207 | summary>输出格式大类。</summary> |
| `MovieImageContainer ImageContainer = MovieImageContainer.PNG` | 209 | summary>图像序列容器格式。</summary> |
| `MovieVideoCodec VideoCodec = MovieVideoCodec.H264` | 211 | summary>视频编码器（Video 模式）。</summary> |
| `int VideoBitrateKbps = 0` | 213 | summary>视频码率（kbps，0 表示由编码器自动选择）。</summary> |
| `int VideoGopSize = 0` | 215 | summary>视频关键帧间隔（帧，0 表示自动）。</summary> |
| `string OutputDirectory = "MovieRenderOutput"` | 217 | summary>输出根目录。作业子目录按作业名生成。</summary> |
| `MovieAntiAliasingMode AntiAliasing = MovieAntiAliasingMode.TAA` | 219 | summary>抗锯齿模式。</summary> |
| `MovieBakeSettings Bake = new()` | 221 | summary>是否在渲染前烘焙（读取 MovieBakeSettings）。</summary> |
| `MovieQualitySettings Quality = new()` | 223 | summary>渲染质量（读取 MovieQualitySettings）。</summary> |
| `string FfmpegPath = "ffmpeg"` | 225 | summary>FFmpeg 可执行文件路径（视频编码用）。</summary> |
| `bool OverwriteExisting = true` | 227 | summary>是否覆盖已存在的输出文件。</summary> |
| `int ExrBitDepth = 16` | 229 | summary>EXR 输出位深（16 或 32）。</summary> |
| `MovieRenderSettings Clone()` | 232 | summary>创建一份深拷贝，避免作业间共享可变状态。</summary> |

#### `YamaEngine.Animation.MovieRenderJob`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:274`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 渲染作业。把一段 <see cref="LevelSequence"/> 与输出/质量/范围/通道设置 / 绑定为一个可调度单元，由 <see cref="MovieRenderQueue"/> 排队、由

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id = Guid.NewGuid()` | 277 | summary>作业唯一标识。</summary> |
| `string Name = "MovieJob"` | 279 | summary>作业显示名称（同时作为输出子目录名）。</summary> |
| `LevelSequence? Sequence` | 281 | summary>关联的关卡序列。</summary> |
| `MovieRenderSettings Settings = new()` | 283 | summary>输出与质量设置（每个作业独立一份）。</summary> |
| `MovieFrameRange FrameRange` | 285 | summary>渲染帧范围。</summary> |
| `readonly HashSet<MovieRenderPassType> Passes = new()` | 289 | summary> |
| `readonly List<string> AovNames = new()` | 291 | summary>AOV 通道的自定义名称列表（当 Passes 含 AOV 时使用）。</summary> |
| `int Priority = 0` | 293 | summary>作业优先级（数值越大越先渲染）。</summary> |
| `int GpuIndex = 0` | 295 | summary>渲染该作业的目标 GPU 索引（多 GPU 系统下指定）。</summary> |
| `MovieJobState State = MovieJobState.Queued` | 299 | summary>当前作业状态。</summary> |
| `int FramesRendered` | 301 | summary>已渲染完成的帧数。</summary> |
| `int FramesEncoded` | 303 | summary>已编码完成的帧数。</summary> |
| `int CurrentFrame = -1` | 305 | summary>当前正在渲染的帧索引。</summary> |
| `DateTime StartTimeUtc` | 307 | summary>渲染开始时间（用于估算与统计）。</summary> |
| `DateTime EndTimeUtc` | 309 | summary>渲染结束时间。</summary> |
| `string? ErrorMessage` | 311 | summary>失败时的错误信息。</summary> |
| `int TotalFrames` | 314 | summary>总帧数（含两端）。</summary> |
| `float RenderProgress` | 317 | summary>渲染进度 [0,1]。</summary> |
| `float EncodeProgress` | 319 | summary>编码进度 [0,1]。</summary> |
| `float OverallProgress` | 321 | summary>整体进度（渲染+编码平均）。</summary> |
| `TimeSpan EstimatedTimeRemaining` | 324 | summary>预估剩余时间（秒，基于已渲染帧的平均耗时）。</summary> |
| `string OutputPath` | 337 | summary>作业输出根目录（设置目录 + 作业名）。</summary> |
| `void Reset()` | 340 | summary>重置为初始排队状态。</summary> |

#### `YamaEngine.Animation.CapturedFrame`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:358`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 已捕获的单帧像素数据。由 <see cref="MoviePipeline"/> 从 GPU 回读后填充， / 交给 <see cref="MovieEncoder"/> 编码落盘。支持 8bit (LDR) 与 float (HDR) 两种表示。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FrameIndex` | 361 | summary>帧索引（作业内全局）。</summary> |
| `int Width` | 363 | summary>像素宽。</summary> |
| `int Height` | 365 | summary>像素高。</summary> |
| `MovieRenderPassType PassType` | 367 | summary>通道类型。</summary> |
| `string? AovName` | 369 | summary>AOV 名称（PassType==AOV 时有效）。</summary> |
| `bool IsHDR` | 371 | summary>是否为 HDR 浮点数据。</summary> |
| `byte[]? Rgba8` | 373 | summary>LDR 像素数据（RGBA8，行主序，自顶向下）。IsHDR=false 时有效。</summary> |
| `float[]? RgbaF` | 375 | summary>HDR 像素数据（RGBA float，行主序）。IsHDR=true 时有效。</summary> |
| `int BytesPerPixel` | 378 | summary>每像素字节数（LDR）。</summary> |
| `static CapturedFrame FromLDR(int frame, int w, int h, byte[] rgba, MovieRenderPassType pass, string? aov = null)` | 381 | summary>从托管缓冲区构造 LDR 帧。</summary> |
| `static CapturedFrame FromHDR(int frame, int w, int h, float[] rgba, MovieRenderPassType pass, string? aov = null)` | 385 | summary>从托管缓冲区构造 HDR 帧。</summary> |

#### `YamaEngine.Animation.MovieEncoder`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:397`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 编码器抽象基类。负责把逐帧 <see cref="CapturedFrame"/> 写入磁盘。 / 生命周期：BeginJob(准备) -> EncodeFrame(逐帧) -> Finalize(收尾)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract string Name` | 400 | summary>编码器显示名称。</summary> |
| `abstract MovieOutputFormat SupportedFormat` | 402 | summary>支持的输出格式。</summary> |
| `abstract void BeginJob(MovieRenderJob job)` | 405 | summary>作业开始时调用，创建输出目录、打开文件句柄等。</summary> |
| `abstract void EncodeFrame(CapturedFrame frame)` | 407 | summary>编码并落盘一帧。</summary> |
| `abstract void Finalize()` | 409 | summary>作业结束时调用，刷新缓冲、关闭文件、封装视频容器。</summary> |
| `abstract void Dispose()` | 411 | summary>释放资源。</summary> |

#### `YamaEngine.Animation.PngEncoder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:418`
- 继承/泛型尾缀：`: MovieEncoder`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / PNG 序列编码器。把每帧 LDR RGBA8 数据写成标准 PNG 文件（含 CRC 校验）。 / 文件名按帧索引补零，如 frame_000000.png。支持 16bit PNG 用于高质量 LDR。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 420 |  |
| `override MovieOutputFormat SupportedFormat` | 421 |  |
| `override void BeginJob(MovieRenderJob job)` | 426 |  |
| `override void EncodeFrame(CapturedFrame frame)` | 433 |  |
| `override void Finalize()` | 440 |  |
| `override void Dispose()` | 441 |  |

#### `YamaEngine.Animation.ExrEncoder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:534`
- 继承/泛型尾缀：`: MovieEncoder`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / OpenEXR HDR 序列编码器。把每帧 float RGBA 数据写成 .exr 文件。 / 此处写出简化的 EXR 头部 + 原始 float 像素（生产环境应接入 OpenEXR SDK

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 536 |  |
| `override MovieOutputFormat SupportedFormat` | 537 |  |
| `override void BeginJob(MovieRenderJob job)` | 543 |  |
| `override void EncodeFrame(CapturedFrame frame)` | 551 |  |
| `override void Finalize()` | 579 |  |
| `override void Dispose()` | 580 |  |

#### `YamaEngine.Animation.JpegEncoder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:584`
- 继承/泛型尾缀：`: MovieEncoder`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>JPEG 序列编码器（8bit 有损，基线 JPEG：DCT + 量化 + Huffman + YCbCr）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 586 |  |
| `override MovieOutputFormat SupportedFormat` | 587 |  |
| `override void BeginJob(MovieRenderJob job)` | 628 |  |
| `override void EncodeFrame(CapturedFrame frame)` | 635 |  |
| `override void Finalize()` | 643 |  |
| `override void Dispose()` | 644 |  |

#### `YamaEngine.Animation.TiffEncoder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:927`
- 继承/泛型尾缀：`: MovieEncoder`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>TIFF 序列编码器（8bit 无损，符合 TIFF 6.0 规范 IFD 结构）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 929 |  |
| `override MovieOutputFormat SupportedFormat` | 930 |  |
| `override void BeginJob(MovieRenderJob job)` | 934 |  |
| `override void EncodeFrame(CapturedFrame frame)` | 941 |  |
| `override void Finalize()` | 949 |  |
| `override void Dispose()` | 950 |  |

#### `YamaEngine.Animation.FfmpegVideoEncoder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:1042`
- 继承/泛型尾缀：`: MovieEncoder`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / FFmpeg 视频编码器。通过外部 ffmpeg 进程，把逐帧图像以管道输入编码为 / MP4(H.264/H.265) 或 WebM(VP9/AV1) 视频文件。支持指定码率与 GOP。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 1044 |  |
| `override MovieOutputFormat SupportedFormat` | 1045 |  |
| `override void BeginJob(MovieRenderJob job)` | 1054 |  |
| `override void EncodeFrame(CapturedFrame frame)` | 1101 |  |
| `override void Finalize()` | 1109 |  |
| `override void Dispose()` | 1117 |  |

#### `YamaEngine.Animation.RenderPassRequest`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:1133`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 单帧渲染请求。由管线在每帧每通道发出，渲染系统据此把对应通道绘制到 / 指定的目标纹理，供管线回读。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MovieRenderJob Job` | 1136 | summary>当前作业。</summary> |
| `MovieRenderPassType PassType` | 1138 | summary>要渲染的通道。</summary> |
| `string? AovName` | 1140 | summary>AOV 名称（PassType==AOV）。</summary> |
| `int Width` | 1142 | summary>渲染目标宽。</summary> |
| `int Height` | 1144 | summary>渲染目标高。</summary> |
| `float SequenceTime` | 1146 | summary>当前帧的序列时间（秒）。</summary> |
| `int FrameIndex` | 1148 | summary>当前帧索引。</summary> |
| `RHITexture? Target` | 1150 | summary>渲染目标纹理（由渲染系统填充并返回）。</summary> |

#### `YamaEngine.Animation.MoviePipeline`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:1158`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 渲染管线。负责把一个 <see cref="MovieRenderJob"/> 完整执行为磁盘文件： / 逐帧推进序列器 -> 逐通道渲染 -> GPU 回读 -> 编码落盘，并通过回调上抛进度。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDevice? Device` | 1161 | summary>RHI 设备（用于回读缓冲分配与拷贝）。</summary> |
| `SequencerSystem? Sequencer` | 1163 | summary>序列器系统引用（用于创建播放器与逐帧推进）。</summary> |
| `Func<RenderPassRequest, RHITexture?>? OnRenderPass` | 1170 | summary> |
| `event Action<MovieRenderJob, int, MovieRenderPassType, float>? OnFrameRendered` | 1173 | summary>每帧渲染完成回调（帧索引、通道、进度）。</summary> |
| `event Action<MovieRenderJob>? OnJobCompleted` | 1175 | summary>作业完成回调。</summary> |
| `event Action<MovieRenderJob, string>? OnJobFailed` | 1177 | summary>作业失败回调。</summary> |
| `Action<float>? OnUpdateWorld` | 1179 | summary>每帧渲染前的世界更新回调（推进物理/动画/粒子到该帧时间）。</summary> |
| `MoviePipeline(RHIDevice? device, SequencerSystem? sequencer)` | 1185 |  |
| `void Execute(MovieRenderJob job, Func<bool>? cancelToken = null)` | 1196 | summary> |
| `void Dispose()` | 1443 |  |

#### `YamaEngine.Animation.MovieRenderQueue`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:1462`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 渲染队列。管理多个 <see cref="MovieRenderJob"/> 的调度执行： / 优先级排序、并行渲染限制（单 GPU 串行 / 多 GPU 可并行）、暂停/恢复/取消、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxConcurrentJobs` | 1484 | summary>可并行渲染的最大作业数（通常等于可用 GPU 数；单 GPU 为 1）。</summary> |
| `bool IsRunning` | 1486 | summary>队列是否正在运行（未停止）。</summary> |
| `bool IsPaused` | 1488 | summary>是否全局暂停。</summary> |
| `event Action<MovieRenderJob>? OnJobStateChanged` | 1491 | summary>作业状态变化回调。</summary> |
| `MovieRenderQueue(RHIDevice? device, SequencerSystem? sequencer, int maxConcurrent = 1)` | 1499 | summary> |
| `int Enqueue(MovieRenderJob job)` | 1517 | summary>作业入队。返回入队后的排队位置。</summary> |
| `void EnqueueRange(IEnumerable<MovieRenderJob> jobs)` | 1535 | summary>批量入队。</summary> |
| `bool Dequeue(MovieRenderJob job)` | 1541 | summary>从等待队列移除（尚未开始的）作业。</summary> |
| `void Cancel(MovieRenderJob job)` | 1552 | summary>取消作业（无论是否已开始）。正在渲染的作业通过取消令牌尽快终止。</summary> |
| `void Pause()` | 1567 | summary>全局暂停：不再派发新作业，正在渲染的帧完成后挂起。</summary> |
| `void Resume()` | 1570 | summary>从暂停恢复。</summary> |
| `List<MovieRenderJob> GetAllJobs()` | 1577 | summary>获取所有作业的快照（含排队/运行/完成）。</summary> |
| `List<MovieRenderJob> GetJobsByState(MovieJobState state)` | 1590 | summary>获取处于指定状态的作业。</summary> |
| `void ClearCompleted()` | 1603 | summary>清空已完成作业记录。</summary> |
| `void SetRenderCallback(Func<RenderPassRequest, RHITexture?> onRenderPass)` | 1649 | summary>设置管线渲染回调（转发到所有内部管线）。</summary> |
| `void SetWorldUpdateCallback(Action<float> onUpdateWorld)` | 1655 | summary>设置世界更新回调（转发到所有内部管线）。</summary> |
| `void SubscribeFrameRendered(Action<MovieRenderJob, int, MovieRenderPassType, float> handler)` | 1661 | summary>订阅帧渲染进度（转发到所有内部管线）。</summary> |
| `void Dispose()` | 1666 |  |

#### `YamaEngine.Animation.MovieRenderQueueSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/MovieRenderQueueSystem.cs:1687`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 电影渲染队列顶层系统。作为引擎子系统统一管理渲染队列生命周期、 / 默认设置与全局渲染回调注册。由引擎主循环或编辑器"渲染电影"面板驱动。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDevice? Device` | 1690 | summary>RHI 设备。</summary> |
| `SequencerSystem? Sequencer` | 1692 | summary>序列器系统。</summary> |
| `MovieRenderSettings DefaultSettings` | 1694 | summary>全局默认渲染设置（新建作业的模板）。</summary> |
| `MovieRenderQueue? Queue` | 1696 | summary>渲染队列实例。</summary> |
| `Func<RenderPassRequest, RHITexture?>? OnRenderPass` | 1699 | summary>单通道渲染回调（由渲染系统注册）。</summary> |
| `Action<float>? OnUpdateWorld` | 1701 | summary>每帧世界更新回调。</summary> |
| `void Initialize(int gpuCount = 1)` | 1706 | summary>初始化队列（指定可用 GPU 数，默认 1）。</summary> |
| `void RegisterRenderCallback(Func<RenderPassRequest, RHITexture?> onRenderPass)` | 1714 | summary>注册渲染回调（初始化前后均可调用）。</summary> |
| `void RegisterWorldUpdate(Action<float> onUpdateWorld)` | 1721 | summary>注册世界更新回调。</summary> |
| `MovieRenderJob SubmitJob(LevelSequence sequence, string name, MovieFrameRange range, int priority = 0)` | 1728 | summary>基于默认设置与指定序列快速创建一个作业并入队。</summary> |
| `void Pause()` | 1743 | summary>暂停队列。</summary> |
| `void Resume()` | 1746 | summary>恢复队列。</summary> |
| `void Cancel(MovieRenderJob job)` | 1749 | summary>取消指定作业。</summary> |
| `void Dispose()` | 1751 |  |

### 源文件 `YamaEngine/Animation/PoseAssetSystem.cs`

该文件 204 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Animation.PoseEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/PoseAssetSystem.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>单个命名姿态：每骨骼的局部变换。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 25 |  |
| `Vector3[] Translations` | 28 | summary>每骨骼局部平移。</summary> |
| `Quaternion[] Rotations` | 31 | summary>每骨骼局部旋转。</summary> |
| `Vector3[] Scales` | 34 | summary>每骨骼局部缩放。</summary> |
| `int BoneCount` | 36 |  |
| `PoseEntry(string name, int boneCount)` | 38 |  |

#### `YamaEngine.Animation.PoseAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/PoseAssetSystem.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 姿态资产：骨架 + 命名姿态集合。 / 对应 UE 的 UPoseAsset（姿态资产）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "PoseAsset"` | 59 |  |
| `Skeleton Skeleton` | 62 | summary>关联骨架。</summary> |
| `List<PoseEntry> Poses` | 64 |  |
| `PoseAsset(Skeleton skeleton)` | 66 |  |
| `PoseEntry AddPose(string name)` | 72 | summary>添加命名姿态（全部骨骼初始化为绑定/单位变换）。</summary> |
| `void SetBone(int poseIndex, int boneIndex, Vector3 translation, Quaternion rotation, Vector3 scale)` | 80 | summary>设置某姿态中某骨骼的局部变换。</summary> |
| `void CapturePose(int poseIndex, SkeletonPose pose)` | 91 | summary>从 SkeletonPose 捕获某骨骼的姿态到指定姿态条目。</summary> |
| `AnimPoseOutput Evaluate(int poseIndex)` | 105 | summary>求值单姿态为 AnimPoseOutput。</summary> |
| `void ApplyToPose(int poseIndex, SkeletonPose pose)` | 122 | summary>把姿态写入 SkeletonPose。</summary> |

#### `YamaEngine.Animation.BlendPosesNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/PoseAssetSystem.cs:140`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 按权重混合多个姿态（对应 UE 的 Blend Poses by weight 动画节点）。 / 旋转按权重顺序 Slerp，平移/缩放加权 Lerp。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PoseAsset? Asset` | 143 | summary>源姿态资产。</summary> |
| `List<(int Index, float Weight)> Inputs` | 146 | summary>混合输入（姿态索引 + 权重）。</summary> |
| `void AddInput(int poseIndex, float weight)` | 149 | summary>添加混合输入。</summary> |
| `void ClearInputs()` | 155 | summary>清空混合输入。</summary> |
| `AnimPoseOutput Blend()` | 158 | summary>按权重混合所有输入姿态。</summary> |

### 源文件 `YamaEngine/Animation/PoseEvaluationReal.cs`

该文件 1353 行；下列 16 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Animation.InterpolationMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/PoseEvaluationReal.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Interpolation method used between adjacent keyframes.</summary>

#### `YamaEngine.Animation.ExtrapolationMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/PoseEvaluationReal.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>How curve time is handled outside the keyframe range.</summary>

#### `YamaEngine.Animation.Axis`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/PoseEvaluationReal.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Mirror axis for pose mirroring.</summary>

#### `YamaEngine.Animation.Transform`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/PoseEvaluationReal.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Decomposed transform: Translation + Rotation (Quaternion) + Scale. / Used for bone rest transforms and local-space bone transforms.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Translation` | 54 |  |
| `Quaternion Rotation` | 55 |  |
| `Vector3 Scale` | 56 |  |
| `static readonly Transform Identity = new Transform(` | 58 |  |
| `Transform(Vector3 translation, Quaternion rotation, Vector3 scale)` | 62 |  |
| `Matrix4x4 ToMatrix()` | 71 |  |
| `static Transform FromMatrix(Matrix4x4 m)` | 80 |  |
| `Transform Clone()` | 104 |  |
| `static Transform Lerp(Transform a, Transform b, float t)` | 107 |  |

#### `YamaEngine.Animation.BonePose`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/PoseEvaluationReal.cs:124`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Local-space pose of a single bone: Position, Rotation, Scale. / Provides matrix composition/decomposition, accumulation, and interpolation.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 126 |  |
| `Quaternion Rotation` | 127 |  |
| `Vector3 Scale` | 128 |  |
| `static readonly BonePose Identity = new BonePose(` | 130 |  |
| `BonePose(Vector3 position, Quaternion rotation, Vector3 scale)` | 134 |  |
| `static BonePose FromTransform(Transform t)` | 143 |  |
| `Matrix4x4 ToMatrix()` | 148 |  |
| `static BonePose FromMatrix(Matrix4x4 m)` | 157 |  |
| `BonePose Accumulate(BonePose other)` | 168 |  |
| `static BonePose Interpolate(BonePose a, BonePose b, float t)` | 181 |  |
| `static BonePose AdditiveBlend(` | 194 |  |

#### `YamaEngine.Animation.BoneTransform`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/PoseEvaluationReal.cs:216`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Local-space bone transform (legacy compatibility).</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Translation` | 218 |  |
| `Quaternion Rotation` | 219 |  |
| `Vector3 Scale` | 220 |  |
| `BoneTransform(Vector3 translation, Quaternion rotation, Vector3 scale)` | 223 |  |
| `static implicit operator BonePose(BoneTransform bt)` | 231 |  |
| `static implicit operator BoneTransform(BonePose bp)` | 235 |  |

#### `YamaEngine.Animation.FloatKeyframe`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/PoseEvaluationReal.cs:244`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Keyframe for a scalar (float) channel.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 246 |  |
| `float Value` | 247 |  |
| `float TangentIn` | 248 |  |
| `float TangentOut` | 249 |  |

#### `YamaEngine.Animation.Vector3Keyframe`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/PoseEvaluationReal.cs:253`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Keyframe for a Vector3 channel.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 255 |  |
| `Vector3 Value` | 256 |  |
| `Vector3 TangentIn` | 257 |  |
| `Vector3 TangentOut` | 258 |  |

#### `YamaEngine.Animation.QuaternionKeyframe`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/PoseEvaluationReal.cs:262`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>Keyframe for a Quaternion channel.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 264 |  |
| `Quaternion Value` | 265 |  |

#### `YamaEngine.Animation.Bone`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/PoseEvaluationReal.cs:276`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / A single bone in a skeleton. Stores name, parent index, rest transform, / inverse bind matrix, and socket offset.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 278 |  |
| `int ParentIndex` | 279 |  |
| `Transform RestTransform` | 280 |  |
| `Matrix4x4 InverseBindMatrix` | 281 |  |
| `Vector3 SocketOffset` | 282 |  |
| `int Index` | 283 |  |
| `Vector3 LocalPosition` | 287 |  |
| `Quaternion LocalRotation` | 293 |  |
| `Vector3 LocalScale` | 299 |  |
| `Bone()` | 305 |  |
| `Bone(string name, int parentIndex)` | 307 |  |
| `Bone(string name, int parentIndex, Transform restTransform)` | 313 |  |
| `Bone DeepClone()` | 320 |  |
| `override string ToString()` | 333 |  |

#### `YamaEngine.Animation.Skeleton`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/PoseEvaluationReal.cs:345`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Skeleton definition: list of bones with parent-child relationships, / name-to-index mapping, root bone identification, and global inverse

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Bone> Bones` | 347 |  |
| `Dictionary<string, int> BoneNameToIndex` | 348 |  |
| `int RootBoneIndex` | 349 |  |
| `Bone RootBone` | 351 |  |
| `int BoneCount` | 354 |  |
| `int AddBone(Bone bone)` | 361 | summary>Add a bone and register it in the name map.</summary> |
| `int AddBone(string name, int parentIndex, Vector3 localPosition)` | 375 | summary>Convenience: add a bone with decomposed local transform.</summary> |
| `int FindBone(string name)` | 382 | summary>Find a bone index by name. Returns -1 if not found.</summary> |
| `static Skeleton CreateBiped(string name = "Biped")` | 389 | summary>创建标准两足骨架（用于测试与运行时构建）。</summary> |
| `List<int> GetChildren(int boneIndex)` | 419 | summary>Get direct children of a bone.</summary> |
| `List<int> GetChain(int fromBone, int toBone)` | 432 | summary> |
| `SkeletonPose CreateBindPose()` | 451 | summary>Create a pose matching the skeleton's rest pose.</summary> |
| `Matrix4x4[] ComputeWorldMatrices(SkeletonPose pose = null)` | 465 | summary> |
| `Matrix4x4[] GetInverseBindMatrices()` | 484 | summary>Compute and cache global inverse bind matrices for all bones.</summary> |
| `Skeleton Clone()` | 505 | summary>Deep-clone the skeleton (bones are cloned too).</summary> |

#### `YamaEngine.Animation.SkeletonPose`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/PoseEvaluationReal.cs:524`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Skeleton pose: an array of BonePose values plus a reference to the / Skeleton. Supports local-to-world / world-to-local conversion and

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BonePose[] BonePoses` | 526 |  |
| `Skeleton Skeleton` | 527 |  |
| `Vector3? RootMotion` | 529 |  |
| `List<BoneTransform> LocalTransforms` | 531 | summary>本地空间骨骼变换列表（运动匹配等系统使用）。</summary> |
| `int BoneCount` | 532 |  |
| `SkeletonPose(Skeleton skeleton)` | 534 |  |
| `SkeletonPose(Skeleton skeleton, BonePose[] poses)` | 546 |  |
| `SkeletonPose(int boneCount)` | 556 | summary>以指定骨骼数创建空姿势（兼容按骨骼数构造的调用）。</summary> |
| `BonePose GetBonePose(int boneIndex)` | 574 |  |
| `void SetBonePose(int boneIndex, BonePose pose)` | 577 |  |
| `Quaternion GetRotation(int boneIndex)` | 585 |  |
| `void SetRotation(int boneIndex, Quaternion rotation)` | 588 |  |
| `Vector3 GetTranslationOffset(int boneIndex)` | 597 |  |
| `void SetTranslationOffset(int boneIndex, Vector3 offset)` | 604 |  |
| `Vector3 GetScaleOffset(int boneIndex)` | 614 |  |
| `void SetScaleOffset(int boneIndex, Vector3 scaleMult)` | 625 |  |
| `void LocalToWorld()` | 642 | summary> |
| `void WorldToLocal()` | 662 | summary> |
| `Matrix4x4 GetBoneWorldTransform(int boneIndex)` | 678 | summary>Get the world-space matrix for a single bone.</summary> |
| `Matrix4x4[] GetBoneLocalToWorldMatrixArray()` | 702 | summary>Compute all local-to-world matrices (cached array).</summary> |
| `static SkeletonPose Blend(SkeletonPose a, SkeletonPose b, float alpha)` | 714 | summary> |
| `void BlendWith(SkeletonPose other, float alpha)` | 727 | summary>Blend another pose into this one in-place.</summary> |
| `void AdditiveBlend(SkeletonPose additive, SkeletonPose additiveBase, float weight)` | 737 | summary>Additive blend: this = this + (additive - additiveBase) * weight.</summary> |
| `void CopyFrom(SkeletonPose other)` | 753 |  |
| `SkeletonPose Clone()` | 761 |  |
| `void Mirror(Axis mirrorAxis)` | 769 | summary>Mirror the pose along an axis (negates one position component and conjugates rotation).</summary> |

#### `YamaEngine.Animation.KeyframeInterpolation`

- 类别：`public static class`
- 声明位置：`YamaEngine/Animation/PoseEvaluationReal.cs:803`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Static utility providing linear, cubic Hermite, quaternion NLerp/Slerp, / constant (step) interpolation, and generic curve evaluation with

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float InterpolateLinear(float a, float b, float t)` | 810 |  |
| `static Vector3 InterpolateLinear(Vector3 a, Vector3 b, float t)` | 814 |  |
| `static float InterpolateCubic(` | 830 |  |
| `static Vector3 InterpolateCubic(` | 843 |  |
| `static Quaternion InterpolateQuaternionLinear(Quaternion a, Quaternion b, float t)` | 864 |  |
| `static Quaternion InterpolateQuaternionSlerp(Quaternion a, Quaternion b, float t)` | 884 | summary> |
| `static float InterpolateConstant(float a, float b, float t)` | 929 |  |
| `static Vector3 InterpolateConstant(Vector3 a, Vector3 b, float t)` | 932 |  |
| `static Quaternion InterpolateConstant(Quaternion a, Quaternion b, float t)` | 935 |  |
| `static float EvaluateFloatCurve(` | 946 | summary> |
| `static Vector3 EvaluateVector3Curve(` | 985 | summary>Evaluate a Vector3 keyframe curve.</summary> |
| `static Quaternion EvaluateQuaternionCurve(` | 1023 | summary>Evaluate a Quaternion keyframe curve.</summary> |
| `static float WrapTime(float time, float startTime, float endTime, ExtrapolationMode mode)` | 1071 |  |

#### `YamaEngine.Animation.BoneTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/PoseEvaluationReal.cs:1103`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Animation track for a single bone. Contains separate keyframe lists / for position, rotation, and scale, each with its own interpolation mode.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BoneIndex` | 1105 |  |
| `string BoneName` | 1106 |  |
| `List<Vector3Keyframe> PositionKeys` | 1107 |  |
| `List<QuaternionKeyframe> RotationKeys` | 1108 |  |
| `List<Vector3Keyframe> ScaleKeys` | 1109 |  |
| `InterpolationMode PositionInterpolation` | 1111 |  |
| `InterpolationMode RotationInterpolation` | 1112 |  |
| `InterpolationMode ScaleInterpolation` | 1113 |  |
| `void Evaluate(float time, BonePose[] bonePoses)` | 1119 | summary> |
| `(float start, float end) GetTimeRange()` | 1141 | summary>Get the time range covered by this track.</summary> |

#### `YamaEngine.Animation.AnimationClipReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/PoseEvaluationReal.cs:1172`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Animation clip: a collection of bone tracks sampled over a duration. / Supports Evaluate (sample at arbitrary time) and Sample (sample a frame).

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1174 |  |
| `List<BoneTrack> Tracks` | 1175 |  |
| `float Duration` | 1176 |  |
| `float FrameRate` | 1177 |  |
| `bool Loop` | 1178 |  |
| `BoneTrack RootMotionTrack` | 1179 |  |
| `BoneTrack FindTrack(int boneIndex)` | 1182 | summary>Find a track by bone index.</summary> |
| `BoneTrack FindTrack(string boneName)` | 1190 | summary>Find a track by bone name.</summary> |
| `int FrameCount` | 1198 | summary>Get the total frame count.</summary> |
| `void Evaluate(float time, SkeletonPose pose)` | 1205 | summary> |
| `void Sample(int frameIndex, SkeletonPose pose)` | 1230 | summary> |
| `SkeletonPose Evaluate(float time, Skeleton skeleton)` | 1239 | summary> |
| `void RecalculateDuration()` | 1247 | summary>Compute the duration from track keyframes if not set explicitly.</summary> |

#### `YamaEngine.Animation.RootMotionExtractor`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/PoseEvaluationReal.cs:1267`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Extracts root motion (delta position and rotation) from an animation / clip's root bone track. Provides delta-from-start and delta-between-times.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimationClipReal Clip` | 1269 |  |
| `int RootBoneIndex` | 1270 |  |
| `RootMotionExtractor(AnimationClipReal clip, int rootBoneIndex = 0)` | 1272 |  |
| `Transform ExtractRootMotion(float time)` | 1282 | summary> |
| `Transform ExtractDeltaMotion(float prevTime, float currTime)` | 1300 | summary> |
| `Vector3 GetRootPosition(float time)` | 1314 | summary>Sample the root bone's position at a given time.</summary> |
| `Quaternion GetRootRotation(float time)` | 1323 | summary>Sample the root bone's rotation at a given time.</summary> |
| `Vector3 GetRootVelocity(float time, float dt = 0.0166f)` | 1332 | summary>Estimate the root velocity at a given time using finite differences.</summary> |
| `Vector3 GetRootAngularVelocity(float time, float dt = 0.0166f)` | 1340 | summary>Estimate the root angular velocity (axis-angle) at a given time.</summary> |

### 源文件 `YamaEngine/Animation/SequencerSystem.cs`

该文件 1489 行；下列 31 个类型声明。
文件级 using（10）：`System`, `System.Collections.Generic`, `System.IO`, `System.IO.Compression`, `System.Numerics`, `System.Text`, `YamaEngine.Audio`, `YamaEngine.ECS`, `YamaEngine.Particles`, `YamaEngine.RHI`

#### `YamaEngine.Animation.SequencerInterpolation`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>关键帧插值模式，决定两个关键帧之间数值如何过渡。</summary>

#### `YamaEngine.Animation.SequencerPlaybackState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>序列器播放状态机。</summary>

#### `YamaEngine.Animation.SequencerLoopMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>序列循环模式。</summary>

#### `YamaEngine.Animation.TrackType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>轨道类型标识，用于反射、序列化与编辑器分色显示。</summary>

#### `YamaEngine.Animation.CameraBlendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>摄像机切换的混合方式。</summary>

#### `YamaEngine.Animation.FloatKey`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:120`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>浮点关键帧。切线以 (时间, 值) 二维向量存储，便于贝塞尔求值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 123 | summary>关键帧时间（秒，序列局部时间）。</summary> |
| `float Value` | 125 | summary>关键帧数值。</summary> |
| `Vector2 InTangent` | 127 | summary>入切线（控制左侧曲率）。</summary> |
| `Vector2 OutTangent` | 129 | summary>出切线（控制右侧曲率）。</summary> |
| `SequencerInterpolation Mode` | 131 | summary>该帧到下一帧的插值模式。</summary> |
| `FloatKey(float time, float value, SequencerInterpolation mode = SequencerInterpolation.Bezier)` | 133 |  |

#### `YamaEngine.Animation.Vector3Key`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:141`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>三维向量关键帧，用于位置/缩放动画。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 143 |  |
| `Vector3 Value` | 144 |  |
| `Vector3 InTangent` | 145 |  |
| `Vector3 OutTangent` | 146 |  |
| `SequencerInterpolation Mode` | 147 |  |
| `Vector3Key(float time, Vector3 value, SequencerInterpolation mode = SequencerInterpolation.Bezier)` | 149 |  |

#### `YamaEngine.Animation.QuatKey`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:157`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>四元数关键帧，用于旋转动画，使用球面线性插值 (SLERP)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 159 |  |
| `Quaternion Value` | 160 |  |
| `SequencerInterpolation Mode` | 161 |  |
| `QuatKey(float time, Quaternion value, SequencerInterpolation mode = SequencerInterpolation.Bezier)` | 163 |  |

#### `YamaEngine.Animation.FloatCurve`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:178`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 浮点动画曲线。内部维护按时间排序的关键帧列表，支持 Bezier / Linear / Constant / Ease 三类插值的混合求值。Bezier 求值采用参数二分搜索 +

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<FloatKey> Keys` | 184 |  |
| `int KeyCount` | 185 |  |
| `bool IsEmpty` | 186 |  |
| `void AddKey(FloatKey key)` | 189 | summary>添加一个关键帧（无需预先排序，求值时会自动排序）。</summary> |
| `bool RemoveKeyAt(float time, float epsilon = 1e-4f)` | 192 | summary>按时间移除关键帧。</summary> |
| `float Evaluate(float t)` | 205 | summary>在时间 <paramref name="t"/> 处求值。范围外按首/末帧钳制。</summary> |

#### `YamaEngine.Animation.Vector3Curve`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:250`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>三维向量曲线，对每个分量独立求值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FloatCurve X` | 256 |  |
| `FloatCurve Y` | 257 |  |
| `FloatCurve Z` | 258 |  |
| `bool IsEmpty` | 259 |  |
| `void AddKey(float time, Vector3 value, SequencerInterpolation mode = SequencerInterpolation.Bezier)` | 261 |  |
| `Vector3 Evaluate(float t)` | 268 |  |

#### `YamaEngine.Animation.QuaternionCurve`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:272`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>四元数曲线，使用 SLERP 在关键帧间球面插值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<QuatKey> Keys` | 277 |  |
| `bool IsEmpty` | 278 |  |
| `void AddKey(QuatKey key)` | 280 |  |
| `Quaternion Evaluate(float t)` | 287 |  |

#### `YamaEngine.Animation.SequenceSection`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:332`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 序列片段。表示某条轨道上一个"激活区间"：只有在 [Start, Start+Duration) / 时间窗口内该片段才会被求值。支持片段内部时间缩放与循环（用于动画/音频）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Start` | 335 | summary>片段在序列时间轴上的起始时间（秒）。</summary> |
| `float Duration = 1f` | 337 | summary>片段持续时长（秒）。</summary> |
| `float TimeScale = 1f` | 339 | summary>片段内部时间缩放（&gt;1 加速，&lt;1 减速）。</summary> |
| `bool Loop` | 341 | summary>片段内部是否循环（用于短动画/音频循环铺设）。</summary> |
| `float SourceOffset` | 343 | summary>片段起始偏移（从源资源的第几秒开始播放）。</summary> |
| `bool TryGetLocalTime(float sequenceTime, out float localTime)` | 346 | summary>把序列时间映射为片段本地时间。返回 false 表示该时刻片段未激活。</summary> |

#### `YamaEngine.Animation.SequencerTrack`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:367`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 轨道抽象基类。每条轨道持有若干 <see cref="SequenceSection"/> 片段，并提供 / see cref="Evaluate"/> 钩子由播放器在每帧调用。子类负责把求值结果写回目标对象。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 370 | summary>轨道显示名称。</summary> |
| `abstract TrackType Type` | 372 | summary>轨道类型。</summary> |
| `bool Enabled = true` | 374 | summary>是否在播放期间被求值（可临时静音）。</summary> |
| `bool Locked` | 376 | summary>是否被锁定（编辑器中不可编辑）。</summary> |
| `readonly List<SequenceSection> Sections = new()` | 378 | summary>该轨道上的片段列表。</summary> |
| `abstract void Evaluate(float sequenceTime, float deltaTime)` | 381 | summary>每帧由播放器调用，把序列时间作用到目标对象。</summary> |
| `virtual void Reset()` | 384 | summary>播放头跳转/停止时调用，重置轨道运行时状态。</summary> |

#### `YamaEngine.Animation.TransformTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:390`
- 继承/泛型尾缀：`: SequencerTrack`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 变换轨道：驱动 ECS 实体的位置 / 旋转 / 缩放。每条分量曲线可独立启用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override TrackType Type` | 392 |  |
| `int TargetEntityId` | 395 | summary>目标实体 ID（ECS）。</summary> |
| `EntityComponentSystem? Ecs` | 397 | summary>ECS 引用，用于读写 TransformComponent。</summary> |
| `Vector3Curve Position = new()` | 400 | summary>位置曲线。</summary> |
| `QuaternionCurve Rotation = new()` | 402 | summary>旋转曲线（四元数）。</summary> |
| `Vector3Curve Scale = new()` | 404 | summary>缩放曲线。</summary> |
| `bool EnablePosition = true` | 406 |  |
| `bool EnableRotation = true` | 407 |  |
| `bool EnableScale = true` | 408 |  |
| `override void Evaluate(float sequenceTime, float deltaTime)` | 410 |  |

#### `YamaEngine.Animation.PropertyTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:427`
- 继承/泛型尾缀：`: SequencerTrack`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 属性轨道：通过 setter 委托驱动任意浮点属性。这是最灵活的轨道—— / 编辑器把"目标属性路径"绑定到一个 <see cref="Action{float}"/>，求值时直接调用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override TrackType Type` | 429 |  |
| `Action<float>? Setter` | 432 | summary>属性绑定：把求值结果写入目标对象。由蓝图/反射在绑定阶段生成。</summary> |
| `FloatCurve Curve = new()` | 434 | summary>属性值曲线。</summary> |
| `override void Evaluate(float sequenceTime, float deltaTime)` | 436 |  |

#### `YamaEngine.Animation.EventTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:448`
- 继承/泛型尾缀：`: SequencerTrack`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 事件轨道：在指定时刻触发命名事件。事件带浮点/整型/字符串负载， / 通过 <see cref="OnEvent"/> 回调上抛给蓝图/脚本系统。利用"已触发"标志

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override TrackType Type` | 450 |  |

#### `YamaEngine.Animation.SequencerEvent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:453`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>事件定义：触发时间 + 负载。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 455 |  |
| `string Name` | 456 |  |
| `float FloatParam` | 457 |  |
| `int IntParam` | 458 |  |
| `string StringParam` | 459 |  |
| `readonly List<SequencerEvent> Events = new()` | 463 |  |
| `event Action<SequencerEvent>? OnEvent` | 465 | summary>事件触发回调。</summary> |
| `override void Evaluate(float sequenceTime, float deltaTime)` | 469 |  |
| `override void Reset()` | 494 |  |

#### `YamaEngine.Animation.CameraTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:506`
- 继承/泛型尾缀：`: SequencerTrack`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 摄像机轨道 (Camera Cuts)：维护一组摄像机切换点 <see cref="CameraCut"/>， / 在播放时把当前激活摄像机切换到对应实体，并支持硬切或平滑混合。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override TrackType Type` | 508 |  |

#### `YamaEngine.Animation.CameraCut`

- 类别：`public struct`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:511`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary>一个摄像机切换点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 514 | summary>切换发生时间（秒）。</summary> |
| `int CameraEntityId` | 516 | summary>目标摄像机实体 ID。</summary> |
| `CameraBlendMode Blend` | 518 | summary>混合方式。</summary> |
| `float BlendDuration` | 520 | summary>混合时长（秒），Cut 模式下忽略。</summary> |
| `readonly List<CameraCut> Cuts = new()` | 524 | summary>按时间排序的切换点列表。</summary> |
| `int ActiveCameraEntityId = -1` | 527 | summary>当前激活的摄像机实体 ID（由播放器/渲染器读取）。</summary> |
| `int PreviousCameraEntityId = -1` | 529 | summary>上一台摄像机实体 ID（用于混合）。</summary> |
| `float BlendProgress = 1f` | 531 | summary>当前混合进度 [0,1]（1 表示混合完成）。</summary> |
| `override void Evaluate(float sequenceTime, float deltaTime)` | 535 |  |
| `override void Reset()` | 565 |  |

#### `YamaEngine.Animation.AudioTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:578`
- 继承/泛型尾缀：`: SequencerTrack`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 音频轨道：在片段激活区间内触发音频播放，离开区间时停止， / 并支持音量淡变曲线。与 <see cref="AudioSystem"/> 对接。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override TrackType Type` | 580 |  |
| `AudioSystem? Audio` | 583 | summary>音频系统引用。</summary> |
| `string ClipName = string.Empty` | 585 | summary>音频片段（按名称在 AudioSystem 中查找）。</summary> |
| `FloatCurve VolumeCurve = new()` | 587 | summary>音量曲线（0~1），可在片段内做淡入淡出。</summary> |
| `bool Is3D = true` | 589 | summary>是否 3D 空间化播放。</summary> |
| `Vector3 WorldPosition` | 591 | summary>3D 播放位置。</summary> |
| `bool Loop` | 593 | summary>是否循环。</summary> |
| `override void Evaluate(float sequenceTime, float deltaTime)` | 599 |  |
| `override void Reset()` | 639 |  |

#### `YamaEngine.Animation.AnimationTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:651`
- 继承/泛型尾缀：`: SequencerTrack`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 动画轨道：在片段激活区间内驱动 <see cref="Animator"/> 播放骨骼动画， / 把序列时间映射为动画本地时间，并支持动画混合权重曲线。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override TrackType Type` | 653 |  |
| `Animator? TargetAnimator` | 656 | summary>目标 Animator。</summary> |
| `string StateName = string.Empty` | 658 | summary>动画状态名（Animator 中的状态）。</summary> |
| `FloatCurve WeightCurve = new()` | 660 | summary>混合权重曲线（0~1），用于层间混合。</summary> |
| `float PlaybackRate = 1f` | 662 | summary>动画播放速率（叠乘在片段 TimeScale 之上）。</summary> |
| `override void Evaluate(float sequenceTime, float deltaTime)` | 666 |  |
| `override void Reset()` | 693 |  |

#### `YamaEngine.Animation.MaterialTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:703`
- 继承/泛型尾缀：`: SequencerTrack`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 材质轨道：驱动材质参数（标量/向量）动画。与属性轨道类似，但语义上 / 专用于材质，便于编辑器按材质实例分组显示。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override TrackType Type` | 705 |  |
| `readonly Dictionary<string, Action<float>> ScalarBindings = new()` | 708 | summary>标量参数绑定：参数名 -> setter。</summary> |
| `readonly Dictionary<string, FloatCurve> ScalarCurves = new()` | 710 | summary>标量参数曲线：参数名 -> 曲线。</summary> |
| `readonly Dictionary<string, Action<Vector3>> VectorBindings = new()` | 712 | summary>向量参数绑定：参数名 -> setter。</summary> |
| `readonly Dictionary<string, Vector3Curve> VectorCurves = new()` | 714 | summary>向量参数曲线：参数名 -> 曲线。</summary> |
| `override void Evaluate(float sequenceTime, float deltaTime)` | 716 |  |

#### `YamaEngine.Animation.ParticleTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:732`
- 继承/泛型尾缀：`: SequencerTrack`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 粒子轨道：在片段起始时刻触发 <see cref="GPUParticleSystem"/> 发射器， / 片段结束时停止。与 GPU 粒子系统对接。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override TrackType Type` | 734 |  |
| `GPUParticleSystem? ParticleSystem` | 737 | summary>GPU 粒子系统引用。</summary> |
| `int EmitterIndex` | 739 | summary>发射器索引（在粒子系统中注册的发射器下标）。</summary> |
| `float BurstCount = 50f` | 741 | summary>触发时的脉冲数量。</summary> |
| `override void Evaluate(float sequenceTime, float deltaTime)` | 745 |  |
| `override void Reset()` | 771 |  |

#### `YamaEngine.Animation.SceneTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:777`
- 继承/泛型尾缀：`: SequencerTrack`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 场景轨道：在片段激活区间内显隐目标实体/组件，实现"出场/退场"。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override TrackType Type` | 779 |  |
| `readonly List<int> TargetEntityIds = new()` | 782 | summary>目标实体 ID 列表。</summary> |
| `EntityComponentSystem? Ecs` | 784 | summary>ECS 引用。</summary> |
| `string ComponentTypeName = string.Empty` | 786 | summary>组件类型名（用于按组件粒度显隐；为空则按实体可见性）。</summary> |
| `override void Evaluate(float sequenceTime, float deltaTime)` | 788 |  |

#### `YamaEngine.Animation.SubSequenceTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:812`
- 继承/泛型尾缀：`: SequencerTrack`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 子序列轨道：嵌套引用另一个 <see cref="LevelSequence"/>。子序列的时间 / 相对父序列偏移与缩放，形成时间轴树。支持任意层级嵌套。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override TrackType Type` | 814 |  |
| `LevelSequence? SubSequence` | 817 | summary>被引用的子序列。</summary> |
| `SequencerPlayer? SubPlayer` | 819 | summary>子序列播放器（由父播放器驱动其 Update）。</summary> |
| `override void Evaluate(float sequenceTime, float deltaTime)` | 821 |  |
| `override void Reset()` | 845 |  |

#### `YamaEngine.Animation.LevelSequence`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:856`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 关卡序列。一段完整的可播放"电影"，由若干轨道组成，拥有统一的时间轴 / （起始/结束/帧率）。可被 <see cref="SubSequenceTrack"/> 嵌套引用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id = Guid.NewGuid()` | 859 | summary>序列 GUID（用于资产引用与去重）。</summary> |
| `string Name = "LevelSequence"` | 861 | summary>序列显示名称。</summary> |
| `readonly List<SequencerTrack> Tracks = new()` | 863 | summary>轨道列表。</summary> |
| `float StartTime` | 865 | summary>序列起始时间（秒）。</summary> |
| `float EndTime = 10f` | 867 | summary>序列结束时间（秒）。</summary> |
| `float FrameRate = 30f` | 869 | summary>序列目标帧率（用于渲染到视频与帧对齐）。</summary> |
| `float Duration` | 872 | summary>序列总时长。</summary> |
| `IEnumerable<SequencerTrack> GetTracks<T>() where T : SequencerTrack` | 875 | summary>按类型查找所有轨道。</summary> |
| `T AddTrack<T>(string name) where T : SequencerTrack, new()` | 881 | summary>添加轨道。</summary> |
| `void ResetAll()` | 889 | summary>把所有轨道重置到初始状态。</summary> |

#### `YamaEngine.Animation.SequencerPlayer`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:903`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 序列播放器。负责时间轴推进、播放/暂停/停止/跳转/循环、变速播放， / 并在每帧把当前时间分发给所有轨道求值。这是序列器的"心脏"。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LevelSequence Sequence` | 906 | summary>正在播放的序列。</summary> |
| `SequencerPlaybackState State = SequencerPlaybackState.Stopped` | 908 | summary>播放状态。</summary> |
| `SequencerLoopMode LoopMode = SequencerLoopMode.None` | 910 | summary>循环模式。</summary> |
| `float PlaybackRate = 1f` | 912 | summary>播放速率（&gt;0 正向，&lt;0 反向，1 为原速）。</summary> |
| `float CurrentTime` | 915 | summary>当前播放头时间（秒）。</summary> |
| `bool IsPlaying` | 917 | summary>是否正在播放。</summary> |
| `bool IsFinished` | 919 | summary>是否已结束（Hold/None 模式下到达末尾）。</summary> |
| `event Action<float>? OnTimeChanged` | 922 | summary>每帧播放头跨越事件，订阅者可做 UI 刷新。</summary> |
| `event Action? OnFinished` | 924 | summary>序列播放结束事件。</summary> |
| `SequencerPlayer(LevelSequence sequence)` | 926 |  |
| `void Play()` | 929 | summary>从起始位置开始播放。</summary> |
| `void Pause()` | 937 | summary>暂停播放。</summary> |
| `void Resume()` | 940 | summary>从暂停恢复。</summary> |
| `void Stop()` | 943 | summary>停止播放并重置。</summary> |
| `void Seek(float time)` | 952 | summary>跳转到指定时间（秒）。会重置事件触发标志以避免漏触发。</summary> |
| `void Update(float deltaTime)` | 960 | summary>每帧推进。由引擎主循环调用。</summary> |

#### `YamaEngine.Animation.SequenceRecorder`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:1011`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 序列录制器。把运行时对象变换/属性以固定帧率采样并烘焙为关键帧， / 写入指定轨道，实现"边玩边录"。常用于游戏内动画采集与回放。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CaptureRate = 60f` | 1014 | summary>录制帧率。</summary> |
| `bool IsRecording` | 1016 | summary>是否正在录制。</summary> |
| `SequenceRecorder(SequencerPlayer player)` | 1025 |  |
| `void RegisterTransform(EntityComponentSystem ecs, int entityId, TransformTrack track)` | 1032 | summary>注册一个变换录制源：把实体每帧变换写入指定 TransformTrack。</summary> |
| `void Start()` | 1038 | summary>开始录制。</summary> |
| `void Stop()` | 1046 | summary>停止录制。</summary> |
| `void Update(float deltaTime)` | 1053 | summary>每帧调用：按固定间隔采样并写入关键帧。</summary> |

#### `YamaEngine.Animation.MovieRenderer`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:1083`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 渲染到视频。锁定序列帧率，逐帧推进播放器、触发渲染管线回读， / 把每帧颜色缓冲落盘为图像序列（PNG/EXR），供后期合成或编码为视频。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string OutputDirectory = "MovieFrames"` | 1086 | summary>输出目录。</summary> |
| `string ImageFormat = "png"` | 1088 | summary>输出图像格式。</summary> |
| `bool EnableAA = true` | 1090 | summary>是否启用抗锯齿（通过 TSR/MSAA）。</summary> |
| `int Width = 1920` | 1092 | summary>渲染分辨率宽。</summary> |
| `int Height = 1080` | 1094 | summary>渲染分辨率高。</summary> |
| `Action<int, int>? OnRenderFrame` | 1101 | summary>每帧渲染回调：由渲染系统把当前画面绘制到给定 RTV。</summary> |
| `MovieRenderer(RHIDevice? device)` | 1103 |  |
| `void Render(SequencerPlayer player)` | 1109 | summary> |
| `void Dispose()` | 1261 |  |

#### `YamaEngine.Animation.FbxAnimationExporter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:1278`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / FBX 动画导出器。把 TransformTrack 的位置/旋转/缩放曲线烘焙为 / 标准 FBX 动画片段（以 ASCII FBX 格式写出 AnimCurve 节点），

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Export(TransformTrack track, string path, float frameRate = 30f)` | 1286 | summary> |

#### `YamaEngine.Animation.SequencerSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Animation/SequencerSystem.cs:1394`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 序列器顶层系统。管理所有活跃序列与播放器、录制器、离线渲染器， / 并提供序列资产注册与按名查找。由引擎主循环每帧调用 <see cref="Update"/>。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDevice? Device` | 1404 | summary>RHI 设备（用于离线渲染回读）。</summary> |
| `EntityComponentSystem? Ecs` | 1406 | summary>ECS 引用（用于变换/场景轨道默认绑定）。</summary> |
| `AudioSystem? Audio` | 1408 | summary>音频系统引用。</summary> |
| `GPUParticleSystem? Particles` | 1410 | summary>GPU 粒子系统引用。</summary> |
| `void RegisterSequence(LevelSequence seq)` | 1413 | summary>注册一个关卡序列。</summary> |
| `LevelSequence? GetSequence(Guid id)` | 1416 | summary>按 GUID 查找序列。</summary> |
| `LevelSequence? GetSequenceByName(string name)` | 1420 | summary>按名查找序列。</summary> |
| `SequencerPlayer CreatePlayer(LevelSequence seq)` | 1428 | summary>为指定序列创建播放器并加入活跃列表。</summary> |
| `SequenceRecorder CreateRecorder(SequencerPlayer player)` | 1436 | summary>为指定播放器创建录制器。</summary> |
| `MovieRenderer CreateMovieRenderer()` | 1444 | summary>创建离线渲染器。</summary> |
| `void RemovePlayer(SequencerPlayer player)` | 1447 | summary>移除播放器。</summary> |
| `void Update(float deltaTime)` | 1452 | summary> |
| `void StopAll()` | 1461 | summary>停止所有播放与录制。</summary> |
| `void BindTrackDefaults(SequencerTrack track)` | 1470 | summary> |

### 源文件 `YamaEngine/Animation/SkinnedMeshAnimatorComponent.cs`

该文件 53 行；下列 1 个类型声明。
文件级 using（3）：`System`, `YamaEngine.Assets`, `YamaEngine.Skinning`

#### `YamaEngine.Animation.SkinnedMeshAnimatorComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Animation/SkinnedMeshAnimatorComponent.cs:18`
- 继承/泛型尾缀：`: IAssetComponent`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / 场景对象的蒙皮动画组件。包含骨骼骨架和当前播放的动画片段引用。 / 由 <see cref="AnimationRuntime"/> 统一更新，结果写入 <see cref="CurrentBoneMatrices"/>。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 20 |  |
| `Skeleton? Skeleton` | 23 | summary>骨骼骨架（通常在模型导入时创建）。</summary> |
| `AnimationClip? AnimationClip` | 26 | summary>默认动画片段（可在运行时替换）。</summary> |
| `string CurrentStateName` | 29 | summary>当前动画状态名。</summary> |
| `bool AutoPlay` | 32 | summary>是否自动播放。</summary> |
| `bool IsRegistered` | 35 | summary>是否已在运行时注册到 AnimationRuntime。</summary> |
| `System.Numerics.Matrix4x4[]? CurrentBoneMatrices` | 41 | summary> |
| `void Update(float deltaTime, SceneObject owner)` | 47 | summary> |

### 源文件 `YamaEngine/Animation/TweenEngine.cs`

该文件 359 行；下列 8 个类型声明。
文件级 using（2）：`System.Collections.Generic`, `YamaEngine.Core`

#### `YamaEngine.Animation.TweenEngine`

- 类别：`public static class`
- 声明位置：`YamaEngine/Animation/TweenEngine.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Animation`
- 源码注释摘要：summary> / Lightweight tween engine for value interpolation over time. / Supports easing functions, looping, ping-pong, chaining, and custom curves.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int ActiveCount` | 20 | summary>Total active tweens.</summary> |
| `static void Update(double deltaTime)` | 23 | summary>Update all active tweens. Call from main loop.</summary> |
| `static void KillAll()` | 73 | summary>Kill all active tweens.</summary> |
| `static void KillWhere(Func<ITween, bool> predicate)` | 81 | summary>Kill tweens matching a predicate.</summary> |
| `static ITween To(float from, float to, float duration, Action<float> onUpdate)` | 88 |  |
| `static ITween FromTo(float from, float to, float duration, Action<float> onUpdate)` | 97 |  |
| `static ITween To(System.Numerics.Vector2 from, System.Numerics.Vector2 to, float duration, Action<System.Numerics.Vector2> onUpdate)` | 103 |  |
| `static ITween To(System.Numerics.Vector3 from, System.Numerics.Vector3 to, float duration, Action<System.Numerics.Vector3> onUpdate)` | 112 |  |
| `static ITween To(System.Numerics.Vector4 from, System.Numerics.Vector4 to, float duration, Action<System.Numerics.Vector4> onUpdate)` | 121 |  |
| `static ITween Color(System.Numerics.Vector4 from, System.Numerics.Vector4 to, float duration, Action<System.Numerics.Vector4> onUpdate)` | 134 |  |
| `static ITween Delay(float seconds, Action onComplete)` | 143 |  |

#### `YamaEngine.Animation.Easing`

- 类别：`public static class`
- 声明位置：`YamaEngine/Animation/TweenEngine.cs:172`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Linear(float t)` | 174 |  |
| `static float QuadIn(float t)` | 175 |  |
| `static float QuadOut(float t)` | 176 |  |
| `static float QuadInOut(float t)` | 177 |  |
| `static float CubicIn(float t)` | 178 |  |
| `static float CubicOut(float t)` | 179 |  |
| `static float CubicInOut(float t)` | 180 |  |
| `static float SineIn(float t)` | 181 |  |
| `static float SineOut(float t)` | 182 |  |
| `static float SineInOut(float t)` | 183 |  |
| `static float ExpoIn(float t)` | 184 |  |
| `static float ExpoOut(float t)` | 185 |  |
| `static float BounceOut(float t)` | 186 |  |
| `static float ElasticOut(float t)` | 193 |  |
| `static float Apply(string name, float t)` | 199 |  |

#### `YamaEngine.Animation.ITween`

- 类别：`public interface`
- 声明位置：`YamaEngine/Animation/TweenEngine.cs:219`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Animation`

#### `YamaEngine.Animation.BaseTween`

- 类别：`internal abstract class`
- 声明位置：`YamaEngine/Animation/TweenEngine.cs:235`
- 继承/泛型尾缀：`: ITween`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 237 |  |
| `bool Paused` | 238 |  |
| `bool Completed` | 239 |  |
| `bool Reverse` | 240 |  |
| `bool YoYo` | 241 |  |
| `int LoopCount` | 242 |  |
| `float Duration` | 243 |  |
| `string Easing` | 244 |  |
| `Action? OnComplete` | 245 |  |
| `Action? OnStart` | 246 |  |
| `Action? OnCancel` | 247 |  |
| `float Delay` | 248 |  |
| `object? UserData` | 249 |  |
| `float _elapsed` | 251 |  |
| `bool _started` | 252 |  |
| `float _delayRemaining` | 253 |  |
| `virtual void Advance(float dt)` | 255 |  |
| `abstract void Invoke()` | 280 |  |
| `virtual void Reset()` | 282 |  |
| `void Cancel()` | 290 |  |

#### `YamaEngine.Animation.FloatTween`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Animation/TweenEngine.cs:297`
- 继承/泛型尾缀：`: BaseTween`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float From, To` | 299 |  |
| `Action<float>? OnUpdate` | 300 |  |
| `override void Invoke()` | 302 |  |

#### `YamaEngine.Animation.Vector2Tween`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Animation/TweenEngine.cs:311`
- 继承/泛型尾缀：`: BaseTween`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `System.Numerics.Vector2 From, To` | 313 |  |
| `Action<System.Numerics.Vector2>? OnUpdate` | 314 |  |
| `override void Invoke()` | 316 |  |

#### `YamaEngine.Animation.Vector3Tween`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Animation/TweenEngine.cs:327`
- 继承/泛型尾缀：`: BaseTween`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `System.Numerics.Vector3 From, To` | 329 |  |
| `Action<System.Numerics.Vector3>? OnUpdate` | 330 |  |
| `override void Invoke()` | 332 |  |

#### `YamaEngine.Animation.Vector4Tween`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Animation/TweenEngine.cs:343`
- 继承/泛型尾缀：`: BaseTween`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `System.Numerics.Vector4 From, To` | 345 |  |
| `Action<System.Numerics.Vector4>? OnUpdate` | 346 |  |
| `override void Invoke()` | 348 |  |

