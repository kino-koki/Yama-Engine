# API 参考 · YamaEditor

> 源码目录 `YamaEditor` 下 20 个 C# 文件、52 个类型声明、328 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 20 |
| 类型声明 | 52 |
| 公开/受保护成员 | 328 |
| 带 XML/行注释的类型 | 20 |
| 源码行数（含注释与空行） | 6056 |
| 涉及命名空间 | 4 |

---

## 本组命名空间

- `YamaEditor.Pages` — 23 个类型
- `YamaEditor.Controls` — 14 个类型
- `YamaEditor` — 10 个类型
- `YamaEditor.Dialogs` — 5 个类型

## 类型与成员

### 源文件 `YamaEditor/App.xaml.cs`

该文件 172 行；下列 1 个类型声明。
文件级 using（10）：`Microsoft.UI.Xaml`, `System`, `System.Diagnostics`, `YamaEngine.Assets`, `YamaEngine.Config`, `YamaEngine.Core`, `YamaEngine.Core.GizmoMode = GizmoMode`, `YamaEngine.ECS`, `YamaEngine.Editor`, `YamaEngine.Projects`

#### `YamaEditor.App`

- 类别：`public partial class`
- 声明位置：`YamaEditor/App.xaml.cs:14`
- 继承/泛型尾缀：`: Application`
- 公开/受保护成员：10
- 命名空间：`YamaEditor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static EngineHost Engine` | 16 |  |
| `static EditorState State` | 17 |  |
| `static CommandRegistry Commands` | 18 |  |
| `static EngineSystems Systems` | 19 |  |
| `static EngineScene CurrentScene` | 20 |  |
| `static PieIntegration? Pie` | 23 |  |
| `Window MainWindow` | 26 |  |
| `App()` | 28 |  |
| `override void OnLaunched(LaunchActivatedEventArgs args)` | 39 |  |
| `static void UseProject(YamaProject project)` | 142 |  |

### 源文件 `YamaEditor/Controls/EditorShaderCompiler.cs`

该文件 88 行；下列 4 个类型声明。
文件级 using（5）：`System`, `System.Diagnostics`, `System.IO`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEditor.Controls.EditorShaderCompiler`

- 类别：`internal static class`
- 声明位置：`YamaEditor/Controls/EditorShaderCompiler.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEditor.Controls`
- 源码注释摘要：summary> / 编辑器共享着色器编译器 —— DXC (HLSL→SPIR-V)。 / 所有编辑器渲染器共享同一个编译器实例与磁盘缓存。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string PassthroughVS = @"` | 24 |  |

#### `YamaEditor.Controls.VSInput`

- 类别：`internal struct`
- 声明位置：`YamaEditor/Controls/EditorShaderCompiler.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEditor.Controls`

#### `YamaEditor.Controls.VSOutput`

- 类别：`internal struct`
- 声明位置：`YamaEditor/Controls/EditorShaderCompiler.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEditor.Controls`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string PassthroughFS = @"` | 47 |  |

#### `YamaEditor.Controls.VSOutput`

- 类别：`internal struct`
- 声明位置：`YamaEditor/Controls/EditorShaderCompiler.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEditor.Controls`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RHIShaderBytecode Compile(string hlsl, string entryPoint, RHIShaderStage stage, string name)` | 61 | summary>编译任意 HLSL 片段（SM 6.0 → SPIR-V）。</summary> |
| `static RHIShaderBytecode PassthroughVertex()` | 81 | summary>直通 VS（NDC pos + color）。</summary> |
| `static RHIShaderBytecode PassthroughPixel()` | 85 | summary>直通 FS（color → SV_Target0）。</summary> |

### 源文件 `YamaEditor/Controls/EngineViewport.cs`

该文件 476 行；下列 3 个类型声明。
文件级 using（12）：`Microsoft.UI.Xaml`, `Microsoft.UI.Xaml.Controls`, `Microsoft.UI.Xaml.Input`, `System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Numerics`, `System.Runtime.InteropServices`, `Windows.System`, `YamaEngine.Core`, `YamaEngine.RHI`, `YamaEngine.RHI.Vulkan`

#### `YamaEditor.Controls.EngineViewport`

- 类别：`public sealed class`
- 声明位置：`YamaEditor/Controls/EngineViewport.cs:20`
- 继承/泛型尾缀：`: Control`
- 公开/受保护成员：19
- 命名空间：`YamaEditor.Controls`
- 源码注释摘要：summary> / 引擎视口控件 —— 基于 Vulkan 渲染后端。 / 提供相机控制、视口模式切换、统计叠加层、网格与 Gizmo 控制。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly DependencyProperty ShowGridProperty =` | 62 |  |
| `static readonly DependencyProperty ShowGizmosProperty =` | 66 |  |
| `static readonly DependencyProperty ShowStatsProperty =` | 70 |  |
| `static readonly DependencyProperty GizmoModeProperty =` | 74 |  |
| `static readonly DependencyProperty ViewportModeProperty =` | 78 |  |
| `bool ShowGrid` | 82 |  |
| `bool ShowGizmos` | 88 |  |
| `bool ShowStats` | 94 |  |
| `GizmoMode GizmoMode` | 100 |  |
| `ViewportMode ViewportMode` | 106 |  |
| `event EventHandler<ViewportClickEventArgs>? ActorClicked` | 113 |  |
| `event EventHandler? ViewportModeChanged` | 114 |  |
| `EngineViewport()` | 116 |  |
| `override void OnApplyTemplate()` | 123 |  |
| `void ProcessKeyboardInput(VirtualKey key, bool isDown)` | 290 |  |
| `void UpdateCameraMovement(float deltaTime)` | 296 |  |
| `void SetViewportMode(ViewportMode mode)` | 366 |  |
| `void RenderFrame()` | 391 |  |
| `void Cleanup()` | 438 |  |

