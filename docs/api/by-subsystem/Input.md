# API 参考 · Input

> 源码目录 `Input` 下 14 个 C# 文件、178 个类型声明、1448 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 14 |
| 类型声明 | 178 |
| 公开/受保护成员 | 1448 |
| 带 XML/行注释的类型 | 171 |
| 源码行数（含注释与空行） | 13124 |
| 涉及命名空间 | 2 |

---

## 本组命名空间

- `YamaEngine.Input.Enhanced` — 108 个类型
- `YamaEngine.Input` — 70 个类型

## 类型与成员

### 源文件 `YamaEngine/Input/EnhancedInputSystem.cs`

该文件 2035 行；下列 17 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Input.Enhanced.InputDeviceType = InputDeviceType`

#### `YamaEngine.Input.InputActionNames`

- 类别：`public static class`
- 声明位置：`YamaEngine/Input/EnhancedInputSystem.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 标准输入动作名称 — 引擎内置的常用动作 ID / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Move       = "Move"` | 34 |  |
| `const string Look       = "Look"` | 35 |  |
| `const string Jump       = "Jump"` | 36 |  |
| `const string Crouch     = "Crouch"` | 37 |  |
| `const string Sprint     = "Sprint"` | 38 |  |
| `const string Interact   = "Interact"` | 41 |  |
| `const string Use        = "Use"` | 42 |  |
| `const string Fire       = "Fire"` | 43 |  |
| `const string AltFire    = "AltFire"` | 44 |  |
| `const string Reload     = "Reload"` | 45 |  |
| `const string Throw      = "Throw"` | 46 |  |
| `const string Melee      = "Melee"` | 47 |  |
| `const string Navigate   = "Navigate"` | 50 |  |
| `const string Confirm    = "Confirm"` | 51 |  |
| `const string Cancel     = "Cancel"` | 52 |  |
| `const string Menu       = "Menu"` | 53 |  |
| `const string Pause      = "Pause"` | 54 |  |
| `const string WeaponNext = "WeaponNext"` | 57 |  |
| `const string WeaponPrev = "WeaponPrev"` | 58 |  |
| `const string Select     = "Select"` | 61 |  |
| `const string Delete     = "Delete"` | 62 |  |
| `const string Undo       = "Undo"` | 63 |  |
| `const string Redo       = "Redo"` | 64 |  |
| `const string Duplicate  = "Duplicate"` | 65 |  |

#### `YamaEngine.Input.BindingSourceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/EnhancedInputSystem.cs:75`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 键绑定源类型 — 绑定可以来自哪些输入设备 / /summary>

#### `YamaEngine.Input.KeyBinding`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/EnhancedInputSystem.cs:90`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 键绑定 — 将一个输入动作绑定到具体的物理控制 / 支持键盘按键、鼠标按键/轴、手柄轴/按钮、触摸手势

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BindingSourceType SourceType` | 93 | summary>绑定源类型</summary> |
| `InputKey Key` | 96 | summary>绑定的物理键 (键盘/鼠标/手柄)</summary> |
| `InputAxis Axis` | 99 | summary>绑定的轴 (手柄摇杆/扳机/鼠标轴)</summary> |
| `InputAxisDirection AxisDirection` | 102 | summary>轴方向</summary> |
| `float AxisThreshold` | 105 | summary>轴激活阈值 [0, 1]</summary> |
| `List<InputKey> ModifierKeys` | 108 | summary>需要按住的修饰键列表</summary> |
| `int Priority` | 111 | summary>绑定优先级 (同级绑定时选择优先级最高的)</summary> |
| `float Weight` | 114 | summary>绑定权重 (多绑定时用于值合并)</summary> |
| `string? ControlScheme` | 117 | summary>适用的控制方案 (null = 所有方案)</summary> |
| `string? Path` | 120 | summary>绑定路径 (序列化用, 如 "Keyboard/W", "Gamepad/LeftStick")</summary> |
| `bool Enabled` | 123 | summary>是否启用</summary> |
| `Func<bool>? Condition` | 126 | summary>条件评估委托 (返回 true 时此绑定才生效)</summary> |
| `float RawValue` | 130 |  |
| `float ProcessedValue` | 134 |  |
| `bool HasValue` | 138 |  |
| `static KeyBinding Keyboard(InputKey key, params InputKey[] modifiers)` | 143 | summary>创建键盘按键绑定</summary> |
| `static KeyBinding Mouse(InputKey button)` | 155 | summary>创建鼠标按键绑定</summary> |
| `static KeyBinding GamepadButton(InputKey button)` | 166 | summary>创建手柄按钮绑定</summary> |
| `static KeyBinding GamepadAxis(InputAxis axis, InputAxisDirection dir = InputAxisDirection.Positive, float threshold = 0.15f)` | 177 | summary>创建手柄轴绑定</summary> |
| `static KeyBinding Gesture(TouchGestureType gestureType)` | 190 | summary>创建触摸手势绑定</summary> |
| `KeyBinding WithPriority(int priority)` | 200 | summary>设置绑定优先级 (链式)</summary> |
| `KeyBinding WithWeight(float weight)` | 207 | summary>设置绑定权重 (链式)</summary> |
| `KeyBinding WithScheme(string scheme)` | 214 | summary>设置适用控制方案 (链式)</summary> |
| `KeyBinding WithCondition(Func<bool> condition)` | 221 | summary>设置条件 (链式)</summary> |
| `override string ToString()` | 227 |  |

#### `YamaEngine.Input.InputMappingContext`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/EnhancedInputSystem.cs:239`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 输入映射上下文 — UE6 概念的映射上下文 / 类似 UE 的 Input Mapping Context: 一组绑定按优先级叠加到玩家输入上

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 242 | summary>上下文名称</summary> |
| `string DisplayName` | 245 | summary>显示名称</summary> |
| `int Priority` | 248 | summary>优先级 (数值越小越优先，同动作冲突时优先级高的覆盖低的)</summary> |
| `bool Enabled` | 251 | summary>是否启用</summary> |
| `Func<bool>? GlobalCondition` | 254 | summary>上下文全局条件 (返回 false 时整个上下文不生效)</summary> |
| `Dictionary<string, List<KeyBinding>> ActionBindings` | 257 | summary>此上下文中的所有动作绑定</summary> |
| `string? ControlScheme` | 261 | summary>适用的控制方案 (null = 所有方案)</summary> |
| `event Action<InputMappingContext>? OnEnabled` | 265 | summary>上下文启用</summary> |
| `event Action<InputMappingContext>? OnDisabled` | 267 | summary>上下文禁用</summary> |
| `InputMappingContext(string name, int priority = 0, string? displayName = null)` | 269 |  |
| `InputMappingContext AddBinding(string actionName, KeyBinding binding)` | 277 | summary>添加动作绑定</summary> |
| `InputMappingContext BindKeyboard(string actionName, InputKey key, params InputKey[] modifiers)` | 286 | summary>添加键盘绑定</summary> |
| `InputMappingContext BindGamepadButton(string actionName, InputKey button)` | 292 | summary>添加手柄按钮绑定</summary> |
| `InputMappingContext BindGamepadAxis(string actionName, InputAxis axis,` | 298 | summary>添加手柄轴绑定</summary> |
| `InputMappingContext BindMouse(string actionName, InputKey button)` | 305 | summary>添加鼠标按钮绑定</summary> |
| `InputMappingContext BindGesture(string actionName, TouchGestureType gesture)` | 311 | summary>添加触摸手势绑定</summary> |
| `List<KeyBinding>? GetBindingsForAction(string actionName)` | 317 | summary>获取指定动作的所有绑定</summary> |
| `bool RemoveAction(string actionName)` | 323 | summary>移除指定动作的所有绑定</summary> |
| `void ClearBindings()` | 326 | summary>清除所有绑定</summary> |
| `IEnumerable<string> GetActionNames()` | 329 | summary>获取所有动作名称</summary> |
| `void Enable()` | 332 | summary>启用上下文</summary> |
| `void Disable()` | 342 | summary>禁用上下文</summary> |
| `bool EvaluateCondition()` | 352 | summary>评估上下文全局条件是否满足</summary> |
| `override string ToString()` | 354 |  |

#### `YamaEngine.Input.InputModifierType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/EnhancedInputSystem.cs:364`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 修改器类型 — 绑定级输入值修改器 / /summary>

#### `YamaEngine.Input.InputModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/EnhancedInputSystem.cs:382`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 输入修改器 (轻量版) — 对 KeyBinding 的原始值进行变换 / 与 Enhanced 命名空间中的 InputModifier 互补

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InputModifierType Type` | 385 | summary>修改器类型</summary> |
| `Dictionary<string, float> Parameters` | 388 | summary>参数字典 (各修改器类型使用不同参数)</summary> |
| `bool Enabled` | 391 | summary>是否启用</summary> |
| `string SwizzleOrder` | 394 | summary>Swizzle 顺序字符串 (如 "XY", "YX")</summary> |
| `Func<float, float>? CustomProcess` | 397 | summary>自定义处理委托</summary> |
| `static InputModifier DeadZone(float min = 0.1f, float max = 1.0f)` | 401 |  |
| `static InputModifier Invert(bool invertX = true, bool invertY = false)` | 404 |  |
| `static InputModifier Scalar(float factor)` | 407 |  |
| `static InputModifier Swizzle(string order)` | 410 |  |
| `static InputModifier Smoothing(float factor = 0.15f)` | 413 |  |
| `static InputModifier Clamp(float min = -1f, float max = 1f)` | 416 |  |
| `static InputModifier Curve(float exponent)` | 419 |  |
| `static InputModifier Normalize()` | 422 |  |
| `static InputModifier Custom(Func<float, float> process)` | 425 |  |
| `float Process(float value)` | 433 | summary>处理 float 值</summary> |
| `void Reset()` | 485 | summary>重置运行时状态</summary> |

#### `YamaEngine.Input.InputTriggerType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/EnhancedInputSystem.cs:498`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 触发器类型 / /summary>

#### `YamaEngine.Input.InputTrigger`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/EnhancedInputSystem.cs:515`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 输入触发器 (轻量版) — 决定动作值何时产生有效输出 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InputTriggerType Type` | 518 | summary>触发器类型</summary> |
| `Dictionary<string, float> Parameters` | 521 | summary>参数字典</summary> |
| `Func<float, float, bool, bool>? CustomEvaluate` | 524 | summary>自定义评估委托</summary> |
| `static InputTrigger Press()` | 528 |  |
| `static InputTrigger Release()` | 531 |  |
| `static InputTrigger Hold(float holdTime = 0.2f)` | 534 |  |
| `static InputTrigger Pulse(float interval = 0.1f, float initialDelay = 0.5f)` | 537 |  |
| `static InputTrigger MultiTap(int tapCount = 2, float tapInterval = 0.4f)` | 540 |  |
| `static InputTrigger DualAxis(float threshold = 0.15f)` | 543 |  |
| `static InputTrigger Tap(float maxHoldTime = 0.3f)` | 546 |  |
| `static InputTrigger SlowTap(float minHoldTime = 0.5f)` | 549 |  |
| `static InputTrigger Threshold(float threshold = 0.5f)` | 552 |  |
| `static InputTrigger Custom(Func<float, float, bool, bool> evaluate)` | 555 |  |
| `float HoldTimer` | 560 |  |
| `float PulseTimer` | 562 |  |
| `int TapCount` | 564 |  |
| `float LastTapTime` | 566 |  |
| `bool WasPressed` | 568 |  |
| `float LastTriggerTime` | 570 |  |
| `bool Evaluate(float value, float deltaTime, bool wasJustPressed)` | 581 | summary> |
| `void Reset()` | 706 | summary>重置触发器运行时状态</summary> |

#### `YamaEngine.Input.TouchGestureType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/EnhancedInputSystem.cs:725`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 触摸手势类型 / /summary>

#### `YamaEngine.Input.TouchGestureRecognizer`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/EnhancedInputSystem.cs:759`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 触摸手势识别器 — 基于多点触摸数据识别常见手势 / 支持滑动、捏合、旋转、长按、双击等

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SwipeMinDistance` | 762 | summary>滑动的最小距离 (像素)</summary> |
| `float SwipeMaxDuration` | 765 | summary>滑动的最大持续时间 (秒)</summary> |
| `float LongPressMinDuration` | 768 | summary>长按的最短持续时间 (秒)</summary> |
| `float LongPressMaxMovement` | 771 | summary>长按的最大移动距离 (像素)</summary> |
| `float DoubleTapMaxInterval` | 774 | summary>双击的最大间隔 (秒)</summary> |
| `float PinchMinScaleDelta` | 777 | summary>捏合的最小缩放变化量</summary> |
| `float RotateMinAngleDelta` | 780 | summary>旋转的最小角度变化 (弧度)</summary> |
| `event Action<TouchGestureType, Vector2, float>? OnSwipe` | 784 | summary>滑动事件 (方向, 速度)</summary> |
| `event Action<Vector2>? OnTap` | 786 | summary>点击事件 (位置)</summary> |
| `event Action<Vector2>? OnDoubleTap` | 788 | summary>双击事件 (位置)</summary> |
| `event Action<Vector2, float>? OnLongPress` | 790 | summary>长按事件 (位置, 持续时间)</summary> |
| `event Action? OnLongPressEnded` | 792 | summary>长按结束事件</summary> |
| `event Action<float, Vector2>? OnPinch` | 794 | summary>捏合事件 (缩放因子, 中心点)</summary> |
| `event Action<float, Vector2>? OnRotate` | 796 | summary>旋转事件 (角度变化, 中心点)</summary> |
| `void HandleTouchBegan(int id, Vector2 position, float currentTime)` | 815 | summary>处理触摸开始</summary> |
| `void HandleTouchMoved(int id, Vector2 position, float currentTime)` | 826 | summary>处理触摸移动</summary> |
| `void HandleTouchEnded(int id, Vector2 position, float currentTime)` | 836 | summary>处理触摸结束 — 检测点击/滑动/双击</summary> |
| `void HandleTwoFingerTouch(Vector2 pos0, Vector2 pos1, float currentTime)` | 875 | summary>处理双指触摸 (捏合/旋转)</summary> |
| `void HandleTwoFingerEnd()` | 905 | summary>双指触摸结束</summary> |
| `void Update(float deltaTime, float currentTime)` | 912 | summary>每帧更新 (检测长按)</summary> |
| `void EndLongPress()` | 922 | summary>通知长按结束</summary> |
| `void Reset()` | 939 | summary>重置识别器状态</summary> |

#### `YamaEngine.Input.PlayerInputComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/EnhancedInputSystem.cs:956`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：34
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 玩家输入组件 — 每个玩家/控制器独立拥有的输入状态 / 管理映射上下文的叠加、动作值的评估和事件分发

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PlayerIndex` | 959 | summary>玩家索引</summary> |
| `string PlayerName` | 962 | summary>玩家名称</summary> |
| `bool Enabled` | 965 | summary>是否启用</summary> |
| `string? ActiveControlScheme` | 989 | summary>控制方案名称 (null = 自动检测)</summary> |
| `float CurrentTime` | 998 | summary>当前游戏时间 (外部设置)</summary> |
| `event Action<string, float>? OnActionTriggered` | 1002 | summary>动作触发 (满足触发器条件)</summary> |
| `event Action<string>? OnActionStarted` | 1004 | summary>动作开始 (按下瞬间)</summary> |
| `event Action<string>? OnActionCompleted` | 1006 | summary>动作完成 (释放瞬间)</summary> |
| `event Action<string>? OnActionCanceled` | 1008 | summary>动作取消 (条件不满足)</summary> |
| `event Action<string, float>? OnActionValueChanged` | 1010 | summary>动作值变化</summary> |
| `event Action<string, Vector2>? OnActionVector2Changed` | 1012 | summary>Vector2 动作值变化</summary> |
| `PlayerInputComponent(int playerIndex = 0, string? playerName = null)` | 1014 |  |
| `void RegisterContext(InputMappingContext context)` | 1023 | summary>注册映射上下文到池中 (不激活)</summary> |
| `bool UnregisterContext(string contextName)` | 1029 | summary>取消注册映射上下文</summary> |
| `void PushContext(InputMappingContext context)` | 1032 | summary>激活映射上下文</summary> |
| `void PushContext(string contextName)` | 1042 | summary>通过名称激活映射上下文</summary> |
| `void PopContext(InputMappingContext context)` | 1049 | summary>停用映射上下文</summary> |
| `void PopContext(string contextName)` | 1052 | summary>通过名称停用映射上下文</summary> |
| `IReadOnlyList<InputMappingContext> GetActiveContexts()` | 1059 | summary>获取所有激活的上下文</summary> |
| `IEnumerable<InputMappingContext> GetAllRegisteredContexts()` | 1062 | summary>获取上下文池中所有上下文</summary> |
| `void AddModifier(string actionName, InputModifier modifier)` | 1067 | summary>为动作添加修改器</summary> |
| `void SetTrigger(string actionName, InputTrigger trigger)` | 1075 | summary>设置动作触发器</summary> |
| `void ClearModifiers(string actionName)` | 1081 | summary>移除动作的所有修改器</summary> |
| `void EnqueuePreprocess(Action action)` | 1086 | summary>向预处理队列添加操作 (在下一帧 Update 之前执行)</summary> |
| `void InjectDelayedInput(float delaySeconds, Action action)` | 1092 | summary>注入延迟虚拟输入 (在指定时间后执行)</summary> |
| `void InjectInput(Action action)` | 1098 | summary>立即注入虚拟输入</summary> |
| `void Update(Func<KeyBinding, float> rawInputFunc, float deltaTime)` | 1107 | summary> |
| `float GetActionValue(string actionName)` | 1255 | summary>获取动作当前 float 值</summary> |
| `Vector2 GetActionVector2(string actionName)` | 1261 | summary>获取动作当前 Vector2 值</summary> |
| `bool IsActionActive(string actionName)` | 1267 | summary>动作是否正在激活 (值 > 0.1)</summary> |
| `bool WasActionJustPressed(string actionName)` | 1273 | summary>动作是否在本帧刚按下</summary> |
| `bool WasActionJustReleased(string actionName)` | 1280 | summary>动作是否在本帧刚释放</summary> |
| `IEnumerable<string> GetEvaluatedActionNames()` | 1287 | summary>获取所有已评估的动作名称</summary> |
| `void Reset()` | 1292 | summary>重置所有动作值和触发器状态</summary> |

#### `YamaEngine.Input.InputDeviceHotplugDetector`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/EnhancedInputSystem.cs:1317`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 设备热插拔检测器 — 自动检测输入设备的连接/断开 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<InputDeviceType, string, string>? OnDeviceConnected` | 1320 | summary>设备连接事件 (设备类型, 设备ID, 设备名称)</summary> |
| `event Action<InputDeviceType, string, string>? OnDeviceDisconnected` | 1322 | summary>设备断开事件</summary> |
| `float PollInterval` | 1329 | summary>轮询间隔 (秒)</summary> |
| `float DeviceTimeout` | 1332 | summary>设备超时时间 (秒) — 超过此时间未检测到视为断开</summary> |
| `Func<List<(InputDeviceType type, string deviceId, string name)>>? QueryConnectedDevices` | 1340 | summary>注册外部设备查询回调</summary> |
| `void Update(float deltaTime)` | 1343 | summary>每帧更新</summary> |
| `IReadOnlyDictionary<string, (InputDeviceType type, string name, float lastSeen)> GetKnownDevices()` | 1397 | summary>获取所有已知设备</summary> |
| `bool IsDeviceTypeConnected(InputDeviceType type)` | 1401 | summary>检查指定设备类型是否有设备连接</summary> |

#### `YamaEngine.Input.GamepadRumblePresets`

