# API 参考 · Sequencer

> 源码目录 `Sequencer` 下 6 个 C# 文件、93 个类型声明、764 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 6 |
| 类型声明 | 93 |
| 公开/受保护成员 | 764 |
| 带 XML/行注释的类型 | 93 |
| 源码行数（含注释与空行） | 6694 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Sequencer` — 93 个类型

## 类型与成员

### 源文件 `YamaEngine/Sequencer/CinemachineSystem.cs`

该文件 1302 行；下列 20 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Sequencer.VirtualCameraState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>虚拟相机状态。</summary>

#### `YamaEngine.Sequencer.CinemachineBlendStyle`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>混合风格。</summary>

#### `YamaEngine.Sequencer.GroupComposeMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>组合相机模式。</summary>

#### `YamaEngine.Sequencer.PathEndBehavior`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:62`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>路径结束行为。</summary>

#### `YamaEngine.Sequencer.CinemachineBlend`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>相机混合定义：描述从源相机到目标相机的过渡方式。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VirtualCamera? SourceCamera` | 80 | summary>源虚拟相机。</summary> |
| `VirtualCamera? TargetCamera` | 83 | summary>目标虚拟相机。</summary> |
| `double Duration` | 86 | summary>混合总时间（秒）。</summary> |
| `CinemachineBlendStyle Style` | 89 | summary>混合风格。</summary> |
| `Func<float, float>? CustomCurve` | 92 | summary>自定义混合曲线（Style=CustomCurve 时使用）。</summary> |
| `float Progress` | 95 | summary>混合进度（0=源，1=目标）。</summary> |
| `bool IsComplete` | 101 | summary>混合是否完成。</summary> |
| `float GetBlendWeight()` | 104 | summary>计算当前混合权重。</summary> |
| `void Update(double deltaTime)` | 125 | summary>更新混合进度。</summary> |
| `void Reset()` | 141 | summary>重置混合。</summary> |

#### `YamaEngine.Sequencer.VirtualCamera`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:161`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 虚拟相机基类：所有 Cinemachine 相机的共同抽象。 / 不直接渲染，而是计算理想相机状态，由 CinemachineBrain 应用到输出相机。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 164 | summary>相机唯一标识。</summary> |
| `string Name` | 167 | summary>相机名称。</summary> |
| `int Priority` | 170 | summary>优先级（数值越大优先级越高）。</summary> |
| `bool IsActive` | 173 | summary>是否激活。</summary> |
| `double BlendTime` | 176 | summary>混合时间（切换到此相机时的过渡时长）。</summary> |
| `CinemachineBlendStyle BlendStyle` | 179 | summary>混合风格。</summary> |
| `Func<float, float>? CustomBlendCurve` | 182 | summary>自定义混合曲线。</summary> |
| `VirtualCameraState State` | 185 | summary>相机当前状态。</summary> |
| `Vector3 CurrentPosition` | 188 | summary>当前计算的相机位置。</summary> |
| `Quaternion CurrentRotation` | 191 | summary>当前计算的相机朝向（旋转四元数）。</summary> |
| `float CurrentFOV` | 194 | summary>当前计算的 FOV。</summary> |
| `object? OutputCamera` | 197 | summary>输出相机的引用（实际渲染用相机）。</summary> |
| `CameraNoise? Noise` | 200 | summary>关联的震动噪声。</summary> |
| `CameraShake? Shake` | 203 | summary>关联的震动配置。</summary> |
| `object? FollowTarget` | 206 | summary>跟随目标对象。</summary> |
| `object? LookAtTarget` | 209 | summary>看向目标对象。</summary> |
| `VirtualCamera()` | 211 |  |
| `VirtualCamera(string name, int priority = 10)` | 213 |  |
| `virtual void UpdateState(float deltaTime)` | 220 | summary>更新相机状态（每帧调用）。</summary> |
| `virtual (Vector3 position, Quaternion rotation, float fov) GetState()` | 232 | summary>获取相机状态（位置、旋转、FOV）。</summary> |
| `void SetDirectState(Vector3 position, Quaternion rotation, float fov)` | 238 | summary>设置直接位置（用于编辑器预览）。</summary> |
| `static Quaternion QuaternionMultiply(Quaternion a, Quaternion b)` | 246 | summary>四元数乘法辅助。</summary> |

#### `YamaEngine.Sequencer.FollowCamera`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:265`
- 继承/泛型尾缀：`: VirtualCamera`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 跟随相机：跟随目标对象移动。 / 支持偏移、阻尼、死区、硬限/软限、lookahead。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 FollowOffset` | 268 | summary>跟随偏移（相对目标的本地偏移）。</summary> |
| `float PositionDamping` | 271 | summary>位置阻尼系数（0=无阻尼，1=最大阻尼）。</summary> |
| `float RotationDamping` | 274 | summary>旋转阻尼系数。</summary> |
| `float DeadZoneRadius` | 277 | summary>死区半径（目标移动小于此值不触发跟随）。</summary> |
| `float HardLimitDistance` | 280 | summary>硬限（跟随距离的绝对上限）。</summary> |
| `float SoftLimitDistance` | 283 | summary>软限（超过此距离开始拉回）。</summary> |
| `float SoftLimitForce` | 286 | summary>软限区内的拉回力度。</summary> |
| `float LookaheadTime` | 289 | summary>前瞻（lookahead）：预测目标移动方向。</summary> |
| `float LookaheadSmoothing` | 292 | summary>前瞻平滑度。</summary> |
| `FollowCamera()` | 300 |  |
| `FollowCamera(string name, int priority = 10) : base(name, priority)` | 301 |  |
| `override void UpdateState(float deltaTime)` | 303 |  |

#### `YamaEngine.Sequencer.LookAtCamera`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:344`
- 继承/泛型尾缀：`: VirtualCamera`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 看向相机：保持看向目标对象，支持阻尼、维持、死区、偏移。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 LookAtOffset` | 347 | summary>看向偏移（相对目标的偏移）。</summary> |
| `float RotationDamping` | 350 | summary>旋转阻尼系数。</summary> |
| `bool MaintainLookAt` | 353 | summary>是否在目标消失时维持最后的朝向。</summary> |
| `float DeadZoneAngle` | 356 | summary>死区角度（度）。</summary> |
| `LookAtCamera()` | 361 |  |
| `LookAtCamera(string name, int priority = 10) : base(name, priority)` | 362 |  |
| `override void UpdateState(float deltaTime)` | 364 |  |

#### `YamaEngine.Sequencer.FreeLookCamera`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:413`
- 继承/泛型尾缀：`: VirtualCamera`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 自由观察相机（FreeLook）：3 个环形区域（顶部/中部/底部）， / 各有独立 rig，可在 3 个区域间平滑过渡。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FreeLookRig TopRig` | 416 | summary>顶部 Rig 配置。</summary> |
| `FreeLookRig MiddleRig` | 419 | summary>中部 Rig 配置。</summary> |
| `FreeLookRig BottomRig` | 422 | summary>底部 Rig 配置。</summary> |
| `Vector3 OrbitAxis` | 425 | summary>围绕的轴线（X=左右，Y=上下）。</summary> |
| `float VerticalAngle` | 428 | summary>当前垂直角度（-1=底部，0=中部，1=顶部）。</summary> |
| `float HorizontalAngle` | 431 | summary>当前水平角度（度）。</summary> |
| `float VerticalSpeed` | 434 | summary>垂直角度变化速度。</summary> |
| `float HorizontalSpeed` | 437 | summary>水平角度变化速度。</summary> |
| `FreeLookCamera()` | 439 |  |
| `FreeLookCamera(string name, int priority = 10) : base(name, priority)` | 440 |  |
| `override void UpdateState(float deltaTime)` | 442 |  |

#### `YamaEngine.Sequencer.FreeLookRig`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:460`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>FreeLook 相机的单个 Rig（环带配置）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 463 | summary>围绕半径。</summary> |
| `float Height` | 466 | summary>高度偏移。</summary> |
| `float Damping` | 469 | summary>阻尼系数。</summary> |
| `Vector3 GetRigPosition(object? target, float horizontalAngle, Vector3 orbitAxis)` | 471 |  |

#### `YamaEngine.Sequencer.GroupCamera`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:489`
- 继承/泛型尾缀：`: VirtualCamera`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 组合相机（Group）：同时跟踪多个目标， / 使用不同的组合模式决定如何构图。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<object?> Targets` | 492 | summary>目标列表。</summary> |
| `GroupComposeMode ComposeMode` | 495 | summary>组合模式。</summary> |
| `float FrameSize` | 498 | summary>框架大小（屏幕空间占比）。</summary> |
| `Vector3 Displacement` | 501 | summary>位移（整体偏移）。</summary> |
| `float Damping` | 504 | summary>阻尼系数。</summary> |
| `Func<object?, Vector3>? GetTargetPosition` | 507 | summary>目标位置获取回调。</summary> |
| `GroupCamera()` | 509 |  |
| `GroupCamera(string name, int priority = 10) : base(name, priority)` | 510 |  |
| `override void UpdateState(float deltaTime)` | 512 |  |

#### `YamaEngine.Sequencer.PathCamera`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:552`
- 继承/泛型尾缀：`: VirtualCamera`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 路径相机：沿预定义路径移动。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> PathPoints` | 555 | summary>路径点列表。</summary> |
| `float Speed` | 558 | summary>移动速度（单位/秒）。</summary> |
| `int OrientMode` | 561 | summary>朝向模式：沿路径方向 / 固定朝向 / 看向目标。</summary> |
| `Quaternion FixedRotation` | 564 | summary>固定朝向。</summary> |
| `PathEndBehavior EndBehavior` | 567 | summary>路径结束行为。</summary> |
| `float PathProgress` | 570 | summary>当前路径进度（0~1）。</summary> |
| `PathCamera()` | 575 |  |
| `PathCamera(string name, int priority = 10) : base(name, priority)` | 576 |  |
| `override void UpdateState(float deltaTime)` | 578 |  |

#### `YamaEngine.Sequencer.StateDrivenCamera`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:687`
- 继承/泛型尾缀：`: VirtualCamera`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 状态驱动相机：根据状态自动切换到对应的子相机。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<string, VirtualCamera> StateCameraMap` | 690 | summary>状态→相机映射。</summary> |
| `string CurrentState` | 693 | summary>当前状态。</summary> |
| `VirtualCamera? DefaultCamera` | 696 | summary>默认相机（无匹配状态时使用）。</summary> |
| `Action<string>? OnStateChanged` | 699 | summary>状态切换回调（由外部状态机驱动）。</summary> |
| `VirtualCamera? ActiveChildCamera` | 702 | summary>当前活跃的子相机。</summary> |
| `StateDrivenCamera()` | 704 |  |
| `StateDrivenCamera(string name, int priority = 10) : base(name, priority)` | 705 |  |
| `void SetState(string state)` | 708 | summary>设置当前状态。</summary> |
| `override void UpdateState(float deltaTime)` | 723 |  |

#### `YamaEngine.Sequencer.ClearShotCamera`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:746`
- 继承/泛型尾缀：`: VirtualCamera`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 智能最佳镜头（ClearShot）：维护多个候选相机， / 通过评分系统自动选择当前最佳构图。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<VirtualCamera> CandidateCameras` | 749 | summary>候选相机列表。</summary> |
| `Func<VirtualCamera, float>? ScoreCamera` | 752 | summary>评分回调（返回 0~1 的分数）。</summary> |
| `VirtualCamera? BestCamera` | 755 | summary>当前最佳相机。</summary> |
| `float SwitchThreshold` | 758 | summary>最低切换阈值（分数差值大于此值才切换）。</summary> |
| `double ScoreRefreshInterval` | 764 | summary>评分刷新间隔（秒）。</summary> |
| `ClearShotCamera()` | 769 |  |
| `ClearShotCamera(string name, int priority = 10) : base(name, priority)` | 770 |  |
| `override void UpdateState(float deltaTime)` | 772 |  |

#### `YamaEngine.Sequencer.CameraShake`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:826`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>相机震动配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 829 | summary>震动名称。</summary> |
| `float Intensity` | 832 | summary>震动强度。</summary> |
| `float Frequency` | 835 | summary>震动频率。</summary> |
| `Vector3 PositionAmplitude` | 838 | summary>位置震动幅度。</summary> |
| `Vector3 RotationAmplitude` | 841 | summary>旋转震动幅度（欧拉角，度）。</summary> |
| `float Damping` | 844 | summary>阻尼（震动衰减速度）。</summary> |
| `int RandomSeed` | 847 | summary>随机种子（确保可重现）。</summary> |
| `float Duration` | 850 | summary>震动持续时间（秒，0=无限）。</summary> |
| `float ElapsedTime` | 853 | summary>当前已运行时间。</summary> |
| `bool IsActive` | 856 | summary>震动是否活跃。</summary> |
| `void Start()` | 861 | summary>开始震动。</summary> |
| `void Stop()` | 869 | summary>停止震动。</summary> |
| `(Vector3 position, Quaternion rotation) Evaluate(float deltaTime)` | 875 | summary>评估震动偏移。</summary> |
| `void Reset()` | 911 | summary>重置震动状态。</summary> |

