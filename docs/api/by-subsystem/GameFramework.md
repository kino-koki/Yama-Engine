# API 参考 · GameFramework

> 源码目录 `GameFramework` 下 19 个 C# 文件、77 个类型声明、726 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 19 |
| 类型声明 | 77 |
| 公开/受保护成员 | 726 |
| 带 XML/行注释的类型 | 72 |
| 源码行数（含注释与空行） | 7022 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.GameFramework` — 77 个类型

## 类型与成员

### 源文件 `YamaEngine/GameFramework/Actor.cs`

该文件 393 行；下列 2 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`, `YamaEngine.Gameplay`

#### `YamaEngine.GameFramework.ActorLifecyclePhase`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/Actor.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>Actor 生命周期状态。</summary>

#### `YamaEngine.GameFramework.Actor`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/Actor.cs:37`
- 继承/泛型尾缀：`: YamaEngine.Gameplay.Actor`
- 公开/受保护成员：48
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 所有运行时游戏对象的基类。提供 Tick、生命周期、组件聚合、变换层级与网络复制。 / 继承自运行时核心的 Gameplay.Actor，从而可作为 GameplayWorld 的 Actor 注册/查找/销毁。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `new Guid Id` | 42 | summary>全局唯一标识。</summary> |
| `new string Name` | 45 | summary>显示名称。</summary> |
| `HashSet<string> ActorTags` | 48 | summary>标签集合 (类似 Unity Tag / UE Tag)。</summary> |
| `new Vector3 Position` | 53 | summary>世界位置。</summary> |
| `new Quaternion Rotation` | 60 | summary>世界旋转 (四元数)。</summary> |
| `new Vector3 Scale` | 67 | summary>世界缩放。</summary> |
| `SceneComponent RootComponent` | 78 | summary>根组件 (SceneComponent 层级根)。</summary> |
| `ActorLifecyclePhase LifecyclePhase` | 83 | summary>当前生命周期阶段。</summary> |
| `bool HasBegunPlay` | 86 | summary>是否已开始运行 (BeginPlay 已调用)。</summary> |
| `new bool TickEnabled` | 89 | summary>是否启用 Tick。</summary> |
| `int TickGroup` | 92 | summary>Tick 组 (用于控制更新顺序)。</summary> |
| `new GameplayWorld World` | 95 | summary>所属世界引用。</summary> |
| `Actor AttachParent` | 100 | summary>父 Actor。</summary> |
| `readonly List<Actor> AttachedChildren = new List<Actor>()` | 103 | summary>子 Actor 列表。</summary> |
| `bool IsReplicated` | 108 | summary>是否启用网络复制。</summary> |
| `Dictionary<string, string> ReplicatedProperties` | 111 | summary>需要复制的属性字典 (属性名 -> 当前值字符串)。</summary> |
| `new IReadOnlyList<ActorComponent> Components` | 119 | summary>只读组件列表。</summary> |
| `event Action<Actor> OnTransformChangedEvent` | 124 | summary>变换变化事件 (位置/旋转/缩放改变时触发)。</summary> |
| `event Action<Actor> OnDestroying` | 127 | summary>销毁前事件。</summary> |
| `new Matrix4x4 GetWorldMatrix()` | 132 | summary>计算世界矩阵 (SRT)。</summary> |
| `Vector3 GetForward()` | 140 | summary>获取前向向量。</summary> |
| `Vector3 GetRight()` | 143 | summary>获取右向向量。</summary> |
| `Vector3 GetUp()` | 146 | summary>获取上向向量。</summary> |
| `Vector3 GetActorLocation()` | 149 | summary>获取世界位置 (如果有根组件则同步)。</summary> |
| `void SetActorLocation(Vector3 newLocation)` | 152 | summary>设置世界位置。</summary> |
| `void SetActorRotation(Quaternion newRotation)` | 161 | summary>设置世界旋转。</summary> |
| `void SetActorScale(Vector3 newScale)` | 170 | summary>设置世界缩放。</summary> |
| `bool HasTag(string tag)` | 181 | summary>判断是否拥有指定标签。</summary> |
| `void AddTag(string tag)` | 184 | summary>添加标签。</summary> |
| `void RemoveTag(string tag)` | 187 | summary>移除标签。</summary> |
| `void AttachToActor(Actor parent, string socketName = null)` | 192 | summary>挂载到父 Actor (类似 UE AttachToActor)。</summary> |
| `void DetachFromActor()` | 206 | summary>从父 Actor 分离。</summary> |
| `virtual void OnAttached(Actor parent, string socketName)` | 216 | summary>挂载时回调。</summary> |
| `virtual void OnDetached(Actor previousParent)` | 219 | summary>分离时回调。</summary> |
| `new T AddComponent<T>() where T : ActorComponent, new()` | 224 | summary>添加组件 (类似 Unity AddComponent&lt;T&gt;)。</summary> |
| `ActorComponent AttachComponent(ActorComponent component)` | 231 | summary>附加已创建的组件。</summary> |
| `new T GetComponent<T>() where T : ActorComponent` | 250 | summary>获取首个指定类型的组件。</summary> |
| `new T[] GetComponents<T>() where T : ActorComponent` | 258 | summary>获取所有指定类型的组件。</summary> |
| `bool RemoveComponent(ActorComponent component)` | 267 | summary>移除组件。</summary> |
| `bool RemoveComponent<T>() where T : ActorComponent` | 282 | summary>按类型移除组件。</summary> |
| `virtual void OnInitialize()` | 364 | summary>初始化时调用 (组件初始化之后)。</summary> |
| `virtual void OnBeginPlay()` | 367 | summary>游戏开始时调用。</summary> |
| `virtual void OnTick(float deltaTime)` | 370 | summary>每帧调用。</summary> |
| `virtual void OnEndPlay()` | 373 | summary>游戏结束时调用。</summary> |
| `virtual void OnTransformChanged()` | 376 | summary>变换变化时调用。</summary> |
| `virtual void OnEditorSelected()` | 384 | summary>编辑器选中时调用。</summary> |
| `virtual void OnEditorTransformChanged()` | 387 | summary>编辑器变换变化时调用。</summary> |
| `override string ToString()` | 391 |  |

### 源文件 `YamaEngine/GameFramework/ActorComponent.cs`

该文件 147 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.GameFramework.ActorComponent`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/GameFramework/ActorComponent.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / Actor 组件的基类。有状态、可 Tick 的 OOP 组件， / 区别于 ECS 中的轻量 IComponent 结构体。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 25 | summary>全局唯一标识。</summary> |
| `string Name` | 28 | summary>组件显示名称。</summary> |
| `Actor Owner` | 33 | summary>所属 Actor。</summary> |
| `T GetOwner<T>() where T : Actor` | 36 | summary>获取拥有者并转为指定类型。</summary> |
| `bool IsActive` | 41 | summary>是否已激活。</summary> |
| `void SetActive(bool active)` | 44 | summary>设置启用/禁用状态。</summary> |
| `bool TickEnabled` | 57 | summary>是否启用 Tick。</summary> |
| `bool HasBeenInitialized` | 62 | summary>是否已初始化。</summary> |
| `bool HasBegunPlay` | 65 | summary>是否已调用 BeginPlay。</summary> |
| `virtual void OnInitialize()` | 112 | summary>初始化时调用。</summary> |
| `virtual void OnBeginPlay()` | 115 | summary>游戏开始时调用。</summary> |
| `virtual void OnTick(float deltaTime)` | 118 | summary>每帧调用。</summary> |
| `virtual void OnEndPlay()` | 121 | summary>游戏结束/组件移除时调用。</summary> |
| `virtual void OnUninitialize()` | 124 | summary>反初始化时调用。</summary> |
| `virtual void OnEnabled()` | 127 | summary>启用时调用。</summary> |
| `virtual void OnDisabled()` | 130 | summary>禁用时调用。</summary> |
| `Vector3 GetWorldLocation()` | 135 | summary>获取世界位置 (从拥有者 Actor)。</summary> |
| `Quaternion GetWorldRotation()` | 138 | summary>获取世界旋转 (从拥有者 Actor)。</summary> |
| `Vector3 GetWorldScale()` | 141 | summary>获取世界缩放 (从拥有者 Actor)。</summary> |
| `override string ToString()` | 145 |  |

### 源文件 `YamaEngine/GameFramework/AnimationPlayerReal.cs`

该文件 409 行；下列 10 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Core`

#### `YamaEngine.GameFramework.AnimationTrackType`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/AnimationPlayerReal.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>动画轨道类型（对应 Godot 的 track type）。</summary>

#### `YamaEngine.GameFramework.FloatKeyframe`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/AnimationPlayerReal.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>通用浮点关键帧。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 34 |  |
| `float Value` | 35 |  |
| `FloatKeyframe()` | 36 |  |
| `FloatKeyframe(float time, float value)` | 37 |  |

#### `YamaEngine.GameFramework.AnimationTrack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/AnimationPlayerReal.cs:44`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 单条动画轨道：类型 + 关键帧列表（按时间升序）。 / Value 轨道额外携带属性名，便于回调识别。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimationTrackType Type` | 46 |  |
| `string PropertyName` | 48 | summary>Value 轨道的属性名（其它类型可空）。</summary> |
| `List<FloatKeyframe> Keys` | 49 |  |
| `AnimationTrack(AnimationTrackType type, string property = "")` | 51 |  |
| `void AddKey(float time, float value)` | 57 |  |
| `float SampleFloat(float time)` | 63 |  |

#### `YamaEngine.GameFramework.VectorKeyframeReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/AnimationPlayerReal.cs:82`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>向量关键帧（位移/缩放轨道用）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 84 |  |
| `Vector3 Value` | 85 |  |
| `VectorKeyframeReal()` | 86 |  |
| `VectorKeyframeReal(float time, Vector3 value)` | 87 |  |

#### `YamaEngine.GameFramework.QuatKeyframeReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/AnimationPlayerReal.cs:91`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>旋转关键帧（四元数，球面插值）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 93 |  |
| `Quaternion Value` | 94 |  |
| `QuatKeyframeReal()` | 95 |  |
| `QuatKeyframeReal(float time, Quaternion value)` | 96 |  |

