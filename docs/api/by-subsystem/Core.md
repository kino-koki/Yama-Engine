# API 参考 · Core

> 源码目录 `Core` 下 24 个 C# 文件、185 个类型声明、1391 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 24 |
| 类型声明 | 185 |
| 公开/受保护成员 | 1391 |
| 带 XML/行注释的类型 | 79 |
| 源码行数（含注释与空行） | 11402 |
| 涉及命名空间 | 3 |

---

## 本组命名空间

- `YamaEngine.Core` — 181 个类型
- `YamaEngine` — 2 个类型
- `System.Numerics` — 2 个类型

## 类型与成员

### 源文件 `YamaEngine/Core/AssetHandle.cs`

该文件 120 行；下列 3 个类型声明。
文件级 using（1）：`System.Collections.Concurrent`

#### `YamaEngine.Core.AssetHandle`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Core/AssetHandle.cs:10`
- 继承/泛型尾缀：`: IEquatable<AssetHandle>`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / Strongly-typed asset handle using GUID-based reference. / Enables asset referencing without direct object references,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly AssetHandle Zero = new(Guid.Empty, string.Empty)` | 13 | summary>Zero handle (null reference).</summary> |
| `Guid Guid` | 16 | summary>Globally unique identifier for the asset.</summary> |
| `string TypeName` | 19 | summary>Asset type identifier (e.g. "Texture2D", "StaticMesh", "Material").</summary> |
| `string? DebugName` | 22 | summary>Human-readable asset name (for debugging, not serialized).</summary> |
| `bool IsValid` | 25 | summary>Whether this handle points to a valid asset.</summary> |
| `AssetHandle(Guid guid, string typeName, string? debugName = null)` | 27 |  |
| `static AssetHandle Parse(string guidStr, string typeName, string? debugName = null)` | 35 | summary>Create from a string representation.</summary> |
| `override string ToString()` | 43 | summary>Serialize to a compact string.</summary> |
| `bool Equals(AssetHandle other)` | 45 |  |
| `override bool Equals(object? obj)` | 46 |  |
| `override int GetHashCode()` | 47 |  |
| `static bool operator ==(AssetHandle left, AssetHandle right)` | 48 |  |
| `static bool operator !=(AssetHandle left, AssetHandle right)` | 49 |  |
| `static AssetHandle New(string typeName, string? debugName = null)` | 52 | summary>Create a handle for a new asset.</summary> |

#### `YamaEngine.Core.AssetHandleRegistry`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/AssetHandle.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / Central registry for asset handles. Maps GUIDs to runtime objects. / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Register(AssetHandle handle, object obj)` | 63 |  |
| `static void Unregister(AssetHandle handle)` | 68 |  |
| `static T? Resolve<T>(AssetHandle handle) where T : class` | 73 |  |
| `static bool IsLoaded(AssetHandle handle)` | 81 |  |
| `static void Clear()` | 86 |  |

#### `YamaEngine.Core.SoftAssetPtr`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/AssetHandle.cs:93`
- 继承/泛型尾缀：`<T> where T : class`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / Soft reference to an asset that can be used in serialization. / Loads the asset on demand when dereferenced.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AssetHandle Handle` | 98 |  |
| `bool IsLoaded` | 99 |  |
| `T? Get()` | 100 |  |
| `SoftAssetPtr(AssetHandle handle)` | 107 |  |
| `SoftAssetPtr()` | 108 |  |
| `void SetHandle(AssetHandle handle)` | 110 |  |
| `static implicit operator T?(SoftAssetPtr<T> ptr)` | 119 |  |

### 源文件 `YamaEngine/Core/CheatManager.cs`

该文件 243 行；下列 3 个类型声明。
文件级 using（2）：`System.Collections.Concurrent`, `System.Text.RegularExpressions`

#### `YamaEngine.Core.CheatManager`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/CheatManager.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / Developer cheat/console command system. / Enables runtime command execution for debugging and testing.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static IReadOnlyCollection<CheatCommand> AllCommands` | 18 | summary>All registered cheat commands.</summary> |
| `static IReadOnlyList<string> History` | 21 | summary>Command execution history.</summary> |
| `static event Action<string, bool, string>? OnCommandExecuted` | 24 | summary>Fired when a command is executed (success or failure).</summary> |
| `static CheatCommand Register(string name, string description, Func<string[], string> handler,` | 29 | summary>Register a cheat command.</summary> |
| `static CheatCommand RegisterSimple(string name, string description, Func<string> handler, bool hidden = false)` | 45 | summary>Register a cheat with no arguments.</summary> |
| `static bool Unregister(string name)` | 55 | summary>Unregister a command.</summary> |
| `static bool IsRegistered(string name)` | 58 | summary>Check if a command is registered.</summary> |
| `static string Execute(string input)` | 65 | summary>Execute a command string (e.g. "god", "spawn BP_Enemy 3").</summary> |
| `static string Execute(string name, string[] args)` | 104 | summary>Execute a command split into name and args.</summary> |
| `static CheatCommand[] Autocomplete(string prefix)` | 110 | summary>Find commands matching a prefix (for autocomplete).</summary> |
| `static string GetHelp(string name)` | 121 | summary>Get help text for a specific command.</summary> |
| `static string GetFullHelp()` | 131 | summary>Get full help text listing all commands.</summary> |

#### `YamaEngine.Core.CheatCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/CheatManager.cs:222`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>A registered cheat command.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 224 |  |
| `string Description` | 225 |  |
| `string Usage` | 226 |  |
| `Func<string[], string>? Handler` | 227 |  |
| `bool Hidden` | 228 |  |
| `string? Category` | 229 |  |

#### `YamaEngine.Core.CheatCommandAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/CheatManager.cs:234`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 236 |  |
| `string Description` | 237 |  |
| `CheatCommandAttribute(string name, string description)` | 238 |  |

### 源文件 `YamaEngine/Core/CoroutineSystem.cs`

该文件 430 行；下列 10 个类型声明。
文件级 using（6）：`System`, `System.Collections`, `System.Collections.Generic`, `System.Runtime.CompilerServices`, `System.Threading`, `YamaEngine.GameFramework`

#### `YamaEngine.Core.YieldInstruction`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Core/CoroutineSystem.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.WaitForSeconds`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/CoroutineSystem.cs:28`
- 继承/泛型尾缀：`: YieldInstruction`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>等待指定秒数（受时间缩放影响）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WaitForSeconds(float seconds)` | 33 |  |

#### `YamaEngine.Core.WaitForFrames`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/CoroutineSystem.cs:45`
- 继承/泛型尾缀：`: YieldInstruction`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>等待指定帧数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WaitForFrames(int frames)` | 50 |  |

#### `YamaEngine.Core.WaitUntil`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/CoroutineSystem.cs:60`
- 继承/泛型尾缀：`: YieldInstruction`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>等待条件表达式为真。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WaitUntil(Func<bool> condition)` | 63 |  |

#### `YamaEngine.Core.WaitAll`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/CoroutineSystem.cs:68`
- 继承/泛型尾缀：`: YieldInstruction`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>等待所有子指令完成。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WaitAll(params YieldInstruction[] instructions)` | 71 |  |

#### `YamaEngine.Core.WaitAny`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/CoroutineSystem.cs:81`
- 继承/泛型尾缀：`: YieldInstruction`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>等待任意一个子指令完成。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WaitAny(params YieldInstruction[] instructions)` | 84 |  |

#### `YamaEngine.Core.WaitForFixedUpdate`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/CoroutineSystem.cs:94`
- 继承/泛型尾缀：`: YieldInstruction`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>等待下一帧的固定步进更新。</summary>

#### `YamaEngine.Core.WaitForSignal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/CoroutineSystem.cs:107`
- 继承/泛型尾缀：`: YieldInstruction`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>等待节点信号触发。对应 Godot 的 yield return signal。</summary>

#### `YamaEngine.Core.CoroutineHandle`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/CoroutineSystem.cs:136`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsRunning` | 154 | summary>协程是否仍在运行。</summary> |
| `bool IsCompleted` | 157 | summary>协程是否已完成。</summary> |
| `bool HasError` | 160 | summary>协程是否被异常终止。</summary> |
| `string? ErrorMessage` | 163 | summary>协程错误信息。</summary> |
| `void Stop()` | 166 | summary>主动停止此协程。</summary> |
| `void Pause()` | 178 | summary>暂停协程。</summary> |
| `void Resume()` | 181 | summary>恢复协程。</summary> |

#### `YamaEngine.Core.CoroutineSystem`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/CoroutineSystem.cs:200`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 引擎协程系统。提供类似 Unity Coroutine 的异步流程控制。 / 用法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int ActiveCoroutineCount` | 208 |  |
| `static CoroutineHandle StartCoroutine(IEnumerator enumerator, string? name = null)` | 212 | summary>启动一个协程。</summary> |
| `static CoroutineHandle StartCoroutine(IEnumerable enumerable, string? name = null)` | 232 | summary>启动一个协程（IEnumerable 重载，更方便使用 yield）。</summary> |
| `static void StopCoroutine(CoroutineHandle handle)` | 248 | summary>停止指定协程。</summary> |
| `static void StopAllCoroutines()` | 258 | summary>停止所有协程。</summary> |
| `static void Update()` | 276 | summary>在每帧更新中调用，推动协程执行。</summary> |
| `static IEnumerator WaitForEvent<T>(float timeout = 0) where T : EngineEvent` | 399 | summary>创建等待事件的协程。</summary> |
| `static string GetReport()` | 417 |  |

### 源文件 `YamaEngine/Core/EngineBootstrap.cs`

该文件 849 行；下列 21 个类型声明。
文件级 using（24）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Numerics`, `System.Runtime.CompilerServices`, `YamaEngine.AI`, `YamaEngine.Animation`, `YamaEngine.Assets`, `YamaEngine.Audio`, `YamaEngine.Build`, `YamaEngine.Core`, `YamaEngine.ECS`, `YamaEngine.Editor`, `YamaEngine.Input`, `YamaEngine.Materials`, `YamaEngine.Networking`, `YamaEngine.Particles`, `YamaEngine.Physics`, `YamaEngine.RHI`, `YamaEngine.Rendering`

#### `YamaEngine.Core.EngineBootstrap`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:33`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：36
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / yama引擎启动器 —— 统一初始化和驱动所有引擎子系统。 / 这是整个引擎的入口点，负责按正确顺序初始化所有系统、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static EngineBootstrap Instance` | 40 |  |
| `RHIDevice RHI` | 47 | summary>RHI 设备（D3D12 或 Vulkan）</summary> |
| `RHICommandQueue GraphicsQueue` | 50 | summary>命令队列（图形）</summary> |
| `RHISwapChain? SwapChain` | 53 | summary>交换链</summary> |
| `RHIFence FrameFence` | 56 | summary>帧同步 Fence</summary> |
| `EntityComponentSystem ECS` | 59 | summary>ECS 世界</summary> |
| `dynamic Renderer` | 62 | summary>渲染器（前向或延迟）</summary> |
| `PhysicsWorldReal Physics` | 65 | summary>物理世界（基于 PhysicsWorldReal 纯 C# 实现）</summary> |
| `AnimationSystem Animation` | 68 | summary>动画系统</summary> |
| `ScriptEngine Scripts` | 71 | summary>脚本引擎</summary> |
| `AssetDatabase Assets` | 74 | summary>资源数据库</summary> |
| `AdvancedAudioEngine Audio` | 77 | summary>音频引擎</summary> |
| `GPUParticleSystem Particles` | 80 | summary>GPU 粒子系统</summary> |
| `WorldStreamingSystem WorldStreaming` | 83 | summary>世界流式加载</summary> |
| `NavigationSystem Navigation` | 86 | summary>导航系统</summary> |
| `MaterialEditorSystem MaterialSystem` | 89 | summary>材质系统</summary> |
| `UmgRoot? UI` | 92 | summary>UI 根</summary> |
| `NetworkReplicationSystem? Network` | 95 | summary>网络复制</summary> |
| `InputSystem Input` | 98 | summary>输入系统</summary> |
| `MicroClusterVirtualGeometry? MicroCluster` | 123 |  |
| `ProbeFieldGlobalIllumination? ProbeField` | 124 |  |
| `TemporalSuperResolution? TSR` | 125 |  |
| `PathTracer? PathTracer` | 126 |  |
| `PostProcessingStack? PostProcess` | 127 |  |
| `ShadowSystem? Shadows` | 128 |  |
| `EngineConfig Config` | 134 |  |
| `bool IsRunning` | 137 | summary>是否运行中</summary> |
| `bool IsPaused` | 140 | summary>是否暂停（编辑器 Play 模式暂停）</summary> |
| `bool IsEditorMode` | 143 | summary>是否为编辑器模式</summary> |
| `EngineStats Stats` | 149 |  |
| `void Initialize(EngineConfig? config = null)` | 164 | summary> |
| `void Tick()` | 328 | summary> |
| `RenderCamera? ActiveCamera` | 487 |  |
| `void OnResize(int width, int height)` | 497 |  |
| `void Shutdown()` | 520 |  |
| `void Dispose()` | 561 |  |

#### `YamaEngine.Core.EngineConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:568`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBackendType Backend = RHIBackendType.Auto` | 571 |  |
| `bool EnableDebugLayer = true` | 572 |  |
| `bool EnableGPUValidation = false` | 573 |  |
| `int WindowWidth = 1920` | 574 |  |
| `int WindowHeight = 1080` | 575 |  |
| `bool VSync = true` | 576 |  |
| `IntPtr OutputWindow = IntPtr.Zero` | 577 |  |
| `RendererType RendererType = RendererType.Deferred` | 578 |  |
| `bool EnableMicroCluster = true` | 581 |  |
| `bool EnableProbeField = true` | 582 |  |
| `bool EnablePathTracing = false` | 583 |  |
| `MicroClusterConfig MicroClusterConfig = new()` | 584 |  |
| `ProbeFieldConfig ProbeFieldConfig = new()` | 585 |  |
| `TSRConfig TSRConfig = new()` | 586 |  |
| `PathTracerConfig PathTracerConfig = new()` | 587 |  |
| `PostProcessingConfig PostProcessConfig = new()` | 588 |  |
| `ShadowConfig ShadowConfig = new()` | 589 |  |
| `string AssetRootPath = "Assets/"` | 592 |  |
| `string ScriptSourcePath = "Scripts/"` | 593 |  |
| `Vector3 Gravity = new(0, -9.81f, 0)` | 596 |  |
| `int MaxParticles = 1_000_000` | 599 |  |
| `AudioConfig AudioConfig = new()` | 602 |  |
| `float MasterVolume = 1.0f` | 603 |  |
| `WorldStreamingConfig WorldStreamingConfig = new()` | 606 |  |
| `NavMeshConfig NavMeshConfig = new()` | 607 |  |
| `bool EnableNetworking = false` | 610 |  |
| `NetworkConfig NetworkConfig = new()` | 611 |  |

#### `YamaEngine.Core.RendererType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:614`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.MicroClusterConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:620`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ClusterSize = 128` | 622 |  |
| `int MaxClusterGroups = 1_000_000` | 623 |  |
| `int MaxVisibleClusters = 65536` | 624 |  |
| `bool EnableSoftwareRasterization = true` | 625 |  |
| `bool EnableHardwareRasterization = true` | 626 |  |
| `float TargetTriangleDensity = 4.0f; // 每像素目标三角形数` | 627 |  |

#### `YamaEngine.Core.ProbeFieldConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:630`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool EnableHardwareRayTracing = true` | 632 |  |
| `bool EnableSurfaceCache = true` | 633 |  |
| `bool EnableDDGI = true` | 634 |  |
| `int SurfaceCacheResolution = 512` | 635 |  |
| `int DDGIGridSize = 32` | 636 |  |
| `int MaxBounces = 2` | 637 |  |
| `float IndirectLightingScale = 1.0f` | 638 |  |

#### `YamaEngine.Core.TSRConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:641`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TSRMode Mode = TSRMode.TSR` | 643 |  |
| `float RenderScale = 0.66f; // 渲染分辨率缩放` | 644 |  |
| `bool EnableSharpening = true` | 645 |  |
| `float SharpeningAmount = 0.3f` | 646 |  |

#### `YamaEngine.Core.TSRMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:649`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.PathTracerConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:651`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxBounces = 8` | 653 |  |
| `int SamplesPerPixel = 1` | 654 |  |
| `bool EnableDenoiser = true` | 655 |  |
| `bool EnableReSTIR = true` | 656 |  |
| `int AccumulationFrames = 256` | 657 |  |

#### `YamaEngine.Core.PostProcessingConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:660`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool EnableBloom = true` | 662 |  |
| `bool EnableDoF = false` | 663 |  |
| `bool EnableMotionBlur = true` | 664 |  |
| `bool EnableChromaticAberration = false` | 665 |  |
| `bool EnableVignette = true` | 666 |  |
| `bool EnableFilmGrain = false` | 667 |  |
| `bool EnableAutoExposure = true` | 668 |  |
| `TonemapOperator TonemapOperator = TonemapOperator.ACES` | 669 |  |
| `float ExposureCompensation = 0.0f` | 670 |  |