- 类别：`public static class`
- 声明位置：`YamaEngine/Input/EnhancedInputSystem.cs:1419`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 手柄震动预设 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly (float low, float high, float duration) Light = (0.1f, 0.1f, 0.1f)` | 1422 | summary>轻触反馈</summary> |
| `static readonly (float low, float high, float duration) Medium = (0.3f, 0.3f, 0.2f)` | 1425 | summary>中等反馈</summary> |
| `static readonly (float low, float high, float duration) Heavy = (0.6f, 0.8f, 0.3f)` | 1428 | summary>强力反馈</summary> |
| `static readonly (float low, float high, float duration) Collision = (0.8f, 1.0f, 0.15f)` | 1431 | summary>碰撞反馈</summary> |
| `static readonly (float low, float high, float duration) Gunshot = (0.2f, 0.5f, 0.1f)` | 1434 | summary>射击反馈</summary> |
| `static readonly (float low, float high, float duration) Explosion = (1.0f, 1.0f, 0.5f)` | 1437 | summary>爆炸反馈</summary> |
| `static readonly (float low, float high, float duration) Footstep = (0.05f, 0.02f, 0.05f)` | 1440 | summary> footsteps 反馈</summary> |

#### `YamaEngine.Input.GamepadRumbleController`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/EnhancedInputSystem.cs:1446`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 手柄震动控制器 — 管理手柄马达的震动强度和持续时间 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float LeftMotor` | 1449 | summary>当前左马达强度 [0, 1]</summary> |
| `float RightMotor` | 1452 | summary>当前右马达强度 [0, 1]</summary> |
| `float RemainingTime` | 1455 | summary>剩余震动时间 (秒)</summary> |

#### `YamaEngine.Input.RumbleCurve`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/EnhancedInputSystem.cs:1465`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>震动曲线类型</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RumbleCurve FadeCurve` | 1474 | summary>震动衰减曲线</summary> |
| `bool IsRumbling` | 1477 | summary>是否正在震动</summary> |
| `void SetRumble(float left, float right, float duration)` | 1480 | summary>触发震动</summary> |
| `void SetRumble((float low, float high, float duration) preset)` | 1489 | summary>使用预设触发震动</summary> |
| `void StopRumble()` | 1495 | summary>停止震动</summary> |
| `void Update(float deltaTime)` | 1505 | summary>每帧更新震动强度</summary> |

#### `YamaEngine.Input.GamepadAxisProcessor`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/EnhancedInputSystem.cs:1550`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 手柄轴处理器 — 对摇杆和扳机值进行死区、灵敏度、曲线处理 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float StickDeadzone` | 1553 | summary>摇杆死区半径 (低于此值归零)</summary> |
| `float StickSensitivity` | 1556 | summary>摇杆灵敏度倍率</summary> |
| `float TriggerThreshold` | 1559 | summary>扳机激活阈值 [0, 1]</summary> |
| `float TriggerSensitivity` | 1562 | summary>扳机灵敏度倍率</summary> |
| `float StickCurveExponent` | 1565 | summary>摇杆响应曲线指数 (1=线性, >1=加速)</summary> |
| `bool ApplyTriggerCurve` | 1568 | summary>是否对扳机应用曲线</summary> |
| `Vector2 ProcessStick(Vector2 rawValue)` | 1571 | summary>处理摇杆值 (带死区和灵敏度)</summary> |
| `float ProcessTrigger(float rawValue)` | 1592 | summary>处理扳机值</summary> |
| `Vector2 ProcessDPad(Vector2 rawValue)` | 1604 | summary>处理 DPad 值</summary> |

#### `YamaEngine.Input.EnhancedInputSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/EnhancedInputSystem.cs:1626`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：37
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / UE6 级增强输入系统 — yama引擎的核心输入管理器 / 集成并协调以下子系统:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static EnhancedInputSystem Instance` | 1631 | summary>全局单例</summary> |
| `InputSystem BaseInput` | 1642 | summary>基础输入系统引用</summary> |
| `InputDeviceHotplugDetector HotplugDetector` | 1645 | summary>设备热插拔检测器</summary> |
| `TouchGestureRecognizer GestureRecognizer` | 1648 | summary>触摸手势识别器</summary> |
| `GamepadAxisProcessor AxisProcessor` | 1651 | summary>手柄轴处理器</summary> |
| `int MaxPlayers` | 1663 | summary>最大支持玩家数</summary> |
| `event Action<int>? OnPlayerRegistered` | 1675 | summary>玩家注册</summary> |
| `event Action<int>? OnPlayerUnregistered` | 1677 | summary>玩家注销</summary> |
| `event Action<InputDeviceType, string, string>? OnDeviceConnected` | 1679 | summary>设备连接</summary> |
| `event Action<InputDeviceType, string, string>? OnDeviceDisconnected` | 1681 | summary>设备断开</summary> |
| `bool IsInitialized` | 1684 | summary>是否已初始化</summary> |
| `float SystemTime` | 1687 | summary>系统时间 (秒)</summary> |
| `EnhancedInputSystem()` | 1689 |  |
| `PlayerInputComponent RegisterPlayer(int playerIndex, string? playerName = null)` | 1705 | summary>注册玩家输入组件</summary> |
| `bool UnregisterPlayer(int playerIndex)` | 1720 | summary>注销玩家</summary> |
| `PlayerInputComponent? GetPlayerInput(int playerIndex)` | 1731 | summary>获取玩家输入组件</summary> |
| `PlayerInputComponent GetOrCreatePlayerInput(int playerIndex, string? playerName = null)` | 1737 | summary>获取或创建玩家输入组件</summary> |
| `IReadOnlyDictionary<int, PlayerInputComponent> GetAllPlayerInputs()` | 1745 | summary>获取所有玩家输入组件</summary> |
| `void RegisterGlobalContext(InputMappingContext context)` | 1751 | summary>注册全局映射上下文</summary> |
| `bool UnregisterGlobalContext(string name)` | 1757 | summary>取消注册全局映射上下文</summary> |
| `InputMappingContext? GetGlobalContext(string name)` | 1760 | summary>获取全局映射上下文</summary> |
| `void PushGlobalContextToAll(string contextName)` | 1766 | summary>将全局上下文推入所有玩家</summary> |
| `void PopGlobalContextFromAll(string contextName)` | 1774 | summary>从所有玩家弹出全局上下文</summary> |
| `GamepadRumbleController GetRumbleController(string deviceId)` | 1783 | summary>获取指定手柄的震动控制器</summary> |
| `void RumbleAll((float low, float high, float duration) preset)` | 1791 | summary>对所有手柄触发震动</summary> |
| `void StopAllRumble()` | 1798 | summary>停止所有手柄震动</summary> |
| `void EnqueueSystemInput(Action action)` | 1807 | summary>注入系统级虚拟输入 (在所有玩家更新前执行)</summary> |
| `void Update(float deltaTime)` | 1818 | summary> |
| `float GetActionValue(int playerIndex, string actionName)` | 1893 | summary>获取指定玩家的动作值</summary> |
| `bool WasActionJustPressed(int playerIndex, string actionName)` | 1901 | summary>获取指定玩家动作是否刚按下</summary> |
| `bool WasActionJustReleased(int playerIndex, string actionName)` | 1909 | summary>获取指定玩家动作是否刚释放</summary> |
| `Vector2 GetMovementVector(int playerIndex = 0)` | 1917 | summary>获取移动向量 (组合 Forward/Back/Left/Right)</summary> |
| `void Reset()` | 1932 | summary>重置整个系统</summary> |
| `void Shutdown()` | 1943 | summary>销毁系统</summary> |
| `static InputMappingContext CreateGameplayContext()` | 1956 | summary>创建默认游戏玩法映射上下文</summary> |
| `static InputMappingContext CreateUIContext()` | 1994 | summary>创建 UI 映射上下文</summary> |
| `static InputMappingContext CreateEditorContext()` | 2016 | summary>创建编辑器映射上下文</summary> |

### 源文件 `YamaEngine/Input/InputActionAssetSerialization.cs`

该文件 614 行；下列 9 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `System.Text.Json`, `System.Text.Json.Serialization`

#### `YamaEngine.Input.Enhanced.InputActionAssetSerialization`

- 类别：`public static class`
- 声明位置：`YamaEngine/Input/InputActionAssetSerialization.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入动作资产序列化器 / 负责 InputActionAsset 的 JSON 序列化/反序列化、版本迁移、导入导出、热重载

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int CurrentVersion = 2` | 19 | summary>当前序列化格式版本</summary> |
| `static string SerializeToJson(InputActionAsset asset)` | 38 | summary> |
| `static void SerializeToFile(InputActionAsset asset, string filePath)` | 49 | summary> |
| `static byte[] SerializeToBinary(InputActionAsset asset)` | 58 | summary> |
| `static InputActionAsset DeserializeFromJson(string json)` | 71 | summary> |
| `static InputActionAsset DeserializeFromFile(string filePath)` | 87 | summary> |
| `static InputActionAsset DeserializeFromBinary(byte[] data)` | 96 | summary> |
| `static InputActionAssetDTO MigrateVersion(InputActionAssetDTO dto)` | 109 | summary> |
| `static InputActionAsset HotReload(InputActionAsset oldAsset, string jsonFilePath)` | 386 | summary> |
| `static InputActionAsset HotReloadFromJson(InputActionAsset oldAsset, string newJson)` | 398 | summary> |

#### `YamaEngine.Input.Enhanced.HotReloadWatcher`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionAssetSerialization.cs:417`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 热重载管理器 —— 监控文件变化并自动重载 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<InputActionAsset>? OnHotReloaded` | 427 | summary>热重载完成事件</summary> |
| `HotReloadWatcher(InputActionAsset asset, string filePath)` | 429 |  |
| `void Update(float deltaTime)` | 437 | summary>更新 (检测文件变化)</summary> |
| `static void Export(InputActionAsset asset, string filePath)` | 477 | summary> |
| `static InputActionAsset Import(string filePath)` | 485 | summary> |
| `static void ExportOverrides(InputActionAsset asset, string filePath)` | 493 | summary> |
| `static void ImportOverrides(InputActionAsset asset, string filePath)` | 503 | summary> |

#### `YamaEngine.Input.Enhanced.InputActionAssetDTO`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionAssetSerialization.cs:536`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>资产 DTO</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 538 |  |
| `int Version` | 539 |  |

#### `YamaEngine.Input.Enhanced.InputActionMapDTO`

- 类别：`internal class`
- 声明位置：`YamaEngine/Input/InputActionAssetSerialization.cs:549`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>映射表 DTO</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 551 |  |
| `string DisplayName` | 552 |  |
| `string Description` | 553 |  |
| `int Priority` | 554 |  |
| `bool Enabled` | 555 |  |
| `string? ControlScheme` | 556 |  |
| `List<EnhancedInputActionDTO> Actions` | 557 |  |

#### `YamaEngine.Input.Enhanced.EnhancedInputActionDTO`

- 类别：`internal class`
- 声明位置：`YamaEngine/Input/InputActionAssetSerialization.cs:561`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>动作 DTO</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 563 |  |
| `InputActionType ExpectedControlType` | 564 |  |
| `string Description` | 565 |  |
| `bool Enabled` | 566 |  |
| `List<InputBindingDTO> Bindings` | 567 |  |
| `List<InputBindingCompositeDTO> Composites` | 568 |  |

#### `YamaEngine.Input.Enhanced.InputBindingDTO`

- 类别：`internal class`
- 声明位置：`YamaEngine/Input/InputActionAssetSerialization.cs:572`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>绑定 DTO</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 574 |  |
| `string Path` | 575 |  |
| `InputBindingType BindingType` | 576 |  |
| `string? CompositeName` | 577 |  |
| `string? CompositePart` | 578 |  |
| `string? Groups` | 579 |  |
| `bool Enabled` | 580 |  |
| `float Weight` | 581 |  |

#### `YamaEngine.Input.Enhanced.InputBindingCompositeDTO`

- 类别：`internal class`
- 声明位置：`YamaEngine/Input/InputActionAssetSerialization.cs:585`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>组合绑定 DTO</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 587 |  |
| `string TypeName` | 588 |  |
| `InputActionType ValueType` | 589 |  |

#### `YamaEngine.Input.Enhanced.ControlSchemeDTO`

- 类别：`internal class`
- 声明位置：`YamaEngine/Input/InputActionAssetSerialization.cs:593`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>控制方案 DTO</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 595 |  |
| `string DisplayName` | 596 |  |
| `string Description` | 597 |  |
| `bool IsDefault` | 598 |  |
| `List<string> RequiredDeviceTypes` | 599 |  |
| `List<BindingOverrideDTO> BindingOverrides` | 600 |  |

#### `YamaEngine.Input.Enhanced.BindingOverrideDTO`

- 类别：`internal class`
- 声明位置：`YamaEngine/Input/InputActionAssetSerialization.cs:604`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>绑定覆盖 DTO</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ActionMap` | 606 |  |
| `string Action` | 607 |  |
| `string OriginalBinding` | 608 |  |
| `string OverrideBinding` | 609 |  |
| `string? ControlScheme` | 610 |  |

### 源文件 `YamaEngine/Input/InputActionMapReal.cs`

该文件 889 行；下列 18 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Text`, `System.Text.RegularExpressions`

#### `YamaEngine.Input.InputEvent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>输入事件数据</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InputDeviceTypeReal DeviceType` | 24 |  |
| `int DeviceId` | 25 |  |
| `string ControlPath` | 26 |  |
| `float FloatValue` | 27 |  |
| `Vector2 Vector2Value` | 28 |  |
| `bool BoolValue` | 29 |  |
| `long Timestamp` | 30 |  |
| `bool IsValid` | 31 |  |
| `static InputEvent Invalid` | 33 |  |

#### `YamaEngine.Input.InputActionMapReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 输入动作映射 - 管理一组相关的输入动作 / 支持启用/禁用、优先级、事件分发

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 43 | summary>映射名称</summary> |
| `Dictionary<string, InputActionReal> Actions` | 46 | summary>动作列表</summary> |
| `bool IsEnabled` | 49 | summary>是否启用</summary> |
| `int Priority` | 52 | summary>优先级（数值越大优先级越高）</summary> |
| `event Action<InputActionMapReal, bool>? OnEnabledStateChanged` | 55 | summary>映射启用状态变化事件</summary> |
| `void AddAction(InputActionReal action)` | 58 | summary>添加动作到映射</summary> |
| `bool RemoveAction(string name)` | 67 | summary>移除动作</summary> |
| `InputActionReal? GetAction(string name)` | 73 | summary>获取动作</summary> |
| `bool TryGetAction(string name, out InputActionReal? action)` | 79 | summary>尝试获取动作</summary> |
| `void Enable()` | 85 | summary>启用映射</summary> |
| `void Disable()` | 95 | summary>禁用映射</summary> |
| `void SetEnabled(bool enabled)` | 108 | summary>设置启用状态</summary> |
| `bool HasAction(string name)` | 115 | summary>检查是否包含动作</summary> |
| `int ActionCount` | 121 | summary>获取动作数量</summary> |
| `void ProcessInputEvent(in InputEvent evt)` | 127 | summary> |
| `void ResetAll()` | 199 | summary>重置所有动作</summary> |
| `string[] GetActionNames()` | 206 | summary>获取所有动作名称</summary> |

#### `YamaEngine.Input.CompositeBindingType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:221`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>复合绑定类型</summary>

#### `YamaEngine.Input.InputActionBindingReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:234`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 输入动作绑定 - 路径语法解析 + 复合绑定 / 路径语法: "<Keyboard>/space", "<Mouse>/leftButton", "<Gamepad>/buttonSouth", "<Gamepad>/leftStick"

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Path` | 237 | summary>绑定路径</summary> |
| `InputDeviceTypeReal DeviceType` | 240 | summary>设备类型</summary> |
| `string ControlName` | 243 | summary>控件名称</summary> |
| `List<IInputProcessorReal> Processors` | 246 | summary>处理器列表</summary> |
| `float Scale` | 249 | summary>缩放因子</summary> |
| `IInputInteraction? Interaction` | 252 | summary>交互（按下/长按/多击/慢点击等）</summary> |
| `CompositeBindingType CompositeType` | 255 | summary>复合绑定类型</summary> |
| `Dictionary<string, float> InteractionParameters` | 258 | summary>交互参数</summary> |
| `static InputActionBindingReal Parse(string path)` | 268 | summary> |
| `string BuildPath()` | 294 | summary>构建路径字符串</summary> |
| `bool Matches(in InputEvent evt)` | 304 | summary>检查是否匹配事件</summary> |

#### `YamaEngine.Input.IInputInteraction`

- 类别：`public interface`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:356`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>输入交互接口</summary>

#### `YamaEngine.Input.HoldInteraction`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:368`
- 继承/泛型尾缀：`: IInputInteraction`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 长按交互 - 按住超过指定时长后触发 / 算法：按住时间 >= holdTime -> 触发Performed

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float HoldDuration` | 373 |  |
| `bool Process(ref float value, float holdTime, ref InputActionPhase phase)` | 379 |  |
| `void Reset()` | 400 |  |

#### `YamaEngine.Input.MultiTapInteraction`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:410`
- 继承/泛型尾缀：`: IInputInteraction`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 多击交互 - 在指定时间内按下指定次数后触发 / 算法：累计点击次数 >= tapCount && 间隔 < maxTapSpacing

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TapCount` | 418 |  |
| `float MaxTapSpacing` | 424 |  |
| `bool Process(ref float value, float holdTime, ref InputActionPhase phase)` | 430 |  |
| `void Reset()` | 462 |  |

#### `YamaEngine.Input.SlowTapInteraction`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:479`
- 继承/泛型尾缀：`: IInputInteraction`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 慢点击交互 - 按下后超过最短时间再释放才触发 / 区别于Tap: Tap要求快速点击, SlowTap要求慢速点击

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MinDuration` | 486 |  |
| `float MaxDuration` | 492 |  |
| `bool Process(ref float value, float holdTime, ref InputActionPhase phase)` | 498 |  |
| `void Reset()` | 533 |  |

#### `YamaEngine.Input.TapInteraction`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:544`
- 继承/泛型尾缀：`: IInputInteraction`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 快速点击交互 - 按下后在最短时间内释放即触发 / 算法: 按下 -> 等待释放 -> 如果duration < maxTapTime -> 触发

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxTapTime` | 550 |  |
| `bool Process(ref float value, float holdTime, ref InputActionPhase phase)` | 556 |  |
| `void Reset()` | 591 |  |

#### `YamaEngine.Input.StickDeadzone`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:606`
- 继承/泛型尾缀：`: IInputProcessorReal`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 摇杆死区处理器 - 径向死区 / 内圆 -> 归零, 外圆 -> 线性映射到[-1, 1]

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Deadzone` | 612 | summary>死区半径 (0.0 - 1.0)</summary> |
| `StickDeadzone(float deadzone = 0.15f)` | 614 |  |
| `float Process(float value)` | 619 |  |
| `Vector2 Process(Vector2 value)` | 636 | summary>处理Vector2摇杆值（径向死区）</summary> |

#### `YamaEngine.Input.AxisDeadzone`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:647`
- 继承/泛型尾缀：`: IInputProcessorReal`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 轴死区处理器 - 单轴死区 / 用于扳机等单轴控件

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AxisDeadzone(float min = 0.1f, float max = 0.9f)` | 652 |  |
| `float Process(float value)` | 658 |  |

#### `YamaEngine.Input.Normalize`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:670`
- 继承/泛型尾缀：`: IInputProcessorReal`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 归一化处理器 - 将值映射到[-1, 1]或[0, 1]范围 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Normalize(float min = 0.0f, float max = 1.0f, bool zeroCentered = false)` | 677 | summary>归一化到[-1, 1]（zeroCentered=true）或[0, 1]（false）</summary> |
| `float Process(float value)` | 684 |  |

#### `YamaEngine.Input.Invert`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:704`
- 继承/泛型尾缀：`: IInputProcessorReal`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 反转处理器 - 取反输入值 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Process(float value)` | 706 |  |

#### `YamaEngine.Input.Scale`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:715`
- 继承/泛型尾缀：`: IInputProcessorReal`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 缩放处理器 - 乘以系数 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Factor` | 719 |  |
| `Scale(float factor = 1.0f)` | 721 |  |
| `float Process(float value)` | 726 |  |

#### `YamaEngine.Input.Add`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:735`
- 继承/泛型尾缀：`: IInputProcessorReal`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 加法修饰处理器 - 给输入值加一个偏移量 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Offset` | 739 |  |
| `Add(float offset = 0.0f)` | 741 |  |
| `float Process(float value)` | 746 |  |

#### `YamaEngine.Input.ProcessorChain`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:756`
- 继承/泛型尾缀：`: IInputProcessorReal`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 处理器链 - 多个处理器串联执行 / 输入 -> 处理器1 -> 处理器2 -> ... -> 处理器N -> 输出

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<IInputProcessorReal> Processors` | 762 | summary>处理器链中的处理器列表</summary> |
| `IReadOnlyList<(string Name, float Value)> DebugValues` | 765 | summary>每个处理器的中间调试值</summary> |
| `ProcessorChain()` | 767 |  |
| `ProcessorChain(params IInputProcessorReal[] processors)` | 772 |  |
| `void Add(IInputProcessorReal processor)` | 778 | summary>添加处理器到链尾</summary> |
| `void Insert(int index, IInputProcessorReal processor)` | 784 | summary>插入处理器到指定位置</summary> |
| `bool Remove(IInputProcessorReal processor)` | 790 | summary>移除指定处理器</summary> |
| `void Clear()` | 796 | summary>清除所有处理器</summary> |
| `float Process(float value)` | 805 | summary> |
| `int Count` | 821 | summary>获取处理器数量</summary> |

#### `YamaEngine.Input.CurveProcessor`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:828`
- 继承/泛型尾缀：`: IInputProcessorReal`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 二次曲线映射 - 用于非线性输入映射 / y = factor * x^exponent

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CurveProcessor(float exponent = 2.0f, float factor = 1.0f)` | 833 |  |
| `float Process(float value)` | 839 |  |

#### `YamaEngine.Input.EnvelopeFollower`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionMapReal.cs:853`
- 继承/泛型尾缀：`: IInputProcessorReal`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 包络跟随处理器 - 模拟模拟摇杆的惯性 / 平滑跟随目标值，避免突然变化

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EnvelopeFollower(float attackTime = 0.01f, float releaseTime = 0.1f)` | 860 |  |
| `float Process(float value)` | 866 |  |
| `void Reset()` | 881 | summary>重置内部状态</summary> |

### 源文件 `YamaEngine/Input/InputActionSystem.cs`

该文件 1721 行；下列 18 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `System.Text.Json`, `System.Text.Json.Serialization`

#### `YamaEngine.Input.Enhanced.InputActionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入动作类型 —— 定义动作产生的值的数据类型 / /summary>

