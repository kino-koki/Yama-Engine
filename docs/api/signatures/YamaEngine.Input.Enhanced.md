# 签名倒排索引 · `YamaEngine.Input.Enhanced`

> 855 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 855 |
| 不同成员名 | 550 |
| 涉及类型 | 88 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Accelerometer` | `GamepadDevice` | `Vector3 Accelerometer` | `YamaEngine/Input/InputDeviceSystem.cs` | 525 |
| `Action` | `ActionBindingResolver` | `string Action` | `YamaEngine/Input/InputActionSystem.cs` | 1434 |
| `Action` | `BindingOverride` | `string Action` | `YamaEngine/Input/InputActionSystem.cs` | 1453 |
| `Action` | `BindingOverrideDTO` | `string Action` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 607 |
| `Action` | `InputRebinding` | `EnhancedInputAction? Action` | `YamaEngine/Input/InputRebindingSystem.cs` | 79 |
| `ActionMap` | `ActionBindingResolver` | `string ActionMap` | `YamaEngine/Input/InputActionSystem.cs` | 1433 |
| `ActionMap` | `BindingOverride` | `string ActionMap` | `YamaEngine/Input/InputActionSystem.cs` | 1451 |
| `ActionMap` | `BindingOverrideDTO` | `string ActionMap` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 606 |
| `ActionMaps` | `InputActionAsset` | `Dictionary<string, InputActionMap> ActionMaps` | `YamaEngine/Input/InputActionSystem.cs` | 993 |
| `Actions` | `ActionBindingResolver` | `List<ActionDTO> Actions` | `YamaEngine/Input/InputActionSystem.cs` | 1407 |
| `Actions` | `InputActionMap` | `Dictionary<string, EnhancedInputAction> Actions` | `YamaEngine/Input/InputActionSystem.cs` | 882 |
| `Actions` | `InputActionMapDTO` | `List<EnhancedInputActionDTO> Actions` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 557 |
| `ActiveActionCount` | `InputActionMap` | `int ActiveActionCount` | `YamaEngine/Input/InputActionSystem.cs` | 973 |
| `ActiveBrush` | `BrushManager` | `InputBrush ActiveBrush` | `YamaEngine/Input/InputBrushSystem.cs` | 650 |
| `ActiveScheme` | `InputRebindingManager` | `string? ActiveScheme` | `YamaEngine/Input/InputRebindingSystem.cs` | 326 |
| `ActiveTouches` | `TouchPhase` | `Dictionary<int, TouchPoint> ActiveTouches` | `YamaEngine/Input/InputDeviceSystem.cs` | 694 |
| `Add` | `ModifierPipeline` | `ModifierPipeline Add(InputModifier modifier)` | `YamaEngine/Input/InputModifierSystem.cs` | 988 |
| `Add` | `ProcessorPipeline` | `void Add(InputProcessor processor)` | `YamaEngine/Input/InputProcessorSystem.cs` | 362 |
| `AddAction` | `InputActionMap` | `EnhancedInputAction AddAction(string name, InputActionType type = InputActionType.Button, string description = "")` | `YamaEngine/Input/InputActionSystem.cs` | 906 |
| `AddActionMap` | `InputActionAsset` | `InputActionMap AddActionMap(string name, string? displayName = null, string description = "")` | `YamaEngine/Input/InputActionSystem.cs` | 1007 |
| `AddBinding` | `EnhancedInputAction` | `EnhancedInputAction AddBinding(InputBinding binding)` | `YamaEngine/Input/InputActionSystem.cs` | 529 |
| `AddBinding` | `EnhancedInputAction` | `EnhancedInputAction AddBinding(string path, string? groups = null)` | `YamaEngine/Input/InputActionSystem.cs` | 536 |
| `AddBindingOverride` | `ControlScheme` | `ControlScheme AddBindingOverride(BindingOverride bindingOverride)` | `YamaEngine/Input/InputRebindingSystem.cs` | 48 |
| `AddBrush` | `BrushManager` | `InputBrush AddBrush(string name, BrushType type = BrushType.Paint)` | `YamaEngine/Input/InputBrushSystem.cs` | 661 |
| `AddComposite` | `EnhancedInputAction` | `EnhancedInputAction AddComposite(string name, InputBindingComposite composite, params (string partName, string path)[] parts)` | `YamaEngine/Input/InputActionSystem.cs` | 544 |
| `AddControlScheme` | `InputRebindingManager` | `void AddControlScheme(ControlScheme scheme)` | `YamaEngine/Input/InputRebindingSystem.cs` | 345 |
| `AddGlobalProcessor` | `InputActionManager` | `void AddGlobalProcessor(InputProcessor processor)` | `YamaEngine/Input/InputActionSystem.cs` | 1604 |
| `AddRequiredDevice` | `ControlScheme` | `ControlScheme AddRequiredDevice(string deviceType)` | `YamaEngine/Input/InputRebindingSystem.cs` | 40 |
| `AddTextInput` | `KeyboardDevice` | `void AddTextInput(char c)` | `YamaEngine/Input/InputDeviceSystem.cs` | 293 |
| `AddTouchStart` | `TouchPhase` | `void AddTouchStart(int id, float x, float y, float pressure = 1f, float radius = 0f, float time = 0f)` | `YamaEngine/Input/InputDeviceSystem.cs` | 709 |
| `AirbrushSpread` | `PenType` | `float AirbrushSpread` | `YamaEngine/Input/InputBrushSystem.cs` | 313 |
| `Algorithm` | `SmoothModifier` | `SmoothAlgorithm Algorithm` | `YamaEngine/Input/InputModifierSystem.cs` | 688 |
| `AltPressed` | `KeyboardDevice` | `bool AltPressed` | `YamaEngine/Input/InputDeviceSystem.cs` | 246 |
| `AngularVelocity` | `HandRole` | `Vector3 AngularVelocity` | `YamaEngine/Input/InputDeviceSystem.cs` | 821 |
| `Apply` | `InputRebinding` | `void Apply()` | `YamaEngine/Input/InputRebindingSystem.cs` | 111 |
| `AxisComposite` | `AxisComposite` | `AxisComposite(string name = "Axis") : base(name, InputActionType.Axis)` | `YamaEngine/Input/InputActionSystem.cs` | 231 |
| `AxisCount` | `InputDeviceCapabilities` | `int AxisCount` | `YamaEngine/Input/InputDeviceSystem.cs` | 225 |
| `Begin` | `InputBrush` | `void Begin(Vector3 worldPosition, float pressure = 1f)` | `YamaEngine/Input/InputBrushSystem.cs` | 123 |
| `BeginActiveBrush` | `BrushManager` | `void BeginActiveBrush(Vector3 worldPosition, float pressure = 1f)` | `YamaEngine/Input/InputBrushSystem.cs` | 699 |
| `BindArrowKeys` | `EnhancedInputAction` | `EnhancedInputAction BindArrowKeys(string? groups = null)` | `YamaEngine/Input/InputActionSystem.cs` | 568 |
| `BindGamepadLeftStick` | `EnhancedInputAction` | `EnhancedInputAction BindGamepadLeftStick(string? groups = null)` | `YamaEngine/Input/InputActionSystem.cs` | 576 |
| `BindWASD` | `EnhancedInputAction` | `EnhancedInputAction BindWASD(string? groups = null)` | `YamaEngine/Input/InputActionSystem.cs` | 560 |
| `BindWithModifier` | `EnhancedInputAction` | `EnhancedInputAction BindWithModifier(string actionPath, string modifierPath, string? groups = null)` | `YamaEngine/Input/InputActionSystem.cs` | 582 |
| `BindingIndex` | `InputRebinding` | `int BindingIndex` | `YamaEngine/Input/InputRebindingSystem.cs` | 82 |
| `BindingOverride` | `BindingOverride` | `BindingOverride()` | `YamaEngine/Input/InputActionSystem.cs` | 1461 |
| `BindingOverride` | `BindingOverride` | `BindingOverride(string actionMap, string action, string originalBinding, string overrideBinding, string? controlScheme = null)` | `YamaEngine/Input/InputActionSystem.cs` | 1463 |
| `BindingOverrides` | `ActionBindingResolver` | `List<BindingOverrideDTΟ>? BindingOverrides` | `YamaEngine/Input/InputActionSystem.cs` | 1397 |
| `BindingOverrides` | `ControlScheme` | `List<BindingOverride> BindingOverrides` | `YamaEngine/Input/InputRebindingSystem.cs` | 28 |
| `BindingOverrides` | `ControlSchemeDTO` | `List<BindingOverrideDTO> BindingOverrides` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 600 |
| `BindingOverrides` | `InputActionAsset` | `List<BindingOverride> BindingOverrides` | `YamaEngine/Input/InputActionSystem.cs` | 999 |
| `BindingType` | `InputBinding` | `InputBindingType BindingType` | `YamaEngine/Input/InputActionSystem.cs` | 109 |
| `BindingType` | `InputBindingDTO` | `InputBindingType BindingType` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 576 |
| `Bindings` | `ActionBindingResolver` | `List<BindingDTO> Bindings` | `YamaEngine/Input/InputActionSystem.cs` | 1416 |
| `Bindings` | `EnhancedInputAction` | `List<InputBinding> Bindings` | `YamaEngine/Input/InputActionSystem.cs` | 457 |
| `Bindings` | `EnhancedInputActionDTO` | `List<InputBindingDTO> Bindings` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 567 |
| `BlockDuringWait` | `WaitInteraction` | `bool BlockDuringWait` | `YamaEngine/Input/InputInteractionSystem.cs` | 418 |
| `BrushManager` | `BrushManager` | `BrushManager()` | `YamaEngine/Input/InputBrushSystem.cs` | 658 |
| `Brushes` | `BrushManager` | `Dictionary<string, InputBrush> Brushes` | `YamaEngine/Input/InputBrushSystem.cs` | 647 |
| `ButtonA` | `GamepadDevice` | `const string ButtonA = "ButtonSouth"` | `YamaEngine/Input/InputDeviceSystem.cs` | 483 |
| `ButtonB` | `GamepadDevice` | `const string ButtonB = "ButtonEast"` | `YamaEngine/Input/InputDeviceSystem.cs` | 484 |
| `ButtonBack` | `GamepadDevice` | `const string ButtonBack = "Select"` | `YamaEngine/Input/InputDeviceSystem.cs` | 489 |
| `ButtonClickCount` | `MouseDevice` | `Dictionary<int, int> ButtonClickCount` | `YamaEngine/Input/InputDeviceSystem.cs` | 375 |
| `ButtonCount` | `InputDeviceCapabilities` | `int ButtonCount` | `YamaEngine/Input/InputDeviceSystem.cs` | 223 |
| `ButtonHome` | `GamepadDevice` | `const string ButtonHome = "Home"` | `YamaEngine/Input/InputDeviceSystem.cs` | 491 |
| `ButtonLB` | `GamepadDevice` | `const string ButtonLB = "LeftShoulder"` | `YamaEngine/Input/InputDeviceSystem.cs` | 487 |
| `ButtonLS` | `GamepadDevice` | `const string ButtonLS = "LeftStick"` | `YamaEngine/Input/InputDeviceSystem.cs` | 492 |
| `ButtonRB` | `GamepadDevice` | `const string ButtonRB = "RightShoulder"` | `YamaEngine/Input/InputDeviceSystem.cs` | 488 |
| `ButtonRS` | `GamepadDevice` | `const string ButtonRS = "RightStick"` | `YamaEngine/Input/InputDeviceSystem.cs` | 493 |
| `ButtonStart` | `GamepadDevice` | `const string ButtonStart = "Start"` | `YamaEngine/Input/InputDeviceSystem.cs` | 490 |
| `ButtonStates` | `MouseDevice` | `Dictionary<int, bool> ButtonStates` | `YamaEngine/Input/InputDeviceSystem.cs` | 372 |
| `ButtonValues` | `GamepadDevice` | `Dictionary<string, float> ButtonValues` | `YamaEngine/Input/InputDeviceSystem.cs` | 477 |
| `ButtonX` | `GamepadDevice` | `const string ButtonX = "ButtonWest"` | `YamaEngine/Input/InputDeviceSystem.cs` | 485 |
| `ButtonY` | `GamepadDevice` | `const string ButtonY = "ButtonNorth"` | `YamaEngine/Input/InputDeviceSystem.cs` | 486 |
| `Buttons` | `GamepadDevice` | `Dictionary<string, bool> Buttons` | `YamaEngine/Input/InputDeviceSystem.cs` | 474 |
| `Buttons` | `HandRole` | `Dictionary<string, bool> Buttons` | `YamaEngine/Input/InputDeviceSystem.cs` | 830 |
| `CalculateFalloff` | `InputBrush` | `float CalculateFalloff(float distance)` | `YamaEngine/Input/InputBrushSystem.cs` | 203 |
| `Cancel` | `InteractionResult` | `static InteractionResult Cancel` | `YamaEngine/Input/InputInteractionSystem.cs` | 84 |
| `Cancel` | `RebindingState` | `void Cancel()` | `YamaEngine/Input/InputRebindingSystem.cs` | 214 |
| `CancelAllTouches` | `TouchPhase` | `void CancelAllTouches()` | `YamaEngine/Input/InputDeviceSystem.cs` | 755 |
| `CancelRebinding` | `InputRebindingManager` | `void CancelRebinding()` | `YamaEngine/Input/InputRebindingSystem.cs` | 401 |
| `Canceled` | `InteractionResult` | `bool Canceled` | `YamaEngine/Input/InputInteractionSystem.cs` | 75 |
| `CanceledCallback` | `EnhancedInputAction` | `Action<EnhancedInputAction>? CanceledCallback` | `YamaEngine/Input/InputActionSystem.cs` | 510 |
| `Capabilities` | `InputDevice` | `InputDeviceCapabilities Capabilities` | `YamaEngine/Input/InputDeviceSystem.cs` | 83 |
| `Center` | `GestureInfo` | `Vector2 Center` | `YamaEngine/Input/InputBrushSystem.cs` | 387 |
| `ClampModifier` | `ClampModifier` | `ClampModifier(float min = -1f, float max = 1f) : base("Clamp")` | `YamaEngine/Input/InputModifierSystem.cs` | 879 |
| `Clear` | `ModifierPipeline` | `void Clear()` | `YamaEngine/Input/InputModifierSystem.cs` | 1005 |
| `Clear` | `ProcessorPipeline` | `void Clear()` | `YamaEngine/Input/InputProcessorSystem.cs` | 372 |
| `ClearAllInput` | `InputDeviceManager` | `void ClearAllInput()` | `YamaEngine/Input/InputDeviceSystem.cs` | 1164 |
| `ClearAllKeys` | `KeyboardDevice` | `void ClearAllKeys()` | `YamaEngine/Input/InputDeviceSystem.cs` | 339 |
| `ClearTriggerEffects` | `DualSenseDevice` | `void ClearTriggerEffects()` | `YamaEngine/Input/InputDeviceSystem.cs` | 964 |
| `Complete` | `RebindingState` | `void Complete(string newBindingPath)` | `YamaEngine/Input/InputRebindingSystem.cs` | 203 |
| `CompleteTime` | `InputRebinding` | `float CompleteTime` | `YamaEngine/Input/InputRebindingSystem.cs` | 97 |
| `CompletedCallback` | `EnhancedInputAction` | `Action<EnhancedInputAction>? CompletedCallback` | `YamaEngine/Input/InputActionSystem.cs` | 508 |
| `CompositeName` | `ActionBindingResolver` | `string? CompositeName` | `YamaEngine/Input/InputActionSystem.cs` | 1427 |
| `CompositeName` | `InputBinding` | `string? CompositeName` | `YamaEngine/Input/InputActionSystem.cs` | 112 |
| `CompositeName` | `InputBindingDTO` | `string? CompositeName` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 577 |
| `CompositePart` | `ActionBindingResolver` | `string? CompositePart` | `YamaEngine/Input/InputActionSystem.cs` | 1428 |
| `CompositePart` | `InputBinding` | `string? CompositePart` | `YamaEngine/Input/InputActionSystem.cs` | 115 |
| `CompositePart` | `InputBindingDTO` | `string? CompositePart` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 578 |
| `Composites` | `EnhancedInputAction` | `Dictionary<string, InputBindingComposite> Composites` | `YamaEngine/Input/InputActionSystem.cs` | 460 |
| `Composites` | `EnhancedInputActionDTO` | `List<InputBindingCompositeDTO> Composites` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 568 |
| `ConnectedDeviceCount` | `InputDeviceManager` | `int ConnectedDeviceCount` | `YamaEngine/Input/InputDeviceSystem.cs` | 1145 |
| `ConnectionState` | `InputDevice` | `DeviceConnectionState ConnectionState` | `YamaEngine/Input/InputDeviceSystem.cs` | 86 |
| `ContinuousTrigger` | `HoldInteraction` | `bool ContinuousTrigger` | `YamaEngine/Input/InputInteractionSystem.cs` | 106 |
| `Continuously` | `HoldTrigger` | `bool Continuously` | `YamaEngine/Input/InputTriggerSystem.cs` | 124 |
| `ControlScheme` | `ActionBindingResolver` | `string? ControlScheme` | `YamaEngine/Input/InputActionSystem.cs` | 1406 |
| `ControlScheme` | `ActionBindingResolver` | `string? ControlScheme` | `YamaEngine/Input/InputActionSystem.cs` | 1437 |
| `ControlScheme` | `BindingOverride` | `string? ControlScheme` | `YamaEngine/Input/InputActionSystem.cs` | 1459 |
| `ControlScheme` | `BindingOverrideDTO` | `string? ControlScheme` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 610 |
| `ControlScheme` | `ControlScheme` | `ControlScheme(string name, string? displayName = null)` | `YamaEngine/Input/InputRebindingSystem.cs` | 33 |
| `ControlScheme` | `InputActionMap` | `string? ControlScheme` | `YamaEngine/Input/InputActionSystem.cs` | 885 |
| `ControlScheme` | `InputActionMapDTO` | `string? ControlScheme` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 556 |
| `ControlScheme` | `InputRebinding` | `string? ControlScheme` | `YamaEngine/Input/InputRebindingSystem.cs` | 91 |
| `ControlScheme` | `RebindingState` | `string? ControlScheme` | `YamaEngine/Input/InputRebindingSystem.cs` | 182 |
| `ControlSchemes` | `InputActionAsset` | `List<ControlScheme> ControlSchemes` | `YamaEngine/Input/InputActionSystem.cs` | 996 |
| `ControlSchemes` | `InputRebindingManager` | `Dictionary<string, ControlScheme> ControlSchemes` | `YamaEngine/Input/InputRebindingSystem.cs` | 323 |
| `CreateTriggerFromType` | `ActionBindingResolver` | `static InputTrigger CreateTriggerFromType(string typeName, Dictionary<string, float>? parameters = null)` | `YamaEngine/Input/InputActionSystem.cs` | 1364 |
| `CtrlPressed` | `KeyboardDevice` | `bool CtrlPressed` | `YamaEngine/Input/InputDeviceSystem.cs` | 244 |
| `CurrentContext` | `InputRebindingManager` | `InputRebindingContext? CurrentContext` | `YamaEngine/Input/InputRebindingSystem.cs` | 332 |
| `CurrentGesture` | `GestureInfo` | `GestureType CurrentGesture` | `YamaEngine/Input/InputBrushSystem.cs` | 435 |
| `CurrentHoldTime` | `HoldModifier` | `float CurrentHoldTime` | `YamaEngine/Input/InputModifierSystem.cs` | 58 |
| `CurrentHoldTime` | `PressModifier` | `float CurrentHoldTime` | `YamaEngine/Input/InputModifierSystem.cs` | 208 |
| `CurrentHoldTime` | `TapModifier` | `float CurrentHoldTime` | `YamaEngine/Input/InputModifierSystem.cs` | 103 |
| `CurrentPhase` | `InputInteraction` | `InteractionPhase CurrentPhase` | `YamaEngine/Input/InputInteractionSystem.cs` | 19 |
| `CurrentPressure` | `InputBrush` | `float CurrentPressure` | `YamaEngine/Input/InputBrushSystem.cs` | 106 |
| `CurrentTime` | `DoubleTapModifier` | `float CurrentTime` | `YamaEngine/Input/InputModifierSystem.cs` | 143 |
| `CurrentVersion` | `ActionBindingResolver` | `const int CurrentVersion = 3` | `YamaEngine/Input/InputActionSystem.cs` | 1101 |
| `CurrentVersion` | `InputActionAssetSerialization` | `const int CurrentVersion = 2` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 19 |
| `CurveModifier` | `CurveModifier` | `CurveModifier(float exponent = 1.0f) : base("Curve")` | `YamaEngine/Input/InputModifierSystem.cs` | 1066 |
| `CustomModifier` | `CustomModifier` | `CustomModifier(Func<float, float> processFloat) : base("Custom")` | `YamaEngine/Input/InputModifierSystem.cs` | 928 |
| `CustomModifier` | `CustomModifier` | `CustomModifier(string name, Func<float, float> processFloat) : base(name)` | `YamaEngine/Input/InputModifierSystem.cs` | 933 |
| `CustomModifier` | `CustomModifier` | `CustomModifier(` | `YamaEngine/Input/InputModifierSystem.cs` | 938 |
| `CustomTrigger` | `CustomTrigger` | `CustomTrigger(Func<EnhancedInputAction, float, float, TriggerState> evaluateFunc, string name = "Custom")` | `YamaEngine/Input/InputTriggerSystem.cs` | 503 |
| `CustomTrigger` | `CustomTrigger` | `CustomTrigger(` | `YamaEngine/Input/InputTriggerSystem.cs` | 509 |
| `DPad` | `GamepadDevice` | `Vector2 DPad` | `YamaEngine/Input/InputDeviceSystem.cs` | 480 |
| `DeadZoneModifier` | `DeadZoneModifier` | `DeadZoneModifier(float min = 0.1f, float max = 1.0f, DeadZoneType type = DeadZoneType.Inner)` | `YamaEngine/Input/InputModifierSystem.cs` | 285 |
| `DeadzoneProcessor` | `DeadzoneProcessor` | `DeadzoneProcessor(float min = 0.1f, float max = 1.0f, bool radial = true) : base("Deadzone")` | `YamaEngine/Input/InputProcessorSystem.cs` | 65 |
| `Delta` | `MouseDevice` | `Vector2 Delta` | `YamaEngine/Input/InputDeviceSystem.cs` | 363 |
| `Delta` | `TouchPoint` | `Vector2 Delta` | `YamaEngine/Input/InputDeviceSystem.cs` | 669 |
| `Description` | `ActionBindingResolver` | `string? Description` | `YamaEngine/Input/InputActionSystem.cs` | 1404 |
| `Description` | `ActionBindingResolver` | `string? Description` | `YamaEngine/Input/InputActionSystem.cs` | 1414 |
| `Description` | `ControlScheme` | `string Description` | `YamaEngine/Input/InputRebindingSystem.cs` | 22 |
| `Description` | `ControlSchemeDTO` | `string Description` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 597 |
| `Description` | `EnhancedInputAction` | `string Description` | `YamaEngine/Input/InputActionSystem.cs` | 454 |
| `Description` | `EnhancedInputActionDTO` | `string Description` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 565 |
| `Description` | `InputActionMap` | `string Description` | `YamaEngine/Input/InputActionSystem.cs` | 873 |
| `Description` | `InputActionMapDTO` | `string Description` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 553 |
| `DeserializeFromBinary` | `InputActionAssetSerialization` | `static InputActionAsset DeserializeFromBinary(byte[] data)` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 96 |
| `DeserializeFromFile` | `InputActionAssetSerialization` | `static InputActionAsset DeserializeFromFile(string filePath)` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 87 |
| `DeserializeFromJson` | `InputActionAssetSerialization` | `static InputActionAsset DeserializeFromJson(string json)` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 71 |
| `DeviceId` | `InputDevice` | `string DeviceId` | `YamaEngine/Input/InputDeviceSystem.cs` | 74 |
| `DeviceManager` | `InputActionManager` | `InputDeviceManager? DeviceManager` | `YamaEngine/Input/InputActionSystem.cs` | 1506 |
| `DeviceType` | `InputDevice` | `InputDeviceType DeviceType` | `YamaEngine/Input/InputDeviceSystem.cs` | 71 |
| `Direction` | `GestureInfo` | `SwipeDirection Direction` | `YamaEngine/Input/InputBrushSystem.cs` | 385 |
| `Direction` | `ThresholdDirection` | `ThresholdDirection Direction` | `YamaEngine/Input/InputTriggerSystem.cs` | 353 |
| `Disable` | `InputActionAsset` | `void Disable()` | `YamaEngine/Input/InputActionSystem.cs` | 1042 |
| `Disable` | `InputActionMap` | `void Disable()` | `YamaEngine/Input/InputActionSystem.cs` | 948 |
| `DisableAll` | `InputActionManager` | `void DisableAll()` | `YamaEngine/Input/InputActionSystem.cs` | 1642 |
| `DisableMap` | `InputActionAsset` | `void DisableMap(string mapName)` | `YamaEngine/Input/InputActionSystem.cs` | 1054 |
| `DisableMap` | `InputActionManager` | `void DisableMap(string mapName)` | `YamaEngine/Input/InputActionSystem.cs` | 1654 |
| `DisplayName` | `ActionBindingResolver` | `string? DisplayName` | `YamaEngine/Input/InputActionSystem.cs` | 1403 |
| `DisplayName` | `ControlScheme` | `string DisplayName` | `YamaEngine/Input/InputRebindingSystem.cs` | 19 |
| `DisplayName` | `ControlSchemeDTO` | `string DisplayName` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 596 |
| `DisplayName` | `InputActionMap` | `string DisplayName` | `YamaEngine/Input/InputActionSystem.cs` | 870 |
| `DisplayName` | `InputActionMapDTO` | `string DisplayName` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 552 |
| `DoubleTapCompleted` | `DoubleTapModifier` | `bool DoubleTapCompleted` | `YamaEngine/Input/InputModifierSystem.cs` | 139 |
| `DoubleTapModifier` | `DoubleTapModifier` | `DoubleTapModifier(float maxInterval = 0.4f) : base("DoubleTap")` | `YamaEngine/Input/InputModifierSystem.cs` | 149 |
| `DpadComposite` | `DpadComposite` | `DpadComposite(string name = "Dpad") : base(name, InputActionType.Vector2)` | `YamaEngine/Input/InputActionSystem.cs` | 260 |
| `DualSenseDevice` | `DualSenseDevice` | `DualSenseDevice() : base()` | `YamaEngine/Input/InputDeviceSystem.cs` | 946 |
| `Duration` | `GestureInfo` | `float Duration` | `YamaEngine/Input/InputBrushSystem.cs` | 395 |
| `Duration` | `TouchPoint` | `float Duration` | `YamaEngine/Input/InputDeviceSystem.cs` | 679 |
| `Duration` | `WaitInteraction` | `float Duration` | `YamaEngine/Input/InputInteractionSystem.cs` | 415 |
| `EffectiveStrength` | `InputBrush` | `float EffectiveStrength` | `YamaEngine/Input/InputBrushSystem.cs` | 98 |
| `ElapsedTime` | `RebindingState` | `float ElapsedTime` | `YamaEngine/Input/InputRebindingSystem.cs` | 173 |
| `Enable` | `InputActionAsset` | `void Enable()` | `YamaEngine/Input/InputActionSystem.cs` | 1036 |
| `Enable` | `InputActionMap` | `void Enable()` | `YamaEngine/Input/InputActionSystem.cs` | 941 |
| `EnableAll` | `InputActionManager` | `void EnableAll()` | `YamaEngine/Input/InputActionSystem.cs` | 1636 |
| `EnableMap` | `InputActionAsset` | `void EnableMap(string mapName)` | `YamaEngine/Input/InputActionSystem.cs` | 1048 |
| `EnableMap` | `InputActionManager` | `void EnableMap(string mapName)` | `YamaEngine/Input/InputActionSystem.cs` | 1648 |
| `Enabled` | `ActionBindingResolver` | `bool Enabled` | `YamaEngine/Input/InputActionSystem.cs` | 1415 |
| `Enabled` | `ActionBindingResolver` | `bool Enabled` | `YamaEngine/Input/InputActionSystem.cs` | 1426 |
| `Enabled` | `EnhancedInputAction` | `bool Enabled` | `YamaEngine/Input/InputActionSystem.cs` | 484 |
| `Enabled` | `EnhancedInputActionDTO` | `bool Enabled` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 566 |
| `Enabled` | `InputActionMap` | `bool Enabled` | `YamaEngine/Input/InputActionSystem.cs` | 879 |
| `Enabled` | `InputActionMapDTO` | `bool Enabled` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 555 |
| `Enabled` | `InputBinding` | `bool Enabled` | `YamaEngine/Input/InputActionSystem.cs` | 130 |
| `Enabled` | `InputBindingDTO` | `bool Enabled` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 580 |
| `Enabled` | `InputBrush` | `bool Enabled` | `YamaEngine/Input/InputBrushSystem.cs` | 57 |
| `Enabled` | `InputModifier` | `bool Enabled` | `YamaEngine/Input/InputModifierSystem.cs` | 20 |
| `Enabled` | `InputProcessor` | `bool Enabled` | `YamaEngine/Input/InputProcessorSystem.cs` | 24 |
| `End` | `InputBrush` | `void End()` | `YamaEngine/Input/InputBrushSystem.cs` | 160 |
| `EndActiveBrush` | `BrushManager` | `void EndActiveBrush()` | `YamaEngine/Input/InputBrushSystem.cs` | 705 |
| `EndTouch` | `TouchPhase` | `void EndTouch(int id)` | `YamaEngine/Input/InputDeviceSystem.cs` | 743 |
| `EndedTouches` | `TouchPhase` | `List<TouchPoint> EndedTouches` | `YamaEngine/Input/InputDeviceSystem.cs` | 700 |
| `EnhancedInputAction` | `EnhancedInputAction` | `EnhancedInputAction(string name, InputActionType type = InputActionType.Button, string description = "")` | `YamaEngine/Input/InputActionSystem.cs` | 521 |
| `Evaluate` | `AxisComposite` | `override float Evaluate()` | `YamaEngine/Input/InputActionSystem.cs` | 233 |
| `Evaluate` | `CustomTrigger` | `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | `YamaEngine/Input/InputTriggerSystem.cs` | 518 |
| `Evaluate` | `DpadComposite` | `override float Evaluate()` | `YamaEngine/Input/InputActionSystem.cs` | 262 |
| `Evaluate` | `HoldTrigger` | `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | `YamaEngine/Input/InputTriggerSystem.cs` | 133 |
| `Evaluate` | `InputBindingComposite` | `abstract float Evaluate()` | `YamaEngine/Input/InputActionSystem.cs` | 215 |
| `Evaluate` | `InputTrigger` | `abstract TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | `YamaEngine/Input/InputTriggerSystem.cs` | 48 |
| `Evaluate` | `MultiTapTrigger` | `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | `YamaEngine/Input/InputTriggerSystem.cs` | 239 |
| `Evaluate` | `OneModifierComposite` | `override float Evaluate()` | `YamaEngine/Input/InputActionSystem.cs` | 342 |
| `Evaluate` | `PressTrigger` | `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | `YamaEngine/Input/InputTriggerSystem.cs` | 65 |
| `Evaluate` | `PulseTrigger` | `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | `YamaEngine/Input/InputTriggerSystem.cs` | 442 |
| `Evaluate` | `ReleaseTrigger` | `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | `YamaEngine/Input/InputTriggerSystem.cs` | 92 |
| `Evaluate` | `SlowTapTrigger` | `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | `YamaEngine/Input/InputTriggerSystem.cs` | 308 |
| `Evaluate` | `TapTrigger` | `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | `YamaEngine/Input/InputTriggerSystem.cs` | 184 |
| `Evaluate` | `ThresholdDirection` | `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | `YamaEngine/Input/InputTriggerSystem.cs` | 363 |
| `Evaluate` | `TwoModifiersComposite` | `override float Evaluate()` | `YamaEngine/Input/InputActionSystem.cs` | 370 |
| `Evaluate` | `Vector2Composite` | `override float Evaluate()` | `YamaEngine/Input/InputActionSystem.cs` | 303 |
| `Evaluate` | `Vector3Composite` | `override float Evaluate()` | `YamaEngine/Input/InputActionSystem.cs` | 403 |
| `EvaluateFunc` | `CustomTrigger` | `Func<EnhancedInputAction, float, float, TriggerState> EvaluateFunc` | `YamaEngine/Input/InputTriggerSystem.cs` | 498 |
| `EvaluateVector2` | `AxisComposite` | `override Vector2 EvaluateVector2()` | `YamaEngine/Input/InputActionSystem.cs` | 240 |
| `EvaluateVector2` | `DpadComposite` | `override Vector2 EvaluateVector2()` | `YamaEngine/Input/InputActionSystem.cs` | 268 |
| `EvaluateVector2` | `InputBindingComposite` | `abstract Vector2 EvaluateVector2()` | `YamaEngine/Input/InputActionSystem.cs` | 216 |
| `EvaluateVector2` | `OneModifierComposite` | `override Vector2 EvaluateVector2()` | `YamaEngine/Input/InputActionSystem.cs` | 349 |
| `EvaluateVector2` | `TwoModifiersComposite` | `override Vector2 EvaluateVector2()` | `YamaEngine/Input/InputActionSystem.cs` | 378 |
| `EvaluateVector2` | `Vector2Composite` | `override Vector2 EvaluateVector2()` | `YamaEngine/Input/InputActionSystem.cs` | 309 |
| `EvaluateVector2` | `Vector3Composite` | `override Vector2 EvaluateVector2()` | `YamaEngine/Input/InputActionSystem.cs` | 409 |
| `EvaluateVector3` | `AxisComposite` | `override Vector3 EvaluateVector3()` | `YamaEngine/Input/InputActionSystem.cs` | 241 |
| `EvaluateVector3` | `DpadComposite` | `override Vector3 EvaluateVector3()` | `YamaEngine/Input/InputActionSystem.cs` | 280 |
| `EvaluateVector3` | `InputBindingComposite` | `abstract Vector3 EvaluateVector3()` | `YamaEngine/Input/InputActionSystem.cs` | 217 |
| `EvaluateVector3` | `OneModifierComposite` | `override Vector3 EvaluateVector3()` | `YamaEngine/Input/InputActionSystem.cs` | 350 |
| `EvaluateVector3` | `TwoModifiersComposite` | `override Vector3 EvaluateVector3()` | `YamaEngine/Input/InputActionSystem.cs` | 379 |
| `EvaluateVector3` | `Vector2Composite` | `override Vector3 EvaluateVector3()` | `YamaEngine/Input/InputActionSystem.cs` | 321 |
| `EvaluateVector3` | `Vector3Composite` | `override Vector3 EvaluateVector3()` | `YamaEngine/Input/InputActionSystem.cs` | 411 |
| `ExcludedDevices` | `RebindingState` | `List<string> ExcludedDevices` | `YamaEngine/Input/InputRebindingSystem.cs` | 176 |
| `ExcludedPaths` | `RebindingState` | `List<string> ExcludedPaths` | `YamaEngine/Input/InputRebindingSystem.cs` | 179 |
| `ExpectedControlType` | `EnhancedInputAction` | `InputActionType ExpectedControlType` | `YamaEngine/Input/InputActionSystem.cs` | 451 |
| `ExpectedControlType` | `EnhancedInputActionDTO` | `InputActionType ExpectedControlType` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 564 |
| `Exponent` | `CurveModifier` | `float Exponent` | `YamaEngine/Input/InputModifierSystem.cs` | 1064 |
| `Export` | `HotReloadWatcher` | `static void Export(InputActionAsset asset, string filePath)` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 477 |
| `ExportOverrides` | `HotReloadWatcher` | `static void ExportOverrides(InputActionAsset asset, string filePath)` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 493 |
| `Factor` | `ScaleModifier` | `float Factor` | `YamaEngine/Input/InputModifierSystem.cs` | 378 |
| `Factor` | `ScaleProcessor` | `float Factor` | `YamaEngine/Input/InputProcessorSystem.cs` | 193 |
| `Falloff` | `InputBrush` | `BrushFalloff Falloff` | `YamaEngine/Input/InputBrushSystem.cs` | 66 |
| `FindAction` | `InputActionAsset` | `EnhancedInputAction? FindAction(string actionName)` | `YamaEngine/Input/InputActionSystem.cs` | 1077 |
| `FindAction` | `InputActionManager` | `EnhancedInputAction? FindAction(string actionName)` | `YamaEngine/Input/InputActionSystem.cs` | 1660 |
| `FindAction` | `InputActionManager` | `EnhancedInputAction? FindAction(string mapName, string actionName)` | `YamaEngine/Input/InputActionSystem.cs` | 1671 |
| `FindActions` | `InputActionAsset` | `List<EnhancedInputAction> FindActions(Predicate<EnhancedInputAction> predicate)` | `YamaEngine/Input/InputActionSystem.cs` | 1063 |
| `FindDevice` | `InputDeviceManager` | `InputDevice? FindDevice(string deviceId)` | `YamaEngine/Input/InputDeviceSystem.cs` | 1125 |
| `FindDeviceByName` | `InputDeviceManager` | `InputDevice? FindDeviceByName(string name)` | `YamaEngine/Input/InputDeviceSystem.cs` | 1135 |
| `FindOverride` | `ControlScheme` | `BindingOverride? FindOverride(string actionMap, string actionName)` | `YamaEngine/Input/InputRebindingSystem.cs` | 58 |
| `FingerCount` | `GestureInfo` | `int FingerCount` | `YamaEngine/Input/InputBrushSystem.cs` | 389 |
| `FingerCurls` | `HandRole` | `float[] FingerCurls` | `YamaEngine/Input/InputDeviceSystem.cs` | 824 |
| `FingerTouches` | `HandRole` | `bool[] FingerTouches` | `YamaEngine/Input/InputDeviceSystem.cs` | 827 |
| `FirstTapTime` | `DoubleTapModifier` | `float FirstTapTime` | `YamaEngine/Input/InputModifierSystem.cs` | 135 |
| `Flow` | `InputBrush` | `float Flow` | `YamaEngine/Input/InputBrushSystem.cs` | 81 |
| `GamepadDevice` | `GamepadDevice` | `GamepadDevice() : base("Gamepad", InputDeviceType.Gamepad)` | `YamaEngine/Input/InputDeviceSystem.cs` | 529 |
| `GestureSystem` | `BrushManager` | `InputGestureSystem GestureSystem` | `YamaEngine/Input/InputBrushSystem.cs` | 656 |
| `GetAction` | `InputActionMap` | `EnhancedInputAction? GetAction(string name)` | `YamaEngine/Input/InputActionSystem.cs` | 923 |
| `GetActionMap` | `InputActionAsset` | `InputActionMap? GetActionMap(string name)` | `YamaEngine/Input/InputActionSystem.cs` | 1018 |
| `GetActionNames` | `InputActionMap` | `IEnumerable<string> GetActionNames()` | `YamaEngine/Input/InputActionSystem.cs` | 970 |
| `GetActiveScheme` | `InputRebindingManager` | `ControlScheme? GetActiveScheme()` | `YamaEngine/Input/InputRebindingSystem.cs` | 442 |
| `GetAllDevices` | `InputDeviceManager` | `IReadOnlyList<InputDevice> GetAllDevices()` | `YamaEngine/Input/InputDeviceSystem.cs` | 1104 |
| `GetAllMaps` | `InputActionAsset` | `IEnumerable<InputActionMap> GetAllMaps()` | `YamaEngine/Input/InputActionSystem.cs` | 1060 |
| `GetAssets` | `InputActionManager` | `IReadOnlyList<InputActionAsset> GetAssets()` | `YamaEngine/Input/InputActionSystem.cs` | 1684 |
| `GetBrushNames` | `BrushManager` | `IEnumerable<string> GetBrushNames()` | `YamaEngine/Input/InputBrushSystem.cs` | 711 |
| `GetButton` | `GamepadDevice` | `bool GetButton(string button)` | `YamaEngine/Input/InputDeviceSystem.cs` | 605 |
| `GetButton` | `MouseDevice` | `bool GetButton(int button)` | `YamaEngine/Input/InputDeviceSystem.cs` | 440 |
| `GetCurrentRebinding` | `RebindingState` | `InputRebinding? GetCurrentRebinding()` | `YamaEngine/Input/InputRebindingSystem.cs` | 237 |
| `GetDefaultScheme` | `InputRebindingManager` | `ControlScheme? GetDefaultScheme()` | `YamaEngine/Input/InputRebindingSystem.cs` | 448 |
| `GetDevicesByType` | `InputDeviceManager` | `IReadOnlyList<InputDevice> GetDevicesByType(InputDeviceType type)` | `YamaEngine/Input/InputDeviceSystem.cs` | 1107 |
| `GetKeyState` | `KeyboardDevice` | `bool GetKeyState(string key)` | `YamaEngine/Input/InputDeviceSystem.cs` | 308 |
| `GetPartNames` | `AxisComposite` | `override IEnumerable<string> GetPartNames()` | `YamaEngine/Input/InputActionSystem.cs` | 243 |
| `GetPartNames` | `DpadComposite` | `override IEnumerable<string> GetPartNames()` | `YamaEngine/Input/InputActionSystem.cs` | 282 |
| `GetPartNames` | `InputBindingComposite` | `abstract IEnumerable<string> GetPartNames()` | `YamaEngine/Input/InputActionSystem.cs` | 220 |
| `GetPartNames` | `OneModifierComposite` | `override IEnumerable<string> GetPartNames()` | `YamaEngine/Input/InputActionSystem.cs` | 352 |
| `GetPartNames` | `TwoModifiersComposite` | `override IEnumerable<string> GetPartNames()` | `YamaEngine/Input/InputActionSystem.cs` | 381 |
| `GetPartNames` | `Vector2Composite` | `override IEnumerable<string> GetPartNames()` | `YamaEngine/Input/InputActionSystem.cs` | 323 |
| `GetPartNames` | `Vector3Composite` | `override IEnumerable<string> GetPartNames()` | `YamaEngine/Input/InputActionSystem.cs` | 425 |
| `GetRebindingHistory` | `InputRebindingManager` | `IReadOnlyList<InputRebinding> GetRebindingHistory()` | `YamaEngine/Input/InputRebindingSystem.cs` | 420 |
| `GetSchemeNames` | `InputRebindingManager` | `IEnumerable<string> GetSchemeNames()` | `YamaEngine/Input/InputRebindingSystem.cs` | 439 |
| `GetTouch` | `TouchPhase` | `TouchPoint? GetTouch(int id)` | `YamaEngine/Input/InputDeviceSystem.cs` | 766 |
| `GlobalProcessors` | `InputActionManager` | `List<InputProcessor> GlobalProcessors` | `YamaEngine/Input/InputActionSystem.cs` | 1503 |
| `GripValue` | `HandRole` | `float GripValue` | `YamaEngine/Input/InputDeviceSystem.cs` | 836 |
| `Groups` | `ActionBindingResolver` | `string? Groups` | `YamaEngine/Input/InputActionSystem.cs` | 1424 |
| `Groups` | `InputBinding` | `string? Groups` | `YamaEngine/Input/InputActionSystem.cs` | 118 |
| `Groups` | `InputBindingDTO` | `string? Groups` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 579 |
| `GyroscopeEnabled` | `GamepadDevice` | `bool GyroscopeEnabled` | `YamaEngine/Input/InputDeviceSystem.cs` | 527 |
| `GyroscopeRate` | `GamepadDevice` | `Vector3 GyroscopeRate` | `YamaEngine/Input/InputDeviceSystem.cs` | 523 |
| `HDRumbleFrequency` | `SwitchProDevice` | `float HDRumbleFrequency` | `YamaEngine/Input/InputDeviceSystem.cs` | 903 |
| `HDRumbleIntensity` | `SwitchProDevice` | `float HDRumbleIntensity` | `YamaEngine/Input/InputDeviceSystem.cs` | 900 |
| `Hardness` | `PenType` | `float Hardness` | `YamaEngine/Input/InputBrushSystem.cs` | 310 |
| `HasAccelerometer` | `InputDeviceCapabilities` | `bool HasAccelerometer` | `YamaEngine/Input/InputDeviceSystem.cs` | 207 |
| `HasAdaptiveTriggers` | `InputDeviceCapabilities` | `bool HasAdaptiveTriggers` | `YamaEngine/Input/InputDeviceSystem.cs` | 219 |
| `HasAxes` | `InputDeviceCapabilities` | `bool HasAxes` | `YamaEngine/Input/InputDeviceSystem.cs` | 195 |
| `HasButtons` | `InputDeviceCapabilities` | `bool HasButtons` | `YamaEngine/Input/InputDeviceSystem.cs` | 193 |
| `HasFirstTap` | `DoubleTapModifier` | `bool HasFirstTap` | `YamaEngine/Input/InputModifierSystem.cs` | 147 |
| `HasForceFeedback` | `InputDeviceCapabilities` | `bool HasForceFeedback` | `YamaEngine/Input/InputDeviceSystem.cs` | 215 |
| `HasGyroscope` | `InputDeviceCapabilities` | `bool HasGyroscope` | `YamaEngine/Input/InputDeviceSystem.cs` | 205 |
| `HasHDRumble` | `InputDeviceCapabilities` | `bool HasHDRumble` | `YamaEngine/Input/InputDeviceSystem.cs` | 221 |
| `HasLED` | `InputDeviceCapabilities` | `bool HasLED` | `YamaEngine/Input/InputDeviceSystem.cs` | 209 |
| `HasPointer` | `InputDeviceCapabilities` | `bool HasPointer` | `YamaEngine/Input/InputDeviceSystem.cs` | 211 |
| `HasRumble` | `InputDeviceCapabilities` | `bool HasRumble` | `YamaEngine/Input/InputDeviceSystem.cs` | 201 |
| `HasSpatialTracking` | `InputDeviceCapabilities` | `bool HasSpatialTracking` | `YamaEngine/Input/InputDeviceSystem.cs` | 217 |
| `HasSticks` | `InputDeviceCapabilities` | `bool HasSticks` | `YamaEngine/Input/InputDeviceSystem.cs` | 197 |
| `HasTextInput` | `InputDeviceCapabilities` | `bool HasTextInput` | `YamaEngine/Input/InputDeviceSystem.cs` | 213 |
| `HasTouchpad` | `GamepadDevice` | `bool HasTouchpad` | `YamaEngine/Input/InputDeviceSystem.cs` | 515 |
| `HasTouchpad` | `InputDeviceCapabilities` | `bool HasTouchpad` | `YamaEngine/Input/InputDeviceSystem.cs` | 203 |
| `HasTriggers` | `InputDeviceCapabilities` | `bool HasTriggers` | `YamaEngine/Input/InputDeviceSystem.cs` | 199 |
| `HasValue` | `InputBinding` | `bool HasValue` | `YamaEngine/Input/InputActionSystem.cs` | 145 |
| `Hide` | `DefaultRebindingUI` | `void Hide()` | `YamaEngine/Input/InputRebindingSystem.cs` | 299 |
| `HoldInteraction` | `HoldInteraction` | `HoldInteraction(float holdTime = 0.5f) : base("Hold")` | `YamaEngine/Input/InputInteractionSystem.cs` | 112 |
| `HoldModifier` | `HoldModifier` | `HoldModifier(float holdTime = 0.2f) : base("Hold")` | `YamaEngine/Input/InputModifierSystem.cs` | 64 |
| `HoldTime` | `EnhancedInputAction` | `float HoldTime` | `YamaEngine/Input/InputActionSystem.cs` | 481 |
| `HoldTime` | `HoldInteraction` | `float HoldTime` | `YamaEngine/Input/InputInteractionSystem.cs` | 100 |
| `HoldTime` | `HoldModifier` | `float HoldTime` | `YamaEngine/Input/InputModifierSystem.cs` | 54 |
| `HoldTime` | `HoldTrigger` | `float HoldTime` | `YamaEngine/Input/InputTriggerSystem.cs` | 118 |
| `HoldTrigger` | `HoldTrigger` | `HoldTrigger(float holdTime = 0.2f) : base("Hold")` | `YamaEngine/Input/InputTriggerSystem.cs` | 128 |
| `HotReload` | `InputActionAssetSerialization` | `static InputActionAsset HotReload(InputActionAsset oldAsset, string jsonFilePath)` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 386 |
| `HotReloadFromJson` | `InputActionAssetSerialization` | `static InputActionAsset HotReloadFromJson(InputActionAsset oldAsset, string newJson)` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 398 |
| `HotReloadWatcher` | `HotReloadWatcher` | `HotReloadWatcher(InputActionAsset asset, string filePath)` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 429 |
| `Id` | `InputBinding` | `string Id` | `YamaEngine/Input/InputActionSystem.cs` | 103 |
| `Id` | `InputBindingDTO` | `string Id` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 574 |
| `Id` | `TouchPoint` | `int Id` | `YamaEngine/Input/InputDeviceSystem.cs` | 663 |
| `Import` | `HotReloadWatcher` | `static InputActionAsset Import(string filePath)` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 485 |
| `ImportOverrides` | `HotReloadWatcher` | `static void ImportOverrides(InputActionAsset asset, string filePath)` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 503 |
| `InitialDelay` | `PulseTrigger` | `float InitialDelay` | `YamaEngine/Input/InputTriggerSystem.cs` | 426 |
| `InputActionAsset` | `InputActionAsset` | `InputActionAsset(string name = "Default")` | `YamaEngine/Input/InputActionSystem.cs` | 1001 |
| `InputActionManager` | `InputActionManager` | `InputActionManager()` | `YamaEngine/Input/InputActionSystem.cs` | 1518 |
| `InputActionMap` | `InputActionMap` | `InputActionMap(string name, string? displayName = null, string description = "")` | `YamaEngine/Input/InputActionSystem.cs` | 898 |
| `InputBinding` | `InputBinding` | `InputBinding()` | `YamaEngine/Input/InputActionSystem.cs` | 147 |
| `InputBinding` | `InputBinding` | `InputBinding(string path)` | `YamaEngine/Input/InputActionSystem.cs` | 149 |
| `InputBinding` | `InputBinding` | `InputBinding(string path, string groups)` | `YamaEngine/Input/InputActionSystem.cs` | 154 |
| `InputBindingComposite` | `InputBindingComposite` | `InputBindingComposite(string name, InputActionType valueType)` | `YamaEngine/Input/InputActionSystem.cs` | 202 |
| `InputBrush` | `InputBrush` | `InputBrush(string name, BrushType type = BrushType.Paint)` | `YamaEngine/Input/InputBrushSystem.cs` | 116 |
| `InputDevice` | `InputDevice` | `InputDevice(string name, InputDeviceType type, string? deviceId = null)` | `YamaEngine/Input/InputDeviceSystem.cs` | 117 |
| `InputDeviceManager` | `InputDeviceManager` | `InputDeviceManager()` | `YamaEngine/Input/InputDeviceSystem.cs` | 1051 |
| `InputGestureSystem` | `GestureInfo` | `InputGestureSystem()` | `YamaEngine/Input/InputBrushSystem.cs` | 437 |
| `InputInteraction` | `InputInteraction` | `InputInteraction(string name = "Interaction")` | `YamaEngine/Input/InputInteractionSystem.cs` | 21 |
| `InputMode` | `InputBrush` | `BrushInputMode InputMode` | `YamaEngine/Input/InputBrushSystem.cs` | 69 |
| `InputModifier` | `InputModifier` | `InputModifier(string name = "Modifier")` | `YamaEngine/Input/InputModifierSystem.cs` | 37 |
| `InputPenBrush` | `PenType` | `InputPenBrush(string name, PenType shape = PenType.Round) : base(name, BrushType.Paint)` | `YamaEngine/Input/InputBrushSystem.cs` | 315 |
| `InputProcessor` | `InputProcessor` | `InputProcessor(string name = "Processor")` | `YamaEngine/Input/InputProcessorSystem.cs` | 26 |
| `InputRebinding` | `InputRebinding` | `InputRebinding(EnhancedInputAction action, int bindingIndex, string newBindingPath, string? controlScheme = null)` | `YamaEngine/Input/InputRebindingSystem.cs` | 102 |
| `InputRebindingManager` | `InputRebindingManager` | `InputRebindingManager()` | `YamaEngine/Input/InputRebindingSystem.cs` | 342 |
| `InputTrigger` | `InputTrigger` | `InputTrigger(string name = "Trigger")` | `YamaEngine/Input/InputTriggerSystem.cs` | 36 |
| `Insert` | `ModifierPipeline` | `ModifierPipeline Insert(int index, InputModifier modifier)` | `YamaEngine/Input/InputModifierSystem.cs` | 995 |
| `Instance` | `InputActionManager` | `static InputActionManager Instance` | `YamaEngine/Input/InputActionSystem.cs` | 1490 |
| `Instance` | `InputDeviceManager` | `static InputDeviceManager Instance` | `YamaEngine/Input/InputDeviceSystem.cs` | 1024 |
| `Instance` | `InputRebindingManager` | `static InputRebindingManager Instance` | `YamaEngine/Input/InputRebindingSystem.cs` | 313 |
| `Interactions` | `InputBinding` | `InputInteraction? Interactions` | `YamaEngine/Input/InputActionSystem.cs` | 124 |
| `Interval` | `PulseTrigger` | `float Interval` | `YamaEngine/Input/InputTriggerSystem.cs` | 423 |
| `InvertModifier` | `InvertModifier` | `InvertModifier(bool invertX = true, bool invertY = false, bool invertZ = false) : base("Invert")` | `YamaEngine/Input/InputModifierSystem.cs` | 435 |
| `InvertProcessor` | `InvertProcessor` | `InvertProcessor(bool invertX = true) : base("Invert")` | `YamaEngine/Input/InputProcessorSystem.cs` | 248 |
| `InvertProcessor` | `InvertProcessor` | `InvertProcessor(bool invertX, bool invertY, bool invertZ) : base("Invert")` | `YamaEngine/Input/InputProcessorSystem.cs` | 253 |
| `InvertX` | `InvertModifier` | `bool InvertX` | `YamaEngine/Input/InputModifierSystem.cs` | 429 |
| `InvertX` | `InvertProcessor` | `bool InvertX` | `YamaEngine/Input/InputProcessorSystem.cs` | 242 |
| `InvertY` | `InvertModifier` | `bool InvertY` | `YamaEngine/Input/InputModifierSystem.cs` | 431 |
| `InvertY` | `InvertProcessor` | `bool InvertY` | `YamaEngine/Input/InputProcessorSystem.cs` | 244 |
| `InvertZ` | `InvertModifier` | `bool InvertZ` | `YamaEngine/Input/InputModifierSystem.cs` | 433 |
| `InvertZ` | `InvertProcessor` | `bool InvertZ` | `YamaEngine/Input/InputProcessorSystem.cs` | 246 |
| `IsActive` | `InputBrush` | `bool IsActive` | `YamaEngine/Input/InputBrushSystem.cs` | 102 |
| `IsActive` | `InputDevice` | `bool IsActive` | `YamaEngine/Input/InputDeviceSystem.cs` | 93 |
| `IsComplete` | `InputRebinding` | `bool IsComplete` | `YamaEngine/Input/InputRebindingSystem.cs` | 94 |
| `IsConnected` | `InputDevice` | `bool IsConnected` | `YamaEngine/Input/InputDeviceSystem.cs` | 89 |
| `IsDefault` | `ControlScheme` | `bool IsDefault` | `YamaEngine/Input/InputRebindingSystem.cs` | 31 |
| `IsDefault` | `ControlSchemeDTO` | `bool IsDefault` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 598 |
| `IsEnding` | `GestureInfo` | `bool IsEnding` | `YamaEngine/Input/InputBrushSystem.cs` | 393 |
| `IsPointerLocked` | `MouseDevice` | `bool IsPointerLocked` | `YamaEngine/Input/InputDeviceSystem.cs` | 378 |
| `IsPressed` | `PressModifier` | `bool IsPressed` | `YamaEngine/Input/InputModifierSystem.cs` | 212 |
| `IsStarting` | `GestureInfo` | `bool IsStarting` | `YamaEngine/Input/InputBrushSystem.cs` | 391 |
| `IsTimedOut` | `TapModifier` | `bool IsTimedOut` | `YamaEngine/Input/InputModifierSystem.cs` | 107 |
| `IsWaiting` | `HoldModifier` | `bool IsWaiting` | `YamaEngine/Input/InputModifierSystem.cs` | 62 |
| `JustPressed` | `PressModifier` | `bool JustPressed` | `YamaEngine/Input/InputModifierSystem.cs` | 216 |
| `JustPressedKeys` | `KeyboardDevice` | `List<string> JustPressedKeys` | `YamaEngine/Input/InputDeviceSystem.cs` | 256 |
| `JustReleasedKeys` | `KeyboardDevice` | `List<string> JustReleasedKeys` | `YamaEngine/Input/InputDeviceSystem.cs` | 259 |
| `KeyStates` | `KeyboardDevice` | `Dictionary<string, bool> KeyStates` | `YamaEngine/Input/InputDeviceSystem.cs` | 238 |
| `Keyboard` | `InputDeviceManager` | `KeyboardDevice Keyboard` | `YamaEngine/Input/InputDeviceSystem.cs` | 1040 |
| `KeyboardDevice` | `KeyboardDevice` | `KeyboardDevice() : base("Keyboard", InputDeviceType.Keyboard)` | `YamaEngine/Input/InputDeviceSystem.cs` | 261 |
| `LEDColor` | `DualSenseDevice` | `Vector3 LEDColor` | `YamaEngine/Input/InputDeviceSystem.cs` | 941 |
| `LastActiveTime` | `InputDevice` | `float LastActiveTime` | `YamaEngine/Input/InputDeviceSystem.cs` | 97 |
| `LeftRumble` | `GamepadDevice` | `float LeftRumble` | `YamaEngine/Input/InputDeviceSystem.cs` | 503 |
| `LeftStick` | `GamepadDevice` | `Vector2 LeftStick` | `YamaEngine/Input/InputDeviceSystem.cs` | 462 |
| `LeftStickDeadzone` | `GamepadDevice` | `float LeftStickDeadzone` | `YamaEngine/Input/InputDeviceSystem.cs` | 496 |
| `LeftTrigger` | `GamepadDevice` | `float LeftTrigger` | `YamaEngine/Input/InputDeviceSystem.cs` | 468 |
| `LeftTriggerEffect` | `DualSenseDevice` | `TriggerEffect? LeftTriggerEffect` | `YamaEngine/Input/InputDeviceSystem.cs` | 930 |
| `LoadAndRegisterAsset` | `InputActionManager` | `InputActionAsset LoadAndRegisterAsset(string jsonOrFilePath, bool isFilePath = false)` | `YamaEngine/Input/InputActionSystem.cs` | 1548 |
| `LoadAndRegisterBinary` | `InputActionManager` | `InputActionAsset LoadAndRegisterBinary(string filePath)` | `YamaEngine/Input/InputActionSystem.cs` | 1558 |
| `LoadFromBinary` | `ActionBindingResolver` | `static InputActionAsset LoadFromBinary(byte[] data)` | `YamaEngine/Input/InputActionSystem.cs` | 1165 |
| `LoadFromBinaryFile` | `ActionBindingResolver` | `static InputActionAsset LoadFromBinaryFile(string filePath)` | `YamaEngine/Input/InputActionSystem.cs` | 1174 |
| `LoadFromJson` | `ActionBindingResolver` | `static InputActionAsset LoadFromJson(string json)` | `YamaEngine/Input/InputActionSystem.cs` | 1117 |
| `LoadFromJsonFile` | `ActionBindingResolver` | `static InputActionAsset LoadFromJsonFile(string filePath)` | `YamaEngine/Input/InputActionSystem.cs` | 1133 |
| `LockPointer` | `MouseDevice` | `void LockPointer()` | `YamaEngine/Input/InputDeviceSystem.cs` | 427 |
| `LockPosition` | `MouseDevice` | `Vector2 LockPosition` | `YamaEngine/Input/InputDeviceSystem.cs` | 381 |
| `LongPressMaxMovement` | `GestureInfo` | `float LongPressMaxMovement` | `YamaEngine/Input/InputBrushSystem.cs` | 410 |
| `LongPressMinDuration` | `GestureInfo` | `float LongPressMinDuration` | `YamaEngine/Input/InputBrushSystem.cs` | 408 |
| `Maps` | `ActionBindingResolver` | `List<ActionMapDTO> Maps` | `YamaEngine/Input/InputActionSystem.cs` | 1396 |
| `Max` | `DeadZoneModifier` | `float Max` | `YamaEngine/Input/InputModifierSystem.cs` | 280 |
| `Max` | `DeadzoneProcessor` | `float Max` | `YamaEngine/Input/InputProcessorSystem.cs` | 60 |
| `MaxDuration` | `TapInteraction` | `float MaxDuration` | `YamaEngine/Input/InputInteractionSystem.cs` | 188 |
| `MaxDuration` | `TapModifier` | `float MaxDuration` | `YamaEngine/Input/InputModifierSystem.cs` | 99 |
| `MaxHoldTime` | `TapTrigger` | `float MaxHoldTime` | `YamaEngine/Input/InputTriggerSystem.cs` | 174 |
| `MaxInterval` | `DoubleTapModifier` | `float MaxInterval` | `YamaEngine/Input/InputModifierSystem.cs` | 131 |
| `MaxTapDuration` | `MultiTapInteraction` | `float MaxTapDuration` | `YamaEngine/Input/InputInteractionSystem.cs` | 326 |
| `MaxTapHoldTime` | `MultiTapTrigger` | `float MaxTapHoldTime` | `YamaEngine/Input/InputTriggerSystem.cs` | 222 |
| `MaxTouches` | `TouchDevice` | `const int MaxTouches = 10` | `YamaEngine/Input/InputDeviceSystem.cs` | 657 |
| `MaxValue` | `ClampModifier` | `float MaxValue` | `YamaEngine/Input/InputModifierSystem.cs` | 874 |
| `MicrophoneMuted` | `DualSenseDevice` | `bool MicrophoneMuted` | `YamaEngine/Input/InputDeviceSystem.cs` | 944 |
| `MigrateVersion` | `InputActionAssetSerialization` | `static InputActionAssetDTO MigrateVersion(InputActionAssetDTO dto)` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 109 |
| `Min` | `DeadZoneModifier` | `float Min` | `YamaEngine/Input/InputModifierSystem.cs` | 277 |
| `Min` | `DeadzoneProcessor` | `float Min` | `YamaEngine/Input/InputProcessorSystem.cs` | 57 |
| `MinDuration` | `SlowTapInteraction` | `float MinDuration` | `YamaEngine/Input/InputInteractionSystem.cs` | 256 |
| `MinHoldTime` | `SlowTapTrigger` | `float MinHoldTime` | `YamaEngine/Input/InputTriggerSystem.cs` | 301 |
| `MinValue` | `ClampModifier` | `float MinValue` | `YamaEngine/Input/InputModifierSystem.cs` | 872 |
| `Mirrored` | `InputBrush` | `bool Mirrored` | `YamaEngine/Input/InputBrushSystem.cs` | 78 |
| `Mode` | `NormalizeMode` | `NormalizeMode Mode` | `YamaEngine/Input/InputProcessorSystem.cs` | 137 |
| `ModifierPipeline` | `ModifierPipeline` | `ModifierPipeline()` | `YamaEngine/Input/InputModifierSystem.cs` | 980 |
| `ModifierPipeline` | `ModifierPipeline` | `ModifierPipeline(string name)` | `YamaEngine/Input/InputModifierSystem.cs` | 982 |
| `Modifiers` | `InputBinding` | `List<InputModifier> Modifiers` | `YamaEngine/Input/InputActionSystem.cs` | 121 |
| `Modifiers` | `ModifierPipeline` | `List<InputModifier> Modifiers` | `YamaEngine/Input/InputModifierSystem.cs` | 975 |
| `Mouse` | `InputDeviceManager` | `MouseDevice Mouse` | `YamaEngine/Input/InputDeviceSystem.cs` | 1041 |
| `MouseDevice` | `MouseDevice` | `MouseDevice() : base("Mouse", InputDeviceType.Mouse)` | `YamaEngine/Input/InputDeviceSystem.cs` | 383 |
| `MultiTapInteraction` | `MultiTapInteraction` | `MultiTapInteraction(int tapCount = 2, float tapInterval = 0.4f) : base("MultiTap")` | `YamaEngine/Input/InputInteractionSystem.cs` | 333 |
| `MultiTapTrigger` | `MultiTapTrigger` | `MultiTapTrigger(int tapCount = 2, float tapInterval = 0.4f) : base("MultiTap")` | `YamaEngine/Input/InputTriggerSystem.cs` | 233 |
| `Name` | `ActionBindingResolver` | `string Name` | `YamaEngine/Input/InputActionSystem.cs` | 1394 |
| `Name` | `ActionBindingResolver` | `string Name` | `YamaEngine/Input/InputActionSystem.cs` | 1402 |
| `Name` | `ActionBindingResolver` | `string Name` | `YamaEngine/Input/InputActionSystem.cs` | 1412 |
| `Name` | `ControlScheme` | `string Name` | `YamaEngine/Input/InputRebindingSystem.cs` | 16 |
| `Name` | `ControlSchemeDTO` | `string Name` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 595 |
| `Name` | `EnhancedInputAction` | `string Name` | `YamaEngine/Input/InputActionSystem.cs` | 448 |
| `Name` | `EnhancedInputActionDTO` | `string Name` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 563 |
| `Name` | `InputActionAsset` | `string Name` | `YamaEngine/Input/InputActionSystem.cs` | 987 |
| `Name` | `InputActionAssetDTO` | `string Name` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 538 |
| `Name` | `InputActionMap` | `string Name` | `YamaEngine/Input/InputActionSystem.cs` | 867 |
| `Name` | `InputActionMapDTO` | `string Name` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 551 |
| `Name` | `InputBindingComposite` | `string Name` | `YamaEngine/Input/InputActionSystem.cs` | 194 |
| `Name` | `InputBindingCompositeDTO` | `string Name` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 587 |
| `Name` | `InputBrush` | `string Name` | `YamaEngine/Input/InputBrushSystem.cs` | 51 |
| `Name` | `InputDevice` | `string Name` | `YamaEngine/Input/InputDeviceSystem.cs` | 68 |
| `Name` | `InputInteraction` | `string Name` | `YamaEngine/Input/InputInteractionSystem.cs` | 16 |
| `Name` | `InputModifier` | `string Name` | `YamaEngine/Input/InputModifierSystem.cs` | 17 |
| `Name` | `InputProcessor` | `string Name` | `YamaEngine/Input/InputProcessorSystem.cs` | 18 |
| `Name` | `InputTrigger` | `string Name` | `YamaEngine/Input/InputTriggerSystem.cs` | 34 |
| `Name` | `ModifierPipeline` | `string Name` | `YamaEngine/Input/InputModifierSystem.cs` | 978 |
| `Name` | `ProcessorPipeline` | `string Name` | `YamaEngine/Input/InputProcessorSystem.cs` | 352 |
| `NewBindingPath` | `InputRebinding` | `string? NewBindingPath` | `YamaEngine/Input/InputRebindingSystem.cs` | 85 |
| `None` | `InteractionResult` | `static InteractionResult None` | `YamaEngine/Input/InputInteractionSystem.cs` | 81 |
| `NormalizeProcessor` | `NormalizeMode` | `NormalizeProcessor() : base("Normalize")` | `YamaEngine/Input/InputProcessorSystem.cs` | 139 |
| `NormalizeProcessor` | `NormalizeMode` | `NormalizeProcessor(NormalizeMode mode) : base("Normalize")` | `YamaEngine/Input/InputProcessorSystem.cs` | 141 |
| `OldBindingPath` | `InputRebinding` | `string? OldBindingPath` | `YamaEngine/Input/InputRebindingSystem.cs` | 88 |
| `OnActionCanceled` | `InputActionManager` | `event Action<EnhancedInputAction>? OnActionCanceled` | `YamaEngine/Input/InputActionSystem.cs` | 1516 |
| `OnActionCanceled` | `InputActionMap` | `event Action<EnhancedInputAction>? OnActionCanceled` | `YamaEngine/Input/InputActionSystem.cs` | 896 |
| `OnActionCompleted` | `InputActionManager` | `event Action<EnhancedInputAction>? OnActionCompleted` | `YamaEngine/Input/InputActionSystem.cs` | 1514 |
| `OnActionCompleted` | `InputActionMap` | `event Action<EnhancedInputAction>? OnActionCompleted` | `YamaEngine/Input/InputActionSystem.cs` | 894 |
| `OnActionPerformed` | `InputActionManager` | `event Action<EnhancedInputAction>? OnActionPerformed` | `YamaEngine/Input/InputActionSystem.cs` | 1512 |
| `OnActionStarted` | `InputActionManager` | `event Action<EnhancedInputAction>? OnActionStarted` | `YamaEngine/Input/InputActionSystem.cs` | 1510 |
| `OnActionStarted` | `InputActionMap` | `event Action<EnhancedInputAction>? OnActionStarted` | `YamaEngine/Input/InputActionSystem.cs` | 892 |
| `OnActionTriggered` | `InputActionMap` | `event Action<EnhancedInputAction>? OnActionTriggered` | `YamaEngine/Input/InputActionSystem.cs` | 890 |
| `OnBrushChanged` | `BrushManager` | `event Action<InputBrush, InputBrush> OnBrushChanged` | `YamaEngine/Input/InputBrushSystem.cs` | 653 |
| `OnBrushEnd` | `InputBrush` | `event Action<InputBrush> OnBrushEnd` | `YamaEngine/Input/InputBrushSystem.cs` | 114 |
| `OnBrushStart` | `InputBrush` | `event Action<InputBrush, Vector3> OnBrushStart` | `YamaEngine/Input/InputBrushSystem.cs` | 110 |
| `OnBrushStroke` | `InputBrush` | `event Action<InputBrush, Vector3, float> OnBrushStroke` | `YamaEngine/Input/InputBrushSystem.cs` | 112 |
| `OnCanceled` | `EnhancedInputAction` | `event Action<EnhancedInputAction>? OnCanceled` | `YamaEngine/Input/InputActionSystem.cs` | 497 |
| `OnCanceled` | `RebindingState` | `event Action? OnCanceled` | `YamaEngine/Input/InputRebindingSystem.cs` | 187 |
| `OnComplete` | `InputRebinding` | `event Action<InputRebinding>? OnComplete` | `YamaEngine/Input/InputRebindingSystem.cs` | 100 |
| `OnCompleted` | `EnhancedInputAction` | `event Action<EnhancedInputAction>? OnCompleted` | `YamaEngine/Input/InputActionSystem.cs` | 495 |
| `OnConnected` | `InputDevice` | `event Action<InputDevice>? OnConnected` | `YamaEngine/Input/InputDeviceSystem.cs` | 101 |
| `OnDeviceConnected` | `InputDeviceManager` | `event Action<InputDevice>? OnDeviceConnected` | `YamaEngine/Input/InputDeviceSystem.cs` | 1047 |
| `OnDeviceDisconnected` | `InputDeviceManager` | `event Action<InputDevice>? OnDeviceDisconnected` | `YamaEngine/Input/InputDeviceSystem.cs` | 1049 |
| `OnDisconnected` | `InputDevice` | `event Action<InputDevice>? OnDisconnected` | `YamaEngine/Input/InputDeviceSystem.cs` | 103 |
| `OnEnabledChanged` | `InputActionMap` | `event Action<InputActionMap, bool>? OnEnabledChanged` | `YamaEngine/Input/InputActionSystem.cs` | 888 |
| `OnFocusGained` | `InputDevice` | `event Action<InputDevice>? OnFocusGained` | `YamaEngine/Input/InputDeviceSystem.cs` | 105 |
| `OnFocusLost` | `InputDevice` | `event Action<InputDevice>? OnFocusLost` | `YamaEngine/Input/InputDeviceSystem.cs` | 107 |
| `OnGestureChanged` | `GestureInfo` | `event Action<GestureInfo> OnGestureChanged` | `YamaEngine/Input/InputBrushSystem.cs` | 416 |
| `OnGestureEnded` | `GestureInfo` | `event Action<GestureInfo> OnGestureEnded` | `YamaEngine/Input/InputBrushSystem.cs` | 418 |
| `OnGestureStarted` | `GestureInfo` | `event Action<GestureInfo> OnGestureStarted` | `YamaEngine/Input/InputBrushSystem.cs` | 414 |
| `OnHotReloaded` | `HotReloadWatcher` | `event Action<InputActionAsset>? OnHotReloaded` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 427 |
| `OnOngoing` | `EnhancedInputAction` | `event Action<EnhancedInputAction>? OnOngoing` | `YamaEngine/Input/InputActionSystem.cs` | 499 |
| `OnPerformed` | `EnhancedInputAction` | `event Action<EnhancedInputAction>? OnPerformed` | `YamaEngine/Input/InputActionSystem.cs` | 493 |
| `OnRebindingCompleted` | `InputRebindingManager` | `event Action<InputRebinding>? OnRebindingCompleted` | `YamaEngine/Input/InputRebindingSystem.cs` | 340 |
| `OnRebound` | `RebindingState` | `event Action<InputRebinding, string>? OnRebound` | `YamaEngine/Input/InputRebindingSystem.cs` | 185 |
| `OnSchemeChanged` | `InputRebindingManager` | `event Action<string, string>? OnSchemeChanged` | `YamaEngine/Input/InputRebindingSystem.cs` | 338 |
| `OnStarted` | `EnhancedInputAction` | `event Action<EnhancedInputAction>? OnStarted` | `YamaEngine/Input/InputActionSystem.cs` | 491 |
| `OnTimedOut` | `RebindingState` | `event Action? OnTimedOut` | `YamaEngine/Input/InputRebindingSystem.cs` | 189 |
| `OnValueChanged` | `EnhancedInputAction` | `event Action<EnhancedInputAction>? OnValueChanged` | `YamaEngine/Input/InputActionSystem.cs` | 501 |
| `OnWindowFocusGained` | `InputDeviceManager` | `void OnWindowFocusGained()` | `YamaEngine/Input/InputDeviceSystem.cs` | 1148 |
| `OnWindowFocusLost` | `InputDeviceManager` | `void OnWindowFocusLost()` | `YamaEngine/Input/InputDeviceSystem.cs` | 1156 |
| `OneModifierComposite` | `OneModifierComposite` | `OneModifierComposite(string name = "OneModifier") : base(name, InputActionType.Button)` | `YamaEngine/Input/InputActionSystem.cs` | 340 |
| `Opacity` | `PenType` | `float Opacity` | `YamaEngine/Input/InputBrushSystem.cs` | 307 |
| `Order` | `SwizzleModifier` | `string Order` | `YamaEngine/Input/InputModifierSystem.cs` | 483 |
| `OriginalBinding` | `ActionBindingResolver` | `string OriginalBinding` | `YamaEngine/Input/InputActionSystem.cs` | 1435 |
| `OriginalBinding` | `BindingOverride` | `string OriginalBinding` | `YamaEngine/Input/InputActionSystem.cs` | 1455 |
| `OriginalBinding` | `BindingOverrideDTO` | `string OriginalBinding` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 608 |
| `OutputValue` | `InteractionResult` | `float OutputValue` | `YamaEngine/Input/InputInteractionSystem.cs` | 79 |
| `OutputX` | `SwizzleModifierV2` | `int OutputX` | `YamaEngine/Input/InputModifierSystem.cs` | 620 |
| `OutputY` | `SwizzleModifierV2` | `int OutputY` | `YamaEngine/Input/InputModifierSystem.cs` | 622 |
| `OutputZ` | `SwizzleModifierV2` | `int OutputZ` | `YamaEngine/Input/InputModifierSystem.cs` | 624 |
| `OverrideBinding` | `ActionBindingResolver` | `string OverrideBinding` | `YamaEngine/Input/InputActionSystem.cs` | 1436 |
| `OverrideBinding` | `BindingOverride` | `string OverrideBinding` | `YamaEngine/Input/InputActionSystem.cs` | 1457 |
| `OverrideBinding` | `BindingOverrideDTO` | `string OverrideBinding` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 609 |
| `PartAction` | `OneModifierComposite` | `const string PartAction = "action"` | `YamaEngine/Input/InputActionSystem.cs` | 338 |
| `PartAction` | `TwoModifiersComposite` | `const string PartAction = "action"` | `YamaEngine/Input/InputActionSystem.cs` | 366 |
| `PartBackward` | `Vector3Composite` | `const string PartBackward = "backward"` | `YamaEngine/Input/InputActionSystem.cs` | 395 |
| `PartDown` | `DpadComposite` | `const string PartDown = "down"` | `YamaEngine/Input/InputActionSystem.cs` | 256 |
| `PartDown` | `Vector2Composite` | `const string PartDown = "down"` | `YamaEngine/Input/InputActionSystem.cs` | 297 |
| `PartDown` | `Vector3Composite` | `const string PartDown = "down"` | `YamaEngine/Input/InputActionSystem.cs` | 399 |
| `PartForward` | `Vector3Composite` | `const string PartForward = "forward"` | `YamaEngine/Input/InputActionSystem.cs` | 394 |
| `PartLeft` | `DpadComposite` | `const string PartLeft = "left"` | `YamaEngine/Input/InputActionSystem.cs` | 257 |
| `PartLeft` | `Vector2Composite` | `const string PartLeft = "left"` | `YamaEngine/Input/InputActionSystem.cs` | 298 |
| `PartLeft` | `Vector3Composite` | `const string PartLeft = "left"` | `YamaEngine/Input/InputActionSystem.cs` | 396 |
| `PartModifier` | `OneModifierComposite` | `const string PartModifier = "modifier"` | `YamaEngine/Input/InputActionSystem.cs` | 337 |
| `PartModifier1` | `TwoModifiersComposite` | `const string PartModifier1 = "modifier1"` | `YamaEngine/Input/InputActionSystem.cs` | 364 |
| `PartModifier2` | `TwoModifiersComposite` | `const string PartModifier2 = "modifier2"` | `YamaEngine/Input/InputActionSystem.cs` | 365 |
| `PartNegative` | `AxisComposite` | `const string PartNegative = "negative"` | `YamaEngine/Input/InputActionSystem.cs` | 229 |
| `PartPositive` | `AxisComposite` | `const string PartPositive = "positive"` | `YamaEngine/Input/InputActionSystem.cs` | 228 |
| `PartRight` | `DpadComposite` | `const string PartRight = "right"` | `YamaEngine/Input/InputActionSystem.cs` | 258 |
| `PartRight` | `Vector2Composite` | `const string PartRight = "right"` | `YamaEngine/Input/InputActionSystem.cs` | 299 |
| `PartRight` | `Vector3Composite` | `const string PartRight = "right"` | `YamaEngine/Input/InputActionSystem.cs` | 397 |
| `PartUp` | `DpadComposite` | `const string PartUp = "up"` | `YamaEngine/Input/InputActionSystem.cs` | 255 |
| `PartUp` | `Vector2Composite` | `const string PartUp = "up"` | `YamaEngine/Input/InputActionSystem.cs` | 296 |
| `PartUp` | `Vector3Composite` | `const string PartUp = "up"` | `YamaEngine/Input/InputActionSystem.cs` | 398 |
| `PartValues` | `InputBindingComposite` | `Dictionary<string, float> PartValues` | `YamaEngine/Input/InputActionSystem.cs` | 200 |
| `Path` | `ActionBindingResolver` | `string Path` | `YamaEngine/Input/InputActionSystem.cs` | 1423 |
| `Path` | `InputBinding` | `string Path` | `YamaEngine/Input/InputActionSystem.cs` | 106 |
| `Path` | `InputBindingDTO` | `string Path` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 575 |
| `PerAxis` | `ClampModifier` | `bool PerAxis` | `YamaEngine/Input/InputModifierSystem.cs` | 877 |
| `PerAxisFactor` | `ScaleModifier` | `Vector3 PerAxisFactor` | `YamaEngine/Input/InputModifierSystem.cs` | 384 |
| `PerAxisFactor` | `ScaleProcessor` | `Vector3 PerAxisFactor` | `YamaEngine/Input/InputProcessorSystem.cs` | 199 |
| `PerformedCallback` | `EnhancedInputAction` | `Action<EnhancedInputAction>? PerformedCallback` | `YamaEngine/Input/InputActionSystem.cs` | 506 |
| `Phase` | `EnhancedInputAction` | `InputActionPhase Phase` | `YamaEngine/Input/InputActionSystem.cs` | 466 |
| `Phase` | `TouchPoint` | `TouchPhase Phase` | `YamaEngine/Input/InputDeviceSystem.cs` | 675 |
| `PinchSensitivity` | `GestureInfo` | `float PinchSensitivity` | `YamaEngine/Input/InputBrushSystem.cs` | 400 |
| `Position` | `HandRole` | `Vector3 Position` | `YamaEngine/Input/InputDeviceSystem.cs` | 812 |
| `Position` | `MouseDevice` | `Vector2 Position` | `YamaEngine/Input/InputDeviceSystem.cs` | 360 |
| `Position` | `TouchPoint` | `Vector2 Position` | `YamaEngine/Input/InputDeviceSystem.cs` | 665 |
| `PreserveSign` | `NormalizeProcessor` | `bool PreserveSign` | `YamaEngine/Input/InputProcessorSystem.cs` | 123 |
| `PressModifier` | `PressModifier` | `PressModifier(float pressTime = 0.5f) : base("Press")` | `YamaEngine/Input/InputModifierSystem.cs` | 218 |
| `PressOnStart` | `HoldInteraction` | `bool PressOnStart` | `YamaEngine/Input/InputInteractionSystem.cs` | 103 |
| `PressOnStart` | `HoldTrigger` | `bool PressOnStart` | `YamaEngine/Input/InputTriggerSystem.cs` | 121 |
| `PressOnStart` | `TapTrigger` | `bool PressOnStart` | `YamaEngine/Input/InputTriggerSystem.cs` | 177 |
| `PressTime` | `PressModifier` | `float PressTime` | `YamaEngine/Input/InputModifierSystem.cs` | 204 |
| `PressTrigger` | `PressTrigger` | `PressTrigger() : base("Press")` | `YamaEngine/Input/InputTriggerSystem.cs` | 63 |
| `PressedKeys` | `KeyboardDevice` | `List<string> PressedKeys` | `YamaEngine/Input/InputDeviceSystem.cs` | 253 |
| `Pressure` | `TouchPoint` | `float Pressure` | `YamaEngine/Input/InputDeviceSystem.cs` | 671 |
| `PressureScale` | `InputBrush` | `float PressureScale` | `YamaEngine/Input/InputBrushSystem.cs` | 75 |
| `PressureSensitive` | `InputBrush` | `bool PressureSensitive` | `YamaEngine/Input/InputBrushSystem.cs` | 72 |
| `PreviousKeyStates` | `KeyboardDevice` | `Dictionary<string, bool> PreviousKeyStates` | `YamaEngine/Input/InputDeviceSystem.cs` | 241 |
| `PreviousPosition` | `TouchPoint` | `Vector2 PreviousPosition` | `YamaEngine/Input/InputDeviceSystem.cs` | 667 |
| `PrimaryGamepad` | `InputDeviceManager` | `GamepadDevice? PrimaryGamepad` | `YamaEngine/Input/InputDeviceSystem.cs` | 1042 |
| `PrimaryTouch` | `TouchPhase` | `TouchPoint? PrimaryTouch` | `YamaEngine/Input/InputDeviceSystem.cs` | 770 |
| `Priority` | `ActionBindingResolver` | `int Priority` | `YamaEngine/Input/InputActionSystem.cs` | 1405 |
| `Priority` | `InputActionMap` | `int Priority` | `YamaEngine/Input/InputActionSystem.cs` | 876 |
| `Priority` | `InputActionMapDTO` | `int Priority` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 554 |
| `Priority` | `InputProcessor` | `int Priority` | `YamaEngine/Input/InputProcessorSystem.cs` | 21 |
| `Process` | `DeadzoneProcessor` | `override float Process(float value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 72 |
| `Process` | `DeadzoneProcessor` | `override Vector2 Process(Vector2 value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 82 |
| `Process` | `DeadzoneProcessor` | `override Vector3 Process(Vector3 value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 97 |
| `Process` | `HoldInteraction` | `override InteractionResult Process(EnhancedInputAction action, float controlValue, float deltaTime)` | `YamaEngine/Input/InputInteractionSystem.cs` | 117 |
| `Process` | `InputInteraction` | `abstract InteractionResult Process(EnhancedInputAction action, float controlValue, float deltaTime)` | `YamaEngine/Input/InputInteractionSystem.cs` | 33 |
| `Process` | `InputProcessor` | `abstract float Process(float value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 32 |
| `Process` | `InputProcessor` | `virtual Vector2 Process(Vector2 value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 35 |
| `Process` | `InputProcessor` | `virtual Vector3 Process(Vector3 value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 41 |
| `Process` | `InvertProcessor` | `override float Process(float value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 260 |
| `Process` | `InvertProcessor` | `override Vector2 Process(Vector2 value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 265 |
| `Process` | `InvertProcessor` | `override Vector3 Process(Vector3 value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 271 |
| `Process` | `ModifierPipeline` | `float Process(float value)` | `YamaEngine/Input/InputModifierSystem.cs` | 1008 |
| `Process` | `ModifierPipeline` | `Vector2 Process(Vector2 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 1019 |
| `Process` | `ModifierPipeline` | `Vector3 Process(Vector3 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 1030 |
| `Process` | `MultiTapInteraction` | `override InteractionResult Process(EnhancedInputAction action, float controlValue, float deltaTime)` | `YamaEngine/Input/InputInteractionSystem.cs` | 339 |
| `Process` | `NormalizeMode` | `override float Process(float value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 146 |
| `Process` | `NormalizeMode` | `override Vector2 Process(Vector2 value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 160 |
| `Process` | `NormalizeMode` | `override Vector3 Process(Vector3 value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 171 |
| `Process` | `ProcessorPipeline` | `float Process(float value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 380 |
| `Process` | `ProcessorPipeline` | `Vector2 Process(Vector2 value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 391 |
| `Process` | `ProcessorPipeline` | `Vector3 Process(Vector3 value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 402 |
| `Process` | `ScaleProcessor` | `override float Process(float value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 212 |
| `Process` | `ScaleProcessor` | `override Vector2 Process(Vector2 value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 217 |
| `Process` | `ScaleProcessor` | `override Vector3 Process(Vector3 value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 225 |
| `Process` | `SlowTapInteraction` | `override InteractionResult Process(EnhancedInputAction action, float controlValue, float deltaTime)` | `YamaEngine/Input/InputInteractionSystem.cs` | 267 |
| `Process` | `SmoothProcessor` | `override float Process(float value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 304 |
| `Process` | `SmoothProcessor` | `override Vector2 Process(Vector2 value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 312 |
| `Process` | `SmoothProcessor` | `override Vector3 Process(Vector3 value)` | `YamaEngine/Input/InputProcessorSystem.cs` | 320 |
| `Process` | `TapInteraction` | `override InteractionResult Process(EnhancedInputAction action, float controlValue, float deltaTime)` | `YamaEngine/Input/InputInteractionSystem.cs` | 201 |
| `Process` | `WaitInteraction` | `override InteractionResult Process(EnhancedInputAction action, float controlValue, float deltaTime)` | `YamaEngine/Input/InputInteractionSystem.cs` | 428 |
| `ProcessFloat` | `CustomModifier` | `Func<float, float> ProcessFloat` | `YamaEngine/Input/InputModifierSystem.cs` | 920 |
| `ProcessTouches` | `GestureInfo` | `void ProcessTouches(Dictionary<int, TouchDevice.TouchPoint> touches, float currentTime)` | `YamaEngine/Input/InputBrushSystem.cs` | 440 |
| `ProcessValue` | `ClampModifier` | `override float ProcessValue(float value)` | `YamaEngine/Input/InputModifierSystem.cs` | 885 |
| `ProcessValue` | `ClampModifier` | `override Vector2 ProcessValue(Vector2 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 890 |
| `ProcessValue` | `ClampModifier` | `override Vector3 ProcessValue(Vector3 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 899 |
| `ProcessValue` | `CurveModifier` | `override float ProcessValue(float value)` | `YamaEngine/Input/InputModifierSystem.cs` | 1071 |
| `ProcessValue` | `CurveModifier` | `override Vector2 ProcessValue(Vector2 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 1077 |
| `ProcessValue` | `CurveModifier` | `override Vector3 ProcessValue(Vector3 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 1086 |
| `ProcessValue` | `CustomModifier` | `override float ProcessValue(float value)` | `YamaEngine/Input/InputModifierSystem.cs` | 948 |
| `ProcessValue` | `CustomModifier` | `override Vector2 ProcessValue(Vector2 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 953 |
| `ProcessValue` | `CustomModifier` | `override Vector3 ProcessValue(Vector3 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 958 |
| `ProcessValue` | `DeadZoneModifier` | `override float ProcessValue(float value)` | `YamaEngine/Input/InputModifierSystem.cs` | 293 |
| `ProcessValue` | `DeadZoneModifier` | `override Vector2 ProcessValue(Vector2 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 318 |
| `ProcessValue` | `DeadZoneModifier` | `override Vector3 ProcessValue(Vector3 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 343 |
| `ProcessValue` | `DoubleTapModifier` | `override float ProcessValue(float value)` | `YamaEngine/Input/InputModifierSystem.cs` | 186 |
| `ProcessValue` | `HoldModifier` | `override float ProcessValue(float value)` | `YamaEngine/Input/InputModifierSystem.cs` | 69 |
| `ProcessValue` | `HoldModifier` | `override Vector2 ProcessValue(Vector2 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 75 |
| `ProcessValue` | `HoldModifier` | `override Vector3 ProcessValue(Vector3 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 81 |
| `ProcessValue` | `InputModifier` | `abstract float ProcessValue(float value)` | `YamaEngine/Input/InputModifierSystem.cs` | 23 |
| `ProcessValue` | `InputModifier` | `virtual Vector2 ProcessValue(Vector2 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 26 |
| `ProcessValue` | `InputModifier` | `virtual Vector3 ProcessValue(Vector3 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 32 |
| `ProcessValue` | `InvertModifier` | `override float ProcessValue(float value)` | `YamaEngine/Input/InputModifierSystem.cs` | 442 |
| `ProcessValue` | `InvertModifier` | `override Vector2 ProcessValue(Vector2 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 447 |
| `ProcessValue` | `InvertModifier` | `override Vector3 ProcessValue(Vector3 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 456 |
| `ProcessValue` | `PressModifier` | `override float ProcessValue(float value)` | `YamaEngine/Input/InputModifierSystem.cs` | 223 |
| `ProcessValue` | `PressModifier` | `override Vector2 ProcessValue(Vector2 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 237 |
| `ProcessValue` | `PressModifier` | `override Vector3 ProcessValue(Vector3 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 243 |
| `ProcessValue` | `ScaleModifier` | `override float ProcessValue(float value)` | `YamaEngine/Input/InputModifierSystem.cs` | 397 |
| `ProcessValue` | `ScaleModifier` | `override Vector2 ProcessValue(Vector2 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 402 |
| `ProcessValue` | `ScaleModifier` | `override Vector3 ProcessValue(Vector3 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 410 |
| `ProcessValue` | `SmoothModifier` | `override float ProcessValue(float value)` | `YamaEngine/Input/InputModifierSystem.cs` | 726 |
| `ProcessValue` | `SmoothModifier` | `override Vector2 ProcessValue(Vector2 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 767 |
| `ProcessValue` | `SmoothModifier` | `override Vector3 ProcessValue(Vector3 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 808 |
| `ProcessValue` | `StepModifier` | `override float ProcessValue(float value)` | `YamaEngine/Input/InputModifierSystem.cs` | 1109 |
| `ProcessValue` | `SwizzleModifier` | `override float ProcessValue(float value)` | `YamaEngine/Input/InputModifierSystem.cs` | 515 |
| `ProcessValue` | `SwizzleModifier` | `override Vector2 ProcessValue(Vector2 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 533 |
| `ProcessValue` | `SwizzleModifier` | `override Vector3 ProcessValue(Vector3 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 548 |
| `ProcessValue` | `SwizzleModifierV2` | `override float ProcessValue(float value)` | `YamaEngine/Input/InputModifierSystem.cs` | 644 |
| `ProcessValue` | `SwizzleModifierV2` | `override Vector2 ProcessValue(Vector2 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 650 |
| `ProcessValue` | `SwizzleModifierV2` | `override Vector3 ProcessValue(Vector3 value)` | `YamaEngine/Input/InputModifierSystem.cs` | 657 |
| `ProcessValue` | `TapModifier` | `override float ProcessValue(float value)` | `YamaEngine/Input/InputModifierSystem.cs` | 114 |
| `ProcessVector2` | `CustomModifier` | `Func<Vector2, Vector2> ProcessVector2` | `YamaEngine/Input/InputModifierSystem.cs` | 923 |
| `ProcessVector3` | `CustomModifier` | `Func<Vector3, Vector3> ProcessVector3` | `YamaEngine/Input/InputModifierSystem.cs` | 926 |
| `ProcessedValue` | `InputBinding` | `float ProcessedValue` | `YamaEngine/Input/InputActionSystem.cs` | 141 |
| `ProcessorPipeline` | `ProcessorPipeline` | `ProcessorPipeline()` | `YamaEngine/Input/InputProcessorSystem.cs` | 354 |
| `ProcessorPipeline` | `ProcessorPipeline` | `ProcessorPipeline(string name)` | `YamaEngine/Input/InputProcessorSystem.cs` | 356 |
| `Processors` | `InputBinding` | `List<InputProcessor> Processors` | `YamaEngine/Input/InputActionSystem.cs` | 127 |
| `Processors` | `ProcessorPipeline` | `List<InputProcessor> Processors` | `YamaEngine/Input/InputProcessorSystem.cs` | 349 |
| `ProductName` | `InputDevice` | `string ProductName` | `YamaEngine/Input/InputDeviceSystem.cs` | 80 |
| `PulseTrigger` | `PulseTrigger` | `PulseTrigger(float interval = 0.1f, float initialDelay = 0.5f) : base("Pulse")` | `YamaEngine/Input/InputTriggerSystem.cs` | 436 |
| `Radial` | `DeadZoneModifier` | `bool Radial` | `YamaEngine/Input/InputModifierSystem.cs` | 283 |
| `Radial` | `DeadzoneProcessor` | `bool Radial` | `YamaEngine/Input/InputProcessorSystem.cs` | 63 |
| `Radius` | `InputBrush` | `float Radius` | `YamaEngine/Input/InputBrushSystem.cs` | 63 |
| `Radius` | `TouchPoint` | `float Radius` | `YamaEngine/Input/InputDeviceSystem.cs` | 673 |
| `RawValue` | `EnhancedInputAction` | `float RawValue` | `YamaEngine/Input/InputActionSystem.cs` | 478 |
| `RawValue` | `InputBinding` | `float RawValue` | `YamaEngine/Input/InputActionSystem.cs` | 137 |
| `RecordInput` | `InputDevice` | `void RecordInput()` | `YamaEngine/Input/InputDeviceSystem.cs` | 164 |
| `RecordTap` | `DoubleTapModifier` | `void RecordTap(float currentTime)` | `YamaEngine/Input/InputModifierSystem.cs` | 155 |
| `RegisterAsset` | `InputActionManager` | `void RegisterAsset(InputActionAsset asset)` | `YamaEngine/Input/InputActionSystem.cs` | 1521 |
| `RegisterDevice` | `InputDeviceManager` | `void RegisterDevice(InputDevice device)` | `YamaEngine/Input/InputDeviceSystem.cs` | 1064 |
| `ReleaseTrigger` | `ReleaseTrigger` | `ReleaseTrigger() : base("Release")` | `YamaEngine/Input/InputTriggerSystem.cs` | 90 |
| `Remove` | `ModifierPipeline` | `bool Remove(InputModifier modifier)` | `YamaEngine/Input/InputModifierSystem.cs` | 1002 |
| `Remove` | `ProcessorPipeline` | `bool Remove(InputProcessor processor)` | `YamaEngine/Input/InputProcessorSystem.cs` | 369 |
| `RemoveAction` | `InputActionMap` | `bool RemoveAction(string name)` | `YamaEngine/Input/InputActionSystem.cs` | 935 |
| `RemoveActionMap` | `InputActionAsset` | `bool RemoveActionMap(string name)` | `YamaEngine/Input/InputActionSystem.cs` | 1030 |
| `RemoveBindingOverride` | `ControlScheme` | `bool RemoveBindingOverride(BindingOverride bindingOverride)` | `YamaEngine/Input/InputRebindingSystem.cs` | 55 |
| `RemoveBrush` | `BrushManager` | `bool RemoveBrush(string name)` | `YamaEngine/Input/InputBrushSystem.cs` | 670 |
| `RemoveControlScheme` | `InputRebindingManager` | `bool RemoveControlScheme(string name)` | `YamaEngine/Input/InputRebindingSystem.cs` | 351 |
| `RemoveGlobalProcessor` | `InputActionManager` | `bool RemoveGlobalProcessor(InputProcessor processor)` | `YamaEngine/Input/InputActionSystem.cs` | 1611 |
| `RequiredDeviceTypes` | `ControlScheme` | `List<string> RequiredDeviceTypes` | `YamaEngine/Input/InputRebindingSystem.cs` | 25 |
| `RequiredDeviceTypes` | `ControlSchemeDTO` | `List<string> RequiredDeviceTypes` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 599 |
| `Reset` | `CustomTrigger` | `override void Reset()` | `YamaEngine/Input/InputTriggerSystem.cs` | 523 |
| `Reset` | `DoubleTapModifier` | `void Reset()` | `YamaEngine/Input/InputModifierSystem.cs` | 180 |
| `Reset` | `EnhancedInputAction` | `void Reset()` | `YamaEngine/Input/InputActionSystem.cs` | 596 |
| `Reset` | `GamepadDevice` | `override void Reset()` | `YamaEngine/Input/InputDeviceSystem.cs` | 623 |
| `Reset` | `GestureInfo` | `void Reset()` | `YamaEngine/Input/InputBrushSystem.cs` | 631 |
| `Reset` | `HandRole` | `override void Reset()` | `YamaEngine/Input/InputDeviceSystem.cs` | 875 |
| `Reset` | `HoldInteraction` | `override void Reset()` | `YamaEngine/Input/InputInteractionSystem.cs` | 168 |
| `Reset` | `HoldTrigger` | `override void Reset()` | `YamaEngine/Input/InputTriggerSystem.cs` | 157 |
| `Reset` | `InputBrush` | `void Reset()` | `YamaEngine/Input/InputBrushSystem.cs` | 195 |
| `Reset` | `InputDevice` | `virtual void Reset()` | `YamaEngine/Input/InputDeviceSystem.cs` | 171 |
| `Reset` | `InputInteraction` | `abstract void Reset()` | `YamaEngine/Input/InputInteractionSystem.cs` | 36 |
| `Reset` | `InputTrigger` | `virtual void Reset()` | `YamaEngine/Input/InputTriggerSystem.cs` | 51 |
| `Reset` | `MultiTapInteraction` | `override void Reset()` | `YamaEngine/Input/InputInteractionSystem.cs` | 394 |
| `Reset` | `MultiTapTrigger` | `override void Reset()` | `YamaEngine/Input/InputTriggerSystem.cs` | 282 |
| `Reset` | `PulseTrigger` | `override void Reset()` | `YamaEngine/Input/InputTriggerSystem.cs` | 481 |
| `Reset` | `SlowTapInteraction` | `override void Reset()` | `YamaEngine/Input/InputInteractionSystem.cs` | 301 |
| `Reset` | `SmoothModifier` | `void Reset()` | `YamaEngine/Input/InputModifierSystem.cs` | 850 |
| `Reset` | `TapInteraction` | `override void Reset()` | `YamaEngine/Input/InputInteractionSystem.cs` | 237 |
| `Reset` | `ThresholdDirection` | `override void Reset()` | `YamaEngine/Input/InputTriggerSystem.cs` | 406 |
| `Reset` | `WaitInteraction` | `override void Reset()` | `YamaEngine/Input/InputInteractionSystem.cs` | 464 |
| `ResetAll` | `ModifierPipeline` | `void ResetAll()` | `YamaEngine/Input/InputModifierSystem.cs` | 1041 |
| `ResetAll` | `ProcessorPipeline` | `void ResetAll()` | `YamaEngine/Input/InputProcessorSystem.cs` | 413 |
| `ResetAllActions` | `InputActionManager` | `void ResetAllActions()` | `YamaEngine/Input/InputActionSystem.cs` | 1687 |
| `ResetAllTriggers` | `InputActionManager` | `void ResetAllTriggers()` | `YamaEngine/Input/InputActionSystem.cs` | 1702 |
| `ResetFunc` | `CustomTrigger` | `Action ResetFunc` | `YamaEngine/Input/InputTriggerSystem.cs` | 501 |
| `ResetSmooth` | `SmoothProcessor` | `void ResetSmooth()` | `YamaEngine/Input/InputProcessorSystem.cs` | 329 |
| `RestoreDefaults` | `InputRebindingManager` | `void RestoreDefaults()` | `YamaEngine/Input/InputRebindingSystem.cs` | 423 |
| `Revert` | `InputRebinding` | `void Revert()` | `YamaEngine/Input/InputRebindingSystem.cs` | 124 |
| `RightRumble` | `GamepadDevice` | `float RightRumble` | `YamaEngine/Input/InputDeviceSystem.cs` | 506 |
| `RightStick` | `GamepadDevice` | `Vector2 RightStick` | `YamaEngine/Input/InputDeviceSystem.cs` | 465 |
| `RightStickDeadzone` | `GamepadDevice` | `float RightStickDeadzone` | `YamaEngine/Input/InputDeviceSystem.cs` | 498 |
| `RightTrigger` | `GamepadDevice` | `float RightTrigger` | `YamaEngine/Input/InputDeviceSystem.cs` | 471 |
| `RightTriggerEffect` | `DualSenseDevice` | `TriggerEffect? RightTriggerEffect` | `YamaEngine/Input/InputDeviceSystem.cs` | 932 |
| `Role` | `HandRole` | `HandRole Role` | `YamaEngine/Input/InputDeviceSystem.cs` | 809 |
| `RotateSensitivity` | `GestureInfo` | `float RotateSensitivity` | `YamaEngine/Input/InputBrushSystem.cs` | 402 |
| `Rotation` | `HandRole` | `Quaternion Rotation` | `YamaEngine/Input/InputDeviceSystem.cs` | 815 |
| `RumbleDuration` | `GamepadDevice` | `float RumbleDuration` | `YamaEngine/Input/InputDeviceSystem.cs` | 509 |
| `SampleCount` | `SmoothModifier` | `int SampleCount` | `YamaEngine/Input/InputModifierSystem.cs` | 694 |
| `SaveAsset` | `InputActionManager` | `void SaveAsset(InputActionAsset asset, string filePath, bool binary = false)` | `YamaEngine/Input/InputActionSystem.cs` | 1566 |
| `SaveToBinary` | `ActionBindingResolver` | `static byte[] SaveToBinary(InputActionAsset asset)` | `YamaEngine/Input/InputActionSystem.cs` | 1183 |
| `SaveToBinaryFile` | `ActionBindingResolver` | `static void SaveToBinaryFile(InputActionAsset asset, string filePath)` | `YamaEngine/Input/InputActionSystem.cs` | 1192 |
| `SaveToJson` | `ActionBindingResolver` | `static string SaveToJson(InputActionAsset asset)` | `YamaEngine/Input/InputActionSystem.cs` | 1144 |
| `SaveToJsonFile` | `ActionBindingResolver` | `static void SaveToJsonFile(InputActionAsset asset, string filePath)` | `YamaEngine/Input/InputActionSystem.cs` | 1154 |
| `ScaleModifier` | `ScaleModifier` | `ScaleModifier(float factor = 1.0f) : base("Scale")` | `YamaEngine/Input/InputModifierSystem.cs` | 386 |
| `ScaleModifier` | `ScaleModifier` | `ScaleModifier(float x, float y, float z) : base("Scale")` | `YamaEngine/Input/InputModifierSystem.cs` | 391 |
| `ScaleProcessor` | `ScaleProcessor` | `ScaleProcessor(float factor = 1.0f) : base("Scale")` | `YamaEngine/Input/InputProcessorSystem.cs` | 201 |
| `ScaleProcessor` | `ScaleProcessor` | `ScaleProcessor(float x, float y, float z) : base("Scale")` | `YamaEngine/Input/InputProcessorSystem.cs` | 206 |
| `ScrollWheel` | `MouseDevice` | `float ScrollWheel` | `YamaEngine/Input/InputDeviceSystem.cs` | 366 |
| `ScrollWheelHorizontal` | `MouseDevice` | `float ScrollWheelHorizontal` | `YamaEngine/Input/InputDeviceSystem.cs` | 369 |
| `SectionCount` | `EffectType` | `int SectionCount` | `YamaEngine/Input/InputDeviceSystem.cs` | 1008 |
| `SectionStrengths` | `EffectType` | `float[] SectionStrengths` | `YamaEngine/Input/InputDeviceSystem.cs` | 1010 |
| `SerializeToBinary` | `InputActionAssetSerialization` | `static byte[] SerializeToBinary(InputActionAsset asset)` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 58 |
| `SerializeToFile` | `InputActionAssetSerialization` | `static void SerializeToFile(InputActionAsset asset, string filePath)` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 49 |
| `SerializeToJson` | `InputActionAssetSerialization` | `static string SerializeToJson(InputActionAsset asset)` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 38 |
| `SetActiveBrush` | `BrushManager` | `void SetActiveBrush(string name)` | `YamaEngine/Input/InputBrushSystem.cs` | 682 |
| `SetButton` | `GamepadDevice` | `void SetButton(string button, bool pressed)` | `YamaEngine/Input/InputDeviceSystem.cs` | 555 |
| `SetButton` | `MouseDevice` | `void SetButton(int button, bool pressed)` | `YamaEngine/Input/InputDeviceSystem.cs` | 407 |
| `SetButtonValue` | `GamepadDevice` | `void SetButtonValue(string button, float value)` | `YamaEngine/Input/InputDeviceSystem.cs` | 563 |
| `SetDPad` | `GamepadDevice` | `void SetDPad(float x, float y)` | `YamaEngine/Input/InputDeviceSystem.cs` | 578 |
| `SetFingerCurl` | `HandRole` | `void SetFingerCurl(int finger, float curl)` | `YamaEngine/Input/InputDeviceSystem.cs` | 869 |
| `SetHDRumble` | `SwitchProDevice` | `void SetHDRumble(float intensity, float frequency)` | `YamaEngine/Input/InputDeviceSystem.cs` | 913 |
| `SetKeyDown` | `KeyboardDevice` | `void SetKeyDown(string key)` | `YamaEngine/Input/InputDeviceSystem.cs` | 268 |
| `SetKeyUp` | `KeyboardDevice` | `void SetKeyUp(string key)` | `YamaEngine/Input/InputDeviceSystem.cs` | 284 |
| `SetLED` | `DualSenseDevice` | `void SetLED(float r, float g, float b)` | `YamaEngine/Input/InputDeviceSystem.cs` | 971 |
| `SetLeftStick` | `GamepadDevice` | `void SetLeftStick(float x, float y)` | `YamaEngine/Input/InputDeviceSystem.cs` | 541 |
| `SetPartValue` | `InputBindingComposite` | `void SetPartValue(string part, float value)` | `YamaEngine/Input/InputActionSystem.cs` | 209 |
| `SetPose` | `HandRole` | `void SetPose(Vector3 position, Quaternion rotation, Vector3 velocity, Vector3 angularVelocity)` | `YamaEngine/Input/InputDeviceSystem.cs` | 859 |
| `SetPosition` | `MouseDevice` | `void SetPosition(float x, float y)` | `YamaEngine/Input/InputDeviceSystem.cs` | 392 |
| `SetRightStick` | `GamepadDevice` | `void SetRightStick(float x, float y)` | `YamaEngine/Input/InputDeviceSystem.cs` | 548 |
| `SetRumble` | `GamepadDevice` | `void SetRumble(float left, float right, float duration = 0f)` | `YamaEngine/Input/InputDeviceSystem.cs` | 588 |
| `SetScrollWheel` | `MouseDevice` | `void SetScrollWheel(float vertical, float horizontal = 0f)` | `YamaEngine/Input/InputDeviceSystem.cs` | 419 |
| `SetTilt` | `PenType` | `void SetTilt(float x, float y)` | `YamaEngine/Input/InputBrushSystem.cs` | 322 |
| `SetTriggerEffect` | `DualSenseDevice` | `void SetTriggerEffect(int side, TriggerEffect effect)` | `YamaEngine/Input/InputDeviceSystem.cs` | 957 |
| `SetTriggers` | `GamepadDevice` | `void SetTriggers(float left, float right)` | `YamaEngine/Input/InputDeviceSystem.cs` | 570 |
| `Shape` | `PenType` | `PenType Shape` | `YamaEngine/Input/InputBrushSystem.cs` | 304 |
| `ShiftPressed` | `KeyboardDevice` | `bool ShiftPressed` | `YamaEngine/Input/InputDeviceSystem.cs` | 245 |
| `ShowCanceled` | `DefaultRebindingUI` | `void ShowCanceled(string actionName)` | `YamaEngine/Input/InputRebindingSystem.cs` | 289 |
| `ShowComplete` | `DefaultRebindingUI` | `void ShowComplete(string actionName, string newBinding)` | `YamaEngine/Input/InputRebindingSystem.cs` | 284 |
| `ShowPrompt` | `DefaultRebindingUI` | `void ShowPrompt(string actionName, string currentBinding)` | `YamaEngine/Input/InputRebindingSystem.cs` | 274 |
| `ShowTimeout` | `DefaultRebindingUI` | `void ShowTimeout(string actionName)` | `YamaEngine/Input/InputRebindingSystem.cs` | 294 |
| `SlowTapInteraction` | `SlowTapInteraction` | `SlowTapInteraction(float minDuration = 0.5f) : base("SlowTap")` | `YamaEngine/Input/InputInteractionSystem.cs` | 262 |
| `SlowTapTrigger` | `SlowTapTrigger` | `SlowTapTrigger(float minHoldTime = 0.5f) : base("SlowTap")` | `YamaEngine/Input/InputTriggerSystem.cs` | 303 |
| `SmoothModifier` | `SmoothModifier` | `SmoothModifier(float smoothingFactor = 0.15f, SmoothAlgorithm algorithm = SmoothAlgorithm.Exponential)` | `YamaEngine/Input/InputModifierSystem.cs` | 712 |
| `SmoothModifier` | `SmoothModifier` | `SmoothModifier(int sampleCount, SmoothAlgorithm algorithm = SmoothAlgorithm.WeightedAverage)` | `YamaEngine/Input/InputModifierSystem.cs` | 719 |
| `SmoothProcessor` | `SmoothProcessor` | `SmoothProcessor(float smoothingFactor = 0.2f) : base("Smooth")` | `YamaEngine/Input/InputProcessorSystem.cs` | 299 |
| `SmoothingFactor` | `SmoothModifier` | `float SmoothingFactor` | `YamaEngine/Input/InputModifierSystem.cs` | 691 |
| `SmoothingFactor` | `SmoothProcessor` | `float SmoothingFactor` | `YamaEngine/Input/InputProcessorSystem.cs` | 288 |
| `Spacing` | `InputBrush` | `float Spacing` | `YamaEngine/Input/InputBrushSystem.cs` | 84 |
| `SpatialDevice` | `HandRole` | `SpatialDevice(HandRole role = HandRole.Unknown) : base("Spatial", InputDeviceType.Spatial)` | `YamaEngine/Input/InputDeviceSystem.cs` | 841 |
| `Start` | `RebindingState` | `void Start(EnhancedInputAction action, int bindingIndex = -1)` | `YamaEngine/Input/InputRebindingSystem.cs` | 194 |
| `StartPosition` | `EffectType` | `float StartPosition` | `YamaEngine/Input/InputDeviceSystem.cs` | 1004 |
| `StartRebinding` | `InputRebindingManager` | `InputRebindingContext StartRebinding(EnhancedInputAction action, int bindingIndex = -1, float timeout = 10f)` | `YamaEngine/Input/InputRebindingSystem.cs` | 377 |
| `StartTime` | `TouchPoint` | `float StartTime` | `YamaEngine/Input/InputDeviceSystem.cs` | 677 |
| `StartedCallback` | `EnhancedInputAction` | `Action<EnhancedInputAction>? StartedCallback` | `YamaEngine/Input/InputActionSystem.cs` | 504 |
| `StartedTouches` | `TouchPhase` | `List<TouchPoint> StartedTouches` | `YamaEngine/Input/InputDeviceSystem.cs` | 697 |
| `State` | `EnhancedInputAction` | `InputActionState State` | `YamaEngine/Input/InputActionSystem.cs` | 463 |
| `State` | `RebindingState` | `RebindingState State` | `YamaEngine/Input/InputRebindingSystem.cs` | 160 |
| `StepModifier` | `StepModifier` | `StepModifier(int steps = 4) : base("Step")` | `YamaEngine/Input/InputModifierSystem.cs` | 1104 |
| `Steps` | `StepModifier` | `int Steps` | `YamaEngine/Input/InputModifierSystem.cs` | 1102 |
| `StopRumble` | `GamepadDevice` | `void StopRumble()` | `YamaEngine/Input/InputDeviceSystem.cs` | 597 |
| `Strength` | `EffectType` | `float Strength` | `YamaEngine/Input/InputDeviceSystem.cs` | 1006 |
| `Strength` | `InputBrush` | `float Strength` | `YamaEngine/Input/InputBrushSystem.cs` | 60 |
| `SuperPressed` | `KeyboardDevice` | `bool SuperPressed` | `YamaEngine/Input/InputDeviceSystem.cs` | 247 |
| `SwipeMaxDuration` | `GestureInfo` | `float SwipeMaxDuration` | `YamaEngine/Input/InputBrushSystem.cs` | 406 |
| `SwipeMinDistance` | `GestureInfo` | `float SwipeMinDistance` | `YamaEngine/Input/InputBrushSystem.cs` | 404 |
| `SwitchProDevice` | `SwitchProDevice` | `SwitchProDevice() : base()` | `YamaEngine/Input/InputDeviceSystem.cs` | 905 |
| `SwitchScheme` | `InputRebindingManager` | `void SwitchScheme(string schemeName)` | `YamaEngine/Input/InputRebindingSystem.cs` | 354 |
| `SwizzleModifier` | `SwizzleModifier` | `SwizzleModifier(string order = "XY") : base("Swizzle")` | `YamaEngine/Input/InputModifierSystem.cs` | 485 |
| `SwizzleModifierV2` | `SwizzleModifierV2` | `SwizzleModifierV2(int outX = 0, int outY = 1, int outZ = 2) : base("SwizzleV2")` | `YamaEngine/Input/InputModifierSystem.cs` | 626 |
| `TapCount` | `MultiTapInteraction` | `int TapCount` | `YamaEngine/Input/InputInteractionSystem.cs` | 320 |
| `TapCount` | `MultiTapTrigger` | `int TapCount` | `YamaEngine/Input/InputTriggerSystem.cs` | 216 |
| `TapInteraction` | `TapInteraction` | `TapInteraction(float maxDuration = 0.2f) : base("Tap")` | `YamaEngine/Input/InputInteractionSystem.cs` | 196 |
| `TapInterval` | `MultiTapInteraction` | `float TapInterval` | `YamaEngine/Input/InputInteractionSystem.cs` | 323 |
| `TapInterval` | `MultiTapTrigger` | `float TapInterval` | `YamaEngine/Input/InputTriggerSystem.cs` | 219 |
| `TapModifier` | `TapModifier` | `TapModifier(float maxDuration = 0.3f) : base("Tap")` | `YamaEngine/Input/InputModifierSystem.cs` | 109 |
| `TapTrigger` | `TapTrigger` | `TapTrigger(float maxHoldTime = 0.3f) : base("Tap")` | `YamaEngine/Input/InputTriggerSystem.cs` | 179 |
| `TargetAction` | `RebindingState` | `EnhancedInputAction? TargetAction` | `YamaEngine/Input/InputRebindingSystem.cs` | 163 |
| `TargetBindingIndex` | `RebindingState` | `int TargetBindingIndex` | `YamaEngine/Input/InputRebindingSystem.cs` | 166 |
| `TextInputBuffer` | `KeyboardDevice` | `string TextInputBuffer` | `YamaEngine/Input/InputDeviceSystem.cs` | 250 |
| `Threshold` | `ThresholdTrigger` | `float Threshold` | `YamaEngine/Input/InputTriggerSystem.cs` | 336 |
| `ThresholdTrigger` | `ThresholdDirection` | `ThresholdTrigger(float threshold = 0.5f) : base("Threshold")` | `YamaEngine/Input/InputTriggerSystem.cs` | 358 |
| `Thumbstick` | `HandRole` | `Vector2 Thumbstick` | `YamaEngine/Input/InputDeviceSystem.cs` | 839 |
| `Tilt` | `InputPenBrush` | `Vector2 Tilt` | `YamaEngine/Input/InputBrushSystem.cs` | 285 |
| `Timeout` | `RebindingState` | `float Timeout` | `YamaEngine/Input/InputRebindingSystem.cs` | 169 |
| `ToString` | `EnhancedInputAction` | `override string ToString()` | `YamaEngine/Input/InputActionSystem.cs` | 852 |
| `ToString` | `InputBinding` | `override string ToString()` | `YamaEngine/Input/InputActionSystem.cs` | 181 |
| `ToString` | `InputDevice` | `override string ToString()` | `YamaEngine/Input/InputDeviceSystem.cs` | 180 |
| `TotalInputEvents` | `InputDevice` | `long TotalInputEvents` | `YamaEngine/Input/InputDeviceSystem.cs` | 112 |
| `TotalUsageTime` | `InputDevice` | `float TotalUsageTime` | `YamaEngine/Input/InputDeviceSystem.cs` | 115 |
| `Touch` | `InputDeviceManager` | `TouchDevice Touch` | `YamaEngine/Input/InputDeviceSystem.cs` | 1043 |
| `TouchDevice` | `TouchPhase` | `TouchDevice() : base("Touch", InputDeviceType.Touch)` | `YamaEngine/Input/InputDeviceSystem.cs` | 702 |
| `Touchpad1Position` | `DualSenseDevice` | `Vector2 Touchpad1Position` | `YamaEngine/Input/InputDeviceSystem.cs` | 935 |
| `Touchpad1Touched` | `DualSenseDevice` | `bool Touchpad1Touched` | `YamaEngine/Input/InputDeviceSystem.cs` | 936 |
| `Touchpad2Position` | `DualSenseDevice` | `Vector2 Touchpad2Position` | `YamaEngine/Input/InputDeviceSystem.cs` | 937 |
| `Touchpad2Touched` | `DualSenseDevice` | `bool Touchpad2Touched` | `YamaEngine/Input/InputDeviceSystem.cs` | 938 |
| `TouchpadPosition` | `GamepadDevice` | `Vector2 TouchpadPosition` | `YamaEngine/Input/InputDeviceSystem.cs` | 519 |
| `TouchpadTouched` | `GamepadDevice` | `bool TouchpadTouched` | `YamaEngine/Input/InputDeviceSystem.cs` | 517 |
| `Trigger` | `EnhancedInputAction` | `InputTrigger Trigger` | `YamaEngine/Input/InputActionSystem.cs` | 487 |
| `Trigger` | `InteractionResult` | `static InteractionResult Trigger` | `YamaEngine/Input/InputInteractionSystem.cs` | 82 |
| `TriggerOnPress` | `PulseTrigger` | `bool TriggerOnPress` | `YamaEngine/Input/InputTriggerSystem.cs` | 429 |
| `TriggerOnStart` | `TapInteraction` | `bool TriggerOnStart` | `YamaEngine/Input/InputInteractionSystem.cs` | 191 |
| `TriggerParams` | `ActionBindingResolver` | `Dictionary<string, float>? TriggerParams` | `YamaEngine/Input/InputActionSystem.cs` | 1418 |
| `TriggerType` | `ActionBindingResolver` | `string? TriggerType` | `YamaEngine/Input/InputActionSystem.cs` | 1417 |
| `TriggerValue` | `HandRole` | `float TriggerValue` | `YamaEngine/Input/InputDeviceSystem.cs` | 833 |
| `TriggerWithValue` | `InteractionResult` | `static InteractionResult TriggerWithValue(float value)` | `YamaEngine/Input/InputInteractionSystem.cs` | 83 |
| `Triggered` | `InteractionResult` | `bool Triggered` | `YamaEngine/Input/InputInteractionSystem.cs` | 72 |
| `TryGetAction` | `InputActionMap` | `bool TryGetAction(string name, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out EnhancedInputAction? action)` | `YamaEngine/Input/InputActionSystem.cs` | 929 |
| `TryGetActionMap` | `InputActionAsset` | `bool TryGetActionMap(string name, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out InputActionMap? map)` | `YamaEngine/Input/InputActionSystem.cs` | 1024 |
| `Twist` | `InputPenBrush` | `float Twist` | `YamaEngine/Input/InputBrushSystem.cs` | 288 |
| `TwoModifiersComposite` | `TwoModifiersComposite` | `TwoModifiersComposite(string name = "TwoModifiers") : base(name, InputActionType.Button)` | `YamaEngine/Input/InputActionSystem.cs` | 368 |
| `Type` | `ActionBindingResolver` | `InputActionType Type` | `YamaEngine/Input/InputActionSystem.cs` | 1413 |
| `Type` | `DeadZoneModifier` | `DeadZoneType Type` | `YamaEngine/Input/InputModifierSystem.cs` | 274 |
| `Type` | `EffectType` | `EffectType Type` | `YamaEngine/Input/InputDeviceSystem.cs` | 1002 |
| `Type` | `GestureInfo` | `GestureType Type` | `YamaEngine/Input/InputBrushSystem.cs` | 381 |
| `Type` | `InputBrush` | `BrushType Type` | `YamaEngine/Input/InputBrushSystem.cs` | 54 |
| `TypeName` | `InputBindingCompositeDTO` | `string TypeName` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 588 |
| `UI` | `InputRebindingManager` | `IRebindingUI? UI` | `YamaEngine/Input/InputRebindingSystem.cs` | 335 |
| `UndoLastRebinding` | `InputRebindingManager` | `bool UndoLastRebinding()` | `YamaEngine/Input/InputRebindingSystem.cs` | 409 |
| `Uniform` | `ScaleModifier` | `bool Uniform` | `YamaEngine/Input/InputModifierSystem.cs` | 381 |
| `Uniform` | `ScaleProcessor` | `bool Uniform` | `YamaEngine/Input/InputProcessorSystem.cs` | 196 |
| `UnlockPointer` | `MouseDevice` | `void UnlockPointer()` | `YamaEngine/Input/InputDeviceSystem.cs` | 434 |
| `UnregisterAsset` | `InputActionManager` | `void UnregisterAsset(InputActionAsset asset)` | `YamaEngine/Input/InputActionSystem.cs` | 1536 |
| `UnregisterDevice` | `InputDeviceManager` | `void UnregisterDevice(InputDevice device)` | `YamaEngine/Input/InputDeviceSystem.cs` | 1086 |
| `Update` | `GamepadDevice` | `override void Update(float deltaTime)` | `YamaEngine/Input/InputDeviceSystem.cs` | 607 |
| `Update` | `HotReloadWatcher` | `void Update(float deltaTime)` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 437 |
| `Update` | `InputActionManager` | `void Update(float deltaTime)` | `YamaEngine/Input/InputActionSystem.cs` | 1614 |
| `Update` | `InputDevice` | `virtual void Update(float deltaTime)` | `YamaEngine/Input/InputDeviceSystem.cs` | 157 |
| `Update` | `InputDeviceManager` | `void Update(float deltaTime)` | `YamaEngine/Input/InputDeviceSystem.cs` | 1115 |
| `Update` | `InputRebindingManager` | `void Update(float deltaTime)` | `YamaEngine/Input/InputRebindingSystem.cs` | 433 |
| `Update` | `KeyboardDevice` | `override void Update(float deltaTime)` | `YamaEngine/Input/InputDeviceSystem.cs` | 324 |
| `Update` | `MouseDevice` | `override void Update(float deltaTime)` | `YamaEngine/Input/InputDeviceSystem.cs` | 442 |
| `Update` | `RebindingState` | `void Update(float deltaTime)` | `YamaEngine/Input/InputRebindingSystem.cs` | 222 |
| `Update` | `TouchPhase` | `override void Update(float deltaTime)` | `YamaEngine/Input/InputDeviceSystem.cs` | 773 |
| `UpdateActiveBrush` | `BrushManager` | `void UpdateActiveBrush(Vector3 worldPosition, float pressure, float deltaTime)` | `YamaEngine/Input/InputBrushSystem.cs` | 693 |
| `UpdateProgress` | `DefaultRebindingUI` | `void UpdateProgress(float elapsedTime, float timeout)` | `YamaEngine/Input/InputRebindingSystem.cs` | 279 |
| `UpdateStroke` | `InputBrush` | `void UpdateStroke(Vector3 worldPosition, float pressure, float deltaTime)` | `YamaEngine/Input/InputBrushSystem.cs` | 134 |
| `UpdateTouch` | `TouchPhase` | `void UpdateTouch(int id, float x, float y, float pressure = 1f, float radius = 0f)` | `YamaEngine/Input/InputDeviceSystem.cs` | 728 |
| `UseAbsolute` | `ThresholdTrigger` | `bool UseAbsolute` | `YamaEngine/Input/InputTriggerSystem.cs` | 339 |
| `Value` | `EnhancedInputAction` | `float Value` | `YamaEngine/Input/InputActionSystem.cs` | 469 |
| `Value` | `GestureInfo` | `float Value` | `YamaEngine/Input/InputBrushSystem.cs` | 383 |
| `ValueType` | `InputBindingComposite` | `InputActionType ValueType` | `YamaEngine/Input/InputActionSystem.cs` | 197 |
| `ValueType` | `InputBindingCompositeDTO` | `InputActionType ValueType` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 589 |
| `Vector2Composite` | `Vector2Composite` | `Vector2Composite(string name = "2DVector") : base(name, InputActionType.Vector2)` | `YamaEngine/Input/InputActionSystem.cs` | 301 |
| `Vector2Value` | `EnhancedInputAction` | `Vector2 Vector2Value` | `YamaEngine/Input/InputActionSystem.cs` | 472 |
| `Vector3Composite` | `Vector3Composite` | `Vector3Composite(string name = "3DVector") : base(name, InputActionType.Vector3)` | `YamaEngine/Input/InputActionSystem.cs` | 401 |
| `Vector3Value` | `EnhancedInputAction` | `Vector3 Vector3Value` | `YamaEngine/Input/InputActionSystem.cs` | 475 |
| `Velocity` | `HandRole` | `Vector3 Velocity` | `YamaEngine/Input/InputDeviceSystem.cs` | 818 |
| `Vendor` | `InputDevice` | `string Vendor` | `YamaEngine/Input/InputDeviceSystem.cs` | 77 |
| `Version` | `ActionBindingResolver` | `int Version` | `YamaEngine/Input/InputActionSystem.cs` | 1395 |
| `Version` | `InputActionAsset` | `int Version` | `YamaEngine/Input/InputActionSystem.cs` | 990 |
| `Version` | `InputActionAssetDTO` | `int Version` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 539 |
| `Wait` | `InteractionResult` | `static InteractionResult Wait` | `YamaEngine/Input/InputInteractionSystem.cs` | 85 |
| `WaitInteraction` | `WaitInteraction` | `WaitInteraction(float duration = 1.0f) : base("Wait")` | `YamaEngine/Input/InputInteractionSystem.cs` | 423 |
| `Waiting` | `InteractionResult` | `bool Waiting` | `YamaEngine/Input/InputInteractionSystem.cs` | 77 |
| `WasCanceledThisFrame` | `EnhancedInputAction` | `bool WasCanceledThisFrame` | `YamaEngine/Input/InputActionSystem.cs` | 841 |
| `WasJustPressed` | `KeyboardDevice` | `bool WasJustPressed(string key)` | `YamaEngine/Input/InputDeviceSystem.cs` | 311 |
| `WasJustReleased` | `KeyboardDevice` | `bool WasJustReleased(string key)` | `YamaEngine/Input/InputDeviceSystem.cs` | 318 |
| `WasPerformedThisFrame` | `EnhancedInputAction` | `bool WasPerformedThisFrame` | `YamaEngine/Input/InputActionSystem.cs` | 835 |
| `WasStartedThisFrame` | `EnhancedInputAction` | `bool WasStartedThisFrame` | `YamaEngine/Input/InputActionSystem.cs` | 838 |
| `Weight` | `ActionBindingResolver` | `float Weight` | `YamaEngine/Input/InputActionSystem.cs` | 1425 |
| `Weight` | `InputBinding` | `float Weight` | `YamaEngine/Input/InputActionSystem.cs` | 133 |
| `Weight` | `InputBindingDTO` | `float Weight` | `YamaEngine/Input/InputActionAssetSerialization.cs` | 581 |
| `WithInteraction` | `InputBinding` | `InputBinding WithInteraction(InputInteraction interaction)` | `YamaEngine/Input/InputActionSystem.cs` | 175 |
| `WithModifier` | `InputBinding` | `InputBinding WithModifier(InputModifier modifier)` | `YamaEngine/Input/InputActionSystem.cs` | 161 |
| `WithProcessor` | `InputBinding` | `InputBinding WithProcessor(InputProcessor processor)` | `YamaEngine/Input/InputActionSystem.cs` | 168 |
| `WithTrigger` | `EnhancedInputAction` | `EnhancedInputAction WithTrigger(InputTrigger trigger)` | `YamaEngine/Input/InputActionSystem.cs` | 589 |
| `struct` | `EnhancedInputAction` | `T ReadValue<T>() where T : struct` | `YamaEngine/Input/InputActionSystem.cs` | 844 |