#### `YamaEngine.Core.ShadowConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:673`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CascadeCount = 4` | 675 |  |
| `int ShadowMapResolution = 2048` | 676 |  |
| `ShadowFilterMode FilterMode = ShadowFilterMode.PCF_5x5` | 677 |  |
| `float ShadowDistance = 200.0f` | 678 |  |
| `bool EnableVSM = false` | 679 |  |

#### `YamaEngine.Core.PhysicsConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:686`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Gravity = new(0, -9.81f, 0)` | 688 |  |
| `int MaxBodies = 65536` | 689 |  |
| `int MaxContacts = 32768` | 690 |  |
| `int BroadPhaseLayerCount = 12` | 691 |  |
| `int ObjectLayerCount = 4096` | 692 |  |

#### `YamaEngine.Core.WorldStreamingConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:695`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridCellSize = 256` | 697 |  |
| `float NearLoadRadius = 500.0f` | 698 |  |
| `float FarLoadRadius = 2000.0f` | 699 |  |
| `long MemoryBudgetMB = 4096` | 700 |  |
| `int MaxConcurrentLoads = 4` | 701 |  |

#### `YamaEngine.Core.NavMeshConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:704`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CellSize = 0.3f` | 706 |  |
| `float CellHeight = 0.2f` | 707 |  |
| `float AgentRadius = 0.5f` | 708 |  |
| `float AgentHeight = 2.0f` | 709 |  |
| `float AgentMaxSlope = 45.0f` | 710 |  |
| `float AgentMaxClimb = 0.9f` | 711 |  |
| `float RegionMinSize = 8.0f` | 712 |  |

#### `YamaEngine.Core.AudioConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:715`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SampleRate = 48000` | 717 |  |
| `int Channels = 2` | 718 |  |
| `int BufferSize = 1024` | 719 |  |
| `bool EnableHRTF = true` | 720 |  |
| `bool EnableReverb = true` | 721 |  |

#### `YamaEngine.Core.NetworkConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:724`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Port = 7777` | 726 |  |
| `int MaxConnections = 64` | 727 |  |
| `float TickRate = 60.0f` | 728 |  |
| `bool IsServer = false` | 729 |  |
| `string ServerAddress = "127.0.0.1"` | 730 |  |

#### `YamaEngine.Core.RenderContext`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:737`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHICommandList CommandList = null!` | 739 |  |
| `RHIDevice Device = null!` | 740 |  |
| `EntityComponentSystem ECS = null!` | 741 |  |
| `RenderCamera? Camera` | 742 |  |
| `RHIViewport Viewport` | 743 |  |
| `float DeltaTime` | 744 |  |
| `ulong FrameCount` | 745 |  |

#### `YamaEngine.Core.RenderCamera`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:752`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 754 |  |
| `Quaternion Rotation = Quaternion.Identity` | 755 |  |
| `float Fov = 60.0f` | 756 |  |
| `float NearPlane = 0.1f` | 757 |  |
| `float FarPlane = 5000.0f` | 758 |  |
| `float AspectRatio = 16.0f / 9.0f` | 759 |  |
| `Matrix4x4 ViewMatrix` | 761 |  |
| `Matrix4x4 ProjectionMatrix` | 765 |  |
| `Matrix4x4 ViewProjectionMatrix` | 769 |  |
| `Vector3 Forward` | 771 |  |
| `Vector3 Right` | 772 |  |
| `Vector3 Up` | 773 |  |

#### `YamaEngine.Core.IRenderer`

- 类别：`public interface`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:780`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.RendererConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:787`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width = 1920` | 789 |  |
| `int Height = 1080` | 790 |  |
| `MicroClusterVirtualGeometry? MicroCluster` | 791 |  |
| `ProbeFieldGlobalIllumination? ProbeField` | 792 |  |
| `TemporalSuperResolution? TSR` | 793 |  |
| `PathTracer? PathTracer` | 794 |  |
| `PostProcessingStack? PostProcess` | 795 |  |
| `ShadowSystem? Shadows` | 796 |  |

#### `YamaEngine.Core.EngineStats`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:803`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FrameTime` | 805 |  |
| `float FPS` | 806 |  |
| `ulong FrameCount` | 807 |  |
| `void BeginPhase(string name)` | 812 |  |
| `void EndPhase(string name)` | 817 |  |
| `IReadOnlyDictionary<string, PhaseStat> Phases` | 834 |  |
| `void Update()` | 836 |  |

#### `YamaEngine.Core.PhaseStat`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineBootstrap.cs:842`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double LastMs` | 844 |  |
| `double AvgMs` | 845 |  |
| `double TotalMs` | 846 |  |
| `long Count` | 847 |  |

### 源文件 `YamaEngine/Core/EngineCore.cs`

该文件 215 行；下列 5 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Core.EngineTime`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineCore.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DeltaTime` | 9 |  |
| `float UnscaledDeltaTime` | 10 |  |
| `float FixedDeltaTime = 1f / 60f` | 11 |  |
| `float TimeScale = 1f` | 12 |  |
| `float TotalTime` | 13 |  |
| `float RealTotalTime` | 14 |  |
| `int FrameCount` | 15 |  |
| `float SmoothFrameRate = 60f` | 16 |  |
| `void Update(float dt)` | 20 |  |
| `void Reset()` | 39 |  |

#### `YamaEngine.Core.EnginePerformance`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineCore.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float UpdateTime` | 50 |  |
| `float RenderTime` | 51 |  |
| `float PhysicsTime` | 52 |  |
| `float AudioTime` | 53 |  |
| `float ParticleTime` | 54 |  |
| `float ScriptTime` | 55 |  |
| `float NetworkTime` | 56 |  |
| `float WorldStreamingGridTime` | 57 |  |
| `float CPUTime` | 58 |  |
| `float GPUAvailableMemoryMB = 8192f` | 59 |  |
| `float GPUUsedMemoryMB = 2340f` | 60 |  |
| `long ManagedMemoryKB` | 61 |  |
| `long TotalProcessMemoryKB` | 62 |  |
| `int DrawCalls` | 63 |  |
| `int TriangleCount` | 64 |  |
| `int VertexCount` | 65 |  |
| `int TextureCount` | 66 |  |
| `int MaterialCount` | 67 |  |
| `void Reset()` | 69 |  |

#### `YamaEngine.Core.EngineScene`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineCore.cs:85`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Untitled"` | 87 |  |
| `string Path = ""` | 88 |  |
| `readonly List<SceneObject> Objects = new()` | 89 |  |
| `Vector3 AmbientColor = new(0.2f, 0.2f, 0.25f)` | 90 |  |
| `Vector3 SkyColor = new(0.53f, 0.81f, 0.92f)` | 91 |  |
| `float FogDistance = 500f` | 92 |  |
| `float FogDensity = 0.01f` | 93 |  |
| `Vector3 FogColor = new(0.7f, 0.75f, 0.8f)` | 94 |  |
| `float GravityStrength = 9.81f` | 95 |  |
| `bool IsDirty` | 96 |  |
| `bool IsActive = true` | 97 |  |
| `void AddObject(SceneObject obj)` | 99 |  |
| `bool RemoveObject(Guid id)` | 105 |  |
| `SceneObject? FindObject(Guid id)` | 119 |  |
| `void Clear()` | 126 |  |

#### `YamaEngine.Core.SceneObject`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineCore.cs:133`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id = Guid.NewGuid()` | 135 |  |
| `string Name = "New Entity"` | 136 |  |
| `string Type = "Empty"` | 137 |  |
| `Vector3 Position` | 138 |  |
| `Quaternion Rotation = Quaternion.Identity` | 139 |  |
| `Vector3 Scale = new(1, 1, 1)` | 140 |  |
| `bool IsVisible = true` | 141 |  |
| `bool IsSelected` | 142 |  |
| `readonly Dictionary<string, object> Properties = new()` | 143 |  |
| `readonly List<SceneObject> Children = new()` | 144 |  |
| `Guid ParentId` | 145 |  |
| `int Layer` | 146 |  |
| `uint LayerMask = 0xFFFFFFFF` | 147 |  |
| `bool IsStatic` | 148 |  |
| `Guid MeshAssetId` | 149 |  |
| `Guid MaterialId` | 150 |  |
| `Vector3 BoundsCenter` | 151 |  |
| `Vector3 BoundsSize = new(1, 1, 1)` | 152 |  |
| `float Radius = 0.5f` | 153 |  |
| `Matrix4x4 Transform` | 155 |  |
| `Vector3 Forward` | 165 |  |
| `Vector3 Right` | 166 |  |
| `Vector3 Up` | 167 |  |

#### `YamaEngine.Core.SceneCamera`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineCore.cs:170`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Main Camera"` | 172 |  |
| `Vector3 Position = new(0, 2, 5)` | 173 |  |
| `Quaternion Rotation = Quaternion.Identity` | 174 |  |
| `float FieldOfView = 70f` | 175 |  |
| `float AspectRatio = 16f / 9f` | 176 |  |
| `float NearClip = 0.1f` | 177 |  |
| `float FarClip = 1000f` | 178 |  |
| `float OrthographicSize = 5f` | 179 |  |
| `bool IsOrthographic` | 180 |  |
| `bool IsMain = true` | 181 |  |
| `Vector3 ClearColor = new(0.53f, 0.81f, 0.92f)` | 182 |  |
| `float MovementSpeed = 10f` | 183 |  |
| `bool ShowGrid = true` | 184 |  |
| `bool FrustumCulling = true` | 185 |  |
| `Matrix4x4 ViewMatrix` | 187 |  |
| `Matrix4x4 ProjectionMatrix` | 192 |  |
| `Vector3 Forward` | 203 |  |
| `Vector3 Right` | 204 |  |
| `Vector3 Up` | 205 |  |
| `void Move(Vector3 offset)` | 207 |  |
| `void Rotate(float yaw, float pitch)` | 208 |  |

### 源文件 `YamaEngine/Core/EngineFoundation.cs`

该文件 106 行；下列 2 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.MathHelper`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Core/EngineFoundation.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：34
- 命名空间：`YamaEngine`
- 源码注释摘要：summary>全局数学工具（标量/向量辅助）。与局部 MathHelper 语义一致。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static dynamic DegreesToRadians; // compat stub (CS0117)` | 26 |  |
| `const float Pi = (float)Math.PI` | 27 |  |
| `const float TwoPi = (float)(Math.PI * 2.0)` | 28 |  |
| `const float HalfPi = (float)(Math.PI * 0.5)` | 29 |  |
| `const float Deg2Rad = (float)(Math.PI / 180.0)` | 30 |  |
| `const float Rad2Deg = (float)(180.0 / Math.PI)` | 31 |  |
| `static float Lerp(float a, float b, float t)` | 33 |  |
| `static double Lerp(double a, double b, double t)` | 35 |  |
| `static float Clamp(float v, float min, float max)` | 37 |  |
| `static int Clamp(int v, int min, int max)` | 39 |  |
| `static double Clamp(double v, double min, double max)` | 41 |  |
| `static float Saturate(float v)` | 43 |  |
| `static float SmoothStep(float edge0, float edge1, float x)` | 45 |  |
| `static float InverseLerp(float a, float b, float v)` | 51 |  |
| `static float MoveTowards(float current, float target, float maxDelta)` | 53 |  |
| `static float Repeat(float t, float length)` | 59 |  |
| `static float DeltaAngle(float current, float target)` | 61 |  |
| `static float DegToRad(float degrees)` | 69 |  |
| `static float RadToDeg(float radians)` | 70 |  |
| `static Vector3 Lerp(Vector3 a, Vector3 b, float t)` | 72 |  |
| `static float Distance(Vector3 a, Vector3 b)` | 74 |  |
| `static float Min(float a, float b)` | 76 |  |
| `static float Max(float a, float b)` | 77 |  |
| `static float Abs(float v)` | 78 |  |
| `static float Sqrt(float v)` | 79 |  |
| `static float Sin(float v)` | 80 |  |
| `static float Cos(float v)` | 81 |  |
| `static float Tan(float v)` | 82 |  |
| `static float Pow(float b, float e)` | 83 |  |
| `static float Exp(float v)` | 84 |  |
| `static float Log(float v)` | 85 |  |
| `static float Floor(float v)` | 86 |  |
| `static float Ceil(float v)` | 87 |  |
| `static float Round(float v)` | 88 |  |

#### `YamaEngine.Key`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/EngineFoundation.cs:92`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine`
- 源码注释摘要：summary>统一输入按键枚举（与 InputSystemReal.KeyState 语义对齐）。</summary>

### 源文件 `YamaEngine/Core/EngineModule.cs`

该文件 568 行；下列 13 个类型声明。
文件级 using（7）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `System.Reflection`, `System.Runtime.CompilerServices`

#### `YamaEngine.Core.IEngineModule`

- 类别：`public interface`
- 声明位置：`YamaEngine/Core/EngineModule.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>所有引擎模块必须实现的接口。</summary>

#### `YamaEngine.Core.EngineModuleBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Core/EngineModule.cs:57`
- 继承/泛型尾缀：`: IEngineModule`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract string Name` | 59 |  |
| `virtual int Priority` | 60 |  |
| `virtual string[] Dependencies` | 61 |  |
| `virtual bool Initialize()` | 63 |  |
| `virtual bool PostInitialize()` | 64 |  |
| `virtual void Update(float deltaTime)` | 65 |  |
| `virtual void PreShutdown()` | 66 |  |
| `virtual void Shutdown()` | 67 |  |
| `bool IsInitialized` | 70 | summary>此模块是否已成功初始化。</summary> |
| `bool IsShutdown` | 73 | summary>此模块是否已关闭。</summary> |

#### `YamaEngine.Core.ModuleState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/EngineModule.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.ModuleMetadata`

- 类别：`internal class`
- 声明位置：`YamaEngine/Core/EngineModule.cs:89`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IEngineModule Module` | 91 |  |
| `ModuleState State` | 92 |  |
| `TimeSpan InitDuration` | 93 |  |
| `TimeSpan PostInitDuration` | 94 |  |
| `string? ErrorMessage` | 95 |  |
| `ModuleMetadata(IEngineModule module)` | 97 |  |

#### `YamaEngine.Core.ModuleTimingInfo`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Core/EngineModule.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string Name` | 107 |  |
| `readonly ModuleState State` | 108 |  |
| `readonly double InitMs` | 109 |  |
| `readonly double PostInitMs` | 110 |  |
| `readonly bool HasError` | 111 |  |
| `ModuleTimingInfo(string name, ModuleState state, double initMs, double postInitMs, bool hasError)` | 113 |  |

#### `YamaEngine.Core.ModuleManager`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/EngineModule.cs:135`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / yama引擎模块化管理器。所有子系统通过此类注册并统一管理生命周期。 / 用法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool IsInitialized` | 144 |  |
| `static int ModuleCount` | 145 |  |
| `static int FailedModuleCount` | 146 |  |
| `static void Register(IEngineModule module)` | 150 | summary>注册一个模块实例。</summary> |
| `static void Register<T>() where T : IEngineModule, new()` | 164 | summary>通过类型自动注册（使用无参构造）。</summary> |
| `static T? Get<T>() where T : class, IEngineModule` | 170 | summary>获取已注册的模块。</summary> |
| `static IEngineModule? GetByName(string name)` | 181 | summary>按名称获取模块。</summary> |
| `static bool InitializeAll()` | 188 | summary>按依赖顺序初始化所有已注册的模块。</summary> |
| `static void UpdateAll(float deltaTime)` | 292 | summary>按注册顺序（不一定是依赖顺序）更新所有模块。</summary> |
| `static void ShutdownAll()` | 316 |  |
| `static ModuleTimingInfo[] GetTimingReport()` | 402 |  |
| `static string GenerateReport()` | 414 |  |

#### `YamaEngine.Core.EngineModuleAttribute`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineModule.cs:445`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 447 |  |
| `bool AutoRegister` | 448 |  |
| `EngineModuleAttribute(string name)` | 449 |  |

#### `YamaEngine.Core.CoreModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/EngineModule.cs:455`
- 继承/泛型尾缀：`: EngineModuleBase`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 457 |  |
| `override int Priority` | 458 |  |
| `override bool Initialize()` | 460 |  |
| `override bool PostInitialize()` | 469 |  |

#### `YamaEngine.Core.JobModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/EngineModule.cs:479`
- 继承/泛型尾缀：`: EngineModuleBase`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 481 |  |
| `override int Priority` | 482 |  |
| `override string[] Dependencies` | 483 |  |
| `override bool Initialize()` | 487 |  |
| `override void Shutdown()` | 494 |  |

#### `YamaEngine.Core.JobSystemShim`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Core/EngineModule.cs:505`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 并行任务系统兼容占位（2026-08-22 构建修复）。 / YamaEngine.Jobs.JobSystem 尚未收敛完毕；此处以最小实现满足 JobSystemModule 的引用，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int WorkerCount` | 507 |  |
| `void Dispose()` | 508 |  |

#### `YamaEngine.Core.ConfigModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/EngineModule.cs:513`
- 继承/泛型尾缀：`: EngineModuleBase`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 515 |  |
| `override int Priority` | 516 |  |
| `override string[] Dependencies` | 517 |  |
| `override bool Initialize()` | 519 |  |

#### `YamaEngine.Core.VFSModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/EngineModule.cs:528`
- 继承/泛型尾缀：`: EngineModuleBase`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 530 |  |
| `override int Priority` | 531 |  |
| `override string[] Dependencies` | 532 |  |
| `override bool Initialize()` | 534 |  |

