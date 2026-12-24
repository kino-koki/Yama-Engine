# API 参考 · YamaEngine(root)

> 源码目录 `YamaEngine(root)` 下 3 个 C# 文件、29 个类型声明、182 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 29 |
| 公开/受保护成员 | 182 |
| 带 XML/行注释的类型 | 9 |
| 源码行数（含注释与空行） | 2502 |
| 涉及命名空间 | 10 |

---

## 本组命名空间

- `YamaEngine` — 11 个类型
- `YamaEngine.Rendering` — 6 个类型
- `YamaEngine.Core` — 4 个类型
- `YamaEngine.Diagnostics` — 2 个类型
- `YamaEngine.CodeEditing` — 1 个类型
- `YamaEngine.GameFramework` — 1 个类型
- `YamaEngine.Physics` — 1 个类型
- `YamaEngine.Animation` — 1 个类型
- `YamaEngine.World` — 1 个类型
- `YamaEngine.VFX` — 1 个类型

## 类型与成员

### 源文件 `YamaEngine/EngineApplication.cs`

该文件 1831 行；下列 2 个类型声明。
文件级 using（22）：`System`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.AI`, `YamaEngine.Animation`, `YamaEngine.Assets`, `YamaEngine.Assets.Importers`, `YamaEngine.Audio`, `YamaEngine.ECS`, `YamaEngine.Gameplay`, `YamaEngine.Input`, `YamaEngine.Modeling`, `YamaEngine.NPC.AiNpc`, `YamaEngine.Network`, `YamaEngine.Particles`, `YamaEngine.Physics`, `YamaEngine.Platform`, `YamaEngine.RHI`, `YamaEngine.Rendering`

#### `YamaEngine.EngineApplication`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/EngineApplication.cs:45`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine`
- 源码注释摘要：summary> / yama引擎应用主循环。 / 轻量级入口，不依赖 EngineBootstrap 的重量级子系统链。

#### `YamaEngine.AppConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/EngineApplication.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string WindowTitle = "YamaEngine v1.0"` | 53 |  |
| `int WindowWidth = 1280` | 54 |  |
| `int WindowHeight = 720` | 55 |  |
| `bool VSync = true` | 56 |  |
| `bool UseVulkan = true;       // 尝试创建真实 Vulkan 设备` | 57 |  |
| `bool EnableDebugLayer = true` | 58 |  |
| `bool EnableFixedTimeStep = true` | 59 |  |
| `float FixedTimeStep = 1f / 60f` | 60 |  |
| `int MaxFixedStepsPerFrame = 4` | 61 |  |
| `bool IsGpuAvailable` | 83 | summary>是否成功初始化了真实 GPU 设备</summary> |
| `AssetDatabase? AssetDatabase` | 101 |  |
| `AppConfig Config` | 175 |  |
| `EngineApplication(AppConfig? config = null)` | 181 |  |
| `int Run()` | 197 | summary> |
| `void LoadAndRenderImportedModel(string assetPath)` | 1173 | summary> |
| `void Dispose()` | 1825 |  |

### 源文件 `YamaEngine/EngineCompatTypes.cs`

该文件 223 行；下列 8 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Drawing`, `System.Numerics`, `YamaEngine.RHI`

#### `YamaEngine.CameraMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/EngineCompatTypes.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine`
- 源码注释摘要：summary>相机投影模式。</summary>

#### `YamaEngine.Camera`

- 类别：`public struct`
- 声明位置：`YamaEngine/EngineCompatTypes.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine`
- 源码注释摘要：summary> / 相机：提供视图/投影矩阵、视锥射线与基础变换。 / 设计为值类型（struct），支持 Nullable&lt;Camera&gt; 的 HasValue/Value 用法。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 39 |  |
| `Vector3 Forward` | 40 |  |
| `Vector3 Up` | 41 |  |
| `float FieldOfView;     // 透视：垂直 FOV（弧度）` | 42 |  |
| `float NearClip` | 43 |  |
| `float FarClip` | 44 |  |
| `float Aspect` | 45 |  |
| `CameraMode Mode` | 46 |  |
| `bool OrthoViewMode;    // 正交视图标志` | 47 |  |
| `float OrthoSize;       // 正交半高` | 48 |  |
| `Matrix4x4 ViewMatrix` | 50 |  |
| `Matrix4x4 ProjectionMatrix` | 51 |  |
| `Matrix4x4 GetViewMatrix()` | 55 |  |
| `Matrix4x4 GetProjectionMatrix()` | 57 |  |
| `float NearPlane` | 60 | summary>近裁剪面（NearClip 的兼容别名）。</summary> |
| `float FarPlane` | 63 | summary>远裁剪面（FarClip 的兼容别名）。</summary> |
| `void SetAspect(float aspect)` | 65 |  |
| `void Update()` | 66 |  |
| `void FrameBounds(Vector3 center, float radius)` | 67 |  |
| `(Vector3 Origin, Vector3 Direction) ScreenToWorldRay(float ndcX, float ndcY)` | 75 | summary>将屏幕坐标（归一化设备坐标 [-1,1]）转换为世界射线。</summary> |