#### `YamaEngine.GameFramework.VectorAnimationTrack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/AnimationPlayerReal.cs:102`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 向量/旋转轨道：与 FloatKeyframe 轨道分离，避免类型混用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimationTrackType Type` | 104 |  |
| `List<VectorKeyframeReal> Keys` | 105 |  |
| `VectorAnimationTrack(AnimationTrackType type)` | 107 |  |
| `void AddKey(float time, Vector3 value)` | 109 |  |
| `Vector3 Sample(float time)` | 115 |  |

#### `YamaEngine.GameFramework.RotationAnimationTrack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/AnimationPlayerReal.cs:133`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.GameFramework`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<QuatKeyframeReal> Keys` | 135 |  |
| `void AddKey(float time, Quaternion value)` | 137 |  |
| `Quaternion Sample(float time)` | 143 |  |

#### `YamaEngine.GameFramework.AnimationResource`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/AnimationPlayerReal.cs:164`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 动画资源：命名 + 时长 + 一组轨道。对应 Godot 的 Animation。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 166 |  |
| `float Length` | 167 |  |
| `bool Loop` | 168 |  |
| `List<AnimationTrack> FloatTracks` | 170 |  |
| `List<VectorAnimationTrack> VectorTracks` | 171 |  |
| `List<RotationAnimationTrack> RotationTracks` | 172 |  |
| `AnimationResource()` | 174 |  |
| `AnimationResource(string name, float length, bool loop = false)` | 175 |  |
| `AnimationTrack AddFloatTrack(string property)` | 180 |  |
| `VectorAnimationTrack AddVectorTrack(AnimationTrackType type)` | 187 |  |
| `RotationAnimationTrack AddRotationTrack()` | 194 |  |

#### `YamaEngine.GameFramework.AnimationPlayerReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/AnimationPlayerReal.cs:224`
- 继承/泛型尾缀：`: ComponentReal`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 动画播放器节点：播放命名 Animation 并驱动宿主 TransformReal。 / 用法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string CurrentAnimation` | 237 | summary>当前动画名（无则空串）。</summary> |
| `bool IsPlaying` | 240 | summary>是否正在播放（暂停时仍算 playing 但不推进）。</summary> |
| `bool IsPaused` | 243 | summary>是否暂停。</summary> |
| `float CurrentPosition` | 246 | summary>当前播放位置（秒）。</summary> |
| `float CurrentLength` | 249 | summary>当前动画时长（秒，无动画为 0）。</summary> |
| `float SpeedScale` | 252 | summary>播放速度倍率。</summary> |
| `int FinishedCount` | 259 | summary>animation_finished 信号累计触发次数（仅非循环动画播完时）。</summary> |
| `int AnimationCount` | 262 | summary>已注册的动画数量。</summary> |
| `AnimationPlayerReal()` | 264 |  |
| `void AddAnimation(AnimationResource animation)` | 267 | summary>注册一个动画（按 Name 索引，重名覆盖）。</summary> |
| `bool HasAnimation(string name)` | 274 | summary>是否包含指定动画。</summary> |
| `AnimationResource GetAnimation(string name)` | 277 | summary>取指定动画（不存在抛 KeyNotFound）。</summary> |
| `void Play(string name, float fromPosition = 0f)` | 285 | summary>开始播放指定动画（从头或指定位置）。</summary> |
| `void Stop()` | 296 | summary>停止播放（复位到 0，清除队列）。</summary> |
| `void Pause()` | 306 | summary>暂停（保持 position，IsPlaying 仍 true）。</summary> |
| `void Resume()` | 312 | summary>恢复播放。</summary> |
| `void Seek(float position)` | 315 | summary>跳转到指定时间并立即应用该时刻的姿态（不改变播放状态）。</summary> |
| `void QueueAnimation(string name)` | 323 | summary>把动画排入队列：当前播完后自动接播（非循环）。</summary> |
| `override void Update(float dt)` | 333 | summary> |

#### `YamaEngine.GameFramework.ValueChangedArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/AnimationPlayerReal.cs:403`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>Value 轨道触发时携带的参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Property` | 405 |  |
| `float Value` | 406 |  |
| `ValueChangedArgs(string property, float value)` | 407 |  |

### 源文件 `YamaEngine/GameFramework/Controller.cs`

该文件 311 行；下列 4 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.GameFramework.Controller`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/GameFramework/Controller.cs:19`
- 继承/泛型尾缀：`: Actor`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / Controller 抽象基类 —— 决定一个 Pawn 接受什么输入/AI 决策。 / 是"灵魂"，Pawn 是"躯体"。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Pawn PossessedPawn` | 24 | summary>当前控制的 Pawn。</summary> |
| `bool HasPawn` | 27 | summary>是否拥有 Pawn。</summary> |
| `virtual void Possess(Pawn pawn)` | 32 | summary>占据一个 Pawn (类似 UE Possess)。</summary> |
| `virtual void UnPossess()` | 43 | summary>释放当前 Pawn (类似 UE UnPossess)。</summary> |
| `virtual void OnPossess(Pawn pawn)` | 53 | summary>占据时回调。</summary> |
| `virtual void OnUnPossess(Pawn pawn)` | 56 | summary>释放时回调。</summary> |

#### `YamaEngine.GameFramework.PlayerController`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/Controller.cs:63`
- 继承/泛型尾缀：`: Controller`
- 公开/受保护成员：31
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 由本地/网络玩家操控的 PlayerController。 / 负责输入绑定、视角控制与 Camera 管理。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool BlockInput` | 68 | summary>是否阻止输入处理。</summary> |
| `InputComponent InputComponent` | 71 | summary>输入组件 (管理 Action/Axis 映射)。</summary> |
| `bool IsLocalPlayer` | 74 | summary>本地玩家标记。</summary> |
| `bool IsRemotePlayer` | 77 | summary>网络玩家标记。</summary> |
| `int PlayerIndex` | 80 | summary>玩家索引 (0 = 第一个玩家)。</summary> |
| `string PlayerName` | 83 | summary>玩家名称。</summary> |
| `PlayerStateData PlayerStateRef` | 88 | summary>玩家状态数据引用 (分数/击杀/死亡等)。</summary> |
| `int Team` | 91 | summary>玩家所在队伍索引 (-1 表示无队伍)。</summary> |
| `bool IsAlive` | 94 | summary>玩家是否存活。</summary> |
| `Actor ViewTarget` | 99 | summary>当前视角目标。</summary> |
| `float ViewBlendTime` | 102 | summary>视角混合进度 (0~1)。</summary> |
| `float ViewBlendDuration` | 105 | summary>视角混合持续时间。</summary> |
| `CameraManager CameraManager` | 108 | summary>相机管理器。</summary> |
| `float ControlYaw` | 113 | summary>控制旋转 (偏航, 用于视角旋转)。</summary> |
| `float ControlPitch` | 116 | summary>控制旋转 (俯仰, 用于视角旋转)。</summary> |
| `Vector2 LookSensitivity` | 119 | summary>鼠标/摇杆灵敏度 (X=水平, Y=垂直)。</summary> |
| `override void OnInitialize()` | 123 |  |
| `virtual void SetupInputComponent()` | 137 | summary> |
| `void ProcessInput(float deltaTime)` | 155 | summary>处理输入命令 (由游戏循环每帧调用)。</summary> |
| `virtual void OnJumpAction()` | 162 |  |
| `virtual void OnFireAction()` | 168 |  |
| `virtual void OnInteractAction()` | 173 |  |
| `virtual void OnRunAction()` | 178 |  |
| `virtual void OnMoveXAxis(float value)` | 186 |  |
| `virtual void OnMoveYAxis(float value)` | 192 |  |
| `virtual void OnLookXAxis(float value)` | 198 |  |
| `virtual void OnLookYAxis(float value)` | 204 |  |
| `Actor GetViewTarget()` | 216 | summary>获取当前视角目标。默认返回持有 Pawn, 否则返回自身。</summary> |
| `void SetViewTarget(Actor newTarget, float blendTime = 0.5f)` | 224 | summary>设置视角目标 (支持平滑混合)。</summary> |
| `override void OnPossess(Pawn pawn)` | 233 |  |
| `override void OnUnPossess(Pawn pawn)` | 242 |  |

#### `YamaEngine.GameFramework.AIController`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/Controller.cs:253`
- 继承/泛型尾缀：`: Controller`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / AI 控制器 (类似 UE AIController)。 / 由行为树/状态树驱动 Pawn 的行为。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string BehaviorTreePath` | 256 | summary>行为树资产路径。</summary> |
| `PawnSensingComponent SensingComponent` | 259 | summary>AI 感知组件。</summary> |
| `Actor CurrentTarget` | 262 | summary>当前目标 Actor。</summary> |
| `Vector3[] PatrolPoints` | 265 | summary>巡逻点列表。</summary> |
| `int CurrentPatrolIndex` | 268 | summary>当前巡逻索引。</summary> |
| `override void OnInitialize()` | 270 |  |
| `void MoveToLocation(Vector3 location, float acceptanceRadius = 1f)` | 278 | summary>设置 AI 移动到目标位置。</summary> |
| `void MoveToActor(Actor target, float acceptanceRadius = 1f)` | 289 | summary>设置 AI 追逐目标。</summary> |
| `void PatrolNext()` | 296 | summary>巡逻到下一个巡逻点。</summary> |

#### `YamaEngine.GameFramework.CameraManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/Controller.cs:308`
- 继承/泛型尾缀：`: ActorComponent`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 相机管理器占位组件。由 Controller 持有并作为 ActorComponent 挂载， / 具体相机机制由渲染层实现。

### 源文件 `YamaEngine/GameFramework/DeferredCallQueue.cs`

该文件 94 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.GameFramework.DeferredCallQueue`

- 类别：`public static class`
- 声明位置：`YamaEngine/GameFramework/DeferredCallQueue.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 延迟调用队列。CallDeferred 排队，Flush 在帧末统一执行并清空。 / 线程不安全（游戏主线程专用）；Flush 中新排入的调用留到下次 Flush

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int PendingCount` | 26 | summary>当前排队的延迟调用数量。</summary> |
| `static bool IsFlushing` | 29 | summary>是否正在 Flush 中（回调内可检测）。</summary> |
| `static void CallDeferred(Action action)` | 35 | summary> |
| `static void CallDeferred<T>(Action<T> action, T arg)` | 44 | summary> |
| `static void Flush()` | 56 | summary> |
| `static void Clear()` | 87 | summary>清空队列（不执行）。用于场景销毁/测试重置。</summary> |

### 源文件 `YamaEngine/GameFramework/GameMode.cs`