#### `YamaEngine.Core.ModuleDiscovery`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/EngineModule.cs:542`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void AutoRegisterFromAssembly(Assembly? assembly = null)` | 545 | summary>扫描当前程序集，自动注册所有带 EngineModule 特性的模块。</summary> |

### 源文件 `YamaEngine/Core/EngineRuntimeModules.cs`

该文件 560 行；下列 12 个类型声明。
文件级 using（22）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Numerics`, `YamaEngine.AI`, `YamaEngine.Animation`, `YamaEngine.Assets`, `YamaEngine.Audio`, `YamaEngine.Build`, `YamaEngine.ECS`, `YamaEngine.Editor`, `YamaEngine.Input`, `YamaEngine.Materials`, `YamaEngine.Networking`, `YamaEngine.Particles`, `YamaEngine.Physics`, `YamaEngine.RHI`, `YamaEngine.Rendering`, `YamaEngine.Scenes`, `YamaEngine.Scripting`

#### `YamaEngine.Core.RHIModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/EngineRuntimeModules.cs:45`
- 继承/泛型尾缀：`: EngineModuleBase`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 47 |  |
| `override int Priority` | 48 |  |
| `override string[] Dependencies` | 49 |  |
| `RHIDevice Device` | 52 | summary>RHI 设备。</summary> |
| `RHICommandQueue GraphicsQueue` | 55 | summary>图形命令队列。</summary> |
| `RHISwapChain? SwapChain` | 58 | summary>交换链（可选）。</summary> |
| `RHIFence FrameFence` | 61 | summary>帧同步 Fence。</summary> |
| `RHICommandList[] FrameCommandLists` | 64 | summary>帧命令列表。</summary> |
| `int FramesInFlight` | 67 | summary>帧内飞行数量。</summary> |
| `RHIDescriptorHeap? CbvSrvUavHeap` | 70 |  |
| `RHIDescriptorHeap? SamplerHeap` | 71 |  |
| `RHIDescriptorHeap? RtvHeap` | 72 |  |
| `RHIDescriptorHeap? DsvHeap` | 73 |  |
| `void SetConfig(EngineConfig config)` | 78 |  |
| `override bool Initialize()` | 80 |  |
| `override void Shutdown()` | 125 |  |
| `int AdvanceFrameIndex()` | 140 |  |

#### `YamaEngine.Core.ECSModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/EngineRuntimeModules.cs:152`
- 继承/泛型尾缀：`: EngineModuleBase`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 154 |  |
| `override int Priority` | 155 |  |
| `override string[] Dependencies` | 156 |  |
| `EntityComponentSystem ECS` | 158 |  |
| `override bool Initialize()` | 160 |  |
| `override void Shutdown()` | 167 |  |

#### `YamaEngine.Core.AssetModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/EngineRuntimeModules.cs:175`
- 继承/泛型尾缀：`: EngineModuleBase`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 177 |  |
| `override int Priority` | 178 |  |
| `override string[] Dependencies` | 179 |  |
| `AssetDatabase Assets` | 181 |  |
| `void SetAssetRoot(string path)` | 184 |  |
| `override bool Initialize()` | 186 |  |
| `override void Shutdown()` | 193 |  |

#### `YamaEngine.Core.PhysicsModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/EngineRuntimeModules.cs:201`
- 继承/泛型尾缀：`: EngineModuleBase`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 203 |  |
| `override int Priority` | 204 |  |
| `override string[] Dependencies` | 205 |  |
| `IPhysicsWorld PhysicsWorld` | 207 |  |
| `override bool Initialize()` | 209 |  |
| `override void Shutdown()` | 216 |  |

#### `YamaEngine.Core.AnimationModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/EngineRuntimeModules.cs:224`
- 继承/泛型尾缀：`: EngineModuleBase`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 226 |  |
| `override int Priority` | 227 |  |
| `override string[] Dependencies` | 228 |  |
| `AnimationSystem Animation` | 230 |  |
| `override bool Initialize()` | 232 |  |
| `override void Shutdown()` | 242 |  |

#### `YamaEngine.Core.ScriptModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/EngineRuntimeModules.cs:250`
- 继承/泛型尾缀：`: EngineModuleBase`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 252 |  |
| `override int Priority` | 253 |  |
| `override string[] Dependencies` | 254 |  |
| `ScriptEngine Scripts` | 256 |  |
| `void SetScriptPath(string path)` | 259 |  |
| `override bool Initialize()` | 261 |  |
| `override void Shutdown()` | 270 |  |

#### `YamaEngine.Core.RenderModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/EngineRuntimeModules.cs:278`
- 继承/泛型尾缀：`: EngineModuleBase`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 280 |  |
| `override int Priority` | 281 |  |
| `override string[] Dependencies` | 282 |  |
| `ShadowSystem Shadows` | 285 |  |
| `MicroClusterVirtualGeometry? MicroCluster` | 286 |  |
| `ProbeFieldGlobalIllumination? ProbeField` | 287 |  |
| `TemporalSuperResolution? TSR` | 288 |  |
| `PathTracer? PathTracer` | 289 |  |
| `PostProcessingStack? PostProcess` | 290 |  |
| `dynamic Renderer` | 293 | summary>主渲染器（Forward 或 Deferred）。</summary> |
| `GPUParticleSystem Particles` | 295 |  |
| `void SetConfig(EngineConfig config)` | 299 |  |
| `override bool Initialize()` | 301 |  |
| `override void Shutdown()` | 384 |  |

#### `YamaEngine.Core.WorldModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/EngineRuntimeModules.cs:402`
- 继承/泛型尾缀：`: EngineModuleBase`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 404 |  |
| `override int Priority` | 405 |  |
| `override string[] Dependencies` | 406 |  |
| `WorldStreamingSystem WorldStreaming` | 408 |  |
| `NavigationSystem Navigation` | 409 |  |
| `AdvancedAudioEngine Audio` | 410 |  |
| `void SetConfig(EngineConfig config)` | 414 |  |
| `override bool Initialize()` | 416 |  |
| `override void Shutdown()` | 434 |  |

#### `YamaEngine.Core.MaterialModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/EngineRuntimeModules.cs:447`
- 继承/泛型尾缀：`: EngineModuleBase`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 449 |  |
| `override int Priority` | 450 |  |
| `override string[] Dependencies` | 451 |  |
| `MaterialEditorSystem MaterialSystem` | 453 |  |
| `override bool Initialize()` | 455 |  |
| `override void Shutdown()` | 464 |  |

#### `YamaEngine.Core.UIModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/EngineRuntimeModules.cs:472`
- 继承/泛型尾缀：`: EngineModuleBase`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 474 |  |
| `override int Priority` | 475 |  |
| `override string[] Dependencies` | 476 |  |
| `UmgRoot? UI` | 478 |  |
| `void SetIsEditorMode(bool isEditor)` | 481 |  |
| `override bool Initialize()` | 483 |  |
| `override void Shutdown()` | 501 |  |

#### `YamaEngine.Core.InputModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/EngineRuntimeModules.cs:509`
- 继承/泛型尾缀：`: EngineModuleBase`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 511 |  |
| `override int Priority` | 512 |  |
| `override string[] Dependencies` | 513 |  |
| `InputSystem Input` | 515 |  |
| `override bool Initialize()` | 517 |  |
| `override void Shutdown()` | 524 |  |

#### `YamaEngine.Core.NetworkModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/EngineRuntimeModules.cs:532`
- 继承/泛型尾缀：`: EngineModuleBase`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 534 |  |
| `override int Priority` | 535 |  |
| `override string[] Dependencies` | 536 |  |
| `NetworkReplicationSystem? Network` | 538 |  |
| `void Enable(NetworkConfig config)` | 542 |  |
| `override bool Initialize()` | 544 |  |
| `override void Shutdown()` | 558 |  |

### 源文件 `YamaEngine/Core/EngineSystems.cs`

该文件 493 行；下列 12 个类型声明。
文件级 using（14）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.Audio`, `YamaEngine.Config`, `YamaEngine.DCC`, `YamaEngine.Input`, `YamaEngine.Networking`, `YamaEngine.Particles`, `YamaEngine.Physics`, `YamaEngine.Scripting.Abi`, `YamaEngine.World`

#### `YamaEngine.Core.EngineSystems`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineSystems.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：38
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly CoreTime Time = new()` | 20 |  |
| `readonly RuntimePerformance Performance = new()` | 21 |  |
| `readonly ConsoleVariableSystem ConsoleVariables = new()` | 22 |  |
| `readonly PhysicsScene Physics = new()` | 23 |  |
| `readonly AudioSystem Audio = new()` | 24 |  |
| `readonly ParticleSystemCore Particles = new()` | 25 |  |
| `readonly List<ParticleEffect> ActiveParticleEffects = new()` | 26 |  |
| `readonly WorldStreamingGridSystem WorldStreamingGrid = new()` | 27 |  |
| `readonly NetworkSystem Network = new()` | 28 |  |
| `readonly InputSystem Input = new()` | 29 |  |
| `readonly DCCBridge DCC = new()` | 30 |  |
| `AssetDatabase Assets` | 31 |  |
| `readonly ViewportCamera ViewportCamera = new()` | 32 |  |
| `readonly RenderingFlags Rendering = new()` | 33 |  |
| `readonly SelectionSystem Selection = new()` | 34 |  |
| `readonly GizmoSystem Gizmo = new()` | 35 |  |
| `readonly EditorGrid EditorGrid = new()` | 36 |  |
| `readonly EditorConsole Console = new()` | 37 |  |
| `YamaScriptHost ScriptHost` | 43 | summary> |
| `string ProjectPath = ""` | 45 |  |
| `string ProjectName = "Untitled"` | 46 |  |
| `bool IsPlaying` | 47 |  |
| `bool IsPaused` | 48 |  |
| `float GlobalTimeScale = 1.0f` | 49 |  |
| `event Action OnEngineStart` | 50 |  |
| `event Action OnEngineTick` | 51 |  |
| `event Action OnEngineStop` | 52 |  |
| `event Action<string> OnLogMessage` | 53 |  |
| `EngineSystems(string projectPath = "")` | 55 |  |
| `void SetProject(string projectPath, string projectName)` | 82 |  |
| `void Start()` | 91 |  |
| `void Tick(float realDeltaTime)` | 97 |  |
| `void Stop()` | 162 |  |
| `void SetPlaying(bool playing)` | 168 |  |
| `void TogglePause()` | 175 |  |
| `void Log(string message)` | 181 |  |
| `void LogWarning(string message)` | 192 |  |
| `void LogError(string message)` | 198 |  |

#### `YamaEngine.Core.CoreTime`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineSystems.cs:205`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 207 |  |
| `float RealTime` | 208 |  |
| `float DeltaTime` | 209 |  |
| `float RealDeltaTime` | 210 |  |
| `int FrameCount` | 211 |  |
| `float FPS = 60f` | 212 |  |
| `void Update(float dt, float realDt)` | 216 |  |

#### `YamaEngine.Core.RuntimePerformance`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineSystems.cs:234`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FrameTime` | 236 |  |
| `float GPUUtilization` | 237 |  |
| `float CPUUtilization` | 238 |  |
| `long AllocatedMemoryMB` | 239 |  |
| `int DrawCalls` | 240 |  |
| `int TriangleCount` | 241 |  |
| `int VertexCount` | 242 |  |
| `long FrameStartTime` | 243 |  |
| `void BeginFrame()` | 246 |  |
| `void EndFrame()` | 255 |  |
| `string GetSummary()` | 261 |  |

#### `YamaEngine.Core.ViewportCamera`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineSystems.cs:267`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position = new(5, 4, 8)` | 269 |  |
| `Vector3 Target = Vector3.Zero` | 270 |  |
| `Vector3 Up = Vector3.UnitY` | 271 |  |
| `float Yaw = -0.55f` | 272 |  |
| `float Pitch = 0.35f` | 273 |  |
| `float Distance = 10f` | 274 |  |
| `float FOV = 50f` | 275 |  |
| `float Aspect = 1.777f` | 276 |  |
| `float Near = 0.1f` | 277 |  |
| `float Far = 1000f` | 278 |  |
| `bool IsOrtho` | 279 |  |
| `float OrthoSize = 10f` | 280 |  |
| `Matrix4x4 ViewMatrix` | 282 |  |
| `Matrix4x4 ProjectionMatrix` | 293 |  |
| `Vector3 Forward` | 297 |  |
| `Vector3 Right` | 306 |  |
| `void Orbit(float dx, float dy)` | 308 |  |
| `void Pan(float dx, float dy)` | 315 |  |
| `void Dolly(Vector3 delta)` | 321 |  |
| `void Zoom(float amount)` | 326 |  |
| `void Frame(YamaEngine.Assets.AABB bounds)` | 332 |  |
| `void LookFrom(string direction)` | 339 |  |

#### `YamaEngine.Core.RenderingFlags`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineSystems.cs:353`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool ShowGrid = true` | 355 |  |
| `bool ShowGizmos = true` | 356 |  |
| `bool ShowSelectionOutline = true` | 357 |  |
| `bool ShowFpsCounter = true` | 358 |  |
| `bool ShowStatsPanel = true` | 359 |  |
| `bool ShowWorldAxis = true` | 360 |  |
| `bool UseDeferredRendering = true` | 361 |  |
| `bool EnableShadows = true` | 362 |  |
| `bool EnableAntiAliasing = true` | 363 |  |
| `bool EnableBloom` | 364 |  |
| `bool EnableAmbientOcclusion = true` | 365 |  |
| `bool EnableScreenSpaceReflections` | 366 |  |
| `float ShadowDistance = 40f` | 367 |  |
| `float ShadowBias = 0.005f` | 368 |  |
| `int ShadowMapSize = 1024` | 369 |  |

#### `YamaEngine.Core.SelectionSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineSystems.cs:372`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Assets.SceneObject Active` | 374 |  |
| `readonly List<Assets.SceneObject> SelectionList = new()` | 375 |  |
| `event Action<Assets.SceneObject> OnSelectionChanged` | 376 |  |
| `void Select(Assets.SceneObject obj, bool additive = false)` | 378 |  |
| `void Toggle(Assets.SceneObject obj)` | 394 |  |
| `void Clear()` | 412 |  |
| `int Count` | 420 |  |

#### `YamaEngine.Core.GizmoSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineSystems.cs:423`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GizmoMode Mode = GizmoMode.Translate` | 425 |  |
| `GizmoSpace Space = GizmoSpace.Local` | 426 |  |
| `bool SnapEnabled` | 427 |  |
| `float SnapPosition = 1f` | 428 |  |
| `float SnapRotation = 15f` | 429 |  |
| `float SnapScale = 0.1f` | 430 |  |

#### `YamaEngine.Core.GizmoMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/EngineSystems.cs:433`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.GizmoSpace`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/EngineSystems.cs:438`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.EditorGrid`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineSystems.cs:443`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Size = 20f` | 445 |  |
| `int MajorLineInterval = 10` | 446 |  |
| `float LineThickness = 1f` | 447 |  |
| `Vector3 ColorMinor = new(0.3f, 0.3f, 0.3f)` | 448 |  |
| `Vector3 ColorMajor = new(0.5f, 0.5f, 0.5f)` | 449 |  |
| `Vector3 ColorAxisX = new(1f, 0.2f, 0.2f)` | 450 |  |
| `Vector3 ColorAxisZ = new(0.2f, 0.4f, 1f)` | 451 |  |

#### `YamaEngine.Core.EditorConsole`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/EngineSystems.cs:454`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.LogEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/Core/EngineSystems.cs:456`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DateTime Timestamp` | 458 |  |
| `string Message` | 459 |  |
| `string Level` | 460 |  |
| `readonly List<LogEntry> Logs = new()` | 463 |  |
| `int MaxEntries = 1000` | 464 |  |
| `event Action<LogEntry> OnLogAdded` | 465 |  |
| `void AddLog(string message, string level = "Info")` | 467 |  |
| `List<LogEntry> GetLogs(string filter = null)` | 475 |  |
| `void Clear()` | 488 |  |

### 源文件 `YamaEngine/Core/EventBus.cs`

该文件 387 行；下列 11 个类型声明。
文件级 using（5）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Runtime.CompilerServices`, `System.Threading`

#### `YamaEngine.Core.EngineEvent`

- 类别：`public abstract record`
- 声明位置：`YamaEngine/Core/EventBus.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 所有引擎事件必须继承自此基类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double Timestamp` | 28 | summary>事件创建时间戳（引擎 GameTime）。</summary> |
| `bool Handled` | 31 | summary>是否已被标记为已处理（某些事件可被拦截）。</summary> |
| `virtual string Channel` | 34 | summary>事件通道名称（用于过滤）。</summary> |

#### `YamaEngine.Core.EngineStartedEvent`

- 类别：`public record`
- 声明位置：`YamaEngine/Core/EventBus.cs:38`
- 继承/泛型尾缀：`: EngineEvent`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.EngineShutdownEvent`

- 类别：`public record`
- 声明位置：`YamaEngine/Core/EventBus.cs:39`
- 继承/泛型尾缀：`: EngineEvent`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.EngineTickEvent`

- 类别：`public record`
- 声明位置：`YamaEngine/Core/EventBus.cs:40`
- 继承/泛型尾缀：`(float DeltaTime) : EngineEvent`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.SceneLoadedEvent`