#### `YamaEditor.Controls.ViewportMode`

- 类别：`public enum`
- 声明位置：`YamaEditor/Controls/EngineViewport.cs:452`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEditor.Controls`
- 源码注释摘要：summary> / 视口模式枚举 / /summary>

#### `YamaEditor.Controls.ViewportClickEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEditor/Controls/EngineViewport.cs:464`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：4
- 命名空间：`YamaEditor.Controls`
- 源码注释摘要：summary> / 视口点击事件参数 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float NormalizedX` | 466 |  |
| `float NormalizedY` | 467 |  |
| `bool Handled` | 468 |  |
| `ViewportClickEventArgs(float x, float y)` | 470 |  |

### 源文件 `YamaEditor/Controls/GridRenderer.cs`

该文件 347 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.RHI.Vulkan`

#### `YamaEditor.Controls.GridRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEditor/Controls/GridRenderer.cs:22`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEditor.Controls`
- 源码注释摘要：summary> / 编辑器无限网格渲染器 —— 在地平面 (Y=0) 绘制自适应网格。 / 包含主网格线（每 10 单位）、次网格线（每 1 单位）和坐标轴（X 红、Z 蓝）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float PosX, PosY;   // NDC 坐标` | 36 |  |
| `float ColorR, ColorG, ColorB` | 37 |  |
| `int VertexCount` | 111 | summary>当前网格顶点数（顶点数 = 线段数 * 2）。</summary> |
| `GridRenderer(VulkanDevice device)` | 113 |  |
| `void Initialize()` | 119 | summary>初始化渲染管线（PSO 使用 LineList 拓扑）。</summary> |
| `void UpdateGrid(ViewportCamera3D camera)` | 186 | summary> |
| `void Render(VulkanCommandList cmdList, RHIDescriptorHandle rtv, int viewportWidth, int viewportHeight)` | 300 | summary>在当前命令列表中渲染网格线。</summary> |
| `void Dispose()` | 336 |  |

### 源文件 `YamaEditor/Controls/GridSplitter.cs`

该文件 122 行；下列 1 个类型声明。
文件级 using（5）：`Microsoft.UI.Xaml`, `Microsoft.UI.Xaml.Controls`, `Microsoft.UI.Xaml.Input`, `Microsoft.UI.Xaml.Media`, `System`

#### `YamaEditor.Controls.GridSplitter`

- 类别：`public sealed class`
- 声明位置：`YamaEditor/Controls/GridSplitter.cs:17`
- 继承/泛型尾缀：`: ContentControl`
- 公开/受保护成员：2
- 命名空间：`YamaEditor.Controls`
- 源码注释摘要：summary> / WinUI 3 网格分割条（GridSplitter）。 / WinUI 3 未内置 GridSplitter（且 Border 为 sealed，无法直接派生），

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GridSplitter()` | 23 |  |
| `Brush? Background` | 43 | summary>分割条背景（转发给内部 Border）。</summary> |

### 源文件 `YamaEditor/Controls/MeshRenderer.cs`

该文件 636 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.RHI.Vulkan`

#### `YamaEditor.Controls.MeshRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEditor/Controls/MeshRenderer.cs:23`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：24
- 命名空间：`YamaEditor.Controls`
- 源码注释摘要：summary> / 3D 网格渲染器 —— 管理基本图元的生成与索引化渲染。 / 每帧将所有渲染项的顶点在 CPU 端变换到 NDC，合并为单个顶点/索引缓冲后一次绘制。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float PosX, PosY;       // NDC 坐标` | 37 |  |
| `float ColorR, ColorG, ColorB` | 38 |  |
| `Vector3 Position` | 45 |  |
| `Vector3 Color` | 46 |  |
| `LocalVertex[] Vertices = Array.Empty<LocalVertex>()` | 52 |  |
| `uint[] Indices = Array.Empty<uint>()` | 53 |  |
| `readonly int MeshId` | 59 |  |
| `readonly Matrix4x4 Model` | 60 |  |
| `readonly Vector3 TintColor` | 61 |  |
| `RenderItem(int meshId, Matrix4x4 model, Vector3 tint)` | 63 |  |
| `int RenderItemCount` | 146 | summary>当前帧渲染项数量。</summary> |
| `int MeshCount` | 149 | summary>已注册的网格数量。</summary> |
| `MeshRenderer(VulkanDevice device)` | 155 |  |
| `void Initialize()` | 160 |  |
| `int RegisterCube(string name, Vector3 size)` | 260 | summary>注册一个立方体网格，返回网格 ID。</summary> |
| `int RegisterSphere(string name, float radius, int segments)` | 324 | summary>注册一个球体网格。</summary> |
| `int RegisterPlane(string name, Vector2 size)` | 377 | summary>注册一个平面网格。</summary> |
| `int RegisterCylinder(string name, float radiusTop, float radiusBottom, float height, int segments)` | 395 | summary>注册一个圆柱体网格。</summary> |
| `int GetMeshId(string name)` | 467 | summary>按名称获取网格 ID。</summary> |
| `void ClearRenderItems()` | 477 | summary>清空当前帧的渲染项。</summary> |
| `void AddRenderItem(int meshId, Matrix4x4 model, Vector3 tint)` | 483 | summary>添加一个渲染项。</summary> |
| `void AddRenderItem(string meshName, Matrix4x4 model, Vector3 tint)` | 490 | summary>按网格名称添加渲染项。</summary> |
| `void Render(VulkanCommandList cmdList, RHIDescriptorHandle rtv,` | 504 | summary> |
| `void Dispose()` | 624 |  |