该文件 757 行；下列 5 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.GameFramework.MatchState`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/GameMode.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>匹配状态。</summary>

#### `YamaEngine.GameFramework.GameResult`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/GameMode.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>游戏结果。</summary>

#### `YamaEngine.GameFramework.WaveConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/GameMode.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>波次配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int WaveNumber` | 50 | summary>波次编号 (从 1 开始)。</summary> |
| `int EnemyCount` | 53 | summary>本波次生成的敌人数量。</summary> |
| `List<string> EnemyTypes` | 56 | summary>本波次生成的敌人类型列表 (类名或预制体路径)。</summary> |
| `float DelayBeforeWave` | 59 | summary>本波次之间间隔时间 (秒)。</summary> |
| `float DelayAfterWave` | 62 | summary>本波次生成完成后的延迟 (秒) 才进入下一波。</summary> |
| `string SpawnTag` | 65 | summary>生成位置标签 (按 PlayerStart 标签匹配)。</summary> |

#### `YamaEngine.GameFramework.WaveManager`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/GameMode.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>波次管理器 (管理敌人波次生成与状态)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<WaveConfig> Waves` | 72 | summary>所有波次配置。</summary> |
| `int CurrentWaveIndex` | 75 | summary>当前波次索引 (从 0 开始)。</summary> |
| `int RemainingEnemies` | 78 | summary>当前波次剩余敌人数量。</summary> |
| `int TotalEnemiesSpawned` | 81 | summary>总敌人数 (已生成计数)。</summary> |
| `bool AllWavesCompleted` | 84 | summary>是否所有波次已完成。</summary> |
| `bool IsSpawning` | 87 | summary>是否正在生成中。</summary> |
| `float WaveTimer` | 90 | summary>波次间计时器。</summary> |
| `event Action<int, int>? OnWaveStarted` | 93 | summary>波次开始事件。(波次编号, 敌人数)</summary> |
| `event Action<int>? OnWaveCompleted` | 96 | summary>波次完成事件。(波次编号)</summary> |
| `event Action? OnAllWavesCompleted` | 99 | summary>所有波次完成事件。</summary> |
| `void AddWave(WaveConfig config)` | 102 | summary>添加波次配置。</summary> |
| `WaveConfig? StartNextWave()` | 108 | summary>开始下一波。</summary> |
| `void NotifyEnemyKilled()` | 129 | summary>通知一个敌人被消灭。</summary> |
| `WaveConfig? GetCurrentWave()` | 147 | summary>获取当前波次配置。</summary> |
| `int TotalWaves` | 154 | summary>获取总波次数。</summary> |
| `int CurrentWaveNumber` | 157 | summary>当前波次编号 (从 1 开始, 0=未开始)。</summary> |
| `void Reset()` | 160 | summary>重置波次系统。</summary> |

#### `YamaEngine.GameFramework.GameMode`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/GameMode.cs:177`
- 继承/泛型尾缀：`: Actor`
- 公开/受保护成员：67
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 游戏模式 —— 定义游戏规则的核心类。 / 全局单例 (Instance)，每个 GameplayWorld 持有唯一实例。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameMode? Instance` | 182 | summary>全局 GameMode 实例。</summary> |
| `Type DefaultPawnType` | 187 | summary>默认 Pawn 类。</summary> |
| `Type DefaultPlayerControllerType` | 190 | summary>默认 PlayerController 类。</summary> |
| `Type DefaultGameStateType` | 193 | summary>默认 GameState 类。</summary> |
| `Type? DefaultHUDType` | 196 | summary>默认 HUD 类。</summary> |
| `Type? DefaultPlayerStateType` | 199 | summary>默认 PlayerState 类。</summary> |
| `Type? DefaultAIControllerType` | 202 | summary>默认 AI Controller 类。</summary> |
| `Func<Pawn>? DefaultPawnFactory` | 205 | summary>默认 Pawn 工厂委托 (可用于自定义默认 Pawn 的创建)。</summary> |
| `MatchState CurrentMatchState` | 210 | summary>当前匹配状态。</summary> |
| `event Action<MatchState, MatchState>? OnMatchStateChanged` | 213 | summary>匹配状态变化事件。</summary> |
| `GameResult Result` | 218 | summary>游戏结果。</summary> |
| `string ResultMessage` | 221 | summary>结果描述文本。</summary> |
| `bool MatchHasEnded` | 224 | summary>匹配是否已结束。</summary> |
| `Func<bool>? WinCondition` | 227 | summary>胜利条件委托。</summary> |
| `Func<bool>? LoseCondition` | 230 | summary>失败条件委托。</summary> |
| `float GameTimer` | 233 | summary>计时器 (秒)。</summary> |
| `float RuleCheckInterval` | 236 | summary>自定义游戏规则检查间隔 (秒)。</summary> |
| `WaveManager WaveManager` | 243 | summary>波次管理器。</summary> |
| `bool WaveSystemEnabled` | 246 | summary>是否启用了波次系统。</summary> |
| `GameState? GameState` | 251 | summary>当前 GameState (由 GameMode 创建)。</summary> |
| `readonly List<PlayerStart> PlayerStarts = new List<PlayerStart>()` | 254 | summary>所有 PlayerStart 出生点。</summary> |
| `readonly Dictionary<string, Pawn> PlayerPawns = new Dictionary<string, Pawn>()` | 257 | summary>所有已生成的玩家 Pawn。</summary> |
| `Actor? HUD` | 260 | summary>HUD 引用 (如实现)。</summary> |
| `string ModeName` | 265 | summary>模式名称。</summary> |
| `string Description` | 268 | summary>模式描述。</summary> |
| `int TeamCount` | 271 | summary>队伍数量。</summary> |
| `int MaxPlayers` | 274 | summary>最大玩家数。</summary> |
| `bool IsMatchInProgress` | 277 | summary>比赛是否进行中。</summary> |
| `float ElapsedTime` | 280 | summary>自比赛开始以来的累计时间 (秒)。</summary> |
| `List<PlayerController> ConnectedPlayers` | 283 | summary>已连接的玩家列表。</summary> |
| `int TeamWinnerIndex` | 286 | summary>胜利队伍索引 (-1 表示无/平局)。</summary> |
| `virtual void OnRoundStartHandler(int wave)` | 291 | summary>开始下一轮时回调 (虚方法)。</summary> |
| `virtual void OnMatchEndHandler()` | 294 | summary>回合结束时回调 (虚方法)。</summary> |
| `virtual void RespawnPlayer(PlayerController player)` | 297 | summary>重生指定玩家。</summary> |
| `event Action<PlayerController>? OnPlayerLoggedIn` | 306 | summary>玩家登录事件。(PlayerController)</summary> |
| `event Action<PlayerController>? OnPlayerLoggedOut` | 309 | summary>玩家登出事件。(PlayerController)</summary> |
| `event Action? OnGameVictory` | 312 | summary>游戏胜利事件。</summary> |
| `event Action? OnGameDefeat` | 315 | summary>游戏失败事件。</summary> |
| `override void OnInitialize()` | 321 |  |
| `override void OnBeginPlay()` | 328 |  |
| `override void OnTick(float deltaTime)` | 334 |  |
| `override void OnEndPlay()` | 364 |  |
| `virtual void InitGame()` | 376 | summary>初始化游戏 (设置 GameState, 查找 PlayerStart 等)。</summary> |
| `virtual void StartMatch()` | 404 | summary>开始游戏 (进入 Playing 阶段)。</summary> |
| `virtual void EndMatch(string reason = "")` | 421 | summary>结束游戏。</summary> |
| `virtual void StartNextMatch()` | 434 | summary>开始下一轮 (重置后重新开始)。</summary> |
| `virtual string? PreLogin(string connection)` | 466 | summary>预登录检查 (可用于踢人/IP 限制等)。返回 null 表示允许, 字符串为拒绝原因。</summary> |
| `virtual PlayerController? Login(string playerId, string? playerName = null)` | 475 | summary>玩家登录。创建并初始化 PlayerController。</summary> |
| `virtual void PostLogin(PlayerController controller)` | 509 | summary>登录后处理。</summary> |
| `virtual void Logout(PlayerController controller)` | 522 | summary>玩家登出。</summary> |
| `virtual Pawn? SpawnDefaultPawnFor(PlayerController controller)` | 547 | summary>为 Controller 生成默认 Pawn。</summary> |
| `virtual void RestartPlayer(PlayerController controller)` | 576 | summary>重新开始玩家 (重生)。</summary> |
| `virtual void RestartPlayerAtPlayerStart(PlayerController controller, PlayerStart start)` | 604 | summary>在指定出生点重生玩家。</summary> |
| `virtual PlayerStart? ChoosePlayerStart(PlayerController controller)` | 617 | summary>选择最佳 PlayerStart (基于优先级/未占用/标签)。</summary> |
| `virtual void UpdateWaves(float deltaTime)` | 636 | summary>每帧更新波次逻辑。</summary> |
| `virtual void OnWaveStarted(WaveConfig wave)` | 655 | summary>波次开始回调 (开发者可重写以自定义生成逻辑)。</summary> |
| `virtual void CheckGameRules()` | 667 | summary>检查胜利/失败条件。</summary> |
| `virtual void DeclareVictory(string message = "Victory!")` | 693 | summary>声明胜利。</summary> |
| `virtual void DeclareDefeat(string message = "Defeat!")` | 703 | summary>声明失败。</summary> |
| `virtual void OnTimerExpired()` | 713 | summary>计时器到期时调用。</summary> |
| `virtual void OnInitGame()` | 733 | summary>初始化游戏时回调 (InitGame 内部调用)。</summary> |
| `virtual void OnMatchStarted()` | 736 | summary>匹配开始时回调。</summary> |
| `virtual void OnMatchEnded()` | 739 | summary>匹配结束时回调。</summary> |
| `virtual void Update(float deltaTime)` | 742 | summary>每帧更新游戏模式逻辑。</summary> |
| `virtual int CheckWinCondition()` | 745 | summary>检查胜利/失败条件，返回结果码。</summary> |
| `virtual void OnMatchStartHandler()` | 748 | summary>匹配开始处理入口（StartMatch 内部调用）。</summary> |
| `void NotifyEnemyKilled()` | 751 | summary>通知一个敌人被击杀 (波次系统使用)。</summary> |

### 源文件 `YamaEngine/GameFramework/GameModeSystem.cs`

该文件 634 行；下列 13 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.GameFramework.DeathmatchType`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/GameModeSystem.cs:40`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>死亡竞赛类型。</summary>

#### `YamaEngine.GameFramework.GameModeDeathmatch`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/GameModeSystem.cs:51`
- 继承/泛型尾缀：`: GameMode`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 死亡竞赛游戏模式。支持 FFA（自由混战）和 Team DM（团队死亡竞赛）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DeathmatchType DMType` | 54 | summary>死亡竞赛类型。</summary> |
| `float RespawnTime` | 57 | summary>重生时间（秒）。</summary> |
| `new int ScoreLimit` | 60 | summary>分数上限。</summary> |
| `Queue<KillFeedEntry> KillFeed` | 63 | summary>击杀信息队列。</summary> |
| `int MaxKillFeedEntries` | 66 | summary>击杀信息最大队列长度。</summary> |
| `Action<KillFeedEntry> OnKill` | 72 | summary>击杀信息事件。</summary> |
| `GameModeDeathmatch(DeathmatchType type)` | 74 |  |
| `void OnPlayerKill(PlayerController killer, PlayerController victim, string weapon)` | 86 | summary>处理击杀。</summary> |
| `override void Update(float deltaTime)` | 131 |  |
| `override int CheckWinCondition()` | 152 |  |

#### `YamaEngine.GameFramework.KillFeedEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/GameFramework/GameModeSystem.cs:183`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>击杀信息条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string KillerName` | 185 |  |
| `int KillerTeam` | 186 |  |
| `string VictimName` | 187 |  |
| `int VictimTeam` | 188 |  |
| `string WeaponName` | 189 |  |
| `float Timestamp` | 190 |  |

