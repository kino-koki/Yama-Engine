# 类型索引 · `YamaEngine.Platform`

> 命名空间 YamaEngine.Platform 下的全部类型声明，按源文件顺序排列。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 类型声明 | 47 |
| 公开/受保护成员 | 839 |
| 涉及源文件 | 7 |

---

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `AndroidNative` | `class` | 26 | `YamaEngine/Platform/AndroidAdapter.cs` | 32 |
| `AndroidLifecycleState` | `enum` | 0 | `YamaEngine/Platform/AndroidAdapter.cs` | 139 |
| `AndroidTouchEvent` | `class` | 0 | `YamaEngine/Platform/AndroidAdapter.cs` | 164 |
| `TouchActionType` | `enum` | 9 | `YamaEngine/Platform/AndroidAdapter.cs` | 167 |
| `AndroidDeviceInfo` | `class` | 2 | `YamaEngine/Platform/AndroidAdapter.cs` | 212 |
| `GPUType` | `enum` | 17 | `YamaEngine/Platform/AndroidAdapter.cs` | 221 |
| `AndroidFileSystemPaths` | `class` | 12 | `YamaEngine/Platform/AndroidAdapter.cs` | 334 |
| `AndroidAdapter` | `class` | 32 | `YamaEngine/Platform/AndroidAdapter.cs` | 393 |
| `HarmonyOSNative` | `class` | 20 | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 36 |
| `HarmonyOSTouchEvent` | `class` | 0 | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 141 |
| `TouchAction` | `enum` | 8 | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 144 |
| `HarmonyOSDeviceCapabilities` | `class` | 11 | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 184 |
| `HarmonyOSFileSystemPaths` | `class` | 8 | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 232 |
| `HarmonyOSAdapter` | `class` | 17 | `YamaEngine/Platform/HarmonyOSAdapter.cs` | 283 |
| `LinuxNative` | `class` | 55 | `YamaEngine/Platform/LinuxAdapter.cs` | 31 |
| `XEvent` | `struct` | 3 | `YamaEngine/Platform/LinuxAdapter.cs` | 169 |
| `LinuxWindowSystemType` | `enum` | 0 | `YamaEngine/Platform/LinuxAdapter.cs` | 196 |
| `LinuxDistributionInfo` | `class` | 6 | `YamaEngine/Platform/LinuxAdapter.cs` | 211 |
| `LinuxGPUInfo` | `class` | 11 | `YamaEngine/Platform/LinuxAdapter.cs` | 273 |
| `EvdevDeviceInfo` | `class` | 2 | `YamaEngine/Platform/LinuxAdapter.cs` | 389 |
| `InputDeviceType` | `enum` | 5 | `YamaEngine/Platform/LinuxAdapter.cs` | 398 |
| `LinuxAdapter` | `class` | 20 | `YamaEngine/Platform/LinuxAdapter.cs` | 439 |
| `LinuxVulkanConfig` | `class` | 4 | `YamaEngine/Platform/LinuxAdapter.cs` | 817 |
| `IPlatformWindow` | `interface` | 0 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 30 |
| `IPlatformInput` | `interface` | 0 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 85 |
| `IPlatformFileSystem` | `interface` | 0 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 131 |
| `IPlatformAudio` | `interface` | 0 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 167 |
| `IPlatform` | `interface` | 0 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 192 |
| `IPlatformCapabilities` | `interface` | 0 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 229 |
| `BasePlatformFileSystem` | `class` | 11 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 259 |
| `BasePlatformAudio` | `class` | 8 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 351 |
| `SDL2WindowAdapter` | `class` | 19 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 395 |
| `SDL2InputAdapter` | `class` | 16 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 467 |
| `GenericPlatformFileSystem` | `class` | 2 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 504 |
| `GenericPlatformAudio` | `class` | 3 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 539 |
| `DefaultPlatformCapabilities` | `class` | 9 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 553 |
| `SDL2Platform` | `class` | 11 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 575 |
| `PlatformFactory` | `class` | 5 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 644 |
| `HarmonyOSPlatformAdapter` | `class` | 10 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 772 |
| `HarmonyOSWindowAdapter` | `class` | 19 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 826 |
| `HarmonyOSInputAdapter` | `class` | 16 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 863 |
| `HarmonyOSFileSystemAdapter` | `class` | 4 | `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 891 |
| `PlatformClock` | `class` | 16 | `YamaEngine/Platform/PlatformClock.cs` | 25 |
| `WindowPlatform` | `enum` | 176 | `YamaEngine/Platform/SDL2Window.cs` | 35 |
| `SDLEvent` | `struct` | 112 | `YamaEngine/Platform/SDL2Window.cs` | 493 |
| `TouchGestureType` | `enum` | 94 | `YamaEngine/Platform/SDL2Window.cs` | 732 |
| `Win32Window` | `class` | 40 | `YamaEngine/Platform/Win32Window.cs` | 28 |