- 类别：`public record`
- 声明位置：`YamaEngine/Core/EventBus.cs:41`
- 继承/泛型尾缀：`(string SceneName) : EngineEvent`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.SceneUnloadedEvent`

- 类别：`public record`
- 声明位置：`YamaEngine/Core/EventBus.cs:42`
- 继承/泛型尾缀：`(string SceneName) : EngineEvent`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `delegate bool EventFilter(EngineEvent evt)` | 45 |  |

#### `YamaEngine.Core.EventSubscription`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Core/EventBus.cs:49`
- 继承/泛型尾缀：`: IEquatable<EventSubscription>`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>订阅的句柄。用于取消订阅。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EventSubscription(ulong id)` | 54 |  |
| `bool Equals(EventSubscription other)` | 56 |  |
| `override bool Equals(object? obj)` | 57 |  |
| `override int GetHashCode()` | 58 |  |
| `static bool operator ==(EventSubscription a, EventSubscription b)` | 59 |  |
| `static bool operator !=(EventSubscription a, EventSubscription b)` | 60 |  |

#### `YamaEngine.Core.EventHandlerEntry`

- 类别：`internal class`
- 声明位置：`YamaEngine/Core/EventBus.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong Id` | 66 |  |
| `Type EventType` | 67 |  |
| `WeakReference? WeakHandler` | 68 |  |
| `Delegate? StrongHandler` | 69 |  |
| `EventFilter? Filter` | 70 |  |
| `int Priority` | 71 |  |
| `string Channel` | 72 |  |
| `string? Tag` | 73 |  |

#### `YamaEngine.Core.DispatchMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/EventBus.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.DeferredEvent`

- 类别：`internal class`
- 声明位置：`YamaEngine/Core/EventBus.cs:88`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EngineEvent Event` | 90 |  |
| `double DelayUntil` | 91 |  |
| `DispatchMode Mode` | 92 |  |

#### `YamaEngine.Core.EventBus`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/EventBus.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 全局事件总线。引擎所有模块通过它进行解耦通信。 / 用法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static long TotalEventsPublished` | 118 |  |
| `static long TotalHandlersExecuted` | 119 |  |
| `static long TotalErrors` | 120 |  |
| `static int ActiveSubscriptions` | 121 |  |
| `static void Publish<T>(T evt, DispatchMode mode = DispatchMode.Immediate) where T : EngineEvent` | 125 | summary>发布事件。立即同步执行所有匹配的处理器。</summary> |
| `static void PublishDelayed<T>(T evt, float delaySeconds) where T : EngineEvent` | 148 | summary>延迟发布事件（指定延迟秒数）。</summary> |
| `static EventSubscription Subscribe<T>(Action<T> handler, EventFilter? filter = null,` | 160 | summary>使用强引用订阅事件。</summary> |
| `static EventSubscription SubscribeWeak<T>(object subscriber, Action<T> handler,` | 180 | summary>使用弱引用订阅事件。当订阅者被 GC 后自动移除。</summary> |
| `static EventSubscription SubscribeAll(Action<EngineEvent> handler, int priority = -10)` | 201 | summary>订阅所有事件类型（观察者）。</summary> |
| `static void Unsubscribe(EventSubscription subscription)` | 218 |  |
| `static void UnsubscribeByTag(string tag)` | 227 |  |
| `static void Clear()` | 234 |  |
| `static void ProcessDeferredQueue()` | 297 | summary>处理延迟投递的事件队列。在每帧末尾调用。</summary> |
| `static void SubscribeOnce<T>(Action<T> handler) where T : EngineEvent` | 321 | summary>订阅只触发一次的事件。</summary> |
| `static Task<T> WaitFor<T>(float timeout = 0) where T : EngineEvent` | 334 | summary>返回一个 Task，在事件发布时完成。</summary> |
| `static string GetSubscriptionReport()` | 360 | summary>获取当前订阅信息。</summary> |

### 源文件 `YamaEngine/Core/GameFeaturesSystem.cs`

该文件 1343 行；下列 15 个类型声明。
文件级 using（10）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Reflection`, `System.Runtime.Loader`, `System.Text`, `System.Text.Json`, `System.Text.Json.Serialization`, `YamaEngine.ECS`

#### `YamaEngine.Core.GameFeatureState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/GameFeaturesSystem.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 游戏功能插件的生命周期状态。 / 状态转换严格单向推进, 不允许跳跃, 由 <see cref="GameFeaturesSubsystem"/> 集中驱动。

#### `YamaEngine.Core.PluginManifest`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/GameFeaturesSystem.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 插件清单文件结构。 / 对应磁盘上的 <c>*.syplugin</c> JSON 文件, 是功能插件注册的入口。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 79 | summary>功能唯一标识（建议使用反向域名, 如 com.yama.battle）。</summary> |
| `string DisplayName` | 82 | summary>面向用户的显示名称。</summary> |
| `string Version` | 85 | summary>功能语义版本号（语义化版本, 如 1.4.2）。</summary> |
| `string Author` | 88 | summary>作者信息。</summary> |
| `string Description` | 91 | summary>功能描述。</summary> |
| `string DllPath` | 94 | summary>插件 DLL 文件相对路径（相对清单文件所在目录）。</summary> |
| `List<string> Dependencies` | 97 | summary>依赖的其他功能名称列表（必须先于本功能激活）。</summary> |
| `List<string> Provides` | 100 | summary>本功能提供的可选模块列表（可被其他功能依赖）。</summary> |
| `List<PluginManifestAction> ActivateActions` | 103 | summary>激活时执行的动作序列（按顺序执行）。</summary> |
| `List<PluginManifestAction> DeactivateActions` | 106 | summary>停用时执行的动作序列（按逆序执行）。</summary> |
| `bool bDefaultEnabled` | 109 | summary>默认是否启用（引擎启动时自动激活）。</summary> |
| `string MinEngineVersion` | 112 | summary>所需的最小引擎版本（语义化版本字符串）。</summary> |
| `bool bBuiltIn` | 115 | summary>是否为内置功能（不可卸载, 仅可停用）。</summary> |
| `static PluginManifest? FromJson(string json)` | 118 | summary>从 JSON 文本反序列化为清单对象。</summary> |
| `string ToJson()` | 138 | summary>将清单对象序列化为 JSON 文本。</summary> |

#### `YamaEngine.Core.PluginManifestAction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/GameFeaturesSystem.cs:153`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 清单中的动作声明。运行时由 <see cref="GameFeaturesSubsystem"/> / 根据类型名实例化为对应的 <see cref="GameFeatureAction"/>。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Type` | 156 | summary>动作类型全名（如 AddComponent / RegisterSystem / LoadAsset / InjectConfig）。</summary> |
| `Dictionary<string, string> Parameters` | 159 | summary>动作参数（键值对, 具体含义由动作子类决定）。</summary> |

#### `YamaEngine.Core.GameFeature`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/GameFeaturesSystem.cs:171`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 游戏功能定义。 / 一个 GameFeature 对应一份清单文件, 持有运行时状态与插件实例。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 174 | summary>功能唯一标识。</summary> |
| `string DisplayName` | 177 | summary>显示名称。</summary> |
| `Version Version` | 180 | summary>语义版本号。</summary> |
| `List<string> Dependencies` | 183 | summary>依赖的其他功能名称列表。</summary> |
| `List<string> Provides` | 186 | summary>本功能提供的模块名。</summary> |
| `GameFeatureState State` | 189 | summary>当前运行时状态。</summary> |
| `bool bDefaultEnabled` | 192 | summary>是否默认启用。</summary> |
| `bool bBuiltIn` | 195 | summary>是否为内置功能。</summary> |
| `string DllPath` | 198 | summary>插件 DLL 绝对路径（若为空则纯配置型功能, 无程序集）。</summary> |
| `string BaseDirectory` | 201 | summary>清单文件所在目录（用于解析相对路径）。</summary> |
| `GameFeaturePlugin? Plugin` | 204 | summary>对应的插件实例（DLL 加载后非空）。</summary> |
| `List<GameFeatureAction> ActivateActions` | 207 | summary>激活动作列表（运行时由清单实例化）。</summary> |
| `List<GameFeatureAction> DeactivateActions` | 210 | summary>停用动作列表。</summary> |
| `PluginManifest? Manifest` | 213 | summary>原始清单引用。</summary> |
| `static GameFeature FromManifest(PluginManifest manifest, string baseDir)` | 216 | summary>从清单构建功能对象。</summary> |
| `override string ToString()` | 242 |  |

#### `YamaEngine.Core.GameFeaturePlugin`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/GameFeaturesSystem.cs:256`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 插件程序集包装。 / 负责将功能 DLL 载入到独立的 <see cref="AssemblyLoadContext"/>,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FeatureName` | 259 | summary>所属功能名。</summary> |
| `string DllPath` | 262 | summary>插件 DLL 绝对路径。</summary> |
| `Assembly? Assembly` | 268 | summary>已加载的主程序集。</summary> |
| `bool IsLoaded` | 271 | summary>是否已加载。</summary> |
| `IGameFeatureModule? Module` | 274 | summary>插件入口点实例（实现 IGameFeatureModule 接口, 可为空）。</summary> |
| `GameFeaturePlugin(string featureName, string dllPath)` | 276 |  |
| `bool Load()` | 284 | summary>加载插件程序集并实例化模块入口。</summary> |
| `bool Unload()` | 324 | summary>卸载插件程序集。调用后所有从该程序集创建的对象都应废弃。</summary> |
| `Type? FindType(string fullName)` | 343 | summary>从程序集中查找指定类型（用于动作实例化或反射注册）。</summary> |

#### `YamaEngine.Core.PluginAssemblyLoadContext`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Core/GameFeaturesSystem.cs:355`
- 继承/泛型尾缀：`: AssemblyLoadContext`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 插件可收集程序集加载上下文。 / 使用自定义解析逻辑确保插件依赖的程序集能从插件目录加载,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PluginAssemblyLoadContext(string name, string mainAssemblyPath) : base(name, isCollectible: true)` | 360 |  |
| `override Assembly? Load(AssemblyName assemblyName)` | 366 |  |
| `override IntPtr LoadUnmanagedDll(string unmanagedDllName)` | 388 |  |

#### `YamaEngine.Core.IGameFeatureModule`

- 类别：`public interface`
- 声明位置：`YamaEngine/Core/GameFeaturesSystem.cs:400`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 插件模块入口接口。 / 插件 DLL 可暴露一个实现该接口的类型, 在加载/卸载时收到通知,

#### `YamaEngine.Core.GameFeatureAction`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Core/GameFeaturesSystem.cs:419`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 游戏功能动作基类。 / 激活时按列表顺序执行 <see cref="Activate"/>,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameFeature? Owner` | 422 | summary>动作所属功能。</summary> |
| `Dictionary<string, string> Parameters` | 425 | summary>动作参数（来自清单）。</summary> |
| `abstract void Configure(Dictionary<string, string> parameters)` | 428 | summary>从参数字典初始化动作。</summary> |
| `abstract void Activate(GameFeaturesSubsystem subsystem)` | 431 | summary>激活: 执行正向操作（注册组件/系统/加载资源等）。</summary> |
| `abstract void Deactivate(GameFeaturesSubsystem subsystem)` | 434 | summary>停用: 执行反向操作（注销组件/系统/卸载资源等）。</summary> |
| `string Require(string key)` | 437 | summary>读取必需参数, 缺失时抛出异常。</summary> |
| `string Optional(string key, string defaultValue = "")` | 444 | summary>读取可选参数, 缺失时返回默认值。</summary> |

#### `YamaEngine.Core.GameFeatureAction_AddComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/GameFeaturesSystem.cs:453`
- 继承/泛型尾缀：`: GameFeatureAction`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 动作: 注册 ECS 组件类型。 / 将插件程序集中定义的组件类型注册到引擎, 使其在编辑器与运行时可见。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override void Configure(Dictionary<string, string> parameters)` | 461 |  |
| `override void Activate(GameFeaturesSubsystem subsystem)` | 468 |  |
| `override void Deactivate(GameFeaturesSubsystem subsystem)` | 480 |  |

#### `YamaEngine.Core.GameFeatureAction_RegisterSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/GameFeaturesSystem.cs:506`
- 继承/泛型尾缀：`: GameFeatureAction`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 动作: 注册 ECS 系统。 / 将插件定义的系统类型实例化并加入 ECS 系统列表, 使其参与每帧更新。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override void Configure(Dictionary<string, string> parameters)` | 517 |  |
| `override void Activate(GameFeaturesSubsystem subsystem)` | 524 |  |
| `override void Deactivate(GameFeaturesSubsystem subsystem)` | 548 |  |

#### `YamaEngine.Core.GameFeatureAction_LoadAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/GameFeaturesSystem.cs:563`
- 继承/泛型尾缀：`: GameFeatureAction`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 动作: 加载资源。 / 通过回调将资源路径推给 AssetDatabase 进行加载,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override void Configure(Dictionary<string, string> parameters)` | 574 |  |
| `override void Activate(GameFeaturesSubsystem subsystem)` | 582 |  |
| `override void Deactivate(GameFeaturesSubsystem subsystem)` | 589 |  |

#### `YamaEngine.Core.GameFeatureAction_InjectConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/GameFeaturesSystem.cs:611`
- 继承/泛型尾缀：`: GameFeatureAction`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 动作: 注入配置。 / 将清单中声明的配置键值对注入到目标子系统, 用于参数化功能行为。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override void Configure(Dictionary<string, string> parameters)` | 619 |  |
| `override void Activate(GameFeaturesSubsystem subsystem)` | 637 |  |
| `override void Deactivate(GameFeaturesSubsystem subsystem)` | 652 |  |

#### `YamaEngine.Core.GameFeatureStateChangedEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/GameFeaturesSystem.cs:672`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>功能状态变更事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FeatureName` | 675 | summary>功能名。</summary> |
| `GameFeatureState OldState` | 678 | summary>旧状态。</summary> |
| `GameFeatureState NewState` | 681 | summary>新状态。</summary> |
| `GameFeature? Feature` | 684 | summary>功能对象引用。</summary> |
| `override string ToString()` | 686 |  |

