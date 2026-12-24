# API 参考 · Platform

> 源码目录 `Platform` 下 7 个 C# 文件、47 个类型声明、839 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 7 |
| 类型声明 | 47 |
| 公开/受保护成员 | 839 |
| 带 XML/行注释的类型 | 42 |
| 源码行数（含注释与空行） | 5699 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Platform` — 47 个类型

## 类型与成员

### 源文件 `YamaEngine/Platform/AndroidAdapter.cs`

该文件 788 行；下列 8 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.IO`, `System.Runtime.InteropServices`

#### `YamaEngine.Platform.AndroidNative`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Platform/AndroidAdapter.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / Android NDK 原生函数 P/Invoke 声明。 / 覆盖 NativeActivity、输入事件、传感器、文件系统等核心 API。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static extern IntPtr ANativeActivity_fromJava(IntPtr env, IntPtr activity)` | 42 |  |
| `static extern void ANativeActivity_showSoftInput(IntPtr activity, int flags)` | 46 |  |
| `static extern void ANativeActivity_hideSoftInput(IntPtr activity, int flags)` | 50 |  |
| `static extern int __android_log_write(int prio, string tag, string text)` | 55 |  |
| `static extern int __android_log_print(int prio, string tag, string fmt, object arg)` | 58 |  |
| `const int ANDROID_LOG_VERBOSE = 2` | 61 |  |
| `const int ANDROID_LOG_DEBUG   = 3` | 62 |  |
| `const int ANDROID_LOG_INFO    = 4` | 63 |  |
| `const int ANDROID_LOG_WARN    = 5` | 64 |  |
| `const int ANDROID_LOG_ERROR   = 6` | 65 |  |
| `const int ANDROID_LOG_FATAL   = 7` | 66 |  |
| `static extern IntPtr eglGetNativeWindow(IntPtr display, IntPtr surface)` | 72 |  |
| `static extern IntPtr AAssetManager_open(IntPtr mgr,` | 78 |  |
| `static extern void AAsset_close(IntPtr asset)` | 83 |  |
| `static extern int AAsset_read(IntPtr asset, byte[] buf, int count)` | 87 |  |
| `static extern long AAsset_getLength(IntPtr asset)` | 91 |  |
| `static extern IntPtr AAssetManager_fromJava(IntPtr env, IntPtr assetManager)` | 95 |  |
| `const int AASSET_MODE_UNKNOWN   = 0` | 98 |  |
| `const int AASSET_MODE_RANDOM     = 1` | 99 |  |
| `const int AASSET_MODE_STREAMING  = 2` | 100 |  |
| `const int AASSET_MODE_BUFFER     = 3` | 101 |  |
| `static extern IntPtr ANativeActivity_getInternalDataPath(IntPtr activity, out int length)` | 107 |  |
| `static extern IntPtr ANativeActivity_getExternalFilesDir(IntPtr activity, out int length)` | 111 |  |
| `static extern IntPtr ANativeActivity_getCachePath(IntPtr activity, out int length)` | 115 |  |
| `static extern float ANativeWindow_getRefreshRate(IntPtr window)` | 121 |  |
| `static extern int ANativeWindow_createVulkanSurface(` | 127 |  |

#### `YamaEngine.Platform.AndroidLifecycleState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Platform/AndroidAdapter.cs:139`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / Android 应用生命周期状态。 / 对应 NativeActivity 的回调事件序列。

#### `YamaEngine.Platform.AndroidTouchEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Platform/AndroidAdapter.cs:164`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / Android 触摸输入事件。从 AMotionEvent 映射而来。 / /summary>

#### `YamaEngine.Platform.TouchActionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Platform/AndroidAdapter.cs:167`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary>触摸动作类型。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TouchActionType Action` | 178 | summary>事件动作。</summary> |
| `int PointerId` | 181 | summary>手指 ID。</summary> |
| `float X` | 184 | summary>X 坐标（像素）。</summary> |
| `float Y` | 187 | summary>Y 坐标（像素）。</summary> |
| `float Pressure` | 190 | summary>触摸压力值（0.0 ~ 1.0）。</summary> |
| `float Size` | 193 | summary>触摸区域大小。</summary> |
| `long TimestampNs` | 196 | summary>时间戳（纳秒）。</summary> |
| `int PointerCount` | 199 | summary>当前活动触摸点数量。</summary> |
| `int Source` | 202 | summary>触摸源类型（触摸屏/手写笔/鼠标）。</summary> |

#### `YamaEngine.Platform.AndroidDeviceInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Platform/AndroidAdapter.cs:212`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / Android 设备硬件信息。包括 GPU 型号识别、内存、屏幕等。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string GPURenderer` | 215 | summary>GPU 渲染器（如 Adreno 650, Mali-G78, Mali-T880, Tensor GPU 等）。</summary> |
| `string GPUVendor` | 218 | summary>GPU 厂商（Qualcomm / ARM / NVIDIA / IMG / Unknown）。</summary> |

#### `YamaEngine.Platform.GPUType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Platform/AndroidAdapter.cs:221`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary>GPU 类型分类。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GPUType Type` | 233 | summary>GPU 类型。</summary> |
| `string Model` | 236 | summary>设备型号（如 SM-G998B, Pixel 7 Pro）。</summary> |
| `int SdkVersion` | 239 | summary>Android SDK 版本号。</summary> |
| `string AndroidVersion` | 242 | summary>Android 版本字符串。</summary> |
| `long TotalMemoryMB` | 245 | summary>设备总内存（MB）。</summary> |
| `long AvailableMemoryMB` | 248 | summary>可用内存（MB）。</summary> |
| `int ScreenWidth` | 251 | summary>屏幕宽度（像素）。</summary> |
| `int ScreenHeight` | 254 | summary>屏幕高度（像素）。</summary> |
| `int ScreenDPI` | 257 | summary>屏幕 DPI。</summary> |
| `float RefreshRate` | 260 | summary>屏幕刷新率（Hz）。</summary> |
| `bool SupportsVulkan` | 263 | summary>是否支持 Vulkan。</summary> |
| `bool Is64Bit` | 266 | summary>是否 64 位系统。</summary> |
| `bool IsPowerSaveMode` | 269 | summary>是否低功耗模式。</summary> |
| `int MaxTouchPoints` | 272 | summary>最大并发触摸点数。</summary> |
| `static GPUType IdentifyGPUType(string renderer)` | 275 | summary>从 GL 渲染器字符串识别 GPU 类型。</summary> |
| `int GetRecommendedQualityLevel()` | 289 | summary>GPU 的推荐质量级别（0=最低, 1=低, 2=中, 3=高, 4=最高）。</summary> |
| `override string ToString()` | 319 | summary>可读描述。</summary> |

#### `YamaEngine.Platform.AndroidFileSystemPaths`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Platform/AndroidAdapter.cs:334`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / Android 文件系统路径映射。 / Android 的文件访问受沙箱限制，需要通过特定 API 获取合法路径。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string InternalDataPath` | 337 | summary>应用内部存储路径（如 /data/data/com.yama.engine/files）。</summary> |
| `string ExternalFilesDir` | 340 | summary>外部存储路径（如 /sdcard/Android/data/com.yama.engine/files）。</summary> |
| `string ExternalStorageRoot` | 343 | summary>外部共享存储根目录。</summary> |
| `string CacheDir` | 346 | summary>缓存目录。</summary> |
| `string ObbDir` | 349 | summary>OBB 扩展文件目录。</summary> |
| `string EngineDir` | 352 | summary>引擎资源目录（跟随 APK 安装）。</summary> |
| `string UserDataDir` | 355 | summary>用户数据目录。</summary> |
| `IntPtr AssetManagerPtr` | 358 | summary>APK 内 Assets 访问方式：通过 AAssetManager。</summary> |
| `string GetAssetPath(string assetRelativePath)` | 361 | summary>获取 Assets 内文件的完整逻辑路径。</summary> |
| `string GetInternalPath(string relativePath)` | 364 | summary>构建内部存储完整路径。</summary> |
| `string GetExternalPath(string relativePath)` | 368 | summary>构建外部存储完整路径。</summary> |
| `void EnsureDirectory(string path)` | 372 | summary>确保目录存在。</summary> |