### 源文件 `YamaEditor/Controls/TriangleRenderer.cs`

该文件 257 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Diagnostics`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.RHI.Vulkan`

#### `YamaEditor.Controls.TriangleRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEditor/Controls/TriangleRenderer.cs:14`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEditor.Controls`
- 源码注释摘要：summary> / 简单的三角形渲染器 —— 用于验证 Vulkan 后端到编辑器视口的打通。 / 渲染一个彩色三角形，不依赖任何场景系统。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float PosX, PosY` | 28 |  |
| `float ColorR, ColorG, ColorB` | 29 |  |
| `TriangleRenderer(VulkanDevice device)` | 107 |  |
| `void Initialize()` | 113 | summary>初始化渲染资源：创建顶点缓冲和 PSO。</summary> |
| `void Render(VulkanCommandList cmdList, RHIDescriptorHandle rtv, int viewportWidth, int viewportHeight)` | 214 | summary>在当前命令列表中渲染三角形。</summary> |
| `void Dispose()` | 244 |  |

### 源文件 `YamaEditor/Controls/ViewportCamera3D.cs`

该文件 342 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEditor.Controls.ViewportCamera3D`

- 类别：`public sealed class`
- 声明位置：`YamaEditor/Controls/ViewportCamera3D.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEditor.Controls`
- 源码注释摘要：summary> / 编辑器视口 3D 相机 —— 管理相机位置、朝向、投影方式， / 并计算 View/Projection 矩阵供渲染管线使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 49 | summary>相机世界位置。</summary> |
| `Vector3 Target` | 56 | summary>目标点（轨道中心）。</summary> |
| `float Yaw` | 63 | summary>偏航角（弧度，绕 Y 轴）。</summary> |
| `float Pitch` | 70 | summary>俯仰角（弧度，绕 X 轴）。</summary> |
| `float FOV` | 77 | summary>视场角（弧度）。</summary> |
| `float AspectRatio` | 84 | summary>宽高比。</summary> |
| `float NearPlane` | 91 | summary>近裁剪面。</summary> |
| `float FarPlane` | 98 | summary>远裁剪面。</summary> |
| `float OrthoSize` | 105 | summary>正交模式下的半高尺寸。</summary> |
| `bool IsOrtho` | 112 | summary>是否使用正交投影。</summary> |
| `float OrbitDistance` | 119 | summary>轨道距离。</summary> |
| `Vector3 Forward` | 126 | summary>前方向（相机看向的方向）。</summary> |
| `Vector3 Right` | 132 | summary>右方向。</summary> |
| `Vector3 Up` | 135 | summary>上方向。</summary> |
| `Matrix4x4 ViewMatrix` | 138 | summary>View 矩阵（世界 → 相机空间）。</summary> |
| `Matrix4x4 ProjectionMatrix` | 148 | summary>Projection 矩阵（相机 → 裁剪空间）。</summary> |
| `Matrix4x4 ViewProjectionMatrix` | 158 | summary>View * Projection 组合矩阵。</summary> |
| `ViewportCamera3D()` | 168 | summary>构造函数。</summary> |
| `void Orbit(float deltaX, float deltaY)` | 212 | summary>轨道旋转（右键拖拽）。</summary> |
| `void Pan(float deltaX, float deltaY)` | 221 | summary>平移（中键拖拽）。</summary> |
| `void Zoom(float delta)` | 230 | summary>缩放（滚轮）。</summary> |
| `void Fly(Vector3 direction, float deltaTime, bool boost)` | 243 | summary>飞行移动（WASD + QE）。</summary> |
| `void LookFrom(string view)` | 257 | summary>设置预设视角。</summary> |
| `void Reset()` | 282 | summary>重置到默认位置。</summary> |
| `void SetViewportSize(int width, int height)` | 293 | summary>更新宽高比。</summary> |
| `Vector3 WorldToNDC(Vector3 worldPos)` | 304 | summary>世界坐标 → NDC 坐标。</summary> |
| `Vector2 WorldToScreen(Vector3 worldPos, int screenW, int screenH)` | 312 | summary>世界坐标 → 屏幕像素坐标。</summary> |
| `(Vector3 origin, Vector3 dir) ScreenToWorldRay(float screenX, float screenY, int screenW, int screenH)` | 321 | summary>屏幕像素 → 世界射线方向。</summary> |

### 源文件 `YamaEditor/Controls/ViewportSceneRenderer.cs`

该文件 480 行；下列 2 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.RHI.Vulkan`

#### `YamaEditor.Controls.ViewportSceneRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEditor/Controls/ViewportSceneRenderer.cs:21`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：15
- 命名空间：`YamaEditor.Controls`
- 源码注释摘要：summary> / 视口场景渲染器 —— 协调编辑器视口中所有可渲染元素的绘制。 / 渲染顺序：清除 → 三角形（验证） → 线框图元 → 网格 → 叠加层。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int DrawCalls` | 40 |  |
| `int LineCount` | 41 |  |
| `int TriangleCount` | 42 |  |
| `ViewportCamera3D Camera` | 45 | summary>视口相机。</summary> |
| `bool ShowGrid` | 48 | summary>是否显示网格。</summary> |
| `bool ShowTestTriangle` | 51 | summary>是否显示验证三角形。</summary> |
| `bool ShowTestCube` | 54 | summary>是否显示测试立方体。</summary> |
| `bool ShowGizmos` | 57 | summary>是否显示 Gizmo（预留接口，当前未实现渲染）。</summary> |
| `ViewportSceneRenderer(VulkanDevice device)` | 60 | summary>构造函数。</summary> |
| `void Initialize()` | 68 | summary>初始化所有渲染组件。</summary> |
| `void SetViewportSize(int width, int height)` | 100 | summary>更新视口尺寸。</summary> |
| `void Update(float deltaTime)` | 109 | summary>更新场景（每帧调用，在渲染前）。</summary> |
| `void Render(VulkanCommandList cmdList, RHIDescriptorHandle rtv)` | 132 | summary> |
| `string GetStatsString()` | 176 | summary>获取统计信息字符串。</summary> |
| `void Dispose()` | 181 |  |

