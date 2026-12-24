# 签名倒排索引 · `YamaEngine.Cinematics`

> 345 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 345 |
| 不同成员名 | 255 |
| 涉及类型 | 34 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `ActiveCameraBinding` | `BlendState` | `string ActiveCameraBinding` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1485 |
| `ActiveCameraName` | `CinematicCameraSystem` | `string ActiveCameraName` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1175 |
| `ActiveShakeCount` | `CameraShakeController` | `int ActiveShakeCount` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 862 |
| `ActorBinding` | `ActorTrack` | `string ActorBinding` | `YamaEngine/Cinematics/SequencerSystem.cs` | 593 |
| `ActorBinding` | `AnimationTrack` | `string ActorBinding` | `YamaEngine/Cinematics/SequencerSystem.cs` | 882 |
| `AddColorChannel` | `MaterialTrack` | `CinematicChannel<Vector4> AddColorChannel(string paramName)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 986 |
| `AddCutPoint` | `CameraTrack` | `CameraCutPoint AddCutPoint(float time, string cameraBinding,` | `YamaEngine/Cinematics/SequencerSystem.cs` | 666 |
| `AddEvent` | `CinematicEvent` | `void AddEvent(float time, string name,` | `YamaEngine/Cinematics/SequencerSystem.cs` | 813 |
| `AddKeyframe` | `CinematicChannel` | `void AddKeyframe(CinematicKeyframe<T> keyframe)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 215 |
| `AddScalarChannel` | `MaterialTrack` | `CinematicChannel<float> AddScalarChannel(string paramName)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 964 |
| `AddSection` | `CinematicTrack` | `CinematicSection AddSection(float startTime, float duration)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 541 |
| `AddShake` | `CameraShakeController` | `void AddShake(CameraShakeBase shake)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 793 |
| `AddVectorChannel` | `MaterialTrack` | `CinematicChannel<Vector3> AddVectorChannel(string paramName)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 975 |
| `AllowSkip` | `CinematicDirector` | `bool AllowSkip` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1713 |
| `AlwaysLookAtTarget` | `KeyframeCamera` | `bool AlwaysLookAtTarget` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 481 |
| `AlwaysLookAtTarget` | `RailCamera` | `bool AlwaysLookAtTarget` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 216 |
| `AnimationAsset` | `AnimationTrack` | `string AnimationAsset` | `YamaEngine/Cinematics/SequencerSystem.cs` | 879 |
| `Aperture` | `CinematicCameraState` | `float Aperture` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 128 |
| `Aperture` | `KeyframeCamera` | `float Aperture` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 444 |
| `Aperture` | `RailCamera` | `float Aperture` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 182 |
| `ApertureChannel` | `KeyframeCamera` | `CinematicChannel<float> ApertureChannel` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 473 |
| `AttenuationCurve` | `CameraShakeBase` | `float AttenuationCurve` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 601 |
| `AudioAsset` | `AudioTrack` | `string AudioAsset` | `YamaEngine/Cinematics/SequencerSystem.cs` | 724 |
| `AutoAttenuate` | `CameraShakeBase` | `bool AutoAttenuate` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 598 |
| `BezierIn` | `CinematicKeyframe` | `T BezierIn` | `YamaEngine/Cinematics/SequencerSystem.cs` | 148 |
| `BezierOut` | `CinematicKeyframe` | `T BezierOut` | `YamaEngine/Cinematics/SequencerSystem.cs` | 151 |
| `BindToSequence` | `CinematicEventSystem` | `void BindToSequence(CinematicSequence sequence)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1674 |
| `BlendDuration` | `CameraCutPoint` | `float BlendDuration` | `YamaEngine/Cinematics/SequencerSystem.cs` | 707 |
| `BlendMode` | `BlendState` | `CameraCutBlendMode BlendMode` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1472 |
| `BlendMode` | `CameraCutPoint` | `CameraCutBlendMode BlendMode` | `YamaEngine/Cinematics/SequencerSystem.cs` | 704 |
| `BlendWeightChannel` | `AnimationTrack` | `CinematicChannel<float> BlendWeightChannel` | `YamaEngine/Cinematics/SequencerSystem.cs` | 891 |
| `BobFrequency` | `WalkBobShake` | `float BobFrequency` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 652 |
| `BokehRotation` | `DepthOfFieldEffect` | `float BokehRotation` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 900 |
| `BokehShape` | `DepthOfFieldEffect` | `int BokehShape` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 897 |
| `CalculateBlurAmount` | `DepthOfFieldEffect` | `float CalculateBlurAmount(float distance, Vector3 cameraPosition = default)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 911 |
| `CalculateCameraMotionBlur` | `MotionBlurEffect` | `float CalculateCameraMotionBlur(` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 995 |
| `CameraBinding` | `CameraCutPoint` | `string CameraBinding` | `YamaEngine/Cinematics/SequencerSystem.cs` | 701 |
| `CameraCount` | `CinematicCameraSystem` | `int CameraCount` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1303 |
| `CameraCuts` | `CinematicSequence` | `CameraCutSystem CameraCuts` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1119 |
| `ChromaticAberration` | `LensFlareEffect` | `float ChromaticAberration` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1053 |
| `CinematicDirector` | `CinematicDirector` | `CinematicDirector()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1736 |
| `CinematicDirector` | `CinematicDirector` | `CinematicDirector(CinematicSequence sequence)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1738 |
| `CinematicEventHandler` | `CinematicEventSystem` | `delegate void CinematicEventHandler(` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1624 |
| `CinematicKeyframe` | `CinematicKeyframe` | `CinematicKeyframe(` | `YamaEngine/Cinematics/SequencerSystem.cs` | 153 |
| `CinematicKeyframe` | `CinematicKeyframe` | `CinematicKeyframe(` | `YamaEngine/Cinematics/SequencerSystem.cs` | 166 |
| `CinematicKeyframe` | `CinematicKeyframe` | `CinematicKeyframe(` | `YamaEngine/Cinematics/SequencerSystem.cs` | 176 |
| `CinematicSequence` | `CinematicSequence` | `CinematicSequence()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1129 |
| `CinematicTrack` | `CinematicSequence` | `T AddTrack<T>(T track) where T : CinematicTrack` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1138 |
| `CinematicTrack` | `CinematicSequence` | `T? FindTrack<T>(CinematicTrackType type) where T : CinematicTrack` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1148 |
| `CinematicTrack` | `CinematicSequence` | `List<T> FindAllTracks<T>(CinematicTrackType type) where T : CinematicTrack` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1159 |
| `Clear` | `CinematicChannel` | `void Clear()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 236 |
| `ClearAllHandlers` | `CinematicEventSystem` | `void ClearAllHandlers()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1668 |
| `ClearAllShakes` | `CameraShakeController` | `void ClearAllShakes()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 822 |
| `CraneEndHeight` | `RailCamera` | `float CraneEndHeight` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 224 |
| `CraneSpeed` | `RailCamera` | `float CraneSpeed` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 227 |
| `CraneStartHeight` | `RailCamera` | `float CraneStartHeight` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 221 |
| `CurrentBlend` | `BlendState` | `BlendState CurrentBlend` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1488 |
| `CurrentOffset` | `CameraShakeController` | `Vector3 CurrentOffset` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 781 |
| `CurrentRotation` | `CameraShakeController` | `Quaternion CurrentRotation` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 784 |
| `CurrentTime` | `SequencerPlayer` | `float CurrentTime` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1201 |
| `DepthOfField` | `CameraPostProcess` | `DepthOfFieldEffect DepthOfField` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1134 |
| `DirectionalOnly` | `MotionBlurEffect` | `bool DirectionalOnly` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 974 |
| `Director` | `CinematicSequence` | `CinematicDirector? Director` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1125 |
| `Duration` | `CameraShakeBase` | `float Duration` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 580 |
| `Duration` | `CinematicSection` | `float Duration` | `YamaEngine/Cinematics/SequencerSystem.cs` | 457 |
| `Duration` | `CinematicSequence` | `float Duration` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1086 |
| `ElapsedTime` | `CameraShakeBase` | `float ElapsedTime` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 583 |
| `EnablePosition` | `ActorTrack` | `bool EnablePosition` | `YamaEngine/Cinematics/SequencerSystem.cs` | 614 |
| `EnableRotation` | `ActorTrack` | `bool EnableRotation` | `YamaEngine/Cinematics/SequencerSystem.cs` | 617 |
| `EnableScale` | `ActorTrack` | `bool EnableScale` | `YamaEngine/Cinematics/SequencerSystem.cs` | 620 |
| `EndTime` | `CinematicSection` | `float EndTime` | `YamaEngine/Cinematics/SequencerSystem.cs` | 460 |
| `EnterCinematicMode` | `CinematicDirector` | `void EnterCinematicMode()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1751 |
| `Evaluate` | `ActorTrack` | `override void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 630 |
| `Evaluate` | `AnimationTrack` | `override void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 905 |
| `Evaluate` | `AudioTrack` | `override void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 750 |
| `Evaluate` | `BlendState` | `void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1507 |
| `Evaluate` | `CameraTrack` | `override void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 680 |
| `Evaluate` | `CinematicEvent` | `override void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 827 |
| `Evaluate` | `CinematicTrack` | `abstract void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 565 |
| `Evaluate` | `MaterialTrack` | `override void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 996 |
| `Evaluate` | `SequencerEvaluator` | `void Evaluate(float time, float deltaTime)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1401 |
| `Evaluate` | `SubSequenceTrack` | `override void Evaluate(float sequenceTime, float deltaTime)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1046 |
| `EvaluateAtTime` | `CinematicChannel` | `T EvaluateAtTime(float time)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 252 |
| `EvaluateFromCutPoints` | `BlendState` | `void EvaluateFromCutPoints(IReadOnlyList<CameraCutPoint> cutPoints,` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1517 |
| `EvaluateFromSequencer` | `KeyframeCamera` | `void EvaluateFromSequencer(float time)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 497 |
| `EvaluateKeyframeCamera` | `CinematicCameraSystem` | `void EvaluateKeyframeCamera(string cameraName, float time)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1282 |
| `EvaluateTrack` | `SequencerEvaluator` | `void EvaluateTrack(CinematicTrack track, float time, float deltaTime)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1439 |
| `Evaluator` | `CinematicSequence` | `SequencerEvaluator Evaluator` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1113 |
| `EventName` | `CinematicEvent` | `string EventName` | `YamaEngine/Cinematics/SequencerSystem.cs` | 797 |
| `EventSystem` | `CinematicSequence` | `CinematicEventSystem EventSystem` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1122 |
| `ExitCinematicMode` | `CinematicDirector` | `void ExitCinematicMode()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1769 |
| `FadeColor` | `BlendState` | `Vector3 FadeColor` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1478 |
| `FadeColor` | `CameraCutPoint` | `Vector3 FadeColor` | `YamaEngine/Cinematics/SequencerSystem.cs` | 713 |
| `FadeDuration` | `LensFlareEffect` | `float FadeDuration` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1062 |
| `FadeIn` | `LensFlareEffect` | `void FadeIn()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1075 |
| `FadeOut` | `LensFlareEffect` | `void FadeOut()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1083 |
| `FarFocusDistance` | `DepthOfFieldEffect` | `float FarFocusDistance` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 891 |
| `FieldOfView` | `CinematicCameraState` | `float FieldOfView` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 122 |
| `FieldOfView` | `KeyframeCamera` | `float FieldOfView` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 438 |
| `FieldOfView` | `RailCamera` | `float FieldOfView` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 176 |
| `FinalState` | `CinematicCameraSystem` | `CinematicCameraState FinalState` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1184 |
| `FireEvent` | `CinematicEventSystem` | `void FireEvent(string eventName,` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1653 |
| `FloatParam` | `CinematicEvent` | `float FloatParam` | `YamaEngine/Cinematics/SequencerSystem.cs` | 798 |
| `FocalLength` | `CinematicCameraState` | `float FocalLength` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 125 |
| `FocalLength` | `KeyframeCamera` | `float FocalLength` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 441 |
| `FocalLength` | `RailCamera` | `float FocalLength` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 179 |
| `FocalLengthChannel` | `KeyframeCamera` | `CinematicChannel<float> FocalLengthChannel` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 467 |
| `FocusDistance` | `DepthOfFieldEffect` | `float FocusDistance` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 879 |
| `FocusRange` | `DepthOfFieldEffect` | `float FocusRange` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 885 |
| `FocusTarget` | `DepthOfFieldEffect` | `Vector3 FocusTarget` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 882 |
| `Forward` | `CinematicCameraState` | `Vector3 Forward` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 116 |
| `Forward` | `KeyframeCamera` | `Vector3 Forward` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 432 |
| `Forward` | `RailCamera` | `Vector3 Forward` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 170 |
| `FovChannel` | `KeyframeCamera` | `CinematicChannel<float> FovChannel` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 461 |
| `FromCamera` | `BlendState` | `string FromCamera` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1466 |
| `GetActiveCamera` | `CinematicCameraSystem` | `ICinematicCamera? GetActiveCamera()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1224 |
| `GetAttenuation` | `CameraShakeBase` | `float GetAttenuation()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 635 |
| `GetCamera` | `CinematicCameraSystem` | `ICinematicCamera? GetCamera(string name)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1218 |
| `GetEffectiveIntensity` | `LensFlareEffect` | `float GetEffectiveIntensity()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1112 |
| `GetLastCameraVelocity` | `MotionBlurEffect` | `Vector3 GetLastCameraVelocity()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1016 |
| `GetProjectionMatrix` | `CinematicCameraState` | `Matrix4x4 GetProjectionMatrix(float aspectRatio, float nearPlane, float farPlane)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 144 |
| `GetState` | `KeyframeCamera` | `CinematicCameraState GetState()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 535 |
| `GetState` | `RailCamera` | `CinematicCameraState GetState()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 243 |
| `GetTimeRange` | `CinematicChannel` | `void GetTimeRange(out float startTime, out float endTime)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 294 |
| `GetTimeRange` | `CinematicTrack` | `void GetTimeRange(out float startTime, out float endTime)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 571 |
| `GetViewMatrix` | `CinematicCameraState` | `Matrix4x4 GetViewMatrix()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 137 |
| `GhostCount` | `LensFlareEffect` | `int GhostCount` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1047 |
| `GhostSpread` | `LensFlareEffect` | `float GhostSpread` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1050 |
| `GlobalIntensityScale` | `CameraShakeController` | `float GlobalIntensityScale` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 787 |
| `HasAnyEffect` | `CameraPostProcess` | `bool HasAnyEffect` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1143 |
| `HideHUD` | `CinematicDirector` | `bool HideHUD` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1701 |
| `HorizontalAmplitude` | `WalkBobShake` | `float HorizontalAmplitude` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 658 |
| `InTangent` | `CinematicKeyframe` | `T InTangent` | `YamaEngine/Cinematics/SequencerSystem.cs` | 142 |
| `IntParam` | `CinematicEvent` | `int IntParam` | `YamaEngine/Cinematics/SequencerSystem.cs` | 799 |
| `Intensity` | `LensFlareEffect` | `float Intensity` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1038 |
| `Intensity` | `MotionBlurEffect` | `float Intensity` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 965 |
| `IntensityScale` | `CameraShakeBase` | `float IntensityScale` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 592 |
| `Interpolate` | `FloatChannelInterpolator` | `static float Interpolate(` | `YamaEngine/Cinematics/SequencerSystem.cs` | 336 |
| `Interpolate` | `QuaternionChannelInterpolator` | `static Quaternion Interpolate(` | `YamaEngine/Cinematics/SequencerSystem.cs` | 421 |
| `Interpolate` | `Vector3ChannelInterpolator` | `static Vector3 Interpolate(` | `YamaEngine/Cinematics/SequencerSystem.cs` | 392 |
| `Interpolation` | `CinematicKeyframe` | `CinematicInterpolationMode Interpolation` | `YamaEngine/Cinematics/SequencerSystem.cs` | 139 |
| `Interpolator` | `CinematicChannel` | `Func<T, T, float, CinematicInterpolationMode, T, T, T, T, T>? Interpolator` | `YamaEngine/Cinematics/SequencerSystem.cs` | 212 |
| `IsBlending` | `BlendState` | `bool IsBlending` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1460 |
| `IsEmpty` | `CinematicChannel` | `bool IsEmpty` | `YamaEngine/Cinematics/SequencerSystem.cs` | 206 |
| `IsEnabled` | `CinematicSection` | `bool IsEnabled` | `YamaEngine/Cinematics/SequencerSystem.cs` | 472 |
| `IsEnabled` | `CinematicTrack` | `bool IsEnabled` | `YamaEngine/Cinematics/SequencerSystem.cs` | 526 |
| `IsEnabled` | `DepthOfFieldEffect` | `bool IsEnabled` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 903 |
| `IsEnabled` | `LensFlareEffect` | `bool IsEnabled` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1035 |
| `IsEnabled` | `MotionBlurEffect` | `bool IsEnabled` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 986 |
| `IsEvaluating` | `SequencerEvaluator` | `bool IsEvaluating` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1389 |
| `IsFinished` | `CameraShakeBase` | `bool IsFinished` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 589 |
| `IsInCinematicMode` | `CinematicDirector` | `bool IsInCinematicMode` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1698 |
| `IsLocked` | `CinematicTrack` | `bool IsLocked` | `YamaEngine/Cinematics/SequencerSystem.cs` | 529 |
| `IsPlaying` | `CameraShakeBase` | `bool IsPlaying` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 586 |
| `IsSpatial` | `AudioTrack` | `bool IsSpatial` | `YamaEngine/Cinematics/SequencerSystem.cs` | 739 |
| `IsTimeInRange` | `CinematicSection` | `bool IsTimeInRange(float sequenceTime)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 481 |
| `KeyframeCount` | `CinematicChannel` | `int KeyframeCount` | `YamaEngine/Cinematics/SequencerSystem.cs` | 203 |
| `Keyframes` | `CinematicChannel` | `IReadOnlyList<CinematicKeyframe<T>> Keyframes` | `YamaEngine/Cinematics/SequencerSystem.cs` | 200 |
| `LensFlare` | `CameraPostProcess` | `LensFlareEffect LensFlare` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1140 |
| `LetterboxAspectRatio` | `CinematicDirector` | `float LetterboxAspectRatio` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1710 |
| `LightPosition` | `LensFlareEffect` | `Vector3 LightPosition` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1065 |
| `LockPlayerInput` | `CinematicDirector` | `bool LockPlayerInput` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1704 |
| `LookAtChannel` | `KeyframeCamera` | `CinematicChannel<Vector3> LookAtChannel` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 455 |
| `LookNoiseShake` | `LookNoiseShake` | `LookNoiseShake()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 720 |
| `Loop` | `CinematicSection` | `bool Loop` | `YamaEngine/Cinematics/SequencerSystem.cs` | 469 |
| `Loop` | `SubSequenceTrack` | `bool Loop` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1044 |
| `LoopMode` | `CinematicSequence` | `CinematicLoopMode LoopMode` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1107 |
| `MaterialBinding` | `MaterialTrack` | `string MaterialBinding` | `YamaEngine/Cinematics/SequencerSystem.cs` | 947 |
| `MaxActiveShakes` | `CameraShakeController` | `int MaxActiveShakes` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 790 |
| `MaxBlurLength` | `MotionBlurEffect` | `float MaxBlurLength` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 968 |
| `MaxBokehIntensity` | `DepthOfFieldEffect` | `float MaxBokehIntensity` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 894 |
| `Mode` | `DepthOfFieldEffect` | `DepthOfFieldMode Mode` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 876 |
| `Mode` | `KeyframeCamera` | `CinematicCameraMode Mode` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 426 |
| `Mode` | `MotionBlurEffect` | `MotionBlurMode Mode` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 962 |
| `Mode` | `RailCamera` | `CinematicCameraMode Mode` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 162 |
| `MotionBlur` | `CameraPostProcess` | `MotionBlurEffect MotionBlur` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1137 |
| `MotionMode` | `RailCamera` | `RailCameraMotionMode MotionMode` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 187 |
| `Name` | `CameraShakeBase` | `string Name` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 577 |
| `Name` | `CinematicSection` | `string Name` | `YamaEngine/Cinematics/SequencerSystem.cs` | 475 |
| `Name` | `CinematicSequence` | `string Name` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1083 |
| `Name` | `CinematicTrack` | `string Name` | `YamaEngine/Cinematics/SequencerSystem.cs` | 520 |
| `NearFocusDistance` | `DepthOfFieldEffect` | `float NearFocusDistance` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 888 |
| `NoiseFrequency` | `LookNoiseShake` | `float NoiseFrequency` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 706 |
| `NoiseSeed` | `LookNoiseShake` | `int NoiseSeed` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 715 |
| `Offset` | `SubSequenceTrack` | `float Offset` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1038 |
| `OnAnyEvent` | `CinematicEventSystem` | `event CinematicEventHandler? OnAnyEvent` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1631 |
| `OnCameraBlend` | `BlendState` | `event Action<BlendState>? OnCameraBlend` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1494 |
| `OnCameraSwitch` | `BlendState` | `event Action<string>? OnCameraSwitch` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1491 |
| `OnCameraSwitched` | `CinematicCameraSystem` | `event Action<string, string>? OnCameraSwitched` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1187 |
| `OnEnterCinematicMode` | `CinematicDirector` | `event Action? OnEnterCinematicMode` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1716 |
| `OnEventTriggered` | `CinematicEvent` | `event Action<CinematicEvent>? OnEventTriggered` | `YamaEngine/Cinematics/SequencerSystem.cs` | 808 |
| `OnExitCinematicMode` | `CinematicDirector` | `event Action? OnExitCinematicMode` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1719 |
| `OnFadeProgress` | `BlendState` | `event Action<float, Vector3>? OnFadeProgress` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1497 |
| `OnHUDVisibilityChanged` | `CinematicDirector` | `event Action<bool>? OnHUDVisibilityChanged` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1722 |
| `OnLetterboxChanged` | `CinematicDirector` | `event Action<bool, float>? OnLetterboxChanged` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1728 |
| `OnPlaybackCompleted` | `SequencerPlayer` | `event Action? OnPlaybackCompleted` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1210 |
| `OnPlayerInputLockChanged` | `CinematicDirector` | `event Action<bool>? OnPlayerInputLockChanged` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1725 |
| `OnPostEvaluate` | `SequencerEvaluator` | `event Action<float>? OnPostEvaluate` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1386 |
| `OnPreEvaluate` | `SequencerEvaluator` | `event Action<float>? OnPreEvaluate` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1383 |
| `OnSkipRequested` | `CinematicDirector` | `event Action? OnSkipRequested` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1731 |
| `OnSlideProgress` | `BlendState` | `event Action<float, SlideDirection>? OnSlideProgress` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1500 |
| `OnStateChanged` | `SequencerPlayer` | `event Action<CinematicPlaybackState>? OnStateChanged` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1207 |
| `OnStateUpdated` | `CinematicCameraSystem` | `event Action<CinematicCameraState>? OnStateUpdated` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1190 |
| `OnTimeUpdated` | `SequencerPlayer` | `event Action<float>? OnTimeUpdated` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1213 |
| `OrbitPitch` | `RailCamera` | `float OrbitPitch` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 207 |
| `OrbitRadius` | `RailCamera` | `float OrbitRadius` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 204 |
| `OrbitSpeed` | `RailCamera` | `float OrbitSpeed` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 213 |
| `OrbitTarget` | `RailCamera` | `Vector3 OrbitTarget` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 201 |
| `OrbitYaw` | `RailCamera` | `float OrbitYaw` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 210 |
| `OutTangent` | `CinematicKeyframe` | `T OutTangent` | `YamaEngine/Cinematics/SequencerSystem.cs` | 145 |
| `OwnerSequence` | `CinematicTrack` | `CinematicSequence? OwnerSequence` | `YamaEngine/Cinematics/SequencerSystem.cs` | 535 |
| `OwnerTrack` | `CinematicSection` | `CinematicTrack? OwnerTrack` | `YamaEngine/Cinematics/SequencerSystem.cs` | 463 |
| `PathLoop` | `RailCamera` | `bool PathLoop` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 196 |
| `PathSpeed` | `RailCamera` | `float PathSpeed` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 193 |
| `Pause` | `SequencerPlayer` | `void Pause()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1242 |
| `PitchChannel` | `AudioTrack` | `CinematicChannel<float> PitchChannel` | `YamaEngine/Cinematics/SequencerSystem.cs` | 733 |
| `Play` | `CameraShakeBase` | `virtual void Play()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 612 |
| `Play` | `SequencerPlayer` | `void Play()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1221 |
| `PlayAnimation` | `AnimationTrack` | `Action<string, string, float, float, float>? PlayAnimation` | `YamaEngine/Cinematics/SequencerSystem.cs` | 900 |
| `PlayAudio` | `AudioTrack` | `Action<string, float, float, Vector3, bool>? PlayAudio` | `YamaEngine/Cinematics/SequencerSystem.cs` | 745 |
| `PlayRateChannel` | `AnimationTrack` | `CinematicChannel<float> PlayRateChannel` | `YamaEngine/Cinematics/SequencerSystem.cs` | 885 |
| `PlaySequence` | `CinematicDirector` | `void PlaySequence(CinematicSequence sequence)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1796 |
| `PlaybackRate` | `CinematicSequence` | `float PlaybackRate` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1104 |
| `Player` | `CinematicSequence` | `SequencerPlayer Player` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1116 |
| `Position` | `CinematicCameraState` | `Vector3 Position` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 113 |
| `Position` | `KeyframeCamera` | `Vector3 Position` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 429 |
| `Position` | `RailCamera` | `Vector3 Position` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 167 |
| `PositionChannel` | `ActorTrack` | `CinematicChannel<Vector3> PositionChannel` | `YamaEngine/Cinematics/SequencerSystem.cs` | 596 |
| `PositionChannel` | `KeyframeCamera` | `CinematicChannel<Vector3> PositionChannel` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 449 |
| `PositionNoiseAmplitude` | `LookNoiseShake` | `float PositionNoiseAmplitude` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 709 |
| `PostProcess` | `CinematicCameraSystem` | `CameraPostProcess PostProcess` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1181 |
| `Priority` | `CameraShakeBase` | `int Priority` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 595 |
| `Progress` | `BlendState` | `float Progress` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1463 |
| `RegisterCamera` | `CinematicCameraSystem` | `void RegisterCamera(string name, ICinematicCamera camera)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1193 |
| `RegisterHandler` | `CinematicEventSystem` | `void RegisterHandler(string eventName, CinematicEventHandler handler)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1634 |
| `RemoveKeyframeAt` | `CinematicChannel` | `bool RemoveKeyframeAt(float time, float epsilon = 1e-4f)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 222 |
| `RemoveSection` | `CinematicTrack` | `bool RemoveSection(CinematicSection section)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 554 |
| `RemoveShake` | `CameraShakeController` | `bool RemoveShake(CameraShakeBase shake)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 815 |
| `RemoveTrack` | `CinematicSequence` | `bool RemoveTrack(CinematicTrack track)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1171 |
| `RequestSkip` | `CinematicDirector` | `void RequestSkip()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1787 |
| `Reset` | `AnimationTrack` | `override void Reset()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 932 |
| `Reset` | `AudioTrack` | `override void Reset()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 779 |
| `Reset` | `BlendState` | `void Reset()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1605 |
| `Reset` | `CameraTrack` | `override void Reset()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 686 |
| `Reset` | `CinematicEvent` | `override void Reset()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 859 |
| `Reset` | `CinematicSequence` | `void Reset()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1178 |
| `Reset` | `CinematicTrack` | `virtual void Reset()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 568 |
| `Reset` | `DepthOfFieldEffect` | `void Reset()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 944 |
| `Reset` | `KeyframeCamera` | `void Reset()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 555 |
| `Reset` | `LensFlareEffect` | `void Reset()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1118 |
| `Reset` | `LookNoiseShake` | `override void Reset()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 762 |
| `Reset` | `MotionBlurEffect` | `void Reset()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1019 |
| `Reset` | `RailCamera` | `void Reset()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 407 |
| `Reset` | `SubSequenceTrack` | `override void Reset()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1066 |
| `Reset` | `WalkBobShake` | `override void Reset()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 691 |
| `ResetAll` | `CameraPostProcess` | `void ResetAll()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1153 |
| `ResetAll` | `CinematicCameraSystem` | `void ResetAll()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1291 |
| `Resume` | `SequencerPlayer` | `void Resume()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1250 |
| `RollAmplitude` | `WalkBobShake` | `float RollAmplitude` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 661 |
| `RotationChannel` | `ActorTrack` | `CinematicChannel<Quaternion> RotationChannel` | `YamaEngine/Cinematics/SequencerSystem.cs` | 602 |
| `RotationNoiseAmplitude` | `LookNoiseShake` | `float RotationNoiseAmplitude` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 712 |
| `Sample` | `CameraShakeBase` | `abstract void Sample(float deltaTime, out Vector3 offset, out Quaternion rotation)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 609 |
| `Sample` | `LookNoiseShake` | `override void Sample(float deltaTime, out Vector3 offset, out Quaternion rotation)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 743 |
| `Sample` | `WalkBobShake` | `override void Sample(float deltaTime, out Vector3 offset, out Quaternion rotation)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 674 |
| `ScaleChannel` | `ActorTrack` | `CinematicChannel<Vector3> ScaleChannel` | `YamaEngine/Cinematics/SequencerSystem.cs` | 608 |
| `Scrub` | `SequencerPlayer` | `void Scrub(float time)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1276 |
| `SequencerEvaluator` | `SequencerEvaluator` | `SequencerEvaluator(CinematicSequence sequence)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1391 |
| `SequencerPlayer` | `SequencerPlayer` | `SequencerPlayer(CinematicSequence sequence)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1215 |
| `SetColorParam` | `MaterialTrack` | `Action<string, string, Vector4>? SetColorParam` | `YamaEngine/Cinematics/SequencerSystem.cs` | 961 |
| `SetPath` | `RailCamera` | `void SetPath(IReadOnlyList<Vector3> points)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 236 |
| `SetPlaybackRate` | `SequencerPlayer` | `void SetPlaybackRate(float rate)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1364 |
| `SetPosition` | `ActorTrack` | `Action<Vector3>? SetPosition` | `YamaEngine/Cinematics/SequencerSystem.cs` | 624 |
| `SetRotation` | `ActorTrack` | `Action<Quaternion>? SetRotation` | `YamaEngine/Cinematics/SequencerSystem.cs` | 626 |
| `SetScalarParam` | `MaterialTrack` | `Action<string, string, float>? SetScalarParam` | `YamaEngine/Cinematics/SequencerSystem.cs` | 959 |
| `SetScale` | `ActorTrack` | `Action<Vector3>? SetScale` | `YamaEngine/Cinematics/SequencerSystem.cs` | 628 |
| `SetSequence` | `CinematicDirector` | `void SetSequence(CinematicSequence sequence)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1744 |
| `SetVectorParam` | `MaterialTrack` | `Action<string, string, Vector3>? SetVectorParam` | `YamaEngine/Cinematics/SequencerSystem.cs` | 960 |
| `ShakeController` | `CinematicCameraSystem` | `CameraShakeController ShakeController` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1178 |
| `ShakeOffset` | `CinematicCameraState` | `Vector3 ShakeOffset` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 131 |
| `ShakeRotation` | `CinematicCameraState` | `Quaternion ShakeRotation` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 134 |
| `SlideDir` | `BlendState` | `SlideDirection SlideDir` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1481 |
| `SlideDir` | `CameraCutPoint` | `SlideDirection SlideDir` | `YamaEngine/Cinematics/SequencerSystem.cs` | 710 |
| `SortOrder` | `CinematicTrack` | `int SortOrder` | `YamaEngine/Cinematics/SequencerSystem.cs` | 532 |
| `SpeedFactor` | `WalkBobShake` | `float SpeedFactor` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 664 |
| `StarBurstCount` | `LensFlareEffect` | `int StarBurstCount` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1056 |
| `StarBurstLength` | `LensFlareEffect` | `float StarBurstLength` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1059 |
| `StartOffset` | `AnimationTrack` | `float StartOffset` | `YamaEngine/Cinematics/SequencerSystem.cs` | 897 |
| `StartTime` | `CinematicSection` | `float StartTime` | `YamaEngine/Cinematics/SequencerSystem.cs` | 454 |
| `State` | `SequencerPlayer` | `CinematicPlaybackState State` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1198 |
| `Stop` | `CameraShakeBase` | `virtual void Stop()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 619 |
| `Stop` | `SequencerPlayer` | `void Stop()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1258 |
| `StopAnimation` | `AnimationTrack` | `Action? StopAnimation` | `YamaEngine/Cinematics/SequencerSystem.cs` | 901 |
| `StopAudio` | `AudioTrack` | `Action? StopAudio` | `YamaEngine/Cinematics/SequencerSystem.cs` | 746 |
| `StopSequence` | `CinematicDirector` | `void StopSequence()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1803 |
| `StringParam` | `CinematicEvent` | `string StringParam` | `YamaEngine/Cinematics/SequencerSystem.cs` | 800 |
| `SubSequence` | `SubSequenceTrack` | `CinematicSequence? SubSequence` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1035 |
| `SwitchCamera` | `CinematicCameraSystem` | `bool SwitchCamera(string name)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1207 |
| `Tag` | `CinematicSection` | `object? Tag` | `YamaEngine/Cinematics/SequencerSystem.cs` | 478 |
| `TargetChannel` | `KeyframeCamera` | `CinematicChannel<Vector3> TargetChannel` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 484 |
| `Threshold` | `LensFlareEffect` | `float Threshold` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1041 |
| `Tick` | `SequencerPlayer` | `void Tick(float realDeltaTime)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1295 |
| `TickTimer` | `CameraShakeBase` | `void TickTimer(float deltaTime)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 625 |
| `Time` | `CameraCutPoint` | `float Time` | `YamaEngine/Cinematics/SequencerSystem.cs` | 698 |
| `Time` | `CinematicEvent` | `float Time` | `YamaEngine/Cinematics/SequencerSystem.cs` | 796 |
| `Time` | `CinematicKeyframe` | `float Time` | `YamaEngine/Cinematics/SequencerSystem.cs` | 133 |
| `TimeScale` | `CinematicSection` | `float TimeScale` | `YamaEngine/Cinematics/SequencerSystem.cs` | 466 |
| `TimeScale` | `SubSequenceTrack` | `float TimeScale` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1041 |
| `Tint` | `LensFlareEffect` | `Vector3 Tint` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1044 |
| `ToCamera` | `BlendState` | `string ToCamera` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1469 |
| `TotalDuration` | `BlendState` | `float TotalDuration` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1475 |
| `TrackType` | `ActorTrack` | `override CinematicTrackType TrackType` | `YamaEngine/Cinematics/SequencerSystem.cs` | 590 |
| `TrackType` | `AnimationTrack` | `override CinematicTrackType TrackType` | `YamaEngine/Cinematics/SequencerSystem.cs` | 876 |
| `TrackType` | `AudioTrack` | `override CinematicTrackType TrackType` | `YamaEngine/Cinematics/SequencerSystem.cs` | 721 |
| `TrackType` | `CameraTrack` | `override CinematicTrackType TrackType` | `YamaEngine/Cinematics/SequencerSystem.cs` | 660 |
| `TrackType` | `CinematicTrack` | `abstract CinematicTrackType TrackType` | `YamaEngine/Cinematics/SequencerSystem.cs` | 523 |
| `TrackType` | `EventTrack` | `override CinematicTrackType TrackType` | `YamaEngine/Cinematics/SequencerSystem.cs` | 791 |
| `TrackType` | `MaterialTrack` | `override CinematicTrackType TrackType` | `YamaEngine/Cinematics/SequencerSystem.cs` | 944 |
| `TrackType` | `SubSequenceTrack` | `override CinematicTrackType TrackType` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1032 |
| `Tracks` | `CinematicSequence` | `IReadOnlyList<CinematicTrack> Tracks` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1110 |
| `TryMapToLocalTime` | `CinematicSection` | `bool TryMapToLocalTime(float sequenceTime, out float localTime)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 492 |
| `UnregisterCamera` | `CinematicCameraSystem` | `bool UnregisterCamera(string name)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1199 |
| `UnregisterHandler` | `CinematicEventSystem` | `bool UnregisterHandler(string eventName, CinematicEventHandler handler)` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1645 |
| `Up` | `CinematicCameraState` | `Vector3 Up` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 119 |
| `Up` | `KeyframeCamera` | `Vector3 Up` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 435 |
| `Up` | `RailCamera` | `Vector3 Up` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 173 |
| `Update` | `CameraPostProcess` | `void Update(float deltaTime)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1147 |
| `Update` | `CameraShakeController` | `void Update(float deltaTime)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 832 |
| `Update` | `CinematicCameraSystem` | `void Update(float deltaTime)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1235 |
| `Update` | `KeyframeCamera` | `void Update(float deltaTime)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 550 |
| `Update` | `LensFlareEffect` | `void Update(float deltaTime)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1091 |
| `Update` | `RailCamera` | `void Update(float deltaTime)` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 258 |
| `UseLetterbox` | `CinematicDirector` | `bool UseLetterbox` | `YamaEngine/Cinematics/SequencerSystem.cs` | 1707 |
| `Value` | `CinematicKeyframe` | `T Value` | `YamaEngine/Cinematics/SequencerSystem.cs` | 136 |
| `VelocityThreshold` | `MotionBlurEffect` | `float VelocityThreshold` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 971 |
| `VerticalAmplitude` | `WalkBobShake` | `float VerticalAmplitude` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 655 |
| `VolumeChannel` | `AudioTrack` | `CinematicChannel<float> VolumeChannel` | `YamaEngine/Cinematics/SequencerSystem.cs` | 727 |
| `WalkBobShake` | `WalkBobShake` | `WalkBobShake()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 668 |
| `WorldPosition` | `AudioTrack` | `Vector3 WorldPosition` | `YamaEngine/Cinematics/SequencerSystem.cs` | 742 |
| `new` | `CameraTrack` | `readonly List<CameraCutPoint> CutPoints = new()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 663 |
| `new` | `CinematicEvent` | `readonly List<CinematicEvent> Events = new()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 805 |
| `new` | `CinematicTrack` | `readonly List<CinematicSection> Sections = new()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 538 |
| `new` | `MaterialTrack` | `readonly Dictionary<string, CinematicChannel<float>> ScalarChannels = new()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 950 |
| `new` | `MaterialTrack` | `readonly Dictionary<string, CinematicChannel<Vector3>> VectorChannels = new()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 953 |
| `new` | `MaterialTrack` | `readonly Dictionary<string, CinematicChannel<Vector4>> ColorChannels = new()` | `YamaEngine/Cinematics/SequencerSystem.cs` | 956 |
| `new` | `RailCamera` | `readonly List<Vector3> PathPoints = new()` | `YamaEngine/Cinematics/CinematicCameraController.cs` | 190 |