#### `YamaEngine.GameFramework.WaveDefinition`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/GameModeSystem.cs:198`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>波次定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int WaveIndex` | 201 | summary>波次编号。</summary> |
| `List<EnemySpawnEntry> Enemies` | 204 | summary>敌人类型列表。</summary> |
| `float StartDelay` | 207 | summary>波次开始延迟（秒）。</summary> |
| `string Description` | 210 | summary>波次描述。</summary> |
| `int CompletionBonus` | 213 | summary>波次完成奖励分数。</summary> |

#### `YamaEngine.GameFramework.EnemySpawnEntry`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/GameModeSystem.cs:217`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>敌人生成条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string EnemyType` | 220 | summary>敌人类型名称。</summary> |
| `int Count` | 223 | summary>生成数量。</summary> |
| `Vector3 SpawnPosition` | 226 | summary>生成点位置。</summary> |
| `float SpawnInterval` | 229 | summary>生成间隔（秒）。</summary> |
| `int DifficultyLevel` | 232 | summary>敌人难度等级。</summary> |

#### `YamaEngine.GameFramework.GameModeCoop`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/GameModeSystem.cs:238`
- 继承/泛型尾缀：`: GameMode`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 合作模式游戏模式。支持波次生成敌人。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<WaveDefinition> Waves` | 241 | summary>波次定义列表。</summary> |
| `int CurrentWave` | 244 | summary>当前波次索引（从0开始）。</summary> |
| `int TotalWaves` | 247 | summary>总波次数。</summary> |
| `float WaveTransitionDelay` | 250 | summary>波次间延迟。</summary> |
| `bool AllWavesCompleted` | 256 | summary>是否所有波次已完成。</summary> |
| `int RemainingEnemies` | 259 | summary>当前波次剩余敌人。</summary> |
| `new Action<int> OnWaveStarted` | 262 | summary>波次开始事件。</summary> |
| `Action<int> OnWaveCompleted` | 265 | summary>波次完成事件。</summary> |
| `Action OnAllWavesCompleted` | 268 | summary>所有波次完成事件。</summary> |
| `GameModeCoop()` | 270 |  |
| `override void OnMatchStartHandler()` | 278 |  |
| `override void Update(float deltaTime)` | 285 |  |
| `void OnEnemyKilled()` | 371 | summary>敌人被击杀时调用。</summary> |

#### `YamaEngine.GameFramework.GamePlayState`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/GameModeSystem.cs:386`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>游戏状态枚举。</summary>

#### `YamaEngine.GameFramework.PlayerStateData`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/GameModeSystem.cs:415`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 玩家状态数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PlayerId` | 418 | summary>玩家ID。</summary> |
| `string PlayerName` | 421 | summary>玩家名称。</summary> |
| `int Team` | 424 | summary>队伍。</summary> |
| `int Score` | 427 | summary>总分。</summary> |
| `int Kills` | 430 | summary>击杀数。</summary> |
| `int Deaths` | 433 | summary>死亡数。</summary> |
| `int Assists` | 436 | summary>助攻数。</summary> |
| `int Health` | 439 | summary>生命值。</summary> |
| `int MaxHealth` | 442 | summary>最大生命值。</summary> |
| `float KDRatio` | 445 | summary>K/D比。</summary> |

#### `YamaEngine.GameFramework.PlayerInputComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/GameModeSystem.cs:451`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 玩家输入组件。管理输入绑定。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<string, Action<float>> ActionBindings` | 454 | summary>输入绑定映射。</summary> |
| `Dictionary<string, Action<Vector2>> AxisBindings` | 457 | summary>轴向输入绑定映射。</summary> |
| `void BindAction(string actionName, Action<float> callback)` | 460 | summary>绑定动作输入。</summary> |
| `void BindAxis(string axisName, Action<Vector2> callback)` | 466 | summary>绑定轴向输入。</summary> |
| `void TriggerAction(string actionName, float value)` | 472 | summary>触发动作输入。</summary> |
| `void TriggerAxis(string axisName, Vector2 value)` | 479 | summary>触发轴向输入。</summary> |

#### `YamaEngine.GameFramework.SpectatorMode`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/GameModeSystem.cs:489`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 观察者模式配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SpectatorType Type` | 492 | summary>观察者类型。</summary> |
| `int SpectateTargetId` | 495 | summary>观察目标玩家ID。</summary> |
| `float FreeCameraSpeed` | 498 | summary>自由相机移动速度。</summary> |
| `bool AllowTargetSwitch` | 501 | summary>是否允许切换观察目标。</summary> |

#### `YamaEngine.GameFramework.SpectatorType`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/GameModeSystem.cs:505`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>观察者类型枚举。</summary>

#### `YamaEngine.GameFramework.NetRole`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/GameModeSystem.cs:522`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>网络角色（Authority/Replicated）。</summary>

#### `YamaEngine.GameFramework.GameStateManager`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/GameModeSystem.cs:537`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 游戏状态管理器。处理服务器权威 vs 客户端复制。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Authority` | 540 | summary>是否为服务器权威。</summary> |
| `NetRole Role` | 543 | summary>网络角色。</summary> |
| `List<string> ReplicatedProperties` | 546 | summary>需要复制的属性列表。</summary> |
| `Dictionary<string, Action<object[]>> ServerRPCs` | 549 | summary>RPC 注册表。</summary> |
| `Dictionary<string, Action<object[]>> ClientRPCs` | 550 |  |
| `float LastReplicationTime` | 553 | summary>上次属性复制时间戳。</summary> |
| `float ReplicationInterval` | 556 | summary>属性复制间隔（秒）。</summary> |
| `bool NeedsReplication` | 559 | summary>是否需要属性更新。</summary> |
| `void RegisterReplicatedProperty(string propertyName)` | 562 | summary>注册需要复制的属性。</summary> |
| `void RegisterServerRPC(string name, Action<object[]> handler)` | 569 | summary>注册服务器RPC。</summary> |
| `void RegisterClientRPC(string name, Action<object[]> handler)` | 575 | summary>注册客户端RPC。</summary> |
| `void CallServerRPC(string name, params object[] args)` | 581 | summary>调用服务器RPC。</summary> |
| `void CallClientRPC(string name, params object[] args)` | 597 | summary>调用客户端RPC。</summary> |
| `virtual void SendToServer(string rpcName, object[] args)` | 612 | summary>发送到服务器（实际通过NetworkSystem）。</summary> |
| `virtual void BroadcastToClients(string rpcName, object[] args)` | 618 | summary>广播到所有客户端。</summary> |
| `virtual void ProcessReplication(float deltaTime)` | 624 | summary>处理属性复制。</summary> |

### 源文件 `YamaEngine/GameFramework/GameObjectPool.cs`

该文件 108 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.GameFramework.GameObjectPool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/GameObjectPool.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 对象池：预生成 GameObjectReal 实例并在 Get/Release 间复用。 / 池中对象取出时自动激活，归还时自动停用并复位到池的根下。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AvailableCount` | 26 | summary>当前池中可复用的空闲对象数。</summary> |
| `int LeasedCount` | 29 | summary>当前已被租借（活跃）的对象数。</summary> |
| `int TotalCount` | 32 | summary>池中对象总数（空闲+租借）。</summary> |
| `int MaxSize` | 35 | summary>池容量上限。超出后 Release 的对象将被直接销毁（丢弃）。</summary> |
| `GameObjectPool(GameObjectReal prototype, int initialCapacity = 0, int maxSize = 0)` | 43 | summary> |
| `GameObjectReal Get()` | 62 | summary> |
| `bool Release(GameObjectReal instance)` | 86 | summary> |
| `int ClearAvailable()` | 101 | summary>清空池中所有空闲对象（租借中的对象不受影响）。</summary> |

### 源文件 `YamaEngine/GameFramework/GameObjectReal.cs`

该文件 1013 行；下列 7 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Threading`, `YamaEngine.Core`

#### `YamaEngine.GameFramework.AllowMultipleAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/GameObjectReal.cs:28`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`

#### `YamaEngine.GameFramework.ComponentReal`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/GameObjectReal.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 组件基类。提供生命周期管理和GameObject引用。 / 生命周期: Awake -> Start -> OnEnable -> Update -> OnDisable -> OnDestroy

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameObjectReal GameObject` | 37 | summary>所属GameObject。</summary> |
| `bool Enabled` | 40 | summary>组件是否启用。</summary> |
| `string Tag` | 43 | summary>组件标签。</summary> |
| `bool IsInitialized` | 46 | summary>组件是否已初始化（Awake已调用）。</summary> |
| `bool IsStarted` | 49 | summary>组件是否已启动（Start已调用）。</summary> |
| `virtual void Awake()` | 54 | summary> |
| `virtual void Start()` | 59 | summary> |
| `virtual void OnEnable()` | 64 | summary> |
| `virtual void Update(float dt)` | 69 | summary> |
| `virtual void OnDisable()` | 74 | summary> |
| `virtual void OnDestroy()` | 79 | summary> |

#### `YamaEngine.GameFramework.TransformDirtyFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/GameFramework/GameObjectReal.cs:96`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`