#### `YamaEditor.Controls.WireframePrimitiveRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEditor/Controls/ViewportSceneRenderer.cs:199`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEditor.Controls`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float PosX, PosY;   // NDC` | 212 |  |
| `float ColorR, ColorG, ColorB` | 213 |  |
| `int VertexCount` | 280 |  |
| `WireframePrimitiveRenderer(VulkanDevice device)` | 282 |  |
| `void Initialize()` | 287 |  |
| `void AddCube(Vector3 center, Vector3 size, Vector3 color)` | 339 | summary>添加一个线框立方体。</summary> |
| `void Clear()` | 345 | summary>清空所有图元。</summary> |
| `void UpdateVertices(ViewportCamera3D camera)` | 352 | summary>更新顶点缓冲（CPU 变换到 NDC）。</summary> |
| `void Render(VulkanCommandList cmdList, RHIDescriptorHandle rtv, int viewportWidth, int viewportHeight)` | 440 |  |
| `void Dispose()` | 471 |  |

### 源文件 `YamaEditor/Core/EditorCore.cs`

该文件 527 行；下列 7 个类型声明。
文件级 using（13）：`System`, `System.Collections.Generic`, `System.Collections.ObjectModel`, `System.ComponentModel`, `System.Diagnostics`, `System.IO`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Text.Json`, `System.Threading.Tasks`, `System.Windows.Input`, `YamaEngine.Core`, `YamaEngine.Editor`

#### `YamaEditor.EngineScene`

- 类别：`public sealed class`
- 声明位置：`YamaEditor/Core/EditorCore.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEditor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 23 |  |
| `bool IsActive` | 24 |  |

#### `YamaEditor.EngineHost`

- 类别：`public sealed class`
- 声明位置：`YamaEditor/Core/EditorCore.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEditor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EditorEngineBridge? EngineBridge` | 46 | summary> |
| `bool IsInitialized` | 57 | summary>是否已初始化。</summary> |
| `void Initialize()` | 66 | summary> |
| `void Shutdown()` | 97 | summary> |
| `void CreateScene()` | 114 | summary> |
| `void OpenSceneDialog()` | 127 | summary> |
| `void SaveScene()` | 165 | summary> |
| `void SaveSceneAs()` | 187 | summary> |
| `void Undo()` | 213 | summary> |
| `void Redo()` | 234 | summary> |
| `void DeleteSelected()` | 255 | summary> |
| `void GenerateLOD()` | 281 | summary> |
| `void BakeLightmaps()` | 293 | summary> |
| `Guid Id` | 397 |  |
| `string Name` | 398 |  |
| `float[] Position` | 399 |  |
| `float[] Rotation` | 400 |  |
| `float[] Scale` | 401 |  |
| `string MeshAssetPath` | 402 |  |
| `bool IsVisible` | 403 |  |

#### `YamaEditor.CommandRegistry`

- 类别：`public sealed class`
- 声明位置：`YamaEditor/Core/EditorCore.cs:411`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEditor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Register(string name, ICommand command)` | 415 |  |
| `bool Execute(string name, object? parameter = null)` | 420 |  |

#### `YamaEditor.RelayCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEditor/Core/EditorCore.cs:432`
- 继承/泛型尾缀：`: ICommand`
- 公开/受保护成员：5
- 命名空间：`YamaEditor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)` | 437 |  |
| `event EventHandler? CanExecuteChanged` | 443 |  |
| `bool CanExecute(object? parameter)` | 444 |  |
| `void Execute(object? parameter)` | 445 |  |
| `void RaiseCanExecuteChanged()` | 446 |  |

#### `YamaEditor.EditorState`

- 类别：`public sealed class`
- 声明位置：`YamaEditor/Core/EditorCore.cs:453`
- 继承/泛型尾缀：`: INotifyPropertyChanged`
- 公开/受保护成员：8
- 命名空间：`YamaEditor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ObservableCollection<string> ConsoleMessages` | 461 |  |
| `string CurrentScenePath` | 463 |  |
| `string CurrentProjectPath` | 469 |  |
| `string CurrentProjectName` | 475 |  |
| `bool IsModified` | 481 |  |
| `YamaEngine.Core.GizmoMode GizmoMode` | 487 |  |
| `event PropertyChangedEventHandler? PropertyChanged` | 493 |  |
| `void LogMessage(string message)` | 495 |  |

#### `YamaEditor.BlenderInterop`

- 类别：`public static class`
- 声明位置：`YamaEditor/Core/EditorCore.cs:511`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEditor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Launch()` | 513 |  |
| `static Task ImportScene()` | 514 |  |
| `static Task SyncWithEngine()` | 515 |  |

#### `YamaEditor.PluginImporter`

