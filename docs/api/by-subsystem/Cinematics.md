# API 参考 · Cinematics

> 源码目录 `Cinematics` 下 2 个 C# 文件、46 个类型声明、345 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 2 |
| 类型声明 | 46 |
| 公开/受保护成员 | 345 |
| 带 XML/行注释的类型 | 46 |
| 源码行数（含注释与空行） | 3115 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Cinematics` — 46 个类型

## 类型与成员

### 源文件 `YamaEngine/Cinematics/CinematicCameraController.cs`

该文件 1305 行；下列 17 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Cinematics.CinematicCameraMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Cinematics/CinematicCameraController.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary>电影相机模式。</summary>

#### `YamaEngine.Cinematics.RailCameraMotionMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Cinematics/CinematicCameraController.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary>轨道相机运动模式。</summary>

#### `YamaEngine.Cinematics.DepthOfFieldMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Cinematics/CinematicCameraController.cs:61`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary>景散模式。</summary>

#### `YamaEngine.Cinematics.MotionBlurMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Cinematics/CinematicCameraController.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary>运动模糊模式。</summary>

#### `YamaEngine.Cinematics.ICinematicCamera`

- 类别：`public interface`
- 声明位置：`YamaEngine/Cinematics/CinematicCameraController.cs:92`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 电影相机接口。所有电影相机必须实现此接口， / 提供统一的 GetState 和 Update 方法。

#### `YamaEngine.Cinematics.CinematicCameraState`

- 类别：`public struct`
- 声明位置：`YamaEngine/Cinematics/CinematicCameraController.cs:110`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 电影相机瞬时状态。包含位置、朝向、FOV 及后处理参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 113 | summary>世界空间位置。</summary> |
| `Vector3 Forward` | 116 | summary>世界空间朝向（前方向量）。</summary> |
| `Vector3 Up` | 119 | summary>世界空间上方向量。</summary> |
| `float FieldOfView` | 122 | summary>视场角（度）。</summary> |
| `float FocalLength` | 125 | summary>焦距（毫米，用于景深计算）。</summary> |
| `float Aperture` | 128 | summary>光圈值（f-stop），影响景深。</summary> |
| `Vector3 ShakeOffset` | 131 | summary>当前抖动偏移。</summary> |
| `Quaternion ShakeRotation` | 134 | summary>当前抖动旋转。</summary> |
| `Matrix4x4 GetViewMatrix()` | 137 | summary>计算视图矩阵。</summary> |
| `Matrix4x4 GetProjectionMatrix(float aspectRatio, float nearPlane, float farPlane)` | 144 | summary>计算投影矩阵。</summary> |

