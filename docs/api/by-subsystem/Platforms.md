# API 参考 · Platforms

> 源码目录 `Platforms` 下 1 个 C# 文件、16 个类型声明、194 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 1 |
| 类型声明 | 16 |
| 公开/受保护成员 | 194 |
| 带 XML/行注释的类型 | 16 |
| 源码行数（含注释与空行） | 994 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Platforms` — 16 个类型

## 类型与成员

### 源文件 `YamaEngine/Platforms/ConsoleSDKAbstraction.cs`

该文件 994 行；下列 16 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Runtime.InteropServices`

#### `YamaEngine.Platforms.ConsolePlatform`

- 类别：`public enum`
- 声明位置：`YamaEngine/Platforms/ConsoleSDKAbstraction.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Platforms`
- 源码注释摘要：summary> / 支持的主机平台枚举。不包含任何 NDA 信息。 / /summary>

#### `YamaEngine.Platforms.SystemUIType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Platforms/ConsoleSDKAbstraction.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Platforms`
- 源码注释摘要：summary> / 系统 UI 类型。用于调用平台级覆盖界面。 / /summary>

#### `YamaEngine.Platforms.ControllerState`

- 类别：`public struct`
- 声明位置：`YamaEngine/Platforms/ConsoleSDKAbstraction.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Platforms`
- 源码注释摘要：summary> / 手柄按键与轴的状态结构体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsConnected` | 43 |  |
| `int PlayerIndex` | 44 |  |
| `float LeftStickX` | 45 |  |
| `float LeftStickY` | 46 |  |
| `float RightStickX` | 47 |  |
| `float RightStickY` | 48 |  |
| `float LeftTrigger` | 49 |  |
| `float RightTrigger` | 50 |  |
| `bool ButtonA` | 51 |  |
| `bool ButtonB` | 52 |  |
| `bool ButtonX` | 53 |  |
| `bool ButtonY` | 54 |  |
| `bool DPadUp` | 55 |  |
| `bool DPadDown` | 56 |  |
| `bool DPadLeft` | 57 |  |
| `bool DPadRight` | 58 |  |
| `bool LeftShoulder` | 59 |  |
| `bool RightShoulder` | 60 |  |
| `bool LeftStickPress` | 61 |  |
| `bool RightStickPress` | 62 |  |
| `bool Start` | 63 |  |
| `bool Select` | 64 |  |
| `bool Touchpad` | 65 |  |
| `DateTime Timestamp` | 66 |  |

#### `YamaEngine.Platforms.ConsoleGPUInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/Platforms/ConsoleSDKAbstraction.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Platforms`
- 源码注释摘要：summary> / GPU 信息结构体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string DeviceName` | 74 |  |
| `string ApiVersion` | 75 |  |
| `ulong DedicatedVideoMemory` | 76 |  |
| `ulong SharedSystemMemory` | 77 |  |
| `uint MaxComputeUnits` | 78 |  |
| `uint MaxClockFrequencyMHz` | 79 |  |
| `bool SupportsRayTracing` | 80 |  |
| `bool SupportsVariableRateShading` | 81 |  |
| `bool SupportsMeshShaders` | 82 |  |
| `string FeatureLevel` | 83 |  |

