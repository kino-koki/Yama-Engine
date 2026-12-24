# 签名倒排索引 · `YamaEngine`

> 127 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 127 |
| 不同成员名 | 119 |
| 涉及类型 | 7 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Abs` | `MathHelper` | `static float Abs(float v)` | `YamaEngine/Core/EngineFoundation.cs` | 78 |
| `AddMaterial` | `MaterialLibrary` | `Material AddMaterial(object materialId)` | `YamaEngine/EngineSubsystemScaffold.cs` | 89 |
| `AngularDamping` | `BodyDescriptor` | `float AngularDamping` | `YamaEngine/EngineCompatTypes.cs` | 138 |
| `Aspect` | `Camera` | `float Aspect` | `YamaEngine/EngineCompatTypes.cs` | 45 |
| `AssetDatabase` | `AppConfig` | `AssetDatabase? AssetDatabase` | `YamaEngine/EngineApplication.cs` | 101 |
| `BodyIndex` | `PhysicsRenderTarget` | `int BodyIndex = -1` | `YamaEngine/EngineCompatTypes.cs` | 104 |
| `BoxHalfExtents` | `BodyDescriptor` | `Vector3 BoxHalfExtents` | `YamaEngine/EngineCompatTypes.cs` | 144 |
| `CapsuleHalfHeight` | `BodyDescriptor` | `float CapsuleHalfHeight` | `YamaEngine/EngineCompatTypes.cs` | 152 |
| `CapsuleHeight` | `BodyDescriptor` | `float CapsuleHeight` | `YamaEngine/EngineCompatTypes.cs` | 145 |
| `CapsuleRadius` | `BodyDescriptor` | `float CapsuleRadius` | `YamaEngine/EngineCompatTypes.cs` | 151 |
| `Ceil` | `MathHelper` | `static float Ceil(float v)` | `YamaEngine/Core/EngineFoundation.cs` | 87 |
| `Clamp` | `MathHelper` | `static float Clamp(float v, float min, float max)` | `YamaEngine/Core/EngineFoundation.cs` | 37 |
| `Clamp` | `MathHelper` | `static int Clamp(int v, int min, int max)` | `YamaEngine/Core/EngineFoundation.cs` | 39 |
| `Clamp` | `MathHelper` | `static double Clamp(double v, double min, double max)` | `YamaEngine/Core/EngineFoundation.cs` | 41 |
| `CollisionMask` | `BodyDescriptor` | `uint CollisionMask = 0xFFFFFFFF` | `YamaEngine/EngineCompatTypes.cs` | 132 |
| `Config` | `AppConfig` | `AppConfig Config` | `YamaEngine/EngineApplication.cs` | 175 |
| `ConvexIndices` | `BodyDescriptor` | `uint[]? ConvexIndices` | `YamaEngine/EngineCompatTypes.cs` | 154 |
| `ConvexVertices` | `BodyDescriptor` | `Vector3[]? ConvexVertices` | `YamaEngine/EngineCompatTypes.cs` | 153 |
| `Cos` | `MathHelper` | `static float Cos(float v)` | `YamaEngine/Core/EngineFoundation.cs` | 81 |
| `Deg2Rad` | `MathHelper` | `const float Deg2Rad = (float)(Math.PI / 180.0)` | `YamaEngine/Core/EngineFoundation.cs` | 30 |
| `DegToRad` | `MathHelper` | `static float DegToRad(float degrees)` | `YamaEngine/Core/EngineFoundation.cs` | 69 |
| `DeltaAngle` | `MathHelper` | `static float DeltaAngle(float current, float target)` | `YamaEngine/Core/EngineFoundation.cs` | 61 |
| `Device` | `MaterialLibrary` | `RHIDevice? Device` | `YamaEngine/EngineSubsystemScaffold.cs` | 56 |
| `Dispose` | `AppConfig` | `void Dispose()` | `YamaEngine/EngineApplication.cs` | 1825 |
| `Distance` | `MathHelper` | `static float Distance(Vector3 a, Vector3 b)` | `YamaEngine/Core/EngineFoundation.cs` | 74 |
| `EnableDebugLayer` | `AppConfig` | `bool EnableDebugLayer = true` | `YamaEngine/EngineApplication.cs` | 58 |
| `EnableFixedTimeStep` | `AppConfig` | `bool EnableFixedTimeStep = true` | `YamaEngine/EngineApplication.cs` | 59 |
| `EngineApplication` | `AppConfig` | `EngineApplication(AppConfig? config = null)` | `YamaEngine/EngineApplication.cs` | 181 |
| `EntityId` | `BodyDescriptor` | `int EntityId` | `YamaEngine/EngineCompatTypes.cs` | 128 |
| `Exp` | `MathHelper` | `static float Exp(float v)` | `YamaEngine/Core/EngineFoundation.cs` | 84 |
| `FarClip` | `Camera` | `float FarClip` | `YamaEngine/EngineCompatTypes.cs` | 44 |
| `FarPlane` | `Camera` | `float FarPlane` | `YamaEngine/EngineCompatTypes.cs` | 63 |
| `FixedTimeStep` | `AppConfig` | `float FixedTimeStep = 1f / 60f` | `YamaEngine/EngineApplication.cs` | 60 |
| `Floor` | `MathHelper` | `static float Floor(float v)` | `YamaEngine/Core/EngineFoundation.cs` | 86 |
| `Forward` | `Camera` | `Vector3 Forward` | `YamaEngine/EngineCompatTypes.cs` | 40 |
| `FrameBounds` | `Camera` | `void FrameBounds(Vector3 center, float radius)` | `YamaEngine/EngineCompatTypes.cs` | 67 |
| `Friction` | `BodyDescriptor` | `float Friction = 0.6f` | `YamaEngine/EngineCompatTypes.cs` | 135 |
| `GetAllMaterials` | `MaterialLibrary` | `IEnumerable<Material> GetAllMaterials()` | `YamaEngine/EngineSubsystemScaffold.cs` | 98 |
| `GetDebugMaterial` | `MaterialLibrary` | `Material GetDebugMaterial()` | `YamaEngine/EngineSubsystemScaffold.cs` | 130 |
| `GetDefaultMaterial` | `MaterialLibrary` | `Material GetDefaultMaterial()` | `YamaEngine/EngineSubsystemScaffold.cs` | 110 |
| `GetErrorMaterial` | `MaterialLibrary` | `Material GetErrorMaterial()` | `YamaEngine/EngineSubsystemScaffold.cs` | 127 |
| `GetMaterial` | `MaterialLibrary` | `Material? GetMaterial(object materialId)` | `YamaEngine/EngineSubsystemScaffold.cs` | 104 |
| `GetParameterLayout` | `Material` | `object GetParameterLayout()` | `YamaEngine/EngineSubsystemScaffold.cs` | 155 |
| `GetProjectionMatrix` | `Camera` | `Matrix4x4 GetProjectionMatrix()` | `YamaEngine/EngineCompatTypes.cs` | 57 |
| `GetShaderBytecode` | `Material` | `object GetShaderBytecode()` | `YamaEngine/EngineSubsystemScaffold.cs` | 152 |
| `GetViewMatrix` | `Camera` | `Matrix4x4 GetViewMatrix()` | `YamaEngine/EngineCompatTypes.cs` | 55 |
| `HalfExtents` | `BodyDescriptor` | `Vector3 HalfExtents` | `YamaEngine/EngineCompatTypes.cs` | 149 |
| `HalfPi` | `MathHelper` | `const float HalfPi = (float)(Math.PI * 0.5)` | `YamaEngine/Core/EngineFoundation.cs` | 29 |
| `InverseLerp` | `MathHelper` | `static float InverseLerp(float a, float b, float v)` | `YamaEngine/Core/EngineFoundation.cs` | 51 |
| `IsCompiled` | `Material` | `bool IsCompiled` | `YamaEngine/EngineSubsystemScaffold.cs` | 149 |
| `IsGpuAvailable` | `AppConfig` | `bool IsGpuAvailable` | `YamaEngine/EngineApplication.cs` | 83 |
| `IsSensor` | `BodyDescriptor` | `bool IsSensor` | `YamaEngine/EngineCompatTypes.cs` | 139 |
| `Lerp` | `MathHelper` | `static float Lerp(float a, float b, float t)` | `YamaEngine/Core/EngineFoundation.cs` | 33 |
| `Lerp` | `MathHelper` | `static double Lerp(double a, double b, double t)` | `YamaEngine/Core/EngineFoundation.cs` | 35 |
| `Lerp` | `MathHelper` | `static Vector3 Lerp(Vector3 a, Vector3 b, float t)` | `YamaEngine/Core/EngineFoundation.cs` | 72 |
| `LinearDamping` | `BodyDescriptor` | `float LinearDamping` | `YamaEngine/EngineCompatTypes.cs` | 137 |
| `LoadAndRenderImportedModel` | `AppConfig` | `void LoadAndRenderImportedModel(string assetPath)` | `YamaEngine/EngineApplication.cs` | 1173 |
| `Log` | `MathHelper` | `static float Log(float v)` | `YamaEngine/Core/EngineFoundation.cs` | 85 |
| `Mass` | `BodyDescriptor` | `float Mass = 1f` | `YamaEngine/EngineCompatTypes.cs` | 130 |
| `Material` | `Material` | `Material(object materialId)` | `YamaEngine/EngineSubsystemScaffold.cs` | 141 |
| `MaterialId` | `Material` | `object MaterialId` | `YamaEngine/EngineSubsystemScaffold.cs` | 146 |
| `MaterialLibrary` | `MaterialLibrary` | `MaterialLibrary()` | `YamaEngine/EngineSubsystemScaffold.cs` | 49 |
| `MaterialLibrary` | `MaterialLibrary` | `MaterialLibrary(RHIDevice device)` | `YamaEngine/EngineSubsystemScaffold.cs` | 51 |
| `Max` | `MathHelper` | `static float Max(float a, float b)` | `YamaEngine/Core/EngineFoundation.cs` | 77 |
| `MaxFixedStepsPerFrame` | `AppConfig` | `int MaxFixedStepsPerFrame = 4` | `YamaEngine/EngineApplication.cs` | 61 |
| `MeshType` | `PhysicsRenderTarget` | `DemoMeshType MeshType = DemoMeshType.Cube` | `YamaEngine/EngineCompatTypes.cs` | 103 |
| `Min` | `MathHelper` | `static float Min(float a, float b)` | `YamaEngine/Core/EngineFoundation.cs` | 76 |
| `Mode` | `Camera` | `CameraMode Mode` | `YamaEngine/EngineCompatTypes.cs` | 46 |
| `MoveTowards` | `MathHelper` | `static float MoveTowards(float current, float target, float maxDelta)` | `YamaEngine/Core/EngineFoundation.cs` | 53 |
| `Name` | `PhysicsRenderTarget` | `string Name = string.Empty` | `YamaEngine/EngineCompatTypes.cs` | 100 |
| `NearClip` | `Camera` | `float NearClip` | `YamaEngine/EngineCompatTypes.cs` | 43 |
| `NearPlane` | `Camera` | `float NearPlane` | `YamaEngine/EngineCompatTypes.cs` | 60 |
| `ObjectLayer` | `BodyDescriptor` | `int ObjectLayer` | `YamaEngine/EngineCompatTypes.cs` | 131 |
| `OnMaterialCompiled` | `MaterialLibrary` | `event Action<object, object>? OnMaterialCompiled` | `YamaEngine/EngineSubsystemScaffold.cs` | 78 |
| `OnMaterialHotReload` | `MaterialLibrary` | `event Action<object>? OnMaterialHotReload` | `YamaEngine/EngineSubsystemScaffold.cs` | 84 |
| `OnMaterialParameterChanged` | `MaterialLibrary` | `event Action<object, string, object>? OnMaterialParameterChanged` | `YamaEngine/EngineSubsystemScaffold.cs` | 80 |
| `OnMaterialTextureChanged` | `MaterialLibrary` | `event Action<object, object, object>? OnMaterialTextureChanged` | `YamaEngine/EngineSubsystemScaffold.cs` | 82 |
| `ParameterLayout` | `Material` | `object ParameterLayout` | `YamaEngine/EngineSubsystemScaffold.cs` | 165 |
| `Pi` | `MathHelper` | `const float Pi = (float)Math.PI` | `YamaEngine/Core/EngineFoundation.cs` | 27 |
| `Position` | `BodyDescriptor` | `Vector3 Position = Vector3.Zero` | `YamaEngine/EngineCompatTypes.cs` | 129 |
| `Position` | `Camera` | `Vector3 Position` | `YamaEngine/EngineCompatTypes.cs` | 39 |
| `Position` | `PhysicsRenderTarget` | `Vector3 Position` | `YamaEngine/EngineCompatTypes.cs` | 113 |
| `Pow` | `MathHelper` | `static float Pow(float b, float e)` | `YamaEngine/Core/EngineFoundation.cs` | 83 |
| `PreCreatedShape` | `BodyDescriptor` | `object? PreCreatedShape` | `YamaEngine/EngineCompatTypes.cs` | 146 |
| `ProjectionMatrix` | `Camera` | `Matrix4x4 ProjectionMatrix` | `YamaEngine/EngineCompatTypes.cs` | 51 |
| `Rad2Deg` | `MathHelper` | `const float Rad2Deg = (float)(180.0 / Math.PI)` | `YamaEngine/Core/EngineFoundation.cs` | 31 |
| `RadToDeg` | `MathHelper` | `static float RadToDeg(float radians)` | `YamaEngine/Core/EngineFoundation.cs` | 70 |
| `Recompile` | `Material` | `bool Recompile()` | `YamaEngine/EngineSubsystemScaffold.cs` | 158 |
| `Repeat` | `MathHelper` | `static float Repeat(float t, float length)` | `YamaEngine/Core/EngineFoundation.cs` | 59 |
| `Restitution` | `BodyDescriptor` | `float Restitution = 0.0f` | `YamaEngine/EngineCompatTypes.cs` | 136 |
| `Rotation` | `BodyDescriptor` | `Quaternion Rotation = Quaternion.Identity` | `YamaEngine/EngineCompatTypes.cs` | 140 |
| `Rotation` | `PhysicsRenderTarget` | `Quaternion Rotation` | `YamaEngine/EngineCompatTypes.cs` | 115 |
| `Round` | `MathHelper` | `static float Round(float v)` | `YamaEngine/Core/EngineFoundation.cs` | 88 |
| `Run` | `AppConfig` | `int Run()` | `YamaEngine/EngineApplication.cs` | 197 |
| `Saturate` | `MathHelper` | `static float Saturate(float v)` | `YamaEngine/Core/EngineFoundation.cs` | 43 |
| `Scale` | `PhysicsRenderTarget` | `Vector3 Scale = Vector3.One` | `YamaEngine/EngineCompatTypes.cs` | 101 |
| `ScreenToWorldRay` | `Camera` | `(Vector3 Origin, Vector3 Direction) ScreenToWorldRay(float ndcX, float ndcY)` | `YamaEngine/EngineCompatTypes.cs` | 75 |
| `SetAspect` | `Camera` | `void SetAspect(float aspect)` | `YamaEngine/EngineCompatTypes.cs` | 65 |
| `SetWorldTransform` | `PhysicsRenderTarget` | `void SetWorldTransform(Vector3 position, Quaternion rotation)` | `YamaEngine/EngineCompatTypes.cs` | 118 |
| `ShaderBytecode` | `Material` | `object ShaderBytecode` | `YamaEngine/EngineSubsystemScaffold.cs` | 164 |
| `ShapeKind` | `BodyDescriptor` | `YamaEngine.Physics.ShapeType ShapeKind` | `YamaEngine/EngineCompatTypes.cs` | 143 |
| `Sin` | `MathHelper` | `static float Sin(float v)` | `YamaEngine/Core/EngineFoundation.cs` | 80 |
| `SmoothStep` | `MathHelper` | `static float SmoothStep(float edge0, float edge1, float x)` | `YamaEngine/Core/EngineFoundation.cs` | 45 |
| `SphereRadius` | `BodyDescriptor` | `float SphereRadius` | `YamaEngine/EngineCompatTypes.cs` | 150 |
| `Sqrt` | `MathHelper` | `static float Sqrt(float v)` | `YamaEngine/Core/EngineFoundation.cs` | 79 |
| `Tan` | `MathHelper` | `static float Tan(float v)` | `YamaEngine/Core/EngineFoundation.cs` | 82 |
| `TotalMaterialCount` | `MaterialLibrary` | `int TotalMaterialCount` | `YamaEngine/EngineSubsystemScaffold.cs` | 133 |
| `TwoPi` | `MathHelper` | `const float TwoPi = (float)(Math.PI * 2.0)` | `YamaEngine/Core/EngineFoundation.cs` | 28 |
| `Up` | `Camera` | `Vector3 Up` | `YamaEngine/EngineCompatTypes.cs` | 41 |
| `Update` | `Camera` | `void Update()` | `YamaEngine/EngineCompatTypes.cs` | 66 |
| `UseVulkan` | `AppConfig` | `bool UseVulkan = true;       // 尝试创建真实 Vulkan 设备` | `YamaEngine/EngineApplication.cs` | 57 |
| `VSync` | `AppConfig` | `bool VSync = true` | `YamaEngine/EngineApplication.cs` | 56 |
| `Vector4` | `PhysicsRenderTarget` | `Vector4 BaseColor = new Vector4(0.8f, 0.8f, 0.8f, 1f)` | `YamaEngine/EngineCompatTypes.cs` | 102 |
| `ViewMatrix` | `Camera` | `Matrix4x4 ViewMatrix` | `YamaEngine/EngineCompatTypes.cs` | 50 |
| `WindowHeight` | `AppConfig` | `int WindowHeight = 720` | `YamaEngine/EngineApplication.cs` | 55 |
| `WindowTitle` | `AppConfig` | `string WindowTitle = "YamaEngine v1.0"` | `YamaEngine/EngineApplication.cs` | 53 |
| `WindowWidth` | `AppConfig` | `int WindowWidth = 1280` | `YamaEngine/EngineApplication.cs` | 54 |
| `WithBox` | `BodyDescriptor` | `BodyDescriptor WithBox(Vector3 halfExtents)` | `YamaEngine/EngineCompatTypes.cs` | 156 |
| `WithCapsule` | `BodyDescriptor` | `BodyDescriptor WithCapsule(float radius, float halfHeight)` | `YamaEngine/EngineCompatTypes.cs` | 158 |
| `WithMesh` | `BodyDescriptor` | `BodyDescriptor WithMesh(Vector3[] vertices, uint[] indices)` | `YamaEngine/EngineCompatTypes.cs` | 159 |
| `WithSphere` | `BodyDescriptor` | `BodyDescriptor WithSphere(float radius)` | `YamaEngine/EngineCompatTypes.cs` | 157 |
| `WorldPosition` | `PhysicsRenderTarget` | `Vector3 WorldPosition = Vector3.Zero` | `YamaEngine/EngineCompatTypes.cs` | 107 |
| `WorldRotation` | `PhysicsRenderTarget` | `Quaternion WorldRotation = Quaternion.Identity` | `YamaEngine/EngineCompatTypes.cs` | 110 |
| `stub` | `MathHelper` | `static dynamic DegreesToRadians; // compat stub (CS0117)` | `YamaEngine/Core/EngineFoundation.cs` | 26 |
| `弧度` | `Camera` | `float FieldOfView;     // 透视：垂直 FOV（弧度）` | `YamaEngine/EngineCompatTypes.cs` | 42 |
| `正交半高` | `Camera` | `float OrthoSize;       // 正交半高` | `YamaEngine/EngineCompatTypes.cs` | 48 |
| `正交视图标志` | `Camera` | `bool OrthoViewMode;    // 正交视图标志` | `YamaEngine/EngineCompatTypes.cs` | 47 |
