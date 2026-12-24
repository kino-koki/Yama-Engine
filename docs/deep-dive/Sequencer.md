# 深度说明 · Sequencer

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 6 |
| 类型声明 | 93 |
| 公开/受保护成员 | 764 |
| 源码行数 | 6692 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 5 |
| 平均成员/类型 | 8.22 |

---

## 结构画像

本组共 93 个类型声明，类型形态分布：`class` 70、`enum` 23。
公开/受保护成员 764 个，平均每个类型 8.22 个。
命名空间分布：`YamaEngine.Sequencer` 93。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Sequencer/CinemachineSystem.cs` | 1300 | 20 | 151 |
| `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 1262 | 8 | 84 |
| `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1153 | 29 | 191 |
| `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 1144 | 12 | 137 |
| `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 976 | 14 | 97 |
| `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 857 | 10 | 104 |

## 行数最高的十个文件

- `YamaEngine/Sequencer/CinemachineSystem.cs` — 1300 行
- `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` — 1262 行
- `YamaEngine/Sequencer/SequenceTrackSystem.cs` — 1153 行
- `YamaEngine/Sequencer/SequencerCoreSystem.cs` — 1144 行
- `YamaEngine/Sequencer/SequenceDirectorSystem.cs` — 976 行
- `YamaEngine/Sequencer/SequenceAssetSystem.cs` — 857 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 93 |
| `System.Numerics` | 79 |
| `System.IO` | 18 |
| `System.Text` | 18 |
| `System.Text.Json` | 18 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Sequencer.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `VirtualCameraState` | `enum` | 0 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 23 |
| `CinemachineBlendStyle` | `enum` | 0 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 36 |
| `GroupComposeMode` | `enum` | 0 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 49 |
| `PathEndBehavior` | `enum` | 0 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 62 |
| `CinemachineBlend` | `class` | 10 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 77 |
| `VirtualCamera` | `class` | 22 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 161 |
| `FollowCamera` | `class` | 12 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 265 |
| `LookAtCamera` | `class` | 7 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 344 |
| `FreeLookCamera` | `class` | 11 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 413 |
| `FreeLookRig` | `class` | 4 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 460 |
| `GroupCamera` | `class` | 9 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 489 |
| `PathCamera` | `class` | 9 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 552 |
| `StateDrivenCamera` | `class` | 9 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 687 |
| `ClearShotCamera` | `class` | 8 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 746 |
| `CameraShake` | `class` | 14 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 826 |
| `CameraNoiseType` | `enum` | 0 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 923 |
| `CameraNoise` | `class` | 7 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 933 |
| `NoiseLayer` | `class` | 3 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1011 |
| `ImpulseListener` | `class` | 11 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1030 |
| `CinemachineBrain` | `class` | 15 | `YamaEngine/Sequencer/CinemachineSystem.cs` | 1109 |
| `SequenceAsset` | `class` | 23 | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 29 |
| `SequenceTemplate` | `class` | 9 | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 171 |
| `TemplateParameter` | `class` | 9 | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 218 |
| `SequenceInstance` | `class` | 19 | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 260 |
| `SequenceInstanceState` | `enum` | 0 | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 414 |
| `SequenceExportFormat` | `enum` | 0 | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 437 |
| `SequenceExportConfig` | `class` | 12 | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 454 |
| `SequenceExport` | `class` | 4 | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 496 |
| `SequencePreview` | `class` | 13 | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 641 |
| `SequenceAssetRegistry` | `class` | 15 | `YamaEngine/Sequencer/SequenceAssetSystem.cs` | 736 |
| `CurveInterpolationMode` | `enum` | 0 | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 26 |
| `CurveExtrapolationMode` | `enum` | 0 | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 43 |
| `TangentMode` | `enum` | 0 | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 58 |
| `CurveKeyframe` | `class` | 20 | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 75 |
| `SequenceCurve` | `class` | 24 | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 239 |
| `CurveEvaluator` | `class` | 4 | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 708 |
| `CurveOperations` | `class` | 9 | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 773 |
| `CurveEditor` | `class` | 27 | `YamaEngine/Sequencer/SequenceCurveEditorSystem.cs` | 980 |
| `SequenceState` | `enum` | 0 | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 24 |
| `InterruptResumePolicy` | `enum` | 0 | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 43 |
| `SkipPolicy` | `enum` | 0 | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 56 |
| `BranchType` | `enum` | 0 | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 69 |
| `SequenceDirector` | `class` | 28 | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 87 |
| `SequenceQueue` | `class` | 13 | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 385 |
| `QueueEntry` | `class` | 4 | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 510 |
| `SequenceBranch` | `class` | 13 | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 527 |
| `BranchOption` | `class` | 6 | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 664 |
| `InteractiveSequence` | `class` | 15 | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 693 |
| `InteractionType` | `enum` | 0 | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 879 |
| `TimeoutPolicy` | `enum` | 0 | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 890 |
| `InteractionPoint` | `class` | 13 | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 901 |
| `InteractionChoice` | `class` | 5 | `YamaEngine/Sequencer/SequenceDirectorSystem.cs` | 959 |
| `TransformSection` | `class` | 14 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 22 |
| `TransformTrack` | `class` | 2 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 128 |
| `AnimationSection` | `class` | 14 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 139 |
| `AnimationTrack` | `class` | 2 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 207 |
| `AudioSection` | `class` | 15 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 218 |
| `AudioTrack` | `class` | 2 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 289 |
| `CameraSection` | `class` | 14 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 300 |
| `CameraTrack` | `class` | 2 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 375 |
| `EventSection` | `class` | 10 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 386 |
| `EventTrack` | `class` | 2 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 454 |
| `VisibilitySection` | `class` | 10 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 465 |
| `VisibilityTrack` | `class` | 2 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 527 |
| `MaterialSection` | `class` | 15 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 538 |
| `MaterialTrack` | `class` | 2 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 629 |
| `LightSection` | `class` | 11 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 640 |
| `LightTrack` | `class` | 2 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 691 |
| `ParticleSection` | `class` | 13 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 702 |
| `ParticleTrack` | `class` | 2 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 758 |
| `GameplayTagSection` | `class` | 8 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 769 |
| `GameplayTagTrack` | `class` | 2 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 810 |
| `CinematicShotType` | `enum` | 0 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 821 |
| `CinematicShotSection` | `class` | 16 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 846 |
| `CinematicShotTrack` | `class` | 2 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 903 |
| `SubtitleAlignment` | `enum` | 0 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 914 |
| `SubtitleAnimation` | `enum` | 0 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 922 |
| `SubtitleSection` | `class` | 16 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 933 |
| `SubtitleTrack` | `class` | 2 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1018 |
| `MasterTrack` | `class` | 9 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1029 |
| `TrackBlendingSystem` | `class` | 2 | `YamaEngine/Sequencer/SequenceTrackSystem.cs` | 1087 |
| `SequencePlaybackState` | `enum` | 0 | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 19 |
| `SequenceLoopMode` | `enum` | 0 | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 36 |
| `SequenceMarkerType` | `enum` | 0 | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 47 |
| `BindingType` | `enum` | 0 | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 60 |
| `SequencerTime` | `class` | 8 | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 76 |
| `PlayRange` | `class` | 10 | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 162 |
| `SequenceMarker` | `class` | 9 | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 220 |
| `SequencerBinding` | `class` | 12 | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 261 |
| `SequenceSection` | `class` | 18 | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 341 |
| `SequenceTrack` | `class` | 23 | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 424 |
| `Sequence` | `class` | 32 | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 582 |
| `SequencerController` | `class` | 25 | `YamaEngine/Sequencer/SequencerCoreSystem.cs` | 853 |
