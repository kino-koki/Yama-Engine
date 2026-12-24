# 签名倒排索引 · `YamaEngine.Rendering.Water.Real`

> 89 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 89 |
| 不同成员名 | 74 |
| 涉及类型 | 10 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AbsorptionCoefficient` | `WaterPhysicsConstants` | `const float AbsorptionCoefficient = 0.1f; // 吸收系数` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 383 |
| `AddPerturbation` | `ShallowWaterSolver` | `void AddPerturbation(float centerX, float centerZ, float radius, float strength)` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 116 |
| `AddTriangle` | `WaterRenderData` | `void AddTriangle(int i0, int i1, int i2)` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 478 |
| `AddVertex` | `WaterRenderData` | `void AddVertex(WaterVertex vertex)` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 473 |
| `AddWater` | `ShallowWaterSolver` | `void AddWater(float centerX, float centerZ, float radius, float amount)` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 85 |
| `AirDensity` | `WaterPhysicsConstants` | `const float AirDensity = 1.225f;          // 空气密度 kg/m³` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 373 |
| `BulkModulus` | `WaterPhysicsConstants` | `const float BulkModulus = 2.2e9f;          // 体积模量 Pa` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 376 |
| `CameraPosition` | `WaterRenderContext` | `Vector3 CameraPosition` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 454 |
| `Clear` | `WaterRenderData` | `void Clear()` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 485 |
| `CurrentTime` | `ShallowWaterSolver` | `float CurrentTime` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 29 |
| `Damping` | `WaterPhysicsSettings` | `float Damping` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 353 |
| `DeepDepth` | `WaterPhysicsConstants` | `const float DeepDepth = 10.0f;       // 深水深度` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 394 |
| `DepthColor` | `WaterVertex` | `float DepthColor` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 501 |
| `Diffusion` | `WaterPhysicsSettings` | `float Diffusion` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 356 |
| `EfficientWaterRenderer` | `EfficientWaterRenderer` | `EfficientWaterRenderer(ShallowWaterSolver solver, WaterRenderSettings settings)` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 37 |
| `EnableDepthColor` | `WaterRenderSettings` | `bool EnableDepthColor` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 525 |
| `EnableFoam` | `WaterRenderSettings` | `bool EnableFoam` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 519 |
| `EnableNoise` | `WaterRenderSettings` | `bool EnableNoise` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 522 |
| `EnableReflection` | `WaterRenderSettings` | `bool EnableReflection` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 528 |
| `Foam` | `WaterVertex` | `float Foam` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 500 |
| `GenerateDepthGradientTexture` | `WaterTextureGenerator` | `byte[] GenerateDepthGradientTexture(int width)` | `YamaEngine/Rendering/Water/Real/WaterTextureGenerator.cs` | 81 |
| `GenerateFoamTexture` | `WaterTextureGenerator` | `byte[] GenerateFoamTexture(int width, int height)` | `YamaEngine/Rendering/Water/Real/WaterTextureGenerator.cs` | 47 |
| `GenerateHeightFieldTexture` | `WaterTextureGenerator` | `byte[] GenerateHeightFieldTexture(float[,] heightField, float maxHeight = 10.0f)` | `YamaEngine/Rendering/Water/Real/WaterTextureGenerator.cs` | 137 |
| `GenerateNoiseTexture` | `WaterTextureGenerator` | `byte[] GenerateNoiseTexture(int width, int height)` | `YamaEngine/Rendering/Water/Real/WaterTextureGenerator.cs` | 17 |
| `GenerateNormalMapTexture` | `WaterTextureGenerator` | `byte[] GenerateNormalMapTexture(int size)` | `YamaEngine/Rendering/Water/Real/WaterTextureGenerator.cs` | 106 |
| `GetFoamFieldTexture` | `EfficientWaterRenderer` | `byte[] GetFoamFieldTexture()` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 394 |
| `GetHeight` | `ShallowWaterSolver` | `float GetHeight(float worldX, float worldZ)` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 259 |
| `GetHeightField` | `ShallowWaterSolver` | `float[,] GetHeightField()` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 275 |
| `GetHeightFieldTexture` | `EfficientWaterRenderer` | `byte[] GetHeightFieldTexture()` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 337 |
| `GetNormalFieldTexture` | `EfficientWaterRenderer` | `byte[] GetNormalFieldTexture()` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 367 |
| `GetTotalVolume` | `ShallowWaterSolver` | `float GetTotalVolume()` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 307 |
| `GetVelocityField` | `ShallowWaterSolver` | `float[,] GetVelocityField()` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 283 |
| `Gravity` | `WaterPhysicsConstants` | `const float Gravity = 9.81f;              // 重力加速度 m/s²` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 371 |
| `GridSpacing` | `WaterRenderSettings` | `float GridSpacing` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 516 |
| `GridToWorldX` | `ShallowWaterSolver` | `float GridToWorldX(int gridX)` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 336 |
| `GridToWorldX` | `WaterGeometry` | `float GridToWorldX(int gridX)` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 437 |
| `GridToWorldZ` | `ShallowWaterSolver` | `float GridToWorldZ(int gridZ)` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 338 |
| `GridToWorldZ` | `WaterGeometry` | `float GridToWorldZ(int gridZ)` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 438 |
| `HalfSize` | `WaterGeometry` | `readonly float HalfSize` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 427 |
| `HasWater` | `ShallowWaterSolver` | `bool HasWater(float worldX, float worldZ)` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 291 |
| `Height` | `EfficientWaterRenderer` | `int Height` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 34 |
| `Height` | `WaterGeometry` | `int Height` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 442 |
| `Height` | `WaterVertex` | `float Height` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 499 |
| `IndexCount` | `WaterRenderData` | `int IndexCount` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 471 |
| `Indices` | `WaterRenderData` | `IReadOnlyList<int> Indices` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 469 |
| `InitialWaterLevel` | `WaterPhysicsSettings` | `float InitialWaterLevel` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 347 |
| `MaxVisibility` | `WaterPhysicsConstants` | `const float MaxVisibility = 15.0f;   // 最大可见深度` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 395 |
| `Normal` | `WaterVertex` | `Vector3 Normal` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 498 |
| `Position` | `WaterVertex` | `Vector3 Position` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 497 |
| `ProjectionMatrix` | `WaterRenderContext` | `Matrix4x4 ProjectionMatrix` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 456 |
| `ReflectivityNormal` | `WaterPhysicsConstants` | `const float ReflectivityNormal = 0.02f;   // 垂直入射反射率` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 382 |
| `RefractiveIndex` | `WaterPhysicsConstants` | `const float RefractiveIndex = 1.333f;     // 折射率` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 381 |
| `Render` | `EfficientWaterRenderer` | `void Render(WaterRenderContext context)` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 63 |
| `RenderData` | `WaterRenderContext` | `WaterRenderData? RenderData` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 450 |
| `Resolution` | `ShallowWaterSolver` | `int Resolution` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 27 |
| `Resolution` | `WaterGeometry` | `readonly int Resolution` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 424 |
| `Resolution` | `WaterRenderSettings` | `int Resolution` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 513 |
| `ScatteringCoefficient` | `WaterPhysicsConstants` | `const float ScatteringCoefficient = 0.1f; // 散射系数` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 384 |
| `SetTerrain` | `ShallowWaterSolver` | `void SetTerrain(float[,] terrain, float waterDepth)` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 71 |
| `ShallowDepth` | `WaterPhysicsConstants` | `const float ShallowDepth = 0.2f;     // 浅水深度` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 393 |
| `ShallowWaterSolver` | `ShallowWaterSolver` | `ShallowWaterSolver(int resolution, float spacing, WaterPhysicsSettings settings)` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 31 |
| `Size` | `EfficientWaterRenderer` | `float Size` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 35 |
| `Size` | `WaterGeometry` | `readonly float Size` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 426 |
| `Size` | `WaterRenderSettings` | `float Size` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 510 |
| `Spacing` | `ShallowWaterSolver` | `float Spacing` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 28 |
| `Spacing` | `WaterGeometry` | `readonly float Spacing` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 425 |
| `SpecificHeat` | `WaterPhysicsConstants` | `const float SpecificHeat = 4186f;         // 比热容 J/(kg·K)` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 377 |
| `Step` | `ShallowWaterSolver` | `void Step(float deltaTime)` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 145 |
| `SurfaceTension` | `WaterPhysicsConstants` | `const float SurfaceTension = 0.0728f;     // 表面张力 N/m（20°C）` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 374 |
| `SurfaceTension` | `WaterPhysicsSettings` | `float SurfaceTension` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 359 |
| `TexturesUploaded` | `WaterRenderContext` | `bool TexturesUploaded` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 451 |
| `ThermalConductivity` | `WaterPhysicsConstants` | `const float ThermalConductivity = 0.6f;  // 热导率 W/(m·K)` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 378 |
| `Time` | `WaterRenderContext` | `float Time` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 457 |
| `Vector3` | `WaterPhysicsConstants` | `static readonly Vector3 ShallowWaterColor = new Vector3(0.2f, 0.5f, 0.8f);  // 浅水：蓝绿色` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 387 |
| `Vector3` | `WaterPhysicsConstants` | `static readonly Vector3 DeepWaterColor = new Vector3(0.05f, 0.1f, 0.3f);   // 深水：深蓝色` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 388 |
| `Vector3` | `WaterPhysicsConstants` | `static readonly Vector3 MurkyWaterColor = new Vector3(0.1f, 0.2f, 0.15f);  // 浑水：浑浊色` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 389 |
| `Vector3` | `WaterPhysicsConstants` | `static readonly Vector3 FoamColor = new Vector3(0.9f, 0.95f, 1.0f);    // 泡沫：白色` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 390 |
| `VertexCount` | `WaterRenderData` | `int VertexCount` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 470 |
| `Vertices` | `WaterRenderData` | `IReadOnlyList<WaterVertex> Vertices` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 468 |
| `ViewMatrix` | `WaterRenderContext` | `Matrix4x4 ViewMatrix` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 455 |
| `Viscosity` | `WaterPhysicsConstants` | `const float Viscosity = 0.001f;           // 动力粘度 Pa·s（20°C）` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 375 |
| `Viscosity` | `WaterPhysicsSettings` | `float Viscosity` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 362 |
| `WaterDensity` | `WaterPhysicsConstants` | `const float WaterDensity = 1000f;         // 水密度 kg/m³` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 372 |
| `WaterGeometry` | `WaterGeometry` | `WaterGeometry(int resolution, float spacing)` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 429 |
| `WaveSpeed` | `WaterPhysicsSettings` | `float WaveSpeed` | `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs` | 350 |
| `Width` | `EfficientWaterRenderer` | `int Width` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 33 |
| `Width` | `WaterGeometry` | `int Width` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 441 |
| `WorldToGridX` | `WaterGeometry` | `int WorldToGridX(float worldX)` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 439 |
| `WorldToGridZ` | `WaterGeometry` | `int WorldToGridZ(float worldZ)` | `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs` | 440 |