#### `YamaEngine.Platform.AndroidAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Platform/AndroidAdapter.cs:393`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：32
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / Android 平台适配器。封装 Android NativeActivity 生命周期、 / JNI 桥接、触摸输入、文件系统和设备信息查询。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IntPtr NativeActivityPtr` | 408 | summary>NativeActivity 指针。</summary> |
| `IntPtr NativeWindowHandle` | 411 | summary>原生窗口句柄。</summary> |
| `AndroidLifecycleState LifecycleState` | 414 | summary>当前生命周期状态。</summary> |
| `AndroidDeviceInfo DeviceInfo` | 420 | summary>设备信息。</summary> |
| `AndroidFileSystemPaths FileSystemPaths` | 423 | summary>文件系统路径。</summary> |
| `bool IsForeground` | 426 | summary>是否在前台。</summary> |
| `bool IsInitialized` | 429 | summary>是否已初始化。</summary> |
| `int Width` | 432 | summary>窗口宽度。</summary> |
| `int Height` | 435 | summary>窗口高度。</summary> |
| `event EventHandler<AndroidTouchEvent>? OnTouchEvent` | 439 | summary>触摸输入事件。</summary> |
| `event EventHandler<AndroidLifecycleState>? OnLifecycleChanged` | 442 | summary>生命周期状态变化。</summary> |
| `event EventHandler<(int Width, int Height)>? OnResize` | 445 | summary>窗口尺寸变化。</summary> |
| `event EventHandler? OnConfigurationChanged` | 448 | summary>配置变化（屏幕旋转等）。</summary> |
| `void Initialize(IntPtr nativeActivity, IntPtr assetManager)` | 457 | summary> |
| `void OnNativeWindowCreated(IntPtr nativeWindow)` | 587 | summary>处理 NativeActivity.onNativeWindowCreated 回调。</summary> |
| `void OnNativeWindowResized(IntPtr nativeWindow, int newWidth, int newHeight)` | 600 | summary>处理 NativeActivity.onNativeWindowResized 回调。</summary> |
| `void OnNativeWindowDestroyed(IntPtr nativeWindow)` | 608 | summary>处理 NativeActivity.onNativeWindowDestroyed 回调。</summary> |
| `void OnStart()` | 614 | summary>处理 NativeActivity.onStart 回调。</summary> |
| `void OnResume()` | 624 | summary>处理 NativeActivity.onResume 回调（回到前台）。</summary> |
| `void OnPause()` | 634 | summary>处理 NativeActivity.onPause 回调（进入后台）。</summary> |
| `void OnStop()` | 646 | summary>处理 NativeActivity.onStop 回调。</summary> |
| `void OnDestroy()` | 656 | summary>处理 NativeActivity.onDestroy 回调。</summary> |
| `void OnLowMemory()` | 667 | summary>处理 NativeActivity.onLowMemory 回调。</summary> |
| `void MapMotionEvent(AndroidTouchEvent evt)` | 677 | summary> |
| `object? CallJavaMethod(string className, string methodName, string signature, object?[]? args)` | 692 | summary> |
| `ulong CreateVulkanSurface(IntPtr vulkanInstance)` | 708 | summary> |
| `static void Log(string tag, string message, int priority = AndroidNative.ANDROID_LOG_INFO)` | 723 | summary>输出 Android logcat 日志。</summary> |
| `static void LogDebug(string tag, string message)` | 730 | summary>输出调试日志。</summary> |
| `static void LogWarn(string tag, string message)` | 733 | summary>输出警告日志。</summary> |
| `static void LogError(string tag, string message)` | 736 | summary>输出错误日志。</summary> |
| `byte[]? ReadAsset(string assetPath)` | 740 | summary>从 APK Assets 读取文件内容。</summary> |
| `void Dispose()` | 772 |  |

### 源文件 `YamaEngine/Platform/HarmonyOSAdapter.cs`

该文件 622 行；下列 6 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.IO`, `System.Runtime.InteropServices`

#### `YamaEngine.Platform.HarmonyOSNative`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Platform/HarmonyOSAdapter.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / HarmonyOS 原生 API P/Invoke 声明。 / 声明 HarmonyOS Native Window、Input、System 信息的桥接接口。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static extern IntPtr OH_NativeWindow_Create(int width, int height, int format)` | 46 |  |
| `static extern int OH_NativeWindow_Destroy(IntPtr window)` | 50 |  |
| `static extern int OH_NativeWindow_SetSize(IntPtr window, int width, int height)` | 54 |  |
| `static extern int OH_NativeWindow_GetSize(IntPtr window, out int width, out int height)` | 58 |  |
| `static extern int OH_NativeWindow_SetSurfaceColorSpace(IntPtr window, int colorSpace)` | 62 |  |
| `static extern int OH_InputEvent_RegisterCallback(` | 72 |  |
| `static extern int OH_InputEvent_UnregisterCallback(IntPtr eventHub, IntPtr callback)` | 79 |  |
| `static extern int OH_DeviceInfo_GetModel(byte[] buffer, int bufferSize)` | 86 |  |
| `static extern int OH_DeviceInfo_GetGPURenderer(byte[] buffer, int bufferSize)` | 90 |  |
| `static extern int OH_DeviceInfo_GetTotalMemoryMB()` | 94 |  |
| `static extern int OH_DeviceInfo_GetScreenResolution(out int width, out int height)` | 98 |  |
| `static extern int OH_DeviceInfo_GetScreenDPI(out int dpiX, out int dpiY)` | 102 |  |
| `static extern int OH_File_GetFilesDir(byte[] buffer, int bufferSize)` | 109 |  |
| `static extern int OH_File_GetCacheDir(byte[] buffer, int bufferSize)` | 113 |  |
| `static extern int OH_File_GetTempDir(byte[] buffer, int bufferSize)` | 117 |  |
| `static extern int OH_Vulkan_CreateSurface(` | 124 |  |
| `const int WINDOW_FORMAT_RGBA_8888 = 1` | 128 |  |
| `const int WINDOW_FORMAT_RGBX_8888 = 2` | 129 |  |
| `const int COLOR_SPACE_SRGB = 0` | 130 |  |
| `const int COLOR_SPACE_DISPLAY_P3 = 1` | 131 |  |

#### `YamaEngine.Platform.HarmonyOSTouchEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Platform/HarmonyOSAdapter.cs:141`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / HarmonyOS 触摸输入事件。从 HarmonyOS 原生输入事件映射而来。 / /summary>

#### `YamaEngine.Platform.TouchAction`

- 类别：`public enum`
- 声明位置：`YamaEngine/Platform/HarmonyOSAdapter.cs:144`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary>触摸类型：按下/抬起/移动/取消。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TouchAction Action` | 153 | summary>事件动作类型。</summary> |
| `int FingerId` | 156 | summary>手指 ID（多指触摸标识）。</summary> |
| `float X` | 159 | summary>触摸点 X 坐标（像素）。</summary> |
| `float Y` | 162 | summary>触摸点 Y 坐标（像素）。</summary> |
| `float Pressure` | 165 | summary>触摸压力值（0.0 ~ 1.0）。</summary> |
| `float TouchMajor` | 168 | summary>触摸区域宽度。</summary> |
| `float TouchMinor` | 171 | summary>触摸区域高度。</summary> |
| `long TimestampNs` | 174 | summary>时间戳（纳秒）。</summary> |

#### `YamaEngine.Platform.HarmonyOSDeviceCapabilities`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Platform/HarmonyOSAdapter.cs:184`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / HarmonyOS 设备能力信息。描述当前设备的硬件规格。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Model` | 187 | summary>设备型号（如 Mate 60 Pro, P60 等）。</summary> |
| `string GPURenderer` | 190 | summary>GPU 渲染器名称。</summary> |
| `int TotalMemoryMB` | 193 | summary>设备总内存（MB）。</summary> |
| `int ScreenWidth` | 196 | summary>屏幕宽度（像素）。</summary> |
| `int ScreenHeight` | 199 | summary>屏幕高度（像素）。</summary> |
| `int DpiX` | 202 | summary>屏幕 DPI X。</summary> |
| `int DpiY` | 205 | summary>屏幕 DPI Y。</summary> |
| `float RefreshRate` | 208 | summary>屏幕刷新率（Hz）。</summary> |
| `bool SupportsVulkan` | 211 | summary>是否支持 Vulkan。</summary> |
| `int MaxTouchPoints` | 214 | summary>最大并发触摸点数。</summary> |
| `override string ToString()` | 217 | summary>构建可读描述。</summary> |

#### `YamaEngine.Platform.HarmonyOSFileSystemPaths`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Platform/HarmonyOSAdapter.cs:232`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / HarmonyOS 文件系统路径映射。HarmonyOS 使用应用沙箱文件系统， / 需要通过 Native API 获取合法的路径。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FilesDir` | 235 | summary>应用文件目录（如 /data/app/xxx/files）。</summary> |
| `string CacheDir` | 238 | summary>应用缓存目录（如 /data/app/xxx/cache）。</summary> |
| `string TempDir` | 241 | summary>临时文件目录。</summary> |
| `string EngineDir` | 244 | summary>引擎资源目录（引擎包内路径）。</summary> |
| `string UserDataDir` | 247 | summary>用户数据目录。</summary> |
| `static bool PathExists(string path)` | 250 | summary>检查路径是否存在。</summary> |
| `string GetFilesPath(string relativePath)` | 257 | summary>构建相对于 FilesDir 的完整路径。</summary> |
| `string GetCachePath(string relativePath)` | 263 | summary>构建相对于 CacheDir 的完整路径。</summary> |

#### `YamaEngine.Platform.HarmonyOSAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Platform/HarmonyOSAdapter.cs:283`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / HarmonyOS 平台适配器。封装 HarmonyOS 特有的窗口管理、 / 输入处理、文件系统和设备信息查询。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IntPtr NativeWindowHandle` | 296 | summary>原生窗口句柄。</summary> |
| `int Width` | 299 | summary>窗口宽度。</summary> |
| `int Height` | 302 | summary>窗口高度。</summary> |
| `HarmonyOSDeviceCapabilities DeviceCapabilities` | 305 | summary>设备能力信息。</summary> |
| `HarmonyOSFileSystemPaths FileSystemPaths` | 308 | summary>文件系统路径。</summary> |
| `bool IsInitialized` | 311 | summary>是否已初始化。</summary> |
| `event EventHandler<HarmonyOSTouchEvent>? OnTouchEvent` | 315 | summary>触摸输入事件回调。</summary> |
| `event EventHandler<(int Width, int Height)>? OnResize` | 318 | summary>窗口尺寸变化回调。</summary> |
| `void Initialize(int requestedWidth = 0, int requestedHeight = 0)` | 327 | summary> |
| `ulong CreateVulkanSurface(IntPtr vulkanInstance)` | 526 | summary> |
| `void SetWindowSize(int width, int height)` | 540 | summary>设置窗口尺寸。</summary> |
| `void SetColorSpace(int colorSpace)` | 550 | summary>设置色彩空间（SRGB / Display P3）。</summary> |
| `void OnArkTSCreate(int width, int height)` | 574 | summary>引擎初始化（由 ArkTS onCreate 调用）。</summary> |
| `void OnArkTSActive()` | 580 | summary>引擎恢复到前台（由 ArkTS onActive 调用）。</summary> |
| `void OnArkTSInactive()` | 586 | summary>引擎暂停到后台（由 ArkTS onInactive 调用）。</summary> |
| `void OnArkTSDestroy()` | 592 | summary>引擎销毁（由 ArkTS onDestroy 调用）。</summary> |
| `void Dispose()` | 598 |  |

