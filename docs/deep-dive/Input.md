# 深度说明 · Input

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 14 |
| 类型声明 | 178 |
| 公开/受保护成员 | 1448 |
| 源码行数 | 13127 |
| 命名空间 | 2 |
| 外部 using 命名空间 | 8 |
| 平均成员/类型 | 8.13 |

---

## 结构画像

本组共 178 个类型声明，类型形态分布：`class` 127、`enum` 43、`struct` 5、`interface` 3。
公开/受保护成员 1448 个，平均每个类型 8.13 个。
命名空间分布：`YamaEngine.Input.Enhanced` 108、`YamaEngine.Input` 70。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Input/EnhancedInputSystem.cs` | 2035 | 17 | 236 |
| `YamaEngine/Input/InputActionSystem.cs` | 1721 | 18 | 228 |
| `YamaEngine/Input/InputSystemReal.cs` | 1456 | 21 | 149 |
| `YamaEngine/Input/InputDeviceSystem.cs` | 1172 | 17 | 190 |
| `YamaEngine/Input/InputModifierSystem.cs` | 1118 | 18 | 115 |
| `YamaEngine/Input/InputRebindingReal.cs` | 1013 | 7 | 57 |
| `YamaEngine/Input/InputActionMapReal.cs` | 889 | 18 | 81 |
| `YamaEngine/Input/InputBrushSystem.cs` | 715 | 11 | 65 |
| `YamaEngine/Input/InputActionAssetSerialization.cs` | 614 | 9 | 54 |
| `YamaEngine/Input/InputTriggerSystem.cs` | 530 | 12 | 45 |
| `YamaEngine/Input/InputSystem.cs` | 509 | 7 | 70 |
| `YamaEngine/Input/InputInteractionSystem.cs` | 473 | 8 | 40 |
| `YamaEngine/Input/InputRebindingSystem.cs` | 459 | 7 | 64 |
| `YamaEngine/Input/InputProcessorSystem.cs` | 423 | 8 | 54 |

## 行数最高的十个文件

- `YamaEngine/Input/EnhancedInputSystem.cs` — 2035 行
- `YamaEngine/Input/InputActionSystem.cs` — 1721 行
- `YamaEngine/Input/InputSystemReal.cs` — 1456 行
- `YamaEngine/Input/InputDeviceSystem.cs` — 1172 行
- `YamaEngine/Input/InputModifierSystem.cs` — 1118 行
- `YamaEngine/Input/InputRebindingReal.cs` — 1013 行
- `YamaEngine/Input/InputActionMapReal.cs` — 889 行
- `YamaEngine/Input/InputBrushSystem.cs` — 715 行
- `YamaEngine/Input/InputActionAssetSerialization.cs` — 614 行
- `YamaEngine/Input/InputTriggerSystem.cs` — 530 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Numerics` | 171 |
| `System.Collections.Generic` | 158 |
| `System.Text` | 46 |
| `System.IO` | 34 |
| `System.Text.Json` | 34 |
| `System.Text.Json.Serialization` | 27 |
| `System.Text.RegularExpressions` | 18 |
| `System.Linq` | 7 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Input.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `InputActionNames` | `class` | 24 | `YamaEngine/Input/EnhancedInputSystem.cs` | 31 |
| `BindingSourceType` | `enum` | 0 | `YamaEngine/Input/EnhancedInputSystem.cs` | 75 |
| `KeyBinding` | `class` | 25 | `YamaEngine/Input/EnhancedInputSystem.cs` | 90 |
| `InputMappingContext` | `class` | 24 | `YamaEngine/Input/EnhancedInputSystem.cs` | 239 |
| `InputModifierType` | `enum` | 0 | `YamaEngine/Input/EnhancedInputSystem.cs` | 364 |
| `InputModifier` | `class` | 16 | `YamaEngine/Input/EnhancedInputSystem.cs` | 382 |
| `InputTriggerType` | `enum` | 0 | `YamaEngine/Input/EnhancedInputSystem.cs` | 498 |
| `InputTrigger` | `class` | 21 | `YamaEngine/Input/EnhancedInputSystem.cs` | 515 |
| `TouchGestureType` | `enum` | 0 | `YamaEngine/Input/EnhancedInputSystem.cs` | 725 |
| `TouchGestureRecognizer` | `class` | 22 | `YamaEngine/Input/EnhancedInputSystem.cs` | 759 |
| `PlayerInputComponent` | `class` | 34 | `YamaEngine/Input/EnhancedInputSystem.cs` | 956 |
| `InputDeviceHotplugDetector` | `class` | 8 | `YamaEngine/Input/EnhancedInputSystem.cs` | 1317 |
| `GamepadRumblePresets` | `class` | 7 | `YamaEngine/Input/EnhancedInputSystem.cs` | 1419 |
| `GamepadRumbleController` | `class` | 3 | `YamaEngine/Input/EnhancedInputSystem.cs` | 1446 |
| `RumbleCurve` | `enum` | 6 | `YamaEngine/Input/EnhancedInputSystem.cs` | 1465 |
| `GamepadAxisProcessor` | `class` | 9 | `YamaEngine/Input/EnhancedInputSystem.cs` | 1550 |
| `EnhancedInputSystem` | `class` | 37 | `YamaEngine/Input/EnhancedInputSystem.cs` | 1626 |
| `InputActionAssetSerialization` | `class` | 10 | `YamaEngine/Input/InputActionAssetSerialization.cs` | 16 |
| `HotReloadWatcher` | `class` | 7 | `YamaEngine/Input/InputActionAssetSerialization.cs` | 417 |
| `InputActionAssetDTO` | `class` | 2 | `YamaEngine/Input/InputActionAssetSerialization.cs` | 536 |
| `InputActionMapDTO` | `class` | 7 | `YamaEngine/Input/InputActionAssetSerialization.cs` | 549 |
| `EnhancedInputActionDTO` | `class` | 6 | `YamaEngine/Input/InputActionAssetSerialization.cs` | 561 |
| `InputBindingDTO` | `class` | 8 | `YamaEngine/Input/InputActionAssetSerialization.cs` | 572 |
| `InputBindingCompositeDTO` | `class` | 3 | `YamaEngine/Input/InputActionAssetSerialization.cs` | 585 |
| `ControlSchemeDTO` | `class` | 6 | `YamaEngine/Input/InputActionAssetSerialization.cs` | 593 |
| `BindingOverrideDTO` | `class` | 5 | `YamaEngine/Input/InputActionAssetSerialization.cs` | 604 |
| `InputEvent` | `struct` | 9 | `YamaEngine/Input/InputActionMapReal.cs` | 22 |
| `InputActionMapReal` | `class` | 17 | `YamaEngine/Input/InputActionMapReal.cs` | 40 |
| `CompositeBindingType` | `enum` | 0 | `YamaEngine/Input/InputActionMapReal.cs` | 221 |
| `InputActionBindingReal` | `class` | 11 | `YamaEngine/Input/InputActionMapReal.cs` | 234 |
| `IInputInteraction` | `interface` | 0 | `YamaEngine/Input/InputActionMapReal.cs` | 356 |
| `HoldInteraction` | `class` | 3 | `YamaEngine/Input/InputActionMapReal.cs` | 368 |
| `MultiTapInteraction` | `class` | 4 | `YamaEngine/Input/InputActionMapReal.cs` | 410 |
| `SlowTapInteraction` | `class` | 4 | `YamaEngine/Input/InputActionMapReal.cs` | 479 |
| `TapInteraction` | `class` | 3 | `YamaEngine/Input/InputActionMapReal.cs` | 544 |
| `StickDeadzone` | `class` | 4 | `YamaEngine/Input/InputActionMapReal.cs` | 606 |
| `AxisDeadzone` | `class` | 2 | `YamaEngine/Input/InputActionMapReal.cs` | 647 |
| `Normalize` | `class` | 2 | `YamaEngine/Input/InputActionMapReal.cs` | 670 |
| `Invert` | `class` | 1 | `YamaEngine/Input/InputActionMapReal.cs` | 704 |
| `Scale` | `class` | 3 | `YamaEngine/Input/InputActionMapReal.cs` | 715 |
| `Add` | `class` | 3 | `YamaEngine/Input/InputActionMapReal.cs` | 735 |
| `ProcessorChain` | `class` | 10 | `YamaEngine/Input/InputActionMapReal.cs` | 756 |
| `CurveProcessor` | `class` | 2 | `YamaEngine/Input/InputActionMapReal.cs` | 828 |
| `EnvelopeFollower` | `class` | 3 | `YamaEngine/Input/InputActionMapReal.cs` | 853 |
| `InputActionType` | `enum` | 0 | `YamaEngine/Input/InputActionSystem.cs` | 33 |
| `InputActionState` | `enum` | 0 | `YamaEngine/Input/InputActionSystem.cs` | 50 |
| `InputActionPhase` | `enum` | 0 | `YamaEngine/Input/InputActionSystem.cs` | 67 |
| `InputBindingType` | `enum` | 0 | `YamaEngine/Input/InputActionSystem.cs` | 84 |
| `InputBinding` | `class` | 21 | `YamaEngine/Input/InputActionSystem.cs` | 100 |
| `InputBindingComposite` | `class` | 9 | `YamaEngine/Input/InputActionSystem.cs` | 191 |
| `AxisComposite` | `class` | 7 | `YamaEngine/Input/InputActionSystem.cs` | 226 |
| `DpadComposite` | `class` | 9 | `YamaEngine/Input/InputActionSystem.cs` | 253 |
| `Vector2Composite` | `class` | 9 | `YamaEngine/Input/InputActionSystem.cs` | 294 |
| `OneModifierComposite` | `class` | 7 | `YamaEngine/Input/InputActionSystem.cs` | 335 |
| `TwoModifiersComposite` | `class` | 8 | `YamaEngine/Input/InputActionSystem.cs` | 362 |
| `Vector3Composite` | `class` | 11 | `YamaEngine/Input/InputActionSystem.cs` | 392 |
| `EnhancedInputAction` | `class` | 39 | `YamaEngine/Input/InputActionSystem.cs` | 445 |
| `InputActionMap` | `class` | 21 | `YamaEngine/Input/InputActionSystem.cs` | 864 |
| `InputActionAsset` | `class` | 17 | `YamaEngine/Input/InputActionSystem.cs` | 984 |
| `ActionBindingResolver` | `class` | 38 | `YamaEngine/Input/InputActionSystem.cs` | 1098 |
| `BindingOverride` | `class` | 7 | `YamaEngine/Input/InputActionSystem.cs` | 1448 |
| `InputActionManager` | `class` | 25 | `YamaEngine/Input/InputActionSystem.cs` | 1486 |
| `BrushType` | `enum` | 0 | `YamaEngine/Input/InputBrushSystem.cs` | 12 |
| `InputBrush` | `class` | 24 | `YamaEngine/Input/InputBrushSystem.cs` | 48 |
| `BrushFalloff` | `enum` | 0 | `YamaEngine/Input/InputBrushSystem.cs` | 242 |
| `BrushInputMode` | `enum` | 0 | `YamaEngine/Input/InputBrushSystem.cs` | 265 |
| `InputPenBrush` | `class` | 2 | `YamaEngine/Input/InputBrushSystem.cs` | 282 |
| `PenType` | `enum` | 6 | `YamaEngine/Input/InputBrushSystem.cs` | 291 |
| `InputGestureSystem` | `class` | 0 | `YamaEngine/Input/InputBrushSystem.cs` | 339 |
| `GestureType` | `enum` | 0 | `YamaEngine/Input/InputBrushSystem.cs` | 342 |
| `SwipeDirection` | `enum` | 0 | `YamaEngine/Input/InputBrushSystem.cs` | 363 |
| `GestureInfo` | `struct` | 21 | `YamaEngine/Input/InputBrushSystem.cs` | 378 |
| `BrushManager` | `class` | 12 | `YamaEngine/Input/InputBrushSystem.cs` | 644 |
| `InputDeviceType` | `enum` | 0 | `YamaEngine/Input/InputDeviceSystem.cs` | 12 |
| `DeviceConnectionState` | `enum` | 0 | `YamaEngine/Input/InputDeviceSystem.cs` | 45 |
| `InputDevice` | `class` | 21 | `YamaEngine/Input/InputDeviceSystem.cs` | 65 |
| `InputDeviceCapabilities` | `class` | 17 | `YamaEngine/Input/InputDeviceSystem.cs` | 190 |
| `KeyboardDevice` | `class` | 19 | `YamaEngine/Input/InputDeviceSystem.cs` | 235 |
| `MouseDevice` | `class` | 16 | `YamaEngine/Input/InputDeviceSystem.cs` | 357 |
| `GamepadDevice` | `class` | 41 | `YamaEngine/Input/InputDeviceSystem.cs` | 459 |
| `TouchDevice` | `class` | 1 | `YamaEngine/Input/InputDeviceSystem.cs` | 654 |
| `TouchPoint` | `class` | 9 | `YamaEngine/Input/InputDeviceSystem.cs` | 660 |
| `TouchPhase` | `enum` | 11 | `YamaEngine/Input/InputDeviceSystem.cs` | 683 |
| `SpatialDevice` | `class` | 0 | `YamaEngine/Input/InputDeviceSystem.cs` | 793 |
| `HandRole` | `enum` | 15 | `YamaEngine/Input/InputDeviceSystem.cs` | 796 |
| `SwitchProDevice` | `class` | 4 | `YamaEngine/Input/InputDeviceSystem.cs` | 897 |
| `DualSenseDevice` | `class` | 12 | `YamaEngine/Input/InputDeviceSystem.cs` | 927 |
| `TriggerEffect` | `class` | 0 | `YamaEngine/Input/InputDeviceSystem.cs` | 984 |
| `EffectType` | `enum` | 5 | `YamaEngine/Input/InputDeviceSystem.cs` | 987 |
| `InputDeviceManager` | `class` | 19 | `YamaEngine/Input/InputDeviceSystem.cs` | 1020 |
| `InputInteraction` | `class` | 5 | `YamaEngine/Input/InputInteractionSystem.cs` | 13 |
| `InteractionPhase` | `enum` | 0 | `YamaEngine/Input/InputInteractionSystem.cs` | 46 |
| `InteractionResult` | `struct` | 9 | `YamaEngine/Input/InputInteractionSystem.cs` | 69 |
| `HoldInteraction` | `class` | 6 | `YamaEngine/Input/InputInteractionSystem.cs` | 97 |
| `TapInteraction` | `class` | 5 | `YamaEngine/Input/InputInteractionSystem.cs` | 185 |
| `SlowTapInteraction` | `class` | 4 | `YamaEngine/Input/InputInteractionSystem.cs` | 253 |
| `MultiTapInteraction` | `class` | 6 | `YamaEngine/Input/InputInteractionSystem.cs` | 317 |
| `WaitInteraction` | `class` | 5 | `YamaEngine/Input/InputInteractionSystem.cs` | 412 |
| `InputModifier` | `class` | 6 | `YamaEngine/Input/InputModifierSystem.cs` | 14 |
| `HoldModifier` | `class` | 7 | `YamaEngine/Input/InputModifierSystem.cs` | 51 |
| `TapModifier` | `class` | 5 | `YamaEngine/Input/InputModifierSystem.cs` | 96 |
| `DoubleTapModifier` | `class` | 9 | `YamaEngine/Input/InputModifierSystem.cs` | 128 |
| `PressModifier` | `class` | 8 | `YamaEngine/Input/InputModifierSystem.cs` | 201 |
| `DeadZoneType` | `enum` | 0 | `YamaEngine/Input/InputModifierSystem.cs` | 257 |
| `DeadZoneModifier` | `class` | 8 | `YamaEngine/Input/InputModifierSystem.cs` | 271 |
| `ScaleModifier` | `class` | 8 | `YamaEngine/Input/InputModifierSystem.cs` | 375 |
| `InvertModifier` | `class` | 7 | `YamaEngine/Input/InputModifierSystem.cs` | 426 |
| `SwizzleModifier` | `class` | 5 | `YamaEngine/Input/InputModifierSystem.cs` | 475 |
| `SwizzleModifierV2` | `class` | 7 | `YamaEngine/Input/InputModifierSystem.cs` | 617 |
| `SmoothAlgorithm` | `enum` | 0 | `YamaEngine/Input/InputModifierSystem.cs` | 671 |
| `SmoothModifier` | `class` | 9 | `YamaEngine/Input/InputModifierSystem.cs` | 685 |
| `ClampModifier` | `class` | 7 | `YamaEngine/Input/InputModifierSystem.cs` | 869 |
| `CustomModifier` | `class` | 9 | `YamaEngine/Input/InputModifierSystem.cs` | 917 |
| `ModifierPipeline` | `class` | 12 | `YamaEngine/Input/InputModifierSystem.cs` | 972 |
| `CurveModifier` | `class` | 5 | `YamaEngine/Input/InputModifierSystem.cs` | 1061 |
| `StepModifier` | `class` | 3 | `YamaEngine/Input/InputModifierSystem.cs` | 1099 |
| `InputProcessor` | `class` | 7 | `YamaEngine/Input/InputProcessorSystem.cs` | 15 |
| `DeadzoneProcessor` | `class` | 7 | `YamaEngine/Input/InputProcessorSystem.cs` | 54 |
| `NormalizeProcessor` | `class` | 1 | `YamaEngine/Input/InputProcessorSystem.cs` | 120 |
| `NormalizeMode` | `enum` | 6 | `YamaEngine/Input/InputProcessorSystem.cs` | 126 |
| `ScaleProcessor` | `class` | 8 | `YamaEngine/Input/InputProcessorSystem.cs` | 190 |
| `InvertProcessor` | `class` | 8 | `YamaEngine/Input/InputProcessorSystem.cs` | 239 |
| `SmoothProcessor` | `class` | 6 | `YamaEngine/Input/InputProcessorSystem.cs` | 285 |
| `ProcessorPipeline` | `class` | 11 | `YamaEngine/Input/InputProcessorSystem.cs` | 346 |
| `ControlSchemeType` | `enum` | 0 | `YamaEngine/Input/InputRebindingReal.cs` | 25 |
| `ControlScheme` | `class` | 13 | `YamaEngine/Input/InputRebindingReal.cs` | 40 |
| `BindingRecord` | `class` | 5 | `YamaEngine/Input/InputRebindingReal.cs` | 128 |
| `ProcessorConfig` | `class` | 2 | `YamaEngine/Input/InputRebindingReal.cs` | 147 |
| `RebindState` | `enum` | 0 | `YamaEngine/Input/InputRebindingReal.cs` | 158 |
| `RebindUIData` | `class` | 7 | `YamaEngine/Input/InputRebindingReal.cs` | 169 |
| `InputRebindingReal` | `class` | 30 | `YamaEngine/Input/InputRebindingReal.cs` | 201 |
| `ControlScheme` | `class` | 11 | `YamaEngine/Input/InputRebindingSystem.cs` | 13 |
| `InputRebinding` | `class` | 11 | `YamaEngine/Input/InputRebindingSystem.cs` | 76 |
| `InputRebindingContext` | `class` | 0 | `YamaEngine/Input/InputRebindingSystem.cs` | 142 |
| `RebindingState` | `enum` | 16 | `YamaEngine/Input/InputRebindingSystem.cs` | 145 |
| `IRebindingUI` | `interface` | 0 | `YamaEngine/Input/InputRebindingSystem.cs` | 248 |
| `DefaultRebindingUI` | `class` | 6 | `YamaEngine/Input/InputRebindingSystem.cs` | 272 |
| `InputRebindingManager` | `class` | 20 | `YamaEngine/Input/InputRebindingSystem.cs` | 309 |
| `InputKey` | `enum` | 0 | `YamaEngine/Input/InputSystem.cs` | 7 |
| `InputAxis` | `enum` | 0 | `YamaEngine/Input/InputSystem.cs` | 28 |
| `InputAxisDirection` | `enum` | 0 | `YamaEngine/Input/InputSystem.cs` | 40 |
| `InputAction` | `class` | 18 | `YamaEngine/Input/InputSystem.cs` | 46 |
| `InputContext` | `class` | 9 | `YamaEngine/Input/InputSystem.cs` | 112 |
| `InputMappingProfile` | `class` | 4 | `YamaEngine/Input/InputSystem.cs` | 187 |
| `InputSystem` | `class` | 39 | `YamaEngine/Input/InputSystem.cs` | 195 |
| `InputDeviceTypeReal` | `enum` | 0 | `YamaEngine/Input/InputSystemReal.cs` | 25 |
| `KeyState` | `enum` | 0 | `YamaEngine/Input/InputSystemReal.cs` | 39 |
| `ButtonState` | `enum` | 0 | `YamaEngine/Input/InputSystemReal.cs` | 48 |
| `MouseButtonReal` | `enum` | 0 | `YamaEngine/Input/InputSystemReal.cs` | 57 |
| `GamepadButton` | `enum` | 0 | `YamaEngine/Input/InputSystemReal.cs` | 67 |
| `TouchPhase` | `enum` | 0 | `YamaEngine/Input/InputSystemReal.cs` | 89 |
| `MouseLockState` | `enum` | 0 | `YamaEngine/Input/InputSystemReal.cs` | 100 |
| `SensorType` | `enum` | 0 | `YamaEngine/Input/InputSystemReal.cs` | 108 |
| `InputDeviceReal` | `class` | 6 | `YamaEngine/Input/InputSystemReal.cs` | 124 |
| `KeyboardDevice` | `class` | 26 | `YamaEngine/Input/InputSystemReal.cs` | 144 |
| `MouseDevice` | `class` | 25 | `YamaEngine/Input/InputSystemReal.cs` | 409 |
| `GamepadDevice` | `class` | 23 | `YamaEngine/Input/InputSystemReal.cs` | 623 |
| `TouchPoint` | `struct` | 11 | `YamaEngine/Input/InputSystemReal.cs` | 861 |
| `TouchDevice` | `class` | 13 | `YamaEngine/Input/InputSystemReal.cs` | 901 |
| `SensorData` | `struct` | 7 | `YamaEngine/Input/InputSystemReal.cs` | 1059 |
| `SensorDevice` | `class` | 14 | `YamaEngine/Input/InputSystemReal.cs` | 1078 |
| `InputActionValueType` | `enum` | 0 | `YamaEngine/Input/InputSystemReal.cs` | 1253 |
| `InputActionBinding` | `class` | 5 | `YamaEngine/Input/InputSystemReal.cs` | 1263 |
| `IInputProcessorReal` | `interface` | 0 | `YamaEngine/Input/InputSystemReal.cs` | 1273 |
| `InputActionPhase` | `enum` | 0 | `YamaEngine/Input/InputSystemReal.cs` | 1279 |
| `InputActionReal` | `class` | 19 | `YamaEngine/Input/InputSystemReal.cs` | 1290 |
| `TriggerState` | `enum` | 0 | `YamaEngine/Input/InputTriggerSystem.cs` | 11 |
| `InputTrigger` | `class` | 4 | `YamaEngine/Input/InputTriggerSystem.cs` | 31 |
| `PressTrigger` | `class` | 2 | `YamaEngine/Input/InputTriggerSystem.cs` | 61 |
| `ReleaseTrigger` | `class` | 2 | `YamaEngine/Input/InputTriggerSystem.cs` | 88 |
| `HoldTrigger` | `class` | 6 | `YamaEngine/Input/InputTriggerSystem.cs` | 115 |
| `TapTrigger` | `class` | 4 | `YamaEngine/Input/InputTriggerSystem.cs` | 171 |
| `MultiTapTrigger` | `class` | 6 | `YamaEngine/Input/InputTriggerSystem.cs` | 213 |
| `SlowTapTrigger` | `class` | 3 | `YamaEngine/Input/InputTriggerSystem.cs` | 298 |
| `ThresholdTrigger` | `class` | 2 | `YamaEngine/Input/InputTriggerSystem.cs` | 333 |
| `ThresholdDirection` | `enum` | 4 | `YamaEngine/Input/InputTriggerSystem.cs` | 342 |
| `PulseTrigger` | `class` | 6 | `YamaEngine/Input/InputTriggerSystem.cs` | 420 |
| `CustomTrigger` | `class` | 6 | `YamaEngine/Input/InputTriggerSystem.cs` | 495 |