#### `YamaEngine.DemoMeshType`

- 类别：`public enum`
- 声明位置：`YamaEngine/EngineCompatTypes.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine`
- 源码注释摘要：summary>物理演示网格类型。</summary>

#### `YamaEngine.PhysicsRenderTarget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/EngineCompatTypes.cs:98`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine`
- 源码注释摘要：summary>物理调试渲染目标：将一个刚体索引映射到可绘制的调试网格。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 100 |  |
| `Vector3 Scale = Vector3.One` | 101 |  |
| `Vector4 BaseColor = new Vector4(0.8f, 0.8f, 0.8f, 1f)` | 102 |  |
| `DemoMeshType MeshType = DemoMeshType.Cube` | 103 |  |
| `int BodyIndex = -1` | 104 |  |
| `Vector3 WorldPosition = Vector3.Zero` | 107 | summary>世界空间位置(由物理调试渲染桥更新)。</summary> |
| `Quaternion WorldRotation = Quaternion.Identity` | 110 | summary>世界空间旋转(由物理调试渲染桥更新)。</summary> |
| `Vector3 Position` | 113 | summary>位置别名（兼容 EditorEngineBridge）。</summary> |
| `Quaternion Rotation` | 115 | summary>旋转别名（兼容 EditorEngineBridge）。</summary> |
| `void SetWorldTransform(Vector3 position, Quaternion rotation)` | 118 | summary>更新目标的世界变换(供物理调试渲染桥调用)。</summary> |

#### `YamaEngine.BodyDescriptor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/EngineCompatTypes.cs:126`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine`
- 源码注释摘要：summary>刚体创建描述符（在创建物理刚体前填充）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 128 |  |
| `Vector3 Position = Vector3.Zero` | 129 |  |
| `float Mass = 1f` | 130 |  |
| `int ObjectLayer` | 131 |  |
| `uint CollisionMask = 0xFFFFFFFF` | 132 |  |
| `float Friction = 0.6f` | 135 |  |
| `float Restitution = 0.0f` | 136 |  |
| `float LinearDamping` | 137 |  |
| `float AngularDamping` | 138 |  |
| `bool IsSensor` | 139 |  |
| `Quaternion Rotation = Quaternion.Identity` | 140 |  |
| `YamaEngine.Physics.ShapeType ShapeKind` | 143 |  |
| `Vector3 BoxHalfExtents` | 144 |  |
| `float CapsuleHeight` | 145 |  |
| `object? PreCreatedShape` | 146 |  |
| `Vector3 HalfExtents` | 149 |  |
| `float SphereRadius` | 150 |  |
| `float CapsuleRadius` | 151 |  |
| `float CapsuleHalfHeight` | 152 |  |
| `Vector3[]? ConvexVertices` | 153 |  |
| `uint[]? ConvexIndices` | 154 |  |
| `BodyDescriptor WithBox(Vector3 halfExtents)` | 156 |  |
| `BodyDescriptor WithSphere(float radius)` | 157 |  |
| `BodyDescriptor WithCapsule(float radius, float halfHeight)` | 158 |  |
| `BodyDescriptor WithMesh(Vector3[] vertices, uint[] indices)` | 159 |  |

#### `YamaEngine.CodeEditing.ColoredSegment`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/EngineCompatTypes.cs:166`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>语法着色段：一段文本区间及其显示颜色。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TextSegment Segment` | 168 |  |
| `Color Color` | 169 |  |
| `ColoredSegment(TextSegment segment, Color color)` | 171 |  |

#### `YamaEngine.Rendering.CameraManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/EngineCompatTypes.cs:182`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>相机管理器：维护活动相机与已注册相机列表的最小实现。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Camera? ActiveCamera` | 185 |  |
| `void Register(Camera camera)` | 187 |  |
| `void SetActive(Camera camera)` | 196 |  |
| `IReadOnlyList<Camera> Cameras` | 197 |  |

#### `YamaEngine.Rendering.BuiltinMaterials`

