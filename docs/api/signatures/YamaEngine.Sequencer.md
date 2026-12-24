# 签名倒排索引 · `YamaEngine.Sequencer`

> 764 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 764 |
| 不同成员名 | 592 |
| 涉及类型 | 70 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `ActivationFadeTime` | `ParticleSection` | `double ActivationFadeTime` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 714 |
| `ActiveCamera` | `CinemachineBrain` | `VirtualCamera? ActiveCamera` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1118 |
| `ActiveChildCamera` | `StateDrivenCamera` | `VirtualCamera? ActiveChildCamera` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 702 |
| `ActiveInstanceCount` | `SequenceAssetRegistry` | `int ActiveInstanceCount` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 855 |
| `AddBinding` | `Sequence` | `void AddBinding(SequencerBinding binding)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 734 |
| `AddCamera` | `CinemachineBrain` | `void AddCamera(VirtualCamera camera)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1150 |
| `AddColorKey` | `MaterialSection` | `void AddColorKey(double time, Vector4 color)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 587 |
| `AddCurve` | `CurveEditor` | `void AddCurve(SequenceCurve curve)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1017 |
| `AddDependency` | `SequenceAsset` | `void AddDependency(string assetPath)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 143 |
| `AddInteractionPoint` | `InteractiveSequence` | `void AddInteractionPoint(InteractionPoint point)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 727 |
| `AddKeyframe` | `CurveEditor` | `CurveKeyframe? AddKeyframe(SequenceCurve curve, double time, float value)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1083 |
| `AddKeyframe` | `SequenceCurve` | `CurveKeyframe AddKeyframe(double time, float value)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 288 |
| `AddKeyframe` | `SequenceCurve` | `CurveKeyframe AddKeyframe(CurveKeyframe keyframe)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 295 |
| `AddMarker` | `Sequence` | `void AddMarker(SequenceMarker marker)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 706 |
| `AddNoSkipPoint` | `SequenceDirector` | `void AddNoSkipPoint(double time)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 322 |
| `AddOption` | `SequenceBranch` | `void AddOption(BranchOption option)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 646 |
| `AddOption` | `SequenceBranch` | `void AddOption(string name, SequenceAsset? sequenceAsset, float weight = 1.0f)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 652 |
| `AddPositionKey` | `TransformSection` | `void AddPositionKey(double time, Vector3 value)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 63 |
| `AddRotationKey` | `TransformSection` | `void AddRotationKey(double time, Quaternion value)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 70 |
| `AddScalarKey` | `MaterialSection` | `void AddScalarKey(double time, float value)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 588 |
| `AddScaleKey` | `TransformSection` | `void AddScaleKey(double time, Vector3 value)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 77 |
| `AddSection` | `SequenceTrack` | `void AddSection(SequenceSection section)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 471 |
| `AddTags` | `GameplayTagSection` | `Action<object?, List<string>>? AddTags` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 778 |
| `AddTimedChoice` | `InteractiveSequence` | `void AddTimedChoice(double triggerTime, double timeout, List<string> choices, int defaultIndex = 0)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 734 |
| `AddTrack` | `Sequence` | `void AddTrack(SequenceTrack track)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 662 |
| `AddVectorKey` | `MaterialSection` | `void AddVectorKey(double time, Vector4 value)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 589 |
| `AlignSelectedValues` | `CurveEditor` | `void AlignSelectedValues()` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1152 |
| `Alignment` | `SubtitleSection` | `SubtitleAlignment Alignment` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 951 |
| `AllInstances` | `SequenceDirector` | `IReadOnlyList<SequenceInstance> AllInstances` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 144 |
| `AnimateFOV` | `CameraSection` | `bool AnimateFOV` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 314 |
| `Animation` | `SubtitleSection` | `SubtitleAnimation Animation` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 954 |
| `AnimationAsset` | `AnimationSection` | `object? AnimationAsset` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 144 |
| `AnimationDuration` | `SubtitleSection` | `double AnimationDuration` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 957 |
| `AnimationName` | `AnimationSection` | `string AnimationName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 147 |
| `AnimationSection` | `AnimationSection` | `AnimationSection()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 173 |
| `AnimationTrack` | `AnimationTrack` | `AnimationTrack()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 210 |
| `AnimationWeight` | `AnimationSection` | `float AnimationWeight` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 156 |
| `ApplyLoopMode` | `SequencerTime` | `static double ApplyLoopMode(double time, double duration, SequenceLoopMode loopMode)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 129 |
| `ApplyShot` | `CinematicShotSection` | `Action<CinematicShotSection, float>? ApplyShot` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 887 |
| `ApplyToOutputCamera` | `CinemachineBrain` | `Action<Vector3, Quaternion, float>? ApplyToOutputCamera` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1139 |
| `ApplyTransform` | `TransformSection` | `Action<object?, Vector3, Quaternion, Vector3>? ApplyTransform` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 44 |
| `ArriveTangent` | `CurveKeyframe` | `float ArriveTangent` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 145 |
| `Asset` | `SequencePreview` | `SequenceAsset? Asset` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 644 |
| `AssetId` | `SequenceAsset` | `Guid AssetId` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 32 |
| `AssetName` | `SequenceAsset` | `string AssetName` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 35 |
| `Assets` | `SequenceAssetRegistry` | `IReadOnlyCollection<SequenceAsset> Assets` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 754 |
| `AttenuationKeys` | `LightSection` | `List<(double time, float attenuation)> AttenuationKeys` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 651 |
| `AudioAssetPath` | `AudioSection` | `string AudioAssetPath` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 224 |
| `AudioEvent` | `AudioSection` | `object? AudioEvent` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 221 |
| `AudioSection` | `AudioSection` | `AudioSection()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 253 |
| `AudioTrack` | `AudioTrack` | `AudioTrack()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 292 |
| `Author` | `SequenceAsset` | `string Author` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 53 |
| `AutoExtendDuration` | `Sequence` | `bool AutoExtendDuration` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 633 |
| `AutoPlayQueue` | `SequenceDirector` | `bool AutoPlayQueue` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 111 |
| `Backward` | `SequencerController` | `void Backward(double deltaSeconds)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 995 |
| `Bake` | `CurveOperations` | `static SequenceCurve Bake(SequenceCurve source, double frameRate, double startTime, double endTime)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 885 |
| `BakeFrameRate` | `SequenceExportConfig` | `double BakeFrameRate` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 484 |
| `BakeToAnimation` | `SequenceExport` | `static List<Dictionary<string, object>> BakeToAnimation(` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 576 |
| `BaseInstance` | `InteractiveSequence` | `SequenceInstance? BaseInstance` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 699 |
| `BeginUserOverride` | `CinemachineBrain` | `void BeginUserOverride()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1176 |
| `BestCamera` | `ClearShotCamera` | `VirtualCamera? BestCamera` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 755 |
| `Binding` | `SequenceTrack` | `SequencerBinding? Binding` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 439 |
| `BindingOverrides` | `SequenceInstance` | `Dictionary<string, object> BindingOverrides` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 284 |
| `Bindings` | `Sequence` | `IReadOnlyList<SequencerBinding> Bindings` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 630 |
| `BindingsContext` | `SequenceInstance` | `object? BindingsContext` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 275 |
| `BlendInTime` | `AnimationSection` | `double BlendInTime` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 150 |
| `BlendOutTime` | `AnimationSection` | `double BlendOutTime` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 153 |
| `BlendStyle` | `VirtualCamera` | `CinemachineBlendStyle BlendStyle` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 179 |
| `BlendTime` | `VirtualCamera` | `double BlendTime` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 176 |
| `BlendWeight` | `SequenceSection` | `float BlendWeight` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 368 |
| `BottomRig` | `FreeLookCamera` | `FreeLookRig BottomRig` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 422 |
| `BoundObject` | `SequenceTrack` | `object? BoundObject` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 436 |
| `BoundObject` | `SequencerBinding` | `object? BoundObject` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 267 |
| `BoxSelect` | `CurveEditor` | `void BoxSelect(double startTime, float minValue, double endTime, float maxValue)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1065 |
| `BranchName` | `SequenceBranch` | `string BranchName` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 530 |
| `BranchType` | `SequenceBranch` | `BranchType BranchType` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 533 |
| `BumpVersion` | `SequenceAsset` | `void BumpVersion()` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 156 |
| `CalculateBlendWeights` | `TrackBlendingSystem` | `static void CalculateBlendWeights(List<SequenceSection> overlappingSections, double time)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1093 |
| `CalculateLength` | `CurveEvaluator` | `static float CalculateLength(SequenceCurve curve, double startTime, double endTime, int steps = 100)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 750 |
| `CameraName` | `CameraSection` | `string CameraName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 308 |
| `CameraNoise` | `CameraNoise` | `CameraNoise()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 956 |
| `CameraReference` | `CameraSection` | `object? CameraReference` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 305 |
| `CameraSection` | `CameraSection` | `CameraSection()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 334 |
| `CameraTrack` | `CameraTrack` | `CameraTrack()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 378 |
| `Cameras` | `CinemachineBrain` | `IReadOnlyList<VirtualCamera> Cameras` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1145 |
| `CanBlend` | `AnimationSection` | `override bool CanBlend` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 141 |
| `CanBlend` | `CameraSection` | `override bool CanBlend` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 302 |
| `CanBlend` | `CinematicShotSection` | `override bool CanBlend` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 848 |
| `CanBlend` | `LightSection` | `override bool CanBlend` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 642 |
| `CanBlend` | `MaterialSection` | `override bool CanBlend` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 540 |
| `CanBlend` | `SequenceSection` | `virtual bool CanBlend` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 365 |
| `CanBlend` | `TransformSection` | `override bool CanBlend` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 24 |
| `CandidateCameras` | `ClearShotCamera` | `List<VirtualCamera> CandidateCameras` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 749 |
| `Category` | `SequenceTemplate` | `string Category` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 180 |
| `Channel` | `ImpulseListener` | `string Channel` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1033 |
| `ChoiceIndex` | `InteractionChoice` | `int ChoiceIndex` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 965 |
| `Choices` | `InteractionPoint` | `List<InteractionChoice> Choices` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 919 |
| `CinemachineBrain` | `CinemachineBrain` | `CinemachineBrain()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1147 |
| `CinematicShotSection` | `CinematicShotSection` | `CinematicShotSection()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 889 |
| `CinematicShotTrack` | `CinematicShotTrack` | `CinematicShotTrack()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 906 |
| `Clamp` | `PlayRange` | `double Clamp(double time)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 201 |
| `ClampTime` | `SequencerTime` | `static double ClampTime(double time, double duration)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 123 |
| `Clear` | `SequenceQueue` | `void Clear()` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 478 |
| `ClearShotCamera` | `ClearShotCamera` | `ClearShotCamera()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 769 |
| `ClearShotCamera` | `ClearShotCamera` | `ClearShotCamera(string name, int priority = 10) : base(name, priority)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 770 |
| `Clone` | `CurveOperations` | `static SequenceCurve Clone(SequenceCurve source)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 776 |
| `Color` | `SequenceCurve` | `uint Color` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 245 |
| `Color` | `SequenceMarker` | `uint Color` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 232 |
| `Color` | `SequenceSection` | `uint Color` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 377 |
| `Color` | `SequenceTrack` | `uint Color` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 454 |
| `ColorKeys` | `LightSection` | `List<(double time, Vector3 color)> ColorKeys` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 645 |
| `ColorKeys` | `MaterialSection` | `List<(double time, Vector4 color)> ColorKeys` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 543 |
| `ColorParamName` | `MaterialSection` | `string ColorParamName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 552 |
| `CompareTo` | `CurveKeyframe` | `int CompareTo(CurveKeyframe? other)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 164 |
| `ComposeMode` | `GroupCamera` | `GroupComposeMode ComposeMode` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 495 |
| `ComputeAutoTangent` | `CurveKeyframe` | `void ComputeAutoTangent(CurveKeyframe? prev, CurveKeyframe? next)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 171 |
| `Condition` | `BranchOption` | `Func<object?, bool>? Condition` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 679 |
| `Contains` | `PlayRange` | `bool Contains(double time)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 208 |
| `ContainsTime` | `SequenceSection` | `bool ContainsTime(double time)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 380 |
| `Controller` | `SequenceInstance` | `SequencerController? Controller` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 272 |
| `ConvertFrameRate` | `SequencerTime` | `static double ConvertFrameRate(int sourceFrame, double sourceRate, double targetRate)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 115 |
| `Count` | `SequenceQueue` | `int Count` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 391 |
| `CreateInstance` | `SequenceAssetRegistry` | `SequenceInstance? CreateInstance(SequenceAsset asset, object? context = null)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 809 |
| `CreateInstanceFromTemplate` | `SequenceAssetRegistry` | `SequenceInstance? CreateInstanceFromTemplate(` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 822 |
| `CreateSequenceFunc` | `SequenceTemplate` | `Func<Dictionary<string, object>, Sequence>? CreateSequenceFunc` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 186 |
| `CreatedTime` | `SequenceAsset` | `DateTime CreatedTime` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 47 |
| `CrossFadeDuration` | `QueueEntry` | `double CrossFadeDuration` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 513 |
| `CrossFadeDuration` | `SequenceDirector` | `double CrossFadeDuration` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 108 |
| `CurrentAlpha` | `SubtitleSection` | `float CurrentAlpha` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 960 |
| `CurrentFOV` | `VirtualCamera` | `float CurrentFOV` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 194 |
| `CurrentFrame` | `Sequence` | `int CurrentFrame` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 603 |
| `CurrentInstance` | `SequenceDirector` | `SequenceInstance? CurrentInstance` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 96 |
| `CurrentInteraction` | `InteractiveSequence` | `InteractionPoint? CurrentInteraction` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 711 |
| `CurrentOpacity` | `VisibilitySection` | `float CurrentOpacity` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 477 |
| `CurrentPosition` | `VirtualCamera` | `Vector3 CurrentPosition` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 188 |
| `CurrentPositionOffset` | `ImpulseListener` | `Vector3 CurrentPositionOffset` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1048 |
| `CurrentRotation` | `VirtualCamera` | `Quaternion CurrentRotation` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 191 |
| `CurrentRotationOffset` | `ImpulseListener` | `Quaternion CurrentRotationOffset` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1049 |
| `CurrentState` | `SequenceDirector` | `SequenceState CurrentState` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 93 |
| `CurrentState` | `StateDrivenCamera` | `string CurrentState` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 693 |
| `CurrentTime` | `Sequence` | `double CurrentTime` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 600 |
| `CurrentVolume` | `AudioSection` | `float CurrentVolume` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 242 |
| `CurveKeyframe` | `CurveKeyframe` | `CurveKeyframe()` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 104 |
| `CurveKeyframe` | `CurveKeyframe` | `CurveKeyframe(double time, float value)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 106 |
| `CurveKeyframe` | `CurveKeyframe` | `CurveKeyframe(double time, float value, Vector2 tangentIn, Vector2 tangentOut)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 112 |
| `CurveKeyframe` | `CurveKeyframe` | `CurveKeyframe(float time, float value, YamaEngine.DataSystem.CurveInterpMode mode)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 147 |
| `CurveKeyframe` | `CurveKeyframe` | `CurveKeyframe(double time, float value, YamaEngine.DataSystem.CurveInterpMode mode,` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 154 |
| `Curves` | `CurveEditor` | `IReadOnlyList<SequenceCurve> Curves` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 989 |
| `CustomBlendCurve` | `VirtualCamera` | `Func<float, float>? CustomBlendCurve` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 182 |
| `CustomCurve` | `CinemachineBlend` | `Func<float, float>? CustomCurve` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 92 |
| `CustomInterpolation` | `SequenceCurve` | `Func<CurveKeyframe, CurveKeyframe, float, float>? CustomInterpolation` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 254 |
| `Damping` | `CameraShake` | `float Damping` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 844 |
| `Damping` | `FreeLookRig` | `float Damping` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 469 |
| `Damping` | `GroupCamera` | `float Damping` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 504 |
| `DeadZoneAngle` | `LookAtCamera` | `float DeadZoneAngle` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 356 |
| `DeadZoneRadius` | `FollowCamera` | `float DeadZoneRadius` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 277 |
| `DefaultCamera` | `StateDrivenCamera` | `VirtualCamera? DefaultCamera` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 696 |
| `DefaultChoiceIndex` | `InteractionPoint` | `int DefaultChoiceIndex` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 916 |
| `DefaultChoiceIndex` | `InteractiveSequence` | `int DefaultChoiceIndex` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 708 |
| `DefaultOptionIndex` | `SequenceBranch` | `int DefaultOptionIndex` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 539 |
| `DefaultValue` | `TemplateParameter` | `object DefaultValue` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 230 |
| `DeleteSelectedKeyframes` | `CurveEditor` | `int DeleteSelectedKeyframes()` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1090 |
| `Dependencies` | `SequenceAsset` | `List<string> Dependencies` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 74 |
| `Dequeue` | `SequenceQueue` | `SequenceInstance? Dequeue()` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 443 |
| `DequeueWhere` | `SequenceQueue` | `SequenceInstance? DequeueWhere(Predicate<QueueEntry> predicate)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 461 |
| `Description` | `BranchOption` | `string Description` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 670 |
| `Description` | `InteractionChoice` | `string Description` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 968 |
| `Description` | `SequenceAsset` | `string Description` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 56 |
| `Description` | `SequenceTemplate` | `string Description` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 177 |
| `Description` | `TemplateParameter` | `string Description` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 239 |
| `DeselectAll` | `CurveEditor` | `void DeselectAll()` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1059 |
| `DeselectKeyframe` | `CurveEditor` | `void DeselectKeyframe(Guid keyframeId)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1038 |
| `Destroy` | `SequenceInstance` | `void Destroy()` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 388 |
| `DestroyInstance` | `SequenceAssetRegistry` | `bool DestroyInstance(Guid instanceId)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 843 |
| `Differentiate` | `CurveEvaluator` | `static float Differentiate(SequenceCurve curve, double time, double delta = 0.001)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 742 |
| `Displacement` | `GroupCamera` | `Vector3 Displacement` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 501 |
| `DisplayName` | `TemplateParameter` | `string DisplayName` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 224 |
| `DistributeSelectedKeyframes` | `CurveEditor` | `void DistributeSelectedKeyframes()` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1128 |
| `DollyDistance` | `CinematicShotSection` | `float DollyDistance` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 860 |
| `DragSelectedKeyframes` | `CurveEditor` | `void DragSelectedKeyframes(double deltaTime, float deltaValue)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1109 |
| `Duration` | `CameraShake` | `float Duration` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 850 |
| `Duration` | `CinemachineBlend` | `double Duration` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 86 |
| `Duration` | `PlayRange` | `double Duration` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 180 |
| `Duration` | `Sequence` | `double Duration` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 591 |
| `Duration` | `SequenceSection` | `double Duration` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 356 |
| `ElapsedTime` | `CameraShake` | `float ElapsedTime` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 853 |
| `EmitOnEnter` | `ParticleSection` | `bool EmitOnEnter` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 717 |
| `EmitParticles` | `ParticleSection` | `Action<object?, Dictionary<string, float>>? EmitParticles` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 723 |
| `EndBehavior` | `PathCamera` | `PathEndBehavior EndBehavior` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 567 |
| `EndTime` | `PlayRange` | `double EndTime` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 168 |
| `EndTime` | `SequenceExportConfig` | `double EndTime` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 478 |
| `EndTime` | `SequenceSection` | `double EndTime` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 353 |
| `EndUserOverride` | `CinemachineBrain` | `void EndUserOverride()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1185 |
| `EngineVersion` | `SequenceAsset` | `string EngineVersion` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 44 |
| `Enqueue` | `SequenceDirector` | `void Enqueue(SequenceInstance instance, double crossFade = -1)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 175 |
| `Enqueue` | `SequenceQueue` | `void Enqueue(SequenceInstance instance, double crossFadeDuration = 0.5, int priority = 0)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 411 |
| `EnqueuedAt` | `QueueEntry` | `DateTime EnqueuedAt` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 515 |
| `Evaluate` | `AnimationSection` | `override void Evaluate(double globalTime, object? context)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 175 |
| `Evaluate` | `AudioSection` | `override void Evaluate(double globalTime, object? context)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 255 |
| `Evaluate` | `CameraNoise` | `(Vector3 position, Quaternion rotation) Evaluate(float deltaTime)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 959 |
| `Evaluate` | `CameraSection` | `override void Evaluate(double globalTime, object? context)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 336 |
| `Evaluate` | `CameraShake` | `(Vector3 position, Quaternion rotation) Evaluate(float deltaTime)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 875 |
| `Evaluate` | `CinematicShotSection` | `override void Evaluate(double globalTime, object? context)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 891 |
| `Evaluate` | `EventSection` | `override void Evaluate(double globalTime, object? context)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 414 |
| `Evaluate` | `GameplayTagSection` | `override void Evaluate(double globalTime, object? context)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 785 |
| `Evaluate` | `LightSection` | `override void Evaluate(double globalTime, object? context)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 670 |
| `Evaluate` | `MasterTrack` | `override void Evaluate(double time, object? context)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1074 |
| `Evaluate` | `MaterialSection` | `override void Evaluate(double globalTime, object? context)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 571 |
| `Evaluate` | `ParticleSection` | `override void Evaluate(double globalTime, object? context)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 733 |
| `Evaluate` | `Sequence` | `void Evaluate(double time, object? context)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 752 |
| `Evaluate` | `SequenceBranch` | `int Evaluate(object? context)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 556 |
| `Evaluate` | `SequenceCurve` | `float Evaluate(double time)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 356 |
| `Evaluate` | `SequenceSection` | `abstract void Evaluate(double globalTime, object? context)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 404 |
| `Evaluate` | `SequenceTrack` | `virtual void Evaluate(double time, object? context)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 540 |
| `Evaluate` | `SubtitleSection` | `override void Evaluate(double globalTime, object? context)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 973 |
| `Evaluate` | `TransformSection` | `override void Evaluate(double globalTime, object? context)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 48 |
| `Evaluate` | `VisibilitySection` | `override void Evaluate(double globalTime, object? context)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 487 |
| `EvaluateCondition` | `SequenceBranch` | `Func<object?, int>? EvaluateCondition` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 542 |
| `EvaluateWithBlending` | `SequenceTrack` | `virtual void EvaluateWithBlending(List<SequenceSection> sections, double time, object? context)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 559 |
| `EvaluatedPosition` | `TransformSection` | `Vector3 EvaluatedPosition` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 39 |
| `EvaluatedRotation` | `TransformSection` | `Quaternion EvaluatedRotation` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 40 |
| `EvaluatedScale` | `TransformSection` | `Vector3 EvaluatedScale` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 41 |
| `EvaluationContext` | `SequencerController` | `object? EvaluationContext` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 875 |
| `EventName` | `EventSection` | `string EventName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 389 |
| `EventParams` | `EventSection` | `Dictionary<string, object> EventParams` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 392 |
| `EventSection` | `EventSection` | `EventSection()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 412 |
| `EventTrack` | `EventTrack` | `EventTrack()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 457 |
| `ExportBinary` | `SequenceCurve` | `byte[] ExportBinary()` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 649 |
| `ExportCSV` | `SequenceCurve` | `string ExportCSV()` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 558 |
| `ExportJSON` | `SequenceCurve` | `string ExportJSON()` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 593 |
| `ExportTimelineCSV` | `SequenceExport` | `static string ExportTimelineCSV(Sequence sequence)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 611 |
| `ExportToJSON` | `SequenceExport` | `static string ExportToJSON(Sequence sequence)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 499 |
| `FadeInDuration` | `AudioSection` | `double FadeInDuration` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 233 |
| `FadeInTime` | `VisibilitySection` | `double FadeInTime` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 471 |
| `FadeOutDuration` | `AudioSection` | `double FadeOutDuration` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 236 |
| `FadeOutTime` | `VisibilitySection` | `double FadeOutTime` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 474 |
| `FallbackCamera` | `CinemachineBrain` | `VirtualCamera? FallbackCamera` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1121 |
| `FieldOfView` | `CameraSection` | `float FieldOfView` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 311 |
| `FilePath` | `SequenceAsset` | `string FilePath` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 38 |
| `FindAsset` | `SequenceAssetRegistry` | `SequenceAsset? FindAsset(Guid assetId)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 782 |
| `FindAssetByName` | `SequenceAssetRegistry` | `SequenceAsset? FindAssetByName(string name)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 788 |
| `FindKeyframeAt` | `SequenceCurve` | `CurveKeyframe? FindKeyframeAt(double time, double epsilon = 0.001)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 330 |
| `FindTemplate` | `SequenceAssetRegistry` | `SequenceTemplate? FindTemplate(string templateName)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 803 |
| `FindTrackByName` | `Sequence` | `SequenceTrack? FindTrackByName(string name)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 694 |
| `FitViewToContent` | `CurveEditor` | `void FitViewToContent()` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1225 |
| `FixedRotation` | `PathCamera` | `Quaternion FixedRotation` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 564 |
| `FollowCamera` | `FollowCamera` | `FollowCamera()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 300 |
| `FollowCamera` | `FollowCamera` | `FollowCamera(string name, int priority = 10) : base(name, priority)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 301 |
| `FollowOffset` | `CinematicShotSection` | `Vector3 FollowOffset` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 869 |
| `FollowOffset` | `FollowCamera` | `Vector3 FollowOffset` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 268 |
| `FollowTarget` | `VirtualCamera` | `object? FollowTarget` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 206 |
| `FontName` | `SubtitleSection` | `string FontName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 945 |
| `FontSize` | `SubtitleSection` | `float FontSize` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 948 |
| `Format` | `SequenceExportConfig` | `SequenceExportFormat Format` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 457 |
| `Forward` | `SequencerController` | `void Forward(double deltaSeconds)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 987 |
| `FovKeys` | `CameraSection` | `List<(double time, float fov)> FovKeys` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 317 |
| `FrameRate` | `Sequence` | `double FrameRate` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 594 |
| `FrameRate` | `SequenceExportConfig` | `double FrameRate` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 469 |
| `FrameSize` | `GroupCamera` | `float FrameSize` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 498 |
| `FrameToTime` | `SequencerTime` | `static double FrameToTime(int frame, double frameRate)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 79 |
| `FreeLookCamera` | `FreeLookCamera` | `FreeLookCamera()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 439 |
| `FreeLookCamera` | `FreeLookCamera` | `FreeLookCamera(string name, int priority = 10) : base(name, priority)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 440 |
| `Frequency` | `CameraNoise` | `float Frequency` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 945 |
| `Frequency` | `CameraShake` | `float Frequency` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 835 |
| `FrequencyMultiplier` | `NoiseLayer` | `float FrequencyMultiplier` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1020 |
| `Gain` | `ImpulseListener` | `float Gain` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1039 |
| `GameplayTagSection` | `GameplayTagSection` | `GameplayTagSection()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 783 |
| `GameplayTagTrack` | `GameplayTagTrack` | `GameplayTagTrack()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 813 |
| `GenerateThumbnail` | `SequencePreview` | `byte[]? GenerateThumbnail()` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 669 |
| `GenerateThumbnailFunc` | `SequencePreview` | `Func<Sequence, double, int, int, byte[]?>? GenerateThumbnailFunc` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 666 |
| `GenerateTimelineStrip` | `SequencePreview` | `List<byte[]?> GenerateTimelineStrip(int frameCount)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 705 |
| `GetActiveSections` | `SequenceTrack` | `List<SequenceSection> GetActiveSections(double time)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 507 |
| `GetBlendWeight` | `CinemachineBlend` | `float GetBlendWeight()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 104 |
| `GetLocalTime` | `SequenceSection` | `double GetLocalTime(double globalTime)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 386 |
| `GetMarkersAtTime` | `Sequence` | `List<SequenceMarker> GetMarkersAtTime(double time, double epsilon = 0.01)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 720 |
| `GetPreviewTime` | `SequencePreview` | `double GetPreviewTime()` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 699 |
| `GetRigPosition` | `FreeLookRig` | `Vector3 GetRigPosition(object? target, float horizontalAngle, Vector3 orbitAxis)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 471 |
| `GetSubFrame` | `SequencerTime` | `static double GetSubFrame(double time, double frameRate)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 107 |
| `GetTargetPosition` | `GroupCamera` | `Func<object?, Vector3>? GetTargetPosition` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 507 |
| `GetTimeRange` | `SequenceTrack` | `(double startTime, double endTime) GetTimeRange()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 523 |
| `GetTimeScale` | `MasterTrack` | `float GetTimeScale(double time)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1051 |
| `GlobalSpeedMultiplier` | `MasterTrack` | `float GlobalSpeedMultiplier` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1037 |
| `GridSpacing` | `CurveEditor` | `double GridSpacing` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1012 |
| `GroupCamera` | `GroupCamera` | `GroupCamera()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 509 |
| `GroupCamera` | `GroupCamera` | `GroupCamera(string name, int priority = 10) : base(name, priority)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 510 |
| `HandheldIntensity` | `CinematicShotSection` | `float HandheldIntensity` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 878 |
| `HardLimitDistance` | `FollowCamera` | `float HardLimitDistance` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 280 |
| `HasPlaybackRange` | `MasterTrack` | `bool HasPlaybackRange` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1046 |
| `Height` | `FreeLookRig` | `float Height` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 466 |
| `HideSubtitle` | `SubtitleSection` | `Action? HideSubtitle` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 966 |
| `HorizontalAngle` | `FreeLookCamera` | `float HorizontalAngle` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 431 |
| `HorizontalSpeed` | `FreeLookCamera` | `float HorizontalSpeed` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 437 |
| `Icon` | `InteractionChoice` | `string Icon` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 971 |
| `Id` | `CurveKeyframe` | `Guid Id` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 78 |
| `Id` | `InteractionPoint` | `Guid Id` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 904 |
| `Id` | `Sequence` | `Guid Id` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 585 |
| `Id` | `SequenceMarker` | `Guid Id` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 223 |
| `Id` | `SequenceSection` | `Guid Id` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 344 |
| `Id` | `SequenceTrack` | `Guid Id` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 427 |
| `Id` | `VirtualCamera` | `Guid Id` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 164 |
| `ImportBinary` | `SequenceCurve` | `void ImportBinary(byte[] data)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 675 |
| `ImportCSV` | `SequenceCurve` | `void ImportCSV(string csv)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 570 |
| `ImportFromJSON` | `SequenceExport` | `static Sequence? ImportFromJSON(string json)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 560 |
| `ImportJSON` | `SequenceCurve` | `void ImportJSON(string json)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 611 |
| `ImpulseListener` | `CinemachineBrain` | `ImpulseListener ImpulseListener` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1124 |
| `IncludeAudio` | `SequenceExportConfig` | `bool IncludeAudio` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 481 |
| `Initialize` | `SequenceInstance` | `void Initialize()` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 342 |
| `Instance` | `QueueEntry` | `SequenceInstance Instance` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 512 |
| `InstanceId` | `SequenceInstance` | `Guid InstanceId` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 263 |
| `InstanceName` | `SequenceInstance` | `string InstanceName` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 281 |
| `Instances` | `SequenceAssetRegistry` | `IReadOnlyCollection<SequenceInstance> Instances` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 760 |
| `Instantiate` | `SequenceTemplate` | `Sequence? Instantiate(Dictionary<string, object>? paramValues = null)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 200 |
| `InstantiateFromAsset` | `SequenceInstance` | `bool InstantiateFromAsset(SequenceAsset asset, object? context = null)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 295 |
| `Integrate` | `CurveEvaluator` | `static float Integrate(SequenceCurve curve, double startTime, double endTime, int steps = 100)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 725 |
| `Intensity` | `CameraShake` | `float Intensity` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 832 |
| `IntensityKeys` | `LightSection` | `List<(double time, float intensity)> IntensityKeys` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 648 |
| `InteractionPoints` | `InteractiveSequence` | `List<InteractionPoint> InteractionPoints` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 702 |
| `InteractionType` | `InteractionPoint` | `InteractionType InteractionType` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 910 |
| `InteractiveSequence` | `InteractiveSequence` | `InteractiveSequence()` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 722 |
| `InterpMode` | `CurveKeyframe` | `YamaEngine.DataSystem.CurveInterpMode InterpMode` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 123 |
| `InterpolationMode` | `CurveKeyframe` | `CurveInterpolationMode InterpolationMode` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 93 |
| `Interrupt` | `SequenceDirector` | `void Interrupt(string reason = "combat")` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 272 |
| `InterruptPolicy` | `SequenceDirector` | `InterruptResumePolicy InterruptPolicy` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 105 |
| `IsActive` | `CameraShake` | `bool IsActive` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 856 |
| `IsActive` | `VirtualCamera` | `bool IsActive` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 173 |
| `IsAdd` | `GameplayTagSection` | `bool IsAdd` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 775 |
| `IsAvailable` | `InteractionChoice` | `Func<object?, bool>? IsAvailable` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 974 |
| `IsComplete` | `CinemachineBlend` | `bool IsComplete` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 101 |
| `IsCompleted` | `InteractionPoint` | `bool IsCompleted` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 931 |
| `IsDirty` | `SequenceAsset` | `bool IsDirty` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 71 |
| `IsEmpty` | `SequenceCurve` | `bool IsEmpty` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 266 |
| `IsEmpty` | `SequenceQueue` | `bool IsEmpty` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 394 |
| `IsEnabled` | `ImpulseListener` | `bool IsEnabled` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1036 |
| `IsEnabled` | `PlayRange` | `bool IsEnabled` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 177 |
| `IsEnabled` | `SequenceSection` | `bool IsEnabled` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 371 |
| `IsLocked` | `SequenceSection` | `bool IsLocked` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 374 |
| `IsLocked` | `SequenceTrack` | `bool IsLocked` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 445 |
| `IsLooping` | `SequenceSection` | `bool IsLooping` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 362 |
| `IsMuted` | `SequenceTrack` | `bool IsMuted` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 448 |
| `IsPreviewPlaying` | `SequencePreview` | `bool IsPreviewPlaying` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 662 |
| `IsResolved` | `SequencerBinding` | `bool IsResolved` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 282 |
| `IsSelected` | `CurveKeyframe` | `bool IsSelected` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 102 |
| `IsTangentBroken` | `CurveKeyframe` | `bool IsTangentBroken` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 99 |
| `IsTimedOut` | `InteractionPoint` | `bool IsTimedOut` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 937 |
| `IsTriggered` | `InteractionPoint` | `bool IsTriggered` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 928 |
| `IsUserOverride` | `CinemachineBrain` | `bool IsUserOverride` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1127 |
| `IsVisible` | `SequenceTrack` | `bool IsVisible` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 442 |
| `JumpTo` | `SequencerController` | `void JumpTo(double time)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 958 |
| `JumpToEnd` | `SequencerController` | `void JumpToEnd()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 981 |
| `JumpToFrame` | `SequencerController` | `void JumpToFrame(int frame)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 967 |
| `JumpToStart` | `SequencerController` | `void JumpToStart()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 975 |
| `KeyframeCount` | `SequenceCurve` | `int KeyframeCount` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 263 |
| `Keyframes` | `SequenceCurve` | `IReadOnlyList<CurveKeyframe> Keyframes` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 260 |
| `Layers` | `CameraNoise` | `List<NoiseLayer> Layers` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 948 |
| `LeaveTangent` | `CurveKeyframe` | `float LeaveTangent` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 142 |
| `LightSection` | `LightSection` | `LightSection()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 668 |
| `LightTrack` | `LightTrack` | `LightTrack()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 694 |
| `LookAtCamera` | `LookAtCamera` | `LookAtCamera()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 361 |
| `LookAtCamera` | `LookAtCamera` | `LookAtCamera(string name, int priority = 10) : base(name, priority)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 362 |
| `LookAtOffset` | `LookAtCamera` | `Vector3 LookAtOffset` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 347 |
| `LookAtTarget` | `VirtualCamera` | `object? LookAtTarget` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 209 |
| `LookaheadSmoothing` | `FollowCamera` | `float LookaheadSmoothing` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 292 |
| `LookaheadTime` | `FollowCamera` | `float LookaheadTime` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 289 |
| `LoopAudio` | `AudioSection` | `bool LoopAudio` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 239 |
| `LoopCurve` | `CurveOperations` | `static void LoopCurve(SequenceCurve curve, int times)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 860 |
| `LoopEndTime` | `PlayRange` | `double LoopEndTime` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 174 |
| `LoopMode` | `Sequence` | `SequenceLoopMode LoopMode` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 609 |
| `LoopMode` | `SequencerController` | `SequenceLoopMode LoopMode` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 867 |
| `LoopStartTime` | `PlayRange` | `double LoopStartTime` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 171 |
| `LowQualityScale` | `SequencePreview` | `float LowQualityScale` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 656 |
| `MaintainLookAt` | `LookAtCamera` | `bool MaintainLookAt` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 353 |
| `MakeChoice` | `InteractiveSequence` | `void MakeChoice(int choiceIndex)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 820 |
| `MarkDirty` | `SequenceAsset` | `void MarkDirty()` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 129 |
| `MarkSaved` | `SequenceAsset` | `void MarkSaved()` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 136 |
| `MarkerType` | `SequenceMarker` | `SequenceMarkerType MarkerType` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 235 |
| `Markers` | `Sequence` | `IReadOnlyList<SequenceMarker> Markers` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 624 |
| `MasterTrack` | `MasterTrack` | `MasterTrack()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1048 |
| `MaterialSection` | `MaterialSection` | `MaterialSection()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 569 |
| `MaterialTrack` | `MaterialTrack` | `MaterialTrack()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 632 |
| `MaxCapacity` | `SequenceQueue` | `int MaxCapacity` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 397 |
| `MaxConcurrentInstances` | `SequenceDirector` | `int MaxConcurrentInstances` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 114 |
| `MaxValue` | `TemplateParameter` | `double MaxValue` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 236 |
| `Metadata` | `SequenceAsset` | `Dictionary<string, object> Metadata` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 65 |
| `MiddleRig` | `FreeLookCamera` | `FreeLookRig MiddleRig` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 419 |
| `MinValue` | `TemplateParameter` | `double MinValue` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 233 |
| `MirrorHorizontal` | `CurveOperations` | `static void MirrorHorizontal(SequenceCurve curve)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 800 |
| `MirrorVertical` | `CurveOperations` | `static void MirrorVertical(SequenceCurve curve)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 811 |
| `ModifiedTime` | `SequenceAsset` | `DateTime ModifiedTime` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 50 |
| `Name` | `BranchOption` | `string Name` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 667 |
| `Name` | `CameraShake` | `string Name` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 829 |
| `Name` | `InteractiveSequence` | `string Name` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 696 |
| `Name` | `Sequence` | `string Name` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 588 |
| `Name` | `SequenceCurve` | `string Name` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 242 |
| `Name` | `SequenceDirector` | `string Name` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 90 |
| `Name` | `SequenceMarker` | `string Name` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 226 |
| `Name` | `SequenceSection` | `string Name` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 347 |
| `Name` | `SequenceTrack` | `string Name` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 430 |
| `Name` | `TemplateParameter` | `string Name` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 221 |
| `Name` | `VirtualCamera` | `string Name` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 167 |
| `Noise` | `VirtualCamera` | `CameraNoise? Noise` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 200 |
| `NoiseType` | `CameraNoise` | `CameraNoiseType NoiseType` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 936 |
| `ObjectName` | `SequencerBinding` | `string ObjectName` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 270 |
| `Offset` | `CurveOperations` | `static void Offset(SequenceCurve curve, double timeOffset = 0, float valueOffset = 0)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 850 |
| `OnAssetRegistered` | `SequenceAssetRegistry` | `event Action<SequenceAsset>? OnAssetRegistered` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 748 |
| `OnAssetUnregistered` | `SequenceAssetRegistry` | `event Action<SequenceAsset>? OnAssetUnregistered` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 751 |
| `OnBeginPlay` | `SequenceTrack` | `virtual void OnBeginPlay()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 568 |
| `OnBranchSelected` | `SequenceBranch` | `event Action<int>? OnBranchSelected` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 545 |
| `OnCameraSwitch` | `CinemachineBrain` | `event Action<VirtualCamera?, VirtualCamera?>? OnCameraSwitch` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1142 |
| `OnComplete` | `SequenceExportConfig` | `Action<bool, string>? OnComplete` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 490 |
| `OnCompleted` | `Sequence` | `event Action? OnCompleted` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 642 |
| `OnDequeued` | `SequenceQueue` | `event Action<SequenceInstance>? OnDequeued` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 406 |
| `OnEnqueued` | `SequenceQueue` | `event Action<SequenceInstance>? OnEnqueued` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 403 |
| `OnEnter` | `AudioSection` | `override void OnEnter()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 275 |
| `OnEnter` | `CameraSection` | `override void OnEnter()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 349 |
| `OnEnter` | `EventSection` | `override void OnEnter()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 440 |
| `OnEnter` | `GameplayTagSection` | `override void OnEnter()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 790 |
| `OnEnter` | `ParticleSection` | `override void OnEnter()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 744 |
| `OnEnter` | `SequenceSection` | `virtual void OnEnter()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 407 |
| `OnEnter` | `SubtitleSection` | `override void OnEnter()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1006 |
| `OnEnter` | `VisibilitySection` | `override void OnEnter()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 513 |
| `OnExit` | `AnimationSection` | `override void OnExit()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 199 |
| `OnExit` | `AudioSection` | `override void OnExit()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 282 |
| `OnExit` | `EventSection` | `override void OnExit()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 446 |
| `OnExit` | `GameplayTagSection` | `override void OnExit()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 799 |
| `OnExit` | `ParticleSection` | `override void OnExit()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 750 |
| `OnExit` | `SequenceSection` | `virtual void OnExit()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 410 |
| `OnExit` | `SubtitleSection` | `override void OnExit()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1011 |
| `OnExit` | `VisibilitySection` | `override void OnExit()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 519 |
| `OnInteractionCompleted` | `InteractiveSequence` | `event Action<InteractionPoint, int>? OnInteractionCompleted` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 717 |
| `OnInteractionStarted` | `InteractiveSequence` | `event Action<InteractionPoint>? OnInteractionStarted` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 714 |
| `OnInteractionTimeout` | `InteractiveSequence` | `event Action<InteractionPoint>? OnInteractionTimeout` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 720 |
| `OnMarkerTriggered` | `Sequence` | `event Action<SequenceMarker>? OnMarkerTriggered` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 645 |
| `OnPlaybackCompleted` | `SequenceInstance` | `event Action? OnPlaybackCompleted` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 290 |
| `OnPlaybackStateChanged` | `Sequence` | `event Action<SequencePlaybackState, SequencePlaybackState>? OnPlaybackStateChanged` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 639 |
| `OnPlaybackStateChanged` | `SequencerController` | `event Action<SequencePlaybackState>? OnPlaybackStateChanged` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 878 |
| `OnPlayerChoiceRequested` | `SequenceBranch` | `event Action<List<BranchOption>>? OnPlayerChoiceRequested` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 548 |
| `OnProgress` | `SequenceExportConfig` | `Action<float>? OnProgress` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 487 |
| `OnQueueChanged` | `SequenceQueue` | `event Action? OnQueueChanged` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 400 |
| `OnSequenceCompleted` | `SequenceDirector` | `event Action<SequenceInstance>? OnSequenceCompleted` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 123 |
| `OnSequenceInterrupted` | `SequenceDirector` | `event Action<SequenceInstance>? OnSequenceInterrupted` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 129 |
| `OnSequenceSkipped` | `SequenceDirector` | `event Action<SequenceInstance>? OnSequenceSkipped` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 126 |
| `OnSequenceStarted` | `SequenceDirector` | `event Action<SequenceInstance>? OnSequenceStarted` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 120 |
| `OnStateChanged` | `SequenceDirector` | `event Action<SequenceState, SequenceState>? OnStateChanged` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 117 |
| `OnStateChanged` | `SequenceInstance` | `event Action<SequenceInstanceState, SequenceInstanceState>? OnStateChanged` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 287 |
| `OnStateChanged` | `StateDrivenCamera` | `Action<string>? OnStateChanged` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 699 |
| `OnStop` | `SequenceTrack` | `virtual void OnStop()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 571 |
| `OnTick` | `SequenceSection` | `virtual void OnTick(double localTime)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 413 |
| `OnTimeChanged` | `Sequence` | `event Action<double>? OnTimeChanged` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 636 |
| `OnTimeUpdated` | `SequencerController` | `event Action<double>? OnTimeUpdated` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 881 |
| `OnTrigger` | `EventSection` | `Action<string, Dictionary<string, object>>? OnTrigger` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 410 |
| `OnTrigger` | `SequenceMarker` | `Action<SequenceMarker>? OnTrigger` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 241 |
| `OneShot` | `EventSection` | `bool OneShot` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 398 |
| `Options` | `SequenceBranch` | `List<BranchOption> Options` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 536 |
| `OrbitAxis` | `FreeLookCamera` | `Vector3 OrbitAxis` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 425 |
| `OrbitRadius` | `CinematicShotSection` | `float OrbitRadius` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 872 |
| `OrbitSpeed` | `CinematicShotSection` | `float OrbitSpeed` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 875 |
| `OrientMode` | `PathCamera` | `int OrientMode` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 561 |
| `OutputCamera` | `VirtualCamera` | `object? OutputCamera` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 197 |
| `OutputPath` | `SequenceExportConfig` | `string OutputPath` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 460 |
| `OverrideExisting` | `AnimationSection` | `bool OverrideExisting` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 159 |
| `OwnerSequence` | `SequenceTrack` | `Sequence? OwnerSequence` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 457 |
| `OwnerTrack` | `SequenceSection` | `SequenceTrack? OwnerTrack` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 359 |
| `PanAngle` | `CinematicShotSection` | `float PanAngle` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 863 |
| `PanView` | `CurveEditor` | `void PanView(Vector2 delta)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1219 |
| `ParameterOverrides` | `ParticleSection` | `Dictionary<string, float> ParameterOverrides` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 711 |
| `Parameters` | `SequenceTemplate` | `List<TemplateParameter> Parameters` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 183 |
| `ParticleSection` | `ParticleSection` | `ParticleSection()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 731 |
| `ParticleSystem` | `ParticleSection` | `object? ParticleSystem` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 705 |
| `ParticleSystemName` | `ParticleSection` | `string ParticleSystemName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 708 |
| `ParticleTrack` | `ParticleTrack` | `ParticleTrack()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 761 |
| `PathCamera` | `PathCamera` | `PathCamera()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 575 |
| `PathCamera` | `PathCamera` | `PathCamera(string name, int priority = 10) : base(name, priority)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 576 |
| `PathPoints` | `PathCamera` | `List<Vector3> PathPoints` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 555 |
| `PathProgress` | `PathCamera` | `float PathProgress` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 570 |
| `Pause` | `SequenceDirector` | `void Pause()` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 254 |
| `Pause` | `SequenceInstance` | `void Pause()` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 361 |
| `Pause` | `SequencerController` | `void Pause()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 920 |
| `Peek` | `SequenceQueue` | `SequenceInstance? Peek()` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 455 |
| `Pitch` | `AudioSection` | `float Pitch` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 230 |
| `Play` | `SequenceDirector` | `void Play(SequenceInstance instance)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 152 |
| `Play` | `SequenceInstance` | `void Play()` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 351 |
| `Play` | `SequencerController` | `void Play()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 899 |
| `PlayAnimation` | `AnimationSection` | `Action<object?, string, float, float>? PlayAnimation` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 168 |
| `PlayAudio` | `AudioSection` | `Action<object?, string, float, float>? PlayAudio` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 245 |
| `PlayBackward` | `SequencerController` | `void PlayBackward()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 910 |
| `PlayRange` | `PlayRange` | `PlayRange()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 182 |
| `PlayRange` | `PlayRange` | `PlayRange(double startTime, double endTime)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 191 |
| `PlayRange` | `Sequence` | `PlayRange PlayRange` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 612 |
| `PlayRate` | `AnimationSection` | `float PlayRate` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 165 |
| `PlaybackRangeEnd` | `MasterTrack` | `double PlaybackRangeEnd` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1043 |
| `PlaybackRangeStart` | `MasterTrack` | `double PlaybackRangeStart` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1040 |
| `PlaybackRate` | `Sequence` | `double PlaybackRate` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 606 |
| `PlaybackRate` | `SequencerController` | `double PlaybackRate` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 859 |
| `PlaybackState` | `Sequence` | `SequencePlaybackState PlaybackState` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 597 |
| `PositionAmplitude` | `CameraShake` | `Vector3 PositionAmplitude` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 838 |
| `PositionDamping` | `FollowCamera` | `float PositionDamping` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 271 |
| `PositionIntensity` | `CameraNoise` | `float PositionIntensity` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 939 |
| `PositionIntensity` | `NoiseLayer` | `float PositionIntensity` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1014 |
| `PositionKeys` | `TransformSection` | `List<(double time, Vector3 value)> PositionKeys` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 27 |
| `PostExtrapolation` | `SequenceCurve` | `CurveExtrapolationMode PostExtrapolation` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 251 |
| `PostProcessSettings` | `CameraSection` | `object? PostProcessSettings` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 320 |
| `PreExtrapolation` | `SequenceCurve` | `CurveExtrapolationMode PreExtrapolation` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 248 |
| `Priority` | `QueueEntry` | `int Priority` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 514 |
| `Priority` | `SequenceTrack` | `int Priority` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 451 |
| `Priority` | `VirtualCamera` | `int Priority` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 170 |
| `Progress` | `CinemachineBlend` | `float Progress` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 95 |
| `PropertyPath` | `SequencerBinding` | `string PropertyPath` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 273 |
| `QTEKey` | `InteractionPoint` | `string? QTEKey` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 922 |
| `QTEResult` | `InteractionPoint` | `bool QTEResult` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 925 |
| `Quality` | `SequenceExportConfig` | `int Quality` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 472 |
| `QuaternionMultiply` | `VirtualCamera` | `static Quaternion QuaternionMultiply(Quaternion a, Quaternion b)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 246 |
| `Queue` | `SequenceDirector` | `SequenceQueue Queue` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 99 |
| `Radius` | `FreeLookRig` | `float Radius` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 463 |
| `RandomSeed` | `CameraShake` | `int RandomSeed` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 847 |
| `ReceiveImpulse` | `ImpulseListener` | `void ReceiveImpulse(CameraShake shake, string channel = "")` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1052 |
| `RecomputeAutoTangents` | `SequenceCurve` | `void RecomputeAutoTangents()` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 340 |
| `RegisterAsset` | `SequenceAssetRegistry` | `void RegisterAsset(SequenceAsset asset)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 763 |
| `RegisterTemplate` | `SequenceAssetRegistry` | `void RegisterTemplate(SequenceTemplate template)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 796 |
| `RemainingTime` | `ImpulseListener` | `float RemainingTime` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1096 |
| `Remove` | `SequenceQueue` | `bool Remove(SequenceInstance instance)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 485 |
| `RemoveCamera` | `CinemachineBrain` | `bool RemoveCamera(VirtualCamera camera)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1158 |
| `RemoveCurve` | `CurveEditor` | `bool RemoveCurve(SequenceCurve curve)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1024 |
| `RemoveDependency` | `SequenceAsset` | `void RemoveDependency(string assetPath)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 150 |
| `RemoveKeyframe` | `SequenceCurve` | `bool RemoveKeyframe(CurveKeyframe keyframe)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 304 |
| `RemoveKeyframeById` | `SequenceCurve` | `bool RemoveKeyframeById(Guid id)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 315 |
| `RemoveMarker` | `Sequence` | `bool RemoveMarker(SequenceMarker marker)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 714 |
| `RemoveNoSkipPoint` | `SequenceDirector` | `void RemoveNoSkipPoint(double time)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 328 |
| `RemoveSection` | `SequenceTrack` | `bool RemoveSection(SequenceSection section)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 480 |
| `RemoveSectionById` | `SequenceTrack` | `bool RemoveSectionById(Guid sectionId)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 492 |
| `RemoveTags` | `GameplayTagSection` | `Action<object?, List<string>>? RemoveTags` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 781 |
| `RemoveTrack` | `Sequence` | `bool RemoveTrack(SequenceTrack track)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 671 |
| `RepeatInterval` | `EventSection` | `double RepeatInterval` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 404 |
| `Reset` | `CameraShake` | `void Reset()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 911 |
| `Reset` | `CinemachineBlend` | `void Reset()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 141 |
| `Reset` | `Sequence` | `void Reset()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 837 |
| `Reset` | `SequencerBinding` | `void Reset()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 323 |
| `ResolutionHeight` | `SequenceExportConfig` | `int ResolutionHeight` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 466 |
| `ResolutionWidth` | `SequenceExportConfig` | `int ResolutionWidth` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 463 |
| `Resolve` | `SequencerBinding` | `object? Resolve(object? context)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 303 |
| `ResolveBindings` | `Sequence` | `void ResolveBindings(object? context)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 741 |
| `Resume` | `SequenceDirector` | `void Resume()` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 262 |
| `Resume` | `SequenceInstance` | `void Resume()` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 368 |
| `ResumeFromInterrupt` | `SequenceDirector` | `void ResumeFromInterrupt()` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 286 |
| `Reverse` | `CurveOperations` | `static void Reverse(SequenceCurve curve)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 825 |
| `RotationAmplitude` | `CameraShake` | `Vector3 RotationAmplitude` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 841 |
| `RotationDamping` | `FollowCamera` | `float RotationDamping` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 274 |
| `RotationDamping` | `LookAtCamera` | `float RotationDamping` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 350 |
| `RotationIntensity` | `CameraNoise` | `float RotationIntensity` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 942 |
| `RotationIntensity` | `NoiseLayer` | `float RotationIntensity` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1017 |
| `RotationKeys` | `TransformSection` | `List<(double time, Quaternion value)> RotationKeys` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 30 |
| `RuntimeResolver` | `SequencerBinding` | `Func<object?, object?>? RuntimeResolver` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 279 |
| `Sample` | `CurveEvaluator` | `static List<(double time, float value)> Sample(SequenceCurve curve, double startTime, double endTime, int sampleCount)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 711 |
| `ScalarKeys` | `MaterialSection` | `List<(double time, float value)> ScalarKeys` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 546 |
| `ScalarParamName` | `MaterialSection` | `string ScalarParamName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 555 |
| `Scale` | `CurveOperations` | `static void Scale(SequenceCurve curve, float timeScale = 1.0f, float valueScale = 1.0f, double pivotTime = 0)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 838 |
| `ScaleKeys` | `TransformSection` | `List<(double time, Vector3 value)> ScaleKeys` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 33 |
| `ScoreCamera` | `ClearShotCamera` | `Func<VirtualCamera, float>? ScoreCamera` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 752 |
| `ScoreRefreshInterval` | `ClearShotCamera` | `double ScoreRefreshInterval` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 764 |
| `SectionCount` | `SequenceTrack` | `int SectionCount` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 466 |
| `Sections` | `SequenceTrack` | `IReadOnlyList<SequenceSection> Sections` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 463 |
| `SelectAll` | `CurveEditor` | `void SelectAll()` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1051 |
| `SelectKeyframe` | `CurveEditor` | `void SelectKeyframe(Guid keyframeId)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1032 |
| `SelectPlayerChoice` | `SequenceBranch` | `void SelectPlayerChoice(int selectedIndex)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 635 |
| `SelectedChoiceIndex` | `InteractionPoint` | `int SelectedChoiceIndex` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 934 |
| `SelectedKeyframeIds` | `CurveEditor` | `IReadOnlyCollection<Guid> SelectedKeyframeIds` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 992 |
| `Sequence` | `Sequence` | `Sequence()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 650 |
| `Sequence` | `Sequence` | `Sequence(string name, double duration = 10.0, double frameRate = 30.0)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 652 |
| `Sequence` | `SequenceInstance` | `Sequence? Sequence` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 269 |
| `SequenceAsset` | `BranchOption` | `SequenceAsset? SequenceAsset` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 673 |
| `SequenceAsset` | `SequenceAsset` | `SequenceAsset()` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 76 |
| `SequenceAsset` | `SequenceAsset` | `SequenceAsset(string name)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 78 |
| `SequenceBranch` | `SequenceBranch` | `SequenceBranch()` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 550 |
| `SequenceBranch` | `SequenceBranch` | `SequenceBranch(string name)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 551 |
| `SequenceCurve` | `SequenceCurve` | `SequenceCurve()` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 278 |
| `SequenceCurve` | `SequenceCurve` | `SequenceCurve(string name)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 280 |
| `SequenceData` | `SequenceAsset` | `Sequence? SequenceData` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 62 |
| `SequenceDirector` | `SequenceDirector` | `SequenceDirector()` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 146 |
| `SequenceDirector` | `SequenceDirector` | `SequenceDirector(string name)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 147 |
| `SequenceInstance` | `SequenceInstance` | `SequenceInstance()` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 292 |
| `SequenceMarker` | `SequenceMarker` | `SequenceMarker()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 243 |
| `SequenceMarker` | `SequenceMarker` | `SequenceMarker(string name, double time, SequenceMarkerType type = SequenceMarkerType.Event)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 245 |
| `SequenceQueue` | `SequenceQueue` | `SequenceQueue()` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 408 |
| `SequenceTemplate` | `SequenceTemplate` | `SequenceTemplate()` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 191 |
| `SequenceTemplate` | `SequenceTemplate` | `SequenceTemplate(string name, string description)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 193 |
| `SequenceTrack` | `Sequence` | `List<T> FindTracksOfType<T>() where T : SequenceTrack` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 683 |
| `SequenceTrack` | `SequenceTrack` | `SequenceTrack()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 468 |
| `SequencerBinding` | `SequencerBinding` | `SequencerBinding()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 284 |
| `SequencerBinding` | `SequencerBinding` | `SequencerBinding(object boundObject, string propertyPath = "")` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 286 |
| `SequencerBinding` | `SequencerBinding` | `SequencerBinding(string objectName, string propertyPath, Func<object?, object?> resolver)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 294 |
| `SequencerController` | `SequencerController` | `SequencerController()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 889 |
| `SequencerController` | `SequencerController` | `SequencerController(Sequence sequence)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 891 |
| `Serialize` | `SequenceAsset` | `string Serialize()` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 86 |
| `SetAttenuation` | `LightSection` | `Action<float>? SetAttenuation` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 663 |
| `SetColorParam` | `MaterialSection` | `Action<string, Vector4>? SetColorParam` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 561 |
| `SetDirectState` | `VirtualCamera` | `void SetDirectState(Vector3 position, Quaternion rotation, float fov)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 238 |
| `SetFOV` | `CameraSection` | `Action<float>? SetFOV` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 332 |
| `SetLightColor` | `LightSection` | `Action<Vector3>? SetLightColor` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 657 |
| `SetLightIntensity` | `LightSection` | `Action<float>? SetLightIntensity` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 660 |
| `SetOpacity` | `VisibilitySection` | `Action<float>? SetOpacity` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 483 |
| `SetParticleParam` | `ParticleSection` | `Action<string, float>? SetParticleParam` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 729 |
| `SetPlaybackRate` | `SequencerController` | `void SetPlaybackRate(double rate)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 1123 |
| `SetScalarParam` | `MaterialSection` | `Action<string, float>? SetScalarParam` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 564 |
| `SetShadowStrength` | `LightSection` | `Action<float>? SetShadowStrength` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 666 |
| `SetState` | `StateDrivenCamera` | `void SetState(string state)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 708 |
| `SetTangentIn` | `CurveEditor` | `void SetTangentIn(Guid keyframeId, Vector2 tangentIn)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1172 |
| `SetTangentOut` | `CurveEditor` | `void SetTangentOut(Guid keyframeId, Vector2 tangentOut)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1187 |
| `SetVectorParam` | `MaterialSection` | `Action<string, Vector4>? SetVectorParam` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 567 |
| `SetVisibility` | `VisibilitySection` | `Action<object?, bool>? SetVisibility` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 480 |
| `SetVolume` | `AudioSection` | `Action<float>? SetVolume` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 251 |
| `ShadowKeys` | `LightSection` | `List<(double time, float shadowStrength)> ShadowKeys` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 654 |
| `Shake` | `ImpulseListener` | `CameraShake Shake` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1095 |
| `Shake` | `VirtualCamera` | `CameraShake? Shake` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 203 |
| `ShakeIntensity` | `CinematicShotSection` | `float ShakeIntensity` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 881 |
| `ShotType` | `CinematicShotSection` | `CinematicShotType ShotType` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 851 |
| `ShowGrid` | `CurveEditor` | `bool ShowGrid` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1009 |
| `ShowSubtitle` | `SubtitleSection` | `Action<string, string, Vector4, string, float, SubtitleAlignment>? ShowSubtitle` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 963 |
| `Simplify` | `CurveOperations` | `static void Simplify(SequenceCurve curve, float tolerance = 0.1f)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 901 |
| `Skip` | `SequenceDirector` | `void Skip()` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 199 |
| `SkipPolicy` | `SequenceDirector` | `SkipPolicy SkipPolicy` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 102 |
| `SlowDown` | `SequencerController` | `void SlowDown(double step = 0.5)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 1139 |
| `SoftLimitDistance` | `FollowCamera` | `float SoftLimitDistance` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 283 |
| `SoftLimitForce` | `FollowCamera` | `float SoftLimitForce` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 286 |
| `SortByPriorityAndWeight` | `TrackBlendingSystem` | `static List<SequenceSection> SortByPriorityAndWeight(List<SequenceSection> sections)` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1138 |
| `SourceAsset` | `SequenceInstance` | `SequenceAsset? SourceAsset` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 266 |
| `SourceCamera` | `CinemachineBlend` | `VirtualCamera? SourceCamera` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 80 |
| `SpeakerName` | `SubtitleSection` | `string SpeakerName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 939 |
| `Speed` | `PathCamera` | `float Speed` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 558 |
| `SpeedUp` | `SequencerController` | `void SpeedUp(double step = 0.5)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 1133 |
| `Start` | `CameraShake` | `void Start()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 861 |
| `StartOffset` | `AnimationSection` | `double StartOffset` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 162 |
| `StartPreview` | `SequencePreview` | `void StartPreview(double startTime = 0, float qualityScale = 0.5f)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 676 |
| `StartTime` | `PlayRange` | `double StartTime` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 165 |
| `StartTime` | `SequenceExportConfig` | `double StartTime` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 475 |
| `StartTime` | `SequenceSection` | `double StartTime` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 350 |
| `State` | `SequenceInstance` | `SequenceInstanceState State` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 278 |
| `State` | `VirtualCamera` | `VirtualCameraState State` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 185 |
| `StateCameraMap` | `StateDrivenCamera` | `Dictionary<string, VirtualCamera> StateCameraMap` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 690 |
| `StateDrivenCamera` | `StateDrivenCamera` | `StateDrivenCamera()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 704 |
| `StateDrivenCamera` | `StateDrivenCamera` | `StateDrivenCamera(string name, int priority = 10) : base(name, priority)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 705 |
| `StepBackward` | `SequencerController` | `void StepBackward()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 1010 |
| `StepForward` | `SequencerController` | `void StepForward()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 1003 |
| `Stop` | `CameraShake` | `void Stop()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 869 |
| `Stop` | `SequenceInstance` | `void Stop()` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 375 |
| `Stop` | `SequencerController` | `void Stop()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 928 |
| `StopAnimation` | `AnimationSection` | `Action<object?, string, float>? StopAnimation` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 171 |
| `StopAudio` | `AudioSection` | `Action? StopAudio` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 248 |
| `StopCurrent` | `SequenceDirector` | `void StopCurrent(bool markCompleted = true)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 183 |
| `StopOnExit` | `ParticleSection` | `bool StopOnExit` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 720 |
| `StopParticles` | `ParticleSection` | `Action? StopParticles` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 726 |
| `StopPreview` | `SequencePreview` | `void StopPreview()` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 686 |
| `Style` | `CinemachineBlend` | `CinemachineBlendStyle Style` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 89 |
| `SubmitQTEInput` | `InteractiveSequence` | `void SubmitQTEInput(string inputKey)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 836 |
| `SubtitleSection` | `SubtitleSection` | `SubtitleSection()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 971 |
| `SubtitleTrack` | `SubtitleTrack` | `SubtitleTrack()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1021 |
| `SwitchCamera` | `CameraSection` | `Action<object?, double, string>? SwitchCamera` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 329 |
| `SwitchThreshold` | `ClearShotCamera` | `float SwitchThreshold` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 758 |
| `Tags` | `GameplayTagSection` | `List<string> Tags` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 772 |
| `Tags` | `SequenceAsset` | `HashSet<string> Tags` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 59 |
| `TangentIn` | `CurveKeyframe` | `Vector2 TangentIn` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 87 |
| `TangentMode` | `CurveKeyframe` | `TangentMode TangentMode` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 96 |
| `TangentOut` | `CurveKeyframe` | `Vector2 TangentOut` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 90 |
| `TargetCamera` | `CinemachineBlend` | `VirtualCamera? TargetCamera` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 83 |
| `TargetObject` | `CinematicShotSection` | `object? TargetObject` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 857 |
| `TargetSequence` | `SequencerController` | `Sequence? TargetSequence` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 856 |
| `TargetVisibility` | `VisibilitySection` | `bool TargetVisibility` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 468 |
| `Targets` | `GroupCamera` | `List<object?> Targets` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 492 |
| `TemplateName` | `SequenceTemplate` | `string TemplateName` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 174 |
| `TemplateParameter` | `TemplateParameter` | `TemplateParameter()` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 241 |
| `TemplateParameter` | `TemplateParameter` | `TemplateParameter(string name, object defaultValue, string typeName = "float")` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 243 |
| `Templates` | `SequenceAssetRegistry` | `IReadOnlyCollection<SequenceTemplate> Templates` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 757 |
| `Text` | `InteractionChoice` | `string Text` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 962 |
| `Text` | `SubtitleSection` | `string Text` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 936 |
| `TextColor` | `SubtitleSection` | `Vector4 TextColor` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 942 |
| `Thumbnail` | `SequenceAsset` | `byte[]? Thumbnail` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 68 |
| `Thumbnail` | `SequenceTemplate` | `byte[]? Thumbnail` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 189 |
| `ThumbnailHeight` | `SequencePreview` | `int ThumbnailHeight` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 653 |
| `ThumbnailTime` | `SequencePreview` | `double ThumbnailTime` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 647 |
| `ThumbnailWidth` | `SequencePreview` | `int ThumbnailWidth` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 650 |
| `Tick` | `InteractiveSequence` | `void Tick(double deltaTime)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 759 |
| `Tick` | `SequenceDirector` | `void Tick(double deltaTime)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 336 |
| `Tick` | `SequenceInstance` | `void Tick(double deltaTime)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 382 |
| `Tick` | `SequencerController` | `void Tick(double deltaTime)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 1023 |
| `TiltAngle` | `CinematicShotSection` | `float TiltAngle` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 866 |
| `Time` | `CurveKeyframe` | `double Time` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 81 |
| `Time` | `SequenceMarker` | `double Time` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 229 |
| `TimeRange` | `SequenceCurve` | `(double startTime, double endTime) TimeRange` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 269 |
| `TimeScaleKeys` | `MasterTrack` | `List<(double time, float scale)> TimeScaleKeys` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1034 |
| `TimeToCeilFrame` | `SequencerTime` | `static int TimeToCeilFrame(double time, double frameRate)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 100 |
| `TimeToFloorFrame` | `SequencerTime` | `static int TimeToFloorFrame(double time, double frameRate)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 93 |
| `TimeToFrame` | `SequencerTime` | `static int TimeToFrame(double time, double frameRate)` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 86 |
| `Timeout` | `InteractionPoint` | `double Timeout` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 913 |
| `TimeoutPolicy` | `InteractiveSequence` | `TimeoutPolicy TimeoutPolicy` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 705 |
| `ToDict` | `CurveKeyframe` | `Dictionary<string, object> ToDict()` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 214 |
| `ToggleKeyframeSelection` | `CurveEditor` | `void ToggleKeyframeSelection(Guid keyframeId)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1044 |
| `TogglePlayPause` | `SequencerController` | `void TogglePlayPause()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 943 |
| `ToggleTangentBroken` | `CurveEditor` | `void ToggleTangentBroken(Guid keyframeId)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1201 |
| `TopRig` | `FreeLookCamera` | `FreeLookRig TopRig` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 416 |
| `TotalTime` | `ImpulseListener` | `float TotalTime` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1097 |
| `Track` | `SequencerBinding` | `SequenceTrack? Track` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 276 |
| `TrackTypeName` | `AnimationTrack` | `override string TrackTypeName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 209 |
| `TrackTypeName` | `AudioTrack` | `override string TrackTypeName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 291 |
| `TrackTypeName` | `CameraTrack` | `override string TrackTypeName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 377 |
| `TrackTypeName` | `CinematicShotTrack` | `override string TrackTypeName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 905 |
| `TrackTypeName` | `EventTrack` | `override string TrackTypeName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 456 |
| `TrackTypeName` | `GameplayTagTrack` | `override string TrackTypeName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 812 |
| `TrackTypeName` | `LightTrack` | `override string TrackTypeName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 693 |
| `TrackTypeName` | `MasterTrack` | `override string TrackTypeName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1031 |
| `TrackTypeName` | `MaterialTrack` | `override string TrackTypeName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 631 |
| `TrackTypeName` | `ParticleTrack` | `override string TrackTypeName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 760 |
| `TrackTypeName` | `SequenceTrack` | `abstract string TrackTypeName` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 433 |
| `TrackTypeName` | `SubtitleTrack` | `override string TrackTypeName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1020 |
| `TrackTypeName` | `TransformTrack` | `override string TrackTypeName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 130 |
| `TrackTypeName` | `VisibilityTrack` | `override string TrackTypeName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 529 |
| `Tracks` | `Sequence` | `IReadOnlyList<SequenceTrack> Tracks` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 618 |
| `TransformSection` | `TransformSection` | `TransformSection()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 46 |
| `TransformTrack` | `TransformTrack` | `TransformTrack()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 131 |
| `TransitionCurveType` | `CameraSection` | `string TransitionCurveType` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 326 |
| `TransitionDuration` | `CinematicShotSection` | `double TransitionDuration` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 884 |
| `TransitionTime` | `CameraSection` | `double TransitionTime` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 323 |
| `TriggerImpulse` | `CinemachineBrain` | `void TriggerImpulse(CameraShake shake, string channel = "")` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1170 |
| `TriggerTime` | `EventSection` | `double TriggerTime` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 395 |
| `TriggerTime` | `InteractionPoint` | `double TriggerTime` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 907 |
| `Type` | `SequencerBinding` | `BindingType Type` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 264 |
| `TypeName` | `TemplateParameter` | `string TypeName` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 227 |
| `UnregisterAsset` | `SequenceAssetRegistry` | `bool UnregisterAsset(Guid assetId)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 771 |
| `Update` | `CinemachineBlend` | `void Update(double deltaTime)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 125 |
| `Update` | `CinemachineBrain` | `void Update(float deltaTime)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1193 |
| `Update` | `ImpulseListener` | `void Update(float deltaTime)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1067 |
| `Update` | `InteractionPoint` | `void Update(double deltaTime)` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 943 |
| `UpdateDurationFromTracks` | `Sequence` | `void UpdateDurationFromTracks()` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 819 |
| `UpdatePreview` | `SequencePreview` | `void UpdatePreview(double deltaTime)` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 693 |
| `UpdateState` | `ClearShotCamera` | `override void UpdateState(float deltaTime)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 772 |
| `UpdateState` | `FollowCamera` | `override void UpdateState(float deltaTime)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 303 |
| `UpdateState` | `FreeLookCamera` | `override void UpdateState(float deltaTime)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 442 |
| `UpdateState` | `GroupCamera` | `override void UpdateState(float deltaTime)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 512 |
| `UpdateState` | `LookAtCamera` | `override void UpdateState(float deltaTime)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 364 |
| `UpdateState` | `PathCamera` | `override void UpdateState(float deltaTime)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 578 |
| `UpdateState` | `StateDrivenCamera` | `override void UpdateState(float deltaTime)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 723 |
| `UpdateState` | `VirtualCamera` | `virtual void UpdateState(float deltaTime)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 220 |
| `UpdateSubtitleAlpha` | `SubtitleSection` | `Action<float>? UpdateSubtitleAlpha` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 969 |
| `UseDecay` | `ImpulseListener` | `bool UseDecay` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1042 |
| `UseRelativeOffset` | `TransformSection` | `bool UseRelativeOffset` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 36 |
| `UserData` | `BranchOption` | `object? UserData` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 682 |
| `UserData` | `SequenceMarker` | `object? UserData` | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 238 |
| `UserOverrideRecoveryDelay` | `CinemachineBrain` | `float UserOverrideRecoveryDelay` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1130 |
| `Value` | `CurveKeyframe` | `float Value` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 84 |
| `VectorKeys` | `MaterialSection` | `List<(double time, Vector4 value)> VectorKeys` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 549 |
| `VectorParamName` | `MaterialSection` | `string VectorParamName` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 558 |
| `Version` | `SequenceAsset` | `int Version` | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 41 |
| `VerticalAngle` | `FreeLookCamera` | `float VerticalAngle` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 428 |
| `VerticalSpeed` | `FreeLookCamera` | `float VerticalSpeed` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 434 |
| `ViewPan` | `CurveEditor` | `Vector2 ViewPan` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1003 |
| `ViewTimeRange` | `CurveEditor` | `(double startTime, double endTime) ViewTimeRange` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 997 |
| `ViewValueRange` | `CurveEditor` | `(float minValue, float maxValue) ViewValueRange` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1000 |
| `ViewZoom` | `CurveEditor` | `Vector2 ViewZoom` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1006 |
| `VirtualCamera` | `VirtualCamera` | `VirtualCamera()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 211 |
| `VirtualCamera` | `VirtualCamera` | `VirtualCamera(string name, int priority = 10)` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 213 |
| `VirtualCameraRef` | `CinematicShotSection` | `object? VirtualCameraRef` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 854 |
| `VisibilitySection` | `VisibilitySection` | `VisibilitySection()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 485 |
| `VisibilityTrack` | `VisibilityTrack` | `VisibilityTrack()` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 530 |
| `Volume` | `AudioSection` | `float Volume` | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 227 |
| `Weight` | `BranchOption` | `float Weight` | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 676 |
| `ZoomView` | `CurveEditor` | `void ZoomView(float zoomDelta, Vector2 center)` | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1211 |
| `virtual` | `VirtualCamera` | `virtual (Vector3 position, Quaternion rotation, float fov) GetState()` | `YamaEngine/Sequencer/CinemachineSystem.cs` | 232 |
