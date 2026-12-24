# 签名倒排索引 · `YamaEditor.Controls`

> 121 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 121 |
| 不同成员名 | 99 |
| 涉及类型 | 10 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `ActorClicked` | `EngineViewport` | `event EventHandler<ViewportClickEventArgs>? ActorClicked` | `YamaEditor/Controls/EngineViewport.cs` | 113 |
| `AddCube` | `WireframePrimitiveRenderer` | `void AddCube(Vector3 center, Vector3 size, Vector3 color)` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 339 |
| `AddRenderItem` | `MeshRenderer` | `void AddRenderItem(int meshId, Matrix4x4 model, Vector3 tint)` | `YamaEditor/Controls/MeshRenderer.cs` | 483 |
| `AddRenderItem` | `MeshRenderer` | `void AddRenderItem(string meshName, Matrix4x4 model, Vector3 tint)` | `YamaEditor/Controls/MeshRenderer.cs` | 490 |
| `AspectRatio` | `ViewportCamera3D` | `float AspectRatio` | `YamaEditor/Controls/ViewportCamera3D.cs` | 84 |
| `Background` | `GridSplitter` | `Brush? Background` | `YamaEditor/Controls/GridSplitter.cs` | 43 |
| `Camera` | `ViewportSceneRenderer` | `ViewportCamera3D Camera` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 45 |
| `Cleanup` | `EngineViewport` | `void Cleanup()` | `YamaEditor/Controls/EngineViewport.cs` | 438 |
| `Clear` | `WireframePrimitiveRenderer` | `void Clear()` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 345 |
| `ClearRenderItems` | `MeshRenderer` | `void ClearRenderItems()` | `YamaEditor/Controls/MeshRenderer.cs` | 477 |
| `Color` | `MeshRenderer` | `Vector3 Color` | `YamaEditor/Controls/MeshRenderer.cs` | 46 |
| `ColorB` | `GridRenderer` | `float ColorR, ColorG, ColorB` | `YamaEditor/Controls/GridRenderer.cs` | 37 |
| `ColorB` | `MeshRenderer` | `float ColorR, ColorG, ColorB` | `YamaEditor/Controls/MeshRenderer.cs` | 38 |
| `ColorB` | `TriangleRenderer` | `float ColorR, ColorG, ColorB` | `YamaEditor/Controls/TriangleRenderer.cs` | 29 |
| `ColorB` | `WireframePrimitiveRenderer` | `float ColorR, ColorG, ColorB` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 213 |
| `Compile` | `EditorShaderCompiler` | `static RHIShaderBytecode Compile(string hlsl, string entryPoint, RHIShaderStage stage, string name)` | `YamaEditor/Controls/EditorShaderCompiler.cs` | 61 |
| `Dispose` | `GridRenderer` | `void Dispose()` | `YamaEditor/Controls/GridRenderer.cs` | 336 |
| `Dispose` | `MeshRenderer` | `void Dispose()` | `YamaEditor/Controls/MeshRenderer.cs` | 624 |
| `Dispose` | `TriangleRenderer` | `void Dispose()` | `YamaEditor/Controls/TriangleRenderer.cs` | 244 |
| `Dispose` | `ViewportSceneRenderer` | `void Dispose()` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 181 |
| `Dispose` | `WireframePrimitiveRenderer` | `void Dispose()` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 471 |
| `DrawCalls` | `ViewportSceneRenderer` | `int DrawCalls` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 40 |
| `EngineViewport` | `EngineViewport` | `EngineViewport()` | `YamaEditor/Controls/EngineViewport.cs` | 116 |
| `FOV` | `ViewportCamera3D` | `float FOV` | `YamaEditor/Controls/ViewportCamera3D.cs` | 77 |
| `FarPlane` | `ViewportCamera3D` | `float FarPlane` | `YamaEditor/Controls/ViewportCamera3D.cs` | 98 |
| `Fly` | `ViewportCamera3D` | `void Fly(Vector3 direction, float deltaTime, bool boost)` | `YamaEditor/Controls/ViewportCamera3D.cs` | 243 |
| `Forward` | `ViewportCamera3D` | `Vector3 Forward` | `YamaEditor/Controls/ViewportCamera3D.cs` | 126 |
| `GetMeshId` | `MeshRenderer` | `int GetMeshId(string name)` | `YamaEditor/Controls/MeshRenderer.cs` | 467 |
| `GetStatsString` | `ViewportSceneRenderer` | `string GetStatsString()` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 176 |
| `GizmoMode` | `EngineViewport` | `GizmoMode GizmoMode` | `YamaEditor/Controls/EngineViewport.cs` | 100 |
| `GizmoModeProperty` | `EngineViewport` | `static readonly DependencyProperty GizmoModeProperty =` | `YamaEditor/Controls/EngineViewport.cs` | 74 |
| `GridRenderer` | `GridRenderer` | `GridRenderer(VulkanDevice device)` | `YamaEditor/Controls/GridRenderer.cs` | 113 |
| `GridSplitter` | `GridSplitter` | `GridSplitter()` | `YamaEditor/Controls/GridSplitter.cs` | 23 |
| `Handled` | `ViewportClickEventArgs` | `bool Handled` | `YamaEditor/Controls/EngineViewport.cs` | 468 |
| `Indices` | `MeshRenderer` | `uint[] Indices = Array.Empty<uint>()` | `YamaEditor/Controls/MeshRenderer.cs` | 53 |
| `Initialize` | `GridRenderer` | `void Initialize()` | `YamaEditor/Controls/GridRenderer.cs` | 119 |
| `Initialize` | `MeshRenderer` | `void Initialize()` | `YamaEditor/Controls/MeshRenderer.cs` | 160 |
| `Initialize` | `TriangleRenderer` | `void Initialize()` | `YamaEditor/Controls/TriangleRenderer.cs` | 113 |
| `Initialize` | `ViewportSceneRenderer` | `void Initialize()` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 68 |
| `Initialize` | `WireframePrimitiveRenderer` | `void Initialize()` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 287 |
| `IsOrtho` | `ViewportCamera3D` | `bool IsOrtho` | `YamaEditor/Controls/ViewportCamera3D.cs` | 112 |
| `LineCount` | `ViewportSceneRenderer` | `int LineCount` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 41 |
| `LookFrom` | `ViewportCamera3D` | `void LookFrom(string view)` | `YamaEditor/Controls/ViewportCamera3D.cs` | 257 |
| `MeshCount` | `MeshRenderer` | `int MeshCount` | `YamaEditor/Controls/MeshRenderer.cs` | 149 |
| `MeshId` | `MeshRenderer` | `readonly int MeshId` | `YamaEditor/Controls/MeshRenderer.cs` | 59 |
| `MeshRenderer` | `MeshRenderer` | `MeshRenderer(VulkanDevice device)` | `YamaEditor/Controls/MeshRenderer.cs` | 155 |
| `Model` | `MeshRenderer` | `readonly Matrix4x4 Model` | `YamaEditor/Controls/MeshRenderer.cs` | 60 |
| `NDC` | `WireframePrimitiveRenderer` | `float PosX, PosY;   // NDC` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 212 |
| `NearPlane` | `ViewportCamera3D` | `float NearPlane` | `YamaEditor/Controls/ViewportCamera3D.cs` | 91 |
| `NormalizedX` | `ViewportClickEventArgs` | `float NormalizedX` | `YamaEditor/Controls/EngineViewport.cs` | 466 |
| `NormalizedY` | `ViewportClickEventArgs` | `float NormalizedY` | `YamaEditor/Controls/EngineViewport.cs` | 467 |
| `OnApplyTemplate` | `EngineViewport` | `override void OnApplyTemplate()` | `YamaEditor/Controls/EngineViewport.cs` | 123 |
| `Orbit` | `ViewportCamera3D` | `void Orbit(float deltaX, float deltaY)` | `YamaEditor/Controls/ViewportCamera3D.cs` | 212 |
| `OrbitDistance` | `ViewportCamera3D` | `float OrbitDistance` | `YamaEditor/Controls/ViewportCamera3D.cs` | 119 |
| `OrthoSize` | `ViewportCamera3D` | `float OrthoSize` | `YamaEditor/Controls/ViewportCamera3D.cs` | 105 |
| `Pan` | `ViewportCamera3D` | `void Pan(float deltaX, float deltaY)` | `YamaEditor/Controls/ViewportCamera3D.cs` | 221 |
| `PassthroughFS` | `EditorShaderCompiler` | `const string PassthroughFS =` | `YamaEditor/Controls/EditorShaderCompiler.cs` | 47 |
| `PassthroughPixel` | `EditorShaderCompiler` | `static RHIShaderBytecode PassthroughPixel()` | `YamaEditor/Controls/EditorShaderCompiler.cs` | 85 |
| `PassthroughVS` | `EditorShaderCompiler` | `const string PassthroughVS =` | `YamaEditor/Controls/EditorShaderCompiler.cs` | 24 |
| `PassthroughVertex` | `EditorShaderCompiler` | `static RHIShaderBytecode PassthroughVertex()` | `YamaEditor/Controls/EditorShaderCompiler.cs` | 81 |
| `Pitch` | `ViewportCamera3D` | `float Pitch` | `YamaEditor/Controls/ViewportCamera3D.cs` | 70 |
| `PosY` | `TriangleRenderer` | `float PosX, PosY` | `YamaEditor/Controls/TriangleRenderer.cs` | 28 |
| `Position` | `MeshRenderer` | `Vector3 Position` | `YamaEditor/Controls/MeshRenderer.cs` | 45 |
| `Position` | `ViewportCamera3D` | `Vector3 Position` | `YamaEditor/Controls/ViewportCamera3D.cs` | 49 |
| `ProcessKeyboardInput` | `EngineViewport` | `void ProcessKeyboardInput(VirtualKey key, bool isDown)` | `YamaEditor/Controls/EngineViewport.cs` | 290 |
| `ProjectionMatrix` | `ViewportCamera3D` | `Matrix4x4 ProjectionMatrix` | `YamaEditor/Controls/ViewportCamera3D.cs` | 148 |
| `RegisterCube` | `MeshRenderer` | `int RegisterCube(string name, Vector3 size)` | `YamaEditor/Controls/MeshRenderer.cs` | 260 |
| `RegisterCylinder` | `MeshRenderer` | `int RegisterCylinder(string name, float radiusTop, float radiusBottom, float height, int segments)` | `YamaEditor/Controls/MeshRenderer.cs` | 395 |
| `RegisterPlane` | `MeshRenderer` | `int RegisterPlane(string name, Vector2 size)` | `YamaEditor/Controls/MeshRenderer.cs` | 377 |
| `RegisterSphere` | `MeshRenderer` | `int RegisterSphere(string name, float radius, int segments)` | `YamaEditor/Controls/MeshRenderer.cs` | 324 |
| `Render` | `GridRenderer` | `void Render(VulkanCommandList cmdList, RHIDescriptorHandle rtv, int viewportWidth, int viewportHeight)` | `YamaEditor/Controls/GridRenderer.cs` | 300 |
| `Render` | `MeshRenderer` | `void Render(VulkanCommandList cmdList, RHIDescriptorHandle rtv,` | `YamaEditor/Controls/MeshRenderer.cs` | 504 |
| `Render` | `TriangleRenderer` | `void Render(VulkanCommandList cmdList, RHIDescriptorHandle rtv, int viewportWidth, int viewportHeight)` | `YamaEditor/Controls/TriangleRenderer.cs` | 214 |
| `Render` | `ViewportSceneRenderer` | `void Render(VulkanCommandList cmdList, RHIDescriptorHandle rtv)` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 132 |
| `Render` | `WireframePrimitiveRenderer` | `void Render(VulkanCommandList cmdList, RHIDescriptorHandle rtv, int viewportWidth, int viewportHeight)` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 440 |
| `RenderFrame` | `EngineViewport` | `void RenderFrame()` | `YamaEditor/Controls/EngineViewport.cs` | 391 |
| `RenderItem` | `MeshRenderer` | `RenderItem(int meshId, Matrix4x4 model, Vector3 tint)` | `YamaEditor/Controls/MeshRenderer.cs` | 63 |
| `RenderItemCount` | `MeshRenderer` | `int RenderItemCount` | `YamaEditor/Controls/MeshRenderer.cs` | 146 |
| `Reset` | `ViewportCamera3D` | `void Reset()` | `YamaEditor/Controls/ViewportCamera3D.cs` | 282 |
| `Right` | `ViewportCamera3D` | `Vector3 Right` | `YamaEditor/Controls/ViewportCamera3D.cs` | 132 |
| `ScreenToWorldRay` | `ViewportCamera3D` | `(Vector3 origin, Vector3 dir) ScreenToWorldRay(float screenX, float screenY, int screenW, int screenH)` | `YamaEditor/Controls/ViewportCamera3D.cs` | 321 |
| `SetViewportMode` | `EngineViewport` | `void SetViewportMode(ViewportMode mode)` | `YamaEditor/Controls/EngineViewport.cs` | 366 |
| `SetViewportSize` | `ViewportCamera3D` | `void SetViewportSize(int width, int height)` | `YamaEditor/Controls/ViewportCamera3D.cs` | 293 |
| `SetViewportSize` | `ViewportSceneRenderer` | `void SetViewportSize(int width, int height)` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 100 |
| `ShowGizmos` | `EngineViewport` | `bool ShowGizmos` | `YamaEditor/Controls/EngineViewport.cs` | 88 |
| `ShowGizmos` | `ViewportSceneRenderer` | `bool ShowGizmos` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 57 |
| `ShowGizmosProperty` | `EngineViewport` | `static readonly DependencyProperty ShowGizmosProperty =` | `YamaEditor/Controls/EngineViewport.cs` | 66 |
| `ShowGrid` | `EngineViewport` | `bool ShowGrid` | `YamaEditor/Controls/EngineViewport.cs` | 82 |
| `ShowGrid` | `ViewportSceneRenderer` | `bool ShowGrid` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 48 |
| `ShowGridProperty` | `EngineViewport` | `static readonly DependencyProperty ShowGridProperty =` | `YamaEditor/Controls/EngineViewport.cs` | 62 |
| `ShowStats` | `EngineViewport` | `bool ShowStats` | `YamaEditor/Controls/EngineViewport.cs` | 94 |
| `ShowStatsProperty` | `EngineViewport` | `static readonly DependencyProperty ShowStatsProperty =` | `YamaEditor/Controls/EngineViewport.cs` | 70 |
| `ShowTestCube` | `ViewportSceneRenderer` | `bool ShowTestCube` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 54 |
| `ShowTestTriangle` | `ViewportSceneRenderer` | `bool ShowTestTriangle` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 51 |
| `Target` | `ViewportCamera3D` | `Vector3 Target` | `YamaEditor/Controls/ViewportCamera3D.cs` | 56 |
| `TintColor` | `MeshRenderer` | `readonly Vector3 TintColor` | `YamaEditor/Controls/MeshRenderer.cs` | 61 |
| `TriangleCount` | `ViewportSceneRenderer` | `int TriangleCount` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 42 |
| `TriangleRenderer` | `TriangleRenderer` | `TriangleRenderer(VulkanDevice device)` | `YamaEditor/Controls/TriangleRenderer.cs` | 107 |
| `Up` | `ViewportCamera3D` | `Vector3 Up` | `YamaEditor/Controls/ViewportCamera3D.cs` | 135 |
| `Update` | `ViewportSceneRenderer` | `void Update(float deltaTime)` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 109 |
| `UpdateCameraMovement` | `EngineViewport` | `void UpdateCameraMovement(float deltaTime)` | `YamaEditor/Controls/EngineViewport.cs` | 296 |
| `UpdateGrid` | `GridRenderer` | `void UpdateGrid(ViewportCamera3D camera)` | `YamaEditor/Controls/GridRenderer.cs` | 186 |
| `UpdateVertices` | `WireframePrimitiveRenderer` | `void UpdateVertices(ViewportCamera3D camera)` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 352 |
| `VertexCount` | `GridRenderer` | `int VertexCount` | `YamaEditor/Controls/GridRenderer.cs` | 111 |
| `VertexCount` | `WireframePrimitiveRenderer` | `int VertexCount` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 280 |
| `Vertices` | `MeshRenderer` | `LocalVertex[] Vertices = Array.Empty<LocalVertex>()` | `YamaEditor/Controls/MeshRenderer.cs` | 52 |
| `ViewMatrix` | `ViewportCamera3D` | `Matrix4x4 ViewMatrix` | `YamaEditor/Controls/ViewportCamera3D.cs` | 138 |
| `ViewProjectionMatrix` | `ViewportCamera3D` | `Matrix4x4 ViewProjectionMatrix` | `YamaEditor/Controls/ViewportCamera3D.cs` | 158 |
| `ViewportCamera3D` | `ViewportCamera3D` | `ViewportCamera3D()` | `YamaEditor/Controls/ViewportCamera3D.cs` | 168 |
| `ViewportClickEventArgs` | `ViewportClickEventArgs` | `ViewportClickEventArgs(float x, float y)` | `YamaEditor/Controls/EngineViewport.cs` | 470 |
| `ViewportMode` | `EngineViewport` | `ViewportMode ViewportMode` | `YamaEditor/Controls/EngineViewport.cs` | 106 |
| `ViewportModeChanged` | `EngineViewport` | `event EventHandler? ViewportModeChanged` | `YamaEditor/Controls/EngineViewport.cs` | 114 |
| `ViewportModeProperty` | `EngineViewport` | `static readonly DependencyProperty ViewportModeProperty =` | `YamaEditor/Controls/EngineViewport.cs` | 78 |
| `ViewportSceneRenderer` | `ViewportSceneRenderer` | `ViewportSceneRenderer(VulkanDevice device)` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 60 |
| `WireframePrimitiveRenderer` | `WireframePrimitiveRenderer` | `WireframePrimitiveRenderer(VulkanDevice device)` | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 282 |
| `WorldToNDC` | `ViewportCamera3D` | `Vector3 WorldToNDC(Vector3 worldPos)` | `YamaEditor/Controls/ViewportCamera3D.cs` | 304 |
| `WorldToScreen` | `ViewportCamera3D` | `Vector2 WorldToScreen(Vector3 worldPos, int screenW, int screenH)` | `YamaEditor/Controls/ViewportCamera3D.cs` | 312 |
| `Yaw` | `ViewportCamera3D` | `float Yaw` | `YamaEditor/Controls/ViewportCamera3D.cs` | 63 |
| `Zoom` | `ViewportCamera3D` | `void Zoom(float delta)` | `YamaEditor/Controls/ViewportCamera3D.cs` | 230 |
| `坐标` | `GridRenderer` | `float PosX, PosY;   // NDC 坐标` | `YamaEditor/Controls/GridRenderer.cs` | 36 |
| `坐标` | `MeshRenderer` | `float PosX, PosY;       // NDC 坐标` | `YamaEditor/Controls/MeshRenderer.cs` | 37 |