- 类别：`public static class`
- 声明位置：`YamaEditor/Core/EditorCore.cs:522`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEditor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void ImportFromUnity()` | 524 |  |
| `static void ImportFromUnreal()` | 525 |  |

### 源文件 `YamaEditor/Dialogs/NewProjectDialog.xaml.cs`

该文件 150 行；下列 2 个类型声明。
文件级 using（4）：`Microsoft.UI.Xaml`, `Microsoft.UI.Xaml.Controls`, `System`, `Windows.Storage.Pickers`

#### `YamaEditor.Dialogs.NewProjectDialog`

- 类别：`public partial class`
- 声明位置：`YamaEditor/Dialogs/NewProjectDialog.xaml.cs:12`
- 继承/泛型尾缀：`: ContentDialog`
- 公开/受保护成员：12
- 命名空间：`YamaEditor.Dialogs`
- 源码注释摘要：summary> / New Project dialog for YamaEditor. / Allows creating new projects with templates and feature configuration.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ProjectName` | 16 |  |
| `string ProjectPath` | 17 |  |
| `string SelectedTemplate` | 18 |  |
| `bool EnablePhysicsFeature` | 19 |  |
| `bool EnableAudioFeature` | 20 |  |
| `bool EnableNetworkingFeature` | 21 |  |
| `bool EnableLocalizationFeature` | 22 |  |
| `bool EnableStreamingFeature` | 23 |  |
| `bool EnableFlowVFXFeature` | 24 |  |
| `NewProjectDialog()` | 28 |  |
| `NewProjectDialog(XamlRoot xamlRoot)` | 34 |  |
| `event EventHandler<NewProjectEventArgs>? ProjectCreated` | 119 |  |

#### `YamaEditor.Dialogs.NewProjectEventArgs`