#### `YamaEngine.GameFramework.TransformReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/GameObjectReal.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：32
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 真实变换组件：支持层级变换、脏标记惰性矩阵重建、空间转换。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameObjectReal GameObject` | 127 | summary>所属GameObject。</summary> |
| `Vector3 LocalPosition` | 130 | summary>本地位置。</summary> |
| `Quaternion LocalRotation` | 141 | summary>本地旋转（四元数）。</summary> |
| `Vector3 LocalScale` | 154 | summary>本地缩放。</summary> |
| `Vector3 Position` | 165 | summary>世界位置。</summary> |
| `Quaternion WorldRotation` | 190 | summary>世界旋转。</summary> |
| `Vector3 LossyScale` | 214 | summary>世界缩放（近似值，仅对均匀缩放精确）。</summary> |
| `Matrix4x4 LocalToWorldMatrix` | 230 | summary>本地到世界变换矩阵（惰性计算，脏标记驱动）。</summary> |
| `Matrix4x4 WorldToLocalMatrix` | 240 | summary>世界到本地变换矩阵。</summary> |
| `Vector3 Forward` | 250 | summary>前方方向（-Z轴在世界空间中）。</summary> |
| `Vector3 Right` | 260 | summary>右方向（+X轴在世界空间中）。</summary> |
| `Vector3 Up` | 270 | summary>上方向（+Y轴在世界空间中）。</summary> |
| `TransformReal Parent` | 280 | summary>父Transform。</summary> |
| `IReadOnlyList<TransformReal> Children` | 283 | summary>子Transform列表。</summary> |
| `int ChildCount` | 286 | summary>子Transform数量。</summary> |
| `TransformReal Root` | 289 | summary>根Transform（递归查找）。</summary> |
| `TransformReal()` | 300 |  |
| `void SetEulerAngles(float x, float y, float z)` | 308 | summary>设置欧拉角旋转。</summary> |
| `void LookAt(Vector3 target, Vector3? up = null)` | 317 | summary> |
| `void Translate(Vector3 translation, Space relativeTo = Space.Local)` | 331 | summary> |
| `void Rotate(Vector3 eulers, Space relativeTo = Space.Local)` | 348 | summary> |
| `void RotateAround(Vector3 axis, float angleDegrees)` | 366 | summary> |
| `Vector3 TransformPoint(Vector3 localPoint)` | 376 | summary> |
| `Vector3 TransformDirection(Vector3 localDirection)` | 384 | summary> |
| `Vector3 TransformVector(Vector3 localVector)` | 392 | summary> |
| `Vector3 InverseTransformPoint(Vector3 worldPoint)` | 400 | summary> |
| `Vector3 InverseTransformDirection(Vector3 worldDirection)` | 408 | summary> |
| `bool IsChildOf(TransformReal parent)` | 536 | summary>检查是否是指定Transform的子节点（递归）。</summary> |
| `TransformReal GetChild(int index)` | 548 | summary>获取指定索引的子Transform。</summary> |
| `TransformReal Find(string name)` | 556 | summary>查找子Transform（按名称，深度优先）。</summary> |
| `int GetSiblingIndex()` | 569 | summary>在父节点的子列表中的索引。</summary> |
| `void SetSiblingIndex(int index)` | 576 | summary>设置在父节点的子列表中的索引。</summary> |

#### `YamaEngine.GameFramework.Space`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/GameObjectReal.cs:588`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>空间枚举。</summary>

#### `YamaEngine.GameFramework.Vector3MatrixExtensions`

- 类别：`internal static class`
- 声明位置：`YamaEngine/GameFramework/GameObjectReal.cs:595`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>Vector3矩阵辅助扩展。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Matrix4x4 ToMatrix(this Vector3 position)` | 597 |  |
| `static Matrix4x4 ToMatrix(this Quaternion rotation)` | 602 |  |

#### `YamaEngine.GameFramework.GameObjectReal`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/GameObjectReal.cs:616`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：34
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 游戏对象：yama引擎运行时对象的基本单位。 / 包含Transform、组件列表、父子层级和场景引用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long Id` | 622 | summary>全局唯一ID。</summary> |
| `string Name` | 625 | summary>对象名称。</summary> |
| `string Tag` | 628 | summary>标签（用于查找和分组）。</summary> |
| `int Layer` | 631 | summary>层级（用于摄像机裁剪和物理碰撞过滤）。</summary> |
| `bool IsActive` | 634 | summary>是否激活（影响Update和子对象）。</summary> |
| `NodeProcessMode ProcessMode` | 637 | summary>处理模式（对应 Godot 的 Node.process_mode）：控制暂停时是否参与 Update。</summary> |
| `void SetActive(bool active)` | 643 | summary> |
| `TransformReal Transform` | 656 | summary>变换组件。</summary> |
| `IReadOnlyList<ComponentReal> Components` | 662 | summary>组件列表（只读）。</summary> |
| `SceneReal Scene` | 665 | summary>所属场景。</summary> |
| `void AddToGroup(string group)` | 671 | summary>将此对象加入一个分组。分组用于按标签批量查询。</summary> |
| `void RemoveFromGroup(string group)` | 678 | summary>将此对象移出一个分组。</summary> |
| `bool IsInGroup(string group)` | 681 | summary>此对象是否属于指定分组。</summary> |
| `IReadOnlyCollection<string> Groups` | 684 | summary>此对象所属的所有分组（只读）。</summary> |
| `GameObjectReal Parent` | 687 | summary>父对象。</summary> |
| `IReadOnlyList<GameObjectReal> Children` | 690 | summary>子对象列表。</summary> |
| `int ChildCount` | 705 | summary>子对象数量。</summary> |
| `bool IsInitialized` | 708 | summary>是否已初始化。</summary> |
| `bool IsStarted` | 711 | summary>是否已启动。</summary> |
| `GameObjectReal Instantiate()` | 718 | summary> |
| `GameObjectReal(string name = "GameObject")` | 767 |  |
| `void SetParent(GameObjectReal parent, bool worldPositionStays = true)` | 777 | summary> |
| `GameObjectReal GetChild(int index)` | 790 | summary>获取指定索引的子对象。</summary> |
| `GameObjectReal Find(string name)` | 798 | summary>查找子对象（按名称，递归深度优先）。</summary> |
| `int GetSiblingIndex()` | 805 | summary>在父对象中的兄弟索引。</summary> |
| `void SetSiblingIndex(int index)` | 811 | summary>设置在父对象中的兄弟索引。</summary> |
| `T AddComponent<T>() where T : ComponentReal, new()` | 823 | summary> |
| `void AddComponent(ComponentReal component)` | 852 | summary> |
| `T GetComponent<T>() where T : ComponentReal` | 862 | summary> |
| `List<T> GetComponents<T>() where T : ComponentReal` | 875 | summary> |
| `bool TryGetComponent<T>(out T component) where T : ComponentReal` | 889 | summary> |
| `bool RemoveComponent<T>() where T : ComponentReal` | 898 | summary> |
| `bool HasComponent<T>() where T : ComponentReal` | 917 | summary>是否拥有指定类型的组件。</summary> |
| `bool ShouldProcess(bool isGamePaused)` | 978 | summary> |

### 源文件 `YamaEngine/GameFramework/GameState.cs`

该文件 241 行；下列 2 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.GameFramework.GameStage`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/GameState.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>游戏阶段枚举。</summary>

#### `YamaEngine.GameFramework.GameState`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/GameState.cs:38`
- 继承/泛型尾缀：`: Actor`
- 公开/受保护成员：35
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 游戏运行时全局状态。每个 GameplayWorld 持有唯一实例， / 向所有 Actor/PlayerController 广播游戏状态变化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameStage CurrentStage` | 43 | summary>当前游戏阶段。</summary> |
| `GameStage PreviousStage` | 46 | summary>上一游戏阶段 (用于过渡检测)。</summary> |
| `event Action<GameStage, GameStage> OnGameStageChanged` | 49 | summary>游戏阶段变化事件 (参数: 上一阶段, 当前阶段)。</summary> |
| `readonly List<PlayerController> PlayerControllers = new List<PlayerController>()` | 54 | summary>已连接玩家控制器列表。</summary> |
| `int PlayerCount` | 57 | summary>玩家数量。</summary> |
| `event Action<PlayerController> OnPlayerAdded` | 60 | summary>玩家加入事件。</summary> |
| `event Action<PlayerController> OnPlayerRemoved` | 63 | summary>玩家离开事件。</summary> |
| `float ElapsedTime` | 68 | summary>游戏已耗时 (秒)。</summary> |
| `float TimeLimit` | 71 | summary>游戏最大时长 (秒, 0=无限制)。</summary> |
| `float RemainingTime` | 74 | summary>剩余时间 (秒, TimeLimit > 0 时有效)。</summary> |
| `bool IsTimeUp` | 77 | summary>是否超时。</summary> |
| `int TotalScore` | 82 | summary>总分数 (各队总和或全局分数)。</summary> |
| `readonly Dictionary<string, int> PlayerScores = new Dictionary<string, int>()` | 85 | summary>玩家得分字典 (PlayerId -> 分数)。</summary> |
| `readonly Dictionary<string, string> CustomStats = new Dictionary<string, string>()` | 88 | summary>自定义统计数据 (键值对)。</summary> |
| `bool IsServer` | 93 | summary>是否为服务器端。</summary> |
| `bool IsClient` | 96 | summary>是否为客户端。</summary> |
| `new bool IsReplicated` | 99 | summary>是否已网络同步。</summary> |
| `void SetGameStage(GameStage newStage)` | 104 | summary>切换到目标游戏阶段。</summary> |
| `bool IsInStage(GameStage stage)` | 126 | summary>判断当前是否在指定阶段。</summary> |
| `bool IsGameActive` | 129 | summary>判断游戏是否活跃 (Playing 且未超时)。</summary> |
| `void AddPlayer(PlayerController player)` | 134 | summary>添加玩家 (由 GameMode 调用)。</summary> |
| `void RemovePlayer(PlayerController player)` | 143 | summary>移除玩家 (由 GameMode 调用)。</summary> |
| `PlayerController GetPlayer(int index)` | 151 | summary>获取指定索引的玩家。</summary> |
| `PlayerController FindPlayer(string playerName)` | 158 | summary>按名称查找玩家。</summary> |
| `void AddScore(string playerName, int points)` | 166 | summary>为指定玩家加分。</summary> |
| `void SetScore(string playerName, int score)` | 176 | summary>设置玩家分数。</summary> |
| `int GetPlayerScore(string playerName)` | 184 | summary>获取玩家分数。</summary> |
| `KeyValuePair<string, int> GetTopScorer()` | 190 | summary>获取最高分玩家。</summary> |
| `void SetStat(string key, string value)` | 204 | summary>设置自定义统计。</summary> |
| `string GetStat(string key)` | 207 | summary>获取自定义统计。</summary> |
| `override void OnBeginPlay()` | 212 |  |
| `override void OnTick(float deltaTime)` | 219 |  |
| `virtual void OnGameStarted()` | 233 | summary>游戏开始时调用。</summary> |
| `virtual void OnGamePaused()` | 236 | summary>游戏暂停时调用。</summary> |
| `virtual void OnGameEnded()` | 239 | summary>游戏结束时调用。</summary> |

### 源文件 `YamaEngine/GameFramework/NodeProcessMode.cs`

该文件 24 行；下列 1 个类型声明。

#### `YamaEngine.GameFramework.NodeProcessMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/NodeProcessMode.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 节点处理模式（对应 Godot 的 Node.process_mode）。 / 控制节点在场景树暂停/运行时是否参与 Update。