#### `YamaEngine.Cinematics.RailCamera`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/CinematicCameraController.cs:160`
- 继承/泛型尾缀：`: ICinematicCamera`
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 轨道相机。沿预设路径运动或围绕目标旋转。 / 支持四种运动模式：路径跟随(PathFollow)、环绕(Orbit)、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CinematicCameraMode Mode` | 162 |  |
| `Vector3 Position` | 167 | summary>相机当前位置。</summary> |
| `Vector3 Forward` | 170 | summary>相机当前朝向。</summary> |
| `Vector3 Up` | 173 | summary>相机当前上方向。</summary> |
| `float FieldOfView` | 176 | summary>视场角（度）。</summary> |
| `float FocalLength` | 179 | summary>焦距（毫米）。</summary> |
| `float Aperture` | 182 | summary>光圈值。</summary> |
| `RailCameraMotionMode MotionMode` | 187 | summary>运动模式。</summary> |
| `readonly List<Vector3> PathPoints = new()` | 190 | summary>路径点列表（用于 PathFollow 和 Combined 模式）。</summary> |
| `float PathSpeed` | 193 | summary>路径速度（单位/秒）。</summary> |
| `bool PathLoop` | 196 | summary>路径是否循环。</summary> |
| `Vector3 OrbitTarget` | 201 | summary>环绕中心目标位置。</summary> |
| `float OrbitRadius` | 204 | summary>轨道半径。</summary> |
| `float OrbitPitch` | 207 | summary>轨道高度角（弧度，0=水平，PI/2=正上方）。</summary> |
| `float OrbitYaw` | 210 | summary>当前轨道偏航角（弧度）。</summary> |
| `float OrbitSpeed` | 213 | summary>轨道旋转速度（弧度/秒）。</summary> |
| `bool AlwaysLookAtTarget` | 216 | summary>是否始终注视目标。</summary> |
| `float CraneStartHeight` | 221 | summary>起重机起始高度。</summary> |
| `float CraneEndHeight` | 224 | summary>起重机结束高度。</summary> |
| `float CraneSpeed` | 227 | summary>起重机升降速度（单位/秒）。</summary> |
| `void SetPath(IReadOnlyList<Vector3> points)` | 236 | summary>设置路径点。</summary> |
| `CinematicCameraState GetState()` | 243 |  |
| `void Update(float deltaTime)` | 258 |  |
| `void Reset()` | 407 |  |

#### `YamaEngine.Cinematics.KeyframeCamera`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/CinematicCameraController.cs:424`
- 继承/泛型尾缀：`: ICinematicCamera`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 关键帧相机。完全由序列器的关键帧通道驱动位置、朝向、FOV。 / 与 CinematicSequence 的 CameraTrack 协同工作。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CinematicCameraMode Mode` | 426 |  |
| `Vector3 Position` | 429 | summary>相机当前位置。</summary> |
| `Vector3 Forward` | 432 | summary>相机当前朝向。</summary> |
| `Vector3 Up` | 435 | summary>相机当前上方向。</summary> |
| `float FieldOfView` | 438 | summary>当前视场角（度）。</summary> |
| `float FocalLength` | 441 | summary>当前焦距。</summary> |
| `float Aperture` | 444 | summary>当前光圈。</summary> |
| `CinematicChannel<Vector3> PositionChannel` | 449 | summary>位置通道。</summary> |
| `CinematicChannel<Vector3> LookAtChannel` | 455 | summary>朝向通道（以 Euler 角 XYZ 存储，内部转换为 Forward/Up）。</summary> |
| `CinematicChannel<float> FovChannel` | 461 | summary>FOV 通道。</summary> |
| `CinematicChannel<float> FocalLengthChannel` | 467 | summary>焦距通道。</summary> |
| `CinematicChannel<float> ApertureChannel` | 473 | summary>光圈通道。</summary> |
| `bool AlwaysLookAtTarget` | 481 | summary>是否始终注视目标（优先于 LookAt 通道）。</summary> |
| `CinematicChannel<Vector3> TargetChannel` | 484 | summary>注视目标位置通道。</summary> |
| `void EvaluateFromSequencer(float time)` | 497 | summary> |
| `CinematicCameraState GetState()` | 535 |  |
| `void Update(float deltaTime)` | 550 |  |
| `void Reset()` | 555 |  |

#### `YamaEngine.Cinematics.CameraShakeBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Cinematics/CinematicCameraController.cs:574`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 相机抖动基类。定义抖动的生命周期和衰减曲线。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 577 | summary>抖动名称。</summary> |
| `float Duration` | 580 | summary>抖动持续时间（秒，0=无限）。</summary> |
| `float ElapsedTime` | 583 | summary>已运行时间。</summary> |
| `bool IsPlaying` | 586 | summary>是否正在播放。</summary> |
| `bool IsFinished` | 589 | summary>是否已完成（非无限时长时）。</summary> |
| `float IntensityScale` | 592 | summary>抖动强度倍率。</summary> |
| `int Priority` | 595 | summary>抖动优先级（数值越大优先级越高）。</summary> |
| `bool AutoAttenuate` | 598 | summary>是否自动衰减（按生命周期淡出）。</summary> |
| `float AttenuationCurve` | 601 | summary>衰减曲线形状（0=线性, 1=指数衰减）。</summary> |
| `abstract void Sample(float deltaTime, out Vector3 offset, out Quaternion rotation)` | 609 | summary> |
| `virtual void Play()` | 612 | summary>开始播放。</summary> |
| `virtual void Stop()` | 619 | summary>停止播放。</summary> |
| `void TickTimer(float deltaTime)` | 625 | summary>每帧更新内部计时器。</summary> |
| `float GetAttenuation()` | 635 | summary>计算当前衰减系数 [0, 1]。</summary> |

#### `YamaEngine.Cinematics.WalkBobShake`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/CinematicCameraController.cs:649`
- 继承/泛型尾缀：`: CameraShakeBase`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 行走摇晃抖动。模拟行走/奔跑时的相机自然上下左右晃动。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float BobFrequency` | 652 | summary>摇晃频率（Hz）。</summary> |
| `float VerticalAmplitude` | 655 | summary>垂直摇晃幅度。</summary> |
| `float HorizontalAmplitude` | 658 | summary>水平摇晃幅度。</summary> |
| `float RollAmplitude` | 661 | summary>滚动摇晃幅度（弧度）。</summary> |
| `float SpeedFactor` | 664 | summary>速度因子（由外部传入移动速度来调节频率和幅度）。</summary> |
| `WalkBobShake()` | 668 |  |
| `override void Sample(float deltaTime, out Vector3 offset, out Quaternion rotation)` | 674 |  |
| `override void Reset()` | 691 |  |

#### `YamaEngine.Cinematics.LookNoiseShake`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/CinematicCameraController.cs:703`
- 继承/泛型尾缀：`: CameraShakeBase`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 视线噪声抖动。模拟手持摄影机的微弱随机晃动。 / 使用基于时间的伪随机噪声生成自然的不规则运动。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float NoiseFrequency` | 706 | summary>噪声频率。</summary> |
| `float PositionNoiseAmplitude` | 709 | summary>位置噪声幅度。</summary> |
| `float RotationNoiseAmplitude` | 712 | summary>旋转噪声幅度（弧度）。</summary> |
| `int NoiseSeed` | 715 | summary>噪声种子（改变种子产生不同噪声模式）。</summary> |
| `LookNoiseShake()` | 720 |  |
| `override void Sample(float deltaTime, out Vector3 offset, out Quaternion rotation)` | 743 |  |
| `override void Reset()` | 762 |  |

#### `YamaEngine.Cinematics.CameraShakeController`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/CinematicCameraController.cs:775`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 相机抖动控制器。管理多个抖动源的混合，按优先级排列， / 输出最终的偏移和旋转叠加结果。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 CurrentOffset` | 781 | summary>最终混合的抖动偏移。</summary> |
| `Quaternion CurrentRotation` | 784 | summary>最终混合的抖动旋转。</summary> |
| `float GlobalIntensityScale` | 787 | summary>全局抖动强度倍率。</summary> |
| `int MaxActiveShakes` | 790 | summary>最大同时活跃抖动数。</summary> |
| `void AddShake(CameraShakeBase shake)` | 793 | summary>添加抖动源。</summary> |
| `bool RemoveShake(CameraShakeBase shake)` | 815 | summary>移除指定抖动。</summary> |
| `void ClearAllShakes()` | 822 | summary>移除所有抖动。</summary> |
| `void Update(float deltaTime)` | 832 | summary>每帧更新。采样所有活跃抖动并混合输出。</summary> |
| `int ActiveShakeCount` | 862 | summary>获取活跃抖动数量。</summary> |

#### `YamaEngine.Cinematics.DepthOfFieldEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/CinematicCameraController.cs:873`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 景深效果 (Depth of Field)。 / 模拟真实镜头的焦点/离焦区域，产生背景虚化或前景虚化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DepthOfFieldMode Mode` | 876 | summary>景深模式。</summary> |
| `float FocusDistance` | 879 | summary>对焦距离（世界单位，Manual 模式）。</summary> |
| `Vector3 FocusTarget` | 882 | summary>焦点目标位置（FocusTracking 模式）。</summary> |
| `float FocusRange` | 885 | summary>焦点范围（在此范围内完全清晰）。</summary> |
| `float NearFocusDistance` | 888 | summary>近焦散距离（从此距离开始虚化）。</summary> |
| `float FarFocusDistance` | 891 | summary>远焦散距离（超过此距离完全虚化）。</summary> |
| `float MaxBokehIntensity` | 894 | summary>最大虚化强度（0=无虚化, 1=完全虚化）。</summary> |
| `int BokehShape` | 897 | summary>散景形状（0=圆形, 1=六边形, 2=八边形）。</summary> |
| `float BokehRotation` | 900 | summary>散景旋转角度。</summary> |
| `bool IsEnabled` | 903 | summary>是否启用景深。</summary> |
| `float CalculateBlurAmount(float distance, Vector3 cameraPosition = default)` | 911 | summary> |
| `void Reset()` | 944 | summary>重置参数。</summary> |