#### `YamaEngine.Core.GameFeaturesSubsystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/GameFeaturesSystem.cs:701`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：40
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 游戏功能子系统管理器。 / 单例式运行, 负责协调所有游戏功能插件的全生命周期。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameFeaturesSubsystem Instance` | 706 | summary>全局实例（由引擎引导器设置）。</summary> |
| `EntityComponentSystem? ECS` | 734 | summary>ECS 世界引用（用于注册组件/系统）。</summary> |
| `object? AssetDatabase` | 737 | summary>资产数据库引用（用于加载/卸载资源）。</summary> |
| `Action<string, string, bool>? AssetLoadCallback` | 740 | summary>资源加载回调（由外部 AssetDatabase 注入）。</summary> |
| `Action<string>? AssetUnloadCallback` | 743 | summary>资源卸载回调。</summary> |
| `event EventHandler<GameFeatureStateChangedEventArgs>? FeatureStateChanged` | 748 | summary>功能状态变更事件。</summary> |
| `event Action<GameFeature>? FeatureRegistered` | 751 | summary>功能注册事件。</summary> |
| `event Action<GameFeature>? FeatureUnloaded` | 754 | summary>功能卸载事件。</summary> |
| `int FeatureCount` | 761 | summary>已注册功能数量。</summary> |
| `int ActiveFeatureCount` | 764 | summary>当前活动（Active）功能数量。</summary> |
| `void Initialize(EntityComponentSystem ecs, object? assetDatabase = null)` | 788 | summary> |
| `void RegisterAction(string typeName, Func<GameFeatureAction> factory)` | 796 | summary>注册自定义动作类型（供第三方插件扩展）。</summary> |
| `void RegisterSubsystem(string name, object subsystem)` | 806 | summary>注册一个引擎子系统, 供功能插件配置注入与查找。</summary> |
| `object? GetSubsystem(string name)` | 812 | summary>按名获取已注册子系统。</summary> |
| `void InjectConfig(object subsystem, string key, string value)` | 816 | summary>向子系统注入一项配置。</summary> |
| `void RemoveConfig(object subsystem, string key)` | 830 | summary>移除子系统的一项配置。</summary> |
| `int DiscoverPlugins(string pluginsDirectory)` | 841 | summary>从指定目录扫描所有 .syplugin 清单文件并注册。</summary> |
| `bool RegisterFromManifest(string manifestPath)` | 859 | summary>从清单文件注册一个功能。</summary> |
| `bool RegisterFeature(PluginManifest manifest, string baseDir)` | 877 | summary>从清单对象注册一个功能。</summary> |
| `List<string> ResolveDependencies()` | 933 | summary> |
| `List<string> GetDependencyClosure(string featureName)` | 990 | summary>获取指定功能的依赖闭包（含传递依赖）。</summary> |
| `bool ActivateFeature(string featureName)` | 1013 | summary>激活指定功能（含其依赖）。</summary> |
| `bool DeactivateFeature(string featureName)` | 1062 | summary>停用指定功能（若被其他活动功能依赖则拒绝停用）。</summary> |
| `bool UnregisterFeature(string featureName)` | 1124 | summary>卸载并从注册表移除一个功能（必须先停用）。</summary> |
| `bool HotInstall(string manifestPath)` | 1144 | summary> |
| `bool HotUninstall(string featureName)` | 1157 | summary> |
| `void ActivateDefaultFeatures()` | 1164 | summary>激活所有标记为默认启用的功能（引擎启动时调用）。</summary> |
| `void RegisterComponentType(Type componentType, string category)` | 1197 | summary>注册一个组件类型到引擎（使其在编辑器与运行时可见）。</summary> |
| `void UnregisterComponentType(Type componentType)` | 1205 | summary>注销一个组件类型。</summary> |
| `IReadOnlyDictionary<Type, string> GetRegisteredComponents()` | 1211 | summary>获取所有已注册的组件类型及其分类。</summary> |
| `void RegisterActiveSystem(GameFeature owner, ISystem system)` | 1218 | summary>登记一个功能激活的系统实例（停用时移除）。</summary> |
| `void UnregisterActiveSystem(GameFeature owner, ISystem system)` | 1229 | summary>移除一个功能激活的系统实例。</summary> |
| `void LoadAssetForFeature(GameFeature owner, string path, string assetType, bool blocking)` | 1240 | summary>为功能加载一个资源（通过外部注入的回调）。</summary> |
| `void UnloadAssetForFeature(GameFeature owner, string path)` | 1252 | summary>卸载功能加载的资源。</summary> |
| `GameFeature? GetFeature(string name)` | 1264 | summary>按名获取功能。</summary> |
| `IReadOnlyCollection<GameFeature> GetAllFeatures()` | 1268 | summary>获取所有已注册功能。</summary> |
| `List<GameFeature> GetFeaturesByState(GameFeatureState state)` | 1271 | summary>获取所有处于指定状态的功能。</summary> |
| `string GetStatusReport()` | 1275 | summary>生成功能状态摘要报告。</summary> |
| `void Update(float dt)` | 1297 | summary>每帧更新。当前主要用于触发待处理的异步加载完成回调。</summary> |
| `void Dispose()` | 1308 | summary>停用所有活动功能并卸载插件。</summary> |

#### `YamaEngine.Core.IConfigurationTarget`

- 类别：`public interface`
- 声明位置：`YamaEngine/Core/GameFeaturesSystem.cs:1338`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 可配置子系统接口。 / 引擎子系统实现此接口后, 功能插件即可通过 InjectConfig 动作

### 源文件 `YamaEngine/Core/GameTimer.cs`

该文件 191 行；下列 3 个类型声明。
文件级 using（1）：`System.Diagnostics`

#### `YamaEngine.Core.GameTimer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/GameTimer.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / Game timer with time scaling, pausing, frame rate capping, and delta time smoothing. / All game systems should use this as their single source of time, not System.DateTime.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double DeltaTime` | 27 | summary>Current delta time in seconds (scaled, smoothed).</summary> |
| `double UnscaledDeltaTime` | 30 | summary>Unscaled delta time in seconds (raw real time).</summary> |
| `double TotalTime` | 33 | summary>Total elapsed time in seconds (scaled).</summary> |
| `double TotalUnscaledTime` | 36 | summary>Total elapsed unscaled time in seconds.</summary> |
| `int FPS` | 39 | summary>Current frames per second.</summary> |
| `int FrameCount` | 42 | summary>Total frames elapsed.</summary> |
| `bool Paused` | 45 | summary>Whether the timer is paused.</summary> |
| `double TimeScale` | 52 | summary>Time scale factor (1.0 = normal, 0.5 = half speed, 2.0 = double speed).</summary> |
| `double TargetFrameRate` | 59 | summary>Target frame rate (0 = uncapped).</summary> |
| `double MaxDelta` | 70 | summary>Maximum delta time to prevent spiral of death (default 100ms).</summary> |
| `event Action<int>? OnFPSChanged` | 77 | summary>FPS changed event (fires once per second).</summary> |
| `GameTimer()` | 79 |  |
| `void Tick()` | 86 | summary>Call once per frame to advance the timer.</summary> |
| `void Reset()` | 139 | summary>Reset the timer to zero.</summary> |
| `static ScopeTimer Scope(string name)` | 152 | summary>Create a scoped timer for measuring operation duration.</summary> |

#### `YamaEngine.Core.ScopeTimer`

- 类别：`public struct`
- 声明位置：`YamaEngine/Core/GameTimer.cs:155`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>Measures and logs the duration of a block of code.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Dispose()` | 166 |  |

#### `YamaEngine.Core.MicroTimer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/GameTimer.cs:178`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / High-precision stopwatch for microbenchmarks and profiling. / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double Microseconds` | 183 | summary>Elapsed time in microseconds.</summary> |
| `double Milliseconds` | 187 | summary>Elapsed time in milliseconds.</summary> |
| `void Restart()` | 190 | summary>Reset the timer.</summary> |

### 源文件 `YamaEngine/Core/LocalizationSystem.cs`

该文件 1045 行；下列 11 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Linq`, `System.Text`, `System.Text.Json`, `System.Text.RegularExpressions`, `YamaEngine.Localization`

#### `YamaEngine.Core.LocaleInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/LocalizationSystem.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 引擎支持的区域设置（Locale）。每个 Locale 对应一种语言 / 地区组合， / 携带 BCP-47 标签、显示名称与默认字体族信息。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Tag` | 36 | summary>BCP-47 语言标签，如 "en-US"、"zh-CN"</summary> |
| `string EnglishName` | 38 | summary>英文显示名（如 "Chinese (Simplified)"）</summary> |
| `string NativeName` | 40 | summary>本地化显示名（如 "简体中文"）</summary> |
| `string LanguageCode` | 42 | summary>ISO 639-1 两字母语言码（如 "zh"、"en"）</summary> |
| `TextDirection Direction` | 44 | summary>文字方向（从左到右 / 从右到左）</summary> |
| `string DefaultFontFamily` | 46 | summary>默认字体族（该语言优先使用的字体）</summary> |
| `LocaleInfo(string tag, string englishName, string nativeName,` | 48 |  |
| `override string ToString()` | 59 |  |

#### `YamaEngine.Core.TextDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/LocalizationSystem.cs:63`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>文字方向</summary>

#### `YamaEngine.Core.LocalePresets`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/LocalizationSystem.cs:75`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 区域设置预设。提供引擎内置支持的常用 Locale 定义， / 可直接通过 <see cref="LocalePresets.All"/> 获取全部预设。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly LocaleInfo EnglishUS =` | 78 | summary>英语（美国）</summary> |
| `static readonly LocaleInfo ChineseSimplified =` | 81 | summary>简体中文</summary> |
| `static readonly LocaleInfo ChineseTraditional =` | 84 | summary>繁体中文</summary> |
| `static readonly LocaleInfo Japanese =` | 87 | summary>日语</summary> |
| `static readonly LocaleInfo Korean =` | 90 | summary>韩语</summary> |
| `static readonly LocaleInfo French =` | 93 | summary>法语（法国）</summary> |
| `static readonly LocaleInfo German =` | 96 | summary>德语（德国）</summary> |
| `static readonly LocaleInfo Spanish =` | 99 | summary>西班牙语（西班牙）</summary> |
| `static readonly LocaleInfo PortugueseBR =` | 102 | summary>葡萄牙语（巴西）</summary> |
| `static readonly LocaleInfo Russian =` | 105 | summary>俄语</summary> |
| `static readonly LocaleInfo Arabic =` | 108 | summary>阿拉伯语</summary> |
| `static readonly IReadOnlyList<LocaleInfo> All = new[]` | 112 | summary>所有内置预设 Locale</summary> |
| `static LocaleInfo? Find(string tag)` | 119 | summary>按标签查找预设 Locale</summary> |

#### `YamaEngine.Core.LocalizedStringEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/LocalizationSystem.cs:127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 单条本地化字符串条目。除主文本外，可携带复数形式、 / 性别变体与格式化参数元信息。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Key` | 130 | summary>完整键名（命名空间.键）</summary> |
| `string Text` | 132 | summary>主文本（单数 / 默认形式）</summary> |
| `string[]? Plurals` | 134 | summary>复数形式文本（可选）。索引 0=零、1=一、2=少数、3=多数、4=其它</summary> |
| `string? MasculineText` | 136 | summary>男性变体文本（可选）</summary> |
| `string? FeminineText` | 138 | summary>女性变体文本（可选）</summary> |
| `string? NeutralText` | 140 | summary>中性变体文本（可选）</summary> |
| `string? Comment` | 142 | summary>注释（译者备注，不显示给玩家）</summary> |

#### `YamaEngine.Core.FontFallbackChain`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/LocalizationSystem.cs:155`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 字体回退链。为每种语言定义一组按优先级排列的字体族， / 当首选字体缺少某字符的字形时，依次尝试后续字体。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Set(string languageCode, params string[] fontFamilies)` | 160 | summary>为指定语言设置字体回退链（按优先级从高到低）</summary> |
| `IReadOnlyList<string> Get(string languageCode)` | 167 | summary>获取指定语言的字体回退链（返回副本）</summary> |
| `bool Has(string languageCode)` | 175 | summary>是否存在该语言的回退链</summary> |
| `string? GetPrimary(string languageCode)` | 179 | summary>获取首个字体（首选字体），无则返回 null</summary> |

#### `YamaEngine.Core.FormatArguments`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/LocalizationSystem.cs:187`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 文本格式化参数。用于富文本插值、复数选择与性别变体选择。 / 通过字典传入命名参数，由 <see cref="Localization.Format"/> 解析。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FormatArguments With(string name, object? value)` | 192 | summary>添加一个命名参数</summary> |
| `FormatArguments WithCount(int count)` | 199 | summary>设置用于复数选择的数量参数</summary> |
| `FormatArguments WithGender(string gender)` | 202 | summary>设置用于性别变体的性别参数（"m"/"f"/"n"）</summary> |
| `object? Get(string name)` | 205 | summary>获取参数值</summary> |
| `bool TryGetInt(string name, out int value)` | 209 | summary>尝试获取整数值</summary> |
| `bool Has(string name)` | 221 | summary>是否包含某参数</summary> |
| `IEnumerable<string> Names` | 224 | summary>所有参数名</summary> |
| `static FormatArguments Empty` | 227 | summary>空参数</summary> |

#### `YamaEngine.Core.MissingStringRecord`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Core/LocalizationSystem.cs:234`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 缺失字符串记录。当查找的键在当前语言表中不存在时生成， / 用于开发期发现未翻译的条目。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string Key` | 237 | summary>缺失的键</summary> |
| `readonly string LocaleTag` | 239 | summary>查找时的 Locale</summary> |
| `readonly DateTime Timestamp` | 241 | summary>查找时间戳</summary> |
| `MissingStringRecord(string key, string localeTag)` | 243 |  |

#### `YamaEngine.Core.StringTableLoader`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/LocalizationSystem.cs:262`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 字符串表加载器。支持从 JSON、CSV、PO 三种格式加载 <see cref="StringTable"/>。 / 各格式约定：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static StringTable FromJson(string json, LocaleInfo locale)` | 265 | summary>从 JSON 字符串加载。格式：{ "UI.Start": "开始", "UI.Exit": "退出" }</summary> |
| `static StringTable FromJsonFile(string path, LocaleInfo locale)` | 296 | summary>从 JSON 文件加载</summary> |
| `static StringTable FromCsv(string csv, LocaleInfo locale)` | 304 | summary> |
| `static StringTable FromCsvFile(string path, LocaleInfo locale)` | 331 | summary>从 CSV 文件加载</summary> |
| `static StringTable FromPo(string po, LocaleInfo locale)` | 381 | summary> |
| `static StringTable FromPoFile(string path, LocaleInfo locale)` | 424 | summary>从 .po 文件加载</summary> |

#### `YamaEngine.Core.Localization`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/LocalizationSystem.cs:446`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：36
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 引擎全局本地化管理器。管理所有 Locale 的字符串表， / 提供文本查找、富文本格式化、字体回退与运行时语言切换。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Localization Instance` | 451 | summary>全局本地化实例</summary> |
| `string MissingTextFormat` | 469 | summary>缺失键的默认返回文本（如 "[MISSING: {key}]"）</summary> |
| `bool LogMissingStrings` | 471 | summary>是否在查找缺失键时记录并输出警告</summary> |
| `bool HotReloadEnabled` | 473 | summary>是否启用热重载（监视文件变更）</summary> |
| `LocaleInfo CurrentLocale` | 480 | summary>当前 Locale（语言切换会触发 <see cref="OnLocaleChanged"/>）</summary> |
| `LocaleInfo? FallbackLocale` | 483 | summary>回退 Locale（当当前语言缺失某键时尝试该语言）</summary> |
| `FontFallbackChain FontFallback` | 490 | summary>字体回退链</summary> |
| `IReadOnlyCollection<LocaleInfo> RegisteredLocales` | 493 | summary>已注册的所有 Locale</summary> |
| `int CurrentTableCount` | 496 | summary>当前语言下已加载的字符串表条目数</summary> |
| `event Action<LocaleInfo, LocaleInfo>? OnLocaleChanged` | 499 | summary>语言切换事件。参数：旧 Locale、新 Locale</summary> |
| `event Action<LocaleInfo>? OnTableReloaded` | 502 | summary>热重载完成事件。参数：重载的 Locale</summary> |
| `event Action<MissingStringRecord>? OnMissingString` | 505 | summary>缺失字符串事件。参数：缺失记录</summary> |
| `void RegisterLocale(LocaleInfo locale)` | 535 | summary>注册一个自定义 Locale</summary> |
| `bool IsLocaleRegistered(string tag)` | 542 | summary>判断某 Locale 是否已注册</summary> |
| `LocaleInfo? GetLocale(string tag)` | 545 | summary>获取已注册的 Locale 信息</summary> |
| `void SetLocale(string tag)` | 552 | summary> |
| `void SetLocale(LocaleInfo locale)` | 565 | summary>切换当前语言（直接传入 LocaleInfo）</summary> |
| `void RegisterTable(StringTable table)` | 580 | summary>注册一个字符串表（替换该 Locale 已有的表）</summary> |
| `StringTable? GetTable(string localeTag)` | 587 | summary>获取指定 Locale 的字符串表（不存在返回 null）</summary> |
| `StringTable? GetCurrentTable()` | 591 | summary>获取当前语言的字符串表</summary> |
| `void LoadTable(string path, LocaleInfo locale, string format)` | 599 | summary> |
| `void ReloadTable(LocaleInfo locale)` | 666 | summary>手动重载某 Locale 的表（从已记录的路径）</summary> |
| `void StopAllWatchers()` | 676 | summary>停止所有热重载监视</summary> |
| `string Get(string key)` | 696 | summary> |
| `string Get(string key, FormatArguments args)` | 702 | summary>带格式化参数查找本地化文本</summary> |
| `string Get(string key, params object[] nameValuePairs)` | 716 | summary>带格式化参数查找（params 便捷形式：键, arg1, val1, arg2, val2...）</summary> |
| `bool TryGet(string key, out string text)` | 725 | summary>尝试获取本地化文本（不记录缺失，不格式化）</summary> |
| `string Format(string text, FormatArguments args)` | 867 | summary> |
| `string Format(string text, params object[] nameValuePairs)` | 885 | summary>便捷格式化：文本 + params 键值对</summary> |
| `IReadOnlyList<MissingStringRecord> GetMissingRecords()` | 919 | summary>获取所有缺失键（开发期用于定位未翻译条目）</summary> |
| `void ClearMissingRecords()` | 925 | summary>清空缺失记录</summary> |
| `string ExportMissingKeys()` | 932 | summary>导出缺失键列表为文本（每行一个键）</summary> |
| `IReadOnlyList<string> GetCurrentFontFallback()` | 940 | summary>获取当前语言的字体回退链</summary> |
| `string? GetCurrentPrimaryFont()` | 944 | summary>获取当前语言的首选字体</summary> |
| `LocalizationStats GetStats()` | 950 | summary>获取本地化系统统计信息</summary> |
| `void Reset()` | 968 | summary>重置本地化系统（清空所有表与记录，恢复默认语言）</summary> |

#### `YamaEngine.Core.LocalizationStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/LocalizationSystem.cs:981`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>本地化系统统计信息</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string CurrentLocale` | 984 | summary>当前语言标签</summary> |
| `string FallbackLocale` | 986 | summary>回退语言标签</summary> |
| `int RegisteredLocaleCount` | 988 | summary>已注册语言数</summary> |
| `int LoadedTableCount` | 990 | summary>已加载字符串表数</summary> |
| `int CurrentTableEntryCount` | 992 | summary>当前语言表条目数</summary> |
| `int MissingKeyCount` | 994 | summary>缺失键数量</summary> |
| `override string ToString()` | 996 |  |

#### `YamaEngine.Core.LocalizationSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/LocalizationSystem.cs:1009`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 本地化系统管理器。封装初始化与引擎主循环的对接， / 负责在启动时加载默认语言表，并在退出时释放文件监视器。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LocaleInfo CurrentLocale` | 1014 | summary>当前语言</summary> |
| `void Initialize(string defaultLocaleTag = "en-US", string fallbackLocaleTag = "en-US")` | 1017 | summary>初始化本地化系统，设置默认语言与回退语言</summary> |
| `void SetLocale(string tag)` | 1027 | summary>切换语言</summary> |
| `string Get(string key)` | 1030 | summary>查找文本</summary> |
| `string Get(string key, FormatArguments args)` | 1033 | summary>查找文本（带参数）</summary> |
| `void LoadTable(string path, LocaleInfo locale, string format)` | 1036 | summary>从文件加载字符串表</summary> |
| `string GetStatsText()` | 1040 | summary>获取 HUD 统计文本</summary> |
| `void Shutdown()` | 1043 | summary>关闭系统（停止文件监视）</summary> |

### 源文件 `YamaEngine/Core/MathExtensions.cs`

该文件 64 行；下列 2 个类型声明。
文件级 using（2）：`System.Collections.Generic`, `System.Numerics`

#### `System.Numerics.Vector3MathExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/MathExtensions.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`System.Numerics`
- 源码注释摘要：summary> / see cref="Vector3"/> 组件访问扩展。 / 提供按索引 (0=X, 1=Y, 2=Z) 读取分量的便捷方法。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float GetComponent(this Vector3 v, int index)` | 20 | summary>按索引获取分量：0→X, 1→Y, 2→Z（越界索引返回 0）。</summary> |
| `static Vector3 AsVec3(this Vector4 v)` | 32 | summary>取 <see cref="Vector4"/> 前三分量作为 <see cref="Vector3"/>。</summary> |
| `static Vector2 ToVector2(this Vector3 v)` | 35 | summary>取 <see cref="Vector3"/> 前两分量作为 <see cref="Vector2"/>。</summary> |
| `static void SetRow(this ref Matrix4x4 m, int row, Vector4 values)` | 38 | summary>设置矩阵指定行（row: 0..3），写入 M11..M14 / M21..M24 / M31..M34 / M41..M44。</summary> |

#### `System.Numerics.ReadOnlyListExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/MathExtensions.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`System.Numerics`
- 源码注释摘要：summary> / 只读列表通用扩展，补齐 <see cref="List{T}.Find"/> 在 <see cref="IReadOnlyList{T}"/> 上的缺失。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static T? Find<T>(this IReadOnlyList<T> list, Predicate<T> match)` | 56 | summary>按谓词查找第一个匹配项，无匹配返回 default。</summary> |

### 源文件 `YamaEngine/Core/MathUtils.cs`

该文件 460 行；下列 7 个类型声明。
文件级 using（3）：`System`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Core.YamaRandom`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/MathUtils.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / yama引擎随机数生成器。基于 XorShift128+ 算法，比 System.Random 更快更均匀。 / 提供线程独立的实例。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static YamaRandom ThreadInstance` | 27 |  |
| `static YamaRandom Global` | 30 | summary>全局随机数实例（非线程安全，需要外部同步）。</summary> |
| `YamaRandom(int seed)` | 32 |  |
| `int Next()` | 54 |  |
| `int Next(int max)` | 56 |  |
| `int Next(int min, int max)` | 62 |  |
| `float NextFloat()` | 69 |  |
| `float NextFloat(float min, float max)` | 71 |  |
| `double NextDouble()` | 77 |  |
| `Vector2 NextVector2(float min = 0, float max = 1)` | 79 |  |
| `Vector3 NextVector3(float min = 0, float max = 1)` | 81 |  |
| `Vector3 OnUnitSphere()` | 84 | summary>单位球面上的随机点。</summary> |
| `Vector2 OnUnitCircle()` | 95 | summary>单位圆上的随机点。</summary> |

#### `YamaEngine.Core.MathConstants`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/MathUtils.cs:103`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float PI = MathF.PI` | 105 |  |
| `const float PI2 = MathF.PI * 2` | 106 |  |
| `const float PI_OVER_2 = MathF.PI / 2` | 107 |  |
| `const float PI_OVER_4 = MathF.PI / 4` | 108 |  |
| `const float DEG_TO_RAD = MathF.PI / 180.0f` | 109 |  |
| `const float RAD_TO_DEG = 180.0f / MathF.PI` | 110 |  |
| `const float EPSILON = 1e-6f` | 111 |  |
| `const float FLOAT_EPSILON = 1.1920929e-7f` | 112 |  |
| `const float INFINITY = float.PositiveInfinity` | 113 |  |

#### `YamaEngine.Core.MathUtils`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/MathUtils.cs:117`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Clamp(float value, float min, float max)` | 120 |  |
| `const float Rad2Deg = 180.0f / MathF.PI` | 124 | summary>弧度 → 角度系数（等效 180 / PI）。</summary> |
| `const float Deg2Rad = MathF.PI / 180.0f` | 127 | summary>角度 → 弧度系数（等效 PI / 180）。</summary> |
| `static float Clamp01(float value)` | 131 |  |
| `static int Clamp(int value, int min, int max)` | 134 |  |
| `static float Lerp(float a, float b, float t)` | 138 |  |
| `static Vector2 Lerp(Vector2 a, Vector2 b, float t)` | 141 |  |
| `static Vector3 Lerp(Vector3 a, Vector3 b, float t)` | 144 |  |
| `static Vector4 Lerp(Vector4 a, Vector4 b, float t)` | 147 |  |
| `static float InverseLerp(float a, float b, float value)` | 150 |  |
| `static float SmoothStep(float t)` | 155 |  |
| `static float SmootherStep(float t)` | 159 |  |
| `static float SmoothStep(float edge0, float edge1, float x)` | 162 |  |
| `static float Remap(float value, float inMin, float inMax, float outMin, float outMax)` | 169 |  |
| `static float Abs(float v)` | 174 |  |
| `static float Sign(float v)` | 178 |  |
| `static float Sqrt(float v)` | 182 |  |
| `static float NormalizeAngle(float degrees)` | 186 |  |
| `static float NormalizeRadian(float radians)` | 195 |  |
| `static float AngleBetween(Vector3 from, Vector3 to)` | 204 |  |
| `static float DistanceToSegment(Vector3 point, Vector3 a, Vector3 b)` | 213 | summary>点到线段的最近距离。对退化线段（a==b）安全：退化为点到点距离。</summary> |
| `static Quaternion Slerp(Quaternion a, Quaternion b, float t)` | 226 | summary>四元数球面插值。</summary> |
| `static float DistanceToAABB(Vector2 point, Vector2 min, Vector2 max)` | 232 | summary>2D 点到 AABB 的最近距离。</summary> |
| `static bool RayPlaneIntersection(Vector3 rayOrigin, Vector3 rayDir, Vector3 planePoint, Vector3 planeNormal, out float t)` | 240 | summary>射线与平面的交点。</summary> |
| `static bool PointInTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)` | 253 | summary>判断点是否在三角形内。退化三角形（共线/零面积）返回 false。</summary> |

#### `YamaEngine.Core.Easing`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/MathUtils.cs:276`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Linear(float t)` | 279 |  |
| `static float QuadIn(float t)` | 282 |  |
| `static float QuadOut(float t)` | 285 |  |
| `static float QuadInOut(float t)` | 288 |  |
| `static float CubicIn(float t)` | 291 |  |
| `static float CubicOut(float t)` | 294 |  |
| `static float CubicInOut(float t)` | 297 |  |
| `static float ExpoIn(float t)` | 301 |  |
| `static float ExpoOut(float t)` | 304 |  |
| `static float ElasticIn(float t)` | 307 |  |
| `static float ElasticOut(float t)` | 314 |  |
| `static float BounceOut(float t)` | 321 |  |

#### `YamaEngine.Core.HalfPrecision`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/MathUtils.cs:332`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>Float32 ↔ Float16 转换工具。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ushort FloatToHalf(float f)` | 335 |  |
| `static float HalfToFloat(ushort h)` | 357 |  |

#### `YamaEngine.Core.GeometryUtils`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/MathUtils.cs:373`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void ComputeAABB(Vector3[] vertices, out Vector3 min, out Vector3 max)` | 376 | summary>计算 AABB 包围盒。空数组抛出 ArgumentException（AABB 未定义）。</summary> |
| `static Vector3 AABBCenter(Vector3 min, Vector3 max)` | 390 | summary>AABB 中心。</summary> |
| `static Vector3 AABBExtents(Vector3 min, Vector3 max)` | 393 | summary>AABB 尺寸。</summary> |
| `static float BoundingSphereRadius(Vector3[] vertices)` | 396 | summary>包围球半径。</summary> |

#### `YamaEngine.Core.ColorUtils`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/MathUtils.cs:410`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector4 HSVToRGB(float h, float s, float v, float a = 1)` | 413 | summary>HSV → RGB。</summary> |
| `static Vector4 RGBToHSV(Vector4 rgb)` | 431 | summary>RGB → HSV。</summary> |
| `static Vector4 HexToRGB(uint hex)` | 451 | summary>十六进制颜色 → Vector4。</summary> |

### 源文件 `YamaEngine/Core/NativeContainers.cs`

该文件 495 行；下列 7 个类型声明。
文件级 using（4）：`System`, `System.Collections`, `System.Collections.Generic`, `System.Runtime.CompilerServices`

#### `YamaEngine.Core.NativeList`

- 类别：`public struct`
- 声明位置：`YamaEngine/Core/NativeContainers.cs:21`
- 继承/泛型尾缀：`<T> : IDisposable, IEnumerable<T>`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 最小化 GC 分配的动态数组。与 List<T> 功能相似但避免枚举器装箱。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NativeList(int capacity)` | 26 |  |
| `int Count` | 32 |  |
| `int Capacity` | 33 |  |
| `T this[int index]` | 35 |  |
| `void Add(T item)` | 52 |  |
| `void AddRange(ReadOnlySpan<T> items)` | 60 |  |
| `void RemoveAt(int index)` | 69 |  |
| `bool Remove(T item)` | 77 |  |
| `int IndexOf(T item)` | 85 |  |
| `bool Contains(T item)` | 88 |  |
| `void Clear()` | 90 |  |
| `Span<T> AsSpan()` | 98 |  |
| `T[] ToArray()` | 100 |  |
| `void Dispose()` | 116 |  |
| `Enumerator GetEnumerator()` | 120 |  |