### 源文件 `YamaEngine/GameFramework/NodeSignal.cs`

该文件 134 行；下列 2 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.GameFramework.NodeSignal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/NodeSignal.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 节点信号：由 GameObject 携带的具名事件源。 / 用法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 29 | summary>信号名称。</summary> |
| `GameObjectReal Owner` | 32 | summary>持有此信号的节点。</summary> |
| `int ConnectionCount` | 35 | summary>当前连接的处理器数量。</summary> |
| `int Connect(Action<object?> handler, bool oneShot = false)` | 48 | summary> |
| `bool Disconnect(int connectionId)` | 57 | summary>断开指定 id 的连接。返回是否成功断开。</summary> |
| `void DisconnectAll()` | 71 | summary>断开所有连接。</summary> |
| `void Emit(object? arg = null)` | 77 | summary> |

#### `YamaEngine.GameFramework.NodeSignalExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/GameFramework/NodeSignal.cs:98`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / GameObject 的信号扩展。信号在首次 Add/Get 时惰性创建并挂到节点上。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static NodeSignal GetSignal(this GameObjectReal go, string name)` | 104 | summary>获取（或创建）节点上的具名信号。</summary> |
| `static NodeSignal AddSignal(this GameObjectReal go, string name)` | 119 | summary>获取或创建节点信号（AddSignal 别名，语义更贴近 Godot）。</summary> |
| `static bool HasSignal(this GameObjectReal go, string name)` | 123 | summary>节点上是否已有此信号（且已连接至少一个处理器）。</summary> |
| `static void ClearSignals(this GameObjectReal go)` | 131 | summary>清理节点上的全部信号（节点销毁时调用）。</summary> |

### 源文件 `YamaEngine/GameFramework/PackedScene.cs`

该文件 60 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.GameFramework.PackedScene`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/PackedScene.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 打包场景：保存一个 GameObject 模板，可反复实例化出独立副本。 / 对应 Godot 的 PackedScene（.tscn）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 24 | summary>模板场景名称（取原型名）。</summary> |
| `int ChildCount` | 27 | summary>模板根节点的直接子节点数。</summary> |
| `int ComponentCount` | 30 | summary>模板根节点的组件数。</summary> |
| `PackedScene(GameObjectReal prototype)` | 36 | summary> |
| `GameObjectReal Instantiate()` | 45 | summary> |
| `List<GameObjectReal> InstantiateMultiple(int count)` | 51 | summary> |

### 源文件 `YamaEngine/GameFramework/Pawn.cs`

该文件 468 行；下列 7 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.GameFramework.MovementMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/Pawn.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>移动模式。</summary>

#### `YamaEngine.GameFramework.CollisionChannel`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/Pawn.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>碰撞通道。</summary>

#### `YamaEngine.GameFramework.CollisionPreset`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/Pawn.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>碰撞预设。</summary>

#### `YamaEngine.GameFramework.Pawn`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/Pawn.cs:55`
- 继承/泛型尾缀：`: Actor`
- 公开/受保护成员：49
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 可操控角色基类。可被 PlayerController 或 AIController 占据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Controller CurrentController` | 60 | summary>当前操控此 Pawn 的 Controller。</summary> |
| `bool IsPlayerControlled` | 63 | summary>是否被玩家操控。</summary> |
| `bool IsAIControlled` | 66 | summary>是否被 AI 操控。</summary> |
| `MovementMode CurrentMovementMode` | 71 | summary>当前移动模式。</summary> |
| `float WalkSpeed` | 74 | summary>行走速度。</summary> |
| `float RunSpeed` | 77 | summary>跑步速度。</summary> |
| `float FlySpeed` | 80 | summary>飞行速度。</summary> |
| `float SwimSpeed` | 83 | summary>游泳速度。</summary> |
| `float JumpVelocity` | 86 | summary>跳躍速度 (Z 轴初速度)。</summary> |
| `float GravityScale` | 89 | summary>重力缩放。</summary> |
| `float WorldGravity` | 92 | summary>全局重力 (从 WorldSettings 同步)。</summary> |
| `Vector3 PendingMovementInput` | 95 | summary>当前累积移动输入。</summary> |
| `bool IsRunning` | 98 | summary>是否正在跑步。</summary> |
| `bool IsJumping` | 101 | summary>是否正在跳跃。</summary> |
| `bool IsGrounded` | 104 | summary>是否在地面。</summary> |
| `float VerticalVelocity` | 107 | summary>当前 Z 轴速度 (用于跳跃/下落)。</summary> |
| `float CapsuleRadius` | 112 | summary>胶囊体半径。</summary> |
| `float CapsuleHalfHeight` | 115 | summary>胶囊体半高。</summary> |
| `CollisionPreset CollisionPreset` | 118 | summary>碰撞预设。</summary> |
| `bool CollisionEnabled` | 121 | summary>碰撞启用状态。</summary> |
| `float Health` | 126 | summary>当前生命值。</summary> |
| `float MaxHealth` | 129 | summary>最大生命值。</summary> |
| `float Armor` | 132 | summary>护甲值。</summary> |
| `bool IsDead` | 135 | summary>是否死亡。</summary> |
| `bool IsInvincible` | 138 | summary>是否无敌。</summary> |
| `string SkeletalMeshPath` | 143 | summary>骨骼网格体路径 (模型资产路径)。</summary> |
| `string StaticMeshPath` | 146 | summary>静态网格体路径。</summary> |
| `string AnimNodeScriptPath` | 149 | summary>动画蓝图路径。</summary> |
| `void AddMovementInput(Vector3 worldDirection, float scale = 1f)` | 154 | summary>添加移动输入 (由 Controller 调用)。</summary> |
| `Vector3 ConsumeMovementInput()` | 162 | summary>消费并返回累积的移动输入。</summary> |
| `virtual void SetupPlayerInputComponent(InputComponent inputComponent)` | 170 | summary>设置输入组件绑定 (虚方法, 子类重写)。</summary> |
| `void Move(float deltaTime)` | 175 | summary>执行移动 (每帧由 Controller 或 AI 调用)。</summary> |
| `float GetCurrentSpeed()` | 196 | summary>获取当前移动速度。</summary> |
| `void ApplyGravity(float deltaTime)` | 208 | summary>应用重力。</summary> |
| `void Jump()` | 229 | summary>跳跃。</summary> |
| `void StopJumping()` | 242 | summary>停止跳跃。</summary> |
| `void StartRunning()` | 251 | summary>切换到奔跑模式。</summary> |
| `void StopRunning()` | 254 | summary>停止奔跑。</summary> |
| `void StartFlying()` | 257 | summary>切换到飞行模式。</summary> |
| `void StopFlying()` | 264 | summary>停止飞行。</summary> |
| `virtual float TakeDamage(float damage, Actor instigator = null)` | 269 | summary>受到伤害。</summary> |
| `virtual float Heal(float amount)` | 286 | summary>治疗。</summary> |
| `virtual void Die(Actor instigator = null)` | 297 | summary>死亡。</summary> |
| `virtual void OnJump()` | 309 | summary>跳跃时调用。</summary> |
| `virtual void OnDamaged(float damage, Actor instigator)` | 312 | summary>受到伤害时调用。</summary> |
| `virtual void OnHealed(float amount)` | 315 | summary>治疗时调用。</summary> |
| `virtual void OnDeath(Actor instigator)` | 318 | summary>死亡时调用。</summary> |
| `virtual void OnLanded()` | 321 | summary>着陆时调用。</summary> |
| `override void OnTick(float deltaTime)` | 325 |  |

#### `YamaEngine.GameFramework.InputComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/Pawn.cs:337`
- 继承/泛型尾缀：`: ActorComponent`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>输入组件: 管理 Action/Axis 映射绑定。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly System.Collections.Generic.Dictionary<string, Action> ActionBindings` | 340 | summary>Action 绑定字典 (ActionName -> 回调)。</summary> |
| `readonly System.Collections.Generic.Dictionary<string, Action<float>> AxisBindings` | 344 | summary>Axis 绑定字典 (AxisName -> 回调)。</summary> |
| `void BindAction(string actionName, Action callback)` | 348 | summary>绑定 Action 按键事件。</summary> |
| `void BindAxis(string axisName, Action<float> callback)` | 354 | summary>绑定 Axis 轴事件。</summary> |
| `void TriggerAction(string actionName)` | 360 | summary>触发 Action。</summary> |
| `void TriggerAxis(string axisName, float value)` | 367 | summary>触发 Axis。</summary> |