- 类别：`public class`
- 声明位置：`YamaEngine/EngineCompatTypes.cs:202`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string DefaultLit = "DefaultLit"` | 204 |  |
| `const string DefaultUnlit = "DefaultUnlit"` | 205 |  |
| `const string Skybox = "Skybox"` | 206 |  |
| `static void Register(string name)` | 209 |  |
| `static bool IsRegistered(string name)` | 210 |  |
| `BuiltinMaterials(MaterialLibrary library, RHIDevice device)` | 212 |  |
| `void InitializeDefaultMaterials()` | 219 |  |

### 源文件 `YamaEngine/EngineSubsystemScaffold.cs`

该文件 448 行；下列 19 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.RHI`, `YamaEngine.Rendering`

#### `YamaEngine.ShaderStage`

- 类别：`public enum`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:25`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine`

#### `YamaEngine.ShadingRate`

- 类别：`public enum`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine`

#### `YamaEngine.MaterialLibrary`

- 类别：`public class`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MaterialLibrary()` | 49 |  |
| `MaterialLibrary(RHIDevice device)` | 51 |  |
| `RHIDevice? Device` | 56 |  |
| `event Action<object, object>? OnMaterialCompiled` | 78 | summary>材质编译完成事件 (materialId, shaderCode)。</summary> |
| `event Action<object, string, object>? OnMaterialParameterChanged` | 80 | summary>材质参数变更事件 (materialId, parameterName, value)。</summary> |
| `event Action<object, object, object>? OnMaterialTextureChanged` | 82 | summary>材质纹理绑定变更事件 (materialId, slot, texture)。</summary> |
| `event Action<object>? OnMaterialHotReload` | 84 | summary>材质热重载事件 (materialId)。</summary> |
| `Material AddMaterial(object materialId)` | 89 | summary>注册材质到库。</summary> |
| `IEnumerable<Material> GetAllMaterials()` | 98 | summary>获取全部已注册材质。</summary> |
| `Material? GetMaterial(object materialId)` | 104 | summary>按 ID 获取材质 (不存在返回 null)。</summary> |
| `Material GetDefaultMaterial()` | 110 | summary>默认材质。</summary> |
| `Material GetErrorMaterial()` | 127 | summary>错误材质。</summary> |
| `Material GetDebugMaterial()` | 130 | summary>调试材质。</summary> |
| `int TotalMaterialCount` | 133 | summary>已注册材质总数。</summary> |

#### `YamaEngine.Material`

- 类别：`public class`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:139`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine`
- 源码注释摘要：summary> / 材质 (最小集成表示) — 供 WorldIntegrationHelper 与管线材质同步使用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Material(object materialId)` | 141 |  |
| `object MaterialId` | 146 |  |
| `bool IsCompiled` | 149 | summary>是否已编译。</summary> |
| `object GetShaderBytecode()` | 152 | summary>获取编译后着色器字节码。</summary> |
| `object GetParameterLayout()` | 155 | summary>获取参数布局。</summary> |
| `bool Recompile()` | 158 | summary>重新编译材质 (返回是否成功)。</summary> |
| `object ShaderBytecode` | 164 |  |
| `object ParameterLayout` | 165 |  |

#### `YamaEngine.GameFramework.SceneComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:174`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.GameFramework`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 WorldPosition` | 176 |  |
| `Quaternion WorldRotation` | 177 |  |
| `Vector3 WorldScale` | 178 |  |
| `void SetWorldPosition(Vector3 pos)` | 180 |  |
| `void SetWorldRotation(Quaternion rot)` | 181 |  |
| `void SetWorldScale(Vector3 scale)` | 182 |  |

#### `YamaEngine.Physics.PhysicsScene`

- 类别：`public class`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:193`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsScene()` | 195 |  |
| `PhysicsWorld? World` | 196 |  |
| `object Update(params object[] __args)` | 204 |  |
| `object RemoveRigidBody(params object[] __args)` | 205 |  |
| `object AddRigidBody(params object[] __args)` | 206 |  |
| `object AddBoxCollider(params object[] __args)` | 207 |  |
| `object ApplyImpulse(params object[] __args)` | 208 |  |
| `object GetLinearVelocity(params object[] __args)` | 209 |  |
| `object GetPosition(params object[] __args)` | 210 |  |

#### `YamaEngine.Animation.BlendSpace`

- 类别：`public class`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:219`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Animation`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float BlendParameterX` | 221 |  |
| `float BlendParameterY` | 222 |  |
| `bool ApplyRootMotion` | 223 |  |
| `float LengthSeconds` | 224 |  |
| `object? Sample(object? skeleton, float time)` | 226 |  |