#### `YamaEngine.Platforms.MemoryInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/Platforms/ConsoleSDKAbstraction.cs:89`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Platforms`
- 源码注释摘要：summary> / 内存信息结构体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong TotalPhysical` | 91 |  |
| `ulong AvailablePhysical` | 92 |  |
| `ulong TotalVirtual` | 93 |  |
| `ulong AvailableVirtual` | 94 |  |
| `ulong TotalVideoMemory` | 95 |  |
| `ulong AvailableVideoMemory` | 96 |  |

#### `YamaEngine.Platforms.StorageInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/Platforms/ConsoleSDKAbstraction.cs:102`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Platforms`
- 源码注释摘要：summary> / 存储信息结构体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong TotalSpace` | 104 |  |
| `ulong FreeSpace` | 105 |  |
| `ulong SaveDataUsed` | 106 |  |
| `bool IsSSD` | 107 |  |
| `uint ReadSpeedMBps` | 108 |  |
| `uint WriteSpeedMBps` | 109 |  |

#### `YamaEngine.Platforms.VibrationParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Platforms/ConsoleSDKAbstraction.cs:115`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Platforms`
- 源码注释摘要：summary> / 振动/触觉反馈参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float LeftMotor` | 117 |  |
| `float RightMotor` | 118 |  |
| `float LeftTrigger` | 119 |  |
| `float RightTrigger` | 120 |  |
| `uint DurationMs` | 121 |  |

#### `YamaEngine.Platforms.Resolution`

- 类别：`public struct`
- 声明位置：`YamaEngine/Platforms/ConsoleSDKAbstraction.cs:127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Platforms`
- 源码注释摘要：summary> / 分辨率设置结构体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 129 |  |
| `int Height` | 130 |  |
| `int RefreshRate` | 131 |  |
| `bool HDR` | 132 |  |

#### `YamaEngine.Platforms.AchievementInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/Platforms/ConsoleSDKAbstraction.cs:138`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Platforms`
- 源码注释摘要：summary> / 成就信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 140 |  |
| `string Name` | 141 |  |
| `string Description` | 142 |  |
| `bool IsHidden` | 143 |  |
| `float Progress` | 144 |  |
| `bool IsUnlocked` | 145 |  |

#### `YamaEngine.Platforms.IConsoleSDK`

