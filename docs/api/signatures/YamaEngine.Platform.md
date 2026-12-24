# 签名倒排索引 · `YamaEngine.Platform`

> 839 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 839 |
| 不同成员名 | 615 |
| 涉及类型 | 37 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `32` | `SDLEvent` | `fixed byte Text[32]` | `YamaEngine/Platform/SDL2Window.cs` | 617 |
| `AASSET_MODE_BUFFER` | `AndroidNative` | `const int AASSET_MODE_BUFFER     = 3` | `YamaEngine/Platform/AndroidAdapter.cs` | 101 |
| `AASSET_MODE_RANDOM` | `AndroidNative` | `const int AASSET_MODE_RANDOM     = 1` | `YamaEngine/Platform/AndroidAdapter.cs` | 99 |
| `AASSET_MODE_STREAMING` | `AndroidNative` | `const int AASSET_MODE_STREAMING  = 2` | `YamaEngine/Platform/AndroidAdapter.cs` | 100 |
| `AASSET_MODE_UNKNOWN` | `AndroidNative` | `const int AASSET_MODE_UNKNOWN   = 0` | `YamaEngine/Platform/AndroidAdapter.cs` | 98 |
| `AAssetManager_fromJava` | `AndroidNative` | `static extern IntPtr AAssetManager_fromJava(IntPtr env, IntPtr assetManager)` | `YamaEngine/Platform/AndroidAdapter.cs` | 95 |
| `AAssetManager_open` | `AndroidNative` | `static extern IntPtr AAssetManager_open(IntPtr mgr,` | `YamaEngine/Platform/AndroidAdapter.cs` | 78 |
| `AAsset_close` | `AndroidNative` | `static extern void AAsset_close(IntPtr asset)` | `YamaEngine/Platform/AndroidAdapter.cs` | 83 |
| `AAsset_getLength` | `AndroidNative` | `static extern long AAsset_getLength(IntPtr asset)` | `YamaEngine/Platform/AndroidAdapter.cs` | 91 |
| `AAsset_read` | `AndroidNative` | `static extern int AAsset_read(IntPtr asset, byte[] buf, int count)` | `YamaEngine/Platform/AndroidAdapter.cs` | 87 |
| `ANDROID_LOG_DEBUG` | `AndroidNative` | `const int ANDROID_LOG_DEBUG   = 3` | `YamaEngine/Platform/AndroidAdapter.cs` | 62 |
| `ANDROID_LOG_ERROR` | `AndroidNative` | `const int ANDROID_LOG_ERROR   = 6` | `YamaEngine/Platform/AndroidAdapter.cs` | 65 |
| `ANDROID_LOG_FATAL` | `AndroidNative` | `const int ANDROID_LOG_FATAL   = 7` | `YamaEngine/Platform/AndroidAdapter.cs` | 66 |
| `ANDROID_LOG_INFO` | `AndroidNative` | `const int ANDROID_LOG_INFO    = 4` | `YamaEngine/Platform/AndroidAdapter.cs` | 63 |
| `ANDROID_LOG_VERBOSE` | `AndroidNative` | `const int ANDROID_LOG_VERBOSE = 2` | `YamaEngine/Platform/AndroidAdapter.cs` | 61 |
| `ANDROID_LOG_WARN` | `AndroidNative` | `const int ANDROID_LOG_WARN    = 5` | `YamaEngine/Platform/AndroidAdapter.cs` | 64 |
| `ANativeActivity_fromJava` | `AndroidNative` | `static extern IntPtr ANativeActivity_fromJava(IntPtr env, IntPtr activity)` | `YamaEngine/Platform/AndroidAdapter.cs` | 42 |
| `ANativeActivity_getCachePath` | `AndroidNative` | `static extern IntPtr ANativeActivity_getCachePath(IntPtr activity, out int length)` | `YamaEngine/Platform/AndroidAdapter.cs` | 115 |
| `ANativeActivity_getExternalFilesDir` | `AndroidNative` | `static extern IntPtr ANativeActivity_getExternalFilesDir(IntPtr activity, out int length)` | `YamaEngine/Platform/AndroidAdapter.cs` | 111 |
| `ANativeActivity_getInternalDataPath` | `AndroidNative` | `static extern IntPtr ANativeActivity_getInternalDataPath(IntPtr activity, out int length)` | `YamaEngine/Platform/AndroidAdapter.cs` | 107 |
| `ANativeActivity_hideSoftInput` | `AndroidNative` | `static extern void ANativeActivity_hideSoftInput(IntPtr activity, int flags)` | `YamaEngine/Platform/AndroidAdapter.cs` | 50 |
| `ANativeActivity_showSoftInput` | `AndroidNative` | `static extern void ANativeActivity_showSoftInput(IntPtr activity, int flags)` | `YamaEngine/Platform/AndroidAdapter.cs` | 46 |
| `ANativeWindow_createVulkanSurface` | `AndroidNative` | `static extern int ANativeWindow_createVulkanSurface(` | `YamaEngine/Platform/AndroidAdapter.cs` | 127 |
| `ANativeWindow_getRefreshRate` | `AndroidNative` | `static extern float ANativeWindow_getRefreshRate(IntPtr window)` | `YamaEngine/Platform/AndroidAdapter.cs` | 121 |
| `Accumulator` | `PlatformClock` | `float Accumulator` | `YamaEngine/Platform/PlatformClock.cs` | 93 |
| `Action` | `TouchAction` | `TouchAction Action` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 153 |
| `Action` | `TouchActionType` | `TouchActionType Action` | `YamaEngine/Platform/AndroidAdapter.cs` | 178 |
| `ActiveTouchCount` | `HarmonyOSInputAdapter` | `int ActiveTouchCount` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 885 |
| `ActiveTouchCount` | `SDL2InputAdapter` | `int ActiveTouchCount` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 489 |
| `ActiveTouchCount` | `TouchGestureType` | `int ActiveTouchCount` | `YamaEngine/Platform/SDL2Window.cs` | 1192 |
| `AndroidVersion` | `GPUType` | `string AndroidVersion` | `YamaEngine/Platform/AndroidAdapter.cs` | 242 |
| `AssetManagerPtr` | `AndroidFileSystemPaths` | `IntPtr AssetManagerPtr` | `YamaEngine/Platform/AndroidAdapter.cs` | 358 |
| `Audio` | `HarmonyOSPlatformAdapter` | `IPlatformAudio Audio` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 789 |
| `Audio` | `SDL2Platform` | `IPlatformAudio Audio` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 598 |
| `AvailableMemoryMB` | `GPUType` | `long AvailableMemoryMB` | `YamaEngine/Platform/AndroidAdapter.cs` | 248 |
| `Axes` | `TouchGestureType` | `short[] Axes` | `YamaEngine/Platform/SDL2Window.cs` | 966 |
| `Axis` | `SDLEvent` | `byte Axis` | `YamaEngine/Platform/SDL2Window.cs` | 587 |
| `AxisDeadzone` | `TouchGestureType` | `float[] AxisDeadzone` | `YamaEngine/Platform/SDL2Window.cs` | 968 |
| `BUTTON_LEFT` | `WindowPlatform` | `const byte BUTTON_LEFT   = 1` | `YamaEngine/Platform/SDL2Window.cs` | 473 |
| `BUTTON_MIDDLE` | `WindowPlatform` | `const byte BUTTON_MIDDLE = 2` | `YamaEngine/Platform/SDL2Window.cs` | 474 |
| `BUTTON_RIGHT` | `WindowPlatform` | `const byte BUTTON_RIGHT  = 3` | `YamaEngine/Platform/SDL2Window.cs` | 475 |
| `BuildAppDataPath` | `BasePlatformFileSystem` | `abstract string BuildAppDataPath()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 341 |
| `BuildAppDataPath` | `GenericPlatformFileSystem` | `override string BuildAppDataPath()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 510 |
| `BuildAppDataPath` | `HarmonyOSFileSystemAdapter` | `override string BuildAppDataPath()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 897 |
| `BusType` | `InputDeviceType` | `string BusType` | `YamaEngine/Platform/LinuxAdapter.cs` | 420 |
| `Button` | `SDLEvent` | `byte Button` | `YamaEngine/Platform/SDL2Window.cs` | 547 |
| `Button` | `SDLEvent` | `byte Button` | `YamaEngine/Platform/SDL2Window.cs` | 598 |
| `Button` | `SDLEvent` | `byte Button` | `YamaEngine/Platform/SDL2Window.cs` | 682 |
| `ButtonPress` | `LinuxNative` | `const int ButtonPress = 4` | `YamaEngine/Platform/LinuxAdapter.cs` | 70 |
| `ButtonRelease` | `LinuxNative` | `const int ButtonRelease = 5` | `YamaEngine/Platform/LinuxAdapter.cs` | 71 |
| `Buttons` | `TouchGestureType` | `byte[] Buttons` | `YamaEngine/Platform/SDL2Window.cs` | 967 |
| `COLOR_SPACE_DISPLAY_P3` | `HarmonyOSNative` | `const int COLOR_SPACE_DISPLAY_P3 = 1` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 131 |
| `COLOR_SPACE_SRGB` | `HarmonyOSNative` | `const int COLOR_SPACE_SRGB = 0` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 130 |
| `CONTROLLERAXISMOTION` | `WindowPlatform` | `const uint CONTROLLERAXISMOTION      = 0x650` | `YamaEngine/Platform/SDL2Window.cs` | 412 |
| `CONTROLLERBUTTONDOWN` | `WindowPlatform` | `const uint CONTROLLERBUTTONDOWN      = 0x651` | `YamaEngine/Platform/SDL2Window.cs` | 413 |
| `CONTROLLERBUTTONUP` | `WindowPlatform` | `const uint CONTROLLERBUTTONUP        = 0x652` | `YamaEngine/Platform/SDL2Window.cs` | 414 |
| `CONTROLLERDEVICEADDED` | `WindowPlatform` | `const uint CONTROLLERDEVICEADDED     = 0x660` | `YamaEngine/Platform/SDL2Window.cs` | 415 |
| `CONTROLLERDEVICEREMOVED` | `WindowPlatform` | `const uint CONTROLLERDEVICEREMOVED   = 0x661` | `YamaEngine/Platform/SDL2Window.cs` | 416 |
| `CONTROLLER_AXIS_LEFTX` | `WindowPlatform` | `const int CONTROLLER_AXIS_LEFTX        = 0` | `YamaEngine/Platform/SDL2Window.cs` | 448 |
| `CONTROLLER_AXIS_LEFTY` | `WindowPlatform` | `const int CONTROLLER_AXIS_LEFTY        = 1` | `YamaEngine/Platform/SDL2Window.cs` | 449 |
| `CONTROLLER_AXIS_RIGHTX` | `WindowPlatform` | `const int CONTROLLER_AXIS_RIGHTX       = 2` | `YamaEngine/Platform/SDL2Window.cs` | 450 |
| `CONTROLLER_AXIS_RIGHTY` | `WindowPlatform` | `const int CONTROLLER_AXIS_RIGHTY       = 3` | `YamaEngine/Platform/SDL2Window.cs` | 451 |
| `CONTROLLER_AXIS_TRIGGERLEFT` | `WindowPlatform` | `const int CONTROLLER_AXIS_TRIGGERLEFT  = 4` | `YamaEngine/Platform/SDL2Window.cs` | 452 |
| `CONTROLLER_AXIS_TRIGGERRIGHT` | `WindowPlatform` | `const int CONTROLLER_AXIS_TRIGGERRIGHT = 5` | `YamaEngine/Platform/SDL2Window.cs` | 453 |
| `CONTROLLER_BUTTON_A` | `WindowPlatform` | `const int CONTROLLER_BUTTON_A             = 0` | `YamaEngine/Platform/SDL2Window.cs` | 456 |
| `CONTROLLER_BUTTON_B` | `WindowPlatform` | `const int CONTROLLER_BUTTON_B             = 1` | `YamaEngine/Platform/SDL2Window.cs` | 457 |
| `CONTROLLER_BUTTON_BACK` | `WindowPlatform` | `const int CONTROLLER_BUTTON_BACK          = 4` | `YamaEngine/Platform/SDL2Window.cs` | 460 |
| `CONTROLLER_BUTTON_DPAD_DOWN` | `WindowPlatform` | `const int CONTROLLER_BUTTON_DPAD_DOWN     = 12` | `YamaEngine/Platform/SDL2Window.cs` | 468 |
| `CONTROLLER_BUTTON_DPAD_LEFT` | `WindowPlatform` | `const int CONTROLLER_BUTTON_DPAD_LEFT     = 13` | `YamaEngine/Platform/SDL2Window.cs` | 469 |
| `CONTROLLER_BUTTON_DPAD_RIGHT` | `WindowPlatform` | `const int CONTROLLER_BUTTON_DPAD_RIGHT    = 14` | `YamaEngine/Platform/SDL2Window.cs` | 470 |
| `CONTROLLER_BUTTON_DPAD_UP` | `WindowPlatform` | `const int CONTROLLER_BUTTON_DPAD_UP       = 11` | `YamaEngine/Platform/SDL2Window.cs` | 467 |
| `CONTROLLER_BUTTON_GUIDE` | `WindowPlatform` | `const int CONTROLLER_BUTTON_GUIDE         = 5` | `YamaEngine/Platform/SDL2Window.cs` | 461 |
| `CONTROLLER_BUTTON_LEFTSHOULDER` | `WindowPlatform` | `const int CONTROLLER_BUTTON_LEFTSHOULDER  = 9` | `YamaEngine/Platform/SDL2Window.cs` | 465 |
| `CONTROLLER_BUTTON_LEFTSTICK` | `WindowPlatform` | `const int CONTROLLER_BUTTON_LEFTSTICK     = 7` | `YamaEngine/Platform/SDL2Window.cs` | 463 |
| `CONTROLLER_BUTTON_RIGHTSHOULDER` | `WindowPlatform` | `const int CONTROLLER_BUTTON_RIGHTSHOULDER = 10` | `YamaEngine/Platform/SDL2Window.cs` | 466 |
| `CONTROLLER_BUTTON_RIGHTSTICK` | `WindowPlatform` | `const int CONTROLLER_BUTTON_RIGHTSTICK    = 8` | `YamaEngine/Platform/SDL2Window.cs` | 464 |
| `CONTROLLER_BUTTON_START` | `WindowPlatform` | `const int CONTROLLER_BUTTON_START         = 6` | `YamaEngine/Platform/SDL2Window.cs` | 462 |
| `CONTROLLER_BUTTON_X` | `WindowPlatform` | `const int CONTROLLER_BUTTON_X             = 2` | `YamaEngine/Platform/SDL2Window.cs` | 458 |
| `CONTROLLER_BUTTON_Y` | `WindowPlatform` | `const int CONTROLLER_BUTTON_Y             = 3` | `YamaEngine/Platform/SDL2Window.cs` | 459 |
| `CacheDir` | `AndroidFileSystemPaths` | `string CacheDir` | `YamaEngine/Platform/AndroidAdapter.cs` | 346 |
| `CacheDir` | `HarmonyOSFileSystemPaths` | `string CacheDir` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 238 |
| `CallJavaMethod` | `AndroidAdapter` | `object? CallJavaMethod(string className, string methodName, string signature, object?[]? args)` | `YamaEngine/Platform/AndroidAdapter.cs` | 692 |
| `Capabilities` | `HarmonyOSPlatformAdapter` | `IPlatformCapabilities Capabilities` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 784 |
| `Capabilities` | `SDL2Platform` | `IPlatformCapabilities Capabilities` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 599 |
| `CheckPermissions` | `LinuxAdapter` | `static bool CheckPermissions(string path, bool read = true, bool write = false, bool execute = false)` | `YamaEngine/Platform/LinuxAdapter.cs` | 658 |
| `Clicks` | `SDLEvent` | `byte Clicks` | `YamaEngine/Platform/SDL2Window.cs` | 549 |
| `Clicks` | `SDLEvent` | `byte Clicks` | `YamaEngine/Platform/SDL2Window.cs` | 684 |
| `ClientMessage` | `LinuxNative` | `const int ClientMessage = 33` | `YamaEngine/Platform/LinuxAdapter.cs` | 65 |
| `CloseAllWindows` | `TouchGestureType` | `static void CloseAllWindows()` | `YamaEngine/Platform/SDL2Window.cs` | 1745 |
| `ConfigureNotify` | `LinuxNative` | `const int ConfigureNotify = 22` | `YamaEngine/Platform/LinuxAdapter.cs` | 67 |
| `ConsumeFixedSteps` | `PlatformClock` | `int ConsumeFixedSteps()` | `YamaEngine/Platform/PlatformClock.cs` | 193 |
| `Create` | `HarmonyOSWindowAdapter` | `void Create(string title, int width, int height, bool fullScreen = false)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 833 |
| `Create` | `SDL2WindowAdapter` | `void Create(string title, int width, int height, bool fullScreen = false)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 402 |
| `Create` | `TouchGestureType` | `void Create(bool useVulkan = false, bool fullScreen = false, bool highDpi = true)` | `YamaEngine/Platform/SDL2Window.cs` | 1366 |
| `Create` | `Win32Window` | `void Create()` | `YamaEngine/Platform/Win32Window.cs` | 172 |
| `CreatePlatform` | `PlatformFactory` | `static IPlatform CreatePlatform(` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 664 |
| `CreatePlatform` | `PlatformFactory` | `static IPlatform CreatePlatform(` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 677 |
| `CreateVulkanSurface` | `AndroidAdapter` | `ulong CreateVulkanSurface(IntPtr vulkanInstance)` | `YamaEngine/Platform/AndroidAdapter.cs` | 708 |
| `CreateVulkanSurface` | `HarmonyOSAdapter` | `ulong CreateVulkanSurface(IntPtr vulkanInstance)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 526 |
| `CreateVulkanSurface` | `HarmonyOSWindowAdapter` | `bool CreateVulkanSurface(IntPtr vkInstance, out ulong surface)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 849 |
| `CreateVulkanSurface` | `SDL2WindowAdapter` | `bool CreateVulkanSurface(IntPtr vulkanInstance, out ulong surface)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 428 |
| `CreateVulkanSurface` | `TouchGestureType` | `bool CreateVulkanSurface(IntPtr vulkanInstance, out ulong surface)` | `YamaEngine/Platform/SDL2Window.cs` | 1465 |
| `Current` | `PlatformFactory` | `static IPlatform Current` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 649 |
| `CurrentPlatform` | `WindowPlatform` | `static WindowPlatform CurrentPlatform` | `YamaEngine/Platform/SDL2Window.cs` | 59 |
| `CurrentY` | `TouchGestureType` | `float CurrentX, CurrentY` | `YamaEngine/Platform/SDL2Window.cs` | 909 |
| `DROPFILE` | `WindowPlatform` | `const uint DROPFILE                 = 0x1000` | `YamaEngine/Platform/SDL2Window.cs` | 417 |
| `DX` | `SDLEvent` | `float DX` | `YamaEngine/Platform/SDL2Window.cs` | 576 |
| `DX` | `SDLEvent` | `float DX` | `YamaEngine/Platform/SDL2Window.cs` | 707 |
| `DY` | `SDLEvent` | `float DY` | `YamaEngine/Platform/SDL2Window.cs` | 577 |
| `DY` | `SDLEvent` | `float DY` | `YamaEngine/Platform/SDL2Window.cs` | 708 |
| `Data1` | `SDLEvent` | `int Data1` | `YamaEngine/Platform/SDL2Window.cs` | 508 |
| `Data2` | `SDLEvent` | `int Data2` | `YamaEngine/Platform/SDL2Window.cs` | 509 |
| `DeltaTime` | `PlatformClock` | `float DeltaTime` | `YamaEngine/Platform/PlatformClock.cs` | 64 |
| `DeltaX` | `SDLEvent` | `int DeltaX` | `YamaEngine/Platform/SDL2Window.cs` | 671 |
| `DeltaY` | `SDLEvent` | `int DeltaY` | `YamaEngine/Platform/SDL2Window.cs` | 672 |
| `Destroy` | `HarmonyOSWindowAdapter` | `void Destroy()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 838 |
| `Destroy` | `PlatformFactory` | `static void Destroy()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 758 |
| `Destroy` | `SDL2WindowAdapter` | `void Destroy()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 408 |
| `Destroy` | `TouchGestureType` | `void Destroy()` | `YamaEngine/Platform/SDL2Window.cs` | 1451 |
| `DestroyNotify` | `LinuxNative` | `const int DestroyNotify = 17` | `YamaEngine/Platform/LinuxAdapter.cs` | 77 |
| `Detect` | `LinuxGPUInfo` | `static LinuxGPUInfo Detect()` | `YamaEngine/Platform/LinuxAdapter.cs` | 297 |
| `DeviceCapabilities` | `HarmonyOSAdapter` | `HarmonyOSDeviceCapabilities DeviceCapabilities` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 305 |
| `DeviceInfo` | `AndroidAdapter` | `AndroidDeviceInfo DeviceInfo` | `YamaEngine/Platform/AndroidAdapter.cs` | 420 |
| `DeviceMemoryBytes` | `DefaultPlatformCapabilities` | `ulong DeviceMemoryBytes` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 562 |
| `DevicePath` | `EvdevDeviceInfo` | `string DevicePath` | `YamaEngine/Platform/LinuxAdapter.cs` | 392 |
| `Direction` | `SDLEvent` | `uint Direction` | `YamaEngine/Platform/SDL2Window.cs` | 564 |
| `Display` | `XEvent` | `IntPtr Display` | `YamaEngine/Platform/LinuxAdapter.cs` | 174 |
| `Dispose` | `AndroidAdapter` | `void Dispose()` | `YamaEngine/Platform/AndroidAdapter.cs` | 772 |
| `Dispose` | `BasePlatformAudio` | `void Dispose()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 379 |
| `Dispose` | `HarmonyOSAdapter` | `void Dispose()` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 598 |
| `Dispose` | `HarmonyOSInputAdapter` | `void Dispose()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 888 |
| `Dispose` | `HarmonyOSPlatformAdapter` | `void Dispose()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 813 |
| `Dispose` | `HarmonyOSWindowAdapter` | `void Dispose()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 860 |
| `Dispose` | `LinuxAdapter` | `void Dispose()` | `YamaEngine/Platform/LinuxAdapter.cs` | 789 |
| `Dispose` | `SDL2InputAdapter` | `void Dispose()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 497 |
| `Dispose` | `SDL2Platform` | `void Dispose()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 625 |
| `Dispose` | `SDL2WindowAdapter` | `void Dispose()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 455 |
| `Dispose` | `TouchGestureType` | `void Dispose()` | `YamaEngine/Platform/SDL2Window.cs` | 1208 |
| `Dispose` | `TouchGestureType` | `void Dispose()` | `YamaEngine/Platform/SDL2Window.cs` | 1756 |
| `Dispose` | `Win32Window` | `void Dispose()` | `YamaEngine/Platform/Win32Window.cs` | 393 |
| `Distance` | `TouchGestureType` | `float Distance` | `YamaEngine/Platform/SDL2Window.cs` | 754 |
| `DistanceTraveled` | `TouchGestureType` | `float DistanceTraveled` | `YamaEngine/Platform/SDL2Window.cs` | 911 |
| `Distribution` | `LinuxAdapter` | `LinuxDistributionInfo Distribution` | `YamaEngine/Platform/LinuxAdapter.cs` | 459 |
| `DpiScale` | `HarmonyOSWindowAdapter` | `float DpiScale` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 848 |
| `DpiScale` | `SDL2WindowAdapter` | `float DpiScale` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 426 |
| `DpiScale` | `TouchGestureType` | `float DpiScale` | `YamaEngine/Platform/SDL2Window.cs` | 1292 |
| `DpiX` | `HarmonyOSDeviceCapabilities` | `int DpiX` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 202 |
| `DpiY` | `HarmonyOSDeviceCapabilities` | `int DpiY` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 205 |
| `DrawableHeight` | `TouchGestureType` | `int DrawableHeight` | `YamaEngine/Platform/SDL2Window.cs` | 1280 |
| `DrawableWidth` | `TouchGestureType` | `int DrawableWidth` | `YamaEngine/Platform/SDL2Window.cs` | 1277 |
| `DriverName` | `LinuxGPUInfo` | `string DriverName` | `YamaEngine/Platform/LinuxAdapter.cs` | 282 |
| `DropFileEventArgs` | `SDLEvent` | `DropFileEventArgs(string path)` | `YamaEngine/Platform/SDL2Window.cs` | 722 |
| `EndY` | `TouchGestureType` | `float EndX, EndY` | `YamaEngine/Platform/SDL2Window.cs` | 908 |
| `EngineDir` | `AndroidFileSystemPaths` | `string EngineDir` | `YamaEngine/Platform/AndroidAdapter.cs` | 352 |
| `EngineDir` | `HarmonyOSFileSystemPaths` | `string EngineDir` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 244 |
| `EnsureDirectory` | `AndroidFileSystemPaths` | `void EnsureDirectory(string path)` | `YamaEngine/Platform/AndroidAdapter.cs` | 372 |
| `EnsureDirectoryExists` | `BasePlatformFileSystem` | `virtual void EnsureDirectoryExists(string path)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 328 |
| `Event` | `SDLEvent` | `byte Event` | `YamaEngine/Platform/SDL2Window.cs` | 506 |
| `Expose` | `LinuxNative` | `const int Expose = 12` | `YamaEngine/Platform/LinuxAdapter.cs` | 78 |
| `ExternalFilesDir` | `AndroidFileSystemPaths` | `string ExternalFilesDir` | `YamaEngine/Platform/AndroidAdapter.cs` | 340 |
| `ExternalStorageRoot` | `AndroidFileSystemPaths` | `string ExternalStorageRoot` | `YamaEngine/Platform/AndroidAdapter.cs` | 343 |
| `FALSE` | `WindowPlatform` | `const int FALSE = 0` | `YamaEngine/Platform/SDL2Window.cs` | 396 |
| `FINGERDOWN` | `WindowPlatform` | `const uint FINGERDOWN               = 0x700` | `YamaEngine/Platform/SDL2Window.cs` | 409 |
| `FINGERMOTION` | `WindowPlatform` | `const uint FINGERMOTION             = 0x702` | `YamaEngine/Platform/SDL2Window.cs` | 411 |
| `FINGERUP` | `WindowPlatform` | `const uint FINGERUP                 = 0x701` | `YamaEngine/Platform/SDL2Window.cs` | 410 |
| `FPS` | `PlatformClock` | `float FPS` | `YamaEngine/Platform/PlatformClock.cs` | 73 |
| `FULLSCREEN_FULLSCREEN` | `WindowPlatform` | `const uint FULLSCREEN_FULLSCREEN     = WINDOW_FULLSCREEN` | `YamaEngine/Platform/SDL2Window.cs` | 484 |
| `FULLSCREEN_FULLSCREEN_DESKTOP` | `WindowPlatform` | `const uint FULLSCREEN_FULLSCREEN_DESKTOP = 0x00001001` | `YamaEngine/Platform/SDL2Window.cs` | 485 |
| `FULLSCREEN_OFF` | `WindowPlatform` | `const uint FULLSCREEN_OFF           = 0x00000000` | `YamaEngine/Platform/SDL2Window.cs` | 482 |
| `FULLSCREEN_WINDOWED` | `WindowPlatform` | `const uint FULLSCREEN_WINDOWED       = 0x00000001` | `YamaEngine/Platform/SDL2Window.cs` | 483 |
| `F_OK` | `LinuxNative` | `const int F_OK = 0` | `YamaEngine/Platform/LinuxAdapter.cs` | 151 |
| `File` | `SDLEvent` | `IntPtr File` | `YamaEngine/Platform/SDL2Window.cs` | 626 |
| `FilePath` | `SDLEvent` | `string FilePath` | `YamaEngine/Platform/SDL2Window.cs` | 720 |
| `FileSystem` | `HarmonyOSPlatformAdapter` | `IPlatformFileSystem FileSystem` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 788 |
| `FileSystem` | `SDL2Platform` | `IPlatformFileSystem FileSystem` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 597 |
| `FileSystemPaths` | `AndroidAdapter` | `AndroidFileSystemPaths FileSystemPaths` | `YamaEngine/Platform/AndroidAdapter.cs` | 423 |
| `FileSystemPaths` | `HarmonyOSAdapter` | `HarmonyOSFileSystemPaths FileSystemPaths` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 308 |
| `FilesDir` | `HarmonyOSFileSystemPaths` | `string FilesDir` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 235 |
| `FingerID` | `SDLEvent` | `long FingerID` | `YamaEngine/Platform/SDL2Window.cs` | 573 |
| `FingerId` | `SDLEvent` | `long FingerId` | `YamaEngine/Platform/SDL2Window.cs` | 704 |
| `FingerId` | `TouchAction` | `int FingerId` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 156 |
| `FingerId` | `TouchGestureType` | `readonly long FingerId` | `YamaEngine/Platform/SDL2Window.cs` | 906 |
| `FixedTimeStep` | `PlatformClock` | `float FixedTimeStep` | `YamaEngine/Platform/PlatformClock.cs` | 79 |
| `FocusIn` | `LinuxNative` | `const int FocusIn = 9` | `YamaEngine/Platform/LinuxAdapter.cs` | 73 |
| `FocusOut` | `LinuxNative` | `const int FocusOut = 10` | `YamaEngine/Platform/LinuxAdapter.cs` | 74 |
| `GLContext` | `TouchGestureType` | `IntPtr GLContext` | `YamaEngine/Platform/SDL2Window.cs` | 1268 |
| `GL_CONTEXT_MAJOR_VERSION` | `WindowPlatform` | `const int GL_CONTEXT_MAJOR_VERSION   = 0x0001` | `YamaEngine/Platform/SDL2Window.cs` | 390 |
| `GL_CONTEXT_MINOR_VERSION` | `WindowPlatform` | `const int GL_CONTEXT_MINOR_VERSION   = 0x0002` | `YamaEngine/Platform/SDL2Window.cs` | 391 |
| `GL_CONTEXT_PROFILE_CORE` | `WindowPlatform` | `const int GL_CONTEXT_PROFILE_CORE    = 0x0001` | `YamaEngine/Platform/SDL2Window.cs` | 393 |
| `GL_CONTEXT_PROFILE_ES` | `WindowPlatform` | `const int GL_CONTEXT_PROFILE_ES      = 0x0004` | `YamaEngine/Platform/SDL2Window.cs` | 394 |
| `GL_CONTEXT_PROFILE_MASK` | `WindowPlatform` | `const int GL_CONTEXT_PROFILE_MASK    = 0x0003` | `YamaEngine/Platform/SDL2Window.cs` | 392 |
| `GPUInfo` | `LinuxAdapter` | `LinuxGPUInfo GPUInfo` | `YamaEngine/Platform/LinuxAdapter.cs` | 462 |
| `GPURenderer` | `AndroidDeviceInfo` | `string GPURenderer` | `YamaEngine/Platform/AndroidAdapter.cs` | 215 |
| `GPURenderer` | `HarmonyOSDeviceCapabilities` | `string GPURenderer` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 190 |
| `GPUVendor` | `AndroidDeviceInfo` | `string GPUVendor` | `YamaEngine/Platform/AndroidAdapter.cs` | 218 |
| `GamepadCount` | `HarmonyOSInputAdapter` | `int GamepadCount` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 880 |
| `GamepadCount` | `SDL2InputAdapter` | `int GamepadCount` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 484 |
| `GamepadCount` | `TouchGestureType` | `int GamepadCount` | `YamaEngine/Platform/SDL2Window.cs` | 1153 |
| `GamepadRumble` | `HarmonyOSInputAdapter` | `bool GamepadRumble(int gp, ushort lf, ushort hf, uint ms)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 883 |
| `GamepadRumble` | `SDL2InputAdapter` | `bool GamepadRumble(int gp, ushort lf, ushort hf, uint ms)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 487 |
| `GamepadRumble` | `TouchGestureType` | `bool GamepadRumble(int gamepadIndex, ushort lowFreq, ushort highFreq, uint durationMs)` | `YamaEngine/Platform/SDL2Window.cs` | 1184 |
| `GamepadState` | `TouchGestureType` | `GamepadState(IntPtr handle, string name, int axisCount)` | `YamaEngine/Platform/SDL2Window.cs` | 970 |
| `GenericPlatformFileSystem` | `GenericPlatformFileSystem` | `GenericPlatformFileSystem(WindowPlatform platform)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 508 |
| `Gesture` | `TouchGestureType` | `TouchGestureType Gesture` | `YamaEngine/Platform/SDL2Window.cs` | 751 |
| `GetAllWindows` | `TouchGestureType` | `static IReadOnlyList<SDL2Window> GetAllWindows()` | `YamaEngine/Platform/SDL2Window.cs` | 1742 |
| `GetAppDataPath` | `BasePlatformFileSystem` | `virtual string GetAppDataPath()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 266 |
| `GetAssetPath` | `AndroidFileSystemPaths` | `string GetAssetPath(string assetRelativePath)` | `YamaEngine/Platform/AndroidAdapter.cs` | 361 |
| `GetAssetsDir` | `BasePlatformFileSystem` | `virtual string GetAssetsDir()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 293 |
| `GetAudioDeviceCount` | `BasePlatformAudio` | `abstract int GetAudioDeviceCount()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 357 |
| `GetAudioDeviceCount` | `GenericPlatformAudio` | `override int GetAudioDeviceCount()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 541 |
| `GetAudioDeviceName` | `BasePlatformAudio` | `abstract string GetAudioDeviceName(int index)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 361 |
| `GetAudioDeviceName` | `GenericPlatformAudio` | `override string GetAudioDeviceName(int index)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 543 |
| `GetCachePath` | `HarmonyOSFileSystemPaths` | `string GetCachePath(string relativePath)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 263 |
| `GetConfigDir` | `BasePlatformFileSystem` | `virtual string GetConfigDir()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 299 |
| `GetDefaultBufferSize` | `BasePlatformAudio` | `virtual int GetDefaultBufferSize()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 373 |
| `GetDefaultOutputDevice` | `BasePlatformAudio` | `abstract string GetDefaultOutputDevice()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 359 |
| `GetDefaultOutputDevice` | `GenericPlatformAudio` | `override string GetDefaultOutputDevice()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 542 |
| `GetDefaultSampleRate` | `BasePlatformAudio` | `virtual int GetDefaultSampleRate()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 370 |
| `GetDrawableSize` | `HarmonyOSWindowAdapter` | `(int Width, int Height) GetDrawableSize()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 840 |
| `GetDrawableSize` | `SDL2WindowAdapter` | `(int Width, int Height) GetDrawableSize()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 412 |
| `GetEngineDir` | `BasePlatformFileSystem` | `virtual string GetEngineDir()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 280 |
| `GetEngineDir` | `HarmonyOSFileSystemAdapter` | `override string GetEngineDir()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 902 |
| `GetExecutableDir` | `BasePlatformFileSystem` | `virtual string GetExecutableDir()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 335 |
| `GetExternalPath` | `AndroidFileSystemPaths` | `string GetExternalPath(string relativePath)` | `YamaEngine/Platform/AndroidAdapter.cs` | 368 |
| `GetFilesPath` | `HarmonyOSFileSystemPaths` | `string GetFilesPath(string relativePath)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 257 |
| `GetGamepadAxis` | `HarmonyOSInputAdapter` | `float GetGamepadAxis(int gp, int axis)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 881 |
| `GetGamepadAxis` | `SDL2InputAdapter` | `float GetGamepadAxis(int gamepadIndex, int axis)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 485 |
| `GetGamepadAxis` | `TouchGestureType` | `float GetGamepadAxis(int gamepadIndex, int axis)` | `YamaEngine/Platform/SDL2Window.cs` | 1160 |
| `GetGamepadButton` | `HarmonyOSInputAdapter` | `bool GetGamepadButton(int gp, int btn)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 882 |
| `GetGamepadButton` | `SDL2InputAdapter` | `bool GetGamepadButton(int gamepadIndex, int button)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 486 |
| `GetGamepadButton` | `TouchGestureType` | `bool GetGamepadButton(int gamepadIndex, int button)` | `YamaEngine/Platform/SDL2Window.cs` | 1168 |
| `GetGamepadName` | `TouchGestureType` | `string GetGamepadName(int index)` | `YamaEngine/Platform/SDL2Window.cs` | 1156 |
| `GetHandle` | `HarmonyOSWindowAdapter` | `IntPtr GetHandle()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 842 |
| `GetHandle` | `SDL2WindowAdapter` | `IntPtr GetHandle()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 416 |
| `GetInternalPath` | `AndroidFileSystemPaths` | `string GetInternalPath(string relativePath)` | `YamaEngine/Platform/AndroidAdapter.cs` | 364 |
| `GetLogDir` | `BasePlatformFileSystem` | `virtual string GetLogDir()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 305 |
| `GetMouseDelta` | `HarmonyOSInputAdapter` | `(int DeltaX, int DeltaY) GetMouseDelta()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 877 |
| `GetMouseDelta` | `SDL2InputAdapter` | `(int DeltaX, int DeltaY) GetMouseDelta()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 481 |
| `GetMouseDelta` | `TouchGestureType` | `(int DeltaX, int DeltaY) GetMouseDelta()` | `YamaEngine/Platform/SDL2Window.cs` | 1149 |
| `GetMousePosition` | `HarmonyOSInputAdapter` | `(int X, int Y) GetMousePosition()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 876 |
| `GetMousePosition` | `SDL2InputAdapter` | `(int X, int Y) GetMousePosition()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 480 |
| `GetMousePosition` | `TouchGestureType` | `(int X, int Y) GetMousePosition()` | `YamaEngine/Platform/SDL2Window.cs` | 1146 |
| `GetRecommendedQualityLevel` | `GPUType` | `int GetRecommendedQualityLevel()` | `YamaEngine/Platform/AndroidAdapter.cs` | 289 |
| `GetShaderDir` | `BasePlatformFileSystem` | `virtual string GetShaderDir()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 287 |
| `GetSize` | `HarmonyOSWindowAdapter` | `(int Width, int Height) GetSize()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 839 |
| `GetSize` | `SDL2WindowAdapter` | `(int Width, int Height) GetSize()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 410 |
| `GetTempPath` | `BasePlatformFileSystem` | `virtual string GetTempPath()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 273 |
| `GetTempPath` | `HarmonyOSFileSystemAdapter` | `override string GetTempPath()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 907 |
| `GetVulkanConfig` | `LinuxAdapter` | `LinuxVulkanConfig GetVulkanConfig()` | `YamaEngine/Platform/LinuxAdapter.cs` | 740 |
| `GetVulkanInstanceExtensions` | `TouchGestureType` | `string[] GetVulkanInstanceExtensions()` | `YamaEngine/Platform/SDL2Window.cs` | 1476 |
| `GetX11ScreenResolution` | `LinuxAdapter` | `(int Width, int Height) GetX11ScreenResolution()` | `YamaEngine/Platform/LinuxAdapter.cs` | 698 |
| `Handle` | `TouchGestureType` | `IntPtr Handle` | `YamaEngine/Platform/SDL2Window.cs` | 964 |
| `Handle` | `TouchGestureType` | `IntPtr Handle` | `YamaEngine/Platform/SDL2Window.cs` | 1265 |
| `Handle` | `Win32Window` | `IntPtr Handle` | `YamaEngine/Platform/Win32Window.cs` | 94 |
| `HandleTouchEvent` | `TouchGestureType` | `void HandleTouchEvent(TouchEventArgs e)` | `YamaEngine/Platform/SDL2Window.cs` | 1104 |
| `HarmonyOSFileSystemAdapter` | `HarmonyOSFileSystemAdapter` | `HarmonyOSFileSystemAdapter(HarmonyOSAdapter adapter)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 895 |
| `HarmonyOSInputAdapter` | `HarmonyOSInputAdapter` | `HarmonyOSInputAdapter(HarmonyOSAdapter adapter)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 867 |
| `HarmonyOSWindowAdapter` | `HarmonyOSWindowAdapter` | `HarmonyOSWindowAdapter(HarmonyOSAdapter adapter)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 831 |
| `HasPinchData` | `TouchGestureType` | `bool HasPinchData` | `YamaEngine/Platform/SDL2Window.cs` | 913 |
| `Height` | `AndroidAdapter` | `int Height` | `YamaEngine/Platform/AndroidAdapter.cs` | 435 |
| `Height` | `HarmonyOSAdapter` | `int Height` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 302 |
| `Height` | `SDLEvent` | `int Height` | `YamaEngine/Platform/SDL2Window.cs` | 646 |
| `Height` | `TouchGestureType` | `int Height` | `YamaEngine/Platform/SDL2Window.cs` | 1274 |
| `Height` | `Win32Window` | `int Height` | `YamaEngine/Platform/Win32Window.cs` | 100 |
| `Hide` | `TouchGestureType` | `void Hide()` | `YamaEngine/Platform/SDL2Window.cs` | 1553 |
| `INIT_AUDIO` | `WindowPlatform` | `const uint INIT_AUDIO       = 0x00000010` | `YamaEngine/Platform/SDL2Window.cs` | 367 |
| `INIT_EVENTS` | `WindowPlatform` | `const uint INIT_EVENTS      = 0x00000004` | `YamaEngine/Platform/SDL2Window.cs` | 370 |
| `INIT_EVERYTHING` | `WindowPlatform` | `const uint INIT_EVERYTHING  = 0x0000FFFF` | `YamaEngine/Platform/SDL2Window.cs` | 373 |
| `INIT_GAMECONTROLLER` | `WindowPlatform` | `const uint INIT_GAMECONTROLLER = 0x00002000` | `YamaEngine/Platform/SDL2Window.cs` | 368 |
| `INIT_HAPTIC` | `WindowPlatform` | `const uint INIT_HAPTIC      = 0x00001000` | `YamaEngine/Platform/SDL2Window.cs` | 369 |
| `INIT_JOYSTICK` | `WindowPlatform` | `const uint INIT_JOYSTICK    = 0x00000200` | `YamaEngine/Platform/SDL2Window.cs` | 371 |
| `INIT_TIMER` | `WindowPlatform` | `const uint INIT_TIMER       = 0x00000001` | `YamaEngine/Platform/SDL2Window.cs` | 372 |
| `INIT_VIDEO` | `WindowPlatform` | `const uint INIT_VIDEO       = 0x00000020` | `YamaEngine/Platform/SDL2Window.cs` | 366 |
| `Id` | `LinuxDistributionInfo` | `string Id` | `YamaEngine/Platform/LinuxAdapter.cs` | 214 |
| `Id` | `SDLEvent` | `long Id` | `YamaEngine/Platform/SDL2Window.cs` | 632 |
| `IdentifyGPUType` | `GPUType` | `static GPUType IdentifyGPUType(string renderer)` | `YamaEngine/Platform/AndroidAdapter.cs` | 275 |
| `Initialize` | `AndroidAdapter` | `void Initialize(IntPtr nativeActivity, IntPtr assetManager)` | `YamaEngine/Platform/AndroidAdapter.cs` | 457 |
| `Initialize` | `BasePlatformAudio` | `virtual void Initialize()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 364 |
| `Initialize` | `HarmonyOSAdapter` | `void Initialize(int requestedWidth = 0, int requestedHeight = 0)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 327 |
| `Initialize` | `HarmonyOSInputAdapter` | `void Initialize()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 869 |
| `Initialize` | `HarmonyOSPlatformAdapter` | `void Initialize(int windowWidth, int windowHeight, string title = "YamaEngine", bool fullScreen = false)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 791 |
| `Initialize` | `LinuxAdapter` | `void Initialize()` | `YamaEngine/Platform/LinuxAdapter.cs` | 480 |
| `Initialize` | `SDL2InputAdapter` | `void Initialize()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 473 |
| `Initialize` | `SDL2Platform` | `void Initialize(int windowWidth, int windowHeight, string title = "YamaEngine", bool fullScreen = false)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 601 |
| `Initialize` | `TouchGestureType` | `void Initialize()` | `YamaEngine/Platform/SDL2Window.cs` | 1003 |
| `Input` | `HarmonyOSPlatformAdapter` | `IPlatformInput Input` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 787 |
| `Input` | `SDL2Platform` | `IPlatformInput Input` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 596 |
| `Input` | `TouchGestureType` | `SDL2InputManager Input` | `YamaEngine/Platform/SDL2Window.cs` | 1319 |
| `InputDevices` | `LinuxAdapter` | `List<EvdevDeviceInfo> InputDevices` | `YamaEngine/Platform/LinuxAdapter.cs` | 465 |
| `InternalDataPath` | `AndroidFileSystemPaths` | `string InternalDataPath` | `YamaEngine/Platform/AndroidAdapter.cs` | 337 |
| `Is64Bit` | `GPUType` | `bool Is64Bit` | `YamaEngine/Platform/AndroidAdapter.cs` | 266 |
| `IsAMDGPU` | `LinuxGPUInfo` | `bool IsAMDGPU` | `YamaEngine/Platform/LinuxAdapter.cs` | 379 |
| `IsConnected` | `InputDeviceType` | `bool IsConnected` | `YamaEngine/Platform/LinuxAdapter.cs` | 423 |
| `IsCreated` | `PlatformFactory` | `static bool IsCreated` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 653 |
| `IsDesktop` | `WindowPlatform` | `static bool IsDesktop` | `YamaEngine/Platform/SDL2Window.cs` | 110 |
| `IsDown` | `SDLEvent` | `bool IsDown` | `YamaEngine/Platform/SDL2Window.cs` | 657 |
| `IsDown` | `SDLEvent` | `bool IsDown` | `YamaEngine/Platform/SDL2Window.cs` | 683 |
| `IsEmbedded` | `WindowPlatform` | `static bool IsEmbedded` | `YamaEngine/Platform/SDL2Window.cs` | 112 |
| `IsFocused` | `HarmonyOSWindowAdapter` | `bool IsFocused` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 847 |
| `IsFocused` | `SDL2WindowAdapter` | `bool IsFocused` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 425 |
| `IsFocused` | `TouchGestureType` | `bool IsFocused` | `YamaEngine/Platform/SDL2Window.cs` | 1289 |
| `IsForeground` | `AndroidAdapter` | `bool IsForeground` | `YamaEngine/Platform/AndroidAdapter.cs` | 426 |
| `IsFullScreen` | `TouchGestureType` | `bool IsFullScreen` | `YamaEngine/Platform/SDL2Window.cs` | 1286 |
| `IsInitialized` | `AndroidAdapter` | `bool IsInitialized` | `YamaEngine/Platform/AndroidAdapter.cs` | 429 |
| `IsInitialized` | `BasePlatformAudio` | `bool IsInitialized` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 376 |
| `IsInitialized` | `HarmonyOSAdapter` | `bool IsInitialized` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 311 |
| `IsInitialized` | `LinuxAdapter` | `bool IsInitialized` | `YamaEngine/Platform/LinuxAdapter.cs` | 468 |
| `IsKeyDown` | `HarmonyOSInputAdapter` | `bool IsKeyDown(int scancode)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 872 |
| `IsKeyDown` | `SDL2InputAdapter` | `bool IsKeyDown(int scancode)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 476 |
| `IsKeyDown` | `TouchGestureType` | `bool IsKeyDown(int scancode)` | `YamaEngine/Platform/SDL2Window.cs` | 1124 |
| `IsKeyPressed` | `HarmonyOSInputAdapter` | `bool IsKeyPressed(int scancode)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 873 |
| `IsKeyPressed` | `SDL2InputAdapter` | `bool IsKeyPressed(int scancode)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 477 |
| `IsKeyPressed` | `TouchGestureType` | `bool IsKeyPressed(int scancode)` | `YamaEngine/Platform/SDL2Window.cs` | 1131 |
| `IsKeyReleased` | `HarmonyOSInputAdapter` | `bool IsKeyReleased(int scancode)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 874 |
| `IsKeyReleased` | `SDL2InputAdapter` | `bool IsKeyReleased(int scancode)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 478 |
| `IsKeyReleased` | `TouchGestureType` | `bool IsKeyReleased(int scancode)` | `YamaEngine/Platform/SDL2Window.cs` | 1138 |
| `IsKnown` | `LinuxDistributionInfo` | `bool IsKnown` | `YamaEngine/Platform/LinuxAdapter.cs` | 226 |
| `IsMesa` | `LinuxGPUInfo` | `bool IsMesa` | `YamaEngine/Platform/LinuxAdapter.cs` | 373 |
| `IsMobile` | `WindowPlatform` | `static bool IsMobile` | `YamaEngine/Platform/SDL2Window.cs` | 108 |
| `IsNvidia` | `LinuxGPUInfo` | `bool IsNvidia` | `YamaEngine/Platform/LinuxAdapter.cs` | 376 |
| `IsOpen` | `HarmonyOSWindowAdapter` | `bool IsOpen` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 846 |
| `IsOpen` | `SDL2WindowAdapter` | `bool IsOpen` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 424 |
| `IsOpen` | `TouchGestureType` | `bool IsOpen` | `YamaEngine/Platform/SDL2Window.cs` | 1283 |
| `IsOpen` | `Win32Window` | `bool IsOpen` | `YamaEngine/Platform/Win32Window.cs` | 103 |
| `IsPathAccessible` | `BasePlatformFileSystem` | `virtual bool IsPathAccessible(string path, bool requireWrite = false)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 311 |
| `IsPowerSaveMode` | `GPUType` | `bool IsPowerSaveMode` | `YamaEngine/Platform/AndroidAdapter.cs` | 269 |
| `IsRepeat` | `SDLEvent` | `bool IsRepeat` | `YamaEngine/Platform/SDL2Window.cs` | 656 |
| `IsWeb` | `WindowPlatform` | `static bool IsWeb` | `YamaEngine/Platform/SDL2Window.cs` | 114 |
| `KEYDOWN` | `WindowPlatform` | `const uint KEYDOWN                  = 0x300` | `YamaEngine/Platform/SDL2Window.cs` | 402 |
| `KEYUP` | `WindowPlatform` | `const uint KEYUP                    = 0x301` | `YamaEngine/Platform/SDL2Window.cs` | 403 |
| `KMOD_LALT` | `WindowPlatform` | `const uint KMOD_LALT   = 0x0100` | `YamaEngine/Platform/SDL2Window.cs` | 442 |
| `KMOD_LCTRL` | `WindowPlatform` | `const uint KMOD_LCTRL  = 0x0040` | `YamaEngine/Platform/SDL2Window.cs` | 440 |
| `KMOD_LGUI` | `WindowPlatform` | `const uint KMOD_LGUI   = 0x0400` | `YamaEngine/Platform/SDL2Window.cs` | 444 |
| `KMOD_LSHIFT` | `WindowPlatform` | `const uint KMOD_LSHIFT = 0x0001` | `YamaEngine/Platform/SDL2Window.cs` | 438 |
| `KMOD_NONE` | `WindowPlatform` | `const uint KMOD_NONE   = 0x0000` | `YamaEngine/Platform/SDL2Window.cs` | 437 |
| `KMOD_RALT` | `WindowPlatform` | `const uint KMOD_RALT   = 0x0200` | `YamaEngine/Platform/SDL2Window.cs` | 443 |
| `KMOD_RCTRL` | `WindowPlatform` | `const uint KMOD_RCTRL  = 0x0080` | `YamaEngine/Platform/SDL2Window.cs` | 441 |
| `KMOD_RGUI` | `WindowPlatform` | `const uint KMOD_RGUI   = 0x0800` | `YamaEngine/Platform/SDL2Window.cs` | 445 |
| `KMOD_RSHIFT` | `WindowPlatform` | `const uint KMOD_RSHIFT = 0x0002` | `YamaEngine/Platform/SDL2Window.cs` | 439 |
| `KeyCode` | `SDLEvent` | `uint KeyCode` | `YamaEngine/Platform/SDL2Window.cs` | 521 |
| `KeyCode` | `SDLEvent` | `uint KeyCode` | `YamaEngine/Platform/SDL2Window.cs` | 654 |
| `KeyEventArgs` | `SDLEvent` | `KeyEventArgs(uint keyCode, uint scancode, bool repeat, bool down, uint mod)` | `YamaEngine/Platform/SDL2Window.cs` | 660 |
| `KeyPress` | `LinuxNative` | `const int KeyPress = 2` | `YamaEngine/Platform/LinuxAdapter.cs` | 68 |
| `KeyRelease` | `LinuxNative` | `const int KeyRelease = 3` | `YamaEngine/Platform/LinuxAdapter.cs` | 69 |
| `LifecycleState` | `AndroidAdapter` | `AndroidLifecycleState LifecycleState` | `YamaEngine/Platform/AndroidAdapter.cs` | 414 |
| `Log` | `AndroidAdapter` | `static void Log(string tag, string message, int priority = AndroidNative.ANDROID_LOG_INFO)` | `YamaEngine/Platform/AndroidAdapter.cs` | 723 |
| `LogDebug` | `AndroidAdapter` | `static void LogDebug(string tag, string message)` | `YamaEngine/Platform/AndroidAdapter.cs` | 730 |
| `LogError` | `AndroidAdapter` | `static void LogError(string tag, string message)` | `YamaEngine/Platform/AndroidAdapter.cs` | 736 |
| `LogWarn` | `AndroidAdapter` | `static void LogWarn(string tag, string message)` | `YamaEngine/Platform/AndroidAdapter.cs` | 733 |
| `MOUSEBUTTONDOWN` | `WindowPlatform` | `const uint MOUSEBUTTONDOWN          = 0x401` | `YamaEngine/Platform/SDL2Window.cs` | 406 |
| `MOUSEBUTTONUP` | `WindowPlatform` | `const uint MOUSEBUTTONUP            = 0x402` | `YamaEngine/Platform/SDL2Window.cs` | 407 |
| `MOUSEMOTION` | `WindowPlatform` | `const uint MOUSEMOTION              = 0x400` | `YamaEngine/Platform/SDL2Window.cs` | 405 |
| `MOUSEWHEEL` | `WindowPlatform` | `const uint MOUSEWHEEL               = 0x403` | `YamaEngine/Platform/SDL2Window.cs` | 408 |
| `MapMotionEvent` | `AndroidAdapter` | `void MapMotionEvent(AndroidTouchEvent evt)` | `YamaEngine/Platform/AndroidAdapter.cs` | 677 |
| `MapNotify` | `LinuxNative` | `const int MapNotify = 19` | `YamaEngine/Platform/LinuxAdapter.cs` | 75 |
| `MarkPinch` | `TouchGestureType` | `void MarkPinch(float distance)` | `YamaEngine/Platform/SDL2Window.cs` | 939 |
| `MaxAnisotropy` | `DefaultPlatformCapabilities` | `int MaxAnisotropy` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 561 |
| `MaxDistanceFromStart` | `TouchGestureType` | `float MaxDistanceFromStart` | `YamaEngine/Platform/SDL2Window.cs` | 912 |
| `MaxFixedStepsPerFrame` | `PlatformClock` | `int MaxFixedStepsPerFrame` | `YamaEngine/Platform/PlatformClock.cs` | 96 |
| `MaxTextureArrayLayers` | `DefaultPlatformCapabilities` | `int MaxTextureArrayLayers` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 556 |
| `MaxTextureSize` | `DefaultPlatformCapabilities` | `int MaxTextureSize` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 555 |
| `MaxTouchPoints` | `GPUType` | `int MaxTouchPoints` | `YamaEngine/Platform/AndroidAdapter.cs` | 272 |
| `MaxTouchPoints` | `HarmonyOSDeviceCapabilities` | `int MaxTouchPoints` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 214 |
| `Maximize` | `TouchGestureType` | `void Maximize()` | `YamaEngine/Platform/SDL2Window.cs` | 1532 |
| `MesaVersion` | `LinuxGPUInfo` | `string MesaVersion` | `YamaEngine/Platform/LinuxAdapter.cs` | 285 |
| `Minimize` | `TouchGestureType` | `void Minimize()` | `YamaEngine/Platform/SDL2Window.cs` | 1525 |
| `Mod` | `SDLEvent` | `uint Mod` | `YamaEngine/Platform/SDL2Window.cs` | 523 |
| `Model` | `GPUType` | `string Model` | `YamaEngine/Platform/AndroidAdapter.cs` | 236 |
| `Model` | `HarmonyOSDeviceCapabilities` | `string Model` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 187 |
| `Modifiers` | `SDLEvent` | `uint Modifiers` | `YamaEngine/Platform/SDL2Window.cs` | 658 |
| `MotionNotify` | `LinuxNative` | `const int MotionNotify = 6` | `YamaEngine/Platform/LinuxAdapter.cs` | 72 |
| `MouseButtonEventArgs` | `SDLEvent` | `MouseButtonEventArgs(int x, int y, byte button, bool down, byte clicks)` | `YamaEngine/Platform/SDL2Window.cs` | 686 |
| `MouseMoveEventArgs` | `SDLEvent` | `MouseMoveEventArgs(int x, int y, int dx, int dy)` | `YamaEngine/Platform/SDL2Window.cs` | 674 |
| `MouseWheelEventArgs` | `SDLEvent` | `MouseWheelEventArgs(int x, int y)` | `YamaEngine/Platform/SDL2Window.cs` | 698 |
| `Name` | `EvdevDeviceInfo` | `string Name` | `YamaEngine/Platform/LinuxAdapter.cs` | 395 |
| `Name` | `TouchGestureType` | `string Name` | `YamaEngine/Platform/SDL2Window.cs` | 965 |
| `NativeActivityPtr` | `AndroidAdapter` | `IntPtr NativeActivityPtr` | `YamaEngine/Platform/AndroidAdapter.cs` | 408 |
| `NativeWindowHandle` | `AndroidAdapter` | `IntPtr NativeWindowHandle` | `YamaEngine/Platform/AndroidAdapter.cs` | 411 |
| `NativeWindowHandle` | `HarmonyOSAdapter` | `IntPtr NativeWindowHandle` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 296 |
| `NowTimestamp` | `PlatformClock` | `static long NowTimestamp` | `YamaEngine/Platform/PlatformClock.cs` | 227 |
| `NvidiaVersion` | `LinuxGPUInfo` | `string NvidiaVersion` | `YamaEngine/Platform/LinuxAdapter.cs` | 288 |
| `OH_DeviceInfo_GetGPURenderer` | `HarmonyOSNative` | `static extern int OH_DeviceInfo_GetGPURenderer(byte[] buffer, int bufferSize)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 90 |
| `OH_DeviceInfo_GetModel` | `HarmonyOSNative` | `static extern int OH_DeviceInfo_GetModel(byte[] buffer, int bufferSize)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 86 |
| `OH_DeviceInfo_GetScreenDPI` | `HarmonyOSNative` | `static extern int OH_DeviceInfo_GetScreenDPI(out int dpiX, out int dpiY)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 102 |
| `OH_DeviceInfo_GetScreenResolution` | `HarmonyOSNative` | `static extern int OH_DeviceInfo_GetScreenResolution(out int width, out int height)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 98 |
| `OH_DeviceInfo_GetTotalMemoryMB` | `HarmonyOSNative` | `static extern int OH_DeviceInfo_GetTotalMemoryMB()` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 94 |
| `OH_File_GetCacheDir` | `HarmonyOSNative` | `static extern int OH_File_GetCacheDir(byte[] buffer, int bufferSize)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 113 |
| `OH_File_GetFilesDir` | `HarmonyOSNative` | `static extern int OH_File_GetFilesDir(byte[] buffer, int bufferSize)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 109 |
| `OH_File_GetTempDir` | `HarmonyOSNative` | `static extern int OH_File_GetTempDir(byte[] buffer, int bufferSize)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 117 |
| `OH_InputEvent_RegisterCallback` | `HarmonyOSNative` | `static extern int OH_InputEvent_RegisterCallback(` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 72 |
| `OH_InputEvent_UnregisterCallback` | `HarmonyOSNative` | `static extern int OH_InputEvent_UnregisterCallback(IntPtr eventHub, IntPtr callback)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 79 |
| `OH_NativeWindow_Create` | `HarmonyOSNative` | `static extern IntPtr OH_NativeWindow_Create(int width, int height, int format)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 46 |
| `OH_NativeWindow_Destroy` | `HarmonyOSNative` | `static extern int OH_NativeWindow_Destroy(IntPtr window)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 50 |
| `OH_NativeWindow_GetSize` | `HarmonyOSNative` | `static extern int OH_NativeWindow_GetSize(IntPtr window, out int width, out int height)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 58 |
| `OH_NativeWindow_SetSize` | `HarmonyOSNative` | `static extern int OH_NativeWindow_SetSize(IntPtr window, int width, int height)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 54 |
| `OH_NativeWindow_SetSurfaceColorSpace` | `HarmonyOSNative` | `static extern int OH_NativeWindow_SetSurfaceColorSpace(IntPtr window, int colorSpace)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 62 |
| `OH_Vulkan_CreateSurface` | `HarmonyOSNative` | `static extern int OH_Vulkan_CreateSurface(` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 124 |
| `ObbDir` | `AndroidFileSystemPaths` | `string ObbDir` | `YamaEngine/Platform/AndroidAdapter.cs` | 349 |
| `OnArkTSActive` | `HarmonyOSAdapter` | `void OnArkTSActive()` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 580 |
| `OnArkTSCreate` | `HarmonyOSAdapter` | `void OnArkTSCreate(int width, int height)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 574 |
| `OnArkTSDestroy` | `HarmonyOSAdapter` | `void OnArkTSDestroy()` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 592 |
| `OnArkTSInactive` | `HarmonyOSAdapter` | `void OnArkTSInactive()` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 586 |
| `OnClose` | `HarmonyOSWindowAdapter` | `event EventHandler? OnClose` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 856 |
| `OnClose` | `SDL2WindowAdapter` | `event EventHandler? OnClose` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 439 |
| `OnClose` | `TouchGestureType` | `event EventHandler? OnClose` | `YamaEngine/Platform/SDL2Window.cs` | 1325 |
| `OnClose` | `Win32Window` | `event Func<bool>? OnClose` | `YamaEngine/Platform/Win32Window.cs` | 132 |
| `OnConfigurationChanged` | `AndroidAdapter` | `event EventHandler? OnConfigurationChanged` | `YamaEngine/Platform/AndroidAdapter.cs` | 448 |
| `OnDestroy` | `AndroidAdapter` | `void OnDestroy()` | `YamaEngine/Platform/AndroidAdapter.cs` | 656 |
| `OnDropFile` | `TouchGestureType` | `event EventHandler<DropFileEventArgs>? OnDropFile` | `YamaEngine/Platform/SDL2Window.cs` | 1337 |
| `OnFocusGained` | `HarmonyOSWindowAdapter` | `event EventHandler? OnFocusGained` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 857 |
| `OnFocusGained` | `SDL2WindowAdapter` | `event EventHandler? OnFocusGained` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 444 |
| `OnFocusGained` | `TouchGestureType` | `event EventHandler? OnFocusGained` | `YamaEngine/Platform/SDL2Window.cs` | 1326 |
| `OnFocusLost` | `HarmonyOSWindowAdapter` | `event EventHandler? OnFocusLost` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 858 |
| `OnFocusLost` | `SDL2WindowAdapter` | `event EventHandler? OnFocusLost` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 449 |
| `OnFocusLost` | `TouchGestureType` | `event EventHandler? OnFocusLost` | `YamaEngine/Platform/SDL2Window.cs` | 1327 |
| `OnGesture` | `TouchGestureType` | `event EventHandler<TouchGestureEventArgs>? OnGesture` | `YamaEngine/Platform/SDL2Window.cs` | 785 |
| `OnInputDeviceAdded` | `LinuxAdapter` | `event EventHandler<EvdevDeviceInfo>? OnInputDeviceAdded` | `YamaEngine/Platform/LinuxAdapter.cs` | 472 |
| `OnInputDeviceRemoved` | `LinuxAdapter` | `event EventHandler<EvdevDeviceInfo>? OnInputDeviceRemoved` | `YamaEngine/Platform/LinuxAdapter.cs` | 473 |
| `OnKeyDown` | `TouchGestureType` | `event EventHandler<KeyEventArgs>? OnKeyDown` | `YamaEngine/Platform/SDL2Window.cs` | 1328 |
| `OnKeyDown` | `Win32Window` | `event Action<int>? OnKeyDown` | `YamaEngine/Platform/Win32Window.cs` | 135 |
| `OnKeyUp` | `TouchGestureType` | `event EventHandler<KeyEventArgs>? OnKeyUp` | `YamaEngine/Platform/SDL2Window.cs` | 1329 |
| `OnKeyUp` | `Win32Window` | `event Action<int>? OnKeyUp` | `YamaEngine/Platform/Win32Window.cs` | 138 |
| `OnLifecycleChanged` | `AndroidAdapter` | `event EventHandler<AndroidLifecycleState>? OnLifecycleChanged` | `YamaEngine/Platform/AndroidAdapter.cs` | 442 |
| `OnLowMemory` | `AndroidAdapter` | `void OnLowMemory()` | `YamaEngine/Platform/AndroidAdapter.cs` | 667 |
| `OnMouseDown` | `TouchGestureType` | `event EventHandler<MouseButtonEventArgs>? OnMouseDown` | `YamaEngine/Platform/SDL2Window.cs` | 1331 |
| `OnMouseDown` | `Win32Window` | `event Action<int>? OnMouseDown` | `YamaEngine/Platform/Win32Window.cs` | 144 |
| `OnMouseMove` | `TouchGestureType` | `event EventHandler<MouseMoveEventArgs>? OnMouseMove` | `YamaEngine/Platform/SDL2Window.cs` | 1330 |
| `OnMouseMove` | `Win32Window` | `event Action<int, int>? OnMouseMove` | `YamaEngine/Platform/Win32Window.cs` | 141 |
| `OnMouseUp` | `TouchGestureType` | `event EventHandler<MouseButtonEventArgs>? OnMouseUp` | `YamaEngine/Platform/SDL2Window.cs` | 1332 |
| `OnMouseUp` | `Win32Window` | `event Action<int>? OnMouseUp` | `YamaEngine/Platform/Win32Window.cs` | 147 |
| `OnMouseWheel` | `TouchGestureType` | `event EventHandler<MouseWheelEventArgs>? OnMouseWheel` | `YamaEngine/Platform/SDL2Window.cs` | 1333 |
| `OnMouseWheel` | `Win32Window` | `event Action<int>? OnMouseWheel` | `YamaEngine/Platform/Win32Window.cs` | 150 |
| `OnNativeWindowCreated` | `AndroidAdapter` | `void OnNativeWindowCreated(IntPtr nativeWindow)` | `YamaEngine/Platform/AndroidAdapter.cs` | 587 |
| `OnNativeWindowDestroyed` | `AndroidAdapter` | `void OnNativeWindowDestroyed(IntPtr nativeWindow)` | `YamaEngine/Platform/AndroidAdapter.cs` | 608 |
| `OnNativeWindowResized` | `AndroidAdapter` | `void OnNativeWindowResized(IntPtr nativeWindow, int newWidth, int newHeight)` | `YamaEngine/Platform/AndroidAdapter.cs` | 600 |
| `OnPause` | `AndroidAdapter` | `void OnPause()` | `YamaEngine/Platform/AndroidAdapter.cs` | 634 |
| `OnResize` | `AndroidAdapter` | `event EventHandler<(int Width, int Height)>? OnResize` | `YamaEngine/Platform/AndroidAdapter.cs` | 445 |
| `OnResize` | `HarmonyOSAdapter` | `event EventHandler<(int Width, int Height)>? OnResize` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 318 |
| `OnResize` | `HarmonyOSWindowAdapter` | `event EventHandler<WindowResizeEventArgs>? OnResize` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 855 |
| `OnResize` | `SDL2WindowAdapter` | `event EventHandler<WindowResizeEventArgs>? OnResize` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 434 |
| `OnResize` | `TouchGestureType` | `event EventHandler<WindowResizeEventArgs>? OnResize` | `YamaEngine/Platform/SDL2Window.cs` | 1324 |
| `OnResize` | `Win32Window` | `event Action<int, int>? OnResize` | `YamaEngine/Platform/Win32Window.cs` | 129 |
| `OnResume` | `AndroidAdapter` | `void OnResume()` | `YamaEngine/Platform/AndroidAdapter.cs` | 624 |
| `OnStart` | `AndroidAdapter` | `void OnStart()` | `YamaEngine/Platform/AndroidAdapter.cs` | 614 |
| `OnStop` | `AndroidAdapter` | `void OnStop()` | `YamaEngine/Platform/AndroidAdapter.cs` | 646 |
| `OnTouchDown` | `TouchGestureType` | `event EventHandler<TouchEventArgs>? OnTouchDown` | `YamaEngine/Platform/SDL2Window.cs` | 1334 |
| `OnTouchEvent` | `AndroidAdapter` | `event EventHandler<AndroidTouchEvent>? OnTouchEvent` | `YamaEngine/Platform/AndroidAdapter.cs` | 439 |
| `OnTouchEvent` | `HarmonyOSAdapter` | `event EventHandler<HarmonyOSTouchEvent>? OnTouchEvent` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 315 |
| `OnTouchEvent` | `TouchGestureType` | `void OnTouchEvent(TouchEventArgs e, float currentTime)` | `YamaEngine/Platform/SDL2Window.cs` | 791 |
| `OnTouchGesture` | `HarmonyOSInputAdapter` | `event EventHandler<TouchGestureEventArgs>? OnTouchGesture` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 886 |
| `OnTouchGesture` | `SDL2InputAdapter` | `event EventHandler<TouchGestureEventArgs>? OnTouchGesture` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 491 |
| `OnTouchGesture` | `TouchGestureType` | `event EventHandler<TouchGestureEventArgs>? OnTouchGesture` | `YamaEngine/Platform/SDL2Window.cs` | 1000 |
| `OnTouchMove` | `TouchGestureType` | `event EventHandler<TouchEventArgs>? OnTouchMove` | `YamaEngine/Platform/SDL2Window.cs` | 1336 |
| `OnTouchUp` | `TouchGestureType` | `event EventHandler<TouchEventArgs>? OnTouchUp` | `YamaEngine/Platform/SDL2Window.cs` | 1335 |
| `OptionalExtensions` | `LinuxVulkanConfig` | `List<string> OptionalExtensions` | `YamaEngine/Platform/LinuxAdapter.cs` | 829 |
| `OptionalLayers` | `LinuxVulkanConfig` | `List<string> OptionalLayers` | `YamaEngine/Platform/LinuxAdapter.cs` | 823 |
| `Padding` | `SDLEvent` | `byte Padding` | `YamaEngine/Platform/SDL2Window.cs` | 550 |
| `Padding2` | `SDLEvent` | `byte Padding1, Padding2` | `YamaEngine/Platform/SDL2Window.cs` | 600 |
| `Padding3` | `SDLEvent` | `byte Padding1, Padding2, Padding3` | `YamaEngine/Platform/SDL2Window.cs` | 507 |
| `Padding3` | `SDLEvent` | `byte Padding2, Padding3` | `YamaEngine/Platform/SDL2Window.cs` | 520 |
| `Padding3` | `SDLEvent` | `byte Padding1, Padding2, Padding3` | `YamaEngine/Platform/SDL2Window.cs` | 588 |
| `Parse` | `LinuxDistributionInfo` | `static LinuxDistributionInfo Parse()` | `YamaEngine/Platform/LinuxAdapter.cs` | 229 |
| `PathExists` | `HarmonyOSFileSystemPaths` | `static bool PathExists(string path)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 250 |
| `PinchEndDistance` | `TouchGestureType` | `float PinchEndDistance` | `YamaEngine/Platform/SDL2Window.cs` | 915 |
| `PinchStartDistance` | `TouchGestureType` | `float PinchStartDistance` | `YamaEngine/Platform/SDL2Window.cs` | 914 |
| `PlatformClock` | `PlatformClock` | `PlatformClock(float fixedTimeStep = 1f / 60f, bool useFixedTimeStep = false)` | `YamaEngine/Platform/PlatformClock.cs` | 108 |
| `PlatformDescription` | `HarmonyOSPlatformAdapter` | `string PlatformDescription` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 783 |
| `PlatformDescription` | `SDL2Platform` | `string PlatformDescription` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 593 |
| `PlatformType` | `HarmonyOSPlatformAdapter` | `WindowPlatform PlatformType` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 782 |
| `PlatformType` | `SDL2Platform` | `WindowPlatform PlatformType` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 592 |
| `PointerCount` | `TouchActionType` | `int PointerCount` | `YamaEngine/Platform/AndroidAdapter.cs` | 199 |
| `PointerId` | `TouchActionType` | `int PointerId` | `YamaEngine/Platform/AndroidAdapter.cs` | 181 |
| `Pressure` | `SDLEvent` | `float Pressure` | `YamaEngine/Platform/SDL2Window.cs` | 578 |
| `Pressure` | `SDLEvent` | `float Pressure` | `YamaEngine/Platform/SDL2Window.cs` | 635 |
| `Pressure` | `SDLEvent` | `float Pressure` | `YamaEngine/Platform/SDL2Window.cs` | 709 |
| `Pressure` | `TouchAction` | `float Pressure` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 165 |
| `Pressure` | `TouchActionType` | `float Pressure` | `YamaEngine/Platform/AndroidAdapter.cs` | 190 |
| `PrettyName` | `LinuxDistributionInfo` | `string PrettyName` | `YamaEngine/Platform/LinuxAdapter.cs` | 217 |
| `ProductId` | `InputDeviceType` | `string ProductId` | `YamaEngine/Platform/LinuxAdapter.cs` | 417 |
| `PumpEvents` | `HarmonyOSWindowAdapter` | `bool PumpEvents()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 843 |
| `PumpEvents` | `SDL2WindowAdapter` | `bool PumpEvents()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 418 |
| `PumpEvents` | `TouchGestureType` | `bool PumpEvents()` | `YamaEngine/Platform/SDL2Window.cs` | 1581 |
| `PumpMessages` | `Win32Window` | `bool PumpMessages()` | `YamaEngine/Platform/Win32Window.cs` | 235 |
| `PumpWaylandEvents` | `LinuxAdapter` | `int PumpWaylandEvents()` | `YamaEngine/Platform/LinuxAdapter.cs` | 725 |
| `PumpX11Events` | `LinuxAdapter` | `bool PumpX11Events()` | `YamaEngine/Platform/LinuxAdapter.cs` | 713 |
| `QUIT` | `WindowPlatform` | `const uint QUIT                    = 0x100` | `YamaEngine/Platform/SDL2Window.cs` | 400 |
| `R_OK` | `LinuxNative` | `const int R_OK = 4` | `YamaEngine/Platform/LinuxAdapter.cs` | 152 |
| `ReadAsset` | `AndroidAdapter` | `byte[]? ReadAsset(string assetPath)` | `YamaEngine/Platform/AndroidAdapter.cs` | 740 |
| `RecommendedQualityLevel` | `DefaultPlatformCapabilities` | `int RecommendedQualityLevel` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 563 |
| `RefreshInputDevices` | `LinuxAdapter` | `void RefreshInputDevices()` | `YamaEngine/Platform/LinuxAdapter.cs` | 627 |
| `RefreshRate` | `GPUType` | `float RefreshRate` | `YamaEngine/Platform/AndroidAdapter.cs` | 260 |
| `RefreshRate` | `HarmonyOSDeviceCapabilities` | `float RefreshRate` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 208 |
| `RelX` | `SDLEvent` | `int RelX` | `YamaEngine/Platform/SDL2Window.cs` | 536 |
| `RelY` | `SDLEvent` | `int RelY` | `YamaEngine/Platform/SDL2Window.cs` | 537 |
| `Renderer` | `LinuxGPUInfo` | `string Renderer` | `YamaEngine/Platform/LinuxAdapter.cs` | 279 |
| `Repeat` | `SDLEvent` | `byte Repeat` | `YamaEngine/Platform/SDL2Window.cs` | 519 |
| `RequiredExtensions` | `LinuxVulkanConfig` | `List<string> RequiredExtensions` | `YamaEngine/Platform/LinuxAdapter.cs` | 826 |
| `RequiredLayers` | `LinuxVulkanConfig` | `List<string> RequiredLayers` | `YamaEngine/Platform/LinuxAdapter.cs` | 820 |
| `Reset` | `TouchGestureType` | `void Reset()` | `YamaEngine/Platform/SDL2Window.cs` | 896 |
| `ResetAccumulator` | `PlatformClock` | `void ResetAccumulator()` | `YamaEngine/Platform/PlatformClock.cs` | 217 |
| `ResetCache` | `WindowPlatform` | `static void ResetCache()` | `YamaEngine/Platform/SDL2Window.cs` | 117 |
| `ResizeRequest` | `LinuxNative` | `const int ResizeRequest = 23` | `YamaEngine/Platform/LinuxAdapter.cs` | 66 |
| `Restore` | `TouchGestureType` | `void Restore()` | `YamaEngine/Platform/SDL2Window.cs` | 1539 |
| `SDL2InputAdapter` | `SDL2InputAdapter` | `SDL2InputAdapter(SDL2InputManager input)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 471 |
| `SDL2Platform` | `SDL2Platform` | `SDL2Platform(WindowPlatform platformType)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 585 |
| `SDL2Window` | `TouchGestureType` | `SDL2Window() : this(DefaultWidth, DefaultHeight, "YamaEngine")` | `YamaEngine/Platform/SDL2Window.cs` | 1344 |
| `SDL2Window` | `TouchGestureType` | `SDL2Window(int width, int height, string title)` | `YamaEngine/Platform/SDL2Window.cs` | 1347 |
| `SDL2WindowAdapter` | `SDL2WindowAdapter` | `SDL2WindowAdapter(SDL2Window window)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 400 |
| `SDL_CaptureMouse` | `WindowPlatform` | `static extern int SDL_CaptureMouse(int enabled)` | `YamaEngine/Platform/SDL2Window.cs` | 285 |
| `SDL_CreateWindow` | `WindowPlatform` | `static extern IntPtr SDL_CreateWindow(` | `YamaEngine/Platform/SDL2Window.cs` | 161 |
| `SDL_Delay` | `WindowPlatform` | `static extern void SDL_Delay(uint ms)` | `YamaEngine/Platform/SDL2Window.cs` | 357 |
| `SDL_DestroyWindow` | `WindowPlatform` | `static extern void SDL_DestroyWindow(IntPtr window)` | `YamaEngine/Platform/SDL2Window.cs` | 166 |
| `SDL_GL_CreateContext` | `WindowPlatform` | `static extern IntPtr SDL_GL_CreateContext(IntPtr window)` | `YamaEngine/Platform/SDL2Window.cs` | 235 |
| `SDL_GL_DeleteContext` | `WindowPlatform` | `static extern void SDL_GL_DeleteContext(IntPtr context)` | `YamaEngine/Platform/SDL2Window.cs` | 241 |
| `SDL_GL_GetAttribute` | `WindowPlatform` | `static extern int SDL_GL_GetAttribute(int attr, out int value)` | `YamaEngine/Platform/SDL2Window.cs` | 247 |
| `SDL_GL_MakeCurrent` | `WindowPlatform` | `static extern int SDL_GL_MakeCurrent(IntPtr window, IntPtr context)` | `YamaEngine/Platform/SDL2Window.cs` | 238 |
| `SDL_GL_SetAttribute` | `WindowPlatform` | `static extern int SDL_GL_SetAttribute(int attr, int value)` | `YamaEngine/Platform/SDL2Window.cs` | 244 |
| `SDL_GL_SetSwapInterval` | `WindowPlatform` | `static extern int SDL_GL_SetSwapInterval(int interval)` | `YamaEngine/Platform/SDL2Window.cs` | 250 |
| `SDL_GL_SwapWindow` | `WindowPlatform` | `static extern int SDL_GL_SwapWindow(IntPtr window)` | `YamaEngine/Platform/SDL2Window.cs` | 253 |
| `SDL_GameControllerAddMappingsFromFile` | `WindowPlatform` | `static extern int SDL_GameControllerAddMappingsFromFile(` | `YamaEngine/Platform/SDL2Window.cs` | 339 |
| `SDL_GameControllerClose` | `WindowPlatform` | `static extern void SDL_GameControllerClose(IntPtr gamecontroller)` | `YamaEngine/Platform/SDL2Window.cs` | 320 |
| `SDL_GameControllerGetAxis` | `WindowPlatform` | `static extern int SDL_GameControllerGetAxis(IntPtr gamecontroller, int axis)` | `YamaEngine/Platform/SDL2Window.cs` | 327 |
| `SDL_GameControllerGetButton` | `WindowPlatform` | `static extern byte SDL_GameControllerGetButton(IntPtr gamecontroller, int button)` | `YamaEngine/Platform/SDL2Window.cs` | 330 |
| `SDL_GameControllerName` | `WindowPlatform` | `static extern string SDL_GameControllerName(IntPtr gamecontroller)` | `YamaEngine/Platform/SDL2Window.cs` | 324 |
| `SDL_GameControllerOpen` | `WindowPlatform` | `static extern IntPtr SDL_GameControllerOpen(int joystickIndex)` | `YamaEngine/Platform/SDL2Window.cs` | 317 |
| `SDL_GameControllerRumble` | `WindowPlatform` | `static extern int SDL_GameControllerRumble(IntPtr gamecontroller, ushort lowFreqRumble, ushort highFreqRumble, uint durationMs)` | `YamaEngine/Platform/SDL2Window.cs` | 333 |
| `SDL_GameControllerSetAxisDeadzone` | `WindowPlatform` | `static extern void SDL_GameControllerSetAxisDeadzone(IntPtr gamecontroller, short deadzone)` | `YamaEngine/Platform/SDL2Window.cs` | 336 |
| `SDL_GetDisplayDPI` | `WindowPlatform` | `static extern int SDL_GetDisplayDPI(int displayIndex, out float ddpi, out float hdpi, out float vdpi)` | `YamaEngine/Platform/SDL2Window.cs` | 221 |
| `SDL_GetError` | `WindowPlatform` | `static extern string SDL_GetError()` | `YamaEngine/Platform/SDL2Window.cs` | 157 |
| `SDL_GetKeyboardState` | `WindowPlatform` | `static extern byte* SDL_GetKeyboardState(out int numkeys)` | `YamaEngine/Platform/SDL2Window.cs` | 270 |
| `SDL_GetMouseState` | `WindowPlatform` | `static extern int SDL_GetMouseState(out int x, out int y)` | `YamaEngine/Platform/SDL2Window.cs` | 273 |
| `SDL_GetNumDisplayModes` | `WindowPlatform` | `static extern int SDL_GetNumDisplayModes(int displayIndex)` | `YamaEngine/Platform/SDL2Window.cs` | 350 |
| `SDL_GetNumTouchDevices` | `WindowPlatform` | `static extern int SDL_GetNumTouchDevices()` | `YamaEngine/Platform/SDL2Window.cs` | 301 |
| `SDL_GetNumTouchFingers` | `WindowPlatform` | `static extern int SDL_GetNumTouchFingers(long touchId)` | `YamaEngine/Platform/SDL2Window.cs` | 304 |
| `SDL_GetNumVideoDisplays` | `WindowPlatform` | `static extern int SDL_GetNumVideoDisplays()` | `YamaEngine/Platform/SDL2Window.cs` | 347 |
| `SDL_GetPerformanceCounter` | `WindowPlatform` | `static extern ulong SDL_GetPerformanceCounter()` | `YamaEngine/Platform/SDL2Window.cs` | 360 |
| `SDL_GetPerformanceFrequency` | `WindowPlatform` | `static extern ulong SDL_GetPerformanceFrequency()` | `YamaEngine/Platform/SDL2Window.cs` | 363 |
| `SDL_GetPlatform` | `WindowPlatform` | `static extern string SDL_GetPlatform()` | `YamaEngine/Platform/SDL2Window.cs` | 344 |
| `SDL_GetRelativeMouseState` | `WindowPlatform` | `static extern int SDL_GetRelativeMouseState(out int x, out int y)` | `YamaEngine/Platform/SDL2Window.cs` | 276 |
| `SDL_GetTicks` | `WindowPlatform` | `static extern uint SDL_GetTicks()` | `YamaEngine/Platform/SDL2Window.cs` | 354 |
| `SDL_GetTouchFingerId` | `WindowPlatform` | `static extern short SDL_GetTouchFingerId(SDLTouchFinger* finger)` | `YamaEngine/Platform/SDL2Window.cs` | 289 |
| `SDL_GetTouchFingerPressure` | `WindowPlatform` | `static extern float SDL_GetTouchFingerPressure(SDLTouchFinger* finger)` | `YamaEngine/Platform/SDL2Window.cs` | 298 |
| `SDL_GetTouchFingerX` | `WindowPlatform` | `static extern float SDL_GetTouchFingerX(SDLTouchFinger* finger)` | `YamaEngine/Platform/SDL2Window.cs` | 292 |
| `SDL_GetTouchFingerY` | `WindowPlatform` | `static extern float SDL_GetTouchFingerY(SDLTouchFinger* finger)` | `YamaEngine/Platform/SDL2Window.cs` | 295 |
| `SDL_GetWindowDisplayIndex` | `WindowPlatform` | `static extern int SDL_GetWindowDisplayIndex(IntPtr window)` | `YamaEngine/Platform/SDL2Window.cs` | 218 |
| `SDL_GetWindowDrawableSize` | `WindowPlatform` | `static extern void SDL_GetWindowDrawableSize(IntPtr window, out int w, out int h)` | `YamaEngine/Platform/SDL2Window.cs` | 185 |
| `SDL_GetWindowFlags` | `WindowPlatform` | `static extern uint SDL_GetWindowFlags(IntPtr window)` | `YamaEngine/Platform/SDL2Window.cs` | 197 |
| `SDL_GetWindowPosition` | `WindowPlatform` | `static extern void SDL_GetWindowPosition(IntPtr window, out int x, out int y)` | `YamaEngine/Platform/SDL2Window.cs` | 182 |
| `SDL_GetWindowSize` | `WindowPlatform` | `static extern void SDL_GetWindowSize(IntPtr window, out int w, out int h)` | `YamaEngine/Platform/SDL2Window.cs` | 173 |
| `SDL_GetWindowSurface` | `WindowPlatform` | `static extern IntPtr SDL_GetWindowSurface(IntPtr window)` | `YamaEngine/Platform/SDL2Window.cs` | 200 |
| `SDL_HideWindow` | `WindowPlatform` | `static extern void SDL_HideWindow(IntPtr window)` | `YamaEngine/Platform/SDL2Window.cs` | 191 |
| `SDL_Init` | `WindowPlatform` | `static extern int SDL_Init(uint flags)` | `YamaEngine/Platform/SDL2Window.cs` | 145 |
| `SDL_InitSubSystem` | `WindowPlatform` | `static extern int SDL_InitSubSystem(uint flags)` | `YamaEngine/Platform/SDL2Window.cs` | 308 |
| `SDL_IsGameController` | `WindowPlatform` | `static extern int SDL_IsGameController(int joystickIndex)` | `YamaEngine/Platform/SDL2Window.cs` | 314 |
| `SDL_MaximizeWindow` | `WindowPlatform` | `static extern void SDL_MaximizeWindow(IntPtr window)` | `YamaEngine/Platform/SDL2Window.cs` | 206 |
| `SDL_MinimizeWindow` | `WindowPlatform` | `static extern void SDL_MinimizeWindow(IntPtr window)` | `YamaEngine/Platform/SDL2Window.cs` | 203 |
| `SDL_NumJoysticks` | `WindowPlatform` | `static extern int SDL_NumJoysticks()` | `YamaEngine/Platform/SDL2Window.cs` | 311 |
| `SDL_PollEvent` | `WindowPlatform` | `static extern int SDL_PollEvent(out SDLEvent e)` | `YamaEngine/Platform/SDL2Window.cs` | 257 |
| `SDL_PushEvent` | `WindowPlatform` | `static extern int SDL_PushEvent(ref SDLEvent e)` | `YamaEngine/Platform/SDL2Window.cs` | 266 |
| `SDL_Quit` | `WindowPlatform` | `static extern void SDL_Quit()` | `YamaEngine/Platform/SDL2Window.cs` | 148 |
| `SDL_QuitSubSystem` | `WindowPlatform` | `static extern void SDL_QuitSubSystem(uint flags)` | `YamaEngine/Platform/SDL2Window.cs` | 151 |
| `SDL_RestoreWindow` | `WindowPlatform` | `static extern void SDL_RestoreWindow(IntPtr window)` | `YamaEngine/Platform/SDL2Window.cs` | 209 |
| `SDL_SetRelativeMouseMode` | `WindowPlatform` | `static extern void SDL_SetRelativeMouseMode(int enabled)` | `YamaEngine/Platform/SDL2Window.cs` | 279 |
| `SDL_SetWindowBordered` | `WindowPlatform` | `static extern void SDL_SetWindowBordered(IntPtr window, int bordered)` | `YamaEngine/Platform/SDL2Window.cs` | 212 |
| `SDL_SetWindowFullscreen` | `WindowPlatform` | `static extern int SDL_SetWindowFullscreen(IntPtr window, uint flags)` | `YamaEngine/Platform/SDL2Window.cs` | 194 |
| `SDL_SetWindowPosition` | `WindowPlatform` | `static extern void SDL_SetWindowPosition(IntPtr window, int x, int y)` | `YamaEngine/Platform/SDL2Window.cs` | 179 |
| `SDL_SetWindowResizable` | `WindowPlatform` | `static extern void SDL_SetWindowResizable(IntPtr window, int resizable)` | `YamaEngine/Platform/SDL2Window.cs` | 215 |
| `SDL_SetWindowSize` | `WindowPlatform` | `static extern void SDL_SetWindowSize(IntPtr window, int w, int h)` | `YamaEngine/Platform/SDL2Window.cs` | 176 |
| `SDL_SetWindowTitle` | `WindowPlatform` | `static extern void SDL_SetWindowTitle(IntPtr window,` | `YamaEngine/Platform/SDL2Window.cs` | 169 |
| `SDL_ShowWindow` | `WindowPlatform` | `static extern void SDL_ShowWindow(IntPtr window)` | `YamaEngine/Platform/SDL2Window.cs` | 188 |
| `SDL_Vulkan_CreateSurface` | `WindowPlatform` | `static extern IntPtr SDL_Vulkan_CreateSurface(IntPtr window, IntPtr instance, out ulong surface)` | `YamaEngine/Platform/SDL2Window.cs` | 225 |
| `SDL_Vulkan_GetDrawableSize` | `WindowPlatform` | `static extern int SDL_Vulkan_GetDrawableSize(IntPtr window, out int w, out int h)` | `YamaEngine/Platform/SDL2Window.cs` | 228 |
| `SDL_Vulkan_GetInstanceExtensions` | `WindowPlatform` | `static extern int SDL_Vulkan_GetInstanceExtensions(IntPtr window, out uint count, [Out] IntPtr[] names)` | `YamaEngine/Platform/SDL2Window.cs` | 231 |
| `SDL_WaitEvent` | `WindowPlatform` | `static extern int SDL_WaitEvent(out SDLEvent e)` | `YamaEngine/Platform/SDL2Window.cs` | 260 |
| `SDL_WaitEventTimeout` | `WindowPlatform` | `static extern int SDL_WaitEventTimeout(out SDLEvent e, int timeoutMs)` | `YamaEngine/Platform/SDL2Window.cs` | 263 |
| `SDL_WarpMouseInWindow` | `WindowPlatform` | `static extern void SDL_WarpMouseInWindow(IntPtr window, int x, int y)` | `YamaEngine/Platform/SDL2Window.cs` | 282 |
| `SDL_WasInit` | `WindowPlatform` | `static extern uint SDL_WasInit(uint flags)` | `YamaEngine/Platform/SDL2Window.cs` | 154 |
| `S_IRGRP` | `LinuxNative` | `const int S_IRGRP = 0x0020` | `YamaEngine/Platform/LinuxAdapter.cs` | 162 |
| `S_IROTH` | `LinuxNative` | `const int S_IROTH = 0x0004` | `YamaEngine/Platform/LinuxAdapter.cs` | 164 |
| `S_IRUSR` | `LinuxNative` | `const int S_IRUSR = 0x0100` | `YamaEngine/Platform/LinuxAdapter.cs` | 158 |
| `S_IRWXG` | `LinuxNative` | `const int S_IRWXG = 0x0038;  // rwx for group` | `YamaEngine/Platform/LinuxAdapter.cs` | 161 |
| `S_IRWXO` | `LinuxNative` | `const int S_IRWXO = 0x0007;  // rwx for others` | `YamaEngine/Platform/LinuxAdapter.cs` | 163 |
| `S_IRWXU` | `LinuxNative` | `const int S_IRWXU = 0x01C0;  // rwx for owner` | `YamaEngine/Platform/LinuxAdapter.cs` | 157 |
| `S_IWUSR` | `LinuxNative` | `const int S_IWUSR = 0x0080` | `YamaEngine/Platform/LinuxAdapter.cs` | 159 |
| `S_IXUSR` | `LinuxNative` | `const int S_IXUSR = 0x0040` | `YamaEngine/Platform/LinuxAdapter.cs` | 160 |
| `Scancode` | `SDLEvent` | `uint Scancode` | `YamaEngine/Platform/SDL2Window.cs` | 522 |
| `Scancode` | `SDLEvent` | `uint Scancode` | `YamaEngine/Platform/SDL2Window.cs` | 655 |
| `ScreenDPI` | `GPUType` | `int ScreenDPI` | `YamaEngine/Platform/AndroidAdapter.cs` | 257 |
| `ScreenHeight` | `GPUType` | `int ScreenHeight` | `YamaEngine/Platform/AndroidAdapter.cs` | 254 |
| `ScreenHeight` | `HarmonyOSDeviceCapabilities` | `int ScreenHeight` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 199 |
| `ScreenWidth` | `GPUType` | `int ScreenWidth` | `YamaEngine/Platform/AndroidAdapter.cs` | 251 |
| `ScreenWidth` | `HarmonyOSDeviceCapabilities` | `int ScreenWidth` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 196 |
| `ScrollX` | `SDLEvent` | `int ScrollX` | `YamaEngine/Platform/SDL2Window.cs` | 695 |
| `ScrollY` | `SDLEvent` | `int ScrollY` | `YamaEngine/Platform/SDL2Window.cs` | 696 |
| `SdkVersion` | `GPUType` | `int SdkVersion` | `YamaEngine/Platform/AndroidAdapter.cs` | 239 |
| `SelectionNotify` | `LinuxNative` | `const int SelectionNotify = 31` | `YamaEngine/Platform/LinuxAdapter.cs` | 79 |
| `SetBordered` | `TouchGestureType` | `void SetBordered(bool bordered)` | `YamaEngine/Platform/SDL2Window.cs` | 1560 |
| `SetColorSpace` | `HarmonyOSAdapter` | `void SetColorSpace(int colorSpace)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 550 |
| `SetGamepadAxisDeadzone` | `TouchGestureType` | `void SetGamepadAxisDeadzone(int gamepadIndex, int axis, float deadzone)` | `YamaEngine/Platform/SDL2Window.cs` | 1176 |
| `SetPermissions` | `LinuxAdapter` | `static bool SetPermissions(string path,` | `YamaEngine/Platform/LinuxAdapter.cs` | 680 |
| `SetPosition` | `TouchGestureType` | `void SetPosition(int x, int y)` | `YamaEngine/Platform/SDL2Window.cs` | 1518 |
| `SetRelativeMouseMode` | `HarmonyOSInputAdapter` | `void SetRelativeMouseMode(bool enabled)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 878 |
| `SetRelativeMouseMode` | `SDL2InputAdapter` | `void SetRelativeMouseMode(bool enabled)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 482 |
| `SetSize` | `HarmonyOSWindowAdapter` | `void SetSize(int w, int h)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 845 |
| `SetSize` | `SDL2WindowAdapter` | `void SetSize(int width, int height)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 422 |
| `SetSize` | `TouchGestureType` | `void SetSize(int width, int height)` | `YamaEngine/Platform/SDL2Window.cs` | 1511 |
| `SetTitle` | `HarmonyOSWindowAdapter` | `void SetTitle(string title)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 841 |
| `SetTitle` | `SDL2WindowAdapter` | `void SetTitle(string title)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 414 |
| `SetWindowSize` | `HarmonyOSAdapter` | `void SetWindowSize(int width, int height)` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 540 |
| `SetWindowSize` | `TouchGestureType` | `void SetWindowSize(int w, int h)` | `YamaEngine/Platform/SDL2Window.cs` | 788 |
| `SetWindowSize` | `TouchGestureType` | `void SetWindowSize(int width, int height)` | `YamaEngine/Platform/SDL2Window.cs` | 1034 |
| `Show` | `TouchGestureType` | `void Show()` | `YamaEngine/Platform/SDL2Window.cs` | 1546 |
| `Size` | `TouchActionType` | `float Size` | `YamaEngine/Platform/AndroidAdapter.cs` | 193 |
| `SmoothedFPS` | `PlatformClock` | `float SmoothedFPS` | `YamaEngine/Platform/PlatformClock.cs` | 76 |
| `Source` | `TouchActionType` | `int Source` | `YamaEngine/Platform/AndroidAdapter.cs` | 202 |
| `Start` | `PlatformClock` | `void Start()` | `YamaEngine/Platform/PlatformClock.cs` | 123 |
| `StartHotplugMonitoring` | `LinuxAdapter` | `void StartHotplugMonitoring()` | `YamaEngine/Platform/LinuxAdapter.cs` | 609 |
| `StartTime` | `TouchGestureType` | `readonly float StartTime` | `YamaEngine/Platform/SDL2Window.cs` | 910 |
| `StartY` | `TouchGestureType` | `readonly float StartX, StartY` | `YamaEngine/Platform/SDL2Window.cs` | 907 |
| `State` | `SDLEvent` | `byte State` | `YamaEngine/Platform/SDL2Window.cs` | 518 |
| `State` | `SDLEvent` | `uint State` | `YamaEngine/Platform/SDL2Window.cs` | 533 |
| `State` | `SDLEvent` | `byte State` | `YamaEngine/Platform/SDL2Window.cs` | 548 |
| `State` | `SDLEvent` | `byte State` | `YamaEngine/Platform/SDL2Window.cs` | 599 |
| `StopHotplugMonitoring` | `LinuxAdapter` | `void StopHotplugMonitoring()` | `YamaEngine/Platform/LinuxAdapter.cs` | 621 |
| `SupportsComputeShaders` | `DefaultPlatformCapabilities` | `bool SupportsComputeShaders` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 557 |
| `SupportsMeshShaders` | `DefaultPlatformCapabilities` | `bool SupportsMeshShaders` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 559 |
| `SupportsRayTracing` | `DefaultPlatformCapabilities` | `bool SupportsRayTracing` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 558 |
| `SupportsVariableRateShading` | `DefaultPlatformCapabilities` | `bool SupportsVariableRateShading` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 560 |
| `SupportsVulkan` | `GPUType` | `bool SupportsVulkan` | `YamaEngine/Platform/AndroidAdapter.cs` | 263 |
| `SupportsVulkan` | `HarmonyOSDeviceCapabilities` | `bool SupportsVulkan` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 211 |
| `SupportsVulkan` | `LinuxGPUInfo` | `bool SupportsVulkan` | `YamaEngine/Platform/LinuxAdapter.cs` | 294 |
| `SwapBuffers` | `TouchGestureType` | `void SwapBuffers()` | `YamaEngine/Platform/SDL2Window.cs` | 1567 |
| `TEXTINPUT` | `WindowPlatform` | `const uint TEXTINPUT                = 0x303` | `YamaEngine/Platform/SDL2Window.cs` | 404 |
| `TRUE` | `WindowPlatform` | `const int TRUE  = 1` | `YamaEngine/Platform/SDL2Window.cs` | 397 |
| `TempDir` | `HarmonyOSFileSystemPaths` | `string TempDir` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 241 |
| `Tick` | `HarmonyOSPlatformAdapter` | `bool Tick()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 807 |
| `Tick` | `PlatformClock` | `float Tick()` | `YamaEngine/Platform/PlatformClock.cs` | 141 |
| `Tick` | `SDL2Platform` | `bool Tick()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 619 |
| `Timestamp` | `SDLEvent` | `uint Timestamp` | `YamaEngine/Platform/SDL2Window.cs` | 496 |
| `Timestamp` | `SDLEvent` | `uint Timestamp` | `YamaEngine/Platform/SDL2Window.cs` | 504 |
| `Timestamp` | `SDLEvent` | `uint Timestamp` | `YamaEngine/Platform/SDL2Window.cs` | 516 |
| `Timestamp` | `SDLEvent` | `uint Timestamp` | `YamaEngine/Platform/SDL2Window.cs` | 530 |
| `Timestamp` | `SDLEvent` | `uint Timestamp` | `YamaEngine/Platform/SDL2Window.cs` | 544 |
| `Timestamp` | `SDLEvent` | `uint Timestamp` | `YamaEngine/Platform/SDL2Window.cs` | 559 |
| `Timestamp` | `SDLEvent` | `uint Timestamp` | `YamaEngine/Platform/SDL2Window.cs` | 571 |
| `Timestamp` | `SDLEvent` | `uint Timestamp` | `YamaEngine/Platform/SDL2Window.cs` | 585 |
| `Timestamp` | `SDLEvent` | `uint Timestamp` | `YamaEngine/Platform/SDL2Window.cs` | 596 |
| `Timestamp` | `SDLEvent` | `uint Timestamp` | `YamaEngine/Platform/SDL2Window.cs` | 607 |
| `Timestamp` | `SDLEvent` | `uint Timestamp` | `YamaEngine/Platform/SDL2Window.cs` | 615 |
| `Timestamp` | `SDLEvent` | `uint Timestamp` | `YamaEngine/Platform/SDL2Window.cs` | 624 |
| `TimestampNs` | `TouchAction` | `long TimestampNs` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 174 |
| `TimestampNs` | `TouchActionType` | `long TimestampNs` | `YamaEngine/Platform/AndroidAdapter.cs` | 196 |
| `TimestampToSecondsConstant` | `PlatformClock` | `static double TimestampToSecondsConstant` | `YamaEngine/Platform/PlatformClock.cs` | 230 |
| `Title` | `TouchGestureType` | `string Title` | `YamaEngine/Platform/SDL2Window.cs` | 1295 |
| `Title` | `Win32Window` | `string Title` | `YamaEngine/Platform/Win32Window.cs` | 106 |
| `ToString` | `GPUType` | `override string ToString()` | `YamaEngine/Platform/AndroidAdapter.cs` | 319 |
| `ToString` | `HarmonyOSDeviceCapabilities` | `override string ToString()` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 217 |
| `ToggleFullScreen` | `HarmonyOSWindowAdapter` | `void ToggleFullScreen()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 844 |
| `ToggleFullScreen` | `SDL2WindowAdapter` | `void ToggleFullScreen()` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 420 |
| `ToggleFullScreen` | `TouchGestureType` | `void ToggleFullScreen()` | `YamaEngine/Platform/SDL2Window.cs` | 1500 |
| `TotalFrames` | `PlatformClock` | `long TotalFrames` | `YamaEngine/Platform/PlatformClock.cs` | 70 |
| `TotalMemoryMB` | `GPUType` | `long TotalMemoryMB` | `YamaEngine/Platform/AndroidAdapter.cs` | 245 |
| `TotalMemoryMB` | `HarmonyOSDeviceCapabilities` | `int TotalMemoryMB` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 193 |
| `TotalTime` | `PlatformClock` | `float TotalTime` | `YamaEngine/Platform/PlatformClock.cs` | 67 |
| `TouchEventArgs` | `SDLEvent` | `TouchEventArgs(long fid, float x, float y, float dx, float dy, float pressure)` | `YamaEngine/Platform/SDL2Window.cs` | 711 |
| `TouchFingerTracker` | `TouchGestureType` | `TouchFingerTracker(long id, float x, float y, float t)` | `YamaEngine/Platform/SDL2Window.cs` | 917 |
| `TouchGestureEventArgs` | `TouchGestureType` | `TouchGestureEventArgs(TouchGestureType g, float x, float y, float dist, float vel)` | `YamaEngine/Platform/SDL2Window.cs` | 757 |
| `TouchID` | `SDLEvent` | `long TouchID` | `YamaEngine/Platform/SDL2Window.cs` | 572 |
| `TouchMajor` | `TouchAction` | `float TouchMajor` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 168 |
| `TouchMinor` | `TouchAction` | `float TouchMinor` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 171 |
| `Type` | `GPUType` | `GPUType Type` | `YamaEngine/Platform/AndroidAdapter.cs` | 233 |
| `Type` | `InputDeviceType` | `InputDeviceType Type` | `YamaEngine/Platform/LinuxAdapter.cs` | 411 |
| `Type` | `SDLEvent` | `uint Type` | `YamaEngine/Platform/SDL2Window.cs` | 495 |
| `Type` | `SDLEvent` | `uint Type` | `YamaEngine/Platform/SDL2Window.cs` | 503 |
| `Type` | `SDLEvent` | `uint Type` | `YamaEngine/Platform/SDL2Window.cs` | 515 |
| `Type` | `SDLEvent` | `uint Type` | `YamaEngine/Platform/SDL2Window.cs` | 529 |
| `Type` | `SDLEvent` | `uint Type` | `YamaEngine/Platform/SDL2Window.cs` | 543 |
| `Type` | `SDLEvent` | `uint Type` | `YamaEngine/Platform/SDL2Window.cs` | 558 |
| `Type` | `SDLEvent` | `uint Type` | `YamaEngine/Platform/SDL2Window.cs` | 570 |
| `Type` | `SDLEvent` | `uint Type` | `YamaEngine/Platform/SDL2Window.cs` | 584 |
| `Type` | `SDLEvent` | `uint Type` | `YamaEngine/Platform/SDL2Window.cs` | 595 |
| `Type` | `SDLEvent` | `uint Type` | `YamaEngine/Platform/SDL2Window.cs` | 606 |
| `Type` | `SDLEvent` | `uint Type` | `YamaEngine/Platform/SDL2Window.cs` | 614 |
| `Type` | `SDLEvent` | `uint Type` | `YamaEngine/Platform/SDL2Window.cs` | 623 |
| `Type` | `XEvent` | `int Type` | `YamaEngine/Platform/LinuxAdapter.cs` | 171 |
| `UnmapNotify` | `LinuxNative` | `const int UnmapNotify = 18` | `YamaEngine/Platform/LinuxAdapter.cs` | 76 |
| `Update` | `HarmonyOSInputAdapter` | `void Update(float currentTime)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 870 |
| `Update` | `SDL2InputAdapter` | `void Update(float currentTime)` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 474 |
| `Update` | `TouchGestureType` | `void Update(float x, float y, float t)` | `YamaEngine/Platform/SDL2Window.cs` | 925 |
| `Update` | `TouchGestureType` | `void Update(float currentTime)` | `YamaEngine/Platform/SDL2Window.cs` | 1051 |
| `UseFixedTimeStep` | `PlatformClock` | `bool UseFixedTimeStep` | `YamaEngine/Platform/PlatformClock.cs` | 86 |
| `UserDataDir` | `AndroidFileSystemPaths` | `string UserDataDir` | `YamaEngine/Platform/AndroidAdapter.cs` | 355 |
| `UserDataDir` | `HarmonyOSFileSystemPaths` | `string UserDataDir` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 247 |
| `VSync` | `TouchGestureType` | `bool VSync` | `YamaEngine/Platform/SDL2Window.cs` | 1307 |
| `VSync` | `Win32Window` | `bool VSync` | `YamaEngine/Platform/Win32Window.cs` | 118 |
| `Value` | `SDLEvent` | `short Value` | `YamaEngine/Platform/SDL2Window.cs` | 589 |
| `Velocity` | `TouchGestureType` | `float Velocity` | `YamaEngine/Platform/SDL2Window.cs` | 755 |
| `Vendor` | `LinuxGPUInfo` | `string Vendor` | `YamaEngine/Platform/LinuxAdapter.cs` | 276 |
| `VendorId` | `InputDeviceType` | `string VendorId` | `YamaEngine/Platform/LinuxAdapter.cs` | 414 |
| `Version` | `LinuxDistributionInfo` | `string Version` | `YamaEngine/Platform/LinuxAdapter.cs` | 220 |
| `VersionCodename` | `LinuxDistributionInfo` | `string VersionCodename` | `YamaEngine/Platform/LinuxAdapter.cs` | 223 |
| `VulkanICDs` | `LinuxGPUInfo` | `List<string> VulkanICDs` | `YamaEngine/Platform/LinuxAdapter.cs` | 291 |
| `WINDOWEVENT` | `WindowPlatform` | `const uint WINDOWEVENT              = 0x200` | `YamaEngine/Platform/SDL2Window.cs` | 401 |
| `WINDOWEVENT_CLOSE` | `WindowPlatform` | `const byte WINDOWEVENT_CLOSE          = 14` | `YamaEngine/Platform/SDL2Window.cs` | 433 |
| `WINDOWEVENT_ENTER` | `WindowPlatform` | `const byte WINDOWEVENT_ENTER          = 10` | `YamaEngine/Platform/SDL2Window.cs` | 429 |
| `WINDOWEVENT_EXPOSED` | `WindowPlatform` | `const byte WINDOWEVENT_EXPOSED        = 3` | `YamaEngine/Platform/SDL2Window.cs` | 422 |
| `WINDOWEVENT_FOCUS_GAINED` | `WindowPlatform` | `const byte WINDOWEVENT_FOCUS_GAINED   = 12` | `YamaEngine/Platform/SDL2Window.cs` | 431 |
| `WINDOWEVENT_FOCUS_LOST` | `WindowPlatform` | `const byte WINDOWEVENT_FOCUS_LOST     = 13` | `YamaEngine/Platform/SDL2Window.cs` | 432 |
| `WINDOWEVENT_HIDDEN` | `WindowPlatform` | `const byte WINDOWEVENT_HIDDEN        = 2` | `YamaEngine/Platform/SDL2Window.cs` | 421 |
| `WINDOWEVENT_LEAVE` | `WindowPlatform` | `const byte WINDOWEVENT_LEAVE          = 11` | `YamaEngine/Platform/SDL2Window.cs` | 430 |
| `WINDOWEVENT_MAXIMIZED` | `WindowPlatform` | `const byte WINDOWEVENT_MAXIMIZED     = 8` | `YamaEngine/Platform/SDL2Window.cs` | 427 |
| `WINDOWEVENT_MINIMIZED` | `WindowPlatform` | `const byte WINDOWEVENT_MINIMIZED     = 7` | `YamaEngine/Platform/SDL2Window.cs` | 426 |
| `WINDOWEVENT_MOVED` | `WindowPlatform` | `const byte WINDOWEVENT_MOVED          = 4` | `YamaEngine/Platform/SDL2Window.cs` | 423 |
| `WINDOWEVENT_RESIZED` | `WindowPlatform` | `const byte WINDOWEVENT_RESIZED        = 5` | `YamaEngine/Platform/SDL2Window.cs` | 424 |
| `WINDOWEVENT_RESTORED` | `WindowPlatform` | `const byte WINDOWEVENT_RESTORED      = 9` | `YamaEngine/Platform/SDL2Window.cs` | 428 |
| `WINDOWEVENT_SHOWN` | `WindowPlatform` | `const byte WINDOWEVENT_SHOWN         = 1` | `YamaEngine/Platform/SDL2Window.cs` | 420 |
| `WINDOWEVENT_SIZE_CHANGED` | `WindowPlatform` | `const byte WINDOWEVENT_SIZE_CHANGED   = 6` | `YamaEngine/Platform/SDL2Window.cs` | 425 |
| `WINDOWEVENT_TAKE_FOCUS` | `WindowPlatform` | `const byte WINDOWEVENT_TAKE_FOCUS    = 15` | `YamaEngine/Platform/SDL2Window.cs` | 434 |
| `WINDOWPOS_CENTERED` | `WindowPlatform` | `const int WINDOWPOS_CENTERED = 0x2FFF0000` | `YamaEngine/Platform/SDL2Window.cs` | 478 |
| `WINDOWPOS_UNDEFINED` | `WindowPlatform` | `const int WINDOWPOS_UNDEFINED = 0x1FFF0000` | `YamaEngine/Platform/SDL2Window.cs` | 479 |
| `WINDOW_ALLOW_HIGHDPI` | `WindowPlatform` | `const uint WINDOW_ALLOW_HIGHDPI       = 0x00002000` | `YamaEngine/Platform/SDL2Window.cs` | 385 |
| `WINDOW_BORDERLESS` | `WindowPlatform` | `const uint WINDOW_BORDERLESS         = 0x00000001` | `YamaEngine/Platform/SDL2Window.cs` | 377 |
| `WINDOW_FOREIGN` | `WindowPlatform` | `const uint WINDOW_FOREIGN            = 0x00000800` | `YamaEngine/Platform/SDL2Window.cs` | 388 |
| `WINDOW_FORMAT_RGBA_8888` | `HarmonyOSNative` | `const int WINDOW_FORMAT_RGBA_8888 = 1` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 128 |
| `WINDOW_FORMAT_RGBX_8888` | `HarmonyOSNative` | `const int WINDOW_FORMAT_RGBX_8888 = 2` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 129 |
| `WINDOW_FULLSCREEN` | `WindowPlatform` | `const uint WINDOW_FULLSCREEN         = 0x00001000` | `YamaEngine/Platform/SDL2Window.cs` | 381 |
| `WINDOW_FULLSCREEN_DESKTOP` | `WindowPlatform` | `const uint WINDOW_FULLSCREEN_DESKTOP = 0x00001000 \| 0x00001000` | `YamaEngine/Platform/SDL2Window.cs` | 382 |
| `WINDOW_HIDDEN` | `WindowPlatform` | `const uint WINDOW_HIDDEN             = 0x00000008` | `YamaEngine/Platform/SDL2Window.cs` | 376 |
| `WINDOW_INPUT_FOCUS` | `WindowPlatform` | `const uint WINDOW_INPUT_FOCUS        = 0x00000200` | `YamaEngine/Platform/SDL2Window.cs` | 386 |
| `WINDOW_MAXIMIZED` | `WindowPlatform` | `const uint WINDOW_MAXIMIZED          = 0x00000080` | `YamaEngine/Platform/SDL2Window.cs` | 380 |
| `WINDOW_MINIMIZED` | `WindowPlatform` | `const uint WINDOW_MINIMIZED          = 0x00000040` | `YamaEngine/Platform/SDL2Window.cs` | 379 |
| `WINDOW_MOUSE_FOCUS` | `WindowPlatform` | `const uint WINDOW_MOUSE_FOCUS        = 0x00000400` | `YamaEngine/Platform/SDL2Window.cs` | 387 |
| `WINDOW_OPENGL` | `WindowPlatform` | `const uint WINDOW_OPENGL             = 0x00000002` | `YamaEngine/Platform/SDL2Window.cs` | 383 |
| `WINDOW_RESIZABLE` | `WindowPlatform` | `const uint WINDOW_RESIZABLE          = 0x00000020` | `YamaEngine/Platform/SDL2Window.cs` | 378 |
| `WINDOW_SHOWN` | `WindowPlatform` | `const uint WINDOW_SHOWN              = 0x00000004` | `YamaEngine/Platform/SDL2Window.cs` | 375 |
| `WINDOW_VULKAN` | `WindowPlatform` | `const uint WINDOW_VULKAN             = 0x10000000` | `YamaEngine/Platform/SDL2Window.cs` | 384 |
| `W_OK` | `LinuxNative` | `const int W_OK = 2` | `YamaEngine/Platform/LinuxAdapter.cs` | 153 |
| `WaylandDisplay` | `LinuxAdapter` | `IntPtr WaylandDisplay` | `YamaEngine/Platform/LinuxAdapter.cs` | 456 |
| `Which` | `SDLEvent` | `uint Which` | `YamaEngine/Platform/SDL2Window.cs` | 532 |
| `Which` | `SDLEvent` | `uint Which` | `YamaEngine/Platform/SDL2Window.cs` | 546 |
| `Which` | `SDLEvent` | `uint Which` | `YamaEngine/Platform/SDL2Window.cs` | 561 |
| `Which` | `SDLEvent` | `int Which` | `YamaEngine/Platform/SDL2Window.cs` | 586 |
| `Which` | `SDLEvent` | `int Which` | `YamaEngine/Platform/SDL2Window.cs` | 597 |
| `Which` | `SDLEvent` | `int Which` | `YamaEngine/Platform/SDL2Window.cs` | 608 |
| `Width` | `AndroidAdapter` | `int Width` | `YamaEngine/Platform/AndroidAdapter.cs` | 432 |
| `Width` | `HarmonyOSAdapter` | `int Width` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 299 |
| `Width` | `SDLEvent` | `int Width` | `YamaEngine/Platform/SDL2Window.cs` | 645 |
| `Width` | `TouchGestureType` | `int Width` | `YamaEngine/Platform/SDL2Window.cs` | 1271 |
| `Width` | `Win32Window` | `int Width` | `YamaEngine/Platform/Win32Window.cs` | 97 |
| `Win32Window` | `Win32Window` | `Win32Window(string title = "YamaEngine", int width = 1280, int height = 720)` | `YamaEngine/Platform/Win32Window.cs` | 156 |
| `Window` | `HarmonyOSPlatformAdapter` | `IPlatformWindow Window` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 786 |
| `Window` | `SDL2Platform` | `IPlatformWindow Window` | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 595 |
| `Window` | `XEvent` | `IntPtr Window` | `YamaEngine/Platform/LinuxAdapter.cs` | 175 |
| `WindowID` | `SDLEvent` | `uint WindowID` | `YamaEngine/Platform/SDL2Window.cs` | 505 |
| `WindowID` | `SDLEvent` | `uint WindowID` | `YamaEngine/Platform/SDL2Window.cs` | 517 |
| `WindowID` | `SDLEvent` | `uint WindowID` | `YamaEngine/Platform/SDL2Window.cs` | 531 |
| `WindowID` | `SDLEvent` | `uint WindowID` | `YamaEngine/Platform/SDL2Window.cs` | 545 |
| `WindowID` | `SDLEvent` | `uint WindowID` | `YamaEngine/Platform/SDL2Window.cs` | 560 |
| `WindowID` | `SDLEvent` | `uint WindowID` | `YamaEngine/Platform/SDL2Window.cs` | 616 |
| `WindowID` | `SDLEvent` | `uint WindowID` | `YamaEngine/Platform/SDL2Window.cs` | 625 |
| `WindowResizeEventArgs` | `SDLEvent` | `WindowResizeEventArgs(int w, int h)` | `YamaEngine/Platform/SDL2Window.cs` | 648 |
| `WindowSystemType` | `LinuxAdapter` | `LinuxWindowSystemType WindowSystemType` | `YamaEngine/Platform/LinuxAdapter.cs` | 450 |
| `X` | `SDLEvent` | `int X` | `YamaEngine/Platform/SDL2Window.cs` | 534 |
| `X` | `SDLEvent` | `int X` | `YamaEngine/Platform/SDL2Window.cs` | 551 |
| `X` | `SDLEvent` | `int X` | `YamaEngine/Platform/SDL2Window.cs` | 562 |
| `X` | `SDLEvent` | `float X` | `YamaEngine/Platform/SDL2Window.cs` | 574 |
| `X` | `SDLEvent` | `float X` | `YamaEngine/Platform/SDL2Window.cs` | 633 |
| `X` | `SDLEvent` | `int X` | `YamaEngine/Platform/SDL2Window.cs` | 669 |
| `X` | `SDLEvent` | `int X` | `YamaEngine/Platform/SDL2Window.cs` | 680 |
| `X` | `SDLEvent` | `float X` | `YamaEngine/Platform/SDL2Window.cs` | 705 |
| `X` | `TouchAction` | `float X` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 159 |
| `X` | `TouchActionType` | `float X` | `YamaEngine/Platform/AndroidAdapter.cs` | 184 |
| `X` | `TouchGestureType` | `float X` | `YamaEngine/Platform/SDL2Window.cs` | 752 |
| `X11Display` | `LinuxAdapter` | `IntPtr X11Display` | `YamaEngine/Platform/LinuxAdapter.cs` | 453 |
| `XCloseDisplay` | `LinuxNative` | `static extern int XCloseDisplay(IntPtr display)` | `YamaEngine/Platform/LinuxAdapter.cs` | 41 |
| `XDefaultRootWindow` | `LinuxNative` | `static extern IntPtr XDefaultRootWindow(IntPtr display)` | `YamaEngine/Platform/LinuxAdapter.cs` | 50 |
| `XDisplayHeight` | `LinuxNative` | `static extern int XDisplayHeight(IntPtr display, int screen)` | `YamaEngine/Platform/LinuxAdapter.cs` | 47 |
| `XDisplayWidth` | `LinuxNative` | `static extern int XDisplayWidth(IntPtr display, int screen)` | `YamaEngine/Platform/LinuxAdapter.cs` | 44 |
| `XFlush` | `LinuxNative` | `static extern int XFlush(IntPtr display)` | `YamaEngine/Platform/LinuxAdapter.cs` | 53 |
| `XNextEvent` | `LinuxNative` | `static extern int XNextEvent(IntPtr display, out XEvent event_return)` | `YamaEngine/Platform/LinuxAdapter.cs` | 62 |
| `XOpenDisplay` | `LinuxNative` | `static extern IntPtr XOpenDisplay([MarshalAs(UnmanagedType.LPUTF8Str)] string? displayName)` | `YamaEngine/Platform/LinuxAdapter.cs` | 38 |
| `XPending` | `LinuxNative` | `static extern int XPending(IntPtr display)` | `YamaEngine/Platform/LinuxAdapter.cs` | 59 |
| `XSync` | `LinuxNative` | `static extern int XSync(IntPtr display, int discard)` | `YamaEngine/Platform/LinuxAdapter.cs` | 56 |
| `X_OK` | `LinuxNative` | `const int X_OK = 1` | `YamaEngine/Platform/LinuxAdapter.cs` | 154 |
| `Y` | `SDLEvent` | `int Y` | `YamaEngine/Platform/SDL2Window.cs` | 535 |
| `Y` | `SDLEvent` | `int Y` | `YamaEngine/Platform/SDL2Window.cs` | 552 |
| `Y` | `SDLEvent` | `int Y` | `YamaEngine/Platform/SDL2Window.cs` | 563 |
| `Y` | `SDLEvent` | `float Y` | `YamaEngine/Platform/SDL2Window.cs` | 575 |
| `Y` | `SDLEvent` | `float Y` | `YamaEngine/Platform/SDL2Window.cs` | 634 |
| `Y` | `SDLEvent` | `int Y` | `YamaEngine/Platform/SDL2Window.cs` | 670 |
| `Y` | `SDLEvent` | `int Y` | `YamaEngine/Platform/SDL2Window.cs` | 681 |
| `Y` | `SDLEvent` | `float Y` | `YamaEngine/Platform/SDL2Window.cs` | 706 |
| `Y` | `TouchAction` | `float Y` | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 162 |
| `Y` | `TouchActionType` | `float Y` | `YamaEngine/Platform/AndroidAdapter.cs` | 187 |
| `Y` | `TouchGestureType` | `float Y` | `YamaEngine/Platform/SDL2Window.cs` | 753 |
| `__android_log_print` | `AndroidNative` | `static extern int __android_log_print(int prio, string tag, string fmt, object arg)` | `YamaEngine/Platform/AndroidAdapter.cs` | 58 |
| `__android_log_write` | `AndroidNative` | `static extern int __android_log_write(int prio, string tag, string text)` | `YamaEngine/Platform/AndroidAdapter.cs` | 55 |
| `access` | `LinuxNative` | `static extern int access(string path, int mode)` | `YamaEngine/Platform/LinuxAdapter.cs` | 145 |
| `bottom` | `Win32Window` | `int bottom` | `YamaEngine/Platform/Win32Window.cs` | 455 |
| `cbClsExtra` | `Win32Window` | `int cbClsExtra` | `YamaEngine/Platform/Win32Window.cs` | 420 |
| `cbSize` | `Win32Window` | `uint cbSize` | `YamaEngine/Platform/Win32Window.cs` | 417 |
| `cbWndExtra` | `Win32Window` | `int cbWndExtra` | `YamaEngine/Platform/Win32Window.cs` | 421 |
| `chmod` | `LinuxNative` | `static extern int chmod(string path, int mode)` | `YamaEngine/Platform/LinuxAdapter.cs` | 142 |
| `eglGetNativeWindow` | `AndroidNative` | `static extern IntPtr eglGetNativeWindow(IntPtr display, IntPtr surface)` | `YamaEngine/Platform/AndroidAdapter.cs` | 72 |
| `getegid` | `LinuxNative` | `static extern int getegid()` | `YamaEngine/Platform/LinuxAdapter.cs` | 139 |
| `geteuid` | `LinuxNative` | `static extern int geteuid()` | `YamaEngine/Platform/LinuxAdapter.cs` | 136 |
| `getuid` | `LinuxNative` | `static extern uint getuid()` | `YamaEngine/Platform/LinuxAdapter.cs` | 148 |
| `hCursor` | `Win32Window` | `IntPtr hCursor` | `YamaEngine/Platform/Win32Window.cs` | 424 |
| `hIcon` | `Win32Window` | `IntPtr hIcon` | `YamaEngine/Platform/Win32Window.cs` | 423 |
| `hIconSm` | `Win32Window` | `IntPtr hIconSm` | `YamaEngine/Platform/Win32Window.cs` | 428 |
| `hInstance` | `Win32Window` | `IntPtr hInstance` | `YamaEngine/Platform/Win32Window.cs` | 422 |
| `hbrBackground` | `Win32Window` | `IntPtr hbrBackground` | `YamaEngine/Platform/Win32Window.cs` | 425 |
| `hwnd` | `Win32Window` | `IntPtr hwnd` | `YamaEngine/Platform/Win32Window.cs` | 434 |
| `lParam` | `Win32Window` | `IntPtr lParam` | `YamaEngine/Platform/Win32Window.cs` | 437 |
| `left` | `Win32Window` | `int left` | `YamaEngine/Platform/Win32Window.cs` | 452 |
| `libevdev_free` | `LinuxNative` | `static extern void libevdev_free(IntPtr dev)` | `YamaEngine/Platform/LinuxAdapter.cs` | 121 |
| `libevdev_get_name` | `LinuxNative` | `static extern string libevdev_get_name(IntPtr dev)` | `YamaEngine/Platform/LinuxAdapter.cs` | 127 |
| `libevdev_new` | `LinuxNative` | `static extern IntPtr libevdev_new()` | `YamaEngine/Platform/LinuxAdapter.cs` | 118 |
| `libevdev_set_fd` | `LinuxNative` | `static extern int libevdev_set_fd(IntPtr dev, int fd)` | `YamaEngine/Platform/LinuxAdapter.cs` | 124 |
| `lpfnWndProc` | `Win32Window` | `WNDPROC lpfnWndProc` | `YamaEngine/Platform/Win32Window.cs` | 419 |
| `message` | `Win32Window` | `uint message` | `YamaEngine/Platform/Win32Window.cs` | 435 |
| `pt` | `Win32Window` | `POINT pt` | `YamaEngine/Platform/Win32Window.cs` | 439 |
| `right` | `Win32Window` | `int right` | `YamaEngine/Platform/Win32Window.cs` | 454 |
| `style` | `Win32Window` | `uint style` | `YamaEngine/Platform/Win32Window.cs` | 418 |
| `time` | `Win32Window` | `uint time` | `YamaEngine/Platform/Win32Window.cs` | 438 |
| `top` | `Win32Window` | `int top` | `YamaEngine/Platform/Win32Window.cs` | 453 |
| `uname` | `LinuxNative` | `static extern int uname(IntPtr buf)` | `YamaEngine/Platform/LinuxAdapter.cs` | 133 |
| `wParam` | `Win32Window` | `IntPtr wParam` | `YamaEngine/Platform/Win32Window.cs` | 436 |
| `wl_display_connect` | `LinuxNative` | `static extern IntPtr wl_display_connect([MarshalAs(UnmanagedType.LPUTF8Str)] string? name)` | `YamaEngine/Platform/LinuxAdapter.cs` | 94 |
| `wl_display_disconnect` | `LinuxNative` | `static extern void wl_display_disconnect(IntPtr display)` | `YamaEngine/Platform/LinuxAdapter.cs` | 97 |
| `wl_display_dispatch` | `LinuxNative` | `static extern int wl_display_dispatch(IntPtr display)` | `YamaEngine/Platform/LinuxAdapter.cs` | 103 |
| `wl_display_dispatch_pending` | `LinuxNative` | `static extern int wl_display_dispatch_pending(IntPtr display)` | `YamaEngine/Platform/LinuxAdapter.cs` | 106 |
| `wl_display_get_fd` | `LinuxNative` | `static extern int wl_display_get_fd(IntPtr display)` | `YamaEngine/Platform/LinuxAdapter.cs` | 109 |
| `wl_display_get_registry` | `LinuxNative` | `static extern IntPtr wl_display_get_registry(IntPtr display)` | `YamaEngine/Platform/LinuxAdapter.cs` | 112 |
| `wl_display_roundtrip` | `LinuxNative` | `static extern int wl_display_roundtrip(IntPtr display)` | `YamaEngine/Platform/LinuxAdapter.cs` | 100 |
| `x` | `Win32Window` | `int x` | `YamaEngine/Platform/Win32Window.cs` | 445 |
| `xcb_connect` | `LinuxNative` | `static extern IntPtr xcb_connect(IntPtr displayName, out int screen)` | `YamaEngine/Platform/LinuxAdapter.cs` | 85 |
| `xcb_disconnect` | `LinuxNative` | `static extern void xcb_disconnect(IntPtr connection)` | `YamaEngine/Platform/LinuxAdapter.cs` | 88 |
| `y` | `Win32Window` | `int y` | `YamaEngine/Platform/Win32Window.cs` | 446 |
