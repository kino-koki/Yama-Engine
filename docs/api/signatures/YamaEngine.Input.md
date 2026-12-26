# 签名倒排索引 · `YamaEngine.Input`

> 593 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 593 |
| 不同成员名 | 464 |
| 涉及类型 | 48 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `0` | `TouchPoint` | `float Pressure;  // 0.0-1.0` | `YamaEngine/Input/InputSystemReal.cs` | 867 |
| `ActionBindings` | `InputMappingContext` | `Dictionary<string, List<KeyBinding>> ActionBindings` | `YamaEngine/Input/EnhancedInputSystem.cs` | 257 |
| `ActionCount` | `InputActionMapReal` | `int ActionCount` | `YamaEngine/Input/InputActionMapReal.cs` | 121 |
| `ActionName` | `BindingRecord` | `string ActionName` | `YamaEngine/Input/InputRebindingReal.cs` | 131 |
| `ActionName` | `RebindUIData` | `string ActionName` | `YamaEngine/Input/InputRebindingReal.cs` | 172 |
| `Actions` | `InputActionMapReal` | `Dictionary<string, InputActionReal> Actions` | `YamaEngine/Input/InputActionMapReal.cs` | 46 |
| `ActiveControlScheme` | `PlayerInputComponent` | `string? ActiveControlScheme` | `YamaEngine/Input/EnhancedInputSystem.cs` | 989 |
| `ActiveTouchCount` | `TouchDevice` | `int ActiveTouchCount` | `YamaEngine/Input/InputSystemReal.cs` | 908 |
| `Add` | `Add` | `Add(float offset = 0.0f)` | `YamaEngine/Input/InputActionMapReal.cs` | 738 |
| `Add` | `ProcessorChain` | `void Add(IInputProcessorReal processor)` | `YamaEngine/Input/InputActionMapReal.cs` | 775 |
| `AddAction` | `InputActionMapReal` | `void AddAction(InputActionReal action)` | `YamaEngine/Input/InputActionMapReal.cs` | 58 |
| `AddBinding` | `InputActionReal` | `void AddBinding(string path, float scale = 1.0f)` | `YamaEngine/Input/InputSystemReal.cs` | 1417 |
| `AddBinding` | `InputMappingContext` | `InputMappingContext AddBinding(string actionName, KeyBinding binding)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 277 |
| `AddDelta` | `MouseDevice` | `void AddDelta(float dx, float dy)` | `YamaEngine/Input/InputSystemReal.cs` | 469 |
| `AddModifier` | `PlayerInputComponent` | `void AddModifier(string actionName, InputModifier modifier)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1067 |
| `AddTouch` | `TouchDevice` | `void AddTouch(int touchId, Vector2 position, float pressure = 0.5f, float radius = 1.0f)` | `YamaEngine/Input/InputSystemReal.cs` | 922 |
| `AltFire` | `InputActionNames` | `const string AltFire    = "AltFire"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 44 |
| `AnyKeyDown` | `KeyboardDevice` | `bool AnyKeyDown()` | `YamaEngine/Input/InputSystemReal.cs` | 342 |
| `ApplyBinding` | `InputRebindingReal` | `void ApplyBinding(string actionName, string newBindingPath)` | `YamaEngine/Input/InputRebindingReal.cs` | 377 |
| `ApplyBinding` | `InputRebindingReal` | `void ApplyBinding(string actionName, string newBindingPath, string controlScheme)` | `YamaEngine/Input/InputRebindingReal.cs` | 419 |
| `ApplyDeadzone` | `GamepadDevice` | `static void ApplyDeadzone(float inputX, float inputY, float deadzone,` | `YamaEngine/Input/InputSystemReal.cs` | 706 |
| `ApplyTriggerCurve` | `GamepadAxisProcessor` | `bool ApplyTriggerCurve` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1568 |
| `Axis` | `KeyBinding` | `InputAxis Axis` | `YamaEngine/Input/EnhancedInputSystem.cs` | 99 |
| `AxisDeadzone` | `AxisDeadzone` | `AxisDeadzone(float min = 0.1f, float max = 0.9f)` | `YamaEngine/Input/InputActionMapReal.cs` | 649 |
| `AxisDirection` | `KeyBinding` | `InputAxisDirection AxisDirection` | `YamaEngine/Input/EnhancedInputSystem.cs` | 102 |
| `AxisProcessor` | `EnhancedInputSystem` | `GamepadAxisProcessor AxisProcessor` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1651 |
| `AxisThreshold` | `KeyBinding` | `float AxisThreshold` | `YamaEngine/Input/EnhancedInputSystem.cs` | 105 |
| `AxisValue` | `InputAction` | `Vector2 AxisValue` | `YamaEngine/Input/InputSystem.cs` | 58 |
| `BaseInput` | `EnhancedInputSystem` | `InputSystem BaseInput` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1642 |
| `BeginIMEComposition` | `KeyboardDevice` | `void BeginIMEComposition(string text)` | `YamaEngine/Input/InputSystemReal.cs` | 244 |
| `BindAxis` | `InputAction` | `InputAction BindAxis(InputAxis axis, InputAxisDirection dir = InputAxisDirection.Positive, float threshold = 0.5f)` | `YamaEngine/Input/InputSystem.cs` | 77 |
| `BindGamepadAxis` | `InputMappingContext` | `InputMappingContext BindGamepadAxis(string actionName, InputAxis axis,` | `YamaEngine/Input/EnhancedInputSystem.cs` | 298 |
| `BindGamepadButton` | `InputMappingContext` | `InputMappingContext BindGamepadButton(string actionName, InputKey button)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 292 |
| `BindGesture` | `InputMappingContext` | `InputMappingContext BindGesture(string actionName, TouchGestureType gesture)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 311 |
| `BindKey` | `InputAction` | `InputAction BindKey(InputKey key, params InputKey[] modifiers)` | `YamaEngine/Input/InputSystem.cs` | 71 |
| `BindKeyboard` | `InputMappingContext` | `InputMappingContext BindKeyboard(string actionName, InputKey key, params InputKey[] modifiers)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 286 |
| `BindMouse` | `InputMappingContext` | `InputMappingContext BindMouse(string actionName, InputKey button)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 305 |
| `BindingPaths` | `BindingRecord` | `List<string> BindingPaths` | `YamaEngine/Input/InputRebindingReal.cs` | 134 |
| `Bindings` | `InputActionReal` | `List<InputActionBinding> Bindings` | `YamaEngine/Input/InputSystemReal.cs` | 1295 |
| `BlocksInput` | `InputContext` | `bool BlocksInput` | `YamaEngine/Input/InputSystem.cs` | 116 |
| `BoolValue` | `InputEvent` | `bool BoolValue` | `YamaEngine/Input/InputActionMapReal.cs` | 29 |
| `BuildPath` | `InputActionBindingReal` | `string BuildPath()` | `YamaEngine/Input/InputActionMapReal.cs` | 291 |
| `Cancel` | `InputActionNames` | `const string Cancel     = "Cancel"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 52 |
| `CancelIMEComposition` | `KeyboardDevice` | `void CancelIMEComposition()` | `YamaEngine/Input/InputSystemReal.cs` | 269 |
| `CancelRebind` | `InputRebindingReal` | `void CancelRebind()` | `YamaEngine/Input/InputRebindingReal.cs` | 332 |
| `CancelTouch` | `TouchDevice` | `void CancelTouch(int touchId)` | `YamaEngine/Input/InputSystemReal.cs` | 955 |
| `Category` | `InputAction` | `string Category` | `YamaEngine/Input/InputSystem.cs` | 49 |
| `Clamp` | `InputModifier` | `static InputModifier Clamp(float min = -1f, float max = 1f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 416 |
| `Clear` | `ProcessorChain` | `void Clear()` | `YamaEngine/Input/InputActionMapReal.cs` | 793 |
| `ClearAllInput` | `InputSystem` | `void ClearAllInput()` | `YamaEngine/Input/InputSystem.cs` | 441 |
| `ClearAllTouches` | `TouchDevice` | `void ClearAllTouches()` | `YamaEngine/Input/InputSystemReal.cs` | 1047 |
| `ClearBindings` | `InputMappingContext` | `void ClearBindings()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 326 |
| `ClearModifiers` | `PlayerInputComponent` | `void ClearModifiers(string actionName)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1081 |
| `CompositeType` | `InputActionBindingReal` | `CompositeBindingType CompositeType` | `YamaEngine/Input/InputActionMapReal.cs` | 252 |
| `Condition` | `KeyBinding` | `Func<bool>? Condition` | `YamaEngine/Input/EnhancedInputSystem.cs` | 126 |
| `Confirm` | `InputActionNames` | `const string Confirm    = "Confirm"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 51 |
| `ConfirmRebind` | `InputRebindingReal` | `void ConfirmRebind()` | `YamaEngine/Input/InputRebindingReal.cs` | 347 |
| `ControlName` | `InputActionBinding` | `string ControlName` | `YamaEngine/Input/InputSystemReal.cs` | 1267 |
| `ControlName` | `InputActionBindingReal` | `string ControlName` | `YamaEngine/Input/InputActionMapReal.cs` | 240 |
| `ControlPath` | `InputEvent` | `string ControlPath` | `YamaEngine/Input/InputActionMapReal.cs` | 26 |
| `ControlScheme` | `BindingRecord` | `string ControlScheme` | `YamaEngine/Input/InputRebindingReal.cs` | 137 |
| `ControlScheme` | `InputMappingContext` | `string? ControlScheme` | `YamaEngine/Input/EnhancedInputSystem.cs` | 261 |
| `ControlScheme` | `KeyBinding` | `string? ControlScheme` | `YamaEngine/Input/EnhancedInputSystem.cs` | 117 |
| `Count` | `ProcessorChain` | `int Count` | `YamaEngine/Input/InputActionMapReal.cs` | 818 |
| `CreateEditorContext` | `EnhancedInputSystem` | `static InputMappingContext CreateEditorContext()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 2016 |
| `CreateGameplayContext` | `EnhancedInputSystem` | `static InputMappingContext CreateGameplayContext()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1956 |
| `CreateUIContext` | `EnhancedInputSystem` | `static InputMappingContext CreateUIContext()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1994 |
| `Crouch` | `InputActionNames` | `const string Crouch     = "Crouch"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 37 |
| `CurrentBindingDisplay` | `RebindUIData` | `string CurrentBindingDisplay` | `YamaEngine/Input/InputRebindingReal.cs` | 175 |
| `CurrentRebindAction` | `InputRebindingReal` | `string CurrentRebindAction` | `YamaEngine/Input/InputRebindingReal.cs` | 219 |
| `CurrentTime` | `PlayerInputComponent` | `float CurrentTime` | `YamaEngine/Input/EnhancedInputSystem.cs` | 998 |
| `Curve` | `InputModifier` | `static InputModifier Curve(float exponent)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 419 |
| `CurveProcessor` | `CurveProcessor` | `CurveProcessor(float exponent = 2.0f, float factor = 1.0f)` | `YamaEngine/Input/InputActionMapReal.cs` | 830 |
| `Custom` | `InputModifier` | `static InputModifier Custom(Func<float, float> process)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 425 |
| `Custom` | `InputTrigger` | `static InputTrigger Custom(Func<float, float, bool, bool> evaluate)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 555 |
| `CustomEvaluate` | `InputTrigger` | `Func<float, float, bool, bool>? CustomEvaluate` | `YamaEngine/Input/EnhancedInputSystem.cs` | 524 |
| `CustomProcess` | `InputModifier` | `Func<float, float>? CustomProcess` | `YamaEngine/Input/EnhancedInputSystem.cs` | 397 |
| `DeadZone` | `InputModifier` | `static InputModifier DeadZone(float min = 0.1f, float max = 1.0f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 401 |
| `Deadzone` | `GamepadDevice` | `float Deadzone` | `YamaEngine/Input/InputSystemReal.cs` | 652 |
| `Deadzone` | `StickDeadzone` | `float Deadzone` | `YamaEngine/Input/InputActionMapReal.cs` | 609 |
| `DebugValues` | `ProcessorChain` | `IReadOnlyList<(string Name, float Value)> DebugValues` | `YamaEngine/Input/InputActionMapReal.cs` | 762 |
| `DefaultContext` | `InputSystem` | `InputContext DefaultContext` | `YamaEngine/Input/InputSystem.cs` | 215 |
| `Delete` | `InputActionNames` | `const string Delete     = "Delete"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 62 |
| `Delta` | `TouchPoint` | `Vector2 Delta` | `YamaEngine/Input/InputSystemReal.cs` | 866 |
| `Description` | `InputAction` | `string Description` | `YamaEngine/Input/InputSystem.cs` | 50 |
| `Description` | `InputActionReal` | `string Description` | `YamaEngine/Input/InputSystemReal.cs` | 1293 |
| `DetectedBindingDisplay` | `RebindUIData` | `string DetectedBindingDisplay` | `YamaEngine/Input/InputRebindingReal.cs` | 178 |
| `DeviceId` | `InputDeviceReal` | `int DeviceId` | `YamaEngine/Input/InputSystemReal.cs` | 130 |
| `DeviceId` | `InputEvent` | `int DeviceId` | `YamaEngine/Input/InputActionMapReal.cs` | 25 |
| `DeviceTimeout` | `InputDeviceHotplugDetector` | `float DeviceTimeout` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1332 |
| `DeviceType` | `InputActionBinding` | `InputDeviceTypeReal DeviceType` | `YamaEngine/Input/InputSystemReal.cs` | 1266 |
| `DeviceType` | `InputActionBindingReal` | `InputDeviceTypeReal DeviceType` | `YamaEngine/Input/InputActionMapReal.cs` | 237 |
| `DeviceType` | `InputDeviceReal` | `InputDeviceTypeReal DeviceType` | `YamaEngine/Input/InputSystemReal.cs` | 127 |
| `DeviceType` | `InputEvent` | `InputDeviceTypeReal DeviceType` | `YamaEngine/Input/InputActionMapReal.cs` | 24 |
| `Disable` | `InputActionMapReal` | `void Disable()` | `YamaEngine/Input/InputActionMapReal.cs` | 95 |
| `Disable` | `InputMappingContext` | `void Disable()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 342 |
| `DisableSensor` | `SensorDevice` | `void DisableSensor(SensorType type)` | `YamaEngine/Input/InputSystemReal.cs` | 1118 |
| `DisplayName` | `ControlScheme` | `string DisplayName` | `YamaEngine/Input/InputRebindingReal.cs` | 52 |
| `DisplayName` | `InputMappingContext` | `string DisplayName` | `YamaEngine/Input/EnhancedInputSystem.cs` | 245 |
| `DisplayName` | `InputMappingProfile` | `string DisplayName` | `YamaEngine/Input/InputSystem.cs` | 190 |
| `Dispose` | `InputSystem` | `void Dispose()` | `YamaEngine/Input/InputSystem.cs` | 504 |
| `DoubleTapMaxInterval` | `TouchGestureRecognizer` | `float DoubleTapMaxInterval` | `YamaEngine/Input/EnhancedInputSystem.cs` | 774 |
| `DualAxis` | `InputTrigger` | `static InputTrigger DualAxis(float threshold = 0.15f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 543 |
| `Duplicate` | `InputActionNames` | `const string Duplicate  = "Duplicate"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 65 |
| `EditorContext` | `InputSystem` | `InputContext EditorContext` | `YamaEngine/Input/InputSystem.cs` | 216 |
| `Enable` | `InputActionMapReal` | `void Enable()` | `YamaEngine/Input/InputActionMapReal.cs` | 85 |
| `Enable` | `InputMappingContext` | `void Enable()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 332 |
| `EnableSensor` | `SensorDevice` | `void EnableSensor(SensorType type, float updateIntervalHz = 60.0f)` | `YamaEngine/Input/InputSystemReal.cs` | 1104 |
| `Enabled` | `InputMappingContext` | `bool Enabled` | `YamaEngine/Input/EnhancedInputSystem.cs` | 251 |
| `Enabled` | `InputModifier` | `bool Enabled` | `YamaEngine/Input/EnhancedInputSystem.cs` | 391 |
| `Enabled` | `KeyBinding` | `bool Enabled` | `YamaEngine/Input/EnhancedInputSystem.cs` | 123 |
| `Enabled` | `PlayerInputComponent` | `bool Enabled` | `YamaEngine/Input/EnhancedInputSystem.cs` | 965 |
| `EndIMEComposition` | `KeyboardDevice` | `void EndIMEComposition(string finalText)` | `YamaEngine/Input/InputSystemReal.cs` | 257 |
| `EndLongPress` | `TouchGestureRecognizer` | `void EndLongPress()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 922 |
| `EndTouch` | `TouchDevice` | `void EndTouch(int touchId)` | `YamaEngine/Input/InputSystemReal.cs` | 942 |
| `EnhancedInputSystem` | `EnhancedInputSystem` | `EnhancedInputSystem()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1689 |
| `EnqueuePreprocess` | `PlayerInputComponent` | `void EnqueuePreprocess(Action action)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1086 |
| `EnqueueSystemInput` | `EnhancedInputSystem` | `void EnqueueSystemInput(Action action)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1807 |
| `EnvelopeFollower` | `EnvelopeFollower` | `EnvelopeFollower(float attackTime = 0.01f, float releaseTime = 0.1f)` | `YamaEngine/Input/InputActionMapReal.cs` | 857 |
| `Evaluate` | `InputTrigger` | `bool Evaluate(float value, float deltaTime, bool wasJustPressed)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 581 |
| `EvaluateCondition` | `InputMappingContext` | `bool EvaluateCondition()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 352 |
| `Factor` | `Scale` | `float Factor` | `YamaEngine/Input/InputActionMapReal.cs` | 716 |
| `FadeCurve` | `RumbleCurve` | `RumbleCurve FadeCurve` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1474 |
| `Fire` | `InputActionNames` | `const string Fire       = "Fire"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 43 |
| `FloatValue` | `InputEvent` | `float FloatValue` | `YamaEngine/Input/InputActionMapReal.cs` | 27 |
| `FormatBindingForDisplay` | `InputRebindingReal` | `static string FormatBindingForDisplay(string bindingPath)` | `YamaEngine/Input/InputRebindingReal.cs` | 731 |
| `GamepadAxis` | `KeyBinding` | `static KeyBinding GamepadAxis(InputAxis axis, InputAxisDirection dir = InputAxisDirection.Positive, float threshold = 0.15f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 177 |
| `GamepadButton` | `KeyBinding` | `static KeyBinding GamepadButton(InputKey button)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 166 |
| `GamepadDevice` | `GamepadDevice` | `GamepadDevice(int index)` | `YamaEngine/Input/InputSystemReal.cs` | 659 |
| `GamepadIndex` | `GamepadDevice` | `int GamepadIndex` | `YamaEngine/Input/InputSystemReal.cs` | 649 |
| `GameplayContext` | `InputSystem` | `InputContext GameplayContext` | `YamaEngine/Input/InputSystem.cs` | 217 |
| `Gesture` | `KeyBinding` | `static KeyBinding Gesture(TouchGestureType gestureType)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 190 |
| `GestureRecognizer` | `EnhancedInputSystem` | `TouchGestureRecognizer GestureRecognizer` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1648 |
| `GetAccelerometer` | `SensorDevice` | `Vector3 GetAccelerometer()` | `YamaEngine/Input/InputSystemReal.cs` | 1155 |
| `GetAction` | `InputActionMapReal` | `InputActionReal? GetAction(string name)` | `YamaEngine/Input/InputActionMapReal.cs` | 73 |
| `GetAction` | `InputContext` | `InputAction GetAction(string name)` | `YamaEngine/Input/InputSystem.cs` | 133 |
| `GetActionNames` | `InputActionMapReal` | `string[] GetActionNames()` | `YamaEngine/Input/InputActionMapReal.cs` | 203 |
| `GetActionNames` | `InputMappingContext` | `IEnumerable<string> GetActionNames()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 329 |
| `GetActionValue` | `EnhancedInputSystem` | `float GetActionValue(int playerIndex, string actionName)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1893 |
| `GetActionValue` | `PlayerInputComponent` | `float GetActionValue(string actionName)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1255 |
| `GetActionVector2` | `PlayerInputComponent` | `Vector2 GetActionVector2(string actionName)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1261 |
| `GetActiveContexts` | `PlayerInputComponent` | `IReadOnlyList<InputMappingContext> GetActiveContexts()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1059 |
| `GetAllActionNames` | `InputSystem` | `List<string> GetAllActionNames()` | `YamaEngine/Input/InputSystem.cs` | 404 |
| `GetAllBindingPaths` | `InputRebindingReal` | `string[] GetAllBindingPaths(string actionName)` | `YamaEngine/Input/InputRebindingReal.cs` | 675 |
| `GetAllContexts` | `InputSystem` | `List<InputContext> GetAllContexts()` | `YamaEngine/Input/InputSystem.cs` | 402 |
| `GetAllCustomBindings` | `InputRebindingReal` | `IReadOnlyDictionary<string, BindingRecord> GetAllCustomBindings()` | `YamaEngine/Input/InputRebindingReal.cs` | 689 |
| `GetAllPlayerInputs` | `EnhancedInputSystem` | `IReadOnlyDictionary<int, PlayerInputComponent> GetAllPlayerInputs()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1745 |
| `GetAllRegisteredContexts` | `PlayerInputComponent` | `IEnumerable<InputMappingContext> GetAllRegisteredContexts()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1062 |
| `GetAllSchemes` | `ControlScheme` | `static ControlScheme[] GetAllSchemes()` | `YamaEngine/Input/InputRebindingReal.cs` | 117 |
| `GetAllTouches` | `TouchDevice` | `TouchPoint[] GetAllTouches()` | `YamaEngine/Input/InputSystemReal.cs` | 983 |
| `GetAxis` | `InputSystem` | `float GetAxis(InputAxis axis)` | `YamaEngine/Input/InputSystem.cs` | 368 |
| `GetBindingPath` | `InputRebindingReal` | `string GetBindingPath(string actionName, string controlScheme = "")` | `YamaEngine/Input/InputRebindingReal.cs` | 654 |
| `GetBindingsForAction` | `InputMappingContext` | `List<KeyBinding>? GetBindingsForAction(string actionName)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 317 |
| `GetButtonState` | `GamepadDevice` | `ButtonState GetButtonState(GamepadButton button)` | `YamaEngine/Input/InputSystemReal.cs` | 756 |
| `GetButtonState` | `MouseDevice` | `ButtonState GetButtonState(MouseButtonReal button)` | `YamaEngine/Input/InputSystemReal.cs` | 525 |
| `GetCurrentProfile` | `InputSystem` | `InputMappingProfile GetCurrentProfile()` | `YamaEngine/Input/InputSystem.cs` | 436 |
| `GetDPad` | `GamepadDevice` | `Vector2 GetDPad()` | `YamaEngine/Input/InputSystemReal.cs` | 796 |
| `GetDelta` | `MouseDevice` | `Vector2 GetDelta()` | `YamaEngine/Input/InputSystemReal.cs` | 539 |
| `GetDeviceOrientation` | `SensorDevice` | `Vector3 GetDeviceOrientation()` | `YamaEngine/Input/InputSystemReal.cs` | 1183 |
| `GetDeviceRotation` | `SensorDevice` | `Quaternion GetDeviceRotation()` | `YamaEngine/Input/InputSystemReal.cs` | 1190 |
| `GetEvaluatedActionNames` | `PlayerInputComponent` | `IEnumerable<string> GetEvaluatedActionNames()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1287 |
| `GetGamepadButtonName` | `GamepadDevice` | `static string GetGamepadButtonName(GamepadButton button)` | `YamaEngine/Input/InputSystemReal.cs` | 807 |
| `GetGlobalContext` | `EnhancedInputSystem` | `InputMappingContext? GetGlobalContext(string name)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1760 |
| `GetGravity` | `SensorDevice` | `Vector3 GetGravity()` | `YamaEngine/Input/InputSystemReal.cs` | 1176 |
| `GetGyroscope` | `SensorDevice` | `Vector3 GetGyroscope()` | `YamaEngine/Input/InputSystemReal.cs` | 1162 |
| `GetIMEComposition` | `KeyboardDevice` | `string GetIMEComposition()` | `YamaEngine/Input/InputSystemReal.cs` | 339 |
| `GetKeyCode` | `KeyboardDevice` | `static int GetKeyCode(string keyName)` | `YamaEngine/Input/InputSystemReal.cs` | 363 |
| `GetKeyDisplayName` | `InputSystem` | `string GetKeyDisplayName(InputKey key)` | `YamaEngine/Input/InputSystem.cs` | 474 |
| `GetKeyName` | `KeyboardDevice` | `static string GetKeyName(int keyCode)` | `YamaEngine/Input/InputSystemReal.cs` | 369 |
| `GetKeyState` | `KeyboardDevice` | `KeyState GetKeyState(int keyCode)` | `YamaEngine/Input/InputSystemReal.cs` | 304 |
| `GetKnownDevices` | `InputDeviceHotplugDetector` | `IReadOnlyDictionary<string, (InputDeviceType type, string name, float lastSeen)> GetKnownDevices()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1397 |
| `GetLeftStick` | `GamepadDevice` | `Vector2 GetLeftStick()` | `YamaEngine/Input/InputSystemReal.cs` | 767 |
| `GetLeftTrigger` | `GamepadDevice` | `float GetLeftTrigger()` | `YamaEngine/Input/InputSystemReal.cs` | 773 |
| `GetLockState` | `MouseDevice` | `MouseLockState GetLockState()` | `YamaEngine/Input/InputSystemReal.cs` | 569 |
| `GetLookVector` | `InputSystem` | `Vector2 GetLookVector()` | `YamaEngine/Input/InputSystem.cs` | 384 |
| `GetMagnetometer` | `SensorDevice` | `Vector3 GetMagnetometer()` | `YamaEngine/Input/InputSystemReal.cs` | 1169 |
| `GetMovementVector` | `EnhancedInputSystem` | `Vector2 GetMovementVector(int playerIndex = 0)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1917 |
| `GetMovementVector` | `InputSystem` | `Vector2 GetMovementVector()` | `YamaEngine/Input/InputSystem.cs` | 373 |
| `GetOrCreatePlayerInput` | `EnhancedInputSystem` | `PlayerInputComponent GetOrCreatePlayerInput(int playerIndex, string? playerName = null)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1737 |
| `GetPlayerInput` | `EnhancedInputSystem` | `PlayerInputComponent? GetPlayerInput(int playerIndex)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1731 |
| `GetPosition` | `MouseDevice` | `Vector2 GetPosition()` | `YamaEngine/Input/InputSystemReal.cs` | 536 |
| `GetPressedKeys` | `KeyboardDevice` | `int[] GetPressedKeys()` | `YamaEngine/Input/InputSystemReal.cs` | 352 |
| `GetRebindUIData` | `InputRebindingReal` | `RebindUIData GetRebindUIData(string actionName)` | `YamaEngine/Input/InputRebindingReal.cs` | 695 |
| `GetRightStick` | `GamepadDevice` | `Vector2 GetRightStick()` | `YamaEngine/Input/InputSystemReal.cs` | 770 |
| `GetRightTrigger` | `GamepadDevice` | `float GetRightTrigger()` | `YamaEngine/Input/InputSystemReal.cs` | 776 |
| `GetRumbleController` | `EnhancedInputSystem` | `GamepadRumbleController GetRumbleController(string deviceId)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1783 |
| `GetSchemeBindings` | `InputRebindingReal` | `List<BindingRecord> GetSchemeBindings(string schemeName)` | `YamaEngine/Input/InputRebindingReal.cs` | 682 |
| `GetScrollDelta` | `MouseDevice` | `float GetScrollDelta()` | `YamaEngine/Input/InputSystemReal.cs` | 542 |
| `GetScrollDeltaXY` | `MouseDevice` | `Vector2 GetScrollDeltaXY()` | `YamaEngine/Input/InputSystemReal.cs` | 545 |
| `GetSensorData` | `SensorDevice` | `SensorData GetSensorData(SensorType type)` | `YamaEngine/Input/InputSystemReal.cs` | 1231 |
| `GetTextInput` | `KeyboardDevice` | `string GetTextInput()` | `YamaEngine/Input/InputSystemReal.cs` | 331 |
| `GetTouch` | `TouchDevice` | `TouchPoint GetTouch(int index)` | `YamaEngine/Input/InputSystemReal.cs` | 968 |
| `GetTouchById` | `TouchDevice` | `TouchPoint GetTouchById(int touchId)` | `YamaEngine/Input/InputSystemReal.cs` | 976 |
| `GlobalCondition` | `InputMappingContext` | `Func<bool>? GlobalCondition` | `YamaEngine/Input/EnhancedInputSystem.cs` | 254 |
| `HandleTouchBegan` | `TouchGestureRecognizer` | `void HandleTouchBegan(int id, Vector2 position, float currentTime)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 815 |
| `HandleTouchEnded` | `TouchGestureRecognizer` | `void HandleTouchEnded(int id, Vector2 position, float currentTime)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 836 |
| `HandleTouchMoved` | `TouchGestureRecognizer` | `void HandleTouchMoved(int id, Vector2 position, float currentTime)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 826 |
| `HandleTwoFingerEnd` | `TouchGestureRecognizer` | `void HandleTwoFingerEnd()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 905 |
| `HandleTwoFingerTouch` | `TouchGestureRecognizer` | `void HandleTwoFingerTouch(Vector2 pos0, Vector2 pos1, float currentTime)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 875 |
| `HasAction` | `InputActionMapReal` | `bool HasAction(string name)` | `YamaEngine/Input/InputActionMapReal.cs` | 115 |
| `HasValue` | `KeyBinding` | `bool HasValue` | `YamaEngine/Input/EnhancedInputSystem.cs` | 138 |
| `Hold` | `InputTrigger` | `static InputTrigger Hold(float holdTime = 0.2f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 534 |
| `HoldDuration` | `HoldInteraction` | `float HoldDuration` | `YamaEngine/Input/InputActionMapReal.cs` | 370 |
| `HoldTime` | `InputAction` | `float HoldTime` | `YamaEngine/Input/InputSystem.cs` | 56 |
| `HoldTime` | `InputActionReal` | `float HoldTime` | `YamaEngine/Input/InputSystemReal.cs` | 1326 |
| `HoldTimer` | `InputTrigger` | `float HoldTimer` | `YamaEngine/Input/EnhancedInputSystem.cs` | 560 |
| `HotplugDetector` | `EnhancedInputSystem` | `InputDeviceHotplugDetector HotplugDetector` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1645 |
| `IconName` | `ControlScheme` | `string IconName` | `YamaEngine/Input/InputRebindingReal.cs` | 55 |
| `Initialize` | `InputSystem` | `void Initialize()` | `YamaEngine/Input/InputSystem.cs` | 240 |
| `InjectDelayedInput` | `PlayerInputComponent` | `void InjectDelayedInput(float delaySeconds, Action action)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1092 |
| `InjectInput` | `PlayerInputComponent` | `void InjectInput(Action action)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1098 |
| `InputAction` | `InputAction` | `InputAction(string name, string category = "Default", string description = "")` | `YamaEngine/Input/InputSystem.cs` | 64 |
| `InputContext` | `InputContext` | `InputContext(string name, bool blocksInput = false)` | `YamaEngine/Input/InputSystem.cs` | 120 |
| `InputMappingContext` | `InputMappingContext` | `InputMappingContext(string name, int priority = 0, string? displayName = null)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 269 |
| `InputRebindingReal` | `InputRebindingReal` | `InputRebindingReal()` | `YamaEngine/Input/InputRebindingReal.cs` | 238 |
| `InputSystem` | `InputSystem` | `InputSystem()` | `YamaEngine/Input/InputSystem.cs` | 224 |
| `InputTextCharacter` | `KeyboardDevice` | `void InputTextCharacter(char c)` | `YamaEngine/Input/InputSystemReal.cs` | 236 |
| `Insert` | `ProcessorChain` | `void Insert(int index, IInputProcessorReal processor)` | `YamaEngine/Input/InputActionMapReal.cs` | 781 |
| `Instance` | `EnhancedInputSystem` | `static EnhancedInputSystem Instance` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1631 |
| `Interact` | `InputActionNames` | `const string Interact   = "Interact"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 41 |
| `Interaction` | `InputActionBindingReal` | `IInputInteraction? Interaction` | `YamaEngine/Input/InputActionMapReal.cs` | 249 |
| `InteractionParameters` | `InputActionBindingReal` | `Dictionary<string, float> InteractionParameters` | `YamaEngine/Input/InputActionMapReal.cs` | 255 |
| `Invalid` | `InputEvent` | `static InputEvent Invalid` | `YamaEngine/Input/InputActionMapReal.cs` | 33 |
| `Invalid` | `SensorData` | `static SensorData Invalid` | `YamaEngine/Input/InputSystemReal.cs` | 1068 |
| `Invert` | `InputModifier` | `static InputModifier Invert(bool invertX = true, bool invertY = false)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 404 |
| `IsActionActive` | `PlayerInputComponent` | `bool IsActionActive(string actionName)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1267 |
| `IsActionPressed` | `InputSystem` | `bool IsActionPressed(string contextName, string actionName)` | `YamaEngine/Input/InputSystem.cs` | 392 |
| `IsActive` | `InputContext` | `bool IsActive` | `YamaEngine/Input/InputSystem.cs` | 115 |
| `IsButtonHeld` | `GamepadDevice` | `bool IsButtonHeld(GamepadButton button)` | `YamaEngine/Input/InputSystemReal.cs` | 748 |
| `IsButtonHeld` | `MouseDevice` | `bool IsButtonHeld(MouseButtonReal button)` | `YamaEngine/Input/InputSystemReal.cs` | 517 |
| `IsButtonPressed` | `GamepadDevice` | `bool IsButtonPressed(GamepadButton button)` | `YamaEngine/Input/InputSystemReal.cs` | 732 |
| `IsButtonPressed` | `MouseDevice` | `bool IsButtonPressed(MouseButtonReal button)` | `YamaEngine/Input/InputSystemReal.cs` | 501 |
| `IsButtonReleased` | `GamepadDevice` | `bool IsButtonReleased(GamepadButton button)` | `YamaEngine/Input/InputSystemReal.cs` | 740 |
| `IsButtonReleased` | `MouseDevice` | `bool IsButtonReleased(MouseButtonReal button)` | `YamaEngine/Input/InputSystemReal.cs` | 509 |
| `IsConnected` | `InputDeviceReal` | `bool IsConnected` | `YamaEngine/Input/InputSystemReal.cs` | 128 |
| `IsDeviceCompatible` | `ControlScheme` | `bool IsDeviceCompatible(InputDeviceTypeReal deviceType)` | `YamaEngine/Input/InputRebindingReal.cs` | 58 |
| `IsDeviceTypeConnected` | `InputDeviceHotplugDetector` | `bool IsDeviceTypeConnected(InputDeviceType type)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1401 |
| `IsEnabled` | `InputActionMapReal` | `bool IsEnabled` | `YamaEngine/Input/InputActionMapReal.cs` | 49 |
| `IsInitialized` | `EnhancedInputSystem` | `bool IsInitialized` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1684 |
| `IsKeyCombo` | `KeyboardDevice` | `bool IsKeyCombo(int keyCode, bool requireShift = false,` | `YamaEngine/Input/InputSystemReal.cs` | 314 |
| `IsKeyDown` | `InputSystem` | `bool IsKeyDown(InputKey key)` | `YamaEngine/Input/InputSystem.cs` | 344 |
| `IsKeyDown` | `KeyboardDevice` | `bool IsKeyDown(int keyCode)` | `YamaEngine/Input/InputSystemReal.cs` | 276 |
| `IsKeyPressed` | `InputSystem` | `bool IsKeyPressed(InputKey key)` | `YamaEngine/Input/InputSystem.cs` | 349 |
| `IsKeyPressed` | `KeyboardDevice` | `bool IsKeyPressed(int keyCode)` | `YamaEngine/Input/InputSystemReal.cs` | 290 |
| `IsKeyReleased` | `InputSystem` | `bool IsKeyReleased(InputKey key)` | `YamaEngine/Input/InputSystem.cs` | 356 |
| `IsKeyReleased` | `KeyboardDevice` | `bool IsKeyReleased(int keyCode)` | `YamaEngine/Input/InputSystemReal.cs` | 297 |
| `IsKeyUp` | `KeyboardDevice` | `bool IsKeyUp(int keyCode)` | `YamaEngine/Input/InputSystemReal.cs` | 283 |
| `IsMouseCaptured` | `InputSystem` | `bool IsMouseCaptured` | `YamaEngine/Input/InputSystem.cs` | 213 |
| `IsPressed` | `InputAction` | `bool IsPressed` | `YamaEngine/Input/InputSystem.cs` | 53 |
| `IsPressed` | `InputActionReal` | `bool IsPressed` | `YamaEngine/Input/InputSystemReal.cs` | 1314 |
| `IsReleased` | `InputAction` | `bool IsReleased` | `YamaEngine/Input/InputSystem.cs` | 55 |
| `IsReleased` | `InputActionReal` | `bool IsReleased` | `YamaEngine/Input/InputSystemReal.cs` | 1317 |
| `IsRumbling` | `RumbleCurve` | `bool IsRumbling` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1477 |
| `IsSatisfiedBy` | `ControlScheme` | `bool IsSatisfiedBy(IEnumerable<InputDeviceTypeReal> availableDevices)` | `YamaEngine/Input/InputRebindingReal.cs` | 64 |
| `IsSensorEnabled` | `SensorDevice` | `bool IsSensorEnabled(SensorType type)` | `YamaEngine/Input/InputSystemReal.cs` | 1237 |
| `IsTimedOut` | `RebindUIData` | `bool IsTimedOut` | `YamaEngine/Input/InputRebindingReal.cs` | 190 |
| `IsTouching` | `TouchDevice` | `bool IsTouching` | `YamaEngine/Input/InputSystemReal.cs` | 995 |
| `IsValid` | `InputEvent` | `bool IsValid` | `YamaEngine/Input/InputActionMapReal.cs` | 31 |
| `IsValid` | `SensorData` | `bool IsValid` | `YamaEngine/Input/InputSystemReal.cs` | 1066 |
| `IsWaiting` | `RebindUIData` | `bool IsWaiting` | `YamaEngine/Input/InputRebindingReal.cs` | 181 |
| `Jump` | `InputActionNames` | `const string Jump       = "Jump"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 36 |
| `Key` | `KeyBinding` | `InputKey Key` | `YamaEngine/Input/EnhancedInputSystem.cs` | 96 |
| `Keyboard` | `KeyBinding` | `static KeyBinding Keyboard(InputKey key, params InputKey[] modifiers)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 143 |
| `KeyboardDevice` | `KeyboardDevice` | `KeyboardDevice()` | `YamaEngine/Input/InputSystemReal.cs` | 213 |
| `LastTapTime` | `InputTrigger` | `float LastTapTime` | `YamaEngine/Input/EnhancedInputSystem.cs` | 566 |
| `LastTriggerTime` | `InputTrigger` | `float LastTriggerTime` | `YamaEngine/Input/EnhancedInputSystem.cs` | 570 |
| `LastUpdateTick` | `InputDeviceReal` | `long LastUpdateTick` | `YamaEngine/Input/InputSystemReal.cs` | 129 |
| `LastUpdateTime` | `TouchPoint` | `long LastUpdateTime` | `YamaEngine/Input/InputSystemReal.cs` | 870 |
| `LeftMotor` | `GamepadRumbleController` | `float LeftMotor` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1449 |
| `LeftPressed` | `MouseDevice` | `bool LeftPressed` | `YamaEngine/Input/InputSystemReal.cs` | 572 |
| `LoadBindings` | `InputRebindingReal` | `bool LoadBindings(string filePath)` | `YamaEngine/Input/InputRebindingReal.cs` | 543 |
| `LoadFromPlayerPrefs` | `InputRebindingReal` | `void LoadFromPlayerPrefs(string prefix = "InputBindings_")` | `YamaEngine/Input/InputRebindingReal.cs` | 616 |
| `LoadPlayerPrefsFromFile` | `InputRebindingReal` | `static void LoadPlayerPrefsFromFile(string filePath)` | `YamaEngine/Input/InputRebindingReal.cs` | 992 |
| `LoadProfile` | `InputSystem` | `void LoadProfile(InputMappingProfile profile)` | `YamaEngine/Input/InputSystem.cs` | 413 |
| `LongPressMaxMovement` | `TouchGestureRecognizer` | `float LongPressMaxMovement` | `YamaEngine/Input/EnhancedInputSystem.cs` | 771 |
| `LongPressMinDuration` | `TouchGestureRecognizer` | `float LongPressMinDuration` | `YamaEngine/Input/EnhancedInputSystem.cs` | 768 |
| `Look` | `InputActionNames` | `const string Look       = "Look"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 35 |
| `Matches` | `InputActionBindingReal` | `bool Matches(in InputEvent evt)` | `YamaEngine/Input/InputActionMapReal.cs` | 301 |
| `MaxDuration` | `SlowTapInteraction` | `float MaxDuration` | `YamaEngine/Input/InputActionMapReal.cs` | 489 |
| `MaxKeyCount` | `KeyboardDevice` | `const int MaxKeyCount = 256` | `YamaEngine/Input/InputSystemReal.cs` | 147 |
| `MaxPlayers` | `EnhancedInputSystem` | `int MaxPlayers` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1663 |
| `MaxTapSpacing` | `MultiTapInteraction` | `float MaxTapSpacing` | `YamaEngine/Input/InputActionMapReal.cs` | 421 |
| `MaxTapTime` | `TapInteraction` | `float MaxTapTime` | `YamaEngine/Input/InputActionMapReal.cs` | 547 |
| `Melee` | `InputActionNames` | `const string Melee      = "Melee"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 47 |
| `Menu` | `InputActionNames` | `const string Menu       = "Menu"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 53 |
| `MiddlePressed` | `MouseDevice` | `bool MiddlePressed` | `YamaEngine/Input/InputSystemReal.cs` | 576 |
| `MinDuration` | `SlowTapInteraction` | `float MinDuration` | `YamaEngine/Input/InputActionMapReal.cs` | 483 |
| `ModifierKeys` | `KeyBinding` | `List<InputKey> ModifierKeys` | `YamaEngine/Input/EnhancedInputSystem.cs` | 108 |
| `Mouse` | `KeyBinding` | `static KeyBinding Mouse(InputKey button)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 155 |
| `MouseDelta` | `InputSystem` | `Vector2 MouseDelta` | `YamaEngine/Input/InputSystem.cs` | 206 |
| `MouseDevice` | `MouseDevice` | `MouseDevice()` | `YamaEngine/Input/InputSystemReal.cs` | 440 |
| `MouseInViewport` | `InputSystem` | `bool MouseInViewport` | `YamaEngine/Input/InputSystem.cs` | 212 |
| `MousePosition` | `InputSystem` | `Vector2 MousePosition` | `YamaEngine/Input/InputSystem.cs` | 205 |
| `MouseSensitivity` | `InputSystem` | `float MouseSensitivity = 0.002f` | `YamaEngine/Input/InputSystem.cs` | 210 |
| `MouseWheelDelta` | `InputSystem` | `Vector2 MouseWheelDelta` | `YamaEngine/Input/InputSystem.cs` | 207 |
| `Move` | `InputActionNames` | `const string Move       = "Move"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 34 |
| `MultiTap` | `InputTrigger` | `static InputTrigger MultiTap(int tapCount = 2, float tapInterval = 0.4f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 540 |
| `Name` | `ControlScheme` | `string Name` | `YamaEngine/Input/InputRebindingReal.cs` | 43 |
| `Name` | `InputAction` | `string Name` | `YamaEngine/Input/InputSystem.cs` | 48 |
| `Name` | `InputActionMapReal` | `string Name` | `YamaEngine/Input/InputActionMapReal.cs` | 43 |
| `Name` | `InputActionReal` | `string Name` | `YamaEngine/Input/InputSystemReal.cs` | 1292 |
| `Name` | `InputContext` | `string Name` | `YamaEngine/Input/InputSystem.cs` | 114 |
| `Name` | `InputDeviceReal` | `string Name` | `YamaEngine/Input/InputSystemReal.cs` | 126 |
| `Name` | `InputMappingContext` | `string Name` | `YamaEngine/Input/EnhancedInputSystem.cs` | 242 |
| `Name` | `InputMappingProfile` | `string Name` | `YamaEngine/Input/InputSystem.cs` | 189 |
| `Navigate` | `InputActionNames` | `const string Navigate   = "Navigate"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 50 |
| `Normalize` | `InputModifier` | `static InputModifier Normalize()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 422 |
| `Normalize` | `Normalize` | `Normalize(float min = 0.0f, float max = 1.0f, bool zeroCentered = false)` | `YamaEngine/Input/InputActionMapReal.cs` | 674 |
| `Offset` | `Add` | `float Offset` | `YamaEngine/Input/InputActionMapReal.cs` | 736 |
| `OnActionCanceled` | `PlayerInputComponent` | `event Action<string>? OnActionCanceled` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1008 |
| `OnActionCompleted` | `PlayerInputComponent` | `event Action<string>? OnActionCompleted` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1006 |
| `OnActionStarted` | `PlayerInputComponent` | `event Action<string>? OnActionStarted` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1004 |
| `OnActionTriggered` | `InputContext` | `event Action<InputAction> OnActionTriggered` | `YamaEngine/Input/InputSystem.cs` | 118 |
| `OnActionTriggered` | `PlayerInputComponent` | `event Action<string, float>? OnActionTriggered` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1002 |
| `OnActionValueChanged` | `PlayerInputComponent` | `event Action<string, float>? OnActionValueChanged` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1010 |
| `OnActionVector2Changed` | `PlayerInputComponent` | `event Action<string, Vector2>? OnActionVector2Changed` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1012 |
| `OnAxisChanged` | `InputAction` | `event Action<Vector2> OnAxisChanged` | `YamaEngine/Input/InputSystem.cs` | 62 |
| `OnBindingChanged` | `InputRebindingReal` | `event Action<string, string, string>? OnBindingChanged` | `YamaEngine/Input/InputRebindingReal.cs` | 232 |
| `OnBindingReset` | `InputRebindingReal` | `event Action<string>? OnBindingReset` | `YamaEngine/Input/InputRebindingReal.cs` | 235 |
| `OnButtonStateChanged` | `GamepadDevice` | `event Action<GamepadButton, ButtonState>? OnButtonStateChanged` | `YamaEngine/Input/InputSystemReal.cs` | 655 |
| `OnButtonStateChanged` | `MouseDevice` | `event Action<MouseButtonReal, ButtonState>? OnButtonStateChanged` | `YamaEngine/Input/InputSystemReal.cs` | 434 |
| `OnCanceled` | `InputActionReal` | `event Action<InputActionReal>? OnCanceled` | `YamaEngine/Input/InputSystemReal.cs` | 1311 |
| `OnDeviceConnected` | `EnhancedInputSystem` | `event Action<InputDeviceType, string, string>? OnDeviceConnected` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1679 |
| `OnDeviceConnected` | `InputDeviceHotplugDetector` | `event Action<InputDeviceType, string, string>? OnDeviceConnected` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1320 |
| `OnDeviceDisconnected` | `EnhancedInputSystem` | `event Action<InputDeviceType, string, string>? OnDeviceDisconnected` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1681 |
| `OnDeviceDisconnected` | `InputDeviceHotplugDetector` | `event Action<InputDeviceType, string, string>? OnDeviceDisconnected` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1322 |
| `OnDisabled` | `InputMappingContext` | `event Action<InputMappingContext>? OnDisabled` | `YamaEngine/Input/EnhancedInputSystem.cs` | 267 |
| `OnDoubleTap` | `TouchGestureRecognizer` | `event Action<Vector2>? OnDoubleTap` | `YamaEngine/Input/EnhancedInputSystem.cs` | 788 |
| `OnEnabled` | `InputMappingContext` | `event Action<InputMappingContext>? OnEnabled` | `YamaEngine/Input/EnhancedInputSystem.cs` | 265 |
| `OnEnabledStateChanged` | `InputActionMapReal` | `event Action<InputActionMapReal, bool>? OnEnabledStateChanged` | `YamaEngine/Input/InputActionMapReal.cs` | 55 |
| `OnHeld` | `InputAction` | `event Action<float> OnHeld` | `YamaEngine/Input/InputSystem.cs` | 61 |
| `OnInputEvent` | `InputRebindingReal` | `void OnInputEvent(in InputEvent evt)` | `YamaEngine/Input/InputRebindingReal.cs` | 300 |
| `OnKeyDown` | `KeyboardDevice` | `event Action<int>? OnKeyDown` | `YamaEngine/Input/InputSystemReal.cs` | 209 |
| `OnKeyPressed` | `InputSystem` | `event Action<InputKey> OnKeyPressed` | `YamaEngine/Input/InputSystem.cs` | 220 |
| `OnKeyReleased` | `InputSystem` | `event Action<InputKey> OnKeyReleased` | `YamaEngine/Input/InputSystem.cs` | 221 |
| `OnKeyUp` | `KeyboardDevice` | `event Action<int>? OnKeyUp` | `YamaEngine/Input/InputSystemReal.cs` | 211 |
| `OnLongPress` | `TouchGestureRecognizer` | `event Action<Vector2, float>? OnLongPress` | `YamaEngine/Input/EnhancedInputSystem.cs` | 790 |
| `OnLongPressEnded` | `TouchGestureRecognizer` | `event Action? OnLongPressEnded` | `YamaEngine/Input/EnhancedInputSystem.cs` | 792 |
| `OnMouseMoved` | `InputSystem` | `event Action<Vector2> OnMouseMoved` | `YamaEngine/Input/InputSystem.cs` | 222 |
| `OnMoved` | `MouseDevice` | `event Action<float, float>? OnMoved` | `YamaEngine/Input/InputSystemReal.cs` | 436 |
| `OnPerformed` | `InputActionReal` | `event Action<InputActionReal>? OnPerformed` | `YamaEngine/Input/InputSystemReal.cs` | 1310 |
| `OnPinch` | `TouchGestureRecognizer` | `event Action<float, Vector2>? OnPinch` | `YamaEngine/Input/EnhancedInputSystem.cs` | 794 |
| `OnPlayerRegistered` | `EnhancedInputSystem` | `event Action<int>? OnPlayerRegistered` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1675 |
| `OnPlayerUnregistered` | `EnhancedInputSystem` | `event Action<int>? OnPlayerUnregistered` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1677 |
| `OnPressed` | `InputAction` | `event Action OnPressed` | `YamaEngine/Input/InputSystem.cs` | 59 |
| `OnReleased` | `InputAction` | `event Action OnReleased` | `YamaEngine/Input/InputSystem.cs` | 60 |
| `OnRotate` | `TouchGestureRecognizer` | `event Action<float, Vector2>? OnRotate` | `YamaEngine/Input/EnhancedInputSystem.cs` | 796 |
| `OnScroll` | `MouseDevice` | `event Action<float, float>? OnScroll` | `YamaEngine/Input/InputSystemReal.cs` | 438 |
| `OnSensorUpdated` | `SensorDevice` | `event Action<SensorType, SensorData>? OnSensorUpdated` | `YamaEngine/Input/InputSystemReal.cs` | 1085 |
| `OnStarted` | `InputActionReal` | `event Action<InputActionReal>? OnStarted` | `YamaEngine/Input/InputSystemReal.cs` | 1309 |
| `OnStateChanged` | `InputRebindingReal` | `event Action<RebindState, string>? OnStateChanged` | `YamaEngine/Input/InputRebindingReal.cs` | 229 |
| `OnSwipe` | `TouchGestureRecognizer` | `event Action<TouchGestureType, Vector2, float>? OnSwipe` | `YamaEngine/Input/EnhancedInputSystem.cs` | 784 |
| `OnTap` | `TouchGestureRecognizer` | `event Action<Vector2>? OnTap` | `YamaEngine/Input/EnhancedInputSystem.cs` | 786 |
| `OnTextInput` | `KeyboardDevice` | `event Action<string>? OnTextInput` | `YamaEngine/Input/InputSystemReal.cs` | 207 |
| `OnTouchStateChanged` | `TouchDevice` | `event Action<int, TouchPhase, Vector2>? OnTouchStateChanged` | `YamaEngine/Input/InputSystemReal.cs` | 911 |
| `OnVibrationComplete` | `GamepadDevice` | `event Action? OnVibrationComplete` | `YamaEngine/Input/InputSystemReal.cs` | 657 |
| `OverrideDefaults` | `BindingRecord` | `bool OverrideDefaults` | `YamaEngine/Input/InputRebindingReal.cs` | 143 |
| `Parameters` | `InputModifier` | `Dictionary<string, float> Parameters` | `YamaEngine/Input/EnhancedInputSystem.cs` | 388 |
| `Parameters` | `InputTrigger` | `Dictionary<string, float> Parameters` | `YamaEngine/Input/EnhancedInputSystem.cs` | 521 |
| `Parameters` | `ProcessorConfig` | `Dictionary<string, float> Parameters` | `YamaEngine/Input/InputRebindingReal.cs` | 150 |
| `Parse` | `InputActionBindingReal` | `static InputActionBindingReal Parse(string path)` | `YamaEngine/Input/InputActionMapReal.cs` | 265 |
| `Path` | `InputActionBinding` | `string Path` | `YamaEngine/Input/InputSystemReal.cs` | 1265 |
| `Path` | `InputActionBindingReal` | `string Path` | `YamaEngine/Input/InputActionMapReal.cs` | 234 |
| `Path` | `KeyBinding` | `string? Path` | `YamaEngine/Input/EnhancedInputSystem.cs` | 120 |
| `Pause` | `InputActionNames` | `const string Pause      = "Pause"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 54 |
| `Phase` | `InputActionReal` | `InputActionPhase Phase` | `YamaEngine/Input/InputSystemReal.cs` | 1296 |
| `Phase` | `TouchPoint` | `TouchPhase Phase` | `YamaEngine/Input/InputSystemReal.cs` | 864 |
| `PinchMinScaleDelta` | `TouchGestureRecognizer` | `float PinchMinScaleDelta` | `YamaEngine/Input/EnhancedInputSystem.cs` | 777 |
| `PlayerIndex` | `PlayerInputComponent` | `int PlayerIndex` | `YamaEngine/Input/EnhancedInputSystem.cs` | 959 |
| `PlayerInputComponent` | `PlayerInputComponent` | `PlayerInputComponent(int playerIndex = 0, string? playerName = null)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1014 |
| `PlayerName` | `PlayerInputComponent` | `string PlayerName` | `YamaEngine/Input/EnhancedInputSystem.cs` | 962 |
| `PollInterval` | `InputDeviceHotplugDetector` | `float PollInterval` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1329 |
| `PopContext` | `PlayerInputComponent` | `void PopContext(InputMappingContext context)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1049 |
| `PopContext` | `PlayerInputComponent` | `void PopContext(string contextName)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1052 |
| `PopGlobalContextFromAll` | `EnhancedInputSystem` | `void PopGlobalContextFromAll(string contextName)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1774 |
| `Position` | `TouchPoint` | `Vector2 Position` | `YamaEngine/Input/InputSystemReal.cs` | 865 |
| `Press` | `InputTrigger` | `static InputTrigger Press()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 528 |
| `Priority` | `InputActionMapReal` | `int Priority` | `YamaEngine/Input/InputActionMapReal.cs` | 52 |
| `Priority` | `InputMappingContext` | `int Priority` | `YamaEngine/Input/EnhancedInputSystem.cs` | 248 |
| `Priority` | `KeyBinding` | `int Priority` | `YamaEngine/Input/EnhancedInputSystem.cs` | 111 |
| `Process` | `Add` | `float Process(float value)` | `YamaEngine/Input/InputActionMapReal.cs` | 743 |
| `Process` | `AxisDeadzone` | `float Process(float value)` | `YamaEngine/Input/InputActionMapReal.cs` | 655 |
| `Process` | `CurveProcessor` | `float Process(float value)` | `YamaEngine/Input/InputActionMapReal.cs` | 836 |
| `Process` | `EnvelopeFollower` | `float Process(float value)` | `YamaEngine/Input/InputActionMapReal.cs` | 863 |
| `Process` | `HoldInteraction` | `bool Process(ref float value, float holdTime, ref InputActionPhase phase)` | `YamaEngine/Input/InputActionMapReal.cs` | 376 |
| `Process` | `InputModifier` | `float Process(float value)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 433 |
| `Process` | `Invert` | `float Process(float value)` | `YamaEngine/Input/InputActionMapReal.cs` | 703 |
| `Process` | `MultiTapInteraction` | `bool Process(ref float value, float holdTime, ref InputActionPhase phase)` | `YamaEngine/Input/InputActionMapReal.cs` | 427 |
| `Process` | `Normalize` | `float Process(float value)` | `YamaEngine/Input/InputActionMapReal.cs` | 681 |
| `Process` | `ProcessorChain` | `float Process(float value)` | `YamaEngine/Input/InputActionMapReal.cs` | 802 |
| `Process` | `Scale` | `float Process(float value)` | `YamaEngine/Input/InputActionMapReal.cs` | 723 |
| `Process` | `SlowTapInteraction` | `bool Process(ref float value, float holdTime, ref InputActionPhase phase)` | `YamaEngine/Input/InputActionMapReal.cs` | 495 |
| `Process` | `StickDeadzone` | `float Process(float value)` | `YamaEngine/Input/InputActionMapReal.cs` | 616 |
| `Process` | `StickDeadzone` | `Vector2 Process(Vector2 value)` | `YamaEngine/Input/InputActionMapReal.cs` | 633 |
| `Process` | `TapInteraction` | `bool Process(ref float value, float holdTime, ref InputActionPhase phase)` | `YamaEngine/Input/InputActionMapReal.cs` | 553 |
| `ProcessDPad` | `GamepadAxisProcessor` | `Vector2 ProcessDPad(Vector2 rawValue)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1604 |
| `ProcessInput` | `InputActionReal` | `void ProcessInput(float inputValue, Vector2 vectorValue, bool boolValue, float deltaTime)` | `YamaEngine/Input/InputSystemReal.cs` | 1329 |
| `ProcessInputEvent` | `InputActionMapReal` | `void ProcessInputEvent(in InputEvent evt)` | `YamaEngine/Input/InputActionMapReal.cs` | 127 |
| `ProcessStick` | `GamepadAxisProcessor` | `Vector2 ProcessStick(Vector2 rawValue)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1571 |
| `ProcessTrigger` | `GamepadAxisProcessor` | `float ProcessTrigger(float rawValue)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1592 |
| `ProcessedValue` | `KeyBinding` | `float ProcessedValue` | `YamaEngine/Input/EnhancedInputSystem.cs` | 134 |
| `ProcessorChain` | `ProcessorChain` | `ProcessorChain()` | `YamaEngine/Input/InputActionMapReal.cs` | 764 |
| `ProcessorChain` | `ProcessorChain` | `ProcessorChain(params IInputProcessorReal[] processors)` | `YamaEngine/Input/InputActionMapReal.cs` | 769 |
| `ProcessorConfigs` | `BindingRecord` | `List<ProcessorConfig> ProcessorConfigs` | `YamaEngine/Input/InputRebindingReal.cs` | 140 |
| `Processors` | `InputActionBinding` | `List<IInputProcessorReal> Processors` | `YamaEngine/Input/InputSystemReal.cs` | 1268 |
| `Processors` | `InputActionBindingReal` | `List<IInputProcessorReal> Processors` | `YamaEngine/Input/InputActionMapReal.cs` | 243 |
| `Processors` | `ProcessorChain` | `IReadOnlyList<IInputProcessorReal> Processors` | `YamaEngine/Input/InputActionMapReal.cs` | 759 |
| `Pulse` | `InputTrigger` | `static InputTrigger Pulse(float interval = 0.1f, float initialDelay = 0.5f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 537 |
| `PulseTimer` | `InputTrigger` | `float PulseTimer` | `YamaEngine/Input/EnhancedInputSystem.cs` | 562 |
| `PushContext` | `PlayerInputComponent` | `void PushContext(InputMappingContext context)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1032 |
| `PushContext` | `PlayerInputComponent` | `void PushContext(string contextName)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1042 |
| `PushGlobalContextToAll` | `EnhancedInputSystem` | `void PushGlobalContextToAll(string contextName)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1766 |
| `QueryConnectedDevices` | `InputDeviceHotplugDetector` | `Func<List<(InputDeviceType type, string deviceId, string name)>>? QueryConnectedDevices` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1340 |
| `RawValue` | `KeyBinding` | `float RawValue` | `YamaEngine/Input/EnhancedInputSystem.cs` | 130 |
| `ReadValue` | `InputActionReal` | `float ReadValue()` | `YamaEngine/Input/InputSystemReal.cs` | 1362 |
| `ReadValueBool` | `InputActionReal` | `bool ReadValueBool()` | `YamaEngine/Input/InputSystemReal.cs` | 1374 |
| `ReadValueVector2` | `InputActionReal` | `Vector2 ReadValueVector2()` | `YamaEngine/Input/InputSystemReal.cs` | 1368 |
| `RebindTimeout` | `InputRebindingReal` | `float RebindTimeout` | `YamaEngine/Input/InputRebindingReal.cs` | 222 |
| `Redo` | `InputActionNames` | `const string Redo       = "Redo"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 64 |
| `RegisterAction` | `InputContext` | `InputAction RegisterAction(string name, string category = "Default", string description = "")` | `YamaEngine/Input/InputSystem.cs` | 126 |
| `RegisterActionMap` | `InputRebindingReal` | `void RegisterActionMap(InputActionMapReal actionMap)` | `YamaEngine/Input/InputRebindingReal.cs` | 248 |
| `RegisterContext` | `PlayerInputComponent` | `void RegisterContext(InputMappingContext context)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1023 |
| `RegisterGlobalContext` | `EnhancedInputSystem` | `void RegisterGlobalContext(InputMappingContext context)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1751 |
| `RegisterPlayer` | `EnhancedInputSystem` | `PlayerInputComponent RegisterPlayer(int playerIndex, string? playerName = null)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1705 |
| `Release` | `InputTrigger` | `static InputTrigger Release()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 531 |
| `Reload` | `InputActionNames` | `const string Reload     = "Reload"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 45 |
| `RemainingTime` | `GamepadRumbleController` | `float RemainingTime` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1455 |
| `RemainingTimeout` | `RebindUIData` | `float RemainingTimeout` | `YamaEngine/Input/InputRebindingReal.cs` | 187 |
| `Remove` | `ProcessorChain` | `bool Remove(IInputProcessorReal processor)` | `YamaEngine/Input/InputActionMapReal.cs` | 787 |
| `RemoveAction` | `InputActionMapReal` | `bool RemoveAction(string name)` | `YamaEngine/Input/InputActionMapReal.cs` | 67 |
| `RemoveAction` | `InputMappingContext` | `bool RemoveAction(string actionName)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 323 |
| `RequiredDevices` | `ControlScheme` | `List<InputDeviceTypeReal> RequiredDevices` | `YamaEngine/Input/InputRebindingReal.cs` | 49 |
| `Reset` | `EnhancedInputSystem` | `void Reset()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1932 |
| `Reset` | `EnvelopeFollower` | `void Reset()` | `YamaEngine/Input/InputActionMapReal.cs` | 878 |
| `Reset` | `HoldInteraction` | `void Reset()` | `YamaEngine/Input/InputActionMapReal.cs` | 397 |
| `Reset` | `InputActionReal` | `void Reset()` | `YamaEngine/Input/InputSystemReal.cs` | 1405 |
| `Reset` | `InputModifier` | `void Reset()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 485 |
| `Reset` | `InputTrigger` | `void Reset()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 706 |
| `Reset` | `MultiTapInteraction` | `void Reset()` | `YamaEngine/Input/InputActionMapReal.cs` | 459 |
| `Reset` | `PlayerInputComponent` | `void Reset()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1292 |
| `Reset` | `SlowTapInteraction` | `void Reset()` | `YamaEngine/Input/InputActionMapReal.cs` | 530 |
| `Reset` | `TapInteraction` | `void Reset()` | `YamaEngine/Input/InputActionMapReal.cs` | 588 |
| `Reset` | `TouchGestureRecognizer` | `void Reset()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 939 |
| `ResetAll` | `InputActionMapReal` | `void ResetAll()` | `YamaEngine/Input/InputActionMapReal.cs` | 196 |
| `ResetAll` | `MouseDevice` | `void ResetAll()` | `YamaEngine/Input/InputSystemReal.cs` | 606 |
| `ResetAllBindings` | `InputRebindingReal` | `void ResetAllBindings()` | `YamaEngine/Input/InputRebindingReal.cs` | 474 |
| `ResetAllKeys` | `KeyboardDevice` | `void ResetAllKeys()` | `YamaEngine/Input/InputSystemReal.cs` | 392 |
| `ResetToDefault` | `InputRebindingReal` | `void ResetToDefault(string actionName, string? controlScheme = null)` | `YamaEngine/Input/InputRebindingReal.cs` | 430 |
| `RightMotor` | `GamepadRumbleController` | `float RightMotor` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1452 |
| `RightPressed` | `MouseDevice` | `bool RightPressed` | `YamaEngine/Input/InputSystemReal.cs` | 574 |
| `RotateMinAngleDelta` | `TouchGestureRecognizer` | `float RotateMinAngleDelta` | `YamaEngine/Input/EnhancedInputSystem.cs` | 780 |
| `RumbleAll` | `EnhancedInputSystem` | `void RumbleAll((float low, float high, float duration) preset)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1791 |
| `SaveBindings` | `InputRebindingReal` | `void SaveBindings(string filePath)` | `YamaEngine/Input/InputRebindingReal.cs` | 515 |
| `SavePlayerPrefsToFile` | `InputRebindingReal` | `static void SavePlayerPrefsToFile(string filePath)` | `YamaEngine/Input/InputRebindingReal.cs` | 981 |
| `SaveToPlayerPrefs` | `InputRebindingReal` | `void SaveToPlayerPrefs(string prefix = "InputBindings_")` | `YamaEngine/Input/InputRebindingReal.cs` | 601 |
| `Scalar` | `InputModifier` | `static InputModifier Scalar(float factor)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 407 |
| `Scale` | `InputActionBinding` | `float Scale` | `YamaEngine/Input/InputSystemReal.cs` | 1269 |
| `Scale` | `InputActionBindingReal` | `float Scale` | `YamaEngine/Input/InputActionMapReal.cs` | 246 |
| `Scale` | `Scale` | `Scale(float factor = 1.0f)` | `YamaEngine/Input/InputActionMapReal.cs` | 718 |
| `Select` | `InputActionNames` | `const string Select     = "Select"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 61 |
| `SensorDevice` | `SensorDevice` | `SensorDevice()` | `YamaEngine/Input/InputSystemReal.cs` | 1087 |
| `SensorType` | `SensorData` | `SensorType SensorType` | `YamaEngine/Input/InputSystemReal.cs` | 1065 |
| `SetAxis` | `InputSystem` | `void SetAxis(InputAxis axis, float value)` | `YamaEngine/Input/InputSystem.cs` | 363 |
| `SetButton` | `GamepadDevice` | `void SetButton(GamepadButton button, bool pressed)` | `YamaEngine/Input/InputSystemReal.cs` | 668 |
| `SetButtonDown` | `MouseDevice` | `void SetButtonDown(MouseButtonReal button)` | `YamaEngine/Input/InputSystemReal.cs` | 485 |
| `SetButtonUp` | `MouseDevice` | `void SetButtonUp(MouseButtonReal button)` | `YamaEngine/Input/InputSystemReal.cs` | 493 |
| `SetCursorPosition` | `MouseDevice` | `void SetCursorPosition(float x, float y)` | `YamaEngine/Input/InputSystemReal.cs` | 548 |
| `SetEnabled` | `InputActionMapReal` | `void SetEnabled(bool enabled)` | `YamaEngine/Input/InputActionMapReal.cs` | 108 |
| `SetKeyDown` | `InputSystem` | `void SetKeyDown(InputKey key)` | `YamaEngine/Input/InputSystem.cs` | 331 |
| `SetKeyDown` | `KeyboardDevice` | `void SetKeyDown(int keyCode)` | `YamaEngine/Input/InputSystemReal.cs` | 222 |
| `SetKeyUp` | `InputSystem` | `void SetKeyUp(InputKey key)` | `YamaEngine/Input/InputSystem.cs` | 338 |
| `SetKeyUp` | `KeyboardDevice` | `void SetKeyUp(int keyCode)` | `YamaEngine/Input/InputSystemReal.cs` | 229 |
| `SetLeftStick` | `GamepadDevice` | `void SetLeftStick(float x, float y)` | `YamaEngine/Input/InputSystemReal.cs` | 676 |
| `SetLockState` | `MouseDevice` | `void SetLockState(MouseLockState state, float lockCenterX = 0, float lockCenterY = 0)` | `YamaEngine/Input/InputSystemReal.cs` | 555 |
| `SetPosition` | `MouseDevice` | `void SetPosition(float x, float y)` | `YamaEngine/Input/InputSystemReal.cs` | 449 |
| `SetRightStick` | `GamepadDevice` | `void SetRightStick(float x, float y)` | `YamaEngine/Input/InputSystemReal.cs` | 682 |
| `SetRumble` | `RumbleCurve` | `void SetRumble(float left, float right, float duration)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1480 |
| `SetRumble` | `RumbleCurve` | `void SetRumble((float low, float high, float duration) preset)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1489 |
| `SetScrollDelta` | `MouseDevice` | `void SetScrollDelta(float deltaX, float deltaY)` | `YamaEngine/Input/InputSystemReal.cs` | 476 |
| `SetSensorData` | `SensorDevice` | `void SetSensorData(SensorType type, Vector3 value, Vector3? value2 = null,` | `YamaEngine/Input/InputSystemReal.cs` | 1125 |
| `SetTrigger` | `PlayerInputComponent` | `void SetTrigger(string actionName, InputTrigger trigger)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1075 |
| `SetTriggers` | `GamepadDevice` | `void SetTriggers(float left, float right)` | `YamaEngine/Input/InputSystemReal.cs` | 689 |
| `SetVibration` | `GamepadDevice` | `void SetVibration(float lowFrequency, float highFrequency)` | `YamaEngine/Input/InputSystemReal.cs` | 779 |
| `SetViewportFocus` | `InputSystem` | `void SetViewportFocus(bool hasFocus)` | `YamaEngine/Input/InputSystem.cs` | 449 |
| `Shutdown` | `EnhancedInputSystem` | `void Shutdown()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1943 |
| `SlowTap` | `InputTrigger` | `static InputTrigger SlowTap(float minHoldTime = 0.5f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 549 |
| `Smoothing` | `InputModifier` | `static InputModifier Smoothing(float factor = 0.15f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 413 |
| `SourceType` | `KeyBinding` | `BindingSourceType SourceType` | `YamaEngine/Input/EnhancedInputSystem.cs` | 93 |
| `Sprint` | `InputActionNames` | `const string Sprint     = "Sprint"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 38 |
| `StartPosition` | `TouchPoint` | `readonly Vector2 StartPosition` | `YamaEngine/Input/InputSystemReal.cs` | 872 |
| `StartRebind` | `InputRebindingReal` | `void StartRebind(string actionName, string controlScheme = "KeyboardAndMouse")` | `YamaEngine/Input/InputRebindingReal.cs` | 271 |
| `State` | `InputRebindingReal` | `RebindState State` | `YamaEngine/Input/InputRebindingReal.cs` | 216 |
| `State` | `RebindUIData` | `RebindState State` | `YamaEngine/Input/InputRebindingReal.cs` | 184 |
| `StickCurveExponent` | `GamepadAxisProcessor` | `float StickCurveExponent` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1565 |
| `StickDeadzone` | `GamepadAxisProcessor` | `float StickDeadzone` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1553 |
| `StickDeadzone` | `StickDeadzone` | `StickDeadzone(float deadzone = 0.15f)` | `YamaEngine/Input/InputActionMapReal.cs` | 611 |
| `StickSensitivity` | `GamepadAxisProcessor` | `float StickSensitivity` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1556 |
| `StopAllRumble` | `EnhancedInputSystem` | `void StopAllRumble()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1798 |
| `StopRumble` | `RumbleCurve` | `void StopRumble()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1495 |
| `StopVibration` | `GamepadDevice` | `void StopVibration()` | `YamaEngine/Input/InputSystemReal.cs` | 789 |
| `SwipeMaxDuration` | `TouchGestureRecognizer` | `float SwipeMaxDuration` | `YamaEngine/Input/EnhancedInputSystem.cs` | 765 |
| `SwipeMinDistance` | `TouchGestureRecognizer` | `float SwipeMinDistance` | `YamaEngine/Input/EnhancedInputSystem.cs` | 762 |
| `Swizzle` | `InputModifier` | `static InputModifier Swizzle(string order)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 410 |
| `SwizzleOrder` | `InputModifier` | `string SwizzleOrder` | `YamaEngine/Input/EnhancedInputSystem.cs` | 394 |
| `SystemTime` | `EnhancedInputSystem` | `float SystemTime` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1687 |
| `Tap` | `InputTrigger` | `static InputTrigger Tap(float maxHoldTime = 0.3f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 546 |
| `TapCount` | `InputTrigger` | `int TapCount` | `YamaEngine/Input/EnhancedInputSystem.cs` | 564 |
| `TapCount` | `MultiTapInteraction` | `int TapCount` | `YamaEngine/Input/InputActionMapReal.cs` | 415 |
| `Threshold` | `InputTrigger` | `static InputTrigger Threshold(float threshold = 0.5f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 552 |
| `Throw` | `InputActionNames` | `const string Throw      = "Throw"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 46 |
| `Timestamp` | `InputEvent` | `long Timestamp` | `YamaEngine/Input/InputActionMapReal.cs` | 30 |
| `ToString` | `InputMappingContext` | `override string ToString()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 354 |
| `ToString` | `KeyBinding` | `override string ToString()` | `YamaEngine/Input/EnhancedInputSystem.cs` | 227 |
| `TouchDevice` | `TouchDevice` | `TouchDevice()` | `YamaEngine/Input/InputSystemReal.cs` | 913 |
| `TouchId` | `TouchPoint` | `int TouchId` | `YamaEngine/Input/InputSystemReal.cs` | 863 |
| `TouchPoint` | `TouchPoint` | `TouchPoint(int touchId, Vector2 position, float pressure = 0.5f, float radius = 1.0f)` | `YamaEngine/Input/InputSystemReal.cs` | 874 |
| `TriggerSensitivity` | `GamepadAxisProcessor` | `float TriggerSensitivity` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1562 |
| `TriggerThreshold` | `GamepadAxisProcessor` | `float TriggerThreshold` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1559 |
| `TryGetAction` | `InputActionMapReal` | `bool TryGetAction(string name, out InputActionReal? action)` | `YamaEngine/Input/InputActionMapReal.cs` | 79 |
| `TryGetAction` | `InputContext` | `bool TryGetAction(string name, out InputAction action)` | `YamaEngine/Input/InputSystem.cs` | 138 |
| `Type` | `ControlScheme` | `ControlSchemeType Type` | `YamaEngine/Input/InputRebindingReal.cs` | 46 |
| `Type` | `InputModifier` | `InputModifierType Type` | `YamaEngine/Input/EnhancedInputSystem.cs` | 385 |
| `Type` | `InputTrigger` | `InputTriggerType Type` | `YamaEngine/Input/EnhancedInputSystem.cs` | 518 |
| `TypeName` | `ProcessorConfig` | `string TypeName` | `YamaEngine/Input/InputRebindingReal.cs` | 149 |
| `UIContext` | `InputSystem` | `InputContext UIContext` | `YamaEngine/Input/InputSystem.cs` | 218 |
| `Undo` | `InputActionNames` | `const string Undo       = "Undo"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 63 |
| `UnregisterActionMap` | `InputRebindingReal` | `bool UnregisterActionMap(string name)` | `YamaEngine/Input/InputRebindingReal.cs` | 260 |
| `UnregisterContext` | `PlayerInputComponent` | `bool UnregisterContext(string contextName)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1029 |
| `UnregisterGlobalContext` | `EnhancedInputSystem` | `bool UnregisterGlobalContext(string name)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1757 |
| `UnregisterPlayer` | `EnhancedInputSystem` | `bool UnregisterPlayer(int playerIndex)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1720 |
| `Update` | `EnhancedInputSystem` | `void Update(float deltaTime)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1818 |
| `Update` | `GamepadDevice` | `override void Update()` | `YamaEngine/Input/InputSystemReal.cs` | 833 |
| `Update` | `InputDeviceHotplugDetector` | `void Update(float deltaTime)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1343 |
| `Update` | `InputDeviceReal` | `abstract void Update()` | `YamaEngine/Input/InputSystemReal.cs` | 133 |
| `Update` | `InputSystem` | `void Update(float deltaTime)` | `YamaEngine/Input/InputSystem.cs` | 311 |
| `Update` | `KeyboardDevice` | `override void Update()` | `YamaEngine/Input/InputSystemReal.cs` | 375 |
| `Update` | `MouseDevice` | `override void Update()` | `YamaEngine/Input/InputSystemReal.cs` | 579 |
| `Update` | `PlayerInputComponent` | `void Update(Func<KeyBinding, float> rawInputFunc, float deltaTime)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1107 |
| `Update` | `RumbleCurve` | `void Update(float deltaTime)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1505 |
| `Update` | `SensorDevice` | `override void Update()` | `YamaEngine/Input/InputSystemReal.cs` | 1242 |
| `Update` | `TouchDevice` | `override void Update()` | `YamaEngine/Input/InputSystemReal.cs` | 1033 |
| `Update` | `TouchGestureRecognizer` | `void Update(float deltaTime, float currentTime)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 912 |
| `Update` | `TouchPoint` | `void Update(Vector2 newPosition, TouchPhase newPhase, float pressure = 0.5f, float radius = 1.0f)` | `YamaEngine/Input/InputSystemReal.cs` | 887 |
| `UpdateIMEComposition` | `KeyboardDevice` | `void UpdateIMEComposition(string text)` | `YamaEngine/Input/InputSystemReal.cs` | 251 |
| `UpdateMousePosition` | `InputSystem` | `void UpdateMousePosition(float x, float y, float dx, float dy, int width, int height)` | `YamaEngine/Input/InputSystem.cs` | 455 |
| `UpdateMouseWheel` | `InputSystem` | `void UpdateMouseWheel(float delta)` | `YamaEngine/Input/InputSystem.cs` | 467 |
| `UpdateRebind` | `InputRebindingReal` | `void UpdateRebind(float deltaTime)` | `YamaEngine/Input/InputRebindingReal.cs` | 355 |
| `UpdateTouch` | `TouchDevice` | `void UpdateTouch(int touchId, Vector2 position, float pressure = 0.5f, float radius = 1.0f)` | `YamaEngine/Input/InputSystemReal.cs` | 932 |
| `Use` | `InputActionNames` | `const string Use        = "Use"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 42 |
| `Value` | `InputAction` | `float Value` | `YamaEngine/Input/InputSystem.cs` | 57 |
| `ValueType` | `InputActionReal` | `InputActionValueType ValueType` | `YamaEngine/Input/InputSystemReal.cs` | 1294 |
| `Vector2Value` | `InputEvent` | `Vector2 Vector2Value` | `YamaEngine/Input/InputActionMapReal.cs` | 28 |
| `WasActionJustPressed` | `EnhancedInputSystem` | `bool WasActionJustPressed(int playerIndex, string actionName)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1901 |
| `WasActionJustPressed` | `PlayerInputComponent` | `bool WasActionJustPressed(string actionName)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1273 |
| `WasActionJustReleased` | `EnhancedInputSystem` | `bool WasActionJustReleased(int playerIndex, string actionName)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1909 |
| `WasActionJustReleased` | `PlayerInputComponent` | `bool WasActionJustReleased(string actionName)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1280 |
| `WasPressed` | `InputAction` | `bool WasPressed` | `YamaEngine/Input/InputSystem.cs` | 54 |
| `WasPressed` | `InputTrigger` | `bool WasPressed` | `YamaEngine/Input/EnhancedInputSystem.cs` | 568 |
| `WasPressedThisFrame` | `InputActionReal` | `bool WasPressedThisFrame` | `YamaEngine/Input/InputSystemReal.cs` | 1320 |
| `WasReleasedThisFrame` | `InputActionReal` | `bool WasReleasedThisFrame` | `YamaEngine/Input/InputSystemReal.cs` | 1323 |
| `WeaponNext` | `InputActionNames` | `const string WeaponNext = "WeaponNext"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 57 |
| `WeaponPrev` | `InputActionNames` | `const string WeaponPrev = "WeaponPrev"` | `YamaEngine/Input/EnhancedInputSystem.cs` | 58 |
| `Weight` | `KeyBinding` | `float Weight` | `YamaEngine/Input/EnhancedInputSystem.cs` | 114 |
| `WheelSensitivity` | `InputSystem` | `float WheelSensitivity = 0.1f` | `YamaEngine/Input/InputSystem.cs` | 211 |
| `WindowHeight` | `InputSystem` | `int WindowHeight` | `YamaEngine/Input/InputSystem.cs` | 209 |
| `WindowWidth` | `InputSystem` | `int WindowWidth` | `YamaEngine/Input/InputSystem.cs` | 208 |
| `WithCondition` | `KeyBinding` | `KeyBinding WithCondition(Func<bool> condition)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 221 |
| `WithPriority` | `KeyBinding` | `KeyBinding WithPriority(int priority)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 200 |
| `WithScheme` | `KeyBinding` | `KeyBinding WithScheme(string scheme)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 214 |
| `WithWeight` | `KeyBinding` | `KeyBinding WithWeight(float weight)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 207 |
| `new` | `ControlScheme` | `static readonly ControlScheme KeyboardAndMouse = new()` | `YamaEngine/Input/InputRebindingReal.cs` | 71 |
| `new` | `ControlScheme` | `static readonly ControlScheme Gamepad = new()` | `YamaEngine/Input/InputRebindingReal.cs` | 80 |
| `new` | `ControlScheme` | `static readonly ControlScheme Touch = new()` | `YamaEngine/Input/InputRebindingReal.cs` | 89 |
| `new` | `ControlScheme` | `static readonly ControlScheme SwitchPro = new()` | `YamaEngine/Input/InputRebindingReal.cs` | 98 |
| `new` | `ControlScheme` | `static readonly ControlScheme DualSense = new()` | `YamaEngine/Input/InputRebindingReal.cs` | 107 |
| `new` | `InputAction` | `List<(InputKey key, InputKey[] modifiers)> KeyBindings = new()` | `YamaEngine/Input/InputSystem.cs` | 51 |
| `new` | `InputAction` | `List<(InputAxis axis, InputAxisDirection dir, float threshold)> AxisBindings = new()` | `YamaEngine/Input/InputSystem.cs` | 52 |
| `new` | `InputContext` | `readonly Dictionary<string, InputAction> Actions = new()` | `YamaEngine/Input/InputSystem.cs` | 117 |
| `new` | `InputMappingProfile` | `readonly Dictionary<string, List<(InputKey key, InputKey[] modifiers)>> KeyOverrides = new()` | `YamaEngine/Input/InputSystem.cs` | 191 |
| `new` | `InputMappingProfile` | `readonly Dictionary<string, List<(InputAxis axis, InputAxisDirection dir, float threshold)>> AxisOverrides = new()` | `YamaEngine/Input/InputSystem.cs` | 192 |
| `readonly` | `GamepadRumblePresets` | `static readonly (float low, float high, float duration) Light = (0.1f, 0.1f, 0.1f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1422 |
| `readonly` | `GamepadRumblePresets` | `static readonly (float low, float high, float duration) Medium = (0.3f, 0.3f, 0.2f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1425 |
| `readonly` | `GamepadRumblePresets` | `static readonly (float low, float high, float duration) Heavy = (0.6f, 0.8f, 0.3f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1428 |
| `readonly` | `GamepadRumblePresets` | `static readonly (float low, float high, float duration) Collision = (0.8f, 1.0f, 0.15f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1431 |
| `readonly` | `GamepadRumblePresets` | `static readonly (float low, float high, float duration) Gunshot = (0.2f, 0.5f, 0.1f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1434 |
| `readonly` | `GamepadRumblePresets` | `static readonly (float low, float high, float duration) Explosion = (1.0f, 1.0f, 0.5f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1437 |
| `readonly` | `GamepadRumblePresets` | `static readonly (float low, float high, float duration) Footstep = (0.05f, 0.02f, 0.05f)` | `YamaEngine/Input/EnhancedInputSystem.cs` | 1440 |
| `主数据` | `SensorData` | `Vector3 Value;           // 主数据` | `YamaEngine/Input/InputSystemReal.cs` | 1061 |
| `如磁场XYZ` | `SensorData` | `Vector3 Value2;          // 辅助数据（如磁场XYZ）` | `YamaEngine/Input/InputSystemReal.cs` | 1062 |
| `开始时间tick` | `TouchPoint` | `long StartTime;  // 开始时间tick` | `YamaEngine/Input/InputSystemReal.cs` | 869 |
| `时间戳` | `SensorData` | `long Timestamp;          // 时间戳` | `YamaEngine/Input/InputSystemReal.cs` | 1064 |
| `精度` | `SensorData` | `float Accuracy;          // 精度` | `YamaEngine/Input/InputSystemReal.cs` | 1063 |
| `触点半径` | `TouchPoint` | `float Radius;    // 触点半径` | `YamaEngine/Input/InputSystemReal.cs` | 868 |