- 类别：`public interface`
- 声明位置：`YamaEngine/Platforms/ConsoleSDKAbstraction.cs:152`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Platforms`
- 源码注释摘要：summary> / 主机 SDK 抽象接口。所有平台特定实现均通过此接口暴露， / 接口本身不包含任何受 NDA 保护的信息。

#### `YamaEngine.Platforms.NullConsoleSDK`

- 类别：`public class`
- 声明位置：`YamaEngine/Platforms/ConsoleSDKAbstraction.cs:193`
- 继承/泛型尾缀：`: IConsoleSDK`
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Platforms`
- 源码注释摘要：summary> / 空实现：用于 PC 或默认无平台 SDK 的场景。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ConsolePlatform Platform` | 195 |  |
| `string GetPlatformName()` | 197 |  |
| `ConsoleGPUInfo GetGPUInfo()` | 199 |  |
| `MemoryInfo GetMemoryInfo()` | 216 |  |
| `StorageInfo GetStorageInfo()` | 229 |  |
| `bool SetResolution(Resolution resolution)` | 243 |  |
| `bool SetFrameRateCap(uint fps)` | 244 |  |
| `uint GetFrameRateCap()` | 245 |  |
| `bool VibrateController(int playerIndex, VibrationParams vibration)` | 247 |  |
| `ControllerState GetControllerState(int playerIndex)` | 249 |  |
| `bool SetControllerLightbar(int playerIndex, byte r, byte g, byte b)` | 254 |  |
| `bool ShowSystemUI(SystemUIType uiType)` | 256 |  |
| `bool HideSystemUI()` | 257 |  |
| `bool SubmitAchievement(string achievementId, float progress = 100f)` | 259 |  |
| `AchievementInfo[] GetAchievements()` | 260 |  |
| `string GetSaveDataPath()` | 262 |  |
| `bool BeginSaveTransaction()` | 269 |  |
| `bool EndSaveTransaction(bool commit)` | 270 |  |
| `bool IsSaveTransactionActive()` | 271 |  |
| `bool IsOnline()` | 273 |  |
| `bool ShowInviteUI()` | 274 |  |
| `bool ShowProfileUI(string userId)` | 275 |  |
| `string GetLocalUserId()` | 276 |  |
| `string GetLocalUserDisplayName()` | 277 |  |
| `void Update()` | 279 |  |
| `void Shutdown()` | 280 |  |

#### `YamaEngine.Platforms.PS5SDKStub`

- 类别：`public class`
- 声明位置：`YamaEngine/Platforms/ConsoleSDKAbstraction.cs:288`
- 继承/泛型尾缀：`: IConsoleSDK`
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Platforms`
- 源码注释摘要：summary> / PS5 SDK Stub。接口实现需在有官方 SDK 授权后填充真实调用。 / 当前仅包含与公共抽象接口对齐的骨架代码，不包含任何 NDA 信息。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ConsolePlatform Platform` | 290 |  |
| `string GetPlatformName()` | 292 |  |
| `ConsoleGPUInfo GetGPUInfo()` | 294 |  |
| `MemoryInfo GetMemoryInfo()` | 312 |  |
| `StorageInfo GetStorageInfo()` | 326 |  |
| `bool SetResolution(Resolution resolution)` | 340 |  |
| `bool SetFrameRateCap(uint fps)` | 346 |  |
| `uint GetFrameRateCap()` | 352 |  |
| `bool VibrateController(int playerIndex, VibrationParams vibration)` | 354 |  |
| `ControllerState GetControllerState(int playerIndex)` | 360 |  |
| `bool SetControllerLightbar(int playerIndex, byte r, byte g, byte b)` | 366 |  |
| `bool ShowSystemUI(SystemUIType uiType)` | 372 |  |
| `bool HideSystemUI()` | 378 |  |
| `bool SubmitAchievement(string achievementId, float progress = 100f)` | 380 |  |
| `AchievementInfo[] GetAchievements()` | 386 |  |
| `string GetSaveDataPath()` | 392 |  |
| `bool BeginSaveTransaction()` | 398 |  |
| `bool EndSaveTransaction(bool commit)` | 404 |  |
| `bool IsSaveTransactionActive()` | 410 |  |
| `bool IsOnline()` | 412 |  |
| `bool ShowInviteUI()` | 418 |  |
| `bool ShowProfileUI(string userId)` | 424 |  |
| `string GetLocalUserId()` | 430 |  |
| `string GetLocalUserDisplayName()` | 436 |  |
| `void Update()` | 442 |  |
| `void Shutdown()` | 447 |  |

#### `YamaEngine.Platforms.XboxSDKStub`

- 类别：`public class`
- 声明位置：`YamaEngine/Platforms/ConsoleSDKAbstraction.cs:459`
- 继承/泛型尾缀：`: IConsoleSDK`
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Platforms`
- 源码注释摘要：summary> / Xbox Series X\|S SDK Stub。接口实现需在有 GDK 授权后填充真实调用。 / 当前仅包含与公共抽象接口对齐的骨架代码，不包含任何 NDA 信息。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `XboxSDKStub(bool isSeriesS = false)` | 463 |  |
| `ConsolePlatform Platform` | 468 |  |
| `string GetPlatformName()` | 470 |  |
| `ConsoleGPUInfo GetGPUInfo()` | 472 |  |
| `MemoryInfo GetMemoryInfo()` | 490 |  |
| `StorageInfo GetStorageInfo()` | 504 |  |
| `bool SetResolution(Resolution resolution)` | 518 |  |
| `bool SetFrameRateCap(uint fps)` | 524 |  |
| `uint GetFrameRateCap()` | 530 |  |
| `bool VibrateController(int playerIndex, VibrationParams vibration)` | 532 |  |
| `ControllerState GetControllerState(int playerIndex)` | 538 |  |
| `bool SetControllerLightbar(int playerIndex, byte r, byte g, byte b)` | 544 |  |
| `bool ShowSystemUI(SystemUIType uiType)` | 550 |  |
| `bool HideSystemUI()` | 556 |  |
| `bool SubmitAchievement(string achievementId, float progress = 100f)` | 558 |  |
| `AchievementInfo[] GetAchievements()` | 564 |  |
| `string GetSaveDataPath()` | 570 |  |
| `bool BeginSaveTransaction()` | 576 |  |
| `bool EndSaveTransaction(bool commit)` | 582 |  |
| `bool IsSaveTransactionActive()` | 588 |  |
| `bool IsOnline()` | 590 |  |
| `bool ShowInviteUI()` | 596 |  |
| `bool ShowProfileUI(string userId)` | 602 |  |
| `string GetLocalUserId()` | 608 |  |
| `string GetLocalUserDisplayName()` | 614 |  |
| `void Update()` | 620 |  |
| `void Shutdown()` | 625 |  |

#### `YamaEngine.Platforms.SwitchSDKStub`