#### `YamaEngine.GameFramework.CharacterMovementComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/Pawn.cs:378`
- 继承/泛型尾缀：`: ActorComponent`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 角色移动组件 (类似 UE CharacterMovementComponent)。 / 对 Pawn 的移动参数提供集中管理。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxWalkSpeed` | 381 | summary>最大行走速度。</summary> |
| `float MaxRunSpeed` | 384 | summary>最大奔跑速度。</summary> |
| `float MaxFlySpeed` | 387 | summary>最大飞行速度。</summary> |
| `float MaxSwimSpeed` | 390 | summary>最大游泳速度。</summary> |
| `float JumpZVelocity` | 393 | summary>跳躍 Z 速度。</summary> |
| `float GravityScale` | 396 | summary>重力缩放。</summary> |
| `float Acceleration` | 399 | summary>加速度。</summary> |
| `float Deceleration` | 402 | summary>减速度。</summary> |
| `float GroundFriction` | 405 | summary>地面摩擦力。</summary> |
| `float AirControl` | 408 | summary>空气阻力。</summary> |
| `bool EnablePhysicsCollision` | 411 | summary>是否启用碰撞。</summary> |
| `Pawn PawnOwner` | 414 | summary>获取所属 Pawn。</summary> |

#### `YamaEngine.GameFramework.PawnSensingComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/Pawn.cs:421`
- 继承/泛型尾缀：`: ActorComponent`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / AI 感知组件 (类似 UE PawnSensingComponent)。 / 提供视野与听觉范围检测。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SightAngle` | 424 | summary>视野角度 (度)。</summary> |
| `float SightRadius` | 427 | summary>最大视距。</summary> |
| `float HearingRadius` | 430 | summary>最大听觉范围。</summary> |
| `event Action<Actor> OnSeePawn` | 433 | summary>感知到目标事件 (目标 Actor)。</summary> |
| `event Action<Vector3, Actor> OnHearNoise` | 436 | summary>听到声音事件 (位置, 制造者)。</summary> |
| `bool CanSee(Actor target)` | 439 | summary>检测目标是否在视野内。</summary> |
| `bool CanHear(Vector3 noiseLocation, out float distance)` | 454 | summary>检测目标是否在听觉范围内。</summary> |
| `void ReportSeePawn(Actor target)` | 462 | summary>报告看到目标。</summary> |
| `void ReportHearNoise(Vector3 location, Actor instigator)` | 465 | summary>报告听到声音。</summary> |

### 源文件 `YamaEngine/GameFramework/PhysicsComponents.cs`

该文件 640 行；下列 7 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Physics`

#### `YamaEngine.GameFramework.RigidbodyComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/PhysicsComponents.cs:28`
- 继承/泛型尾缀：`: ComponentReal`
- 公开/受保护成员：26
- 命名空间：`YamaEngine.GameFramework`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Mass` | 35 |  |
| `bool IsKinematic` | 36 |  |
| `bool UseGravity` | 37 |  |
| `float Drag` | 38 |  |
| `float AngularDrag` | 39 |  |
| `Vector3 Velocity` | 40 |  |
| `Vector3 AngularVelocity` | 53 |  |
| `PhysicsWorldReal? PhysicsWorld` | 68 | summary>物理世界引用（从 Physics 静态类获取）。</summary> |
| `int BodyIndex` | 71 | summary>获取内部物理刚体索引。</summary> |
| `RigidBody? PhysicsBody` | 74 | summary>获取内部物理刚体引用。</summary> |
| `List<ColliderComponent> Colliders` | 77 |  |
| `override void Awake()` | 83 | summary> |
| `void AddCollider(ColliderComponent collider)` | 107 | summary> |
| `void RemoveCollider(ColliderComponent collider)` | 116 | summary> |
| `override void OnEnable()` | 167 | summary> |
| `override void OnDisable()` | 257 | summary> |
| `override void OnDestroy()` | 266 | summary> |
| `void SyncFromPhysics()` | 289 | summary> |
| `void SyncToPhysics()` | 309 | summary> |
| `void AddForce(Vector3 force, ForceMode mode = ForceMode.Force)` | 324 | summary> |
| `void AddForceAtPosition(Vector3 force, Vector3 position, ForceMode mode = ForceMode.Force)` | 356 | summary> |
| `void AddTorque(Vector3 torque, ForceMode mode = ForceMode.Force)` | 382 | summary> |
| `void WakeUp()` | 419 | summary> |
| `void Sleep()` | 430 | summary> |
| `bool IsSleeping()` | 442 | summary> |
| `void RebuildShape()` | 452 | summary> |

#### `YamaEngine.GameFramework.ForceMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/PhysicsComponents.cs:468`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 力施加模式枚举。 / 四种模式对应 Unity 风格的力施加方式。

#### `YamaEngine.GameFramework.ColliderComponent`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/GameFramework/PhysicsComponents.cs:500`
- 继承/泛型尾缀：`: ComponentReal`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.GameFramework`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Center` | 505 | summary> |
| `bool IsTrigger` | 511 | summary> |
| `YamaEngine.Physics.PhysicsMaterial? Material` | 516 | summary> |
| `abstract Shape CreateShape()` | 522 | summary> |

#### `YamaEngine.GameFramework.BoxColliderComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/PhysicsComponents.cs:528`
- 继承/泛型尾缀：`: ColliderComponent`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 盒碰撞器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Size` | 534 | summary> |
| `override Shape CreateShape()` | 539 | summary> |

#### `YamaEngine.GameFramework.SphereColliderComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/PhysicsComponents.cs:551`
- 继承/泛型尾缀：`: ColliderComponent`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 球碰撞器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 556 | summary> |
| `override Shape CreateShape()` | 561 | summary> |

#### `YamaEngine.GameFramework.CapsuleColliderComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/PhysicsComponents.cs:571`
- 继承/泛型尾缀：`: ColliderComponent`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 胶囊碰撞器。 / 胶囊沿 Y 轴方向。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 576 | summary> |
| `float Height` | 581 | summary> |
| `override Shape CreateShape()` | 586 | summary> |

#### `YamaEngine.GameFramework.MeshColliderComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/PhysicsComponents.cs:599`
- 继承/泛型尾缀：`: ColliderComponent`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 网格碰撞器（静态网格）。 / 通常用于静态环境几何体。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? MeshAssetPath` | 605 | summary> |
| `PhysicsVector3[]? Vertices` | 610 | summary> |
| `int[][]? Faces` | 615 | summary> |
| `bool Convex` | 621 | summary> |
| `override Shape CreateShape()` | 626 | summary> |

### 源文件 `YamaEngine/GameFramework/PlayerStart.cs`

该文件 112 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.GameFramework.PlayerStart`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/PlayerStart.cs:19`
- 继承/泛型尾缀：`: Actor`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 玩家出生点。在关卡编辑器中放置, GameMode 使用它决定新玩家/Pawn 的生成位置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PlayerTag` | 24 | summary>玩家标签 (用于按队伍/角色分配出生点, 如 "TeamA"/"TeamB")。</summary> |
| `string CharacterClassTag` | 27 | summary>角色标签 (用于特定角色类的出生点)。</summary> |
| `bool IsOccupied` | 32 | summary>是否已被玩家占用。</summary> |
| `string OccupyingPlayerId` | 35 | summary>占用此出生点的玩家 ID。</summary> |
| `Actor OccupyingActor` | 38 | summary>占用此出生点的 Actor (Pawn 或 Controller)。</summary> |
| `int Priority` | 43 | summary>出生优先级 (数值越高, 越优先被选择)。</summary> |
| `bool IsEnabled` | 46 | summary>是否启用 (禁用时 GameMode 不会选择此出生点)。</summary> |
| `Matrix4x4 GetSpawnTransform()` | 54 | summary> |
| `Vector3 GetSpawnLocation()` | 60 | summary>获取生成位置。</summary> |
| `Quaternion GetSpawnRotation()` | 63 | summary>获取生成旋转 (仅偏航, 通常 Pawn 不需要俯仰/翻滚)。</summary> |
| `void Claim(string playerId, Actor actor)` | 68 | summary>标记此出生点被指定玩家占用。</summary> |
| `void Release()` | 76 | summary>释放此出生点。</summary> |
| `bool MatchesTag(string tag)` | 84 | summary>判断是否可与指定标签匹配。</summary> |
| `override void OnBeginPlay()` | 92 |  |
| `override void OnEditorSelected()` | 102 |  |
| `override string ToString()` | 107 |  |

### 源文件 `YamaEngine/GameFramework/SceneManagementReal.cs`

该文件 1074 行；下列 9 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text`, `YamaEngine.Rendering`

#### `YamaEngine.GameFramework.SceneLifecycleState`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/SceneManagementReal.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>场景生命周期状态。</summary>

#### `YamaEngine.GameFramework.LoadSceneMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/SceneManagementReal.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>场景加载模式。</summary>

#### `YamaEngine.GameFramework.SceneReal`

- 类别：`public class`
- 声明位置：`YamaEngine/GameFramework/SceneManagementReal.cs:62`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 场景：包含一组GameObjectReal的容器。拥有名称、加载状态、BuildIndex和路径。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 65 | summary>场景名称。</summary> |
| `string Path` | 68 | summary>场景路径（资源路径）。</summary> |
| `int BuildIndex` | 71 | summary>BuildIndex（构建索引）。</summary> |
| `bool IsLoaded` | 74 | summary>是否已加载。</summary> |
| `bool IsActive` | 77 | summary>是否激活。</summary> |
| `SceneLifecycleState State` | 80 | summary>场景生命周期状态。</summary> |
| `IReadOnlyList<GameObjectReal> RootGameObjects` | 83 | summary>根GameObject列表。</summary> |
| `IReadOnlyList<GameObjectReal> AllGameObjects` | 86 | summary>场景中所有GameObject列表（递归）。</summary> |
| `int GameObjectCount` | 97 | summary>场景中GameObject总数。</summary> |
| `event Action<SceneReal>? SceneLoaded` | 102 |  |
| `event Action<SceneReal>? SceneUnloaded` | 103 |  |
| `event Action<SceneReal>? SceneActivated` | 104 |  |
| `event Action<SceneReal>? SceneDeactivated` | 105 |  |
| `SceneReal(string name, string? path = null)` | 112 |  |
| `void AddRootObject(GameObjectReal obj)` | 119 | summary>添加根GameObject到场景。</summary> |
| `GameObjectReal? FindGameObject(string name)` | 136 | summary>查找场景中的GameObject（按名称，递归）。</summary> |
| `List<GameObjectReal> FindGameObjectsWithTag(string tag)` | 148 | summary>按标签递归查找场景中所有匹配的GameObject（Godot 分组/标签查询语义）。</summary> |
| `List<GameObjectReal> FindGameObjectsInLayer(int layer)` | 160 | summary>按层级递归查找场景中所有匹配的GameObject。</summary> |
| `List<GameObjectReal> FindObjectsOfType<T>() where T : ComponentReal` | 176 | summary> |
| `List<T> FindComponentsOfType<T>() where T : ComponentReal` | 188 | summary>返回场景中所有挂载了指定类型组件的活跃对象上的组件实例。</summary> |
| `List<GameObjectReal> GetNodesInGroup(string group)` | 204 | summary> |
| `int CountNodesInGroup(string group)` | 217 | summary>返回场景中属于指定分组的对象数量（含非活跃）。</summary> |