#### `YamaEngine.Core.Enumerator`

- 类别：`public struct`
- 声明位置：`YamaEngine/Core/NativeContainers.cs:124`
- 继承/泛型尾缀：`: IEnumerator<T>`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `T Current` | 130 |  |
| `bool MoveNext()` | 132 |  |
| `void Reset()` | 133 |  |
| `void Dispose()` | 134 |  |

#### `YamaEngine.Core.SmallBuffer`

- 类别：`public struct`
- 声明位置：`YamaEngine/Core/NativeContainers.cs:143`
- 继承/泛型尾缀：`<T> : IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 存储小数据量的小型数组。在栈上分配固定大小缓冲区，超出后才堆分配。 / 避免小列表的 GC 分配。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SmallBuffer(ReadOnlySpan<T> initial) : this()` | 152 |  |
| `int Count` | 158 |  |
| `T this[int index]` | 160 |  |
| `void Add(T item)` | 179 |  |
| `void Clear()` | 201 |  |
| `void Dispose()` | 202 |  |

#### `YamaEngine.Core.RingBuffer`

- 类别：`public struct`
- 声明位置：`YamaEngine/Core/NativeContainers.cs:218`
- 继承/泛型尾缀：`<T>`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 定长环形缓冲区。适用于音频缓冲区、历史记录、帧缓存等场景。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RingBuffer(int capacity)` | 225 |  |
| `int Count` | 234 |  |
| `int Capacity` | 235 |  |
| `bool IsFull` | 236 |  |
| `bool IsEmpty` | 237 |  |
| `void Enqueue(T item)` | 240 |  |
| `T Dequeue()` | 249 |  |
| `bool TryDequeue(out T item)` | 259 |  |
| `T Peek()` | 266 |  |
| `void Clear()` | 272 |  |
| `T this[int index]` | 274 |  |

#### `YamaEngine.Core.SparseSet`

- 类别：`public struct`
- 声明位置：`YamaEngine/Core/NativeContainers.cs:289`
- 继承/泛型尾缀：`<T> : IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 稀疏集（Dense+Sparse 双数组）。ECS Archetype 的核心数据结构。 / 支持 O(1) 的增删查和紧凑迭代。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SparseSet(int maxSparse = 64)` | 296 |  |
| `int Count` | 306 |  |
| `int Capacity` | 307 |  |
| `bool Has(int externalId)` | 309 |  |
| `ref T Get(int externalId)` | 316 |  |
| `bool TryGet(int externalId, out T value)` | 322 |  |
| `void Add(int externalId, in T value)` | 333 |  |
| `bool Remove(int externalId)` | 354 |  |
| `void Clear()` | 375 |  |
| `void Dispose()` | 396 |  |
| `ReadOnlySpan<T> Values` | 399 |  |
| `ReadOnlySpan<int> IDs` | 400 |  |

#### `YamaEngine.Core.TokenList`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/NativeContainers.cs:409`
- 继承/泛型尾缀：`<T> : IEnumerable<T> where T : class`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 每个元素拥有唯一 Token（uint）的列表。适合资源句柄管理。 / 删除不会移动其他元素（用 nextFree 链表追踪空闲槽）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 418 |  |

#### `YamaEngine.Core.Token`

- 类别：`public struct`
- 声明位置：`YamaEngine/Core/NativeContainers.cs:420`
- 继承/泛型尾缀：`: IEquatable<Token>`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Id` | 422 |  |
| `uint Generation` | 423 |  |
| `bool Equals(Token other)` | 424 |  |
| `override bool Equals(object? obj)` | 425 |  |
| `override int GetHashCode()` | 426 |  |
| `static bool operator ==(Token a, Token b)` | 427 |  |
| `static bool operator !=(Token a, Token b)` | 428 |  |
| `Token Add(T item)` | 431 |  |
| `T? Get(Token token)` | 455 |  |
| `bool Remove(Token token)` | 463 |  |
| `void Clear()` | 480 |  |
| `IEnumerator<T> GetEnumerator()` | 488 |  |

### 源文件 `YamaEngine/Core/PngCodec.cs`

该文件 115 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.IO`, `System.IO.Compression`

#### `YamaEngine.Core.PngCodec`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/PngCodec.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / PNG 编码器（RGBA8，纯托管实现）。线程安全。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static byte[] EncodeRgba8(byte[] rgba, int width, int height)` | 20 | summary>编码 RGBA8 像素为标准 PNG 字节流。</summary> |
| `static void SaveRgba8(string filePath, byte[] rgba, int width, int height)` | 60 | summary>保存 RGBA8 数据为 PNG 文件。</summary> |

### 源文件 `YamaEngine/Core/SaveSystem.cs`

该文件 1214 行；下列 18 个类型声明。
文件级 using（10）：`System`, `System.Collections.Generic`, `System.IO`, `System.IO.Compression`, `System.Numerics`, `System.Text`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.ECS`, `YamaEngine.Networking`

#### `YamaEngine.Core.SaveFileHeader`

- 类别：`public struct`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 存档文件头。写入每个存档文件的开头，包含魔数、版本与元数据。 / 加载时先读取文件头进行校验与版本迁移。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const uint Magic = 0x41535953; // 'S','Y','S','A' little-endian` | 53 | summary>魔数，用于识别yama引擎存档文件（"SYSA" = Yama Save）</summary> |
| `int Version` | 55 | summary>存档格式版本号（用于向前兼容与迁移）</summary> |
| `long TimestampUtcTicks` | 57 | summary>存档创建时间戳（UTC Ticks）</summary> |
| `string LevelName` | 59 | summary>关卡/场景名称</summary> |
| `float PlayTimeSeconds` | 61 | summary>游戏内时长（秒）</summary> |
| `int EntityCount` | 63 | summary>实体数量</summary> |
| `long UncompressedLength` | 65 | summary>未压缩数据长度（用于解压校验）</summary> |
| `long CompressedLength` | 67 | summary>压缩后数据长度</summary> |
| `const int CurrentVersion = 3` | 70 | summary>当前存档格式版本</summary> |

#### `YamaEngine.Core.SaveSlotInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SlotIndex` | 80 | summary>槽位索引（0 起）</summary> |
| `string DisplayName = ""` | 82 | summary>存档显示名称</summary> |
| `string LevelName = ""` | 84 | summary>关卡名称</summary> |
| `DateTime CreatedAtLocal = DateTime.Now` | 86 | summary>创建时间（本地）</summary> |
| `DateTime LastSavedAtLocal = DateTime.Now` | 88 | summary>最后保存时间（本地）</summary> |
| `float PlayTimeSeconds` | 90 | summary>游戏内时长（秒）</summary> |
| `string ThumbnailPath = ""` | 92 | summary>缩略图路径（PNG，用于存档选择界面）</summary> |
| `int EntityCount` | 94 | summary>实体数量</summary> |
| `int SaveVersion` | 96 | summary>存档版本号</summary> |
| `bool IsEmpty = true` | 98 | summary>是否为空槽</summary> |

#### `YamaEngine.Core.ResourceReference`

- 类别：`public struct`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:106`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Guid` | 109 | summary>资产 GUID（字符串形式，与 AssetMeta.Guid 一致）</summary> |
| `string Path` | 111 | summary>资产路径（相对工程根，作为 GUID 缺失时的回退）</summary> |
| `string TypeName` | 113 | summary>资产类型名</summary> |
| `ResourceReference(string guid, string path, string typeName)` | 115 |  |