#### `YamaEngine.Cinematics.MotionBlurEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/CinematicCameraController.cs:959`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 运动模糊效果 (Motion Blur)。 / 基于相机或物体运动速度产生模糊拖影。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MotionBlurMode Mode` | 962 | summary>运动模糊模式。</summary> |
| `float Intensity` | 965 | summary>模糊强度（0=无, 1=最大）。</summary> |
| `float MaxBlurLength` | 968 | summary>最大模糊长度（像素）。</summary> |
| `float VelocityThreshold` | 971 | summary>速度阈值（超过此速度才产生模糊）。</summary> |
| `bool DirectionalOnly` | 974 | summary>是否仅对运动方向模糊（vs 全方向）。</summary> |
| `bool IsEnabled` | 986 | summary>是否启用运动模糊。</summary> |
| `float CalculateCameraMotionBlur(` | 995 | summary> |
| `Vector3 GetLastCameraVelocity()` | 1016 | summary>获取上一帧的相机运动速度（用于物体模糊）。</summary> |
| `void Reset()` | 1019 | summary>重置。</summary> |

#### `YamaEngine.Cinematics.LensFlareEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/CinematicCameraController.cs:1032`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 镜头光晕效果 (Lens Flare)。 / 模拟光源直射镜头时产生的光晕、色散和条纹。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsEnabled` | 1035 | summary>是否启用。</summary> |
| `float Intensity` | 1038 | summary>光晕强度。</summary> |
| `float Threshold` | 1041 | summary>光晕阈值（屏幕亮度超过此值才产生光晕）。</summary> |
| `Vector3 Tint` | 1044 | summary>光晕色彩（叠加到光晕上的色调）。</summary> |
| `int GhostCount` | 1047 | summary>光晕数量（Ghost 数量）。</summary> |
| `float GhostSpread` | 1050 | summary>光晕分布偏移。</summary> |
| `float ChromaticAberration` | 1053 | summary>色散强度（Chromatic Aberration）。</summary> |
| `int StarBurstCount` | 1056 | summary>星芒数量（0=无, 4=四角星, 6=六角星）。</summary> |
| `float StarBurstLength` | 1059 | summary>星芒长度。</summary> |
| `float FadeDuration` | 1062 | summary>光晕淡入淡出时间（秒）。</summary> |
| `Vector3 LightPosition` | 1065 | summary>光源位置（世界空间）。</summary> |
| `void FadeIn()` | 1075 | summary>开始淡入。</summary> |
| `void FadeOut()` | 1083 | summary>开始淡出。</summary> |
| `void Update(float deltaTime)` | 1091 | summary>每帧更新淡入淡出。</summary> |
| `float GetEffectiveIntensity()` | 1112 | summary>获取当前有效强度（含淡入淡出）。</summary> |
| `void Reset()` | 1118 | summary>重置。</summary> |

