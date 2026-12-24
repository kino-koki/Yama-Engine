# 类型索引 · `YamaEngine.Cinematics`

> 命名空间 YamaEngine.Cinematics 下的全部类型声明，按源文件顺序排列。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 类型声明 | 46 |
| 公开/受保护成员 | 345 |
| 涉及源文件 | 2 |

---

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `CinematicCameraMode` | `enum` | 0 | `YamaEngine/Cinematics/CinematicCameraController.cs` | 35 |
| `RailCameraMotionMode` | `enum` | 0 | `YamaEngine/Cinematics/CinematicCameraController.cs` | 48 |
| `DepthOfFieldMode` | `enum` | 0 | `YamaEngine/Cinematics/CinematicCameraController.cs` | 61 |
| `MotionBlurMode` | `enum` | 0 | `YamaEngine/Cinematics/CinematicCameraController.cs` | 72 |
| `ICinematicCamera` | `interface` | 0 | `YamaEngine/Cinematics/CinematicCameraController.cs` | 92 |
| `CinematicCameraState` | `struct` | 10 | `YamaEngine/Cinematics/CinematicCameraController.cs` | 110 |
| `RailCamera` | `class` | 24 | `YamaEngine/Cinematics/CinematicCameraController.cs` | 160 |
| `KeyframeCamera` | `class` | 18 | `YamaEngine/Cinematics/CinematicCameraController.cs` | 424 |
| `CameraShakeBase` | `class` | 14 | `YamaEngine/Cinematics/CinematicCameraController.cs` | 574 |
| `WalkBobShake` | `class` | 8 | `YamaEngine/Cinematics/CinematicCameraController.cs` | 649 |
| `LookNoiseShake` | `class` | 7 | `YamaEngine/Cinematics/CinematicCameraController.cs` | 703 |
| `CameraShakeController` | `class` | 9 | `YamaEngine/Cinematics/CinematicCameraController.cs` | 775 |
| `DepthOfFieldEffect` | `class` | 12 | `YamaEngine/Cinematics/CinematicCameraController.cs` | 873 |
| `MotionBlurEffect` | `class` | 9 | `YamaEngine/Cinematics/CinematicCameraController.cs` | 959 |
| `LensFlareEffect` | `class` | 16 | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1032 |
| `CameraPostProcess` | `class` | 6 | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1131 |
| `CinematicCameraSystem` | `class` | 15 | `YamaEngine/Cinematics/CinematicCameraController.cs` | 1169 |
| `CinematicInterpolationMode` | `enum` | 0 | `YamaEngine/Cinematics/SequencerSystem.cs` | 41 |
| `CinematicPlaybackState` | `enum` | 0 | `YamaEngine/Cinematics/SequencerSystem.cs` | 56 |
| `CinematicLoopMode` | `enum` | 0 | `YamaEngine/Cinematics/SequencerSystem.cs` | 69 |
| `CinematicTrackType` | `enum` | 0 | `YamaEngine/Cinematics/SequencerSystem.cs` | 80 |
| `CameraCutBlendMode` | `enum` | 0 | `YamaEngine/Cinematics/SequencerSystem.cs` | 101 |
| `SlideDirection` | `enum` | 0 | `YamaEngine/Cinematics/SequencerSystem.cs` | 114 |
| `CinematicKeyframe` | `struct` | 10 | `YamaEngine/Cinematics/SequencerSystem.cs` | 130 |
| `CinematicChannel` | `class` | 9 | `YamaEngine/Cinematics/SequencerSystem.cs` | 194 |
| `FloatChannelInterpolator` | `class` | 1 | `YamaEngine/Cinematics/SequencerSystem.cs` | 333 |
| `Vector3ChannelInterpolator` | `class` | 1 | `YamaEngine/Cinematics/SequencerSystem.cs` | 390 |
| `QuaternionChannelInterpolator` | `class` | 1 | `YamaEngine/Cinematics/SequencerSystem.cs` | 419 |
| `CinematicSection` | `class` | 11 | `YamaEngine/Cinematics/SequencerSystem.cs` | 451 |
| `CinematicTrack` | `class` | 12 | `YamaEngine/Cinematics/SequencerSystem.cs` | 517 |
| `ActorTrack` | `class` | 12 | `YamaEngine/Cinematics/SequencerSystem.cs` | 588 |
| `CameraTrack` | `class` | 5 | `YamaEngine/Cinematics/SequencerSystem.cs` | 658 |
| `CameraCutPoint` | `struct` | 6 | `YamaEngine/Cinematics/SequencerSystem.cs` | 695 |
| `AudioTrack` | `class` | 10 | `YamaEngine/Cinematics/SequencerSystem.cs` | 719 |
| `EventTrack` | `class` | 1 | `YamaEngine/Cinematics/SequencerSystem.cs` | 789 |
| `CinematicEvent` | `struct` | 10 | `YamaEngine/Cinematics/SequencerSystem.cs` | 794 |
| `AnimationTrack` | `class` | 10 | `YamaEngine/Cinematics/SequencerSystem.cs` | 874 |
| `MaterialTrack` | `class` | 12 | `YamaEngine/Cinematics/SequencerSystem.cs` | 942 |
| `SubSequenceTrack` | `class` | 7 | `YamaEngine/Cinematics/SequencerSystem.cs` | 1030 |
| `CinematicSequence` | `class` | 16 | `YamaEngine/Cinematics/SequencerSystem.cs` | 1080 |
| `SequencerPlayer` | `class` | 13 | `YamaEngine/Cinematics/SequencerSystem.cs` | 1193 |
| `SequencerEvaluator` | `class` | 6 | `YamaEngine/Cinematics/SequencerSystem.cs` | 1378 |
| `CameraCutSystem` | `class` | 0 | `YamaEngine/Cinematics/SequencerSystem.cs` | 1454 |
| `BlendState` | `struct` | 17 | `YamaEngine/Cinematics/SequencerSystem.cs` | 1457 |
| `CinematicEventSystem` | `class` | 7 | `YamaEngine/Cinematics/SequencerSystem.cs` | 1621 |
| `CinematicDirector` | `class` | 20 | `YamaEngine/Cinematics/SequencerSystem.cs` | 1695 |