#### `YamaEngine.Core.EntitySnapshot`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:128`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 131 | summary>实体 ID</summary> |
| `string Name = ""` | 133 | summary>实体名称</summary> |
| `int ParentId = -1` | 135 | summary>父实体 ID（-1 = 无父级）</summary> |
| `List<ComponentSnapshot> Components = new()` | 137 | summary>组件数据：类型全名 -> 二进制负载</summary> |

#### `YamaEngine.Core.ComponentSnapshot`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:142`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TypeName = ""` | 145 | summary>组件类型全名</summary> |
| `byte[] Data = Array.Empty<byte>()` | 147 | summary>序列化后的二进制数据</summary> |

#### `YamaEngine.Core.WorldSnapshot`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:155`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<EntitySnapshot> Entities = new()` | 158 | summary>所有实体快照</summary> |
| `List<ResourceReference> Resources = new()` | 160 | summary>全局资源引用表（关卡资产、材质、网格等）</summary> |
| `Dictionary<string, string> GameVariables = new()` | 162 | summary>全局游戏变量（键值对）</summary> |
| `DateTime Timestamp = DateTime.UtcNow` | 164 | summary>快照时间戳</summary> |

#### `YamaEngine.Core.SaveSerializer`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:172`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 存档序列化器。负责在 WorldSnapshot 与二进制流之间转换。 / 采用紧凑二进制格式（非 JSON），并通过 Gzip 压缩减小体积。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static byte[] Serialize(WorldSnapshot snapshot)` | 177 | summary>将 WorldSnapshot 序列化为二进制字节数组。</summary> |
| `static WorldSnapshot Deserialize(byte[] data)` | 242 | summary>从二进制字节数组反序列化为 WorldSnapshot。</summary> |
| `static byte[] Compress(byte[] data)` | 300 | summary>使用 Gzip 压缩字节数据。</summary> |
| `static byte[] Decompress(byte[] compressed)` | 309 | summary>使用 Gzip 解压字节数据。</summary> |
| `static void WriteTransform(BitWriter writer, Vector3 pos, Quaternion rot,` | 324 | summary> |
| `static void ReadTransform(BitReader reader, out Vector3 pos, out Quaternion rot,` | 334 | summary>读取量化变换（与 WriteTransform 配对）。</summary> |

#### `YamaEngine.Core.ISaveMigrator`

- 类别：`public interface`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:349`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 存档版本迁移器。当存档版本低于当前版本时，按链式迁移逐步升级。 / 每个迁移器负责将“版本 N”升级到“版本 N+1”。

#### `YamaEngine.Core.SaveSlotManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:363`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 存档槽管理器。管理多个存档槽，提供异步保存/加载、槽位枚举、删除等操作。 / 所有文件操作基于一个根目录（如 Saves/）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SaveDirectory` | 366 | summary>存档根目录</summary> |
| `int MaxSlots = 20` | 368 | summary>最大槽位数</summary> |
| `bool IsBusy` | 370 | summary>是否正在保存/加载（用于 UI 反馈）</summary> |
| `event Action<int>? OnSaveCompleted` | 372 | summary>保存完成事件</summary> |
| `event Action<int, WorldSnapshot?>? OnLoadCompleted` | 374 | summary>加载完成事件</summary> |
| `SaveSlotManager(string saveDirectory)` | 380 | param name="saveDirectory">存档根目录（自动创建）</param> |
| `void RegisterMigrator(ISaveMigrator migrator)` | 387 | summary>注册版本迁移器。</summary> |
| `string GetSlotPath(int slot)` | 390 | summary>获取槽位文件路径。</summary> |
| `string GetSlotMetaPath(int slot)` | 392 | summary>获取槽位元数据路径。</summary> |
| `List<SaveSlotInfo> EnumerateSlots()` | 395 | summary>枚举所有槽位信息。</summary> |
| `async Task SaveAsync(int slot, EntityComponentSystem ecs, string levelName,` | 419 | summary> |
| `async Task<WorldSnapshot?> LoadAsync(int slot)` | 439 | summary> |
| `void DeleteSlot(int slot)` | 457 | summary>删除指定槽位的存档。</summary> |

#### `YamaEngine.Core.ReplayFrame`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:639`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 回放帧。记录某一帧的关键状态（实体变换 + 关键标志）。 / 支持完整帧与差量帧两种模式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Frame` | 642 | summary>帧序号</summary> |
| `float Time` | 644 | summary>时间戳（秒）</summary> |
| `bool IsKeyframe` | 646 | summary>是否为关键帧（完整状态，非差量）</summary> |
| `Dictionary<int, byte[]> EntityStates = new()` | 648 | summary>实体变换记录（实体Id -> 位置/旋转位流）</summary> |
| `List<int> SpawnedEntities = new()` | 650 | summary>本帧新增的实体（首次出现）</summary> |
| `List<int> RemovedEntities = new()` | 652 | summary>本帧移除的实体</summary> |
| `List<string> Events = new()` | 654 | summary>本帧触发的关键事件（如击杀、得分）</summary> |

#### `YamaEngine.Core.ReplayMetadata`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:660`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 回放元数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 663 | summary>回放名称</summary> |
| `string LevelName = ""` | 665 | summary>关卡名称</summary> |
| `DateTime RecordedAt = DateTime.UtcNow` | 667 | summary>录制时间</summary> |
| `int TotalFrames` | 669 | summary>总帧数</summary> |
| `float Duration` | 671 | summary>总时长（秒）</summary> |
| `float RecordFrameRate = 30f` | 673 | summary>录制帧率（FPS）</summary> |
| `int FocusPlayerId = -1` | 675 | summary>关注的玩家实体 ID（高亮视角）</summary> |
| `List<string> Players = new()` | 677 | summary>参与玩家列表</summary> |

#### `YamaEngine.Core.ReplayRecorder`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:684`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 回放录制器。每帧捕获关键状态，采用差量编码压缩： / 每隔 N 帧记录一个完整关键帧，其余帧仅记录变化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FrameRate = 30f` | 687 | summary>录制帧率</summary> |
| `int KeyframeInterval = 60` | 689 | summary>关键帧间隔（每 N 帧一个完整帧）</summary> |
| `ReplayMetadata Metadata = new()` | 691 | summary>元数据</summary> |
| `bool IsRecording` | 693 | summary>是否正在录制</summary> |
| `int FrameCount` | 705 | summary>已录制帧数。</summary> |
| `void StartRecording(string levelName, int focusPlayerId = -1)` | 708 | summary>开始录制。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 725 | summary>每帧更新：按帧率采样 ECS 状态。</summary> |
| `ReplayData StopRecording()` | 780 | summary>停止录制并返回完整回放数据。</summary> |

#### `YamaEngine.Core.ReplayData`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:797`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>完整回放数据（元数据 + 所有帧）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReplayMetadata Metadata = new()` | 800 | summary>元数据</summary> |
| `List<ReplayFrame> Frames = new()` | 802 | summary>所有帧</summary> |

#### `YamaEngine.Core.ReplayPlaybackState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:806`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>回放播放状态。</summary>

#### `YamaEngine.Core.ReplayPlayer`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:821`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 回放播放器。支持前进/暂停/后退/跳转，逐帧驱动 ECS 还原状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReplayData? Data` | 824 | summary>回放数据</summary> |
| `ReplayPlaybackState State = ReplayPlaybackState.Stopped` | 826 | summary>当前播放状态</summary> |
| `int CurrentFrame` | 828 | summary>当前帧索引</summary> |
| `float PlaybackSpeed = 1f` | 830 | summary>播放速度（1.0 = 正常，-1.0 = 倒放）</summary> |
| `int FocusPlayerId = -1` | 832 | summary>关注的玩家实体 ID（高亮视角）</summary> |
| `event Action? OnPlaybackFinished` | 834 | summary>播放完成事件</summary> |
| `void Load(ReplayData data)` | 840 | summary>加载回放数据并准备播放。</summary> |
| `void Play()` | 849 | summary>开始播放。</summary> |
| `void Pause()` | 856 | summary>暂停。</summary> |
| `void Stop()` | 859 | summary>停止并重置到开头。</summary> |
| `void StepForward()` | 867 | summary>逐帧步进（前进一帧）。</summary> |
| `void StepBackward()` | 879 | summary>逐帧步进（后退一帧，需从最近关键帧重建）。</summary> |
| `void Seek(int frameIndex)` | 889 | summary>跳转到指定帧。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 897 | summary>每帧更新：按播放速度推进帧索引。</summary> |
| `Vector3 GetFocusPosition()` | 962 | summary>获取关注玩家在当前帧的位置（用于摄像机跟随/高亮）。</summary> |

#### `YamaEngine.Core.ReplayExporter`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:980`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 回放导出器。将回放导出为视频序列帧（PNG 图片序列）， / 供外部工具合成视频（如 FFmpeg）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string OutputDirectory` | 983 | summary>导出根目录</summary> |
| `int Width = 1920` | 985 | summary>导出分辨率宽</summary> |
| `int Height = 1080` | 987 | summary>导出分辨率高</summary> |
| `ReplayExporter(string outputDirectory)` | 989 |  |
| `async Task ExportAsync(ReplayData data, Func<int, byte[]> frameRenderer)` | 1001 | summary> |

#### `YamaEngine.Core.ReplayHighlighter`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:1114`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 回放高亮器。在回放播放时高亮关注玩家的动作， / 可叠加视觉特效（描边、轨迹、事件标记）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FocusPlayerId = -1` | 1117 | summary>关注的玩家实体 ID</summary> |
| `bool Enabled = true` | 1119 | summary>是否启用高亮</summary> |
| `Vector3 HighlightColor = new(1f, 0.8f, 0.2f)` | 1121 | summary>高亮颜色</summary> |
| `readonly List<Vector3> TrailPoints = new()` | 1123 | summary>轨迹点缓存（关注玩家历史位置）</summary> |
| `int MaxTrailPoints = 300` | 1125 | summary>最大轨迹点数</summary> |
| `void Update(ReplayPlayer player)` | 1128 | summary>每帧更新：记录关注玩家位置到轨迹。</summary> |
| `List<string> GetCurrentEvents(ReplayPlayer player)` | 1141 | summary>获取当前帧应高亮的事件列表。</summary> |
| `void ClearTrail()` | 1149 | summary>清空轨迹。</summary> |

#### `YamaEngine.Core.SaveReplaySystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/SaveSystem.cs:1156`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 存档与回放系统总管。作为引擎子系统统一持有存档管理器、录制器与播放器。 / 由 EngineCore 创建并注册到系统列表。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1159 | summary>系统名称</summary> |
| `SaveSlotManager SaveSlots` | 1162 | summary>存档槽管理器</summary> |
| `ReplayRecorder Recorder = new()` | 1164 | summary>回放录制器</summary> |
| `ReplayPlayer Player = new()` | 1166 | summary>回放播放器</summary> |
| `ReplayHighlighter Highlighter = new()` | 1168 | summary>回放高亮器</summary> |
| `EntityComponentSystem? ECS` | 1170 | summary>ECS 引用</summary> |
| `SaveReplaySystem(string saveDirectory)` | 1173 | param name="saveDirectory">存档根目录</param> |
| `void BindECS(EntityComponentSystem ecs)` | 1179 | summary>绑定 ECS。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 1182 | summary>每帧更新：驱动录制与播放。</summary> |
| `void StartRecording(string levelName, int focusPlayerId = -1)` | 1190 | summary>开始录制回放。</summary> |
| `ReplayData StopRecording()` | 1194 | summary>停止录制并保存回放到文件。</summary> |
| `void PlayReplay(ReplayData data)` | 1197 | summary>开始播放回放。</summary> |
| `Task SaveGameAsync(int slot, string levelName, float playTime,` | 1204 | summary>异步保存到指定槽位。</summary> |
| `Task<WorldSnapshot?> LoadGameAsync(int slot)` | 1212 | summary>异步从指定槽位加载。</summary> |

### 源文件 `YamaEngine/Core/SerializationSystem.cs`

该文件 452 行；下列 8 个类型声明。
文件级 using（3）：`System`, `System.Runtime.CompilerServices`, `System.Text`

#### `YamaEngine.Core.SerializedType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/SerializationSystem.cs:7`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.SerializedField`

- 类别：`public struct`
- 声明位置：`YamaEngine/Core/SerializationSystem.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name; public SerializedType Type` | 18 |  |
| `object? Value; public int ArrayLength` | 19 |  |
| `List<SerializedField>? Fields, Children` | 20 |  |

#### `YamaEngine.Core.BinarySerializer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/SerializationSystem.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：49
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Offset` | 31 |  |
| `int Capacity` | 32 |  |
| `void Reset()` | 57 |  |
| `void WriteBool(bool v)` | 61 |  |
| `void WriteByte(byte v)` | 62 |  |
| `void WriteSByte(sbyte v)` | 63 |  |
| `void WriteShort(short v)` | 64 |  |
| `void WriteUShort(ushort v)` | 65 |  |
| `void WriteInt(int v)` | 70 |  |
| `void WriteUInt(uint v)` | 71 |  |
| `void WriteLong(long v)` | 76 |  |
| `void WriteULong(ulong v)` | 77 |  |
| `void WriteFloat(float v)` | 82 |  |
| `void WriteDouble(double v)` | 83 |  |
| `void WriteDecimal(decimal v)` | 84 |  |
| `void WriteString(string? v)` | 86 |  |
| `void WriteBytes(byte[] v)` | 96 |  |
| `void WriteSpan(ReadOnlySpan<byte> v)` | 103 |  |
| `void WriteVector3(System.Numerics.Vector3 v)` | 110 |  |
| `void WriteVector4(System.Numerics.Vector4 v)` | 111 |  |
| `void WriteQuaternion(System.Numerics.Quaternion v)` | 112 |  |
| `void WriteMatrix4x4(System.Numerics.Matrix4x4 m)` | 113 |  |
| `void WriteType(SerializedType t)` | 121 |  |
| `void WriteObject(object? obj)` | 123 |  |
| `bool ReadBool()` | 157 |  |
| `byte ReadByte()` | 158 |  |
| `sbyte ReadSByte()` | 159 |  |
| `ushort ReadUShort()` | 160 |  |
| `short ReadShort()` | 165 |  |
| `uint ReadUInt()` | 166 |  |
| `int ReadInt()` | 171 |  |
| `ulong ReadULong()` | 172 |  |
| `long ReadLong()` | 177 |  |
| `float ReadFloat()` | 178 |  |
| `double ReadDouble()` | 179 |  |
| `decimal ReadDecimal()` | 180 |  |
| `string ReadString()` | 196 |  |
| `byte[] ReadBytes()` | 205 |  |
| `object? ReadObject()` | 214 |  |
| `void WriteIntArray(int[] arr)` | 246 |  |
| `int[] ReadIntArray()` | 253 |  |
| `void WriteFloatArray(float[] arr)` | 261 |  |
| `float[] ReadFloatArray()` | 267 |  |
| `void WriteStringArray(string[] arr)` | 275 |  |
| `string[] ReadStringArray()` | 281 |  |
| `byte[] Compress()` | 292 |  |
| `void Decompress(byte[] compressed)` | 300 |  |
| `void SaveToFile(string path)` | 335 |  |
| `void LoadFromFile(string path)` | 343 |  |

#### `YamaEngine.Core.JsonSerializerWrapper`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/SerializationSystem.cs:353`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Serialize<T>(T obj)` | 362 |  |
| `T? Deserialize<T>(string json)` | 363 |  |
| `byte[] SerializeBinary<T>(T obj)` | 365 |  |
| `T? DeserializeBinary<T>(byte[] data)` | 371 |  |

#### `YamaEngine.Core.CSVSerializer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/SerializationSystem.cs:378`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Serialize<T>(IEnumerable<T> objects) where T : class` | 380 |  |

#### `YamaEngine.Core.VersionedSerializer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/SerializationSystem.cs:401`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.SchemaVersion`

