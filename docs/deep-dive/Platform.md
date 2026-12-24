# 深度说明 · Platform

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 7 |
| 类型声明 | 47 |
| 公开/受保护成员 | 839 |
| 源码行数 | 5699 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 4 |
| 平均成员/类型 | 17.85 |

---

## 结构画像

本组共 47 个类型声明，类型形态分布：`class` 31、`enum` 8、`interface` 6、`struct` 2。
公开/受保护成员 839 个，平均每个类型 17.85 个。
命名空间分布：`YamaEngine.Platform` 47。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Platform/SDL2Window.cs` | 1779 | 3 | 382 |
| `YamaEngine/Platform/PlatformAbstractionLayer.cs` | 912 | 19 | 133 |
| `YamaEngine/Platform/LinuxAdapter.cs` | 831 | 9 | 106 |
| `YamaEngine/Platform/AndroidAdapter.cs` | 788 | 8 | 98 |
| `YamaEngine/Platform/HarmonyOSAdapter.cs` | 622 | 6 | 64 |
| `YamaEngine/Platform/Win32Window.cs` | 535 | 1 | 40 |
| `YamaEngine/Platform/PlatformClock.cs` | 232 | 1 | 16 |

## 行数最高的十个文件

- `YamaEngine/Platform/SDL2Window.cs` — 1779 行
- `YamaEngine/Platform/PlatformAbstractionLayer.cs` — 912 行
- `YamaEngine/Platform/LinuxAdapter.cs` — 831 行
- `YamaEngine/Platform/AndroidAdapter.cs` — 788 行
- `YamaEngine/Platform/HarmonyOSAdapter.cs` — 622 行
- `YamaEngine/Platform/Win32Window.cs` — 535 行
- `YamaEngine/Platform/PlatformClock.cs` — 232 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 45 |
| `System.IO` | 42 |
| `System.Runtime.InteropServices` | 27 |
| `System.Diagnostics` | 1 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Platform.md`。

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