- 类别：`public class`
- 声明位置：`YamaEngine/Platforms/ConsoleSDKAbstraction.cs:637`
- 继承/泛型尾缀：`: IConsoleSDK`
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Platforms`
- 源码注释摘要：summary> / Nintendo Switch SDK Stub。接口实现需在有 Nintendo SDK 授权后填充真实调用。 / 当前仅包含与公共抽象接口对齐的骨架代码，不包含任何 NDA 信息。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ConsolePlatform Platform` | 639 |  |
| `string GetPlatformName()` | 641 |  |
| `ConsoleGPUInfo GetGPUInfo()` | 643 |  |
| `MemoryInfo GetMemoryInfo()` | 660 |  |
| `StorageInfo GetStorageInfo()` | 673 |  |
| `bool SetResolution(Resolution resolution)` | 687 |  |
| `bool SetFrameRateCap(uint fps)` | 693 |  |
| `uint GetFrameRateCap()` | 699 |  |
| `bool VibrateController(int playerIndex, VibrationParams vibration)` | 701 |  |
| `ControllerState GetControllerState(int playerIndex)` | 707 |  |
| `bool SetControllerLightbar(int playerIndex, byte r, byte g, byte b)` | 713 |  |
| `bool ShowSystemUI(SystemUIType uiType)` | 719 |  |
| `bool HideSystemUI()` | 725 |  |
| `bool SubmitAchievement(string achievementId, float progress = 100f)` | 727 |  |
| `AchievementInfo[] GetAchievements()` | 733 |  |
| `string GetSaveDataPath()` | 738 |  |
| `bool BeginSaveTransaction()` | 744 |  |
| `bool EndSaveTransaction(bool commit)` | 750 |  |
| `bool IsSaveTransactionActive()` | 756 |  |
| `bool IsOnline()` | 758 |  |
| `bool ShowInviteUI()` | 764 |  |
| `bool ShowProfileUI(string userId)` | 770 |  |
| `string GetLocalUserId()` | 776 |  |
| `string GetLocalUserDisplayName()` | 782 |  |
| `void Update()` | 788 |  |
| `void Shutdown()` | 793 |  |

#### `YamaEngine.Platforms.SteamDeckSDK`

- 类别：`public class`
- 声明位置：`YamaEngine/Platforms/ConsoleSDKAbstraction.cs:803`
- 继承/泛型尾缀：`: IConsoleSDK`
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Platforms`
- 源码注释摘要：summary> / Steam Deck SDK Stub。使用标准 Steamworks API 封装。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ConsolePlatform Platform` | 805 |  |
| `string GetPlatformName()` | 807 |  |
| `ConsoleGPUInfo GetGPUInfo()` | 809 |  |
| `MemoryInfo GetMemoryInfo()` | 826 |  |
| `StorageInfo GetStorageInfo()` | 839 |  |
| `bool SetResolution(Resolution resolution)` | 853 |  |
| `bool SetFrameRateCap(uint fps)` | 854 |  |
| `uint GetFrameRateCap()` | 855 |  |
| `bool VibrateController(int playerIndex, VibrationParams vibration)` | 857 |  |
| `ControllerState GetControllerState(int playerIndex)` | 863 |  |
| `bool SetControllerLightbar(int playerIndex, byte r, byte g, byte b)` | 868 |  |
| `bool ShowSystemUI(SystemUIType uiType)` | 870 |  |
| `bool HideSystemUI()` | 876 |  |
| `bool SubmitAchievement(string achievementId, float progress = 100f)` | 878 |  |
| `AchievementInfo[] GetAchievements()` | 884 |  |
| `string GetSaveDataPath()` | 889 |  |
| `bool BeginSaveTransaction()` | 896 |  |
| `bool EndSaveTransaction(bool commit)` | 897 |  |
| `bool IsSaveTransactionActive()` | 898 |  |
| `bool IsOnline()` | 900 |  |
| `bool ShowInviteUI()` | 901 |  |
| `bool ShowProfileUI(string userId)` | 902 |  |
| `string GetLocalUserId()` | 903 |  |
| `string GetLocalUserDisplayName()` | 904 |  |
| `void Update()` | 906 |  |
| `void Shutdown()` | 907 |  |

#### `YamaEngine.Platforms.ConsoleSDKFactory`

- 类别：`public static class`
- 声明位置：`YamaEngine/Platforms/ConsoleSDKAbstraction.cs:913`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Platforms`
- 源码注释摘要：summary> / 主机 SDK 工厂。通过条件编译与运行时检测创建正确的 SDK 实例。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static IConsoleSDK CreateSDK(ConsolePlatform? preferredPlatform = null)` | 915 |  |
| `static ConsolePlatform DetectPlatform()` | 979 |  |