### 源文件 `YamaEngine/Platform/LinuxAdapter.cs`

该文件 831 行；下列 9 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.IO`, `System.Runtime.InteropServices`

#### `YamaEngine.Platform.LinuxNative`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Platform/LinuxAdapter.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：55
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / Linux 原生函数 P/Invoke 声明。 / 覆盖 X11, Wayland, evdev, 以及 Linux 系统信息 API。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static extern IntPtr XOpenDisplay([MarshalAs(UnmanagedType.LPUTF8Str)] string? displayName)` | 38 |  |
| `static extern int XCloseDisplay(IntPtr display)` | 41 |  |
| `static extern int XDisplayWidth(IntPtr display, int screen)` | 44 |  |
| `static extern int XDisplayHeight(IntPtr display, int screen)` | 47 |  |
| `static extern IntPtr XDefaultRootWindow(IntPtr display)` | 50 |  |
| `static extern int XFlush(IntPtr display)` | 53 |  |
| `static extern int XSync(IntPtr display, int discard)` | 56 |  |
| `static extern int XPending(IntPtr display)` | 59 |  |
| `static extern int XNextEvent(IntPtr display, out XEvent event_return)` | 62 |  |
| `const int ClientMessage = 33` | 65 |  |
| `const int ResizeRequest = 23` | 66 |  |
| `const int ConfigureNotify = 22` | 67 |  |
| `const int KeyPress = 2` | 68 |  |
| `const int KeyRelease = 3` | 69 |  |
| `const int ButtonPress = 4` | 70 |  |
| `const int ButtonRelease = 5` | 71 |  |
| `const int MotionNotify = 6` | 72 |  |
| `const int FocusIn = 9` | 73 |  |
| `const int FocusOut = 10` | 74 |  |
| `const int MapNotify = 19` | 75 |  |
| `const int UnmapNotify = 18` | 76 |  |
| `const int DestroyNotify = 17` | 77 |  |
| `const int Expose = 12` | 78 |  |
| `const int SelectionNotify = 31` | 79 |  |
| `static extern IntPtr xcb_connect(IntPtr displayName, out int screen)` | 85 |  |
| `static extern void xcb_disconnect(IntPtr connection)` | 88 |  |
| `static extern IntPtr wl_display_connect([MarshalAs(UnmanagedType.LPUTF8Str)] string? name)` | 94 |  |
| `static extern void wl_display_disconnect(IntPtr display)` | 97 |  |
| `static extern int wl_display_roundtrip(IntPtr display)` | 100 |  |
| `static extern int wl_display_dispatch(IntPtr display)` | 103 |  |
| `static extern int wl_display_dispatch_pending(IntPtr display)` | 106 |  |
| `static extern int wl_display_get_fd(IntPtr display)` | 109 |  |
| `static extern IntPtr wl_display_get_registry(IntPtr display)` | 112 |  |
| `static extern IntPtr libevdev_new()` | 118 |  |
| `static extern void libevdev_free(IntPtr dev)` | 121 |  |
| `static extern int libevdev_set_fd(IntPtr dev, int fd)` | 124 |  |
| `static extern string libevdev_get_name(IntPtr dev)` | 127 |  |
| `static extern int uname(IntPtr buf)` | 133 |  |
| `static extern int geteuid()` | 136 |  |
| `static extern int getegid()` | 139 |  |
| `static extern int chmod(string path, int mode)` | 142 |  |
| `static extern int access(string path, int mode)` | 145 |  |
| `static extern uint getuid()` | 148 |  |
| `const int F_OK = 0` | 151 |  |
| `const int R_OK = 4` | 152 |  |
| `const int W_OK = 2` | 153 |  |
| `const int X_OK = 1` | 154 |  |
| `const int S_IRWXU = 0x01C0;  // rwx for owner` | 157 |  |
| `const int S_IRUSR = 0x0100` | 158 |  |
| `const int S_IWUSR = 0x0080` | 159 |  |
| `const int S_IXUSR = 0x0040` | 160 |  |
| `const int S_IRWXG = 0x0038;  // rwx for group` | 161 |  |
| `const int S_IRGRP = 0x0020` | 162 |  |
| `const int S_IRWXO = 0x0007;  // rwx for others` | 163 |  |
| `const int S_IROTH = 0x0004` | 164 |  |

#### `YamaEngine.Platform.XEvent`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Platform/LinuxAdapter.cs:169`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Platform`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Type` | 171 |  |
| `IntPtr Display` | 174 |  |
| `IntPtr Window` | 175 |  |

#### `YamaEngine.Platform.LinuxWindowSystemType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Platform/LinuxAdapter.cs:196`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / Linux 窗口系统类型。 / /summary>

#### `YamaEngine.Platform.LinuxDistributionInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Platform/LinuxAdapter.cs:211`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / Linux 发行版信息。从 /etc/os-release 解析。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 214 | summary>发行版 ID（如 ubuntu, fedora, arch, debian）。</summary> |
| `string PrettyName` | 217 | summary>发行版全名（如 Ubuntu 22.04.3 LTS）。</summary> |
| `string Version` | 220 | summary>版本号。</summary> |
| `string VersionCodename` | 223 | summary>版本代号。</summary> |
| `bool IsKnown` | 226 | summary>是否为已知发行版。</summary> |
| `static LinuxDistributionInfo Parse()` | 229 | summary>解析 /etc/os-release 文件。</summary> |

#### `YamaEngine.Platform.LinuxGPUInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Platform/LinuxAdapter.cs:273`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / Linux GPU 驱动信息。识别 Mesa / NVIDIA / AMDGPU-PRO 等驱动。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Vendor` | 276 | summary>GPU 厂商。</summary> |
| `string Renderer` | 279 | summary>GPU 渲染器。</summary> |
| `string DriverName` | 282 | summary>驱动名称（如 i965, iris, radeonsi, nvidia-drm）。</summary> |
| `string MesaVersion` | 285 | summary>Mesa 版本号（如 23.2.1）。</summary> |
| `string NvidiaVersion` | 288 | summary>NVIDIA 驱动版本号。</summary> |
| `List<string> VulkanICDs` | 291 | summary>Vulkan ICD 信息。</summary> |
| `bool SupportsVulkan` | 294 | summary>是否支持 Vulkan。</summary> |
| `static LinuxGPUInfo Detect()` | 297 | summary>从 /sys 或 /proc 解析 GPU 驱动信息。</summary> |
| `bool IsMesa` | 373 | summary>是否为 Mesa 开源驱动。</summary> |
| `bool IsNvidia` | 376 | summary>是否为 NVIDIA 专有驱动。</summary> |
| `bool IsAMDGPU` | 379 | summary>是否为 AMDGPU。</summary> |

#### `YamaEngine.Platform.EvdevDeviceInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Platform/LinuxAdapter.cs:389`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / evdev 输入设备信息。用于热插拔检测。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string DevicePath` | 392 | summary>设备路径（如 /dev/input/event0）。</summary> |
| `string Name` | 395 | summary>设备名称。</summary> |

#### `YamaEngine.Platform.InputDeviceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Platform/LinuxAdapter.cs:398`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary>设备类型：键盘/鼠标/手柄/触摸板/触摸屏。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InputDeviceType Type` | 411 | summary>设备类型。</summary> |
| `string VendorId` | 414 | summary>供应商 ID。</summary> |
| `string ProductId` | 417 | summary>产品 ID。</summary> |
| `string BusType` | 420 | summary>总线类型。</summary> |
| `bool IsConnected` | 423 | summary>是否为已连接的设备。</summary> |

#### `YamaEngine.Platform.LinuxAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Platform/LinuxAdapter.cs:439`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / Linux 平台适配器。封装 X11/Wayland 窗口管理、 / evdev 输入设备热插拔、文件系统权限处理和 Vulkan 实例配置。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LinuxWindowSystemType WindowSystemType` | 450 | summary>当前窗口系统类型。</summary> |
| `IntPtr X11Display` | 453 | summary>X11 Display 句柄。</summary> |
| `IntPtr WaylandDisplay` | 456 | summary>Wayland Display 句柄。</summary> |
| `LinuxDistributionInfo Distribution` | 459 | summary>发行版信息。</summary> |
| `LinuxGPUInfo GPUInfo` | 462 | summary>GPU 信息。</summary> |
| `List<EvdevDeviceInfo> InputDevices` | 465 | summary>已检测到的输入设备列表。</summary> |
| `bool IsInitialized` | 468 | summary>是否已初始化。</summary> |
| `event EventHandler<EvdevDeviceInfo>? OnInputDeviceAdded` | 472 | summary>输入设备热插拔事件。</summary> |
| `event EventHandler<EvdevDeviceInfo>? OnInputDeviceRemoved` | 473 |  |
| `void Initialize()` | 480 | summary> |
| `void StartHotplugMonitoring()` | 609 | summary> |
| `void StopHotplugMonitoring()` | 621 | summary>停止热插拔监控。</summary> |
| `void RefreshInputDevices()` | 627 | summary>手动刷新输入设备列表。</summary> |
| `static bool CheckPermissions(string path, bool read = true, bool write = false, bool execute = false)` | 658 | summary> |
| `static bool SetPermissions(string path,` | 680 | summary> |
| `(int Width, int Height) GetX11ScreenResolution()` | 698 | summary>获取 X11 默认屏幕分辨率。</summary> |
| `bool PumpX11Events()` | 713 | summary>X11 消息泵。</summary> |
| `int PumpWaylandEvents()` | 725 | summary>Wayland 消息泵（dispatch pending events）。</summary> |
| `LinuxVulkanConfig GetVulkanConfig()` | 740 | summary> |
| `void Dispose()` | 789 |  |