#### `YamaEngine.Input.Enhanced.InputActionState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 动作状态机 —— 精确描述动作在某一帧的完整状态 / /summary>

#### `YamaEngine.Input.Enhanced.InputActionPhase`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 动作相位 —— 简化的三阶段生命周期 (Started -> Triggered -> Canceled) / /summary>

#### `YamaEngine.Input.Enhanced.InputBindingType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:84`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 绑定类型 / /summary>

#### `YamaEngine.Input.Enhanced.InputBinding`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:100`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入绑定 —— 将一个具体的物理控制映射到动作 / 绑定路径示例: "Keyboard/W", "Gamepad/ButtonSouth", "Mouse/Button0"

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 103 | summary>绑定的唯一标识 (GUID)</summary> |
| `string Path` | 106 | summary>绑定路径: "Keyboard/{Key}", "Gamepad/{Control}", "Mouse/{Control}", "Touch/{N}/{Axis}"</summary> |
| `InputBindingType BindingType` | 109 | summary>绑定类型</summary> |
| `string? CompositeName` | 112 | summary>所属组合绑定的名称 (仅当 BindingType == Composite 时有效)</summary> |
| `string? CompositePart` | 115 | summary>在组合绑定中的角色名 (如 "positive", "negative", "up", "down")</summary> |
| `string? Groups` | 118 | summary>叠加组名：同组的绑定值会被合并</summary> |
| `List<InputModifier> Modifiers` | 121 | summary>修改器列表：在值传递给动作前进行变换</summary> |
| `InputInteraction? Interactions` | 124 | summary>交互行为</summary> |
| `List<InputProcessor> Processors` | 127 | summary>处理器列表</summary> |
| `bool Enabled` | 130 | summary>是否启用此绑定</summary> |
| `float Weight` | 133 | summary>此绑定的权重 (用于多绑定时合并值)</summary> |
| `float RawValue` | 137 |  |
| `float ProcessedValue` | 141 |  |
| `bool HasValue` | 145 |  |
| `InputBinding()` | 147 |  |
| `InputBinding(string path)` | 149 |  |
| `InputBinding(string path, string groups)` | 154 |  |
| `InputBinding WithModifier(InputModifier modifier)` | 161 | summary>添加修改器（链式调用）</summary> |
| `InputBinding WithProcessor(InputProcessor processor)` | 168 | summary>添加处理器（链式调用）</summary> |
| `InputBinding WithInteraction(InputInteraction interaction)` | 175 | summary>添加交互（链式调用）</summary> |
| `override string ToString()` | 181 |  |

#### `YamaEngine.Input.Enhanced.InputBindingComposite`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:191`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 组合绑定基类 —— 将多个输入控制组合为一个逻辑值 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 194 | summary>组合绑定名称</summary> |
| `InputActionType ValueType` | 197 | summary>此组合产生的动作类型</summary> |
| `Dictionary<string, float> PartValues` | 200 | summary>组合内各部分绑定的原始值</summary> |
| `InputBindingComposite(string name, InputActionType valueType)` | 202 |  |
| `void SetPartValue(string part, float value)` | 209 | summary>设置某个部分的原始值</summary> |
| `abstract float Evaluate()` | 215 | summary>计算组合后的最终值</summary> |
| `abstract Vector2 EvaluateVector2()` | 216 |  |
| `abstract Vector3 EvaluateVector3()` | 217 |  |
| `abstract IEnumerable<string> GetPartNames()` | 220 | summary>获取此组合需要的部分名称列表</summary> |