- 类别：`public struct`
- 声明位置：`YamaEngine/Core/SerializationSystem.cs:403`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void RegisterType<T>(int typeId)` | 410 |  |
| `void RegisterMigration(int fromVersion, Func<BinarySerializer, object?> migration)` | 411 |  |
| `void WriteHeader(BinarySerializer writer)` | 413 |  |
| `(int major, int minor, int patch) ReadHeader(BinarySerializer reader)` | 421 |  |
| `byte[] SaveWithHeader(Action<BinarySerializer> writeData)` | 428 |  |
| `object? LoadWithVersionCheck(byte[] data, int targetVersion)` | 436 |  |

#### `YamaEngine.Core.ReferenceEqualityComparer`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Core/SerializationSystem.cs:447`
- 继承/泛型尾缀：`: IEqualityComparer<object>`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly ReferenceEqualityComparer Instance = new()` | 449 |  |
| `new bool Equals(object? x, object? y)` | 450 |  |
| `int GetHashCode(object obj)` | 451 |  |

### 源文件 `YamaEngine/Core/SplinePath.cs`

该文件 341 行；下列 7 个类型声明。

#### `YamaEngine.Core.SplineType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/SplinePath.cs:3`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.SplineWrapMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/SplinePath.cs:4`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.SplineTangentMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/SplinePath.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.PathFollowMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/SplinePath.cs:6`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.SplinePoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Core/SplinePath.cs:8`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position, InTangent, OutTangent, UpVector` | 10 |  |
| `float Scale = 1f, Rotation` | 11 |  |
| `SplineTangentMode TangentMode = SplineTangentMode.Auto` | 12 |  |
| `SplinePoint(Vector3 p)` | 13 |  |

#### `YamaEngine.Core.Spline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/SplinePath.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SplineType Type` | 27 |  |
| `SplineWrapMode Wrap` | 28 |  |
| `bool Closed` | 29 |  |
| `int PointCount` | 30 |  |
| `int SegmentCount` | 31 |  |
| `float Length` | 32 |  |
| `SplinePoint GetPoint(int i)` | 34 |  |
| `int AddPoint(Vector3 pos)` | 36 |  |
| `void InsertPoint(int index, Vector3 pos)` | 43 |  |
| `void RemovePoint(int index)` | 51 |  |
| `void SetPoint(int index, Vector3 pos)` | 59 |  |
| `void Clear()` | 66 |  |
| `Vector3 EvaluatePosition(float t)` | 68 |  |
| `Vector3 EvaluateTangent(float t)` | 92 |  |
| `Vector3 EvaluateUpVector(float t)` | 113 |  |
| `Quaternion EvaluateRotation(float t)` | 121 |  |
| `Matrix4x4 EvaluateWorldMatrix(float t, Vector3 offset = default)` | 129 |  |
| `Vector3 EvaluateDistanceAlong(float distance)` | 136 |  |
| `float FindClosestPoint(Vector3 worldPos, int samples = 50)` | 142 |  |
| `(Vector3 position, Vector3 tangent, float curvature) EvaluateCurvature(float t)` | 167 |  |
| `SplinePoint[] GetPoints()` | 177 |  |

#### `YamaEngine.Core.SplinePathFollower`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/SplinePath.cs:294`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Spline Spline = new(); public float Speed = 1f, Progress` | 296 |  |
| `PathFollowMode Mode = PathFollowMode.PositionOnly` | 297 |  |
| `Vector3 Offset; public bool FollowRotation = true` | 298 |  |
| `bool PingPong, Loop, AutoStart = true` | 299 |  |
| `float SmoothRotation = 0.5f` | 300 |  |
| `event Action? OnPathComplete, OnWaypointReached, OnLoop` | 302 |  |
| `void Update(float dt, ref Vector3 position, ref Quaternion rotation)` | 304 |  |
| `void Start()` | 337 |  |
| `void Stop()` | 338 |  |
| `void Reset(float progress = 0)` | 339 |  |
| `void Reverse()` | 340 |  |

### 源文件 `YamaEngine/Core/ThreadPoolManager.cs`

该文件 244 行；下列 3 个类型声明。
文件级 using（2）：`System.Collections.Concurrent`, `System.Diagnostics`

#### `YamaEngine.Core.ThreadPoolManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/ThreadPoolManager.cs:12`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / Managed thread pool for parallel task execution in the engine. / Separates game tasks from .NET ThreadPool to avoid starvation of

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int WorkerCount` | 24 | summary>Number of worker threads.</summary> |
| `int TotalScheduled` | 27 | summary>Total tasks scheduled since creation.</summary> |
| `int TotalCompleted` | 30 | summary>Total tasks completed since creation.</summary> |
| `int PendingCount` | 33 | summary>Approximate number of pending tasks.</summary> |
| `ThreadPoolManager(int? threadCount = null)` | 37 | summary>Create a thread pool with optimal thread count.</summary> |
| `TaskHandle Schedule(Func<object?> action, string? name = null, int priority = 0)` | 57 | summary>Schedule a task with normal priority.</summary> |
| `System.Threading.Tasks.Task<object?> ScheduleAsync(Func<object?> action, string? name = null, int priority = 0)` | 75 | summary>Schedule a task and return a Task that completes when it finishes.</summary> |
| `TaskHandle[] ScheduleBatch(IEnumerable<Func<object?>> actions, string? batchName = null)` | 95 | summary>Schedule multiple independent tasks in parallel.</summary> |
| `void WaitAll(params TaskHandle[] handles)` | 107 | summary>Wait for all given handles to complete.</summary> |
| `event Action<Action>? OnMainThreadRequest` | 114 | summary>Run an action on the main thread (placeholder for dispatch pattern).</summary> |
| `void RunOnMainThread(Action action)` | 116 |  |
| `ThreadPoolStats GetStats()` | 168 |  |

#### `YamaEngine.Core.ThreadPoolStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Core/ThreadPoolManager.cs:176`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int WorkerCount` | 178 |  |
| `int Scheduled` | 179 |  |
| `int Completed` | 180 |  |
| `int Pending` | 181 |  |
| `override string ToString()` | 182 |  |
| `void Dispose()` | 188 |  |
| `TaskHandle Handle` | 203 |  |
| `Func<object?> Action` | 204 |  |
| `int Priority` | 205 |  |

#### `YamaEngine.Core.TaskHandle`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/ThreadPoolManager.cs:212`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary>Tracks a scheduled task's completion state.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 216 |  |
| `bool IsComplete` | 217 |  |
| `object? Result` | 218 |  |
| `Exception? Exception` | 219 |  |
| `void Wait()` | 224 | summary>Block until this task completes.</summary> |
| `bool Wait(int timeoutMs)` | 231 | summary>Wait with timeout in milliseconds.</summary> |
| `T GetResult<T>()` | 238 | summary>Get result, rethrowing if exception occurred.</summary> |

### 源文件 `YamaEngine/Core/Time.cs`

该文件 70 行；下列 1 个类型声明。

#### `YamaEngine.Core.Time`

- 类别：`public static class`
- 声明位置：`YamaEngine/Core/Time.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 全局时间访问静态类。统一封装对 <see cref="YamaEngine.Core.TimeManager"/> 的访问。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static TimeManager TimeManager` | 20 | summary>底层时间管理器实例。</summary> |
| `static float DeltaTime` | 23 | summary>当前帧与上一帧的时间差（受时间缩放影响）。</summary> |
| `static float UnscaledDeltaTime` | 26 | summary>不受时间缩放影响的原始帧时间差。</summary> |
| `static float FixedDelta` | 29 | summary>固定步进 DeltaTime（受时间缩放影响）。</summary> |
| `static double GameTime` | 32 | summary>当前游戏运行总时间（受时间缩放）。</summary> |
| `static double UnscaledTime` | 35 | summary>当前运行总时间（不受时间缩放）。</summary> |
| `static double RealTime` | 38 | summary>真实世界已流逝时间。</summary> |
| `static double Elapsed` | 41 | summary>已流逝时间（等价于 GameTime，便于习惯使用 Elapsed 的代码）。</summary> |
| `static ulong FrameCount` | 44 | summary>总帧数。</summary> |
| `static int FPS` | 47 | summary>当前 FPS。</summary> |
| `static float TimeScale` | 50 | summary>时间缩放系数（1.0 为正常速度）。</summary> |
| `static bool IsPaused` | 57 | summary>是否暂停（接受游戏时间推进）。</summary> |
| `static float FixedDeltaTime` | 64 | summary>固定步进时间步长（秒）。</summary> |

### 源文件 `YamaEngine/Core/TimeManager.cs`

该文件 352 行；下列 3 个类型声明。
文件级 using（2）：`System`, `System.Diagnostics`

#### `YamaEngine.Core.TimeManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Core/TimeManager.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 引擎时间管理器。提供帧率无关的时间访问和全局时间控制。 / 用法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static TimeManager Instance` | 25 |  |
| `float MaxDeltaTime` | 54 | summary>为防止长时间断点后的大跳跃，限制最大 DeltaTime（秒）。</summary> |
| `float FixedDeltaTime` | 57 | summary>固定步进时间步长（秒）。对应 Unity 的 Fixed Timestep。</summary> |
| `float DeltaTime` | 62 | summary>当前帧与上一帧的时间差（受时间缩放影响）。</summary> |
| `float UnscaledDeltaTime` | 65 | summary>不受时间缩放影响的原始帧时间差。</summary> |
| `float FixedDelta` | 68 | summary>固定步进的 DeltaTime（受时间缩放影响）。</summary> |
| `double GameTime` | 71 | summary>当前游戏运行总时间（受时间缩放）。</summary> |
| `double UnscaledTime` | 74 | summary>当前运行总时间（不受时间缩放）。</summary> |
| `double RealTime` | 77 | summary>真实世界已流逝时间。</summary> |
| `ulong FrameCount` | 80 | summary>总帧数。</summary> |
| `int FPS` | 83 | summary>当前 FPS。</summary> |
| `float TimeScale` | 86 | summary>时间缩放系数（1.0 为正常速度）。</summary> |
| `float FixedTimeScale` | 93 | summary>固定步进时间缩放系数。</summary> |
| `bool IsPaused` | 100 | summary>是否暂停。</summary> |
| `bool IsGamePaused` | 112 | summary>是否正在游戏中（不同于编辑器暂停）。</summary> |
| `double TimeSincePaused` | 115 | summary>自暂停以来的时间。</summary> |
| `void Reset()` | 130 |  |
| `void Update()` | 147 | summary>在每帧开始前调用。</summary> |
| `int GetFixedStepCount(ref float accumulator)` | 202 | summary> |
| `TimerHandle SetTimeout(Action callback, float delaySeconds)` | 228 | summary>创建一次性定时器。</summary> |
| `TimerHandle SetInterval(Action callback, float intervalSeconds)` | 249 | summary>创建重复定时器。</summary> |
| `void ClearTimer(TimerHandle handle)` | 266 | summary>取消定时器。</summary> |
| `void EditorStep(float deltaTime)` | 303 | summary>编辑器中使用，时间按需步进。</summary> |

#### `YamaEngine.Core.TimerEntry`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Core/TimeManager.cs:313`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TimerHandle Handle` | 315 |  |
| `Action? Callback` | 316 |  |
| `float RemainingTime` | 317 |  |
| `float Interval` | 318 |  |
| `bool IsRepeating` | 319 |  |

#### `YamaEngine.Core.TimerHandle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Core/TimeManager.cs:326`
- 继承/泛型尾缀：`: IEquatable<TimerHandle>`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Core`
- 源码注释摘要：summary> / 定时器句柄。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsValid` | 330 |  |
| `bool Equals(TimerHandle other)` | 331 |  |
| `override bool Equals(object? obj)` | 332 |  |
| `override int GetHashCode()` | 333 |  |
| `static bool operator ==(TimerHandle a, TimerHandle b)` | 349 |  |
| `static bool operator !=(TimerHandle a, TimerHandle b)` | 350 |  |

### 源文件 `YamaEngine/Core/WorldSystemsBootstrap.cs`

该文件 1045 行；下列 7 个类型声明。
文件级 using（10）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.InteropServices`, `YamaEngine.Audio`, `YamaEngine.Input`, `YamaEngine.MicroCluster`, `YamaEngine.RHI`, `YamaEngine.Rendering`, `YamaEngine.Scripting`

#### `YamaEngine.Core.GraphicsAPI`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/WorldSystemsBootstrap.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.PhysicsEngineType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/WorldSystemsBootstrap.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.ScriptBackend`

- 类别：`public enum`
- 声明位置：`YamaEngine/Core/WorldSystemsBootstrap.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Core`

#### `YamaEngine.Core.BootstrapConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/WorldSystemsBootstrap.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GraphicsAPI GraphicsAPI` | 70 | summary>图形API选择</summary> |
| `int WindowWidth` | 73 | summary>窗口宽度 (像素)</summary> |
| `int WindowHeight` | 76 | summary>窗口高度 (像素)</summary> |
| `bool Fullscreen` | 79 | summary>是否全屏</summary> |
| `ulong MaxTextureMemory` | 82 | summary>最大纹理内存 (MB)</summary> |
| `ulong MaxBufferMemory` | 85 | summary>最大GPU缓冲内存 (MB)</summary> |
| `int VSyncMode` | 88 | summary>垂直同步模式 (0=关闭, 1=半垂直同步, 2=垂直同步)</summary> |
| `bool EnableMicroCluster` | 94 | summary>是否启用MicroCluster虚拟几何系统</summary> |
| `int MicroClusterClusterMaxTriangles` | 97 | summary>MicroCluster集群最大三角形数</summary> |
| `int MicroClusterVisibilityBufferSize` | 100 | summary>MicroCluster可见性缓冲区大小 (MB)</summary> |
| `bool EnableProbeField` | 106 | summary>是否启用ProbeField全局光照系统</summary> |
| `float ProbeFieldSurfaceCacheScale` | 109 | summary>ProbeField表面缓存分辨率倍数</summary> |
| `int ProbeFieldMaxBounces` | 112 | summary>ProbeField光线追踪最大弹射次数</summary> |
| `bool EnableAudio` | 118 | summary>是否启用音频系统</summary> |
| `int AudioSampleRate` | 121 | summary>音频采样率</summary> |
| `int AudioBufferSize` | 124 | summary>音频缓冲区大小 (帧数)</summary> |
| `PhysicsEngineType PhysicsEngine` | 130 | summary>物理引擎类型</summary> |
| `float PhysicsFixedTimestep` | 133 | summary>物理模拟固定步长 (秒)</summary> |
| `int PhysicsMaxSubSteps` | 136 | summary>物理子步进最大次数</summary> |
| `ScriptBackend ScriptBackend` | 142 | summary>脚本后端类型</summary> |
| `bool ScriptHotReload` | 145 | summary>脚本热重载是否启用</summary> |
| `bool EnableAdaptiveQuality` | 151 | summary>是否启用自适应画质</summary> |
| `bool EnableNeuralSuperResolution` | 154 | summary>是否启用神经超分辨率</summary> |
| `int SuperResolutionQuality` | 157 | summary>超分辨率质量模式 (0=质量优先, 1=平衡, 2=性能优先)</summary> |
| `bool EnableDebugLayer` | 160 | summary>是否启用调试层</summary> |
| `int GPUValidationLevel` | 163 | summary>GPU验证层级别</summary> |
| `int RenderThreadMode` | 166 | summary>渲染线程模式 (0=单线程, 1=多线程, 2=自动)</summary> |
| `string ApplicationName` | 169 | summary>应用程序名称 (用于GPU调试标记)</summary> |

#### `YamaEngine.Core.SubsystemInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/Core/WorldSystemsBootstrap.cs:175`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 178 | summary>子系统名称</summary> |
| `string TypeName` | 181 | summary>子系统类型</summary> |
| `bool IsInitialized` | 184 | summary>是否成功初始化</summary> |
| `TimeSpan InitDuration` | 187 | summary>初始化耗时</summary> |
| `long EstimatedMemoryUsage` | 190 | summary>估计内存占用 (字节)</summary> |
| `string? ErrorMessage` | 193 | summary>错误信息 (初始化失败时)</summary> |
| `override string ToString()` | 195 |  |

#### `YamaEngine.Core.SubsystemDependency`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Core/WorldSystemsBootstrap.cs:214`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SubsystemName` | 216 |  |
| `string[] DependsOn` | 217 |  |
| `int InitializeOrder` | 218 |  |
| `int Order` | 220 |  |

#### `YamaEngine.Core.WorldSystemsBootstrap`

- 类别：`public class`
- 声明位置：`YamaEngine/Core/WorldSystemsBootstrap.cs:227`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static WorldSystemsBootstrap? GetCurrentBootstrap()` | 237 | summary> |
| `BootstrapConfig? GetConfig()` | 250 | summary> |
| `bool IsInitialized` | 290 | summary>是否已完成初始化</summary> |
| `bool MicroClusterEnabled` | 293 | summary>是否已启用MicroCluster</summary> |
| `bool ProbeFieldEnabled` | 296 | summary>是否已启用ProbeField</summary> |
| `static WorldSystemsBootstrap Initialize(BootstrapConfig config)` | 317 | summary> |
| `void Shutdown()` | 710 | summary> |
| `string ValidateDependencies()` | 824 | summary> |
| `string StartupDiagnostics()` | 898 | summary> |
| `RHIDevice? GetRHIDevice()` | 1001 | summary>获取RHI设备</summary> |
| `SwapChain? GetSwapChain()` | 1004 | summary>获取交换链</summary> |
| `RenderGraph? GetRenderGraph()` | 1007 | summary>获取渲染图</summary> |
| `SceneRendererReal? GetSceneRenderer()` | 1010 | summary>获取场景渲染器</summary> |
| `WorldRenderer? GetWorldRenderer()` | 1013 | summary>获取世界渲染器</summary> |
| `WorldRenderPipeline? GetWorldRenderPipeline()` | 1016 | summary>获取世界渲染管线</summary> |
| `MaterialLibrary? GetMaterialLibrary()` | 1019 | summary>获取材质库</summary> |
| `TerrainRenderer? GetTerrainRenderer()` | 1022 | summary>获取地形渲染器</summary> |
| `AudioSystem? GetAudioSystem()` | 1025 | summary>获取音频系统</summary> |
| `PhysicsSystem? GetPhysicsSystem()` | 1028 | summary>获取物理系统</summary> |
| `InputSystem? GetInputSystem()` | 1031 | summary>获取输入系统</summary> |
| `UISystem? GetUISystem()` | 1034 | summary>获取UI系统</summary> |
| `ScriptEngine? GetScriptEngine()` | 1037 | summary>获取脚本引擎</summary> |
| `GameInstance? GetGameInstance()` | 1040 | summary>获取游戏实例</summary> |
| `IReadOnlyList<SubsystemInfo> GetSubsystemInfos()` | 1043 | summary>获取所有子系统信息</summary> |