#### `YamaEngine.Sequencer.CameraNoiseType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:923`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>噪声类型。</summary>

#### `YamaEngine.Sequencer.CameraNoise`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:933`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 相机噪声：为相机提供持续的细微抖动效果。 / 支持基本噪声和 Perlin 噪声，支持多频率叠加。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CameraNoiseType NoiseType` | 936 | summary>噪声类型。</summary> |
| `float PositionIntensity` | 939 | summary>位置噪声强度。</summary> |
| `float RotationIntensity` | 942 | summary>旋转噪声强度（度）。</summary> |
| `float Frequency` | 945 | summary>频率。</summary> |
| `List<NoiseLayer> Layers` | 948 | summary>多频率叠加层。</summary> |
| `CameraNoise()` | 954 | summary>简易 Perlin 噪声状态。</summary> |
| `(Vector3 position, Quaternion rotation) Evaluate(float deltaTime)` | 961 | summary>评估噪声偏移。</summary> |

#### `YamaEngine.Sequencer.NoiseLayer`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:1013`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>噪声层：用于多频率叠加。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float PositionIntensity` | 1016 | summary>位置强度。</summary> |
| `float RotationIntensity` | 1019 | summary>旋转强度。</summary> |
| `float FrequencyMultiplier` | 1022 | summary>频率倍率。</summary> |

#### `YamaEngine.Sequencer.ImpulseListener`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:1032`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 冲量监听器：接收震动事件（冲量），支持频道过滤、叠加、衰减。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Channel` | 1035 | summary>频道名称（空字符串=所有频道）。</summary> |
| `bool IsEnabled` | 1038 | summary>是否启用。</summary> |
| `float Gain` | 1041 | summary>冲量增益。</summary> |
| `bool UseDecay` | 1044 | summary>衰减模式。</summary> |
| `Vector3 CurrentPositionOffset` | 1050 | summary>当前总冲量偏移。</summary> |
| `Quaternion CurrentRotationOffset` | 1051 |  |
| `void ReceiveImpulse(CameraShake shake, string channel = "")` | 1054 | summary>接收冲量事件。</summary> |
| `void Update(float deltaTime)` | 1069 | summary>每帧更新。</summary> |
| `CameraShake Shake` | 1097 |  |
| `float RemainingTime` | 1098 |  |
| `float TotalTime` | 1099 |  |

#### `YamaEngine.Sequencer.CinemachineBrain`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/CinemachineSystem.cs:1111`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / Cinemachine 大脑：管理所有虚拟相机，根据优先级自动切换， / 处理混合过渡、无效回退、用户控制覆盖。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VirtualCamera? ActiveCamera` | 1120 | summary>当前输出相机。</summary> |
| `VirtualCamera? FallbackCamera` | 1123 | summary>默认回退相机。</summary> |
| `ImpulseListener ImpulseListener` | 1126 | summary>冲量监听器。</summary> |
| `bool IsUserOverride` | 1129 | summary>用户控制覆盖状态。</summary> |
| `float UserOverrideRecoveryDelay` | 1132 | summary>用户覆盖恢复延迟（秒）。</summary> |
| `Action<Vector3, Quaternion, float>? ApplyToOutputCamera` | 1141 | summary>输出相机更新回调。</summary> |
| `event Action<VirtualCamera?, VirtualCamera?>? OnCameraSwitch` | 1144 | summary>相机切换事件。</summary> |
| `IReadOnlyList<VirtualCamera> Cameras` | 1147 | summary>获取所有相机（只读）。</summary> |
| `CinemachineBrain()` | 1149 |  |
| `void AddCamera(VirtualCamera camera)` | 1152 | summary>注册虚拟相机。</summary> |
| `bool RemoveCamera(VirtualCamera camera)` | 1160 | summary>移除虚拟相机。</summary> |
| `void TriggerImpulse(CameraShake shake, string channel = "")` | 1172 | summary>触发冲量事件（震动）。</summary> |
| `void BeginUserOverride()` | 1178 | summary>开始用户控制覆盖。</summary> |
| `void EndUserOverride()` | 1187 | summary>结束用户控制覆盖，恢复之前的相机。</summary> |
| `void Update(float deltaTime)` | 1195 | summary>每帧更新大脑。</summary> |

### 源文件 `YamaEngine/Sequencer/SequenceAssetSystem.cs`

该文件 857 行；下列 10 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `System.Text`, `System.Text.Json`

#### `YamaEngine.Sequencer.SequenceAsset`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceAssetSystem.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 序列资产：序列的持久化存储单元。 / 包含序列定义、元数据、版本信息。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid AssetId` | 32 | summary>资产唯一标识。</summary> |
| `string AssetName` | 35 | summary>资产名称。</summary> |
| `string FilePath` | 38 | summary>资产文件路径。</summary> |
| `int Version` | 41 | summary>资产版本号。</summary> |
| `string EngineVersion` | 44 | summary>引擎版本（创建时）。</summary> |
| `DateTime CreatedTime` | 47 | summary>创建时间。</summary> |
| `DateTime ModifiedTime` | 50 | summary>修改时间。</summary> |
| `string Author` | 53 | summary>创建者。</summary> |
| `string Description` | 56 | summary>描述。</summary> |
| `HashSet<string> Tags` | 59 | summary>标签。</summary> |
| `Sequence? SequenceData` | 62 | summary>序列数据（核心序列定义）。</summary> |
| `Dictionary<string, object> Metadata` | 65 | summary>资产元数据（自定义键值对）。</summary> |
| `byte[]? Thumbnail` | 68 | summary>缩略图数据（PNG 字节数组）。</summary> |
| `bool IsDirty` | 71 | summary>资产是否已修改（未保存）。</summary> |
| `List<string> Dependencies` | 74 | summary>依赖的其他资产列表。</summary> |
| `SequenceAsset()` | 76 |  |
| `SequenceAsset(string name)` | 78 |  |
| `string Serialize()` | 86 | summary>将序列资产序列化为 JSON。</summary> |
| `void MarkDirty()` | 129 | summary>标记资产已修改。</summary> |
| `void MarkSaved()` | 136 | summary>标记资产已保存。</summary> |
| `void AddDependency(string assetPath)` | 143 | summary>添加依赖。</summary> |
| `void RemoveDependency(string assetPath)` | 150 | summary>移除依赖。</summary> |
| `void BumpVersion()` | 156 | summary>更新版本号。</summary> |

#### `YamaEngine.Sequencer.SequenceTemplate`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceAssetSystem.cs:171`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 序列模板：预定义的序列蓝图。 / 支持参数化配置，可快速实例化为具体的序列。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TemplateName` | 174 | summary>模板名称。</summary> |
| `string Description` | 177 | summary>模板描述。</summary> |
| `string Category` | 180 | summary>模板类别（如 "对话"、"战斗"、"过场"）。</summary> |
| `List<TemplateParameter> Parameters` | 183 | summary>模板参数定义。</summary> |
| `Func<Dictionary<string, object>, Sequence>? CreateSequenceFunc` | 186 | summary>模板创建委托：根据参数创建序列。</summary> |
| `byte[]? Thumbnail` | 189 | summary>模板缩略图。</summary> |
| `SequenceTemplate()` | 191 |  |
| `SequenceTemplate(string name, string description)` | 193 |  |
| `Sequence? Instantiate(Dictionary<string, object>? paramValues = null)` | 200 | summary>使用指定参数实例化序列。</summary> |

#### `YamaEngine.Sequencer.TemplateParameter`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceAssetSystem.cs:218`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>模板参数定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 221 | summary>参数名称。</summary> |
| `string DisplayName` | 224 | summary>参数显示名称。</summary> |
| `string TypeName` | 227 | summary>参数类型名称。</summary> |
| `object DefaultValue` | 230 | summary>默认值。</summary> |
| `double MinValue` | 233 | summary>最小值（数值类型）。</summary> |
| `double MaxValue` | 236 | summary>最大值（数值类型）。</summary> |
| `string Description` | 239 | summary>参数描述。</summary> |
| `TemplateParameter()` | 241 |  |
| `TemplateParameter(string name, object defaultValue, string typeName = "float")` | 243 |  |