#### `YamaEngine.Platform.LinuxVulkanConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Platform/LinuxAdapter.cs:817`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / Linux Vulkan 实例配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> RequiredLayers` | 820 | summary>必需的 Layer 列表。</summary> |
| `List<string> OptionalLayers` | 823 | summary>可选的 Layer 列表（运行时检测是否可用）。</summary> |
| `List<string> RequiredExtensions` | 826 | summary>必需的扩展列表。</summary> |
| `List<string> OptionalExtensions` | 829 | summary>可选的扩展列表。</summary> |

### 源文件 `YamaEngine/Platform/PlatformAbstractionLayer.cs`

该文件 912 行；下列 19 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.IO`

#### `YamaEngine.Platform.IPlatformWindow`

- 类别：`public interface`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:30`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / 平台窗口接口。所有平台必须实现此接口以提供统一的窗口操作 API。 / /summary>

#### `YamaEngine.Platform.IPlatformInput`

- 类别：`public interface`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:85`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / 平台输入接口。统一键盘/鼠标/手柄/触摸的输入 API。 / /summary>

#### `YamaEngine.Platform.IPlatformFileSystem`

- 类别：`public interface`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:131`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / 平台文件系统接口。抽象各平台的文件路径和访问差异。 / /summary>

#### `YamaEngine.Platform.IPlatformAudio`

- 类别：`public interface`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:167`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / 平台音频接口。抽象各平台的音频设备枚举。 / /summary>

#### `YamaEngine.Platform.IPlatform`

- 类别：`public interface`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:192`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / 综合平台接口。聚合窗口、输入、文件系统、音频四大子系统。 / 各平台适配器实现此接口，由 PlatformFactory 创建。

#### `YamaEngine.Platform.IPlatformCapabilities`

- 类别：`public interface`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:229`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / 平台能力接口。描述各平台的硬件/软件能力上限。 / /summary>

#### `YamaEngine.Platform.BasePlatformFileSystem`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:259`
- 继承/泛型尾缀：`: IPlatformFileSystem`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / 基础文件系统实现。提供跨平台默认路径逻辑， / 各平台可继承并覆盖特定路径。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `virtual string GetAppDataPath()` | 266 | inheritdoc/> |
| `virtual string GetTempPath()` | 273 | inheritdoc/> |
| `virtual string GetEngineDir()` | 280 | inheritdoc/> |
| `virtual string GetShaderDir()` | 287 | inheritdoc/> |
| `virtual string GetAssetsDir()` | 293 | inheritdoc/> |
| `virtual string GetConfigDir()` | 299 | inheritdoc/> |
| `virtual string GetLogDir()` | 305 | inheritdoc/> |
| `virtual bool IsPathAccessible(string path, bool requireWrite = false)` | 311 | inheritdoc/> |
| `virtual void EnsureDirectoryExists(string path)` | 328 | inheritdoc/> |
| `virtual string GetExecutableDir()` | 335 | inheritdoc/> |
| `abstract string BuildAppDataPath()` | 341 | summary>构建应用数据路径（由子类实现平台特定逻辑）。</summary> |