#### `YamaEngine.Cinematics.CameraPostProcess`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/CinematicCameraController.cs:1131`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 相机后处理容器。统一管理所有后处理效果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DepthOfFieldEffect DepthOfField` | 1134 | summary>景深效果。</summary> |
| `MotionBlurEffect MotionBlur` | 1137 | summary>运动模糊效果。</summary> |
| `LensFlareEffect LensFlare` | 1140 | summary>镜头光晕效果。</summary> |
| `bool HasAnyEffect` | 1143 | summary>是否启用任意后处理效果。</summary> |
| `void Update(float deltaTime)` | 1147 | summary>每帧更新所有后处理效果。</summary> |
| `void ResetAll()` | 1153 | summary>重置所有效果。</summary> |

#### `YamaEngine.Cinematics.CinematicCameraSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/CinematicCameraController.cs:1169`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 电影相机系统。统一管理所有电影相机、抖动和后处理效果的评估， / 输出最终的相机状态供渲染管线使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ActiveCameraName` | 1175 | summary>当前活跃相机名称。</summary> |
| `CameraShakeController ShakeController` | 1178 | summary>抖动控制器。</summary> |
| `CameraPostProcess PostProcess` | 1181 | summary>后处理效果。</summary> |
| `CinematicCameraState FinalState` | 1184 | summary>最终输出状态（含抖动叠加）。</summary> |
| `event Action<string, string>? OnCameraSwitched` | 1187 | summary>相机切换事件。</summary> |
| `event Action<CinematicCameraState>? OnStateUpdated` | 1190 | summary>每帧状态更新事件。</summary> |
| `void RegisterCamera(string name, ICinematicCamera camera)` | 1193 | summary>注册相机。</summary> |
| `bool UnregisterCamera(string name)` | 1199 | summary>注销相机。</summary> |
| `bool SwitchCamera(string name)` | 1207 | summary>切换活跃相机。</summary> |
| `ICinematicCamera? GetCamera(string name)` | 1218 | summary>获取指定相机。</summary> |
| `ICinematicCamera? GetActiveCamera()` | 1224 | summary>获取当前活跃相机。</summary> |
| `void Update(float deltaTime)` | 1235 | summary> |
| `void EvaluateKeyframeCamera(string cameraName, float time)` | 1282 | summary> |
| `void ResetAll()` | 1291 | summary>重置所有相机和效果。</summary> |
| `int CameraCount` | 1303 | summary>获取已注册相机数量。</summary> |

### 源文件 `YamaEngine/Cinematics/SequencerSystem.cs`

该文件 1810 行；下列 29 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Cinematics.CinematicInterpolationMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary>电影序列器关键帧插值模式。</summary>

#### `YamaEngine.Cinematics.CinematicPlaybackState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary>电影序列器播放状态。</summary>

#### `YamaEngine.Cinematics.CinematicLoopMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary>电影序列器循环模式。</summary>

#### `YamaEngine.Cinematics.CinematicTrackType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary>电影轨道类型。</summary>

#### `YamaEngine.Cinematics.CameraCutBlendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:101`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary>相机切换混合模式。</summary>

#### `YamaEngine.Cinematics.SlideDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:114`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary>滑动方向（用于 Slide 混合模式）。</summary>

#### `YamaEngine.Cinematics.CinematicKeyframe`