#### `YamaEngine.World.TerrainSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:238`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TerrainHeightmap Heightmap` | 240 |  |
| `Dictionary<string, object> Parameters` | 241 |  |
| `float SampleHeight(Vector3 position)` | 243 |  |
| `float SampleSlope(Vector3 position)` | 244 |  |
| `Vector3 SampleNormal(Vector3 position)` | 245 |  |
| `object[] GetInputPins()` | 247 |  |
| `object[] GetOutputPins()` | 248 |  |

#### `YamaEngine.VFX.ParticleModuleCoreCore`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:257`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VFX`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ModuleName` | 259 |  |

#### `YamaEngine.Diagnostics.CPUHotSpot`

- 类别：`public class`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:268`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FunctionName` | 290 |  |
| `dynamic SelfMs` | 291 |  |
| `int CallCount` | 292 |  |
| `dynamic AvgMs` | 293 |  |

#### `YamaEngine.Diagnostics.LeakSuspect`

- 类别：`public class`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:296`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Tag` | 315 |  |
| `float SizeBytes` | 316 |  |
| `float Age` | 317 |  |

#### `YamaEngine.Core.SwapChain`

- 类别：`public class`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:332`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SwapChain(RHIDevice device, int width, int height, int vsyncMode, bool fullscreen)` | 334 |  |
| `RHIDevice Device` | 343 |  |
| `int Width` | 344 |  |
| `int Height` | 345 |  |
| `int BufferCount` | 346 |  |
| `bool VSync` | 347 |  |
| `int CurrentBackBufferIndex` | 348 |  |
| `RHITexture BackBuffer` | 351 |  |
| `RHITexture GetBackBuffer(int index)` | 352 |  |
| `RHIDescriptorHandle GetBackBufferRTV(int index)` | 353 |  |
| `void Present(bool vsync)` | 354 |  |
| `void Resize(int w, int h)` | 355 |  |
| `void Dispose()` | 356 |  |

#### `YamaEngine.Core.PhysicsSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:362`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsSystem(object? engineConfig)` | 364 |  |
| `void SetFixedTimestep(float step)` | 365 |  |
| `void SetMaxSubSteps(int steps)` | 366 |  |
| `void Initialize()` | 367 |  |

#### `YamaEngine.Core.UISystem`

- 类别：`public class`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:373`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `UISystem(RHIDevice device, RenderGraph renderGraph)` | 375 |  |
| `void SetViewport(int width, int height)` | 376 |  |

#### `YamaEngine.Core.GameInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:382`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Core`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameInstance(WorldSystemsBootstrap bootstrap)` | 384 |  |
| `void Initialize()` | 385 |  |

#### `YamaEngine.Rendering.RenderResource`

- 类别：`public class`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:394`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 396 |  |
| `object? Handle` | 397 |  |

#### `YamaEngine.Rendering.ProbeFieldHardwareRayTracer`

- 类别：`public class`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:403`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProbeFieldHardwareRayTracer(RHIDevice device, RenderGraph renderGraph)` | 405 |  |
| `int MaxBounces` | 406 |  |
| `void TraceIndirectLighting(RHICommandList cmd, in Matrix4x4 view, in Matrix4x4 proj,` | 408 |  |

#### `YamaEngine.Rendering.ProbeFieldVoxelSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:415`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProbeFieldVoxelSystem(RHIDevice device)` | 417 |  |
| `bool EnableDebugVisualization` | 418 |  |
| `void SetVoxelSize(float size)` | 419 |  |
| `void RenderVoxels(RHICommandList cmd, object? renderView)` | 420 |  |

#### `YamaEngine.Rendering.ProbeFieldIntegration`

- 类别：`public class`
- 声明位置：`YamaEngine/EngineSubsystemScaffold.cs:426`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProbeFieldIntegration(ProbeFieldHardwareRayTracer hwrt,` | 428 |  |
| `ProbeFieldHardwareRayTracer HardwareRayTracer` | 436 |  |
| `ProbeFieldSurfaceCache SurfaceCache` | 437 |  |
| `ProbeFieldVoxelSystem VoxelSystem` | 438 |  |
| `bool IsRegistered` | 440 |  |
| `int TraceMode` | 441 |  |
| `RHITexture? BrdfLut` | 442 |  |
| `void MarkPrimitiveDirty(int primitiveId, in Matrix4x4 transform)` | 444 |  |
| `void RegisterPrimitive(object primitive)` | 445 |  |
| `void UnregisterPrimitive(int primitiveId)` | 446 |  |