#### `YamaEngine.Sequencer.SequenceInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceAssetSystem.cs:260`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 序列运行时实例：从 SequenceAsset 实例化而来的可播放序列。 / 管理绑定解析、运行时状态、生命周期。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid InstanceId` | 263 | summary>实例唯一标识。</summary> |
| `SequenceAsset? SourceAsset` | 266 | summary>源资产引用。</summary> |
| `Sequence? Sequence` | 269 | summary>实例化后的序列。</summary> |
| `SequencerController? Controller` | 272 | summary>实例的播放控制器。</summary> |
| `object? BindingsContext` | 275 | summary>运行时绑定上下文。</summary> |
| `SequenceInstanceState State` | 278 | summary>实例状态。</summary> |
| `string InstanceName` | 281 | summary>实例名称。</summary> |
| `Dictionary<string, object> BindingOverrides` | 284 | summary>绑定覆盖列表（运行时覆盖资产中的绑定）。</summary> |
| `event Action<SequenceInstanceState, SequenceInstanceState>? OnStateChanged` | 287 | summary>状态变化事件。</summary> |
| `event Action? OnPlaybackCompleted` | 290 | summary>播放完成事件。</summary> |
| `SequenceInstance()` | 292 |  |
| `bool InstantiateFromAsset(SequenceAsset asset, object? context = null)` | 295 | summary>从资产实例化。</summary> |
| `void Initialize()` | 342 | summary>初始化并解析绑定。</summary> |
| `void Play()` | 351 | summary>播放实例。</summary> |
| `void Pause()` | 361 | summary>暂停。</summary> |
| `void Resume()` | 368 | summary>恢复播放。</summary> |
| `void Stop()` | 375 | summary>停止。</summary> |
| `void Tick(double deltaTime)` | 382 | summary>每帧更新。</summary> |
| `void Destroy()` | 388 | summary>销毁实例，释放资源。</summary> |

#### `YamaEngine.Sequencer.SequenceInstanceState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequenceAssetSystem.cs:414`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>序列实例状态。</summary>

#### `YamaEngine.Sequencer.SequenceExportFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequenceAssetSystem.cs:437`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>导出格式。</summary>

#### `YamaEngine.Sequencer.SequenceExportConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceAssetSystem.cs:454`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>导出配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SequenceExportFormat Format` | 457 | summary>导出格式。</summary> |
| `string OutputPath` | 460 | summary>输出文件路径。</summary> |
| `int ResolutionWidth` | 463 | summary>分辨率宽度。</summary> |
| `int ResolutionHeight` | 466 | summary>分辨率高度。</summary> |
| `double FrameRate` | 469 | summary>帧率。</summary> |
| `int Quality` | 472 | summary>视频编码质量 (0~100)。</summary> |
| `double StartTime` | 475 | summary>导出范围起始。</summary> |
| `double EndTime` | 478 | summary>导出范围结束。</summary> |
| `bool IncludeAudio` | 481 | summary>是否包含音频轨道。</summary> |
| `double BakeFrameRate` | 484 | summary>烘焙帧率（仅烘焙动画时使用）。</summary> |
| `Action<float>? OnProgress` | 487 | summary>导出进度回调 (0~1)。</summary> |
| `Action<bool, string>? OnComplete` | 490 | summary>导出完成回调。</summary> |

#### `YamaEngine.Sequencer.SequenceExport`

