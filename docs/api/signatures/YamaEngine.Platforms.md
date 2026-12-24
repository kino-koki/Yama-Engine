# 签名倒排索引 · `YamaEngine.Platforms`

> 194 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 194 |
| 不同成员名 | 88 |
| 涉及类型 | 13 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `ApiVersion` | `ConsoleGPUInfo` | `string ApiVersion` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 75 |
| `AvailablePhysical` | `MemoryInfo` | `ulong AvailablePhysical` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 92 |
| `AvailableVideoMemory` | `MemoryInfo` | `ulong AvailableVideoMemory` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 96 |
| `AvailableVirtual` | `MemoryInfo` | `ulong AvailableVirtual` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 94 |
| `BeginSaveTransaction` | `NullConsoleSDK` | `bool BeginSaveTransaction()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 269 |
| `BeginSaveTransaction` | `PS5SDKStub` | `bool BeginSaveTransaction()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 398 |
| `BeginSaveTransaction` | `SteamDeckSDK` | `bool BeginSaveTransaction()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 896 |
| `BeginSaveTransaction` | `SwitchSDKStub` | `bool BeginSaveTransaction()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 744 |
| `BeginSaveTransaction` | `XboxSDKStub` | `bool BeginSaveTransaction()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 576 |
| `ButtonA` | `ControllerState` | `bool ButtonA` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 51 |
| `ButtonB` | `ControllerState` | `bool ButtonB` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 52 |
| `ButtonX` | `ControllerState` | `bool ButtonX` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 53 |
| `ButtonY` | `ControllerState` | `bool ButtonY` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 54 |
| `CreateSDK` | `ConsoleSDKFactory` | `static IConsoleSDK CreateSDK(ConsolePlatform? preferredPlatform = null)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 915 |
| `DPadDown` | `ControllerState` | `bool DPadDown` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 56 |
| `DPadLeft` | `ControllerState` | `bool DPadLeft` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 57 |
| `DPadRight` | `ControllerState` | `bool DPadRight` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 58 |
| `DPadUp` | `ControllerState` | `bool DPadUp` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 55 |
| `DedicatedVideoMemory` | `ConsoleGPUInfo` | `ulong DedicatedVideoMemory` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 76 |
| `Description` | `AchievementInfo` | `string Description` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 142 |
| `DetectPlatform` | `ConsoleSDKFactory` | `static ConsolePlatform DetectPlatform()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 979 |
| `DeviceName` | `ConsoleGPUInfo` | `string DeviceName` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 74 |
| `DurationMs` | `VibrationParams` | `uint DurationMs` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 121 |
| `EndSaveTransaction` | `NullConsoleSDK` | `bool EndSaveTransaction(bool commit)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 270 |
| `EndSaveTransaction` | `PS5SDKStub` | `bool EndSaveTransaction(bool commit)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 404 |
| `EndSaveTransaction` | `SteamDeckSDK` | `bool EndSaveTransaction(bool commit)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 897 |
| `EndSaveTransaction` | `SwitchSDKStub` | `bool EndSaveTransaction(bool commit)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 750 |
| `EndSaveTransaction` | `XboxSDKStub` | `bool EndSaveTransaction(bool commit)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 582 |
| `FeatureLevel` | `ConsoleGPUInfo` | `string FeatureLevel` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 83 |
| `FreeSpace` | `StorageInfo` | `ulong FreeSpace` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 105 |
| `GetAchievements` | `NullConsoleSDK` | `AchievementInfo[] GetAchievements()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 260 |
| `GetAchievements` | `PS5SDKStub` | `AchievementInfo[] GetAchievements()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 386 |
| `GetAchievements` | `SteamDeckSDK` | `AchievementInfo[] GetAchievements()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 884 |
| `GetAchievements` | `SwitchSDKStub` | `AchievementInfo[] GetAchievements()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 733 |
| `GetAchievements` | `XboxSDKStub` | `AchievementInfo[] GetAchievements()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 564 |
| `GetControllerState` | `NullConsoleSDK` | `ControllerState GetControllerState(int playerIndex)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 249 |
| `GetControllerState` | `PS5SDKStub` | `ControllerState GetControllerState(int playerIndex)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 360 |
| `GetControllerState` | `SteamDeckSDK` | `ControllerState GetControllerState(int playerIndex)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 863 |
| `GetControllerState` | `SwitchSDKStub` | `ControllerState GetControllerState(int playerIndex)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 707 |
| `GetControllerState` | `XboxSDKStub` | `ControllerState GetControllerState(int playerIndex)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 538 |
| `GetFrameRateCap` | `NullConsoleSDK` | `uint GetFrameRateCap()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 245 |
| `GetFrameRateCap` | `PS5SDKStub` | `uint GetFrameRateCap()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 352 |
| `GetFrameRateCap` | `SteamDeckSDK` | `uint GetFrameRateCap()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 855 |
| `GetFrameRateCap` | `SwitchSDKStub` | `uint GetFrameRateCap()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 699 |
| `GetFrameRateCap` | `XboxSDKStub` | `uint GetFrameRateCap()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 530 |
| `GetGPUInfo` | `NullConsoleSDK` | `ConsoleGPUInfo GetGPUInfo()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 199 |
| `GetGPUInfo` | `PS5SDKStub` | `ConsoleGPUInfo GetGPUInfo()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 294 |
| `GetGPUInfo` | `SteamDeckSDK` | `ConsoleGPUInfo GetGPUInfo()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 809 |
| `GetGPUInfo` | `SwitchSDKStub` | `ConsoleGPUInfo GetGPUInfo()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 643 |
| `GetGPUInfo` | `XboxSDKStub` | `ConsoleGPUInfo GetGPUInfo()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 472 |
| `GetLocalUserDisplayName` | `NullConsoleSDK` | `string GetLocalUserDisplayName()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 277 |
| `GetLocalUserDisplayName` | `PS5SDKStub` | `string GetLocalUserDisplayName()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 436 |
| `GetLocalUserDisplayName` | `SteamDeckSDK` | `string GetLocalUserDisplayName()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 904 |
| `GetLocalUserDisplayName` | `SwitchSDKStub` | `string GetLocalUserDisplayName()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 782 |
| `GetLocalUserDisplayName` | `XboxSDKStub` | `string GetLocalUserDisplayName()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 614 |
| `GetLocalUserId` | `NullConsoleSDK` | `string GetLocalUserId()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 276 |
| `GetLocalUserId` | `PS5SDKStub` | `string GetLocalUserId()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 430 |
| `GetLocalUserId` | `SteamDeckSDK` | `string GetLocalUserId()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 903 |
| `GetLocalUserId` | `SwitchSDKStub` | `string GetLocalUserId()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 776 |
| `GetLocalUserId` | `XboxSDKStub` | `string GetLocalUserId()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 608 |
| `GetMemoryInfo` | `NullConsoleSDK` | `MemoryInfo GetMemoryInfo()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 216 |
| `GetMemoryInfo` | `PS5SDKStub` | `MemoryInfo GetMemoryInfo()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 312 |
| `GetMemoryInfo` | `SteamDeckSDK` | `MemoryInfo GetMemoryInfo()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 826 |
| `GetMemoryInfo` | `SwitchSDKStub` | `MemoryInfo GetMemoryInfo()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 660 |
| `GetMemoryInfo` | `XboxSDKStub` | `MemoryInfo GetMemoryInfo()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 490 |
| `GetPlatformName` | `NullConsoleSDK` | `string GetPlatformName()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 197 |
| `GetPlatformName` | `PS5SDKStub` | `string GetPlatformName()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 292 |
| `GetPlatformName` | `SteamDeckSDK` | `string GetPlatformName()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 807 |
| `GetPlatformName` | `SwitchSDKStub` | `string GetPlatformName()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 641 |
| `GetPlatformName` | `XboxSDKStub` | `string GetPlatformName()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 470 |
| `GetSaveDataPath` | `NullConsoleSDK` | `string GetSaveDataPath()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 262 |
| `GetSaveDataPath` | `PS5SDKStub` | `string GetSaveDataPath()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 392 |
| `GetSaveDataPath` | `SteamDeckSDK` | `string GetSaveDataPath()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 889 |
| `GetSaveDataPath` | `SwitchSDKStub` | `string GetSaveDataPath()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 738 |
| `GetSaveDataPath` | `XboxSDKStub` | `string GetSaveDataPath()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 570 |
| `GetStorageInfo` | `NullConsoleSDK` | `StorageInfo GetStorageInfo()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 229 |
| `GetStorageInfo` | `PS5SDKStub` | `StorageInfo GetStorageInfo()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 326 |
| `GetStorageInfo` | `SteamDeckSDK` | `StorageInfo GetStorageInfo()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 839 |
| `GetStorageInfo` | `SwitchSDKStub` | `StorageInfo GetStorageInfo()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 673 |
| `GetStorageInfo` | `XboxSDKStub` | `StorageInfo GetStorageInfo()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 504 |
| `HDR` | `Resolution` | `bool HDR` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 132 |
| `Height` | `Resolution` | `int Height` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 130 |
| `HideSystemUI` | `NullConsoleSDK` | `bool HideSystemUI()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 257 |
| `HideSystemUI` | `PS5SDKStub` | `bool HideSystemUI()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 378 |
| `HideSystemUI` | `SteamDeckSDK` | `bool HideSystemUI()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 876 |
| `HideSystemUI` | `SwitchSDKStub` | `bool HideSystemUI()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 725 |
| `HideSystemUI` | `XboxSDKStub` | `bool HideSystemUI()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 556 |
| `Id` | `AchievementInfo` | `string Id` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 140 |
| `IsConnected` | `ControllerState` | `bool IsConnected` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 43 |
| `IsHidden` | `AchievementInfo` | `bool IsHidden` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 143 |
| `IsOnline` | `NullConsoleSDK` | `bool IsOnline()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 273 |
| `IsOnline` | `PS5SDKStub` | `bool IsOnline()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 412 |
| `IsOnline` | `SteamDeckSDK` | `bool IsOnline()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 900 |
| `IsOnline` | `SwitchSDKStub` | `bool IsOnline()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 758 |
| `IsOnline` | `XboxSDKStub` | `bool IsOnline()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 590 |
| `IsSSD` | `StorageInfo` | `bool IsSSD` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 107 |
| `IsSaveTransactionActive` | `NullConsoleSDK` | `bool IsSaveTransactionActive()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 271 |
| `IsSaveTransactionActive` | `PS5SDKStub` | `bool IsSaveTransactionActive()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 410 |
| `IsSaveTransactionActive` | `SteamDeckSDK` | `bool IsSaveTransactionActive()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 898 |
| `IsSaveTransactionActive` | `SwitchSDKStub` | `bool IsSaveTransactionActive()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 756 |
| `IsSaveTransactionActive` | `XboxSDKStub` | `bool IsSaveTransactionActive()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 588 |
| `IsUnlocked` | `AchievementInfo` | `bool IsUnlocked` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 145 |
| `LeftMotor` | `VibrationParams` | `float LeftMotor` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 117 |
| `LeftShoulder` | `ControllerState` | `bool LeftShoulder` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 59 |
| `LeftStickPress` | `ControllerState` | `bool LeftStickPress` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 61 |
| `LeftStickX` | `ControllerState` | `float LeftStickX` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 45 |
| `LeftStickY` | `ControllerState` | `float LeftStickY` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 46 |
| `LeftTrigger` | `ControllerState` | `float LeftTrigger` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 49 |
| `LeftTrigger` | `VibrationParams` | `float LeftTrigger` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 119 |
| `MaxClockFrequencyMHz` | `ConsoleGPUInfo` | `uint MaxClockFrequencyMHz` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 79 |
| `MaxComputeUnits` | `ConsoleGPUInfo` | `uint MaxComputeUnits` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 78 |
| `Name` | `AchievementInfo` | `string Name` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 141 |
| `Platform` | `NullConsoleSDK` | `ConsolePlatform Platform` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 195 |
| `Platform` | `PS5SDKStub` | `ConsolePlatform Platform` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 290 |
| `Platform` | `SteamDeckSDK` | `ConsolePlatform Platform` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 805 |
| `Platform` | `SwitchSDKStub` | `ConsolePlatform Platform` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 639 |
| `Platform` | `XboxSDKStub` | `ConsolePlatform Platform` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 468 |
| `PlayerIndex` | `ControllerState` | `int PlayerIndex` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 44 |
| `Progress` | `AchievementInfo` | `float Progress` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 144 |
| `ReadSpeedMBps` | `StorageInfo` | `uint ReadSpeedMBps` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 108 |
| `RefreshRate` | `Resolution` | `int RefreshRate` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 131 |
| `RightMotor` | `VibrationParams` | `float RightMotor` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 118 |
| `RightShoulder` | `ControllerState` | `bool RightShoulder` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 60 |
| `RightStickPress` | `ControllerState` | `bool RightStickPress` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 62 |
| `RightStickX` | `ControllerState` | `float RightStickX` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 47 |
| `RightStickY` | `ControllerState` | `float RightStickY` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 48 |
| `RightTrigger` | `ControllerState` | `float RightTrigger` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 50 |
| `RightTrigger` | `VibrationParams` | `float RightTrigger` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 120 |
| `SaveDataUsed` | `StorageInfo` | `ulong SaveDataUsed` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 106 |
| `Select` | `ControllerState` | `bool Select` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 64 |
| `SetControllerLightbar` | `NullConsoleSDK` | `bool SetControllerLightbar(int playerIndex, byte r, byte g, byte b)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 254 |
| `SetControllerLightbar` | `PS5SDKStub` | `bool SetControllerLightbar(int playerIndex, byte r, byte g, byte b)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 366 |
| `SetControllerLightbar` | `SteamDeckSDK` | `bool SetControllerLightbar(int playerIndex, byte r, byte g, byte b)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 868 |
| `SetControllerLightbar` | `SwitchSDKStub` | `bool SetControllerLightbar(int playerIndex, byte r, byte g, byte b)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 713 |
| `SetControllerLightbar` | `XboxSDKStub` | `bool SetControllerLightbar(int playerIndex, byte r, byte g, byte b)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 544 |
| `SetFrameRateCap` | `NullConsoleSDK` | `bool SetFrameRateCap(uint fps)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 244 |
| `SetFrameRateCap` | `PS5SDKStub` | `bool SetFrameRateCap(uint fps)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 346 |
| `SetFrameRateCap` | `SteamDeckSDK` | `bool SetFrameRateCap(uint fps)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 854 |
| `SetFrameRateCap` | `SwitchSDKStub` | `bool SetFrameRateCap(uint fps)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 693 |
| `SetFrameRateCap` | `XboxSDKStub` | `bool SetFrameRateCap(uint fps)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 524 |
| `SetResolution` | `NullConsoleSDK` | `bool SetResolution(Resolution resolution)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 243 |
| `SetResolution` | `PS5SDKStub` | `bool SetResolution(Resolution resolution)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 340 |
| `SetResolution` | `SteamDeckSDK` | `bool SetResolution(Resolution resolution)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 853 |
| `SetResolution` | `SwitchSDKStub` | `bool SetResolution(Resolution resolution)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 687 |
| `SetResolution` | `XboxSDKStub` | `bool SetResolution(Resolution resolution)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 518 |
| `SharedSystemMemory` | `ConsoleGPUInfo` | `ulong SharedSystemMemory` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 77 |
| `ShowInviteUI` | `NullConsoleSDK` | `bool ShowInviteUI()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 274 |
| `ShowInviteUI` | `PS5SDKStub` | `bool ShowInviteUI()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 418 |
| `ShowInviteUI` | `SteamDeckSDK` | `bool ShowInviteUI()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 901 |
| `ShowInviteUI` | `SwitchSDKStub` | `bool ShowInviteUI()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 764 |
| `ShowInviteUI` | `XboxSDKStub` | `bool ShowInviteUI()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 596 |
| `ShowProfileUI` | `NullConsoleSDK` | `bool ShowProfileUI(string userId)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 275 |
| `ShowProfileUI` | `PS5SDKStub` | `bool ShowProfileUI(string userId)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 424 |
| `ShowProfileUI` | `SteamDeckSDK` | `bool ShowProfileUI(string userId)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 902 |
| `ShowProfileUI` | `SwitchSDKStub` | `bool ShowProfileUI(string userId)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 770 |
| `ShowProfileUI` | `XboxSDKStub` | `bool ShowProfileUI(string userId)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 602 |
| `ShowSystemUI` | `NullConsoleSDK` | `bool ShowSystemUI(SystemUIType uiType)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 256 |
| `ShowSystemUI` | `PS5SDKStub` | `bool ShowSystemUI(SystemUIType uiType)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 372 |
| `ShowSystemUI` | `SteamDeckSDK` | `bool ShowSystemUI(SystemUIType uiType)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 870 |
| `ShowSystemUI` | `SwitchSDKStub` | `bool ShowSystemUI(SystemUIType uiType)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 719 |
| `ShowSystemUI` | `XboxSDKStub` | `bool ShowSystemUI(SystemUIType uiType)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 550 |
| `Shutdown` | `NullConsoleSDK` | `void Shutdown()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 280 |
| `Shutdown` | `PS5SDKStub` | `void Shutdown()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 447 |
| `Shutdown` | `SteamDeckSDK` | `void Shutdown()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 907 |
| `Shutdown` | `SwitchSDKStub` | `void Shutdown()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 793 |
| `Shutdown` | `XboxSDKStub` | `void Shutdown()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 625 |
| `Start` | `ControllerState` | `bool Start` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 63 |
| `SubmitAchievement` | `NullConsoleSDK` | `bool SubmitAchievement(string achievementId, float progress = 100f)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 259 |
| `SubmitAchievement` | `PS5SDKStub` | `bool SubmitAchievement(string achievementId, float progress = 100f)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 380 |
| `SubmitAchievement` | `SteamDeckSDK` | `bool SubmitAchievement(string achievementId, float progress = 100f)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 878 |
| `SubmitAchievement` | `SwitchSDKStub` | `bool SubmitAchievement(string achievementId, float progress = 100f)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 727 |
| `SubmitAchievement` | `XboxSDKStub` | `bool SubmitAchievement(string achievementId, float progress = 100f)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 558 |
| `SupportsMeshShaders` | `ConsoleGPUInfo` | `bool SupportsMeshShaders` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 82 |
| `SupportsRayTracing` | `ConsoleGPUInfo` | `bool SupportsRayTracing` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 80 |
| `SupportsVariableRateShading` | `ConsoleGPUInfo` | `bool SupportsVariableRateShading` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 81 |
| `Timestamp` | `ControllerState` | `DateTime Timestamp` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 66 |
| `TotalPhysical` | `MemoryInfo` | `ulong TotalPhysical` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 91 |
| `TotalSpace` | `StorageInfo` | `ulong TotalSpace` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 104 |
| `TotalVideoMemory` | `MemoryInfo` | `ulong TotalVideoMemory` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 95 |
| `TotalVirtual` | `MemoryInfo` | `ulong TotalVirtual` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 93 |
| `Touchpad` | `ControllerState` | `bool Touchpad` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 65 |
| `Update` | `NullConsoleSDK` | `void Update()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 279 |
| `Update` | `PS5SDKStub` | `void Update()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 442 |
| `Update` | `SteamDeckSDK` | `void Update()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 906 |
| `Update` | `SwitchSDKStub` | `void Update()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 788 |
| `Update` | `XboxSDKStub` | `void Update()` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 620 |
| `VibrateController` | `NullConsoleSDK` | `bool VibrateController(int playerIndex, VibrationParams vibration)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 247 |
| `VibrateController` | `PS5SDKStub` | `bool VibrateController(int playerIndex, VibrationParams vibration)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 354 |
| `VibrateController` | `SteamDeckSDK` | `bool VibrateController(int playerIndex, VibrationParams vibration)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 857 |
| `VibrateController` | `SwitchSDKStub` | `bool VibrateController(int playerIndex, VibrationParams vibration)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 701 |
| `VibrateController` | `XboxSDKStub` | `bool VibrateController(int playerIndex, VibrationParams vibration)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 532 |
| `Width` | `Resolution` | `int Width` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 129 |
| `WriteSpeedMBps` | `StorageInfo` | `uint WriteSpeedMBps` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 109 |
| `XboxSDKStub` | `XboxSDKStub` | `XboxSDKStub(bool isSeriesS = false)` | `YamaEngine/Platforms/ConsoleSDKAbstraction.cs` | 463 |