- 类别：`public struct`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:130`
- 继承/泛型尾缀：`<T>`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 电影序列器泛型关键帧。携带时间戳、值、插值模式及可选的切线/控制点。 / 支持 float / Vector3 / Quaternion 等多种值类型。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 133 | summary>关键帧时间（秒）。</summary> |
| `T Value` | 136 | summary>关键帧值。</summary> |
| `CinematicInterpolationMode Interpolation` | 139 | summary>插值模式。</summary> |
| `T InTangent` | 142 | summary>Hermite 入切线（时间方向的变化率）。</summary> |
| `T OutTangent` | 145 | summary>Hermite 出切线。</summary> |
| `T BezierIn` | 148 | summary>Bezier 入控制点（相对于关键帧位置的偏移）。</summary> |
| `T BezierOut` | 151 | summary>Bezier 出控制点。</summary> |
| `CinematicKeyframe(` | 153 |  |
| `CinematicKeyframe(` | 166 |  |
| `CinematicKeyframe(` | 176 |  |

#### `YamaEngine.Cinematics.CinematicChannel`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:194`
- 继承/泛型尾缀：`<T>`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 电影序列器泛型通道。管理一组有序关键帧，支持在任意时刻采样求值。 / 针对不同值类型提供特化的插值算法。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<CinematicKeyframe<T>> Keyframes` | 200 | summary>关键帧列表（只读）。</summary> |
| `int KeyframeCount` | 203 | summary>关键帧数量。</summary> |
| `bool IsEmpty` | 206 | summary>通道是否为空。</summary> |
| `Func<T, T, float, CinematicInterpolationMode, T, T, T, T, T>? Interpolator` | 212 | summary> |
| `void AddKeyframe(CinematicKeyframe<T> keyframe)` | 215 | summary>添加关键帧。</summary> |
| `bool RemoveKeyframeAt(float time, float epsilon = 1e-4f)` | 222 | summary>移除指定时间的关键帧。</summary> |
| `void Clear()` | 236 | summary>清除所有关键帧。</summary> |
| `T EvaluateAtTime(float time)` | 252 | summary> |
| `void GetTimeRange(out float startTime, out float endTime)` | 294 | summary>获取通道时间范围。</summary> |

#### `YamaEngine.Cinematics.FloatChannelInterpolator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:333`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 浮点通道插值器。提供 Constant / Linear / Cubic / Hermite / Bezier 五种插值。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Interpolate(` | 336 | summary>标准浮点插值函数，可直接赋值给 CinematicChannel{float}.Interpolator。</summary> |

#### `YamaEngine.Cinematics.Vector3ChannelInterpolator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:390`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / Vector3 通道插值器。每个分量独立应用浮点插值。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 Interpolate(` | 392 |  |

#### `YamaEngine.Cinematics.QuaternionChannelInterpolator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:419`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / Quaternion 通道插值器。Constant 使用前一帧，其余模式使用 SLERP。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Quaternion Interpolate(` | 421 |  |

#### `YamaEngine.Cinematics.CinematicSection`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:451`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 电影序列器片段。表示轨道上的一个激活区间 [StartTime, StartTime + Duration)。 / 每个片段可包含自身的通道数据，也可引用外部资源（如动画剪辑）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float StartTime` | 454 | summary>片段在序列时间轴上的起始时间（秒）。</summary> |
| `float Duration` | 457 | summary>片段持续时长（秒）。</summary> |
| `float EndTime` | 460 | summary>结束时间（计算属性）。</summary> |
| `CinematicTrack? OwnerTrack` | 463 | summary>所属轨道引用。</summary> |
| `float TimeScale` | 466 | summary>片段内部时间缩放。</summary> |
| `bool Loop` | 469 | summary>片段内部是否循环（用于短动画/音频铺设）。</summary> |
| `bool IsEnabled` | 472 | summary>是否启用。</summary> |
| `string Name` | 475 | summary>显示名称。</summary> |
| `object? Tag` | 478 | summary>用户数据（存储片段特定的元数据）。</summary> |
| `bool IsTimeInRange(float sequenceTime)` | 481 | summary>判断给定序列时间是否落在片段的激活区间内。</summary> |
| `bool TryMapToLocalTime(float sequenceTime, out float localTime)` | 492 | summary> |

#### `YamaEngine.Cinematics.CinematicTrack`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:517`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 电影序列器轨道抽象基类。每条轨道包含多个片段，并在每帧由评估器调用求值。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 520 | summary>轨道显示名称。</summary> |
| `abstract CinematicTrackType TrackType` | 523 | summary>轨道类型。</summary> |
| `bool IsEnabled` | 526 | summary>是否启用（静音/取消静音）。</summary> |
| `bool IsLocked` | 529 | summary>是否锁定（编辑器中不可编辑）。</summary> |
| `int SortOrder` | 532 | summary>轨道排序权重（影响评估顺序）。</summary> |
| `CinematicSequence? OwnerSequence` | 535 | summary>所属序列引用。</summary> |
| `readonly List<CinematicSection> Sections = new()` | 538 | summary>该轨道上的片段列表。</summary> |
| `CinematicSection AddSection(float startTime, float duration)` | 541 | summary>添加片段到轨道。</summary> |
| `bool RemoveSection(CinematicSection section)` | 554 | summary>移除指定片段。</summary> |
| `abstract void Evaluate(float sequenceTime, float deltaTime)` | 565 | summary> |
| `virtual void Reset()` | 568 | summary>重置轨道的运行时状态。</summary> |
| `void GetTimeRange(out float startTime, out float endTime)` | 571 | summary>获取轨道的时间范围（所有片段的并集）。</summary> |

#### `YamaEngine.Cinematics.ActorTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:588`
- 继承/泛型尾缀：`: CinematicTrack`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / Actor 变换轨道。驱动一个 Actor 的位置、旋转、缩放。 / 通过独立的 float 通道或 Vector3/Quaternion 通道采样。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override CinematicTrackType TrackType` | 590 |  |
| `string ActorBinding` | 593 | summary>目标 Actor 名称/ID。</summary> |
| `CinematicChannel<Vector3> PositionChannel` | 596 | summary>位置通道（Vector3）。</summary> |
| `CinematicChannel<Quaternion> RotationChannel` | 602 | summary>旋转通道（Quaternion）。</summary> |
| `CinematicChannel<Vector3> ScaleChannel` | 608 | summary>缩放通道（Vector3）。</summary> |
| `bool EnablePosition` | 614 | summary>是否启用位置驱动。</summary> |
| `bool EnableRotation` | 617 | summary>是否启用旋转驱动。</summary> |
| `bool EnableScale` | 620 | summary>是否启用缩放驱动。</summary> |
| `Action<Vector3>? SetPosition` | 624 | summary>设置位置回调。</summary> |
| `Action<Quaternion>? SetRotation` | 626 | summary>设置旋转回调。</summary> |
| `Action<Vector3>? SetScale` | 628 | summary>设置缩放回调。</summary> |
| `override void Evaluate(float sequenceTime, float deltaTime)` | 630 |  |

#### `YamaEngine.Cinematics.CameraTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:658`
- 继承/泛型尾缀：`: CinematicTrack`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 相机轨道。包含相机切换点，支持多机位编辑。 / 具体混合逻辑由 <see cref="CameraCutSystem"/> 处理。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override CinematicTrackType TrackType` | 660 |  |
| `readonly List<CameraCutPoint> CutPoints = new()` | 663 | summary>相机切换点列表。</summary> |
| `CameraCutPoint AddCutPoint(float time, string cameraBinding,` | 666 | summary>添加相机切换点。</summary> |
| `override void Evaluate(float sequenceTime, float deltaTime)` | 680 |  |
| `override void Reset()` | 686 |  |

#### `YamaEngine.Cinematics.CameraCutPoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:695`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 相机切换点。定义在指定时刻从当前相机切换到目标相机。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 698 | summary>切换时间（秒）。</summary> |
| `string CameraBinding` | 701 | summary>目标相机绑定名称。</summary> |
| `CameraCutBlendMode BlendMode` | 704 | summary>混合模式。</summary> |
| `float BlendDuration` | 707 | summary>混合持续时长（秒）。</summary> |
| `SlideDirection SlideDir` | 710 | summary>滑动方向（仅 Slide 模式有效）。</summary> |
| `Vector3 FadeColor` | 713 | summary>Fade 颜色（仅 Fade 模式有效）。</summary> |

#### `YamaEngine.Cinematics.AudioTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:719`
- 继承/泛型尾缀：`: CinematicTrack`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 音频轨道。控制音频片段在序列中的播放。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override CinematicTrackType TrackType` | 721 |  |
| `string AudioAsset` | 724 | summary>音频资源路径/名称。</summary> |
| `CinematicChannel<float> VolumeChannel` | 727 | summary>音量通道（0~1）。</summary> |
| `CinematicChannel<float> PitchChannel` | 733 | summary>音高通道（倍率）。</summary> |
| `bool IsSpatial` | 739 | summary>是否 3D 空间化。</summary> |
| `Vector3 WorldPosition` | 742 | summary>3D 播放位置。</summary> |
| `Action<string, float, float, Vector3, bool>? PlayAudio` | 745 | summary>音频播放回调。</summary> |
| `Action? StopAudio` | 746 |  |
| `override void Evaluate(float sequenceTime, float deltaTime)` | 750 |  |
| `override void Reset()` | 779 |  |

#### `YamaEngine.Cinematics.EventTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:789`
- 继承/泛型尾缀：`: CinematicTrack`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 事件轨道。在指定时刻触发自定义事件，携带多种参数负载。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override CinematicTrackType TrackType` | 791 |  |

#### `YamaEngine.Cinematics.CinematicEvent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:794`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary>事件定义：触发时间 + 名称 + 参数负载。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 796 |  |
| `string EventName` | 797 |  |
| `float FloatParam` | 798 |  |
| `int IntParam` | 799 |  |
| `string StringParam` | 800 |  |
| `readonly List<CinematicEvent> Events = new()` | 805 | summary>事件列表。</summary> |
| `event Action<CinematicEvent>? OnEventTriggered` | 808 | summary>事件触发回调。</summary> |
| `void AddEvent(float time, string name,` | 813 | summary>添加事件。</summary> |
| `override void Evaluate(float sequenceTime, float deltaTime)` | 827 |  |
| `override void Reset()` | 859 |  |

#### `YamaEngine.Cinematics.AnimationTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:874`
- 继承/泛型尾缀：`: CinematicTrack`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 动画轨道。驱动角色骨骼动画的播放，支持混合。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override CinematicTrackType TrackType` | 876 |  |
| `string AnimationAsset` | 879 | summary>动画资源名称。</summary> |
| `string ActorBinding` | 882 | summary>目标角色绑定。</summary> |
| `CinematicChannel<float> PlayRateChannel` | 885 | summary>播放速率通道。</summary> |
| `CinematicChannel<float> BlendWeightChannel` | 891 | summary>混合权重通道。</summary> |
| `float StartOffset` | 897 | summary>动画开始偏移（秒）。</summary> |
| `Action<string, string, float, float, float>? PlayAnimation` | 900 | summary>动画播放回调。</summary> |
| `Action? StopAnimation` | 901 |  |
| `override void Evaluate(float sequenceTime, float deltaTime)` | 905 |  |
| `override void Reset()` | 932 |  |

#### `YamaEngine.Cinematics.MaterialTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:942`
- 继承/泛型尾缀：`: CinematicTrack`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 材质轨道。驱动材质参数（标量/向量）的动画。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override CinematicTrackType TrackType` | 944 |  |
| `string MaterialBinding` | 947 | summary>目标材质名称。</summary> |
| `readonly Dictionary<string, CinematicChannel<float>> ScalarChannels = new()` | 950 | summary>标量参数通道集合：参数名 => 通道。</summary> |
| `readonly Dictionary<string, CinematicChannel<Vector3>> VectorChannels = new()` | 953 | summary>向量参数通道集合：参数名 => 通道。</summary> |
| `readonly Dictionary<string, CinematicChannel<Vector4>> ColorChannels = new()` | 956 | summary>颜色参数通道集合：参数名 => 通道。</summary> |
| `Action<string, string, float>? SetScalarParam` | 959 | summary>材质参数设置回调。</summary> |
| `Action<string, string, Vector3>? SetVectorParam` | 960 |  |
| `Action<string, string, Vector4>? SetColorParam` | 961 |  |
| `CinematicChannel<float> AddScalarChannel(string paramName)` | 964 | summary>添加标量参数通道。</summary> |
| `CinematicChannel<Vector3> AddVectorChannel(string paramName)` | 975 | summary>添加向量参数通道。</summary> |
| `CinematicChannel<Vector4> AddColorChannel(string paramName)` | 986 | summary>添加颜色参数通道。</summary> |
| `override void Evaluate(float sequenceTime, float deltaTime)` | 996 |  |

#### `YamaEngine.Cinematics.SubSequenceTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:1030`
- 继承/泛型尾缀：`: CinematicTrack`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 子序列轨道。嵌套引用另一个 CinematicSequence，支持偏移和缩放。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override CinematicTrackType TrackType` | 1032 |  |
| `CinematicSequence? SubSequence` | 1035 | summary>被引用的子序列。</summary> |
| `float Offset` | 1038 | summary>子序列在父序列中的起始偏移（秒）。</summary> |
| `float TimeScale` | 1041 | summary>子序列播放速率。</summary> |
| `bool Loop` | 1044 | summary>子序列是否循环（在父序列时长范围内）。</summary> |
| `override void Evaluate(float sequenceTime, float deltaTime)` | 1046 |  |
| `override void Reset()` | 1066 |  |

#### `YamaEngine.Cinematics.CinematicSequence`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:1080`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 电影序列。核心容器，包含多个轨道、全局时间参数和元数据。 / 一个序列即为一段可播放的"电影胶片"。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1083 | summary>序列名称。</summary> |
| `float Duration` | 1086 | summary>序列时长（秒）。自动取所有轨道的最大结束时间。</summary> |
| `float PlaybackRate` | 1104 | summary>播放速率倍率。</summary> |
| `CinematicLoopMode LoopMode` | 1107 | summary>循环模式。</summary> |
| `IReadOnlyList<CinematicTrack> Tracks` | 1110 | summary>轨道列表。</summary> |
| `SequencerEvaluator Evaluator` | 1113 | summary>序列器评估器。</summary> |
| `SequencerPlayer Player` | 1116 | summary>序列器播放器。</summary> |
| `CameraCutSystem CameraCuts` | 1119 | summary>相机切轨系统引用。</summary> |
| `CinematicEventSystem EventSystem` | 1122 | summary>事件系统引用。</summary> |
| `CinematicDirector? Director` | 1125 | summary>电影导演引用。</summary> |
| `CinematicSequence()` | 1129 |  |
| `T AddTrack<T>(T track) where T : CinematicTrack` | 1138 | summary>添加轨道到序列。</summary> |
| `T? FindTrack<T>(CinematicTrackType type) where T : CinematicTrack` | 1148 | summary>按类型查找第一个匹配的轨道。</summary> |
| `List<T> FindAllTracks<T>(CinematicTrackType type) where T : CinematicTrack` | 1159 | summary>查找所有指定类型的轨道。</summary> |
| `bool RemoveTrack(CinematicTrack track)` | 1171 | summary>移除轨道。</summary> |
| `void Reset()` | 1178 | summary>重置序列所有状态。</summary> |

#### `YamaEngine.Cinematics.SequencerPlayer`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:1193`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 电影序列器播放器。控制序列的播放/暂停/停止/跳转/循环逻辑。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CinematicPlaybackState State` | 1198 | summary>当前播放状态。</summary> |
| `float CurrentTime` | 1201 | summary>当前播放头位置（秒）。</summary> |
| `event Action<CinematicPlaybackState>? OnStateChanged` | 1207 | summary>播放状态变更事件。</summary> |
| `event Action? OnPlaybackCompleted` | 1210 | summary>播放完成事件。</summary> |
| `event Action<float>? OnTimeUpdated` | 1213 | summary>播放时间更新事件（每帧触发）。</summary> |
| `SequencerPlayer(CinematicSequence sequence)` | 1215 |  |
| `void Play()` | 1221 | summary>开始播放。</summary> |
| `void Pause()` | 1242 | summary>暂停播放。</summary> |
| `void Resume()` | 1250 | summary>恢复播放。</summary> |
| `void Stop()` | 1258 | summary>停止播放，重置播放头。</summary> |
| `void Scrub(float time)` | 1276 | summary>跳转到指定时间（梳理/Scrub）。</summary> |
| `void Tick(float realDeltaTime)` | 1295 | summary>每帧更新。由外部游戏循环调用。</summary> |
| `void SetPlaybackRate(float rate)` | 1364 | summary>设置播放速率。</summary> |

#### `YamaEngine.Cinematics.SequencerEvaluator`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:1378`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 电影序列器评估器。在每帧按当前播放时间评估所有轨道， / 将关键帧曲线的求值结果驱动到目标 Actor 属性上。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<float>? OnPreEvaluate` | 1383 | summary>评估开始前的回调。</summary> |
| `event Action<float>? OnPostEvaluate` | 1386 | summary>评估完成后的回调。</summary> |
| `bool IsEvaluating` | 1389 | summary>是否正在评估。</summary> |
| `SequencerEvaluator(CinematicSequence sequence)` | 1391 |  |
| `void Evaluate(float time, float deltaTime)` | 1401 | summary> |
| `void EvaluateTrack(CinematicTrack track, float time, float deltaTime)` | 1439 | summary> |

#### `YamaEngine.Cinematics.CameraCutSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:1454`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 相机切轨系统。管理多条 CameraTrack 之间的切换与混合。 / 支持四种混合模式：硬切(Cut)、混合(Blend)、淡入淡出(Fade)、滑动(Slide)。

#### `YamaEngine.Cinematics.BlendState`

- 类别：`public struct`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:1457`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary>混合状态信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsBlending` | 1460 | summary>是否正在混合中。</summary> |
| `float Progress` | 1463 | summary>混合进度 [0, 1]。</summary> |
| `string FromCamera` | 1466 | summary>源相机绑定。</summary> |
| `string ToCamera` | 1469 | summary>目标相机绑定。</summary> |
| `CameraCutBlendMode BlendMode` | 1472 | summary>混合模式。</summary> |
| `float TotalDuration` | 1475 | summary>混合总时长。</summary> |
| `Vector3 FadeColor` | 1478 | summary>Fade 颜色。</summary> |
| `SlideDirection SlideDir` | 1481 | summary>滑动方向。</summary> |
| `string ActiveCameraBinding` | 1485 | summary>当前活跃相机绑定名称。</summary> |
| `BlendState CurrentBlend` | 1488 | summary>当前混合状态。</summary> |
| `event Action<string>? OnCameraSwitch` | 1491 | summary>相机切换回调：通知渲染器切换到指定相机。</summary> |
| `event Action<BlendState>? OnCameraBlend` | 1494 | summary>相机混合回调：通知渲染器执行混合。</summary> |
| `event Action<float, Vector3>? OnFadeProgress` | 1497 | summary>Fade 进度回调（0=无遮罩, 1=全黑, 中间值=部分遮罩）。</summary> |
| `event Action<float, SlideDirection>? OnSlideProgress` | 1500 | summary>Slide 进度回调。</summary> |
| `void Evaluate(float sequenceTime, float deltaTime)` | 1507 | summary> |
| `void EvaluateFromCutPoints(IReadOnlyList<CameraCutPoint> cutPoints,` | 1517 | summary> |
| `void Reset()` | 1605 | summary>重置相机切轨状态。</summary> |

#### `YamaEngine.Cinematics.CinematicEventSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:1621`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 电影序列器事件系统。集中管理所有轨道上的事件触发， / 提供统一的注册、注销和分发机制。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `delegate void CinematicEventHandler(` | 1624 | summary>事件处理器委托。</summary> |
| `event CinematicEventHandler? OnAnyEvent` | 1631 | summary>全局事件处理器（接收所有事件）。</summary> |
| `void RegisterHandler(string eventName, CinematicEventHandler handler)` | 1634 | summary>注册事件处理器。</summary> |
| `bool UnregisterHandler(string eventName, CinematicEventHandler handler)` | 1645 | summary>注销事件处理器。</summary> |
| `void FireEvent(string eventName,` | 1653 | summary>触发事件。由 EventTrack 在评估时调用。</summary> |
| `void ClearAllHandlers()` | 1668 | summary>清除所有处理器。</summary> |
| `void BindToSequence(CinematicSequence sequence)` | 1674 | summary>将序列中所有 EventTrack 的事件路由到此系统。</summary> |

#### `YamaEngine.Cinematics.CinematicDirector`

- 类别：`public class`
- 声明位置：`YamaEngine/Cinematics/SequencerSystem.cs:1695`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Cinematics`
- 源码注释摘要：summary> / 电影导演。控制全屏电影播放模式：隐藏 HUD、锁定玩家输入、 / 设置宽高比、播放完成后自动恢复。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsInCinematicMode` | 1698 | summary>导演模式状态。</summary> |
| `bool HideHUD` | 1701 | summary>电影播放时是否隐藏 HUD。</summary> |
| `bool LockPlayerInput` | 1704 | summary>电影播放时是否锁定玩家输入。</summary> |
| `bool UseLetterbox` | 1707 | summary>电影播放时是否使用全屏宽高比（如 2.39:1）。</summary> |
| `float LetterboxAspectRatio` | 1710 | summary>宽高比（宽度 / 高度）。默认 2.39:1 电影比例。</summary> |
| `bool AllowSkip` | 1713 | summary>是否允许玩家跳过过场（按 Esc / 空格）。</summary> |
| `event Action? OnEnterCinematicMode` | 1716 | summary>进入电影模式回调。</summary> |
| `event Action? OnExitCinematicMode` | 1719 | summary>退出电影模式回调。</summary> |
| `event Action<bool>? OnHUDVisibilityChanged` | 1722 | summary>HUD 可见性切换回调。</summary> |
| `event Action<bool>? OnPlayerInputLockChanged` | 1725 | summary>玩家输入锁定切换回调。</summary> |
| `event Action<bool, float>? OnLetterboxChanged` | 1728 | summary>宽银幕遮幅切换回调。</summary> |
| `event Action? OnSkipRequested` | 1731 | summary>跳过过场回调。</summary> |
| `CinematicDirector()` | 1736 |  |
| `CinematicDirector(CinematicSequence sequence)` | 1738 |  |
| `void SetSequence(CinematicSequence sequence)` | 1744 | summary>关联序列。</summary> |
| `void EnterCinematicMode()` | 1751 | summary>进入电影模式。</summary> |
| `void ExitCinematicMode()` | 1769 | summary>退出电影模式，恢复游戏状态。</summary> |
| `void RequestSkip()` | 1787 | summary>请求跳过过场。</summary> |
| `void PlaySequence(CinematicSequence sequence)` | 1796 | summary> |
| `void StopSequence()` | 1803 | summary>停止并恢复。</summary> |