- 类别：`public static class`
- 声明位置：`YamaEngine/Sequencer/SequenceAssetSystem.cs:496`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 序列导出器：将序列导出为各种格式。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string ExportToJSON(Sequence sequence)` | 499 | summary>导出序列到 JSON。</summary> |
| `static Sequence? ImportFromJSON(string json)` | 560 | summary>从 JSON 导入序列。</summary> |
| `static List<Dictionary<string, object>> BakeToAnimation(` | 576 | summary>烘焙序列到动画数据（采样所有 Transform 轨道）。</summary> |
| `static string ExportTimelineCSV(Sequence sequence)` | 611 | summary>导出为 CSV 格式的时间线摘要。</summary> |

#### `YamaEngine.Sequencer.SequencePreview`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceAssetSystem.cs:641`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 序列预览：提供缩略图生成、预览播放和低质量预览功能。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SequenceAsset? Asset` | 644 | summary>关联的序列资产。</summary> |
| `double ThumbnailTime` | 647 | summary>缩略图帧（在序列的哪个时间点生成缩略图）。</summary> |
| `int ThumbnailWidth` | 650 | summary>缩略图分辨率。</summary> |
| `int ThumbnailHeight` | 653 | summary>缩略图分辨率。</summary> |
| `float LowQualityScale` | 656 | summary>低质量预览分辨率倍率（相对原始分辨率的百分比）。</summary> |
| `bool IsPreviewPlaying` | 662 | summary>是否正在预览播放。</summary> |
| `Func<Sequence, double, int, int, byte[]?>? GenerateThumbnailFunc` | 666 | summary>生成缩略图回调。</summary> |
| `byte[]? GenerateThumbnail()` | 669 | summary>生成缩略图。</summary> |
| `void StartPreview(double startTime = 0, float qualityScale = 0.5f)` | 676 | summary>开始预览播放。</summary> |
| `void StopPreview()` | 686 | summary>停止预览播放。</summary> |
| `void UpdatePreview(double deltaTime)` | 693 | summary>更新预览。</summary> |
| `double GetPreviewTime()` | 699 | summary>获取预览的当前时间。</summary> |
| `List<byte[]?> GenerateTimelineStrip(int frameCount)` | 705 | summary>生成多帧预览条（用于时间轴缩略图条）。</summary> |

#### `YamaEngine.Sequencer.SequenceAssetRegistry`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceAssetSystem.cs:736`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 序列资产注册表：管理所有序列资产的注册与查找。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<SequenceAsset>? OnAssetRegistered` | 748 | summary>资产注册事件。</summary> |
| `event Action<SequenceAsset>? OnAssetUnregistered` | 751 | summary>资产注销事件。</summary> |
| `IReadOnlyCollection<SequenceAsset> Assets` | 754 | summary>获取所有资产。</summary> |
| `IReadOnlyCollection<SequenceTemplate> Templates` | 757 | summary>获取所有模板。</summary> |
| `IReadOnlyCollection<SequenceInstance> Instances` | 760 | summary>获取所有活跃实例。</summary> |
| `void RegisterAsset(SequenceAsset asset)` | 763 | summary>注册资产。</summary> |
| `bool UnregisterAsset(Guid assetId)` | 771 | summary>注销资产。</summary> |
| `SequenceAsset? FindAsset(Guid assetId)` | 782 | summary>按 ID 查找资产。</summary> |
| `SequenceAsset? FindAssetByName(string name)` | 788 | summary>按名称查找资产。</summary> |
| `void RegisterTemplate(SequenceTemplate template)` | 796 | summary>注册模板。</summary> |
| `SequenceTemplate? FindTemplate(string templateName)` | 803 | summary>按名称查找模板。</summary> |
| `SequenceInstance? CreateInstance(SequenceAsset asset, object? context = null)` | 809 | summary>创建运行时实例。</summary> |
| `SequenceInstance? CreateInstanceFromTemplate(` | 822 | summary>通过模板创建实例。</summary> |
| `bool DestroyInstance(Guid instanceId)` | 843 | summary>销毁实例。</summary> |
| `int ActiveInstanceCount` | 855 | summary>获取活跃实例数量。</summary> |

### 源文件 `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs`

该文件 1262 行；下列 8 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `System.Text`, `System.Text.Json`

#### `YamaEngine.Sequencer.CurveInterpolationMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequenceCurveEditorSystem.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>曲线插值模式。</summary>

#### `YamaEngine.Sequencer.CurveExtrapolationMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequenceCurveEditorSystem.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>外推模式：曲线范围之外的取值方式。</summary>

#### `YamaEngine.Sequencer.TangentMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequenceCurveEditorSystem.cs:58`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>关键帧切线模式。</summary>

#### `YamaEngine.Sequencer.CurveKeyframe`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceCurveEditorSystem.cs:75`
- 继承/泛型尾缀：`: IComparable<CurveKeyframe>`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>曲线关键帧：曲线上的一个数据点，携带切线信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 78 | summary>关键帧唯一标识。</summary> |
| `double Time` | 81 | summary>时间（秒/帧）。</summary> |
| `float Value` | 84 | summary>数值。</summary> |
| `Vector2 TangentIn` | 87 | summary>入切线（控制左侧曲率，X 分量代表时间偏移，Y 分量代表值偏移）。</summary> |
| `Vector2 TangentOut` | 90 | summary>出切线（控制右侧曲率）。</summary> |
| `CurveInterpolationMode InterpolationMode` | 93 | summary>插值模式（此帧到下一帧之间使用）。</summary> |
| `TangentMode TangentMode` | 96 | summary>切线模式。</summary> |
| `bool IsTangentBroken` | 99 | summary>是否切线断裂（入/出切线独立）。</summary> |
| `bool IsSelected` | 102 | summary>是否选中（编辑器状态）。</summary> |
| `CurveKeyframe()` | 104 |  |
| `CurveKeyframe(double time, float value)` | 106 |  |
| `CurveKeyframe(double time, float value, Vector2 tangentIn, Vector2 tangentOut)` | 112 |  |
| `YamaEngine.DataSystem.CurveInterpMode InterpMode` | 123 | summary>插值模式别名 (DataSystem.CurveInterpMode 兼容)。</summary> |
| `float LeaveTangent` | 142 | summary>出切线 (Y 分量) 别名。</summary> |
| `float ArriveTangent` | 145 | summary>入切线 (Y 分量) 别名。</summary> |
| `CurveKeyframe(float time, float value, YamaEngine.DataSystem.CurveInterpMode mode)` | 147 |  |
| `CurveKeyframe(double time, float value, YamaEngine.DataSystem.CurveInterpMode mode,` | 154 |  |
| `int CompareTo(CurveKeyframe? other)` | 164 |  |
| `void ComputeAutoTangent(CurveKeyframe? prev, CurveKeyframe? next)` | 171 | summary>自动计算平滑切线（基于相邻关键帧）。</summary> |
| `Dictionary<string, object> ToDict()` | 214 | summary>序列化为 JSON 字典。</summary> |

#### `YamaEngine.Sequencer.SequenceCurve`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceCurveEditorSystem.cs:239`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 序列曲线：关键帧容器与求值器。 / 支持多种插值模式和外推模式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 242 | summary>曲线名称。</summary> |
| `uint Color` | 245 | summary>曲线显示颜色。</summary> |
| `CurveExtrapolationMode PreExtrapolation` | 248 | summary>预外推模式（曲线起点之前）。</summary> |
| `CurveExtrapolationMode PostExtrapolation` | 251 | summary>后外推模式（曲线终点之后）。</summary> |
| `Func<CurveKeyframe, CurveKeyframe, float, float>? CustomInterpolation` | 254 | summary>自定义插值委托（CurveInterpolationMode.Custom 时使用）。</summary> |
| `IReadOnlyList<CurveKeyframe> Keyframes` | 260 | summary>关键帧只读访问。</summary> |
| `int KeyframeCount` | 263 | summary>关键帧数量。</summary> |
| `bool IsEmpty` | 266 | summary>曲线是否为空。</summary> |
| `(double startTime, double endTime) TimeRange` | 269 | summary>曲线时间范围。</summary> |
| `SequenceCurve()` | 278 |  |
| `SequenceCurve(string name)` | 280 |  |
| `CurveKeyframe AddKeyframe(double time, float value)` | 288 | summary>添加关键帧。</summary> |
| `CurveKeyframe AddKeyframe(CurveKeyframe keyframe)` | 295 | summary>添加关键帧（带完整参数）。</summary> |
| `bool RemoveKeyframe(CurveKeyframe keyframe)` | 304 | summary>移除关键帧。</summary> |
| `bool RemoveKeyframeById(Guid id)` | 315 | summary>按 ID 移除关键帧。</summary> |
| `CurveKeyframe? FindKeyframeAt(double time, double epsilon = 0.001)` | 330 | summary>按时间查找关键帧。</summary> |
| `void RecomputeAutoTangents()` | 340 | summary>重新计算所有自动切线。</summary> |
| `float Evaluate(double time)` | 356 | summary>在指定时间采样曲线值。</summary> |
| `string ExportCSV()` | 558 | summary>导出为 CSV 格式。</summary> |
| `void ImportCSV(string csv)` | 570 | summary>从 CSV 导入。</summary> |
| `string ExportJSON()` | 593 | summary>导出为 JSON 格式。</summary> |
| `void ImportJSON(string json)` | 611 | summary>从 JSON 导入。</summary> |
| `byte[] ExportBinary()` | 649 | summary>导出为二进制格式。</summary> |
| `void ImportBinary(byte[] data)` | 675 | summary>从二进制导入。</summary> |

#### `YamaEngine.Sequencer.CurveEvaluator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Sequencer/SequenceCurveEditorSystem.cs:708`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>曲线评估工具集：采样、积分、微分、长度计算。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<(double time, float value)> Sample(SequenceCurve curve, double startTime, double endTime, int sampleCount)` | 711 | summary>均匀采样曲线，返回采样点列表。</summary> |
| `static float Integrate(SequenceCurve curve, double startTime, double endTime, int steps = 100)` | 725 | summary>计算曲线的数值积分（梯形法）。</summary> |
| `static float Differentiate(SequenceCurve curve, double time, double delta = 0.001)` | 742 | summary>计算曲线在指定时间点的数值导数。</summary> |
| `static float CalculateLength(SequenceCurve curve, double startTime, double endTime, int steps = 100)` | 750 | summary>计算曲线近似弧长。</summary> |

#### `YamaEngine.Sequencer.CurveOperations`

- 类别：`public static class`
- 声明位置：`YamaEngine/Sequencer/SequenceCurveEditorSystem.cs:773`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>曲线操作工具集：复制、粘贴、镜像、反转、循环、缩放、偏移、烘焙、简化。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static SequenceCurve Clone(SequenceCurve source)` | 776 | summary>复制曲线。</summary> |
| `static void MirrorHorizontal(SequenceCurve curve)` | 800 | summary>镜像曲线（水平翻转，以零值为中心）。</summary> |
| `static void MirrorVertical(SequenceCurve curve)` | 811 | summary>镜像曲线（垂直翻转，以曲线中点时间为中心）。</summary> |
| `static void Reverse(SequenceCurve curve)` | 825 | summary>反转曲线（时间轴反转）。</summary> |
| `static void Scale(SequenceCurve curve, float timeScale = 1.0f, float valueScale = 1.0f, double pivotTime = 0)` | 838 | summary>缩放曲线（时间缩放 + 值缩放）。</summary> |
| `static void Offset(SequenceCurve curve, double timeOffset = 0, float valueOffset = 0)` | 850 | summary>偏移曲线（时间偏移 + 值偏移）。</summary> |
| `static void LoopCurve(SequenceCurve curve, int times)` | 860 | summary>循环曲线（复制曲线内容 N 次）。</summary> |
| `static SequenceCurve Bake(SequenceCurve source, double frameRate, double startTime, double endTime)` | 885 | summary>烘焙曲线：将曲线按固定帧率采样为新的常量关键帧。</summary> |
| `static void Simplify(SequenceCurve curve, float tolerance = 0.1f)` | 901 | summary>简化曲线：使用 Ramer-Douglas-Peucker 算法减少关键帧数量。</summary> |

#### `YamaEngine.Sequencer.CurveEditor`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceCurveEditorSystem.cs:980`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 曲线编辑器：管理曲线的选择、操作、显示参数。 / 支持贝塞尔手柄编辑、框选、对齐、平铺等编辑器功能。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<SequenceCurve> Curves` | 989 | summary>获取所有曲线。</summary> |
| `IReadOnlyCollection<Guid> SelectedKeyframeIds` | 992 | summary>选中的关键帧。</summary> |
| `(double startTime, double endTime) ViewTimeRange` | 997 | summary>视图时间范围（可见区域）。</summary> |
| `(float minValue, float maxValue) ViewValueRange` | 1000 | summary>视图值范围。</summary> |
| `Vector2 ViewPan` | 1003 | summary>视图平移（像素偏移）。</summary> |
| `Vector2 ViewZoom` | 1006 | summary>视图缩放。</summary> |
| `bool ShowGrid` | 1009 | summary>是否显示网格。</summary> |
| `double GridSpacing` | 1012 | summary>网格线间距。</summary> |
| `void AddCurve(SequenceCurve curve)` | 1017 | summary>添加曲线到编辑器。</summary> |
| `bool RemoveCurve(SequenceCurve curve)` | 1024 | summary>从编辑器移除曲线。</summary> |
| `void SelectKeyframe(Guid keyframeId)` | 1032 | summary>选中关键帧。</summary> |
| `void DeselectKeyframe(Guid keyframeId)` | 1038 | summary>取消选中关键帧。</summary> |
| `void ToggleKeyframeSelection(Guid keyframeId)` | 1044 | summary>切换关键帧选择。</summary> |
| `void SelectAll()` | 1051 | summary>全选。</summary> |
| `void DeselectAll()` | 1059 | summary>取消全选。</summary> |
| `void BoxSelect(double startTime, float minValue, double endTime, float maxValue)` | 1065 | summary>框选（选择在矩形范围内的关键帧）。</summary> |
| `CurveKeyframe? AddKeyframe(SequenceCurve curve, double time, float value)` | 1083 | summary>添加关键帧到指定曲线。</summary> |
| `int DeleteSelectedKeyframes()` | 1090 | summary>删除选中的关键帧。</summary> |
| `void DragSelectedKeyframes(double deltaTime, float deltaValue)` | 1109 | summary>拖拽选中的关键帧。</summary> |
| `void DistributeSelectedKeyframes()` | 1128 | summary>平铺关键帧（均匀分布时间）。</summary> |
| `void AlignSelectedValues()` | 1152 | summary>对齐关键帧值（将选中关键帧值设为平均值）。</summary> |
| `void SetTangentIn(Guid keyframeId, Vector2 tangentIn)` | 1172 | summary>设置关键帧的入切线。</summary> |
| `void SetTangentOut(Guid keyframeId, Vector2 tangentOut)` | 1187 | summary>设置关键帧的出切线。</summary> |
| `void ToggleTangentBroken(Guid keyframeId)` | 1201 | summary>切换切线断裂模式。</summary> |
| `void ZoomView(float zoomDelta, Vector2 center)` | 1211 | summary>缩放视图。</summary> |
| `void PanView(Vector2 delta)` | 1219 | summary>平移视图。</summary> |
| `void FitViewToContent()` | 1225 | summary>适配视图到曲线内容。</summary> |

### 源文件 `YamaEngine/Sequencer/SequenceDirectorSystem.cs`

该文件 976 行；下列 14 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Sequencer.SequenceState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequenceDirectorSystem.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>过场动画状态。</summary>

#### `YamaEngine.Sequencer.InterruptResumePolicy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequenceDirectorSystem.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>中断恢复策略。</summary>

#### `YamaEngine.Sequencer.SkipPolicy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequenceDirectorSystem.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>跳过策略。</summary>

#### `YamaEngine.Sequencer.BranchType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequenceDirectorSystem.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>分支类型。</summary>

#### `YamaEngine.Sequencer.SequenceDirector`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceDirectorSystem.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 过场导演控制器：管理过场动画的高级播放逻辑。 / 支持自动播放、手动触发、排队、中断和优先级管理。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 90 | summary>导演名称。</summary> |
| `SequenceState CurrentState` | 93 | summary>当前播放状态。</summary> |
| `SequenceInstance? CurrentInstance` | 96 | summary>当前播放的序列实例。</summary> |
| `SequenceQueue Queue` | 99 | summary>序列队列。</summary> |
| `SkipPolicy SkipPolicy` | 102 | summary>跳过策略。</summary> |
| `InterruptResumePolicy InterruptPolicy` | 105 | summary>中断恢复策略。</summary> |
| `double CrossFadeDuration` | 108 | summary>交叉淡入淡出时间（秒）。</summary> |
| `bool AutoPlayQueue` | 111 | summary>自动播放下一个队列中的序列。</summary> |
| `int MaxConcurrentInstances` | 114 | summary>最大同时播放实例数（通常为 1）。</summary> |
| `event Action<SequenceState, SequenceState>? OnStateChanged` | 117 | summary>状态变化事件。</summary> |
| `event Action<SequenceInstance>? OnSequenceStarted` | 120 | summary>过场开始事件。</summary> |
| `event Action<SequenceInstance>? OnSequenceCompleted` | 123 | summary>过场完成事件。</summary> |
| `event Action<SequenceInstance>? OnSequenceSkipped` | 126 | summary>过场被跳过事件。</summary> |
| `event Action<SequenceInstance>? OnSequenceInterrupted` | 129 | summary>过场被中断事件。</summary> |
| `IReadOnlyList<SequenceInstance> AllInstances` | 144 | summary>获取所有实例。</summary> |
| `SequenceDirector()` | 146 |  |
| `SequenceDirector(string name)` | 147 |  |
| `void Play(SequenceInstance instance)` | 152 | summary>立即播放指定实例。</summary> |
| `void Enqueue(SequenceInstance instance, double crossFade = -1)` | 175 | summary>将实例加入队列。</summary> |
| `void StopCurrent(bool markCompleted = true)` | 183 | summary>停止当前播放的过场。</summary> |
| `void Skip()` | 199 | summary>跳过当前过场。</summary> |
| `void Pause()` | 254 | summary>暂停当前过场。</summary> |
| `void Resume()` | 262 | summary>恢复当前过场。</summary> |
| `void Interrupt(string reason = "combat")` | 272 | summary>中断当前过场（如战斗触发）。</summary> |
| `void ResumeFromInterrupt()` | 286 | summary>恢复被中断的过场。</summary> |
| `void AddNoSkipPoint(double time)` | 322 | summary>添加不可跳过的时间点。</summary> |
| `void RemoveNoSkipPoint(double time)` | 328 | summary>移除不可跳过的时间点。</summary> |
| `void Tick(double deltaTime)` | 336 | summary>每帧更新。</summary> |

#### `YamaEngine.Sequencer.SequenceQueue`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceDirectorSystem.cs:385`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 序列队列：管理多个序列的排队播放。 / 支持优先级插入、交叉淡入淡出、条件触发。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 391 | summary>队列中的元素数量。</summary> |
| `bool IsEmpty` | 394 | summary>队列是否为空。</summary> |
| `int MaxCapacity` | 397 | summary>最大队列容量（0=无限）。</summary> |
| `event Action? OnQueueChanged` | 400 | summary>队列变更事件。</summary> |
| `event Action<SequenceInstance>? OnEnqueued` | 403 | summary>入队回调。</summary> |
| `event Action<SequenceInstance>? OnDequeued` | 406 | summary>出队回调。</summary> |
| `SequenceQueue()` | 408 |  |
| `void Enqueue(SequenceInstance instance, double crossFadeDuration = 0.5, int priority = 0)` | 411 | summary>将序列实例加入队列。</summary> |
| `SequenceInstance? Dequeue()` | 443 | summary>从队列头部取出下一个序列。</summary> |
| `SequenceInstance? Peek()` | 455 | summary>查看队列头部但不移除。</summary> |
| `SequenceInstance? DequeueWhere(Predicate<QueueEntry> predicate)` | 461 | summary>按条件过滤出队。</summary> |
| `void Clear()` | 478 | summary>清空队列。</summary> |
| `bool Remove(SequenceInstance instance)` | 485 | summary>移除指定实例。</summary> |

#### `YamaEngine.Sequencer.QueueEntry`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceDirectorSystem.cs:510`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>队列条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SequenceInstance Instance` | 512 |  |
| `double CrossFadeDuration` | 513 |  |
| `int Priority` | 514 |  |
| `DateTime EnqueuedAt` | 515 |  |

#### `YamaEngine.Sequencer.SequenceBranch`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceDirectorSystem.cs:527`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 序列分支：在过场中根据条件选择不同的后续序列。 / 支持条件分支、随机分支、玩家选择分支。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string BranchName` | 530 | summary>分支名称。</summary> |
| `BranchType BranchType` | 533 | summary>分支类型。</summary> |
| `List<BranchOption> Options` | 536 | summary>分支选项列表。</summary> |
| `int DefaultOptionIndex` | 539 | summary>默认分支索引（条件不满足时使用）。</summary> |
| `Func<object?, int>? EvaluateCondition` | 542 | summary>条件评估回调。</summary> |
| `event Action<int>? OnBranchSelected` | 545 | summary>分支选择事件。</summary> |
| `event Action<List<BranchOption>>? OnPlayerChoiceRequested` | 548 | summary>玩家选择请求事件（BranchType=PlayerChoice 时触发）。</summary> |
| `SequenceBranch()` | 550 |  |
| `SequenceBranch(string name)` | 551 |  |
| `int Evaluate(object? context)` | 556 | summary>评估分支，返回选中的选项索引。</summary> |
| `void SelectPlayerChoice(int selectedIndex)` | 635 | summary>玩家做出选择后调用。</summary> |
| `void AddOption(BranchOption option)` | 646 | summary>添加分支选项。</summary> |
| `void AddOption(string name, SequenceAsset? sequenceAsset, float weight = 1.0f)` | 652 | summary>添加分支选项（简化）。</summary> |

#### `YamaEngine.Sequencer.BranchOption`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceDirectorSystem.cs:664`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>分支选项定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 667 | summary>选项名称（显示给玩家的文本）。</summary> |
| `string Description` | 670 | summary>选项描述。</summary> |
| `SequenceAsset? SequenceAsset` | 673 | summary>关联的序列资产。</summary> |
| `float Weight` | 676 | summary>选择权重（随机分支时使用）。</summary> |
| `Func<object?, bool>? Condition` | 679 | summary>条件（条件分支时，此选项的触发条件）。</summary> |
| `object? UserData` | 682 | summary>自定义数据（用于脚本事件传递）。</summary> |

#### `YamaEngine.Sequencer.InteractiveSequence`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceDirectorSystem.cs:693`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 互动过场：在过场动画中插入玩家交互点。 / 支持限时选择、QTE（快速时间事件）、对话选项等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 696 | summary>互动过场名称。</summary> |
| `SequenceInstance? BaseInstance` | 699 | summary>关联的序列实例。</summary> |
| `List<InteractionPoint> InteractionPoints` | 702 | summary>互动点列表。</summary> |
| `TimeoutPolicy TimeoutPolicy` | 705 | summary>互动超时处理策略。</summary> |
| `int DefaultChoiceIndex` | 708 | summary>默认选择索引（超时时使用）。</summary> |
| `InteractionPoint? CurrentInteraction` | 711 | summary>当前活跃的互动点。</summary> |
| `event Action<InteractionPoint>? OnInteractionStarted` | 714 | summary>互动开始事件。</summary> |
| `event Action<InteractionPoint, int>? OnInteractionCompleted` | 717 | summary>互动完成事件。</summary> |
| `event Action<InteractionPoint>? OnInteractionTimeout` | 720 | summary>互动超时事件。</summary> |
| `InteractiveSequence()` | 722 |  |
| `void AddInteractionPoint(InteractionPoint point)` | 727 | summary>添加互动点。</summary> |
| `void AddTimedChoice(double triggerTime, double timeout, List<string> choices, int defaultIndex = 0)` | 734 | summary>添加限时选择互动点。</summary> |
| `void Tick(double deltaTime)` | 759 | summary>每帧更新互动过场。</summary> |
| `void MakeChoice(int choiceIndex)` | 820 | summary>玩家做出选择。</summary> |
| `void SubmitQTEInput(string inputKey)` | 836 | summary>QTE 按键输入。</summary> |

#### `YamaEngine.Sequencer.InteractionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequenceDirectorSystem.cs:879`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>互动类型。</summary>

#### `YamaEngine.Sequencer.TimeoutPolicy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequenceDirectorSystem.cs:890`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>超时策略。</summary>

#### `YamaEngine.Sequencer.InteractionPoint`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceDirectorSystem.cs:901`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>互动点：过场动画中的玩家交互位置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 904 | summary>互动点唯一标识。</summary> |
| `double TriggerTime` | 907 | summary>触发时间（序列中的时间点，秒）。</summary> |
| `InteractionType InteractionType` | 910 | summary>互动类型。</summary> |
| `double Timeout` | 913 | summary>超时时间（秒，0=无限制）。</summary> |
| `int DefaultChoiceIndex` | 916 | summary>默认选择索引。</summary> |
| `List<InteractionChoice> Choices` | 919 | summary>选项列表（限时选择类型）。</summary> |
| `string? QTEKey` | 922 | summary>QTE 按键（QTE 类型）。</summary> |
| `bool QTEResult` | 925 | summary>QTE 结果。</summary> |
| `bool IsTriggered` | 928 | summary>是否已触发。</summary> |
| `bool IsCompleted` | 931 | summary>是否已完成。</summary> |
| `int SelectedChoiceIndex` | 934 | summary>已选择的选项索引。</summary> |
| `bool IsTimedOut` | 937 | summary>是否已超时。</summary> |
| `void Update(double deltaTime)` | 943 | summary>每帧更新超时计时。</summary> |

#### `YamaEngine.Sequencer.InteractionChoice`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceDirectorSystem.cs:959`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>互动选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Text` | 962 | summary>选项文本。</summary> |
| `int ChoiceIndex` | 965 | summary>选项索引。</summary> |
| `string Description` | 968 | summary>选项描述。</summary> |
| `string Icon` | 971 | summary>选项图标标识。</summary> |
| `Func<object?, bool>? IsAvailable` | 974 | summary>选项是否可用（根据条件动态变化）。</summary> |

### 源文件 `YamaEngine/Sequencer/SequenceTrackSystem.cs`

该文件 1153 行；下列 29 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Sequencer.TransformSection`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:22`
- 继承/泛型尾缀：`: SequenceSection`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>变换片段：驱动对象的位置/旋转/缩放。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override bool CanBlend` | 24 |  |
| `List<(double time, Vector3 value)> PositionKeys` | 27 | summary>位置曲线关键帧列表（时间, Vector3）。</summary> |
| `List<(double time, Quaternion value)> RotationKeys` | 30 | summary>旋转曲线关键帧列表（时间, Quaternion）。</summary> |
| `List<(double time, Vector3 value)> ScaleKeys` | 33 | summary>缩放曲线关键帧列表（时间, Vector3）。</summary> |
| `bool UseRelativeOffset` | 36 | summary>是否使用相对偏移。</summary> |
| `Vector3 EvaluatedPosition` | 39 | summary>评估结果（上次评估的位置）。</summary> |
| `Quaternion EvaluatedRotation` | 40 |  |
| `Vector3 EvaluatedScale` | 41 |  |
| `Action<object?, Vector3, Quaternion, Vector3>? ApplyTransform` | 44 | summary>应用变换的回调。</summary> |
| `TransformSection()` | 46 |  |
| `override void Evaluate(double globalTime, object? context)` | 48 |  |
| `void AddPositionKey(double time, Vector3 value)` | 63 | summary>添加位置关键帧。</summary> |
| `void AddRotationKey(double time, Quaternion value)` | 70 | summary>添加旋转关键帧。</summary> |
| `void AddScaleKey(double time, Vector3 value)` | 77 | summary>添加缩放关键帧。</summary> |

#### `YamaEngine.Sequencer.TransformTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:128`
- 继承/泛型尾缀：`: SequenceTrack`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>变换轨道：承载 TransformSection。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string TrackTypeName` | 130 |  |
| `TransformTrack()` | 131 |  |

#### `YamaEngine.Sequencer.AnimationSection`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:139`
- 继承/泛型尾缀：`: SequenceSection`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>动画片段：播放骨骼动画或蒙太奇。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override bool CanBlend` | 141 |  |
| `object? AnimationAsset` | 144 | summary>动画资产引用。</summary> |
| `string AnimationName` | 147 | summary>动画名称。</summary> |
| `double BlendInTime` | 150 | summary>混合入时间（秒）。</summary> |
| `double BlendOutTime` | 153 | summary>混合出时间（秒）。</summary> |
| `float AnimationWeight` | 156 | summary>动画权重（0.0~1.0）。</summary> |
| `bool OverrideExisting` | 159 | summary>是否覆盖（不与现有动画混合）。</summary> |
| `double StartOffset` | 162 | summary>相对偏移：动画从指定时间点开始播放。</summary> |
| `float PlayRate` | 165 | summary>播放速率。</summary> |
| `Action<object?, string, float, float>? PlayAnimation` | 168 | summary>播放动画回调。</summary> |
| `Action<object?, string, float>? StopAnimation` | 171 | summary>停止动画回调。</summary> |
| `AnimationSection()` | 173 |  |
| `override void Evaluate(double globalTime, object? context)` | 175 |  |
| `override void OnExit()` | 199 |  |

#### `YamaEngine.Sequencer.AnimationTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:207`
- 继承/泛型尾缀：`: SequenceTrack`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>动画轨道：承载 AnimationSection。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string TrackTypeName` | 209 |  |
| `AnimationTrack()` | 210 |  |

#### `YamaEngine.Sequencer.AudioSection`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:218`
- 继承/泛型尾缀：`: SequenceSection`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>音频片段：播放音频事件或音效。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `object? AudioEvent` | 221 | summary>音频事件引用。</summary> |
| `string AudioAssetPath` | 224 | summary>音频资产路径。</summary> |
| `float Volume` | 227 | summary>音量（0.0~1.0）。</summary> |
| `float Pitch` | 230 | summary>音调缩放。</summary> |
| `double FadeInDuration` | 233 | summary>淡入时间（秒）。</summary> |
| `double FadeOutDuration` | 236 | summary>淡出时间（秒）。</summary> |
| `bool LoopAudio` | 239 | summary>是否循环。</summary> |
| `float CurrentVolume` | 242 | summary>当前淡入后的音量。</summary> |
| `Action<object?, string, float, float>? PlayAudio` | 245 | summary>播放音频回调。</summary> |
| `Action? StopAudio` | 248 | summary>停止音频回调。</summary> |
| `Action<float>? SetVolume` | 251 | summary>设置音量回调。</summary> |
| `AudioSection()` | 253 |  |
| `override void Evaluate(double globalTime, object? context)` | 255 |  |
| `override void OnEnter()` | 275 |  |
| `override void OnExit()` | 282 |  |

#### `YamaEngine.Sequencer.AudioTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:289`
- 继承/泛型尾缀：`: SequenceTrack`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>音频轨道：承载 AudioSection。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string TrackTypeName` | 291 |  |
| `AudioTrack()` | 292 |  |

#### `YamaEngine.Sequencer.CameraSection`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:300`
- 继承/泛型尾缀：`: SequenceSection`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>相机片段：控制相机切换和相机参数动画。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override bool CanBlend` | 302 |  |
| `object? CameraReference` | 305 | summary>相机引用。</summary> |
| `string CameraName` | 308 | summary>相机名称。</summary> |
| `float FieldOfView` | 311 | summary>FOV（视场角）。</summary> |
| `bool AnimateFOV` | 314 | summary>是否动画 FOV。</summary> |
| `List<(double time, float fov)> FovKeys` | 317 | summary>FOV 动画关键帧。</summary> |
| `object? PostProcessSettings` | 320 | summary>后期效果配置引用。</summary> |
| `double TransitionTime` | 323 | summary>过渡到下一相机的时间（秒）。</summary> |
| `string TransitionCurveType` | 326 | summary>过渡曲线类型。</summary> |
| `Action<object?, double, string>? SwitchCamera` | 329 | summary>切换相机回调。</summary> |
| `Action<float>? SetFOV` | 332 | summary>设置 FOV 回调。</summary> |
| `CameraSection()` | 334 |  |
| `override void Evaluate(double globalTime, object? context)` | 336 |  |
| `override void OnEnter()` | 349 |  |

#### `YamaEngine.Sequencer.CameraTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:375`
- 继承/泛型尾缀：`: SequenceTrack`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>相机轨道：承载 CameraSection。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string TrackTypeName` | 377 |  |
| `CameraTrack()` | 378 |  |

#### `YamaEngine.Sequencer.EventSection`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:386`
- 继承/泛型尾缀：`: SequenceSection`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>事件片段：在指定时间触发事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string EventName` | 389 | summary>事件名称。</summary> |
| `Dictionary<string, object> EventParams` | 392 | summary>事件参数。</summary> |
| `double TriggerTime` | 395 | summary>触发时间点（秒）。</summary> |
| `bool OneShot` | 398 | summary>是否一次性触发。</summary> |
| `double RepeatInterval` | 404 | summary>触发间隔（秒，持续触发模式下使用）。</summary> |
| `Action<string, Dictionary<string, object>>? OnTrigger` | 410 | summary>触发事件回调。</summary> |
| `EventSection()` | 412 |  |
| `override void Evaluate(double globalTime, object? context)` | 414 |  |
| `override void OnEnter()` | 440 |  |
| `override void OnExit()` | 446 |  |

#### `YamaEngine.Sequencer.EventTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:454`
- 继承/泛型尾缀：`: SequenceTrack`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>事件轨道：承载 EventSection。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string TrackTypeName` | 456 |  |
| `EventTrack()` | 457 |  |

#### `YamaEngine.Sequencer.VisibilitySection`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:465`
- 继承/泛型尾缀：`: SequenceSection`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>可见性片段：控制对象的显示/隐藏。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool TargetVisibility` | 468 | summary>目标可见性。</summary> |
| `double FadeInTime` | 471 | summary>淡入时间（秒，0 表示瞬间切换）。</summary> |
| `double FadeOutTime` | 474 | summary>淡出时间（秒）。</summary> |
| `float CurrentOpacity` | 477 | summary>当前透明度（0=透明，1=完全不透明）。</summary> |
| `Action<object?, bool>? SetVisibility` | 480 | summary>设置可见性回调。</summary> |
| `Action<float>? SetOpacity` | 483 | summary>设置透明度回调。</summary> |
| `VisibilitySection()` | 485 |  |
| `override void Evaluate(double globalTime, object? context)` | 487 |  |
| `override void OnEnter()` | 513 |  |
| `override void OnExit()` | 519 |  |

#### `YamaEngine.Sequencer.VisibilityTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:527`
- 继承/泛型尾缀：`: SequenceTrack`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>可见性轨道：承载 VisibilitySection。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string TrackTypeName` | 529 |  |
| `VisibilityTrack()` | 530 |  |

#### `YamaEngine.Sequencer.MaterialSection`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:538`
- 继承/泛型尾缀：`: SequenceSection`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>材质片段：驱动材质参数动画。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override bool CanBlend` | 540 |  |
| `List<(double time, Vector4 color)> ColorKeys` | 543 | summary>颜色参数关键帧。</summary> |
| `List<(double time, float value)> ScalarKeys` | 546 | summary>标量参数关键帧。</summary> |
| `List<(double time, Vector4 value)> VectorKeys` | 549 | summary>向量参数关键帧。</summary> |
| `string ColorParamName` | 552 | summary>颜色参数名称。</summary> |
| `string ScalarParamName` | 555 | summary>标量参数名称。</summary> |
| `string VectorParamName` | 558 | summary>向量参数名称。</summary> |
| `Action<string, Vector4>? SetColorParam` | 561 | summary>设置颜色参数回调。</summary> |
| `Action<string, float>? SetScalarParam` | 564 | summary>设置标量参数回调。</summary> |
| `Action<string, Vector4>? SetVectorParam` | 567 | summary>设置向量参数回调。</summary> |
| `MaterialSection()` | 569 |  |
| `override void Evaluate(double globalTime, object? context)` | 571 |  |
| `void AddColorKey(double time, Vector4 color)` | 587 |  |
| `void AddScalarKey(double time, float value)` | 588 |  |
| `void AddVectorKey(double time, Vector4 value)` | 589 |  |

#### `YamaEngine.Sequencer.MaterialTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:629`
- 继承/泛型尾缀：`: SequenceTrack`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>材质轨道：承载 MaterialSection。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string TrackTypeName` | 631 |  |
| `MaterialTrack()` | 632 |  |

#### `YamaEngine.Sequencer.LightSection`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:640`
- 继承/泛型尾缀：`: SequenceSection`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>灯光片段：控制灯光参数动画。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override bool CanBlend` | 642 |  |
| `List<(double time, Vector3 color)> ColorKeys` | 645 | summary>颜色关键帧。</summary> |
| `List<(double time, float intensity)> IntensityKeys` | 648 | summary>强度关键帧。</summary> |
| `List<(double time, float attenuation)> AttenuationKeys` | 651 | summary>衰减半径关键帧。</summary> |
| `List<(double time, float shadowStrength)> ShadowKeys` | 654 | summary>阴影强度关键帧。</summary> |
| `Action<Vector3>? SetLightColor` | 657 | summary>设置颜色回调。</summary> |
| `Action<float>? SetLightIntensity` | 660 | summary>设置强度回调。</summary> |
| `Action<float>? SetAttenuation` | 663 | summary>设置衰减回调。</summary> |
| `Action<float>? SetShadowStrength` | 666 | summary>设置阴影回调。</summary> |
| `LightSection()` | 668 |  |
| `override void Evaluate(double globalTime, object? context)` | 670 |  |

#### `YamaEngine.Sequencer.LightTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:691`
- 继承/泛型尾缀：`: SequenceTrack`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>灯光轨道：承载 LightSection。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string TrackTypeName` | 693 |  |
| `LightTrack()` | 694 |  |

#### `YamaEngine.Sequencer.ParticleSection`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:702`
- 继承/泛型尾缀：`: SequenceSection`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>粒子片段：控制粒子系统的发射与停止。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `object? ParticleSystem` | 705 | summary>粒子系统引用。</summary> |
| `string ParticleSystemName` | 708 | summary>粒子系统名称。</summary> |
| `Dictionary<string, float> ParameterOverrides` | 711 | summary>粒子参数覆盖。</summary> |
| `double ActivationFadeTime` | 714 | summary>激活动画（粒子系统激活时的过渡效果）。</summary> |
| `bool EmitOnEnter` | 717 | summary>是否在片段开始时发射。</summary> |
| `bool StopOnExit` | 720 | summary>是否在片段结束时停止。</summary> |
| `Action<object?, Dictionary<string, float>>? EmitParticles` | 723 | summary>发射粒子回调。</summary> |
| `Action? StopParticles` | 726 | summary>停止粒子回调。</summary> |
| `Action<string, float>? SetParticleParam` | 729 | summary>设置参数回调。</summary> |
| `ParticleSection()` | 731 |  |
| `override void Evaluate(double globalTime, object? context)` | 733 |  |
| `override void OnEnter()` | 744 |  |
| `override void OnExit()` | 750 |  |

#### `YamaEngine.Sequencer.ParticleTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:758`
- 继承/泛型尾缀：`: SequenceTrack`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>粒子轨道：承载 ParticleSection。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string TrackTypeName` | 760 |  |
| `ParticleTrack()` | 761 |  |

#### `YamaEngine.Sequencer.GameplayTagSection`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:769`
- 继承/泛型尾缀：`: SequenceSection`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>GameplayTag 片段：在指定时间内添加/移除 GameplayTag。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> Tags` | 772 | summary>标签名称列表。</summary> |
| `bool IsAdd` | 775 | summary>是否为添加模式（true=添加，false=移除）。</summary> |
| `Action<object?, List<string>>? AddTags` | 778 | summary>添加标签回调。</summary> |
| `Action<object?, List<string>>? RemoveTags` | 781 | summary>移除标签回调。</summary> |
| `GameplayTagSection()` | 783 |  |
| `override void Evaluate(double globalTime, object? context)` | 785 |  |
| `override void OnEnter()` | 790 |  |
| `override void OnExit()` | 799 |  |

#### `YamaEngine.Sequencer.GameplayTagTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:810`
- 继承/泛型尾缀：`: SequenceTrack`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>GameplayTag 轨道：承载 GameplayTagSection。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string TrackTypeName` | 812 |  |
| `GameplayTagTrack()` | 813 |  |

#### `YamaEngine.Sequencer.CinematicShotType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:821`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>镜头语言类型。</summary>

#### `YamaEngine.Sequencer.CinematicShotSection`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:846`
- 继承/泛型尾缀：`: SequenceSection`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>电影镜头片段：定义一个镜头语言动作。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override bool CanBlend` | 848 |  |
| `CinematicShotType ShotType` | 851 | summary>镜头类型。</summary> |
| `object? VirtualCameraRef` | 854 | summary>虚拟相机引用（对接 CinemachineSystem）。</summary> |
| `object? TargetObject` | 857 | summary>目标对象引用。</summary> |
| `float DollyDistance` | 860 | summary>推进/拉远的距离。</summary> |
| `float PanAngle` | 863 | summary>摇摄角度（度）。</summary> |
| `float TiltAngle` | 866 | summary>俯仰角度（度）。</summary> |
| `Vector3 FollowOffset` | 869 | summary>跟随偏移。</summary> |
| `float OrbitRadius` | 872 | summary>环绕半径。</summary> |
| `float OrbitSpeed` | 875 | summary>环绕速度。</summary> |
| `float HandheldIntensity` | 878 | summary>手持晃动强度。</summary> |
| `float ShakeIntensity` | 881 | summary>震动强度。</summary> |
| `double TransitionDuration` | 884 | summary>过渡时间到下一个镜头。</summary> |
| `Action<CinematicShotSection, float>? ApplyShot` | 887 | summary>应用镜头回调。</summary> |
| `CinematicShotSection()` | 889 |  |
| `override void Evaluate(double globalTime, object? context)` | 891 |  |

#### `YamaEngine.Sequencer.CinematicShotTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:903`
- 继承/泛型尾缀：`: SequenceTrack`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>电影镜头轨道：承载 CinematicShotSection。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string TrackTypeName` | 905 |  |
| `CinematicShotTrack()` | 906 |  |

#### `YamaEngine.Sequencer.SubtitleAlignment`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:914`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>字幕对齐方式。</summary>

#### `YamaEngine.Sequencer.SubtitleAnimation`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:922`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>字幕动画类型。</summary>

#### `YamaEngine.Sequencer.SubtitleSection`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:933`
- 继承/泛型尾缀：`: SequenceSection`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>字幕片段：在指定时间显示字幕文本。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Text` | 936 | summary>字幕文本。</summary> |
| `string SpeakerName` | 939 | summary>说话人名称。</summary> |
| `Vector4 TextColor` | 942 | summary>文本颜色。</summary> |
| `string FontName` | 945 | summary>字体名称。</summary> |
| `float FontSize` | 948 | summary>字体大小。</summary> |
| `SubtitleAlignment Alignment` | 951 | summary>对齐方式。</summary> |
| `SubtitleAnimation Animation` | 954 | summary>字幕动画类型。</summary> |
| `double AnimationDuration` | 957 | summary>动画持续时间（秒）。</summary> |
| `float CurrentAlpha` | 960 | summary>当前透明度（由动画驱动）。</summary> |
| `Action<string, string, Vector4, string, float, SubtitleAlignment>? ShowSubtitle` | 963 | summary>显示字幕回调。</summary> |
| `Action? HideSubtitle` | 966 | summary>隐藏字幕回调。</summary> |
| `Action<float>? UpdateSubtitleAlpha` | 969 | summary>更新字幕透明度回调。</summary> |
| `SubtitleSection()` | 971 |  |
| `override void Evaluate(double globalTime, object? context)` | 973 |  |
| `override void OnEnter()` | 1006 |  |
| `override void OnExit()` | 1011 |  |

#### `YamaEngine.Sequencer.SubtitleTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:1018`
- 继承/泛型尾缀：`: SequenceTrack`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>字幕轨道：承载 SubtitleSection。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string TrackTypeName` | 1020 |  |
| `SubtitleTrack()` | 1021 |  |

#### `YamaEngine.Sequencer.MasterTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:1029`
- 继承/泛型尾缀：`: SequenceTrack`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>主轨道：控制序列全局参数（全局速度、时间缩放、回放范围）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string TrackTypeName` | 1031 |  |
| `List<(double time, float scale)> TimeScaleKeys` | 1034 | summary>全局时间缩放曲线关键帧。</summary> |
| `float GlobalSpeedMultiplier` | 1037 | summary>全局速度倍率。</summary> |
| `double PlaybackRangeStart` | 1040 | summary>回放范围起始。</summary> |
| `double PlaybackRangeEnd` | 1043 | summary>回放范围结束。</summary> |
| `bool HasPlaybackRange` | 1046 | summary>是否限制回放范围。</summary> |
| `MasterTrack()` | 1048 |  |
| `float GetTimeScale(double time)` | 1051 | summary>获取指定时间的全局时间缩放。</summary> |
| `override void Evaluate(double time, object? context)` | 1074 |  |

#### `YamaEngine.Sequencer.TrackBlendingSystem`

- 类别：`public static class`
- 声明位置：`YamaEngine/Sequencer/SequenceTrackSystem.cs:1087`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 轨道混合系统：处理同一轨道上多片段重叠时的混合过渡与交叉混合。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void CalculateBlendWeights(List<SequenceSection> overlappingSections, double time)` | 1093 | summary> |
| `static List<SequenceSection> SortByPriorityAndWeight(List<SequenceSection> sections)` | 1138 | summary>按优先级和权重对片段排序（高优先级在前）。</summary> |

### 源文件 `YamaEngine/Sequencer/SequencerCoreSystem.cs`

该文件 1144 行；下列 12 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Sequencer.SequencePlaybackState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequencerCoreSystem.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>序列播放状态枚举，覆盖所有可能的播放模式。</summary>

#### `YamaEngine.Sequencer.SequenceLoopMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequencerCoreSystem.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>循环播放模式。</summary>

#### `YamaEngine.Sequencer.SequenceMarkerType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequencerCoreSystem.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>序列标记类型。</summary>

#### `YamaEngine.Sequencer.BindingType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Sequencer/SequencerCoreSystem.cs:60`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>绑定类型。</summary>

#### `YamaEngine.Sequencer.SequencerTime`

- 类别：`public static class`
- 声明位置：`YamaEngine/Sequencer/SequencerCoreSystem.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 序列器时间管理工具。 / 提供帧-时间双向转换、帧率转换、子帧精度支持。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static double FrameToTime(int frame, double frameRate)` | 79 | summary>帧→时间（秒）。</summary> |
| `static int TimeToFrame(double time, double frameRate)` | 86 | summary>时间（秒）→帧（四舍五入到最近整数帧）。</summary> |
| `static int TimeToFloorFrame(double time, double frameRate)` | 93 | summary>时间（秒）→帧（向下取整）。</summary> |
| `static int TimeToCeilFrame(double time, double frameRate)` | 100 | summary>时间（秒）→帧（向上取整）。</summary> |
| `static double GetSubFrame(double time, double frameRate)` | 107 | summary>获取子帧偏移（0.0~1.0），表示当前时间在两帧之间的位置。</summary> |
| `static double ConvertFrameRate(int sourceFrame, double sourceRate, double targetRate)` | 115 | summary>帧率转换：将帧号从源帧率转换为目标帧率。</summary> |
| `static double ClampTime(double time, double duration)` | 123 | summary>将浮点时间钳制在 [0, duration] 范围内。</summary> |
| `static double ApplyLoopMode(double time, double duration, SequenceLoopMode loopMode)` | 129 | summary>将时间按循环模式处理，返回有效播放时间。</summary> |

#### `YamaEngine.Sequencer.PlayRange`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequencerCoreSystem.cs:162`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>播放范围定义，限制序列播放的时间区间。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double StartTime` | 165 | summary>播放起始时间（秒）。</summary> |
| `double EndTime` | 168 | summary>播放结束时间（秒）。</summary> |
| `double LoopStartTime` | 171 | summary>循环范围起始。</summary> |
| `double LoopEndTime` | 174 | summary>循环范围结束。</summary> |
| `bool IsEnabled` | 177 | summary>是否启用播放范围限制。</summary> |
| `double Duration` | 180 | summary>范围时长。</summary> |
| `PlayRange()` | 182 |  |
| `PlayRange(double startTime, double endTime)` | 191 |  |
| `double Clamp(double time)` | 201 | summary>将时间钳制到播放范围内。</summary> |
| `bool Contains(double time)` | 208 | summary>检查时间是否在播放范围内。</summary> |

#### `YamaEngine.Sequencer.SequenceMarker`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequencerCoreSystem.cs:220`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary>序列标记：在时间轴特定位置放置的注记点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 223 | summary>唯一标识。</summary> |
| `string Name` | 226 | summary>标记名称。</summary> |
| `double Time` | 229 | summary>标记所在时间点（秒）。</summary> |
| `uint Color` | 232 | summary>标记颜色（ARGB 格式）。</summary> |
| `SequenceMarkerType MarkerType` | 235 | summary>标记类型。</summary> |
| `object? UserData` | 238 | summary>关联的数据（自定义参数、脚本引用等）。</summary> |
| `Action<SequenceMarker>? OnTrigger` | 241 | summary>标记触发时回调。</summary> |
| `SequenceMarker()` | 243 |  |
| `SequenceMarker(string name, double time, SequenceMarkerType type = SequenceMarkerType.Event)` | 245 |  |

#### `YamaEngine.Sequencer.SequencerBinding`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequencerCoreSystem.cs:261`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 序列器绑定：将轨道连接到运行时对象。 / 支持静态绑定（编辑时确定）和运行时绑定（动态解析）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BindingType Type` | 264 | summary>绑定类型。</summary> |
| `object? BoundObject` | 267 | summary>绑定的对象引用（静态绑定时有效）。</summary> |
| `string ObjectName` | 270 | summary>绑定的对象名称（运行时绑定时用于查找）。</summary> |
| `string PropertyPath` | 273 | summary>绑定的属性路径（如 "Transform.Position"）。</summary> |
| `SequenceTrack? Track` | 276 | summary>绑定的轨道。</summary> |
| `Func<object?, object?>? RuntimeResolver` | 279 | summary>运行时解析委托：根据上下文解析绑定目标。</summary> |
| `bool IsResolved` | 282 | summary>绑定是否已解析。</summary> |
| `SequencerBinding()` | 284 |  |
| `SequencerBinding(object boundObject, string propertyPath = "")` | 286 |  |
| `SequencerBinding(string objectName, string propertyPath, Func<object?, object?> resolver)` | 294 |  |
| `object? Resolve(object? context)` | 303 | summary>解析绑定，返回绑定的目标对象。</summary> |
| `void Reset()` | 323 | summary>重置绑定状态（用于重新解析）。</summary> |

#### `YamaEngine.Sequencer.SequenceSection`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Sequencer/SequencerCoreSystem.cs:341`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 序列片段基类：时间轴上的一段可放置内容。 / 类似 UE 的 UMovieSceneSection / Unity Timeline 中的 Clip。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 344 | summary>片段唯一标识。</summary> |
| `string Name` | 347 | summary>片段显示名称。</summary> |
| `double StartTime` | 350 | summary>片段起始时间（秒）。</summary> |
| `double EndTime` | 353 | summary>片段结束时间（秒）。</summary> |
| `double Duration` | 356 | summary>片段时长。</summary> |
| `SequenceTrack? OwnerTrack` | 359 | summary>所在轨道引用。</summary> |
| `bool IsLooping` | 362 | summary>是否循环播放。</summary> |
| `virtual bool CanBlend` | 365 | summary>是否可混合（同一轨道多片段重叠时是否参与混合）。</summary> |
| `float BlendWeight` | 368 | summary>混合权重（0.0~1.0）。</summary> |
| `bool IsEnabled` | 371 | summary>是否启用。</summary> |
| `bool IsLocked` | 374 | summary>是否锁定（锁定后不可编辑）。</summary> |
| `uint Color` | 377 | summary>显示颜色。</summary> |
| `bool ContainsTime(double time)` | 380 | summary>检查时间是否在此片段范围内。</summary> |
| `double GetLocalTime(double globalTime)` | 386 | summary>获取片段内的局部时间（相对起始的偏移）。</summary> |
| `abstract void Evaluate(double globalTime, object? context)` | 404 | summary> |
| `virtual void OnEnter()` | 407 | summary>片段开始播放时调用。</summary> |
| `virtual void OnExit()` | 410 | summary>片段播放结束时调用。</summary> |
| `virtual void OnTick(double localTime)` | 413 | summary>在播放头越过片段内某个时间点时调用（用于触发内部事件）。</summary> |

#### `YamaEngine.Sequencer.SequenceTrack`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Sequencer/SequencerCoreSystem.cs:424`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 序列轨道基类：承载同类型片段的水平通道。 / 类似 UE 的 UMovieSceneTrack / Unity Timeline Track。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 427 | summary>轨道唯一标识。</summary> |
| `string Name` | 430 | summary>轨道显示名称。</summary> |
| `abstract string TrackTypeName` | 433 | summary>轨道类型标识（子类重写）。</summary> |
| `object? BoundObject` | 436 | summary>绑定的对象引用。</summary> |
| `SequencerBinding? Binding` | 439 | summary>绑定信息。</summary> |
| `bool IsVisible` | 442 | summary>轨道是否可见（编辑器中是否显示）。</summary> |
| `bool IsLocked` | 445 | summary>轨道是否锁定（锁定后不可编辑）。</summary> |
| `bool IsMuted` | 448 | summary>轨道是否静音（静音后不参与评估）。</summary> |
| `int Priority` | 451 | summary>轨道优先级（数值越大优先级越高，用于混合排序）。</summary> |
| `uint Color` | 454 | summary>轨道显示颜色。</summary> |
| `Sequence? OwnerSequence` | 457 | summary>所属序列引用。</summary> |
| `IReadOnlyList<SequenceSection> Sections` | 463 | summary>获取所有片段（只读）。</summary> |
| `int SectionCount` | 466 | summary>片段数量。</summary> |
| `SequenceTrack()` | 468 |  |
| `void AddSection(SequenceSection section)` | 471 | summary>添加片段到轨道。</summary> |
| `bool RemoveSection(SequenceSection section)` | 480 | summary>从轨道中移除片段。</summary> |
| `bool RemoveSectionById(Guid sectionId)` | 492 | summary>按 ID 移除片段。</summary> |
| `List<SequenceSection> GetActiveSections(double time)` | 507 | summary>获取指定时间范围内活跃的片段列表。</summary> |
| `(double startTime, double endTime) GetTimeRange()` | 523 | summary>获取轨道的时间范围（最早片段起始到最晚片段结束）。</summary> |
| `virtual void Evaluate(double time, object? context)` | 540 | summary>在指定时间评估轨道（评估所有活跃片段并混合）。</summary> |
| `virtual void EvaluateWithBlending(List<SequenceSection> sections, double time, object? context)` | 559 | summary>多片段混合评估（子类可重写自定义混合逻辑）。</summary> |
| `virtual void OnBeginPlay()` | 568 | summary>轨道开始播放时调用。</summary> |
| `virtual void OnStop()` | 571 | summary>轨道停止播放时调用。</summary> |

#### `YamaEngine.Sequencer.Sequence`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequencerCoreSystem.cs:582`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：32
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 序列：一条完整的时间轴，包含多个轨道、标记和绑定。 / 类似 UE 的 ULevelSequence / Unity Timeline Asset。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 585 | summary>序列唯一标识。</summary> |
| `string Name` | 588 | summary>序列名称。</summary> |
| `double Duration` | 591 | summary>序列总时长（秒）。</summary> |
| `double FrameRate` | 594 | summary>序列帧率（帧/秒）。</summary> |
| `SequencePlaybackState PlaybackState` | 597 | summary>当前播放状态。</summary> |
| `double CurrentTime` | 600 | summary>当前播放时间（秒）。</summary> |
| `int CurrentFrame` | 603 | summary>当前帧号。</summary> |
| `double PlaybackRate` | 606 | summary>播放速率倍率（1.0 = 正常速度）。</summary> |
| `SequenceLoopMode LoopMode` | 609 | summary>循环模式。</summary> |
| `PlayRange PlayRange` | 612 | summary>播放范围。</summary> |
| `IReadOnlyList<SequenceTrack> Tracks` | 618 | summary>获取所有轨道（只读）。</summary> |
| `IReadOnlyList<SequenceMarker> Markers` | 624 | summary>获取所有标记（只读）。</summary> |
| `IReadOnlyList<SequencerBinding> Bindings` | 630 | summary>获取所有绑定（只读）。</summary> |
| `bool AutoExtendDuration` | 633 | summary>是否自动更新时长以适应所有轨道内容。</summary> |
| `event Action<double>? OnTimeChanged` | 636 | summary>播放时间变化事件。</summary> |
| `event Action<SequencePlaybackState, SequencePlaybackState>? OnPlaybackStateChanged` | 639 | summary>播放状态变化事件。</summary> |
| `event Action? OnCompleted` | 642 | summary>序列播放完成事件。</summary> |
| `event Action<SequenceMarker>? OnMarkerTriggered` | 645 | summary>标记触发事件。</summary> |
| `Sequence()` | 650 |  |
| `Sequence(string name, double duration = 10.0, double frameRate = 30.0)` | 652 |  |
| `void AddTrack(SequenceTrack track)` | 662 | summary>添加轨道到序列。</summary> |
| `bool RemoveTrack(SequenceTrack track)` | 671 | summary>从序列中移除轨道。</summary> |
| `List<T> FindTracksOfType<T>() where T : SequenceTrack` | 683 | summary>按轨道类型查找轨道。</summary> |
| `SequenceTrack? FindTrackByName(string name)` | 694 | summary>按名称查找轨道。</summary> |
| `void AddMarker(SequenceMarker marker)` | 706 | summary>添加标记。</summary> |
| `bool RemoveMarker(SequenceMarker marker)` | 714 | summary>移除标记。</summary> |
| `List<SequenceMarker> GetMarkersAtTime(double time, double epsilon = 0.01)` | 720 | summary>获取指定时间附近的标记。</summary> |
| `void AddBinding(SequencerBinding binding)` | 734 | summary>添加绑定。</summary> |
| `void ResolveBindings(object? context)` | 741 | summary>解析所有运行时绑定。</summary> |
| `void Evaluate(double time, object? context)` | 752 | summary>在指定时间评估整个序列。</summary> |
| `void UpdateDurationFromTracks()` | 819 | summary>更新序列时长以适应所有轨道内容。</summary> |
| `void Reset()` | 837 | summary>重置序列到初始状态。</summary> |

#### `YamaEngine.Sequencer.SequencerController`

- 类别：`public class`
- 声明位置：`YamaEngine/Sequencer/SequencerCoreSystem.cs:853`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Sequencer`
- 源码注释摘要：summary> / 序列器播放控制器：管理序列的播放、暂停、停止、跳转等操作。 / 类似 UE 的 UMovieScenePlaybackController / Unity PlayableDirector。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Sequence? TargetSequence` | 856 | summary>控制的序列引用。</summary> |
| `double PlaybackRate` | 859 | summary>播放速率倍率。</summary> |
| `SequenceLoopMode LoopMode` | 867 | summary>循环模式。</summary> |
| `object? EvaluationContext` | 875 | summary>评估上下文（传递给轨道评估）。</summary> |
| `event Action<SequencePlaybackState>? OnPlaybackStateChanged` | 878 | summary>播放状态变化事件。</summary> |
| `event Action<double>? OnTimeUpdated` | 881 | summary>时间更新事件（每帧触发）。</summary> |
| `SequencerController()` | 889 |  |
| `SequencerController(Sequence sequence)` | 891 |  |
| `void Play()` | 899 | summary>开始/继续正向播放。</summary> |
| `void PlayBackward()` | 910 | summary>反向播放。</summary> |
| `void Pause()` | 920 | summary>暂停播放。</summary> |
| `void Stop()` | 928 | summary>停止播放，回到起始。</summary> |
| `void TogglePlayPause()` | 943 | summary>切换播放/暂停。</summary> |
| `void JumpTo(double time)` | 958 | summary>跳转到指定时间（秒）。</summary> |
| `void JumpToFrame(int frame)` | 967 | summary>跳转到指定帧。</summary> |
| `void JumpToStart()` | 975 | summary>跳转到序列起始。</summary> |
| `void JumpToEnd()` | 981 | summary>跳转到序列末尾。</summary> |
| `void Forward(double deltaSeconds)` | 987 | summary>向前跳转指定秒数。</summary> |
| `void Backward(double deltaSeconds)` | 995 | summary>向后跳转指定秒数。</summary> |
| `void StepForward()` | 1003 | summary>向前跳一帧。</summary> |
| `void StepBackward()` | 1010 | summary>向后跳一帧。</summary> |
| `void Tick(double deltaTime)` | 1023 | summary> |
| `void SetPlaybackRate(double rate)` | 1123 | summary>设置播放速率。</summary> |
| `void SpeedUp(double step = 0.5)` | 1133 | summary>加快播放速率。</summary> |
| `void SlowDown(double step = 0.5)` | 1139 | summary>减慢播放速率。</summary> |