- 类别：`public class`
- 声明位置：`YamaEditor/Dialogs/NewProjectDialog.xaml.cs:124`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：10
- 命名空间：`YamaEditor.Dialogs`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ProjectName` | 126 |  |
| `string ProjectPath` | 127 |  |
| `string Template` | 128 |  |
| `bool Physics` | 129 |  |
| `bool Audio` | 130 |  |
| `bool Networking` | 131 |  |
| `bool Localization` | 132 |  |
| `bool Streaming` | 133 |  |
| `bool FlowVFX` | 134 |  |
| `NewProjectEventArgs(string projectName, string projectPath, string template,` | 136 |  |

### 源文件 `YamaEditor/Dialogs/SettingsDialog.cs`

该文件 125 行；下列 3 个类型声明。
文件级 using（4）：`Microsoft.UI.Xaml`, `Microsoft.UI.Xaml.Controls`, `System`, `System.Collections.ObjectModel`

#### `YamaEditor.Dialogs.SettingsDialog`

- 类别：`public partial class`
- 声明位置：`YamaEditor/Dialogs/SettingsDialog.cs:12`
- 继承/泛型尾缀：`: ContentDialog`
- 公开/受保护成员：0
- 命名空间：`YamaEditor.Dialogs`
- 源码注释摘要：summary> / Settings dialog for YamaEditor. / Provides rendering, editor, and keyboard shortcut configuration.

#### `YamaEditor.Dialogs.ShortcutEntry`

- 类别：`public class`
- 声明位置：`YamaEditor/Dialogs/SettingsDialog.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：30
- 命名空间：`YamaEditor.Dialogs`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Action` | 18 |  |
| `string Shortcut` | 19 |  |
| `int ResolutionWidth` | 25 |  |
| `int ResolutionHeight` | 26 |  |
| `string QualityPresetName` | 27 |  |
| `string AAModeName` | 28 |  |
| `bool ShadowsEnabled` | 29 |  |
| `string ShadowQualityName` | 30 |  |
| `double ShadowDistanceValue` | 31 |  |
| `int ShadowCascadeCountValue` | 32 |  |
| `bool BloomEnabled` | 33 |  |
| `bool ToneMappingEnabled` | 34 |  |
| `bool SSREnabled` | 35 |  |
| `bool SSAOEnabled` | 36 |  |
| `bool DOFEnabled` | 37 |  |
| `bool MotionBlurEnabled` | 38 |  |
| `bool VignetteEnabled` | 39 |  |
| `bool FilmGrainEnabled` | 40 |  |
| `bool RTReflectionsEnabled` | 41 |  |
| `bool RTShadowsEnabled` | 42 |  |
| `bool RTGIEnabled` | 43 |  |
| `bool AutoSaveEnabled` | 46 |  |
| `int AutoSaveIntervalSeconds` | 47 |  |
| `int UndoHistoryLimitValue` | 48 |  |
| `bool GridVisible` | 49 |  |
| `double GridSizeValue` | 50 |  |
| `double GridSpacingValue` | 51 |  |
| `SettingsDialog()` | 55 |  |
| `SettingsDialog(XamlRoot xamlRoot)` | 62 |  |
| `event EventHandler<SettingsEventArgs>? SettingsApplied` | 115 |  |

#### `YamaEditor.Dialogs.SettingsEventArgs`

- 类别：`public class`
- 声明位置：`YamaEditor/Dialogs/SettingsDialog.cs:120`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：2
- 命名空间：`YamaEditor.Dialogs`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SettingsDialog Settings` | 122 |  |
| `SettingsEventArgs(SettingsDialog settings)` | 123 |  |

### 源文件 `YamaEditor/MainWindow.xaml.cs`

该文件 379 行；下列 1 个类型声明。
文件级 using（10）：`Microsoft.UI`, `Microsoft.UI.Xaml`, `Microsoft.UI.Xaml.Controls`, `Microsoft.UI.Xaml.Input`, `System`, `System.Diagnostics`, `Windows.System`, `YamaEditor.Controls`, `YamaEditor.Pages`, `YamaEngine.Core`

#### `YamaEditor.MainWindow`

- 类别：`public partial class`
- 声明位置：`YamaEditor/MainWindow.xaml.cs:18`
- 继承/泛型尾缀：`: Window`
- 公开/受保护成员：1
- 命名空间：`YamaEditor`
- 源码注释摘要：summary> / Yama Engine Editor 主窗口 —— 精简代码隐藏。 / 负责：窗口初始化、菜单命令分发、工具栏事件、状态栏更新、引擎 Tick 循环。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MainWindow()` | 25 |  |

### 源文件 `YamaEditor/Pages/ConsolePage.xaml.cs`

该文件 334 行；下列 5 个类型声明。
文件级 using（8）：`Microsoft.UI.Xaml`, `Microsoft.UI.Xaml.Controls`, `Microsoft.UI.Xaml.Controls.Primitives`, `Microsoft.UI.Xaml.Input`, `System`, `System.Collections.ObjectModel`, `System.ComponentModel`, `System.Runtime.CompilerServices`

#### `YamaEditor.Pages.ConsolePage`

- 类别：`public partial class`
- 声明位置：`YamaEditor/Pages/ConsolePage.xaml.cs:16`
- 继承/泛型尾缀：`: Page`
- 公开/受保护成员：0
- 命名空间：`YamaEditor.Pages`
- 源码注释摘要：summary> / Console page for YamaEditor. / Displays log messages with filtering, search, and context menu support.

#### `YamaEditor.Pages.LogLevel`

- 类别：`public enum`
- 声明位置：`YamaEditor/Pages/ConsolePage.xaml.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEditor.Pages`

#### `YamaEditor.Pages.LogEntry`

- 类别：`public class`
- 声明位置：`YamaEditor/Pages/ConsolePage.xaml.cs:28`
- 继承/泛型尾缀：`: INotifyPropertyChanged`
- 公开/受保护成员：10
- 命名空间：`YamaEditor.Pages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LogLevel Level` | 35 |  |
| `string Timestamp` | 46 |  |
| `string Category` | 47 |  |
| `string Message` | 48 |  |
| `Windows.UI.Color IconColor` | 50 |  |
| `event PropertyChangedEventHandler? PropertyChanged` | 59 |  |
| `ConsolePage()` | 83 |  |
| `void LogMessage(LogLevel level, string category, string message)` | 91 |  |
| `void ClearAll()` | 120 |  |
| `event EventHandler<FileOpenEventArgs>? FileOpenRequested` | 317 |  |

#### `YamaEditor.Pages.ConsoleRelayCommand`

- 类别：`internal class`
- 声明位置：`YamaEditor/Pages/ConsolePage.xaml.cs:320`
- 继承/泛型尾缀：`: System.Windows.Input.ICommand`
- 公开/受保护成员：4
- 命名空间：`YamaEditor.Pages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ConsoleRelayCommand(Action<object?> execute)` | 323 |  |
| `bool CanExecute(object? parameter)` | 324 |  |
| `void Execute(object? parameter)` | 325 |  |
| `event EventHandler? CanExecuteChanged` | 326 |  |

#### `YamaEditor.Pages.FileOpenEventArgs`

- 类别：`public class`
- 声明位置：`YamaEditor/Pages/ConsolePage.xaml.cs:329`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：2
- 命名空间：`YamaEditor.Pages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FilePath` | 331 |  |
| `FileOpenEventArgs(string filePath)` | 332 |  |

### 源文件 `YamaEditor/Pages/ContentBrowserPage.xaml.cs`

该文件 432 行；下列 3 个类型声明。
文件级 using（15）：`Microsoft.UI`, `Microsoft.UI.Xaml`, `Microsoft.UI.Xaml.Controls`, `Microsoft.UI.Xaml.Input`, `Microsoft.UI.Xaml.Media`, `System`, `System.Collections.Generic`, `System.Collections.ObjectModel`, `System.ComponentModel`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Runtime.CompilerServices`, `Windows.UI`, `YamaEngine.Assets`

#### `YamaEditor.Pages.ContentBrowserPage`

- 类别：`public partial class`
- 声明位置：`YamaEditor/Pages/ContentBrowserPage.xaml.cs:23`
- 继承/泛型尾缀：`: Page`
- 公开/受保护成员：2
- 命名空间：`YamaEditor.Pages`
- 源码注释摘要：summary> / 内容浏览器面板 —— 目录树 + 资产网格视图 + 预览区域。 / 支持资产浏览、搜索过滤、导入/删除、双击打开编辑器。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ContentBrowserPage()` | 31 |  |
| `void Refresh()` | 334 |  |

#### `YamaEditor.Pages.DirectoryViewModel`

- 类别：`public sealed class`
- 声明位置：`YamaEditor/Pages/ContentBrowserPage.xaml.cs:344`
- 继承/泛型尾缀：`: INotifyPropertyChanged`
- 公开/受保护成员：6
- 命名空间：`YamaEditor.Pages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 346 |  |
| `string FullPath` | 347 |  |
| `DirectoryViewModel? Parent` | 348 |  |
| `ObservableCollection<DirectoryViewModel> Children` | 349 |  |
| `DirectoryViewModel(string name, string fullPath, DirectoryViewModel? parent)` | 351 |  |
| `event PropertyChangedEventHandler? PropertyChanged` | 358 |  |

#### `YamaEditor.Pages.AssetItemViewModel`

- 类别：`public sealed class`
- 声明位置：`YamaEditor/Pages/ContentBrowserPage.xaml.cs:366`
- 继承/泛型尾缀：`: INotifyPropertyChanged`
- 公开/受保护成员：8
- 命名空间：`YamaEditor.Pages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 372 |  |
| `AssetType Type` | 378 |  |
| `string AssetPath` | 384 |  |
| `long FileSize` | 390 |  |
| `DateTime LastModified` | 391 |  |
| `string TypeGlyph` | 394 | summary>根据资产类型返回 Segoe MDL2 图标 Glyph</summary> |
| `SolidColorBrush TypeColor` | 413 | summary>根据资产类型返回图标颜色</summary> |
| `event PropertyChangedEventHandler? PropertyChanged` | 428 |  |

### 源文件 `YamaEditor/Pages/InspectorPage.xaml.cs`

该文件 363 行；下列 5 个类型声明。
文件级 using（12）：`Microsoft.UI.Xaml`, `Microsoft.UI.Xaml.Controls`, `System`, `System.Collections.ObjectModel`, `System.ComponentModel`, `System.Diagnostics`, `System.Numerics`, `System.Runtime.CompilerServices`, `Windows.Storage.Pickers`, `YamaEngine.Assets`, `YamaEngine.Assets = Assets`, `YamaEngine.Core`

#### `YamaEditor.Pages.InspectorPage`

- 类别：`public partial class`
- 声明位置：`YamaEditor/Pages/InspectorPage.xaml.cs:22`
- 继承/泛型尾缀：`: Page`
- 公开/受保护成员：0
- 命名空间：`YamaEditor.Pages`
- 源码注释摘要：summary> / Property Inspector page for YamaEditor. / Displays transform, components, rendering, and scene properties for selected objects.

#### `YamaEditor.Pages.ComponentViewModel`

- 类别：`public class`
- 声明位置：`YamaEditor/Pages/InspectorPage.xaml.cs:26`
- 继承/泛型尾缀：`: INotifyPropertyChanged`
- 公开/受保护成员：4
- 命名空间：`YamaEditor.Pages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ComponentName` | 32 |  |
| `string ComponentType` | 33 |  |
| `ObservableCollection<PropertyViewModel> Properties` | 34 |  |
| `event PropertyChangedEventHandler? PropertyChanged` | 36 |  |

#### `YamaEditor.Pages.PropertyViewModel`

- 类别：`public class`
- 声明位置：`YamaEditor/Pages/InspectorPage.xaml.cs:40`
- 继承/泛型尾缀：`: INotifyPropertyChanged`
- 公开/受保护成员：15
- 命名空间：`YamaEditor.Pages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PropertyName` | 45 |  |
| `string DisplayValue` | 46 |  |
| `event PropertyChangedEventHandler? PropertyChanged` | 48 |  |
| `ObservableCollection<ComponentViewModel> Components` | 54 |  |
| `bool HasSelection` | 61 |  |
| `bool IsMultiSelect` | 69 |  |
| `InspectorPage()` | 81 |  |
| `void InspectObject(Assets.SceneObject? obj)` | 105 |  |
| `void ClearComponents()` | 187 |  |
| `void AddComponent(ComponentViewModel component)` | 189 |  |
| `void RemoveComponentAt(int index)` | 191 |  |
| `void SetTransform(Vector3 position, Vector3 rotationEuler, Vector3 scale)` | 320 | summary>Set transform values programmatically.</summary> |
| `void Refresh()` | 336 | summary>Refresh the inspector from the current selection.</summary> |
| `event EventHandler<TransformChangedEventArgs>? TransformChanged` | 345 |  |
| `event EventHandler<ComponentEventArgs>? ComponentAdded` | 346 |  |

#### `YamaEditor.Pages.TransformChangedEventArgs`

- 类别：`public class`
- 声明位置：`YamaEditor/Pages/InspectorPage.xaml.cs:351`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：3
- 命名空间：`YamaEditor.Pages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `System.Numerics.Vector3 Position` | 353 |  |
| `System.Numerics.Vector3 Rotation` | 354 |  |
| `System.Numerics.Vector3 Scale` | 355 |  |

#### `YamaEditor.Pages.ComponentEventArgs`

- 类别：`public class`
- 声明位置：`YamaEditor/Pages/InspectorPage.xaml.cs:358`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：2
- 命名空间：`YamaEditor.Pages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ComponentType` | 360 |  |
| `ComponentEventArgs(string componentType)` | 361 |  |

### 源文件 `YamaEditor/Pages/MaterialEditorPage.xaml.cs`

该文件 105 行；下列 2 个类型声明。
文件级 using（3）：`Microsoft.UI.Xaml`, `Microsoft.UI.Xaml.Controls`, `System`

#### `YamaEditor.Pages.MaterialEditorPage`

- 类别：`public partial class`
- 声明位置：`YamaEditor/Pages/MaterialEditorPage.xaml.cs:11`
- 继承/泛型尾缀：`: Page`
- 公开/受保护成员：8
- 命名空间：`YamaEditor.Pages`
- 源码注释摘要：summary> / Material Editor page for YamaEditor. / Provides PBR material parameter editing and a simplified node graph visualization.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MaterialEditorPage()` | 15 |  |
| `void SetTextureSlot(string channel, string textureName)` | 71 | summary>Set a texture slot display name.</summary> |
| `void SetTextureInfo(string resolution, string format, string memory)` | 84 | summary>Set texture info details.</summary> |
| `event EventHandler? MaterialSaved` | 93 |  |
| `event EventHandler? MaterialApplied` | 94 |  |
| `event EventHandler? PreviewRequested` | 95 |  |
| `event EventHandler? MaterialReset` | 96 |  |
| `event EventHandler<TextureBrowseEventArgs>? TextureBrowseRequested` | 97 |  |

#### `YamaEditor.Pages.TextureBrowseEventArgs`

- 类别：`public class`
- 声明位置：`YamaEditor/Pages/MaterialEditorPage.xaml.cs:100`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：2
- 命名空间：`YamaEditor.Pages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Channel` | 102 |  |
| `TextureBrowseEventArgs(string channel)` | 103 |  |

### 源文件 `YamaEditor/Pages/OutlinerPage.xaml.cs`

该文件 342 行；下列 2 个类型声明。
文件级 using（13）：`Microsoft.UI.Xaml`, `Microsoft.UI.Xaml.Controls`, `Microsoft.UI.Xaml.Input`, `System`, `System.Collections.Generic`, `System.Collections.ObjectModel`, `System.ComponentModel`, `System.Diagnostics`, `System.Linq`, `System.Runtime.CompilerServices`, `YamaEngine.Assets`, `YamaEngine.Assets = Assets`, `YamaEngine.Core`

#### `YamaEditor.Pages.OutlinerPage`

- 类别：`public partial class`
- 声明位置：`YamaEditor/Pages/OutlinerPage.xaml.cs:22`
- 继承/泛型尾缀：`: Page`
- 公开/受保护成员：3
- 命名空间：`YamaEditor.Pages`
- 源码注释摘要：summary> / 场景层级面板（Outliner）—— TreeView 显示 Actor 层级树。 / 支持搜索过滤、右键菜单、拖放重排序、多选、双击聚焦。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `OutlinerPage()` | 28 |  |
| `void Refresh()` | 267 |  |
| `void SelectActor(Assets.SceneObject? actor)` | 269 |  |

#### `YamaEditor.Pages.ActorViewModel`

- 类别：`public sealed class`
- 声明位置：`YamaEditor/Pages/OutlinerPage.xaml.cs:283`
- 继承/泛型尾缀：`: INotifyPropertyChanged`
- 公开/受保护成员：9
- 命名空间：`YamaEditor.Pages`
- 源码注释摘要：summary> / Actor 视图模型 —— 用于 TreeView 数据绑定 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Assets.SceneObject? Actor` | 285 |  |
| `ObservableCollection<ActorViewModel> Children` | 286 |  |
| `string Name` | 293 |  |
| `bool IsVisible` | 299 |  |
| `bool IsVisibleInScene` | 305 |  |
| `bool IsSelected` | 317 |  |
| `string VisibilityGlyph` | 323 |  |
| `ActorViewModel(Assets.SceneObject actor)` | 325 |  |
| `event PropertyChangedEventHandler? PropertyChanged` | 338 |  |

### 源文件 `YamaEditor/Pages/SequenceEditorPage.xaml.cs`

该文件 365 行；下列 6 个类型声明。
文件级 using（10）：`Microsoft.UI.Xaml`, `Microsoft.UI.Xaml.Controls`, `Microsoft.UI.Xaml.Media`, `Microsoft.UI.Xaml.Shapes`, `System`, `System.Collections.ObjectModel`, `System.ComponentModel`, `System.Runtime.CompilerServices`, `Windows.Foundation`, `Windows.UI`

#### `YamaEditor.Pages.SequenceEditorPage`

- 类别：`public partial class`
- 声明位置：`YamaEditor/Pages/SequenceEditorPage.xaml.cs:18`
- 继承/泛型尾缀：`: Page`
- 公开/受保护成员：0
- 命名空间：`YamaEditor.Pages`
- 源码注释摘要：summary> / Sequence Editor page for YamaEditor. / Provides timeline-based animation sequencing with tracks and keyframes.

#### `YamaEditor.Pages.TrackType`

- 类别：`public enum`
- 声明位置：`YamaEditor/Pages/SequenceEditorPage.xaml.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEditor.Pages`

#### `YamaEditor.Pages.TrackViewModel`

- 类别：`public class`
- 声明位置：`YamaEditor/Pages/SequenceEditorPage.xaml.cs:33`
- 继承/泛型尾缀：`: INotifyPropertyChanged`
- 公开/受保护成员：8
- 命名空间：`YamaEditor.Pages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TrackName` | 42 |  |
| `TrackType TrackType` | 43 |  |
| `bool IsVisible` | 44 |  |
| `bool IsMuted` | 45 |  |
| `bool IsLocked` | 46 |  |
| `ObservableCollection<KeyframeViewModel> Keyframes` | 47 |  |
| `Color TrackColor` | 49 |  |
| `event PropertyChangedEventHandler? PropertyChanged` | 61 |  |

#### `YamaEditor.Pages.KeyframeViewModel`

- 类别：`public class`
- 声明位置：`YamaEditor/Pages/SequenceEditorPage.xaml.cs:65`
- 继承/泛型尾缀：`: INotifyPropertyChanged`
- 公开/受保护成员：8
- 命名空间：`YamaEditor.Pages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Frame` | 71 |  |
| `string Value` | 72 |  |
| `bool IsSelected` | 73 |  |
| `event PropertyChangedEventHandler? PropertyChanged` | 75 |  |
| `ObservableCollection<TrackViewModel> Tracks` | 81 |  |
| `SequenceEditorPage()` | 93 |  |
| `event EventHandler<PlaybackEventArgs>? PlaybackStateChanged` | 343 |  |
| `event EventHandler<FrameChangedEventArgs>? FrameChanged` | 344 |  |

#### `YamaEditor.Pages.PlaybackEventArgs`

- 类别：`public class`
- 声明位置：`YamaEditor/Pages/SequenceEditorPage.xaml.cs:349`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：3
- 命名空间：`YamaEditor.Pages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsPlaying` | 351 |  |
| `int? Frame` | 352 |  |
| `PlaybackEventArgs(bool isPlaying, int? frame = null)` | 353 |  |

#### `YamaEditor.Pages.FrameChangedEventArgs`

- 类别：`public class`
- 声明位置：`YamaEditor/Pages/SequenceEditorPage.xaml.cs:360`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：2
- 命名空间：`YamaEditor.Pages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Frame` | 362 |  |
| `FrameChangedEventArgs(int frame)` | 363 |  |

### 源文件 `YamaEditor/Program.cs`

该文件 14 行；下列 1 个类型声明。
文件级 using（1）：`Microsoft.UI.Xaml`

#### `YamaEditor.Program`

- 类别：`public static class`
- 声明位置：`YamaEditor/Program.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEditor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Main(string[] args)` | 8 |  |