#### `YamaEngine.GameFramework.SceneManagerReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/SceneManagementReal.cs:272`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 场景管理器：管理场景的加载、卸载、激活和生命周期。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<SceneReal> LoadedScenes` | 275 | summary>所有已加载场景。</summary> |
| `int SceneCount` | 278 | summary>已加载场景数量。</summary> |
| `SceneReal? ActiveScene` | 281 | summary>当前活跃场景。</summary> |
| `event Action<SceneReal>? OnSceneLoaded` | 284 | summary>场景加载完成事件。</summary> |
| `event Action<SceneReal>? OnSceneUnloaded` | 287 | summary>场景卸载完成事件。</summary> |
| `event Action<SceneReal, SceneReal>? OnActiveSceneChanged` | 290 | summary>活跃场景变更事件。</summary> |
| `Func<string, string>? SceneDataProvider` | 299 |  |
| `SceneReal LoadScene(string sceneName, LoadSceneMode mode = LoadSceneMode.Single)` | 310 | summary> |
| `void UnloadScene(SceneReal scene)` | 388 | summary> |
| `void SetActiveScene(SceneReal scene)` | 425 | summary> |
| `SceneReal? GetActiveScene()` | 451 | summary>获取活跃场景。</summary> |
| `SceneReal? GetSceneAt(int index)` | 457 | summary>按索引获取已加载场景。</summary> |
| `SceneReal? GetSceneByName(string name)` | 465 | summary>按名称获取场景。</summary> |
| `SceneReal? GetSceneByBuildIndex(int buildIndex)` | 472 | summary>按BuildIndex获取场景。</summary> |

#### `YamaEngine.GameFramework.StreamingStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/SceneManagementReal.cs:725`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>流式加载策略。</summary>

#### `YamaEngine.GameFramework.CellState`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/SceneManagementReal.cs:736`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>流式单元格状态。</summary>

#### `YamaEngine.GameFramework.StreamingCell`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/SceneManagementReal.cs:747`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 世界分区单元格：网格分区的基本单元。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3Int GridPosition` | 750 | summary>网格坐标。</summary> |
| `BoundingBox Bounds` | 753 | summary>单元格世界空间边界。</summary> |
| `CellState State` | 756 | summary>单元格状态。</summary> |
| `float LoadPriority` | 759 | summary>加载优先级（数值越小越优先）。</summary> |
| `SceneReal? Scene` | 762 | summary>关联的场景。</summary> |
| `float DistanceToViewer` | 765 | summary>距离观察者的距离。</summary> |
| `int ObjectCount` | 768 | summary>单元格中的根对象数量。</summary> |
| `StreamingCell(Vector3Int gridPos, Vector3 worldOrigin, float cellSize)` | 770 |  |

#### `YamaEngine.GameFramework.Vector3Int`

- 类别：`public struct`
- 声明位置：`YamaEngine/GameFramework/SceneManagementReal.cs:784`
- 继承/泛型尾缀：`: IEquatable<Vector3Int>`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>三维整数坐标。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int X, Y, Z` | 786 |  |
| `Vector3Int(int x, int y, int z)` | 787 |  |
| `bool Equals(Vector3Int other)` | 788 |  |
| `override bool Equals(object? obj)` | 789 |  |
| `override int GetHashCode()` | 790 |  |
| `static bool operator ==(Vector3Int a, Vector3Int b)` | 791 |  |
| `static bool operator !=(Vector3Int a, Vector3Int b)` | 792 |  |
| `override string ToString()` | 793 |  |

#### `YamaEngine.GameFramework.SceneStreamingReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/SceneManagementReal.cs:800`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 世界分区：将大世界划分为网格单元格，按需加载/卸载。 / 类似UE的WorldStreamingGrid / Unity的Addressables。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CellSize` | 803 | summary>网格单元格大小。</summary> |
| `float LoadRadius` | 806 | summary>加载半径（超过此距离的单元格开始加载）。</summary> |
| `float UnloadRadius` | 809 | summary>卸载半径（超过此距离的单元格被卸载）。</summary> |
| `float PreloadRadius` | 812 | summary>预加载半径（提前加载的区域）。</summary> |
| `StreamingStrategy Strategy` | 815 | summary>流式加载策略。</summary> |
| `IReadOnlyDictionary<Vector3Int, StreamingCell> Cells` | 818 | summary>单元格缓存。</summary> |
| `int LoadedCellCount` | 821 | summary>已加载单元格数量。</summary> |
| `Vector3 ViewerPosition` | 824 | summary>观察者位置（通常是玩家位置）。</summary> |
| `event Action<StreamingCell>? CellLoaded` | 835 |  |
| `event Action<StreamingCell>? CellUnloaded` | 836 |  |
| `SceneStreamingReal(SceneManagerReal sceneManager, float cellSize = 100f, Vector3? worldOrigin = null)` | 838 |  |
| `StreamingCell LoadCell(int x, int y, int z)` | 848 | summary> |
| `bool UnloadCell(int x, int y, int z)` | 879 | summary> |
| `void UpdateStreaming()` | 900 | summary> |
| `bool IsCellLoaded(Vector3 worldPosition)` | 972 | summary> |
| `void UnloadAll()` | 1058 | summary>卸载所有已加载的单元格。</summary> |

### 源文件 `YamaEngine/GameFramework/TimerNode.cs`

该文件 124 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Core`

#### `YamaEngine.GameFramework.TimerNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/TimerNode.cs:25`
- 继承/泛型尾缀：`: ComponentReal`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 计时器节点：倒数计时并在归零时触发 timeout 信号。 / 用法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float WaitTime` | 33 | summary>倒计时的时长（秒）。</summary> |
| `bool OneShot` | 45 | summary>是否单次触发（true: 触发后停止；false: 自动重启循环）。</summary> |
| `bool Autostart` | 54 | summary> |
| `float TimeScale` | 67 | summary>时间缩放（对应 Godot time_scale）。影响本计时器倒计时速度。</summary> |
| `bool IsRunning` | 74 | summary>计时器是否正在运行。</summary> |
| `float TimeLeft` | 77 | summary>剩余时间（秒）。</summary> |
| `int TimeoutCount` | 80 | summary>timeout 信号累计触发次数。</summary> |
| `TimerNode()` | 83 |  |
| `void Start()` | 89 | summary>启动计时器。重置剩余时间到 WaitTime。</summary> |
| `void Stop()` | 96 | summary>停止计时器（不触发 timeout）。</summary> |
| `override void Update(float deltaTime)` | 102 | summary> |

### 源文件 `YamaEngine/GameFramework/TweenNode.cs`

该文件 279 行；下列 2 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.GameFramework.TweenEase`

- 类别：`public enum`
- 声明位置：`YamaEngine/GameFramework/TweenNode.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary>缓动曲线类型（对应 Godot 的 TransitionType）。</summary>

#### `YamaEngine.GameFramework.TweenNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/GameFramework/TweenNode.cs:33`
- 继承/泛型尾缀：`: ComponentReal`
- 公开/受保护成员：30
- 命名空间：`YamaEngine.GameFramework`
- 源码注释摘要：summary> / 补间动画节点。链式构建，Update 驱动推进。 / 用法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsRunning` | 45 | summary>补间是否正在运行。</summary> |
| `bool IsFinished` | 48 | summary>是否已完成所有步骤（非循环模式）。</summary> |
| `int StepCount` | 51 | summary>总步骤数。</summary> |
| `int CompletedCycles` | 54 | summary>循环已完成的完整周期数。</summary> |
| `int CurrentStepIndex` | 57 | summary>当前执行到的步骤索引。</summary> |
| `TweenNode TweenFloat(Action<float> setter, float from, float to, float duration,` | 62 | summary>添加一个 float 插值步骤。</summary> |
| `TweenNode TweenCallback(Action callback, float waitDuration = 0f)` | 70 | summary>添加一个纯回调步骤（duration=0 立即触发；duration>0 等待后触发）。</summary> |
| `TweenNode Parallel(Action callback, float delay = 0f)` | 77 | summary>向最后一个步骤追加一个并行操作（延迟 delay 秒后触发一次）。</summary> |
| `TweenNode Then()` | 86 | summary>顺序分隔符（链式 API 的视觉标记；步骤本身按顺序执行）。</summary> |
| `TweenNode SetLoops(int loops)` | 89 | summary>设置循环次数（0 = 不循环，-1 = 无限循环）。</summary> |
| `TweenNode OnComplete(Action callback)` | 96 | summary>每个完整周期结束时的回调。</summary> |
| `void Start()` | 105 | summary>开始播放（从第一步开始，重置所有步骤状态）。</summary> |
| `void Pause()` | 118 | summary>暂停补间。</summary> |
| `void Resume()` | 121 | summary>恢复补间。</summary> |
| `void Stop()` | 124 | summary>停止并重置到初始状态。</summary> |
| `void SkipStep()` | 135 | summary>立即完成当前步骤（跳到下一步）。</summary> |
| `override void Update(float deltaTime)` | 141 | summary> |
| `float Duration` | 226 |  |
| `TweenEase Ease` | 227 |  |
| `Action<float> Apply = _` | 228 |  |
| `List<ParallelAction> ParallelActions = new()` | 230 |  |
| `void Enter()` | 241 |  |
| `void Reset()` | 248 |  |
| `static TweenStep Float(Action<float> setter, float from, float to, float dur, TweenEase ease)` | 255 |  |
| `static TweenStep Callback(Action callback, float waitDuration)` | 258 |  |
| `Action Action` | 265 |  |
| `float Delay` | 266 |  |
| `bool Fired` | 267 |  |
| `ParallelAction(Action action, float delay)` | 269 |  |
| `void Reset()` | 276 |  |