#### `YamaEngine.Input.Enhanced.AxisComposite`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:226`
- 继承/泛型尾缀：`: InputBindingComposite`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 一维轴组合：正键 + 负键 -> [-1, 1] / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string PartPositive = "positive"` | 228 |  |
| `const string PartNegative = "negative"` | 229 |  |
| `AxisComposite(string name = "Axis") : base(name, InputActionType.Axis)` | 231 |  |
| `override float Evaluate()` | 233 |  |
| `override Vector2 EvaluateVector2()` | 240 |  |
| `override Vector3 EvaluateVector3()` | 241 |  |
| `override IEnumerable<string> GetPartNames()` | 243 |  |

#### `YamaEngine.Input.Enhanced.DpadComposite`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:253`
- 继承/泛型尾缀：`: InputBindingComposite`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / D-Pad 组合：上/下/左/右四键 -> Vector2 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string PartUp = "up"` | 255 |  |
| `const string PartDown = "down"` | 256 |  |
| `const string PartLeft = "left"` | 257 |  |
| `const string PartRight = "right"` | 258 |  |
| `DpadComposite(string name = "Dpad") : base(name, InputActionType.Vector2)` | 260 |  |
| `override float Evaluate()` | 262 |  |
| `override Vector2 EvaluateVector2()` | 268 |  |
| `override Vector3 EvaluateVector3()` | 280 |  |
| `override IEnumerable<string> GetPartNames()` | 282 |  |

#### `YamaEngine.Input.Enhanced.Vector2Composite`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:294`
- 继承/泛型尾缀：`: InputBindingComposite`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 任意四键 -> Vector2（自定义映射） / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string PartUp = "up"` | 296 |  |
| `const string PartDown = "down"` | 297 |  |
| `const string PartLeft = "left"` | 298 |  |
| `const string PartRight = "right"` | 299 |  |
| `Vector2Composite(string name = "2DVector") : base(name, InputActionType.Vector2)` | 301 |  |
| `override float Evaluate()` | 303 |  |
| `override Vector2 EvaluateVector2()` | 309 |  |
| `override Vector3 EvaluateVector3()` | 321 |  |
| `override IEnumerable<string> GetPartNames()` | 323 |  |

#### `YamaEngine.Input.Enhanced.OneModifierComposite`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:335`
- 继承/泛型尾缀：`: InputBindingComposite`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 一修饰键 + 动作键 组合：修饰键按下时，动作键才有效 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string PartModifier = "modifier"` | 337 |  |
| `const string PartAction = "action"` | 338 |  |
| `OneModifierComposite(string name = "OneModifier") : base(name, InputActionType.Button)` | 340 |  |
| `override float Evaluate()` | 342 |  |
| `override Vector2 EvaluateVector2()` | 349 |  |
| `override Vector3 EvaluateVector3()` | 350 |  |
| `override IEnumerable<string> GetPartNames()` | 352 |  |

#### `YamaEngine.Input.Enhanced.TwoModifiersComposite`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:362`
- 继承/泛型尾缀：`: InputBindingComposite`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 双修饰键 + 动作键 组合：两个修饰键都按下时，动作键才有效 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string PartModifier1 = "modifier1"` | 364 |  |
| `const string PartModifier2 = "modifier2"` | 365 |  |
| `const string PartAction = "action"` | 366 |  |
| `TwoModifiersComposite(string name = "TwoModifiers") : base(name, InputActionType.Button)` | 368 |  |
| `override float Evaluate()` | 370 |  |
| `override Vector2 EvaluateVector2()` | 378 |  |
| `override Vector3 EvaluateVector3()` | 379 |  |
| `override IEnumerable<string> GetPartNames()` | 381 |  |

#### `YamaEngine.Input.Enhanced.Vector3Composite`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:392`
- 继承/泛型尾缀：`: InputBindingComposite`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 三维组合绑定：六个方向键 -> Vector3 (常用于调试/编辑器自由移动) / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string PartForward = "forward"` | 394 |  |
| `const string PartBackward = "backward"` | 395 |  |
| `const string PartLeft = "left"` | 396 |  |
| `const string PartRight = "right"` | 397 |  |
| `const string PartUp = "up"` | 398 |  |
| `const string PartDown = "down"` | 399 |  |
| `Vector3Composite(string name = "3DVector") : base(name, InputActionType.Vector3)` | 401 |  |
| `override float Evaluate()` | 403 |  |
| `override Vector2 EvaluateVector2()` | 409 |  |
| `override Vector3 EvaluateVector3()` | 411 |  |
| `override IEnumerable<string> GetPartNames()` | 425 |  |

#### `YamaEngine.Input.Enhanced.EnhancedInputAction`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:445`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：39
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 增强输入动作 —— 支持多绑定、修改器、触发器、交互的完整动作定义 / 包含完整状态机、多设备支持、组合绑定

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 448 | summary>动作名称</summary> |
| `InputActionType ExpectedControlType` | 451 | summary>动作类型</summary> |
| `string Description` | 454 | summary>描述</summary> |
| `List<InputBinding> Bindings` | 457 | summary>绑定列表</summary> |
| `Dictionary<string, InputBindingComposite> Composites` | 460 | summary>组合绑定列表</summary> |
| `InputActionState State` | 463 | summary>当前动作状态</summary> |
| `InputActionPhase Phase` | 466 | summary>当前动作相位</summary> |
| `float Value` | 469 | summary>当前值 (float)</summary> |
| `Vector2 Vector2Value` | 472 | summary>当前值 (Vector2)</summary> |
| `Vector3 Vector3Value` | 475 | summary>当前值 (Vector3)</summary> |
| `float RawValue` | 478 | summary>原始值 (未经修改器处理)</summary> |
| `float HoldTime` | 481 | summary>持续时间 (按下后经过的时间)</summary> |
| `bool Enabled` | 484 | summary>是否已启用</summary> |
| `InputTrigger Trigger` | 487 | summary>触发器 (决定何时触发 Performed)</summary> |
| `event Action<EnhancedInputAction>? OnStarted` | 491 | summary>Started: 动作从 Waiting -> Started (按下瞬间)</summary> |
| `event Action<EnhancedInputAction>? OnPerformed` | 493 | summary>Performed/Triggered: 满足触发条件 (如 Press 瞬间, Hold 到达阈值)</summary> |
| `event Action<EnhancedInputAction>? OnCompleted` | 495 | summary>Completed: 动作值从有效变为无效 (释放瞬间, 平滑结束)</summary> |
| `event Action<EnhancedInputAction>? OnCanceled` | 497 | summary>Canceled: 动作被意外取消 (如上下文切换, 设备断开)</summary> |
| `event Action<EnhancedInputAction>? OnOngoing` | 499 | summary>Ongoing: 值持续变化中 (持续按住/摇杆移动)</summary> |
| `event Action<EnhancedInputAction>? OnValueChanged` | 501 | summary>值变化时触发</summary> |
| `Action<EnhancedInputAction>? StartedCallback` | 504 | summary>状态开始时的回调 (C# event + callback)</summary> |
| `Action<EnhancedInputAction>? PerformedCallback` | 506 | summary>执行时的回调</summary> |
| `Action<EnhancedInputAction>? CompletedCallback` | 508 | summary>完成时的回调</summary> |
| `Action<EnhancedInputAction>? CanceledCallback` | 510 | summary>取消时的回调</summary> |
| `EnhancedInputAction(string name, InputActionType type = InputActionType.Button, string description = "")` | 521 |  |
| `EnhancedInputAction AddBinding(InputBinding binding)` | 529 | summary>添加绑定</summary> |
| `EnhancedInputAction AddBinding(string path, string? groups = null)` | 536 | summary>添加绑定（路径形式，便捷方法）</summary> |
| `EnhancedInputAction AddComposite(string name, InputBindingComposite composite, params (string partName, string path)[] parts)` | 544 | summary>添加组合绑定</summary> |
| `EnhancedInputAction BindWASD(string? groups = null)` | 560 | summary>便捷方法：绑定 WASD -> 移动 Vector2</summary> |
| `EnhancedInputAction BindArrowKeys(string? groups = null)` | 568 | summary>便捷方法：绑定方向键 -> Vector2</summary> |
| `EnhancedInputAction BindGamepadLeftStick(string? groups = null)` | 576 | summary>便捷方法：绑定游戏摇杆 -> Vector2</summary> |
| `EnhancedInputAction BindWithModifier(string actionPath, string modifierPath, string? groups = null)` | 582 | summary>便捷方法：绑定修饰键组合</summary> |
| `EnhancedInputAction WithTrigger(InputTrigger trigger)` | 589 | summary>设置触发器</summary> |
| `void Reset()` | 596 | summary>重置运行时状态</summary> |
| `bool WasPerformedThisFrame` | 835 | summary>是否在当前帧被触发 (Performed 状态)</summary> |
| `bool WasStartedThisFrame` | 838 | summary>是否在当前帧开始 (Started 状态)</summary> |
| `bool WasCanceledThisFrame` | 841 | summary>是否在当前帧取消 (Canceled 状态)</summary> |
| `T ReadValue<T>() where T : struct` | 844 | summary>读取当前值（带类型的便捷方法）</summary> |
| `override string ToString()` | 852 |  |

#### `YamaEngine.Input.Enhanced.InputActionMap`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:864`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入动作映射表 —— ActionMap: 将相关动作组织在一起，可以整体启用/禁用 / 类似 UE 的 Input Mapping Context 或 Unity 的 Action Map

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 867 | summary>映射表名称</summary> |
| `string DisplayName` | 870 | summary>显示名称</summary> |
| `string Description` | 873 | summary>映射表描述</summary> |
| `int Priority` | 876 | summary>优先级 (数值越小优先级越高，默认 0)</summary> |
| `bool Enabled` | 879 | summary>是否启用</summary> |
| `Dictionary<string, EnhancedInputAction> Actions` | 882 | summary>此映射表中的动作列表</summary> |
| `string? ControlScheme` | 885 | summary>适用的设备方案 (null = 所有方案)</summary> |
| `event Action<InputActionMap, bool>? OnEnabledChanged` | 888 | summary>映射表启用/禁用事件</summary> |
| `event Action<EnhancedInputAction>? OnActionTriggered` | 890 | summary>动作触发事件</summary> |
| `event Action<EnhancedInputAction>? OnActionStarted` | 892 | summary>动作启动事件</summary> |
| `event Action<EnhancedInputAction>? OnActionCompleted` | 894 | summary>动作完成事件</summary> |
| `event Action<EnhancedInputAction>? OnActionCanceled` | 896 | summary>动作取消事件</summary> |
| `InputActionMap(string name, string? displayName = null, string description = "")` | 898 |  |
| `EnhancedInputAction AddAction(string name, InputActionType type = InputActionType.Button, string description = "")` | 906 | summary>添加动作</summary> |
| `EnhancedInputAction? GetAction(string name)` | 923 | summary>获取动作</summary> |
| `bool TryGetAction(string name, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out EnhancedInputAction? action)` | 929 | summary>尝试获取动作</summary> |
| `bool RemoveAction(string name)` | 935 | summary>移除动作</summary> |
| `void Enable()` | 941 | summary>启用此映射表</summary> |
| `void Disable()` | 948 | summary>禁用此映射表</summary> |
| `IEnumerable<string> GetActionNames()` | 970 | summary>获取所有动作名称</summary> |
| `int ActiveActionCount` | 973 | summary>获取启用状态下有效的动作数量</summary> |

#### `YamaEngine.Input.Enhanced.InputActionAsset`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:984`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入动作资产 —— 一组动作映射表的集合，可保存/加载 / 类似 UE 的 Input Action Asset 或 Unity 的 Input Action Asset (.inputactions)

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 987 | summary>资产名称</summary> |
| `int Version` | 990 | summary>资产版本</summary> |
| `Dictionary<string, InputActionMap> ActionMaps` | 993 | summary>映射表集合</summary> |
| `List<ControlScheme> ControlSchemes` | 996 | summary>控制方案列表 (由 InputRebindingSystem 填充)</summary> |
| `List<BindingOverride> BindingOverrides` | 999 | summary>绑定覆盖列表 (用户自定义重绑定)</summary> |
| `InputActionAsset(string name = "Default")` | 1001 |  |
| `InputActionMap AddActionMap(string name, string? displayName = null, string description = "")` | 1007 | summary>添加映射表</summary> |
| `InputActionMap? GetActionMap(string name)` | 1018 | summary>获取映射表</summary> |
| `bool TryGetActionMap(string name, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out InputActionMap? map)` | 1024 | summary>尝试获取映射表</summary> |
| `bool RemoveActionMap(string name)` | 1030 | summary>移除映射表</summary> |
| `void Enable()` | 1036 | summary>启用所有映射表</summary> |
| `void Disable()` | 1042 | summary>禁用所有映射表</summary> |
| `void EnableMap(string mapName)` | 1048 | summary>按名称启用特定映射表</summary> |
| `void DisableMap(string mapName)` | 1054 | summary>按名称禁用特定映射表</summary> |
| `IEnumerable<InputActionMap> GetAllMaps()` | 1060 | summary>获取所有映射表</summary> |
| `List<EnhancedInputAction> FindActions(Predicate<EnhancedInputAction> predicate)` | 1063 | summary>查找资产中所有满足条件的动作</summary> |
| `EnhancedInputAction? FindAction(string actionName)` | 1077 | summary>按名称查找动作 (跨所有映射表)</summary> |

#### `YamaEngine.Input.Enhanced.ActionBindingResolver`

- 类别：`public static class`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:1098`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：38
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 动作绑定解析器 —— 从 JSON 或二进制配置加载映射配置 / 支持:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int CurrentVersion = 3` | 1101 | summary>当前配置版本</summary> |
| `static InputActionAsset LoadFromJson(string json)` | 1117 | summary> |
| `static InputActionAsset LoadFromJsonFile(string filePath)` | 1133 | summary> |
| `static string SaveToJson(InputActionAsset asset)` | 1144 | summary> |
| `static void SaveToJsonFile(InputActionAsset asset, string filePath)` | 1154 | summary> |
| `static InputActionAsset LoadFromBinary(byte[] data)` | 1165 | summary> |
| `static InputActionAsset LoadFromBinaryFile(string filePath)` | 1174 | summary> |
| `static byte[] SaveToBinary(InputActionAsset asset)` | 1183 | summary> |
| `static void SaveToBinaryFile(InputActionAsset asset, string filePath)` | 1192 | summary> |
| `static InputTrigger CreateTriggerFromType(string typeName, Dictionary<string, float>? parameters = null)` | 1364 | summary>根据类型名称创建触发器实例</summary> |
| `string Name` | 1394 |  |
| `int Version` | 1395 |  |
| `List<ActionMapDTO> Maps` | 1396 |  |
| `List<BindingOverrideDTΟ>? BindingOverrides` | 1397 |  |
| `string Name` | 1402 |  |
| `string? DisplayName` | 1403 |  |
| `string? Description` | 1404 |  |
| `int Priority` | 1405 |  |
| `string? ControlScheme` | 1406 |  |
| `List<ActionDTO> Actions` | 1407 |  |
| `string Name` | 1412 |  |
| `InputActionType Type` | 1413 |  |
| `string? Description` | 1414 |  |
| `bool Enabled` | 1415 |  |
| `List<BindingDTO> Bindings` | 1416 |  |
| `string? TriggerType` | 1417 |  |
| `Dictionary<string, float>? TriggerParams` | 1418 |  |
| `string Path` | 1423 |  |
| `string? Groups` | 1424 |  |
| `float Weight` | 1425 |  |
| `bool Enabled` | 1426 |  |
| `string? CompositeName` | 1427 |  |
| `string? CompositePart` | 1428 |  |
| `string ActionMap` | 1433 |  |
| `string Action` | 1434 |  |
| `string OriginalBinding` | 1435 |  |
| `string OverrideBinding` | 1436 |  |
| `string? ControlScheme` | 1437 |  |

#### `YamaEngine.Input.Enhanced.BindingOverride`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:1448`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 绑定覆盖记录 —— 记录用户对绑定的自定义修改 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ActionMap` | 1451 | summary>动作所在映射表</summary> |
| `string Action` | 1453 | summary>动作名称</summary> |
| `string OriginalBinding` | 1455 | summary>原绑定路径</summary> |
| `string OverrideBinding` | 1457 | summary>新绑定路径</summary> |
| `string? ControlScheme` | 1459 | summary>适用的控制方案 (null = 全局)</summary> |
| `BindingOverride()` | 1461 |  |
| `BindingOverride(string actionMap, string action, string originalBinding, string overrideBinding, string? controlScheme = null)` | 1463 |  |

#### `YamaEngine.Input.Enhanced.InputActionManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputActionSystem.cs:1486`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入动作管理器 —— 管理所有 InputActionAsset 的注册、更新、查询 / 是增强输入系统的入口点，负责:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static InputActionManager Instance` | 1490 | summary>全局单例</summary> |
| `List<InputProcessor> GlobalProcessors` | 1503 | summary>全局处理器管线</summary> |
| `InputDeviceManager? DeviceManager` | 1506 | summary>设备系统引用</summary> |
| `event Action<EnhancedInputAction>? OnActionStarted` | 1510 | summary>动作开始 (按下瞬间)</summary> |
| `event Action<EnhancedInputAction>? OnActionPerformed` | 1512 | summary>动作执行/触发 (满足触发器条件)</summary> |
| `event Action<EnhancedInputAction>? OnActionCompleted` | 1514 | summary>动作完成 (正常释放)</summary> |
| `event Action<EnhancedInputAction>? OnActionCanceled` | 1516 | summary>动作取消 (意外取消)</summary> |
| `InputActionManager()` | 1518 |  |
| `void RegisterAsset(InputActionAsset asset)` | 1521 | summary>注册资产</summary> |
| `void UnregisterAsset(InputActionAsset asset)` | 1536 | summary>取消注册资产</summary> |
| `InputActionAsset LoadAndRegisterAsset(string jsonOrFilePath, bool isFilePath = false)` | 1548 | summary>从 JSON 文件加载并注册资产</summary> |
| `InputActionAsset LoadAndRegisterBinary(string filePath)` | 1558 | summary>从二进制文件加载并注册资产</summary> |
| `void SaveAsset(InputActionAsset asset, string filePath, bool binary = false)` | 1566 | summary>保存资产到文件</summary> |
| `void AddGlobalProcessor(InputProcessor processor)` | 1604 | summary>添加全局处理器</summary> |
| `bool RemoveGlobalProcessor(InputProcessor processor)` | 1611 | summary>移除全局处理器</summary> |
| `void Update(float deltaTime)` | 1614 | summary>每帧更新所有已注册的资产</summary> |
| `void EnableAll()` | 1636 | summary>启用所有资产</summary> |
| `void DisableAll()` | 1642 | summary>禁用所有资产</summary> |
| `void EnableMap(string mapName)` | 1648 | summary>按名称启用映射表</summary> |
| `void DisableMap(string mapName)` | 1654 | summary>按名称禁用映射表</summary> |
| `EnhancedInputAction? FindAction(string actionName)` | 1660 | summary>查找动作 (跨所有资产)</summary> |
| `EnhancedInputAction? FindAction(string mapName, string actionName)` | 1671 | summary>查找指定映射表中的动作</summary> |
| `IReadOnlyList<InputActionAsset> GetAssets()` | 1684 | summary>获取所有已注册资产</summary> |
| `void ResetAllActions()` | 1687 | summary>重置所有动作状态</summary> |
| `void ResetAllTriggers()` | 1702 | summary>重置所有动作的触发器内部状态（如 tapCount）</summary> |

### 源文件 `YamaEngine/Input/InputBrushSystem.cs`

该文件 715 行；下列 11 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Input.Enhanced.BrushType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputBrushSystem.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 笔刷类型 —— 定义输入笔刷的操作模式 / /summary>

#### `YamaEngine.Input.Enhanced.InputBrush`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputBrushSystem.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入笔刷 —— 定义输入如何驱动编辑器/工具操作 / 用于编辑器的地形绘制、模型雕刻、粒子放置等场景

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 51 | summary>笔刷名称</summary> |
| `BrushType Type` | 54 | summary>笔刷类型</summary> |
| `bool Enabled` | 57 | summary>是否启用</summary> |
| `float Strength` | 60 | summary>笔刷力度 [0, 1]</summary> |
| `float Radius` | 63 | summary>笔刷半径 (世界单位)</summary> |
| `BrushFalloff Falloff` | 66 | summary>笔刷衰减曲线</summary> |
| `BrushInputMode InputMode` | 69 | summary>输入模式 (连续/脉冲)</summary> |
| `bool PressureSensitive` | 72 | summary>是否支持压力感应</summary> |
| `float PressureScale` | 75 | summary>压力映射 (如何将输入压力转换为笔刷力度)</summary> |
| `bool Mirrored` | 78 | summary>是否镜像</summary> |
| `float Flow` | 81 | summary>流量 (连续输入时的每秒应用量)</summary> |
| `float Spacing` | 84 | summary>间距 (连续输入时每次应用的间隔)</summary> |
| `float EffectiveStrength` | 98 |  |
| `bool IsActive` | 102 |  |
| `float CurrentPressure` | 106 |  |
| `event Action<InputBrush, Vector3> OnBrushStart` | 110 | summary>笔刷开始应用</summary> |
| `event Action<InputBrush, Vector3, float> OnBrushStroke` | 112 | summary>笔刷持续应用</summary> |
| `event Action<InputBrush> OnBrushEnd` | 114 | summary>笔刷结束应用</summary> |
| `InputBrush(string name, BrushType type = BrushType.Paint)` | 116 |  |
| `void Begin(Vector3 worldPosition, float pressure = 1f)` | 123 | summary>开始笔刷应用</summary> |
| `void UpdateStroke(Vector3 worldPosition, float pressure, float deltaTime)` | 134 | summary>更新笔刷应用 (每帧调用)</summary> |
| `void End()` | 160 | summary>结束笔刷应用</summary> |
| `void Reset()` | 195 | summary>重置笔刷状态</summary> |
| `float CalculateFalloff(float distance)` | 203 | summary>计算衰减值 (0~1, 根据距离笔刷中心的距离)</summary> |

#### `YamaEngine.Input.Enhanced.BrushFalloff`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputBrushSystem.cs:242`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 笔刷衰减曲线类型 / /summary>

#### `YamaEngine.Input.Enhanced.BrushInputMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputBrushSystem.cs:265`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 笔刷输入模式 / /summary>

#### `YamaEngine.Input.Enhanced.InputPenBrush`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputBrushSystem.cs:282`
- 继承/泛型尾缀：`: InputBrush`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入笔 —— 扩展 InputBrush，支持压感笔/画板的特定输入 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Tilt` | 285 | summary>倾斜角度 (X/Y)</summary> |
| `float Twist` | 288 | summary>旋转角度 (度)</summary> |

#### `YamaEngine.Input.Enhanced.PenType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputBrushSystem.cs:291`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>笔类型</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PenType Shape` | 304 | summary>笔形状</summary> |
| `float Opacity` | 307 | summary>笔刷不透明度 [0, 1]</summary> |
| `float Hardness` | 310 | summary>笔刷硬度 (边缘锐利度) [0, 1]</summary> |
| `float AirbrushSpread` | 313 | summary>喷枪扩散范围</summary> |
| `InputPenBrush(string name, PenType shape = PenType.Round) : base(name, BrushType.Paint)` | 315 |  |
| `void SetTilt(float x, float y)` | 322 | summary>更新倾斜信息</summary> |

#### `YamaEngine.Input.Enhanced.InputGestureSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputBrushSystem.cs:339`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入手势识别器 —— 识别多点触控手势 / 支持双指缩放、三指旋转、滑动方向等

#### `YamaEngine.Input.Enhanced.GestureType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputBrushSystem.cs:342`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>手势类型</summary>

#### `YamaEngine.Input.Enhanced.SwipeDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputBrushSystem.cs:363`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>滑动方向</summary>

#### `YamaEngine.Input.Enhanced.GestureInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/Input/InputBrushSystem.cs:378`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>手势信息</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GestureType Type` | 381 | summary>手势类型</summary> |
| `float Value` | 383 | summary>手势值 (缩放倍率/旋转角度/滑动距离等)</summary> |
| `SwipeDirection Direction` | 385 | summary>手势方向</summary> |
| `Vector2 Center` | 387 | summary>手势中心位置</summary> |
| `int FingerCount` | 389 | summary>参与的手指数量</summary> |
| `bool IsStarting` | 391 | summary>是否刚开始</summary> |
| `bool IsEnding` | 393 | summary>是否已结束</summary> |
| `float Duration` | 395 | summary>持续时间</summary> |
| `float PinchSensitivity` | 400 | summary>缩放灵敏度</summary> |
| `float RotateSensitivity` | 402 | summary>旋转灵敏度 (度)</summary> |
| `float SwipeMinDistance` | 404 | summary>滑动的最小距离 (像素)</summary> |
| `float SwipeMaxDuration` | 406 | summary>滑动的最大持续时间 (秒)</summary> |
| `float LongPressMinDuration` | 408 | summary>长按的最短时间 (秒)</summary> |
| `float LongPressMaxMovement` | 410 | summary>长按的最大移动距离 (像素)</summary> |
| `event Action<GestureInfo> OnGestureStarted` | 414 | summary>手势开始</summary> |
| `event Action<GestureInfo> OnGestureChanged` | 416 | summary>手势进行中</summary> |
| `event Action<GestureInfo> OnGestureEnded` | 418 | summary>手势结束</summary> |
| `GestureType CurrentGesture` | 435 |  |
| `InputGestureSystem()` | 437 |  |
| `void ProcessTouches(Dictionary<int, TouchDevice.TouchPoint> touches, float currentTime)` | 440 | summary>处理触摸输入 (由 TouchDevice 驱动)</summary> |
| `void Reset()` | 631 | summary>重置手势状态</summary> |

#### `YamaEngine.Input.Enhanced.BrushManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputBrushSystem.cs:644`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 笔刷管理器 —— 管理多个笔刷实例的切换和使用 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<string, InputBrush> Brushes` | 647 | summary>笔刷集合</summary> |
| `InputBrush ActiveBrush` | 650 | summary>当前活动笔刷</summary> |
| `event Action<InputBrush, InputBrush> OnBrushChanged` | 653 | summary>笔刷切换事件</summary> |
| `InputGestureSystem GestureSystem` | 656 | summary>手势识别器</summary> |
| `BrushManager()` | 658 |  |
| `InputBrush AddBrush(string name, BrushType type = BrushType.Paint)` | 661 | summary>添加笔刷</summary> |
| `bool RemoveBrush(string name)` | 670 | summary>移除笔刷</summary> |
| `void SetActiveBrush(string name)` | 682 | summary>切换活动笔刷</summary> |
| `void UpdateActiveBrush(Vector3 worldPosition, float pressure, float deltaTime)` | 693 | summary>更新当前笔刷</summary> |
| `void BeginActiveBrush(Vector3 worldPosition, float pressure = 1f)` | 699 | summary>开始使用当前笔刷</summary> |
| `void EndActiveBrush()` | 705 | summary>结束使用当前笔刷</summary> |
| `IEnumerable<string> GetBrushNames()` | 711 | summary>获取笔刷名称列表</summary> |

### 源文件 `YamaEngine/Input/InputDeviceSystem.cs`

该文件 1172 行；下列 17 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Input.Enhanced.InputDeviceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputDeviceSystem.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入设备类型 / /summary>

#### `YamaEngine.Input.Enhanced.DeviceConnectionState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputDeviceSystem.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 设备连接状态 / /summary>

#### `YamaEngine.Input.Enhanced.InputDevice`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Input/InputDeviceSystem.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入设备基类 —— 所有输入设备的抽象基类 / 提供设备标识、连接状态、能力描述等公共接口

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 68 | summary>设备名称</summary> |
| `InputDeviceType DeviceType` | 71 | summary>设备类型</summary> |
| `string DeviceId` | 74 | summary>设备唯一标识 (GUID 或系统分配的 ID)</summary> |
| `string Vendor` | 77 | summary>供应商/制造商</summary> |
| `string ProductName` | 80 | summary>产品名称</summary> |
| `InputDeviceCapabilities Capabilities` | 83 | summary>设备能力标志</summary> |
| `DeviceConnectionState ConnectionState` | 86 | summary>连接状态</summary> |
| `bool IsConnected` | 89 | summary>是否已连接</summary> |
| `bool IsActive` | 93 |  |
| `float LastActiveTime` | 97 |  |
| `event Action<InputDevice>? OnConnected` | 101 | summary>设备已连接</summary> |
| `event Action<InputDevice>? OnDisconnected` | 103 | summary>设备已断开</summary> |
| `event Action<InputDevice>? OnFocusGained` | 105 | summary>设备获取焦点</summary> |
| `event Action<InputDevice>? OnFocusLost` | 107 | summary>设备失去焦点</summary> |
| `long TotalInputEvents` | 112 |  |
| `float TotalUsageTime` | 115 |  |
| `InputDevice(string name, InputDeviceType type, string? deviceId = null)` | 117 |  |
| `virtual void Update(float deltaTime)` | 157 | summary>每帧更新 (子类可重写)</summary> |
| `void RecordInput()` | 164 | summary>记录输入事件</summary> |
| `virtual void Reset()` | 171 | summary>重置设备状态</summary> |
| `override string ToString()` | 180 | summary>获取设备信息字符串</summary> |

#### `YamaEngine.Input.Enhanced.InputDeviceCapabilities`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputDeviceSystem.cs:190`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入设备能力描述 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool HasButtons` | 193 | summary>是否有按钮</summary> |
| `bool HasAxes` | 195 | summary>是否有模拟轴</summary> |
| `bool HasSticks` | 197 | summary>是否有摇杆 (2D)</summary> |
| `bool HasTriggers` | 199 | summary>是否有扳机</summary> |
| `bool HasRumble` | 201 | summary>是否有振动 (Rumble)</summary> |
| `bool HasTouchpad` | 203 | summary>是否有触摸板</summary> |
| `bool HasGyroscope` | 205 | summary>是否有陀螺仪</summary> |
| `bool HasAccelerometer` | 207 | summary>是否有加速计</summary> |
| `bool HasLED` | 209 | summary>是否有 LED/灯光</summary> |
| `bool HasPointer` | 211 | summary>是否有指针 (鼠标/触控笔)</summary> |
| `bool HasTextInput` | 213 | summary>是否有文本输入</summary> |
| `bool HasForceFeedback` | 215 | summary>是否有力反馈 (高级)</summary> |
| `bool HasSpatialTracking` | 217 | summary>是否有空间追踪 (VR/AR)</summary> |
| `bool HasAdaptiveTriggers` | 219 | summary>是否有自适应扳机 (DualSense)</summary> |
| `bool HasHDRumble` | 221 | summary>是否有 HD Rumble (Switch Pro)</summary> |
| `int ButtonCount` | 223 | summary>按钮数量</summary> |
| `int AxisCount` | 225 | summary>轴数量</summary> |

#### `YamaEngine.Input.Enhanced.KeyboardDevice`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputDeviceSystem.cs:235`
- 继承/泛型尾缀：`: InputDevice`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 键盘设备 —— 追踪键盘状态、修饰键和文本输入 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<string, bool> KeyStates` | 238 | summary>按键状态表</summary> |
| `Dictionary<string, bool> PreviousKeyStates` | 241 | summary>上一帧按键状态</summary> |
| `bool CtrlPressed` | 244 | summary>修饰键状态</summary> |
| `bool ShiftPressed` | 245 |  |
| `bool AltPressed` | 246 |  |
| `bool SuperPressed` | 247 |  |
| `string TextInputBuffer` | 250 | summary>文本输入缓冲 (当前帧输入的字符)</summary> |
| `List<string> PressedKeys` | 253 | summary>当前按下的键列表</summary> |
| `List<string> JustPressedKeys` | 256 | summary>本帧刚按下的键</summary> |
| `List<string> JustReleasedKeys` | 259 | summary>本帧刚释放的键</summary> |
| `KeyboardDevice() : base("Keyboard", InputDeviceType.Keyboard)` | 261 |  |
| `void SetKeyDown(string key)` | 268 | summary>设置按键按下</summary> |
| `void SetKeyUp(string key)` | 284 | summary>设置按键释放</summary> |
| `void AddTextInput(char c)` | 293 | summary>添加文本输入</summary> |
| `bool GetKeyState(string key)` | 308 | summary>获取键状态</summary> |
| `bool WasJustPressed(string key)` | 311 | summary>是否刚按下</summary> |
| `bool WasJustReleased(string key)` | 318 | summary>是否刚释放</summary> |
| `override void Update(float deltaTime)` | 324 |  |
| `void ClearAllKeys()` | 339 | summary>清除所有按键</summary> |

#### `YamaEngine.Input.Enhanced.MouseDevice`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputDeviceSystem.cs:357`
- 继承/泛型尾缀：`: InputDevice`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 鼠标设备 —— 位置、滚轮、按键、指针锁定 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Position` | 360 | summary>鼠标位置 (屏幕坐标)</summary> |
| `Vector2 Delta` | 363 | summary>鼠标增量 (本帧移动量)</summary> |
| `float ScrollWheel` | 366 | summary>滚轮值</summary> |
| `float ScrollWheelHorizontal` | 369 | summary>水平滚轮</summary> |
| `Dictionary<int, bool> ButtonStates` | 372 | summary>按键状态</summary> |
| `Dictionary<int, int> ButtonClickCount` | 375 | summary>按钮点击次数 (用于双击/三击检测)</summary> |
| `bool IsPointerLocked` | 378 | summary>指针是否被锁定</summary> |
| `Vector2 LockPosition` | 381 | summary>指针锁定位置 (锁定时的虚拟位置)</summary> |
| `MouseDevice() : base("Mouse", InputDeviceType.Mouse)` | 383 |  |
| `void SetPosition(float x, float y)` | 392 | summary>更新位置</summary> |
| `void SetButton(int button, bool pressed)` | 407 | summary>设置按钮状态</summary> |
| `void SetScrollWheel(float vertical, float horizontal = 0f)` | 419 | summary>设置滚轮</summary> |
| `void LockPointer()` | 427 | summary>锁定指针</summary> |
| `void UnlockPointer()` | 434 | summary>解锁指针</summary> |
| `bool GetButton(int button)` | 440 | summary>获取按钮状态</summary> |
| `override void Update(float deltaTime)` | 442 |  |

#### `YamaEngine.Input.Enhanced.GamepadDevice`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputDeviceSystem.cs:459`
- 继承/泛型尾缀：`: InputDevice`
- 公开/受保护成员：41
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 游戏手柄设备 —— 左摇杆、右摇杆、扳机、按钮、十字键、触摸板、陀螺仪、振动 / 支持 Xbox/PlayStation/Switch Pro 通用接口

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 LeftStick` | 462 | summary>左摇杆值 [-1, 1]</summary> |
| `Vector2 RightStick` | 465 | summary>右摇杆值 [-1, 1]</summary> |
| `float LeftTrigger` | 468 | summary>左扳机值 [0, 1]</summary> |
| `float RightTrigger` | 471 | summary>右扳机值 [0, 1]</summary> |
| `Dictionary<string, bool> Buttons` | 474 | summary>按钮状态</summary> |
| `Dictionary<string, float> ButtonValues` | 477 | summary>按钮值 (模拟按钮如扳机)</summary> |
| `Vector2 DPad` | 480 | summary>十字键值</summary> |
| `const string ButtonA = "ButtonSouth"` | 483 |  |
| `const string ButtonB = "ButtonEast"` | 484 |  |
| `const string ButtonX = "ButtonWest"` | 485 |  |
| `const string ButtonY = "ButtonNorth"` | 486 |  |
| `const string ButtonLB = "LeftShoulder"` | 487 |  |
| `const string ButtonRB = "RightShoulder"` | 488 |  |
| `const string ButtonBack = "Select"` | 489 |  |
| `const string ButtonStart = "Start"` | 490 |  |
| `const string ButtonHome = "Home"` | 491 |  |
| `const string ButtonLS = "LeftStick"` | 492 |  |
| `const string ButtonRS = "RightStick"` | 493 |  |
| `float LeftStickDeadzone` | 496 | summary>左摇杆死区 (自动应用)</summary> |
| `float RightStickDeadzone` | 498 | summary>右摇杆死区</summary> |
| `float LeftRumble` | 503 |  |
| `float RightRumble` | 506 |  |
| `float RumbleDuration` | 509 |  |
| `bool HasTouchpad` | 515 | summary>是否有触摸板</summary> |
| `bool TouchpadTouched` | 517 | summary>触摸板是否被触摸</summary> |
| `Vector2 TouchpadPosition` | 519 | summary>触摸板位置</summary> |
| `Vector3 GyroscopeRate` | 523 | summary>陀螺仪旋转速率 (弧度/秒)</summary> |
| `Vector3 Accelerometer` | 525 | summary>加速计 (重力加速度)</summary> |
| `bool GyroscopeEnabled` | 527 | summary>陀螺仪是否启用</summary> |
| `GamepadDevice() : base("Gamepad", InputDeviceType.Gamepad)` | 529 |  |
| `void SetLeftStick(float x, float y)` | 541 | summary>设置左摇杆值 (带死区)</summary> |
| `void SetRightStick(float x, float y)` | 548 | summary>设置右摇杆值 (带死区)</summary> |
| `void SetButton(string button, bool pressed)` | 555 | summary>设置按钮状态</summary> |
| `void SetButtonValue(string button, float value)` | 563 | summary>设置按钮值 (模拟)</summary> |
| `void SetTriggers(float left, float right)` | 570 | summary>设置扳机值</summary> |
| `void SetDPad(float x, float y)` | 578 | summary>设置 DPad 值</summary> |
| `void SetRumble(float left, float right, float duration = 0f)` | 588 | summary>触发振动</summary> |
| `void StopRumble()` | 597 | summary>停止振动</summary> |
| `bool GetButton(string button)` | 605 | summary>获取按钮状态</summary> |
| `override void Update(float deltaTime)` | 607 |  |
| `override void Reset()` | 623 | summary>重置所有输入</summary> |

#### `YamaEngine.Input.Enhanced.TouchDevice`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputDeviceSystem.cs:654`
- 继承/泛型尾缀：`: InputDevice`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 触摸设备 —— 多点触控支持 (最多 10 指) / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int MaxTouches = 10` | 657 | summary>最大支持触摸点数</summary> |

#### `YamaEngine.Input.Enhanced.TouchPoint`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputDeviceSystem.cs:660`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>触摸点信息</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 663 | summary>触摸 ID</summary> |
| `Vector2 Position` | 665 | summary>位置 (屏幕坐标)</summary> |
| `Vector2 PreviousPosition` | 667 | summary>上一帧位置</summary> |
| `Vector2 Delta` | 669 | summary>增量 (本帧移动量)</summary> |
| `float Pressure` | 671 | summary>压力 [0, 1]</summary> |
| `float Radius` | 673 | summary>触摸半径</summary> |
| `TouchPhase Phase` | 675 | summary>相位 (开始/移动/结束)</summary> |
| `float StartTime` | 677 | summary>开始时间</summary> |
| `float Duration` | 679 | summary>持续时间</summary> |

#### `YamaEngine.Input.Enhanced.TouchPhase`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputDeviceSystem.cs:683`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>触摸相位</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<int, TouchPoint> ActiveTouches` | 694 | summary>当前触摸点列表</summary> |
| `List<TouchPoint> StartedTouches` | 697 | summary>本帧新增的触摸</summary> |
| `List<TouchPoint> EndedTouches` | 700 | summary>本帧结束的触摸</summary> |
| `TouchDevice() : base("Touch", InputDeviceType.Touch)` | 702 |  |
| `void AddTouchStart(int id, float x, float y, float pressure = 1f, float radius = 0f, float time = 0f)` | 709 | summary>添加触摸开始</summary> |
| `void UpdateTouch(int id, float x, float y, float pressure = 1f, float radius = 0f)` | 728 | summary>更新触摸位置</summary> |
| `void EndTouch(int id)` | 743 | summary>触摸结束</summary> |
| `void CancelAllTouches()` | 755 | summary>取消所有触摸</summary> |
| `TouchPoint? GetTouch(int id)` | 766 | summary>获取触摸点</summary> |
| `TouchPoint? PrimaryTouch` | 770 | summary>获取第一个触摸点</summary> |
| `override void Update(float deltaTime)` | 773 |  |

#### `YamaEngine.Input.Enhanced.SpatialDevice`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputDeviceSystem.cs:793`
- 继承/泛型尾缀：`: InputDevice`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 空间设备 —— VR/AR 控制器/头显 / 支持手柄姿态、手指追踪、按钮、震动

#### `YamaEngine.Input.Enhanced.HandRole`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputDeviceSystem.cs:796`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>手柄角色</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HandRole Role` | 809 | summary>手柄角色</summary> |
| `Vector3 Position` | 812 | summary>设备位置 (世界坐标)</summary> |
| `Quaternion Rotation` | 815 | summary>设备旋转 (四元数)</summary> |
| `Vector3 Velocity` | 818 | summary>设备速度</summary> |
| `Vector3 AngularVelocity` | 821 | summary>设备角速度</summary> |
| `float[] FingerCurls` | 824 | summary>手指弯曲值 [0, 1] (5 根手指)</summary> |
| `bool[] FingerTouches` | 827 | summary>手指是否触碰 (5 根手指)</summary> |
| `Dictionary<string, bool> Buttons` | 830 | summary>按钮状态</summary> |
| `float TriggerValue` | 833 | summary>触发器值 (食指扳机) [0, 1]</summary> |
| `float GripValue` | 836 | summary>握把值 [0, 1]</summary> |
| `Vector2 Thumbstick` | 839 | summary>主摇杆/触摸板值</summary> |
| `SpatialDevice(HandRole role = HandRole.Unknown) : base("Spatial", InputDeviceType.Spatial)` | 841 |  |
| `void SetPose(Vector3 position, Quaternion rotation, Vector3 velocity, Vector3 angularVelocity)` | 859 | summary>设置姿态</summary> |
| `void SetFingerCurl(int finger, float curl)` | 869 | summary>设置手指弯曲</summary> |
| `override void Reset()` | 875 |  |

#### `YamaEngine.Input.Enhanced.SwitchProDevice`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputDeviceSystem.cs:897`
- 继承/泛型尾缀：`: GamepadDevice`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / Switch Pro 手柄 —— 支持 HD Rumble 和特定布局 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float HDRumbleIntensity` | 900 | summary>HD Rumble 强度 (高级振动模式)</summary> |
| `float HDRumbleFrequency` | 903 | summary>HD Rumble 频率</summary> |
| `SwitchProDevice() : base()` | 905 |  |
| `void SetHDRumble(float intensity, float frequency)` | 913 | summary>设置 HD Rumble</summary> |

#### `YamaEngine.Input.Enhanced.DualSenseDevice`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputDeviceSystem.cs:927`
- 继承/泛型尾缀：`: GamepadDevice`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / DualSense 手柄 —— 支持 HD Rumble、自适应扳机和触摸板 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TriggerEffect? LeftTriggerEffect` | 930 | summary>左自适应扳机效果</summary> |
| `TriggerEffect? RightTriggerEffect` | 932 | summary>右自适应扳机效果</summary> |
| `Vector2 Touchpad1Position` | 935 | summary>触摸板 (双指支持)</summary> |
| `bool Touchpad1Touched` | 936 |  |
| `Vector2 Touchpad2Position` | 937 |  |
| `bool Touchpad2Touched` | 938 |  |
| `Vector3 LEDColor` | 941 | summary>LED 颜色</summary> |
| `bool MicrophoneMuted` | 944 | summary>麦克风状态</summary> |
| `DualSenseDevice() : base()` | 946 |  |
| `void SetTriggerEffect(int side, TriggerEffect effect)` | 957 | summary>设置自适应扳机效果</summary> |
| `void ClearTriggerEffects()` | 964 | summary>清除扳机效果</summary> |
| `void SetLED(float r, float g, float b)` | 971 | summary>设置 LED 颜色</summary> |

#### `YamaEngine.Input.Enhanced.TriggerEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputDeviceSystem.cs:984`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 自适应扳机效果 / /summary>

#### `YamaEngine.Input.Enhanced.EffectType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputDeviceSystem.cs:987`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>效果类型</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EffectType Type` | 1002 | summary>效果类型</summary> |
| `float StartPosition` | 1004 | summary>起始位置 [0, 1]</summary> |
| `float Strength` | 1006 | summary>力度 [0, 1]</summary> |
| `int SectionCount` | 1008 | summary>分段数量</summary> |
| `float[] SectionStrengths` | 1010 | summary>分段力度列表</summary> |

#### `YamaEngine.Input.Enhanced.InputDeviceManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputDeviceSystem.cs:1020`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入设备管理器 —— 管理所有输入设备的注册、热插拔、更新 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static InputDeviceManager Instance` | 1024 | summary>全局单例</summary> |
| `KeyboardDevice Keyboard` | 1040 | summary>默认设备</summary> |
| `MouseDevice Mouse` | 1041 |  |
| `GamepadDevice? PrimaryGamepad` | 1042 |  |
| `TouchDevice Touch` | 1043 |  |
| `event Action<InputDevice>? OnDeviceConnected` | 1047 | summary>设备连接</summary> |
| `event Action<InputDevice>? OnDeviceDisconnected` | 1049 | summary>设备断开</summary> |
| `InputDeviceManager()` | 1051 |  |
| `void RegisterDevice(InputDevice device)` | 1064 | summary>注册设备</summary> |
| `void UnregisterDevice(InputDevice device)` | 1086 | summary>取消注册设备</summary> |
| `IReadOnlyList<InputDevice> GetAllDevices()` | 1104 | summary>获取所有设备</summary> |
| `IReadOnlyList<InputDevice> GetDevicesByType(InputDeviceType type)` | 1107 | summary>按类型获取设备</summary> |
| `void Update(float deltaTime)` | 1115 | summary>更新所有设备</summary> |
| `InputDevice? FindDevice(string deviceId)` | 1125 | summary>按 ID 查找设备</summary> |
| `InputDevice? FindDeviceByName(string name)` | 1135 | summary>按名称查找设备</summary> |
| `int ConnectedDeviceCount` | 1145 | summary>获取设备统计</summary> |
| `void OnWindowFocusGained()` | 1148 | summary>窗口获得焦点</summary> |
| `void OnWindowFocusLost()` | 1156 | summary>窗口失去焦点</summary> |
| `void ClearAllInput()` | 1164 | summary>清除所有设备输入</summary> |

### 源文件 `YamaEngine/Input/InputInteractionSystem.cs`

该文件 473 行；下列 8 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Input.Enhanced.InputInteraction`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Input/InputInteractionSystem.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入交互基类 —— 修改动作的触发行为，替代触发器进行更高级的状态控制 / 交互定义了"按住→等一段时间→触发"等多阶段行为

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 16 | summary>交互名称</summary> |
| `InteractionPhase CurrentPhase` | 19 | summary>交互阶段 (由子类定义)</summary> |
| `InputInteraction(string name = "Interaction")` | 21 |  |
| `abstract InteractionResult Process(EnhancedInputAction action, float controlValue, float deltaTime)` | 33 | summary> |
| `abstract void Reset()` | 36 | summary>重置交互状态</summary> |

#### `YamaEngine.Input.Enhanced.InteractionPhase`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputInteractionSystem.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 交互阶段 / /summary>

#### `YamaEngine.Input.Enhanced.InteractionResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Input/InputInteractionSystem.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 交互处理结果 —— 返回给动作状态机的指令 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Triggered` | 72 | summary>是否已触发 (请求动作进入 Performed 状态)</summary> |
| `bool Canceled` | 75 | summary>是否已取消 (请求动作进入 Canceled 状态)</summary> |
| `bool Waiting` | 77 | summary>是否正在等待 (不改变状态)</summary> |
| `float OutputValue` | 79 | summary>交互输出值 (如果非零，覆盖控制值)</summary> |
| `static InteractionResult None` | 81 |  |
| `static InteractionResult Trigger` | 82 |  |
| `static InteractionResult TriggerWithValue(float value)` | 83 |  |
| `static InteractionResult Cancel` | 84 |  |
| `static InteractionResult Wait` | 85 |  |

#### `YamaEngine.Input.Enhanced.HoldInteraction`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputInteractionSystem.cs:97`
- 继承/泛型尾缀：`: InputInteraction`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 按住交互 —— 按下后等待 HoldTime，然后触发 / 按住期间可以产生 Press 事件

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float HoldTime` | 100 | summary>触发需要的按住时间 (秒)</summary> |
| `bool PressOnStart` | 103 | summary>按住瞬间是否触发 Press 行为</summary> |
| `bool ContinuousTrigger` | 106 | summary>持续按住是否持续触发</summary> |
| `HoldInteraction(float holdTime = 0.5f) : base("Hold")` | 112 |  |
| `override InteractionResult Process(EnhancedInputAction action, float controlValue, float deltaTime)` | 117 |  |
| `override void Reset()` | 168 |  |

#### `YamaEngine.Input.Enhanced.TapInteraction`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputInteractionSystem.cs:185`
- 继承/泛型尾缀：`: InputInteraction`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 点击交互 —— 在 MaxDuration 内按下并释放才触发 / 超时则取消

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxDuration` | 188 | summary>最大持续时间 (秒)</summary> |
| `bool TriggerOnStart` | 191 | summary>是否在按下时就产生 Started 事件</summary> |
| `TapInteraction(float maxDuration = 0.2f) : base("Tap")` | 196 |  |
| `override InteractionResult Process(EnhancedInputAction action, float controlValue, float deltaTime)` | 201 |  |
| `override void Reset()` | 237 |  |

#### `YamaEngine.Input.Enhanced.SlowTapInteraction`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputInteractionSystem.cs:253`
- 继承/泛型尾缀：`: InputInteraction`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 慢点击交互 —— 按住至少 MinDuration 后释放时触发 / 与 TapInteraction 相反

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MinDuration` | 256 | summary>最小按住时间 (秒)</summary> |
| `SlowTapInteraction(float minDuration = 0.5f) : base("SlowTap")` | 262 |  |
| `override InteractionResult Process(EnhancedInputAction action, float controlValue, float deltaTime)` | 267 |  |
| `override void Reset()` | 301 |  |

#### `YamaEngine.Input.Enhanced.MultiTapInteraction`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputInteractionSystem.cs:317`
- 继承/泛型尾缀：`: InputInteraction`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 多次点击交互 —— 在 TapInterval 时间内连续点击 TapCount 次才触发 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TapCount` | 320 | summary>需要点击的次数</summary> |
| `float TapInterval` | 323 | summary>两次点击的最大间隔 (秒)</summary> |
| `float MaxTapDuration` | 326 | summary>单次点击的最大持续时间 (秒)</summary> |
| `MultiTapInteraction(int tapCount = 2, float tapInterval = 0.4f) : base("MultiTap")` | 333 |  |
| `override InteractionResult Process(EnhancedInputAction action, float controlValue, float deltaTime)` | 339 |  |
| `override void Reset()` | 394 |  |

#### `YamaEngine.Input.Enhanced.WaitInteraction`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputInteractionSystem.cs:412`
- 继承/泛型尾缀：`: InputInteraction`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 等待交互 —— 按下后等待指定 Duration，然后直接触发 / 类似 HoldInteraction 但没有持续触发，只触发一次

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Duration` | 415 | summary>等待时间 (秒)</summary> |
| `bool BlockDuringWait` | 418 | summary>等待期间是否阻止其他交互</summary> |
| `WaitInteraction(float duration = 1.0f) : base("Wait")` | 423 |  |
| `override InteractionResult Process(EnhancedInputAction action, float controlValue, float deltaTime)` | 428 |  |
| `override void Reset()` | 464 |  |

### 源文件 `YamaEngine/Input/InputModifierSystem.cs`

该文件 1118 行；下列 18 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Input.Enhanced.InputModifier`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入修改器基类 —— 在绑定值传递给动作之前对值进行变换 / 修改器管线：绑定原始值 → 修改器1 → 修改器2 → ... → 最终值

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 17 | summary>修改器名称 (用于序列化和调试)</summary> |
| `bool Enabled` | 20 | summary>是否启用</summary> |
| `abstract float ProcessValue(float value)` | 23 | summary>处理 float 值</summary> |
| `virtual Vector2 ProcessValue(Vector2 value)` | 26 | summary>处理 Vector2 值 (可选重写)</summary> |
| `virtual Vector3 ProcessValue(Vector3 value)` | 32 | summary>处理 Vector3 值 (可选重写)</summary> |
| `InputModifier(string name = "Modifier")` | 37 |  |

#### `YamaEngine.Input.Enhanced.HoldModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:51`
- 继承/泛型尾缀：`: InputModifier`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 按住修改器 —— 只有按住时间超过 HoldTime 阈值时，值才通过 / 按住不足阈值时返回 0

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float HoldTime` | 54 | summary>需要按住的持续时间 (秒)</summary> |
| `float CurrentHoldTime` | 58 |  |
| `bool IsWaiting` | 62 |  |
| `HoldModifier(float holdTime = 0.2f) : base("Hold")` | 64 |  |
| `override float ProcessValue(float value)` | 69 |  |
| `override Vector2 ProcessValue(Vector2 value)` | 75 |  |
| `override Vector3 ProcessValue(Vector3 value)` | 81 |  |

#### `YamaEngine.Input.Enhanced.TapModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:96`
- 继承/泛型尾缀：`: InputModifier`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 点击修改器 —— 只有短按时值才通过，长按则取消 / 按住超过 MaxDuration 时值变为 0

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxDuration` | 99 | summary>最大按住时间 (秒)，超过则视为长按</summary> |
| `float CurrentHoldTime` | 103 |  |
| `bool IsTimedOut` | 107 |  |
| `TapModifier(float maxDuration = 0.3f) : base("Tap")` | 109 |  |
| `override float ProcessValue(float value)` | 114 |  |

#### `YamaEngine.Input.Enhanced.DoubleTapModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:128`
- 继承/泛型尾缀：`: InputModifier`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 双击修改器 —— 只有在短时间内连续两次点击时值才通过 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxInterval` | 131 | summary>两次点击之间的最大间隔 (秒)</summary> |
| `float FirstTapTime` | 135 |  |
| `bool DoubleTapCompleted` | 139 |  |
| `float CurrentTime` | 143 |  |
| `bool HasFirstTap` | 147 |  |
| `DoubleTapModifier(float maxInterval = 0.4f) : base("DoubleTap")` | 149 |  |
| `void RecordTap(float currentTime)` | 155 | summary>记录一次点击</summary> |
| `void Reset()` | 180 | summary>重置双击状态</summary> |
| `override float ProcessValue(float value)` | 186 |  |

#### `YamaEngine.Input.Enhanced.PressModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:201`
- 继承/泛型尾缀：`: InputModifier`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 长按修改器 —— 按住超过 PressTime 后才产生非零值 / 在 PressTime 之前值保持为 0，之后值正常通过

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float PressTime` | 204 | summary>需要按住的持续时间 (秒) 才触发</summary> |
| `float CurrentHoldTime` | 208 |  |
| `bool IsPressed` | 212 |  |
| `bool JustPressed` | 216 |  |
| `PressModifier(float pressTime = 0.5f) : base("Press")` | 218 |  |
| `override float ProcessValue(float value)` | 223 |  |
| `override Vector2 ProcessValue(Vector2 value)` | 237 |  |
| `override Vector3 ProcessValue(Vector3 value)` | 243 |  |

#### `YamaEngine.Input.Enhanced.DeadZoneType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:257`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 死区类型 / /summary>

#### `YamaEngine.Input.Enhanced.DeadZoneModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:271`
- 继承/泛型尾缀：`: InputModifier`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 死区修改器 —— 过滤摇杆/扳机的微小偏移 / 支持内死区、外死区以及死区内的曲线映射

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DeadZoneType Type` | 274 | summary>死区类型</summary> |
| `float Min` | 277 | summary>最小值 (内死区半径/下限)</summary> |
| `float Max` | 280 | summary>最大值 (外死区/上限)</summary> |
| `bool Radial` | 283 | summary>是否对 Vector2 使用径向死区 (否则分别对每个分量应用)</summary> |
| `DeadZoneModifier(float min = 0.1f, float max = 1.0f, DeadZoneType type = DeadZoneType.Inner)` | 285 |  |
| `override float ProcessValue(float value)` | 293 |  |
| `override Vector2 ProcessValue(Vector2 value)` | 318 |  |
| `override Vector3 ProcessValue(Vector3 value)` | 343 |  |

#### `YamaEngine.Input.Enhanced.ScaleModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:375`
- 继承/泛型尾缀：`: InputModifier`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 缩放修改器 —— 将输入值乘以一个系数 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Factor` | 378 | summary>缩放系数</summary> |
| `bool Uniform` | 381 | summary>是否对 Vector 使用统一缩放 (true) 或分别缩放各分量 (false)</summary> |
| `Vector3 PerAxisFactor` | 384 | summary>分别缩放各分量的系数 (仅当 Uniform == false 时使用)</summary> |
| `ScaleModifier(float factor = 1.0f) : base("Scale")` | 386 |  |
| `ScaleModifier(float x, float y, float z) : base("Scale")` | 391 |  |
| `override float ProcessValue(float value)` | 397 |  |
| `override Vector2 ProcessValue(Vector2 value)` | 402 |  |
| `override Vector3 ProcessValue(Vector3 value)` | 410 |  |

#### `YamaEngine.Input.Enhanced.InvertModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:426`
- 继承/泛型尾缀：`: InputModifier`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 反转修改器 —— 取反输入值 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool InvertX` | 429 | summary>是否反转 X (或一维值)</summary> |
| `bool InvertY` | 431 | summary>是否反转 Y</summary> |
| `bool InvertZ` | 433 | summary>是否反转 Z</summary> |
| `InvertModifier(bool invertX = true, bool invertY = false, bool invertZ = false) : base("Invert")` | 435 |  |
| `override float ProcessValue(float value)` | 442 |  |
| `override Vector2 ProcessValue(Vector2 value)` | 447 |  |
| `override Vector3 ProcessValue(Vector3 value)` | 456 |  |

#### `YamaEngine.Input.Enhanced.SwizzleModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:475`
- 继承/泛型尾缀：`: InputModifier`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 分量重排修改器 —— 重新排列向量的分量顺序 / 例如将摇杆的 XY→YX 实现反转 X/Y 轴映射

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Order` | 483 | summary> |
| `SwizzleModifier(string order = "XY") : base("Swizzle")` | 485 |  |
| `override float ProcessValue(float value)` | 515 |  |
| `override Vector2 ProcessValue(Vector2 value)` | 533 |  |
| `override Vector3 ProcessValue(Vector3 value)` | 548 |  |

#### `YamaEngine.Input.Enhanced.SwizzleModifierV2`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:617`
- 继承/泛型尾缀：`: InputModifier`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 简化版分量重排修改器 —— 直接指定输出各分量来源 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int OutputX` | 620 | summary>输出 X 分量来源: 0=X, 1=Y, 2=Z, -1=反转X, -2=反转Y, -3=反转Z</summary> |
| `int OutputY` | 622 | summary>输出 Y 分量来源</summary> |
| `int OutputZ` | 624 | summary>输出 Z 分量来源</summary> |
| `SwizzleModifierV2(int outX = 0, int outY = 1, int outZ = 2) : base("SwizzleV2")` | 626 |  |
| `override float ProcessValue(float value)` | 644 |  |
| `override Vector2 ProcessValue(Vector2 value)` | 650 |  |
| `override Vector3 ProcessValue(Vector3 value)` | 657 |  |

#### `YamaEngine.Input.Enhanced.SmoothAlgorithm`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:671`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 平滑算法类型 / /summary>

#### `YamaEngine.Input.Enhanced.SmoothModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:685`
- 继承/泛型尾缀：`: InputModifier`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 平滑修改器 —— 对输入值进行时间维度的平滑滤波 / 用于消除摇杆抖动或实现缓动效果

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SmoothAlgorithm Algorithm` | 688 | summary>平滑算法</summary> |
| `float SmoothingFactor` | 691 | summary>平滑因子 (EMA 的 alpha, 0~1, 越小越平滑)</summary> |
| `int SampleCount` | 694 | summary>采样帧数 (用于移动平均)</summary> |
| `SmoothModifier(float smoothingFactor = 0.15f, SmoothAlgorithm algorithm = SmoothAlgorithm.Exponential)` | 712 |  |
| `SmoothModifier(int sampleCount, SmoothAlgorithm algorithm = SmoothAlgorithm.WeightedAverage)` | 719 |  |
| `override float ProcessValue(float value)` | 726 |  |
| `override Vector2 ProcessValue(Vector2 value)` | 767 |  |
| `override Vector3 ProcessValue(Vector3 value)` | 808 |  |
| `void Reset()` | 850 | summary>重置平滑状态</summary> |

#### `YamaEngine.Input.Enhanced.ClampModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:869`
- 继承/泛型尾缀：`: InputModifier`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 裁剪修改器 —— 将输入值限制在指定范围内 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MinValue` | 872 | summary>最小值</summary> |
| `float MaxValue` | 874 | summary>最大值</summary> |
| `bool PerAxis` | 877 | summary>是否对每个分量分别裁剪</summary> |
| `ClampModifier(float min = -1f, float max = 1f) : base("Clamp")` | 879 |  |
| `override float ProcessValue(float value)` | 885 |  |
| `override Vector2 ProcessValue(Vector2 value)` | 890 |  |
| `override Vector3 ProcessValue(Vector3 value)` | 899 |  |

#### `YamaEngine.Input.Enhanced.CustomModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:917`
- 继承/泛型尾缀：`: InputModifier`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 自定义修改器 —— 允许用户通过委托定义自己的值变换逻辑 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Func<float, float> ProcessFloat` | 920 | summary>自定义 float 处理委托</summary> |
| `Func<Vector2, Vector2> ProcessVector2` | 923 | summary>自定义 Vector2 处理委托</summary> |
| `Func<Vector3, Vector3> ProcessVector3` | 926 | summary>自定义 Vector3 处理委托</summary> |
| `CustomModifier(Func<float, float> processFloat) : base("Custom")` | 928 |  |
| `CustomModifier(string name, Func<float, float> processFloat) : base(name)` | 933 |  |
| `CustomModifier(` | 938 |  |
| `override float ProcessValue(float value)` | 948 |  |
| `override Vector2 ProcessValue(Vector2 value)` | 953 |  |
| `override Vector3 ProcessValue(Vector3 value)` | 958 |  |

#### `YamaEngine.Input.Enhanced.ModifierPipeline`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:972`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 修改器管线 —— 链式组合多个修改器，按顺序执行 / 值流: input → modifier[0] → modifier[1] → ... → modifier[N] → output

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<InputModifier> Modifiers` | 975 | summary>修改器列表 (按执行顺序)</summary> |
| `string Name` | 978 | summary>管线名称</summary> |
| `ModifierPipeline()` | 980 |  |
| `ModifierPipeline(string name)` | 982 |  |
| `ModifierPipeline Add(InputModifier modifier)` | 988 | summary>添加修改器到管线末尾 (链式调用)</summary> |
| `ModifierPipeline Insert(int index, InputModifier modifier)` | 995 | summary>在指定位置插入修改器</summary> |
| `bool Remove(InputModifier modifier)` | 1002 | summary>移除修改器</summary> |
| `void Clear()` | 1005 | summary>清空所有修改器</summary> |
| `float Process(float value)` | 1008 | summary>处理 float 值</summary> |
| `Vector2 Process(Vector2 value)` | 1019 | summary>处理 Vector2 值</summary> |
| `Vector3 Process(Vector3 value)` | 1030 | summary>处理 Vector3 值</summary> |
| `void ResetAll()` | 1041 | summary>重置所有修改器的运行时状态</summary> |

#### `YamaEngine.Input.Enhanced.CurveModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:1061`
- 继承/泛型尾缀：`: InputModifier`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 四次方曲线修改器 —— 应用 gamma 曲线使摇杆输入更线性 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Exponent` | 1064 | summary>曲线指数 (1=线性, <1=向中间集中, >1=向两端集中)</summary> |
| `CurveModifier(float exponent = 1.0f) : base("Curve")` | 1066 |  |
| `override float ProcessValue(float value)` | 1071 |  |
| `override Vector2 ProcessValue(Vector2 value)` | 1077 |  |
| `override Vector3 ProcessValue(Vector3 value)` | 1086 |  |

#### `YamaEngine.Input.Enhanced.StepModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputModifierSystem.cs:1099`
- 继承/泛型尾缀：`: InputModifier`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 步进修改器 —— 将连续值量化为离散等级 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Steps` | 1102 | summary>步进数量 (离散等级数)</summary> |
| `StepModifier(int steps = 4) : base("Step")` | 1104 |  |
| `override float ProcessValue(float value)` | 1109 |  |

### 源文件 `YamaEngine/Input/InputProcessorSystem.cs`

该文件 423 行；下列 8 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Input.Enhanced.InputProcessor`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Input/InputProcessorSystem.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入处理器基类 —— 全局输入后处理 / 处理器在修改器之后、动作状态机之前对值进行变换

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 18 | summary>处理器名称</summary> |
| `int Priority` | 21 | summary>执行优先级 (数值越小越先执行，默认 0)</summary> |
| `bool Enabled` | 24 | summary>是否启用</summary> |
| `InputProcessor(string name = "Processor")` | 26 |  |
| `abstract float Process(float value)` | 32 | summary>处理 float 值</summary> |
| `virtual Vector2 Process(Vector2 value)` | 35 | summary>处理 Vector2 值 (可选重写)</summary> |
| `virtual Vector3 Process(Vector3 value)` | 41 | summary>处理 Vector3 值 (可选重写)</summary> |

#### `YamaEngine.Input.Enhanced.DeadzoneProcessor`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputProcessorSystem.cs:54`
- 继承/泛型尾缀：`: InputProcessor`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 全局死区处理器 —— 对所有输入值应用死区过滤 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Min` | 57 | summary>内死区半径 (低于此值归零)</summary> |
| `float Max` | 60 | summary>外死区 (高于此值裁剪)</summary> |
| `bool Radial` | 63 | summary>是否使用径向死区</summary> |
| `DeadzoneProcessor(float min = 0.1f, float max = 1.0f, bool radial = true) : base("Deadzone")` | 65 |  |
| `override float Process(float value)` | 72 |  |
| `override Vector2 Process(Vector2 value)` | 82 |  |
| `override Vector3 Process(Vector3 value)` | 97 |  |

#### `YamaEngine.Input.Enhanced.NormalizeProcessor`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputProcessorSystem.cs:120`
- 继承/泛型尾缀：`: InputProcessor`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 归一化处理器 —— 将值归一化到 [-1, 1] 范围 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool PreserveSign` | 123 | summary>是否保持符号 (正/负)</summary> |

#### `YamaEngine.Input.Enhanced.NormalizeMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputProcessorSystem.cs:126`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>归一化模式</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NormalizeMode Mode` | 137 | summary>归一化模式</summary> |
| `NormalizeProcessor() : base("Normalize")` | 139 |  |
| `NormalizeProcessor(NormalizeMode mode) : base("Normalize")` | 141 |  |
| `override float Process(float value)` | 146 |  |
| `override Vector2 Process(Vector2 value)` | 160 |  |
| `override Vector3 Process(Vector3 value)` | 171 |  |

#### `YamaEngine.Input.Enhanced.ScaleProcessor`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputProcessorSystem.cs:190`
- 继承/泛型尾缀：`: InputProcessor`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 全局缩放处理器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Factor` | 193 | summary>缩放系数</summary> |
| `bool Uniform` | 196 | summary>是否对 Vector 使用统一缩放</summary> |
| `Vector3 PerAxisFactor` | 199 | summary>各分量缩放系数</summary> |
| `ScaleProcessor(float factor = 1.0f) : base("Scale")` | 201 |  |
| `ScaleProcessor(float x, float y, float z) : base("Scale")` | 206 |  |
| `override float Process(float value)` | 212 |  |
| `override Vector2 Process(Vector2 value)` | 217 |  |
| `override Vector3 Process(Vector3 value)` | 225 |  |

#### `YamaEngine.Input.Enhanced.InvertProcessor`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputProcessorSystem.cs:239`
- 继承/泛型尾缀：`: InputProcessor`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 全局反转处理器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool InvertX` | 242 | summary>是否反转 X/一维值</summary> |
| `bool InvertY` | 244 | summary>是否反转 Y</summary> |
| `bool InvertZ` | 246 | summary>是否反转 Z</summary> |
| `InvertProcessor(bool invertX = true) : base("Invert")` | 248 |  |
| `InvertProcessor(bool invertX, bool invertY, bool invertZ) : base("Invert")` | 253 |  |
| `override float Process(float value)` | 260 |  |
| `override Vector2 Process(Vector2 value)` | 265 |  |
| `override Vector3 Process(Vector3 value)` | 271 |  |

#### `YamaEngine.Input.Enhanced.SmoothProcessor`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputProcessorSystem.cs:285`
- 继承/泛型尾缀：`: InputProcessor`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 全局平滑处理器 —— 对所有输入值应用时间维度的平滑 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SmoothingFactor` | 288 | summary>平滑因子 (EMA alpha, 0~1)</summary> |
| `SmoothProcessor(float smoothingFactor = 0.2f) : base("Smooth")` | 299 |  |
| `override float Process(float value)` | 304 |  |
| `override Vector2 Process(Vector2 value)` | 312 |  |
| `override Vector3 Process(Vector3 value)` | 320 |  |
| `void ResetSmooth()` | 329 | summary>重置平滑状态</summary> |

#### `YamaEngine.Input.Enhanced.ProcessorPipeline`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputProcessorSystem.cs:346`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 处理器管线 —— 按优先级顺序执行多个处理器 / 值流: input → processor[0](priority=0) → processor[1](priority=1) → ... → output

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<InputProcessor> Processors` | 349 | summary>处理器列表 (已按优先级排序)</summary> |
| `string Name` | 352 | summary>管线名称</summary> |
| `ProcessorPipeline()` | 354 |  |
| `ProcessorPipeline(string name)` | 356 |  |
| `void Add(InputProcessor processor)` | 362 | summary>添加处理器并自动排序</summary> |
| `bool Remove(InputProcessor processor)` | 369 | summary>移除处理器</summary> |
| `void Clear()` | 372 | summary>清空所有处理器</summary> |
| `float Process(float value)` | 380 | summary>处理 float 值</summary> |
| `Vector2 Process(Vector2 value)` | 391 | summary>处理 Vector2 值</summary> |
| `Vector3 Process(Vector3 value)` | 402 | summary>处理 Vector3 值</summary> |
| `void ResetAll()` | 413 | summary>重置所有处理器的运行时状态</summary> |

### 源文件 `YamaEngine/Input/InputRebindingReal.cs`

该文件 1013 行；下列 7 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text`, `System.Text.Json`

#### `YamaEngine.Input.ControlSchemeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputRebindingReal.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>控制方案类型</summary>

#### `YamaEngine.Input.ControlScheme`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputRebindingReal.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>控制方案 - 定义一组兼容的输入设备</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 43 | summary>方案名称</summary> |
| `ControlSchemeType Type` | 46 | summary>方案类型</summary> |
| `List<InputDeviceTypeReal> RequiredDevices` | 49 | summary>兼容的设备类型</summary> |
| `string DisplayName` | 52 | summary>方案标签（用于UI显示）</summary> |
| `string IconName` | 55 | summary>方案图标名称</summary> |
| `bool IsDeviceCompatible(InputDeviceTypeReal deviceType)` | 58 | summary>检查设备是否兼容此方案</summary> |
| `bool IsSatisfiedBy(IEnumerable<InputDeviceTypeReal> availableDevices)` | 64 | summary>检查一组设备是否满足方案要求</summary> |
| `static readonly ControlScheme KeyboardAndMouse = new()` | 71 | summary>预定义控制方案</summary> |
| `static readonly ControlScheme Gamepad = new()` | 80 |  |
| `static readonly ControlScheme Touch = new()` | 89 |  |
| `static readonly ControlScheme SwitchPro = new()` | 98 |  |
| `static readonly ControlScheme DualSense = new()` | 107 |  |
| `static ControlScheme[] GetAllSchemes()` | 117 | summary>获取所有预定义方案</summary> |

#### `YamaEngine.Input.BindingRecord`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputRebindingReal.cs:128`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>绑定记录（持久化用）</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ActionName` | 131 | summary>动作名称</summary> |
| `List<string> BindingPaths` | 134 | summary>绑定路径列表</summary> |
| `string ControlScheme` | 137 | summary>控制方案</summary> |
| `List<ProcessorConfig> ProcessorConfigs` | 140 | summary>处理器配置</summary> |
| `bool OverrideDefaults` | 143 | summary>是否覆盖默认绑定</summary> |

#### `YamaEngine.Input.ProcessorConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputRebindingReal.cs:147`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>处理器配置（序列化用）</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TypeName` | 149 |  |
| `Dictionary<string, float> Parameters` | 150 |  |

#### `YamaEngine.Input.RebindState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputRebindingReal.cs:158`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>重绑定状态</summary>

#### `YamaEngine.Input.RebindUIData`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputRebindingReal.cs:169`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>重绑定UI辅助数据</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ActionName` | 172 | summary>动作名称</summary> |
| `string CurrentBindingDisplay` | 175 | summary>当前绑定路径（用于显示）</summary> |
| `string DetectedBindingDisplay` | 178 | summary>新检测到的绑定（用于高亮确认）</summary> |
| `bool IsWaiting` | 181 | summary>等待中（用于UI高亮闪烁）</summary> |
| `RebindState State` | 184 | summary>当前状态</summary> |
| `float RemainingTimeout` | 187 | summary>剩余超时秒数</summary> |
| `bool IsTimedOut` | 190 | summary>是否超时</summary> |

#### `YamaEngine.Input.InputRebindingReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputRebindingReal.cs:201`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：30
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 真实输入重绑定系统 / 支持运行时重绑定、持久化保存/加载、默认绑定管理

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RebindState State` | 216 | summary>当前重绑定状态</summary> |
| `string CurrentRebindAction` | 219 | summary>当前正在重绑定的动作名称</summary> |
| `float RebindTimeout` | 222 | summary>重绑定超时设置（秒）</summary> |
| `event Action<RebindState, string>? OnStateChanged` | 229 | summary>状态变化事件</summary> |
| `event Action<string, string, string>? OnBindingChanged` | 232 | summary>绑定变更事件</summary> |
| `event Action<string>? OnBindingReset` | 235 | summary>绑定重置事件</summary> |
| `InputRebindingReal()` | 238 | summary>构造函数</summary> |
| `void RegisterActionMap(InputActionMapReal actionMap)` | 248 | summary>注册动作映射</summary> |
| `bool UnregisterActionMap(string name)` | 260 | summary>注销动作映射</summary> |
| `void StartRebind(string actionName, string controlScheme = "KeyboardAndMouse")` | 271 | summary> |
| `void OnInputEvent(in InputEvent evt)` | 300 | summary> |
| `void CancelRebind()` | 332 | summary>取消重绑定</summary> |
| `void ConfirmRebind()` | 347 | summary>确认检测到的绑定（需要二次确认时使用）</summary> |
| `void UpdateRebind(float deltaTime)` | 355 | summary>更新重绑定超时</summary> |
| `void ApplyBinding(string actionName, string newBindingPath)` | 377 | summary> |
| `void ApplyBinding(string actionName, string newBindingPath, string controlScheme)` | 419 | summary>应用绑定（指定确切方案）</summary> |
| `void ResetToDefault(string actionName, string? controlScheme = null)` | 430 | summary> |
| `void ResetAllBindings()` | 474 | summary>重置所有绑定为默认</summary> |
| `void SaveBindings(string filePath)` | 515 | summary> |
| `bool LoadBindings(string filePath)` | 543 | summary> |
| `void SaveToPlayerPrefs(string prefix = "InputBindings_")` | 601 | summary> |
| `void LoadFromPlayerPrefs(string prefix = "InputBindings_")` | 616 | summary>从PlayerPrefs模拟加载绑定</summary> |
| `string GetBindingPath(string actionName, string controlScheme = "")` | 654 | summary>获取动作的当前绑定路径</summary> |
| `string[] GetAllBindingPaths(string actionName)` | 675 | summary>获取动作的所有绑定路径</summary> |
| `List<BindingRecord> GetSchemeBindings(string schemeName)` | 682 | summary>获取控制方案的所有绑定记录</summary> |
| `IReadOnlyDictionary<string, BindingRecord> GetAllCustomBindings()` | 689 | summary>获取所有自定义绑定记录</summary> |
| `RebindUIData GetRebindUIData(string actionName)` | 695 | summary> |
| `static string FormatBindingForDisplay(string bindingPath)` | 731 | summary>格式化绑定路径用于UI显示</summary> |
| `static void SavePlayerPrefsToFile(string filePath)` | 981 | summary>保存PlayerPrefs到文件</summary> |
| `static void LoadPlayerPrefsFromFile(string filePath)` | 992 | summary>从文件加载PlayerPrefs</summary> |

### 源文件 `YamaEngine/Input/InputRebindingSystem.cs`

该文件 459 行；下列 7 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Input.Enhanced.ControlScheme`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputRebindingSystem.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 控制方案 —— 定义一套绑定配置，适用于特定输入设备组合 / 类似 Unity 的 Control Scheme 或 UE 的 Input Mapping

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 16 | summary>方案名称</summary> |
| `string DisplayName` | 19 | summary>显示名称</summary> |
| `string Description` | 22 | summary>方案描述</summary> |
| `List<string> RequiredDeviceTypes` | 25 | summary>需要的设备类型列表 (如 "Keyboard", "Mouse", "Gamepad")</summary> |
| `List<BindingOverride> BindingOverrides` | 28 | summary>此方案的绑定覆盖列表</summary> |
| `bool IsDefault` | 31 | summary>是否为默认方案</summary> |
| `ControlScheme(string name, string? displayName = null)` | 33 |  |
| `ControlScheme AddRequiredDevice(string deviceType)` | 40 | summary>添加需要的设备类型</summary> |
| `ControlScheme AddBindingOverride(BindingOverride bindingOverride)` | 48 | summary>添加绑定覆盖</summary> |
| `bool RemoveBindingOverride(BindingOverride bindingOverride)` | 55 | summary>移除绑定覆盖</summary> |
| `BindingOverride? FindOverride(string actionMap, string actionName)` | 58 | summary>查找指定动作的覆盖绑定</summary> |

#### `YamaEngine.Input.Enhanced.InputRebinding`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputRebindingSystem.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入重绑定操作 —— 记录一次绑定更改 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EnhancedInputAction? Action` | 79 | summary>目标动作</summary> |
| `int BindingIndex` | 82 | summary>目标绑定索引</summary> |
| `string? NewBindingPath` | 85 | summary>新绑定路径</summary> |
| `string? OldBindingPath` | 88 | summary>旧绑定路径 (备份)</summary> |
| `string? ControlScheme` | 91 | summary>适用的控制方案 (null = 全局)</summary> |
| `bool IsComplete` | 94 | summary>重绑定是否已完成</summary> |
| `float CompleteTime` | 97 | summary>完成时间</summary> |
| `event Action<InputRebinding>? OnComplete` | 100 | summary>完成回调</summary> |
| `InputRebinding(EnhancedInputAction action, int bindingIndex, string newBindingPath, string? controlScheme = null)` | 102 |  |
| `void Apply()` | 111 | summary>执行重绑定</summary> |
| `void Revert()` | 124 | summary>撤销重绑定 (恢复原绑定)</summary> |

#### `YamaEngine.Input.Enhanced.InputRebindingContext`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputRebindingSystem.cs:142`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入重绑定上下文 —— 管理重绑定操作的完整生命周期 / 包括等待用户输入、超时、取消等

#### `YamaEngine.Input.Enhanced.RebindingState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputRebindingSystem.cs:145`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>重绑定状态</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RebindingState State` | 160 | summary>当前状态</summary> |
| `EnhancedInputAction? TargetAction` | 163 | summary>目标动作</summary> |
| `int TargetBindingIndex` | 166 | summary>目标绑定索引 (-1 = 自动选择)</summary> |
| `float Timeout` | 169 | summary>超时时间 (秒, 0 = 无超时)</summary> |
| `float ElapsedTime` | 173 |  |
| `List<string> ExcludedDevices` | 176 | summary>要排除的设备类型 (重绑定时忽略这些设备的输入)</summary> |
| `List<string> ExcludedPaths` | 179 | summary>要排除的绑定路径</summary> |
| `string? ControlScheme` | 182 | summary>适用的控制方案</summary> |
| `event Action<InputRebinding, string>? OnRebound` | 185 | summary>重绑定完成时的回调</summary> |
| `event Action? OnCanceled` | 187 | summary>重绑定取消时的回调</summary> |
| `event Action? OnTimedOut` | 189 | summary>重绑定超时时的回调</summary> |
| `void Start(EnhancedInputAction action, int bindingIndex = -1)` | 194 | summary>开始重绑定操作</summary> |
| `void Complete(string newBindingPath)` | 203 | summary>完成重绑定 (由外部调用，传入检测到的新绑定路径)</summary> |
| `void Cancel()` | 214 | summary>取消重绑定</summary> |
| `void Update(float deltaTime)` | 222 | summary>每帧更新 (用于超时检测)</summary> |
| `InputRebinding? GetCurrentRebinding()` | 237 | summary>获取当前重绑定操作</summary> |

#### `YamaEngine.Input.Enhanced.IRebindingUI`

- 类别：`public interface`
- 声明位置：`YamaEngine/Input/InputRebindingSystem.cs:248`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 重绑定 UI 接口 —— 定义重绑定过程中的 UI 交互 / 实现此接口来创建自定义的重绑定 UI (如按钮提示、进度显示)

#### `YamaEngine.Input.Enhanced.DefaultRebindingUI`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputRebindingSystem.cs:272`
- 继承/泛型尾缀：`: IRebindingUI`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 默认重绑定 UI 实现 (基于日志/控制台输出) / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void ShowPrompt(string actionName, string currentBinding)` | 274 |  |
| `void UpdateProgress(float elapsedTime, float timeout)` | 279 |  |
| `void ShowComplete(string actionName, string newBinding)` | 284 |  |
| `void ShowCanceled(string actionName)` | 289 |  |
| `void ShowTimeout(string actionName)` | 294 |  |
| `void Hide()` | 299 |  |

#### `YamaEngine.Input.Enhanced.InputRebindingManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputRebindingSystem.cs:309`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入重绑定管理器 —— 管理所有重绑定操作、方案切换、存储/加载 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static InputRebindingManager Instance` | 313 | summary>全局单例</summary> |
| `Dictionary<string, ControlScheme> ControlSchemes` | 323 | summary>所有控制方案</summary> |
| `string? ActiveScheme` | 326 | summary>当前活动方案名称</summary> |
| `InputRebindingContext? CurrentContext` | 332 | summary>当前重绑定上下文</summary> |
| `IRebindingUI? UI` | 335 | summary>重绑定 UI</summary> |
| `event Action<string, string>? OnSchemeChanged` | 338 | summary>方案切换事件</summary> |
| `event Action<InputRebinding>? OnRebindingCompleted` | 340 | summary>重绑定完成事件</summary> |
| `InputRebindingManager()` | 342 |  |
| `void AddControlScheme(ControlScheme scheme)` | 345 | summary>添加控制方案</summary> |
| `bool RemoveControlScheme(string name)` | 351 | summary>移除控制方案</summary> |
| `void SwitchScheme(string schemeName)` | 354 | summary>切换控制方案</summary> |
| `InputRebindingContext StartRebinding(EnhancedInputAction action, int bindingIndex = -1, float timeout = 10f)` | 377 | summary>开始重绑定操作</summary> |
| `void CancelRebinding()` | 401 | summary>取消当前重绑定</summary> |
| `bool UndoLastRebinding()` | 409 | summary>撤销最后一次重绑定</summary> |
| `IReadOnlyList<InputRebinding> GetRebindingHistory()` | 420 | summary>获取所有重绑定记录 (用于保存)</summary> |
| `void RestoreDefaults()` | 423 | summary>恢复默认方案绑定 (撤销所有自定义重绑定)</summary> |
| `void Update(float deltaTime)` | 433 | summary>更新 (处理超时)</summary> |
| `IEnumerable<string> GetSchemeNames()` | 439 | summary>获取所有方案名称</summary> |
| `ControlScheme? GetActiveScheme()` | 442 | summary>获取当前活动方案</summary> |
| `ControlScheme? GetDefaultScheme()` | 448 | summary>获取默认方案</summary> |

### 源文件 `YamaEngine/Input/InputSystem.cs`

该文件 509 行；下列 7 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Input.InputKey`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputSystem.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`

#### `YamaEngine.Input.InputAxis`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputSystem.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`

#### `YamaEngine.Input.InputAxisDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputSystem.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`

#### `YamaEngine.Input.InputAction`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputSystem.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Input`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 48 |  |
| `string Category` | 49 |  |
| `string Description` | 50 |  |
| `List<(InputKey key, InputKey[] modifiers)> KeyBindings = new()` | 51 |  |
| `List<(InputAxis axis, InputAxisDirection dir, float threshold)> AxisBindings = new()` | 52 |  |
| `bool IsPressed` | 53 |  |
| `bool WasPressed` | 54 |  |
| `bool IsReleased` | 55 |  |
| `float HoldTime` | 56 |  |
| `float Value` | 57 |  |
| `Vector2 AxisValue` | 58 |  |
| `event Action OnPressed` | 59 |  |
| `event Action OnReleased` | 60 |  |
| `event Action<float> OnHeld` | 61 |  |
| `event Action<Vector2> OnAxisChanged` | 62 |  |
| `InputAction(string name, string category = "Default", string description = "")` | 64 |  |
| `InputAction BindKey(InputKey key, params InputKey[] modifiers)` | 71 |  |
| `InputAction BindAxis(InputAxis axis, InputAxisDirection dir = InputAxisDirection.Positive, float threshold = 0.5f)` | 77 |  |

#### `YamaEngine.Input.InputContext`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputSystem.cs:112`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Input`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 114 |  |
| `bool IsActive` | 115 |  |
| `bool BlocksInput` | 116 |  |
| `readonly Dictionary<string, InputAction> Actions = new()` | 117 |  |
| `event Action<InputAction> OnActionTriggered` | 118 |  |
| `InputContext(string name, bool blocksInput = false)` | 120 |  |
| `InputAction RegisterAction(string name, string category = "Default", string description = "")` | 126 |  |
| `InputAction GetAction(string name)` | 133 |  |
| `bool TryGetAction(string name, out InputAction action)` | 138 |  |

#### `YamaEngine.Input.InputMappingProfile`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputSystem.cs:187`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Input`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 189 |  |
| `string DisplayName` | 190 |  |
| `readonly Dictionary<string, List<(InputKey key, InputKey[] modifiers)>> KeyOverrides = new()` | 191 |  |
| `readonly Dictionary<string, List<(InputAxis axis, InputAxisDirection dir, float threshold)>> AxisOverrides = new()` | 192 |  |

#### `YamaEngine.Input.InputSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputSystem.cs:195`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：39
- 命名空间：`YamaEngine.Input`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 MousePosition` | 205 |  |
| `Vector2 MouseDelta` | 206 |  |
| `Vector2 MouseWheelDelta` | 207 |  |
| `int WindowWidth` | 208 |  |
| `int WindowHeight` | 209 |  |
| `float MouseSensitivity = 0.002f` | 210 |  |
| `float WheelSensitivity = 0.1f` | 211 |  |
| `bool MouseInViewport` | 212 |  |
| `bool IsMouseCaptured` | 213 |  |
| `InputContext DefaultContext` | 215 |  |
| `InputContext EditorContext` | 216 |  |
| `InputContext GameplayContext` | 217 |  |
| `InputContext UIContext` | 218 |  |
| `event Action<InputKey> OnKeyPressed` | 220 |  |
| `event Action<InputKey> OnKeyReleased` | 221 |  |
| `event Action<Vector2> OnMouseMoved` | 222 |  |
| `InputSystem()` | 224 |  |
| `void Initialize()` | 240 | summary>初始化输入系统 (加载默认绑定与设备)。</summary> |
| `void Update(float deltaTime)` | 311 |  |
| `void SetKeyDown(InputKey key)` | 331 |  |
| `void SetKeyUp(InputKey key)` | 338 |  |
| `bool IsKeyDown(InputKey key)` | 344 |  |
| `bool IsKeyPressed(InputKey key)` | 349 |  |
| `bool IsKeyReleased(InputKey key)` | 356 |  |
| `void SetAxis(InputAxis axis, float value)` | 363 |  |
| `float GetAxis(InputAxis axis)` | 368 |  |
| `Vector2 GetMovementVector()` | 373 |  |
| `Vector2 GetLookVector()` | 384 |  |
| `bool IsActionPressed(string contextName, string actionName)` | 392 |  |
| `List<InputContext> GetAllContexts()` | 402 |  |
| `List<string> GetAllActionNames()` | 404 |  |
| `void LoadProfile(InputMappingProfile profile)` | 413 |  |
| `InputMappingProfile GetCurrentProfile()` | 436 |  |
| `void ClearAllInput()` | 441 |  |
| `void SetViewportFocus(bool hasFocus)` | 449 |  |
| `void UpdateMousePosition(float x, float y, float dx, float dy, int width, int height)` | 455 |  |
| `void UpdateMouseWheel(float delta)` | 467 |  |
| `string GetKeyDisplayName(InputKey key)` | 474 |  |
| `void Dispose()` | 504 | summary>释放输入系统资源。</summary> |

### 源文件 `YamaEngine/Input/InputSystemReal.cs`

该文件 1453 行；下列 21 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Text`

#### `YamaEngine.Input.InputDeviceTypeReal`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>输入设备类型</summary>

#### `YamaEngine.Input.KeyState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>键位状态</summary>

#### `YamaEngine.Input.ButtonState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>按钮状态</summary>

#### `YamaEngine.Input.MouseButtonReal`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>鼠标按钮</summary>

#### `YamaEngine.Input.GamepadButton`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>手柄按钮</summary>

#### `YamaEngine.Input.TouchPhase`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:89`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>触点Phase</summary>

#### `YamaEngine.Input.MouseLockState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:100`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>鼠标锁定状态</summary>

#### `YamaEngine.Input.SensorType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>传感器类型</summary>

#### `YamaEngine.Input.InputDeviceReal`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:124`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>输入设备基类</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 126 |  |
| `InputDeviceTypeReal DeviceType` | 127 |  |
| `bool IsConnected` | 128 |  |
| `long LastUpdateTick` | 129 |  |
| `int DeviceId` | 130 |  |
| `abstract void Update()` | 133 | summary>更新设备状态（每帧调用）</summary> |

#### `YamaEngine.Input.KeyboardDevice`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:144`
- 继承/泛型尾缀：`: InputDeviceReal`
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 键盘设备 - 102+键位状态追踪 / 支持单键检测/组合键/文本输入/IME组合

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int MaxKeyCount = 256` | 147 | summary>最大键位数量（覆盖所有常用键）</summary> |
| `event Action<string>? OnTextInput` | 207 | summary>文本输入事件</summary> |
| `event Action<int>? OnKeyDown` | 209 | summary>键位按下事件</summary> |
| `event Action<int>? OnKeyUp` | 211 | summary>键位释放事件</summary> |
| `KeyboardDevice()` | 213 |  |
| `void SetKeyDown(int keyCode)` | 222 | summary>设置键位按下（由平台层调用）</summary> |
| `void SetKeyUp(int keyCode)` | 229 | summary>设置键位释放（由平台层调用）</summary> |
| `void InputTextCharacter(char c)` | 236 | summary>输入文本字符</summary> |
| `void BeginIMEComposition(string text)` | 244 | summary>IME组合开始</summary> |
| `void UpdateIMEComposition(string text)` | 251 | summary>IME组合更新</summary> |
| `void EndIMEComposition(string finalText)` | 257 | summary>IME组合结束</summary> |
| `void CancelIMEComposition()` | 269 | summary>取消IME组合</summary> |
| `bool IsKeyDown(int keyCode)` | 276 | summary>检查键位是否按住中</summary> |
| `bool IsKeyUp(int keyCode)` | 283 | summary>检查键位是否释放</summary> |
| `bool IsKeyPressed(int keyCode)` | 290 | summary>检查键位是否刚按下（当前帧按下 && 上一帧未按下）</summary> |
| `bool IsKeyReleased(int keyCode)` | 297 | summary>检查键位是否刚释放（当前帧释放 && 上一帧按下）</summary> |
| `KeyState GetKeyState(int keyCode)` | 304 | summary>获取键位详细状态</summary> |
| `bool IsKeyCombo(int keyCode, bool requireShift = false,` | 314 | summary>检查修饰键组合（如 Ctrl+C）</summary> |
| `string GetTextInput()` | 331 | summary>获取当前帧输入的文本</summary> |
| `string GetIMEComposition()` | 339 | summary>获取IME组合文本</summary> |
| `bool AnyKeyDown()` | 342 | summary>检查是否有任何键按下</summary> |
| `int[] GetPressedKeys()` | 352 | summary>获取所有按下的键位</summary> |
| `static int GetKeyCode(string keyName)` | 363 | summary>根据名称获取键位代码</summary> |
| `static string GetKeyName(int keyCode)` | 369 | summary>获取键位名称</summary> |
| `override void Update()` | 375 | summary>每帧更新 - 保存当前状态为上一帧状态</summary> |
| `void ResetAllKeys()` | 392 | summary>重置所有键位状态</summary> |

#### `YamaEngine.Input.MouseDevice`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:409`
- 继承/泛型尾缀：`: InputDeviceReal`
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 鼠标设备 - 位置/增量/滚轮/按钮/鼠标锁定 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<MouseButtonReal, ButtonState>? OnButtonStateChanged` | 434 | summary>按钮状态变化事件</summary> |
| `event Action<float, float>? OnMoved` | 436 | summary>鼠标移动事件</summary> |
| `event Action<float, float>? OnScroll` | 438 | summary>滚轮事件</summary> |
| `MouseDevice()` | 440 |  |
| `void SetPosition(float x, float y)` | 449 | summary>设置位置（由平台层调用）</summary> |
| `void AddDelta(float dx, float dy)` | 469 | summary>添加增量（锁定模式下使用）</summary> |
| `void SetScrollDelta(float deltaX, float deltaY)` | 476 | summary>设置滚轮</summary> |
| `void SetButtonDown(MouseButtonReal button)` | 485 | summary>设置按钮按下</summary> |
| `void SetButtonUp(MouseButtonReal button)` | 493 | summary>设置按钮释放</summary> |
| `bool IsButtonPressed(MouseButtonReal button)` | 501 | summary>鼠标按钮刚按下</summary> |
| `bool IsButtonReleased(MouseButtonReal button)` | 509 | summary>鼠标按钮刚释放</summary> |
| `bool IsButtonHeld(MouseButtonReal button)` | 517 | summary>鼠标按钮按住</summary> |
| `ButtonState GetButtonState(MouseButtonReal button)` | 525 | summary>获取按钮状态</summary> |
| `Vector2 GetPosition()` | 536 | summary>获取当前鼠标位置（屏幕坐标）</summary> |
| `Vector2 GetDelta()` | 539 | summary>获取鼠标增量</summary> |
| `float GetScrollDelta()` | 542 | summary>获取滚轮增量（Y轴为主）</summary> |
| `Vector2 GetScrollDeltaXY()` | 545 | summary>获取滚轮X/Y增量</summary> |
| `void SetCursorPosition(float x, float y)` | 548 | summary>设置鼠标位置（屏幕空间）</summary> |
| `void SetLockState(MouseLockState state, float lockCenterX = 0, float lockCenterY = 0)` | 555 | summary>设置鼠标锁定状态</summary> |
| `MouseLockState GetLockState()` | 569 | summary>获取鼠标锁定状态</summary> |
| `bool LeftPressed` | 572 | summary>检查是否左键按下</summary> |
| `bool RightPressed` | 574 | summary>检查是否右键按下</summary> |
| `bool MiddlePressed` | 576 | summary>检查是否中键按下</summary> |
| `override void Update()` | 579 | summary>每帧更新</summary> |
| `void ResetAll()` | 606 | summary>重置所有状态</summary> |

#### `YamaEngine.Input.GamepadDevice`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:623`
- 继承/泛型尾缀：`: InputDeviceReal`
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 游戏手柄设备 - 按钮/摇杆/扳机/震动/死区处理 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GamepadIndex` | 649 |  |
| `float Deadzone` | 652 |  |
| `event Action<GamepadButton, ButtonState>? OnButtonStateChanged` | 655 | summary>按钮事件</summary> |
| `event Action? OnVibrationComplete` | 657 | summary>震动完成事件</summary> |
| `GamepadDevice(int index)` | 659 |  |
| `void SetButton(GamepadButton button, bool pressed)` | 668 | summary>设置按钮状态</summary> |
| `void SetLeftStick(float x, float y)` | 676 | summary>设置摇杆值（原始值）</summary> |
| `void SetRightStick(float x, float y)` | 682 |  |
| `void SetTriggers(float left, float right)` | 689 | summary>设置扳机值</summary> |
| `static void ApplyDeadzone(float inputX, float inputY, float deadzone,` | 706 | summary> |
| `bool IsButtonPressed(GamepadButton button)` | 732 | summary>按钮是否按下</summary> |
| `bool IsButtonReleased(GamepadButton button)` | 740 | summary>按钮是否释放</summary> |
| `bool IsButtonHeld(GamepadButton button)` | 748 | summary>按钮是否按住</summary> |
| `ButtonState GetButtonState(GamepadButton button)` | 756 | summary>获取按钮状态</summary> |
| `Vector2 GetLeftStick()` | 767 | summary>获取左摇杆值（已应用死区）</summary> |
| `Vector2 GetRightStick()` | 770 | summary>获取右摇杆值（已应用死区）</summary> |
| `float GetLeftTrigger()` | 773 | summary>获取左扳机值</summary> |
| `float GetRightTrigger()` | 776 | summary>获取右扳机值</summary> |
| `void SetVibration(float lowFrequency, float highFrequency)` | 779 | summary>设置震动反馈</summary> |
| `void StopVibration()` | 789 | summary>停止震动</summary> |
| `Vector2 GetDPad()` | 796 | summary>DPad组合为Vector2</summary> |
| `static string GetGamepadButtonName(GamepadButton button)` | 807 | summary>标准按钮名称映射</summary> |
| `override void Update()` | 833 | summary>每帧更新 - 处理死区/事件/状态复制</summary> |

#### `YamaEngine.Input.TouchPoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:861`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>触点信息</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TouchId` | 863 |  |
| `TouchPhase Phase` | 864 |  |
| `Vector2 Position` | 865 |  |
| `Vector2 Delta` | 866 |  |
| `float Pressure;  // 0.0-1.0` | 867 |  |
| `float Radius;    // 触点半径` | 868 |  |
| `long StartTime;  // 开始时间tick` | 869 |  |
| `long LastUpdateTime` | 870 |  |
| `readonly Vector2 StartPosition` | 872 |  |
| `TouchPoint(int touchId, Vector2 position, float pressure = 0.5f, float radius = 1.0f)` | 874 |  |
| `void Update(Vector2 newPosition, TouchPhase newPhase, float pressure = 0.5f, float radius = 1.0f)` | 887 |  |

#### `YamaEngine.Input.TouchDevice`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:901`
- 继承/泛型尾缀：`: InputDeviceReal`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 触摸设备 - 多触点追踪 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ActiveTouchCount` | 908 | summary>当前帧触点数</summary> |
| `event Action<int, TouchPhase, Vector2>? OnTouchStateChanged` | 911 | summary>触摸事件</summary> |
| `TouchDevice()` | 913 |  |
| `void AddTouch(int touchId, Vector2 position, float pressure = 0.5f, float radius = 1.0f)` | 922 | summary>开始触点</summary> |
| `void UpdateTouch(int touchId, Vector2 position, float pressure = 0.5f, float radius = 1.0f)` | 932 | summary>移动触点</summary> |
| `void EndTouch(int touchId)` | 942 | summary>结束触点</summary> |
| `void CancelTouch(int touchId)` | 955 | summary>取消触点</summary> |
| `TouchPoint GetTouch(int index)` | 968 | summary>获取触点</summary> |
| `TouchPoint GetTouchById(int touchId)` | 976 | summary>通过TouchId获取触点</summary> |
| `TouchPoint[] GetAllTouches()` | 983 | summary>获取所有活跃触点</summary> |
| `bool IsTouching` | 995 | summary>检查是否有触点</summary> |
| `override void Update()` | 1033 | summary>更新stationary触点状态</summary> |
| `void ClearAllTouches()` | 1047 | summary>清除所有触点</summary> |

#### `YamaEngine.Input.SensorData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:1059`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>传感器数据</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Value;           // 主数据` | 1061 |  |
| `Vector3 Value2;          // 辅助数据（如磁场XYZ）` | 1062 |  |
| `float Accuracy;          // 精度` | 1063 |  |
| `long Timestamp;          // 时间戳` | 1064 |  |
| `SensorType SensorType` | 1065 |  |
| `bool IsValid` | 1066 |  |
| `static SensorData Invalid` | 1068 |  |

#### `YamaEngine.Input.SensorDevice`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:1078`
- 继承/泛型尾缀：`: InputDeviceReal`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 传感器设备 - 加速度计/陀螺仪/磁力计/重力/设备朝向 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<SensorType, SensorData>? OnSensorUpdated` | 1085 | summary>传感器数据更新事件</summary> |
| `SensorDevice()` | 1087 |  |
| `void EnableSensor(SensorType type, float updateIntervalHz = 60.0f)` | 1104 | summary>启用传感器</summary> |
| `void DisableSensor(SensorType type)` | 1118 | summary>禁用传感器</summary> |
| `void SetSensorData(SensorType type, Vector3 value, Vector3? value2 = null,` | 1125 | summary>更新传感器数据（由平台层调用）</summary> |
| `Vector3 GetAccelerometer()` | 1155 | summary>获取加速度计数据（m/s^2）</summary> |
| `Vector3 GetGyroscope()` | 1162 | summary>获取陀螺仪数据（rad/s）</summary> |
| `Vector3 GetMagnetometer()` | 1169 | summary>获取磁力计数据（uT）</summary> |
| `Vector3 GetGravity()` | 1176 | summary>获取重力向量（m/s^2）</summary> |
| `Vector3 GetDeviceOrientation()` | 1183 | summary>获取设备朝向（欧拉角，度）</summary> |
| `Quaternion GetDeviceRotation()` | 1190 | summary>获取设备旋转四元数（从陀螺仪+磁力计融合计算）</summary> |
| `SensorData GetSensorData(SensorType type)` | 1231 | summary>获取传感器数据</summary> |
| `bool IsSensorEnabled(SensorType type)` | 1237 | summary>检查传感器是否启用</summary> |
| `override void Update()` | 1242 |  |

#### `YamaEngine.Input.InputActionValueType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:1253`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>输入动作值类型</summary>

#### `YamaEngine.Input.InputActionBinding`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:1263`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>输入动作绑定</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Path` | 1265 |  |
| `InputDeviceTypeReal DeviceType` | 1266 |  |
| `string ControlName` | 1267 |  |
| `List<IInputProcessorReal> Processors` | 1268 |  |
| `float Scale` | 1269 |  |

#### `YamaEngine.Input.IInputProcessorReal`

- 类别：`public interface`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:1273`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>输入处理器接口</summary>

#### `YamaEngine.Input.InputActionPhase`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:1279`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary>输入动作事件类型</summary>

#### `YamaEngine.Input.InputActionReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputSystemReal.cs:1290`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Input`
- 源码注释摘要：summary> / 输入动作 - 绑定设备控件、处理输入事件、读取值 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1292 |  |
| `string Description` | 1293 |  |
| `InputActionValueType ValueType` | 1294 |  |
| `List<InputActionBinding> Bindings` | 1295 |  |
| `InputActionPhase Phase` | 1296 |  |
| `event Action<InputActionReal>? OnStarted` | 1309 | summary>事件回调</summary> |
| `event Action<InputActionReal>? OnPerformed` | 1310 |  |
| `event Action<InputActionReal>? OnCanceled` | 1311 |  |
| `bool IsPressed` | 1314 | summary>是否按住</summary> |
| `bool IsReleased` | 1317 | summary>是否释放</summary> |
| `bool WasPressedThisFrame` | 1320 | summary>当前帧是否刚按下</summary> |
| `bool WasReleasedThisFrame` | 1323 | summary>当前帧是否刚释放</summary> |
| `float HoldTime` | 1326 | summary>按住时长</summary> |
| `void ProcessInput(float inputValue, Vector2 vectorValue, bool boolValue, float deltaTime)` | 1329 | summary>处理输入事件</summary> |
| `float ReadValue()` | 1362 | summary>读取浮点值</summary> |
| `Vector2 ReadValueVector2()` | 1368 | summary>读取Vector2值</summary> |
| `bool ReadValueBool()` | 1374 | summary>读取布尔值</summary> |
| `void Reset()` | 1405 | summary>重置动作状态</summary> |
| `void AddBinding(string path, float scale = 1.0f)` | 1417 | summary>添加绑定</summary> |

### 源文件 `YamaEngine/Input/InputTriggerSystem.cs`

该文件 530 行；下列 12 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Input.Enhanced.TriggerState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputTriggerSystem.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 触发器评估结果 / /summary>

#### `YamaEngine.Input.Enhanced.InputTrigger`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Input/InputTriggerSystem.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 输入触发器基类 —— 决定动作何时从 Started 变为 Performed / 类似 UE 的 Input Trigger (Press, Hold, Tap, MultiTap, SlowTap, Pulse, Threshold)

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 34 | summary>触发器名称</summary> |
| `InputTrigger(string name = "Trigger")` | 36 |  |
| `abstract TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | 48 | summary> |
| `virtual void Reset()` | 51 | summary>重置触发器内部状态</summary> |

#### `YamaEngine.Input.Enhanced.PressTrigger`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputTriggerSystem.cs:61`
- 继承/泛型尾缀：`: InputTrigger`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 按下触发器 —— 按下的瞬间立即触发 (最常用的触发器) / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PressTrigger() : base("Press")` | 63 |  |
| `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | 65 |  |

#### `YamaEngine.Input.Enhanced.ReleaseTrigger`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputTriggerSystem.cs:88`
- 继承/泛型尾缀：`: InputTrigger`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 释放触发器 —— 松开按键时触发 / 适用于"松开跳跃"或"释放技能"等场景

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReleaseTrigger() : base("Release")` | 90 |  |
| `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | 92 |  |

#### `YamaEngine.Input.Enhanced.HoldTrigger`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputTriggerSystem.cs:115`
- 继承/泛型尾缀：`: InputTrigger`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 按住触发器 —— 按住超过 HoldTime 后触发，并可选择持续触发 / 类似 UE 的 Hold Input Trigger

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float HoldTime` | 118 | summary>需要按住的持续时间 (秒) 才触发</summary> |
| `bool PressOnStart` | 121 | summary>首次触发时是否产生 Press 事件</summary> |
| `bool Continuously` | 124 | summary>是否持续触发 (true = 每帧都触发, false = 只触发一次)</summary> |
| `HoldTrigger(float holdTime = 0.2f) : base("Hold")` | 128 |  |
| `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | 133 |  |
| `override void Reset()` | 157 |  |

#### `YamaEngine.Input.Enhanced.TapTrigger`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputTriggerSystem.cs:171`
- 继承/泛型尾缀：`: InputTrigger`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 点击触发器 —— 按下后在 MaxHoldTime 内释放才触发 / 如果按住超过 MaxHoldTime，则不触发 (取消)

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxHoldTime` | 174 | summary>最大按住时间 (秒)，超过则不触发</summary> |
| `bool PressOnStart` | 177 | summary>是否在按下时就潜在触发</summary> |
| `TapTrigger(float maxHoldTime = 0.3f) : base("Tap")` | 179 |  |
| `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | 184 |  |

#### `YamaEngine.Input.Enhanced.MultiTapTrigger`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputTriggerSystem.cs:213`
- 继承/泛型尾缀：`: InputTrigger`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 多次点击触发器 —— 在 TapInterval 时间内点击 TapCount 次才触发 / 例如双击 (TapCount=2)、三击 (TapCount=3)

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TapCount` | 216 | summary>需要点击的次数</summary> |
| `float TapInterval` | 219 | summary>两次点击之间的最大间隔 (秒)</summary> |
| `float MaxTapHoldTime` | 222 | summary>单次点击的最大按住时间 (超过则不算点击)</summary> |
| `MultiTapTrigger(int tapCount = 2, float tapInterval = 0.4f) : base("MultiTap")` | 233 |  |
| `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | 239 |  |
| `override void Reset()` | 282 |  |

#### `YamaEngine.Input.Enhanced.SlowTapTrigger`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputTriggerSystem.cs:298`
- 继承/泛型尾缀：`: InputTrigger`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 慢点击触发器 —— 按住至少 MinHoldTime 后释放时才触发 / 与 TapTrigger 相反：Tap 是短按释放，SlowTap 是长按释放

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MinHoldTime` | 301 | summary>最小按住时间 (秒)，短于此时间不触发</summary> |
| `SlowTapTrigger(float minHoldTime = 0.5f) : base("SlowTap")` | 303 |  |
| `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | 308 |  |

#### `YamaEngine.Input.Enhanced.ThresholdTrigger`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputTriggerSystem.cs:333`
- 继承/泛型尾缀：`: InputTrigger`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 阈值触发器 —— 当值超过指定阈值时触发 / 适用于模拟轴/扳机等连续值控制

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Threshold` | 336 | summary>触发阈值 (大于此值触发)</summary> |
| `bool UseAbsolute` | 339 | summary>是否使用绝对值比较 (忽略正负)</summary> |

#### `YamaEngine.Input.Enhanced.ThresholdDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/Input/InputTriggerSystem.cs:342`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary>触发方向</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ThresholdDirection Direction` | 353 | summary>触发方向</summary> |
| `ThresholdTrigger(float threshold = 0.5f) : base("Threshold")` | 358 |  |
| `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | 363 |  |
| `override void Reset()` | 406 |  |

#### `YamaEngine.Input.Enhanced.PulseTrigger`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputTriggerSystem.cs:420`
- 继承/泛型尾缀：`: InputTrigger`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 脉冲触发器 —— 持续按住时，按固定间隔周期性触发 / 适用于"连续开火"、"长按删除"等场景

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Interval` | 423 | summary>脉冲间隔 (秒)</summary> |
| `float InitialDelay` | 426 | summary>首次触发延迟 (秒)，通常略长于 Interval</summary> |
| `bool TriggerOnPress` | 429 | summary>按下时是否立即触发一次</summary> |
| `PulseTrigger(float interval = 0.1f, float initialDelay = 0.5f) : base("Pulse")` | 436 |  |
| `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | 442 |  |
| `override void Reset()` | 481 |  |

#### `YamaEngine.Input.Enhanced.CustomTrigger`

- 类别：`public class`
- 声明位置：`YamaEngine/Input/InputTriggerSystem.cs:495`
- 继承/泛型尾缀：`: InputTrigger`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Input.Enhanced`
- 源码注释摘要：summary> / 自定义触发器 —— 允许用户通过委托定义自己的触发逻辑 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Func<EnhancedInputAction, float, float, TriggerState> EvaluateFunc` | 498 | summary>自定义评估委托</summary> |
| `Action ResetFunc` | 501 | summary>自定义重置委托</summary> |
| `CustomTrigger(Func<EnhancedInputAction, float, float, TriggerState> evaluateFunc, string name = "Custom")` | 503 |  |
| `CustomTrigger(` | 509 |  |
| `override TriggerState Evaluate(EnhancedInputAction action, float value, float controlValue)` | 518 |  |
| `override void Reset()` | 523 |  |