#### `YamaEngine.Platform.BasePlatformAudio`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:351`
- 继承/泛型尾缀：`: IPlatformAudio`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / 基础音频实现。各平台可继承并覆盖特定行为。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract int GetAudioDeviceCount()` | 357 | inheritdoc/> |
| `abstract string GetDefaultOutputDevice()` | 359 | inheritdoc/> |
| `abstract string GetAudioDeviceName(int index)` | 361 | inheritdoc/> |
| `virtual void Initialize()` | 364 | inheritdoc/> |
| `virtual int GetDefaultSampleRate()` | 370 | inheritdoc/> |
| `virtual int GetDefaultBufferSize()` | 373 | inheritdoc/> |
| `bool IsInitialized` | 376 | inheritdoc/> |
| `void Dispose()` | 379 | inheritdoc/> |

#### `YamaEngine.Platform.SDL2WindowAdapter`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:395`
- 继承/泛型尾缀：`: IPlatformWindow`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / SDL2 窗口适配器（实现 IPlatformWindow）。 / 包装 SDL2Window 类，提供统一接口。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SDL2WindowAdapter(SDL2Window window)` | 400 |  |
| `void Create(string title, int width, int height, bool fullScreen = false)` | 402 |  |
| `void Destroy()` | 408 |  |
| `(int Width, int Height) GetSize()` | 410 |  |
| `(int Width, int Height) GetDrawableSize()` | 412 |  |
| `void SetTitle(string title)` | 414 |  |
| `IntPtr GetHandle()` | 416 |  |
| `bool PumpEvents()` | 418 |  |
| `void ToggleFullScreen()` | 420 |  |
| `void SetSize(int width, int height)` | 422 |  |
| `bool IsOpen` | 424 |  |
| `bool IsFocused` | 425 |  |
| `float DpiScale` | 426 |  |
| `bool CreateVulkanSurface(IntPtr vulkanInstance, out ulong surface)` | 428 |  |
| `event EventHandler<WindowResizeEventArgs>? OnResize` | 434 |  |
| `event EventHandler? OnClose` | 439 |  |
| `event EventHandler? OnFocusGained` | 444 |  |
| `event EventHandler? OnFocusLost` | 449 |  |
| `void Dispose()` | 455 |  |

#### `YamaEngine.Platform.SDL2InputAdapter`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:467`
- 继承/泛型尾缀：`: IPlatformInput`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / SDL2 输入适配器（实现 IPlatformInput）。 / 包装 SDL2InputManager 类。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SDL2InputAdapter(SDL2InputManager input)` | 471 |  |
| `void Initialize()` | 473 |  |
| `void Update(float currentTime)` | 474 |  |
| `bool IsKeyDown(int scancode)` | 476 |  |
| `bool IsKeyPressed(int scancode)` | 477 |  |
| `bool IsKeyReleased(int scancode)` | 478 |  |
| `(int X, int Y) GetMousePosition()` | 480 |  |
| `(int DeltaX, int DeltaY) GetMouseDelta()` | 481 |  |
| `void SetRelativeMouseMode(bool enabled)` | 482 |  |
| `int GamepadCount` | 484 |  |
| `float GetGamepadAxis(int gamepadIndex, int axis)` | 485 |  |
| `bool GetGamepadButton(int gamepadIndex, int button)` | 486 |  |
| `bool GamepadRumble(int gp, ushort lf, ushort hf, uint ms)` | 487 |  |
| `int ActiveTouchCount` | 489 |  |
| `event EventHandler<TouchGestureEventArgs>? OnTouchGesture` | 491 |  |
| `void Dispose()` | 497 |  |

#### `YamaEngine.Platform.GenericPlatformFileSystem`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:504`
- 继承/泛型尾缀：`: BasePlatformFileSystem`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / 通用文件系统（实现 IPlatformFileSystem）。 / 使用标准 .NET API 提供跨平台文件路径。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GenericPlatformFileSystem(WindowPlatform platform)` | 508 |  |
| `override string BuildAppDataPath()` | 510 |  |

#### `YamaEngine.Platform.GenericPlatformAudio`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:539`
- 继承/泛型尾缀：`: BasePlatformAudio`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / 通用音频适配器（实现 IPlatformAudio）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override int GetAudioDeviceCount()` | 541 |  |
| `override string GetDefaultOutputDevice()` | 542 |  |
| `override string GetAudioDeviceName(int index)` | 543 |  |

#### `YamaEngine.Platform.DefaultPlatformCapabilities`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:553`
- 继承/泛型尾缀：`: IPlatformCapabilities`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / 默认平台能力。可在运行时根据实际 GPU 信息更新。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxTextureSize` | 555 |  |
| `int MaxTextureArrayLayers` | 556 |  |
| `bool SupportsComputeShaders` | 557 |  |
| `bool SupportsRayTracing` | 558 |  |
| `bool SupportsMeshShaders` | 559 |  |
| `bool SupportsVariableRateShading` | 560 |  |
| `int MaxAnisotropy` | 561 |  |
| `ulong DeviceMemoryBytes` | 562 |  |
| `int RecommendedQualityLevel` | 563 |  |

#### `YamaEngine.Platform.SDL2Platform`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:575`
- 继承/泛型尾缀：`: IPlatform`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / 基于 SDL2 的通用跨平台实现。 / 作为 Windows/Linux/macOS/Android 的默认平台方案。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SDL2Platform(WindowPlatform platformType)` | 585 |  |
| `WindowPlatform PlatformType` | 592 |  |
| `string PlatformDescription` | 593 |  |
| `IPlatformWindow Window` | 595 |  |
| `IPlatformInput Input` | 596 |  |
| `IPlatformFileSystem FileSystem` | 597 |  |
| `IPlatformAudio Audio` | 598 |  |
| `IPlatformCapabilities Capabilities` | 599 |  |
| `void Initialize(int windowWidth, int windowHeight, string title = "YamaEngine", bool fullScreen = false)` | 601 |  |
| `bool Tick()` | 619 |  |
| `void Dispose()` | 625 |  |

#### `YamaEngine.Platform.PlatformFactory`

- 类别：`public static class`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:644`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / 平台工厂。根据运行时检测的平台类型创建对应的 IPlatform 实例。 / 支持条件编译和运行时检测两种模式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static IPlatform Current` | 649 | summary>当前平台实例。</summary> |
| `static bool IsCreated` | 653 | summary>是否已创建平台实例。</summary> |
| `static IPlatform CreatePlatform(` | 664 | summary> |
| `static IPlatform CreatePlatform(` | 677 | summary> |
| `static void Destroy()` | 758 | summary>销毁当前平台实例。</summary> |

#### `YamaEngine.Platform.HarmonyOSPlatformAdapter`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:772`
- 继承/泛型尾缀：`: IPlatform`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / HarmonyOS 平台的 IPlatform 实现。使用 HarmonyOSAdapter。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WindowPlatform PlatformType` | 782 |  |
| `string PlatformDescription` | 783 |  |
| `IPlatformCapabilities Capabilities` | 784 |  |
| `IPlatformWindow Window` | 786 |  |
| `IPlatformInput Input` | 787 |  |
| `IPlatformFileSystem FileSystem` | 788 |  |
| `IPlatformAudio Audio` | 789 |  |
| `void Initialize(int windowWidth, int windowHeight, string title = "YamaEngine", bool fullScreen = false)` | 791 |  |
| `bool Tick()` | 807 |  |
| `void Dispose()` | 813 |  |

#### `YamaEngine.Platform.HarmonyOSWindowAdapter`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:826`
- 继承/泛型尾缀：`: IPlatformWindow`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Platform`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HarmonyOSWindowAdapter(HarmonyOSAdapter adapter)` | 831 |  |
| `void Create(string title, int width, int height, bool fullScreen = false)` | 833 |  |
| `void Destroy()` | 838 |  |
| `(int Width, int Height) GetSize()` | 839 |  |
| `(int Width, int Height) GetDrawableSize()` | 840 |  |
| `void SetTitle(string title)` | 841 |  |
| `IntPtr GetHandle()` | 842 |  |
| `bool PumpEvents()` | 843 |  |
| `void ToggleFullScreen()` | 844 |  |
| `void SetSize(int w, int h)` | 845 |  |
| `bool IsOpen` | 846 |  |
| `bool IsFocused` | 847 |  |
| `float DpiScale` | 848 |  |
| `bool CreateVulkanSurface(IntPtr vkInstance, out ulong surface)` | 849 |  |
| `event EventHandler<WindowResizeEventArgs>? OnResize` | 855 |  |
| `event EventHandler? OnClose` | 856 |  |
| `event EventHandler? OnFocusGained` | 857 |  |
| `event EventHandler? OnFocusLost` | 858 |  |
| `void Dispose()` | 860 |  |

#### `YamaEngine.Platform.HarmonyOSInputAdapter`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:863`
- 继承/泛型尾缀：`: IPlatformInput`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Platform`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HarmonyOSInputAdapter(HarmonyOSAdapter adapter)` | 867 |  |
| `void Initialize()` | 869 |  |
| `void Update(float currentTime)` | 870 |  |
| `bool IsKeyDown(int scancode)` | 872 |  |
| `bool IsKeyPressed(int scancode)` | 873 |  |
| `bool IsKeyReleased(int scancode)` | 874 |  |
| `(int X, int Y) GetMousePosition()` | 876 |  |
| `(int DeltaX, int DeltaY) GetMouseDelta()` | 877 |  |
| `void SetRelativeMouseMode(bool enabled)` | 878 |  |
| `int GamepadCount` | 880 |  |
| `float GetGamepadAxis(int gp, int axis)` | 881 |  |
| `bool GetGamepadButton(int gp, int btn)` | 882 |  |
| `bool GamepadRumble(int gp, ushort lf, ushort hf, uint ms)` | 883 |  |
| `int ActiveTouchCount` | 885 |  |
| `event EventHandler<TouchGestureEventArgs>? OnTouchGesture` | 886 |  |
| `void Dispose()` | 888 |  |

#### `YamaEngine.Platform.HarmonyOSFileSystemAdapter`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Platform/PlatformAbstractionLayer.cs:891`
- 继承/泛型尾缀：`: BasePlatformFileSystem`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Platform`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HarmonyOSFileSystemAdapter(HarmonyOSAdapter adapter)` | 895 |  |
| `override string BuildAppDataPath()` | 897 |  |
| `override string GetEngineDir()` | 902 |  |
| `override string GetTempPath()` | 907 |  |

### 源文件 `YamaEngine/Platform/PlatformClock.cs`

该文件 232 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Diagnostics`

#### `YamaEngine.Platform.PlatformClock`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Platform/PlatformClock.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / 高精度平台时钟。使用 Stopwatch.GetTimestamp() 提供纳秒级分辨率的计时， / 用于驱动引擎主循环的帧间隔计算。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DeltaTime` | 64 | summary>上一帧到当前帧的时间间隔（秒），已钳制在 [0, MaxDeltaTime] 范围内</summary> |
| `float TotalTime` | 67 | summary>引擎运行总时间（秒）</summary> |
| `long TotalFrames` | 70 | summary>总渲染帧数</summary> |
| `float FPS` | 73 | summary>当前实时帧率（每秒帧数）</summary> |
| `float SmoothedFPS` | 76 | summary>平滑后的帧率（用于 UI 显示）</summary> |
| `float FixedTimeStep` | 79 | summary>固定步长时间（秒），仅当 UseFixedTimeStep 为 true 时有效</summary> |
| `bool UseFixedTimeStep` | 86 | summary>是否启用固定步长模式（用于物理模拟）</summary> |
| `float Accumulator` | 93 | summary>固定步长累积器（秒）</summary> |
| `int MaxFixedStepsPerFrame` | 96 | summary>每帧最大固定步进次数（防止死循环）</summary> |
| `PlatformClock(float fixedTimeStep = 1f / 60f, bool useFixedTimeStep = false)` | 108 | param name="fixedTimeStep">固定步长时间（秒），默认 1/60</param> |
| `void Start()` | 123 | summary> |
| `float Tick()` | 141 | summary> |
| `int ConsumeFixedSteps()` | 193 | summary> |
| `void ResetAccumulator()` | 217 | summary> |
| `static long NowTimestamp` | 227 | summary>当前时间戳（Ticks，可通过 Stopwatch.Frequency 转换）</summary> |
| `static double TimestampToSecondsConstant` | 230 | summary>时间戳转秒的常量</summary> |

### 源文件 `YamaEngine/Platform/SDL2Window.cs`

该文件 1779 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Runtime.InteropServices`

#### `YamaEngine.Platform.WindowPlatform`

- 类别：`public enum`
- 声明位置：`YamaEngine/Platform/SDL2Window.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：176
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / 窗口平台枚举，描述引擎可运行的目标平台。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static WindowPlatform CurrentPlatform` | 59 | summary>当前运行平台（首次调用后缓存）。</summary> |
| `static bool IsMobile` | 108 | summary>是否为移动平台。</summary> |
| `static bool IsDesktop` | 110 | summary>是否为桌面平台。</summary> |
| `static bool IsEmbedded` | 112 | summary>是否为嵌入式/鸿蒙平台。</summary> |
| `static bool IsWeb` | 114 | summary>是否为 Web 平台。</summary> |
| `static void ResetCache()` | 117 | summary>重置缓存（用于测试或平台切换场景）。</summary> |
| `static extern int SDL_Init(uint flags)` | 145 |  |
| `static extern void SDL_Quit()` | 148 |  |
| `static extern void SDL_QuitSubSystem(uint flags)` | 151 |  |
| `static extern uint SDL_WasInit(uint flags)` | 154 |  |
| `static extern string SDL_GetError()` | 157 |  |
| `static extern IntPtr SDL_CreateWindow(` | 161 |  |
| `static extern void SDL_DestroyWindow(IntPtr window)` | 166 |  |
| `static extern void SDL_SetWindowTitle(IntPtr window,` | 169 |  |
| `static extern void SDL_GetWindowSize(IntPtr window, out int w, out int h)` | 173 |  |
| `static extern void SDL_SetWindowSize(IntPtr window, int w, int h)` | 176 |  |
| `static extern void SDL_SetWindowPosition(IntPtr window, int x, int y)` | 179 |  |
| `static extern void SDL_GetWindowPosition(IntPtr window, out int x, out int y)` | 182 |  |
| `static extern void SDL_GetWindowDrawableSize(IntPtr window, out int w, out int h)` | 185 |  |
| `static extern void SDL_ShowWindow(IntPtr window)` | 188 |  |
| `static extern void SDL_HideWindow(IntPtr window)` | 191 |  |
| `static extern int SDL_SetWindowFullscreen(IntPtr window, uint flags)` | 194 |  |
| `static extern uint SDL_GetWindowFlags(IntPtr window)` | 197 |  |
| `static extern IntPtr SDL_GetWindowSurface(IntPtr window)` | 200 |  |
| `static extern void SDL_MinimizeWindow(IntPtr window)` | 203 |  |
| `static extern void SDL_MaximizeWindow(IntPtr window)` | 206 |  |
| `static extern void SDL_RestoreWindow(IntPtr window)` | 209 |  |
| `static extern void SDL_SetWindowBordered(IntPtr window, int bordered)` | 212 |  |
| `static extern void SDL_SetWindowResizable(IntPtr window, int resizable)` | 215 |  |
| `static extern int SDL_GetWindowDisplayIndex(IntPtr window)` | 218 |  |
| `static extern int SDL_GetDisplayDPI(int displayIndex, out float ddpi, out float hdpi, out float vdpi)` | 221 |  |
| `static extern IntPtr SDL_Vulkan_CreateSurface(IntPtr window, IntPtr instance, out ulong surface)` | 225 |  |
| `static extern int SDL_Vulkan_GetDrawableSize(IntPtr window, out int w, out int h)` | 228 |  |
| `static extern int SDL_Vulkan_GetInstanceExtensions(IntPtr window, out uint count, [Out] IntPtr[] names)` | 231 |  |
| `static extern IntPtr SDL_GL_CreateContext(IntPtr window)` | 235 |  |
| `static extern int SDL_GL_MakeCurrent(IntPtr window, IntPtr context)` | 238 |  |
| `static extern void SDL_GL_DeleteContext(IntPtr context)` | 241 |  |
| `static extern int SDL_GL_SetAttribute(int attr, int value)` | 244 |  |
| `static extern int SDL_GL_GetAttribute(int attr, out int value)` | 247 |  |
| `static extern int SDL_GL_SetSwapInterval(int interval)` | 250 |  |
| `static extern int SDL_GL_SwapWindow(IntPtr window)` | 253 |  |
| `static extern int SDL_PollEvent(out SDLEvent e)` | 257 |  |
| `static extern int SDL_WaitEvent(out SDLEvent e)` | 260 |  |
| `static extern int SDL_WaitEventTimeout(out SDLEvent e, int timeoutMs)` | 263 |  |
| `static extern int SDL_PushEvent(ref SDLEvent e)` | 266 |  |
| `static extern byte* SDL_GetKeyboardState(out int numkeys)` | 270 |  |
| `static extern int SDL_GetMouseState(out int x, out int y)` | 273 |  |
| `static extern int SDL_GetRelativeMouseState(out int x, out int y)` | 276 |  |
| `static extern void SDL_SetRelativeMouseMode(int enabled)` | 279 |  |
| `static extern void SDL_WarpMouseInWindow(IntPtr window, int x, int y)` | 282 |  |
| `static extern int SDL_CaptureMouse(int enabled)` | 285 |  |
| `static extern short SDL_GetTouchFingerId(SDLTouchFinger* finger)` | 289 |  |
| `static extern float SDL_GetTouchFingerX(SDLTouchFinger* finger)` | 292 |  |
| `static extern float SDL_GetTouchFingerY(SDLTouchFinger* finger)` | 295 |  |
| `static extern float SDL_GetTouchFingerPressure(SDLTouchFinger* finger)` | 298 |  |
| `static extern int SDL_GetNumTouchDevices()` | 301 |  |
| `static extern int SDL_GetNumTouchFingers(long touchId)` | 304 |  |
| `static extern int SDL_InitSubSystem(uint flags)` | 308 |  |
| `static extern int SDL_NumJoysticks()` | 311 |  |
| `static extern int SDL_IsGameController(int joystickIndex)` | 314 |  |
| `static extern IntPtr SDL_GameControllerOpen(int joystickIndex)` | 317 |  |
| `static extern void SDL_GameControllerClose(IntPtr gamecontroller)` | 320 |  |
| `static extern string SDL_GameControllerName(IntPtr gamecontroller)` | 324 |  |
| `static extern int SDL_GameControllerGetAxis(IntPtr gamecontroller, int axis)` | 327 |  |
| `static extern byte SDL_GameControllerGetButton(IntPtr gamecontroller, int button)` | 330 |  |
| `static extern int SDL_GameControllerRumble(IntPtr gamecontroller, ushort lowFreqRumble, ushort highFreqRumble, uint durationMs)` | 333 |  |
| `static extern void SDL_GameControllerSetAxisDeadzone(IntPtr gamecontroller, short deadzone)` | 336 |  |
| `static extern int SDL_GameControllerAddMappingsFromFile(` | 339 |  |
| `static extern string SDL_GetPlatform()` | 344 |  |
| `static extern int SDL_GetNumVideoDisplays()` | 347 |  |
| `static extern int SDL_GetNumDisplayModes(int displayIndex)` | 350 |  |
| `static extern uint SDL_GetTicks()` | 354 |  |
| `static extern void SDL_Delay(uint ms)` | 357 |  |
| `static extern ulong SDL_GetPerformanceCounter()` | 360 |  |
| `static extern ulong SDL_GetPerformanceFrequency()` | 363 |  |
| `const uint INIT_VIDEO       = 0x00000020` | 366 |  |
| `const uint INIT_AUDIO       = 0x00000010` | 367 |  |
| `const uint INIT_GAMECONTROLLER = 0x00002000` | 368 |  |
| `const uint INIT_HAPTIC      = 0x00001000` | 369 |  |
| `const uint INIT_EVENTS      = 0x00000004` | 370 |  |
| `const uint INIT_JOYSTICK    = 0x00000200` | 371 |  |
| `const uint INIT_TIMER       = 0x00000001` | 372 |  |
| `const uint INIT_EVERYTHING  = 0x0000FFFF` | 373 |  |
| `const uint WINDOW_SHOWN              = 0x00000004` | 375 |  |
| `const uint WINDOW_HIDDEN             = 0x00000008` | 376 |  |
| `const uint WINDOW_BORDERLESS         = 0x00000001` | 377 |  |
| `const uint WINDOW_RESIZABLE          = 0x00000020` | 378 |  |
| `const uint WINDOW_MINIMIZED          = 0x00000040` | 379 |  |
| `const uint WINDOW_MAXIMIZED          = 0x00000080` | 380 |  |
| `const uint WINDOW_FULLSCREEN         = 0x00001000` | 381 |  |
| `const uint WINDOW_FULLSCREEN_DESKTOP = 0x00001000 \| 0x00001000` | 382 |  |
| `const uint WINDOW_OPENGL             = 0x00000002` | 383 |  |
| `const uint WINDOW_VULKAN             = 0x10000000` | 384 |  |
| `const uint WINDOW_ALLOW_HIGHDPI       = 0x00002000` | 385 |  |
| `const uint WINDOW_INPUT_FOCUS        = 0x00000200` | 386 |  |
| `const uint WINDOW_MOUSE_FOCUS        = 0x00000400` | 387 |  |
| `const uint WINDOW_FOREIGN            = 0x00000800` | 388 |  |
| `const int GL_CONTEXT_MAJOR_VERSION   = 0x0001` | 390 |  |
| `const int GL_CONTEXT_MINOR_VERSION   = 0x0002` | 391 |  |
| `const int GL_CONTEXT_PROFILE_MASK    = 0x0003` | 392 |  |
| `const int GL_CONTEXT_PROFILE_CORE    = 0x0001` | 393 |  |
| `const int GL_CONTEXT_PROFILE_ES      = 0x0004` | 394 |  |
| `const int FALSE = 0` | 396 |  |
| `const int TRUE  = 1` | 397 |  |
| `const uint QUIT                    = 0x100` | 400 |  |
| `const uint WINDOWEVENT              = 0x200` | 401 |  |
| `const uint KEYDOWN                  = 0x300` | 402 |  |
| `const uint KEYUP                    = 0x301` | 403 |  |
| `const uint TEXTINPUT                = 0x303` | 404 |  |
| `const uint MOUSEMOTION              = 0x400` | 405 |  |
| `const uint MOUSEBUTTONDOWN          = 0x401` | 406 |  |
| `const uint MOUSEBUTTONUP            = 0x402` | 407 |  |
| `const uint MOUSEWHEEL               = 0x403` | 408 |  |
| `const uint FINGERDOWN               = 0x700` | 409 |  |
| `const uint FINGERUP                 = 0x701` | 410 |  |
| `const uint FINGERMOTION             = 0x702` | 411 |  |
| `const uint CONTROLLERAXISMOTION      = 0x650` | 412 |  |
| `const uint CONTROLLERBUTTONDOWN      = 0x651` | 413 |  |
| `const uint CONTROLLERBUTTONUP        = 0x652` | 414 |  |
| `const uint CONTROLLERDEVICEADDED     = 0x660` | 415 |  |
| `const uint CONTROLLERDEVICEREMOVED   = 0x661` | 416 |  |
| `const uint DROPFILE                 = 0x1000` | 417 |  |
| `const byte WINDOWEVENT_SHOWN         = 1` | 420 |  |
| `const byte WINDOWEVENT_HIDDEN        = 2` | 421 |  |
| `const byte WINDOWEVENT_EXPOSED        = 3` | 422 |  |
| `const byte WINDOWEVENT_MOVED          = 4` | 423 |  |
| `const byte WINDOWEVENT_RESIZED        = 5` | 424 |  |
| `const byte WINDOWEVENT_SIZE_CHANGED   = 6` | 425 |  |
| `const byte WINDOWEVENT_MINIMIZED     = 7` | 426 |  |
| `const byte WINDOWEVENT_MAXIMIZED     = 8` | 427 |  |
| `const byte WINDOWEVENT_RESTORED      = 9` | 428 |  |
| `const byte WINDOWEVENT_ENTER          = 10` | 429 |  |
| `const byte WINDOWEVENT_LEAVE          = 11` | 430 |  |
| `const byte WINDOWEVENT_FOCUS_GAINED   = 12` | 431 |  |
| `const byte WINDOWEVENT_FOCUS_LOST     = 13` | 432 |  |
| `const byte WINDOWEVENT_CLOSE          = 14` | 433 |  |
| `const byte WINDOWEVENT_TAKE_FOCUS    = 15` | 434 |  |
| `const uint KMOD_NONE   = 0x0000` | 437 |  |
| `const uint KMOD_LSHIFT = 0x0001` | 438 |  |
| `const uint KMOD_RSHIFT = 0x0002` | 439 |  |
| `const uint KMOD_LCTRL  = 0x0040` | 440 |  |
| `const uint KMOD_RCTRL  = 0x0080` | 441 |  |
| `const uint KMOD_LALT   = 0x0100` | 442 |  |
| `const uint KMOD_RALT   = 0x0200` | 443 |  |
| `const uint KMOD_LGUI   = 0x0400` | 444 |  |
| `const uint KMOD_RGUI   = 0x0800` | 445 |  |
| `const int CONTROLLER_AXIS_LEFTX        = 0` | 448 |  |
| `const int CONTROLLER_AXIS_LEFTY        = 1` | 449 |  |
| `const int CONTROLLER_AXIS_RIGHTX       = 2` | 450 |  |
| `const int CONTROLLER_AXIS_RIGHTY       = 3` | 451 |  |
| `const int CONTROLLER_AXIS_TRIGGERLEFT  = 4` | 452 |  |
| `const int CONTROLLER_AXIS_TRIGGERRIGHT = 5` | 453 |  |
| `const int CONTROLLER_BUTTON_A             = 0` | 456 |  |
| `const int CONTROLLER_BUTTON_B             = 1` | 457 |  |
| `const int CONTROLLER_BUTTON_X             = 2` | 458 |  |
| `const int CONTROLLER_BUTTON_Y             = 3` | 459 |  |
| `const int CONTROLLER_BUTTON_BACK          = 4` | 460 |  |
| `const int CONTROLLER_BUTTON_GUIDE         = 5` | 461 |  |
| `const int CONTROLLER_BUTTON_START         = 6` | 462 |  |
| `const int CONTROLLER_BUTTON_LEFTSTICK     = 7` | 463 |  |
| `const int CONTROLLER_BUTTON_RIGHTSTICK    = 8` | 464 |  |
| `const int CONTROLLER_BUTTON_LEFTSHOULDER  = 9` | 465 |  |
| `const int CONTROLLER_BUTTON_RIGHTSHOULDER = 10` | 466 |  |
| `const int CONTROLLER_BUTTON_DPAD_UP       = 11` | 467 |  |
| `const int CONTROLLER_BUTTON_DPAD_DOWN     = 12` | 468 |  |
| `const int CONTROLLER_BUTTON_DPAD_LEFT     = 13` | 469 |  |
| `const int CONTROLLER_BUTTON_DPAD_RIGHT    = 14` | 470 |  |
| `const byte BUTTON_LEFT   = 1` | 473 |  |
| `const byte BUTTON_MIDDLE = 2` | 474 |  |
| `const byte BUTTON_RIGHT  = 3` | 475 |  |
| `const int WINDOWPOS_CENTERED = 0x2FFF0000` | 478 |  |
| `const int WINDOWPOS_UNDEFINED = 0x1FFF0000` | 479 |  |
| `const uint FULLSCREEN_OFF           = 0x00000000` | 482 |  |
| `const uint FULLSCREEN_WINDOWED       = 0x00000001` | 483 |  |
| `const uint FULLSCREEN_FULLSCREEN     = WINDOW_FULLSCREEN` | 484 |  |
| `const uint FULLSCREEN_FULLSCREEN_DESKTOP = 0x00001001` | 485 |  |

#### `YamaEngine.Platform.SDLEvent`

- 类别：`internal unsafe struct`
- 声明位置：`YamaEngine/Platform/SDL2Window.cs:493`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：112
- 命名空间：`YamaEngine.Platform`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Type` | 495 |  |
| `uint Timestamp` | 496 |  |
| `uint Type` | 503 |  |
| `uint Timestamp` | 504 |  |
| `uint WindowID` | 505 |  |
| `byte Event` | 506 |  |
| `byte Padding1, Padding2, Padding3` | 507 |  |
| `int Data1` | 508 |  |
| `int Data2` | 509 |  |
| `uint Type` | 515 |  |
| `uint Timestamp` | 516 |  |
| `uint WindowID` | 517 |  |
| `byte State` | 518 |  |
| `byte Repeat` | 519 |  |
| `byte Padding2, Padding3` | 520 |  |
| `uint KeyCode` | 521 |  |
| `uint Scancode` | 522 |  |
| `uint Mod` | 523 |  |
| `uint Type` | 529 |  |
| `uint Timestamp` | 530 |  |
| `uint WindowID` | 531 |  |
| `uint Which` | 532 |  |
| `uint State` | 533 |  |
| `int X` | 534 |  |
| `int Y` | 535 |  |
| `int RelX` | 536 |  |
| `int RelY` | 537 |  |
| `uint Type` | 543 |  |
| `uint Timestamp` | 544 |  |
| `uint WindowID` | 545 |  |
| `uint Which` | 546 |  |
| `byte Button` | 547 |  |
| `byte State` | 548 |  |
| `byte Clicks` | 549 |  |
| `byte Padding` | 550 |  |
| `int X` | 551 |  |
| `int Y` | 552 |  |
| `uint Type` | 558 |  |
| `uint Timestamp` | 559 |  |
| `uint WindowID` | 560 |  |
| `uint Which` | 561 |  |
| `int X` | 562 |  |
| `int Y` | 563 |  |
| `uint Direction` | 564 |  |
| `uint Type` | 570 |  |
| `uint Timestamp` | 571 |  |
| `long TouchID` | 572 |  |
| `long FingerID` | 573 |  |
| `float X` | 574 |  |
| `float Y` | 575 |  |
| `float DX` | 576 |  |
| `float DY` | 577 |  |
| `float Pressure` | 578 |  |
| `uint Type` | 584 |  |
| `uint Timestamp` | 585 |  |
| `int Which` | 586 |  |
| `byte Axis` | 587 |  |
| `byte Padding1, Padding2, Padding3` | 588 |  |
| `short Value` | 589 |  |
| `uint Type` | 595 |  |
| `uint Timestamp` | 596 |  |
| `int Which` | 597 |  |
| `byte Button` | 598 |  |
| `byte State` | 599 |  |
| `byte Padding1, Padding2` | 600 |  |
| `uint Type` | 606 |  |
| `uint Timestamp` | 607 |  |
| `int Which` | 608 |  |
| `uint Type` | 614 |  |
| `uint Timestamp` | 615 |  |
| `uint WindowID` | 616 |  |
| `fixed byte Text[32]` | 617 |  |
| `uint Type` | 623 |  |
| `uint Timestamp` | 624 |  |
| `uint WindowID` | 625 |  |
| `IntPtr File` | 626 |  |
| `long Id` | 632 |  |
| `float X` | 633 |  |
| `float Y` | 634 |  |
| `float Pressure` | 635 |  |
| `int Width` | 645 |  |
| `int Height` | 646 |  |
| `WindowResizeEventArgs(int w, int h)` | 648 |  |
| `uint KeyCode` | 654 |  |
| `uint Scancode` | 655 |  |
| `bool IsRepeat` | 656 |  |
| `bool IsDown` | 657 |  |
| `uint Modifiers` | 658 |  |
| `KeyEventArgs(uint keyCode, uint scancode, bool repeat, bool down, uint mod)` | 660 |  |
| `int X` | 669 |  |
| `int Y` | 670 |  |
| `int DeltaX` | 671 |  |
| `int DeltaY` | 672 |  |
| `MouseMoveEventArgs(int x, int y, int dx, int dy)` | 674 |  |
| `int X` | 680 |  |
| `int Y` | 681 |  |
| `byte Button` | 682 |  |
| `bool IsDown` | 683 |  |
| `byte Clicks` | 684 |  |
| `MouseButtonEventArgs(int x, int y, byte button, bool down, byte clicks)` | 686 |  |
| `int ScrollX` | 695 |  |
| `int ScrollY` | 696 |  |
| `MouseWheelEventArgs(int x, int y)` | 698 |  |
| `long FingerId` | 704 |  |
| `float X` | 705 |  |
| `float Y` | 706 |  |
| `float DX` | 707 |  |
| `float DY` | 708 |  |
| `float Pressure` | 709 |  |
| `TouchEventArgs(long fid, float x, float y, float dx, float dy, float pressure)` | 711 |  |
| `string FilePath` | 720 |  |
| `DropFileEventArgs(string path)` | 722 |  |

#### `YamaEngine.Platform.TouchGestureType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Platform/SDL2Window.cs:732`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：94
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / 触摸手势类型。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TouchGestureType Gesture` | 751 |  |
| `float X` | 752 |  |
| `float Y` | 753 |  |
| `float Distance` | 754 |  |
| `float Velocity` | 755 |  |
| `TouchGestureEventArgs(TouchGestureType g, float x, float y, float dist, float vel)` | 757 |  |
| `event EventHandler<TouchGestureEventArgs>? OnGesture` | 785 | summary>手势识别事件。</summary> |
| `void SetWindowSize(int w, int h)` | 788 | summary>更新窗口尺寸（用于坐标归一化）。</summary> |
| `void OnTouchEvent(TouchEventArgs e, float currentTime)` | 791 | summary>传入新的触摸事件。</summary> |
| `void Reset()` | 896 | summary>重置识别器状态。</summary> |
| `readonly long FingerId` | 906 |  |
| `readonly float StartX, StartY` | 907 |  |
| `float EndX, EndY` | 908 |  |
| `float CurrentX, CurrentY` | 909 |  |
| `readonly float StartTime` | 910 |  |
| `float DistanceTraveled` | 911 |  |
| `float MaxDistanceFromStart` | 912 |  |
| `bool HasPinchData` | 913 |  |
| `float PinchStartDistance` | 914 |  |
| `float PinchEndDistance` | 915 |  |
| `TouchFingerTracker(long id, float x, float y, float t)` | 917 |  |
| `void Update(float x, float y, float t)` | 925 |  |
| `void MarkPinch(float distance)` | 939 |  |
| `IntPtr Handle` | 964 |  |
| `string Name` | 965 |  |
| `short[] Axes` | 966 |  |
| `byte[] Buttons` | 967 |  |
| `float[] AxisDeadzone` | 968 |  |
| `GamepadState(IntPtr handle, string name, int axisCount)` | 970 |  |
| `event EventHandler<TouchGestureEventArgs>? OnTouchGesture` | 1000 | summary>手势识别事件。</summary> |
| `void Initialize()` | 1003 | summary>初始化输入子系统（手柄热插拔监听）。</summary> |
| `void SetWindowSize(int width, int height)` | 1034 | summary>设置窗口尺寸（由 SDL2Window 在窗口创建/大小变化时调用）。</summary> |
| `void Update(float currentTime)` | 1051 | summary>每帧更新输入状态。从 SDL2 事件队列中提取输入变化。</summary> |
| `void HandleTouchEvent(TouchEventArgs e)` | 1104 | summary>处理触摸事件（由 SDL2Window 的事件循环调用）。</summary> |
| `bool IsKeyDown(int scancode)` | 1124 | summary>获取指定键码的键盘状态。</summary> |
| `bool IsKeyPressed(int scancode)` | 1131 | summary>指定键是否在当前帧刚被按下。</summary> |
| `bool IsKeyReleased(int scancode)` | 1138 | summary>指定键是否在当前帧刚被释放。</summary> |
| `(int X, int Y) GetMousePosition()` | 1146 | summary>获取鼠标绝对坐标。</summary> |
| `(int DeltaX, int DeltaY) GetMouseDelta()` | 1149 | summary>获取鼠标相对移动量。</summary> |
| `int GamepadCount` | 1153 | summary>获取已连接手柄数量。</summary> |
| `string GetGamepadName(int index)` | 1156 | summary>获取指定手柄的名称。</summary> |
| `float GetGamepadAxis(int gamepadIndex, int axis)` | 1160 | summary>获取手柄轴值（已应用死区校准），返回归一化值 [-1, 1]。</summary> |
| `bool GetGamepadButton(int gamepadIndex, int button)` | 1168 | summary>获取手柄按钮状态。</summary> |
| `void SetGamepadAxisDeadzone(int gamepadIndex, int axis, float deadzone)` | 1176 | summary>设置手柄轴死区（0.0 ~ 1.0）。</summary> |
| `bool GamepadRumble(int gamepadIndex, ushort lowFreq, ushort highFreq, uint durationMs)` | 1184 | summary>手柄震动反馈。</summary> |
| `int ActiveTouchCount` | 1192 | summary>获取当前活动的触摸手指数量。</summary> |
| `void Dispose()` | 1208 |  |
| `IntPtr Handle` | 1265 | summary>SDL2 原生窗口句柄。</summary> |
| `IntPtr GLContext` | 1268 | summary>OpenGL 上下文句柄。</summary> |
| `int Width` | 1271 | summary>窗口宽度（逻辑像素）。</summary> |
| `int Height` | 1274 | summary>窗口高度（逻辑像素）。</summary> |
| `int DrawableWidth` | 1277 | summary>可绘制区域宽度（考虑高 DPI 缩放后的物理像素）。</summary> |
| `int DrawableHeight` | 1280 | summary>可绘制区域高度（考虑高 DPI 缩放后的物理像素）。</summary> |
| `bool IsOpen` | 1283 | summary>窗口是否打开。</summary> |
| `bool IsFullScreen` | 1286 | summary>是否全屏。</summary> |
| `bool IsFocused` | 1289 | summary>是否拥有焦点。</summary> |
| `float DpiScale` | 1292 | summary>DPI 缩放因子。</summary> |
| `string Title` | 1295 | summary>窗口标题。</summary> |
| `bool VSync` | 1307 | summary>垂直同步标志。</summary> |
| `SDL2InputManager Input` | 1319 | summary>输入管理器。</summary> |
| `event EventHandler<WindowResizeEventArgs>? OnResize` | 1324 |  |
| `event EventHandler? OnClose` | 1325 |  |
| `event EventHandler? OnFocusGained` | 1326 |  |
| `event EventHandler? OnFocusLost` | 1327 |  |
| `event EventHandler<KeyEventArgs>? OnKeyDown` | 1328 |  |
| `event EventHandler<KeyEventArgs>? OnKeyUp` | 1329 |  |
| `event EventHandler<MouseMoveEventArgs>? OnMouseMove` | 1330 |  |
| `event EventHandler<MouseButtonEventArgs>? OnMouseDown` | 1331 |  |
| `event EventHandler<MouseButtonEventArgs>? OnMouseUp` | 1332 |  |
| `event EventHandler<MouseWheelEventArgs>? OnMouseWheel` | 1333 |  |
| `event EventHandler<TouchEventArgs>? OnTouchDown` | 1334 |  |
| `event EventHandler<TouchEventArgs>? OnTouchUp` | 1335 |  |
| `event EventHandler<TouchEventArgs>? OnTouchMove` | 1336 |  |
| `event EventHandler<DropFileEventArgs>? OnDropFile` | 1337 |  |
| `SDL2Window() : this(DefaultWidth, DefaultHeight, "YamaEngine")` | 1344 | summary>创建 SDL2 跨平台窗口。</summary> |
| `SDL2Window(int width, int height, string title)` | 1347 | summary>创建 SDL2 跨平台窗口，指定尺寸和标题。</summary> |
| `void Create(bool useVulkan = false, bool fullScreen = false, bool highDpi = true)` | 1366 | summary> |
| `void Destroy()` | 1451 | summary>销毁窗口。</summary> |
| `bool CreateVulkanSurface(IntPtr vulkanInstance, out ulong surface)` | 1465 | summary>创建 Vulkan surface（需要 Vulkan 实例指针）。</summary> |
| `string[] GetVulkanInstanceExtensions()` | 1476 | summary>获取 Vulkan 所需的实例扩展列表。</summary> |
| `void ToggleFullScreen()` | 1500 | summary>切换全屏模式。</summary> |
| `void SetSize(int width, int height)` | 1511 | summary>设置窗口尺寸。</summary> |
| `void SetPosition(int x, int y)` | 1518 | summary>设置窗口位置。</summary> |
| `void Minimize()` | 1525 | summary>最小化窗口。</summary> |
| `void Maximize()` | 1532 | summary>最大化窗口。</summary> |
| `void Restore()` | 1539 | summary>恢复窗口。</summary> |
| `void Show()` | 1546 | summary>显示窗口。</summary> |
| `void Hide()` | 1553 | summary>隐藏窗口。</summary> |
| `void SetBordered(bool bordered)` | 1560 | summary>设置是否显示窗口边框。</summary> |
| `void SwapBuffers()` | 1567 | summary>交换缓冲区（OpenGL 模式）。</summary> |
| `bool PumpEvents()` | 1581 | summary> |
| `static IReadOnlyList<SDL2Window> GetAllWindows()` | 1742 | summary>获取所有活跃窗口。</summary> |
| `static void CloseAllWindows()` | 1745 | summary>关闭所有窗口。</summary> |
| `void Dispose()` | 1756 |  |

### 源文件 `YamaEngine/Platform/Win32Window.cs`

该文件 535 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Runtime.InteropServices`

#### `YamaEngine.Platform.Win32Window`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Platform/Win32Window.cs:28`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：40
- 命名空间：`YamaEngine.Platform`
- 源码注释摘要：summary> / Win32 原生窗口。通过 P/Invoke 直接调用 user32 / kernel32 创建窗口， / 不依赖 WinUI、SDL 或任何第三方窗口框架。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IntPtr Handle` | 94 | summary>原生 Win32 窗口句柄 (HWND)</summary> |
| `int Width` | 97 | summary>窗口客户区宽度</summary> |
| `int Height` | 100 | summary>窗口客户区高度</summary> |
| `bool IsOpen` | 103 | summary>窗口是否仍然打开</summary> |
| `string Title` | 106 | summary>窗口标题</summary> |
| `bool VSync` | 118 | summary>垂直同步标志</summary> |
| `event Action<int, int>? OnResize` | 129 | summary>窗口大小改变时触发 (width, height)</summary> |
| `event Func<bool>? OnClose` | 132 | summary>窗口即将关闭时触发（返回 true 阻止关闭，返回 false 允许关闭）</summary> |
| `event Action<int>? OnKeyDown` | 135 | summary>按键按下</summary> |
| `event Action<int>? OnKeyUp` | 138 | summary>按键释放</summary> |
| `event Action<int, int>? OnMouseMove` | 141 | summary>鼠标移动 (x, y)</summary> |
| `event Action<int>? OnMouseDown` | 144 | summary>鼠标按下 (button)</summary> |
| `event Action<int>? OnMouseUp` | 147 | summary>鼠标释放 (button)</summary> |
| `event Action<int>? OnMouseWheel` | 150 | summary>鼠标滚轮 (delta)</summary> |
| `Win32Window(string title = "YamaEngine", int width = 1280, int height = 720)` | 156 |  |
| `void Create()` | 172 | summary> |
| `bool PumpMessages()` | 235 | summary> |
| `void Dispose()` | 393 |  |
| `uint cbSize` | 417 |  |
| `uint style` | 418 |  |
| `WNDPROC lpfnWndProc` | 419 |  |
| `int cbClsExtra` | 420 |  |
| `int cbWndExtra` | 421 |  |
| `IntPtr hInstance` | 422 |  |
| `IntPtr hIcon` | 423 |  |
| `IntPtr hCursor` | 424 |  |
| `IntPtr hbrBackground` | 425 |  |
| `IntPtr hIconSm` | 428 |  |
| `IntPtr hwnd` | 434 |  |
| `uint message` | 435 |  |
| `IntPtr wParam` | 436 |  |
| `IntPtr lParam` | 437 |  |
| `uint time` | 438 |  |
| `POINT pt` | 439 |  |
| `int x` | 445 |  |
| `int y` | 446 |  |
| `int left` | 452 |  |
| `int top` | 453 |  |
| `int right` | 454 |  |
| `int bottom` | 455 |  |

